// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| German text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string DeData = """
- New Update available ||| - Neues Update verfügbar
Minimize ||| Minimieren
Maximize / Restore ||| Maximieren / Wiederherstellen
Close ||| Schließen
Github Page ||| GitHub-Seite
Home ||| Start
Launch ||| Starten
Save ||| Speichern
Mods ||| Mods
Port Status ||| Port-Status
Runners ||| Runner
Settings ||| Einstellungen
Language ||| Sprache
A new launcher update is available ||| Ein neues Launcher-Update ist verfügbar
Questions & Requests? ||| Fragen & Anregungen?
Collapse menu ||| Menü einklappen
Expand menu ||| Menü ausklappen
General ||| Allgemein
Library ||| Bibliothek
More ||| Mehr
Show runner pages ||| Runner-Seiten anzeigen
Hide runner pages ||| Runner-Seiten ausblenden
Latest ||| Neueste
Contributors ||| Mitwirkende
release ||| Version
releases ||| Versionen
Newer ||| Neuer
Older ||| Älter
change ||| Änderung
changes ||| Änderungen
areas ||| Bereiche
fix ||| Korrektur
fixes ||| Korrekturen
Fix ||| Korrektur
New ||| Neu
Click here ||| Hier klicken
Rename this runner ||| Diesen Runner umbenennen
Launch options for this runner ||| Startoptionen für diesen Runner
Runner Status ||| Runner-Status
Please select a runner ||| Bitte einen Runner auswählen
Runner Settings ||| Runner-Einstellungen
GPU: Off ||| GPU: Aus
Console: OFF ||| Konsole: AUS
Console: N/A ||| Konsole: k. A.
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Wähle deine Grafikkarte (AMD, Nvidia oder Aus). Bei Aus sind die empfohlenen Einstellungen deaktiviert.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Klicken, um für diesen Runner zwischen Xbox Series X, Xbox Series S und AUS zu wechseln.
↻  Update Source ||| ↻  Quelle aktualisieren
Download or update the runner's source with git. Nothing is built or run. ||| Lädt die Quelle des Runners mit Git herunter oder aktualisiert sie. Es wird nichts gebaut oder gestartet.
Install / Update ||| Installieren / Aktualisieren
⚙  Build ||| ⚙  Build
Build the source that is already downloaded. The source is not updated. ||| Baut die bereits heruntergeladene Quelle. Die Quelle wird dabei nicht aktualisiert.
▶  Launch Game ||| ▶  Spiel starten
Ultrawide (native) ||| Ultrawide (nativ)
Start maximized ||| Maximiert starten
Emulator version: - ||| Emulator-Version: -
Emulator version: not installed ||| Emulator-Version: nicht installiert
Emulator version: unknown ||| Emulator-Version: unbekannt
Emulator version: {0} ||| Emulator-Version: {0}
Source: {0} · not built yet ||| Quelle: {0} · noch nicht gebaut
Source: {0} · built: {1} ||| Quelle: {0} · gebaut: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Spielordner und Spiel-EXE sind nicht ausgewählt. Bitte in den Einstellungen auswählen.
Send ||| Senden
Git is unavailable ||| Git ist nicht verfügbar
Downloaded, not built ||| Heruntergeladen, nicht gebaut
Not installed ||| Nicht installiert
Checking for updates... ||| Suche nach Updates...
Source newer than build ||| Quelle neuer als Build
Up to date ||| Aktuell
New update available ||| Neues Update verfügbar
Could not check for updates ||| Updates konnten nicht geprüft werden
Best with Both ||| Am besten mit beiden
Best with AMD ||| Am besten mit AMD
Best with Nvidia ||| Am besten mit Nvidia
Best with Unknown ||| Am besten mit Unbekannt
Custom GitHub Repository ||| Eigenes GitHub-Repository
Green: Runner is installed and up to date. ||| Grün: Runner ist installiert und aktuell.
Red: Runner repository was deleted or is no longer working. ||| Rot: Runner-Repository wurde gelöscht oder funktioniert nicht mehr.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Gelb: Neue Quelle verfügbar (Quelle aktualisieren) oder heruntergeladen, aber noch nicht gebaut (Build).
Yellow: Runner is installed, but an update is available. ||| Gelb: Runner ist installiert, aber ein Update ist verfügbar.
Black: Runner is not built yet. ||| Schwarz: Runner ist noch nicht gebaut.
Black: Runner is not installed yet. ||| Schwarz: Runner ist noch nicht installiert.
Welcome to Americas Launcher ||| Willkommen beim Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installiere einen Runner, wähle deine Einstellungen und starte deine eigene Kopie des Spiels. Der Launcher ist kostenlos und bleibt immer kostenlos.
Quick Play ||| Quick Play
Start setup ||| Einrichtung starten
Check Update ||| Auf Updates prüfen
Build ||| Build
Play ||| Spielen
Update ||| Aktualisieren
Quick Play settings ||| Quick-Play-Einstellungen
Change Settings ||| Einstellungen ändern
New Setup ||| Neue Einrichtung
Delete Setup ||| Einrichtung löschen
Planned / Future Updates ||| Geplante / Zukünftige Updates
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Im Laufe der Zeit kommen weitere Launcher-Sprachen hinzu (Englisch, Russisch, Spanisch, Französisch, Türkisch, Polnisch, Portugiesisch und vereinfachtes Chinesisch sind bereits verfügbar).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Der Kelvaroq-Runner wird hinzugefügt. Er wird noch von seinem Entwickler gebaut und hier ergänzt, sobald er veröffentlicht ist.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Runner-Updates werden unterstützt, und der Launcher wird entsprechend aktuell gehalten.
Release Notes ||| Versionshinweise
Record run ||| Aufzeichnen
Frame count ||| Bildanzahl
Slowest {0} · FPS ||| Langsamste {0} · FPS
Measure performance ||| Leistung messen
Use the same route and settings. FPS is based on PresentMon intervals. ||| Nutze dieselbe Route und dieselben Einstellungen. Die FPS basieren auf PresentMon-Intervallen.
Import CSV ||| CSV importieren
Copy report ||| Bericht kopieren
Export JSON ||| JSON exportieren
Clear results ||| Ergebnisse löschen
Average FPS ||| Mittlere FPS
Duration (s) ||| Dauer (s)
Swap chains ||| Swapchains
Start a game or import a PresentMon CSV. ||| Starte ein Spiel oder importiere eine PresentMon-CSV.
Run this PresentMon console? Capture starts after 5 seconds. ||| Diese PresentMon-Konsole starten? Die Messung beginnt nach 5 Sekunden.
Reports include measurements only. ||| Berichte enthalten nur Messwerte.
Capture failed. Check the game and PresentMon. ||| Messung fehlgeschlagen. Prüfe das Spiel und PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Wähle eine CSV für einen Prozess mit MsBetweenPresents.
Report copied. ||| Bericht kopiert.
Copy or save log ||| Protokoll kopieren oder speichern
Copy log ||| Protokoll kopieren
Save log ||| Protokoll speichern
Log copied. ||| Protokoll kopiert.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Gängige Pfade sind ausgeblendet. Entferne vor dem Teilen alle weiteren persönlichen Angaben.
Apply ||| Übernehmen
Vodka in Larp Based ||| Vodka unter Larp Based
Gimzzy in Larp Based ||| Gimzzy unter Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Das Spiel benötigt nicht alle Laufzeitkomponenten. Lade nur die herunter, die du brauchst.
Buy me a coffee ||| Spendier mir einen Kaffee
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Auf Updates prüfen, dann Build, dann Spielen.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Einmal einrichten: Runner und Einstellungen wählen. Danach genügt Auf Updates prüfen, Build und Spielen.
Darner has nothing to build: Update downloads darner.exe. ||| Darner muss nicht gebaut werden: Aktualisieren lädt darner.exe herunter.
Setup saved. Press Check Update. ||| Einrichtung gespeichert. „Auf Updates prüfen“ drücken.
Checking... ||| Prüfe...
darner.exe is not downloaded yet. Press Update. ||| darner.exe ist noch nicht heruntergeladen. „Aktualisieren“ drücken.
A new release is available ({0}). Press Update. ||| Eine neue Version ist verfügbar ({0}). „Aktualisieren“ drücken.
A new release is available. Press Update. ||| Eine neue Version ist verfügbar. „Aktualisieren“ drücken.
Up to date. ||| Aktuell.
Not installed yet. Press Update to download it, then Build. ||| Noch nicht installiert. „Aktualisieren“ drücken, um es herunterzuladen, dann Build.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Dieser eigene Runner hat noch keine GitHub-URL. Zahnrad > Einstellungen ändern verwenden.
Could not read the latest release. ||| Die neueste Version konnte nicht gelesen werden.
Could not check (offline or git missing). ||| Prüfung nicht möglich (offline oder Git fehlt).
Could not check: {0} ||| Prüfung nicht möglich: {0}
Rename runner ||| Runner umbenennen
Name for this Custom Runner: ||| Name für diesen eigenen Runner:
OK ||| OK
Cancel ||| Abbrechen
Next ||| Weiter
1. Choose the runner for Quick Play: ||| 1. Runner für Quick Play wählen:
Darner: DLSS settings ||| Darner: DLSS-Einstellungen
{0}: Custom Runner settings ||| {0}: Einstellungen für eigene Runner
{0}: Recommended settings & Launch options ||| {0}: Empfohlene Einstellungen & Startoptionen
Save and finish setup ||| Speichern und Einrichtung abschließen
Save and close ||| Speichern und schließen
New Custom Runner ||| Neuer eigener Runner
{0}: settings ||| {0}: Einstellungen
Add runner ||| Runner hinzufügen
Enter the GitHub URL of this Custom Runner first. ||| Bitte zuerst die GitHub-URL dieses eigenen Runners eingeben.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Quick-Play-Einrichtung löschen? Installierte Runner und ihre Einstellungen bleiben erhalten.
Start a new setup? It replaces the current one. ||| Neue Einrichtung starten? Sie ersetzt die aktuelle.
  by TrustNo1-Coder |||   by TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Früher Nvidia - VIctory: umbenannt in Darner, läuft aber unverändert. Am besten mit Nvidia. Installieren lädt die neueste darner.exe aus den Darner-Versionen auf git.gtahub.st herunter; Spielen mit Framegen startet sie und zeigt unten das Log an.
