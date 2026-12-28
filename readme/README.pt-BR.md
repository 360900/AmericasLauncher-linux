<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>ME PAGUE UM CAFÉ</b></a></h1>
<p align="center"><b>Você pode me pagar um café para apoiar e desenvolver o Americas Launcher. Lembre-se: o Launcher é gratuito e sempre será!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">ME PAGUE UMA CERVEJA</a></h3>
<p align="center"><b>O jogo rodou no Linux? Saúde! A próxima rodada da versão Linux é por sua conta.</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | **Português (BR)** | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md)

## Índice

- [Recursos](#recursos)
- [Como usar](#como-usar)
  - [1. Configure seu jogo](#1-configure-seu-jogo)
  - [2. Escolha um runner](#2-escolha-um-runner)
  - [3. Instale (baixe e compile) o runner](#3-instale-baixe-e-compile-o-runner)
  - [4. Inicie o jogo](#4-inicie-o-jogo)
  - [Como cada runner funciona](#como-cada-runner-funciona)
  - [Runners personalizados](#runners-personalizados)
  - [Quick Play na tela Home](#quick-play-na-tela-home)
- [Runners suportados](#runners-suportados)
- [Como usar](#como-usar)
- [Licença](#licença)

# Americas Launcher

Um launcher moderno para Windows que configura, atualiza, compila e executa automaticamente camadas de compatibilidade do Xbox Series X|S (GDK) no Windows — com acompanhamento ao vivo do progresso do port.

> Este projeto destina-se **apenas a jogos que você possui legalmente**, extraídos no seu próprio PC. O Americas Launcher **não** inclui, baixa ou distribui jogos, chaves ou arquivos SDK de console.

![Americas Launcher - Home](../docs/images/home-view.png)


## Recursos

- **Interface moderna 720p:** Visual escuro com 8 cartões de runners selecionáveis.
- **Instalação / Atualização em um clique:** Verifica e instala dependências via `winget` (Git, Visual Studio C++ Build Tools, Rust), clona e compila localmente cada runner.
- **Console integrado:** A saída do runner e os logs de compilação de shaders/pipelines aparecem diretamente no launcher.
- **Stop Game:** O botão de iniciar vira **Stop Game** para encerrar o jogo ou a compilação a qualquer momento.
- **Configurações por runner:** Opções individuais de **Pipeline**, **Xbox Series X/S** e **Resolução** (`540p`, `720p`, `1080p`, `2K`, `4K`).
- **Status do port ao vivo:** Acompanhamento em tempo real pelo [Portwatch VI](https://portwatch-vi.xyz/).
- **Custom Runners:** em **Settings > Custom Runners** você pode adicionar até três runners próprios (Custom Runner 1, 2 e 3): cole a URL de um repositório do GitHub (sem `.git`) e o launcher o clona, compila e inicia como qualquer outro runner. O repositório precisa compilar como um fork do VIctory (`cargo build --release`, `target\release\victory.exe`). Você pode renomeá-los na página Launch com o lápis do cartão.
- **Home:** o launcher abre na Home, com **Quick Play** (configure um runner uma vez e depois Check Update, Build e Play), as Release Notes e uma lista de Planned / Future Updates.
- **Página Nvidia - VIctory:** página própria dentro de Launch: Install / Check for updates, Play with Framegen, configurações de DLSS, mouse e teclado e um log próprio.
- **Save e Mods (somente Nvidia - VIctory):** mostram a pasta de saves do jogo e a pasta de mods (`%LOCALAPPDATA%\victory\mods`) e permitem abri-las.
- **Auto Update:** se ativado em Settings, as novas versões do launcher são instaladas ao iniciar, sem clicar em nada.

## Como usar

Esta parte explica passo a passo como usar o launcher, pensada para quem nunca usou.

### 1. Configure seu jogo

1. Abra **Settings** na barra lateral esquerda.
2. Escolha a sua **Game Folder** (a pasta com os arquivos do jogo descompactados) e o seu **Game Executable** (`Game.exe`).

### 2. Escolha um runner

Um *runner* é o programa que inicia o seu jogo. Vá em **Launch** e clique no cartão do runner que quiser usar. O cartão escolhido fica destacado, e todos os botões da página usam ele.

### 3. Instale (baixe e compile) o runner

Clique em **Install / Update** na página Launch. O launcher faz tudo para você:

- Verifica as ferramentas de que um runner precisa (Git, Visual Studio C++ Build Tools e Rust) e instala as que faltarem com o `winget`. Na primeira vez pode levar vários minutos.
- A maioria dos runners são **projetos de código-fonte**: o launcher baixa o código do GitHub ou do Codefloe com `git` e o **compila** no seu PC. Você acompanha cada passo na caixa de log embaixo.
- Quando terminar, o cartão mostra que o runner está instalado. Depois, **Check Update / Update** baixa a versão mais nova.

### 4. Inicie o jogo

Clique em **Launch Game**. Antes aparece um aviso rápido. Clique em **Stop Game** (o mesmo botão) para fechar o jogo. Na primeira vez que jogar, o jogo cria o cache de shaders, então o segundo e o terceiro início ficam mais suaves.

### Como cada runner funciona

A maioria segue os passos acima. Estes quatro funcionam de outro jeito:

- **Darner (Old Nvidia-VIctory):** tem uma página própria em **Launch**, em vez de um cartão comum.
  - **Install last** baixa o `darner.exe` mais recente das suas [releases no Codefloe](https://codefloe.com/TrustNo1/Darner/releases). **Install old** deixa escolher uma versão anterior, por exemplo se a mais nova tiver algum problema.
  - Os dois pedem primeiro a pasta com os arquivos do jogo.
  - **Check for updates** avisa se há uma versão mais nova.
  - **Play with Framegen** inicia o jogo. A saída dele e uma caixa de entrada aparecem na página.
  - Já no jogo, pressione **F1** para abrir o menu de configurações do jogo.
- **FoxHound:** funciona sozinho, como um programa separado. É uma subpágina de **Launch**, não um cartão de runner.
  - **Install** baixa o zip do FoxHound da última release e o descompacta para você.
  - **Open FoxHound** inicia o `Foxhound.exe`, que tem a própria janela de configurações.
  - No jogo, pressione **F1** para as configurações do FoxHound.
- **Leila:** é baixada como um `leila.exe` pronto, então nada é compilado.
  - Use **Install last** (a release mais recente) ou **Install old** (escolha uma anterior) na aba Launch. Você escolhe a pasta onde o `leila.exe` vai ficar.
  - **Launch** inicia o `leila.exe` sem opções extras. A Leila cria a própria pasta do jogo e as próprias configurações.
  - Os botões GPU e Console da Leila ficam desligados e não podem ser alterados, porque a Leila não os usa.
- **XCL:** roda o jogo direto da sua pasta de jogo descompactada. Os arquivos do jogo nunca são alterados. O primeiro início prepara os shaders do jogo em uma janela própria, então demora mais; os seguintes são mais rápidos.

### Runners personalizados

Você pode adicionar até três runners seus (**Custom Runner 1, 2 e 3**):

1. Abra **Settings > Custom Runners**.
2. Cole o endereço do projeto no GitHub (sem `.git`).
3. O launcher baixa, compila e inicia como qualquer outro runner.
4. Para dar o nome que preferir, clique no lápis do cartão na página Launch.

Seu projeto precisa compilar como um fork do VIctory: `cargo build --release`, que gera `target\release\victory.exe`. Senão, a compilação vai falhar.

### Quick Play na tela Home

A tela **Home** abre primeiro e tem o **Quick Play** à esquerda.

1. Clique na **engrenagem** do runner e configure uma vez. As configurações dele abrem em uma janela pop-up.
2. Depois use os três botões:
   - **Check Update / Update** pega a versão mais nova do runner.
   - **Build** compila de novo, por exemplo depois de uma atualização.
   - **Play** inicia o jogo com esse runner.
3. A engrenagem também tem **Change Settings**, **New Setup** (configurar de novo do zero) e **Delete Setup** (apagar a configuração salva).

As **Release Notes** ficam à direita da Home, e a lista **Planned / Future Updates** fica embaixo do Quick Play.

## Runners suportados

| Runner | Baseado em | Melhor com | Repositório |
|---|---|---|---|
| **XCL** | Camada de compatibilidade Xbox Series independente | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | Fork do VIctory | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | Fork do VIctory | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | Camada de compatibilidade VIctory original | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | Fork do VIctory | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | Fork do VIctory (baseado no AvatarManz) | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | Fork do VIctory | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | Seu próprio repositório (compila como um fork do VIctory) | Unknown | A URL que você informa em Settings > Custom Runners |

_Custom Runners são projetos de terceiros que você mesmo adiciona; revise o código antes de executá-los._

## Como usar

1. Abra **Settings** e selecione **Game Folder** e **Game Executable** (`Game.exe`).
2. Vá para **Launch** e clique no runner desejado.
3. Clique em **Install / Update** para instalar as dependências e compilar.
4. Clique em **Launch Game**.

## Licença

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
