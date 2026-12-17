// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Traditional Chinese text. Keep placeholders and literal command lines intact.
public static partial class Localizer
{
    private const string ZhHantData = """
- New Update available ||| - 有新版本可用
Minimize ||| 最小化
Maximize / Restore ||| 最大化 / 還原
Close ||| 關閉
Github Page ||| GitHub 頁面
Home ||| 首頁
Launch ||| 啟動
Save ||| 存檔
Mods ||| 模組
Port Status ||| 移植進度
Runners ||| 執行器
Settings ||| 設定
Language ||| 語言
A new launcher update is available ||| 啟動器有新版本可用
Questions & Requests? ||| 有問題或建議嗎？
Collapse menu ||| 收合選單
Expand menu ||| 展開選單
General ||| 一般
Library ||| 媒體庫
More ||| 更多
Show runner pages ||| 顯示執行器頁面
Hide runner pages ||| 隱藏執行器頁面
Latest ||| 最新
Contributors ||| 貢獻者
release ||| 個版本
releases ||| 個版本
Newer ||| 較新
Older ||| 較舊
change ||| 項變更
changes ||| 項變更
areas ||| 個方面
fix ||| 項修正
fixes ||| 項修正
Fix ||| 修正
Click here ||| 按一下這裡
Rename this runner ||| 重新命名這個執行器
Launch options for this runner ||| 這個執行器的啟動選項
Runner Status ||| 執行器狀態
Please select a runner ||| 請選擇執行器
Runner Settings ||| 執行器設定
GPU: Off ||| GPU：關閉
Console: OFF ||| 主機：關閉
Console: N/A ||| 主機：不適用
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| 請依顯示卡選擇 AMD 或 Nvidia。選取「關閉」即可停用建議設定。
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| 點選可在此執行器的 Xbox Series X、Xbox Series S 和關閉之間迴圈切換。
↻  Update Source ||| ↻  更新原始碼
Download or update the runner's source with git. Nothing is built or run. ||| 使用 Git 下載或更新執行器的原始碼。這個步驟僅更新原始碼。
Install / Update ||| 安裝 / 更新
⚙  Build ||| ⚙  建置
Build the source that is already downloaded. The source is not updated. ||| 建置已下載的原始碼。不會更新原始碼。
▶  Launch Game ||| ▶  啟動遊戲
Ultrawide (native) ||| 超寬螢幕（原生）
Start maximized ||| 啟動時將視窗最大化
Emulator version: - ||| 模擬器版本：-
Emulator version: not installed ||| 模擬器版本：未安裝
Emulator version: unknown ||| 模擬器版本：未知
Emulator version: {0} ||| 模擬器版本：{0}
Source: {0} · not built yet ||| 原始碼：{0} · 尚未建置
Source: {0} · built: {1} ||| 原始碼：{0} · 已建置：{1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| 請前往「設定」，選擇遊戲資料夾和執行檔。
Send ||| 傳送
Git is unavailable ||| Git 不可用
Downloaded, not built ||| 已下載，未建置
Not installed ||| 未安裝
Checking for updates... ||| 正在檢查更新...
Source newer than build ||| 原始碼比建置版本新
Up to date ||| 已是最新
New update available ||| 有新版本可用
Could not check for updates ||| 無法檢查更新
Best with Both ||| 最佳搭配：兩者
Best with AMD ||| 最佳搭配：AMD
Best with Nvidia ||| 最佳搭配：Nvidia
Best with Unknown ||| 最佳搭配：未知
Custom GitHub Repository ||| 自訂 GitHub 存放庫
Green: Runner is installed and up to date. ||| 綠色：執行器已安裝且為最新。
Red: Runner repository was deleted or is no longer working. ||| 紅色：執行器存放庫已被刪除或已失效。
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| 黃色：上游有新原始碼（更新原始碼），或已下載但尚未建置（建置）。
Yellow: Runner is installed, but an update is available. ||| 黃色：執行器已安裝，但有可用更新。
Black: Runner is not built yet. ||| 黑色：執行器尚未建置。
Black: Runner is not installed yet. ||| 黑色：執行器尚未安裝。
Welcome to Americas Launcher ||| 歡迎使用 Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| 安裝一個執行器，選擇你的設定，然後啟動你自己的遊戲副本。本啟動器永久免費。
Quick Play ||| 快速啟動
Start setup ||| 開始配置
Check Update ||| 檢查更新
Build ||| 建置
Play ||| 開始遊戲
Update ||| 更新
Quick Play settings ||| 快速啟動設定
Change Settings ||| 變更設定
New Setup ||| 新建配置
Delete Setup ||| 刪除配置
Planned / Future Updates ||| 計劃 / 未來更新
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  更多啟動器語言將陸續新增（英語、俄語、西班牙語、法語、土耳其語、波蘭語、葡萄牙語和簡體中文已可用）。
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  將加入 Kelvaroq 執行器。它仍由其開發者製作中，釋出後會加入這裡。
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  將支援執行器更新，啟動器也會隨之保持最新。
Release Notes ||| 版本資訊
Record run ||| 開始擷取
Frame count ||| 影格數
Slowest {0} · FPS ||| 最慢 {0} · FPS
Measure performance ||| 測量效能
Use the same route and settings. FPS is based on PresentMon intervals. ||| 請使用相同的路線和設定。FPS 根據 PresentMon 時間間隔計算。
Import CSV ||| 匯入 CSV
Copy report ||| 複製報告
Export JSON ||| 匯出 JSON
Clear results ||| 清除結果
Average FPS ||| 平均 FPS
Duration (s) ||| 持續時間（秒）
Swap chains ||| 交換鏈
Start a game or import a PresentMon CSV. ||| 請啟動遊戲或匯入 PresentMon 的 CSV 檔案。
Run this PresentMon console? Capture starts after 5 seconds. ||| 執行此 PresentMon 主控台程式？將於 5 秒後開始擷取。
Reports include measurements only. ||| 報告僅包含測量資料。
Capture failed. Check the game and PresentMon. ||| 擷取失敗。請檢查遊戲和 PresentMon。
Choose a CSV for one process with MsBetweenPresents. ||| 請選擇含有 MsBetweenPresents 欄的單一處理程序 CSV 檔案。
Report copied. ||| 已複製報告。
Copy or save log ||| 複製或儲存記錄
Copy log ||| 複製記錄
Save log ||| 儲存記錄
Log copied. ||| 已複製記錄。
Common paths are hidden. Remove any remaining personal details before sharing. ||| 已隱藏常用路徑。分享前請移除其他個人資訊。
Apply ||| 套用
Vodka in Larp Based ||| Larp Based 中的 Vodka
Gimzzy in Larp Based ||| Larp Based 中的 Gimzzy
Not every runtime is required to run the game. You can download only the ones you need. ||| 執行遊戲不需要所有執行階段元件。只要下載需要的元件即可。
Buy me a coffee ||| 請我喝杯咖啡
Runner: {0}. Check Update, Build, then Play. ||| 執行器：{0}。請依次檢查更新、建置，然後開始遊戲。
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| 只需配置一次：選擇執行器及其設定。之後只需檢查更新、建置和開始遊戲。
Darner has nothing to build: Update downloads darner.exe. ||| Darner 無需建置：更新會直接下載 darner.exe。
Setup saved. Press Check Update. ||| 配置已儲存。請按檢查更新。
Checking... ||| 正在檢查...
darner.exe is not downloaded yet. Press Update. ||| darner.exe 尚未下載。請按更新。
A new release is available ({0}). Press Update. ||| 有新版本可用（{0}）。請按更新。
A new release is available. Press Update. ||| 有新版本可用。請按更新。
Up to date. ||| 已是最新。
Not installed yet. Press Update to download it, then Build. ||| 尚未安裝。請按更新下載，然後建置。
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| 此自訂執行器還沒有 GitHub 網址。請使用齒輪 > 更改設定。
Could not read the latest release. ||| 無法讀取最新版本。
Could not check (offline or git missing). ||| 無法檢查（離線或缺少 git）。
Could not check: {0} ||| 無法檢查：{0}
Rename runner ||| 重新命名執行器
Name for this Custom Runner: ||| 此自訂執行器的名稱：
OK ||| 確定
Cancel ||| 取消
Next ||| 下一步
1. Choose the runner for Quick Play: ||| 1. 選擇用於快速開始的執行器：
Darner: DLSS settings ||| Darner：DLSS 設定
{0}: Custom Runner settings ||| {0}：自訂執行器設定
{0}: Recommended settings & Launch options ||| {0}：建議設定與啟動選項
Save and finish setup ||| 儲存並完成配置
Save and close ||| 儲存並關閉
New Custom Runner ||| 新增自訂執行器
{0}: settings ||| {0}：設定
Add runner ||| 新增執行器
Enter the GitHub URL of this Custom Runner first. ||| 請先輸入此自訂執行器的 GitHub 網址。
Delete the Quick Play setup? Installed runners and their settings are kept. ||| 刪除快速開始配置？已安裝的執行器及其設定會保留。
Start a new setup? It replaces the current one. ||| 開始新的配置？它將替換當前配置。
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| 原為 Nvidia - VIctory：已更名為 Darner，但執行方式不變。搭配 Nvidia 效果最佳。安裝會從 git.gtahub.st 上的 Darner 釋出頁下載最新的 darner.exe；使用畫格生成開始遊戲會啟動它並在下方顯示記錄。
1. Get the runner ||| 1. 獲取執行器
Install ▾ ||| 安裝 ▾
Install last ||| 安裝最新版
Install old ||| 安裝舊版
Downloads the newest darner.exe. ||| 下載最新的 darner.exe。
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| 安裝最新版會下載最新的 darner.exe。安裝舊版可選擇較早的版本。兩者都會詢問儲存位置。
Pick an earlier release of darner.exe, for when the newest one is broken. ||| 選擇較早的 darner.exe 版本，用於最新版出現問題時。
Install an older version ||| 安裝舊版本
Choose a release of darner.exe to download: ||| 選擇要下載的 darner.exe 版本：
Loading releases... ||| 正在載入版本列表...
Could not load the releases: {0} ||| 無法載入版本列表：{0}
No releases with a darner.exe were found. ||| 未找到包含 darner.exe 的版本。
{0}  (installed) ||| {0}  （已安裝）
Check for updates ||| 檢查更新
Checks whether the runner has a newer release. ||| 檢查執行器是否有更新的版本。
2. Play ||| 2. 開始遊戲
Play with Framegen ||| 使用畫格生成開始遊戲
Starts the downloaded darner.exe. ||| 啟動已下載的 darner.exe。
Stop ||| 停止
3. DLSS settings ||| 3. DLSS 設定
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| 與遊戲內 F1 選單相同的設定，儲存到 darner-settings.txt（只修改這些項，檔案其餘內容保持不變）。在下次啟動時生效。
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| 要更改這些設定，請安裝 Darner 執行器並執行一次遊戲。執行時設定檔案會自動建立。
Frame generation ||| 畫格生成
FRAME GEN TYPE ||| 畫格生成型別
FRAME RATE CAP ||| 影格速率上限
CONSOLE ||| 主機模式
SERIES X PICTURE ||| Series X 畫面
SERIES S PICTURE (sets the DLSS mode) ||| Series S 畫面（設定 DLSS 模式）
DLSS MODEL ||| DLSS 模型
MFG Unlocker (mod, RTX 20/30) ||| 多畫格生成（MFG）解鎖器（模組，RTX 20/30）
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| 非本專案提供的模組：在 RTX 20/30 系列顯示卡上啟用 DLSS 畫格生成。
FPS at the top ||| 頂部顯示影格速率
Shows the frame rate at the top of the picture. ||| 在畫面頂部顯示影格速率。
Stats panel (F3) ||| 統計面板（F3）
The stats panel in the game. ||| 遊戲內的統計面板。
Fullscreen (no border) ||| 全屏（無邊框）
Mouse capture ||| 滑鼠捕獲
Mouse and keyboard ||| 滑鼠和鍵盤
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| 使用滑鼠和鍵盤遊玩（遊戲內 F1 > 按鍵繫結可更改按鍵）。
Keybinds ||| 按鍵繫結
Preload shaders (next start only) ||| 預載入著色器（僅下次啟動）
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| 在遊戲啟動前生成所有著色器：需要一些時間，可能很久。僅在下次使用畫格生成開始遊戲時執行一次。
Other settings ||| 其他設定
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| 遊戲 F1 選單的其餘部分：畫面微調、控制方式和效能開關，使用同一個“儲存設定”按鈕儲存。
Save settings ||| 儲存設定
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| 提示：進入遊戲後，按 F1 開啟遊戲自身的設定選單（DLSS、畫格生成、影格速率上限等）。
Log ||| 記錄
Installed: {0} (release {1}) ||| 已安裝：{0}（版本 {1}）
Installed: {0} ||| 已安裝：{0}
Not installed yet. Click Install. ||| 尚未安裝。請點選安裝。
Downloading darner.exe... ||| 正在下載 darner.exe...
Downloading darner.exe... {n0}% ||| 正在下載 darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| 正在下載 darner.exe... {n0} MB
Install failed: {0} ||| 安裝失敗：{0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| 最新版本：{0}。已安裝版本未知：點選安裝以更新。
Up to date (release {0}). ||| 已是最新（版本 {0}）。
An update is available ({0} -> {1}). Click Install to update. ||| 有可用更新（{0} -> {1}）。點選安裝以更新。
Could not check (offline?). ||| 無法檢查（離線？）。
Loaded from {0} ||| 已從 {0} 載入
Saved. Applies at the next start of darner.exe. ||| 已儲存。在下次啟動 darner.exe 時生效。
Could not save: {0} ||| 無法儲存：{0}
Choose the folder with your game files and exe ||| 選擇包含遊戲檔案和執行檔的資料夾
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe 必須下載到包含遊戲檔案和遊戲執行檔的資料夾（即包含 game_scarlett_master.exe 的資料夾）。
Next, choose that folder. ||| 接下來，選擇該資料夾。
Mouse and keyboard defaults (Darner) ||| 滑鼠和鍵盤預設值（Darner）
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| 開啟“滑鼠和鍵盤”並儲存。在遊戲內按 F1 > 按鍵繫結（滑鼠和鍵盤）更改按鍵。按鍵儲存在 {0} 的 bindings.ini 中。
Sensitivity ||| 靈敏度
Move up ||| 向上移動
Move down ||| 向下移動
Move left ||| 向左移動
Move right ||| 向右移動
Right trigger (RT) ||| 右扳機（RT）
Left trigger (LT) ||| 左扳機（LT）
Left bumper (LB) ||| 左肩鍵（LB）
Right bumper (RB) ||| 右肩鍵（RB）
Left stick click (LS) ||| 左搖桿按下（LS）
Right stick click (RS) ||| 右搖桿按下（RS）
Menu ||| 選單
View ||| 檢視
D-pad up ||| 方向鍵上
D-pad down ||| 方向鍵下
D-pad left ||| 方向鍵左
D-pad right ||| 方向鍵右
Data is fetched live from  ||| 即時資料來源：
Loading... ||| 正在載入...
Refresh ||| 重新整理
Overall progress · closest effort to playable ||| 總體進度 · 最接近可玩程度
Top 3 avg: --% ||| 前 3 平均：--%
Top 3 avg: {0}% · Reached: {1} ||| 前 3 平均：{0}% · 已達成：{1}
Story progress ||| 劇情進度
Rendering ||| 渲染
Performance ||| 效能
Stability ||| 穩定性
What changed ||| 更新內容
Click any runner to open its GitHub repository in your browser. ||| 點選任意執行器，在瀏覽器中開啟其 GitHub 存放庫。
Open GitHub ↗ ||| 開啟 GitHub ↗
Standalone program. Opens its GitHub repository. ||| 獨立程式。開啟其 GitHub 存放庫。
Report a test ||| 報告測試結果
Failed to load: {0} ||| 載入失敗：{0}
All Victory-based runners support this page. ||| 所有基於 Victory 的執行器都支援此頁面。
Save folder ||| 存檔資料夾
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動查詢：%LOCALAPPDATA%\darner\data\<TITLE_ID>\saves。每臺電腦的標題 ID 不同，因此啟動器會為你查詢。此處無法更改資料夾。
Open save folder ||| 開啟存檔資料夾
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| 還沒有存檔資料夾。請安裝 Darner 執行器並執行一次遊戲；資料夾會自動建立。
Only works with the Darner based runner. ||| 僅適用於基於 Darner 的執行器。
Mods folder ||| 模組資料夾
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods。若不存在，啟動器會建立它。執行器會在下次啟動時載入其中的每個 .dll。此處無法更改資料夾。
Open mods folder ||| 開啟模組資料夾
No mods are installed. ||| 未安裝任何模組。
Installed in the mods folder: {0} ||| 模組資料夾中已安裝：{0}
The mods folder could not be created: {0} ||| 無法建立模組資料夾：{0}
Open folder ||| 開啟資料夾
Could not open the folder: {0} ||| 無法開啟資料夾：{0}
Configure your game directory, executable path, storage, and launcher updates. ||| 配置遊戲目錄、執行檔路徑、儲存和啟動器更新。
Auto Update: OFF ||| 自動更新：關閉
Auto Update: ON ||| 自動更新：開啟
Discord RPC: OFF ||| Discord RPC：關閉
Discord RPC: ON ||| Discord RPC：開啟
Show Build: OFF ||| 顯示版本：關閉
Show Build: ON ||| 顯示版本：開啟
Current version ||| 當前版本
Current version: v{0} ||| 當前版本：v{0}
Update Now ||| 立即更新
Game Folder ||| 遊戲資料夾
Select Game Folder ||| 選擇遊戲資料夾
Game Executable ||| 遊戲執行檔
Select Game Exe ||| 選擇遊戲執行檔
In Settings, select the folder containing your game files. ||| 請在設定中選擇包含遊戲檔案的資料夾。
In Settings, select the game's .exe file inside the Game Folder. ||| 請在設定中選擇遊戲資料夾內的遊戲 .exe 檔案。
Use the folder containing this .exe as your new Game Folder? ||| 要將這個 .exe 所在的資料夾設為新的遊戲資料夾嗎？
Open Settings ||| 開啟設定
Custom Runners ||| 自訂執行器
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 你從「啟動」清單中加入的執行器。輸入 GitHub 存放庫網址，末尾不要帶 .git。範例：https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| 其名稱和網址將被清除。已安裝的檔案會保留。
GitHub repository URL ||| GitHub 存放庫網址
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| 範例：https://github.com/Marvisak/VIctory（末尾不帶 .git）
Progress and logs for {0} are on its page. ||| {0} 的進度和記錄在其頁面上。
Recommended Settings & Launch Options ||| 建議設定與啟動選項
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| 各執行器專案推薦的設定（在啟動頁面選擇你的 GPU），以及你自己為其新增的額外引數和變數。你的設定優先於建議設定。
Recommended settings ||| 建議設定
Recommended settings: ON ||| 建議設定：開啟
Recommended settings: OFF ||| 建議設定：關閉
Launch options ||| 啟動選項
RUNNER ||| 執行器
EXTRA ARGUMENTS ||| 額外引數
Added after the runner's own arguments, e.g. --console series-s ||| 新增在執行器自身引數之後，例如 --console series-s
ENVIRONMENT VARIABLES ||| 環境變數
Name ||| 名稱
Value ||| 值
Remove ||| 移除
None yet. Add one, or paste a list of NAME=value lines. ||| 還沒有。新增一個，或貼上多行 NAME=value 列表。
+ Add ||| + 新增
Add a variable ||| 新增變數
Paste list ||| 貼上列表
Add NAME=value lines from the clipboard ||| 從剪貼簿新增 NAME=value 行
Copy list ||| 複製列表
Copy these variables as NAME=value lines ||| 將這些變數複製為 NAME=value 行
Remove all ||| 全部移除
Remove every variable for this runner ||| 移除此執行器的所有變數
Storage & Cache ||| 儲存與快取
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| 酷啟會刪除預設位置的組建和快取。存檔、模組和自訂資料夾會保留。
Remove the builds and caches listed below? ||| 要刪除下列組建和快取嗎？
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| 將刪除這些資料夾中除 data、saves 和 mods 以外的檔案。已匯出的本機存檔、自訂資料夾和遊戲檔案會保留。
Cool Start (Reset) ||| 酷啟（重置）
Review default builds and caches before deleting them ||| 刪除前檢查預設位置的組建和快取
Refresh Sizes ||| 重新整理大小
Custom Directories ||| 自訂目錄
Runners Folder ||| 執行器資料夾
Browse... ||| 瀏覽...
Reset ||| 重置
Pipeline Cache ||| 管線快取
Pipeline / Shader Cache ||| 管線 / 著色器快取
Delete Cache ||| 刪除快取
Installed Runners ||| 已安裝的執行器
Delete ||| 刪除
Review Before Build: OFF ||| 建置前審查：關閉
Review Before Build: ON ||| 建置前審查：開啟
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| 將安裝 / 更新拆分為“更新原始碼”（用 git 下載執行器，不建置也不執行）和“建置”（建置已下載的原始碼，不更新），以便在建置前檢查執行器的新程式碼。
Select Custom Runners Directory ||| 選擇自訂執行器目錄
Select Custom Pipeline / Shader Cache Directory ||| 選擇自訂管線 / 著色器快取目錄
Select the game folder ||| 選擇遊戲資料夾
Select the game exe (game_scarlett_master.exe) ||| 選擇遊戲執行檔（game_scarlett_master.exe）
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner 的建議設定已停用（執行器自行管理設定）。
GPU is set to Off — recommended settings are disabled. ||| GPU 已設為關閉——建議設定已停用。
This runner has no recommended settings. ||| 此執行器沒有建議設定。
Arguments: {0} ||| 引數：{0}
Environment variables: none. ||| 環境變數：無。
Environment variables: ||| 環境變數：
No runners are installed yet. Install one on the Launch page first. ||| 尚未安裝任何執行器。請先在啟動頁面安裝一個。
Nothing to paste: copy lines like NAME=value first. ||| 沒有可貼上的內容：請先複製 NAME=value 格式的行。
Nothing to copy yet. ||| 還沒有可複製的內容。
Copied {n0} variable(s) to the clipboard. ||| 已將 {n0} 個變數複製到剪貼簿。
Could not copy: {0} ||| 無法複製：{0}
Not saved: {0} ||| 未儲存：{0}
Saved. No launch options. It starts normally. ||| 已儲存。沒有啟動選項。將正常啟動。
No launch options. It starts normally. ||| 沒有啟動選項。將正常啟動。
Saved. {n0} variable(s), arguments: {1}. ||| 已儲存。{n0} 個變數，引數：{1}。
Saved. {n0} variable(s). ||| 已儲存。{n0} 個變數。
{n0} variable(s), arguments: {1}. ||| {n0} 個變數，引數：{1}。
{n0} variable(s). ||| {n0} 個變數。
Add a name. ||| 請輸入名稱。
A name cannot contain =. ||| 名稱不能包含 =。
This name is already in a row above. ||| 該名稱已在上方某行中存在。
No releases published yet (current: v{0}). ||| 尚未釋出任何版本（當前：v{0}）。
Update available: {0} (current: v{1}). ||| 有可用更新：{0}（當前：v{1}）。
You are up to date (v{0}). ||| 已是最新（v{0}）。
Latest release: {0} (current: v{1}). ||| 最新版本：{0}（當前：v{1}）。
Could not check for updates: {0} ||| 無法檢查更新：{0}
Update failed: {0} ||| 更新失敗：{0}
Update {0} found, but its download is not ready yet. ||| 發現更新 {0}，但其下載尚未準備好。
Updating to {0}... the launcher restarts by itself. ||| 正在更新到 {0}... 啟動器會自動重啟。
Updating to {0}: {1} ||| 正在更新到 {0}：{1}
Auto Update failed: {0} ||| 自動更新失敗：{0}
Downloading update... ||| 正在下載更新...
Extracting update... ||| 正在解壓更新...
Restarting launcher... ||| 正在重啟啟動器...
Error ||| 錯誤
Cool Start (Clean Reset) ||| 酷啟（完全重置）
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| 酷啟將刪除所有已安裝的執行器（Victory / XCL）、管線/著色器快取，並重置 Americas Launcher 本地檔案。
Are you sure you want to start fresh? ||| 確定要重新開始嗎？
Cool Start complete. All runners and local files have been reset. ||| 酷啟完成。所有執行器和本地檔案已重置。
Cool Start failed: {0} ||| 酷啟失敗：{0}
Remove all {n0} environment variable(s) for {1}? ||| 要移除 {n0} 個環境變數（{1}）嗎？
Remove all variables ||| 移除所有變數
Failed to delete pipeline cache: {0} ||| 刪除管線快取失敗：{0}
Failed to delete {0}: {1} ||| 刪除 {0} 失敗：{1}
No GitHub URL is set for this runner yet. ||| 此執行器尚未設定 GitHub 網址。
Could not open browser: {0} ||| 無法開啟瀏覽器：{0}
Before you launch ||| 啟動之前
Show Pre-launch Tips: ON ||| 顯示啟動前提示：開啟
Show Pre-launch Tips: OFF ||| 顯示啟動前提示：關閉
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| 在遊戲啟動前顯示提示。關閉後可跳過該對話方塊，隨時可在此重新開啟。
Don't show this again ||| 不再顯示
Before the game starts: ||| 遊戲開始前：
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • 管線選項已不存在。遊戲會在遊玩時自行收集快取。到第二次或第三次遊玩時，管線就已建置完成。
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X 選項在某些執行器上無效。如果出現黑屏或崩潰，請嘗試另一個 Xbox Series 版本。
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • 建議使用各執行器的建議設定。可在設定中檢視建議設定及其作用。
What limits FPS (F2) ||| 影格速率瓶頸提示（F2）
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| 螢幕頂部會顯示當前限制影格速率的因素（顯示卡、CPU、仍在編譯的著色器）以及可嘗試的最佳化方向；遊戲中按 F2 開關。
Controls ||| 控制方式
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| 自動：根據當前輸入裝置顯示手柄或鍵鼠提示。手柄 / DualSense：只顯示手柄提示。鍵盤：遊戲始終接收鍵盤和滑鼠輸入。
Vehicle auto-center ||| 載具鏡頭自動回正
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| 開啟：駕駛載具時，鏡頭會自動擺回車尾方向。關閉：鏡頭停在你轉動到的位置。
English keyboard ||| 英文鍵盤佈局
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| 開啟：遊戲視窗使用英文鍵盤佈局，避免其他輸入法截獲按鍵。
GPU (part of its name) ||| 顯示卡（名稱片段）
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| 多顯示卡電腦上指定由哪塊顯示卡執行遊戲。自動：交給 Windows 和遊戲選擇。
Frame gen paused in movies ||| 過場動畫暫停畫格生成
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| 開啟：播放過場動畫時暫停畫格生成。由於世界場景中幾乎每個影格都在處理類似過場的資料，開啟後可能導致畫格生成長時間無法啟用。
Force 3x on RTX 40 (mod) ||| RTX 40 強制 3 倍畫格生成（模組）
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 顯示卡透過 MFG 解鎖器（模組）實現 3 倍 DLSS 畫格生成。RTX 40 不支援翻轉計量，畫格間隔不如 2 倍均勻；顯示卡效能不足時會回退到 2 倍。下次啟動生效。
Light estimate ||| 光照估算
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| 為開啟光線追蹤的區域生成替代光照，數值越高陰影處越亮。關閉：不生成替代光照，房間和陰影會更暗。
Gray shadow lift ||| 暗部陰影提亮
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| 在介面繪製前提亮畫面中的暗部畫素。0% 關閉，100% 為最大提亮幅度；實時生效，無需重啟。
Neutral probe light ||| 中性補光
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| 開啟：光照估算沒有光照時，用純灰色光代替帶色偏的光。開啟光線追蹤或關閉光照估算時無效。
Reflection estimate ||| 反射估算
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| 開啟：用替代內容代替天空反射。可能出現顏色異常；反射不正確時請關閉。
Fog cap ||| 霧氣亮度上限
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| 霧和霾允許的最大亮度。數值越低，霧氣越不容易過亮；無：保持遊戲預設。
Ray tracing ||| 光線追蹤
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| 遊戲的光線追蹤：光照、陰影、反射。畫質最好，但速度較慢且佔用更多顯示記憶體。關閉：由光照估算替代。
Water light ||| 水面光照
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| 開啟：水面會根據自身深度獲得光照。關閉：水面更暗、更藍，速度略快。
Face relocation and heat haze ||| 面部重定位與熱浪
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| 省略：跳過遊戲的兩個後處理步驟——面部重定位與熱浪扭曲。速度更快，但部分顯示卡上會破壞畫面。執行：執行這兩個步驟。
Repainted textures ||| 紋理重繪檢測
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| 檢查遊戲靜默重繪紋理的頻率。頻率越高，變化顯示越及時，但更耗時；關閉：使用預設檢查頻率。
Early depth test ||| 提前深度測試
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| 開啟：被其他物體遮擋的畫素在著色前就被剔除，與主機版一致，速度更快。關閉僅用於測試。
Skip big copy-backs ||| 跳過大緩衝回讀
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| 開啟：著色器寫入大緩衝的內容留在顯示卡上，不再每個影格回讀到記憶體，速度更快。僅在排查畫面缺失時關閉。
Soft views (no cut freezes) ||| 軟檢視（過場不卡死）
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| 開啟：遊戲重複對映的記憶體儲存為副本，而不是視窗檢視；視窗檢視曾導致過場動畫卡死。
Texture no wait ||| 紋理非同步載入
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| 開啟：仍在載入的紋理先顯示已有內容，不阻塞等待，可減少卡頓；紋理可能短暫模糊。
Relay (speed, triangles) ||| 繪製中繼（提速，可能三角形異常）
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| 用獨立執行緒把遊戲的繪製指令提交給顯示卡。級別越高越快，但部分電腦可能出現三角形破損；出現異常時調低。
Card steps ||| GPU 端步驟
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| 原本在 CPU 上等待顯示卡的步驟改為在顯示卡上按順序執行。級別越高越快；畫面異常時調低。
Constants after placed copies ||| 副本寫入後常量直讀
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| 開啟：填充操作讀取剛寫入副本的資料時直接從顯示卡讀取，不再等待。部分電腦上更快。
Narrow GPU barriers ||| 精簡 GPU 同步屏障
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| 開啟：GPU 任務之間的等待只覆蓋實際用到的資源，而不是全部。可能更快；屬於試驗項，畫面異常時關閉。
Indirect batch ||| 間接繪製批處理
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| 由顯示卡計算的繪製指令會分批提交。級別越高批處理越多、速度越快；畫面缺失時調低。
Card compares from (KB) ||| GPU 端變更檢測閾值（KB）
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| 改為在顯示卡上檢測變化的最小緩衝大小。64 表示更多緩衝交給顯示卡檢測：減少 CPU 佔用，但增加顯示記憶體佔用。
Constants heap in place ||| 常量堆原地駐留
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| 開啟：遊戲的小型圖形常量堆直接駐留在顯示記憶體中，而不是建立副本。屬於試驗項，畫面異常時關閉。
Thin lists ||| 精簡繪製列表
Video memory limit ||| 顯示記憶體上限
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| 限制遊戲可用的顯示記憶體，為其他程式留出空間。輸入 MB 數值，至少 2048；留空則使用 Windows 的預設預算。
Clear shader cache ||| 清除著色器快取
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| 開啟：啟動時刪除已轉換的著色器並重新建置。更新導致畫面異常後使用。
Preload shaders ||| 預載入著色器
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| 開啟：在遊戲啟動前編譯全部著色器。之後卡頓更少，但首次啟動等待較久。
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| 開啟：遊戲的繪製呼叫記錄在獨立執行緒上，通常更快。畫格生成需要它，或改用非同步提交。
Join parts ||| 合併提交批次
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| 把多少份遊戲工作合併為一次提交給顯示卡。8 表示更少、更大的批次：減少 CPU 佔用。
Async submit (frame gen without thin) ||| 非同步提交（無需精簡列表的畫格生成）
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| 開啟：發往顯示卡的工作由獨立執行緒按順序提交。可在關閉精簡繪製列表時啟用畫格生成。
Controls and display ||| 控制與顯示
Performance (advanced) ||| 效能（高階）
Picture ||| 畫面
Hardware ray tracing ||| 硬體光線追蹤
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| 使用顯示卡的光線追蹤核心處理遊戲光線。試驗項：替代上方的光線追蹤，不能同時使用。光線追蹤著色器會重新轉換。
More options ||| 更多選項
Delete darner.exe in folder ||| 刪除資料夾中的 darner.exe
Deletes the darner.exe in the folder you chose. ||| 刪除你所選資料夾中的 darner.exe。
Stop the game before deleting darner.exe. ||| 刪除 darner.exe 前請先停止遊戲。
There is no darner.exe to delete yet. Install the runner first. ||| 還沒有可刪除的 darner.exe。請先安裝執行器。
Could not delete darner.exe: {0} ||| 無法刪除 darner.exe：{0}
1. Custom Runner 1 ||| 1. 自訂執行器 1
2. Custom Runner 2 ||| 2. 自訂執行器 2
3. Custom Runner 3 ||| 3. 自訂執行器 3
1. Get FoxHound ||| 1. 獲取 FoxHound
1080p to 1440p ||| 1080p 到 1440p
1113x626 (Balanced) ||| 1113x626（均衡）
1280x720 (Quality) ||| 1280x720（品質）
2. Game Settings ||| 2. 遊戲設定
3. Settings ||| 3. 設定
30 (the game) ||| 30（遊戲預設）
640x360 (Ultra Performance, fastest) ||| 640x360（超級效能，最快）
6x (most) ||| 6 倍（最高）
960x540 (Performance) ||| 960x540（效能）
Auto ||| 自動
Auto (by mode) ||| 自動（按模式）
Balanced ||| 均衡
DARK AREAS (number, e.g. 0.8) ||| 暗部區域（數值，例如 0.8）
DISPLAY ||| 顯示
DLAA (native) ||| DLAA（原生）
Default ||| 預設
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| 從最新版本下載 foxhound-windows-x64.zip 並解壓。
Frame rate ||| 影格速率
FSR 3 (older cards) ||| FSR 3（較舊顯示卡）
Full (default) ||| 完整（預設）
GAME EXE (game_scarlett_master.exe) ||| 遊戲執行檔 (game_scarlett_master.exe)
Half ||| 一半
High ||| 高
Install ||| 安裝
LOG (e.g. warn) ||| 記錄（例如 warn）
Launch Game ||| 啟動遊戲
Low ||| 低
Medium ||| 中
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| 需要重啟。無論何種設定，載入介面和選單美術都保持完整解析度。
None ||| 無
Off ||| 關閉
Open FoxHound ||| 開啟 FoxHound
PROCESS PRIORITY ||| 程序優先順序
PROFILE ||| 配置檔案
Quality ||| 品質
RESOLUTION ||| 解析度
Releases page ||| 釋出頁面
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| 獨立執行。安裝會下載 FoxHound 壓縮包並解壓；啟動遊戲 會啟動 Foxhound.exe，它有自己的設定視窗（在遊戲中按 F1 開啟其設定）。
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE 資料夾（用於 DLSS；NVIDIA Streamline SDK 的 bin\x64）
Series S (faster) ||| Series S（更快）
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| 啟動 Foxhound.exe。其設定（解析度、DLSS、資料夾等）在其自己的視窗中。
TEXTURE LOADING ||| 紋理載入
TEXTURE QUALITY (lower uses less video memory) ||| 紋理品質（越低佔用顯示記憶體越少）
Ultra Performance ||| 超級效能
VRAM LIMIT (GB, or auto) ||| 顯示記憶體限制（GB，或自動）
WATER (value from launcher.ini) ||| 水面（取自 launcher.ini 的值）
Written as it is. Use the value your launcher.ini already has. ||| 按原樣寫入。請使用 launcher.ini 中已有的值。
Americas Launcher crashed ||| Americas Launcher 意外退出
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| 開啟“滑鼠和鍵盤”並儲存。在遊戲內按 F1 > 按鍵繫結（滑鼠和鍵盤）更改按鍵。
Could not save: ||| 無法儲存：
Downloading FoxHound... ||| 正在下載 FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| 請先執行一次 Foxhound.exe：設定檔案會在那時建立。
Saved. FoxHound uses them the next time it starts. ||| 已儲存。FoxHound 下次啟動時會使用這些設定。
Streamline folder (bin\x64) ||| Streamline 資料夾（bin\x64）
Unpacking... ||| 正在解壓...
The mods folder could not be created: ||| 無法建立模組資料夾：
Could not check: ||| 無法檢查：
Custom Runner ||| 自訂執行器
Auto Update failed: ||| 自動更新失敗：
Could not check for updates: ||| 無法檢查更新：
Failed to load: ||| 載入失敗：
Install failed:  ||| 安裝失敗： 
Loaded from ||| 已從以下位置載入
Update failed: ||| 更新失敗：
Checking the download... ||| 正在校驗下載檔案…
Downloading update... {0}% ||| 正在下載更新… {0}%
Installing update... ||| 正在安裝更新…
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| 無法開啟啟動選項（{0}）。重啟啟動器之前，所做的更改不會儲存。
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| 無法讀取啟動選項（{0}）。重啟啟動器之前，所做的更改不會儲存。
Launch options could not be read ({0}). The file was kept as {1}. ||| 無法讀取啟動選項（{0}）。原檔案已保留為 {1}。
The launch options file was damaged; it was kept as {0} and rewritten. ||| 啟動選項檔案已損壞。原檔案已保留為 {0}，並已重新生成配置。
Unknown error ||| 未知錯誤
On ||| 開
2x ||| 2 倍
3x ||| 3 倍
4x ||| 4 倍
5x ||| 5 倍
FSR 4 (experimental) ||| FSR 4（實驗性）
1920x1080 (DLAA) ||| 1920x1080（DLAA）
Memory ||| 顯示記憶體
Tools ||| 工具
Keyboard ||| 鍵盤
Gamepad ||| 手柄
DualSense (native) ||| DualSense（原生）
Left out ||| 省略
Run (slower, smears) ||| 執行（較慢，有拖影）
Every frame ||| 每個影格
Every 4 frames ||| 每 4 幀
0% (off) ||| 0%（關閉）
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100%（最大）
1 (off) ||| 1（關閉）
0 (off) ||| 0（關閉）
1080p class: Series S (lightest) ||| 1080p 檔：Series S（最輕量）
1440p: Series X (tested) ||| 1440p：Series X（已測試）
4K: Series X profile ||| 4K：Series X 配置
Fullscreen (borderless) ||| 全屏（無邊框）
Borderless window ||| 無邊框視窗
Window with a title bar ||| 帶標題欄的視窗
30 fps (the title's own) ||| 30 fps（遊戲自帶）
60 fps (experimental) ||| 60 fps（實驗性）
Detail on demand ||| 按需載入細節
All detail loaded ||| 全部細節已載入
Normal ||| 普通
Above normal ||| 高於普通
Profile 1 ||| 配置檔案 1
Profile 2 ||| 配置檔案 2
Profile 3 ||| 配置檔案 3
Profile 4 ||| 配置檔案 4
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| 已儲存至 {0}。FoxHound 啟動時會讀取這些設定；本頁未顯示的鍵保持原樣。
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| 還沒有 FoxHound 設定。請先執行一次 Foxhound.exe 並選擇遊戲資料夾，然後這些設定會顯示在這裡。
Custom Runner 1 ||| 自訂 runner 1
Custom Runner 2 ||| 自訂 runner 2
Custom Runner 3 ||| 自訂 runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| 預編譯檔案：“安裝最新版”或“安裝舊版”會下載 leila.exe，不會編譯任何內容。
Could not load the FoxHound releases: {0} ||| 無法載入 FoxHound 版本列表：{0}
(experimental) ||| （實驗性）
(installed) ||| （已安裝）
No releases with a foxhound zip were found. ||| 未找到包含 foxhound zip 的版本。
Choose a FoxHound release to download: ||| 選擇要下載的 FoxHound 版本：
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| “安裝最新版”下載最新的穩定版 FoxHound。“安裝舊版”可選擇任意版本，包括實驗版。
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| 下載最新的穩定版 foxhound-windows-x64.zip。不會使用實驗版。
Pick any FoxHound release, including experimental ones. ||| 選擇任意 FoxHound 版本，包括實驗版。
Darner Save ||| Darner 存檔
VIctory Based Runners Save ||| 基於 VIctory 的執行器存檔
Darner Mods ||| Darner 模組
VIctory Based Runners Mods ||| 基於 VIctory 的執行器模組
Works with the Victory based runners. ||| 適用於基於 Victory 的執行器。
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| 尚無存檔資料夾。執行一次基於 Victory 的執行器，資料夾會自動建立。
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動查詢：%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves。每臺電腦的 title ID 不同，啟動器會為您查詢。此處無法更改該資料夾。
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods。缺失時啟動器會自動建立。此處無法更改該資料夾。
Recommended Runners for now ||| 目前推薦的執行器
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| 模組安裝器
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| 清空所有模組
Darner Mods Folder ||| Darner 模組資料夾
VIctory Based Runners Mods Folder ||| VIctory 系列執行器模組資料夾
Not installed for any runner. ||| 未安裝到任何執行器。
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| 警告：此處列出的模組由其作者負責。在安裝或更新模組前，請自行檢視 GitHub 頁面，並確認您信任該模組。本啟動器不檢查模組的安全性。
Working... ||| 處理中...
Check manually added exe ||| 檢查手動新增的 exe
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| 選擇您自行放置的 darner.exe。它將視為已下載，版本顯示為未知。
Delete everything about darner ||| 刪除與 Darner 相關的所有內容
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| 刪除 darner.exe 以及 %LOCALAPPDATA% 中的 darner 資料夾（設定、快取、NVIDIA 檔案、存檔）。
Stop the game before deleting darner. ||| 刪除 darner 前請先關閉遊戲。
There is nothing to delete yet. Install the runner first. ||| 暫無可刪除的內容。請先安裝執行器。
Wait until darner has finished. ||| 請等待 darner 完成。
Choose the darner.exe you added yourself ||| 選擇您自行新增的 darner.exe
The file must be darner.exe. ||| 檔案必須是 darner.exe。
Checking darner.exe against all releases... ||| 正在將 darner.exe 與所有版本進行比對...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe 已設定。注意：該資料夾中未找到 game_scarlett_master.exe；darner 必須位於遊戲資料夾中。
NVIDIA REFLEX ||| NVIDIA REFLEX
On + Boost ||| 開 + Boost
UPSCALE ||| 超解析度
SERIES X INPUT (sets the DLSS mode) ||| SERIES X 輸入（設定 DLSS 模式）
SERIES S INPUT (sets the DLSS mode) ||| SERIES S 輸入（設定 DLSS 模式）
SERIES X OUTPUT ||| SERIES X 輸出
SERIES S OUTPUT ||| SERIES S 輸出
Off (no DLSS) ||| 關閉（無 DLSS）
Off (no DLSS): 1280x720 ||| 關閉（無 DLSS）：1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA：1920x1080（Series S 不支援）
Quality: 1280x720 ||| 品質：1280x720
Balanced: 1113x626 ||| 平衡：1113x626
Performance: 960x540 ||| 效能：960x540
Ultra Performance: 640x360 ||| 超級效能：640x360
1920x1080 (the game's) ||| 1920x1080（遊戲原生）
2560x1440 (experimental) ||| 2560x1440（實驗性）
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160（實驗性，8 GB 顯示卡可能記憶體不足）
Needs DLSS on, or FSR 4 as the frame generation type. ||| 需要開啟 DLSS，或將畫格生成型別設為 FSR 4。
Get NVIDIA DLSS files ||| 獲取 NVIDIA DLSS 檔案
Get AMD FSR files ||| 獲取 AMD FSR 檔案
Open darner-settings.txt ||| 開啟 darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| 僅本次啟動時預載入一次著色器，然後啟動遊戲。
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| 下載：每個按鈕都會開啟一個視窗執行 Darner 命令（darner get-dlss 或 darner get-fsr），直到您關閉它為止。
Pipeline / shared cache for Darner ||| Darner 的管線 / 共用快取
Auto Save ||| 自動存檔
Re-Save ||| 恢復存檔
Darner Save folder ||| Darner 存檔資料夾
VIctory Based Runners Save folder ||| VIctory 系列執行器存檔資料夾
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| 來自 GitHub 存放庫 saves 資料夾的存檔。“安裝”會把所選存檔放入 Darner、VIctory 系列執行器，或兩者。
FPS and stats position ||| FPS 與統計資訊位置
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| 影格速率行和統計面板所在的角落。請選擇不會遮擋遊戲自身顯示的位置，例如生命值（左上）或金錢和彈藥（右上）。
Top left ||| 左上
Top right ||| 右上
Bottom left ||| 左下
Bottom right ||| 右下
Stats panel transparency ||| 統計面板透明度
How see-through the stats panel is. ||| 統計面板的透明程度。
HDR (turn on Windows HDR first) ||| HDR（請先開啟 Windows 的 HDR）
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| 開：遊戲根據螢幕亮度輸出 HDR。關：與之前一樣使用 SDR。
Map key speed ||| 地圖按鍵速度
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| 按鍵在地圖和選單中推動搖桿的幅度，因此 WASD 移動選擇會更慢。1 為遊戲原本的全速。步行時的按鍵不變。
0.5 (default) ||| 0.5（預設）
1 (full) ||| 1（全速）
Skip intro videos ||| 跳過開場影片
On: Skips the logos and intro videos at the start. Videos during play still play. ||| 開：跳過開始時的標誌和開場影片。遊戲中的影片仍會播放。
Sharpen amount ||| 銳化強度
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| 在繪製介面之前銳化 DLSS 生成的畫面。數值越高越銳利。僅在開啟 DLSS 時有效。
Sharpener ||| 銳化器
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS 沿邊緣銳化。CAS 也會銳化細小紋理。CAS 僅適用於 8 位色彩畫面，否則使用 NIS。
Texture LOD bias ||| 紋理 LOD 偏移
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| 新增到遊戲取樣器的紋理細節層級偏移。OFF 為遊戲自身的設定。
AUTO (DLSS) ||| 自動（DLSS）
AUTO SOFT ||| 自動柔和
Card reads game memory ||| 顯示卡讀取遊戲記憶體
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| 開：顯示卡直接讀取遊戲記憶體的部分內容，而不是複製。佔用更少的電腦記憶體。可能較慢，或在某些顯示卡上無法工作。關：與之前一樣使用複製。
Off (copies) ||| 關（複製）
Part ||| 部分
Part and buffers ||| 部分及緩衝區
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| 將 worldsmith.dll 安裝到：
Choose at least one runner. ||| 請至少選擇一個執行器。
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| 警告：此警告適用於本列表中的所有模組。模組由其作者負責。安裝前請自行檢視每個模組的 GitHub 頁面，並確認您信任它。
1. Get ReVIctory ||| 1. 獲取 ReVIctory
Launch ReVIctory ||| 啟動 ReVIctory
Running... ||| 執行中...
Choose a ReVIctory release to download: ||| 選擇要下載的 ReVIctory 版本：
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| 安裝會將 victory.exe 下載到設定中的遊戲資料夾。啟動遊戲會執行它；停止遊戲會結束它。
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| 請先在設定中選擇遊戲資料夾，victory.exe 將下載到那裡。
Delete victory.exe in folder ||| 刪除資料夾中的 victory.exe
Delete everything about ReVIctory ||| 刪除有關 ReVIctory 的所有內容
ASPECT RATIO (Series X 1440p picture) ||| 寬高比（Series X 1440p 畫面）
1.5. Get Community Fix ||| 1.5. 獲取社群補丁
3. Game settings ||| 3. 遊戲設定
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| larp.exe 的社群補丁/修復，但不是必需的。正常更新 runner 後，需要重新應用此補丁。
(Patch applied) ||| （已應用補丁）
(Not applied, but not required) ||| （未應用，但不是必需的）
Install V ||| 安裝 V
Delete Community fix ||| 刪除社群補丁
Change game folder ||| 更改遊戲資料夾
Change folder ||| 更改資料夾
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| 選擇遊戲資料夾。它同時也是設定中的 Game Folder，並會用它重寫 game-dir.txt。
Choose the game folder ||| 選擇遊戲資料夾
Choose a fix release (newest first): ||| 選擇一個修復版本（最新的在前）：
Choose a CNF release to download: ||| 選擇要下載的 CNF 版本：
Download the normal runner first: 1. Get the runner. ||| 請先下載普通 runner：1. 獲取 runner。
Not applied yet. Click Install V. ||| 尚未應用。請點選“安裝 V”。
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| 恢復普通的 larp.exe（larp-original.exe）。僅在已應用補丁時可用。
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| 您當前的存檔已儲存在存檔資料夾旁的備份資料夾 saves.old 中，用於：{0}。
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| 此後無論安裝多少次，此備份都保持不變。要恢復當前存檔，請按 Re-Save。
VIctory Based Runners ||| 基於 VIctory 的執行器
There is no victory.exe to delete yet. Install the runner first. ||| 還沒有可刪除的 victory.exe。請先安裝執行器。
{0} is not in the CNF folder. Install CNF again. ||| {0} 不在 CNF 資料夾中。請重新安裝 CNF。
Delete everything in the mods folder of {0}? ||| 刪除 {0} 的 mods 資料夾中的所有內容？
Some files could not be deleted: ||| 部分檔案無法刪除：
Frame-rate cap ||| 影格速率上限
Upscaler ||| 超解析度
Upscaler mode ||| 超解析度模式
Upscaler sharpening ||| 超解析度銳化
Frame generator ||| 畫格生成器
Texture detail ||| 紋理細節
Render scale (title's) ||| 渲染縮放（遊戲自身）
Temporal anti-aliasing ||| 時間抗鋸齒
Motion blur ||| 運動模糊
Motion blur limit ||| 運動模糊上限
Motion blur scale ||| 運動模糊縮放
Gamma ||| 伽馬
Sync interval ||| 同步間隔
Desired frame rate ||| 期望影格速率
Sun shadow quality ||| 太陽陰影品質
Global illumination quality ||| 全域性光照品質
Graphics quality preset ||| 畫質預設
Lighting quality ||| 光照品質
Local shadow quality ||| 區域性陰影品質
Mirror quality ||| 鏡面品質
Particle quality ||| 粒子品質
Reflection quality ||| 反射品質
Subsurface scattering ||| 次表面散射
Tessellation ||| 曲面細分
Texture quality ||| 紋理品質
Volumetrics quality ||| 體積效果品質
Water quality ||| 水面品質
Asynchronous compute ||| 非同步計算
Light through thin surfaces ||| 透過薄表面的光
Ray-tracing structure quality ||| 光線追蹤結構品質
Damage models ||| 損傷模型
Decal quality ||| 貼花品質
Decoration texture shift ||| 裝飾紋理偏移
Deep surface quality ||| 深層表面品質
Sun screen-space shadows ||| 太陽螢幕空間陰影
Fur display quality ||| 毛髮顯示品質
Grass detail distance ||| 草地細節距離
Hair memory budget ||| 頭髮記憶體預算
Hair simulation quality ||| 頭髮模擬品質
Object detail distance ||| 物體細節距離
Texture distance, all ||| 紋理距離（全部）
Texture distance, high mat ||| 紋理距離（高細節材質）
Texture distance, medium mat ||| 紋理距離（中細節材質）
Texture distance, low mat ||| 紋理距離（低細節材質）
Texture distance, buildings ||| 紋理距離（建築）
Texture distance, objects ||| 紋理距離（物體）
Texture distance, HD models ||| 紋理距離（HD 模型）
Texture distance, lone HD ||| 紋理距離（孤立 HD）
Texture distance, distant ||| 紋理距離（遠處）
Texture distance, far 1 ||| 紋理距離（遠 1）
Texture distance, far 2 ||| 紋理距離（遠 2）
Texture distance, far 3 ||| 紋理距離（遠 3）
Texture distance, far 4 ||| 紋理距離（遠 4）
Small object cull size ||| 小物體剔除大小
Texture upgrades a frame ||| 每個影格紋理升級數
Texture streaming quality ||| 紋理流送品質
Lens flare resolution shift ||| 鏡頭光暈解析度偏移
People texture limit ||| 人物紋理上限
People props texture limit ||| 人物道具紋理上限
Parallax occlusion quality ||| 視差遮蔽品質
Ray-traced sun shadows ||| 光線追蹤太陽陰影
Ray-traced local shadows ||| 光線追蹤區域性陰影
Ray-traced distant lights ||| 光線追蹤遠處光源
Ray-traced moving shadows ||| 光線追蹤移動陰影
See-through shadow quality ||| 透視表面陰影品質
Tinted see-through shadows ||| 有色透視表面陰影
Grass shadows ||| 草地陰影
Long shadows ||| 長陰影
Particle shadows ||| 粒子陰影
Soft shadows ||| 柔和陰影
Sharpening strength (adv.) ||| 銳化強度（高階）
Screen-space samples ||| 螢幕空間取樣
Transfer queues ||| 傳輸佇列
Tree quality ||| 樹木品質
Tree tessellation ||| 樹木曲面細分
Imposter quality ||| 替身模型品質
Vehicle detail bias ||| 載具細節偏差
Vehicle texture limit ||| 載具紋理上限
High-detail vehicles ||| 高細節載具
Volumetric lighting quality ||| 體積光照品質
Volumetric full resolution ||| 全解析度體積效果
Water lighting quality ||| 水面光照品質
Water reflection width ||| 水面反射寬度
Water reflection height ||| 水面反射高度
Water screen-space reflection ||| 水面螢幕空間反射
Water simulation quality ||| 水面模擬品質
Water wave simulation ||| 水波模擬
Water tessellation ||| 水面曲面細分
Weapon texture limit ||| 武器紋理上限
Height-map shadow quality ||| 高度圖陰影品質
Map multisampling ||| 地圖多重取樣
Variable-rate shading ||| 可變速率著色
Time-of-day quality ||| 晝夜效果品質
Texture level bias ||| 紋理級別偏移
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| 遊戲渲染的輸出尺寸：其視窗、後備緩衝以及根據輸出尺寸調整的目標（渲染尺寸是其中的一部分）。在下次啟動時生效（遊戲會在啟動時以此尺寸建立一次視窗和後備緩衝）。
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| 遊戲的目標每秒影格數：它請求的影格間隔以及其遊戲時鐘的最小步長。立即生效。
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| 放大影象的方式：NVIDIA DLSS 或 AMD FSR（支援的 AMD 顯示卡使用 FSR 4，否則使用 FSR 3.1），取代遊戲自帶的放大方式（遊戲以輸出尺寸的三分之二渲染，關閉時）。立即生效：遊戲會重新建立其渲染資源。
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| DLSS 或 FSR 放大時的渲染尺寸，每條邊佔輸出的比例：品質 0.667、平衡 0.58、效能 0.5、超級效能 0.333，並取最接近的 16 畫素倍數。立即生效：遊戲會重新建立其渲染資源。
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| 放大影象的銳化：使用 FSR 時為 FSR 自帶銳化，使用 DLSS 時為 NVIDIA Image Scaling 銳化，使用遊戲自帶放大時無銳化。遊戲自帶的銳化在使用放大時從不執行。立即生效。
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| 遊戲影格之間生成的畫面：每個影格一、二或三張（2 倍至 4 倍；FSR 只生成一張）。需要 DLSS 或 FSR 放大。立即生效。
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| 在遊戲影格之間生成畫面的方式：NVIDIA DLSS 畫格生成或 AMD FSR 畫格生成。兩者都可與任一放大方式配合使用。立即生效。
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| 驅動程式會在顯示卡能承受的最晚時刻開始每個影格的遊戲時鐘，因此手柄的操作會更快顯示。Boost 還會讓顯示卡保持在最高頻率。NVIDIA 顯示卡。立即生效。
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| 流送紋理比遊戲請求的低一到兩級，適用於所有距離：每降一級，顯示卡上最近紋理的記憶體約減少四分之三。適用於顯示記憶體會被佔滿的顯示卡（面板中的 VRAM 行，F9）。立即生效。
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| 遊戲的時間抗鋸齒：0 為關閉，大於 0 為開啟（1 為遊戲預設值）。立即生效：遊戲會重新建立其渲染資源。
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| 最長模糊，即運動模糊長度的上限（遊戲預設值為 16）。立即生效。
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| 運動模糊強度，作用於其長度的係數（遊戲預設值為 1）。立即生效。
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| 螢幕重新整理率決定一幀的時長；僅當影格速率上限為 0 時才設定影格速率。立即生效：遊戲會重新建立其渲染資源。
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| 太陽陰影的品質。立即生效：遊戲會重新建立其渲染資源。
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| 全域性光照的品質。立即生效：遊戲會重新建立其渲染資源。
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| 遊戲的畫質預設編號；未找到讀取它的程式。立即生效。
Quality of the lighting. Takes effect at once. ||| 光照品質。立即生效。
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| 鏡面反射的品質。立即生效：遊戲會重新建立其渲染資源。
Quality of particles. Takes effect at once. ||| 粒子的品質。立即生效。
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| 反射的品質。立即生效：遊戲會重新建立其渲染資源。
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| 次表面散射的品質（皮膚等）。立即生效：遊戲會重新建立其渲染資源。
Tessellation level. Takes effect at once. ||| 曲面細分級別。立即生效。
Texture quality; no reader of it was found. Takes effect at once. ||| 紋理品質；未找到讀取它的程式。立即生效。
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| 體積效果（霧、光束）的品質。立即生效。
Quality of water. Takes effect at once. ||| 水面的品質。立即生效。
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| 光線透過薄表面（樹葉、布料）的品質。立即生效。
Quality of the ray-tracing structures. Takes effect at once. ||| 光線追蹤結構的品質。立即生效。
Damage models of vehicles and objects. Takes effect at once. ||| 載具和物體的損傷模型。立即生效。
Quality of decals. Takes effect at once. ||| 貼花的品質。立即生效。
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| 深層表面（雪、泥、會變形的沙）的品質。立即生效：遊戲會重新建立其渲染資源。
Quality of the sun's screen-space shadows. Takes effect at once. ||| 太陽螢幕空間陰影的品質。立即生效。
Quality of fur. Takes effect at once. ||| 毛髮的品質。立即生效。
Distance scale of grass detail. Takes effect at once. ||| 草地細節的距離比例。立即生效。
Memory budget of hair on the card. Takes effect at once. ||| 顯示卡上頭髮的記憶體預算。立即生效。
Quality of the hair simulation. Takes effect at once. ||| 頭髮模擬的品質。立即生效。
Distance scale of object detail. Takes effect at once. ||| 物體細節的距離比例。立即生效。
Size under which small objects are not drawn. Takes effect at once. ||| 低於此尺寸的小物體將不繪製。立即生效。
Quality of texture streaming. Takes effect at once. ||| 紋理流送的品質。立即生效。
Quality of parallax occlusion mapping. Takes effect at once. ||| 視差遮蔽對映的品質。立即生效。
Ray-traced shadows of the sun. Takes effect at once. ||| 光線追蹤的太陽陰影。立即生效。
Ray-traced shadows of local lights. Takes effect at once. ||| 光線追蹤的區域性光源陰影。立即生效。
Ray-traced shadows of distant lights. Takes effect at once. ||| 光線追蹤的遠處光源陰影。立即生效。
Ray-traced shadows of moving objects. Takes effect at once. ||| 光線追蹤的移動物體陰影。立即生效。
Quality of shadows of see-through surfaces. Takes effect at once. ||| 透視表面陰影的品質。立即生效。
Tinted shadows of see-through surfaces. Takes effect at once. ||| 透視表面的有色陰影。立即生效。
Quality of grass shadows. Takes effect at once. ||| 草地陰影的品質。立即生效。
Long shadows. Takes effect at once. ||| 長陰影。立即生效。
Shadows of particles. Takes effect at once. ||| 粒子陰影。立即生效。
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| 柔和陰影。立即生效：遊戲會重新建立其渲染資源。
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| 螢幕空間反射與遮蔽的取樣數。立即生效。
Quality of trees. Takes effect at once. ||| 樹木的品質。立即生效。
Tessellation of trees. Takes effect at once. ||| 樹木的曲面細分。立即生效。
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| 替身（遠處物體的平面替代）的品質。立即生效。
Detail bias of vehicles. Takes effect at once. ||| 載具的細節偏差。立即生效。
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| 體積效果光照的品質。立即生效：遊戲會重新建立其渲染資源。
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| 水面光照的品質。立即生效：遊戲會重新建立其渲染資源。
Width of the water reflection. Takes effect at once. ||| 水面反射的寬度。立即生效。
Height of the water reflection. Takes effect at once. ||| 水面反射的高度。立即生效。
Screen-space reflections on water. Takes effect at once. ||| 水面上的螢幕空間反射。立即生效。
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| 水面模擬的品質。立即生效：遊戲會重新建立其渲染資源。
Quality of the water surface wave simulation. Takes effect at once. ||| 水面波浪模擬的品質。立即生效。
Tessellation of water. Takes effect at once. ||| 水面的曲面細分。立即生效。
Quality of the world height-map shadows. Takes effect at once. ||| 世界高度圖陰影的品質。立即生效。
Multisampling of the map. Takes effect at once. ||| 地圖的多重取樣。立即生效。
Variable-rate shading. Takes effect at once. ||| 可變速率著色。立即生效。
Quality of the time-of-day effects. Takes effect at once. ||| 晝夜效果的品質。立即生效。
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| 手動新增的紋理級別偏移（低於 0 更清晰，高於 0 更模糊）。立即生效。
Screen effects ||| 螢幕效果
Vignette ||| 暗角
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| 畫面自帶的暗角。關閉即移除，開啟為遊戲自帶效果。需要重啟。
Aim and speed vignette ||| 瞄準與速度暗角
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| 瞄準或快速移動時更暗的暗角。關閉即移除，此時曝光測量保持不變。開啟為遊戲自帶效果。需要重啟。
Dark screen edges ||| 螢幕暗邊
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| 頂部、底部和兩側的變暗效果。關閉即移除，開啟為遊戲自帶效果。需要重啟。
Screen overlay ||| 螢幕疊加
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| 畫面上方的全屏紋理。關閉即移除，開啟為遊戲自帶效果。需要重啟。
Lens flare ||| 鏡頭光暈
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| 鏡頭光暈。關閉即移除。會修補 1.0.2.1 執行檔；其他版本不受影響。開啟為遊戲自帶效果。需要重啟。
Depth of field ||| 景深
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| 焦點前後物體的模糊效果。關閉即移除，開啟為遊戲自帶效果。需要重啟。
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| 遊戲的光線追蹤：光照、陰影、反射。關閉：由光照估算代替。軟體：遊戲自帶的光線追蹤，較慢且需要更多顯示卡記憶體。硬體：光線在顯示卡的光線追蹤核心上執行。試驗性功能。
Hardware ||| 硬體
Software ||| 軟體
Installing {0}... ||| 正在安裝 {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} 已寫入 settings.ini。
Installed for: {0} ||| 已安裝到：{0}
Update available: {0} ||| 有可用更新：{0}
Latest version: {0} ||| 最新版本：{0}
Up to date ({0}). ||| 已是最新（{0}）。
Installed: {0}. Update available: {1}. ||| 已安裝：{0}。有可用更新：{1}。
Installed: {0} (up to date). ||| 已安裝：{0}（已是最新）。
Latest release: {0}. Click Install to download it. ||| 最新版本：{0}。點選“安裝”即可下載。
Input: {0} ||| 輸入：{0}
Output: {0} ||| 輸出：{0}
■  Stop Game ||| ■  停止遊戲
Updated ||| 已更新
Updated: {0} ||| 已更新：{0}
1 level down ||| 低 1 級
2 levels down ||| 低 2 級
boost ||| 提升
full ||| 完整
ultra ||| 超
{0}  (experimental) ||| {0}  （實驗性）
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| 已清除。在設定 GitHub 網址之前，此自訂執行器的按鈕處於停用狀態。
Saved: {0} ||| 已儲存：{0}
This runner has no console selection. ||| 此執行器沒有控制檯選項。
the latest release has no darner.exe. ||| 最新版本沒有 darner.exe。
the latest release has no {0}. ||| 最新版本沒有 {0}。
the latest release has no {0}. Use the Releases page. ||| 最新版本沒有 {0}。請使用釋出頁面。
Foxhound.exe was not found in the zip. ||| 壓縮包中未找到 Foxhound.exe。
Installed in {0} ||| 已安裝到 {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| 已安裝版本未知。最新版本：{0}。點選“安裝”獲取。
Add variable ||| 新增變數
No GitHub URL set yet. Set it in Custom Runners above. ||| 尚未設定 GitHub 網址。請在上方的“自訂執行器”中設定。
Exe runs ||| 程式執行
First frame ||| 首幀
Main menu ||| 主選單
In the world ||| 進入世界
Playable ||| 可遊玩
Complete ||| 完成
Groundwork ||| 基礎工作
RT on ||| RT 開
RT off ||| RT 關
{n0} testers · {n1} with evidence ||| {n0} 名測試者 · {n1} 名提供證據
All files ||| 所有檔案
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| 遊戲自身的渲染尺寸作為輸出尺寸的一部分；當 DLSS 或 FSR 進行放大時，則改用其尺寸。立即生效：遊戲會重新建立其渲染資源。
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| 區域性光源陰影的品質。立即生效：遊戲會重新建立其渲染資源。
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| 允許遊戲在其非同步計算佇列上執行工作。立即生效。
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| 裝飾紋理的解析度，以二的冪次向下位移表示。立即生效：遊戲會重新建立其渲染資源。
Texture detail distance scale, all textures. Takes effect at once. ||| 紋理細節距離比例，所有紋理。立即生效。
Texture detail distance scale, high-detail materials. Takes effect at once. ||| 紋理細節距離比例，高細節材質。立即生效。
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| 紋理細節距離比例，中細節材質。立即生效。
Texture detail distance scale, low-detail materials. Takes effect at once. ||| 紋理細節距離比例，低細節材質。立即生效。
Texture detail distance scale, buildings. Takes effect at once. ||| 紋理細節距離比例，建築。立即生效。
Texture detail distance scale, objects. Takes effect at once. ||| 紋理細節距離比例，物體。立即生效。
Texture detail distance scale, high-detail models. Takes effect at once. ||| 紋理細節距離比例，高細節模型。立即生效。
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| 紋理細節距離比例，無父級的高細節模型。立即生效。
Texture detail distance scale, distant models. Takes effect at once. ||| 紋理細節距離比例，遠處模型。立即生效。
Texture detail distance scale, far models, level 1. Takes effect at once. ||| 紋理細節距離比例，遠景模型，等級 1。立即生效。
Texture detail distance scale, far models, level 2. Takes effect at once. ||| 紋理細節距離比例，遠景模型，等級 2。立即生效。
Texture detail distance scale, far models, level 3. Takes effect at once. ||| 紋理細節距離比例，遠景模型，等級 3。立即生效。
Texture detail distance scale, far models, level 4. Takes effect at once. ||| 紋理細節距離比例，遠景模型，等級 4。立即生效。
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| 流送器每個影格最多執行的紋理細節升級。立即生效。
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| 鏡頭光暈的解析度，為螢幕的二的冪次分之一。立即生效。
Highest texture quality of people. Takes effect at once. ||| 人物的最高紋理品質。立即生效。
Highest texture quality of people's props. Takes effect at once. ||| 人物道具的最高紋理品質。立即生效。
Lets the title use its transfer queues. Takes effect at once. ||| 允許遊戲使用其傳輸佇列。立即生效。
Highest texture quality of vehicles. Takes effect at once. ||| 載具的最高紋理品質。立即生效。
Vehicles in high detail at once. Takes effect at once. ||| 同時以高細節顯示的載具。立即生效。
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| 以不受限解析度進行體積效果的光線步進。立即生效：遊戲會重新建立其渲染資源。
Highest texture quality of weapons. Takes effect at once. ||| 武器的最高紋理品質。立即生效。
  by ReTerryDavis ||| 作者：ReTerryDavis
  by readmet3xt-lab ||| 作者：readmet3xt-lab
  by recklessfish ||| 作者：recklessfish
Top 10 of The race, from  ||| The race 前 10，來自
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| 遊戲的運動模糊。立即生效：遊戲會重新建立其渲染資源。
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| 畫面伽馬值，在遊戲預設值 15 時為 2.4（gamma x 0.0533 + 1.6）。立即生效。
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| 遊戲在上限旁保持的影格速率；未找到讀取它的程式。立即生效。
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| 高階部分的第二個銳化強度；未找到讀取它的程式。立即生效。
Installed in {0} (release {1}) ||| 已安裝於 {0}（版本 {1}）
Only Install "Update" if you have a full build! ||| 只有在已安裝完整版時才安裝 "Update"！
Export/Import Save ||| 匯出/匯入存檔
Export Save ||| 匯出存檔
Import Save ||| 匯入存檔
Choose the runner whose save you want to export. ||| 請選擇要匯出存檔的執行器。
No installed runner has a saves folder yet. ||| 已安裝的執行器中尚無存檔資料夾。
Exported {0}. ||| 已匯出 {0}。
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| 請勿選擇存檔資料夾的子資料夾或父資料夾，必須直接選擇存檔資料夾本身。
Name this save ||| 為此存檔命名
Give the save a name: ||| 請為存檔命名：
A save with this name already exists. ||| 已存在同名存檔。
Imported {0}. ||| 已匯入 {0}。
Export failed: {0} ||| 匯出失敗：{0}
Import failed: {0} ||| 匯入失敗：{0}
The folder must be named "saves". Choose the saves folder itself. ||| 資料夾必須名為 "saves"。請選擇存檔資料夾本身。
The name contains characters that are not allowed in a file name. ||| 名稱包含檔名中不允許的字元。
Choose folder ||| 選擇資料夾
MFG Unlocker for Nvidia ||| 適用於 Nvidia 的 MFG Unlocker
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| 為 Nvidia 顯示卡解鎖多畫格生成。AMD 顯示卡無法使用！
Install MFG Unlocker into: ||| 將 MFG Unlocker 安裝到：
Could not read the MFG Unlocker release page: {0} ||| 無法讀取 MFG Unlocker 釋出頁面：{0}
The newest release has no MFGUnlocker zip. ||| 最新版本沒有 MFGUnlocker 壓縮包。
Could not read the MFG Unlocker releases: {0} ||| 無法讀取 MFG Unlocker 的釋出版本：{0}
No MFG Unlocker release with a zip was found. ||| 未找到帶壓縮包的 MFG Unlocker 版本。
Choose an MFG Unlocker version to download: ||| 選擇要下載的 MFG Unlocker 版本：
Install an older MFG Unlocker ||| 安裝較早的 MFG Unlocker 版本
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| 從 {0} 刪除 MFGUnlocker.dll？其他模組不會受影響。
Could not install MFG Unlocker: {0} ||| 無法安裝 MFG Unlocker：{0}
The zip has no MFGUnlocker.dll. ||| 壓縮包中沒有 MFGUnlocker.dll。
(newest) ||| （最新）
Pipeline / shared cache for CNF ||| CNF 的管線/共用快取
Pipeline / shared cache for Original CNF ||| Original CNF 的管線/共用快取
Pipeline / shared cache for Larpcity ||| Larpcity 的管線/共用快取
Pipeline / shared cache for Larp-AMD ||| Larp-AMD 的管線/共用快取
Show your Americas Launcher status on Discord while the launcher is open. ||| 啟動器開啟時，在 Discord 上顯示 Americas Launcher 狀態。
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| 遊戲執行時在 Discord 上顯示目前版本名稱。關閉後僅顯示 GTA VI。
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| 如果 Windows 安全性對 Original CNF 發出警示，請保持檔案封鎖狀態。請確認下載來源，並在執行前請執行器維護者檢查警示。
Mods for CNF may not work yet. This has not been tested. ||| CNF 的模組可能暫時無法使用，尚未測試。
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods。如果缺失，啟動器會建立它。此處無法更改該資料夾。
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動查詢：%LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves。每臺電腦的標題 ID 不同，因此啟動器會自動為你查詢。此處無法更改該資料夾。
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| 尚未找到。請先啟動一次 CNF 以建立 data\TITLE_ID\saves 資料夾，然後點選 Refresh。
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| 尚未找到。請先啟動一次 CNF 以建立 data\TITLE_ID 資料夾，然後重新開啟此頁面。
Play Series S ||| 執行 Series S
Play Series X ||| 執行 Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| 這裡是各 runner 的 GitHub 地址。點選某個 runner 即可在瀏覽器中開啟其頁面。
Which runner's saves do you want to bring back? ||| 要恢復哪個 runner 的存檔？
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| 尚沒有可恢復的 saves.old 備份。第一次點選 Install 時會建立備份。
Restore the original saves for {0}? ||| 要還原 {0} 的原始存檔嗎？
The oldest backup is from {0}. ||| 最早的備份建立於 {0}。
Your current saves will move to saves.replaced and replace any previous copy there. ||| 目前的存檔會移至 saves.replaced 資料夾，並取代其中原有的副本。
Re-Saved: {0}. ||| 已恢復：{0}
Installed {0} into {1}. ||| 已將 {0} 安裝到 {1}。
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| 請先啟動一次 {0}，以建立其存檔資料夾（data\<TITLE_ID>\saves）。未在那裡安裝任何內容。
Choose a save in the list first. ||| 請先在列表中選擇一個存檔。
Loading saves... ||| 正在載入存檔...
No saves in the list yet. ||| 列表中暫無存檔。
Wait until CNF has finished. ||| 請等待 CNF 完成。
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| 請先在設定中設定 Game Folder，game-dir.txt 將據此寫入。
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install 會下載 larp.zip 並解壓，同時用你的 Game Folder 寫入 game-dir.txt。Play 會執行 series-s.cmd 或 series-x.cmd。
Downloads the newest larp.zip. ||| 下載最新的 larp.zip。
Different build ||| 版本不同
Installed build: {0}. Use Install to switch to {1}. ||| 已安裝的版本：{0}。按一下「安裝」切換至 {1}。
Install save ||| 安裝存檔
(applied) ||| （已應用）
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| 這將刪除 victory.exe 和整個資料夾 {0}，包括其設定、快取和存檔。繼續嗎？
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| 這將刪除 darner.exe 和整個資料夾 {0}，包括其設定、快取、NVIDIA 檔案和所有 Darner 存檔。繼續嗎？
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| 從 {0} 中刪除 ViceX-Darner（vicex.dll 和 vicex 資料夾）？其他模組不會被改動。
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| 從 {0} 中刪除 worldsmith.dll？其他模組不會被改動。
Could not check for updates (offline?). ||| 無法檢查更新（是否離線？）
Could not check the release page: {0} ||| 無法檢查釋出頁面：{0}
Could not delete everything about ReVIctory: {0} ||| 無法完全刪除 ReVIctory：{0}
Could not delete everything about darner: {0} ||| 無法完全刪除 darner：{0}
Could not delete everything: {0} ||| 無法全部刪除：{0}
Could not delete victory.exe: {0} ||| 無法刪除 victory.exe：{0}
Could not install ViceX-Darner: {0} ||| 無法安裝 ViceX-Darner：{0}
Could not install World Smith Trainer VI: {0} ||| 無法安裝 World Smith Trainer VI：{0}
Could not load the CNF releases: {0} ||| 無法載入 CNF 版本：{0}
Could not load the ReVIctory releases: {0} ||| 無法載入 ReVIctory 版本：{0}
Could not load the fix releases: {0} ||| 無法載入修復版本：{0}
Could not load the other releases from the release page: {0} ||| 無法從釋出頁面載入其他版本：{0}
Could not load the saves list: {0} ||| 無法載入存檔列表：{0}
Could not make the saves.old backup: {0} ||| 無法建立 saves.old 備份：{0}
Could not open the file: {0} ||| 無法開啟檔案：{0}
Could not read the CNF release page: {0} ||| 無法讀取 CNF 釋出頁面：{0}
Could not read the ViceX-Darner release page: {0} ||| 無法讀取 ViceX-Darner 釋出頁面：{0}
Could not read the World Smith Trainer VI release page: {0} ||| 無法讀取 World Smith Trainer VI 釋出頁面：{0}
Could not read the fix releases: {0} ||| 無法讀取修復版本：{0}
Could not start Foxhound.exe: {0} ||| 無法啟動 Foxhound.exe：{0}
Could not start darner.exe: {0} ||| 無法啟動 darner.exe：{0}
Re-Save failed: {0} ||| Re-Save 失敗：{0}
Failed to delete Darner cache: {0} ||| 無法刪除 Darner 快取：{0}
Failed to delete the CNF cache: {0} ||| 無法刪除 CNF 快取：{0}
Changes are written to {0} at once. Some take effect at the next start. ||| 更改會立即寫入 {0}。部分更改將在下次啟動時生效。
Not written: {0} ||| 未寫入：{0}
Install failed (is the game still running?): {0} ||| 安裝失敗（遊戲是否仍在執行？）：{0}
Delete failed (is the game still running?): {0} ||| 刪除失敗（遊戲是否仍在執行？）：{0}
Downloading larp.zip... ||| 正在下載 larp.zip...
Downloading victory.exe... ||| 正在下載 victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| 將最新的 leila.exe 下載到所選資料夾。
Downloads the newest victory.exe. ||| 下載最新的 victory.exe。
Deletes the victory.exe in the game folder. ||| 刪除遊戲資料夾中的 victory.exe。
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| 刪除 victory.exe 以及 %LOCALAPPDATA% 中的 revictory 資料夾（設定、快取、存檔）。
Install darner.exe first (Install last or Install old). ||| 請先安裝 darner.exe（Install last 或 Install old）。
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last 會下載最新的 victory.exe。Install old 可讓你選擇任意版本。
No Windows fix was found in the releases. ||| 釋出中未找到適用於 Windows 的修復。
No darner.exe is in that folder yet. Click Install to download it there. ||| 該資料夾中還沒有 darner.exe。點選 Install 即可下載到此處。
No releases with a larp.zip were found. ||| 未找到包含 larp.zip 的釋出。
No releases with a leila.exe were found. ||| 未找到包含 leila.exe 的釋出。
No releases with a victory.exe were found. ||| 未找到包含 victory.exe 的釋出。
Open Release ||| 開啟發布
Open this build's test report on portwatch-vi.xyz ||| 在 portwatch-vi.xyz 上開啟此版本的測試報告
Open this project's repository ||| 開啟專案存放庫
Opens portwatch-vi.xyz in your browser to report a test. ||| 在瀏覽器中開啟 portwatch-vi.xyz 以報告測試。
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| 選擇你自己放入的 victory.exe。它會被視為已下載；如果沒有匹配的釋出，其版本將顯示為未知。
Pick an earlier release of leila.exe. ||| 選擇較早的 leila.exe 版本。
Pick any ReVIctory release. ||| 選擇任意 ReVIctory 釋出。
Pick any release. ||| 選擇任意釋出。
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| 選擇 darner.exe 所在的資料夾（即遊戲 exe 所在的資料夾）。不會下載任何內容。
Stop the game before deleting ReVIctory. ||| 刪除 ReVIctory 之前請先停止遊戲。
Stop the game before deleting victory.exe. ||| 刪除 victory.exe 之前請先停止遊戲。
The file must be victory.exe. ||| 檔案必須是 victory.exe。
Wait until victory.exe has finished. ||| 請等待 victory.exe 完成。
Choose the victory.exe you added yourself ||| 選擇你自己新增的 victory.exe
Checking victory.exe against all releases... ||| 正在將 victory.exe 與所有釋出進行比對...
Choose a release of leila.exe to download: ||| 選擇要下載的 leila.exe 版本：
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| 選擇 leila.exe 的資料夾（Leila 會在首次啟動時設定其遊戲資料夾）
Closest effort to playable ||| 最接近可玩的程度
CNF Mods Folder ||| CNF 模組資料夾
CNF Save folder ||| CNF 存檔資料夾
Install "{0}" into: ||| 將“{0}”安裝到：
Top 10 of The race, from ||| The race 前 10，來自
The options of the game's F10 menu. Each change is written to settings.ini. ||| 遊戲 F10 選單的選項。每次更改都會寫入 settings.ini。
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 顯示效能面板（影格速率、時間、記憶體）；F10 顯示設定選單：超解析度（DLSS 或 FSR）及其模式和銳化、畫格生成（DLSS 或 FSR）和 Reflex，並保留到下次啟動。
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| 僅首次啟動時：CNF 會編譯著色器——這可能需要幾十分鐘（16 GB 顯示卡上報告約 30–40 分鐘）；載入緩慢，請勿關閉。若編譯完成後螢幕保持灰色/空閒，請在遊戲視窗中按一次回車鍵。
Graphical fidelity ||| 畫質
Memory use ||| 記憶體佔用
GPU: N/A ||| GPU: 無
Game executable (*.exe) ||| 遊戲執行檔 (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} 以輸入尺寸渲染，並放大到輸出尺寸。
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} 以此尺寸渲染，並放大到 1080p。
by {0} ||| 作者：{0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt 尚不存在。請先啟動一次 Darner，遊戲會建立它。
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| 無法連線到 git.gtahub.st。該網站可能在你的網路中被遮蔽，或暫時無法訪問。請檢查網路連線（或嘗試其他網路）後重試。
Check manually added CNF ||| 檢查手動新增的 CNF
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| 選擇你自己放置的 CNF-Larp 資料夾。之後的更新、共用快取和存檔都將使用該資料夾。
Move CNF folder ||| 移動 CNF 資料夾
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| 下載最新的 worldsmith.dll。
Original CNF Mods Folder ||| Original CNF 模組資料夾
Mods for Original CNF do not work yet. This has not been tested. ||| Original CNF 的模組暫時無法使用，尚未經過測試。
Larpcity (Community) Mods Folder ||| Larpcity (Community) 模組資料夾
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Community CNF-Larp 資料夾內的模組資料夾。缺失時啟動器會自動建立。此處無法更改該資料夾。
Larp-AMD Mods Folder ||| Larp-AMD 模組資料夾
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Larp-AMD 資料夾內的模組資料夾。缺失時啟動器會自動建立。此處無法更改該資料夾。
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| 將 worldsmith.dll 安裝到您選擇的執行器：Darner、VIctory Based Runners、Vodka、Community CNF-Larp 和 Larp-AMD。不包括 Original CNF。
Choose a World Smith Trainer VI version to download: ||| 選擇要下載的 World Smith Trainer VI 版本：
Install an older World Smith Trainer VI ||| 安裝舊版 World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| 無法讀取 World Smith Trainer VI 釋出版本：{0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| 未找到包含 worldsmith.dll 的 World Smith Trainer VI 釋出版本。
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| 原版 CNF 存檔資料夾
Larpcity (Community) save folder ||| 社群 CNF-Larp 存檔資料夾
Phone photos ||| 手機相片
Export PNG ||| 匯出 PNG
No phone photos found. Choose the game's storage folder. ||| 找不到手機相片。請選擇遊戲的 storage 資料夾。
Cannot read this folder. Choose the game's storage folder. ||| 無法讀取此資料夾。請選擇遊戲的 storage 資料夾。
Cannot read this photo. Try another file or refresh. ||| 無法讀取此相片。請嘗試其他檔案或重新整理。
Could not export. Choose a new PNG file name. ||| 無法匯出。請為 PNG 檔案選擇新名稱。
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| 遊戲可能會忽略第二個 saves 資料夾中的檔案。變更前請先備份這兩個資料夾。
Gimzzy save folder ||| Gimzzy 存檔資料夾
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| 尚未找到。請先啟動一次 Gimzzy 以建立 data\TITLE_ID\saves 資料夾，然後點選 Refresh。
Achievements ||| 成就
Only IDs and progress recorded on this PC are available. ||| 僅顯示這台電腦上記錄的 ID 和進度。
Recorded {0} · Completed {1} ||| 已記錄 {0} 項 · 已完成 {1} 項
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| 尚無本機進度。LarpCity v1.3.1 及更早版本不會記錄成就。
Some records could not be read. Check the data folder and refresh. ||| 無法讀取部分記錄。請檢查資料夾並重新整理。
Choose data folder ||| 選擇資料夾
Larp-AMD save folder ||| Larp-AMD 存檔資料夾
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動位於 CNF-Larp-Community 資料夾中：data\<TITLE_ID>\saves。每臺電腦的標題 ID 都不同，因此啟動器會為您查詢。此處無法更改該資料夾。
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動位於 CNF-Larp-AMD 資料夾中：data\<TITLE_ID>\saves。每臺電腦的標題 ID 都不同，因此啟動器會為您查詢。此處無法更改該資料夾。
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| 安裝會從 git.gtahub.st/github/iceboerg00--larp-amd 下載 zip 版本，然後在下方記錄中執行 configure.cmd。Play 執行 series-s.cmd 或 series-x.cmd。
Original CNF ||| 原版 CNF
original CNF build ||| 原版 CNF 建置
Community CNF-Larp ||| 社群 CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| 適用於 AMD 顯示卡的社群 Larp
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| 安裝會從 github.com/larpcity/larp 下載 nvidia-FULL 或 amd-FULL 版本，然後在下方記錄中執行 configure.cmd。Play 執行 series-s.cmd 或 series-x.cmd。
Broken for now. It will be fixed later. ||| 目前已損壞，之後會修復。
Please continue from the log below. ||| 請繼續檢視下方記錄。
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install 會下載 larp.zip 並解壓，然後在下方記錄中執行 configure.cmd。Play 會執行 series-s.cmd 或 series-x.cmd。
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| 請先在設定中設定 Game Folder。configure.cmd 會把它作為第一個問題詢問。
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| 請手動下載，然後點選右上角的齒輪圖示選擇 CNF 資料夾進行設定。
(please extract the file from the zip) ||| （請先從 zip 中解壓檔案）
Set default folder ||| 設定預設資料夾
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| 重新使用 AppData 中的標準 CNF-Larp 資料夾。檔案不會被移動。
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| 將整個 CNF-Larp 資料夾移動到其他位置。之後的更新、共用快取和存檔都將使用新位置。
Choose the CNF-Larp folder ||| 選擇 CNF-Larp 資料夾
Choose where to move CNF-Larp ||| 選擇 CNF-Larp 的移動位置
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| 此資料夾看起來不像 CNF-Larp。請選擇包含 bin\larp.exe、series-s.cmd 或 series-x.cmd 的資料夾。
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| CNF-Larp 資料夾將被移動到新位置。移動可能會破壞指向舊資料夾的系統設定，例如快捷方式或連結。確定要繼續嗎？
CNF is not installed here, so there is nothing to move. ||| 此處未安裝 CNF，因此沒有可移動的內容。
A folder named CNF-Larp already exists in {0}. Pick another place. ||| {0} 中已存在名為 CNF-Larp 的資料夾。請選擇其他位置。
Could not move CNF-Larp: {0} ||| 無法移動 CNF-Larp：{0}
CNF-Larp was moved to: {0} ||| CNF-Larp 已移動到：{0}
Pick a place outside the CNF-Larp folder. ||| 請選擇 CNF-Larp 資料夾之外的位置。
Preparing the move... ||| 正在準備移動...
Moving CNF-Larp: {0}% ({1} of {2}) ||| 正在移動 CNF-Larp：{0}%（{1} / {2}）
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動查詢於 CNF-Larp 資料夾中：data\<TITLE_ID>\saves。每臺電腦的標題 ID 不同，因此啟動器會自動為你查詢。此處無法更改該資料夾。
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| CNF-Larp 資料夾內的模組資料夾。如果缺失，啟動器會建立它。此處無法更改該資料夾。
Export/Import ▾ ||| 匯出／匯入 ▾
Export a save from this PC into a local zip, or import one back. ||| 將這台電腦上的存檔匯出成 ZIP 檔，或從 ZIP 檔匯入存檔。
Data is fetched live from ||| 即時資料來源
A new release is available ({0} -> {1}). Click Install to update. ||| 有新版本可用（{0} → {1}）。請按「安裝」以更新。
by ReTerryDavis ||| 作者：ReTerryDavis
by TrustNo1-Coder ||| 作者：TrustNo1-Coder
by recklessfish ||| 作者：recklessfish
by readmet3xt-lab ||| 作者：readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
Please select the required information from the log. ||| 請在記錄中選取所需資訊。
Choose the Game Folder and the Game Executable in Settings first. ||| 請先在「設定」中選擇遊戲資料夾和執行檔。
A folder named {0} already exists in {1}. Pick another place. ||| {1} 中已有名為 {0} 的資料夾。請選擇其他位置。
Could not rename the folder to CNF-Larp: {0} ||| 無法將資料夾重新命名為 CNF-Larp：{0}
Setup completed. ||| 設定完成。
Failed to delete the {0} cache: {1} ||| 無法刪除 {0} 的快取：{1}
Wait until the CNF runner has finished, then delete it. ||| 請等 CNF 執行器結束後再將它刪除。
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| {0} 中已有名為 CNF-Larp 的資料夾。請先將它重新命名或移至其他位置。
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| 已將 CNF-Larp 複製到 {0}。CNF 現在使用這個資料夾。{1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| 要刪除 {0} 嗎？這會移除整個資料夾及其所有內容。
  by ReTerryDavis |||   作者：ReTerryDavis
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
  by readmet3xt-lab |||   作者：readmet3xt-lab
  by recklessfish |||   作者：recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| 新增本機資料夾
CNF-Larp was copied to  ||| CNF-Larp 已複製到 
Change Console ||| 更換主機
Check for Updates ||| 檢查更新
Controller Navigation: OFF ||| 控制器導覽：關閉
Controller Navigation: ON ||| 控制器導覽：開啟
Cool Start failed:  ||| Cool Start 失敗： 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start 將刪除所有已安裝的執行器（Victory / XCL）、管線/著色器快取，並重設 Americas Launcher 本機檔案。\n\n確定要重新開始嗎？
Could not check the release page:  ||| 無法檢查發佈頁面： 
Could not delete darner.exe:  ||| 無法刪除 darner.exe： 
Could not delete everything about ReVIctory:  ||| 無法完整刪除 ReVIctory 相關檔案： 
Could not delete everything about darner:  ||| 無法完整刪除 darner 相關檔案： 
Could not delete everything:  ||| 無法全部刪除： 
Could not delete the save: {0} ||| 無法刪除存檔：{0}
Could not delete victory.exe:  ||| 無法刪除 victory.exe： 
Could not install World Smith Trainer VI:  ||| 無法安裝 World Smith Trainer VI： 
Could not load the other releases from the release page:  ||| 無法從發佈頁面載入其他版本： 
Could not make the saves.old backup:  ||| 無法建立 saves.old 備份： 
Could not move CNF-Larp:  ||| 無法移動 CNF-Larp： 
Could not move everything:  ||| 無法全部移動： 
Could not move the file:  ||| 無法移動檔案： 
Could not open browser:  ||| 無法開啟瀏覽器： 
Could not open the file:  ||| 無法開啟檔案： 
Could not open the folder:  ||| 無法開啟資料夾： 
Could not read the World Smith Trainer VI release page:  ||| 無法讀取 World Smith Trainer VI 發佈頁面： 
Could not read the World Smith Trainer VI releases:  ||| 無法讀取 World Smith Trainer VI 版本： 
Could not rename the folder to CNF-Larp:  ||| 無法將資料夾重新命名為 CNF-Larp： 
Could not start darner.exe:  ||| 無法啟動 darner.exe： 
Data is fetched live from  ||| 資料即時取自 
Delete everything in the mods folder of  ||| 刪除以下 mods 資料夾中的所有內容： 
Delete the selected local save. GitHub saves cannot be deleted. ||| 刪除所選的本機存檔。無法刪除 GitHub 存檔。
Delete this local save? This cannot be undone. ||| 刪除此本機存檔？此操作無法復原。
Delete worldsmith.dll from:  ||| 從以下位置刪除 worldsmith.dll： 
Deleted {0}. ||| 已刪除 {0}。
FRAME GENERATION ||| 幀生成
FRAME RATE ||| 幀率
Failed to delete Darner cache:  ||| 無法刪除 Darner 快取： 
Failed to delete pipeline cache:  ||| 無法刪除管線快取： 
Folders ||| 資料夾
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 於 CNF-Larp 資料夾自動找到：data\&lt;TITLE_ID&gt;\saves。每台電腦的標題 ID 不同，啟動器會為您尋找。此處無法變更此資料夾。
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 於 CNF-Larp-AMD 資料夾自動找到：data\&lt;TITLE_ID&gt;\saves。每台電腦的標題 ID 不同，啟動器會為您尋找。此處無法變更此資料夾。
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 於 CNF-Larp-Community 資料夾自動找到：data\&lt;TITLE_ID&gt;\saves。每台電腦的標題 ID 不同，啟動器會為您尋找。此處無法變更此資料夾。
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動找到：%LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves。每台電腦的標題 ID 不同，啟動器會為您尋找。此處無法變更此資料夾。
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動找到：%LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves。每台電腦的標題 ID 不同，啟動器會為您尋找。此處無法變更此資料夾。
Game exe (game_scarlett_master.exe) ||| 遊戲 exe（game_scarlett_master.exe）
Install failed:  ||| 安裝失敗： 
Launch Options ||| 啟動選項
Launcher Language ||| 啟動器語言
Move folder ||| 移動資料夾
Shared saves ||| 共用存檔
Share progress across runners and keep each runner’s original saves. ||| 在執行器之間共用進度，並保留每個執行器的原始存檔。
Sharing with {0} ||| 與下列執行器共用：{0}
Shared progress is kept. Turn on to resume or change runners. ||| 已保留共用進度。開啟後可繼續遊戲或變更執行器。
Shared save folder ||| 共用存檔資料夾
View saves ||| 檢視存檔
Choose runners ||| 選擇執行器
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| 請為同一款遊戲選擇至少兩個執行器。系統會複製起始執行器的所有存檔。
Use compatible save versions. The launcher does not merge or convert saves. ||| 請使用彼此相容的存檔版本。啟動器不會合併或轉換存檔。
Start here ||| 從這裡開始
Turn on ||| 開啟
Resume shared saves ||| 繼續使用共用存檔
Choose at least two runners. Progress made while sharing was off stays separate. ||| 請選擇至少兩個執行器。關閉共用期間的遊戲進度會分開保留。
Resume ||| 繼續
No readable saves ||| 沒有可讀取的存檔
Different game title. ||| 遊戲不同。
Start two runners for the same game and save in at least one of them. ||| 請分別用兩個執行器啟動同一款遊戲，並至少在其中一個執行器中儲存遊戲。
Last saved by {0} ||| 上次儲存使用的執行器：{0}
Unknown runner ||| 未知執行器
Restore each runner’s original saves? Shared progress will stay in this folder. ||| 要還原每個執行器的原始存檔嗎？共用進度將保留在此資料夾中。
Could not read shared saves. Check the folder and refresh. ||| 無法讀取共用存檔。請檢查資料夾並重新整理。
Finish the interrupted move or restore before playing. ||| 請先完成中斷的移動或還原作業，再開始遊戲。
Turn off sharing to finish restoring the original saves. ||| 請關閉共用以完成原始存檔的還原。
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows 無法切換 {0} 的存檔資料夾。請關閉正在使用存檔資料夾或其子資料夾的檔案總管索引標籤和應用程式，然後再試一次。
Close the game and wait for save or folder operations to finish first. ||| 請先關閉遊戲，並等候存檔或資料夾作業完成。
The selected runner folder or its shared link changed. ||| 所選執行器的資料夾或其共用存檔連結已變更。
A saved original already exists. ||| 原始存檔的複本已存在。
Shared save backups ||| 共用存檔備份
Move back to the default folder ||| 移回預設資料夾
Move shared saves to this folder? ||| 要將共用存檔移至此資料夾嗎？
Private saves and backup history will stay where they are. ||| 個人存檔和備份記錄會保留在原本的位置。
Restore the shared backup from {0}? ||| 要還原 {0} 的共用備份嗎？
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| 這會取代所有參與共用之執行器的共用進度。啟動器會先驗證一份備份。個人存檔維持不變。
Shared saves and the best independent save each get {0} backup slots. ||| 共用存檔和最佳獨立存檔各有 {0} 個備份欄位。
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| 使用 Xbox（XInput）控制器瀏覽啟動器：方向鍵或左搖桿移動，A 選取，B 返回，LB/RB 切換頁面。遊戲執行時暫停。PlayStation 控制器可透過 Steam Input 或 DS4Windows 使用。
New ||| 新增
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| 尚未找到。請先啟動一次 CNF 以建立 data\\TITLE_ID\\saves 資料夾，然後按下重新整理。
Only local saves can be deleted. Saves from GitHub are not affected. ||| 只能刪除本機存檔。GitHub 存檔不受影響。
Open this runner's GitHub page in your browser. ||| 在瀏覽器中開啟此執行器的 GitHub 頁面。
Quit ||| 結束
Quit Americas Launcher? ||| 要結束 Americas Launcher 嗎？
Game ||| 遊戲
Runners & Storage ||| 執行器與儲存空間
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| 請檢查 folders.txt，在 Darner 中完成尚未結束的資料夾移動作業，然後重新整理。
Check the Vodka data folder in Launch Options before managing saves. ||| 管理存檔前，請在啟動選項中檢查 Vodka 資料夾。
Limit startup update checks to once every 10 hours ||| 啟動時每 10 小時最多檢查一次更新
Uninstall Darner… ||| 解除安裝 Darner…
Uninstall ReVIctory… ||| 解除安裝 ReVIctory…
Saves, data and mods are kept by default. ||| 預設會保留存檔、資料及模組。
Delete only {0}? Other files are kept. ||| 只刪除 {0}？其他檔案將保留。
Remove {0} and its local files? The game folder is kept. ||| 移除 {0} 和本機檔案？遊戲資料夾將保留。
Clear this box to also delete saves, data and mods. ||| 取消勾選此項目也會刪除存檔、資料及模組。
Keep saves, data and mods ||| 保留存檔、資料及模組
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| 只移除 bin\larp.exe？將保留此自訂資料夾中的其他檔案。
Launcher updates ||| 啟動器更新
Yes ||| 是
No ||| 否
Re-Save brings back the saves from before Install for:  ||| Re-Save 會還原安裝前的以下存檔： 
Re-Save failed:  ||| Re-Save 失敗： 
Select Version (+ Pre-Release) ||| 選取 Build(All)
Show Runners Name: ON ||| 顯示執行器名稱：開啟
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| 遊戲執行時在 Discord 上顯示執行器名稱。關閉後只顯示 GTA VI。
Some files could not be deleted:\n ||| 部分檔案無法刪除：\n
Stable Last ||| 最新穩定版
Start  ||| 開始 
Streamline folder (bin\\x64) ||| Streamline 資料夾（bin\\x64）
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| 您在此選擇的主機版本會被儲存，之後啟動時將直接啟動所選主機。您可以稍後在 Quick Play 右上角的設定中變更此選項。
The folder must be named \ ||| 資料夾名稱必須為 \
This deletes darner.exe and the whole folder  ||| 這會刪除 darner.exe 以及整個資料夾： 
This deletes victory.exe and the whole folder  ||| 這會刪除 victory.exe 以及整個資料夾： 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| 此資料夾看起來不是 CNF-Larp。請選擇包含 bin\\larp.exe、series-s.cmd 或 series-x.cmd 的資料夾。
Top 10 of The race, from  ||| 賽事前 10 名，來自 
Update Available ||| 有可用更新
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| 您目前的存檔已保留在與 saves 資料夾相鄰的 saves.old 備份資料夾中，用於： 
Your own extra arguments and environment variables for each runner. ||| 每個執行器專用的額外引數與環境變數。
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe 必須下載到存放遊戲檔案與遊戲 exe 的資料夾中 
soon ||| 即將推出
Adding OptiScaler will be available from the mod list. ||| 新增 OptiScaler 的功能將可從 mod 清單中使用。
Easier setup: a getting-started guide will be added so new users can get going faster. ||| 更簡單的設定：將新增入門指南，幫助新使用者更快上手。
•  Larp-AMD in CNF ||| •  CNF 中的 Larp-AMD
•  Larpcity in CNF ||| •  CNF 中的 Larpcity
•  Original CNF in CNF ||| •  CNF 中的原版 CNF
Quick Play will be more useful and better looking. ||| Quick Play 將更實用，外觀也更漂亮。
The Mods section will be improved and its mod list expanded. ||| Mods 區塊將改善，mod 清單也會擴充。
Vodka, Larp-dilih and Gimzzy runners will be added. ||| 將新增 Vodka、Larp-dilih 與 Gimzzy 執行器。
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| 想在啟動器中使用新語言？請透過左下角的問題與需求連結提交語言需求。
Add Custom Runner ||| 新增自訂執行器
Add to favourites ||| 加入我的最愛
Remove from favourites ||| 從我的最愛移除
Remove this custom runner? ||| 要移除此自訂執行器嗎？
Open page ||| 開啟頁面
Installed ||| 已安裝
Has its own page: Launch > {0} ||| 有自己的頁面：啟動 > {0}
Settings on its own page ||| 設定在專屬頁面
Open its page: settings, updates and the log. ||| 開啟它的頁面：設定、更新和記錄。
Game Settings ||| 遊戲設定
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| 您在此選擇的主機版本會被儲存，之後啟動時將直接啟動所選主機。您可以稍後在 Quick Play 右上角的設定中變更此選項。
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| 在瀏覽器中開啟 Vodka 的 GitHub 頁面。
Select Version ||| 選擇版本
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| 選擇任意 GitHub 版本，包括預先發行版。會下載並建置其提交。
Checks whether a newer release or commit is available. ||| 檢查是否有更新的版本或提交。
New source is downloaded. Build it to get vodka.exe. ||| 已下載新的原始碼。建置它以取得 vodka.exe。
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| 僅限首次啟動：Vodka 會編譯著色器——可能需要數十分鐘（16 GB 顯示卡上約 30–40 分鐘）；載入較慢，請勿關閉。若編譯後畫面一直灰屏或無回應，請在遊戲視窗中按一次 Enter。
Larpcity in Larp Based ||| Larp Based 中的 Larpcity
Original CNF in Larp Based ||| Larp Based 中的原版 CNF
Larp-AMD in Larp Based ||| Larp Based 中的 Larp-AMD
Built from source (Stable or Select Version) ||| 從原始碼建置（穩定版或所選版本）
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - 基於 Larp 的 Larp-CNF 執行器
Vodka Mods Folder ||| Vodka 模組資料夾
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Vodka 資料夾內的模組資料夾（預設 %LOCALAPPDATA%\larp\mods）。Vodka 會在下次啟動時載入其中所有 .dll 和 .asi。它也會載入 vodka.exe 旁邊 mods 資料夾中的模組，該資料夾不在此處顯示。此處無法變更該資料夾。
Gimzzy Mods Folder ||| Gimzzy 模組資料夾
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Gimzzy 資料夾內的模組資料夾。啟動器不會建立它。此處無法變更該資料夾。
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy 尚不載入模組。此資料夾中的檔案不會生效。
Pipeline / shared cache for Vodka ||| Vodka 的管線 / 共用快取
Interface size ||| 介面大小
# Play time
Play time ||| 遊戲時數
No play time yet. It is counted from Play until the game closes. ||| 還沒有遊戲時數。從按下開始遊戲到遊戲關閉期間計時。
{n0} h {n1} min ||| {n0} 小時 {n1} 分鐘
{n0} h ||| {n0} 小時
{n0} min ||| {n0} 分鐘
less than a minute ||| 不到一分鐘
Played: {0} ||| 已玩：{0}
In all: {0} ||| 總計：{0}
Running now ||| 正在執行
Last played {0} ||| 上次遊玩 {0}
Played {0} this time, {1} in all. ||| 本次遊玩 {0}，總計 {1}。
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| 尚未設定快速遊戲。請先在首頁設定。
{0} is not installed. Install it on the Larp Based page first. ||| {0} 尚未安裝。請先在 Larp Based 頁面安裝。
{0} is not installed. Install it in the launcher first. ||| {0} 尚未安裝。請先在啟動器中安裝。
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| 沒有名為 '{0}' 的執行器。請使用 cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay 或執行器 id（vodka、sandbar、...）。
# Discord button
Discord ||| Discord
Join our Discord for support ||| 加入我們的 Discord 取得支援
# Portwatch Mods
Browse Portwatch mods ||| 瀏覽 Portwatch 模組
Portwatch Mods ||| Portwatch 模組
Search mods or creators ||| 搜尋模組或作者
All categories ||| 所有類別
Most liked ||| 最受歡迎
Newest ||| 最新發布
Mod menus ||| 模組選單
Script hooks ||| 指令碼掛鉤
Graphics ||| 畫面
Fun ||| 趣味
Multiplayer ||| 多人遊戲
Launchers ||| 啟動器
Other ||| 其他
Choose a runner ||| 選擇執行器
No eligible runners ||| 沒有可用的執行器
Only reported working ||| 僅顯示使用者回報可用的模組
Creator’s page ↗ ||| 作者頁面 ↗
Compatibility ||| 相容性
Positive reports / total reports ||| 可用回報數 / 回報總數
No compatibility reports yet. ||| 尚無相容性回報。
Reported working ||| 使用者回報可用
No reports for this runner. Check compatibility with the creator. ||| 此執行器尚無回報，請向作者確認相容性。
Compatibility is uncertain. Check the creator’s instructions. ||| 相容性尚不確定，請參閱作者的說明。
Choose a runner in the built-in installer. ||| 請在內建安裝程式中選擇執行器。
Follow the creator’s setup instructions for this project. ||| 請依照作者的說明設定此專案。
Install a supported runner, then refresh. ||| 請先安裝支援的執行器，再重新整理。
Choose a runner to review the install. ||| 選擇執行器以預覽安裝內容。
Open installer ||| 開啟安裝程式
Review install ||| 預覽安裝
View project ||| 檢視專案
Review installation ||| 確認安裝內容
Only install mods from creators you trust. Mods can run code when you start the runner. ||| 請只安裝來自可信任作者的模組。模組可在執行器啟動時執行程式碼。
Files to add ||| 將新增的檔案
Existing files will not be replaced. ||| 不會取代現有檔案。
VIctory runners share their mods folder. ||| VIctory 系列執行器共用同一個模組資料夾。
No matching mods. Try a different search or filter. ||| 找不到符合的模組，請變更關鍵字或篩選條件。
See the creator’s page for details. ||| 詳情請參閱作者頁面。
Loading Portwatch mods… ||| 正在載入 Portwatch 模組…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| 無法取得即時回報，目前顯示 Portwatch 已發布的目錄。
Could not load the Portwatch catalog. ||| 無法載入 Portwatch 目錄。
Checking the latest release… ||| 正在檢查最新版本…
Choose the release file for your runner. ||| 請選擇適用於此執行器的發行檔案。
Downloading and checking files… ||| 正在下載並驗證檔案…
Installing… ||| 正在安裝…
Cancelled. ||| 已取消。
The request timed out. Try again. ||| 要求逾時，請再試一次。
No published release was found. Open the creator’s page. ||| 找不到已發布的版本，請開啟作者頁面。
No supported release file with a SHA-256 was found. Open the creator’s page. ||| 找不到附有 SHA-256 雜湊值的支援檔案，請開啟作者頁面。
This package needs a custom setup. Open the creator’s page for installation instructions. ||| 此套件需要特殊設定，請參閱作者頁面的安裝說明。
The runner changed or is busy. Check the selection and try again. ||| 執行器已變更或忙碌中，請確認選擇後再試一次。
This file already exists. No existing files will be replaced. ||| 此檔案已存在。不會取代任何現有檔案。
Install VISE with the required plugins in this runner first. ||| 請先為此執行器安裝 VISE 和必要的外掛程式。
This package needs ViceHook in the runner’s mods folder. ||| 此套件需要在執行器的模組資料夾安裝 ViceHook。
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| 此 ASI 必須能辨識出單一載入器。請參閱作者關於 VISE 或 ViceHook 的說明。
The download does not match GitHub’s SHA-256. No files were installed. ||| 下載檔案的 SHA-256 與 GitHub 提供的值不符，未安裝任何檔案。
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub 正在限制要求數量，請稍後再試或開啟作者頁面。
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| 此執行器沒有專用的模組資料夾，請檢查設定或參閱作者的說明。
Wait for the current operation or game to finish. ||| 請等待目前的操作或遊戲結束。
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| 向 Steam 新增一個用於開啟啟動器的捷徑。新增時必須關閉 Steam。
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| 將你自己的電台加入廣播輪盤：本機音樂、YouTube、Plex 或 Spotify。安裝會為每個選定的執行器執行作者的安裝程式（若缺少 VISE，也會一併安裝）。刪除會保留你的音樂和設定。若沒有其他模組使用 VISE，也會一併移除。
Allow Co-Op ||| 允許合作模式
Before you start the game, press Runtime and download the required files. ||| 開始遊戲前，請按下執行環境並下載所需檔案。
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| 缺少 Direct3D Agility SDK。請在執行環境中下載以啟用執行。
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| 從儲存庫的 GitHub 發行版下載現成的建置版本。不會進行任何編譯。
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| 將執行環境檔案（DLSS、Streamline、FSR 等）下載到 vodka.exe 旁邊。
Download the runtime files MiniXS uses, into its folder. ||| 將 MiniXS 使用的執行環境檔案下載到其資料夾中。
Downloads the newest release and runs its installer. ||| 下載最新版本並執行其安裝程式。
Downloads the newest stable MiniXS.exe. ||| 下載最新的穩定版 MiniXS.exe。
Drop a runner folder to use it ||| 拖入執行器資料夾即可使用
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| 安裝 Darner 時被詢問時請啟用模組。你也可以在 遊戲設定 → 其他設定 → 工具 下更改「載入模組」。重新啟動遊戲，然後按 F8。
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| 自動找到：%LOCALAPPDATA%\larp\data\<TITLE_ID>\saves。每台電腦的標題 ID 都不同，因此啟動器會為你查找。此處無法更改該資料夾。
Game settings: to change the game's settings, press F10 in the game. ||| 遊戲設定：如需更改遊戲設定，請在遊戲中按 F10。
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| 適用於 VIctory、darner 和 larp 執行器的玩法模組。安裝時會詢問它適用於哪個執行器。
Install Stable ||| 安裝穩定版
Install latest release ||| 安裝最新版本
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| 適用於 Vodka 的鍵盤和滑鼠控制，透過該版本自己的安裝程式。安裝會下載最新版本並進行驗證。
More runners will be added in the future. ||| 未來將新增更多執行器。
Music folder ||| 音樂資料夾
New Mods ||| 新模組
Nothing is copied, moved or downloaded. ||| 不會複製、移動或下載任何內容。
Open the LarpCity error guide ||| 開啟 LarpCity 錯誤指南
Pick any release, pre-releases included. ||| 選擇任一版本，包括預先發行版。
Remove truekeys from Vodka ||| 從 Vodka 移除 truekeys
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam 會以此名稱顯示 Americas Launcher 捷徑。變更後請再次按下「將你的執行器加入 Steam」。
The commit of the latest GitHub release (recommended). ||| GitHub 最新發行版的提交（建議）。
The newest release with a Windows zip or exe. ||| 含有 Windows zip 或 exe 的最新發行版。
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| 解鎖通知、進度清單和 100% 檢查清單。將 Achievements.dll 安裝到你選擇的執行器：Vodka、社群版 CNF-Larp、Larp-AMD 和 MiniXS。在遊戲中按 F11 查看清單。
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
original ||| 原版
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| 變更會立即儲存。遊戲執行時會讀取其中大部分設定。
Choose a SumoNoir Achievements version to download: ||| 選擇要下載的 SumoNoir Achievements 版本：
Choose a Vise Mod + Custom Radio version to download: ||| 選擇要下載的 Vise Mod + Custom Radio 版本：
Choose the folder that has {0} ||| 選擇含有 {0} 的資料夾
Choose the parent folder of Vodka's data, cache or mods folder. ||| 選擇 Vodka 資料、快取或模組資料夾的上層資料夾。
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| 請先關閉 Steam，再試一次。Steam 執行時會改寫其捷徑檔，因此變更會遺失。
Close the game first, then install or remove truekeys. ||| 請先關閉遊戲，再安裝或移除 truekeys。
Close the game first. A save cannot be restored while a game is running. ||| 請先關閉遊戲。遊戲執行時無法還原存檔。
Continue? ||| 繼續?
Contributions ||| 貢獻
Cool Start ||| 冷啟動
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| 冷啟動已完成。你的存檔匯出、資料、模組和自訂資料夾已保留。
Could not download Kerosene:  ||| 無法下載 Kerosene: 
Could not download Menyoo DX12:  ||| 無法下載 Menyoo DX12: 
Could not download Vise Mod + Custom Radio:  ||| 無法下載 Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| 無法取得 Vise Mod + Custom Radio 安裝程式以進行移除: 
Could not install SumoNoir Achievements:  ||| 無法安裝 SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| 無法移動 MiniXS 資料夾: 
Could not move the Vodka folder:  ||| 無法移動 Vodka 資料夾: 
Could not open the music folder:  ||| 無法開啟音樂資料夾: 
Could not open truekeys.ini:  ||| 無法開啟 truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| 無法讀取 SumoNoir Achievements 發行頁面: 
Could not read the SumoNoir Achievements releases:  ||| 無法讀取 SumoNoir Achievements 版本: 
Could not read the Vise Mod + Custom Radio release page:  ||| 無法讀取 Vise Mod + Custom Radio 發行頁面: 
Could not read the Vise Mod + Custom Radio releases:  ||| 無法讀取 Vise Mod + Custom Radio 版本: 
Could not start the Kerosene script:  ||| 無法啟動 Kerosene 指令碼: 
Could not start the Menyoo installer:  ||| 無法啟動 Menyoo 安裝程式: 
Could not start the Vise Mod + Custom Radio installer:  ||| 無法啟動 Vise Mod + Custom Radio 安裝程式: 
Delete Achievements.dll from:  ||| 從以下位置刪除 Achievements.dll: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| 下載 Vodka 使用的執行環境檔案。「全部下載」會將每個檔案放到 vodka.exe 旁邊。
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| 要為 Darner 啟用模組嗎? Darner 下次啟動時會載入其模組資料夾中的每個 DLL。
Install Achievements.dll into: ||| 將 Achievements.dll 安裝到:
Install an older SumoNoir Achievements ||| 安裝較舊的 SumoNoir Achievements
Install an older Vise Mod + Custom Radio ||| 安裝較舊的 Vise Mod + Custom Radio
Install into the plugins folder of: ||| 安裝到以下位置的 plugins 資料夾:
Installs on this PC ||| 安裝在此電腦上
Kerosene is not installed for any runner. ||| Kerosene 未安裝給任何執行器。
Larp build (not recognised) ||| Larp 建置版（無法辨識）
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| 移動 Vodka 資料夾
No SumoNoir Achievements release with an Achievements.dll was found. ||| 找不到包含 Achievements.dll 的 SumoNoir Achievements 發行版。
No Vise Mod + Custom Radio release with  ||| 找不到包含以下內容的 Vise Mod + Custom Radio 發行版: 
No default builds or caches to remove. Custom folders are kept. ||| 沒有可刪除的預設建置或快取。自訂資料夾會保留。
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| 找不到含遊戲 exe 的 larp 或 Vodka 執行器。請先設定執行器的資料夾（在其「執行」按鈕下）。
No releases with a Windows zip or exe were found. ||| 找不到含 Windows zip 或 exe 的發行版。
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| 尚無執行器有存檔資料夾。請先啟動一次執行器，讓其存檔資料夾（data\TITLE_ID\saves）建立。
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| 該資料夾中找不到執行器。請拖入含有執行器 .exe 的資料夾。
No runner with its game exe was found. Install the runner first, then try again. ||| 找不到含遊戲 exe 的執行器。請先安裝執行器，再試一次。
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| 找不到含遊戲 exe 的執行器。請先設定執行器的資料夾（在其「執行」按鈕下）。
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| 該資料夾中找不到存檔。請選擇存檔資料夾、含 TITLE_ID\saves 的 data 資料夾，或含 data 的執行器資料夾。
Nothing found. Drag the runner's folder onto the launcher instead. ||| 找不到任何項目。請改將執行器的資料夾拖到啟動器上。
Pick a place outside the Vodka folder. ||| 請選擇 Vodka 資料夾以外的位置。
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| 可攜模式需要可寫入的資料夾。請將啟動器移到你可以寫入的資料夾。
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| 要從遊戲資料夾移除 truekeys 嗎? 其 truekeys.ini（你的按鍵設定）也會一併刪除。若要保留，請先複製該檔案。
Restore this save into  ||| 將此存檔還原到 
Search finished. ||| 搜尋完成。
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| 請先設定遊戲（其資料夾和 game.exe）。truekeys 會放到遊戲資料夾中。
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| 多個執行器使用此資料夾。刪除前，請檢查每個執行器「執行」按鈕下顯示的資料夾。
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| 發生錯誤。啟動器會保持開啟；若行為不如預期，請重新啟動。詳細資訊也會記錄在 crash.log 中。
That folder is gone. ||| 該資料夾已不存在。
The Vodka folder was moved to:  ||| Vodka 資料夾已移動到: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| 目前的存檔會先備份，然後被取代。被取代的資料夾也會保留為 saves.replaced，直到下一次還原或安裝。
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| 遊戲尚未建立設定檔。請先啟動遊戲一次（啟動遊戲），然後再開啟遊戲設定。
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| 遊戲位於多個資料夾中。請選擇要遊玩的那個；你可以在設定中變更。
The game was not found. Choose the Game Folder and Game Executable yourself. ||| 找不到遊戲。請自行選擇遊戲資料夾和遊戲執行檔。
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| 啟動器不認得此建置版本。請選擇應執行它的頁面。該頁面上的安裝或更新會取代其檔案，啟動器會先詢問。
The minixs folder in that location is not empty. Pick another folder. ||| 該位置中的 minixs 資料夾不是空的。請選擇其他資料夾。
The save folder is gone. Start Vodka once, then press Refresh. ||| 存檔資料夾已不存在。請先啟動 Vodka 一次，然後按下重新整理。
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| 存檔資料夾已不存在。請先啟動一次以 Victory 為基礎的執行器，然後按下重新整理。
The save folder is gone. Start the runner once, then press Refresh. ||| 存檔資料夾已不存在。請先啟動執行器一次，然後按下重新整理。
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| 設定未完成：configure 未完成。請檢查記錄，然後在快速啟動中再次選擇此 CNF 版本以重新執行 configure。
This backup is locked. ||| 此備份已鎖定。
This replaces the runner files in a folder you chose yourself: ||| 這會取代你自行選擇的資料夾中的執行器檔案:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| 這會使用 nvprofile 執行下列程式。它會變更 vodka.exe 以及與其共用的其他應用程式的 NVIDIA 驅動程式設定檔。解除安裝 Vodka 後，此設定仍會保留。
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| 此 truekeys 發行版沒有 SHA-256 清單，因此無法檢查其下載內容。仍要安裝嗎?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| 此 victory.exe 未說明它是哪個執行器。請選擇應使用它的執行器。
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| 若要新增你自行下載的 CNF 資料夾，請按下「執行」按鈕下的「選擇資料夾」，或將資料夾拖到啟動器上。
Use this folder for {0}? ||| 將此資料夾用於 {0}?
VISE was not removed, because its installer could not be downloaded:  ||| VISE 未被移除，因為無法下載其安裝程式: 
VIctory build (not recognised) ||| VIctory 建置版（無法辨識）
Vodka now uses  ||| Vodka 現在使用 
Wait for the current operation or game to finish before changing a Custom Runner. ||| 變更自訂執行器前，請等待目前的作業或遊戲完成。
Wait for the current operation or game to finish before changing the folder. ||| 變更資料夾前，請等待目前的作業或遊戲完成。
Wait for the current operation or game to finish before deleting files. ||| 刪除檔案前，請等待目前的作業或遊戲完成。
Wait for the current operation or game to finish before resetting storage. ||| 重設儲存空間前，請等待目前的作業或遊戲完成。
Which CNF version should Quick Play use? ||| 快速啟動應使用哪個 CNF 版本?
Which copy of the game? ||| 遊戲的哪一個副本?
Which runner is Kerosene for? ||| Kerosene 是用於哪個執行器?
Which runner is Menyoo for? ||| Menyoo 是用於哪個執行器?
Which runner is this? ||| 這是哪個執行器?
You can change it in Settings. ||| 你可以在設定中變更。
You have ||| 你擁有
Your game was found and selected: ||| 已找到並選取你的遊戲:
is ready to install ||| 已準備好安裝
truekeys is not installed in the game folder yet. ||| truekeys 尚未安裝到遊戲資料夾中。
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} 不在該資料夾中。請選擇含有其 .exe 的資料夾。
Select your language ||| 選擇您的語言
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| 歡迎使用 Americas Launcher。本啟動器會自動設定、更新、建置並啟動 Xbox Series X|S (GDK) 相容層。本專案僅適用於您合法擁有且已在自己電腦上解壓的遊戲。Americas Launcher 不包含、不下載，也不散布遊戲、金鑰或主機 SDK 檔案。
Lets Start: ||| 開始吧：
Select Game folder and exe: ||| 選擇遊戲資料夾和 exe：
We recommend selecting the game folder and exe. ||| 建議選擇遊戲資料夾和 exe。
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| 遊戲 exe 必須直接位於遊戲資料夾中。如果不在，請先把遊戲 exe 移到遊戲資料夾中。
Let's begin ||| 開始吧
Welcome to ||| 歡迎使用
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| 按「開始遊戲」即可用你的執行器啟動遊戲。如果你略過了執行器，請先在這裡按「開始配置」。
Install, update and start the other runners. ||| 安裝、更新並啟動其他執行器。
Add mods to your runners and open their mod folders. ||| 為執行器新增模組並開啟模組資料夾。
Change the game folder, the exe, the language and more. ||| 變更遊戲資料夾、exe、語言等。
You can choose them on the first page of this setup. ||| 你可以在本設定的第一頁選擇它們。
Set folder and exe ||| 資料夾和 exe
How to use ||| 使用方法
empty ||| 空
Back ||| 返回
Skip ||| 略過
Finish ||| 完成
Welcome ||| 歡迎
to ||| 使用
Setup your Runner ||| 設定您的 Runner
Xbox console ||| Xbox 主機
Resolution ||| 解析度
Installing ||| 正在安裝
Install Done ||| 安裝完成
Building ||| 正在建置
Build Done ||| 建置完成
The install did not finish. Check the log. ||| 安裝未完成，請查看記錄。
The build did not finish. Check the log. ||| 建置未完成，請查看記錄。
Building can take 5 to 10 minutes. Please wait. ||| 建置可能需要 5 到 10 分鐘，請耐心等待。
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS 會安裝最新的穩定版本，無需建置。
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| 點選下方的 runner 來設定您的 runner，或點選 其他 runner 安裝其他 runner。
Other runners ||| 其他 runner
Some files in this runner's source were changed on this PC, and the update changes them too: ||| 此執行器原始碼中的部分檔案在本機上被修改過，而更新也會變更這些檔案：
Replace them with the new version? A copy of your files is saved first. ||| 要用新版本取代它們嗎？會先儲存一份你的檔案副本。
Uninstall ||| 解除安裝
Uninstall this recomp from your device. ||| 從你的裝置解除安裝此 recomp。
Uninstall Darner from your device. ||| 從你的裝置解除安裝 Darner。
Uninstall this CNF runner from your device. ||| 從你的裝置解除安裝此 CNF 執行器。
Delete FoxHound's installed files? ||| 要刪除 FoxHound 的已安裝檔案嗎？
The launcher did not download this copy, so it does not delete it. ||| 此副本不是啟動器下載的，因此不會刪除。
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| 更多樣的天氣
When this mod runs, Vodka's own Weather fix setting is turned off. ||| 執行此模組時，Vodka 自帶的 Weather fix 設定會被關閉。
Weather Settings ||| 天氣設定
Opens VarIableWeather.ini in the mods folder. ||| 在模組資料夾中開啟 VarIableWeather.ini。
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| 天氣以時段出現：先是遊戲自帶的天氣，接著是多雲、降雨、雷暴和暴風的多變天氣。安裝時會詢問用於哪個執行器。天氣設定用於編輯 VarIableWeather.ini（時段長度、變化程度、颶風）。
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| 在遊戲中按 F8 開啟 SixM 選單。選擇一個伺服器一起遊戲。
Host server ||| 架設伺服器
Opens the hosting guide. ||| 開啟架設指南。
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Larp 多人遊戲：彼此可見，一起駕駛、戰鬥和語音聊天。安裝時會詢問用於哪個執行器。架設伺服器說明如何執行伺服器。
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| 主題
Dark ||| 深色
Light ||| 淺色
System ||| 跟隨系統
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| 預設關閉。開啟後，同一遊戲的各個啟動器會共用一個存檔資料夾。每個啟動器保留自己的設定。
""";
}
