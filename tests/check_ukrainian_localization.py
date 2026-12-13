#!/usr/bin/env python3
"""Check Ukrainian translation coverage, parameter integrity and language wiring without a Windows runtime."""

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
CYRILLIC = re.compile(r"[\u0400-\u04ff]")
# Letters that exist in Russian but not in Ukrainian: a sign a line was copied from the Russian file.
RUSSIAN_ONLY = re.compile(r"[ыэъёЫЭЪЁ]")


def entries(path):
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        if line.startswith(("#", "//")) or " ||| " not in line:
            continue
        source, translation = line.split(" ||| ", 1)
        yield number, source, translation


ukrainian = list(entries(SERVICES / "Localizer.Uk.cs"))
keys = {source.casefold() for _, source, _ in ukrainian}
trimmed_keys = {key.strip() for key in keys}
problems = []
translations = defaultdict(set)
for number, source, translation in ukrainian:
    where = f"Localizer.Uk.cs:{number}"
    if not translation.strip():
        problems.append(f"{where}: empty translation for {source!r}")
    if Counter(PLACEHOLDER.findall(source)) != Counter(PLACEHOLDER.findall(translation)):
        problems.append(f"{where}: placeholders differ for {source!r}")
    if source.count("\\n") != translation.count("\\n"):
        problems.append(f"{where}: line breaks differ for {source!r}")
    if (source[:1].isspace(), source[-1:].isspace()) != (translation[:1].isspace(), translation[-1:].isspace()):
        problems.append(f"{where}: leading or trailing space differs for {source!r}")
    if RUSSIAN_ONLY.search(translation):
        problems.append(f"{where}: Russian letters in the Ukrainian text: {translation!r}")
    translations[source.casefold()].add(translation)
for source, variants in translations.items():
    if len(variants) > 1:
        problems.append(f"Conflicting translations for {source!r}: {sorted(variants)!r}")

# Switching back to English maps each translated text to one English original, so two different
# English texts must not share a Ukrainian text, here or in another language's table.
def plain(rows):
    return [(s.strip().casefold(), t.strip().casefold()) for _, s, t in rows if not PLACEHOLDER.search(s)]
owners = defaultdict(set)
for source, translation in plain(ukrainian):
    owners[translation].add(source)
for translation, sources in owners.items():
    if len(sources) > 1:
        problems.append(f"Same Ukrainian text for different English texts: {sorted(sources)!r} -> {translation!r}")
for other in sorted(SERVICES.glob("Localizer.*.cs")):
    if other.name == "Localizer.Uk.cs":
        continue
    for source, translation in plain(entries(other)):
        if translation in owners and source not in owners[translation] and CYRILLIC.search(translation):
            problems.append(f"{other.name} uses {translation!r} for {source!r}, Ukrainian for {sorted(owners[translation])!r}")

# Every text another language translates must have a Ukrainian translation too.
for other in sorted(SERVICES.glob("Localizer.*.cs")):
    if other.name == "Localizer.Uk.cs":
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
for filename in ("MainWindow.xaml", "KeybindsWindow.xaml"):
    for element in ET.parse(ROOT / filename).iter():
        for attribute in ("Text", "Content", "Header", "ToolTip", "Title"):
            source = element.get(attribute, "")
            if (not source or source.startswith(("{", "http://", "https://")) or source in unchanged
                    or ".xyz" in source or not re.search(r"[A-Za-z]{3}", source)):
                continue
            if source.casefold() not in keys and source.strip().casefold() not in trimmed_keys:
                problems.append(f"{filename}: missing {attribute}: {source!r}")

# The language must be selectable, loaded, and reversible when switching back to English.
# The Linux launcher sets the language in Localizer.Screen.cs (the Avalonia project).
SCREEN = ROOT.parent / "AmericasLauncher.Linux" / "Services" / "Localizer.Screen.cs"
localizer = (SERVICES / "Localizer.cs").read_text(encoding="utf-8") + SCREEN.read_text(encoding="utf-8")
for needed in ('Ukrainian = "uk"', "Ukrainian => UkData", 'Ukrainian or "uk-UA" => Ukrainian', "UkData,"):
    if needed not in localizer:
        problems.append(f"Localizer.cs: missing {needed!r}")
if 'Tag="uk"' not in (ROOT / "MainWindow.xaml").read_text(encoding="utf-8"):
    problems.append("MainWindow.xaml: Ukrainian is missing from the language box")
untranslated = [source for _, source, translation in ukrainian
                if not CYRILLIC.search(translation) and re.search(r"[A-Za-z]{4}", source) and translation == source]
if len(untranslated) > 60:
    problems.append(f"Too many lines left in English ({len(untranslated)})")

if problems:
    print("\n".join(problems), file=sys.stderr)
    sys.exit(1)
print(f"Ukrainian localization checks passed: {len(ukrainian)} entries, placeholders, settings, XAML coverage, English round trip and wiring.")
