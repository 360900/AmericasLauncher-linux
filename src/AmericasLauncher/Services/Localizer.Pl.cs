// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Polish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PlData = """
# ---- sidebar and window
- New Update available ||| - Dostępna nowa aktualizacja
Minimize ||| Minimalizuj
Maximize / Restore ||| Maksymalizuj / Przywróć
Close ||| Zamknij
Github Page ||| Strona GitHub
Home ||| Główna
Launch ||| Uruchamianie
Save ||| Zapisy
Mods ||| Mody
Port Status ||| Status portów
Runners ||| Runnery
Settings ||| Ustawienia
Language ||| Język
A new launcher update is available ||| Dostępna jest nowa aktualizacja launchera
Questions & Requests? ||| Pytania i prośby?
Click here ||| Kliknij tutaj
# ---- launch page
Rename this runner ||| Zmień nazwę tego runnera
Launch options for this runner ||| Opcje uruchamiania dla tego runnera
Runner Status ||| Status runnera
Please select a runner ||| Wybierz runnera
Runner Settings ||| Ustawienia runnera
GPU: Off ||| GPU: wył.
Console: OFF ||| Konsola: WYŁ
Console: N/A ||| Konsola: nd.
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Wybierz kartę graficzną (AMD, Nvidia lub Wył.). Przy ustawieniu Wył. zalecane ustawienia są wyłączone.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Kliknij, aby przełączać między Xbox Series X, Xbox Series S i WYŁ dla tego runnera.
↻  Update Source ||| ↻  Aktualizuj źródła
Download or update the runner's source with git. Nothing is built or run. ||| Pobiera lub aktualizuje źródła runnera przez git. Nic nie jest budowane ani uruchamiane.
Install / Update ||| Zainstaluj / Aktualizuj
⚙  Build ||| ⚙  Zbuduj
Build the source that is already downloaded. The source is not updated. ||| Buduje już pobrane źródła. Źródła nie są aktualizowane.
▶  Launch Game ||| ▶  Uruchom grę
Emulator version: - ||| Wersja emulatora: -
Emulator version: not installed ||| Wersja emulatora: nie zainstalowano
Emulator version: unknown ||| Wersja emulatora: nieznana
Emulator version: {0} ||| Wersja emulatora: {0}
Source: {0} · not built yet ||| Źródła: {0} · jeszcze nie zbudowano
Source: {0} · built: {1} ||| Źródła: {0} · zbudowano: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Nie wybrano folderu gry ani pliku exe gry. Wybierz je w ustawieniach.
Send ||| Wyślij
Git is unavailable ||| Git jest niedostępny
Downloaded, not built ||| Pobrano, nie zbudowano
Not installed ||| Nie zainstalowano
Checking for updates... ||| Sprawdzanie aktualizacji...
Source newer than build ||| Źródła nowsze niż zbudowana wersja
Up to date ||| Aktualne
New update available ||| Dostępna nowa aktualizacja
Could not check for updates ||| Nie udało się sprawdzić aktualizacji
Best with Both ||| Najlepszy z: oba
Best with AMD ||| Najlepszy z: AMD
Best with Nvidia ||| Najlepszy z: Nvidia
Best with Unknown ||| Najlepszy z: nieznane
Custom GitHub Repository ||| Własne repozytorium GitHub
Custom Runner 1 ||| Własny runner 1
Custom Runner 2 ||| Własny runner 2
Custom Runner 3 ||| Własny runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Gotowy plik: „Zainstaluj najnowszą” lub „Zainstaluj starszą” pobiera leila.exe. Nic nie jest budowane.
Green: Runner is installed and up to date. ||| Zielony: runner jest zainstalowany i aktualny.
Red: Runner repository was deleted or is no longer working. ||| Czerwony: repozytorium runnera zostało usunięte lub już nie działa.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Żółty: nowe źródła w repozytorium (Aktualizuj źródła) lub pobrane, ale jeszcze nie zbudowane (Zbuduj).
Yellow: Runner is installed, but an update is available. ||| Żółty: runner jest zainstalowany, ale dostępna jest aktualizacja.
Black: Runner is not built yet. ||| Czarny: runner nie został jeszcze zbudowany.
Black: Runner is not installed yet. ||| Czarny: runner nie został jeszcze zainstalowany.
# ---- home
Welcome to Americas Launcher ||| Witamy w Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Zainstaluj runnera, wybierz ustawienia i uruchom własną kopię gry. Launcher jest darmowy i zawsze taki pozostanie.
Quick Play ||| Szybka gra
Start setup ||| Rozpocznij konfigurację
Check Update ||| Sprawdź aktualizację
Build ||| Zbuduj
Play ||| Graj
Update ||| Aktualizuj
Quick Play settings ||| Ustawienia szybkiej gry
Change Settings ||| Zmień ustawienia
New Setup ||| Nowa konfiguracja
Delete Setup ||| Usuń konfigurację
Planned / Future Updates ||| Planowane / przyszłe aktualizacje
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Z czasem będą dodawane kolejne języki launchera (angielski, rosyjski, hiszpański, francuski, turecki, polski, portugalski i chiński uproszczony są już dostępne).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Zostanie dodany runner Kelvaroq. Jest jeszcze tworzony przez swojego autora i pojawi się tutaj po publikacji.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Aktualizacje runnerów będą wspierane, a launcher będzie z nimi na bieżąco aktualizowany.
Release Notes ||| Informacje o wydaniu
Buy me a coffee ||| Postaw mi kawę
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Sprawdź aktualizację, Zbuduj, a następnie Graj.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Skonfiguruj raz: wybierz runnera i jego ustawienia. Potem wystarczy Sprawdź aktualizację, Zbuduj i Graj.
Darner has nothing to build: Update downloads darner.exe. ||| Darner nie ma nic do zbudowania: Aktualizuj pobiera darner.exe.
Setup saved. Press Check Update. ||| Konfiguracja zapisana. Naciśnij Sprawdź aktualizację.
Checking... ||| Sprawdzanie...
darner.exe is not downloaded yet. Press Update. ||| darner.exe nie został jeszcze pobrany. Naciśnij Aktualizuj.
A new release is available ({0}). Press Update. ||| Dostępne jest nowe wydanie ({0}). Naciśnij Aktualizuj.
A new release is available. Press Update. ||| Dostępne jest nowe wydanie. Naciśnij Aktualizuj.
Up to date. ||| Aktualne.
Not installed yet. Press Update to download it, then Build. ||| Jeszcze nie zainstalowano. Naciśnij Aktualizuj, aby pobrać, a następnie Zbuduj.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ten własny runner nie ma jeszcze adresu URL GitHub. Użyj koła zębatego > Zmień ustawienia.
Could not read the latest release. ||| Nie udało się odczytać najnowszego wydania.
Could not check (offline or git missing). ||| Nie udało się sprawdzić (brak sieci lub brak git).
Could not check: {0} ||| Nie udało się sprawdzić: {0}
Rename runner ||| Zmień nazwę runnera
Name for this Custom Runner: ||| Nazwa tego własnego runnera:
OK ||| OK
Cancel ||| Anuluj
Next ||| Dalej
1. Choose the runner for Quick Play: ||| 1. Wybierz runnera do szybkiej gry:
Darner: DLSS settings ||| Darner: ustawienia DLSS
{0}: Custom Runner settings ||| {0}: ustawienia własnego runnera
{0}: Recommended settings & Launch options ||| {0}: zalecane ustawienia i opcje uruchamiania
Save and finish setup ||| Zapisz i zakończ konfigurację
Save and close ||| Zapisz i zamknij
Enter the GitHub URL of this Custom Runner first. ||| Najpierw wprowadź adres URL GitHub tego własnego runnera.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Usunąć konfigurację szybkiej gry? Zainstalowane runnery i ich ustawienia zostaną zachowane.
Start a new setup? It replaces the current one. ||| Rozpocząć nową konfigurację? Zastąpi ona obecną.
# ---- nvidia page
  by TrustNo1-Coder |||   autor: TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Dawniej Nvidia - VIctory: zmieniono nazwę na Darner, ale działa tak samo. Najlepszy z Nvidia. „Zainstaluj” pobiera najnowszy darner.exe z wydań Darner na git.gtahub.st; „Graj z Framegen” uruchamia go i pokazuje jego dziennik poniżej.
