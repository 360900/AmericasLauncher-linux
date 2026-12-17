// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Italian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ItData = """
# ---- sidebar and window
- New Update available ||| - Nuovo aggiornamento disponibile
Minimize ||| Riduci a icona
Maximize / Restore ||| Ingrandisci / Ripristina
Close ||| Chiudi
Github Page ||| Pagina GitHub
Home ||| Home
Launch ||| Avvio
Save ||| Salvataggi
Mods ||| Mod
Port Status ||| Stato del porting
Runners ||| Runner
Settings ||| Impostazioni
Language ||| Lingua
A new launcher update is available ||| È disponibile un aggiornamento del launcher
Questions & Requests? ||| Domande e richieste?
Collapse menu ||| Comprimi menu
Expand menu ||| Espandi menu
General ||| Generale
Library ||| Libreria
More ||| Altro
Show runner pages ||| Mostra le pagine dei runner
Hide runner pages ||| Nascondi le pagine dei runner
Latest ||| Ultima
Contributors ||| Collaboratori
release ||| versione
releases ||| versioni
Newer ||| Più recente
Older ||| Più vecchia
change ||| modifica
changes ||| modifiche
areas ||| aree
fix ||| correzione
fixes ||| correzioni
Fix ||| Correzione
Click here ||| Fai clic qui
# ---- launch page
Rename this runner ||| Rinomina questo runner
Launch options for this runner ||| Opzioni di avvio di questo runner
Runner Status ||| Stato del runner
Please select a runner ||| Seleziona un runner
Runner Settings ||| Impostazioni del runner
GPU: Off ||| GPU: disattivata
Console: OFF ||| Console: OFF
Console: N/A ||| Console: N/D
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Scegli la scheda grafica (AMD, Nvidia o disattivata). Se disattivata, le impostazioni consigliate non vengono applicate.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Fai clic per alternare Xbox Series X, Xbox Series S e OFF per questo runner.
↻  Update Source ||| ↻  Aggiorna sorgenti
Download or update the runner's source with git. Nothing is built or run. ||| Scarica o aggiorna il codice sorgente del runner con git. Non viene compilato né eseguito nulla.
Install / Update ||| Installa / Aggiorna
⚙  Build ||| ⚙  Compila
Build the source that is already downloaded. The source is not updated. ||| Compila il codice sorgente già scaricato, senza aggiornarlo.
▶  Launch Game ||| ▶  Avvia gioco
Ultrawide (native) ||| Ultrawide (nativa)
Start maximized ||| Avvia con la finestra ingrandita
Emulator version: - ||| Versione emulatore: -
Emulator version: not installed ||| Versione emulatore: non installato
Emulator version: unknown ||| Versione emulatore: sconosciuta
Emulator version: {0} ||| Versione emulatore: {0}
Source: {0} · not built yet ||| Sorgenti: {0} · non ancora compilati
Source: {0} · built: {1} ||| Sorgenti: {0} · compilati: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La cartella e l'eseguibile del gioco non sono selezionati. Selezionali nelle Impostazioni.
Send ||| Invia
Git is unavailable ||| Git non è disponibile
Downloaded, not built ||| Scaricato, non compilato
Not installed ||| Non installato
Checking for updates... ||| Ricerca aggiornamenti...
Source newer than build ||| Sorgenti più recenti della compilazione
Up to date ||| Aggiornato
New update available ||| Nuovo aggiornamento disponibile
Could not check for updates ||| Impossibile verificare gli aggiornamenti
Best with Both ||| Ottimale con entrambe
Best with AMD ||| Ottimale con AMD
Best with Nvidia ||| Ottimale con Nvidia
Best with Unknown ||| GPU ottimale sconosciuta
Custom GitHub Repository ||| Repository GitHub personalizzato
Green: Runner is installed and up to date. ||| Verde: il runner è installato e aggiornato.
Red: Runner repository was deleted or is no longer working. ||| Rosso: il repository del runner è stato eliminato o non funziona più.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Giallo: nuovi sorgenti nel repository (Aggiorna sorgenti) oppure scaricati ma non ancora compilati (Compila).
Yellow: Runner is installed, but an update is available. ||| Giallo: il runner è installato, ma è disponibile un aggiornamento.
Black: Runner is not built yet. ||| Nero: il runner non è ancora compilato.
Black: Runner is not installed yet. ||| Nero: il runner non è ancora installato.
# ---- home
Welcome to Americas Launcher ||| Benvenuto in Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installa un runner, scegli le impostazioni e avvia la tua copia del gioco. Il launcher è gratuito e lo sarà sempre.
Quick Play ||| Avvio rapido
Start setup ||| Avvia configurazione
Check Update ||| Verifica aggiornamenti
Build ||| Compila
Play ||| Gioca
Update ||| Aggiorna
Quick Play settings ||| Impostazioni di avvio rapido
Change Settings ||| Modifica impostazioni
New Setup ||| Nuova configurazione
Delete Setup ||| Elimina configurazione
Planned / Future Updates ||| Aggiornamenti previsti / futuri
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Nel tempo verranno aggiunte altre lingue al launcher (sono già disponibili inglese, russo, spagnolo, francese, turco, polacco, portoghese e cinese semplificato).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Verrà aggiunto il runner Kelvaroq. È ancora in fase di sviluppo e sarà aggiunto non appena verrà pubblicato.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Gli aggiornamenti dei runner saranno supportati e il launcher sarà mantenuto aggiornato di conseguenza.
Release Notes ||| Note di rilascio
Record run ||| Registra prova
Frame count ||| Fotogrammi
Slowest {0} · FPS ||| {0} più lento · FPS
Measure performance ||| Misura prestazioni
Use the same route and settings. FPS is based on PresentMon intervals. ||| Usa lo stesso percorso e le stesse impostazioni. Gli FPS si basano sugli intervalli di PresentMon.
Import CSV ||| Importa CSV
Copy report ||| Copia rapporto
Export JSON ||| Esporta JSON
Clear results ||| Cancella risultati
Average FPS ||| FPS medi
Duration (s) ||| Durata (s)
Swap chains ||| Catene di scambio
Start a game or import a PresentMon CSV. ||| Avvia un gioco o importa un CSV di PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Eseguire questa console PresentMon? La cattura inizia dopo 5 secondi.
Reports include measurements only. ||| I rapporti includono solo le misurazioni.
Capture failed. Check the game and PresentMon. ||| Cattura non riuscita. Controlla il gioco e PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Scegli un CSV di un singolo processo con MsBetweenPresents.
Report copied. ||| Rapporto copiato.
Copy or save log ||| Copia o salva il registro
Copy log ||| Copia registro
Save log ||| Salva registro
Log copied. ||| Registro copiato.
Common paths are hidden. Remove any remaining personal details before sharing. ||| I percorsi comuni sono nascosti. Rimuovi eventuali altri dati personali prima di condividere.
Apply ||| Applica
Vodka in Larp Based ||| Vodka in Larp Based
Gimzzy in Larp Based ||| Gimzzy in Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Per avviare il gioco non servono tutti i componenti di runtime. Scarica solo quelli necessari.
Buy me a coffee ||| Offrimi un caffè
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verifica aggiornamenti, Compila, poi Gioca.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configura una sola volta: scegli un runner e le relative impostazioni. Poi basta verificare gli aggiornamenti, compilare e giocare.
Darner has nothing to build: Update downloads darner.exe. ||| Darner non richiede compilazione: Aggiorna scarica darner.exe.
Setup saved. Press Check Update. ||| Configurazione salvata. Premi Verifica aggiornamenti.
Checking... ||| Verifica in corso...
darner.exe is not downloaded yet. Press Update. ||| darner.exe non è ancora stato scaricato. Premi Aggiorna.
A new release is available ({0}). Press Update. ||| È disponibile una nuova versione ({0}). Premi Aggiorna.
A new release is available. Press Update. ||| È disponibile una nuova versione. Premi Aggiorna.
Up to date. ||| Aggiornato.
Not installed yet. Press Update to download it, then Build. ||| Non ancora installato. Premi Aggiorna per scaricarlo, poi Compila.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Questo runner personalizzato non ha ancora un URL GitHub. Usa l'ingranaggio > Modifica impostazioni.
Could not read the latest release. ||| Impossibile leggere l'ultima versione.
Could not check (offline or git missing). ||| Verifica non riuscita (offline o git mancante).
Could not check: {0} ||| Verifica non riuscita: {0}
Rename runner ||| Rinomina runner
Name for this Custom Runner: ||| Nome di questo runner personalizzato:
OK ||| OK
Cancel ||| Annulla
Next ||| Avanti
1. Choose the runner for Quick Play: ||| 1. Scegli il runner per l'avvio rapido:
Darner: DLSS settings ||| Darner: impostazioni DLSS
{0}: Custom Runner settings ||| {0}: impostazioni del runner personalizzato
{0}: Recommended settings & Launch options ||| {0}: impostazioni consigliate e opzioni di avvio
Save and finish setup ||| Salva e termina configurazione
Save and close ||| Salva e chiudi
New Custom Runner ||| Nuovo runner personalizzato
{0}: settings ||| {0}: impostazioni
Add runner ||| Aggiungi runner
Enter the GitHub URL of this Custom Runner first. ||| Inserisci prima l'URL GitHub di questo runner personalizzato.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Eliminare la configurazione di avvio rapido? I runner installati e le relative impostazioni saranno conservati.
Start a new setup? It replaces the current one. ||| Avviare una nuova configurazione? Sostituirà quella attuale.
# ---- nvidia page
  by TrustNo1-Coder |||   di TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Precedentemente Nvidia - VIctory: ora si chiama Darner, ma funziona allo stesso modo. Ottimale con Nvidia. Installa scarica l'ultimo darner.exe dalle versioni di Darner su git.gtahub.st; Gioca con Framegen lo avvia e mostra il registro qui sotto.
