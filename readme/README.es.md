<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>INVÍTAME A UN CAFÉ</b></a></h1>
<p align="center"><b>Puedes invitarme a un café para apoyar y desarrollar Americas Launcher. ¡Recuerda que el Launcher es gratuito y siempre lo será!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">INVÍTAME A UNA CERVEZA</a></h3>
<p align="center"><b>¿El juego ya corre en Linux? ¡Salud! La próxima ronda de la versión de Linux la pagas tú.</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | **Español** | [Italiano](README.it.md) | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md)

## Contenido

- [Características](#características)
- [Cómo usar](#cómo-usar)
  - [1. Configura tu juego](#1-configura-tu-juego)
  - [2. Elige un runner](#2-elige-un-runner)
  - [3. Instala (descarga y compila) el runner](#3-instala-descarga-y-compila-el-runner)
  - [4. Inicia el juego](#4-inicia-el-juego)
  - [Cómo funciona cada runner](#cómo-funciona-cada-runner)
  - [Runners personalizados](#runners-personalizados)
  - [Quick Play en la pantalla Home](#quick-play-en-la-pantalla-home)
- [Runners compatibles](#runners-compatibles)
- [Uso](#uso)
- [Licencia](#licencia)

# Americas Launcher

Un lanzador moderno para Windows que configura, actualiza, compila y ejecuta automáticamente capas de compatibilidad de Xbox Series X|S (GDK) en Windows, con seguimiento en vivo del progreso del port.

> Este proyecto está destinado **únicamente a juegos que poseas legalmente**, descomprimidos en tu propia PC. Americas Launcher **no** incluye, descarga ni distribuye juegos, claves ni archivos SDK de consola.

![Americas Launcher - Home](../docs/images/home-view.png)


## Características

- **Interfaz moderna 720p:** Interfaz oscura con 8 tarjetas de runners seleccionables.
- **Instalación / Actualización en un clic:** Verifica e instala dependencias faltantes con `winget` (Git, Visual Studio C++ Build Tools, Rust), clona y compila localmente cada runner.
- **Consola integrada:** La salida del runner y los registros de compilación de shaders/pipelines se muestran directamente en el lanzador.
- **Stop Game:** El botón de inicio cambia a **Stop Game** para detener el juego o la compilación en cualquier momento.
- **Ajustes por runner:** Opciones individuales de **Pipeline**, **Xbox Series X/S** y **Resolución** (`540p`, `720p`, `1080p`, `2K`, `4K`).
- **Estado del port en vivo:** Seguimiento en tiempo real con [Portwatch VI](https://portwatch-vi.xyz/).
- **Custom Runners:** en **Settings > Custom Runners** puedes añadir hasta tres runners propios (Custom Runner 1, 2 y 3): pega la URL de un repositorio de GitHub (sin `.git`) y el launcher lo clona, compila e inicia como cualquier otro runner. El repositorio debe compilarse como un fork de VIctory (`cargo build --release`, `target\release\victory.exe`). Puedes renombrarlos en la página Launch con el lápiz de la tarjeta.
- **Home:** el launcher se abre en Home, con **Quick Play** (configura un runner una vez y luego Check Update, Build y Play), las Release Notes y una lista de Planned / Future Updates.
- **Página Nvidia - VIctory:** página propia dentro de Launch: Install / Check for updates, Play with Framegen, ajustes de DLSS, ratón y teclado, y su propio registro.
- **Save y Mods (solo Nvidia - VIctory):** muestran la carpeta de partidas guardadas y la carpeta de mods (`%LOCALAPPDATA%\victory\mods`) y permiten abrirlas.
- **Auto Update:** si está activado en Settings, las nuevas versiones del launcher se instalan al iniciar, sin hacer clic en nada.

## Cómo usar

Esta parte explica paso a paso cómo usar el launcher, pensada para quien nunca lo ha usado.

### 1. Configura tu juego

1. Abre **Settings** en la barra lateral izquierda.
2. Elige tu **Game Folder** (la carpeta con los archivos del juego sin comprimir) y tu **Game Executable** (`Game.exe`).

### 2. Elige un runner

Un *runner* es el programa que inicia tu juego. Ve a **Launch** y haz clic en la tarjeta del runner que quieras. La tarjeta elegida se resalta y la usan todos los botones de esa página.

### 3. Instala (descarga y compila) el runner

Haz clic en **Install / Update** en la página Launch. El launcher hace todo por ti:

- Comprueba las herramientas que necesita un runner (Git, Visual Studio C++ Build Tools y Rust) e instala las que falten con `winget`. La primera vez puede tardar varios minutos.
- La mayoría de runners son **proyectos de código fuente**: el launcher descarga el código de GitHub o Codefloe con `git` y lo **compila** en tu PC. Puedes seguir cada paso en el cuadro de registro de abajo.
- Al terminar, la tarjeta indica que el runner está instalado. Más adelante, **Check Update / Update** obtiene la versión más reciente.

### 4. Inicia el juego

Haz clic en **Launch Game**. Antes aparece un aviso breve. Haz clic en **Stop Game** (el mismo botón) para cerrar el juego. La primera vez que juegas, el juego crea su caché de shaders, así que el segundo y el tercer inicio son más fluidos.

### Cómo funciona cada runner

La mayoría sigue los pasos de arriba. Estos cuatro funcionan de otra forma:

- **Darner (Old Nvidia-VIctory):** tiene su propia página en **Launch** en lugar de una tarjeta normal.
  - **Install last** descarga el `darner.exe` más reciente de sus [releases en Codefloe](https://codefloe.com/TrustNo1/Darner/releases). **Install old** te deja elegir una versión anterior, por ejemplo si la más nueva da problemas.
  - Ambas piden primero la carpeta con los archivos del juego.
  - **Check for updates** te avisa si hay una versión más nueva.
  - **Play with Framegen** inicia el juego. Su salida y un cuadro de entrada aparecen en la página.
  - Dentro del juego, pulsa **F1** para abrir el menú de ajustes del juego.
- **FoxHound:** funciona por separado, como un programa independiente. Es una subpágina de **Launch**, no una tarjeta de runner.
  - **Install** descarga el zip de FoxHound de su última release y lo descomprime por ti.
  - **Open FoxHound** inicia `Foxhound.exe`, que tiene su propia ventana de ajustes.
  - En el juego, pulsa **F1** para los ajustes de FoxHound.
- **Leila:** se descarga como un `leila.exe` ya listo, así que no se compila nada.
  - Usa **Install last** (la versión más reciente) o **Install old** (elige una anterior) en la pestaña Launch. Tú eliges la carpeta donde se guardará `leila.exe`.
  - **Launch** inicia `leila.exe` sin opciones extra. Leila crea su propia carpeta de juego y sus ajustes.
  - Los botones GPU y Console de Leila están desactivados y no se pueden cambiar, porque Leila no los usa.
- **XCL:** ejecuta el juego directamente desde tu carpeta de juego sin comprimir. Los archivos del juego nunca se modifican. El primer inicio prepara los shaders del juego en su propia ventana, así que tarda más; los siguientes son más rápidos.

### Runners personalizados

Puedes añadir hasta tres runners propios (**Custom Runner 1, 2 y 3**):

1. Abre **Settings > Custom Runners**.
2. Pega la dirección de GitHub del proyecto (sin `.git`).
3. El launcher lo descarga, lo compila y lo inicia como cualquier otro runner.
4. Para darle un nombre a tu gusto, haz clic en el lápiz de su tarjeta en la página Launch.

Tu proyecto debe compilarse igual que un fork de VIctory: `cargo build --release`, que crea `target\release\victory.exe`. Si no, la compilación fallará.

### Quick Play en la pantalla Home

La pantalla **Home** se abre primero y tiene **Quick Play** a la izquierda.

1. Haz clic en el **engranaje** del runner y configúralo una vez. Sus ajustes se abren en una ventana emergente.
2. Después usa los tres botones:
   - **Check Update / Update** obtiene la versión más reciente del runner.
   - **Build** lo vuelve a compilar, por ejemplo tras una actualización.
   - **Play** inicia el juego con ese runner.
3. El engranaje también tiene **Change Settings**, **New Setup** (configurar de nuevo desde cero) y **Delete Setup** (borrar la configuración guardada).

Las **Release Notes** están a la derecha de Home, y la lista **Planned / Future Updates** está bajo Quick Play.

## Runners compatibles

| Runner | Basado en | Mejor con | Repositorio |
|---|---|---|---|
| **XCL** | Capa de compatibilidad independiente Xbox Series | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | Fork de VIctory | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | Fork de VIctory | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | Capa de compatibilidad VIctory original | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | Fork de VIctory | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | Fork de VIctory (basado en AvatarManz) | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | Fork de VIctory | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | Tu propio repositorio (se compila como un fork de VIctory) | Unknown | La URL que introduces en Settings > Custom Runners |

_Los Custom Runners son proyectos de terceros que añades tú; revisa su código antes de ejecutarlos._

## Uso

1. Abre **Settings** y selecciona **Game Folder** y **Game Executable** (`Game.exe`).
2. Ve a **Launch** y selecciona el runner que desees.
3. Haz clic en **Install / Update** para instalar dependencias y compilar.
4. Haz clic en **Launch Game**.

## Licencia

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
