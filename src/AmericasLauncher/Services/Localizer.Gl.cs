// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Galician text. Keep placeholders and literal command lines intact.
public static partial class Localizer
{
    private const string GlData = """
Actions ||| Accións
Updates ||| Actualizacións
Check for all updates ||| Buscar todas as actualizacións
Checks installed runners in this list ||| Comproba os runners instalados desta lista
No installed runners ||| Non hai runners instalados
Not checked ||| Sen comprobar
- New Update available ||| - Actualización dispoñible
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Pechar
Github Page ||| Páxina de GitHub
Home ||| Inicio
Launch ||| Iniciar
Save ||| Partidas gardadas
Mods ||| Mods
Port Status ||| Estado da adaptación
Runners ||| Executores
Settings ||| Configuración
Language ||| Idioma
A new launcher update is available ||| Hai unha nova versión do iniciador
Questions & Requests? ||| Preguntas ou suxestións?
Collapse menu ||| Contraer o menú
Expand menu ||| Expandir o menú
General ||| Xeral
Library ||| Biblioteca
More ||| Máis
Show runner pages ||| Amosar as páxinas dos runners
Hide runner pages ||| Agochar as páxinas dos runners
Latest ||| Última
Contributors ||| Colaboradores
release ||| versión
releases ||| versións
Newer ||| Máis recente
Older ||| Máis antiga
change ||| cambio
changes ||| cambios
areas ||| áreas
fix ||| corrección
fixes ||| correccións
Fix ||| corrección
Click here ||| Feixe clic aquí
Rename this runner ||| Cambiar o nome do executor
Launch options for this runner ||| Opcións de inicio do executor
Runner Status ||| Estado do executor
Please select a runner ||| Selecciona un executor
Runner Settings ||| Configuración do executor
GPU: Off ||| GPU: desact.
Console: OFF ||| Consola: non
Console: N/A ||| Consola: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Escolle AMD ou Nvidia segundo a túa tarxeta gráfica. Escolle Desactivado para desactivar os axustes recomendados.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Feixe clic para alternar entre Xbox Series X, Xbox Series S e non para este runner.
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga ou actualiza o código fonte do executor con Git. Este paso non compila nin executa o código.
Install / Update ||| Instalar / Actualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila o código xa descargado. O código non se actualiza.
▶  Launch Game ||| ▶  Iniciar xogo
Ultrawide (native) ||| Ultrapanorámica (nativa)
Start maximized ||| Iniciar coa xanela maximizada
Emulator version: - ||| Versión do emulador: -
Emulator version: not installed ||| Versión do emulador: non instalado
Emulator version: unknown ||| Versión do emulador: descoñecida
Emulator version: {0} ||| Versión do emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aínda sen compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Vai a Configuración e selecciona o cartafol do xogo e o ficheiro executable.
Send ||| Enviar
Git is unavailable ||| Git non está dispoñible
Downloaded, not built ||| Descargado, sen compilar
Not installed ||| Non instalado
Checking for updates... ||| Buscando actualizacións...
Source newer than build ||| Código máis recente que a compilación
Up to date ||| Ao día
New update available ||| Actualización dispoñible
Could not check for updates ||| Non se puido buscar actualizacións
Best with Both ||| Mellor con ambas
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| Un só runner para os dous fabricantes. Ten un botón AMD | NVIDIA arriba: atopa a túa tarxeta e abre a edición correcta.
Best with Nvidia ||| Mellor con Nvidia
Best with Unknown ||| Mellor con descoñecida
Custom GitHub Repository ||| Repositorio de GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: o executor está instalado e ao día.
Red: Runner repository was deleted or is no longer working. ||| Vermello: o repositorio do executor foi eliminado ou xa non funciona.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarelo: hai código novo no repositorio (Actualizar código) ou está descargado pero sen compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarelo: o executor está instalado, pero hai unha actualización dispoñible.
Black: Runner is not built yet. ||| Negro: o executor aínda non está compilado.
Black: Runner is not installed yet. ||| Negro: o executor aínda non está instalado.
Welcome to Americas Launcher ||| Dámosche a benvida a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un executor, elixe os teus axustes e lanza a túa propia copia do xogo. O iniciador é gratuíto e sempre o será.
Quick Play ||| Inicio rápido
Start setup ||| Iniciar configuración
Check Update ||| Buscar actualizacións
Build ||| Compilar
Play ||| Xogar
Update ||| Actualizar
Quick Play settings ||| Configuración do inicio rápido
Change Settings ||| Cambiar a configuración
New Setup ||| Nova configuración
Delete Setup ||| Eliminar configuración
Planned / Future Updates ||| Actualizacións planificadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Engadiranse máis idiomas ao iniciador (xa están dispoñibles inglés, ruso, español, francés, turco, polaco, portugués e chinés simplificado).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Engadirase o executor Kelvaroq. O seu desenvolvedor aínda o está creando e engadirase aquí cando se publique.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Admitiranse as actualizacións dos executores, e o iniciador manterase ao día con elas.
Release Notes ||| Notas da versión
Record run ||| Gravar proba
Frame count ||| Fotogramas
Slowest {0} · FPS ||| {0} máis lento · FPS
Measure performance ||| Medir o rendemento
Use the same route and settings. FPS is based on PresentMon intervals. ||| Usa a mesma ruta e configuración. Os FPS calcúlanse cos intervalos de PresentMon.
Import CSV ||| Importar CSV
Copy report ||| Copiar informe
Export JSON ||| Exportar JSON
Clear results ||| Borrar resultados
Average FPS ||| FPS medios
Duration (s) ||| Duración (s)
Swap chains ||| Cadeas de intercambio
Start a game or import a PresentMon CSV. ||| Inicia un xogo ou importa un CSV de PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Executar esta consola de PresentMon? A captura comeza en 5 segundos.
Reports include measurements only. ||| Os informes só inclúen medicións.
Capture failed. Check the game and PresentMon. ||| Fallou a captura. Comproba o xogo e PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Escolle un CSV dun só proceso con MsBetweenPresents.
Report copied. ||| Informe copiado.
Copy or save log ||| Copiar ou gardar o rexistro
Copy log ||| Copiar rexistro
Save log ||| Gardar rexistro
Log copied. ||| Rexistro copiado.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Ocultáronse as rutas habituais. Elimina os demais datos persoais antes de compartilo.
Apply ||| Aplicar
Vodka in Larp Based ||| Vodka en Larp Based
Gimzzy in Larp Based ||| Gimzzy en Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| O xogo non precisa todos os compoñentes de execución. Descarga só os que necesites.
Buy me a coffee ||| Convídame a un café
Runner: {0}. Check Update, Build, then Play. ||| Executor: {0}. Buscar actualización, Compilar e logo Xogar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configúrao unha vez: elixe un executor e os seus axustes. Despois só queda Buscar actualización, Compilar e Xogar.
Darner has nothing to build: Update downloads darner.exe. ||| Darner non ten nada que compilar: Actualizar descarga darner.exe.
Setup saved. Press Check Update. ||| Configuración gardada. Preme Buscar actualización.
Checking... ||| Comprobando...
darner.exe is not downloaded yet. Press Update. ||| darner.exe aínda non está descargado. Preme Actualizar.
A new release is available ({0}). Press Update. ||| Hai unha versión nova ({0}). Preme Actualizar.
A new release is available. Press Update. ||| Hai unha versión nova. Preme Actualizar.
Up to date. ||| Ao día.
Not installed yet. Press Update to download it, then Build. ||| Aínda non está instalado. Preme Actualizar para descargalo e logo Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este Custom Runner aínda non ten URL de GitHub. Usa a engrenaxe > Cambiar axustes.
Could not read the latest release. ||| Non se puido ler a última versión.
Could not check (offline or git missing). ||| Non se puido comprobar (sen conexión ou falta git).
Could not check: {0} ||| Non se puido comprobar: {0}
Rename runner ||| Cambiar o nome do executor
Name for this Custom Runner: ||| Nome deste Custom Runner:
OK ||| Aceptar
Cancel ||| Cancelar
Next ||| Seguinte
1. Choose the runner for Quick Play: ||| 1. Elixe o executor para o inicio rápido:
Darner: DLSS settings ||| Darner: axustes de DLSS
{0}: Custom Runner settings ||| {0}: axustes do Custom Runner
{0}: Recommended settings & Launch options ||| {0}: axustes recomendados e opcións de lanzamento
Save and finish setup ||| Gardar e terminar a configuración
Save and close ||| Gardar e pechar
New Custom Runner ||| Novo Custom Runner
{0}: settings ||| {0}: axustes
Add runner ||| Engadir runner
Enter the GitHub URL of this Custom Runner first. ||| Primeiro introduce a URL de GitHub deste Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Eliminar a configuración de inicio rápido? Os executores instalados e os seus axustes consérvanse.
Start a new setup? It replaces the current one. ||| Iniciar unha nova configuración? Substituirá a actual.
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antes chamábase Nvidia - VIctory: agora chámase Darner, pero funciona igual. Mellor con Nvidia. Instalar descarga o darner.exe máis recente das versións de Darner en git.gtahub.st; Xogar con Framegen iníciao e mostra o seu rexistro abaixo.
1. Get the runner ||| 1. Obter o executor
Install ▾ ||| Instalar ▾
Install last ||| Instalar a última
Install old ||| Instalar unha antiga
Downloads the newest darner.exe. ||| Descarga o darner.exe máis recente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Instalar a última» descarga o darner.exe máis recente. «Instalar unha antiga» déixache elixir unha versión anterior. Ambas preguntan onde gardalo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Elixe unha versión anterior de darner.exe, por se a máis recente falla.
Install an older version ||| Instalar unha versión antiga
Choose a release of darner.exe to download: ||| Elixe unha versión de darner.exe para descargar:
Loading releases... ||| Cargando versións...
Could not load the releases: {0} ||| Non se puideron cargar as versións: {0}
No releases with a darner.exe were found. ||| Non se atoparon versións con darner.exe.
{0}  (installed) ||| {0}  (instalada)
Check for Updates ||| Buscar actualizacións
Checks whether the runner has a newer release. ||| Comproba se o executor ten unha versión máis recente.
2. Play ||| 2. Xogar
Play with Framegen ||| Xogar con Framegen
Starts the downloaded darner.exe. ||| Inicia o darner.exe descargado.
Stop ||| Deter
3. DLSS settings ||| 3. Axustes de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Os mesmos axustes que o menú F1 do xogo, gardados en darner-settings.txt (só cámbianse estes; o resto do arquivo queda igual). Aplícanse no próximo inicio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para cambiar estes axustes, instala o executor Darner e executa o xogo unha vez. O arquivo de axustes créase automaticamente ao executalo.
Frame generation ||| Xeración de fotogramas
FRAME GEN TYPE ||| tipo de XERACIÓN de fotogramas
FRAME RATE CAP ||| LÍMITE de fps
CONSOLE ||| consola
SERIES X PICTURE ||| imaxe SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| imaxe SERIES S (define o modo DLSS)
DLSS MODEL ||| modelo DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod que non é deste proxecto: xeración de fotogramas DLSS en cartóns RTX 20 e 30.
FPS at the top ||| FPS arriba
Shows the frame rate at the top of the picture. ||| Mostra a taxa de fotogramas na parte superior da imaxe.
Stats panel (F3) ||| Panel de estatísticas (F3)
The stats panel in the game. ||| O panel de estatísticas do xogo.
Fullscreen (no border) ||| Pantalla completa (sen bordos)
Mouse capture ||| Captura do rato
Mouse and keyboard ||| Rato e teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Xógase con rato e teclado (as teclas cámbianse no xogo: F1 > KEY BINDINGS).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Precargar shaders (só no próximo inicio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crea todos os shaders antes de iniciar o xogo: tarda un intre, quizá moito. Faise unha vez, no próximo Xogar con Framegen.
Other settings ||| Outros axustes
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| O resto do menú F1 do xogo: axustes de imaxe, controis e interruptores de rendemento. Gárdanse co mesmo botón Gardar.
Save settings ||| Gardar axustes
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Consello: unha vez dentro do xogo, preme F1 para abrir o seu propio menú de axustes (DLSS, xeración de fotogramas, límite de fps e máis).
Log ||| Rexistro
Installed: {0} (release {1}) ||| Instalado: {0} (versión {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Aínda non está instalado. Fai clic en Instalar.
Downloading darner.exe... ||| Descargando darner.exe...
Downloading darner.exe... {n0}% ||| Descargando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Descargando darner.exe... {n0} MB
Install failed: {0} ||| Erro ao instalar: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Última versión: {0}. A versión instalada descoñécese: fai clic en Instalar para actualizar.
Up to date (release {0}). ||| Ao día (versión {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Hai unha actualización dispoñible ({0} -> {1}). Fai clic en Instalar para actualizar.
Could not check (offline?). ||| Non se puido comprobar (sen conexión?).
Loaded from {0} ||| Cargado desde {0}
Saved. Applies at the next start of darner.exe. ||| Gardado. Aplicarase no próximo inicio de darner.exe.
Could not save: {0} ||| Non se puido gardar: {0}
Choose the folder with your game files and exe ||| Elixe o cartafol cos arquivos e o exe do xogo
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe debe descargarse no cartafol onde están os arquivos do xogo e o seu exe (o cartafol que contén game_scarlett_master.exe).
Next, choose that folder. ||| A continuación, elixe ese cartafol.
Mouse and keyboard defaults (Darner) ||| Valores por defecto de rato e teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activa «Rato e teclado» e garda. No xogo, preme F1 > Key bindings (mouse and keyboard) para cambiar as teclas. Gárdanse en bindings.ini en {0}.
Sensitivity ||| Sensibilidade
Move up ||| Avanzar
Move down ||| Retroceder
Move left ||| Mover á esquerda
Move right ||| Mover á dereita
Right trigger (RT) ||| Gatillo dereito (RT)
Left trigger (LT) ||| Gatillo esquerdo (LT)
Left bumper (LB) ||| Botón esquerdo (LB)
Right bumper (RB) ||| Botón dereito (RB)
Left stick click (LS) ||| Pulsar stick esquerdo (LS)
Right stick click (RS) ||| Pulsar stick dereito (RS)
Menu ||| Menú
View ||| Vista
D-pad up ||| Cruceta arriba
D-pad down ||| Cruceta abaixo
D-pad left ||| Cruceta esquerda
D-pad right ||| Cruceta dereita
Data is fetched live from  ||| Os datos obtéñense en directo de
Loading... ||| Cargando...
Refresh ||| Actualizar
Overall progress · closest effort to playable ||| Progreso xeral · o proxecto máis próximo a ser xogable
Top 3 avg: --% ||| Media do top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media do top 3: {0}% · Alcanzado: {1}
Story progress ||| Progreso da historia
Rendering ||| Renderizado
Performance ||| Rendemento
Stability ||| Estabilidade
What changed ||| Que cambiou
Click any runner to open its GitHub repository in your browser. ||| Fai clic en calquera executor para abrir o seu repositorio de GitHub no navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independente. Abre o seu repositorio de GitHub.
Report a test ||| Informar dunha proba
Failed to load: {0} ||| Erro ao cargar: {0}
All Victory-based runners support this page. ||| Todos os executores baseados en Victory admiten esta páxina.
Save folder ||| Cartafol de partidas
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atópase automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. O identificador do xogo é distinto en cada computador, así que o iniciador búscao por ti. O cartafol non se pode cambiar aquí.
Open save folder ||| Abrir o cartafol de partidas gardadas
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Aínda non hai cartafol de partidas. Instala o executor Darner e executa o xogo unha vez; o cartafol créase automaticamente.
Only works with the Darner based runner. ||| Só funciona co executor baseado en Darner.
Mods folder ||| Cartafol de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. O iniciador créao se non existe. O executor carga todos os .dll dela no próximo inicio. O cartafol non se pode cambiar aquí.
Open mods folder ||| Abrir o cartafol de mods
No mods are installed. ||| Non hai mods instalados.
Installed in the mods folder: {0} ||| Instalados no cartafol de mods: {0}
The mods folder could not be created: {0} ||| Non se puido crear o cartafol de mods: {0}
Open folder ||| Abrir o cartafol
Could not open the folder: {0} ||| Non se puido abrir o cartafol: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Configura o cartafol do xogo, a ruta do executable, o almacenamento e as actualizacións do launcher.
Auto Update: OFF ||| Actualización automática: non
Auto Update: ON ||| Actualización automática: SI
Discord RPC: OFF ||| Discord RPC: non
Discord RPC: ON ||| Discord RPC: SI
Show Build: OFF ||| Mostrar compilación: non
Show Build: ON ||| Mostrar compilación: SI
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar agora
Game Folder ||| Cartafol do xogo
Select Game Folder ||| Seleccionar cartafol do xogo
Game Executable ||| Executable do xogo
Select Game Exe ||| Seleccionar exe do xogo
In Settings, select the folder containing your game files. ||| Na configuración, escolle o cartafol que contén os ficheiros do xogo.
In Settings, select the game's .exe file inside the Game Folder. ||| Na configuración, escolle o ficheiro .exe do xogo dentro do cartafol do xogo.
Use the folder containing this .exe as your new Game Folder? ||| Queres usar o cartafol que contén este .exe como novo cartafol do xogo?
Open Settings ||| Abrir a configuración
Custom Runners ||| Executores personalizados
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runners que engadiches desde a lista de Inicio. Introduce a URL do repositorio de GitHub sen «.git» ao final. Exemplo: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Bórranse o seu nome e a súa URL. Os ficheiros instalados consérvanse.
GitHub repository URL ||| URL do repositorio de GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Exemplo: https://github.com/Marvisak/VIctory (sen «.git» ao final)
Progress and logs for {0} are on its page. ||| O progreso e os rexistros de {0} están na súa páxina.
Recommended Settings & Launch Options ||| Axustes recomendados e opcións de lanzamento
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| O que recomenda o proxecto de cada executor (elixe o teu GPU na pantalla de lanzamento) e os teus propios argumentos e variables adicionais. Os teus teñen prioridade sobre os recomendados.
Recommended settings ||| Axustes recomendados
Recommended settings: ON ||| Axustes recomendados: SI
Recommended settings: OFF ||| Axustes recomendados: non
Launch options ||| Opcións de lanzamento
RUNNER ||| EXECUTOR
EXTRA ARGUMENTS ||| argumentos adicionais
Added after the runner's own arguments, e.g. --console series-s ||| Engádense despois dos argumentos propios do executor, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES de contorna
Name ||| Nome
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Aínda non hai ningunha. Engade unha ou pega unha lista de liñas NAME=value.
+ Add ||| + Engadir
Add a variable ||| Engadir unha variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Engade liñas NAME=value desde o portapapeis
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variables como liñas NAME=value
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quita todas as variables deste executor
Storage & Cache ||| Almacenamento e caché
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start elimina as compilacións e cachés predeterminadas. Consérvanse as partidas, os mods e os cartafoles personalizados.
Remove the builds and caches listed below? ||| Eliminar as compilacións e cachés da lista?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Eliminaranse os ficheiros destes cartafoles agás data, saves e mods. Conservaranse as partidas exportadas, os cartafoles personalizados e os ficheiros do xogo.
Cool Start (Reset) ||| Cool Start (restablecer)
Review default builds and caches before deleting them ||| Revisa as compilacións e cachés predeterminadas antes de eliminalas
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Cartafoles personalizados
Runners Folder ||| Cartafol de executores
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Executores instalados
Delete ||| Borrar
Review Before Build: OFF ||| Revisar antes de compilar: non
Review Before Build: ON ||| Revisar antes de compilar: SI
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga o executor con git, non compila nin executa nada) e Compilar (compila o código descargado sen actualizalo), para poder revisar o código novo dun executor antes de compilarlo.
Select Custom Runners Directory ||| Selecciona o cartafol de executores personalizados
Select Custom Pipeline / Shader Cache Directory ||| Selecciona o cartafol do caché de pipelines / shaders
Select the game folder ||| Selecciona o cartafol do xogo
Select the game exe (game_scarlett_master.exe) ||| Selecciona o exe do xogo (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Os axustes recomendados están desactivados para Darner (o executor xestiona os seus propios axustes).
GPU is set to Off — recommended settings are disabled. ||| A GPU está desactivada: os axustes recomendados están desactivados.
This runner has no recommended settings. ||| Este executor non ten axustes recomendados.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variables de contorna: ningunha.
Environment variables: ||| Variables de contorna:
No runners are installed yet. Install one on the Launch page first. ||| Aínda non hai executores instalados. Primeiro instala un na páxina de lanzamento.
Nothing to paste: copy lines like NAME=value first. ||| Nada que pegar: primeiro copia liñas como NAME=value.
Nothing to copy yet. ||| Aínda non hai nada que copiar.
Copied {n0} variable(s) to the clipboard. ||| Copiáronse {n0} variable(s) ao portapapeles.
Could not copy: {0} ||| Non se puido copiar: {0}
Not saved: {0} ||| Non gardado: {0}
Saved. No launch options. It starts normally. ||| Gardado. Sen opcións de lanzamento. Iníciase con normalidade.
No launch options. It starts normally. ||| Sen opcións de lanzamento. Iníciase con normalidade.
Saved. {n0} variable(s), arguments: {1}. ||| Gardado. {n0} variable(s), argumentos: {1}.
Saved. {n0} variable(s). ||| Gardado. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), argumentos: {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Engade un nome.
A name cannot contain =. ||| Un nome non pode conter «=».
This name is already in a row above. ||| Este nome xa está nunha fila anterior.
No releases published yet (current: v{0}). ||| Aínda non hai versións publicadas (actual: v{0}).
Update available: {0} (current: v{1}). ||| Actualización dispoñible: {0} (actual: v{1}).
You are up to date (v{0}). ||| Estás ao día (v{0}).
Latest release: {0} (current: v{1}). ||| Última versión: {0} (actual: v{1}).
Could not check for updates: {0} ||| Non se puido buscar actualizacións: {0}
Update failed: {0} ||| Erro ao actualizar: {0}
Update {0} found, but its download is not ready yet. ||| Atopouse a actualización {0}, pero a súa descarga aínda non está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... o iniciador reiníciase só.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Auto Update failed: {0} ||| Erro na actualización automática: {0}
Downloading update... ||| Descargando actualización...
Extracting update... ||| Extraendo actualización...
Restarting launcher... ||| Reiniciando o launcher...
Downloading update... {0}% ||| Descargando actualización... {0}%
Checking the download... ||| Comprobando a descarga...
Installing update... ||| Instalando actualización...
Error ||| Erro
Cool Start (Clean Reset) ||| Cool Start (restablecemento completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminará todos os executores instalados (Victory / XCL), o caché de pipelines/shaders e restablecerá os arquivos locais de Americas Launcher.
Are you sure you want to start fresh? ||| Seguro que queres empezar de cero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completado. Todos os executores e arquivos locais restablecéronse.
Cool Start failed: {0} ||| Cool Start fallou: {0}
Remove all {n0} environment variable(s) for {1}? ||| Quitar as {n0} variable(s) de contorna de {1}?
Remove all variables ||| Quitar todas as variables
Failed to delete pipeline cache: {0} ||| Non se puido eliminar o caché de pipelines: {0}
Failed to delete {0}: {1} ||| Non se puido eliminar {0}: {1}
No GitHub URL is set for this runner yet. ||| Este executor aínda non ten URL de GitHub.
Could not open browser: {0} ||| Non se puido abrir o navegador: {0}
Before you launch ||| Antes de lanzar
Show Pre-launch Tips: ON ||| Mostrar consellos antes de xogar: SI
Show Pre-launch Tips: OFF ||| Mostrar consellos antes de xogar: non
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Mostra os consellos antes de que empezo o xogo. Desactívao para saltar ese diálogo; podes volver activalo aquí cando queiras.
Don't show this again ||| Non volver mostrar
Before the game starts: ||| Antes de iniciar o xogo:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • A opción Pipeline xa non existe. O xogo recompila o seu caché mentres xogas. Para a segunda ou terceira vez que xogues, os pipelines xa estarán construídos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • A opción Xbox Series S / X non funciona con algúns runners. Se ves unha pantalla negra ou se pecha o xogo, proba a outra versión de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Aconséllase usar os axustes recomendados de cada runner. Podes ver cales son e que fan en Ajustes.
What limits FPS (F2) ||| Que limita os FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Unha liña na parte superior indica que frea a taxa de fotogramas (a tarxeta, a CPU, shaders aínda en creación) e que pode axudar. F2 a activa ou desactiva mentres xogas.
Controls ||| Controis
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicacións de mando e, con rato e teclado activados, as do teclado. Gamepad, DualSense: só mandos. Keyboard: o xogo sempre ve o teclado e o rato.
Vehicle auto-center ||| Autocentrado en vehículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Se: o xogo devolve a cámara detrás do vehículo que conduces. Non: a cámara queda onde a viraches.
English keyboard ||| Teclado en inglés
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Se: na xanela do xogo úsase a distribución de teclado en inglés, para que a entrada doutro idioma non capture as teclas.
GPU (part of its name) ||| GPU (parte do seu nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Que tarxeta gráfica executa o xogo nun pc con máis dunha. Auto deixa que elixan Windows e o xogo.
Frame gen paused in movies ||| Xeración de fotogramas en pausa en vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Se: a xeración de fotogramas se pausa mentres o xogo reproduce un vídeo. No mundo, o xogo traballa cun vídeo case en cada fotograma, así que «se» pode deixar a xeración de fotogramas apagada todo o tempo.
Force 3x on RTX 40 (mod) ||| Forzar 3x en RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: xeración de fotogramas DLSS 3x mediante MFG Unlocker (un mod). As RTX 40 non teñen flip metering: o ritmo é menos uniforme que con 2x. Se a tarxeta dá menos, queda en 2x. Aplícase no próximo inicio.
Light estimate ||| Estimación de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para os lugares que o xogo ilumina co seu trazado de raios, creada sen el. Máis alto é máis brillante na sombra. Off: ningunha, así que as habitacións e as sombras son máis escuras.
Gray shadow lift ||| Elevación de sombras grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Aclara os píxeles escuros da escena antes da interfaz. 0% é desactivado e 100% é a elevación máxima de grises. Aplícase ao instante e gárdase sen reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Se: luz gris simple onde a estimación de luz non ten ningunha, en lugar dunha tinguidura de cor. Non ten efecto co trazado de raios activado ou a estimación de luz desactivada.
Reflection estimate ||| Estimación de reflexos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Se: os reflexos reciben un substituto do que mostrarían, en lugar do ceo. Pode tomar cores raras: desactívao se os reflexos ven mal.
Fog cap ||| Límite de luz da néboa
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| A máxima luz que poden ter a néboa e a bruma. Máis baixo evita que a néboa brille demasiado. None: tal como faia o xogo.
Ray tracing ||| Trazado de raios
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| O trazado de raios do xogo: luz, sombras, reflexos. Vese mellor, pero é máis lento e necesita máis memoria da tarxeta. Off: substitúeo a estimación de luz.
Water light ||| Luz da auga
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Se: a auga recibe a luz da súa propia profundidade. Non: a auga é máis escura e azulada, e algo máis rápida.
Face relocation and heat haze ||| Recolocación de caras e calima
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: se omiten dous pasos do xogo, a recolocación de caras e a calima. Máis rápido; nalgúns cartóns estragaban a imaxe. Run: o xogo fai ambos.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| As texturas que o xogo repinta sen avisar revísanse con esta frecuencia. Máis a miúdo mostra os cambios antes, pero custa tempo. Off: as comprobacións habituais.
Early depth test ||| Proba de profundidade temperá
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Se: os píxeles ocultos tras outros se descartan antes de colorearse, como na consola. Máis rápido. Non é para probas.
Skip big copy-backs ||| Omitir copias de volta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Se: o que os shaders escriben en búferes grandes queda na tarxeta e non cópiase de volta ao pc en cada fotograma. Máis rápido. Desactívao só para probar se falta unha parte da imaxe.
Soft views (no cut freezes) ||| Vistas suaves (sen conxelacións en cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Se: a memoria que o xogo asigna dúas veces gárdase como copias e non como vistas de xanela, que conxelaban o xogo nos cortes.
Texture no wait ||| Texturas sen espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Se: unha textura que aínda se carga móstrase co que hai, sen esperar. Menos paróns, pero unha textura borrosa por un momento.
Relay (speed, triangles) ||| Relé (velocidade, triángulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envía o debuxado do xogo aa tarxeta desde un fío noso. Os niveis máis altos son máis rápidos e poden mostrar triángulos rotos nalgúns pc: báixao se ocorre.
Card steps ||| Pasos na tarxeta
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Os pasos que esperaban aa tarxeta na CPU fanse na tarxeta, en orde. Os niveis máis altos son máis rápidos: báixao se a imaxe rompe.
Constants after placed copies ||| Constantes tras copias colocadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Se: un recheo que le o que acaba de escribir unha copia tómao da tarxeta, sen esperar. Máis rápido nalgúns pc.
Narrow GPU barriers ||| Barreiras de GPU estreitas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Se: as esperas entre traballos da GPU cobren só o que se usa, non todo. Pode ser máis rápido. É unha proba: desactívao se a imaxe rompe.
Indirect batch ||| Lote indirecto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Os debuxados que o xogo encarga calcular aa tarxeta envíanse por lotes. Os niveis máis altos agrupan máis: máis rápido. Báixao se desaparecen partes da imaxe.
Card compares from (KB) ||| Comparación na tarxeta desde (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| O búfer de xogo máis pequeno cuxos cambios se comproban na tarxeta en lugar da CPU. Con 64 compróbanse máis: menos tempo de CPU, máis memoria da tarxeta.
Constants heap in place ||| Chea de constantes no seu sitio
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Se: a pequena chea gráfica do xogo vive na memoria da tarxeta, no seu sitio, e non como copias. É unha proba: desactívao se a imaxe rompe.
Thin lists ||| Listas finas
Video memory limit ||| Límite de memoria de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita a memoria de vídeo que usa o xogo, deixando espazo a outros programas. Un número en MB, mínimo 2048. Baleiro: o orzamento de Windows.
Clear shader cache ||| Borrar caché de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Se: borra os shaders traducidos ao iniciar, para que se volvan a construír. Úsao se unha actualización rompe a imaxe.
Preload shaders ||| Precargar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Se: constrúe todos os shaders antes de que empezo o xogo. Menos tiróns despois, pero unha espera inicial longa.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Se: as chamadas de debuxado do xogo grávanse nos nosos fíos. Adoita ser máis rápido. A xeración de fotogramas necesítao, ou o envío asíncrono.
Join parts ||| Unir partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Cantas partes do traballo do xogo envíanse aa tarxeta como una. Con 8 envíanse menos porcións, pero máis grandes: menos tempo de CPU.
Async submit (frame gen without thin) ||| Envío asíncrono (xeración de fotogramas sen listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Se: o traballo para a tarxeta envíase desde un fío noso, en orde. Permite que a xeración de fotogramas funcione coas listas finas desactivadas.
Controls and display ||| Controis e pantalla
Performance (advanced) ||| Rendemento (avanzado)
Picture ||| Imaxe
Hardware ray tracing ||| Trazado de raios por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Os raios do xogo nos núcleos de trazado de raios da tarxeta. É un ensaio: en lugar do trazado de raios de arriba, non xunto con el. Os shaders de trazado de raios tradúcense de novo.
More options ||| Máis opcións
Delete darner.exe in folder ||| Eliminar darner.exe do cartafol
Deletes the darner.exe in the folder you chose. ||| Elimina o darner.exe do cartafol que elixiches.
Stop the game before deleting darner.exe. ||| Detén o xogo antes de eliminar darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Aínda non hai ningún darner.exe que eliminar. Primeiro instala o runner.
Could not delete darner.exe: {0} ||| Non se puido eliminar darner.exe: {0}
1. Custom Runner 1 ||| 1. Executor personalizado 1
2. Custom Runner 2 ||| 2. Executor personalizado 2
3. Custom Runner 3 ||| 3. Executor personalizado 3
1. Get FoxHound ||| 1. Obter FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Calidade)
2. Game Settings ||| 2. Axustes do xogo
3. Settings ||| 3. Axustes
30 (the game) ||| 30 (o xogo)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra rendemento, o máis rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Rendemento)
Auto ||| Automático
Auto (by mode) ||| Automático (segundo o modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| zonas escuras (número, p. ex. 0.8)
DISPLAY ||| pantalla
DLAA (native) ||| DLAA (nativo)
Default ||| Predeterminado
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descarga foxhound-windows-x64.zip da última versión e o descomprime.
Frame rate ||| Fotogramas por segundo
FSR 3 (older cards) ||| FSR 3 (cartóns antigos)
Full (default) ||| Completa (predeterminada)
Game exe (game_scarlett_master.exe) ||| Executable do xogo (game_scarlett_master.exe)
Half ||| Metade
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| rexistro (p. ex. warn)
Launch Game ||| Iniciar xogo
Low ||| Baixa
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Require reiniciar. As pantallas de carga e a arte dos menús seguen a resolución completa con calquera axuste.
None ||| Ningún
Off ||| Desactivado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| prioridade do proceso
PROFILE ||| perfil
Quality ||| Calidade
RESOLUTION ||| RESOLUCIÓN
Releases page ||| Páxina de versións
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona por se só. Instalar descarga o zip de FoxHound e o descomprime; Iniciar xogo inicia Foxhound.exe, que ten a súa propia xanela de axustes (preme F1 no xogo para os seus axustes).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| cartafol DE STREAMLINE (para DLSS; bin\x64 do SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (máis rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia Foxhound.exe. Os seus axustes (resolución, DLSS, cartafoles...) están na súa propia xanela.
TEXTURE LOADING ||| carga de texturas
TEXTURE QUALITY (lower uses less video memory) ||| calidade de texturas (as máis baixas usan menos memoria de vídeo)
Ultra Performance ||| Ultra rendemento
VRAM LIMIT (GB, or auto) ||| LÍMITE de VRAM (GB, ou automático)
WATER (value from launcher.ini) ||| auga (valor de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Escríbese tal cal. Usa o valor que xa ten o teu launcher.ini.
Americas Launcher crashed ||| Americas Launcher pechouse inesperadamente
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activa "Rato e teclado" e garda. No xogo, preme F1 > Controis (rato e teclado) para cambiar as teclas.
Could not save: ||| Non se puido gardar:
Downloading FoxHound... ||| Descargando FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| Executa Foxhound.exe unha vez primeiro: entón créase o arquivo de axustes.
Saved. FoxHound uses them the next time it starts. ||| Gardado. FoxHound usaraos a próxima vez que se inicie.
Streamline folder (bin\x64) ||| Cartafol de Streamline (bin\x64)
Unpacking... ||| Descomprimiendo...
The mods folder could not be created: ||| Non se puido crear o cartafol de mods:
Could not check: ||| Non se puido comprobar:
Custom Runner ||| Executor personalizado
Auto Update failed: ||| A actualización automática fallou:
Could not check for updates: ||| Non se puido buscar actualizacións:
Failed to load: ||| Non se puido cargar:
Install failed:  ||| A instalación fallou: 
Loaded from ||| Cargado desde
Update failed: ||| A actualización fallou:
Custom Runner 1 ||| Executor personalizado 1
Custom Runner 2 ||| Executor personalizado 2
Custom Runner 3 ||| Executor personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Arquivo xa compilado: «Instalar a última» ou «Instalar unha antiga» descarga leila.exe. Non se compila nada.
Could not load the FoxHound releases: {0} ||| Non se puideron cargar as versións de FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| Non se atopou ningunha versión co zip de foxhound.
Choose a FoxHound release to download: ||| Elixe unha versión de FoxHound para descargar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar a última» descarga a FoxHound estable máis recente. «Instalar unha antiga» déixache elixir calquera versión, incluídas as experimentais.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descarga o foxhound-windows-x64.zip estable máis recente. Non se usan as versións experimentais.
Pick any FoxHound release, including experimental ones. ||| Elixe calquera versión de FoxHound, incluídas as experimentais.
Darner Save ||| Partidas de Darner
VIctory Based Runners Save ||| Partidas de executores baseados en VIctory
Darner Mods ||| Mods de Darner
VIctory Based Runners Mods ||| Mods de executores baseados en VIctory
Works with the Victory based runners. ||| Funciona cos executores baseados en Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Aínda non hai cartafol de partidas. Executa un executor baseado en Victory unha vez; o cartafol créase automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atópase automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. O identificador do xogo é distinto en cada computador, así que o iniciador búscao por ti. O cartafol non se pode cambiar aquí.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. O iniciador créao se falta. O cartafol non se pode cambiar aquí.
Recommended Runners for now ||| Executores recomendados por agora
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Instalador de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| Borrar todos os mods
Darner Mods Folder ||| Cartafol de mods de Darner
VIctory Based Runners Mods Folder ||| Cartafol de mods dos executores baseados en VIctory
Not installed for any runner. ||| Non está instalado para ningún runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Advertencia: os mods desta lista son responsabilidade dos seus autores. Revisa ti mesmo a páxina de GitHub e asegúrache de confiar nun mod antes de instalalo ou actualizalo. Este iniciador non comproba a súa seguridade.
Working... ||| Traballando...
Check manually added exe ||| Comprobar o exe engadido manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Elixe un darner.exe que coloques ti mesmo. Considérase descargado; a súa versión móstrase como descoñecida.
Delete everything about darner ||| Borrar todo o relacionado con Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Elimina darner.exe e o cartafol darner en %LOCALAPPDATA% (axustes, caché, arquivos de NVIDIA, partidas gardadas).
Stop the game before deleting darner. ||| Pecha o xogo antes de borrar darner.
There is nothing to delete yet. Install the runner first. ||| Aínda non hai nada que borrar. Instala primeiro o runner.
Wait until darner has finished. ||| Espera a que darner termine.
Choose the darner.exe you added yourself ||| Elixe o darner.exe que engadiches ti
The file must be darner.exe. ||| O arquivo debe ser darner.exe.
Checking darner.exe against all releases... ||| Comprobando darner.exe con todas as versións...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe está configurado. Nota: non se atopou game_scarlett_master.exe nese cartafol; darner debe estar no cartafol do xogo.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activado
On + Boost ||| Activado + Boost
UPSCALE ||| escalado
SERIES X INPUT (sets the DLSS mode) ||| entrada SERIES X (define o modo DLSS)
SERIES S INPUT (sets the DLSS mode) ||| entrada SERIES S (define o modo DLSS)
SERIES X OUTPUT ||| saída SERIES X
SERIES S OUTPUT ||| saída SERIES S
Off (no DLSS) ||| Desactivado (sen DLSS)
Off (no DLSS): 1280x720 ||| Desactivado (sen DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (non compatible con Series S)
Quality: 1280x720 ||| Calidade: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Rendemento: 960x540
Ultra Performance: 640x360 ||| Rendemento ultra: 640x360
1920x1080 (the game's) ||| 1920x1080 (a do xogo)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, os cartóns de 8 GB poden quedar sen memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Require DLSS activado ou FSR 4 como tipo de xeración de fotogramas.
Get NVIDIA DLSS files ||| Obter arquivos NVIDIA DLSS
Get AMD FSR files ||| Obter arquivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Precarga os shaders unha vez, só para este inicio, e logo abre o xogo.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Descargas: cada botón abre unha xanela que executa o comando de Darner (darner get-dlss ou darner get-fsr) e permanece aberta ata que a peches.
Pipeline / shared cache for Darner ||| Caché de pipeline / compartida para Darner
Auto Save ||| Gardado automático
Re-Save ||| Volver gardar
Darner Save folder ||| Cartafol de gardado de Darner
VIctory Based Runners Save folder ||| Cartafol de gardado dos executores baseados en VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Partidas gardadas do cartafol saves do repositorio de GitHub. Instalar coloca a partida elixida en Darner, nos executores baseados en VIctory ou en ambos.
FPS and stats position ||| Posición de FPS e estadísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| En que esquina móstranse a liña de fps e o panel de estatísticas. Elixe unha que non tape os indicadores do xogo, como a saúde (arriba á esquerda) ou o diñeiro e a munición (arriba á dereita).
Top left ||| Arriba á esquerda
Top right ||| Arriba á dereita
Bottom left ||| Abaixo á esquerda
Bottom right ||| Abaixo á dereita
Stats panel transparency ||| Transparencia do panel de estatísticas
How see-through the stats panel is. ||| Cuán transparente é o panel de estatísticas.
HDR (turn on Windows HDR first) ||| HDR (activa primeiro o HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activado: o xogo renderiza HDR segundo o brillo da túa pantalla. Desactivado: SDR, como antes.
Map key speed ||| Velocidade de teclas no mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Canto empuxan as teclas o stick no mapa e os menús, así WASD move a selección máis amodo. 1 é a velocidade completa do xogo. As teclas ao camiñar non cambian.
0.5 (default) ||| 0.5 (predeterminado)
1 (full) ||| 1 (completa)
Skip intro videos ||| Omitir vídeos de introdución
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activado: omite os logotipos e vídeos de introdución ao comezo. Os vídeos durante a partida seguen reproducíndose.
Sharpen amount ||| Cantidade de nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Afía a imaxe que xera DLSS antes de debuxar a interfaz. Máis alto é máis nítido. Só con DLSS activado.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segue os bordos. CAS tamén afía as texturas finas. CAS só funciona con imaxe de cor de 8 bits; se non, NIS.
Texture LOD bias ||| Rumbo de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un rumbo de nivel de detalle de textura que se suma aos muestreadores do xogo. OFF é o valor orixinal do xogo.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO suave
Card reads game memory ||| A tarxeta le a memoria do xogo
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activado: a tarxeta le partes da memoria do xogo onde están, sen copialas. Usa menos memoria do PC. Pode ser máis lento ou non funcionar con todos os cartóns. Desactivado: copias, como antes.
Off (copies) ||| Desactivado (copias)
Part ||| Parcial
Part and buffers ||| Parcial e búferes
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instalar worldsmith.dll en:
Choose at least one runner. ||| Elixe polo menos un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| advertencia: Esta advertencia aplícase a todos os mods desta lista. Os mods son responsabilidade dos seus autores. Revisa ti mesmo a páxina de GitHub de cada mod e asegúrache de confiar nel antes de instalalo.
1. Get ReVIctory ||| 1. Obter ReVIctory
Launch ReVIctory ||| Iniciar ReVIctory
Running... ||| Executándose...
Choose a ReVIctory release to download: ||| Elixe unha versión de ReVIctory para descargar:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install descarga victory.exe no teu Cartafol do xogo (en Axustes). Iniciar xogo iníciao; Deter xogo deteno.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Primeiro configura o Cartafol do xogo en Ajustes. victory.exe descárgase aí.
Delete victory.exe in folder ||| Borrar victory.exe do cartafol
Delete everything about ReVIctory ||| Borrar todo sobre ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| RELACIÓN de aspecto (imaxe 1440p de Series X)
1.5. Get Community Fix ||| 1.5. Obter o Community Fix
3. Game settings ||| 3. Axustes do xogo
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un parche/fix da comunidade para larp.exe, pero non é obrigatorio. Ao actualizar o executor normalmente, tes que volver aplicar este parche.
(Patch applied) ||| (Parche aplicado)
(Not applied, but not required) ||| (Non aplicado, pero non é necesario)
Install V ||| Instalar V
Delete Community fix ||| Eliminar Community Fix
Change game folder ||| Cambiar cartafol do xogo
Change folder ||| Cambiar cartafol
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Elixe o cartafol do xogo. Tamén é a Game Folder de Axustes, e game-dir.txt reescríbese con ela.
Choose the game folder ||| Elixe o cartafol do xogo
Choose a fix release (newest first): ||| Elixe unha versión do fix (primeiro as máis novas):
Choose a CNF release to download: ||| Elixe unha versión de CNF para descargar:
Download the normal runner first: 1. Get the runner. ||| Descarga primeiro o executor normal: 1. Obter o runner.
Not applied yet. Click Install V. ||| Aínda non aplicado. Fai clic en Instalar V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restaura o larp.exe normal (larp-original.exe). Só funciona mentres o fix estea aplicado.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Non se puideron abrir as opcións de inicio ({0}). Os cambios non se gardarán até reiniciar o launcher.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Non se puideron ler as opcións de inicio ({0}). Os cambios non se gardarán até reiniciar o launcher.
Launch options could not be read ({0}). The file was kept as {1}. ||| Non se puideron ler as opcións de inicio ({0}). O arquivo conservouse como {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| O arquivo de opcións de inicio estaba danado; conservouse como {0} e volveuse a escribir.
Unknown error ||| Erro descoñecido
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Memoria
Tools ||| Ferramentas
Keyboard ||| Teclado
Gamepad ||| Mando
DualSense (native) ||| DualSense (nativo)
Left out ||| Omitido
Run (slower, smears) ||| Executar (máis lento, con ronsel)
Every frame ||| Cada fotograma
Every 4 frames ||| Cada 4 fotogramas
0% (off) ||| 0% (apagado)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (máx.)
1 (off) ||| 1 (apagado)
0 (off) ||| 0 (apagado)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Gardado en {0}. FoxHound leos ao iniciarse. As claves que esta páxina non mostra mantéñense tal cal.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Aínda non hai axustes de FoxHound. Executa Foxhound.exe unha vez e elixe o seu cartafol do xogo; despois aparecerán estes axustes aquí.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| O teu gardado actual conservouse nun cartafol de respaldo chamada saves.old, xunto ao cartafol de gardados, para: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Esta copia de seguridade mantense igual a partir de agora, sen importar cantas veces instales. Para recuperar o teu gardado actual, preme Re-Save.
VIctory Based Runners ||| Executores baseados en VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Aínda non hai victory.exe que eliminar. Instala primeiro o runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} non está no cartafol de CNF. Volve instalar CNF.
Delete everything in the mods folder of {0}? ||| Eliminar todo no cartafol de mods de {0}?
Some files could not be deleted: ||| Algúns arquivos non se puideron eliminar:
Frame-rate cap ||| Límite de fotogramas por segundo
Upscaler ||| Escalador
Upscaler mode ||| Modo do escalador
Upscaler sharpening ||| Nitidez do escalador
Frame generator ||| Xerador de fotogramas
Texture detail ||| Detalle de texturas
Render scale (title's) ||| Escala de renderizado (do xogo)
Temporal anti-aliasing ||| Antialiasing temporal
Motion blur ||| Desenfoque de movemento
Motion blur limit ||| Límite do desenfoque de movemento
Motion blur scale ||| Escala do desenfoque de movemento
Gamma ||| Gamma
Sync interval ||| Intervalo de sincronización
Desired frame rate ||| Taxa de fotogramas desexada
Sun shadow quality ||| Calidade de sombras do sol
Global illumination quality ||| Calidade da iluminación global
Graphics quality preset ||| Preajuste de calidade gráfica
Lighting quality ||| Calidade de iluminación
Local shadow quality ||| Calidade de sombras locais
Mirror quality ||| Calidade de espellos
Particle quality ||| Calidade de partículas
Reflection quality ||| Calidade de reflexos
Subsurface scattering ||| Dispersión subsuperficial
Tessellation ||| Teselado
Texture quality ||| Calidade de texturas
Volumetrics quality ||| Calidade de volumétricos
Water quality ||| Calidade da auga
Asynchronous compute ||| Cómputo asíncrono
Light through thin surfaces ||| Luz a través de superficies finas
Ray-tracing structure quality ||| Calidade de estruturas de trazado de raios
Damage models ||| Modelos de dano
Decal quality ||| Calidade de adhesivos
Decoration texture shift ||| Desprazamento de texturas decorativas
Deep surface quality ||| Calidade de superficies profundas
Sun screen-space shadows ||| Sombras do sol en espazo de pantalla
Fur display quality ||| Calidade de visualización da pelame
Grass detail distance ||| Distancia de detalle da herba
Hair memory budget ||| Orzamento de memoria do pelo
Hair simulation quality ||| Calidade de simulación do pelo
Object detail distance ||| Distancia de detalle de obxectos
Texture distance, all ||| Distancia de texturas, todas
Texture distance, high mat ||| Distancia de texturas, material alto
Texture distance, medium mat ||| Distancia de texturas, material medio
Texture distance, low mat ||| Distancia de texturas, material baixo
Texture distance, buildings ||| Distancia de texturas, edificios
Texture distance, objects ||| Distancia de texturas, obxectos
Texture distance, HD models ||| Distancia de texturas, modelos HD
Texture distance, lone HD ||| Distancia de texturas, HD illado
Texture distance, distant ||| Distancia de texturas, afastado
Texture distance, far 1 ||| Distancia de texturas, afastado 1
Texture distance, far 2 ||| Distancia de texturas, afastado 2
Texture distance, far 3 ||| Distancia de texturas, afastado 3
Texture distance, far 4 ||| Distancia de texturas, afastado 4
Small object cull size ||| Tamaño de descarte de obxectos pequenos
Texture upgrades a frame ||| Melloras de textura por fotograma
Texture streaming quality ||| Calidade de streaming de texturas
Lens flare resolution shift ||| Desprazamento de resolución do escintileo de lente
People texture limit ||| Límite de texturas de persoas
People props texture limit ||| Límite de texturas de obxectos de persoas
Parallax occlusion quality ||| Calidade de oclusión por paralaxe
Ray-traced sun shadows ||| Sombras do sol con trazado de raios
Ray-traced local shadows ||| Sombras locais con trazado de raios
Ray-traced distant lights ||| Luces afastadas con trazado de raios
Ray-traced moving shadows ||| Sombras en movemento con trazado de raios
See-through shadow quality ||| Calidade de sombras de superficies translúcidas
Tinted see-through shadows ||| Sombras tintadas de superficies translúcidas
Grass shadows ||| Sombras de herba
Long shadows ||| Sombras longas
Particle shadows ||| Sombras de partículas
Soft shadows ||| Sombras suaves
Sharpening strength (adv.) ||| Intensidade de nitidez (avanzado)
Screen-space samples ||| Mostras en espazo de pantalla
Transfer queues ||| Colas de transferencia
Tree quality ||| Calidade de árbores
Tree tessellation ||| Teselado de árbores
Imposter quality ||| Calidade de impostores
Vehicle detail bias ||| Rumbo de detalle de vehículos
Vehicle texture limit ||| Límite de texturas de vehículos
High-detail vehicles ||| Vehículos de alto detalle
Volumetric lighting quality ||| Calidade de iluminación volumétrica
Volumetric full resolution ||| Volumétricos a resolución completa
Water lighting quality ||| Calidade de iluminación da auga
Water reflection width ||| Ancho do reflexo da auga
Water reflection height ||| Alto do reflexo da auga
Water screen-space reflection ||| Reflicto da auga en espazo de pantalla
Water simulation quality ||| Calidade de simulación da auga
Water wave simulation ||| Simulación de ondas da auga
Water tessellation ||| Teselado da auga
Weapon texture limit ||| Límite de texturas de armas
Height-map shadow quality ||| Calidade de sombras de mapa de altura
Map multisampling ||| Multimostraxe do mapa
Variable-rate shading ||| Sombreado de taxa variable
Time-of-day quality ||| Calidade da hora do día
Texture level bias ||| Rumbo de nivel de textura
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Tamaño de saída co que renderiza o xogo: a súa xanela, as súas búferes traseiros e os obxectivos dimensionados segundo a saída (o tamaño de renderizado é parte del). Aplícase no próximo inicio (o xogo crea a súa xanela e as súas búferes traseiros con este tamaño unha vez, ao iniciar).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Fotogramas por segundo que apunta o xogo: o intervalo de fotogramas que pide e o paso mínimo do seu reloxo de xogo. Aplícase de inmediato.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| O que escala a imaxe: NVIDIA DLSS ou AMD FSR (FSR 4 nos cartóns AMD que o teñen, se non FSR 3.1), en lugar do escalador propio do xogo, que renderiza a dous terzos do tamaño de saída (apagado). Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Tamaño de renderizado mentres DLSS ou FSR escalan, cada lado como parte do de saída: calidade 0.667, equilibrado 0.58, rendemento 0.5, máximo rendemento 0.333, redondeado ao múltiplo de 16 píxeles máis próximo. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Nitidez da imaxe escalada: a de FSR con FSR, a de NVIDIA Image Scaling con DLSS, ningunha co escalador propio do xogo. A nitidez propia do xogo nunca se aplica cun escalador. Aplícase de inmediato.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Imaxes xeradas entre os fotogramas do xogo: unha, dúas ou tres por cada un (2x a 4x; FSR xera unha). Necesita escalado DLSS ou FSR. Aplícase de inmediato.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| O que xera as imaxes entre os fotogramas do xogo: a xeración de fotogramas de NVIDIA DLSS ou a de AMD FSR. Calquera funciona con calquera escalador. Aplícase de inmediato.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| O controlador inicia o tick de xogo de cada fotograma o máis tarde posible segundo o que a tarxeta poida manexar, así o que fai o mando vese antes. Boost tamén mantén a tarxeta ao seu reloxo máis alto. Cartóns NVIDIA. Aplícase de inmediato.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Texturas en streaming unha ou dúas resolucións máis baixas do que pide o xogo, a calquera distancia: cada nivel máis baixo quita case tres cuartos da memoria das texturas máis próximas na tarxeta. Para cartóns cuxa memoria se enche (a fila VRAM do panel, F9). Aplícase de inmediato.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| O antialiasing temporal do xogo: 0 apágao, por encima de 0 acéndeo (1 é o valor por defecto do xogo). Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Desenfoque máis longo, o límite da lonxitude do desenfoque de movemento (o valor por defecto do xogo é 16). Aplícase de inmediato.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Intensidade do desenfoque de movemento, un factor sobre a súa lonxitude (o valor por defecto do xogo é 1). Aplícase de inmediato.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| A frecuencia de actualización da pantalla define un fotograma; só fixa a taxa de fotogramas mentres o límite de fotogramas sexa 0. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Calidade das sombras do sol. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Calidade da iluminación global. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Número de preajuste gráfico do xogo; non se atopou ningún lector del. Aplícase de inmediato.
Quality of the lighting. Takes effect at once. ||| Calidade da iluminación. Aplícase de inmediato.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Calidade dos reflexos de espello. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of particles. Takes effect at once. ||| Calidade das partículas. Aplícase de inmediato.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Calidade dos reflexos. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Calidade da dispersión subsuperficial (pel e similares). Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Tessellation level. Takes effect at once. ||| Nivel de teselado. Aplícase de inmediato.
Texture quality; no reader of it was found. Takes effect at once. ||| Calidade de texturas; non se atopou ningún lector dela. Aplícase de inmediato.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Calidade dos efectos volumétricos (néboa, raios de luz). Aplícase de inmediato.
Quality of water. Takes effect at once. ||| Calidade da auga. Aplícase de inmediato.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Calidade da luz a través de superficies finas (follas, teas). Aplícase de inmediato.
Quality of the ray-tracing structures. Takes effect at once. ||| Calidade das estruturas de trazado de raios. Aplícase de inmediato.
Damage models of vehicles and objects. Takes effect at once. ||| Modelos de dano de vehículos e obxectos. Aplícase de inmediato.
Quality of decals. Takes effect at once. ||| Calidade das calcomanías. Aplícase de inmediato.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Calidade das superficies profundas (neve, barro, area que se deforma). Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Calidade das sombras do sol en espazo de pantalla. Aplícase de inmediato.
Quality of fur. Takes effect at once. ||| Calidade da pelame. Aplícase de inmediato.
Distance scale of grass detail. Takes effect at once. ||| Escala de distancia do detalle da herba. Aplícase de inmediato.
Memory budget of hair on the card. Takes effect at once. ||| Orzamento de memoria do pelo na tarxeta. Aplícase de inmediato.
Quality of the hair simulation. Takes effect at once. ||| Calidade da simulación do pelo. Aplícase de inmediato.
Distance scale of object detail. Takes effect at once. ||| Escala de distancia do detalle de obxectos. Aplícase de inmediato.
Size under which small objects are not drawn. Takes effect at once. ||| Tamaño por baixo do cal non se debuxan os obxectos pequenos. Aplícase de inmediato.
Quality of texture streaming. Takes effect at once. ||| Calidade do streaming de texturas. Aplícase de inmediato.
Quality of parallax occlusion mapping. Takes effect at once. ||| Calidade do mapeado de oclusión por paralaje. Aplícase de inmediato.
Ray-traced shadows of the sun. Takes effect at once. ||| Sombras do sol con trazado de raios. Aplícase de inmediato.
Ray-traced shadows of local lights. Takes effect at once. ||| Sombras de luces locais con trazado de raios. Aplícase de inmediato.
Ray-traced shadows of distant lights. Takes effect at once. ||| Sombras de luces afastadas con trazado de raios. Aplícase de inmediato.
Ray-traced shadows of moving objects. Takes effect at once. ||| Sombras de obxectos en movemento con trazado de raios. Aplícase de inmediato.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Calidade das sombras de superficies translúcidas. Aplícase de inmediato.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Sombras tintadas de superficies translúcidas. Aplícase de inmediato.
Quality of grass shadows. Takes effect at once. ||| Calidade das sombras de herba. Aplícase de inmediato.
Long shadows. Takes effect at once. ||| Sombras longas. Aplícase de inmediato.
Shadows of particles. Takes effect at once. ||| Sombras de partículas. Aplícase de inmediato.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Sombras suaves. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Mostras da reflexión e oclusión en espazo de pantalla. Aplícase de inmediato.
Quality of trees. Takes effect at once. ||| Calidade das árbores. Aplícase de inmediato.
Tessellation of trees. Takes effect at once. ||| Teselado das árbores. Aplícase de inmediato.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Calidade dos impostores (substitutos planos de obxectos afastados). Aplícase de inmediato.
Detail bias of vehicles. Takes effect at once. ||| Rumbo de detalle dos vehículos. Aplícase de inmediato.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Calidade da iluminación dos efectos volumétricos. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Calidade da iluminación da auga. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Width of the water reflection. Takes effect at once. ||| Ancho do reflexo da auga. Aplícase de inmediato.
Height of the water reflection. Takes effect at once. ||| Alto do reflexo da auga. Aplícase de inmediato.
Screen-space reflections on water. Takes effect at once. ||| Reflexos en espazo de pantalla sobre a auga. Aplícase de inmediato.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Calidade da simulación da auga. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of the water surface wave simulation. Takes effect at once. ||| Calidade da simulación de ondas na superficie da auga. Aplícase de inmediato.
Tessellation of water. Takes effect at once. ||| Teselado da auga. Aplícase de inmediato.
Quality of the world height-map shadows. Takes effect at once. ||| Calidade das sombras do mapa de altura do mundo. Aplícase de inmediato.
Multisampling of the map. Takes effect at once. ||| Multimostraxe do mapa. Aplícase de inmediato.
Variable-rate shading. Takes effect at once. ||| Sombreado de taxa variable. Aplícase de inmediato.
Quality of the time-of-day effects. Takes effect at once. ||| Calidade dos efectos da hora do día. Aplícase de inmediato.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Rumbo de nivel de textura engadido a man (por baixo de 0 máis nítido, por encima de 0 máis borroso). Aplícase de inmediato.
Screen effects ||| Efectos de pantalla
Vignette ||| Viñeteado
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| O viñeteado propio da imaxe. Apagado o quita. Aceso é o do xogo. Necesita reiniciar.
Aim and speed vignette ||| Viñeteado ao apuntar e a alta velocidade
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| O viñeteado máis escuro ao apuntar ou moverse rápido. Apagado o quita; a medición de exposición mantense como está neses momentos. Aceso é o do xogo. Necesita reiniciar.
Dark screen edges ||| Bordos escuros de pantalla
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| O oscurecimiento arriba, abaixo e aos lados. Apagado o quita. Aceso é o do xogo. Necesita reiniciar.
Screen overlay ||| Superposición de pantalla
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| A textura de pantalla completa sobre a imaxe. Apagado a quita. Aceso é a do xogo. Necesita reiniciar.
Lens flare ||| Escintileo de lente
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Escintileo de lente. Apagado o quita. Modifica o executable 1.0.2.1; outra versión non se toca. Aceso é o do xogo. Necesita reiniciar.
Depth of field ||| Profundidade de campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| O desenfoque do que está máis cerca ou máis lonxe do enfoque. Apagado o quita. Aceso é o do xogo. Necesita reiniciar.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing do xogo: luz, sombras, reflexos. Apagado: a estimación de luz fai o seu papel. Software: o ray tracing propio do xogo, máis lento e necesita máis memoria da tarxeta. Hardware: os seus raios execútanse nos núcleos de ray tracing da tarxeta. Unha proba.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| Instalando {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} escrito en settings.ini.
Installed for: {0} ||| Instalado para: {0}
Update available: {0} ||| Actualización dispoñible: {0}
Latest version: {0} ||| Última versión: {0}
Up to date ({0}). ||| Actualizado ({0}).
Installed: {0}. Update available: {1}. ||| Instalado: {0}. Actualización dispoñible: {1}.
Installed: {0} (up to date). ||| Instalado: {0} (actualizado).
Latest release: {0}. Click Install to download it. ||| Última versión: {0}. Preme Instalar para descargala.
Input: {0} ||| Entrada: {0}
Output: {0} ||| Saída: {0}
■  Stop Game ||| ■  Deter xogo
Updated ||| Actualizado
Updated: {0} ||| Actualizado: {0}
1 level down ||| 1 nivel menos
2 levels down ||| 2 niveis menos
boost ||| impulso
full ||| completo
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimental)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Borrado. Os botóns deste executor personalizado están desactivados ata que se configure unha URL de GitHub.
Saved: {0} ||| Gardado: {0}
This runner has no console selection. ||| Este executor non ten selección de consola.
the latest release has no darner.exe. ||| a última versión non ten darner.exe.
the latest release has no {0}. ||| a última versión non ten {0}.
the latest release has no {0}. Use the Releases page. ||| a última versión non ten {0}. Usa a páxina de versións.
Foxhound.exe was not found in the zip. ||| Non se atopou Foxhound.exe no zip.
Installed in {0} ||| Instalado en {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| A versión instalada é descoñecida. Última versión: {0}. Preme Instalar para obtela.
Add variable ||| Engadir variable
No GitHub URL set yet. Set it in Custom Runners above. ||| Aínda non hai URL de GitHub. Configúraa en Executores personalizados arriba.
Exe runs ||| O exe execútase
First frame ||| Primeiro fotograma
Main menu ||| Menú principal
In the world ||| No mundo
Playable ||| Xogable
Complete ||| Completo
Groundwork ||| Traballo previo
RT on ||| RT activado
RT off ||| RT desactivado
{n0} testers · {n1} with evidence ||| {n0} probadores · {n1} con evidencia
All files ||| Todos os arquivos
1080p class: Series S (lightest) ||| Clase 1080p: Series S (a máis lixeira)
1440p: Series X (tested) ||| 1440p: Series X (probado)
4K: Series X profile ||| 4K: perfil de Series X
Fullscreen (borderless) ||| Pantalla completa (sen bordos)
Borderless window ||| Xanela sen bordos
Window with a title bar ||| Xanela con barra de título
30 fps (the title's own) ||| 30 fps (o propio do xogo)
60 fps (experimental) ||| 60 fps (experimental)
Detail on demand ||| Detalle baixo demanda
All detail loaded ||| Todo o detalle cargado
Normal ||| Normal
Above normal ||| Por encima do normal
Profile 1 ||| Perfil 1
Profile 2 ||| Perfil 2
Profile 3 ||| Perfil 3
Profile 4 ||| Perfil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| O tamaño de render propio do xogo como parte do tamaño de saída; mentres DLSS ou FSR escalan, úsase o seu tamaño no seu lugar. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Calidade das sombras das luces locais. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Permite que o xogo execute traballo na súa cola de cómputo asíncrono. Aplícase de inmediato.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Resolución das texturas decorativas, como desprazamento de potencia de dúas cara abaixo. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Texture detail distance scale, all textures. Takes effect at once. ||| Escala de distancia do detalle de texturas, todas as texturas. Aplícase de inmediato.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Escala de distancia do detalle de texturas, materiais de alto detalle. Aplícase de inmediato.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Escala de distancia do detalle de texturas, materiais de detalle medio. Aplícase de inmediato.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Escala de distancia do detalle de texturas, materiais de baixo detalle. Aplícase de inmediato.
Texture detail distance scale, buildings. Takes effect at once. ||| Escala de distancia do detalle de texturas, edificios. Aplícase de inmediato.
Texture detail distance scale, objects. Takes effect at once. ||| Escala de distancia do detalle de texturas, obxectos. Aplícase de inmediato.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos de alto detalle. Aplícase de inmediato.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos de alto detalle sen pai. Aplícase de inmediato.
Texture detail distance scale, distant models. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos afastados. Aplícase de inmediato.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos afastados, nivel 1. Aplícase de inmediato.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos afastados, nivel 2. Aplícase de inmediato.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos afastados, nivel 3. Aplícase de inmediato.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Escala de distancia do detalle de texturas, modelos afastados, nivel 4. Aplícase de inmediato.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Melloras de detalle de textura que o streamer fai como máximo por fotograma. Aplícase de inmediato.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Resolución dos escintileos de lente, como división de potencia de dúas da pantalla. Aplícase de inmediato.
Highest texture quality of people. Takes effect at once. ||| Calidade de textura máis alta das persoas. Aplícase de inmediato.
Highest texture quality of people's props. Takes effect at once. ||| Calidade de textura máis alta dos obxectos das persoas. Aplícase de inmediato.
Lets the title use its transfer queues. Takes effect at once. ||| Permite que o xogo use as súas colas de transferencia. Aplícase de inmediato.
Highest texture quality of vehicles. Takes effect at once. ||| Calidade de textura máis alta dos vehículos. Aplícase de inmediato.
Vehicles in high detail at once. Takes effect at once. ||| Vehículos con alto detalle á vez. Aplícase de inmediato.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching dos efectos volumétricos a resolución sen límite. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
Highest texture quality of weapons. Takes effect at once. ||| Calidade de textura máis alta das armas. Aplícase de inmediato.
  by ReTerryDavis ||| por ReTerryDavis
  by readmet3xt-lab ||| por readmet3xt-lab
  by recklessfish ||| por recklessfish
Top 10 of The race, from  ||| Top 10 de The race, desde
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Desenfoque de movemento do xogo. Aplícase de inmediato: o xogo volve crear os seus recursos de renderizado.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma da imaxe; 2,4 co valor predeterminado do xogo de 15 (gamma x 0,0533 + 1,6). Aplícase de inmediato.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Unha taxa de fotogramas que o xogo mantén xunto ao límite; non se atopou ningún lector. Aplícase de inmediato.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Unha segunda intensidade de nitidez, da parte avanzada; non se atopou ningún lector. Aplícase de inmediato.
Installed in {0} (release {1}) ||| Instalado en {0} (versión {1})
Only Install "Update" if you have a full build! ||| Só instala "Update" se tes unha versión completa.
Export/Import Save ||| Exportar/Importar gardado
Export Save ||| Exportar unha partida
Import Save ||| Importar unha partida
Choose the runner whose save you want to export. ||| Elixe o executor cuxo gardado queres exportar.
No installed runner has a saves folder yet. ||| Ningún executor instalado ten aínda un cartafol de gardados.
Exported {0}. ||| Exportado {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Non selecciones unha subcartafol nin un cartafol superior do cartafol de gardados. Debes seleccionar o cartafol de gardados en si.
Name this save ||| Nomea este gardado
Give the save a name: ||| Dálle un nome ao gardado:
A save with this name already exists. ||| Xa existe un gardado con este nome.
Imported {0}. ||| Importado {0}.
Export failed: {0} ||| Erro ao exportar: {0}
Import failed: {0} ||| Erro ao importar: {0}
The folder must be named "saves". Choose the saves folder itself. ||| O cartafol debe chamarse "saves". Elixe o cartafol de gardados en si.
The name contains characters that are not allowed in a file name. ||| O nome contén caracteres non permitidos nun nome de arquivo.
Choose folder ||| Elixir cartafol
MFG Unlocker for Nvidia ||| MFG Unlocker para Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Desbloquea Multi Frame Generation para cartóns Nvidia. NO funciona en cartóns AMD!
Install MFG Unlocker into: ||| Instalar MFG Unlocker en:
Could not read the MFG Unlocker release page: {0} ||| Non se puido ler a páxina de versións de MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| A versión máis recente non ten o zip de MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Non se puideron ler as versións de MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Non se atopou ningunha versión de MFG Unlocker con zip.
Choose an MFG Unlocker version to download: ||| Elixe unha versión de MFG Unlocker para descargar:
Install an older MFG Unlocker ||| Instalar unha versión anterior de MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Eliminar MFGUnlocker.dll de: {0}? Os demais mods non se tocan.
Could not install MFG Unlocker: {0} ||| Non se puido instalar MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| O zip non ten MFGUnlocker.dll.
(newest) ||| (máis recente)
Pipeline / shared cache for CNF ||| Pipeline / caché compartida de CNF
Pipeline / shared cache for Original CNF ||| Pipeline / caché compartida de Orixinal CNF
Pipeline / shared cache for Larpcity ||| Pipeline / caché compartida de Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / caché compartida de Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Mostra o estado de Americas Launcher en Discord mentres o lanzador está aberto.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra o nome da compilación activa en Discord mentres un xogo está en execución. Desactívao para mostrar só GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Se a Seguridade de Windows amosa unha alerta sobre Original CNF, mantén o ficheiro bloqueado. Comproba a orixe da descarga e pide aos responsables do runner que revisen a alerta antes de executalo.
Mods for CNF may not work yet. This has not been tested. ||| Os mods de CNF poida que aínda non funcionen. Non se probou.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. O iniciador créao se falta. O cartafol non se pode cambiar aquí.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atópase automaticamente: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. O ID do título é distinto en cada computador, así que o iniciador búscao por ti. O cartafol non se pode cambiar aquí.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Aínda non se atopa. Inicia CNF unha vez para que se cree o cartafol data\TITLE_ID\saves e logo preme Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Aínda non se atopa. Inicia CNF unha vez para que se cree o cartafol data\TITLE_ID e volve abrir esta páxina.
Play Series S ||| Xogar Series S
Play Series X ||| Xogar Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Aquí están as direccións de GitHub dos runners. Fai clic nun executor para abrir a súa páxina no navegador.
Which runner's saves do you want to bring back? ||| De que executor queres recuperar as partidas?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Aínda non hai unha copia saves.old que restaurar. Créase a primeira vez que pulsas Install.
Restore the original saves for {0}? ||| Queres restaurar as partidas orixinais de {0}?
The oldest backup is from {0}. ||| A copia de seguridade máis antiga é do {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| As partidas actuais moveranse a saves.replaced e substituirán calquera copia anterior que haxa alí.
Re-Saved: {0}. ||| Restaurado: {0}.
Installed {0} into {1}. ||| Instalado {0} en {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Primeiro inicia {0} unha vez, para que se cree o seu cartafol de partidas (data\<TITLE_ID>\saves). Non se instalou nada alí.
Choose a save in the list first. ||| Primeiro elixe unha partida da lista.
Loading saves... ||| Cargando partidas...
No saves in the list yet. ||| Aínda non hai partidas na lista.
Wait until CNF has finished. ||| Espera a que CNF termine.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Primeiro define a Game Folder en Ajustes. Con ela escríbese game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install descarga larp.zip, extráeo e escribe game-dir.txt coa túa Game Folder. Play executa series-s.cmd ou series-x.cmd.
Downloads the newest larp.zip. ||| Descarga o larp.zip máis recente.
Different build ||| Compilación distinta
Installed build: {0}. Use Install to switch to {1}. ||| Compilación instalada: {0}. Preme Instalar para cambiar a {1}.
Install save ||| Instalar partida
(applied) ||| (aplicado)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Borraranse victory.exe e todo o cartafol {0}, incluídos os seus axustes, caché e partidas. Continuar?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Borraranse darner.exe e todo o cartafol {0}, incluídos os seus axustes, caché, arquivos de NVIDIA e as partidas de Darner. Continuar?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Borrar ViceX-Darner (vicex.dll e o cartafol vicex) de: {0}? Os demais mods non se tocan.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Borrar worldsmith.dll de: {0}? Os demais mods non se tocan.
Could not check for updates (offline?). ||| Non se puido buscar actualizacións (sen conexión?).
Could not check the release page: {0} ||| Non se puido revisar a páxina de versións: {0}
Could not delete everything about ReVIctory: {0} ||| Non se puido borrar todo sobre ReVIctory: {0}
Could not delete everything about darner: {0} ||| Non se puido borrar todo sobre darner: {0}
Could not delete everything: {0} ||| Non se puido borrar todo: {0}
Could not delete victory.exe: {0} ||| Non se puido borrar victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Non se puido instalar ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Non se puido instalar World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Non se puideron cargar as versións de CNF: {0}
Could not load the ReVIctory releases: {0} ||| Non se puideron cargar as versións de ReVIctory: {0}
Could not load the fix releases: {0} ||| Non se puideron cargar as versións do fix: {0}
Could not load the other releases from the release page: {0} ||| Non se puideron cargar as demais versións da páxina: {0}
Could not load the saves list: {0} ||| Non se puido cargar a lista de partidas: {0}
Could not make the saves.old backup: {0} ||| Non se puido crear a copia saves.old: {0}
Could not open the file: {0} ||| Non se puido abrir o arquivo: {0}
Could not read the CNF release page: {0} ||| Non se puido ler a páxina de versións de CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Non se puido ler a páxina de versións de ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Non se puido ler a páxina de versións de World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Non se puideron ler as versións do fix: {0}
Could not start Foxhound.exe: {0} ||| Non se puido iniciar Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Non se puido iniciar darner.exe: {0}
Re-Save failed: {0} ||| Fallou Re-Save: {0}
Failed to delete Darner cache: {0} ||| Non se puido borrar o caché de Darner: {0}
Failed to delete the CNF cache: {0} ||| Non se puido borrar o caché de CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Os cambios gárdanse en {0} ao instante. Algúns se aplican no próximo inicio.
Not written: {0} ||| Non se gardou: {0}
Install failed (is the game still running?): {0} ||| Fallou a instalación (o xogo segue aberto?): {0}
Delete failed (is the game still running?): {0} ||| Fallou o borrado (o xogo segue aberto?): {0}
Downloading larp.zip... ||| Descargando larp.zip...
Downloading victory.exe... ||| Descargando victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Descarga o leila.exe máis recente no cartafol que elixas.
Downloads the newest victory.exe. ||| Descarga o victory.exe máis recente.
Deletes the victory.exe in the game folder. ||| Borra o victory.exe do cartafol do xogo.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Borra victory.exe e o cartafol revictory en %LOCALAPPDATA% (axustes, caché, partidas).
Install darner.exe first (Install last or Install old). ||| Instala primeiro darner.exe (Install last ou Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last descarga o victory.exe máis recente. Install old déixache elixir calquera versión.
No Windows fix was found in the releases. ||| Non se atopou ningún fix para Windows nas versións.
No darner.exe is in that folder yet. Click Install to download it there. ||| Aínda non hai darner.exe nese cartafol. Fai clic en Install para descargalo alí.
No releases with a larp.zip were found. ||| Non se atoparon versións con larp.zip.
No releases with a leila.exe were found. ||| Non se atoparon versións con leila.exe.
No releases with a victory.exe were found. ||| Non se atoparon versións con victory.exe.
Open Release ||| Abrir versión
Open this build's test report on portwatch-vi.xyz ||| Abre o informe de proba desta compilación en portwatch-vi.xyz
Open this project's repository ||| Abre o repositorio do proxecto
Opens portwatch-vi.xyz in your browser to report a test. ||| Abre portwatch-vi.xyz no teu navegador para informar dunha proba.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Elixe un victory.exe que poñas ti mesmo. Conta como descargado; se ningunha versión coincide, a súa versión aparece como descoñecida.
Pick an earlier release of leila.exe. ||| Elixe unha versión anterior de leila.exe.
Pick any ReVIctory release. ||| Elixe calquera versión de ReVIctory.
Pick any release. ||| Elixe calquera versión.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Elixe o cartafol onde está darner.exe (o cartafol co exe do xogo). Non se descarga nada.
Stop the game before deleting ReVIctory. ||| Pecha o xogo antes de borrar ReVIctory.
Stop the game before deleting victory.exe. ||| Pecha o xogo antes de borrar victory.exe.
The file must be victory.exe. ||| O arquivo debe ser victory.exe.
Wait until victory.exe has finished. ||| Espera a que victory.exe termine.
Choose the victory.exe you added yourself ||| Elixe o victory.exe que engadiches ti
Checking victory.exe against all releases... ||| Comprobando victory.exe con todas as versións...
Choose a release of leila.exe to download: ||| Elixe unha versión de leila.exe para descargar:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Elixe o cartafol para leila.exe (Leila configura o seu cartafol do xogo ao primeiro inicio)
Closest effort to playable ||| O máis próximo a xogable
CNF Mods Folder ||| Cartafol de mods de CNF
CNF Save folder ||| Cartafol de partidas de CNF
Install "{0}" into: ||| Instalar "{0}" en:
Top 10 of The race, from ||| Top 10 de The race, desde
The options of the game's F10 menu. Each change is written to settings.ini. ||| As opcións do menú F10 do xogo. Cada cambio gárdase en settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 mostra o panel de rendemento (taxa de fotogramas e tempo, memoria); F10 o menú de axustes: o reescalador (DLSS ou FSR) co seu modo e nitidez, a xeración de fotogramas (con DLSS ou FSR) e Reflex, que se manteñen para o próximo inicio.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Só no primeiro inicio: CNF compila shaders; pode tardar decenas de minutos (uns 30–40 min nun cartón de 16 GB); as cargas son lentas, non o peches. Se a pantalla queda gris/inactiva tras compilar, preme Enter na xanela do xogo unha vez.
FSR 4 (experimental) ||| FSR 4 (experimental)
Graphical fidelity ||| Fidelidade gráfica
Memory use ||| Uso de memoria
GPU: N/A ||| GPU: N/D
Game executable (*.exe) ||| Executable do xogo (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} debuxa o tamaño de entrada e escálao até a saída.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} debuxa este tamaño e escálao a 1080p.
by {0} ||| por {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt aínda non existe. Inicia Darner unha vez: o xogo créao.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Non se puido conectar con git.gtahub.st. É posible que o sitio estea bloqueado na túa rede ou non estea dispoñible neste momento. Revisa a túa conexión a internet (ou proba outra rede) e téntao de novo.
Check manually added CNF ||| Comprobar CNF engadido manualmente
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Elixe un cartafol CNF-Larp que poñas ti mesmo. As actualizacións, o caché compartida e as partidas usarán ese cartafol.
Move CNF folder ||| Mover cartafol de CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Descarga o worldsmith.dll máis recente.
Original CNF Mods Folder ||| Cartafol de mods de Orixinal CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Os mods de Orixinal CNF aínda non funcionan. Non se probou.
Larpcity (Community) Mods Folder ||| Cartafol de mods de Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Cartafol de mods dentro do cartafol de Community CNF-Larp. O lanzador créaa se falta. O cartafol non se pode cambiar aquí.
Larp-AMD Mods Folder ||| Cartafol de mods de Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Cartafol de mods dentro do cartafol de Larp-AMD. O lanzador créaa se falta. O cartafol non se pode cambiar aquí.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instala worldsmith.dll nos executores que elixas: Darner, VIctory Based Executores, Vodka, Community CNF-Larp e Larp-AMD. Orixinal CNF non está incluído.
Choose a World Smith Trainer VI version to download: ||| Elixe unha versión de World Smith Trainer VI para descargar:
Install an older World Smith Trainer VI ||| Instalar unha versión anterior de World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Non se puideron ler as versións de World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Non se atopou ningunha versión de World Smith Trainer VI con worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Orixinal CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Cartafol de gardados de CNF orixinal
Larpcity (Community) save folder ||| Cartafol de gardados de CNF-Larp da comunidade
Phone photos ||| Fotos do teléfono
Export PNG ||| Exportar PNG
No phone photos found. Choose the game's storage folder. ||| Non se atoparon fotos. Escolle o cartafol storage do xogo.
Cannot read this folder. Choose the game's storage folder. ||| Non se pode ler o cartafol. Escolle o cartafol storage do xogo.
Cannot read this photo. Try another file or refresh. ||| Non se pode ler a foto. Proba con outro ficheiro ou actualiza a lista.
Could not export. Choose a new PNG file name. ||| Non se puido exportar. Escolle un nome novo para o ficheiro PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| O xogo pode ignorar os ficheiros do segundo cartafol saves. Fai unha copia de seguranza de ambos os cartafoles antes de facer cambios.
Gimzzy save folder ||| Cartafol de gardados de Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Aínda non se atopa. Inicia Gimzzy unha vez para que se cree o cartafol data\TITLE_ID\saves e logo preme Refresh.
Achievements ||| Logros
Only IDs and progress recorded on this PC are available. ||| Só se amosan os identificadores e o progreso rexistrados neste equipo.
Recorded {0} · Completed {1} ||| Rexistrados {0} · Completados {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Aínda non hai progreso local. LarpCity v1.3.1 e as versións anteriores non rexistran logros.
Some records could not be read. Check the data folder and refresh. ||| Non se puideron ler algúns rexistros. Comproba o cartafol de datos e actualiza a lista.
Choose data folder ||| Escoller cartafol de datos
Larp-AMD save folder ||| Cartafol de gardados de Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atópase automaticamente no cartafol CNF-Larp-Community: data\<TITLE_ID>\saves. O ID do título é diferente en cada equipo, así que o iniciador búscao por ti. O cartafol non se pode cambiar aquí.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atópase automaticamente no cartafol CNF-Larp-AMD: data\<TITLE_ID>\saves. O ID do título é diferente en cada equipo, así que o iniciador búscao por ti. O cartafol non se pode cambiar aquí.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descarga a versión zip de git.gtahub.st/github/iceboerg00--larp-amd, logo executa configure.cmd no rexistro de abaixo. Play executa series-s.cmd ou series-x.cmd.
Original CNF ||| CNF orixinal
original CNF build ||| compilación orixinal de CNF
Community CNF-Larp ||| CNF-Larp da comunidade
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp comunitario para gpu AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descarga a versión nvidia-FULL ou amd-FULL de github.com/larpcity/larp, logo executa configure.cmd no rexistro de abaixo. Play executa series-s.cmd ou series-x.cmd.
Broken for now. It will be fixed later. ||| Por agora está roto. Arranxarase máis adiante.
Please continue from the log below. ||| Continúe desde o rexistro de abaixo.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descarga larp.zip, extráeo e logo executa configure.cmd no rexistro de abaixo. Play executa series-s.cmd ou series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Primeiro define a Game Folder en Ajustes. configure.cmd pídea como primeira pregunta.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Descárgueo manualmente e configúreo elixindo o cartafol de CNF coa icona de engrenaxe arriba á dereita.
(please extract the file from the zip) ||| (primeiro extraia o arquivo do zip)
Set default folder ||| Usar cartafol predeterminada
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Volver usar o cartafol estándar de CNF-Larp en AppData. Os arquivos non se moven.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Move todo o cartafol CNF-Larp a outro lugar. As actualizacións, o caché compartida e as partidas usarán o novo lugar.
Choose the CNF-Larp folder ||| Elixe o cartafol CNF-Larp
Choose where to move CNF-Larp ||| Elixe onde mover CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Este cartafol non parece CNF-Larp. Elixe o cartafol que contén bin\larp.exe, series-s.cmd ou series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| O cartafol CNF-Larp moverase a outro lugar. Movela pode romper axustes do sistema que apuntan ao cartafol antigo, por exemplo accesos directos ou enlaces. Continuar con coidado?
CNF is not installed here, so there is nothing to move. ||| CNF non está instalado aquí, así que non hai nada que mover.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Xa existe un cartafol CNF-Larp en {0}. Elixe outro lugar.
Could not move CNF-Larp: {0} ||| Non se puido mover CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp moveuse a: {0}
Pick a place outside the CNF-Larp folder. ||| Elixe un lugar fóra do cartafol CNF-Larp.
Preparing the move... ||| Preparando o traslado...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Movendo CNF-Larp: {0}% ({1} de {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atópase automaticamente no cartafol CNF-Larp: data\<TITLE_ID>\saves. O ID do título é distinto en cada computador, así que o iniciador búscao por ti. O cartafol non se pode cambiar aquí.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| O cartafol de mods dentro do cartafol CNF-Larp. O iniciador créao se falta. O cartafol non se pode cambiar aquí.
Export/Import ▾ ||| Exportar / importar ▾
Export a save from this PC into a local zip, or import one back. ||| Exporta unha partida gardada a un ficheiro ZIP local ou impórtaa desde un ZIP.
Data is fetched live from ||| Fonte dos datos en tempo real
A new release is available ({0} -> {1}). Click Install to update. ||| Hai unha nova versión ({0} → {1}). Preme Instalar para actualizar.
by ReTerryDavis ||| Autor: ReTerryDavis
by TrustNo1-Coder ||| Autor: TrustNo1-Coder
by recklessfish ||| Autor: recklessfish
by readmet3xt-lab ||| Autor: readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Please select the required information from the log. ||| Selecciona a información necesaria no rexistro.
Choose the Game Folder and the Game Executable in Settings first. ||| Selecciona primeiro o cartafol do xogo e o executable en Configuración.
A folder named {0} already exists in {1}. Pick another place. ||| Xa hai un cartafol chamado {0} en {1}. Escolle outro lugar.
Could not rename the folder to CNF-Larp: {0} ||| Non se puido cambiar o nome do cartafol a CNF-Larp: {0}
Setup completed. ||| Completouse a configuración.
Failed to delete the {0} cache: {1} ||| Non se puido eliminar a caché de {0}: {1}
Wait until the CNF runner has finished, then delete it. ||| Agarda a que o executor de CNF remate antes de eliminalo.
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| Xa hai un cartafol chamado CNF-Larp en {0}. Primeiro cámbialle o nome ou móveo.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| Copiouse CNF-Larp en {0}. CNF agora usa ese cartafol. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| Queres eliminar {0}? Eliminarase todo o cartafol co seu contido.
  by ReTerryDavis ||| por ReTerryDavis
  by TrustNo1-Coder |||   por TrustNo1-Coder
  by readmet3xt-lab ||| por readmet3xt-lab
  by recklessfish ||| por recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Engadir cartafol local
CNF-Larp was copied to  ||| CNF-Larp copiouse en 
Change Console ||| Cambiar consola
Check for updates ||| Buscar actualizacións
Controller Navigation: OFF ||| Navegación con mando: DESACTIVADA
Controller Navigation: ON ||| Navegación con mando: ACTIVADA
Cool Start failed:  ||| Fallou Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start eliminará todos os runners instalados (Victory / XCL), a caché de pipeline/shaders e restablecerá os ficheiros locais de Americas Launcher.\n\nSeguro que queres comezar de cero?
Could not check the release page:  ||| Non se puido comprobar a páxina de versións: 
Could not delete darner.exe:  ||| Non se puido eliminar darner.exe: 
Could not delete everything about ReVIctory:  ||| Non se puido eliminar todo o relacionado con ReVIctory: 
Could not delete everything about darner:  ||| Non se puido eliminar todo o relacionado con darner: 
Could not delete everything:  ||| Non se puido eliminar todo: 
Could not delete the save: {0} ||| Non se puido eliminar o gardado: {0}
Could not delete victory.exe:  ||| Non se puido eliminar victory.exe: 
Could not install World Smith Trainer VI:  ||| Non se puido instalar World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Non se puideron cargar as outras versións da páxina de versións: 
Could not make the saves.old backup:  ||| Non se puido crear a copia de seguranza saves.old: 
Could not move CNF-Larp:  ||| Non se puido mover CNF-Larp: 
Could not move everything:  ||| Non se puido mover todo: 
Could not move the file:  ||| Non se puido mover o ficheiro: 
Could not open browser:  ||| Non se puido abrir o navegador: 
Could not open the file:  ||| Non se puido abrir o ficheiro: 
Could not open the folder:  ||| Non se puido abrir o cartafol: 
Could not read the World Smith Trainer VI release page:  ||| Non se puido ler a páxina de versións de World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Non se puideron ler as versións de World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Non se puido cambiar o nome do cartafol a CNF-Larp: 
Could not start darner.exe:  ||| Non se puido iniciar darner.exe: 
Data is fetched live from  ||| Os datos obtéñense en directo de
Delete everything in the mods folder of  ||| Elimina todo o contido do cartafol de mods de 
Delete the selected local save. GitHub saves cannot be deleted. ||| Elimina o gardado local seleccionado. Os gardados de GitHub non se poden eliminar.
Delete this local save? This cannot be undone. ||| Eliminar este gardado local? Esta acción non se pode desfacer.
Delete worldsmith.dll from:  ||| Elimina worldsmith.dll de: 
Deleted {0}. ||| Eliminouse {0}.
FRAME GENERATION ||| Xeración de fotogramas
FRAME RATE ||| Fotogramas por segundo
Failed to delete Darner cache:  ||| Non se puido eliminar a caché de Darner: 
Failed to delete pipeline cache:  ||| Non se puido eliminar a caché de pipeline: 
Folders ||| Cartafoles
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopado automaticamente no cartafol CNF-Larp: data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente en cada ordenador, polo que o launcher o busca por ti. Aquí non se pode cambiar o cartafol.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopado automaticamente no cartafol CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente en cada ordenador, polo que o launcher o busca por ti. Aquí non se pode cambiar o cartafol.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopado automaticamente no cartafol CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente en cada ordenador, polo que o launcher o busca por ti. Aquí non se pode cambiar o cartafol.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopado automaticamente: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente en cada ordenador, polo que o launcher o busca por ti. Aquí non se pode cambiar o cartafol.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopado automaticamente: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente en cada ordenador, polo que o launcher o busca por ti. Aquí non se pode cambiar o cartafol.
GAME EXE (game_scarlett_master.exe) ||| Executable do xogo (game_scarlett_master.exe)
Install failed:  ||| A instalación fallou: 
Launch Options ||| Opcións de lanzamento
Launcher Language ||| Idioma do launcher
Move folder ||| Mover cartafol
Shared saves ||| Partidas compartidas
Share progress across runners and keep each runner’s original saves. ||| Comparte o progreso entre runners e conserva as partidas orixinais de cada un.
Sharing with {0} ||| Compártese con {0}
Shared progress is kept. Turn on to resume or change runners. ||| Consérvase o progreso compartido. Activa a opción para continuar ou cambiar os runners.
Shared save folder ||| Cartafol de partidas compartidas
View saves ||| Ver partidas
Choose runners ||| Escoller runners
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Escolle polo menos dous runners para o mesmo xogo. Copiaranse todas as partidas do runner inicial.
Use compatible save versions. The launcher does not merge or convert saves. ||| Usa versións de partidas compatibles. O iniciador non combina nin converte as partidas.
Start here ||| Comezar aquí
Turn on ||| Activar
Resume shared saves ||| Retomar as partidas compartidas
Choose at least two runners. Progress made while sharing was off stays separate. ||| Escolle polo menos dous runners. O progreso acadado coa opción desactivada mantense separado.
Resume ||| Retomar
No readable saves ||| Non hai partidas lexibles
Different game title. ||| Xogo diferente.
Start two runners for the same game and save in at least one of them. ||| Inicia dous runners para o mesmo xogo e garda unha partida con polo menos un deles.
Last saved by {0} ||| Última partida gardada con {0}
Unknown runner ||| Runner descoñecido
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Restaurar as partidas orixinais de cada runner? O progreso compartido quedará neste cartafol.
Could not read shared saves. Check the folder and refresh. ||| Non se puideron ler as partidas compartidas. Comproba o cartafol e actualiza a vista.
Finish the interrupted move or restore before playing. ||| Remata o traslado ou a restauración interrompidos antes de xogar.
Turn off sharing to finish restoring the original saves. ||| Desactiva a opción de compartir para rematar de restaurar as partidas orixinais.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows non puido cambiar o cartafol de partidas de {0}. Pecha as lapelas do Explorador de ficheiros e as aplicacións que usen os cartafoles de partidas ou os seus subcartafoles e téntao de novo.
Close the game and wait for save or folder operations to finish first. ||| Pecha o xogo e agarda a que rematen as operacións coas partidas ou cos cartafoles.
The selected runner folder or its shared link changed. ||| O cartafol do runner seleccionado ou a súa ligazón compartida cambiou.
A saved original already exists. ||| Xa existe unha copia do orixinal.
Shared save backups ||| Copias de partidas compartidas
Move back to the default folder ||| Volver ao cartafol predeterminado
Move shared saves to this folder? ||| Mover as partidas compartidas a este cartafol?
Private saves and backup history will stay where they are. ||| As partidas privadas e o historial de copias de seguranza quedarán onde están.
Restore the shared backup from {0}? ||| Restaurar a copia compartida do {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Substituirase o progreso compartido de todos os executores participantes. Primeiro verificarase unha copia de seguranza. As partidas privadas non cambiarán.
Shared saves and the best independent save each get {0} backup slots. ||| Hai {0} espazos para as partidas compartidas e outros tantos para a mellor partida independente.
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense (USB ou Bluetooth). Cruceta ou panca esquerda para moverte, A/× para seleccionar, B/○ para volver, LB/RB ou L1/R1 para cambiar de páxina e Start/Options para o inicio rápido. Ponse en pausa durante o xogo.
New ||| Novo
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Aínda non se atopou. Inicia CNF unha vez para que se cree o cartafol data\\TITLE_ID\\saves e logo preme en Actualizar.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Só se poden eliminar os gardados locais. Os gardados de GitHub non se ven afectados.
Open this runner's GitHub page in your browser. ||| Abre a páxina de GitHub deste runner no navegador.
Quit ||| Sair
Quit Americas Launcher? ||| Queres saír de Americas Launcher?
Game ||| Xogo
Runners & Storage ||| Runners e almacenamento
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Comproba folders.txt e completa calquera traslado de cartafol pendente en Darner. Despois, actualiza a páxina.
Check the Vodka data folder in Launch Options before managing saves. ||| Comproba o cartafol de datos de Vodka nas opcións de inicio antes de xestionar as partidas.
Limit startup update checks to once every 10 hours ||| Buscar actualizacións ao iniciar como máximo cada 10 horas
Uninstall Darner… ||| Desinstalar Darner…
Uninstall ReVIctory… ||| Desinstalar ReVIctory…
Saves, data and mods are kept by default. ||| Por defecto consérvanse as partidas, os datos e os mods.
Delete only {0}? Other files are kept. ||| Queres eliminar só {0}? Conservaranse os demais ficheiros.
Remove {0} and its local files? The game folder is kept. ||| Queres eliminar {0} e os seus ficheiros locais? Conservarase o cartafol do xogo.
Clear this box to also delete saves, data and mods. ||| Desmarca esta caixa para eliminar tamén as partidas, os datos e os mods.
Keep saves, data and mods ||| Conservar partidas, datos e mods
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Queres eliminar só bin\larp.exe? Conservaranse os demais ficheiros deste cartafol personalizado.
Launcher updates ||| Actualizacións do launcher
Yes ||| Si
No ||| Non
Re-Save brings back the saves from before Install for:  ||| Re-Save recupera os gardados de antes da instalación de: 
Re-Save failed:  ||| Fallou Re-Save: 
Select Version (+ Pre-Release) ||| Seleccionar Build(All)
Show Runners Name: ON ||| Amosar nome dos runners: ACTIVADO
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Amosa o nome do runner en Discord mentres hai un xogo en execución. Desactiva para amosar só GTA VI.
Some files could not be deleted:\n ||| Non se puideron eliminar algúns ficheiros:\n
Stable Last ||| Última estable
Start  ||| Iniciar 
Streamline folder (bin\\x64) ||| Cartafol Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| A versión de consola que escollas aquí gardarase e os seguintes inicios abrirán directamente a consola seleccionada. Máis tarde podes cambiar esta opción na configuración de arriba á dereita de Quick Play.
The folder must be named \ ||| O cartafol debe chamarse \
This deletes darner.exe and the whole folder  ||| Isto elimina darner.exe e todo o cartafol 
This deletes victory.exe and the whole folder  ||| Isto elimina victory.exe e todo o cartafol 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Este cartafol non parece CNF-Larp. Escolle o cartafol que contén bin\\larp.exe, series-s.cmd ou series-x.cmd.
Top 10 of The race, from  ||| Top 10 de The race, desde
Update Available ||| Hai unha actualización dispoñible
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| O teu gardado actual consérvase nun cartafol de copia de seguranza chamado saves.old, xunto ao cartafol saves, para: 
Your own extra arguments and environment variables for each runner. ||| Os teus propios argumentos adicionais e variables de contorno para cada runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe hai que descargalo no cartafol onde están os ficheiros do xogo e o exe do xogo 
soon ||| en breve
Adding OptiScaler will be available from the mod list. ||| A engadir OptiScaler estará dispoñible desde a lista de mods.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Configuración máis doada: engadirase unha guía de iniciación para que as novas usuarias e os novos usuarios comecen máis rápido.
•  Larp-AMD in CNF ||| •  Larp-AMD en CNF
•  Larpcity in CNF ||| •  Larpcity en CNF
•  Original CNF in CNF ||| •  CNF orixinal en CNF
Quick Play will be more useful and better looking. ||| Quick Play será máis útil e terá mellor aspecto.
The Mods section will be improved and its mod list expanded. ||| A sección de Mods mellorarase e a súa lista de mods ampliarase.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Engadiranse os runners Vodka, Larp-dilih e Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Queres un novo idioma no launcher? Envía a túa solicitude a través da ligazón de Preguntas e solicitudes, abaixo á esquerda.
Add Custom Runner ||| Engadir Custom Runner
Add to favourites ||| Engadir a favoritos
Remove from favourites ||| Quitar de favoritos
Remove this custom runner? ||| Queres quitar este Custom Runner?
Open page ||| Abrir a páxina
Installed ||| Instalado
Has its own page: Launch > {0} ||| Ten a súa propia páxina: Iniciar > {0}
Settings on its own page ||| Axustes na súa propia páxina
Open its page: settings, updates and the log. ||| Abre a súa páxina: axustes, actualizacións e o rexistro.
Game Settings ||| Axustes do xogo
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| A versión de consola que escollas aquí gardarase e os seguintes inicios abrirán directamente a consola seleccionada. Máis tarde podes cambiar esta opción na configuración de arriba á dereita de Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Abre a páxina de GitHub de Vodka no navegador.
Select Version ||| Escoller versión
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Elixe calquera versión de GitHub, incluídas as previas. Descárgase e compílase o seu commit.
Checks whether a newer release or commit is available. ||| Comproba se hai unha versión ou un commit máis recente.
New source is downloaded. Build it to get vodka.exe. ||| Descargouse código novo. Compílao para obter vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Só no primeiro inicio: Vodka compila os shaders — pode levar decenas de minutos (uns 30–40 min nunha tarxeta de 16 GB); as cargas son lentas, non o peches. Se a pantalla queda gris ou parada despois de compilar, preme Intro unha vez na xanela do xogo.
Larpcity in Larp Based ||| Larpcity en Larp Based
Original CNF in Larp Based ||| CNF orixinal en Larp Based
Larp-AMD in Larp Based ||| Larp-AMD en Larp Based
Built from source (Stable or Select Version) ||| Compilado desde o código (estable ou versión escollida)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF baseado en Larp
Vodka Mods Folder ||| Cartafol de mods de Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| O cartafol de mods dentro do cartafol de Vodka (%LOCALAPPDATA%\larp\mods por defecto). Vodka carga todos os .dll e .asi que hai nel no seguinte inicio. Tamén carga os mods do cartafol mods xunto a vodka.exe, que non se mostra aquí. O cartafol non se pode cambiar aquí.
Gimzzy Mods Folder ||| Cartafol de mods de Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| O cartafol de mods dentro do cartafol de Gimzzy. O lanzador non o crea. O cartafol non se pode cambiar aquí.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy aínda non carga mods. Os ficheiros deste cartafol non teñen efecto.
Pipeline / shared cache for Vodka ||| Caché de pipeline / compartida para Vodka
Interface size ||| Tamaño da interface
# Play time
Play time ||| Tempo de xogo
No play time yet. It is counted from Play until the game closes. ||| Aínda non hai tempo de xogo. Cóntase desde Xogar ata que se pecha o xogo.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| menos dun minuto
Played: {0} ||| Xogado: {0}
In all: {0} ||| En total: {0}
Running now ||| En execución agora
Last played {0} ||| Última partida {0}
Played {0} this time, {1} in all. ||| Xogaches {0} esta vez, {1} en total.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| O Xogo rápido aínda non está configurado. Configúrao primeiro en Inicio.
{0} is not installed. Install it on the Larp Based page first. ||| {0} non está instalado. Instálao primeiro na páxina Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} non está instalado. Instálao primeiro no lanzador.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Non hai ningún runner chamado '{0}'. Usa cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay ou o id dun runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Únete ao noso Discord para obter axuda
# Portwatch Mods
Browse Portwatch mods ||| Explorar mods de Portwatch
Portwatch Mods ||| Mods de Portwatch
Search mods or creators ||| Buscar mods ou creadores
All categories ||| Todas as categorías
Most liked ||| Máis populares
Newest ||| Máis recentes
Mod menus ||| Menús de mods
Script hooks ||| Hooks de scripts
Graphics ||| Gráficos
Fun ||| Diversión
Multiplayer ||| Multixogador
Launchers ||| Iniciadores
Other ||| Outros
Choose a runner ||| Escolle un runner
No eligible runners ||| Sen runners compatibles
Only reported working ||| Só os que funcionan segundo os usuarios
Creator’s page ↗ ||| Páxina do creador ↗
Compatibility ||| Compatibilidade
Positive reports / total reports ||| Informes positivos / total de informes
No compatibility reports yet. ||| Aínda non hai informes de compatibilidade.
Reported working ||| Funciona segundo os usuarios
No reports for this runner. Check compatibility with the creator. ||| Non hai informes para este runner. Consulta a compatibilidade co creador.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilidade incerta. Consulta as instrucións do creador.
Choose a runner in the built-in installer. ||| Escolle un runner no instalador integrado.
Follow the creator’s setup instructions for this project. ||| Segue as instrucións do creador para este proxecto.
Install a supported runner, then refresh. ||| Instala un runner compatible e actualiza a lista.
Choose a runner to review the install. ||| Escolle un runner para revisar a instalación.
Open installer ||| Abrir o instalador
Review install ||| Revisar a instalación
View project ||| Ver o proxecto
Review installation ||| Revisar a instalación
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instala só mods de creadores de confianza. Os mods poden executar código ao iniciar o runner.
Files to add ||| Ficheiros que se engadirán
Existing files will not be replaced. ||| Non se substituirán os ficheiros existentes.
VIctory runners share their mods folder. ||| Os runners de VIctory comparten o cartafol de mods.
No matching mods. Try a different search or filter. ||| Non se atoparon mods. Cambia a busca ou o filtro.
See the creator’s page for details. ||| Consulta os detalles na páxina do creador.
Loading Portwatch mods… ||| Cargando os mods de Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Os informes en directo non están dispoñibles. Amósase o catálogo publicado por Portwatch.
Could not load the Portwatch catalog. ||| Non se puido cargar o catálogo de Portwatch.
Checking the latest release… ||| Comprobando a última versión…
Choose the release file for your runner. ||| Escolle o ficheiro da versión para o teu runner.
Downloading and checking files… ||| Descargando e comprobando os ficheiros…
Installing… ||| Instalando…
Cancelled. ||| Cancelado.
The request timed out. Try again. ||| Esgotouse o tempo de espera. Téntao de novo.
No published release was found. Open the creator’s page. ||| Non se atopou ningunha versión publicada. Abre a páxina do creador.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Non se atopou un ficheiro compatible con SHA-256. Abre a páxina do creador.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Este paquete precisa unha configuración especial. Consulta as instrucións de instalación do creador.
The runner changed or is busy. Check the selection and try again. ||| O runner cambiou ou está ocupado. Revisa a selección e téntao de novo.
This file already exists. No existing files will be replaced. ||| Este ficheiro xa existe. Non se substituirá ningún ficheiro existente.
Install VISE with the required plugins in this runner first. ||| Primeiro instala VISE cos complementos necesarios neste runner.
This package needs ViceHook in the runner’s mods folder. ||| Este paquete precisa ViceHook no cartafol de mods do runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Este ASI precisa un único cargador identificable. Consulta as instrucións do creador para VISE ou ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| O SHA-256 non coincide co de GitHub. Non se instalou ningún ficheiro.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub limita as solicitudes. Téntao máis tarde ou abre a páxina do creador.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Este runner non ten un cartafol propio de mods. Revisa a configuración ou as instrucións do creador.
Wait for the current operation or game to finish. ||| Agarda a que remate a operación actual ou o xogo.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Engade un atallo a Steam que abre o lanzador. Steam ten que estar pechado mentres se engade.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Engade a túa propia estación á roda de radio: música local, YouTube, Plex ou Spotify. Instalar executa o instalador do autor para cada runner escollido (VISE instálase tamén se falta). Eliminar conserva a túa música e os teus axustes. VISE elimínase tamén cando ningún outro mod o usa.
Allow Co-Op ||| Permitir Co-Op
Before you start the game, press Runtime and download the required files. ||| Antes de iniciar o xogo, preme Runtime e descarga os ficheiros necesarios.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Falta Direct3D Agility SDK. Descárgao en Runtime para activar Xogar.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Descarga unha compilación lista desde as versións de GitHub do repositorio. Non se compila nada.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Descarga os ficheiros de runtime (DLSS, Streamline, FSR, ...) xunto a vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Descarga os ficheiros de runtime que usa MiniXS, no seu cartafol.
Downloads the newest release and runs its installer. ||| Descarga a versión máis nova e executa o seu instalador.
Downloads the newest stable MiniXS.exe. ||| Descarga o MiniXS.exe estable máis recente.
Drop a runner folder to use it ||| Solta un cartafol de runner para usalo
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Para Darner, activa os mods cando se pregunte durante a instalación. Tamén podes cambiar Cargar mods en Configuración do xogo → Outros axustes → Ferramentas. Reinicia o xogo e preme F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopado automaticamente: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. O ID do título é distinto en cada ordenador, polo que o lanzador o busca por ti. Este cartafol non se pode cambiar aquí.
Game settings: to change the game's settings, press F10 in the game. ||| Configuración do xogo: para cambiar os axustes do xogo, preme F10 dentro del.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod de xogabilidade para VIctory, darner e os runners larp. Ao instalar pregunta para que runner é.
Install Stable ||| Instalar estable
Install latest release ||| Instalar a última versión
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Controis de teclado e rato para Vodka, mediante o instalador propio da versión. Instalar descarga a versión máis nova e comprobaa.
More runners will be added in the future. ||| No futuro engadiranse máis runners.
Music folder ||| Cartafol de música
New Mods ||| Mods novos
Nothing is copied, moved or downloaded. ||| Non se copia, move nin descarga nada.
Open the LarpCity error guide ||| Abrir a guía de erros de LarpCity
Pick any release, pre-releases included. ||| Escolle calquera versión, incluídas as versións previas.
Remove truekeys from Vodka ||| Eliminar truekeys de Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam mostra este nome para o atallo de Americas Launcher. Preme de novo en Engadir o teu runner a Steam despois de cambialo.
The commit of the latest GitHub release (recommended). ||| O commit da última versión de GitHub (recomendado).
The newest release with a Windows zip or exe. ||| A versión máis nova cun zip ou exe de Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notificacións de desbloqueo, lista de progreso e lista de control do 100%. Instala Achievements.dll nos runners que escolles: Vodka, Community CNF-Larp, Larp-AMD e MiniXS. Preme F11 dentro do xogo para ver a lista.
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
original ||| orixinal
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Os cambios gárdanse de inmediato. O xogo lee a maioría deles mentres funciona.
Choose a SumoNoir Achievements version to download: ||| Escolle unha versión de SumoNoir Achievements para descargar:
Choose a Custom Radio with Vise Mod version to download: ||| Escolle unha versión de Custom Radio with Vise Mod para descargar:
Choose the folder that has {0} ||| Escolle o cartafol que contén {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Escolle o cartafol pai dos datos, da caché ou dos mods de Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Pecha Steam primeiro e logo téntao de novo. Steam reescribe o seu ficheiro de atallo mentres funciona, así que o cambio perderíase.
Close the game first, then install or remove truekeys. ||| Pecha o xogo primeiro e despois instala ou elimina truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Pecha o xogo primeiro. Non se pode restaurar un gardado mentres hai un xogo en execución.
Continue? ||| Continuar?
Contributions ||| Contribucións
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start rematou. Conserváronse as túas exportacións de gardados, datos, mods e cartafoles personalizados.
Could not download Kerosene:  ||| Non se puido descargar Kerosene: 
Could not download Menyoo DX12:  ||| Non se puido descargar Menyoo DX12: 
Could not download Custom Radio with Vise Mod:  ||| Non se puido descargar Custom Radio with Vise Mod: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| Non se puido obter o instalador de Custom Radio with Vise Mod para eliminalo: 
Could not install SumoNoir Achievements:  ||| Non se puido instalar SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Non se puido mover o cartafol de MiniXS: 
Could not move the Vodka folder:  ||| Non se puido mover o cartafol de Vodka: 
Could not open the music folder:  ||| Non se puido abrir o cartafol de música: 
Could not open truekeys.ini:  ||| Non se puido abrir truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Non se puido ler a páxina de versións de SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Non se puideron ler as versións de SumoNoir Achievements: 
Could not read the Custom Radio with Vise Mod release page:  ||| Non se puido ler a páxina de versións de Custom Radio with Vise Mod: 
Could not read the Custom Radio with Vise Mod releases:  ||| Non se puideron ler as versións de Custom Radio with Vise Mod: 
Could not start the Kerosene script:  ||| Non se puido iniciar o script de Kerosene: 
Could not start the Menyoo installer:  ||| Non se puido iniciar o instalador de Menyoo: 
Could not start the Custom Radio with Vise Mod installer:  ||| Non se puido iniciar o instalador de Custom Radio with Vise Mod: 
Delete Achievements.dll from:  ||| Eliminar Achievements.dll de: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Descarga os ficheiros de runtime que usa Vodka. «Descargar todo» pon cada ficheiro xunto a vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Activar os mods para Darner? Darner cargará todas as DLL do seu cartafol de mods na próxima vez que se inicie.
Install Achievements.dll into: ||| Instalar Achievements.dll en:
Install an older SumoNoir Achievements ||| Instalar un SumoNoir Achievements anterior
Install an older Custom Radio with Vise Mod ||| Instalar un Custom Radio with Vise Mod anterior
Install into the plugins folder of: ||| Instalar no cartafol de plugins de:
Installs on this PC ||| Instalado neste PC
Kerosene is not installed for any runner. ||| Kerosene non está instalado en ningún runner.
Larp build (not recognised) ||| Compilación larp (non recoñecida)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Mover o cartafol de Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Non se atopou ningunha versión de SumoNoir Achievements con Achievements.dll.
No Custom Radio with Vise Mod release with  ||| Non se atopou ningunha versión de Custom Radio with Vise Mod con 
No default builds or caches to remove. Custom folders are kept. ||| Non hai compilacións predeterminadas nin cachés que eliminar. Os cartafoles personalizados consérvanse.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Non se atopou ningún runner larp ou de Vodka co seu exe do xogo. Primeiro define o cartafol do runner (debaixo do seu botón Xogar).
No releases with a Windows zip or exe were found. ||| Non se atoparon versións cun zip ou exe de Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Ningún runner ten aínda cartafol de gardados. Inicia un runner unha vez para crear o seu cartafol de gardados (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Non se atopou ningún runner neste cartafol. Solta o cartafol que contén o .exe do runner.
No runner with its game exe was found. Install the runner first, then try again. ||| Non se atopou ningún runner co seu exe do xogo. Instala primeiro o runner e logo téntao de novo.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Non se atopou ningún runner co seu exe do xogo. Primeiro define o cartafol do runner (debaixo do seu botón Xogar).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Non se atoparon gardados neste cartafol. Escolle un cartafol de gardados, o cartafol data que contén TITLE_ID\saves, ou o cartafol do runner que contén data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Non se atopou nada. Arrastra o cartafol do runner ao lanzador.
Pick a place outside the Vodka folder. ||| Escolle un lugar fóra do cartafol de Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| O modo portátil necesita un cartafol con permiso de escritura. Move o lanzador a un cartafol no que poidas escribir.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Eliminar truekeys do cartafol do xogo? O seu truekeys.ini (as túas asignacións de teclas) tamén se elimina. Copia primeiro ese ficheiro se queres conservalo.
Restore this save into  ||| Restaurar este gardado en 
Search finished. ||| Busca rematada.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Define primeiro o xogo (o seu cartafol e game.exe). truekeys vai no cartafol do xogo.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Varios runners usan este cartafol. Revisa o cartafol que se amosa baixo o botón Xogar de cada runner antes de eliminalo.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Algo saíu mal. O lanzador segue aberto; reinícialo se non se comporta como esperas. Os detalles tamén están en crash.log.
That folder is gone. ||| Ese cartafol xa non existe.
The Vodka folder was moved to:  ||| O cartafol de Vodka moveuse a: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| O gardado actual gárdase primeiro dunha copia e despois substitúese. O cartafol substituído consérvase tamén como saves.replaced ata a seguinte restauración ou instalación.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| O xogo aínda non creou o seu ficheiro de axustes. Inicia o xogo unha vez (Iniciar xogo) e logo abre de novo Configuración do xogo.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| O xogo está en máis dun cartafol. Escolle o que queres xogar; podes cambialo en Configuración.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Non se atopou o xogo. Escolle ti mesmo o Cartafol do xogo e o Executable do xogo.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| O lanzador non coñece esta compilación. Escolle a páxina que debería executala. Instalar ou Actualizar nesa páxina substituiría os seus ficheiros, e o lanzador pregunta antes.
The minixs folder in that location is not empty. Pick another folder. ||| O cartafol minixs desa localización non está baleiro. Escolle outro cartafol.
The save folder is gone. Start Vodka once, then press Refresh. ||| O cartafol de gardados desapareceu. Inicia Vodka unha vez e logo preme Actualizar.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| O cartafol de gardados desapareceu. Inicia unha vez un runner baseado en Victory e logo preme Actualizar.
The save folder is gone. Start the runner once, then press Refresh. ||| O cartafol de gardados desapareceu. Inicia o runner unha vez e logo preme Actualizar.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| A configuración non se completou: configure non terminou. Revisa o rexistro e logo escolle de novo esta versión de CNF en Inicio rápido para executar configure outra vez.
This backup is locked. ||| Este gardado está bloqueado.
This replaces the runner files in a folder you chose yourself: ||| Isto substitúe os ficheiros do runner nun cartafol que escolles ti mesmo:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Isto executa o programa seguinte con nvprofile. Cambia o perfil do controlador NVIDIA para vodka.exe e para calquera outra aplicación que o comparta. O axuste mantense despois de desinstalar Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de truekeys non ten lista SHA-256, así que a descarga non se pode comprobar. Instalala igualmente?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Este victory.exe non indica para que runner é. Escolle o runner que debe usalo.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Para engadir un cartafol de CNF que descargaches ti mesmo, preme Escoller cartafol debaixo do botón Xogar, ou solta o cartafol no lanzador.
Use this folder for {0}? ||| Usar este cartafol para {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE non se eliminou, porque non se puido descargar o seu instalador: 
VIctory build (not recognised) ||| Compilación VIctory (non recoñecida)
Vodka now uses  ||| Vodka usa agora 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Agarda a que remate a operación ou o xogo actual antes de cambiar un Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Agarda a que remate a operación ou o xogo actual antes de cambiar o cartafol.
Wait for the current operation or game to finish before deleting files. ||| Agarda a que remate a operación ou o xogo actual antes de eliminar ficheiros.
Wait for the current operation or game to finish before resetting storage. ||| Agarda a que remate a operación ou o xogo actual antes de restablecer o almacenamento.
Which CNF version should Quick Play use? ||| Que versión de CNF debe usar Inicio rápido?
Which copy of the game? ||| Que copia do xogo?
Which runner is Kerosene for? ||| Para que runner é Kerosene?
Which runner is Menyoo for? ||| Para que runner é Menyoo?
Which runner is this? ||| Que runner é este?
You can change it in Settings. ||| Podes cambialo en Configuración.
You have ||| Tes
Your game was found and selected: ||| O teu xogo foi atopado e seleccionado:
is ready to install ||| está listo para instalar
truekeys is not installed in the game folder yet. ||| truekeys aínda non está instalado no cartafol do xogo.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} non está nese cartafol. Escolle o cartafol que contén o seu .exe.
Select your language ||| Selecciona o teu idioma
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Benvido a Americas Launcher. Este launcher configura, actualiza, compila e inicia automaticamente as capas de compatibilidade de Xbox Series X|S (GDK). Este proxecto está pensado só para xogos que posúes legalmente e que están descomprimidos no teu propio PC. Americas Launcher non inclúe, non descarga nin distribúe xogos, claves nin ficheiros SDK de consola.
Lets Start: ||| Comecemos:
Select Game folder and exe: ||| Selecciona o cartafol e o exe do xogo:
We recommend selecting the game folder and exe. ||| Recomendámosche seleccionar o cartafol e o exe do xogo.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| O exe do xogo debe estar directamente dentro do cartafol do xogo. Se non é así, move primeiro o exe do xogo ao cartafol do xogo.
Let's begin ||| Comecemos
Welcome to ||| Benvido a
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Preme Xogar para iniciar o xogo co teu runner. Se omitiches o runner, preme primeiro aquí Iniciar configuración.
Install, update and start the other runners. ||| Instala, actualiza e inicia os outros runners.
Add mods to your runners and open their mod folders. ||| Engade mods aos teus runners e abre os seus cartafoles de mods.
Change the game folder, the exe, the language and more. ||| Cambia o cartafol do xogo, o exe, o idioma e máis.
You can choose them on the first page of this setup. ||| Podes escollelos na primeira páxina desta configuración.
Set folder and exe ||| Cartafol e exe
How to use ||| Como se usa
empty ||| baleiro
Back ||| Atrás
Skip ||| Omitir
Finish ||| Rematar
Welcome ||| Benvido
to ||| a
Setup your Runner ||| Configura o teu runner
Xbox console ||| Consola Xbox
Resolution ||| RESOLUCIÓN
Installing ||| Instalando
Install Done ||| Instalación rematada
Building ||| Compilando
Build Done ||| Compilación rematada
The install did not finish. Check the log. ||| A instalación non rematou. Revisa o rexistro.
The build did not finish. Check the log. ||| A compilación non rematou. Revisa o rexistro.
Building can take 5 to 10 minutes. Please wait. ||| A compilación pode levar de 5 a 10 minutos. Agarda, por favor.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS instala a última versión estable. Non hai nada que compilar.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Fai clic nun dos runners de abaixo para configurar o teu runner, ou en Outros runners para instalar outros runners.
Other runners ||| Outros runners
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Algúns ficheiros do código fonte deste runner modificáronse neste PC e a actualización tamén os cambia:
Replace them with the new version? A copy of your files is saved first. ||| Substituílos pola versión nova? Antes gárdase unha copia dos teus ficheiros.
Uninstall ||| Desinstalar
Uninstall this recomp from your device. ||| Desinstala este recomp do teu dispositivo.
Uninstall Darner from your device. ||| Desinstala Darner do teu dispositivo.
Uninstall this CNF runner from your device. ||| Desinstala este runner CNF do teu dispositivo.
Delete FoxHound's installed files? ||| Eliminar os ficheiros instalados de FoxHound?
The launcher did not download this copy, so it does not delete it. ||| O lanzador non descargou esta copia, así que non a elimina.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| Tempo máis variado
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Cando este mod se executa, a opción Weather fix propia de Vodka desactívase.
Weather Settings ||| Axustes do tempo
Opens VarIableWeather.ini in the mods folder. ||| Abre VarIableWeather.ini na cartafol de mods.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| O tempo chega en períodos: primeiro o tempo do xogo e despois un tempo inestable de nubes, chuvia, trebóns e tormentas. A instalación pregunta para que runner é. Axustes do tempo edita VarIableWeather.ini (duración dos períodos, variación, furacáns).
Host server ||| Aloxar servidor
Opens the hosting guide. ||| Abre a guía de aloxamento.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Escuro
Light ||| Claro
System ||| Sistema
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Desactivado por defecto. Actívao para compartir unha soa cartafol de gardados entre os runners do mesmo xogo. Cada runner conserva a súa configuración.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| Aínda non hai ningún executor compatible instalado (Vodka, Vodka-RDNA, Larpcity, Larp More Better ou VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| Instalado en {0}: {1}. Xa está dispoñible a versión {2}: preme Instalar.
Installed in {0}: {1}. Up to date. ||| Instalado en {0}: {1}. Actualizado.
Installed in {0}: {1}. ||| Instalado en {0}: {1}.
Installed in {0}. ||| Instalado en {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} non coincide coa lista SHA-256 da versión. Non se usou a descarga.
Add Exit Game to which runner? ||| A que executor engadir Exit Game?
Close the game first, then install Exit Game. ||| Pecha primeiro o xogo e despois instala Exit Game.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de Exit Game non ten lista SHA-256, así que a súa descarga non se pode comprobar. Instalala igualmente?
Close the game first, then remove Exit Game. ||| Pecha primeiro o xogo e despois quita Exit Game.
No Exit Game release with larp_exit_game.dll was found. ||| Non se atopou ningunha versión de Exit Game con larp_exit_game.dll.
Quit to desktop from the pause menu ||| Saír ao escritorio desde o menú de pausa
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Amosa Exit Game en Pausa > Xogo e fai que peche o xogo como o botón de pechar da xanela, para saír ao escritorio co mando, sen Alt+F4.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 nas opcións de inicio do executor deixa o menú ao xogo. Compilado a partir do código revisado de Geofferey/larp-exit-game; empaquetado como mod por SavageCore, a partir da PR de Vodka #2857.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Cambia o código do propio xogo na memoria, así que o executor non importa. Instalar pregunta cal o recibe e copia larp_exit_game.dll no seu cartafol mods. Só a versión 1.0.2.1 do xogo: en calquera outra versión o mod non cambia nada.
Remove Exit Game ||| Quitar Exit Game
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0} está instalado en {1}. Aparece en Pausa > Xogo no próximo inicio.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| Quitar Exit Game? A súa DLL bórrase de cada executor que a teña.
Any runner ||| Calquera executor
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| Atallo
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| Crea un atallo no Escritorio ou no menú Inicio que inicia o xogo con este executor.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| Crea un atallo no Escritorio ou no menú Inicio que inicia o xogo con esta versión de CNF e esta consola.
Create shortcut ||| Crear atallo
Could not determine the launcher executable path. ||| Non se puido determinar a ruta do executable do lanzador.
Desktop ||| Escritorio
Start menu ||| Menú Inicio
Keep the launcher minimized ||| Manter o lanzador minimizado
Start the launcher in the tray ||| Iniciar o lanzador na bandexa do sistema
Close the launcher once the game has started ||| Pechar o lanzador cando o xogo comece
Close the launcher when the game exits ||| Pechar o lanzador cando o xogo se peche
Create ||| Crear
Choose the Desktop, the Start menu or both. ||| Escolle o Escritorio, o menú Inicio ou ambos.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| Inicia o xogo con este executor, igual que premer Iniciar ou Xogar aquí. Poñelo en:
While the game runs: ||| Mentres o xogo se executa:
Shortcut created: ||| Atallo creado:
Could not create: ||| Non se puido crear:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| Engade o lanzador á túa biblioteca de Steam, ou un executor que inicie o xogo directamente.
Play in Steam starts ||| Xogar en Steam inicia
What Play in Steam starts ||| Que inicia Xogar en Steam
Americas Launcher only ||| Só Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| O lanzador iníciase oculto, cunha icona xunto ao reloxo. Fai clic na icona para abrilo.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| O lanzador péchase en canto o xogo está en marcha. Entón Steam non pode seguir o xogo por si mesmo.
Steam then sees the game end, so playtime and the Playing status are right. ||| Así Steam ve cando remata o xogo, e o tempo de xogo e o estado «Xogando» son correctos.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| Engade a Steam un atallo para o escollido arriba. Steam debe estar pechado mentres se engade.
The game's splash image was not found, so Steam shows its own library art. ||| Non se atopou a imaxe de presentación do xogo, así que Steam amosa as súas propias imaxes de biblioteca.
The library art could not be written for every account (see the log). ||| Non se puideron escribir as imaxes de biblioteca para todas as contas (ver o rexistro).
Add to Steam ||| Engadir a Steam
Added "{0}" to {n0} Steam account(s). ||| «{0}» engadido a {n0} conta(s) de Steam.
Updated "{0}" in {n0} Steam account(s). ||| «{0}» actualizado en {n0} conta(s) de Steam.
No Steam account folder was found. ||| Non se atopou ningún cartafol de conta de Steam.
Start Steam again to see it in your library. ||| Abre de novo Steam para velo na túa biblioteca.
Steam was not found on this computer (no SteamPath in the registry). ||| Non se atopou Steam neste ordenador (non hai SteamPath no rexistro).
Show Americas Launcher ||| Amosar Americas Launcher
Exit ||| Saír
{0} could not be updated. Check the messages in the launcher. ||| Non se puido actualizar {0}. Revisa as mensaxes no lanzador.
Could not select {0}. Open its card in the launcher and try again. ||| Non se puido seleccionar {0}. Abre a súa tarxeta no lanzador e téntao de novo.
Start the launcher in the tray: ON ||| Iniciar o lanzador na bandexa do sistema: SI
Start the launcher in the tray: OFF ||| Iniciar o lanzador na bandexa do sistema: NON
Close the launcher once the game has started: ON ||| Pechar o lanzador cando o xogo comece: SI
Close the launcher once the game has started: OFF ||| Pechar o lanzador cando o xogo comece: NON
Close the launcher when the game exits: ON ||| Pechar o lanzador cando o xogo se peche: SI
Close the launcher when the game exits: OFF ||| Pechar o lanzador cando o xogo se peche: NON
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better non está instalado. Instálao primeiro na páxina Larp Based.
Put the runner's name in the shortcut's name ||| Incluír o nome do executor no nome do atallo
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| Desactivado: o atallo só leva o nome do xogo. Un atallo para outro executor terá entón o mesmo nome e substituirao.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| Crea un atallo no Escritorio ou no menú Inicio que inicia Larp More Better con esta consola.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| Versións tan antigas teñen moitos erros que xa están corrixidos. Actualiza para obter as últimas funcións e unha experiencia máis fluída.
Your launcher is very out of date ||| A túa versión do lanzador está moi desactualizada
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres ranuras para os teus propios runners. Introduce o URL do repositorio de GitHub sen .git ao final. Exemplo: https://github.com/Marvisak/VIctory
Backups ||| Copias de seguridade
Selected save ||| Partida seleccionada
Search saves ||| Buscar partidas
Pick a save from the list ||| Escolle unha partida da lista
•  Adding OptiScaler will be available from the mod list. ||| •  Engadir OptiScaler estará dispoñible desde a lista de mods.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  Configuración máis sinxela: engadirase unha guía de inicio para que os novos usuarios poidan comezar máis rápido.
•  Quick Play will be more useful and better looking. ||| •  Quick Play será máis útil e de mellor aspecto.
•  The Mods section will be improved and its mod list expanded. ||| •  A sección de Mods mellorarase e ampliarase a súa lista.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  Engadiranse os runners Vodka, Larp-dilih e Gimzzy.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Queres un novo idioma no lanzador? Envía a túa solicitude a través da ligazón de preguntas e solicitudes, na parte inferior esquerda.
Delete winmm.dll from: {0}? Other mods are not touched. ||| Eliminar winmm.dll de: {0}? Os outros mods non se tocan.
Output ||| Saída
Mouse ||| Rato
Camera ||| Cámara
Vehicle ||| Vehículo
Controller ||| Mando
Bindings ||| Asignacións
Other controls ||| Outros controis
HUD and stats ||| HUD e estatísticas
On-screen indicators ||| Indicadores en pantalla
Performance panels ||| Paneis de rendemento
Small panel ||| Panel pequeno
Memory budgets ||| Orzamentos de memoria
Pipeline cache ||| Caché de pipelines
Upscaling ||| Escalado
Detail ||| Detalle
Frames ||| Fotogramas
Compatibility mods ||| Mods de compatibilidade
Latency ||| Latencia
Shadows ||| Sombras
Textures ||| Texturas
Water and volumetrics ||| Auga e volumétricos
Untested: read by the title, their effect here is not known ||| Sen probar: o título lles dá lectura, o seu efecto aquí é descoñecido
Movement and interaction ||| Movemento e interacción
Combat ||| Combate
Driving ||| Conducir
Aircraft ||| Aeronaves
Camera and puzzles ||| Cámara e puzzles
D-pad and menus ||| D-pad e menús
Folder: {0} ||| Carpeta: {0}
Folder not found ||| Non se atopou a carpeta
Build: {0} ||| Compilación: {0}
xbs_logo_480.png was not found in the Game Folder. ||| Non se atopou xbs_logo_480.png na carpeta do xogo.
The game reads these changes at its next start. Title settings: {0} ||| O xogo le estes cambios na súa próxima execución. Axustes do título: {0}
Windows HDR is off or unavailable on {0}. ||| O HDR de Windows está desactivado ou non está dispoñible en {0}.
{0} does not support HDR in its current configuration. ||| {0} non admite HDR na súa configuración actual.
Windows display information is unavailable. Manual HDR settings are available. ||| A información de pantalla de Windows non está dispoñible. Os axustes manuais de HDR sí.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Instalar descarga a versión nvidia-FULL ou amd-FULL de git.gtahub.st/gamingwithhomie69/larpcity, e despois executa configure.cmd no rexistro de abaixo. Xogar executa series-s.cmd ou series-x.cmd.
Small ||| Pequeno
Classic PC (default) ||| PC clásico (predeterminado)
Modern PC ||| PC moderno
Custom ||| Personalizado
Menu style ||| Estilo do menú
Appearance of the F10 menu. ||| Aspecto do menú F10.
Menu background transparency (%) ||| Transparencia do fondo do menú (%)
Amount of the game visible behind the new menu. ||| Cantidade do xogo visible detrás do novo menú.
Menu text size ||| Tamaño do texto do menú
Text and button size in the new menu. ||| Tamaño do texto e dos botóns no novo menú.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| Consola predeterminada do runner. Os botóns Play Series S e Play Series X do lanzador seleccionan a consola correspondente.
Window mode ||| Modo de xanela
Window mode at startup. ||| Modo de xanela ao iniciar.
Stretch to the window ||| Estirar á xanela
Stretch the picture to fill the window. ||| Estira a imaxe para encher a xanela.
Input mode ||| Modo de entrada
Automatic, mouse and keyboard, or gamepad. ||| Automático, rato e teclado ou mando.
Button icons ||| Iconas dos botóns
Choose which button icons the game displays. ||| Escolle que iconas de botóns mostra o xogo.
DualSense adaptive triggers ||| Gatillos adaptativos do DualSense
Enable adaptive trigger effects on DualSense controllers. ||| Activa os efectos adaptativos dos gatillos nos mandos DualSense.
DualSense trigger intensity ||| Intensidade dos gatillos do DualSense
Force applied by DualSense adaptive triggers. ||| Forza aplicada polos gatillos adaptativos do DualSense.
DualSense light bar ||| Barra de luz do DualSense
Follow the game or use a fixed lightbar color. ||| Seguir o xogo ou usar unha cor fixa na barra de luz.
DualSense USB haptics ||| Haptics USB do DualSense
Send haptic audio to the USB controller. ||| Envía o audio háptico ao mando USB.
DualSense haptics gain ||| Ganancia dos haptics do DualSense
Gain applied to the controller haptics. ||| Ganancia aplicada aos haptics do mando.
Frame generation pacing ||| Ritmo de xeración de fotogramas
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| Escolle o ritmo de LarpCity ou Streamline para a xeración de fotogramas de NVIDIA.
Enable the installed multi-frame generation unlocker. ||| Activa o desbloqueador de xeración multifotograma instalado.
Start-up advice ||| Consellos de inicio
Check memory speed and shader heap at startup. ||| Comproba a velocidade da memoria e o heap de shaders ao iniciar.
Performance panel at start (F9) ||| Panel de rendemento ao iniciar (F9)
Start with no panel, a small panel, or the medium panel. ||| Inicia sen panel, cun panel pequeno ou co panel medio.
Panels size ||| Tamaño dos paneis
Size of the performance panel. ||| Tamaño do panel de rendemento.
Panel corner ||| Esquina do panel
Position of the performance panel. ||| Posición do panel de rendemento.
Panel background ||| Fondo do panel
Opacity of the panel background. ||| Opacidade do fondo do panel.
Truekeys for Vodka ||| Truekeys para Vodka
Panel colour ||| Cor do panel
Color of the panel background. ||| Cor do fondo do panel.
Frame time and 1% low ||| Tempo de fotograma e 1% low
Show frame time and 1% low in the small performance panel. ||| Mostra o tempo de fotograma e o 1% low no panel de rendemento pequeno.
Start the game once to generate its title settings. ||| Inicia o xogo unha vez para xerar os seus axustes do título.
Could not read settings: {0} ||| Non se puideron ler os axustes: {0}
Turn on Windows HDR first. Applies at the next launch. ||| Activa primeiro o HDR de Windows. Aplícase no próximo inicio.
Enable HDR10 ||| Activar HDR10
Game monitor ||| Pantalla do xogo
Move the game window to this display after launch and use its HDR brightness values. ||| Move a xanela do xogo a esta pantalla despois de iniciar e usa os seus valores de brillo HDR.
Peak luminance (nits) ||| Luminancia máxima (nits)
HUD paper white (nits) ||| Papel branco do HUD (nits)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| Windows define este valor automaticamente. Garda un valor de {0} a {1} para anulalo.
Use the current display value ||| Usar o valor actual da pantalla
Could not save the monitor name: {0} ||| Non se puido gardar o nome do monitor: {0}
{0} · Windows HDR on ||| {0} · HDR de Windows activado
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · HDR de Windows activado · Pico de Windows {1} nits
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · HDR de Windows activado · Pico de Windows {1} nits · Branco SDR {2} nits
{0} · Windows HDR on · Windows peak unavailable ||| {0} · HDR de Windows activado · Pico de Windows non dispoñible
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · HDR de Windows activado · Pico de Windows non dispoñible · Branco SDR {1} nits
Enter a whole number from {0} to {1}. ||| Introduce un número enteiro de {0} a {1}.
Active streaming budget: {0} MB (package) ||| Orzamento de streaming activo: {0} MB (paquete)
Active streaming budget: {0} MB (F10) ||| Orzamento de streaming activo: {0} MB (F10)
Active streaming budget: console default ||| Orzamento de streaming activo: consola predeterminada
The Series S and X scripts take their frame-rate cap from options.ini. ||| Os scripts de Series S e X toman o límite de fotogramas de options.ini.
Package streaming budget (MB) ||| Orzamento de streaming do paquete (MB)
Default uses the F10 streaming budget. ||| Predeterminado usa o orzamento de streaming de F10.
Used when the package budget is default. Choose default to clear the F10 override. ||| Úsase cando o orzamento do paquete é predeterminado. Escolle predeterminado para borrar a anulación de F10.
The F10 streaming budget changed. Reopen settings. ||| O orzamento de streaming de F10 cambiou. Volve abrir os axustes.
The installed launch.ps1 sets LARP_{0} to {1}. ||| O launch.ps1 instalado define LARP_{0} como {1}.
GPU memory budget (MiB) ||| Orzamento de memoria da GPU (MiB)
1 to 1048576. Leave blank for the system budget. ||| De 1 a 1048576. Déixao en blanco para o orzamento do sistema.
Saved. ||| Gardado.
The saved game monitor ||| A pantalla de xogo gardada
{0} (runner default) ||| {0} (predeterminado do runner)
{0} is unavailable. Using {1} until it reconnects. ||| {0} non está dispoñible. Usando {1} ata que se reconecte.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| LarpCity v1.3.0 volve a SDR mentres o HDR de Windows está desactivado na súa primeira saída ({0}).
Larp (shader heap) ||| Larp (heap de shaders)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| Aplicar asigna larp.exe a «{0}» e cambia o heap para cada aplicación que use ese perfil.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| Perfil NVIDIA «{0}». Os cambios aplícanse a todas as aplicacións que usen este perfil.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| Aplicar actualiza «{0}» e «{1}». Os cambios aplícanse a todas as aplicacións que usen un destes perfís.
Move forward / Gas ||| Avanzar / Acelerar
Move backward / Brake ||| Retroceder / Frear
Move left / Steer left ||| Mover á esquerda / Virar á esquerda
Move right / Steer right ||| Mover á dereita / Virar á dereita
Jump / Confirm (A) ||| Saltar / Confirmar (A)
Melee (X) ||| Corpo a corpo (X)
Crouch / Back (B) ||| Agacharse / Atrás (B)
Enter / Hijack (Y) ||| Entrar / Secuestrar (Y)
Interact (D-pad Right) ||| Interactuar (D-pad dereita)
Weapon wheel (LB) ||| Rodeo de armas (LB)
Cover / Next inventory (RB) ||| Cuberta / Seguinte inventario (RB)
Sprint / Horn (LS) ||| Correr / Bocina (LS)
Look behind (RS) ||| Mirar atrás (RS)
Focus / Special (LS+RS) ||| Foco / Especial (LS+RS)
Pause / Menu (Start) ||| Pausa / Menú (Start)
Camera / View (Back) ||| Cámara / Vista (Back)
D-pad Up (Phone) ||| D-pad arriba (teléfono)
Shoot fallback (RT) ||| Disparo alternativo (RT)
Aim fallback (LT) ||| Apuntar alternativo (LT)
Driving handbrake (A) ||| Freo de man en condución (A)
Mouse -> Right stick ||| Rato -> Stick dereito
Walk (hold) ||| Andar (manter)
Horn (in vehicle) ||| Bocina (no vehículo)
Radio / vehicle menu (in vehicle) ||| Radio / menú do vehículo (no vehículo)
Headlights (in vehicle) ||| Faros (no vehículo)
Puzzle drag: left stick (hold) ||| Arrastre en puzzles: stick esquerdo (manter)
Puzzle drag: right stick (R icon) ||| Arrastre en puzzles: stick dereito (icona R)
Aircraft: throttle up / climb ||| Aeronave: aumentar gas / subir
Aircraft: throttle down / descend ||| Aeronave: reducir gas / descender
Aircraft: yaw left (X) ||| Aeronave: guiñada á esquerda (X)
Aircraft: yaw right (B) ||| Aeronave: guiñada á dereita (B)
Aircraft: pitch forward (nose down) ||| Aeronave: cabeceo cara adiante (morro abaixo)
Aircraft: pitch back (nose up) ||| Aeronave: cabeceo cara atrás (morro arriba)
Aircraft: roll left ||| Aeronave: balanceo á esquerda
Aircraft: roll right ||| Aeronave: balanceo á dereita
Aircraft: fire (RB) ||| Aeronave: disparar (RB)
Aircraft: landing gear (L3) ||| Aeronave: tren de aterraxe (L3)
Additional melee key (X) ||| Tecla de corpo a corpo adicional (X)
Confirm (A) ||| Confirmar (A)
Cancel (B) ||| Cancelar (B)
Pause (Start) ||| Pausa (Start)
Map (Start) ||| Mapa (Start)
Unknown controls profile. ||| Perfil de controis descoñecido.
This action accepts one key or mouse button. ||| Esta acción acepta unha tecla ou un botón do rato.
Bindings changed on disk. Reopen the settings and try again. ||| As asignacións cambiaron no disco. Volve abrir os axustes e téntao de novo.
Enter a recognized key, record a key or mouse button, or enter none. ||| Introduce unha tecla recoñecida, grava unha tecla ou botón do rato, ou introduce ningunha.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| Cambia o perfil de controlador NVIDIA para larp.exe. Windows pide acceso de administrador ao aplicar un cambio.
Reading NVIDIA driver profile... ||| Lendo o perfil do controlador NVIDIA...
Current: {0} MiB ||| Actual: {0} MiB
Current: driver default (512 MiB) ||| Actual: predeterminado do controlador (512 MiB)
Could not start LarpCity. ||| Non se puido iniciar LarpCity.
Choose the folder for FoxHound ||| Escolle a carpeta para FoxHound
Choose the folder with your game files and victory.exe ||| Escolle a carpeta cos ficheiros do xogo e victory.exe
Choose the new folder ||| Escolle a nova carpeta
{0} already exists in that folder. Remove it or pick another folder. ||| {0} xa existe nesa carpeta. Elimínao ou escolle outra carpeta.
Choose the new folder for FoxHound ||| Escolle a nova carpeta para FoxHound
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| Pecha LarpCity para gardar os controis aquí, ou cámbiaos no menú F10 do xogo.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| A versión instalada de LarpCity cambiou. Volve abrir os axustes antes de gardar as asignacións.
Controls profile ||| Perfil de controis
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| Os presets de PC clásico e PC moderno aplícanse. Gardar unha asignación cambiada pasa a Personalizado e mantén as outras asignacións.
Enable mouse and keyboard ||| Activar rato e teclado
Mouse sensitivity ||| Sensibilidade do rato
Invert mouse Y axis ||| Inverter o eixo Y do rato
Invert mouse wheel ||| Inverter a roda do rato
Auto-center the camera when driving ||| Centrar automaticamente a cámara ao conducir
Keyboard driving ||| Condución con teclado
Walking speed ||| Velocidade ao andar
Left-click melee ||| Corpo a corpo con clic esquerdo
Aim-down-sights sensitivity ||| Sensibilidade ao apuntar
Stick drag range ||| Rango de arrastre do stick
Mouse flight controls ||| Controis de voo con rato
The control changed on disk. Reopen settings. ||| O control cambiou no disco. Volve abrir os axustes.
Used when Input mode is Auto. ||| Úsase cando o Modo de entrada é Automático.
Enter {0} from {1} to {2}. ||| Introduce {0} de {1} a {2}.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| Cada tecla ou botón do rato da lista activa esta acción. Separa as alternativas con comas.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} Introduce ningunha para borrar.
Replace ||| Substituír
Record ||| Gravar
Record a new binding. ||| Gravar unha nova asignación.
Add key ||| Engadir tecla
Keep the current bindings and record another. ||| Mantén as asignacións actuais e grava outra.
Revert edit ||| Desfacer edición
Restore this binding’s last saved keys. ||| Restaura as últimas teclas gardadas desta asignación.
Unsaved binding discarded. ||| Descartouse a asignación sen gardar.
Press a key or mouse button. Esc cancels. ||| Preme unha tecla ou botón do rato. Esc cancela.
Press input… ||| Preme unha entrada…
HDR10 output ||| Saída HDR10
Load mods ||| Cargar mods
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| Carga todos os DLL da carpeta de mods de Darner na próxima vez que se inicie o xogo. Garda na carpeta só mods de confianza.
Coming soon ||| Vén pronto
Runtime ||| Runtime
Default (the game's saved setting) ||| Predeterminado (o axuste gardado do xogo)
•  Vodka (Inside of Launch page) ||| •  Vodka (dentro da páxina Launch)
•  Larpcity in Larp-CNF ||| •  Larpcity en Larp-CNF
•  Original CNF in Larp-CNF ||| •  CNF orixinal en Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD en Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  A interface cambiarase por completo a unha máis moderna.
•  Larp-dilih and Gimzzy runners will be added. ||| •  Engadiranse os runners Larp-dilih e Gimzzy.
Vodka Save folder ||| Carpeta de partidas de Vodka
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Atopada automaticamente: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. O ID do título é diferente en cada ordenador, así que o lanzador o busca por ti. Aquí non se pode cambiar a carpeta.
Show Runners Name: OFF ||| Mostrar nome dos runners: OFF
xbs_splash.png was not found in the Game Folder. ||| Non se atopou xbs_splash.png na carpeta do xogo.
Vodka (Inside of Launch page) ||| Vodka (dentro da páxina Launch)
Larpcity in Larp-CNF ||| Larpcity en Larp-CNF
Original CNF in Larp-CNF ||| CNF orixinal en Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD en Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| A interface cambiarase por completo a unha máis moderna.
Larp-dilih and Gimzzy runners will be added. ||| Engadiranse os runners Larp-dilih e Gimzzy.
Error fix ||| Corrección de erros
Română ||| Română
Install Experimental ||| Instalar Experimental
The latest commit of the development branch. May be unstable. ||| O último commit da rama de desenvolvemento. Pode ser inestable.
Vodka's data folder (not set) ||| Carpeta de datos de Vodka (sen definir)
{0}: no saves folder found. ||| {0}: non se atopou ningunha carpeta de partidas.
{0} has not changed since the last backup. ||| {0} non cambiou desde a última copia de seguridade.
{0} is being written by the game. The next check tries again. ||| O xogo está escribindo {0}. A próxima comprobación volverá intentalo.
{0}: the saves folder is empty. ||| {0}: a carpeta de partidas está baleira.
Backed up {0}: {1}, {2}. ||| Copia de seguridade de {0}: {1}, {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| Copia de seguridade de {0}: {1}, {2}. A copia máis antiga deixou sitio.
Backed up {0}. ||| Copia de seguridade de {0}.
Backed up {0}. The oldest backup made room. ||| Copia de seguridade de {0}. A copia máis antiga deixou sitio.
{0} is already backed up ({1}). ||| {0} xa ten copia de seguridade ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| Todas as {n0} ranuras están bloqueadas. Desbloquea ou elimina unha copia para liberar espazo.
No saves found yet. ||| Aínda non se atoparon partidas.
{0}: automatic backup failed: {1} ||| {0}: fallou a copia automática: {1}
A backup is running. Try again in a moment. ||| Hai unha copia en curso. Téntao de novo dentro dun momento.
{0} (launcher started): {1} ||| {0} (lanzador iniciado): {1}
{0} (game closed): {1} ||| {0} (xogo pechado): {1}
{0} (turned on): {1} ||| {0} (activado): {1}
{0} (every {n1} min): {2} ||| {0} (cada {n1} min): {2}
Automatic backup ||| Copia automática
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| Busca en todos os runners a mellor partida (a que máis progreso na historia teña, ou a máis nova: ver Mellor partida) e gárdaa nunha das {n0} ranuras de copia. Execútase ao iniciar o lanzador, cada poucos minutos e despois de pechar un xogo. Unha partida sen cambios non se copia dúas veces; cando as ranuras están chenas, a copia máis antiga que non estea bloqueada deixa sitio.
Automatic backup: ON ||| Copia automática: ACTIVADA
Automatic backup: OFF ||| Copia automática: DESACTIVADA
Most progress, then newest ||| Máis progreso, despois a máis nova
Newest, then most progress ||| A máis nova, despois o máis progreso
Only on start and after a game ||| Só ao iniciar e despois dun xogo
Every {n0} minutes ||| Cada {n0} minutos
Best save ||| Mellor partida
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Aínda non se atoparon partidas. Inicia un runner e garda o xogo unha vez, ou engade unha carpeta abaixo.
Best save now: {0} · {1} · {2} · saved {3} ||| Mellor partida agora: {0} · {1} · {2} · gardada {3}
Back up best save now ||| Facer copia da mellor partida agora
Backing up {0}... ||| Facendo copia de {0}...
Open backups folder ||| Abrir carpeta de copias
Last check: {0} ||| Última comprobación: {0}
Add folder ||| Engadir carpeta
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Engade unha carpeta de partidas que o lanzador non coñece, por exemplo unha copia noutra unidade
Saves found ||| Partidas atopadas
No saves folder yet: {0}. ||| Aínda non hai carpeta de partidas: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Un runner crea a súa carpeta de partidas (data\TITLE_ID\saves) a primeira vez que se executa.
Added folder ||| Carpeta engadida
Could not read: {0} ||| Non se puido ler: {0}
No saves folder found in {0} ||| Non se atopou ningunha carpeta de partidas en {0}
No save slots in this folder yet. ||| Aínda non hai ranuras de partida nesta carpeta.
Last: {0} · {n1} save slot ||| Última: {0} · {n1} ranura de partida
Last: {0} · {n1} save slots ||| Última: {0} · {n1} ranuras de partida
untitled ||| sen título
Restore ||| Restaurar
Unlock ||| Desbloquear
Lock ||| Bloquear
Manual ||| Manual
Locked ||| Bloqueada
Put this save back into a runner's saves folder ||| Devolve esta partida á carpeta de partidas dun runner
Locked: this backup is kept when the slots fill up. ||| Bloqueada: esta copia consérvase cando as ranuras se enchen.
Unlocked: this backup can make room for newer ones. ||| Desbloqueada: esta copia pode deixar sitio a outras máis novas.
Let the rotation delete this backup when the slots are full ||| Deixa que a rotación elimine esta copia cando as ranuras se enchan
Keep this backup: the rotation never deletes a locked backup ||| Conserva esta copia: a rotación nunca elimina unha copia bloqueada
Empty slot ||| Ranura baleira
Untitled save ||| Partida sen título
Saved in game {0} · backed up {1} · {2} ||| Gardada no xogo {0} · copia {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| Gardada no xogo {0} · copia {1} · {2} · Antes de restaurar
backed up {0} · {1} ||| copia {0} · {1}
backed up {0} · {1} · Before restore ||| copia {0} · {1} · Antes de restaurar
Delete the backup "{0}" from {1}? This cannot be undone. ||| Eliminar a copia «{0}» de {1}? Esta acción non se pode desfacer.
Deleting... ||| Eliminando...
Deleted the backup from {0}. ||| Copia eliminada de {0}.
Restore this save into {0}? ||| Restaurar esta partida en {0}?
Restoring into {0}... ||| Restaurando en {0}...
Before restore ||| Antes de restaurar
Restored "{0}" into {1}. {2} ||| «{0}» restaurada en {1}. {2}
Restore "{0}" into: ||| Restaurar «{0}» en:
{0}  (where it came from) ||| {0}  (de onde procede)
Added "{0}" to {n1} Steam account(s). ||| Engadida «{0}» a {n1} conta(s) de Steam.
Updated "{0}" in {n1} Steam account(s). ||| Actualizada «{0}» en {n1} conta(s) de Steam.
Set the game first: its folder and game.exe. ||| Define primeiro o xogo: a súa carpeta e game.exe.
Installed: version unknown. ||| Instalada: versión descoñecida.
Installed: version unknown. Up to date. ||| Instalada: versión descoñecida. Está actualizada.
Installed: {0}. Up to date. ||| Instalada: {0}. Está actualizada.
Installed: version unknown. Newer version {0} is out: press Install. ||| Instalada: versión descoñecida. Hai unha versión máis nova, {0}: preme Instalar.
Installed: {0}. Newer version {1} is out: press Install. ||| Instalada: {0}. Hai unha versión máis nova, {1}: preme Instalar.
Not installed. ||| Non instalada.
Not installed. Latest version: {0}. ||| Non instalada. Última versión: {0}.
Could not open truekeys.ini: {0} ||| Non se puido abrir truekeys.ini: {0}
Done. ||| Feito.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| Non se atopou o bindings.ini de VODKA, así que non se puido desactivar o modo de teclado de VODKA. Inicia VODKA unha vez e despois reinstala truekeys.
Could not change VODKA's bindings.ini: {0} ||| Non se puido cambiar o bindings.ini de VODKA: {0}
truekeys-installer.exe did not start. ||| truekeys-installer.exe non se iniciou.
Graphics (settings.ini) ||| Gráficos (settings.ini)
Draw distance ||| Distancia de visión
Crowd density ||| Densidade de xente
Traffic density ||| Densidade de tráfico
Install Kerosene ||| Instalar Kerosene
Could not start the Kerosene script: {0} ||| Non se puido iniciar o script de Kerosene: {0}
Kerosene log ||| Rexistro de Kerosene
Could not start the Kerosene script. ||| Non se puido iniciar o script de Kerosene.
Finished. ||| Rematado.
Downloading the newest Kerosene... ||| Descargando a versión máis nova de Kerosene...
Could not download Kerosene: {0} ||| Non se puido descargar Kerosene: {0}
Running the Kerosene installer... ||| Executando o instalador de Kerosene...
Delete Kerosene ||| Eliminar Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| Eliminar Kerosene de {n0} carpeta(s) de mods?
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Elimínanse Kerosene.asi, ViceHook.dll e o cargador de larp (xinput1_4.dll).
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| Consérvase a carpeta de Kerosene (axustes, marcadores, atrezos).
Removing Kerosene... ||| Eliminando Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| Eliminado(s) {n0} ficheiro(s). Conservouse a carpeta de Kerosene (axustes, marcadores, atrezos).
Could not remove: ||| Non se puido eliminar:
Close the game and try again. ||| Pecha o xogo e téntao de novo.
Removed. ||| Eliminado.
Some files could not be removed. ||| Non se puideron eliminar algúns ficheiros.
Running the Kerosene updater... ||| Executando o actualizador de Kerosene...
Install Menyoo DX12 ||| Instalar Menyoo DX12
1   Trainer (solo mod menu) ||| 1   Trainer (menú de mods para un xogador)
2   Online Co-Op (shared world) ||| 2   Online Co-Op (mundo compartido)
3   Both (Trainer + Online Co-Op) ||| 3   Ambos (Trainer + Online Co-Op)
Install mode ||| Modo de instalación
Could not start the Menyoo installer: {0} ||| Non se puido iniciar o instalador de Menyoo: {0}
Menyoo DX12 log ||| Rexistro de Menyoo DX12
Could not start the installer. ||| Non se puido iniciar o instalador.
Downloading the newest Menyoo DX12... ||| Descargando a versión máis nova de Menyoo DX12...
Could not download Menyoo DX12: {0} ||| Non se puido descargar Menyoo DX12: {0}
Running the Menyoo installer... ||| Executando o instalador de Menyoo...
Update Menyoo DX12 ||| Actualizar Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 non está instalado en ningún runner. Usa primeiro Instalar.
Running the Menyoo updater... ||| Executando o actualizador de Menyoo...
Delete Menyoo DX12 ||| Eliminar Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 non está instalado en ningún runner.
Remove Menyoo DX12 from {0}? ||| Eliminar Menyoo DX12 de {0}?
Running the Menyoo uninstaller... ||| Executando o desinstalador de Menyoo...
Preparing the Menyoo package... ||| Preparando o paquete de Menyoo...
Opening the Co-Op firewall rule... ||| Abrindo a regra de firewall do Co-Op...
Could not read the Custom Radio with Vise Mod release page: {0} ||| Non se puido ler a páxina de lanzamento de Custom Radio with Vise Mod: {0}
Could not open the music folder: {0} ||| Non se puido abrir a carpeta de música: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| Eliminar Custom Radio with Vise Mod de: {0}? A túa música e os teus axustes consérvanse. VISE segue instalado. Pecha primeiro o xogo.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| Non se puido obter o instalador de Custom Radio with Vise Mod para eliminalo: {0}
Remove Custom Radio with Vise Mod ||| Eliminar Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| Executando o desinstalador de Custom Radio with Vise Mod...
Could not read the Custom Radio with Vise Mod releases: {0} ||| Non se puideron ler as versións de Custom Radio with Vise Mod: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| Non se atopou ningunha versión de Custom Radio with Vise Mod con {0}.
Could not download Custom Radio with Vise Mod: {0} ||| Non se puido descargar Custom Radio with Vise Mod: {0}
Running the Custom Radio with Vise Mod installer... ||| Executando o instalador de Custom Radio with Vise Mod...
Could not start the Custom Radio with Vise Mod installer: {0} ||| Non se puido iniciar o instalador de Custom Radio with Vise Mod: {0}
Custom Radio with Vise Mod log ||| Rexistro de Custom Radio with Vise Mod
Not installed. Click Install. ||| Non instalada. Preme Instalar.
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| Instalada: {0}. Descarga primeiro o Direct3D Agility SDK en Runtime; Jugar segue desactivado ata entón.
Installed: {0}. Set the Game Executable in Settings. ||| Instalada: {0}. Define o executable do xogo en Axustes.
unknown ||| descoñecida
No stable release was found. ||| Non se atopou ningunha versión estable.
No version was picked. ||| Non se escolleu ningunha versión.
Select MiniXS version ||| Selecciona a versión de MiniXS
Up to date: {0} is the newest stable release. ||| Actualizada: {0} é a versión estable máis nova.
Up to date: {0} is the newest release, pre-releases included. ||| Actualizada: {0} é a versión máis nova, incluídas as versións preliminares.
New stable release: {0} -> {1}. Use Install to update. ||| Nova versión estable: {0} -> {1}. Usa Instalar para actualizar.
New release: {0} -> {1}. Use Install to update. ||| Nova versión: {0} -> {1}. Usa Instalar para actualizar.
Wait until MiniXS has finished. ||| Agarda a que MiniXS remate.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| Escolle a carpeta para MiniXS (dentro dela créase unha carpeta minixs)
Could not move the MiniXS folder: {0} ||| Non se puido mover a carpeta de MiniXS: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| O código fonte de Vodka non está descargado. Escolle primeiro Instalar versión estable no menú Fonte de instalación de Vodka.
Download all ||| Descargar todo
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| Crea o perfil de controlador NVIDIA «Larp (heap de shaders)». Execútao unha vez desde unha consola de administrador.
NV-Profile did not start: {0} ||| NV-Profile non se iniciou: {0}
MiniXS runtime ||| Runtime de MiniXS
Could not read the SumoNoir Achievements release page: {0} ||| Non se puido ler a páxina de lanzamentos de SumoNoir Achievements: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| Eliminar Achievements.dll de: {0}? Os outros mods non se tocan. O teu progreso e os teus axustes consérvanse.
Could not read the SumoNoir Achievements releases: {0} ||| Non se puideron ler as versións de SumoNoir Achievements: {0}
Could not install SumoNoir Achievements: {0} ||| Non se puido instalar SumoNoir Achievements: {0}
Save Backup ||| Copia de seguridade de partidas
Resolution and the game's graphics settings. ||| Resolución e opcións gráficas do xogo.
Install Release ▾ ||| Instalar versión ▾
Choose a release ||| Escolle unha versión
Vodka - Nvidia Only ||| Vodka - Só Nvidia
Only for Nvidia ||| Só para Nvidia
Experimental: Native PC renderer ||| Experimental: renderizador nativo de PC
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| Require Vodka Continued 1.1.2 ou posterior. HDR, Ray Reconstruction, FSR, XeSS e os mods aínda non funcionan con el, e falla nalgunhas tarxetas. Faise unha copia das túas partidas antes de inicialo.
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| Menú de Trainer e Online Co-Op para runners de DirectX 12. Instalar pregunta para que runner é.
Custom Radio with Vise Mod ||| Custom Radio with Vise Mod
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| Engade a túa propia emisora á roda de radio: música local, YouTube, Plex ou Spotify. Instalar executa o instalador do autor para cada runner escollido (VISE instálase tamén se falta). Eliminar conserva a túa música, os teus axustes e VISE.
Downloads the newest Achievements.dll. ||| Descarga o Achievements.dll máis novo.
Find my game ||| Atopar o meu xogo
Show game name in Steam: OFF ||| Mostrar nome do xogo en Steam: OFF
Show game name in Steam: ON ||| Mostrar nome do xogo en Steam: ON
Game name shown in Steam ||| Nome do xogo mostrado en Steam
Add your runner to steam ||| Engade o teu runner a Steam
Failed to delete Darner cache: ||| Non se puido eliminar a caché de Darner:
Failed to delete pipeline cache: ||| Non se puido eliminar a caché de pipeline:
Re-Save brings back the saves from before Install for: ||| Re-Gardar devolve as partidas de antes de Instalar para:
This deletes darner.exe and the whole folder ||| Isto elimina darner.exe e toda a carpeta
This deletes victory.exe and the whole folder ||| Isto elimina victory.exe e toda a carpeta
Back up saves ||| Facer copia das partidas
Keyboard controls ||| Controis de teclado
Runner folder ||| Carpeta do runner
Saves folder ||| Carpeta de partidas
Stop game ||| Deter o xogo
Use the rest of the launcher ||| Usar o resto do lanzador
Game running ||| Xogo en execución
Live log ||| Rexistro en directo
While you play ||| Mentres xogas
Type here to answer a question from the runner, then press Enter. ||| Escribe aquí para responder a unha pregunta do runner e preme Intro.
Stopping… ||| Deténdose…
Return to game screen ||| Volver á pantalla do xogo
The game is not waiting for any input. ||| O xogo non está esperando ningunha entrada.
Total play time ||| Tempo total de xogo
That folder does not exist yet. ||| Esa carpeta aínda non existe.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| Consello: dentro do xogo, preme F1 para o menú propio do xogo. Os axustes cambiados aquí aplícanse na próxima vez que se inicie o xogo.
Stop the running game before starting another one. ||| Deten o xogo en execución antes de iniciar outro.
This game was already running, so its live log and input are not available here. ||| Este xogo xa estaba en execución, así que o seu rexistro en directo e a súa entrada non están dispoñibles aquí.
Could not stop the game. Close it from the game itself or Task Manager. ||| Non se puido deter o xogo. Pécha o desde o propio xogo ou desde o Administrador de tarefas.
Back up your progress, install saves and open the save folders. ||| Fai copia do teu progreso, instala as partidas e abre as carpetas de partidas.
Trainers, menus and add-ons for your runners. ||| Trainers, menús e complementos para os teus runners.
Trainer ||| Trainer
About ||| Acerca de
Trainer and co-op menu ||| Menú de Trainer e co-op
Radio ||| Radio
Gameplay ||| Xogabilidade
The version you have, and when the launcher looks for a new one. ||| A versión que tes e cando o lanzador busca unha nova.
Where your copy of the game is. Every runner reads it from here. ||| Onde está a túa copia do xogo. Todos os runners lela desde aquí.
Your own runners, their addresses and their launch options. ||| Os teus propios runners, os seus enderezos e as súas opcións de lanzamento.
What the launcher keeps on this PC, and how to free space. ||| O que o lanzador garda neste PC e como liberar espazo.
Add the launcher to your Steam library. ||| Engade o lanzador á túa biblioteca de Steam.
Language, size and how the launcher behaves. ||| Idioma, tamaño e comportamento do lanzador.
Now playing ||| Reproducindo agora
Back to launcher ||| Volver ao lanzador
This session ||| Esta sesión
Started ||| Iniciada
Last save backup ||| Última copia de partidas
Shortcuts ||| Atallos
Session details ||| Detalles da sesión
Play time by runner ||| Tempo de xogo por runner
Open game screen ||| Abrir pantalla do xogo
Play is locked until this game is closed. ||| O xogo está bloqueado ata que se pecha este xogo.
Version ||| Versión
None yet ||| Ningunha aínda
Backup history ||| Historial de copias
No backups yet ||| Aínda non hai copias
The first one appears here after a runner has saved the game. ||| A primeira aparece aquí despois de que un runner garde o xogo.
Best save now ||| Mellor partida agora
Copy path ||| Copiar ruta
Copied ||| Copiado
Installed: release {0} ||| Instalada: versión {0}
Keeps your best save in {0} backup slots. ||| Garda a túa mellor partida en {0} ranuras de copia.
{0} of {1} ||| {0} de {1}
Check ||| Comprobar
Back up ||| Facer copia
Modmee Character Editor ||| Editor de personaxes de Modmee
Character editor ||| Editor de personaxes
Downloads the newest release. ||| Descarga a versión máis nova.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Só funciona co mod VISE. Se VISE non está instalado, non funcionará.
Edit your character in the game. Install asks which runner it is for. ||| Edita o teu personaxe no xogo. Instalar pregunta para que runner é.
Latest release: {0} ||| Última versión: {0}
Could not read latest version. ||| Non se puido ler a última versión.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Instalada: versión {0} ({1}). Actualiza a unha versión máis nova ou escolle outra.
Continue ||| Continuar
Which runner is Modmee Character Editor for? ||| Para que runner é o editor de personaxes de Modmee?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Pode que non funcione con todos os runners. Coñecido que funciona en Vodka, Larpcity e Original Larp.
Fetching latest release... ||| Buscando a última versión...
No zip asset found in latest release. ||| Non se atopou ningún ficheiro zip na última versión.
Fetching releases... ||| Buscando versións...
No releases found. ||| Non se atoparon versións.
Installing... ||| Instalando...
Ultimate Edition and Vice City Pack added in your game. ||| Engadidas Ultimate Edition e Vice City Pack ao teu xogo.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Engade os ids de tenda de Ultimate Edition e Vice City Pack ás opcións de lanzamento de Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Desactivado mentres VarIable Weather Everywhere está instalado para Vodka (páxina de Mods).
Skip intro ||| Saltar a introdución
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| A imaxe do xogo aparecerá aquí despois da configuración de Quick Play.
Runner default ||| Predeterminado do runner
F10 streaming budget (MB) ||| Orzamento de streaming de F10 (MB)
ready ||| listo
Downloading... ||| Descargando...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Escolle unha versión. Descárgase a súa compilación e compílase. Inclúense as versións preliminares.
Install Source ▾ ||| Fonte de instalación ▾
Update Source ▾ ||| Fonte de actualización ▾
Gimzzy - Based from Larp ||| Gimzzy - Baseado en Larp
Resolution the game starts with ||| Resolución coa que inicia o xogo
Truekeys-Only for ||| Só Truekeys para
Update Release ▾ ||| Actualizar versión ▾
(pre-release) ||| (versión preliminar)
New release available ||| Hai unha nova versión dispoñible
Move folder… ||| Mover carpeta…
Move… ||| Mover…
Open saves folder ||| Abrir carpeta de partidas
Use the launcher's own folder ||| Usar a carpeta propia do lanzador
Open saves and mods folder ||| Abrir carpeta de partidas e mods
Use another saves folder… ||| Usar outra carpeta de partidas…
Move saves, cache and mods… ||| Mover partidas, caché e mods…
Reset saves folder ||| Restablecer carpeta de partidas
Using your copy ||| Usando a túa copia
Your copy is no longer there ||| A túa copia xa non está
Installed in ||| Instalado en
Source downloaded, not built ||| Código fonte descargado, non compilado
Already have it? ||| Xa o tes?
Use the copy on your PC instead of downloading it again. ||| Usa a copia do teu PC en vez de descargala de novo.
Find it for me ||| Buscala por min
Open ||| Abrir
Manage ||| Xestionar
Use a different copy… ||| Usar outra copia…
Search this PC… ||| Buscar neste PC…
Stop using this copy ||| Deixar de usar esta copia
Searching your drives… ||| Buscando nas túas unidades...
In use ||| En uso
Use this ||| Usar esta
Searching ||| Buscando
Best ||| Mellor
Take this folder off the list. Nothing is deleted. ||| Quita esta carpeta da lista. Non se elimina nada.
Choose a saves folder, a runner's data folder, or the runner folder ||| Escolle unha carpeta de partidas, a carpeta de datos dun runner ou a carpeta do runner
Open release page ||| Abrir páxina de lanzamento
Available ||| Dispoñible
All ||| Todos
Security ||| Seguridade
Improved ||| Mellorado
Changed ||| Cambiado
Refactored ||| Refactorizado
Fixed ||| Corrixido
Removed ||| Eliminado
This page is outside the launcher and opens in your web browser: ||| Esta páxina está fóra do lanzador e ábrese no teu navegador web:
Open it? ||| Abrir?
Open in browser ||| Abrir no navegador
Unverified download ||| Descarga non verificada
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Ese .exe é un programa de 32 bits, non o xogo. En Axustes, selecciona game_scarlett_master.exe dentro da carpeta do xogo.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Game Exe é o lanzador ou un runner, non o xogo. En Axustes, selecciona o .exe propio do xogo (normalmente game_scarlett_master.exe).
The runner does not recognise this game file ||| O runner non recoñece este ficheiro do xogo
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| En Axustes, define Game Exe como game_scarlett_master.exe da túa propia copia do xogo. Un exe parcheado ou modificado, outra versión do xogo ou o exe do propio lanzador non funcionarán. Se é o ficheiro correcto, actualiza a fonte do runner e compílao de novo.
The game ran on the wrong graphics card or out of video memory ||| O xogo executouse na tarxeta gráfica incorrecta ou sen memoria de vídeo
Replacement shaders are missing ||| Faltan os shaders de substitución
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| Os ficheiros do runner están incompletos. Instálao de novo, ou compílao de novo, e mantén a carpeta de shader-replace xunto ao seu exe.
This graphics card or driver is not supported ||| Esta tarxeta gráfica ou controlador non é compatible
The Direct3D runtime is too old ||| O runtime de Direct3D é demasiado antigo
The graphics driver reset (device removed) ||| O controlador gráfico reiniciouse (dispositivo eliminado)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: aumenta o heap de shaders do controlador (Vodka: Runtime, despois perfil NVIDIA; LarpCity: Game Settings, Shader Heap). Usa Series S en tarxetas de 12 GB ou menos, actualiza o controlador gráfico e elimina os overclocks e undervolts.
The AMD graphics driver crashed ||| O controlador gráfico AMD fallou
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| Actualiza o controlador AMD e o runner, despois elimina a caché de shaders do runner (Axustes, Almacenamento) e inicia de novo.
The game crashed (access violation) ||| O xogo fallou (violación de acceso)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Actualiza o runner, desactiva os mods, elimina os overclocks da CPU e da tarxeta gráfica e proba Series S. Se segue pasando, envía o crashes.log do runner ao proxecto do runner.
This processor is missing an instruction the runner uses ||| Este procesador non ten unha instrución que usa o runner
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| A CPU necesita AVX2. Se compilaches o runner ti mesmo, borra calquera axuste RUSTFLAGS target-cpu=native e compílao de novo.
Installed {0} to {1}. ||| Instalado {0} en {1}.
Removed from {0}. ||| Eliminado de {0}.
No {0} in {1}. ||| Non hai {0} en {1}.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| Eliminar VarIable Weather Everywhere de {0}? Os seus axustes VarIableWeather.ini tamén se eliminan.
New Setup: {0} ||| Nova configuración: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Runner: {0}. Comproba Actualizar e despois Jugar Series S ou Series X.
Install latest release ({0}) ||| Instalar a última versión ({0})
Reinstall latest release ({0}) ||| Reinstalar a última versión ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| A versión {0} está instalada, pero Launch Game inicia a compilación desde o código fonte. Instala unha versión para usala de novo.
Choose a {0} release to download: ||| Escolle unha versión de {0} para descargar:
{n0} of {n1} ||| {n0} de {n1}
{n0} of {n1} components ||| {n0} de {n1} compoñentes
Use Pre-Settings ||| Usar Pre-Settings
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| Define os ficheiros de runtime, Ultimate Edition, as opcións de lanzamento e os axustes do xogo para unha tarxeta AMD ou NVIDIA.
The newest release whose tag starts with v. ||| A versión máis nova cuxa etiqueta empeza por v.
Pick any release whose tag starts with v, from the list. ||| Escolle da lista calquera versión cuxa etiqueta empece por v.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| O menú F10 do xogo: imaxe, escalado, latencia, trazado de raios e o resto.
Hide this notice ||| Ocultar este aviso
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| Atopada automaticamente: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. A carpeta non se pode cambiar aquí.
Larp More Better Save folder ||| Carpeta de partidas de Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| Instala worldsmith.dll nos runners que escollas: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp e Larp-AMD. CNF orixinal non está incluído. Nota: para Vodka e Vodka-RDNA, o mod só se carga cando se inicia desde AmericasLauncher.
Trading mod ||| Mod de comercio
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| Esta sección Acerca de explica o que é Leonida Exchange e para que serve cada botón. É un mod de comercio para o xogo: Instalar engádeo ao runner que escollas, Actualizar move as copias instaladas á versión máis nova, e Eliminar volve quitalo. GitHub abre a páxina do proxecto, co seu código fonte, notas de lanzamento e informes de erros, para que poidas ler que cambia o mod antes de instalalo.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Instala Leonida Exchange 1.1.0 (VISE 0.6.0) no runner que escollas. Necesita a compilación 1.0.2.1 do xogo. A lista de compatibilidade do autor non inclúe VIctory - Bogdy, así que alí non está probado. Pecha o xogo antes de instalar ou eliminar.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Eliminar só quita os ficheiros que instalou o lanzador e restaura os ficheiros que substituíu. As túas partidas e LeonidaExchange.history consérvanse.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys non funciona en algunhas misións e pode impedir que as completes. Os creadores de mods están traballando niso.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo pode activar un aviso de virus por falso positivo. Se non o podes descargar, proba outro mod. Os creadores de mods están traballando niso.
Add a mod: a zip, a .dll or a .asi ||| Engadir un mod: un zip, un .dll ou un .asi
VIctory - Bogdy Mods Folder ||| Carpeta de mods de VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| Un zip conserva a súa propia estrutura: unha carpeta mods que haxa dentro vai aquí, o resto vai xunto a victory-amd.exe. Un .dll vai aquí, un .asi vai xunto ao xogo. Un mod nunca escribe na carpeta data.
Launcher settings ||| Axustes do lanzador
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| A versión que tes, cando o lanzador busca unha nova, onde está o xogo e as opcións de lanzamento de cada runner.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| Cando está activado, o lanzador ábrese a pantalla completa cada vez que se inicia. Desactívao para abrilo nunha xanela normal.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (nun mando, mantén
, then press ||| , despois preme
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . Instalar pregunta en que runners o queres colocar. Só se poden escoller os runners xa instalados. O instalador é o Install-VISE.cmd propio de VISE, da versión máis nova de VISE, e conserva o teu vise.ini e os teus axustes.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; se F7 entra en conflito con outro mod, cambia open_key en menyooStuff\menyooConfig.ini.
Americas Launcher ||| Americas Launcher
Build commit ||| Commit da compilación
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| Editor de personaxes: cambia o aspecto do teu personaxe no xogo, como corpo, cara e atrezo. Instalar pregunta para que runner é. Abre o editor no xogo con
Checks whether a newer release is available. ||| Comproba se hai unha versión máis nova dispoñible.
Console ||| consola
Copy ||| Copiar
D-pad Right ||| Cruceta dereita
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Eliminar quita os ficheiros de VISE dos runners. Os mods que usan VISE (Custom Radio, Leonida Exchange, Ober Driver, mods de Portwatch) deixan de funcionar ata que se instale VISE de novo.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| Non o uses xunto con outro mod de teclado e rato (por exemplo Truekeys). Cambian os mesmos controis e chocan.
Download the runtime files next to the game exe. ||| Descarga os ficheiros de runtime xunto ao executable do xogo.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| Para Darner, activa os mods cando o pida a instalación. Tamén podes cambiar Cargar mods en Axustes do xogo → Outros axustes → Ferramentas.
Français ||| Français
Galego ||| Galego
Game Extension ||| Extensión do xogo
PC Specific and Fixes ||| Específicos de PC e correccións
Game folder ||| Cartafol do xogo
Game settings ||| Axustes do xogo
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| Navegación GPS no xogo e zoom do minimapa
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene é un mod de xogabilidade que engade ao xogo un menú de ferramentas para os runners compatibles. Instalar pregunta para que runner é, e Actualizar move as copias instaladas á versión máis nova. Abre o seu menú no xogo con
Keybind settings ||| Asignación de teclas
LMB ||| LMB
Larp Based ||| Baseado en Larp
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| Carpeta de mods de Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| Inicia con Series S ou Series X, obtén os ficheiros de runtime, instala ou actualiza.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange é un mod de comercio para o xogo. Instalar engádeo ao runner que escollas, Actualizar move as copias instaladas á versión máis nova, e Eliminar volve quitalo. GitHub abre a páxina do proxecto, co seu código fonte, notas de lanzamento e informes de erros.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| Mods para VIctory e os runners de larp
Native keyboard and mouse ||| Teclado e rato nativos
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| Teclado e rato nativos para o xogo. As teclas e os botóns do rato van ás accións propias do xogo, así que cada acción pode ter a súa propia tecla, as indicacións en pantalla mostran esa tecla e o rato move a cámara 1:1. Tamén: dirixir co rato nos vehículos, un teléfono táctil no que tocas co rato e minixogos con rato, como o gimnasio, a billarda e a pesca.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver é un script de VISE. Primeiro hai que instalar Vise Mod no runner.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver é un traballo de transporte de pasaxeiros no teléfono. Inicia un quendo na súa app Ober Driver, acepta ou rexeita ofertas de viaxe cun punto de recollida e un destino, e conduce en case calquera vehículo. As pasaxeiras e os pasaxeiros esperan fóra ou saen pola porta, atopan o teu coche e reaccionan á forma en que conduces. Os pagos e as propinas van á túa conta BuckMe ou en efectivo, e as estatísticas gárdanse por partida. Instalar copia os scripts en cada runner escollido. Comprobar actualizacións compara coa versión máis nova, e Eliminar quita só os ficheiros de Ober Driver.
Open settings ||| Abrir a configuración
Open the Larp More Better GitHub page in your browser. ||| Abrir a páxina de GitHub de Larp More Better no navegador.
Other Runners ||| Outros runners
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart engade unha tenda ao modo historia de VODKA. A súa app de teléfono vende coches, casas, negocios, barcos e mobles do catálogo de Pandakea. Abre o teléfono no xogo para mirar e comprar. Funciona sen conexión, só no modo historia. Instalar copia o mod en Vodka. A primeira instalación descarga o paquete completo; as seguintes instalacións e actualizacións descargan só o DLL.
Phone Apps ||| Aplicacións do teléfono
Pick a release from the list. ||| Escolle unha versión da lista.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| Premer
Remove JF PC Native Controls ||| Quitar JF PC Native Controls
Remove Ober Driver from the runners ||| Quitar Ober Driver dos runners
Remove VISE from the runners ||| Quitar VISE dos runners
Remove the ViceX files (only the ones ViceX added) ||| Quitar os ficheiros de ViceX (só os que engadiu ViceX)
Remove x3GPS.dll (only the copy the launcher made) ||| Quitar x3GPS.dll (só a copia que fixo o lanzador)
Ride-hailing job ||| Traballo de transporte de pasaxeiros
Runner ||| EXECUTOR
Shop mod ||| Mod de tenda
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| As opcións gráficas do xogo (resolución, taxa de fotogramas, escalador e máis).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| A carpeta de mods de Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Móstrase cando Larp More Better está instalado. Aquí non se pode cambiar a carpeta.
The newest release. ||| A versión máis nova.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| Menú de Trainer e Online Co-Op para runners de DirectX 12. Engade vehículos e personaxes, cambia opcións do xogador e do mundo, e xoga en liña en sesións co-op. Instalar pregunta para que runner é. Ábreo no xogo con
Trainer menu and script loader ||| Menú de Trainer e cargador de scripts
Trainers ||| Trainers
Update now ||| Actualizar agora
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| Versión: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX é un trainer gratuíto do modo historia de GTA VI: 438 opcións en 12 idiomas, sen telemetría. Preme
in the game to open the menu. ||| no xogo para abrir o menú.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod é o extensor de scripts no que corren o menú de trainer, os scripts Luau e moitos mods. Abre o menú de trainer no xogo con
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI engade un menú de trainer que abres dentro do xogo, con opcións que activas mentres xogas. Instalar descarga worldsmith.dll e copíao en cada runner escollido. Só se ofrecen os runners instalados. Reinicia o xogo e despois preme
for Darner, and ||| para Darner, e
for ReVIctory. ||| para ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| para Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy e CNF orixinal,
opens and closes its menu. Works on game build 1.0.2.1 only. ||| abre e pecha o seu menú. Funciona só coa compilación 1.0.2.1 do xogo.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| mentres xogas para abrir o menú de teclas. Fai clic nunha tecla e despois preme a nova. Asignación de teclas abre native-bindings.ini, onde se gardan as teclas.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS mellora o GPS do xogo. A súa ruta toma estradas sensatas, incluídas as de sentido contrario, e dirixe ao lado correcto do marcador. Planifica pola distancia máis curta en vez da máis rápida, e permíteche axustar o zoom do minimapa. Tecla:
Add JF PC Native Controls to which runner? ||| A que runner engado JF PC Native Controls?
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| Engade os ids de tenda de Ultimate Edition e Vice City Pack ás opcións de lanzamento (
Auto Save cannot replace a shared saves folder. ||| Auto Save non pode substituír unha carpeta de partidas compartida.
Automatic backup: ||| Copia automática:
CNF-Larp was copied to ||| CNF-Larp copiouse en
Check failed: ||| Comprobación fallida:
Check the Custom Runner URL and source folder ||| Comproba o URL do runner personalizado e a carpeta de orixe
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| Comproba a versión máis nova de VIctory - Bogdy fronte á instalada. Non se descarga nada.
Choose a VIctory - Bogdy mod ||| Escolle un mod de VIctory - Bogdy
Choose a VIctory - Bogdy release to install: ||| Escolle unha versión de VIctory - Bogdy para instalar:
Choose a release to install. ||| Escolle unha versión para instalar.
Choose a release: ||| Escolle unha versión:
Choose the saves folder ||| Escolle a carpeta de partidas
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| Escolle a túa tarxeta gráfica. Os ficheiros de runtime, as opcións de lanzamento e os axustes do xogo configúranse para ela.
Close any running game and wait for save or folder operations to finish before restoring. ||| Pecha calquera xogo en execución e agarda a que rematen as operacións de partidas ou carpetas antes de restaurar.
Close any running game and wait for save or folder operations to finish first. ||| Pecha calquera xogo en execución e agarda a que rematen primeiro as operacións de partidas ou carpetas.
Close the game first, then install JF PC Native Controls. ||| Pecha primeiro o xogo e despois instala JF PC Native Controls.
Close the game first, then install PandaMart. ||| Pecha primeiro o xogo e despois instala PandaMart.
Close the game first, then remove JF PC Native Controls. ||| Pecha primeiro o xogo e despois quita JF PC Native Controls.
Close the game first, then remove PandaMart. ||| Pecha primeiro o xogo e despois quita PandaMart.
Cool Start failed: ||| Cool Start fallou:
Could not check for updates. See the log. ||| Non se puido comprobar as actualizacións. Consulta o rexistro.
Could not check the release page: ||| Non se puido comprobar a páxina de lanzamento:
Could not delete darner.exe: ||| Non se puido eliminar darner.exe:
Could not delete everything about ReVIctory: ||| Non se puido eliminar todo sobre ReVIctory:
Could not delete everything about darner: ||| Non se puido eliminar todo sobre darner:
Could not delete everything: ||| Non se puido eliminar todo:
Could not delete victory.exe: ||| Non se puido eliminar victory.exe:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Non se puido determinar a carpeta de datos de Vodka. Comproba LARP_DATA_DIR nas Opcións de lanzamento.
Could not download Custom Radio with Vise Mod: ||| Non se puido descargar Custom Radio with Vise Mod:
Could not download Kerosene: ||| Non se puido descargar Kerosene:
Could not download Menyoo DX12: ||| Non se puido descargar Menyoo DX12:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Non se atopou a carpeta de datos de Vodka. Comproba LARP_DATA_DIR nas Opcións de lanzamento.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| Non se puido obter o instalador de Custom Radio with Vise Mod para eliminalo:
Could not install SumoNoir Achievements: ||| Non se puido instalar SumoNoir Achievements:
Could not install World Smith Trainer VI: ||| Non se puido instalar World Smith Trainer VI:
Could not load the other releases from the release page: ||| Non se puideron cargar as outras versións desde a páxina de lanzamentos:
Could not load the saves list: ||| Non se puido cargar a lista de partidas:
Could not move CNF-Larp: ||| Non se puido mover CNF-Larp:
Could not move everything: ||| Non se puido mover todo:
Could not move the MiniXS folder: ||| Non se puido mover a carpeta de MiniXS:
Could not move the Vodka folder: ||| Non se puido mover a carpeta de Vodka:
Could not move the file: ||| Non se puido mover o ficheiro:
Could not open browser: ||| Non se puido abrir o navegador:
Could not open native-bindings.ini: ||| Non se puido abrir native-bindings.ini:
Could not open the file: ||| Non se puido abrir o ficheiro:
Could not open the folder: ||| Non se puido abrir a carpeta:
Could not open the music folder: ||| Non se puido abrir a carpeta de música:
Could not open truekeys.ini: ||| Non se puido abrir truekeys.ini:
Could not read local saves: ||| Non se puideron ler as partidas locais:
Could not read settings: ||| Non se puideron ler os axustes:
Could not read the Custom Radio with Vise Mod release page: ||| Non se puido ler a páxina de lanzamento de Custom Radio with Vise Mod:
Could not read the Custom Radio with Vise Mod releases: ||| Non se puideron ler as versións de Custom Radio with Vise Mod:
Could not read the Ober Driver release page: ||| Non se puido ler a páxina de lanzamentos de Ober Driver:
Could not read the SumoNoir Achievements release page: ||| Non se puido ler a páxina de lanzamento de SumoNoir Achievements:
Could not read the SumoNoir Achievements releases: ||| Non se puideron ler as versións de SumoNoir Achievements:
Could not read the VISE release page: ||| Non se puido ler a páxina de lanzamento de VISE:
Could not read the World Smith Trainer VI release page: ||| Non se puido ler a páxina de lanzamento de World Smith Trainer VI:
Could not read the World Smith Trainer VI releases: ||| Non se puideron ler as versións de World Smith Trainer VI:
Could not rename the folder to CNF-Larp: ||| Non se puido cambiar o nome da carpeta a CNF-Larp:
Could not start darner.exe: ||| Non se puido iniciar darner.exe:
Could not start the Custom Radio with Vise Mod installer: ||| Non se puido iniciar o instalador de Custom Radio with Vise Mod:
Could not start the Kerosene script: ||| Non se puido iniciar o script de Kerosene:
Could not start the Menyoo installer: ||| Non se puido iniciar o instalador de Menyoo:
Delete Achievements.dll from: ||| Eliminar Achievements.dll de:
Delete everything in the mods folder of ||| Eliminar todo o contido da carpeta de mods de
Delete failed: ||| Eliminación fallida:
Delete worldsmith.dll from: ||| Eliminar worldsmith.dll de:
Download ||| Descargar
Download the newest Stable or Experimental source and build it. ||| Descarga o código fonte Stable ou Experimental máis novo e compílao.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| Descarga os ficheiros de runtime para Larp More Better. «Descargar todo» pon cada ficheiro na súa carpeta bin, xunto a larp.exe.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| Descarga a versión máis nova de VIctory - Bogdy e descomprímea en
ERROR: ||| ERRO:
Failed to delete FoxHound: ||| Non se puido eliminar FoxHound:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| Só a primeira execución: Vodka-RDNA compila shaders na túa tarxeta AMD. Pode tardar uns 10 a 25 minutos, e as cargas son lentas, así que non o pechen.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub non deu un resumo SHA-256 para esta descarga de PandaMart, así que non se pode verificar. Instalala igualmente?
Input: ||| Entrada:
Install " ||| Instalar "
Install Larp More Better first. ||| Instala primeiro Larp More Better.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| Instala VISE nos runners que escolles. Os runners sen instalar non se poden escoller.
Install VIctory - Bogdy first (Install / Update). ||| Instala primeiro VIctory - Bogdy (Instalar / Actualizar).
Install ViceX ||| Instalar ViceX
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| Instala primeiro Vodka. PandaMart vai á carpeta de mods xunto a vodka.exe.
Install cancelled because a game, backup, or folder operation started while downloading. ||| Instalación cancelada porque durante a descarga comezou un xogo, unha copia de seguridade ou unha operación de carpetas.
Install cancelled. ||| Instalación cancelada.
Install did not finish. Check the log. ||| A instalación non rematou. Consulta o rexistro.
Install failed: ||| Instalación fallida:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| Instala o script de Ober Driver nos runners que escolles. Os runners sen VISE 0.9.0 ou posterior non se poden escoller.
Install x3GPS ||| Instalar x3GPS
Installed (manual install). ||| Instalado (instalación manual).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| Leonida Exchange non se pode instalar:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| Pode que non funcione con todos os runners. Coñecido que funciona en Vodka, Larpcity, Larp More Better e Original Larp.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile non se iniciou:
NVIDIA driver profile ||| Perfil de controlador NVIDIA
NVIDIA profile command timed out. ||| O comando do perfil NVIDIA superou o tempo de espera.
NVIDIA profile query timed out. ||| A consulta do perfil NVIDIA superou o tempo de espera.
NVIDIA profile… ||| Perfil NVIDIA…
NVIDIA shader heap unavailable. ||| Heap de shaders NVIDIA non dispoñible.
New Setup: MiniXS ||| Nova configuración: MiniXS
No Custom Radio with Vise Mod release with ||| Non hai ningunha versión de Custom Radio with Vise Mod con
No ViceX release with a vX.Y.Z tag was found. ||| Non se atopou ningunha versión de ViceX con etiqueta vX.Y.Z.
No release with a zip was found on the release page. ||| Non se atopou ningunha versión con zip na páxina de lanzamento.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| Ningún runner ten instalado VISE 0.9.0 ou posterior. Instala primeiro VISE (tarxeta Vise Mod).
No saves folder yet: ||| Aínda non hai carpeta de partidas:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| Aínda non hai ningún runner compatible instalado. Instala primeiro Vodka, Vodka-RDNA, Larpcity, Larp More Better ou VIctory - Bogdy.
No supported runner was found on this computer. ||| Non se atopou ningún runner compatible neste ordenador.
No verified saves folder is available for the selected runners. ||| Non hai ningunha carpeta de partidas verificada dispoñible para os runners seleccionados.
No x3GPS release with a vX.Y.Z tag was found. ||| Non se atopou ningunha versión de x3GPS con etiqueta vX.Y.Z.
Not saved: ||| Non gardado:
Other mods in these runners still use VISE: ||| Outros mods destes runners aínda usan VISE:
Output: ||| Saída:
Pre-Settings did not finish: ||| Pre-Settings non rematou:
PresentMon ||| PresentMon
Re-Save failed: ||| Re-Gardar fallou:
Re-Saved: ||| Re-Gardado:
Remove Leonida Exchange from: ||| Quitar Leonida Exchange de:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| Quitar PandaMart da carpeta de mods de VODKA? Elimínanse o seu DLL e o catálogo. pandamart.ini (os teus axustes) e as túas partidas consérvanse.
Removed the ViceX files. ||| Os ficheiros de ViceX quitáronse.
Removed x3GPS. ||| x3GPS quitado.
Restore " ||| Restaurar "
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| Seleccionar
Select Modmee Version ||| Selecciona a versión de Modmee
Select Version - VIctory - Bogdy ||| Selecciona a versión - VIctory - Bogdy
Select version ||| Escoller versión
Set your Game Folder in the launcher settings first. ||| Define primeiro a carpeta do xogo nos axustes do lanzador.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| Configurando Pre-Settings. Aplicando o perfil NVIDIA…
Setting up Pre-Settings. Downloading: ||| Configurando Pre-Settings. Descargando:
Setting up Pre-Settings. Writing launch options… ||| Configurando Pre-Settings. Escribindo as opcións de lanzamento…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| Configuración completa. Inicia o xogo unha vez: os seus axustes gráficos escríbense en canto o xogo crea o seu ficheiro de axustes.
Setup complete. You can start the game now. ||| Configuración completa. Xa podes iniciar o xogo.
Shader Replace ||| Substitución de shaders
Skipped ||| Omitido
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| Algo segue en execución para este runner. Agarda a que remate ou detén o xogo na súa páxina.
That runner no longer has a saves folder. ||| Ese runner xa non ten carpeta de partidas.
The Vodka folder was moved to: ||| A carpeta de Vodka moveuse a:
The game's settings file is not there yet. Run Configure and start the game once. ||| Aínda non existe o ficheiro de axustes do xogo. Executa Configurar e inicia o xogo unha vez.
The previous shared saves were kept at ||| As partidas compartidas anteriores conserváronse en
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| A descarga do runtime non rematou. Non se cambiou nada máis. Consulta o rexistro e téntao de novo.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| As mesmas opcións que o menú F10 do xogo. Os cambios gárdanse ao momento; o xogo léos ao iniciarse.
The save folder is gone. Start the game once, then press Refresh. ||| A carpeta de partidas desapareceu. Inicia o xogo unha vez e despois preme Actualizar.
The settings file could not be read: ||| Non se puido ler o ficheiro de axustes:
The update is ready. It installs when the running install or game has finished. ||| A actualización está lista. Instálase cando rematen a instalación ou o xogo en execución.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de JF PC Native Controls non ten lista SHA-256, así que a súa descarga non se pode verificar. Instalala igualmente?
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| Usar Pre-Settings -
Use Pre-Settings for AMD ||| Usar Pre-Settings para AMD
Use Pre-Settings for Nvidia ||| Usar Pre-Settings para Nvidia
VISE was not removed, because its installer could not be downloaded: ||| VISE non se eliminou, porque o seu instalador non se puido descargar:
ViceX is not installed for any runner. ||| ViceX non está instalado en ningún runner.
Vodka now uses ||| Vodka usa agora
Wait until LMB has finished. ||| Agarda a que LMB remate.
Which runner is ViceX for? ||| Para que runner é ViceX?
Which runner is x3GPS for? ||| Para que runner é x3GPS?
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe debe descargarse na carpeta onde están os ficheiros do xogo e o exe do xogo.
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini créase a primeira vez que se inicia o xogo co mod. Inicia o xogo unha vez, pécho e despois preme de novo isto.
x3GPS is not installed for any runner. ||| x3GPS non está instalado en ningún runner.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| Funciona con: Darner, Larpcity (Comunidade), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| Funciona con: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| Funciona con: Vodka, Larpcity (Comunidade), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| Funciona con: Vodka, Larpcity (Comunidade), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Funciona con: Vodka, Larpcity (Comunidade), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Comunidade), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Comunidade), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Comunidade), Larp More Better, VIctory - Bogdy. Instalar engádeo a cada un destes que estea instalado. Larpcity, Larp More Better e VIctory - Bogdy teñen modificado o seu env.ini; o teu propio env.ini consérvase como env-old.ini e repóñese con Eliminar.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Funciona con: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Comunidade), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Funciona con: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Comunidade), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| Funciona con: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: non se atopou ningún runner instalado para actualizar.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| Como Vodka xa non funciona con compilacións, os teus mods foron eliminados. Descarga de novo os mods desde a páxina de Mods.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| Directo ao xogo, sen premer nada
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| Sáltase as dúas pulsacións que o xogo agarda antes de comezar: a pantalla de inicio ACCOUNT PICKER / PLAYER e a mensaxe «Controller Disconnected» que viría despois. O xogo pasa directamente da compilación dos shaders a cargar a túa partida máis recente.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| Non se envía nin se simula ningunha entrada: o mod executa o código do propio xogo ao que leva unha pulsación. O teclado, o rato ou o mando funcionan despois como sempre.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Cambia o código do propio xogo na memoria, así que o executor non importa. Instalar pregunta cal o recibe e copia larp_skip_player_inputs.dll no seu cartafol mods. Só a versión 1.0.2.1 do xogo: en calquera outra versión o mod non cambia nada.
Open log ||| Abrir rexistro
Remove Skip Player Inputs ||| Quitar Skip Player Inputs
Add Skip Player Inputs to which runner? ||| A que executor engadir Skip Player Inputs?
Close the game first, then install Skip Player Inputs. ||| Pecha primeiro o xogo e despois instala Skip Player Inputs.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de Skip Player Inputs non ten lista SHA-256, así que a súa descarga non se pode comprobar. Instalala igualmente?
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0} está instalado en {1}. O próximo inicio vai directo ao xogo.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| O mod escribe o seu rexistro a primeira vez que o xogo se inicia con el. Inicia o xogo unha vez e volve premer aquí.
Could not open the log: {0} ||| Non se puido abrir o rexistro: {0}
Close the game first, then remove Skip Player Inputs. ||| Pecha primeiro o xogo e despois quita Skip Player Inputs.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| Quitar Skip Player Inputs? A súa DLL bórrase de cada executor que a teña. A pantalla de inicio volve no próximo inicio.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| Non se atopou ningunha versión de Skip Player Inputs con larp_skip_player_inputs.dll.
Get DLSS Runtime ||| Obter o runtime de DLSS
Get FSR Runtime ||| Obter o runtime de FSR
Get SDL3 (Controller Support) ||| Obter SDL3 (compatibilidade con mandos)
Downloading SDL3... ||| Descargando SDL3...
SDL3.dll is in the Darner folder. ||| SDL3.dll está no cartafol de Darner.
SDL3 download failed. See the log. ||| Fallou a descarga de SDL3. Consulta o rexistro.
Download the DLSS, FSR and SDL3 files Darner can use. ||| Descarga os ficheiros DLSS, FSR e SDL3 que Darner pode usar.
Graphics card ||| Tarxeta gráfica
Move Runner folder to another location ||| Mover o cartafol do runner a outra localización
Check updates for all mods ||| Buscar actualizacións de todos os mods
Update all mods ||| Actualizar todos os mods
Another mod is being installed or checked. Wait for it to finish. ||| Estase instalando ou comprobando outro mod. Agarda a que remate.
Close the game first, then update the mods. ||| Pecha primeiro o xogo e despois actualiza os mods.
Checking {0}... ||| Comprobando {0}...
Updating {0}... ||| Actualizando {0}...
Updates available: ||| Actualizacións dispoñibles:
Updated: ||| Actualizados:
Could not check or update: ||| Non se puido comprobar ou actualizar:
All installed mods are up to date. ||| Todos os mods instalados están ao día.
Music in the game's radio ||| Música na radio do xogo
""";
}
