<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>请我喝杯咖啡</b></a></h1>
<p align="center"><b>您可以请我喝杯咖啡，以支持并推动 Americas Launcher 的开发。请记住，启动器是免费的，并且将永远保持免费！</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">请我喝杯啤酒</a></h3>
<p align="center"><b>游戏在 Linux 上跑起来了？干杯！Linux 版的下一轮你请。</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | **中文** | [Español](README.es.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md)

## 目录

- [功能特性](#功能特性)
- [使用方法](#使用方法)
  - [1. 设置游戏](#1-设置游戏)
  - [2. 选择 runner](#2-选择-runner)
  - [3. 安装（下载并编译）runner](#3-安装下载并编译runner)
  - [4. 启动游戏](#4-启动游戏)
  - [各 runner 的工作方式](#各-runner-的工作方式)
  - [自定义 runner（Custom Runners）](#自定义-runnercustom-runners)
  - [主页上的 Quick Play](#主页上的-quick-play)
- [支持的 Runner](#支持的-runner)
- [使用方法](#使用方法)
- [许可证](#许可证)

# Americas Launcher

一个现代化的 Windows 启动器，可在 Windows 上自动配置、更新、编译和启动 Xbox Series X|S (GDK) 兼容层，并内置实时移植进度追踪功能。

> 本项目**仅适用于您合法拥有**且已解压到自己电脑上的游戏。Americas Launcher **不**包含、下载或分发任何游戏、密钥或主机 SDK 文件。

![Americas Launcher - Home](../docs/images/home-view.png)


## 功能特性

- **现代 720p 界面：** 深色界面，支持 8 个可选 Runner 卡片。
- **一键安装 / 更新：** 通过 `winget` 自动检查并安装缺失的依赖（Git、Visual Studio C++ Build Tools、Rust），克隆并本地编译各个 Runner。
- **集成控制台输出：** Runner 输出和启动前着色器/管线编译日志直接显示在启动器日志框中。
- **Stop Game：** 点击启动后按钮变为 **Stop Game**，可随时停止游戏或管线编译进程。
- **Runner 设置：** 为每个 Runner 单独配置 **Pipeline**、**Xbox Series X/S** 和 **分辨率**（`540p`、`720p`、`1080p`、`2K`、`4K`）。
- **实时移植状态：** 由 [Portwatch VI](https://portwatch-vi.xyz/) 提供实时进度追踪。
- **自定义 Runner：** 在 **Settings > Custom Runners** 中最多可添加三个自己的 Runner（Custom Runner 1、2、3）：粘贴 GitHub 仓库地址（不带 `.git`），启动器会像其他 Runner 一样克隆、编译并启动它。仓库必须能像 VIctory 分支一样编译（`cargo build --release`，`target\release\victory.exe`）。可在 Launch 页面用卡片上的铅笔图标重命名。
- **Home：** 启动器以 Home 页面打开：**Quick Play**（只需设置一次 Runner，之后 Check Update、Build、Play）、Release Notes 以及 Planned / Future Updates 列表。
- **Nvidia - VIctory 页面：** 位于 Launch 下的独立页面：Install / Check for updates、Play with Framegen、DLSS 设置、鼠标和键盘，以及独立的日志。
- **Save 和 Mods（仅限 Nvidia - VIctory）：** 显示游戏的存档文件夹和 mods 文件夹（`%LOCALAPPDATA%\victory\mods`），并可打开它们。
- **Auto Update：** 在 Settings 中开启后，新版本启动器会在启动时自动安装，无需任何点击。

## 使用方法

本节按步骤说明如何使用启动器，适合从未使用过它的用户。

### 1. 设置游戏

1. 打开左侧边栏的 **Settings（设置）**。
2. 选择 **Game Folder（游戏文件夹）**（存放已解包游戏文件的文件夹）和 **Game Executable（游戏可执行文件）**（`Game.exe`）。

### 2. 选择 runner

*Runner* 是启动游戏的程序。进入 **Launch** 页面，点击你要使用的 runner 卡片。被选中的卡片会高亮显示，该页面上的所有按钮都会使用它。

### 3. 安装（下载并编译）runner

在 Launch 页面点击 **Install / Update**。启动器会替你完成全部操作：

- 检查 runner 需要的工具（Git、Visual Studio C++ Build Tools 和 Rust），缺少的会通过 `winget` 自动安装。首次可能需要几分钟。
- 大多数 runner 是**源代码项目**：启动器通过 `git` 从 GitHub 或 Codefloe 下载源代码，并在你的电脑上**编译**。每一步都可以在底部的日志框中看到。
- 完成后卡片会显示 runner 已安装。之后点击 **Check Update / Update** 即可获取最新版本。

### 4. 启动游戏

点击 **Launch Game**，会先出现一个简短提示。点击 **Stop Game**（同一个按钮）即可关闭游戏。第一次游玩时游戏会生成着色器缓存，因此第二次和第三次启动会更流畅。

### 各 runner 的工作方式

大多数 runner 按上述步骤使用。以下四个的工作方式不同：

- **Darner (Old Nvidia-VIctory)：** 它在 **Launch** 下有自己的页面，而不是普通卡片。
  - **Install last** 会从 [Codefloe 发布页](https://codefloe.com/TrustNo1/Darner/releases) 下载最新的 `darner.exe`。**Install old** 可以选择较早的版本，例如最新版有问题时。
  - 两者都会先询问游戏文件所在的文件夹。
  - **Check for updates** 会告诉你是否有更新的版本。
  - **Play with Framegen** 启动游戏，其输出和输入框会显示在页面上。
  - 进入游戏后，按 **F1** 打开游戏自带的设置菜单。
- **FoxHound：** 作为独立程序单独运行。它是 **Launch** 下的子页面，而不是 runner 卡片。
  - **Install** 会从最新发布版下载 FoxHound 的 zip 包并为你解压。
  - **Open FoxHound** 启动 `Foxhound.exe`，它有自己的设置窗口。
  - 在游戏中按 **F1** 打开 FoxHound 的设置。
- **Leila：** 以现成的 `leila.exe` 形式下载，因此不需要编译。
  - 在 Launch 页面使用 **Install last**（最新版）或 **Install old**（选择较早的版本）。你需要选择 `leila.exe` 存放的文件夹。
  - **Launch** 会不带任何额外参数地启动 `leila.exe`。Leila 会自行创建游戏文件夹和设置。
  - Leila 的 GPU 和 Console 按钮已关闭且无法更改，因为 Leila 不使用它们。
- **XCL：** 直接从你已解包的游戏文件夹运行游戏，游戏文件不会被修改。首次启动时，游戏的着色器会在 XCL 自己的窗口中预先准备，所以会更慢；之后的启动会更快。

### 自定义 runner（Custom Runners）

最多可以添加三个你自己的 runner（**Custom Runner 1、2 和 3**）：

1. 打开 **Settings > Custom Runners**。
2. 粘贴项目的 GitHub 地址（不带 `.git`）。
3. 启动器会像其他 runner 一样下载、编译并启动它。
4. 如需改名，点击 Launch 页面卡片上的铅笔图标。

你的项目必须像 VIctory 分支那样编译：`cargo build --release`，会生成 `target\release\victory.exe`。否则编译会失败。

### 主页上的 Quick Play

**Home（主页）** 是最先打开的页面，左侧是 **Quick Play**。

1. 点击 runner 的**齿轮**图标，先设置一次。设置会在弹出窗口中打开。
2. 之后使用三个按钮：
   - **Check Update / Update** 获取 runner 的最新版本。
   - **Build** 重新编译它，例如更新后。
   - **Play** 使用该 runner 启动游戏。
3. 齿轮菜单还有 **Change Settings**、**New Setup**（从头重新设置）和 **Delete Setup**（删除已保存的设置）。

**Release Notes** 位于主页右侧，**Planned / Future Updates** 列表位于 Quick Play 下方。

## 支持的 Runner

| Runner | 基于 | 最佳适配 | 仓库 |
|---|---|---|---|
| **XCL** | 独立 Xbox Series 兼容层 | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | VIctory 分支 | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | VIctory 分支 | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | 原版 VIctory 兼容层 | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | VIctory 分支 | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | VIctory 分支（基于 AvatarManz） | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | VIctory 分支 | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | 您自己的仓库（按 VIctory 分支方式编译） | Unknown | 在 Settings > Custom Runners 中填写的 URL |

_Custom Runner 是由您自行添加的第三方项目，运行前请先检查其代码。_

## 使用方法

1. 打开 **Settings**，选择 **Game Folder** 和 **Game Executable** (`Game.exe`)。
2. 转到 **Launch** 页面并点击想要使用的 Runner 卡片。
3. 点击 **Install / Update** 安装依赖并编译 Runner。
4. 点击 **Launch Game** 启动游戏。

## 许可证

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
