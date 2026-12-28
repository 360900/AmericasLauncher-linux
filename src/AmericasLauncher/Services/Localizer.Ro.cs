// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Romanian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string RoData = """
Actions ||| Acțiuni
Updates ||| Actualizări
Check for all updates ||| Caută toate actualizările
Checks installed runners in this list ||| Verifică versiunile instalate din această listă
No installed runners ||| Nicio versiune instalată
Not checked ||| Neverificate
- New Update available ||| - Este disponibilă o actualizare nouă
Minimize ||| Minimizează
Maximize / Restore ||| Maximizează / Restabilește
Close ||| Închide
Github Page ||| Pagina GitHub
Home ||| Acasă
Launch ||| Lansare
Save ||| Salvare
Mods ||| Moduri
Port Status ||| Starea portului
Runners ||| Runnere
Settings ||| Setări
Language ||| Limba
A new launcher update is available ||| Este disponibilă o nouă actualizare a launcherului
Questions & Requests? ||| Întrebări și solicitări?
Click here ||| Faceți clic aici
Rename this runner ||| Redenumește acest runner
Launch options for this runner ||| Opțiuni de lansare pentru acest runner
Runner Status ||| Starea runnerului
Please select a runner ||| Vă rugăm să selectați un runner
Runner Settings ||| Setările runnerului
GPU: Off ||| Placă video: Dezactivată
Console: OFF ||| Consolă: DEZACTIVATĂ
Console: N/A ||| Consolă: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Alegeți placa grafică (AMD, Nvidia sau Dezactivată). Când este Dezactivată, setările recomandate sunt dezactivate.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Faceți clic pentru a comuta între Xbox Series X, Xbox Series S și DEZACTIVAT pentru acest runner.
↻  Update Source ||| ↻  Actualizează sursa
Download or update the runner's source with git. Nothing is built or run. ||| Descarcă sau actualizează sursa runnerului cu git. Nimic nu este compilat sau rulat.
Install / Update ||| Instalează / Actualizează
⚙  Build ||| ⚙  Compilează
Build the source that is already downloaded. The source is not updated. ||| Compilează sursa deja descărcată. Sursa nu este actualizată.
▶  Launch Game ||| ▶  Lansează jocul
Ultrawide (native) ||| Ultralat (nativ)
Start maximized ||| Pornește cu fereastra maximizată
Emulator version: - ||| Versiunea emulatorului: -
Emulator version: not installed ||| Versiunea emulatorului: neinstalat
Emulator version: unknown ||| Versiunea emulatorului: necunoscută
Emulator version: {0} ||| Versiunea emulatorului: {0}
Source: {0} · not built yet ||| Sursa: {0} · încă necompilată
Source: {0} · built: {1} ||| Sursa: {0} · compilată: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Folderul jocului și fișierul exe al jocului nu sunt selectate. Selectați-le în Setări.
Send ||| Trimite
Git is unavailable ||| Git nu este disponibil
Downloaded, not built ||| Descărcat, necompilat
Not installed ||| Neinstalat
Checking for updates... ||| Se verifică actualizările...
Source newer than build ||| Sursa este mai nouă decât compilarea
Up to date ||| La zi
New update available ||| Este disponibilă o actualizare nouă
Could not check for updates ||| Nu s-au putut verifica actualizările
Best with Both ||| Cel mai bun cu ambele
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| Un singur runner pentru ambii producători. Are sus un buton AMD | NVIDIA: îți găsește placa și deschide ediția potrivită.
Best with Nvidia ||| Cel mai bun cu Nvidia
Best with Unknown ||| Cel mai bun cu necunoscut
Custom GitHub Repository ||| Depozit GitHub personalizat
Green: Runner is installed and up to date. ||| Verde: runnerul este instalat și la zi.
Red: Runner repository was deleted or is no longer working. ||| Roșu: depozitul runnerului a fost șters sau nu mai funcționează.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Galben: există o sursă nouă (Actualizează sursa) sau a fost descărcat, dar nu este compilat încă (Compilează).
Yellow: Runner is installed, but an update is available. ||| Galben: runnerul este instalat, dar este disponibilă o actualizare.
Black: Runner is not built yet. ||| Negru: runnerul nu este compilat încă.
Black: Runner is not installed yet. ||| Negru: runnerul nu este instalat încă.
Welcome to Americas Launcher ||| Bun venit la Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instalați un runner, alegeți setările și lansați propria copie a jocului. Launcherul este gratuit și va rămâne mereu gratuit.
Quick Play ||| Quick Play
Start setup ||| Începe configurarea
Check Update ||| Verifică actualizarea
Build ||| Compilează
Play ||| Joacă
Update ||| Actualizează
Quick Play settings ||| Setările Quick Play
Change Settings ||| Modifică setările
New Setup ||| Configurare nouă
Delete Setup ||| Șterge configurarea
Planned / Future Updates ||| Actualizări planificate / viitoare
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Vor fi adăugate treptat și alte limbi ale launcherului (engleză, rusă, spaniolă, franceză, turcă, poloneză, portugheză și chineză simplificată sunt deja disponibile).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Va fi adăugat runnerul Kelvaroq. Acesta este încă dezvoltat de propriul dezvoltator și va fi adăugat aici după publicare.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Vor fi acceptate actualizările runnerelor, iar launcherul va fi menținut la zi cu acestea.
Release Notes ||| Note de lansare
Record run ||| Înregistrează
Frame count ||| Număr de cadre
Slowest {0} · FPS ||| Cele mai lente {0} · FPS
Measure performance ||| Măsoară performanța
Use the same route and settings. FPS is based on PresentMon intervals. ||| Folosește același traseu și aceleași setări. FPS se calculează pe baza intervalelor PresentMon.
Import CSV ||| Importă CSV
Copy report ||| Copiază raportul
Export JSON ||| Exportă JSON
Clear results ||| Șterge rezultatele
Average FPS ||| FPS mediu
Duration (s) ||| Durată (s)
Swap chains ||| Lanțuri de schimb
Start a game or import a PresentMon CSV. ||| Pornește un joc sau importă un CSV PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Rulezi această consolă PresentMon? Captura începe după 5 secunde.
Reports include measurements only. ||| Rapoartele includ doar măsurătorile.
Capture failed. Check the game and PresentMon. ||| Captura a eșuat. Verifică jocul și PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Alege un CSV pentru un singur proces cu MsBetweenPresents.
Report copied. ||| Raport copiat.
Copy or save log ||| Copiază sau salvează jurnalul
Copy log ||| Copiază jurnalul
Save log ||| Salvează jurnalul
Log copied. ||| Jurnal copiat.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Căile uzuale sunt ascunse. Elimină orice alte date personale înainte de distribuire.
Vodka in Larp Based ||| Vodka în Larp Based
Gimzzy in Larp Based ||| Gimzzy în Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Jocul nu necesită toate componentele de rulare. Descarcă doar ce îți trebuie.
Buy me a coffee ||| Offer-mi o cafea
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. „Verifică actualizarea”, apoi „Compilează”, apoi „Joacă”.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configurați o singură dată: alegeți un runner și setările lui. După aceea rămân doar „Verifică actualizarea”, „Compilează” și „Joacă”.
Darner has nothing to build: Update downloads darner.exe. ||| Darner nu are nimic de compilat: „Actualizează” descarcă darner.exe.
Setup saved. Press Check Update. ||| Configurarea a fost salvată. Apăsați „Verifică actualizarea”.
Checking... ||| Se verifică...
darner.exe is not downloaded yet. Press Update. ||| darner.exe nu este încă descărcat. Apăsați „Actualizează”.
A new release is available ({0}). Press Update. ||| Este disponibilă o versiune nouă ({0}). Apăsați „Actualizează”.
A new release is available. Press Update. ||| Este disponibilă o versiune nouă. Apăsați „Actualizează”.
Up to date. ||| La zi.
Not installed yet. Press Update to download it, then Build. ||| Încă neinstalat. Apăsați „Actualizează” pentru a-l descărca, apoi „Compilează”.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Acest runner personalizat nu are încă un URL GitHub. Folosiți roata dințată > „Modifică setările”.
Could not read the latest release. ||| Nu s-a putut citi ultima versiune.
Could not check (offline or git missing). ||| Nu s-a putut verifica (fără conexiune sau git lipsă).
Could not check: {0} ||| Nu s-a putut verifica: {0}
Rename runner ||| Redenumește runnerul
Name for this Custom Runner: ||| Numele acestui runner personalizat:
OK ||| OK
Cancel ||| Anulează
Next ||| Înainte
1. Choose the runner for Quick Play: ||| 1. Alegeți runnerul pentru Quick Play:
Darner: DLSS settings ||| Darner: setări DLSS
{0}: Custom Runner settings ||| {0}: setările runnerului personalizat
{0}: Recommended settings & Launch options ||| {0}: setări recomandate și opțiuni de lansare
Save and finish setup ||| Salvează și finalizează configurarea
Save and close ||| Salvează și închide
Enter the GitHub URL of this Custom Runner first. ||| Introduceți mai întâi URL-ul GitHub al acestui runner personalizat.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Ștergeți configurarea Quick Play? Runnerele instalate și setările lor vor fi păstrate.
Start a new setup? It replaces the current one. ||| Începeți o configurare nouă? Aceasta o va înlocui pe cea curentă.
  by TrustNo1-Coder |||   de TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Anterior Nvidia - VIctory: redenumit în Darner, dar funcționează la fel. Cel mai bun cu Nvidia. „Instalează” descarcă cel mai nou darner.exe din versiunile Darner de pe git.gtahub.st; „Joacă cu Framegen” îl pornește și afișează jurnalul de mai jos.
