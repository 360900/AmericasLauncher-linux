#!/usr/bin/env bash
# Builds the Linux release: dist/AmericasLauncher-v<version>-linux-x64.tar.gz and .AppImage
# (the file names the launcher's self-update looks for). Usage: packaging/linux/build.sh 2.1.5
set -euo pipefail
version=${1:?version, e.g. 2.1.5}
root=$(cd "$(dirname "$0")/../.." && pwd)
here=$root/packaging/linux
out=$root/dist
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
name=AmericasLauncher-v$version-linux-x64

dotnet publish "$root/src/AmericasLauncher.Linux/AmericasLauncher.Linux.csproj" -c Release -r linux-x64 --self-contained true \
  -p:Version="$version" -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none \
  -o "$work/$name"

mkdir -p "$out"
tar -C "$work" -czf "$out/$name.tar.gz" "$name"

app=$work/AppDir
mkdir -p "$app/usr/bin"
cp -r "$work/$name/." "$app/usr/bin/"
cp "$here/americas-launcher.desktop" "$app/"
if im=$(command -v magick || command -v convert); then
  "$im" "$root/src/AmericasLauncher/assets/logo.png" -resize 256x256 -background none -gravity center -extent 256x256 "$app/americas-launcher.png"
else
  cp "$root/src/AmericasLauncher/assets/logo.png" "$app/americas-launcher.png"
fi
ln -s usr/bin/AmericasLauncher "$app/AppRun"

tool=${APPIMAGETOOL:-$work/appimagetool}
if [ ! -x "$tool" ]; then
  curl -fsSL -o "$tool" https://github.com/AppImage/appimagetool/releases/download/continuous/appimagetool-x86_64.AppImage
  chmod +x "$tool"
fi
ARCH=x86_64 APPIMAGE_EXTRACT_AND_RUN=1 "$tool" --no-appstream "$app" "$out/$name.AppImage"
