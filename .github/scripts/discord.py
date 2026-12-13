#!/usr/bin/env python3
"""Posts to Discord from the GitHub workflows.

  discord.py push      one embed per commit of a push (author, title, description, link)
  discord.py release   the release notes of the tag (changes, then contributions), pinging the release notes role

The webhook URL is read from DISCORD_WEBHOOK. Without it nothing is posted. With --dry-run the
payloads are printed instead of sent. Standard library only.
"""
import argparse
import json
import os
import re
import sys
import time
import urllib.error
import urllib.request

# Vice City sunset: neon pink for commits, sunset orange for releases.
PINK = 0xF72585
ORANGE = 0xFF7A18

RELEASE_NOTES_ROLE = "1581028102279139388"   # the Discord role pinged on each release

PLATFORM = "Linux"
DOWNLOAD_FILE = "AmericasLauncher-{tag}-linux-x64"   # plus .AppImage and .tar.gz, the assets release.yml uploads

EMBED_TITLE_MAX = 256
EMBED_DESCRIPTION_MAX = 4096
COMMIT_DESCRIPTION_MAX = 1500
RELEASE_NOTES_MAX = 3600   # leaves room for the download line in the 4096 of the description
MESSAGE_EMBEDS_MAX = 6000   # Discord's limit on the text of all embeds of one message together
EMBEDS_PER_MESSAGE = 10
# The credits section of a release note ("Pull requests" and "Contributors" in older ones).
CREDITS_HEADING = re.compile(r"^[#* ]*(contributions|pull requests|contributors?)[:* ]*$", re.IGNORECASE)
# A "@name" that is not already the text of a link.
BARE_MENTION = re.compile(r"(?<![\[\w/`])@([A-Za-z0-9][A-Za-z0-9-]*)")
TRAILER = re.compile(r"^(co-authored-by|signed-off-by):", re.IGNORECASE)


def post(webhook, payload, dry_run):
    # Commit messages are untrusted text: no mention in them may ping anyone.
    payload = {"username": "Cal Hampton", "allowed_mentions": {"parse": []}, **payload}
    if dry_run:
        print(json.dumps(payload, indent=2))
        return
    request = urllib.request.Request(
        webhook, data=json.dumps(payload).encode("utf-8"), method="POST",
        headers={"Content-Type": "application/json", "User-Agent": "AmericasLauncher-CI"})
    for attempt in range(2):
        try:
            urllib.request.urlopen(request, timeout=30).close()
            return
        except urllib.error.HTTPError as error:
            if error.code == 429 and attempt == 0:   # rate limited: wait as long as Discord asks, once
                time.sleep(min(float(json.loads(error.read() or b"{}").get("retry_after", 1)), 10))
                continue
            sys.exit(f"Discord answered {error.code}: {error.read().decode('utf-8', 'replace')}")


def cut(text, limit):
    return text if len(text) <= limit else text[:limit - 1].rstrip() + "…"


def push_embeds(event, repository):
    branch = event["ref"].removeprefix("refs/heads/")
    commits = event.get("commits", [])
    embeds = []
    for commit in commits[:EMBEDS_PER_MESSAGE]:
        title, _, body = commit["message"].partition("\n")
        body = "\n".join(line for line in body.strip().splitlines() if not TRAILER.match(line)).strip()
        author = commit["author"]
        user = author.get("username")
        embeds.append({
            "color": PINK,
            "author": {
                "name": f"{author['name']} pushed to {PLATFORM}",
                **({"url": f"https://github.com/{user}", "icon_url": f"https://github.com/{user}.png"} if user else {}),
            },
            "title": cut(title, EMBED_TITLE_MAX),
            "url": commit["url"],
            "description": cut(body, COMMIT_DESCRIPTION_MAX),
            "footer": {"text": f"{repository} · {commit['id'][:7]}"},
            "timestamp": commit["timestamp"],
        })
    return embeds, max(len(commits) - EMBEDS_PER_MESSAGE, 0)


def table_to_code_block(notes):
    """Discord does not draw Markdown tables: keep each one readable as a code block."""
    lines, out, in_table = notes.splitlines(), [], False
    for line in lines:
        is_row = line.lstrip().startswith("|")
        if is_row and not in_table:
            out.append("```")
        elif not is_row and in_table:
            out.append("```")
        in_table = is_row
        out.append(line)
    if in_table:
        out.append("```")
    return "\n".join(out)


TAGGED_LINE = re.compile(r"^- (?:(?P<area>[^:\[\]()`*]{1,34}): )?"
                         r"(?P<kind>New|Security|Improved|Updated|Changed|Refactored|Fixed|Removed): (?P<text>.+)$")


