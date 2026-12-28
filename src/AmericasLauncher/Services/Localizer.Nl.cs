// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Dutch text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string NlData = """
Actions ||| Acties
Updates ||| Updates
Check for all updates ||| Alles op updates controleren
Checks installed runners in this list ||| Controleert de geïnstalleerde runners in deze lijst
No installed runners ||| Geen runners geïnstalleerd
Not checked ||| Niet gecontroleerd
- New Update available ||| - Nieuwe update beschikbaar
Minimize ||| Minimaliseren
Maximize / Restore ||| Maximaliseren / Herstellen
Close ||| Sluiten
Github Page ||| GitHub-pagina
Home ||| Start
Launch ||| Starten
Save ||| Opslaan
Mods ||| Mods
Port Status ||| Poortstatus
Runners ||| Runners
Settings ||| Instellingen
Language ||| Taal
A new launcher update is available ||| Er is een nieuwe launcher-update beschikbaar
Questions & Requests? ||| Vragen & verzoeken?
Collapse menu ||| Menu inklappen
Expand menu ||| Menu uitklappen
General ||| Algemeen
Library ||| Bibliotheek
More ||| Meer
Show runner pages ||| Runnerpagina’s tonen
Hide runner pages ||| Runnerpagina’s verbergen
Latest ||| Nieuwste
Contributors ||| Bijdragers
release ||| versie
releases ||| versies
Newer ||| Nieuwer
Older ||| Ouder
change ||| wijziging
changes ||| wijzigingen
areas ||| onderdelen
fix ||| oplossing
fixes ||| oplossingen
Fix ||| oplossing
New ||| Nieuw
Click here ||| Klik hier
Rename this runner ||| Deze runner hernoemen
Launch options for this runner ||| Startopties voor deze runner
Runner Status ||| Runnerstatus
Please select a runner ||| Selecteer een runner
Runner Settings ||| Runner-instellingen
GPU: Off ||| GPU: Uit
Console: OFF ||| Console: UIT
Console: N/A ||| Console: n.v.t.
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Kies je grafische kaart (AMD, Nvidia of Uit). Bij Uit zijn de aanbevolen instellingen uitgeschakeld.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Klik om voor deze runner te wisselen tussen Xbox Series X, Xbox Series S en UIT.
↻  Update Source ||| ↻  Bron bijwerken
Download or update the runner's source with git. Nothing is built or run. ||| Downloadt of werkt de broncode van de runner bij met git. Er wordt niets gebouwd of gestart.
Install / Update ||| Installeren / Bijwerken
⚙  Build ||| ⚙  Bouwen
Build the source that is already downloaded. The source is not updated. ||| Bouwt de al gedownloade broncode. De broncode wordt niet bijgewerkt.
▶  Launch Game ||| ▶  Spel starten
Ultrawide (native) ||| Ultrabreed (standaardresolutie)
Start maximized ||| Gemaximaliseerd starten
Emulator version: - ||| Emulatorversie: -
Emulator version: not installed ||| Emulatorversie: niet geïnstalleerd
Emulator version: unknown ||| Emulatorversie: onbekend
Emulator version: {0} ||| Emulatorversie: {0}
Source: {0} · not built yet ||| Bron: {0} · nog niet gebouwd
Source: {0} · built: {1} ||| Bron: {0} · gebouwd: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Spelmap en spel-exe zijn niet geselecteerd. Selecteer ze in Instellingen.
Send ||| Verzenden
Git is unavailable ||| Git is niet beschikbaar
Downloaded, not built ||| Gedownload, niet gebouwd
Not installed ||| Niet geïnstalleerd
Checking for updates... ||| Controleren op updates...
Source newer than build ||| Bron nieuwer dan build
Up to date ||| Up-to-date
New update available ||| Nieuwe update beschikbaar
Could not check for updates ||| Kon niet controleren op updates
Best with Both ||| Best met beide
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| Eén runner voor beide fabrikanten. Bovenaan zit een knop AMD | NVIDIA: die vindt je kaart en opent de juiste editie.
Best with Nvidia ||| Best met Nvidia
Best with Unknown ||| Best met Onbekend
Custom GitHub Repository ||| Aangepaste GitHub-repository
Green: Runner is installed and up to date. ||| Groen: runner is geïnstalleerd en up-to-date.
Red: Runner repository was deleted or is no longer working. ||| Rood: runner-repository is verwijderd of werkt niet meer.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Geel: nieuwe bron upstream (Bron bijwerken), of gedownload maar nog niet gebouwd (Bouwen).
Yellow: Runner is installed, but an update is available. ||| Geel: runner is geïnstalleerd, maar er is een update beschikbaar.
Black: Runner is not built yet. ||| Zwart: runner is nog niet gebouwd.
Black: Runner is not installed yet. ||| Zwart: runner is nog niet geïnstalleerd.
Welcome to Americas Launcher ||| Welkom bij Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installeer een runner, kies je instellingen en start je eigen kopie van het spel. De Launcher is gratis en blijft altijd gratis.
Quick Play ||| Quick Play
Start setup ||| Installatie starten
Check Update ||| Controleren op update
Build ||| Bouwen
Play ||| Spelen
Update ||| Bijwerken
Quick Play settings ||| Quick Play-instellingen
Change Settings ||| Instellingen wijzigen
New Setup ||| Nieuwe installatie
Delete Setup ||| Installatie verwijderen
Planned / Future Updates ||| Geplande / toekomstige updates
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Er worden na verloop van tijd meer launchertalen toegevoegd (Engels, Russisch, Spaans, Frans, Turks, Pools, Portugees en Vereenvoudigd Chinees zijn al beschikbaar).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  De Kelvaroq-runner wordt toegevoegd. Die wordt nog gebouwd door de eigen ontwikkelaar en wordt hier toegevoegd zodra hij is gepubliceerd.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Runner-updates worden ondersteund, en de launcher wordt daarmee up-to-date gehouden.
Release Notes ||| Releaseopmerkingen
Record run ||| Meting starten
Frame count ||| Aantal frames
Slowest {0} · FPS ||| Traagste {0} · FPS
Measure performance ||| Prestaties meten
Use the same route and settings. FPS is based on PresentMon intervals. ||| Gebruik dezelfde route en instellingen. FPS is gebaseerd op de intervallen van PresentMon.
Import CSV ||| CSV importeren
Copy report ||| Rapport kopiëren
Export JSON ||| JSON exporteren
Clear results ||| Resultaten wissen
Average FPS ||| Gemiddelde FPS
Duration (s) ||| Duur (s)
Swap chains ||| Wisselketens
Start a game or import a PresentMon CSV. ||| Start een spel of importeer een CSV van PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Deze PresentMon-console uitvoeren? De opname start na 5 seconden.
Reports include measurements only. ||| Rapporten bevatten alleen meetwaarden.
Capture failed. Check the game and PresentMon. ||| Opname mislukt. Controleer het spel en PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Kies een CSV voor één proces met MsBetweenPresents.
Report copied. ||| Rapport gekopieerd.
Copy or save log ||| Logboek kopiëren of opslaan
Copy log ||| Logboek kopiëren
Save log ||| Logboek opslaan
Log copied. ||| Logboek gekopieerd.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Veelgebruikte paden zijn verborgen. Verwijder andere persoonlijke informatie voordat je het logboek deelt.
Apply ||| Toepassen
Vodka in Larp Based ||| Vodka onder Larp Based
Gimzzy in Larp Based ||| Gimzzy onder Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Voor het spel zijn niet alle runtimecomponenten vereist. Download alleen wat je nodig hebt.
Buy me a coffee ||| Trakteer me op een koffie
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Controleer op update, bouw en speel dan.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Eenmalig instellen: kies een runner en de instellingen. Daarna is het alleen nog Controleren op update, Bouwen en Spelen.
Darner has nothing to build: Update downloads darner.exe. ||| Darner heeft niets om te bouwen: Bijwerken downloadt darner.exe.
Setup saved. Press Check Update. ||| Installatie opgeslagen. Druk op Controleren op update.
Checking... ||| Controleren...
darner.exe is not downloaded yet. Press Update. ||| darner.exe is nog niet gedownload. Druk op Bijwerken.
A new release is available ({0}). Press Update. ||| Er is een nieuwe release beschikbaar ({0}). Druk op Bijwerken.
A new release is available. Press Update. ||| Er is een nieuwe release beschikbaar. Druk op Bijwerken.
Up to date. ||| Up-to-date.
Not installed yet. Press Update to download it, then Build. ||| Nog niet geïnstalleerd. Druk op Bijwerken om het te downloaden en daarna op Bouwen.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Deze aangepaste runner heeft nog geen GitHub-URL. Gebruik het tandwiel > Instellingen wijzigen.
Could not read the latest release. ||| Kon de nieuwste release niet lezen.
Could not check (offline or git missing). ||| Kon niet controleren (offline of git ontbreekt).
Could not check: {0} ||| Kon niet controleren: {0}
Rename runner ||| Runner hernoemen
Name for this Custom Runner: ||| Naam voor deze aangepaste runner:
OK ||| OK
Cancel ||| Annuleren
Next ||| Volgende
1. Choose the runner for Quick Play: ||| 1. Kies de runner voor Quick Play:
Darner: DLSS settings ||| Darner: DLSS-instellingen
{0}: Custom Runner settings ||| {0}: instellingen aangepaste runner
{0}: Recommended settings & Launch options ||| {0}: aanbevolen instellingen & startopties
Save and finish setup ||| Opslaan en installatie afronden
Save and close ||| Opslaan en sluiten
New Custom Runner ||| Nieuwe aangepaste runner
{0}: settings ||| {0}: instellingen
Add runner ||| Runner toevoegen
Enter the GitHub URL of this Custom Runner first. ||| Voer eerst de GitHub-URL van deze aangepaste runner in.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Quick Play-installatie verwijderen? Geïnstalleerde runners en hun instellingen blijven behouden.
Start a new setup? It replaces the current one. ||| Een nieuwe installatie starten? Die vervangt de huidige.
  by TrustNo1-Coder |||   door TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Voorheen Nvidia - VIctory: hernoemd naar Darner, maar het draait nog hetzelfde. Best met Nvidia. Installeren downloadt de nieuwste darner.exe uit de Darner-releases op git.gtahub.st; Spelen met Framegen start hem en toont hieronder zijn log.