1. Get the runner ||| 1. Pobierz runnera
Install ▾ ||| Zainstaluj ▾
Install last ||| Zainstaluj najnowszą
Install old ||| Zainstaluj starszą
Downloads the newest darner.exe. ||| Pobiera najnowszy darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| „Zainstaluj najnowszą” pobiera najnowszy darner.exe. „Zainstaluj starszą” pozwala wybrać wcześniejsze wydanie. W obu przypadkach zapytamy, gdzie zapisać.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Wybierz wcześniejsze wydanie darner.exe — na wypadek, gdy najnowsze jest uszkodzone.
Install an older version ||| Instalacja starszej wersji
Choose a release of darner.exe to download: ||| Wybierz wydanie darner.exe do pobrania:
Loading releases... ||| Ładowanie wydań...
Could not load the releases: {0} ||| Nie udało się załadować wydań: {0}
No releases with a darner.exe were found. ||| Nie znaleziono wydań z plikiem darner.exe.
{0}  (installed) ||| {0}  (zainstalowano)
Check for updates ||| Sprawdź aktualizacje
Checks whether the runner has a newer release. ||| Sprawdza, czy runner ma nowsze wydanie.
2. Play ||| 2. Graj
Play with Framegen ||| Graj z Framegen
Starts the downloaded darner.exe. ||| Uruchamia pobrany darner.exe.
Stop ||| Zatrzymaj
3. DLSS settings ||| 3. Ustawienia DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Te same ustawienia co w menu F1 gry, zapisywane w darner-settings.txt (zmieniane są tylko one; reszta pliku pozostaje bez zmian). Stosowane przy następnym uruchomieniu.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Aby zmienić te ustawienia, zainstaluj runnera Darner i uruchom grę raz. Plik ustawień tworzy się automatycznie przy uruchomieniu.
FRAME GENERATION ||| GENEROWANIE KLATEK
FRAME GEN TYPE ||| TYP GENEROWANIA KLATEK
FRAME RATE CAP ||| LIMIT KLATEK
CONSOLE ||| KONSOLA
SERIES X PICTURE ||| OBRAZ SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| OBRAZ SERIES S (ustawia tryb DLSS)
DLSS MODEL ||| MODEL DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Mod, spoza tego projektu: generowanie klatek DLSS na kartach RTX 20 i 30.
FPS at the top ||| FPS na górze
Shows the frame rate at the top of the picture. ||| Pokazuje liczbę klatek na górze obrazu.
Stats panel (F3) ||| Panel statystyk (F3)
The stats panel in the game. ||| Panel statystyk w grze.
Fullscreen (no border) ||| Pełny ekran (bez ramki)
Mouse capture ||| Przechwytywanie myszy
Mouse and keyboard ||| Mysz i klawiatura
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Gra z myszą i klawiaturą (klawisze zmienisz w grze: F1 > KEY BINDINGS).
Keybinds ||| Klawisze
Preload shaders (next start only) ||| Wstępne ładowanie shaderów (tylko następny start)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Tworzy wszystkie shadery przed startem gry: trochę to trwa, czasem długo. Wykonywane raz, przy następnym „Graj z Framegen”.
Other settings ||| Inne ustawienia
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Reszta menu F1 gry: poprawki obrazu, sterowanie i przełączniki wydajności. Zapisywane tym samym przyciskiem Zapisz ustawienia.
Save settings ||| Zapisz ustawienia
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Wskazówka: gdy jesteś już w grze, naciśnij F1, aby otworzyć jej własne menu ustawień (DLSS, generowanie klatek, limit klatek i więcej).
Log ||| Dziennik
Installed: {0} (release {1}) ||| Zainstalowano: {0} (wydanie {1})
Installed: {0} ||| Zainstalowano: {0}
Not installed yet. Click Install. ||| Jeszcze nie zainstalowano. Kliknij Zainstaluj.
Downloading darner.exe... ||| Pobieranie darner.exe...
Downloading darner.exe... {n0}% ||| Pobieranie darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Pobieranie darner.exe... {n0} MB
Install failed: {0} ||| Instalacja nie powiodła się: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Najnowsze wydanie: {0}. Zainstalowana wersja jest nieznana: kliknij Zainstaluj, aby zaktualizować.
Up to date (release {0}). ||| Aktualne (wydanie {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Dostępna jest aktualizacja ({0} -> {1}). Kliknij Zainstaluj, aby zaktualizować.
Could not check (offline?). ||| Nie udało się sprawdzić (brak sieci?).
Loaded from {0} ||| Wczytano z {0}
Saved. Applies at the next start of darner.exe. ||| Zapisano. Zostanie zastosowane przy następnym uruchomieniu darner.exe.
Could not save: {0} ||| Nie udało się zapisać: {0}
Choose the folder with your game files and exe ||| Wybierz folder z plikami gry i plikiem exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe trzeba pobrać do folderu, w którym znajdują się pliki gry i jej plik exe (folder zawierający game_scarlett_master.exe).
Next, choose that folder. ||| Teraz wybierz ten folder.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Domyślne ustawienia myszy i klawiatury (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Włącz „Mysz i klawiatura” i zapisz. W grze naciśnij F1 > Key bindings (mouse and keyboard), aby zmienić klawisze. Są zapisywane w bindings.ini w {0}.
Sensitivity ||| Czułość
Move up ||| Ruch do przodu
Move down ||| Ruch do tyłu
Move left ||| Ruch w lewo
Move right ||| Ruch w prawo
Right trigger (RT) ||| Prawy spust (RT)
Left trigger (LT) ||| Lewy spust (LT)
Left bumper (LB) ||| Lewy bumper (LB)
Right bumper (RB) ||| Prawy bumper (RB)
Left stick click (LS) ||| Kliknięcie lewego drążka (LS)
Right stick click (RS) ||| Kliknięcie prawego drążka (RS)
Menu ||| Menu
View ||| Widok
D-pad up ||| Krzyżak w górę
D-pad down ||| Krzyżak w dół
D-pad left ||| Krzyżak w lewo
D-pad right ||| Krzyżak w prawo
# ---- port status
Data is fetched live from  ||| Dane pobierane są na żywo z
Loading... ||| Ładowanie...
Refresh ||| Odśwież
Overall progress · closest effort to playable ||| Ogólny postęp · najbliżej grywalności
Top 3 avg: --% ||| Średnia top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Średnia top 3: {0}% · Osiągnięto: {1}
Story progress ||| Postęp fabuły
Rendering ||| Renderowanie
Performance ||| Wydajność
Stability ||| Stabilność
What changed ||| Co się zmieniło
Click any runner to open its GitHub repository in your browser. ||| Kliknij dowolnego runnera, aby otworzyć jego repozytorium GitHub w przeglądarce.
Open GitHub ↗ ||| Otwórz GitHub ↗
Standalone program. Opens its GitHub repository. ||| Samodzielny program. Otwiera jego repozytorium GitHub.
Report a test ||| Zgłoś test
Failed to load: {0} ||| Nie udało się załadować: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tę stronę obsługują wszystkie runnery oparte na Victory.
Save folder ||| Folder zapisów
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Title ID jest inny na każdym komputerze, więc launcher ustala go za Ciebie. Folderu nie można tu zmienić.
Open save folder ||| Otwórz folder zapisów
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Zainstaluj runnera Darner i uruchom grę raz; folder tworzy się automatycznie.
Only works with the Darner based runner. ||| Działa tylko z runnerem opartym na Darner.
Mods folder ||| Folder modów
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Launcher tworzy go, jeśli go nie ma. Runner ładuje każdy plik .dll z niego przy następnym uruchomieniu. Folderu nie można tu zmienić.
Open mods folder ||| Otwórz folder modów
No mods are installed. ||| Nie zainstalowano żadnych modów.
Installed in the mods folder: {0} ||| Zainstalowane w folderze modów: {0}
The mods folder could not be created: {0} ||| Nie udało się utworzyć folderu modów: {0}
Open folder ||| Otwórz folder
Could not open the folder: {0} ||| Nie udało się otworzyć folderu: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Skonfiguruj folder gry, ścieżkę do pliku wykonywalnego, pamięć i aktualizacje launchera.
Check for Updates ||| Sprawdź aktualizacje
Auto Update: OFF ||| Autoaktualizacja: WYŁ
Auto Update: ON ||| Autoaktualizacja: WŁ
Current version ||| Bieżąca wersja
Current version: v{0} ||| Bieżąca wersja: v{0}
Update Now ||| Aktualizuj teraz
Game Folder ||| Folder gry
Select Game Folder ||| Wybierz folder gry
Game Executable ||| Plik wykonywalny gry
Select Game Exe ||| Wybierz exe gry
Custom Runners ||| Własne runnery
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trzy sloty na własne runnery. Wprowadź adres URL repozytorium GitHub bez „.git” na końcu. Przykład: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Zalecane ustawienia i opcje uruchamiania
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| To, co zaleca projekt każdego runnera (wybierz GPU na ekranie uruchamiania) oraz Twoje dodatkowe argumenty i zmienne. Twoje mają pierwszeństwo przed zalecanymi.
Recommended settings ||| Zalecane ustawienia
Recommended settings: ON ||| Zalecane ustawienia: WŁ
Recommended settings: OFF ||| Zalecane ustawienia: WYŁ
Launch options ||| Opcje uruchamiania
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| DODATKOWE ARGUMENTY
Added after the runner's own arguments, e.g. --console series-s ||| Dodawane po własnych argumentach runnera, np. --console series-s
ENVIRONMENT VARIABLES ||| ZMIENNE ŚRODOWISKOWE
Name ||| Nazwa
Value ||| Wartość
Remove ||| Usuń
None yet. Add one, or paste a list of NAME=value lines. ||| Jeszcze nic. Dodaj zmienną lub wklej listę wierszy NAZWA=wartość.
+ Add ||| + Dodaj
Add a variable ||| Dodaj zmienną
Paste list ||| Wklej listę
Add NAME=value lines from the clipboard ||| Dodaj wiersze NAZWA=wartość ze schowka
Copy list ||| Kopiuj listę
Copy these variables as NAME=value lines ||| Skopiuj te zmienne jako wiersze NAZWA=wartość
Remove all ||| Usuń wszystkie
Remove every variable for this runner ||| Usuń wszystkie zmienne tego runnera
Storage & Cache ||| Pamięć i pamięć podręczna
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Zainstalowane runnery, pamięć podręczna potoków / shaderów i własne foldery. Cool Start resetuje wszystko.
Cool Start (Reset) ||| Cool Start (reset)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Usuń wszystkie runnery, pamięć podręczną i pliki lokalne Americas Launcher, aby zacząć od nowa
Refresh Sizes ||| Odśwież rozmiary
Custom Directories ||| Własne foldery
Runners Folder ||| Folder runnerów
Browse... ||| Przeglądaj...
Reset ||| Resetuj
Pipeline Cache ||| Pamięć podręczna potoków
Pipeline / Shader Cache ||| Pamięć podręczna potoków / shaderów
Delete Cache ||| Usuń pamięć podręczną
Installed Runners ||| Zainstalowane runnery
Delete ||| Usuń
Review Before Build: OFF ||| Przegląd przed budową: WYŁ
Review Before Build: ON ||| Przegląd przed budową: WŁ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Dzieli „Zainstaluj / Aktualizuj” na „Aktualizuj źródła” (pobiera runnera przez git, nic nie buduje ani nie uruchamia) i „Zbuduj” (buduje pobrane źródła bez ich aktualizacji), aby nowy kod runnera można było sprawdzić przed zbudowaniem.
Select Custom Runners Directory ||| Wybierz folder na własne runnery
Select Custom Pipeline / Shader Cache Directory ||| Wybierz folder na pamięć podręczną potoków / shaderów
Select the game folder ||| Wybierz folder gry
Select the game exe (Game.exe) ||| Wybierz exe gry (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Zalecane ustawienia są wyłączone dla Darner (runner sam zarządza swoimi ustawieniami).
GPU is set to Off — recommended settings are disabled. ||| GPU ustawiono na Wył. — zalecane ustawienia są wyłączone.
This runner has no recommended settings. ||| Ten runner nie ma zalecanych ustawień.
Arguments: {0} ||| Argumenty: {0}
Environment variables: none. ||| Zmienne środowiskowe: brak.
Environment variables: ||| Zmienne środowiskowe:
No runners are installed yet. Install one on the Launch page first. ||| Nie zainstalowano jeszcze żadnych runnerów. Najpierw zainstaluj jednego na stronie uruchamiania.
Nothing to paste: copy lines like NAME=value first. ||| Nie ma czego wkleić: najpierw skopiuj wiersze typu NAZWA=wartość.
Nothing to copy yet. ||| Nie ma jeszcze czego kopiować.
Copied {n0} variable(s) to the clipboard. ||| Skopiowano do schowka zmienne: {n0}.
Could not copy: {0} ||| Nie udało się skopiować: {0}
Not saved: {0} ||| Nie zapisano: {0}
Saved. No launch options. It starts normally. ||| Zapisano. Brak opcji uruchamiania. Startuje normalnie.
No launch options. It starts normally. ||| Brak opcji uruchamiania. Startuje normalnie.
Saved. {n0} variable(s), arguments: {1}. ||| Zapisano. Zmienne: {n0}, argumenty: {1}.
Saved. {n0} variable(s). ||| Zapisano. Zmienne: {n0}.
{n0} variable(s), arguments: {1}. ||| Zmienne: {n0}, argumenty: {1}.
{n0} variable(s). ||| Zmienne: {n0}.
Add a name. ||| Podaj nazwę.
A name cannot contain =. ||| Nazwa nie może zawierać znaku =.
This name is already in a row above. ||| Ta nazwa jest już w wierszu powyżej.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nie opublikowano jeszcze żadnych wydań (bieżąca: v{0}).
Update available: {0} (current: v{1}). ||| Dostępna aktualizacja: {0} (bieżąca: v{1}).
You are up to date (v{0}). ||| Masz aktualną wersję (v{0}).
Latest release: {0} (current: v{1}). ||| Najnowsze wydanie: {0} (bieżąca: v{1}).
Could not check for updates: {0} ||| Nie udało się sprawdzić aktualizacji: {0}
Update failed: {0} ||| Aktualizacja nie powiodła się: {0}
Update {0} found, but its download is not ready yet. ||| Znaleziono aktualizację {0}, ale plik do pobrania nie jest jeszcze gotowy.
Updating to {0}... the launcher restarts by itself. ||| Aktualizacja do {0}... launcher uruchomi się ponownie samodzielnie.
Updating to {0}: {1} ||| Aktualizacja do {0}: {1}
Auto Update failed: {0} ||| Autoaktualizacja nie powiodła się: {0}
Downloading update... ||| Pobieranie aktualizacji...
Extracting update... ||| Rozpakowywanie aktualizacji...
Restarting launcher... ||| Ponowne uruchamianie launchera...
Downloading update... {0}% ||| Pobieranie aktualizacji... {0}%
Checking the download... ||| Sprawdzanie pobranego pliku...
Installing update... ||| Instalowanie aktualizacji...
# ---- dialogs
Error ||| Błąd
Cool Start (Clean Reset) ||| Cool Start (pełny reset)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start usunie wszystkie zainstalowane runnery (Victory / XCL), pamięć podręczną potoków/shaderów i zresetuje pliki lokalne Americas Launcher.
Are you sure you want to start fresh? ||| Czy na pewno chcesz zacząć od nowa?
Cool Start complete. All runners and local files have been reset. ||| Cool Start zakończony. Wszystkie runnery i pliki lokalne zostały zresetowane.
Cool Start failed: {0} ||| Cool Start nie powiódł się: {0}
Remove all {n0} environment variable(s) for {1}? ||| Usunąć wszystkie zmienne środowiskowe ({n0}) dla {1}?
Remove all variables ||| Usuń wszystkie zmienne
Failed to delete pipeline cache: {0} ||| Nie udało się usunąć pamięci podręcznej potoków: {0}
Failed to delete {0}: {1} ||| Nie udało się usunąć {0}: {1}
No GitHub URL is set for this runner yet. ||| Dla tego runnera nie ustawiono jeszcze adresu URL GitHub.
Could not open browser: {0} ||| Nie udało się otworzyć przeglądarki: {0}
Before you launch ||| Przed uruchomieniem
Before the game starts: ||| Zanim gra się uruchomi:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Opcja Pipeline już nie istnieje. Gra sama zbiera pamięć podręczną podczas grania. Do drugiego lub trzeciego uruchomienia potoki zostają zbudowane.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Opcja Xbox Series S / X nie działa z niektórymi runnerami. Jeśli pojawi się czarny ekran lub awaria, spróbuj drugiej wersji Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Zaleca się używanie zalecanych ustawień każdego runnera. Zalecane ustawienia i ich działanie zobaczysz w Ustawieniach.
What limits FPS (F2) ||| Co ogranicza FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Wiersz u góry pokazuje, co ogranicza liczbę klatek (karta, procesor, wciąż tworzone shadery) i co może pomóc. F2 włącza i wyłącza go podczas grania.
Controls ||| Sterowanie
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: podpowiedzi kontrolera, a przy włączonej myszy i klawiaturze — klawiaturowe. Gamepad, DualSense: tylko kontrolery. Keyboard: gra zawsze widzi klawiaturę i mysz.
Vehicle auto-center ||| Autocentrowanie w pojeździe
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Wł.: gra odchyla kamerę z powrotem za pojazd, którym jedziesz. Wył.: kamera pozostaje tam, gdzie ją obróciłeś.
English keyboard ||| Angielski układ klawiatury
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Wł.: w oknie gry używany jest angielski układ klawiatury, aby wprowadzanie w innym języku nie przejmowało klawiszy.
GPU (part of its name) ||| GPU (część nazwy)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Która karta graficzna uruchamia grę na komputerze z kilkoma kartami. Auto pozostawia wybór Windows i grze.
Frame gen paused in movies ||| Generowanie klatek wstrzymane w filmach
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Wł.: generowanie klatek jest wstrzymywane, gdy gra odtwarza film. W świecie gry gra pracuje nad filmem niemal w każdej klatce, więc „wł.” może pozostawić generowanie klatek wyłączone przez cały czas.
Force 3x on RTX 40 (mod) ||| Wymuś 3x na RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generowanie klatek DLSS 3x przez MFG unlocker (mod). Brak flip metering na RTX 40: tempo klatek mniej równe niż przy 2x. Jeśli karta daje mniej, pozostaje 2x. Stosowane przy następnym uruchomieniu.
Light estimate ||| Szacowanie światła
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Światło dla miejsc, które gra oświetla śledzeniem promieni, tworzone bez niego. Wyższe jest jaśniejsze w cieniu. Off: brak, więc pomieszczenia i cienie są ciemniejsze.
Gray shadow lift ||| Rozjaśnienie szarych cieni
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Rozjaśnia ciemne piksele sceny przed interfejsem. 0% to wył., 100% to maksymalne rozjaśnienie. Stosowane na bieżąco i zapisywane bez ponownego uruchamiania.
Neutral probe light ||| Neutralne światło sond
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Wł.: zwykłe szare światło tam, gdzie szacowanie światła go nie ma, zamiast kolorowego odcienia. Bez efektu przy włączonym śledzeniu promieni lub wyłączonym szacowaniu światła.
Reflection estimate ||| Szacowanie odbić
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Wł.: odbicia otrzymują namiastkę tego, co by pokazały, zamiast nieba. Mogą przyjmować dziwne kolory: wyłącz, jeśli odbicia wyglądają źle.
Fog cap ||| Limit światła mgły
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Najwięcej światła, jakie mogą mieć mgła i zamglenie. Niżej — mgła nie świeci zbyt jasno. None: tak, jak robi to gra.
Ray tracing ||| Śledzenie promieni
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Śledzenie promieni w grze: światło, cienie, odbicia. Wygląda najlepiej, ale jest wolniejsze i potrzebuje więcej pamięci karty. Off: zastępuje je szacowanie światła.
Water light ||| Światło wody
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Wł.: woda otrzymuje światło własnej głębi. Wył.: woda jest ciemniejsza i bardziej niebieska, nieco szybciej.
Face relocation and heat haze ||| Przenoszenie twarzy i drżenie powietrza
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: dwa kroki gry są pomijane — przenoszenie twarzy i drżenie powietrza. Szybciej; na niektórych kartach psuły obraz. Run: gra wykonuje oba.
Repainted textures ||| Przemalowane tekstury
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Tekstury, które gra przemalowuje po cichu, są sprawdzane tak często. Częściej — zmiany widać szybciej, ale kosztuje to czas. Off: zwykłe sprawdzenia.
Early depth test ||| Wczesny test głębi
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Wł.: piksele ukryte za innymi są odrzucane przed pokolorowaniem, jak na konsoli. Szybciej. Wył. służy do testów.
Skip big copy-backs ||| Pomijaj duże kopie zwrotne
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Wł.: to, co shadery zapisują do dużych buforów, zostaje na karcie i nie jest kopiowane z powrotem do komputera w każdej klatce. Szybciej. Wyłączaj tylko po to, by sprawdzić brakujący fragment obrazu.
Soft views (no cut freezes) ||| Miękkie widoki (bez zacięć na przerywnikach)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Wł.: pamięć, którą gra mapuje dwukrotnie, jest przechowywana jako kopie, a nie jako widoki okien, które zawieszały grę na przerywnikach.
Texture no wait ||| Tekstury bez oczekiwania
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Wł.: wciąż ładująca się tekstura jest pokazywana w takim stanie, w jakim jest, bez czekania. Mniej przestojów, przez chwilę rozmyta tekstura.
Relay (speed, triangles) ||| Przekazywanie (szybkość, trójkąty)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Wysyła rysowanie gry do karty z naszego wątku. Wyższe poziomy są szybsze i na niektórych komputerach mogą pokazywać uszkodzone trójkąty: jeśli tak, zmniejsz.
Card steps ||| Kroki na karcie
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Kroki, które czekały na kartę na procesorze, są wykonywane na karcie po kolei. Wyższe poziomy są szybsze: zmniejsz, jeśli obraz się psuje.
Constants after placed copies ||| Stałe po umieszczonych kopiach
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Wł.: wypełnienie, które odczytuje to, co właśnie zapisała kopia, pobiera to z karty, a nie po oczekiwaniu. Szybsze na niektórych komputerach.
Narrow GPU barriers ||| Wąskie bariery GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Wł.: oczekiwania między pracą GPU obejmują tylko to, co jest używane, a nie wszystko. Może być szybsze. Test: wyłącz, jeśli obraz się psuje.
Indirect batch ||| Partie pośrednich wywołań
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Rysunki, których obliczenie gra zleca karcie, są wysyłane w partiach. Wyższe poziomy łączą więcej: szybciej. Zmniejsz, jeśli znikają fragmenty obrazu.
Card compares from (KB) ||| Porównania na karcie od (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Najmniejszy bufor gry sprawdzany pod kątem zmian na karcie zamiast na procesorze. 64 sprawdza ich tam więcej: mniej czasu procesora, więcej pamięci karty.
Constants heap in place ||| Sterta stałych w miejscu
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Wł.: mała sterta graficzna gry znajduje się w pamięci karty w miejscu, a nie jako kopie. Test: wyłącz, jeśli obraz się psuje.
Thin lists ||| Cienkie listy
Video memory limit ||| Limit pamięci wideo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Ogranicza pamięć wideo używaną przez grę, zostawiając miejsce dla innych programów. Liczba w MB, co najmniej 2048. Puste: budżet Windows.
Clear shader cache ||| Wyczyść pamięć podręczną shaderów
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Wł.: usuwa przetłumaczone shadery przy starcie, aby zostały zbudowane ponownie. Użyj, gdy aktualizacja popsuła obraz.
Preload shaders ||| Wstępne ładowanie shaderów
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Wł.: buduje wszystkie shadery przed startem gry. Później mniej zacięć, ale długie pierwsze oczekiwanie.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Wł.: wywołania rysowania gry są rejestrowane w naszych wątkach. Zwykle szybciej. Potrzebuje tego generowanie klatek — lub asynchronicznego wysyłania.
Join parts ||| Łączenie części
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Ile części pracy gry jest wysyłanych do karty jako jedna. 8 wysyła mniej, większych porcji: mniej czasu procesora.
Async submit (frame gen without thin) ||| Wysyłanie asynchroniczne (gen. klatek bez cienkich list)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Wł.: praca dla karty jest wysyłana z naszego wątku, po kolei. Pozwala generowaniu klatek działać przy wyłączonych cienkich listach.
Controls and display ||| Sterowanie i ekran
Frame generation ||| Generowanie klatek
Performance (advanced) ||| Wydajność (zaawansowane)
Picture ||| Obraz
Hardware ray tracing ||| Sprzętowe śledzenie promieni
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Promienie gry na rdzeniach śledzenia promieni karty. Próba: zamiast Śledzenia promieni powyżej, nie razem z nim. Shadery śledzenia promieni są tłumaczone ponownie.
More options ||| Więcej opcji
Delete darner.exe in folder ||| Usuń darner.exe w folderze
Deletes the darner.exe in the folder you chose. ||| Usuwa darner.exe w wybranym przez Ciebie folderze.
Stop the game before deleting darner.exe. ||| Zatrzymaj grę przed usunięciem darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Nie ma jeszcze darner.exe do usunięcia. Najpierw zainstaluj runnera.
Could not delete darner.exe: {0} ||| Nie udało się usunąć darner.exe: {0}
1. Custom Runner 1 ||| 1. Własny runner 1
2. Custom Runner 2 ||| 2. Własny runner 2
3. Custom Runner 3 ||| 3. Własny runner 3
1. Get FoxHound ||| 1. Pobierz FoxHound
1080p to 1440p ||| 1080p do 1440p
1113x626 (Balanced) ||| 1113x626 (Zrównoważony)
1280x720 (Quality) ||| 1280x720 (Jakość)
2. Game Settings ||| 2. Ustawienia gry
3. Settings ||| 3. Ustawienia
30 (the game) ||| 30 (gra)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra wydajność, najszybszy)
6x (most) ||| 6x (maksimum)
960x540 (Performance) ||| 960x540 (Wydajność)
Auto ||| Auto
Auto (by mode) ||| Auto (wg trybu)
Balanced ||| Zrównoważony
DARK AREAS (number, e.g. 0.8) ||| CIEMNE OBSZARY (liczba, np. 0.8)
DISPLAY ||| EKRAN
DLAA (native) ||| DLAA (natywny)
Default ||| Domyślny
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Pobiera foxhound-windows-x64.zip z najnowszego wydania i rozpakowuje go.
FRAME RATE ||| LICZBA KLATEK
FSR 3 (older cards) ||| FSR 3 (starsze karty)
Full (default) ||| Pełna (domyślnie)
GAME EXE (game_scarlett_master.exe) ||| EXE GRY (game_scarlett_master.exe)
Half ||| Połowiczna
High ||| Wysoka
Install ||| Zainstaluj
LOG (e.g. warn) ||| LOG (np. warn)
Launch Game ||| Uruchom grę
Low ||| Niska
Medium ||| Średnia
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Wymaga ponownego uruchomienia. Ekrany ładowania i grafika menu pozostają w pełnej rozdzielczości przy każdym ustawieniu.
None ||| Brak
Off ||| Wył.
Open FoxHound ||| Otwórz FoxHound
PROCESS PRIORITY ||| PRIORYTET PROCESU
PROFILE ||| PROFIL
Quality ||| Jakość
RESOLUTION ||| ROZDZIELCZOŚĆ
Releases page ||| Strona wydań
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Działa samodzielnie. „Zainstaluj” pobiera archiwum zip FoxHound i rozpakowuje je; „Otwórz FoxHound” uruchamia Foxhound.exe, który ma własne okno ustawień (w grze naciśnij F1, aby otworzyć jej ustawienia).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| FOLDER STREAMLINE (dla DLSS; bin\x64 z SDK Streamline firmy NVIDIA)
Series S (faster) ||| Series S (szybciej)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Uruchamia Foxhound.exe. Jego ustawienia (rozdzielczość, DLSS, foldery...) znajdują się w jego własnym oknie.
TEXTURE LOADING ||| ŁADOWANIE TEKSTUR
TEXTURE QUALITY (lower uses less video memory) ||| JAKOŚĆ TEKSTUR (niższa zużywa mniej pamięci wideo)
Ultra Performance ||| Ultra wydajność
VRAM LIMIT (GB, or auto) ||| LIMIT VRAM (GB lub auto)
WATER (value from launcher.ini) ||| WODA (wartość z launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Zapisywane bez zmian. Użyj wartości, którą już masz w launcher.ini.
Americas Launcher crashed ||| Americas Launcher uległ awarii
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Włącz „Mysz i klawiatura” i zapisz. W grze naciśnij F1 > Key bindings (mouse and keyboard), aby zmienić klawisze.
Could not save: ||| Nie udało się zapisać:
Downloading FoxHound... ||| Pobieranie FoxHound...
Game exe (game_scarlett_master.exe) ||| Exe gry (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Najpierw uruchom Foxhound.exe raz: wtedy tworzony jest plik ustawień.
Saved. FoxHound uses them the next time it starts. ||| Zapisano. FoxHound użyje ich przy następnym uruchomieniu.
Streamline folder (bin\x64) ||| Folder Streamline (bin\x64)
Unpacking... ||| Rozpakowywanie...
The mods folder could not be created: ||| Nie udało się utworzyć folderu modów:
Could not check: ||| Nie udało się sprawdzić:
Custom Runner ||| Własny runner
Auto Update failed: ||| Autoaktualizacja nie powiodła się:
Could not check for updates: ||| Nie udało się sprawdzić aktualizacji:
Failed to load: ||| Nie udało się załadować:
Install failed: ||| Instalacja nie powiodła się:
Loaded from ||| Wczytano z
Update failed: ||| Aktualizacja nie powiodła się:
Could not load the FoxHound releases: {0} ||| Nie udało się wczytać wydań FoxHound: {0}
(experimental) ||| (eksperymentalne)
(installed) ||| (zainstalowana)
No releases with a foxhound zip were found. ||| Nie znaleziono wydań z plikiem zip foxhound.
Choose a FoxHound release to download: ||| Wybierz wydanie FoxHound do pobrania:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| „Instaluj najnowszą” pobiera najnowszy stabilny FoxHound. „Instaluj starą” pozwala wybrać dowolne wydanie, także eksperymentalne.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Pobiera najnowszy stabilny foxhound-windows-x64.zip. Wydania eksperymentalne nie są używane.
Pick any FoxHound release, including experimental ones. ||| Wybierz dowolne wydanie FoxHound, także eksperymentalne.
Darner Save ||| Zapisy Darner
VIctory Based Runners Save ||| Zapisy runnerów opartych na VIctory
Darner Mods ||| Mody Darner
VIctory Based Runners Mods ||| Mody runnerów opartych na VIctory
Works with the Victory based runners. ||| Działa z runnerami opartymi na Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Uruchom runner oparty na Victory raz; folder tworzy się automatycznie.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tu zmienić.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
Recommended Runners for now ||| Polecane runnery na razie
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| Automatyczny instalator modów
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Sprawdź aktualizacje
Delete ||| Usuń
Clear all mods ||| Usuń wszystkie mody
Darner Mods Folder ||| Folder modów Darner
VIctory Based Runners Mods Folder ||| Folder modów runnerów opartych na VIctory
Not installed for any runner. ||| Nie zainstalowano dla żadnego runnera.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Ostrzeżenie: za wymienione tutaj mody odpowiadają ich autorzy. Sprawdź sam stronę GitHub i upewnij się, że ufasz modowi, zanim go zainstalujesz lub zaktualizujesz. Ten launcher nie sprawdza ich bezpieczeństwa.
Working... ||| Trwa praca...
Check manually added exe ||| Sprawdź ręcznie dodany plik exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Wybierz plik darner.exe umieszczony przez siebie. Jest traktowany jako pobrany; jego wersja jest wyświetlana jako nieznana.
Delete everything about darner ||| Usuń wszystko, co związane z Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Usuwa darner.exe i folder darner w %LOCALAPPDATA% (ustawienia, pamięć podręczna, pliki NVIDIA, zapisy).
Stop the game before deleting darner. ||| Zamknij grę przed usunięciem darner.
There is nothing to delete yet. Install the runner first. ||| Nie ma jeszcze nic do usunięcia. Najpierw zainstaluj runner.
Wait until darner has finished. ||| Poczekaj, aż darner się zakończy.
Choose the darner.exe you added yourself ||| Wybierz plik darner.exe, który dodałeś
The file must be darner.exe. ||| Plik musi być darner.exe.
Checking darner.exe against all releases... ||| Sprawdzanie darner.exe ze wszystkimi wydaniami...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| Ustawiono darner.exe. Uwaga: w tym folderze nie znaleziono game_scarlett_master.exe; darner musi być w folderze gry.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Włączone
On + Boost ||| Włączone + Boost
UPSCALE ||| SKALOWANIE
SERIES X INPUT (sets the DLSS mode) ||| WEJŚCIE SERIES X (ustawia tryb DLSS)
SERIES S INPUT (sets the DLSS mode) ||| WEJŚCIE SERIES S (ustawia tryb DLSS)
SERIES X OUTPUT ||| WYJŚCIE SERIES X
SERIES S OUTPUT ||| WYJŚCIE SERIES S
Off (no DLSS) ||| Wyłączone (bez DLSS)
Off (no DLSS): 1280x720 ||| Wyłączone (bez DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (nieobsługiwane na Series S)
Quality: 1280x720 ||| Jakość: 1280x720
Balanced: 1113x626 ||| Zrównoważone: 1113x626
Performance: 960x540 ||| Wydajność: 960x540
Ultra Performance: 640x360 ||| Ultra wydajność: 640x360
1920x1080 (the game's) ||| 1920x1080 (jak w grze)
2560x1440 (experimental) ||| 2560x1440 (eksperymentalne)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (eksperymentalne, karty 8 GB mogą zabraknąć pamięci)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Wymaga włączonego DLSS lub FSR 4 jako typu generowania klatek.
Get NVIDIA DLSS files ||| Pobierz pliki NVIDIA DLSS
Get AMD FSR files ||| Pobierz pliki AMD FSR
Open darner-settings.txt ||| Otwórz darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Wczytuje shadery jednorazowo, tylko przy tym uruchomieniu, a potem uruchamia grę.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Pobieranie: każdy przycisk otwiera okno uruchamiające polecenie Darner (darner get-dlss lub darner get-fsr), które pozostaje otwarte, dopóki go nie zamkniesz.
Pipeline / shared cache for Darner ||| Pipeline / wspólna pamięć podręczna dla Darner
Storage & Cache ||| Pamięć i pamięć podręczna
Auto Save ||| Automatyczny zapis
Re-Save ||| Przywróć zapis
Darner Save folder ||| Folder zapisów Darner
VIctory Based Runners Save folder ||| Folder zapisów runnerów opartych na VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Zapisy z folderu saves w repozytorium GitHub. Instaluj umieszcza wybrany zapis w Darner, w runnerach opartych na VIctory lub w obu.
Controls and display ||| Sterowanie i wyświetlanie
Performance (advanced) ||| Wydajność (zaawansowane)
FPS and stats position ||| Położenie FPS i statystyk
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Narożnik, w którym znajduje się linia FPS i panel statystyk. Wybierz taki, który nie zasłania wskaźników gry, np. zdrowia (lewy górny) lub pieniędzy i amunicji (prawy górny).
Top left ||| Lewy górny
Top right ||| Prawy górny
Bottom left ||| Lewy dolny
Bottom right ||| Prawy dolny
Stats panel transparency ||| Przezroczystość panelu statystyk
How see-through the stats panel is. ||| Jak przezroczysty jest panel statystyk.
HDR (turn on Windows HDR first) ||| HDR (najpierw włącz HDR w Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Włączone: gra wyświetla HDR zgodnie z jasnością ekranu. Wyłączone: SDR, jak wcześniej.
Map key speed ||| Prędkość klawiszy na mapie
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Jak mocno klawisze wychylają gałkę na mapie i w menu, więc WASD przesuwa zaznaczenie wolniej. 1 to pełna prędkość gry. Klawisze podczas chodzenia się nie zmieniają.
0.5 (default) ||| 0,5 (domyślnie)
1 (full) ||| 1 (pełna)
Skip intro videos ||| Pomijaj filmy wstępne
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Włączone: pomija logo i filmy wstępne na początku. Filmy podczas gry nadal się odtwarzają.
Sharpen amount ||| Ilość wyostrzenia
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Wyostrza obraz z DLSS przed narysowaniem interfejsu. Wyższa wartość to ostrzejszy obraz. Tylko przy włączonym DLSS.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS podąża za krawędziami. CAS wyostrza też drobne tekstury. CAS działa tylko przy obrazie 8-bitowym; w innym przypadku NIS.
Texture LOD bias ||| Przesunięcie LOD tekstur
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Przesunięcie poziomu szczegółowości tekstur dodawane do próbkowania w grze. OFF to wartość gry.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO MIĘKKIE
Card reads game memory ||| Karta odczytuje pamięć gry
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Włączone: karta odczytuje części pamięci gry w miejscu, bez kopiowania. Mniej pamięci PC. Może być wolniej lub nie działać z każdą kartą. Wyłączone: kopie, jak wcześniej.
Off (copies) ||| Wyłączone (kopie)
Part ||| Częściowo
Part and buffers ||| Częściowo i bufory
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Zainstaluj worldsmith.dll w:
Choose at least one runner. ||| Wybierz co najmniej jeden runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| OSTRZEŻENIE: To ostrzeżenie dotyczy WSZYSTKICH modów na tej liście. Mody są odpowiedzialnością ich autorów. Sprawdź sam stronę GitHub każdego modu i upewnij się, że mu ufasz, zanim go zainstalujesz.
1. Get ReVIctory ||| 1. Pobierz ReVIctory
Launch ReVIctory ||| Uruchom ReVIctory
Running... ||| Działa...
Choose a ReVIctory release to download: ||| Wybierz wersję ReVIctory do pobrania:
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| Install pobiera victory.exe do Folderu gry (w Ustawieniach). Launch ReVIctory go uruchamia; Stop go zatrzymuje.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Najpierw ustaw Folder gry w Ustawieniach. victory.exe zostanie tam pobrany.
Delete victory.exe in folder ||| Usuń victory.exe w folderze
Delete everything about ReVIctory ||| Usuń wszystko o ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| PROPORCJE OBRAZU (obraz 1440p Series X)
1.5. Get Community Fix ||| 1.5. Pobierz Community Fix
3. Game settings ||| 3. Ustawienia gry
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Poprawka/fix społeczności dla larp.exe, ale nie jest wymagana. Po zwykłej aktualizacji runnera trzeba ją zastosować ponownie.
(Patch applied) ||| (Poprawka zastosowana)
(Not applied, but not required) ||| (Nie zastosowana, ale nie jest wymagana)
Install V ||| Zainstaluj V
Delete Community fix ||| Usuń Community Fix
Change game folder ||| Zmień folder gry
Change folder ||| Zmień folder
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Wybierz folder gry. To także Game Folder w Ustawieniach, a game-dir.txt zostanie nadpisany tą ścieżką.
Choose the game folder ||| Wybierz folder gry
Choose a fix release (newest first): ||| Wybierz wydanie poprawki (najnowsze najpierw):
Choose a CNF release to download: ||| Wybierz wydanie CNF do pobrania:
Download the normal runner first: 1. Get the runner. ||| Najpierw pobierz zwykły runner: 1. Pobierz runner.
Not applied yet. Click Install V. ||| Jeszcze nie zastosowano. Kliknij Zainstaluj V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Przywraca zwykły larp.exe (larp-original.exe). Działa tylko, gdy poprawka jest zastosowana.
Pipeline / shared cache for CNF ||| Pipeline / wspólny cache dla CNF
Mods for CNF may not work yet. This has not been tested. ||| Mody do CNF mogą jeszcze nie działać. Nie zostało to przetestowane.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID tytułu jest na każdym komputerze inne, więc launcher wyszukuje je za Ciebie. Folderu nie można tu zmienić.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID\saves, a potem kliknij Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID, a potem ponownie otwórz tę stronę.
Play Series S ||| Graj Series S
Play Series X ||| Graj Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Tutaj są adresy GitHub runnerów. Kliknij runner, aby otworzyć jego stronę w przeglądarce.
Which runner's saves do you want to bring back? ||| Zapisy którego runnera chcesz przywrócić?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Nie ma jeszcze kopii saves.old do przywrócenia. Kopia powstaje za pierwszym razem, gdy klikniesz Install.
Re-Save brings back the saves from before Install for: {0}. The current saves folder is deleted. Continue? ||| Re-Save przywraca zapisy sprzed Install dla: {0}. Obecny folder zapisów zostanie usunięty. Kontynuować?
Re-Saved: {0}. ||| Przywrócono: {0}.
Installed {0} into {1}. ||| Zainstalowano {0} w {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Najpierw uruchom {0} raz, aby utworzyć folder zapisów (data\<TITLE_ID>\saves). Nic tam nie zostało zainstalowane.
Choose a save in the list first. ||| Najpierw wybierz zapis z listy.
Loading saves... ||| Wczytywanie zapisów...
No saves in the list yet. ||| Na liście nie ma jeszcze zapisów.
Wait until CNF has finished. ||| Poczekaj, aż CNF się zakończy.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Najpierw ustaw Game Folder w Ustawieniach. Zapisywany jest w nim game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera larp.zip, rozpakowuje go i zapisuje game-dir.txt z Game Folder. Play uruchamia series-s.cmd lub series-x.cmd.
Downloads the newest larp.zip. ||| Pobiera najnowszy larp.zip.
Install save ||| Zainstaluj zapis
(applied) ||| (zastosowano)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Usunie to victory.exe i cały folder {0}, wraz z ustawieniami, cache i zapisami. Kontynuować?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Usunie to darner.exe i cały folder {0}, wraz z ustawieniami, cache, plikami NVIDIA i wszystkimi zapisami Darnera. Kontynuować?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Usunąć ViceX-Darner (vicex.dll i folder vicex) z: {0}? Inne mody nie zostaną naruszone.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Usunąć worldsmith.dll z: {0}? Inne mody nie zostaną naruszone.
Could not check for updates (offline?). ||| Nie udało się sprawdzić aktualizacji (offline?).
Could not check the release page: {0} ||| Nie udało się sprawdzić strony wydań: {0}
Could not delete everything about ReVIctory: {0} ||| Nie udało się usunąć wszystkiego z ReVIctory: {0}
Could not delete everything about darner: {0} ||| Nie udało się usunąć wszystkiego z darner: {0}
Could not delete everything: {0} ||| Nie udało się wszystkiego usunąć: {0}
Could not delete victory.exe: {0} ||| Nie udało się usunąć victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Nie udało się zainstalować ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Nie udało się zainstalować World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Nie udało się wczytać wydań CNF: {0}
Could not load the ReVIctory releases: {0} ||| Nie udało się wczytać wydań ReVIctory: {0}
Could not load the fix releases: {0} ||| Nie udało się wczytać wydań poprawki: {0}
Could not load the other releases from the release page: {0} ||| Nie udało się wczytać pozostałych wydań ze strony: {0}
Could not load the saves list: {0} ||| Nie udało się wczytać listy zapisów: {0}
Could not make the saves.old backup: {0} ||| Nie udało się utworzyć kopii saves.old: {0}
Could not open the file: {0} ||| Nie udało się otworzyć pliku: {0}
Could not read the CNF release page: {0} ||| Nie udało się odczytać strony wydań CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Nie udało się odczytać strony wydań ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Nie udało się odczytać strony wydań World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Nie udało się odczytać wydań poprawki: {0}
Could not start Foxhound.exe: {0} ||| Nie udało się uruchomić Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Nie udało się uruchomić darner.exe: {0}
Re-Save failed: {0} ||| Re-Save nie powiodło się: {0}
Failed to delete Darner cache: {0} ||| Nie udało się usunąć cache Darnera: {0}
Failed to delete the CNF cache: {0} ||| Nie udało się usunąć cache CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Zmiany są zapisywane w {0} od razu. Niektóre działają przy następnym uruchomieniu.
Not written: {0} ||| Nie zapisano: {0}
Install failed (is the game still running?): {0} ||| Instalacja nie powiodła się (czy gra nadal działa?): {0}
Delete failed (is the game still running?): {0} ||| Usuwanie nie powiodło się (czy gra nadal działa?): {0}
Downloading larp.zip... ||| Pobieranie larp.zip...
Downloading victory.exe... ||| Pobieranie victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Pobiera najnowszy leila.exe do wybranego folderu.
Downloads the newest victory.exe. ||| Pobiera najnowszy victory.exe.
Deletes the victory.exe in the game folder. ||| Usuwa victory.exe z folderu gry.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Usuwa victory.exe i folder revictory w %LOCALAPPDATA% (ustawienia, cache, zapisy).
Install darner.exe first (Install last or Install old). ||| Najpierw zainstaluj darner.exe (Install last lub Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last pobiera najnowszy victory.exe. Install old pozwala wybrać dowolne wydanie.
No Windows fix was found in the releases. ||| Nie znaleziono poprawki dla Windows w wydaniach.
No darner.exe is in that folder yet. Click Install to download it there. ||| W tym folderze nie ma jeszcze darner.exe. Kliknij Install, aby go tam pobrać.
No releases with a larp.zip were found. ||| Nie znaleziono wydań z larp.zip.
No releases with a leila.exe were found. ||| Nie znaleziono wydań z leila.exe.
No releases with a victory.exe were found. ||| Nie znaleziono wydań z victory.exe.
Open Release ||| Otwórz wydanie
Open this build's test report on portwatch-vi.xyz ||| Otwórz raport testu tej wersji na portwatch-vi.xyz
Open this project's repository ||| Otwórz repozytorium projektu
Opens portwatch-vi.xyz in your browser to report a test. ||| Otwiera portwatch-vi.xyz w przeglądarce, aby zgłosić test.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Wybierz victory.exe, który sam umieściłeś. Jest liczony jako pobrany; jeśli żadne wydanie nie pasuje, jego wersja jest pokazywana jako nieznana.
Pick an earlier release of leila.exe. ||| Wybierz wcześniejsze wydanie leila.exe.
Pick any ReVIctory release. ||| Wybierz dowolne wydanie ReVIctory.
Pick any release. ||| Wybierz dowolne wydanie.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Wybierz folder, w którym jest darner.exe (folder z exe gry). Nic nie jest pobierane.
Stop the game before deleting ReVIctory. ||| Zamknij grę przed usunięciem ReVIctory.
Stop the game before deleting victory.exe. ||| Zamknij grę przed usunięciem victory.exe.
The file must be victory.exe. ||| Plik musi być victory.exe.
Wait until victory.exe has finished. ||| Poczekaj, aż victory.exe się zakończy.
Choose the victory.exe you added yourself ||| Wybierz victory.exe, który sam dodałeś
Checking victory.exe against all releases... ||| Sprawdzanie victory.exe ze wszystkimi wydaniami...
Choose a release of leila.exe to download: ||| Wybierz wydanie leila.exe do pobrania:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Wybierz folder dla leila.exe (Leila konfiguruje folder gry przy pierwszym uruchomieniu)
Closest effort to playable ||| Najbliżej grywalności
CNF Mods Folder ||| Folder modów CNF
CNF Save folder ||| Folder zapisów CNF
Install "{0}" into: ||| Zainstalować „{0}” w:
Top 10 of The race, from ||| Top 10 w The race, z
The options of the game's F10 menu. Each change is written to settings.ini. ||| Opcje menu F10 gry. Każda zmiana jest zapisywana w settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 pokazuje panel wydajności (liczba klatek i czas, pamięć); F10 menu ustawień: upscaler (DLSS lub FSR) z trybem i ostrością, generowanie klatek (przez DLSS lub FSR) i Reflex, zachowane do następnego uruchomienia.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Tylko przy pierwszym uruchomieniu: CNF kompiluje shadery — może to potrwać dziesiątki minut (zgłaszane ok. 30–40 min na karcie 16 GB); ładowanie jest wolne, nie zamykaj go. Jeśli po kompilacji ekran pozostanie szary/bezczynny, naciśnij raz Enter w oknie gry.
FSR 4 (experimental) ||| FSR 4 (eksperymentalne)
Frame rate ||| Liczba klatek
Graphical fidelity ||| Jakość grafiki
Memory use ||| Zużycie pamięci
GPU: N/A ||| GPU: brak
Game executable (*.exe) ||| Plik wykonywalny gry (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} renderuje w rozmiarze wejściowym i skaluje do wyjściowego.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} renderuje w tym rozmiarze i skaluje do 1080p.
by {0} ||| autor: {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| Plik darner-settings.txt jeszcze nie istnieje. Uruchom Darnera raz: gra go utworzy.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Nie udało się połączyć z git.gtahub.st. Strona może być zablokowana w Twojej sieci lub chwilowo niedostępna. Sprawdź połączenie z internetem (lub spróbuj innej sieci) i spróbuj ponownie.
Check manually added CNF ||| Sprawdź ręcznie dodany CNF
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Wybierz folder CNF-Larp, który sam umieściłeś. Aktualizacje, wspólny cache i zapisy będą używać tego folderu.
Move CNF folder ||| Przenieś folder CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Pobiera najnowszy plik worldsmith.dll.
Original CNF Mods Folder ||| Folder modów Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Mody dla Original CNF jeszcze nie działają. Nie zostały przetestowane.
Larpcity (Community) Mods Folder ||| Folder modów Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folder modów wewnątrz folderu Community CNF-Larp. Launcher tworzy go, jeśli go brakuje. Tego folderu nie można tutaj zmienić.
Larp-AMD Mods Folder ||| Folder modów Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folder modów wewnątrz folderu Larp-AMD. Launcher tworzy go, jeśli go brakuje. Tego folderu nie można tutaj zmienić.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instaluje worldsmith.dll w wybranych runnerach: Darner, VIctory Based Runners, Community CNF-Larp i Larp-AMD. Original CNF nie jest uwzględniony.
Choose a World Smith Trainer VI version to download: ||| Wybierz wersję World Smith Trainer VI do pobrania:
Install an older World Smith Trainer VI ||| Zainstaluj starszą wersję World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Nie udało się odczytać wydań World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Nie znaleziono wydania World Smith Trainer VI z plikiem worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Folder zapisów oryginalnego CNF
Larpcity (Community) save folder ||| Folder zapisów CNF-Larp od społeczności
Larp-AMD save folder ||| Folder zapisów Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp-Community: data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp-AMD: data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tutaj zmienić.
Install downloads the zip release from github.com/iceboerg00/larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie zip z github.com/iceboerg00/larp-amd, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Original CNF ||| Oryginalny CNF
original CNF build ||| oryginalna wersja CNF
Community CNF-Larp ||| CNF-Larp od społeczności
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp społecznościowy dla GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/gamingwithhomie/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie nvidia-FULL lub amd-FULL z github.com/gamingwithhomie/larp, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Broken for now. It will be fixed later. ||| Obecnie uszkodzone. Zostanie naprawione później.
Please continue from the log below. ||| Kontynuuj według logu poniżej.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera larp.zip, rozpakowuje go, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Najpierw ustaw Game Folder w Ustawieniach. configure.cmd pyta o niego jako pierwsze.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Pobierz ręcznie i ustaw, wybierając folder CNF ikoną koła zębatego w prawym górnym rogu.
(please extract the file from the zip) ||| (najpierw wypakuj plik z zip)
Set default folder ||| Ustaw domyślny folder
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Wróć do standardowego folderu CNF-Larp w AppData. Pliki nie są przenoszone.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Przenieś cały folder CNF-Larp w inne miejsce. Aktualizacje, wspólny cache i zapisy będą używać nowego miejsca.
Choose the CNF-Larp folder ||| Wybierz folder CNF-Larp
Choose where to move CNF-Larp ||| Wybierz, gdzie przenieść CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Ten folder nie wygląda na CNF-Larp. Wybierz folder, w którym jest bin\larp.exe, series-s.cmd lub series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Folder CNF-Larp zostanie przeniesiony w inne miejsce. Przeniesienie może zepsuć ustawienia systemu wskazujące na stary folder, na przykład skróty lub dowiązania. Kontynuować ostrożnie?
CNF is not installed here, so there is nothing to move. ||| CNF nie jest tu zainstalowany, więc nie ma czego przenosić.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| W {0} istnieje już folder CNF-Larp. Wybierz inne miejsce.
Could not move CNF-Larp: {0} ||| Nie udało się przenieść CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| Przeniesiono CNF-Larp do: {0}
Pick a place outside the CNF-Larp folder. ||| Wybierz miejsce poza folderem CNF-Larp.
Preparing the move... ||| Przygotowywanie przenoszenia...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Przenoszenie CNF-Larp: {0}% ({1} z {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp: data\<TITLE_ID>\saves. ID tytułu jest na każdym komputerze inne, więc launcher wyszukuje je za Ciebie. Folderu nie można tu zmienić.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Folder modów wewnątrz folderu CNF-Larp. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
""";
}