1. Get the runner ||| 1. Obțineți runnerul
Install ▾ ||| Instalează ▾
Install last ||| Instalează ultima versiune
Install old ||| Instalează o versiune veche
Downloads the newest darner.exe. ||| Descarcă cel mai nou darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| „Instalează ultima versiune” descarcă cel mai nou darner.exe. „Instalează o versiune veche” vă permite să alegeți o versiune anterioară. Ambele întreabă unde să salvați fișierul.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Alegeți o versiune anterioară a darner.exe, pentru cazul în care cea mai nouă nu funcționează.
Install an older version ||| Instalează o versiune mai veche
Choose a release of darner.exe to download: ||| Alegeți o versiune de darner.exe de descărcat:
Loading releases... ||| Se încarcă versiunile...
Could not load the releases: {0} ||| Nu s-au putut încărca versiunile: {0}
No releases with a darner.exe were found. ||| Nu s-au găsit versiuni cu darner.exe.
{0}  (installed) ||| {0}  (instalat)
Check for Updates ||| Caută actualizări
Checks whether the runner has a newer release. ||| Verifică dacă runnerul are o versiune mai nouă.
2. Play ||| 2. Joacă
Play with Framegen ||| Joacă cu Framegen
Starts the downloaded darner.exe. ||| Pornește darner.exe descărcat.
Stop ||| Oprește
3. DLSS settings ||| 3. Setări DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Aceleași setări ca în meniul F1 al jocului, salvate în darner-settings.txt (se modifică doar acestea; restul fișierului rămâne neschimbat). Se aplică la următoarea pornire.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Pentru a modifica aceste setări, instalați runnerul Darner și rulați jocul o dată. Fișierul de setări se creează automat la pornire.
Frame generation ||| Generarea de cadre
FRAME GEN TYPE ||| TIP GENERARE CADRE
FRAME RATE CAP ||| LIMITĂ RATĂ DE CADRE
CONSOLE ||| CONSOLĂ
SERIES X PICTURE ||| IMAGINE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGINE SERIES S (stabilește modul DLSS)
DLSS MODEL ||| MODEL DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod, care nu face parte din acest proiect: generarea de cadre DLSS pe plăcile RTX 20 și 30.
FPS at the top ||| FPS în partea de sus
Shows the frame rate at the top of the picture. ||| Afișează rata de cadre în partea de sus a imaginii.
Stats panel (F3) ||| Panoul de statistici (F3)
The stats panel in the game. ||| Panoul de statistici din joc.
Fullscreen (no border) ||| Ecran complet (fără margine)
Mouse capture ||| Captură mouse
Mouse and keyboard ||| Mouse și tastatură
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Se joacă cu mouse-ul și tastatura (tastele se schimbă în joc din F1 > KEY BINDINGS).
Keybinds ||| Asocieri de taste
Preload shaders (next start only) ||| Preîncarcă shaderele (doar la următoarea pornire)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Creează toate shaderele înainte de pornirea jocului: durează, poate mult. Se face o singură dată, la următoarea „Joacă cu Framegen”.
Other settings ||| Alte setări
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Restul meniului F1 al jocului: ajustări ale imaginii, comenzi și comutatoare de performanță. Se salvează cu același buton „Salvează”.
Save settings ||| Salvează setările
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Sfat: odată ajuns în joc, apăsați F1 pentru a deschide meniul propriu de setări al jocului (DLSS, generarea de cadre, limita ratei de cadre etc.).
Log ||| Jurnal
Installed: {0} (release {1}) ||| Instalat: {0} (versiunea {1})
Installed: {0} ||| Instalat: {0}
Not installed yet. Click Install. ||| Încă neinstalat. Faceți clic pe „Instalează”.
Downloading darner.exe... ||| Se descarcă darner.exe...
Downloading darner.exe... {n0}% ||| Se descarcă darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Se descarcă darner.exe... {n0} MB
Install failed: {0} ||| Instalarea a eșuat: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Ultima versiune: {0}. Versiunea instalată este necunoscută: faceți clic pe „Instalează” pentru a actualiza.
Up to date (release {0}). ||| La zi (versiunea {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Este disponibilă o actualizare ({0} -> {1}). Faceți clic pe „Instalează” pentru a actualiza.
Could not check (offline?). ||| Nu s-a putut verifica (fără conexiune?).
Loaded from {0} ||| Încărcat din {0}
Saved. Applies at the next start of darner.exe. ||| Salvat. Se aplică la următoarea pornire a darner.exe.
Could not save: {0} ||| Nu s-a putut salva: {0}
Choose the folder with your game files and exe ||| Alegeți folderul cu fișierele jocului și exe-ul
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe trebuie descărcat în folderul unde se află fișierele jocului și exe-ul jocului (folderul care conține game_scarlett_master.exe).
Next, choose that folder. ||| Apoi, alegeți acest folder.
Mouse and keyboard defaults (Darner) ||| Valorile implicite pentru mouse și tastatură (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activați „Mouse și tastatură” și salvați. În joc, apăsați F1 > Key bindings (mouse and keyboard) pentru a schimba tastele. Acestea se salvează în bindings.ini din {0}.
Sensitivity ||| Sensibilitate
Move up ||| Deplasare înainte
Move down ||| Deplasare înapoi
Move left ||| Deplasare la stânga
Move right ||| Deplasare la dreapta
Right trigger (RT) ||| Trăgaci dreapta (RT)
Left trigger (LT) ||| Trăgaci stânga (LT)
Left bumper (LB) ||| Buton lateral stânga (LB)
Right bumper (RB) ||| Buton lateral dreapta (RB)
Left stick click (LS) ||| Apăsare joystick stânga (LS)
Right stick click (RS) ||| Apăsare joystick dreapta (RS)
Menu ||| Meniu
View ||| Vizualizare
D-pad up ||| Cruce sus
D-pad down ||| Cruce jos
D-pad left ||| Cruce stânga
D-pad right ||| Cruce dreapta
Data is fetched live from  ||| Datele sunt preluate în timp real de la 
Loading... ||| Se încarcă...
Refresh ||| Reîmprospătează
Overall progress · closest effort to playable ||| Progres general · cea mai apropiată de jucabilitate
Top 3 avg: --% ||| Media top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media top 3: {0}% · Atins: {1}
Story progress ||| Progresul poveștii
Rendering ||| Randare
Performance ||| Performanță
Stability ||| Stabilitate
What changed ||| Ce s-a schimbat
Click any runner to open its GitHub repository in your browser. ||| Faceți clic pe orice runner pentru a deschide depozitul său GitHub în browser.
Open GitHub ↗ ||| Deschide GitHub ↗
Standalone program. Opens its GitHub repository. ||| Program independent. Deschide depozitul său GitHub.
Report a test ||| Raportează un test
Failed to load: {0} ||| Nu s-a putut încărca: {0}
All Victory-based runners support this page. ||| Toate runnerele bazate pe Victory acceptă această pagină.
Save folder ||| Folderul de salvări
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Open save folder ||| Deschide folderul de salvări
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Încă nu există un folder de salvări. Instalați runnerul Darner și rulați jocul o dată; folderul se creează automat.
Only works with the Darner based runner. ||| Funcționează doar cu runnerul bazat pe Darner.
Mods folder ||| Folderul de moduri
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Launcherul îl creează dacă lipsește. Runnerul încarcă toate fișierele .dll din el la următoarea pornire. Folderul nu poate fi modificat aici.
Open mods folder ||| Deschide folderul de moduri
No mods are installed. ||| Nu este instalat niciun mod.
Installed in the mods folder: {0} ||| Instalate în folderul de moduri: {0}
The mods folder could not be created: {0} ||| Nu s-a putut crea folderul de moduri: {0}
Open folder ||| Deschide folderul
Could not open the folder: {0} ||| Nu s-a putut deschide folderul: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Configurați folderul jocului, calea către executabil, stocarea și actualizările launcherului.
Auto Update: OFF ||| Actualizare automată: DEZACTIVATĂ
Auto Update: ON ||| Actualizare automată: ACTIVATĂ
Discord RPC: OFF ||| Discord RPC: DEZACTIVAT
Discord RPC: ON ||| Discord RPC: ACTIVAT
Show Build: OFF ||| Afișează compilarea: DEZACTIVAT
Show Build: ON ||| Afișează compilarea: ACTIVAT
Current version ||| Versiunea curentă
Current version: v{0} ||| Versiunea curentă: v{0}
Update Now ||| Actualizează acum
Game Folder ||| Folderul jocului
Select Game Folder ||| Selectează folderul jocului
Game Executable ||| Executabilul jocului
Select Game Exe ||| Selectează exe-ul jocului
In Settings, select the folder containing your game files. ||| În Setări, selectează folderul care conține fișierele jocului.
In Settings, select the game's .exe file inside the Game Folder. ||| În Setări, selectează fișierul .exe al jocului din folderul jocului.
Use the folder containing this .exe as your new Game Folder? ||| Folosești folderul care conține acest fișier .exe ca nou folder al jocului?
Open Settings ||| Deschide setările
Custom Runners ||| Runnere personalizate
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trei sloturi pentru runnerele dumneavoastră. Introduceți URL-ul depozitului GitHub fără .git la final. Exemplu: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Setări recomandate și opțiuni de lansare
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Ce recomandă proiectul fiecărui runner (alegeți placa video pe ecranul „Lansare”), plus argumentele și variabilele dumneavoastră suplimentare. Ale dumneavoastră au prioritate față de cele recomandate.
Recommended settings ||| Setări recomandate
Recommended settings: ON ||| Setări recomandate: ACTIVATE
Recommended settings: OFF ||| Setări recomandate: DEZACTIVATE
Launch options ||| Opțiuni de lansare
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTE SUPLIMENTARE
Added after the runner's own arguments, e.g. --console series-s ||| Se adaugă după argumentele proprii ale runnerului, de exemplu --console series-s
ENVIRONMENT VARIABLES ||| VARIABILE DE MEDIU
Name ||| Nume
Value ||| Valoare
Remove ||| Elimină
None yet. Add one, or paste a list of NAME=value lines. ||| Încă nimic. Adăugați una sau inserați o listă de linii NAME=value.
+ Add ||| + Adaugă
Add a variable ||| Adaugă o variabilă
Paste list ||| Inserează lista
Add NAME=value lines from the clipboard ||| Adaugă liniile NAME=value din clipboard
Copy list ||| Copiază lista
Copy these variables as NAME=value lines ||| Copiază aceste variabile ca linii NAME=value
Remove all ||| Elimină tot
Remove every variable for this runner ||| Elimină toate variabilele acestui runner
Storage & Cache ||| Stocare și cache
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Pornirea curată șterge versiunile și memoria cache din locațiile implicite. Salvările, modurile și folderele personalizate se păstrează.
Remove the builds and caches listed below? ||| Ștergi versiunile și memoria cache de mai jos?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Vor fi șterse fișierele din aceste foldere, cu excepția data, saves și mods. Se păstrează salvările exportate, folderele personalizate și fișierele jocului.
Cool Start (Reset) ||| Pornire curată (resetare)
Review default builds and caches before deleting them ||| Verifică versiunile și memoria cache implicite înainte de ștergere
Refresh Sizes ||| Reîmprospătează dimensiunile
Custom Directories ||| Foldere personalizate
Runners Folder ||| Folderul runnerelor
Browse... ||| Răsfoiește...
Reset ||| Resetează
Pipeline Cache ||| Cache pipeline
Pipeline / Shader Cache ||| Cache pipeline / shadere
Delete Cache ||| Șterge cache-ul
Installed Runners ||| Runnere instalate
Delete ||| Șterge
Review Before Build: OFF ||| Verificare înainte de compilare: DEZACTIVATĂ
Review Before Build: ON ||| Verificare înainte de compilare: ACTIVATĂ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Împarte „Instalează / Actualizează” în „Actualizează sursa” (descarcă runnerul cu git, nu compilează și nu rulează nimic) și „Compilează” (compilează sursa descărcată fără a o actualiza), astfel încât noul cod al runnerului să poată fi verificat înainte de compilare.
Select Custom Runners Directory ||| Selectează folderul runnerelor personalizate
Select Custom Pipeline / Shader Cache Directory ||| Selectează folderul personalizat pentru cache-ul pipeline-urilor / shaderelor
Select the game folder ||| Selectați folderul jocului
Select the game exe (game_scarlett_master.exe) ||| Selectați exe-ul jocului (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Setările recomandate sunt dezactivate pentru Darner (runnerul își gestionează propriile setări).
GPU is set to Off — recommended settings are disabled. ||| Placa video este setată pe Dezactivată — setările recomandate sunt dezactivate.
This runner has no recommended settings. ||| Acest runner nu are setări recomandate.
Arguments: {0} ||| Argumente: {0}
Environment variables: none. ||| Variabile de mediu: niciuna.
Environment variables: ||| Variabile de mediu:
No runners are installed yet. Install one on the Launch page first. ||| Încă nu este instalat niciun runner. Instalați mai întâi unul pe pagina „Lansare”.
Nothing to paste: copy lines like NAME=value first. ||| Nimic de inserat: copiați mai întâi linii de tipul NAME=value.
Nothing to copy yet. ||| Încă nimic de copiat.
Copied {n0} variable(s) to the clipboard. ||| S-au copiat {n0} variabilă/variabile în clipboard.
Could not copy: {0} ||| Nu s-a putut copia: {0}
Not saved: {0} ||| Nesalvat: {0}
Saved. No launch options. It starts normally. ||| Salvat. Fără opțiuni de lansare. Pornește normal.
No launch options. It starts normally. ||| Fără opțiuni de lansare. Pornește normal.
Saved. {n0} variable(s), arguments: {1}. ||| Salvat. Variabile: {n0}, argumente: {1}.
Saved. {n0} variable(s). ||| Salvat. Variabile: {n0}.
{n0} variable(s), arguments: {1}. ||| Variabile: {n0}, argumente: {1}.
{n0} variable(s). ||| Variabile: {n0}.
Add a name. ||| Adăugați un nume.
A name cannot contain =. ||| Un nume nu poate conține =.
This name is already in a row above. ||| Acest nume există deja într-un rând de mai sus.
No releases published yet (current: v{0}). ||| Încă nu a fost publicată nicio versiune (curentă: v{0}).
Update available: {0} (current: v{1}). ||| Actualizare disponibilă: {0} (curentă: v{1}).
You are up to date (v{0}). ||| Aveți versiunea la zi (v{0}).
Latest release: {0} (current: v{1}). ||| Ultima versiune: {0} (curentă: v{1}).
Could not check for updates: {0} ||| Nu s-au putut verifica actualizările: {0}
Update failed: {0} ||| Actualizarea a eșuat: {0}
Update {0} found, but its download is not ready yet. ||| Actualizarea {0} a fost găsită, dar descărcarea ei nu este încă gata.
Updating to {0}... the launcher restarts by itself. ||| Se actualizează la {0}... launcherul se repornește singur.
Updating to {0}: {1} ||| Se actualizează la {0}: {1}
Auto Update failed: {0} ||| Actualizarea automată a eșuat: {0}
Downloading update... ||| Se descarcă actualizarea...
Extracting update... ||| Se extrage actualizarea...
Restarting launcher... ||| Se repornește launcherul...
Downloading update... {0}% ||| Se descarcă actualizarea... {0}%
Checking the download... ||| Se verifică fișierul descărcat...
Installing update... ||| Se instalează actualizarea...
Error ||| Eroare
Cool Start (Clean Reset) ||| Pornire curată (resetare completă)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| „Pornire curată” va șterge toate runnerele instalate (Victory / XCL), cache-ul pipeline-urilor/shaderelor și va reseta fișierele locale ale Americas Launcher.
Are you sure you want to start fresh? ||| Sigur doriți să începeți de la zero?
Cool Start complete. All runners and local files have been reset. ||| Pornirea curată s-a încheiat. Toate runnerele și fișierele locale au fost resetate.
Cool Start failed: {0} ||| Pornirea curată a eșuat: {0}
Remove all {n0} environment variable(s) for {1}? ||| Eliminați toate cele {n0} variabile de mediu pentru {1}?
Remove all variables ||| Elimină toate variabilele
Failed to delete pipeline cache: {0} ||| Nu s-a putut șterge cache-ul pipeline-urilor: {0}
Failed to delete {0}: {1} ||| Nu s-a putut șterge {0}: {1}
No GitHub URL is set for this runner yet. ||| Nu este setat încă un URL GitHub pentru acest runner.
Could not open browser: {0} ||| Nu s-a putut deschide browserul: {0}
Before you launch ||| Înainte de lansare
Show Pre-launch Tips: ON ||| Sfaturi înainte de lansare: ACTIVATE
Show Pre-launch Tips: OFF ||| Sfaturi înainte de lansare: DEZACTIVATE
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Afișează sfaturile înainte de pornirea unui joc. Dezactivați pentru a sări peste această fereastră; poate fi reactivată oricând aici.
Don't show this again ||| Nu mai afișa
Before the game starts: ||| Înainte de pornirea jocului:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Opțiunea Pipeline nu mai există. Jocul își colectează deja singur cache-ul în timpul jocului. Până la a doua sau a treia rulare, pipeline-urile sunt deja compilate.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Opțiunea Xbox Series S / X nu funcționează cu unele runnere. Dacă apare un ecran negru sau jocul se blochează, încercați cealaltă versiune de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Se recomandă folosirea setărilor recomandate ale fiecărui runner. Setările recomandate și ce fac ele pot fi consultate în Setări.
What limits FPS (F2) ||| Ce limitează FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Un rând din partea de sus arată ce ține în urmă rata de cadre (placa video, procesorul, shaderele încă în curs de creare) și ce poate ajuta. F2 îl activează sau dezactivează în timpul jocului.
Controls ||| Comenzi
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicatoarele pentru controler, iar cele pentru tastatură când este activat mouse-ul și tastatura. Gamepad, DualSense: doar controlere. Keyboard: jocul vede întotdeauna tastatura și mouse-ul.
Vehicle auto-center ||| Centrare automată în vehicul
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Activat: jocul readuce camera în spatele vehiculului pe care îl conduceți. Dezactivat: camera rămâne unde ați rotit-o.
English keyboard ||| Tastatură în engleză
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Activat: în fereastra jocului se folosește aspectul de tastatură englez, astfel încât introducerea într-o altă limbă nu preia tastele.
GPU (part of its name) ||| Placa video (parte din nume)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Ce placă video rulează jocul, pe un PC cu mai multe plăci. „Auto” lasă Windows și jocul să aleagă.
Frame gen paused in movies ||| Generarea de cadre se oprește în videoclipuri
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Activat: generarea de cadre se oprește cât timp jocul redă un videoclip. În lumea deschisă, jocul procesează videoclipuri aproape la fiecare cadru, așa că, activată, generarea de cadre poate rămâne oprită tot timpul.
Force 3x on RTX 40 (mod) ||| Forțează 3x pe RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generare de cadre DLSS 3x prin MFG unlocker (mod). Pe RTX 40 nu există flip metering: ritmul cadrelor este mai puțin uniform decât la 2x. Dacă placa oferă mai puține, rămâne 2x. Se aplică la următoarea pornire.
Light estimate ||| Estimarea luminii
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Lumină pentru locurile pe care jocul le iluminează prin ray tracing, create fără acesta. O valoare mai mare înseamnă mai multă lumină în umbră. Dezactivat: niciuna, deci camerele și umbrele sunt mai întunecate.
Gray shadow lift ||| Ridicarea umbrelor gri
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Luminează pixelii întunecați ai scenei înainte de interfață. 0% — dezactivat, 100% — ridicarea maximă a griurilor. Se aplică imediat și se salvează fără repornire.
Neutral probe light ||| Lumină neutră pentru sonde
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Activat: lumină gri simplă acolo unde estimarea luminii nu are nimic, în locul unei nuanțe colorate. Fără efect când ray tracing-ul este activat sau estimarea luminii dezactivată.
Reflection estimate ||| Estimarea reflexiilor
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Activat: reflexiile primesc un înlocuitor pentru ceea ce ar trebui să arate, în locul cerului. Pot lua culori ciudate: dezactivați dacă reflexiile par greșite.
Fog cap ||| Limita ceții
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Cea mai mare luminozitate pe care o pot avea ceața și negura. O valoare mai mică împiedică ceața să strălucească prea tare. Niciuna: așa cum o creează jocul.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Ray tracing-ul jocului: lumină, umbre, reflexii. Arată cel mai bine, dar este mai lent și necesită mai multă memorie video. Dezactivat: îl înlocuiește estimarea luminii.
Water light ||| Lumina apei
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Activat: apa primește lumina propriei adâncimi. Dezactivat: apa este mai întunecată și mai albastră, puțin mai rapidă.
Face relocation and heat haze ||| Relocarea fețelor și negura termică
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Omis: doi pași ai jocului sunt săriți, relocarea fețelor și negura termică. Mai rapid, iar pe unele plăci au stricat imaginea. Rulează: jocul le face pe amândouă.
Repainted textures ||| Texturi repictate
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Cât de des sunt verificate texturile pe care jocul le repictează fără să anunțe. Mai des arată schimbările mai devreme, dar consumă timp. Dezactivat: verificările obișnuite.
Early depth test ||| Test de adâncime timpuriu
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Activat: pixelii ascunși în spatele altora sunt eliminați înainte de colorare, ca pe consolă. Mai rapid. „Dezactivat” este pentru teste.
Skip big copy-backs ||| Omite copierile mari înapoi
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Activat: ce scriu shaderele în buffere mari rămâne pe placa video și nu este copiat înapoi pe PC la fiecare cadru. Mai rapid. Dezactivați doar pentru a testa o parte lipsă din imagine.
Soft views (no cut freezes) ||| Vizualizări moi (fără blocaje la tăieturi)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Activat: memoria pe care jocul o mapează de două ori este păstrată ca copii, nu ca vizualizări de fereastră, care blocau jocul la tăieturi.
Texture no wait ||| Texturi fără așteptare
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Activat: o textură care încă se încarcă este afișată cu ce există, fără să fie așteptată. Mai puține blocaje, dar pentru un moment textura este neclară.
Relay (speed, triangles) ||| Releu (viteză, triunghiuri)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Trimite desenarea jocului către placa video dintr-un fir al nostru. Nivelurile mai mari sunt mai rapide, dar pe unele PC-uri pot arăta triunghiuri defecte: dacă se întâmplă, reduceți-l.
Card steps ||| Pași pe placa video
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Pașii care așteptau placa video pe procesor se fac pe placa video, în ordine. Nivelurile mai mari sunt mai rapide: reduceți-l dacă imaginea se strică.
Constants after placed copies ||| Constante după copiile plasate
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Activat: o umplere care citește ce tocmai a scris o copie îl ia de pe placa video, nu după o așteptare. Mai rapid pe unele PC-uri.
Narrow GPU barriers ||| Bariere GPU înguste
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Activat: așteptările dintre lucrările GPU acoperă doar ce este folosit, nu tot. Poate fi mai rapid. Test: dezactivați dacă imaginea se strică.
Indirect batch ||| Loturi indirecte
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Apelurile de desenare pe care jocul le lasă placa video să le calculeze sunt trimise în loturi. Nivelurile mai mari grupează mai mult: mai rapid. Reduceți-l dacă părți din imagine dispar.
Card compares from (KB) ||| Comparare pe placa video de la (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Cel mai mic buffer al jocului verificat pentru modificări pe placa video, în locul procesorului. 64 verifică mai multe dintre ele acolo: mai puțin timp de procesor, mai multă memorie video.
Constants heap in place ||| Heap de constante pe loc
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Activat: heap-ul grafic mic al jocului se păstrează direct în memoria video, nu ca copii. Test: dezactivați dacă imaginea se strică.
Thin lists ||| Liste subțiri
Video memory limit ||| Limita memoriei video
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limitează memoria video folosită de joc, lăsând loc pentru alte programe. Un număr în MB, cel puțin 2048. Gol: bugetul Windows.
Clear shader cache ||| Golește cache-ul shaderelor
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Activat: șterge shaderele traduse la pornire, ca să fie create din nou. Folosiți-l după o actualizare care strică imaginea.
Preload shaders ||| Preîncarcă shaderele
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Activat: creează toate shaderele înainte de pornirea jocului. Mai puține sacadări mai târziu, dar o așteptare lungă la prima pornire.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Activat: apelurile de desenare ale jocului sunt înregistrate în firele noastre. De obicei mai rapid. Generarea de cadre are nevoie de el, sau de trimiterea asincronă.
Join parts ||| Unește părțile
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Câte părți din lucrarea jocului sunt trimise pe placa video ca una singură. 8 trimite mai puține bucăți, dar mai mari: mai puțin timp de procesor.
Async submit (frame gen without thin) ||| Trimitere asincronă (generarea de cadre fără liste subțiri)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Activat: lucrarea pentru placa video este trimisă dintr-un fir al nostru, în ordine. Permite generării de cadre să ruleze cu listele subțiri dezactivate.
Controls and display ||| Comenzi și afișaj
Performance (advanced) ||| Performanță (avansat)
Picture ||| Imagine
Hardware ray tracing ||| Ray tracing hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Razele jocului pe nucleele de ray tracing ale plăcii video. Test: în locul opțiunii „Ray tracing” de mai sus, nu împreună cu ea. Shaderele de ray tracing sunt traduse din nou.
More options ||| Mai multe opțiuni
Delete darner.exe in folder ||| Șterge darner.exe din folder
Deletes the darner.exe in the folder you chose. ||| Șterge darner.exe din folderul ales.
Stop the game before deleting darner.exe. ||| Opriți jocul înainte de a șterge darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Încă nu există darner.exe de șters. Instalați mai întâi runnerul.
Could not delete darner.exe: {0} ||| Nu s-a putut șterge darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizat 1
2. Custom Runner 2 ||| 2. Runner personalizat 2
3. Custom Runner 3 ||| 3. Runner personalizat 3
1. Get FoxHound ||| 1. Obțineți FoxHound
1080p to 1440p ||| De la 1080p la 1440p
1113x626 (Balanced) ||| 1113x626 (Echilibrat)
1280x720 (Quality) ||| 1280x720 (Calitate)
2. Game Settings ||| 2. Setările jocului
3. Settings ||| 3. Setări
30 (the game) ||| 30 (jocul)
640x360 (Ultra Performance, fastest) ||| 640x360 (Performanță ultra, cel mai rapid)
6x (most) ||| 6x (cel mai mult)
960x540 (Performance) ||| 960x540 (Performanță)
Auto ||| Auto
Auto (by mode) ||| Auto (după mod)
Balanced ||| Echilibrat
DARK AREAS (number, e.g. 0.8) ||| ZONE ÎNTUNECATE (număr, de ex. 0.8)
DISPLAY ||| AFIȘAJ
DLAA (native) ||| DLAA (nativ)
Default ||| Implicit
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descarcă foxhound-windows-x64.zip din ultima versiune și îl dezarhivează.
Frame rate ||| Rata de cadre
FSR 3 (older cards) ||| FSR 3 (plăci mai vechi)
Full (default) ||| Completă (implicit)
Game exe (game_scarlett_master.exe) ||| Exe-ul jocului (game_scarlett_master.exe)
Half ||| Jumătate
High ||| Ridicată
Install ||| Instalează
LOG (e.g. warn) ||| JURNAL (de ex. warn)
Launch Game ||| Lansează jocul
Low ||| Scăzută
Medium ||| Medie
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Necesită repornire. Ecranele de încărcare și grafica meniului rămân la rezoluție completă, indiferent de setare.
None ||| Niciuna
Off ||| Dezactivat
Open FoxHound ||| Deschide FoxHound
PROCESS PRIORITY ||| PRIORITATE PROCES
PROFILE ||| PROFIL
Quality ||| Calitate
RESOLUTION ||| REZOLUȚIE
Releases page ||| Pagina versiunilor
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Rulează independent. „Instalează” descarcă arhiva zip FoxHound și o dezarhivează; „Lansează jocul” pornește Foxhound.exe, care are propria fereastră de setări (apăsați F1 în joc pentru setările lui).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| FOLDER STREAMLINE (pentru DLSS; bin\x64 din SDK-ul Streamline al NVIDIA)
Series S (faster) ||| Series S (mai rapid)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Pornește Foxhound.exe. Setările lui (rezoluție, DLSS, foldere ...) sunt în propria fereastră.
TEXTURE LOADING ||| ÎNCĂRCARE TEXTURI
TEXTURE QUALITY (lower uses less video memory) ||| CALITATE TEXTURI (mai scăzută consumă mai puțină memorie video)
Ultra Performance ||| Performanță ultra
VRAM LIMIT (GB, or auto) ||| LIMITĂ VRAM (GB sau auto)
WATER (value from launcher.ini) ||| APĂ (valoare din launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Scris așa cum este. Folosiți valoarea pe care o are deja launcher.ini.
Americas Launcher crashed ||| Americas Launcher s-a blocat
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activați „Mouse și tastatură” și salvați. În joc, apăsați F1 > Key bindings (mouse and keyboard) pentru a schimba tastele.
Could not save: ||| Nu s-a putut salva:
Downloading FoxHound... ||| Se descarcă FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| Rulați mai întâi o dată Foxhound.exe: atunci se creează fișierul de setări.
Saved. FoxHound uses them the next time it starts. ||| Salvat. FoxHound le folosește la următoarea pornire.
Streamline folder (bin\x64) ||| Folderul Streamline (bin\x64)
Unpacking... ||| Se dezarhivează...
The mods folder could not be created: ||| Nu s-a putut crea folderul de moduri:
Could not check: ||| Nu s-a putut verifica:
Custom Runner ||| Runner personalizat
Auto Update failed: ||| Actualizarea automată a eșuat:
Could not check for updates: ||| Nu s-au putut verifica actualizările:
Failed to load: ||| Nu s-a putut încărca:
Install failed:  ||| Instalarea a eșuat: 
Loaded from ||| Încărcat din
Update failed: ||| Actualizarea a eșuat:
Custom Runner 1 ||| Runner personalizat 1
Custom Runner 2 ||| Runner personalizat 2
Custom Runner 3 ||| Runner personalizat 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Precompilat: „Instalează ultima versiune” sau „Instalează o versiune veche” descarcă leila.exe. Nu se compilează nimic.
Could not load the FoxHound releases: {0} ||| Nu s-au putut încărca versiunile FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalat)
No releases with a foxhound zip were found. ||| Nu s-au găsit versiuni cu arhiva zip FoxHound.
Choose a FoxHound release to download: ||| Alegeți o versiune FoxHound de descărcat:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| „Instalează ultima versiune” descarcă cea mai nouă versiune stabilă FoxHound. „Instalează o versiune veche” vă permite să alegeți orice versiune, inclusiv cele experimentale.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descarcă cel mai nou foxhound-windows-x64.zip stabil. Versiunile experimentale nu sunt folosite.
Pick any FoxHound release, including experimental ones. ||| Alegeți orice versiune FoxHound, inclusiv cele experimentale.
Darner Save ||| Salvări Darner
VIctory Based Runners Save ||| Salvări ale runnerelor bazate pe Victory
Darner Mods ||| Moduri Darner
VIctory Based Runners Mods ||| Moduri ale runnerelor bazate pe Victory
Works with the Victory based runners. ||| Funcționează cu runnerele bazate pe Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Încă nu există folder de salvări. Rulați o dată un runner bazat pe Victory; folderul se creează automat.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Launcherul îl creează dacă lipsește. Folderul nu poate fi modificat aici.
Recommended Runners for now ||| Runnere recomandate deocamdată
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Instalator de moduri
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| Golește toate modurile
Darner Mods Folder ||| Folderul de moduri Darner
VIctory Based Runners Mods Folder ||| Folderul de moduri ale runnerelor bazate pe Victory
Not installed for any runner. ||| Neinstalat pentru niciun runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Atenție: modurile din această listă sunt în responsabilitatea autorilor lor. Verificați singuri pagina GitHub și asigurați-vă că aveți încredere într-un mod înainte de a-l instala sau actualiza. Acest launcher nu verifică siguranța lor.
Working... ||| Se lucrează...
Check manually added exe ||| Verifică exe-ul adăugat manual
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Alegeți un darner.exe pe care l-ați pus singur la locul lui. Se consideră descărcat; versiunea lui va fi afișată ca necunoscută.
Delete everything about darner ||| Șterge tot ce ține de darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Șterge darner.exe și folderul darner din %LOCALAPPDATA% (setări, cache, fișiere NVIDIA, salvări).
Stop the game before deleting darner. ||| Opriți jocul înainte de a șterge darner.
There is nothing to delete yet. Install the runner first. ||| Nu există încă nimic de șters. Instalați mai întâi runnerul.
Wait until darner has finished. ||| Așteptați până când darner termină.
Choose the darner.exe you added yourself ||| Alegeți darner.exe-ul pe care l-ați adăugat singur
The file must be darner.exe. ||| Fișierul trebuie să fie darner.exe.
Checking darner.exe against all releases... ||| Se verifică darner.exe în raport cu toate versiunile...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe este setat. Notă: în acest folder nu a fost găsit game_scarlett_master.exe; darner trebuie să fie în folderul jocului.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activat
On + Boost ||| Activat + Boost
UPSCALE ||| SCALARE IMAGINE
SERIES X INPUT (sets the DLSS mode) ||| INTRARE SERIES X (stabilește modul DLSS)
SERIES S INPUT (sets the DLSS mode) ||| INTRARE SERIES S (stabilește modul DLSS)
SERIES X OUTPUT ||| IEȘIRE SERIES X
SERIES S OUTPUT ||| IEȘIRE SERIES S
Off (no DLSS) ||| Dezactivat (fără DLSS)
Off (no DLSS): 1280x720 ||| Dezactivat (fără DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (nesuportat pe Series S)
Quality: 1280x720 ||| Calitate: 1280x720
Balanced: 1113x626 ||| Echilibrat: 1113x626
Performance: 960x540 ||| Performanță: 960x540
Ultra Performance: 640x360 ||| Performanță ultra: 640x360
1920x1080 (the game's) ||| 1920x1080 (ca în joc)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, plăcile cu 8 GB pot rămâne fără memorie)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Necesită DLSS activat sau FSR 4 ca tip de generare a cadrelor.
Get NVIDIA DLSS files ||| Obțineți fișierele NVIDIA DLSS
Get AMD FSR files ||| Obțineți fișierele AMD FSR
Open darner-settings.txt ||| Deschide darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Preîncarcă shaderele o singură dată, doar pentru această pornire, apoi lansează jocul.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Descărcări: fiecare buton deschide o fereastră care rulează comanda Darner (darner get-dlss sau darner get-fsr) și rămâne deschisă până o închideți.
Pipeline / shared cache for Darner ||| Cache comun de pipeline pentru Darner
Auto Save ||| Salvare automată
Re-Save ||| Resalvează
Darner Save folder ||| Folderul de salvări Darner
VIctory Based Runners Save folder ||| Folderul de salvări al runnerelor bazate pe Victory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Salvări din folderul saves al depozitului GitHub. „Instalează” pune salvarea aleasă în Darner, în runnerele bazate pe Victory sau în ambele.
FPS and stats position ||| Poziția FPS și a statisticilor
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| În ce colț se află rândul cu rata de cadre și panoul de statistici. Alegeți un colț unde nu acoperă afișajele proprii ale jocului, cum ar fi viața (sus stânga) sau banii și muniția (sus dreapta).
Top left ||| Sus stânga
Top right ||| Sus dreapta
Bottom left ||| Jos stânga
Bottom right ||| Jos dreapta
Stats panel transparency ||| Transparența panoului de statistici
How see-through the stats panel is. ||| Cât de transparent este panoul de statistici.
HDR (turn on Windows HDR first) ||| HDR (activați mai întâi HDR în Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activat: jocul randează HDR în funcție de luminozitatea ecranului. Dezactivat: SDR, ca înainte.
Map key speed ||| Viteza tastelor pe hartă
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Cât de departe împing tastele joystickul pe hartă și în meniuri, astfel încât WASD mută selecția mai lent. 1 este viteza maximă, ca în joc. Tastele de la mers pe jos nu se modifică.
0.5 (default) ||| 0.5 (implicit)
1 (full) ||| 1 (completă)
Skip intro videos ||| Omite videoclipurile de introducere
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activat: omite logourile și videoclipurile de introducere de la început. Videoclipurile din timpul jocului se redau în continuare.
Sharpen amount ||| Intensitatea clarificării
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Clarifică imaginea produsă de DLSS, înainte de desenarea interfeței. Mai mare înseamnă mai clar. Doar cu DLSS activat.
Sharpener ||| Filtru de clarificare
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS urmărește marginile. CAS clarifică și texturile fine. CAS funcționează doar cu o imagine de culoare pe 8 biți; altfel, NIS.
Texture LOD bias ||| Deplasarea LOD a texturilor
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| O deplasare a nivelului de detaliu al texturilor, adăugată eșantionatorilor creați de joc. DEZACTIVAT înseamnă valoarea jocului.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SOFT
Card reads game memory ||| Placa video citește memoria jocului
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activat: placa video citește părți din memoria jocului direct din locul lor, nu dintr-o copie. Mai puțină memorie pentru PC. Poate fi mai lent sau nu funcționează cu toate plăcile. Dezactivat: copii, ca înainte.
Off (copies) ||| Dezactivat (copii)
Part ||| Parțial
Part and buffers ||| Parțial și buffere
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instalează worldsmith.dll în:
Choose at least one runner. ||| Alegeți cel puțin un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| ATENȚIE: acest avertisment se aplică TUTUROR modurilor din această listă. Modurile sunt în responsabilitatea autorilor lor. Verificați singuri pagina GitHub a fiecărui mod și asigurați-vă că aveți încredere în el înainte de a-l instala.
1. Get ReVIctory ||| 1. Obțineți ReVIctory
Launch ReVIctory ||| Lansează ReVIctory
Running... ||| Rulează...
Choose a ReVIctory release to download: ||| Alegeți o versiune ReVIctory de descărcat:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| „Instalează” descarcă victory.exe în folderul jocului (setat în Setări). „Lansează jocul” îl pornește; „Oprește jocul” îl încheie.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Setați mai întâi folderul jocului în Setări. În el se descarcă victory.exe.
Delete victory.exe in folder ||| Șterge victory.exe din folder
Delete everything about ReVIctory ||| Șterge tot ce ține de ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| RAPORT DE ASPECT (imagine Series X 1440p)
1.5. Get Community Fix ||| 1.5. Obțineți Community Fix
3. Game settings ||| 3. Setările jocului
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un patch/fix al comunității pentru larp.exe, dar nu este obligatoriu. După o actualizare normală a runnerului, trebuie aplicat din nou acest patch.
(Patch applied) ||| (Patch aplicat)
(Not applied, but not required) ||| (Neaplicat, dar nu este obligatoriu)
Install V ||| Instalează V
Delete Community fix ||| Șterge Community fix
Change game folder ||| Schimbă folderul jocului
Change folder ||| Schimbă folderul
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Alegeți folderul jocului. Acesta devine și Folderul jocului din Setări, iar game-dir.txt se rescrie cu el.
Choose the game folder ||| Alegeți folderul jocului
Choose a fix release (newest first): ||| Alegeți o versiune de fix (cele mai noi primele):
Choose a CNF release to download: ||| Alegeți o versiune CNF de descărcat:
Download the normal runner first: 1. Get the runner. ||| Descărcați mai întâi runnerul obișnuit: 1. Obțineți runnerul.
Not applied yet. Click Install V. ||| Încă neaplicat. Faceți clic pe „Instalează V”.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restabilește larp.exe obișnuit (larp-original.exe). Funcționează doar cât timp fix-ul este aplicat.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Nu s-au putut deschide opțiunile de lansare ({0}). Modificările nu vor fi salvate până la repornirea launcherului.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Nu s-au putut citi opțiunile de lansare ({0}). Modificările nu vor fi salvate până la repornirea launcherului.
Launch options could not be read ({0}). The file was kept as {1}. ||| Nu s-au putut citi opțiunile de lansare ({0}). Fișierul a fost păstrat ca {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Fișierul cu opțiunile de lansare era deteriorat; a fost păstrat ca {0} și rescris.
Unknown error ||| Eroare necunoscută
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Memorie
Tools ||| Instrumente
Keyboard ||| Tastatură
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (nativ)
Left out ||| Omis
Run (slower, smears) ||| Rulează (mai lent, estompează)
Every frame ||| La fiecare cadru
Every 4 frames ||| La fiecare 4 cadre
0% (off) ||| 0% (dezactivat)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (max.)
1 (off) ||| 1 (dezactivat)
0 (off) ||| 0 (dezactivat)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Salvat în {0}. FoxHound le citește la pornire. Cheile pe care această pagină nu le afișează rămân neschimbate.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Încă nu există setări FoxHound. Rulați o dată Foxhound.exe și alegeți folderul jocului; atunci aceste setări apar aici.
GPU: AMD ||| Placa video: AMD
GPU: Nvidia ||| Placa video: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Salvarea dumneavoastră curentă a fost păstrată într-un folder de rezervă numit saves.old, lângă folderul saves, pentru: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| De acum înainte, această copie de rezervă rămâne neschimbată, oricât de des ați instala. Pentru a reveni la salvarea curentă, apăsați „Resalvează”.
VIctory Based Runners ||| Runnere bazate pe Victory
There is no victory.exe to delete yet. Install the runner first. ||| Încă nu există victory.exe de șters. Instalați mai întâi runnerul.
{0} is not in the CNF folder. Install CNF again. ||| {0} lipsește din folderul CNF. Instalați din nou CNF.
Delete everything in the mods folder of {0}? ||| Ștergeți tot din folderul de moduri al {0}?
Some files could not be deleted: ||| Unele fișiere nu au putut fi șterse:
Frame-rate cap ||| Limita ratei de cadre
Upscaler ||| Upscaler
Upscaler mode ||| Modul upscaler
Upscaler sharpening ||| Clarificarea upscaler-ului
Frame generator ||| Generatorul de cadre
Texture detail ||| Detaliul texturilor
Render scale (title's) ||| Scara de randare (a jocului)
Temporal anti-aliasing ||| Anti-aliasing temporal
Motion blur ||| Estompare la mișcare
Motion blur limit ||| Limita estompării la mișcare
Motion blur scale ||| Scara estompării la mișcare
Gamma ||| Gamma
Sync interval ||| Interval de sincronizare
Desired frame rate ||| Rata de cadre dorită
Sun shadow quality ||| Calitatea umbrelor de la soare
Global illumination quality ||| Calitatea iluminării globale
Graphics quality preset ||| Presetarea calității grafice
Lighting quality ||| Calitatea iluminării
Local shadow quality ||| Calitatea umbrelor locale
Mirror quality ||| Calitatea oglinzilor
Particle quality ||| Calitatea particulelor
Reflection quality ||| Calitatea reflexiilor
Subsurface scattering ||| Dispersia subsuperficială
Tessellation ||| Tesselare
Texture quality ||| Calitatea texturilor
Volumetrics quality ||| Calitatea efectelor volumetrice
Water quality ||| Calitatea apei
Asynchronous compute ||| Calcul asincron
Light through thin surfaces ||| Lumina prin suprafețe subțiri
Ray-tracing structure quality ||| Calitatea structurilor de ray tracing
Damage models ||| Modele de avarii
Decal quality ||| Calitatea decalurilor
Decoration texture shift ||| Deplasarea texturilor decorative
Deep surface quality ||| Calitatea suprafețelor adânci
Sun screen-space shadows ||| Umbre de la soare în spațiul ecranului
Fur display quality ||| Calitatea afișării blănii
Grass detail distance ||| Distanța detaliilor ierbii
Hair memory budget ||| Bugetul de memorie pentru păr
Hair simulation quality ||| Calitatea simulării părului
Object detail distance ||| Distanța detaliilor obiectelor
Texture distance, all ||| Distanța texturilor, toate
Texture distance, high mat ||| Distanța texturilor, materiale înalte
Texture distance, medium mat ||| Distanța texturilor, materiale medii
Texture distance, low mat ||| Distanța texturilor, materiale joase
Texture distance, buildings ||| Distanța texturilor, clădiri
Texture distance, objects ||| Distanța texturilor, obiecte
Texture distance, HD models ||| Distanța texturilor, modele HD
Texture distance, lone HD ||| Distanța texturilor, HD izolate
Texture distance, distant ||| Distanța texturilor, îndepărtate
Texture distance, far 1 ||| Distanța texturilor, îndepărtate 1
Texture distance, far 2 ||| Distanța texturilor, îndepărtate 2
Texture distance, far 3 ||| Distanța texturilor, îndepărtate 3
Texture distance, far 4 ||| Distanța texturilor, îndepărtate 4
Small object cull size ||| Dimensiunea de eliminare a obiectelor mici
Texture upgrades a frame ||| Îmbunătățiri de texturi pe cadru
Texture streaming quality ||| Calitatea streamingului de texturi
Lens flare resolution shift ||| Deplasarea rezoluției reflexiilor de lentilă
People texture limit ||| Limita texturilor personajelor
People props texture limit ||| Limita texturilor recuzitei personajelor
Parallax occlusion quality ||| Calitatea ocluziei de paralaxă
Ray-traced sun shadows ||| Umbre de la soare cu ray tracing
Ray-traced local shadows ||| Umbre locale cu ray tracing
Ray-traced distant lights ||| Surse de lumină îndepărtate cu ray tracing
Ray-traced moving shadows ||| Umbre mobile cu ray tracing
See-through shadow quality ||| Calitatea umbrelor de la suprafețe transparente
Tinted see-through shadows ||| Umbre colorate de la suprafețe transparente
Grass shadows ||| Umbre de iarbă
Long shadows ||| Umbre lungi
Particle shadows ||| Umbre de particule
Soft shadows ||| Umbre moi
Sharpening strength (adv.) ||| Intensitatea clarificării (avans.)
Screen-space samples ||| Eșantioane în spațiul ecranului
Transfer queues ||| Cozi de transfer
Tree quality ||| Calitatea copacilor
Tree tessellation ||| Tesselarea copacilor
Imposter quality ||| Calitatea imposterilor
Vehicle detail bias ||| Deplasarea detaliului vehiculelor
Vehicle texture limit ||| Limita texturilor vehiculelor
High-detail vehicles ||| Vehicule cu detalii înalte
Volumetric lighting quality ||| Calitatea iluminării volumetrice
Volumetric full resolution ||| Efecte volumetrice la rezoluție completă
Water lighting quality ||| Calitatea iluminării apei
Water reflection width ||| Lățimea reflexiei apei
Water reflection height ||| Înălțimea reflexiei apei
Water screen-space reflection ||| Reflexii în spațiul ecranului pe apă
Water simulation quality ||| Calitatea simulării apei
Water wave simulation ||| Simularea valurilor
Water tessellation ||| Tesselarea apei
Weapon texture limit ||| Limita texturilor armelor
Height-map shadow quality ||| Calitatea umbrelor din harta de înălțimi
Map multisampling ||| Multieșantionare pe hartă
Variable-rate shading ||| Umbrire cu rată variabilă
Time-of-day quality ||| Calitatea ciclului zi-noapte
Texture level bias ||| Deplasarea nivelului texturilor
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Dimensiunea de ieșire la care randează jocul: fereastra sa, buferele din spate și țintele dimensionate după ieșire (dimensiunea de randare face parte din ea). Se aplică de la următoarea pornire (jocul își creează fereastra și buferele din spate la această dimensiune, o singură dată, la pornire).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Câte cadre pe secundă urmărește jocul: intervalul de cadre pe care îl cere și cel mai mic pas al ceasului său de joc. Se aplică imediat.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Ce mărește imaginea: NVIDIA DLSS sau AMD FSR (FSR 4 pe plăcile AMD care îl au, altfel FSR 3.1), în locul celui propriu al jocului, care randează la două treimi din dimensiunea de ieșire (dezactivat). Se aplică imediat: jocul își recreează resursele rendererului.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Dimensiunea de randare în timp ce DLSS sau FSR măresc imaginea, fiecare latură ca fracțiune a celei de ieșire: calitate 0.667, echilibrat 0.58, performanță 0.5, performanță ultra 0.333, până la cel mai apropiat multiplu de 16 pixeli. Se aplică imediat: jocul își recreează resursele rendererului.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Clarificarea imaginii mărite: cea proprie FSR sub FSR, cea NVIDIA Image Scaling sub DLSS, niciuna cu upscaler-ul propriu al jocului. Clarificarea proprie a jocului nu rulează niciodată cu un upscaler. Se aplică imediat.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Imagini generate între cadrele jocului: câte una, două sau trei pentru fiecare (de la 2x la 4x; FSR creează una). Necesită mărire DLSS sau FSR. Se aplică imediat.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Ce generează imaginile dintre cadrele jocului: generarea de cadre NVIDIA DLSS sau cea AMD FSR. Oricare funcționează cu oricare upscaler. Se aplică imediat.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Driverul începe fiecare tact de joc al cadrului cât mai târziu posibil, în care placa poate prelua cadrul, astfel încât acțiunile gamepadului se văd mai repede. Boost ține și placa la frecvența cea mai înaltă. Plăci NVIDIA. Se aplică imediat.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Texturi streamate cu unu sau două niveluri mai grosiere decât cere jocul, la orice distanță: fiecare nivel în jos scoate aproximativ trei sferturi din memoria texturilor apropiate de pe placă. Pentru o placă a cărei memorie se umple (rândul VRAM din panou, F9). Se aplică imediat.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Anti-aliasingul temporal al jocului: 0 îl dezactivează, peste 0 îl activează (1 este valoarea implicită a jocului). Se aplică imediat: jocul își recreează resursele rendererului.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Cea mai lungă estompare, limita lungimii estompării la mișcare (valoarea implicită a jocului este 16). Se aplică imediat.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Intensitatea estompării la mișcare, un factor al lungimii sale (valoarea implicită a jocului este 1). Se aplică imediat.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Reîmprospătări ale afișajului pe cadru; stabilește rata de cadre doar cât timp limita ratei de cadre este 0. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea umbrelor de la soare. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea iluminării globale. Se aplică imediat: jocul își recreează resursele rendererului.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Numărul presetării grafice a jocului; nu s-a găsit niciun loc care să-l citească. Se aplică imediat.
Quality of the lighting. Takes effect at once. ||| Calitatea iluminării. Se aplică imediat.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea reflexiilor în oglinzi. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of particles. Takes effect at once. ||| Calitatea particulelor. Se aplică imediat.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea reflexiilor. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Calitatea dispersiei subsuperficiale (pielea și altele asemenea). Se aplică imediat: jocul își recreează resursele rendererului.
Tessellation level. Takes effect at once. ||| Nivelul de tesselare. Se aplică imediat.
Texture quality; no reader of it was found. Takes effect at once. ||| Calitatea texturilor; nu s-a găsit niciun loc care să o citească. Se aplică imediat.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Calitatea efectelor volumetrice (ceață, raze de lumină). Se aplică imediat.
Quality of water. Takes effect at once. ||| Calitatea apei. Se aplică imediat.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Calitatea luminii prin suprafețe subțiri (frunze, țesătură). Se aplică imediat.
Quality of the ray-tracing structures. Takes effect at once. ||| Calitatea structurilor de ray tracing. Se aplică imediat.
Damage models of vehicles and objects. Takes effect at once. ||| Modelele de avarii ale vehiculelor și obiectelor. Se aplică imediat.
Quality of decals. Takes effect at once. ||| Calitatea decalurilor. Se aplică imediat.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Calitatea suprafețelor adânci (zăpadă, noroi, nisip care se deformează). Se aplică imediat: jocul își recreează resursele rendererului.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Calitatea umbrelor de la soare în spațiul ecranului. Se aplică imediat.
Quality of fur. Takes effect at once. ||| Calitatea blănii. Se aplică imediat.
Distance scale of grass detail. Takes effect at once. ||| Scara distanței detaliilor ierbii. Se aplică imediat.
Memory budget of hair on the card. Takes effect at once. ||| Bugetul de memorie al părului pe placă. Se aplică imediat.
Quality of the hair simulation. Takes effect at once. ||| Calitatea simulării părului. Se aplică imediat.
Distance scale of object detail. Takes effect at once. ||| Scara distanței detaliilor obiectelor. Se aplică imediat.
Size under which small objects are not drawn. Takes effect at once. ||| Dimensiunea sub care obiectele mici nu sunt desenate. Se aplică imediat.
Quality of texture streaming. Takes effect at once. ||| Calitatea streamingului de texturi. Se aplică imediat.
Quality of parallax occlusion mapping. Takes effect at once. ||| Calitatea mapării ocluziei de paralaxă. Se aplică imediat.
Ray-traced shadows of the sun. Takes effect at once. ||| Umbrele de la soare cu ray tracing. Se aplică imediat.
Ray-traced shadows of local lights. Takes effect at once. ||| Umbrele surselor locale de lumină cu ray tracing. Se aplică imediat.
Ray-traced shadows of distant lights. Takes effect at once. ||| Umbrele surselor îndepărtate de lumină cu ray tracing. Se aplică imediat.
Ray-traced shadows of moving objects. Takes effect at once. ||| Umbrele obiectelor mobile cu ray tracing. Se aplică imediat.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Calitatea umbrelor de la suprafețe transparente. Se aplică imediat.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Umbre colorate de la suprafețe transparente. Se aplică imediat.
Quality of grass shadows. Takes effect at once. ||| Calitatea umbrelor de iarbă. Se aplică imediat.
Long shadows. Takes effect at once. ||| Umbre lungi. Se aplică imediat.
Shadows of particles. Takes effect at once. ||| Umbrele particulelor. Se aplică imediat.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Umbre moi. Se aplică imediat: jocul își recreează resursele rendererului.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Eșantioanele reflexiei și ocluziei în spațiul ecranului. Se aplică imediat.
Quality of trees. Takes effect at once. ||| Calitatea copacilor. Se aplică imediat.
Tessellation of trees. Takes effect at once. ||| Tesselarea copacilor. Se aplică imediat.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Calitatea imposterilor (înlocuitori plați pentru obiectele îndepărtate). Se aplică imediat.
Detail bias of vehicles. Takes effect at once. ||| Deplasarea detaliului vehiculelor. Se aplică imediat.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea iluminării efectelor volumetrice. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea iluminării apei. Se aplică imediat: jocul își recreează resursele rendererului.
Width of the water reflection. Takes effect at once. ||| Lățimea reflexiei apei. Se aplică imediat.
Height of the water reflection. Takes effect at once. ||| Înălțimea reflexiei apei. Se aplică imediat.
Screen-space reflections on water. Takes effect at once. ||| Reflexii în spațiul ecranului pe apă. Se aplică imediat.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea simulării apei. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of the water surface wave simulation. Takes effect at once. ||| Calitatea simulării valurilor de la suprafața apei. Se aplică imediat.
Tessellation of water. Takes effect at once. ||| Tesselarea apei. Se aplică imediat.
Quality of the world height-map shadows. Takes effect at once. ||| Calitatea umbrelor din harta de înălțimi a lumii. Se aplică imediat.
Multisampling of the map. Takes effect at once. ||| Multieșantionarea hărții. Se aplică imediat.
Variable-rate shading. Takes effect at once. ||| Umbrire cu rată variabilă. Se aplică imediat.
Quality of the time-of-day effects. Takes effect at once. ||| Calitatea efectelor ciclului zi-noapte. Se aplică imediat.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Deplasarea nivelului texturilor adăugată manual (sub 0 mai clar, peste 0 mai estompat). Se aplică imediat.
Screen effects ||| Efecte de ecran
Vignette ||| Vignetă
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Vigneta proprie a imaginii. „Dezactivat” o elimină. „Activat” înseamnă valoarea jocului. Necesită repornire.
Aim and speed vignette ||| Vignetă la țintire și la viteză
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Vignetă mai întunecată la țintire sau la deplasare rapidă. „Dezactivat” o elimină; măsurarea expunerii rămâne neschimbată în aceste momente. „Activat” înseamnă valoarea jocului. Necesită repornire.
Dark screen edges ||| Margini întunecate ale ecranului
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Întunecarea de sus, de jos și din laterale. „Dezactivat” o elimină. „Activat” înseamnă valoarea jocului. Necesită repornire.
Screen overlay ||| Suprapunere pe ecran
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Textura pe tot ecranul, suprapusă peste imagine. „Dezactivat” o elimină. „Activat” înseamnă valoarea jocului. Necesită repornire.
Lens flare ||| Reflexii de lentilă
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Reflexii de lentilă. „Dezactivat” le elimină. Aplică un patch executabilului 1.0.2.1; o altă versiune nu este modificată. „Activat” înseamnă valoarea jocului. Necesită repornire.
Depth of field ||| Adâncimea câmpului
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Estomparea a ceea ce este mai aproape sau mai departe decât focalizarea. „Dezactivat” o elimină. „Activat” înseamnă valoarea jocului. Necesită repornire.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing-ul jocului: lumină, umbre, reflexii. Dezactivat: îl înlocuiește estimarea luminii. Software: ray tracing-ul propriu al jocului, mai lent și necesită mai multă memorie video. Hardware: razele rulează pe nucleele de ray tracing ale plăcii video. Test.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| Se instalează {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} scris în settings.ini.
Installed for: {0} ||| Instalat pentru: {0}
Update available: {0} ||| Actualizare disponibilă: {0}
Latest version: {0} ||| Ultima versiune: {0}
Up to date ({0}). ||| La zi ({0}).
Installed: {0}. Update available: {1}. ||| Instalat: {0}. Actualizare disponibilă: {1}.
Installed: {0} (up to date). ||| Instalat: {0} (la zi).
Latest release: {0}. Click Install to download it. ||| Ultima versiune: {0}. Faceți clic pe „Instalează” pentru a o descărca.
Input: {0} ||| Intrare: {0}
Output: {0} ||| Ieșire: {0}
■  Stop Game ||| ■  Oprește jocul
Updated ||| Actualizat
Updated: {0} ||| Actualizat: {0}
1 level down ||| Cu 1 nivel mai jos
2 levels down ||| Cu 2 niveluri mai jos
boost ||| boost
full ||| completă
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimental)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Golit. Butoanele acestui runner personalizat sunt dezactivate până se setează un URL GitHub.
Saved: {0} ||| Salvat: {0}
This runner has no console selection. ||| Acest runner nu are selecție de consolă.
the latest release has no darner.exe. ||| ultima versiune nu are darner.exe.
the latest release has no {0}. ||| ultima versiune nu are {0}.
the latest release has no {0}. Use the Releases page. ||| ultima versiune nu are {0}. Folosiți pagina versiunilor.
Foxhound.exe was not found in the zip. ||| Foxhound.exe nu a fost găsit în arhiva zip.
Installed in {0} ||| Instalat în {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Versiunea instalată este necunoscută. Ultima versiune: {0}. Faceți clic pe „Instalează” pentru a o obține.
Add variable ||| Variabilă nouă
No GitHub URL set yet. Set it in Custom Runners above. ||| Încă nu este setat un URL GitHub. Setați-l în secțiunea „Runnere personalizate” de mai sus.
Exe runs ||| Exe-ul pornește
First frame ||| Primul cadru
Main menu ||| Meniul principal
In the world ||| În lume
Playable ||| Jucabil
Complete ||| Finalizat
Groundwork ||| Fundație
RT on ||| RT activat
RT off ||| RT dezactivat
{n0} testers · {n1} with evidence ||| Testeri: {n0} · cu dovezi: {n1}
All files ||| Toate fișierele
1080p class: Series S (lightest) ||| Clasa 1080p: Series S (cea mai ușoară)
1440p: Series X (tested) ||| 1440p: Series X (testat)
4K: Series X profile ||| 4K: profil Series X
Fullscreen (borderless) ||| Ecran complet (fără margini)
Borderless window ||| Fereastră fără margini
Window with a title bar ||| Fereastră cu bară de titlu
30 fps (the title's own) ||| 30 fps (ca în joc)
60 fps (experimental) ||| 60 fps (experimental)
Detail on demand ||| Detalii la cerere
All detail loaded ||| Toate detaliile încărcate
Normal ||| Normal
Above normal ||| Peste normal
Profile 1 ||| Profilul 1
Profile 2 ||| Profilul 2
Profile 3 ||| Profilul 3
Profile 4 ||| Profilul 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Dimensiunea de randare proprie a jocului, ca parte a dimensiunii de ieșire; cât timp DLSS sau FSR măresc imaginea, se folosește în schimb dimensiunea lor. Se aplică imediat: jocul își recreează resursele rendererului.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Calitatea umbrelor surselor locale de lumină. Se aplică imediat: jocul își recreează resursele rendererului.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Permite jocului să ruleze lucrări în coada sa de calcul asincron. Se aplică imediat.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Rezoluția texturilor decorative, ca deplasare în jos cu o putere a lui doi. Se aplică imediat: jocul își recreează resursele rendererului.
Texture detail distance scale, all textures. Takes effect at once. ||| Scara distanței detaliilor texturilor, toate texturile. Se aplică imediat.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Scara distanței detaliilor texturilor, materiale cu detalii înalte. Se aplică imediat.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Scara distanței detaliilor texturilor, materiale cu detalii medii. Se aplică imediat.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Scara distanței detaliilor texturilor, materiale cu detalii scăzute. Se aplică imediat.
Texture detail distance scale, buildings. Takes effect at once. ||| Scara distanței detaliilor texturilor, clădiri. Se aplică imediat.
Texture detail distance scale, objects. Takes effect at once. ||| Scara distanței detaliilor texturilor, obiecte. Se aplică imediat.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele cu detalii înalte. Se aplică imediat.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele cu detalii înalte fără obiect părinte. Se aplică imediat.
Texture detail distance scale, distant models. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele îndepărtate. Se aplică imediat.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele îndepărtate, nivelul 1. Se aplică imediat.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele îndepărtate, nivelul 2. Se aplică imediat.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele îndepărtate, nivelul 3. Se aplică imediat.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Scara distanței detaliilor texturilor, modele îndepărtate, nivelul 4. Se aplică imediat.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Numărul maxim de îmbunătățiri ale detaliului texturilor pe care streamerul le face pe cadru. Se aplică imediat.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Rezoluția reflexiilor de lentilă, ca împărțire a ecranului la o putere a lui doi. Se aplică imediat.
Highest texture quality of people. Takes effect at once. ||| Cea mai înaltă calitate a texturilor personajelor. Se aplică imediat.
Highest texture quality of people's props. Takes effect at once. ||| Cea mai înaltă calitate a texturilor recuzitei personajelor. Se aplică imediat.
Lets the title use its transfer queues. Takes effect at once. ||| Permite jocului să folosească cozile sale de transfer. Se aplică imediat.
Highest texture quality of vehicles. Takes effect at once. ||| Cea mai înaltă calitate a texturilor vehiculelor. Se aplică imediat.
Vehicles in high detail at once. Takes effect at once. ||| Câte vehicule în detaliu înalt simultan. Se aplică imediat.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching al efectelor volumetrice la o rezoluție nelimitată. Se aplică imediat: jocul își recreează resursele rendererului.
Highest texture quality of weapons. Takes effect at once. ||| Cea mai înaltă calitate a texturilor armelor. Se aplică imediat.
  by ReTerryDavis |||   de ReTerryDavis
  by readmet3xt-lab |||   de readmet3xt-lab
  by recklessfish |||   de recklessfish
Top 10 of The race, from  ||| Top 10 din The race, date de la 
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Estomparea la mișcare a jocului. Se aplică imediat: jocul își recreează resursele rendererului.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gama imaginii: 2.4 la valoarea implicită a jocului, 15 (gamma x 0.0533 + 1.6). Se aplică imediat.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| O rată de cadre pe care jocul o păstrează alături de limită; nu s-a găsit niciun loc care să o citească. Se aplică imediat.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| A doua intensitate a clarificării, din partea avansată; nu s-a găsit niciun loc care să o citească. Se aplică imediat.
Installed in {0} (release {1}) ||| Instalat în {0} (versiunea {1})
Only Install "Update" if you have a full build! ||| Instalați „Actualizează” doar dacă aveți o versiune completă!
Export/Import Save ||| Export/import salvare
Export Save ||| Exportă salvarea
Import Save ||| Importă salvarea
Choose the runner whose save you want to export. ||| Alegeți runnerul a cărui salvare doriți să o exportați.
No installed runner has a saves folder yet. ||| Niciun runner instalat nu are încă un folder de salvări.
Exported {0}. ||| Exportat {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Nu selectați un subfolder sau un folder părinte al folderului saves. Trebuie să selectați chiar folderul saves.
Name this save ||| Dați un nume acestei salvări
Give the save a name: ||| Dați un nume salvării:
A save with this name already exists. ||| O salvare cu acest nume există deja.
Imported {0}. ||| Importat {0}.
Export failed: {0} ||| Exportul a eșuat: {0}
Import failed: {0} ||| Importul a eșuat: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Folderul trebuie să se numească „saves”. Alegeți chiar folderul saves.
The name contains characters that are not allowed in a file name. ||| Numele conține caractere nepermise într-un nume de fișier.
Choose folder ||| Alegeți folderul
MFG Unlocker for Nvidia ||| MFG Unlocker pentru Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Deblochează Multi Frame Generation pentru plăcile Nvidia. NU funcționează pe plăcile AMD!
Install MFG Unlocker into: ||| Instalează MFG Unlocker în:
Could not read the MFG Unlocker release page: {0} ||| Nu s-a putut citi pagina versiunii MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| Ultima versiune nu are arhiva zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Nu s-au putut citi versiunile MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Nu s-a găsit nicio versiune MFG Unlocker cu arhivă zip.
Choose an MFG Unlocker version to download: ||| Alegeți o versiune MFG Unlocker de descărcat:
Install an older MFG Unlocker ||| Instalează o versiune mai veche de MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Ștergeți MFGUnlocker.dll din: {0}? Celelalte moduri nu sunt atinse.
Could not install MFG Unlocker: {0} ||| Nu s-a putut instala MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| Arhiva zip nu are MFGUnlocker.dll.
(newest) ||| (cea mai nouă)
Pipeline / shared cache for CNF ||| Cache comun de pipeline pentru CNF
Pipeline / shared cache for Original CNF ||| Cache comun de pipeline pentru Original CNF
Pipeline / shared cache for Larpcity ||| Cache comun de pipeline pentru Larpcity
Pipeline / shared cache for Larp-AMD ||| Cache comun de pipeline pentru Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Afișează starea dumneavoastră Americas Launcher pe Discord cât timp launcherul este deschis.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Afișează numele versiunii active pe Discord cât timp rulează un joc. Dezactivați pentru a afișa doar GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Dacă Securitate Windows afișează o alertă pentru Original CNF, lasă fișierul blocat. Verifică sursa descărcării și cere echipei runnerului să analizeze alerta înainte de a-l rula.
Mods for CNF may not work yet. This has not been tested. ||| Modurile pentru CNF pot să nu funcționeze încă. Nu a fost testat.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Launcherul îl creează dacă lipsește. Folderul nu poate fi modificat aici.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Nu a fost găsit încă. Porniți CNF o dată, ca să se creeze folderul data\TITLE_ID\saves, apoi apăsați „Reîmprospătează”.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Nu a fost găsit încă. Porniți CNF o dată, ca să se creeze folderul data\TITLE_ID, apoi deschideți din nou această pagină.
Play Series S ||| Joacă pe Series S
Play Series X ||| Joacă pe Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Aici sunt adresele GitHub ale runnerelor. Faceți clic pe un runner pentru a-i deschide pagina în browser.
Which runner's saves do you want to bring back? ||| Salvările cărui runner doriți să le readuceți?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Încă nu există o copie de rezervă saves.old de readus. Copia se face prima dată când apăsați „Instalează”.
Restore the original saves for {0}? ||| Restaurezi salvările inițiale pentru {0}?
The oldest backup is from {0}. ||| Cea mai veche copie de rezervă este din {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Salvările actuale vor fi mutate în saves.replaced și vor înlocui orice copie anterioară din acel folder.
Re-Saved: {0}. ||| Resalvat: {0}.
Installed {0} into {1}. ||| {0} instalat în {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Porniți mai întâi {0} o dată, ca să se creeze folderul său de salvări (data\<TITLE_ID>\saves). Nu s-a instalat nimic acolo.
Choose a save in the list first. ||| Alegeți mai întâi o salvare din listă.
Loading saves... ||| Se încarcă salvările...
No saves in the list yet. ||| Încă nu există salvări în listă.
Wait until CNF has finished. ||| Așteptați până când CNF termină.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Setați mai întâi Folderul jocului în Setări. Cu el se scrie game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| „Instalează” descarcă larp.zip, îl dezarhivează și scrie game-dir.txt cu Folderul jocului. „Joacă” rulează series-s.cmd sau series-x.cmd.
Downloads the newest larp.zip. ||| Descarcă cel mai nou larp.zip.
Different build ||| Altă versiune
Installed build: {0}. Use Install to switch to {1}. ||| Versiune instalată: {0}. Apasă Instalează pentru a trece la {1}.
Install save ||| Instalează salvarea
(applied) ||| (aplicat)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Se va șterge victory.exe și întregul folder {0}, inclusiv setările, cache-ul și salvările sale. Continuați?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Se va șterge darner.exe și întregul folder {0}, inclusiv setările, cache-ul, fișierele NVIDIA și orice salvări Darner. Continuați?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Ștergeți ViceX-Darner (vicex.dll și folderul vicex) din: {0}? Celelalte moduri nu sunt atinse.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Ștergeți worldsmith.dll din: {0}? Celelalte moduri nu sunt atinse.
Could not check for updates (offline?). ||| Nu s-au putut verifica actualizările (fără conexiune?).
Could not check the release page: {0} ||| Nu s-a putut verifica pagina versiunii: {0}
Could not delete everything about ReVIctory: {0} ||| Nu s-a putut șterge tot ce ține de ReVIctory: {0}
Could not delete everything about darner: {0} ||| Nu s-a putut șterge tot ce ține de darner: {0}
Could not delete everything: {0} ||| Nu s-a putut șterge tot: {0}
Could not delete victory.exe: {0} ||| Nu s-a putut șterge victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Nu s-a putut instala ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Nu s-a putut instala World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Nu s-au putut încărca versiunile CNF: {0}
Could not load the ReVIctory releases: {0} ||| Nu s-au putut încărca versiunile ReVIctory: {0}
Could not load the fix releases: {0} ||| Nu s-au putut încărca versiunile de fix: {0}
Could not load the other releases from the release page: {0} ||| Nu s-au putut încărca celelalte versiuni de pe pagina versiunilor: {0}
Could not load the saves list: {0} ||| Nu s-a putut încărca lista de salvări: {0}
Could not make the saves.old backup: {0} ||| Nu s-a putut crea copia de rezervă saves.old: {0}
Could not open the file: {0} ||| Nu s-a putut deschide fișierul: {0}
Could not read the CNF release page: {0} ||| Nu s-a putut citi pagina versiunii CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Nu s-a putut citi pagina versiunii ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Nu s-a putut citi pagina versiunii World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Nu s-au putut citi versiunile de fix: {0}
Could not start Foxhound.exe: {0} ||| Nu s-a putut porni Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Nu s-a putut porni darner.exe: {0}
Re-Save failed: {0} ||| Resalvarea a eșuat: {0}
Failed to delete Darner cache: {0} ||| Nu s-a putut șterge cache-ul Darner: {0}
Failed to delete the CNF cache: {0} ||| Nu s-a putut șterge cache-ul CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Modificările se scriu imediat în {0}. Unele se aplică de la următoarea pornire.
Not written: {0} ||| Nescris: {0}
Install failed (is the game still running?): {0} ||| Instalarea a eșuat (jocul rulează încă?): {0}
Delete failed (is the game still running?): {0} ||| Ștergerea a eșuat (jocul rulează încă?): {0}
Downloading larp.zip... ||| Se descarcă larp.zip...
Downloading victory.exe... ||| Se descarcă victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Descarcă cel mai nou leila.exe în folderul ales.
Downloads the newest victory.exe. ||| Descarcă cel mai nou victory.exe.
Deletes the victory.exe in the game folder. ||| Șterge victory.exe din folderul jocului.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Șterge victory.exe și folderul revictory din %LOCALAPPDATA% (setări, cache, salvări).
Install darner.exe first (Install last or Install old). ||| Instalați mai întâi darner.exe („Instalează ultima versiune” sau „Instalează o versiune veche”).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| „Instalează ultima versiune” descarcă cel mai nou victory.exe. „Instalează o versiune veche” vă permite să alegeți orice versiune.
No Windows fix was found in the releases. ||| Nu s-a găsit niciun fix pentru Windows în versiuni.
No darner.exe is in that folder yet. Click Install to download it there. ||| Încă nu există darner.exe în acest folder. Faceți clic pe „Instalează” pentru a-l descărca acolo.
No releases with a larp.zip were found. ||| Nu s-au găsit versiuni cu larp.zip.
No releases with a leila.exe were found. ||| Nu s-au găsit versiuni cu leila.exe.
No releases with a victory.exe were found. ||| Nu s-au găsit versiuni cu victory.exe.
Open Release ||| Deschide versiunea
Open this build's test report on portwatch-vi.xyz ||| Deschide raportul de testare al acestei versiuni pe portwatch-vi.xyz
Open this project's repository ||| Deschide depozitul acestui proiect
Opens portwatch-vi.xyz in your browser to report a test. ||| Deschide portwatch-vi.xyz în browser pentru a raporta un test.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Alegeți un victory.exe pe care l-ați pus singur la locul lui. Se consideră descărcat; versiunea lui va fi afișată ca necunoscută dacă nicio versiune nu se potrivește.
Pick an earlier release of leila.exe. ||| Alegeți o versiune anterioară a leila.exe.
Pick any ReVIctory release. ||| Alegeți orice versiune ReVIctory.
Pick any release. ||| Alegeți orice versiune.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Alegeți folderul unde se află darner.exe (folderul cu exe-ul jocului). Nu se descarcă nimic.
Stop the game before deleting ReVIctory. ||| Opriți jocul înainte de a șterge ReVIctory.
Stop the game before deleting victory.exe. ||| Opriți jocul înainte de a șterge victory.exe.
The file must be victory.exe. ||| Fișierul trebuie să fie victory.exe.
Wait until victory.exe has finished. ||| Așteptați până când victory.exe termină.
Choose the victory.exe you added yourself ||| Alegeți victory.exe-ul pe care l-ați adăugat singur
Checking victory.exe against all releases... ||| Se verifică victory.exe în raport cu toate versiunile...
Choose a release of leila.exe to download: ||| Alegeți o versiune leila.exe de descărcat:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Alegeți folderul pentru leila.exe (Leila își configurează folderul jocului la prima pornire)
Closest effort to playable ||| Cea mai apropiată încercare de jucabilitate
CNF Mods Folder ||| Folderul de moduri CNF
CNF Save folder ||| Folderul de salvări CNF
Install "{0}" into: ||| Instalează „{0}” în:
Top 10 of The race, from ||| Top 10 din The race, date de la
The options of the game's F10 menu. Each change is written to settings.ini. ||| Opțiunile din meniul F10 al jocului. Fiecare modificare se scrie în settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 afișează panoul de performanță (rata și timpul cadrelor, memoria); F10 — meniul de setări: upscaler-ul (DLSS sau FSR) cu modul și clarificarea sa, generarea de cadre (prin DLSS sau FSR) și Reflex, care se păstrează pentru următoarea pornire.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Doar la prima pornire: CNF compilează shaderele — poate dura zeci de minute (raportat 30–40 min pe o placă de 16 GB); încărcările sunt lente, nu închideți jocul. Dacă ecranul rămâne gri/inactiv după compilare, apăsați o dată Enter în fereastra jocului.
FSR 4 (experimental) ||| FSR 4 (experimental)
Graphical fidelity ||| Fidelitatea grafică
Memory use ||| Utilizarea memoriei
GPU: N/A ||| Placa video: n/d
Game executable (*.exe) ||| Executabilul jocului (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} desenează dimensiunea de intrare și o mărește la ieșire.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} desenează această dimensiune și o mărește la 1080p.
by {0} ||| de {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt nu există încă. Porniți Darner o dată: jocul îl creează.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Nu s-a putut conecta la git.gtahub.st. Este posibil ca site-ul să fie blocat în rețeaua dumneavoastră sau temporar indisponibil. Verificați conexiunea la internet (sau încercați o altă rețea), apoi reîncercați.
Check manually added CNF ||| Verifică CNF adăugat manual
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Alegeți un folder CNF-Larp pe care l-ați pus singur la locul lui. Actualizările, cache-ul comun și salvările vor folosi atunci acel folder.
Move CNF folder ||| Mută folderul CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Descarcă cel mai nou worldsmith.dll.
Original CNF Mods Folder ||| Folderul de moduri Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Modurile pentru Original CNF nu funcționează încă. Nu a fost testat.
Larpcity (Community) Mods Folder ||| Folderul de moduri Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folderul de moduri din folderul Community CNF-Larp. Launcherul îl creează dacă lipsește. Folderul nu poate fi modificat aici.
Larp-AMD Mods Folder ||| Folderul de moduri Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folderul de moduri din folderul Larp-AMD. Launcherul îl creează dacă lipsește. Folderul nu poate fi modificat aici.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instalează worldsmith.dll în runnerele alese: Darner, runnerele bazate pe Victory, Vodka, Community CNF-Larp și Larp-AMD. Original CNF nu este inclus.
Choose a World Smith Trainer VI version to download: ||| Alegeți o versiune World Smith Trainer VI de descărcat:
Install an older World Smith Trainer VI ||| Instalează o versiune mai veche de World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Nu s-au putut citi versiunile World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Nu s-a găsit nicio versiune World Smith Trainer VI cu worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Folderul de salvări Original CNF
Larpcity (Community) save folder ||| Folderul de salvări Larpcity (Community)
Phone photos ||| Poze din telefon
Export PNG ||| Exportă PNG
No phone photos found. Choose the game's storage folder. ||| Nu s-au găsit poze. Alege dosarul storage al jocului.
Cannot read this folder. Choose the game's storage folder. ||| Dosarul nu poate fi citit. Alege dosarul storage al jocului.
Cannot read this photo. Try another file or refresh. ||| Poza nu poate fi citită. Încearcă alt fișier sau reîmprospătează lista.
Could not export. Choose a new PNG file name. ||| Exportul a eșuat. Alege un nume nou pentru fișierul PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Jocul poate ignora fișierele din al doilea folder saves. Fă o copie de siguranță a ambelor foldere înainte de a face modificări.
Gimzzy save folder ||| Folderul de salvări Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Nu a fost găsit încă. Porniți Gimzzy o dată, ca să se creeze folderul data\TITLE_ID\saves, apoi apăsați „Reîmprospătează”.
Achievements ||| Realizări
Only IDs and progress recorded on this PC are available. ||| Sunt disponibile doar ID-urile și progresul înregistrate pe acest PC.
Recorded {0} · Completed {1} ||| Înregistrate {0} · Finalizate {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Nu există încă progres local. LarpCity v1.3.1 și versiunile anterioare nu înregistrează realizări.
Some records could not be read. Check the data folder and refresh. ||| Unele înregistrări nu au putut fi citite. Verifică folderul de date și reîmprospătează lista.
Choose data folder ||| Alege folderul de date
Larp-AMD save folder ||| Folderul de salvări Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat în folderul CNF-Larp-Community: data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat în folderul CNF-Larp-AMD: data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| „Instalează” descarcă versiunea zip de pe git.gtahub.st/github/iceboerg00--larp-amd, apoi rulează configure.cmd în jurnalul de mai jos. „Joacă” rulează series-s.cmd sau series-x.cmd.
Original CNF ||| Original CNF
original CNF build ||| versiune originală CNF
Community CNF-Larp ||| Community CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp comunitar pentru plăcile AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| „Instalează” descarcă versiunea nvidia-FULL sau amd-FULL de pe github.com/larpcity/larp, apoi rulează configure.cmd în jurnalul de mai jos. „Joacă” rulează series-s.cmd sau series-x.cmd.
Broken for now. It will be fixed later. ||| Momentan nu funcționează. Va fi reparat ulterior.
Please continue from the log below. ||| Vă rugăm să continuați din jurnalul de mai jos.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| „Instalează” descarcă larp.zip, îl dezarhivează, apoi rulează configure.cmd în jurnalul de mai jos. „Joacă” rulează series-s.cmd sau series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Setați mai întâi Folderul jocului în Setări. configure.cmd îl cere ca prima întrebare.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Descărcați-l manual și configurați-l alegând folderul CNF cu pictograma roată din dreapta sus.
(please extract the file from the zip) ||| (vă rugăm să extrageți fișierul din arhiva zip)
Set default folder ||| Setează folderul implicit
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Folosește din nou folderul standard CNF-Larp din AppData. Fișierele nu sunt mutate.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Mută întregul folder CNF-Larp într-un alt loc. Actualizările, cache-ul comun și salvările vor folosi atunci noul loc.
Choose the CNF-Larp folder ||| Alegeți folderul CNF-Larp
Choose where to move CNF-Larp ||| Alegeți unde să mutați CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Acest folder nu pare a fi CNF-Larp. Alegeți folderul care conține bin\larp.exe, series-s.cmd sau series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Folderul CNF-Larp va fi mutat într-un loc nou. Mutarea poate strica setările sistemului care indică spre vechiul folder, de exemplu comenzile rapide sau legăturile. Continuați cu atenție?
CNF is not installed here, so there is nothing to move. ||| CNF nu este instalat aici, deci nu există nimic de mutat.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Există deja un folder numit CNF-Larp în {0}. Alegeți alt loc.
Could not move CNF-Larp: {0} ||| Nu s-a putut muta CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp a fost mutat în: {0}
Pick a place outside the CNF-Larp folder. ||| Alegeți un loc în afara folderului CNF-Larp.
Preparing the move... ||| Se pregătește mutarea...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Se mută CNF-Larp: {0}% ({1} din {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat în folderul CNF-Larp: data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folderul de moduri din folderul CNF-Larp. Launcherul îl creează dacă lipsește. Folderul nu poate fi modificat aici.
Export/Import ▾ ||| Export/import ▾
Export a save from this PC into a local zip, or import one back. ||| Exportați o salvare de pe acest PC într-o arhivă zip locală sau importați una înapoi.
Data is fetched live from ||| Datele sunt preluate în timp real de la
A new release is available ({0} -> {1}). Click Install to update. ||| Este disponibilă o versiune nouă ({0} -> {1}). Faceți clic pe „Instalează” pentru a actualiza.
by ReTerryDavis ||| de ReTerryDavis
by TrustNo1-Coder ||| de TrustNo1-Coder
by recklessfish ||| de recklessfish
by readmet3xt-lab ||| de readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Please select the required information from the log. ||| Vă rugăm să selectați informațiile necesare din jurnal.
Choose the Game Folder and the Game Executable in Settings first. ||| Alegeți mai întâi Folderul jocului și Executabilul jocului în Setări.
A folder named {0} already exists in {1}. Pick another place. ||| Există deja un folder numit {0} în {1}. Alegeți alt loc.
Could not rename the folder to CNF-Larp: {0} ||| Nu s-a putut redenumi folderul în CNF-Larp: {0}
Setup completed. ||| Configurarea s-a încheiat.
Failed to delete the {0} cache: {1} ||| Nu s-a putut șterge cache-ul {0}: {1}
Wait until the CNF runner has finished, then delete it. ||| Așteptați până când runnerul CNF termină, apoi ștergeți-l.
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| Există deja un folder numit CNF-Larp în {0}. Redenumiți-l sau mutați-l mai întâi.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp a fost copiat în {0}, iar CNF folosește acum acel folder. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| Ștergeți {0}? Întregul său folder va fi eliminat, inclusiv tot ce este salvat în el.
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Adaugă un folder local
CNF-Larp was copied to  ||| CNF-Larp a fost copiat în 
Change Console ||| Schimbă consola
Controller Navigation: OFF ||| Navigare cu controlerul: DEZACTIVATĂ
Controller Navigation: ON ||| Navigare cu controlerul: ACTIVATĂ
Cool Start failed:  ||| Pornirea curată a eșuat: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| „Pornirea curată” va șterge toate runnerele instalate (Victory / XCL), cache-ul pipeline-urilor/shaderelor și va reseta fișierele locale ale Americas Launcher.\n\nSigur doriți să începeți de la zero?
Could not check the release page:  ||| Nu s-a putut verifica pagina versiunii: 
Could not delete darner.exe:  ||| Nu s-a putut șterge darner.exe: 
Could not delete everything about ReVIctory:  ||| Nu s-a putut șterge tot ce ține de ReVIctory: 
Could not delete everything about darner:  ||| Nu s-a putut șterge tot ce ține de darner: 
Could not delete everything:  ||| Nu s-a putut șterge tot: 
Could not delete the save: {0} ||| Nu s-a putut șterge salvarea: {0}
Could not delete victory.exe:  ||| Nu s-a putut șterge victory.exe: 
Could not install World Smith Trainer VI:  ||| Nu s-a putut instala World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Nu s-au putut încărca celelalte versiuni de pe pagina versiunii: 
Could not make the saves.old backup:  ||| Nu s-a putut crea copia de rezervă saves.old: 
Could not move CNF-Larp:  ||| Nu s-a putut muta CNF-Larp: 
Could not move everything:  ||| Nu s-a putut muta tot: 
Could not move the file:  ||| Nu s-a putut muta fișierul: 
Could not open browser:  ||| Nu s-a putut deschide browserul: 
Could not open the file:  ||| Nu s-a putut deschide fișierul: 
Could not open the folder:  ||| Nu s-a putut deschide folderul: 
Could not read the World Smith Trainer VI release page:  ||| Nu s-a putut citi pagina versiunii World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Nu s-au putut citi versiunile World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Nu s-a putut redenumi folderul în CNF-Larp: 
Could not start darner.exe:  ||| Nu s-a putut porni darner.exe: 
Delete everything in the mods folder of  ||| Ștergeți tot din folderul de moduri al 
Delete the selected local save. GitHub saves cannot be deleted. ||| Ștergeți salvarea locală selectată. Salvările de pe GitHub nu pot fi șterse.
Delete this local save? This cannot be undone. ||| Ștergeți această salvare locală? Acțiunea nu poate fi anulată.
Delete worldsmith.dll from:  ||| Ștergeți worldsmith.dll din: 
Deleted {0}. ||| Șters: {0}.
Failed to delete Darner cache:  ||| Nu s-a putut șterge cache-ul Darner: 
Failed to delete pipeline cache:  ||| Nu s-a putut șterge cache-ul pipeline-urilor: 
Folders ||| Foldere
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat în folderul CNF-Larp: data\&lt;TITLE_ID&gt;\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat în folderul CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat în folderul CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Install failed:  ||| Instalarea a eșuat: 
Launcher Language ||| Limba launcherului
Move folder ||| Mută folderul
Shared saves ||| Salvări partajate
Share progress across runners and keep each runner’s original saves. ||| Partajează progresul între runnere și păstrează salvările originale ale fiecăruia.
Sharing with {0} ||| Progres partajat cu {0}
Shared progress is kept. Turn on to resume or change runners. ||| Progresul partajat este păstrat. Activează partajarea pentru a continua sau a schimba runnerele.
Shared save folder ||| Dosarul salvărilor partajate
View saves ||| Vezi salvările
Choose runners ||| Alege runnerele
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Alege cel puțin două runnere pentru același joc. Toate salvările din runnerul de pornire vor fi copiate.
Use compatible save versions. The launcher does not merge or convert saves. ||| Folosește versiuni de salvări compatibile. Launcherul nu combină și nu convertește salvările.
Start here ||| Începe aici
Turn on ||| Activează
Resume shared saves ||| Reia salvările partajate
Choose at least two runners. Progress made while sharing was off stays separate. ||| Alege cel puțin două runnere. Progresul făcut când partajarea era dezactivată rămâne separat.
Resume ||| Reia
No readable saves ||| Nu există salvări care pot fi citite
Different game title. ||| Alt joc.
Start two runners for the same game and save in at least one of them. ||| Pornește două runnere pentru același joc și salvează în cel puțin unul dintre ele.
Last saved by {0} ||| Ultima salvare cu {0}
Unknown runner ||| Runner necunoscut
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Restabilești salvările originale ale fiecărui runner? Progresul partajat va rămâne în acest dosar.
Could not read shared saves. Check the folder and refresh. ||| Nu s-au putut citi salvările partajate. Verifică dosarul și reîmprospătează lista.
Finish the interrupted move or restore before playing. ||| Înainte de a juca, finalizează mutarea sau restaurarea întreruptă.
Turn off sharing to finish restoring the original saves. ||| Dezactivează partajarea pentru a termina restaurarea salvărilor originale.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows nu a putut schimba folderul de salvări pentru {0}. Închide filele din Explorer și aplicațiile care folosesc folderele de salvări sau subfolderele acestora, apoi încearcă din nou.
Close the game and wait for save or folder operations to finish first. ||| Închide jocul și așteaptă finalizarea operațiilor cu salvări sau dosare.
The selected runner folder or its shared link changed. ||| Dosarul runnerului selectat sau legătura sa către salvările partajate s-a schimbat.
A saved original already exists. ||| Există deja o copie a salvărilor originale.
Shared save backups ||| Copii ale salvărilor partajate
Move back to the default folder ||| Mută înapoi în folderul implicit
Move shared saves to this folder? ||| Muți salvările partajate în acest folder?
Private saves and backup history will stay where they are. ||| Salvările private și istoricul copiilor de siguranță vor rămâne la locul lor.
Restore the shared backup from {0}? ||| Restaurezi copia partajată din {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Progresul partajat va fi înlocuit pentru toți executanții participanți. Lansatorul va verifica mai întâi o copie de siguranță. Salvările private rămân neschimbate.
Shared saves and the best independent save each get {0} backup slots. ||| Salvările partajate și cea mai bună salvare independentă au fiecare câte {0} locuri pentru copii de siguranță.
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense (USB sau Bluetooth). Navighează cu butoanele direcționale sau maneta stângă, selectează cu A/×, revino cu B/○, schimbă pagina cu LB/RB sau L1/R1 și pornește rapid cu Start/Options. Navigarea se întrerupe în timpul jocului.
New ||| Nou
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Nu a fost găsit încă. Porniți CNF o dată, ca să se creeze folderul data\\TITLE_ID\\saves, apoi apăsați „Reîmprospătează”.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Pot fi șterse doar salvările locale. Salvările de pe GitHub nu sunt afectate.
Open this runner's GitHub page in your browser. ||| Deschideți pagina GitHub a acestui runner în browser.
Quit ||| Ieșire
Re-Save brings back the saves from before Install for:  ||| „Resalvează” readuce salvările de dinainte de instalare pentru: 
Re-Save failed:  ||| Resalvarea a eșuat: 
Select Version (+ Pre-Release) ||| Selectează versiunea (toate)
Show Runners Name: ON ||| Afișează numele runnerului: ACTIVAT
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Afișează numele runnerului pe Discord cât timp rulează un joc. Dezactivați pentru a afișa doar GTA VI.
Some files could not be deleted:\n ||| Unele fișiere nu au putut fi șterse:\n
Stable Last ||| Ultima stabilă
Start  ||| Pornește 
Streamline folder (bin\\x64) ||| Folderul Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Versiunea de consolă selectată aici va fi salvată, iar lansările următoare vor porni direct consola aleasă. Această opțiune poate fi modificată ulterior din setările din dreapta sus ale Quick Play.
The folder must be named \ ||| Folderul trebuie să se numească \
This deletes darner.exe and the whole folder  ||| Se va șterge darner.exe și întregul folder 
This deletes victory.exe and the whole folder  ||| Se va șterge victory.exe și întregul folder 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Acest folder nu pare a fi CNF-Larp. Alegeți folderul care conține bin\\larp.exe, series-s.cmd sau series-x.cmd.
Update Available ||| Actualizare disponibilă
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Salvarea dumneavoastră curentă a fost păstrată într-un folder de rezervă numit saves.old, lângă folderul saves, pentru: 
Your own extra arguments and environment variables for each runner. ||| Argumentele suplimentare și variabilele de mediu proprii pentru fiecare runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe trebuie descărcat în folderul unde se află fișierele jocului și exe-ul jocului 
soon ||| în curând
•  Adding OptiScaler will be available from the mod list. ||| •  Adăugarea OptiScaler va fi disponibilă din lista de moduri.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  Configurare mai ușoară: va fi adăugat un ghid de început, ca utilizatorii noi să pornească mai repede.
•  Larp-AMD in CNF ||| •  Larp-AMD în CNF
•  Larpcity in CNF ||| •  Larpcity în CNF
•  Original CNF in CNF ||| •  Original CNF în CNF
•  Quick Play will be more useful and better looking. ||| •  Quick Play va fi mai util și mai plăcut vizual.
•  The Mods section will be improved and its mod list expanded. ||| •  Secțiunea Moduri va fi îmbunătățită, iar lista de moduri va fi extinsă.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  Vor fi adăugate runnerele Vodka, Larp-dilih și Gimzzy.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  Doriți o limbă nouă în launcher? Trimiteți solicitarea de limbă prin linkul „Întrebări și solicitări” din stânga jos.
# Other
Delete winmm.dll from: {0}? Other mods are not touched. ||| Ștergeți winmm.dll din: {0}? Celelalte moduri nu sunt atinse.
# Newer launcher text that the other languages do not translate yet
Output ||| Ieșire
Other ||| Altele
Mouse ||| Mouse
Camera ||| Cameră
Vehicle ||| Vehicul
Controller ||| Controler
Bindings ||| Asocieri
Other controls ||| Alte comenzi
HUD and stats ||| HUD și statistici
On-screen indicators ||| Indicatoare pe ecran
Performance panels ||| Panouri de performanță
Small panel ||| Panou mic
Memory budgets ||| Bugete de memorie
Pipeline cache ||| Cache pipeline
Upscaling ||| Mărire imagine
Detail ||| Detaliu
Frames ||| Cadre
Compatibility mods ||| Moduri de compatibilitate
Latency ||| Latență
Shadows ||| Umbre
Textures ||| Texturi
Water and volumetrics ||| Apă și efecte volumetrice
Untested: read by the title, their effect here is not known ||| Netestat: citite de joc, efectul lor aici nu este cunoscut
Movement and interaction ||| Deplasare și interacțiune
Combat ||| Luptă
Driving ||| Conducere
Aircraft ||| Aeronave
Camera and puzzles ||| Cameră și puzzle-uri
D-pad and menus ||| Cruce și meniuri
Folder: {0} ||| Folder: {0}
Folder not found ||| Folderul nu a fost găsit
Build: {0} ||| Versiune: {0}
xbs_logo_480.png was not found in the Game Folder. ||| xbs_logo_480.png nu a fost găsit în Folderul jocului.
The game reads these changes at its next start. Title settings: {0} ||| Jocul citește aceste modificări la următoarea pornire. Setările jocului: {0}
Windows HDR is off or unavailable on {0}. ||| Windows HDR este dezactivat sau indisponibil pe {0}.
{0} does not support HDR in its current configuration. ||| {0} nu acceptă HDR în configurația actuală.
Windows display information is unavailable. Manual HDR settings are available. ||| Informațiile despre afișaj din Windows nu sunt disponibile. Setările HDR manuale sunt disponibile.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| „Instalează” descarcă versiunea nvidia-FULL sau amd-FULL de pe git.gtahub.st/gamingwithhomie69/larpcity, apoi rulează configure.cmd în jurnalul de mai jos. „Joacă” rulează series-s.cmd sau series-x.cmd.
# The CNF (LarpCity) settings panel
Small ||| Mic
Classic PC (default) ||| PC clasic (implicit)
Modern PC ||| PC modern
Custom ||| Personalizat
Menu style ||| Stilul meniului
Appearance of the F10 menu. ||| Aspectul meniului F10.
Menu background transparency (%) ||| Transparența fundalului meniului (%)
Amount of the game visible behind the new menu. ||| Cât din joc se vede în spatele noului meniu.
Menu text size ||| Dimensiunea textului din meniu
Text and button size in the new menu. ||| Dimensiunea textului și a butoanelor din noul meniu.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| Consola implicită pentru runner. Butoanele launcherului „Joacă Series S” și „Joacă Series X” aleg consola corespunzătoare.
Window mode ||| Modul fereastră
Window mode at startup. ||| Modul fereastră la pornire.
Stretch to the window ||| Întinde pe fereastră
Stretch the picture to fill the window. ||| Întinde imaginea pentru a umple fereastra.
Input mode ||| Modul de introducere
Automatic, mouse and keyboard, or gamepad. ||| Automat, mouse și tastatură sau gamepad.
Button icons ||| Pictogramele butoanelor
Choose which button icons the game displays. ||| Alegeți ce pictograme de butoane afișează jocul.
DualSense adaptive triggers ||| Trăgaci adaptivi DualSense
Enable adaptive trigger effects on DualSense controllers. ||| Activează efectele trăgacilor adaptivi pe controlerele DualSense.
DualSense trigger intensity ||| Intensitatea trăgacilor DualSense
Force applied by DualSense adaptive triggers. ||| Forța aplicată de trăgacii adaptivi DualSense.
DualSense light bar ||| Bara luminoasă DualSense
Follow the game or use a fixed lightbar color. ||| Urmărește jocul sau folosește o culoare fixă pentru bara luminoasă.
DualSense USB haptics ||| Haptică USB DualSense
Send haptic audio to the USB controller. ||| Trimite audio haptic către controlerul USB.
DualSense haptics gain ||| Amplificarea hapticii DualSense
Gain applied to the controller haptics. ||| Amplificarea aplicată hapticii controlerului.
Frame generation pacing ||| Ritmul generării de cadre
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| Alegeți ritmul LarpCity sau Streamline pentru generarea de cadre NVIDIA.
Enable the installed multi-frame generation unlocker. ||| Activează deblocatorul instalat pentru generarea multicadre.
Start-up advice ||| Sfaturi la pornire
Check memory speed and shader heap at startup. ||| Verifică viteza memoriei și heap-ul de shadere la pornire.
Performance panel at start (F9) ||| Panoul de performanță la pornire (F9)
Start with no panel, a small panel, or the medium panel. ||| Pornește fără panou, cu un panou mic sau cu cel mediu.
Panels size ||| Dimensiunea panourilor
Size of the performance panel. ||| Dimensiunea panoului de performanță.
Panel corner ||| Colțul panoului
Position of the performance panel. ||| Poziția panoului de performanță.
Panel background ||| Fundalul panoului
Opacity of the panel background. ||| Opacitatea fundalului panoului.
Panel colour ||| Culoarea panoului
Color of the panel background. ||| Culoarea fundalului panoului.
Frame time and 1% low ||| Timp per cadru și 1% low
Show frame time and 1% low in the small performance panel. ||| Afișează timpul per cadru și 1% low în panoul mic de performanță.
Start the game once to generate its title settings. ||| Porniți jocul o dată pentru a genera setările sale.
Could not read settings: {0} ||| Nu s-au putut citi setările: {0}
Turn on Windows HDR first. Applies at the next launch. ||| Activați mai întâi HDR în Windows. Se aplică la următoarea lansare.
Enable HDR10 ||| Activează HDR10
Game monitor ||| Monitorul pentru joc
Move the game window to this display after launch and use its HDR brightness values. ||| Mută fereastra jocului pe acest afișaj după lansare și folosește valorile sale de luminozitate HDR.
Peak luminance (nits) ||| Luminanța de vârf (nits)
HUD paper white (nits) ||| Alb-hârtie pentru HUD (nits)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| Windows completează automat această valoare. Salvați o valoare între {0} și {1} pentru a o suprascrie.
Use the current display value ||| Folosește valoarea curentă a afișajului
Could not save the monitor name: {0} ||| Nu s-a putut salva numele monitorului: {0}
{0} · Windows HDR on ||| {0} · Windows HDR activat
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · Windows HDR activat · vârf Windows {1} nits
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · Windows HDR activat · vârf Windows {1} nits · alb SDR {2} nits
{0} · Windows HDR on · Windows peak unavailable ||| {0} · Windows HDR activat · vârf Windows indisponibil
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · Windows HDR activat · vârf Windows indisponibil · alb SDR {1} nits
Enter a whole number from {0} to {1}. ||| Introduceți un număr întreg între {0} și {1}.
Active streaming budget: {0} MB (package) ||| Bugetul activ de streaming: {0} MB (pachet)
Active streaming budget: {0} MB (F10) ||| Bugetul activ de streaming: {0} MB (F10)
Active streaming budget: console default ||| Bugetul activ de streaming: implicit pentru consolă
The Series S and X scripts take their frame-rate cap from options.ini. ||| Scripturile Series S și X preiau limita ratei de cadre din options.ini.
Package streaming budget (MB) ||| Bugetul de streaming al pachetului (MB)
Default uses the F10 streaming budget. ||| Implicit folosește bugetul de streaming F10.
Used when the package budget is default. Choose default to clear the F10 override. ||| Se folosește când bugetul pachetului este implicit. Alegeți „implicit” pentru a șterge suprascrierea F10.
The F10 streaming budget changed. Reopen settings. ||| Bugetul de streaming F10 s-a schimbat. Redeschideți setările.
The installed launch.ps1 sets LARP_{0} to {1}. ||| Fișierul launch.ps1 instalat setează LARP_{0} la {1}.
GPU memory budget (MiB) ||| Bugetul de memorie GPU (MiB)
1 to 1048576. Leave blank for the system budget. ||| De la 1 la 1048576. Lăsați gol pentru bugetul sistemului.
Saved. ||| Salvat.
The saved game monitor ||| Monitorul salvat pentru joc
{0} (runner default) ||| {0} (implicit pentru runner)
{0} is unavailable. Using {1} until it reconnects. ||| {0} nu este disponibil. Se folosește {1} până la reconectare.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| LarpCity v1.3.0 trece pe SDR cât timp Windows HDR este dezactivat pe prima ieșire ({0}).
Larp (shader heap) ||| Larp (heap de shadere)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| „Aplică” atribuie larp.exe la „{0}” și modifică heap-ul pentru fiecare aplicație care folosește acest profil.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| Profilul NVIDIA „{0}”. Modificările se aplică fiecărei aplicații care folosește acest profil.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| „Aplică” actualizează atât „{0}”, cât și „{1}”. Modificările se aplică fiecărei aplicații care folosește unul dintre aceste profiluri.
Move forward / Gas ||| Înainte / Accelerație
Move backward / Brake ||| Înapoi / Frână
Move left / Steer left ||| Stânga / Direcție stânga
Move right / Steer right ||| Dreapta / Direcție dreapta
Jump / Confirm (A) ||| Săritură / Confirmare (A)
Melee (X) ||| Corp la corp (X)
Crouch / Back (B) ||| Ghemuire / Înapoi (B)
Enter / Hijack (Y) ||| Intră / Furtul vehiculului (Y)
Interact (D-pad Right) ||| Interacțiune (cruce dreapta)
Weapon wheel (LB) ||| Roata armelor (LB)
Cover / Next inventory (RB) ||| Adăpost / Următorul obiect (RB)
Sprint / Horn (LS) ||| Sprint / Claxon (LS)
Look behind (RS) ||| Privește în spate (RS)
Focus / Special (LS+RS) ||| Concentrare / Special (LS+RS)
Pause / Menu (Start) ||| Pauză / Meniu (Start)
Camera / View (Back) ||| Cameră / Vizualizare (Back)
D-pad Up (Phone) ||| Cruce sus (telefon)
Shoot fallback (RT) ||| Tragere de rezervă (RT)
Aim fallback (LT) ||| Țintire de rezervă (LT)
Driving handbrake (A) ||| Frâna de mână (A)
Mouse -> Right stick ||| Mouse -> joystick dreapta
Walk (hold) ||| Mers (ținere apăsat)
Horn (in vehicle) ||| Claxon (în vehicul)
Radio / vehicle menu (in vehicle) ||| Radio / meniul vehiculului (în vehicul)
Headlights (in vehicle) ||| Faruri (în vehicul)
Puzzle drag: left stick (hold) ||| Tragere în puzzle: joystick stânga (ținere apăsat)
Puzzle drag: right stick (R icon) ||| Tragere în puzzle: joystick dreapta (pictograma R)
Aircraft: throttle up / climb ||| Aeronavă: accelerație / urcare
Aircraft: throttle down / descend ||| Aeronavă: decelerație / coborâre
Aircraft: yaw left (X) ||| Aeronavă: rotire la stânga (X)
Aircraft: yaw right (B) ||| Aeronavă: rotire la dreapta (B)
Aircraft: pitch forward (nose down) ||| Aeronavă: tangaj înainte (nasul în jos)
Aircraft: pitch back (nose up) ||| Aeronavă: tangaj înapoi (nasul în sus)
Aircraft: roll left ||| Aeronavă: ruliu la stânga
Aircraft: roll right ||| Aeronavă: ruliu la dreapta
Aircraft: fire (RB) ||| Aeronavă: foc (RB)
Aircraft: landing gear (L3) ||| Aeronavă: trenul de aterizare (L3)
Additional melee key (X) ||| Tastă suplimentară pentru corp la corp (X)
Confirm (A) ||| Confirmă (A)
Cancel (B) ||| Anulează (B)
Pause (Start) ||| Pauză (Start)
Map (Start) ||| Hartă (Start)
Unknown controls profile. ||| Profil de comenzi necunoscut.
This action accepts one key or mouse button. ||| Această acțiune acceptă o singură tastă sau un buton al mouse-ului.
Bindings changed on disk. Reopen the settings and try again. ||| Asocierile s-au schimbat pe disc. Redeschideți setările și încercați din nou.
Enter a recognized key, record a key or mouse button, or enter none. ||| Introduceți o tastă recunoscută, înregistrați o tastă sau un buton al mouse-ului, ori introduceți none.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| Modifică profilul driverului NVIDIA pentru larp.exe. Windows cere acces de administrator când aplicați o modificare.
Apply ||| Aplică
Reading NVIDIA driver profile... ||| Se citește profilul driverului NVIDIA...
Current: {0} MiB ||| Curent: {0} MiB
Current: driver default (512 MiB) ||| Curent: implicit pentru driver (512 MiB)
Could not start LarpCity. ||| Nu s-a putut porni LarpCity.
Choose the folder for FoxHound ||| Alegeți folderul pentru FoxHound
Choose the folder with your game files and victory.exe ||| Alegeți folderul cu fișierele jocului și victory.exe
Choose the new folder ||| Alegeți folderul nou
{0} already exists in that folder. Remove it or pick another folder. ||| {0} există deja în acest folder. Ștergeți-l sau alegeți alt folder.
Choose the new folder for FoxHound ||| Alegeți folderul nou pentru FoxHound
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| Închideți LarpCity pentru a salva comenzile aici sau modificați-le din meniul F10 al jocului.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| Versiunea instalată de LarpCity s-a schimbat. Redeschideți setările înainte de a salva asocierile.
Controls profile ||| Profilul de comenzi
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| „PC clasic” și „PC modern” aplică presetări. Salvarea unei asocieri modificate trece pe „Personalizat” și păstrează celelalte asocieri.
Enable mouse and keyboard ||| Activează mouse-ul și tastatura
Mouse sensitivity ||| Sensibilitatea mouse-ului
Invert mouse Y axis ||| Inversează axa Y a mouse-ului
Invert mouse wheel ||| Inversează rotița mouse-ului
Auto-center the camera when driving ||| Centrare automată a camerei la conducere
Keyboard driving ||| Conducere cu tastatura
Walking speed ||| Viteza de mers
Left-click melee ||| Corp la corp cu clic stânga
Aim-down-sights sensitivity ||| Sensibilitatea la țintire
Stick drag range ||| Domeniul de tragere al joystickului
Mouse flight controls ||| Comenzi de zbor cu mouse-ul
The control changed on disk. Reopen settings. ||| Comanda s-a schimbat pe disc. Redeschideți setările.
Used when Input mode is Auto. ||| Se folosește când modul de introducere este „Automat”.
Enter {0} from {1} to {2}. ||| Introduceți {0} între {1} și {2}.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| Fiecare tastă sau buton al mouse-ului din listă declanșează această acțiune. Separați alternativele prin virgule.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} Introduceți none pentru a șterge.
Replace ||| Înlocuiește
Record ||| Înregistrează
Record a new binding. ||| Înregistrează o asociere nouă.
Add key ||| Adaugă tastă
Keep the current bindings and record another. ||| Păstrează asocierile curente și înregistrează încă una.
Revert edit ||| Anulează modificarea
Restore this binding’s last saved keys. ||| Restabilește ultimele taste salvate ale acestei asocieri.
Unsaved binding discarded. ||| Asocierea nesalvată a fost anulată.
Press a key or mouse button. Esc cancels. ||| Apăsați o tastă sau un buton al mouse-ului. Esc anulează.
Press input… ||| Apăsați o tastă…
HDR10 output ||| Ieșire HDR10
# Launcher 2.7.0
Load mods ||| Încarcă modurile
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| Încarcă toate DLL-urile din folderul de moduri Darner la următoarea pornire a jocului. Păstrați în acel folder doar modurile în care aveți încredere.
Coming soon ||| În curând
Runtime ||| Runtime
Game ||| Joc
Game settings: to change the game's settings, press F10 in the game. ||| Setările jocului: pentru a le modifica, apăsați F10 în joc.
Before you start the game, press Runtime and download the required files. ||| Înainte de a porni jocul, apăsați „Runtime” și descărcați fișierele necesare.
Default (the game's saved setting) ||| Implicit (setarea salvată a jocului)
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Descărcați fișierele runtime (DLSS, Streamline, FSR, ...) lângă vodka.exe.
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Versiunea de consolă selectată aici va fi salvată, iar lansările următoare vor porni direct consola aleasă. Această opțiune poate fi modificată ulterior din setările din dreapta sus ale cardului Quick Play.
•  Vodka (Inside of Launch page) ||| •  Vodka (în pagina „Lansare”)
•  Larpcity in Larp-CNF ||| •  Larpcity în Larp-CNF
•  Original CNF in Larp-CNF ||| •  Original CNF în Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD în Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  Interfața va fi complet schimbată și mutată într-una mai modernă.
•  Larp-dilih and Gimzzy runners will be added. ||| •  Vor fi adăugate runnerele Larp-dilih și Gimzzy.
Vodka Save folder ||| Folderul de salvări Vodka
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Pentru Darner, activați modurile când vi se cere în timpul instalării. Puteți modifica și „Încarcă modurile” din Setările jocului → Alte setări → Instrumente. Reporniți jocul, apoi apăsați F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. ID-ul titlului este diferit pe fiecare computer, așa că launcherul îl caută pentru dumneavoastră. Folderul nu poate fi modificat aici.
# Text no other language translates yet
Show Runners Name: OFF ||| Afișează numele runnerului: DEZACTIVAT
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png nu a fost găsit în Folderul jocului.
Collapse menu ||| Restrânge meniul
Expand menu ||| Extinde meniul
General ||| General
Library ||| Bibliotecă
More ||| Mai mult
Show runner pages ||| Arată paginile runnerelor
Hide runner pages ||| Ascunde paginile runnerelor
Latest ||| Cea mai nouă
Contributors ||| Contribuitori
release ||| versiune
releases ||| versiuni
Newer ||| Mai noi
Older ||| Mai vechi
change ||| modificare
changes ||| modificări
areas ||| secțiuni
fix ||| Remediere
fixes ||| remedieri
New Custom Runner ||| Runner personalizat nou
{0}: settings ||| {0}: setări
Add runner ||| Adaugă runner
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runnerele pe care le-ai adăugat din lista Lansare. Introdu URL-ul depozitului GitHub fără „.git” la final. Exemplu: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Numele și URL-ul lui sunt șterse. Fișierele instalate se păstrează.
GitHub repository URL ||| URL-ul depozitului GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Exemplu: https://github.com/Marvisak/VIctory (fără „.git” la final)
Progress and logs for {0} are on its page. ||| Progresul și jurnalele pentru {0} sunt pe pagina sa.
Quit Americas Launcher? ||| Închizi Americas Launcher?
Runners & Storage ||| Runnere și stocare
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Verifică folders.txt și finalizează orice mutare de dosar în așteptare în Darner, apoi reîmprospătează pagina.
Check the Vodka data folder in Launch Options before managing saves. ||| Verifică folderul de date Vodka în opțiunile de pornire înainte de a gestiona salvările.
Limit startup update checks to once every 10 hours ||| Verifică actualizările la pornire cel mult o dată la 10 ore
Uninstall Darner… ||| Dezinstalează Darner…
Uninstall ReVIctory… ||| Dezinstalează ReVIctory…
Saves, data and mods are kept by default. ||| Salvările, datele și modurile se păstrează implicit.
Delete only {0}? Other files are kept. ||| Ștergi doar {0}? Celelalte fișiere se păstrează.
Remove {0} and its local files? The game folder is kept. ||| Elimini {0} și fișierele locale? Folderul jocului se păstrează.
Clear this box to also delete saves, data and mods. ||| Debifează această casetă pentru a șterge și salvările, datele și modurile.
Keep saves, data and mods ||| Păstrează salvările, datele și modurile
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Elimini doar bin\larp.exe? Celelalte fișiere din acest dosar personalizat vor fi păstrate.
Launcher updates ||| Actualizări ale launcherului
Yes ||| Da
No ||| Nu
Adding OptiScaler will be available from the mod list. ||| Adăugarea OptiScaler va fi disponibilă din lista de moduri.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Configurare mai ușoară: va fi adăugat un ghid de început, ca utilizatorii noi să pornească mai repede.
Quick Play will be more useful and better looking. ||| Quick Play va fi mai util și va arăta mai bine.
The Mods section will be improved and its mod list expanded. ||| Secțiunea Moduri va fi îmbunătățită, iar lista de moduri extinsă.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Vor fi adăugate runnerele Vodka, Larp-dilih și Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Vrei o limbă nouă în launcher? Trimite cererea prin linkul de întrebări și solicitări din stânga jos.
Add Custom Runner ||| Adaugă runner personalizat
Add to favourites ||| Adaugă la favorite
Remove from favourites ||| Elimină din favorite
Remove this custom runner? ||| Elimini acest runner personalizat?
Open page ||| Deschide pagina
Installed ||| Instalat
Has its own page: Launch > {0} ||| Are propria pagină: Lansare > {0}
Settings on its own page ||| Setările sunt pe propria pagină
Open its page: settings, updates and the log. ||| Deschide pagina sa: setări, actualizări și jurnal.
Game Settings ||| Setările jocului
Vodka (Inside of Launch page) ||| Vodka (în pagina Lansare)
Larpcity in Larp-CNF ||| Larpcity în Larp-CNF
Original CNF in Larp-CNF ||| Original CNF în Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD în Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| Interfața va fi schimbată complet, într-una mai modernă.
Larp-dilih and Gimzzy runners will be added. ||| Vor fi adăugate runnerele Larp-dilih și Gimzzy.
Error fix ||| Remediere erori
Open the LarpCity error guide ||| Deschide ghidul de erori LarpCity
Română ||| Română
Install Stable ||| Instalează Stable
Install Experimental ||| Instalează Experimental
The commit of the latest GitHub release (recommended). ||| Commit-ul ultimei versiuni de pe GitHub (recomandat).
The latest commit of the development branch. May be unstable. ||| Ultimul commit al ramurii de dezvoltare. Poate fi instabil.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Deschide pagina GitHub a Vodka în browser.
Select Version ||| Alegeți versiunea
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Alegeți orice versiune GitHub, inclusiv pre-lansări. Commit-ul ei este descărcat și compilat.
Checks whether a newer release or commit is available. ||| Verifică dacă există o versiune sau un commit mai nou.
New source is downloaded. Build it to get vodka.exe. ||| S-a descărcat cod nou. Compilați-l pentru a obține vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Doar la prima pornire: Vodka compilează shaderele — poate dura zeci de minute (circa 30–40 min raportate pe o placă de 16 GB); încărcările sunt lente, nu-l închideți. Dacă ecranul rămâne gri sau inactiv după compilare, apăsați o dată Enter în fereastra jocului.
Larpcity in Larp Based ||| Larpcity în Larp Based
Original CNF in Larp Based ||| CNF original în Larp Based
Larp-AMD in Larp Based ||| Larp-AMD în Larp Based
Built from source (Stable or Select Version) ||| Compilat din sursă (stabilă sau versiunea aleasă)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF bazat pe Larp
Vodka Mods Folder ||| Folderul de moduri Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Folderul de moduri din folderul Vodka (%LOCALAPPDATA%\larp\mods implicit). Vodka încarcă fiecare .dll și .asi din el la următoarea pornire. Încarcă și modurile din folderul mods de lângă vodka.exe, care nu este afișat aici. Folderul nu poate fi schimbat aici.
Gimzzy Mods Folder ||| Folderul de moduri Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Folderul de moduri din folderul Gimzzy. Lansatorul nu îl creează. Folderul nu poate fi schimbat aici.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy nu încarcă încă moduri. Fișierele din acest folder nu au niciun efect.
Pipeline / shared cache for Vodka ||| Cache comun de pipeline pentru Vodka
Interface size ||| Dimensiunea interfeței
# Play time
Play time ||| Timp de joc
No play time yet. It is counted from Play until the game closes. ||| Încă nu există timp de joc. Se numără de la Joacă până se închide jocul.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| mai puțin de un minut
Played: {0} ||| Jucat: {0}
In all: {0} ||| În total: {0}
Running now ||| Rulează acum
Last played {0} ||| Ultima dată jucat {0}
Played {0} this time, {1} in all. ||| Ați jucat {0} de data aceasta, {1} în total.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Joc rapid nu este încă configurat. Configurați-l mai întâi pe pagina principală.
{0} is not installed. Install it on the Larp Based page first. ||| {0} nu este instalat. Instalați-l mai întâi pe pagina Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} nu este instalat. Instalați-l mai întâi în lansator.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Nu există niciun runner numit '{0}'. Folosiți cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay sau id-ul unui runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Alătură-te serverului nostru Discord pentru asistență
# Portwatch Mods
Browse Portwatch mods ||| Răsfoiește modurile Portwatch
Portwatch Mods ||| Moduri Portwatch
Search mods or creators ||| Caută moduri sau creatori
All categories ||| Toate categoriile
Most liked ||| Cele mai apreciate
Newest ||| Cele mai noi
Mod menus ||| Meniuri de moduri
Script hooks ||| Hook-uri pentru scripturi
Graphics ||| Grafică
Fun ||| Distracție
Multiplayer ||| Multiplayer
Launchers ||| Lansatoare
Choose a runner ||| Alege un runner
No eligible runners ||| Niciun runner potrivit
Only reported working ||| Doar cele raportate ca funcționale
Creator’s page ↗ ||| Pagina creatorului ↗
Compatibility ||| Compatibilitate
Positive reports / total reports ||| Rapoarte pozitive / total rapoarte
No compatibility reports yet. ||| Încă nu există rapoarte de compatibilitate.
Reported working ||| Funcționează conform rapoartelor
No reports for this runner. Check compatibility with the creator. ||| Nu există rapoarte pentru acest runner. Întreabă creatorul despre compatibilitate.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilitate incertă. Consultă instrucțiunile creatorului.
Choose a runner in the built-in installer. ||| Alege un runner în programul de instalare integrat.
Follow the creator’s setup instructions for this project. ||| Urmează instrucțiunile creatorului pentru acest proiect.
Install a supported runner, then refresh. ||| Instalează un runner acceptat și actualizează lista.
Choose a runner to review the install. ||| Alege un runner pentru a verifica instalarea.
Open installer ||| Deschide instalatorul
Review install ||| Verifică instalarea
View project ||| Vezi proiectul
Review installation ||| Verifică instalarea
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instalează doar moduri de la creatori de încredere. Modurile pot executa cod la pornirea runnerului.
Files to add ||| Fișiere de adăugat
Existing files will not be replaced. ||| Fișierele existente nu vor fi înlocuite.
VIctory runners share their mods folder. ||| Runnerele VIctory folosesc același folder de moduri.
No matching mods. Try a different search or filter. ||| Niciun mod găsit. Schimbă căutarea sau filtrul.
See the creator’s page for details. ||| Vezi detaliile pe pagina creatorului.
Loading Portwatch mods… ||| Se încarcă modurile Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Rapoartele în timp real nu sunt disponibile. Se afișează catalogul publicat de Portwatch.
Could not load the Portwatch catalog. ||| Catalogul Portwatch nu a putut fi încărcat.
Checking the latest release… ||| Se verifică ultima versiune…
Choose the release file for your runner. ||| Alege fișierul versiunii pentru runnerul tău.
Downloading and checking files… ||| Se descarcă și se verifică fișierele…
Installing… ||| Se instalează…
Cancelled. ||| Anulat.
The request timed out. Try again. ||| Timpul de așteptare a expirat. Încearcă din nou.
No published release was found. Open the creator’s page. ||| Nu s-a găsit nicio versiune publicată. Deschide pagina creatorului.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Nu s-a găsit un fișier acceptat cu SHA-256. Deschide pagina creatorului.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Acest pachet necesită configurare specială. Consultă instrucțiunile de instalare ale creatorului.
The runner changed or is busy. Check the selection and try again. ||| Runnerul s-a schimbat sau este ocupat. Verifică selecția și încearcă din nou.
This file already exists. No existing files will be replaced. ||| Fișierul există deja. Niciun fișier existent nu va fi înlocuit.
Install VISE with the required plugins in this runner first. ||| Instalează mai întâi VISE cu extensiile necesare în acest runner.
This package needs ViceHook in the runner’s mods folder. ||| Pachetul necesită ViceHook în folderul de moduri al runnerului.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Acest ASI necesită un singur încărcător identificabil. Consultă instrucțiunile creatorului pentru VISE sau ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| SHA-256 diferă de valoarea de pe GitHub. Nu s-a instalat niciun fișier.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub limitează solicitările. Încearcă mai târziu sau deschide pagina creatorului.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Acest runner nu are un folder dedicat modurilor. Verifică setările sau instrucțiunile creatorului.
Wait for the current operation or game to finish. ||| Așteaptă încheierea operației curente sau a jocului.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Adaugă o scurtătură în Steam care deschide launcher-ul. Steam trebuie să fie închis în timpul adăugării.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Adaugă propria ta stație în roata radio: muzică locală, YouTube, Plex sau Spotify. Instalează rulează programul de instalare al autorului pentru fiecare runner ales (VISE se instalează și el dacă lipsește). Șterge păstrează muzica și setările tale. VISE se șterge și el atunci când niciun alt mod nu îl folosește.
Allow Co-Op ||| Permite Co-Op
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Lipsește Direct3D Agility SDK. Descarc-o în Runtime pentru a activa Play.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Descarcă o versiune gata făcută din versiunile de pe GitHub ale repository-ului. Nimic nu este compilat.
Download the runtime files MiniXS uses, into its folder. ||| Descarcă fișierele de runtime pe care le folosește MiniXS, în folderul său.
Downloads the newest release and runs its installer. ||| Descarcă cea mai nouă versiune și rulează programul ei de instalare.
Downloads the newest stable MiniXS.exe. ||| Descarcă cel mai nou MiniXS.exe stabil.
Drop a runner folder to use it ||| Trage un folder de runner pentru a-l folosi
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod de gameplay pentru VIctory, darner și runnerele larp. Instalarea întreabă pentru ce runner este.
Install latest release ||| Instalează ultima versiune
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Controale de tastatură și mouse pentru Vodka, prin programul de instalare al versiunii. Instalează descarcă cea mai nouă versiune și o verifică.
More runners will be added in the future. ||| Mai mulți runneri vor fi adăugați în viitor.
Music folder ||| Folderul de muzică
New Mods ||| Mod-uri noi
Nothing is copied, moved or downloaded. ||| Nimic nu este copiat, mutat sau descărcat.
Pick any release, pre-releases included. ||| Alege orice versiune, inclusiv pre-lansările.
Remove truekeys from Vodka ||| Elimină truekeys din Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam afișează acest nume pentru scurtătura Americas Launcher. Apasă din nou pe Add your runner to steam după ce îl schimbi.
The newest release with a Windows zip or exe. ||| Cea mai nouă versiune cu un zip sau exe pentru Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notificări de deblocare, o listă de progres și lista de verificare 100%. Instalează Achievements.dll în runnerele alese: Vodka, Community CNF-Larp, Larp-AMD și MiniXS. Apasă F11 în joc pentru a vedea lista.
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
original ||| original
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Modificările sunt salvate imediat. Jocul citește majoritatea în timp ce rulează.
Choose a SumoNoir Achievements version to download: ||| Alege o versiune SumoNoir Achievements de descărcat:
Choose a Custom Radio with Vise Mod version to download: ||| Alege o versiune Custom Radio with Vise Mod de descărcat:
Choose the folder that has {0} ||| Alege folderul care are {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Alege folderul părinte al folderului de date, cache sau mod-uri al Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Închide mai întâi Steam, apoi încearcă din nou. Steam rescrie fișierul său de scurtătură cât timp rulează, deci modificarea s-ar pierde.
Close the game first, then install or remove truekeys. ||| Închide mai întâi jocul, apoi instalează sau elimină truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Închide mai întâi jocul. Un salvat nu poate fi restaurat cât timp rulează un joc.
Continue? ||| Continui?
Contributions ||| Contribuții
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start s-a terminat. Exporturile salvărilor, datele, mod-urile și folderele personalizate au fost păstrate.
Could not download Kerosene:  ||| Nu s-a putut descărca Kerosene: 
Could not download Menyoo DX12:  ||| Nu s-a putut descărca Menyoo DX12: 
Could not download Custom Radio with Vise Mod:  ||| Nu s-a putut descărca Custom Radio with Vise Mod: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| Nu s-a putut obține programul de instalare Custom Radio with Vise Mod pentru a-l elimina: 
Could not install SumoNoir Achievements:  ||| Nu s-a putut instala SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Nu s-a putut muta folderul MiniXS: 
Could not move the Vodka folder:  ||| Nu s-a putut muta folderul Vodka: 
Could not open the music folder:  ||| Nu s-a putut deschide folderul de muzică: 
Could not open truekeys.ini:  ||| Nu s-a putut deschide truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Nu s-a putut citi pagina de versiuni SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Nu s-au putut citi versiunile SumoNoir Achievements: 
Could not read the Custom Radio with Vise Mod release page:  ||| Nu s-a putut citi pagina de versiuni Custom Radio with Vise Mod: 
Could not read the Custom Radio with Vise Mod releases:  ||| Nu s-au putut citi versiunile Custom Radio with Vise Mod: 
Could not start the Kerosene script:  ||| Nu s-a putut porni scriptul Kerosene: 
Could not start the Menyoo installer:  ||| Nu s-a putut porni programul de instalare Menyoo: 
Could not start the Custom Radio with Vise Mod installer:  ||| Nu s-a putut porni programul de instalare Custom Radio with Vise Mod: 
Delete Achievements.dll from:  ||| Șterge Achievements.dll din: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Descarcă fișierele de runtime pe care le folosește Vodka. "Descarcă tot" pune fiecare fișier lângă vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Activezi modurile pentru Darner? Darner va încărca fiecare DLL din folderul său de mod-uri la următoarea pornire.
Install Achievements.dll into: ||| Instalează Achievements.dll în:
Install an older SumoNoir Achievements ||| Instalează o versiune mai veche SumoNoir Achievements
Install an older Custom Radio with Vise Mod ||| Instalează o versiune mai veche Custom Radio with Vise Mod
Install into the plugins folder of: ||| Instalează în folderul de plugin-uri al:
Installs on this PC ||| Se instalează pe acest PC
Kerosene is not installed for any runner. ||| Kerosene nu este instalat pentru niciun runner.
Larp build (not recognised) ||| Build larp (nerecunoscut)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Mută folderul Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Nu a fost găsită nicio versiune SumoNoir Achievements cu un Achievements.dll.
No Custom Radio with Vise Mod release with  ||| Nu a fost găsită nicio versiune Custom Radio with Vise Mod cu 
No default builds or caches to remove. Custom folders are kept. ||| Nu există build-uri implicite sau cache-uri de șters. Folderele personalizate sunt păstrate.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nu a fost găsit niciun runner larp sau Vodka cu exe-ul jocului. Setează mai întâi folderul runnerului (sub butonul lui Play).
No releases with a Windows zip or exe were found. ||| Nu a fost găsită nicio versiune cu un zip sau exe pentru Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Niciun runner nu are încă un folder de salvări. Pornește un runner o dată, ca să se creeze folderul lui de salvări (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Nu a fost găsit niciun runner în acel folder. Trage folderul care conține fișierul .exe al runnerului.
No runner with its game exe was found. Install the runner first, then try again. ||| Nu a fost găsit niciun runner cu exe-ul jocului. Instalează mai întâi runnerul, apoi încearcă din nou.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nu a fost găsit niciun runner cu exe-ul jocului. Setează mai întâi folderul runnerului (sub butonul lui Play).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Nu au fost găsite salvări în acel folder. Alege un folder de salvări, folderul data care conține TITLE_ID\saves sau folderul runnerului care conține data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Nimic găsit. Trage folderul runnerului pe launcher în schimb.
Pick a place outside the Vodka folder. ||| Alege un loc în afara folderului Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Modul portabil are nevoie de un folder în care se poate scrie. Mută launcher-ul într-un folder în care poți scrie.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Elimini truekeys din folderul jocului? Fișierul său truekeys.ini (legăturile tale de taste) se șterge și el. Copiază mai întâi acest fișier dacă vrei să-l păstrezi.
Restore this save into  ||| Restaurează această salvare în 
Search finished. ||| Căutarea s-a terminat.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Setează mai întâi jocul (folderul și game.exe). truekeys merge în folderul jocului.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Mai mulți runneri folosesc acest folder. Verifică folderul afișat sub butonul Play al fiecărui runner înainte de a-l șterge.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| A apărut o problemă. Launcher-ul rămâne deschis; repornește-l dacă nu se comportă cum te aștepți. Detaliile sunt și în crash.log.
That folder is gone. ||| Folderul acela nu mai există.
The Vodka folder was moved to:  ||| Folderul Vodka a fost mutat în: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Salvarea curentă de acolo este mai întâi copiată într-un backup, apoi înlocuită. Folderul înlocuit este păstrat și ca saves.replaced până la următoarea restaurare sau instalare.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Jocul nu și-a creat încă fișierul de setări. Pornește jocul o dată (Launch Game), apoi deschide din nou Game Settings.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Jocul se află în mai multe foldere. Alege-l pe cel pe care vrei să-l joci; îl poți schimba în Settings.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Jocul nu a fost găsit. Alege singur Game Folder și Game Executable.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Launcher-ul nu cunoaște acest build. Alege pagina care ar trebui să-l ruleze. Install sau Update de pe acea pagină ar înlocui fișierele sale, iar launcher-ul întreabă înainte.
The minixs folder in that location is not empty. Pick another folder. ||| Folderul minixs din acel loc nu este gol. Alege alt folder.
The save folder is gone. Start Vodka once, then press Refresh. ||| Folderul de salvări nu mai există. Pornește Vodka o dată, apoi apasă Refresh.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Folderul de salvări nu mai există. Pornește o dată un runner bazat pe Victory, apoi apasă Refresh.
The save folder is gone. Start the runner once, then press Refresh. ||| Folderul de salvări nu mai există. Pornește runnerul o dată, apoi apasă Refresh.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Configurarea nu s-a încheiat: configure nu a terminat. Verifică jurnalul, apoi alege din nou această versiune CNF din Quick Play pentru a rula configure din nou.
This backup is locked. ||| Această copie de rezervă este blocată.
This replaces the runner files in a folder you chose yourself: ||| Aceasta înlocuiește fișierele runnerului dintr-un folder pe care l-ai ales singur:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Aceasta rulează programul de mai jos cu nvprofile. Schimbă profilul driverului NVIDIA pentru vodka.exe și pentru orice alte aplicații care îl folosesc. Setarea rămâne și după dezinstalarea Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Această versiune truekeys nu are o listă SHA-256, deci descărcarea nu poate fi verificată. O instalez oricum?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Acest victory.exe nu spune ce runner este. Alege runnerul care ar trebui să-l folosească.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Pentru a adăuga un folder CNF descărcat de tine, apasă Choose folder sub butonul Play sau trage folderul pe launcher.
Use this folder for {0}? ||| Folosești acest folder pentru {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE nu a fost eliminat, deoarece programul său de instalare nu a putut fi descărcat: 
VIctory build (not recognised) ||| Build VIctory (nerecunoscut)
Vodka now uses  ||| Vodka folosește acum 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Așteaptă ca operația curentă sau jocul să se termine înainte de a schimba un Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Așteaptă ca operația curentă sau jocul să se termine înainte de a schimba folderul.
Wait for the current operation or game to finish before deleting files. ||| Așteaptă ca operația curentă sau jocul să se termine înainte de a șterge fișiere.
Wait for the current operation or game to finish before resetting storage. ||| Așteaptă ca operația curentă sau jocul să se termine înainte de a reseta stocarea.
Which CNF version should Quick Play use? ||| Ce versiune CNF ar trebui să folosească Quick Play?
Which copy of the game? ||| Ce copie a jocului?
Which runner is Kerosene for? ||| Pentru ce runner este Kerosene?
Which runner is Menyoo for? ||| Pentru ce runner este Menyoo?
Which runner is this? ||| Ce runner este acesta?
You can change it in Settings. ||| O poți schimba în Settings.
You have ||| Ai
Your game was found and selected: ||| Jocul tău a fost găsit și selectat:
is ready to install ||| este gata de instalare
truekeys is not installed in the game folder yet. ||| truekeys nu este încă instalat în folderul jocului.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} nu se află în acel folder. Alege folderul care conține exe-ul său.
Select your language ||| Selectează limba
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Bun venit în Americas Launcher. Acest launcher configurează, actualizează, compilează și pornește automat straturile de compatibilitate Xbox Series X|S (GDK). Acest proiect este destinat doar jocurilor pe care le deții legal, dezarhivate pe propriul PC. Americas Launcher nu include, nu descarcă și nu distribuie jocuri, chei sau fișiere SDK ale consolelor.
Lets Start: ||| Să începem:
Select Game folder and exe: ||| Selectează folderul jocului și exe-ul:
We recommend selecting the game folder and exe. ||| Îți recomandăm să selectezi folderul jocului și exe-ul.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Exe-ul jocului trebuie să fie direct în folderul jocului. Dacă nu este, mută mai întâi exe-ul jocului în folderul jocului.
Let's begin ||| Să începem
Welcome to ||| Bun venit la
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Apasă Joacă pentru a porni jocul cu runnerul tău. Dacă ai omis runnerul, apasă mai întâi aici Începe configurarea.
Install, update and start the other runners. ||| Instalează, actualizează și pornește celelalte runnere.
Add mods to your runners and open their mod folders. ||| Adaugă moduri la runnerele tale și deschide dosarele lor de moduri.
Change the game folder, the exe, the language and more. ||| Schimbă dosarul jocului, fișierul exe, limba și altele.
You can choose them on the first page of this setup. ||| Le poți alege pe prima pagină a acestei configurări.
Set folder and exe ||| Folder și exe
How to use ||| Cum se folosește
empty ||| gol
Back ||| Înapoi
Skip ||| Omite
Finish ||| Finalizează
Welcome ||| Bun venit
to ||| în
Setup your Runner ||| Configurează runner-ul tău
Xbox console ||| Consola Xbox
Resolution ||| REZOLUȚIE
Installing ||| Se instalează
Install Done ||| Instalare finalizată
Building ||| Se compilează
Build Done ||| Compilare finalizată
The install did not finish. Check the log. ||| Instalarea nu s-a încheiat. Verifică jurnalul.
The build did not finish. Check the log. ||| Compilarea nu s-a încheiat. Verifică jurnalul.
Building can take 5 to 10 minutes. Please wait. ||| Compilarea poate dura între 5 și 10 minute. Te rugăm să aștepți.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS instalează ultima versiune stabilă. Nu este nevoie de compilare.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Apasă pe unul dintre runnerele de mai jos pentru a-ți configura runnerul sau pe Alte runnere pentru a instala alte runnere.
Other runners ||| Alte runnere
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Unele fișiere din sursa acestui runner au fost modificate pe acest PC, iar actualizarea le modifică și ea:
Replace them with the new version? A copy of your files is saved first. ||| Le înlocuiești cu versiunea nouă? Mai întâi se salvează o copie a fișierelor tale.
Uninstall ||| Dezinstalează
Uninstall this recomp from your device. ||| Dezinstalează acest recomp de pe dispozitiv.
Uninstall Darner from your device. ||| Dezinstalează Darner de pe dispozitiv.
Uninstall this CNF runner from your device. ||| Dezinstalează acest runner CNF de pe dispozitiv.
Delete FoxHound's installed files? ||| Ștergi fișierele instalate ale FoxHound?
The launcher did not download this copy, so it does not delete it. ||| Lansatorul nu a descărcat această copie, așa că nu o șterge.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| Vreme mai variată
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Când rulează acest mod, setarea proprie Weather fix a Vodka este dezactivată.
Weather Settings ||| Setări vreme
Opens VarIableWeather.ini in the mods folder. ||| Deschide VarIableWeather.ini din folderul de moduri.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Vremea vine în perioade: întâi vremea jocului, apoi vreme instabilă, cu nori, ploaie, tunete și furtuni. Instalarea întreabă pentru ce runner este. Setări vreme editează VarIableWeather.ini (durata perioadelor, variație, uragane).
Host server ||| Găzduiește un server
Opens the hosting guide. ||| Deschide ghidul de găzduire.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Temă
Dark ||| Întunecat
Light ||| Luminos
System ||| Sistem
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Dezactivat implicit. Activează-l pentru a partaja un singur dosar de salvări între runnerele aceluiași joc. Fiecare runner își păstrează setările.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| Niciun runner compatibil nu este instalat încă (Vodka, Vodka-RDNA, Larpcity, Larp More Better sau VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| Instalat în {0}: {1}. A apărut versiunea {2}: apăsați Instalare.
Installed in {0}: {1}. Up to date. ||| Instalat în {0}: {1}. La zi.
Installed in {0}: {1}. ||| Instalat în {0}: {1}.
Installed in {0}. ||| Instalat în {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} nu corespunde listei SHA-256 a versiunii. Descărcarea nu a fost folosită.
Add Exit Game to which runner? ||| La ce runner adăugați Exit Game?
Close the game first, then install Exit Game. ||| Închideți mai întâi jocul, apoi instalați Exit Game.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Această versiune Exit Game nu are o listă SHA-256, deci descărcarea nu poate fi verificată. O instalați oricum?
Close the game first, then remove Exit Game. ||| Închideți mai întâi jocul, apoi eliminați Exit Game.
No Exit Game release with larp_exit_game.dll was found. ||| Nu s-a găsit nicio versiune Exit Game cu larp_exit_game.dll.
Quit to desktop from the pause menu ||| Ieșire pe desktop din meniul de pauză
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Afișează Exit Game în Pauză > Joc și îl face să închidă jocul ca butonul de închidere al ferestrei, ca să ieșiți pe desktop cu controlerul, fără Alt+F4.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 în opțiunile de lansare ale runnerului lasă meniul jocului. Construit din sursa verificată din Geofferey/larp-exit-game; împachetat ca mod de SavageCore, din PR-ul Vodka #2857.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Funcționează cu: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Modifică codul jocului în memorie, deci runnerul nu contează. Instalarea întreabă care îl primește și copiază larp_exit_game.dll în folderul său mods. Doar versiunea de joc 1.0.2.1: pe orice altă versiune modul nu schimbă nimic.
Remove Exit Game ||| Elimină Exit Game
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0} este instalat în {1}. Apare în Pauză > Joc la următoarea pornire.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| Eliminați Exit Game? DLL-ul său este șters din fiecare runner care îl are.
Any runner ||| Orice runner
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| Comandă rapidă
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| Creați o comandă rapidă pe desktop sau în meniul Start care pornește jocul cu acest runner.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| Creați o comandă rapidă pe desktop sau în meniul Start care pornește jocul cu această versiune CNF și această consolă.
Create shortcut ||| Creare comandă rapidă
Could not determine the launcher executable path. ||| Nu s-a putut determina calea executabilului lansatorului.
Desktop ||| Desktop
Start menu ||| Meniul Start
Keep the launcher minimized ||| Păstrează lansatorul minimizat
Start the launcher in the tray ||| Pornește lansatorul în zona de notificare
Close the launcher once the game has started ||| Închide lansatorul după ce jocul a pornit
Close the launcher when the game exits ||| Închide lansatorul când jocul se închide
Create ||| Creare
Choose the Desktop, the Start menu or both. ||| Alegeți desktopul, meniul Start sau ambele.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| Pornește jocul cu acest runner, la fel ca apăsarea pe Lansare sau Joacă aici. Plasați-o pe:
While the game runs: ||| În timp ce jocul rulează:
Shortcut created: ||| Comandă rapidă creată:
Could not create: ||| Nu s-a putut crea:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| Adăugați lansatorul în biblioteca Steam sau un runner care pornește jocul direct.
Play in Steam starts ||| Joacă în Steam pornește
What Play in Steam starts ||| Ce pornește Joacă în Steam
Americas Launcher only ||| Doar Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| Lansatorul pornește ascuns, cu o pictogramă lângă ceas. Faceți clic pe pictogramă pentru a-l deschide.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| Lansatorul se închide imediat ce jocul rulează. Steam nu mai poate urmări jocul singur.
Steam then sees the game end, so playtime and the Playing status are right. ||| Astfel Steam vede sfârșitul jocului, iar timpul de joc și starea „În joc” sunt corecte.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| Adaugă în Steam o comandă rapidă pentru ce ați ales mai sus. Steam trebuie să fie închis în timpul adăugării.
The game's splash image was not found, so Steam shows its own library art. ||| Imaginea de pornire a jocului nu a fost găsită, așa că Steam afișează propriile imagini de bibliotecă.
The library art could not be written for every account (see the log). ||| Imaginile de bibliotecă nu au putut fi scrise pentru toate conturile (vedeți jurnalul).
Add to Steam ||| Adaugă în Steam
Added "{0}" to {n0} Steam account(s). ||| „{0}” adăugat în {n0} cont(uri) Steam.
Updated "{0}" in {n0} Steam account(s). ||| „{0}” actualizat în {n0} cont(uri) Steam.
No Steam account folder was found. ||| Nu s-a găsit niciun folder de cont Steam.
Start Steam again to see it in your library. ||| Porniți din nou Steam pentru a-l vedea în bibliotecă.
Steam was not found on this computer (no SteamPath in the registry). ||| Steam nu a fost găsit pe acest computer (lipsește SteamPath din registru).
Show Americas Launcher ||| Afișează Americas Launcher
Exit ||| Ieșire
{0} could not be updated. Check the messages in the launcher. ||| {0} nu a putut fi actualizat. Verificați mesajele din lansator.
Could not select {0}. Open its card in the launcher and try again. ||| Nu s-a putut selecta {0}. Deschideți cardul său în lansator și încercați din nou.
Start the launcher in the tray: ON ||| Pornește lansatorul în zona de notificare: ACTIVAT
Start the launcher in the tray: OFF ||| Pornește lansatorul în zona de notificare: DEZACTIVAT
Close the launcher once the game has started: ON ||| Închide lansatorul după ce jocul a pornit: ACTIVAT
Close the launcher once the game has started: OFF ||| Închide lansatorul după ce jocul a pornit: DEZACTIVAT
Close the launcher when the game exits: ON ||| Închide lansatorul când jocul se închide: ACTIVAT
Close the launcher when the game exits: OFF ||| Închide lansatorul când jocul se închide: DEZACTIVAT
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better nu este instalat. Instalați-l mai întâi pe pagina Larp Based.
Put the runner's name in the shortcut's name ||| Pune numele runnerului în numele comenzii rapide
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| Dezactivat: comanda rapidă poartă doar numele jocului. O comandă rapidă pentru alt runner va avea atunci același nume și o va înlocui.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| Creați o comandă rapidă pe desktop sau în meniul Start care pornește Larp More Better cu această consolă.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| Versiunile vechi au multe erori deja remediate. Actualizează pentru a obține ultimele funcții și o experiență mai fluidă.
Your launcher is very out of date ||| Launcher-ul tău este foarte vechi
Backups ||| Copii de rezervă
Selected save ||| Salvare selectată
Search saves ||| Caută salvări
Pick a save from the list ||| Alege o salvare din listă
Truekeys for Vodka ||| Truekeys pentru Vodka
Vodka's data folder (not set) ||| Folderul de date al Vodka (nesetat)
{0}: no saves folder found. ||| {0}: nu s-a găsit niciun folder de salvări.
{0} has not changed since the last backup. ||| {0} nu s-a modificat de la ultima copie de rezervă.
{0} is being written by the game. The next check tries again. ||| {0} este scris de joc. Următoarea verificare va încerca din nou.
{0}: the saves folder is empty. ||| {0}: folderul de salvări este gol.
Backed up {0}: {1}, {2}. ||| Copie de rezervă creată pentru {0}: {1}, {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| Copie de rezervă creată pentru {0}: {1}, {2}. Cea mai veche copie a făcut loc.
Backed up {0}. ||| Copie de rezervă creată pentru {0}.
Backed up {0}. The oldest backup made room. ||| Copie de rezervă creată pentru {0}. Cea mai veche copie a făcut loc.
{0} is already backed up ({1}). ||| {0} are deja o copie de rezervă ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| Toate cele {n0} sloturi sunt blocate. Deblochează sau șterge o copie de rezervă pentru a face loc.
No saves found yet. ||| Nu s-au găsit încă salvări.
{0}: automatic backup failed: {1} ||| {0}: copia de rezervă automată a eșuat: {1}
A backup is running. Try again in a moment. ||| O copie de rezervă rulează. Încearcă din nou peste puțin timp.
{0} (launcher started): {1} ||| {0} (launcher pornit): {1}
{0} (game closed): {1} ||| {0} (joc închis): {1}
{0} (turned on): {1} ||| {0} (activat): {1}
{0} (every {n1} min): {2} ||| {0} (la fiecare {n1} min): {2}
Automatic backup ||| Copie de rezervă automată
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| Caută în fiecare runner cea mai bună salvare (cel mai mare progres în poveste sau cea mai nouă: vezi Cea mai bună salvare) și o păstrează într-unul din cele {n0} sloturi de copie de rezervă. Rulează la pornirea launcher-ului, la fiecare câteva minute și după închiderea unui joc. O salvare neschimbată nu este copiată de două ori; când sloturile sunt pline, cea mai veche copie care nu este blocată face loc.
Automatic backup: ON ||| Copie de rezervă automată: PORNIT
Automatic backup: OFF ||| Copie de rezervă automată: OPRIT
Most progress, then newest ||| Cel mai mult progres, apoi cea mai nouă
Newest, then most progress ||| Cea mai nouă, apoi cel mai mult progres
Only on start and after a game ||| Doar la pornire și după un joc
Every {n0} minutes ||| La fiecare {n0} minute
Best save ||| Cea mai bună salvare
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Nu s-au găsit încă salvări. Pornește un runner și salvează jocul o dată sau adaugă un folder mai jos.
Best save now: {0} · {1} · {2} · saved {3} ||| Cea mai bună salvare acum: {0} · {1} · {2} · salvată {3}
Back up best save now ||| Creează acum copia de rezervă a celei mai bune salvări
Backing up {0}... ||| Se creează copia de rezervă pentru {0}...
Open backups folder ||| Deschide folderul de copii de rezervă
Last check: {0} ||| Ultima verificare: {0}
Add folder ||| Adaugă folder
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Adaugă un folder de salvări pe care launcher-ul nu îl cunoaște, de ex. o copie de pe alt disc
Saves found ||| Salvări găsite
No saves folder yet: {0}. ||| Încă nu există folder de salvări: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Un runner își creează folderul de salvări (data\TITLE_ID\saves) la prima rulare.
Added folder ||| Folder adăugat
Could not read: {0} ||| Nu s-a putut citi: {0}
No saves folder found in {0} ||| Nu s-a găsit niciun folder de salvări în {0}
No save slots in this folder yet. ||| Încă nu există sloturi de salvare în acest folder.
Last: {0} · {n1} save slot ||| Ultimul: {0} · {n1} slot de salvare
Last: {0} · {n1} save slots ||| Ultimul: {0} · {n1} sloturi de salvare
untitled ||| fără nume
Restore ||| Restaurează
Unlock ||| Deblochează
Lock ||| Blochează
Manual ||| Manual
Locked ||| Blocat
Put this save back into a runner's saves folder ||| Pune această salvare înapoi în folderul de salvări al unui runner
Locked: this backup is kept when the slots fill up. ||| Blocat: această copie de rezervă este păstrată când sloturile se umplu.
Unlocked: this backup can make room for newer ones. ||| Deblocat: această copie de rezervă poate face loc pentru unele mai noi.
Let the rotation delete this backup when the slots are full ||| Permite rotației să șteargă această copie de rezervă când sloturile sunt pline
Keep this backup: the rotation never deletes a locked backup ||| Păstrează această copie de rezervă: rotația nu șterge niciodată o copie blocată
Empty slot ||| Slot gol
Untitled save ||| Salvare fără nume
Saved in game {0} · backed up {1} · {2} ||| Salvat în joc {0} · copie de rezervă {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| Salvat în joc {0} · copie de rezervă {1} · {2} · Înainte de restaurare
backed up {0} · {1} ||| copie de rezervă {0} · {1}
backed up {0} · {1} · Before restore ||| copie de rezervă {0} · {1} · Înainte de restaurare
Delete the backup "{0}" from {1}? This cannot be undone. ||| Ștergi copia de rezervă „{0}” din {1}? Această acțiune nu poate fi anulată.
Deleting... ||| Se șterge...
Deleted the backup from {0}. ||| Copia de rezervă a fost ștearsă din {0}.
Restore this save into {0}? ||| Restaurezi această salvare în {0}?
Restoring into {0}... ||| Se restaurează în {0}...
Before restore ||| Înainte de restaurare
Restored "{0}" into {1}. {2} ||| „{0}” a fost restaurată în {1}. {2}
Restore "{0}" into: ||| Restaurează „{0}” în:
{0}  (where it came from) ||| {0}  (de unde provine)
Added "{0}" to {n1} Steam account(s). ||| „{0}” a fost adăugat la {n1} cont(uri) Steam.
Updated "{0}" in {n1} Steam account(s). ||| „{0}” a fost actualizat în {n1} cont(uri) Steam.
Set the game first: its folder and game.exe. ||| Setează mai întâi jocul: folderul și game.exe.
Installed: version unknown. ||| Instalat: versiune necunoscută.
Installed: version unknown. Up to date. ||| Instalat: versiune necunoscută. La zi.
Installed: {0}. Up to date. ||| Instalat: {0}. La zi.
Installed: version unknown. Newer version {0} is out: press Install. ||| Instalat: versiune necunoscută. Este disponibilă versiunea mai nouă {0}: apasă Instalează.
Installed: {0}. Newer version {1} is out: press Install. ||| Instalat: {0}. Este disponibilă versiunea mai nouă {1}: apasă Instalează.
Not installed. ||| Neinstalat.
Not installed. Latest version: {0}. ||| Neinstalat. Ultima versiune: {0}.
Could not open truekeys.ini: {0} ||| Nu s-a putut deschide truekeys.ini: {0}
Done. ||| Gata.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| Nu s-a găsit bindings.ini al VODKA, așa că modul tastatură al VODKA nu a putut fi dezactivat. Pornește VODKA o dată, apoi reinstalează truekeys.
Could not change VODKA's bindings.ini: {0} ||| Nu s-a putut modifica bindings.ini al VODKA: {0}
truekeys-installer.exe did not start. ||| truekeys-installer.exe nu a pornit.
Graphics (settings.ini) ||| Grafică (settings.ini)
Draw distance ||| Distanța de desenare
Crowd density ||| Densitatea mulțimii
Traffic density ||| Densitatea traficului
Install Kerosene ||| Instalează Kerosene
Could not start the Kerosene script: {0} ||| Nu s-a putut porni scriptul Kerosene: {0}
Kerosene log ||| Jurnal Kerosene
Could not start the Kerosene script. ||| Nu s-a putut porni scriptul Kerosene.
Finished. ||| Terminat.
Downloading the newest Kerosene... ||| Se descarcă cea mai nouă versiune Kerosene...
Could not download Kerosene: {0} ||| Nu s-a putut descărca Kerosene: {0}
Running the Kerosene installer... ||| Se rulează programul de instalare Kerosene...
Delete Kerosene ||| Șterge Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| Ștergi Kerosene din {n0} folder(e) de mod-uri?
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Kerosene.asi, ViceHook.dll și încărcătorul larp (xinput1_4.dll) vor fi șterse.
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| Folderul Kerosene (setări, marcaje, ținute) este păstrat.
Removing Kerosene... ||| Se elimină Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| Au fost eliminate {n0} fișier(e). Folderul Kerosene (setări, marcaje, ținute) a fost păstrat.
Could not remove: ||| Nu s-a putut elimina:
Close the game and try again. ||| Închide jocul și încearcă din nou.
Removed. ||| Eliminat.
Some files could not be removed. ||| Unele fișiere nu au putut fi eliminate.
Running the Kerosene updater... ||| Se rulează programul de actualizare Kerosene...
Install Menyoo DX12 ||| Instalează Menyoo DX12
1   Trainer (solo mod menu) ||| 1   Trainer (meniu mod, single-player)
2   Online Co-Op (shared world) ||| 2   Co-Op online (lume comună)
3   Both (Trainer + Online Co-Op) ||| 3   Ambele (Trainer + Co-Op online)
Install mode ||| Mod de instalare
Could not start the Menyoo installer: {0} ||| Nu s-a putut porni programul de instalare Menyoo: {0}
Menyoo DX12 log ||| Jurnal Menyoo DX12
Could not start the installer. ||| Nu s-a putut porni programul de instalare.
Downloading the newest Menyoo DX12... ||| Se descarcă cea mai nouă versiune Menyoo DX12...
Could not download Menyoo DX12: {0} ||| Nu s-a putut descărca Menyoo DX12: {0}
Running the Menyoo installer... ||| Se rulează programul de instalare Menyoo...
Update Menyoo DX12 ||| Actualizează Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 nu este instalat pentru niciun runner. Folosește mai întâi Instalează.
Running the Menyoo updater... ||| Se rulează programul de actualizare Menyoo...
Delete Menyoo DX12 ||| Șterge Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 nu este instalat pentru niciun runner.
Remove Menyoo DX12 from {0}? ||| Ștergi Menyoo DX12 din {0}?
Running the Menyoo uninstaller... ||| Se rulează programul de dezinstalare Menyoo...
Preparing the Menyoo package... ||| Se pregătește pachetul Menyoo...
Opening the Co-Op firewall rule... ||| Se deschide regula de firewall pentru Co-Op...
Could not read the Custom Radio with Vise Mod release page: {0} ||| Nu s-a putut citi pagina de lansare Custom Radio with Vise Mod: {0}
Could not open the music folder: {0} ||| Nu s-a putut deschide folderul de muzică: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| Ștergi Custom Radio with Vise Mod din: {0}? Muzica și setările tale sunt păstrate. VISE rămâne instalat. Închide mai întâi jocul.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| Nu s-a putut obține programul de instalare Custom Radio with Vise Mod pentru eliminare: {0}
Remove Custom Radio with Vise Mod ||| Elimină Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| Se rulează programul de dezinstalare Custom Radio with Vise Mod...
Could not read the Custom Radio with Vise Mod releases: {0} ||| Nu s-au putut citi versiunile Custom Radio with Vise Mod: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| Nu s-a găsit nicio versiune Custom Radio with Vise Mod cu {0}.
Could not download Custom Radio with Vise Mod: {0} ||| Nu s-a putut descărca Custom Radio with Vise Mod: {0}
Running the Custom Radio with Vise Mod installer... ||| Se rulează programul de instalare Custom Radio with Vise Mod...
Could not start the Custom Radio with Vise Mod installer: {0} ||| Nu s-a putut porni programul de instalare Custom Radio with Vise Mod: {0}
Custom Radio with Vise Mod log ||| Jurnal Custom Radio with Vise Mod
Not installed. Click Install. ||| Neinstalat. Apasă Instalează.
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| Instalat: {0}. Descarcă mai întâi Direct3D Agility SDK din Runtime, Joacă rămâne oprit până atunci.
Installed: {0}. Set the Game Executable in Settings. ||| Instalat: {0}. Setează executabilul jocului în Setări.
unknown ||| necunoscut
No stable release was found. ||| Nu s-a găsit nicio versiune stabilă.
No version was picked. ||| Nu a fost aleasă nicio versiune.
Select MiniXS version ||| Selectează versiunea MiniXS
Up to date: {0} is the newest stable release. ||| La zi: {0} este cea mai nouă versiune stabilă.
Up to date: {0} is the newest release, pre-releases included. ||| La zi: {0} este cea mai nouă versiune, inclusiv pre-lansările.
New stable release: {0} -> {1}. Use Install to update. ||| Versiune stabilă nouă: {0} -> {1}. Folosește Instalează pentru actualizare.
New release: {0} -> {1}. Use Install to update. ||| Versiune nouă: {0} -> {1}. Folosește Instalează pentru actualizare.
Wait until MiniXS has finished. ||| Așteaptă până când MiniXS termină.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| Alege folderul pentru MiniXS (în el se creează un folder minixs)
Could not move the MiniXS folder: {0} ||| Nu s-a putut muta folderul MiniXS: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| Sursa Vodka nu este descărcată. Alege mai întâi Instalează stabil din meniul Sursă instalare Vodka.
Download all ||| Descarcă tot
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| Creează profilul driverului NVIDIA „Larp (shader heap)”. Rulează-l o dată, dintr-o consolă de administrator.
NV-Profile did not start: {0} ||| NV-Profile nu a pornit: {0}
MiniXS runtime ||| Runtime MiniXS
Could not read the SumoNoir Achievements release page: {0} ||| Nu s-a putut citi pagina de lansare SumoNoir Achievements: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| Ștergi Achievements.dll din: {0}? Celelalte mod-uri nu sunt atinse. Progresul și setările tale sunt păstrate.
Could not read the SumoNoir Achievements releases: {0} ||| Nu s-au putut citi versiunile SumoNoir Achievements: {0}
Could not install SumoNoir Achievements: {0} ||| Nu s-a putut instala SumoNoir Achievements: {0}
Save Backup ||| Copie de rezervă a salvării
Resolution and the game's graphics settings. ||| Rezoluția și setările grafice ale jocului.
Install Release ▾ ||| Instalează versiunea ▾
Choose a release ||| Alege o versiune
Vodka - Nvidia Only ||| Vodka - Doar Nvidia
Only for Nvidia ||| Numai pentru Nvidia
Experimental: Native PC renderer ||| Experimental: randare nativă PC
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| Necesită Vodka Continued 1.1.2 sau mai nou. HDR, Ray Reconstruction, FSR, XeSS și modurile nu funcționează încă, iar pe unele plăci se blochează. Salvările sunt copiate înainte de pornire.
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| Meniu Trainer și Co-Op online pentru runner-ele DirectX 12. Instalarea întreabă pentru ce runner este.
Custom Radio with Vise Mod ||| Custom Radio with Vise Mod
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| Adaugă propria ta stație la roata radio: muzică locală, YouTube, Plex sau Spotify. Instalarea rulează programul autorului pentru fiecare runner ales (VISE se instalează și el dacă lipsește). Ștergerea păstrează muzica, setările și VISE.
Downloads the newest Achievements.dll. ||| Descarcă cel mai nou Achievements.dll.
Find my game ||| Găsește jocul meu
Show game name in Steam: OFF ||| Afișează numele jocului în Steam: OPRIT
Show game name in Steam: ON ||| Afișează numele jocului în Steam: PORNIT
Game name shown in Steam ||| Numele jocului afișat în Steam
Add your runner to steam ||| Adaugă runner-ul tău în Steam
Failed to delete Darner cache: ||| Nu s-a putut șterge cache-ul Darner:
Failed to delete pipeline cache: ||| Nu s-a putut șterge cache-ul pipeline:
Re-Save brings back the saves from before Install for: ||| Re-Salvează readuce salvările de dinaintea instalării pentru:
This deletes darner.exe and the whole folder ||| Aceasta șterge darner.exe și întregul folder
This deletes victory.exe and the whole folder ||| Aceasta șterge victory.exe și întregul folder
Back up saves ||| Creează copie de rezervă a salvărilor
Keyboard controls ||| Comenzi de la tastatură
Runner folder ||| Folderul runner-ului
Saves folder ||| Folderul de salvări
Stop game ||| Oprește jocul
Use the rest of the launcher ||| Folosește restul launcher-ului
Game running ||| Joc în rulare
Live log ||| Jurnal live
While you play ||| În timp ce joci
Type here to answer a question from the runner, then press Enter. ||| Scrie aici pentru a răspunde la o întrebare a runner-ului, apoi apasă Enter.
Stopping… ||| Se oprește…
Return to game screen ||| Revino la ecranul jocului
The game is not waiting for any input. ||| Jocul nu așteaptă nicio intrare.
Total play time ||| Timp total de joc
That folder does not exist yet. ||| Acest folder nu există încă.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| Sfat: în joc, apasă F1 pentru meniul propriu al jocului. Setările modificate aici se aplică la următoarea pornire a jocului.
Stop the running game before starting another one. ||| Oprește jocul care rulează înainte de a porni altul.
This game was already running, so its live log and input are not available here. ||| Jocul rula deja, așa că jurnalul live și intrarea nu sunt disponibile aici.
Could not stop the game. Close it from the game itself or Task Manager. ||| Nu s-a putut opri jocul. Închide-l din joc sau din Task Manager.
Back up your progress, install saves and open the save folders. ||| Creează copii de rezervă ale progresului, instalează salvări și deschide folderele de salvări.
Trainers, menus and add-ons for your runners. ||| Trainere, meniuri și extensii pentru runner-ele tale.
Trainer ||| Trainer
About ||| Despre
Trainer and co-op menu ||| Meniu Trainer și co-op
Radio ||| Radio
Gameplay ||| Gameplay
The version you have, and when the launcher looks for a new one. ||| Versiunea pe care o ai și când caută launcher-ul una nouă.
Where your copy of the game is. Every runner reads it from here. ||| Unde se află copia ta a jocului. Fiecare runner o citește de aici.
Your own runners, their addresses and their launch options. ||| Runner-ele tale, adresele lor și opțiunile de lansare.
What the launcher keeps on this PC, and how to free space. ||| Ce păstrează launcher-ul pe acest PC și cum să eliberezi spațiu.
Add the launcher to your Steam library. ||| Adaugă launcher-ul în biblioteca ta Steam.
Language, size and how the launcher behaves. ||| Limba, dimensiunea și comportamentul launcher-ului.
Now playing ||| Se redă acum
Back to launcher ||| Înapoi la launcher
This session ||| Această sesiune
Started ||| Pornit
Last save backup ||| Ultima copie de rezervă a salvării
Shortcuts ||| Comenzi rapide
Session details ||| Detalii sesiune
Play time by runner ||| Timp de joc pe runner
Open game screen ||| Deschide ecranul jocului
Play is locked until this game is closed. ||| Joacă este blocat până când acest joc este închis.
Version ||| Versiune
None yet ||| Încă niciuna
Backup history ||| Istoric copii de rezervă
No backups yet ||| Încă nu există copii de rezervă
The first one appears here after a runner has saved the game. ||| Prima apare aici după ce un runner a salvat jocul.
Best save now ||| Cea mai bună salvare acum
Copy path ||| Copiază calea
Copied ||| Copiat
Installed: release {0} ||| Instalat: versiunea {0}
Keeps your best save in {0} backup slots. ||| Păstrează cea mai bună salvare în {0} sloturi de copie de rezervă.
{0} of {1} ||| {0} din {1}
Check ||| Verifică
Back up ||| Copie de rezervă
Modmee Character Editor ||| Modmee Character Editor
Character editor ||| Editor de personaj
Downloads the newest release. ||| Descarcă cea mai nouă versiune.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Funcționează doar cu modul VISE. Dacă VISE nu este instalat, nu va funcționa.
Edit your character in the game. Install asks which runner it is for. ||| Editează-ți personajul în joc. Instalarea întreabă pentru ce runner este.
Latest release: {0} ||| Ultima versiune: {0}
Could not read latest version. ||| Nu s-a putut citi ultima versiune.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Instalat: versiunea {0} ({1}). Actualizează la o versiune mai nouă sau alege alta.
Continue ||| Continuă
Which runner is Modmee Character Editor for? ||| Pentru ce runner este Modmee Character Editor?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Poate să nu funcționeze pe toate runner-ele. Se știe că funcționează pe Vodka, Larpcity și Original Larp.
Fetching latest release... ||| Se preia ultima versiune...
No zip asset found in latest release. ||| Nu s-a găsit niciun fișier zip în ultima versiune.
Fetching releases... ||| Se preiau versiunile...
No releases found. ||| Nu s-au găsit versiuni.
Installing... ||| Se instalează...
Ultimate Edition and Vice City Pack added in your game. ||| Ultimate Edition și Vice City Pack au fost adăugate în jocul tău.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Adaugă ID-urile de magazin Ultimate Edition și Vice City Pack la opțiunile de lansare ale Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Dezactivat cât timp VarIable Weather Everywhere este instalat pentru Vodka (pagina Mod-uri).
Skip intro ||| Sari peste intro
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| Imaginea jocului va apărea aici după configurarea Quick Play.
Runner default ||| Implicit runner
F10 streaming budget (MB) ||| Buget streaming F10 (MB)
ready ||| gata
Downloading... ||| Se descarcă...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Alege o versiune. Commit-ul ei este descărcat și compilat. Pre-lansările sunt incluse.
Install Source ▾ ||| Sursă instalare ▾
Update Source ▾ ||| Sursă actualizare ▾
Gimzzy - Based from Larp ||| Gimzzy - Bazat pe Larp
Resolution the game starts with ||| Rezoluția cu care pornește jocul
Truekeys-Only for ||| Doar Truekeys pentru
Update Release ▾ ||| Actualizează versiunea ▾
(pre-release) ||| (pre-lansare)
New release available ||| Versiune nouă disponibilă
Move folder… ||| Mută folderul…
Move… ||| Mută…
Open saves folder ||| Deschide folderul de salvări
Use the launcher's own folder ||| Folosește folderul propriu al launcher-ului
Open saves and mods folder ||| Deschide folderul de salvări și mod-uri
Use another saves folder… ||| Folosește alt folder de salvări…
Move saves, cache and mods… ||| Mută salvările, cache-ul și mod-urile…
Reset saves folder ||| Resetează folderul de salvări
Using your copy ||| Se folosește copia ta
Your copy is no longer there ||| Copia ta nu mai este acolo
Installed in ||| Instalat în
Source downloaded, not built ||| Sursă descărcată, necompilată
Already have it? ||| Ai deja?
Use the copy on your PC instead of downloading it again. ||| Folosește copia de pe PC în loc să o descarci din nou.
Find it for me ||| Găsește-o pentru mine
Open ||| Deschide
Manage ||| Gestionează
Use a different copy… ||| Folosește altă copie…
Search this PC… ||| Caută pe acest PC…
Stop using this copy ||| Nu mai folosi această copie
Searching your drives… ||| Se caută pe unitățile tale…
In use ||| În uz
Use this ||| Folosește-o
Searching ||| Se caută
Best ||| Cel mai bun
Take this folder off the list. Nothing is deleted. ||| Scoate acest folder din listă. Nu se șterge nimic.
Choose a saves folder, a runner's data folder, or the runner folder ||| Alege un folder de salvări, folderul de date al unui runner sau folderul runner-ului
Open release page ||| Deschide pagina versiunii
Available ||| Disponibil
All ||| Toate
Security ||| Securitate
Improved ||| Îmbunătățit
Changed ||| Modificat
Refactored ||| Refactorizat
Fixed ||| Remediat
Removed ||| Eliminat
This page is outside the launcher and opens in your web browser: ||| Această pagină este în afara launcher-ului și se deschide în browserul web:
Open it? ||| Deschizi?
Open in browser ||| Deschide în browser
Unverified download ||| Descărcare neverificată
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Acest .exe este un program pe 32 de biți, nu jocul. În Setări, selectează game_scarlett_master.exe din Folderul jocului.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Game Exe este launcher-ul sau un runner, nu jocul. În Setări, selectează .exe-ul propriu al jocului (de obicei game_scarlett_master.exe).
The runner does not recognise this game file ||| Runner-ul nu recunoaște acest fișier de joc
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| În Setări, setează Game Exe la game_scarlett_master.exe din propria ta copie a jocului. Un exe modificat sau cu mod-uri, o altă versiune a jocului sau exe-ul launcher-ului nu vor funcționa. Dacă este fișierul corect, actualizează sursa runner-ului și compilează-l din nou.
The game ran on the wrong graphics card or out of video memory ||| Jocul a rulat pe placa grafică greșită sau fără memorie video
Replacement shaders are missing ||| Lipsesc shaderele de înlocuire
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| Fișierele runner-ului sunt incomplete. Reinstalează-l sau compilează-l din nou și păstrează folderul shader-replace lângă exe-ul său.
This graphics card or driver is not supported ||| Această placă grafică sau acest driver nu este acceptat
The Direct3D runtime is too old ||| Runtime-ul Direct3D este prea vechi
The graphics driver reset (device removed) ||| Driverul grafic s-a resetat (dispozitiv eliminat)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: mărește shader heap-ul driverului (Vodka: Runtime, apoi profilul NVIDIA; LarpCity: Setări joc, Shader Heap). Folosește Series S pe plăci cu 12 GB sau mai puțin, actualizează driverul grafic și elimină overclock-urile și undervolt-urile.
The AMD graphics driver crashed ||| Driverul grafic AMD s-a blocat
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| Actualizează driverul AMD și runner-ul, apoi șterge cache-ul de shadere al runner-ului (Setări, Stocare) și pornește din nou.
The game crashed (access violation) ||| Jocul s-a blocat (access violation)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Actualizează runner-ul, dezactivează mod-urile, elimină overclock-urile CPU și grafice și încearcă Series S. Dacă se repetă, trimite crashes.log al runner-ului către proiectul runner-ului.
This processor is missing an instruction the runner uses ||| Acest procesor nu are o instrucțiune folosită de runner
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| CPU-ul are nevoie de AVX2. Dacă ai compilat runner-ul singur, șterge orice setare RUSTFLAGS target-cpu=native și compilează-l din nou.
Installed {0} to {1}. ||| {0} a fost instalat în {1}.
Removed from {0}. ||| Eliminat din {0}.
No {0} in {1}. ||| Niciun {0} în {1}.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| Ștergi VarIable Weather Everywhere din {0}? Setările sale VarIableWeather.ini vor fi șterse și ele.
New Setup: {0} ||| Configurare nouă: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Runner: {0}. Verifică actualizările, apoi joacă Series S sau Series X.
Install latest release ({0}) ||| Instalează ultima versiune ({0})
Reinstall latest release ({0}) ||| Reinstalează ultima versiune ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| Versiunea {0} este instalată, dar Pornește jocul pornește build-ul din sursă. Instalează o versiune pentru a o folosi din nou.
Choose a {0} release to download: ||| Alege o versiune {0} de descărcat:
{n0} of {n1} ||| {n0} din {n1}
{n0} of {n1} components ||| {n0} din {n1} componente
Use Pre-Settings ||| Folosește Pre-Settings
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| Setează fișierele runtime, Ultimate Edition, opțiunile de lansare și setările jocului pentru o placă AMD sau NVIDIA.
Fix ||| Remediere
Check for updates ||| Caută actualizări
FRAME GENERATION ||| Generarea de cadre
FRAME RATE ||| Rata de cadre
GAME EXE (game_scarlett_master.exe) ||| Exe-ul jocului (game_scarlett_master.exe)
Launch Options ||| Opțiuni de lansare
The newest release whose tag starts with v. ||| Cea mai nouă versiune al cărei tag începe cu v.
Pick any release whose tag starts with v, from the list. ||| Alege din listă orice versiune al cărei tag începe cu v.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| Meniul F10 al jocului: imagine, upscaling, latență, ray tracing și restul.
Hide this notice ||| Ascunde această notificare
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| Găsit automat: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. Folderul nu poate fi modificat aici.
Larp More Better Save folder ||| Folder de salvări Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| Instalează worldsmith.dll în runner-ele alese: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp și Larp-AMD. Original CNF nu este inclus. Notă: Pentru Vodka și Vodka-RDNA, mod-ul se încarcă doar când este pornit din AmericasLauncher.
Trading mod ||| Mod de tranzacționare
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| Această secțiune Despre explică ce este Leonida Exchange și ce fac butoanele sale. Este un mod de tranzacționare pentru joc; Instalează îl adaugă în runner-ul ales, Actualizează mută copiile instalate la cea mai nouă versiune, iar Șterge îl elimină din nou. GitHub deschide pagina proiectului cu sursa, notele de lansare și raportările de erori, ca să poți citi ce modifică mod-ul înainte de instalare.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Instalează Leonida Exchange 1.1.0 (VISE 0.6.0) în runner-ul ales. Necesită versiunea jocului 1.0.2.1. Lista de compatibilitate a autorului nu include VIctory - Bogdy, deci nu este testat acolo. Închide jocul înainte de instalare sau ștergere.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Ștergerea elimină doar fișierele instalate de launcher și restabilește fișierele pe care le-a înlocuit. Salvările tale și LeonidaExchange.history sunt păstrate.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys nu funcționează în unele misiuni și poate să te împiedice să le termini. Creatorii de mod-uri lucrează la aceste probleme.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo poate declanșa o alertă de virus, fals pozitiv. Dacă nu îl poți descărca, încearcă alt mod. Creatorii de mod-uri lucrează la această problemă.
Add a mod: a zip, a .dll or a .asi ||| Adaugă un mod: un zip, un .dll sau un .asi
VIctory - Bogdy Mods Folder ||| Folder de mod-uri VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| Un zip își păstrează structura: un folder de mod-uri din interior merge aici, orice altceva merge lângă victory-amd.exe. Un .dll merge aici, un .asi merge lângă joc. Folderul de date nu este niciodată scris de un mod.
Launcher settings ||| Setările launcher-ului
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| Versiunea pe care o ai, când caută launcher-ul una nouă, unde se află jocul și opțiunile de lansare ale fiecărui runner.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| Când este activat, launcher-ul se deschide pe tot ecranul la fiecare pornire. Dezactivează-l pentru a-l deschide într-o fereastră normală.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (pe controller, ține apăsat
, then press ||| , apoi apasă
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . Instalarea întreabă în ce runner-e să o pui. Pot fi alese doar runner-ele deja instalate. Programul de instalare este Install-VISE.cmd al VISE, din cea mai nouă versiune VISE, și păstrează vise.ini și setările tale.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; dacă F7 intră în conflict cu alt mod, schimbă open_key în menyooStuff\menyooConfig.ini.
Americas Launcher ||| Americas Launcher
Build commit ||| Commit de build
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| Editor de personaj: schimbă înfățișarea personajului tău în joc, precum corpul, fața și ținuta. Instalarea întreabă pentru ce runner este. Deschide editorul în joc cu
Checks whether a newer release is available. ||| Verifică dacă este disponibilă o versiune mai nouă.
Console ||| CONSOLĂ
Copy ||| Copiază
D-pad Right ||| Cruce dreapta
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Ștergerea elimină fișierele VISE din runner-e. Mod-urile care folosesc VISE (Custom Radio, Leonida Exchange, Ober Driver, mod-uri Portwatch) încetează să funcționeze până când VISE este reinstalat.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| Nu îl folosi împreună cu un alt mod de tastatură și mouse (de exemplu Truekeys). Ele modifică aceleași comenzi și se bat între ele.
Download the runtime files next to the game exe. ||| Descarcă fișierele runtime lângă exe-ul jocului.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| Pentru Darner, activează mod-urile când ți se cere în timpul instalării. Poți schimba și Load mods din Setări joc → Alte setări → Unelte.
Français ||| Français
Galego ||| Galego
Game Extension ||| Extensie joc
PC Specific and Fixes ||| Specifice PC și remedieri
Game folder ||| Folderul jocului
Game settings ||| Setările jocului
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| Rutare GPS în joc și zoom al hărții mini
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene este un mod de gameplay care adaugă un meniu în joc cu unelte de gameplay pentru runner-ele compatibile. Instalarea întreabă pentru ce runner este, iar Actualizează mută copiile instalate la cea mai nouă versiune. Deschide meniul în joc cu
Keybind settings ||| Setări taste
LMB ||| LMB
Larp Based ||| Bazat pe Larp
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| Folder de mod-uri Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| Lansează cu Series S sau Series X, obține fișierele runtime, instalează sau actualizează.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange este un mod de tranzacționare pentru joc. Instalarea îl adaugă în runner-ul ales, Actualizează mută copiile instalate la cea mai nouă versiune, iar Șterge îl elimină din nou. GitHub deschide pagina proiectului cu sursa, notele de lansare și raportările de erori.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| Mod-uri pentru VIctory și runner-ele larp
Native keyboard and mouse ||| Tastatură și mouse native
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| Tastatură și mouse native pentru joc. Tastele și butoanele mouse-ului merg către acțiunile jocului, astfel încât fiecare acțiune poate avea propria tastă, indicațiile de pe ecran arată acea tastă, iar mouse-ul rotește camera 1:1. Mai mult: conducere cu mouse-ul în vehicule, un telefon cu ecran tactil pe care îl atingi cu mouse-ul și mini-jocuri cu mouse, precum sala de sport, biliardul și pescuitul.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver este un script VISE. Vise Mod trebuie instalat mai întâi în runner.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver este o slujbă de taxi pe telefon. Începe un tur în aplicația sa Ober Driver, acceptă sau refuză cereri de cursă cu un punct de ridicare și o destinație și condu curse în aproape orice vehicul. Pasagerii așteaptă afară sau ies pe ușă, își găsesc drumul spre mașina ta și reacționează la felul în care conduci. Plata și bacșișurile merg în contul tău BuckMe sau în numerar, iar statisticile sunt păstrate pe fiecare salvare. Instalarea copiază scripturile în fiecare runner ales. Verifică actualizări compară cu cea mai nouă versiune, iar Șterge elimină doar fișierele Ober Driver.
Open settings ||| Deschide setările
Open the Larp More Better GitHub page in your browser. ||| Deschide pagina GitHub Larp More Better în browserul tău.
Other Runners ||| Alte runnere
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart adaugă un magazin în modul poveste al VODKA. Aplicația sa de telefon vinde mașini, case, afaceri, bărci și mobilier din catalogul Pandakea. Deschide telefonul în joc pentru a răsfoi și cumpăra. Funcționează offline, doar în modul poveste. Instalarea copiază modul în Vodka. Prima instalare descarcă pachetul complet; instalările și actualizările ulterioare descarcă doar DLL-ul.
Phone Apps ||| Aplicații telefon
Pick a release from the list. ||| Alege o versiune din listă.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| Apasă
Remove JF PC Native Controls ||| Elimină JF PC Native Controls
Remove Ober Driver from the runners ||| Elimină Ober Driver din runner-e
Remove VISE from the runners ||| Elimină VISE din runner-e
Remove the ViceX files (only the ones ViceX added) ||| Elimină fișierele ViceX (doar cele adăugate de ViceX)
Remove x3GPS.dll (only the copy the launcher made) ||| Elimină x3GPS.dll (doar copia făcută de launcher)
Ride-hailing job ||| Slujbă de taxi
Runner ||| RUNNER
Shop mod ||| Mod de magazin
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| Opțiunile grafice ale jocului (rezoluție, rata de cadre, upscaler și altele).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| Folderul de mod-uri al Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Apare după ce Larp More Better este instalat. Folderul nu poate fi modificat aici.
The newest release. ||| Cea mai nouă versiune.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| Meniu Trainer și Co-Op online pentru runner-ele DirectX 12. Generează vehicule și personaje, schimbă opțiunile jucătorului și ale lumii și joacă împreună online în sesiuni co-op. Instalarea întreabă pentru ce runner este. Deschide-l în joc cu
Trainer menu and script loader ||| Meniu Trainer și încărcător de scripturi
Trainers ||| Trainere
Update now ||| Actualizează acum
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| Versiune: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX este un trainer gratuit pentru modul poveste din GTA VI: 438 de opțiuni în 12 limbi, fără telemetrie. Apasă
in the game to open the menu. ||| în joc pentru a deschide meniul.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod este extensia de scripturi pe care rulează meniul trainer, scripturile Luau și multe mod-uri. Deschide meniul trainer în joc cu
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI adaugă un meniu trainer pe care îl deschizi din joc, cu opțiuni pe care le activezi în timpul jocului. Instalarea descarcă worldsmith.dll și îl copiază în fiecare runner ales. Sunt oferite doar runner-ele instalate. Repornește jocul, apoi apasă
for Darner, and ||| pentru Darner, și
for ReVIctory. ||| pentru ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| pentru Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy și Original CNF,
opens and closes its menu. Works on game build 1.0.2.1 only. ||| deschide și închide meniul său. Funcționează doar pe versiunea jocului 1.0.2.1.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| în timp ce joci, pentru a deschide meniul de taste. Apasă pe o tastă, apoi apasă noua tastă. Setări taste deschide native-bindings.ini, unde sunt păstrate tastele.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS îmbunătățește GPS-ul din joc. Ruta sa alege drumuri rezonabile, inclusiv drumurile cu sens opus, și se îndreaptă spre partea mai bună a marcajului. Planifică după distanța cea mai scurtă, nu cea mai rapidă, și îți permite să setezi zoom-ul hărții mini. Tasta:
Add JF PC Native Controls to which runner? ||| Adaugi JF PC Native Controls în ce runner?
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| Adaugă ID-urile de magazin Ultimate Edition și Vice City Pack la opțiunile de lansare (
Auto Save cannot replace a shared saves folder. ||| Auto Save nu poate înlocui un folder de salvări partajat.
Automatic backup: ||| Copie de rezervă automată:
CNF-Larp was copied to ||| CNF-Larp a fost copiat în
Check failed: ||| Verificarea a eșuat:
Check the Custom Runner URL and source folder ||| Verifică URL-ul runner-ului personalizat și folderul sursă
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| Compară cea mai nouă versiune VIctory - Bogdy cu cea instalată. Nu se descarcă nimic.
Choose a VIctory - Bogdy mod ||| Alege un mod VIctory - Bogdy
Choose a VIctory - Bogdy release to install: ||| Alege o versiune VIctory - Bogdy de instalat:
Choose a release to install. ||| Alege o versiune de instalat.
Choose a release: ||| Alege o versiune:
Choose the saves folder ||| Alege folderul de salvări
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| Alege placa ta grafică. Fișierele runtime, opțiunile de lansare și setările jocului sunt configurate pentru ea.
Close any running game and wait for save or folder operations to finish before restoring. ||| Închide orice joc care rulează și așteaptă ca operațiile de salvare sau de folder să se termine înainte de restaurare.
Close any running game and wait for save or folder operations to finish first. ||| Închide orice joc care rulează și așteaptă mai întâi ca operațiile de salvare sau de folder să se termine.
Close the game first, then install JF PC Native Controls. ||| Închide mai întâi jocul, apoi instalează JF PC Native Controls.
Close the game first, then install PandaMart. ||| Închide mai întâi jocul, apoi instalează PandaMart.
Close the game first, then remove JF PC Native Controls. ||| Închide mai întâi jocul, apoi elimină JF PC Native Controls.
Close the game first, then remove PandaMart. ||| Închide mai întâi jocul, apoi elimină PandaMart.
Cool Start failed: ||| Cool Start a eșuat:
Could not check for updates. See the log. ||| Nu s-au putut verifica actualizările. Vezi jurnalul.
Could not check the release page: ||| Nu s-a putut verifica pagina versiunii:
Could not delete darner.exe: ||| Nu s-a putut șterge darner.exe:
Could not delete everything about ReVIctory: ||| Nu s-a putut șterge tot ce ține de ReVIctory:
Could not delete everything about darner: ||| Nu s-a putut șterge tot ce ține de darner:
Could not delete everything: ||| Nu s-a putut șterge totul:
Could not delete victory.exe: ||| Nu s-a putut șterge victory.exe:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Nu s-a putut determina folderul de date al Vodka. Verifică LARP_DATA_DIR în Opțiuni de lansare.
Could not download Custom Radio with Vise Mod: ||| Nu s-a putut descărca Custom Radio with Vise Mod:
Could not download Kerosene: ||| Nu s-a putut descărca Kerosene:
Could not download Menyoo DX12: ||| Nu s-a putut descărca Menyoo DX12:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Nu s-a găsit folderul de date al Vodka. Verifică LARP_DATA_DIR în Opțiuni de lansare.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| Nu s-a putut obține programul de instalare Custom Radio with Vise Mod pentru eliminare:
Could not install SumoNoir Achievements: ||| Nu s-a putut instala SumoNoir Achievements:
Could not install World Smith Trainer VI: ||| Nu s-a putut instala World Smith Trainer VI:
Could not load the other releases from the release page: ||| Nu s-au putut încărca celelalte versiuni din pagina de lansare:
Could not load the saves list: ||| Nu s-a putut încărca lista de salvări:
Could not move CNF-Larp: ||| Nu s-a putut muta CNF-Larp:
Could not move everything: ||| Nu s-a putut muta totul:
Could not move the MiniXS folder: ||| Nu s-a putut muta folderul MiniXS:
Could not move the Vodka folder: ||| Nu s-a putut muta folderul Vodka:
Could not move the file: ||| Nu s-a putut muta fișierul:
Could not open browser: ||| Nu s-a putut deschide browserul:
Could not open native-bindings.ini: ||| Nu s-a putut deschide native-bindings.ini:
Could not open the file: ||| Nu s-a putut deschide fișierul:
Could not open the folder: ||| Nu s-a putut deschide folderul:
Could not open the music folder: ||| Nu s-a putut deschide folderul de muzică:
Could not open truekeys.ini: ||| Nu s-a putut deschide truekeys.ini:
Could not read local saves: ||| Nu s-au putut citi salvările locale:
Could not read settings: ||| Nu s-au putut citi setările:
Could not read the Custom Radio with Vise Mod release page: ||| Nu s-a putut citi pagina de lansare Custom Radio with Vise Mod:
Could not read the Custom Radio with Vise Mod releases: ||| Nu s-au putut citi versiunile Custom Radio with Vise Mod:
Could not read the Ober Driver release page: ||| Nu s-a putut citi pagina de lansare Ober Driver:
Could not read the SumoNoir Achievements release page: ||| Nu s-a putut citi pagina de lansare SumoNoir Achievements:
Could not read the SumoNoir Achievements releases: ||| Nu s-au putut citi versiunile SumoNoir Achievements:
Could not read the VISE release page: ||| Nu s-a putut citi pagina de lansare VISE:
Could not read the World Smith Trainer VI release page: ||| Nu s-a putut citi pagina de lansare World Smith Trainer VI:
Could not read the World Smith Trainer VI releases: ||| Nu s-au putut citi versiunile World Smith Trainer VI:
Could not rename the folder to CNF-Larp: ||| Nu s-a putut redenumi folderul în CNF-Larp:
Could not start darner.exe: ||| Nu s-a putut porni darner.exe:
Could not start the Custom Radio with Vise Mod installer: ||| Nu s-a putut porni programul de instalare Custom Radio with Vise Mod:
Could not start the Kerosene script: ||| Nu s-a putut porni scriptul Kerosene:
Could not start the Menyoo installer: ||| Nu s-a putut porni programul de instalare Menyoo:
Delete Achievements.dll from: ||| Șterge Achievements.dll din:
Delete everything in the mods folder of ||| Șterge tot din folderul de mod-uri al
Delete failed: ||| Ștergerea a eșuat:
Delete worldsmith.dll from: ||| Șterge worldsmith.dll din:
Download ||| Descarcă
Download the newest Stable or Experimental source and build it. ||| Descarcă cea mai nouă sursă Stabilă sau Experimentală și compilează-o.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| Descarcă fișierele runtime pentru Larp More Better. „Descarcă tot” pune fiecare fișier în folderul său bin, lângă larp.exe.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| Descarcă cea mai nouă versiune VIctory - Bogdy și o dezarhivează în
ERROR: ||| EROARE:
Failed to delete FoxHound: ||| Nu s-a putut șterge FoxHound:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| Doar la prima pornire: Vodka-RDNA compilează shadere pe placa ta AMD. Poate dura aproximativ 10 până la 25 de minute, iar încărcările sunt lente, așa că nu îl închide.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub nu a oferit o sumă SHA-256 pentru această descărcare PandaMart, așa că nu poate fi verificată. Instalezi oricum?
Input: ||| Intrare:
Install " ||| Instalează „
Install Larp More Better first. ||| Instalează mai întâi Larp More Better.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| Instalează VISE în runner-ele alese. Runner-ele neinstalate nu pot fi alese.
Install VIctory - Bogdy first (Install / Update). ||| Instalează mai întâi VIctory - Bogdy (Instalează / Actualizează).
Install ViceX ||| Instalează ViceX
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| Instalează mai întâi Vodka. PandaMart merge în folderul de mod-uri de lângă vodka.exe.
Install cancelled because a game, backup, or folder operation started while downloading. ||| Instalare anulată deoarece a pornit un joc, o copie de rezervă sau o operație pe folder în timpul descărcării.
Install cancelled. ||| Instalare anulată.
Install did not finish. Check the log. ||| Instalarea nu s-a terminat. Verifică jurnalul.
Install failed: ||| Instalarea a eșuat:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| Instalează scriptul Ober Driver în runner-ele alese. Runner-ele fără VISE 0.9.0 sau mai nou nu pot fi alese.
Install x3GPS ||| Instalează x3GPS
Installed (manual install). ||| Instalat (instalare manuală).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| Leonida Exchange nu a putut fi instalat:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| Poate să nu funcționeze pe toate runner-ele. Se știe că funcționează pe Vodka, Larpcity, Larp More Better și Original Larp.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile nu a pornit:
NVIDIA driver profile ||| Profilul driverului NVIDIA
NVIDIA profile command timed out. ||| Comanda profilului NVIDIA a expirat.
NVIDIA profile query timed out. ||| Interogarea profilului NVIDIA a expirat.
NVIDIA profile… ||| Profil NVIDIA…
NVIDIA shader heap unavailable. ||| Shader heap NVIDIA indisponibil.
New Setup: MiniXS ||| Configurare nouă: MiniXS
No Custom Radio with Vise Mod release with ||| Nicio versiune Custom Radio with Vise Mod cu
No ViceX release with a vX.Y.Z tag was found. ||| Nu s-a găsit nicio versiune ViceX cu tag-ul vX.Y.Z.
No release with a zip was found on the release page. ||| Nu s-a găsit nicio versiune cu zip pe pagina de lansare.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| Niciun runner nu are instalat VISE 0.9.0 sau mai nou. Instalează mai întâi VISE (cardul Vise Mod).
No saves folder yet: ||| Încă nu există folder de salvări:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| Nu este instalat încă niciun runner compatibil. Instalează mai întâi Vodka, Vodka-RDNA, Larpcity, Larp More Better sau VIctory - Bogdy.
No supported runner was found on this computer. ||| Nu s-a găsit niciun runner compatibil pe acest computer.
No verified saves folder is available for the selected runners. ||| Nu există un folder de salvări verificat pentru runner-ele selectate.
No x3GPS release with a vX.Y.Z tag was found. ||| Nu s-a găsit nicio versiune x3GPS cu tag-ul vX.Y.Z.
Not saved: ||| Nesalvat:
Other mods in these runners still use VISE: ||| Alte mod-uri din aceste runner-e folosesc încă VISE:
Output: ||| Ieșire:
Pre-Settings did not finish: ||| Pre-Settings nu s-a terminat:
PresentMon ||| PresentMon
Re-Save failed: ||| Re-Salvarea a eșuat:
Re-Saved: ||| Re-salvat:
Remove Leonida Exchange from: ||| Elimină Leonida Exchange din:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| Elimini PandaMart din folderul de mod-uri al VODKA? DLL-ul și catalogul sale sunt șterse. pandamart.ini (setările tale) și salvările tale sunt păstrate.
Removed the ViceX files. ||| Fișierele ViceX au fost eliminate.
Removed x3GPS. ||| x3GPS a fost eliminat.
Restore " ||| Restaurează „
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| Selectează
Select Modmee Version ||| Selectează versiunea Modmee
Select Version - VIctory - Bogdy ||| Selectează versiunea - VIctory - Bogdy
Select version ||| Alegeți versiunea
Set your Game Folder in the launcher settings first. ||| Setează mai întâi Folderul jocului în setările launcher-ului.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| Se configurează Pre-Settings. Se aplică profilul NVIDIA…
Setting up Pre-Settings. Downloading: ||| Se configurează Pre-Settings. Se descarcă:
Setting up Pre-Settings. Writing launch options… ||| Se configurează Pre-Settings. Se scriu opțiunile de lansare…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| Configurare finalizată. Pornește jocul o dată: setările sale grafice sunt scrise imediat ce jocul creează fișierul de setări.
Setup complete. You can start the game now. ||| Configurare finalizată. Poți porni jocul acum.
Shader Replace ||| Înlocuire shadere
Skipped ||| Sărit
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| Ceva rulează încă pentru acest runner. Așteaptă până se termină sau oprește jocul de pe pagina lui.
That runner no longer has a saves folder. ||| Acest runner nu mai are un folder de salvări.
The Vodka folder was moved to: ||| Folderul Vodka a fost mutat în:
The game's settings file is not there yet. Run Configure and start the game once. ||| Fișierul de setări al jocului nu există încă. Rulează Configurare și pornește jocul o dată.
The previous shared saves were kept at ||| Salvările partajate anterioare au fost păstrate în
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| Descărcarea runtime-ului nu s-a terminat. Nimic altceva nu a fost modificat. Verifică jurnalul, apoi încearcă din nou.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| Aceleași opțiuni ca meniul F10 al jocului. Modificările se salvează imediat; jocul le citește la pornire.
The save folder is gone. Start the game once, then press Refresh. ||| Folderul de salvări a dispărut. Pornește jocul o dată, apoi apasă Reîmprospătează.
The settings file could not be read: ||| Fișierul de setări nu a putut fi citit:
The update is ready. It installs when the running install or game has finished. ||| Actualizarea este gata. Se instalează când instalarea sau jocul care rulează s-a terminat.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Această versiune JF PC Native Controls nu are o listă SHA-256, așa că descărcarea nu poate fi verificată. Instalezi oricum?
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| Folosește Pre-Settings -
Use Pre-Settings for AMD ||| Folosește Pre-Settings pentru AMD
Use Pre-Settings for Nvidia ||| Folosește Pre-Settings pentru Nvidia
VISE was not removed, because its installer could not be downloaded: ||| VISE nu a fost eliminat, deoarece programul său de instalare nu a putut fi descărcat:
ViceX is not installed for any runner. ||| ViceX nu este instalat pentru niciun runner.
Vodka now uses ||| Vodka folosește acum
Wait until LMB has finished. ||| Așteaptă până când LMB termină.
Which runner is ViceX for? ||| Pentru ce runner este ViceX?
Which runner is x3GPS for? ||| Pentru ce runner este x3GPS?
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe trebuie descărcat în folderul unde se află fișierele jocului și exe-ul jocului
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini se creează prima dată când jocul pornește cu mod-ul. Pornește jocul o dată, închide-l, apoi apasă din nou aici.
x3GPS is not installed for any runner. ||| x3GPS nu este instalat pentru niciun runner.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| Funcționează cu: Darner, Larpcity (comunitate), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| Funcționează cu: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| Funcționează cu: Vodka, Larpcity (comunitate), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| Funcționează cu: Vodka, Larpcity (comunitate), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Funcționează cu: Vodka, Larpcity (comunitate), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| Funcționează cu: Vodka, Vodka-RDNA, Larpcity (comunitate), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| Funcționează cu: Vodka, Vodka-RDNA, Larpcity (comunitate), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| Funcționează cu: Vodka, Vodka-RDNA, Larpcity (comunitate), Larp More Better, VIctory - Bogdy. Instalarea îl adaugă la fiecare dintre acestea care este instalat. Larpcity, Larp More Better și VIctory - Bogdy au env.ini modificat; propriul tău env.ini este păstrat ca env-old.ini și restaurat prin Șterge.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Funcționează cu: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (comunitate), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Funcționează cu: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (comunitate), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| Funcționează cu: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: nu s-a găsit niciun runner instalat pentru actualizare.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| Deoarece Vodka nu mai funcționează pe bază de build-uri, modurile tale au fost șterse. Descarcă-le din nou din pagina Mods.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| Direct în joc, fără nicio apăsare
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| Sare peste cele două apăsări pe care jocul le așteaptă înainte să pornească: ecranul de start ACCOUNT PICKER / PLAYER și mesajul „Controller Disconnected” care ar urma. Jocul trece direct de la compilarea shaderelor la încărcarea celei mai recente salvări.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| Nu se trimite și nu se simulează nicio intrare: modul rulează codul jocului la care duce o apăsare. Tastatura, mouse-ul sau controlerul funcționează apoi ca de obicei.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Funcționează cu: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Modifică codul jocului în memorie, deci runnerul nu contează. Instalarea întreabă care îl primește și copiază larp_skip_player_inputs.dll în folderul său mods. Doar versiunea de joc 1.0.2.1: pe orice altă versiune modul nu schimbă nimic.
Open log ||| Deschide jurnalul
Remove Skip Player Inputs ||| Elimină Skip Player Inputs
Add Skip Player Inputs to which runner? ||| La ce runner adăugați Skip Player Inputs?
Close the game first, then install Skip Player Inputs. ||| Închideți mai întâi jocul, apoi instalați Skip Player Inputs.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Această versiune Skip Player Inputs nu are o listă SHA-256, deci descărcarea nu poate fi verificată. O instalați oricum?
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0} este instalat în {1}. Următoarea pornire duce direct în joc.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| Modul își scrie jurnalul prima dată când jocul pornește cu el. Porniți jocul o dată, apoi apăsați din nou aici.
Could not open the log: {0} ||| Jurnalul nu a putut fi deschis: {0}
Close the game first, then remove Skip Player Inputs. ||| Închideți mai întâi jocul, apoi eliminați Skip Player Inputs.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| Eliminați Skip Player Inputs? DLL-ul său este șters din fiecare runner care îl are. Ecranul de start revine la următoarea pornire.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| Nu s-a găsit nicio versiune Skip Player Inputs cu larp_skip_player_inputs.dll.
Get DLSS Runtime ||| Obține runtime DLSS
Get FSR Runtime ||| Obține runtime FSR
Get SDL3 (Controller Support) ||| Obține SDL3 (suport pentru controllere)
Downloading SDL3... ||| Se descarcă SDL3...
SDL3.dll is in the Darner folder. ||| SDL3.dll se află în folderul Darner.
SDL3 download failed. See the log. ||| Descărcarea SDL3 a eșuat. Vezi jurnalul.
Download the DLSS, FSR and SDL3 files Darner can use. ||| Descarcă fișierele DLSS, FSR și SDL3 pe care Darner le poate folosi.
Graphics card ||| Placă grafică
Move Runner folder to another location ||| Mută folderul runnerului în altă locație
Check updates for all mods ||| Caută actualizări pentru toate modurile
Update all mods ||| Actualizează toate modurile
Another mod is being installed or checked. Wait for it to finish. ||| Alt mod este instalat sau verificat. Așteaptă să termine.
Close the game first, then update the mods. ||| Închide întâi jocul, apoi actualizează modurile.
Checking {0}... ||| Se verifică {0}...
Updating {0}... ||| Se actualizează {0}...
Updates available: ||| Actualizări disponibile:
Updated: ||| Actualizate:
Could not check or update: ||| Nu s-a putut verifica sau actualiza:
All installed mods are up to date. ||| Toate modurile instalate sunt la zi.
Music in the game's radio ||| Muzică în radioul jocului
""";
}
