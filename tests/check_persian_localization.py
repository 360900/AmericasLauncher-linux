#!/usr/bin/env python3
"""Check Persian translation coverage and parameter integrity without a Windows runtime."""

from collections import Counter, defaultdict
import json
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1] / "src" / "AmericasLauncher"
SERVICES = ROOT / "Services"
PLACEHOLDER = re.compile(r"\{n?\d\}")
LITERAL = re.compile(r'"(?:\\.|[^"\\])*"')


def entries(path):
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        if line.startswith(("#", "//")) or " ||| " not in line:
            continue
        source, translation = line.split(" ||| ", 1)
        yield number, source, translation


persian = list(entries(SERVICES / "Localizer.Fa.cs"))
keys = {source.casefold() for _, source, _ in persian}
trimmed_keys = {key.strip() for key in keys}
problems = []
translations = defaultdict(set)
for number, source, translation in persian:
    if not translation:
        problems.append(f"Localizer.Fa.cs:{number}: empty translation for {source!r}")
    if Counter(PLACEHOLDER.findall(source)) != Counter(PLACEHOLDER.findall(translation)):
        problems.append(f"Localizer.Fa.cs:{number}: placeholders differ for {source!r}")
    translations[source.casefold()].add(translation)
for source, variants in translations.items():
    if len(variants) > 1:
        problems.append(f"Conflicting translations for {source!r}: {sorted(variants)!r}")

for _, source, _ in entries(SERVICES / "Localizer.Zh.cs"):
    if source.casefold() not in keys:
        problems.append(f"Missing existing translation key: {source!r}")

# These settings are built from records in C#, rather than visible strings in XAML.
for filename, fields in (("CnfSettings.cs", (1, 2)), ("NvOtherSettings.cs", (0, 2, 3))):
    for number, line in enumerate((ROOT / "Models" / filename).read_text(encoding="utf-8").splitlines(), 1):
        if "new(" not in line:
            continue
        literals = LITERAL.findall(line)
        for field in fields:
            if field >= len(literals):
                continue
            source = json.loads(literals[field])
            if source and source.casefold() not in keys:
                problems.append(f"{filename}:{number}: missing label or help: {source!r}")

# Proper names and language names are intentionally displayed in their original form.
unchanged = {
    "%LocalAppData%\\darner\\cache", "AMERICAS LAUNCHER", "Americas Launcher", "CNF", "DLSS", "Darner",
    "Català", "Galego", "English", "Español", "FoxHound", "Français", "Italiano", "Polski", "Português (BR)", "ReVIctory",
    "Series S", "Series X", "Xbox Series X", "Deutsch", "Nederlands", "Română", "Linux", "Windows-AMD", "Windows-Nvidia",
    "Windows-Arc", "Larp-CNF", "Larp Based", "Vodka", "Gimzzy", "Runtime", "%LocalAppData%\\larp\\cache",
}
# Names of runners, mods and apps.
unchanged |= {"MiniXS", "Steam", "Kerosene", "Menyoo DX12", "SumoNoir Achievements"}
for filename in ("MainWindow.xaml", "KeybindsWindow.xaml"):
    for element in ET.parse(ROOT / filename).iter():
        for attribute in ("Text", "Content", "Header", "ToolTip", "Title"):
            source = element.get(attribute, "")
            if (not source or source.startswith(("{", "http://", "https://")) or source in unchanged
                    or ".xyz" in source or not re.search(r"[A-Za-z]{3}", source)):
                continue
            if source.casefold() not in keys and source.strip().casefold() not in trimmed_keys:
                problems.append(f"{filename}: missing {attribute}: {source!r}")

if problems:
    print("\n".join(problems), file=sys.stderr)
    sys.exit(1)
print(f"Persian localization checks passed: {len(persian)} entries, placeholders, settings and XAML coverage.")
