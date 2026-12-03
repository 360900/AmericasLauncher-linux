<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>POSTAW MI KAWĘ</b></a></h1>
<p align="center"><b>Możesz postawić mi kawę, aby wesprzeć i rozwijać Americas Launcher. Pamiętaj, że Launcher jest darmowy i zawsze taki pozostanie!</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | **Polski** | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md)

## Spis treści

- [Funkcje](#funkcje)
- [Jak korzystać](#jak-korzystać)
  - [1. Skonfiguruj grę](#1-skonfiguruj-grę)
  - [2. Wybierz runner](#2-wybierz-runner)
  - [3. Zainstaluj (pobierz i zbuduj) runner](#3-zainstaluj-pobierz-i-zbuduj-runner)
  - [4. Uruchom grę](#4-uruchom-grę)
  - [Jak działają poszczególne runnery](#jak-działają-poszczególne-runnery)
  - [Własne runnery](#własne-runnery)
  - [Quick Play na ekranie Home](#quick-play-na-ekranie-home)
- [Obsługiwane runnery](#obsługiwane-runnery)
- [Użycie](#użycie)
- [Licencja](#licencja)

# Americas Launcher

Nowoczesny launcher dla systemu Windows, który automatycznie konfiguruje, aktualizuje, kompiluje i uruchamia warstwy zgodności Xbox Series X|S (GDK) na Windowsie — z wbudowanym śledzeniem postępu portu na żywo.

> Ten projekt jest przeznaczony **wyłącznie do gier, które legalnie posiadasz**, rozpakowanych na własnym komputerze. Americas Launcher **nie** zawiera, nie pobiera ani nie rozpowszechnia gier, kluczy ani plików SDK konsoli.

![Americas Launcher - Home](../docs/images/home-view.png)

![Americas Launcher - Launch View](../docs/images/launch-view.png)

## Funkcje

- **Nowoczesny interfejs 720p:** Ciemny interfejs z 8 kartami runnerów do wyboru.
- **Instalacja / Aktualizacja jednym kliknięciem:** Automatyczne sprawdzanie i instalacja brakujących zależności przez `winget` (Git, Visual Studio C++ Build Tools, Rust) oraz lokalna kompilacja runnerów.
- **Zintegrowana konsola:** Wyjście runnera i logi kompilacji shaderów/pipeline są wyświetlane bezpośrednio w oknie launchera.
- **Stop Game:** Przycisk uruchamiania zmienia się w **Stop Game**, pozwalając zatrzymać grę lub kompilację w dowolnym momencie.
- **Ustawienia runnera:** Osobne opcje **Pipeline**, **Xbox Series X/S** oraz **Rozdzielczości** (`540p`, `720p`, `1080p`, `2K`, `4K`) dla każdego runnera.
- **Status portu na żywo:** Śledzenie postępu przez [Portwatch VI](https://portwatch-vi.xyz/).
- **Custom Runnery:** w **Settings > Custom Runners** możesz dodać do trzech własnych runnerów (Custom Runner 1, 2 i 3): wklej adres repozytorium GitHub (bez `.git`), a launcher sklonuje, zbuduje i uruchomi go jak każdy inny runner. Repozytorium musi budować się jak fork VIctory (`cargo build --release`, `target\release\victory.exe`). Możesz je przemianować na stronie Launch ołówkiem na karcie.
- **Home:** launcher otwiera się na stronie Home: **Quick Play** (skonfiguruj runner raz, potem Check Update, Build i Play), Release Notes oraz lista Planned / Future Updates.
- **Strona Nvidia - VIctory:** osobna strona w sekcji Launch: Install / Check for updates, Play with Framegen, ustawienia DLSS, mysz i klawiatura oraz własny log.
- **Save i Mods (tylko Nvidia - VIctory):** pokazują folder zapisów gry i folder modów (`%LOCALAPPDATA%\victory\mods`) i pozwalają je otworzyć.
- **Auto Update:** po włączeniu w Settings nowe wersje launchera instalują się przy starcie, bez klikania.

## Jak korzystać

Ta część wyjaśnia krok po kroku, jak używać launchera, z myślą o osobach, które nigdy go nie używały.

### 1. Skonfiguruj grę

1. Otwórz **Settings** w lewym pasku bocznym.
2. Wybierz swój **Game Folder** (folder z rozpakowanymi plikami gry) oraz **Game Executable** (`Game.exe`).

### 2. Wybierz runner

*Runner* to program, który uruchamia twoją grę. Przejdź do **Launch** i kliknij kartę runnera, którego chcesz użyć. Wybrana karta jest podświetlona, a wszystkie przyciski na tej stronie działają z nią.

### 3. Zainstaluj (pobierz i zbuduj) runner

Kliknij **Install / Update** na stronie Launch. Launcher robi wszystko za ciebie:

- Sprawdza narzędzia potrzebne runnerowi (Git, Visual Studio C++ Build Tools i Rust) i instaluje brakujące przez `winget`. Za pierwszym razem może to potrwać kilka minut.
- Większość runnerów to **projekty źródłowe**: launcher pobiera kod z GitHub lub Codefloe przez `git` i **buduje** go na twoim komputerze. Każdy krok widać w polu logu na dole.
- Po zakończeniu karta pokazuje, że runner jest zainstalowany. Później **Check Update / Update** pobiera najnowszą wersję.

### 4. Uruchom grę

Kliknij **Launch Game**. Najpierw pojawi się krótkie ostrzeżenie. Kliknij **Stop Game** (ten sam przycisk), aby zamknąć grę. Przy pierwszym uruchomieniu gra tworzy pamięć podręczną shaderów, dlatego drugi i trzeci start są płynniejsze.

### Jak działają poszczególne runnery

Większość działa według powyższych kroków. Te cztery działają inaczej:

- **Darner (Old Nvidia-VIctory):** ma własną stronę w **Launch** zamiast zwykłej karty.
  - **Install last** pobiera najnowszy `darner.exe` z [wydań na Codefloe](https://codefloe.com/TrustNo1/Darner/releases). **Install old** pozwala wybrać starsze wydanie, na przykład gdy najnowsze sprawia problemy.
  - Oba najpierw pytają o folder z plikami gry.
  - **Check for updates** informuje, czy jest nowsza wersja.
  - **Play with Framegen** uruchamia grę. Jej wyjście i pole wejściowe pojawiają się na stronie.
  - W grze naciśnij **F1**, aby otworzyć menu ustawień gry.
- **FoxHound:** działa samodzielnie, jako osobny program. To podstrona **Launch**, a nie karta runnera.
  - **Install** pobiera zip FoxHound z najnowszego wydania i rozpakowuje go.
  - **Open FoxHound** uruchamia `Foxhound.exe`, który ma własne okno ustawień.
  - W grze naciśnij **F1**, aby otworzyć ustawienia FoxHound.
- **Leila:** pobierany jest gotowy `leila.exe`, więc nic nie jest budowane.
  - Na karcie Launch użyj **Install last** (najnowsze wydanie) lub **Install old** (wybierz starsze). Sam wybierasz folder, w którym ma się znaleźć `leila.exe`.
  - **Launch** uruchamia `leila.exe` bez dodatkowych opcji. Leila sama tworzy swój folder gry i ustawienia.
  - Przyciski GPU i Console dla Leili są wyłączone i nie można ich zmienić, bo Leila ich nie używa.
- **XCL:** uruchamia grę bezpośrednio z rozpakowanego folderu gry. Pliki gry nigdy nie są zmieniane. Pierwszy start przygotowuje shadery gry w osobnym oknie, więc trwa dłużej; kolejne są szybsze.

### Własne runnery

Możesz dodać do trzech własnych runnerów (**Custom Runner 1, 2 i 3**):

1. Otwórz **Settings > Custom Runners**.
2. Wklej adres GitHub projektu (bez `.git`).
3. Launcher pobierze, zbuduje i uruchomi go jak każdy inny runner.
4. Aby nadać mu nazwę, kliknij ołówek na jego karcie na stronie Launch.

Projekt musi się budować jak fork VIctory: `cargo build --release`, który tworzy `target\release\victory.exe`. W przeciwnym razie budowanie się nie powiedzie.

### Quick Play na ekranie Home

Ekran **Home** otwiera się jako pierwszy, a po lewej stronie jest **Quick Play**.

1. Kliknij **koło zębate** runnera i skonfiguruj go raz. Jego ustawienia otworzą się w wyskakującym oknie.
2. Potem użyj trzech przycisków:
   - **Check Update / Update** pobiera najnowszą wersję runnera.
   - **Build** buduje go ponownie, na przykład po aktualizacji.
   - **Play** uruchamia grę tym runnerem.
3. Koło zębate ma też **Change Settings**, **New Setup** (konfiguracja od nowa) i **Delete Setup** (usunięcie zapisanej konfiguracji).

**Release Notes** są po prawej stronie Home, a lista **Planned / Future Updates** pod Quick Play.

## Obsługiwane runnery

| Runner | Baza | Najlepszy dla | Repozytorium |
|---|---|---|---|
| **XCL** | Niezależna warstwa zgodności Xbox Series | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | Fork VIctory | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | Fork VIctory | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | Oryginalna warstwa zgodności VIctory | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | Fork VIctory | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | Fork VIctory (oparty na AvatarManz) | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | Fork VIctory | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | Twoje własne repozytorium (buduje się jak fork VIctory) | Unknown | Adres URL wpisany w Settings > Custom Runners |

_Custom Runnery to projekty osób trzecich, które dodajesz sam; sprawdź ich kod przed uruchomieniem._

## Użycie

1. Otwórz **Settings** i wybierz **Game Folder** oraz **Game Executable** (`Game.exe`).
2. Przejdź do **Launch** i wybierz kartę runnera.
3. Kliknij **Install / Update**, aby zainstalować zależności i skompilować runnera.
4. Kliknij **Launch Game**.

## Licencja

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