def tag_lines(notes):
    """"- Area: Fixed: text" reads better as a label, the area in bold, then the sentence."""
    out = []
    for line in notes.splitlines():
        match = TAGGED_LINE.match(line)
        if match:
            area = f"**{match['area']}:** " if match["area"] else ""
            line = f"- `{match['kind']}` {area}{match['text'][0].upper()}{match['text'][1:]}"
        out.append(line)
    return "\n".join(out)


def split_credits(notes):
    """The changes, and the lines of the credits section. A list of names after the contributions is left out."""
    changes, sections, current = [], {}, None
    for line in notes.splitlines():
        heading = CREDITS_HEADING.match(line.strip())
        if heading:
            current = sections.setdefault(heading.group(1).lower(), [])
        elif line.startswith("#"):
            current = None
            changes.append(line)
        elif current is None:
            changes.append(line)
        elif line.strip():
            current.append(line)
    credit = next((sections[name] for name in ("contributions", "pull requests", "contributors", "contributor")
                   if sections.get(name)), [])
    return "\n".join(changes).strip(), credit


def cut_lines(text, limit, more):
    """As many whole lines as fit, then where to read the rest."""
    if len(text) <= limit:
        return text
    note = f"\n\n…and more: [full changelog]({more})"
    text = text[:max(limit - len(note) - 4, 0)].rsplit("\n", 1)[0]   # the end of a line, never inside a link
    if text.count("```") % 2:   # the cut fell inside a table: close its code block
        text += "\n```"
    return text + note


def release_embeds(tag, repository, notes_dir):
    page = f"https://github.com/{repository}/releases/tag/{tag}"
    download = f"https://github.com/{repository}/releases/download/{tag}/{DOWNLOAD_FILE.format(tag=tag)}"
    path = os.path.join(notes_dir, f"{tag}.md")
    credit = []
    if os.path.isfile(path):
        notes, credit = split_credits(open(path, encoding="utf-8").read().strip())
        notes = table_to_code_block(tag_lines(notes))
    else:
        notes = f"No release notes for this version. See the [release page]({page})."
    header = (
        f"**Respect +** a new {PLATFORM} build is ready.\n\n"
        f"**Download:** [AppImage]({download}.AppImage) · [tar.gz]({download}.tar.gz)\n\n"
        f"**What's new**\n")
    title = f"🌴 MISSION PASSED · Americas Launcher {tag}"
    footer = f"{repository} · {PLATFORM}"

    # The credits are always posted, in their own block, so only the change list is shortened. Their names and
    # PR numbers stay linked; a name written without a link gets one to the profile.
    second = None
    if credit:
        lines = "\n".join(BARE_MENTION.sub(r"[@\1](https://github.com/\1)", line) for line in credit)
        second = {"color": ORANGE, "title": "Contributions",
                  "description": cut_lines(lines, EMBED_DESCRIPTION_MAX, page), "footer": {"text": footer}}

    used = len(title) + len(header) + len(footer)
    if second:
        used += len(second["title"]) + len(second["description"]) + len(footer)
    room = min(RELEASE_NOTES_MAX, EMBED_DESCRIPTION_MAX - len(header), MESSAGE_EMBEDS_MAX - used)
    first = {"color": ORANGE, "title": title, "url": page, "description": header + cut_lines(notes, room, page)}
    if second:
        return [first, second]   # one footer, under the last block
    first["footer"] = {"text": footer}
    return [first]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("command", choices=["push", "release"])
    parser.add_argument("--dry-run", action="store_true", help="print the payloads instead of posting them")
    args = parser.parse_args()

    webhook = os.environ.get("DISCORD_WEBHOOK", "")
    if not webhook and not args.dry_run:
        print("::notice::No Discord webhook secret is set: nothing posted.")
        return
    repository = os.environ["GITHUB_REPOSITORY"]

    if args.command == "push":
        # The event file is read directly: commit messages never pass through the shell or the workflow expressions.
        with open(os.environ["GITHUB_EVENT_PATH"], encoding="utf-8") as event_file:
            embeds, hidden = push_embeds(json.load(event_file), repository)
        if not embeds:   # a branch delete or a push without new commits
            return
        post(webhook, {"content": f"…and {hidden} more commits." if hidden else "", "embeds": embeds}, args.dry_run)
    else:
        embeds = release_embeds(os.environ["GITHUB_REF_NAME"], repository, "release-notes")
        # Only this one role can be pinged: a mention in the notes themselves still pings nobody.
        post(webhook, {
            "content": f"<@&{RELEASE_NOTES_ROLE}>",
            "allowed_mentions": {"roles": [RELEASE_NOTES_ROLE]},
            "embeds": embeds,
        }, args.dry_run)


if __name__ == "__main__":
    main()
