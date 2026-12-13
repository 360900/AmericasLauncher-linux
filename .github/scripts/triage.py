#!/usr/bin/env python3
"""Labels issues, discussions and pull requests from the GitHub workflows. What to look for is in .github/triage.json.

  triage.py event       the event that started the workflow (GITHUB_EVENT_NAME and GITHUB_EVENT_PATH)
  triage.py backfill    every open issue and pull request
  triage.py released    closed issues that waited for a release are marked as fixed

Labels are only added, so one a person added or removed by hand is left alone; the two exceptions are the rebase label,
which follows whether a pull request has conflicts, and the waiting label, which a release replaces. Nothing is closed
and no comment is written. With --dry-run the changes are printed instead of made (no token needed to read a public
repository). Standard library only.
"""
import argparse
import json
import os
import re
import sys
import time
import urllib.error
import urllib.parse
import urllib.request

CONFIG_FILE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "triage.json")
# A pull request that touches more parts of the launcher than this is a large change: no area label says anything.
MOST_AREAS = 3


class GitHub:
    def __init__(self, repository, token, dry_run):
        self.repository, self.token, self.dry_run = repository, token, dry_run
        self.known = None   # names of the labels that exist

    def request(self, method, path, body=None):
        headers = {"Accept": "application/vnd.github+json", "User-Agent": "AmericasLauncher-CI"}
        if self.token:
            headers["Authorization"] = f"Bearer {self.token}"
        url = path if path.startswith("https://") else f"https://api.github.com/repos/{self.repository}{path}"
        data = None if body is None else json.dumps(body).encode("utf-8")
        with urllib.request.urlopen(urllib.request.Request(url, data, headers, method=method), timeout=30) as response:
            text = response.read()
        return json.loads(text) if text else None

    def pages(self, path):
        separator = "&" if "?" in path else "?"
        for page in range(1, 11):
            items = self.request("GET", f"{path}{separator}per_page=100&page={page}")
            yield from items
            if len(items) < 100:
                return

    def graphql(self, query, variables):
        answer = self.request("POST", "https://api.github.com/graphql", {"query": query, "variables": variables})
        if answer.get("errors"):
            sys.exit(f"GraphQL: {answer['errors']}")
        return answer["data"]

    def ensure_label(self, name, colors):
        """Creates a label that does not exist yet, coloured by the part of its name before the colon."""
        if self.known is None:
            self.known = {label["name"].lower() for label in self.pages("/labels")}
        if name.lower() in self.known:
            return
        color = colors.get(name.split(":")[0], "c5def5")
        if self.dry_run:
            print(f"  would create label '{name}' (#{color})")
        else:
            self.request("POST", "/labels", {"name": name, "color": color})
        self.known.add(name.lower())

    def add(self, item, names, colors):
        """item: an issue, pull request or discussion from the API or the event."""
        have = {label["name"].lower() for label in item.get("labels") or []}
        names = [name for name in dict.fromkeys(names) if name and name.lower() not in have]
        if not names:
            return
        for name in names:
            self.ensure_label(name, colors)
        print(f"#{item['number']}: add {', '.join(names)}")
        if self.dry_run:
            return
        if "category" in item:   # a discussion: only GraphQL can label it
            ids = [self.request("GET", f"/labels/{urllib.parse.quote(name, safe='')}")["node_id"] for name in names]
            self.graphql("mutation($id: ID!, $labels: [ID!]!) { addLabelsToLabelable(input: "
                         "{labelableId: $id, labelIds: $labels}) { clientMutationId } }",
                         {"id": item["node_id"], "labels": ids})
        else:
            self.request("POST", f"/issues/{item['number']}/labels", {"labels": names})

    def remove(self, item, name):
        if name.lower() not in {label["name"].lower() for label in item.get("labels") or []}:
            return
        print(f"#{item['number']}: remove {name}")
        if self.dry_run:
            return
        try:
            self.request("DELETE", f"/issues/{item['number']}/labels/{urllib.parse.quote(name, safe='')}")
        except urllib.error.HTTPError as error:
            if error.code != 404:   # already gone
                raise


def field(body, heading):
    """The answer under a form heading such as "### Runner", lower case. Empty when the post did not use the form."""
    match = re.search(rf"^###\s*{re.escape(heading)}\s*\n+([^\n]+)", body or "", re.IGNORECASE | re.MULTILINE)
    answer = match.group(1).strip().lower() if match else ""
    return "" if re.match(r"(none|something else|_no response_)", answer) else answer


def first_match(table, text):
    return next((label for label, pattern in table if re.search(pattern, text, re.IGNORECASE)), None)


