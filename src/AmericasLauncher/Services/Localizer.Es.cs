// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string EsData = """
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
Fix ||| Corrección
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
Best with AMD ||| Mejor con AMD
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
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| No se encontró un selector de archivos. Instala zenity o kdialog, o escribe la ruta en la caja y pulsa Enter.
The game folder does not exist: {0} ||| La carpeta del juego no existe: {0}
The game exe does not exist: {0} ||| El ejecutable del juego no existe: {0}
Local folder... ||| Carpeta local...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| Usa una carpeta de origen local en vez de una URL de GitHub: no se descarga, actualiza ni comprueba nada.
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
Frame generation ||| Generación de fotogramas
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
Game exe (game_scarlett_master.exe) ||| Ejecutable del juego (game_scarlett_master.exe)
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
Delete ||| Borrar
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
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Navega por el launcher con un mando Xbox (XInput): cruceta o stick izquierdo para moverte, A para elegir, B para volver, LB/RB para cambiar de página. Se pausa mientras corre un juego. Los mandos PlayStation funcionan con Steam Input o DS4Windows.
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
Frame rate ||| Tasa de fotogramas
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
•  Original CNF ||| •  Original CNF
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
  by ReTerryDavis |||   por ReTerryDavis
  by TrustNo1-Coder |||   por TrustNo1-Coder
  by readmet3xt-lab |||   por readmet3xt-lab
  by recklessfish |||   por recklessfish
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
Data is fetched live from  ||| Los datos se obtienen en directo desde 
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
Install failed:  ||| Error al instalar: 
Launch Options ||| Opciones de inicio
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
Choose a Vise Mod + Custom Radio version to download: ||| Elige una versión de Vise Mod + Custom Radio para descargar:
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
Could not download Vise Mod + Custom Radio:  ||| No se pudo descargar Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| No se pudo obtener el instalador de Vise Mod + Custom Radio para eliminarlo: 
Could not install SumoNoir Achievements:  ||| No se pudo instalar SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| No se pudo mover la carpeta de MiniXS: 
Could not move the Vodka folder:  ||| No se pudo mover la carpeta de Vodka: 
Could not open the music folder:  ||| No se pudo abrir la carpeta de música: 
Could not open truekeys.ini:  ||| No se pudo abrir truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| No se pudo leer la página de releases de SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| No se pudieron leer las releases de SumoNoir Achievements: 
Could not read the Vise Mod + Custom Radio release page:  ||| No se pudo leer la página de releases de Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| No se pudieron leer las releases de Vise Mod + Custom Radio: 
Could not start the Kerosene script:  ||| No se pudo iniciar el script de Kerosene: 
Could not start the Menyoo installer:  ||| No se pudo iniciar el instalador de Menyoo: 
Could not start the Vise Mod + Custom Radio installer:  ||| No se pudo iniciar el instalador de Vise Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Eliminar Achievements.dll de: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Descarga los archivos de runtime que usa Vodka. "Descargar todo" coloca cada archivo junto a vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| ¿Activar mods para Darner? Darner cargará todas las DLL de su carpeta de mods la próxima vez que se inicie.
Install Achievements.dll into: ||| Instalar Achievements.dll en:
Install an older SumoNoir Achievements ||| Instalar una versión anterior de SumoNoir Achievements
Install an older Vise Mod + Custom Radio ||| Instalar una versión anterior de Vise Mod + Custom Radio
Install into the plugins folder of: ||| Instalar en la carpeta de plugins de:
Installs on this PC ||| Instalados en este PC
Kerosene is not installed for any runner. ||| Kerosene no está instalado para ningún runner.
Larp build (not recognised) ||| Compilación de larp (no reconocida)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Mover carpeta de Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| No se encontró ninguna release de SumoNoir Achievements con Achievements.dll.
No Vise Mod + Custom Radio release with  ||| No se encontró ninguna release de Vise Mod + Custom Radio con 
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
Resolution ||| Resolución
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
SixM ||| SixM
More varied weather ||| Clima más variado
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Cuando este mod se ejecuta, se desactiva la opción Weather fix propia de Vodka.
Weather Settings ||| Ajustes del clima
Opens VarIableWeather.ini in the mods folder. ||| Abre VarIableWeather.ini en la carpeta de mods.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| El clima llega en rachas: primero el clima del juego, luego clima inestable de nubes, lluvia, truenos y tormentas. La instalación pregunta para qué runner es. Ajustes del clima edita VarIableWeather.ini (duración de las rachas, variación, huracanes).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Pulsa F8 en el juego para abrir el menú de SixM. Elige un servidor para unirte y jugar juntos.
Host server ||| Alojar servidor
Opens the hosting guide. ||| Abre la guía de alojamiento.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Multijugador para Larp: verse, conducir, luchar y hablar juntos. La instalación pregunta para qué runner es. Alojar servidor explica cómo ejecutar uno.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Oscuro
Light ||| Claro
System ||| Sistema
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Desactivado por defecto. Actívalo para compartir una sola carpeta de partidas entre los runners del mismo juego. Cada runner conserva su propia configuración.
""";
}
