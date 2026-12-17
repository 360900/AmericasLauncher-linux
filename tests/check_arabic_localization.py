#!/usr/bin/env python3
"""Check Arabic translation coverage, parameter integrity and right-to-left wiring without a Windows runtime."""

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
ARABIC = re.compile(r"[؀-ۿ]")
# Letters that exist in Persian but not in Arabic: a sign a line was copied from the Persian file.
PERSIAN_ONLY = re.compile(r"[پچژگکی]")


def entries(path):
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        if line.startswith(("#", "//")) or " ||| " not in line:
            continue
        source, translation = line.split(" ||| ", 1)
        yield number, source, translation


arabic = list(entries(SERVICES / "Localizer.Ar.cs"))
keys = {source.casefold() for _, source, _ in arabic}
trimmed_keys = {key.strip() for key in keys}
problems = []
translations = defaultdict(set)
for number, source, translation in arabic:
    where = f"Localizer.Ar.cs:{number}"
    if not translation.strip():
        problems.append(f"{where}: empty translation for {source!r}")
    if Counter(PLACEHOLDER.findall(source)) != Counter(PLACEHOLDER.findall(translation)):
        problems.append(f"{where}: placeholders differ for {source!r}")
    if source.count("\\n") != translation.count("\\n"):
        problems.append(f"{where}: line breaks differ for {source!r}")
    if (source[:1].isspace(), source[-1:].isspace()) != (translation[:1].isspace(), translation[-1:].isspace()):
        problems.append(f"{where}: leading or trailing space differs for {source!r}")
    if PERSIAN_ONLY.search(translation):
        problems.append(f"{where}: Persian letters in the Arabic text: {translation!r}")
    translations[source.casefold()].add(translation)
for source, variants in translations.items():
    if len(variants) > 1:
        problems.append(f"Conflicting translations for {source!r}: {sorted(variants)!r}")

# Every text another language translates must have an Arabic translation too.
for other in sorted(SERVICES.glob("Localizer.*.cs")):
    if other.name == "Localizer.Ar.cs":
        continue
    for _, source, _ in entries(other):
        if source.casefold() not in keys:
            problems.append(f"Missing key also translated in {other.name}: {source!r}")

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
    "Series S", "Series X", "Xbox Series X", "Deutsch", "Nederlands", "Linux", "Windows-AMD", "Windows-Nvidia", "Larp-CNF", "Larp Based", "Vodka", "Gimzzy", "Windows-Arc", "%LocalAppData%\\larp\\cache",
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

# The language must be selectable, loaded and laid out right to left.
localizer = (SERVICES / "Localizer.cs").read_text(encoding="utf-8")
for needed in ('Arabic = "ar"', "Arabic => ArData", "Language is Persian or Arabic", "ArData,"):
    if needed not in localizer:
        problems.append(f"Localizer.cs: missing {needed!r}")
if 'Tag="ar"' not in (ROOT / "MainWindow.xaml").read_text(encoding="utf-8"):
    problems.append("MainWindow.xaml: Arabic is missing from the language box")
untranslated = [source for _, source, translation in arabic
                if not ARABIC.search(translation) and re.search(r"[A-Za-z]{4}", source) and translation == source]
if len(untranslated) > 60:
    problems.append(f"Too many lines left in English ({len(untranslated)})")

if problems:
    print("\n".join(problems), file=sys.stderr)
    sys.exit(1)
print(f"Arabic localization checks passed: {len(arabic)} entries, placeholders, settings, XAML coverage and RTL wiring.")
