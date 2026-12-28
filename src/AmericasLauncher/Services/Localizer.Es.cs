// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string EsData = """
Actions ||| Acciones
Updates ||| Actualizaciones
Check for all updates ||| Buscar todas las actualizaciones
Checks installed runners in this list ||| Comprueba los runners instalados de esta lista
No installed runners ||| No hay runners instalados
Not checked ||| Sin comprobar
# ---- sidebar and window
- New Update available ||| - Actualización disponible
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Cerrar
Github Page ||| Página de GitHub
Home ||| Inicio
Launch ||| Lanzar
Save ||| Partidas
Mods ||| Mods
Port Status ||| Estado del port
Runners ||| Runners
Settings ||| Ajustes
Language ||| Idioma
A new launcher update is available ||| Hay una nueva actualización del launcher
Questions & Requests? ||| ¿Preguntas y sugerencias?
Collapse menu ||| Contraer menú
Expand menu ||| Expandir menú
General ||| General
Library ||| Biblioteca
More ||| Más
Show runner pages ||| Mostrar páginas de runners
Hide runner pages ||| Ocultar páginas de runners
Latest ||| Última
Contributors ||| Colaboradores
release ||| versión
releases ||| versiones
Newer ||| Más reciente
Older ||| Más antigua
change ||| cambio
changes ||| cambios
areas ||| áreas
fix ||| corrección
fixes ||| correcciones
Fix ||| corrección
Click here ||| Haz clic aquí
# ---- launch page
Rename this runner ||| Renombrar este runner
Launch options for this runner ||| Opciones de lanzamiento de este runner
Runner Status ||| Estado del runner
Please select a runner ||| Selecciona un runner
Runner Settings ||| Ajustes del runner
GPU: Off ||| GPU: desact.
Console: OFF ||| Consola: NO
Console: N/A ||| Consola: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Elige tu tarjeta gráfica (AMD, Nvidia o desactivada). Si está desactivada, los ajustes recomendados se desactivan.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Haz clic para alternar entre Xbox Series X, Xbox Series S y NO para este runner.
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga o actualiza el código fuente del runner con git. No se compila ni se ejecuta nada.
Install / Update ||| Instalar / Actualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila el código ya descargado. El código no se actualiza.
▶  Launch Game ||| ▶  Iniciar juego
Ultrawide (native) ||| Ultrapanorámica (nativa)
Start maximized ||| Iniciar con la ventana maximizada
Emulator version: - ||| Versión del emulador: -
Emulator version: not installed ||| Versión del emulador: no instalado
Emulator version: unknown ||| Versión del emulador: desconocida
Emulator version: {0} ||| Versión del emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aún sin compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La carpeta del juego y el exe del juego no están seleccionados. Selecciónalos en Ajustes.
Send ||| Enviar
Git is unavailable ||| Git no está disponible
Downloaded, not built ||| Descargado, sin compilar
Not installed ||| No instalado
Checking for updates... ||| Buscando actualizaciones...
Source newer than build ||| Código más reciente que la compilación
Up to date ||| Al día
New update available ||| Actualización disponible
Could not check for updates ||| No se pudo buscar actualizaciones
Best with Both ||| Mejor con ambas
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| Un solo runner para ambos fabricantes. Tiene un botón AMD | NVIDIA arriba: detecta tu tarjeta y abre la edición correcta.
Best with Nvidia ||| Mejor con Nvidia
Best with Unknown ||| Mejor con desconocida
Custom GitHub Repository ||| Repositorio de GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: el runner está instalado y al día.
Red: Runner repository was deleted or is no longer working. ||| Rojo: el repositorio del runner fue eliminado o ya no funciona.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarillo: hay código nuevo en el repositorio (Actualizar código) o está descargado pero sin compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarillo: el runner está instalado, pero hay una actualización disponible.
Black: Runner is not built yet. ||| Negro: el runner aún no está compilado.
Black: Runner is not installed yet. ||| Negro: el runner aún no está instalado.
# ---- home
Welcome to Americas Launcher ||| Te damos la bienvenida a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un runner, elige tus ajustes y lanza tu propia copia del juego. El launcher es gratuito y siempre lo será.
Quick Play ||| Juego rápido
Start setup ||| Iniciar configuración
Check Update ||| Buscar actualización
Build ||| Compilar
Play ||| Jugar
Update ||| Actualizar
Quick Play settings ||| Ajustes de juego rápido
Change Settings ||| Cambiar ajustes
New Setup ||| Nueva configuración
Delete Setup ||| Eliminar configuración
Planned / Future Updates ||| Actualizaciones planificadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Se añadirán más idiomas al launcher (ya están disponibles inglés, ruso, español, francés, turco, polaco, portugués y chino simplificado).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Se añadirá el runner Kelvaroq. Su desarrollador todavía lo está creando y se añadirá aquí cuando se publique.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Se admitirán las actualizaciones de los runners, y el launcher se mantendrá al día con ellas.
Release Notes ||| Notas de la versión
Record run ||| Grabar prueba
Frame count ||| Fotogramas
Slowest {0} · FPS ||| {0} más lento · FPS
Measure performance ||| Medir rendimiento
Use the same route and settings. FPS is based on PresentMon intervals. ||| Usa la misma ruta y configuración. Los FPS se calculan con los intervalos de PresentMon.
Import CSV ||| Importar CSV
Copy report ||| Copiar informe
Export JSON ||| Exportar JSON
Clear results ||| Borrar resultados
Average FPS ||| FPS medios
Duration (s) ||| Duración (s)
Swap chains ||| Cadenas de intercambio
Start a game or import a PresentMon CSV. ||| Inicia un juego o importa un CSV de PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| ¿Ejecutar esta consola de PresentMon? La captura empieza en 5 segundos.
Reports include measurements only. ||| Los informes solo incluyen mediciones.
Capture failed. Check the game and PresentMon. ||| Falló la captura. Comprueba el juego y PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Elige un CSV de un solo proceso con MsBetweenPresents.
Report copied. ||| Informe copiado.
Copy or save log ||| Copiar o guardar el registro
Copy log ||| Copiar registro
Save log ||| Guardar registro
Log copied. ||| Registro copiado.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Se han ocultado las rutas habituales. Elimina cualquier otro dato personal antes de compartirlo.
Apply ||| Aplicar
Vodka in Larp Based ||| Vodka en Larp Based
Gimzzy in Larp Based ||| Gimzzy en Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| El juego no necesita todos los componentes de ejecución. Descarga solo los que necesites.
Buy me a coffee ||| Invítame a un café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Buscar actualización, Compilar y luego Jugar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configúralo una vez: elige un runner y sus ajustes. Después solo queda Buscar actualización, Compilar y Jugar.
Darner has nothing to build: Update downloads darner.exe. ||| Darner no tiene nada que compilar: Actualizar descarga darner.exe.
Setup saved. Press Check Update. ||| Configuración guardada. Pulsa Buscar actualización.
Checking... ||| Comprobando...
darner.exe is not downloaded yet. Press Update. ||| darner.exe aún no está descargado. Pulsa Actualizar.
A new release is available ({0}). Press Update. ||| Hay una versión nueva ({0}). Pulsa Actualizar.
A new release is available. Press Update. ||| Hay una versión nueva. Pulsa Actualizar.
Up to date. ||| Al día.
Not installed yet. Press Update to download it, then Build. ||| Aún no está instalado. Pulsa Actualizar para descargarlo y luego Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este Custom Runner aún no tiene URL de GitHub. Usa el engranaje > Cambiar ajustes.
Could not read the latest release. ||| No se pudo leer la última versión.
Could not check (offline or git missing). ||| No se pudo comprobar (sin conexión o falta git).
Could not check: {0} ||| No se pudo comprobar: {0}
Rename runner ||| Renombrar runner
Name for this Custom Runner: ||| Nombre de este Custom Runner:
OK ||| Aceptar
Cancel ||| Cancelar
Next ||| Siguiente
1. Choose the runner for Quick Play: ||| 1. Elige el runner para el juego rápido:
Darner: DLSS settings ||| Darner: ajustes de DLSS
{0}: Custom Runner settings ||| {0}: ajustes del Custom Runner
{0}: Recommended settings & Launch options ||| {0}: ajustes recomendados y opciones de lanzamiento
Save and finish setup ||| Guardar y terminar la configuración
Save and close ||| Guardar y cerrar
New Custom Runner ||| Nuevo Custom Runner
{0}: settings ||| {0}: ajustes
Add runner ||| Añadir runner
Enter the GitHub URL of this Custom Runner first. ||| Primero introduce la URL de GitHub de este Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| ¿Eliminar la configuración de juego rápido? Los runners instalados y sus ajustes se conservan.
Start a new setup? It replaces the current one. ||| ¿Iniciar una nueva configuración? Reemplazará la actual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antes se llamaba Nvidia - VIctory: ahora se llama Darner, pero funciona igual. Mejor con Nvidia. Instalar descarga el darner.exe más reciente de las versiones de Darner en git.gtahub.st; Jugar con Framegen lo inicia y muestra su registro abajo.
1. Get the runner ||| 1. Obtener el runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar la última
Install old ||| Instalar una antigua
Downloads the newest darner.exe. ||| Descarga el darner.exe más reciente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Instalar la última» descarga el darner.exe más reciente. «Instalar una antigua» te deja elegir una versión anterior. Ambas preguntan dónde guardarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Elige una versión anterior de darner.exe, por si la más reciente falla.
Install an older version ||| Instalar una versión antigua
Choose a release of darner.exe to download: ||| Elige una versión de darner.exe para descargar:
Loading releases... ||| Cargando versiones...
Could not load the releases: {0} ||| No se pudieron cargar las versiones: {0}
No releases with a darner.exe were found. ||| No se encontraron versiones con darner.exe.
{0}  (installed) ||| {0}  (instalada)
Install old ||| Instalar una antigua
Check for updates ||| Buscar actualizaciones
Checks whether the runner has a newer release. ||| Comprueba si el runner tiene una versión más reciente.
2. Play ||| 2. Jugar
Play with Framegen ||| Jugar con Framegen
Starts the downloaded darner.exe. ||| Inicia el darner.exe descargado.
Stop ||| Detener
3. DLSS settings ||| 3. Ajustes de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Los mismos ajustes que el menú F1 del juego, guardados en darner-settings.txt (solo se cambian estos; el resto del archivo se queda igual). Se aplican en el próximo inicio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para cambiar estos ajustes, instala el runner Darner y ejecuta el juego una vez. El archivo de ajustes se crea automáticamente al ejecutarlo.
FRAME GENERATION ||| GENERACIÓN DE FOTOGRAMAS
FRAME GEN TYPE ||| TIPO DE GENERACIÓN DE FOTOGRAMAS
FRAME RATE CAP ||| LÍMITE DE FPS
CONSOLE ||| CONSOLA
SERIES X PICTURE ||| IMAGEN SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEN SERIES S (define el modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod que no es de este proyecto: generación de fotogramas DLSS en tarjetas RTX 20 y 30.
FPS at the top ||| FPS arriba
Shows the frame rate at the top of the picture. ||| Muestra la tasa de fotogramas en la parte superior de la imagen.
Stats panel (F3) ||| Panel de estadísticas (F3)
The stats panel in the game. ||| El panel de estadísticas del juego.
Fullscreen (no border) ||| Pantalla completa (sin bordes)
Mouse capture ||| Captura del ratón
Mouse and keyboard ||| Ratón y teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Se juega con ratón y teclado (las teclas se cambian en el juego: F1 > KEY BINDINGS).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Precargar shaders (solo en el próximo inicio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crea todos los shaders antes de iniciar el juego: tarda un rato, quizá mucho. Se hace una vez, en el próximo Jugar con Framegen.
Other settings ||| Otros ajustes
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| El resto del menú F1 del juego: ajustes de imagen, controles e interruptores de rendimiento. Se guardan con el mismo botón Guardar.
Save settings ||| Guardar ajustes
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Consejo: una vez dentro del juego, pulsa F1 para abrir su propio menú de ajustes (DLSS, generación de fotogramas, límite de FPS y más).
Log ||| Registro
Installed: {0} (release {1}) ||| Instalado: {0} (versión {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Aún no está instalado. Haz clic en Instalar.
Downloading darner.exe... ||| Descargando darner.exe...
Downloading darner.exe... {n0}% ||| Descargando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Descargando darner.exe... {n0} MB
Install failed: {0} ||| Error al instalar: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Última versión: {0}. La versión instalada se desconoce: haz clic en Instalar para actualizar.
Up to date (release {0}). ||| Al día (versión {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Hay una actualización disponible ({0} -> {1}). Haz clic en Instalar para actualizar.
Could not check (offline?). ||| No se pudo comprobar (¿sin conexión?).
Loaded from {0} ||| Cargado desde {0}
Saved. Applies at the next start of darner.exe. ||| Guardado. Se aplicará en el próximo inicio de darner.exe.
Could not save: {0} ||| No se pudo guardar: {0}
Choose the folder with your game files and exe ||| Elige la carpeta con los archivos y el exe del juego
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe debe descargarse en la carpeta donde están los archivos del juego y su exe (la carpeta que contiene game_scarlett_master.exe).
Next, choose that folder. ||| A continuación, elige esa carpeta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Valores por defecto de ratón y teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activa «Ratón y teclado» y guarda. En el juego, pulsa F1 > Key bindings (mouse and keyboard) para cambiar las teclas. Se guardan en bindings.ini en {0}.
Sensitivity ||| Sensibilidad
Move up ||| Avanzar
Move down ||| Retroceder
Move left ||| Mover a la izquierda
Move right ||| Mover a la derecha
Right trigger (RT) ||| Gatillo derecho (RT)
Left trigger (LT) ||| Gatillo izquierdo (LT)
Left bumper (LB) ||| Botón izquierdo (LB)
Right bumper (RB) ||| Botón derecho (RB)
Left stick click (LS) ||| Pulsar stick izquierdo (LS)
Right stick click (RS) ||| Pulsar stick derecho (RS)
Menu ||| Menú
View ||| Vista
D-pad up ||| Cruceta arriba
D-pad down ||| Cruceta abajo
D-pad left ||| Cruceta izquierda
D-pad right ||| Cruceta derecha
# ---- port status
Data is fetched live from  ||| Los datos se obtienen en directo de
Loading... ||| Cargando...
Refresh ||| Actualizar
Overall progress · closest effort to playable ||| Progreso general · el proyecto más cercano a ser jugable
Top 3 avg: --% ||| Media del top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media del top 3: {0}% · Alcanzado: {1}
Story progress ||| Progreso de la historia
Rendering ||| Renderizado
Performance ||| Rendimiento
Stability ||| Estabilidad
What changed ||| Qué ha cambiado
Click any runner to open its GitHub repository in your browser. ||| Haz clic en cualquier runner para abrir su repositorio de GitHub en el navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independiente. Abre su repositorio de GitHub.
Report a test ||| Informar de una prueba
Failed to load: {0} ||| Error al cargar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos los runners basados en Victory admiten esta página.
Save folder ||| Carpeta de partidas
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Open save folder ||| Abrir carpeta de partidas
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Instala el runner Darner y ejecuta el juego una vez; la carpeta se crea automáticamente.
Only works with the Darner based runner. ||| Solo funciona con el runner basado en Darner.
Mods folder ||| Carpeta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. El launcher la crea si no existe. El runner carga todos los .dll de ella en el próximo inicio. La carpeta no se puede cambiar aquí.
Open mods folder ||| Abrir carpeta de mods
No mods are installed. ||| No hay mods instalados.
Installed in the mods folder: {0} ||| Instalados en la carpeta de mods: {0}
The mods folder could not be created: {0} ||| No se pudo crear la carpeta de mods: {0}
Open folder ||| Abrir carpeta
Could not open the folder: {0} ||| No se pudo abrir la carpeta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del juego, la ruta del ejecutable, el almacenamiento y las actualizaciones del launcher.
Check for Updates ||| Buscar actualizaciones
Auto Update: OFF ||| Actualización automática: NO
Auto Update: ON ||| Actualización automática: SÍ
Discord RPC: OFF ||| Discord RPC: NO
Discord RPC: ON ||| Discord RPC: SÍ
Show Build: OFF ||| Mostrar compilación: NO
Show Build: ON ||| Mostrar compilación: SÍ
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar ahora
Game Folder ||| Carpeta del juego
Select Game Folder ||| Seleccionar carpeta del juego
Game Executable ||| Ejecutable del juego
Select Game Exe ||| Seleccionar exe del juego
In Settings, select the folder containing your game files. ||| En Ajustes, elige la carpeta que contiene los archivos del juego.
In Settings, select the game's .exe file inside the Game Folder. ||| En Ajustes, elige el archivo .exe del juego dentro de la carpeta del juego.
Use the folder containing this .exe as your new Game Folder? ||| ¿Usar la carpeta que contiene este .exe como nueva carpeta del juego?
Open Settings ||| Abrir ajustes
Custom Runners ||| Runners personalizados
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runners que añadiste desde la lista de Inicio. Introduce la URL del repositorio de GitHub sin «.git» al final. Ejemplo: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Se borran su nombre y su URL. Los archivos instalados se conservan.
GitHub repository URL ||| URL del repositorio de GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Ejemplo: https://github.com/Marvisak/VIctory (sin «.git» al final)
Progress and logs for {0} are on its page. ||| El progreso y los registros de {0} están en su página.
Recommended Settings & Launch Options ||| Ajustes recomendados y opciones de lanzamiento
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Lo que recomienda el proyecto de cada runner (elige tu GPU en la pantalla de lanzamiento) y tus propios argumentos y variables adicionales. Los tuyos tienen prioridad sobre los recomendados.
Recommended settings ||| Ajustes recomendados
Recommended settings: ON ||| Ajustes recomendados: SÍ
Recommended settings: OFF ||| Ajustes recomendados: NO
Launch options ||| Opciones de lanzamiento
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS ADICIONALES
Added after the runner's own arguments, e.g. --console series-s ||| Se añaden después de los argumentos propios del runner, p. ej. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES DE ENTORNO
Name ||| Nombre
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Aún no hay ninguna. Añade una o pega una lista de líneas NAME=value.
+ Add ||| + Añadir
Add a variable ||| Añadir una variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Añade líneas NAME=value desde el portapapeles
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variables como líneas NAME=value
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quita todas las variables de este runner
Storage & Cache ||| Almacenamiento y caché
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start elimina las compilaciones y cachés predeterminadas. Conserva las partidas, los mods y las carpetas personalizadas.
Remove the builds and caches listed below? ||| ¿Eliminar las compilaciones y cachés de la lista?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Se eliminarán los archivos de estas carpetas excepto data, saves y mods. Se conservarán las partidas exportadas, las carpetas personalizadas y los archivos del juego.
Cool Start (Reset) ||| Cool Start (restablecer)
Review default builds and caches before deleting them ||| Revisa las compilaciones y cachés predeterminadas antes de eliminarlas
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Carpetas personalizadas
Runners Folder ||| Carpeta de runners
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Runners instalados
Delete ||| Eliminar
Review Before Build: OFF ||| Revisar antes de compilar: NO
Review Before Build: ON ||| Revisar antes de compilar: SÍ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga el runner con git, no compila ni ejecuta nada) y Compilar (compila el código descargado sin actualizarlo), para poder revisar el código nuevo de un runner antes de compilarlo.
Select Custom Runners Directory ||| Selecciona la carpeta de runners personalizados
Select Custom Pipeline / Shader Cache Directory ||| Selecciona la carpeta de la caché de pipelines / shaders
Select the game folder ||| Selecciona la carpeta del juego
Select the game exe (game_scarlett_master.exe) ||| Selecciona el exe del juego (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Los ajustes recomendados están desactivados para Darner (el runner gestiona sus propios ajustes).
GPU is set to Off — recommended settings are disabled. ||| La GPU está desactivada: los ajustes recomendados están desactivados.
This runner has no recommended settings. ||| Este runner no tiene ajustes recomendados.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variables de entorno: ninguna.
Environment variables: ||| Variables de entorno:
No runners are installed yet. Install one on the Launch page first. ||| Aún no hay runners instalados. Primero instala uno en la página de lanzamiento.
Nothing to paste: copy lines like NAME=value first. ||| Nada que pegar: primero copia líneas como NAME=value.
Nothing to copy yet. ||| Aún no hay nada que copiar.
Copied {n0} variable(s) to the clipboard. ||| Se copiaron {n0} variable(s) al portapapeles.
Could not copy: {0} ||| No se pudo copiar: {0}
Not saved: {0} ||| No guardado: {0}
Saved. No launch options. It starts normally. ||| Guardado. Sin opciones de lanzamiento. Se inicia con normalidad.
No launch options. It starts normally. ||| Sin opciones de lanzamiento. Se inicia con normalidad.
Saved. {n0} variable(s), arguments: {1}. ||| Guardado. {n0} variable(s), argumentos: {1}.
Saved. {n0} variable(s). ||| Guardado. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), argumentos: {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Añade un nombre.
A name cannot contain =. ||| Un nombre no puede contener «=».
This name is already in a row above. ||| Este nombre ya está en una fila anterior.
# ---- launcher update
Checking for updates... ||| Buscando actualizaciones...
No releases published yet (current: v{0}). ||| Aún no hay versiones publicadas (actual: v{0}).
Update available: {0} (current: v{1}). ||| Actualización disponible: {0} (actual: v{1}).
You are up to date (v{0}). ||| Estás al día (v{0}).
Latest release: {0} (current: v{1}). ||| Última versión: {0} (actual: v{1}).
Could not check for updates: {0} ||| No se pudo buscar actualizaciones: {0}
Update failed: {0} ||| Error al actualizar: {0}
Update {0} found, but its download is not ready yet. ||| Se encontró la actualización {0}, pero su descarga aún no está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... el launcher se reinicia solo.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Auto Update failed: {0} ||| Error en la actualización automática: {0}
Downloading update... ||| Descargando actualización...
Extracting update... ||| Extrayendo actualización...
Restarting launcher... ||| Reiniciando el launcher...
Downloading update... {0}% ||| Descargando actualización... {0}%
Checking the download... ||| Comprobando la descarga...
Installing update... ||| Instalando actualización...
# ---- dialogs
Error ||| Error
Cool Start (Clean Reset) ||| Cool Start (restablecimiento completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminará todos los runners instalados (Victory / XCL), la caché de pipelines/shaders y restablecerá los archivos locales de Americas Launcher.
Are you sure you want to start fresh? ||| ¿Seguro que quieres empezar de cero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completado. Todos los runners y archivos locales se han restablecido.
Cool Start failed: {0} ||| Cool Start falló: {0}
Remove all {n0} environment variable(s) for {1}? ||| ¿Quitar las {n0} variable(s) de entorno de {1}?
Remove all variables ||| Quitar todas las variables
Failed to delete pipeline cache: {0} ||| No se pudo eliminar la caché de pipelines: {0}
Failed to delete {0}: {1} ||| No se pudo eliminar {0}: {1}
No GitHub URL is set for this runner yet. ||| Este runner aún no tiene URL de GitHub.
Could not open browser: {0} ||| No se pudo abrir el navegador: {0}
Before you launch ||| Antes de lanzar
Show Pre-launch Tips: ON ||| Mostrar consejos antes de jugar: SÍ
Show Pre-launch Tips: OFF ||| Mostrar consejos antes de jugar: NO
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Muestra los consejos antes de que empiece el juego. Desactívalo para saltar ese diálogo; puedes volver a activarlo aquí cuando quieras.
Don't show this again ||| No volver a mostrar
Before the game starts: ||| Antes de iniciar el juego:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • La opción Pipeline ya no existe. El juego recopila su caché mientras juegas. Para la segunda o tercera vez que juegues, los pipelines ya estarán construidos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • La opción Xbox Series S / X no funciona con algunos runners. Si ves una pantalla negra o se cierra el juego, prueba la otra versión de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Se aconseja usar los ajustes recomendados de cada runner. Puedes ver cuáles son y qué hacen en Ajustes.
What limits FPS (F2) ||| Qué limita los FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una línea en la parte superior indica qué frena la tasa de fotogramas (la tarjeta, la CPU, shaders aún en creación) y qué puede ayudar. F2 la activa o desactiva mientras juegas.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicaciones de mando y, con ratón y teclado activados, las del teclado. Gamepad, DualSense: solo mandos. Keyboard: el juego siempre ve el teclado y el ratón.
Vehicle auto-center ||| Autocentrado en vehículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sí: el juego devuelve la cámara detrás del vehículo que conduces. No: la cámara se queda donde la giraste.
English keyboard ||| Teclado en inglés
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sí: en la ventana del juego se usa la distribución de teclado en inglés, para que la entrada de otro idioma no capture las teclas.
GPU (part of its name) ||| GPU (parte de su nombre)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qué tarjeta gráfica ejecuta el juego en un PC con más de una. Auto deja que elijan Windows y el juego.
Frame gen paused in movies ||| Generación de fotogramas en pausa en vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sí: la generación de fotogramas se pausa mientras el juego reproduce un vídeo. En el mundo, el juego trabaja con un vídeo casi en cada fotograma, así que «sí» puede dejar la generación de fotogramas apagada todo el tiempo.
Force 3x on RTX 40 (mod) ||| Forzar 3x en RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generación de fotogramas DLSS 3x mediante MFG Unlocker (un mod). Las RTX 40 no tienen flip metering: el ritmo es menos uniforme que con 2x. Si la tarjeta da menos, se queda en 2x. Se aplica en el próximo inicio.
Light estimate ||| Estimación de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para los lugares que el juego ilumina con su trazado de rayos, creada sin él. Más alto es más brillante en la sombra. Off: ninguna, así que las habitaciones y las sombras son más oscuras.
Gray shadow lift ||| Elevación de sombras grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Aclara los píxeles oscuros de la escena antes de la interfaz. 0% es desactivado y 100% es la elevación máxima de grises. Se aplica al instante y se guarda sin reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sí: luz gris simple donde la estimación de luz no tiene ninguna, en lugar de un tinte de color. No tiene efecto con el trazado de rayos activado o la estimación de luz desactivada.
Reflection estimate ||| Estimación de reflejos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sí: los reflejos reciben un sustituto de lo que mostrarían, en lugar del cielo. Puede tomar colores raros: desactívalo si los reflejos se ven mal.
Fog cap ||| Límite de luz de la niebla
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La máxima luz que pueden tener la niebla y la bruma. Más bajo evita que la niebla brille demasiado. None: tal como la hace el juego.
Ray tracing ||| Trazado de rayos
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| El trazado de rayos del juego: luz, sombras, reflejos. Se ve mejor, pero es más lento y necesita más memoria de la tarjeta. Off: lo sustituye la estimación de luz.
Water light ||| Luz del agua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sí: el agua recibe la luz de su propia profundidad. No: el agua es más oscura y azulada, y algo más rápida.
Face relocation and heat haze ||| Reubicación de caras y calima
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: se omiten dos pasos del juego, la reubicación de caras y la calima. Más rápido; en algunas tarjetas estropeaban la imagen. Run: el juego hace ambos.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Las texturas que el juego repinta sin avisar se revisan con esta frecuencia. Más a menudo muestra los cambios antes, pero cuesta tiempo. Off: las comprobaciones habituales.
Early depth test ||| Prueba de profundidad temprana
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sí: los píxeles ocultos tras otros se descartan antes de colorearse, como en la consola. Más rápido. No es para pruebas.
Skip big copy-backs ||| Omitir copias de vuelta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sí: lo que los shaders escriben en búferes grandes se queda en la tarjeta y no se copia de vuelta al PC en cada fotograma. Más rápido. Desactívalo solo para probar si falta una parte de la imagen.
Soft views (no cut freezes) ||| Vistas suaves (sin congelaciones en cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sí: la memoria que el juego asigna dos veces se guarda como copias y no como vistas de ventana, que congelaban el juego en los cortes.
Texture no wait ||| Texturas sin espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sí: una textura que aún se carga se muestra con lo que hay, sin esperar. Menos parones, pero una textura borrosa por un momento.
Relay (speed, triangles) ||| Relé (velocidad, triángulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envía el dibujado del juego a la tarjeta desde un hilo nuestro. Los niveles más altos son más rápidos y pueden mostrar triángulos rotos en algunos PC: bájalo si ocurre.
Card steps ||| Pasos en la tarjeta
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Los pasos que esperaban a la tarjeta en la CPU se hacen en la tarjeta, en orden. Los niveles más altos son más rápidos: bájalo si la imagen se rompe.
Constants after placed copies ||| Constantes tras copias colocadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sí: un relleno que lee lo que acaba de escribir una copia lo toma de la tarjeta, sin esperar. Más rápido en algunos PC.
Narrow GPU barriers ||| Barreras de GPU estrechas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sí: las esperas entre trabajos de la GPU cubren solo lo que se usa, no todo. Puede ser más rápido. Es una prueba: desactívalo si la imagen se rompe.
Indirect batch ||| Lote indirecto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Los dibujados que el juego encarga calcular a la tarjeta se envían por lotes. Los niveles más altos agrupan más: más rápido. Bájalo si desaparecen partes de la imagen.
Card compares from (KB) ||| Comparación en la tarjeta desde (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| El búfer de juego más pequeño cuyos cambios se comprueban en la tarjeta en lugar de la CPU. Con 64 se comprueban más: menos tiempo de CPU, más memoria de la tarjeta.
Constants heap in place ||| Montón de constantes en su sitio
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sí: el pequeño montón gráfico del juego vive en la memoria de la tarjeta, en su sitio, y no como copias. Es una prueba: desactívalo si la imagen se rompe.
Thin lists ||| Listas finas
Video memory limit ||| Límite de memoria de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria de vídeo que usa el juego, dejando espacio a otros programas. Un número en MB, mínimo 2048. Vacío: el presupuesto de Windows.
Clear shader cache ||| Borrar caché de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sí: borra los shaders traducidos al iniciar, para que se vuelvan a construir. Úsalo si una actualización rompe la imagen.
Preload shaders ||| Precargar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sí: construye todos los shaders antes de que empiece el juego. Menos tirones después, pero una espera inicial larga.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sí: las llamadas de dibujado del juego se graban en nuestros hilos. Suele ser más rápido. La generación de fotogramas lo necesita, o el envío asíncrono.
Join parts ||| Unir partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Cuántas partes del trabajo del juego se envían a la tarjeta como una. Con 8 se envían menos porciones, pero más grandes: menos tiempo de CPU.
Async submit (frame gen without thin) ||| Envío asíncrono (generación de fotogramas sin listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sí: el trabajo para la tarjeta se envía desde un hilo nuestro, en orden. Permite que la generación de fotogramas funcione con las listas finas desactivadas.
Controls and display ||| Controles y pantalla
Frame generation ||| GENERACIÓN DE FOTOGRAMAS
Performance (advanced) ||| Rendimiento (avanzado)
Picture ||| Imagen
Hardware ray tracing ||| Trazado de rayos por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Los rayos del juego en los núcleos de trazado de rayos de la tarjeta. Es un ensayo: en lugar del trazado de rayos de arriba, no junto con él. Los shaders de trazado de rayos se traducen de nuevo.
More options ||| Más opciones
Delete darner.exe in folder ||| Eliminar darner.exe de la carpeta
Deletes the darner.exe in the folder you chose. ||| Elimina el darner.exe de la carpeta que elegiste.
Stop the game before deleting darner.exe. ||| Detén el juego antes de eliminar darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Aún no hay ningún darner.exe que eliminar. Primero instala el runner.
Could not delete darner.exe: {0} ||| No se pudo eliminar darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obtener FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Calidad)
2. Game Settings ||| 2. Ajustes del juego
3. Settings ||| 3. Ajustes
30 (the game) ||| 30 (el juego)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra rendimiento, el más rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Rendimiento)
Auto ||| Automático
Auto (by mode) ||| Automático (según el modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ZONAS OSCURAS (número, p. ej. 0.8)
DISPLAY ||| PANTALLA
DLAA (native) ||| DLAA (nativo)
Default ||| Predeterminado
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descarga foxhound-windows-x64.zip de la última versión y lo descomprime.
FRAME RATE ||| TASA DE FOTOGRAMAS
FSR 3 (older cards) ||| FSR 3 (tarjetas antiguas)
Full (default) ||| Completa (predeterminada)
GAME EXE (game_scarlett_master.exe) ||| EJECUTABLE DEL JUEGO (game_scarlett_master.exe)
Half ||| Mitad
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| REGISTRO (p. ej. warn)
Launch Game ||| Iniciar juego
Low ||| Baja
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requiere reiniciar. Las pantallas de carga y el arte de los menús siguen a resolución completa con cualquier ajuste.
None ||| Ninguno
Off ||| Desactivado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDAD DEL PROCESO
PROFILE ||| PERFIL
Quality ||| Calidad
RESOLUTION ||| RESOLUCIÓN
Releases page ||| Página de versiones
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona por sí solo. Instalar descarga el zip de FoxHound y lo descomprime; Iniciar juego inicia Foxhound.exe, que tiene su propia ventana de ajustes (pulsa F1 en el juego para sus ajustes).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARPETA DE STREAMLINE (para DLSS; bin\x64 del SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (más rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia Foxhound.exe. Sus ajustes (resolución, DLSS, carpetas...) están en su propia ventana.
TEXTURE LOADING ||| CARGA DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| CALIDAD DE TEXTURAS (las más bajas usan menos memoria de vídeo)
Ultra Performance ||| Ultra rendimiento
VRAM LIMIT (GB, or auto) ||| LÍMITE DE VRAM (GB, o automático)
WATER (value from launcher.ini) ||| AGUA (valor de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Se escribe tal cual. Usa el valor que ya tiene tu launcher.ini.
Americas Launcher crashed ||| Americas Launcher se ha cerrado inesperadamente
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activa "Ratón y teclado" y guarda. En el juego, pulsa F1 > Controles (ratón y teclado) para cambiar las teclas.
Could not save: ||| No se pudo guardar:
Downloading FoxHound... ||| Descargando FoxHound...
Game exe (game_scarlett_master.exe) ||| EJECUTABLE DEL JUEGO (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Ejecuta Foxhound.exe una vez primero: entonces se crea el archivo de ajustes.
Saved. FoxHound uses them the next time it starts. ||| Guardado. FoxHound los usará la próxima vez que se inicie.
Streamline folder (bin\x64) ||| Carpeta de Streamline (bin\x64)
Unpacking... ||| Descomprimiendo...
The mods folder could not be created: ||| No se pudo crear la carpeta de mods:
Could not check: ||| No se pudo comprobar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| La actualización automática falló:
Could not check for updates: ||| No se pudo buscar actualizaciones:
Failed to load: ||| No se pudo cargar:
Install failed:  ||| La instalación falló: 
Loaded from ||| Cargado desde
Update failed: ||| La actualización falló:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Archivo ya compilado: «Instalar la última» o «Instalar una antigua» descarga leila.exe. No se compila nada.
Could not load the FoxHound releases: {0} ||| No se pudieron cargar las versiones de FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| No se encontró ninguna versión con el zip de foxhound.
Choose a FoxHound release to download: ||| Elige una versión de FoxHound para descargar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar la última» descarga la FoxHound estable más reciente. «Instalar una antigua» te deja elegir cualquier versión, incluidas las experimentales.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descarga el foxhound-windows-x64.zip estable más reciente. No se usan las versiones experimentales.
Pick any FoxHound release, including experimental ones. ||| Elige cualquier versión de FoxHound, incluidas las experimentales.
Darner Save ||| Partidas de Darner
VIctory Based Runners Save ||| Partidas de runners basados en VIctory
Darner Mods ||| Mods de Darner
VIctory Based Runners Mods ||| Mods de runners basados en VIctory
Works with the Victory based runners. ||| Funciona con los runners basados en Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Ejecuta un runner basado en Victory una vez; la carpeta se crea automáticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
Recommended Runners for now ||| Runners recomendados por ahora
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Instalador de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Buscar actualizaciones
Delete ||| Eliminar
Clear all mods ||| Borrar todos los mods
Darner Mods Folder ||| Carpeta de mods de Darner
VIctory Based Runners Mods Folder ||| Carpeta de mods de los runners basados en VIctory
Not installed for any runner. ||| No está instalado para ningún runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Advertencia: los mods de esta lista son responsabilidad de sus autores. Revisa tú mismo la página de GitHub y asegúrate de confiar en un mod antes de instalarlo o actualizarlo. Este launcher no comprueba su seguridad.
Working... ||| Trabajando...
Check manually added exe ||| Comprobar el exe añadido manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Elige un darner.exe que hayas colocado tú mismo. Se considera descargado; su versión se muestra como desconocida.
Delete everything about darner ||| Borrar todo lo relacionado con Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Elimina darner.exe y la carpeta darner en %LOCALAPPDATA% (ajustes, caché, archivos de NVIDIA, partidas guardadas).
Stop the game before deleting darner. ||| Cierra el juego antes de borrar darner.
There is nothing to delete yet. Install the runner first. ||| Todavía no hay nada que borrar. Instala primero el runner.
Wait until darner has finished. ||| Espera a que darner termine.
Choose the darner.exe you added yourself ||| Elige el darner.exe que añadiste tú
The file must be darner.exe. ||| El archivo debe ser darner.exe.
Checking darner.exe against all releases... ||| Comprobando darner.exe con todas las versiones...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe está configurado. Nota: no se encontró game_scarlett_master.exe en esa carpeta; darner debe estar en la carpeta del juego.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activado
On + Boost ||| Activado + Boost
UPSCALE ||| ESCALADO
SERIES X INPUT (sets the DLSS mode) ||| ENTRADA SERIES X (define el modo DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ENTRADA SERIES S (define el modo DLSS)
SERIES X OUTPUT ||| SALIDA SERIES X
SERIES S OUTPUT ||| SALIDA SERIES S
Off (no DLSS) ||| Desactivado (sin DLSS)
Off (no DLSS): 1280x720 ||| Desactivado (sin DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (no compatible con Series S)
Quality: 1280x720 ||| Calidad: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Rendimiento: 960x540
Ultra Performance: 640x360 ||| Rendimiento ultra: 640x360
1920x1080 (the game's) ||| 1920x1080 (la del juego)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, las tarjetas de 8 GB pueden quedarse sin memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Requiere DLSS activado o FSR 4 como tipo de generación de fotogramas.
Get NVIDIA DLSS files ||| Obtener archivos NVIDIA DLSS
Get AMD FSR files ||| Obtener archivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Precarga los shaders una vez, solo para este inicio, y luego abre el juego.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Descargas: cada botón abre una ventana que ejecuta el comando de Darner (darner get-dlss o darner get-fsr) y permanece abierta hasta que la cierres.
Pipeline / shared cache for Darner ||| Caché de pipeline / compartida para Darner
Storage & Cache ||| Almacenamiento y caché
Auto Save ||| Guardado automático
Re-Save ||| Volver a guardar
Darner Save folder ||| Carpeta de guardado de Darner
VIctory Based Runners Save folder ||| Carpeta de guardado de los runners basados en VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Partidas guardadas de la carpeta saves del repositorio de GitHub. Instalar coloca la partida elegida en Darner, en los runners basados en VIctory o en ambos.
Controls and display ||| Controles y pantalla
Performance (advanced) ||| Rendimiento (avanzado)
FPS and stats position ||| Posición de FPS y estadísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| En qué esquina se muestran la línea de FPS y el panel de estadísticas. Elige una que no tape los indicadores del juego, como la salud (arriba a la izquierda) o el dinero y la munición (arriba a la derecha).
Top left ||| Arriba a la izquierda
Top right ||| Arriba a la derecha
Bottom left ||| Abajo a la izquierda
Bottom right ||| Abajo a la derecha
Stats panel transparency ||| Transparencia del panel de estadísticas
How see-through the stats panel is. ||| Cuán transparente es el panel de estadísticas.
HDR (turn on Windows HDR first) ||| HDR (activa primero el HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activado: el juego renderiza HDR según el brillo de tu pantalla. Desactivado: SDR, como antes.
Map key speed ||| Velocidad de teclas en el mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Cuánto empujan las teclas el stick en el mapa y los menús, así WASD mueve la selección más despacio. 1 es la velocidad completa del juego. Las teclas al caminar no cambian.
0.5 (default) ||| 0.5 (predeterminado)
1 (full) ||| 1 (completa)
Skip intro videos ||| Omitir vídeos de introducción
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activado: omite los logotipos y vídeos de introducción al inicio. Los vídeos durante la partida siguen reproduciéndose.
Sharpen amount ||| Cantidad de nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Afila la imagen que genera DLSS antes de dibujar la interfaz. Más alto es más nítido. Solo con DLSS activado.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS sigue los bordes. CAS también afila las texturas finas. CAS solo funciona con imagen de color de 8 bits; si no, NIS.
Texture LOD bias ||| Sesgo de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un sesgo de nivel de detalle de textura que se suma a los muestreadores del juego. OFF es el valor original del juego.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SUAVE
Card reads game memory ||| La tarjeta lee la memoria del juego
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activado: la tarjeta lee partes de la memoria del juego donde están, sin copiarlas. Usa menos memoria del PC. Puede ser más lento o no funcionar con todas las tarjetas. Desactivado: copias, como antes.
Off (copies) ||| Desactivado (copias)
Part ||| Parcial
Part and buffers ||| Parcial y búferes
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instalar worldsmith.dll en:
Choose at least one runner. ||| Elige al menos un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| ADVERTENCIA: Esta advertencia se aplica a TODOS los mods de esta lista. Los mods son responsabilidad de sus autores. Revisa tú mismo la página de GitHub de cada mod y asegúrate de confiar en él antes de instalarlo.
1. Get ReVIctory ||| 1. Obtener ReVIctory
Launch ReVIctory ||| Iniciar ReVIctory
Running... ||| Ejecutándose...
Choose a ReVIctory release to download: ||| Elige una versión de ReVIctory para descargar:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install descarga victory.exe en tu Carpeta del juego (en Ajustes). Iniciar juego lo inicia; Detener juego lo detiene.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Primero configura la Carpeta del juego en Ajustes. victory.exe se descarga ahí.
Delete victory.exe in folder ||| Borrar victory.exe de la carpeta
Delete everything about ReVIctory ||| Borrar todo sobre ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| RELACIÓN DE ASPECTO (imagen 1440p de Series X)
1.5. Get Community Fix ||| 1.5. Obtener el Community Fix
3. Game settings ||| 3. Ajustes del juego
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un parche/fix de la comunidad para larp.exe, pero no es obligatorio. Al actualizar el runner normalmente, tienes que volver a aplicar este parche.
(Patch applied) ||| (Parche aplicado)
(Not applied, but not required) ||| (No aplicado, pero no es necesario)
Install V ||| Instalar V
Delete Community fix ||| Eliminar Community Fix
Change game folder ||| Cambiar carpeta del juego
Change folder ||| Cambiar carpeta
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Elige la carpeta del juego. También es la Game Folder de Ajustes, y game-dir.txt se reescribe con ella.
Choose the game folder ||| Elige la carpeta del juego
Choose a fix release (newest first): ||| Elige una versión del fix (primero las más nuevas):
Choose a CNF release to download: ||| Elige una versión de CNF para descargar:
Download the normal runner first: 1. Get the runner. ||| Descarga primero el runner normal: 1. Obtener el runner.
Not applied yet. Click Install V. ||| Aún no aplicado. Haz clic en Instalar V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restaura el larp.exe normal (larp-original.exe). Solo funciona mientras el fix esté aplicado.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| No se pudieron abrir las opciones de inicio ({0}). Los cambios no se guardarán hasta reiniciar el launcher.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| No se pudieron leer las opciones de inicio ({0}). Los cambios no se guardarán hasta reiniciar el launcher.
Launch options could not be read ({0}). The file was kept as {1}. ||| No se pudieron leer las opciones de inicio ({0}). El archivo se conservó como {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| El archivo de opciones de inicio estaba dañado; se conservó como {0} y se volvió a escribir.
Unknown error ||| Error desconocido
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Memoria
Tools ||| Herramientas
Keyboard ||| Teclado
Gamepad ||| Mando
DualSense (native) ||| DualSense (nativo)
Left out ||| Omitido
Run (slower, smears) ||| Ejecutar (más lento, con estela)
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
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Guardado en {0}. FoxHound los lee al iniciarse. Las claves que esta página no muestra se mantienen tal cual.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Aún no hay ajustes de FoxHound. Ejecuta Foxhound.exe una vez y elige su carpeta del juego; después aparecerán estos ajustes aquí.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Tu guardado actual se conservó en una carpeta de respaldo llamada saves.old, junto a la carpeta de guardados, para: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Esta copia de seguridad se mantiene igual a partir de ahora, sin importar cuántas veces instales. Para recuperar tu guardado actual, pulsa Re-Save.
VIctory Based Runners ||| Runners basados en VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Aún no hay victory.exe que eliminar. Instala primero el runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} no está en la carpeta de CNF. Vuelve a instalar CNF.
Delete everything in the mods folder of {0}? ||| ¿Eliminar todo en la carpeta de mods de {0}?
Some files could not be deleted: ||| Algunos archivos no se pudieron eliminar:
Frame-rate cap ||| Límite de fotogramas
Upscaler ||| Escalador
Upscaler mode ||| Modo del escalador
Upscaler sharpening ||| Nitidez del escalador
Frame generator ||| Generador de fotogramas
Texture detail ||| Detalle de texturas
Render scale (title's) ||| Escala de renderizado (del juego)
Temporal anti-aliasing ||| Antialiasing temporal
Motion blur ||| Desenfoque de movimiento
Motion blur limit ||| Límite del desenfoque de movimiento
Motion blur scale ||| Escala del desenfoque de movimiento
Gamma ||| Gamma
Sync interval ||| Intervalo de sincronización
Desired frame rate ||| Tasa de fotogramas deseada
Sun shadow quality ||| Calidad de sombras del sol
Global illumination quality ||| Calidad de la iluminación global
Graphics quality preset ||| Preajuste de calidad gráfica
Lighting quality ||| Calidad de iluminación
Local shadow quality ||| Calidad de sombras locales
Mirror quality ||| Calidad de espejos
Particle quality ||| Calidad de partículas
Reflection quality ||| Calidad de reflejos
Subsurface scattering ||| Dispersión subsuperficial
Tessellation ||| Teselado
Texture quality ||| Calidad de texturas
Volumetrics quality ||| Calidad de volumétricos
Water quality ||| Calidad del agua
Asynchronous compute ||| Cómputo asíncrono
Light through thin surfaces ||| Luz a través de superficies finas
Ray-tracing structure quality ||| Calidad de estructuras de trazado de rayos
Damage models ||| Modelos de daño
Decal quality ||| Calidad de calcomanías
Decoration texture shift ||| Desplazamiento de texturas decorativas
Deep surface quality ||| Calidad de superficies profundas
Sun screen-space shadows ||| Sombras del sol en espacio de pantalla
Fur display quality ||| Calidad de visualización del pelaje
Grass detail distance ||| Distancia de detalle de la hierba
Hair memory budget ||| Presupuesto de memoria del pelo
Hair simulation quality ||| Calidad de simulación del pelo
Object detail distance ||| Distancia de detalle de objetos
Texture distance, all ||| Distancia de texturas, todas
Texture distance, high mat ||| Distancia de texturas, material alto
Texture distance, medium mat ||| Distancia de texturas, material medio
Texture distance, low mat ||| Distancia de texturas, material bajo
Texture distance, buildings ||| Distancia de texturas, edificios
Texture distance, objects ||| Distancia de texturas, objetos
Texture distance, HD models ||| Distancia de texturas, modelos HD
Texture distance, lone HD ||| Distancia de texturas, HD aislado
Texture distance, distant ||| Distancia de texturas, lejano
Texture distance, far 1 ||| Distancia de texturas, lejano 1
Texture distance, far 2 ||| Distancia de texturas, lejano 2
Texture distance, far 3 ||| Distancia de texturas, lejano 3
Texture distance, far 4 ||| Distancia de texturas, lejano 4
Small object cull size ||| Tamaño de descarte de objetos pequeños
Texture upgrades a frame ||| Mejoras de textura por fotograma
Texture streaming quality ||| Calidad de streaming de texturas
Lens flare resolution shift ||| Desplazamiento de resolución del destello de lente
People texture limit ||| Límite de texturas de personas
People props texture limit ||| Límite de texturas de objetos de personas
Parallax occlusion quality ||| Calidad de oclusión por paralaje
Ray-traced sun shadows ||| Sombras del sol con trazado de rayos
Ray-traced local shadows ||| Sombras locales con trazado de rayos
Ray-traced distant lights ||| Luces lejanas con trazado de rayos
Ray-traced moving shadows ||| Sombras en movimiento con trazado de rayos
See-through shadow quality ||| Calidad de sombras de superficies translúcidas
Tinted see-through shadows ||| Sombras tintadas de superficies translúcidas
Grass shadows ||| Sombras de hierba
Long shadows ||| Sombras largas
Particle shadows ||| Sombras de partículas
Soft shadows ||| Sombras suaves
Sharpening strength (adv.) ||| Intensidad de nitidez (avanzado)
Screen-space samples ||| Muestras en espacio de pantalla
Transfer queues ||| Colas de transferencia
Tree quality ||| Calidad de árboles
Tree tessellation ||| Teselado de árboles
Imposter quality ||| Calidad de impostores
Vehicle detail bias ||| Sesgo de detalle de vehículos
Vehicle texture limit ||| Límite de texturas de vehículos
High-detail vehicles ||| Vehículos de alto detalle
Volumetric lighting quality ||| Calidad de iluminación volumétrica
Volumetric full resolution ||| Volumétricos a resolución completa
Water lighting quality ||| Calidad de iluminación del agua
Water reflection width ||| Ancho del reflejo del agua
Water reflection height ||| Alto del reflejo del agua
Water screen-space reflection ||| Reflejo del agua en espacio de pantalla
Water simulation quality ||| Calidad de simulación del agua
Water wave simulation ||| Simulación de olas del agua
Water tessellation ||| Teselado del agua
Weapon texture limit ||| Límite de texturas de armas
Height-map shadow quality ||| Calidad de sombras de mapa de altura
Map multisampling ||| Multimuestreo del mapa
Variable-rate shading ||| Sombreado de tasa variable
Time-of-day quality ||| Calidad de la hora del día
Texture level bias ||| Sesgo de nivel de textura
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Tamaño de salida con el que renderiza el juego: su ventana, sus búferes traseros y los objetivos dimensionados según la salida (el tamaño de renderizado es parte de él). Se aplica en el próximo inicio (el juego crea su ventana y sus búferes traseros con este tamaño una vez, al iniciar).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Fotogramas por segundo que apunta el juego: el intervalo de fotogramas que pide y el paso mínimo de su reloj de juego. Se aplica de inmediato.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Lo que escala la imagen: NVIDIA DLSS o AMD FSR (FSR 4 en las tarjetas AMD que lo tienen, si no FSR 3.1), en lugar del escalador propio del juego, que renderiza a dos tercios del tamaño de salida (apagado). Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Tamaño de renderizado mientras DLSS o FSR escalan, cada lado como parte del de salida: calidad 0.667, equilibrado 0.58, rendimiento 0.5, máximo rendimiento 0.333, redondeado al múltiplo de 16 píxeles más cercano. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Nitidez de la imagen escalada: la de FSR con FSR, la de NVIDIA Image Scaling con DLSS, ninguna con el escalador propio del juego. La nitidez propia del juego nunca se aplica con un escalador. Se aplica de inmediato.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Imágenes generadas entre los fotogramas del juego: una, dos o tres por cada uno (2x a 4x; FSR genera una). Necesita escalado DLSS o FSR. Se aplica de inmediato.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Lo que genera las imágenes entre los fotogramas del juego: la generación de fotogramas de NVIDIA DLSS o la de AMD FSR. Cualquiera funciona con cualquier escalador. Se aplica de inmediato.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| El controlador inicia el tick de juego de cada fotograma lo más tarde posible según lo que la tarjeta pueda manejar, así lo que hace el mando se ve antes. Boost también mantiene la tarjeta a su reloj más alto. Tarjetas NVIDIA. Se aplica de inmediato.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Texturas en streaming una o dos resoluciones más bajas de lo que pide el juego, a cualquier distancia: cada nivel más bajo quita casi tres cuartos de la memoria de las texturas más cercanas en la tarjeta. Para tarjetas cuya memoria se llena (la fila VRAM del panel, F9). Se aplica de inmediato.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| El antialiasing temporal del juego: 0 lo apaga, por encima de 0 lo enciende (1 es el valor por defecto del juego). Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Desenfoque más largo, el límite de la longitud del desenfoque de movimiento (el valor por defecto del juego es 16). Se aplica de inmediato.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Intensidad del desenfoque de movimiento, un factor sobre su longitud (el valor por defecto del juego es 1). Se aplica de inmediato.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| La frecuencia de actualización de la pantalla define un fotograma; solo fija la tasa de fotogramas mientras el límite de fotogramas sea 0. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de las sombras del sol. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de la iluminación global. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Número de preajuste gráfico del juego; no se encontró ningún lector de él. Se aplica de inmediato.
Quality of the lighting. Takes effect at once. ||| Calidad de la iluminación. Se aplica de inmediato.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de los reflejos de espejo. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of particles. Takes effect at once. ||| Calidad de las partículas. Se aplica de inmediato.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de los reflejos. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Calidad de la dispersión subsuperficial (piel y similares). Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Tessellation level. Takes effect at once. ||| Nivel de teselado. Se aplica de inmediato.
Texture quality; no reader of it was found. Takes effect at once. ||| Calidad de texturas; no se encontró ningún lector de ella. Se aplica de inmediato.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Calidad de los efectos volumétricos (niebla, rayos de luz). Se aplica de inmediato.
Quality of water. Takes effect at once. ||| Calidad del agua. Se aplica de inmediato.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Calidad de la luz a través de superficies finas (hojas, telas). Se aplica de inmediato.
Quality of the ray-tracing structures. Takes effect at once. ||| Calidad de las estructuras de trazado de rayos. Se aplica de inmediato.
Damage models of vehicles and objects. Takes effect at once. ||| Modelos de daño de vehículos y objetos. Se aplica de inmediato.
Quality of decals. Takes effect at once. ||| Calidad de las calcomanías. Se aplica de inmediato.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Calidad de las superficies profundas (nieve, barro, arena que se deforma). Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Calidad de las sombras del sol en espacio de pantalla. Se aplica de inmediato.
Quality of fur. Takes effect at once. ||| Calidad del pelaje. Se aplica de inmediato.
Distance scale of grass detail. Takes effect at once. ||| Escala de distancia del detalle de la hierba. Se aplica de inmediato.
Memory budget of hair on the card. Takes effect at once. ||| Presupuesto de memoria del pelo en la tarjeta. Se aplica de inmediato.
Quality of the hair simulation. Takes effect at once. ||| Calidad de la simulación del pelo. Se aplica de inmediato.
Distance scale of object detail. Takes effect at once. ||| Escala de distancia del detalle de objetos. Se aplica de inmediato.
Size under which small objects are not drawn. Takes effect at once. ||| Tamaño por debajo del cual no se dibujan los objetos pequeños. Se aplica de inmediato.
Quality of texture streaming. Takes effect at once. ||| Calidad del streaming de texturas. Se aplica de inmediato.
Quality of parallax occlusion mapping. Takes effect at once. ||| Calidad del mapeo de oclusión por paralaje. Se aplica de inmediato.
Ray-traced shadows of the sun. Takes effect at once. ||| Sombras del sol con trazado de rayos. Se aplica de inmediato.
Ray-traced shadows of local lights. Takes effect at once. ||| Sombras de luces locales con trazado de rayos. Se aplica de inmediato.
Ray-traced shadows of distant lights. Takes effect at once. ||| Sombras de luces lejanas con trazado de rayos. Se aplica de inmediato.
Ray-traced shadows of moving objects. Takes effect at once. ||| Sombras de objetos en movimiento con trazado de rayos. Se aplica de inmediato.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Calidad de las sombras de superficies translúcidas. Se aplica de inmediato.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Sombras tintadas de superficies translúcidas. Se aplica de inmediato.
Quality of grass shadows. Takes effect at once. ||| Calidad de las sombras de hierba. Se aplica de inmediato.
Long shadows. Takes effect at once. ||| Sombras largas. Se aplica de inmediato.
Shadows of particles. Takes effect at once. ||| Sombras de partículas. Se aplica de inmediato.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Sombras suaves. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Muestras de la reflexión y oclusión en espacio de pantalla. Se aplica de inmediato.
Quality of trees. Takes effect at once. ||| Calidad de los árboles. Se aplica de inmediato.
Tessellation of trees. Takes effect at once. ||| Teselado de los árboles. Se aplica de inmediato.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Calidad de los impostores (sustitutos planos de objetos lejanos). Se aplica de inmediato.
Detail bias of vehicles. Takes effect at once. ||| Sesgo de detalle de los vehículos. Se aplica de inmediato.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de la iluminación de los efectos volumétricos. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de la iluminación del agua. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Width of the water reflection. Takes effect at once. ||| Ancho del reflejo del agua. Se aplica de inmediato.
Height of the water reflection. Takes effect at once. ||| Alto del reflejo del agua. Se aplica de inmediato.
Screen-space reflections on water. Takes effect at once. ||| Reflejos en espacio de pantalla sobre el agua. Se aplica de inmediato.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de la simulación del agua. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of the water surface wave simulation. Takes effect at once. ||| Calidad de la simulación de olas en la superficie del agua. Se aplica de inmediato.
Tessellation of water. Takes effect at once. ||| Teselado del agua. Se aplica de inmediato.
Quality of the world height-map shadows. Takes effect at once. ||| Calidad de las sombras del mapa de altura del mundo. Se aplica de inmediato.
Multisampling of the map. Takes effect at once. ||| Multimuestreo del mapa. Se aplica de inmediato.
Variable-rate shading. Takes effect at once. ||| Sombreado de tasa variable. Se aplica de inmediato.
Quality of the time-of-day effects. Takes effect at once. ||| Calidad de los efectos de la hora del día. Se aplica de inmediato.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Sesgo de nivel de textura añadido a mano (por debajo de 0 más nítido, por encima de 0 más borroso). Se aplica de inmediato.
Screen effects ||| Efectos de pantalla
Vignette ||| Viñeteado
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| El viñeteado propio de la imagen. Apagado lo quita. Encendido es el del juego. Necesita reiniciar.
Aim and speed vignette ||| Viñeteado al apuntar y a alta velocidad
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| El viñeteado más oscuro al apuntar o moverse rápido. Apagado lo quita; la medición de exposición se mantiene como está en esos momentos. Encendido es el del juego. Necesita reiniciar.
Dark screen edges ||| Bordes oscuros de pantalla
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| El oscurecimiento arriba, abajo y a los lados. Apagado lo quita. Encendido es el del juego. Necesita reiniciar.
Screen overlay ||| Superposición de pantalla
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La textura de pantalla completa sobre la imagen. Apagado la quita. Encendido es la del juego. Necesita reiniciar.
Lens flare ||| Destello de lente
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Destello de lente. Apagado lo quita. Modifica el ejecutable 1.0.2.1; otra versión no se toca. Encendido es el del juego. Necesita reiniciar.
Depth of field ||| Profundidad de campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| El desenfoque de lo que está más cerca o más lejos del enfoque. Apagado lo quita. Encendido es el del juego. Necesita reiniciar.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing del juego: luz, sombras, reflejos. Apagado: la estimación de luz hace su papel. Software: el ray tracing propio del juego, más lento y necesita más memoria de la tarjeta. Hardware: sus rayos se ejecutan en los núcleos de ray tracing de la tarjeta. Una prueba.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| Instalando {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} escrito en settings.ini.
Installed for: {0} ||| Instalado para: {0}
Update available: {0} ||| Actualización disponible: {0}
Latest version: {0} ||| Última versión: {0}
Up to date ({0}). ||| Actualizado ({0}).
Installed: {0}. Update available: {1}. ||| Instalado: {0}. Actualización disponible: {1}.
Installed: {0} (up to date). ||| Instalado: {0} (actualizado).
Latest release: {0}. Click Install to download it. ||| Última versión: {0}. Pulsa Instalar para descargarla.
Input: {0} ||| Entrada: {0}
Output: {0} ||| Salida: {0}
■  Stop Game ||| ■  Detener juego
Updated ||| Actualizado
Updated: {0} ||| Actualizado: {0}
1 level down ||| 1 nivel menos
2 levels down ||| 2 niveles menos
boost ||| impulso
full ||| completo
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimental)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Borrado. Los botones de este runner personalizado están desactivados hasta que se configure una URL de GitHub.
Saved: {0} ||| Guardado: {0}
This runner has no console selection. ||| Este runner no tiene selección de consola.
the latest release has no darner.exe. ||| la última versión no tiene darner.exe.
the latest release has no {0}. ||| la última versión no tiene {0}.
the latest release has no {0}. Use the Releases page. ||| la última versión no tiene {0}. Usa la página de versiones.
Foxhound.exe was not found in the zip. ||| No se encontró Foxhound.exe en el zip.
Installed in {0} ||| Instalado en {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| La versión instalada es desconocida. Última versión: {0}. Pulsa Instalar para obtenerla.
Add variable ||| Añadir variable
No GitHub URL set yet. Set it in Custom Runners above. ||| Aún no hay URL de GitHub. Configúrala en Runners personalizados arriba.
Exe runs ||| El exe se ejecuta
First frame ||| Primer fotograma
Main menu ||| Menú principal
In the world ||| En el mundo
Playable ||| Jugable
Complete ||| Completo
Groundwork ||| Trabajo previo
RT on ||| RT activado
RT off ||| RT desactivado
{n0} testers · {n1} with evidence ||| {n0} probadores · {n1} con evidencia
All files ||| Todos los archivos
1080p class: Series S (lightest) ||| Clase 1080p: Series S (la más ligera)
1440p: Series X (tested) ||| 1440p: Series X (probado)
4K: Series X profile ||| 4K: perfil de Series X
Fullscreen (borderless) ||| Pantalla completa (sin bordes)
Borderless window ||| Ventana sin bordes
Window with a title bar ||| Ventana con barra de título
30 fps (the title's own) ||| 30 fps (el propio del juego)
60 fps (experimental) ||| 60 fps (experimental)
Detail on demand ||| Detalle bajo demanda
All detail loaded ||| Todo el detalle cargado
Normal ||| Normal
Above normal ||| Por encima de lo normal
Profile 1 ||| Perfil 1
Profile 2 ||| Perfil 2
Profile 3 ||| Perfil 3
Profile 4 ||| Perfil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| El tamaño de render propio del juego como parte del tamaño de salida; mientras DLSS o FSR escalan, se usa su tamaño en su lugar. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Calidad de las sombras de las luces locales. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Permite que el juego ejecute trabajo en su cola de cómputo asíncrono. Se aplica de inmediato.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Resolución de las texturas decorativas, como desplazamiento de potencia de dos hacia abajo. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Texture detail distance scale, all textures. Takes effect at once. ||| Escala de distancia del detalle de texturas, todas las texturas. Se aplica de inmediato.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Escala de distancia del detalle de texturas, materiales de alto detalle. Se aplica de inmediato.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Escala de distancia del detalle de texturas, materiales de detalle medio. Se aplica de inmediato.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Escala de distancia del detalle de texturas, materiales de bajo detalle. Se aplica de inmediato.
Texture detail distance scale, buildings. Takes effect at once. ||| Escala de distancia del detalle de texturas, edificios. Se aplica de inmediato.
Texture detail distance scale, objects. Takes effect at once. ||| Escala de distancia del detalle de texturas, objetos. Se aplica de inmediato.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos de alto detalle. Se aplica de inmediato.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos de alto detalle sin padre. Se aplica de inmediato.
Texture detail distance scale, distant models. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos lejanos. Se aplica de inmediato.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos lejanos, nivel 1. Se aplica de inmediato.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos lejanos, nivel 2. Se aplica de inmediato.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos lejanos, nivel 3. Se aplica de inmediato.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Escala de distancia del detalle de texturas, modelos lejanos, nivel 4. Se aplica de inmediato.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Mejoras de detalle de textura que el streamer hace como máximo por fotograma. Se aplica de inmediato.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Resolución de los destellos de lente, como división de potencia de dos de la pantalla. Se aplica de inmediato.
Highest texture quality of people. Takes effect at once. ||| Calidad de textura más alta de las personas. Se aplica de inmediato.
Highest texture quality of people's props. Takes effect at once. ||| Calidad de textura más alta de los objetos de las personas. Se aplica de inmediato.
Lets the title use its transfer queues. Takes effect at once. ||| Permite que el juego use sus colas de transferencia. Se aplica de inmediato.
Highest texture quality of vehicles. Takes effect at once. ||| Calidad de textura más alta de los vehículos. Se aplica de inmediato.
Vehicles in high detail at once. Takes effect at once. ||| Vehículos con alto detalle a la vez. Se aplica de inmediato.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching de los efectos volumétricos a resolución sin límite. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
Highest texture quality of weapons. Takes effect at once. ||| Calidad de textura más alta de las armas. Se aplica de inmediato.
  by ReTerryDavis ||| por ReTerryDavis
  by readmet3xt-lab ||| por readmet3xt-lab
  by recklessfish ||| por recklessfish
Top 10 of The race, from  ||| Top 10 de The race, desde
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Desenfoque de movimiento del juego. Se aplica de inmediato: el juego vuelve a crear sus recursos de renderizado.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma de la imagen; 2,4 con el valor predeterminado del juego de 15 (gamma x 0,0533 + 1,6). Se aplica de inmediato.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Una tasa de fotogramas que el juego mantiene junto al límite; no se encontró ningún lector. Se aplica de inmediato.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Una segunda intensidad de nitidez, de la parte avanzada; no se encontró ningún lector. Se aplica de inmediato.
Installed in {0} (release {1}) ||| Instalado en {0} (versión {1})
Only Install "Update" if you have a full build! ||| Solo instala "Update" si tienes una versión completa.
Export/Import Save ||| Exportar/Importar guardado
Export Save ||| Exportar guardado
Import Save ||| Importar guardado
Choose the runner whose save you want to export. ||| Elige el runner cuyo guardado quieres exportar.
No installed runner has a saves folder yet. ||| Ningún runner instalado tiene todavía una carpeta de guardados.
Exported {0}. ||| Exportado {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| No selecciones una subcarpeta ni una carpeta superior de la carpeta de guardados. Debes seleccionar la carpeta de guardados en sí.
Name this save ||| Nombra este guardado
Give the save a name: ||| Dale un nombre al guardado:
A save with this name already exists. ||| Ya existe un guardado con este nombre.
Imported {0}. ||| Importado {0}.
Export failed: {0} ||| Error al exportar: {0}
Import failed: {0} ||| Error al importar: {0}
The folder must be named "saves". Choose the saves folder itself. ||| La carpeta debe llamarse "saves". Elige la carpeta de guardados en sí.
The name contains characters that are not allowed in a file name. ||| El nombre contiene caracteres no permitidos en un nombre de archivo.
Choose folder ||| Elegir carpeta
MFG Unlocker for Nvidia ||| MFG Unlocker para Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Desbloquea Multi Frame Generation para tarjetas Nvidia. ¡NO funciona en tarjetas AMD!
Install MFG Unlocker into: ||| Instalar MFG Unlocker en:
Could not read the MFG Unlocker release page: {0} ||| No se pudo leer la página de versiones de MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| La versión más reciente no tiene el zip de MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| No se pudieron leer las versiones de MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| No se encontró ninguna versión de MFG Unlocker con zip.
Choose an MFG Unlocker version to download: ||| Elige una versión de MFG Unlocker para descargar:
Install an older MFG Unlocker ||| Instalar una versión anterior de MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| ¿Eliminar MFGUnlocker.dll de: {0}? Los demás mods no se tocan.
Could not install MFG Unlocker: {0} ||| No se pudo instalar MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| El zip no tiene MFGUnlocker.dll.
(newest) ||| (más reciente)
Select Version (+ Pre-Release) ||| Elegir build (todos)
Stable Last ||| Última estable
Controller Navigation: ON ||| Navegación con mando: ON
Controller Navigation: OFF ||| Navegación con mando: OFF
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense (USB o Bluetooth). Usa la cruceta o el stick izquierdo para moverte, A/× para seleccionar, B/○ para volver, LB/RB o L1/R1 para cambiar de página y Start/Options para la partida rápida. Se pausa durante el juego.
Delete the selected local save. GitHub saves cannot be deleted. ||| Elimina el save local seleccionado. Los saves de GitHub no se pueden eliminar.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Solo se pueden eliminar los saves locales. Los saves de GitHub no se modifican.
Delete this local save? This cannot be undone. ||| ¿Eliminar este save local? No se puede deshacer.
Could not delete the save: {0} ||| No se pudo eliminar el save: {0}
Deleted {0}. ||| Eliminado {0}.
Quit ||| Salir
Quit Americas Launcher? ||| ¿Salir de Americas Launcher?
Game ||| Juego
Runners & Storage ||| Runners y almacenamiento
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Revisa folders.txt y completa cualquier traslado de carpeta pendiente en Darner. Después, actualiza la página.
Check the Vodka data folder in Launch Options before managing saves. ||| Comprueba la carpeta de datos de Vodka en las opciones de inicio antes de gestionar las partidas.
Limit startup update checks to once every 10 hours ||| Buscar actualizaciones al iniciar como máximo cada 10 horas
Uninstall Darner… ||| Desinstalar Darner…
Uninstall ReVIctory… ||| Desinstalar ReVIctory…
Saves, data and mods are kept by default. ||| Por defecto se conservan las partidas, los datos y los mods.
Delete only {0}? Other files are kept. ||| ¿Eliminar solo {0}? Se conservarán los demás archivos.
Remove {0} and its local files? The game folder is kept. ||| ¿Eliminar {0} y sus archivos locales? Se conservará la carpeta del juego.
Clear this box to also delete saves, data and mods. ||| Desmarca la casilla para eliminar también las partidas, los datos y los mods.
Keep saves, data and mods ||| Conservar partidas, datos y mods
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| ¿Eliminar solo bin\larp.exe? Se conservarán los demás archivos de esta carpeta personalizada.
Launcher updates ||| Actualizaciones del launcher
Yes ||| Sí
No ||| No
Folders ||| Carpetas
soon ||| pronto
Update Available ||| Actualización disponible
Launcher Language ||| Idioma del launcher
Show Runners Name: ON ||| Mostrar nombre del runner: ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Muestra el nombre del runner en Discord mientras un juego está en ejecución. Desactívalo para mostrar solo GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / caché compartida de CNF
Pipeline / shared cache for Original CNF ||| Pipeline / caché compartida de Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / caché compartida de Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / caché compartida de Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Muestra el estado de Americas Launcher en Discord mientras el lanzador está abierto.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Muestra el nombre de la compilación activa en Discord mientras un juego está en ejecución. Desactívalo para mostrar solo GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Si Seguridad de Windows muestra una alerta sobre Original CNF, mantén el archivo bloqueado. Comprueba el origen de la descarga y pide a los responsables del runner que revisen la alerta antes de ejecutarlo.
Mods for CNF may not work yet. This has not been tested. ||| Los mods de CNF puede que aún no funcionen. No se ha probado.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. El ID del título es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Aún no se encuentra. Inicia CNF una vez para que se cree la carpeta data\TITLE_ID\saves y luego pulsa Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Aún no se encuentra. Inicia CNF una vez para que se cree la carpeta data\TITLE_ID y vuelve a abrir esta página.
Play Series S ||| Jugar Series S
Play Series X ||| Jugar Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Aquí están las direcciones de GitHub de los runners. Haz clic en un runner para abrir su página en el navegador.
Which runner's saves do you want to bring back? ||| ¿De qué runner quieres recuperar las partidas?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Todavía no hay una copia saves.old que restaurar. Se crea la primera vez que pulsas Install.
Restore the original saves for {0}? ||| ¿Quieres restaurar las partidas originales de {0}?
The oldest backup is from {0}. ||| La copia de seguridad más antigua es del {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Las partidas actuales se moverán a saves.replaced y sustituirán cualquier copia anterior que haya allí.
Re-Saved: {0}. ||| Restaurado: {0}.
Installed {0} into {1}. ||| Instalado {0} en {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Primero inicia {0} una vez, para que se cree su carpeta de partidas (data\<TITLE_ID>\saves). No se instaló nada allí.
Choose a save in the list first. ||| Primero elige una partida de la lista.
Loading saves... ||| Cargando partidas...
No saves in the list yet. ||| Todavía no hay partidas en la lista.
Wait until CNF has finished. ||| Espera a que CNF termine.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Primero define la Game Folder en Ajustes. Con ella se escribe game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install descarga larp.zip, lo extrae y escribe game-dir.txt con tu Game Folder. Play ejecuta series-s.cmd o series-x.cmd.
Downloads the newest larp.zip. ||| Descarga el larp.zip más reciente.
Different build ||| Otra compilación
Installed build: {0}. Use Install to switch to {1}. ||| Compilación instalada: {0}. Usa Instalar para cambiar a {1}.
Install save ||| Instalar partida
(applied) ||| (aplicado)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Se borrarán victory.exe y toda la carpeta {0}, incluidos sus ajustes, caché y partidas. ¿Continuar?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Se borrarán darner.exe y toda la carpeta {0}, incluidos sus ajustes, caché, archivos de NVIDIA y las partidas de Darner. ¿Continuar?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| ¿Borrar ViceX-Darner (vicex.dll y la carpeta vicex) de: {0}? Los demás mods no se tocan.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| ¿Borrar worldsmith.dll de: {0}? Los demás mods no se tocan.
Could not check for updates (offline?). ||| No se pudo buscar actualizaciones (¿sin conexión?).
Could not check the release page: {0} ||| No se pudo revisar la página de versiones: {0}
Could not delete everything about ReVIctory: {0} ||| No se pudo borrar todo sobre ReVIctory: {0}
Could not delete everything about darner: {0} ||| No se pudo borrar todo sobre darner: {0}
Could not delete everything: {0} ||| No se pudo borrar todo: {0}
Could not delete victory.exe: {0} ||| No se pudo borrar victory.exe: {0}
Could not install ViceX-Darner: {0} ||| No se pudo instalar ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| No se pudo instalar World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| No se pudieron cargar las versiones de CNF: {0}
Could not load the ReVIctory releases: {0} ||| No se pudieron cargar las versiones de ReVIctory: {0}
Could not load the fix releases: {0} ||| No se pudieron cargar las versiones del fix: {0}
Could not load the other releases from the release page: {0} ||| No se pudieron cargar las demás versiones de la página: {0}
Could not load the saves list: {0} ||| No se pudo cargar la lista de partidas: {0}
Could not make the saves.old backup: {0} ||| No se pudo crear la copia saves.old: {0}
Could not open the file: {0} ||| No se pudo abrir el archivo: {0}
Could not read the CNF release page: {0} ||| No se pudo leer la página de versiones de CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| No se pudo leer la página de versiones de ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| No se pudo leer la página de versiones de World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| No se pudieron leer las versiones del fix: {0}
Could not start Foxhound.exe: {0} ||| No se pudo iniciar Foxhound.exe: {0}
Could not start darner.exe: {0} ||| No se pudo iniciar darner.exe: {0}
Re-Save failed: {0} ||| Falló Re-Save: {0}
Failed to delete Darner cache: {0} ||| No se pudo borrar la caché de Darner: {0}
Failed to delete the CNF cache: {0} ||| No se pudo borrar la caché de CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Los cambios se guardan en {0} al instante. Algunos se aplican en el próximo inicio.
Not written: {0} ||| No se guardó: {0}
Install failed (is the game still running?): {0} ||| Falló la instalación (¿el juego sigue abierto?): {0}
Delete failed (is the game still running?): {0} ||| Falló el borrado (¿el juego sigue abierto?): {0}
Downloading larp.zip... ||| Descargando larp.zip...
Downloading victory.exe... ||| Descargando victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Descarga el leila.exe más reciente en la carpeta que elijas.
Downloads the newest victory.exe. ||| Descarga el victory.exe más reciente.
Deletes the victory.exe in the game folder. ||| Borra el victory.exe de la carpeta del juego.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Borra victory.exe y la carpeta revictory en %LOCALAPPDATA% (ajustes, caché, partidas).
Install darner.exe first (Install last or Install old). ||| Instala primero darner.exe (Install last o Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last descarga el victory.exe más reciente. Install old te deja elegir cualquier versión.
No Windows fix was found in the releases. ||| No se encontró ningún fix para Windows en las versiones.
No darner.exe is in that folder yet. Click Install to download it there. ||| Todavía no hay darner.exe en esa carpeta. Haz clic en Install para descargarlo allí.
No releases with a larp.zip were found. ||| No se encontraron versiones con larp.zip.
No releases with a leila.exe were found. ||| No se encontraron versiones con leila.exe.
No releases with a victory.exe were found. ||| No se encontraron versiones con victory.exe.
Open Release ||| Abrir versión
Open this build's test report on portwatch-vi.xyz ||| Abre el informe de prueba de esta compilación en portwatch-vi.xyz
Open this project's repository ||| Abre el repositorio del proyecto
Opens portwatch-vi.xyz in your browser to report a test. ||| Abre portwatch-vi.xyz en tu navegador para informar de una prueba.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Elige un victory.exe que hayas puesto tú mismo. Cuenta como descargado; si ninguna versión coincide, su versión aparece como desconocida.
Pick an earlier release of leila.exe. ||| Elige una versión anterior de leila.exe.
Pick any ReVIctory release. ||| Elige cualquier versión de ReVIctory.
Pick any release. ||| Elige cualquier versión.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Elige la carpeta donde está darner.exe (la carpeta con el exe del juego). No se descarga nada.
Stop the game before deleting ReVIctory. ||| Cierra el juego antes de borrar ReVIctory.
Stop the game before deleting victory.exe. ||| Cierra el juego antes de borrar victory.exe.
The file must be victory.exe. ||| El archivo debe ser victory.exe.
Wait until victory.exe has finished. ||| Espera a que victory.exe termine.
Choose the victory.exe you added yourself ||| Elige el victory.exe que añadiste tú
Checking victory.exe against all releases... ||| Comprobando victory.exe con todas las versiones...
Choose a release of leila.exe to download: ||| Elige una versión de leila.exe para descargar:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Elige la carpeta para leila.exe (Leila configura su carpeta del juego al primer inicio)
Closest effort to playable ||| Lo más cercano a jugable
CNF Mods Folder ||| Carpeta de mods de CNF
CNF Save folder ||| Carpeta de partidas de CNF
Install "{0}" into: ||| Instalar "{0}" en:
Top 10 of The race, from ||| Top 10 de The race, desde
The options of the game's F10 menu. Each change is written to settings.ini. ||| Las opciones del menú F10 del juego. Cada cambio se guarda en settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 muestra el panel de rendimiento (tasa de fotogramas y tiempo, memoria); F10 el menú de ajustes: el reescalador (DLSS o FSR) con su modo y nitidez, la generación de fotogramas (con DLSS o FSR) y Reflex, que se mantienen para el próximo inicio.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Solo en el primer inicio: CNF compila shaders; puede tardar decenas de minutos (unos 30–40 min en una tarjeta de 16 GB); las cargas son lentas, no lo cierres. Si la pantalla queda gris/inactiva tras compilar, pulsa Enter en la ventana del juego una vez.
FSR 4 (experimental) ||| FSR 4 (experimental)
Frame rate ||| TASA DE FOTOGRAMAS
Graphical fidelity ||| Fidelidad gráfica
Memory use ||| Uso de memoria
GPU: N/A ||| GPU: N/D
Game executable (*.exe) ||| Ejecutable del juego (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} dibuja el tamaño de entrada y lo escala hasta la salida.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} dibuja este tamaño y lo escala a 1080p.
by {0} ||| por {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt aún no existe. Inicia Darner una vez: el juego lo crea.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| No se pudo conectar con git.gtahub.st. Es posible que el sitio esté bloqueado en tu red o no esté disponible en este momento. Revisa tu conexión a internet (o prueba otra red) e inténtalo de nuevo.
Check manually added CNF ||| Comprobar CNF añadido manualmente
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Elige una carpeta CNF-Larp que hayas puesto tú mismo. Las actualizaciones, la caché compartida y las partidas usarán esa carpeta.
Move CNF folder ||| Mover carpeta de CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Descarga el worldsmith.dll más reciente.
Original CNF Mods Folder ||| Carpeta de mods de Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Los mods de Original CNF todavía no funcionan. No se ha probado.
Larpcity (Community) Mods Folder ||| Carpeta de mods de Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Carpeta de mods dentro de la carpeta de Community CNF-Larp. El lanzador la crea si falta. La carpeta no se puede cambiar aquí.
Larp-AMD Mods Folder ||| Carpeta de mods de Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Carpeta de mods dentro de la carpeta de Larp-AMD. El lanzador la crea si falta. La carpeta no se puede cambiar aquí.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instala worldsmith.dll en los runners que elijas: Darner, VIctory Based Runners, Vodka, Community CNF-Larp y Larp-AMD. Original CNF no está incluido.
Choose a World Smith Trainer VI version to download: ||| Elige una versión de World Smith Trainer VI para descargar:
Install an older World Smith Trainer VI ||| Instalar una versión anterior de World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| No se pudieron leer las versiones de World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| No se encontró ninguna versión de World Smith Trainer VI con worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  CNF original
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Carpeta de guardados de CNF original
Larpcity (Community) save folder ||| Carpeta de guardados de CNF-Larp de la comunidad
Phone photos ||| Fotos del teléfono
Export PNG ||| Exportar PNG
No phone photos found. Choose the game's storage folder. ||| No se encontraron fotos. Elige la carpeta storage del juego.
Cannot read this folder. Choose the game's storage folder. ||| No se puede leer la carpeta. Elige la carpeta storage del juego.
Cannot read this photo. Try another file or refresh. ||| No se puede leer la foto. Prueba con otro archivo o actualiza la lista.
Could not export. Choose a new PNG file name. ||| No se pudo exportar. Elige un nombre nuevo para el archivo PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| El juego podría ignorar los archivos de la segunda carpeta saves. Haz una copia de seguridad de ambas carpetas antes de hacer cambios.
Gimzzy save folder ||| Carpeta de guardados de Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Aún no se encuentra. Inicia Gimzzy una vez para que se cree la carpeta data\TITLE_ID\saves y luego pulsa Refresh.
Achievements ||| Logros
Only IDs and progress recorded on this PC are available. ||| Solo se muestran los identificadores y el progreso registrados en este equipo.
Recorded {0} · Completed {1} ||| Registrados {0} · Completados {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Aún no hay progreso local. LarpCity v1.3.1 y versiones anteriores no registran logros.
Some records could not be read. Check the data folder and refresh. ||| No se pudieron leer algunos registros. Comprueba la carpeta de datos y actualiza la lista.
Choose data folder ||| Elegir carpeta de datos
Larp-AMD save folder ||| Carpeta de guardados de Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente en la carpeta CNF-Larp-Community: data\<TITLE_ID>\saves. El ID del título es diferente en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente en la carpeta CNF-Larp-AMD: data\<TITLE_ID>\saves. El ID del título es diferente en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descarga la versión zip de git.gtahub.st/github/iceboerg00--larp-amd, luego ejecuta configure.cmd en el registro de abajo. Play ejecuta series-s.cmd o series-x.cmd.
Original CNF ||| CNF original
original CNF build ||| compilación original de CNF
Community CNF-Larp ||| CNF-Larp de la comunidad
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp comunitario para GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descarga la versión nvidia-FULL o amd-FULL de github.com/larpcity/larp, luego ejecuta configure.cmd en el registro de abajo. Play ejecuta series-s.cmd o series-x.cmd.
Broken for now. It will be fixed later. ||| Por ahora está roto. Se arreglará más adelante.
Please continue from the log below. ||| Continúe desde el registro de abajo.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install descarga larp.zip, lo extrae y luego ejecuta configure.cmd en el registro de abajo. Play ejecuta series-s.cmd o series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Primero define la Game Folder en Ajustes. configure.cmd la pide como primera pregunta.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Descárguelo manualmente y configúrelo eligiendo la carpeta de CNF con el icono de engranaje arriba a la derecha.
(please extract the file from the zip) ||| (primero extraiga el archivo del zip)
Set default folder ||| Usar carpeta predeterminada
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Volver a usar la carpeta estándar de CNF-Larp en AppData. Los archivos no se mueven.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Mueve toda la carpeta CNF-Larp a otro lugar. Las actualizaciones, la caché compartida y las partidas usarán el nuevo lugar.
Choose the CNF-Larp folder ||| Elige la carpeta CNF-Larp
Choose where to move CNF-Larp ||| Elige dónde mover CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Esta carpeta no parece CNF-Larp. Elige la carpeta que contiene bin\larp.exe, series-s.cmd o series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| La carpeta CNF-Larp se moverá a otro lugar. Moverla puede romper ajustes del sistema que apuntan a la carpeta antigua, por ejemplo accesos directos o enlaces. ¿Continuar con cuidado?
CNF is not installed here, so there is nothing to move. ||| CNF no está instalado aquí, así que no hay nada que mover.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Ya existe una carpeta CNF-Larp en {0}. Elige otro lugar.
Could not move CNF-Larp: {0} ||| No se pudo mover CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp se movió a: {0}
Pick a place outside the CNF-Larp folder. ||| Elige un lugar fuera de la carpeta CNF-Larp.
Preparing the move... ||| Preparando el traslado...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Moviendo CNF-Larp: {0}% ({1} de {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Se encuentra automáticamente en la carpeta CNF-Larp: data\<TITLE_ID>\saves. El ID del título es distinto en cada ordenador, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| La carpeta de mods dentro de la carpeta CNF-Larp. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
  by ReTerryDavis ||| por ReTerryDavis
  by TrustNo1-Coder |||   por TrustNo1-Coder
  by readmet3xt-lab ||| por readmet3xt-lab
  by recklessfish ||| por recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Añadir carpeta local
CNF-Larp was copied to  ||| CNF-Larp se copió en 
Change Console ||| Cambiar consola
Choose the Game Folder and the Game Executable in Settings first. ||| Primero elige la carpeta del juego y el ejecutable del juego en Ajustes.
Cool Start failed:  ||| Error en Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start eliminará todos los runners instalados (Victory / XCL), la caché de pipeline/shaders y restablecerá los archivos locales de Americas Launcher.\n\n¿Seguro que quieres empezar de cero?
Could not check the release page:  ||| No se pudo comprobar la página de versiones: 
Could not delete darner.exe:  ||| No se pudo eliminar darner.exe: 
Could not delete everything about ReVIctory:  ||| No se pudo eliminar todo lo relacionado con ReVIctory: 
Could not delete everything about darner:  ||| No se pudo eliminar todo lo relacionado con darner: 
Could not delete everything:  ||| No se pudo eliminar todo: 
Could not delete victory.exe:  ||| No se pudo eliminar victory.exe: 
Could not install World Smith Trainer VI:  ||| No se pudo instalar World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| No se pudieron cargar las demás versiones de la página de versiones: 
Could not make the saves.old backup:  ||| No se pudo crear la copia de seguridad saves.old: 
Could not move CNF-Larp:  ||| No se pudo mover CNF-Larp: 
Could not move everything:  ||| No se pudo mover todo: 
Could not move the file:  ||| No se pudo mover el archivo: 
Could not open browser:  ||| No se pudo abrir el navegador: 
Could not open the file:  ||| No se pudo abrir el archivo: 
Could not open the folder:  ||| No se pudo abrir la carpeta: 
Could not read the World Smith Trainer VI release page:  ||| No se pudo leer la página de versiones de World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| No se pudieron leer las versiones de World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| No se pudo renombrar la carpeta a CNF-Larp: 
Could not start darner.exe:  ||| No se pudo iniciar darner.exe: 
Data is fetched live from  ||| Los datos se obtienen en directo de
Delete everything in the mods folder of  ||| Eliminar todo el contenido de la carpeta mods de 
Delete worldsmith.dll from:  ||| Eliminar worldsmith.dll de: 
Export a save from this PC into a local zip, or import one back. ||| Exporta una partida guardada de este PC a un zip local, o importa una.
Export/Import ▾ ||| Exportar/Importar ▾
Failed to delete Darner cache:  ||| No se pudo eliminar la caché de Darner: 
Failed to delete pipeline cache:  ||| No se pudo eliminar la caché de pipeline: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automáticamente en la carpeta CNF-Larp: data\&lt;TITLE_ID&gt;\saves. El ID de título es distinto en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automáticamente en la carpeta CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. El ID de título es distinto en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automáticamente en la carpeta CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. El ID de título es distinto en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automáticamente: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. El ID de título es distinto en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automáticamente: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. El ID de título es distinto en cada equipo, así que el launcher lo busca por ti. La carpeta no se puede cambiar aquí.
Install failed:  ||| La instalación falló: 
Launch Options ||| Opciones de lanzamiento
Move folder ||| Mover carpeta
Shared saves ||| Partidas compartidas
Share progress across runners and keep each runner’s original saves. ||| Comparte el progreso entre runners y conserva las partidas originales de cada uno.
Sharing with {0} ||| Se comparte con {0}
Shared progress is kept. Turn on to resume or change runners. ||| Se conserva el progreso compartido. Activa la opción para reanudar o cambiar los runners.
Shared save folder ||| Carpeta de partidas compartidas
View saves ||| Ver partidas
Choose runners ||| Elegir runners
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Elige al menos dos runners para el mismo juego. Se copiarán todas las partidas del runner de inicio.
Use compatible save versions. The launcher does not merge or convert saves. ||| Usa versiones de partidas compatibles. El lanzador no combina ni convierte las partidas.
Start here ||| Empezar aquí
Turn on ||| Activar
Resume shared saves ||| Reanudar partidas compartidas
Choose at least two runners. Progress made while sharing was off stays separate. ||| Elige al menos dos runners. El progreso conseguido mientras la opción estaba desactivada se mantiene separado.
Resume ||| Reanudar
No readable saves ||| No hay partidas legibles
Different game title. ||| Juego distinto.
Start two runners for the same game and save in at least one of them. ||| Inicia dos runners para el mismo juego y guarda una partida en al menos uno de ellos.
Last saved by {0} ||| Último guardado con {0}
Unknown runner ||| Runner desconocido
Restore each runner’s original saves? Shared progress will stay in this folder. ||| ¿Restaurar las partidas originales de cada runner? El progreso compartido se conservará en esta carpeta.
Could not read shared saves. Check the folder and refresh. ||| No se pudieron leer las partidas compartidas. Comprueba la carpeta y actualiza la vista.
Finish the interrupted move or restore before playing. ||| Completa el traslado o la restauración interrumpidos antes de jugar.
Turn off sharing to finish restoring the original saves. ||| Desactiva el uso compartido para terminar de restaurar las partidas originales.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows no pudo cambiar la carpeta de partidas de {0}. Cierra las pestañas del Explorador de archivos y las aplicaciones que estén usando las carpetas de partidas o sus subcarpetas y vuelve a intentarlo.
Close the game and wait for save or folder operations to finish first. ||| Cierra el juego y espera a que terminen las operaciones con las partidas o carpetas.
The selected runner folder or its shared link changed. ||| La carpeta del runner seleccionado o su enlace compartido ha cambiado.
A saved original already exists. ||| Ya existe una copia del original.
Shared save backups ||| Copias de partidas compartidas
Move back to the default folder ||| Volver a la carpeta predeterminada
Move shared saves to this folder? ||| ¿Mover las partidas compartidas a esta carpeta?
Private saves and backup history will stay where they are. ||| Las partidas privadas y el historial de copias de seguridad permanecerán en su ubicación actual.
Restore the shared backup from {0}? ||| ¿Restaurar la copia compartida del {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Se sustituirá el progreso compartido de todos los ejecutores participantes. Primero se verificará una copia de seguridad. Las partidas privadas se mantendrán intactas.
Shared saves and the best independent save each get {0} backup slots. ||| Hay {0} espacios para las partidas compartidas y otros tantos para la mejor partida independiente.
New ||| Nueva
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Aún no encontrado. Inicia CNF una vez para que se cree su carpeta data\\TITLE_ID\\saves y luego pulsa Actualizar.
Open this runner's GitHub page in your browser. ||| Abre la página de GitHub de este runner en tu navegador.
Please select the required information from the log. ||| Selecciona la información necesaria del registro.
Re-Save brings back the saves from before Install for:  ||| Re-Save recupera las partidas de antes de la instalación de: 
Re-Save failed:  ||| Error en Re-Save: 
Setup completed. ||| Configuración completada.
Some files could not be deleted:\n ||| No se pudieron eliminar algunos archivos:\n
Start  ||| Iniciar 
Streamline folder (bin\\x64) ||| Carpeta Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| La versión de consola que elijas aquí se guardará, y los siguientes inicios lanzarán directamente la consola seleccionada. Puedes cambiar esta opción más tarde desde los ajustes de la esquina superior derecha de Quick Play.
The folder must be named \ ||| La carpeta debe llamarse \
This deletes darner.exe and the whole folder  ||| Esto elimina darner.exe y toda la carpeta 
This deletes victory.exe and the whole folder  ||| Esto elimina victory.exe y toda la carpeta 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Esta carpeta no parece CNF-Larp. Elige la carpeta que contiene bin\\larp.exe, series-s.cmd o series-x.cmd.
Top 10 of The race, from  ||| Top 10 de The race, desde
Wait until the CNF runner has finished, then delete it. ||| Espera a que el runner CNF termine y luego elimínalo.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Tu partida actual se conservó en una carpeta de copia llamada saves.old, junto a la carpeta saves, para: 
Your own extra arguments and environment variables for each runner. ||| Tus propios argumentos adicionales y variables de entorno para cada runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe debe descargarse en la carpeta donde están tus archivos del juego y el exe del juego 
Adding OptiScaler will be available from the mod list. ||| La opción de añadir OptiScaler estará disponible en la lista de mods.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Configuración más sencilla: se añadirá una guía de inicio para que los nuevos usuarios empiecen más rápido.
•  Larp-AMD in CNF ||| •  Larp-AMD en CNF
•  Larpcity in CNF ||| •  Larpcity en CNF
•  Original CNF in CNF ||| •  CNF original en CNF
Quick Play will be more useful and better looking. ||| Quick Play será más útil y tendrá mejor aspecto.
The Mods section will be improved and its mod list expanded. ||| La sección de Mods se mejorará y su lista de mods se ampliará.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Se añadirán los runners Vodka, Larp-dilih y Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| ¿Quieres un nuevo idioma en el launcher? Envía tu solicitud a través del enlace de Preguntas y solicitudes, abajo a la izquierda.
Add Custom Runner ||| Añadir Custom Runner
Add to favourites ||| Añadir a favoritos
Remove from favourites ||| Quitar de favoritos
Remove this custom runner? ||| ¿Quitar este Custom Runner?
Open page ||| Abrir página
Installed ||| Instalado
Has its own page: Launch > {0} ||| Tiene su propia página: Lanzar > {0}
Settings on its own page ||| Ajustes en su propia página
Open its page: settings, updates and the log. ||| Abre su página: ajustes, actualizaciones y el registro.
Game Settings ||| Ajustes del juego
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| La versión de consola que elijas aquí se guardará, y los siguientes inicios lanzarán directamente la consola seleccionada. Puedes cambiar esta opción más tarde desde los ajustes de la esquina superior derecha de Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Abre la página de GitHub de Vodka en el navegador.
Select Version ||| Elegir versión
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Elige cualquier versión de GitHub, incluidas las preliminares. Se descarga y compila su commit.
Checks whether a newer release or commit is available. ||| Comprueba si hay una versión o un commit más reciente.
New source is downloaded. Build it to get vodka.exe. ||| Se descargó código nuevo. Compílalo para obtener vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Solo en el primer inicio: Vodka compila los shaders — puede tardar decenas de minutos (unos 30–40 min en una tarjeta de 16 GB); las cargas son lentas, no lo cierres. Si la pantalla se queda gris o inactiva tras compilar, pulsa Enter una vez en la ventana del juego.
Larpcity in Larp Based ||| Larpcity en Larp Based
Original CNF in Larp Based ||| CNF original en Larp Based
Larp-AMD in Larp Based ||| Larp-AMD en Larp Based
Built from source (Stable or Select Version) ||| Compilado desde el código (estable o versión elegida)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF basado en Larp
Vodka Mods Folder ||| Carpeta de mods de Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| La carpeta de mods dentro de la carpeta de Vodka (%LOCALAPPDATA%\larp\mods por defecto). Vodka carga todos los .dll y .asi que contiene en el siguiente inicio. También carga los mods de la carpeta mods junto a vodka.exe, que no se muestra aquí. La carpeta no se puede cambiar aquí.
Gimzzy Mods Folder ||| Carpeta de mods de Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| La carpeta de mods dentro de la carpeta de Gimzzy. El launcher no la crea. La carpeta no se puede cambiar aquí.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy todavía no carga mods. Los archivos de esta carpeta no tienen efecto.
Pipeline / shared cache for Vodka ||| Caché de pipeline / compartida para Vodka
Interface size ||| Tamaño de la interfaz
# Play time
Play time ||| Tiempo de juego
No play time yet. It is counted from Play until the game closes. ||| Aún no hay tiempo de juego. Se cuenta desde Jugar hasta que se cierra el juego.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| menos de un minuto
Played: {0} ||| Jugado: {0}
In all: {0} ||| En total: {0}
Running now ||| En ejecución ahora
Last played {0} ||| Última partida {0}
Played {0} this time, {1} in all. ||| Jugaste {0} esta vez, {1} en total.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Quick Play aún no está configurado. Configúralo primero en Inicio.
{0} is not installed. Install it on the Larp Based page first. ||| {0} no está instalado. Instálalo primero en la página Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} no está instalado. Instálalo primero en el launcher.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| No hay ningún runner llamado '{0}'. Usa cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay o el id de un runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Únete a nuestro Discord para recibir ayuda
# Portwatch Mods
Browse Portwatch mods ||| Explorar mods de Portwatch
Portwatch Mods ||| Mods de Portwatch
Search mods or creators ||| Buscar mods o creadores
All categories ||| Todas las categorías
Most liked ||| Más populares
Newest ||| Más recientes
Mod menus ||| Menús de mods
Script hooks ||| Hooks de scripts
Graphics ||| Gráficos
Fun ||| Diversión
Multiplayer ||| Multijugador
Launchers ||| Lanzadores
Other ||| Otros
Choose a runner ||| Elige un runner
No eligible runners ||| Sin runners compatibles
Only reported working ||| Solo los que funcionan según los usuarios
Creator’s page ↗ ||| Página del creador ↗
Compatibility ||| Compatibilidad
Positive reports / total reports ||| Informes positivos / total de informes
No compatibility reports yet. ||| Aún no hay informes de compatibilidad.
Reported working ||| Funciona según los usuarios
No reports for this runner. Check compatibility with the creator. ||| No hay informes para este runner. Consulta la compatibilidad con el creador.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilidad incierta. Consulta las instrucciones del creador.
Choose a runner in the built-in installer. ||| Elige un runner en el instalador integrado.
Follow the creator’s setup instructions for this project. ||| Sigue las instrucciones del creador para este proyecto.
Install a supported runner, then refresh. ||| Instala un runner compatible y actualiza la lista.
Choose a runner to review the install. ||| Elige un runner para revisar la instalación.
Open installer ||| Abrir el instalador
Review install ||| Revisar instalación
View project ||| Ver proyecto
Review installation ||| Revisar instalación
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instala solo mods de creadores de confianza. Los mods pueden ejecutar código al iniciar el runner.
Files to add ||| Archivos que se añadirán
Existing files will not be replaced. ||| No se reemplazarán los archivos existentes.
VIctory runners share their mods folder. ||| Los runners de VIctory comparten la carpeta de mods.
No matching mods. Try a different search or filter. ||| No se encontraron mods. Cambia la búsqueda o el filtro.
See the creator’s page for details. ||| Consulta los detalles en la página del creador.
Loading Portwatch mods… ||| Cargando mods de Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Los informes en directo no están disponibles. Se muestra el catálogo publicado por Portwatch.
Could not load the Portwatch catalog. ||| No se pudo cargar el catálogo de Portwatch.
Checking the latest release… ||| Comprobando la última versión…
Choose the release file for your runner. ||| Elige el archivo de la versión para tu runner.
Downloading and checking files… ||| Descargando y comprobando los archivos…
Installing… ||| Instalando…
Cancelled. ||| Cancelado.
The request timed out. Try again. ||| Se agotó el tiempo de espera. Inténtalo de nuevo.
No published release was found. Open the creator’s page. ||| No se encontró ninguna versión publicada. Abre la página del creador.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| No se encontró un archivo compatible con SHA-256. Abre la página del creador.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Este paquete requiere una configuración especial. Consulta las instrucciones de instalación del creador.
The runner changed or is busy. Check the selection and try again. ||| El runner ha cambiado o está ocupado. Revisa la selección e inténtalo de nuevo.
This file already exists. No existing files will be replaced. ||| Este archivo ya existe. No se reemplazará ningún archivo existente.
Install VISE with the required plugins in this runner first. ||| Primero instala VISE con los complementos necesarios en este runner.
This package needs ViceHook in the runner’s mods folder. ||| Este paquete necesita ViceHook en la carpeta de mods del runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Este ASI necesita un único cargador identificable. Consulta las instrucciones del creador para VISE o ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| El SHA-256 no coincide con el de GitHub. No se instaló ningún archivo.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub está limitando las solicitudes. Inténtalo más tarde o abre la página del creador.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Este runner no tiene una carpeta de mods propia. Revisa los ajustes o sigue las instrucciones del creador.
Wait for the current operation or game to finish. ||| Espera a que termine la operación actual o el juego.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Añade un acceso directo a Steam que abre el lanzador. Steam debe estar cerrado mientras se añade.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Añade tu propia emisora a la rueda de radio: música local, YouTube, Plex o Spotify. Instalar ejecuta el instalador del autor para cada runner elegido (VISE también se instala si falta). Eliminar conserva tu música y tus ajustes. VISE también se elimina cuando ningún otro mod lo usa.
Allow Co-Op ||| Permitir Co-Op
Before you start the game, press Runtime and download the required files. ||| Antes de empezar el juego, pulsa Runtime y descarga los archivos necesarios.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Falta Direct3D Agility SDK. Descárgalo en Runtime para habilitar Jugar.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Descarga una compilación lista desde las releases de GitHub del repositorio. No se compila nada.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Descarga los archivos de runtime (DLSS, Streamline, FSR, ...) junto a vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Descarga los archivos de runtime que usa MiniXS, en su carpeta.
Downloads the newest release and runs its installer. ||| Descarga la versión más reciente y ejecuta su instalador.
Downloads the newest stable MiniXS.exe. ||| Descarga el MiniXS.exe estable más reciente.
Drop a runner folder to use it ||| Suelta una carpeta de runner para usarla
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Para Darner, activa los mods cuando se pidan durante la instalación. También puedes cambiar Cargar mods en Ajustes del juego → Otros ajustes → Herramientas. Reinicia el juego y pulsa F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automáticamente: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. El ID del título es distinto en cada equipo, así que el lanzador lo busca por ti. La carpeta no se puede cambiar aquí.
Game settings: to change the game's settings, press F10 in the game. ||| Ajustes del juego: para cambiar los ajustes del juego, pulsa F10 en el juego.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod de jugabilidad para VIctory, darner y los runners de larp. Al instalar pregunta para qué runner es.
Install Stable ||| Instalar estable
Install latest release ||| Instalar la última versión
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Controles de teclado y ratón para Vodka, mediante el instalador propio de la versión. Instalar descarga la versión más reciente y la verifica.
More runners will be added in the future. ||| Se añadirán más runners en el futuro.
Music folder ||| Carpeta de música
New Mods ||| Mods nuevos
Nothing is copied, moved or downloaded. ||| No se copia, mueve ni descarga nada.
Open the LarpCity error guide ||| Abrir la guía de errores de LarpCity
Pick any release, pre-releases included. ||| Elige cualquier versión, incluidas las preliminares.
Remove truekeys from Vodka ||| Eliminar truekeys de Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam muestra este nombre para el acceso directo de Americas Launcher. Pulsa Añadir tu runner a Steam de nuevo tras cambiarlo.
The commit of the latest GitHub release (recommended). ||| El commit de la última release de GitHub (recomendado).
The newest release with a Windows zip or exe. ||| La versión más reciente con un zip o exe para Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notificaciones de desbloqueo, una lista de progreso y la lista de logros al 100%. Instala Achievements.dll en los runners que elijas: Vodka, Community CNF-Larp, Larp-AMD y MiniXS. Pulsa F11 en el juego para ver la lista.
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
Changes are saved at once. The game reads most of them while it runs. ||| Los cambios se guardan al momento. El juego lee la mayoría mientras se ejecuta.
Choose a SumoNoir Achievements version to download: ||| Elige una versión de SumoNoir Achievements para descargar:
Choose a Custom Radio with Vise Mod version to download: ||| Elige una versión de Custom Radio with Vise Mod para descargar:
Choose the folder that has {0} ||| Elige la carpeta que contiene {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Elige la carpeta madre de los datos, la caché o la carpeta de mods de Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Cierra Steam primero y vuelve a intentarlo. Steam reescribe su archivo de accesos directos mientras se ejecuta, así que el cambio se perdería.
Close the game first, then install or remove truekeys. ||| Cierra el juego primero y luego instala o elimina truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Cierra el juego primero. No se puede restaurar una partida mientras un juego está en marcha.
Continue? ||| ¿Continuar?
Contributions ||| Contribuciones
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start terminó. Se conservaron tus exportaciones de partidas, datos, mods y carpetas personalizadas.
Could not download Kerosene:  ||| No se pudo descargar Kerosene: 
Could not download Menyoo DX12:  ||| No se pudo descargar Menyoo DX12: 
Could not download Custom Radio with Vise Mod:  ||| No se pudo descargar Custom Radio with Vise Mod: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| No se pudo obtener el instalador de Custom Radio with Vise Mod para eliminarlo: 
Could not install SumoNoir Achievements:  ||| No se pudo instalar SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| No se pudo mover la carpeta de MiniXS: 
Could not move the Vodka folder:  ||| No se pudo mover la carpeta de Vodka: 
Could not open the music folder:  ||| No se pudo abrir la carpeta de música: 
Could not open truekeys.ini:  ||| No se pudo abrir truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| No se pudo leer la página de releases de SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| No se pudieron leer las releases de SumoNoir Achievements: 
Could not read the Custom Radio with Vise Mod release page:  ||| No se pudo leer la página de releases de Custom Radio with Vise Mod: 
Could not read the Custom Radio with Vise Mod releases:  ||| No se pudieron leer las releases de Custom Radio with Vise Mod: 
Could not start the Kerosene script:  ||| No se pudo iniciar el script de Kerosene: 
Could not start the Menyoo installer:  ||| No se pudo iniciar el instalador de Menyoo: 
Could not start the Custom Radio with Vise Mod installer:  ||| No se pudo iniciar el instalador de Custom Radio with Vise Mod: 
Delete Achievements.dll from:  ||| Eliminar Achievements.dll de: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Descarga los archivos de runtime que usa Vodka. "Descargar todo" coloca cada archivo junto a vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| ¿Activar mods para Darner? Darner cargará todas las DLL de su carpeta de mods la próxima vez que se inicie.
Install Achievements.dll into: ||| Instalar Achievements.dll en:
Install an older SumoNoir Achievements ||| Instalar una versión anterior de SumoNoir Achievements
Install an older Custom Radio with Vise Mod ||| Instalar una versión anterior de Custom Radio with Vise Mod
Install into the plugins folder of: ||| Instalar en la carpeta de plugins de:
Installs on this PC ||| Instalados en este PC
Kerosene is not installed for any runner. ||| Kerosene no está instalado para ningún runner.
Larp build (not recognised) ||| Compilación de larp (no reconocida)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Mover carpeta de Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| No se encontró ninguna release de SumoNoir Achievements con Achievements.dll.
No Custom Radio with Vise Mod release with  ||| No se encontró ninguna release de Custom Radio with Vise Mod con 
No default builds or caches to remove. Custom folders are kept. ||| No hay compilaciones predeterminadas ni cachés que eliminar. Las carpetas personalizadas se conservan.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| No se encontró ningún runner de larp o Vodka con su exe del juego. Primero define la carpeta del runner (debajo de su botón Jugar).
No releases with a Windows zip or exe were found. ||| No se encontraron releases con un zip o exe para Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Ningún runner tiene aún una carpeta de partidas guardadas. Inicia un runner una vez para que se cree su carpeta de guardados (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| No se encontró ningún runner en esa carpeta. Suelta la carpeta que contiene el .exe del runner.
No runner with its game exe was found. Install the runner first, then try again. ||| No se encontró ningún runner con su exe del juego. Instala primero el runner y vuelve a intentarlo.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| No se encontró ningún runner con su exe del juego. Primero define la carpeta del runner (debajo de su botón Jugar).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| No se encontraron partidas guardadas en esa carpeta. Elige una carpeta de guardados, la carpeta data que contiene TITLE_ID\saves o la carpeta del runner que contiene data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| No se encontró nada. Arrastra la carpeta del runner al lanzador.
Pick a place outside the Vodka folder. ||| Elige un lugar fuera de la carpeta de Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| El modo portátil necesita una carpeta con permiso de escritura. Mueve el lanzador a una carpeta en la que puedas escribir.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| ¿Eliminar truekeys de la carpeta del juego? Su truekeys.ini (tus asignaciones de teclas) también se borra. Copia ese archivo primero si quieres conservarlo.
Restore this save into  ||| Restaurar esta partida en 
Search finished. ||| Búsqueda terminada.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Primero define el juego (su carpeta y game.exe). truekeys va en la carpeta del juego.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Varios runners usan esta carpeta. Revisa la carpeta que aparece debajo del botón Jugar de cada runner antes de eliminarla.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Algo salió mal. El lanzador sigue abierto; reinícialo si no funciona como esperas. Los detalles también están en crash.log.
That folder is gone. ||| Esa carpeta ya no existe.
The Vodka folder was moved to:  ||| La carpeta de Vodka se movió a: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| La partida actual de ahí se respalda primero y luego se reemplaza. La carpeta reemplazada también se conserva como saves.replaced hasta la próxima restauración o instalación.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| El juego aún no ha creado su archivo de ajustes. Inicia el juego una vez (Iniciar juego) y luego abre de nuevo los Ajustes del juego.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| El juego está en más de una carpeta. Elige la que quieres usar; puedes cambiarla en Ajustes.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| No se encontró el juego. Elige tú la carpeta del juego y el ejecutable del juego.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| El lanzador no reconoce esta compilación. Elige la página que debe ejecutarla. Instalar o Actualizar en esa página reemplazaría sus archivos, y el lanzador pregunta antes.
The minixs folder in that location is not empty. Pick another folder. ||| La carpeta minixs de esa ubicación no está vacía. Elige otra carpeta.
The save folder is gone. Start Vodka once, then press Refresh. ||| La carpeta de guardados ya no existe. Inicia Vodka una vez y luego pulsa Actualizar.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| La carpeta de guardados ya no existe. Inicia una vez un runner basado en Victory y luego pulsa Actualizar.
The save folder is gone. Start the runner once, then press Refresh. ||| La carpeta de guardados ya no existe. Inicia el runner una vez y luego pulsa Actualizar.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| La configuración no se completó: configure no terminó. Revisa el registro y luego elige esta versión de CNF en Juego rápido para ejecutar configure de nuevo.
This backup is locked. ||| Esta copia de seguridad está bloqueada.
This replaces the runner files in a folder you chose yourself: ||| Esto reemplaza los archivos del runner en una carpeta que elegiste tú:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Esto ejecuta el programa siguiente con nvprofile. Cambia el perfil del controlador NVIDIA para vodka.exe y cualquier otra aplicación que lo comparta. El ajuste se mantiene tras desinstalar Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de truekeys no tiene lista SHA-256, así que su descarga no se puede verificar. ¿Instalarla de todos modos?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Este victory.exe no indica para qué runner es. Elige el runner que debe usarlo.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Para añadir una carpeta de CNF que descargaste tú, pulsa Elegir carpeta debajo del botón Jugar o arrastra la carpeta al lanzador.
Use this folder for {0}? ||| ¿Usar esta carpeta para {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE no se eliminó, porque no se pudo descargar su instalador: 
VIctory build (not recognised) ||| Compilación de VIctory (no reconocida)
Vodka now uses  ||| Vodka ahora usa 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Espera a que termine la operación o el juego actual antes de cambiar un Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Espera a que termine la operación o el juego actual antes de cambiar la carpeta.
Wait for the current operation or game to finish before deleting files. ||| Espera a que termine la operación o el juego actual antes de eliminar archivos.
Wait for the current operation or game to finish before resetting storage. ||| Espera a que termine la operación o el juego actual antes de restablecer el almacenamiento.
Which CNF version should Quick Play use? ||| ¿Qué versión de CNF debe usar Juego rápido?
Which copy of the game? ||| ¿Qué copia del juego?
Which runner is Kerosene for? ||| ¿Para qué runner es Kerosene?
Which runner is Menyoo for? ||| ¿Para qué runner es Menyoo?
Which runner is this? ||| ¿Qué runner es este?
You can change it in Settings. ||| Puedes cambiarlo en Ajustes.
You have ||| Tienes
Your game was found and selected: ||| Tu juego se encontró y se seleccionó:
is ready to install ||| está listo para instalar
truekeys is not installed in the game folder yet. ||| truekeys no está instalado en la carpeta del juego todavía.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} no está en esa carpeta. Elige la carpeta que contiene su .exe.
Select your language ||| Selecciona tu idioma
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Bienvenido a Americas Launcher. Este launcher configura, actualiza, compila y ejecuta automáticamente las capas de compatibilidad de Xbox Series X|S (GDK). Este proyecto está pensado solo para juegos que posees legalmente y que están descomprimidos en tu propio PC. Americas Launcher no incluye, descarga ni distribuye juegos, claves ni archivos SDK de consola.
Lets Start: ||| Empecemos:
Select Game folder and exe: ||| Selecciona la carpeta del juego y el exe:
We recommend selecting the game folder and exe. ||| Te recomendamos seleccionar la carpeta del juego y el exe.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| El exe del juego debe estar directamente dentro de la carpeta del juego. Si no es así, mueve primero el exe del juego a la carpeta del juego.
Let's begin ||| Empecemos
Welcome to ||| Te damos la bienvenida a
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Pulsa Jugar para iniciar el juego con tu runner. Si omitiste el runner, pulsa primero Iniciar configuración aquí.
Install, update and start the other runners. ||| Instala, actualiza e inicia los demás runners.
Add mods to your runners and open their mod folders. ||| Añade mods a tus runners y abre sus carpetas de mods.
Change the game folder, the exe, the language and more. ||| Cambia la carpeta del juego, el exe, el idioma y más.
You can choose them on the first page of this setup. ||| Puedes elegirlos en la primera página de esta configuración.
Set folder and exe ||| Carpeta y exe
How to use ||| Cómo usarlo
empty ||| vacío
Back ||| Atrás
Skip ||| Omitir
Finish ||| Terminar
Welcome ||| Bienvenido
to ||| a
Setup your Runner ||| Configura tu runner
Xbox console ||| Consola Xbox
Resolution ||| RESOLUCIÓN
Installing ||| Instalando
Install Done ||| Instalación terminada
Building ||| Compilando
Build Done ||| Compilación terminada
The install did not finish. Check the log. ||| La instalación no terminó. Revisa el registro.
The build did not finish. Check the log. ||| La compilación no terminó. Revisa el registro.
Building can take 5 to 10 minutes. Please wait. ||| Compilar puede tardar de 5 a 10 minutos. Por favor, espera.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS instala la última versión estable. No hay nada que compilar.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Haz clic en uno de los runners de abajo para configurar tu runner, o en Otros runners para instalar otros runners.
Other runners ||| Otros runners
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Algunos archivos del código fuente de este runner se han modificado en este PC y la actualización también los cambia:
Replace them with the new version? A copy of your files is saved first. ||| ¿Reemplazarlos por la versión nueva? Antes se guarda una copia de tus archivos.
Uninstall ||| Desinstalar
Uninstall this recomp from your device. ||| Desinstala este recomp de tu dispositivo.
Uninstall Darner from your device. ||| Desinstala Darner de tu dispositivo.
Uninstall this CNF runner from your device. ||| Desinstala este runner CNF de tu dispositivo.
Delete FoxHound's installed files? ||| ¿Eliminar los archivos instalados de FoxHound?
The launcher did not download this copy, so it does not delete it. ||| El launcher no descargó esta copia, así que no la elimina.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| Clima más variado
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Cuando este mod se ejecuta, se desactiva la opción Weather fix propia de Vodka.
Weather Settings ||| Ajustes del clima
Opens VarIableWeather.ini in the mods folder. ||| Abre VarIableWeather.ini en la carpeta de mods.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| El clima llega en rachas: primero el clima del juego, luego clima inestable de nubes, lluvia, truenos y tormentas. La instalación pregunta para qué runner es. Ajustes del clima edita VarIableWeather.ini (duración de las rachas, variación, huracanes).
Host server ||| Alojar servidor
Opens the hosting guide. ||| Abre la guía de alojamiento.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Oscuro
Light ||| Claro
System ||| Sistema
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Desactivado por defecto. Actívalo para compartir una sola carpeta de partidas entre los runners del mismo juego. Cada runner conserva su propia configuración.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| Aún no hay ningún runner compatible instalado (Vodka, Vodka-RDNA, Larpcity, Larp More Better o VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| Instalado en {0}: {1}. Ya está disponible la versión {2}: pulsa Instalar.
Installed in {0}: {1}. Up to date. ||| Instalado en {0}: {1}. Actualizado.
Installed in {0}: {1}. ||| Instalado en {0}: {1}.
Installed in {0}. ||| Instalado en {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} no coincide con la lista SHA-256 de la versión. No se usó la descarga.
Add Exit Game to which runner? ||| ¿A qué runner añadir Exit Game?
Close the game first, then install Exit Game. ||| Cierra primero el juego y luego instala Exit Game.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de Exit Game no tiene lista SHA-256, así que su descarga no se puede comprobar. ¿Instalarla de todos modos?
Close the game first, then remove Exit Game. ||| Cierra primero el juego y luego quita Exit Game.
No Exit Game release with larp_exit_game.dll was found. ||| No se encontró ninguna versión de Exit Game con larp_exit_game.dll.
Quit to desktop from the pause menu ||| Salir al escritorio desde el menú de pausa
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Muestra Exit Game en Pausa > Juego y hace que cierre el juego como el botón de cerrar de la ventana, para salir al escritorio con el mando, sin Alt+F4.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 en las opciones de inicio del runner deja el menú al juego. Compilado a partir del código revisado de Geofferey/larp-exit-game; empaquetado como mod por SavageCore, a partir de la PR de Vodka #2857.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Cambia el código del propio juego en memoria, así que el runner da igual. Instalar pregunta cuál lo recibe y copia larp_exit_game.dll en su carpeta mods. Solo la versión 1.0.2.1 del juego: en cualquier otra versión el mod no cambia nada.
Remove Exit Game ||| Quitar Exit Game
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0} está instalado en {1}. Aparece en Pausa > Juego en el próximo inicio.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| ¿Quitar Exit Game? Su DLL se borra de cada runner que la tenga.
Any runner ||| Cualquier runner
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| Acceso directo
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| Crea un acceso directo en el Escritorio o en el menú Inicio que inicia el juego con este runner.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| Crea un acceso directo en el Escritorio o en el menú Inicio que inicia el juego con esta versión de CNF y esta consola.
Create shortcut ||| Crear acceso directo
Could not determine the launcher executable path. ||| No se pudo determinar la ruta del ejecutable del launcher.
Desktop ||| Escritorio
Start menu ||| Menú Inicio
Keep the launcher minimized ||| Mantener el launcher minimizado
Start the launcher in the tray ||| Iniciar el launcher en la bandeja del sistema
Close the launcher once the game has started ||| Cerrar el launcher cuando el juego haya empezado
Close the launcher when the game exits ||| Cerrar el launcher cuando el juego se cierre
Create ||| Crear
Choose the Desktop, the Start menu or both. ||| Elige el Escritorio, el menú Inicio o ambos.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| Inicia el juego con este runner, igual que pulsar Lanzar o Jugar aquí. Ponerlo en:
While the game runs: ||| Mientras el juego se ejecuta:
Shortcut created: ||| Acceso directo creado:
Could not create: ||| No se pudo crear:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| Añade el launcher a tu biblioteca de Steam, o un runner que inicie el juego directamente.
Play in Steam starts ||| Jugar en Steam inicia
What Play in Steam starts ||| Qué inicia Jugar en Steam
Americas Launcher only ||| Solo Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| El launcher se inicia oculto, con un icono junto al reloj. Haz clic en el icono para abrirlo.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| El launcher se cierra en cuanto el juego está en marcha. Steam entonces no puede seguir el juego por sí mismo.
Steam then sees the game end, so playtime and the Playing status are right. ||| Así Steam ve cuándo termina el juego, y el tiempo de juego y el estado «Jugando» son correctos.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| Añade a Steam un acceso directo para lo elegido arriba. Steam debe estar cerrado mientras se añade.
The game's splash image was not found, so Steam shows its own library art. ||| No se encontró la imagen de presentación del juego, así que Steam muestra sus propias imágenes de biblioteca.
The library art could not be written for every account (see the log). ||| No se pudieron escribir las imágenes de biblioteca para todas las cuentas (ver el registro).
Add to Steam ||| Añadir a Steam
Added "{0}" to {n0} Steam account(s). ||| «{0}» añadido a {n0} cuenta(s) de Steam.
Updated "{0}" in {n0} Steam account(s). ||| «{0}» actualizado en {n0} cuenta(s) de Steam.
No Steam account folder was found. ||| No se encontró ninguna carpeta de cuenta de Steam.
Start Steam again to see it in your library. ||| Vuelve a abrir Steam para verlo en tu biblioteca.
Steam was not found on this computer (no SteamPath in the registry). ||| No se encontró Steam en este equipo (no hay SteamPath en el registro).
Show Americas Launcher ||| Mostrar Americas Launcher
Exit ||| Salir
{0} could not be updated. Check the messages in the launcher. ||| No se pudo actualizar {0}. Revisa los mensajes en el launcher.
Could not select {0}. Open its card in the launcher and try again. ||| No se pudo seleccionar {0}. Abre su tarjeta en el launcher e inténtalo de nuevo.
Start the launcher in the tray: ON ||| Iniciar el launcher en la bandeja del sistema: SÍ
Start the launcher in the tray: OFF ||| Iniciar el launcher en la bandeja del sistema: NO
Close the launcher once the game has started: ON ||| Cerrar el launcher cuando el juego haya empezado: SÍ
Close the launcher once the game has started: OFF ||| Cerrar el launcher cuando el juego haya empezado: NO
Close the launcher when the game exits: ON ||| Cerrar el launcher cuando el juego se cierre: SÍ
Close the launcher when the game exits: OFF ||| Cerrar el launcher cuando el juego se cierre: NO
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better no está instalado. Instálalo primero en la página Larp Based.
Put the runner's name in the shortcut's name ||| Incluir el nombre del runner en el nombre del acceso directo
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| Desactivado: el acceso directo solo lleva el nombre del juego. Un acceso directo para otro runner tendrá entonces el mismo nombre y lo reemplazará.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| Crea un acceso directo en el Escritorio o en el menú Inicio que inicia Larp More Better con esta consola.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| Estas versiones tienen muchos errores que ya están corregidos. Actualiza para obtener las últimas funciones y una experiencia más fluida.
Your launcher is very out of date ||| Tu launcher está muy desactualizado
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres espacios para tus propios runners. Introduce la URL del repositorio de GitHub sin .git al final. Ejemplo: https://github.com/Marvisak/VIctory
Backups ||| Copias de seguridad
Selected save ||| Partida seleccionada
Search saves ||| Buscar partidas
Pick a save from the list ||| Elige una partida de la lista
Data is fetched live from ||| Los datos se obtienen en vivo de
A new release is available ({0} -> {1}). Click Install to update. ||| Hay una nueva versión disponible ({0} -> {1}). Haz clic en Instalar para actualizar.
by ReTerryDavis ||| por ReTerryDavis
by TrustNo1-Coder ||| por TrustNo1-Coder
by recklessfish ||| por recklessfish
by readmet3xt-lab ||| por readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
A folder named {0} already exists in {1}. Pick another place. ||| Ya existe una carpeta llamada {0} en {1}. Elige otro lugar.
Could not rename the folder to CNF-Larp: {0} ||| No se pudo renombrar la carpeta a CNF-Larp: {0}
Failed to delete the {0} cache: {1} ||| Error al eliminar la caché de {0}: {1}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| Ya existe una carpeta llamada CNF-Larp en {0}. Renómbrala o muévela primero.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp se copió a {0}, y CNF ahora usa esa carpeta. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| ¿Eliminar {0}? Se borrará toda su carpeta, incluido todo lo guardado en ella.
•  Adding OptiScaler will be available from the mod list. ||| •  Añadir OptiScaler estará disponible desde la lista de mods.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  Configuración más sencilla: se añadirá una guía de inicio para que los nuevos usuarios puedan empezar más rápido.
•  Quick Play will be more useful and better looking. ||| •  Juego rápido será más útil y tendrá mejor aspecto.
•  The Mods section will be improved and its mod list expanded. ||| •  La sección de Mods se mejorará y su lista se ampliará.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  Se añadirán los runners Vodka, Larp-dilih y Gimzzy.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  ¿Quieres un nuevo idioma en el launcher? Envía tu solicitud de idioma a través del enlace de preguntas y solicitudes de la parte inferior izquierda.
Delete winmm.dll from: {0}? Other mods are not touched. ||| ¿Eliminar winmm.dll de: {0}? Otros mods no se tocan.
Output ||| Salida
Mouse ||| Ratón
Camera ||| Cámara
Vehicle ||| Vehículo
Controller ||| Mando
Bindings ||| Asignaciones
Other controls ||| Otros controles
HUD and stats ||| HUD y estadísticas
On-screen indicators ||| Indicadores en pantalla
Performance panels ||| Paneles de rendimiento
Small panel ||| Panel pequeño
Memory budgets ||| Presupuestos de memoria
Pipeline cache ||| Caché de pipelines
Upscaling ||| Escalado
Detail ||| Detalle
Frames ||| Fotogramas
Compatibility mods ||| Mods de compatibilidad
Latency ||| Latencia
Shadows ||| Sombras
Textures ||| Texturas
Water and volumetrics ||| Agua y volumétricos
Untested: read by the title, their effect here is not known ||| Sin probar: leídos por el título, su efecto aquí no se conoce
Movement and interaction ||| Movimiento e interacción
Combat ||| Combate
Driving ||| Conducción
Aircraft ||| Aeronaves
Camera and puzzles ||| Cámara y puzzles
D-pad and menus ||| Cruceta y menús
Folder: {0} ||| Carpeta: {0}
Folder not found ||| Carpeta no encontrada
Build: {0} ||| Compilación: {0}
xbs_logo_480.png was not found in the Game Folder. ||| No se encontró xbs_logo_480.png en la carpeta del juego.
The game reads these changes at its next start. Title settings: {0} ||| El juego lee estos cambios en su próximo inicio. Ajustes del título: {0}
Windows HDR is off or unavailable on {0}. ||| El HDR de Windows está desactivado o no está disponible en {0}.
{0} does not support HDR in its current configuration. ||| {0} no admite HDR en su configuración actual.
Windows display information is unavailable. Manual HDR settings are available. ||| La información de pantalla de Windows no está disponible. Los ajustes manuales de HDR sí están disponibles.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Instalar descarga la versión nvidia-FULL o amd-FULL de git.gtahub.st/gamingwithhomie69/larpcity, y luego ejecuta configure.cmd en el registro de abajo. Jugar ejecuta series-s.cmd o series-x.cmd.
Small ||| Pequeño
Classic PC (default) ||| PC clásico (predeterminado)
Modern PC ||| PC moderno
Custom ||| Personalizado
Menu style ||| Estilo del menú
Appearance of the F10 menu. ||| Apariencia del menú F10.
Menu background transparency (%) ||| Transparencia del fondo del menú (%)
Amount of the game visible behind the new menu. ||| Cantidad del juego visible detrás del nuevo menú.
Menu text size ||| Tamaño del texto del menú
Text and button size in the new menu. ||| Tamaño del texto y los botones en el nuevo menú.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| Consola predeterminada del runner. Los botones Jugar Series S y Jugar Series X del launcher seleccionan la consola correspondiente.
Window mode ||| Modo de ventana
Window mode at startup. ||| Modo de ventana al iniciar.
Stretch to the window ||| Estirar a la ventana
Stretch the picture to fill the window. ||| Estira la imagen para llenar la ventana.
Input mode ||| Modo de entrada
Automatic, mouse and keyboard, or gamepad. ||| Automático, ratón y teclado, o mando.
Button icons ||| Iconos de botones
Choose which button icons the game displays. ||| Elige qué iconos de botones muestra el juego.
DualSense adaptive triggers ||| Gatillos adaptativos de DualSense
Enable adaptive trigger effects on DualSense controllers. ||| Activa los efectos de gatillos adaptativos en los mandos DualSense.
DualSense trigger intensity ||| Intensidad de gatillos DualSense
Force applied by DualSense adaptive triggers. ||| Fuerza aplicada por los gatillos adaptativos de DualSense.
DualSense light bar ||| Barra de luz de DualSense
Follow the game or use a fixed lightbar color. ||| Seguir al juego o usar un color fijo para la barra de luz.
DualSense USB haptics ||| Háptica USB de DualSense
Send haptic audio to the USB controller. ||| Envía audio háptico al mando USB.
DualSense haptics gain ||| Ganancia háptica de DualSense
Gain applied to the controller haptics. ||| Ganancia aplicada a la háptica del mando.
Frame generation pacing ||| Ritmo de generación de fotogramas
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| Elige el ritmo de LarpCity o Streamline para la generación de fotogramas de NVIDIA.
Enable the installed multi-frame generation unlocker. ||| Activa el desbloqueador de generación multifotograma instalado.
Start-up advice ||| Consejos de inicio
Check memory speed and shader heap at startup. ||| Comprueba la velocidad de memoria y el heap de shaders al iniciar.
Performance panel at start (F9) ||| Panel de rendimiento al inicio (F9)
Start with no panel, a small panel, or the medium panel. ||| Iniciar sin panel, con panel pequeño o con panel medio.
Panels size ||| Tamaño de los paneles
Size of the performance panel. ||| Tamaño del panel de rendimiento.
Panel corner ||| Esquina del panel
Position of the performance panel. ||| Posición del panel de rendimiento.
Panel background ||| Fondo del panel
Opacity of the panel background. ||| Opacidad del fondo del panel.
Truekeys for Vodka ||| Truekeys para Vodka
Panel colour ||| Color del panel
Color of the panel background. ||| Color del fondo del panel.
Frame time and 1% low ||| Tiempo de fotograma y 1% bajo
Show frame time and 1% low in the small performance panel. ||| Muestra el tiempo de fotograma y el 1% bajo en el panel de rendimiento pequeño.
Start the game once to generate its title settings. ||| Inicia el juego una vez para generar sus ajustes del título.
Could not read settings: {0} ||| No se pudieron leer los ajustes: {0}
Turn on Windows HDR first. Applies at the next launch. ||| Activa primero el HDR de Windows. Se aplica en el próximo inicio.
Enable HDR10 ||| Activar HDR10
Game monitor ||| Monitor del juego
Move the game window to this display after launch and use its HDR brightness values. ||| Mueve la ventana del juego a esta pantalla tras el inicio y usa sus valores de brillo HDR.
Peak luminance (nits) ||| Luminancia máxima (nits)
HUD paper white (nits) ||| Blanco de papel del HUD (nits)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| Windows rellena este valor automáticamente. Guarda un valor de {0} a {1} para reemplazarlo.
Use the current display value ||| Usar el valor actual de la pantalla
Could not save the monitor name: {0} ||| No se pudo guardar el nombre del monitor: {0}
{0} · Windows HDR on ||| {0} · HDR de Windows activado
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · HDR de Windows activado · Pico de Windows {1} nits
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · HDR de Windows activado · Pico de Windows {1} nits · Blanco SDR {2} nits
{0} · Windows HDR on · Windows peak unavailable ||| {0} · HDR de Windows activado · Pico de Windows no disponible
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · HDR de Windows activado · Pico de Windows no disponible · Blanco SDR {1} nits
Enter a whole number from {0} to {1}. ||| Introduce un número entero de {0} a {1}.
Active streaming budget: {0} MB (package) ||| Presupuesto de streaming activo: {0} MB (paquete)
Active streaming budget: {0} MB (F10) ||| Presupuesto de streaming activo: {0} MB (F10)
Active streaming budget: console default ||| Presupuesto de streaming activo: consola predeterminada
The Series S and X scripts take their frame-rate cap from options.ini. ||| Los scripts de Series S y X toman su límite de fotogramas de options.ini.
Package streaming budget (MB) ||| Presupuesto de streaming del paquete (MB)
Default uses the F10 streaming budget. ||| Por defecto se usa el presupuesto de streaming de F10.
Used when the package budget is default. Choose default to clear the F10 override. ||| Se usa cuando el presupuesto del paquete es predeterminado. Elige predeterminado para borrar la anulación de F10.
The F10 streaming budget changed. Reopen settings. ||| El presupuesto de streaming de F10 cambió. Vuelve a abrir los ajustes.
The installed launch.ps1 sets LARP_{0} to {1}. ||| El launch.ps1 instalado establece LARP_{0} en {1}.
GPU memory budget (MiB) ||| Presupuesto de memoria de GPU (MiB)
1 to 1048576. Leave blank for the system budget. ||| De 1 a 1048576. Déjalo en blanco para el presupuesto del sistema.
Saved. ||| Guardado.
The saved game monitor ||| El monitor de juego guardado
{0} (runner default) ||| {0} (predeterminado del runner)
{0} is unavailable. Using {1} until it reconnects. ||| {0} no está disponible. Se usa {1} hasta que se reconecte.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| LarpCity v1.3.0 usa SDR mientras el HDR de Windows está desactivado en su primera salida ({0}).
Larp (shader heap) ||| Larp (heap de shaders)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| Aplicar asigna larp.exe a “{0}” y cambia el heap de todas las aplicaciones que usen ese perfil.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| Perfil NVIDIA “{0}”. Los cambios se aplican a todas las aplicaciones que usen este perfil.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| Aplicar actualiza “{0}” y “{1}”. Los cambios se aplican a todas las aplicaciones que usen cualquiera de los dos perfiles.
Move forward / Gas ||| Avanzar / Acelerar
Move backward / Brake ||| Retroceder / Frenar
Move left / Steer left ||| Mover a la izquierda / Girar a la izquierda
Move right / Steer right ||| Mover a la derecha / Girar a la derecha
Jump / Confirm (A) ||| Saltar / Confirmar (A)
Melee (X) ||| Cuerpo a cuerpo (X)
Crouch / Back (B) ||| Agacharse / Atrás (B)
Enter / Hijack (Y) ||| Entrar / Secuestrar (Y)
Interact (D-pad Right) ||| Interactuar (cruceta derecha)
Weapon wheel (LB) ||| Rueda de armas (LB)
Cover / Next inventory (RB) ||| Cubrirse / Siguiente inventario (RB)
Sprint / Horn (LS) ||| Correr / Claxon (LS)
Look behind (RS) ||| Mirar atrás (RS)
Focus / Special (LS+RS) ||| Enfocar / Especial (LS+RS)
Pause / Menu (Start) ||| Pausa / Menú (Start)
Camera / View (Back) ||| Cámara / Vista (Back)
D-pad Up (Phone) ||| Cruceta arriba (teléfono)
Shoot fallback (RT) ||| Disparo alternativo (RT)
Aim fallback (LT) ||| Apuntar alternativo (LT)
Driving handbrake (A) ||| Freno de mano al conducir (A)
Mouse -> Right stick ||| Ratón -> Stick derecho
Walk (hold) ||| Caminar (mantener)
Horn (in vehicle) ||| Claxon (en vehículo)
Radio / vehicle menu (in vehicle) ||| Radio / menú del vehículo (en vehículo)
Headlights (in vehicle) ||| Faros (en vehículo)
Puzzle drag: left stick (hold) ||| Arrastrar puzzle: stick izquierdo (mantener)
Puzzle drag: right stick (R icon) ||| Arrastrar puzzle: stick derecho (icono R)
Aircraft: throttle up / climb ||| Aeronave: aumentar acelerador / subir
Aircraft: throttle down / descend ||| Aeronave: reducir acelerador / bajar
Aircraft: yaw left (X) ||| Aeronave: guiñada izquierda (X)
Aircraft: yaw right (B) ||| Aeronave: guiñada derecha (B)
Aircraft: pitch forward (nose down) ||| Aeronave: cabeceo adelante (morro abajo)
Aircraft: pitch back (nose up) ||| Aeronave: cabeceo atrás (morro arriba)
Aircraft: roll left ||| Aeronave: alabeo izquierda
Aircraft: roll right ||| Aeronave: alabeo derecha
Aircraft: fire (RB) ||| Aeronave: disparar (RB)
Aircraft: landing gear (L3) ||| Aeronave: tren de aterrizaje (L3)
Additional melee key (X) ||| Tecla de cuerpo a cuerpo adicional (X)
Confirm (A) ||| Confirmar (A)
Cancel (B) ||| Cancelar (B)
Pause (Start) ||| Pausa (Start)
Map (Start) ||| Mapa (Start)
Unknown controls profile. ||| Perfil de controles desconocido.
This action accepts one key or mouse button. ||| Esta acción acepta una tecla o un botón del ratón.
Bindings changed on disk. Reopen the settings and try again. ||| Las asignaciones cambiaron en el disco. Vuelve a abrir los ajustes e inténtalo de nuevo.
Enter a recognized key, record a key or mouse button, or enter none. ||| Introduce una tecla reconocida, graba una tecla o botón del ratón, o deja vacío.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| Cambia el perfil del controlador NVIDIA para larp.exe. Windows pide acceso de administrador al aplicar un cambio.
Reading NVIDIA driver profile... ||| Leyendo el perfil del controlador NVIDIA...
Current: {0} MiB ||| Actual: {0} MiB
Current: driver default (512 MiB) ||| Actual: valor predeterminado del controlador (512 MiB)
Could not start LarpCity. ||| No se pudo iniciar LarpCity.
Choose the folder for FoxHound ||| Elige la carpeta para FoxHound
Choose the folder with your game files and victory.exe ||| Elige la carpeta con tus archivos del juego y victory.exe
Choose the new folder ||| Elige la nueva carpeta
{0} already exists in that folder. Remove it or pick another folder. ||| {0} ya existe en esa carpeta. Elimínala o elige otra carpeta.
Choose the new folder for FoxHound ||| Elige la nueva carpeta para FoxHound
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| Cierra LarpCity para guardar los controles aquí, o cámbialos en el menú F10 del juego.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| La versión instalada de LarpCity cambió. Vuelve a abrir los ajustes antes de guardar las asignaciones.
Controls profile ||| Perfil de controles
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| PC clásico y PC moderno aplican preajustes. Guardar una asignación cambiada pasa a Personalizado y mantiene las demás asignaciones.
Enable mouse and keyboard ||| Activar ratón y teclado
Mouse sensitivity ||| Sensibilidad del ratón
Invert mouse Y axis ||| Invertir eje Y del ratón
Invert mouse wheel ||| Invertir rueda del ratón
Auto-center the camera when driving ||| Centrar la cámara automáticamente al conducir
Keyboard driving ||| Conducción con teclado
Walking speed ||| Velocidad al caminar
Left-click melee ||| Cuerpo a cuerpo con clic izquierdo
Aim-down-sights sensitivity ||| Sensibilidad al apuntar con mira
Stick drag range ||| Rango de arrastre del stick
Mouse flight controls ||| Controles de vuelo con ratón
The control changed on disk. Reopen settings. ||| El control cambió en el disco. Vuelve a abrir los ajustes.
Used when Input mode is Auto. ||| Se usa cuando el Modo de entrada es Automático.
Enter {0} from {1} to {2}. ||| Introduce {0} de {1} a {2}.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| Cada tecla o botón del ratón indicado activa esta acción. Separa las alternativas con comas.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} Deja vacío para borrar.
Replace ||| Reemplazar
Record ||| Grabar
Record a new binding. ||| Grabar una nueva asignación.
Add key ||| Añadir tecla
Keep the current bindings and record another. ||| Mantén las asignaciones actuales y graba otra.
Revert edit ||| Revertir edición
Restore this binding’s last saved keys. ||| Restaurar las últimas teclas guardadas de esta asignación.
Unsaved binding discarded. ||| Asignación sin guardar descartada.
Press a key or mouse button. Esc cancels. ||| Pulsa una tecla o botón del ratón. Esc cancela.
Press input… ||| Pulsa una entrada…
HDR10 output ||| Salida HDR10
Load mods ||| Cargar mods
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| Carga todas las DLL de la carpeta de mods de Darner la próxima vez que se inicie el juego. Solo deja en esa carpeta los mods en los que confíes.
Coming soon ||| Próximamente
Runtime ||| Runtime
Default (the game's saved setting) ||| Predeterminado (el ajuste guardado del juego)
•  Vodka (Inside of Launch page) ||| •  Vodka (dentro de la página Inicio)
•  Larpcity in Larp-CNF ||| •  Larpcity en Larp-CNF
•  Original CNF in Larp-CNF ||| •  CNF original en Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD en Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  La interfaz se cambiará por completo y pasará a una interfaz más moderna.
•  Larp-dilih and Gimzzy runners will be added. ||| •  Se añadirán los runners Larp-dilih y Gimzzy.
Vodka Save folder ||| Carpeta de partidas de Vodka
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automáticamente: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. El ID del título es distinto en cada equipo, así que el launcher lo busca por ti. Esta carpeta no se puede cambiar aquí.
Show Runners Name: OFF ||| Mostrar nombre de runners: DESACTIVADO
xbs_splash.png was not found in the Game Folder. ||| No se encontró xbs_splash.png en la carpeta del juego.
Vodka (Inside of Launch page) ||| Vodka (dentro de la página Inicio)
Larpcity in Larp-CNF ||| Larpcity en Larp-CNF
Original CNF in Larp-CNF ||| CNF original en Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD en Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| La interfaz se cambiará por completo y pasará a una interfaz más moderna.
Larp-dilih and Gimzzy runners will be added. ||| Se añadirán los runners Larp-dilih y Gimzzy.
Error fix ||| Corrección de errores
Română ||| Română
Install Experimental ||| Instalar experimental
The latest commit of the development branch. May be unstable. ||| El último commit de la rama de desarrollo. Puede ser inestable.
Vodka's data folder (not set) ||| Carpeta de datos de Vodka (no configurada)
{0}: no saves folder found. ||| {0}: no se encontró ninguna carpeta de partidas.
{0} has not changed since the last backup. ||| {0} no ha cambiado desde la última copia de seguridad.
{0} is being written by the game. The next check tries again. ||| El juego está escribiendo {0}. La próxima comprobación lo intentará de nuevo.
{0}: the saves folder is empty. ||| {0}: la carpeta de partidas está vacía.
Backed up {0}: {1}, {2}. ||| Copia de seguridad de {0}: {1}, {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| Copia de seguridad de {0}: {1}, {2}. La copia más antigua hizo espacio.
Backed up {0}. ||| Copia de seguridad de {0}.
Backed up {0}. The oldest backup made room. ||| Copia de seguridad de {0}. La copia más antigua hizo espacio.
{0} is already backed up ({1}). ||| {0} ya tiene copia de seguridad ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| Los {n0} espacios están bloqueados. Desbloquea o elimina una copia de seguridad para hacer espacio.
No saves found yet. ||| Aún no se encontraron partidas.
{0}: automatic backup failed: {1} ||| {0}: la copia de seguridad automática falló: {1}
A backup is running. Try again in a moment. ||| Hay una copia de seguridad en curso. Inténtalo de nuevo en un momento.
{0} (launcher started): {1} ||| {0} (launcher iniciado): {1}
{0} (game closed): {1} ||| {0} (juego cerrado): {1}
{0} (turned on): {1} ||| {0} (encendido): {1}
{0} (every {n1} min): {2} ||| {0} (cada {n1} min): {2}
Automatic backup ||| Copia de seguridad automática
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| Busca la mejor partida en cada runner (la de más progreso en la historia, o la más reciente: ver Mejor partida) y la guarda en uno de los {n0} espacios de copia de seguridad. Se ejecuta al iniciar el launcher, cada pocos minutos y al cerrar un juego. Una partida sin cambios no se copia dos veces; cuando los espacios están llenos, la copia más antigua no bloqueada hace espacio.
Automatic backup: ON ||| Copia de seguridad automática: ACTIVADA
Automatic backup: OFF ||| Copia de seguridad automática: DESACTIVADA
Most progress, then newest ||| Más progreso, luego la más reciente
Newest, then most progress ||| La más reciente, luego más progreso
Only on start and after a game ||| Solo al iniciar y después de un juego
Every {n0} minutes ||| Cada {n0} minutos
Best save ||| Mejor partida
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Aún no se encontraron partidas. Inicia un runner y guarda el juego una vez, o añade una carpeta abajo.
Best save now: {0} · {1} · {2} · saved {3} ||| Mejor partida ahora: {0} · {1} · {2} · guardada {3}
Back up best save now ||| Hacer copia de seguridad de la mejor partida ahora
Backing up {0}... ||| Haciendo copia de seguridad de {0}...
Open backups folder ||| Abrir carpeta de copias de seguridad
Last check: {0} ||| Última comprobación: {0}
Add folder ||| Añadir carpeta
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Añade una carpeta de partidas que el launcher no conoce, p. ej. una copia en otra unidad
Saves found ||| Partidas encontradas
No saves folder yet: {0}. ||| Aún no hay carpeta de partidas: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Un runner crea su carpeta de partidas (data\TITLE_ID\saves) la primera vez que se ejecuta.
Added folder ||| Carpeta añadida
Could not read: {0} ||| No se pudo leer: {0}
No saves folder found in {0} ||| No se encontró ninguna carpeta de partidas en {0}
No save slots in this folder yet. ||| Aún no hay espacios de partidas en esta carpeta.
Last: {0} · {n1} save slot ||| Último: {0} · {n1} espacio de partida
Last: {0} · {n1} save slots ||| Último: {0} · {n1} espacios de partida
untitled ||| sin título
Restore ||| Restaurar
Unlock ||| Desbloquear
Lock ||| Bloquear
Manual ||| Manual
Locked ||| Bloqueada
Put this save back into a runner's saves folder ||| Devuelve esta partida a la carpeta de partidas de un runner
Locked: this backup is kept when the slots fill up. ||| Bloqueada: esta copia se conserva cuando los espacios se llenan.
Unlocked: this backup can make room for newer ones. ||| Desbloqueada: esta copia puede hacer espacio para las más nuevas.
Let the rotation delete this backup when the slots are full ||| Permitir que la rotación elimine esta copia cuando los espacios estén llenos
Keep this backup: the rotation never deletes a locked backup ||| Conservar esta copia: la rotación nunca elimina una copia bloqueada
Empty slot ||| Espacio vacío
Untitled save ||| Partida sin título
Saved in game {0} · backed up {1} · {2} ||| Guardada en el juego {0} · copia {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| Guardada en el juego {0} · copia {1} · {2} · Antes de restaurar
backed up {0} · {1} ||| copia {0} · {1}
backed up {0} · {1} · Before restore ||| copia {0} · {1} · Antes de restaurar
Delete the backup "{0}" from {1}? This cannot be undone. ||| ¿Eliminar la copia de seguridad "{0}" de {1}? No se puede deshacer.
Deleting... ||| Eliminando...
Deleted the backup from {0}. ||| Copia de seguridad eliminada de {0}.
Restore this save into {0}? ||| ¿Restaurar esta partida en {0}?
Restoring into {0}... ||| Restaurando en {0}...
Before restore ||| Antes de restaurar
Restored "{0}" into {1}. {2} ||| "{0}" restaurada en {1}. {2}
Restore "{0}" into: ||| Restaurar "{0}" en:
{0}  (where it came from) ||| {0}  (de donde provenía)
Added "{0}" to {n1} Steam account(s). ||| "{0}" añadida a {n1} cuenta(s) de Steam.
Updated "{0}" in {n1} Steam account(s). ||| "{0}" actualizada en {n1} cuenta(s) de Steam.
Set the game first: its folder and game.exe. ||| Configura primero el juego: su carpeta y game.exe.
Installed: version unknown. ||| Instalada: versión desconocida.
Installed: version unknown. Up to date. ||| Instalada: versión desconocida. Al día.
Installed: {0}. Up to date. ||| Instalada: {0}. Al día.
Installed: version unknown. Newer version {0} is out: press Install. ||| Instalada: versión desconocida. Hay una versión más nueva {0}: pulsa Instalar.
Installed: {0}. Newer version {1} is out: press Install. ||| Instalada: {0}. Hay una versión más nueva {1}: pulsa Instalar.
Not installed. ||| No instalado.
Not installed. Latest version: {0}. ||| No instalado. Última versión: {0}.
Could not open truekeys.ini: {0} ||| No se pudo abrir truekeys.ini: {0}
Done. ||| Hecho.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| No se encontró el bindings.ini de VODKA, así que no se pudo desactivar el modo de teclado de VODKA. Inicia VODKA una vez y luego vuelve a instalar truekeys.
Could not change VODKA's bindings.ini: {0} ||| No se pudo cambiar el bindings.ini de VODKA: {0}
truekeys-installer.exe did not start. ||| truekeys-installer.exe no se inició.
Graphics (settings.ini) ||| Gráficos (settings.ini)
Draw distance ||| Distancia de dibujado
Crowd density ||| Densidad de multitudes
Traffic density ||| Densidad de tráfico
Install Kerosene ||| Instalar Kerosene
Could not start the Kerosene script: {0} ||| No se pudo iniciar el script de Kerosene: {0}
Kerosene log ||| Registro de Kerosene
Could not start the Kerosene script. ||| No se pudo iniciar el script de Kerosene.
Finished. ||| Terminado.
Downloading the newest Kerosene... ||| Descargando la versión más reciente de Kerosene...
Could not download Kerosene: {0} ||| No se pudo descargar Kerosene: {0}
Running the Kerosene installer... ||| Ejecutando el instalador de Kerosene...
Delete Kerosene ||| Eliminar Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| ¿Eliminar Kerosene de {n0} carpeta(s) de mods?
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Se eliminan Kerosene.asi, ViceHook.dll y el cargador larp (xinput1_4.dll).
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| Se conserva la carpeta de Kerosene (ajustes, marcadores, atuendos).
Removing Kerosene... ||| Eliminando Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| Se eliminaron {n0} archivo(s). Se conservó la carpeta de Kerosene (ajustes, marcadores, atuendos).
Could not remove: ||| No se pudo eliminar:
Close the game and try again. ||| Cierra el juego e inténtalo de nuevo.
Removed. ||| Eliminado.
Some files could not be removed. ||| Algunos archivos no se pudieron eliminar.
Running the Kerosene updater... ||| Ejecutando el actualizador de Kerosene...
Install Menyoo DX12 ||| Instalar Menyoo DX12
1   Trainer (solo mod menu) ||| 1   Trainer (menú de mods para un jugador)
2   Online Co-Op (shared world) ||| 2   Co-Op en línea (mundo compartido)
3   Both (Trainer + Online Co-Op) ||| 3   Ambos (Trainer + Co-Op en línea)
Install mode ||| Modo de instalación
Could not start the Menyoo installer: {0} ||| No se pudo iniciar el instalador de Menyoo: {0}
Menyoo DX12 log ||| Registro de Menyoo DX12
Could not start the installer. ||| No se pudo iniciar el instalador.
Downloading the newest Menyoo DX12... ||| Descargando la versión más reciente de Menyoo DX12...
Could not download Menyoo DX12: {0} ||| No se pudo descargar Menyoo DX12: {0}
Running the Menyoo installer... ||| Ejecutando el instalador de Menyoo...
Update Menyoo DX12 ||| Actualizar Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 no está instalado en ningún runner. Usa primero Instalar.
Running the Menyoo updater... ||| Ejecutando el actualizador de Menyoo...
Delete Menyoo DX12 ||| Eliminar Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 no está instalado en ningún runner.
Remove Menyoo DX12 from {0}? ||| ¿Eliminar Menyoo DX12 de {0}?
Running the Menyoo uninstaller... ||| Ejecutando el desinstalador de Menyoo...
Preparing the Menyoo package... ||| Preparando el paquete de Menyoo...
Opening the Co-Op firewall rule... ||| Abriendo la regla de firewall del Co-Op...
Could not read the Custom Radio with Vise Mod release page: {0} ||| No se pudo leer la página de versiones de Custom Radio with Vise Mod: {0}
Could not open the music folder: {0} ||| No se pudo abrir la carpeta de música: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| ¿Eliminar Custom Radio with Vise Mod de: {0}? Tu música y tus ajustes se conservan. VISE sigue instalado. Cierra primero el juego.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| No se pudo obtener el instalador de Custom Radio with Vise Mod para eliminarlo: {0}
Remove Custom Radio with Vise Mod ||| Eliminar Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| Ejecutando el desinstalador de Custom Radio with Vise Mod...
Could not read the Custom Radio with Vise Mod releases: {0} ||| No se pudieron leer las versiones de Custom Radio with Vise Mod: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| No se encontró ninguna versión de Custom Radio with Vise Mod con {0}.
Could not download Custom Radio with Vise Mod: {0} ||| No se pudo descargar Custom Radio with Vise Mod: {0}
Running the Custom Radio with Vise Mod installer... ||| Ejecutando el instalador de Custom Radio with Vise Mod...
Could not start the Custom Radio with Vise Mod installer: {0} ||| No se pudo iniciar el instalador de Custom Radio with Vise Mod: {0}
Custom Radio with Vise Mod log ||| Registro de Custom Radio with Vise Mod
Not installed. Click Install. ||| No instalado. Pulsa Instalar.
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| Instalada: {0}. Descarga primero el Direct3D Agility SDK en Runtime; Jugar seguirá desactivado hasta entonces.
Installed: {0}. Set the Game Executable in Settings. ||| Instalada: {0}. Configura el ejecutable del juego en Ajustes.
unknown ||| desconocida
No stable release was found. ||| No se encontró ninguna versión estable.
No version was picked. ||| No se eligió ninguna versión.
Select MiniXS version ||| Seleccionar versión de MiniXS
Up to date: {0} is the newest stable release. ||| Al día: {0} es la versión estable más reciente.
Up to date: {0} is the newest release, pre-releases included. ||| Al día: {0} es la versión más reciente, incluidas las versiones preliminares.
New stable release: {0} -> {1}. Use Install to update. ||| Nueva versión estable: {0} -> {1}. Usa Instalar para actualizar.
New release: {0} -> {1}. Use Install to update. ||| Nueva versión: {0} -> {1}. Usa Instalar para actualizar.
Wait until MiniXS has finished. ||| Espera a que MiniXS termine.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| Elige la carpeta para MiniXS (dentro se crea una carpeta minixs)
Could not move the MiniXS folder: {0} ||| No se pudo mover la carpeta de MiniXS: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| El código fuente de Vodka no está descargado. Elige primero Instalar estable en el menú Fuente de instalación de Vodka.
Download all ||| Descargar todo
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| Crea el perfil de controlador NVIDIA "Larp (heap de shaders)". Ejecútalo una vez, desde una consola de administrador.
NV-Profile did not start: {0} ||| NV-Profile no se inició: {0}
MiniXS runtime ||| Runtime de MiniXS
Could not read the SumoNoir Achievements release page: {0} ||| No se pudo leer la página de versiones de SumoNoir Achievements: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| ¿Eliminar Achievements.dll de: {0}? Otros mods no se tocan. Tu progreso y tus ajustes se conservan.
Could not read the SumoNoir Achievements releases: {0} ||| No se pudieron leer las versiones de SumoNoir Achievements: {0}
Could not install SumoNoir Achievements: {0} ||| No se pudo instalar SumoNoir Achievements: {0}
Save Backup ||| Copia de seguridad de partidas
Resolution and the game's graphics settings. ||| Resolución y opciones gráficas del juego.
Install Release ▾ ||| Instalar versión ▾
Choose a release ||| Elige una versión
Vodka - Nvidia Only ||| Vodka - Solo NVIDIA
Only for Nvidia ||| Solo para Nvidia
Experimental: Native PC renderer ||| Experimental: renderizador nativo de PC
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| Necesita Vodka Continued 1.1.2 o posterior. HDR, Ray Reconstruction, FSR, XeSS y los mods aún no funcionan con él, y falla en algunas tarjetas. Se hace una copia de tus partidas antes de iniciarlo.
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| Menú de Trainer y Co-Op en línea para runners de DirectX 12. Instalar pregunta para qué runner es.
Custom Radio with Vise Mod ||| Custom Radio with Vise Mod
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| Añade tu propia emisora a la rueda de radio: música local, YouTube, Plex o Spotify. Instalar ejecuta el instalador del autor para cada runner elegido (VISE también se instala si falta). Eliminar conserva tu música, tus ajustes y VISE.
Downloads the newest Achievements.dll. ||| Descarga el Achievements.dll más reciente.
Find my game ||| Buscar mi juego
Show game name in Steam: OFF ||| Mostrar nombre del juego en Steam: DESACTIVADO
Show game name in Steam: ON ||| Mostrar nombre del juego en Steam: ACTIVADO
Game name shown in Steam ||| Nombre del juego mostrado en Steam
Add your runner to steam ||| Añade tu runner a Steam
Failed to delete Darner cache: ||| No se pudo eliminar la caché de Darner:
Failed to delete pipeline cache: ||| No se pudo eliminar la caché de pipeline:
Re-Save brings back the saves from before Install for: ||| Volver a guardar recupera las partidas de antes de instalar para:
This deletes darner.exe and the whole folder ||| Esto elimina darner.exe y toda la carpeta
This deletes victory.exe and the whole folder ||| Esto elimina victory.exe y toda la carpeta
Back up saves ||| Hacer copia de seguridad de partidas
Keyboard controls ||| Controles de teclado
Runner folder ||| Carpeta del runner
Saves folder ||| Carpeta de partidas
Stop game ||| Detener juego
Use the rest of the launcher ||| Usar el resto del launcher
Game running ||| Juego en ejecución
Live log ||| Registro en vivo
While you play ||| Mientras juegas
Type here to answer a question from the runner, then press Enter. ||| Escribe aquí para responder una pregunta del runner y luego pulsa Enter.
Stopping… ||| Deteniendo…
Return to game screen ||| Volver a la pantalla del juego
The game is not waiting for any input. ||| El juego no está esperando ninguna entrada.
Total play time ||| Tiempo total de juego
That folder does not exist yet. ||| Esa carpeta todavía no existe.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| Consejo: dentro del juego, pulsa F1 para el menú propio del juego. Los ajustes cambiados aquí se aplican en el próximo inicio del juego.
Stop the running game before starting another one. ||| Detén el juego en ejecución antes de iniciar otro.
This game was already running, so its live log and input are not available here. ||| Este juego ya estaba en ejecución, así que su registro en vivo y su entrada no están disponibles aquí.
Could not stop the game. Close it from the game itself or Task Manager. ||| No se pudo detener el juego. Ciérralo desde el propio juego o desde el Administrador de tareas.
Back up your progress, install saves and open the save folders. ||| Haz copia de tu progreso, instala partidas y abre las carpetas de partidas.
Trainers, menus and add-ons for your runners. ||| Trainers, menús y complementos para tus runners.
Trainer ||| Trainer
About ||| Acerca de
Trainer and co-op menu ||| Menú de Trainer y Co-Op
Radio ||| Radio
Gameplay ||| Jugabilidad
The version you have, and when the launcher looks for a new one. ||| La versión que tienes y cuándo el launcher busca una nueva.
Where your copy of the game is. Every runner reads it from here. ||| Dónde está tu copia del juego. Todos los runners la leen desde aquí.
Your own runners, their addresses and their launch options. ||| Tus propios runners, sus direcciones y sus opciones de inicio.
What the launcher keeps on this PC, and how to free space. ||| Lo que el launcher guarda en este PC y cómo liberar espacio.
Add the launcher to your Steam library. ||| Añade el launcher a tu biblioteca de Steam.
Language, size and how the launcher behaves. ||| Idioma, tamaño y comportamiento del launcher.
Now playing ||| Reproduciendo ahora
Back to launcher ||| Volver al launcher
This session ||| Esta sesión
Started ||| Iniciada
Last save backup ||| Última copia de seguridad de partida
Shortcuts ||| Accesos directos
Session details ||| Detalles de la sesión
Play time by runner ||| Tiempo de juego por runner
Open game screen ||| Abrir pantalla del juego
Play is locked until this game is closed. ||| Jugar está bloqueado hasta que se cierre este juego.
Version ||| Versión
None yet ||| Ninguna todavía
Backup history ||| Historial de copias de seguridad
No backups yet ||| Aún no hay copias de seguridad
The first one appears here after a runner has saved the game. ||| La primera aparece aquí después de que un runner haya guardado el juego.
Best save now ||| Mejor partida ahora
Copy path ||| Copiar ruta
Copied ||| Copiado
Installed: release {0} ||| Instalada: versión {0}
Keeps your best save in {0} backup slots. ||| Guarda tu mejor partida en {0} espacios de copia de seguridad.
{0} of {1} ||| {0} de {1}
Check ||| Comprobar
Back up ||| Copia de seguridad
Modmee Character Editor ||| Editor de personajes de Modmee
Character editor ||| Editor de personajes
Downloads the newest release. ||| Descarga la versión más reciente.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Solo funciona con el mod VISE. Si VISE no está instalado, no funcionará.
Edit your character in the game. Install asks which runner it is for. ||| Edita tu personaje en el juego. Instalar pregunta para qué runner es.
Latest release: {0} ||| Última versión: {0}
Could not read latest version. ||| No se pudo leer la última versión.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Instalada: versión {0} ({1}). Actualiza a una versión más nueva o elige otra.
Continue ||| Continuar
Which runner is Modmee Character Editor for? ||| ¿Para qué runner es el Editor de personajes de Modmee?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Puede que no funcione en todos los runners. Se sabe que funciona en Vodka, Larpcity y Original Larp.
Fetching latest release... ||| Buscando la última versión...
No zip asset found in latest release. ||| No se encontró ningún archivo zip en la última versión.
Fetching releases... ||| Buscando versiones...
No releases found. ||| No se encontraron versiones.
Installing... ||| Instalando...
Ultimate Edition and Vice City Pack added in your game. ||| Ultimate Edition y Vice City Pack añadidos a tu juego.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Añade los ID de tienda de Ultimate Edition y Vice City Pack a las opciones de inicio de Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Desactivado mientras VarIable Weather Everywhere está instalado para Vodka (página de Mods).
Skip intro ||| Saltar intro
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| La imagen del juego aparecerá aquí después de la configuración de Juego rápido.
Runner default ||| Predeterminado del runner
F10 streaming budget (MB) ||| Presupuesto de streaming de F10 (MB)
ready ||| listo
Downloading... ||| Descargando...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Elige una versión. Se descarga su commit y se compila. Se incluyen las versiones preliminares.
Install Source ▾ ||| Fuente de instalación ▾
Update Source ▾ ||| Fuente de actualización ▾
Gimzzy - Based from Larp ||| Gimzzy - Basado en Larp
Resolution the game starts with ||| Resolución con la que inicia el juego
Truekeys-Only for ||| Solo Truekeys para
Update Release ▾ ||| Actualizar versión ▾
(pre-release) ||| (versión preliminar)
New release available ||| Nueva versión disponible
Move folder… ||| Mover carpeta…
Move… ||| Mover…
Open saves folder ||| Abrir carpeta de partidas
Use the launcher's own folder ||| Usar la carpeta propia del launcher
Open saves and mods folder ||| Abrir carpeta de partidas y mods
Use another saves folder… ||| Usar otra carpeta de partidas…
Move saves, cache and mods… ||| Mover partidas, caché y mods…
Reset saves folder ||| Restablecer carpeta de partidas
Using your copy ||| Usando tu copia
Your copy is no longer there ||| Tu copia ya no está
Installed in ||| Instalado en
Source downloaded, not built ||| Código fuente descargado, no compilado
Already have it? ||| ¿Ya lo tienes?
Use the copy on your PC instead of downloading it again. ||| Usa la copia de tu PC en lugar de volver a descargarla.
Find it for me ||| Encuéntralo por mí
Open ||| Abrir
Manage ||| Gestionar
Use a different copy… ||| Usar una copia diferente…
Search this PC… ||| Buscar en este PC…
Stop using this copy ||| Dejar de usar esta copia
Searching your drives… ||| Buscando en tus unidades…
In use ||| En uso
Use this ||| Usar esta
Searching ||| Buscando
Best ||| Mejor
Take this folder off the list. Nothing is deleted. ||| Quita esta carpeta de la lista. No se elimina nada.
Choose a saves folder, a runner's data folder, or the runner folder ||| Elige una carpeta de partidas, la carpeta de datos de un runner o la carpeta del runner
Open release page ||| Abrir página de versiones
Available ||| Disponible
All ||| Todo
Security ||| Seguridad
Improved ||| Mejorado
Changed ||| Cambiado
Refactored ||| Refactorizado
Fixed ||| Corregido
Removed ||| Eliminado
This page is outside the launcher and opens in your web browser: ||| Esta página está fuera del launcher y se abre en tu navegador web:
Open it? ||| ¿Abrir?
Open in browser ||| Abrir en el navegador
Unverified download ||| Descarga no verificada
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Ese .exe es un programa de 32 bits, no el juego. En Ajustes, selecciona game_scarlett_master.exe dentro de la carpeta del juego.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Game Exe es el launcher o un runner, no el juego. En Ajustes, selecciona el .exe propio del juego (normalmente game_scarlett_master.exe).
The runner does not recognise this game file ||| El runner no reconoce este archivo del juego
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| En Ajustes, establece Game Exe en game_scarlett_master.exe de tu propia copia del juego. Un exe parcheado o modificado, otra versión del juego o el exe del propio launcher no funcionarán. Si es el archivo correcto, actualiza el origen del runner y vuelve a compilarlo.
The game ran on the wrong graphics card or out of video memory ||| El juego se ejecutó en una tarjeta gráfica incorrecta o sin memoria de vídeo
Replacement shaders are missing ||| Faltan shaders de reemplazo
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| Los archivos del runner están incompletos. Vuelve a instalarlo o compílalo de nuevo, y conserva la carpeta shader-replace junto a su exe.
This graphics card or driver is not supported ||| Esta tarjeta gráfica o controlador no es compatible
The Direct3D runtime is too old ||| El runtime de Direct3D es demasiado antiguo
The graphics driver reset (device removed) ||| El controlador gráfico se reinició (dispositivo eliminado)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: aumenta el heap de shaders del controlador (Vodka: Runtime, luego perfil NVIDIA; LarpCity: Ajustes del juego, Shader Heap). Usa Series S en tarjetas con 12 GB o menos, actualiza el controlador gráfico y elimina los overclocks y undervolts.
The AMD graphics driver crashed ||| El controlador gráfico AMD se bloqueó
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| Actualiza el controlador AMD y el runner, luego elimina la caché de shaders del runner (Ajustes, Almacenamiento) y vuelve a empezar.
The game crashed (access violation) ||| El juego se bloqueó (violación de acceso)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Actualiza el runner, desactiva los mods, elimina los overclocks de CPU y gráficos, y prueba Series S. Si sigue ocurriendo, envía el crashes.log del runner al proyecto del runner.
This processor is missing an instruction the runner uses ||| A este procesador le falta una instrucción que usa el runner
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| La CPU necesita AVX2. Si compilaste el runner tú mismo, borra cualquier ajuste RUSTFLAGS target-cpu=native y vuelve a compilarlo.
Installed {0} to {1}. ||| {0} instalado en {1}.
Removed from {0}. ||| Eliminado de {0}.
No {0} in {1}. ||| No hay {0} en {1}.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| ¿Eliminar VarIable Weather Everywhere de {0}? Sus ajustes VarIableWeather.ini también se eliminan.
New Setup: {0} ||| Nueva configuración: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Runner: {0}. Comprueba la actualización y luego pulsa Jugar Series S o Series X.
Install latest release ({0}) ||| Instalar última versión ({0})
Reinstall latest release ({0}) ||| Reinstalar última versión ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| La versión {0} está instalada, pero Iniciar juego inicia la compilación desde el código fuente. Instala una versión para volver a usarla.
Choose a {0} release to download: ||| Elige una versión de {0} para descargar:
{n0} of {n1} ||| {n0} de {n1}
{n0} of {n1} components ||| {n0} de {n1} componentes
Use Pre-Settings ||| Usar preajustes
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| Configura los archivos de runtime, Ultimate Edition, opciones de inicio y ajustes del juego para una tarjeta AMD o NVIDIA.
The newest release whose tag starts with v. ||| La versión más reciente cuya etiqueta empieza por v.
Pick any release whose tag starts with v, from the list. ||| Elige cualquier versión cuya etiqueta empiece por v, de la lista.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| El menú F10 del juego: imagen, escalado, latencia, trazado de rayos y demás.
Hide this notice ||| Ocultar este aviso
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| Encontrada automáticamente: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. Esta carpeta no se puede cambiar aquí.
Larp More Better Save folder ||| Carpeta de partidas de Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| Instala worldsmith.dll en los runners que elijas: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp y Larp-AMD. CNF original no está incluido. Nota: para Vodka y Vodka-RDNA, el mod solo se carga si se inicia desde AmericasLauncher.
Trading mod ||| Mod de comercio
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| Esta sección Acerca de explica qué es Leonida Exchange y qué hacen sus botones. Es un mod de comercio para el juego: Instalar lo añade al runner que elijas, Actualizar mueve las copias instaladas a la versión más reciente, y Eliminar lo quita de nuevo. GitHub abre la página del proyecto con su código fuente, notas de versión e informes de errores, para que puedas leer qué cambia el mod antes de instalarlo.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Instala Leonida Exchange 1.1.0 (VISE 0.6.0) en el runner que elijas. Requiere la compilación 1.0.2.1 del juego. La lista de compatibilidad del autor no incluye VIctory - Bogdy, así que no está probado allí. Cierra el juego antes de instalar o eliminar.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Eliminar solo borra los archivos que instaló el launcher y restaura los archivos que reemplazó. Tus partidas y LeonidaExchange.history se conservan.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys no funciona en algunas misiones y puede impedirte completarlas. Los creadores de mods están trabajando en estos problemas.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo puede activar una alerta de virus como falso positivo. Si no puedes descargarlo, prueba otro mod. Los creadores de mods están trabajando en este problema.
Add a mod: a zip, a .dll or a .asi ||| Añade un mod: un zip, un .dll o un .asi
VIctory - Bogdy Mods Folder ||| Carpeta de mods de VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| Un zip conserva su propia estructura: una carpeta mods dentro de él va aquí, y lo demás va junto a victory-amd.exe. Un .dll va aquí, un .asi va junto al juego. Un mod nunca escribe en la carpeta de datos.
Launcher settings ||| Ajustes del launcher
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| La versión que tienes, cuándo el launcher busca una nueva, dónde está el juego y las opciones de inicio de cada runner.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| Si está activado, el launcher se abre a pantalla completa cada vez que se inicia. Desactívalo para abrirlo en una ventana normal.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (en un mando, mantén
, then press ||| , luego pulsa
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . Instalar pregunta en qué runners ponerlo. Solo se pueden elegir los runners que ya están instalados. El instalador es Install-VISE.cmd de VISE, de la versión más reciente de VISE, y conserva tu vise.ini y tus ajustes.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; si F7 choca con otro mod, cambia open_key en menyooStuff\menyooConfig.ini.
Americas Launcher ||| Americas Launcher
Build commit ||| Commit de compilación
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| Editor de personajes: cambia el aspecto de tu personaje en el juego, como cuerpo, cara y atuendo. Instalar pregunta para qué runner es. Abre el editor en el juego con
Checks whether a newer release is available. ||| Comprueba si hay una versión más nueva disponible.
Console ||| CONSOLA
Copy ||| Copiar
D-pad Right ||| Cruceta derecha
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Eliminar quita los archivos de VISE de los runners. Los mods que usan VISE (Custom Radio, Leonida Exchange, Ober Driver, mods de Portwatch) dejarán de funcionar hasta que VISE se vuelva a instalar.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| No lo uses junto con otro mod de teclado y ratón (por ejemplo Truekeys). Cambian los mismos controles y entran en conflicto.
Download the runtime files next to the game exe. ||| Descarga los archivos de runtime junto al exe del juego.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| Para Darner, activa los mods cuando se pregunte durante la instalación. También puedes cambiar Cargar mods en Ajustes del juego → Otros ajustes → Herramientas.
Français ||| Français
Galego ||| Galego
Game Extension ||| Extensión del juego
PC Specific and Fixes ||| Específicos de PC y correcciones
Game folder ||| Carpeta del juego
Game settings ||| Ajustes del juego
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| Ruta GPS dentro del juego y zoom del minimapa
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene es un mod de jugabilidad que añade un menú dentro del juego con herramientas de juego a los runners compatibles. Instalar pregunta para qué runner es, y Actualizar mueve las copias instaladas a la versión más reciente. Abre su menú en el juego con
Keybind settings ||| Ajustes de teclas
LMB ||| LMB
Larp Based ||| Basado en Larp
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| Carpeta de mods de Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| Inicia con Series S o Series X, obtén los archivos de runtime, instala o actualiza.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange es un mod de comercio para el juego. Instalar lo añade al runner que elijas, Actualizar mueve las copias instaladas a la versión más reciente, y Eliminar lo quita de nuevo. GitHub abre la página del proyecto con su código fuente, notas de versión e informes de errores.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| Mods para VIctory y los runners de larp
Native keyboard and mouse ||| Teclado y ratón nativos
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| Teclado y ratón nativos para el juego. Las teclas y botones del ratón van a las acciones propias del juego, así cada acción puede tener su propia tecla, los avisos en pantalla muestran esa tecla y el ratón gira la cámara 1:1. También: conducir con el ratón en vehículos, un teléfono de pantalla táctil que tocas con el ratón, y minijuegos con ratón como el gimnasio, la piscina y la pesca.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver es un script de VISE. Primero debes instalar Vise Mod en el runner.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver es un trabajo de viajes compartidos en el teléfono. Empieza un turno en su app Ober Driver, acepta o rechaza ofertas de viaje con un punto de recogida y un destino, y conduce casi cualquier vehículo. Los pasajeros esperan afuera o salen por la puerta, llegan a tu coche y reaccionan a cómo conduces. El pago y las propinas van a tu cuenta de BuckMe o en efectivo, y las estadísticas se guardan por partida. Instalar copia los scripts en cada runner que elijas. Buscar actualizaciones compara con la versión más reciente, y Eliminar borra solo los archivos de Ober Driver.
Open settings ||| Abrir ajustes
Open the Larp More Better GitHub page in your browser. ||| Abre la página de GitHub de Larp More Better en tu navegador.
Other Runners ||| Otros runners
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart añade una tienda al modo historia de VODKA. Su app de teléfono vende coches, casas, negocios, barcos y muebles del catálogo de Pandakea. Abre el teléfono en el juego para explorar y comprar. Funciona sin conexión, solo en modo historia. Instalar copia el mod en Vodka. La primera instalación descarga el paquete completo; las siguientes instalaciones y actualizaciones descargan solo la DLL.
Phone Apps ||| Apps de teléfono
Pick a release from the list. ||| Elige una versión de la lista.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| Pulsar
Remove JF PC Native Controls ||| Eliminar JF PC Native Controls
Remove Ober Driver from the runners ||| Eliminar Ober Driver de los runners
Remove VISE from the runners ||| Eliminar VISE de los runners
Remove the ViceX files (only the ones ViceX added) ||| Eliminar los archivos de ViceX (solo los que añadió ViceX)
Remove x3GPS.dll (only the copy the launcher made) ||| Eliminar x3GPS.dll (solo la copia que hizo el launcher)
Ride-hailing job ||| Trabajo de viajes compartidos
Runner ||| RUNNER
Shop mod ||| Mod de tienda
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| Las opciones gráficas del juego (resolución, tasa de fotogramas, escalador y más).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| La carpeta de mods de Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Se muestra una vez que Larp More Better está instalado. Esta carpeta no se puede cambiar aquí.
The newest release. ||| La versión más reciente.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| Menú de Trainer y Co-Op en línea para runners de DirectX 12. Genera vehículos y personajes, cambia opciones del jugador y del mundo, y juega en línea en sesiones cooperativas. Instalar pregunta para qué runner es. Ábrelo en el juego con
Trainer menu and script loader ||| Menú de trainer y cargador de scripts
Trainers ||| Trainers
Update now ||| Actualizar ahora
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| Versión: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX es un trainer gratuito del modo historia de GTA VI: 438 opciones en 12 idiomas, sin telemetría. Pulsa
in the game to open the menu. ||| en el juego para abrir el menú.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod es el extensor de scripts sobre el que corren el menú de trainer, los scripts de Luau y muchos mods. Abre el menú de trainer en el juego con
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI añade un menú de trainer que abres desde dentro del juego, con opciones que activas mientras juegas. Instalar descarga worldsmith.dll y lo copia en cada runner que elijas. Solo se ofrecen los runners instalados. Reinicia el juego y luego pulsa
for Darner, and ||| para Darner, y
for ReVIctory. ||| para ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| para Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy y CNF original,
opens and closes its menu. Works on game build 1.0.2.1 only. ||| abre y cierra su menú. Funciona solo en la compilación 1.0.2.1 del juego.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| mientras juegas para abrir el menú de teclas. Haz clic en una tecla y luego pulsa la nueva. Ajustes de teclas abre native-bindings.ini, donde se guardan las teclas.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS mejora el GPS dentro del juego. Su ruta usa calles sensatas, incluidas las de sentido contrario, y se dirige al lado correcto del marcador. Planifica por distancia más corta en lugar de más rápida, y te permite ajustar el zoom del minimapa. Clave:
Add JF PC Native Controls to which runner? ||| ¿A qué runner añadir JF PC Native Controls?
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| Añade los ID de tienda de Ultimate Edition y Vice City Pack a las opciones de inicio (
Auto Save cannot replace a shared saves folder. ||| Auto Save no puede reemplazar una carpeta de partidas compartida.
Automatic backup: ||| Copia de seguridad automática:
CNF-Larp was copied to ||| CNF-Larp se copió a
Check failed: ||| La comprobación falló:
Check the Custom Runner URL and source folder ||| Revisa la URL del Custom Runner y la carpeta de origen
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| Comprueba la versión más reciente de VIctory - Bogdy frente a la instalada. No se descarga nada.
Choose a VIctory - Bogdy mod ||| Elige un mod de VIctory - Bogdy
Choose a VIctory - Bogdy release to install: ||| Elige una versión de VIctory - Bogdy para instalar:
Choose a release to install. ||| Elige una versión para instalar.
Choose a release: ||| Elige una versión:
Choose the saves folder ||| Elige la carpeta de partidas
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| Elige tu tarjeta gráfica. Los archivos de runtime, las opciones de inicio y los ajustes del juego se configuran para ella.
Close any running game and wait for save or folder operations to finish before restoring. ||| Cierra cualquier juego en ejecución y espera a que terminen las operaciones de guardado o de carpetas antes de restaurar.
Close any running game and wait for save or folder operations to finish first. ||| Cierra cualquier juego en ejecución y espera a que terminen primero las operaciones de guardado o de carpetas.
Close the game first, then install JF PC Native Controls. ||| Cierra primero el juego y luego instala JF PC Native Controls.
Close the game first, then install PandaMart. ||| Cierra primero el juego y luego instala PandaMart.
Close the game first, then remove JF PC Native Controls. ||| Cierra primero el juego y luego elimina JF PC Native Controls.
Close the game first, then remove PandaMart. ||| Cierra primero el juego y luego elimina PandaMart.
Cool Start failed: ||| Cool Start falló:
Could not check for updates. See the log. ||| No se pudo buscar actualizaciones. Consulta el registro.
Could not check the release page: ||| No se pudo comprobar la página de versiones:
Could not delete darner.exe: ||| No se pudo eliminar darner.exe:
Could not delete everything about ReVIctory: ||| No se pudo eliminar todo sobre ReVIctory:
Could not delete everything about darner: ||| No se pudo eliminar todo sobre darner:
Could not delete everything: ||| No se pudo eliminar todo:
Could not delete victory.exe: ||| No se pudo eliminar victory.exe:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| No se pudo determinar la carpeta de datos de Vodka. Revisa LARP_DATA_DIR en Opciones de inicio.
Could not download Custom Radio with Vise Mod: ||| No se pudo descargar Custom Radio with Vise Mod:
Could not download Kerosene: ||| No se pudo descargar Kerosene:
Could not download Menyoo DX12: ||| No se pudo descargar Menyoo DX12:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| No se encontró la carpeta de datos de Vodka. Revisa LARP_DATA_DIR en Opciones de inicio.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| No se pudo obtener el instalador de Custom Radio with Vise Mod para eliminarlo:
Could not install SumoNoir Achievements: ||| No se pudo instalar SumoNoir Achievements:
Could not install World Smith Trainer VI: ||| No se pudo instalar World Smith Trainer VI:
Could not load the other releases from the release page: ||| No se pudieron cargar las otras versiones desde la página de versiones:
Could not load the saves list: ||| No se pudo cargar la lista de partidas:
Could not move CNF-Larp: ||| No se pudo mover CNF-Larp:
Could not move everything: ||| No se pudo mover todo:
Could not move the MiniXS folder: ||| No se pudo mover la carpeta de MiniXS:
Could not move the Vodka folder: ||| No se pudo mover la carpeta de Vodka:
Could not move the file: ||| No se pudo mover el archivo:
Could not open browser: ||| No se pudo abrir el navegador:
Could not open native-bindings.ini: ||| No se pudo abrir native-bindings.ini:
Could not open the file: ||| No se pudo abrir el archivo:
Could not open the folder: ||| No se pudo abrir la carpeta:
Could not open the music folder: ||| No se pudo abrir la carpeta de música:
Could not open truekeys.ini: ||| No se pudo abrir truekeys.ini:
Could not read local saves: ||| No se pudieron leer las partidas locales:
Could not read settings: ||| No se pudieron leer los ajustes:
Could not read the Custom Radio with Vise Mod release page: ||| No se pudo leer la página de versiones de Custom Radio with Vise Mod:
Could not read the Custom Radio with Vise Mod releases: ||| No se pudieron leer las versiones de Custom Radio with Vise Mod:
Could not read the Ober Driver release page: ||| No se pudo leer la página de versiones de Ober Driver:
Could not read the SumoNoir Achievements release page: ||| No se pudo leer la página de versiones de SumoNoir Achievements:
Could not read the SumoNoir Achievements releases: ||| No se pudieron leer las versiones de SumoNoir Achievements:
Could not read the VISE release page: ||| No se pudo leer la página de versiones de VISE:
Could not read the World Smith Trainer VI release page: ||| No se pudo leer la página de versiones de World Smith Trainer VI:
Could not read the World Smith Trainer VI releases: ||| No se pudieron leer las versiones de World Smith Trainer VI:
Could not rename the folder to CNF-Larp: ||| No se pudo renombrar la carpeta a CNF-Larp:
Could not start darner.exe: ||| No se pudo iniciar darner.exe:
Could not start the Custom Radio with Vise Mod installer: ||| No se pudo iniciar el instalador de Custom Radio with Vise Mod:
Could not start the Kerosene script: ||| No se pudo iniciar el script de Kerosene:
Could not start the Menyoo installer: ||| No se pudo iniciar el instalador de Menyoo:
Delete Achievements.dll from: ||| Eliminar Achievements.dll de:
Delete everything in the mods folder of ||| Eliminar todo en la carpeta de mods de
Delete failed: ||| Error al eliminar:
Delete worldsmith.dll from: ||| Eliminar worldsmith.dll de:
Download ||| Descargar
Download the newest Stable or Experimental source and build it. ||| Descarga la versión estable o experimental más reciente desde el código fuente y compílala.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| Descarga los archivos de runtime de Larp More Better. "Descargar todo" pone cada archivo en su carpeta bin, junto a larp.exe.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| Descarga la versión más reciente de VIctory - Bogdy y la descomprime en
ERROR: ||| ERROR:
Failed to delete FoxHound: ||| Error al eliminar FoxHound:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| Solo en el primer inicio: Vodka-RDNA compila shaders en tu tarjeta AMD. Puede tardar entre 10 y 25 minutos, y las cargas son lentas, así que no lo cierres.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub no dio un resumen SHA-256 para esta descarga de PandaMart, así que no se puede verificar. ¿Instalar igualmente?
Input: ||| Entrada:
Install " ||| Instalar "
Install Larp More Better first. ||| Instala primero Larp More Better.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| Instala VISE en los runners que elijas. Los runners no instalados no se pueden elegir.
Install VIctory - Bogdy first (Install / Update). ||| Instala primero VIctory - Bogdy (Instalar / Actualizar).
Install ViceX ||| Instalar ViceX
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| Instala primero Vodka. PandaMart va a la carpeta de mods junto a vodka.exe.
Install cancelled because a game, backup, or folder operation started while downloading. ||| Instalación cancelada porque se inició un juego, una copia de seguridad o una operación de carpeta mientras se descargaba.
Install cancelled. ||| Instalación cancelada.
Install did not finish. Check the log. ||| La instalación no terminó. Consulta el registro.
Install failed: ||| Error de instalación:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| Instala el script de Ober Driver en los runners que elijas. Los runners sin VISE 0.9.0 o posterior no se pueden elegir.
Install x3GPS ||| Instalar x3GPS
Installed (manual install). ||| Instalado (instalación manual).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| No se pudo instalar Leonida Exchange:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| Puede que no funcione en todos los runners. Se sabe que funciona en Vodka, Larpcity, Larp More Better y Original Larp.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile no se inició:
NVIDIA driver profile ||| Perfil de controlador NVIDIA
NVIDIA profile command timed out. ||| El comando de perfil NVIDIA agotó el tiempo.
NVIDIA profile query timed out. ||| La consulta del perfil NVIDIA agotó el tiempo.
NVIDIA profile… ||| Perfil NVIDIA…
NVIDIA shader heap unavailable. ||| Heap de shaders NVIDIA no disponible.
New Setup: MiniXS ||| Nueva configuración: MiniXS
No Custom Radio with Vise Mod release with ||| No hay ninguna versión de Custom Radio with Vise Mod con
No ViceX release with a vX.Y.Z tag was found. ||| No se encontró ninguna versión de ViceX con etiqueta vX.Y.Z.
No release with a zip was found on the release page. ||| No se encontró ninguna versión con zip en la página de versiones.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| Ningún runner tiene VISE 0.9.0 o posterior instalado. Instala primero VISE (tarjeta Vise Mod).
No saves folder yet: ||| Aún no hay carpeta de partidas:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| Aún no hay ningún runner compatible instalado. Instala primero Vodka, Vodka-RDNA, Larpcity, Larp More Better o VIctory - Bogdy.
No supported runner was found on this computer. ||| No se encontró ningún runner compatible en este equipo.
No verified saves folder is available for the selected runners. ||| No hay carpeta de partidas verificada disponible para los runners seleccionados.
No x3GPS release with a vX.Y.Z tag was found. ||| No se encontró ninguna versión de x3GPS con etiqueta vX.Y.Z.
Not saved: ||| No guardado:
Other mods in these runners still use VISE: ||| Otros mods en estos runners todavía usan VISE:
Output: ||| Salida:
Pre-Settings did not finish: ||| Preajustes no terminaron:
PresentMon ||| PresentMon
Re-Save failed: ||| Error al volver a guardar:
Re-Saved: ||| Vuelto a guardar:
Remove Leonida Exchange from: ||| Eliminar Leonida Exchange de:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| ¿Eliminar PandaMart de la carpeta de mods de VODKA? Se borran su DLL y su catálogo. Se conservan pandamart.ini (tus ajustes) y tus partidas.
Removed the ViceX files. ||| Archivos de ViceX eliminados.
Removed x3GPS. ||| x3GPS eliminado.
Restore " ||| Restaurar "
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| Seleccionar
Select Modmee Version ||| Seleccionar versión de Modmee
Select Version - VIctory - Bogdy ||| Seleccionar versión - VIctory - Bogdy
Select version ||| Elegir versión
Set your Game Folder in the launcher settings first. ||| Configura primero tu Carpeta del juego en los ajustes del launcher.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| Configurando Preajustes. Aplicando el perfil NVIDIA…
Setting up Pre-Settings. Downloading: ||| Configurando Preajustes. Descargando:
Setting up Pre-Settings. Writing launch options… ||| Configurando Preajustes. Escribiendo opciones de inicio…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| Configuración completa. Inicia el juego una vez: sus ajustes gráficos se escriben en cuanto el juego crea su archivo de ajustes.
Setup complete. You can start the game now. ||| Configuración completa. Ya puedes iniciar el juego.
Shader Replace ||| Shader Replace
Skipped ||| Omitido
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| Algo sigue en ejecución para este runner. Espera a que termine o detén el juego en su página.
That runner no longer has a saves folder. ||| Ese runner ya no tiene carpeta de partidas.
The Vodka folder was moved to: ||| La carpeta de Vodka se movió a:
The game's settings file is not there yet. Run Configure and start the game once. ||| Todavía no existe el archivo de ajustes del juego. Ejecuta Configurar e inicia el juego una vez.
The previous shared saves were kept at ||| Las partidas compartidas anteriores se conservaron en
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| La descarga del runtime no terminó. No se cambió nada más. Consulta el registro e inténtalo de nuevo.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| Las mismas opciones que el menú F10 del juego. Los cambios se guardan al instante; el juego los lee al iniciarse.
The save folder is gone. Start the game once, then press Refresh. ||| La carpeta de partidas desapareció. Inicia el juego una vez y luego pulsa Actualizar.
The settings file could not be read: ||| No se pudo leer el archivo de ajustes:
The update is ready. It installs when the running install or game has finished. ||| La actualización está lista. Se instala cuando termine la instalación o el juego en curso.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de JF PC Native Controls no tiene lista SHA-256, así que su descarga no se puede verificar. ¿Instalar igualmente?
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| Usar preajustes -
Use Pre-Settings for AMD ||| Usar preajustes para AMD
Use Pre-Settings for Nvidia ||| Usar preajustes para Nvidia
VISE was not removed, because its installer could not be downloaded: ||| VISE no se eliminó, porque no se pudo descargar su instalador:
ViceX is not installed for any runner. ||| ViceX no está instalado en ningún runner.
Vodka now uses ||| Vodka ahora usa
Wait until LMB has finished. ||| Espera a que termine LMB.
Which runner is ViceX for? ||| ¿Para qué runner es ViceX?
Which runner is x3GPS for? ||| ¿Para qué runner es x3GPS?
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe debe descargarse en la carpeta donde están tus archivos del juego y el exe del juego
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini se crea la primera vez que el juego se inicia con el mod. Inicia el juego una vez, ciérralo y luego vuelve a pulsar esto.
x3GPS is not installed for any runner. ||| x3GPS no está instalado en ningún runner.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| Funciona con: Darner, Larpcity (Comunidad), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| Funciona con: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| Funciona con: Vodka, Larpcity (Comunidad), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| Funciona con: Vodka, Larpcity (Comunidad), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Funciona con: Vodka, Larpcity (Comunidad), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Comunidad), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Comunidad), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Comunidad), Larp More Better, VIctory - Bogdy. Instalar lo añade a cada uno de estos que esté instalado. Larpcity, Larp More Better y VIctory - Bogdy tienen su env.ini modificado; tu propio env.ini se guarda como env-old.ini y se restaura con Eliminar.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Funciona con: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Comunidad), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Funciona con: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Comunidad), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| Funciona con: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: no se encontró ningún runner instalado para actualizar.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| Como Vodka ya no funciona con compilaciones, tus mods se han eliminado. Vuelve a descargarlos desde la página de Mods.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| Directo al juego, sin pulsar nada
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| Se salta las dos pulsaciones que el juego espera antes de empezar: la pantalla de inicio ACCOUNT PICKER / PLAYER y el mensaje «Controller Disconnected» que vendría después. El juego pasa directamente de la compilación de shaders a cargar tu partida más reciente.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| No se envía ni se simula ninguna entrada: el mod ejecuta el código del propio juego al que lleva una pulsación. El teclado, el ratón o el mando funcionan después como siempre.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Funciona con: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Cambia el código del propio juego en memoria, así que el runner da igual. Instalar pregunta cuál lo recibe y copia larp_skip_player_inputs.dll en su carpeta mods. Solo la versión 1.0.2.1 del juego: en cualquier otra versión el mod no cambia nada.
Open log ||| Abrir registro
Remove Skip Player Inputs ||| Quitar Skip Player Inputs
Add Skip Player Inputs to which runner? ||| ¿A qué runner añadir Skip Player Inputs?
Close the game first, then install Skip Player Inputs. ||| Cierra primero el juego y luego instala Skip Player Inputs.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta versión de Skip Player Inputs no tiene lista SHA-256, así que su descarga no se puede comprobar. ¿Instalarla de todos modos?
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0} está instalado en {1}. El próximo inicio va directo al juego.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| El mod escribe su registro la primera vez que el juego se inicia con él. Inicia el juego una vez y vuelve a pulsar aquí.
Could not open the log: {0} ||| No se pudo abrir el registro: {0}
Close the game first, then remove Skip Player Inputs. ||| Cierra primero el juego y luego quita Skip Player Inputs.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| ¿Quitar Skip Player Inputs? Su DLL se borra de cada runner que la tenga. La pantalla de inicio vuelve en el próximo inicio.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| No se encontró ninguna versión de Skip Player Inputs con larp_skip_player_inputs.dll.
Get DLSS Runtime ||| Obtener runtime de DLSS
Get FSR Runtime ||| Obtener runtime de FSR
Get SDL3 (Controller Support) ||| Obtener SDL3 (compatibilidad con mandos)
Downloading SDL3... ||| Descargando SDL3...
SDL3.dll is in the Darner folder. ||| SDL3.dll está en la carpeta de Darner.
SDL3 download failed. See the log. ||| Error al descargar SDL3. Consulta el registro.
Download the DLSS, FSR and SDL3 files Darner can use. ||| Descarga los archivos DLSS, FSR y SDL3 que Darner puede usar.
Graphics card ||| Tarjeta gráfica
Move Runner folder to another location ||| Mover la carpeta del runner a otra ubicación
Check updates for all mods ||| Buscar actualizaciones de todos los mods
Update all mods ||| Actualizar todos los mods
Another mod is being installed or checked. Wait for it to finish. ||| Se está instalando o comprobando otro mod. Espera a que termine.
Close the game first, then update the mods. ||| Cierra primero el juego y luego actualiza los mods.
Checking {0}... ||| Comprobando {0}...
Updating {0}... ||| Actualizando {0}...
Updates available: ||| Actualizaciones disponibles:
Updated: ||| Actualizados:
Could not check or update: ||| No se pudo comprobar o actualizar:
All installed mods are up to date. ||| Todos los mods instalados están al día.
Music in the game's radio ||| Música en la radio del juego
""";
}