1. Get the runner ||| 1. Haal de runner op
Install ▾ ||| Installeren ▾
Install last ||| Nieuwste installeren
Install old ||| Oudere installeren
Downloads the newest darner.exe. ||| Downloadt de nieuwste darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Nieuwste installeren downloadt de nieuwste darner.exe. Oudere installeren laat je een eerdere release kiezen. Beide vragen waar het bestand moet worden opgeslagen.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Kies een eerdere release van darner.exe, voor als de nieuwste kapot is.
Install an older version ||| Een oudere versie installeren
Choose a release of darner.exe to download: ||| Kies een release van darner.exe om te downloaden:
Loading releases... ||| Releases laden...
Could not load the releases: {0} ||| Kon de releases niet laden: {0}
No releases with a darner.exe were found. ||| Er zijn geen releases met een darner.exe gevonden.
{0}  (installed) ||| {0}  (geïnstalleerd)
Install old ||| Oudere installeren
Check for updates ||| Controleren op updates
Checks whether the runner has a newer release. ||| Controleert of de runner een nieuwere release heeft.
2. Play ||| 2. Spelen
Play with Framegen ||| Spelen met Framegen
Starts the downloaded darner.exe. ||| Start de gedownloade darner.exe.
Stop ||| Stoppen
3. DLSS settings ||| 3. DLSS-instellingen
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Dezelfde instellingen als het F1-menu van het spel, opgeslagen in darner-settings.txt (alleen deze worden gewijzigd; de rest van het bestand blijft zoals het is). Wordt toegepast bij de volgende start.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Om deze instellingen te wijzigen, installeer je de Darner-runner en start je het spel één keer. Het instellingenbestand wordt automatisch aangemaakt wanneer het draait.
FRAME GENERATION ||| FRAME GENERATION
FRAME GEN TYPE ||| FRAME GEN TYPE
FRAME RATE CAP ||| FRAME RATE CAP
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| SERIES X PICTURE
SERIES S PICTURE (sets the DLSS mode) ||| SERIES S PICTURE (stelt de DLSS-modus in)
DLSS MODEL ||| DLSS MODEL
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Een mod, niet van dit project: DLSS-framegeneratie op RTX 20- en 30-kaarten.
FPS at the top ||| FPS bovenaan
Shows the frame rate at the top of the picture. ||| Toont de framerate bovenaan het beeld.
Stats panel (F3) ||| Statistiekenpaneel (F3)
The stats panel in the game. ||| Het statistiekenpaneel in het spel.
Fullscreen (no border) ||| Volledig scherm (zonder rand)
Mouse capture ||| Muisvastlegging
Mouse and keyboard ||| Muis en toetsenbord
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Speelt met muis en toetsenbord (F1 > KEY BINDINGS in het spel wijzigt de toetsen).
Keybinds ||| Toetsbindingen
Preload shaders (next start only) ||| Shaders vooraf laden (alleen bij volgende start)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Maakt alle shaders voordat het spel start: duurt even, mogelijk lang. Gebeurt één keer, bij het volgende Spelen met Framegen.
Other settings ||| Overige instellingen
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| De rest van het F1-menu van het spel: beeldinstellingen, besturing en prestatieschakelaars. Wordt opgeslagen met dezelfde knop Opslaan.
Save settings ||| Instellingen opslaan
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Tip: zodra je in het spel bent, druk op F1 om het eigen instellingenmenu van het spel te openen (DLSS, framegeneratie, framerate-limiet en meer).
Log ||| Log
Installed: {0} (release {1}) ||| Geïnstalleerd: {0} (release {1})
Installed: {0} ||| Geïnstalleerd: {0}
Not installed yet. Click Install. ||| Nog niet geïnstalleerd. Klik op Installeren.
Downloading darner.exe... ||| darner.exe downloaden...
Downloading darner.exe... {n0}% ||| darner.exe downloaden... {n0}%
Downloading darner.exe... {n0} MB ||| darner.exe downloaden... {n0} MB
Install failed: {0} ||| Installeren mislukt: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Nieuwste release: {0}. De geïnstalleerde versie is onbekend: klik op Installeren om bij te werken.
Up to date (release {0}). ||| Up-to-date (release {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Er is een update beschikbaar ({0} -> {1}). Klik op Installeren om bij te werken.
Could not check (offline?). ||| Kon niet controleren (offline?).
Loaded from {0} ||| Geladen van {0}
Saved. Applies at the next start of darner.exe. ||| Opgeslagen. Wordt toegepast bij de volgende start van darner.exe.
Could not save: {0} ||| Kon niet opslaan: {0}
Choose the folder with your game files and exe ||| Kies de map met je spelbestanden en exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe moet worden gedownload naar de map waar je spelbestanden en de exe van het spel staan (de map die game_scarlett_master.exe bevat).
Next, choose that folder. ||| Kies vervolgens die map.
Mouse and keyboard defaults (Darner) ||| Standaardwaarden muis en toetsenbord (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Zet "Muis en toetsenbord" aan en sla op. Druk in het spel op F1 > Key bindings (muis en toetsenbord) om de toetsen te wijzigen. Ze worden opgeslagen in bindings.ini in {0}.
Sensitivity ||| Gevoeligheid
Move up ||| Omhoog bewegen
Move down ||| Omlaag bewegen
Move left ||| Links bewegen
Move right ||| Rechts bewegen
Right trigger (RT) ||| Rechter trigger (RT)
Left trigger (LT) ||| Linker trigger (LT)
Left bumper (LB) ||| Linker bumper (LB)
Right bumper (RB) ||| Rechter bumper (RB)
Left stick click (LS) ||| Linker stick-klik (LS)
Right stick click (RS) ||| Rechter stick-klik (RS)
Menu ||| Menu
View ||| View
D-pad up ||| D-pad omhoog
D-pad down ||| D-pad omlaag
D-pad left ||| D-pad links
D-pad right ||| D-pad rechts
Data is fetched live from  ||| Gegevens worden live opgehaald van 
Loading... ||| Laden...
Refresh ||| Vernieuwen
Overall progress · closest effort to playable ||| Totale voortgang · dichtst bij speelbaar
Top 3 avg: --% ||| Gemiddelde top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Gemiddelde top 3: {0}% · Bereikt: {1}
Story progress ||| Verhaalvoortgang
Rendering ||| Rendering
Performance ||| Prestaties
Stability ||| Stabiliteit
What changed ||| Wat er is veranderd
Click any runner to open its GitHub repository in your browser. ||| Klik op een runner om de GitHub-repository in je browser te openen.
Open GitHub ↗ ||| GitHub openen ↗
Standalone program. Opens its GitHub repository. ||| Zelfstandig programma. Opent de GitHub-repository.
Report a test ||| Een test melden
Failed to load: {0} ||| Laden mislukt: {0}
All Victory-based runners support this page. ||| Alle op Victory gebaseerde runners ondersteunen deze pagina.
Save folder ||| Opslagmap
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. De titel-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Open save folder ||| Opslagmap openen
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nog geen opslagmap. Installeer de Darner-runner en start het spel één keer; de map wordt automatisch aangemaakt.
Only works with the Darner based runner. ||| Werkt alleen met de op Darner gebaseerde runner.
Mods folder ||| Modsmap
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. De launcher maakt hem aan als hij ontbreekt. De runner laadt bij de volgende start elke .dll erin. De map kan hier niet worden gewijzigd.
Open mods folder ||| Modsmap openen
No mods are installed. ||| Er zijn geen mods geïnstalleerd.
Installed in the mods folder: {0} ||| Geïnstalleerd in de modsmap: {0}
The mods folder could not be created: {0} ||| De modsmap kon niet worden aangemaakt: {0}
Open folder ||| Map openen
Could not open the folder: {0} ||| Kon de map niet openen: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Configureer je spelmap, het pad naar het uitvoerbare bestand, opslag en launcher-updates.
Check for Updates ||| Controleren op updates
Auto Update: OFF ||| Automatisch bijwerken: UIT
Auto Update: ON ||| Automatisch bijwerken: AAN
Discord RPC: OFF ||| Discord RPC: UIT
Discord RPC: ON ||| Discord RPC: AAN
Show Build: OFF ||| Build tonen: UIT
Show Build: ON ||| Build tonen: AAN
Current version ||| Huidige versie
Current version: v{0} ||| Huidige versie: v{0}
Update Now ||| Nu bijwerken
Game Folder ||| Spelmap
Select Game Folder ||| Spelmap selecteren
Game Executable ||| Spel-exe
Select Game Exe ||| Spel-exe selecteren
In Settings, select the folder containing your game files. ||| Kies in Instellingen de map met de spelbestanden.
In Settings, select the game's .exe file inside the Game Folder. ||| Kies in Instellingen het .exe-bestand van het spel in de spelmap.
Use the folder containing this .exe as your new Game Folder? ||| De map met dit .exe-bestand als nieuwe spelmap gebruiken?
Open Settings ||| Instellingen openen
Custom Runners ||| Aangepaste runners
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runners die je hebt toegevoegd vanuit de Start-lijst. Voer de GitHub-repository-URL in zonder .git aan het eind. Voorbeeld: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| De naam en URL worden gewist. Geïnstalleerde bestanden blijven bewaard.
GitHub repository URL ||| GitHub-repository-URL
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Voorbeeld: https://github.com/Marvisak/VIctory (zonder .git aan het eind)
Progress and logs for {0} are on its page. ||| Voortgang en logs van {0} staan op de bijbehorende pagina.
Recommended Settings & Launch Options ||| Aanbevolen instellingen & startopties
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Wat het project van elke runner aanbeveelt (kies je GPU op het startscherm), plus je eigen extra argumenten en variabelen daarvoor. Die van jou gaan voor op de aanbevolen.
Recommended settings ||| Aanbevolen instellingen
Recommended settings: ON ||| Aanbevolen instellingen: AAN
Recommended settings: OFF ||| Aanbevolen instellingen: UIT
Launch options ||| Startopties
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| EXTRA ARGUMENTEN
Added after the runner's own arguments, e.g. --console series-s ||| Wordt toegevoegd na de eigen argumenten van de runner, bijv. --console series-s
ENVIRONMENT VARIABLES ||| OMGEVINGSVARIABELEN
Name ||| Naam
Value ||| Waarde
Remove ||| Verwijderen
None yet. Add one, or paste a list of NAME=value lines. ||| Nog geen. Voeg er een toe, of plak een lijst met NAAM=waarde-regels.
+ Add ||| + Toevoegen
Add a variable ||| Een variabele toevoegen
Paste list ||| Lijst plakken
Add NAME=value lines from the clipboard ||| NAAM=waarde-regels uit het klembord toevoegen
Copy list ||| Lijst kopiëren
Copy these variables as NAME=value lines ||| Kopieer deze variabelen als NAAM=waarde-regels
Remove all ||| Alles verwijderen
Remove every variable for this runner ||| Alle variabelen voor deze runner verwijderen
Storage & Cache ||| Opslag & cache
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start verwijdert standaardbuilds en caches. Opgeslagen spellen, mods en aangepaste mappen blijven behouden.
Remove the builds and caches listed below? ||| De onderstaande builds en caches verwijderen?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Alle bestanden in deze mappen behalve data, saves en mods worden verwijderd. Geëxporteerde spellen, aangepaste mappen en spelbestanden blijven behouden.
Cool Start (Reset) ||| Cool Start (reset)
Review default builds and caches before deleting them ||| Controleer de standaardbuilds en caches voordat je ze verwijdert
Refresh Sizes ||| Groottes vernieuwen
Custom Directories ||| Aangepaste mappen
Runners Folder ||| Runnermap
Browse... ||| Bladeren...
Reset ||| Resetten
Pipeline Cache ||| Pipelinecache
Pipeline / Shader Cache ||| Pipeline- / shadercache
Delete Cache ||| Cache verwijderen
Installed Runners ||| Geïnstalleerde runners
Delete ||| Verwijderen
Review Before Build: OFF ||| Controleren voor bouwen: UIT
Review Before Build: ON ||| Controleren voor bouwen: AAN
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Splitst Installeren / Bijwerken in Bron bijwerken (downloadt de runner met git, bouwt en start niets) en Bouwen (bouwt de gedownloade broncode zonder die bij te werken), zodat de nieuwe code van een runner kan worden gecontroleerd voordat die wordt gebouwd.
Select Custom Runners Directory ||| Map voor aangepaste runners selecteren
Select Custom Pipeline / Shader Cache Directory ||| Map voor aangepaste pipeline- / shadercache selecteren
Select the game folder ||| Selecteer de spelmap
Select the game exe (game_scarlett_master.exe) ||| Selecteer de spel-exe (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Aanbevolen instellingen zijn uitgeschakeld voor Darner (de runner beheert zijn eigen instellingen).
GPU is set to Off — recommended settings are disabled. ||| GPU staat op Uit — aanbevolen instellingen zijn uitgeschakeld.
This runner has no recommended settings. ||| Deze runner heeft geen aanbevolen instellingen.
Arguments: {0} ||| Argumenten: {0}
Environment variables: none. ||| Omgevingsvariabelen: geen.
Environment variables: ||| Omgevingsvariabelen:
No runners are installed yet. Install one on the Launch page first. ||| Er zijn nog geen runners geïnstalleerd. Installeer er eerst een op de pagina Starten.
Nothing to paste: copy lines like NAME=value first. ||| Niets om te plakken: kopieer eerst regels zoals NAAM=waarde.
Nothing to copy yet. ||| Nog niets om te kopiëren.
Copied {n0} variable(s) to the clipboard. ||| {n0} variabele(n) naar het klembord gekopieerd.
Could not copy: {0} ||| Kon niet kopiëren: {0}
Not saved: {0} ||| Niet opgeslagen: {0}
Saved. No launch options. It starts normally. ||| Opgeslagen. Geen startopties. Het start normaal.
No launch options. It starts normally. ||| Geen startopties. Het start normaal.
Saved. {n0} variable(s), arguments: {1}. ||| Opgeslagen. {n0} variabele(n), argumenten: {1}.
Saved. {n0} variable(s). ||| Opgeslagen. {n0} variabele(n).
{n0} variable(s), arguments: {1}. ||| {n0} variabele(n), argumenten: {1}.
{n0} variable(s). ||| {n0} variabele(n).
Add a name. ||| Voeg een naam toe.
A name cannot contain =. ||| Een naam mag geen = bevatten.
This name is already in a row above. ||| Deze naam staat al in een rij hierboven.
Checking for updates... ||| Controleren op updates...
No releases published yet (current: v{0}). ||| Nog geen releases gepubliceerd (huidig: v{0}).
Update available: {0} (current: v{1}). ||| Update beschikbaar: {0} (huidig: v{1}).
You are up to date (v{0}). ||| Je bent up-to-date (v{0}).
Latest release: {0} (current: v{1}). ||| Nieuwste release: {0} (huidig: v{1}).
Could not check for updates: {0} ||| Kon niet controleren op updates: {0}
Update failed: {0} ||| Update mislukt: {0}
Update {0} found, but its download is not ready yet. ||| Update {0} gevonden, maar de download is nog niet klaar.
Updating to {0}... the launcher restarts by itself. ||| Bijwerken naar {0}... de launcher start zichzelf opnieuw.
Updating to {0}: {1} ||| Bijwerken naar {0}: {1}
Auto Update failed: {0} ||| Automatisch bijwerken mislukt: {0}
Downloading update... ||| Update downloaden...
Extracting update... ||| Update uitpakken...
Restarting launcher... ||| Launcher opnieuw starten...
Downloading update... {0}% ||| Update downloaden... {0}%
Checking the download... ||| De download controleren...
Installing update... ||| Update installeren...
Error ||| Fout
Cool Start (Clean Reset) ||| Cool Start (schone reset)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start verwijdert alle geïnstalleerde runners (Victory / XCL), de pipeline-/shadercache en zet de lokale bestanden van Americas Launcher terug.
Are you sure you want to start fresh? ||| Weet je zeker dat je opnieuw wilt beginnen?
Cool Start complete. All runners and local files have been reset. ||| Cool Start voltooid. Alle runners en lokale bestanden zijn gereset.
Cool Start failed: {0} ||| Cool Start mislukt: {0}
Remove all {n0} environment variable(s) for {1}? ||| Alle {n0} omgevingsvariabele(n) voor {1} verwijderen?
Remove all variables ||| Alle variabelen verwijderen
Failed to delete pipeline cache: {0} ||| Pipelinecache verwijderen mislukt: {0}
Failed to delete {0}: {1} ||| Verwijderen van {0} mislukt: {1}
No GitHub URL is set for this runner yet. ||| Er is nog geen GitHub-URL ingesteld voor deze runner.
Could not open browser: {0} ||| Kon browser niet openen: {0}
Before you launch ||| Voordat je start
Show Pre-launch Tips: ON ||| Tips vóór het starten tonen: AAN
Show Pre-launch Tips: OFF ||| Tips vóór het starten tonen: UIT
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Toont de tips voordat een spel start. Zet dit uit om dat venster over te slaan; je kunt het hier altijd weer aanzetten.
Don't show this again ||| Niet meer tonen
Before the game starts: ||| Voordat het spel start:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • De optie Pipeline bestaat niet meer. Het spel verzamelt zijn cache al terwijl je speelt. Bij de tweede of derde keer dat je speelt, zijn de pipelines gebouwd.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • De optie Xbox Series S / X werkt niet bij sommige runners. Krijg je een zwart scherm of een crash, probeer dan de andere Xbox Series-versie.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Het wordt aanbevolen de aanbevolen instellingen van elke runner te gebruiken. Je ziet de aanbevolen instellingen en wat ze doen in Instellingen.
What limits FPS (F2) ||| Wat beperkt de FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Een regel bovenaan toont wat de framerate tegenhoudt (de kaart, de CPU, shaders die nog worden gemaakt) en wat kan helpen. F2 zet dit aan of uit tijdens het spelen.
Controls ||| Besturing
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Automatisch: controllerprompts, toetsenbordprompts als muis en toetsenbord aan staan. Gamepad, DualSense: alleen controllers. Toetsenbord: het spel ziet altijd het toetsenbord en de muis.
Vehicle auto-center ||| Voertuig automatisch centreren
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Aan: het spel zwenkt de camera terug achter een voertuig dat je bestuurt. Uit: de camera blijft waar je hem hebt gedraaid.
English keyboard ||| Engels toetsenbord
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Aan: in het spelvenster wordt een Engelse toetsenbordindeling gebruikt, zodat een andere invoertaal de toetsen niet overneemt.
GPU (part of its name) ||| GPU (deel van de naam)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Welke grafische kaart het spel draait, op een pc met meer dan één. Automatisch laat Windows en het spel kiezen.
Frame gen paused in movies ||| Framegen gepauzeerd in films
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Aan: framegeneratie pauzeert terwijl het spel een film afspeelt. In de wereld werkt het spel bij een film bijna elk frame, dus Aan kan ertoe leiden dat framegeneratie de hele tijd uit blijft.
Force 3x on RTX 40 (mod) ||| 3x forceren op RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: 3x DLSS-framegeneratie via MFG Unlocker (een mod). Geen flip-metering op RTX 40: de timing is minder gelijkmatig dan bij 2x. Als de kaart er minder geeft, blijft 2x. Wordt toegepast bij de volgende start.
Light estimate ||| Lichtschatting
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Licht voor plekken die het spel met zijn ray tracing verlicht, gemaakt zonder die. Hoger is helderder in de schaduw. Uit: geen, dus kamers en schaduwen zijn donkerder.
Gray shadow lift ||| Grijze schaduwverheldering
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Verheldert donkere pixels van de scène vóór de interface. 0% is uit, 100% is de maximale grijze verheldering. Wordt direct toegepast en opgeslagen zonder opnieuw te starten.
Neutral probe light ||| Neutraal sondelicht
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Aan: effen grijs licht waar de lichtschatting geen licht heeft, in plaats van een gekleurde zweem. Geen effect met ray tracing aan of lichtschatting uit.
Reflection estimate ||| Reflectieschatting
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Aan: reflecties krijgen een vervanging voor wat ze zouden tonen, in plaats van de lucht. Het kan vreemde kleuren geven: uit als de reflecties er verkeerd uitzien.
Fog cap ||| Mistlimiet
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Het meeste licht dat mist en nevel mogen hebben. Lager voorkomt dat mist te fel gloeit. Geen: zoals het spel die maakt.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| De ray tracing van het spel: licht, schaduwen, reflecties. Ziet er het best uit, maar is trager en heeft meer geheugen van de kaart nodig. Uit: lichtschatting neemt de plaats in.
Water light ||| Waterlicht
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Aan: het water krijgt het licht van zijn eigen diepte. Uit: het water is donkerder en blauwer, iets sneller.
Face relocation and heat haze ||| Gezichtsverplaatsing en hitte-vervorming
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Weglaten: twee stappen van het spel worden overgeslagen, de gezichtsverplaatsing en de hitte-vervorming. Sneller, en ze braken het beeld op sommige kaarten. Uitvoeren: het spel doet beide.
Repainted textures ||| Opnieuw geschilderde texturen
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Texturen die het spel stilzwijgend opnieuw schildert, worden zo vaak gecontroleerd. Vaker tonen toont wijzigingen eerder, maar kost tijd. Uit: de gebruikelijke controles.
Early depth test ||| Vroege dieptetest
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Aan: pixels die achter andere verborgen zijn, worden weggelaten voordat ze gekleurd worden, zoals op de console. Sneller. Uit is voor tests.
Skip big copy-backs ||| Grote terugkopieën overslaan
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Aan: wat shaders naar grote buffers schrijven, blijft op de kaart en wordt niet elk frame naar de pc teruggekopieerd. Sneller. Uit alleen om een ontbrekend deel van het beeld te testen.
Soft views (no cut freezes) ||| Zachte weergaven (geen vastlopers bij knippen)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Aan: geheugen dat het spel dubbel in kaart brengt, wordt als kopieën bewaard, niet als Windows-weergaven, die het spel bij knippen lieten vastlopen.
Texture no wait ||| Texturen niet laten wachten
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Aan: een textuur die nog laadt, wordt getoond met wat er al is, en er wordt niet op gewacht. Minder hapering, een korte tijd een wazige textuur.
Relay (speed, triangles) ||| Doorgeven (snelheid, driehoeken)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Stuurt het tekenwerk van het spel naar de kaart vanuit een van onze threads. Hogere niveaus zijn sneller en kunnen op sommige pc's kapotte driehoeken tonen: verlaag het als dat gebeurt.
Card steps ||| Kaartstappen
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Stappen die op de CPU op de kaart wachtten, worden in volgorde op de kaart uitgevoerd. Hogere niveaus zijn sneller: verlaag het als het beeld breekt.
Constants after placed copies ||| Constanten na geplaatste kopieën
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Aan: een vulling die leest wat een kopie net heeft geschreven, haalt dat van de kaart, niet na een wachttijd. Sneller op sommige pc's.
Narrow GPU barriers ||| Smalle GPU-barrières
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Aan: de wachttijden tussen GPU-werk gelden alleen voor wat wordt gebruikt, niet voor alles. Kan sneller zijn. Een test: uit als het beeld breekt.
Indirect batch ||| Indirecte batch
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Tekenopdrachten die het spel de kaart laat uitrekenen, worden in batches verstuurd. Hogere niveaus maken meer batches: sneller. Verlaag het als delen van het beeld ontbreken.
Card compares from (KB) ||| Kaart vergelijkt vanaf (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| De kleinste spelbuffer die op de kaart in plaats van de CPU op wijzigingen wordt gecontroleerd. 64 controleert er meer: minder CPU-tijd, meer geheugen op de kaart.
Constants heap in place ||| Constantenheap op zijn plek
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Aan: de kleine grafische heap van het spel staat op zijn plek in het geheugen van de kaart, niet als kopieën. Een test: uit als het beeld breekt.
Thin lists ||| Dunne lijsten
Video memory limit ||| Limiet videogeheugen
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Begrenst het videogeheugen dat het spel gebruikt, zodat er ruimte blijft voor andere programma's. Een getal in MB, minstens 2048. Leeg: het budget van Windows.
Clear shader cache ||| Shadercache wissen
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Aan: verwijdert bij het starten de vertaalde shaders, zodat ze opnieuw worden gebouwd. Gebruik dit na een update die het beeld breekt.
Preload shaders ||| Shaders vooraf laden
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Aan: bouwt alle shaders voordat het spel start. Later minder haperingen, maar een lange eerste wachttijd.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Aan: de tekenopdrachten van het spel worden op onze threads opgenomen. Meestal sneller. Framegeneratie heeft dat nodig, of async submit.
Join parts ||| Onderdelen samenvoegen
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Hoeveel onderdelen van het spelwerk als één naar de kaart worden gestuurd. 8 stuurt minder, grotere stukken: minder CPU-tijd.
Async submit (frame gen without thin) ||| Async submit (framegen zonder dunne lijsten)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Aan: werk voor de kaart wordt in volgorde vanuit een van onze threads verstuurd. Hiermee kan framegeneratie draaien met dunne lijsten uit.
Controls and display ||| Besturing en weergave
Frame generation ||| FRAME GENERATION
Performance (advanced) ||| Prestaties (geavanceerd)
Picture ||| Beeld
Hardware ray tracing ||| Hardware-ray tracing
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| De stralen van het spel op de ray tracing-cores van de kaart. Een proef: in plaats van Ray tracing hierboven, niet ermee. De ray tracing-shaders worden opnieuw vertaald.
More options ||| Meer opties
Delete darner.exe in folder ||| darner.exe in map verwijderen
Deletes the darner.exe in the folder you chose. ||| Verwijdert de darner.exe in de map die je hebt gekozen.
Stop the game before deleting darner.exe. ||| Stop het spel voordat je darner.exe verwijdert.
There is no darner.exe to delete yet. Install the runner first. ||| Er is nog geen darner.exe om te verwijderen. Installeer eerst de runner.
Could not delete darner.exe: {0} ||| Kon darner.exe niet verwijderen: {0}
1. Custom Runner 1 ||| 1. Aangepaste runner 1
2. Custom Runner 2 ||| 2. Aangepaste runner 2
3. Custom Runner 3 ||| 3. Aangepaste runner 3
1. Get FoxHound ||| 1. FoxHound ophalen
1080p to 1440p ||| 1080p naar 1440p
1113x626 (Balanced) ||| 1113x626 (Gebalanceerd)
1280x720 (Quality) ||| 1280x720 (Kwaliteit)
2. Game Settings ||| 2. Spelinstellingen
3. Settings ||| 3. Instellingen
30 (the game) ||| 30 (het spel)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra Performance, snelst)
6x (most) ||| 6x (meest)
960x540 (Performance) ||| 960x540 (Prestaties)
Auto ||| Automatisch
Auto (by mode) ||| Automatisch (per modus)
Balanced ||| Gebalanceerd
DARK AREAS (number, e.g. 0.8) ||| DONKERE GEBIEDEN (getal, bijv. 0.8)
DISPLAY ||| WEERGAVE
DLAA (native) ||| DLAA (native)
Default ||| Standaard
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Downloadt foxhound-windows-x64.zip van de nieuwste release en pakt die uit.
FRAME RATE ||| FRAMESNELHEID
FSR 3 (older cards) ||| FSR 3 (oudere kaarten)
Full (default) ||| Volledig (standaard)
GAME EXE (game_scarlett_master.exe) ||| SPEL-EXE (game_scarlett_master.exe)
Half ||| Half
High ||| Hoog
Install ||| Installeren
LOG (e.g. warn) ||| LOG (bijv. warn)
Launch Game ||| Spel starten
Low ||| Laag
Medium ||| Gemiddeld
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Vereist een herstart. Laadschermen en menu-afbeeldingen blijven bij elke instelling op volledige resolutie.
None ||| Geen
Off ||| Uit
Open FoxHound ||| FoxHound openen
PROCESS PRIORITY ||| PROCESPRIORITEIT
PROFILE ||| PROFIEL
Quality ||| Kwaliteit
RESOLUTION ||| RESOLUTIE
Releases page ||| Releasepagina
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Draait zelfstandig. Installeren downloadt de FoxHound-zip en pakt die uit; Spel starten start Foxhound.exe, dat een eigen instellingenvenster heeft (druk in het spel op F1 voor de instellingen).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE-MAP (voor DLSS; bin\x64 van de Streamline SDK van NVIDIA)
Series S (faster) ||| Series S (sneller)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Start Foxhound.exe. De instellingen (resolutie, DLSS, mappen ...) staan in het eigen venster.
TEXTURE LOADING ||| TEXTUURLADEN
TEXTURE QUALITY (lower uses less video memory) ||| TEXTUURKWALITEIT (lager gebruikt minder videogeheugen)
Ultra Performance ||| Ultra Performance
VRAM LIMIT (GB, or auto) ||| VRAM-LIMIET (GB, of auto)
WATER (value from launcher.ini) ||| WATER (waarde uit launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Wordt letterlijk overgenomen. Gebruik de waarde die je launcher.ini al heeft.
Americas Launcher crashed ||| Americas Launcher is gecrasht
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Zet "Muis en toetsenbord" aan en sla op. Druk in het spel op F1 > Key bindings (muis en toetsenbord) om de toetsen te wijzigen.
Could not save: ||| Kon niet opslaan:
Downloading FoxHound... ||| FoxHound downloaden...
Game exe (game_scarlett_master.exe) ||| SPEL-EXE (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Voer eerst Foxhound.exe één keer uit: dan wordt het instellingenbestand aangemaakt.
Saved. FoxHound uses them the next time it starts. ||| Opgeslagen. FoxHound gebruikt ze de volgende keer dat het start.
Streamline folder (bin\x64) ||| Streamline-map (bin\x64)
Unpacking... ||| Uitpakken...
The mods folder could not be created: ||| De modsmap kon niet worden aangemaakt:
Could not check: ||| Kon niet controleren:
Custom Runner ||| Aangepaste runner
Auto Update failed: ||| Automatisch bijwerken mislukt:
Could not check for updates: ||| Kon niet controleren op updates:
Failed to load: ||| Laden mislukt:
Install failed:  ||| Installeren mislukt: 
Loaded from ||| Geladen van
Update failed: ||| Update mislukt:
Custom Runner 1 ||| Aangepaste runner 1
Custom Runner 2 ||| Aangepaste runner 2
Custom Runner 3 ||| Aangepaste runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Vooraf gebouwd: Nieuwste installeren of Oudere installeren downloadt leila.exe. Er wordt niets gebouwd.
Could not load the FoxHound releases: {0} ||| Kon de FoxHound-releases niet laden: {0}
(experimental) ||| (experimenteel)
(installed) ||| (geïnstalleerd)
No releases with a foxhound zip were found. ||| Er zijn geen releases met een foxhound-zip gevonden.
Choose a FoxHound release to download: ||| Kies een FoxHound-release om te downloaden:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| Nieuwste installeren downloadt de nieuwste stabiele FoxHound. Oudere installeren laat je elke release kiezen, ook experimentele.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Downloadt de nieuwste stabiele foxhound-windows-x64.zip. Experimentele releases worden niet gebruikt.
Pick any FoxHound release, including experimental ones. ||| Kies een FoxHound-release, ook experimentele.
Darner Save ||| Darner-opslag
VIctory Based Runners Save ||| VIctory-gebaseerde runners-opslag
Darner Mods ||| Darner-mods
VIctory Based Runners Mods ||| VIctory-gebaseerde runners-mods
Works with the Victory based runners. ||| Werkt met de op Victory gebaseerde runners.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nog geen opslagmap. Start één keer een op Victory gebaseerde runner; de map wordt automatisch aangemaakt.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. De titel-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. De launcher maakt hem aan als hij ontbreekt. De map kan hier niet worden gewijzigd.
Recommended Runners for now ||| Aanbevolen runners voor nu
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Mod-installatie
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Controleren op updates
Delete ||| Verwijderen
Clear all mods ||| Alle mods wissen
Darner Mods Folder ||| Darner-modsmap
VIctory Based Runners Mods Folder ||| VIctory-gebaseerde runners-modsmap
Not installed for any runner. ||| Niet geïnstalleerd voor een runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Let op: de hier vermelde mods vallen onder de verantwoordelijkheid van hun auteurs. Controleer zelf de GitHub-pagina en zorg dat je een mod vertrouwt voordat je hem installeert of bijwerkt. Deze launcher controleert ze niet op veiligheid.
Working... ||| Bezig...
Check manually added exe ||| Handmatig toegevoegde exe controleren
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Kies een darner.exe die je zelf hebt neergezet. Die telt als gedownload; de versie wordt als onbekend getoond.
Delete everything about darner ||| Alles over darner verwijderen
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Verwijdert darner.exe en de darner-map in %LOCALAPPDATA% (instellingen, cache, NVIDIA-bestanden, opslag).
Stop the game before deleting darner. ||| Stop het spel voordat je darner verwijdert.
There is nothing to delete yet. Install the runner first. ||| Er is nog niets om te verwijderen. Installeer eerst de runner.
Wait until darner has finished. ||| Wacht tot darner klaar is.
Choose the darner.exe you added yourself ||| Kies de darner.exe die je zelf hebt toegevoegd
The file must be darner.exe. ||| Het bestand moet darner.exe zijn.
Checking darner.exe against all releases... ||| darner.exe controleren tegen alle releases...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe is ingesteld. Let op: game_scarlett_master.exe is in die map niet gevonden; darner moet in de spelmap staan.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Aan
On + Boost ||| Aan + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| SERIES X INPUT (stelt de DLSS-modus in)
SERIES S INPUT (sets the DLSS mode) ||| SERIES S INPUT (stelt de DLSS-modus in)
SERIES X OUTPUT ||| SERIES X OUTPUT
SERIES S OUTPUT ||| SERIES S OUTPUT
Off (no DLSS) ||| Uit (geen DLSS)
Off (no DLSS): 1280x720 ||| Uit (geen DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (niet ondersteund op Series S)
Quality: 1280x720 ||| Kwaliteit: 1280x720
Balanced: 1113x626 ||| Gebalanceerd: 1113x626
Performance: 960x540 ||| Prestaties: 960x540
Ultra Performance: 640x360 ||| Ultra Performance: 640x360
1920x1080 (the game's) ||| 1920x1080 (die van het spel)
2560x1440 (experimental) ||| 2560x1440 (experimenteel)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimenteel, kaarten met 8 GB kunnen tekortkomen aan geheugen)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Vereist DLSS aan, of FSR 4 als framegeneratietype.
Get NVIDIA DLSS files ||| NVIDIA DLSS-bestanden ophalen
Get AMD FSR files ||| AMD FSR-bestanden ophalen
Open darner-settings.txt ||| darner-settings.txt openen
Preloads the shaders once, for this start only, then launches the game. ||| Laadt de shaders één keer, alleen voor deze start, en start daarna het spel.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Downloads: elke knop opent een venster dat het Darner-commando uitvoert (darner get-dlss of darner get-fsr) en open blijft tot je het sluit.
Pipeline / shared cache for Darner ||| Pipeline- / gedeelde cache voor Darner
Storage & Cache ||| Opslag & cache
Auto Save ||| Automatisch opslaan
Re-Save ||| Opnieuw opslaan
Darner Save folder ||| Darner-opslagmap
VIctory Based Runners Save folder ||| VIctory-gebaseerde runners-opslagmap
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Opslagbestanden uit de saves-map van de GitHub-repository. Installeren zet de gekozen opslag in Darner, de op Victory gebaseerde runners, of beide.
Controls and display ||| Besturing en weergave
Performance (advanced) ||| Prestaties (geavanceerd)
FPS and stats position ||| Positie van FPS en statistieken
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| In welke hoek de framesnelheidsregel en het statistiekenpaneel staan. Kies er een waar ze de eigen weergave van het spel niet bedekken, zoals gezondheid (linksboven) of geld en munitie (rechtsboven).
Top left ||| Linksboven
Top right ||| Rechtsboven
Bottom left ||| Linksonder
Bottom right ||| Rechtsonder
Stats panel transparency ||| Transparantie statistiekenpaneel
How see-through the stats panel is. ||| Hoe doorzichtig het statistiekenpaneel is.
HDR (turn on Windows HDR first) ||| HDR (zet eerst HDR in Windows aan)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Aan: het spel rendert HDR voor de helderheid van je scherm. Uit: SDR, zoals voorheen.
Map key speed ||| Snelheid kaartbewegingen
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Hoe ver de toetsen de stick in de kaart en menu's laten bewegen, zodat WASD de selectie langzamer verplaatst. 1 is volle snelheid, zoals het spel die heeft. Toetsen te voet worden niet gewijzigd.
0.5 (default) ||| 0.5 (standaard)
1 (full) ||| 1 (volledig)
Skip intro videos ||| Introvideo's overslaan
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Aan: slaat de logo's en introvideo's aan het begin over. Video's tijdens het spelen worden nog steeds afgespeeld.
Sharpen amount ||| Scherpte-instelling
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Verscherpt het beeld dat DLSS maakt, voordat de interface wordt getekend. Hoger is scherper. Alleen met DLSS aan.
Sharpener ||| Verscherper
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS volgt randen. CAS verscherpt ook fijne textuur. CAS werkt alleen op een beeld met 8-bits kleur; anders NIS.
Texture LOD bias ||| Textuur-LOD-bias
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Een textuur-detailniveau-bias die wordt toegevoegd aan de samplers die het spel maakt. UIT is die van het spel zelf.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SOFT
Card reads game memory ||| Kaart leest spelgeheugen
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Aan: de kaart leest delen van het spelgeheugen waar ze staan, niet een kopie. Minder pc-geheugen. Kan langzamer zijn of niet werken met elke kaart. Uit: kopieën, zoals voorheen.
Off (copies) ||| Uit (kopieën)
Part ||| Deel
Part and buffers ||| Deel en buffers
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| worldsmith.dll installeren in:
Choose at least one runner. ||| Kies minstens één runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| WAARSCHUWING: Deze waarschuwing geldt voor ALLE mods in deze lijst. De mods vallen onder de verantwoordelijkheid van hun auteurs. Controleer de GitHub-pagina van elke mod zelf en zorg dat je hem vertrouwt voordat je hem installeert.
1. Get ReVIctory ||| 1. ReVIctory ophalen
Launch ReVIctory ||| ReVIctory starten
Running... ||| Bezig...
Choose a ReVIctory release to download: ||| Kies een ReVIctory-release om te downloaden:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Installeren downloadt victory.exe naar je spelmap (ingesteld bij Instellingen). Spel starten start hem; Spel stoppen beëindigt hem.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Stel eerst de spelmap in bij Instellingen. victory.exe wordt daarin gedownload.
Delete victory.exe in folder ||| victory.exe in map verwijderen
Delete everything about ReVIctory ||| Alles over ReVIctory verwijderen
ASPECT RATIO (Series X 1440p picture) ||| ASPECTVERHOUDING (Series X 1440p-beeld)
1.5. Get Community Fix ||| 1.5. Community-fix ophalen
3. Game settings ||| 3. Spelinstellingen
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Een community-patch/fix voor larp.exe, maar die is niet verplicht. Wanneer je de runner normaal bijwerkt, moet je deze patch opnieuw toepassen.
(Patch applied) ||| (Patch toegepast)
(Not applied, but not required) ||| (Niet toegepast, maar niet verplicht)
Install V ||| V installeren
Delete Community fix ||| Community-fix verwijderen
Change game folder ||| Spelmap wijzigen
Change folder ||| Map wijzigen
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Kies de spelmap. Die is ook de Spelmap in Instellingen, en game-dir.txt wordt daarmee herschreven.
Choose the game folder ||| Kies de spelmap
Choose a fix release (newest first): ||| Kies een fix-release (nieuwste eerst):
Choose a CNF release to download: ||| Kies een CNF-release om te downloaden:
Download the normal runner first: 1. Get the runner. ||| Download eerst de normale runner: 1. Runner ophalen.
Not applied yet. Click Install V. ||| Nog niet toegepast. Klik op V installeren.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Zet de normale larp.exe terug (larp-original.exe). Werkt alleen zolang de fix is toegepast.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Startopties konden niet worden geopend ({0}). Wijzigingen worden niet opgeslagen tot de launcher opnieuw is gestart.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Startopties konden niet worden gelezen ({0}). Wijzigingen worden niet opgeslagen tot de launcher opnieuw is gestart.
Launch options could not be read ({0}). The file was kept as {1}. ||| Startopties konden niet worden gelezen ({0}). Het bestand is bewaard als {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Het bestand met startopties was beschadigd; het is bewaard als {0} en opnieuw geschreven.
Unknown error ||| Onbekende fout
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Geheugen
Tools ||| Hulpmiddelen
Keyboard ||| Toetsenbord
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (native)
Left out ||| Weggelaten
Run (slower, smears) ||| Uitvoeren (trager, uitgesmeerd)
Every frame ||| Elk frame
Every 4 frames ||| Elke 4 frames
0% (off) ||| 0% (uit)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (max)
1 (off) ||| 1 (uit)
0 (off) ||| 0 (uit)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Opgeslagen in {0}. FoxHound leest ze bij het starten. Toetsen die deze pagina niet toont, blijven zoals ze zijn.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Nog geen FoxHound-instellingen. Voer Foxhound.exe één keer uit en kies de spelmap; daarna verschijnen deze instellingen hier.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Je huidige opslag is bewaard in een back-upmap genaamd saves.old, naast de opslagmap, voor: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Deze back-up blijft vanaf nu hetzelfde, hoe vaak je ook installeert. Om je huidige opslag terug te zetten, druk op Opnieuw opslaan.
VIctory Based Runners ||| VIctory-gebaseerde runners
There is no victory.exe to delete yet. Install the runner first. ||| Er is nog geen victory.exe om te verwijderen. Installeer eerst de runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} staat niet in de CNF-map. Installeer CNF opnieuw.
Delete everything in the mods folder of {0}? ||| Alles in de modsmap van {0} verwijderen?
Some files could not be deleted: ||| Sommige bestanden konden niet worden verwijderd:
Frame-rate cap ||| Framerate-limiet
Upscaler ||| Upscaler
Upscaler mode ||| Upscaler-modus
Upscaler sharpening ||| Upscaler-scherpte
Frame generator ||| Framegenerator
Texture detail ||| Textuurdetail
Render scale (title's) ||| Renderschaal (van de titel)
Temporal anti-aliasing ||| Temporele anti-aliasing
Motion blur ||| Bewegingsvervaging
Motion blur limit ||| Limiet bewegingsvervaging
Motion blur scale ||| Schaal bewegingsvervaging
Gamma ||| Gamma
Sync interval ||| Sync-interval
Desired frame rate ||| Gewenste framerate
Sun shadow quality ||| Kwaliteit zonneschaduwen
Global illumination quality ||| Kwaliteit globale verlichting
Graphics quality preset ||| Grafische kwaliteitspreset
Lighting quality ||| Kwaliteit van verlichting
Local shadow quality ||| Kwaliteit lokale schaduwen
Mirror quality ||| Kwaliteit spiegels
Particle quality ||| Kwaliteit deeltjes
Reflection quality ||| Kwaliteit reflecties
Subsurface scattering ||| Subsurface scattering
Tessellation ||| Tessellatie
Texture quality ||| Texturekwaliteit
Volumetrics quality ||| Kwaliteit volumetrie
Water quality ||| Waterkwaliteit
Asynchronous compute ||| Asynchrone berekening
Light through thin surfaces ||| Licht door dunne oppervlakken
Ray-tracing structure quality ||| Kwaliteit ray-tracingstructuren
Damage models ||| Schademodellen
Decal quality ||| Kwaliteit decals
Decoration texture shift ||| Verschuiving decoratietextuur
Deep surface quality ||| Kwaliteit diepe oppervlakken
Sun screen-space shadows ||| Schermruimte-zonneschaduwen
Fur display quality ||| Kwaliteit vachtweergave
Grass detail distance ||| Afstand graslaag-detail
Hair memory budget ||| Haargeheugenbudget
Hair simulation quality ||| Kwaliteit haarsimulatie
Object detail distance ||| Afstand objectdetail
Texture distance, all ||| Texturafstand, alle
Texture distance, high mat ||| Texturafstand, hoge mat
Texture distance, medium mat ||| Texturafstand, middelmatige mat
Texture distance, low mat ||| Texturafstand, lage mat
Texture distance, buildings ||| Texturafstand, gebouwen
Texture distance, objects ||| Texturafstand, objecten
Texture distance, HD models ||| Texturafstand, HD-modellen
Texture distance, lone HD ||| Texturafstand, losse HD
Texture distance, distant ||| Texturafstand, verre
Texture distance, far 1 ||| Texturafstand, ver 1
Texture distance, far 2 ||| Texturafstand, ver 2
Texture distance, far 3 ||| Texturafstand, ver 3
Texture distance, far 4 ||| Texturafstand, ver 4
Small object cull size ||| Minimale grootte objectuitsluiting
Texture upgrades a frame ||| Texturupgrades per frame
Texture streaming quality ||| Kwaliteit textuurstreaming
Lens flare resolution shift ||| Verschuiving lensflare-resolutie
People texture limit ||| Limiet texturen personen
People props texture limit ||| Limiet texturen personen en rekwisieten
Parallax occlusion quality ||| Kwaliteit parallax occlusion
Ray-traced sun shadows ||| Ray-traced zonneschaduwen
Ray-traced local shadows ||| Ray-traced lokale schaduwen
Ray-traced distant lights ||| Ray-traced verre lichten
Ray-traced moving shadows ||| Ray-traced bewegende schaduwen
See-through shadow quality ||| Kwaliteit doorzichtige schaduwen
Tinted see-through shadows ||| Gekleurde doorzichtige schaduwen
Grass shadows ||| Grasschaduwen
Long shadows ||| Lange schaduwen
Particle shadows ||| Deeltjesschaduwen
Soft shadows ||| Zachte schaduwen
Sharpening strength (adv.) ||| Scherptesterkte (geavanceerd)
Screen-space samples ||| Samples in schermruimte
Transfer queues ||| Overdrachtswachtrijen
Tree quality ||| Kwaliteit bomen
Tree tessellation ||| Tessellatie van bomen
Imposter quality ||| Kwaliteit imposters
Vehicle detail bias ||| Detailbias voertuigen
Vehicle texture limit ||| Limiet texturen voertuigen
High-detail vehicles ||| Voertuigen met hoog detail
Volumetric lighting quality ||| Kwaliteit volumetrische verlichting
Volumetric full resolution ||| Volumetrie op volledige resolutie
Water lighting quality ||| Kwaliteit waterverlichting
Water reflection width ||| Breedte waterreflectie
Water reflection height ||| Hoogte waterreflectie
Water screen-space reflection ||| Schermruimte-reflectie op water
Water simulation quality ||| Kwaliteit watersimulatie
Water wave simulation ||| Golfsimulatie water
Water tessellation ||| Tessellatie water
Weapon texture limit ||| Limiet texturen wapens
Height-map shadow quality ||| Kwaliteit hoogtemap-schaduwen
Map multisampling ||| Multisampling kaart
Variable-rate shading ||| Variable-rate shading
Time-of-day quality ||| Kwaliteit dag-/nachtcyclus
Texture level bias ||| Textuur-niveaubias
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Uitvoergrootte waarmee de titel rendert: het venster, de back buffers en de doelen op basis van de uitvoer (de rendergrootte is er een deel van). Wordt bij de volgende start toegepast (de titel maakt zijn venster en back buffers eenmalig op deze grootte, bij het starten).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Frames per seconde waarop de titel mikt: het frame-interval dat hij vraagt en de kleinste stap van zijn spelklok. Wordt direct toegepast.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Wat het beeld opschaalt: NVIDIA DLSS, of AMD FSR (FSR 4 op AMD-kaarten die dat hebben, anders FSR 3.1), in plaats van de eigen opschaling van de titel, die op twee derde van de uitvoergrootte rendert (uit). Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Rendergrootte terwijl DLSS of FSR opschaalt, elke zijde als deel van die van de uitvoer: kwaliteit 0.667, gebalanceerd 0.58, prestaties 0.5, ultra performance 0.333, naar het dichtstbijzijnde veelvoud van 16 pixels. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Verscherping van het opgeschaalde beeld: die van FSR onder FSR, die van NVIDIA Image Scaling onder DLSS, geen bij de eigen opschaler van de titel. De eigen verscherping van de titel draait nooit met een opschaler. Wordt direct toegepast.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Beelden die worden gegenereerd tussen de frames van de titel: één, twee of drie per frame (2x tot 4x; FSR maakt er één). Vereist DLSS- of FSR-opschaling. Wordt direct toegepast.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Wat de beelden tussen de frames van de titel genereert: NVIDIA DLSS-framegeneratie, of die van AMD FSR. Beide werken met beide opschalers. Wordt direct toegepast.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Het stuurprogramma start de spelticks van elk frame zo laat als de kaart het frame aankan, zodat wat het pad doet sneller zichtbaar wordt. Boost houdt de kaart ook op zijn hoogste kloksnelheid. NVIDIA-kaarten. Wordt direct toegepast.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Gestreamde texturen één of twee niveaus grover dan de titel vraagt, op elke afstand: elk niveau lager haalt ongeveer driekwart van het geheugen van de dichtstbijzijnde texturen op de kaart af. Voor een kaart waarvan het geheugen vol raakt (de VRAM-regel van het paneel, F9). Wordt direct toegepast.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| De temporele anti-aliasing van de titel: 0 zet hem uit, boven 0 aan (1 is de standaard van de titel). Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Langste vervaging, de limiet van de lengte van de bewegingsvervaging (de standaard van de titel is 16). Wordt direct toegepast.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Sterkte van de bewegingsvervaging, een factor op de lengte (de standaard van de titel is 1). Wordt direct toegepast.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Het beeldscherm ververst een frame; het stelt de framerate alleen in zolang de framerate-limiet 0 is. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van de zonneschaduwen. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van de globale verlichting. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Het grafische presetnummer van de titel; er is geen lezer ervan gevonden. Wordt direct toegepast.
Quality of the lighting. Takes effect at once. ||| Kwaliteit van de verlichting. Wordt direct toegepast.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van spiegelreflecties. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of particles. Takes effect at once. ||| Kwaliteit van deeltjes. Wordt direct toegepast.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van reflecties. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van subsurface scattering (huid en dergelijke). Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Tessellation level. Takes effect at once. ||| Tessellatieniveau. Wordt direct toegepast.
Texture quality; no reader of it was found. Takes effect at once. ||| Texturekwaliteit; er is geen lezer ervan gevonden. Wordt direct toegepast.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Kwaliteit van volumetrische effecten (mist, lichtstralen). Wordt direct toegepast.
Quality of water. Takes effect at once. ||| Waterkwaliteit. Wordt direct toegepast.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Kwaliteit van licht door dunne oppervlakken (bladeren, stof). Wordt direct toegepast.
Quality of the ray-tracing structures. Takes effect at once. ||| Kwaliteit van de ray-tracingstructuren. Wordt direct toegepast.
Damage models of vehicles and objects. Takes effect at once. ||| Schademodellen van voertuigen en objecten. Wordt direct toegepast.
Quality of decals. Takes effect at once. ||| Kwaliteit van decals. Wordt direct toegepast.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van diepe oppervlakken (sneeuw, modder, zand dat vervormt). Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Kwaliteit van de schermruimte-zonneschaduwen. Wordt direct toegepast.
Quality of fur. Takes effect at once. ||| Kwaliteit van vacht. Wordt direct toegepast.
Distance scale of grass detail. Takes effect at once. ||| Afstandsschaal van graslaag-detail. Wordt direct toegepast.
Memory budget of hair on the card. Takes effect at once. ||| Geheugenbudget voor haar op de kaart. Wordt direct toegepast.
Quality of the hair simulation. Takes effect at once. ||| Kwaliteit van de haarsimulatie. Wordt direct toegepast.
Distance scale of object detail. Takes effect at once. ||| Afstandsschaal van objectdetail. Wordt direct toegepast.
Size under which small objects are not drawn. Takes effect at once. ||| Grootte waaronder kleine objecten niet worden getekend. Wordt direct toegepast.
Quality of texture streaming. Takes effect at once. ||| Kwaliteit van textuurstreaming. Wordt direct toegepast.
Quality of parallax occlusion mapping. Takes effect at once. ||| Kwaliteit van parallax occlusion mapping. Wordt direct toegepast.
Ray-traced shadows of the sun. Takes effect at once. ||| Ray-traced schaduwen van de zon. Wordt direct toegepast.
Ray-traced shadows of local lights. Takes effect at once. ||| Ray-traced schaduwen van lokale lichten. Wordt direct toegepast.
Ray-traced shadows of distant lights. Takes effect at once. ||| Ray-traced schaduwen van verre lichten. Wordt direct toegepast.
Ray-traced shadows of moving objects. Takes effect at once. ||| Ray-traced schaduwen van bewegende objecten. Wordt direct toegepast.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Kwaliteit van schaduwen van doorzichtige oppervlakken. Wordt direct toegepast.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Gekleurde schaduwen van doorzichtige oppervlakken. Wordt direct toegepast.
Quality of grass shadows. Takes effect at once. ||| Kwaliteit van grasschaduwen. Wordt direct toegepast.
Long shadows. Takes effect at once. ||| Lange schaduwen. Wordt direct toegepast.
Shadows of particles. Takes effect at once. ||| Schaduwen van deeltjes. Wordt direct toegepast.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Zachte schaduwen. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Samples van de schermruimte-reflectie en -occlusie. Wordt direct toegepast.
Quality of trees. Takes effect at once. ||| Kwaliteit van bomen. Wordt direct toegepast.
Tessellation of trees. Takes effect at once. ||| Tessellatie van bomen. Wordt direct toegepast.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Kwaliteit van imposters (platte stand-ins voor verre objecten). Wordt direct toegepast.
Detail bias of vehicles. Takes effect at once. ||| Detailbias van voertuigen. Wordt direct toegepast.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van de verlichting van volumetrische effecten. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van de verlichting van water. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Width of the water reflection. Takes effect at once. ||| Breedte van de waterreflectie. Wordt direct toegepast.
Height of the water reflection. Takes effect at once. ||| Hoogte van de waterreflectie. Wordt direct toegepast.
Screen-space reflections on water. Takes effect at once. ||| Schermruimte-reflecties op water. Wordt direct toegepast.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van de watersimulatie. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of the water surface wave simulation. Takes effect at once. ||| Kwaliteit van de golfsimulatie van het wateroppervlak. Wordt direct toegepast.
Tessellation of water. Takes effect at once. ||| Tessellatie van water. Wordt direct toegepast.
Quality of the world height-map shadows. Takes effect at once. ||| Kwaliteit van de hoogtemap-schaduwen van de wereld. Wordt direct toegepast.
Multisampling of the map. Takes effect at once. ||| Multisampling van de kaart. Wordt direct toegepast.
Variable-rate shading. Takes effect at once. ||| Variable-rate shading. Wordt direct toegepast.
Quality of the time-of-day effects. Takes effect at once. ||| Kwaliteit van de dag-/nachteffecten. Wordt direct toegepast.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Met de hand toegevoegde textuur-niveaubias (onder 0 scherper, boven 0 wazer). Wordt direct toegepast.
Screen effects ||| Schermeffecten
Vignette ||| Vignet
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Het eigen vignet van het beeld. Uit verwijdert het. Aan is dat van het spel. Vereist een herstart.
Aim and speed vignette ||| Vignet bij richten en snelheid
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Het donkerdere vignet bij richten of snel bewegen. Uit verwijdert het; de belichtingsmeting blijft dan in die momenten zoals ze is. Aan is dat van het spel. Vereist een herstart.
Dark screen edges ||| Donkere schermranden
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| De verdonkering boven, onder en aan de zijkanten. Uit verwijdert die. Aan is die van het spel. Vereist een herstart.
Screen overlay ||| Schermoverlay
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| De textuur over het hele scherm boven het beeld. Uit verwijdert die. Aan is die van het spel. Vereist een herstart.
Lens flare ||| Lensflare
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Lensflare. Uit verwijdert hem. Past het 1.0.2.1-uitvoerbare bestand aan; een andere build blijft ongemoeid. Aan is die van het spel. Vereist een herstart.
Depth of field ||| Scherptediepte
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| De vervaging van wat dichterbij of verder weg ligt dan de focus. Uit verwijdert die. Aan is die van het spel. Vereist een herstart.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| De ray tracing van het spel: licht, schaduwen, reflecties. Uit: lichtschatting neemt de plaats in. Software: de eigen ray tracing van het spel, trager en heeft meer geheugen van de kaart nodig. Hardware: de stralen draaien op de ray tracing-cores van de kaart. Een proef.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| {0} wordt geïnstalleerd...
{0} = {1} written to settings.ini. ||| {0} = {1} geschreven naar settings.ini.
Installed for: {0} ||| Geïnstalleerd voor: {0}
Update available: {0} ||| Update beschikbaar: {0}
Latest version: {0} ||| Nieuwste versie: {0}
Up to date ({0}). ||| Up-to-date ({0}).
Installed: {0}. Update available: {1}. ||| Geïnstalleerd: {0}. Update beschikbaar: {1}.
Installed: {0} (up to date). ||| Geïnstalleerd: {0} (up-to-date).
Latest release: {0}. Click Install to download it. ||| Nieuwste release: {0}. Klik op Installeren om hem te downloaden.
Input: {0} ||| Invoer: {0}
Output: {0} ||| Uitvoer: {0}
■  Stop Game ||| ■  Spel stoppen
Updated ||| Bijgewerkt
Updated: {0} ||| Bijgewerkt: {0}
1 level down ||| 1 niveau lager
2 levels down ||| 2 niveaus lager
boost ||| boost
full ||| volledig
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimenteel)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Gewist. De knoppen van deze aangepaste runner zijn uitgeschakeld totdat een GitHub-URL is ingesteld.
Saved: {0} ||| Opgeslagen: {0}
This runner has no console selection. ||| Deze runner heeft geen consolekeuze.
the latest release has no darner.exe. ||| de nieuwste release heeft geen darner.exe.
the latest release has no {0}. ||| de nieuwste release heeft geen {0}.
the latest release has no {0}. Use the Releases page. ||| de nieuwste release heeft geen {0}. Gebruik de releasepagina.
Foxhound.exe was not found in the zip. ||| Foxhound.exe is niet gevonden in de zip.
Installed in {0} ||| Geïnstalleerd in {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| De geïnstalleerde versie is onbekend. Nieuwste release: {0}. Klik op Installeren om hem te krijgen.
Add variable ||| Variabele toevoegen
No GitHub URL set yet. Set it in Custom Runners above. ||| Nog geen GitHub-URL ingesteld. Stel die in bij Aangepaste runners hierboven.
Exe runs ||| Exe start
First frame ||| Eerste frame
Main menu ||| Hoofdmenu
In the world ||| In de wereld
Playable ||| Speelbaar
Complete ||| Voltooid
Groundwork ||| Voorbereiding
RT on ||| RT aan
RT off ||| RT uit
{n0} testers · {n1} with evidence ||| {n0} testers · {n1} met bewijs
All files ||| Alle bestanden
1080p class: Series S (lightest) ||| 1080p-klasse: Series S (lichtst)
1440p: Series X (tested) ||| 1440p: Series X (getest)
4K: Series X profile ||| 4K: Series X-profiel
Fullscreen (borderless) ||| Volledig scherm (zonder rand)
Borderless window ||| Venster zonder rand
Window with a title bar ||| Venster met titelbalk
30 fps (the title's own) ||| 30 fps (van de titel zelf)
60 fps (experimental) ||| 60 fps (experimenteel)
Detail on demand ||| Detail op aanvraag
All detail loaded ||| Alle detail geladen
Normal ||| Normaal
Above normal ||| Boven normaal
Profile 1 ||| Profiel 1
Profile 2 ||| Profiel 2
Profile 3 ||| Profiel 3
Profile 4 ||| Profiel 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| De eigen rendergrootte van de titel als deel van de uitvoergrootte; terwijl DLSS of FSR opschaalt, wordt in plaats daarvan diens grootte gebruikt. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Kwaliteit van de schaduwen van lokale lichten. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Laat de titel werk uitvoeren op zijn asynchrone rekenwachtrij. Wordt direct toegepast.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Resolutie van decoratietexturen, als een verschuiving naar beneden in machten van twee. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Texture detail distance scale, all textures. Takes effect at once. ||| Afstandsschaal van texturdetail, alle texturen. Wordt direct toegepast.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Afstandsschaal van texturdetail, materialen met hoog detail. Wordt direct toegepast.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Afstandsschaal van texturdetail, materialen met middelmatig detail. Wordt direct toegepast.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Afstandsschaal van texturdetail, materialen met laag detail. Wordt direct toegepast.
Texture detail distance scale, buildings. Takes effect at once. ||| Afstandsschaal van texturdetail, gebouwen. Wordt direct toegepast.
Texture detail distance scale, objects. Takes effect at once. ||| Afstandsschaal van texturdetail, objecten. Wordt direct toegepast.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Afstandsschaal van texturdetail, modellen met hoog detail. Wordt direct toegepast.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Afstandsschaal van texturdetail, modellen met hoog detail zonder ouder. Wordt direct toegepast.
Texture detail distance scale, distant models. Takes effect at once. ||| Afstandsschaal van texturdetail, verre modellen. Wordt direct toegepast.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Afstandsschaal van texturdetail, verre modellen, niveau 1. Wordt direct toegepast.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Afstandsschaal van texturdetail, verre modellen, niveau 2. Wordt direct toegepast.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Afstandsschaal van texturdetail, verre modellen, niveau 3. Wordt direct toegepast.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Afstandsschaal van texturdetail, verre modellen, niveau 4. Wordt direct toegepast.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Texturdetail-upgrades die de streamer per frame maximaal maakt. Wordt direct toegepast.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Resolutie van lensflares, als een deling van het scherm in machten van twee. Wordt direct toegepast.
Highest texture quality of people. Takes effect at once. ||| Hoogste texturkwaliteit van personen. Wordt direct toegepast.
Highest texture quality of people's props. Takes effect at once. ||| Hoogste texturkwaliteit van rekwisieten van personen. Wordt direct toegepast.
Lets the title use its transfer queues. Takes effect at once. ||| Laat de titel zijn overdrachtswachtrijen gebruiken. Wordt direct toegepast.
Highest texture quality of vehicles. Takes effect at once. ||| Hoogste texturkwaliteit van voertuigen. Wordt direct toegepast.
Vehicles in high detail at once. Takes effect at once. ||| Voertuigen in hoog detail tegelijk. Wordt direct toegepast.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching van volumetrische effecten op een niet-begrensde resolutie. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
Highest texture quality of weapons. Takes effect at once. ||| Hoogste texturkwaliteit van wapens. Wordt direct toegepast.
  by ReTerryDavis |||   door ReTerryDavis
  by readmet3xt-lab |||   door readmet3xt-lab
  by recklessfish |||   door recklessfish
Top 10 of The race, from  ||| Top 10 van The race, van 
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| De bewegingsvervaging van de titel. Wordt direct toegepast: de titel maakt zijn renderer-bronnen opnieuw aan.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| De gamma van het beeld, 2.4 bij de standaard van de titel van 15 (gamma x 0.0533 + 1.6). Wordt direct toegepast.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Een framerate die de titel naast de limiet houdt; er is geen lezer ervan gevonden. Wordt direct toegepast.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Een tweede verscherpingssterkte, van het geavanceerde deel; er is geen lezer ervan gevonden. Wordt direct toegepast.
Installed in {0} (release {1}) ||| Geïnstalleerd in {0} (release {1})
Only Install "Update" if you have a full build! ||| Installeer alleen "Bijwerken" als je een volledige build hebt!
Export/Import Save ||| Opslag exporteren/importeren
Export Save ||| Opslag exporteren
Import Save ||| Opslag importeren
Choose the runner whose save you want to export. ||| Kies de runner waarvan je de opslag wilt exporteren.
No installed runner has a saves folder yet. ||| Geen geïnstalleerde runner heeft nog een opslagmap.
Exported {0}. ||| {0} geëxporteerd.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Selecteer geen submap of bovenliggende map van de opslagmap. Je moet de opslagmap zelf selecteren.
Name this save ||| Geef deze opslag een naam
Give the save a name: ||| Geef de opslag een naam:
A save with this name already exists. ||| Er bestaat al een opslag met deze naam.
Imported {0}. ||| {0} geïmporteerd.
Export failed: {0} ||| Exporteren mislukt: {0}
Import failed: {0} ||| Importeren mislukt: {0}
The folder must be named "saves". Choose the saves folder itself. ||| De map moet "saves" heten. Kies de opslagmap zelf.
The name contains characters that are not allowed in a file name. ||| De naam bevat tekens die niet zijn toegestaan in een bestandsnaam.
Choose folder ||| Map kiezen
MFG Unlocker for Nvidia ||| MFG Unlocker voor Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Ontgrendelt Multi Frame Generation voor Nvidia-kaarten. Dit werkt NIET op AMD-kaarten!
Install MFG Unlocker into: ||| MFG Unlocker installeren in:
Could not read the MFG Unlocker release page: {0} ||| Kon de releasepagina van MFG Unlocker niet lezen: {0}
The newest release has no MFGUnlocker zip. ||| De nieuwste release heeft geen MFGUnlocker-zip.
Could not read the MFG Unlocker releases: {0} ||| Kon de releases van MFG Unlocker niet lezen: {0}
No MFG Unlocker release with a zip was found. ||| Geen MFG Unlocker-release met een zip gevonden.
Choose an MFG Unlocker version to download: ||| Kies een MFG Unlocker-versie om te downloaden:
Install an older MFG Unlocker ||| Een oudere MFG Unlocker installeren
Delete winmm.dll from: {0}? Other mods are not touched. ||| winmm.dll uit {0} verwijderen? Andere mods worden niet aangeraakt.
Could not install MFG Unlocker: {0} ||| MFG Unlocker installeren mislukt: {0}
The zip has no MFGUnlocker.dll. ||| De zip bevat geen MFGUnlocker.dll.
(newest) ||| (nieuwste)
Select Version (+ Pre-Release) ||| Build(All) selecteren
Stable Last ||| Stabiel, laatste
Controller Navigation: ON ||| Controllernavigatie: AAN
Controller Navigation: OFF ||| Controllernavigatie: UIT
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense (USB of Bluetooth). Navigeer met het D-pad of de linker stick, kies met A/×, ga terug met B/○, wissel van pagina met LB/RB of L1/R1 en start snel met Start/Options. Gepauzeerd tijdens het spelen.
Delete the selected local save. GitHub saves cannot be deleted. ||| Verwijder de geselecteerde lokale opslag. GitHub-opslag kan niet worden verwijderd.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Alleen lokale opslag kan worden verwijderd. Opslag van GitHub wordt niet beïnvloed.
Delete this local save? This cannot be undone. ||| Deze lokale opslag verwijderen? Dit kan niet ongedaan worden gemaakt.
Could not delete the save: {0} ||| Kon de opslag niet verwijderen: {0}
Deleted {0}. ||| {0} verwijderd.
Quit ||| Afsluiten
Quit Americas Launcher? ||| Americas Launcher afsluiten?
Game ||| Game
Runners & Storage ||| Runners & opslag
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Controleer folders.txt en voltooi eventuele openstaande mapverplaatsingen in Darner. Vernieuw daarna de pagina.
Check the Vodka data folder in Launch Options before managing saves. ||| Controleer de gegevensmap van Vodka in de startopties voordat je opgeslagen spellen beheert.
Limit startup update checks to once every 10 hours ||| Bij het starten hoogstens eens per 10 uur op updates controleren
Uninstall Darner… ||| Darner verwijderen…
Uninstall ReVIctory… ||| ReVIctory verwijderen…
Saves, data and mods are kept by default. ||| Opgeslagen spellen, gegevens en mods blijven standaard behouden.
Delete only {0}? Other files are kept. ||| Alleen {0} verwijderen? Andere bestanden blijven behouden.
Remove {0} and its local files? The game folder is kept. ||| {0} en de lokale bestanden verwijderen? De spelmap blijft behouden.
Clear this box to also delete saves, data and mods. ||| Vink dit vakje uit om ook opgeslagen spellen, gegevens en mods te verwijderen.
Keep saves, data and mods ||| Opgeslagen spellen, gegevens en mods behouden
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Alleen bin\larp.exe verwijderen? De overige bestanden in deze aangepaste map blijven behouden.
Launcher updates ||| Launcher-updates
Yes ||| Ja
No ||| Nee
Folders ||| Mappen
soon ||| binnenkort
Update Available ||| Update beschikbaar
Launcher Language ||| Launchertaal
Show Runners Name: ON ||| Runnernaam tonen: AAN
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Toon de naam van de runner op Discord terwijl een spel draait. Zet dit uit om alleen GTA VI te tonen.
Pipeline / shared cache for CNF ||| Pipeline- / gedeelde cache voor CNF
Pipeline / shared cache for Original CNF ||| Pipeline- / gedeelde cache voor Originele CNF
Pipeline / shared cache for Larpcity ||| Pipeline- / gedeelde cache voor Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline- / gedeelde cache voor Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Toon je Americas Launcher-status op Discord terwijl de launcher open is.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Toon de naam van de actieve build op Discord terwijl een spel draait. Zet dit uit om alleen GTA VI te tonen.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Als Windows-beveiliging een waarschuwing geeft voor Original CNF, laat het bestand dan geblokkeerd. Controleer de downloadbron en vraag de beheerders van de runner om de melding te beoordelen voordat je het uitvoert.
Mods for CNF may not work yet. This has not been tested. ||| Mods voor CNF werken misschien nog niet. Dit is niet getest.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. De launcher maakt hem aan als hij ontbreekt. De map kan hier niet worden gewijzigd.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. De titel-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Nog niet gevonden. Start CNF één keer zodat de map data\TITLE_ID\saves wordt aangemaakt, en druk daarna op Vernieuwen.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Nog niet gevonden. Start CNF één keer, zodat de map data\TITLE_ID wordt gemaakt, en open daarna deze pagina opnieuw.
Play Series S ||| Speel Series S
Play Series X ||| Speel Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| De GitHub-adressen van de runners staan hier. Klik op een runner om de pagina in je browser te openen.
Which runner's saves do you want to bring back? ||| Van welke runner wil je de opslag terugzetten?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Er is nog geen saves.old-back-up om terug te zetten. Een back-up wordt de eerste keer gemaakt als je op Installeren drukt.
Restore the original saves for {0}? ||| Oorspronkelijke opgeslagen spellen voor {0} herstellen?
The oldest backup is from {0}. ||| De oudste back-up is van {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Je huidige opgeslagen spellen worden verplaatst naar saves.replaced en vervangen daar een eventuele eerdere kopie.
Re-Saved: {0}. ||| Opnieuw opgeslagen: {0}.
Installed {0} into {1}. ||| {0} geïnstalleerd in {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Start {0} eerst één keer, zodat de opslagmap (data\<TITLE_ID>\saves) wordt aangemaakt. Er is hier niets geïnstalleerd.
Choose a save in the list first. ||| Kies eerst een opslag in de lijst.
Loading saves... ||| Opslagen laden...
No saves in the list yet. ||| Nog geen opslagen in de lijst.
Wait until CNF has finished. ||| Wacht tot CNF klaar is.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Stel eerst de spelmap in bij Instellingen. game-dir.txt wordt daarmee geschreven.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Installeren downloadt larp.zip, pakt die uit en schrijft game-dir.txt met je spelmap. Spelen start series-s.cmd of series-x.cmd.
Downloads the newest larp.zip. ||| Downloadt de nieuwste larp.zip.
Different build ||| Andere build
Installed build: {0}. Use Install to switch to {1}. ||| Geïnstalleerde build: {0}. Klik op Installeren om naar {1} te wisselen.
Install save ||| Opslag installeren
(applied) ||| (toegepast)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Dit verwijdert victory.exe en de hele map {0}, inclusief de instellingen, cache en opslag. Doorgaan?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Dit verwijdert darner.exe en de hele map {0}, inclusief de instellingen, cache, NVIDIA-bestanden en alle Darner-opslag. Doorgaan?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| ViceX-Darner (vicex.dll en de vicex-map) verwijderen uit: {0}? Andere mods worden niet aangeraakt.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| worldsmith.dll verwijderen uit: {0}? Andere mods worden niet aangeraakt.
Could not check for updates (offline?). ||| Kon niet controleren op updates (offline?).
Could not check the release page: {0} ||| Kon de releasepagina niet controleren: {0}
Could not delete everything about ReVIctory: {0} ||| Kon niet alles over ReVIctory verwijderen: {0}
Could not delete everything about darner: {0} ||| Kon niet alles over darner verwijderen: {0}
Could not delete everything: {0} ||| Kon niet alles verwijderen: {0}
Could not delete victory.exe: {0} ||| Kon victory.exe niet verwijderen: {0}
Could not install ViceX-Darner: {0} ||| ViceX-Darner installeren mislukt: {0}
Could not install World Smith Trainer VI: {0} ||| World Smith Trainer VI installeren mislukt: {0}
Could not load the CNF releases: {0} ||| Kon de CNF-releases niet laden: {0}
Could not load the ReVIctory releases: {0} ||| Kon de ReVIctory-releases niet laden: {0}
Could not load the fix releases: {0} ||| Kon de fix-releases niet laden: {0}
Could not load the other releases from the release page: {0} ||| Kon de andere releases niet laden van de releasepagina: {0}
Could not load the saves list: {0} ||| Kon de lijst met opslagen niet laden: {0}
Could not make the saves.old backup: {0} ||| Kon de saves.old-back-up niet maken: {0}
Could not open the file: {0} ||| Kon het bestand niet openen: {0}
Could not read the CNF release page: {0} ||| Kon de CNF-releasepagina niet lezen: {0}
Could not read the ViceX-Darner release page: {0} ||| Kon de ViceX-Darner-releasepagina niet lezen: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Kon de World Smith Trainer VI-releasepagina niet lezen: {0}
Could not read the fix releases: {0} ||| Kon de fix-releases niet lezen: {0}
Could not start Foxhound.exe: {0} ||| Kon Foxhound.exe niet starten: {0}
Could not start darner.exe: {0} ||| Kon darner.exe niet starten: {0}
Re-Save failed: {0} ||| Opnieuw opslaan mislukt: {0}
Failed to delete Darner cache: {0} ||| Darner-cache verwijderen mislukt: {0}
Failed to delete the CNF cache: {0} ||| CNF-cache verwijderen mislukt: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Wijzigingen worden direct naar {0} geschreven. Sommige worden pas bij de volgende start toegepast.
Not written: {0} ||| Niet geschreven: {0}
Install failed (is the game still running?): {0} ||| Installeren mislukt (draait het spel nog?): {0}
Delete failed (is the game still running?): {0} ||| Verwijderen mislukt (draait het spel nog?): {0}
Downloading larp.zip... ||| larp.zip downloaden...
Downloading victory.exe... ||| victory.exe downloaden...
Downloads the newest leila.exe into the folder you choose. ||| Downloadt de nieuwste leila.exe naar de map die je kiest.
Downloads the newest victory.exe. ||| Downloadt de nieuwste victory.exe.
Deletes the victory.exe in the game folder. ||| Verwijdert de victory.exe in de spelmap.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Verwijdert victory.exe en de revictory-map in %LOCALAPPDATA% (instellingen, cache, opslag).
Install darner.exe first (Install last or Install old). ||| Installeer eerst darner.exe (Nieuwste installeren of Oudere installeren).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Nieuwste installeren downloadt de nieuwste victory.exe. Oudere installeren laat je elke release kiezen.
No Windows fix was found in the releases. ||| Er is geen Windows-fix gevonden in de releases.
No darner.exe is in that folder yet. Click Install to download it there. ||| Er staat nog geen darner.exe in die map. Klik op Installeren om hem daar te downloaden.
No releases with a larp.zip were found. ||| Er zijn geen releases met een larp.zip gevonden.
No releases with a leila.exe were found. ||| Er zijn geen releases met een leila.exe gevonden.
No releases with a victory.exe were found. ||| Er zijn geen releases met een victory.exe gevonden.
Open Release ||| Release openen
Open this build's test report on portwatch-vi.xyz ||| Open het testrapport van deze build op portwatch-vi.xyz
Open this project's repository ||| Open de repository van dit project
Opens portwatch-vi.xyz in your browser to report a test. ||| Opent portwatch-vi.xyz in je browser om een test te melden.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Kies een victory.exe die je zelf hebt neergezet. Die telt als gedownload; de versie wordt als onbekend getoond als geen release overeenkomt.
Pick an earlier release of leila.exe. ||| Kies een eerdere release van leila.exe.
Pick any ReVIctory release. ||| Kies een willekeurige ReVIctory-release.
Pick any release. ||| Kies een willekeurige release.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Kies de map waar darner.exe staat (de map met de exe van het spel). Er wordt niets gedownload.
Stop the game before deleting ReVIctory. ||| Stop het spel voordat je ReVIctory verwijdert.
Stop the game before deleting victory.exe. ||| Stop het spel voordat je victory.exe verwijdert.
The file must be victory.exe. ||| Het bestand moet victory.exe zijn.
Wait until victory.exe has finished. ||| Wacht tot victory.exe klaar is.
Choose the victory.exe you added yourself ||| Kies de victory.exe die je zelf hebt toegevoegd
Checking victory.exe against all releases... ||| victory.exe controleren tegen alle releases...
Choose a release of leila.exe to download: ||| Kies een release van leila.exe om te downloaden:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Kies de map voor leila.exe (Leila zet zijn spelmap bij de eerste start klaar)
Closest effort to playable ||| Dichtst bij speelbaar
CNF Mods Folder ||| CNF-modsmap
CNF Save folder ||| CNF-opslagmap
Install "{0}" into: ||| "{0}" installeren in:
Top 10 of The race, from ||| Top 10 van The race, van
The options of the game's F10 menu. Each change is written to settings.ini. ||| De opties van het F10-menu van het spel. Elke wijziging wordt naar settings.ini geschreven.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 toont het prestatiepaneel (framerate en tijd, geheugen); F10 het instellingenmenu: de upscaler (DLSS of FSR) met zijn modus en verscherping, framegeneratie (via DLSS of FSR) en Reflex, bewaard voor de volgende start.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Alleen bij de eerste start: CNF compileert shaders — dit kan tientallen minuten duren (volgens meldingen ongeveer 30–40 min op een kaart van 16 GB); laden is traag, sluit het niet af. Blijft het scherm grijs/inactief na het compileren, druk dan één keer op Enter in het spelvenster.
FSR 4 (experimental) ||| FSR 4 (experimenteel)
Frame rate ||| FRAMESNELHEID
Graphical fidelity ||| Grafische getrouwheid
Memory use ||| Geheugengebruik
GPU: N/A ||| GPU: n.v.t.
Game executable (*.exe) ||| Spel-exe (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} tekent de invoergrootte en schaalt die op naar de uitvoer.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} tekent deze grootte en schaalt die op naar 1080p.
by {0} ||| door {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt bestaat nog niet. Start Darner één keer: het spel maakt het aan.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Kon geen verbinding maken met git.gtahub.st. De site kan op je netwerk geblokkeerd zijn of tijdelijk onbeschikbaar. Controleer je internetverbinding (of probeer een ander netwerk) en probeer het opnieuw.
Check manually added CNF ||| CNF handmatig toegevoegd controleren
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Kies een CNF-Larp-map die je zelf hebt neergezet. Updates, de gedeelde cache en de opslag gebruiken dan die map.
Move CNF folder ||| CNF-map verplaatsen
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Downloadt de nieuwste worldsmith.dll.
Original CNF Mods Folder ||| Originele CNF-modsmap
Mods for Original CNF do not work yet. This has not been tested. ||| Mods voor Originele CNF werken nog niet. Dit is niet getest.
Larpcity (Community) Mods Folder ||| Larpcity (Community)-modsmap
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| De modsmap binnen de Community CNF-Larp-map. De launcher maakt hem aan als hij ontbreekt. De map kan hier niet worden gewijzigd.
Larp-AMD Mods Folder ||| Larp-AMD-modsmap
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| De modsmap binnen de Larp-AMD-map. De launcher maakt hem aan als hij ontbreekt. De map kan hier niet worden gewijzigd.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Installeert worldsmith.dll in de runners die je kiest: Darner, op VIctory gebaseerde runners, Vodka, Community CNF-Larp en Larp-AMD. Originele CNF is niet inbegrepen.
Choose a World Smith Trainer VI version to download: ||| Kies een World Smith Trainer VI-versie om te downloaden:
Install an older World Smith Trainer VI ||| Een oudere World Smith Trainer VI installeren
Could not read the World Smith Trainer VI releases: {0} ||| Kon de World Smith Trainer VI-releases niet laden: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Geen World Smith Trainer VI-release met een worldsmith.dll gevonden.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Originele CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Opslagmap Originele CNF
Larpcity (Community) save folder ||| Opslagmap Larpcity (Community)
Phone photos ||| Telefoonfoto’s
Export PNG ||| PNG exporteren
No phone photos found. Choose the game's storage folder. ||| Geen foto’s gevonden. Kies de map storage van het spel.
Cannot read this folder. Choose the game's storage folder. ||| Kan deze map niet lezen. Kies de map storage van het spel.
Cannot read this photo. Try another file or refresh. ||| Kan de foto niet lezen. Probeer een ander bestand of vernieuw de lijst.
Could not export. Choose a new PNG file name. ||| Exporteren mislukt. Kies een nieuwe PNG-bestandsnaam.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Het spel negeert mogelijk bestanden in de tweede map saves. Maak een reservekopie van beide mappen voordat je iets wijzigt.
Gimzzy save folder ||| Opslagmap Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Nog niet gevonden. Start Gimzzy één keer zodat de map data\TITLE_ID\saves wordt aangemaakt, en druk daarna op Vernieuwen.
Achievements ||| Prestaties
Only IDs and progress recorded on this PC are available. ||| Alleen de ID’s en voortgang die op deze pc zijn vastgelegd, zijn beschikbaar.
Recorded {0} · Completed {1} ||| Vastgelegd {0} · Voltooid {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Nog geen lokale voortgang. LarpCity v1.3.1 en eerdere versies houden geen prestaties bij.
Some records could not be read. Check the data folder and refresh. ||| Sommige gegevens konden niet worden gelezen. Controleer de gegevensmap en vernieuw de lijst.
Choose data folder ||| Gegevensmap kiezen
Larp-AMD save folder ||| Opslagmap Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden in de CNF-Larp-Community-map: data\<TITLE_ID>\saves. De titel-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden in de CNF-Larp-AMD-map: data\<TITLE_ID>\saves. De titel-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installeren downloadt de zip-release van git.gtahub.st/github/iceboerg00--larp-amd en voert daarna configure.cmd uit in het log hieronder. Spelen start series-s.cmd of series-x.cmd.
Original CNF ||| Originele CNF
original CNF build ||| originele CNF-build
Community CNF-Larp ||| Community CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Community Larp voor AMD-gpu
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installeren downloadt de nvidia-FULL- of amd-FULL-release van github.com/larpcity/larp en voert daarna configure.cmd uit in het log hieronder. Spelen start series-s.cmd of series-x.cmd.
Broken for now. It will be fixed later. ||| Voorlopig kapot. Dit wordt later opgelost.
Please continue from the log below. ||| Ga verder vanuit het log hieronder.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installeren downloadt larp.zip, pakt die uit en voert daarna configure.cmd uit in het log hieronder. Spelen start series-s.cmd of series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Stel eerst de spelmap in bij Instellingen. configure.cmd vraagt daar als eerste naar.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Download het handmatig en stel het in door de CNF-map te kiezen met het tandwielpictogram rechtsboven.
(please extract the file from the zip) ||| (pak het bestand uit de zip)
Set default folder ||| Standaardmap instellen
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Gebruik weer de standaard CNF-Larp-map in je AppData. Bestanden worden niet verplaatst.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Verplaats de hele CNF-Larp-map naar een andere plek. Updates, de gedeelde cache en de opslag gebruiken daarna de nieuwe plek.
Choose the CNF-Larp folder ||| Kies de CNF-Larp-map
Choose where to move CNF-Larp ||| Kies waar CNF-Larp naartoe moet
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Deze map lijkt niet op CNF-Larp. Kies de map die bin\larp.exe, series-s.cmd of series-x.cmd bevat.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| De CNF-Larp-map wordt naar een nieuwe plek verplaatst. Verplaatsen kan systeeminstellingen breken die naar de oude map wijzen, bijvoorbeeld snelkoppelingen of links. Voorzichtig doorgaan?
CNF is not installed here, so there is nothing to move. ||| CNF is hier niet geïnstalleerd, dus er is niets om te verplaatsen.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Er bestaat al een map met de naam CNF-Larp in {0}. Kies een andere plek.
Could not move CNF-Larp: {0} ||| CNF-Larp verplaatsen mislukt: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp is verplaatst naar: {0}
Pick a place outside the CNF-Larp folder. ||| Kies een plek buiten de CNF-Larp-map.
Preparing the move... ||| Verplaatsen voorbereiden...
Moving CNF-Larp: {0}% ({1} of {2}) ||| CNF-Larp verplaatsen: {0}% ({1} van {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden in de CNF-Larp-map: data\<TITLE_ID>\saves. De titel-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| De modsmap binnen de CNF-Larp-map. De launcher maakt hem aan als hij ontbreekt. De map kan hier niet worden gewijzigd.
Add Custom Runner ||| Aangepaste runner toevoegen
Add to favourites ||| Aan favorieten toevoegen
Remove from favourites ||| Uit favorieten verwijderen
Remove this custom runner? ||| Deze aangepaste runner verwijderen?
Open page ||| Pagina openen
Installed ||| Geïnstalleerd
Has its own page: Launch > {0} ||| Heeft een eigen pagina: Starten > {0}
Settings on its own page ||| Instellingen op eigen pagina
Open its page: settings, updates and the log. ||| Opent de eigen pagina: instellingen, updates en het logboek.
Game Settings ||| Spelinstellingen
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Opent de GitHub-pagina van Vodka in je browser.
Select Version ||| Versie kiezen
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Kies een GitHub-release, ook pre-releases. De commit ervan wordt gedownload en gebouwd.
Checks whether a newer release or commit is available. ||| Controleert of er een nieuwere release of commit is.
New source is downloaded. Build it to get vodka.exe. ||| Nieuwe broncode is gedownload. Bouw die om vodka.exe te krijgen.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Alleen bij de eerste start: Vodka compileert shaders — dit kan tientallen minuten duren (ongeveer 30–40 min gemeld op een kaart met 16 GB); laden gaat traag, sluit het niet. Blijft het scherm na het compileren grijs of stil, druk dan één keer op Enter in het spelvenster.
Larpcity in Larp Based ||| Larpcity in Larp Based
Original CNF in Larp Based ||| Originele CNF in Larp Based
Larp-AMD in Larp Based ||| Larp-AMD in Larp Based
Built from source (Stable or Select Version) ||| Gebouwd vanaf broncode (stabiel of gekozen versie)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Larp-gebaseerde Larp-CNF-runner
Vodka Mods Folder ||| Vodka-modsmap
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| De modsmap in de Vodka-map (standaard %LOCALAPPDATA%\larp\mods). Vodka laadt bij de volgende start elke .dll en .asi daarin. Het laadt ook de mods in de map mods naast vodka.exe, die hier niet wordt getoond. De map kan hier niet worden gewijzigd.
Gimzzy Mods Folder ||| Gimzzy-modsmap
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| De modsmap in de Gimzzy-map. De launcher maakt die niet aan. De map kan hier niet worden gewijzigd.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy laadt nog geen mods. Bestanden in deze map hebben geen effect.
Pipeline / shared cache for Vodka ||| Pipeline- / gedeelde cache voor Vodka
Interface size ||| Interfacegrootte
# Play time
Play time ||| Speeltijd
No play time yet. It is counted from Play until the game closes. ||| Nog geen speeltijd. Die wordt geteld vanaf Spelen tot het spel sluit.
{n0} h {n1} min ||| {n0} u {n1} min
{n0} h ||| {n0} u
{n0} min ||| {n0} min
less than a minute ||| minder dan een minuut
Played: {0} ||| Gespeeld: {0}
In all: {0} ||| In totaal: {0}
Running now ||| Draait nu
Last played {0} ||| Laatst gespeeld {0}
Played {0} this time, {1} in all. ||| Deze keer {0} gespeeld, {1} in totaal.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Quick Play is nog niet ingesteld. Stel het eerst in op Home.
{0} is not installed. Install it on the Larp Based page first. ||| {0} is niet geïnstalleerd. Installeer het eerst op de pagina Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} is niet geïnstalleerd. Installeer het eerst in de launcher.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Er is geen runner met de naam '{0}'. Gebruik cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay of de id van een runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Word lid van onze Discord voor ondersteuning
# Portwatch Mods
Browse Portwatch mods ||| Portwatch-mods bekijken
Portwatch Mods ||| Portwatch-mods
Search mods or creators ||| Zoek mods of makers
All categories ||| Alle categorieën
Most liked ||| Meeste likes
Newest ||| Nieuwste
Mod menus ||| Modmenu’s
Script hooks ||| Scripthooks
Graphics ||| Beeld
Fun ||| Plezier
Multiplayer ||| Multiplayer
Launchers ||| Launchers
Other ||| Overig
Choose a runner ||| Kies een runner
No eligible runners ||| Geen geschikte runners
Only reported working ||| Alleen mods die volgens gebruikers werken
Creator’s page ↗ ||| Pagina van de maker ↗
Compatibility ||| Compatibiliteit
Positive reports / total reports ||| Positieve meldingen / alle meldingen
No compatibility reports yet. ||| Nog geen meldingen over compatibiliteit.
Reported working ||| Werkt volgens gebruikers
No reports for this runner. Check compatibility with the creator. ||| Geen meldingen voor deze runner. Vraag de maker naar de compatibiliteit.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibiliteit onzeker. Lees de instructies van de maker.
Choose a runner in the built-in installer. ||| Kies een runner in het ingebouwde installatieprogramma.
Follow the creator’s setup instructions for this project. ||| Volg de installatie-instructies van de maker.
Install a supported runner, then refresh. ||| Installeer een ondersteunde runner en vernieuw de lijst.
Choose a runner to review the install. ||| Kies een runner om de installatie te controleren.
Open installer ||| Installatieprogramma openen
Review install ||| Installatie controleren
View project ||| Project bekijken
Review installation ||| Installatie controleren
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Installeer alleen mods van makers die je vertrouwt. Mods kunnen code uitvoeren wanneer de runner start.
Files to add ||| Toe te voegen bestanden
Existing files will not be replaced. ||| Bestaande bestanden worden niet vervangen.
VIctory runners share their mods folder. ||| VIctory-runners delen hun modmap.
No matching mods. Try a different search or filter. ||| Geen mods gevonden. Wijzig je zoekopdracht of filter.
See the creator’s page for details. ||| Bekijk de pagina van de maker voor meer informatie.
Loading Portwatch mods… ||| Portwatch-mods laden…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Live meldingen zijn niet beschikbaar. Je ziet de gepubliceerde catalogus van Portwatch.
Could not load the Portwatch catalog. ||| Kan de Portwatch-catalogus niet laden.
Checking the latest release… ||| Nieuwste versie controleren…
Choose the release file for your runner. ||| Kies het bestand voor je runner.
Downloading and checking files… ||| Bestanden downloaden en controleren…
Installing… ||| Installeren…
Cancelled. ||| Geannuleerd.
The request timed out. Try again. ||| De aanvraag duurde te lang. Probeer het opnieuw.
No published release was found. Open the creator’s page. ||| Geen gepubliceerde versie gevonden. Open de pagina van de maker.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Geen ondersteund bestand met SHA-256 gevonden. Open de pagina van de maker.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Dit pakket vereist een speciale installatie. Lees de instructies op de pagina van de maker.
The runner changed or is busy. Check the selection and try again. ||| De runner is gewijzigd of bezet. Controleer je keuze en probeer het opnieuw.
This file already exists. No existing files will be replaced. ||| Dit bestand bestaat al. Bestaande bestanden worden niet vervangen.
Install VISE with the required plugins in this runner first. ||| Installeer eerst VISE met de vereiste plug-ins in deze runner.
This package needs ViceHook in the runner’s mods folder. ||| Dit pakket vereist ViceHook in de modmap van de runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Voor deze ASI moet precies één loader herkend worden. Lees de instructies van de maker voor VISE of ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| De SHA-256 komt niet overeen met die van GitHub. Er zijn geen bestanden geïnstalleerd.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub beperkt het aantal aanvragen. Probeer het later of open de pagina van de maker.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Deze runner heeft geen eigen modmap. Controleer de instellingen of lees de instructies van de maker.
Wait for the current operation or game to finish. ||| Wacht tot de bewerking of het spel is afgelopen.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Voegt één snelkoppeling naar Steam toe die de launcher opent. Steam moet gesloten zijn terwijl het wordt toegevoegd.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Voegt je eigen zender toe aan het radiowiel: lokale muziek, YouTube, Plex of Spotify. Installeren voert voor elke gekozen runner het installatieprogramma van de maker uit (VISE wordt ook geïnstalleerd als het ontbreekt). Verwijderen bewaart je muziek en instellingen. VISE wordt ook verwijderd wanneer geen andere mod het gebruikt.
Allow Co-Op ||| Co-op toestaan
Before you start the game, press Runtime and download the required files. ||| Voordat je het spel start, klik je op Runtime en download je de vereiste bestanden.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Direct3D Agility SDK ontbreekt. Download het via Runtime om Play in te schakelen.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Download een kant-en-klare build uit de GitHub-releases van de repository. Er wordt niets gebouwd.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Download de runtimebestanden (DLSS, Streamline, FSR, ...) naast vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Download de runtimebestanden die MiniXS gebruikt in de map ervan.
Downloads the newest release and runs its installer. ||| Downloadt de nieuwste release en start het installatieprogramma.
Downloads the newest stable MiniXS.exe. ||| Downloadt de nieuwste stabiele MiniXS.exe.
Drop a runner folder to use it ||| Sleep een runnermap hierheen om hem te gebruiken
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Schakel bij Darner mods in wanneer je daarnaar gevraagd wordt tijdens de installatie. Je kunt Mods laden ook wijzigen onder Spelinstellingen → Overige instellingen → Tools. Start het spel opnieuw en druk daarna op F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. De title-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Game settings: to change the game's settings, press F10 in the game. ||| Spelinstellingen: om de instellingen van het spel te wijzigen, druk je in het spel op F10.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Gameplay-mod voor VIctory, darner en de larp-runners. Bij installatie wordt gevraagd voor welke runner hij is.
Install Stable ||| Stabiele versie installeren
Install latest release ||| Nieuwste release installeren
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Toetsenbord- en muisbediening voor Vodka, via het eigen installatieprogramma van de release. Installeren downloadt de nieuwste release en controleert deze.
More runners will be added in the future. ||| In de toekomst worden er meer runners toegevoegd.
Music folder ||| Muziekmap
New Mods ||| Nieuwe mods
Nothing is copied, moved or downloaded. ||| Er wordt niets gekopieerd, verplaatst of gedownload.
Open the LarpCity error guide ||| Open de foutengids van LarpCity
Pick any release, pre-releases included. ||| Kies een willekeurige release, ook pre-releases.
Remove truekeys from Vodka ||| truekeys uit Vodka verwijderen
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam toont deze naam voor de snelkoppeling van Americas Launcher. Klik na een wijziging opnieuw op Runner aan Steam toevoegen.
The commit of the latest GitHub release (recommended). ||| De commit van de nieuwste GitHub-release (aanbevolen).
The newest release with a Windows zip or exe. ||| De nieuwste release met een Windows-zip of exe.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Ontgrendelt meldingen, een voortgangslijst en de 100%-checklist. Installeert Achievements.dll in de runners die je kiest: Vodka, Community CNF-Larp, Larp-AMD en MiniXS. Druk in het spel op F11 om de lijst te zien.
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
original ||| Origineel
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
CNF-Larp was copied to  ||| CNF-Larp is gekopieerd naar 
Changes are saved at once. The game reads most of them while it runs. ||| Wijzigingen worden meteen opgeslagen. Het spel leest de meeste ervan terwijl het draait.
Choose a SumoNoir Achievements version to download: ||| Kies een SumoNoir Achievements-versie om te downloaden:
Choose a Custom Radio with Vise Mod version to download: ||| Kies een Custom Radio with Vise Mod-versie om te downloaden:
Choose the folder that has {0} ||| Kies de map die {0} bevat
Choose the parent folder of Vodka's data, cache or mods folder. ||| Kies de bovenliggende map van de data-, cache- of modsmap van Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Sluit eerst Steam en probeer het opnieuw. Steam herschrijft zijn snelkoppelingsbestand terwijl het draait, dus de wijziging zou verloren gaan.
Close the game first, then install or remove truekeys. ||| Sluit eerst het spel en installeer of verwijder daarna truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Sluit eerst het spel. Een save kan niet worden hersteld terwijl een spel draait.
Continue? ||| Doorgaan?
Contributions ||| Bijdragen
Cool Start ||| Cool Start
Cool Start failed:  ||| Cool Start mislukt: 
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start voltooid. Je geëxporteerde saves, data, mods en aangepaste mappen zijn bewaard gebleven.
Could not check the release page:  ||| De releasepagina kon niet worden gecontroleerd: 
Could not delete darner.exe:  ||| darner.exe kon niet worden verwijderd: 
Could not delete everything about ReVIctory:  ||| Niet alles over ReVIctory kon worden verwijderd: 
Could not delete everything about darner:  ||| Niet alles over darner kon worden verwijderd: 
Could not delete everything:  ||| Niet alles kon worden verwijderd: 
Could not delete victory.exe:  ||| victory.exe kon niet worden verwijderd: 
Could not download Kerosene:  ||| Kerosene kon niet worden gedownload: 
Could not download Menyoo DX12:  ||| Menyoo DX12 kon niet worden gedownload: 
Could not download Custom Radio with Vise Mod:  ||| Custom Radio with Vise Mod kon niet worden gedownload: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| Het installatieprogramma van Custom Radio with Vise Mod kon niet worden opgehaald om het te verwijderen: 
Could not install SumoNoir Achievements:  ||| SumoNoir Achievements kon niet worden geïnstalleerd: 
Could not install World Smith Trainer VI:  ||| World Smith Trainer VI kon niet worden geïnstalleerd: 
Could not load the other releases from the release page:  ||| De andere releases konden niet van de releasepagina worden geladen: 
Could not make the saves.old backup:  ||| De back-up saves.old kon niet worden gemaakt: 
Could not move CNF-Larp:  ||| CNF-Larp kon niet worden verplaatst: 
Could not move everything:  ||| Niet alles kon worden verplaatst: 
Could not move the MiniXS folder:  ||| De MiniXS-map kon niet worden verplaatst: 
Could not move the Vodka folder:  ||| De Vodka-map kon niet worden verplaatst: 
Could not move the file:  ||| Het bestand kon niet worden verplaatst: 
Could not open browser:  ||| Browser kon niet worden geopend: 
Could not open the file:  ||| Het bestand kon niet worden geopend: 
Could not open the folder:  ||| De map kon niet worden geopend: 
Could not open the music folder:  ||| De muziekmap kon niet worden geopend: 
Could not open truekeys.ini:  ||| truekeys.ini kon niet worden geopend: 
Could not read the SumoNoir Achievements release page:  ||| De releasepagina van SumoNoir Achievements kon niet worden gelezen: 
Could not read the SumoNoir Achievements releases:  ||| De releases van SumoNoir Achievements konden niet worden gelezen: 
Could not read the Custom Radio with Vise Mod release page:  ||| De releasepagina van Custom Radio with Vise Mod kon niet worden gelezen: 
Could not read the Custom Radio with Vise Mod releases:  ||| De releases van Custom Radio with Vise Mod konden niet worden gelezen: 
Could not read the World Smith Trainer VI release page:  ||| De releasepagina van World Smith Trainer VI kon niet worden gelezen: 
Could not read the World Smith Trainer VI releases:  ||| De releases van World Smith Trainer VI konden niet worden gelezen: 
Could not rename the folder to CNF-Larp:  ||| De map kon niet worden hernoemd naar CNF-Larp: 
Could not start darner.exe:  ||| darner.exe kon niet worden gestart: 
Could not start the Kerosene script:  ||| Het Kerosene-script kon niet worden gestart: 
Could not start the Menyoo installer:  ||| Het Menyoo-installatieprogramma kon niet worden gestart: 
Could not start the Custom Radio with Vise Mod installer:  ||| Het installatieprogramma van Custom Radio with Vise Mod kon niet worden gestart: 
Delete Achievements.dll from:  ||| Achievements.dll verwijderen uit: 
Delete everything in the mods folder of  ||| Alles verwijderen in de modsmap van 
Delete worldsmith.dll from:  ||| worldsmith.dll verwijderen uit: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Download de runtimebestanden die Vodka gebruikt. "Alles downloaden" plaatst elk bestand naast vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Mods voor Darner inschakelen? Darner laadt bij de volgende start elke DLL in zijn modsmap.
Install Achievements.dll into: ||| Achievements.dll installeren in:
Install an older SumoNoir Achievements ||| Een oudere SumoNoir Achievements installeren
Install an older Custom Radio with Vise Mod ||| Een oudere Custom Radio with Vise Mod installeren
Install into the plugins folder of: ||| Installeren in de pluginsmap van:
Installs on this PC ||| Geïnstalleerd op deze pc
Kerosene is not installed for any runner. ||| Kerosene is voor geen enkele runner geïnstalleerd.
Larp build (not recognised) ||| Larp-build (niet herkend)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Vodka-map verplaatsen
No SumoNoir Achievements release with an Achievements.dll was found. ||| Er is geen SumoNoir Achievements-release met een Achievements.dll gevonden.
No Custom Radio with Vise Mod release with  ||| Geen Custom Radio with Vise Mod-release met 
No default builds or caches to remove. Custom folders are kept. ||| Geen standaardbuilds of caches om te verwijderen. Aangepaste mappen blijven bewaard.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Geen larp- of Vodka-runner met zijn spel-exe gevonden. Stel eerst de map van de runner in (onder de knop Play).
No releases with a Windows zip or exe were found. ||| Er zijn geen releases met een Windows-zip of exe gevonden.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Nog geen runner heeft een saves-map. Start een runner één keer zodat de saves-map (data\TITLE_ID\saves) wordt aangemaakt.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Er is geen runner gevonden in die map. Sleep de map die de .exe van de runner bevat hierheen.
No runner with its game exe was found. Install the runner first, then try again. ||| Geen runner met zijn spel-exe gevonden. Installeer eerst de runner en probeer het daarna opnieuw.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Geen runner met zijn spel-exe gevonden. Stel eerst de map van de runner in (onder de knop Play).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Er zijn geen saves gevonden in die map. Kies een saves-map, de datamap met TITLE_ID\saves of de runnermap die de datamap bevat.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Niets gevonden. Sleep in plaats daarvan de map van de runner naar de launcher.
Pick a place outside the Vodka folder. ||| Kies een locatie buiten de Vodka-map.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Draagbare modus heeft een schrijfbare map nodig. Verplaats de launcher naar een map waarin je kunt schrijven.
Re-Save failed:  ||| Re-Save mislukt: 
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| truekeys uit de spelmap verwijderen? Het truekeys.ini-bestand (je toetsbindingen) wordt dan ook verwijderd. Kopieer dat bestand eerst als je het wilt bewaren.
Restore this save into  ||| Deze save herstellen naar 
Search finished. ||| Zoeken voltooid.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Stel eerst het spel in (de map en game.exe). truekeys gaat in de spelmap.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Meerdere runners gebruiken deze map. Controleer de map die onder de knop Play van elke runner staat voordat je hem verwijdert.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Er is iets misgegaan. De launcher blijft open; start hem opnieuw als hij niet werkt zoals verwacht. De details staan ook in crash.log.
Start  ||| Start 
That folder is gone. ||| Die map is verdwenen.
The Vodka folder was moved to:  ||| De Vodka-map is verplaatst naar: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| De huidige save daar wordt eerst geback-upt en daarna vervangen. De vervangen map wordt ook bewaard als saves.replaced tot de volgende herstelling of installatie.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Het spel heeft zijn instellingenbestand nog niet aangemaakt. Start het spel één keer (Spel starten) en open daarna de spelinstellingen opnieuw.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Het spel staat in meer dan één map. Kies de map om mee te spelen; je kunt dit wijzigen in de instellingen.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Het spel is niet gevonden. Kies zelf de spelmap en het uitvoerbare spelbestand.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| De launcher kent deze build niet. Kies de pagina die hem moet uitvoeren. Installeren of Bijwerken op die pagina zou de bestanden vervangen, en de launcher vraagt daar eerst om.
The minixs folder in that location is not empty. Pick another folder. ||| De map minixs op die locatie is niet leeg. Kies een andere map.
The save folder is gone. Start Vodka once, then press Refresh. ||| De saves-map is verdwenen. Start Vodka één keer en druk daarna op Vernieuwen.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| De saves-map is verdwenen. Start één keer een op Victory gebaseerde runner en druk daarna op Vernieuwen.
The save folder is gone. Start the runner once, then press Refresh. ||| De saves-map is verdwenen. Start de runner één keer en druk daarna op Vernieuwen.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| De installatie is niet voltooid: configure is niet klaar. Controleer het logboek en kies daarna deze CNF-versie opnieuw in Quick Play om configure opnieuw uit te voeren.
This backup is locked. ||| Deze back-up is vergrendeld.
This replaces the runner files in a folder you chose yourself: ||| Dit vervangt de runnerbestanden in een map die je zelf hebt gekozen:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Dit voert het onderstaande programma uit met nvprofile. Het wijzigt het NVIDIA-stuurprofiel voor vodka.exe en alle andere toepassingen die het delen. De instelling blijft na het verwijderen van Vodka bestaan.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Deze truekeys-release heeft geen SHA-256-lijst, dus de download kan niet worden gecontroleerd. Toch installeren?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Deze victory.exe geeft niet aan welke runner het is. Kies de runner die hem moet gebruiken.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Om een zelf gedownloade CNF-map toe te voegen, klik je onder de knop Play op Map kiezen of sleep je de map naar de launcher.
Use this folder for {0}? ||| Deze map gebruiken voor {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE is niet verwijderd omdat het installatieprogramma niet kon worden gedownload: 
VIctory build (not recognised) ||| VIctory-build (niet herkend)
Vodka now uses  ||| Vodka gebruikt nu 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Wacht tot de huidige bewerking of het spel klaar is voordat je een aangepaste runner wijzigt.
Wait for the current operation or game to finish before changing the folder. ||| Wacht tot de huidige bewerking of het spel klaar is voordat je de map wijzigt.
Wait for the current operation or game to finish before deleting files. ||| Wacht tot de huidige bewerking of het spel klaar is voordat je bestanden verwijdert.
Wait for the current operation or game to finish before resetting storage. ||| Wacht tot de huidige bewerking of het spel klaar is voordat je de opslag reset.
Which CNF version should Quick Play use? ||| Welke CNF-versie moet Quick Play gebruiken?
Which copy of the game? ||| Welke kopie van het spel?
Which runner is Kerosene for? ||| Voor welke runner is Kerosene?
Which runner is Menyoo for? ||| Voor welke runner is Menyoo?
Which runner is this? ||| Welke runner is dit?
You can change it in Settings. ||| Je kunt dit wijzigen in de instellingen.
You have ||| Je hebt
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Je huidige save is bewaard in een back-upmap genaamd saves.old, naast de saves-map, voor: 
Your game was found and selected: ||| Je spel is gevonden en geselecteerd:
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe moet worden gedownload naar de map waar je spelbestanden en de exe van het spel staan 
is ready to install ||| is klaar om te installeren
truekeys is not installed in the game folder yet. ||| truekeys is nog niet geïnstalleerd in de spelmap.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} staat niet in die map. Kies de map die de .exe ervan bevat.
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| MFGUnlocker.dll verwijderen uit: {0}? Andere mods blijven ongemoeid.
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Lokale map toevoegen
Change Console ||| Console wijzigen
Choose the Game Folder and the Game Executable in Settings first. ||| Kies eerst in de instellingen de spelmap en het uitvoerbare spelbestand.
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start verwijdert alle geïnstalleerde runners (Victory / XCL), de pipeline-/shader-cache en zet de lokale bestanden van Americas Launcher terug.\n\nWeet je zeker dat je opnieuw wilt beginnen?
Export a save from this PC into a local zip, or import one back. ||| Exporteer een save van deze pc naar een lokaal zipbestand, of importeer er een terug.
Export/Import ▾ ||| Exporteren/Importeren ▾
Failed to delete Darner cache: ||| Darner-cache kon niet worden verwijderd:
Failed to delete pipeline cache: ||| Pipeline-cache kon niet worden verwijderd:
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden in de CNF-Larp-map: data\&lt;TITLE_ID&gt;\saves. De title-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden in de CNF-Larp-AMD-map: data\&lt;TITLE_ID&gt;\saves. De title-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden in de CNF-Larp-Community-map: data\&lt;TITLE_ID&gt;\saves. De title-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. De title-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. De title-ID verschilt per computer, dus de launcher zoekt hem voor je op. De map kan hier niet worden gewijzigd.
Move folder ||| Map verplaatsen
Shared saves ||| Gedeelde opgeslagen spellen
Share progress across runners and keep each runner’s original saves. ||| Deel je voortgang tussen runners en bewaar de oorspronkelijke opgeslagen spellen van elke runner.
Sharing with {0} ||| Gedeeld met {0}
Shared progress is kept. Turn on to resume or change runners. ||| De gedeelde voortgang blijft bewaard. Schakel delen in om verder te gaan of de runners te wijzigen.
Shared save folder ||| Map met gedeelde opgeslagen spellen
View saves ||| Opgeslagen spellen bekijken
Choose runners ||| Runners kiezen
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Kies minstens twee runners voor hetzelfde spel. Alle opgeslagen spellen van de startrunner worden gekopieerd.
Use compatible save versions. The launcher does not merge or convert saves. ||| Gebruik compatibele versies. De launcher voegt opgeslagen spellen niet samen en zet ze niet om.
Start here ||| Hier beginnen
Turn on ||| Inschakelen
Resume shared saves ||| Gedeelde opgeslagen spellen hervatten
Choose at least two runners. Progress made while sharing was off stays separate. ||| Kies minstens twee runners. Voortgang uit de periode waarin delen was uitgeschakeld, blijft apart.
Resume ||| Hervatten
No readable saves ||| Geen leesbare opgeslagen spellen
Different game title. ||| Ander spel.
Start two runners for the same game and save in at least one of them. ||| Start twee runners voor hetzelfde spel en sla met minstens één ervan het spel op.
Last saved by {0} ||| Laatst opgeslagen met {0}
Unknown runner ||| Onbekende runner
Restore each runner’s original saves? Shared progress will stay in this folder. ||| De oorspronkelijke opgeslagen spellen van elke runner herstellen? De gedeelde voortgang blijft in deze map.
Could not read shared saves. Check the folder and refresh. ||| Kan gedeelde opgeslagen spellen niet lezen. Controleer de map en vernieuw de weergave.
Finish the interrupted move or restore before playing. ||| Voltooi de onderbroken verplaatsing of herstelbewerking voordat je speelt.
Turn off sharing to finish restoring the original saves. ||| Schakel delen uit om het herstel van de oorspronkelijke opgeslagen spellen te voltooien.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows kan niet wisselen van opslagmap voor {0}. Sluit de tabbladen in Verkenner en de apps die de opslagmappen of de bijbehorende submappen gebruiken en probeer het opnieuw.
Close the game and wait for save or folder operations to finish first. ||| Sluit het spel en wacht tot bewerkingen op opgeslagen spellen of mappen zijn voltooid.
The selected runner folder or its shared link changed. ||| De geselecteerde runnermap of de gedeelde koppeling is gewijzigd.
A saved original already exists. ||| Er bestaat al een kopie van het origineel.
Shared save backups ||| Back-ups van gedeelde spellen
Move back to the default folder ||| Terug naar de standaardmap verplaatsen
Move shared saves to this folder? ||| Gedeelde opgeslagen spellen naar deze map verplaatsen?
Private saves and backup history will stay where they are. ||| Privéspelstanden en de back-upgeschiedenis blijven op hun huidige locatie.
Restore the shared backup from {0}? ||| De gedeelde back-up van {0} terugzetten?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| De gedeelde voortgang wordt voor alle deelnemende runners vervangen. De launcher controleert eerst een back-up. Privéspelstanden blijven ongewijzigd.
Shared saves and the best independent save each get {0} backup slots. ||| Gedeelde spellen en de beste afzonderlijke spelstand krijgen elk {0} back-upplaatsen.
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Nog niet gevonden. Start CNF één keer zodat de map data\\TITLE_ID\\saves wordt aangemaakt en druk daarna op Vernieuwen.
Open this runner's GitHub page in your browser. ||| Open de GitHub-pagina van deze runner in je browser.
Please select the required information from the log. ||| Selecteer de vereiste informatie uit het logboek.
Re-Save brings back the saves from before Install for: ||| Re-Save herstelt de saves van voor de installatie voor:
Setup completed. ||| Installatie voltooid.
Some files could not be deleted:\n ||| Sommige bestanden konden niet worden verwijderd:\n
Streamline folder (bin\\x64) ||| Streamline-map (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| De consoleversie die je hier selecteert, wordt opgeslagen en volgende starts openen direct de geselecteerde console. Je kunt deze optie later wijzigen via de instellingen rechtsboven in Quick Play.
The folder must be named \ ||| De map moet \"
This deletes darner.exe and the whole folder ||| Hiermee worden darner.exe en de hele map verwijderd
This deletes victory.exe and the whole folder ||| Hiermee worden victory.exe en de hele map verwijderd
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Deze map lijkt niet op CNF-Larp. Kies de map die bin\\larp.exe, series-s.cmd of series-x.cmd bevat.
Wait until the CNF runner has finished, then delete it. ||| Wacht tot de CNF-runner klaar is en verwijder hem daarna.
Your own extra arguments and environment variables for each runner. ||| Je eigen extra argumenten en omgevingsvariabelen voor elke runner.
Adding OptiScaler will be available from the mod list. ||| OptiScaler toevoegen wordt beschikbaar in de modlijst.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Eenvoudiger instellen: er wordt een startgids toegevoegd zodat nieuwe gebruikers sneller aan de slag kunnen.
•  Larp-AMD in CNF ||| •  Larp-AMD in CNF
•  Larpcity in CNF ||| •  Larpcity in CNF
•  Original CNF in CNF ||| •  Origineel CNF in CNF
Quick Play will be more useful and better looking. ||| Quick Play wordt nuttiger en mooier.
The Mods section will be improved and its mod list expanded. ||| Het modsgedeelte wordt verbeterd en de modlijst uitgebreid.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| De runners Vodka, Larp-dilih en Gimzzy worden toegevoegd.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Wil je een nieuwe taal in de launcher? Stuur je taalverzoek via de link Vragen en verzoeken linksonder.
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| De consoleversie die je hier selecteert, wordt opgeslagen en volgende starts openen direct de geselecteerde console. Je kunt deze optie later wijzigen via de instellingen rechtsboven op de Quick Play-kaart.
Select your language ||| Selecteer je taal
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Welkom bij Americas Launcher. Deze launcher zet Xbox Series X|S (GDK)-compatibiliteitslagen automatisch op, werkt ze bij, bouwt ze en start ze. Dit project is alleen bedoeld voor games die je legaal bezit en die je op je eigen pc hebt uitgepakt. Americas Launcher bevat, downloadt of verspreidt geen games, sleutels of console-SDK-bestanden.
Lets Start: ||| Laten we beginnen:
Select Game folder and exe: ||| Selecteer de gamemap en exe:
We recommend selecting the game folder and exe. ||| We raden aan de gamemap en de exe te selecteren.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| De game-exe moet direct in de gamemap staan. Zo niet, verplaats de game-exe dan eerst naar de gamemap.
Let's begin ||| Laten we beginnen
Welcome to ||| Welkom bij
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Druk op Spelen om het spel met je runner te starten. Heb je de runner overgeslagen, druk hier dan eerst op Installatie starten.
Install, update and start the other runners. ||| Andere runners installeren, bijwerken en starten.
Add mods to your runners and open their mod folders. ||| Voeg mods toe aan je runners en open hun modmappen.
Change the game folder, the exe, the language and more. ||| Wijzig de spelmap, de exe, de taal en meer.
You can choose them on the first page of this setup. ||| Je kunt ze kiezen op de eerste pagina van deze installatie.
Set folder and exe ||| Map en exe
How to use ||| Gebruik
empty ||| leeg
Back ||| Terug
Skip ||| Overslaan
Finish ||| Voltooien
Welcome ||| Welkom
to ||| bij
Setup your Runner ||| Je runner instellen
Xbox console ||| Xbox-console
Resolution ||| RESOLUTIE
Installing ||| Installeren
Install Done ||| Installatie klaar
Building ||| Bouwen
Build Done ||| Build klaar
The install did not finish. Check the log. ||| De installatie is niet voltooid. Controleer het logboek.
The build did not finish. Check the log. ||| De build is niet voltooid. Controleer het logboek.
Building can take 5 to 10 minutes. Please wait. ||| Bouwen kan 5 tot 10 minuten duren. Even geduld, alsjeblieft.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS installeert de nieuwste stabiele versie. Er hoeft niets gebouwd te worden.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Klik op een van de runners hieronder om je runner in te stellen, of op Andere runners om andere runners te installeren.
Other runners ||| Andere runners
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Sommige bestanden in de broncode van deze runner zijn op deze pc gewijzigd, en de update wijzigt ze ook:
Replace them with the new version? A copy of your files is saved first. ||| Vervangen door de nieuwe versie? Eerst wordt een kopie van je bestanden opgeslagen.
Uninstall ||| Verwijderen
Uninstall this recomp from your device. ||| Verwijder deze recomp van je apparaat.
Uninstall Darner from your device. ||| Verwijder Darner van je apparaat.
Uninstall this CNF runner from your device. ||| Verwijder deze CNF-runner van je apparaat.
Delete FoxHound's installed files? ||| De geïnstalleerde bestanden van FoxHound verwijderen?
The launcher did not download this copy, so it does not delete it. ||| De launcher heeft deze kopie niet gedownload en verwijdert die daarom niet.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| Gevarieerder weer
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Wanneer deze mod draait, wordt de eigen Weather fix-instelling van Vodka uitgeschakeld.
Weather Settings ||| Weerinstellingen
Opens VarIableWeather.ini in the mods folder. ||| Opent VarIableWeather.ini in de modmap.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Het weer komt in periodes: eerst het weer van het spel, daarna onrustig weer met wolken, regen, donder en stormen. Installeren vraagt voor welke runner het is. Weerinstellingen bewerkt VarIableWeather.ini (duur van periodes, variatie, orkanen).
Host server ||| Server hosten
Opens the hosting guide. ||| Opent de hostinggids.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Thema
Dark ||| Donker
Light ||| Licht
System ||| Systeem
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Standaard uit. Zet het aan om één savemap te delen tussen runners van hetzelfde spel. Elke runner behoudt zijn eigen instellingen.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| Er is nog geen ondersteunde runner geïnstalleerd (Vodka, Vodka-RDNA, Larpcity, Larp More Better of VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| Geïnstalleerd in {0}: {1}. Versie {2} is uit: druk op Installeren.
Installed in {0}: {1}. Up to date. ||| Geïnstalleerd in {0}: {1}. Bijgewerkt.
Installed in {0}: {1}. ||| Geïnstalleerd in {0}: {1}.
Installed in {0}. ||| Geïnstalleerd in {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} komt niet overeen met de SHA-256-lijst van de versie. De download is niet gebruikt.
Add Exit Game to which runner? ||| Exit Game aan welke runner toevoegen?
Close the game first, then install Exit Game. ||| Sluit eerst het spel en installeer dan Exit Game.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Deze versie van Exit Game heeft geen SHA-256-lijst, dus de download kan niet worden gecontroleerd. Toch installeren?
Close the game first, then remove Exit Game. ||| Sluit eerst het spel en verwijder dan Exit Game.
No Exit Game release with larp_exit_game.dll was found. ||| Geen versie van Exit Game met larp_exit_game.dll gevonden.
Quit to desktop from the pause menu ||| Vanuit het pauzemenu naar het bureaublad
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Toont Exit Game onder Pauze > Spel en laat het het spel afsluiten zoals de sluitknop van het venster, zodat je met de controller naar het bureaublad gaat, zonder Alt+F4.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 in de startopties van de runner laat het menu aan het spel. Gebouwd uit de gecontroleerde broncode in Geofferey/larp-exit-game; als mod verpakt door SavageCore, uit Vodka-PR #2857.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Werkt met: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Hij verandert de eigen code van het spel in het geheugen, dus de runner maakt niet uit. Installeren vraagt welke hem krijgt en kopieert larp_exit_game.dll naar de map mods ervan. Alleen spelversie 1.0.2.1: bij elke andere versie verandert de mod niets.
Remove Exit Game ||| Exit Game verwijderen
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0} is geïnstalleerd in {1}. Het staat bij de volgende start onder Pauze > Spel.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| Exit Game verwijderen? De DLL wordt verwijderd uit elke runner die hem heeft.
Any runner ||| Elke runner
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| Snelkoppeling
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| Maak een snelkoppeling op het bureaublad of in het Startmenu die het spel met deze runner start.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| Maak een snelkoppeling op het bureaublad of in het Startmenu die het spel met deze CNF-versie en console start.
Create shortcut ||| Snelkoppeling maken
Could not determine the launcher executable path. ||| Het pad naar het programmabestand van de launcher kon niet worden bepaald.
Desktop ||| Bureaublad
Start menu ||| Startmenu
Keep the launcher minimized ||| Launcher geminimaliseerd houden
Start the launcher in the tray ||| Launcher starten in het systeemvak
Close the launcher once the game has started ||| Launcher sluiten zodra het spel is gestart
Close the launcher when the game exits ||| Launcher sluiten wanneer het spel afsluit
Create ||| Maken
Choose the Desktop, the Start menu or both. ||| Kies het bureaublad, het Startmenu of beide.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| Start het spel met deze runner, net als Starten of Spelen hier. Plaatsen op:
While the game runs: ||| Terwijl het spel draait:
Shortcut created: ||| Snelkoppeling gemaakt:
Could not create: ||| Kon niet maken:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| Voeg de launcher toe aan je Steam-bibliotheek, of een runner die het spel meteen start.
Play in Steam starts ||| Spelen in Steam start
What Play in Steam starts ||| Wat Spelen in Steam start
Americas Launcher only ||| Alleen Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| De launcher start verborgen, met een pictogram bij de klok. Klik op het pictogram om hem te openen.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| De launcher sluit zodra het spel draait. Steam kan het spel dan niet zelf volgen.
Steam then sees the game end, so playtime and the Playing status are right. ||| Steam ziet dan het einde van het spel, zodat speeltijd en de status Speelt kloppen.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| Voegt een snelkoppeling aan Steam toe voor wat hierboven is gekozen. Steam moet gesloten zijn tijdens het toevoegen.
The game's splash image was not found, so Steam shows its own library art. ||| De opstartafbeelding van het spel is niet gevonden, dus Steam toont zijn eigen bibliotheekafbeeldingen.
The library art could not be written for every account (see the log). ||| De bibliotheekafbeeldingen konden niet voor elk account worden geschreven (zie het logboek).
Add to Steam ||| Toevoegen aan Steam
Added "{0}" to {n0} Steam account(s). ||| "{0}" toegevoegd aan {n0} Steam-account(s).
Updated "{0}" in {n0} Steam account(s). ||| "{0}" bijgewerkt in {n0} Steam-account(s).
No Steam account folder was found. ||| Geen Steam-accountmap gevonden.
Start Steam again to see it in your library. ||| Start Steam opnieuw om het in je bibliotheek te zien.
Steam was not found on this computer (no SteamPath in the registry). ||| Steam is niet gevonden op deze computer (geen SteamPath in het register).
Show Americas Launcher ||| Americas Launcher tonen
Exit ||| Afsluiten
{0} could not be updated. Check the messages in the launcher. ||| {0} kon niet worden bijgewerkt. Bekijk de meldingen in de launcher.
Could not select {0}. Open its card in the launcher and try again. ||| Kon {0} niet selecteren. Open de kaart ervan in de launcher en probeer het opnieuw.
Start the launcher in the tray: ON ||| Launcher starten in het systeemvak: AAN
Start the launcher in the tray: OFF ||| Launcher starten in het systeemvak: UIT
Close the launcher once the game has started: ON ||| Launcher sluiten zodra het spel is gestart: AAN
Close the launcher once the game has started: OFF ||| Launcher sluiten zodra het spel is gestart: UIT
Close the launcher when the game exits: ON ||| Launcher sluiten wanneer het spel afsluit: AAN
Close the launcher when the game exits: OFF ||| Launcher sluiten wanneer het spel afsluit: UIT
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better is niet geïnstalleerd. Installeer het eerst op de pagina Larp Based.
Put the runner's name in the shortcut's name ||| De naam van de runner in de naam van de snelkoppeling zetten
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| Uit: de snelkoppeling krijgt alleen de naam van het spel. Een snelkoppeling voor een andere runner krijgt dan dezelfde naam en vervangt hem.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| Maak een snelkoppeling op het bureaublad of in het Startmenu die Larp More Better met deze console start.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| Versies van deze leeftijd hebben veel bugs die al zijn opgelost. Update om de nieuwste functies en een soepelere ervaring te krijgen.
Your launcher is very out of date ||| Je launcher is erg verouderd
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Drie plekken voor je eigen runners. Voer de GitHub-repository-URL in zonder .git aan het eind. Voorbeeld: https://github.com/Marvisak/VIctory
Backups ||| Back-ups
Selected save ||| Geselecteerde save
Search saves ||| Saves zoeken
Pick a save from the list ||| Kies een save uit de lijst
Data is fetched live from ||| Gegevens worden live opgehaald van
A new release is available ({0} -> {1}). Click Install to update. ||| Er is een nieuwe release beschikbaar ({0} -> {1}). Klik op Installeren om bij te werken.
by ReTerryDavis ||| door ReTerryDavis
by TrustNo1-Coder ||| door TrustNo1-Coder
by recklessfish ||| door recklessfish
by readmet3xt-lab ||| door readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
A folder named {0} already exists in {1}. Pick another place. ||| Er bestaat al een map met de naam {0} in {1}. Kies een andere locatie.
Could not rename the folder to CNF-Larp: {0} ||| Kon de map niet hernoemen naar CNF-Larp: {0}
Failed to delete the {0} cache: {1} ||| Kon de cache van {0} niet verwijderen: {1}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| Er bestaat al een map met de naam CNF-Larp in {0}. Hernoem of verplaats deze eerst.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp is gekopieerd naar {0}, en CNF gebruikt nu die map. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| {0} verwijderen? De hele map wordt verwijderd, inclusief alles wat erin is opgeslagen.
Failed to delete Darner cache:  ||| Kon de Darner-cache niet verwijderen: 
Failed to delete pipeline cache:  ||| Kon de pipeline-cache niet verwijderen: 
Re-Save brings back the saves from before Install for:  ||| Opnieuw opslaan herstelt de saves van vóór de installatie voor: 
This deletes darner.exe and the whole folder  ||| Hiermee worden darner.exe en de hele map verwijderd 
This deletes victory.exe and the whole folder  ||| Hiermee worden victory.exe en de hele map verwijderd 
•  Adding OptiScaler will be available from the mod list. ||| •  OptiScaler toevoegen wordt beschikbaar in de modlijst.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  Eenvoudiger installatie: er wordt een startgids toegevoegd zodat nieuwe gebruikers sneller aan de slag kunnen.
•  Quick Play will be more useful and better looking. ||| •  Quick Play wordt nuttiger en mooier.
•  The Mods section will be improved and its mod list expanded. ||| •  Het gedeelte Mods wordt verbeterd en de modlijst uitgebreid.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  Runners Vodka, Larp-dilih en Gimzzy worden toegevoegd.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  Wil je een nieuwe taal in de launcher? Stuur je taalverzoek via de link voor vragen en verzoeken linksonder.
Output ||| Uitvoer
Mouse ||| Muis
Camera ||| Camera
Vehicle ||| Voertuig
Controller ||| Controller
Bindings ||| Toetsbindingen
Other controls ||| Overige bediening
HUD and stats ||| HUD en statistieken
On-screen indicators ||| Indicatoren op het scherm
Performance panels ||| Prestatiepanelen
Small panel ||| Klein paneel
Memory budgets ||| Geheugenbudgetten
Pipeline cache ||| Pipelinecache
Upscaling ||| Upscaling
Detail ||| Detail
Frames ||| Frames
Compatibility mods ||| Compatibiliteitsmods
Latency ||| Latentie
Shadows ||| Schaduwen
Textures ||| Texturen
Water and volumetrics ||| Water en volumetrische effecten
Untested: read by the title, their effect here is not known ||| Niet getest: wordt door de titel gelezen, het effect hiervan is niet bekend
Movement and interaction ||| Beweging en interactie
Combat ||| Gevechten
Driving ||| Rijden
Aircraft ||| Vliegtuigen
Camera and puzzles ||| Camera en puzzels
D-pad and menus ||| D-pad en menu's
Folder: {0} ||| Map: {0}
Folder not found ||| Map niet gevonden
Build: {0} ||| Build: {0}
xbs_logo_480.png was not found in the Game Folder. ||| xbs_logo_480.png is niet gevonden in de spelmap.
The game reads these changes at its next start. Title settings: {0} ||| Het spel leest deze wijzigingen bij de volgende start. Titelinstellingen: {0}
Windows HDR is off or unavailable on {0}. ||| Windows HDR is uit of niet beschikbaar op {0}.
{0} does not support HDR in its current configuration. ||| {0} ondersteunt HDR niet in de huidige configuratie.
Windows display information is unavailable. Manual HDR settings are available. ||| Windows-schermgegevens zijn niet beschikbaar. Handmatige HDR-instellingen zijn beschikbaar.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Installeren downloadt de nvidia-FULL- of amd-FULL-release van git.gtahub.st/gamingwithhomie69/larpcity en voert daarna configure.cmd uit in het logboek hieronder. Spelen voert series-s.cmd of series-x.cmd uit.
Small ||| Klein
Classic PC (default) ||| Classic PC (standaard)
Modern PC ||| Modern PC
Custom ||| Aangepast
Menu style ||| Menustijl
Appearance of the F10 menu. ||| Uiterlijk van het F10-menu.
Menu background transparency (%) ||| Transparantie van de menuachtergrond (%)
Amount of the game visible behind the new menu. ||| Hoeveelheid spel die zichtbaar is achter het nieuwe menu.
Menu text size ||| Tekstgrootte van menu
Text and button size in the new menu. ||| Grootte van tekst en knoppen in het nieuwe menu.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| Standaardconsole voor de runner. Met de knoppen Play Series S en Play Series X van de launcher kies je de bijbehorende console.
Window mode ||| Venstermodus
Window mode at startup. ||| Venstermodus bij opstarten.
Stretch to the window ||| Uitrekken naar het venster
Stretch the picture to fill the window. ||| Rek het beeld uit om het venster te vullen.
Input mode ||| Invoermodus
Automatic, mouse and keyboard, or gamepad. ||| Automatisch, muis en toetsenbord, of gamepad.
Button icons ||| Knoppictogrammen
Choose which button icons the game displays. ||| Kies welke knoppictogrammen het spel toont.
DualSense adaptive triggers ||| Adaptieve triggers DualSense
Enable adaptive trigger effects on DualSense controllers. ||| Schakel adaptieve triggereffecten in op DualSense-controllers.
DualSense trigger intensity ||| Intensiteit trigger DualSense
Force applied by DualSense adaptive triggers. ||| Kracht die door de adaptieve triggers van DualSense wordt uitgeoefend.
DualSense light bar ||| Lichtbalk DualSense
Follow the game or use a fixed lightbar color. ||| Volg het spel of gebruik een vaste lichtbalkkleur.
DualSense USB haptics ||| Haptiek DualSense via USB
Send haptic audio to the USB controller. ||| Stuur haptisch geluid naar de USB-controller.
DualSense haptics gain ||| Versterking haptiek DualSense
Gain applied to the controller haptics. ||| Versterking die op de haptiek van de controller wordt toegepast.
Frame generation pacing ||| Tempo frame-generatie
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| Kies het tempo van LarpCity of Streamline voor NVIDIA-frame-generatie.
Enable the installed multi-frame generation unlocker. ||| Schakel de geïnstalleerde multi-frame-generatie-unlocker in.
Start-up advice ||| Advies bij opstarten
Check memory speed and shader heap at startup. ||| Controleer geheugensnelheid en shader-heap bij het opstarten.
Performance panel at start (F9) ||| Prestatiepaneel bij start (F9)
Start with no panel, a small panel, or the medium panel. ||| Start zonder paneel, met een klein paneel of met het middelgrote paneel.
Panels size ||| Grootte van panelen
Size of the performance panel. ||| Grootte van het prestatiepaneel.
Panel corner ||| Hoek van paneel
Position of the performance panel. ||| Positie van het prestatiepaneel.
Panel background ||| Achtergrond van paneel
Opacity of the panel background. ||| Dekking van de paneelachtergrond.
Truekeys for Vodka ||| Truekeys voor Vodka
Panel colour ||| Paneelkleur
Color of the panel background. ||| Kleur van de paneelachtergrond.
Frame time and 1% low ||| Frametijd en 1% low
Show frame time and 1% low in the small performance panel. ||| Toon frametijd en 1% low in het kleine prestatiepaneel.
Start the game once to generate its title settings. ||| Start het spel één keer om de titelinstellingen te genereren.
Could not read settings: {0} ||| Kon instellingen niet lezen: {0}
Turn on Windows HDR first. Applies at the next launch. ||| Schakel eerst Windows HDR in. Wordt toegepast bij de volgende start.
Enable HDR10 ||| HDR10 inschakelen
Game monitor ||| Spelmonitor
Move the game window to this display after launch and use its HDR brightness values. ||| Verplaats het spelvenster na het starten naar dit scherm en gebruik de HDR-helderheidswaarden ervan.
Peak luminance (nits) ||| Piekluminantie (nits)
HUD paper white (nits) ||| Papierwit van HUD (nits)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| Windows vult deze waarde automatisch in. Sla een waarde van {0} tot {1} op om deze te overschrijven.
Use the current display value ||| Huidige schermwaarde gebruiken
Could not save the monitor name: {0} ||| Kon de monitornaam niet opslaan: {0}
{0} · Windows HDR on ||| {0} · Windows HDR aan
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · Windows HDR aan · Windows-piek {1} nits
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · Windows HDR aan · Windows-piek {1} nits · SDR-wit {2} nits
{0} · Windows HDR on · Windows peak unavailable ||| {0} · Windows HDR aan · Windows-piek niet beschikbaar
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · Windows HDR aan · Windows-piek niet beschikbaar · SDR-wit {1} nits
Enter a whole number from {0} to {1}. ||| Voer een geheel getal in van {0} tot {1}.
Active streaming budget: {0} MB (package) ||| Actief streamingbudget: {0} MB (pakket)
Active streaming budget: {0} MB (F10) ||| Actief streamingbudget: {0} MB (F10)
Active streaming budget: console default ||| Actief streamingbudget: standaard van console
The Series S and X scripts take their frame-rate cap from options.ini. ||| De Series S- en X-scripts halen hun framerate-limiet uit options.ini.
Package streaming budget (MB) ||| Streamingbudget pakket (MB)
Default uses the F10 streaming budget. ||| Standaard gebruikt het F10-streamingbudget.
Used when the package budget is default. Choose default to clear the F10 override. ||| Wordt gebruikt wanneer het pakketbudget standaard is. Kies standaard om de F10-overschrijving te wissen.
The F10 streaming budget changed. Reopen settings. ||| Het F10-streamingbudget is gewijzigd. Open de instellingen opnieuw.
The installed launch.ps1 sets LARP_{0} to {1}. ||| De geïnstalleerde launch.ps1 stelt LARP_{0} in op {1}.
GPU memory budget (MiB) ||| GPU-geheugenbudget (MiB)
1 to 1048576. Leave blank for the system budget. ||| 1 tot 1048576. Laat leeg voor het systeembudget.
Saved. ||| Opgeslagen.
The saved game monitor ||| De opgeslagen spelmonitor
{0} (runner default) ||| {0} (standaard van runner)
{0} is unavailable. Using {1} until it reconnects. ||| {0} is niet beschikbaar. {1} wordt gebruikt tot het opnieuw is verbonden.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| LarpCity v1.3.0 valt terug op SDR wanneer Windows HDR uit staat op de eerste uitvoer ({0}).
Larp (shader heap) ||| Larp (shader-heap)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| Toepassen wijst larp.exe toe aan “{0}” en wijzigt de heap voor elke toepassing die dat profiel gebruikt.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| NVIDIA-profiel “{0}”. Wijzigingen gelden voor elke toepassing die dit profiel gebruikt.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| Toepassen werkt zowel “{0}” als “{1}” bij. Wijzigingen gelden voor elke toepassing die een van beide profielen gebruikt.
Move forward / Gas ||| Vooruit / Gas
Move backward / Brake ||| Achteruit / Rem
Move left / Steer left ||| Links / Stuur links
Move right / Steer right ||| Rechts / Stuur rechts
Jump / Confirm (A) ||| Springen / Bevestigen (A)
Melee (X) ||| Nabijgevechten (X)
Crouch / Back (B) ||| Bukken / Terug (B)
Enter / Hijack (Y) ||| Instappen / Kapen (Y)
Interact (D-pad Right) ||| Interactie (D-pad Rechts)
Weapon wheel (LB) ||| Wapenwiel (LB)
Cover / Next inventory (RB) ||| Dekking / Volgend inventaris (RB)
Sprint / Horn (LS) ||| Sprint / Toeter (LS)
Look behind (RS) ||| Achter je kijken (RS)
Focus / Special (LS+RS) ||| Focus / Speciaal (LS+RS)
Pause / Menu (Start) ||| Pauze / Menu (Start)
Camera / View (Back) ||| Camera / Weergave (Back)
D-pad Up (Phone) ||| D-pad Omhoog (Telefoon)
Shoot fallback (RT) ||| Schieten alternatief (RT)
Aim fallback (LT) ||| Richten alternatief (LT)
Driving handbrake (A) ||| Handrem bij rijden (A)
Mouse -> Right stick ||| Muis -> Rechter stick
Walk (hold) ||| Lopen (ingedrukt houden)
Horn (in vehicle) ||| Toeter (in voertuig)
Radio / vehicle menu (in vehicle) ||| Radio / voertuigmenu (in voertuig)
Headlights (in vehicle) ||| Koplampen (in voertuig)
Puzzle drag: left stick (hold) ||| Puzzel slepen: linker stick (ingedrukt houden)
Puzzle drag: right stick (R icon) ||| Puzzel slepen: rechter stick (R-pictogram)
Aircraft: throttle up / climb ||| Vliegtuig: gas erbij / klimmen
Aircraft: throttle down / descend ||| Vliegtuig: gas eraf / dalen
Aircraft: yaw left (X) ||| Vliegtuig: gieren links (X)
Aircraft: yaw right (B) ||| Vliegtuig: gieren rechts (B)
Aircraft: pitch forward (nose down) ||| Vliegtuig: kantelen vooruit (neus omlaag)
Aircraft: pitch back (nose up) ||| Vliegtuig: kantelen achteruit (neus omhoog)
Aircraft: roll left ||| Vliegtuig: rollen links
Aircraft: roll right ||| Vliegtuig: rollen rechts
Aircraft: fire (RB) ||| Vliegtuig: vuren (RB)
Aircraft: landing gear (L3) ||| Vliegtuig: landingsgestel (L3)
Additional melee key (X) ||| Extra toets nabijgevecht (X)
Confirm (A) ||| Bevestigen (A)
Cancel (B) ||| Annuleren (B)
Pause (Start) ||| Pauze (Start)
Map (Start) ||| Kaart (Start)
Unknown controls profile. ||| Onbekend besturingsprofiel.
This action accepts one key or mouse button. ||| Deze actie accepteert één toets of muisknop.
Bindings changed on disk. Reopen the settings and try again. ||| Toetsbindingen zijn op schijf gewijzigd. Open de instellingen opnieuw en probeer het opnieuw.
Enter a recognized key, record a key or mouse button, or enter none. ||| Voer een herkende toets in, neem een toets of muisknop op, of voer geen in.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| Wijzigt het NVIDIA-stuurprofiel voor larp.exe. Windows vraagt om beheerderstoegang wanneer je een wijziging toepast.
Reading NVIDIA driver profile... ||| NVIDIA-stuurprofiel wordt gelezen...
Current: {0} MiB ||| Huidig: {0} MiB
Current: driver default (512 MiB) ||| Huidig: standaard van stuurprogramma (512 MiB)
Could not start LarpCity. ||| Kon LarpCity niet starten.
Choose the folder for FoxHound ||| Kies de map voor FoxHound
Choose the folder with your game files and victory.exe ||| Kies de map met je spelbestanden en victory.exe
Choose the new folder ||| Kies de nieuwe map
{0} already exists in that folder. Remove it or pick another folder. ||| {0} bestaat al in die map. Verwijder het of kies een andere map.
Choose the new folder for FoxHound ||| Kies de nieuwe map voor FoxHound
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| Sluit LarpCity om besturing hier op te slaan, of wijzig ze in het F10-menu van het spel.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| De geïnstalleerde LarpCity-versie is gewijzigd. Open de instellingen opnieuw voordat je toetsbindingen opslaat.
Controls profile ||| Besturingsprofiel
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| Classic PC en Modern PC passen voorinstellingen toe. Een gewijzigde toetsbinding opslaan schakelt over naar Aangepast en behoudt de andere bindingen.
Enable mouse and keyboard ||| Muis en toetsenbord inschakelen
Mouse sensitivity ||| Muisgevoeligheid
Invert mouse Y axis ||| Y-as van muis omkeren
Invert mouse wheel ||| Muiswiel omkeren
Auto-center the camera when driving ||| Camera automatisch centreren bij rijden
Keyboard driving ||| Rijden met toetsenbord
Walking speed ||| Loopsnelheid
Left-click melee ||| Nabijgevecht met linkermuisklik
Aim-down-sights sensitivity ||| Gevoeligheid richten
Stick drag range ||| Slepenbereik stick
Mouse flight controls ||| Muisbesturing vliegen
The control changed on disk. Reopen settings. ||| De besturing is op schijf gewijzigd. Open de instellingen opnieuw.
Used when Input mode is Auto. ||| Wordt gebruikt wanneer invoermodus Automatisch is.
Enter {0} from {1} to {2}. ||| Voer {0} in van {1} tot {2}.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| Elke vermelde toets of muisknop activeert deze actie. Scheid alternatieven met komma's.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} Voer geen in om te wissen.
Replace ||| Vervangen
Record ||| Opnemen
Record a new binding. ||| Neem een nieuwe binding op.
Add key ||| Toets toevoegen
Keep the current bindings and record another. ||| Behoud de huidige bindingen en neem een andere op.
Revert edit ||| Bewerking ongedaan maken
Restore this binding’s last saved keys. ||| Herstel de laatst opgeslagen toetsen van deze binding.
Unsaved binding discarded. ||| Niet-opgeslagen binding verworpen.
Press a key or mouse button. Esc cancels. ||| Druk op een toets of muisknop. Esc annuleert.
Press input… ||| Druk op invoer…
HDR10 output ||| HDR10-uitvoer
Load mods ||| Mods laden
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| Laadt alle DLL's in de modmap van Darner bij de volgende start van het spel. Bewaar in die map alleen mods die je vertrouwt.
Coming soon ||| Komt binnenkort
Runtime ||| Runtime
Default (the game's saved setting) ||| Standaard (de opgeslagen instelling van het spel)
•  Vodka (Inside of Launch page) ||| •  Vodka (binnen de Launch-pagina)
•  Larpcity in Larp-CNF ||| •  Larpcity in Larp-CNF
•  Original CNF in Larp-CNF ||| •  Original CNF in Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD in Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  De UI wordt volledig veranderd en naar een modernere UI verplaatst.
•  Larp-dilih and Gimzzy runners will be added. ||| •  Runners Larp-dilih en Gimzzy worden toegevoegd.
Vodka Save folder ||| Save-map van Vodka
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. De titel-ID verschilt per computer, dus de launcher zoekt die voor je op. De map kan hier niet worden gewijzigd.
Show Runners Name: OFF ||| Runnernaam tonen: UIT
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png is niet gevonden in de spelmap.
Vodka (Inside of Launch page) ||| Vodka (binnen de Launch-pagina)
Larpcity in Larp-CNF ||| Larpcity in Larp-CNF
Original CNF in Larp-CNF ||| Original CNF in Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD in Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| De UI wordt volledig veranderd en naar een modernere UI verplaatst.
Larp-dilih and Gimzzy runners will be added. ||| Runners Larp-dilih en Gimzzy worden toegevoegd.
Error fix ||| Foutoplossing
Română ||| Română
Install Experimental ||| Experimenteel installeren
The latest commit of the development branch. May be unstable. ||| De nieuwste commit van de ontwikkeltak. Kan instabiel zijn.
Vodka's data folder (not set) ||| Datamap van Vodka (niet ingesteld)
{0}: no saves folder found. ||| {0}: geen save-map gevonden.
{0} has not changed since the last backup. ||| {0} is niet gewijzigd sinds de laatste back-up.
{0} is being written by the game. The next check tries again. ||| {0} wordt door het spel geschreven. De volgende controle probeert het opnieuw.
{0}: the saves folder is empty. ||| {0}: de save-map is leeg.
Backed up {0}: {1}, {2}. ||| Back-up gemaakt van {0}: {1}, {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| Back-up gemaakt van {0}: {1}, {2}. De oudste back-up heeft plaats gemaakt.
Backed up {0}. ||| Back-up gemaakt van {0}.
Backed up {0}. The oldest backup made room. ||| Back-up gemaakt van {0}. De oudste back-up heeft plaats gemaakt.
{0} is already backed up ({1}). ||| Er is al een back-up van {0} ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| Alle {n0} plekken zijn vergrendeld. Ontgrendel of verwijder een back-up om plaats te maken.
No saves found yet. ||| Nog geen saves gevonden.
{0}: automatic backup failed: {1} ||| {0}: automatische back-up mislukt: {1}
A backup is running. Try again in a moment. ||| Er loopt een back-up. Probeer het zo opnieuw.
{0} (launcher started): {1} ||| {0} (launcher gestart): {1}
{0} (game closed): {1} ||| {0} (spel gesloten): {1}
{0} (turned on): {1} ||| {0} (ingeschakeld): {1}
{0} (every {n1} min): {2} ||| {0} (elke {n1} min): {2}
Automatic backup ||| Automatische back-up
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| Zoekt in elke runner naar de beste save (de meeste verhaalvoortgang, of de nieuwste: zie Beste save) en bewaart die in een van {n0} back-upplekken. Wordt uitgevoerd bij het starten van de launcher, om de paar minuten en nadat een spel is gesloten. Een ongewijzigde save wordt niet twee keer geback-upt; als de plekken vol zijn, maakt de oudste niet-vergrendelde back-up plaats.
Automatic backup: ON ||| Automatische back-up: AAN
Automatic backup: OFF ||| Automatische back-up: UIT
Most progress, then newest ||| Meeste voortgang, daarna nieuwste
Newest, then most progress ||| Nieuwste, daarna meeste voortgang
Only on start and after a game ||| Alleen bij start en na een spel
Every {n0} minutes ||| Elke {n0} minuten
Best save ||| Beste save
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Nog geen saves gevonden. Start een runner en sla het spel één keer op, of voeg hieronder een map toe.
Best save now: {0} · {1} · {2} · saved {3} ||| Beste save nu: {0} · {1} · {2} · opgeslagen {3}
Back up best save now ||| Beste save nu back-uppen
Backing up {0}... ||| Back-up maken van {0}...
Open backups folder ||| Back-upmap openen
Last check: {0} ||| Laatste controle: {0}
Add folder ||| Map toevoegen
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Voeg een save-map toe die de launcher niet kent, bijv. een kopie op een andere schijf
Saves found ||| Gevonden saves
No saves folder yet: {0}. ||| Nog geen save-map: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Een runner maakt zijn save-map (data\TITLE_ID\saves) de eerste keer dat hij draait.
Added folder ||| Map toegevoegd
Could not read: {0} ||| Kon niet lezen: {0}
No saves folder found in {0} ||| Geen save-map gevonden in {0}
No save slots in this folder yet. ||| Nog geen save-plekken in deze map.
Last: {0} · {n1} save slot ||| Laatste: {0} · {n1} save-plek
Last: {0} · {n1} save slots ||| Laatste: {0} · {n1} save-plekken
untitled ||| naamloos
Restore ||| Herstellen
Unlock ||| Ontgrendelen
Lock ||| Vergrendelen
Manual ||| Handmatig
Locked ||| Vergrendeld
Put this save back into a runner's saves folder ||| Zet deze save terug in de save-map van een runner
Locked: this backup is kept when the slots fill up. ||| Vergrendeld: deze back-up wordt bewaard wanneer de plekken vol raken.
Unlocked: this backup can make room for newer ones. ||| Ontgrendeld: deze back-up kan plaatsmaken voor nieuwere.
Let the rotation delete this backup when the slots are full ||| Laat de rotatie deze back-up verwijderen wanneer de plekken vol zijn
Keep this backup: the rotation never deletes a locked backup ||| Bewaar deze back-up: de rotatie verwijdert nooit een vergrendelde back-up
Empty slot ||| Lege plek
Untitled save ||| Naamloze save
Saved in game {0} · backed up {1} · {2} ||| Opgeslagen in spel {0} · back-up gemaakt {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| Opgeslagen in spel {0} · back-up gemaakt {1} · {2} · Voor herstel
backed up {0} · {1} ||| back-up gemaakt {0} · {1}
backed up {0} · {1} · Before restore ||| back-up gemaakt {0} · {1} · Voor herstel
Delete the backup "{0}" from {1}? This cannot be undone. ||| De back-up “{0}” uit {1} verwijderen? Dit kan niet ongedaan worden gemaakt.
Deleting... ||| Verwijderen...
Deleted the backup from {0}. ||| De back-up uit {0} is verwijderd.
Restore this save into {0}? ||| Deze save herstellen in {0}?
Restoring into {0}... ||| Herstellen in {0}...
Before restore ||| Voor herstel
Restored "{0}" into {1}. {2} ||| “{0}” hersteld in {1}. {2}
Restore "{0}" into: ||| “{0}” herstellen in:
{0}  (where it came from) ||| {0}  (waar het vandaan kwam)
Added "{0}" to {n1} Steam account(s). ||| “{0}” toegevoegd aan {n1} Steam-account(s).
Updated "{0}" in {n1} Steam account(s). ||| “{0}” bijgewerkt in {n1} Steam-account(s).
Set the game first: its folder and game.exe. ||| Stel eerst het spel in: de map en game.exe.
Installed: version unknown. ||| Geïnstalleerd: versie onbekend.
Installed: version unknown. Up to date. ||| Geïnstalleerd: versie onbekend. Up-to-date.
Installed: {0}. Up to date. ||| Geïnstalleerd: {0}. Up-to-date.
Installed: version unknown. Newer version {0} is out: press Install. ||| Geïnstalleerd: versie onbekend. Nieuwere versie {0} is uit: klik op Installeren.
Installed: {0}. Newer version {1} is out: press Install. ||| Geïnstalleerd: {0}. Nieuwere versie {1} is uit: klik op Installeren.
Not installed. ||| Niet geïnstalleerd.
Not installed. Latest version: {0}. ||| Niet geïnstalleerd. Nieuwste versie: {0}.
Could not open truekeys.ini: {0} ||| Kon truekeys.ini niet openen: {0}
Done. ||| Klaar.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| bindings.ini van VODKA is niet gevonden, dus de toetsenbordmodus van VODKA kon niet worden uitgeschakeld. Start VODKA één keer en installeer Truekeys daarna opnieuw.
Could not change VODKA's bindings.ini: {0} ||| Kon bindings.ini van VODKA niet wijzigen: {0}
truekeys-installer.exe did not start. ||| truekeys-installer.exe is niet gestart.
Graphics (settings.ini) ||| Grafisch (settings.ini)
Draw distance ||| Zichtafstand
Crowd density ||| Menigtedichtheid
Traffic density ||| Verkeersdichtheid
Install Kerosene ||| Kerosene installeren
Could not start the Kerosene script: {0} ||| Kon het Kerosene-script niet starten: {0}
Kerosene log ||| Kerosene-logboek
Could not start the Kerosene script. ||| Kon het Kerosene-script niet starten.
Finished. ||| Voltooid.
Downloading the newest Kerosene... ||| Nieuwste Kerosene wordt gedownload...
Could not download Kerosene: {0} ||| Kon Kerosene niet downloaden: {0}
Running the Kerosene installer... ||| Kerosene-installatieprogramma wordt uitgevoerd...
Delete Kerosene ||| Kerosene verwijderen
Remove Kerosene from {n0} mods folder(s)? ||| Kerosene uit {n0} modmap(pen) verwijderen?
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Kerosene.asi, ViceHook.dll en de larp-loader (xinput1_4.dll) worden verwijderd.
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| De Kerosene-map (instellingen, bladwijzers, outfits) blijft behouden.
Removing Kerosene... ||| Kerosene wordt verwijderd...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| {n0} bestand(en) verwijderd. De Kerosene-map (instellingen, bladwijzers, outfits) is behouden.
Could not remove: ||| Kon niet verwijderen:
Close the game and try again. ||| Sluit het spel en probeer het opnieuw.
Removed. ||| Verwijderd.
Some files could not be removed. ||| Sommige bestanden konden niet worden verwijderd.
Running the Kerosene updater... ||| Kerosene-updater wordt uitgevoerd...
Install Menyoo DX12 ||| Menyoo DX12 installeren
1   Trainer (solo mod menu) ||| 1   Trainer (mod-menu voor alleen spelen)
2   Online Co-Op (shared world) ||| 2   Online Co-Op (gedeelde wereld)
3   Both (Trainer + Online Co-Op) ||| 3   Beide (Trainer + Online Co-Op)
Install mode ||| Installatiemodus
Could not start the Menyoo installer: {0} ||| Kon het Menyoo-installatieprogramma niet starten: {0}
Menyoo DX12 log ||| Menyoo DX12-logboek
Could not start the installer. ||| Kon het installatieprogramma niet starten.
Downloading the newest Menyoo DX12... ||| Nieuwste Menyoo DX12 wordt gedownload...
Could not download Menyoo DX12: {0} ||| Kon Menyoo DX12 niet downloaden: {0}
Running the Menyoo installer... ||| Menyoo-installatieprogramma wordt uitgevoerd...
Update Menyoo DX12 ||| Menyoo DX12 bijwerken
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 is voor geen enkele runner geïnstalleerd. Gebruik eerst Installeren.
Running the Menyoo updater... ||| Menyoo-updater wordt uitgevoerd...
Delete Menyoo DX12 ||| Menyoo DX12 verwijderen
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 is voor geen enkele runner geïnstalleerd.
Remove Menyoo DX12 from {0}? ||| Menyoo DX12 uit {0} verwijderen?
Running the Menyoo uninstaller... ||| Menyoo-verwijderprogramma wordt uitgevoerd...
Preparing the Menyoo package... ||| Menyoo-pakket wordt voorbereid...
Opening the Co-Op firewall rule... ||| Firewallregel voor Co-Op wordt geopend...
Could not read the Custom Radio with Vise Mod release page: {0} ||| Kon de releasepagina van Custom Radio with Vise Mod niet lezen: {0}
Could not open the music folder: {0} ||| Kon de muziekmap niet openen: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| Custom Radio with Vise Mod verwijderen uit: {0}? Je muziek en instellingen blijven behouden. VISE blijft geïnstalleerd. Sluit eerst het spel.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| Kon het Custom Radio with Vise Mod-installatieprogramma niet ophalen om het te verwijderen: {0}
Remove Custom Radio with Vise Mod ||| Custom Radio with Vise Mod verwijderen
Running the Custom Radio with Vise Mod uninstaller... ||| Custom Radio with Vise Mod-verwijderprogramma wordt uitgevoerd...
Could not read the Custom Radio with Vise Mod releases: {0} ||| Kon de releases van Custom Radio with Vise Mod niet lezen: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| Geen Custom Radio with Vise Mod-release met {0} gevonden.
Could not download Custom Radio with Vise Mod: {0} ||| Kon Custom Radio with Vise Mod niet downloaden: {0}
Running the Custom Radio with Vise Mod installer... ||| Custom Radio with Vise Mod-installatieprogramma wordt uitgevoerd...
Could not start the Custom Radio with Vise Mod installer: {0} ||| Kon het Custom Radio with Vise Mod-installatieprogramma niet starten: {0}
Custom Radio with Vise Mod log ||| Custom Radio with Vise Mod-logboek
Not installed. Click Install. ||| Niet geïnstalleerd. Klik op Installeren.
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| Geïnstalleerd: {0}. Download eerst de Direct3D Agility SDK in Runtime, tot die tijd blijft Spelen uit.
Installed: {0}. Set the Game Executable in Settings. ||| Geïnstalleerd: {0}. Stel het spel-executable in bij Instellingen.
unknown ||| onbekend
No stable release was found. ||| Geen stabiele release gevonden.
No version was picked. ||| Er is geen versie gekozen.
Select MiniXS version ||| Selecteer MiniXS-versie
Up to date: {0} is the newest stable release. ||| Up-to-date: {0} is de nieuwste stabiele release.
Up to date: {0} is the newest release, pre-releases included. ||| Up-to-date: {0} is de nieuwste release, inclusief pre-releases.
New stable release: {0} -> {1}. Use Install to update. ||| Nieuwe stabiele release: {0} -> {1}. Gebruik Installeren om bij te werken.
New release: {0} -> {1}. Use Install to update. ||| Nieuwe release: {0} -> {1}. Gebruik Installeren om bij te werken.
Wait until MiniXS has finished. ||| Wacht tot MiniXS klaar is.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| Kies de map voor MiniXS (er wordt een minixs-map in aangemaakt)
Could not move the MiniXS folder: {0} ||| Kon de MiniXS-map niet verplaatsen: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| De bron van Vodka is niet gedownload. Kies eerst Stabiel installeren in het menu Installatiebron van Vodka.
Download all ||| Alles downloaden
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| Maakt het NVIDIA-stuurprofiel “Larp (shader-heap)” aan. Voer het één keer uit vanuit een beheerdersconsole.
NV-Profile did not start: {0} ||| NV-Profile is niet gestart: {0}
MiniXS runtime ||| MiniXS-runtime
Could not read the SumoNoir Achievements release page: {0} ||| Kon de releasepagina van SumoNoir Achievements niet lezen: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| Achievements.dll verwijderen uit: {0}? Andere mods blijven ongemoeid. Je voortgang en instellingen blijven behouden.
Could not read the SumoNoir Achievements releases: {0} ||| Kon de releases van SumoNoir Achievements niet lezen: {0}
Could not install SumoNoir Achievements: {0} ||| Kon SumoNoir Achievements niet installeren: {0}
Save Backup ||| Save-back-up
Resolution and the game's graphics settings. ||| Resolutie en de grafische instellingen van het spel.
Install Release ▾ ||| Release installeren ▾
Choose a release ||| Kies een release
Vodka - Nvidia Only ||| Vodka - alleen Nvidia
Only for Nvidia ||| Alleen voor Nvidia
Experimental: Native PC renderer ||| Experimenteel: native pc-renderer
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| Vereist Vodka Continued 1.1.2 of nieuwer. HDR, Ray Reconstruction, FSR, XeSS en mods werken er nog niet mee, en op sommige kaarten crasht het. Voor de start wordt een reservekopie van je saves gemaakt.
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| Trainer- en Online Co-Op-menu voor DirectX 12-runners. Bij installeren wordt gevraagd voor welke runner het is.
Custom Radio with Vise Mod ||| Custom Radio with Vise Mod
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| Voegt je eigen zender toe aan het radiowiel: lokale muziek, YouTube, Plex of Spotify. Installeren voert het installatieprogramma van de maker uit voor elke gekozen runner (VISE wordt ook geïnstalleerd als het ontbreekt). Verwijderen behoudt je muziek, instellingen en VISE.
Downloads the newest Achievements.dll. ||| Downloadt de nieuwste Achievements.dll.
Find my game ||| Mijn spel zoeken
Show game name in Steam: OFF ||| Spelnaam tonen in Steam: UIT
Show game name in Steam: ON ||| Spelnaam tonen in Steam: AAN
Game name shown in Steam ||| Spelnaam getoond in Steam
Add your runner to steam ||| Je runner aan Steam toevoegen
Back up saves ||| Saves back-uppen
Keyboard controls ||| Toetsenbordbediening
Runner folder ||| Runnermap
Saves folder ||| Save-map
Stop game ||| Spel stoppen
Use the rest of the launcher ||| De rest van de launcher gebruiken
Game running ||| Spel draait
Live log ||| Live logboek
While you play ||| Tijdens het spelen
Type here to answer a question from the runner, then press Enter. ||| Typ hier om een vraag van de runner te beantwoorden en druk op Enter.
Stopping… ||| Stoppen…
Return to game screen ||| Terug naar spelscherm
The game is not waiting for any input. ||| Het spel wacht niet op invoer.
Total play time ||| Totale speeltijd
That folder does not exist yet. ||| Die map bestaat nog niet.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| Tip: druk in het spel op F1 voor het eigen menu van het spel. Hier gewijzigde instellingen gelden bij de volgende start van het spel.
Stop the running game before starting another one. ||| Stop het draaiende spel voordat je een ander start.
This game was already running, so its live log and input are not available here. ||| Dit spel draaide al, dus het live logboek en de invoer zijn hier niet beschikbaar.
Could not stop the game. Close it from the game itself or Task Manager. ||| Kon het spel niet stoppen. Sluit het via het spel zelf of via Taakbeheer.
Back up your progress, install saves and open the save folders. ||| Maak een back-up van je voortgang, installeer saves en open de save-mappen.
Trainers, menus and add-ons for your runners. ||| Trainers, menu's en add-ons voor je runners.
Trainer ||| Trainer
About ||| Over
Trainer and co-op menu ||| Trainer- en co-op-menu
Radio ||| Radio
Gameplay ||| Gameplay
The version you have, and when the launcher looks for a new one. ||| De versie die je hebt, en wanneer de launcher naar een nieuwe zoekt.
Where your copy of the game is. Every runner reads it from here. ||| Waar je kopie van het spel staat. Elke runner leest het vanaf hier.
Your own runners, their addresses and their launch options. ||| Je eigen runners, hun adressen en hun startopties.
What the launcher keeps on this PC, and how to free space. ||| Wat de launcher op deze pc bewaart en hoe je ruimte vrijmaakt.
Add the launcher to your Steam library. ||| Voeg de launcher toe aan je Steam-bibliotheek.
Language, size and how the launcher behaves. ||| Taal, grootte en gedrag van de launcher.
Now playing ||| Nu aan het spelen
Back to launcher ||| Terug naar launcher
This session ||| Deze sessie
Started ||| Gestart
Last save backup ||| Laatste save-back-up
Shortcuts ||| Snelkoppelingen
Session details ||| Sessiedetails
Play time by runner ||| Speeltijd per runner
Open game screen ||| Spelscherm openen
Play is locked until this game is closed. ||| Spelen is vergrendeld totdat dit spel is gesloten.
Version ||| Versie
None yet ||| Nog geen
Backup history ||| Back-upgeschiedenis
No backups yet ||| Nog geen back-ups
The first one appears here after a runner has saved the game. ||| De eerste verschijnt hier nadat een runner het spel heeft opgeslagen.
Best save now ||| Beste save nu
Copy path ||| Pad kopiëren
Copied ||| Gekopieerd
Installed: release {0} ||| Geïnstalleerd: release {0}
Keeps your best save in {0} backup slots. ||| Bewaart je beste save in {0} back-upplekken.
{0} of {1} ||| {0} van {1}
Check ||| Controleren
Back up ||| Back-up maken
Modmee Character Editor ||| Modmee Character Editor
Character editor ||| Karaktereditor
Downloads the newest release. ||| Downloadt de nieuwste release.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Werkt alleen met de VISE-mod. Als VISE niet is geïnstalleerd, werkt het niet.
Edit your character in the game. Install asks which runner it is for. ||| Bewerk je personage in het spel. Bij installeren wordt gevraagd voor welke runner het is.
Latest release: {0} ||| Nieuwste release: {0}
Could not read latest version. ||| Kon de nieuwste versie niet lezen.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Geïnstalleerd: release {0} ({1}). Werk bij naar een nieuwere release of kies een andere.
Continue ||| Doorgaan
Which runner is Modmee Character Editor for? ||| Voor welke runner is Modmee Character Editor?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Werkt mogelijk niet voor alle runners. Bekend om te werken op Vodka, Larpcity en Original Larp.
Fetching latest release... ||| Nieuwste release ophalen...
No zip asset found in latest release. ||| Geen zip-bestand gevonden in de nieuwste release.
Fetching releases... ||| Releases ophalen...
No releases found. ||| Geen releases gevonden.
Installing... ||| Installeren...
Ultimate Edition and Vice City Pack added in your game. ||| Ultimate Edition en Vice City Pack toegevoegd aan je spel.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Voegt de store-id's van Ultimate Edition en Vice City Pack toe aan de startopties van Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Uitgeschakeld terwijl VarIable Weather Everywhere voor Vodka is geïnstalleerd (pagina Mods).
Skip intro ||| Intro overslaan
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| Het spelbeeld verschijnt hier na de Quick Play-installatie.
Runner default ||| Standaard van runner
F10 streaming budget (MB) ||| F10-streamingbudget (MB)
ready ||| klaar
Downloading... ||| Downloaden...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Kies een release. De commit wordt gedownload en gebouwd. Pre-releases zijn inbegrepen.
Install Source ▾ ||| Installatiebron ▾
Update Source ▾ ||| Updatebron ▾
Gimzzy - Based from Larp ||| Gimzzy - gebaseerd op Larp
Resolution the game starts with ||| Resolutie waarmee het spel start
Truekeys-Only for ||| Alleen Truekeys voor
Update Release ▾ ||| Release bijwerken ▾
(pre-release) ||| (pre-release)
New release available ||| Nieuwe release beschikbaar
Move folder… ||| Map verplaatsen…
Move… ||| Verplaatsen…
Open saves folder ||| Save-map openen
Use the launcher's own folder ||| De eigen map van de launcher gebruiken
Open saves and mods folder ||| Save- en modmap openen
Use another saves folder… ||| Andere save-map gebruiken…
Move saves, cache and mods… ||| Saves, cache en mods verplaatsen…
Reset saves folder ||| Save-map resetten
Using your copy ||| Je kopie wordt gebruikt
Your copy is no longer there ||| Je kopie is er niet meer
Installed in ||| Geïnstalleerd in
Source downloaded, not built ||| Bron gedownload, niet gebouwd
Already have it? ||| Heb je het al?
Use the copy on your PC instead of downloading it again. ||| Gebruik de kopie op je pc in plaats van hem opnieuw te downloaden.
Find it for me ||| Zoek het voor mij
Open ||| Openen
Manage ||| Beheren
Use a different copy… ||| Andere kopie gebruiken…
Search this PC… ||| Deze pc doorzoeken…
Stop using this copy ||| Deze kopie niet meer gebruiken
Searching your drives… ||| Je schijven worden doorzocht…
In use ||| In gebruik
Use this ||| Gebruik deze
Searching ||| Zoeken
Best ||| Beste
Take this folder off the list. Nothing is deleted. ||| Haal deze map van de lijst. Er wordt niets verwijderd.
Choose a saves folder, a runner's data folder, or the runner folder ||| Kies een save-map, de datamap van een runner of de runnermap
Open release page ||| Releasepagina openen
Available ||| Beschikbaar
All ||| Alles
Security ||| Beveiliging
Improved ||| Verbeterd
Changed ||| Gewijzigd
Refactored ||| Herstructureerd
Fixed ||| Opgelost
Removed ||| Verwijderd
This page is outside the launcher and opens in your web browser: ||| Deze pagina staat buiten de launcher en wordt geopend in je webbrowser:
Open it? ||| Openen?
Open in browser ||| Openen in browser
Unverified download ||| Niet-geverifieerde download
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Dat .exe is een 32-bit programma, niet het spel. Selecteer in Instellingen game_scarlett_master.exe in de spelmap.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Game Exe is de launcher of een runner, niet het spel. Selecteer in Instellingen het eigen .exe van het spel (meestal game_scarlett_master.exe).
The runner does not recognise this game file ||| De runner herkent dit spelbestand niet
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| Stel in Instellingen Game Exe in op game_scarlett_master.exe uit je eigen spelkopie. Een gepatchte of gemodde exe, een andere spelversie of het eigen exe van de launcher werkt niet. Als het het juiste bestand is, werk dan de bron van de runner bij en bouw hem opnieuw.
The game ran on the wrong graphics card or out of video memory ||| Het spel draaide op de verkeerde videokaart of met te weinig videogeheugen
Replacement shaders are missing ||| Vervangende shaders ontbreken
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| De bestanden van de runner zijn incompleet. Installeer hem opnieuw of bouw hem opnieuw, en bewaar de shader-replace-map naast zijn exe.
This graphics card or driver is not supported ||| Deze videokaart of dit stuurprogramma wordt niet ondersteund
The Direct3D runtime is too old ||| De Direct3D-runtime is te oud
The graphics driver reset (device removed) ||| Het grafische stuurprogramma is gereset (apparaat verwijderd)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: verhoog de shader-heap van het stuurprogramma (Vodka: Runtime, daarna NVIDIA-profiel; LarpCity: Game Settings, Shader Heap). Gebruik Series S bij kaarten met 12 GB of minder, werk het grafische stuurprogramma bij en verwijder overklokken en undervolts.
The AMD graphics driver crashed ||| Het AMD-grafische stuurprogramma is gecrasht
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| Werk het AMD-stuurprogramma en de runner bij, verwijder daarna de shader-cache van de runner (Instellingen, Opslag) en start opnieuw.
The game crashed (access violation) ||| Het spel is gecrasht (toegangsschending)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Werk de runner bij, schakel mods uit, verwijder CPU- en grafische overklokken en probeer Series S. Blijft het gebeuren, stuur dan de crashes.log van de runner naar het project van de runner.
This processor is missing an instruction the runner uses ||| Deze processor mist een instructie die de runner gebruikt
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| De cpu heeft AVX2 nodig. Als je de runner zelf hebt gebouwd, wis dan elke RUSTFLAGS target-cpu=native-instelling en bouw hem opnieuw.
Installed {0} to {1}. ||| {0} geïnstalleerd in {1}.
Removed from {0}. ||| Verwijderd uit {0}.
No {0} in {1}. ||| Geen {0} in {1}.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| VarIable Weather Everywhere uit {0} verwijderen? De instellingen in VarIableWeather.ini worden ook verwijderd.
New Setup: {0} ||| Nieuwe setup: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Runner: {0}. Controleer op Update en speel daarna Series S of Series X.
Install latest release ({0}) ||| Nieuwste release installeren ({0})
Reinstall latest release ({0}) ||| Nieuwste release opnieuw installeren ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| Release {0} is geïnstalleerd, maar Launch Game start de build uit de bron. Installeer een release om hem weer te gebruiken.
Choose a {0} release to download: ||| Kies een {0}-release om te downloaden:
{n0} of {n1} ||| {n0} van {n1}
{n0} of {n1} components ||| {n0} van {n1} onderdelen
Use Pre-Settings ||| Voorinstellingen gebruiken
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| Stelt de runtimebestanden, Ultimate Edition, startopties en spelinstellingen in voor een AMD- of NVIDIA-kaart.
Launch Options ||| Startopties
The newest release whose tag starts with v. ||| De nieuwste release waarvan de tag begint met v.
Pick any release whose tag starts with v, from the list. ||| Kies uit de lijst een release waarvan de tag begint met v.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| Het F10-menu van het spel: beeld, upscaling, latentie, ray tracing en de rest.
Hide this notice ||| Deze melding verbergen
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| Automatisch gevonden: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. De map kan hier niet worden gewijzigd.
Larp More Better Save folder ||| Save-map van Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| Installeert worldsmith.dll in de runners die je kiest: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp en Larp-AMD. Original CNF is niet inbegrepen. Let op: voor Vodka en Vodka-RDNA laadt de mod alleen als het spel wordt gestart vanuit AmericasLauncher.
Trading mod ||| Handelsmod
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| Dit gedeelte Over legt uit wat Leonida Exchange is en wat de knoppen doen. Het is een handelsmod voor het spel; Installeren voegt hem toe aan de runner die je kiest, Bijwerken zet geïnstalleerde kopieën om naar de nieuwste release en Verwijderen haalt hem weer weg. GitHub opent de projectpagina met de broncode, releasenotities en bugmeldingen, zodat je kunt lezen wat de mod wijzigt voordat je hem installeert.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Installeert Leonida Exchange 1.1.0 (VISE 0.6.0) in de runner die je kiest. Vereist spelbuild 1.0.2.1. De compatibiliteitslijst van de maker bevat VIctory - Bogdy niet, dus daar is het niet getest. Sluit het spel voordat je installeert of verwijdert.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Verwijderen verwijdert alleen de bestanden die de launcher heeft geïnstalleerd en herstelt de bestanden die zijn vervangen. Je saves en LeonidaExchange.history blijven behouden.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys werkt niet in sommige missies en kan voorkomen dat je ze voltooit. Modmakers werken aan deze problemen.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo kan ten onrechte een viruswaarschuwing geven. Kun je het niet downloaden, probeer dan een andere mod. Modmakers werken aan dit probleem.
Add a mod: a zip, a .dll or a .asi ||| Een mod toevoegen: een zip, een .dll of een .asi
VIctory - Bogdy Mods Folder ||| Modmap van VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| Een zip behoudt zijn eigen indeling: een modmap erin gaat hier, al het andere gaat naast victory-amd.exe. Een .dll gaat hier, een .asi gaat naast het spel. De datamap wordt nooit door een mod geschreven.
Launcher settings ||| Launcherinstellingen
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| De versie die je hebt, wanneer de launcher naar een nieuwe zoekt, waar het spel staat en de startopties van elke runner.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| Wanneer aan, opent de launcher elke keer op volledig scherm. Zet dit uit om hem in een normaal venster te openen.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (op een controller: houd ingedrukt
, then press ||| , en druk daarna op
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . Bij installeren wordt gevraagd in welke runners het moet komen. Alleen runners die al zijn geïnstalleerd kunnen worden gekozen. Het installatieprogramma is de eigen Install-VISE.cmd van VISE, uit de nieuwste VISE-release, en het behoudt je vise.ini en instellingen.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; als F7 botst met een andere mod, wijzig dan open_key in menyooStuff\menyooConfig.ini.
Americas Launcher ||| Americas Launcher
Build commit ||| Build-commit
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| Karaktereditor: wijzig het uiterlijk van je personage in het spel, zoals lichaam, gezicht en outfit. Bij installeren wordt gevraagd voor welke runner het is. Open de editor in het spel met
Checks whether a newer release is available. ||| Controleert of er een nieuwere release beschikbaar is.
Console ||| CONSOLE
Copy ||| Kopiëren
D-pad Right ||| D-pad rechts
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Verwijderen verwijdert VISE-bestanden uit de runners. Mods die VISE gebruiken (Custom Radio, Leonida Exchange, Ober Driver, Portwatch-mods) werken niet meer totdat VISE opnieuw is geïnstalleerd.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| Gebruik dit niet samen met een andere toetsenbord- en muismod (bijvoorbeeld Truekeys). Ze wijzigen dezelfde bediening en lopen met elkaar in de weg.
Download the runtime files next to the game exe. ||| Download de runtimebestanden naast het exe-bestand van het spel.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| Schakel voor Darner mods in wanneer daarom wordt gevraagd tijdens de installatie. Je kunt Mods laden ook wijzigen onder Game Settings → Other settings → Tools.
Français ||| Français
Galego ||| Galego
Game Extension ||| Game-extensie
PC Specific and Fixes ||| Pc-specifiek en fixes
Game folder ||| Spelmap
Game settings ||| Spelinstellingen
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| GPS-routering in het spel en zoom van de minimap
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene is een gameplaymod die een in-game menu met gameplaytools toevoegt aan de runners die het ondersteunt. Bij installeren wordt gevraagd voor welke runner het is, en Bijwerken zet geïnstalleerde kopieën om naar de nieuwste release. Open het menu in het spel met
Keybind settings ||| Toetsbindingen-instellingen
LMB ||| LMB
Larp Based ||| Gebaseerd op Larp
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| Modmap van Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| Start met Series S of Series X, haal de runtimebestanden op, installeer of werk bij.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange is een handelsmod voor het spel. Installeren voegt hem toe aan de runner die je kiest, Bijwerken zet geïnstalleerde kopieën om naar de nieuwste release en Verwijderen haalt hem weer weg. GitHub opent de projectpagina met de broncode, releasenotities en bugmeldingen.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| Mods voor VIctory en de larp-runners
Native keyboard and mouse ||| Native toetsenbord en muis
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| Native toetsenbord en muis voor het spel. Toetsen en muisknoppen gaan naar de eigen acties van het spel, zodat elke actie een eigen toets kan hebben, de aanwijzingen op het scherm die toets tonen en de muis de camera 1:1 draait. Ook: sturen met de muis in voertuigen, een aanraakscherm-telefoon die je met de muis aantikt, en muisminigames zoals de sportschool, poolen en vissen.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver is een VISE-script. Vise Mod moet eerst in de runner zijn geïnstalleerd.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver is een ritjesbaan via de telefoon. Start een dienst in de Ober Driver-app, accepteer of weiger ritaanbiedingen met een ophaalpunt en bestemming, en rijd ritten met bijna elk voertuig. Passagiers wachten buiten of komen uit de deur, vinden hun weg naar je auto en reageren op hoe je rijdt. Betaling en fooien gaan naar je BuckMe-account of contant, en statistieken worden per save bijgehouden. Installeren kopieert de scripts naar elke runner die je kiest. Controleren op updates vergelijkt met de nieuwste release, en Verwijderen verwijdert alleen de Ober Driver-bestanden.
Open settings ||| Instellingen openen
Open the Larp More Better GitHub page in your browser. ||| Open de GitHub-pagina van Larp More Better in je browser.
Other Runners ||| Andere runners
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart voegt een winkel toe aan de verhaalmodus van VODKA. De telefoon-app verkoopt auto's, huizen, bedrijven, boten en meubels uit de Pandakea-catalogus. Open de telefoon in het spel om te bekijken en te kopen. Het werkt offline, alleen in de verhaalmodus. Installeren kopieert de mod naar Vodka. De eerste installatie downloadt het volledige pakket; latere installaties en updates downloaden alleen de DLL.
Phone Apps ||| Telefoon-apps
Pick a release from the list. ||| Kies een release uit de lijst.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| Druk op
Remove JF PC Native Controls ||| JF PC Native Controls verwijderen
Remove Ober Driver from the runners ||| Ober Driver uit de runners verwijderen
Remove VISE from the runners ||| VISE uit de runners verwijderen
Remove the ViceX files (only the ones ViceX added) ||| De ViceX-bestanden verwijderen (alleen die ViceX heeft toegevoegd)
Remove x3GPS.dll (only the copy the launcher made) ||| x3GPS.dll verwijderen (alleen de kopie die de launcher heeft gemaakt)
Ride-hailing job ||| Ritjesbaan
Runner ||| RUNNER
Shop mod ||| Winkelmod
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| De grafische opties van het spel (resolutie, framerate, upscaler en meer).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| De modmap van Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Wordt getoond zodra Larp More Better is geïnstalleerd. De map kan hier niet worden gewijzigd.
The newest release. ||| De nieuwste release.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| Trainer- en Online Co-Op-menu voor DirectX 12-runners. Voertuigen en personages oproepen, speler- en wereldopties wijzigen en samen online spelen in co-op-sessies. Bij installeren wordt gevraagd voor welke runner het is. Open het in het spel met
Trainer menu and script loader ||| Trainermenu en scriptlader
Trainers ||| Trainers
Update now ||| Nu bijwerken
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| Versie: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX is een gratis trainer voor de verhaalmodus van GTA VI: 438 opties in 12 talen, zonder telemetrie. Druk
in the game to open the menu. ||| in het spel om het menu te openen.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod is de scriptuitbreiding waarop het trainermenu, Luau-scripts en veel mods draaien. Open het trainermenu in het spel met
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI voegt een trainermenu toe dat je in het spel opent, met opties die je tijdens het spelen aanzet. Installeren downloadt worldsmith.dll en kopieert het naar elke runner die je kiest. Alleen geïnstalleerde runners worden aangeboden. Start het spel opnieuw en druk daarna op
for Darner, and ||| voor Darner, en
for ReVIctory. ||| voor ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| voor Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy en Original CNF,
opens and closes its menu. Works on game build 1.0.2.1 only. ||| opent en sluit het menu. Werkt alleen op spelbuild 1.0.2.1.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| tijdens het spelen om het toetsenmenu te openen. Klik op een toets en druk daarna op de nieuwe. Toetsbindingen-instellingen opent native-bindings.ini, waar de toetsen worden bewaard.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS verbetert de GPS in het spel. De route kiest verstandige wegen, ook eenrichtingswegen, en gaat naar de betere kant van de pin. Het plant op basis van de kortste afstand in plaats van de snelste, en laat je de zoom van de minimap instellen. Toets:
Add JF PC Native Controls to which runner? ||| JF PC Native Controls aan welke runner toevoegen?
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| Voegt de store-id's van Ultimate Edition en Vice City Pack toe aan de startopties (
Auto Save cannot replace a shared saves folder. ||| Auto Save kan geen gedeelde save-map vervangen.
Automatic backup: ||| Automatische back-up:
CNF-Larp was copied to ||| CNF-Larp is gekopieerd naar
Check failed: ||| Controle mislukt:
Check the Custom Runner URL and source folder ||| Controleer de URL van de aangepaste runner en de bronmap
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| Vergelijkt de nieuwste VIctory - Bogdy-release met de geïnstalleerde. Er wordt niets gedownload.
Choose a VIctory - Bogdy mod ||| Kies een VIctory - Bogdy-mod
Choose a VIctory - Bogdy release to install: ||| Kies een VIctory - Bogdy-release om te installeren:
Choose a release to install. ||| Kies een release om te installeren.
Choose a release: ||| Kies een release:
Choose the saves folder ||| Kies de save-map
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| Kies je videokaart. De runtimebestanden, startopties en spelinstellingen worden daarvoor ingesteld.
Close any running game and wait for save or folder operations to finish before restoring. ||| Sluit elk draaiend spel en wacht tot save- of mapbewerkingen klaar zijn voordat je herstelt.
Close any running game and wait for save or folder operations to finish first. ||| Sluit eerst elk draaiend spel en wacht tot save- of mapbewerkingen klaar zijn.
Close the game first, then install JF PC Native Controls. ||| Sluit eerst het spel en installeer daarna JF PC Native Controls.
Close the game first, then install PandaMart. ||| Sluit eerst het spel en installeer daarna PandaMart.
Close the game first, then remove JF PC Native Controls. ||| Sluit eerst het spel en verwijder daarna JF PC Native Controls.
Close the game first, then remove PandaMart. ||| Sluit eerst het spel en verwijder daarna PandaMart.
Cool Start failed: ||| Cool Start mislukt:
Could not check for updates. See the log. ||| Kon niet op updates controleren. Zie het logboek.
Could not check the release page: ||| Kon de releasepagina niet controleren:
Could not delete darner.exe: ||| Kon darner.exe niet verwijderen:
Could not delete everything about ReVIctory: ||| Kon niet alles over ReVIctory verwijderen:
Could not delete everything about darner: ||| Kon niet alles over Darner verwijderen:
Could not delete everything: ||| Kon niet alles verwijderen:
Could not delete victory.exe: ||| Kon victory.exe niet verwijderen:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Kon de datamap van Vodka niet bepalen. Controleer LARP_DATA_DIR in de startopties.
Could not download Custom Radio with Vise Mod: ||| Kon Custom Radio with Vise Mod niet downloaden:
Could not download Kerosene: ||| Kon Kerosene niet downloaden:
Could not download Menyoo DX12: ||| Kon Menyoo DX12 niet downloaden:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Kon de datamap van Vodka niet vinden. Controleer LARP_DATA_DIR in de startopties.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| Kon het Custom Radio with Vise Mod-installatieprogramma niet ophalen om het te verwijderen:
Could not install SumoNoir Achievements: ||| Kon SumoNoir Achievements niet installeren:
Could not install World Smith Trainer VI: ||| Kon World Smith Trainer VI niet installeren:
Could not load the other releases from the release page: ||| Kon de andere releases niet laden van de releasepagina:
Could not load the saves list: ||| Kon de lijst met saves niet laden:
Could not move CNF-Larp: ||| Kon CNF-Larp niet verplaatsen:
Could not move everything: ||| Kon niet alles verplaatsen:
Could not move the MiniXS folder: ||| Kon de MiniXS-map niet verplaatsen:
Could not move the Vodka folder: ||| Kon de Vodka-map niet verplaatsen:
Could not move the file: ||| Kon het bestand niet verplaatsen:
Could not open browser: ||| Kon browser niet openen:
Could not open native-bindings.ini: ||| Kon native-bindings.ini niet openen:
Could not open the file: ||| Kon het bestand niet openen:
Could not open the folder: ||| Kon de map niet openen:
Could not open the music folder: ||| Kon de muziekmap niet openen:
Could not open truekeys.ini: ||| Kon truekeys.ini niet openen:
Could not read local saves: ||| Kon lokale saves niet lezen:
Could not read settings: ||| Kon instellingen niet lezen:
Could not read the Custom Radio with Vise Mod release page: ||| Kon de releasepagina van Custom Radio with Vise Mod niet lezen:
Could not read the Custom Radio with Vise Mod releases: ||| Kon de releases van Custom Radio with Vise Mod niet lezen:
Could not read the Ober Driver release page: ||| Kon de releasepagina van Ober Driver niet lezen:
Could not read the SumoNoir Achievements release page: ||| Kon de releasepagina van SumoNoir Achievements niet lezen:
Could not read the SumoNoir Achievements releases: ||| Kon de releases van SumoNoir Achievements niet lezen:
Could not read the VISE release page: ||| Kon de releasepagina van VISE niet lezen:
Could not read the World Smith Trainer VI release page: ||| Kon de releasepagina van World Smith Trainer VI niet lezen:
Could not read the World Smith Trainer VI releases: ||| Kon de releases van World Smith Trainer VI niet lezen:
Could not rename the folder to CNF-Larp: ||| Kon de map niet hernoemen naar CNF-Larp:
Could not start darner.exe: ||| Kon darner.exe niet starten:
Could not start the Custom Radio with Vise Mod installer: ||| Kon het Custom Radio with Vise Mod-installatieprogramma niet starten:
Could not start the Kerosene script: ||| Kon het Kerosene-script niet starten:
Could not start the Menyoo installer: ||| Kon het Menyoo-installatieprogramma niet starten:
Delete Achievements.dll from: ||| Achievements.dll verwijderen uit:
Delete everything in the mods folder of ||| Alles in de modmap van verwijderen
Delete failed: ||| Verwijderen mislukt:
Delete worldsmith.dll from: ||| worldsmith.dll verwijderen uit:
Download ||| Downloaden
Download the newest Stable or Experimental source and build it. ||| Download de nieuwste stabiele of experimentele bron en bouw die.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| Download de runtimebestanden voor Larp More Better. “Alles downloaden” zet elk bestand in zijn bin-map, naast larp.exe.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| Downloadt de nieuwste VIctory - Bogdy-release en pakt die uit in
ERROR: ||| FOUT:
Failed to delete FoxHound: ||| Kon FoxHound niet verwijderen:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| Alleen bij de eerste start: Vodka-RDNA compileert shaders op je AMD-kaart. Dit kan ongeveer 10 tot 25 minuten duren en laden is traag, dus sluit het niet af.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub gaf geen SHA-256-digest voor deze PandaMart-download, dus die kan niet worden gecontroleerd. Toch installeren?
Input: ||| Invoer:
Install " ||| Installeer "
Install Larp More Better first. ||| Installeer eerst Larp More Better.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| Installeer VISE in de runners die je kiest. Runners die niet zijn geïnstalleerd kunnen niet worden gekozen.
Install VIctory - Bogdy first (Install / Update). ||| Installeer eerst VIctory - Bogdy (Installeren / Bijwerken).
Install ViceX ||| ViceX installeren
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| Installeer eerst Vodka. PandaMart gaat in de modmap naast vodka.exe.
Install cancelled because a game, backup, or folder operation started while downloading. ||| Installatie geannuleerd omdat tijdens het downloaden een spel, back-up of mapbewerking is gestart.
Install cancelled. ||| Installatie geannuleerd.
Install did not finish. Check the log. ||| Installatie is niet voltooid. Controleer het logboek.
Install failed: ||| Installeren mislukt:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| Installeer het Ober Driver-script in de runners die je kiest. Runners zonder VISE 0.9.0 of nieuwer kunnen niet worden gekozen.
Install x3GPS ||| x3GPS installeren
Installed (manual install). ||| Geïnstalleerd (handmatige installatie).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| Leonida Exchange kon niet worden geïnstalleerd:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| Werkt mogelijk niet voor alle runners. Bekend om te werken op Vodka, Larpcity, Larp More Better en Original Larp.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile is niet gestart:
NVIDIA driver profile ||| NVIDIA-stuurprofiel
NVIDIA profile command timed out. ||| De NVIDIA-profielopdracht is verlopen.
NVIDIA profile query timed out. ||| De opvraag van het NVIDIA-profiel is verlopen.
NVIDIA profile… ||| NVIDIA-profiel…
NVIDIA shader heap unavailable. ||| NVIDIA shader-heap niet beschikbaar.
New Setup: MiniXS ||| Nieuwe setup: MiniXS
No Custom Radio with Vise Mod release with ||| Geen Custom Radio with Vise Mod-release met
No ViceX release with a vX.Y.Z tag was found. ||| Geen ViceX-release met een vX.Y.Z-tag gevonden.
No release with a zip was found on the release page. ||| Geen release met een zip gevonden op de releasepagina.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| Geen enkele runner heeft VISE 0.9.0 of nieuwer geïnstalleerd. Installeer eerst VISE (Vise Mod-kaart).
No saves folder yet: ||| Nog geen save-map:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| Nog geen ondersteunde runner geïnstalleerd. Installeer eerst Vodka, Vodka-RDNA, Larpcity, Larp More Better of VIctory - Bogdy.
No supported runner was found on this computer. ||| Geen ondersteunde runner gevonden op deze computer.
No verified saves folder is available for the selected runners. ||| Er is geen geverifieerde save-map beschikbaar voor de geselecteerde runners.
No x3GPS release with a vX.Y.Z tag was found. ||| Geen x3GPS-release met een vX.Y.Z-tag gevonden.
Not saved: ||| Niet opgeslagen:
Other mods in these runners still use VISE: ||| Andere mods in deze runners gebruiken nog VISE:
Output: ||| Uitvoer:
Pre-Settings did not finish: ||| Voorinstellingen zijn niet voltooid:
PresentMon ||| PresentMon
Re-Save failed: ||| Opnieuw opslaan mislukt:
Re-Saved: ||| Opnieuw opgeslagen:
Remove Leonida Exchange from: ||| Leonida Exchange verwijderen uit:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| PandaMart uit de modmap van VODKA verwijderen? De DLL en catalogus worden verwijderd. pandamart.ini (je instellingen) en je saves blijven behouden.
Removed the ViceX files. ||| De ViceX-bestanden zijn verwijderd.
Removed x3GPS. ||| x3GPS verwijderd.
Restore " ||| Herstellen "
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| Selecteren
Select Modmee Version ||| Modmee-versie selecteren
Select Version - VIctory - Bogdy ||| Versie selecteren - VIctory - Bogdy
Select version ||| Versie kiezen
Set your Game Folder in the launcher settings first. ||| Stel eerst je spelmap in via de launcherinstellingen.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| Voorinstellingen worden ingesteld. NVIDIA-profiel wordt toegepast…
Setting up Pre-Settings. Downloading: ||| Voorinstellingen worden ingesteld. Downloaden:
Setting up Pre-Settings. Writing launch options… ||| Voorinstellingen worden ingesteld. Startopties worden geschreven…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| Installatie voltooid. Start het spel één keer: de grafische instellingen worden geschreven zodra het spel het instellingenbestand aanmaakt.
Setup complete. You can start the game now. ||| Installatie voltooid. Je kunt het spel nu starten.
Shader Replace ||| Shader Replace
Skipped ||| Overgeslagen
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| Er draait nog iets voor deze runner. Wacht tot het klaar is, of stop het spel op de pagina.
That runner no longer has a saves folder. ||| Die runner heeft geen save-map meer.
The Vodka folder was moved to: ||| De Vodka-map is verplaatst naar:
The game's settings file is not there yet. Run Configure and start the game once. ||| Het instellingenbestand van het spel is er nog niet. Voer Configure uit en start het spel één keer.
The previous shared saves were kept at ||| De vorige gedeelde saves zijn bewaard in
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| Het downloaden van de runtime is niet voltooid. Er is verder niets gewijzigd. Controleer het logboek en probeer het opnieuw.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| Dezelfde keuzes als het F10-menu van het spel. Wijzigingen worden meteen opgeslagen; het spel leest ze bij het starten.
The save folder is gone. Start the game once, then press Refresh. ||| De save-map is weg. Start het spel één keer en druk daarna op Vernieuwen.
The settings file could not be read: ||| Het instellingenbestand kon niet worden gelezen:
The update is ready. It installs when the running install or game has finished. ||| De update is klaar. Hij wordt geïnstalleerd zodra de lopende installatie of het spel klaar is.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Deze JF PC Native Controls-release heeft geen SHA-256-lijst, dus de download kan niet worden gecontroleerd. Toch installeren?
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| Voorinstellingen gebruiken -
Use Pre-Settings for AMD ||| Voorinstellingen gebruiken voor AMD
Use Pre-Settings for Nvidia ||| Voorinstellingen gebruiken voor Nvidia
VISE was not removed, because its installer could not be downloaded: ||| VISE is niet verwijderd, omdat het installatieprogramma niet kon worden gedownload:
ViceX is not installed for any runner. ||| ViceX is voor geen enkele runner geïnstalleerd.
Vodka now uses ||| Vodka gebruikt nu
Wait until LMB has finished. ||| Wacht tot LMB klaar is.
Which runner is ViceX for? ||| Voor welke runner is ViceX?
Which runner is x3GPS for? ||| Voor welke runner is x3GPS?
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe moet worden gedownload naar de map waar je spelbestanden en het exe-bestand van het spel staan
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini wordt de eerste keer aangemaakt wanneer het spel met de mod start. Start het spel één keer, sluit het af en druk daarna opnieuw hierop.
x3GPS is not installed for any runner. ||| x3GPS is voor geen enkele runner geïnstalleerd.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| Werkt met: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| Werkt met: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| Werkt met: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| Werkt met: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Werkt met: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| Werkt met: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| Werkt met: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| Werkt met: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Installeren voegt het toe aan elk van deze die geïnstalleerd is. Bij Larpcity, Larp More Better en VIctory - Bogdy wordt de env.ini gewijzigd; je eigen env.ini wordt bewaard als env-old.ini en teruggezet door Verwijderen.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Werkt met: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Werkt met: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| Werkt met: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: geen geïnstalleerde runner gevonden om bij te werken.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| Omdat Vodka niet meer met builds werkt, zijn je mods verwijderd. Download de mods opnieuw via de Mods-pagina.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| Meteen het spel in, zonder iets in te drukken
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| Slaat de twee keer drukken over waar het spel op wacht voordat het start: het startscherm ACCOUNT PICKER / PLAYER en de melding "Controller Disconnected" die erna zou komen. Het spel gaat meteen van het compileren van shaders naar het laden van je laatste opgeslagen spel.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| Er wordt geen invoer verstuurd of nagebootst: de mod voert de eigen code van het spel uit waar een druk toe leidt. Toetsenbord, muis of controller werken daarna zoals altijd.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Werkt met: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Hij verandert de eigen code van het spel in het geheugen, dus de runner maakt niet uit. Installeren vraagt welke hem krijgt en kopieert larp_skip_player_inputs.dll naar de map mods ervan. Alleen spelversie 1.0.2.1: bij elke andere versie verandert de mod niets.
Open log ||| Logboek openen
Remove Skip Player Inputs ||| Skip Player Inputs verwijderen
Add Skip Player Inputs to which runner? ||| Skip Player Inputs aan welke runner toevoegen?
Close the game first, then install Skip Player Inputs. ||| Sluit eerst het spel en installeer dan Skip Player Inputs.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Deze versie van Skip Player Inputs heeft geen SHA-256-lijst, dus de download kan niet worden gecontroleerd. Toch installeren?
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0} is geïnstalleerd in {1}. De volgende start gaat meteen het spel in.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| De mod schrijft zijn logboek de eerste keer dat het spel ermee start. Start het spel één keer en druk hier dan opnieuw.
Could not open the log: {0} ||| Kon het logboek niet openen: {0}
Close the game first, then remove Skip Player Inputs. ||| Sluit eerst het spel en verwijder dan Skip Player Inputs.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| Skip Player Inputs verwijderen? De DLL wordt verwijderd uit elke runner die hem heeft. Bij de volgende start is het startscherm terug.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| Geen versie van Skip Player Inputs met larp_skip_player_inputs.dll gevonden.
Get DLSS Runtime ||| DLSS-runtime ophalen
Get FSR Runtime ||| FSR-runtime ophalen
Get SDL3 (Controller Support) ||| SDL3 ophalen (controllerondersteuning)
Downloading SDL3... ||| SDL3 downloaden...
SDL3.dll is in the Darner folder. ||| SDL3.dll staat in de Darner-map.
SDL3 download failed. See the log. ||| Downloaden van SDL3 mislukt. Zie het logboek.
Download the DLSS, FSR and SDL3 files Darner can use. ||| Download de DLSS-, FSR- en SDL3-bestanden die Darner kan gebruiken.
Graphics card ||| Videokaart
Move Runner folder to another location ||| Runnermap naar een andere locatie verplaatsen
Check updates for all mods ||| Alle mods op updates controleren
Update all mods ||| Alle mods bijwerken
Another mod is being installed or checked. Wait for it to finish. ||| Er wordt al een andere mod geïnstalleerd of gecontroleerd. Wacht tot dit klaar is.
Close the game first, then update the mods. ||| Sluit eerst het spel en werk dan de mods bij.
Checking {0}... ||| {0} controleren...
Updating {0}... ||| {0} bijwerken...
Updates available: ||| Updates beschikbaar:
Updated: ||| Bijgewerkt:
Could not check or update: ||| Controleren of bijwerken mislukt:
All installed mods are up to date. ||| Alle geïnstalleerde mods zijn bijgewerkt.
Music in the game's radio ||| Muziek op de radio in het spel
""";
}
