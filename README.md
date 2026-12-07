<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>BUY ME A COFFEE</b></a></h1>
<p align="center"><b>You can buy me a coffee to support and develop Americas Launcher. Remember, the Launcher is free and will always remain free!</b></p>

**English** | [Türkçe](readme/README.tr.md) | [Русский](readme/README.ru.md) | [中文](readme/README.zh.md) | [Español](readme/README.es.md) | [Italiano](readme/README.it.md) | [Polski](readme/README.pl.md) | [Português (BR)](readme/README.pt-BR.md) | [हिन्दी](readme/README.hi.md) | [Українська](readme/README.uk.md) | [Français](readme/README.fr.md) | [ไทย](readme/README.th.md)

**Windows Build:** ✅ Working &nbsp;·&nbsp;

**Linux Build:** 🚧 Work in progress &nbsp;·&nbsp;

**Mac Build:** ✅ Supported, maintained by [JzM1ckey](https://github.com/JzM1ckey): [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

## Contents

- [Screenshots](#screenshots)
- [Features](#features)
- [How to Use](#how-to-use)
- [The Launch tabs](#the-launch-tabs)
- [CNF: the three models](#cnf-the-three-models)
- [Recommended Runners](#recommended-runners)
- [Runners List](#runners-list)
- [Save and Mods](#save-and-mods)
- [Port Status](#port-status)
- [Settings](#settings)
- [Requirements](#requirements)
- [Linux](#linux)
- [Building the Launcher](#building-the-launcher)
- [License](#license)
- [Disclaimer](#disclaimer)

# Americas Launcher

A modern Windows launcher that sets up, updates, builds and launches the runners for the game on your own PC, with live port progress tracking built in.

> This project is intended **only for games you legally own**, unpacked on your own PC. Americas Launcher does **not** include, download, or distribute games, keys, or console SDK files.

## Screenshots

Americas Launcher is a Windows launcher for the game. It sets up and updates the runners for you, starts them with your Game Folder and settings, and keeps your saves and mods in one place. Everything is managed from the sidebar: **Home**, **Launch**, **Save**, **Mods**, **Port Status** and **Settings**.

![Americas Launcher - Home](docs/images/home-view.png)

## Features

- **Home:** The launcher opens on Home. **Quick Play** is on the left, with the **Planned / Future Updates** list under it. **Recommended Runners for now** lists the runners per graphics card, and **Release Notes** (open by default) are on the right.
- **Launch:** Four tabs under **Launch** in the sidebar: **Darner**, **FoxHound**, **ReVIctory** and **CNF**. Each has its own page. See [The Launch tabs](#the-launch-tabs).
- **Save and Mods:** Shows the save and mod folders of each runner. See [Save and Mods](#save-and-mods).
- **Port Status:** Live progress from [Portwatch VI](https://portwatch-vi.xyz/).
- **Settings:** Game folder, updates, runner links, Custom Runners, recommended settings, storage and cache. See [Settings](#settings).
- **Integrated log:** Runner output shows in the log box inside the launcher. No separate console window pops up.
- **Update notice:** On startup the launcher checks for updates and shows "New Update available" next to the title. An optional **Auto Update** switch installs new versions as soon as the launcher opens.
- **Language:** English, Russian (Русский), Spanish (Español), French (Français), Turkish (Türkçe), Polish (Polski), Portuguese (Português BR), Simplified Chinese (简体中文), Italian (Italiano), Persian (فارسی) and Thai (ไทย). Pick it with the box at the bottom of the sidebar. Persian uses a right-to-left layout. Logs and release notes stay in English.

## How to Use

### 1. Set up your game

1. Open **Settings** in the left sidebar.
2. Pick your **Game Folder** (the folder with your unpacked game files) and your **Game Executable**.

### 2. Pick a runner

Open **Launch** in the sidebar and choose the tab you want: **Darner**, **FoxHound**, **ReVIctory** or **CNF**.

### 3. Install and play

Each tab has its own **Install** / **Check for updates** and **Play** buttons. Read the log box at the bottom of the page to follow what the launcher is doing. Click **Stop** (or **Stop Game**) to close the game.

### 4. Quick Play (optional)

On **Home**, **Quick Play** lets you set one runner up once, then use **Check Update / Update**, **Build** and **Play** from the front page. The gear has **Change Settings**, **New Setup** and **Delete Setup**.

## The Launch tabs

Under **Launch** there are four tabs. Each one has its own page.

- **Darner:** Darner (Old Nvidia-VIctory) has its own page with **Install last** (newest `darner.exe` from the [releases](https://git.gtahub.st/TrustNo1/Darner/releases)) and **Install old** (pick an earlier release). **Check for updates** tells you if there is a newer one, and **Play with Framegen** starts the game. Once in the game, press **F1** for the game's own settings menu.
- **FoxHound:** FoxHound runs as a separate program. **Install** downloads its zip from the latest release and unpacks it. **Open FoxHound** starts `Foxhound.exe`, which has its own settings window.
- **ReVIctory:** ReVIctory has its own page under **Launch**, with the same install, update and play steps as the other tabs.
- **CNF:** CNF has three models, described below.

## CNF: the three models

![Americas Launcher - CNF](docs/images/cnf-view.png)

The CNF page has three cards at the top, from left to right. Click a card to open its steps and log below it. Click the same card again to hide them. Only one model is open at a time.

- **Original CNF** (`original CNF build`): The original CNF build. Its folder is `%LOCALAPPDATA%\CNF-Larp` by default.
- **Community CNF-Larp** (`Community CNF-Larp`): A separate runner in `%LOCALAPPDATA%\CNF-Larp-Community`. **Install last** selects the Windows NVIDIA package from [gamingwithhomie/larp](https://github.com/gamingwithhomie/larp) (either `-windows-nvidia-FULL.zip` or `-windows-FULL.zip`). Use **Install old** to select an explicitly tagged `-amd` preview. The launcher skips Linux and UPDATE archives.
- **Larp-AMD** (`Community Larp for AMD Gpu`): A separate runner in `%LOCALAPPDATA%\CNF-Larp-AMD`. It installs the release zip from [iceboerg00/larp-amd](https://github.com/iceboerg00/larp-amd). Update zips are skipped.

Each model has the same three steps:

1. **Get the runner:** **Install** (the newest release, or **Install old** to pick an earlier one), **Check for updates** and the **GitHub** button. The gear icon at the top right has **Move CNF folder**, **Set default folder** and **Check manually added CNF** (Original CNF only).
2. **Play:** **Play Series S**, **Play Series X** and **Stop**. These run `series-s.cmd` or `series-x.cmd` in the runner's folder.
3. **Game settings:** The options of the game's F10 menu. Each change is written to `settings.ini` at once.

Below the steps is the log box with an input line at the bottom, so you can type into the running game.

Every install of a CNF model runs `configure.cmd` afterwards, and the Game Folder is filled in automatically. Install also keeps your save progress: files in `data` and `mods` that already exist are never overwritten or deleted. Only new files from the zip are added.

Saves are on the **Save** page, in a card for each model (closed by default). Each card shows its own model's save folder.

## Recommended Runners

The Home screen lists the runners recommended for each graphics card:

- **NVIDIA:** Community CNF-Larp, Original CNF, Darner
- **AMD:** Larp-AMD, ReVIctory, Community CNF-Larp

## Runners List

| Runner | Link |
|---|---|
| Darner (Old Nvidia-VIctory) | [git.gtahub.st/TrustNo1/Darner](https://git.gtahub.st/TrustNo1/Darner) |
| FoxHound | [git.gtahub.st/github/readmet3xt-lab--foxhound](https://git.gtahub.st/github/readmet3xt-lab--foxhound) |
| ReVIctory | [github.com/ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| CNF (Original) | [git.gtahub.st/recklessfish/CNF-Larp](https://git.gtahub.st/recklessfish/CNF-Larp) |
| Community CNF-Larp | [github.com/gamingwithhomie/larp](https://github.com/gamingwithhomie/larp) |
| Larp-AMD | [github.com/iceboerg00/larp-amd](https://github.com/iceboerg00/larp-amd) |
| Leila | [github.com/tshadofr/Leila](https://github.com/tshadofr/Leila) |
| VIctory - SandBar | [github.com/SandBar-developer/VIctory-SandBar](https://github.com/SandBar-developer/VIctory-SandBar) |
| Custom Runner 1, 2, 3 | The GitHub address you enter in Settings > Custom Runners |

## Save and Mods

- **Save** shows the save folder of each runner. Darner and VIctory-based runners have their own cards, and each CNF model has its own card. The cards are closed by default. The folder is found automatically; the **Open save folder** button opens it.
- **Mods** shows the mods folder of the CNF runner and what is in it.

## Port Status

The **Port Status** tab fetches live data from **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)). It shows the overall progress, the milestones and the latest tracked updates.

## Settings

![Americas Launcher - Settings](docs/images/settings-view.png)

- **Check for Updates:** Checks GitHub Releases for a newer launcher version. **Auto Update** installs new versions when the launcher opens.
- **Game Folder & Game Executable:** Select your game folder and `.exe` file once. The launcher remembers them.
- **Custom Runners:** Add up to three runners of your own. Paste a GitHub repository URL (without `.git`). The repository must build like a VIctory fork (`cargo build --release`, `target\release\victory.exe`).
- **Runners:** The GitHub addresses of the runners. Click one to open its page in your browser.
- **Recommended Settings & Launch Options:** What each runner's project recommends, for the GPU you choose on the Launch page. Your own launch options win over the recommended ones.
- **Storage & Cache:** Shows the disk space used by installed runners and the shader cache. **Cool Start (Reset)** removes all installed runners, the pipeline cache, the CNF runner folders and the ReVIctory folder, and clears the saved install state. Your Game Folder and Game Executable settings are kept.
- **Review Before Build:** Splits Install / Update into two steps: **Update Source** downloads the runner's code without building it, and **Build** builds the downloaded code. This lets you check the code before it is built.

## Requirements

- Windows 10/11 (64-bit) with [winget](https://learn.microsoft.com/windows/package-manager/) (App Installer)
- A D3D12 GPU
- Several GB of free disk space and an internet connection for the first setup
- [.NET 8 SDK](https://dotnet.microsoft.com/download) to build the launcher from source, or use a release build

## Linux

Download `AmericasLauncher-vX.Y.Z-linux-x64.AppImage` (or the `.tar.gz`) from the [Releases](https://github.com/isaac-btw/AmericasLauncher-linux/releases), make it executable and run it. Both update themselves like the Windows build.

- Runners are built for Windows with [cargo-xwin](https://github.com/rust-cross/cargo-xwin) and run with GE-Proton through [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher), in the launcher's own prefix (`~/.local/share/AmericasLauncher/prefix`).
- Install sets up what is missing: Rust and cargo-xwin in your home folder; git, clang, lld and llvm through your package manager (pacman, apt, dnf or zypper; a password prompt appears). On immutable systems (SteamOS, Fedora Atomic) install those yourself, for example in a Distrobox.
- umu-launcher is used if installed, otherwise downloaded (needs `python3`). The first game start downloads [GE-Proton](https://github.com/GloriousEggroll/proton-ge-custom) (about 600 MB).
- Needs a Vulkan driver with D3D12 support (vkd3d-proton). On NVIDIA the known vkd3d-proton fixes are set automatically.
- With systemd, a game start may use the RAM that is free at that moment less 4 GB, without swap: a game that needs more is stopped instead of freezing the system. Set `AL_KEEP_FREE_MB` in the runner's launch options to keep another amount free (`0`: no limit).
- Game data (saves, mods, caches) is in the prefix: `~/.local/share/AmericasLauncher/prefix/drive_c/users/steamuser/AppData/Local`.
- Larpcity (Community): **Install old** also lists its Linux builds. Play starts their `linux/run.sh`, which picks a Proton (Steam's or GE-Proton) and uses its own prefix in `~/.local/share/larp`; saves and settings stay in the CNF folder. It needs `winetricks`, which Install sets up like the other tools.

To build: `dotnet run --project src/AmericasLauncher.Linux` (.NET 10 SDK), or `packaging/linux/build.sh <version>` for the AppImage and tar.gz.

## Building the Launcher

```powershell
git clone https://github.com/isaac-btw/AmericasLauncher.git
cd AmericasLauncher/src/AmericasLauncher
dotnet run
```

To create a release build:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`).

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of VIctory, ReVIctory or Portwatch VI. Those projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