def post_labels(item, config):
    """An issue or discussion: the form's answers, or words in the title when the form was not used."""
    title, body = item.get("title") or "", item.get("body") or ""
    return [
        first_match(config["runners"], field(body, "Runner") or title),
        first_match(config["areas"], field(body, "Part of the launcher") or title),
        first_match(config["graphics"], field(body, "Graphics card")),
    ]


def pull_request_labels(item, files, config):
    """A pull request: the type and runner from its title, the parts of the launcher from the files it changes."""
    title = item.get("title") or ""
    kind = re.match(r"\s*([a-z]+)\s*(\([^)]*\))?!?:", title, re.IGNORECASE)
    labels = [config["types"].get(kind.group(1).lower()) if kind else None,
              first_match(config["runners"], title)]
    areas = [label for label, pattern in config["paths"] if any(re.search(pattern, path) for path in files)]
    if len(areas) <= MOST_AREAS:
        labels += areas
    if files and all(path.endswith(".md") or path.startswith("docs/") for path in files):
        labels.append(config["types"].get("docs"))
    return labels


def label_pull_request(github, item, config):
    files = [changed["filename"] for changed in github.pages(f"/pulls/{item['number']}/files")]
    github.add(item, pull_request_labels(item, files, config), config["colors"])


def follow_conflicts(github, number, config):
    """Adds the rebase label while a pull request has conflicts with its base, and removes it once it has none."""
    for attempt in range(6):
        item = github.request("GET", f"/pulls/{number}")
        if item["state"] != "open":
            return
        if item["mergeable"] is not None:   # GitHub works this out a moment after a push
            break
        time.sleep(5 * (attempt + 1))
    if item["mergeable"] is False:
        github.add(item, [config["rebase"]], config["colors"])
    elif item["mergeable"]:
        github.remove(item, config["rebase"])


def mark_waiting(github, pull_request, config):
    """A merged pull request: the issues it closes now wait for the release that has the change."""
    owner, name = github.repository.split("/")
    data = github.graphql(
        "query($owner: String!, $name: String!, $number: Int!) { repository(owner: $owner, name: $name) { "
        "pullRequest(number: $number) { closingIssuesReferences(first: 25) { nodes { number } } } } }",
        {"owner": owner, "name": name, "number": pull_request["number"]})
    for node in data["repository"]["pullRequest"]["closingIssuesReferences"]["nodes"]:
        github.add(github.request("GET", f"/issues/{node['number']}"), [config["waiting"]], config["colors"])


def released(github, config):
    waiting = urllib.parse.quote(config["waiting"], safe="")
    for issue in list(github.pages(f"/issues?state=closed&labels={waiting}")):
        if "pull_request" in issue or issue.get("state_reason") == "not_planned":
            continue
        github.add(issue, [config["fixed"]], config["colors"])
        for name in [config["waiting"], *config["drop_when_fixed"]]:
            github.remove(issue, name)


def handle_event(github, name, event, config):
    if name == "issues":
        github.add(event["issue"], post_labels(event["issue"], config), config["colors"])
    elif name == "discussion":
        github.add(event["discussion"], post_labels(event["discussion"], config), config["colors"])
    elif name == "pull_request_target":
        pull_request = event["pull_request"]
        if event["action"] == "closed":
            if pull_request["merged"]:
                mark_waiting(github, pull_request, config)
            return
        label_pull_request(github, pull_request, config)
        follow_conflicts(github, pull_request["number"], config)
    elif name == "push":   # main moved: any open pull request may now conflict, or no longer
        for pull_request in list(github.pages("/pulls?state=open")):
            follow_conflicts(github, pull_request["number"], config)
    else:   # workflow_dispatch
        backfill(github, config)


def backfill(github, config):
    for item in list(github.pages("/issues?state=open")):
        if "pull_request" in item:
            label_pull_request(github, item, config)
            follow_conflicts(github, item["number"], config)
        else:
            github.add(item, post_labels(item, config), config["colors"])


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("command", choices=["event", "backfill", "released"])
    parser.add_argument("--dry-run", action="store_true", help="print the changes instead of making them")
    args = parser.parse_args()

    with open(CONFIG_FILE, encoding="utf-8") as config_file:
        config = json.load(config_file)
    github = GitHub(os.environ["GITHUB_REPOSITORY"], os.environ.get("GITHUB_TOKEN", ""), args.dry_run)

    if args.command == "backfill":
        backfill(github, config)
    elif args.command == "released":
        released(github, config)
    else:
        # The event file is read directly: titles and bodies never pass through the shell or workflow expressions.
        with open(os.environ["GITHUB_EVENT_PATH"], encoding="utf-8") as event_file:
            handle_event(github, os.environ["GITHUB_EVENT_NAME"], json.load(event_file), config)


if __name__ == "__main__":
    main()
