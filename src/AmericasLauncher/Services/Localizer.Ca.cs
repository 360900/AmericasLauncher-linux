// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Catalan text. Keep placeholders and literal command lines intact.
public static partial class Localizer
{
    private const string CaData = """
- New Update available ||| - Actualització disponible
Minimize ||| Minimitzar
Maximize / Restore ||| Maximitzar / Restaurar
Close ||| Tancar
Github Page ||| Pàgina de GitHub
Home ||| Inici
Launch ||| Inicia
Save ||| Partides desades
Mods ||| Mods
Port Status ||| Estat de l’adaptació
Runners ||| Executors
Settings ||| Configuració
Language ||| Idioma
A new launcher update is available ||| Hi ha una versió nova del llançador
Questions & Requests? ||| Preguntes o suggeriments?
Collapse menu ||| Redueix el menú
Expand menu ||| Amplia el menú
General ||| General
Library ||| Biblioteca
More ||| Més
Show runner pages ||| Mostra les pàgines dels runners
Hide runner pages ||| Amaga les pàgines dels runners
Latest ||| Darrera
Contributors ||| Col·laboradors
release ||| versió
releases ||| versions
Newer ||| Més recent
Older ||| Més antiga
change ||| canvi
changes ||| canvis
areas ||| àrees
fix ||| correcció
fixes ||| correccions
Fix ||| Correcció
Click here ||| Fes clic aquí
Rename this runner ||| Canvia el nom de l’executor
Launch options for this runner ||| Opcions d’inici de l’executor
Runner Status ||| Estat de l’executor
Please select a runner ||| Selecciona un executor
Runner Settings ||| Configuració de l’executor
GPU: Off ||| GPU: desact.
Console: OFF ||| Consola: no
Console: N/A ||| Consola: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Tria AMD o Nvidia segons la teva targeta gràfica. Tria Desactivat per desactivar els paràmetres recomanats.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Fes clic per a alternar entre Xbox Series X, Xbox Series S i no per a aquest runner.
↻  Update Source ||| ↻  Actualitzar codi
Download or update the runner's source with git. Nothing is built or run. ||| Descarrega o actualitza el codi font de l’executor amb Git. Aquest pas no compila ni executa el codi.
Install / Update ||| Instal·lar / Actualitzar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila el codi ja descarregat. El codi no s'actualitza.
▶  Launch Game ||| ▶  Iniciar joc
Ultrawide (native) ||| Ultrapanoràmic (natiu)
Start maximized ||| Inicia amb la finestra maximitzada
Emulator version: - ||| Versió de l'emulador: -
Emulator version: not installed ||| Versió de l'emulador: no instal·lat
Emulator version: unknown ||| Versió de l'emulador: desconeguda
Emulator version: {0} ||| Versió de l'emulador: {0}
Source: {0} · not built yet ||| Codi: {0} · encara sense compilar
Source: {0} · built: {1} ||| Codi: {0} · compilat: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Ves a Configuració i selecciona la carpeta del joc i el fitxer executable.
Send ||| Enviar
Git is unavailable ||| Git no està disponible
Downloaded, not built ||| Descarregat, sense compilar
Not installed ||| No instal·lat
Checking for updates... ||| Buscant actualitzacions...
Source newer than build ||| Codi més recent que la compilació
Up to date ||| Al dia
New update available ||| Actualització disponible
Could not check for updates ||| No es va poder buscar actualitzacions
Best with Both ||| Millor amb ambdues
Best with AMD ||| Millor amb AMD
Best with Nvidia ||| Millor amb Nvidia
Best with Unknown ||| Millor amb desconeguda
Custom GitHub Repository ||| Repositori de GitHub personalitzat
Green: Runner is installed and up to date. ||| Verd: l’executor està instal·lat i al dia.
Red: Runner repository was deleted or is no longer working. ||| Rojo: el repositori de l’executor va ser eliminat o ja no funciona.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Groc: hi ha codi nou en el repositori (Actualitzar codi) o està descarregat però sense compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Groc: l’executor està instal·lat, però hi ha una actualització disponible.
Black: Runner is not built yet. ||| Negre: l’executor encara no està compilat.
Black: Runner is not installed yet. ||| Negre: l’executor encara no està instal·lat.
Welcome to Americas Launcher ||| Et donem la benvinguda a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instal·la un executor, tria els teus ajustos i llança la teva pròpia còpia del joc. El llançador és gratuït i sempre ho serà.
Quick Play ||| Inici ràpid
Start setup ||| Iniciar configuració
Check Update ||| Cerca actualitzacions
Build ||| Compilar
Play ||| Juga
Update ||| Actualitzar
Quick Play settings ||| Configuració de l’inici ràpid
Change Settings ||| Canvia la configuració
New Setup ||| Nova configuració
Delete Setup ||| Eliminar configuració
Planned / Future Updates ||| Actualitzacions planificades / futures
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  S'afegiran més idiomes al llançador (ja estan disponibles anglès, rus, espanyol, francès, turc, polonès, portuguès i xinès simplificat).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  S'afegirà l’executor Kelvaroq. El seu desenvolupador encara l'està creant i s'afegirà aquí quan es publiqui.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  S'admetran les actualitzacions dels executors, i el llançador es mantindrà al dia amb elles.
Release Notes ||| Notes de la versió
Record run ||| Enregistra
Frame count ||| Nombre de fotogrames
Slowest {0} · FPS ||| {0} més lent · FPS
Measure performance ||| Mesura el rendiment
Use the same route and settings. FPS is based on PresentMon intervals. ||| Utilitza la mateixa ruta i configuració. Els FPS es calculen amb els intervals de PresentMon.
Import CSV ||| Importa CSV
Copy report ||| Copia l’informe
Export JSON ||| Exporta JSON
Clear results ||| Esborra els resultats
Average FPS ||| FPS mitjans
Duration (s) ||| Durada (s)
Swap chains ||| Cadenes d’intercanvi
Start a game or import a PresentMon CSV. ||| Inicia un joc o importa un CSV de PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Vols executar aquesta consola de PresentMon? La captura comença en 5 segons.
Reports include measurements only. ||| Els informes només inclouen les mesures.
Capture failed. Check the game and PresentMon. ||| La captura ha fallat. Comprova el joc i PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Tria un CSV d’un sol procés amb MsBetweenPresents.
Report copied. ||| S’ha copiat l’informe.
Copy or save log ||| Copia o desa el registre
Copy log ||| Copia el registre
Save log ||| Desa el registre
Log copied. ||| S’ha copiat el registre.
Common paths are hidden. Remove any remaining personal details before sharing. ||| S’han amagat els camins habituals. Suprimeix les altres dades personals abans de compartir-lo.
Apply ||| Aplica
Vodka in Larp Based ||| Vodka a Larp Based
Gimzzy in Larp Based ||| Gimzzy a Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| No calen tots els components per executar el joc. Descarrega només els que necessitis.
Buy me a coffee ||| Convida'm a un cafè
Runner: {0}. Check Update, Build, then Play. ||| Executor: {0}. Buscar actualització, Compilar i després Jugar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configura-ho una vegada: tria un executor i els seus ajustos. Després només queda Buscar actualització, Compilar i Jugar.
Darner has nothing to build: Update downloads darner.exe. ||| Darner no té res a compilar: Actualitzar descàrrega darner.exe.
Setup saved. Press Check Update. ||| Configuració guardada. Prem Buscar actualització.
Checking... ||| Comprovant...
darner.exe is not downloaded yet. Press Update. ||| darner.exe encara no està descarregat. Prem Actualitzar.
A new release is available ({0}). Press Update. ||| Hi ha una versió nova ({0}). Prem Actualitzar.
A new release is available. Press Update. ||| Hi ha una versió nova. Prem Actualitzar.
Up to date. ||| Al dia.
Not installed yet. Press Update to download it, then Build. ||| Encara no està instal·lat. Prem Actualitzar per a descarregar-ho i després Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Aquest Custom Runner encara no té URL de GitHub. Usa l'engranatge > Canviar ajustos.
Could not read the latest release. ||| No es va poder llegir l'última versió.
Could not check (offline or git missing). ||| No es va poder comprovar (sense connexió o mancada git).
Could not check: {0} ||| No es va poder comprovar: {0}
Rename runner ||| Canvia el nom de l’executor
Name for this Custom Runner: ||| Nom d'aquest Custom Runner:
OK ||| Acceptar
Cancel ||| Cancel·lar
Next ||| Següent
1. Choose the runner for Quick Play: ||| 1. Tria l’executor per al inici ràpid:
Darner: DLSS settings ||| Darner: ajustos de DLSS
{0}: Custom Runner settings ||| {0}: ajustos del Custom Runner
{0}: Recommended settings & Launch options ||| {0}: ajustos recomanats i opcions de llançament
Save and finish setup ||| Guardar i acabar la configuració
Save and close ||| Guardar i tancar
New Custom Runner ||| Nou Custom Runner
{0}: settings ||| {0}: ajustos
Add runner ||| Afegeix el runner
Enter the GitHub URL of this Custom Runner first. ||| Primer introdueix la URL de GitHub d'aquest Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Eliminar la configuració de inici ràpid? Els executors instal·lats i els seus ajustos es conserven.
Start a new setup? It replaces the current one. ||| Iniciar una nova configuració? Reemplaçarà l'actual.
  by TrustNo1-Coder |||   per TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Abans es deia Nvidia - VIctory: ara es diu Darner, però funciona igual. Millor amb Nvidia. Instal·lar descàrrega el darner.exe més recent de les versions de Darner en git.gtahub.st; Jugar amb Framegen ho inicia i mostra el seu registre a baix.
1. Get the runner ||| 1. Obtenir l’executor
Install ▾ ||| Instal·lar ▾
Install last ||| Instal·lar l'última
Install old ||| Instal·lar una antiga
Downloads the newest darner.exe. ||| Descàrrega el darner.exe més recent.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Instal·lar l'última» descàrrega el darner.exe més recent. «Instal·lar una antiga» et deixa triar una versió anterior. Ambdues pregunten on guardar-ho.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Tria una versió anterior de darner.exe, per si la més recent falla.
Install an older version ||| Instal·lar una versió antiga
Choose a release of darner.exe to download: ||| Tria una versió de darner.exe per a descarregar:
Loading releases... ||| Carregant versions...
Could not load the releases: {0} ||| No es van poder carregar les versions: {0}
No releases with a darner.exe were found. ||| No es van trobar versions amb darner.exe.
{0}  (installed) ||| {0}  (instal·lada)
Check for Updates ||| Cerca actualitzacions
Checks whether the runner has a newer release. ||| Comprova si l’executor té una versió més recent.
2. Play ||| 2. Jugar
Play with Framegen ||| Jugar amb Framegen
Starts the downloaded darner.exe. ||| Inicia el darner.exe descarregat.
Stop ||| Detenir
3. DLSS settings ||| 3. Ajustos de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Els mateixos ajustos que el menú F1 del joc, guardats en darner-settings.txt (només es canvien aquests; la resta de l'arxiu es queda igual). S'apliquen en el pròxim inici.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Per a canviar aquests ajustos, instal·la l’executor Darner i executa el joc una vegada. L'arxiu d'ajustos es crea automàticament en executar-lo.
Frame generation ||| Generació de fotogrames
FRAME GEN TYPE ||| tipus de GENERACIÓ de fotogrames
FRAME RATE CAP ||| LÍMIT de fps
CONSOLE ||| consola
SERIES X PICTURE ||| imatge SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| imatge SERIES S (defineix la manera DLSS)
DLSS MODEL ||| model DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod que no és d'aquest projecte: generació de fotogrames DLSS en targetes RTX 20 i 30.
FPS at the top ||| FPS a dalt
Shows the frame rate at the top of the picture. ||| Mostra la taxa de fotogrames en la part superior de la imatge.
Stats panel (F3) ||| Panell d'estadístiques (F3)
The stats panel in the game. ||| El panell d'estadístiques del joc.
Fullscreen (no border) ||| Pantalla completa (sense vores)
Mouse capture ||| Captura del ratolí
Mouse and keyboard ||| Ratolí i teclat
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Es juga amb ratolí i teclat (les tecles es canvien en el joc: F1 > KEY BINDINGS).
Keybinds ||| Tecles
Preload shaders (next start only) ||| Precarregar shaders (només en el pròxim inici)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crea tots els shaders abans d'iniciar el joc: triga una estona, potser molt. Es fa una vegada, en el pròxim Jugar amb Framegen.
Other settings ||| Altres ajustos
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| La resta del menú F1 del joc: ajustos d'imatge, controls i interruptors de rendiment. Es guarden amb el mateix botó Guardar.
Save settings ||| Guardar ajustos
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Consell: una vegada dins del joc, prem F1 per a obrir el seu propi menú d'ajustos (DLSS, generació de fotogrames, límit de fps i més).
Log ||| Registre
Installed: {0} (release {1}) ||| Instal·lat: {0} (versió {1})
Installed: {0} ||| Instal·lat: {0}
Not installed yet. Click Install. ||| Encara no està instal·lat. Fes clic a Instal·lar.
Downloading darner.exe... ||| Descarregant darner.exe...
Downloading darner.exe... {n0}% ||| Descarregant darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Descarregant darner.exe... {n0} MB
Install failed: {0} ||| Error en instal·lar: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Última versió: {0}. La versió instal·lada es desconeix: fes clic a Instal·lar per a actualitzar.
Up to date (release {0}). ||| Al dia (versió {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Hi ha una actualització disponible ({0} -> {1}). Fes clic a Instal·lar per a actualitzar.
Could not check (offline?). ||| No es va poder comprovar (sense connexió?).
Loaded from {0} ||| Carregat des de {0}
Saved. Applies at the next start of darner.exe. ||| Guardat. S'aplicarà en el pròxim inici de darner.exe.
Could not save: {0} ||| No es va poder guardar: {0}
Choose the folder with your game files and exe ||| Tria la carpeta amb els arxius i l’executable del joc
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe ha de descarregar-se en la carpeta on estan els arxius del joc i el seu exe (la carpeta que conté game_scarlett_master.exe).
Next, choose that folder. ||| A continuació, tria aquesta carpeta.
Mouse and keyboard defaults (Darner) ||| Valors per defecte de ratolí i teclat (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activa «Ratolí i teclat» i guarda. En el joc, prem F1 > Key bindings (mouse and keyboard) per a canviar les tecles. Es guarden en bindings.ini en {0}.
Sensitivity ||| Sensibilitat
Move up ||| Avançar
Move down ||| Retrocedir
Move left ||| Moure a l'esquerra
Move right ||| Moure a la dreta
Right trigger (RT) ||| Gallet dret (RT)
Left trigger (LT) ||| Gallet esquerre (LT)
Left bumper (LB) ||| Botó esquerre (LB)
Right bumper (RB) ||| Botó dret (RB)
Left stick click (LS) ||| Prémer estic esquerre (LS)
Right stick click (RS) ||| Prémer estic dret (RS)
Menu ||| Menú
View ||| Vista
D-pad up ||| Creuera a dalt
D-pad down ||| Creuera a baix
D-pad left ||| Creuera esquerra
D-pad right ||| Creuera dreta
Data is fetched live from  ||| Les dades s'obtenen en directe de
Loading... ||| Carregant...
Refresh ||| Actualitzar
Overall progress · closest effort to playable ||| Progrés general · el projecte més pròxim a ser jugable
Top 3 avg: --% ||| Mitjana del top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Mitjana del top 3: {0}% · Aconseguit: {1}
Story progress ||| Progrés de la història
Rendering ||| Renderitzat
Performance ||| Rendiment
Stability ||| Estabilitat
What changed ||| Què ha canviat
Click any runner to open its GitHub repository in your browser. ||| Fes clic en qualsevol executor per a obrir el seu repositori de GitHub en el navegador.
Open GitHub ↗ ||| Obrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independent. Obre el seu repositori de GitHub.
Report a test ||| Informar d'una prova
Failed to load: {0} ||| Error en carregar: {0}
All Victory-based runners support this page. ||| Tots els executors basats en Victory admeten aquesta pàgina.
Save folder ||| Carpeta de partides
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Es troba automàticament: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. El identificador del joc és diferent en cada ordinador, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
Open save folder ||| Obre la carpeta de partides desades
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Encara no hi ha carpeta de partides. Instal·la l’executor Darner i executa el joc una vegada; la carpeta es crea automàticament.
Only works with the Darner based runner. ||| Només funciona amb l’executor basat en Darner.
Mods folder ||| Carpeta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. El llançador la crea si no existeix. El executor carrega tots els .dll d'ella en el pròxim inici. La carpeta no es pot canviar aquí.
Open mods folder ||| Obre la carpeta de mods
No mods are installed. ||| No hi ha mods instal·lats.
Installed in the mods folder: {0} ||| Instal·lats en la carpeta de mods: {0}
The mods folder could not be created: {0} ||| No es va poder crear la carpeta de mods: {0}
Open folder ||| Obre la carpeta
Could not open the folder: {0} ||| No es va poder obrir la carpeta: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del joc, la ruta de l'executable, l'emmagatzematge i les actualitzacions del launcher.
Auto Update: OFF ||| Actualització automàtica: no
Auto Update: ON ||| Actualització automàtica: SÍ
Discord RPC: OFF ||| Discord RPC: no
Discord RPC: ON ||| Discord RPC: SÍ
Show Build: OFF ||| Mostrar compilació: no
Show Build: ON ||| Mostrar compilació: SÍ
Current version ||| Versió actual
Current version: v{0} ||| Versió actual: v{0}
Update Now ||| Actualitzar ara
Game Folder ||| Carpeta del joc
Select Game Folder ||| Seleccionar carpeta del joc
Game Executable ||| Executable del joc
Select Game Exe ||| Seleccionar exe del joc
In Settings, select the folder containing your game files. ||| A Configuració, tria la carpeta que conté els fitxers del joc.
In Settings, select the game's .exe file inside the Game Folder. ||| A Configuració, tria el fitxer .exe del joc dins de la carpeta del joc.
Use the folder containing this .exe as your new Game Folder? ||| Vols fer servir la carpeta que conté aquest .exe com a nova carpeta del joc?
Open Settings ||| Obre la configuració
Custom Runners ||| Executors personalitzats
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runners que has afegit des de la llista d'Inici. Introdueix la URL del repositori de GitHub sense «.git» al final. Exemple: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| El nom i la URL s'esborren. Els fitxers instal·lats es conserven.
GitHub repository URL ||| URL del repositori de GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Exemple: https://github.com/Marvisak/VIctory (sense «.git» al final)
Progress and logs for {0} are on its page. ||| El progrés i els registres de {0} són a la seva pàgina.
Recommended Settings & Launch Options ||| Ajustos recomanats i opcions de llançament
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| El que recomana el projecte de cada executor (tria el teu GPU en la pantalla de llançament) i els teus propis arguments i variables addicionals. Els teus tenen prioritat sobre els recomanats.
Recommended settings ||| Ajustos recomanats
Recommended settings: ON ||| Ajustos recomanats: SÍ
Recommended settings: OFF ||| Ajustos recomanats: no
Launch options ||| Opcions de llançament
RUNNER ||| EXECUTOR
EXTRA ARGUMENTS ||| arguments addicionals
Added after the runner's own arguments, e.g. --console series-s ||| S'afegeixen després dels arguments propis de l’executor, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES d'entorn
Name ||| Nom
Value ||| Valor
Remove ||| Llevar
None yet. Add one, or paste a list of NAME=value lines. ||| Encara no hi ha cap. Afegeix una o pega una llista de línies NAME=value.
+ Add ||| + Afegir
Add a variable ||| Afegir una variable
Paste list ||| Pegar llista
Add NAME=value lines from the clipboard ||| Afegeix línies NAME=value des del portapapers
Copy list ||| Copiar llista
Copy these variables as NAME=value lines ||| Còpia aquestes variables com a línies NAME=value
Remove all ||| Llevar totes
Remove every variable for this runner ||| Quitació totes les variables d'aquest executor
Storage & Cache ||| Emmagatzematge i memòria cau
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start elimina les compilacions i les memòries cau predeterminades. Es conserven les partides, els mods i les carpetes personalitzades.
Remove the builds and caches listed below? ||| Vols suprimir les compilacions i les memòries cau de la llista?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Se suprimiran els fitxers d'aquestes carpetes excepte data, saves i mods. Es conservaran les partides exportades, les carpetes personalitzades i els fitxers del joc.
Cool Start (Reset) ||| Cool Start (restablir)
Review default builds and caches before deleting them ||| Revisa les compilacions i les memòries cau predeterminades abans de suprimir-les
Refresh Sizes ||| Actualitzar grandàries
Custom Directories ||| Carpetes personalitzades
Runners Folder ||| Carpeta de executors
Browse... ||| Examinar...
Reset ||| Restablir
Pipeline Cache ||| Memòria cau de pipelines
Pipeline / Shader Cache ||| Memòria cau de pipelines / shaders
Delete Cache ||| Eliminar memòria cau
Installed Runners ||| Executors instal·lats
Delete ||| Esborrar
Review Before Build: OFF ||| Revisar abans de compilar: no
Review Before Build: ON ||| Revisar abans de compilar: SÍ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divideix Instal·lar / Actualitzar a Actualitzar codi (descàrrega l’executor amb git, no compila ni executa res) i Compilar (compila el codi descarregat sense actualitzar-ho), per a poder revisar el codi nou d'un executor abans de compilar-ho.
Select Custom Runners Directory ||| Selecciona la carpeta de executors personalitzats
Select Custom Pipeline / Shader Cache Directory ||| Selecciona la carpeta de la memòria cau de pipelines / shaders
Select the game folder ||| Selecciona la carpeta del joc
Select the game exe (game_scarlett_master.exe) ||| Selecciona l’executable del joc (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Els ajustos recomanats estan desactivats per a Darner (l’executor gestiona els seus propis ajustos).
GPU is set to Off — recommended settings are disabled. ||| La GPU està desactivada: els ajustos recomanats estan desactivats.
This runner has no recommended settings. ||| Aquest executor no té ajustos recomanats.
Arguments: {0} ||| Arguments: {0}
Environment variables: none. ||| Variables d'entorn: cap.
Environment variables: ||| Variables d'entorn:
No runners are installed yet. Install one on the Launch page first. ||| Encara no hi ha executors instal·lats. Primer instal·la un en la pàgina de llançament.
Nothing to paste: copy lines like NAME=value first. ||| Res a pegar: primer copia línies com NAME=value.
Nothing to copy yet. ||| Encara no hi ha res a copiar.
Copied {n0} variable(s) to the clipboard. ||| Es van copiar {n0} variable(s) al portapapers.
Could not copy: {0} ||| No es va poder copiar: {0}
Not saved: {0} ||| No guardat: {0}
Saved. No launch options. It starts normally. ||| Guardat. Sense opcions de llançament. S'inicia amb normalitat.
No launch options. It starts normally. ||| Sense opcions de llançament. S'inicia amb normalitat.
Saved. {n0} variable(s), arguments: {1}. ||| Guardat. {n0} variable(s), arguments: {1}.
Saved. {n0} variable(s). ||| Guardat. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), arguments: {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Afegeix un nom.
A name cannot contain =. ||| Un nom no pot contenir «=».
This name is already in a row above. ||| Aquest nom ja està en una fila anterior.
No releases published yet (current: v{0}). ||| Encara no hi ha versions publicades (actual: v{0}).
Update available: {0} (current: v{1}). ||| Actualització disponible: {0} (actual: v{1}).
You are up to date (v{0}). ||| Estàs al dia (v{0}).
Latest release: {0} (current: v{1}). ||| Última versió: {0} (actual: v{1}).
Could not check for updates: {0} ||| No es va poder buscar actualitzacions: {0}
Update failed: {0} ||| Error en actualitzar: {0}
Update {0} found, but its download is not ready yet. ||| Es va trobar l'actualització {0}, però la seva descàrrega encara no està llesta.
Updating to {0}... the launcher restarts by itself. ||| Actualitzant a {0}... el llançador es reinicia només.
Updating to {0}: {1} ||| Actualitzant a {0}: {1}
Auto Update failed: {0} ||| Error en l'actualització automàtica: {0}
Downloading update... ||| Descarregant actualització...
Extracting update... ||| Extraient actualització...
Restarting launcher... ||| Reiniciant el launcher...
Downloading update... {0}% ||| Descarregant actualització... {0}%
Checking the download... ||| Comprovant la descàrrega...
Installing update... ||| Instal·lant actualització...
Error ||| Error
Cool Start (Clean Reset) ||| Cool Start (restabliment complet)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminarà tots els executors instal·lats (Victory / XCL), la memòria cau de pipelines/shaders i restablirà els arxius locals de Americas Launcher.
Are you sure you want to start fresh? ||| Segur que vols començar de zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completat. Tots els executors i arxius locals s'han restablert.
Cool Start failed: {0} ||| Cool Start va fallar: {0}
Remove all {n0} environment variable(s) for {1}? ||| Llevar les {n0} variable(s) d'entorn de {1}?
Remove all variables ||| Llevar totes les variables
Failed to delete pipeline cache: {0} ||| No es va poder eliminar la memòria cau de pipelines: {0}
Failed to delete {0}: {1} ||| No es va poder eliminar {0}: {1}
No GitHub URL is set for this runner yet. ||| Aquest executor encara no té URL de GitHub.
Could not open browser: {0} ||| No es va poder obrir el navegador: {0}
Before you launch ||| Abans de llançar
Show Pre-launch Tips: ON ||| Mostrar consells abans de jugar: SÍ
Show Pre-launch Tips: OFF ||| Mostrar consells abans de jugar: no
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Mostra els consells abans que comenci el joc. Desactiva'l per a saltar aquest diàleg; pots tornar a activar-lo aquí quan vulguis.
Don't show this again ||| No tornar a mostrar
Before the game starts: ||| Abans d'iniciar el joc:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'opció Pipeline ja no existeix. El joc recopila el seu memòria cau mentre jugues. Per a la segona o tercera vegada que juguis, els pipelines ja estaran construïts.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'opció Xbox Series S / X no funciona amb alguns runners. Si veus una pantalla negra o es tanca el joc, prova l'altra versió de Xbox Sèries.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • S'aconsella usar els ajustos recomanats de cada runner. Pots veure quins són i què fan en Ajustos.
What limits FPS (F2) ||| Què limita els FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una línia en la part superior indica què frena la taxa de fotogrames (la targeta, la CPU, shaders encara en creació) i què pot ajudar. F2 l'activa o desactiva mentre jugues.
Controls ||| Controls
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Acte: indicacions de comandament i, amb ratolí i teclat activats, les del teclat. Gamepad, DualSense: només comandaments. Keyboard: el joc sempre veu el teclat i el ratolí.
Vehicle auto-center ||| Centratge automàtic en vehicles
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sí: el joc retorna la cambra darrere del vehicle que condueixes. No: la cambra es queda on la vas girar.
English keyboard ||| Teclat en anglès
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sí: en la finestra del joc s'usa la distribució de teclat en anglès, perquè l'entrada d'un altre idioma no capturi les tecles.
GPU (part of its name) ||| GPU (part del seu nom)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Quina targeta gràfica executa el joc en un pc amb més d'una. Acte deixa que triïn Windows i el joc.
Frame gen paused in movies ||| Generació de fotogrames en pausa en vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sí: la generació de fotogrames es pausa mentre el joc reprodueix un vídeo. En el món, el joc treballa amb un vídeo gairebé en cada fotograma, així que «sí que» pot deixar la generació de fotogrames apagada tot el temps.
Force 3x on RTX 40 (mod) ||| Forçar 3x en RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generació de fotogrames DLSS 3x mitjançant MFG Unlocker (un mod). Les RTX 40 no tenen flip metering: el ritme és menys uniforme que amb 2x. Si la targeta dona menys, es queda en 2x. S'aplica en el pròxim inici.
Light estimate ||| Estimació de llum
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Llum per als llocs que el joc il·lumina amb el seu traçat de raigs, creada sense ell. Més alt és més brillant en l'ombra. Off: cap, així que les habitacions i les ombres són més fosques.
Gray shadow lift ||| Elevació d'ombres grisos
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Aclareix els píxels foscos de l'escena abans de la interfície. 0% és desactivat i 100% és l'elevació màxima de grises. S'aplica a l'instant i es guarda sense reiniciar.
Neutral probe light ||| Llum neutra de sondes
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sí: llum grisa simple on l'estimació de llum no té cap, en lloc d'un tint de color. No té efecte amb el traçat de raigs activat o l'estimació de llum desactivada.
Reflection estimate ||| Estimació de reflexos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sí: els reflexos reben un substitut del que mostrarien, en lloc del cel. Pot prendre colors estranys: desactiva'l si els reflexos es veuen malament.
Fog cap ||| Límit de llum de la boira
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La màxima llum que poden tenir la boira i la boira. Més baix evita que la boira brilli massa. None: tal com la fa el joc.
Ray tracing ||| Traçat de raigs
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| El traçat de raigs del joc: llum, ombres, reflexos. Es veu millor, però és més lent i necessita més memòria de la targeta. Off: ho substitueix l'estimació de llum.
Water light ||| Llum de l'aigua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sí: l'aigua rep la llum de la seva pròpia profunditat. No: l'aigua és més fosca i blavosa, i una mica més ràpida.
Face relocation and heat haze ||| Reubicació de cares i calitja
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: s'ometen dos passos del joc, la reubicació de cares i la calitja. Més ràpid; en algunes targetes espatllaven la imatge. Run: el joc fa tots dos.
Repainted textures ||| Textures repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Les textures que el joc repinta sense avisar es revisen amb aquesta freqüència. Més sovint mostra els canvis abans, però costa temps. Off: les comprovacions habituals.
Early depth test ||| Prova de profunditat primerenca
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sí: els píxels ocults després d'uns altres es descarten abans d'acolorir-se, com en la consola. Més ràpid. No és per a proves.
Skip big copy-backs ||| Ometre còpies de tornada grans
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sí: el que els shaders escriuen en memòries intermèdies grans es queda en la targeta i no es copia de tornada al pc en cada fotograma. Més ràpid. Desactiva-ho només per a provar si no existeix una part de la imatge.
Soft views (no cut freezes) ||| Vistes suaus (sense congelacions en corts)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sí: la memòria que el joc assigna dues vegades es guarda com a còpies i no com a vistes de finestra, que congelaven el joc en els talls.
Texture no wait ||| Textures sense espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sí: una textura que encara es carrega es mostra amb el que hi ha, sense esperar. Menys aturades, però una textura borrosa per un moment.
Relay (speed, triangles) ||| Relé (velocitat, triangles)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envia el dibuixat del joc a la targeta des d'un fil nostre. Els nivells més alts són més ràpids i poden mostrar triangles trencats en alguns pc: baixa-ho si ocorre.
Card steps ||| Passos en la targeta
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Els passos que esperaven a la targeta en la CPU es fan en la targeta, en ordre. Els nivells més alts són més ràpids: baixa-ho si la imatge es trenca.
Constants after placed copies ||| Constants després de còpies col·locades
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sí: un farciment que llegeix el que acaba d'escriure una còpia el pren de la targeta, sense esperar. Més ràpid en alguns pc.
Narrow GPU barriers ||| Barreres de GPU estretes
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sí: les esperes entre treballs de la GPU cobreixen només el que s'usa, no tot. Pot ser més ràpid. És una prova: desactiva-ho si la imatge es trenca.
Indirect batch ||| Lot indirecte
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Els dibuixats que el joc encarrega calcular a la targeta s'envien per lots. Els nivells més alts agrupen més: més ràpid. Baixa-ho si desapareixen parts de la imatge.
Card compares from (KB) ||| Comparació en la targeta des de (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| El memòria intermèdia de joc més petit els canvis del qual es comproven en la targeta en lloc de la CPU. Amb 64 es comproven més: menys temps de CPU, més memòria de la targeta.
Constants heap in place ||| Montón de constants en el seu lloc
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sí: el petit munt gràfic del joc viu en la memòria de la targeta, en el seu lloc, i no com a còpies. És una prova: desactiva-ho si la imatge es trenca.
Thin lists ||| Llistes fines
Video memory limit ||| Límit de memòria de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memòria de vídeo que usa el joc, deixant espai a altres programes. Un número en MB, mínim 2048. Buit: el pressupost de Windows.
Clear shader cache ||| Esborrar memòria cau de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sí: esborra els shaders traduïts en iniciar, perquè es tornin a construir. Usa-ho si una actualització trenca la imatge.
Preload shaders ||| Precarregar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sí: construeix tots els shaders abans que comenci el joc. Menys estirades després, però una espera inicial llarga.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sí: les crides de dibuixat del joc es graven en els nostres fils. Sol ser més ràpid. La generació de fotogrames ho necessita, o l'enviament asíncron.
Join parts ||| Unir parts
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Quantes parts del treball del joc s'envien a la targeta com una. Amb 8 s'envien menys porcions, però més grans: menys temps de CPU.
Async submit (frame gen without thin) ||| Enviament asíncron (generació de fotogrames sense llistes fines)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sí: el treball per a la targeta s'envia des d'un fil nostre, en ordre. Permet que la generació de fotogrames funcioni amb les llistes fines desactivades.
Controls and display ||| Controls i pantalla
Performance (advanced) ||| Rendiment (avançat)
Picture ||| Imatge
Hardware ray tracing ||| Traçat de raigs per maquinari
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Els raigs del joc en els nuclis de traçat de raigs de la targeta. És un assaig: en lloc del traçat de raigs de dalt, no juntament amb ell. Els shaders de traçat de raigs es tradueixen de nou.
More options ||| Més opcions
Delete darner.exe in folder ||| Eliminar darner.exe de la carpeta
Deletes the darner.exe in the folder you chose. ||| Elimina el darner.exe de la carpeta que vas triar.
Stop the game before deleting darner.exe. ||| Detingues el joc abans d'eliminar darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Encara no hi ha cap darner.exe que eliminar. Primer instal·la el runner.
Could not delete darner.exe: {0} ||| No es va poder eliminar darner.exe: {0}
1. Custom Runner 1 ||| 1. Executor personalitzat 1
2. Custom Runner 2 ||| 2. Executor personalitzat 2
3. Custom Runner 3 ||| 3. Executor personalitzat 3
1. Get FoxHound ||| 1. Obtenir FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrat)
1280x720 (Quality) ||| 1280x720 (Qualitat)
2. Game Settings ||| 2. Ajustos del joc
3. Settings ||| 3. Ajustos
30 (the game) ||| 30 (el joc)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra rendiment, el més ràpid)
6x (most) ||| 6x (màxim)
960x540 (Performance) ||| 960x540 (Rendiment)
Auto ||| Automàtic
Auto (by mode) ||| Automàtic (segons la manera)
Balanced ||| Equilibrat
DARK AREAS (number, e.g. 0.8) ||| zones fosques (número, p. ex. 0.8)
DISPLAY ||| pantalla
DLAA (native) ||| DLAA (nadiu)
Default ||| Predeterminat
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descàrrega foxhound-windows-x64.zip de l'última versió i ho descomprimeix.
Frame rate ||| Fotogrames per segon
FSR 3 (older cards) ||| FSR 3 (targetes antigues)
Full (default) ||| Completa (predeterminada)
Game exe (game_scarlett_master.exe) ||| Executable del joc (game_scarlett_master.exe)
Half ||| Meitat
High ||| Alta
Install ||| Instal·lar
LOG (e.g. warn) ||| registre (p. ex. warn)
Launch Game ||| Iniciar joc
Low ||| Baixa
Medium ||| Mitjana
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requereix reiniciar. Les pantalles de càrrega i l'art dels menús segueixen a resolució completa amb qualsevol ajust.
None ||| Cap
Off ||| Desactivat
Open FoxHound ||| Obrir FoxHound
PROCESS PRIORITY ||| prioritat del procés
PROFILE ||| perfil
Quality ||| Qualitat
RESOLUTION ||| RESOLUCIÓ
Releases page ||| Pàgina de versions
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona per si sol. Instal·lar descàrrega el zip de FoxHound i ho descomprimeix; Iniciar joc inicia Foxhound.exe, que té la seva pròpia finestra d'ajustos (prem F1 en el joc per als seus ajustos).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| carpeta DE STREAMLINE (per a DLSS; bin\x64 del SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (més ràpid)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia Foxhound.exe. Els seus ajustos (resolució, DLSS, carpetes...) estan en la seva pròpia finestra.
TEXTURE LOADING ||| càrrega de textures
TEXTURE QUALITY (lower uses less video memory) ||| qualitat de textures (les més baixes usen menys memòria de vídeo)
Ultra Performance ||| Ultra rendiment
VRAM LIMIT (GB, or auto) ||| LÍMIT de VRAM (GB, o automàtic)
WATER (value from launcher.ini) ||| aigua (valor de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| S'escriu tal qual. Usa el valor que ja té el teu launcher.ini.
Americas Launcher crashed ||| Americas Launcher s'ha tancat inesperadament
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activa "Ratolí i teclat" i guarda. En el joc, prem F1 > Controls (ratolí i teclat) per a canviar les tecles.
Could not save: ||| No es va poder guardar:
Downloading FoxHound... ||| Descarregant FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| Executa Foxhound.exe una vegada primer: llavors es crea l'arxiu d'ajustos.
Saved. FoxHound uses them the next time it starts. ||| Guardat. FoxHound els usarà la pròxima vegada que s'iniciï.
Streamline folder (bin\x64) ||| Carpeta de Streamline (bin\x64)
Unpacking... ||| Descomprimint...
The mods folder could not be created: ||| No es va poder crear la carpeta de mods:
Could not check: ||| No es va poder comprovar:
Custom Runner ||| Executor personalitzat
Auto Update failed: ||| L'actualització automàtica va fallar:
Could not check for updates: ||| No es va poder buscar actualitzacions:
Failed to load: ||| No es va poder carregar:
Install failed:  ||| La instal·lació va fallar: 
Loaded from ||| Carregat des de
Update failed: ||| L'actualització va fallar:
Custom Runner 1 ||| Executor personalitzat 1
Custom Runner 2 ||| Executor personalitzat 2
Custom Runner 3 ||| Executor personalitzat 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Arxiu ja compilat: «Instal·lar l'última» o «Instal·lar una antiga» descàrrega leila.exe. No es compila res.
Could not load the FoxHound releases: {0} ||| No es van poder carregar les versions de FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instal·lada)
No releases with a foxhound zip were found. ||| No es va trobar cap versió amb el zip de foxhound.
Choose a FoxHound release to download: ||| Tria una versió de FoxHound per a descarregar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instal·lar l'última» descàrrega la FoxHound estable més recent. «Instal·lar una antiga» et deixa triar qualsevol versió, incloses les experimentals.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descàrrega el foxhound-windows-x64.zip estable més recent. No s'usen les versions experimentals.
Pick any FoxHound release, including experimental ones. ||| Tria qualsevol versió de FoxHound, incloses les experimentals.
Darner Save ||| Partides de Darner
VIctory Based Runners Save ||| Partides de executors basats en VIctory
Darner Mods ||| Mods de Darner
VIctory Based Runners Mods ||| Mods de executors basats en VIctory
Works with the Victory based runners. ||| Funciona amb els executors basats en Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Encara no hi ha carpeta de partides. Executa un executor basat en Victory una vegada; la carpeta es crea automàticament.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Es troba automàticament: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. El identificador del joc és diferent en cada ordinador, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. El llançador la crea si mancada. La carpeta no es pot canviar aquí.
Recommended Runners for now ||| Executors recomanats ara com ara
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Instal·lador de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| Esborrar tots els mods
Darner Mods Folder ||| Carpeta de mods de Darner
VIctory Based Runners Mods Folder ||| Carpeta de mods dels executors basats en VIctory
Not installed for any runner. ||| No està instal·lat per a cap runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Advertiment: els mods d'aquesta llista són responsabilitat dels seus autors. Revisa tu mateix la pàgina de GitHub i assegura't de confiar en un mod abans d'instal·lar-ho o actualitzar-ho. Aquest llançador no comprova la seva seguretat.
Working... ||| Treballant...
Check manually added exe ||| Comprovar l’executable afegit manualment
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Tria un darner.exe que hagis col·locat tu mateix. Es considera descarregat; la seva versió es mostra com desconeguda.
Delete everything about darner ||| Esborrar tot el relacionat amb Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Elimina darner.exe i la carpeta darner en %LOCALAPPDATA% (ajustos, memòria cau, arxius de NVIDIA, partides desades).
Stop the game before deleting darner. ||| Tanca el joc abans d'esborrar darner.
There is nothing to delete yet. Install the runner first. ||| Encara no hi ha res a esborrar. Instal·la primer el runner.
Wait until darner has finished. ||| Espera al fet que darner acabi.
Choose the darner.exe you added yourself ||| Tria el darner.exe que vas afegir tu
The file must be darner.exe. ||| L'arxiu ha de ser darner.exe.
Checking darner.exe against all releases... ||| Comprovant darner.exe amb totes les versions...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe està configurat. Nota: no es va trobar game_scarlett_master.exe en aquesta carpeta; darner ha d'estar en la carpeta del joc.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activat
On + Boost ||| Activat + Boost
UPSCALE ||| escalat
SERIES X INPUT (sets the DLSS mode) ||| entrada SERIES X (defineix la manera DLSS)
SERIES S INPUT (sets the DLSS mode) ||| entrada SERIES S (defineix la manera DLSS)
SERIES X OUTPUT ||| sortida SERIES X
SERIES S OUTPUT ||| sortida SERIES S
Off (no DLSS) ||| Desactivat (sense DLSS)
Off (no DLSS): 1280x720 ||| Desactivat (sense DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (no compatible amb Series S)
Quality: 1280x720 ||| Qualitat: 1280x720
Balanced: 1113x626 ||| Equilibrat: 1113x626
Performance: 960x540 ||| Rendiment: 960x540
Ultra Performance: 640x360 ||| Rendiment ultra: 640x360
1920x1080 (the game's) ||| 1920x1080 (la del joc)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, les targetes de 8 GB poden quedar-se sense memòria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Requereix DLSS activat o FSR 4 com a tipus de generació de fotogrames.
Get NVIDIA DLSS files ||| Obtenir arxius NVIDIA DLSS
Get AMD FSR files ||| Obtenir arxius AMD FSR
Open darner-settings.txt ||| Obrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Precàrrega els shaders una vegada, només per a aquest inici, i després obre el joc.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Descàrregues: cada botó obre una finestra que executa el comando de Darner (darner get-dlss o darner get-fsr) i roman oberta fins que la tanquis.
Pipeline / shared cache for Darner ||| Memòria cau de pipeline / compartida per a Darner
Auto Save ||| Guardat automàtic
Re-Save ||| Tornar a guardar
Darner Save folder ||| Carpeta de guardat de Darner
VIctory Based Runners Save folder ||| Carpeta de guardat dels executors basats en VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Partides desades de la carpeta saves del repositori de GitHub. Instal·lar col·loca la partida triada en Darner, en els executors basats en VIctory o en tots dos.
FPS and stats position ||| Posició de FPS i estadístiques
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| En quina cantonada es mostren la línia de fps i el panell d'estadístiques. Tria una que no tapi els indicadors del joc, com la salut (a dalt a l'esquerra) o els diners i la munició (a dalt a la dreta).
Top left ||| A dalt a l'esquerra
Top right ||| A dalt a la dreta
Bottom left ||| A baix a l'esquerra
Bottom right ||| A baix a la dreta
Stats panel transparency ||| Transparència del panell d'estadístiques
How see-through the stats panel is. ||| Que transparent és el panell d'estadístiques.
HDR (turn on Windows HDR first) ||| HDR (activa primer el HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activat: el joc renderitza HDR segons la lluentor de la teva pantalla. Desactivat: SDR, com abans.
Map key speed ||| Velocitat de tecles en el mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quant empenyen les tecles l'estic en el mapa i els menús, així WASD mou la selecció més a poc a poc. 1 és la velocitat completa del joc. Les tecles en caminar no canvien.
0.5 (default) ||| 0.5 (predeterminat)
1 (full) ||| 1 (completa)
Skip intro videos ||| Ometre vídeos d'introducció
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activat: omet els logotips i vídeos d'introducció a l'inici. Els vídeos durant la partida continuen reproduint-se.
Sharpen amount ||| Quantitat de nitidesa
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Afila la imatge que genera DLSS abans de dibuixar la interfície. Més alt és més nítid. Només amb DLSS activat.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segueix les vores. CAS també afila les textures fines. CAS només funciona amb imatge de color de 8 bits; si no, NIS.
Texture LOD bias ||| Biaix de LOD de textures
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un biaix de nivell de detall de textura que se suma als mostrejadors del joc. OFF és el valor original del joc.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO suau
Card reads game memory ||| La targeta llegeix la memòria del joc
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activat: la targeta llegeix parts de la memòria del joc on estan, sense copiar-les. Usa menys memòria del PC. Pot ser més lent o no funcionar amb totes les targetes. Desactivat: còpies, com abans.
Off (copies) ||| Desactivat (còpies)
Part ||| Parcial
Part and buffers ||| Parcial i memòries intermèdies
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instal·lar worldsmith.dll en:
Choose at least one runner. ||| Tria almenys un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| advertiment: Aquest advertiment s'aplica a tots els mods d'aquesta llista. Els mods són responsabilitat dels seus autors. Revisa tu mateix la pàgina de GitHub de cada mod i assegura't de confiar en ell abans d'instal·lar-ho.
1. Get ReVIctory ||| 1. Obtenir ReVIctory
Launch ReVIctory ||| Iniciar ReVIctory
Running... ||| Executant-se...
Choose a ReVIctory release to download: ||| Tria una versió de ReVIctory per a descarregar:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install descàrrega victory.exe en la teva Carpeta del joc (en Ajustos). Iniciar joc ho inicia; Detenir joc ho deté.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Primer configura la Carpeta del joc en Ajustos. victory.exe es descarrega aquí.
Delete victory.exe in folder ||| Esborrar victory.exe de la carpeta
Delete everything about ReVIctory ||| Esborrar tot sobre ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| RELACIÓ d'aspecte (imatge 1440p de Series X)
1.5. Get Community Fix ||| 1.5. Obtenir el Community Fix
3. Game settings ||| 3. Ajustos del joc
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un parche/fix de la comunitat per a larp.exe, però no és obligatori. En actualitzar l’executor normalment, has de tornar a aplicar aquest pegat.
(Patch applied) ||| (Pegat aplicat)
(Not applied, but not required) ||| (No aplicat, però no és necessari)
Install V ||| Instal·lar V
Delete Community fix ||| Eliminar Community Fix
Change game folder ||| Canviar carpeta del joc
Change folder ||| Canviar carpeta
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Tria la carpeta del joc. També és la Game Folder d'Ajustos, i game-dir.txt es reescriu amb ella.
Choose the game folder ||| Tria la carpeta del joc
Choose a fix release (newest first): ||| Tria una versió del fix (primer les més noves):
Choose a CNF release to download: ||| Tria una versió de CNF per a descarregar:
Download the normal runner first: 1. Get the runner. ||| Descàrrega primer l’executor normal: 1. Obtenir el runner.
Not applied yet. Click Install V. ||| Encara no aplicat. Fes clic a Instal·lar V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restaura el larp.exe normal (larp-original.exe). Només funciona mentre el fix estigui aplicat.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| No es van poder obrir les opcions d'inici ({0}). Els canvis no es guardaran fins a reiniciar el launcher.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| No es van poder llegir les opcions d'inici ({0}). Els canvis no es guardaran fins a reiniciar el launcher.
Launch options could not be read ({0}). The file was kept as {1}. ||| No es van poder llegir les opcions d'inici ({0}). L'arxiu es va conservar com {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| L'arxiu d'opcions d'inici estava danyat; es va conservar com {0} i es va tornar a escriure.
Unknown error ||| Error desconegut
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Memòria
Tools ||| Eines
Keyboard ||| Teclat
Gamepad ||| Comandament
DualSense (native) ||| DualSense (nadiu)
Left out ||| Omès
Run (slower, smears) ||| Executar (més lent, amb deixant)
Every frame ||| Cada fotograma
Every 4 frames ||| Cada 4 fotogrames
0% (off) ||| 0% (apagat)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (màx.)
1 (off) ||| 1 (apagat)
0 (off) ||| 0 (apagat)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Guardat en {0}. FoxHound els llegeix en iniciar-se. Les claus que aquesta pàgina no mostra es mantenen tal qual.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Encara no hi ha ajustos de FoxHound. Executa Foxhound.exe una vegada i tria la seva carpeta del joc; després apareixeran aquests ajustos aquí.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| El teu guardat actual es va conservar en una carpeta de suport anomenada saves.old, al costat de la carpeta de guardats, per a: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Aquesta còpia de seguretat es manté igual a partir d'ara, sense importar quantes vegades instal·lis. Per a recuperar el teu guardat actual, prem Re-Save.
VIctory Based Runners ||| Executors basats en VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Encara no hi ha victory.exe que eliminar. Instal·la primer el runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} no està en la carpeta de CNF. Torna a instal·lar CNF.
Delete everything in the mods folder of {0}? ||| Eliminar tot en la carpeta de mods de {0}?
Some files could not be deleted: ||| Alguns arxius no es van poder eliminar:
Frame-rate cap ||| Límit de fotogrames per segon
Upscaler ||| Escalador
Upscaler mode ||| Manera de l'escalador
Upscaler sharpening ||| Nitidesa de l'escalador
Frame generator ||| Generador de fotogrames
Texture detail ||| Detall de textures
Render scale (title's) ||| Escala de renderitzat (del joc)
Temporal anti-aliasing ||| Antialiasing temporal
Motion blur ||| Desenfoqui de moviment
Motion blur limit ||| Límit del desenfoqui de moviment
Motion blur scale ||| Escala del desenfoqui de moviment
Gamma ||| Gamma
Sync interval ||| Interval de sincronització
Desired frame rate ||| Taxa de fotogrames desitjada
Sun shadow quality ||| Qualitat d'ombres del sol
Global illumination quality ||| Qualitat de la il·luminació global
Graphics quality preset ||| Predefinició de qualitat gràfica
Lighting quality ||| Qualitat d'il·luminació
Local shadow quality ||| Qualitat d'ombres locals
Mirror quality ||| Qualitat de miralls
Particle quality ||| Qualitat de partícules
Reflection quality ||| Qualitat de reflexos
Subsurface scattering ||| Dispersió subsuperficial
Tessellation ||| Tessel·lació
Texture quality ||| Qualitat de textures
Volumetrics quality ||| Qualitat de volumètrics
Water quality ||| Qualitat de l'aigua
Asynchronous compute ||| Còmput asíncron
Light through thin surfaces ||| Llum a través de superfícies fines
Ray-tracing structure quality ||| Qualitat d'estructures de traçat de raigs
Damage models ||| Models de mal
Decal quality ||| Qualitat de calcomanies
Decoration texture shift ||| Desplaçament de textures decoratives
Deep surface quality ||| Qualitat de superfícies profundes
Sun screen-space shadows ||| Ombres del sol en espai de pantalla
Fur display quality ||| Qualitat de visualització del pelatge
Grass detail distance ||| Distància de detall de l'herba
Hair memory budget ||| Pressupost de memòria del pèl
Hair simulation quality ||| Qualitat de simulació del pèl
Object detail distance ||| Distància de detall d'objectes
Texture distance, all ||| Distància de textures, totes
Texture distance, high mat ||| Distància de textures, material alt
Texture distance, medium mat ||| Distància de textures, material mitjà
Texture distance, low mat ||| Distància de textures, material baix
Texture distance, buildings ||| Distància de textures, edificis
Texture distance, objects ||| Distància de textures, objectes
Texture distance, HD models ||| Distància de textures, models HD
Texture distance, lone HD ||| Distància de textures, HD aïllat
Texture distance, distant ||| Distància de textures, llunyà
Texture distance, far 1 ||| Distància de textures, llunyà 1
Texture distance, far 2 ||| Distància de textures, llunyà 2
Texture distance, far 3 ||| Distància de textures, llunyà 3
Texture distance, far 4 ||| Distància de textures, llunyà 4
Small object cull size ||| Grandària de descarti d'objectes petits
Texture upgrades a frame ||| Millores de textura per fotograma
Texture streaming quality ||| Qualitat de streaming de textures
Lens flare resolution shift ||| Desplaçament de resolució del centelleig de lent
People texture limit ||| Límit de textures de persones
People props texture limit ||| Límit de textures d'objectes de persones
Parallax occlusion quality ||| Qualitat d'oclusió per paral·laxi
Ray-traced sun shadows ||| Ombres del sol amb traçat de raigs
Ray-traced local shadows ||| Ombres locals amb traçat de raigs
Ray-traced distant lights ||| Llums llunyanes amb traçat de raigs
Ray-traced moving shadows ||| Ombres en moviment amb traçat de raigs
See-through shadow quality ||| Qualitat d'ombres de superfícies translúcides
Tinted see-through shadows ||| Ombres tintades de superfícies translúcides
Grass shadows ||| Ombres d'herba
Long shadows ||| Ombres llargues
Particle shadows ||| Ombres de partícules
Soft shadows ||| Ombres suaus
Sharpening strength (adv.) ||| Intensitat de nitidesa (avançat)
Screen-space samples ||| Mostres en espai de pantalla
Transfer queues ||| Cues de transferència
Tree quality ||| Qualitat d'arbres
Tree tessellation ||| Tessel·lació d'arbres
Imposter quality ||| Qualitat d'impostors
Vehicle detail bias ||| Biaix de detall de vehicles
Vehicle texture limit ||| Límit de textures de vehicles
High-detail vehicles ||| Vehicles d'alt detall
Volumetric lighting quality ||| Qualitat d'il·luminació volumètrica
Volumetric full resolution ||| Volumètrics a resolució completa
Water lighting quality ||| Qualitat d'il·luminació de l'aigua
Water reflection width ||| Ample del reflex de l'aigua
Water reflection height ||| Alt del reflex de l'aigua
Water screen-space reflection ||| Reflex de l'aigua en espai de pantalla
Water simulation quality ||| Qualitat de simulació de l'aigua
Water wave simulation ||| Simulació d'ones de l'aigua
Water tessellation ||| Tessel·lació de l'aigua
Weapon texture limit ||| Límit de textures d'armes
Height-map shadow quality ||| Qualitat d'ombres de mapa d'altura
Map multisampling ||| Multimostreig del mapa
Variable-rate shading ||| Ombreig de taxa variable
Time-of-day quality ||| Qualitat de l'hora del dia
Texture level bias ||| Biaix de nivell de textura
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Grandària de sortida amb el qual renderitza el joc: la seva finestra, les seves memòries intermèdies posteriors i els objectius dimensionats segons la sortida (la grandària de renderitzat és part d'ell). S'aplica en el pròxim inici (el joc crea la seva finestra i les seves memòries intermèdies darreres amb aquesta grandària una vegada, en iniciar).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Fotogrames per segon que apunta el joc: l'interval de fotogrames que demana i el pas mínim del seu rellotge de joc. S'aplica immediatament.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| El que escala la imatge: NVIDIA DLSS o AMD FSR (FSR 4 en les targetes AMD que ho tenen, si no FSR 3.1), en lloc de l'escalador propi del joc, que renderitza a dos terços de la grandària de sortida (apagat). S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Grandària de renderitzat mentre DLSS o FSR escalen, cada costat com a part del de sortida: qualitat 0.667, equilibrat 0.58, rendiment 0.5, màxim rendiment 0.333, arrodonit al múltiple de 16 píxels més pròxim. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Nitidesa de la imatge escalada: la de FSR amb FSR, la de NVIDIA Image Scaling amb DLSS, cap amb l'escalador propi del joc. La nitidesa pròpia del joc mai s'aplica amb un escalador. S'aplica immediatament.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Imatges generades entre els fotogrames del joc: una, dos o tres per cadascun (2x a 4x; FSR genera una). Necessita escalat DLSS o FSR. S'aplica immediatament.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| El que genera les imatges entre els fotogrames del joc: la generació de fotogrames de NVIDIA DLSS o la de AMD FSR. Qualsevol funciona amb qualsevol escalador. S'aplica immediatament.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| El controlador inicia el tick de joc de cada fotograma a més tardar possible segons el que la targeta pugui manejar, així el que fa el comandament es veu abans. Boost també manté la targeta al seu rellotge més alt. Targetes NVIDIA. S'aplica immediatament.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Textures en streaming una o dues resolucions més baixes del que demana el joc, a qualsevol distància: cada nivell més baix quitació gairebé tres quarts de la memòria de les textures més pròximes en la targeta. Per a targetes la memòria de les quals s'omple (la fila VRAM del panell, F9). S'aplica immediatament.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| El antialiasing temporal del joc: 0 l'apaga, per sobre de 0 l'encén (1 és el valor per defecte del joc). S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Desenfoqui més llarg, el límit de la longitud del desenfoqui de moviment (el valor per defecte del joc és 16). S'aplica immediatament.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Intensitat del desenfoqui de moviment, un factor sobre la seva longitud (el valor per defecte del joc és 1). S'aplica immediatament.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| La freqüència d'actualització de la pantalla defineix un fotograma; només fixa la taxa de fotogrames mentre el límit de fotogrames sigui 0. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de les ombres del sol. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de la il·luminació global. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Número de predefinició gràfic del joc; no es va trobar cap lector d'ell. S'aplica immediatament.
Quality of the lighting. Takes effect at once. ||| Qualitat de la il·luminació. S'aplica immediatament.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat dels reflexos de mirall. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of particles. Takes effect at once. ||| Qualitat de les partícules. S'aplica immediatament.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat dels reflexos. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de la dispersió subsuperficial (pell i similars). S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Tessellation level. Takes effect at once. ||| Nivell de teselado. S'aplica immediatament.
Texture quality; no reader of it was found. Takes effect at once. ||| Qualitat de textures; no es va trobar cap lector d'ella. S'aplica immediatament.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Qualitat dels efectes volumètrics (boira, raigs de llum). S'aplica immediatament.
Quality of water. Takes effect at once. ||| Qualitat de l'aigua. S'aplica immediatament.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Qualitat de la llum a través de superfícies fines (fulles, teles). S'aplica immediatament.
Quality of the ray-tracing structures. Takes effect at once. ||| Qualitat de les estructures de traçat de raigs. S'aplica immediatament.
Damage models of vehicles and objects. Takes effect at once. ||| Models de mal de vehicles i objectes. S'aplica immediatament.
Quality of decals. Takes effect at once. ||| Qualitat de les calcomanies. S'aplica immediatament.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de les superfícies profundes (neu, fang, sorra que es deforma). S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Qualitat de les ombres del sol en espai de pantalla. S'aplica immediatament.
Quality of fur. Takes effect at once. ||| Qualitat del pelatge. S'aplica immediatament.
Distance scale of grass detail. Takes effect at once. ||| Escala de distància del detall de l'herba. S'aplica immediatament.
Memory budget of hair on the card. Takes effect at once. ||| Pressupost de memòria del pèl en la targeta. S'aplica immediatament.
Quality of the hair simulation. Takes effect at once. ||| Qualitat de la simulació del pèl. S'aplica immediatament.
Distance scale of object detail. Takes effect at once. ||| Escala de distància del detall d'objectes. S'aplica immediatament.
Size under which small objects are not drawn. Takes effect at once. ||| Grandària per sota del qual no es dibuixen els objectes petits. S'aplica immediatament.
Quality of texture streaming. Takes effect at once. ||| Qualitat del streaming de textures. S'aplica immediatament.
Quality of parallax occlusion mapping. Takes effect at once. ||| Qualitat del mapatge d'oclusió per paralaje. S'aplica immediatament.
Ray-traced shadows of the sun. Takes effect at once. ||| Ombres del sol amb traçat de raigs. S'aplica immediatament.
Ray-traced shadows of local lights. Takes effect at once. ||| Ombres de llums locals amb traçat de raigs. S'aplica immediatament.
Ray-traced shadows of distant lights. Takes effect at once. ||| Ombres de llums llunyanes amb traçat de raigs. S'aplica immediatament.
Ray-traced shadows of moving objects. Takes effect at once. ||| Ombres d'objectes en moviment amb traçat de raigs. S'aplica immediatament.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Qualitat de les ombres de superfícies translúcides. S'aplica immediatament.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Ombres tintades de superfícies translúcides. S'aplica immediatament.
Quality of grass shadows. Takes effect at once. ||| Qualitat de les ombres d'herba. S'aplica immediatament.
Long shadows. Takes effect at once. ||| Ombres llargues. S'aplica immediatament.
Shadows of particles. Takes effect at once. ||| Ombres de partícules. S'aplica immediatament.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Ombres suaus. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Mostres de la reflexió i oclusió en espai de pantalla. S'aplica immediatament.
Quality of trees. Takes effect at once. ||| Qualitat dels arbres. S'aplica immediatament.
Tessellation of trees. Takes effect at once. ||| Tessel·lació dels arbres. S'aplica immediatament.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Qualitat dels impostors (substituts plans d'objectes llunyans). S'aplica immediatament.
Detail bias of vehicles. Takes effect at once. ||| Biaix de detall dels vehicles. S'aplica immediatament.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de la il·luminació dels efectes volumètrics. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de la il·luminació de l'aigua. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Width of the water reflection. Takes effect at once. ||| Ample del reflex de l'aigua. S'aplica immediatament.
Height of the water reflection. Takes effect at once. ||| Alt del reflex de l'aigua. S'aplica immediatament.
Screen-space reflections on water. Takes effect at once. ||| Reflexos en espai de pantalla sobre l'aigua. S'aplica immediatament.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de la simulació de l'aigua. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of the water surface wave simulation. Takes effect at once. ||| Qualitat de la simulació d'ones en la superfície de l'aigua. S'aplica immediatament.
Tessellation of water. Takes effect at once. ||| Tessel·lació de l'aigua. S'aplica immediatament.
Quality of the world height-map shadows. Takes effect at once. ||| Qualitat de les ombres del mapa d'altura del món. S'aplica immediatament.
Multisampling of the map. Takes effect at once. ||| Multimostreig del mapa. S'aplica immediatament.
Variable-rate shading. Takes effect at once. ||| Ombreig de taxa variable. S'aplica immediatament.
Quality of the time-of-day effects. Takes effect at once. ||| Qualitat dels efectes de l'hora del dia. S'aplica immediatament.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Biaix de nivell de textura afegit a mà (per sota de 0 més nítid, per sobre de 0 més borrós). S'aplica immediatament.
Screen effects ||| Efectes de pantalla
Vignette ||| Vinyetatge
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| El vinyetatge propi de la imatge. Apagat ho lleva. Encès és el del joc. Necessita reiniciar.
Aim and speed vignette ||| Vinyetatge en apuntar i a alta velocitat
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| El vinyetatge més fosc en apuntar o moure's ràpid. Apagat ho lleva; el mesurament d'exposició es manté com està en aquests moments. Encès és el del joc. Necessita reiniciar.
Dark screen edges ||| Vores fosques de pantalla
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| L'enfosquiment a dalt, a baix i als costats. Apagat el lleva. Encès és el del joc. Necessita reiniciar.
Screen overlay ||| Superposició de pantalla
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La textura de pantalla completa sobre la imatge. Apagat la quitació. Encès és la del joc. Necessita reiniciar.
Lens flare ||| Centelleig de lent
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Centelleig de lent. Apagat ho lleva. Modifica l'executable 1.0.2.1; una altra versió no es toca. Encès és el del joc. Necessita reiniciar.
Depth of field ||| Profunditat de camp
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| El desenfoqui del que està més a prop o més lluny de l'enfocament. Apagat el lleva. Encès és el del joc. Necessita reiniciar.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing del joc: llum, ombres, reflexos. Apagat: l'estimació de llum fa el seu paper. Programari: el ray tracing propi del joc, més lent i necessita més memòria de la targeta. Maquinari: els seus raigs s'executen en els nuclis de ray tracing de la targeta. Una prova.
Hardware ||| Maquinari
Software ||| Programari
Installing {0}... ||| Instal·lant {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} escrit en settings.ini.
Installed for: {0} ||| Instal·lat per a: {0}
Update available: {0} ||| Actualització disponible: {0}
Latest version: {0} ||| Última versió: {0}
Up to date ({0}). ||| Actualitzat ({0}).
Installed: {0}. Update available: {1}. ||| Instal·lat: {0}. Actualització disponible: {1}.
Installed: {0} (up to date). ||| Instal·lat: {0} (actualitzat).
Latest release: {0}. Click Install to download it. ||| Última versió: {0}. Prem Instal·lar per a descarregar-la.
Input: {0} ||| Entrada: {0}
Output: {0} ||| Sortida: {0}
■  Stop Game ||| ■  Detenir joc
Updated ||| Actualitzat
Updated: {0} ||| Actualitzat: {0}
1 level down ||| 1 nivell menys
2 levels down ||| 2 nivells menys
boost ||| impuls
full ||| complet
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimental)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Esborrat. Els botons d'aquest executor personalitzat estan desactivats fins que es configuri una URL de GitHub.
Saved: {0} ||| Guardat: {0}
This runner has no console selection. ||| Aquest executor no té selecció de consola.
the latest release has no darner.exe. ||| l'última versió no té darner.exe.
the latest release has no {0}. ||| l'última versió no té {0}.
the latest release has no {0}. Use the Releases page. ||| l'última versió no té {0}. Usa la pàgina de versions.
Foxhound.exe was not found in the zip. ||| No es va trobar Foxhound.exe en el zip.
Installed in {0} ||| Instal·lat en {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| La versió instal·lada és desconeguda. Última versió: {0}. Prem Instal·lar per a obtenir-la.
Add variable ||| Afegir variable
No GitHub URL set yet. Set it in Custom Runners above. ||| Encara no hi ha URL de GitHub. Configura-la en Executors personalitzats a dalt.
Exe runs ||| El exe s'executa
First frame ||| Primer fotograma
Main menu ||| Menú principal
In the world ||| En el món
Playable ||| Jugable
Complete ||| Complet
Groundwork ||| Treball previ
RT on ||| RT activat
RT off ||| RT desactivat
{n0} testers · {n1} with evidence ||| {n0} emprovadors · {n1} amb evidència
All files ||| Tots els arxius
1080p class: Series S (lightest) ||| Classe 1080p: Series S (la més lleugera)
1440p: Series X (tested) ||| 1440p: Series X (provat)
4K: Series X profile ||| 4K: perfil de Series X
Fullscreen (borderless) ||| Pantalla completa (sense vores)
Borderless window ||| Finestra sense vores
Window with a title bar ||| Finestra amb barra de títol
30 fps (the title's own) ||| 30 fps (el propi del joc)
60 fps (experimental) ||| 60 fps (experimental)
Detail on demand ||| Detall sota demanda
All detail loaded ||| Tot el detall carregat
Normal ||| Normal
Above normal ||| Per sobre del normal
Profile 1 ||| Perfil 1
Profile 2 ||| Perfil 2
Profile 3 ||| Perfil 3
Profile 4 ||| Perfil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| La grandària de render propi del joc com a part de la grandària de sortida; mentre DLSS o FSR escalen, s'usa la seva grandària en el seu lloc. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Qualitat de les ombres de les llums locals. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Permet que el joc executi treball en la seva cua de còmput asíncron. S'aplica immediatament.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Resolució de les textures decoratives, com a desplaçament de potència de dues cap avall. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Texture detail distance scale, all textures. Takes effect at once. ||| Escala de distància del detall de textures, totes les textures. S'aplica immediatament.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Escala de distància del detall de textures, materials d'alt detall. S'aplica immediatament.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Escala de distància del detall de textures, materials de detall mitjà. S'aplica immediatament.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Escala de distància del detall de textures, materials de baix detall. S'aplica immediatament.
Texture detail distance scale, buildings. Takes effect at once. ||| Escala de distància del detall de textures, edificis. S'aplica immediatament.
Texture detail distance scale, objects. Takes effect at once. ||| Escala de distància del detall de textures, objectes. S'aplica immediatament.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Escala de distància del detall de textures, models d'alt detall. S'aplica immediatament.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Escala de distància del detall de textures, models d'alt detall sense pare. S'aplica immediatament.
Texture detail distance scale, distant models. Takes effect at once. ||| Escala de distància del detall de textures, models llunyans. S'aplica immediatament.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Escala de distància del detall de textures, models llunyans, nivell 1. S'aplica immediatament.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Escala de distància del detall de textures, models llunyans, nivell 2. S'aplica immediatament.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Escala de distància del detall de textures, models llunyans, nivell 3. S'aplica immediatament.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Escala de distància del detall de textures, models llunyans, nivell 4. S'aplica immediatament.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Millores de detall de textura que el streamer fa com a màxim per fotograma. S'aplica immediatament.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Resolució dels centellejos de lent, com a divisió de potència de dues de la pantalla. S'aplica immediatament.
Highest texture quality of people. Takes effect at once. ||| Qualitat de textura més alta de les persones. S'aplica immediatament.
Highest texture quality of people's props. Takes effect at once. ||| Qualitat de textura més alta dels objectes de les persones. S'aplica immediatament.
Lets the title use its transfer queues. Takes effect at once. ||| Permet que el joc usi les seves cues de transferència. S'aplica immediatament.
Highest texture quality of vehicles. Takes effect at once. ||| Qualitat de textura més alta dels vehicles. S'aplica immediatament.
Vehicles in high detail at once. Takes effect at once. ||| Vehicles amb alt detall alhora. S'aplica immediatament.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching dels efectes volumètrics a resolució sense límit. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
Highest texture quality of weapons. Takes effect at once. ||| Qualitat de textura més alta de les armes. S'aplica immediatament.
  by ReTerryDavis ||| per ReTerryDavis
  by readmet3xt-lab ||| per readmet3xt-lab
  by recklessfish ||| per recklessfish
Top 10 of The race, from  ||| Top 10 de The race, des de
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Desenfoqui de moviment del joc. S'aplica immediatament: el joc torna a crear els seus recursos de renderitzat.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma de la imatge; 2,4 amb el valor predeterminat del joc de 15 (gamma x 0,0533 + 1,6). S'aplica immediatament.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Una taxa de fotogrames que el joc manté al costat del límit; no es va trobar cap lector. S'aplica immediatament.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Una segona intensitat de nitidesa, de la part avançada; no es va trobar cap lector. S'aplica immediatament.
Installed in {0} (release {1}) ||| Instal·lat en {0} (versió {1})
Only Install "Update" if you have a full build! ||| Només instal·la "Update" si tens una versió completa.
Export/Import Save ||| Exportar/Importar guardat
Export Save ||| Exporta una partida
Import Save ||| Importa una partida
Choose the runner whose save you want to export. ||| Tria l’executor que el seu guardat vols exportar.
No installed runner has a saves folder yet. ||| Cap executor instal·lat té encara una carpeta de guardats.
Exported {0}. ||| Exportat {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| No seleccions una subcarpeta ni una carpeta superior de la carpeta de guardats. Has de seleccionar la carpeta de guardats en si.
Name this save ||| Nomena aquest guardat
Give the save a name: ||| Dona-li un nom al guardat:
A save with this name already exists. ||| Ja existeix un guardat amb aquest nom.
Imported {0}. ||| Importat {0}.
Export failed: {0} ||| Error en exportar: {0}
Import failed: {0} ||| Error en importar: {0}
The folder must be named "saves". Choose the saves folder itself. ||| La carpeta ha de dir-se "saves". Tria la carpeta de guardats en si.
The name contains characters that are not allowed in a file name. ||| El nom conté caràcters no permesos en un nom d'arxiu.
Choose folder ||| Triar carpeta
MFG Unlocker for Nvidia ||| MFG Unlocker per a Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Desbloqueja Multi Frame Generation per a targetes Nvidia. NO funciona en targetes AMD!
Install MFG Unlocker into: ||| Instal·lar MFG Unlocker en:
Could not read the MFG Unlocker release page: {0} ||| No es va poder llegir la pàgina de versions de MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| La versió més recent no té el zip de MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| No es van poder llegir les versions de MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| No es va trobar cap versió de MFG Unlocker amb zip.
Choose an MFG Unlocker version to download: ||| Tria una versió de MFG Unlocker per a descarregar:
Install an older MFG Unlocker ||| Instal·lar una versió anterior de MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Eliminar MFGUnlocker.dll de: {0}? Els altres mods no es toquen.
Could not install MFG Unlocker: {0} ||| No es va poder instal·lar MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| El zip no té MFGUnlocker.dll.
(newest) ||| (més recent)
Pipeline / shared cache for CNF ||| Pipeline / memòria cau compartida de CNF
Pipeline / shared cache for Original CNF ||| Pipeline / memòria cau compartida d'Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / memòria cau compartida de Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / memòria cau compartida de Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Mostra l'estat de Americas Launcher en Discord mentre el llançador està obert.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra el nom de la compilació activa en Discord mentre un joc està en execució. Desactiva-ho per a mostrar només GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Si la Seguretat del Windows alerta sobre Original CNF, mantén el fitxer bloquejat. Comprova l’origen de la baixada i demana als responsables del runner que revisin l’avís abans d’executar-lo.
Mods for CNF may not work yet. This has not been tested. ||| Els mods de CNF pot ser que encara no funcionin. No s'ha provat.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. El llançador la crea si mancada. La carpeta no es pot canviar aquí.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Es troba automàticament: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. El ID del títol és diferent en cada ordinador, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Encara no es troba. Inicia CNF una vegada perquè es creï la carpeta data\TITLE_ID\saves i després prem Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Encara no es troba. Inicia CNF una vegada perquè es creï la carpeta data\TITLE_ID i torna a obrir aquesta pàgina.
Play Series S ||| Jugar Series S
Play Series X ||| Jugar Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Aquí estan les direccions de GitHub dels runners. Fes clic en un executor per a obrir la seva pàgina en el navegador.
Which runner's saves do you want to bring back? ||| De quin executor vols recuperar les partides?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Encara no hi ha una còpia saves.old que restaurar. Es crea la primera vegada que prems Install.
Restore the original saves for {0}? ||| Vols restaurar les partides originals de {0}?
The oldest backup is from {0}. ||| La còpia de seguretat més antiga és del {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Les partides actuals es mouran a saves.replaced i substituiran la còpia anterior, si n’hi ha.
Re-Saved: {0}. ||| Restaurat: {0}.
Installed {0} into {1}. ||| Instal·lat {0} en {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Primer inicia {0} una vegada, perquè es creï la seva carpeta de partides (data\<TITLE_ID>\saves). No es va instal·lar res allí.
Choose a save in the list first. ||| Primer tria una partida de la llista.
Loading saves... ||| Carregant partides...
No saves in the list yet. ||| Encara no hi ha partides en la llista.
Wait until CNF has finished. ||| Espera al fet que CNF acabi.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Primer defineix la Game Folder en Ajustos. Amb ella s'escriu game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install descàrrega larp.zip, ho extreu i escriu game-dir.txt amb la teva Game Folder. Play executa series-s.cmd o series-x.cmd.
Downloads the newest larp.zip. ||| Descàrrega el larp.zip més recent.
Different build ||| Compilació diferent
Installed build: {0}. Use Install to switch to {1}. ||| Compilació instal·lada: {0}. Prem Instal·la per canviar a {1}.
Install save ||| Instal·lar partida
(applied) ||| (aplicat)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| S'esborraran victory.exe i tota la carpeta {0}, inclosos els seus ajustos, memòria cau i partides. Continuar?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| S'esborraran darner.exe i tota la carpeta {0}, inclosos els seus ajustos, memòria cau, arxius de NVIDIA i les partides de Darner. Continuar?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Esborrar ViceX-Darner (vicex.dll i la carpeta vicex) de: {0}? Els altres mods no es toquen.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Esborrar worldsmith.dll de: {0}? Els altres mods no es toquen.
Could not check for updates (offline?). ||| No es va poder buscar actualitzacions (sense connexió?).
Could not check the release page: {0} ||| No es va poder revisar la pàgina de versions: {0}
Could not delete everything about ReVIctory: {0} ||| No es va poder esborrar tot sobre ReVIctory: {0}
Could not delete everything about darner: {0} ||| No es va poder esborrar tot sobre darner: {0}
Could not delete everything: {0} ||| No es va poder esborrar tot: {0}
Could not delete victory.exe: {0} ||| No es va poder esborrar victory.exe: {0}
Could not install ViceX-Darner: {0} ||| No es va poder instal·lar ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| No es va poder instal·lar World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| No es van poder carregar les versions de CNF: {0}
Could not load the ReVIctory releases: {0} ||| No es van poder carregar les versions de ReVIctory: {0}
Could not load the fix releases: {0} ||| No es van poder carregar les versions del fix: {0}
Could not load the other releases from the release page: {0} ||| No es van poder carregar les altres versions de la pàgina: {0}
Could not load the saves list: {0} ||| No es va poder carregar la llista de partides: {0}
Could not make the saves.old backup: {0} ||| No es va poder crear la còpia saves.old: {0}
Could not open the file: {0} ||| No es va poder obrir l'arxiu: {0}
Could not read the CNF release page: {0} ||| No es va poder llegir la pàgina de versions de CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| No es va poder llegir la pàgina de versions de ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| No es va poder llegir la pàgina de versions de World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| No es van poder llegir les versions del fix: {0}
Could not start Foxhound.exe: {0} ||| No es va poder iniciar Foxhound.exe: {0}
Could not start darner.exe: {0} ||| No es va poder iniciar darner.exe: {0}
Re-Save failed: {0} ||| Va fallar Re-Save: {0}
Failed to delete Darner cache: {0} ||| No es va poder esborrar la memòria cau de Darner: {0}
Failed to delete the CNF cache: {0} ||| No es va poder esborrar la memòria cau de CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Els canvis es guarden en {0} a l'instant. Alguns s'apliquen en el pròxim inici.
Not written: {0} ||| No es va guardar: {0}
Install failed (is the game still running?): {0} ||| Va fallar la instal·lació (el joc continua obert?): {0}
Delete failed (is the game still running?): {0} ||| Va fallar l'esborrat (el joc continua obert?): {0}
Downloading larp.zip... ||| Descarregant larp.zip...
Downloading victory.exe... ||| Descarregant victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Descàrrega el leila.exe més recent en la carpeta que triïs.
Downloads the newest victory.exe. ||| Descàrrega el victory.exe més recent.
Deletes the victory.exe in the game folder. ||| Esborra el victory.exe de la carpeta del joc.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Esborra victory.exe i la carpeta revictory en %LOCALAPPDATA% (ajustos, memòria cau, partides).
Install darner.exe first (Install last or Install old). ||| Instal·la primer darner.exe (Install last o Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last descàrrega el victory.exe més recent. Install old et deixa triar qualsevol versió.
No Windows fix was found in the releases. ||| No es va trobar cap fix per a Windows en les versions.
No darner.exe is in that folder yet. Click Install to download it there. ||| Encara no hi ha darner.exe en aquesta carpeta. Fes clic en Install per a descarregar-ho allí.
No releases with a larp.zip were found. ||| No es van trobar versions amb larp.zip.
No releases with a leila.exe were found. ||| No es van trobar versions amb leila.exe.
No releases with a victory.exe were found. ||| No es van trobar versions amb victory.exe.
Open Release ||| Obrir versió
Open this build's test report on portwatch-vi.xyz ||| Obre l'informe de prova d'aquesta compilació en portwatch-vi.xyz
Open this project's repository ||| Obre el repositori del projecte
Opens portwatch-vi.xyz in your browser to report a test. ||| Obre portwatch-vi.xyz en el teu navegador per a informar d'una prova.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Tria un victory.exe que hagis posat tu mateix. Compte com descarregat; si cap versió coincideix, la seva versió apareix com desconeguda.
Pick an earlier release of leila.exe. ||| Tria una versió anterior de leila.exe.
Pick any ReVIctory release. ||| Tria qualsevol versió de ReVIctory.
Pick any release. ||| Tria qualsevol versió.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Tria la carpeta on està darner.exe (la carpeta amb l’executable del joc). No es descarrega res.
Stop the game before deleting ReVIctory. ||| Tanca el joc abans d'esborrar ReVIctory.
Stop the game before deleting victory.exe. ||| Tanca el joc abans d'esborrar victory.exe.
The file must be victory.exe. ||| L'arxiu ha de ser victory.exe.
Wait until victory.exe has finished. ||| Espera al fet que victory.exe acabi.
Choose the victory.exe you added yourself ||| Tria el victory.exe que vas afegir tu
Checking victory.exe against all releases... ||| Comprovant victory.exe amb totes les versions...
Choose a release of leila.exe to download: ||| Tria una versió de leila.exe per a descarregar:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Tria la carpeta per a leila.exe (Leila configura la seva carpeta del joc al primer inici)
Closest effort to playable ||| El més pròxim a jugable
CNF Mods Folder ||| Carpeta de mods de CNF
CNF Save folder ||| Carpeta de partides de CNF
Install "{0}" into: ||| Instal·lar "{0}" en:
Top 10 of The race, from ||| Top 10 de The race, des de
The options of the game's F10 menu. Each change is written to settings.ini. ||| Les opcions del menú F10 del joc. Cada canvi es guarda en settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 mostra el panell de rendiment (taxa de fotogrames i temps, memòria); F10 el menú d'ajustos: el reescalador (DLSS o FSR) amb la seva manera i nitidesa, la generació de fotogrames (amb DLSS o FSR) i Reflex, que es mantenen per al pròxim inici.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Només en el primer inici: CNF compila shaders; pot trigar desenes de minuts (uns 30–40 min en una targeta de 16 GB); les càrregues són lentes, no ho tanquis. Si la pantalla queda gris/inactiva després de compilar, prem Enter en la finestra del joc una vegada.
FSR 4 (experimental) ||| FSR 4 (experimental)
Graphical fidelity ||| Fidelitat gràfica
Memory use ||| Ús de memòria
GPU: N/A ||| GPU: N/D
Game executable (*.exe) ||| Executable del joc (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} dibuixa la grandària d'entrada i l'escala fins a la sortida.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} dibuixa aquesta grandària i l'escala a 1080p.
by {0} ||| per {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt encara no existeix. Inicia Darner una vegada: el joc el crea.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| No es va poder connectar amb git.gtahub.st. És possible que el lloc estigui bloquejat en la teva xarxa o no estigui disponible en aquest moment. Revisa la teva connexió a internet (o prova una altra xarxa) i intenta-ho de nou.
Check manually added CNF ||| Comprovar CNF afegit manualment
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Tria una carpeta CNF-Larp que hagis posat tu mateix. Les actualitzacions, la memòria cau compartida i les partides usaran aquesta carpeta.
Move CNF folder ||| Moure carpeta de CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Descàrrega el worldsmith.dll més recent.
Original CNF Mods Folder ||| Carpeta de mods d'Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Els mods d'Original CNF encara no funcionen. No s'ha provat.
Larpcity (Community) Mods Folder ||| Carpeta de mods de Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Carpeta de mods dins de la carpeta de Community CNF-Larp. El llançador la crea si mancada. La carpeta no es pot canviar aquí.
Larp-AMD Mods Folder ||| Carpeta de mods de Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Carpeta de mods dins de la carpeta de Larp-AMD. El llançador la crea si mancada. La carpeta no es pot canviar aquí.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instal·la worldsmith.dll en els executors que triïs: Darner, VIctory Based Executors, Vodka, Community CNF-Larp i Larp-AMD. Original CNF no està inclòs.
Choose a World Smith Trainer VI version to download: ||| Tria una versió de World Smith Trainer VI per a descarregar:
Install an older World Smith Trainer VI ||| Instal·lar una versió anterior de World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| No es van poder llegir les versions de World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| No es va trobar cap versió de World Smith Trainer VI amb worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Carpeta de guardats de CNF original
Larpcity (Community) save folder ||| Carpeta de guardats de CNF-Larp de la comunitat
Phone photos ||| Fotos del telèfon
Export PNG ||| Exporta en PNG
No phone photos found. Choose the game's storage folder. ||| No s’han trobat fotos. Tria la carpeta storage del joc.
Cannot read this folder. Choose the game's storage folder. ||| No es pot llegir aquesta carpeta. Tria la carpeta storage del joc.
Cannot read this photo. Try another file or refresh. ||| No es pot llegir la foto. Prova un altre fitxer o actualitza la llista.
Could not export. Choose a new PNG file name. ||| No s’ha pogut exportar. Tria un nom de fitxer PNG nou.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| El joc pot ignorar els fitxers de la segona carpeta saves. Fes una còpia de seguretat de totes dues abans de fer canvis.
Gimzzy save folder ||| Carpeta de guardats de Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Encara no es troba. Inicia Gimzzy una vegada perquè es creï la carpeta data\TITLE_ID\saves i després prem Refresh.
Achievements ||| Assoliments
Only IDs and progress recorded on this PC are available. ||| Només es mostren els identificadors i el progrés registrats en aquest ordinador.
Recorded {0} · Completed {1} ||| Registrats {0} · Completats {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Encara no hi ha progrés local. LarpCity v1.3.1 i les versions anteriors no registren assoliments.
Some records could not be read. Check the data folder and refresh. ||| No s’han pogut llegir alguns registres. Comprova la carpeta de dades i actualitza la llista.
Choose data folder ||| Tria la carpeta de dades
Larp-AMD save folder ||| Carpeta de guardats de Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Es troba automàticament en la carpeta CNF-Larp-Community: data\<TITLE_ID>\saves. El ID del títol és diferent en cada equip, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Es troba automàticament en la carpeta CNF-Larp-AMD: data\<TITLE_ID>\saves. El ID del títol és diferent en cada equip, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descàrrega la versió zip de git.gtahub.st/github/iceboerg00--larp-amd, després executa configure.cmd en el registre de baix. Play executa series-s.cmd o series-x.cmd.
Original CNF ||| CNF original
original CNF build ||| compilació original de CNF
Community CNF-Larp ||| CNF-Larp de la comunitat
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp comunitari per a gpu AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descàrrega la versió nvidia-FULL o amd-FULL de github.com/larpcity/larp, després executa configure.cmd en el registre de baix. Play executa series-s.cmd o series-x.cmd.
Broken for now. It will be fixed later. ||| Ara com ara està trencat. S'arreglarà més endavant.
Please continue from the log below. ||| Continuï des del registre de baix.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descàrrega larp.zip, ho extreu i després executa configure.cmd en el registre de baix. Play executa series-s.cmd o series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Primer defineix la Game Folder en Ajustos. configure.cmd la demana com a primera pregunta.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Descarregui-ho manualment i configuri-ho triant la carpeta de CNF amb la icona d'engranatge a dalt a la dreta.
(please extract the file from the zip) ||| (primer extregui l'arxiu del zip)
Set default folder ||| Usar carpeta predeterminada
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Tornar a usar la carpeta estàndard de CNF-Larp en AppData. Els arxius no es mouen.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Mou tota la carpeta CNF-Larp a un altre lloc. Les actualitzacions, la memòria cau compartida i les partides usaran el nou lloc.
Choose the CNF-Larp folder ||| Tria la carpeta CNF-Larp
Choose where to move CNF-Larp ||| Tria on moure CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Aquesta carpeta no sembla CNF-Larp. Tria la carpeta que conté bin\larp.exe, series-s.cmd o series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| La carpeta CNF-Larp es mourà a un altre lloc. Moure-la pot trencar ajustos del sistema que apunten a la carpeta antiga, per exemple accessos directes o enllaços. Continuar amb cura?
CNF is not installed here, so there is nothing to move. ||| CNF no està instal·lat aquí, així que no hi ha res a moure.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Ja existeix una carpeta CNF-Larp en {0}. Tria un altre lloc.
Could not move CNF-Larp: {0} ||| No es va poder moure CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp es va moure a: {0}
Pick a place outside the CNF-Larp folder. ||| Tria un lloc fora de la carpeta CNF-Larp.
Preparing the move... ||| Preparant el trasllat...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Movent CNF-Larp: {0}% ({1} de {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Es troba automàticament en la carpeta CNF-Larp: data\<TITLE_ID>\saves. El ID del títol és diferent en cada ordinador, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| La carpeta de mods dins de la carpeta CNF-Larp. El llançador la crea si mancada. La carpeta no es pot canviar aquí.
Export/Import ▾ ||| Exporta / importa ▾
Export a save from this PC into a local zip, or import one back. ||| Exporta una partida desada a un fitxer ZIP local o importa-la des d’un ZIP.
Data is fetched live from ||| Font de les dades en directe
A new release is available ({0} -> {1}). Click Install to update. ||| Hi ha una versió nova ({0} → {1}). Prem Instal·la per actualitzar.
by ReTerryDavis ||| Autor: ReTerryDavis
by TrustNo1-Coder ||| Autor: TrustNo1-Coder
by recklessfish ||| Autor: recklessfish
by readmet3xt-lab ||| Autor: readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Please select the required information from the log. ||| Selecciona la informació necessària del registre.
Choose the Game Folder and the Game Executable in Settings first. ||| Selecciona primer la carpeta del joc i l’executable a Configuració.
A folder named {0} already exists in {1}. Pick another place. ||| Ja hi ha una carpeta anomenada {0} a {1}. Tria una altra ubicació.
Could not rename the folder to CNF-Larp: {0} ||| No s’ha pogut canviar el nom de la carpeta a CNF-Larp: {0}
Setup completed. ||| S’ha completat la configuració.
Failed to delete the {0} cache: {1} ||| No s’ha pogut eliminar la memòria cau de {0}: {1}
Wait until the CNF runner has finished, then delete it. ||| Espera que l’executor de CNF hagi acabat abans d’eliminar-lo.
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| Ja hi ha una carpeta anomenada CNF-Larp a {0}. Primer canvia-li el nom o mou-la.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| S’ha copiat CNF-Larp a {0}. CNF ara fa servir aquesta carpeta. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| Vols eliminar {0}? Se suprimiran la carpeta sencera i tot el que conté.
  by ReTerryDavis |||   per ReTerryDavis
  by TrustNo1-Coder |||   per TrustNo1-Coder
  by readmet3xt-lab |||   per readmet3xt-lab
  by recklessfish |||   per recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Afegeix una carpeta local
CNF-Larp was copied to  ||| CNF-Larp s'ha copiat a 
Change Console ||| Canvia la consola
Check for updates ||| Comprova si hi ha actualitzacions
Controller Navigation: OFF ||| Navegació amb comandament: DESACTIVADA
Controller Navigation: ON ||| Navegació amb comandament: ACTIVADA
Cool Start failed:  ||| Ha fallat Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start eliminarà tots els runners instal·lats (Victory / XCL), la memòria cau de pipeline/shaders i restablirà els fitxers locals d'Americas Launcher.\n\nEstàs segur que vols començar de nou?
Could not check the release page:  ||| No s'ha pogut comprovar la pàgina de versions: 
Could not delete darner.exe:  ||| No s'ha pogut eliminar darner.exe: 
Could not delete everything about ReVIctory:  ||| No s'ha pogut eliminar tot el relacionat amb ReVIctory: 
Could not delete everything about darner:  ||| No s'ha pogut eliminar tot el relacionat amb darner: 
Could not delete everything:  ||| No s'ha pogut eliminar tot: 
Could not delete the save: {0} ||| No s'ha pogut eliminar la partida desada: {0}
Could not delete victory.exe:  ||| No s'ha pogut eliminar victory.exe: 
Could not install World Smith Trainer VI:  ||| No s'ha pogut instal·lar World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| No s'han pogut carregar les altres versions de la pàgina de versions: 
Could not make the saves.old backup:  ||| No s'ha pogut fer la còpia de seguretat saves.old: 
Could not move CNF-Larp:  ||| No s'ha pogut moure CNF-Larp: 
Could not move everything:  ||| No s'ha pogut moure tot: 
Could not move the file:  ||| No s'ha pogut moure el fitxer: 
Could not open browser:  ||| No s'ha pogut obrir el navegador: 
Could not open the file:  ||| No s'ha pogut obrir el fitxer: 
Could not open the folder:  ||| No s'ha pogut obrir la carpeta: 
Could not read the World Smith Trainer VI release page:  ||| No s'ha pogut llegir la pàgina de versions de World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| No s'han pogut llegir les versions de World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| No s'ha pogut canviar el nom de la carpeta a CNF-Larp: 
Could not start darner.exe:  ||| No s'ha pogut iniciar darner.exe: 
Data is fetched live from  ||| Les dades s'obtenen en directe de 
Delete everything in the mods folder of  ||| Elimina tot el contingut de la carpeta de mods de 
Delete the selected local save. GitHub saves cannot be deleted. ||| Elimina la partida desada local seleccionada. Les partides de GitHub no es poden eliminar.
Delete this local save? This cannot be undone. ||| Vols eliminar aquesta partida desada local? Aquesta acció no es pot desfer.
Delete worldsmith.dll from:  ||| Elimina worldsmith.dll de: 
Deleted {0}. ||| S'ha eliminat {0}.
FRAME GENERATION ||| GENERACIÓ DE FOTOGRAMES
FRAME RATE ||| TAXA DE FOTOGRAMES
Failed to delete Darner cache:  ||| No s'ha pogut eliminar la memòria cau de Darner: 
Failed to delete pipeline cache:  ||| No s'ha pogut eliminar la memòria cau de la pipeline: 
Folders ||| Carpetes
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trobat automàticament a la carpeta CNF-Larp: data\&lt;TITLE_ID&gt;\saves. L'ID del títol és diferent a cada ordinador, de manera que el launcher el busca per tu. Aquí no es pot canviar la carpeta.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trobat automàticament a la carpeta CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. L'ID del títol és diferent a cada ordinador, de manera que el launcher el busca per tu. Aquí no es pot canviar la carpeta.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trobat automàticament a la carpeta CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. L'ID del títol és diferent a cada ordinador, de manera que el launcher el busca per tu. Aquí no es pot canviar la carpeta.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trobat automàticament: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. L'ID del títol és diferent a cada ordinador, de manera que el launcher el busca per tu. Aquí no es pot canviar la carpeta.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trobat automàticament: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. L'ID del títol és diferent a cada ordinador, de manera que el launcher el busca per tu. Aquí no es pot canviar la carpeta.
GAME EXE (game_scarlett_master.exe) ||| EXE DEL JOC (game_scarlett_master.exe)
Install failed:  ||| Ha fallat la instal·lació: 
Launch Options ||| Opcions d'inici
Launcher Language ||| Idioma del launcher
Move folder ||| Mou la carpeta
Shared saves ||| Partides compartides
Share progress across runners and keep each runner’s original saves. ||| Comparteix el progrés entre runners i conserva les partides originals de cadascun.
Sharing with {0} ||| Es comparteix amb {0}
Shared progress is kept. Turn on to resume or change runners. ||| Es conserva el progrés compartit. Activa l’opció per reprendre’l o canviar els runners.
Shared save folder ||| Carpeta de partides compartides
View saves ||| Mostra les partides
Choose runners ||| Tria els runners
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Tria almenys dos runners per al mateix joc. Es copiaran totes les partides del runner d’inici.
Use compatible save versions. The launcher does not merge or convert saves. ||| Fes servir versions de partida compatibles. El llançador no fusiona ni converteix partides.
Start here ||| Comença aquí
Turn on ||| Activa
Resume shared saves ||| Reprèn les partides compartides
Choose at least two runners. Progress made while sharing was off stays separate. ||| Tria almenys dos runners. El progrés assolit mentre l’opció estava desactivada es manté separat.
Resume ||| Reprèn
No readable saves ||| No hi ha partides llegibles
Different game title. ||| Joc diferent.
Start two runners for the same game and save in at least one of them. ||| Inicia dos runners per al mateix joc i desa una partida amb almenys un d’ells.
Last saved by {0} ||| Darrera partida desada amb {0}
Unknown runner ||| Runner desconegut
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Vols restaurar les partides originals de cada runner? El progrés compartit es mantindrà en aquesta carpeta.
Could not read shared saves. Check the folder and refresh. ||| No s’han pogut llegir les partides compartides. Comprova la carpeta i actualitza la vista.
Finish the interrupted move or restore before playing. ||| Acaba el trasllat o la restauració interromputs abans de jugar.
Turn off sharing to finish restoring the original saves. ||| Desactiva la compartició per acabar de restaurar les partides originals.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| El Windows no ha pogut canviar la carpeta de partides de {0}. Tanca les pestanyes de l’Explorador de fitxers i les aplicacions que facin servir les carpetes de partides o les seves subcarpetes i torna-ho a provar.
Close the game and wait for save or folder operations to finish first. ||| Tanca el joc i espera que acabin les operacions amb partides o carpetes.
The selected runner folder or its shared link changed. ||| La carpeta del runner seleccionat o el seu enllaç compartit ha canviat.
A saved original already exists. ||| Ja hi ha una còpia de l’original.
Shared save backups ||| Còpies de partides compartides
Move back to the default folder ||| Torna a la carpeta per defecte
Move shared saves to this folder? ||| Voleu moure les partides compartides a aquesta carpeta?
Private saves and backup history will stay where they are. ||| Les partides privades i l’historial de còpies de seguretat es mantindran al seu lloc.
Restore the shared backup from {0}? ||| Voleu restaurar la còpia compartida del {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Se substituirà el progrés compartit de tots els executors participants. Primer es verificarà una còpia de seguretat. Les partides privades no canviaran.
Shared saves and the best independent save each get {0} backup slots. ||| Hi ha {0} espais per a les partides compartides i tants més per a la millor partida independent.
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Navega pel launcher amb un comandament Xbox (XInput): creu direccional o palanca esquerra per moure't, A per seleccionar, B per tornar, LB/RB per canviar de pàgina. Es pausa mentre hi ha un joc en marxa. Els comandaments de PlayStation funcionen amb Steam Input o DS4Windows.
New ||| Nou
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Encara no s'ha trobat. Inicia CNF una vegada perquè es creï la carpeta data\\TITLE_ID\\saves i després prem Actualitza.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Només es poden eliminar les partides desades locals. Les partides de GitHub no es veuen afectades.
Open this runner's GitHub page in your browser. ||| Obre la pàgina de GitHub d'aquest runner al navegador.
Quit ||| Surt
Quit Americas Launcher? ||| Vols sortir d'Americas Launcher?
Game ||| Joc
Runners & Storage ||| Executors i emmagatzematge
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Comprova folders.txt i completa qualsevol trasllat de carpeta pendent al Darner. Després, actualitza la pàgina.
Check the Vodka data folder in Launch Options before managing saves. ||| Comprova la carpeta de dades del Vodka a les opcions d’inici abans de gestionar les partides.
Limit startup update checks to once every 10 hours ||| Limita les comprovacions en iniciar a una cada 10 hores
Uninstall Darner… ||| Desinstal·la Darner…
Uninstall ReVIctory… ||| Desinstal·la ReVIctory…
Saves, data and mods are kept by default. ||| Per defecte es conserven les partides, les dades i els mods.
Delete only {0}? Other files are kept. ||| Vols suprimir només {0}? Es conservaran els altres fitxers.
Remove {0} and its local files? The game folder is kept. ||| Vols eliminar {0} i els fitxers locals? Es conservarà la carpeta del joc.
Clear this box to also delete saves, data and mods. ||| Desmarca la casella per suprimir també les partides, les dades i els mods.
Keep saves, data and mods ||| Conserva les partides, les dades i els mods
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Vols suprimir només bin\larp.exe? Es conservaran els altres fitxers d’aquesta carpeta personalitzada.
Launcher updates ||| Actualitzacions del llançador
Yes ||| Sí
No ||| No
Re-Save brings back the saves from before Install for:  ||| Re-Save recupera les partides desades d'abans de la instal·lació de: 
Re-Save failed:  ||| Ha fallat Re-Save: 
Select Version (+ Pre-Release) ||| Selecciona Build(All)
Show Runners Name: ON ||| Mostra el nom dels runners: ACTIVAT
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra el nom del runner a Discord mentre hi ha un joc en marxa. Desactiva-ho per mostrar només GTA VI.
Some files could not be deleted:\n ||| No s'han pogut eliminar alguns fitxers:\n
Stable Last ||| Última estable
Start  ||| Inicia 
Streamline folder (bin\\x64) ||| Carpeta Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| La versió de consola que triïs aquí es desarà i els següents inicis obriran directament la consola seleccionada. Més endavant pots canviar aquesta opció a la configuració de dalt a la dreta de Quick Play.
The folder must be named \ ||| La carpeta s'ha d'anomenar \
This deletes darner.exe and the whole folder  ||| Això elimina darner.exe i tota la carpeta 
This deletes victory.exe and the whole folder  ||| Això elimina victory.exe i tota la carpeta 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Aquesta carpeta no sembla CNF-Larp. Tria la carpeta que conté bin\\larp.exe, series-s.cmd o series-x.cmd.
Top 10 of The race, from  ||| Top 10 de The race, des de 
Update Available ||| Hi ha una actualització disponible
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| La teva partida desada actual s'ha conservat en una carpeta de còpia de seguretat anomenada saves.old, al costat de la carpeta saves, per a: 
Your own extra arguments and environment variables for each runner. ||| Els teus propis arguments addicionals i variables d'entorn per a cada runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe s'ha de descarregar a la carpeta on són els fitxers del joc i l'exe del joc 
soon ||| aviat
Adding OptiScaler will be available from the mod list. ||| L'addició d'OptiScaler estarà disponible des de la llista de mods.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Configuració més fàcil: s'afegirà una guia d'inici perquè els usuaris nous comencin més de pressa.
•  Larp-AMD in CNF ||| •  Larp-AMD a CNF
•  Larpcity in CNF ||| •  Larpcity a CNF
•  Original CNF in CNF ||| •  CNF original a CNF
Quick Play will be more useful and better looking. ||| Quick Play serà més útil i es veurà millor.
The Mods section will be improved and its mod list expanded. ||| La secció de Mods es millorarà i la llista de mods s'ampliarà.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| S'afegiran els runners Vodka, Larp-dilih i Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Vols un nou idioma al launcher? Envia la teva sol·licitud a través de l'enllaç de Preguntes i sol·licituds, a baix a l'esquerra.
Add Custom Runner ||| Afegeix un Custom Runner
Add to favourites ||| Afegeix a preferits
Remove from favourites ||| Treu de preferits
Remove this custom runner? ||| Vols llevar aquest Custom Runner?
Open page ||| Obre la pàgina
Installed ||| Instal·lat
Has its own page: Launch > {0} ||| Té la seva pròpia pàgina: Inicia > {0}
Settings on its own page ||| Configuració a la seva pàgina
Open its page: settings, updates and the log. ||| Obre la seva pàgina: configuració, actualitzacions i el registre.
Game Settings ||| Ajustos del joc
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| La versió de consola que triïs aquí es desarà i els següents inicis obriran directament la consola seleccionada. Més endavant pots canviar aquesta opció a la configuració de dalt a la dreta de Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Obre la pàgina de GitHub de Vodka al navegador.
Select Version ||| Tria una versió
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Tria qualsevol versió de GitHub, incloses les prèvies. Es descarrega i es compila el seu commit.
Checks whether a newer release or commit is available. ||| Comprova si hi ha una versió o un commit més nou.
New source is downloaded. Build it to get vodka.exe. ||| S'ha descarregat codi nou. Compila'l per obtenir vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Només el primer inici: Vodka compila els shaders — pot trigar desenes de minuts (uns 30–40 min en una targeta de 16 GB); les càrregues són lentes, no el tanquis. Si la pantalla es queda grisa o aturada després de compilar, prem Enter un cop a la finestra del joc.
Larpcity in Larp Based ||| Larpcity a Larp Based
Original CNF in Larp Based ||| CNF original a Larp Based
Larp-AMD in Larp Based ||| Larp-AMD a Larp Based
Built from source (Stable or Select Version) ||| Compilat des del codi (estable o versió triada)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF basat en Larp
Vodka Mods Folder ||| Carpeta de mods de Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| La carpeta de mods dins la carpeta de Vodka (%LOCALAPPDATA%\larp\mods per defecte). Vodka carrega tots els .dll i .asi que hi ha en el següent inici. També carrega els mods de la carpeta mods al costat de vodka.exe, que no es mostra aquí. La carpeta no es pot canviar aquí.
Gimzzy Mods Folder ||| Carpeta de mods de Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| La carpeta de mods dins la carpeta de Gimzzy. El llançador no la crea. La carpeta no es pot canviar aquí.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy encara no carrega mods. Els fitxers d'aquesta carpeta no tenen cap efecte.
Pipeline / shared cache for Vodka ||| Memòria cau de pipeline / compartida per a Vodka
Interface size ||| Mida de la interfície
# Play time
Play time ||| Temps de joc
No play time yet. It is counted from Play until the game closes. ||| Encara no hi ha temps de joc. Es compta des de Jugar fins que es tanca el joc.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| menys d'un minut
Played: {0} ||| Jugat: {0}
In all: {0} ||| En total: {0}
Running now ||| En marxa ara
Last played {0} ||| Última partida {0}
Played {0} this time, {1} in all. ||| Has jugat {0} aquesta vegada, {1} en total.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| El Joc ràpid encara no està configurat. Configura'l primer a Inici.
{0} is not installed. Install it on the Larp Based page first. ||| {0} no està instal·lat. Instal·la'l primer a la pàgina Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} no està instal·lat. Instal·la'l primer al llançador.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| No hi ha cap runner anomenat '{0}'. Fes servir cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay o l'id d'un runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Uniu-vos al nostre Discord per obtenir ajuda
# Portwatch Mods
Browse Portwatch mods ||| Explora els mods de Portwatch
Portwatch Mods ||| Mods de Portwatch
Search mods or creators ||| Cerca mods o creadors
All categories ||| Totes les categories
Most liked ||| Més populars
Newest ||| Més recents
Mod menus ||| Menús de mods
Script hooks ||| Hooks de scripts
Graphics ||| Gràfics
Fun ||| Diversió
Multiplayer ||| Multijugador
Launchers ||| Llançadors
Other ||| Altres
Choose a runner ||| Tria un runner
No eligible runners ||| Cap runner compatible
Only reported working ||| Només els que funcionen segons els usuaris
Creator’s page ↗ ||| Pàgina del creador ↗
Compatibility ||| Compatibilitat
Positive reports / total reports ||| Informes positius / total d’informes
No compatibility reports yet. ||| Encara no hi ha informes de compatibilitat.
Reported working ||| Funciona segons els usuaris
No reports for this runner. Check compatibility with the creator. ||| No hi ha informes per a aquest runner. Consulta la compatibilitat amb el creador.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilitat incerta. Consulta les instruccions del creador.
Choose a runner in the built-in installer. ||| Tria un runner a l’instal·lador integrat.
Follow the creator’s setup instructions for this project. ||| Segueix les instruccions del creador per a aquest projecte.
Install a supported runner, then refresh. ||| Instal·la un runner compatible i actualitza la llista.
Choose a runner to review the install. ||| Tria un runner per revisar la instal·lació.
Open installer ||| Obre l’instal·lador
Review install ||| Revisa la instal·lació
View project ||| Mostra el projecte
Review installation ||| Revisa la instal·lació
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instal·la només mods de creadors de confiança. Els mods poden executar codi quan s’inicia el runner.
Files to add ||| Fitxers que s’afegiran
Existing files will not be replaced. ||| No se substituiran els fitxers existents.
VIctory runners share their mods folder. ||| Els runners de VIctory comparteixen la carpeta de mods.
No matching mods. Try a different search or filter. ||| No s’ha trobat cap mod. Canvia la cerca o el filtre.
See the creator’s page for details. ||| Consulta els detalls a la pàgina del creador.
Loading Portwatch mods… ||| S’estan carregant els mods de Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Els informes en directe no estan disponibles. Es mostra el catàleg publicat per Portwatch.
Could not load the Portwatch catalog. ||| No s’ha pogut carregar el catàleg de Portwatch.
Checking the latest release… ||| S’està comprovant la versió més recent…
Choose the release file for your runner. ||| Tria el fitxer de la versió per al teu runner.
Downloading and checking files… ||| S’estan baixant i comprovant els fitxers…
Installing… ||| S’està instal·lant…
Cancelled. ||| S’ha cancel·lat.
The request timed out. Try again. ||| S’ha esgotat el temps d’espera. Torna-ho a provar.
No published release was found. Open the creator’s page. ||| No s’ha trobat cap versió publicada. Obre la pàgina del creador.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| No s’ha trobat cap fitxer compatible amb SHA-256. Obre la pàgina del creador.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Aquest paquet requereix una configuració especial. Consulta les instruccions d’instal·lació del creador.
The runner changed or is busy. Check the selection and try again. ||| El runner ha canviat o està ocupat. Revisa la selecció i torna-ho a provar.
This file already exists. No existing files will be replaced. ||| Aquest fitxer ja existeix. No se substituirà cap fitxer existent.
Install VISE with the required plugins in this runner first. ||| Primer instal·la VISE amb els connectors necessaris en aquest runner.
This package needs ViceHook in the runner’s mods folder. ||| Aquest paquet necessita ViceHook a la carpeta de mods del runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Aquest ASI necessita un únic carregador identificable. Consulta les instruccions del creador per a VISE o ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| El SHA-256 no coincideix amb el de GitHub. No s’ha instal·lat cap fitxer.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub limita les sol·licituds. Torna-ho a provar més tard o obre la pàgina del creador.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Aquest runner no té una carpeta pròpia de mods. Revisa els paràmetres o les instruccions del creador.
Wait for the current operation or game to finish. ||| Espera que acabi l’operació actual o el joc.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Afegeix una drecera a Steam que obre el llançador. Steam s'ha de tancar mentre s'afegeix.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Afegeix la teva pròpia emissora a la roda de ràdio: música local, YouTube, Plex o Spotify. Instal·la executa l'instal·lador de l'autor per a cada runner triat (VISE també s'instal·la si falta). Suprimeix conserva la teva música i la configuració. VISE també s'elimina quan cap altre mod no l'utilitza.
Allow Co-Op ||| Permet Co-Op
Before you start the game, press Runtime and download the required files. ||| Abans de començar el joc, prem Runtime i descarrega els fitxers necessaris.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Falta Direct3D Agility SDK. Descarrega'l a Runtime per habilitar Reproduir.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Descarrega una compilació preparada des de les releases de GitHub del repositori. No es compila res.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Descarrega els fitxers de runtime (DLSS, Streamline, FSR, ...) al costat de vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Descarrega els fitxers de runtime que fa servir MiniXS, a la seva carpeta.
Downloads the newest release and runs its installer. ||| Descarrega la versió més recent i executa el seu instal·lador.
Downloads the newest stable MiniXS.exe. ||| Descarrega el MiniXS.exe estable més recent.
Drop a runner folder to use it ||| Arrossega una carpeta de runner per fer-la servir
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Per a Darner, activa els mods quan se't demani durant la instal·lació. També pots canviar Carrega mods a Configuració del joc → Altres configuracions → Eines. Reinicia el joc i prem F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trobada automàticament: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. L'ID del títol és diferent a cada ordinador, així que el llançador el busca per tu. La carpeta no es pot canviar aquí.
Game settings: to change the game's settings, press F10 in the game. ||| Configuració del joc: per canviar la configuració del joc, prem F10 dins del joc.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod de joc per a VIctory, darner i els runners de larp. En instal·lar pregunta per a quin runner és.
Install Stable ||| Instal·la l'estable
Install latest release ||| Instal·la la darrera versió
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Controls de teclat i ratolí per a Vodka, mitjançant l'instal·lador propi de la versió. Instal·la descarrega la versió més recent i la verifica.
More runners will be added in the future. ||| Se n'afegiran més runners en el futur.
Music folder ||| Carpeta de música
New Mods ||| Mods nous
Nothing is copied, moved or downloaded. ||| No es copia, no es mou i no es descarrega res.
Open the LarpCity error guide ||| Obre la guia d'errors de LarpCity
Pick any release, pre-releases included. ||| Tria qualsevol versió, inclosos els prellançaments.
Remove truekeys from Vodka ||| Suprimeix truekeys de Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam mostra aquest nom per a la drecera d'Americas Launcher. Torna a prémer Afegeix el teu runner a Steam després de canviar-lo.
The commit of the latest GitHub release (recommended). ||| El commit de la darrera release de GitHub (recomanat).
The newest release with a Windows zip or exe. ||| La versió més recent amb un zip o exe per a Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notificacions de desbloqueig, una llista de progrés i la llista de assoliments al 100%. Instal·la Achievements.dll als runners que triïs: Vodka, Community CNF-Larp, Larp-AMD i MiniXS. Prem F11 al joc per veure la llista.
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
Changes are saved at once. The game reads most of them while it runs. ||| Els canvis es desen a l'instant. El joc llegeix la majoria mentre s'executa.
Choose a SumoNoir Achievements version to download: ||| Tria una versió de SumoNoir Achievements per descarregar:
Choose a Vise Mod + Custom Radio version to download: ||| Tria una versió de Vise Mod + Custom Radio per descarregar:
Choose the folder that has {0} ||| Tria la carpeta que conté {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Tria la carpeta pare de les dades, la memòria cau o la carpeta de mods de Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Tanca Steam primer i torna-ho a provar. Steam reescriu el seu fitxer de dreceres mentre s'executa, així que el canvi es perdria.
Close the game first, then install or remove truekeys. ||| Tanca primer el joc i després instal·la o elimina truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Tanca primer el joc. No es pot restaurar una partida mentre hi ha un joc en marxa.
Continue? ||| Continuar?
Contributions ||| Contribucions
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start ha acabat. Es van conservar les teves exportacions de partides, dades, mods i carpetes personalitzades.
Could not download Kerosene:  ||| No s'ha pogut descarregar Kerosene: 
Could not download Menyoo DX12:  ||| No s'ha pogut descarregar Menyoo DX12: 
Could not download Vise Mod + Custom Radio:  ||| No s'ha pogut descarregar Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| No s'ha pogut obtenir l'instal·lador de Vise Mod + Custom Radio per eliminar-lo: 
Could not install SumoNoir Achievements:  ||| No s'ha pogut instal·lar SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| No s'ha pogut moure la carpeta de MiniXS: 
Could not move the Vodka folder:  ||| No s'ha pogut moure la carpeta de Vodka: 
Could not open the music folder:  ||| No s'ha pogut obrir la carpeta de música: 
Could not open truekeys.ini:  ||| No s'ha pogut obrir truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| No s'ha pogut llegir la pàgina de releases de SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| No s'han pogut llegir les releases de SumoNoir Achievements: 
Could not read the Vise Mod + Custom Radio release page:  ||| No s'ha pogut llegir la pàgina de releases de Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| No s'han pogut llegir les releases de Vise Mod + Custom Radio: 
Could not start the Kerosene script:  ||| No s'ha pogut iniciar el script de Kerosene: 
Could not start the Menyoo installer:  ||| No s'ha pogut iniciar l'instal·lador de Menyoo: 
Could not start the Vise Mod + Custom Radio installer:  ||| No s'ha pogut iniciar l'instal·lador de Vise Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Elimina Achievements.dll de: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Descarrega els fitxers de runtime que fa servir Vodka. "Descarrega-ho tot" posa cada fitxer al costat de vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Activar els mods per a Darner? Darner carregarà totes les DLL de la seva carpeta de mods la propera vegada que s'iniciï.
Install Achievements.dll into: ||| Instal·la Achievements.dll a:
Install an older SumoNoir Achievements ||| Instal·la una SumoNoir Achievements anterior
Install an older Vise Mod + Custom Radio ||| Instal·la un Vise Mod + Custom Radio anterior
Install into the plugins folder of: ||| Instal·la a la carpeta de plugins de:
Installs on this PC ||| S'instal·la en aquest PC
Kerosene is not installed for any runner. ||| Kerosene no està instal·lat per a cap runner.
Larp build (not recognised) ||| Compilació de larp (no reconeguda)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Mou la carpeta de Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| No s'ha trobat cap release de SumoNoir Achievements amb Achievements.dll.
No Vise Mod + Custom Radio release with  ||| No s'ha trobat cap release de Vise Mod + Custom Radio amb 
No default builds or caches to remove. Custom folders are kept. ||| No hi ha compilacions predeterminades ni memòries cau per eliminar. Les carpetes personalitzades es conserven.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| No s'ha trobat cap runner de larp o Vodka amb el seu exe del joc. Defineix primer la carpeta del runner (sota el seu botó Reproduir).
No releases with a Windows zip or exe were found. ||| No s'ha trobat cap release amb un zip o exe per a Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Cap runner té encara una carpeta de partides desades. Inicia un runner una vegada perquè es creï la seva carpeta de desats (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| No s'ha trobat cap runner en aquesta carpeta. Arrossega la carpeta que conté l'.exe del runner.
No runner with its game exe was found. Install the runner first, then try again. ||| No s'ha trobat cap runner amb el seu exe del joc. Instal·la primer el runner i torna-ho a provar.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| No s'ha trobat cap runner amb el seu exe del joc. Defineix primer la carpeta del runner (sota el seu botó Reproduir).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| No s'han trobat partides desades en aquesta carpeta. Tria una carpeta de desats, la carpeta data que conté TITLE_ID\saves o la carpeta del runner que conté data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| No s'ha trobat res. Arrossega la carpeta del runner al llançador.
Pick a place outside the Vodka folder. ||| Tria un lloc fora de la carpeta de Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| El mode portàtil necessita una carpeta on es pugui escriure. Mou el llançador a una carpeta on puguis escriure.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Eliminar truekeys de la carpeta del joc? També se suprimeix el seu truekeys.ini (les teves assignacions de tecles). Copia primer aquest fitxer si vols conservar-lo.
Restore this save into  ||| Restaura aquesta partida a 
Search finished. ||| Cerca acabada.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Defineix primer el joc (la seva carpeta i game.exe). truekeys va a la carpeta del joc.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Diversos runners fan servir aquesta carpeta. Revisa la carpeta que apareix sota el botó Reproduir de cada runner abans d'eliminar-la.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Alguna cosa ha fallat. El llançador es manté obert; reinicia'l si no es comporta com esperes. Els detalls també són a crash.log.
That folder is gone. ||| Aquella carpeta ja no hi és.
The Vodka folder was moved to:  ||| La carpeta de Vodka s'ha mogut a: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| La partida actual d'allà es fa primer una còpia de seguretat i després es reemplaça. La carpeta reemplaçada es conserva com a saves.replaced fins a la propera restauració o instal·lació.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| El joc encara no ha creat el seu fitxer de configuració. Inicia el joc una vegada (Inicia el joc) i després obre de nou la Configuració del joc.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| El joc és en més d'una carpeta. Tria la que vols fer servir; ho pots canviar a Configuració.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| No s'ha trobat el joc. Tria tu la Carpeta del joc i l'Executable del joc.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| El llançador no reconeix aquesta compilació. Tria la pàgina que l'hauria d'executar. Instal·la o Actualitza en aquella pàgina reemplaçaria els seus fitxers, i el llançador pregunta abans.
The minixs folder in that location is not empty. Pick another folder. ||| La carpeta minixs d'aquella ubicació no està buida. Tria una altra carpeta.
The save folder is gone. Start Vodka once, then press Refresh. ||| La carpeta de partides ja no hi és. Inicia Vodka una vegada i després prem Actualitza.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| La carpeta de partides ja no hi és. Inicia una vegada un runner basat en Victory i després prem Actualitza.
The save folder is gone. Start the runner once, then press Refresh. ||| La carpeta de partides ja no hi és. Inicia el runner una vegada i després prem Actualitza.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| La configuració no s'ha completat: configure no ha acabat. Revisa el registre i després tria aquesta versió de CNF a Joc ràpid per tornar a executar configure.
This backup is locked. ||| Aquesta còpia de seguretat està bloquejada.
This replaces the runner files in a folder you chose yourself: ||| Això reemplaça els fitxers del runner en una carpeta que has triat tu:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Això executa el programa següent amb nvprofile. Canvia el perfil del controlador NVIDIA per a vodka.exe i per a qualsevol altra aplicació que el comparteixi. La configuració es manté després de desinstal·lar Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Aquesta versió de truekeys no té llista SHA-256, així que la descàrrega no es pot verificar. Instal·lar-la igualment?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Aquest victory.exe no diu de quin runner és. Tria el runner que l'ha d'utilitzar.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Per afegir una carpeta de CNF que has descarregat tu, prem Tria carpeta sota el botó Reproduir o arrossega la carpeta al llançador.
Use this folder for {0}? ||| Fer servir aquesta carpeta per a {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE no s'ha eliminat, perquè no s'ha pogut descarregar el seu instal·lador: 
VIctory build (not recognised) ||| Compilació de VIctory (no reconeguda)
Vodka now uses  ||| Vodka ara fa servir 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Espera que acabi l'operació o el joc actual abans de canviar un Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Espera que acabi l'operació o el joc actual abans de canviar la carpeta.
Wait for the current operation or game to finish before deleting files. ||| Espera que acabi l'operació o el joc actual abans d'eliminar fitxers.
Wait for the current operation or game to finish before resetting storage. ||| Espera que acabi l'operació o el joc actual abans de restablir l'emmagatzematge.
Which CNF version should Quick Play use? ||| Quina versió de CNF ha de fer servir Joc ràpid?
Which copy of the game? ||| Quina còpia del joc?
Which runner is Kerosene for? ||| De quin runner és Kerosene?
Which runner is Menyoo for? ||| De quin runner és Menyoo?
Which runner is this? ||| De quin runner és aquest?
You can change it in Settings. ||| Ho pots canviar a Configuració.
You have ||| Tens
Your game was found and selected: ||| El teu joc s'ha trobat i seleccionat:
is ready to install ||| està a punt per instal·lar
truekeys is not installed in the game folder yet. ||| truekeys no està instal·lat a la carpeta del joc encara.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} no és en aquella carpeta. Tria la carpeta que conté el seu .exe.
Select your language ||| Selecciona el teu idioma
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Benvingut a Americas Launcher. Aquest launcher configura, actualitza, compila i inicia automàticament les capes de compatibilitat de Xbox Series X|S (GDK). Aquest projecte està pensat només per a jocs que tens legalment, desempaquetats al teu PC. Americas Launcher no inclou, no descarrega ni distribueix jocs, claus ni fitxers SDK de consola.
Lets Start: ||| Comencem:
Select Game folder and exe: ||| Selecciona la carpeta i l'exe del joc:
We recommend selecting the game folder and exe. ||| Et recomanem que triïs la carpeta i l'exe del joc.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| L'exe del joc ha d'estar directament dins de la carpeta del joc. Si no ho està, primer mou l'exe a la carpeta del joc.
Let's begin ||| Comencem
Welcome to ||| Benvingut a
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Prem Juga per iniciar el joc amb el teu executor. Si has omès l'executor, prem primer Iniciar configuració aquí.
Install, update and start the other runners. ||| Instal·la, actualitza i inicia els altres executors.
Add mods to your runners and open their mod folders. ||| Afegeix mods als teus executors i obre les seves carpetes de mods.
Change the game folder, the exe, the language and more. ||| Canvia la carpeta del joc, l'exe, l'idioma i més.
You can choose them on the first page of this setup. ||| Els pots triar a la primera pàgina d'aquesta configuració.
Set folder and exe ||| Carpeta i exe
How to use ||| Com s'utilitza
empty ||| buit
Back ||| Enrere
Skip ||| Omet
Finish ||| Acaba
Welcome ||| Benvingut
to ||| a
Setup your Runner ||| Configura el teu runner
Xbox console ||| Consola Xbox
Resolution ||| Resolució
Installing ||| S'està instal·lant
Install Done ||| Instal·lació feta
Building ||| S'està compilant
Build Done ||| Compilació feta
The install did not finish. Check the log. ||| La instal·lació no ha acabat. Revisa el registre.
The build did not finish. Check the log. ||| La compilació no ha acabat. Revisa el registre.
Building can take 5 to 10 minutes. Please wait. ||| La compilació pot trigar entre 5 i 10 minuts. Espera, si us plau.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS instal·la la versió estable més recent. No cal compilar res.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Fes clic a un dels runners de sota per configurar el teu runner, o fes clic a Altres runners per instal·lar altres runners.
Other runners ||| Altres runners
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Alguns fitxers del codi font d'aquest executor s'han modificat en aquest PC, i l'actualització també els canvia:
Replace them with the new version? A copy of your files is saved first. ||| Vols substituir-los per la versió nova? Primer es desa una còpia dels teus fitxers.
Uninstall ||| Desinstal·la
Uninstall this recomp from your device. ||| Desinstal·la aquest recomp del dispositiu.
Uninstall Darner from your device. ||| Desinstal·la Darner del dispositiu.
Uninstall this CNF runner from your device. ||| Desinstal·la aquest runner CNF del dispositiu.
Delete FoxHound's installed files? ||| Voleu suprimir els fitxers instal·lats de FoxHound?
The launcher did not download this copy, so it does not delete it. ||| El llançador no ha baixat aquesta còpia, per això no la suprimeix.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Un temps més variat
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Quan s'executa aquest mod, la configuració Weather fix pròpia de Vodka es desactiva.
Weather Settings ||| Configuració del temps
Opens VarIableWeather.ini in the mods folder. ||| Obre VarIableWeather.ini a la carpeta de mods.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| El temps arriba en períodes: temps bo del joc, i després temps inestable amb núvols, pluja, trons i tempestes. La instal·lació pregunta per a quin runner és. Weather Settings edita VarIableWeather.ini (durada dels períodes, variància, huracans).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Prem F8 al joc per obrir el menú de SixM. Tria un servidor per unir-te i jugar junts.
Host server ||| Allotja un servidor
Opens the hosting guide. ||| Obre la guia d'allotjament.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Multijugador per a Larp: veuràs els altres, conduiràs, lluitaràs i parlaràs junts. La instal·lació pregunta per a quin runner és. Allotjar un servidor explica com n'executes un.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Fosc
Light ||| Clar
System ||| Sistema
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Desactivat per defecte. Activa-ho per compartir una sola carpeta de partides entre els executors del mateix joc. Cada executor manté la seva configuració.
""";
}
