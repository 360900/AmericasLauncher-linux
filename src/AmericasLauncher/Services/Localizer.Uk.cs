// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Ukrainian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string UkData = """
Actions ||| Дії
Updates ||| Оновлення
Check for all updates ||| Перевірити всі збірки
Checks installed runners in this list ||| Перевірка встановлених збірок зі списку
No installed runners ||| Немає встановлених збірок
Not checked ||| Не перевірено
- New Update available ||| - Доступне оновлення
Minimize ||| Згорнути
Maximize / Restore ||| Розгорнути / Відновити
Close ||| Закрити
Github Page ||| Сторінка GitHub
Home ||| Головна
Launch ||| Запуск
Save ||| Збереження
Mods ||| Моди
Port Status ||| Стан порту
Runners ||| Ранери
Settings ||| Налаштування
Language ||| Мова
A new launcher update is available ||| Доступне нове оновлення лаунчера
Questions & Requests? ||| Питання та запити?
Click here ||| Натисніть тут
Rename this runner ||| Перейменувати цей ранер
Launch options for this runner ||| Параметри запуску цього ранера
Runner Status ||| Стан ранера
Please select a runner ||| Будь ласка, виберіть ранер
Runner Settings ||| Налаштування ранера
GPU: Off ||| Відеокарта: вимк.
Console: OFF ||| Консоль: ВИМК.
Console: N/A ||| Консоль: н/д
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Виберіть свою відеокарту (AMD, Nvidia або «Вимк.»). Якщо вибрано «Вимк.», рекомендовані налаштування вимикаються.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Натисніть, щоб перемикати між Xbox Series X, Xbox Series S і ВИМК. для цього ранера.
↻  Update Source ||| ↻  Оновити код
Download or update the runner's source with git. Nothing is built or run. ||| Завантажити або оновити вихідний код ранера через git. Нічого не збирається і не запускається.
Install / Update ||| Встановити / Оновити
⚙  Build ||| ⚙  Зібрати
Build the source that is already downloaded. The source is not updated. ||| Зібрати вже завантажений вихідний код. Код не оновлюється.
▶  Launch Game ||| ▶  Запустити гру
Ultrawide (native) ||| Надширокий (рідна роздільність)
Start maximized ||| Розгортати вікно під час запуску
Emulator version: - ||| Версія емулятора: -
Emulator version: not installed ||| Версія емулятора: не встановлено
Emulator version: unknown ||| Версія емулятора: невідома
Emulator version: {0} ||| Версія емулятора: {0}
Source: {0} · not built yet ||| Код: {0} · ще не зібрано
Source: {0} · built: {1} ||| Код: {0} · зібрано: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Папку гри та exe-файл гри не вибрано. Виберіть їх у Налаштуваннях.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| У таких старих версіях багато вже виправлених помилок. Оновіть, щоб отримати найновіші функції та приємнішу роботу.
Your launcher is very out of date ||| Ваш лаунчер дуже застарів
Send ||| Надіслати
Git is unavailable ||| Git недоступний
Downloaded, not built ||| Завантажено, не зібрано
Not installed ||| Не встановлено
Checking for updates... ||| Перевірка оновлень...
Source newer than build ||| Код новіший за збірку
Up to date ||| Актуальна версія
New update available ||| Доступне нове оновлення
Could not check for updates ||| Не вдалося перевірити оновлення
Best with Both ||| Найкраще з обома
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| Один раннер для обох виробників. Угорі є кнопка AMD | NVIDIA: вона визначає вашу відеокарту й відкриває потрібну версію.
Best with Nvidia ||| Найкраще з Nvidia
Best with Unknown ||| Невідомо, з чим найкраще
Custom GitHub Repository ||| Власний репозиторій GitHub
Green: Runner is installed and up to date. ||| Зелений: ранер встановлено, і він актуальний.
Red: Runner repository was deleted or is no longer working. ||| Червоний: репозиторій ранера видалено або він більше не працює.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Жовтий: у джерелі є новий код («Оновити код») або код завантажено, але ще не зібрано («Зібрати»).
Yellow: Runner is installed, but an update is available. ||| Жовтий: ранер встановлено, але доступне оновлення.
Black: Runner is not built yet. ||| Чорний: ранер ще не зібрано.
Black: Runner is not installed yet. ||| Чорний: ранер ще не встановлено.
Welcome to Americas Launcher ||| Ласкаво просимо до Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Встановіть ранер, виберіть налаштування та запускайте власну копію гри. Лаунчер безкоштовний і завжди залишиться безкоштовним.
Quick Play ||| Швидка гра
Start setup ||| Почати налаштування
Check Update ||| Перевірити оновлення
Build ||| Зібрати
Play ||| Грати
Update ||| Оновити
Quick Play settings ||| Налаштування швидкої гри
Change Settings ||| Змінити налаштування
New Setup ||| Нове налаштування
Delete Setup ||| Видалити налаштування
Planned / Future Updates ||| Заплановані / майбутні оновлення
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Згодом з’являться нові мови лаунчера (англійська, російська, іспанська, французька, турецька, польська, португальська та спрощена китайська вже доступні).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Буде додано ранер Kelvaroq. Його ще створює власний розробник, і його буде додано сюди після публікації.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Буде підтримуватися оновлення ранерів, і лаунчер оновлюватиметься разом із ними.
Release Notes ||| Нотатки до випуску
Record run ||| Почати вимір
Frame count ||| Кількість кадрів
Slowest {0} · FPS ||| Найповільніші {0} · FPS
Measure performance ||| Виміряти продуктивність
Use the same route and settings. FPS is based on PresentMon intervals. ||| Використовуйте однаковий маршрут і налаштування. FPS обчислюється за інтервалами PresentMon.
Import CSV ||| Імпорт CSV
Copy report ||| Копіювати звіт
Export JSON ||| Експорт JSON
Clear results ||| Очистити результати
Average FPS ||| Середній FPS
Duration (s) ||| Тривалість (с)
Swap chains ||| Ланцюжки обміну
Start a game or import a PresentMon CSV. ||| Запустіть гру або імпортуйте CSV з PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Запустити цю консоль PresentMon? Запис почнеться через 5 секунд.
Reports include measurements only. ||| Звіти містять тільки результати вимірювань.
Capture failed. Check the game and PresentMon. ||| Помилка запису. Перевірте гру й PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Виберіть CSV для одного процесу зі стовпцем MsBetweenPresents.
Report copied. ||| Звіт скопійовано.
Copy or save log ||| Скопіювати або зберегти журнал
Copy log ||| Копіювати журнал
Save log ||| Зберегти журнал
Log copied. ||| Журнал скопійовано.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Стандартні шляхи приховано. Вилучіть решту особистих даних перед поширенням.
Vodka in Larp Based ||| Vodka у розділі Larp Based
Gimzzy in Larp Based ||| Gimzzy у розділі Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Для запуску гри потрібні не всі компоненти середовища виконання. Завантажте лише потрібні.
Buy me a coffee ||| Купіть мені каву
Runner: {0}. Check Update, Build, then Play. ||| Ранер: {0}. «Перевірити оновлення», «Зібрати», потім «Грати».
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Налаштуйте один раз: виберіть ранер і його налаштування. Після цього лише «Перевірити оновлення», «Зібрати» і «Грати».
Darner has nothing to build: Update downloads darner.exe. ||| Darner не потребує збирання: «Оновити» завантажує darner.exe.
Setup saved. Press Check Update. ||| Налаштування збережено. Натисніть «Перевірити оновлення».
Checking... ||| Перевірка...
darner.exe is not downloaded yet. Press Update. ||| darner.exe ще не завантажено. Натисніть «Оновити».
A new release is available ({0}). Press Update. ||| Доступний новий реліз ({0}). Натисніть «Оновити».
A new release is available. Press Update. ||| Доступний новий реліз. Натисніть «Оновити».
Up to date. ||| Актуальна версія.
Not installed yet. Press Update to download it, then Build. ||| Ще не встановлено. Натисніть «Оновити», щоб завантажити, потім «Зібрати».
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Цей власний ранер ще не має URL GitHub. Скористайтеся шестернею > «Змінити налаштування».
Could not read the latest release. ||| Не вдалося прочитати останній реліз.
Could not check (offline or git missing). ||| Не вдалося перевірити (немає мережі або git).
Could not check: {0} ||| Не вдалося перевірити: {0}
Rename runner ||| Перейменувати ранер
Name for this Custom Runner: ||| Назва цього власного ранера:
OK ||| OK
Cancel ||| Скасувати
Next ||| Далі
1. Choose the runner for Quick Play: ||| 1. Виберіть ранер для швидкої гри:
Darner: DLSS settings ||| Darner: налаштування DLSS
{0}: Custom Runner settings ||| {0}: налаштування власного ранера
{0}: Recommended settings & Launch options ||| {0}: рекомендовані налаштування та параметри запуску
Save and finish setup ||| Зберегти та завершити налаштування
Save and close ||| Зберегти та закрити
Enter the GitHub URL of this Custom Runner first. ||| Спочатку введіть URL GitHub цього власного ранера.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Видалити налаштування швидкої гри? Встановлені ранери та їхні налаштування збережуться.
Start a new setup? It replaces the current one. ||| Почати нове налаштування? Воно замінить поточне.
  by TrustNo1-Coder |||   від TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Раніше Nvidia - VIctory: перейменовано на Darner, але працює так само. Найкраще з Nvidia. «Встановити» завантажує найновіший darner.exe з релізів Darner на git.gtahub.st; «Грати з Framegen» запускає його і показує журнал нижче.
