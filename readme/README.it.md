<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>OFFRIMI UN CAFFÈ</b></a></h1>
<p align="center"><b>Puoi offrirmi un caffè per sostenere e sviluppare Americas Launcher. Ricorda: il Launcher è gratuito e rimarrà sempre gratuito!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">OFFRIMI UNA BIRRA</a></h3>
<p align="center"><b>Il gioco gira su Linux? Cin cin! Il prossimo giro per la versione Linux lo offri tu.</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | **Italiano** | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md)

## Indice

- [Funzionalità](#funzionalità)
- [Come si usa](#come-si-usa)
  - [1. Configura il gioco](#1-configura-il-gioco)
  - [2. Scegli un runner](#2-scegli-un-runner)
  - [3. Installa (scarica e compila) il runner](#3-installa-scarica-e-compila-il-runner)
  - [4. Avvia il gioco](#4-avvia-il-gioco)
  - [Come funziona ogni runner](#come-funziona-ogni-runner)
  - [Runner personalizzati](#runner-personalizzati)
  - [Quick Play nella schermata Home](#quick-play-nella-schermata-home)
- [Runner supportati](#runner-supportati)
- [Utilizzo](#utilizzo)
- [Licenza](#licenza)

# Americas Launcher

Un launcher moderno per Windows che configura, aggiorna, compila e avvia automaticamente i livelli di compatibilità Xbox Series X|S (GDK) su Windows, con monitoraggio in tempo reale dei progressi del port.

> Questo progetto è destinato **solo ai giochi che possiedi legalmente**, estratti sul tuo PC. Americas Launcher **non** include, scarica o distribuisce giochi, chiavi o file SDK della console.

![Americas Launcher - Home](../docs/images/home-view.png)


## Funzionalità

- **Interfaccia moderna 720p:** Interfaccia scura con 8 schede runner selezionabili.
- **Installazione / Aggiornamento con un clic:** Controlla e installa le dipendenze mancanti tramite `winget` (Git, Visual Studio C++ Build Tools, Rust), clona e compila localmente ogni runner.
- **Console integrata:** L'output del runner e i log di compilazione shader/pipeline vengono mostrati direttamente nel launcher.
- **Stop Game:** Il pulsante di avvio diventa **Stop Game** per fermare il gioco o la compilazione in qualsiasi momento.
- **Impostazioni per runner:** Opzioni dedicate di **Pipeline**, **Xbox Series X/S** e **Risoluzione** (`540p`, `720p`, `1080p`, `2K`, `4K`) per ogni runner.
- **Stato del port in tempo reale:** Monitoraggio tramite [Portwatch VI](https://portwatch-vi.xyz/).
- **Custom Runner:** in **Settings > Custom Runners** puoi aggiungere fino a tre runner tuoi (Custom Runner 1, 2 e 3): incolla l'URL di un repository GitHub (senza `.git`) e il launcher lo clona, compila e avvia come ogni altro runner. Il repository deve compilarsi come un fork di VIctory (`cargo build --release`, `target\release\victory.exe`). Puoi rinominarli nella pagina Launch con la matita sulla scheda.
- **Home:** il launcher si apre su Home, con **Quick Play** (configura un runner una volta, poi Check Update, Build e Play), le Release Notes e un elenco Planned / Future Updates.
- **Pagina Nvidia - VIctory:** pagina dedicata sotto Launch: Install / Check for updates, Play with Framegen, impostazioni DLSS, mouse e tastiera e un log proprio.
- **Save e Mods (solo Nvidia - VIctory):** mostrano la cartella dei salvataggi del gioco e la cartella dei mod (`%LOCALAPPDATA%\victory\mods`) e permettono di aprirle.
- **Auto Update:** se attivo in Settings, le nuove versioni del launcher si installano all'avvio senza alcun clic.

## Come si usa

Questa parte spiega passo dopo passo come usare il launcher, pensata per chi non l'ha mai usato.

### 1. Configura il gioco

1. Apri **Settings** nella barra laterale a sinistra.
2. Scegli la tua **Game Folder** (la cartella con i file di gioco non compressi) e il tuo **Game Executable** (`Game.exe`).

### 2. Scegli un runner

Un *runner* è il programma che avvia il gioco. Vai su **Launch** e clicca sulla scheda del runner che vuoi usare. La scheda scelta viene evidenziata e la usano tutti i pulsanti di quella pagina.

### 3. Installa (scarica e compila) il runner

Clicca **Install / Update** nella pagina Launch. Il launcher fa tutto per te:

- Controlla gli strumenti necessari a un runner (Git, Visual Studio C++ Build Tools e Rust) e installa con `winget` quelli mancanti. La prima volta può richiedere diversi minuti.
- La maggior parte dei runner sono **progetti sorgente**: il launcher scarica il codice da GitHub o Codefloe con `git` e lo **compila** sul tuo PC. Puoi seguire ogni passo nel riquadro del log in basso.
- Al termine la scheda indica che il runner è installato. Più tardi, **Check Update / Update** ottiene la versione più recente.

### 4. Avvia il gioco

Clicca **Launch Game**. Prima compare un breve avviso. Clicca **Stop Game** (lo stesso pulsante) per chiudere il gioco. La prima volta che giochi, il gioco crea la sua cache degli shader, quindi il secondo e il terzo avvio sono più fluidi.

### Come funziona ogni runner

La maggior parte segue i passi qui sopra. Questi quattro funzionano in modo diverso:

- **Darner (Old Nvidia-VIctory):** ha una pagina propria sotto **Launch** invece di una scheda normale.
  - **Install last** scarica il `darner.exe` più recente dalle sue [release su Codefloe](https://codefloe.com/TrustNo1/Darner/releases). **Install old** ti permette di scegliere una release precedente, per esempio se quella più recente dà problemi.
  - Entrambi chiedono prima la cartella con i file del gioco.
  - **Check for updates** ti dice se c'è una versione più recente.
  - **Play with Framegen** avvia il gioco. Il suo output e una casella di input compaiono nella pagina.
  - Una volta in gioco, premi **F1** per aprire il menu impostazioni del gioco.
- **FoxHound:** funziona da solo, come programma separato. È una sottopagina di **Launch**, non una scheda runner.
  - **Install** scarica lo zip di FoxHound dall'ultima release e lo decomprime per te.
  - **Open FoxHound** avvia `Foxhound.exe`, che ha una finestra impostazioni propria.
  - In gioco, premi **F1** per le impostazioni di FoxHound.
- **Leila:** viene scaricato come `leila.exe` già pronto, quindi non si compila nulla.
  - Usa **Install last** (la release più recente) o **Install old** (scegline una precedente) nella scheda Launch. Scegli tu la cartella in cui mettere `leila.exe`.
  - **Launch** avvia `leila.exe` senza opzioni extra. Leila crea da sola la sua cartella di gioco e le sue impostazioni.
  - I pulsanti GPU e Console di Leila sono disattivati e non si possono cambiare, perché Leila non li usa.
- **XCL:** esegue il gioco direttamente dalla tua cartella di gioco non compressa. I file di gioco non vengono mai modificati. Il primo avvio prepara gli shader del gioco nella sua finestra, quindi richiede più tempo; i successivi sono più rapidi.

### Runner personalizzati

Puoi aggiungere fino a tre runner tuoi (**Custom Runner 1, 2 e 3**):

1. Apri **Settings > Custom Runners**.
2. Incolla l'indirizzo GitHub del progetto (senza `.git`).
3. Il launcher lo scarica, lo compila e lo avvia come qualsiasi altro runner.
4. Per dargli il nome che preferisci, clicca sulla matita della sua scheda nella pagina Launch.

Il tuo progetto deve compilarsi come un fork di VIctory: `cargo build --release`, che crea `target\release\victory.exe`. Altrimenti la compilazione fallirà.

### Quick Play nella schermata Home

La schermata **Home** si apre per prima e ha **Quick Play** a sinistra.

1. Clicca sull'**ingranaggio** del runner e configuralo una volta sola. Le sue impostazioni si aprono in una finestra a comparsa.
2. Poi usa i tre pulsanti:
   - **Check Update / Update** scarica la versione più recente del runner.
   - **Build** lo ricompila, per esempio dopo un aggiornamento.
   - **Play** avvia il gioco con quel runner.
3. L'ingranaggio ha anche **Change Settings**, **New Setup** (configura di nuovo da zero) e **Delete Setup** (elimina la configurazione salvata).

Le **Release Notes** sono sul lato destro di Home, e l'elenco **Planned / Future Updates** è sotto Quick Play.

## Runner supportati

| Runner | Basato su | Ideale per | Repository |
|---|---|---|---|
| **XCL** | Livello di compatibilità Xbox Series indipendente | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | Fork di VIctory | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | Fork di VIctory | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | Livello di compatibilità VIctory originale | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | Fork di VIctory | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | Fork di VIctory (basato su AvatarManz) | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | Fork di VIctory | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | Il tuo repository (si compila come un fork di VIctory) | Unknown | L'URL inserito in Settings > Custom Runners |

_I Custom Runner sono progetti di terze parti che aggiungi tu; controlla il loro codice prima di eseguirli._

## Utilizzo

1. Apri **Settings** e seleziona **Game Folder** e **Game Executable** (`Game.exe`).
2. Vai su **Launch** e seleziona il runner desiderato.
3. Clicca su **Install / Update** per installare le dipendenze e compilare.
4. Clicca su **Launch Game**.

## Licenza

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