1. Get the runner ||| 1. Runner holen
Install ▾ ||| Installieren ▾
Install last ||| Neueste installieren
Install old ||| Ältere installieren
Downloads the newest darner.exe. ||| Lädt die neueste darner.exe herunter.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| „Neueste installieren“ lädt die neueste darner.exe herunter. „Ältere installieren“ lässt dich eine frühere Version wählen. Bei beiden wird nach dem Speicherort gefragt.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Eine frühere Version von darner.exe auswählen, falls die neueste defekt ist.
Install an older version ||| Eine ältere Version installieren
Choose a release of darner.exe to download: ||| Version von darner.exe zum Herunterladen wählen:
Loading releases... ||| Lade Versionen...
Could not load the releases: {0} ||| Versionen konnten nicht geladen werden: {0}
No releases with a darner.exe were found. ||| Keine Versionen mit einer darner.exe gefunden.
{0}  (installed) ||| {0}  (installiert)
Install old ||| Ältere installieren
Check for updates ||| Auf Updates prüfen
Checks whether the runner has a newer release. ||| Prüft, ob der Runner eine neuere Version hat.
2. Play ||| 2. Spielen
Play with Framegen ||| Mit Framegen spielen
Starts the downloaded darner.exe. ||| Startet die heruntergeladene darner.exe.
Stop ||| Stopp
3. DLSS settings ||| 3. DLSS-Einstellungen
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Dieselben Einstellungen wie im F1-Menü des Spiels, gespeichert in darner-settings.txt (nur diese werden geändert; der Rest der Datei bleibt unverändert). Wird beim nächsten Start übernommen.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Um diese Einstellungen zu ändern, installiere den Darner-Runner und starte das Spiel einmal. Die Einstellungsdatei wird beim Start automatisch erstellt.
FRAME GENERATION ||| FRAME-GENERIERUNG
FRAME GEN TYPE ||| FRAME-GEN-TYP
FRAME RATE CAP ||| FPS-BEGRENZUNG
CONSOLE ||| KONSOLE
SERIES X PICTURE ||| SERIES X BILD
SERIES S PICTURE (sets the DLSS mode) ||| SERIES S BILD (legt den DLSS-Modus fest)
DLSS MODEL ||| DLSS-MODELL
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (Mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Ein Mod, nicht von diesem Projekt: DLSS-Frame-Generierung auf RTX-20- und 30-Karten.
FPS at the top ||| FPS oben
Shows the frame rate at the top of the picture. ||| Zeigt die Bildrate oben im Bild an.
Stats panel (F3) ||| Statistik-Panel (F3)
The stats panel in the game. ||| Das Statistik-Panel im Spiel.
Fullscreen (no border) ||| Vollbild (ohne Rahmen)
Mouse capture ||| Mausfang
Mouse and keyboard ||| Maus und Tastatur
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Spielbar mit Maus und Tastatur (im Spiel ändern F1 > TASTENBELEGUNG die Tasten).
Keybinds ||| Tastenbelegung
Preload shaders (next start only) ||| Shader vorladen (nur beim nächsten Start)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Erstellt alle Shader vor dem Spielstart: dauert eine Weile, unter Umständen lange. Wird einmal beim nächsten Spielen mit Framegen erledigt.
Other settings ||| Weitere Einstellungen
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Der Rest des F1-Menüs des Spiels: Bildanpassungen, Steuerung und Leistungsschalter. Wird mit derselben Schaltfläche Speichern gesichert.
Save settings ||| Einstellungen speichern
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Tipp: Drücke im Spiel F1, um das eigene Einstellungsmenü des Spiels zu öffnen (DLSS, Frame-Generierung, FPS-Begrenzung und mehr).
Log ||| Log
Installed: {0} (release {1}) ||| Installiert: {0} (Version {1})
Installed: {0} ||| Installiert: {0}
Not installed yet. Click Install. ||| Noch nicht installiert. Auf Installieren klicken.
Downloading darner.exe... ||| Lade darner.exe herunter...
Downloading darner.exe... {n0}% ||| Lade darner.exe herunter... {n0}%
Downloading darner.exe... {n0} MB ||| Lade darner.exe herunter... {n0} MB
Install failed: {0} ||| Installation fehlgeschlagen: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Neueste Version: {0}. Die installierte Version ist unbekannt: Zum Aktualisieren auf Installieren klicken.
Up to date (release {0}). ||| Aktuell (Version {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Ein Update ist verfügbar ({0} -> {1}). Zum Aktualisieren auf Installieren klicken.
Could not check (offline?). ||| Prüfung nicht möglich (offline?).
Loaded from {0} ||| Geladen von {0}
Saved. Applies at the next start of darner.exe. ||| Gespeichert. Wird beim nächsten Start von darner.exe übernommen.
Could not save: {0} ||| Speichern nicht möglich: {0}
Choose the folder with your game files and exe ||| Ordner mit deinen Spieldateien und der EXE wählen
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe muss in den Ordner heruntergeladen werden, in dem sich deine Spieldateien und die EXE des Spiels befinden (der Ordner mit game_scarlett_master.exe).
Next, choose that folder. ||| Wähle als Nächstes diesen Ordner.
Mouse and keyboard defaults (Darner) ||| Standardwerte für Maus und Tastatur (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| „Maus und Tastatur“ aktivieren und speichern. Im Spiel F1 > Tastenbelegung (Maus und Tastatur) drücken, um die Tasten zu ändern. Sie werden in bindings.ini in {0} gespeichert.
Sensitivity ||| Empfindlichkeit
Move up ||| Nach oben
Move down ||| Nach unten
Move left ||| Nach links
Move right ||| Nach rechts
Right trigger (RT) ||| Rechter Trigger (RT)
Left trigger (LT) ||| Linker Trigger (LT)
Left bumper (LB) ||| Linke Schultertaste (LB)
Right bumper (RB) ||| Rechte Schultertaste (RB)
Left stick click (LS) ||| Linker Stick-Klick (LS)
Right stick click (RS) ||| Rechter Stick-Klick (RS)
Menu ||| Menü
View ||| Ansicht
D-pad up ||| Steuerkreuz oben
D-pad down ||| Steuerkreuz unten
D-pad left ||| Steuerkreuz links
D-pad right ||| Steuerkreuz rechts
Data is fetched live from  ||| Daten werden live abgerufen von 
Loading... ||| Lade...
Refresh ||| Aktualisieren
Overall progress · closest effort to playable ||| Gesamtfortschritt · größter Schritt zur Spielbarkeit
Top 3 avg: --% ||| Top-3-Schnitt: --%
Top 3 avg: {0}% · Reached: {1} ||| Top-3-Schnitt: {0}% · Erreicht: {1}
Story progress ||| Story-Fortschritt
Rendering ||| Rendering
Performance ||| Performance
Stability ||| Stabilität
What changed ||| Änderungen
Click any runner to open its GitHub repository in your browser. ||| Auf einen Runner klicken, um sein GitHub-Repository im Browser zu öffnen.
Open GitHub ↗ ||| GitHub öffnen ↗
Standalone program. Opens its GitHub repository. ||| Eigenständiges Programm. Öffnet sein GitHub-Repository.
Report a test ||| Test melden
Failed to load: {0} ||| Laden fehlgeschlagen: {0}
All Victory-based runners support this page. ||| Alle Victory-basierten Runner unterstützen diese Seite.
Save folder ||| Speicherordner
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Open save folder ||| Speicherordner öffnen
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Noch kein Speicherordner vorhanden. Installiere den Darner-Runner und starte das Spiel einmal; der Ordner wird automatisch erstellt.
Only works with the Darner based runner. ||| Funktioniert nur mit dem Darner-basierten Runner.
Mods folder ||| Mods-Ordner
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Der Launcher erstellt ihn, falls er fehlt. Der Runner lädt beim nächsten Start jede .dll darin. Der Ordner kann hier nicht geändert werden.
Open mods folder ||| Mods-Ordner öffnen
No mods are installed. ||| Keine Mods installiert.
Installed in the mods folder: {0} ||| Im Mods-Ordner installiert: {0}
The mods folder could not be created: {0} ||| Der Mods-Ordner konnte nicht erstellt werden: {0}
Open folder ||| Ordner öffnen
Could not open the folder: {0} ||| Ordner konnte nicht geöffnet werden: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Spielverzeichnis, Programmpfad, Speicher und Launcher-Updates konfigurieren.
Check for Updates ||| Auf Updates prüfen
Auto Update: OFF ||| Automatische Updates: AUS
Auto Update: ON ||| Automatische Updates: AN
Discord RPC: OFF ||| Discord-RPC: AUS
Discord RPC: ON ||| Discord-RPC: AN
Show Build: OFF ||| Build anzeigen: AUS
Show Build: ON ||| Build anzeigen: AN
Current version ||| Aktuelle Version
Current version: v{0} ||| Aktuelle Version: v{0}
Update Now ||| Jetzt aktualisieren
Game Folder ||| Spielordner
Select Game Folder ||| Spielordner auswählen
Game Executable ||| Spiel-EXE
Select Game Exe ||| Spiel-EXE auswählen
In Settings, select the folder containing your game files. ||| Wähle in den Einstellungen den Ordner mit deinen Spieldateien aus.
In Settings, select the game's .exe file inside the Game Folder. ||| Wähle in den Einstellungen die .exe-Datei des Spiels im Spielordner aus.
Use the folder containing this .exe as your new Game Folder? ||| Den Ordner mit dieser .exe-Datei als neuen Spielordner verwenden?
Open Settings ||| Einstellungen öffnen
Custom Runners ||| Eigene Runner
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runner, die du aus der Start-Liste hinzugefügt hast. GitHub-Repository-URL ohne .git am Ende eingeben. Beispiel: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Name und URL werden gelöscht. Installierte Dateien bleiben erhalten.
GitHub repository URL ||| GitHub-Repository-URL
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Beispiel: https://github.com/Marvisak/VIctory (ohne .git am Ende)
Progress and logs for {0} are on its page. ||| Fortschritt und Protokolle von {0} findest du auf der zugehörigen Seite.
Recommended Settings & Launch Options ||| Empfohlene Einstellungen & Startoptionen
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Was das Projekt jedes Runners empfiehlt (Grafikkarte auf dem Startbildschirm wählen), sowie deine eigenen zusätzlichen Argumente und Variablen dafür. Deine Einstellungen haben Vorrang vor den empfohlenen.
Recommended settings ||| Empfohlene Einstellungen
Recommended settings: ON ||| Empfohlene Einstellungen: AN
Recommended settings: OFF ||| Empfohlene Einstellungen: AUS
Launch options ||| Startoptionen
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ZUSATZARGUMENTE
Added after the runner's own arguments, e.g. --console series-s ||| Wird nach den eigenen Argumenten des Runners angehängt, z. B. --console series-s
ENVIRONMENT VARIABLES ||| UMGEBUNGSVARIABLEN
Name ||| Name
Value ||| Wert
Remove ||| Entfernen
None yet. Add one, or paste a list of NAME=value lines. ||| Noch keine. Eine hinzufügen oder eine Liste mit NAME=Wert-Zeilen einfügen.
+ Add ||| + Hinzufügen
Add a variable ||| Variable hinzufügen
Paste list ||| Liste einfügen
Add NAME=value lines from the clipboard ||| NAME=Wert-Zeilen aus der Zwischenablage hinzufügen
Copy list ||| Liste kopieren
Copy these variables as NAME=value lines ||| Diese Variablen als NAME=Wert-Zeilen kopieren
Remove all ||| Alle entfernen
Remove every variable for this runner ||| Alle Variablen für diesen Runner entfernen
Storage & Cache ||| Speicher & Cache
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start entfernt Builds und Caches an den Standardspeicherorten. Spielstände, Mods und eigene Ordner bleiben erhalten.
Remove the builds and caches listed below? ||| Die folgenden Builds und Caches entfernen?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Alle Dateien in diesen Ordnern außer data, saves und mods werden gelöscht. Exportierte Spielstände, eigene Ordner und Spieldateien bleiben erhalten.
Cool Start (Reset) ||| Cool Start (Zurücksetzen)
Review default builds and caches before deleting them ||| Standard-Builds und Caches vor dem Löschen prüfen
Refresh Sizes ||| Größen aktualisieren
Custom Directories ||| Eigene Ordner
Runners Folder ||| Runner-Ordner
Browse... ||| Durchsuchen...
Reset ||| Zurücksetzen
Pipeline Cache ||| Pipeline-Cache
Pipeline / Shader Cache ||| Pipeline-/Shader-Cache
Delete Cache ||| Cache löschen
Installed Runners ||| Installierte Runner
Delete ||| Löschen
Review Before Build: OFF ||| Vor dem Build prüfen: AUS
Review Before Build: ON ||| Vor dem Build prüfen: AN
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Teilt Installieren / Aktualisieren auf in Quelle aktualisieren (lädt den Runner mit Git herunter, baut und startet nichts) und Build (baut die heruntergeladene Quelle, ohne sie zu aktualisieren), damit der neue Code eines Runners vor dem Build geprüft werden kann.
Select Custom Runners Directory ||| Ordner für eigene Runner auswählen
Select Custom Pipeline / Shader Cache Directory ||| Ordner für eigenen Pipeline-/Shader-Cache auswählen
Select the game folder ||| Spielordner auswählen
Select the game exe (game_scarlett_master.exe) ||| Spiel-EXE (game_scarlett_master.exe) auswählen
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Empfohlene Einstellungen sind für Darner deaktiviert (der Runner verwaltet seine eigenen Einstellungen).
GPU is set to Off — recommended settings are disabled. ||| GPU ist auf Aus gesetzt – empfohlene Einstellungen sind deaktiviert.
This runner has no recommended settings. ||| Dieser Runner hat keine empfohlenen Einstellungen.
Arguments: {0} ||| Argumente: {0}
Environment variables: none. ||| Umgebungsvariablen: keine.
Environment variables: ||| Umgebungsvariablen:
No runners are installed yet. Install one on the Launch page first. ||| Noch keine Runner installiert. Zuerst auf der Startseite einen installieren.
Nothing to paste: copy lines like NAME=value first. ||| Nichts zum Einfügen: Zuerst Zeilen wie NAME=Wert kopieren.
Nothing to copy yet. ||| Noch nichts zum Kopieren.
Copied {n0} variable(s) to the clipboard. ||| {n0} Variable(n) in die Zwischenablage kopiert.
Could not copy: {0} ||| Kopieren nicht möglich: {0}
Not saved: {0} ||| Nicht gespeichert: {0}
Saved. No launch options. It starts normally. ||| Gespeichert. Keine Startoptionen. Wird normal gestartet.
No launch options. It starts normally. ||| Keine Startoptionen. Wird normal gestartet.
Saved. {n0} variable(s), arguments: {1}. ||| Gespeichert. {n0} Variable(n), Argumente: {1}.
Saved. {n0} variable(s). ||| Gespeichert. {n0} Variable(n).
{n0} variable(s), arguments: {1}. ||| {n0} Variable(n), Argumente: {1}.
{n0} variable(s). ||| {n0} Variable(n).
Add a name. ||| Bitte einen Namen eingeben.
A name cannot contain =. ||| Ein Name darf kein = enthalten.
This name is already in a row above. ||| Dieser Name steht bereits in einer Zeile darüber.
Checking for updates... ||| Suche nach Updates...
No releases published yet (current: v{0}). ||| Noch keine Versionen veröffentlicht (aktuell: v{0}).
Update available: {0} (current: v{1}). ||| Update verfügbar: {0} (aktuell: v{1}).
You are up to date (v{0}). ||| Du hast die neueste Version (v{0}).
Latest release: {0} (current: v{1}). ||| Neueste Version: {0} (aktuell: v{1}).
Could not check for updates: {0} ||| Updates konnten nicht geprüft werden: {0}
Update failed: {0} ||| Update fehlgeschlagen: {0}
Update {0} found, but its download is not ready yet. ||| Update {0} gefunden, aber der Download ist noch nicht bereit.
Updating to {0}... the launcher restarts by itself. ||| Aktualisierung auf {0} ... der Launcher startet sich selbst neu.
Updating to {0}: {1} ||| Aktualisierung auf {0}: {1}
Auto Update failed: {0} ||| Automatisches Update fehlgeschlagen: {0}
Downloading update... ||| Lade Update herunter...
Extracting update... ||| Entpacke Update...
Restarting launcher... ||| Launcher wird neu gestartet...
Downloading update... {0}% ||| Lade Update herunter... {0}%
Checking the download... ||| Prüfe den Download...
Installing update... ||| Installiere Update...
Error ||| Fehler
Cool Start (Clean Reset) ||| Cool Start (sauberes Zurücksetzen)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start löscht alle installierten Runner (Victory / XCL), den Pipeline-/Shader-Cache und setzt die lokalen Dateien des Americas Launchers zurück.
Are you sure you want to start fresh? ||| Möchtest du wirklich neu beginnen?
Cool Start complete. All runners and local files have been reset. ||| Cool Start abgeschlossen. Alle Runner und lokalen Dateien wurden zurückgesetzt.
Cool Start failed: {0} ||| Cool Start fehlgeschlagen: {0}
Remove all {n0} environment variable(s) for {1}? ||| Alle {n0} Umgebungsvariable(n) für {1} entfernen?
Remove all variables ||| Alle Variablen entfernen
Failed to delete pipeline cache: {0} ||| Pipeline-Cache konnte nicht gelöscht werden: {0}
Failed to delete {0}: {1} ||| {0} konnte nicht gelöscht werden: {1}
No GitHub URL is set for this runner yet. ||| Für diesen Runner ist noch keine GitHub-URL hinterlegt.
Could not open browser: {0} ||| Browser konnte nicht geöffnet werden: {0}
Before you launch ||| Vor dem Start
Show Pre-launch Tips: ON ||| Tipps vor dem Start: AN
Show Pre-launch Tips: OFF ||| Tipps vor dem Start: AUS
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Zeigt die Tipps vor dem Spielstart an. Ausschalten, um diesen Dialog zu überspringen; hier kann er jederzeit wieder eingeschaltet werden.
Don't show this again ||| Nicht mehr anzeigen
Before the game starts: ||| Vor dem Spielstart:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Die Option Pipeline gibt es nicht mehr. Das Spiel sammelt seinen Cache bereits während des Spielens. Beim zweiten oder dritten Mal sind die Pipelines aufgebaut.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Die Option Xbox Series S / X funktioniert bei manchen Runnern nicht. Bei einem schwarzen Bildschirm oder Absturz die andere Xbox-Series-Version probieren.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Die empfohlenen Einstellungen jedes Runners werden empfohlen. Du siehst sie und ihre Wirkung unter Einstellungen.
What limits FPS (F2) ||| Was die FPS begrenzt (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Eine Zeile oben zeigt, was die Bildrate bremst (die Grafikkarte, die CPU, noch entstehende Shader) und was helfen könnte. F2 schaltet sie während des Spielens ein oder aus.
Controls ||| Steuerung
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Automatisch: Controller-Hinweise, bei aktivierter Maus und Tastatur Tastatur-Hinweise. Gamepad, DualSense: nur Controller. Tastatur: Das Spiel erkennt immer Tastatur und Maus.
Vehicle auto-center ||| Fahrzeug automatisch zentrieren
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| An: Das Spiel schwenkt die Kamera hinter das Fahrzeug, das du fährst. Aus: Die Kamera bleibt, wie du sie gedreht hast.
English keyboard ||| Englische Tastatur
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| An: Im Spielfenster wird ein englisches Tastaturlayout verwendet, damit eine andere Eingabesprache die Tasten nicht übernimmt.
GPU (part of its name) ||| GPU (Teil des Namens)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Welche Grafikkarte das Spiel auf einem PC mit mehreren Karten nutzt. Automatisch lässt Windows und das Spiel wählen.
Frame gen paused in movies ||| Frame-Generierung in Filmen pausiert
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| An: Die Frame-Generierung pausiert, während das Spiel einen Film abspielt. Da das Spiel bei einem Film fast jedes Bild neu berechnet, kann „An“ die Frame-Generierung dauerhaft deaktiviert lassen.
Force 3x on RTX 40 (mod) ||| 3x auf RTX 40 erzwingen (Mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: 3x DLSS-Frame-Generierung über den MFG Unlocker (ein Mod). Kein Flip Metering auf RTX 40: Die Bildabfolge ist weniger gleichmäßig als bei 2x. Liefert die Karte weniger, bleibt es bei 2x. Wird beim nächsten Start übernommen.
Light estimate ||| Lichtschätzung
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Licht für Stellen, die das Spiel ohne Raytracing beleuchtet. Höher bedeutet heller im Schatten. Aus: keine, dadurch sind Räume und Schatten dunkler.
Gray shadow lift ||| Graue Schattenaufhellung
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Hellt dunkle Bildpunkte vor der Benutzeroberfläche auf. 0 % ist aus, 100 % ist die maximale graue Aufhellung. Wird sofort übernommen und ohne Neustart gespeichert.
Neutral probe light ||| Neutrales Füll-Licht
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| An: Neutrales graues Licht dort, wo die Lichtschätzung keines liefert, statt eines farbigen Stichs. Ohne Wirkung bei aktiviertem Raytracing oder ausgeschalteter Lichtschätzung.
Reflection estimate ||| Reflexionsschätzung
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| An: Reflexionen erhalten einen Ersatz für das, was sie zeigen würden, statt des Himmels. Es können seltsame Farben entstehen: Aus, wenn Reflexionen falsch aussehen.
Fog cap ||| Nebelobergrenze
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Die maximale Helligkeit, die Nebel und Dunst haben dürfen. Niedriger verhindert, dass Nebel zu hell leuchtet. Keine: wie das Spiel ihn erzeugt.
Ray tracing ||| Raytracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Das Raytracing des Spiels: Licht, Schatten, Reflexionen. Sieht am besten aus, ist aber langsamer und benötigt mehr Grafikspeicher. Aus: Die Lichtschätzung übernimmt.
Water light ||| Wasserlicht
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| An: Das Wasser erhält das Licht seiner eigenen Tiefe. Aus: Das Wasser ist dunkler und blauer, dafür etwas schneller.
Face relocation and heat haze ||| Gesichtsverlagerung und Hitzeflimmern
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Weglassen: Zwei Schritte des Spiels werden übersprungen, die Gesichtsverlagerung und das Hitzeflimmern. Schneller, und sie haben das Bild auf manchen Karten zerstört. Ausführen: Das Spiel führt beide aus.
Repainted textures ||| Neu gezeichnete Texturen
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Texturen, die das Spiel ohne Ankündigung neu zeichnet, werden so oft geprüft. Häufiger zeigt Änderungen früher, kostet aber Zeit. Aus: Die üblichen Prüfungen.
Early depth test ||| Früher Tiefentest
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| An: Hinter anderen verborgene Bildpunkte werden vor dem Einfärben verworfen, wie auf der Konsole. Schneller. Aus ist für Tests gedacht.
Skip big copy-backs ||| Große Rückkopien überspringen
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| An: Was Shader in große Puffer schreiben, bleibt auf der Grafikkarte und wird nicht bei jedem Bild zurück auf den PC kopiert. Schneller. Aus nur, um einen fehlenden Bildteil zu testen.
Soft views (no cut freezes) ||| Weiche Ansichten (keine Schnitt-Hänger)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| An: Speicher, den das Spiel doppelt abbildet, wird als Kopien gehalten statt als Windows-Ansichten, die das Spiel bei Schnitten einfrieren ließen.
Texture no wait ||| Textur ohne Warten
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| An: Eine noch ladende Textur wird mit dem angezeigt, was bereits da ist, statt auf sie zu warten. Weniger Stockungen, dafür kurzzeitig eine unscharfe Textur.
Relay (speed, triangles) ||| Weiterleitung (Geschwindigkeit, Dreiecke)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Leitet die Zeichnung des Spiels von einem eigenen Thread an die Grafikkarte weiter. Höhere Stufen sind schneller, können aber auf manchen PCs fehlerhafte Dreiecke zeigen: Bei Problemen niedriger stellen.
Card steps ||| Schritte der Grafikkarte
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Schritte, die auf der CPU auf die Grafikkarte gewartet haben, werden der Reihe nach auf der Grafikkarte ausgeführt. Höhere Stufen sind schneller: Bei fehlerhaftem Bild niedriger stellen.
Constants after placed copies ||| Konstanten nach platzierten Kopien
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| An: Ein Füllvorgang, der liest, was eine Kopie gerade geschrieben hat, holt es direkt von der Grafikkarte statt nach einer Wartezeit. Auf manchen PCs schneller.
Narrow GPU barriers ||| Enge GPU-Barrieren
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| An: Die Wartezeiten zwischen GPU-Arbeiten betreffen nur das, was genutzt wird, nicht alles. Kann schneller sein. Test: Aus, wenn das Bild fehlerhaft wird.
Indirect batch ||| Indirekter Batch
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Zeichnungen, die die Grafikkarte selbst berechnet, werden gebündelt gesendet. Höhere Stufen bündeln mehr: schneller. Bei fehlenden Bildteilen niedriger stellen.
Card compares from (KB) ||| Grafikkartenvergleich ab (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Der kleinste Spielpuffer, der statt der CPU auf der Grafikkarte auf Änderungen geprüft wird. 64 prüft mehr davon dort: weniger CPU-Zeit, mehr Grafikspeicher.
Constants heap in place ||| Konstanten-Heap an Ort und Stelle
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| An: Der kleine Grafik-Heap des Spiels liegt direkt im Grafikspeicher, nicht als Kopie. Test: Aus, wenn das Bild fehlerhaft wird.
Thin lists ||| Schlanke Listen
Video memory limit ||| Videospeicher-Limit
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Begrenzt den Videospeicher des Spiels, damit andere Programme Platz haben. Eine Zahl in MB, mindestens 2048. Leer: Windows-Budget.
Clear shader cache ||| Shader-Cache leeren
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| An: Löscht die übersetzten Shader beim Start, sodass sie neu erstellt werden. Nach einem Update verwenden, das das Bild beschädigt.
Preload shaders ||| Shader vorladen
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| An: Erstellt alle Shader, bevor das Spiel startet. Später weniger Ruckler, dafür eine lange erste Wartezeit.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| An: Die Zeichenaufrufe des Spiels werden auf unseren Threads aufgezeichnet. Meist schneller. Die Frame-Generierung benötigt das oder Async Submit.
Join parts ||| Teile zusammenführen
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Wie viele Teile der Spielarbeit als ein Paket an die Grafikkarte gesendet werden. 8 sendet weniger, größere Pakete: weniger CPU-Zeit.
Async submit (frame gen without thin) ||| Async Submit (Frame-Generierung ohne schlanke Listen)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| An: Arbeit für die Grafikkarte wird der Reihe nach von einem eigenen Thread gesendet. Ermöglicht Frame-Generierung bei ausgeschalteten schlanken Listen.
Controls and display ||| Steuerung und Anzeige
Frame generation ||| Frame-Generierung
Performance (advanced) ||| Leistung (erweitert)
Picture ||| Bild
Hardware ray tracing ||| Hardware-Raytracing
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Die Strahlen des Spiels auf den Raytracing-Kernen der Karte. Ein Test: anstelle des Raytracings oben, nicht zusammen damit. Die Raytracing-Shader werden neu übersetzt.
More options ||| Weitere Optionen
Delete darner.exe in folder ||| darner.exe im Ordner löschen
Deletes the darner.exe in the folder you chose. ||| Löscht die darner.exe im gewählten Ordner.
Stop the game before deleting darner.exe. ||| Das Spiel vor dem Löschen von darner.exe beenden.
There is no darner.exe to delete yet. Install the runner first. ||| Es gibt noch keine darner.exe zum Löschen. Installiere zuerst den Runner.
Could not delete darner.exe: {0} ||| darner.exe konnte nicht gelöscht werden: {0}
1. Custom Runner 1 ||| 1. Eigener Runner 1
2. Custom Runner 2 ||| 2. Eigener Runner 2
3. Custom Runner 3 ||| 3. Eigener Runner 3
1. Get FoxHound ||| 1. FoxHound holen
1080p to 1440p ||| 1080p zu 1440p
1113x626 (Balanced) ||| 1113x626 (Ausgewogen)
1280x720 (Quality) ||| 1280x720 (Qualität)
2. Game Settings ||| 2. Spieleinstellungen
3. Settings ||| 3. Einstellungen
30 (the game) ||| 30 (das Spiel)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra-Performance, am schnellsten)
6x (most) ||| 6x (am meisten)
960x540 (Performance) ||| 960x540 (Leistung)
Auto ||| Automatisch
Auto (by mode) ||| Automatisch (je Modus)
Balanced ||| Ausgewogen
DARK AREAS (number, e.g. 0.8) ||| DUNKLE BEREICHE (Zahl, z. B. 0.8)
DISPLAY ||| ANZEIGE
DLAA (native) ||| DLAA (nativ)
Default ||| Standard
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Lädt foxhound-windows-x64.zip aus der neuesten Version herunter und entpackt sie.
FRAME RATE ||| BILDRATE
FSR 3 (older cards) ||| FSR 3 (ältere Karten)
Full (default) ||| Voll (Standard)
GAME EXE (game_scarlett_master.exe) ||| SPIEL-EXE (game_scarlett_master.exe)
Half ||| Halb
High ||| Hoch
Install ||| Installieren
LOG (e.g. warn) ||| LOG (z. B. warn)
Launch Game ||| Spiel starten
Low ||| Niedrig
Medium ||| Mittel
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Erfordert einen Neustart. Ladebildschirme und Menügrafiken bleiben bei jeder Einstellung in voller Auflösung.
None ||| Keine
Off ||| Aus
Open FoxHound ||| FoxHound öffnen
PROCESS PRIORITY ||| PROZESSPRIORITÄT
PROFILE ||| PROFIL
Quality ||| Qualität
RESOLUTION ||| AUFLÖSUNG
Releases page ||| Versionsseite
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Läuft eigenständig. Installieren lädt das FoxHound-ZIP herunter und entpackt es; Spiel starten startet Foxhound.exe, die ein eigenes Einstellungsfenster hat (die Einstellungen des Spiels erreichst du mit F1 im Spiel).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE-ORDNER (für DLSS; bin\x64 des Streamline SDK von NVIDIA)
Series S (faster) ||| Series S (schneller)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Startet Foxhound.exe. Ihre Einstellungen (Auflösung, DLSS, Ordner ...) befinden sich in ihrem eigenen Fenster.
TEXTURE LOADING ||| TEXTURLADEN
TEXTURE QUALITY (lower uses less video memory) ||| TEXTURQUALITÄT (niedriger braucht weniger Videospeicher)
Ultra Performance ||| Ultra-Performance
VRAM LIMIT (GB, or auto) ||| VRAM-LIMIT (GB oder automatisch)
WATER (value from launcher.ini) ||| WASSER (Wert aus launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Wird unverändert geschrieben. Verwende den Wert, den deine launcher.ini bereits enthält.
Americas Launcher crashed ||| Der Americas Launcher ist abgestürzt
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| „Maus und Tastatur“ aktivieren und speichern. Im Spiel F1 > Tastenbelegung (Maus und Tastatur) drücken, um die Tasten zu ändern.
Could not save: ||| Speichern nicht möglich:
Downloading FoxHound... ||| Lade FoxHound herunter...
Game exe (game_scarlett_master.exe) ||| Spiel-EXE (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Starte zuerst einmal Foxhound.exe: Dann wird die Einstellungsdatei erstellt.
Saved. FoxHound uses them the next time it starts. ||| Gespeichert. FoxHound verwendet sie beim nächsten Start.
Streamline folder (bin\x64) ||| Streamline-Ordner (bin\x64)
Unpacking... ||| Entpacke...
The mods folder could not be created: ||| Der Mods-Ordner konnte nicht erstellt werden:
Could not check: ||| Prüfung nicht möglich:
Custom Runner ||| Eigener Runner
Auto Update failed: ||| Automatisches Update fehlgeschlagen:
Could not check for updates: ||| Updates konnten nicht geprüft werden:
Failed to load: ||| Laden fehlgeschlagen:
Install failed:  ||| Installation fehlgeschlagen: 
Loaded from ||| Geladen von
Update failed: ||| Update fehlgeschlagen:
Custom Runner 1 ||| Eigener Runner 1
Custom Runner 2 ||| Eigener Runner 2
Custom Runner 3 ||| Eigener Runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Vorgefertigt: Neueste installieren oder Ältere installieren lädt leila.exe herunter. Es wird nichts gebaut.
Could not load the FoxHound releases: {0} ||| FoxHound-Versionen konnten nicht geladen werden: {0}
(experimental) ||| (experimentell)
(installed) ||| (installiert)
No releases with a foxhound zip were found. ||| Keine Versionen mit einem FoxHound-ZIP gefunden.
Choose a FoxHound release to download: ||| FoxHound-Version zum Herunterladen wählen:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| Neueste installieren lädt die neueste stabile FoxHound-Version herunter. Ältere installieren lässt dich jede Version wählen, auch experimentelle.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Lädt das neueste stabile foxhound-windows-x64.zip herunter. Experimentelle Versionen werden nicht verwendet.
Pick any FoxHound release, including experimental ones. ||| Eine beliebige FoxHound-Version wählen, auch experimentelle.
Darner Save ||| Darner-Speicherstand
VIctory Based Runners Save ||| Victory-basierte Runner: Speicherstand
Darner Mods ||| Darner-Mods
VIctory Based Runners Mods ||| Victory-basierte Runner: Mods
Works with the Victory based runners. ||| Funktioniert mit den Victory-basierten Runnern.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Noch kein Speicherordner vorhanden. Starte einmal einen Victory-basierten Runner; der Ordner wird automatisch erstellt.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Der Launcher erstellt ihn, falls er fehlt. Der Ordner kann hier nicht geändert werden.
Recommended Runners for now ||| Derzeit empfohlene Runner
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Mod-Installer
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Auf Updates prüfen
Delete ||| Löschen
Clear all mods ||| Alle Mods entfernen
Darner Mods Folder ||| Darner-Mods-Ordner
VIctory Based Runners Mods Folder ||| Mods-Ordner der Victory-basierten Runner
Not installed for any runner. ||| Für keinen Runner installiert.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Warnung: Für die hier aufgeführten Mods sind deren Autoren verantwortlich. Sieh dir die GitHub-Seite selbst an und vergewissere dich, dass du einem Mod vertraust, bevor du ihn installierst oder aktualisierst. Dieser Launcher prüft sie nicht auf Sicherheit.
Working... ||| Arbeite...
Check manually added exe ||| Manuell hinzugefügte EXE prüfen
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Wähle eine darner.exe, die du selbst bereitgestellt hast. Sie gilt als heruntergeladen; ihre Version wird als unbekannt angezeigt.
Delete everything about darner ||| Alles zu darner löschen
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Löscht darner.exe und den darner-Ordner in %LOCALAPPDATA% (Einstellungen, Cache, NVIDIA-Dateien, Speicherstände).
Stop the game before deleting darner. ||| Das Spiel vor dem Löschen von darner beenden.
There is nothing to delete yet. Install the runner first. ||| Es gibt noch nichts zu löschen. Installiere zuerst den Runner.
Wait until darner has finished. ||| Warte, bis darner fertig ist.
Choose the darner.exe you added yourself ||| Die von dir hinzugefügte darner.exe wählen
The file must be darner.exe. ||| Die Datei muss darner.exe heißen.
Checking darner.exe against all releases... ||| Prüfe darner.exe gegen alle Versionen...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe ist gesetzt. Hinweis: game_scarlett_master.exe wurde in diesem Ordner nicht gefunden; darner muss im Spielordner liegen.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| An
On + Boost ||| An + Boost
UPSCALE ||| UPSCALING
SERIES X INPUT (sets the DLSS mode) ||| SERIES X EINGABE (legt den DLSS-Modus fest)
SERIES S INPUT (sets the DLSS mode) ||| SERIES S EINGABE (legt den DLSS-Modus fest)
SERIES X OUTPUT ||| SERIES X AUSGABE
SERIES S OUTPUT ||| SERIES S AUSGABE
Off (no DLSS) ||| Aus (kein DLSS)
Off (no DLSS): 1280x720 ||| Aus (kein DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (nicht auf Series S unterstützt)
Quality: 1280x720 ||| Qualität: 1280x720
Balanced: 1113x626 ||| Ausgewogen: 1113x626
Performance: 960x540 ||| Leistung: 960x540
Ultra Performance: 640x360 ||| Ultra-Performance: 640x360
1920x1080 (the game's) ||| 1920x1080 (die des Spiels)
2560x1440 (experimental) ||| 2560x1440 (experimentell)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimentell, Karten mit 8 GB könnten den Speicher ausschöpfen)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Erfordert DLSS an oder FSR 4 als Frame-Generierungstyp.
Get NVIDIA DLSS files ||| NVIDIA-DLSS-Dateien holen
Get AMD FSR files ||| AMD-FSR-Dateien holen
Open darner-settings.txt ||| darner-settings.txt öffnen
Preloads the shaders once, for this start only, then launches the game. ||| Lädt die Shader einmalig nur für diesen Start vor und startet dann das Spiel.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Downloads: Jede Schaltfläche öffnet ein Fenster, das den Darner-Befehl ausführt (darner get-dlss bzw. darner get-fsr) und bis zum Schließen geöffnet bleibt.
Pipeline / shared cache for Darner ||| Pipeline-/Shared-Cache für Darner
Storage & Cache ||| Speicher & Cache
Auto Save ||| Automatischer Speicherstand
Re-Save ||| Erneut speichern
Darner Save folder ||| Darner-Speicherordner
VIctory Based Runners Save folder ||| Speicherordner der Victory-basierten Runner
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Speicherstände aus dem Speicherordner des GitHub-Repositorys. Installieren legt den gewählten Speicherstand in Darner, den Victory-basierten Runnern oder in beiden ab.
Controls and display ||| Steuerung und Anzeige
Performance (advanced) ||| Leistung (erweitert)
FPS and stats position ||| Position von FPS und Statistik
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| In welcher Ecke die Bildratenzeile und das Statistik-Panel liegen. Wähle eine Ecke, in der sie nicht die Anzeigen des Spiels verdecken, etwa Gesundheit (oben links) oder Geld und Munition (oben rechts).
Top left ||| Oben links
Top right ||| Oben rechts
Bottom left ||| Unten links
Bottom right ||| Unten rechts
Stats panel transparency ||| Transparenz des Statistik-Panels
How see-through the stats panel is. ||| Wie durchsichtig das Statistik-Panel ist.
HDR (turn on Windows HDR first) ||| HDR (zuerst HDR in Windows aktivieren)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| An: Das Spiel rendert HDR passend zur Helligkeit deines Bildschirms. Aus: SDR wie bisher.
Map key speed ||| Geschwindigkeit der Kartentasten
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Wie weit die Tasten den Stick auf der Karte und in den Menüs bewegen, sodass WASD die Auswahl langsamer bewegt. 1 ist volle Geschwindigkeit, wie im Spiel vorgesehen. Die Tasten zu Fuß bleiben unverändert.
0.5 (default) ||| 0,5 (Standard)
1 (full) ||| 1 (voll)
Skip intro videos ||| Intro-Videos überspringen
On: Skips the logos and intro videos at the start. Videos during play still play. ||| An: Überspringt die Logos und Intro-Videos am Anfang. Videos während des Spiels werden weiterhin abgespielt.
Sharpen amount ||| Schärfestärke
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Schärft das Bild, das DLSS erzeugt, bevor die Benutzeroberfläche gezeichnet wird. Höher ist schärfer. Nur bei aktiviertem DLSS.
Sharpener ||| Schärfung
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS folgt Kanten. CAS schärft auch feine Texturen. CAS funktioniert nur bei einem Bild mit 8-Bit-Farbe; andernfalls NIS.
Texture LOD bias ||| Textur-LOD-Verzerrung
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Eine Verzerrung der Detailstufe von Texturen, die zu den Samplern des Spiels hinzugefügt wird. AUS ist der Wert des Spiels.
AUTO (DLSS) ||| AUTOMATISCH (DLSS)
AUTO SOFT ||| AUTOMATISCH WEICH
Card reads game memory ||| Grafikkarte liest Spielspeicher
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| An: Die Grafikkarte liest Teile des Spielspeichers direkt an ihrer Stelle, nicht eine Kopie. Weniger PC-Speicher. Kann langsamer sein oder nicht mit jeder Karte funktionieren. Aus: Kopien wie bisher.
Off (copies) ||| Aus (Kopien)
Part ||| Teil
Part and buffers ||| Teil und Puffer
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| worldsmith.dll installieren in:
Choose at least one runner. ||| Mindestens einen Runner wählen.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| WARNUNG: Diese Warnung gilt für ALLE Mods in dieser Liste. Für die Mods sind deren Autoren verantwortlich. Sieh dir die GitHub-Seite jedes Mods selbst an und vergewissere dich, dass du ihm vertraust, bevor du ihn installierst.
1. Get ReVIctory ||| 1. ReVIctory holen
Launch ReVIctory ||| ReVIctory starten
Running... ||| Läuft...
Choose a ReVIctory release to download: ||| ReVIctory-Version zum Herunterladen wählen:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Installieren lädt victory.exe in deinen Spielordner (in den Einstellungen festgelegt). Spiel starten startet sie; Spiel beenden beendet sie.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Lege zuerst den Spielordner in den Einstellungen fest. victory.exe wird dort hineingeladen.
Delete victory.exe in folder ||| victory.exe im Ordner löschen
Delete everything about ReVIctory ||| Alles zu ReVIctory löschen
ASPECT RATIO (Series X 1440p picture) ||| SEITENVERHÄLTNIS (Series X 1440p-Bild)
1.5. Get Community Fix ||| 1.5. Community Fix holen
3. Game settings ||| 3. Spieleinstellungen
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Ein Community-Patch/Fix für larp.exe, der nicht zwingend nötig ist. Wenn du den Runner normal aktualisierst, musst du diesen Patch erneut anwenden.
(Patch applied) ||| (Patch angewendet)
(Not applied, but not required) ||| (Nicht angewendet, aber nicht erforderlich)
Install V ||| V installieren
Delete Community fix ||| Community Fix löschen
Change game folder ||| Spielordner ändern
Change folder ||| Ordner ändern
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Spielordner wählen. Er ist zugleich der Spielordner in den Einstellungen, und game-dir.txt wird damit neu geschrieben.
Choose the game folder ||| Spielordner wählen
Choose a fix release (newest first): ||| Fix-Version wählen (neueste zuerst):
Choose a CNF release to download: ||| CNF-Version zum Herunterladen wählen:
Download the normal runner first: 1. Get the runner. ||| Lade zuerst den normalen Runner herunter: 1. Runner holen.
Not applied yet. Click Install V. ||| Noch nicht angewendet. Auf V installieren klicken.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Stellt die normale larp.exe wieder her (larp-original.exe). Funktioniert nur, solange der Fix angewendet ist.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Startoptionen konnten nicht geöffnet werden ({0}). Änderungen werden erst gespeichert, wenn der Launcher neu gestartet wird.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Startoptionen konnten nicht gelesen werden ({0}). Änderungen werden erst gespeichert, wenn der Launcher neu gestartet wird.
Launch options could not be read ({0}). The file was kept as {1}. ||| Startoptionen konnten nicht gelesen werden ({0}). Die Datei wurde als {1} aufbewahrt.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Die Datei mit den Startoptionen war beschädigt; sie wurde als {0} aufbewahrt und neu geschrieben.
Unknown error ||| Unbekannter Fehler
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Speicher
Tools ||| Werkzeuge
Keyboard ||| Tastatur
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (nativ)
Left out ||| Weggelassen
Run (slower, smears) ||| Ausführen (langsamer, verschmiert)
Every frame ||| Jedes Bild
Every 4 frames ||| Alle 4 Bilder
0% (off) ||| 0 % (aus)
10% ||| 10 %
20% ||| 20 %
30% ||| 30 %
40% ||| 40 %
50% ||| 50 %
60% ||| 60 %
70% ||| 70 %
80% ||| 80 %
90% ||| 90 %
100% (max) ||| 100 % (max)
1 (off) ||| 1 (aus)
0 (off) ||| 0 (aus)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Gespeichert in {0}. FoxHound liest sie beim Start. Tasten, die diese Seite nicht zeigt, bleiben unverändert.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Noch keine FoxHound-Einstellungen. Starte Foxhound.exe einmal und wähle den Spielordner; danach erscheinen diese Einstellungen hier.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Dein aktueller Speicherstand wurde in einem Sicherungsordner namens saves.old neben dem Speicherordner aufbewahrt, für: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Diese Sicherung bleibt ab jetzt unverändert, egal wie oft du installierst. Um deinen aktuellen Speicherstand zurückzuholen, drücke Erneut speichern.
VIctory Based Runners ||| Victory-basierte Runner
There is no victory.exe to delete yet. Install the runner first. ||| Es gibt noch keine victory.exe zum Löschen. Installiere zuerst den Runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} ist nicht im CNF-Ordner. Installiere CNF erneut.
Delete everything in the mods folder of {0}? ||| Alles im Mods-Ordner von {0} löschen?
Some files could not be deleted: ||| Einige Dateien konnten nicht gelöscht werden:
Frame-rate cap ||| Bildraten-Begrenzung
Upscaler ||| Upscaler
Upscaler mode ||| Upscaler-Modus
Upscaler sharpening ||| Upscaler-Schärfung
Frame generator ||| Frame-Generator
Texture detail ||| Texturdetails
Render scale (title's) ||| Renderskalierung (des Titels)
Temporal anti-aliasing ||| Zeitliches Anti-Aliasing
Motion blur ||| Bewegungsunschärfe
Motion blur limit ||| Begrenzung der Bewegungsunschärfe
Motion blur scale ||| Skalierung der Bewegungsunschärfe
Gamma ||| Gamma
Sync interval ||| Synchronisierungsintervall
Desired frame rate ||| Gewünschte Bildrate
Sun shadow quality ||| Qualität der Sonnenschatten
Global illumination quality ||| Qualität der globalen Beleuchtung
Graphics quality preset ||| Grafik-Qualitätsvorgabe
Lighting quality ||| Beleuchtungsqualität
Local shadow quality ||| Qualität lokaler Schatten
Mirror quality ||| Spiegelqualität
Particle quality ||| Partikelqualität
Reflection quality ||| Reflexionsqualität
Subsurface scattering ||| Subsurface Scattering
Tessellation ||| Tessellation
Texture quality ||| Texturqualität
Volumetrics quality ||| Qualität der volumetrischen Effekte
Water quality ||| Wasserqualität
Asynchronous compute ||| Asynchrones Rechnen
Light through thin surfaces ||| Licht durch dünne Oberflächen
Ray-tracing structure quality ||| Qualität der Raytracing-Strukturen
Damage models ||| Schadensmodelle
Decal quality ||| Decal-Qualität
Decoration texture shift ||| Verschiebung der Dekorationstextur
Deep surface quality ||| Qualität tiefer Oberflächen
Sun screen-space shadows ||| Bildschirmraum-Schatten der Sonne
Fur display quality ||| Darstellungsqualität von Fell
Grass detail distance ||| Detaildistanz des Grases
Hair memory budget ||| Speicherbudget für Haare
Hair simulation quality ||| Qualität der Haarsimulation
Object detail distance ||| Detaildistanz der Objekte
Texture distance, all ||| Texturdistanz, alle
Texture distance, high mat ||| Texturdistanz, hohe Materialien
Texture distance, medium mat ||| Texturdistanz, mittlere Materialien
Texture distance, low mat ||| Texturdistanz, niedrige Materialien
Texture distance, buildings ||| Texturdistanz, Gebäude
Texture distance, objects ||| Texturdistanz, Objekte
Texture distance, HD models ||| Texturdistanz, HD-Modelle
Texture distance, lone HD ||| Texturdistanz, einzelne HD
Texture distance, distant ||| Texturdistanz, fern
Texture distance, far 1 ||| Texturdistanz, fern 1
Texture distance, far 2 ||| Texturdistanz, fern 2
Texture distance, far 3 ||| Texturdistanz, fern 3
Texture distance, far 4 ||| Texturdistanz, fern 4
Small object cull size ||| Culling-Größe kleiner Objekte
Texture upgrades a frame ||| Texturverbesserungen pro Bild
Texture streaming quality ||| Qualität des Textur-Streamings
Lens flare resolution shift ||| Auflösungsverschiebung bei Linsenreflexionen
People texture limit ||| Texturlimit für Personen
People props texture limit ||| Texturlimit für Personen-Requisiten
Parallax occlusion quality ||| Qualität der Parallax-Occlusion
Ray-traced sun shadows ||| Raytracing-Sonnenschatten
Ray-traced local shadows ||| Raytracing-lokale Schatten
Ray-traced distant lights ||| Raytracing-ferne Lichter
Ray-traced moving shadows ||| Raytracing-bewegte Schatten
See-through shadow quality ||| Qualität durchsichtiger Schatten
Tinted see-through shadows ||| Getönte durchsichtige Schatten
Grass shadows ||| Grasschatten
Long shadows ||| Lange Schatten
Particle shadows ||| Partikelschatten
Soft shadows ||| Weiche Schatten
Sharpening strength (adv.) ||| Schärfestärke (erw.)
Screen-space samples ||| Bildschirmraum-Samples
Transfer queues ||| Transferwarteschlangen
Tree quality ||| Baumqualität
Tree tessellation ||| Baum-Tessellation
Imposter quality ||| Qualität der Imposter
Vehicle detail bias ||| Detailverzerrung bei Fahrzeugen
Vehicle texture limit ||| Texturlimit für Fahrzeuge
High-detail vehicles ||| Fahrzeuge mit hohem Detailgrad
Volumetric lighting quality ||| Qualität der volumetrischen Beleuchtung
Volumetric full resolution ||| Volumetrisch in voller Auflösung
Water lighting quality ||| Qualität der Wasserbeleuchtung
Water reflection width ||| Wasserreflexion Breite
Water reflection height ||| Wasserreflexion Höhe
Water screen-space reflection ||| Wasser-Bildschirmraum-Reflexion
Water simulation quality ||| Qualität der Wassersimulation
Water wave simulation ||| Wellensimulation des Wassers
Water tessellation ||| Wasser-Tessellation
Weapon texture limit ||| Texturlimit für Waffen
Height-map shadow quality ||| Qualität der Höhenkarten-Schatten
Map multisampling ||| Multisampling der Karte
Variable-rate shading ||| Variable Rate Shading
Time-of-day quality ||| Qualität der Tageszeit
Texture level bias ||| Texturdetail-Verzerrung
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Ausgabegröße, mit der der Titel rendert: sein Fenster, seine Back-Buffer und die aus der Ausgabe bemessenen Ziele (die Renderauflösung ist ein Teil davon). Wird beim nächsten Start übernommen (der Titel erstellt sein Fenster und seine Back-Buffer einmal beim Start in dieser Größe).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Bilder pro Sekunde, die der Titel anstrebt: das angeforderte Bildintervall und der kleinste Schritt seiner Spieluhr. Wird sofort übernommen.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Was das Bild hochskaliert: NVIDIA DLSS oder AMD FSR (FSR 4 auf AMD-Karten, die es unterstützen, sonst FSR 3.1), anstelle des eigenen Upscalings des Titels, das mit zwei Dritteln der Ausgabegröße rendert (aus). Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Renderauflösung, während DLSS oder FSR hochskaliert, jeweils als Anteil der Ausgabe pro Seite: Qualität 0,667, ausgewogen 0,58, Leistung 0,5, Ultra-Performance 0,333, auf das nächste Vielfache von 16 Pixeln gerundet. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Schärfung des hochskalierten Bildes: die von FSR unter FSR, die von NVIDIA Image Scaling unter DLSS, keine beim eigenen Upscaler des Titels. Die eigene Schärfung des Titels läuft mit einem Upscaler nie. Wird sofort übernommen.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Zwischen den Bildern des Titels erzeugte Bilder: eins, zwei oder drei pro Bild (2x bis 4x; FSR erzeugt eins). Erfordert DLSS- oder FSR-Upscaling. Wird sofort übernommen.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Was die Bilder zwischen den Bildern des Titels erzeugt: die DLSS-Frame-Generierung von NVIDIA oder die von AMD FSR. Beides funktioniert mit jedem Upscaler. Wird sofort übernommen.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Der Treiber startet den Spieltakt jedes Bildes so spät, wie die Karte das Bild noch annehmen kann, damit sich Gamepad-Eingaben früher zeigen. Boost hält die Karte außerdem auf ihrem höchsten Takt. Nur NVIDIA-Karten. Wird sofort übernommen.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Gestreamte Texturen ein oder zwei Stufen gröber als vom Titel angefordert, auf jede Entfernung: jede Stufe nimmt den nächsten Texturen rund drei Viertel ihres Speichers auf der Karte ab. Für Karten, deren Speicher voll läuft (die VRAM-Zeile im Panel, F9). Wird sofort übernommen.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Das zeitliche Anti-Aliasing des Titels: 0 schaltet es aus, über 0 ein (1 ist der Standard des Titels). Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Längste Unschärfe, die Begrenzung der Länge der Bewegungsunschärfe (Standard des Titels: 16). Wird sofort übernommen.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Stärke der Bewegungsunschärfe als Faktor auf ihre Länge (Standard des Titels: 1). Wird sofort übernommen.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Anzahl der Anzeigeaktualisierungen pro Bild; sie legt die Bildrate nur fest, solange die Bildraten-Begrenzung 0 ist. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Sonnenschatten. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der globalen Beleuchtung. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Die Grafik-Voreinstellungsnummer des Titels; kein Leser dafür gefunden. Wird sofort übernommen.
Quality of the lighting. Takes effect at once. ||| Qualität der Beleuchtung. Wird sofort übernommen.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Spiegelreflexionen. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of particles. Takes effect at once. ||| Partikelqualität. Wird sofort übernommen.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Reflexionen. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Qualität des Subsurface Scattering (Haut und Ähnliches). Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Tessellation level. Takes effect at once. ||| Tessellationsstufe. Wird sofort übernommen.
Texture quality; no reader of it was found. Takes effect at once. ||| Texturqualität; kein Leser dafür gefunden. Wird sofort übernommen.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Qualität der volumetrischen Effekte (Nebel, Lichtstrahlen). Wird sofort übernommen.
Quality of water. Takes effect at once. ||| Wasserqualität. Wird sofort übernommen.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Qualität von Licht durch dünne Oberflächen (Blätter, Stoff). Wird sofort übernommen.
Quality of the ray-tracing structures. Takes effect at once. ||| Qualität der Raytracing-Strukturen. Wird sofort übernommen.
Damage models of vehicles and objects. Takes effect at once. ||| Schadensmodelle von Fahrzeugen und Objekten. Wird sofort übernommen.
Quality of decals. Takes effect at once. ||| Decal-Qualität. Wird sofort übernommen.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Qualität tiefer Oberflächen (Schnee, Schlamm, sich verformender Sand). Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Qualität der Bildschirmraum-Schatten der Sonne. Wird sofort übernommen.
Quality of fur. Takes effect at once. ||| Qualität von Fell. Wird sofort übernommen.
Distance scale of grass detail. Takes effect at once. ||| Distanzskalierung der Grasdetails. Wird sofort übernommen.
Memory budget of hair on the card. Takes effect at once. ||| Speicherbudget für Haare auf der Karte. Wird sofort übernommen.
Quality of the hair simulation. Takes effect at once. ||| Qualität der Haarsimulation. Wird sofort übernommen.
Distance scale of object detail. Takes effect at once. ||| Distanzskalierung der Objektdetails. Wird sofort übernommen.
Size under which small objects are not drawn. Takes effect at once. ||| Größe, unterhalb der kleine Objekte nicht gezeichnet werden. Wird sofort übernommen.
Quality of texture streaming. Takes effect at once. ||| Qualität des Textur-Streamings. Wird sofort übernommen.
Quality of parallax occlusion mapping. Takes effect at once. ||| Qualität des Parallax Occlusion Mapping. Wird sofort übernommen.
Ray-traced shadows of the sun. Takes effect at once. ||| Raytracing-Schatten der Sonne. Wird sofort übernommen.
Ray-traced shadows of local lights. Takes effect at once. ||| Raytracing-Schatten lokaler Lichter. Wird sofort übernommen.
Ray-traced shadows of distant lights. Takes effect at once. ||| Raytracing-Schatten ferner Lichter. Wird sofort übernommen.
Ray-traced shadows of moving objects. Takes effect at once. ||| Raytracing-Schatten bewegter Objekte. Wird sofort übernommen.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Qualität der Schatten durchsichtiger Oberflächen. Wird sofort übernommen.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Getönte Schatten durchsichtiger Oberflächen. Wird sofort übernommen.
Quality of grass shadows. Takes effect at once. ||| Qualität der Grasschatten. Wird sofort übernommen.
Long shadows. Takes effect at once. ||| Lange Schatten. Wird sofort übernommen.
Shadows of particles. Takes effect at once. ||| Schatten von Partikeln. Wird sofort übernommen.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Weiche Schatten. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Samples der Bildschirmraum-Reflexion und -Verdeckung. Wird sofort übernommen.
Quality of trees. Takes effect at once. ||| Baumqualität. Wird sofort übernommen.
Tessellation of trees. Takes effect at once. ||| Tessellation der Bäume. Wird sofort übernommen.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Qualität der Imposter (flache Ersatzobjekte für ferne Objekte). Wird sofort übernommen.
Detail bias of vehicles. Takes effect at once. ||| Detailverzerrung bei Fahrzeugen. Wird sofort übernommen.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Beleuchtung volumetrischer Effekte. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Wasserbeleuchtung. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Width of the water reflection. Takes effect at once. ||| Breite der Wasserreflexion. Wird sofort übernommen.
Height of the water reflection. Takes effect at once. ||| Höhe der Wasserreflexion. Wird sofort übernommen.
Screen-space reflections on water. Takes effect at once. ||| Bildschirmraum-Reflexionen auf Wasser. Wird sofort übernommen.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Wassersimulation. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of the water surface wave simulation. Takes effect at once. ||| Qualität der Wellensimulation der Wasseroberfläche. Wird sofort übernommen.
Tessellation of water. Takes effect at once. ||| Tessellation des Wassers. Wird sofort übernommen.
Quality of the world height-map shadows. Takes effect at once. ||| Qualität der Höhenkarten-Schatten der Welt. Wird sofort übernommen.
Multisampling of the map. Takes effect at once. ||| Multisampling der Karte. Wird sofort übernommen.
Variable-rate shading. Takes effect at once. ||| Variable Rate Shading. Wird sofort übernommen.
Quality of the time-of-day effects. Takes effect at once. ||| Qualität der Tageszeiteffekte. Wird sofort übernommen.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Manuell hinzugefügte Texturdetail-Verzerrung (unter 0 schärfer, über 0 unschärfer). Wird sofort übernommen.
Screen effects ||| Bildschirmeffekte
Vignette ||| Vignette
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Die eigene Vignette des Bildes. Aus entfernt sie. An ist die des Spiels. Erfordert einen Neustart.
Aim and speed vignette ||| Vignette beim Zielen und bei Tempo
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Die dunklere Vignette beim Zielen oder schnellen Bewegen. Aus entfernt sie; die Belichtungsmessung bleibt dann in diesen Momenten unverändert. An ist die des Spiels. Erfordert einen Neustart.
Dark screen edges ||| Dunkle Bildschirmränder
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Die Abdunklung oben, unten und an den Seiten. Aus entfernt sie. An ist die des Spiels. Erfordert einen Neustart.
Screen overlay ||| Bildschirm-Overlay
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Die Vollbildtextur über dem Bild. Aus entfernt sie. An ist die des Spiels. Erfordert einen Neustart.
Lens flare ||| Linsenreflexionen
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Linsenreflexionen. Aus entfernt sie. Patcht die Version 1.0.2.1 der EXE; eine andere Version bleibt unberührt. An ist die des Spiels. Erfordert einen Neustart.
Depth of field ||| Tiefenschärfe
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Die Unschärfe von Objekten, die näher oder ferner als der Fokus liegen. Aus entfernt sie. An ist die des Spiels. Erfordert einen Neustart.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Das Raytracing des Spiels: Licht, Schatten, Reflexionen. Aus: Die Lichtschätzung übernimmt. Software: Das eigene Raytracing des Spiels, langsamer und benötigt mehr Grafikspeicher. Hardware: Seine Strahlen laufen auf den Raytracing-Kernen der Karte. Ein Test.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| Installiere {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} in settings.ini geschrieben.
Installed for: {0} ||| Installiert für: {0}
Update available: {0} ||| Update verfügbar: {0}
Latest version: {0} ||| Neueste Version: {0}
Up to date ({0}). ||| Aktuell ({0}).
Installed: {0}. Update available: {1}. ||| Installiert: {0}. Update verfügbar: {1}.
Installed: {0} (up to date). ||| Installiert: {0} (aktuell).
Latest release: {0}. Click Install to download it. ||| Neueste Version: {0}. Zum Herunterladen auf Installieren klicken.
Input: {0} ||| Eingabe: {0}
Output: {0} ||| Ausgabe: {0}
■  Stop Game ||| ■  Spiel beenden
Updated ||| Aktualisiert
Updated: {0} ||| Aktualisiert: {0}
1 level down ||| 1 Stufe niedriger
2 levels down ||| 2 Stufen niedriger
boost ||| Boost
full ||| voll
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimentell)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Geleert. Die Schaltflächen dieses eigenen Runners sind deaktiviert, bis eine GitHub-URL festgelegt ist.
Saved: {0} ||| Gespeichert: {0}
This runner has no console selection. ||| Dieser Runner hat keine Konsolenauswahl.
the latest release has no darner.exe. ||| die neueste Version hat keine darner.exe.
the latest release has no {0}. ||| die neueste Version hat keine {0}.
the latest release has no {0}. Use the Releases page. ||| die neueste Version hat keine {0}. Die Versionsseite verwenden.
Foxhound.exe was not found in the zip. ||| Foxhound.exe wurde im ZIP nicht gefunden.
Installed in {0} ||| Installiert in {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Die installierte Version ist unbekannt. Neueste Version: {0}. Zum Holen auf Installieren klicken.
Add variable ||| Variable hinzufügen
No GitHub URL set yet. Set it in Custom Runners above. ||| Noch keine GitHub-URL festgelegt. Oben unter Eigene Runner festlegen.
Exe runs ||| EXE läuft
First frame ||| Erstes Bild
Main menu ||| Hauptmenü
In the world ||| In der Welt
Playable ||| Spielbar
Complete ||| Abgeschlossen
Groundwork ||| Grundlagen
RT on ||| RT an
RT off ||| RT aus
{n0} testers · {n1} with evidence ||| {n0} Tester · {n1} mit Nachweis
All files ||| Alle Dateien
1080p class: Series S (lightest) ||| 1080p-Klasse: Series S (leichteste)
1440p: Series X (tested) ||| 1440p: Series X (getestet)
4K: Series X profile ||| 4K: Series-X-Profil
Fullscreen (borderless) ||| Vollbild (randlos)
Borderless window ||| Randloses Fenster
Window with a title bar ||| Fenster mit Titelleiste
30 fps (the title's own) ||| 30 fps (Standard des Titels)
60 fps (experimental) ||| 60 fps (experimentell)
Detail on demand ||| Details bei Bedarf
All detail loaded ||| Alle Details geladen
Normal ||| Normal
Above normal ||| Über normal
Profile 1 ||| Profil 1
Profile 2 ||| Profil 2
Profile 3 ||| Profil 3
Profile 4 ||| Profil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Die eigene Renderauflösung des Titels als Teil der Ausgabegröße; solange DLSS oder FSR hochskaliert, wird stattdessen dessen Größe verwendet. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Qualität der Schatten lokaler Lichter. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Lässt den Titel Arbeit über seine asynchrone Compute-Warteschlange ausführen. Wird sofort übernommen.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Auflösung der Dekorationstexturen als Zweierpotenz-Verschiebung nach unten. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Texture detail distance scale, all textures. Takes effect at once. ||| Distanzskalierung der Texturdetails, alle Texturen. Wird sofort übernommen.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Distanzskalierung der Texturdetails, Materialien mit hohem Detail. Wird sofort übernommen.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Distanzskalierung der Texturdetails, Materialien mit mittlerem Detail. Wird sofort übernommen.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Distanzskalierung der Texturdetails, Materialien mit niedrigem Detail. Wird sofort übernommen.
Texture detail distance scale, buildings. Takes effect at once. ||| Distanzskalierung der Texturdetails, Gebäude. Wird sofort übernommen.
Texture detail distance scale, objects. Takes effect at once. ||| Distanzskalierung der Texturdetails, Objekte. Wird sofort übernommen.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Distanzskalierung der Texturdetails, Modelle mit hohem Detail. Wird sofort übernommen.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Distanzskalierung der Texturdetails, Modelle mit hohem Detail ohne Elternobjekt. Wird sofort übernommen.
Texture detail distance scale, distant models. Takes effect at once. ||| Distanzskalierung der Texturdetails, ferne Modelle. Wird sofort übernommen.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Distanzskalierung der Texturdetails, ferne Modelle, Stufe 1. Wird sofort übernommen.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Distanzskalierung der Texturdetails, ferne Modelle, Stufe 2. Wird sofort übernommen.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Distanzskalierung der Texturdetails, ferne Modelle, Stufe 3. Wird sofort übernommen.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Distanzskalierung der Texturdetails, ferne Modelle, Stufe 4. Wird sofort übernommen.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Höchstens so viele Texturdetail-Verbesserungen, wie der Streamer pro Bild vornimmt. Wird sofort übernommen.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Auflösung der Linsenreflexionen als Zweierpotenz-Teilung des Bildschirms. Wird sofort übernommen.
Highest texture quality of people. Takes effect at once. ||| Höchste Texturqualität von Personen. Wird sofort übernommen.
Highest texture quality of people's props. Takes effect at once. ||| Höchste Texturqualität von Personen-Requisiten. Wird sofort übernommen.
Lets the title use its transfer queues. Takes effect at once. ||| Lässt den Titel seine Transferwarteschlangen nutzen. Wird sofort übernommen.
Highest texture quality of vehicles. Takes effect at once. ||| Höchste Texturqualität von Fahrzeugen. Wird sofort übernommen.
Vehicles in high detail at once. Takes effect at once. ||| Gleichzeitig Fahrzeuge in hohem Detail. Wird sofort übernommen.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray Marching volumetrischer Effekte in unbegrenzter Auflösung. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
Highest texture quality of weapons. Takes effect at once. ||| Höchste Texturqualität von Waffen. Wird sofort übernommen.
  by ReTerryDavis |||   by ReTerryDavis
  by readmet3xt-lab |||   by readmet3xt-lab
  by recklessfish |||   by recklessfish
Top 10 of The race, from  ||| Top 10 von The race, von 
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Die Bewegungsunschärfe des Titels. Wird sofort übernommen: der Titel erstellt die Ressourcen seines Renderers neu.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Das Gamma des Bildes; 2,4 beim Standard des Titels von 15 (Gamma x 0,0533 + 1,6). Wird sofort übernommen.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Eine Bildrate, die der Titel neben der Begrenzung einhält; kein Leser dafür gefunden. Wird sofort übernommen.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Eine zweite Schärfestärke aus dem erweiterten Teil; kein Leser dafür gefunden. Wird sofort übernommen.
Installed in {0} (release {1}) ||| Installiert in {0} (Version {1})
Only Install "Update" if you have a full build! ||| Nur „Aktualisieren“ anklicken, wenn du einen vollständigen Build hast!
Export/Import Save ||| Speicherstand exportieren/importieren
Export Save ||| Speicherstand exportieren
Import Save ||| Speicherstand importieren
Choose the runner whose save you want to export. ||| Runner wählen, dessen Speicherstand du exportieren möchtest.
No installed runner has a saves folder yet. ||| Noch kein installierter Runner hat einen Speicherordner.
Exported {0}. ||| {0} exportiert.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Wähle keinen Unter- oder übergeordneten Ordner des Speicherordners. Du musst den Speicherordner selbst wählen.
Name this save ||| Speicherstand benennen
Give the save a name: ||| Gib dem Speicherstand einen Namen:
A save with this name already exists. ||| Ein Speicherstand mit diesem Namen existiert bereits.
Imported {0}. ||| {0} importiert.
Export failed: {0} ||| Export fehlgeschlagen: {0}
Import failed: {0} ||| Import fehlgeschlagen: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Der Ordner muss „saves“ heißen. Wähle den Speicherordner selbst.
The name contains characters that are not allowed in a file name. ||| Der Name enthält Zeichen, die in einem Dateinamen nicht erlaubt sind.
Choose folder ||| Ordner wählen
MFG Unlocker for Nvidia ||| MFG Unlocker für Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Schaltet Multi Frame Generation für Nvidia-Karten frei. Funktioniert NICHT auf AMD-Karten!
Install MFG Unlocker into: ||| MFG Unlocker installieren in:
Could not read the MFG Unlocker release page: {0} ||| Die Versionsseite des MFG Unlockers konnte nicht gelesen werden: {0}
The newest release has no MFGUnlocker zip. ||| Die neueste Version hat kein MFGUnlocker-ZIP.
Could not read the MFG Unlocker releases: {0} ||| Die Versionen des MFG Unlockers konnten nicht gelesen werden: {0}
No MFG Unlocker release with a zip was found. ||| Keine MFG-Unlocker-Version mit ZIP gefunden.
Choose an MFG Unlocker version to download: ||| MFG-Unlocker-Version zum Herunterladen wählen:
Install an older MFG Unlocker ||| Einen älteren MFG Unlocker installieren
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| MFGUnlocker.dll aus {0} löschen? Andere Mods bleiben unberührt.
Could not install MFG Unlocker: {0} ||| MFG Unlocker konnte nicht installiert werden: {0}
The zip has no MFGUnlocker.dll. ||| Das ZIP enthält keine MFGUnlocker.dll.
(newest) ||| (neueste)
Select Version (+ Pre-Release) ||| Build (alle) auswählen
Stable Last ||| Neueste Stabile
Controller Navigation: ON ||| Controller-Navigation: AN
Controller Navigation: OFF ||| Controller-Navigation: AUS
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Durch den Launcher navigieren mit einem Xbox-Controller (XInput): Steuerkreuz oder linker Stick zum Bewegen, A zum Auswählen, B zum Zurückgehen, LB/RB zum Wechseln der Seiten. Pausiert, während ein Spiel läuft. PlayStation-Pads funktionieren über Steam Input oder DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Den ausgewählten lokalen Speicherstand löschen. GitHub-Speicherstände können nicht gelöscht werden.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Nur lokale Speicherstände können gelöscht werden. Speicherstände von GitHub bleiben unberührt.
Delete this local save? This cannot be undone. ||| Diesen lokalen Speicherstand löschen? Dies kann nicht rückgängig gemacht werden.
Could not delete the save: {0} ||| Speicherstand konnte nicht gelöscht werden: {0}
Deleted {0}. ||| {0} gelöscht.
Quit ||| Beenden
Quit Americas Launcher? ||| Americas Launcher beenden?
Game ||| Spiel
Runners & Storage ||| Runner & Speicher
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Prüfe folders.txt und schließe ausstehende Ordnerverschiebungen in Darner ab. Aktualisiere dann die Ansicht.
Check the Vodka data folder in Launch Options before managing saves. ||| Prüfe vor dem Verwalten der Spielstände den Datenordner von Vodka in den Startoptionen.
Limit startup update checks to once every 10 hours ||| Beim Start höchstens alle 10 Stunden nach Updates suchen
Uninstall Darner… ||| Darner deinstallieren…
Uninstall ReVIctory… ||| ReVIctory deinstallieren…
Saves, data and mods are kept by default. ||| Spielstände, Daten und Mods bleiben standardmäßig erhalten.
Delete only {0}? Other files are kept. ||| Nur {0} löschen? Andere Dateien bleiben erhalten.
Remove {0} and its local files? The game folder is kept. ||| {0} und die lokalen Dateien entfernen? Der Spielordner bleibt erhalten.
Clear this box to also delete saves, data and mods. ||| Entferne das Häkchen, um auch Spielstände, Daten und Mods zu löschen.
Keep saves, data and mods ||| Spielstände, Daten und Mods behalten
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Nur bin\larp.exe entfernen? Die anderen Dateien in diesem benutzerdefinierten Ordner bleiben erhalten.
Launcher updates ||| Launcher-Updates
Yes ||| Ja
No ||| Nein
Folders ||| Ordner
soon ||| bald
Update Available ||| Update verfügbar
Launcher Language ||| Launcher-Sprache
Show Runners Name: ON ||| Runner-Name anzeigen: AN
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Den Namen des Runners auf Discord anzeigen, während ein Spiel läuft. Ausschalten, um nur GTA VI anzuzeigen.
Pipeline / shared cache for CNF ||| Pipeline-/Shared-Cache für CNF
Pipeline / shared cache for Original CNF ||| Pipeline-/Shared-Cache für Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline-/Shared-Cache für Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline-/Shared-Cache für Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Deinen Americas-Launcher-Status auf Discord anzeigen, solange der Launcher geöffnet ist.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Den Namen des aktiven Builds auf Discord anzeigen, während ein Spiel läuft. Ausschalten, um nur GTA VI anzuzeigen.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Wenn Windows-Sicherheit vor Original CNF warnt, lass die Datei blockiert. Prüfe die Downloadquelle und bitte das Runner-Team, die Warnung vor dem Start zu überprüfen.
Mods for CNF may not work yet. This has not been tested. ||| Mods für CNF funktionieren möglicherweise noch nicht. Dies wurde nicht getestet.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Der Launcher erstellt ihn, falls er fehlt. Der Ordner kann hier nicht geändert werden.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Noch nicht gefunden. Starte CNF einmal, damit sein Ordner data\TITLE_ID\saves erstellt wird, und drücke dann Aktualisieren.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Noch nicht gefunden. Starte CNF einmal, damit der Ordner data\TITLE_ID erstellt wird, und öffne dann diese Seite erneut.
Play Series S ||| Series S spielen
Play Series X ||| Series X spielen
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Hier stehen die GitHub-Adressen der Runner. Auf einen Runner klicken, um seine Seite im Browser zu öffnen.
Which runner's saves do you want to bring back? ||| Für welchen Runner möchtest du die Speicherstände zurückholen?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Es gibt noch keine saves.old-Sicherung zum Zurückholen. Eine Sicherung wird beim ersten Klick auf Installieren erstellt.
Restore the original saves for {0}? ||| Ursprüngliche Spielstände für {0} wiederherstellen?
The oldest backup is from {0}. ||| Die älteste Sicherung ist vom {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Die aktuellen Spielstände werden nach saves.replaced verschoben und ersetzen dort eine eventuell vorhandene Kopie.
Re-Saved: {0}. ||| Erneut gespeichert: {0}.
Installed {0} into {1}. ||| {0} in {1} installiert.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Starte zuerst {0} einmal, damit sein Speicherordner (data\<TITLE_ID>\saves) erstellt wird. Dort wurde nichts installiert.
Choose a save in the list first. ||| Wähle zuerst einen Speicherstand in der Liste.
Loading saves... ||| Lade Speicherstände...
No saves in the list yet. ||| Noch keine Speicherstände in der Liste.
Wait until CNF has finished. ||| Warte, bis CNF fertig ist.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Lege zuerst den Spielordner in den Einstellungen fest. Damit wird game-dir.txt geschrieben.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Installieren lädt larp.zip herunter, entpackt sie und schreibt game-dir.txt mit deinem Spielordner. Spielen startet series-s.cmd oder series-x.cmd.
Downloads the newest larp.zip. ||| Lädt die neueste larp.zip herunter.
Different build ||| Anderer Build
Installed build: {0}. Use Install to switch to {1}. ||| Installierter Build: {0}. Mit „Installieren“ zu {1} wechseln.
Install save ||| Speicherstand installieren
(applied) ||| (angewendet)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Dies löscht victory.exe und den gesamten Ordner {0} mit Einstellungen, Cache und Speicherständen. Fortfahren?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Dies löscht darner.exe und den gesamten Ordner {0} mit Einstellungen, Cache, NVIDIA-Dateien und allen Darner-Speicherständen. Fortfahren?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| ViceX-Darner (vicex.dll und der Ordner vicex) aus {0} löschen? Andere Mods bleiben unberührt.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| worldsmith.dll aus {0} löschen? Andere Mods bleiben unberührt.
Could not check for updates (offline?). ||| Updates konnten nicht geprüft werden (offline?).
Could not check the release page: {0} ||| Die Versionsseite konnte nicht geprüft werden: {0}
Could not delete everything about ReVIctory: {0} ||| Alles zu ReVIctory konnte nicht gelöscht werden: {0}
Could not delete everything about darner: {0} ||| Alles zu darner konnte nicht gelöscht werden: {0}
Could not delete everything: {0} ||| Alles konnte nicht gelöscht werden: {0}
Could not delete victory.exe: {0} ||| victory.exe konnte nicht gelöscht werden: {0}
Could not install ViceX-Darner: {0} ||| ViceX-Darner konnte nicht installiert werden: {0}
Could not install World Smith Trainer VI: {0} ||| World Smith Trainer VI konnte nicht installiert werden: {0}
Could not load the CNF releases: {0} ||| CNF-Versionen konnten nicht geladen werden: {0}
Could not load the ReVIctory releases: {0} ||| ReVIctory-Versionen konnten nicht geladen werden: {0}
Could not load the fix releases: {0} ||| Fix-Versionen konnten nicht geladen werden: {0}
Could not load the other releases from the release page: {0} ||| Die übrigen Versionen konnten von der Versionsseite nicht geladen werden: {0}
Could not load the saves list: {0} ||| Speicherstandsliste konnte nicht geladen werden: {0}
Could not make the saves.old backup: {0} ||| Die saves.old-Sicherung konnte nicht erstellt werden: {0}
Could not open the file: {0} ||| Datei konnte nicht geöffnet werden: {0}
Could not read the CNF release page: {0} ||| Die CNF-Versionsseite konnte nicht gelesen werden: {0}
Could not read the ViceX-Darner release page: {0} ||| Die ViceX-Darner-Versionsseite konnte nicht gelesen werden: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Die Versionsseite von World Smith Trainer VI konnte nicht gelesen werden: {0}
Could not read the fix releases: {0} ||| Die Fix-Versionen konnten nicht gelesen werden: {0}
Could not start Foxhound.exe: {0} ||| Foxhound.exe konnte nicht gestartet werden: {0}
Could not start darner.exe: {0} ||| darner.exe konnte nicht gestartet werden: {0}
Re-Save failed: {0} ||| Erneut speichern fehlgeschlagen: {0}
Failed to delete Darner cache: {0} ||| Darner-Cache konnte nicht gelöscht werden: {0}
Failed to delete the CNF cache: {0} ||| CNF-Cache konnte nicht gelöscht werden: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Änderungen werden sofort in {0} geschrieben. Einige werden erst beim nächsten Start wirksam.
Not written: {0} ||| Nicht geschrieben: {0}
Install failed (is the game still running?): {0} ||| Installation fehlgeschlagen (läuft das Spiel noch?): {0}
Delete failed (is the game still running?): {0} ||| Löschen fehlgeschlagen (läuft das Spiel noch?): {0}
Downloading larp.zip... ||| Lade larp.zip herunter...
Downloading victory.exe... ||| Lade victory.exe herunter...
Downloads the newest leila.exe into the folder you choose. ||| Lädt die neueste leila.exe in den von dir gewählten Ordner.
Downloads the newest victory.exe. ||| Lädt die neueste victory.exe herunter.
Deletes the victory.exe in the game folder. ||| Löscht die victory.exe im Spielordner.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Löscht victory.exe und den revictory-Ordner in %LOCALAPPDATA% (Einstellungen, Cache, Speicherstände).
Install darner.exe first (Install last or Install old). ||| Installiere zuerst darner.exe (Neueste installieren oder Ältere installieren).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Neueste installieren lädt die neueste victory.exe herunter. Ältere installieren lässt dich jede Version wählen.
No Windows fix was found in the releases. ||| Kein Windows-Fix in den Versionen gefunden.
No darner.exe is in that folder yet. Click Install to download it there. ||| Im Ordner ist noch keine darner.exe. Zum Herunterladen dort auf Installieren klicken.
No releases with a larp.zip were found. ||| Keine Versionen mit einer larp.zip gefunden.
No releases with a leila.exe were found. ||| Keine Versionen mit einer leila.exe gefunden.
No releases with a victory.exe were found. ||| Keine Versionen mit einer victory.exe gefunden.
Open Release ||| Version öffnen
Open this build's test report on portwatch-vi.xyz ||| Testbericht zu diesem Build auf portwatch-vi.xyz öffnen
Open this project's repository ||| Repository dieses Projekts öffnen
Opens portwatch-vi.xyz in your browser to report a test. ||| Öffnet portwatch-vi.xyz im Browser, um einen Test zu melden.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Wähle eine victory.exe, die du selbst bereitgestellt hast. Sie gilt als heruntergeladen; ihre Version wird als unbekannt angezeigt, wenn keine Version passt.
Pick an earlier release of leila.exe. ||| Eine frühere Version von leila.exe auswählen.
Pick any ReVIctory release. ||| Eine beliebige ReVIctory-Version wählen.
Pick any release. ||| Eine beliebige Version wählen.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Wähle den Ordner, in dem darner.exe liegt (der Ordner mit der EXE des Spiels). Es wird nichts heruntergeladen.
Stop the game before deleting ReVIctory. ||| Das Spiel vor dem Löschen von ReVIctory beenden.
Stop the game before deleting victory.exe. ||| Das Spiel vor dem Löschen von victory.exe beenden.
The file must be victory.exe. ||| Die Datei muss victory.exe heißen.
Wait until victory.exe has finished. ||| Warte, bis victory.exe fertig ist.
Choose the victory.exe you added yourself ||| Die von dir hinzugefügte victory.exe wählen
Checking victory.exe against all releases... ||| Prüfe victory.exe gegen alle Versionen...
Choose a release of leila.exe to download: ||| Version von leila.exe zum Herunterladen wählen:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Ordner für leila.exe wählen (Leila richtet beim ersten Start ihren Spielordner ein)
Closest effort to playable ||| Größter Schritt zur Spielbarkeit
CNF Mods Folder ||| CNF-Mods-Ordner
CNF Save folder ||| CNF-Speicherordner
Install "{0}" into: ||| "{0}" installieren in:
Top 10 of The race, from ||| Top 10 von The race, von
The options of the game's F10 menu. Each change is written to settings.ini. ||| Die Optionen des F10-Menüs des Spiels. Jede Änderung wird in settings.ini geschrieben.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 zeigt das Leistungspanel (Bildrate und Zeit, Speicher); F10 das Einstellungsmenü: der Upscaler (DLSS oder FSR) mit Modus und Schärfung, Frame-Generierung (über DLSS oder FSR) und Reflex, bleibt für den nächsten Start erhalten.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Nur beim ersten Start: CNF kompiliert Shader – das kann mehrere Dutzend Minuten dauern (laut Berichten etwa 30–40 Min. bei einer 16-GB-Karte); Ladevorgänge sind langsam, bitte nicht schließen. Bleibt der Bildschirm nach dem Kompilieren grau oder inaktiv, einmal die Eingabetaste im Spielfenster drücken.
FSR 4 (experimental) ||| FSR 4 (experimentell)
Frame rate ||| Bildrate
Graphical fidelity ||| Grafiktreue
Memory use ||| Speicherverbrauch
GPU: N/A ||| GPU: k. A.
Game executable (*.exe) ||| Spiel-EXE (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} rendert die Eingabegröße und skaliert sie auf die Ausgabe hoch.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} rendert diese Größe und skaliert sie auf 1080p hoch.
by {0} ||| von {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt existiert noch nicht. Starte Darner einmal: Das Spiel erstellt sie.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Verbindung zu git.gtahub.st nicht möglich. Die Seite ist in deinem Netzwerk möglicherweise gesperrt oder vorübergehend nicht erreichbar. Prüfe deine Internetverbindung (oder probiere ein anderes Netzwerk) und versuche es erneut.
Check manually added CNF ||| Manuell hinzugefügte CNF prüfen
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Wähle einen CNF-Larp-Ordner, den du selbst bereitgestellt hast. Updates, der gemeinsame Cache und die Speicherstände verwenden dann diesen Ordner.
Move CNF folder ||| CNF-Ordner verschieben
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Lädt die neueste worldsmith.dll herunter.
Original CNF Mods Folder ||| Mods-Ordner von Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Mods für Original CNF funktionieren noch nicht. Dies wurde nicht getestet.
Larpcity (Community) Mods Folder ||| Mods-Ordner von Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Der Mods-Ordner im Community-CNF-Larp-Ordner. Der Launcher erstellt ihn, falls er fehlt. Der Ordner kann hier nicht geändert werden.
Larp-AMD Mods Folder ||| Mods-Ordner von Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Der Mods-Ordner im Larp-AMD-Ordner. Der Launcher erstellt ihn, falls er fehlt. Der Ordner kann hier nicht geändert werden.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Installiert worldsmith.dll in die gewählten Runner: Darner, Victory-basierte Runner, Vodka, Community CNF-Larp und Larp-AMD. Original CNF ist nicht enthalten.
Choose a World Smith Trainer VI version to download: ||| World-Smith-Trainer-VI-Version zum Herunterladen wählen:
Install an older World Smith Trainer VI ||| Eine ältere World Smith Trainer VI installieren
Could not read the World Smith Trainer VI releases: {0} ||| World-Smith-Trainer-VI-Versionen konnten nicht gelesen werden: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Keine World-Smith-Trainer-VI-Version mit worldsmith.dll gefunden.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Speicherordner von Original CNF
Larpcity (Community) save folder ||| Speicherordner von Larpcity (Community)
Phone photos ||| Handyfotos
Export PNG ||| PNG exportieren
No phone photos found. Choose the game's storage folder. ||| Keine Handyfotos gefunden. Wähle den Ordner storage des Spiels.
Cannot read this folder. Choose the game's storage folder. ||| Ordner nicht lesbar. Wähle den Ordner storage des Spiels.
Cannot read this photo. Try another file or refresh. ||| Foto nicht lesbar. Wähle eine andere Datei oder aktualisiere die Liste.
Could not export. Choose a new PNG file name. ||| Export fehlgeschlagen. Wähle einen neuen PNG-Dateinamen.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Das Spiel erkennt Dateien im zweiten Ordner „saves“ möglicherweise nicht. Sichere beide Ordner, bevor du etwas änderst.
Gimzzy save folder ||| Speicherordner von Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Noch nicht gefunden. Starte Gimzzy einmal, damit sein Ordner data\TITLE_ID\saves erstellt wird, und drücke dann Aktualisieren.
Achievements ||| Erfolge
Only IDs and progress recorded on this PC are available. ||| Nur die auf diesem PC erfassten IDs und Fortschritte sind verfügbar.
Recorded {0} · Completed {1} ||| Erfasst {0} · Abgeschlossen {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Noch kein lokaler Fortschritt. LarpCity bis einschließlich v1.3.1 erfasst keine Erfolge.
Some records could not be read. Check the data folder and refresh. ||| Einige Einträge konnten nicht gelesen werden. Prüfe den Datenordner und aktualisiere die Liste.
Choose data folder ||| Datenordner wählen
Larp-AMD save folder ||| Speicherordner von Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden im Ordner CNF-Larp-Community: data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden im Ordner CNF-Larp-AMD: data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installieren lädt die ZIP-Version von git.gtahub.st/github/iceboerg00--larp-amd herunter und führt danach configure.cmd im Log unten aus. Spielen startet series-s.cmd oder series-x.cmd.
Original CNF ||| Original CNF
original CNF build ||| Original-CNF-Build
Community CNF-Larp ||| Community CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Community Larp für AMD-GPUs
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installieren lädt die nvidia-FULL- bzw. amd-FULL-Version von github.com/larpcity/larp herunter und führt danach configure.cmd im Log unten aus. Spielen startet series-s.cmd oder series-x.cmd.
Broken for now. It will be fixed later. ||| Derzeit defekt. Wird später behoben.
Please continue from the log below. ||| Bitte im Log unten fortfahren.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installieren lädt larp.zip herunter, entpackt sie und führt danach configure.cmd im Log unten aus. Spielen startet series-s.cmd oder series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Lege zuerst den Spielordner in den Einstellungen fest. configure.cmd fragt danach als erste Frage.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Lade es manuell herunter und richte es ein, indem du oben rechts über das Zahnradsymbol den CNF-Ordner wählst.
(please extract the file from the zip) ||| (bitte die Datei aus dem ZIP entpacken)
Set default folder ||| Standardordner festlegen
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Den standardmäßigen CNF-Larp-Ordner in deinem AppData wieder verwenden. Dateien werden nicht verschoben.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Den gesamten CNF-Larp-Ordner an einen anderen Ort verschieben. Updates, der gemeinsame Cache und die Speicherstände verwenden dann den neuen Ort.
Choose the CNF-Larp folder ||| CNF-Larp-Ordner wählen
Choose where to move CNF-Larp ||| Ziel für das Verschieben von CNF-Larp wählen
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Dieser Ordner sieht nicht nach CNF-Larp aus. Wähle den Ordner, der bin\larp.exe, series-s.cmd oder series-x.cmd enthält.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Der CNF-Larp-Ordner wird an einen neuen Ort verschoben. Dabei können Systemeinstellungen, die auf den alten Ordner zeigen, etwa Verknüpfungen oder Links, nicht mehr funktionieren. Vorsichtig fortfahren?
CNF is not installed here, so there is nothing to move. ||| CNF ist hier nicht installiert, daher gibt es nichts zu verschieben.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| In {0} gibt es bereits einen Ordner namens CNF-Larp. Wähle einen anderen Ort.
Could not move CNF-Larp: {0} ||| CNF-Larp konnte nicht verschoben werden: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp wurde verschoben nach: {0}
Pick a place outside the CNF-Larp folder. ||| Wähle einen Ort außerhalb des CNF-Larp-Ordners.
Preparing the move... ||| Verschieben wird vorbereitet...
Moving CNF-Larp: {0}% ({1} of {2}) ||| CNF-Larp wird verschoben: {0} % ({1} von {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden im Ordner CNF-Larp: data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Der Mods-Ordner im CNF-Larp-Ordner. Der Launcher erstellt ihn, falls er fehlt. Der Ordner kann hier nicht geändert werden.
Add Custom Runner ||| Eigenen Runner hinzufügen
Add to favourites ||| Zu Favoriten hinzufügen
Remove from favourites ||| Aus Favoriten entfernen
Remove this custom runner? ||| Diesen eigenen Runner entfernen?
Open page ||| Seite öffnen
Installed ||| Installiert
Has its own page: Launch > {0} ||| Hat eine eigene Seite: Starten > {0}
Settings on its own page ||| Einstellungen auf eigener Seite
Open its page: settings, updates and the log. ||| Öffnet die eigene Seite: Einstellungen, Updates und das Log.
Game Settings ||| Spieleinstellungen
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Öffnet die GitHub-Seite von Vodka im Browser.
Select Version ||| Version wählen
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Wähle eine beliebige GitHub-Version, auch Vorabversionen. Ihr Commit wird heruntergeladen und gebaut.
Checks whether a newer release or commit is available. ||| Prüft, ob eine neuere Version oder ein neuerer Commit verfügbar ist.
New source is downloaded. Build it to get vodka.exe. ||| Neuer Quellcode wurde heruntergeladen. Baue ihn, um vodka.exe zu erhalten.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Nur beim ersten Start: Vodka kompiliert Shader — das kann mehrere zehn Minuten dauern (etwa 30–40 Min. auf einer 16-GB-Karte); Ladezeiten sind lang, nicht schließen. Bleibt der Bildschirm nach dem Kompilieren grau oder untätig, drücke einmal Enter im Spielfenster.
Larpcity in Larp Based ||| Larpcity in Larp Based
Original CNF in Larp Based ||| Original-CNF in Larp Based
Larp-AMD in Larp Based ||| Larp-AMD in Larp Based
Built from source (Stable or Select Version) ||| Aus dem Quellcode gebaut (Stable oder gewählte Version)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Larp-basierter Larp-CNF-Runner
Vodka Mods Folder ||| Vodka-Mods-Ordner
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Der Mods-Ordner im Vodka-Ordner (standardmäßig %LOCALAPPDATA%\larp\mods). Vodka lädt beim nächsten Start jede .dll und .asi darin. Es lädt auch die Mods im Ordner mods neben vodka.exe, der hier nicht angezeigt wird. Der Ordner kann hier nicht geändert werden.
Gimzzy Mods Folder ||| Gimzzy-Mods-Ordner
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Der Mods-Ordner im Gimzzy-Ordner. Der Launcher erstellt ihn nicht. Der Ordner kann hier nicht geändert werden.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy lädt noch keine Mods. Dateien in diesem Ordner haben keine Wirkung.
Pipeline / shared cache for Vodka ||| Pipeline-/Shared-Cache für Vodka
Interface size ||| Oberflächengröße
# Play time
Play time ||| Spielzeit
No play time yet. It is counted from Play until the game closes. ||| Noch keine Spielzeit. Sie wird ab Spielen gezählt, bis das Spiel geschlossen wird.
{n0} h {n1} min ||| {n0} Std. {n1} Min.
{n0} h ||| {n0} Std.
{n0} min ||| {n0} Min.
less than a minute ||| weniger als eine Minute
Played: {0} ||| Gespielt: {0}
In all: {0} ||| Insgesamt: {0}
Running now ||| Läuft gerade
Last played {0} ||| Zuletzt gespielt {0}
Played {0} this time, {1} in all. ||| Diesmal {0} gespielt, insgesamt {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Quick Play ist noch nicht eingerichtet. Richte es zuerst auf der Startseite ein.
{0} is not installed. Install it on the Larp Based page first. ||| {0} ist nicht installiert. Installiere es zuerst auf der Seite Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} ist nicht installiert. Installiere es zuerst im Launcher.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Es gibt keinen Runner namens '{0}'. Nutze cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay oder die ID eines Runners (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Tritt unserem Discord bei, um Hilfe zu bekommen
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| Keine Dateiauswahl gefunden. Installiere zenity oder kdialog, oder gib den Pfad in das Feld ein und drücke Enter.
The game folder does not exist: {0} ||| Der Spielordner existiert nicht: {0}
The game exe does not exist: {0} ||| Die Spiel-Exe existiert nicht: {0}
Local folder... ||| Lokaler Ordner...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| Einen lokalen Quellordner statt einer GitHub-Adresse verwenden: Nichts wird heruntergeladen, aktualisiert oder geprüft.
# Portwatch Mods
Browse Portwatch mods ||| Portwatch-Mods durchsuchen
Portwatch Mods ||| Portwatch-Mods
Search mods or creators ||| Mods oder Autoren suchen
All categories ||| Alle Kategorien
Most liked ||| Beliebteste
Newest ||| Neueste
Mod menus ||| Mod-Menüs
Script hooks ||| Skript-Hooks
Graphics ||| Grafik
Fun ||| Spaß
Multiplayer ||| Mehrspieler
Launchers ||| Launcher
Other ||| Sonstige
Choose a runner ||| Runner wählen
No eligible runners ||| Kein geeigneter Runner
Only reported working ||| Nur als funktionsfähig gemeldete Mods
Creator’s page ↗ ||| Zum Autor ↗
Compatibility ||| Kompatibilität
Positive reports / total reports ||| Positive Meldungen / alle Meldungen
No compatibility reports yet. ||| Noch keine Berichte zur Kompatibilität.
Reported working ||| Funktioniert laut Berichten
No reports for this runner. Check compatibility with the creator. ||| Keine Berichte für diesen Runner. Frag den Autor nach der Kompatibilität.
Compatibility is uncertain. Check the creator’s instructions. ||| Kompatibilität unklar. Beachte die Anleitung des Autors.
Choose a runner in the built-in installer. ||| Wähle im integrierten Installer einen Runner.
Follow the creator’s setup instructions for this project. ||| Folge der Anleitung des Autors für dieses Projekt.
Install a supported runner, then refresh. ||| Installiere einen unterstützten Runner und aktualisiere die Liste.
Choose a runner to review the install. ||| Wähle einen Runner, um die Installation zu prüfen.
Open installer ||| Installer öffnen
Review install ||| Installation prüfen
View project ||| Projekt ansehen
Review installation ||| Installation prüfen
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Installiere nur Mods von vertrauenswürdigen Autoren. Mods können beim Start des Runners Code ausführen.
Files to add ||| Neue Dateien
Existing files will not be replaced. ||| Vorhandene Dateien werden nicht ersetzt.
VIctory runners share their mods folder. ||| VIctory-Runner nutzen einen gemeinsamen Mod-Ordner.
No matching mods. Try a different search or filter. ||| Keine passenden Mods. Ändere die Suche oder den Filter.
See the creator’s page for details. ||| Details findest du auf der Seite des Autors.
Loading Portwatch mods… ||| Portwatch-Mods werden geladen…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Live-Berichte sind nicht verfügbar. Der veröffentlichte Portwatch-Katalog wird angezeigt.
Could not load the Portwatch catalog. ||| Der Portwatch-Katalog konnte nicht geladen werden.
Checking the latest release… ||| Neueste Version wird geprüft…
Choose the release file for your runner. ||| Wähle die passende Datei für deinen Runner.
Downloading and checking files… ||| Dateien werden heruntergeladen und geprüft…
Installing… ||| Installation läuft…
Cancelled. ||| Abgebrochen.
The request timed out. Try again. ||| Zeitüberschreitung. Versuche es erneut.
No published release was found. Open the creator’s page. ||| Keine veröffentlichte Version gefunden. Öffne die Seite des Autors.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Keine unterstützte Datei mit SHA-256 gefunden. Öffne die Seite des Autors.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Dieses Paket erfordert eine besondere Einrichtung. Die Anleitung findest du auf der Seite des Autors.
The runner changed or is busy. Check the selection and try again. ||| Der Runner hat sich geändert oder ist beschäftigt. Prüfe die Auswahl und versuche es erneut.
This file already exists. No existing files will be replaced. ||| Diese Datei ist bereits vorhanden. Vorhandene Dateien werden nicht ersetzt.
Install VISE with the required plugins in this runner first. ||| Installiere zuerst VISE mit den nötigen Plugins für diesen Runner.
This package needs ViceHook in the runner’s mods folder. ||| Dieses Paket benötigt ViceHook im Mod-Ordner des Runners.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Diese ASI benötigt einen eindeutig erkannten Loader. Beachte die Anleitung des Autors für VISE oder ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| Die SHA-256-Prüfsumme weicht von GitHub ab. Es wurden keine Dateien installiert.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub begrenzt Anfragen. Versuche es später erneut oder öffne die Seite des Autors.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Dieser Runner hat keinen eigenen Mod-Ordner. Prüfe die Einstellungen oder lies die Anleitung des Autors.
Wait for the current operation or game to finish. ||| Warte, bis der aktuelle Vorgang oder das Spiel beendet ist.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Fügt Steam eine Verknüpfung hinzu, die den Launcher öffnet. Steam muss beim Hinzufügen geschlossen sein.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Fügt dem Radiorad deinen eigenen Sender hinzu: lokale Musik, YouTube, Plex oder Spotify. Installieren führt für jeden gewählten Runner das Installationsprogramm des Autors aus (VISE wird ebenfalls installiert, falls es fehlt). Löschen behält deine Musik und Einstellungen. VISE wird auch entfernt, wenn kein anderer Mod es verwendet.
Allow Co-Op ||| Co-Op erlauben
Before you start the game, press Runtime and download the required files. ||| Bevor du das Spiel startest, klicke auf Runtime und lade die benötigten Dateien herunter.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Das Direct3D Agility SDK fehlt. Lade es unter Runtime herunter, um Play zu aktivieren.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Lade einen fertigen Build aus den GitHub-Releases des Repositorys herunter. Es wird nichts gebaut.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Lade die Runtime-Dateien (DLSS, Streamline, FSR, ...) neben vodka.exe herunter.
Download the runtime files MiniXS uses, into its folder. ||| Lade die Runtime-Dateien, die MiniXS verwendet, in seinen Ordner herunter.
Downloads the newest release and runs its installer. ||| Lädt das neueste Release herunter und startet dessen Installationsprogramm.
Downloads the newest stable MiniXS.exe. ||| Lädt die neueste stabile MiniXS.exe herunter.
Drop a runner folder to use it ||| Ziehe einen Runner-Ordner hierher, um ihn zu verwenden
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Aktiviere bei Darner die Mods, wenn du bei der Installation danach gefragt wirst. Du kannst außerdem die Option Mods laden unter Spieleinstellungen → Weitere Einstellungen → Tools ändern. Starte das Spiel neu und drücke dann F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Game settings: to change the game's settings, press F10 in the game. ||| Spieleinstellungen: Um die Einstellungen des Spiels zu ändern, drücke im Spiel F10.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Gameplay-Mod für VIctory, darner und die Larp-Runner. Bei der Installation wird gefragt, für welchen Runner er ist.
Install Stable ||| Stabile Version installieren
Install latest release ||| Neueste Version installieren
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Tastatur- und Mausbelegung für Vodka, über das eigene Installationsprogramm des Releases. Installieren lädt das neueste Release herunter und prüft es.
More runners will be added in the future. ||| In Zukunft werden weitere Runner hinzugefügt.
Music folder ||| Musikordner
New Mods ||| Neue Mods
Nothing is copied, moved or downloaded. ||| Es wird nichts kopiert, verschoben oder heruntergeladen.
Open the LarpCity error guide ||| Fehlerhandbuch von LarpCity öffnen
Pick any release, pre-releases included. ||| Wähle ein beliebiges Release, auch Vorabversionen.
Remove truekeys from Vodka ||| truekeys aus Vodka entfernen
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam zeigt diesen Namen für die Verknüpfung von Americas Launcher an. Klicke nach einer Änderung erneut auf Runner zu Steam hinzufügen.
The commit of the latest GitHub release (recommended). ||| Der Commit des neuesten GitHub-Releases (empfohlen).
The newest release with a Windows zip or exe. ||| Das neueste Release mit einer Windows-ZIP- oder EXE-Datei.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Schaltet Benachrichtigungen, eine Fortschrittsliste und die 100%-Checkliste frei. Installiert Achievements.dll in die gewählten Runner: Vodka, Community CNF-Larp, Larp-AMD und MiniXS. Drücke im Spiel F11, um die Liste anzuzeigen.
custom3 ||| custom3
dlaa ||| dlaa
dlss ||| dlss
fsr ||| fsr
fsr4 ||| fsr4
gimzzy ||| gimzzy
https://buymeacoffee.com/americaslauncher ||| https://buymeacoffee.com/americaslauncher
https://git.gtahub.st/recklessfish/CNF-Larp/ ||| https://git.gtahub.st/recklessfish/CNF-Larp/
minixs ||| minixs
new:game ||| new:game
new:gimzzy ||| new:gimzzy
new:larp ||| new:larp
new:launch ||| new:launch
new:mods ||| new:mods
new:runtime ||| new:runtime
new:savebackup ||| new:savebackup
new:vodka ||| new:vodka
original ||| Original
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
CNF-Larp was copied to  ||| CNF-Larp wurde kopiert nach 
Changes are saved at once. The game reads most of them while it runs. ||| Änderungen werden sofort gespeichert. Das Spiel liest die meisten davon, während es läuft.
Choose a SumoNoir Achievements version to download: ||| Wähle eine SumoNoir-Achievements-Version zum Herunterladen:
Choose a Vise Mod + Custom Radio version to download: ||| Wähle eine Vise Mod + Custom Radio-Version zum Herunterladen:
Choose the folder that has {0} ||| Wähle den Ordner, der {0} enthält
Choose the parent folder of Vodka's data, cache or mods folder. ||| Wähle den übergeordneten Ordner des Daten-, Cache- oder Mods-Ordners von Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Schließe zuerst Steam und versuche es erneut. Steam schreibt seine Verknüpfungsdatei während der Laufzeit neu, daher ginge die Änderung verloren.
Close the game first, then install or remove truekeys. ||| Schließe zuerst das Spiel und installiere oder entferne danach truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Schließe zuerst das Spiel. Ein Speicherstand kann nicht wiederhergestellt werden, während ein Spiel läuft.
Continue? ||| Fortfahren?
Contributions ||| Beiträge
Cool Start ||| Cool Start
Cool Start failed:  ||| Cool Start fehlgeschlagen: 
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start abgeschlossen. Deine exportierten Speicherstände, Daten, Mods und benutzerdefinierten Ordner wurden beibehalten.
Could not check the release page:  ||| Die Release-Seite konnte nicht geprüft werden: 
Could not delete darner.exe:  ||| darner.exe konnte nicht gelöscht werden: 
Could not delete everything about ReVIctory:  ||| Alles zu ReVIctory konnte nicht gelöscht werden: 
Could not delete everything about darner:  ||| Alles zu darner konnte nicht gelöscht werden: 
Could not delete everything:  ||| Alles konnte nicht gelöscht werden: 
Could not delete victory.exe:  ||| victory.exe konnte nicht gelöscht werden: 
Could not download Kerosene:  ||| Kerosene konnte nicht heruntergeladen werden: 
Could not download Menyoo DX12:  ||| Menyoo DX12 konnte nicht heruntergeladen werden: 
Could not download Vise Mod + Custom Radio:  ||| Vise Mod + Custom Radio konnte nicht heruntergeladen werden: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Das Installationsprogramm von Vise Mod + Custom Radio konnte zum Entfernen nicht abgerufen werden: 
Could not install SumoNoir Achievements:  ||| SumoNoir Achievements konnte nicht installiert werden: 
Could not install World Smith Trainer VI:  ||| World Smith Trainer VI konnte nicht installiert werden: 
Could not load the other releases from the release page:  ||| Die anderen Releases konnten nicht von der Release-Seite geladen werden: 
Could not make the saves.old backup:  ||| Das Backup saves.old konnte nicht erstellt werden: 
Could not move CNF-Larp:  ||| CNF-Larp konnte nicht verschoben werden: 
Could not move everything:  ||| Alles konnte nicht verschoben werden: 
Could not move the MiniXS folder:  ||| Der MiniXS-Ordner konnte nicht verschoben werden: 
Could not move the Vodka folder:  ||| Der Vodka-Ordner konnte nicht verschoben werden: 
Could not move the file:  ||| Die Datei konnte nicht verschoben werden: 
Could not open browser:  ||| Browser konnte nicht geöffnet werden: 
Could not open the file:  ||| Die Datei konnte nicht geöffnet werden: 
Could not open the folder:  ||| Der Ordner konnte nicht geöffnet werden: 
Could not open the music folder:  ||| Der Musikordner konnte nicht geöffnet werden: 
Could not open truekeys.ini:  ||| truekeys.ini konnte nicht geöffnet werden: 
Could not read the SumoNoir Achievements release page:  ||| Die Release-Seite von SumoNoir Achievements konnte nicht gelesen werden: 
Could not read the SumoNoir Achievements releases:  ||| Die Releases von SumoNoir Achievements konnten nicht gelesen werden: 
Could not read the Vise Mod + Custom Radio release page:  ||| Die Release-Seite von Vise Mod + Custom Radio konnte nicht gelesen werden: 
Could not read the Vise Mod + Custom Radio releases:  ||| Die Releases von Vise Mod + Custom Radio konnten nicht gelesen werden: 
Could not read the World Smith Trainer VI release page:  ||| Die Release-Seite von World Smith Trainer VI konnte nicht gelesen werden: 
Could not read the World Smith Trainer VI releases:  ||| Die Releases von World Smith Trainer VI konnten nicht gelesen werden: 
Could not rename the folder to CNF-Larp:  ||| Der Ordner konnte nicht in CNF-Larp umbenannt werden: 
Could not start darner.exe:  ||| darner.exe konnte nicht gestartet werden: 
Could not start the Kerosene script:  ||| Das Kerosene-Skript konnte nicht gestartet werden: 
Could not start the Menyoo installer:  ||| Das Menyoo-Installationsprogramm konnte nicht gestartet werden: 
Could not start the Vise Mod + Custom Radio installer:  ||| Das Installationsprogramm von Vise Mod + Custom Radio konnte nicht gestartet werden: 
Delete Achievements.dll from:  ||| Achievements.dll löschen aus: 
Delete everything in the mods folder of  ||| Alles im Mods-Ordner von löschen 
Delete worldsmith.dll from:  ||| worldsmith.dll löschen aus: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Lade die Runtime-Dateien herunter, die Vodka verwendet. "Alles herunterladen" legt jede Datei neben vodka.exe ab.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Mods für Darner aktivieren? Darner lädt beim nächsten Start jede DLL in seinem Mods-Ordner.
Install Achievements.dll into: ||| Achievements.dll installieren in:
Install an older SumoNoir Achievements ||| Eine ältere SumoNoir Achievements installieren
Install an older Vise Mod + Custom Radio ||| Eine ältere Vise Mod + Custom Radio installieren
Install into the plugins folder of: ||| In den Plugins-Ordner installieren von:
Installs on this PC ||| Auf diesem PC installiert
Kerosene is not installed for any runner. ||| Kerosene ist für keinen Runner installiert.
Larp build (not recognised) ||| Larp-Build (nicht erkannt)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Vodka-Ordner verschieben
No SumoNoir Achievements release with an Achievements.dll was found. ||| Es wurde kein SumoNoir-Achievements-Release mit einer Achievements.dll gefunden.
No Vise Mod + Custom Radio release with  ||| Kein Vise Mod + Custom Radio-Release mit 
No default builds or caches to remove. Custom folders are kept. ||| Keine Standard-Builds oder Caches zum Entfernen vorhanden. Benutzerdefinierte Ordner bleiben erhalten.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Kein Larp- oder Vodka-Runner mit seiner Spiel-EXE gefunden. Lege zuerst den Ordner des Runners fest (unter dessen Play-Schaltfläche).
No releases with a Windows zip or exe were found. ||| Keine Releases mit einer Windows-ZIP- oder EXE-Datei gefunden.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Noch kein Runner hat einen saves-Ordner. Starte einen Runner einmal, damit sein saves-Ordner (data\TITLE_ID\saves) erstellt wird.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| In diesem Ordner wurde kein Runner gefunden. Ziehe den Ordner hierher, der die .exe des Runners enthält.
No runner with its game exe was found. Install the runner first, then try again. ||| Kein Runner mit seiner Spiel-EXE gefunden. Installiere zuerst den Runner und versuche es dann erneut.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Kein Runner mit seiner Spiel-EXE gefunden. Lege zuerst den Ordner des Runners fest (unter dessen Play-Schaltfläche).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| In diesem Ordner wurden keine Speicherstände gefunden. Wähle einen saves-Ordner, den data-Ordner mit TITLE_ID\saves oder den Runner-Ordner mit dem data-Ordner.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Nichts gefunden. Ziehe stattdessen den Ordner des Runners auf den Launcher.
Pick a place outside the Vodka folder. ||| Wähle einen Ort außerhalb des Vodka-Ordners.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Der portable Modus benötigt einen beschreibbaren Ordner. Verschiebe den Launcher in einen Ordner, in den du schreiben kannst.
Re-Save failed:  ||| Re-Save fehlgeschlagen: 
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| truekeys aus dem Spielordner entfernen? Dabei wird auch seine truekeys.ini (deine Tastenbelegungen) gelöscht. Kopiere die Datei vorher, wenn du sie behalten möchtest.
Restore this save into  ||| Diesen Speicherstand wiederherstellen in 
Search finished. ||| Suche abgeschlossen.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Lege zuerst das Spiel fest (Ordner und game.exe). truekeys wird in den Spielordner gelegt.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Mehrere Runner verwenden diesen Ordner. Prüfe den Ordner unter der Play-Schaltfläche jedes Runners, bevor du ihn löschst.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Etwas ist schiefgelaufen. Der Launcher bleibt geöffnet; starte ihn neu, wenn er nicht wie erwartet funktioniert. Die Details stehen auch in crash.log.
Start  ||| Starten 
That folder is gone. ||| Dieser Ordner ist nicht mehr vorhanden.
The Vodka folder was moved to:  ||| Der Vodka-Ordner wurde verschoben nach: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Der aktuelle Speicherstand dort wird zuerst gesichert und dann ersetzt. Der ersetzte Ordner wird bis zur nächsten Wiederherstellung oder Installation als saves.replaced aufbewahrt.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Das Spiel hat seine Einstellungsdatei noch nicht erstellt. Starte das Spiel einmal (Spiel starten) und öffne dann die Spieleinstellungen erneut.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Das Spiel liegt in mehr als einem Ordner. Wähle den aus, mit dem du spielen möchtest; du kannst ihn in den Einstellungen ändern.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Das Spiel wurde nicht gefunden. Wähle den Spielordner und die ausführbare Spieldatei selbst aus.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Der Launcher kennt diesen Build nicht. Wähle die Seite aus, die ihn ausführen soll. Installieren oder Aktualisieren auf dieser Seite würde die Dateien ersetzen, und der Launcher fragt vorher nach.
The minixs folder in that location is not empty. Pick another folder. ||| Der Ordner minixs an diesem Ort ist nicht leer. Wähle einen anderen Ordner.
The save folder is gone. Start Vodka once, then press Refresh. ||| Der saves-Ordner ist nicht mehr vorhanden. Starte Vodka einmal und klicke dann auf Aktualisieren.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Der saves-Ordner ist nicht mehr vorhanden. Starte einmal einen Runner auf Victory-Basis und klicke dann auf Aktualisieren.
The save folder is gone. Start the runner once, then press Refresh. ||| Der saves-Ordner ist nicht mehr vorhanden. Starte den Runner einmal und klicke dann auf Aktualisieren.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Die Einrichtung wurde nicht abgeschlossen: configure ist nicht fertig geworden. Prüfe das Protokoll und wähle dann diese CNF-Version in Quick Play erneut aus, um configure erneut auszuführen.
This backup is locked. ||| Dieses Backup ist gesperrt.
This replaces the runner files in a folder you chose yourself: ||| Dies ersetzt die Runner-Dateien in einem Ordner, den du selbst gewählt hast:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Dies führt das Programm unten mit nvprofile aus. Es ändert das NVIDIA-Treiberprofil für vodka.exe und alle anderen Anwendungen, die es teilen. Die Einstellung bleibt nach der Deinstallation von Vodka erhalten.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Für dieses truekeys-Release gibt es keine SHA-256-Liste, daher kann der Download nicht geprüft werden. Trotzdem installieren?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Diese victory.exe gibt nicht an, zu welchem Runner sie gehört. Wähle den Runner, der sie verwenden soll.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Um einen selbst heruntergeladenen CNF-Ordner hinzuzufügen, klicke unter der Play-Schaltfläche auf Ordner wählen oder ziehe den Ordner auf den Launcher.
Use this folder for {0}? ||| Diesen Ordner für {0} verwenden?
VISE was not removed, because its installer could not be downloaded:  ||| VISE wurde nicht entfernt, da sein Installationsprogramm nicht heruntergeladen werden konnte: 
VIctory build (not recognised) ||| VIctory-Build (nicht erkannt)
Vodka now uses  ||| Vodka verwendet jetzt 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Warte, bis der aktuelle Vorgang oder das Spiel abgeschlossen ist, bevor du einen benutzerdefinierten Runner änderst.
Wait for the current operation or game to finish before changing the folder. ||| Warte, bis der aktuelle Vorgang oder das Spiel abgeschlossen ist, bevor du den Ordner änderst.
Wait for the current operation or game to finish before deleting files. ||| Warte, bis der aktuelle Vorgang oder das Spiel abgeschlossen ist, bevor du Dateien löschst.
Wait for the current operation or game to finish before resetting storage. ||| Warte, bis der aktuelle Vorgang oder das Spiel abgeschlossen ist, bevor du den Speicher zurücksetzt.
Which CNF version should Quick Play use? ||| Welche CNF-Version soll Quick Play verwenden?
Which copy of the game? ||| Welche Kopie des Spiels?
Which runner is Kerosene for? ||| Für welchen Runner ist Kerosene?
Which runner is Menyoo for? ||| Für welchen Runner ist Menyoo?
Which runner is this? ||| Für welchen Runner ist das?
You can change it in Settings. ||| Du kannst das in den Einstellungen ändern.
You have ||| Du hast
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Dein aktueller Speicherstand wurde in einem Backup-Ordner namens saves.old neben dem saves-Ordner aufbewahrt, für: 
Your game was found and selected: ||| Dein Spiel wurde gefunden und ausgewählt:
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe muss in den Ordner heruntergeladen werden, in dem sich deine Spieldateien und die EXE des Spiels befinden 
is ready to install ||| ist bereit zur Installation
truekeys is not installed in the game folder yet. ||| truekeys ist im Spielordner noch nicht installiert.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} befindet sich nicht in diesem Ordner. Wähle den Ordner, der die .exe enthält.
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Lokalen Ordner hinzufügen
Change Console ||| Konsole ändern
Choose the Game Folder and the Game Executable in Settings first. ||| Wähle zuerst in den Einstellungen den Spielordner und die ausführbare Spieldatei aus.
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start löscht alle installierten Runner (Victory / XCL), den Pipeline-/Shader-Cache und setzt die lokalen Dateien von Americas Launcher zurück.\n\nBist du sicher, dass du neu starten möchtest?
Export a save from this PC into a local zip, or import one back. ||| Exportiere einen Speicherstand von diesem PC in eine lokale ZIP-Datei oder importiere eine zurück.
Export/Import ▾ ||| Exportieren/Importieren ▾
Failed to delete Darner cache: ||| Darner-Cache konnte nicht gelöscht werden:
Failed to delete pipeline cache: ||| Pipeline-Cache konnte nicht gelöscht werden:
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch im CNF-Larp-Ordner gefunden: data\&lt;TITLE_ID&gt;\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch im CNF-Larp-AMD-Ordner gefunden: data\&lt;TITLE_ID&gt;\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch im CNF-Larp-Community-Ordner gefunden: data\&lt;TITLE_ID&gt;\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gefunden: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. Die Title-ID ist auf jedem Computer anders, daher sucht der Launcher sie für dich. Der Ordner kann hier nicht geändert werden.
Move folder ||| Ordner verschieben
Shared saves ||| Gemeinsame Spielstände
Share progress across runners and keep each runner’s original saves. ||| Teile den Fortschritt zwischen Runnern und behalte die ursprünglichen Spielstände jedes Runners.
Sharing with {0} ||| Gemeinsam genutzt von {0}
Shared progress is kept. Turn on to resume or change runners. ||| Der gemeinsame Fortschritt bleibt erhalten. Schalte die Freigabe ein, um fortzufahren oder die Runner zu ändern.
Shared save folder ||| Gemeinsamer Spielstandordner
View saves ||| Spielstände anzeigen
Choose runners ||| Runner auswählen
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Wähle mindestens zwei Runner für dasselbe Spiel. Alle Spielstände des Startrunners werden kopiert.
Use compatible save versions. The launcher does not merge or convert saves. ||| Verwende kompatible Spielstandversionen. Der Launcher führt Spielstände weder zusammen noch konvertiert er sie.
Start here ||| Hier starten
Turn on ||| Einschalten
Resume shared saves ||| Mit gemeinsamen Spielständen fortfahren
Choose at least two runners. Progress made while sharing was off stays separate. ||| Wähle mindestens zwei Runner. Fortschritte aus der Zeit ohne Freigabe bleiben getrennt.
Resume ||| Fortfahren
No readable saves ||| Keine lesbaren Spielstände
Different game title. ||| Anderes Spiel.
Start two runners for the same game and save in at least one of them. ||| Starte zwei Runner für dasselbe Spiel und speichere in mindestens einem davon.
Last saved by {0} ||| Zuletzt gespeichert mit {0}
Unknown runner ||| Unbekannter Runner
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Die ursprünglichen Spielstände jedes Runners wiederherstellen? Der gemeinsame Fortschritt bleibt in diesem Ordner.
Could not read shared saves. Check the folder and refresh. ||| Gemeinsame Spielstände konnten nicht gelesen werden. Prüfe den Ordner und aktualisiere die Ansicht.
Finish the interrupted move or restore before playing. ||| Schließe vor dem Spielen das unterbrochene Verschieben oder Wiederherstellen ab.
Turn off sharing to finish restoring the original saves. ||| Schalte die Freigabe aus, um die ursprünglichen Spielstände vollständig wiederherzustellen.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows konnte den Spielstandordner für {0} nicht wechseln. Schließe alle Explorer-Tabs und Apps, die auf die Spielstandordner oder deren Unterordner zugreifen, und versuche es erneut.
Close the game and wait for save or folder operations to finish first. ||| Schließe das Spiel und warte, bis alle Vorgänge für Spielstände oder Ordner abgeschlossen sind.
The selected runner folder or its shared link changed. ||| Der ausgewählte Runner-Ordner oder seine Verknüpfung hat sich geändert.
A saved original already exists. ||| Eine gesicherte Originalversion ist bereits vorhanden.
Shared save backups ||| Sicherungen gemeinsamer Spielstände
Move back to the default folder ||| Zurück in den Standardordner verschieben
Move shared saves to this folder? ||| Gemeinsame Spielstände in diesen Ordner verschieben?
Private saves and backup history will stay where they are. ||| Private Spielstände und der Sicherungsverlauf bleiben an ihrem bisherigen Speicherort.
Restore the shared backup from {0}? ||| Gemeinsame Sicherung vom {0} wiederherstellen?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Der gemeinsame Fortschritt wird für alle beteiligten Runner ersetzt. Der Launcher prüft zuerst eine Sicherung. Private Spielstände bleiben unverändert.
Shared saves and the best independent save each get {0} backup slots. ||| Gemeinsame Spielstände und der beste separate Spielstand haben je {0} Sicherungsplätze.
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Noch nicht gefunden. Starte CNF einmal, damit der Ordner data\\TITLE_ID\\saves erstellt wird, und klicke dann auf Aktualisieren.
Open this runner's GitHub page in your browser. ||| Öffne die GitHub-Seite dieses Runners in deinem Browser.
Please select the required information from the log. ||| Bitte wähle die benötigten Informationen aus dem Protokoll aus.
Re-Save brings back the saves from before Install for: ||| Re-Save stellt die Speicherstände von vor der Installation wieder her für:
Setup completed. ||| Einrichtung abgeschlossen.
Some files could not be deleted:\n ||| Einige Dateien konnten nicht gelöscht werden:\n
Streamline folder (bin\\x64) ||| Streamline-Ordner (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Die hier ausgewählte Konsolenversion wird gespeichert, und künftige Starts öffnen direkt die ausgewählte Konsole. Du kannst diese Option später in den Einstellungen oben rechts in Quick Play ändern.
The folder must be named \ ||| Der Ordner muss \"
This deletes darner.exe and the whole folder ||| Dies löscht darner.exe und den gesamten Ordner
This deletes victory.exe and the whole folder ||| Dies löscht victory.exe und den gesamten Ordner
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Dieser Ordner sieht nicht wie CNF-Larp aus. Wähle den Ordner, der bin\\larp.exe, series-s.cmd oder series-x.cmd enthält.
Wait until the CNF runner has finished, then delete it. ||| Warte, bis der CNF-Runner fertig ist, und lösche ihn dann.
Your own extra arguments and environment variables for each runner. ||| Deine eigenen zusätzlichen Argumente und Umgebungsvariablen für jeden Runner.
Adding OptiScaler will be available from the mod list. ||| Das Hinzufügen von OptiScaler wird über die Mod-Liste verfügbar sein.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Einfachere Einrichtung: Eine Einstiegsanleitung wird hinzugefügt, damit neue Nutzer schneller loslegen können.
•  Larp-AMD in CNF ||| •  Larp-AMD in CNF
•  Larpcity in CNF ||| •  Larpcity in CNF
•  Original CNF in CNF ||| •  Original-CNF in CNF
Quick Play will be more useful and better looking. ||| Quick Play wird nützlicher und schöner aussehen.
The Mods section will be improved and its mod list expanded. ||| Der Mods-Bereich wird verbessert und seine Modliste erweitert.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Die Runner Vodka, Larp-dilih und Gimzzy werden hinzugefügt.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Möchtest du eine neue Sprache im Launcher? Sende deine Sprachanfrage über den Link Fragen und Anfragen unten links.
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Die hier ausgewählte Konsolenversion wird gespeichert, und künftige Starts öffnen direkt die ausgewählte Konsole. Du kannst diese Option später in den Einstellungen oben rechts auf der Quick-Play-Karte ändern.
Select your language ||| Wähle deine Sprache
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Willkommen bei Americas Launcher. Dieser Launcher richtet Xbox-Series-X|S-(GDK)-Kompatibilitätsebenen automatisch ein, aktualisiert, baut und startet sie. Dieses Projekt ist nur für Spiele gedacht, die du rechtmäßig besitzt und auf deinem eigenen PC entpackt hast. Americas Launcher enthält, lädt herunter oder verteilt keine Spiele, Schlüssel oder Konsolen-SDK-Dateien.
Lets Start: ||| Los geht's:
Select Game folder and exe: ||| Spielordner und exe auswählen:
We recommend selecting the game folder and exe. ||| Wir empfehlen, den Spielordner und die exe auszuwählen.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Die Spiel-exe muss direkt im Spielordner liegen. Falls nicht, verschiebe die Spiel-exe zuerst in den Spielordner.
Let's begin ||| Los geht's
Welcome to ||| Willkommen bei
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Drücke Spielen, um das Spiel mit deinem Runner zu starten. Wenn du den Runner übersprungen hast, drücke hier zuerst Einrichtung starten.
Install, update and start the other runners. ||| Andere Runner installieren, aktualisieren und starten.
Add mods to your runners and open their mod folders. ||| Mods zu deinen Runnern hinzufügen und ihre Mod-Ordner öffnen.
Change the game folder, the exe, the language and more. ||| Spielordner, exe, Sprache und mehr ändern.
You can choose them on the first page of this setup. ||| Du kannst sie auf der ersten Seite dieser Einrichtung auswählen.
Set folder and exe ||| Ordner und exe
How to use ||| So wird's benutzt
empty ||| leer
Back ||| Zurück
Skip ||| Überspringen
Finish ||| Fertig
Welcome ||| Willkommen
to ||| bei
Setup your Runner ||| Runner einrichten
Xbox console ||| Xbox-Konsole
Resolution ||| Auflösung
Installing ||| Wird installiert
Install Done ||| Installation fertig
Building ||| Wird gebaut
Build Done ||| Build fertig
The install did not finish. Check the log. ||| Die Installation wurde nicht abgeschlossen. Prüfe das Protokoll.
The build did not finish. Check the log. ||| Der Build wurde nicht abgeschlossen. Prüfe das Protokoll.
Building can take 5 to 10 minutes. Please wait. ||| Das Bauen kann 5 bis 10 Minuten dauern. Bitte warten.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS installiert die neueste stabile Version. Es muss nichts gebaut werden.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Klicke unten auf einen Runner, um deinen Runner einzurichten, oder auf Weitere Runner, um weitere Runner zu installieren.
Other runners ||| Weitere Runner
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Einige Dateien im Quellcode dieses Runners wurden auf diesem PC geändert, und das Update ändert sie ebenfalls:
Replace them with the new version? A copy of your files is saved first. ||| Durch die neue Version ersetzen? Vorher wird eine Kopie deiner Dateien gespeichert.
Uninstall ||| Deinstallieren
Uninstall this recomp from your device. ||| Dieses Recomp von deinem Gerät deinstallieren.
Uninstall Darner from your device. ||| Darner von deinem Gerät deinstallieren.
Uninstall this CNF runner from your device. ||| Diesen CNF-Runner von deinem Gerät deinstallieren.
Delete FoxHound's installed files? ||| Die installierten Dateien von FoxHound löschen?
The launcher did not download this copy, so it does not delete it. ||| Diese Kopie wurde nicht vom Launcher heruntergeladen, deshalb löscht er sie nicht.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Abwechslungsreicheres Wetter
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Wenn dieser Mod läuft, wird die eigene Weather-fix-Einstellung von Vodka ausgeschaltet.
Weather Settings ||| Wettereinstellungen
Opens VarIableWeather.ini in the mods folder. ||| Öffnet VarIableWeather.ini im Mod-Ordner.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Das Wetter kommt in Phasen: zuerst das Wetter des Spiels, dann unbeständiges Wetter mit Wolken, Regen, Donner und Stürmen. Die Installation fragt, für welchen Runner sie ist. Wettereinstellungen bearbeitet VarIableWeather.ini (Phasenlänge, Varianz, Hurrikane).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Drücke im Spiel F8, um das SixM-Menü zu öffnen. Wähle einen Server, um gemeinsam zu spielen.
Host server ||| Server hosten
Opens the hosting guide. ||| Öffnet die Anleitung zum Hosten.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Mehrspieler für Larp: einander sehen, fahren, kämpfen und zusammen reden. Die Installation fragt, für welchen Runner sie ist. Server hosten erklärt, wie man einen Server betreibt.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Design
Dark ||| Dunkel
Light ||| Hell
System ||| System
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Standardmäßig aus. Aktiviere es, um einen Speicherordner für Runner desselben Spiels zu teilen. Jeder Runner behält seine eigenen Einstellungen.
""";
}
