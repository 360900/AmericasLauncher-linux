# Running Americas Launcher on Linux (Wine / Proton)

The launcher is a Windows app. On Linux it runs under Wine or Proton, and the Bazzite runner is driven by a
helper script that runs on the Linux side.

## Setup

1. Make a Wine or Proton prefix for the launcher and install the .NET 8 Desktop Runtime into it
   (for example with `winetricks dotnetdesktop8`).
2. Run the published launcher (`AmericasLauncher.exe`) with that prefix.
3. Copy the helper script to your home folder once:

   ```bash
   cp linux/americas-bridge.sh ~/americas-bridge.sh
   chmod +x ~/americas-bridge.sh
   ```

4. Pick the **Linux - Bazzite (corgi)** runner on the Launch page. Its update, build and play steps run through
   `~/americas-bridge.sh`. Review the script before you run it: it kills processes and stops the Wine server
   used by the game.

Windows runners (XCL, Darner, CGBJ, ReVIctory, Leila, Custom Runners) need MSVC and the Windows SDK, so they
run only where those are installed inside the prefix. Prebuilt runners such as Leila usually work.
