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
Collapse menu ||| Zwiń menu
Expand menu ||| Rozwiń menu
General ||| Ogólne
Library ||| Biblioteka
More ||| Więcej
Show runner pages ||| Pokaż strony runnerów
Hide runner pages ||| Ukryj strony runnerów
Latest ||| Najnowsza
Contributors ||| Współtwórcy
release ||| wersja
releases ||| wersji
Newer ||| Nowsza
Older ||| Starsza
change ||| zmiana
changes ||| zmian
areas ||| obszarów
fix ||| poprawka
fixes ||| poprawek
Fix ||| Poprawka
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
Ultrawide (native) ||| Ultraszeroki (natywna)
Start maximized ||| Uruchamiaj ze zmaksymalizowanym oknem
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
Record run ||| Nagraj pomiar
Frame count ||| Liczba klatek
Slowest {0} · FPS ||| Najwolniejsze {0} · FPS
Measure performance ||| Zmierz wydajność
Use the same route and settings. FPS is based on PresentMon intervals. ||| Użyj tej samej trasy i tych samych ustawień. FPS oblicza się na podstawie odstępów z PresentMon.
Import CSV ||| Importuj CSV
Copy report ||| Kopiuj raport
Export JSON ||| Eksportuj JSON
Clear results ||| Wyczyść wyniki
Average FPS ||| Średnie FPS
Duration (s) ||| Czas (s)
Swap chains ||| Łańcuchy wymiany
Start a game or import a PresentMon CSV. ||| Uruchom grę lub zaimportuj CSV z PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Uruchomić tę konsolę PresentMon? Pomiar rozpocznie się po 5 sekundach.
Reports include measurements only. ||| Raporty zawierają tylko pomiary.
Capture failed. Check the game and PresentMon. ||| Pomiar nie powiódł się. Sprawdź grę i PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Wybierz CSV dla jednego procesu z kolumną MsBetweenPresents.
Report copied. ||| Skopiowano raport.
Copy or save log ||| Kopiuj lub zapisz dziennik
Copy log ||| Kopiuj dziennik
Save log ||| Zapisz dziennik
Log copied. ||| Skopiowano dziennik.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Typowe ścieżki są ukryte. Usuń pozostałe dane osobowe przed udostępnieniem.
Apply ||| Zastosuj
Vodka in Larp Based ||| Vodka w Larp Based
Gimzzy in Larp Based ||| Gimzzy w Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Gra nie wymaga wszystkich składników środowiska uruchomieniowego. Pobierz tylko te, których potrzebujesz.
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
New Custom Runner ||| Nowy własny runner
{0}: settings ||| {0}: ustawienia
Add runner ||| Dodaj runner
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
Auto Update: OFF ||| Autoaktualizacja: WYŁ
Auto Update: ON ||| Autoaktualizacja: WŁ
Discord RPC: OFF ||| Discord RPC: WYŁ
Discord RPC: ON ||| Discord RPC: WŁ
Show Build: OFF ||| Pokazuj wersję: WYŁ
Show Build: ON ||| Pokazuj wersję: WŁ
Current version ||| Bieżąca wersja
Current version: v{0} ||| Bieżąca wersja: v{0}
Update Now ||| Aktualizuj teraz
Game Folder ||| Folder gry
Select Game Folder ||| Wybierz folder gry
Game Executable ||| Plik wykonywalny gry
Select Game Exe ||| Wybierz exe gry
In Settings, select the folder containing your game files. ||| W ustawieniach wybierz folder zawierający pliki gry.
In Settings, select the game's .exe file inside the Game Folder. ||| W ustawieniach wybierz plik .exe gry z folderu gry.
Use the folder containing this .exe as your new Game Folder? ||| Czy użyć folderu zawierającego ten plik .exe jako nowego folderu gry?
Open Settings ||| Otwórz ustawienia
Custom Runners ||| Własne runnery
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runnery dodane z listy Uruchom. Wprowadź adres URL repozytorium GitHub bez „.git” na końcu. Przykład: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Jego nazwa i adres URL zostaną usunięte. Zainstalowane pliki zostaną zachowane.
GitHub repository URL ||| Adres URL repozytorium GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Przykład: https://github.com/Marvisak/VIctory (bez „.git” na końcu)
Progress and logs for {0} are on its page. ||| Postęp i logi {0} są na jego stronie.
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
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start usuwa kompilacje i pamięć podręczną z domyślnych lokalizacji. Zapisy, mody i własne foldery zostają zachowane.
Remove the builds and caches listed below? ||| Usunąć poniższe kompilacje i pamięć podręczną?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Pliki z tych folderów z wyjątkiem data, saves i mods zostaną usunięte. Wyeksportowane zapisy, własne foldery i pliki gry pozostaną na dysku.
Cool Start (Reset) ||| Cool Start (reset)
Review default builds and caches before deleting them ||| Sprawdź domyślne kompilacje i pamięć podręczną przed usunięciem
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
Select the game exe (game_scarlett_master.exe) ||| Wybierz exe gry (game_scarlett_master.exe)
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
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| Nie znaleziono okna wyboru plików. Zainstaluj zenity lub kdialog albo wpisz ścieżkę w polu i naciśnij Enter.
The game folder does not exist: {0} ||| Folder gry nie istnieje: {0}
The game exe does not exist: {0} ||| Plik exe gry nie istnieje: {0}
Local folder... ||| Folder lokalny...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| Użyj lokalnego folderu źródłowego zamiast adresu GitHub: nic nie jest pobierane, aktualizowane ani sprawdzane.
Show Pre-launch Tips: ON ||| Pokazuj wskazówki przed uruchomieniem: WŁ
Show Pre-launch Tips: OFF ||| Pokazuj wskazówki przed uruchomieniem: WYŁ
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Pokazuje wskazówki przed startem gry. Wyłącz, aby pomijać to okno; możesz je tutaj w każdej chwili włączyć ponownie.
Don't show this again ||| Nie pokazuj więcej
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
Frame generation ||| Generowanie klatek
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
FSR 3 (older cards) ||| FSR 3 (starsze karty)
Full (default) ||| Pełna (domyślnie)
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
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Działa samodzielnie. „Zainstaluj” pobiera archiwum zip FoxHound i rozpakowuje je; „Uruchom grę” uruchamia Foxhound.exe, który ma własne okno ustawień (w grze naciśnij F1, aby otworzyć jej ustawienia).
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
Game exe (game_scarlett_master.exe) ||| Plik exe gry (game_scarlett_master.exe)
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
Install failed:  ||| Instalacja nie powiodła się: 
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
Mods Installer ||| Instalator modów
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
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
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install pobiera victory.exe do Folderu gry (w Ustawieniach). Uruchom grę go uruchamia; Zatrzymaj grę go zatrzymuje.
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
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Nie udało się otworzyć opcji uruchamiania ({0}). Zmiany nie zostaną zapisane, dopóki launcher nie zostanie uruchomiony ponownie.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Nie udało się odczytać opcji uruchamiania ({0}). Zmiany nie zostaną zapisane, dopóki launcher nie zostanie uruchomiony ponownie.
Launch options could not be read ({0}). The file was kept as {1}. ||| Nie udało się odczytać opcji uruchamiania ({0}). Plik zachowano jako {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Plik opcji uruchamiania był uszkodzony; zachowano go jako {0} i zapisano ponownie.
Unknown error ||| Nieznany błąd
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Pamięć
Tools ||| Narzędzia
Keyboard ||| Klawiatura
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (natywny)
Left out ||| Pominięte
Run (slower, smears) ||| Uruchom (wolniej, smużenie)
Every frame ||| Co klatkę
Every 4 frames ||| Co 4 klatki
0% (off) ||| 0% (wyłączone)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (maks.)
1 (off) ||| 1 (wyłączone)
0 (off) ||| 0 (wyłączone)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Zapisano w {0}. FoxHound odczytuje je przy starcie. Klucze, których ta strona nie pokazuje, pozostają bez zmian.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Brak ustawień FoxHound. Uruchom Foxhound.exe raz i wybierz folder gry; wtedy ustawienia pojawią się tutaj.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Twój obecny zapis zachowano w folderze kopii zapasowej o nazwie saves.old, obok folderu zapisów, dla: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Ta kopia zapasowa pozostaje taka sama od teraz, bez względu na liczbę instalacji. Aby przywrócić obecny zapis, naciśnij Re-Save.
VIctory Based Runners ||| Runnery oparte na VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Nie ma jeszcze pliku victory.exe do usunięcia. Najpierw zainstaluj runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} nie znajduje się w folderze CNF. Zainstaluj CNF ponownie.
Delete everything in the mods folder of {0}? ||| Usunąć wszystko z folderu modów {0}?
Some files could not be deleted: ||| Niektórych plików nie udało się usunąć:
Frame-rate cap ||| Limit liczby klatek
Upscaler ||| Upscaler
Upscaler mode ||| Tryb upscalera
Upscaler sharpening ||| Ostrość upscalera
Frame generator ||| Generator klatek
Texture detail ||| Szczegółowość tekstur
Render scale (title's) ||| Skala renderowania (gry)
Temporal anti-aliasing ||| Czasowe wygładzanie krawędzi
Motion blur ||| Rozmycie ruchu
Motion blur limit ||| Limit rozmycia ruchu
Motion blur scale ||| Skala rozmycia ruchu
Gamma ||| Gamma
Sync interval ||| Interwał synchronizacji
Desired frame rate ||| Pożądana liczba klatek
Sun shadow quality ||| Jakość cieni słońca
Global illumination quality ||| Jakość globalnego oświetlenia
Graphics quality preset ||| Ustawienie jakości grafiki
Lighting quality ||| Jakość oświetlenia
Local shadow quality ||| Jakość lokalnych cieni
Mirror quality ||| Jakość luster
Particle quality ||| Jakość cząsteczek
Reflection quality ||| Jakość odbić
Subsurface scattering ||| Rozpraszanie podpowierzchniowe
Tessellation ||| Tesselacja
Texture quality ||| Jakość tekstur
Volumetrics quality ||| Jakość efektów objętościowych
Water quality ||| Jakość wody
Asynchronous compute ||| Obliczenia asynchroniczne
Light through thin surfaces ||| Światło przez cienkie powierzchnie
Ray-tracing structure quality ||| Jakość struktur ray tracingu
Damage models ||| Modele uszkodzeń
Decal quality ||| Jakość naklejek
Decoration texture shift ||| Przesunięcie tekstur dekoracji
Deep surface quality ||| Jakość głębokich powierzchni
Sun screen-space shadows ||| Cienie słońca w przestrzeni ekranu
Fur display quality ||| Jakość wyświetlania sierści
Grass detail distance ||| Odległość szczegółów trawy
Hair memory budget ||| Budżet pamięci włosów
Hair simulation quality ||| Jakość symulacji włosów
Object detail distance ||| Odległość szczegółów obiektów
Texture distance, all ||| Odległość tekstur, wszystkie
Texture distance, high mat ||| Odległość tekstur, materiały wysokie
Texture distance, medium mat ||| Odległość tekstur, materiały średnie
Texture distance, low mat ||| Odległość tekstur, materiały niskie
Texture distance, buildings ||| Odległość tekstur, budynki
Texture distance, objects ||| Odległość tekstur, obiekty
Texture distance, HD models ||| Odległość tekstur, modele HD
Texture distance, lone HD ||| Odległość tekstur, samotne HD
Texture distance, distant ||| Odległość tekstur, dalekie
Texture distance, far 1 ||| Odległość tekstur, daleko 1
Texture distance, far 2 ||| Odległość tekstur, daleko 2
Texture distance, far 3 ||| Odległość tekstur, daleko 3
Texture distance, far 4 ||| Odległość tekstur, daleko 4
Small object cull size ||| Rozmiar pomijania małych obiektów
Texture upgrades a frame ||| Ulepszenia tekstur na klatkę
Texture streaming quality ||| Jakość strumieniowania tekstur
Lens flare resolution shift ||| Przesunięcie rozdzielczości flar
People texture limit ||| Limit tekstur ludzi
People props texture limit ||| Limit tekstur rekwizytów ludzi
Parallax occlusion quality ||| Jakość okluzji paralaksy
Ray-traced sun shadows ||| Cienie słońca z ray tracingiem
Ray-traced local shadows ||| Lokalne cienie z ray tracingiem
Ray-traced distant lights ||| Odległe światła z ray tracingiem
Ray-traced moving shadows ||| Ruchome cienie z ray tracingiem
See-through shadow quality ||| Jakość cieni przezroczystych powierzchni
Tinted see-through shadows ||| Barwne cienie przezroczystych powierzchni
Grass shadows ||| Cienie trawy
Long shadows ||| Długie cienie
Particle shadows ||| Cienie cząsteczek
Soft shadows ||| Miękkie cienie
Sharpening strength (adv.) ||| Siła wyostrzania (zaaw.)
Screen-space samples ||| Próbki w przestrzeni ekranu
Transfer queues ||| Kolejki transferu
Tree quality ||| Jakość drzew
Tree tessellation ||| Tesselacja drzew
Imposter quality ||| Jakość imposterów
Vehicle detail bias ||| Odchylenie szczegółów pojazdów
Vehicle texture limit ||| Limit tekstur pojazdów
High-detail vehicles ||| Pojazdy o wysokich szczegółach
Volumetric lighting quality ||| Jakość oświetlenia objętościowego
Volumetric full resolution ||| Efekty objętościowe w pełnej rozdzielczości
Water lighting quality ||| Jakość oświetlenia wody
Water reflection width ||| Szerokość odbicia wody
Water reflection height ||| Wysokość odbicia wody
Water screen-space reflection ||| Odbicie wody w przestrzeni ekranu
Water simulation quality ||| Jakość symulacji wody
Water wave simulation ||| Symulacja fal wody
Water tessellation ||| Tesselacja wody
Weapon texture limit ||| Limit tekstur broni
Height-map shadow quality ||| Jakość cieni mapy wysokości
Map multisampling ||| Multisampling mapy
Variable-rate shading ||| Cieniowanie o zmiennej szybkości
Time-of-day quality ||| Jakość pory dnia
Texture level bias ||| Odchylenie poziomu tekstur
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Rozmiar wyjścia, w jakim gra renderuje: jej okno, bufory tylne i cele dopasowane do wyjścia (rozmiar renderowania jest jego częścią). Działa od następnego uruchomienia (gra tworzy okno i bufory tylne w tym rozmiarze raz, przy starcie).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Klatki na sekundę, do których dąży gra: odstęp klatek, o który prosi, i najmniejszy krok jej zegara gry. Działa od razu.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Co skaluje obraz: NVIDIA DLSS lub AMD FSR (FSR 4 na kartach AMD, które go obsługują, w przeciwnym razie FSR 3.1), zamiast upscalera gry, która renderuje w dwóch trzecich rozmiaru wyjścia (wyłączone). Działa od razu: gra ponownie tworzy zasoby renderowania.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Rozmiar renderowania podczas upscalingu DLSS lub FSR, każdy bok jako część wyjścia: jakość 0,667, zbalansowany 0,58, wydajność 0,5, ultra wydajność 0,333, zaokrąglony do najbliższej wielokrotności 16 pikseli. Działa od razu: gra ponownie tworzy zasoby renderowania.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Ostrość powiększonego obrazu: własna FSR przy FSR, NVIDIA Image Scaling przy DLSS, brak przy upscalerze gry. Własna ostrość gry nigdy nie działa z upscalerem. Działa od razu.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Obrazy generowane między klatkami gry: jeden, dwa lub trzy na każdą (2x do 4x; FSR generuje jeden). Wymaga upscalingu DLSS lub FSR. Działa od razu.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Co generuje klatki między klatkami gry: generowanie klatek NVIDIA DLSS lub AMD FSR. Oba działają z każdym upscalerem. Działa od razu.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Sterownik rozpoczyna takt gry każdej klatki tak późno, jak karta może ją obsłużyć, więc to, co robi pad, widać szybciej. Boost utrzymuje kartę na najwyższym zegarze. Karty NVIDIA. Działa od razu.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Tekstury strumieniowane o jeden lub dwa poziomy grubsze niż żąda gra, na każdym dystansie: każdy poziom niżej zabiera około trzy czwarte pamięci najbliższych tekstur na karcie. Dla karty, której pamięć się zapełnia (wiersz VRAM w panelu, F9). Działa od razu.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Czasowe wygładzanie krawędzi gry: 0 wyłącza, powyżej 0 włącza (1 to domyślna wartość gry). Działa od razu: gra ponownie tworzy zasoby renderowania.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Najdłuższe rozmycie, limit długości rozmycia ruchu (domyślna wartość gry to 16). Działa od razu.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Siła rozmycia ruchu, współczynnik długości (domyślna wartość gry to 1). Działa od razu.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Odświeżanie ekranu określa klatkę; ustawia liczbę klatek tylko wtedy, gdy limit klatek wynosi 0. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Jakość cieni słońca. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Jakość globalnego oświetlenia. Działa od razu: gra ponownie tworzy zasoby renderowania.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Numer predefinicji grafiki gry; nie znaleziono jego odbiorcy. Działa od razu.
Quality of the lighting. Takes effect at once. ||| Jakość oświetlenia. Działa od razu.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Jakość lustrzanych odbić. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of particles. Takes effect at once. ||| Jakość cząsteczek. Działa od razu.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Jakość odbić. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Jakość rozpraszania podpowierzchniowego (skóra i podobne). Działa od razu: gra ponownie tworzy zasoby renderowania.
Tessellation level. Takes effect at once. ||| Poziom tesselacji. Działa od razu.
Texture quality; no reader of it was found. Takes effect at once. ||| Jakość tekstur; nie znaleziono jej odbiorcy. Działa od razu.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Jakość efektów objętościowych (mgła, smugi światła). Działa od razu.
Quality of water. Takes effect at once. ||| Jakość wody. Działa od razu.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Jakość światła przez cienkie powierzchnie (liście, tkaniny). Działa od razu.
Quality of the ray-tracing structures. Takes effect at once. ||| Jakość struktur ray tracingu. Działa od razu.
Damage models of vehicles and objects. Takes effect at once. ||| Modele uszkodzeń pojazdów i obiektów. Działa od razu.
Quality of decals. Takes effect at once. ||| Jakość śladów i detali powierzchni (decals). Działa od razu.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Jakość głębokich powierzchni (śnieg, błoto, piasek, który się odkształca). Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Jakość cieni słońca w przestrzeni ekranu. Działa od razu.
Quality of fur. Takes effect at once. ||| Jakość sierści. Działa od razu.
Distance scale of grass detail. Takes effect at once. ||| Skala odległości szczegółów trawy. Działa od razu.
Memory budget of hair on the card. Takes effect at once. ||| Budżet pamięci włosów na karcie. Działa od razu.
Quality of the hair simulation. Takes effect at once. ||| Jakość symulacji włosów. Działa od razu.
Distance scale of object detail. Takes effect at once. ||| Skala odległości szczegółów obiektów. Działa od razu.
Size under which small objects are not drawn. Takes effect at once. ||| Rozmiar, poniżej którego małe obiekty nie są rysowane. Działa od razu.
Quality of texture streaming. Takes effect at once. ||| Jakość strumieniowania tekstur. Działa od razu.
Quality of parallax occlusion mapping. Takes effect at once. ||| Jakość mapowania okluzji paralaksy. Działa od razu.
Ray-traced shadows of the sun. Takes effect at once. ||| Cienie słońca z ray tracingiem. Działa od razu.
Ray-traced shadows of local lights. Takes effect at once. ||| Cienie lokalnych świateł z ray tracingiem. Działa od razu.
Ray-traced shadows of distant lights. Takes effect at once. ||| Cienie odległych świateł z ray tracingiem. Działa od razu.
Ray-traced shadows of moving objects. Takes effect at once. ||| Cienie ruchomych obiektów z ray tracingiem. Działa od razu.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Jakość cieni przezroczystych powierzchni. Działa od razu.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Barwne cienie przezroczystych powierzchni. Działa od razu.
Quality of grass shadows. Takes effect at once. ||| Jakość cieni trawy. Działa od razu.
Long shadows. Takes effect at once. ||| Długie cienie. Działa od razu.
Shadows of particles. Takes effect at once. ||| Cienie cząsteczek. Działa od razu.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Miękkie cienie. Działa od razu: gra ponownie tworzy zasoby renderowania.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Próbki odbicia i okluzji w przestrzeni ekranu. Działa od razu.
Quality of trees. Takes effect at once. ||| Jakość drzew. Działa od razu.
Tessellation of trees. Takes effect at once. ||| Tesselacja drzew. Działa od razu.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Jakość imposterów (płaskich zastępników odległych obiektów). Działa od razu.
Detail bias of vehicles. Takes effect at once. ||| Odchylenie szczegółów pojazdów. Działa od razu.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Jakość oświetlenia efektów objętościowych. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Jakość oświetlenia wody. Działa od razu: gra ponownie tworzy zasoby renderowania.
Width of the water reflection. Takes effect at once. ||| Szerokość odbicia wody. Działa od razu.
Height of the water reflection. Takes effect at once. ||| Wysokość odbicia wody. Działa od razu.
Screen-space reflections on water. Takes effect at once. ||| Odbicia w przestrzeni ekranu na wodzie. Działa od razu.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Jakość symulacji wody. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the water surface wave simulation. Takes effect at once. ||| Jakość symulacji fal na powierzchni wody. Działa od razu.
Tessellation of water. Takes effect at once. ||| Tesselacja wody. Działa od razu.
Quality of the world height-map shadows. Takes effect at once. ||| Jakość cieni mapy wysokości świata. Działa od razu.
Multisampling of the map. Takes effect at once. ||| Multisampling mapy. Działa od razu.
Variable-rate shading. Takes effect at once. ||| Cieniowanie o zmiennej szybkości. Działa od razu.
Quality of the time-of-day effects. Takes effect at once. ||| Jakość efektów pory dnia. Działa od razu.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Odchylenie poziomu tekstur dodane ręcznie (poniżej 0 ostrzej, powyżej 0 bardziej rozmycie). Działa od razu.
Screen effects ||| Efekty ekranu
Vignette ||| Winieta
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Własna winieta obrazu. Wyłączone usuwa ją. Włączone to winieta gry. Wymaga ponownego uruchomienia.
Aim and speed vignette ||| Winieta celowania i prędkości
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Ciemniejsza winieta podczas celowania lub szybkiego ruchu. Wyłączone ją usuwa; pomiar ekspozycji pozostaje wtedy bez zmian. Włączone to winieta gry. Wymaga ponownego uruchomienia.
Dark screen edges ||| Ciemne krawędzie ekranu
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Przyciemnienie u góry, na dole i po bokach. Wyłączone je usuwa. Włączone to efekt gry. Wymaga ponownego uruchomienia.
Screen overlay ||| Nakładka ekranu
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Tekstura pełnoekranowa nałożona na obraz. Wyłączone ją usuwa. Włączone to tekstura gry. Wymaga ponownego uruchomienia.
Lens flare ||| Flara obiektywu
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Flara obiektywu. Wyłączone ją usuwa. Modyfikuje plik wykonywalny 1.0.2.1; inna wersja pozostaje bez zmian. Włączone to efekt gry. Wymaga ponownego uruchomienia.
Depth of field ||| Głębia ostrości
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Rozmycie tego, co jest bliżej lub dalej niż ostrość. Wyłączone je usuwa. Włączone to efekt gry. Wymaga ponownego uruchomienia.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing gry: światło, cienie, odbicia. Wyłączone: zastępuje go szacowanie światła. Oprogramowanie: ray tracing gry, wolniejszy i wymagający więcej pamięci karty. Sprzęt: promienie działają na rdzeniach ray tracingu karty. Funkcja eksperymentalna.
Hardware ||| Sprzęt
Software ||| Oprogramowanie
Installing {0}... ||| Instalowanie {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} zapisano w settings.ini.
Installed for: {0} ||| Zainstalowano dla: {0}
Update available: {0} ||| Dostępna aktualizacja: {0}
Latest version: {0} ||| Najnowsza wersja: {0}
Up to date ({0}). ||| Aktualne ({0}).
Installed: {0}. Update available: {1}. ||| Zainstalowano: {0}. Dostępna aktualizacja: {1}.
Installed: {0} (up to date). ||| Zainstalowano: {0} (aktualne).
Latest release: {0}. Click Install to download it. ||| Najnowsze wydanie: {0}. Kliknij Zainstaluj, aby je pobrać.
Input: {0} ||| Wejście: {0}
Output: {0} ||| Wyjście: {0}
■  Stop Game ||| ■  Zatrzymaj grę
Updated ||| Zaktualizowano
Updated: {0} ||| Zaktualizowano: {0}
1 level down ||| 1 poziom niżej
2 levels down ||| 2 poziomy niżej
boost ||| boost
full ||| pełny
ultra ||| ultra
{0}  (experimental) ||| {0}  (eksperymentalne)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Wyczyszczono. Przyciski tego niestandardowego runnera są wyłączone, dopóki nie ustawisz adresu GitHub.
Saved: {0} ||| Zapisano: {0}
This runner has no console selection. ||| Ten runner nie ma wyboru konsoli.
the latest release has no darner.exe. ||| najnowsze wydanie nie zawiera darner.exe.
the latest release has no {0}. ||| najnowsze wydanie nie zawiera {0}.
the latest release has no {0}. Use the Releases page. ||| najnowsze wydanie nie zawiera {0}. Użyj strony wydań.
Foxhound.exe was not found in the zip. ||| Nie znaleziono Foxhound.exe w archiwum zip.
Installed in {0} ||| Zainstalowano w {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Zainstalowana wersja jest nieznana. Najnowsze wydanie: {0}. Kliknij Zainstaluj, aby je pobrać.
Add variable ||| Dodaj zmienną
No GitHub URL set yet. Set it in Custom Runners above. ||| Nie ustawiono jeszcze adresu GitHub. Ustaw go w sekcji Niestandardowe runnery powyżej.
Exe runs ||| Exe działa
First frame ||| Pierwsza klatka
Main menu ||| Menu główne
In the world ||| W świecie
Playable ||| Grywalne
Complete ||| Ukończone
Groundwork ||| Podstawy
RT on ||| RT włączone
RT off ||| RT wyłączone
{n0} testers · {n1} with evidence ||| {n0} testerów · {n1} z dowodami
All files ||| Wszystkie pliki
1080p class: Series S (lightest) ||| Klasa 1080p: Series S (najlżejsza)
1440p: Series X (tested) ||| 1440p: Series X (testowany)
4K: Series X profile ||| 4K: profil Series X
Fullscreen (borderless) ||| Pełny ekran (bez ramki)
Borderless window ||| Okno bez ramki
Window with a title bar ||| Okno z paskiem tytułu
30 fps (the title's own) ||| 30 fps (własny gry)
60 fps (experimental) ||| 60 fps (eksperymentalne)
Detail on demand ||| Szczegóły na żądanie
All detail loaded ||| Wszystkie szczegóły załadowane
Normal ||| Normalny
Above normal ||| Powyżej normy
Profile 1 ||| Profil 1
Profile 2 ||| Profil 2
Profile 3 ||| Profil 3
Profile 4 ||| Profil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Rozmiar renderowania gry jako część rozmiaru wyjściowego; gdy DLSS lub FSR skalują obraz, zamiast tego używany jest jego rozmiar. Działa od razu: gra ponownie tworzy zasoby renderowania.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Jakość cieni lokalnych świateł. Działa od razu: gra ponownie tworzy zasoby renderowania.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Pozwala grze wykonywać pracę w jej asynchronicznej kolejce obliczeń. Działa od razu.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Rozdzielczość tekstur dekoracji jako przesunięcie w dół o potęgę dwójki. Działa od razu: gra ponownie tworzy zasoby renderowania.
Texture detail distance scale, all textures. Takes effect at once. ||| Skala odległości szczegółów tekstur, wszystkie tekstury. Działa od razu.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Skala odległości szczegółów tekstur, materiały o wysokich szczegółach. Działa od razu.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Skala odległości szczegółów tekstur, materiały o średnich szczegółach. Działa od razu.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Skala odległości szczegółów tekstur, materiały o niskich szczegółach. Działa od razu.
Texture detail distance scale, buildings. Takes effect at once. ||| Skala odległości szczegółów tekstur, budynki. Działa od razu.
Texture detail distance scale, objects. Takes effect at once. ||| Skala odległości szczegółów tekstur, obiekty. Działa od razu.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele o wysokich szczegółach. Działa od razu.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele o wysokich szczegółach bez rodzica. Działa od razu.
Texture detail distance scale, distant models. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele odległe. Działa od razu.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 1. Działa od razu.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 2. Działa od razu.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 3. Działa od razu.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Skala odległości szczegółów tekstur, modele dalekie, poziom 4. Działa od razu.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Ulepszenia szczegółowości tekstur, jakie streamer wykonuje najwyżej na klatkę. Działa od razu.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Rozdzielczość flar obiektywu jako podział ekranu przez potęgę dwójki. Działa od razu.
Highest texture quality of people. Takes effect at once. ||| Najwyższa jakość tekstur postaci. Działa od razu.
Highest texture quality of people's props. Takes effect at once. ||| Najwyższa jakość tekstur rekwizytów postaci. Działa od razu.
Lets the title use its transfer queues. Takes effect at once. ||| Pozwala grze korzystać z jej kolejek transferu. Działa od razu.
Highest texture quality of vehicles. Takes effect at once. ||| Najwyższa jakość tekstur pojazdów. Działa od razu.
Vehicles in high detail at once. Takes effect at once. ||| Pojazdy w wysokich szczegółach jednocześnie. Działa od razu.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching efektów objętościowych w nieograniczonej rozdzielczości. Działa od razu: gra ponownie tworzy zasoby renderowania.
Highest texture quality of weapons. Takes effect at once. ||| Najwyższa jakość tekstur broni. Działa od razu.
  by ReTerryDavis ||| autor: ReTerryDavis
  by readmet3xt-lab ||| autor: readmet3xt-lab
  by recklessfish ||| autor: recklessfish
Top 10 of The race, from  ||| Top 10 z The race, z
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Rozmycie ruchu gry. Działa od razu: gra ponownie tworzy zasoby renderowania.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma obrazu: 2,4 przy domyślnej wartości gry 15 (gamma x 0,0533 + 1,6). Działa od razu.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Liczba klatek, którą gra utrzymuje obok limitu; nie znaleziono jej odbiorcy. Działa od razu.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Druga siła wyostrzania z części zaawansowanej; nie znaleziono jej odbiorcy. Działa od razu.
Installed in {0} (release {1}) ||| Zainstalowano w {0} (wersja {1})
Only Install "Update" if you have a full build! ||| Instaluj "Update" tylko wtedy, gdy masz pełną wersję!
Export/Import Save ||| Eksportuj/Importuj zapis
Export Save ||| Eksportuj zapis
Import Save ||| Importuj zapis
Choose the runner whose save you want to export. ||| Wybierz runnera, którego zapis chcesz wyeksportować.
No installed runner has a saves folder yet. ||| Żaden zainstalowany runner nie ma jeszcze folderu zapisów.
Exported {0}. ||| Wyeksportowano {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Nie wybieraj podfolderu ani folderu nadrzędnego folderu zapisów. Musisz wybrać sam folder zapisów.
Name this save ||| Nazwij ten zapis
Give the save a name: ||| Podaj nazwę zapisu:
A save with this name already exists. ||| Zapis o tej nazwie już istnieje.
Imported {0}. ||| Zaimportowano {0}.
Export failed: {0} ||| Eksport nie powiódł się: {0}
Import failed: {0} ||| Import nie powiódł się: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Folder musi nazywać się „saves”. Wybierz sam folder zapisów.
The name contains characters that are not allowed in a file name. ||| Nazwa zawiera znaki niedozwolone w nazwie pliku.
Choose folder ||| Wybierz folder
MFG Unlocker for Nvidia ||| MFG Unlocker dla Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Odblokowuje Multi Frame Generation dla kart Nvidia. NIE działa na kartach AMD!
Install MFG Unlocker into: ||| Zainstaluj MFG Unlocker w:
Could not read the MFG Unlocker release page: {0} ||| Nie udało się odczytać strony wydań MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| Najnowsze wydanie nie ma pliku zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Nie udało się odczytać wydań MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Nie znaleziono wydania MFG Unlocker z plikiem zip.
Choose an MFG Unlocker version to download: ||| Wybierz wersję MFG Unlocker do pobrania:
Install an older MFG Unlocker ||| Zainstaluj starszą wersję MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Usunąć MFGUnlocker.dll z: {0}? Inne mody nie zostaną zmienione.
Could not install MFG Unlocker: {0} ||| Nie udało się zainstalować MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| Plik zip nie zawiera MFGUnlocker.dll.
(newest) ||| (najnowsza)
Select Version (+ Pre-Release) ||| Wybierz build (wszystkie)
Stable Last ||| Najnowsza stabilna
Controller Navigation: ON ||| Nawigacja kontrolerem: ON
Controller Navigation: OFF ||| Nawigacja kontrolerem: OFF
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Poruszaj się po launcherze kontrolerem Xbox (XInput): krzyżak lub lewy drążek, A aby wybrać, B aby wrócić, LB/RB aby zmienić stronę. Wstrzymane podczas gry. Kontrolery PlayStation działają przez Steam Input lub DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Usuń wybrany zapis lokalny. Zapisów z GitHub nie można usunąć.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Można usuwać tylko zapisy lokalne. Zapisy z GitHub nie są zmieniane.
Delete this local save? This cannot be undone. ||| Usunąć ten zapis lokalny? Tej operacji nie można cofnąć.
Could not delete the save: {0} ||| Nie udało się usunąć zapisu: {0}
Deleted {0}. ||| Usunięto {0}.
Quit ||| Zakończ
Quit Americas Launcher? ||| Zamknąć Americas Launcher?
Game ||| Gra
Runners & Storage ||| Runnery i pamięć
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Sprawdź plik folders.txt, dokończ przenoszenie folderu w Darner i odśwież widok.
Check the Vodka data folder in Launch Options before managing saves. ||| Przed zarządzaniem zapisami sprawdź folder danych Vodki w opcjach uruchamiania.
Limit startup update checks to once every 10 hours ||| Przy starcie sprawdzaj aktualizacje najwyżej raz na 10 godzin
Uninstall Darner… ||| Odinstaluj Darner…
Uninstall ReVIctory… ||| Odinstaluj ReVIctory…
Saves, data and mods are kept by default. ||| Domyślnie zapisy gry, dane i mody zostaną zachowane.
Delete only {0}? Other files are kept. ||| Usunąć tylko {0}? Inne pliki zostaną zachowane.
Remove {0} and its local files? The game folder is kept. ||| Usunąć {0} i jego pliki lokalne? Folder gry zostanie zachowany.
Clear this box to also delete saves, data and mods. ||| Odznacz to pole, aby usunąć także zapisy gry, dane i mody.
Keep saves, data and mods ||| Zachowaj zapisy gry, dane i mody
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Usunąć tylko bin\larp.exe? Pozostałe pliki w tym folderze niestandardowym zostaną zachowane.
Launcher updates ||| Aktualizacje launchera
Yes ||| Tak
No ||| Nie
Folders ||| Foldery
soon ||| wkrótce
Update Available ||| Dostępna aktualizacja
Launcher Language ||| Język launchera
Show Runners Name: ON ||| Pokaż nazwę runnera: ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Pokazuje nazwę runnera w Discordzie podczas gry. Wyłącz, aby pokazywać tylko GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / wspólny cache dla CNF
Pipeline / shared cache for Original CNF ||| Pipeline / wspólny cache dla Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / wspólny cache dla Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / wspólny cache dla Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Pokazuj status Americas Launcher w Discordzie, gdy launcher jest otwarty.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Pokazuj nazwę aktywnej wersji w Discordzie podczas gry. Wyłącz, aby pokazywać tylko GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Jeśli Zabezpieczenia Windows wyświetlą ostrzeżenie dotyczące Original CNF, pozostaw plik zablokowany. Sprawdź źródło pobrania i przed uruchomieniem poproś opiekunów runnera o weryfikację ostrzeżenia.
Mods for CNF may not work yet. This has not been tested. ||| Mody do CNF mogą jeszcze nie działać. Nie zostało to przetestowane.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. ID tytułu jest na każdym komputerze inne, więc launcher wyszukuje je za Ciebie. Folderu nie można tu zmienić.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID\saves, a potem kliknij Odśwież.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\TITLE_ID, a potem ponownie otwórz tę stronę.
Play Series S ||| Graj Series S
Play Series X ||| Graj Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Tutaj są adresy GitHub runnerów. Kliknij runner, aby otworzyć jego stronę w przeglądarce.
Which runner's saves do you want to bring back? ||| Zapisy którego runnera chcesz przywrócić?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Nie ma jeszcze kopii saves.old do przywrócenia. Kopia powstaje za pierwszym razem, gdy klikniesz Zainstaluj.
Restore the original saves for {0}? ||| Przywrócić pierwotne zapisy gry dla {0}?
The oldest backup is from {0}. ||| Najstarsza kopia zapasowa pochodzi z {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Bieżące zapisy zostaną przeniesione do folderu saves.replaced i zastąpią znajdującą się tam wcześniejszą kopię, jeśli istnieje.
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
Different build ||| Inna kompilacja
Installed build: {0}. Use Install to switch to {1}. ||| Zainstalowana kompilacja: {0}. Kliknij Zainstaluj, aby zmienić ją na {1}.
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
No darner.exe is in that folder yet. Click Install to download it there. ||| W tym folderze nie ma jeszcze darner.exe. Kliknij Zainstaluj, aby go tam pobrać.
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
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Tylko przy pierwszym uruchomieniu: CNF kompiluje shadery — może to potrwać kilkadziesiąt minut (zgłaszane ok. 30–40 min na karcie 16 GB); ładowanie trwa długo, nie zamykaj okna. Jeśli po kompilacji ekran pozostanie szary lub bezczynny, naciśnij raz Enter w oknie gry.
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
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instaluje worldsmith.dll w wybranych runnerach: Darner, VIctory Based Runners, Vodka, Community CNF-Larp i Larp-AMD. Original CNF nie jest uwzględniony.
Choose a World Smith Trainer VI version to download: ||| Wybierz wersję World Smith Trainer VI do pobrania:
Install an older World Smith Trainer VI ||| Zainstaluj starszą wersję World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Nie udało się odczytać wydań World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Nie znaleziono wydania World Smith Trainer VI z plikiem worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Folder zapisów oryginalnego CNF
Larpcity (Community) save folder ||| Folder zapisów CNF-Larp od społeczności
Phone photos ||| Zdjęcia z telefonu
Export PNG ||| Eksportuj PNG
No phone photos found. Choose the game's storage folder. ||| Nie znaleziono zdjęć. Wybierz folder storage gry.
Cannot read this folder. Choose the game's storage folder. ||| Nie można odczytać folderu. Wybierz folder storage gry.
Cannot read this photo. Try another file or refresh. ||| Nie można odczytać zdjęcia. Wybierz inny plik lub odśwież listę.
Could not export. Choose a new PNG file name. ||| Eksport nie powiódł się. Wybierz nową nazwę pliku PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Gra może pomijać pliki w drugim folderze saves. Przed wprowadzeniem zmian zrób kopię zapasową obu folderów.
Gimzzy save folder ||| Folder zapisów Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom Gimzzy raz, aby utworzyć folder data\TITLE_ID\saves, a potem kliknij Odśwież.
Achievements ||| Osiągnięcia
Only IDs and progress recorded on this PC are available. ||| Dostępne są tylko identyfikatory i postępy zapisane na tym komputerze.
Recorded {0} · Completed {1} ||| Zapisano {0} · Ukończono {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Brak lokalnych postępów. LarpCity w wersji 1.3.1 i wcześniejszych nie zapisuje osiągnięć.
Some records could not be read. Check the data folder and refresh. ||| Nie udało się odczytać niektórych wpisów. Sprawdź folder danych i odśwież listę.
Choose data folder ||| Wybierz folder danych
Larp-AMD save folder ||| Folder zapisów Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp-Community: data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowane automatycznie w folderze CNF-Larp-AMD: data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Folderu nie można tutaj zmienić.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie zip z git.gtahub.st/github/iceboerg00--larp-amd, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
Original CNF ||| Oryginalny CNF
original CNF build ||| oryginalna wersja CNF
Community CNF-Larp ||| CNF-Larp od społeczności
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp społecznościowy dla GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install pobiera wydanie nvidia-FULL lub amd-FULL z github.com/larpcity/larp, a następnie uruchamia configure.cmd w logu poniżej. Play uruchamia series-s.cmd lub series-x.cmd.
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
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Choose the Game Folder and the Game Executable in Settings first. ||| Najpierw wybierz folder gry oraz plik wykonywalny gry w Ustawieniach.
Please select the required information from the log. ||| Wybierz wymagane informacje w logu poniżej.
Setup completed. ||| Konfiguracja zakończona.
Wait until the CNF runner has finished, then delete it. ||| Poczekaj, aż runner CNF się zakończy, a potem go usuń.
Delete {0}? Its whole folder is removed, including everything saved in it. ||| Usunąć {0}? Cały jego folder zostanie usunięty wraz ze wszystkim, co w nim zapisano.
Failed to delete the {0} cache: {1} ||| Nie udało się usunąć pamięci podręcznej {0}: {1}
Could not rename the folder to CNF-Larp: {0} ||| Nie udało się zmienić nazwy folderu na CNF-Larp: {0}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| W {0} istnieje już folder o nazwie CNF-Larp. Najpierw zmień jego nazwę lub go przenieś.
A folder named {0} already exists in {1}. Pick another place. ||| W {1} istnieje już folder o nazwie {0}. Wybierz inne miejsce.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| Skopiowano CNF-Larp do {0} i CNF korzysta teraz z tego folderu. {1}
  by ReTerryDavis |||   przez ReTerryDavis
  by TrustNo1-Coder |||   przez TrustNo1-Coder
  by readmet3xt-lab |||   przez readmet3xt-lab
  by recklessfish |||   przez recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Dodaj folder lokalny
CNF-Larp was copied to  ||| CNF-Larp został skopiowany do 
Change Console ||| Zmień konsolę
Check for Updates ||| Sprawdź aktualizacje
Cool Start failed:  ||| Nie udało się Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start usunie wszystkie zainstalowane runnery (Victory / XCL), pamięć podręczną potoków i shaderów oraz zresetuje lokalne pliki Americas Launcher.\n\nCzy na pewno chcesz zacząć od nowa?
Could not check the release page:  ||| Nie można sprawdzić strony wydań: 
Could not delete darner.exe:  ||| Nie można usunąć darner.exe: 
Could not delete everything about ReVIctory:  ||| Nie można usunąć wszystkiego o ReVIctory: 
Could not delete everything about darner:  ||| Nie można usunąć wszystkiego o darner: 
Could not delete everything:  ||| Nie można usunąć wszystkiego: 
Could not delete victory.exe:  ||| Nie można usunąć victory.exe: 
Could not install World Smith Trainer VI:  ||| Nie można zainstalować World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Nie można wczytać pozostałych wydań ze strony wydań: 
Could not make the saves.old backup:  ||| Nie można utworzyć kopii zapasowej saves.old: 
Could not move CNF-Larp:  ||| Nie można przenieść CNF-Larp: 
Could not move everything:  ||| Nie można przenieść wszystkiego: 
Could not move the file:  ||| Nie można przenieść pliku: 
Could not open browser:  ||| Nie można otworzyć przeglądarki: 
Could not open the file:  ||| Nie można otworzyć pliku: 
Could not open the folder:  ||| Nie można otworzyć folderu: 
Could not read the World Smith Trainer VI release page:  ||| Nie można odczytać strony wydań World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Nie można odczytać wydań World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Nie można zmienić nazwy folderu na CNF-Larp: 
Could not start darner.exe:  ||| Nie można uruchomić darner.exe: 
Data is fetched live from  ||| Dane są pobierane na żywo z 
Delete everything in the mods folder of  ||| Usuń wszystko w folderze mods z 
Delete worldsmith.dll from:  ||| Usuń worldsmith.dll z: 
Export a save from this PC into a local zip, or import one back. ||| Wyeksportuj zapis z tego komputera do lokalnego pliku zip lub zaimportuj zapis z powrotem.
Export/Import ▾ ||| Eksport/Import ▾
FRAME GENERATION ||| GENEROWANIE KLATEK
FRAME RATE ||| CZĘSTOTLIWOŚĆ KLATEK
Failed to delete Darner cache:  ||| Nie udało się usunąć pamięci podręcznej Darner: 
Failed to delete pipeline cache:  ||| Nie udało się usunąć pamięci podręcznej potoków: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie w folderze CNF-Larp: data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie w folderze CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie w folderze CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znajdowany automatycznie: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tutaj zmienić.
GAME EXE (game_scarlett_master.exe) ||| PLIK EXE GRY (game_scarlett_master.exe)
Install failed:  ||| Instalacja nie powiodła się: 
Launch Options ||| Opcje uruchamiania
Move folder ||| Przenieś folder
Shared saves ||| Wspólne zapisy
Share progress across runners and keep each runner’s original saves. ||| Udostępniaj postępy między runnerami, zachowując oryginalne zapisy każdego z nich.
Sharing with {0} ||| Udostępniono runnerom {0}
Shared progress is kept. Turn on to resume or change runners. ||| Wspólne postępy zostają zachowane. Włącz udostępnianie, aby wznowić grę lub zmienić runnery.
Shared save folder ||| Folder wspólnych zapisów
View saves ||| Pokaż zapisy
Choose runners ||| Wybierz runnery
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Wybierz co najmniej dwa runnery dla tej samej gry. Wszystkie zapisy z początkowego runnera zostaną skopiowane.
Use compatible save versions. The launcher does not merge or convert saves. ||| Używaj zgodnych wersji zapisów. Launcher nie łączy ani nie konwertuje zapisów.
Start here ||| Zacznij tutaj
Turn on ||| Włącz
Resume shared saves ||| Wznów grę ze wspólnymi zapisami
Choose at least two runners. Progress made while sharing was off stays separate. ||| Wybierz co najmniej dwa runnery. Postępy osiągnięte przy wyłączonym udostępnianiu pozostaną oddzielne.
Resume ||| Wznów
No readable saves ||| Brak czytelnych zapisów
Different game title. ||| Inna gra.
Start two runners for the same game and save in at least one of them. ||| Uruchom dwa runnery dla tej samej gry i zapisz grę w co najmniej jednym z nich.
Last saved by {0} ||| Ostatnio zapisano w {0}
Unknown runner ||| Nieznany runner
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Przywrócić oryginalne zapisy każdego runnera? Wspólne postępy pozostaną w tym folderze.
Could not read shared saves. Check the folder and refresh. ||| Nie udało się odczytać wspólnych zapisów. Sprawdź folder i odśwież widok.
Finish the interrupted move or restore before playing. ||| Przed rozpoczęciem gry dokończ przerwane przenoszenie lub przywracanie.
Turn off sharing to finish restoring the original saves. ||| Wyłącz udostępnianie, aby dokończyć przywracanie oryginalnych zapisów.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| System Windows nie mógł zmienić folderu zapisów dla {0}. Zamknij karty Eksploratora plików i aplikacje korzystające z folderów zapisów lub ich podfolderów, a następnie spróbuj ponownie.
Close the game and wait for save or folder operations to finish first. ||| Zamknij grę i poczekaj na zakończenie operacji na zapisach lub folderach.
The selected runner folder or its shared link changed. ||| Folder wybranego runnera lub jego łącze do wspólnych zapisów uległy zmianie.
A saved original already exists. ||| Kopia oryginalnych zapisów już istnieje.
Shared save backups ||| Kopie zapasowe wspólnych zapisów
Move back to the default folder ||| Przenieś z powrotem do folderu domyślnego
Move shared saves to this folder? ||| Przenieść wspólne zapisy do tego folderu?
Private saves and backup history will stay where they are. ||| Prywatne zapisy i historia kopii zapasowych pozostaną na miejscu.
Restore the shared backup from {0}? ||| Przywrócić wspólną kopię zapasową z {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Wspólny postęp zostanie zastąpiony we wszystkich dołączonych runnerach. Launcher najpierw sprawdzi kopię zapasową. Prywatne zapisy pozostaną bez zmian.
Shared saves and the best independent save each get {0} backup slots. ||| Wspólne zapisy i najlepszy niezależny zapis mają po {0} miejsc na kopie zapasowe.
New ||| Nowy
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Jeszcze nie znaleziono. Uruchom CNF raz, aby utworzyć folder data\\TITLE_ID\\saves, a następnie naciśnij Odśwież.
Open this runner's GitHub page in your browser. ||| Otwórz stronę GitHub tego runnera w przeglądarce.
Re-Save brings back the saves from before Install for:  ||| Re-Save przywraca zapisy sprzed instalacji dla: 
Re-Save failed:  ||| Re-Save nie powiodło się: 
Some files could not be deleted:\n ||| Nie udało się usunąć niektórych plików:\n
Start  ||| Start 
Streamline folder (bin\\x64) ||| Folder Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Wybrana tutaj wersja konsoli zostanie zapisana, a kolejne uruchomienia będą bezpośrednio uruchamiać wybraną konsolę. Tę opcję możesz później zmienić w ustawieniach w prawym górnym rogu Quick Play.
The folder must be named \ ||| Folder musi nosić nazwę \
This deletes darner.exe and the whole folder  ||| To usuwa darner.exe i cały folder 
This deletes victory.exe and the whole folder  ||| To usuwa victory.exe i cały folder 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Ten folder nie wygląda na CNF-Larp. Wybierz folder zawierający bin\\larp.exe, series-s.cmd lub series-x.cmd.
Top 10 of The race, from  ||| Top 10 wyścigu z 
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Twój bieżący zapis został zachowany w folderze kopii zapasowej o nazwie saves.old, obok folderu saves, dla: 
Your own extra arguments and environment variables for each runner. ||| Twoje własne dodatkowe argumenty i zmienne środowiskowe dla każdego runnera.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe należy pobrać do folderu, w którym znajdują się pliki gry i exe gry 
Adding OptiScaler will be available from the mod list. ||| Dodawanie OptiScaler będzie dostępne z listy modów.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Łatwiejsza konfiguracja: zostanie dodany przewodnik dla początkujących, aby nowi użytkownicy szybciej zaczęli.
•  Larp-AMD in CNF ||| •  Larp-AMD w CNF
•  Larpcity in CNF ||| •  Larpcity w CNF
•  Original CNF in CNF ||| •  Oryginalny CNF w CNF
Quick Play will be more useful and better looking. ||| Quick Play będzie bardziej przydatny i ładniejszy.
The Mods section will be improved and its mod list expanded. ||| Sekcja Mody zostanie ulepszona, a lista modów rozszerzona.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Zostaną dodane runnery Vodka, Larp-dilih i Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Chcesz nowy język w launcherze? Wyślij prośbę przez link Pytania i prośby w lewym dolnym rogu.
Add Custom Runner ||| Dodaj własny runner
Add to favourites ||| Dodaj do ulubionych
Remove from favourites ||| Usuń z ulubionych
Remove this custom runner? ||| Usunąć ten własny runner?
Open page ||| Otwórz stronę
Installed ||| Zainstalowano
Has its own page: Launch > {0} ||| Ma własną stronę: Uruchamianie > {0}
Settings on its own page ||| Ustawienia na własnej stronie
Open its page: settings, updates and the log. ||| Otwiera jego stronę: ustawienia, aktualizacje i dziennik.
Game Settings ||| Ustawienia gry
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Wybrana tutaj wersja konsoli zostanie zapisana, a kolejne uruchomienia będą bezpośrednio uruchamiać wybraną konsolę. Tę opcję możesz później zmienić w ustawieniach w prawym górnym rogu Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Otwiera stronę GitHub Vodki w przeglądarce.
Select Version ||| Wybierz wersję
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Wybierz dowolne wydanie z GitHuba, także wersje wstępne. Jego commit zostanie pobrany i zbudowany.
Checks whether a newer release or commit is available. ||| Sprawdza, czy jest nowsze wydanie lub commit.
New source is downloaded. Build it to get vodka.exe. ||| Pobrano nowy kod źródłowy. Zbuduj go, aby otrzymać vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Tylko przy pierwszym uruchomieniu: Vodka kompiluje shadery — może to potrwać kilkadziesiąt minut (około 30–40 min na karcie 16 GB); wczytywanie jest wolne, nie zamykaj gry. Jeśli po kompilacji ekran pozostaje szary lub bezczynny, naciśnij raz Enter w oknie gry.
Larpcity in Larp Based ||| Larpcity w Larp Based
Original CNF in Larp Based ||| Oryginalny CNF w Larp Based
Larp-AMD in Larp Based ||| Larp-AMD w Larp Based
Built from source (Stable or Select Version) ||| Zbudowany ze źródeł (stabilna lub wybrana wersja)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - runner Larp-CNF oparty na Larp
Vodka Mods Folder ||| Folder modów Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Folder modów w folderze Vodka (domyślnie %LOCALAPPDATA%\larp\mods). Vodka wczytuje przy następnym uruchomieniu każdy plik .dll i .asi z tego folderu. Wczytuje też mody z folderu mods obok vodka.exe, który nie jest tu pokazany. Folderu nie można tu zmienić.
Gimzzy Mods Folder ||| Folder modów Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Folder modów w folderze Gimzzy. Launcher go nie tworzy. Folderu nie można tu zmienić.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy nie wczytuje jeszcze modów. Pliki w tym folderze nic nie zmieniają.
Pipeline / shared cache for Vodka ||| Pipeline / wspólna pamięć podręczna dla Vodka
Interface size ||| Rozmiar interfejsu
# Play time
Play time ||| Czas gry
No play time yet. It is counted from Play until the game closes. ||| Brak czasu gry. Jest liczony od Graj do zamknięcia gry.
{n0} h {n1} min ||| {n0} godz. {n1} min
{n0} h ||| {n0} godz.
{n0} min ||| {n0} min
less than a minute ||| mniej niż minuta
Played: {0} ||| Grano: {0}
In all: {0} ||| Łącznie: {0}
Running now ||| Uruchomiony teraz
Last played {0} ||| Ostatnio grano {0}
Played {0} this time, {1} in all. ||| Tym razem grano {0}, łącznie {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Szybka gra nie jest jeszcze skonfigurowana. Najpierw skonfiguruj ją na stronie głównej.
{0} is not installed. Install it on the Larp Based page first. ||| {0} nie jest zainstalowany. Najpierw zainstaluj go na stronie Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} nie jest zainstalowany. Najpierw zainstaluj go w launcherze.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Nie ma runnera o nazwie '{0}'. Użyj cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay lub id runnera (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Dołącz do naszego Discorda, aby uzyskać pomoc
# Portwatch Mods
Browse Portwatch mods ||| Przeglądaj mody Portwatch
Portwatch Mods ||| Mody Portwatch
Search mods or creators ||| Szukaj modów lub twórców
All categories ||| Wszystkie kategorie
Most liked ||| Najpopularniejsze
Newest ||| Najnowsze
Mod menus ||| Menu modów
Script hooks ||| Hooki skryptów
Graphics ||| Grafika
Fun ||| Zabawa
Multiplayer ||| Tryb wieloosobowy
Launchers ||| Launchery
Other ||| Inne
Choose a runner ||| Wybierz runner
No eligible runners ||| Brak zgodnych runnerów
Only reported working ||| Tylko działające według użytkowników
Creator’s page ↗ ||| Strona twórcy ↗
Compatibility ||| Zgodność
Positive reports / total reports ||| Pozytywne zgłoszenia / wszystkie zgłoszenia
No compatibility reports yet. ||| Brak zgłoszeń dotyczących zgodności.
Reported working ||| Działa według użytkowników
No reports for this runner. Check compatibility with the creator. ||| Brak zgłoszeń dla tego runnera. Zapytaj twórcę o zgodność.
Compatibility is uncertain. Check the creator’s instructions. ||| Zgodność niepewna. Sprawdź instrukcje twórcy.
Choose a runner in the built-in installer. ||| Wybierz runner we wbudowanym instalatorze.
Follow the creator’s setup instructions for this project. ||| Postępuj zgodnie z instrukcjami twórcy projektu.
Install a supported runner, then refresh. ||| Zainstaluj obsługiwany runner i odśwież listę.
Choose a runner to review the install. ||| Wybierz runner, aby sprawdzić instalację.
Open installer ||| Otwórz instalator
Review install ||| Sprawdź instalację
View project ||| Zobacz projekt
Review installation ||| Sprawdź instalację
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instaluj tylko mody od zaufanych twórców. Mody mogą wykonywać kod podczas uruchamiania runnera.
Files to add ||| Pliki do dodania
Existing files will not be replaced. ||| Istniejące pliki nie zostaną zastąpione.
VIctory runners share their mods folder. ||| Runnery VIctory mają wspólny folder modów.
No matching mods. Try a different search or filter. ||| Nie znaleziono modów. Zmień zapytanie lub filtr.
See the creator’s page for details. ||| Szczegóły znajdziesz na stronie twórcy.
Loading Portwatch mods… ||| Wczytywanie modów Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Bieżące zgłoszenia są niedostępne. Wyświetlono katalog opublikowany przez Portwatch.
Could not load the Portwatch catalog. ||| Nie udało się wczytać katalogu Portwatch.
Checking the latest release… ||| Sprawdzanie najnowszego wydania…
Choose the release file for your runner. ||| Wybierz plik wydania dla swojego runnera.
Downloading and checking files… ||| Pobieranie i sprawdzanie plików…
Installing… ||| Instalowanie…
Cancelled. ||| Anulowano.
The request timed out. Try again. ||| Przekroczono limit czasu. Spróbuj ponownie.
No published release was found. Open the creator’s page. ||| Nie znaleziono wydania. Otwórz stronę twórcy.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Nie znaleziono obsługiwanego pliku z sumą SHA-256. Otwórz stronę twórcy.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Ten pakiet wymaga specjalnej konfiguracji. Sprawdź instrukcje instalacji na stronie twórcy.
The runner changed or is busy. Check the selection and try again. ||| Runner się zmienił lub jest zajęty. Sprawdź wybór i spróbuj ponownie.
This file already exists. No existing files will be replaced. ||| Ten plik już istnieje. Żaden istniejący plik nie zostanie zastąpiony.
Install VISE with the required plugins in this runner first. ||| Najpierw zainstaluj VISE z wymaganymi wtyczkami w tym runnerze.
This package needs ViceHook in the runner’s mods folder. ||| Ten pakiet wymaga ViceHook w folderze modów runnera.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Ten plik ASI wymaga jednego rozpoznanego loadera. Sprawdź instrukcje twórcy dotyczące VISE lub ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| Suma SHA-256 różni się od podanej w GitHub. Nie zainstalowano żadnych plików.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub ogranicza liczbę żądań. Spróbuj później lub otwórz stronę twórcy.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Runner nie ma osobnego folderu modów. Sprawdź ustawienia lub instrukcje twórcy.
Wait for the current operation or game to finish. ||| Poczekaj na zakończenie operacji lub gry.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Dodaje jeden skrót do Steam, który otwiera launcher. Steam musi być zamknięty podczas dodawania.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Dodaje własną stację do koła radiowego: lokalną muzykę, YouTube, Plex lub Spotify. Zainstaluj uruchamia instalator autora dla każdego wybranego runnera (VISE jest także instalowany, jeśli go brakuje). Usuń zachowuje Twoją muzykę i ustawienia. VISE jest także usuwany, gdy nie używa go żaden inny mod.
Allow Co-Op ||| Zezwól na Co-Op
Before you start the game, press Runtime and download the required files. ||| Przed uruchomieniem gry naciśnij Runtime i pobierz wymagane pliki.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Brakuje Direct3D Agility SDK. Pobierz go w Runtime, aby włączyć Graj.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Pobierz gotową wersję z wydań GitHub repozytorium. Nic nie jest budowane.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Pobierz pliki runtime (DLSS, Streamline, FSR, ...) obok vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Pobierz pliki runtime, z których korzysta MiniXS, do jego folderu.
Downloads the newest release and runs its installer. ||| Pobiera najnowsze wydanie i uruchamia jego instalator.
Downloads the newest stable MiniXS.exe. ||| Pobiera najnowszy stabilny MiniXS.exe.
Drop a runner folder to use it ||| Przeciągnij folder runnera, aby go użyć
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| W przypadku Darner włącz mody, gdy instalator o to zapyta. Możesz też zmienić Wczytuj mody w Ustawienia gry → Inne ustawienia → Narzędzia. Uruchom grę ponownie, a następnie naciśnij F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Znaleziono automatycznie: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Identyfikator tytułu jest inny na każdym komputerze, dlatego launcher wyszukuje go za Ciebie. Tego folderu nie można tu zmienić.
Game settings: to change the game's settings, press F10 in the game. ||| Ustawienia gry: aby zmienić ustawienia gry, naciśnij F10 w grze.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod rozgrywki dla VIctory, darner i runnerów larp. Instalator pyta, dla którego runnera jest przeznaczony.
Install Stable ||| Zainstaluj stabilną
Install latest release ||| Zainstaluj najnowsze wydanie
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Sterowanie klawiaturą i myszą dla Vodka, za pomocą instalatora wydania. Zainstaluj pobiera najnowsze wydanie i je sprawdza.
More runners will be added in the future. ||| W przyszłości zostaną dodane kolejne runnery.
Music folder ||| Folder muzyki
New Mods ||| Nowe mody
Nothing is copied, moved or downloaded. ||| Nic nie jest kopiowane, przenoszone ani pobierane.
Open the LarpCity error guide ||| Otwórz przewodnik po błędach LarpCity
Pick any release, pre-releases included. ||| Wybierz dowolne wydanie, także wersje przedpremierowe.
Remove truekeys from Vodka ||| Usuń truekeys z Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam wyświetla tę nazwę dla skrótu Americas Launcher. Po zmianie kliknij ponownie Dodaj swój runner do Steam.
The commit of the latest GitHub release (recommended). ||| Commit najnowszego wydania GitHub (zalecane).
The newest release with a Windows zip or exe. ||| Najnowsze wydanie z plikiem zip lub exe dla Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Powiadomienia o odblokowaniach, lista postępów i lista kontrolna 100%. Instaluje Achievements.dll w wybranych runnerach: Vodka, Community CNF-Larp, Larp-AMD i MiniXS. Naciśnij F11 w grze, aby zobaczyć listę.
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
original ||| oryginalny
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Zmiany są zapisywane od razu. Gra odczytuje większość z nich podczas działania.
Choose a SumoNoir Achievements version to download: ||| Wybierz wersję SumoNoir Achievements do pobrania:
Choose a Vise Mod + Custom Radio version to download: ||| Wybierz wersję Vise Mod + Custom Radio do pobrania:
Choose the folder that has {0} ||| Wybierz folder, który zawiera {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Wybierz folder nadrzędny dla folderu danych, pamięci podręcznej lub modów Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Najpierw zamknij Steam, a potem spróbuj ponownie. Steam nadpisuje swój plik skrótu podczas działania, więc zmiana zostałaby utracona.
Close the game first, then install or remove truekeys. ||| Najpierw zamknij grę, a potem zainstaluj lub usuń truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Najpierw zamknij grę. Zapisu nie można przywrócić, gdy gra jest uruchomiona.
Continue? ||| Kontynuować?
Contributions ||| Wkład
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start zakończony. Eksporty zapisów, dane, mody i foldery niestandardowe zostały zachowane.
Could not download Kerosene:  ||| Nie można pobrać Kerosene: 
Could not download Menyoo DX12:  ||| Nie można pobrać Menyoo DX12: 
Could not download Vise Mod + Custom Radio:  ||| Nie można pobrać Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Nie można pobrać instalatora Vise Mod + Custom Radio, aby go usunąć: 
Could not install SumoNoir Achievements:  ||| Nie można zainstalować SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Nie można przenieść folderu MiniXS: 
Could not move the Vodka folder:  ||| Nie można przenieść folderu Vodka: 
Could not open the music folder:  ||| Nie można otworzyć folderu muzyki: 
Could not open truekeys.ini:  ||| Nie można otworzyć truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Nie można odczytać strony wydań SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Nie można odczytać wydań SumoNoir Achievements: 
Could not read the Vise Mod + Custom Radio release page:  ||| Nie można odczytać strony wydań Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| Nie można odczytać wydań Vise Mod + Custom Radio: 
Could not start the Kerosene script:  ||| Nie można uruchomić skryptu Kerosene: 
Could not start the Menyoo installer:  ||| Nie można uruchomić instalatora Menyoo: 
Could not start the Vise Mod + Custom Radio installer:  ||| Nie można uruchomić instalatora Vise Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Usuń Achievements.dll z: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Pobierz pliki runtime, których używa Vodka. "Pobierz wszystko" umieszcza każdy plik obok vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Włączyć mody dla Darner? Darner załaduje każdy DLL z folderu modów przy następnym uruchomieniu.
Install Achievements.dll into: ||| Zainstaluj Achievements.dll w:
Install an older SumoNoir Achievements ||| Zainstaluj starszą wersję SumoNoir Achievements
Install an older Vise Mod + Custom Radio ||| Zainstaluj starszą wersję Vise Mod + Custom Radio
Install into the plugins folder of: ||| Zainstaluj w folderze plugins w:
Installs on this PC ||| Zainstalowane na tym komputerze
Kerosene is not installed for any runner. ||| Kerosene nie jest zainstalowane dla żadnego runnera.
Larp build (not recognised) ||| Build larp (nierozpoznany)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Przenieś folder Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Nie znaleziono wydania SumoNoir Achievements z plikiem Achievements.dll.
No Vise Mod + Custom Radio release with  ||| Nie znaleziono wydania Vise Mod + Custom Radio z 
No default builds or caches to remove. Custom folders are kept. ||| Brak domyślnych buildów ani pamięci podręcznych do usunięcia. Foldery niestandardowe są zachowane.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nie znaleziono runnera larp ani Vodka z plikiem exe gry. Najpierw ustaw folder runnera (pod jego przyciskiem Graj).
No releases with a Windows zip or exe were found. ||| Nie znaleziono wydań z plikiem zip lub exe dla Windows.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Żaden runner nie ma jeszcze folderu zapisów. Uruchom runner raz, aby utworzyć jego folder zapisów (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Nie znaleziono runnera w tym folderze. Przeciągnij folder zawierający plik .exe runnera.
No runner with its game exe was found. Install the runner first, then try again. ||| Nie znaleziono runnera z plikiem exe gry. Najpierw zainstaluj runner, a potem spróbuj ponownie.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nie znaleziono runnera z plikiem exe gry. Najpierw ustaw folder runnera (pod jego przyciskiem Graj).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| W tym folderze nie znaleziono zapisów. Wybierz folder zapisów, folder data zawierający TITLE_ID\saves lub folder runnera zawierający data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Nic nie znaleziono. Zamiast tego przeciągnij folder runnera na launcher.
Pick a place outside the Vodka folder. ||| Wybierz miejsce poza folderem Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Tryb przenośny wymaga folderu z prawem zapisu. Przenieś launcher do folderu, do którego możesz zapisywać.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Usunąć truekeys z folderu gry? Jego plik truekeys.ini (Twoje przypisania klawiszy) również zostanie usunięty. Jeśli chcesz go zachować, najpierw skopiuj ten plik.
Restore this save into  ||| Przywróć ten zapis do 
Search finished. ||| Wyszukiwanie zakończone.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Najpierw ustaw grę (jej folder i game.exe). truekeys trafi do folderu gry.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Kilka runnerów używa tego folderu. Sprawdź folder pokazany pod przyciskiem Graj każdego runnera przed usunięciem.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Coś poszło nie tak. Launcher pozostaje otwarty; uruchom go ponownie, jeśli nie działa zgodnie z oczekiwaniami. Szczegóły są też w crash.log.
That folder is gone. ||| Ten folder już nie istnieje.
The Vodka folder was moved to:  ||| Folder Vodka został przeniesiony do: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Obecny zapis w tym miejscu zostanie najpierw skopiowany do kopii zapasowej, a potem zastąpiony. Zastąpiony folder zostanie też zachowany jako saves.replaced do następnego przywrócenia lub instalacji.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Gra nie utworzyła jeszcze pliku ustawień. Uruchom grę raz (Uruchom grę), a następnie otwórz ponownie Ustawienia gry.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Gra znajduje się w więcej niż jednym folderze. Wybierz ten, w którym chcesz grać; możesz to zmienić w Ustawieniach.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Nie znaleziono gry. Wybierz samodzielnie Folder gry i Plik wykonywalny gry.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Launcher nie zna tej wersji. Wybierz stronę, która powinna ją uruchomić. Zainstaluj lub Zaktualizuj na tej stronie zastąpiłoby jej pliki, a launcher zapyta przed tym.
The minixs folder in that location is not empty. Pick another folder. ||| Folder minixs w tej lokalizacji nie jest pusty. Wybierz inny folder.
The save folder is gone. Start Vodka once, then press Refresh. ||| Folder zapisów zniknął. Uruchom Vodka raz, a następnie naciśnij Odśwież.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Folder zapisów zniknął. Uruchom raz runner oparty na Victory, a następnie naciśnij Odśwież.
The save folder is gone. Start the runner once, then press Refresh. ||| Folder zapisów zniknął. Uruchom raz runner, a następnie naciśnij Odśwież.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Konfiguracja nie została ukończona: configure się nie zakończyło. Sprawdź log, a następnie ponownie wybierz tę wersję CNF w Szybkim uruchomieniu, aby uruchomić configure jeszcze raz.
This backup is locked. ||| Ta kopia zapasowa jest zablokowana.
This replaces the runner files in a folder you chose yourself: ||| To zastąpi pliki runnera w folderze wybranym przez Ciebie:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| To uruchamia poniższy program z nvprofile. Zmienia profil sterownika NVIDIA dla vodka.exe i wszystkich innych aplikacji, które go współdzielą. Ustawienie pozostaje po odinstalowaniu Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Ta wersja truekeys nie ma listy SHA-256, więc jej pobrania nie można sprawdzić. Mimo to zainstalować?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Ten victory.exe nie mówi, dla którego runnera jest. Wybierz runner, który powinien go używać.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Aby dodać folder CNF pobrany samodzielnie, kliknij Wybierz folder pod przyciskiem Graj lub przeciągnij folder na launcher.
Use this folder for {0}? ||| Użyć tego folderu dla {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE nie został usunięty, ponieważ nie udało się pobrać jego instalatora: 
VIctory build (not recognised) ||| Build VIctory (nierozpoznany)
Vodka now uses  ||| Vodka używa teraz 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed zmianą Niestandardowego runnera.
Wait for the current operation or game to finish before changing the folder. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed zmianą folderu.
Wait for the current operation or game to finish before deleting files. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed usuwaniem plików.
Wait for the current operation or game to finish before resetting storage. ||| Poczekaj na zakończenie bieżącej operacji lub gry przed resetowaniem pamięci.
Which CNF version should Quick Play use? ||| Której wersji CNF ma używać Szybkie uruchomienie?
Which copy of the game? ||| Która kopia gry?
Which runner is Kerosene for? ||| Dla którego runnera jest Kerosene?
Which runner is Menyoo for? ||| Dla którego runnera jest Menyoo?
Which runner is this? ||| Który to runner?
You can change it in Settings. ||| Możesz to zmienić w Ustawieniach.
You have ||| Masz
Your game was found and selected: ||| Twoja gra została znaleziona i wybrana:
is ready to install ||| jest gotowy do instalacji
truekeys is not installed in the game folder yet. ||| truekeys nie jest jeszcze zainstalowany w folderze gry.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} nie ma w tym folderze. Wybierz folder, który zawiera jego plik .exe.
Select your language ||| Wybierz język
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Witamy w Americas Launcher. Ten launcher automatycznie konfiguruje, aktualizuje, buduje i uruchamia warstwy zgodności Xbox Series X|S (GDK). Ten projekt jest przeznaczony wyłącznie dla gier, które legalnie posiadasz i które są rozpakowane na twoim komputerze. Americas Launcher nie zawiera, nie pobiera ani nie rozpowszechnia gier, kluczy ani plików SDK konsoli.
Lets Start: ||| Zaczynamy:
Select Game folder and exe: ||| Wybierz folder gry i plik exe:
We recommend selecting the game folder and exe. ||| Zalecamy wybranie folderu gry i pliku exe.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Plik exe gry musi znajdować się bezpośrednio w folderze gry. Jeśli tak nie jest, najpierw przenieś plik exe gry do folderu gry.
Let's begin ||| Zaczynamy
Welcome to ||| Witamy w
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Naciśnij Graj, aby uruchomić grę ze swoim runnerem. Jeśli pominąłeś runner, najpierw naciśnij tutaj Rozpocznij konfigurację.
Install, update and start the other runners. ||| Instaluj, aktualizuj i uruchamiaj pozostałe runnery.
Add mods to your runners and open their mod folders. ||| Dodawaj mody do swoich runnerów i otwieraj ich foldery modów.
Change the game folder, the exe, the language and more. ||| Zmień folder gry, plik exe, język i nie tylko.
You can choose them on the first page of this setup. ||| Możesz je wybrać na pierwszej stronie tej konfiguracji.
Set folder and exe ||| Folder i exe
How to use ||| Jak używać
empty ||| pusto
Back ||| Wstecz
Skip ||| Pomiń
Finish ||| Zakończ
Welcome ||| Witamy
to ||| w
Setup your Runner ||| Skonfiguruj swój runner
Xbox console ||| Konsola Xbox
Resolution ||| Rozdzielczość
Installing ||| Instalowanie
Install Done ||| Instalacja zakończona
Building ||| Budowanie
Build Done ||| Budowanie zakończone
The install did not finish. Check the log. ||| Instalacja nie została zakończona. Sprawdź dziennik.
The build did not finish. Check the log. ||| Budowanie nie zostało zakończone. Sprawdź dziennik.
Building can take 5 to 10 minutes. Please wait. ||| Budowanie może potrwać od 5 do 10 minut. Proszę czekać.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS instaluje najnowszą stabilną wersję. Nic nie trzeba budować.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Kliknij jeden z poniższych runnerów, aby skonfigurować swój runner, lub Inne runnery, aby zainstalować inne runnery.
Other runners ||| Inne runnery
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Niektóre pliki w źródłach tego runnera zostały zmienione na tym komputerze, a aktualizacja też je zmienia:
Replace them with the new version? A copy of your files is saved first. ||| Zastąpić je nową wersją? Najpierw zostanie zapisana kopia twoich plików.
Uninstall ||| Odinstaluj
Uninstall this recomp from your device. ||| Odinstaluj ten recomp z urządzenia.
Uninstall Darner from your device. ||| Odinstaluj Darner z urządzenia.
Uninstall this CNF runner from your device. ||| Odinstaluj ten runner CNF z urządzenia.
Delete FoxHound's installed files? ||| Usunąć zainstalowane pliki FoxHound?
The launcher did not download this copy, so it does not delete it. ||| Launcher nie pobrał tej kopii, więc jej nie usuwa.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Bardziej zróżnicowana pogoda
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Gdy ten mod działa, własne ustawienie Weather fix w Vodka zostaje wyłączone.
Weather Settings ||| Ustawienia pogody
Opens VarIableWeather.ini in the mods folder. ||| Otwiera VarIableWeather.ini w folderze modów.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Pogoda przychodzi w okresach: najpierw pogoda z gry, potem niestabilna z chmurami, deszczem, grzmotami i burzami. Instalacja pyta, dla którego runnera jest. Ustawienia pogody edytują VarIableWeather.ini (długość okresów, zmienność, huragany).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| W grze naciśnij F8, aby otworzyć menu SixM. Wybierz serwer i grajcie razem.
Host server ||| Hostuj serwer
Opens the hosting guide. ||| Otwiera przewodnik hostingu.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Tryb wieloosobowy dla Larp: zobaczcie się nawzajem, jeździjcie, walczcie i rozmawiajcie. Instalacja pyta, dla którego runnera jest. Hostuj serwer wyjaśnia, jak uruchomić serwer.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Motyw
Dark ||| Ciemny
Light ||| Jasny
System ||| Systemowy
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Domyślnie wyłączone. Włącz, aby współdzielić jeden folder zapisów między runnerami tej samej gry. Każdy runner zachowuje własne ustawienia.
""";
}
