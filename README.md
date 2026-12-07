<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>BUY ME A COFFEE</b></a></h1>
<p align="center"><b>You can buy me a coffee to support and develop Americas Launcher. Remember, the Launcher is free and will always remain free!</b></p>

**English** | [Türkçe](readme/README.tr.md) | [Русский](readme/README.ru.md) | [中文](readme/README.zh.md) | [Español](readme/README.es.md) | [Italiano](readme/README.it.md) | [Polski](readme/README.pl.md) | [Português (BR)](readme/README.pt-BR.md) | [हिन्दी](readme/README.hi.md) | [Українська](readme/README.uk.md) | [Français](readme/README.fr.md)

**Windows Build:** ✅ Working &nbsp;·&nbsp; 

**Linux Build:** 🚧 Work in progress &nbsp;·&nbsp; 

**Mac Build:** ✅ Supported, maintained by [JzM1ckey](https://github.com/JzM1ckey): [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

## Contents

- [Features](#features)
- [How to Use](#how-to-use)
  - [1. Set up your game](#1-set-up-your-game)
  - [2. Pick a runner](#2-pick-a-runner)
  - [3. Install (download and build) the runner](#3-install-download-and-build-the-runner)
  - [4. Launch the game](#4-launch-the-game)
  - [How the different runners work](#how-the-different-runners-work)
  - [Custom Runners](#custom-runners)
  - [Quick Play on the Home screen](#quick-play-on-the-home-screen)
- [Supported Runners](#supported-runners)
- [Port Status](#port-status)
- [Settings](#settings)
- [Requirements](#requirements)
- [Linux](#linux)
- [Building the Launcher](#building-the-launcher)
- [Usage](#usage)
- [Adding a Runner](#adding-a-runner)
- [License](#license)
- [Disclaimer](#disclaimer)

# Americas Launcher

A modern Windows launcher that automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers on Windows — with live port progress tracking built in.

> This project is intended **only for games you legally own**, unpacked on your own PC. Americas Launcher does **not** include, download, or distribute games, keys, or console SDK files..

![Americas Launcher - Home](docs/images/home-view.png)

![Americas Launcher - Launch View](docs/images/launch-view.png)

## Features

- **Modern UI:** Clean dark navy & patriot-themed interface with custom window controls and 8 selectable runner cards.
- **One-Click Install / Update:**
  - Automatically checks and installs missing dependencies via `winget` (Git, Visual Studio C++ Build Tools, Rust).
  - Clones and updates each source-based runner with `git`, then compiles it locally. Leila and Darner download a prebuilt exe from their releases instead.
  - Displays the installed commit hash and checks upstream for updates.
- **Integrated Console Output:** Runner build and update output streams directly inside the launcher's log box — no separate CMD window pops up.
- **Stop Game at any time:** The Launch button turns into **Stop Game** as soon as you click it. It closes the game and any leftover runner process (such as `victory.exe`) still running in the background.
- **Xbox Series X / S selector:** A button in Runner Settings chooses the console per runner (VIctory forks: `--console series-x|series-s`; XCL: `XCL_DEVICE_TYPE`). Shows "N/A" for runners without the option. Every runner starts with it OFF: choose X or S yourself if the runner needs it. Some runners do not work with one of the two: if you get a black screen or a crash, try the other one.
- **Darner page:** **Darner (Old Nvidia-VIctory)** has its own page under **Launch** in the sidebar instead of a runner card. **Install** has two options: **Install last** downloads the newest `darner.exe` from the runner's [releases](https://codefloe.com/TrustNo1/Darner/releases), and **Install old** lists the earlier releases so you can pick one (for example when the newest is broken); both ask for the folder with your game files and exe first; **Check for updates** tells you if there is a newer one; **Play with Framegen** starts it and its output (and an input box) appear in the page's own log. Once you are in the game, press **F1** to open the game's own settings menu.
- **Language:** English, Russian (Русский), Spanish (Español), French (Français), Turkish (Türkçe), Polish (Polski), Portuguese (Português BR) and Simplified Chinese (简体中文). Pick it with the box under the version number in the sidebar. Logs and release notes stay in English.
- **Home:** the launcher opens on Home. **Quick Play** is on the left and the **Release Notes** (open by default, collapsible) are on the right, with a **Planned / Future Updates** list under Quick Play.
- **Log input:** the Launch log and the Nvidia log always have an input box at the bottom to type to the running game.
- **Quick Play (Home):** set a runner up once (its settings open in a pop-up), then use **Check Update / Update**, **Build** and **Play**. The gear has **Change Settings**, **New Setup** and **Delete Setup**.
- **Custom Runners:** **Settings > Custom Runners** lets you add up to three runners of your own (**Custom Runner 1, 2 and 3**): paste a GitHub repository URL (without `.git`) and the launcher clones, builds and launches it like any other runner. The repository must build like a VIctory fork (`cargo build --release`, `target\release\victory.exe`). Rename them on the Launch page with the pencil on the card.
- **Save and Mods (Victory-based runners):** **Save** shows the game's save folder (`%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves`, found automatically) and **Mods** shows `%LOCALAPPDATA%\victory\mods` and what is in it. Both only open the folder; they cannot change it.
- **XCL:** XCL runs the game straight from its unpacked folder, so the launcher starts `xcl.exe run "<Game Folder>"` and uses the Game Folder setting (not the Game Executable). XCL never modifies the game folder: its writes go to an overlay. On the first start it prepares the game's shaders in its own window before the game appears; later starts reuse that cache. XCL needs the Windows SDK's DXC and the system XGameRuntime, and works only on unpacked game files you own.
- **GPU selector and recommended settings:** Every runner starts with the GPU setting OFF. Choose **AMD** or **Nvidia** in Runner Settings if you want it. The launcher applies the settings each runner's own project recommends for that card (the same settings for both when the project names no difference, for example ReVIctory has separate AMD and Nvidia settings). **Settings > Recommended Settings** shows them and what they do; your own Launch Options win over them, and they can be switched off.
- **Game output in a log file:** The game's output is written to `%LocalAppData%\AmericasLauncher\logs\game.log` and shown in the log box in batches, so the launcher can never block the game.
- **Update notice:** On startup the launcher checks for updates and shows "- New Update available" by the title and a yellow dot next to Settings.
- **Settings & Self-Update Check:** Configure your Game Folder and Game Exe paths, and check GitHub Releases for newer versions of Americas Launcher. An optional **Auto Update** switch installs new versions as soon as the launcher opens, without clicking anything.
- **Live Port Status:** Built-in tracker powered by [Portwatch VI](https://portwatch-vi.xyz/).

The **Nvidia - VIctory** page (under **Launch**):

![Americas Launcher - Nvidia - VIctory page](docs/images/nvidia-view.png)

## How to Use

This part explains how to use the launcher step by step, for people who have never used it before.

### 1. Set up your game

1. Open **Settings** in the left sidebar.
2. Pick your **Game Folder** (the folder with your unpacked game files) and your **Game Executable** (`Game.exe`).

### 2. Pick a runner

A *runner* is the program that starts your game. Go to **Launch** and click the runner card you want. The card you pick is highlighted and is used by every button on that page.

### 3. Install (download and build) the runner

Click **Install / Update** on the Launch page. The launcher does everything for you:

- It checks for the tools a runner needs (Git, Visual Studio C++ Build Tools and Rust) and installs any that are missing with `winget`. This can take several minutes the first time.
- Most runners are **source projects**: the launcher downloads the source code from GitHub or Codefloe with `git` and then **builds** it on your PC. You can follow every step in the log box at the bottom.
- When it is done, the card shows that the runner is installed, and **Check Update / Update** later gets the newest version.

### 4. Launch the game

Click **Launch Game**. A short notice appears first. Click **Stop Game** (the same button) when you want to close the game. The first time you play, the game builds its shader cache, so the second and third starts are smoother.

### How the different runners work

Most runners follow the steps above. These four work differently:

- **Darner (Old Nvidia-VIctory):** Darner has its own page under **Launch** instead of a normal card.
  - **Install last** downloads the newest `darner.exe` from its [Codefloe releases](https://codefloe.com/TrustNo1/Darner/releases). **Install old** lets you pick an earlier release, for example if the newest one has a problem.
  - Both ask for the folder with your game files first.
  - **Check for updates** tells you if there is a newer version.
  - **Play with Framegen** starts the game. Its output and an input box appear on the page.
  - Once in the game, press **F1** to open the game's own settings menu.
- **FoxHound:** FoxHound runs on its own, as a separate program. It is a sub-page of **Launch**, not a runner card.
  - **Install** downloads the FoxHound zip from its latest release and unpacks it for you.
  - **Open FoxHound** starts `Foxhound.exe`. It has its own settings window.
  - In the game, press **F1** for FoxHound's settings.
- **Leila:** Leila is downloaded as a ready-made `leila.exe`, so nothing is built.
  - Use **Install last** (the newest release) or **Install old** (pick an earlier one) on the Launch tab. You choose the folder where `leila.exe` should go.
  - **Launch** starts `leila.exe` with no extra options. Leila sets up its own game folder and settings.
  - Leila's GPU and Console buttons are turned off and cannot be changed, because Leila does not use them.
- **XCL:** XCL runs the game straight from your unpacked game folder. The game files are never changed. The first start prepares the game's shaders in its own window, so it takes longer; later starts are faster.

### Custom Runners

You can add up to three runners of your own (**Custom Runner 1, 2 and 3**):

1. Open **Settings > Custom Runners**.
2. Paste the GitHub address of the project (without `.git`).
3. The launcher downloads, builds and launches it like any other runner.
4. To give it a name you like, click the pencil on its card on the Launch page.

Your project must build the same way as a VIctory fork: `cargo build --release`, which creates `target\release\victory.exe`. Otherwise the build will fail.

### Quick Play on the Home screen

The **Home** screen opens first and has **Quick Play** on the left.

1. Click the runner's **gear** and set it up once. Its settings open in a pop-up.
2. After that, use the three buttons:
   - **Check Update / Update** gets the newest version of the runner.
   - **Build** builds it again, for example after an update.
   - **Play** starts the game with that runner.
3. The gear also has **Change Settings**, **New Setup** (set the runner up again from scratch) and **Delete Setup** (remove the saved setup).

The **Release Notes** are on the right side of Home, and the **Planned / Future Updates** list is under Quick Play.

## Supported Runners

Runners are configured in [`src/AmericasLauncher/Data/runners.json`](src/AmericasLauncher/Data/runners.json). Click any of the runner cards on the **Launch** screen to switch between them (five built-in runners and three Custom Runner slots). The "Best with" column is the hint shown on each card.

| Runner | Based On | Best with | Repository |
|---|---|---|---|
| **XCL** | Independent Xbox Series compatibility layer | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Darner (Old Nvidia-VIctory)** | VIctory fork (Nvidia) | Nvidia | [TrustNo1/Darner](https://codefloe.com/TrustNo1/Darner) (Codefloe) |
| **CGBJ - Victory Based** | VIctory fork | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **ReVIctory** | VIctory fork (AMD RDNA 4) | Both | [ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| **Leila** | Independent (prebuilt `leila.exe`, nothing is built) | Unknown | [tshadofr/Leila](https://github.com/tshadofr/Leila) |
| **Custom Runner 1 / 2 / 3** | Your own repository (builds like a VIctory fork) | Unknown | The GitHub URL you enter in **Settings > Custom Runners** |

Runners are third-party projects that the launcher builds from source on your PC. Review a runner's code before you run it. This includes Custom Runners: you choose the repository, so check its code first.

## Port Status

The **Port Status** tab fetches live data directly from **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)):

- **Overall progress · closest effort to playable:** Shows the leading build, overall percentage score, top-3 average, milestone progress (`Groundwork` → `Exe runs` → `First frame` → `Main menu` → `In the world` → `Playable` → `Complete`), and the four quality tracks (`Story progress`, `Rendering`, `Performance`, `Stability`).
- **What changed:** Displays the latest tracked updates and newly discovered community efforts.

## Settings

![Americas Launcher - Settings](docs/images/settings-view.png)

- **Game Folder & Game Executable:** Select your game directory and `.exe` file once; the launcher remembers them automatically.
- **Storage & Cache:** View how much disk space each installed runner and the VIctory shader/pipeline cache (`%LocalAppData%\victory\cache`) use, and delete any runner or clear the pipeline cache with one click.
- **In-App Updates:** Click **Check for Updates** to check GitHub Releases. When a new version is available, click **Update Now** to download, extract, and restart into the latest version automatically without visiting GitHub.

## Requirements

- Windows 10/11 (64-bit) with [winget](https://learn.microsoft.com/windows/package-manager/) (App Installer)
- A D3D12 GPU with Shader Model 6.6 and mesh shaders (XCL also needs the Windows SDK's DXC and the system XGameRuntime)
- Several GB of free disk space and an internet connection for the first setup (Visual Studio Build Tools and Rust are large)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) to build the launcher from source, or use a release build

## Linux

Download `AmericasLauncher-vX.Y.Z-linux-x64.AppImage` (or the `.tar.gz`) from the [Releases](https://github.com/isaac-btw/AmericasLauncher/releases), make it executable and run it. Both update themselves like the Windows build.

- Runners are built for Windows with [cargo-xwin](https://github.com/rust-cross/cargo-xwin) and run with GE-Proton through [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher), in the launcher's own prefix (`~/.local/share/AmericasLauncher/prefix`).
- Install sets up what is missing: Rust and cargo-xwin in your home folder; git, clang, lld and llvm through your package manager (pacman, apt, dnf or zypper; a password prompt appears). On immutable systems (SteamOS, Fedora Atomic) install those yourself, for example in a Distrobox.
- umu-launcher is used if installed, otherwise downloaded (needs `python3`). The first game start downloads [GE-Proton](https://github.com/GloriousEggroll/proton-ge-custom) (about 600 MB).
- Needs a Vulkan driver with D3D12 support (vkd3d-proton). On NVIDIA the known vkd3d-proton fixes are set automatically.
- With systemd, a game start may use the RAM that is free at that moment less 4 GB; past that it uses swap, so the rest of the system keeps its RAM. A game that also uses up the swap is stopped, and the log says so. Set `AL_KEEP_FREE_MB` in the runner's launch options to keep another amount free (`0`: no limit).
- Game data (saves, mods, caches) is in the prefix: `~/.local/share/AmericasLauncher/prefix/drive_c/users/steamuser/AppData/Local`.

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

## Usage

1. Open **Settings** from the left sidebar and select your **Game Folder** and **Game Executable** (`Game.exe`).
2. Go to **Launch** and click the runner card you want to use.
3. Click **Install / Update** to install dependencies and build the runner. Watch the integrated log box at the bottom.
4. Click **Launch Game**. A short notice appears first. *(The game collects its shader/pipeline cache while you play, so the second or third time you play it runs better.)* With **XCL**, the first start prepares the game's shaders in XCL's own window before the game appears, and later starts reuse that cache.
5. Click **Stop Game** (the same button) whenever you want to close the game.

Launcher configuration and built runner sources are stored in `%LocalAppData%\AmericasLauncher\`.

## Adding a Runner

Add an entry to `src/AmericasLauncher/Data/runners.json`:

```json
{
  "id": "example",
  "name": "Example",
  "gitUrl": "https://github.com/owner/repo.git",
  "dependencies": [
    { "name": "Git", "wingetId": "Git.Git", "check": "command:git" }
  ],
  "buildCommands": [ "cargo build --release" ],
  "exe": "target\\release\\example.exe",
  "launchArgs": "run \"{gameExe}\" --execute",
  "notes": "Optional text shown after a successful setup."
}
```

| Field | Description |
|---|---|
| `gitUrl` | Repository cloned into `%LocalAppData%\AmericasLauncher\sources\<id>` |
| `dependencies` | `winget` packages to install if missing (`command:<exe>` or `vsbuildtools`) |
| `buildCommands` | Commands run with `cmd.exe` inside the source folder |
| `exe` | Built executable, relative to the source folder |
| `recommended` | Optional recommended settings per graphics card (`amd`, `nvidia`, or `both`): `env` list of `name`/`value`/`desc`, plus optional `args` |
| `launchArgs` | Arguments for the executable (`{gameFolder}` and `{gameExe}` are replaced automatically) |

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`).

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of XCL, VIctory, or Portwatch VI — those projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