1. Get the runner ||| 1. Scarica il runner
Install ▾ ||| Installa ▾
Install last ||| Installa ultima versione
Install old ||| Installa versione precedente
Downloads the newest darner.exe. ||| Scarica l'ultimo darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Installa ultima versione scarica l'ultimo darner.exe. Installa versione precedente consente di scegliere una versione meno recente. Entrambe chiedono dove salvarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Scegli una versione precedente di darner.exe se quella più recente non funziona.
Install an older version ||| Installa una versione precedente
Choose a release of darner.exe to download: ||| Scegli una versione di darner.exe da scaricare:
Loading releases... ||| Caricamento versioni...
Could not load the releases: {0} ||| Impossibile caricare le versioni: {0}
No releases with a darner.exe were found. ||| Nessuna versione contenente darner.exe trovata.
{0}  (installed) ||| {0}  (installata)
Install old ||| Installa versione precedente
Check for updates ||| Verifica aggiornamenti
Checks whether the runner has a newer release. ||| Verifica se è disponibile una versione più recente del runner.
2. Play ||| 2. Gioca
Play with Framegen ||| Gioca con Framegen
Starts the downloaded darner.exe. ||| Avvia il darner.exe scaricato.
Stop ||| Arresta
3. DLSS settings ||| 3. Impostazioni DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Le stesse impostazioni del menu F1 del gioco, salvate in darner-settings.txt (vengono modificate solo queste; il resto del file rimane invariato). Si applicano al prossimo avvio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Per modificare queste impostazioni, installa il runner Darner e avvia il gioco una volta. Il file delle impostazioni viene creato automaticamente all'avvio.
FRAME GENERATION ||| GENERAZIONE FOTOGRAMMI
FRAME GEN TYPE ||| TIPO DI GENERAZIONE FOTOGRAMMI
FRAME RATE CAP ||| LIMITE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMMAGINE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMMAGINE SERIES S (imposta la modalità DLSS)
DLSS MODEL ||| MODELLO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Una mod esterna a questo progetto: generazione fotogrammi DLSS su schede RTX 20 e 30.
FPS at the top ||| FPS in alto
Shows the frame rate at the top of the picture. ||| Mostra gli FPS nella parte superiore dell'immagine.
Stats panel (F3) ||| Pannello statistiche (F3)
The stats panel in the game. ||| Il pannello delle statistiche nel gioco.
Fullscreen (no border) ||| Schermo intero (senza bordi)
Mouse capture ||| Cattura del mouse
Mouse and keyboard ||| Mouse e tastiera
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Consente di giocare con mouse e tastiera (F1 > KEY BINDINGS nel gioco per modificare i tasti).
Keybinds ||| Assegnazione tasti
Preload shaders (next start only) ||| Precarica shader (solo al prossimo avvio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Compila tutti gli shader prima dell'avvio del gioco: può richiedere molto tempo. Viene eseguito una sola volta, al prossimo avvio con Framegen.
Other settings ||| Altre impostazioni
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Le altre opzioni del menu F1 del gioco: regolazioni grafiche, comandi e opzioni prestazionali. Si salvano con lo stesso pulsante Salva.
Save settings ||| Salva impostazioni
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Suggerimento: una volta nel gioco, premi F1 per aprire il menu delle impostazioni del gioco (DLSS, generazione fotogrammi, limite FPS e altro).
Log ||| Registro
Installed: {0} (release {1}) ||| Installato: {0} (versione {1})
Installed: {0} ||| Installato: {0}
Not installed yet. Click Install. ||| Non ancora installato. Fai clic su Installa.
Downloading darner.exe... ||| Download di darner.exe...
Downloading darner.exe... {n0}% ||| Download di darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Download di darner.exe... {n0} MB
Install failed: {0} ||| Installazione non riuscita: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Ultima versione: {0}. La versione installata è sconosciuta: fai clic su Installa per aggiornare.
Up to date (release {0}). ||| Aggiornato (versione {0}).
An update is available ({0} -> {1}). Click Install to update. ||| È disponibile un aggiornamento ({0} -> {1}). Fai clic su Installa per aggiornare.
Could not check (offline?). ||| Verifica non riuscita (offline?).
Loaded from {0} ||| Caricato da {0}
Saved. Applies at the next start of darner.exe. ||| Salvato. Si applica al prossimo avvio di darner.exe.
Could not save: {0} ||| Impossibile salvare: {0}
Choose the folder with your game files and exe ||| Scegli la cartella contenente i file e l'eseguibile del gioco
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe deve essere scaricato nella cartella contenente i file e l'eseguibile del gioco (la cartella che contiene game_scarlett_master.exe).
Next, choose that folder. ||| Ora seleziona quella cartella.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Comandi predefiniti di mouse e tastiera (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Attiva "Mouse e tastiera" e salva. Nel gioco, premi F1 > Key bindings (mouse and keyboard) per modificare i tasti. Vengono salvati in bindings.ini in {0}.
Sensitivity ||| Sensibilità
Move up ||| Avanti
Move down ||| Indietro
Move left ||| Sposta a sinistra
Move right ||| Sposta a destra
Right trigger (RT) ||| Grilletto destro (RT)
Left trigger (LT) ||| Grilletto sinistro (LT)
Left bumper (LB) ||| Dorsale sinistro (LB)
Right bumper (RB) ||| Dorsale destro (RB)
Left stick click (LS) ||| Pressione stick sinistro (LS)
Right stick click (RS) ||| Pressione stick destro (RS)
Menu ||| Menu
View ||| Visualizza
D-pad up ||| Croce direzionale su
D-pad down ||| Croce direzionale giù
D-pad left ||| Croce direzionale sinistra
D-pad right ||| Croce direzionale destra
# ---- port status
Data is fetched live from  ||| I dati vengono recuperati in tempo reale da 
Loading... ||| Caricamento...
Refresh ||| Aggiorna
Overall progress · closest effort to playable ||| Avanzamento complessivo · progetto più vicino alla giocabilità
Top 3 avg: --% ||| Media primi 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media primi 3: {0}% · Raggiunto: {1}
Story progress ||| Avanzamento storia
Rendering ||| Rendering
Performance ||| Prestazioni
Stability ||| Stabilità
What changed ||| Novità
Click any runner to open its GitHub repository in your browser. ||| Fai clic su un runner per aprire il relativo repository GitHub nel browser.
Open GitHub ↗ ||| Apri GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programma autonomo. Apre il relativo repository GitHub.
Report a test ||| Segnala un test
Failed to load: {0} ||| Caricamento non riuscito: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tutti i runner basati su Victory supportano questa pagina.
Save folder ||| Cartella salvataggi
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Individuata automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. L'ID del titolo varia da computer a computer, quindi il launcher lo individua automaticamente. La cartella non può essere modificata qui.
Open save folder ||| Apri cartella salvataggi
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nessuna cartella salvataggi. Installa il runner Darner e avvia il gioco una volta; la cartella viene creata automaticamente.
Only works with the Darner based runner. ||| Funziona solo con il runner basato su Darner.
Mods folder ||| Cartella mod
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Il launcher la crea se non esiste. Il runner carica tutti i file .dll presenti al prossimo avvio. La cartella non può essere modificata qui.
Open mods folder ||| Apri cartella mod
No mods are installed. ||| Nessuna mod installata.
Installed in the mods folder: {0} ||| Installati nella cartella mod: {0}
The mods folder could not be created: {0} ||| Impossibile creare la cartella mod: {0}
Open folder ||| Apri cartella
Could not open the folder: {0} ||| Impossibile aprire la cartella: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la cartella del gioco, il percorso dell'eseguibile, l'archiviazione e gli aggiornamenti del launcher.
Check for Updates ||| Verifica aggiornamenti
Auto Update: OFF ||| Aggiornamento automatico: OFF
Auto Update: ON ||| Aggiornamento automatico: ON
Discord RPC: OFF ||| Discord RPC: OFF
Discord RPC: ON ||| Discord RPC: ON
Show Build: OFF ||| Mostra build: OFF
Show Build: ON ||| Mostra build: ON
Current version ||| Versione attuale
Current version: v{0} ||| Versione attuale: v{0}
Update Now ||| Aggiorna ora
Game Folder ||| Cartella del gioco
Select Game Folder ||| Seleziona cartella del gioco
Game Executable ||| Eseguibile del gioco
Select Game Exe ||| Seleziona eseguibile del gioco
In Settings, select the folder containing your game files. ||| Nelle impostazioni, seleziona la cartella che contiene i file del gioco.
In Settings, select the game's .exe file inside the Game Folder. ||| Nelle impostazioni, seleziona il file .exe del gioco nella cartella del gioco.
Use the folder containing this .exe as your new Game Folder? ||| Usare la cartella che contiene questo file .exe come nuova cartella del gioco?
Open Settings ||| Apri impostazioni
Custom Runners ||| Runner personalizzati
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runner che hai aggiunto dall'elenco Avvia. Inserisci l'URL del repository GitHub senza .git alla fine. Esempio: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Nome e URL vengono cancellati. I file installati restano.
GitHub repository URL ||| URL del repository GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Esempio: https://github.com/Marvisak/VIctory (senza .git alla fine)
Progress and logs for {0} are on its page. ||| I progressi e i log di {0} sono nella sua pagina.
Recommended Settings & Launch Options ||| Impostazioni consigliate e opzioni di avvio
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Le impostazioni consigliate dal progetto di ciascun runner (scegli la GPU nella schermata Avvio) e i tuoi argomenti e variabili aggiuntivi. I tuoi hanno la precedenza.
Recommended settings ||| Impostazioni consigliate
Recommended settings: ON ||| Impostazioni consigliate: ON
Recommended settings: OFF ||| Impostazioni consigliate: OFF
Launch options ||| Opzioni di avvio
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGOMENTI AGGIUNTIVI
Added after the runner's own arguments, e.g. --console series-s ||| Aggiunti dopo gli argomenti del runner, ad es. --console series-s
ENVIRONMENT VARIABLES ||| VARIABILI D'AMBIENTE
Name ||| Nome
Value ||| Valore
Remove ||| Rimuovi
None yet. Add one, or paste a list of NAME=value lines. ||| Nessuna variabile. Aggiungine una o incolla un elenco di righe NAME=value.
+ Add ||| + Aggiungi
Add a variable ||| Aggiungi una variabile
Paste list ||| Incolla elenco
Add NAME=value lines from the clipboard ||| Aggiungi righe NAME=value dagli appunti
Copy list ||| Copia elenco
Copy these variables as NAME=value lines ||| Copia queste variabili come righe NAME=value
Remove all ||| Rimuovi tutte
Remove every variable for this runner ||| Rimuovi tutte le variabili di questo runner
Storage & Cache ||| Archiviazione e cache
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start rimuove le build e le cache predefinite. Conserva i salvataggi, le mod e le cartelle personalizzate.
Remove the builds and caches listed below? ||| Rimuovere le build e le cache elencate di seguito?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| I file in queste cartelle verranno eliminati, tranne data, saves e mods. I salvataggi esportati, le cartelle personalizzate e i file di gioco verranno conservati.
Cool Start (Reset) ||| Cool Start (Ripristino)
Review default builds and caches before deleting them ||| Controlla le build e le cache predefinite prima di eliminarle
Refresh Sizes ||| Aggiorna dimensioni
Custom Directories ||| Cartelle personalizzate
Runners Folder ||| Cartella runner
Browse... ||| Sfoglia...
Reset ||| Ripristina
Pipeline Cache ||| Cache pipeline
Pipeline / Shader Cache ||| Cache pipeline / shader
Delete Cache ||| Elimina cache
Installed Runners ||| Runner installati
Delete ||| Elimina
Review Before Build: OFF ||| Revisione prima della compilazione: OFF
Review Before Build: ON ||| Revisione prima della compilazione: ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Installa / Aggiorna in Aggiorna sorgenti (scarica il runner con git, senza compilare o eseguire nulla) e Compila (compila i sorgenti scaricati senza aggiornarli), per consentire la revisione del nuovo codice prima della compilazione.
Select Custom Runners Directory ||| Seleziona cartella dei runner personalizzati
Select Custom Pipeline / Shader Cache Directory ||| Seleziona cartella personalizzata della cache pipeline / shader
Select the game folder ||| Seleziona la cartella del gioco
Select the game exe (game_scarlett_master.exe) ||| Seleziona l'eseguibile del gioco (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Le impostazioni consigliate sono disattivate per Darner (il runner gestisce le proprie impostazioni).
GPU is set to Off — recommended settings are disabled. ||| GPU impostata su Off — impostazioni consigliate disattivate.
This runner has no recommended settings. ||| Questo runner non ha impostazioni consigliate.
Arguments: {0} ||| Argomenti: {0}
Environment variables: none. ||| Variabili d'ambiente: nessuna.
Environment variables: ||| Variabili d'ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Nessun runner installato. Installane uno dalla pagina Avvio.
Nothing to paste: copy lines like NAME=value first. ||| Nulla da incollare: copia prima righe come NAME=value.
Nothing to copy yet. ||| Nulla da copiare.
Copied {n0} variable(s) to the clipboard. ||| Copiate {n0} variabili negli appunti.
Could not copy: {0} ||| Impossibile copiare: {0}
Not saved: {0} ||| Non salvato: {0}
Saved. No launch options. It starts normally. ||| Salvato. Nessuna opzione di avvio. Avvio normale.
No launch options. It starts normally. ||| Nessuna opzione di avvio. Avvio normale.
Saved. {n0} variable(s), arguments: {1}. ||| Salvato. {n0} variabili, argomenti: {1}.
Saved. {n0} variable(s). ||| Salvato. {n0} variabili.
{n0} variable(s), arguments: {1}. ||| {n0} variabili, argomenti: {1}.
{n0} variable(s). ||| {n0} variabili.
Add a name. ||| Aggiungi un nome.
A name cannot contain =. ||| Un nome non può contenere =.
This name is already in a row above. ||| Questo nome è già presente in una riga precedente.
# ---- launcher update
Checking for updates... ||| Ricerca aggiornamenti...
No releases published yet (current: v{0}). ||| Nessuna versione ancora pubblicata (attuale: v{0}).
Update available: {0} (current: v{1}). ||| Aggiornamento disponibile: {0} (attuale: v{1}).
You are up to date (v{0}). ||| Il launcher è aggiornato (v{0}).
Latest release: {0} (current: v{1}). ||| Ultima versione: {0} (attuale: v{1}).
Could not check for updates: {0} ||| Impossibile verificare gli aggiornamenti: {0}
Update failed: {0} ||| Aggiornamento non riuscito: {0}
Update {0} found, but its download is not ready yet. ||| Aggiornamento {0} trovato, ma il download non è ancora disponibile.
Updating to {0}... the launcher restarts by itself. ||| Aggiornamento a {0}... il launcher si riavvia automaticamente.
Updating to {0}: {1} ||| Aggiornamento a {0}: {1}
Auto Update failed: {0} ||| Aggiornamento automatico non riuscito: {0}
Downloading update... ||| Download aggiornamento...
Extracting update... ||| Estrazione aggiornamento...
Restarting launcher... ||| Riavvio del launcher...
Downloading update... {0}% ||| Download aggiornamento... {0}%
Checking the download... ||| Verifica del download...
Installing update... ||| Installazione aggiornamento...
# ---- dialogs
Error ||| Errore
Cool Start (Clean Reset) ||| Cool Start (Ripristino completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminerà tutti i runner installati (Victory / XCL), la cache pipeline/shader e ripristinerà i file locali di Americas Launcher.
Are you sure you want to start fresh? ||| Vuoi davvero ricominciare da zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completato. Tutti i runner e i file locali sono stati ripristinati.
Cool Start failed: {0} ||| Cool Start non riuscito: {0}
Remove all {n0} environment variable(s) for {1}? ||| Rimuovere tutte le {n0} variabili d'ambiente di {1}?
Remove all variables ||| Rimuovi tutte le variabili
Failed to delete pipeline cache: {0} ||| Impossibile eliminare la cache pipeline: {0}
Failed to delete {0}: {1} ||| Impossibile eliminare {0}: {1}
No GitHub URL is set for this runner yet. ||| Nessun URL GitHub impostato per questo runner.
Could not open browser: {0} ||| Impossibile aprire il browser: {0}
Before you launch ||| Prima di avviare
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| Nessun selettore di file trovato. Installa zenity o kdialog, oppure digita il percorso nella casella e premi Invio.
The game folder does not exist: {0} ||| La cartella del gioco non esiste: {0}
The game exe does not exist: {0} ||| L'eseguibile del gioco non esiste: {0}
Local folder... ||| Cartella locale...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| Usa una cartella sorgente locale invece di un URL GitHub: nulla viene scaricato, aggiornato o controllato.
Show Pre-launch Tips: ON ||| Mostra consigli prima dell'avvio: SÌ
Show Pre-launch Tips: OFF ||| Mostra consigli prima dell'avvio: NO
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Mostra i consigli prima che il gioco inizi. Disattiva per saltare quella finestra; puoi riattivarla qui in qualsiasi momento.
Don't show this again ||| Non mostrare più
Before the game starts: ||| Prima dell'avvio del gioco:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'opzione Pipeline non esiste più. Il gioco popola la cache mentre giochi. Al secondo o terzo avvio le pipeline saranno compilate.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'opzione Xbox Series S / X non funziona con alcuni runner. In caso di schermata nera o arresto anomalo, prova l'altra versione di Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Si consiglia di utilizzare le impostazioni consigliate di ciascun runner. Puoi consultarle e scoprirne la funzione nelle Impostazioni.
What limits FPS (F2) ||| Cosa limita gli FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una riga in alto indica cosa limita gli FPS (scheda grafica, CPU, shader ancora in compilazione) e cosa può aiutare. F2 la attiva o disattiva durante il gioco.
Controls ||| Comandi
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicazioni del controller, o della tastiera quando mouse e tastiera sono attivi. Gamepad, DualSense: solo controller. Keyboard: il gioco rileva sempre tastiera e mouse.
Vehicle auto-center ||| Ricentraggio automatico nei veicoli
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| On: il gioco riporta la telecamera dietro il veicolo che guidi. Off: la telecamera rimane nella posizione scelta.
English keyboard ||| Tastiera inglese
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| On: nella finestra del gioco viene utilizzato il layout di tastiera inglese, per evitare che un altro metodo di input intercetti i tasti.
GPU (part of its name) ||| GPU (parte del nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Scheda grafica utilizzata dal gioco su un PC con più GPU. Auto lascia scegliere Windows e il gioco.
Frame gen paused in movies ||| Generazione fotogrammi in pausa nei filmati
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| On: la generazione fotogrammi viene sospesa durante i filmati. Nel mondo di gioco viene elaborato un filmato quasi a ogni fotogramma, quindi On potrebbe lasciare la generazione sempre disattivata.
Force 3x on RTX 40 (mod) ||| Forza 3x su RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generazione fotogrammi DLSS 3x tramite MFG Unlocker (una mod). Le RTX 40 non hanno flip metering: la cadenza è meno uniforme rispetto a 2x. Se la scheda ne produce meno, rimane 2x. Si applica al prossimo avvio.
Light estimate ||| Stima illuminazione
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Illuminazione approssimata delle zone normalmente illuminate dal ray tracing del gioco, senza utilizzarlo. Valori più alti schiariscono le ombre. Off: nessuna stima, quindi stanze e ombre più scure.
Gray shadow lift ||| Schiarimento grigio delle ombre
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Schiarisce i pixel scuri della scena prima dell'interfaccia. 0% disattiva, 100% applica lo schiarimento massimo. Si applica in tempo reale e si salva senza riavvio.
Neutral probe light ||| Illuminazione neutra delle sonde
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| On: luce grigia neutra dove manca la stima dell'illuminazione, al posto di una dominante cromatica. Nessun effetto con ray tracing attivo o stima disattivata.
Reflection estimate ||| Stima riflessi
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| On: i riflessi utilizzano un'approssimazione di ciò che dovrebbero mostrare, anziché il cielo. Può produrre colori insoliti: disattiva se i riflessi non sono corretti.
Fog cap ||| Limite luminosità nebbia
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Luminosità massima di nebbia e foschia. Valori inferiori evitano che la nebbia sia troppo luminosa. None: come generata dal gioco.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Ray tracing del gioco: illuminazione, ombre e riflessi. Qualità migliore, ma prestazioni inferiori e maggiore uso di memoria video. Off: sostituito dalla stima dell'illuminazione.
Water light ||| Illuminazione acqua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| On: l'acqua riceve l'illuminazione in base alla propria profondità. Off: acqua più scura e blu, prestazioni leggermente migliori.
Face relocation and heat haze ||| Riposizionamento volti e distorsione termica
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: vengono saltate due fasi del gioco, il riposizionamento dei volti e la distorsione termica. Più veloce; su alcune schede causavano artefatti. Run: il gioco esegue entrambe.
Repainted textures ||| Texture ridisegnate
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Frequenza di controllo delle texture che il gioco ridisegna senza segnalarlo. Controlli più frequenti mostrano prima le modifiche, ma richiedono più tempo. Off: controlli normali.
Early depth test ||| Test di profondità anticipato
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| On: i pixel nascosti dietro altri vengono scartati prima di essere colorati, come su console. Più veloce. Off solo per test.
Skip big copy-backs ||| Salta copie di ritorno di grandi dimensioni
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| On: i dati scritti dagli shader nei buffer di grandi dimensioni restano sulla GPU, senza essere ricopiati sul PC a ogni fotogramma. Più veloce. Off solo per verificare parti mancanti dell'immagine.
Soft views (no cut freezes) ||| Viste software (senza blocchi nei cambi scena)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| On: la memoria mappata due volte dal gioco viene mantenuta come copie, anziché come viste di Windows, che causavano blocchi nei cambi scena.
Texture no wait ||| Texture senza attesa
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| On: una texture ancora in caricamento viene mostrata con i dati disponibili, senza attendere. Meno blocchi, ma texture temporaneamente sfocate.
Relay (speed, triangles) ||| Relay (velocità, triangoli)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Invia il rendering del gioco alla GPU da un thread del runner. Livelli più alti sono più veloci, ma possono mostrare triangoli difettosi su alcuni PC: riduci il livello se accade.
Card steps ||| Operazioni sulla GPU
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Le operazioni che attendevano la GPU sulla CPU vengono eseguite in ordine sulla GPU. Livelli più alti sono più veloci: riducili in caso di artefatti.
Constants after placed copies ||| Costanti dopo copie posizionate
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| On: un riempimento che legge i dati appena scritti da una copia li recupera dalla GPU senza attendere. Più veloce su alcuni PC.
Narrow GPU barriers ||| Barriere GPU mirate
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| On: le attese tra operazioni GPU riguardano solo le risorse utilizzate, non tutte. Può essere più veloce. Sperimentale: disattiva in caso di artefatti.
Indirect batch ||| Batch indiretto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Le operazioni di disegno calcolate dalla GPU vengono inviate in batch. Livelli più alti raggruppano più operazioni: più veloce. Riduci il livello se scompaiono parti dell'immagine.
Card compares from (KB) ||| Confronti su GPU da (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Dimensione minima del buffer di gioco controllato per modifiche sulla GPU anziché sulla CPU. Con 64 vengono controllati più buffer: meno tempo CPU, più memoria GPU.
Constants heap in place ||| Heap delle costanti in loco
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| On: il piccolo heap grafico del gioco risiede direttamente nella memoria GPU, senza copie. Sperimentale: disattiva in caso di artefatti.
Thin lists ||| Liste leggere
Video memory limit ||| Limite memoria video
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria video utilizzata dal gioco, lasciando spazio ad altri programmi. Valore in MB, minimo 2048. Vuoto: budget di Windows.
Clear shader cache ||| Svuota cache shader
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| On: elimina gli shader tradotti all'avvio, affinché vengano ricompilati. Usa questa opzione se un aggiornamento causa artefatti.
Preload shaders ||| Precarica shader
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| On: compila tutti gli shader prima dell'avvio del gioco. Meno scatti in seguito, ma una lunga attesa iniziale.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| On: le chiamate di disegno del gioco vengono registrate sui thread del runner. Di solito più veloce. La generazione fotogrammi richiede questa opzione o l'invio asincrono.
Join parts ||| Unisci parti
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Numero di parti del lavoro del gioco inviate alla GPU come una sola. Con 8 vengono inviati meno blocchi, più grandi: meno tempo CPU.
Async submit (frame gen without thin) ||| Invio asincrono (generazione fotogrammi senza liste leggere)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| On: il lavoro destinato alla GPU viene inviato in ordine da un thread del runner. Consente la generazione fotogrammi con le liste leggere disattivate.
Controls and display ||| Comandi e schermo
Frame generation ||| Generazione fotogrammi
Performance (advanced) ||| Prestazioni (avanzate)
Picture ||| Immagine
Hardware ray tracing ||| Ray tracing hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| I raggi del gioco vengono elaborati dai core ray tracing della GPU. Sperimentale: sostituisce il ray tracing sopra indicato, non si usa insieme a esso. Gli shader ray tracing vengono tradotti nuovamente.
More options ||| Altre opzioni
Delete darner.exe in folder ||| Elimina darner.exe dalla cartella
Deletes the darner.exe in the folder you chose. ||| Elimina darner.exe dalla cartella selezionata.
Stop the game before deleting darner.exe. ||| Arresta il gioco prima di eliminare darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Nessun darner.exe da eliminare. Installa prima il runner.
Could not delete darner.exe: {0} ||| Impossibile eliminare darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizzato 1
2. Custom Runner 2 ||| 2. Runner personalizzato 2
3. Custom Runner 3 ||| 3. Runner personalizzato 3
1. Get FoxHound ||| 1. Scarica FoxHound
1080p to 1440p ||| Da 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Bilanciato)
1280x720 (Quality) ||| 1280x720 (Qualità)
2. Game Settings ||| 2. Impostazioni gioco
3. Settings ||| 3. Impostazioni
30 (the game) ||| 30 (del gioco)
640x360 (Ultra Performance, fastest) ||| 640x360 (Prestazioni ultra, più veloce)
6x (most) ||| 6x (massimo)
960x540 (Performance) ||| 960x540 (Prestazioni)
Auto ||| Automatico
Auto (by mode) ||| Automatico (in base alla modalità)
Balanced ||| Bilanciato
DARK AREAS (number, e.g. 0.8) ||| ZONE SCURE (numero, ad es. 0.8)
DISPLAY ||| SCHERMO
DLAA (native) ||| DLAA (nativo)
Default ||| Predefinito
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Scarica foxhound-windows-x64.zip dall'ultima versione e lo estrae.
FRAME RATE ||| FREQUENZA FOTOGRAMMI
FSR 3 (older cards) ||| FSR 3 (schede meno recenti)
Full (default) ||| Completa (predefinita)
GAME EXE (game_scarlett_master.exe) ||| ESEGUIBILE GIOCO (game_scarlett_master.exe)
Half ||| Metà
High ||| Alta
Install ||| Installa
LOG (e.g. warn) ||| REGISTRO (ad es. warn)
Launch Game ||| Avvia gioco
Low ||| Bassa
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Richiede un riavvio. Le schermate di caricamento e la grafica dei menu rimangono a piena risoluzione con qualsiasi impostazione.
None ||| Nessuno
Off ||| Disattivato
Open FoxHound ||| Apri FoxHound
PROCESS PRIORITY ||| PRIORITÀ PROCESSO
PROFILE ||| PROFILO
Quality ||| Qualità
RESOLUTION ||| RISOLUZIONE
Releases page ||| Pagina delle versioni
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funziona autonomamente. Installa scarica lo ZIP di FoxHound e lo estrae; Avvia gioco avvia Foxhound.exe, che dispone di una propria finestra delle impostazioni (premi F1 nel gioco per le relative impostazioni).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARTELLA STREAMLINE (per DLSS; bin\x64 dell'SDK Streamline di NVIDIA)
Series S (faster) ||| Series S (più veloce)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Avvia Foxhound.exe. Le relative impostazioni (risoluzione, DLSS, cartelle...) sono nella sua finestra.
TEXTURE LOADING ||| CARICAMENTO TEXTURE
TEXTURE QUALITY (lower uses less video memory) ||| QUALITÀ TEXTURE (valori inferiori usano meno memoria video)
Ultra Performance ||| Prestazioni ultra
VRAM LIMIT (GB, or auto) ||| LIMITE VRAM (GB, o auto)
WATER (value from launcher.ini) ||| ACQUA (valore da launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Scritto così com'è. Usa il valore già presente in launcher.ini.
Americas Launcher crashed ||| Americas Launcher si è arrestato in modo anomalo
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Attiva "Mouse e tastiera" e salva. Nel gioco, premi F1 > Key bindings (mouse and keyboard) per modificare i tasti.
Could not save: ||| Impossibile salvare:
Downloading FoxHound... ||| Download di FoxHound...
Game exe (game_scarlett_master.exe) ||| Eseguibile gioco (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Avvia prima Foxhound.exe una volta: verrà creato il file delle impostazioni.
Saved. FoxHound uses them the next time it starts. ||| Salvato. FoxHound utilizzerà le impostazioni al prossimo avvio.
Streamline folder (bin\x64) ||| Cartella Streamline (bin\x64)
Unpacking... ||| Estrazione...
The mods folder could not be created: ||| Impossibile creare la cartella mod:
Could not check: ||| Verifica non riuscita:
Custom Runner ||| Runner personalizzato
Auto Update failed: ||| Aggiornamento automatico non riuscito:
Could not check for updates: ||| Impossibile verificare gli aggiornamenti:
Failed to load: ||| Caricamento non riuscito:
Install failed:  ||| Installazione non riuscita: 
Loaded from ||| Caricato da
Update failed: ||| Aggiornamento non riuscito:
Custom Runner 1 ||| Runner personalizzato 1
Custom Runner 2 ||| Runner personalizzato 2
Custom Runner 3 ||| Runner personalizzato 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Precompilato: Installa ultima versione o Installa versione precedente scarica leila.exe. Non viene compilato nulla.
Could not load the FoxHound releases: {0} ||| Impossibile caricare le versioni di FoxHound: {0}
(experimental) ||| (sperimentale)
(installed) ||| (installata)
No releases with a foxhound zip were found. ||| Nessuna versione contenente uno ZIP di FoxHound trovata.
Choose a FoxHound release to download: ||| Scegli una versione di FoxHound da scaricare:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| Installa ultima versione scarica l'ultima versione stabile di FoxHound. Installa versione precedente consente di scegliere qualsiasi versione, incluse quelle sperimentali.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Scarica l'ultimo foxhound-windows-x64.zip stabile. Le versioni sperimentali non vengono utilizzate.
Pick any FoxHound release, including experimental ones. ||| Scegli qualsiasi versione di FoxHound, incluse quelle sperimentali.
Darner Save ||| Salvataggi Darner
VIctory Based Runners Save ||| Salvataggi runner basati su VIctory
Darner Mods ||| Mod Darner
VIctory Based Runners Mods ||| Mod runner basati su VIctory
Works with the Victory based runners. ||| Funziona con i runner basati su Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nessuna cartella salvataggi. Avvia un runner basato su Victory una volta; la cartella viene creata automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Individuata automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. L'ID del titolo varia da computer a computer, quindi il launcher lo individua automaticamente. La cartella non può essere modificata qui.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Il launcher la crea se non esiste. La cartella non può essere modificata qui.
Recommended Runners for now ||| Runner consigliati per ora
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Installazione mod
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Controlla aggiornamenti
Delete ||| Elimina
Clear all mods ||| Rimuovi tutte le mod
Darner Mods Folder ||| Cartella mod di Darner
VIctory Based Runners Mods Folder ||| Cartella mod dei runner basati su VIctory
Not installed for any runner. ||| Non installato per nessun runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Avviso: le mod elencate qui sono di responsabilità dei loro autori. Controlla tu stesso la pagina GitHub e assicurati di fidarti di una mod prima di installarla o aggiornarla. Questo launcher non ne verifica la sicurezza.
Working... ||| In corso...
Check manually added exe ||| Controlla l'exe aggiunto manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Scegli un darner.exe che hai inserito tu. Viene considerato scaricato; la sua versione è mostrata come sconosciuta.
Delete everything about darner ||| Elimina tutto ciò che riguarda Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Elimina darner.exe e la cartella darner in %LOCALAPPDATA% (impostazioni, cache, file NVIDIA, salvataggi).
Stop the game before deleting darner. ||| Chiudi il gioco prima di eliminare darner.
There is nothing to delete yet. Install the runner first. ||| Non c'è ancora nulla da eliminare. Installa prima il runner.
Wait until darner has finished. ||| Attendi che darner finisca.
Choose the darner.exe you added yourself ||| Scegli il darner.exe che hai aggiunto tu
The file must be darner.exe. ||| Il file deve essere darner.exe.
Checking darner.exe against all releases... ||| Controllo di darner.exe con tutte le versioni...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe è impostato. Nota: game_scarlett_master.exe non è stato trovato in quella cartella; darner deve trovarsi nella cartella del gioco.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Attivo
On + Boost ||| Attivo + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| INGRESSO SERIES X (imposta la modalità DLSS)
SERIES S INPUT (sets the DLSS mode) ||| INGRESSO SERIES S (imposta la modalità DLSS)
SERIES X OUTPUT ||| USCITA SERIES X
SERIES S OUTPUT ||| USCITA SERIES S
Off (no DLSS) ||| Disattivato (senza DLSS)
Off (no DLSS): 1280x720 ||| Disattivato (senza DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (non supportato su Series S)
Quality: 1280x720 ||| Qualità: 1280x720
Balanced: 1113x626 ||| Bilanciato: 1113x626
Performance: 960x540 ||| Prestazioni: 960x540
Ultra Performance: 640x360 ||| Ultra prestazioni: 640x360
1920x1080 (the game's) ||| 1920x1080 (quella del gioco)
2560x1440 (experimental) ||| 2560x1440 (sperimentale)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (sperimentale, le schede da 8 GB potrebbero esaurire la memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Richiede DLSS attivo o FSR 4 come tipo di generazione fotogrammi.
Get NVIDIA DLSS files ||| Scarica i file NVIDIA DLSS
Get AMD FSR files ||| Scarica i file AMD FSR
Open darner-settings.txt ||| Apri darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Precarica gli shader una sola volta, solo per questo avvio, poi avvia il gioco.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Download: ogni pulsante apre una finestra che esegue il comando di Darner (darner get-dlss o darner get-fsr) e resta aperta finché non la chiudi.
Pipeline / shared cache for Darner ||| Cache pipeline / condivisa per Darner
Storage & Cache ||| Archiviazione e cache
Auto Save ||| Salvataggio automatico
Re-Save ||| Ripristina salvataggio
Darner Save folder ||| Cartella salvataggi di Darner
VIctory Based Runners Save folder ||| Cartella salvataggi dei runner basati su VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Salvataggi dalla cartella saves del repository GitHub. Installa mette il salvataggio scelto in Darner, nei runner basati su VIctory o in entrambi.
Controls and display ||| Comandi e schermo
Performance (advanced) ||| Prestazioni (avanzate)
FPS and stats position ||| Posizione di FPS e statistiche
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| L'angolo in cui si trovano la riga degli FPS e il pannello statistiche. Scegline uno che non copra gli indicatori del gioco, come la salute (in alto a sinistra) o soldi e munizioni (in alto a destra).
Top left ||| In alto a sinistra
Top right ||| In alto a destra
Bottom left ||| In basso a sinistra
Bottom right ||| In basso a destra
Stats panel transparency ||| Trasparenza del pannello statistiche
How see-through the stats panel is. ||| Quanto è trasparente il pannello statistiche.
HDR (turn on Windows HDR first) ||| HDR (attiva prima l'HDR di Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Attivo: il gioco visualizza HDR in base alla luminosità dello schermo. Disattivo: SDR, come prima.
Map key speed ||| Velocità tasti nella mappa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quanto i tasti spingono lo stick nella mappa e nei menu, così WASD sposta la selezione più lentamente. 1 è la velocità piena del gioco. I tasti a piedi non cambiano.
0.5 (default) ||| 0,5 (predefinito)
1 (full) ||| 1 (piena)
Skip intro videos ||| Salta i video introduttivi
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Attivo: salta loghi e video introduttivi all'avvio. I video durante il gioco vengono comunque riprodotti.
Sharpen amount ||| Quantità di nitidezza
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Rende più nitida l'immagine prodotta da DLSS prima di disegnare l'interfaccia. Valori più alti = più nitido. Solo con DLSS attivo.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segue i contorni. CAS rende nitide anche le texture fini. CAS funziona solo con immagini a colori a 8 bit; altrimenti NIS.
Texture LOD bias ||| Bias LOD delle texture
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un bias del livello di dettaglio delle texture aggiunto ai campionatori del gioco. OFF è il valore originale del gioco.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO MORBIDO
Card reads game memory ||| La scheda legge la memoria del gioco
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Attivo: la scheda legge parti della memoria del gioco dove si trovano, senza copiarle. Meno memoria del PC. Può essere più lento o non funzionare con tutte le schede. Disattivo: copie, come prima.
Off (copies) ||| Disattivato (copie)
Part ||| Parziale
Part and buffers ||| Parziale e buffer
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Installa worldsmith.dll in:
Choose at least one runner. ||| Scegli almeno un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| AVVISO: questo avviso vale per TUTTE le mod in questa lista. Le mod sono di responsabilità dei loro autori. Controlla tu stesso la pagina GitHub di ogni mod e assicurati di fidarti prima di installarla.
1. Get ReVIctory ||| 1. Ottieni ReVIctory
Launch ReVIctory ||| Avvia ReVIctory
Running... ||| In esecuzione...
Choose a ReVIctory release to download: ||| Scegli una versione di ReVIctory da scaricare:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install scarica victory.exe nella tua Cartella di gioco (in Impostazioni). Avvia gioco lo avvia; Ferma gioco lo ferma.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Imposta prima la Cartella di gioco in Impostazioni. victory.exe vi verrà scaricato.
Delete victory.exe in folder ||| Elimina victory.exe nella cartella
Delete everything about ReVIctory ||| Elimina tutto su ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| PROPORZIONI (immagine 1440p Series X)
1.5. Get Community Fix ||| 1.5. Scarica il Community Fix
3. Game settings ||| 3. Impostazioni di gioco
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Una patch/fix della community per larp.exe, ma non è obbligatoria. Quando aggiorni normalmente il runner, devi applicare di nuovo questa patch.
(Patch applied) ||| (Patch applicata)
(Not applied, but not required) ||| (Non applicata, ma non necessaria)
Install V ||| Installa V
Delete Community fix ||| Elimina Community Fix
Change game folder ||| Cambia cartella di gioco
Change folder ||| Cambia cartella
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Scegli la cartella di gioco. È anche la Game Folder nelle Impostazioni e game-dir.txt viene riscritto con essa.
Choose the game folder ||| Scegli la cartella di gioco
Choose a fix release (newest first): ||| Scegli una release della fix (prima le più recenti):
Choose a CNF release to download: ||| Scegli una release di CNF da scaricare:
Download the normal runner first: 1. Get the runner. ||| Scarica prima il runner normale: 1. Ottieni il runner.
Not applied yet. Click Install V. ||| Non ancora applicata. Clicca su Installa V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Ripristina il larp.exe normale (larp-original.exe). Funziona solo finché la fix è applicata.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Impossibile aprire le opzioni di avvio ({0}). Le modifiche non verranno salvate finché il launcher non viene riavviato.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Impossibile leggere le opzioni di avvio ({0}). Le modifiche non verranno salvate finché il launcher non viene riavviato.
Launch options could not be read ({0}). The file was kept as {1}. ||| Impossibile leggere le opzioni di avvio ({0}). Il file è stato conservato come {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Il file delle opzioni di avvio era danneggiato; è stato conservato come {0} e riscritto.
Unknown error ||| Errore sconosciuto
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Memoria
Tools ||| Strumenti
Keyboard ||| Tastiera
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (nativo)
Left out ||| Escluso
Run (slower, smears) ||| Esegui (più lento, sfocato)
Every frame ||| Ogni fotogramma
Every 4 frames ||| Ogni 4 fotogrammi
0% (off) ||| 0% (disattivato)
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
1 (off) ||| 1 (disattivato)
0 (off) ||| 0 (disattivato)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Salvato in {0}. FoxHound li legge all'avvio. Le chiavi che questa pagina non mostra vengono mantenute così come sono.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Nessuna impostazione di FoxHound per ora. Avvia Foxhound.exe una volta e scegli la sua cartella di gioco; poi queste impostazioni appariranno qui.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Il tuo salvataggio attuale è stato conservato in una cartella di backup chiamata saves.old, accanto alla cartella dei salvataggi, per: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Questo backup rimane invariato da ora in poi, qualunque sia il numero di installazioni. Per ripristinare il tuo salvataggio attuale, premi Re-Save.
VIctory Based Runners ||| Runner basati su VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Non c'è ancora alcun victory.exe da eliminare. Installa prima il runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} non si trova nella cartella di CNF. Reinstalla CNF.
Delete everything in the mods folder of {0}? ||| Eliminare tutto nella cartella mods di {0}?
Some files could not be deleted: ||| Alcuni file non sono stati eliminati:
Frame-rate cap ||| Limite di frequenza fotogrammi
Upscaler ||| Upscaler
Upscaler mode ||| Modalità upscaler
Upscaler sharpening ||| Nitidezza upscaler
Frame generator ||| Generatore di fotogrammi
Texture detail ||| Dettaglio texture
Render scale (title's) ||| Scala di rendering (del gioco)
Temporal anti-aliasing ||| Anti-aliasing temporale
Motion blur ||| Sfocatura di movimento
Motion blur limit ||| Limite della sfocatura di movimento
Motion blur scale ||| Scala della sfocatura di movimento
Gamma ||| Gamma
Sync interval ||| Intervallo di sincronizzazione
Desired frame rate ||| Frequenza fotogrammi desiderata
Sun shadow quality ||| Qualità delle ombre del sole
Global illumination quality ||| Qualità dell'illuminazione globale
Graphics quality preset ||| Preset di qualità grafica
Lighting quality ||| Qualità dell'illuminazione
Local shadow quality ||| Qualità delle ombre locali
Mirror quality ||| Qualità degli specchi
Particle quality ||| Qualità delle particelle
Reflection quality ||| Qualità dei riflessi
Subsurface scattering ||| Diffusione sottosuperficiale
Tessellation ||| Tassellazione
Texture quality ||| Qualità delle texture
Volumetrics quality ||| Qualità dei volumetrici
Water quality ||| Qualità dell'acqua
Asynchronous compute ||| Calcolo asincrono
Light through thin surfaces ||| Luce attraverso superfici sottili
Ray-tracing structure quality ||| Qualità delle strutture ray tracing
Damage models ||| Modelli di danno
Decal quality ||| Qualità dei decal
Decoration texture shift ||| Spostamento delle texture decorative
Deep surface quality ||| Qualità delle superfici profonde
Sun screen-space shadows ||| Ombre del sole nello spazio schermo
Fur display quality ||| Qualità di visualizzazione del pelo
Grass detail distance ||| Distanza dei dettagli dell'erba
Hair memory budget ||| Budget memoria dei capelli
Hair simulation quality ||| Qualità della simulazione dei capelli
Object detail distance ||| Distanza dei dettagli degli oggetti
Texture distance, all ||| Distanza delle texture, tutte
Texture distance, high mat ||| Distanza texture, materiali alti
Texture distance, medium mat ||| Distanza texture, materiali medi
Texture distance, low mat ||| Distanza texture, materiali bassi
Texture distance, buildings ||| Distanza texture, edifici
Texture distance, objects ||| Distanza texture, oggetti
Texture distance, HD models ||| Distanza texture, modelli HD
Texture distance, lone HD ||| Distanza texture, HD isolato
Texture distance, distant ||| Distanza texture, distante
Texture distance, far 1 ||| Distanza texture, lontano 1
Texture distance, far 2 ||| Distanza texture, lontano 2
Texture distance, far 3 ||| Distanza texture, lontano 3
Texture distance, far 4 ||| Distanza texture, lontano 4
Small object cull size ||| Dimensione di esclusione degli oggetti piccoli
Texture upgrades a frame ||| Miglioramenti texture per fotogramma
Texture streaming quality ||| Qualità dello streaming delle texture
Lens flare resolution shift ||| Spostamento risoluzione del lens flare
People texture limit ||| Limite texture delle persone
People props texture limit ||| Limite texture degli oggetti delle persone
Parallax occlusion quality ||| Qualità dell'occlusione di parallasse
Ray-traced sun shadows ||| Ombre del sole ray tracing
Ray-traced local shadows ||| Ombre locali ray tracing
Ray-traced distant lights ||| Luci distanti ray tracing
Ray-traced moving shadows ||| Ombre in movimento ray tracing
See-through shadow quality ||| Qualità delle ombre delle superfici trasparenti
Tinted see-through shadows ||| Ombre colorate delle superfici trasparenti
Grass shadows ||| Ombre dell'erba
Long shadows ||| Ombre lunghe
Particle shadows ||| Ombre delle particelle
Soft shadows ||| Ombre morbide
Sharpening strength (adv.) ||| Intensità della nitidezza (avanzato)
Screen-space samples ||| Campioni nello spazio schermo
Transfer queues ||| Code di trasferimento
Tree quality ||| Qualità degli alberi
Tree tessellation ||| Tassellazione degli alberi
Imposter quality ||| Qualità degli impostori
Vehicle detail bias ||| Bias dettaglio veicoli
Vehicle texture limit ||| Limite texture dei veicoli
High-detail vehicles ||| Veicoli ad alto dettaglio
Volumetric lighting quality ||| Qualità dell'illuminazione volumetrica
Volumetric full resolution ||| Volumetrici a risoluzione piena
Water lighting quality ||| Qualità dell'illuminazione dell'acqua
Water reflection width ||| Larghezza del riflesso dell'acqua
Water reflection height ||| Altezza del riflesso dell'acqua
Water screen-space reflection ||| Riflesso dell'acqua nello spazio schermo
Water simulation quality ||| Qualità della simulazione dell'acqua
Water wave simulation ||| Simulazione delle onde dell'acqua
Water tessellation ||| Tassellazione dell'acqua
Weapon texture limit ||| Limite texture delle armi
Height-map shadow quality ||| Qualità delle ombre a mappa di altezza
Map multisampling ||| Multicampionamento della mappa
Variable-rate shading ||| Shading a frequenza variabile
Time-of-day quality ||| Qualità del ciclo giorno/notte
Texture level bias ||| Bias del livello di texture
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Dimensione di output con cui il gioco esegue il rendering: la sua finestra, i suoi buffer posteriori e i target dimensionati sull'output (la dimensione di rendering ne fa parte). Ha effetto al prossimo avvio (il gioco crea la finestra e i buffer posteriori a questa dimensione una volta, all'avvio).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Fotogrammi al secondo che il gioco punta a raggiungere: l'intervallo tra i fotogrammi che richiede e il passo minimo del suo orologio di gioco. Ha effetto subito.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Ciò che esegue l'upscaling dell'immagine: NVIDIA DLSS o AMD FSR (FSR 4 sulle schede AMD che lo supportano, altrimenti FSR 3.1), al posto di quello del gioco, che esegue il rendering a due terzi della dimensione di output (disattivato). Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Dimensione di rendering durante l'upscaling DLSS o FSR, ogni lato come frazione dell'output: qualità 0,667, bilanciato 0,58, prestazioni 0,5, prestazioni ultra 0,333, arrotondata al multiplo di 16 pixel più vicino. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Nitidezza dell'immagine ingrandita: quella di FSR con FSR, quella di NVIDIA Image Scaling con DLSS, nessuna con l'upscaler del gioco. La nitidezza del gioco non viene mai applicata con un upscaler. Ha effetto subito.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Immagini generate tra i fotogrammi del gioco: una, due o tre per ciascuno (da 2x a 4x; FSR ne crea una). Richiede upscaling DLSS o FSR. Ha effetto subito.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Ciò che genera i fotogrammi tra quelli del gioco: la generazione di fotogrammi NVIDIA DLSS o quella di AMD FSR. Entrambe funzionano con entrambi gli upscaler. Ha effetto subito.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Il driver avvia il tick di gioco di ogni fotogramma il più tardi possibile per la scheda, così ciò che fa il pad si vede prima. Boost mantiene la scheda alla frequenza più alta. Schede NVIDIA. Ha effetto subito.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Texture in streaming uno o due livelli più grossolane di quanto richiesto dal gioco, a ogni distanza: ogni livello in meno riduce di circa tre quarti la memoria delle texture più vicine sulla scheda. Per una scheda la cui memoria si riempie (la riga VRAM del pannello, F9). Ha effetto subito.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| L'anti-aliasing temporale del gioco: 0 lo disattiva, sopra 0 lo attiva (1 è il valore predefinito del gioco). Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Sfocatura più lunga, il limite della lunghezza della sfocatura di movimento (il valore predefinito del gioco è 16). Ha effetto subito.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Intensità della sfocatura di movimento, un fattore sulla sua lunghezza (il valore predefinito del gioco è 1). Ha effetto subito.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| La frequenza di aggiornamento dello schermo definisce un fotogramma; imposta la frequenza dei fotogrammi solo quando il limite di frequenza è 0. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Qualità delle ombre del sole. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Qualità dell'illuminazione globale. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Numero di preset grafico del gioco; non è stato trovato alcun lettore. Ha effetto subito.
Quality of the lighting. Takes effect at once. ||| Qualità dell'illuminazione. Ha effetto subito.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualità dei riflessi speculari. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of particles. Takes effect at once. ||| Qualità delle particelle. Ha effetto subito.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualità dei riflessi. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Qualità della diffusione sottosuperficiale (pelle e simili). Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Tessellation level. Takes effect at once. ||| Livello di tassellazione. Ha effetto subito.
Texture quality; no reader of it was found. Takes effect at once. ||| Qualità delle texture; non è stato trovato alcun lettore. Ha effetto subito.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Qualità degli effetti volumetrici (nebbia, raggi di luce). Ha effetto subito.
Quality of water. Takes effect at once. ||| Qualità dell'acqua. Ha effetto subito.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Qualità della luce attraverso superfici sottili (foglie, stoffa). Ha effetto subito.
Quality of the ray-tracing structures. Takes effect at once. ||| Qualità delle strutture di ray tracing. Ha effetto subito.
Damage models of vehicles and objects. Takes effect at once. ||| Modelli di danno di veicoli e oggetti. Ha effetto subito.
Quality of decals. Takes effect at once. ||| Qualità dei decal. Ha effetto subito.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Qualità delle superfici profonde (neve, fango, sabbia che si deforma). Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Qualità delle ombre del sole nello spazio schermo. Ha effetto subito.
Quality of fur. Takes effect at once. ||| Qualità del pelo. Ha effetto subito.
Distance scale of grass detail. Takes effect at once. ||| Scala di distanza del dettaglio dell'erba. Ha effetto subito.
Memory budget of hair on the card. Takes effect at once. ||| Budget di memoria dei capelli sulla scheda. Ha effetto subito.
Quality of the hair simulation. Takes effect at once. ||| Qualità della simulazione dei capelli. Ha effetto subito.
Distance scale of object detail. Takes effect at once. ||| Scala di distanza del dettaglio degli oggetti. Ha effetto subito.
Size under which small objects are not drawn. Takes effect at once. ||| Dimensione sotto la quale gli oggetti piccoli non vengono disegnati. Ha effetto subito.
Quality of texture streaming. Takes effect at once. ||| Qualità dello streaming delle texture. Ha effetto subito.
Quality of parallax occlusion mapping. Takes effect at once. ||| Qualità del parallax occlusion mapping. Ha effetto subito.
Ray-traced shadows of the sun. Takes effect at once. ||| Ombre del sole con ray tracing. Ha effetto subito.
Ray-traced shadows of local lights. Takes effect at once. ||| Ombre delle luci locali con ray tracing. Ha effetto subito.
Ray-traced shadows of distant lights. Takes effect at once. ||| Ombre delle luci distanti con ray tracing. Ha effetto subito.
Ray-traced shadows of moving objects. Takes effect at once. ||| Ombre degli oggetti in movimento con ray tracing. Ha effetto subito.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Qualità delle ombre delle superfici trasparenti. Ha effetto subito.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Ombre colorate delle superfici trasparenti. Ha effetto subito.
Quality of grass shadows. Takes effect at once. ||| Qualità delle ombre dell'erba. Ha effetto subito.
Long shadows. Takes effect at once. ||| Ombre lunghe. Ha effetto subito.
Shadows of particles. Takes effect at once. ||| Ombre delle particelle. Ha effetto subito.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Ombre morbide. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Campioni della riflessione e dell'occlusione nello spazio schermo. Ha effetto subito.
Quality of trees. Takes effect at once. ||| Qualità degli alberi. Ha effetto subito.
Tessellation of trees. Takes effect at once. ||| Tassellazione degli alberi. Ha effetto subito.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Qualità degli impostori (sostituti piatti di oggetti distanti). Ha effetto subito.
Detail bias of vehicles. Takes effect at once. ||| Bias del dettaglio dei veicoli. Ha effetto subito.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Qualità dell'illuminazione degli effetti volumetrici. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Qualità dell'illuminazione dell'acqua. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Width of the water reflection. Takes effect at once. ||| Larghezza del riflesso dell'acqua. Ha effetto subito.
Height of the water reflection. Takes effect at once. ||| Altezza del riflesso dell'acqua. Ha effetto subito.
Screen-space reflections on water. Takes effect at once. ||| Riflessi nello spazio schermo sull'acqua. Ha effetto subito.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Qualità della simulazione dell'acqua. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of the water surface wave simulation. Takes effect at once. ||| Qualità della simulazione delle onde sulla superficie dell'acqua. Ha effetto subito.
Tessellation of water. Takes effect at once. ||| Tassellazione dell'acqua. Ha effetto subito.
Quality of the world height-map shadows. Takes effect at once. ||| Qualità delle ombre della mappa di altezza del mondo. Ha effetto subito.
Multisampling of the map. Takes effect at once. ||| Multicampionamento della mappa. Ha effetto subito.
Variable-rate shading. Takes effect at once. ||| Shading a frequenza variabile. Ha effetto subito.
Quality of the time-of-day effects. Takes effect at once. ||| Qualità degli effetti del ciclo giorno/notte. Ha effetto subito.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Bias del livello di texture aggiunto a mano (sotto 0 più nitido, sopra 0 più sfocato). Ha effetto subito.
Screen effects ||| Effetti schermo
Vignette ||| Vignettatura
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| La vignettatura propria dell'immagine. Disattivato la rimuove. Attivo è quella del gioco. Richiede un riavvio.
Aim and speed vignette ||| Vignettatura durante la mira e ad alta velocità
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| La vignettatura più scura durante la mira o con movimenti rapidi. Disattivato la rimuove; la misurazione dell'esposizione resta com'è in quei momenti. Attivo è quella del gioco. Richiede un riavvio.
Dark screen edges ||| Bordi scuri dello schermo
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| L'oscuramento in alto, in basso e sui lati. Disattivato lo rimuove. Attivo è quello del gioco. Richiede un riavvio.
Screen overlay ||| Sovrapposizione schermo
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La texture a schermo intero sopra l'immagine. Disattivato la rimuove. Attivo è quella del gioco. Richiede un riavvio.
Lens flare ||| Lens flare
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Lens flare. Disattivato lo rimuove. Modifica l'eseguibile 1.0.2.1; un'altra build non viene toccata. Attivo è quello del gioco. Richiede un riavvio.
Depth of field ||| Profondità di campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| La sfocatura di ciò che è più vicino o più lontano del fuoco. Disattivato la rimuove. Attivo è quella del gioco. Richiede un riavvio.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing del gioco: luce, ombre, riflessi. Disattivato: sostituisce la stima della luce. Software: il ray tracing del gioco, più lento e richiede più memoria della scheda. Hardware: i suoi raggi girano sui core ray tracing della scheda. Una prova.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| Installazione di {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} scritto in settings.ini.
Installed for: {0} ||| Installato per: {0}
Update available: {0} ||| Aggiornamento disponibile: {0}
Latest version: {0} ||| Ultima versione: {0}
Up to date ({0}). ||| Aggiornato ({0}).
Installed: {0}. Update available: {1}. ||| Installato: {0}. Aggiornamento disponibile: {1}.
Installed: {0} (up to date). ||| Installato: {0} (aggiornato).
Latest release: {0}. Click Install to download it. ||| Ultima versione: {0}. Premi Installa per scaricarla.
Input: {0} ||| Input: {0}
Output: {0} ||| Output: {0}
■  Stop Game ||| ■  Ferma gioco
Updated ||| Aggiornato
Updated: {0} ||| Aggiornato: {0}
1 level down ||| 1 livello in meno
2 levels down ||| 2 livelli in meno
boost ||| boost
full ||| completo
ultra ||| ultra
{0}  (experimental) ||| {0}  (sperimentale)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Cancellato. I pulsanti di questo runner personalizzato sono disattivati finché non viene impostato un URL GitHub.
Saved: {0} ||| Salvato: {0}
This runner has no console selection. ||| Questo runner non ha una selezione della console.
the latest release has no darner.exe. ||| l'ultima versione non ha darner.exe.
the latest release has no {0}. ||| l'ultima versione non ha {0}.
the latest release has no {0}. Use the Releases page. ||| l'ultima versione non ha {0}. Usa la pagina delle versioni.
Foxhound.exe was not found in the zip. ||| Foxhound.exe non trovato nello zip.
Installed in {0} ||| Installato in {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| La versione installata è sconosciuta. Ultima versione: {0}. Premi Installa per ottenerla.
Add variable ||| Aggiungi variabile
No GitHub URL set yet. Set it in Custom Runners above. ||| Nessun URL GitHub impostato. Impostalo in Runner personalizzati qui sopra.
Exe runs ||| L'exe viene eseguito
First frame ||| Primo fotogramma
Main menu ||| Menu principale
In the world ||| Nel mondo
Playable ||| Giocabile
Complete ||| Completo
Groundwork ||| Lavori preliminari
RT on ||| RT attivo
RT off ||| RT disattivato
{n0} testers · {n1} with evidence ||| {n0} tester · {n1} con prove
All files ||| Tutti i file
1080p class: Series S (lightest) ||| Classe 1080p: Series S (la più leggera)
1440p: Series X (tested) ||| 1440p: Series X (testato)
4K: Series X profile ||| 4K: profilo Series X
Fullscreen (borderless) ||| Schermo intero (senza bordi)
Borderless window ||| Finestra senza bordi
Window with a title bar ||| Finestra con barra del titolo
30 fps (the title's own) ||| 30 fps (quello del gioco)
60 fps (experimental) ||| 60 fps (sperimentale)
Detail on demand ||| Dettaglio su richiesta
All detail loaded ||| Tutti i dettagli caricati
Normal ||| Normale
Above normal ||| Sopra la norma
Profile 1 ||| Profilo 1
Profile 2 ||| Profilo 2
Profile 3 ||| Profilo 3
Profile 4 ||| Profilo 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| La dimensione di rendering propria del gioco come parte della dimensione di output; mentre DLSS o FSR scalano, si usa invece la sua dimensione. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Qualità delle ombre delle luci locali. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Consente al gioco di eseguire lavoro sulla sua coda di calcolo asincrono. Ha effetto subito.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Risoluzione delle texture decorative, come spostamento di potenza di due verso il basso. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Texture detail distance scale, all textures. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, tutte le texture. Ha effetto subito.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, materiali ad alto dettaglio. Ha effetto subito.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, materiali a dettaglio medio. Ha effetto subito.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, materiali a basso dettaglio. Ha effetto subito.
Texture detail distance scale, buildings. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, edifici. Ha effetto subito.
Texture detail distance scale, objects. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, oggetti. Ha effetto subito.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli ad alto dettaglio. Ha effetto subito.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli ad alto dettaglio senza genitore. Ha effetto subito.
Texture detail distance scale, distant models. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli distanti. Ha effetto subito.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli lontani, livello 1. Ha effetto subito.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli lontani, livello 2. Ha effetto subito.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli lontani, livello 3. Ha effetto subito.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Scala di distanza del dettaglio delle texture, modelli lontani, livello 4. Ha effetto subito.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Miglioramenti di dettaglio delle texture che lo streamer esegue al massimo per fotogramma. Ha effetto subito.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Risoluzione del lens flare, come divisione di potenza di due dello schermo. Ha effetto subito.
Highest texture quality of people. Takes effect at once. ||| Qualità texture massima delle persone. Ha effetto subito.
Highest texture quality of people's props. Takes effect at once. ||| Qualità texture massima degli oggetti delle persone. Ha effetto subito.
Lets the title use its transfer queues. Takes effect at once. ||| Consente al gioco di usare le sue code di trasferimento. Ha effetto subito.
Highest texture quality of vehicles. Takes effect at once. ||| Qualità texture massima dei veicoli. Ha effetto subito.
Vehicles in high detail at once. Takes effect at once. ||| Veicoli ad alto dettaglio contemporaneamente. Ha effetto subito.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching degli effetti volumetrici a una risoluzione non limitata. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
Highest texture quality of weapons. Takes effect at once. ||| Qualità texture massima delle armi. Ha effetto subito.
  by ReTerryDavis ||| di ReTerryDavis
  by readmet3xt-lab ||| di readmet3xt-lab
  by recklessfish ||| di recklessfish
Top 10 of The race, from  ||| Top 10 di The race, da
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Sfocatura del movimento del gioco. Ha effetto subito: il gioco ricrea le sue risorse di rendering.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma dell'immagine, 2,4 con il valore predefinito del gioco di 15 (gamma x 0,0533 + 1,6). Ha effetto subito.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Una frequenza di fotogrammi che il gioco mantiene accanto al limite; non è stato trovato alcun lettore. Ha effetto subito.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Una seconda intensità di nitidezza, della parte avanzata; non è stato trovato alcun lettore. Ha effetto subito.
Installed in {0} (release {1}) ||| Installato in {0} (versione {1})
Only Install "Update" if you have a full build! ||| Installa "Update" solo se hai una build completa!
Export/Import Save ||| Esporta/Importa salvataggio
Export Save ||| Esporta salvataggio
Import Save ||| Importa salvataggio
Choose the runner whose save you want to export. ||| Scegli il runner di cui vuoi esportare il salvataggio.
No installed runner has a saves folder yet. ||| Nessun runner installato ha ancora una cartella di salvataggi.
Exported {0}. ||| Esportato {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Non selezionare una sottocartella né una cartella superiore della cartella dei salvataggi. Devi selezionare la cartella dei salvataggi stessa.
Name this save ||| Dai un nome a questo salvataggio
Give the save a name: ||| Dai un nome al salvataggio:
A save with this name already exists. ||| Esiste già un salvataggio con questo nome.
Imported {0}. ||| Importato {0}.
Export failed: {0} ||| Esportazione non riuscita: {0}
Import failed: {0} ||| Importazione non riuscita: {0}
The folder must be named "saves". Choose the saves folder itself. ||| La cartella deve chiamarsi "saves". Scegli la cartella dei salvataggi stessa.
The name contains characters that are not allowed in a file name. ||| Il nome contiene caratteri non consentiti in un nome di file.
Choose folder ||| Scegli cartella
MFG Unlocker for Nvidia ||| MFG Unlocker per Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Sblocca il Multi Frame Generation per le schede Nvidia. NON funziona sulle schede AMD!
Install MFG Unlocker into: ||| Installa MFG Unlocker in:
Could not read the MFG Unlocker release page: {0} ||| Impossibile leggere la pagina delle release di MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| L'ultima release non ha lo zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Impossibile leggere le release di MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Nessuna release di MFG Unlocker con zip trovata.
Choose an MFG Unlocker version to download: ||| Scegli una versione di MFG Unlocker da scaricare:
Install an older MFG Unlocker ||| Installa una versione precedente di MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Eliminare MFGUnlocker.dll da: {0}? Gli altri mod non vengono toccati.
Could not install MFG Unlocker: {0} ||| Impossibile installare MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| Lo zip non contiene MFGUnlocker.dll.
(newest) ||| (più recente)
Select Version (+ Pre-Release) ||| Scegli build (tutti)
Stable Last ||| Ultima stabile
Controller Navigation: ON ||| Navigazione controller: ON
Controller Navigation: OFF ||| Navigazione controller: OFF
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Naviga nel launcher con un controller Xbox (XInput): croce direzionale o stick sinistro per muoverti, A per selezionare, B per tornare indietro, LB/RB per cambiare pagina. In pausa mentre un gioco è in esecuzione. I controller PlayStation funzionano tramite Steam Input o DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Elimina il salvataggio locale selezionato. I salvataggi di GitHub non possono essere eliminati.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Si possono eliminare solo i salvataggi locali. I salvataggi di GitHub non vengono modificati.
Delete this local save? This cannot be undone. ||| Eliminare questo salvataggio locale? Non si può annullare.
Could not delete the save: {0} ||| Impossibile eliminare il salvataggio: {0}
Deleted {0}. ||| {0} eliminato.
Quit ||| Esci
Quit Americas Launcher? ||| Uscire da Americas Launcher?
Game ||| Gioco
Runners & Storage ||| Runner e archiviazione
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Controlla folders.txt e completa gli eventuali spostamenti di cartelle in sospeso in Darner, poi aggiorna la pagina.
Check the Vodka data folder in Launch Options before managing saves. ||| Controlla la cartella dati di Vodka nelle opzioni di avvio prima di gestire i salvataggi.
Limit startup update checks to once every 10 hours ||| All’avvio, verifica gli aggiornamenti al massimo ogni 10 ore
Uninstall Darner… ||| Disinstalla Darner…
Uninstall ReVIctory… ||| Disinstalla ReVIctory…
Saves, data and mods are kept by default. ||| Per impostazione predefinita, i salvataggi, i dati e le mod vengono conservati.
Delete only {0}? Other files are kept. ||| Eliminare solo {0}? Gli altri file verranno conservati.
Remove {0} and its local files? The game folder is kept. ||| Rimuovere {0} e i relativi file locali? La cartella del gioco verrà conservata.
Clear this box to also delete saves, data and mods. ||| Deseleziona la casella per eliminare anche i salvataggi, i dati e le mod.
Keep saves, data and mods ||| Conserva salvataggi, dati e mod
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Rimuovere solo bin\larp.exe? Gli altri file in questa cartella personalizzata verranno conservati.
Launcher updates ||| Aggiornamenti del launcher
Yes ||| Sì
No ||| No
Folders ||| Cartelle
soon ||| presto
Update Available ||| Aggiornamento disponibile
Launcher Language ||| Lingua del launcher
Show Runners Name: ON ||| Mostra nome runner: ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra il nome del runner su Discord mentre un gioco è in esecuzione. Disattivalo per mostrare solo GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / cache condivisa per CNF
Pipeline / shared cache for Original CNF ||| Pipeline / cache condivisa per Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / cache condivisa per Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / cache condivisa per Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Mostra lo stato di Americas Launcher su Discord mentre il launcher è aperto.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra il nome della build attiva su Discord mentre un gioco è in esecuzione. Disattiva per mostrare solo GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Se Sicurezza di Windows segnala Original CNF, lascia il file bloccato. Controlla la fonte del download e chiedi ai responsabili del runner di esaminare l’avviso prima di avviarlo.
Mods for CNF may not work yet. This has not been tested. ||| I mod per CNF potrebbero non funzionare ancora. Non è stato testato.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Il launcher la crea se manca. La cartella non si può cambiare qui.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovata automaticamente: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. L'ID del titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non si può cambiare qui.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Non ancora trovata. Avvia CNF una volta così viene creata la cartella data\TITLE_ID\saves, poi premi Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Non ancora trovata. Avvia CNF una volta così viene creata la cartella data\TITLE_ID, poi riapri questa pagina.
Play Series S ||| Gioca Series S
Play Series X ||| Gioca Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Qui ci sono gli indirizzi GitHub dei runner. Clicca un runner per aprire la sua pagina nel browser.
Which runner's saves do you want to bring back? ||| Di quale runner vuoi ripristinare i salvataggi?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Non c'è ancora un backup saves.old da ripristinare. Viene creato la prima volta che premi Install.
Restore the original saves for {0}? ||| Ripristinare i salvataggi originali di {0}?
The oldest backup is from {0}. ||| Il backup più vecchio risale al {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| I salvataggi attuali verranno spostati in saves.replaced e sostituiranno l’eventuale copia precedente.
Re-Saved: {0}. ||| Ripristinato: {0}.
Installed {0} into {1}. ||| Installato {0} in {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Avvia prima {0} una volta, così viene creata la sua cartella dei salvataggi (data\<TITLE_ID>\saves). Lì non è stato installato nulla.
Choose a save in the list first. ||| Prima scegli un salvataggio nell'elenco.
Loading saves... ||| Caricamento salvataggi...
No saves in the list yet. ||| Nessun salvataggio nell'elenco per ora.
Wait until CNF has finished. ||| Attendi che CNF finisca.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Prima imposta la Game Folder nelle Impostazioni. Con essa viene scritto game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install scarica larp.zip, lo estrae e scrive game-dir.txt con la tua Game Folder. Play avvia series-s.cmd o series-x.cmd.
Downloads the newest larp.zip. ||| Scarica il larp.zip più recente.
Different build ||| Build diversa
Installed build: {0}. Use Install to switch to {1}. ||| Build installata: {0}. Usa Installa per passare a {1}.
Install save ||| Installa salvataggio
(applied) ||| (applicato)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Verranno eliminati victory.exe e l'intera cartella {0}, incluse impostazioni, cache e salvataggi. Continuare?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Verranno eliminati darner.exe e l'intera cartella {0}, incluse impostazioni, cache, file NVIDIA e tutti i salvataggi di Darner. Continuare?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Eliminare ViceX-Darner (vicex.dll e la cartella vicex) da: {0}? Gli altri mod non vengono toccati.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Eliminare worldsmith.dll da: {0}? Gli altri mod non vengono toccati.
Could not check for updates (offline?). ||| Impossibile controllare gli aggiornamenti (offline?).
Could not check the release page: {0} ||| Impossibile controllare la pagina delle release: {0}
Could not delete everything about ReVIctory: {0} ||| Impossibile eliminare tutto di ReVIctory: {0}
Could not delete everything about darner: {0} ||| Impossibile eliminare tutto di darner: {0}
Could not delete everything: {0} ||| Impossibile eliminare tutto: {0}
Could not delete victory.exe: {0} ||| Impossibile eliminare victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Impossibile installare ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Impossibile installare World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Impossibile caricare le release di CNF: {0}
Could not load the ReVIctory releases: {0} ||| Impossibile caricare le release di ReVIctory: {0}
Could not load the fix releases: {0} ||| Impossibile caricare le release della fix: {0}
Could not load the other releases from the release page: {0} ||| Impossibile caricare le altre release dalla pagina: {0}
Could not load the saves list: {0} ||| Impossibile caricare l'elenco dei salvataggi: {0}
Could not make the saves.old backup: {0} ||| Impossibile creare il backup saves.old: {0}
Could not open the file: {0} ||| Impossibile aprire il file: {0}
Could not read the CNF release page: {0} ||| Impossibile leggere la pagina delle release di CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Impossibile leggere la pagina delle release di ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Impossibile leggere la pagina delle release di World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Impossibile leggere le release della fix: {0}
Could not start Foxhound.exe: {0} ||| Impossibile avviare Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Impossibile avviare darner.exe: {0}
Re-Save failed: {0} ||| Re-Save non riuscito: {0}
Failed to delete Darner cache: {0} ||| Impossibile eliminare la cache di Darner: {0}
Failed to delete the CNF cache: {0} ||| Impossibile eliminare la cache di CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Le modifiche vengono scritte in {0} subito. Alcune hanno effetto al prossimo avvio.
Not written: {0} ||| Non scritto: {0}
Install failed (is the game still running?): {0} ||| Installazione non riuscita (il gioco è ancora in esecuzione?): {0}
Delete failed (is the game still running?): {0} ||| Eliminazione non riuscita (il gioco è ancora in esecuzione?): {0}
Downloading larp.zip... ||| Download di larp.zip...
Downloading victory.exe... ||| Download di victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Scarica l'ultimo leila.exe nella cartella scelta.
Downloads the newest victory.exe. ||| Scarica l'ultimo victory.exe.
Deletes the victory.exe in the game folder. ||| Elimina victory.exe dalla cartella del gioco.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Elimina victory.exe e la cartella revictory in %LOCALAPPDATA% (impostazioni, cache, salvataggi).
Install darner.exe first (Install last or Install old). ||| Installa prima darner.exe (Install last o Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last scarica l'ultimo victory.exe. Install old ti permette di scegliere qualsiasi release.
No Windows fix was found in the releases. ||| Nessuna fix per Windows trovata nelle release.
No darner.exe is in that folder yet. Click Install to download it there. ||| In quella cartella non c'è ancora darner.exe. Clicca Install per scaricarlo lì.
No releases with a larp.zip were found. ||| Nessuna release con larp.zip trovata.
No releases with a leila.exe were found. ||| Nessuna release con leila.exe trovata.
No releases with a victory.exe were found. ||| Nessuna release con victory.exe trovata.
Open Release ||| Apri release
Open this build's test report on portwatch-vi.xyz ||| Apri il report di test di questa build su portwatch-vi.xyz
Open this project's repository ||| Apri il repository del progetto
Opens portwatch-vi.xyz in your browser to report a test. ||| Apre portwatch-vi.xyz nel browser per segnalare un test.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Scegli un victory.exe che hai messo tu. Viene considerato scaricato; se nessuna release corrisponde, la versione risulta sconosciuta.
Pick an earlier release of leila.exe. ||| Scegli una release precedente di leila.exe.
Pick any ReVIctory release. ||| Scegli una release qualsiasi di ReVIctory.
Pick any release. ||| Scegli una release qualsiasi.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Scegli la cartella in cui si trova darner.exe (quella con l'exe del gioco). Non viene scaricato nulla.
Stop the game before deleting ReVIctory. ||| Chiudi il gioco prima di eliminare ReVIctory.
Stop the game before deleting victory.exe. ||| Chiudi il gioco prima di eliminare victory.exe.
The file must be victory.exe. ||| Il file deve essere victory.exe.
Wait until victory.exe has finished. ||| Attendi che victory.exe finisca.
Choose the victory.exe you added yourself ||| Scegli il victory.exe che hai aggiunto tu
Checking victory.exe against all releases... ||| Controllo victory.exe rispetto a tutte le release...
Choose a release of leila.exe to download: ||| Scegli una release di leila.exe da scaricare:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Scegli la cartella per leila.exe (Leila configura la cartella di gioco al primo avvio)
Closest effort to playable ||| Il più vicino al giocabile
CNF Mods Folder ||| Cartella mod CNF
CNF Save folder ||| Cartella salvataggi CNF
Install "{0}" into: ||| Installa "{0}" in:
Top 10 of The race, from ||| Top 10 di The race, da
The options of the game's F10 menu. Each change is written to settings.ini. ||| Le opzioni del menu F10 del gioco. Ogni modifica viene scritta in settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 mostra il pannello delle prestazioni (frame rate e tempo, memoria); F10 il menu delle impostazioni: l'upscaler (DLSS o FSR) con modalità e nitidezza, la generazione di frame (con DLSS o FSR) e Reflex, mantenuti per il prossimo avvio.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Solo al primo avvio: CNF compila gli shader — può richiedere decine di minuti (circa 30–40 min segnalati su una scheda da 16 GB); i caricamenti sono lenti, non chiuderlo. Se lo schermo resta grigio/inattivo dopo la compilazione, premi una volta Invio nella finestra di gioco.
FSR 4 (experimental) ||| FSR 4 (sperimentale)
Frame rate ||| Frame rate
Graphical fidelity ||| Fedeltà grafica
Memory use ||| Uso della memoria
GPU: N/A ||| GPU: N/D
Game executable (*.exe) ||| Eseguibile del gioco (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} disegna la dimensione di input e la scala fino all'output.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} disegna questa dimensione e la scala a 1080p.
by {0} ||| di {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt non esiste ancora. Avvia Darner una volta: il gioco lo crea.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Impossibile connettersi a git.gtahub.st. Il sito potrebbe essere bloccato nella tua rete o temporaneamente non disponibile. Controlla la connessione a internet (o prova un'altra rete) e riprova.
Check manually added CNF ||| Controlla CNF aggiunto manualmente
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Scegli una cartella CNF-Larp che hai sistemato tu. Aggiornamenti, cache condivisa e salvataggi useranno quella cartella.
Move CNF folder ||| Sposta cartella CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Scarica il worldsmith.dll più recente.
Original CNF Mods Folder ||| Cartella mod di Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| I mod per Original CNF non funzionano ancora. Non è stato testato.
Larpcity (Community) Mods Folder ||| Cartella mod di Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Cartella dei mod dentro la cartella Community CNF-Larp. Il launcher la crea se manca. La cartella non può essere modificata qui.
Larp-AMD Mods Folder ||| Cartella mod di Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Cartella dei mod dentro la cartella Larp-AMD. Il launcher la crea se manca. La cartella non può essere modificata qui.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Installa worldsmith.dll nei runner che scegli: Darner, VIctory Based Runners, Vodka, Community CNF-Larp e Larp-AMD. Original CNF non è incluso.
Choose a World Smith Trainer VI version to download: ||| Scegli una versione di World Smith Trainer VI da scaricare:
Install an older World Smith Trainer VI ||| Installa una versione precedente di World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Impossibile leggere le release di World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Nessuna release di World Smith Trainer VI con worldsmith.dll trovata.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Cartella dei salvataggi di CNF originale
Larpcity (Community) save folder ||| Cartella dei salvataggi di CNF-Larp della community
Phone photos ||| Foto del telefono
Export PNG ||| Esporta PNG
No phone photos found. Choose the game's storage folder. ||| Nessuna foto trovata. Scegli la cartella storage del gioco.
Cannot read this folder. Choose the game's storage folder. ||| Cartella illeggibile. Scegli la cartella storage del gioco.
Cannot read this photo. Try another file or refresh. ||| Foto illeggibile. Prova un altro file o aggiorna l’elenco.
Could not export. Choose a new PNG file name. ||| Esportazione non riuscita. Scegli un nuovo nome per il file PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Il gioco potrebbe ignorare i file nella seconda cartella saves. Fai una copia di entrambe le cartelle prima di apportare modifiche.
Gimzzy save folder ||| Cartella dei salvataggi di Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Non ancora trovata. Avvia Gimzzy una volta così viene creata la cartella data\TITLE_ID\saves, poi premi Refresh.
Achievements ||| Obiettivi
Only IDs and progress recorded on this PC are available. ||| Sono disponibili solo gli ID e i progressi registrati su questo PC.
Recorded {0} · Completed {1} ||| Registrati {0} · Completati {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Nessun progresso locale. LarpCity v1.3.1 e le versioni precedenti non registrano gli obiettivi.
Some records could not be read. Check the data folder and refresh. ||| Impossibile leggere alcune voci. Controlla la cartella dei dati e aggiorna l’elenco.
Choose data folder ||| Scegli cartella dati
Larp-AMD save folder ||| Cartella dei salvataggi di Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovata automaticamente nella cartella CNF-Larp-Community: data\<TITLE_ID>\saves. L'ID del titolo cambia su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovata automaticamente nella cartella CNF-Larp-AMD: data\<TITLE_ID>\saves. L'ID del titolo cambia su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install scarica la versione zip da git.gtahub.st/github/iceboerg00--larp-amd, poi esegue configure.cmd nel log qui sotto. Play esegue series-s.cmd o series-x.cmd.
Original CNF ||| CNF originale
original CNF build ||| build CNF originale
Community CNF-Larp ||| CNF-Larp della community
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp della community per GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install scarica la versione nvidia-FULL o amd-FULL da github.com/larpcity/larp, poi esegue configure.cmd nel log qui sotto. Play esegue series-s.cmd o series-x.cmd.
Broken for now. It will be fixed later. ||| Al momento non funziona. Sarà sistemato più avanti.
Please continue from the log below. ||| Continua dal log qui sotto.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install scarica larp.zip, lo estrae e poi esegue configure.cmd nel log qui sotto. Play avvia series-s.cmd o series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Prima imposta la Game Folder nelle Impostazioni. configure.cmd la chiede come prima domanda.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Scaricalo manualmente e impostalo scegliendo la cartella di CNF con l'icona a ingranaggio in alto a destra.
(please extract the file from the zip) ||| (prima estrai il file dallo zip)
Set default folder ||| Imposta cartella predefinita
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Torna a usare la cartella standard di CNF-Larp in AppData. I file non vengono spostati.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Sposta l'intera cartella CNF-Larp in un altro posto. Aggiornamenti, cache condivisa e salvataggi useranno il nuovo posto.
Choose the CNF-Larp folder ||| Scegli la cartella CNF-Larp
Choose where to move CNF-Larp ||| Scegli dove spostare CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Questa cartella non sembra CNF-Larp. Scegli la cartella che contiene bin\larp.exe, series-s.cmd o series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| La cartella CNF-Larp verrà spostata in un altro posto. Lo spostamento può rompere impostazioni di sistema che puntano alla vecchia cartella, ad esempio scorciatoie o collegamenti. Continuare con cautela?
CNF is not installed here, so there is nothing to move. ||| CNF non è installato qui, quindi non c'è nulla da spostare.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| In {0} esiste già una cartella CNF-Larp. Scegli un altro posto.
Could not move CNF-Larp: {0} ||| Impossibile spostare CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp è stato spostato in: {0}
Pick a place outside the CNF-Larp folder. ||| Scegli un posto fuori dalla cartella CNF-Larp.
Preparing the move... ||| Preparazione dello spostamento...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Spostamento di CNF-Larp: {0}% ({1} di {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovata automaticamente nella cartella CNF-Larp: data\<TITLE_ID>\saves. L'ID del titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non si può cambiare qui.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| La cartella dei mod dentro la cartella CNF-Larp. Il launcher la crea se manca. La cartella non si può cambiare qui.
  by ReTerryDavis |||   di ReTerryDavis
  by TrustNo1-Coder |||   di TrustNo1-Coder
  by readmet3xt-lab |||   di readmet3xt-lab
  by recklessfish |||   di recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Aggiungi cartella locale
CNF-Larp was copied to  ||| CNF-Larp è stato copiato in 
Change Console ||| Cambia console
Choose the Game Folder and the Game Executable in Settings first. ||| Scegli prima la cartella del gioco e l'eseguibile del gioco nelle Impostazioni.
Cool Start failed:  ||| Cool Start non riuscito: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start eliminerà tutti i runner installati (Victory / XCL), la cache di pipeline/shader e ripristinerà i file locali di Americas Launcher.\n\nSei sicuro di voler ricominciare da zero?
Could not check the release page:  ||| Impossibile controllare la pagina delle release: 
Could not delete darner.exe:  ||| Impossibile eliminare darner.exe: 
Could not delete everything about ReVIctory:  ||| Impossibile eliminare tutto su ReVIctory: 
Could not delete everything about darner:  ||| Impossibile eliminare tutto su darner: 
Could not delete everything:  ||| Impossibile eliminare tutto: 
Could not delete victory.exe:  ||| Impossibile eliminare victory.exe: 
Could not install World Smith Trainer VI:  ||| Impossibile installare World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Impossibile caricare le altre release dalla pagina delle release: 
Could not make the saves.old backup:  ||| Impossibile creare il backup saves.old: 
Could not move CNF-Larp:  ||| Impossibile spostare CNF-Larp: 
Could not move everything:  ||| Impossibile spostare tutto: 
Could not move the file:  ||| Impossibile spostare il file: 
Could not open browser:  ||| Impossibile aprire il browser: 
Could not open the file:  ||| Impossibile aprire il file: 
Could not open the folder:  ||| Impossibile aprire la cartella: 
Could not read the World Smith Trainer VI release page:  ||| Impossibile leggere la pagina delle release di World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Impossibile leggere le release di World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Impossibile rinominare la cartella in CNF-Larp: 
Could not start darner.exe:  ||| Impossibile avviare darner.exe: 
Data is fetched live from  ||| I dati vengono recuperati in tempo reale da 
Delete everything in the mods folder of  ||| Elimina tutto nella cartella mod di 
Delete worldsmith.dll from:  ||| Elimina worldsmith.dll da: 
Export a save from this PC into a local zip, or import one back. ||| Esporta un salvataggio da questo PC in uno zip locale, o importane uno.
Export/Import ▾ ||| Esporta/Importa ▾
Failed to delete Darner cache:  ||| Impossibile eliminare la cache di Darner: 
Failed to delete pipeline cache:  ||| Impossibile eliminare la cache della pipeline: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovato automaticamente nella cartella CNF-Larp: data\&lt;TITLE_ID&gt;\saves. L'ID titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovato automaticamente nella cartella CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. L'ID titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovato automaticamente nella cartella CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. L'ID titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovato automaticamente: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. L'ID titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovato automaticamente: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. L'ID titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Install failed:  ||| Installazione non riuscita: 
Launch Options ||| Opzioni di avvio
Move folder ||| Sposta cartella
Shared saves ||| Salvataggi condivisi
Share progress across runners and keep each runner’s original saves. ||| Condividi i progressi tra i runner e mantieni i salvataggi originali di ciascuno.
Sharing with {0} ||| Condivisi con {0}
Shared progress is kept. Turn on to resume or change runners. ||| I progressi condivisi vengono conservati. Attiva la condivisione per riprendere o cambiare runner.
Shared save folder ||| Cartella dei salvataggi condivisi
View saves ||| Vedi salvataggi
Choose runners ||| Scegli i runner
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Scegli almeno due runner per lo stesso gioco. Verranno copiati tutti i salvataggi del runner di partenza.
Use compatible save versions. The launcher does not merge or convert saves. ||| Usa versioni di salvataggio compatibili. Il launcher non unisce né converte i salvataggi.
Start here ||| Inizia qui
Turn on ||| Attiva
Resume shared saves ||| Riprendi i salvataggi condivisi
Choose at least two runners. Progress made while sharing was off stays separate. ||| Scegli almeno due runner. I progressi fatti con la condivisione disattivata rimangono separati.
Resume ||| Riprendi
No readable saves ||| Nessun salvataggio leggibile
Different game title. ||| Gioco diverso.
Start two runners for the same game and save in at least one of them. ||| Avvia due runner per lo stesso gioco e salva con almeno uno dei due.
Last saved by {0} ||| Ultimo salvataggio con {0}
Unknown runner ||| Runner sconosciuto
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Ripristinare i salvataggi originali di ciascun runner? I progressi condivisi rimarranno in questa cartella.
Could not read shared saves. Check the folder and refresh. ||| Impossibile leggere i salvataggi condivisi. Controlla la cartella e aggiorna la vista.
Finish the interrupted move or restore before playing. ||| Completa lo spostamento o il ripristino interrotto prima di giocare.
Turn off sharing to finish restoring the original saves. ||| Disattiva la condivisione per completare il ripristino dei salvataggi originali.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows non è riuscito a cambiare la cartella dei salvataggi di {0}. Chiudi le schede di Esplora file e le app che usano le cartelle dei salvataggi o le relative sottocartelle, poi riprova.
Close the game and wait for save or folder operations to finish first. ||| Chiudi il gioco e attendi il completamento delle operazioni sui salvataggi o sulle cartelle.
The selected runner folder or its shared link changed. ||| La cartella del runner selezionato o il relativo collegamento condiviso è cambiato.
A saved original already exists. ||| Esiste già una copia dell’originale.
Shared save backups ||| Backup dei salvataggi condivisi
Move back to the default folder ||| Riporta nella cartella predefinita
Move shared saves to this folder? ||| Spostare i salvataggi condivisi in questa cartella?
Private saves and backup history will stay where they are. ||| I salvataggi privati e la cronologia dei backup rimarranno dove si trovano.
Restore the shared backup from {0}? ||| Ripristinare il backup condiviso del {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| I progressi condivisi verranno sostituiti per tutti i runner partecipanti. Il launcher verificherà prima un backup. I salvataggi privati rimarranno invariati.
Shared saves and the best independent save each get {0} backup slots. ||| I salvataggi condivisi e il miglior salvataggio indipendente hanno {0} slot di backup ciascuno.
New ||| Nuovo
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Non ancora trovato. Avvia CNF una volta in modo che venga creata la cartella data\\TITLE_ID\\saves, poi premi Aggiorna.
Open this runner's GitHub page in your browser. ||| Apri nel browser la pagina GitHub di questo runner.
Please select the required information from the log. ||| Seleziona le informazioni richieste dal log.
Re-Save brings back the saves from before Install for:  ||| Re-Save ripristina i salvataggi precedenti all'installazione per: 
Re-Save failed:  ||| Re-Save non riuscito: 
Setup completed. ||| Configurazione completata.
Some files could not be deleted:\n ||| Alcuni file non hanno potuto essere eliminati:\n
Start  ||| Avvia 
Streamline folder (bin\\x64) ||| Cartella Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| La versione console selezionata qui verrà salvata e i successivi avvii apriranno direttamente la console scelta. Puoi modificare questa opzione più tardi dalle impostazioni in alto a destra di Quick Play.
The folder must be named \ ||| La cartella deve chiamarsi \
This deletes darner.exe and the whole folder  ||| Questo elimina darner.exe e l'intera cartella 
This deletes victory.exe and the whole folder  ||| Questo elimina victory.exe e l'intera cartella 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Questa cartella non sembra CNF-Larp. Scegli la cartella che contiene bin\\larp.exe, series-s.cmd o series-x.cmd.
Top 10 of The race, from  ||| Top 10 di The race, da 
Wait until the CNF runner has finished, then delete it. ||| Attendi che il runner CNF abbia terminato, poi eliminalo.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Il tuo salvataggio attuale è stato conservato in una cartella di backup chiamata saves.old, accanto alla cartella saves, per: 
Your own extra arguments and environment variables for each runner. ||| Argomenti extra e variabili d'ambiente personalizzati per ogni runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe deve essere scaricato nella cartella in cui si trovano i file del gioco e l'exe del gioco 
Adding OptiScaler will be available from the mod list. ||| L'aggiunta di OptiScaler sarà disponibile dalla lista dei mod.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Configurazione più semplice: verrà aggiunta una guida introduttiva per aiutare i nuovi utenti a iniziare più in fretta.
•  Larp-AMD in CNF ||| •  Larp-AMD in CNF
•  Larpcity in CNF ||| •  Larpcity in CNF
•  Original CNF in CNF ||| •  CNF originale in CNF
Quick Play will be more useful and better looking. ||| Quick Play sarà più utile e avrà un aspetto migliore.
The Mods section will be improved and its mod list expanded. ||| La sezione Mod sarà migliorata e la sua lista ampliata.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Verranno aggiunti i runner Vodka, Larp-dilih e Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Vuoi una nuova lingua nel launcher? Invia la richiesta tramite il link Domande e richieste in basso a sinistra.
Add Custom Runner ||| Aggiungi runner personalizzato
Add to favourites ||| Aggiungi ai preferiti
Remove from favourites ||| Rimuovi dai preferiti
Remove this custom runner? ||| Rimuovere questo runner personalizzato?
Open page ||| Apri pagina
Installed ||| Installato
Has its own page: Launch > {0} ||| Ha una pagina propria: Avvio > {0}
Settings on its own page ||| Impostazioni nella sua pagina
Open its page: settings, updates and the log. ||| Apre la sua pagina: impostazioni, aggiornamenti e log.
Game Settings ||| Impostazioni di gioco
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| La versione console selezionata qui verrà salvata e i successivi avvii apriranno direttamente la console scelta. Puoi modificare questa opzione più tardi dalle impostazioni in alto a destra di Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Apre la pagina GitHub di Vodka nel browser.
Select Version ||| Scegli versione
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Scegli qualsiasi versione GitHub, incluse le pre-release. Il suo commit viene scaricato e compilato.
Checks whether a newer release or commit is available. ||| Controlla se è disponibile una versione o un commit più recente.
New source is downloaded. Build it to get vodka.exe. ||| È stato scaricato nuovo codice. Compilalo per ottenere vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Solo al primo avvio: Vodka compila gli shader — può richiedere decine di minuti (circa 30–40 min segnalati su una scheda da 16 GB); i caricamenti sono lenti, non chiuderlo. Se dopo la compilazione lo schermo resta grigio o fermo, premi Invio una volta nella finestra del gioco.
Larpcity in Larp Based ||| Larpcity in Larp Based
Original CNF in Larp Based ||| CNF originale in Larp Based
Larp-AMD in Larp Based ||| Larp-AMD in Larp Based
Built from source (Stable or Select Version) ||| Compilato dal codice (stabile o versione scelta)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF basato su Larp
Vodka Mods Folder ||| Cartella mod di Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| La cartella mod dentro la cartella di Vodka (%LOCALAPPDATA%\larp\mods di default). Vodka carica ogni .dll e .asi presente al prossimo avvio. Carica anche le mod nella cartella mods accanto a vodka.exe, che qui non è mostrata. La cartella non si può cambiare qui.
Gimzzy Mods Folder ||| Cartella mod di Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| La cartella mod dentro la cartella di Gimzzy. Il launcher non la crea. La cartella non si può cambiare qui.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy non carica ancora le mod. I file in questa cartella non hanno effetto.
Pipeline / shared cache for Vodka ||| Cache pipeline / condivisa per Vodka
Interface size ||| Dimensione interfaccia
# Play time
Play time ||| Tempo di gioco
No play time yet. It is counted from Play until the game closes. ||| Ancora nessun tempo di gioco. Viene contato da Gioca fino alla chiusura del gioco.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| meno di un minuto
Played: {0} ||| Giocato: {0}
In all: {0} ||| In totale: {0}
Running now ||| In esecuzione
Last played {0} ||| Ultima partita {0}
Played {0} this time, {1} in all. ||| Hai giocato {0} questa volta, {1} in totale.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Quick Play non è ancora configurato. Configuralo prima nella Home.
{0} is not installed. Install it on the Larp Based page first. ||| {0} non è installato. Installalo prima nella pagina Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} non è installato. Installalo prima nel launcher.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Non esiste nessun runner chiamato '{0}'. Usa cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay o l'id di un runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Unisciti al nostro Discord per ricevere assistenza
# Portwatch Mods
Browse Portwatch mods ||| Esplora le mod di Portwatch
Portwatch Mods ||| Mod di Portwatch
Search mods or creators ||| Cerca mod o autori
All categories ||| Tutte le categorie
Most liked ||| Più apprezzate
Newest ||| Più recenti
Mod menus ||| Menu delle mod
Script hooks ||| Hook per script
Graphics ||| Grafica
Fun ||| Divertimento
Multiplayer ||| Multigiocatore
Launchers ||| Launcher
Other ||| Altro
Choose a runner ||| Scegli un runner
No eligible runners ||| Nessun runner idoneo
Only reported working ||| Solo mod segnalate come funzionanti
Creator’s page ↗ ||| Pagina dell’autore ↗
Compatibility ||| Compatibilità
Positive reports / total reports ||| Segnalazioni positive / totali
No compatibility reports yet. ||| Ancora nessuna segnalazione di compatibilità.
Reported working ||| Funziona secondo gli utenti
No reports for this runner. Check compatibility with the creator. ||| Nessuna segnalazione per questo runner. Verifica la compatibilità con l’autore.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilità incerta. Consulta le istruzioni dell’autore.
Choose a runner in the built-in installer. ||| Scegli un runner nel programma di installazione integrato.
Follow the creator’s setup instructions for this project. ||| Segui le istruzioni dell’autore per questo progetto.
Install a supported runner, then refresh. ||| Installa un runner supportato e aggiorna l’elenco.
Choose a runner to review the install. ||| Scegli un runner per verificare l’installazione.
Open installer ||| Apri il programma di installazione
Review install ||| Verifica installazione
View project ||| Vedi progetto
Review installation ||| Verifica installazione
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Installa solo mod di autori fidati. Le mod possono eseguire codice all’avvio del runner.
Files to add ||| File da aggiungere
Existing files will not be replaced. ||| I file esistenti non saranno sostituiti.
VIctory runners share their mods folder. ||| I runner VIctory condividono la cartella delle mod.
No matching mods. Try a different search or filter. ||| Nessuna mod trovata. Cambia la ricerca o il filtro.
See the creator’s page for details. ||| Per i dettagli visita la pagina dell’autore.
Loading Portwatch mods… ||| Caricamento delle mod di Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Segnalazioni in tempo reale non disponibili. È visibile il catalogo pubblicato da Portwatch.
Could not load the Portwatch catalog. ||| Impossibile caricare il catalogo di Portwatch.
Checking the latest release… ||| Verifica dell’ultima versione…
Choose the release file for your runner. ||| Scegli il file della versione per il tuo runner.
Downloading and checking files… ||| Download e verifica dei file…
Installing… ||| Installazione…
Cancelled. ||| Annullato.
The request timed out. Try again. ||| Tempo scaduto. Riprova.
No published release was found. Open the creator’s page. ||| Nessuna versione pubblicata. Apri la pagina dell’autore.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Nessun file supportato con SHA-256. Apri la pagina dell’autore.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Questo pacchetto richiede una configurazione particolare. Consulta le istruzioni di installazione dell’autore.
The runner changed or is busy. Check the selection and try again. ||| Il runner è cambiato o è occupato. Controlla la selezione e riprova.
This file already exists. No existing files will be replaced. ||| Questo file esiste già. Nessun file esistente verrà sostituito.
Install VISE with the required plugins in this runner first. ||| Prima installa VISE con i plugin necessari in questo runner.
This package needs ViceHook in the runner’s mods folder. ||| Questo pacchetto richiede ViceHook nella cartella delle mod del runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Questo ASI richiede un solo loader riconoscibile. Consulta le istruzioni dell’autore per VISE o ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| L’hash SHA-256 non corrisponde a quello di GitHub. Nessun file installato.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub sta limitando le richieste. Riprova più tardi o apri la pagina dell’autore.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Questo runner non ha una cartella dedicata alle mod. Controlla le impostazioni o le istruzioni dell’autore.
Wait for the current operation or game to finish. ||| Attendi la fine dell’operazione in corso o della partita.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Aggiunge una scorciatoia a Steam che apre il launcher. Steam deve essere chiuso durante l'aggiunta.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Aggiunge una tua stazione alla ruota radio: musica locale, YouTube, Plex o Spotify. Installa esegue l'installer dell'autore per ogni runner scelto (VISE viene installato anche se manca). Elimina mantiene la musica e le impostazioni. VISE viene rimosso anche quando nessun altro mod lo usa.
Allow Co-Op ||| Consenti Co-Op
Before you start the game, press Runtime and download the required files. ||| Prima di avviare il gioco, premi Runtime e scarica i file richiesti.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Manca Direct3D Agility SDK. Scaricalo in Runtime per abilitare Gioca.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Scarica una build pronta dalle release GitHub del repository. Non viene compilato nulla.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Scarica i file runtime (DLSS, Streamline, FSR, ...) accanto a vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Scarica i file runtime che usa MiniXS, nella sua cartella.
Downloads the newest release and runs its installer. ||| Scarica l'ultima release ed esegue il suo installer.
Downloads the newest stable MiniXS.exe. ||| Scarica l'ultimo MiniXS.exe stabile.
Drop a runner folder to use it ||| Trascina una cartella del runner per usarla
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Per Darner, abilita i mod quando richiesto durante l'installazione. Puoi anche cambiare Carica mod in Impostazioni di gioco → Altre impostazioni → Strumenti. Riavvia il gioco, poi premi F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trovata automaticamente: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. L'ID del titolo è diverso su ogni computer, quindi il launcher lo cerca per te. La cartella non può essere modificata qui.
Game settings: to change the game's settings, press F10 in the game. ||| Impostazioni di gioco: per cambiare le impostazioni del gioco, premi F10 in gioco.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod di gameplay per VIctory, darner e i runner larp. L'installazione chiede per quale runner è.
Install Stable ||| Installa stabile
Install latest release ||| Installa ultima release
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Controlli di tastiera e mouse per Vodka, tramite l'installer della release. Installa scarica l'ultima release e la verifica.
More runners will be added in the future. ||| Altri runner verranno aggiunti in futuro.
Music folder ||| Cartella musica
New Mods ||| Nuovi mod
Nothing is copied, moved or downloaded. ||| Nulla viene copiato, spostato o scaricato.
Open the LarpCity error guide ||| Apri la guida agli errori di LarpCity
Pick any release, pre-releases included. ||| Scegli una release qualsiasi, incluse le pre-release.
Remove truekeys from Vodka ||| Rimuovi truekeys da Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam mostra questo nome per la scorciatoia di Americas Launcher. Dopo averlo cambiato, fai di nuovo clic su Aggiungi il tuo runner a Steam.
The commit of the latest GitHub release (recommended). ||| Il commit dell'ultima release GitHub (consigliato).
The newest release with a Windows zip or exe. ||| L'ultima release con uno zip o exe per Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notifiche di sblocco, un elenco di avanzamento e la checklist del 100%. Installa Achievements.dll nei runner scelti: Vodka, Community CNF-Larp, Larp-AMD e MiniXS. Premi F11 in gioco per vedere l'elenco.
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
original ||| originale
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Le modifiche vengono salvate subito. Il gioco legge la maggior parte di esse mentre è in esecuzione.
Choose a SumoNoir Achievements version to download: ||| Scegli una versione di SumoNoir Achievements da scaricare:
Choose a Vise Mod + Custom Radio version to download: ||| Scegli una versione di Vise Mod + Custom Radio da scaricare:
Choose the folder that has {0} ||| Scegli la cartella che contiene {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Scegli la cartella madre della cartella dati, cache o mod di Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Chiudi prima Steam, poi riprova. Steam riscrive il suo file di scorciatoia mentre è in esecuzione, quindi la modifica andrebbe persa.
Close the game first, then install or remove truekeys. ||| Chiudi prima il gioco, poi installa o rimuovi truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Chiudi prima il gioco. Un salvataggio non può essere ripristinato mentre un gioco è in esecuzione.
Continue? ||| Continuare?
Contributions ||| Contributi
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start completato. Le esportazioni dei salvataggi, i dati, i mod e le cartelle personalizzate sono stati mantenuti.
Could not download Kerosene:  ||| Impossibile scaricare Kerosene: 
Could not download Menyoo DX12:  ||| Impossibile scaricare Menyoo DX12: 
Could not download Vise Mod + Custom Radio:  ||| Impossibile scaricare Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Impossibile ottenere l'installer di Vise Mod + Custom Radio per rimuoverlo: 
Could not install SumoNoir Achievements:  ||| Impossibile installare SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Impossibile spostare la cartella MiniXS: 
Could not move the Vodka folder:  ||| Impossibile spostare la cartella Vodka: 
Could not open the music folder:  ||| Impossibile aprire la cartella musica: 
Could not open truekeys.ini:  ||| Impossibile aprire truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Impossibile leggere la pagina delle release di SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Impossibile leggere le release di SumoNoir Achievements: 
Could not read the Vise Mod + Custom Radio release page:  ||| Impossibile leggere la pagina delle release di Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| Impossibile leggere le release di Vise Mod + Custom Radio: 
Could not start the Kerosene script:  ||| Impossibile avviare lo script di Kerosene: 
Could not start the Menyoo installer:  ||| Impossibile avviare l'installer di Menyoo: 
Could not start the Vise Mod + Custom Radio installer:  ||| Impossibile avviare l'installer di Vise Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Elimina Achievements.dll da: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Scarica i file runtime che usa Vodka. "Scarica tutto" mette ogni file accanto a vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Abilitare i mod per Darner? Darner caricherà ogni DLL nella sua cartella dei mod alla prossima avvio.
Install Achievements.dll into: ||| Installa Achievements.dll in:
Install an older SumoNoir Achievements ||| Installa una versione precedente di SumoNoir Achievements
Install an older Vise Mod + Custom Radio ||| Installa una versione precedente di Vise Mod + Custom Radio
Install into the plugins folder of: ||| Installa nella cartella plugins di:
Installs on this PC ||| Installati su questo PC
Kerosene is not installed for any runner. ||| Kerosene non è installato per nessun runner.
Larp build (not recognised) ||| Build larp (non riconosciuta)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Sposta cartella Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Nessuna release di SumoNoir Achievements con un Achievements.dll è stata trovata.
No Vise Mod + Custom Radio release with  ||| Nessuna release di Vise Mod + Custom Radio con 
No default builds or caches to remove. Custom folders are kept. ||| Nessuna build predefinita o cache da rimuovere. Le cartelle personalizzate vengono mantenute.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nessun runner larp o Vodka con il suo exe di gioco è stato trovato. Imposta prima la cartella del runner (sotto il suo pulsante Gioca).
No releases with a Windows zip or exe were found. ||| Nessuna release con uno zip o exe per Windows è stata trovata.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Nessun runner ha ancora una cartella dei salvataggi. Avvia una volta un runner in modo che venga creata la sua cartella dei salvataggi (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Nessun runner trovato in quella cartella. Trascina la cartella che contiene il .exe del runner.
No runner with its game exe was found. Install the runner first, then try again. ||| Nessun runner con il suo exe di gioco trovato. Installa prima il runner, poi riprova.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nessun runner con il suo exe di gioco trovato. Imposta prima la cartella del runner (sotto il suo pulsante Gioca).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Nessun salvataggio trovato in quella cartella. Scegli una cartella dei salvataggi, la cartella data che contiene TITLE_ID\saves, o la cartella del runner che contiene data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Niente trovato. Trascina invece la cartella del runner sul launcher.
Pick a place outside the Vodka folder. ||| Scegli un percorso al di fuori della cartella Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| La modalità portatile richiede una cartella scrivibile. Sposta il launcher in una cartella in cui puoi scrivere.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Rimuovere truekeys dalla cartella del gioco? Viene eliminato anche il suo truekeys.ini (le tue assegnazioni dei tasti). Copia prima quel file se vuoi conservarlo.
Restore this save into  ||| Ripristina questo salvataggio in 
Search finished. ||| Ricerca terminata.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Imposta prima il gioco (la sua cartella e game.exe). truekeys va nella cartella del gioco.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Più runner usano questa cartella. Controlla la cartella mostrata sotto il pulsante Gioca di ogni runner prima di eliminarla.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Qualcosa è andato storto. Il launcher resta aperto; riavvialo se non si comporta come previsto. I dettagli sono anche in crash.log.
That folder is gone. ||| Quella cartella non esiste più.
The Vodka folder was moved to:  ||| La cartella Vodka è stata spostata in: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Il salvataggio attuale lì viene prima copiato nel backup, poi sostituito. La cartella sostituita viene conservata come saves.replaced fino al prossimo ripristino o installazione.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Il gioco non ha ancora creato il suo file delle impostazioni. Avvia il gioco una volta (Avvia gioco), poi apri di nuovo Impostazioni di gioco.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Il gioco si trova in più cartelle. Scegli quella da usare; puoi cambiarla nelle Impostazioni.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Il gioco non è stato trovato. Scegli tu la Cartella di gioco e l'Eseguibile di gioco.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Il launcher non riconosce questa build. Scegli la pagina che dovrebbe eseguirla. Installa o Aggiorna su quella pagina sostituirebbe i suoi file, e il launcher chiede prima di farlo.
The minixs folder in that location is not empty. Pick another folder. ||| La cartella minixs in quella posizione non è vuota. Scegli un'altra cartella.
The save folder is gone. Start Vodka once, then press Refresh. ||| La cartella dei salvataggi non esiste più. Avvia Vodka una volta, poi premi Aggiorna.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| La cartella dei salvataggi non esiste più. Avvia una volta un runner basato su Victory, poi premi Aggiorna.
The save folder is gone. Start the runner once, then press Refresh. ||| La cartella dei salvataggi non esiste più. Avvia una volta il runner, poi premi Aggiorna.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Configurazione non completata: configure non è terminato. Controlla il log, poi scegli di nuovo questa versione CNF in Avvio rapido per eseguire di nuovo configure.
This backup is locked. ||| Questo backup è bloccato.
This replaces the runner files in a folder you chose yourself: ||| Questo sostituisce i file del runner in una cartella scelta da te:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Questo esegue il programma sotto con nvprofile. Modifica il profilo del driver NVIDIA per vodka.exe e per qualsiasi altra applicazione che lo condivide. L'impostazione resta dopo la disinstallazione di Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Questa release di truekeys non ha un elenco SHA-256, quindi il download non può essere verificato. Installarla comunque?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Questo victory.exe non dice a quale runner appartiene. Scegli il runner che dovrebbe usarlo.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Per aggiungere una cartella CNF scaricata da te, clicca su Scegli cartella sotto il pulsante Gioca, oppure trascina la cartella sul launcher.
Use this folder for {0}? ||| Usare questa cartella per {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE non è stato rimosso, perché il suo installer non può essere scaricato: 
VIctory build (not recognised) ||| Build VIctory (non riconosciuta)
Vodka now uses  ||| Vodka ora usa 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Attendi il completamento dell'operazione o del gioco in corso prima di modificare un Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Attendi il completamento dell'operazione o del gioco in corso prima di cambiare la cartella.
Wait for the current operation or game to finish before deleting files. ||| Attendi il completamento dell'operazione o del gioco in corso prima di eliminare i file.
Wait for the current operation or game to finish before resetting storage. ||| Attendi il completamento dell'operazione o del gioco in corso prima di reimpostare lo spazio di archiviazione.
Which CNF version should Quick Play use? ||| Quale versione di CNF deve usare Avvio rapido?
Which copy of the game? ||| Quale copia del gioco?
Which runner is Kerosene for? ||| Per quale runner è Kerosene?
Which runner is Menyoo for? ||| Per quale runner è Menyoo?
Which runner is this? ||| Quale runner è questo?
You can change it in Settings. ||| Puoi cambiarlo nelle Impostazioni.
You have ||| Hai
Your game was found and selected: ||| Il tuo gioco è stato trovato e selezionato:
is ready to install ||| è pronto per l'installazione
truekeys is not installed in the game folder yet. ||| truekeys non è ancora installato nella cartella del gioco.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} non si trova in quella cartella. Scegli la cartella che contiene il suo .exe.
Select your language ||| Seleziona la lingua
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Benvenuto in Americas Launcher. Questo launcher configura, aggiorna, compila e avvia automaticamente i livelli di compatibilità di Xbox Series X|S (GDK). Questo progetto è destinato solo ai giochi che possiedi legalmente, estratti sul tuo PC. Americas Launcher non include, non scarica e non distribuisce giochi, chiavi o file SDK delle console.
Lets Start: ||| Iniziamo:
Select Game folder and exe: ||| Seleziona cartella e exe del gioco:
We recommend selecting the game folder and exe. ||| Ti consigliamo di selezionare la cartella e l'exe del gioco.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| L'exe del gioco deve trovarsi direttamente nella cartella del gioco. In caso contrario, sposta prima l'exe del gioco nella cartella del gioco.
Let's begin ||| Iniziamo
Welcome to ||| Ti diamo il benvenuto in
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Premi Gioca per avviare il gioco con il tuo runner. Se hai saltato il runner, premi prima qui Avvia configurazione.
Install, update and start the other runners. ||| Installa, aggiorna e avvia gli altri runner.
Add mods to your runners and open their mod folders. ||| Aggiungi mod ai tuoi runner e apri le loro cartelle mod.
Change the game folder, the exe, the language and more. ||| Cambia la cartella del gioco, l'exe, la lingua e altro.
You can choose them on the first page of this setup. ||| Puoi sceglierli nella prima pagina di questa configurazione.
Set folder and exe ||| Cartella ed exe
How to use ||| Come usarlo
empty ||| vuoto
Back ||| Indietro
Skip ||| Salta
Finish ||| Fine
Welcome ||| Benvenuto
to ||| in
Setup your Runner ||| Configura il tuo runner
Xbox console ||| Console Xbox
Resolution ||| Risoluzione
Installing ||| Installazione in corso
Install Done ||| Installazione completata
Building ||| Compilazione in corso
Build Done ||| Compilazione completata
The install did not finish. Check the log. ||| L'installazione non è terminata. Controlla il log.
The build did not finish. Check the log. ||| La compilazione non è terminata. Controlla il log.
Building can take 5 to 10 minutes. Please wait. ||| La compilazione può richiedere da 5 a 10 minuti. Attendi.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS installa l'ultima versione stabile. Non c'è nulla da compilare.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Clicca su uno dei runner qui sotto per configurare il tuo runner, oppure su Altri runner per installarne altri.
Other runners ||| Altri runner
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Alcuni file del codice sorgente di questo runner sono stati modificati su questo PC e l'aggiornamento li cambia a sua volta:
Replace them with the new version? A copy of your files is saved first. ||| Sostituirli con la nuova versione? Prima viene salvata una copia dei tuoi file.
Uninstall ||| Disinstalla
Uninstall this recomp from your device. ||| Disinstalla questo recomp dal tuo dispositivo.
Uninstall Darner from your device. ||| Disinstalla Darner dal tuo dispositivo.
Uninstall this CNF runner from your device. ||| Disinstalla questo runner CNF dal tuo dispositivo.
Delete FoxHound's installed files? ||| Eliminare i file installati di FoxHound?
The launcher did not download this copy, so it does not delete it. ||| Il launcher non ha scaricato questa copia, quindi non la elimina.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Meteo più variato
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Quando questa mod è in esecuzione, l'impostazione Weather fix di Vodka viene disattivata.
Weather Settings ||| Impostazioni meteo
Opens VarIableWeather.ini in the mods folder. ||| Apre VarIableWeather.ini nella cartella dei mod.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Il meteo arriva a periodi: prima il meteo del gioco, poi un meteo instabile di nuvole, pioggia, tuoni e tempeste. L'installazione chiede per quale runner è. Impostazioni meteo modifica VarIableWeather.ini (durata dei periodi, variabilità, uragani).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Premi F8 nel gioco per aprire il menu di SixM. Scegli un server per giocare insieme.
Host server ||| Ospita un server
Opens the hosting guide. ||| Apre la guida all'hosting.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Multiplayer per Larp: vedersi, guidare, combattere e parlare insieme. L'installazione chiede per quale runner è. Ospita un server spiega come avviarne uno.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Scuro
Light ||| Chiaro
System ||| Sistema
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Disattivato per impostazione predefinita. Attivalo per condividere una sola cartella di salvataggi tra i runner dello stesso gioco. Ogni runner mantiene le proprie impostazioni.
""";
}
