<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>POSTAW MI KAWĘ</b></a></h1>
<p align="center"><b>Możesz postawić mi kawę, aby wesprzeć i rozwijać Americas Launcher. Pamiętaj, że Launcher jest darmowy i zawsze taki pozostanie!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">POSTAW MI PIWO</a></h3>
<p align="center"><b>Gra działa na Linuksie? Na zdrowie! Następna kolejka za wersję na Linuksa jest twoja.</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | **Polski** | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md) | [ไทย](README.th.md)

**Wersja Windows:** ✅ Działa &nbsp;·&nbsp;

**Wersja Linux:** 🚧 W trakcie prac &nbsp;·&nbsp; Źródło: [AmericasLauncher-linux](https://github.com/isaac-btw/AmericasLauncher-linux), otwarte na pull requesty &nbsp;·&nbsp;

**Wersja Mac:** ✅ Wspierana, utrzymywana przez [JzM1ckey](https://github.com/JzM1ckey): [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

## Spis treści

- [Zrzuty ekranu](#zrzuty-ekranu)
- [Funkcje](#funkcje)
- [Jak korzystać](#jak-korzystać)
- [Zakładki Launch](#zakładki-launch)
- [CNF: trzy modele](#cnf-trzy-modele)
- [Polecane runnery](#polecane-runnery)
- [Lista runnerów](#lista-runnerów)
- [Zapisy i mody](#zapisy-i-mody)
- [Status portu](#status-portu)
- [Ustawienia](#ustawienia)
- [Wymagania](#wymagania)
- [Kompilacja launchera](#kompilacja-launchera)
- [Licencja](#licencja)
- [Zastrzeżenie](#zastrzeżenie)

# Americas Launcher

Nowoczesny launcher dla systemu Windows, który konfiguruje, aktualizuje, buduje i uruchamia runnery gry na Twoim komputerze, z wbudowanym śledzeniem postępu portu na żywo.

> Ten projekt jest przeznaczony **wyłącznie do gier, które legalnie posiadasz**, rozpakowanych na własnym komputerze. Americas Launcher **nie** zawiera, nie pobiera ani nie rozpowszechnia gier, kluczy ani plików SDK konsoli.

## Zrzuty ekranu

Americas Launcher to launcher dla Windows do tej gry. Konfiguruje i aktualizuje runnery za Ciebie, uruchamia je z Twoim folderem gry i ustawieniami oraz trzyma zapisy i mody w jednym miejscu. Wszystkim zarządzasz z paska bocznego: **Home**, **Launch**, **Save**, **Mods**, **Port Status** oraz **Settings**.

![Americas Launcher - Home](../docs/images/home-view.png)

## Funkcje

- **Home:** Launcher otwiera się na stronie głównej. Po lewej jest **Quick Play**, a pod nim lista **Planned / Future Updates**. **Recommended Runners for now** pokazuje polecane runnery dla danej karty graficznej, a po prawej stronie znajdują się **Release Notes** (otwarte domyślnie).
- **Launch:** Cztery zakładki pod **Launch** na pasku bocznym: **Darner**, **FoxHound**, **ReVIctory** i **CNF**. Każda ma własną stronę. Zobacz [Zakładki Launch](#zakładki-launch).
- **Zapisy i mody:** Pokazuje foldery zapisów i modów każdego runnera. Zobacz [Zapisy i mody](#zapisy-i-mody).
- **Port Status:** Postęp na żywo z serwisu [Portwatch VI](https://portwatch-vi.xyz/).
- **Settings:** Folder gry, aktualizacje, linki do runnerów, Custom Runners, zalecane ustawienia, pamięć i pamięć podręczna. Zobacz [Ustawienia](#ustawienia).
- **Zintegrowany log:** Wyjście runnera wyświetla się w polu logu wewnątrz launchera. Nie wyskakuje osobne okno konsoli.
- **Powiadomienie o aktualizacji:** Przy starcie launcher sprawdza aktualizacje i pokazuje „New Update available” obok tytułu. Opcjonalny przełącznik **Auto Update** instaluje nowe wersje od razu po otwarciu launchera.
- **Język:** angielski, rosyjski (Русский), hiszpański (Español), francuski (Français), turecki (Türkçe), polski (Polski), portugalski (Português BR), chiński uproszczony (简体中文), włoski (Italiano), perski (فارسی) oraz tajski (ไทย). Wybierz język na dole paska bocznego. Perski używa układu od prawej do lewej (RTL). Logi i informacje o wydaniach pozostają po angielsku.

## Jak korzystać

### 1. Skonfiguruj grę

1. Otwórz **Settings** w lewym pasku bocznym.
2. Wybierz swój **Game Folder** (folder z rozpakowanymi plikami gry) oraz **Game Executable**.

### 2. Wybierz runner

Otwórz **Launch** na pasku bocznym i wybierz zakładkę, której chcesz użyć: **Darner**, **FoxHound**, **ReVIctory** lub **CNF**.

### 3. Zainstaluj i graj

Każda zakładka ma własne przyciski **Install** / **Check for updates** oraz **Play**. Czytaj pole logu na dole strony, aby śledzić, co robi launcher. Kliknij **Stop** (lub **Stop Game**), aby zamknąć grę.

### 4. Quick Play (opcjonalnie)

Na ekranie **Home** funkcja **Quick Play** pozwala skonfigurować wybrany runner raz, a następnie korzystać z przycisków **Check Update / Update**, **Build** i **Play** bezpośrednio ze strony głównej. Koło zębate zawiera opcje **Change Settings**, **New Setup** oraz **Delete Setup**.

## Zakładki Launch

Pod **Launch** znajdują się cztery zakładki. Każda ma własną stronę.

- **Darner:** Darner (dawniej Nvidia-VIctory) ma własną stronę z opcjami **Install last** (najnowszy `darner.exe` z [wydań](https://git.gtahub.st/TrustNo1/Darner/releases)) oraz **Install old** (wybór starszego wydania). **Check for updates** informuje o nowej wersji, a **Play with Framegen** uruchamia grę. W grze naciśnij **F1**, aby otworzyć menu ustawień gry.
- **FoxHound:** FoxHound działa jako osobny program. **Install** pobiera archiwum zip z najnowszego wydania i je rozpakowuje. **Open FoxHound** uruchamia `Foxhound.exe`, który ma własne okno ustawień.
- **ReVIctory:** ReVIctory ma własną stronę pod **Launch**, z tymi samymi krokami instalacji, aktualizacji i uruchamiania co pozostałe zakładki.
- **CNF:** CNF ma trzy modele opisane poniżej.

## CNF: trzy modele

![Americas Launcher - CNF](../docs/images/cnf-view.png)

Strona CNF ma trzy karty na górze, od lewej do prawej. Kliknij kartę, aby otworzyć jej kroki i log poniżej. Kliknij tę samą kartę ponownie, aby je ukryć. Naraz otwarty jest tylko jeden model.

- **Original CNF** (`original CNF build`): Oryginalna kompilacja CNF. Jej domyślny folder to `%LOCALAPPDATA%\CNF-Larp`.
- **Community CNF-Larp** (`Community CNF-Larp`): Osobny runner w `%LOCALAPPDATA%\CNF-Larp-Community`. **Install last** wybiera paczkę Windows NVIDIA z [gamingwithhomie/larp](https://github.com/gamingwithhomie/larp) (`-windows-nvidia-FULL.zip` lub od v1.2.0 `-windows-FULL.zip`). Gdy ta wersja jest już zainstalowana, **Install last** pobiera zamiast tego małą paczkę `-UPDATE.zip` i nakłada ją na instalację, a w razie problemów wraca do pobrania paczki FULL. Użyj **Install old**, aby wybrać starsze wydanie albo kompilację Linux lub Windows AMD — ta opcja zawsze pobiera paczkę FULL.
- **Larp-AMD** (`Community Larp for AMD Gpu`): Osobny runner w `%LOCALAPPDATA%\CNF-Larp-AMD`. Instaluje paczkę zip wydania z [iceboerg00/larp-amd](https://github.com/iceboerg00/larp-amd). Paczki aktualizacyjne są pomijane.

Każdy model ma te same trzy kroki:

1. **Pobierz runnera:** **Install** (najnowsze wydanie lub **Install old**, aby wybrać wcześniejsze), **Check for updates** oraz przycisk **GitHub**. Ikona koła zębatego w prawym górnym rogu zawiera opcje **Move CNF folder**, **Set default folder** oraz **Check manually added CNF**.
2. **Graj:** **Play Series S**, **Play Series X** i **Stop**. Uruchamiają one `series-s.cmd` lub `series-x.cmd` w folderze runnera.
3. **Ustawienia gry:** Opcje z menu F10 gry. Każda zmiana jest od razu zapisywana w `settings.ini`.

Pod krokami znajduje się pole logu z wierszem wpisywania na dole, dzięki czemu możesz odpowiadać działającej grze.

Każda instalacja modelu CNF uruchamia potem `configure.cmd` i automatycznie uzupełnia Folder gry. Instalacja zachowuje też Twoje zapisy: istniejące pliki w `data` i `mods` nigdy nie są nadpisywane ani usuwane. Dodawane są tylko nowe pliki z archiwum zip.

Zapisy znajdują się na stronie **Save**, na osobnej karcie dla każdego modelu (domyślnie zamkniętej). Każda karta pokazuje folder zapisów swojego modelu.

## Polecane runnery

Ekran główny wyświetla runnery polecane dla każdej karty graficznej:

- **NVIDIA:** Community CNF-Larp, Original CNF, Darner
- **AMD:** Larp-AMD, ReVIctory, Community CNF-Larp

## Lista runnerów

| Runner | Link |
|---|---|
| Darner (Old Nvidia-VIctory) | [git.gtahub.st/TrustNo1/Darner](https://git.gtahub.st/TrustNo1/Darner) |
| FoxHound | [git.gtahub.st/github/readmet3xt-lab--foxhound](https://git.gtahub.st/github/readmet3xt-lab--foxhound) |
| ReVIctory | [github.com/ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| CNF (Original) | [git.gtahub.st/recklessfish/CNF-Larp](https://git.gtahub.st/recklessfish/CNF-Larp) |
| Community CNF-Larp | [github.com/gamingwithhomie/larp](https://github.com/gamingwithhomie/larp) |
| Larp-AMD | [github.com/iceboerg00/larp-amd](https://github.com/iceboerg00/larp-amd) |
| Leila | [github.com/tshadofr/Leila](https://github.com/tshadofr/Leila) |
| VIctory - SandBar | [github.com/SandBar-developer/VIctory-SandBar](https://github.com/SandBar-developer/VIctory-SandBar) |
| Custom Runner 1, 2, 3 | Adres GitHub podany w Settings > Custom Runners |

## Zapisy i mody

- **Save** pokazuje folder zapisów każdego runnera. Darner oraz runnery oparte na VIctory mają własne karty, a każdy model CNF ma swoją kartę. Karty są domyślnie zamknięte. Folder jest wyszukiwany automatycznie, a przycisk **Open save folder** go otwiera.
- **Mods** pokazuje folder modów runnera CNF oraz jego zawartość.

## Status portu

Zakładka **Port Status** pobiera dane na żywo z **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)). Pokazuje ogólny postęp, kamienie milowe oraz najnowsze śledzone aktualizacje.

## Ustawienia

![Americas Launcher - Settings](../docs/images/settings-view.png)

- **Check for Updates:** Sprawdza w GitHub Releases, czy dostępna jest nowsza wersja launchera. **Auto Update** instaluje nowe wersje przy uruchomieniu launchera.
- **Game Folder i Game Executable:** Wybierz folder gry oraz plik `.exe` raz — launcher je zapamięta.
- **Custom Runners:** Dodaj maksymalnie trzy własne runnery. Wklej adres URL repozytorium GitHub (bez `.git`). Repozytorium musi budować się jak fork VIctory (`cargo build --release`, `target\release\victory.exe`).
- **Runners:** Adresy GitHub poszczególnych runnerów. Kliknij dowolny, aby otworzyć jego stronę w przeglądarce.
- **Recommended Settings i Launch Options:** Ustawienia zalecane przez projekt danego runnera dla GPU wybranego na stronie Launch. Twoje własne opcje uruchamiania mają pierwszeństwo przed zalecanymi.
- **Storage & Cache:** Pokazuje miejsce na dysku zajęte przez zainstalowane runnery i pamięć podręczną shaderów. **Cool Start (Reset)** usuwa wszystkie zainstalowane runnery, pamięć podręczną pipeline, foldery runnerów CNF oraz folder ReVIctory i czyści zapisany stan instalacji. Ustawienia Folderu gry i Pliku wykonywalnego pozostają zachowane.
- **Review Before Build:** Rozdziela Install / Update na dwa kroki: **Update Source** pobiera kod runnera bez budowania, a **Build** kompiluje pobrany kod. Pozwala to przejrzeć kod przed kompilacją.

## Wymagania

- Windows 10/11 (64-bit) z [winget](https://learn.microsoft.com/windows/package-manager/) (Instalator aplikacji)
- Karta graficzna z obsługą D3D12
- Kilka GB wolnego miejsca na dysku oraz połączenie z internetem do pierwszej konfiguracji
- [.NET 8 SDK](https://dotnet.microsoft.com/download) do kompilacji launchera ze źródeł lub gotowe wydanie z Releases

## Kompilacja launchera

```powershell
git clone https://github.com/isaac-btw/AmericasLauncher.git
cd AmericasLauncher/src/AmericasLauncher
dotnet run
```

Aby utworzyć kompilację wydaniową (release):

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## Licencja

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).

## Zastrzeżenie

Americas Launcher jest niezależnym projektem open-source i **nie ma żadnego powiązania, stowarzyszenia, autoryzacji, wsparcia ani związku z Grand Theft Auto (GTA), Rockstar Games ani Take-Two Interactive**. Nie jest również powiązany z twórcami VIctory, ReVIctory ani Portwatch VI — projekty te rozwijane są niezależnie na własnych licencjach. Korzystanie z pirackich lub wyciekłych materiałów nie jest wspierane.
