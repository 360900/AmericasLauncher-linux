<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>BUY ME A COFFEE</b></a></h1>
<p align="center"><b>You can buy me a coffee to support and develop Americas Launcher. Remember, the Launcher is free and will always remain free!</b></p>

**English** | [Türkçe](readme/README.tr.md) | [Русский](readme/README.ru.md) | [中文](readme/README.zh.md) | [Español](readme/README.es.md) | [Italiano](readme/README.it.md) | [Polski](readme/README.pl.md) | [Português (BR)](readme/README.pt-BR.md) | [हिन्दी](readme/README.hi.md) | [Українська](readme/README.uk.md) | [Français](readme/README.fr.md)

**Linux Build:** 🚧 Work in progress &nbsp;·&nbsp;

**Windows Build:** ✅ Working ([AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher)) &nbsp;·&nbsp;

**Mac Build:** ✅ Supported, maintained by [JzM1ckey](https://github.com/JzM1ckey): [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

# Americas Launcher (Linux)

A launcher that sets up, updates, builds and launches Xbox Series X|S compatibility layers on Linux, with live port progress tracking built in.

> This project is intended **only for games you legally own**, unpacked on your own PC. Americas Launcher does **not** include, download, or distribute games, keys, or console SDK files.

## Requirements

- A 64-bit Linux desktop with a D3D12-capable GPU (Shader Model 6.6 and mesh shaders)
- Wine or Proton, and [distrobox](https://distrobox.it/) for building the Victory runners
- [.NET 8 SDK](https://dotnet.microsoft.com/download) to build the launcher from source, or use a release build
- Several GB of free disk space and an internet connection for the first setup

## Install the Linux helper

Runners that need Wine/Proton run through a small helper script on the Linux side. Copy it to your home folder once:

```bash
cp linux/americas-bridge.sh ~/americas-bridge.sh
chmod +x ~/americas-bridge.sh
```

The launcher uses it for git updates, distrobox builds and starting the game. Review the script before you run it.

## Building the Launcher

```bash
git clone https://github.com/isaac-btw/AmericasLauncher-linux.git
cd AmericasLauncher-linux/src/AmericasLauncher
dotnet run
```

To create a release build:

```bash
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

## How to Use

1. Open **Settings** and select your **Game Folder** and **Game Executable**.
2. Go to **Launch** and pick a runner card. The card you pick is used by every button on that page.
3. Click **Install / Update**. The log box at the bottom shows every step.
4. Click **Launch Game**. Click **Stop Game** (the same button) to close the game.

The first time you play, the game builds its shader cache, so the second and third starts are smoother.

## Supported Runners

Runners are configured in [`src/AmericasLauncher/Data/runners.json`](src/AmericasLauncher/Data/runners.json).

| Runner | Based On | Repository |
|---|---|---|
| **Linux - Bazzite (corgi)** | VIctory fork, built and run through the Linux helper | [BrayanOfficiel/VIctory-linux](https://github.com/BrayanOfficiel/VIctory-linux) |

Runners are third-party projects that the launcher builds from source on your PC. Review a runner's code before you run it.

## Port Status

The **Port Status** tab fetches live data from **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)).

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`).

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization, endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is also not affiliated with the developers of XCL, VIctory, or Portwatch VI. Use of pirated or leaked content is not supported.
