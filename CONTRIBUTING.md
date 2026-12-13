# Contributing

Thank you for helping with Americas Launcher for Linux. A few habits keep the work from colliding.

## Before you start

- **Look for the issue.** Search the [issues](https://github.com/isaac-btw/AmericasLauncher-linux/issues) and the [open pull requests](https://github.com/isaac-btw/AmericasLauncher-linux/pulls). If someone is already on it, help there.
- **Say that you are on it.** Comment on the issue (or open a draft pull request) and post the link on [Discord](https://discord.gg/NSMRVUbHmJ).
- **No issue yet?** Open one first for anything bigger than a small fix, so the change can be agreed before it is written.
- **Does Windows have it too?** A change that belongs to both launchers goes to the [Windows repository](https://github.com/isaac-btw/AmericasLauncher/) as well.

## The change

- **One topic per pull request.** Small pull requests are merged fast.
- **Start from the newest `main`** and rebase onto it before you open the pull request, and again when it is labelled `must rebase`.
- **Build it:** `dotnet build src/AmericasLauncher.Linux -c Release` must finish without errors. See [Building from source](README.md#building-from-source).
- **Check it:** `dotnet run --project tests/LinuxChecks` must pass.
- **Run it.** A clean build does not show that the launcher starts or that a page draws. Say in the pull request what you ran and what you did not.
- **Text the user sees** is English in the code. The translations are in `src/AmericasLauncher/Services/Localizer.*.cs`; say in the pull request when new text is English only.

## The pull request

- Title: `type(part): what it does`, for example `fix(saves): keep backups on another drive`.
- Write what was wrong and what the launcher does now, in words a user would use.
- Link the issue with `Fixes #123`, so it is closed when the pull request is merged.
- A change in what a button does (what it deletes, moves or resets) must be said plainly.

## Labels

Labels for the runner, the part of the launcher and the graphics card are added automatically, and only added: change them by hand when they are wrong. When a merged pull request closes an issue, the issue is labelled `wait for update`, and the next release changes that to `Fixed`.
