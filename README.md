<p align="center">
  <img src="docs/images/banner.svg" alt="Americas Launcher: the native launcher for Linux" width="100%">
</p>

<p align="center">
  <b><a href="https://github.com/isaac-btw/AmericasLauncher-linux/releases/latest">Download the latest release</a></b> &nbsp;|&nbsp;
  <b><a href="#how-to-use">How to use</a></b> &nbsp;|&nbsp;
  <b><a href="https://github.com/isaac-btw/AmericasLauncher-linux/releases">What's new</a></b>
</p>

<p align="center">
  <a href="https://github.com/isaac-btw/AmericasLauncher-linux/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/isaac-btw/AmericasLauncher-linux?label=release&labelColor=3a3a3a&color=c42b1c"></a>
  <img alt="Platform: Linux x86-64" src="https://img.shields.io/badge/Linux-x86--64-0067c0?labelColor=3a3a3a">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512bd4?labelColor=3a3a3a">
  <a href="LICENSE"><img alt="License" src="https://img.shields.io/github/license/isaac-btw/AmericasLauncher-linux?labelColor=3a3a3a&color=c42b1c"></a>
  <a href="https://discord.gg/NSMRVUbHmJ"><img alt="Discord" src="https://img.shields.io/badge/Discord-join%20us-5865f2?logo=discord&logoColor=white&labelColor=3a3a3a"></a>
</p>

<p align="center">
  <a href="https://github.com/isaac-btw/AmericasLauncher-linux/issues/new/choose">Report a bug</a> &nbsp;|&nbsp;
  <a href="#installation">Installation</a> &nbsp;|&nbsp;
  <a href="https://github.com/isaac-btw/AmericasLauncher">Windows launcher</a>
</p>

<p align="center">
  Americas Launcher sets up, updates, builds and launches the runners for the game on your own PC, with live port progress tracking built in.
</p>

> [!IMPORTANT]
> This project is intended **only for games you legally own**, unpacked on your own PC. Americas Launcher does **not** include, download, or distribute games, keys, or console SDK files.

<table align="center">
  <tr>
    <td align="center" width="33%" valign="top">
      <b>Windows</b><br>
      <img alt="Windows: working" src="https://img.shields.io/badge/status-working-2ea44f?labelColor=3a3a3a"><br>
      <a href="https://github.com/isaac-btw/AmericasLauncher">AmericasLauncher</a>
    </td>
    <td align="center" width="33%" valign="top">
      <b>Linux</b> (this repository)<br>
      <img alt="Linux: working" src="https://img.shields.io/badge/status-working-2ea44f?labelColor=3a3a3a"><br>
      Maintained by <a href="https://github.com/crypticcfrost">crypticcfrost</a>
    </td>
    <td align="center" width="33%" valign="top">
      <b>macOS</b><br>
      <img alt="macOS: working" src="https://img.shields.io/badge/status-working-2ea44f?labelColor=3a3a3a"><br>
      <a href="https://github.com/JzM1ckey/AmericasLauncher-MacOS">AmericasLauncher-MacOS</a>, maintained by <a href="https://github.com/JzM1ckey">JzM1ckey</a>
    </td>
  </tr>
</table>

<h3 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher">BUY ME A COFFEE</a></h3>
<p align="center"><b>You can buy me a coffee to support and develop Americas Launcher. Remember, the Launcher is free and will always remain free!</b></p>
<p align="center"><b><a href="https://github.com/isaac-btw/AmericasLauncher/blob/main/docs/bnb-wallet.txt">BNB Smart Chain wallet (BEP-20)</a></b> (Only for AI membership purchases.)</p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">BUY ME A BEER</a></h3>
<p align="center"><b>Game running on Linux? Cheers! The Linux port's next round can be on you.</b></p>

<p align="center">
  <b>English</b> | <a href="readme/README.tr.md">Türkçe</a> | <a href="readme/README.ru.md">Русский</a> | <a href="readme/README.zh.md">中文</a> | <a href="readme/README.es.md">Español</a> | <a href="readme/README.it.md">Italiano</a> | <a href="readme/README.pl.md">Polski</a> | <a href="readme/README.pt-BR.md">Português (BR)</a> | <a href="readme/README.hi.md">हिन्दी</a> | <a href="readme/README.uk.md">Українська</a> | <a href="readme/README.fr.md">Français</a> | <a href="readme/README.th.md">ไทย</a>