1. Get the runner ||| 1. Отримайте ранер
Install ▾ ||| Встановити ▾
Install last ||| Встановити останню
Install old ||| Встановити стару
Downloads the newest darner.exe. ||| Завантажує найновіший darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Встановити останню» завантажує найновіший darner.exe. «Встановити стару» дає змогу вибрати попередній реліз. Обидва варіанти запитують, куди зберегти файл.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Виберіть попередній реліз darner.exe, якщо найновіший не працює.
Install an older version ||| Встановити старішу версію
Choose a release of darner.exe to download: ||| Виберіть реліз darner.exe для завантаження:
Loading releases... ||| Завантаження релізів...
Could not load the releases: {0} ||| Не вдалося завантажити релізи: {0}
No releases with a darner.exe were found. ||| Не знайдено релізів із darner.exe.
{0}  (installed) ||| {0}  (встановлено)
Check for Updates ||| Шукати оновлення
Checks whether the runner has a newer release. ||| Перевіряє, чи є новіший реліз ранера.
2. Play ||| 2. Гра
Play with Framegen ||| Грати з Framegen
Starts the downloaded darner.exe. ||| Запускає завантажений darner.exe.
Stop ||| Зупинити
3. DLSS settings ||| 3. Налаштування DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Ті самі налаштування, що й у меню F1 гри, зберігаються в darner-settings.txt (змінюються лише вони, решта файлу лишається без змін). Застосовуються під час наступного запуску.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Щоб змінити ці налаштування, встановіть ранер Darner і запустіть гру один раз. Файл налаштувань створюється автоматично під час запуску.
Frame generation ||| Генерація кадрів
FRAME GEN TYPE ||| ТИП ГЕНЕРАЦІЇ КАДРІВ
FRAME RATE CAP ||| ЛІМІТ ЧАСТОТИ КАДРІВ
CONSOLE ||| КОНСОЛЬ
SERIES X PICTURE ||| ЗОБРАЖЕННЯ SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| ЗОБРАЖЕННЯ SERIES S (задає режим DLSS)
DLSS MODEL ||| МОДЕЛЬ DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (мод, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Мод, що не належить до цього проєкту: генерація кадрів DLSS на картах RTX 20 і 30.
FPS at the top ||| FPS угорі
Shows the frame rate at the top of the picture. ||| Показує частоту кадрів у верхній частині зображення.
Stats panel (F3) ||| Панель статистики (F3)
The stats panel in the game. ||| Панель статистики в грі.
Fullscreen (no border) ||| На весь екран (без рамки)
Mouse capture ||| Захоплення миші
Mouse and keyboard ||| Миша та клавіатура
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Гра з мишею та клавіатурою (клавіші змінюються в грі: F1 > KEY BINDINGS).
Keybinds ||| Призначення клавіш
Preload shaders (next start only) ||| Попередньо завантажити шейдери (лише наступний запуск)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Створює всі шейдери до запуску гри: це займе час, можливо, чимало. Виконується один раз, під час наступного «Грати з Framegen».
Other settings ||| Інші налаштування
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Решта меню F1 гри: параметри зображення, керування та перемикачі продуктивності. Зберігаються тією ж кнопкою «Зберегти».
Save settings ||| Зберегти налаштування
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Порада: у грі натисніть F1, щоб відкрити власне меню налаштувань гри (DLSS, генерація кадрів, обмеження частоти кадрів тощо).
Log ||| Журнал
Installed: {0} (release {1}) ||| Встановлено: {0} (реліз {1})
Installed: {0} ||| Встановлено: {0}
Not installed yet. Click Install. ||| Ще не встановлено. Натисніть «Встановити».
Downloading darner.exe... ||| Завантаження darner.exe...
Downloading darner.exe... {n0}% ||| Завантаження darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Завантаження darner.exe... {n0} МБ
Install failed: {0} ||| Не вдалося встановити: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Останній реліз: {0}. Встановлена версія невідома: натисніть «Встановити», щоб оновити.
Up to date (release {0}). ||| Актуальна версія (реліз {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Доступне оновлення ({0} -> {1}). Натисніть «Встановити», щоб оновити.
Could not check (offline?). ||| Не вдалося перевірити (немає мережі?).
Loaded from {0} ||| Завантажено з {0}
Saved. Applies at the next start of darner.exe. ||| Збережено. Застосується під час наступного запуску darner.exe.
Could not save: {0} ||| Не вдалося зберегти: {0}
Choose the folder with your game files and exe ||| Виберіть папку з файлами гри та exe-файлом
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe потрібно завантажити в папку, де лежать файли гри та exe-файл гри (папка, що містить game_scarlett_master.exe).
Next, choose that folder. ||| Далі виберіть цю папку.
Mouse and keyboard defaults (Darner) ||| Типові налаштування миші та клавіатури (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Увімкніть «Миша та клавіатура» і збережіть. У грі натисніть F1 > Key bindings (mouse and keyboard), щоб змінити клавіші. Вони зберігаються в bindings.ini у {0}.
Sensitivity ||| Чутливість
Move up ||| Рух уперед
Move down ||| Рух назад
Move left ||| Рух ліворуч
Move right ||| Рух праворуч
Right trigger (RT) ||| Правий тригер (RT)
Left trigger (LT) ||| Лівий тригер (LT)
Left bumper (LB) ||| Лівий бампер (LB)
Right bumper (RB) ||| Правий бампер (RB)
Left stick click (LS) ||| Натискання лівого стика (LS)
Right stick click (RS) ||| Натискання правого стика (RS)
Menu ||| Меню
View ||| Вигляд
D-pad up ||| Хрестовина вгору
D-pad down ||| Хрестовина вниз
D-pad left ||| Хрестовина ліворуч
D-pad right ||| Хрестовина праворуч
Data is fetched live from  ||| Дані завантажуються наживо з 
Loading... ||| Завантаження...
Refresh ||| Перезавантажити
Overall progress · closest effort to playable ||| Загальний прогрес · найближча до іграбельності спроба
Top 3 avg: --% ||| Середнє топ-3: --%
Top 3 avg: {0}% · Reached: {1} ||| Середнє топ-3: {0}% · Досягнуто: {1}
Story progress ||| Прогрес сюжету
Rendering ||| Рендеринг
Performance ||| Продуктивність
Stability ||| Стабільність
What changed ||| Що змінилося
Click any runner to open its GitHub repository in your browser. ||| Натисніть будь-який ранер, щоб відкрити його репозиторій GitHub у браузері.
Open GitHub ↗ ||| Відкрити GitHub ↗
Standalone program. Opens its GitHub repository. ||| Окрема програма. Відкриває свій репозиторій GitHub.
Report a test ||| Повідомити про тест
Failed to load: {0} ||| Не вдалося завантажити: {0}
All Victory-based runners support this page. ||| Усі ранери на основі Victory підтримують цю сторінку.
Save folder ||| Папка збережень
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Open save folder ||| Відкрити папку збережень
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Папки збережень ще немає. Встановіть ранер Darner і запустіть гру один раз; папка створиться автоматично.
Only works with the Darner based runner. ||| Працює лише з ранером на основі Darner.
Mods folder ||| Папка модів
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Лаунчер створює її, якщо її немає. Ранер завантажує всі .dll з неї під час наступного запуску. Папку тут змінити не можна.
Open mods folder ||| Відкрити папку модів
No mods are installed. ||| Моди не встановлено.
Installed in the mods folder: {0} ||| Встановлено в папці модів: {0}
The mods folder could not be created: {0} ||| Не вдалося створити папку модів: {0}
Open folder ||| Відкрити папку
Could not open the folder: {0} ||| Не вдалося відкрити папку: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Налаштуйте папку гри, шлях до exe-файлу, сховище та оновлення лаунчера.
Auto Update: OFF ||| Автооновлення: ВИМК.
Auto Update: ON ||| Автооновлення: УВІМК.
Discord RPC: OFF ||| Discord RPC: ВИМК.
Discord RPC: ON ||| Discord RPC: УВІМК.
Show Build: OFF ||| Показувати збірку: ВИМК.
Show Build: ON ||| Показувати збірку: УВІМК.
Current version ||| Поточна версія
Current version: v{0} ||| Поточна версія: v{0}
Update Now ||| Оновити зараз
Game Folder ||| Папка гри
Select Game Folder ||| Вибрати папку гри
Game Executable ||| Exe-файл гри
Select Game Exe ||| Вибрати exe-файл гри
In Settings, select the folder containing your game files. ||| У налаштуваннях виберіть папку з файлами гри.
In Settings, select the game's .exe file inside the Game Folder. ||| У налаштуваннях виберіть файл .exe самої гри в папці гри.
Use the folder containing this .exe as your new Game Folder? ||| Використовувати папку з цим файлом .exe як нову папку гри?
Open Settings ||| Відкрити налаштування
Custom Runners ||| Власні ранери
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Три слоти для ваших власних ранерів. Введіть URL репозиторію GitHub без .git у кінці. Приклад: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Рекомендовані налаштування та параметри запуску
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Що рекомендує проєкт кожного ранера (виберіть відеокарту на екрані «Запуск»), а також ваші власні додаткові аргументи та змінні для нього. Ваші мають перевагу над рекомендованими.
Recommended settings ||| Рекомендовані налаштування
Recommended settings: ON ||| Рекомендовані налаштування: УВІМК.
Recommended settings: OFF ||| Рекомендовані налаштування: ВИМК.
Launch options ||| Параметри запуску
RUNNER ||| РАНЕР
EXTRA ARGUMENTS ||| ДОДАТКОВІ АРГУМЕНТИ
Added after the runner's own arguments, e.g. --console series-s ||| Додаються після власних аргументів ранера, наприклад --console series-s
ENVIRONMENT VARIABLES ||| ЗМІННІ СЕРЕДОВИЩА
Name ||| Назва
Value ||| Значення
Remove ||| Вилучити
None yet. Add one, or paste a list of NAME=value lines. ||| Поки що нічого. Додайте змінну або вставте список рядків NAME=value.
+ Add ||| + Додати
Add a variable ||| Додати змінну
Paste list ||| Вставити список
Add NAME=value lines from the clipboard ||| Додати рядки NAME=value з буфера обміну
Copy list ||| Копіювати список
Copy these variables as NAME=value lines ||| Копіювати ці змінні як рядки NAME=value
Remove all ||| Вилучити все
Remove every variable for this runner ||| Вилучити всі змінні цього ранера
Storage & Cache ||| Сховище та кеш
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start видаляє збірки й кеш зі стандартних папок. Збереження, моди й власні папки залишаються.
Remove the builds and caches listed below? ||| Видалити наведені нижче збірки й кеш?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Файли в цих папках буде видалено, окрім data, saves і mods. Експортовані збереження, власні папки та файли гри залишаться.
Cool Start (Reset) ||| Чистий старт (скидання)
Review default builds and caches before deleting them ||| Перевірити збірки й кеш у стандартних папках перед видаленням
Refresh Sizes ||| Оновити розміри
Custom Directories ||| Власні папки
Runners Folder ||| Папка ранерів
Browse... ||| Огляд...
Reset ||| Скинути
Pipeline Cache ||| Кеш конвеєрів
Pipeline / Shader Cache ||| Кеш конвеєрів / шейдерів
Delete Cache ||| Видалити кеш
Installed Runners ||| Встановлені ранери
Delete ||| Видалити
Review Before Build: OFF ||| Огляд перед збіркою: ВИМК.
Review Before Build: ON ||| Огляд перед збіркою: УВІМК.
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Розділяє «Встановити / Оновити» на «Оновити код» (завантажує ранер через git, нічого не збирає і не запускає) та «Зібрати» (збирає завантажений код без оновлення), щоб новий код ранера можна було перевірити до збирання.
Select Custom Runners Directory ||| Виберіть папку для власних ранерів
Select Custom Pipeline / Shader Cache Directory ||| Виберіть папку для кешу конвеєрів / шейдерів
Select the game folder ||| Вкажіть папку гри
Select the game exe (game_scarlett_master.exe) ||| Виберіть exe-файл гри (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Рекомендовані налаштування вимкнено для Darner (ранер сам керує своїми налаштуваннями).
GPU is set to Off — recommended settings are disabled. ||| Відеокарту встановлено на «Вимк.» — рекомендовані налаштування вимкнено.
This runner has no recommended settings. ||| Цей ранер не має рекомендованих налаштувань.
Arguments: {0} ||| Аргументи: {0}
Environment variables: none. ||| Змінні середовища: немає.
Environment variables: ||| Змінні середовища:
No runners are installed yet. Install one on the Launch page first. ||| Ще не встановлено жодного ранера. Спочатку встановіть його на сторінці «Запуск».
Nothing to paste: copy lines like NAME=value first. ||| Нічого вставляти: спочатку скопіюйте рядки на зразок NAME=value.
Nothing to copy yet. ||| Поки що нічого копіювати.
Copied {n0} variable(s) to the clipboard. ||| Скопійовано змінних у буфер обміну: {n0}.
Could not copy: {0} ||| Не вдалося скопіювати: {0}
Not saved: {0} ||| Не збережено: {0}
Saved. No launch options. It starts normally. ||| Збережено. Параметрів запуску немає. Запускається у звичайному режимі.
No launch options. It starts normally. ||| Параметрів запуску немає. Запускається у звичайному режимі.
Saved. {n0} variable(s), arguments: {1}. ||| Збережено. Змінних: {n0}, аргументи: {1}.
Saved. {n0} variable(s). ||| Збережено. Змінних: {n0}.
{n0} variable(s), arguments: {1}. ||| Змінних: {n0}, аргументи: {1}.
{n0} variable(s). ||| Змінних: {n0}.
Add a name. ||| Додайте назву.
A name cannot contain =. ||| Назва не може містити =.
This name is already in a row above. ||| Ця назва вже є в рядку вище.
No releases published yet (current: v{0}). ||| Релізів ще не опубліковано (поточна: v{0}).
Update available: {0} (current: v{1}). ||| Доступне оновлення: {0} (поточна: v{1}).
You are up to date (v{0}). ||| У вас актуальна версія (v{0}).
Latest release: {0} (current: v{1}). ||| Останній реліз: {0} (поточна: v{1}).
Could not check for updates: {0} ||| Не вдалося перевірити оновлення: {0}
Update failed: {0} ||| Не вдалося оновити: {0}
Update {0} found, but its download is not ready yet. ||| Знайдено оновлення {0}, але його завантаження ще не готове.
Updating to {0}... the launcher restarts by itself. ||| Оновлення до {0}... лаунчер перезапуститься сам.
Updating to {0}: {1} ||| Оновлення до {0}: {1}
Auto Update failed: {0} ||| Помилка автооновлення: {0}
Downloading update... ||| Завантаження оновлення...
Extracting update... ||| Розпакування оновлення...
Restarting launcher... ||| Перезапуск лаунчера...
Downloading update... {0}% ||| Завантаження оновлення... {0}%
Checking the download... ||| Перевірка завантаженого файлу...
Installing update... ||| Встановлення оновлення...
Error ||| Помилка
Cool Start (Clean Reset) ||| Чистий старт (повне скидання)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| «Чистий старт» видалить усі встановлені ранери (Victory / XCL), кеш конвеєрів/шейдерів і скине локальні файли Americas Launcher.
Are you sure you want to start fresh? ||| Ви впевнені, що хочете почати з нуля?
Cool Start complete. All runners and local files have been reset. ||| «Чистий старт» завершено. Усі ранери та локальні файли скинуто.
Cool Start failed: {0} ||| Помилка «Чистого старту»: {0}
Remove all {n0} environment variable(s) for {1}? ||| Вилучити всі змінні середовища ({n0}) для {1}?
Remove all variables ||| Вилучити всі змінні
Failed to delete pipeline cache: {0} ||| Не вдалося видалити кеш конвеєрів: {0}
Failed to delete {0}: {1} ||| Не вдалося видалити {0}: {1}
No GitHub URL is set for this runner yet. ||| Для цього ранера ще не вказано URL GitHub.
Could not open browser: {0} ||| Не вдалося відкрити браузер: {0}
Before you launch ||| Перед запуском
Show Pre-launch Tips: ON ||| Поради перед запуском: УВІМК.
Show Pre-launch Tips: OFF ||| Поради перед запуском: ВИМК.
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Показує поради перед запуском гри. Вимкніть, щоб пропускати це вікно; його можна знову ввімкнути тут будь-коли.
Don't show this again ||| Більше не показувати
Before the game starts: ||| Перед запуском гри:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Параметра Pipeline більше немає. Гра сама збирає кеш під час гри. До другого чи третього запуску конвеєри вже зібрано.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Параметр Xbox Series S / X не працює з деякими ранерами. Якщо бачите чорний екран або гра вилітає, спробуйте іншу версію Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Радимо використовувати рекомендовані налаштування кожного ранера. Рекомендовані налаштування та їхнє призначення можна переглянути в Налаштуваннях.
What limits FPS (F2) ||| Що обмежує FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Рядок угорі показує, що стримує частоту кадрів (відеокарта, процесор, шейдери, які ще створюються) і що може допомогти. F2 вмикає або вимикає його під час гри.
Controls ||| Керування
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Авто: підказки для контролера, а для клавіатури — коли ввімкнено мишу та клавіатуру. Gamepad, DualSense: лише контролери. Keyboard: гра завжди бачить клавіатуру та мишу.
Vehicle auto-center ||| Автоцентрування в транспорті
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Увімк.: гра повертає камеру за транспорт, яким ви керуєте. Вимк.: камера залишається там, куди ви її повернули.
English keyboard ||| Англійська розкладка
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Увімк.: у вікні гри використовується англійська розкладка клавіатури, тож введення іншою мовою не перехоплює клавіші.
GPU (part of its name) ||| Відеокарта (частина назви)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Яка відеокарта запускає гру на ПК з кількома картами. «Авто» — вибір за Windows і грою.
Frame gen paused in movies ||| Пауза генерації кадрів у відео
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Увімк.: генерація кадрів призупиняється, поки гра відтворює відео. У відкритому світі гра обробляє відео майже щокадру, тож з «Увімк.» генерація кадрів може бути вимкнена весь час.
Force 3x on RTX 40 (mod) ||| Примусово 3x на RTX 40 (мод)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: генерація кадрів DLSS 3x через MFG unlocker (мод). На RTX 40 немає flip metering: кадри йдуть менш рівно, ніж з 2x. Якщо карта дає менше, лишається 2x. Застосовується під час наступного запуску.
Light estimate ||| Оцінка освітлення
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Освітлення для місць, які гра освітлює трасуванням променів, створене без нього. Вище значення — світліше в тіні. Вимк.: немає, тож приміщення й тіні темніші.
Gray shadow lift ||| Сіре підняття тіней
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Освітлює темні пікселі сцени перед інтерфейсом. 0% — вимкнено, 100% — максимальне сіре підняття. Застосовується одразу і зберігається без перезапуску.
Neutral probe light ||| Нейтральне світло зондів
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Увімк.: просте сіре світло там, де оцінки освітлення немає, замість кольорового відтінку. Не діє, якщо ввімкнено трасування променів або вимкнено оцінку освітлення.
Reflection estimate ||| Оцінка відбиттів
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Увімк.: відбиття отримують замінник того, що мали б показувати, замість неба. Можливі дивні кольори: вимкніть, якщо відбиття виглядають неправильно.
Fog cap ||| Обмеження туману
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Максимальна яскравість туману та серпанку. Нижче значення не дає туману світитися надто яскраво. Немає: як створює гра.
Ray tracing ||| Трасування променів
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Трасування променів гри: світло, тіні, відбиття. Виглядає найкраще, але повільніше і потребує більше відеопам’яті. Вимк.: його замінює оцінка освітлення.
Water light ||| Освітлення води
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Увімк.: вода отримує світло відповідно до власної глибини. Вимк.: вода темніша й синіша, трохи швидше.
Face relocation and heat haze ||| Переміщення облич і тепловий серпанок
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Пропущено: два етапи гри пропускаються — переміщення облич і тепловий серпанок. Швидше, і на деяких картах вони псували зображення. Виконувати: гра робить обидва.
Repainted textures ||| Перемальовані текстури
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Як часто перевіряються текстури, які гра перемальовує непомітно. Частіше — зміни видно раніше, але це забирає час. Вимк.: звичайні перевірки.
Early depth test ||| Ранній тест глибини
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Увімк.: пікселі, сховані за іншими, відкидаються до зафарбовування, як на консолі. Швидше. «Вимк.» — для тестів.
Skip big copy-backs ||| Пропуск великих зворотних копій
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Увімк.: те, що шейдери записують у великі буфери, лишається на відеокарті й не копіюється назад на ПК щокадру. Швидше. Вимикайте лише для перевірки, якщо частини зображення бракує.
Soft views (no cut freezes) ||| М’які представлення (без зависань у кат-сценах)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Увімк.: пам’ять, яку гра відображає двічі, зберігається як копії, а не як віконні представлення, через які гра зависала в кат-сценах.
Texture no wait ||| Текстури без очікування
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Увімк.: текстура, що ще завантажується, показується в наявному вигляді, без очікування. Менше підвисань, але на мить текстура розмита.
Relay (speed, triangles) ||| Ретрансляція (швидкість, трикутники)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Надсилає малювання гри на відеокарту з нашого потоку. Вищі рівні швидші, але на деяких ПК можуть показувати биті трикутники: якщо так, знизьте.
Card steps ||| Кроки на відеокарті
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Кроки, які чекали на відеокарту на процесорі, виконуються на відеокарті по черзі. Вищі рівні швидші: знизьте, якщо зображення ламається.
Constants after placed copies ||| Константи після розміщених копій
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Увімк.: заповнення, що читає щойно записане копією, бере це з відеокарти, а не після очікування. Швидше на деяких ПК.
Narrow GPU barriers ||| Вузькі бар’єри GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Увімк.: очікування між роботами GPU охоплюють лише те, що використовується, а не все. Може бути швидше. Експеримент: вимкніть, якщо зображення ламається.
Indirect batch ||| Непрямі пакети
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Виклики малювання, які гра доручає обчислити відеокарті, надсилаються пакетами. Вищі рівні об’єднують більше: швидше. Знизьте, якщо частини зображення зникають.
Card compares from (KB) ||| Порівняння на відеокарті від (КБ)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Найменший буфер гри, зміни в якому перевіряються на відеокарті замість процесора. 64 — перевіряти там більше: менше часу процесора, більше відеопам’яті.
Constants heap in place ||| Купа констант на місці
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Увімк.: невелика графічна купа гри зберігається безпосередньо у відеопам’яті, а не як копії. Експеримент: вимкніть, якщо зображення ламається.
Thin lists ||| Тонкі списки
Video memory limit ||| Ліміт відеопам’яті
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Обмежує відеопам’ять, яку використовує гра, залишаючи місце для інших програм. Число в МБ, щонайменше 2048. Порожньо: бюджет Windows.
Clear shader cache ||| Очистити кеш шейдерів
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Увімк.: видаляє перекладені шейдери під час запуску, щоб їх було зібрано знову. Використовуйте, якщо після оновлення зображення ламається.
Preload shaders ||| Попередньо завантажити шейдери
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Увімк.: збирає всі шейдери до запуску гри. Менше статерів потім, але довге перше очікування.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Увімк.: виклики малювання гри записуються в наших потоках. Зазвичай швидше. Потрібно для генерації кадрів, або асинхронне надсилання.
Join parts ||| Об’єднання частин
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Скільки частин роботи гри надсилається на відеокарту як одна. 8 — менше, але більших частин: менше часу процесора.
Async submit (frame gen without thin) ||| Асинхронне надсилання (генерація кадрів без тонких списків)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Увімк.: робота для відеокарти надсилається з нашого потоку по черзі. Дає змогу генерації кадрів працювати з вимкненими тонкими списками.
Controls and display ||| Керування та екран
Performance (advanced) ||| Продуктивність (розширено)
Picture ||| Зображення
Hardware ray tracing ||| Апаратне трасування променів
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Промені гри на ядрах трасування променів відеокарти. Експеримент: замість «Трасування променів» вище, а не разом із ним. Шейдери трасування променів перекладаються знову.
More options ||| Більше параметрів
Delete darner.exe in folder ||| Видалити darner.exe у папці
Deletes the darner.exe in the folder you chose. ||| Видаляє darner.exe у вибраній вами папці.
Stop the game before deleting darner.exe. ||| Зупиніть гру перед видаленням darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Ще немає darner.exe для видалення. Спочатку встановіть ранер.
Could not delete darner.exe: {0} ||| Не вдалося видалити darner.exe: {0}
1. Custom Runner 1 ||| 1. Власний ранер 1
2. Custom Runner 2 ||| 2. Власний ранер 2
3. Custom Runner 3 ||| 3. Власний ранер 3
1. Get FoxHound ||| 1. Отримайте FoxHound
1080p to 1440p ||| Від 1080p до 1440p
1113x626 (Balanced) ||| 1113x626 (Баланс)
1280x720 (Quality) ||| 1280x720 (Якість)
2. Game Settings ||| 2. Налаштування гри
3. Settings ||| 3. Налаштування
30 (the game) ||| 30 (як у грі)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ультрапродуктивність, найшвидше)
6x (most) ||| 6x (найбільше)
960x540 (Performance) ||| 960x540 (Продуктивність)
Auto ||| Авто
Auto (by mode) ||| Авто (за режимом)
Balanced ||| Баланс
DARK AREAS (number, e.g. 0.8) ||| ТЕМНІ ОБЛАСТІ (число, напр. 0.8)
DISPLAY ||| ЕКРАН
DLAA (native) ||| DLAA (рідна роздільність)
Default ||| За замовчуванням
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Завантажує foxhound-windows-x64.zip з останнього релізу та розпаковує його.
Frame rate ||| Частота кадрів
FSR 3 (older cards) ||| FSR 3 (старіші карти)
Full (default) ||| Повна (за замовчуванням)
Game exe (game_scarlett_master.exe) ||| Exe-файл гри (game_scarlett_master.exe)
Half ||| Половина
High ||| Висока
Install ||| Встановити
LOG (e.g. warn) ||| ЖУРНАЛ (напр. warn)
Launch Game ||| Запустити гру
Low ||| Низька
Medium ||| Середня
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Потрібен перезапуск. Екрани завантаження та графіка меню лишаються в повній роздільності за будь-якого налаштування.
None ||| Немає
Off ||| Вимк.
Open FoxHound ||| Відкрити FoxHound
PROCESS PRIORITY ||| ПРІОРИТЕТ ПРОЦЕСУ
PROFILE ||| ПРОФІЛЬ
Quality ||| Якість
RESOLUTION ||| РОЗДІЛЬНІСТЬ
Releases page ||| Сторінка релізів
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Працює окремо. «Встановити» завантажує zip FoxHound і розпаковує його; «Запустити гру» запускає Foxhound.exe, що має власне вікно налаштувань (натисніть F1 у грі, щоб відкрити його налаштування).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| ПАПКА STREAMLINE (для DLSS; bin\x64 зі Streamline SDK від NVIDIA)
Series S (faster) ||| Series S (швидше)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Запускає Foxhound.exe. Його налаштування (роздільність, DLSS, папки ...) — у власному вікні.
TEXTURE LOADING ||| ЗАВАНТАЖЕННЯ ТЕКСТУР
TEXTURE QUALITY (lower uses less video memory) ||| ЯКІСТЬ ТЕКСТУР (нижча використовує менше відеопам’яті)
Ultra Performance ||| Ультрапродуктивність
VRAM LIMIT (GB, or auto) ||| ЛІМІТ VRAM (ГБ або auto)
WATER (value from launcher.ini) ||| ВОДА (значення з launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Записується як є. Використовуйте значення, яке вже є у вашому launcher.ini.
Americas Launcher crashed ||| Americas Launcher аварійно завершив роботу
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Увімкніть «Миша та клавіатура» і збережіть. У грі натисніть F1 > Key bindings (mouse and keyboard), щоб змінити клавіші.
Could not save: ||| Не вдалося зберегти:
Downloading FoxHound... ||| Завантаження FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| Спочатку запустіть Foxhound.exe один раз: тоді буде створено файл налаштувань.
Saved. FoxHound uses them the next time it starts. ||| Збережено. FoxHound використає їх під час наступного запуску.
Streamline folder (bin\x64) ||| Папка Streamline (bin\x64)
Unpacking... ||| Розпакування...
The mods folder could not be created: ||| Не вдалося створити папку модів:
Could not check: ||| Не вдалося перевірити:
Custom Runner ||| Власний ранер
Auto Update failed: ||| Помилка автооновлення:
Could not check for updates: ||| Не вдалося перевірити оновлення:
Failed to load: ||| Не вдалося завантажити:
Install failed:  ||| Не вдалося встановити: 
Loaded from ||| Завантажено з
Update failed: ||| Не вдалося оновити:
Custom Runner 1 ||| Власний ранер 1
Custom Runner 2 ||| Власний ранер 2
Custom Runner 3 ||| Власний ранер 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Готова збірка: «Встановити останню» або «Встановити стару» завантажує leila.exe. Нічого не збирається.
Could not load the FoxHound releases: {0} ||| Не вдалося завантажити релізи FoxHound: {0}
(experimental) ||| (експериментальний)
(installed) ||| (встановлено)
No releases with a foxhound zip were found. ||| Не знайдено релізів із zip FoxHound.
Choose a FoxHound release to download: ||| Виберіть реліз FoxHound для завантаження:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Встановити останню» завантажує найновішу стабільну версію FoxHound. «Встановити стару» дає змогу вибрати будь-який реліз, зокрема експериментальні.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Завантажує найновіший стабільний foxhound-windows-x64.zip. Експериментальні релізи не використовуються.
Pick any FoxHound release, including experimental ones. ||| Виберіть будь-який реліз FoxHound, зокрема експериментальні.
Darner Save ||| Збереження Darner
VIctory Based Runners Save ||| Збереження ранерів на основі VIctory
Darner Mods ||| Моди Darner
VIctory Based Runners Mods ||| Моди ранерів на основі VIctory
Works with the Victory based runners. ||| Працює з ранерами на основі Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Папки збережень ще немає. Запустіть ранер на основі Victory один раз; папка створиться автоматично.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Лаунчер створює її, якщо її немає. Папку тут змінити не можна.
Recommended Runners for now ||| Рекомендовані ранери наразі
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Встановлення модів
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| Очистити всі моди
Darner Mods Folder ||| Папка модів Darner
VIctory Based Runners Mods Folder ||| Папка модів ранерів на основі VIctory
Not installed for any runner. ||| Не встановлено для жодного ранера.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Попередження: за моди в цьому списку відповідають їхні автори. Самостійно перевірте сторінку GitHub і переконайтеся, що довіряєте моду, перш ніж встановлювати чи оновлювати його. Цей лаунчер не перевіряє їх на безпечність.
Working... ||| Виконується...
Check manually added exe ||| Перевірити вручну доданий exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Виберіть darner.exe, який ви поклали самостійно. Він вважатиметься завантаженим; його версія показуватиметься як невідома.
Delete everything about darner ||| Видалити все, що стосується darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Видаляє darner.exe і папку darner у %LOCALAPPDATA% (налаштування, кеш, файли NVIDIA, збереження).
Stop the game before deleting darner. ||| Зупиніть гру перед видаленням darner.
There is nothing to delete yet. Install the runner first. ||| Поки що нічого видаляти. Спочатку встановіть ранер.
Wait until darner has finished. ||| Зачекайте, доки darner завершить роботу.
Choose the darner.exe you added yourself ||| Виберіть darner.exe, який ви додали самостійно
The file must be darner.exe. ||| Файл має називатися darner.exe.
Checking darner.exe against all releases... ||| Перевірка darner.exe за всіма релізами...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe вибрано. Примітка: у цій папці не знайдено game_scarlett_master.exe; darner має бути в папці гри.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Увімк.
On + Boost ||| Увімк. + Boost
UPSCALE ||| МАСШТАБУВАННЯ ЗОБРАЖЕННЯ
SERIES X INPUT (sets the DLSS mode) ||| ВХІД SERIES X (задає режим DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ВХІД SERIES S (задає режим DLSS)
SERIES X OUTPUT ||| ВИХІД SERIES X
SERIES S OUTPUT ||| ВИХІД SERIES S
Off (no DLSS) ||| Вимк. (без DLSS)
Off (no DLSS): 1280x720 ||| Вимк. (без DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (не підтримується на Series S)
Quality: 1280x720 ||| Якість: 1280x720
Balanced: 1113x626 ||| Баланс: 1113x626
Performance: 960x540 ||| Продуктивність: 960x540
Ultra Performance: 640x360 ||| Ультрапродуктивність: 640x360
1920x1080 (the game's) ||| 1920x1080 (як у грі)
2560x1440 (experimental) ||| 2560x1440 (експериментально)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (експериментально, картам з 8 ГБ може забракнути пам’яті)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Потрібен увімкнений DLSS або FSR 4 як тип генерації кадрів.
Get NVIDIA DLSS files ||| Отримати файли NVIDIA DLSS
Get AMD FSR files ||| Отримати файли AMD FSR
Open darner-settings.txt ||| Відкрити darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Попередньо завантажує шейдери один раз, лише для цього запуску, потім запускає гру.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Завантаження: кожна кнопка відкриває вікно, яке виконує команду Darner (darner get-dlss або darner get-fsr) і лишається відкритим, доки ви його не закриєте.
Pipeline / shared cache for Darner ||| Спільний кеш конвеєрів для Darner
Auto Save ||| Автозбереження
Re-Save ||| Повернути збереження
Darner Save folder ||| Папка збережень Darner
VIctory Based Runners Save folder ||| Папка збережень ранерів на основі VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Збереження з папки saves репозиторію GitHub. «Встановити» додає вибране збереження в Darner, у ранери на основі Victory або в обидва.
FPS and stats position ||| Розташування FPS і статистики
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| У якому куті розташовані рядок частоти кадрів і панель статистики. Виберіть той, де вони не закривають власні елементи гри, наприклад здоров’я (вгорі ліворуч) або гроші й набої (вгорі праворуч).
Top left ||| Вгорі ліворуч
Top right ||| Вгорі праворуч
Bottom left ||| Внизу ліворуч
Bottom right ||| Внизу праворуч
Stats panel transparency ||| Прозорість панелі статистики
How see-through the stats panel is. ||| Наскільки прозора панель статистики.
HDR (turn on Windows HDR first) ||| HDR (спочатку ввімкніть HDR у Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Увімк.: гра рендерить HDR відповідно до яскравості вашого екрана. Вимк.: SDR, як раніше.
Map key speed ||| Швидкість клавіш на мапі
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Наскільки сильно клавіші відхиляють стик на мапі та в меню, щоб WASD переміщували вибір повільніше. 1 — повна швидкість, як у грі. Клавіші під час ходьби не змінюються.
0.5 (default) ||| 0.5 (за замовчуванням)
1 (full) ||| 1 (повна)
Skip intro videos ||| Пропускати вступні відео
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Увімк.: пропускає логотипи та вступні відео на початку. Відео під час гри відтворюються.
Sharpen amount ||| Сила різкості
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Підвищує різкість зображення від DLSS перед малюванням інтерфейсу. Вище — різкіше. Лише з увімкненим DLSS.
Sharpener ||| Фільтр різкості
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS враховує краї. CAS також підвищує різкість дрібних текстур. CAS працює лише із зображенням 8-бітного кольору; інакше NIS.
Texture LOD bias ||| Зміщення LOD текстур
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Зміщення рівня деталізації текстур, що додається до семплерів, які створює гра. OFF — як у самій грі.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SOFT
Card reads game memory ||| Відеокарта читає пам’ять гри
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Увімк.: відеокарта читає частини пам’яті гри на місці, а не копію. Менше пам’яті ПК. Може бути повільніше або не працювати з деякими картами. Вимк.: копії, як раніше.
Off (copies) ||| Вимк. (копії)
Part ||| Частково
Part and buffers ||| Частково та буфери
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Встановити worldsmith.dll у:
Choose at least one runner. ||| Виберіть принаймні один ранер.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| ПОПЕРЕДЖЕННЯ: це попередження стосується ВСІХ модів у цьому списку. За моди відповідають їхні автори. Самостійно перевірте сторінку GitHub кожного мода й переконайтеся, що довіряєте йому, перш ніж встановлювати.
1. Get ReVIctory ||| 1. Отримайте ReVIctory
Launch ReVIctory ||| Запустити ReVIctory
Running... ||| Працює...
Choose a ReVIctory release to download: ||| Виберіть реліз ReVIctory для завантаження:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| «Встановити» завантажує victory.exe у вашу папку гри (задається в Налаштуваннях). «Запустити гру» запускає його; «Зупинити гру» завершує.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Спочатку вкажіть папку гри в Налаштуваннях. victory.exe завантажується в неї.
Delete victory.exe in folder ||| Видалити victory.exe у папці
Delete everything about ReVIctory ||| Видалити все, що стосується ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| СПІВВІДНОШЕННЯ СТОРІН (зображення Series X 1440p)
1.5. Get Community Fix ||| 1.5. Отримайте Community Fix
3. Game settings ||| 3. Налаштування гри
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Спільнотний патч/виправлення для larp.exe, але він не обов’язковий. Після звичайного оновлення ранера цей патч потрібно застосувати знову.
(Patch applied) ||| (Патч застосовано)
(Not applied, but not required) ||| (Не застосовано, але не обов’язково)
Install V ||| Встановити V
Delete Community fix ||| Видалити Community fix
Change game folder ||| Змінити папку гри
Change folder ||| Змінити папку
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Виберіть папку гри. Вона також стане папкою гри в Налаштуваннях, а game-dir.txt буде перезаписано.
Choose the game folder ||| Виберіть папку гри
Choose a fix release (newest first): ||| Виберіть реліз виправлення (спочатку найновіші):
Choose a CNF release to download: ||| Виберіть реліз CNF для завантаження:
Download the normal runner first: 1. Get the runner. ||| Спочатку завантажте звичайний ранер: 1. Отримайте ранер.
Not applied yet. Click Install V. ||| Ще не застосовано. Натисніть «Встановити V».
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Повертає звичайний larp.exe (larp-original.exe). Працює лише тоді, коли виправлення застосовано.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Не вдалося відкрити параметри запуску ({0}). Зміни не зберігатимуться, доки лаунчер не буде перезапущено.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Не вдалося прочитати параметри запуску ({0}). Зміни не зберігатимуться, доки лаунчер не буде перезапущено.
Launch options could not be read ({0}). The file was kept as {1}. ||| Не вдалося прочитати параметри запуску ({0}). Файл збережено як {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Файл параметрів запуску пошкоджено; його збережено як {0} і перезаписано.
Unknown error ||| Невідома помилка
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Пам’ять
Tools ||| Інструменти
Keyboard ||| Клавіатура
Gamepad ||| Геймпад
DualSense (native) ||| DualSense (нативно)
Left out ||| Пропущено
Run (slower, smears) ||| Виконувати (повільніше, розмиває)
Every frame ||| Щокадру
Every 4 frames ||| Кожні 4 кадри
0% (off) ||| 0% (вимк.)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
Backups ||| Резервні копії
Selected save ||| Вибране збереження
Search saves ||| Пошук збережень
Pick a save from the list ||| Виберіть збереження зі списку
100% (max) ||| 100% (макс.)
1 (off) ||| 1 (вимк.)
0 (off) ||| 0 (вимк.)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Збережено в {0}. FoxHound читає їх під час запуску. Ключі, яких ця сторінка не показує, лишаються без змін.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Налаштувань FoxHound ще немає. Запустіть Foxhound.exe один раз і виберіть його папку гри; тоді ці налаштування з’являться тут.
GPU: AMD ||| Відеокарта: AMD
GPU: Nvidia ||| Відеокарта: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Ваше поточне збереження залишено в резервній папці saves.old поруч із папкою saves для: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Відтепер ця резервна копія не змінюється, скільки б ви не встановлювали. Щоб повернути поточне збереження, натисніть «Повернути збереження».
VIctory Based Runners ||| Ранери на основі VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Ще немає victory.exe для видалення. Спочатку встановіть ранер.
{0} is not in the CNF folder. Install CNF again. ||| {0} немає в папці CNF. Встановіть CNF знову.
Delete everything in the mods folder of {0}? ||| Видалити все в папці модів {0}?
Some files could not be deleted: ||| Деякі файли не вдалося видалити:
Frame-rate cap ||| Обмеження частоти кадрів
Upscaler ||| Апскейлер
Upscaler mode ||| Режим апскейлера
Upscaler sharpening ||| Різкість апскейлера
Frame generator ||| Генератор кадрів
Texture detail ||| Деталізація текстур
Render scale (title's) ||| Масштаб рендерингу (гри)
Temporal anti-aliasing ||| Темпоральне згладжування
Motion blur ||| Розмиття в русі
Motion blur limit ||| Межа розмиття в русі
Motion blur scale ||| Масштаб розмиття в русі
Gamma ||| Гамма
Sync interval ||| Інтервал синхронізації
Desired frame rate ||| Бажана частота кадрів
Sun shadow quality ||| Якість тіней від сонця
Global illumination quality ||| Якість глобального освітлення
Graphics quality preset ||| Пресет якості графіки
Lighting quality ||| Якість освітлення
Local shadow quality ||| Якість локальних тіней
Mirror quality ||| Якість дзеркал
Particle quality ||| Якість частинок
Reflection quality ||| Якість відбиттів
Subsurface scattering ||| Підповерхневе розсіювання
Tessellation ||| Тесселяція
Texture quality ||| Якість текстур
Volumetrics quality ||| Якість об’ємних ефектів
Water quality ||| Якість води
Asynchronous compute ||| Асинхронні обчислення
Light through thin surfaces ||| Світло крізь тонкі поверхні
Ray-tracing structure quality ||| Якість структур трасування променів
Damage models ||| Моделі пошкоджень
Decal quality ||| Якість декалей
Decoration texture shift ||| Зсув текстур декорацій
Deep surface quality ||| Якість глибоких поверхонь
Sun screen-space shadows ||| Екранні тіні від сонця
Fur display quality ||| Якість відображення хутра
Grass detail distance ||| Дальність деталізації трави
Hair memory budget ||| Бюджет пам’яті для волосся
Hair simulation quality ||| Якість симуляції волосся
Object detail distance ||| Дальність деталізації об’єктів
Texture distance, all ||| Дальність текстур, усі
Texture distance, high mat ||| Дальність текстур, високі матеріали
Texture distance, medium mat ||| Дальність текстур, середні матеріали
Texture distance, low mat ||| Дальність текстур, низькі матеріали
Texture distance, buildings ||| Дальність текстур, будівлі
Texture distance, objects ||| Дальність текстур, об’єкти
Texture distance, HD models ||| Дальність текстур, HD-моделі
Texture distance, lone HD ||| Дальність текстур, окремі HD
Texture distance, distant ||| Дальність текстур, віддалені
Texture distance, far 1 ||| Дальність текстур, далекі 1
Texture distance, far 2 ||| Дальність текстур, далекі 2
Texture distance, far 3 ||| Дальність текстур, далекі 3
Texture distance, far 4 ||| Дальність текстур, далекі 4
Small object cull size ||| Розмір відсікання дрібних об’єктів
Texture upgrades a frame ||| Покращень текстур за кадр
Texture streaming quality ||| Якість стримінгу текстур
Lens flare resolution shift ||| Зсув роздільності відблисків
People texture limit ||| Ліміт текстур людей
People props texture limit ||| Ліміт текстур реквізиту людей
Parallax occlusion quality ||| Якість паралакс-оклюзії
Ray-traced sun shadows ||| Тіні від сонця з трасуванням
Ray-traced local shadows ||| Локальні тіні з трасуванням
Ray-traced distant lights ||| Віддалені джерела світла з трасуванням
Ray-traced moving shadows ||| Рухомі тіні з трасуванням
See-through shadow quality ||| Якість тіней від прозорих поверхонь
Tinted see-through shadows ||| Кольорові тіні від прозорих поверхонь
Grass shadows ||| Тіні від трави
Long shadows ||| Довгі тіні
Particle shadows ||| Тіні від частинок
Soft shadows ||| М’які тіні
Sharpening strength (adv.) ||| Сила різкості (розш.)
Screen-space samples ||| Екранні семпли
Transfer queues ||| Черги передавання
Tree quality ||| Якість дерев
Tree tessellation ||| Тесселяція дерев
Imposter quality ||| Якість імпостерів
Vehicle detail bias ||| Зміщення деталізації транспорту
Vehicle texture limit ||| Ліміт текстур транспорту
High-detail vehicles ||| Високодеталізований транспорт
Volumetric lighting quality ||| Якість об’ємного освітлення
Volumetric full resolution ||| Об’ємні ефекти в повній роздільності
Water lighting quality ||| Якість освітлення води
Water reflection width ||| Ширина відбиття води
Water reflection height ||| Висота відбиття води
Water screen-space reflection ||| Екранні відбиття на воді
Water simulation quality ||| Якість симуляції води
Water wave simulation ||| Симуляція хвиль
Water tessellation ||| Тесселяція води
Weapon texture limit ||| Ліміт текстур зброї
Height-map shadow quality ||| Якість тіней карти висот
Map multisampling ||| Мультисемплінг мапи
Variable-rate shading ||| Змінна частота затінення
Time-of-day quality ||| Якість зміни часу доби
Texture level bias ||| Зміщення рівня текстур
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Вихідний розмір, у якому рендерить гра: її вікно, задні буфери та цілі, розмір яких залежить від виходу (розмір рендерингу — його частина). Діє з наступного запуску (гра створює вікно та задні буфери цього розміру один раз, під час запуску).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Скільки кадрів на секунду намагається видавати гра: інтервал кадру, який вона запитує, і найменший крок її ігрового годинника. Діє одразу.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Чим масштабується зображення: NVIDIA DLSS або AMD FSR (FSR 4 на картах AMD, що його мають, інакше FSR 3.1) замість власного масштабування гри, яке рендерить у двох третинах вихідного розміру (вимк.). Діє одразу: гра заново створює ресурси рендерера.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Розмір рендерингу під час масштабування DLSS або FSR, кожна сторона як частка вихідної: якість 0.667, баланс 0.58, продуктивність 0.5, ультрапродуктивність 0.333, до найближчого кратного 16 пікселям. Діє одразу: гра заново створює ресурси рендерера.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Різкість масштабованого зображення: власна різкість FSR з FSR, NVIDIA Image Scaling з DLSS, немає з власним масштабуванням гри. Власна різкість гри ніколи не працює разом з апскейлером. Діє одразу.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Зображення, що генеруються між кадрами гри: одне, два або три на кожен (від 2x до 4x; FSR створює одне). Потрібне масштабування DLSS або FSR. Діє одразу.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Що генерує зображення між кадрами гри: генерація кадрів NVIDIA DLSS або AMD FSR. Будь-яка працює з будь-яким апскейлером. Діє одразу.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Драйвер починає ігровий такт кожного кадру якомога пізніше, коли карта може прийняти кадр, тож дії геймпада видно швидше. Boost також тримає карту на найвищій частоті. Карти NVIDIA. Діє одразу.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Текстури, що стримінгуються, на один-два рівні грубіші, ніж запитує гра, на будь-якій відстані: кожен рівень нижче забирає приблизно три чверті пам’яті найближчих текстур на карті. Для карти, пам’ять якої заповнюється (рядок VRAM на панелі, F9). Діє одразу.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Темпоральне згладжування гри: 0 вимикає його, більше 0 — вмикає (1 — типове значення гри). Діє одразу: гра заново створює ресурси рендерера.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Найдовше розмиття, межа довжини розмиття в русі (типове значення гри — 16). Діє одразу.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Сила розмиття в русі, множник його довжини (типове значення гри — 1). Діє одразу.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Оновлень дисплея на кадр; задає частоту кадрів лише тоді, коли обмеження частоти кадрів дорівнює 0. Діє одразу: гра заново створює ресурси рендерера.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Якість тіней від сонця. Діє одразу: гра заново створює ресурси рендерера.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Якість глобального освітлення. Діє одразу: гра заново створює ресурси рендерера.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Номер графічного пресету гри; місця, де він читається, не знайдено. Діє одразу.
Quality of the lighting. Takes effect at once. ||| Якість освітлення. Діє одразу.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Якість дзеркальних відбиттів. Діє одразу: гра заново створює ресурси рендерера.
Quality of particles. Takes effect at once. ||| Якість частинок. Діє одразу.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Якість відбиттів. Діє одразу: гра заново створює ресурси рендерера.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Якість підповерхневого розсіювання (шкіра тощо). Діє одразу: гра заново створює ресурси рендерера.
Tessellation level. Takes effect at once. ||| Рівень тесселяції. Діє одразу.
Texture quality; no reader of it was found. Takes effect at once. ||| Якість текстур; місця, де вона читається, не знайдено. Діє одразу.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Якість об’ємних ефектів (туман, промені світла). Діє одразу.
Quality of water. Takes effect at once. ||| Якість води. Діє одразу.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Якість світла крізь тонкі поверхні (листя, тканина). Діє одразу.
Quality of the ray-tracing structures. Takes effect at once. ||| Якість структур трасування променів. Діє одразу.
Damage models of vehicles and objects. Takes effect at once. ||| Моделі пошкоджень транспорту та об’єктів. Діє одразу.
Quality of decals. Takes effect at once. ||| Якість декалей. Діє одразу.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Якість глибоких поверхонь (сніг, бруд, пісок, що деформуються). Діє одразу: гра заново створює ресурси рендерера.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Якість екранних тіней від сонця. Діє одразу.
Quality of fur. Takes effect at once. ||| Якість хутра. Діє одразу.
Distance scale of grass detail. Takes effect at once. ||| Масштаб дальності деталізації трави. Діє одразу.
Memory budget of hair on the card. Takes effect at once. ||| Бюджет пам’яті карти для волосся. Діє одразу.
Quality of the hair simulation. Takes effect at once. ||| Якість симуляції волосся. Діє одразу.
Distance scale of object detail. Takes effect at once. ||| Масштаб дальності деталізації об’єктів. Діє одразу.
Size under which small objects are not drawn. Takes effect at once. ||| Розмір, менше якого дрібні об’єкти не малюються. Діє одразу.
Quality of texture streaming. Takes effect at once. ||| Якість стримінгу текстур. Діє одразу.
Quality of parallax occlusion mapping. Takes effect at once. ||| Якість паралакс-оклюзійного маппінгу. Діє одразу.
Ray-traced shadows of the sun. Takes effect at once. ||| Тіні від сонця з трасуванням променів. Діє одразу.
Ray-traced shadows of local lights. Takes effect at once. ||| Тіні від локальних джерел світла з трасуванням променів. Діє одразу.
Ray-traced shadows of distant lights. Takes effect at once. ||| Тіні від віддалених джерел світла з трасуванням променів. Діє одразу.
Ray-traced shadows of moving objects. Takes effect at once. ||| Тіні від рухомих об’єктів з трасуванням променів. Діє одразу.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Якість тіней від прозорих поверхонь. Діє одразу.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Кольорові тіні від прозорих поверхонь. Діє одразу.
Quality of grass shadows. Takes effect at once. ||| Якість тіней від трави. Діє одразу.
Long shadows. Takes effect at once. ||| Довгі тіні. Діє одразу.
Shadows of particles. Takes effect at once. ||| Тіні від частинок. Діє одразу.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| М’які тіні. Діє одразу: гра заново створює ресурси рендерера.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Семпли екранних відбиттів і оклюзії. Діє одразу.
Quality of trees. Takes effect at once. ||| Якість дерев. Діє одразу.
Tessellation of trees. Takes effect at once. ||| Тесселяція дерев. Діє одразу.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Якість імпостерів (пласких замінників далеких об’єктів). Діє одразу.
Detail bias of vehicles. Takes effect at once. ||| Зміщення деталізації транспорту. Діє одразу.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Якість освітлення об’ємних ефектів. Діє одразу: гра заново створює ресурси рендерера.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Якість освітлення води. Діє одразу: гра заново створює ресурси рендерера.
Width of the water reflection. Takes effect at once. ||| Ширина відбиття води. Діє одразу.
Height of the water reflection. Takes effect at once. ||| Висота відбиття води. Діє одразу.
Screen-space reflections on water. Takes effect at once. ||| Екранні відбиття на воді. Діє одразу.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Якість симуляції води. Діє одразу: гра заново створює ресурси рендерера.
Quality of the water surface wave simulation. Takes effect at once. ||| Якість симуляції хвиль на поверхні води. Діє одразу.
Tessellation of water. Takes effect at once. ||| Тесселяція води. Діє одразу.
Quality of the world height-map shadows. Takes effect at once. ||| Якість тіней карти висот світу. Діє одразу.
Multisampling of the map. Takes effect at once. ||| Мультисемплінг мапи. Діє одразу.
Variable-rate shading. Takes effect at once. ||| Змінна частота затінення. Діє одразу.
Quality of the time-of-day effects. Takes effect at once. ||| Якість ефектів часу доби. Діє одразу.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Зміщення рівня текстур, задане вручну (менше 0 — різкіше, більше 0 — розмитіше). Діє одразу.
Screen effects ||| Екранні ефекти
Vignette ||| Віньєтка
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Власна віньєтка зображення. «Вимк.» прибирає її. «Увімк.» — як у грі. Потрібен перезапуск.
Aim and speed vignette ||| Віньєтка під час прицілювання та швидкості
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Темніша віньєтка під час прицілювання або швидкого руху. «Вимк.» прибирає її; вимірювання експозиції в ці моменти лишається без змін. «Увімк.» — як у грі. Потрібен перезапуск.
Dark screen edges ||| Темні краї екрана
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Затемнення вгорі, внизу та з боків. «Вимк.» прибирає його. «Увімк.» — як у грі. Потрібен перезапуск.
Screen overlay ||| Накладення на екран
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Повноекранна текстура поверх зображення. «Вимк.» прибирає її. «Увімк.» — як у грі. Потрібен перезапуск.
Lens flare ||| Відблиски об’єктива
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Відблиски об’єктива. «Вимк.» прибирає їх. Патчить виконуваний файл 1.0.2.1; іншу збірку не змінює. «Увімк.» — як у грі. Потрібен перезапуск.
Depth of field ||| Глибина різкості
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Розмиття того, що ближче або далі від фокуса. «Вимк.» прибирає його. «Увімк.» — як у грі. Потрібен перезапуск.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Трасування променів гри: світло, тіні, відбиття. Вимк.: його замінює оцінка освітлення. Програмне: власне трасування променів гри, повільніше й потребує більше відеопам’яті. Апаратне: промені працюють на ядрах трасування променів відеокарти. Експеримент.
Hardware ||| Апаратне
Software ||| Програмне
Installing {0}... ||| Встановлення {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} записано в settings.ini.
Installed for: {0} ||| Встановлено для: {0}
Update available: {0} ||| Доступне оновлення: {0}
Latest version: {0} ||| Остання версія: {0}
Up to date ({0}). ||| Актуальна версія ({0}).
Installed: {0}. Update available: {1}. ||| Встановлено: {0}. Доступне оновлення: {1}.
Installed: {0} (up to date). ||| Встановлено: {0} (актуальна версія).
Latest release: {0}. Click Install to download it. ||| Останній реліз: {0}. Натисніть «Встановити», щоб завантажити.
Input: {0} ||| Вхід: {0}
Output: {0} ||| Вихід: {0}
■  Stop Game ||| ■  Зупинити гру
Updated ||| Оновлено
Updated: {0} ||| Оновлено: {0}
1 level down ||| На 1 рівень нижче
2 levels down ||| На 2 рівні нижче
boost ||| boost
full ||| повна
ultra ||| ультра
{0}  (experimental) ||| {0}  (експериментальний)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Очищено. Кнопки цього власного ранера вимкнено, доки не вказано URL GitHub.
Saved: {0} ||| Збережено: {0}
This runner has no console selection. ||| Цей ранер не має вибору консолі.
the latest release has no darner.exe. ||| в останньому релізі немає darner.exe.
the latest release has no {0}. ||| в останньому релізі немає {0}.
the latest release has no {0}. Use the Releases page. ||| в останньому релізі немає {0}. Скористайтеся сторінкою релізів.
Foxhound.exe was not found in the zip. ||| Foxhound.exe не знайдено в zip-архіві.
Installed in {0} ||| Встановлено в {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Встановлена версія невідома. Останній реліз: {0}. Натисніть «Встановити», щоб отримати його.
Add variable ||| Нова змінна
No GitHub URL set yet. Set it in Custom Runners above. ||| URL GitHub ще не вказано. Вкажіть його в розділі «Власні ранери» вище.
Exe runs ||| Exe запускається
First frame ||| Перший кадр
Main menu ||| Головне меню
In the world ||| У світі
Playable ||| Іграбельно
Complete ||| Завершено
Groundwork ||| Основа
RT on ||| RT увімк.
RT off ||| RT вимк.
{n0} testers · {n1} with evidence ||| Тестувальників: {n0} · з доказами: {n1}
All files ||| Усі файли
1080p class: Series S (lightest) ||| Клас 1080p: Series S (найлегший)
1440p: Series X (tested) ||| 1440p: Series X (перевірено)
4K: Series X profile ||| 4K: профіль Series X
Fullscreen (borderless) ||| Повноекранний (без рамки)
Borderless window ||| Вікно без рамки
Window with a title bar ||| Вікно із заголовком
30 fps (the title's own) ||| 30 fps (як у грі)
60 fps (experimental) ||| 60 fps (експериментально)
Detail on demand ||| Деталізація на вимогу
All detail loaded ||| Уся деталізація завантажена
Normal ||| Звичайний
Above normal ||| Вище звичайного
Profile 1 ||| Профіль 1
Profile 2 ||| Профіль 2
Profile 3 ||| Профіль 3
Profile 4 ||| Профіль 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Власний розмір рендерингу гри як частка вихідного розміру; під час масштабування DLSS або FSR використовується їхній розмір. Діє одразу: гра заново створює ресурси рендерера.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Якість тіней від локальних джерел світла. Діє одразу: гра заново створює ресурси рендерера.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Дозволяє грі виконувати роботу в черзі асинхронних обчислень. Діє одразу.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Роздільність текстур декорацій як зсув униз на степінь двійки. Діє одразу: гра заново створює ресурси рендерера.
Texture detail distance scale, all textures. Takes effect at once. ||| Масштаб дальності деталізації текстур, усі текстури. Діє одразу.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Масштаб дальності деталізації текстур, високодеталізовані матеріали. Діє одразу.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Масштаб дальності деталізації текстур, середньодеталізовані матеріали. Діє одразу.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Масштаб дальності деталізації текстур, низькодеталізовані матеріали. Діє одразу.
Texture detail distance scale, buildings. Takes effect at once. ||| Масштаб дальності деталізації текстур, будівлі. Діє одразу.
Texture detail distance scale, objects. Takes effect at once. ||| Масштаб дальності деталізації текстур, об’єкти. Діє одразу.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Масштаб дальності деталізації текстур, високодеталізовані моделі. Діє одразу.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Масштаб дальності деталізації текстур, високодеталізовані моделі без батьківського об’єкта. Діє одразу.
Texture detail distance scale, distant models. Takes effect at once. ||| Масштаб дальності деталізації текстур, віддалені моделі. Діє одразу.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Масштаб дальності деталізації текстур, далекі моделі, рівень 1. Діє одразу.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Масштаб дальності деталізації текстур, далекі моделі, рівень 2. Діє одразу.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Масштаб дальності деталізації текстур, далекі моделі, рівень 3. Діє одразу.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Масштаб дальності деталізації текстур, далекі моделі, рівень 4. Діє одразу.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Максимум покращень деталізації текстур, які стример робить за кадр. Діє одразу.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Роздільність відблисків об’єктива як ділення екрана на степінь двійки. Діє одразу.
Highest texture quality of people. Takes effect at once. ||| Найвища якість текстур людей. Діє одразу.
Highest texture quality of people's props. Takes effect at once. ||| Найвища якість текстур реквізиту людей. Діє одразу.
Lets the title use its transfer queues. Takes effect at once. ||| Дозволяє грі використовувати черги передавання. Діє одразу.
Highest texture quality of vehicles. Takes effect at once. ||| Найвища якість текстур транспорту. Діє одразу.
Vehicles in high detail at once. Takes effect at once. ||| Скільки транспорту одночасно у високій деталізації. Діє одразу.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching об’ємних ефектів у необмеженій роздільності. Діє одразу: гра заново створює ресурси рендерера.
Highest texture quality of weapons. Takes effect at once. ||| Найвища якість текстур зброї. Діє одразу.
  by ReTerryDavis |||   від ReTerryDavis
  by readmet3xt-lab |||   від readmet3xt-lab
  by recklessfish |||   від recklessfish
Top 10 of The race, from  ||| Топ-10 перегонів, дані з 
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Розмиття в русі гри. Діє одразу: гра заново створює ресурси рендерера.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Гамма зображення, 2.4 за типового значення гри 15 (gamma x 0.0533 + 1.6). Діє одразу.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Частота кадрів, яку гра зберігає поряд з обмеженням; місця, де вона читається, не знайдено. Діє одразу.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Друга сила різкості, з розширеної частини; місця, де вона читається, не знайдено. Діє одразу.
Installed in {0} (release {1}) ||| Встановлено в {0} (реліз {1})
Only Install "Update" if you have a full build! ||| Встановлюйте «Оновлення», лише якщо у вас повна збірка!
Export/Import Save ||| Експорт/імпорт збереження
Export Save ||| Експортувати збереження
Import Save ||| Імпортувати збереження
Choose the runner whose save you want to export. ||| Виберіть ранер, збереження якого хочете експортувати.
No installed runner has a saves folder yet. ||| Жоден встановлений ранер ще не має папки збережень.
Exported {0}. ||| Експортовано {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Не вибирайте підпапку або батьківську папку папки saves. Потрібно вибрати саму папку saves.
Name this save ||| Назвіть це збереження
Give the save a name: ||| Дайте збереженню назву:
A save with this name already exists. ||| Збереження з такою назвою вже існує.
Imported {0}. ||| Імпортовано {0}.
Export failed: {0} ||| Не вдалося експортувати: {0}
Import failed: {0} ||| Не вдалося імпортувати: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Папка має називатися «saves». Виберіть саму папку saves.
The name contains characters that are not allowed in a file name. ||| Назва містить символи, недопустимі в імені файлу.
Choose folder ||| Вибрати папку
MFG Unlocker for Nvidia ||| MFG Unlocker для Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Розблоковує Multi Frame Generation для карт Nvidia. НЕ працює на картах AMD!
Install MFG Unlocker into: ||| Встановити MFG Unlocker у:
Could not read the MFG Unlocker release page: {0} ||| Не вдалося прочитати сторінку релізу MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| У найновішому релізі немає zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Не вдалося прочитати релізи MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Не знайдено релізу MFG Unlocker із zip.
Choose an MFG Unlocker version to download: ||| Виберіть версію MFG Unlocker для завантаження:
Install an older MFG Unlocker ||| Встановити старішу версію MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Видалити MFGUnlocker.dll з: {0}? Інші моди не зачіпаються.
Could not install MFG Unlocker: {0} ||| Не вдалося встановити MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| У zip немає MFGUnlocker.dll.
(newest) ||| (найновіший)
Pipeline / shared cache for CNF ||| Спільний кеш конвеєрів для CNF
Pipeline / shared cache for Original CNF ||| Спільний кеш конвеєрів для Original CNF
Pipeline / shared cache for Larpcity ||| Спільний кеш конвеєрів для Larpcity
Pipeline / shared cache for Larp-AMD ||| Спільний кеш конвеєрів для Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Показувати ваш статус Americas Launcher у Discord, поки лаунчер відкритий.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Показувати назву активної збірки в Discord, поки запущена гра. Вимкніть, щоб показувалося лише GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Якщо «Безпека Windows» попереджає про Original CNF, залиште файл заблокованим. Перевірте джерело завантаження й перед запуском попросіть розробників раннера розглянути попередження.
Mods for CNF may not work yet. This has not been tested. ||| Моди для CNF можуть поки не працювати. Це не перевірялося.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Лаунчер створює її, якщо її немає. Папку тут змінити не можна.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Ще не знайдено. Запустіть CNF один раз, щоб створилася папка data\TITLE_ID\saves, потім натисніть «Перезавантажити».
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Ще не знайдено. Запустіть CNF один раз, щоб створилася папка data\TITLE_ID, потім знову відкрийте цю сторінку.
Play Series S ||| Грати Series S
Play Series X ||| Грати Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Тут адреси ранерів на GitHub. Натисніть ранер, щоб відкрити його сторінку в браузері.
Which runner's saves do you want to bring back? ||| Збереження якого ранера ви хочете повернути?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Ще немає резервної копії saves.old для повернення. Копія створюється, коли ви вперше натискаєте «Встановити».
Restore the original saves for {0}? ||| Відновити початкові збереження для {0}?
The oldest backup is from {0}. ||| Найстарішу резервну копію створено {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Поточні збереження буде переміщено до папки saves.replaced. Вони замінять попередню копію, якщо вона там є.
Re-Saved: {0}. ||| Збереження повернуто: {0}.
Installed {0} into {1}. ||| {0} встановлено в {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Спочатку запустіть {0} один раз, щоб створилася його папка збережень (data\<TITLE_ID>\saves). Туди нічого не встановлено.
Choose a save in the list first. ||| Спочатку виберіть збереження в списку.
Loading saves... ||| Завантаження збережень...
No saves in the list yet. ||| У списку ще немає збережень.
Wait until CNF has finished. ||| Зачекайте, доки CNF завершить роботу.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Спочатку вкажіть папку гри в Налаштуваннях. Вона записується в game-dir.txt.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| «Встановити» завантажує larp.zip, розпаковує його і записує game-dir.txt з вашою папкою гри. «Грати» запускає series-s.cmd або series-x.cmd.
Downloads the newest larp.zip. ||| Завантажує найновіший larp.zip.
Different build ||| Інша збірка
Installed build: {0}. Use Install to switch to {1}. ||| Установлено збірку {0}. Натисніть «Установити», щоб перейти на {1}.
Install save ||| Встановити збереження
(applied) ||| (застосовано)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Буде видалено victory.exe і всю папку {0}, зокрема її налаштування, кеш і збереження. Продовжити?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Буде видалено darner.exe і всю папку {0}, зокрема її налаштування, кеш, файли NVIDIA і всі збереження Darner. Продовжити?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Видалити ViceX-Darner (vicex.dll і папку vicex) з: {0}? Інші моди не зачіпаються.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Видалити worldsmith.dll з: {0}? Інші моди не зачіпаються.
Could not check for updates (offline?). ||| Не вдалося перевірити оновлення (немає мережі?).
Could not check the release page: {0} ||| Не вдалося перевірити сторінку релізу: {0}
Could not delete everything about ReVIctory: {0} ||| Не вдалося видалити все, що стосується ReVIctory: {0}
Could not delete everything about darner: {0} ||| Не вдалося видалити все, що стосується darner: {0}
Could not delete everything: {0} ||| Не вдалося видалити все: {0}
Could not delete victory.exe: {0} ||| Не вдалося видалити victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Не вдалося встановити ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Не вдалося встановити World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Не вдалося завантажити релізи CNF: {0}
Could not load the ReVIctory releases: {0} ||| Не вдалося завантажити релізи ReVIctory: {0}
Could not load the fix releases: {0} ||| Не вдалося завантажити релізи виправлення: {0}
Could not load the other releases from the release page: {0} ||| Не вдалося завантажити інші релізи зі сторінки релізу: {0}
Could not load the saves list: {0} ||| Не вдалося завантажити список збережень: {0}
Could not make the saves.old backup: {0} ||| Не вдалося створити резервну копію saves.old: {0}
Could not open the file: {0} ||| Не вдалося відкрити файл: {0}
Could not read the CNF release page: {0} ||| Не вдалося прочитати сторінку релізу CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Не вдалося прочитати сторінку релізу ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Не вдалося прочитати сторінку релізу World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Не вдалося прочитати релізи виправлення: {0}
Could not start Foxhound.exe: {0} ||| Не вдалося запустити Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Не вдалося запустити darner.exe: {0}
Re-Save failed: {0} ||| Не вдалося повернути збереження: {0}
Failed to delete Darner cache: {0} ||| Не вдалося видалити кеш Darner: {0}
Failed to delete the CNF cache: {0} ||| Не вдалося видалити кеш CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Зміни одразу записуються в {0}. Деякі діють з наступного запуску.
Not written: {0} ||| Не записано: {0}
Install failed (is the game still running?): {0} ||| Не вдалося встановити (гра ще запущена?): {0}
Delete failed (is the game still running?): {0} ||| Не вдалося видалити (гра ще запущена?): {0}
Downloading larp.zip... ||| Завантаження larp.zip...
Downloading victory.exe... ||| Завантаження victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Завантажує найновіший leila.exe у вибрану вами папку.
Downloads the newest victory.exe. ||| Завантажує найновіший victory.exe.
Deletes the victory.exe in the game folder. ||| Видаляє victory.exe у папці гри.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Видаляє victory.exe і папку revictory у %LOCALAPPDATA% (налаштування, кеш, збереження).
Install darner.exe first (Install last or Install old). ||| Спочатку встановіть darner.exe («Встановити останню» або «Встановити стару»).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| «Встановити останню» завантажує найновіший victory.exe. «Встановити стару» дає змогу вибрати будь-який реліз.
No Windows fix was found in the releases. ||| У релізах не знайдено виправлення для Windows.
No darner.exe is in that folder yet. Click Install to download it there. ||| У цій папці ще немає darner.exe. Натисніть «Встановити», щоб завантажити його туди.
No releases with a larp.zip were found. ||| Не знайдено релізів із larp.zip.
No releases with a leila.exe were found. ||| Не знайдено релізів із leila.exe.
No releases with a victory.exe were found. ||| Не знайдено релізів із victory.exe.
Open Release ||| Відкрити реліз
Open this build's test report on portwatch-vi.xyz ||| Відкрити звіт про тести цієї збірки на portwatch-vi.xyz
Open this project's repository ||| Відкрити репозиторій цього проєкту
Opens portwatch-vi.xyz in your browser to report a test. ||| Відкриває portwatch-vi.xyz у браузері, щоб повідомити про тест.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Виберіть victory.exe, який ви поклали самостійно. Він вважатиметься завантаженим; якщо жоден реліз не збігається, його версія показуватиметься як невідома.
Pick an earlier release of leila.exe. ||| Виберіть попередній реліз leila.exe.
Pick any ReVIctory release. ||| Виберіть будь-який реліз ReVIctory.
Pick any release. ||| Виберіть будь-який реліз.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Виберіть папку, де лежить darner.exe (папку з exe-файлом гри). Нічого не завантажується.
Stop the game before deleting ReVIctory. ||| Зупиніть гру перед видаленням ReVIctory.
Stop the game before deleting victory.exe. ||| Зупиніть гру перед видаленням victory.exe.
The file must be victory.exe. ||| Файл має називатися victory.exe.
Wait until victory.exe has finished. ||| Зачекайте, доки victory.exe завершить роботу.
Choose the victory.exe you added yourself ||| Виберіть victory.exe, який ви додали самостійно
Checking victory.exe against all releases... ||| Перевірка victory.exe за всіма релізами...
Choose a release of leila.exe to download: ||| Виберіть реліз leila.exe для завантаження:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Виберіть папку для leila.exe (Leila налаштовує свою папку гри під час першого запуску)
Closest effort to playable ||| Найближча до іграбельності спроба
CNF Mods Folder ||| Папка модів CNF
CNF Save folder ||| Папка збережень CNF
Install "{0}" into: ||| Встановити «{0}» у:
Top 10 of The race, from ||| Топ-10 перегонів, дані з
The options of the game's F10 menu. Each change is written to settings.ini. ||| Параметри меню F10 гри. Кожна зміна записується в settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 показує панель продуктивності (частота й час кадру, пам’ять); F10 — меню налаштувань: апскейлер (DLSS або FSR) з режимом і різкістю, генерація кадрів (DLSS або FSR) і Reflex, які зберігаються до наступного запуску.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Лише перший запуск: CNF компілює шейдери — це може тривати десятки хвилин (повідомляють про 30–40 хв на карті з 16 ГБ); завантаження повільні, не закривайте гру. Якщо після компіляції екран лишається сірим/неактивним, один раз натисніть Enter у вікні гри.
FSR 4 (experimental) ||| FSR 4 (експериментально)
Graphical fidelity ||| Якість графіки
Memory use ||| Використання пам’яті
GPU: N/A ||| Відеокарта: н/д
Game executable (*.exe) ||| Виконуваний файл гри (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} малює вхідний розмір і масштабує його до вихідного.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} малює цей розмір і масштабує його до 1080p.
by {0} ||| від {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt ще не існує. Запустіть Darner один раз: гра створить його.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Не вдалося під’єднатися до git.gtahub.st. Можливо, сайт заблоковано у вашій мережі або він тимчасово недоступний. Перевірте підключення до інтернету (або спробуйте іншу мережу), потім повторіть спробу.
Check manually added CNF ||| Перевірити вручну доданий CNF
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Виберіть папку CNF-Larp, яку ви поклали самостійно. Тоді оновлення, спільний кеш і збереження використовуватимуть цю папку.
Move CNF folder ||| Перемістити папку CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Завантажує найновіший worldsmith.dll.
Original CNF Mods Folder ||| Папка модів Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Моди для Original CNF поки не працюють. Це не перевірялося.
Larpcity (Community) Mods Folder ||| Папка модів Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Папка модів усередині папки Community CNF-Larp. Лаунчер створює її, якщо її немає. Папку тут змінити не можна.
Larp-AMD Mods Folder ||| Папка модів Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Папка модів усередині папки Larp-AMD. Лаунчер створює її, якщо її немає. Папку тут змінити не можна.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Встановлює worldsmith.dll у вибрані вами ранери: Darner, ранери на основі VIctory, Vodka, Community CNF-Larp і Larp-AMD. Original CNF не входить.
Choose a World Smith Trainer VI version to download: ||| Виберіть версію World Smith Trainer VI для завантаження:
Install an older World Smith Trainer VI ||| Встановити старішу версію World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Не вдалося прочитати релізи World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Не знайдено релізу World Smith Trainer VI із worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Папка збережень Original CNF
Larpcity (Community) save folder ||| Папка збережень Larpcity (Community)
Phone photos ||| Фото з телефона
Export PNG ||| Експорт у PNG
No phone photos found. Choose the game's storage folder. ||| Фотографій не знайдено. Виберіть папку storage гри.
Cannot read this folder. Choose the game's storage folder. ||| Не вдалося прочитати папку. Виберіть папку storage гри.
Cannot read this photo. Try another file or refresh. ||| Не вдалося відкрити фото. Виберіть інший файл або оновіть список.
Could not export. Choose a new PNG file name. ||| Не вдалося експортувати. Виберіть нове ім’я для файлу PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Гра може не бачити файлів у вкладеній папці saves. Перш ніж щось змінювати, зробіть резервні копії обох папок.
Gimzzy save folder ||| Папка збережень Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Ще не знайдено. Запустіть Gimzzy один раз, щоб створилася папка data\TITLE_ID\saves, потім натисніть «Перезавантажити».
Achievements ||| Досягнення
Only IDs and progress recorded on this PC are available. ||| Доступні лише ідентифікатори та прогрес, записані на цьому комп’ютері.
Recorded {0} · Completed {1} ||| Записано {0} · Здобуто {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Локального прогресу ще немає. LarpCity версії 1.3.1 і попередніх версій не записує досягнення.
Some records could not be read. Check the data folder and refresh. ||| Не вдалося прочитати деякі записи. Перевірте папку даних і оновіть список.
Choose data folder ||| Вибрати папку даних
Larp-AMD save folder ||| Папка збережень Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично в папці CNF-Larp-Community: data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично в папці CNF-Larp-AMD: data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| «Встановити» завантажує zip-реліз з git.gtahub.st/github/iceboerg00--larp-amd, потім запускає configure.cmd у журналі нижче. «Грати» запускає series-s.cmd або series-x.cmd.
Original CNF ||| Original CNF
original CNF build ||| оригінальна збірка CNF
Community CNF-Larp ||| Community CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Спільнотний Larp для відеокарт AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| «Встановити» завантажує реліз nvidia-FULL або amd-FULL з github.com/larpcity/larp, потім запускає configure.cmd у журналі нижче. «Грати» запускає series-s.cmd або series-x.cmd.
Broken for now. It will be fixed later. ||| Поки що не працює. Це буде виправлено пізніше.
Please continue from the log below. ||| Будь ласка, продовжте в журналі нижче.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| «Встановити» завантажує larp.zip, розпаковує його, потім запускає configure.cmd у журналі нижче. «Грати» запускає series-s.cmd або series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Спочатку вкажіть папку гри в Налаштуваннях. configure.cmd запитує її першим питанням.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Завантажте його вручну й налаштуйте, вибравши папку CNF через значок шестерні вгорі праворуч.
(please extract the file from the zip) ||| (будь ласка, розпакуйте файл із zip)
Set default folder ||| Типова папка
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Знову використовувати стандартну папку CNF-Larp в AppData. Файли не переміщуються.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Перемістити всю папку CNF-Larp в інше місце. Тоді оновлення, спільний кеш і збереження використовуватимуть нове місце.
Choose the CNF-Larp folder ||| Виберіть папку CNF-Larp
Choose where to move CNF-Larp ||| Виберіть, куди перемістити CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Ця папка не схожа на CNF-Larp. Виберіть папку, що містить bin\larp.exe, series-s.cmd або series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Папку CNF-Larp буде переміщено в нове місце. Переміщення може зламати системні налаштування, що вказують на стару папку, наприклад ярлики або посилання. Продовжити обережно?
CNF is not installed here, so there is nothing to move. ||| CNF тут не встановлено, тож переміщувати нічого.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Папка з назвою CNF-Larp уже існує в {0}. Виберіть інше місце.
Could not move CNF-Larp: {0} ||| Не вдалося перемістити CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp переміщено в: {0}
Pick a place outside the CNF-Larp folder. ||| Виберіть місце поза папкою CNF-Larp.
Preparing the move... ||| Підготовка до переміщення...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Переміщення CNF-Larp: {0}% ({1} з {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично в папці CNF-Larp: data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Папка модів усередині папки CNF-Larp. Лаунчер створює її, якщо її немає. Папку тут змінити не можна.
Export/Import ▾ ||| Експорт/імпорт ▾
Export a save from this PC into a local zip, or import one back. ||| Експортуйте збереження з цього ПК у локальний zip або імпортуйте його назад.
Data is fetched live from ||| Дані завантажуються наживо з
A new release is available ({0} -> {1}). Click Install to update. ||| Доступний новий реліз ({0} -> {1}). Натисніть «Встановити», щоб оновити.
by ReTerryDavis ||| від ReTerryDavis
by TrustNo1-Coder ||| від TrustNo1-Coder
by recklessfish ||| від recklessfish
by readmet3xt-lab ||| від readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Please select the required information from the log. ||| Будь ласка, виберіть потрібну інформацію в журналі.
Choose the Game Folder and the Game Executable in Settings first. ||| Спочатку виберіть папку гри та exe-файл гри в Налаштуваннях.
A folder named {0} already exists in {1}. Pick another place. ||| Папка з назвою {0} уже існує в {1}. Виберіть інше місце.
Could not rename the folder to CNF-Larp: {0} ||| Не вдалося перейменувати папку на CNF-Larp: {0}
Setup completed. ||| Налаштування завершено.
Failed to delete the {0} cache: {1} ||| Не вдалося видалити кеш {0}: {1}
Wait until the CNF runner has finished, then delete it. ||| Зачекайте, доки ранер CNF завершить роботу, потім видаліть його.
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| Папка з назвою CNF-Larp уже існує в {0}. Спочатку перейменуйте або перемістіть її.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp скопійовано в {0}, і CNF тепер використовує цю папку. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| Видалити {0}? Усю його папку буде вилучено разом з усім, що в ній збережено.
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Додати локальну папку
CNF-Larp was copied to  ||| CNF-Larp скопійовано в 
Change Console ||| Змінити консоль
Controller Navigation: OFF ||| Навігація контролером: ВИМК.
Controller Navigation: ON ||| Навігація контролером: УВІМК.
Cool Start failed:  ||| Помилка «Чистого старту»: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| «Чистий старт» видалить усі встановлені ранери (Victory / XCL), кеш конвеєрів/шейдерів і скине локальні файли Americas Launcher.\n\nВи впевнені, що хочете почати з нуля?
Could not check the release page:  ||| Не вдалося перевірити сторінку релізу: 
Could not delete darner.exe:  ||| Не вдалося видалити darner.exe: 
Could not delete everything about ReVIctory:  ||| Не вдалося видалити все, що стосується ReVIctory: 
Could not delete everything about darner:  ||| Не вдалося видалити все, що стосується darner: 
Could not delete everything:  ||| Не вдалося видалити все: 
Could not delete the save: {0} ||| Не вдалося видалити збереження: {0}
Could not delete victory.exe:  ||| Не вдалося видалити victory.exe: 
Could not install World Smith Trainer VI:  ||| Не вдалося встановити World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Не вдалося завантажити інші релізи зі сторінки релізу: 
Could not make the saves.old backup:  ||| Не вдалося створити резервну копію saves.old: 
Could not move CNF-Larp:  ||| Не вдалося перемістити CNF-Larp: 
Could not move everything:  ||| Не вдалося перемістити все: 
Could not move the file:  ||| Не вдалося перемістити файл: 
Could not open browser:  ||| Не вдалося відкрити браузер: 
Could not open the file:  ||| Не вдалося відкрити файл: 
Could not open the folder:  ||| Не вдалося відкрити папку: 
Could not read the World Smith Trainer VI release page:  ||| Не вдалося прочитати сторінку релізу World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Не вдалося прочитати релізи World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Не вдалося перейменувати папку на CNF-Larp: 
Could not start darner.exe:  ||| Не вдалося запустити darner.exe: 
Delete everything in the mods folder of  ||| Видалити все в папці модів 
Delete the selected local save. GitHub saves cannot be deleted. ||| Видалити вибране локальне збереження. Збереження з GitHub видалити не можна.
Delete this local save? This cannot be undone. ||| Видалити це локальне збереження? Цю дію неможливо скасувати.
Delete worldsmith.dll from:  ||| Видалити worldsmith.dll з: 
Deleted {0}. ||| Видалено {0}.
Failed to delete Darner cache:  ||| Не вдалося видалити кеш Darner: 
Failed to delete pipeline cache:  ||| Не вдалося видалити кеш конвеєрів: 
Folders ||| Папки
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично в папці CNF-Larp: data\&lt;TITLE_ID&gt;\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично в папці CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично в папці CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Install failed:  ||| Не вдалося встановити: 
Launcher Language ||| Мова лаунчера
Move folder ||| Перемістити папку
Shared saves ||| Спільні збереження
Share progress across runners and keep each runner’s original saves. ||| Використовуйте спільний прогрес у різних раннерах, зберігаючи початкові збереження кожного з них.
Sharing with {0} ||| Спільний прогрес із {0}
Shared progress is kept. Turn on to resume or change runners. ||| Спільний прогрес збережено. Увімкніть спільний доступ, щоб продовжити або змінити раннери.
Shared save folder ||| Папка спільних збережень
View saves ||| Переглянути збереження
Choose runners ||| Виберіть раннери
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Виберіть принаймні два раннери для однієї гри. Усі збереження початкового раннера буде скопійовано.
Use compatible save versions. The launcher does not merge or convert saves. ||| Використовуйте сумісні версії збережень. Лаунчер не об’єднує та не перетворює збереження.
Start here ||| Почати звідси
Turn on ||| Увімкнути
Resume shared saves ||| Продовжити зі спільними збереженнями
Choose at least two runners. Progress made while sharing was off stays separate. ||| Виберіть принаймні два раннери. Прогрес, здобутий за вимкненого спільного доступу, залишиться окремо.
Resume ||| Продовжити
No readable saves ||| Немає доступних для читання збережень
Different game title. ||| Інша гра.
Start two runners for the same game and save in at least one of them. ||| Запустіть два раннери для однієї гри та створіть збереження хоча б в одному з них.
Last saved by {0} ||| Востаннє збережено в {0}
Unknown runner ||| Невідомий раннер
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Відновити початкові збереження кожного раннера? Спільний прогрес залишиться в цій папці.
Could not read shared saves. Check the folder and refresh. ||| Не вдалося прочитати спільні збереження. Перевірте папку й оновіть список.
Finish the interrupted move or restore before playing. ||| Перед грою завершіть перерване переміщення або відновлення.
Turn off sharing to finish restoring the original saves. ||| Вимкніть спільний доступ, щоб завершити відновлення початкових збережень.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows не вдалося змінити папку збережень для {0}. Закрийте вкладки Провідника та програми, які використовують папки збережень або їхні підпапки, і повторіть спробу.
Close the game and wait for save or folder operations to finish first. ||| Закрийте гру й дочекайтеся завершення операцій зі збереженнями або папками.
The selected runner folder or its shared link changed. ||| Папку вибраного раннера або її посилання на спільні збереження змінено.
A saved original already exists. ||| Копія початкових збережень уже існує.
Shared save backups ||| Резервні копії спільних збережень
Move back to the default folder ||| Повернути до стандартної папки
Move shared saves to this folder? ||| Перемістити спільні збереження до цієї папки?
Private saves and backup history will stay where they are. ||| Особисті збереження та історія резервних копій залишаться на місці.
Restore the shared backup from {0}? ||| Відновити спільну резервну копію від {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Спільний прогрес буде замінено для всіх підключених засобів запуску. Спочатку лаунчер перевірить резервну копію. Особисті збереження не зміняться.
Shared saves and the best independent save each get {0} backup slots. ||| Спільні збереження та найкраще окреме збереження мають по {0} слотів для резервних копій.
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense (USB або Bluetooth). Хрестовина або лівий стік — навігація, A/× — вибір, B/○ — назад, LB/RB або L1/R1 — зміна сторінки, Start/Options — швидкий запуск. Під час гри навігацію призупинено.
New ||| Нове
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Ще не знайдено. Запустіть CNF один раз, щоб створилася папка data\\TITLE_ID\\saves, потім натисніть «Перезавантажити».
Only local saves can be deleted. Saves from GitHub are not affected. ||| Видаляти можна лише локальні збереження. Збереження з GitHub це не зачіпає.
Open this runner's GitHub page in your browser. ||| Відкрити сторінку GitHub цього ранера в браузері.
Quit ||| Вийти
Re-Save brings back the saves from before Install for:  ||| «Повернути збереження» повертає збереження, що були до встановлення, для: 
Re-Save failed:  ||| Не вдалося повернути збереження: 
Select Version (+ Pre-Release) ||| Вибрати збірку (усі)
Show Runners Name: ON ||| Назва ранера: УВІМК.
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Показувати назву ранера в Discord, поки запущена гра. Вимкніть, щоб показувалося лише GTA VI.
Some files could not be deleted:\n ||| Деякі файли не вдалося видалити:\n
Stable Last ||| Остання стабільна
Start  ||| Запустити 
Streamline folder (bin\\x64) ||| Папка Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Вибрана тут версія консолі буде збережена, і наступні запуски одразу стартуватимуть на вибраній консолі. Цей параметр можна змінити пізніше в налаштуваннях угорі праворуч у «Швидкій грі».
The folder must be named \ ||| Папка має називатися \
This deletes darner.exe and the whole folder  ||| Буде видалено darner.exe і всю папку 
This deletes victory.exe and the whole folder  ||| Буде видалено victory.exe і всю папку 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Ця папка не схожа на CNF-Larp. Виберіть папку, що містить bin\\larp.exe, series-s.cmd або series-x.cmd.
Update Available ||| Доступне оновлення
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Ваше поточне збереження залишено в резервній папці saves.old поруч із папкою saves для: 
Your own extra arguments and environment variables for each runner. ||| Ваші власні додаткові аргументи та змінні середовища для кожного ранера.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe потрібно завантажити в папку, де лежать файли гри та exe-файл гри 
soon ||| незабаром
•  Adding OptiScaler will be available from the mod list. ||| •  Додавання OptiScaler стане доступним зі списку модів.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  Простіше налаштування: з’явиться посібник для початківців, щоб нові користувачі швидше розпочинали.
•  Larp-AMD in CNF ||| •  Larp-AMD у CNF
•  Larpcity in CNF ||| •  Larpcity у CNF
•  Original CNF in CNF ||| •  Original CNF у CNF
•  Quick Play will be more useful and better looking. ||| •  «Швидка гра» стане кориснішою та гарнішою.
•  The Mods section will be improved and its mod list expanded. ||| •  Розділ «Моди» буде покращено, а список модів розширено.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  Буде додано ранери Vodka, Larp-dilih і Gimzzy.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  Хочете нову мову в лаунчері? Надішліть запит на мову через посилання «Питання та запити» внизу ліворуч.
# Other
Delete winmm.dll from: {0}? Other mods are not touched. ||| Видалити winmm.dll з: {0}? Інші моди не зачіпаються.
# Newer launcher text that the other languages do not translate yet
Output ||| Вихід
Other ||| Інше
Mouse ||| Миша
Camera ||| Камера
Vehicle ||| Транспорт
Controller ||| Контролер
Bindings ||| Призначення
Other controls ||| Інші елементи керування
HUD and stats ||| HUD і статистика
On-screen indicators ||| Екранні індикатори
Performance panels ||| Панелі продуктивності
Small panel ||| Мала панель
Memory budgets ||| Бюджети пам’яті
Pipeline cache ||| Кеш конвеєрів
Upscaling ||| Масштабування
Detail ||| Деталізація
Frames ||| Кадри
Compatibility mods ||| Моди сумісності
Latency ||| Затримка
Shadows ||| Тіні
Textures ||| Текстури
Water and volumetrics ||| Вода та об’ємні ефекти
Untested: read by the title, their effect here is not known ||| Не перевірено: гра їх читає, але їхній вплив тут невідомий
Movement and interaction ||| Рух і взаємодія
Combat ||| Бій
Driving ||| Водіння
Aircraft ||| Літаки
Camera and puzzles ||| Камера та головоломки
D-pad and menus ||| Хрестовина та меню
Folder: {0} ||| Папка: {0}
Folder not found ||| Папку не знайдено
Build: {0} ||| Збірка: {0}
xbs_logo_480.png was not found in the Game Folder. ||| xbs_logo_480.png не знайдено в папці гри.
The game reads these changes at its next start. Title settings: {0} ||| Гра прочитає ці зміни під час наступного запуску. Налаштування гри: {0}
Windows HDR is off or unavailable on {0}. ||| Windows HDR вимкнено або недоступний на {0}.
{0} does not support HDR in its current configuration. ||| {0} не підтримує HDR у поточній конфігурації.
Windows display information is unavailable. Manual HDR settings are available. ||| Інформація про дисплей Windows недоступна. Доступні ручні налаштування HDR.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| «Встановити» завантажує реліз nvidia-FULL або amd-FULL з git.gtahub.st/gamingwithhomie69/larpcity, потім запускає configure.cmd у журналі нижче. «Грати» запускає series-s.cmd або series-x.cmd.
# The CNF (LarpCity) settings panel
Small ||| Малий
Classic PC (default) ||| Класичний ПК (за замовчуванням)
Modern PC ||| Сучасний ПК
Custom ||| Власний
Menu style ||| Стиль меню
Appearance of the F10 menu. ||| Вигляд меню F10.
Menu background transparency (%) ||| Прозорість фону меню (%)
Amount of the game visible behind the new menu. ||| Наскільки гру видно за новим меню.
Menu text size ||| Розмір тексту меню
Text and button size in the new menu. ||| Розмір тексту й кнопок у новому меню.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| Типова консоль для ранера. Кнопки лаунчера «Грати Series S» і «Грати Series X» вибирають відповідну консоль.
Window mode ||| Режим вікна
Window mode at startup. ||| Режим вікна під час запуску.
Stretch to the window ||| Розтягнути на вікно
Stretch the picture to fill the window. ||| Розтягнути зображення на все вікно.
Input mode ||| Режим введення
Automatic, mouse and keyboard, or gamepad. ||| Автоматично, миша й клавіатура або геймпад.
Button icons ||| Значки кнопок
Choose which button icons the game displays. ||| Виберіть, які значки кнопок показує гра.
DualSense adaptive triggers ||| Адаптивні тригери DualSense
Enable adaptive trigger effects on DualSense controllers. ||| Увімкнути ефекти адаптивних тригерів на контролерах DualSense.
DualSense trigger intensity ||| Сила тригерів DualSense
Force applied by DualSense adaptive triggers. ||| Зусилля адаптивних тригерів DualSense.
DualSense light bar ||| Світлова панель DualSense
Follow the game or use a fixed lightbar color. ||| Слідувати за грою або використовувати фіксований колір світлової панелі.
DualSense USB haptics ||| USB-вібровідгук DualSense
Send haptic audio to the USB controller. ||| Надсилати аудіо вібровідгуку на USB-контролер.
DualSense haptics gain ||| Підсилення вібровідгуку DualSense
Gain applied to the controller haptics. ||| Підсилення вібровідгуку контролера.
Frame generation pacing ||| Темп генерації кадрів
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| Виберіть темп LarpCity або Streamline для генерації кадрів NVIDIA.
Enable the installed multi-frame generation unlocker. ||| Увімкнути встановлений розблокувальник багатокадрової генерації.
Start-up advice ||| Поради під час запуску
Check memory speed and shader heap at startup. ||| Перевіряти швидкість пам’яті та купу шейдерів під час запуску.
Performance panel at start (F9) ||| Панель продуктивності під час запуску (F9)
Start with no panel, a small panel, or the medium panel. ||| Почати без панелі, з малою або із середньою панеллю.
Panels size ||| Розмір панелей
Size of the performance panel. ||| Розмір панелі продуктивності.
Panel corner ||| Кут панелі
Position of the performance panel. ||| Розташування панелі продуктивності.
Panel background ||| Фон панелі
Opacity of the panel background. ||| Непрозорість фону панелі.
Panel colour ||| Колір панелі
Truekeys for Vodka ||| Truekeys для Vodka
Color of the panel background. ||| Колір фону панелі.
Frame time and 1% low ||| Час кадру та 1% low
Show frame time and 1% low in the small performance panel. ||| Показувати час кадру та 1% low на малій панелі продуктивності.
Start the game once to generate its title settings. ||| Запустіть гру один раз, щоб створити її налаштування.
Could not read settings: {0} ||| Не вдалося прочитати налаштування: {0}
Turn on Windows HDR first. Applies at the next launch. ||| Спочатку ввімкніть HDR у Windows. Застосовується під час наступного запуску.
Enable HDR10 ||| Увімкнути HDR10
Game monitor ||| Монітор для гри
Move the game window to this display after launch and use its HDR brightness values. ||| Переміщувати вікно гри на цей дисплей після запуску й використовувати його значення яскравості HDR.
Peak luminance (nits) ||| Пікова яскравість (ніт)
HUD paper white (nits) ||| Білий для HUD (ніт)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| Windows заповнює це значення автоматично. Збережіть значення від {0} до {1}, щоб перевизначити його.
Use the current display value ||| Використати поточне значення дисплея
Could not save the monitor name: {0} ||| Не вдалося зберегти назву монітора: {0}
{0} · Windows HDR on ||| {0} · Windows HDR увімк.
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · Windows HDR увімк. · пік у Windows {1} ніт
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · Windows HDR увімк. · пік у Windows {1} ніт · білий SDR {2} ніт
{0} · Windows HDR on · Windows peak unavailable ||| {0} · Windows HDR увімк. · пік у Windows недоступний
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · Windows HDR увімк. · пік у Windows недоступний · білий SDR {1} ніт
Enter a whole number from {0} to {1}. ||| Введіть ціле число від {0} до {1}.
Active streaming budget: {0} MB (package) ||| Активний бюджет стримінгу: {0} МБ (пакет)
Active streaming budget: {0} MB (F10) ||| Активний бюджет стримінгу: {0} МБ (F10)
Active streaming budget: console default ||| Активний бюджет стримінгу: типовий для консолі
The Series S and X scripts take their frame-rate cap from options.ini. ||| Скрипти Series S і X беруть обмеження частоти кадрів з options.ini.
Package streaming budget (MB) ||| Бюджет стримінгу пакета (МБ)
Default uses the F10 streaming budget. ||| Типовий використовує бюджет стримінгу F10.
Used when the package budget is default. Choose default to clear the F10 override. ||| Використовується, коли бюджет пакета типовий. Виберіть «типовий», щоб скинути перевизначення F10.
The F10 streaming budget changed. Reopen settings. ||| Бюджет стримінгу F10 змінився. Відкрийте налаштування знову.
The installed launch.ps1 sets LARP_{0} to {1}. ||| Встановлений launch.ps1 задає LARP_{0} = {1}.
GPU memory budget (MiB) ||| Бюджет пам’яті GPU (МіБ)
1 to 1048576. Leave blank for the system budget. ||| Від 1 до 1048576. Залиште порожнім для системного бюджету.
Saved. ||| Збережено.
The saved game monitor ||| Збережений монітор для гри
{0} (runner default) ||| {0} (типовий для ранера)
{0} is unavailable. Using {1} until it reconnects. ||| {0} недоступний. Використовується {1}, доки він не під’єднається знову.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| LarpCity v1.3.0 повертається до SDR, поки Windows HDR вимкнено на його першому виході ({0}).
Larp (shader heap) ||| Larp (купа шейдерів)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| «Застосувати» прив’язує larp.exe до «{0}» і змінює купу для кожної програми, що використовує цей профіль.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| Профіль NVIDIA «{0}». Зміни застосовуються до кожної програми, що використовує цей профіль.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| «Застосувати» оновлює і «{0}», і «{1}». Зміни застосовуються до кожної програми, що використовує будь-який із цих профілів.
Move forward / Gas ||| Рух уперед / Газ
Move backward / Brake ||| Рух назад / Гальмо
Move left / Steer left ||| Рух ліворуч / Кермо ліворуч
Move right / Steer right ||| Рух праворуч / Кермо праворуч
Jump / Confirm (A) ||| Стрибок / Підтвердити (A)
Melee (X) ||| Ближній бій (X)
Crouch / Back (B) ||| Присісти / Назад (B)
Enter / Hijack (Y) ||| Сісти / Викрасти (Y)
Interact (D-pad Right) ||| Взаємодія (хрестовина праворуч)
Weapon wheel (LB) ||| Колесо зброї (LB)
Cover / Next inventory (RB) ||| Укриття / Наступний предмет (RB)
Sprint / Horn (LS) ||| Спринт / Клаксон (LS)
Look behind (RS) ||| Озирнутися (RS)
Focus / Special (LS+RS) ||| Фокус / Спецдія (LS+RS)
Pause / Menu (Start) ||| Пауза / Меню (Start)
Camera / View (Back) ||| Камера / Вигляд (Back)
D-pad Up (Phone) ||| Хрестовина вгору (телефон)
Shoot fallback (RT) ||| Резервна стрільба (RT)
Aim fallback (LT) ||| Резервне прицілювання (LT)
Driving handbrake (A) ||| Ручне гальмо (A)
Mouse -> Right stick ||| Миша -> правий стик
Walk (hold) ||| Ходьба (утримувати)
Horn (in vehicle) ||| Клаксон (у транспорті)
Radio / vehicle menu (in vehicle) ||| Радіо / меню транспорту (у транспорті)
Headlights (in vehicle) ||| Фари (у транспорті)
Puzzle drag: left stick (hold) ||| Перетягування в головоломці: лівий стик (утримувати)
Puzzle drag: right stick (R icon) ||| Перетягування в головоломці: правий стик (значок R)
Aircraft: throttle up / climb ||| Літак: більше тяги / набір висоти
Aircraft: throttle down / descend ||| Літак: менше тяги / зниження
Aircraft: yaw left (X) ||| Літак: рискання ліворуч (X)
Aircraft: yaw right (B) ||| Літак: рискання праворуч (B)
Aircraft: pitch forward (nose down) ||| Літак: тангаж уперед (ніс униз)
Aircraft: pitch back (nose up) ||| Літак: тангаж назад (ніс угору)
Aircraft: roll left ||| Літак: крен ліворуч
Aircraft: roll right ||| Літак: крен праворуч
Aircraft: fire (RB) ||| Літак: вогонь (RB)
Aircraft: landing gear (L3) ||| Літак: шасі (L3)
Additional melee key (X) ||| Додаткова клавіша ближнього бою (X)
Confirm (A) ||| Підтвердити (A)
Cancel (B) ||| Скасувати (B)
Pause (Start) ||| Пауза (Start)
Map (Start) ||| Мапа (Start)
Unknown controls profile. ||| Невідомий профіль керування.
This action accepts one key or mouse button. ||| Ця дія приймає одну клавішу або кнопку миші.
Bindings changed on disk. Reopen the settings and try again. ||| Призначення на диску змінилися. Відкрийте налаштування знову й повторіть спробу.
Enter a recognized key, record a key or mouse button, or enter none. ||| Введіть відому клавішу, запишіть клавішу або кнопку миші, або введіть none.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| Змінює профіль драйвера NVIDIA для larp.exe. Під час застосування зміни Windows запитує права адміністратора.
Apply ||| Застосувати
Reading NVIDIA driver profile... ||| Читання профілю драйвера NVIDIA...
Current: {0} MiB ||| Поточне: {0} МіБ
Current: driver default (512 MiB) ||| Поточне: типове для драйвера (512 МіБ)
Could not start LarpCity. ||| Не вдалося запустити LarpCity.
Choose the folder for FoxHound ||| Виберіть папку для FoxHound
Choose the folder with your game files and victory.exe ||| Виберіть папку з файлами гри та victory.exe
Choose the new folder ||| Виберіть нову папку
{0} already exists in that folder. Remove it or pick another folder. ||| {0} уже є в цій папці. Видаліть його або виберіть іншу папку.
Choose the new folder for FoxHound ||| Виберіть нову папку для FoxHound
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| Закрийте LarpCity, щоб зберегти керування тут, або змініть його в меню F10 гри.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| Встановлена версія LarpCity змінилася. Відкрийте налаштування знову, перш ніж зберігати призначення.
Controls profile ||| Профіль керування
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| «Класичний ПК» і «Сучасний ПК» застосовують пресети. Збереження зміненого призначення перемикає на «Власний» і зберігає інші призначення.
Enable mouse and keyboard ||| Увімкнути мишу та клавіатуру
Mouse sensitivity ||| Чутливість миші
Invert mouse Y axis ||| Інвертувати вісь Y миші
Invert mouse wheel ||| Інвертувати коліщатко миші
Auto-center the camera when driving ||| Автоцентрування камери під час водіння
Keyboard driving ||| Водіння з клавіатури
Walking speed ||| Швидкість ходьби
Left-click melee ||| Ближній бій лівою кнопкою
Aim-down-sights sensitivity ||| Чутливість під час прицілювання
Stick drag range ||| Діапазон перетягування стика
Mouse flight controls ||| Керування польотом мишею
The control changed on disk. Reopen settings. ||| Елемент керування змінився на диску. Відкрийте налаштування знову.
Used when Input mode is Auto. ||| Використовується, коли режим введення — «Авто».
Enter {0} from {1} to {2}. ||| Введіть {0} від {1} до {2}.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| Кожна зі вказаних клавіш або кнопок миші запускає цю дію. Розділяйте варіанти комами.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} Введіть none, щоб очистити.
Replace ||| Замінити
Record ||| Записати
Record a new binding. ||| Записати нове призначення.
Add key ||| Додати клавішу
Keep the current bindings and record another. ||| Залишити поточні призначення й записати ще одне.
Revert edit ||| Скасувати зміну
Restore this binding’s last saved keys. ||| Відновити останні збережені клавіші цього призначення.
Unsaved binding discarded. ||| Незбережене призначення скасовано.
Press a key or mouse button. Esc cancels. ||| Натисніть клавішу або кнопку миші. Esc — скасувати.
Press input… ||| Натисніть клавішу…
HDR10 output ||| Вихід HDR10
# Launcher 2.7.0
Load mods ||| Завантажувати моди
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| Завантажує всі DLL з папки модів Darner під час наступного запуску гри. Тримайте в цій папці лише моди, яким довіряєте.
Coming soon ||| Незабаром з’явиться
Runtime ||| Runtime-файли
Game ||| Гра
Game settings: to change the game's settings, press F10 in the game. ||| Налаштування гри: щоб змінити налаштування гри, натисніть F10 у грі.
Before you start the game, press Runtime and download the required files. ||| Перед запуском гри натисніть «Runtime-файли» й завантажте потрібні файли.
Default (the game's saved setting) ||| За замовчуванням (збережене налаштування гри)
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Завантажити runtime-файли (DLSS, Streamline, FSR, ...) поруч із vodka.exe.
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Вибрана тут версія консолі буде збережена, і наступні запуски одразу стартуватимуть на вибраній консолі. Цей параметр можна змінити пізніше в налаштуваннях угорі праворуч на картці «Швидка гра».
•  Vodka (Inside of Launch page) ||| •  Vodka (на сторінці «Запуск»)
•  Larpcity in Larp-CNF ||| •  Larpcity у Larp-CNF
•  Original CNF in Larp-CNF ||| •  Original CNF у Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD у Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  Інтерфейс буде повністю змінено на сучасніший.
•  Larp-dilih and Gimzzy runners will be added. ||| •  Буде додано ранери Larp-dilih і Gimzzy.
Vodka Save folder ||| Папка збережень Vodka
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Для Darner увімкніть моди, коли про це запитають під час встановлення. Також можна змінити «Завантажувати моди» в Налаштуваннях гри → Інші налаштування → Інструменти. Перезапустіть гру, потім натисніть F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
# Text no other language translates yet
Show Runners Name: OFF ||| Назва ранера: ВИМК.
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png не знайдено в папці гри.
Collapse menu ||| Згорнути меню
Expand menu ||| Розгорнути меню
General ||| Загальне
Library ||| Бібліотека
More ||| Ще
Show runner pages ||| Показати сторінки ранерів
Hide runner pages ||| Сховати сторінки ранерів
Latest ||| Найновіша
Contributors ||| Учасники
release ||| реліз
releases ||| релізів
Newer ||| Новіші
Older ||| Старіші
change ||| зміна
changes ||| змін
areas ||| розділів
fix ||| Виправлення
fixes ||| виправлень
New Custom Runner ||| Новий власний ранер
{0}: settings ||| {0}: налаштування
Add runner ||| Додати ранер
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Ранери, які ви додали зі списку запуску. Введіть URL репозиторію GitHub без «.git» у кінці. Приклад: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Його назву й URL буде очищено. Встановлені файли збережуться.
GitHub repository URL ||| URL репозиторію GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Приклад: https://github.com/Marvisak/VIctory (без «.git» у кінці)
Progress and logs for {0} are on its page. ||| Перебіг і журнали {0} — на його сторінці.
Quit Americas Launcher? ||| Закрити Americas Launcher?
Runners & Storage ||| Ранери та сховище
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Перевірте файл folders.txt і завершіть перенесення папки в Darner, а потім оновіть сторінку.
Check the Vodka data folder in Launch Options before managing saves. ||| Перед керуванням збереженнями перевірте теку даних Vodka в параметрах запуску.
Limit startup update checks to once every 10 hours ||| Перевіряти оновлення під час запуску не частіше ніж раз на 10 годин
Uninstall Darner… ||| Деінсталювати Darner…
Uninstall ReVIctory… ||| Деінсталювати ReVIctory…
Saves, data and mods are kept by default. ||| За замовчуванням збереження, дані та моди залишаться.
Delete only {0}? Other files are kept. ||| Видалити лише {0}? Інші файли залишаться.
Remove {0} and its local files? The game folder is kept. ||| Видалити {0} і локальні файли? Папка гри залишиться.
Clear this box to also delete saves, data and mods. ||| Зніміть цей прапорець, щоб також видалити збереження, дані та моди.
Keep saves, data and mods ||| Залишити збереження, дані та моди
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Видалити лише bin\larp.exe? Решта файлів у вибраній папці збережуться.
Launcher updates ||| Оновлення лаунчера
Yes ||| Так
No ||| Ні
Adding OptiScaler will be available from the mod list. ||| Додавання OptiScaler стане доступним зі списку модів.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Простіше налаштування: з'явиться посібник для початку роботи, щоб нові користувачі швидше освоїлися.
Quick Play will be more useful and better looking. ||| Швидка гра стане кориснішою та гарнішою.
The Mods section will be improved and its mod list expanded. ||| Розділ модів буде покращено, а список модів розширено.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Буде додано ранери Vodka, Larp-dilih і Gimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Хочете нову мову в лаунчері? Надішліть запит через посилання «Питання та запити» внизу ліворуч.
Add Custom Runner ||| Додати власний ранер
Add to favourites ||| Додати в обране
Remove from favourites ||| Прибрати з обраного
Remove this custom runner? ||| Видалити цей власний ранер?
Open page ||| Відкрити сторінку
Installed ||| Встановлено
Has its own page: Launch > {0} ||| Має власну сторінку: Запуск > {0}
Settings on its own page ||| Налаштування на власній сторінці
Open its page: settings, updates and the log. ||| Відкриває його сторінку: налаштування, оновлення та журнал.
Game Settings ||| Налаштування гри
Vodka (Inside of Launch page) ||| Vodka (на сторінці Запуск)
Larpcity in Larp-CNF ||| Larpcity у Larp-CNF
Original CNF in Larp-CNF ||| Original CNF у Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD у Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| Інтерфейс буде повністю змінено на сучасніший.
Larp-dilih and Gimzzy runners will be added. ||| Буде додано ранери Larp-dilih і Gimzzy.
Error fix ||| Виправлення помилок
Open the LarpCity error guide ||| Відкрити посібник з помилок LarpCity
Română ||| Română
Install Stable ||| Встановити стабільну
Install Experimental ||| Встановити експериментальну
The commit of the latest GitHub release (recommended). ||| Коміт останнього релізу на GitHub (рекомендовано).
The latest commit of the development branch. May be unstable. ||| Останній коміт гілки розробки. Може бути нестабільним.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Відкриває сторінку Vodka на GitHub у браузері.
Select Version ||| Вибрати версію
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Виберіть будь-який реліз на GitHub, зокрема попередні. Його коміт буде завантажено й зібрано.
Checks whether a newer release or commit is available. ||| Перевіряє, чи є новіший реліз або коміт.
New source is downloaded. Build it to get vodka.exe. ||| Завантажено новий код. Зберіть його, щоб отримати vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Лише під час першого запуску: Vodka компілює шейдери — це може тривати десятки хвилин (близько 30–40 хв на карті з 16 ГБ); завантаження повільне, не закривайте. Якщо після компіляції екран залишається сірим або нічого не відбувається, натисніть один раз Enter у вікні гри.
Larpcity in Larp Based ||| Larpcity у Larp Based
Original CNF in Larp Based ||| Оригінальний CNF у Larp Based
Larp-AMD in Larp Based ||| Larp-AMD у Larp Based
Built from source (Stable or Select Version) ||| Зібрано з коду (стабільна або вибрана версія)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - ранер Larp-CNF на основі Larp
Vodka Mods Folder ||| Папка модів Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Папка модів у папці Vodka (типово %LOCALAPPDATA%\larp\mods). Vodka завантажує всі .dll і .asi з неї під час наступного запуску. Також завантажуються моди з папки mods поруч із vodka.exe, яку тут не показано. Папку тут змінити не можна.
Gimzzy Mods Folder ||| Папка модів Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Папка модів у папці Gimzzy. Лаунчер її не створює. Папку тут змінити не можна.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy поки не завантажує моди. Файли в цій папці ні на що не впливають.
Pipeline / shared cache for Vodka ||| Спільний кеш конвеєрів для Vodka
Interface size ||| Розмір інтерфейсу
# Save Backup: dialogs and status text
Vodka's data folder (not set) ||| Папка даних Vodka (не задано)
{0}: no saves folder found. ||| {0}: папку saves не знайдено.
{0} has not changed since the last backup. ||| {0} не змінився з часу останньої резервної копії.
{0} is being written by the game. The next check tries again. ||| Гра зараз записує {0}. Наступна перевірка спробує знову.
{0}: the saves folder is empty. ||| {0}: папка saves порожня.
Backed up {0}: {1}, {2}. ||| Створено резервну копію {0}: {1}, {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| Створено резервну копію {0}: {1}, {2}. Найстаріша копія звільнила місце.
Backed up {0}. ||| Створено резервну копію {0}.
Backed up {0}. The oldest backup made room. ||| Створено резервну копію {0}. Найстаріша копія звільнила місце.
{0} is already backed up ({1}). ||| {0} вже має резервну копію ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| Усі слоти ({n0}) заблоковано. Розблокуйте або видаліть резервну копію, щоб звільнити місце.
No saves found yet. ||| Збережень ще не знайдено.
{0}: automatic backup failed: {1} ||| {0}: автоматичне резервне копіювання не вдалося: {1}
A backup is running. Try again in a moment. ||| Триває резервне копіювання. Спробуйте ще раз за мить.
{0} (launcher started): {1} ||| {0} (запуск лаунчера): {1}
{0} (game closed): {1} ||| {0} (гру закрито): {1}
{0} (turned on): {1} ||| {0} (увімкнено): {1}
{0} (every {n1} min): {2} ||| {0} (кожні {n1} хв): {2}
Automatic backup ||| Автоматичне резервне копіювання
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| Шукає в усіх ранерах найкраще збереження (з найбільшим прогресом сюжету або найновіше: див. «Найкраще збереження») і зберігає його в одному з {n0} слотів резервних копій. Працює під час запуску лаунчера, кожні кілька хвилин і після закриття гри. Незмінене збереження не копіюється двічі; коли слоти заповнені, найстаріша незаблокована копія звільняє місце.
Automatic backup: ON ||| Автоматичне резервне копіювання: УВІМК.
Automatic backup: OFF ||| Автоматичне резервне копіювання: ВИМК.
Most progress, then newest ||| Найбільший прогрес, потім найновіше
Newest, then most progress ||| Найновіше, потім найбільший прогрес
Only on start and after a game ||| Лише під час запуску й після гри
Every {n0} minutes ||| Кожні {n0} хв
Best save ||| Найкраще збереження
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Збережень ще не знайдено. Запустіть ранер і збережіть гру хоча б раз або додайте папку нижче.
Best save now: {0} · {1} · {2} · saved {3} ||| Найкраще збереження зараз: {0} · {1} · {2} · збережено {3}
Back up best save now ||| Створити резервну копію найкращого збереження зараз
Backing up {0}... ||| Резервне копіювання {0}...
Open backups folder ||| Відкрити папку резервних копій
Last check: {0} ||| Остання перевірка: {0}
Add folder ||| Додати папку
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Додайте папку saves, про яку лаунчер не знає, наприклад копію на іншому диску
Saves found ||| Знайдені збереження
No saves folder yet: {0}. ||| Папки saves ще немає: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Ранер створює свою папку saves (data\TITLE_ID\saves) під час першого запуску.
Added folder ||| Додана папка
Could not read: {0} ||| Не вдалося прочитати: {0}
No saves folder found in {0} ||| Папку saves не знайдено в {0}
No save slots in this folder yet. ||| У цій папці ще немає слотів збережень.
Last: {0} · {n1} save slot ||| Останнє: {0} · слотів збережень: {n1}
Last: {0} · {n1} save slots ||| Останнє: {0} · слоти збережень: {n1}
untitled ||| без назви
Restore ||| Відновити
Unlock ||| Розблокувати
Lock ||| Заблокувати
Manual ||| Вручну
Locked ||| Заблоковано
Put this save back into a runner's saves folder ||| Повернути це збереження в папку saves ранера
Locked: this backup is kept when the slots fill up. ||| Заблоковано: ця копія залишиться, коли слоти заповняться.
Unlocked: this backup can make room for newer ones. ||| Розблоковано: ця копія може звільнити місце для новіших.
Let the rotation delete this backup when the slots are full ||| Дозволити видаляти цю копію, коли слоти заповнені
Keep this backup: the rotation never deletes a locked backup ||| Зберегти цю копію: заблоковані копії ніколи не видаляються
Empty slot ||| Порожній слот
Untitled save ||| Збереження без назви
Saved in game {0} · backed up {1} · {2} ||| Збережено в грі {0} · копію створено {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| Збережено в грі {0} · копію створено {1} · {2} · Перед відновленням
backed up {0} · {1} ||| копію створено {0} · {1}
backed up {0} · {1} · Before restore ||| копію створено {0} · {1} · Перед відновленням
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| У цій папці не знайдено збережень. Виберіть папку saves, папку data, у якій є TITLE_ID\saves, або папку ранера, у якій є data.
Delete the backup "{0}" from {1}? This cannot be undone. ||| Видалити резервну копію «{0}» від {1}? Цю дію не можна скасувати.
This backup is locked. ||| Ця резервна копія заблокована.
Deleting... ||| Видалення...
Deleted the backup from {0}. ||| Резервну копію від {0} видалено.
Close the game first. A save cannot be restored while a game is running. ||| Спочатку закрийте гру. Збереження не можна відновити, поки гра запущена.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Жоден ранер ще не має папки saves. Запустіть ранер один раз, щоб створилася його папка saves (data\TITLE_ID\saves).
Restore this save into {0}? ||| Відновити це збереження в {0}?
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Поточне збереження там спершу копіюється, а потім замінюється. Замінена папка також зберігається як saves.replaced до наступного відновлення або встановлення.
Restoring into {0}... ||| Відновлення в {0}...
Before restore ||| Перед відновленням
Restored "{0}" into {1}. {2} ||| «{0}» відновлено в {1}. {2}
Restore "{0}" into: ||| Відновити «{0}» в:
{0}  (where it came from) ||| {0}  (звідки воно)
# Steam: dialogs and status text
Add to Steam ||| Додати в Steam
Steam was not found on this computer (no SteamPath in the registry). ||| Steam не знайдено на цьому комп'ютері (у реєстрі немає SteamPath).
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Спочатку закрийте Steam, а потім спробуйте ще раз. Steam переписує файл ярликів, поки працює, тож зміну буде втрачено.
Added "{0}" to {n1} Steam account(s). ||| «{0}» додано до облікових записів Steam: {n1}.
Updated "{0}" in {n1} Steam account(s). ||| «{0}» оновлено в облікових записах Steam: {n1}.
No Steam account folder was found. ||| Папку облікового запису Steam не знайдено.
Start Steam again to see it in your library. ||| Запустіть Steam знову, щоб побачити його в бібліотеці.
# truekeys: dialogs and status text
Set the game first: its folder and game.exe. ||| Спочатку вкажіть гру: її папку та game.exe.
Installed: version unknown. ||| Встановлено: версія невідома.
Installed: version unknown. Up to date. ||| Встановлено: версія невідома. Актуальна версія.
Installed: {0}. Up to date. ||| Встановлено: {0}. Актуальна версія.
Installed: version unknown. Newer version {0} is out: press Install. ||| Встановлено: версія невідома. Вийшла новіша версія {0}: натисніть «Встановити».
Installed: {0}. Newer version {1} is out: press Install. ||| Встановлено: {0}. Вийшла новіша версія {1}: натисніть «Встановити».
Not installed. ||| Не встановлено.
Not installed. Latest version: {0}. ||| Не встановлено. Найновіша версія: {0}.
truekeys is not installed in the game folder yet. ||| truekeys ще не встановлено в папку гри.
Could not open truekeys.ini: {0} ||| Не вдалося відкрити truekeys.ini: {0}
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Вилучити truekeys з папки гри? Його truekeys.ini (ваші призначення клавіш) теж буде видалено. Скопіюйте цей файл, якщо хочете його зберегти.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Спочатку вкажіть гру (її папку та game.exe). truekeys встановлюється в папку гри.
Close the game first, then install or remove truekeys. ||| Спочатку закрийте гру, а потім встановіть або вилучіть truekeys.
Done. ||| Готово.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| bindings.ini від VODKA не знайдено, тому режим клавіатури VODKA не вдалося вимкнути. Запустіть VODKA один раз, а потім перевстановіть truekeys.
Could not change VODKA's bindings.ini: {0} ||| Не вдалося змінити bindings.ini від VODKA: {0}
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Цей реліз truekeys не має списку SHA-256, тому завантаження не можна перевірити. Усе одно встановити?
truekeys-installer.exe did not start. ||| truekeys-installer.exe не запустився.
# Vodka Game Settings: dialogs and status text
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Гра ще не створила файл налаштувань. Запустіть гру один раз (Запустити гру), а потім знову відкрийте «Налаштування гри».
Graphics (settings.ini) ||| Графіка (settings.ini)
Changes are saved at once. The game reads most of them while it runs. ||| Зміни зберігаються одразу. Більшість із них гра зчитує під час роботи.
Draw distance ||| Дальність промальовування
Crowd density ||| Щільність натовпу
Traffic density ||| Щільність трафіку
# Kerosene: dialogs and status text
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Не знайдено ранера з exe-файлом гри. Спочатку вкажіть папку ранера (під його кнопкою «Грати»).
Install Kerosene ||| Встановити Kerosene
Which runner is Kerosene for? ||| Для якого ранера Kerosene?
Could not start the Kerosene script: {0} ||| Не вдалося запустити скрипт Kerosene: {0}
Kerosene log ||| Журнал Kerosene
Could not start the Kerosene script. ||| Не вдалося запустити скрипт Kerosene.
Finished. ||| Завершено.
Downloading the newest Kerosene... ||| Завантаження найновішого Kerosene...
Could not download Kerosene: {0} ||| Не вдалося завантажити Kerosene: {0}
Running the Kerosene installer... ||| Запуск інсталятора Kerosene...
Kerosene is not installed for any runner. ||| Kerosene не встановлено для жодного ранера.
Delete Kerosene ||| Видалити Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| Вилучити Kerosene з папок модів ({n0})?
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Kerosene.asi, ViceHook.dll і завантажувач larp (xinput1_4.dll) буде видалено.
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| Папка Kerosene (налаштування, закладки, вбрання) залишиться.
Removing Kerosene... ||| Вилучення Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| Вилучено файлів: {n0}. Папку Kerosene (налаштування, закладки, вбрання) збережено.
Could not remove: ||| Не вдалося вилучити:
Close the game and try again. ||| Закрийте гру й спробуйте ще раз.
Removed. ||| Вилучено.
Some files could not be removed. ||| Деякі файли не вдалося вилучити.
Running the Kerosene updater... ||| Запуск оновлювача Kerosene...
# Menyoo DX12: dialogs and status text
Which runner is Menyoo for? ||| Для якого ранера Menyoo?
Install Menyoo DX12 ||| Встановити Menyoo DX12
No runner with its game exe was found. Install the runner first, then try again. ||| Не знайдено ранера з exe-файлом гри. Спочатку встановіть ранер, а потім спробуйте ще раз.
1   Trainer (solo mod menu) ||| 1   Трейнер (меню модів для одиночної гри)
2   Online Co-Op (shared world) ||| 2   Онлайн-кооператив (спільний світ)
3   Both (Trainer + Online Co-Op) ||| 3   Обидва (трейнер + онлайн-кооператив)
Install mode ||| Режим встановлення
Could not start the Menyoo installer: {0} ||| Не вдалося запустити інсталятор Menyoo: {0}
Menyoo DX12 log ||| Журнал Menyoo DX12
Could not start the installer. ||| Не вдалося запустити інсталятор.
Downloading the newest Menyoo DX12... ||| Завантаження найновішого Menyoo DX12...
Could not download Menyoo DX12: {0} ||| Не вдалося завантажити Menyoo DX12: {0}
Running the Menyoo installer... ||| Запуск інсталятора Menyoo...
Update Menyoo DX12 ||| Оновити Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 не встановлено для жодного ранера. Спочатку скористайтеся «Встановити».
Running the Menyoo updater... ||| Запуск оновлювача Menyoo...
Delete Menyoo DX12 ||| Видалити Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 не встановлено для жодного ранера.
Remove Menyoo DX12 from {0}? ||| Вилучити Menyoo DX12 з {0}?
Running the Menyoo uninstaller... ||| Запуск деінсталятора Menyoo...
Preparing the Menyoo package... ||| Підготовка пакета Menyoo...
Opening the Co-Op firewall rule... ||| Відкриття правила брандмауера для кооперативу...
# Custom Radio with Vise Mod: dialogs and status text
Could not read the Custom Radio with Vise Mod release page: {0} ||| Не вдалося прочитати сторінку релізу Custom Radio with Vise Mod: {0}
Could not open the music folder: {0} ||| Не вдалося відкрити папку з музикою: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| Вилучити Custom Radio with Vise Mod з: {0}? Ваша музика й налаштування залишаться. VISE залишиться встановленим. Спочатку закрийте гру.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| Не вдалося отримати інсталятор Custom Radio with Vise Mod, щоб вилучити його: {0}
Remove Custom Radio with Vise Mod ||| Вилучити Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| Запуск деінсталятора Custom Radio with Vise Mod...
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Не знайдено ранера larp або Vodka з exe-файлом гри. Спочатку вкажіть папку ранера (під його кнопкою «Грати»).
Install into the plugins folder of: ||| Встановити в папку plugins:
Could not read the Custom Radio with Vise Mod releases: {0} ||| Не вдалося прочитати релізи Custom Radio with Vise Mod: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| Не знайдено релізу Custom Radio with Vise Mod з {0}.
Install an older Custom Radio with Vise Mod ||| Встановити старішу версію Custom Radio with Vise Mod
Choose a Custom Radio with Vise Mod version to download: ||| Виберіть версію Custom Radio with Vise Mod для завантаження:
Could not download Custom Radio with Vise Mod: {0} ||| Не вдалося завантажити Custom Radio with Vise Mod: {0}
Running the Custom Radio with Vise Mod installer... ||| Запуск інсталятора Custom Radio with Vise Mod...
Could not start the Custom Radio with Vise Mod installer: {0} ||| Не вдалося запустити інсталятор Custom Radio with Vise Mod: {0}
Custom Radio with Vise Mod log ||| Журнал Custom Radio with Vise Mod
# MiniXS: dialogs and status text
Not installed. Click Install. ||| Не встановлено. Натисніть «Встановити».
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| Встановлено: {0}. Спочатку завантажте Direct3D Agility SDK у «Runtime-файли»; доти «Грати» буде вимкнено.
Installed: {0}. Set the Game Executable in Settings. ||| Встановлено: {0}. Укажіть exe-файл гри в Налаштуваннях.
unknown ||| невідомо
No stable release was found. ||| Стабільного релізу не знайдено.
No version was picked. ||| Версію не вибрано.
Select MiniXS version ||| Вибрати версію MiniXS
Up to date: {0} is the newest stable release. ||| Актуально: {0} — найновіший стабільний реліз.
Up to date: {0} is the newest release, pre-releases included. ||| Актуально: {0} — найновіший реліз, зокрема серед попередніх.
New stable release: {0} -> {1}. Use Install to update. ||| Новий стабільний реліз: {0} -> {1}. Оновіть кнопкою «Встановити».
New release: {0} -> {1}. Use Install to update. ||| Новий реліз: {0} -> {1}. Оновіть кнопкою «Встановити».
Wait until MiniXS has finished. ||| Зачекайте, доки MiniXS завершить роботу.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| Виберіть папку для MiniXS (усередині буде створено папку minixs)
The minixs folder in that location is not empty. Pick another folder. ||| Папка minixs у цьому місці не порожня. Виберіть іншу папку.
Could not move the MiniXS folder: {0} ||| Не вдалося перемістити папку MiniXS: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| Вихідний код Vodka не завантажено. Спочатку виберіть «Встановити стабільну» у меню джерела встановлення Vodka.
Download all ||| Завантажити все
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| Створює профіль драйвера NVIDIA «Larp (shader heap)». Запустіть його один раз із консолі адміністратора.
NV-Profile did not start: {0} ||| NV-Profile не запустився: {0}
MiniXS runtime ||| Runtime-файли MiniXS
# SumoNoir Achievements: dialogs and status text
Could not read the SumoNoir Achievements release page: {0} ||| Не вдалося прочитати сторінку релізу SumoNoir Achievements: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| Видалити Achievements.dll з: {0}? Інші моди не зачіпаються. Ваш прогрес і налаштування залишаться.
Install Achievements.dll into: ||| Встановити Achievements.dll у:
Could not read the SumoNoir Achievements releases: {0} ||| Не вдалося прочитати релізи SumoNoir Achievements: {0}
No SumoNoir Achievements release with an Achievements.dll was found. ||| Не знайдено релізу SumoNoir Achievements з Achievements.dll.
Install an older SumoNoir Achievements ||| Встановити старішу версію SumoNoir Achievements
Choose a SumoNoir Achievements version to download: ||| Виберіть версію SumoNoir Achievements для завантаження:
Could not install SumoNoir Achievements: {0} ||| Не вдалося встановити SumoNoir Achievements: {0}
# Play time
Play time ||| Час у грі
No play time yet. It is counted from Play until the game closes. ||| Часу в грі поки немає. Він рахується від натискання «Грати» до закриття гри.
{n0} h {n1} min ||| {n0} год {n1} хв
{n0} h ||| {n0} год
{n0} min ||| {n0} хв
less than a minute ||| менше хвилини
Played: {0} ||| Зіграно: {0}
In all: {0} ||| Усього: {0}
Running now ||| Запущено зараз
Last played {0} ||| Остання гра {0}
Played {0} this time, {1} in all. ||| Цього разу зіграно {0}, усього {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Швидку гру ще не налаштовано. Спочатку налаштуйте її на головній.
{0} is not installed. Install it on the Larp Based page first. ||| {0} не встановлено. Спочатку встановіть його на сторінці Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} не встановлено. Спочатку встановіть його в лаунчері.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Ранера з назвою '{0}' немає. Використайте cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay або id ранера (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Приєднуйтеся до нашого Discord, щоб отримати допомогу
# Save Backup, Steam, Install Release and the new mods
Save Backup ||| Резервні копії збережень
New Mods ||| Нові моди
Resolution and the game's graphics settings. ||| Роздільна здатність і графічні налаштування гри.
Install Release ▾ ||| Встановити реліз ▾
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Завантажити готову збірку з релізів репозиторію на GitHub. Нічого не збирається.
Install latest release ||| Встановити найновіший реліз
The newest release with a Windows zip or exe. ||| Найновіший реліз із zip або exe для Windows.
Choose a release ||| Вибрати реліз
Pick any release, pre-releases included. ||| Виберіть будь-який реліз, зокрема попередні.
Download the runtime files MiniXS uses, into its folder. ||| Завантажити Runtime-файли, які використовує MiniXS, у його папку.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Немає Direct3D Agility SDK. Завантажте його в «Runtime-файли», щоб увімкнути «Грати».
Downloads the newest stable MiniXS.exe. ||| Завантажує найновішу стабільну версію MiniXS.exe.
More runners will be added in the future. ||| Згодом буде додано більше ранерів.
Vodka - Nvidia Only ||| Vodka - лише Nvidia
Only for Nvidia ||| Лише для Nvidia
Experimental: Native PC renderer ||| Експериментально: нативний PC-рендерер
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| Потрібен Vodka Continued 1.1.2 або новіший. HDR, Ray Reconstruction, FSR, XeSS і моди з ним поки не працюють, а на деяких картах він вилітає. Перед запуском створюється копія збережень.
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Керування клавіатурою й мишею для Vodka через власний інсталятор релізу. «Встановити» завантажує найновіший реліз і перевіряє його.
Remove truekeys from Vodka ||| Вилучити truekeys з Vodka
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| Меню трейнера й онлайн-кооперативу для ранерів DirectX 12. «Встановити» запитує, для якого ранера.
Allow Co-Op ||| Дозволити кооператив
Custom Radio with Vise Mod ||| Vise Mod + власне радіо
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| Додає вашу власну станцію до колеса радіо: локальна музика, YouTube, Plex або Spotify. «Встановити» запускає інсталятор автора для кожного вибраного ранера (VISE теж встановлюється, якщо його немає). «Видалити» зберігає вашу музику, налаштування й VISE.
Music folder ||| Папка з музикою
Downloads the newest release and runs its installer. ||| Завантажує найновіший реліз і запускає його інсталятор.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Сповіщення про відкриті досягнення, список прогресу й чекліст для 100%. Встановлює Achievements.dll у вибрані ранери: Vodka, Community CNF-Larp, Larp-AMD і MiniXS. Натисніть F11 у грі, щоб побачити список.
Downloads the newest Achievements.dll. ||| Завантажує найновіший Achievements.dll.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Мод ігрового процесу для VIctory, darner і larp-ранерів. «Встановити» запитує, для якого ранера.
Find my game ||| Знайти мою гру
Show game name in Steam: OFF ||| Показувати назву гри в Steam: ВИМК.
Show game name in Steam: ON ||| Показувати назву гри в Steam: УВІМК.
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam показує цю назву для ярлика Americas Launcher. Після зміни знову натисніть «Додати ранер у Steam».
Game name shown in Steam ||| Назва гри в Steam
Add your runner to steam ||| Додати ранер у Steam
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Додає в Steam один ярлик, який відкриває лаунчер. Під час додавання Steam має бути закритий.
Drop a runner folder to use it ||| Перетягніть сюди папку ранера, щоб використати її
Nothing is copied, moved or downloaded. ||| Нічого не копіюється, не переміщується й не завантажується.
# Portwatch Mods
Browse Portwatch mods ||| Переглянути моди Portwatch
Portwatch Mods ||| Моди Portwatch
Search mods or creators ||| Пошук модів або авторів
All categories ||| Усі категорії
Most liked ||| Найпопулярніші
Newest ||| Найновіші
Mod menus ||| Меню модів
Script hooks ||| Хуки скриптів
Graphics ||| Графіка
Fun ||| Розваги
Multiplayer ||| Мережева гра
Launchers ||| Лаунчери
Choose a runner ||| Виберіть раннер
No eligible runners ||| Немає доступних раннерів
Only reported working ||| Лише з позитивними відгуками про роботу
Creator’s page ↗ ||| Сторінка автора ↗
Compatibility ||| Сумісність
Positive reports / total reports ||| Позитивні звіти / усі звіти
No compatibility reports yet. ||| Звітів про сумісність ще немає.
Reported working ||| За відгуками працює
No reports for this runner. Check compatibility with the creator. ||| Для цього раннера немає звітів. Уточніть сумісність в автора.
Compatibility is uncertain. Check the creator’s instructions. ||| Сумісність під питанням. Перегляньте вказівки автора.
Choose a runner in the built-in installer. ||| Виберіть раннер у вбудованому інсталяторі.
Follow the creator’s setup instructions for this project. ||| Дотримуйтесь інструкцій автора з налаштування.
Install a supported runner, then refresh. ||| Установіть підтримуваний раннер і оновіть список.
Choose a runner to review the install. ||| Виберіть раннер для перегляду файлів.
Open installer ||| Відкрити інсталятор
Review install ||| Перевірити файли
View project ||| Переглянути проєкт
Review installation ||| Перевірка встановлення
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Установлюйте моди лише від авторів, яким довіряєте. Моди можуть виконувати код під час запуску раннера.
Files to add ||| Файли, що будуть додані
Existing files will not be replaced. ||| Наявні файли не буде замінено.
VIctory runners share their mods folder. ||| Раннери VIctory мають спільну папку модів.
No matching mods. Try a different search or filter. ||| Модів не знайдено. Змініть запит або фільтр.
See the creator’s page for details. ||| Подробиці на сторінці автора.
Loading Portwatch mods… ||| Завантаження модів Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Поточні звіти недоступні. Показано опублікований каталог Portwatch.
Could not load the Portwatch catalog. ||| Не вдалося завантажити каталог Portwatch.
Checking the latest release… ||| Перевірка останнього випуску…
Choose the release file for your runner. ||| Виберіть файл випуску для свого раннера.
Downloading and checking files… ||| Завантаження й перевірка файлів…
Installing… ||| Встановлення…
Cancelled. ||| Скасовано.
The request timed out. Try again. ||| Час очікування вичерпано. Спробуйте ще раз.
No published release was found. Open the creator’s page. ||| Немає опублікованих випусків. Відкрийте сторінку автора.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Немає підтримуваного файлу із SHA-256. Відкрийте сторінку автора.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Цей пакет потребує особливого налаштування. Інструкції є на сторінці автора.
The runner changed or is busy. Check the selection and try again. ||| Раннер змінився або зайнятий. Перевірте вибір і спробуйте ще раз.
This file already exists. No existing files will be replaced. ||| Цей файл уже існує. Наявні файли не буде замінено.
Install VISE with the required plugins in this runner first. ||| Спочатку встановіть VISE з потрібними плагінами в цей раннер.
This package needs ViceHook in the runner’s mods folder. ||| Для цього пакета потрібен ViceHook у папці модів раннера.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Для цього ASI потрібен один розпізнаний завантажувач. Перегляньте інструкції автора щодо VISE або ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| SHA-256 не збігається зі значенням на GitHub. Файли не встановлено.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub обмежує запити. Спробуйте пізніше або відкрийте сторінку автора.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Раннер не має окремої папки модів. Перевірте налаштування чи інструкції автора.
Wait for the current operation or game to finish. ||| Дочекайтеся завершення поточної операції або гри.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Додає вашу станцію до радіоколеса: локальна музика, YouTube, Plex або Spotify. «Install» запускає інсталятор автора для кожного обраного раннера (VISE теж встановлюється, якщо його немає). «Delete» зберігає вашу музику й налаштування. VISE також видаляється, якщо його не використовує жоден інший мод.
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
original ||| оригінал
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Choose the folder that has {0} ||| Оберіть папку, в якій є {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Оберіть батьківську папку для папки даних, кешу або модів Vodka.
Continue? ||| Продовжити?
Contributions ||| Внесок
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start завершено. Експорти збережень, дані, моди та користувацькі папки збережено.
Could not download Kerosene:  ||| Не вдалося завантажити Kerosene: 
Could not download Menyoo DX12:  ||| Не вдалося завантажити Menyoo DX12: 
Could not download Custom Radio with Vise Mod:  ||| Не вдалося завантажити Custom Radio with Vise Mod: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| Не вдалося отримати інсталятор Custom Radio with Vise Mod для видалення: 
Could not install SumoNoir Achievements:  ||| Не вдалося встановити SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Не вдалося перемістити папку MiniXS: 
Could not move the Vodka folder:  ||| Не вдалося перемістити папку Vodka: 
Could not open the music folder:  ||| Не вдалося відкрити папку з музикою: 
Could not open truekeys.ini:  ||| Не вдалося відкрити truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Не вдалося прочитати сторінку релізів SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Не вдалося прочитати релізи SumoNoir Achievements: 
Could not read the Custom Radio with Vise Mod release page:  ||| Не вдалося прочитати сторінку релізів Custom Radio with Vise Mod: 
Could not read the Custom Radio with Vise Mod releases:  ||| Не вдалося прочитати релізи Custom Radio with Vise Mod: 
Could not start the Kerosene script:  ||| Не вдалося запустити скрипт Kerosene: 
Could not start the Menyoo installer:  ||| Не вдалося запустити інсталятор Menyoo: 
Could not start the Custom Radio with Vise Mod installer:  ||| Не вдалося запустити інсталятор Custom Radio with Vise Mod: 
Delete Achievements.dll from:  ||| Видалити Achievements.dll з: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Завантажте файли середовища виконання, які використовує Vodka. "Download all" розміщує кожен файл поруч із vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Увімкнути моди для Darner? Darner завантажить кожну DLL зі своєї папки модів під час наступного запуску.
Installs on this PC ||| Встановлюється на цей ПК
Larp build (not recognised) ||| Збірка larp (не розпізнано)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Перемістити папку Vodka
No Custom Radio with Vise Mod release with  ||| Не знайдено жодного релізу Custom Radio with Vise Mod з 
No default builds or caches to remove. Custom folders are kept. ||| Немає стандартних збірок чи кешів для видалення. Користувацькі папки зберігаються.
No releases with a Windows zip or exe were found. ||| Не знайдено жодного релізу з zip або exe для Windows.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| У цій папці раннера не знайдено. Перетягніть папку, де лежить .exe раннера.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Нічого не знайдено. Перетягніть папку раннера на лаунчер.
Pick a place outside the Vodka folder. ||| Оберіть місце поза папкою Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Портативному режиму потрібна папка, в яку можна писати. Перемістіть лаунчер у папку із правом запису.
Restore this save into  ||| Відновити це збереження в 
Search finished. ||| Пошук завершено.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Кілька раннерів використовують цю папку. Перед видаленням перевірте папку, показану під кнопкою Play кожного раннера.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Щось пішло не так. Лаунчер залишається відкритим; перезапустіть його, якщо він працює не так, як очікувалося. Подробиці також є в crash.log.
That folder is gone. ||| Цієї папки більше немає.
The Vodka folder was moved to:  ||| Папку Vodka переміщено до: 
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Гра знаходиться у кількох папках. Оберіть ту, в якій грати; змінити це можна в Settings.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Гру не знайдено. Оберіть Game Folder і Game Executable самостійно.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Лаунчер не знає цю збірку. Оберіть сторінку, яка має її запускати. Install або Update на цій сторінці замінить її файли, і лаунчер запитає перед цим.
The save folder is gone. Start Vodka once, then press Refresh. ||| Папки збережень більше немає. Запустіть Vodka один раз, потім натисніть Refresh.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Папки збережень більше немає. Запустіть раннер на основі Victory один раз, потім натисніть Refresh.
The save folder is gone. Start the runner once, then press Refresh. ||| Папки збережень більше немає. Запустіть раннер один раз, потім натисніть Refresh.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Налаштування не завершено: configure не закінчив роботу. Перевірте журнал, потім знову оберіть цю версію CNF у Quick Play, щоб запустити configure.
This replaces the runner files in a folder you chose yourself: ||| Це замінить файли раннера в папці, яку ви обрали самостійно:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Це запускає програму нижче через nvprofile. Змінює профіль драйвера NVIDIA для vodka.exe та будь-яких інших застосунків, які його використовують. Налаштування залишається після видалення Vodka.
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Цей victory.exe не вказує, для якого він раннера. Оберіть раннер, який має його використовувати.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Щоб додати папку CNF, яку ви завантажили самостійно, натисніть Choose folder під кнопкою Play або перетягніть папку на лаунчер.
Use this folder for {0}? ||| Використовувати цю папку для {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE не видалено, оскільки його інсталятор не вдалося завантажити: 
VIctory build (not recognised) ||| Збірка VIctory (не розпізнано)
Vodka now uses  ||| Vodka тепер використовує 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Дочекайтеся завершення поточної операції або гри, перш ніж змінювати Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Дочекайтеся завершення поточної операції або гри, перш ніж змінювати папку.
Wait for the current operation or game to finish before deleting files. ||| Дочекайтеся завершення поточної операції або гри, перш ніж видаляти файли.
Wait for the current operation or game to finish before resetting storage. ||| Дочекайтеся завершення поточної операції або гри, перш ніж скидати сховище.
Which CNF version should Quick Play use? ||| Яку версію CNF має використовувати Quick Play?
Which copy of the game? ||| Яка копія гри?
Which runner is this? ||| Це який раннер?
You can change it in Settings. ||| Це можна змінити в Settings.
You have ||| У вас є
Your game was found and selected: ||| Вашу гру знайдено й вибрано:
is ready to install ||| готовий до встановлення
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} немає в цій папці. Оберіть папку, в якій лежить її .exe.
Failed to delete Darner cache: ||| Не вдалося видалити кеш Darner:
Failed to delete pipeline cache: ||| Не вдалося видалити кеш конвеєра:
Re-Save brings back the saves from before Install for: ||| Re-Save повертає збереження, зроблені до встановлення, для:
This deletes darner.exe and the whole folder ||| Це видаляє darner.exe і всю папку
This deletes victory.exe and the whole folder ||| Це видаляє victory.exe і всю папку
Back up saves ||| Резервна копія збережень
Keyboard controls ||| Керування з клавіатури
Runner folder ||| Тека ранера
Saves folder ||| Тека збережень
Stop game ||| Зупинити гру
Use the rest of the launcher ||| Перейти до решти лаунчера
Game running ||| Гра запущена
Live log ||| Журнал наживо
While you play ||| Під час гри
Type here to answer a question from the runner, then press Enter. ||| Введіть тут відповідь на запитання ранера й натисніть Enter.
Stopping… ||| Зупинення…
Return to game screen ||| Повернутися до екрана гри
The game is not waiting for any input. ||| Гра не очікує введення.
Total play time ||| Загальний час гри
That folder does not exist yet. ||| Цієї теки ще не існує.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| Порада: у грі натисніть F1, щоб відкрити її меню. Змінені тут налаштування діятимуть із наступного запуску гри.
Select your language ||| Оберіть мову
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Ласкаво просимо до Americas Launcher. Цей лаунчер автоматично налаштовує, оновлює, збирає та запускає шари сумісності Xbox Series X|S (GDK). Проєкт призначений лише для ігор, якими ви законно володієте і які розпаковані на вашому ПК. Americas Launcher не містить, не завантажує і не поширює ігри, ключі чи SDK консолей.
Lets Start: ||| Почнімо:
Select Game folder and exe: ||| Оберіть папку гри та exe:
We recommend selecting the game folder and exe. ||| Рекомендуємо вибрати папку гри та exe.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Exe гри має бути безпосередньо в папці гри. Якщо ні, спочатку перемістіть exe гри в папку гри.
Let's begin ||| Почнімо
Welcome to ||| Ласкаво просимо до
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Натисніть «Грати», щоб запустити гру з вашим ранером. Якщо ви пропустили ранер, спершу натисніть тут «Почати налаштування».
Install, update and start the other runners. ||| Встановлюйте, оновлюйте та запускайте інші ранери.
Add mods to your runners and open their mod folders. ||| Додавайте моди до ранерів і відкривайте їхні папки модів.
Change the game folder, the exe, the language and more. ||| Змінюйте папку гри, exe, мову та інше.
You can choose them on the first page of this setup. ||| Вибрати їх можна на першій сторінці цього налаштування.
Set folder and exe ||| Папка та exe
How to use ||| Як користуватися
empty ||| порожньо
Back ||| Назад
Skip ||| Пропустити
Finish ||| Готово
Welcome ||| Ласкаво просимо
to ||| до
Setup your Runner ||| Налаштування вашого runner
Xbox console ||| Консоль Xbox
Resolution ||| РОЗДІЛЬНІСТЬ
Installing ||| Встановлення
Install Done ||| Встановлення завершено
Building ||| Збирання
Build Done ||| Збирання завершено
The install did not finish. Check the log. ||| Встановлення не завершилося. Перевірте журнал.
The build did not finish. Check the log. ||| Збирання не завершилося. Перевірте журнал.
Building can take 5 to 10 minutes. Please wait. ||| Збирання може тривати від 5 до 10 хвилин. Будь ласка, зачекайте.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS встановлює останню стабільну версію. Збирати нічого не потрібно.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Натисніть один із runner нижче, щоб налаштувати свій runner, або Інші runner, щоб встановити інші runner.
Other runners ||| Інші runner
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Деякі файли вихідного коду цього ранера змінено на цьому ПК, і оновлення теж їх змінює:
Replace them with the new version? A copy of your files is saved first. ||| Замінити їх новою версією? Спочатку буде збережено копію ваших файлів.
Uninstall ||| Деінсталювати
Uninstall this recomp from your device. ||| Видалити цей recomp з пристрою.
Uninstall Darner from your device. ||| Видалити Darner з пристрою.
Uninstall this CNF runner from your device. ||| Видалити цей CNF-ранер з пристрою.
Delete FoxHound's installed files? ||| Видалити встановлені файли FoxHound?
The launcher did not download this copy, so it does not delete it. ||| Лаунчер не завантажував цю копію, тому не видаляє її.
Stop the running game before starting another one. ||| Зупиніть запущену гру, перш ніж запускати іншу.
This game was already running, so its live log and input are not available here. ||| Ця гра вже була запущена, тому її журнал і введення тут недоступні.
Could not stop the game. Close it from the game itself or Task Manager. ||| Не вдалося зупинити гру. Закрийте її в самій грі або через диспетчер завдань.
Back up your progress, install saves and open the save folders. ||| Створюйте резервні копії прогресу, встановлюйте збереження та відкривайте теки збережень.
Trainers, menus and add-ons for your runners. ||| Трейнери, меню та доповнення для ваших ранерів.
Trainer ||| Трейнер
About ||| Опис
Trainer and co-op menu ||| Трейнер і меню кооперативу
Radio ||| Радіо
Gameplay ||| Ігровий процес
The version you have, and when the launcher looks for a new one. ||| Ваша версія та коли лаунчер шукає нову.
Where your copy of the game is. Every runner reads it from here. ||| Де лежить ваша копія гри. Кожен ранер читає її звідси.
Your own runners, their addresses and their launch options. ||| Ваші ранери, їхні адреси та параметри запуску.
What the launcher keeps on this PC, and how to free space. ||| Що лаунчер зберігає на цьому ПК і як звільнити місце.
Add the launcher to your Steam library. ||| Додайте лаунчер до бібліотеки Steam.
Language, size and how the launcher behaves. ||| Мова, розмір і поведінка лаунчера.
Now playing ||| Зараз у грі
Back to launcher ||| Назад до лаунчера
This session ||| Цей сеанс
Started ||| Початок
Last save backup ||| Остання резервна копія
Shortcuts ||| Швидкі дії
Session details ||| Подробиці сеансу
Play time by runner ||| Час гри за ранерами
Open game screen ||| Відкрити екран гри
Play is locked until this game is closed. ||| Запуск заблоковано, доки цю гру не закрито.
Version ||| Версія
None yet ||| Ще немає
Backup history ||| Історія резервних копій
No backups yet ||| Резервних копій ще немає
The first one appears here after a runner has saved the game. ||| Перша з’явиться тут, коли ранер збереже гру.
Best save now ||| Найкраще збереження зараз
Copy path ||| Копіювати шлях
Copied ||| Скопійовано
Installed: release {0} ||| Встановлено: реліз {0}
Keeps your best save in {0} backup slots. ||| Зберігає найкраще збереження у {0} комірках резервних копій.
{0} of {1} ||| {0} з {1}
Check ||| Перевірка
Back up ||| Створити копію
Modmee Character Editor ||| Редактор персонажів Modmee
Character editor ||| Редактор персонажів
Downloads the newest release. ||| Завантажує найновіший реліз.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Працює лише з модом VISE. Якщо VISE не встановлено, не працюватиме.
Edit your character in the game. Install asks which runner it is for. ||| Змінюйте свого персонажа в грі. Під час встановлення буде запитано ранер.
Latest release: {0} ||| Останній реліз: {0}
Could not read latest version. ||| Не вдалося прочитати останню версію.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| Різноманітніша погода
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Поки цей мод запущено, власне налаштування Weather fix у Vodka вимкнено.
Weather Settings ||| Налаштування погоди
Opens VarIableWeather.ini in the mods folder. ||| Відкриває VarIableWeather.ini у папці модів.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Погода йде періодами: спочатку погода самої гри, потім нестабільна з хмарами, дощем, грозою та штормами. Встановлення питає, для якого раннера. Налаштування погоди редагують VarIableWeather.ini (тривалість періодів, мінливість, урагани).
Host server ||| Розмістити сервер
Opens the hosting guide. ||| Відкриває посібник з розміщення.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka — AMD Radeon
Theme ||| Тема
Dark ||| Темна
Light ||| Світла
System ||| Системна
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Вимкнено за замовчуванням. Увімкніть, щоб раннери однієї гри використовували одну папку збережень. Кожен раннер зберігає власні налаштування.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| Підтримуваний ранер ще не встановлено (Vodka, Vodka-RDNA, Larpcity, Larp More Better або VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| Встановлено в {0}: {1}. Вийшла версія {2}: натисніть «Встановити».
Installed in {0}: {1}. Up to date. ||| Встановлено в {0}: {1}. Актуально.
Installed in {0}: {1}. ||| Встановлено в {0}: {1}.
Installed in {0}. ||| Встановлено в {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} не збігається зі списком SHA-256 випуску. Завантаження не використано.
Add Exit Game to which runner? ||| До якого ранера додати Exit Game?
Close the game first, then install Exit Game. ||| Спочатку закрийте гру, потім встановіть Exit Game.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Цей випуск Exit Game не має списку SHA-256, тож завантаження неможливо перевірити. Все одно встановити?
Close the game first, then remove Exit Game. ||| Спочатку закрийте гру, потім видаліть Exit Game.
No Exit Game release with larp_exit_game.dll was found. ||| Не знайдено випуску Exit Game із larp_exit_game.dll.
Quit to desktop from the pause menu ||| Вихід на робочий стіл із меню паузи
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Показує Exit Game у «Пауза > Гра» і змушує його закривати гру так само, як кнопка закриття вікна, щоб вийти на робочий стіл із контролера, без Alt+F4.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 у параметрах запуску ранера залишає меню грі. Зібрано з перевіреного вихідного коду в Geofferey/larp-exit-game; упаковано в мод SavageCore, на основі PR Vodka #2857.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Працює з: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Мод змінює код самої гри в пам'яті, тож ранер не важливий. Встановлення питає, який ранер його отримає, і копіює larp_exit_game.dll у його теку mods. Лише версія гри 1.0.2.1: на будь-якій іншій версії мод нічого не змінює.
Remove Exit Game ||| Видалити Exit Game
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0} встановлено в {1}. Він з'явиться в «Пауза > Гра» під час наступного запуску.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| Видалити Exit Game? Його DLL видаляється з кожного ранера, де вона є.
Any runner ||| Будь-який ранер
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| Ярлик
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| Створити ярлик на робочому столі або в меню «Пуск», який запускає гру з цим ранером.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| Створити ярлик на робочому столі або в меню «Пуск», який запускає гру з цією версією CNF і консоллю.
Create shortcut ||| Створити ярлик
Could not determine the launcher executable path. ||| Не вдалося визначити шлях до виконуваного файлу лаунчера.
Desktop ||| Робочий стіл
Start menu ||| Меню «Пуск»
Keep the launcher minimized ||| Тримати лаунчер згорнутим
Start the launcher in the tray ||| Запускати лаунчер в області сповіщень
Close the launcher once the game has started ||| Закривати лаунчер після запуску гри
Close the launcher when the game exits ||| Закривати лаунчер після виходу з гри
Create ||| Створити
Choose the Desktop, the Start menu or both. ||| Виберіть робочий стіл, меню «Пуск» або обидва.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| Запускає гру з цим ранером, так само як кнопка «Запуск» або «Грати» тут. Розмістити:
While the game runs: ||| Поки гра запущена:
Shortcut created: ||| Ярлик створено:
Could not create: ||| Не вдалося створити:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| Додайте лаунчер до бібліотеки Steam або ранер, який одразу запускає гру.
Play in Steam starts ||| «Грати» в Steam запускає
What Play in Steam starts ||| Що запускає «Грати» в Steam
Americas Launcher only ||| Лише Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| Лаунчер запускається прихованим, зі значком біля годинника. Натисніть на значок, щоб відкрити його.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| Лаунчер закривається, щойно гра запущена. Тоді Steam не може сам відстежувати гру.
Steam then sees the game end, so playtime and the Playing status are right. ||| Тоді Steam бачить завершення гри, і час у грі та статус «Грає» правильні.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| Додає до Steam ярлик для вибраного вище. Під час додавання Steam має бути закритий.
The game's splash image was not found, so Steam shows its own library art. ||| Заставку гри не знайдено, тому Steam показує власні зображення бібліотеки.
The library art could not be written for every account (see the log). ||| Не вдалося записати зображення бібліотеки для всіх облікових записів (див. журнал).
Added "{0}" to {n0} Steam account(s). ||| «{0}» додано до облікових записів Steam: {n0}.
Updated "{0}" in {n0} Steam account(s). ||| «{0}» оновлено в облікових записах Steam: {n0}.
Show Americas Launcher ||| Показати Americas Launcher
Exit ||| Вийти
{0} could not be updated. Check the messages in the launcher. ||| Не вдалося оновити {0}. Перевірте повідомлення в лаунчері.
Could not select {0}. Open its card in the launcher and try again. ||| Не вдалося вибрати {0}. Відкрийте його картку в лаунчері та спробуйте ще раз.
Start the launcher in the tray: ON ||| Запускати лаунчер в області сповіщень: УВІМК.
Start the launcher in the tray: OFF ||| Запускати лаунчер в області сповіщень: ВИМК.
Close the launcher once the game has started: ON ||| Закривати лаунчер після запуску гри: УВІМК.
Close the launcher once the game has started: OFF ||| Закривати лаунчер після запуску гри: ВИМК.
Close the launcher when the game exits: ON ||| Закривати лаунчер після виходу з гри: УВІМК.
Close the launcher when the game exits: OFF ||| Закривати лаунчер після виходу з гри: ВИМК.
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better не встановлено. Спочатку встановіть його на сторінці Larp Based.
Put the runner's name in the shortcut's name ||| Додавати назву ранера до назви ярлика
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| Вимк.: ярлик називається лише за грою. Ярлик для іншого ранера тоді отримає ту саму назву й замінить його.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| Створити ярлик на робочому столі або в меню «Пуск», який запускає Larp More Better з цією консоллю.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Встановлено: реліз {0} ({1}). Оновіть до новішого релізу або виберіть інший.
Continue ||| Продовжити
Which runner is Modmee Character Editor for? ||| Для якого раннера Modmee Character Editor?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Може не працювати на всіх раннерах. Відомо, що працює на Vodka, Larpcity та Original Larp.
Fetching latest release... ||| Отримання останнього релізу...
No zip asset found in latest release. ||| В останньому релізі не знайдено zip-файлу.
Fetching releases... ||| Отримання релізів...
No releases found. ||| Релізів не знайдено.
Installing... ||| Встановлення...
Ultimate Edition and Vice City Pack added in your game. ||| Ultimate Edition та Vice City Pack додано до вашої гри.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Додає ідентифікатори Ultimate Edition та Vice City Pack до параметрів запуску Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Вимкнено, поки для Vodka встановлено VarIable Weather Everywhere (сторінка модів).
Skip intro ||| Пропустити вступ
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| Зображення гри з'явиться тут після налаштування Quick Play.
Runner default ||| За замовчуванням для раннера
F10 streaming budget (MB) ||| Бюджет стрімінгу F10 (МБ)
ready ||| готово
Downloading... ||| Завантаження...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Виберіть реліз. Його коміт буде завантажено та зібрано. Включно з попередніми релізами.
Install Source ▾ ||| Джерело встановлення ▾
Update Source ▾ ||| Джерело оновлення ▾
Gimzzy - Based from Larp ||| Gimzzy - на основі Larp
Resolution the game starts with ||| Роздільна здатність при запуску гри
Truekeys-Only for ||| Лише Truekeys для
Update Release ▾ ||| Реліз оновлення ▾
(pre-release) ||| (попередній реліз)
New release available ||| Доступний новий реліз
Move folder… ||| Перемістити папку…
Move… ||| Перемістити…
Open saves folder ||| Відкрити папку збережень
Use the launcher's own folder ||| Використовувати власну папку лаунчера
Open saves and mods folder ||| Відкрити папку збережень і модів
Use another saves folder… ||| Використати іншу папку збережень…
Move saves, cache and mods… ||| Перемістити збереження, кеш і моди…
Reset saves folder ||| Скинути папку збережень
Using your copy ||| Використовується ваша копія
Your copy is no longer there ||| Вашої копії більше немає
Installed in ||| Встановлено в
Source downloaded, not built ||| Джерело завантажено, але не зібрано
Already have it? ||| Вже маєте?
Use the copy on your PC instead of downloading it again. ||| Використовувати копію на вашому ПК замість повторного завантаження.
Find it for me ||| Знайти для мене
Open ||| Відкрити
Manage ||| Керувати
Use a different copy… ||| Використати іншу копію…
Search this PC… ||| Шукати на цьому ПК…
Stop using this copy ||| Припинити використання цієї копії
Searching your drives… ||| Пошук на ваших дисках…
In use ||| Використовується
Use this ||| Використовувати це
Searching ||| Пошук
Best ||| Найкращий
Take this folder off the list. Nothing is deleted. ||| Видалити цю папку зі списку. Нічого не буде видалено.
Choose a saves folder, a runner's data folder, or the runner folder ||| Виберіть папку збережень, папку даних раннера або папку раннера
Open release page ||| Відкрити сторінку релізу
Available ||| Доступно
All ||| Усі
Security ||| Безпека
Improved ||| Покращено
Changed ||| Змінено
Refactored ||| Рефакторинг
Fixed ||| Виправлено
Removed ||| Видалено
This page is outside the launcher and opens in your web browser: ||| Ця сторінка знаходиться поза лаунчером і відкриється у вашому веб-браузері:
Open it? ||| Відкрити її?
Open in browser ||| Відкрити в браузері
Unverified download ||| Неперевірене завантаження
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Цей .exe є 32-бітною програмою, а не грою. У налаштуваннях виберіть game_scarlett_master.exe у папці гри.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Game Exe — це лаунчер або раннер, а не гра. У налаштуваннях виберіть власний .exe гри (зазвичай game_scarlett_master.exe).
The runner does not recognise this game file ||| Раннер не розпізнає цей файл гри
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| У налаштуваннях вкажіть як Game Exe файл game_scarlett_master.exe зі своєї копії гри. Пропатчений або модифікований exe, інша версія гри чи власний exe лаунчера не працюватимуть. Якщо це правильний файл, оновіть джерело раннера та зберіть його знову.
The game ran on the wrong graphics card or out of video memory ||| Гра працювала на неправильній відеокарті або вичерпала відеопам'ять
Replacement shaders are missing ||| Відсутні шейдери заміни
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| Файли раннера неповні. Встановіть його знову або зберіть знову та тримайте папку заміни шейдерів поруч із його exe.
This graphics card or driver is not supported ||| Ця відеокарта або драйвер не підтримується
The Direct3D runtime is too old ||| Середовище Direct3D застаріле
The graphics driver reset (device removed) ||| Драйвер відеокарти скинуто (пристрій видалено)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: збільште shader heap драйвера (Vodka: Runtime, потім NVIDIA profile; LarpCity: Game Settings, Shader Heap). Використовуйте Series S на картах із 12 ГБ або менше, оновіть драйвер відеокарти та приберіть розгін і андервольтинг.
The AMD graphics driver crashed ||| Драйвер AMD для відеокарти аварійно завершив роботу
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| Оновіть драйвер AMD і раннер, потім видаліть кеш шейдерів раннера (Settings, Storage) і запустіть знову.
The game crashed (access violation) ||| Гра аварійно завершилась (access violation)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Оновіть раннер, вимкніть моди, приберіть розгін процесора та відеокарти і спробуйте Series S. Якщо це повторюється, надішліть crashes.log раннера в проєкт раннера.
This processor is missing an instruction the runner uses ||| Цей процесор не має інструкції, яку використовує раннер
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| Процесору потрібен AVX2. Якщо ви зібрали раннер самостійно, приберіть будь-яке налаштування RUSTFLAGS target-cpu=native і зберіть його знову.
Installed {0} to {1}. ||| Встановлено {0} до {1}.
Removed from {0}. ||| Видалено з {0}.
No {0} in {1}. ||| Немає {0} у {1}.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| Видалити VarIable Weather Everywhere з {0}? Його налаштування VarIableWeather.ini також буде видалено.
New Setup: {0} ||| Нове налаштування: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Раннер: {0}. Перевірте оновлення, потім грайте в Series S або Series X.
Install latest release ({0}) ||| Встановити останній реліз ({0})
Reinstall latest release ({0}) ||| Перевстановити останній реліз ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| Реліз {0} встановлено, але Launch Game запускає збірку з джерела. Встановіть реліз, щоб використовувати його знову.
Choose a {0} release to download: ||| Виберіть реліз {0} для завантаження:
{n0} of {n1} ||| {n0} з {n1}
{n0} of {n1} components ||| {n0} з {n1} компонентів
Use Pre-Settings ||| Використати попередні налаштування
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| Встановлює файли середовища, Ultimate Edition, параметри запуску та налаштування гри для карти AMD або NVIDIA.
Fix ||| Виправлення
Check for updates ||| Шукати оновлення
FRAME GENERATION ||| Генерація кадрів
FRAME RATE ||| Частота кадрів
GAME EXE (game_scarlett_master.exe) ||| Exe-файл гри (game_scarlett_master.exe)
Launch Options ||| Параметри запуску
The newest release whose tag starts with v. ||| Найновіший реліз, тег якого починається з v.
Pick any release whose tag starts with v, from the list. ||| Виберіть будь-який реліз, тег якого починається з v, зі списку.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| Меню F10 гри: зображення, апскейлінг, затримка, трасування променів та інше.
Hide this notice ||| Сховати це повідомлення
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| Знайдено автоматично: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. Папку тут змінити не можна.
Larp More Better Save folder ||| Папка збережень Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| Встановлює worldsmith.dll у вибрані вами раннери: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp та Larp-AMD. Original CNF не входить. Примітка: для Vodka та Vodka-RDNA мод завантажується лише при запуску з AmericasLauncher.
Trading mod ||| Торговий мод
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| У цьому розділі «Про» пояснюється, що таке Leonida Exchange і що роблять його кнопки. Це торговий мод для гри: Install додає його до вибраного раннера, Update переводить встановлені копії на найновіший реліз, а Delete видаляє його. GitHub відкриває сторінку проєкту з його джерелом, нотатками до релізів і звітами про помилки, щоб ви могли прочитати, що змінює мод, перш ніж встановлювати його.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Встановлює Leonida Exchange 1.1.0 (VISE 0.6.0) у вибраний раннер. Потрібна збірка гри 1.0.2.1. Список сумісності автора не містить VIctory - Bogdy, тому там мод не перевірявся. Закрийте гру перед встановленням або видаленням.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Delete видаляє лише файли, встановлені лаунчером, і відновлює файли, які він замінив. Ваші збереження та LeonidaExchange.history буде збережено.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys не працює в деяких місіях і може завадити їх пройти. Автори модів працюють над цими проблемами.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo може викликати попередження про віруси як хибне спрацьовування. Якщо не вдається його завантажити, спробуйте інший мод. Автори модів працюють над цією проблемою.
Add a mod: a zip, a .dll or a .asi ||| Додати мод: zip, .dll або .asi
VIctory - Bogdy Mods Folder ||| Папка модів VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| Zip зберігає власну структуру: папка mods всередині нього переноситься сюди, інше — поруч із victory-amd.exe. .dll іде сюди, .asi — поруч із грою. Папка даних ніколи не записується модом.
Launcher settings ||| Налаштування лаунчера
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| Встановлена версія, коли лаунчер шукає нову, де знаходиться гра і параметри запуску кожного раннера.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| Якщо увімкнено, лаунчер щоразу запускається на весь екран. Вимкніть, щоб відкривати у звичайному вікні.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (на контролері утримуйте
, then press ||| , потім натисніть
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . Install запитує, в які раннери його встановити. Можна вибрати лише раннери, які вже встановлені. Інсталятор — це власний Install-VISE.cmd з VISE, з найновішого релізу VISE; він зберігає ваш vise.ini та налаштування.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; якщо F7 конфліктує з іншим модом, змініть open_key у menyooStuff\menyooConfig.ini.
Americas Launcher ||| Americas Launcher
Build commit ||| Коміт збірки
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| Редактор персонажа: змінюйте зовнішність свого персонажа в грі, наприклад тіло, обличчя та одяг. Install запитує, для якого раннера він призначений. Відкрийте редактор у грі клавішею
Checks whether a newer release is available. ||| Перевіряє, чи доступний новіший реліз.
Console ||| КОНСОЛЬ
Copy ||| Копіювати
D-pad Right ||| Хрестовина праворуч
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Delete видаляє файли VISE з раннерів. Моди, що використовують VISE (Custom Radio, Leonida Exchange, Ober Driver, моди Portwatch), перестануть працювати, доки VISE не буде встановлено знову.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| Не використовуйте разом з іншим модом клавіатури та миші (наприклад, Truekeys). Вони змінюють ті самі елементи керування й конфліктують.
Download the runtime files next to the game exe. ||| Завантажте файли середовища поруч із exe гри.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| Для Darner увімкніть моди, коли про це запитає встановлення. Також можна змінити Load mods у Game Settings → Other settings → Tools.
Français ||| Français
Galego ||| Galego
Game Extension ||| Розширення гри
PC Specific and Fixes ||| Для ПК та виправлення
Game folder ||| Папка гри
Game settings ||| Налаштування гри
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| Маршрутизація GPS у грі та масштаб міні-карти
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene — ігровий мод, що додає в гру меню ігрових інструментів для підтримуваних раннерів. Install запитує, для якого раннера він призначений, а Update переводить встановлені копії на найновіший реліз. Відкрийте його меню в грі клавішею
Keybind settings ||| Налаштування клавіш
LMB ||| LMB
Larp Based ||| На основі Larp
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| Папка модів Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| Запускайте з Series S або Series X, отримуйте файли середовища, встановлюйте або оновлюйте.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange — торговий мод для гри. Install додає його до вибраного раннера, Update переводить встановлені копії на найновіший реліз, а Delete видаляє його. GitHub відкриває сторінку проєкту з його джерелом, нотатками до релізів і звітами про помилки.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| Моди для VIctory та раннерів larp
Native keyboard and mouse ||| Нативна клавіатура і миша
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| Нативна клавіатура і миша для гри. Клавіші та кнопки миші передаються власним діям гри, тож кожна дія може мати свою клавішу, підказки на екрані показують цю клавішу, а миша повертає камеру 1:1. Також: керування мишею в транспорті, сенсорний телефон, на який можна натискати мишею, і міні-ігри з мишею, як-от спортзал, більярд і рибалка.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver — скрипт VISE. Спочатку в раннері має бути встановлено Vise Mod.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver — це робота з викликом таксі через телефон. Почніть зміну в застосунку Ober Driver, приймайте або відхиляйте пропозиції поїздок з точкою посадки та призначення й возіть пасажирів майже на будь-якому транспорті. Пасажири чекають надворі або виходять з дверей, знаходять ваш автомобіль і реагують на те, як ви водите. Оплата та чайові надходять на ваш рахунок BuckMe або готівкою, а статистика зберігається для кожного збереження. Install копіює скрипти в кожен вибраний раннер. Check for updates порівнює з найновішим релізом, а Delete видаляє лише файли Ober Driver.
Open settings ||| Відкрити налаштування
Open the Larp More Better GitHub page in your browser. ||| Відкрити сторінку Larp More Better на GitHub у браузері.
Other Runners ||| Інші runner
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart додає магазин до сюжетного режиму VODKA. Його застосунок на телефоні продає автомобілі, будинки, бізнеси, човни та меблі з каталогу Pandakea. Відкрийте телефон у грі, щоб переглядати й купувати. Працює офлайн, лише в сюжетному режимі. Install копіює мод у Vodka. Перше встановлення завантажує повний пакет; наступні встановлення та оновлення завантажують лише DLL.
Phone Apps ||| Застосунки телефона
Pick a release from the list. ||| Виберіть реліз зі списку.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| Натисніть
Remove JF PC Native Controls ||| Видалити JF PC Native Controls
Remove Ober Driver from the runners ||| Видалити Ober Driver з раннерів
Remove VISE from the runners ||| Видалити VISE з раннерів
Remove the ViceX files (only the ones ViceX added) ||| Видалити файли ViceX (лише ті, що додав ViceX)
Remove x3GPS.dll (only the copy the launcher made) ||| Видалити x3GPS.dll (лише копію, створену лаунчером)
Ride-hailing job ||| Робота з викликом таксі
Runner ||| РАНЕР
Shop mod ||| Мод магазину
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| Параметри графіки гри (роздільна здатність, частота кадрів, апскейлер та інше).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| Папка модів Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Відображається після встановлення Larp More Better. Папку тут змінити не можна.
The newest release. ||| Найновіший реліз.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| Меню трейнера та онлайн-кооперативу для раннерів DirectX 12. Створюйте транспорт і персонажів, змінюйте параметри гравця та світу та грайте разом онлайн у кооперативних сесіях. Install запитує, для якого раннера він призначений. Відкрийте його в грі клавішею
Trainer menu and script loader ||| Меню трейнера і завантажувач скриптів
Trainers ||| Трейнери
Update now ||| Оновити зараз
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| Версія: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX — безкоштовний трейнер для сюжетного режиму GTA VI: 438 опцій 12 мовами, без телеметрії. Натисніть
in the game to open the menu. ||| у грі, щоб відкрити меню.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod — розширювач скриптів, на якому працюють меню трейнера, скрипти Luau та багато модів. Відкрийте меню трейнера в грі клавішею
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI додає меню трейнера, яке відкривається прямо в грі, з параметрами, які ви вмикаєте під час гри. Install завантажує worldsmith.dll і копіює його в кожен вибраний раннер. Пропонуються лише встановлені раннери. Перезапустіть гру, потім натисніть
for Darner, and ||| для Darner, а також
for ReVIctory. ||| для ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| для Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy та Original CNF,
opens and closes its menu. Works on game build 1.0.2.1 only. ||| відкриває та закриває його меню. Працює лише на збірці гри 1.0.2.1.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| під час гри, щоб відкрити меню клавіш. Натисніть клавішу, потім натисніть нову. Налаштування клавіш відкривають native-bindings.ini, де зберігаються клавіші.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS покращує GPS у грі. Його маршрут проходить розумними дорогами, включно з дорогами з односторонім рухом, і прямує до кращого боку мітки. Він прокладає маршрут за найкоротшою відстанню, а не найшвидшим, і дозволяє налаштувати масштаб міні-карти. Клавіша:
Add JF PC Native Controls to which runner? ||| До якого раннера додати JF PC Native Controls?
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| Додає ідентифікатори Ultimate Edition та Vice City Pack до параметрів запуску (
Auto Save cannot replace a shared saves folder. ||| Автозбереження не може замінити спільну папку збережень.
Automatic backup: ||| Автоматична резервна копія:
CNF-Larp was copied to ||| CNF-Larp скопійовано до
Check failed: ||| Перевірка не вдалася:
Check the Custom Runner URL and source folder ||| Перевірте URL власного раннера та папку джерела
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| Порівнює найновіший реліз VIctory - Bogdy з встановленим. Нічого не завантажується.
Choose a VIctory - Bogdy mod ||| Виберіть мод VIctory - Bogdy
Choose a VIctory - Bogdy release to install: ||| Виберіть реліз VIctory - Bogdy для встановлення:
Choose a release to install. ||| Виберіть реліз для встановлення.
Choose a release: ||| Виберіть реліз:
Choose the saves folder ||| Виберіть папку збережень
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| Виберіть свою відеокарту. Для неї буде налаштовано файли середовища, параметри запуску та налаштування гри.
Close any running game and wait for save or folder operations to finish before restoring. ||| Закрийте всі запущені ігри та дочекайтеся завершення операцій зі збереженнями або папками перед відновленням.
Close any running game and wait for save or folder operations to finish first. ||| Спочатку закрийте всі запущені ігри та дочекайтеся завершення операцій зі збереженнями або папками.
Close the game first, then install JF PC Native Controls. ||| Спочатку закрийте гру, потім встановіть JF PC Native Controls.
Close the game first, then install PandaMart. ||| Спочатку закрийте гру, потім встановіть PandaMart.
Close the game first, then remove JF PC Native Controls. ||| Спочатку закрийте гру, потім видаліть JF PC Native Controls.
Close the game first, then remove PandaMart. ||| Спочатку закрийте гру, потім видаліть PandaMart.
Cool Start failed: ||| Cool Start не вдалося:
Could not check for updates. See the log. ||| Не вдалося перевірити оновлення. Див. журнал.
Could not check the release page: ||| Не вдалося перевірити сторінку релізу:
Could not delete darner.exe: ||| Не вдалося видалити darner.exe:
Could not delete everything about ReVIctory: ||| Не вдалося видалити все про ReVIctory:
Could not delete everything about darner: ||| Не вдалося видалити все про darner:
Could not delete everything: ||| Не вдалося видалити все:
Could not delete victory.exe: ||| Не вдалося видалити victory.exe:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Не вдалося визначити папку даних Vodka. Перевірте LARP_DATA_DIR у параметрах запуску.
Could not download Custom Radio with Vise Mod: ||| Не вдалося завантажити Custom Radio with Vise Mod:
Could not download Kerosene: ||| Не вдалося завантажити Kerosene:
Could not download Menyoo DX12: ||| Не вдалося завантажити Menyoo DX12:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Не вдалося знайти папку даних Vodka. Перевірте LARP_DATA_DIR у параметрах запуску.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| Не вдалося отримати інсталятор Custom Radio with Vise Mod для його видалення:
Could not install SumoNoir Achievements: ||| Не вдалося встановити SumoNoir Achievements:
Could not install World Smith Trainer VI: ||| Не вдалося встановити World Smith Trainer VI:
Could not load the other releases from the release page: ||| Не вдалося завантажити інші релізи зі сторінки релізів:
Could not load the saves list: ||| Не вдалося завантажити список збережень:
Could not move CNF-Larp: ||| Не вдалося перемістити CNF-Larp:
Could not move everything: ||| Не вдалося перемістити все:
Could not move the MiniXS folder: ||| Не вдалося перемістити папку MiniXS:
Could not move the Vodka folder: ||| Не вдалося перемістити папку Vodka:
Could not move the file: ||| Не вдалося перемістити файл:
Could not open browser: ||| Не вдалося відкрити браузер:
Could not open native-bindings.ini: ||| Не вдалося відкрити native-bindings.ini:
Could not open the file: ||| Не вдалося відкрити файл:
Could not open the folder: ||| Не вдалося відкрити папку:
Could not open the music folder: ||| Не вдалося відкрити папку музики:
Could not open truekeys.ini: ||| Не вдалося відкрити truekeys.ini:
Could not read local saves: ||| Не вдалося прочитати локальні збереження:
Could not read settings: ||| Не вдалося прочитати налаштування:
Could not read the Custom Radio with Vise Mod release page: ||| Не вдалося прочитати сторінку релізу Custom Radio with Vise Mod:
Could not read the Custom Radio with Vise Mod releases: ||| Не вдалося прочитати релізи Custom Radio with Vise Mod:
Could not read the Ober Driver release page: ||| Не вдалося прочитати сторінку релізу Ober Driver:
Could not read the SumoNoir Achievements release page: ||| Не вдалося прочитати сторінку релізу SumoNoir Achievements:
Could not read the SumoNoir Achievements releases: ||| Не вдалося прочитати релізи SumoNoir Achievements:
Could not read the VISE release page: ||| Не вдалося прочитати сторінку релізу VISE:
Could not read the World Smith Trainer VI release page: ||| Не вдалося прочитати сторінку релізу World Smith Trainer VI:
Could not read the World Smith Trainer VI releases: ||| Не вдалося прочитати релізи World Smith Trainer VI:
Could not rename the folder to CNF-Larp: ||| Не вдалося перейменувати папку на CNF-Larp:
Could not start darner.exe: ||| Не вдалося запустити darner.exe:
Could not start the Custom Radio with Vise Mod installer: ||| Не вдалося запустити інсталятор Custom Radio with Vise Mod:
Could not start the Kerosene script: ||| Не вдалося запустити скрипт Kerosene:
Could not start the Menyoo installer: ||| Не вдалося запустити інсталятор Menyoo:
Delete Achievements.dll from: ||| Видалити Achievements.dll з:
Delete everything in the mods folder of ||| Видалити все в папці модів
Delete failed: ||| Видалення не вдалося:
Delete worldsmith.dll from: ||| Видалити worldsmith.dll з:
Download ||| Завантажити
Download the newest Stable or Experimental source and build it. ||| Завантажте найновіше стабільне або експериментальне джерело та зберіть його.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| Завантажте файли середовища для Larp More Better. "Download all" розміщує кожен файл у своїй папці bin, поруч із larp.exe.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| Завантажує найновіший реліз VIctory - Bogdy і розпаковує його в
ERROR: ||| ПОМИЛКА:
Failed to delete FoxHound: ||| Не вдалося видалити FoxHound:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| Лише при першому запуску: Vodka-RDNA компілює шейдери на вашій карті AMD. Це може тривати близько 10–25 хвилин, а завантаження повільні, тож не закривайте її.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub не надав контрольну суму SHA-256 для цього завантаження PandaMart, тож її неможливо перевірити. Встановити все одно?
Input: ||| Вхід:
Install " ||| Встановити "
Install Larp More Better first. ||| Спочатку встановіть Larp More Better.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| Встановіть VISE у вибрані раннери. Раннери, які не встановлені, вибрати не можна.
Install VIctory - Bogdy first (Install / Update). ||| Спочатку встановіть VIctory - Bogdy (Install / Update).
Install ViceX ||| Встановити ViceX
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| Спочатку встановіть Vodka. PandaMart піде в папку модів поруч із vodka.exe.
Install cancelled because a game, backup, or folder operation started while downloading. ||| Встановлення скасовано, бо під час завантаження розпочалася гра, резервне копіювання або операція з папкою.
Install cancelled. ||| Встановлення скасовано.
Install did not finish. Check the log. ||| Встановлення не завершено. Перевірте журнал.
Install failed: ||| Встановлення не вдалося:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| Встановіть скрипт Ober Driver у вибрані раннери. Раннери без VISE 0.9.0 або новішого не можна вибрати.
Install x3GPS ||| Встановити x3GPS
Installed (manual install). ||| Встановлено (ручне встановлення).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| Не вдалося встановити Leonida Exchange:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| Може не працювати на всіх раннерах. Відомо, що працює на Vodka, Larpcity, Larp More Better та Original Larp.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile не запустився:
NVIDIA driver profile ||| Профіль драйвера NVIDIA
NVIDIA profile command timed out. ||| Час очікування команди профілю NVIDIA минув.
NVIDIA profile query timed out. ||| Час очікування запиту профілю NVIDIA минув.
NVIDIA profile… ||| Профіль NVIDIA…
NVIDIA shader heap unavailable. ||| Shader heap NVIDIA недоступний.
New Setup: MiniXS ||| Нове налаштування: MiniXS
No Custom Radio with Vise Mod release with ||| Немає релізу Custom Radio with Vise Mod з
No ViceX release with a vX.Y.Z tag was found. ||| Не знайдено релізу ViceX з тегом vX.Y.Z.
No release with a zip was found on the release page. ||| На сторінці релізів не знайдено релізу із zip-файлом.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| Жоден раннер не має встановленого VISE 0.9.0 або новішого. Спочатку встановіть VISE (картка Vise Mod).
No saves folder yet: ||| Папки збережень ще немає:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| Жоден підтримуваний раннер ще не встановлено. Спочатку встановіть Vodka, Vodka-RDNA, Larpcity, Larp More Better або VIctory - Bogdy.
No supported runner was found on this computer. ||| На цьому комп'ютері не знайдено підтримуваних раннерів.
No verified saves folder is available for the selected runners. ||| Для вибраних раннерів немає перевіреної папки збережень.
No x3GPS release with a vX.Y.Z tag was found. ||| Не знайдено релізу x3GPS з тегом vX.Y.Z.
Not saved: ||| Не збережено:
Other mods in these runners still use VISE: ||| Інші моди в цих раннерах досі використовують VISE:
Output: ||| Вихід:
Pre-Settings did not finish: ||| Попередні налаштування не завершено:
PresentMon ||| PresentMon
Re-Save failed: ||| Повторне збереження не вдалося:
Re-Saved: ||| Збережено повторно:
Remove Leonida Exchange from: ||| Видалити Leonida Exchange з:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| Видалити PandaMart з папки модів VODKA? Його DLL і каталог буде видалено. pandamart.ini (ваші налаштування) і ваші збереження буде збережено.
Removed the ViceX files. ||| Файли ViceX видалено.
Removed x3GPS. ||| x3GPS видалено.
Restore " ||| Відновити "
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| Вибрати
Select Modmee Version ||| Виберіть версію Modmee
Select Version - VIctory - Bogdy ||| Вибрати версію - VIctory - Bogdy
Select version ||| Вибрати версію
Set your Game Folder in the launcher settings first. ||| Спочатку вкажіть папку гри в налаштуваннях лаунчера.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| Налаштування попередніх налаштувань. Застосування профілю NVIDIA…
Setting up Pre-Settings. Downloading: ||| Налаштування попередніх налаштувань. Завантаження:
Setting up Pre-Settings. Writing launch options… ||| Налаштування попередніх налаштувань. Запис параметрів запуску…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| Налаштування завершено. Запустіть гру один раз: її графічні налаштування буде записано, щойно гра створить свій файл налаштувань.
Setup complete. You can start the game now. ||| Налаштування завершено. Тепер можна запустити гру.
Shader Replace ||| Shader Replace
Skipped ||| Пропущено
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| Для цього раннера ще щось працює. Дочекайтеся завершення або зупиніть гру на його сторінці.
That runner no longer has a saves folder. ||| У цього раннера більше немає папки збережень.
The Vodka folder was moved to: ||| Папку Vodka переміщено до:
The game's settings file is not there yet. Run Configure and start the game once. ||| Файлу налаштувань гри ще немає. Запустіть Configure і запустіть гру один раз.
The previous shared saves were kept at ||| Попередні спільні збереження збережено в
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| Завантаження середовища не завершено. Нічого іншого не змінено. Перевірте журнал і спробуйте знову.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| Ті самі параметри, що й у меню F10 гри. Зміни зберігаються одразу; гра зчитує їх під час запуску.
The save folder is gone. Start the game once, then press Refresh. ||| Папки збережень більше немає. Запустіть гру один раз, потім натисніть Refresh.
The settings file could not be read: ||| Не вдалося прочитати файл налаштувань:
The update is ready. It installs when the running install or game has finished. ||| Оновлення готове. Його буде встановлено, коли поточне встановлення або гра завершаться.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Цей реліз JF PC Native Controls не має списку SHA-256, тож його завантаження неможливо перевірити. Встановити все одно?
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| Використати попередні налаштування -
Use Pre-Settings for AMD ||| Використати попередні налаштування для AMD
Use Pre-Settings for Nvidia ||| Використати попередні налаштування для Nvidia
VISE was not removed, because its installer could not be downloaded: ||| VISE не видалено, бо його інсталятор не вдалося завантажити:
ViceX is not installed for any runner. ||| ViceX не встановлено для жодного раннера.
Vodka now uses ||| Vodka тепер використовує
Wait until LMB has finished. ||| Дочекайтеся завершення LMB.
Which runner is ViceX for? ||| Для якого раннера ViceX?
Which runner is x3GPS for? ||| Для якого раннера x3GPS?
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe потрібно завантажити в папку, де знаходяться файли гри та exe гри
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini створюється під час першого запуску гри з модом. Запустіть гру один раз, закрийте її, потім натисніть цю кнопку ще раз.
x3GPS is not installed for any runner. ||| x3GPS не встановлено для жодного раннера.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| Працює з: Darner, Larpcity (спільнота), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| Працює з: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| Працює з: Vodka, Larpcity (спільнота), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| Працює з: Vodka, Larpcity (спільнота), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Працює з: Vodka, Larpcity (спільнота), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| Працює з: Vodka, Vodka-RDNA, Larpcity (спільнота), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| Працює з: Vodka, Vodka-RDNA, Larpcity (спільнота), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| Працює з: Vodka, Vodka-RDNA, Larpcity (спільнота), Larp More Better, VIctory - Bogdy. «Встановити» додає його до кожного з цих, що встановлено. У Larpcity, Larp More Better та VIctory - Bogdy змінюється їхній env.ini; ваш власний env.ini зберігається як env-old.ini і повертається за допомогою «Видалити».
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Працює з: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (спільнота), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Працює з: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (спільнота), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| Працює з: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: не знайдено встановлених раннерів для оновлення.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| Оскільки Vodka більше не працює на збірках, ваші моди видалено. Завантажте їх знову на сторінці Mods.
# ---- VI:MP: the mod card, the Servers tab and its messages
Install VI:MP ||| Встановити VI:MP
Stable ||| Стабільна
Staging (beta) ||| Staging (бета)
Another version ||| Інша версія
Installs the newest stable release and keeps following Stable. ||| Встановлює найновіший стабільний реліз і далі стежить за стабільними версіями.
Installs the newest beta and keeps following Staging, to play on servers that run it. ||| Встановлює найновішу бету і далі стежить за Staging, щоб грати на серверах, які її використовують.
Pick any release and stay on it, to join a server that runs it. ||| Виберіть будь-який реліз і залишайтеся на ньому, щоб приєднатися до сервера, який його використовує.
Servers ||| Сервери
Servers for VI:MP ||| Сервери VI:MP
Opens the list of public servers. ||| Відкриває список публічних серверів.
Install VI:MP from the Mods tab to see its servers and join them. ||| Встановіть VI:MP на вкладці «Моди», щоб бачити його сервери та приєднуватися до них.
Install it for a runner, then pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2. ||| Встановіть його для ранера, потім виберіть сервер на вкладці «Сервери VI:MP» і натисніть «Приєднатися» або запустіть гру та натисніть F2.
Pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2 to choose one in the game. ||| Виберіть сервер на вкладці «Сервери VI:MP» і натисніть «Приєднатися» або запустіть гру та натисніть F2, щоб вибрати його в грі.
Multiplayer for Larp and its forks, with servers and resources in FiveM's style: see each other, drive, fight, chat and talk together. Install asks which runner it is for and keeps VI:MP up to date with its own updater. Host server explains how to run a server. ||| Мультиплеєр для Larp та його форків із серверами й ресурсами в стилі FiveM: бачте одне одного, їздіть, бийтеся, листуйтеся та розмовляйте разом. «Встановити» запитує, для якого він ранера, і підтримує VI:MP в актуальному стані його власним засобом оновлення. «Host server» пояснює, як запустити сервер.
Works with: Vodka, Vodka-RDNA, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Працює з: Vodka, Vodka-RDNA, VIctory - Bogdy, Larpcity (спільнота), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Public VI:MP servers, from  ||| Публічні сервери VI:MP, з 
vimp.app ||| vimp.app
Install VI:MP to join these servers ||| Встановіть VI:MP, щоб приєднатися до цих серверів
VI:MP is the multiplayer mod these servers run. Install it once for a runner on the Mods page, then Join starts that runner's game on the server you pick. ||| VI:MP — це мод для мультиплеєра, який використовують ці сервери. Встановіть його один раз для ранера на сторінці «Моди», і тоді «Приєднатися» запускатиме гру цього ранера на вибраному сервері.
Play on ||| Грати через
Your name ||| Ваше ім’я
The name over your head. Empty: VI:MP's own setting, else this PC's name. ||| Ім’я над вашою головою. Якщо порожньо: налаштування самого VI:MP, інакше ім’я цього ПК.
Search ||| Шукати
Server ||| Сервер
Players ||| Гравці
Server version ||| Версія сервера
Official ||| Офіційний
Asks for a password ||| Запитує пароль
Join ||| Приєднатися
Join server ||| Приєднання до сервера
No servers are online right now. ||| Зараз немає серверів онлайн.
No server matches your search. ||| Жоден сервер не відповідає пошуку.
{n0} servers · {n1} players · updated {2} ||| Серверів: {n0} · гравців: {n1} · оновлено {2}
Could not load the list: {0} ||| Не вдалося завантажити список: {0}
VI:MP is not installed for any runner yet. Install it now? ||| VI:MP ще не встановлено для жодного ранера. Встановити зараз?
A game is already starting or running from the launcher. Close it first. ||| Гра вже запускається або працює з лаунчера. Спочатку закрийте її.
{0} runs VI:MP {1} and you have {2}. Switch to {3} and join? ||| {0} використовує VI:MP {1}, а у вас {2}. Перейти на {3} і приєднатися?
No joins with {0}: most servers refuse an older version. ||| «Ні» — приєднатися з {0}: більшість серверів не приймає старіші версії.
Could not switch the version: {0} ||| Не вдалося змінити версію: {0}
Starting {0} on {1}... ||| Запуск {0} на {1}...
{0} is starting on {1}. The game connects once it has loaded. ||| {0} запускається на {1}. Гра під’єднається, щойно завантажиться.
Could not join: {0} ||| Не вдалося приєднатися: {0}
{0} asks for a password. ||| {0} запитує пароль.
Which runner is VI:MP for? ||| Для якого ранера VI:MP?
Install VI:MP (Old) ||| Встановити VI:MP (стару версію)
Select VI:MP Version ||| Вибір версії VI:MP
Could not read the latest version. ||| Не вдалося дізнатися найновішу версію.
Check failed: {0} ||| Не вдалося перевірити: {0}
No {0} release found. ||| Реліз {0} не знайдено.
vimp.exe is missing. ||| Немає файлу vimp.exe.
vimp.exe is missing, so the client cannot be removed. ||| Немає файлу vimp.exe, тому клієнт не можна видалити.
Switching VI:MP to {0}... ||| Перемикання VI:MP на {0}...
No VI:MP zip in {0}. ||| У {0} немає zip-файлу VI:MP.
{0} has no vimp.exe. ||| У {0} немає vimp.exe.
Installing the client for {0}... ||| Встановлення клієнта для {0}...
Installed for {0}. Join a server from the Servers for VI:MP tab, or start the game and press F2. ||| Встановлено для {0}. Приєднайтеся до сервера на вкладці «Сервери VI:MP» або запустіть гру та натисніть F2.
Delete VI:MP ||| Видалити VI:MP
Delete VI:MP from {0}? ||| Видалити VI:MP з {0}?
VI:MP is not installed for any runner. ||| VI:MP не встановлено для жодного ранера.
Delete failed: {0} ||| Не вдалося видалити: {0}
Also delete VI:MP's program files ({0})? ||| Також видалити файли програми VI:MP ({0})?
VI:MP was deleted. ||| VI:MP видалено.
# ---- Save folders of Vodka-RDNA and VIctory - Bogdy, and Lost your saves
Vodka-RDNA Save folder ||| Папка збережень Vodka-RDNA
VIctory - Bogdy Save folder ||| Папка збережень VIctory - Bogdy
Found automatically: %LOCALAPPDATA%\vodka-rdna\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: %LOCALAPPDATA%\vodka-rdna\data\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Found automatically: VIctory - Bogdy data folder\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Знаходиться автоматично: папка даних VIctory - Bogdy\<TITLE_ID>\saves. Ідентифікатор гри (title ID) різний на кожному комп’ютері, тому лаунчер шукає його за вас. Папку тут змінити не можна.
Lost your saves? Click here ||| Зникли збереження? Натисніть тут
Moves your saves from the old larp folder into the Vodka folder. ||| Переміщує ваші збереження зі старої папки larp до папки Vodka.
Shared saves are on for Vodka. Moving the saves now would break the next launch. ||| Для Vodka увімкнено спільні збереження. Якщо перемістити збереження зараз, наступний запуск не вдасться.
Turn shared saves off in Save > Folders first, then press this button again. ||| Спочатку вимкніть спільні збереження в розділі «Збереження» > «Папки», потім натисніть цю кнопку ще раз.
No saves were found in the old larp folder. ||| У старій папці larp збережень не знайдено.
If you lost your saves, ask for help on Discord: {0} ||| Якщо ваші збереження зникли, попросіть допомоги в Discord: {0}
Your saves could not be moved: {0} ||| Не вдалося перемістити ваші збереження: {0}
Close Vodka and any game windows, then try again. ||| Закрийте Vodka та всі вікна гри, потім спробуйте ще раз.
Your saves were recovered. ||| Ваші збереження відновлено.
They are now in {0}. ||| Тепер вони в {0}.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| Одразу в гру, нічого не натискаючи
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| Пропускає два натискання, на які гра чекає перед стартом: стартовий екран ACCOUNT PICKER / PLAYER і повідомлення «Controller Disconnected», яке було б після нього. Гра одразу переходить від компіляції шейдерів до завантаження вашого останнього збереження.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| Жодне введення не надсилається й не підробляється: мод запускає код самої гри, до якого веде натискання. Клавіатура, миша чи контролер потім працюють як завжди.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Працює з: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Мод змінює код самої гри в пам'яті, тож ранер не важливий. Встановлення питає, який ранер його отримає, і копіює larp_skip_player_inputs.dll у його теку mods. Лише версія гри 1.0.2.1: на будь-якій іншій версії мод нічого не змінює.
Open log ||| Відкрити журнал
Remove Skip Player Inputs ||| Видалити Skip Player Inputs
Add Skip Player Inputs to which runner? ||| До якого ранера додати Skip Player Inputs?
Close the game first, then install Skip Player Inputs. ||| Спочатку закрийте гру, потім встановіть Skip Player Inputs.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Цей випуск Skip Player Inputs не має списку SHA-256, тож завантаження неможливо перевірити. Все одно встановити?
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0} встановлено в {1}. Наступний запуск одразу веде в гру.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| Мод пише журнал під час першого запуску гри з ним. Запустіть гру один раз, потім натисніть тут знову.
Could not open the log: {0} ||| Не вдалося відкрити журнал: {0}
Close the game first, then remove Skip Player Inputs. ||| Спочатку закрийте гру, потім видаліть Skip Player Inputs.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| Видалити Skip Player Inputs? Його DLL видаляється з кожного ранера, де вона є. Під час наступного запуску стартовий екран повернеться.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| Не знайдено випуску Skip Player Inputs із larp_skip_player_inputs.dll.
Get DLSS Runtime ||| Отримати файли DLSS
Get FSR Runtime ||| Отримати файли FSR
Get SDL3 (Controller Support) ||| Отримати SDL3 (підтримка контролерів)
Downloading SDL3... ||| Завантаження SDL3...
SDL3.dll is in the Darner folder. ||| SDL3.dll у теці Darner.
SDL3 download failed. See the log. ||| Не вдалося завантажити SDL3. Див. журнал.
Download the DLSS, FSR and SDL3 files Darner can use. ||| Завантажує файли DLSS, FSR і SDL3, які може використовувати Darner.
Graphics card ||| Відеокарта
Move Runner folder to another location ||| Перемістити теку раннера в інше місце
Check updates for all mods ||| Перевірити оновлення всіх модів
Update all mods ||| Оновити всі моди
Another mod is being installed or checked. Wait for it to finish. ||| Встановлюється або перевіряється інший мод. Дочекайтеся завершення.
Close the game first, then update the mods. ||| Спочатку закрийте гру, потім оновіть моди.
Checking {0}... ||| Перевірка {0}...
Updating {0}... ||| Оновлення {0}...
Updates available: ||| Доступні оновлення:
Updated: ||| Оновлено:
Could not check or update: ||| Не вдалося перевірити або оновити:
All installed mods are up to date. ||| Усі встановлені моди оновлені.
Music in the game's radio ||| Музика в ігровому радіо
""";
}
