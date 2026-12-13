# Known issues

The questions that are asked most, with their answers. Please read this before you open an issue, and update the launcher first: many problems are fixed in a newer release.

## Install and build

**Which systems does it run on?**
64-bit Linux with a D3D12-capable GPU and a Vulkan driver that vkd3d-proton works with. See [Installation](../README.md#installation).

**The build tools are not installed on SteamOS or Fedora Atomic.**
These systems do not let the launcher install packages. Install the tools yourself, for example in a Distrobox. See [What the launcher sets up for you](../README.md#what-the-launcher-sets-up-for-you).

**The launcher asks for my password.**
The first install of a runner adds missing build tools through your package manager (pacman, apt, dnf or zypper), which needs it.

**"Unable to create prefix" (umu-run exit code 120).**
Check the free disk space and the network connection, then try again. The first game start downloads GE-Proton (about 600 MB). ([#56](https://github.com/isaac-btw/AmericasLauncher-linux/issues/56))

**Where are the `.cmd` scripts a guide mentions?**
They belong to the Windows release of a runner. You can still choose a Windows platform for Larpcity (Community). ([#47](https://github.com/isaac-btw/AmericasLauncher-linux/issues/47))

## Running

**Where are the saves, mods and caches?**
In the launcher's Proton prefix: `~/.local/share/AmericasLauncher/prefix/drive_c/users/steamuser/AppData/Local`. The **Save** page shows each runner's folder and opens it.

**The game is stopped for using too much memory.**
With systemd a game may use the RAM that is free at its start less 4 GB, then swap. Set `AL_KEEP_FREE_MB` in the runner's launch options to keep another amount free (`0`: no limit).

## Steam

**Adding a runner to Steam does not work with the Flatpak Steam.**
A Flatpak Steam cannot start programs outside its sandbox. Use Steam from your distribution's packages or Valve's installer.

## Still stuck?

Open a [question](https://github.com/isaac-btw/AmericasLauncher-linux/issues/new?template=question.yml) or ask on [Discord](https://discord.gg/NSMRVUbHmJ). Say which launcher version, distribution and runner you use, and paste the text from the launcher's log box.