</p>

<p align="center">
  <a href="#screenshots">Screenshots</a> ·
  <a href="#installation">Installation</a> ·
  <a href="#features">Features</a> ·
  <a href="#how-to-use">How to use</a> ·
  <a href="#reference">Reference</a> ·
  <a href="#building-from-source">Building</a> ·
  <a href="#license">License</a>
</p>

---

## Screenshots

Everything is managed from the sidebar: **Home**, **Launch Game**, **Other Runners**, **Save**, **Mods**, **Runtime**, **Port Status** and **Settings**.

<p align="center">
  <img src="docs/images/home-view.png" alt="Americas Launcher: Home" width="100%">
</p>

<table>
  <tr>
    <td width="50%"><img src="docs/images/cnf-view.png" alt="Americas Launcher: Launch Game & Runners"><br><sub><b>Launch Game</b>: PengVIn, Vodka, Vodka Continued, Darner, CNF and more</sub></td>
    <td width="50%"><img src="docs/images/settings-view.png" alt="Americas Launcher: Settings"><br><sub><b>Settings</b>: launcher settings, game paths, Proton presets, Steam and storage</sub></td>
  </tr>
</table>

## Installation

### What you need

| Requirement | Details |
|---|---|
| **A PC** | 64-bit Linux (x86-64) with a D3D12-capable GPU and a Vulkan driver with D3D12 support ([vkd3d-proton](https://github.com/HansKristian-Work/vkd3d-proton)) |
| **Disk and network** | Several GB of free disk space and an internet connection for the first setup |
| **Your own game files** | Unpacked in a folder on your PC |

### What the launcher sets up for you

The first **Install** of a runner fetches whatever is missing, so you do not have to prepare these:

| Tool | Used for | How it is installed |
|---|---|---|
| Rust and [cargo-xwin](https://github.com/rust-cross/cargo-xwin) | Building the Windows runners on Linux | Into your home folder |
| git, clang, lld, llvm | The build tools (plus `clang-tools` on Debian and Ubuntu) | Through your package manager: pacman, apt, dnf or zypper. A password prompt appears. |
| [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher) | Running the runners with Proton | Used if installed, otherwise downloaded (needs `python3`) |
| [GE-Proton](https://github.com/GloriousEggroll/proton-ge-custom) | The Proton version the runners run with | Downloaded on the first game start (about 600 MB) |
| `winetricks` | Larpcity (Community)'s Linux build | Installed like the other tools |

> [!NOTE]
> On immutable systems (SteamOS, Fedora Atomic) install the package-manager tools yourself, for example in a Distrobox.

### Install and start

1. Download `AmericasLauncher-vX.Y.Z-linux-x64.AppImage` (or the `.tar.gz`) from the [Releases](https://github.com/isaac-btw/AmericasLauncher-linux/releases/latest).
2. Make it executable and run it:

   ```bash
   chmod +x AmericasLauncher-*-linux-x64.AppImage
   ./AmericasLauncher-*-linux-x64.AppImage
   ```

   Or, with the `.tar.gz`:

   ```bash
   tar -xzf AmericasLauncher-*-linux-x64.tar.gz
   ./AmericasLauncher-*-linux-x64/AmericasLauncher
   ```

3. Follow [How to use](#how-to-use): pick your Game Folder, choose a runner and press **Install**.

Both builds update themselves like the Windows build.

### Shortcuts and uninstalling

- **App menu:** Settings > General > **Show in application menu** adds the launcher and its icon to your desktop's menu.
- **Game shortcuts:** the **Shortcut** button on a runner puts a one-click start of the game in the application menu, on the Desktop or both.
- **Uninstall PengVIn:** the **Uninstall** button on its page removes the program and keeps your saves, mods and settings.
- **Uninstall the launcher:** Settings > General > **Uninstall Americas Launcher** removes the program, its menu entry and shortcuts. Its data (runners, save backups, and the Proton prefix with your saves and mods) is kept unless you tick **Also delete the launcher's data**.

<details>
<summary><b>How runners run on Linux</b></summary>

&nbsp;

- **Not offered on Linux:** Vodka-RDNA, Larp More Better, Coroq, Tequila and VIctory - SandBar. They are Windows programs whose projects ask for Windows or say nothing of Linux, and no Linux player has reported them running.
- Runners are built for Windows with [cargo-xwin](https://github.com/rust-cross/cargo-xwin) and run with GE-Proton through [umu-launcher](https://github.com/Open-Wine-Components/umu-launcher), in the launcher's own prefix (`~/.local/share/AmericasLauncher/prefix`).
- On NVIDIA the known vkd3d-proton fixes are set automatically.
- With systemd, a game start may use the RAM that is free at that moment less 4 GB; past that it uses swap, so the rest of the system keeps its RAM. A game that also uses up the swap is stopped, and the log says so. Set `AL_KEEP_FREE_MB` in the runner's launch options to keep another amount free (`0`: no limit).
- Game data (saves, mods, caches) is in the prefix: `~/.local/share/AmericasLauncher/prefix/drive_c/users/steamuser/AppData/Local`.
- Larpcity (Community): **Install old** also lists its Linux builds. Play starts their `linux/run.sh`, which picks a Proton (Steam's or GE-Proton) and uses its own prefix in `~/.local/share/larp`; saves and settings stay in the CNF folder.

</details>

## Features

<table>
  <tr>
    <td width="50%" valign="top"><b>🏠 Home</b><br>All-in-one front page with <b>Quick Play</b>, <b>Play time</b>, <b>Recommended Runners for now</b> per graphics card and <b>Planned / Future Updates</b>. First-start <b>Welcome Setup</b> guides new installs.</td>
    <td width="50%" valign="top"><b>🚀 Launch Game & Other Runners</b><br>Dedicated cards for <b>Vodka</b>, <b>Vodka Continued</b>, <b>Darner</b>, <b>CNF</b>, <b>FoxHound</b>, <b>ReVIctory</b>, <b>PengVIn</b> (native Linux, AMD Radeon) and custom VIctory forks.</td>
  </tr>
  <tr>
    <td valign="top"><b>💾 Save & Shared Saves</b><br>Three-tab layout (<b>Backups</b>, <b>Library</b>, <b>Folders</b>) with automatic save backups and <b>Shared Saves</b> across runners using POSIX symlinks.</td>
    <td valign="top"><b>🧩 Mods & Port Status</b><br>Two-column mod browser with group tabs (Trainers, PC Specific and Fixes, Phone Apps, Multiplayer), <b>Check updates for all mods</b>, <b>VI:MP Servers</b> and <b>Portwatch</b> plus live progress from <a href="https://portwatch-vi.xyz/">Portwatch VI</a>.</td>
  </tr>
  <tr>
    <td valign="top"><b>⚙️ Settings & Proton Presets</b><br>Category-based settings for game paths, <b>Proton presets</b> (Proton, NVIDIA, AMD RADV, universal Larp library paths), Steam shortcuts, MangoHud, themes (Dark/Light) and storage.</td>
    <td valign="top"><b>🧾 Integrated log & Runtime</b><br>Batched, ANSI-colored embedded console and native C# runtime downloader (SHA-256 verified, no PowerShell required).</td>
  </tr>
  <tr>
    <td valign="top"><b>🔔 Update notice</b><br>On startup the launcher checks for updates and shows "New Update available" next to the title. An optional <b>Auto Update</b> switch installs new versions as soon as the launcher opens.</td>
    <td valign="top"><b>🌍 Languages</b><br>18 languages supported (including RTL layouts for Arabic and Persian). Pick your language in Settings or during Welcome Setup.</td>
  </tr>
</table>

## How to use

**1. Set up your game.** Open **Settings** in the left sidebar. Pick your **Game Folder** (the folder with your unpacked game files) and your **Game Executable**.

**2. Pick a runner.** Open **Launch** in the sidebar and choose the tab you want: **Darner**, **FoxHound**, **ReVIctory** or **CNF**.

**3. Install and play.** Each tab has its own **Install** / **Check for updates** and **Play** buttons. Read the log box at the bottom of the page to follow what the launcher is doing. Click **Stop** (or **Stop Game**) to close the game.

**4. Quick Play (optional).** On **Home**, **Quick Play** lets you set one runner up once, then use **Check Update / Update**, **Build** and **Play** from the front page. The gear has **Change Settings**, **New Setup** and **Delete Setup**.

## Reference

### The Launch tabs

| Tab | What it does |
|---|---|
| **Darner** | Darner (Old Nvidia-VIctory) has its own page with **Install last** (newest `darner.exe` from the [releases](https://git.gtahub.st/TrustNo1/Darner/releases)) and **Install old** (pick an earlier release). **Check for updates** tells you if there is a newer one, and **Play with Framegen** starts the game. Once in the game, press **F1** for the game's own settings menu. |
| **FoxHound** | Runs as a separate program. **Install** downloads its zip from the latest release and unpacks it. **Open FoxHound** starts `Foxhound.exe`, which has its own settings window. |
| **ReVIctory** | Has its own page under **Launch**, with the same install, update and play steps as the other tabs. |
| **CNF** | Has three models, described below. |
| **PengVIn** | A [native Linux runner](https://radicle.network/nodes/oak.radicle.garden/rad%3Az2K8fticzSEZb5PF9YDFk2GHY3V3b), so it does not use Proton. It needs an x86-64 CPU with AVX2 and an AMD Radeon RX (RDNA 2 to 4) card. NVIDIA support is a preview that can freeze or restart the whole PC, and the launcher warns first. **Install** runs PengVIn's own installer in a terminal; **Check for updates**, **Update**, **Play** and **Game Settings** work from the launcher. Your Game Folder needs `game_scarlett_master.exe` and `shaders.rpf`. |

### CNF: the three models

The CNF page has three cards at the top, from left to right. Click a card to open its steps and log below it. Click the same card again to hide them. Only one model is open at a time.

| Model | What it is |
|---|---|
| **Original CNF** (`original CNF build`) | The original CNF build. Its folder is `%LOCALAPPDATA%\CNF-Larp` by default. |
| **Community CNF-Larp** (`Community CNF-Larp`) | A separate runner in `%LOCALAPPDATA%\CNF-Larp-Community`. **Install last** selects the Windows NVIDIA package from [gamingwithhomie/larp](https://github.com/gamingwithhomie/larp) (either `-windows-nvidia-FULL.zip` or `-windows-FULL.zip`). Use **Install old** to select an explicitly tagged `-amd` preview. The launcher skips Linux and UPDATE archives. |
| **Larp-AMD** (`Community Larp for AMD Gpu`) | A separate runner in `%LOCALAPPDATA%\CNF-Larp-AMD`. It installs the release zip from [iceboerg00/larp-amd](https://github.com/iceboerg00/larp-amd). Update zips are skipped. |

Each model has the same three steps:

1. **Get the runner:** **Install** (the newest release, or **Install old** to pick an earlier one), **Check for updates** and the **GitHub** button. The gear icon at the top right has **Move CNF folder**, **Set default folder** and **Check manually added CNF** (Original CNF only).
2. **Play:** **Play Series S**, **Play Series X** and **Stop**. These run `series-s.cmd` or `series-x.cmd` in the runner's folder.
3. **Game settings:** The options of the game's F10 menu. Each change is written to `settings.ini` at once.

Below the steps is the log box with an input line at the bottom, so you can type into the running game.

Every install of a CNF model runs `configure.cmd` afterwards, and the Game Folder is filled in automatically. Install also keeps your save progress: files in `data` and `mods` that already exist are never overwritten or deleted. Only new files from the zip are added.

Saves are on the **Save** page, in a card for each model (closed by default). Each card shows its own model's save folder.

### Recommended runners

The Home screen lists the runners recommended for each graphics card:

| Graphics card | Runners |
|---|---|
| **NVIDIA** | Community CNF-Larp, Original CNF, Darner |
| **AMD** | Larp-AMD, ReVIctory, Community CNF-Larp |

### Runners list

<details>
<summary><b>All runners and where they come from</b></summary>

&nbsp;

| Runner | Link |
|---|---|
| Darner (Old Nvidia-VIctory) | [git.gtahub.st/TrustNo1/Darner](https://git.gtahub.st/TrustNo1/Darner) |
| FoxHound | [git.gtahub.st/github/readmet3xt-lab--foxhound](https://git.gtahub.st/github/readmet3xt-lab--foxhound) |
| ReVIctory | [github.com/ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| CNF (Original) | [git.gtahub.st/recklessfish/CNF-Larp](https://git.gtahub.st/recklessfish/CNF-Larp) |
| Community CNF-Larp | [github.com/gamingwithhomie/larp](https://github.com/gamingwithhomie/larp) |
| Larp-AMD | [github.com/iceboerg00/larp-amd](https://github.com/iceboerg00/larp-amd) |
| Leila | [github.com/tshadofr/Leila](https://github.com/tshadofr/Leila) |
| PengVIn (native Linux) | [Radicle: rad:z2K8fticzSEZb5PF9YDFk2GHY3V3b](https://radicle.network/nodes/oak.radicle.garden/rad%3Az2K8fticzSEZb5PF9YDFk2GHY3V3b) |
| Custom Runner 1, 2, 3 | The GitHub address you enter in Settings > Custom Runners |

</details>

### Save and Mods

- **Save** has three tabs: **Backups** (auto-backup history & restore), **Library** (downloadable saves with search), and **Folders** (runner save folders + **Shared Saves** toggle via POSIX symlinks).
- **Mods** is grouped into tabs: **Trainers** (World Smith, MK Trainer, **Kerosene**, **ViceX**, **Vise Mod**, **Modmee**, **Custom Radio with VISE**), **PC Specific and Fixes** (**Exit Game**, **Skip Player Inputs**, **JF PC Native Controls**, **Achievements**, **x3GPS**, **TrueKeys**, **VarIable Weather**, VR Mod, No Star Glare, VI-Snow, All Garages99, x3Inferno), **Phone Apps** (**Leonida**, **PandaMart**, **Ober Driver**, AuxVI, Help Me-911) and **Multiplayer** (**VI:MP** + **Servers**, **Menyoo DX12**, Sawgrass), alongside **Folders** and **Portwatch**. Mods on Windows that install with their own PowerShell scripts or installer programs (Superhero, Vice Living, Real Brands, iPhone, Real Car Logos, Welcome to Miami) are not offered on Linux.

### Port Status

The **Port Status** tab fetches live data from **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)). It shows the overall progress, the milestones and the latest tracked updates.

### Settings

| Setting | What it does |
|---|---|
| **Check for Updates** | Checks GitHub Releases for a newer launcher version. **Auto Update** installs new versions when the launcher opens. |
| **Game Folder & Game Executable** | Select your game folder and `.exe` file once. The launcher remembers them. |
| **Custom Runners** | Add up to three runners of your own. Paste a GitHub repository URL (without `.git`). The repository must build like a VIctory fork (`cargo build --release`, `target\release\victory.exe`). |
| **Runners** | The GitHub addresses of the runners. Click one to open its page in your browser. |
| **Recommended Settings & Launch Options** | What each runner's project recommends, plus **Proton presets...** (Proton optimizations, NVIDIA, AMD RADV, and universal Larp library paths via `Proton.WinPath`). Your own launch options win over the recommended ones. |
| **Storage & Cache** | Shows the disk space used by installed runners and the shader cache. **Cool Start (Reset)** removes all installed runners, the pipeline cache, the CNF runner folders and the ReVIctory folder, and clears the saved install state. Your Game Folder and Game Executable settings are kept. |
| **Review Before Build** | Splits Install / Update into two steps: **Update Source** downloads the runner's code without building it, and **Build** builds the downloaded code. This lets you check the code before it is built. |

## Building from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/isaac-btw/AmericasLauncher-linux.git
cd AmericasLauncher-linux
dotnet run --project src/AmericasLauncher.Linux
```

To build the AppImage and the `.tar.gz`:

```bash
packaging/linux/build.sh <version>
```

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`).

## Disclaimer

> [!WARNING]
> Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of VIctory, ReVIctory or Portwatch VI. Those projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
