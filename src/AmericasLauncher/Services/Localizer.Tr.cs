// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Turkish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string TrData = """
- New Update available ||| Yeni güncelleme var
Minimize ||| Küçült
Maximize / Restore ||| Büyüt / Geri yükle
Close ||| Kapat
Github Page ||| GitHub sayfası
Home ||| Ana sayfa
Launch ||| Başlat
Save ||| Kayıtlar
Mods ||| Modlar
Port Status ||| Port durumu
Runners ||| Runner'lar
Settings ||| Ayarlar
Language ||| Dil
A new launcher update is available ||| Yeni bir launcher güncellemesi mevcut
Questions & Requests? ||| Sorular ve istekler?
Click here ||| Buraya tıkla
Rename this runner ||| Bu runner'ı yeniden adlandır
Launch options for this runner ||| Bu runner için başlatma seçenekleri
Runner Status ||| Runner durumu
Please select a runner ||| Lütfen bir runner seçin
Runner Settings ||| Runner ayarları
GPU: Off ||| GPU: Kapalı
Console: OFF ||| Konsol: KAPALI
Console: N/A ||| Konsol: Yok
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Ekran kartınızı seçin (AMD, Nvidia veya Kapalı). Kapalıyken önerilen ayarlar devre dışı kalır.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Bu runner için Xbox Series X, Xbox Series S ve KAPALI arasında geçiş yapmak için tıklayın.
↻  Update Source ||| ↻  Kaynağı güncelle
Download or update the runner's source with git. Nothing is built or run. ||| Runner'ın kaynağını git ile indirin veya güncelleyin. Hiçbir şey derlenmez veya çalıştırılmaz.
Install / Update ||| Kur / Güncelle
⚙  Build ||| ⚙  Derle
Build the source that is already downloaded. The source is not updated. ||| Zaten indirilmiş kaynağı derleyin. Kaynak güncellenmez.
▶  Launch Game ||| ▶  Oyunu başlat
Emulator version: - ||| Emülatör sürümü: -
Emulator version: not installed ||| Emülatör sürümü: kurulu değil
Emulator version: unknown ||| Emülatör sürümü: bilinmiyor
Emulator version: {0} ||| Emülatör sürümü: {0}
Source: {0} · not built yet ||| Kaynak: {0} · henüz derlenmedi
Source: {0} · built: {1} ||| Kaynak: {0} · derlendi: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Oyun klasörü ve oyun exe'si seçilmedi. Lütfen Ayarlar'dan seçin.
Send ||| Gönder
Git is unavailable ||| Git kullanılamıyor
Downloaded, not built ||| İndirildi, derlenmedi
Not installed ||| Kurulu değil
Checking for updates... ||| Güncellemeler kontrol ediliyor...
Source newer than build ||| Kaynak, derlemeden daha yeni
Up to date ||| Güncel
New update available ||| Yeni güncelleme var
Could not check for updates ||| Güncellemeler kontrol edilemedi
Best with Both ||| En iyisi: İkisi de
Best with AMD ||| En iyisi: AMD
Best with Nvidia ||| En iyisi: Nvidia
Best with Unknown ||| En iyisi: Bilinmiyor
Custom GitHub Repository ||| Özel GitHub deposu
Green: Runner is installed and up to date. ||| Yeşil: Runner kurulu ve güncel.
Red: Runner repository was deleted or is no longer working. ||| Kırmızı: Runner deposu silinmiş veya artık çalışmıyor.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Sarı: Üst akışta yeni kaynak var (Kaynağı güncelle) ya da indirildi ama henüz derlenmedi (Derle).
Yellow: Runner is installed, but an update is available. ||| Sarı: Runner kurulu, ama bir güncelleme var.
Black: Runner is not built yet. ||| Siyah: Runner henüz derlenmedi.
Black: Runner is not installed yet. ||| Siyah: Runner henüz kurulu değil.
Welcome to Americas Launcher ||| Americas Launcher'a hoş geldiniz
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Bir runner kurun, ayarlarınızı seçin ve oyunun kendi kopyanızı başlatın. Launcher ücretsizdir ve her zaman ücretsiz kalacaktır.
Quick Play ||| Hızlı oyun
Start setup ||| Kurulumu başlat
Check Update ||| Güncellemeyi kontrol et
Build ||| Derle
Play ||| Oyna
Update ||| Güncelle
Quick Play settings ||| Hızlı oyun ayarları
Change Settings ||| Ayarları değiştir
New Setup ||| Yeni kurulum
Delete Setup ||| Kurulumu sil
Planned / Future Updates ||| Planlanan / gelecek güncellemeler
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Zamanla daha fazla launcher dili eklenecek (İngilizce, Rusça, İspanyolca, Fransızca, Türkçe, Lehçe, Portekizce ve Basitleştirilmiş Çince zaten mevcut).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Kelvaroq runner'ı eklenecek. Hâlâ geliştiricisi tarafından yapılıyor ve yayınlandığında buraya eklenecek.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Runner güncellemeleri desteklenecek ve launcher bunlarla güncel tutulacak.
Release Notes ||| Sürüm notları
Buy me a coffee ||| Bana bir kahve ısmarla
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Güncellemeyi kontrol et, derle, sonra oyna.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Bir kez kurun: bir runner ve ayarlarını seçin. Bundan sonra yalnızca Güncellemeyi kontrol et, Derle ve Oyna.
Darner has nothing to build: Update downloads darner.exe. ||| Darner'ın derlenecek bir şeyi yok: Güncelle, darner.exe'yi indirir.
Setup saved. Press Check Update. ||| Kurulum kaydedildi. Güncellemeyi kontrol et'e basın.
Checking... ||| Kontrol ediliyor...
darner.exe is not downloaded yet. Press Update. ||| darner.exe henüz indirilmedi. Güncelle'ye basın.
A new release is available ({0}). Press Update. ||| Yeni bir sürüm var ({0}). Güncelle'ye basın.
A new release is available. Press Update. ||| Yeni bir sürüm var. Güncelle'ye basın.
Up to date. ||| Güncel.
Not installed yet. Press Update to download it, then Build. ||| Henüz kurulu değil. İndirmek için Güncelle'ye, sonra Derle'ye basın.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Bu Özel Runner'ın henüz bir GitHub adresi yok. Dişli > Ayarları değiştir'i kullanın.
Could not read the latest release. ||| En son sürüm okunamadı.
Could not check (offline or git missing). ||| Kontrol edilemedi (çevrimdışı veya git yok).
Could not check: {0} ||| Kontrol edilemedi: {0}
Rename runner ||| Runner'ı yeniden adlandır
Name for this Custom Runner: ||| Bu Özel Runner için ad:
OK ||| Tamam
Cancel ||| İptal
Next ||| İleri
1. Choose the runner for Quick Play: ||| 1. Hızlı oyun için runner'ı seçin:
Darner: DLSS settings ||| Darner: DLSS ayarları
{0}: Custom Runner settings ||| {0}: Özel Runner ayarları
{0}: Recommended settings & Launch options ||| {0}: Önerilen ayarlar ve başlatma seçenekleri
Save and finish setup ||| Kaydet ve kurulumu bitir
Save and close ||| Kaydet ve kapat
Enter the GitHub URL of this Custom Runner first. ||| Önce bu Özel Runner'ın GitHub adresini girin.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Hızlı oyun kurulumu silinsin mi? Kurulu runner'lar ve ayarları korunur.
Start a new setup? It replaces the current one. ||| Yeni bir kurulum başlatılsın mı? Mevcut kurulumun yerini alır.
  by TrustNo1-Coder |||   by TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Eski adı Nvidia - VIctory: Darner olarak yeniden adlandırıldı, ama aynı şekilde çalışıyor. En iyisi: Nvidia. Kur, git.gtahub.st'deki Darner sürümlerinden en yeni darner.exe'yi indirir; Play with Framegen bunu başlatır ve günlüğünü aşağıda gösterir.
1. Get the runner ||| 1. Runner'ı al
Install ▾ ||| Kur ▾
Install last ||| Son sürümü kur
Install old ||| Eski sürümü kur
Downloads the newest darner.exe. ||| En yeni darner.exe'yi indirir.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Son sürümü kur en yeni darner.exe'yi indirir. Eski sürümü kur daha önceki bir sürümü seçmenizi sağlar. İkisi de nereye kaydedileceğini sorar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| En yeni sürüm bozuksa darner.exe'nin önceki bir sürümünü seçin.
Install an older version ||| Eski bir sürümü kur
Choose a release of darner.exe to download: ||| İndirmek için bir darner.exe sürümü seçin:
Loading releases... ||| Sürümler yükleniyor...
Could not load the releases: {0} ||| Sürümler yüklenemedi: {0}
No releases with a darner.exe were found. ||| darner.exe içeren hiçbir sürüm bulunamadı.
{0}  (installed) ||| {0}  (kurulu)
Install old ||| Eski sürümü kur
Check for updates ||| Güncellemeleri kontrol et
Checks whether the runner has a newer release. ||| Runner'ın daha yeni bir sürümü olup olmadığını kontrol eder.
2. Play ||| 2. Oyna
Play with Framegen ||| Framegen ile oyna
Starts the downloaded darner.exe. ||| İndirilen darner.exe'yi başlatır.
Stop ||| Durdur
3. DLSS settings ||| 3. DLSS ayarları
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Oyunun F1 menüsüyle aynı ayarlar, darner-settings.txt dosyasına kaydedilir (yalnızca bunlar değişir; dosyanın geri kalanı olduğu gibi kalır). Bir sonraki başlatmada uygulanır.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Bu ayarları değiştirmek için Darner runner'ını kurun ve oyunu bir kez çalıştırın. Ayar dosyası çalıştığında otomatik oluşturulur.
FRAME GENERATION ||| KARE ÜRETİMİ
FRAME GEN TYPE ||| KARE ÜRETİM TÜRÜ
FRAME RATE CAP ||| KARE HIZI SINIRI
CONSOLE ||| KONSOL
SERIES X PICTURE ||| SERIES X GÖRÜNTÜSÜ
SERIES S PICTURE (sets the DLSS mode) ||| SERIES S GÖRÜNTÜSÜ (DLSS modunu ayarlar)
DLSS MODEL ||| DLSS MODELİ
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Bu projeden olmayan bir mod: RTX 20 ve 30 kartlarında DLSS kare üretimi.
FPS at the top ||| Üstte FPS
Shows the frame rate at the top of the picture. ||| Kare hızını görüntünün üstünde gösterir.
Stats panel (F3) ||| İstatistik paneli (F3)
The stats panel in the game. ||| Oyundaki istatistik paneli.
Fullscreen (no border) ||| Tam ekran (kenarlıksız)
Mouse capture ||| Fare yakalama
Mouse and keyboard ||| Fare ve klavye
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Fare ve klavyeyle oynanır (oyunda F1 > KEY BINDINGS tuşları değiştirir).
Keybinds ||| Tuş atamaları
Preload shaders (next start only) ||| Shader'ları önceden yükle (yalnızca bir sonraki başlatmada)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Oyun başlamadan önce her shader'ı oluşturur: biraz, belki uzun sürer. Bir kez yapılır, bir sonraki Framegen ile oynamada.
Other settings ||| Diğer ayarlar
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Oyunun F1 menüsünün geri kalanı: görüntü ince ayarları, kontroller ve performans anahtarları. Aynı Kaydet düğmesiyle kaydedilir.
Save settings ||| Ayarları kaydet
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| İpucu: oyunun içindeyken, oyunun kendi ayarlar menüsünü açmak için F1'e basın (DLSS, kare üretimi, kare hızı sınırı ve daha fazlası).
Log ||| Günlük
Installed: {0} (release {1}) ||| Kurulu: {0} (sürüm {1})
Installed: {0} ||| Kurulu: {0}
Not installed yet. Click Install. ||| Henüz kurulu değil. Kur'a tıklayın.
Downloading darner.exe... ||| darner.exe indiriliyor...
Downloading darner.exe... {n0}% ||| darner.exe indiriliyor... %{n0}
Downloading darner.exe... {n0} MB ||| darner.exe indiriliyor... {n0} MB
Install failed: {0} ||| Kurulum başarısız: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| En son sürüm: {0}. Kurulu sürüm bilinmiyor: güncellemek için Kur'a tıklayın.
Up to date (release {0}). ||| Güncel (sürüm {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Bir güncelleme var ({0} -> {1}). Güncellemek için Kur'a tıklayın.
Could not check (offline?). ||| Kontrol edilemedi (çevrimdışı mı?).
Loaded from {0} ||| {0} konumundan yüklendi
Saved. Applies at the next start of darner.exe. ||| Kaydedildi. darner.exe'nin bir sonraki başlatmasında uygulanır.
Could not save: {0} ||| Kaydedilemedi: {0}
Choose the folder with your game files and exe ||| Oyun dosyalarınızın ve exe'nin bulunduğu klasörü seçin
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe, oyun dosyalarınızın ve oyunun exe'sinin bulunduğu klasöre indirilmelidir (game_scarlett_master.exe'nin bulunduğu klasör).
Next, choose that folder. ||| Ardından bu klasörü seçin.
Mouse and keyboard defaults (Darner) ||| Fare ve klavye varsayılanları (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| "Fare ve klavye" seçeneğini açın ve kaydedin. Oyunda tuşları değiştirmek için F1 > Tuş atamaları (fare ve klavye) yolunu izleyin. {0} içindeki bindings.ini dosyasına kaydedilirler.
Sensitivity ||| Hassasiyet
Move up ||| Yukarı hareket
Move down ||| Aşağı hareket
Move left ||| Sola hareket
Move right ||| Sağa hareket
Right trigger (RT) ||| Sağ tetik (RT)
Left trigger (LT) ||| Sol tetik (LT)
Left bumper (LB) ||| Sol tampon (LB)
Right bumper (RB) ||| Sağ tampon (RB)
Left stick click (LS) ||| Sol analog tıklama (LS)
Right stick click (RS) ||| Sağ analog tıklama (RS)
Menu ||| Menü
View ||| Görünüm
D-pad up ||| D-pad yukarı
D-pad down ||| D-pad aşağı
D-pad left ||| D-pad sol
D-pad right ||| D-pad sağ
Data is fetched live from  ||| Veriler canlı olarak şuradan alınır:
Loading... ||| Yükleniyor...
Refresh ||| Yenile
Overall progress · closest effort to playable ||| Genel ilerleme · oynanabilirliğe en yakın çaba
Top 3 avg: --% ||| İlk 3 ort.: --%
Top 3 avg: {0}% · Reached: {1} ||| İlk 3 ort.: %{0} · Ulaşılan: {1}
Story progress ||| Hikâye ilerlemesi
Rendering ||| Render
Performance ||| Performans
Stability ||| Kararlılık
What changed ||| Neler değişti
Click any runner to open its GitHub repository in your browser. ||| Tarayıcınızda GitHub deposunu açmak için herhangi bir runner'a tıklayın.
Open GitHub ↗ ||| GitHub'ı aç ↗
Standalone program. Opens its GitHub repository. ||| Bağımsız program. GitHub deposunu açar.
Report a test ||| Test bildir
Failed to load: {0} ||| Yüklenemedi: {0}
All Victory-based runners support this page. ||| Tüm Victory tabanlı runner'lar bu sayfayı destekler.
Save folder ||| Kayıt klasörü
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Oyun kimliği her bilgisayarda farklıdır, bu yüzden launcher bunu sizin için bulur. Klasör buradan değiştirilemez.
Open save folder ||| Kayıt klasörünü aç
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Henüz kayıt klasörü yok. Darner runner'ını kurun ve oyunu bir kez çalıştırın; klasör otomatik oluşturulur.
Only works with the Darner based runner. ||| Yalnızca Darner tabanlı runner ile çalışır.
Mods folder ||| Mod klasörü
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Eksikse launcher bunu oluşturur. Runner bir sonraki başlatmada içindeki her .dll dosyasını yükler. Klasör buradan değiştirilemez.
Open mods folder ||| Mod klasörünü aç
No mods are installed. ||| Hiçbir mod kurulu değil.
Installed in the mods folder: {0} ||| Mod klasöründe kurulu: {0}
The mods folder could not be created: {0} ||| Mod klasörü oluşturulamadı: {0}
Open folder ||| Klasörü aç
Could not open the folder: {0} ||| Klasör açılamadı: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Oyun dizinini, exe yolunu, depolamayı ve launcher güncellemelerini yapılandırın.
Check for Updates ||| Güncellemeleri kontrol et
Auto Update: OFF ||| Otomatik güncelleme: KAPALI
Auto Update: ON ||| Otomatik güncelleme: AÇIK
Current version ||| Geçerli sürüm
Current version: v{0} ||| Geçerli sürüm: v{0}
Update Now ||| Şimdi güncelle
Game Folder ||| Oyun klasörü
Select Game Folder ||| Oyun klasörünü seç
Game Executable ||| Oyun exe'si
Select Game Exe ||| Oyun exe'sini seç
Custom Runners ||| Özel runner'lar
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Kendi runner'larınız için üç yuva. GitHub deposunun adresini sonunda .git olmadan girin. Örnek: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Önerilen ayarlar ve başlatma seçenekleri
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Her runner projesinin önerdikleri (Başlat ekranında ekran kartınızı seçin) ve buna ait kendi ek argümanlarınız ve değişkenleriniz. Sizinkiler önerilenlerin yerine geçer.
Recommended settings ||| Önerilen ayarlar
Recommended settings: ON ||| Önerilen ayarlar: AÇIK
Recommended settings: OFF ||| Önerilen ayarlar: KAPALI
Launch options ||| Başlatma seçenekleri
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| EK ARGÜMANLAR
Added after the runner's own arguments, e.g. --console series-s ||| Runner'ın kendi argümanlarından sonra eklenir, ör. --console series-s
ENVIRONMENT VARIABLES ||| ORTAM DEĞİŞKENLERİ
Name ||| Ad
Value ||| Değer
Remove ||| Kaldır
None yet. Add one, or paste a list of NAME=value lines. ||| Henüz yok. Bir tane ekleyin veya NAME=value satırlarından oluşan bir liste yapıştırın.
+ Add ||| + Ekle
Add a variable ||| Değişken ekle
Paste list ||| Listeyi yapıştır
Add NAME=value lines from the clipboard ||| Panodan NAME=value satırları ekle
Copy list ||| Listeyi kopyala
Copy these variables as NAME=value lines ||| Bu değişkenleri NAME=value satırları olarak kopyala
Remove all ||| Tümünü kaldır
Remove every variable for this runner ||| Bu runner için tüm değişkenleri kaldır
Storage & Cache ||| Depolama ve önbellek
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Kurulu runner'lar, pipeline / shader önbelleği ve özel klasörler. Cool Start her şeyi sıfırlar.
Cool Start (Reset) ||| Cool Start (Sıfırla)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Baştan başlamak için tüm runner'ları, önbelleği ve Americas Launcher yerel dosyalarını sil
Refresh Sizes ||| Boyutları yenile
Custom Directories ||| Özel dizinler
Runners Folder ||| Runner klasörü
Browse... ||| Gözat...
Reset ||| Sıfırla
Pipeline Cache ||| Pipeline önbelleği
Pipeline / Shader Cache ||| Pipeline / shader önbelleği
Delete Cache ||| Önbelleği sil
Installed Runners ||| Kurulu runner'lar
Delete ||| Sil
Review Before Build: OFF ||| Derlemeden önce incele: KAPALI
Review Before Build: ON ||| Derlemeden önce incele: AÇIK
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Kur / Güncelle'yi, Kaynağı güncelle (runner'ı git ile indirir, hiçbir şey derlemez veya çalıştırmaz) ve Derle (indirilen kaynağı güncellemeden derler) olarak böler; böylece runner'ın yeni kodu derlenmeden önce incelenebilir.
Select Custom Runners Directory ||| Özel runner'lar dizinini seç
Select Custom Pipeline / Shader Cache Directory ||| Özel pipeline / shader önbellek dizinini seç
Select the game folder ||| Oyun klasörünü seçin
Select the game exe (Game.exe) ||| Oyun exe'sini seçin (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner için önerilen ayarlar devre dışı (runner kendi ayarlarını yönetir).
GPU is set to Off — recommended settings are disabled. ||| GPU kapalı olarak ayarlandı — önerilen ayarlar devre dışı.
This runner has no recommended settings. ||| Bu runner'ın önerilen ayarı yok.
Arguments: {0} ||| Argümanlar: {0}
Environment variables: none. ||| Ortam değişkenleri: yok.
Environment variables: ||| Ortam değişkenleri:
No runners are installed yet. Install one on the Launch page first. ||| Henüz hiçbir runner kurulu değil. Önce Başlat sayfasından birini kurun.
Nothing to paste: copy lines like NAME=value first. ||| Yapıştırılacak bir şey yok: önce NAME=value gibi satırlar kopyalayın.
Nothing to copy yet. ||| Henüz kopyalanacak bir şey yok.
Copied {n0} variable(s) to the clipboard. ||| {n0} değişken panoya kopyalandı.
Could not copy: {0} ||| Kopyalanamadı: {0}
Not saved: {0} ||| Kaydedilmedi: {0}
Saved. No launch options. It starts normally. ||| Kaydedildi. Başlatma seçeneği yok. Normal şekilde başlar.
No launch options. It starts normally. ||| Başlatma seçeneği yok. Normal şekilde başlar.
Saved. {n0} variable(s), arguments: {1}. ||| Kaydedildi. {n0} değişken, argümanlar: {1}.
Saved. {n0} variable(s). ||| Kaydedildi. {n0} değişken.
{n0} variable(s), arguments: {1}. ||| {n0} değişken, argümanlar: {1}.
{n0} variable(s). ||| {n0} değişken.
Add a name. ||| Bir ad ekleyin.
A name cannot contain =. ||| Bir ad = içeremez.
This name is already in a row above. ||| Bu ad yukarıdaki bir satırda zaten var.
Checking for updates... ||| Güncellemeler kontrol ediliyor...
No releases published yet (current: v{0}). ||| Henüz yayınlanmış sürüm yok (geçerli: v{0}).
Update available: {0} (current: v{1}). ||| Güncelleme var: {0} (geçerli: v{1}).
You are up to date (v{0}). ||| Güncelsiniz (v{0}).
Latest release: {0} (current: v{1}). ||| En son sürüm: {0} (geçerli: v{1}).
Could not check for updates: {0} ||| Güncellemeler kontrol edilemedi: {0}
Update failed: {0} ||| Güncelleme başarısız: {0}
Update {0} found, but its download is not ready yet. ||| Güncelleme {0} bulundu, ama indirmesi henüz hazır değil.
Updating to {0}... the launcher restarts by itself. ||| {0} sürümüne güncelleniyor... launcher kendi kendini yeniden başlatır.
Updating to {0}: {1} ||| {0} sürümüne güncelleniyor: {1}
Auto Update failed: {0} ||| Otomatik güncelleme başarısız: {0}
Downloading update... ||| Güncelleme indiriliyor...
Extracting update... ||| Güncelleme çıkarılıyor...
Restarting launcher... ||| Launcher yeniden başlatılıyor...
Downloading update... {0}% ||| Güncelleme indiriliyor... %{0}
Checking the download... ||| İndirme kontrol ediliyor...
Installing update... ||| Güncelleme kuruluyor...
Error ||| Hata
Cool Start (Clean Reset) ||| Cool Start (Temiz sıfırlama)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start, kurulu tüm runner'ları (Victory / XCL), pipeline/shader önbelleğini siler ve Americas Launcher yerel dosyalarını sıfırlar.
Are you sure you want to start fresh? ||| Baştan başlamak istediğinizden emin misiniz?
Cool Start complete. All runners and local files have been reset. ||| Cool Start tamamlandı. Tüm runner'lar ve yerel dosyalar sıfırlandı.
Cool Start failed: {0} ||| Cool Start başarısız: {0}
Remove all {n0} environment variable(s) for {1}? ||| {1} için tüm {n0} ortam değişkeni kaldırılsın mı?
Remove all variables ||| Tüm değişkenleri kaldır
Failed to delete pipeline cache: {0} ||| Pipeline önbelleği silinemedi: {0}
Failed to delete {0}: {1} ||| {0} silinemedi: {1}
No GitHub URL is set for this runner yet. ||| Bu runner için henüz bir GitHub adresi ayarlanmadı.
Could not open browser: {0} ||| Tarayıcı açılamadı: {0}
Before you launch ||| Başlatmadan önce
Before the game starts: ||| Oyun başlamadan önce:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Pipeline seçeneği artık yok. Oyun önbelleğini oynarken zaten toplar. İkinci veya üçüncü oynayışta pipeline'lar oluşturulmuş olur.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X seçeneği bazı runner'larla çalışmaz. Siyah ekran veya çökme alırsanız diğer Xbox Series sürümünü deneyin.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Her runner'ın önerilen ayarlarını kullanmanız önerilir. Önerilen ayarları ve ne işe yaradıklarını Ayarlar'da görebilirsiniz.
What limits FPS (F2) ||| Kare hızını ne sınırlıyor (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Üstteki bir satır kare hızını neyin sınırladığını (kart, işlemci, hâlâ üretilen shader'lar) ve neyin yardımcı olabileceğini gösterir. F2, oynarken bunu açar veya kapatır.
Controls ||| Kontroller
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Otomatik: Kontrolcü ipuçları; fare ve klavye açıkken klavye ipuçları. Gamepad, DualSense: Yalnızca kontrolcüler. Klavye: Oyun her zaman klavye ve fareyi görür.
Vehicle auto-center ||| Araç otomatik ortalama
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Açık: Oyun, sürdüğünüz aracın arkasına kamerayı geri döndürür. Kapalı: Kamera çevirdiğiniz yerde kalır.
English keyboard ||| İngilizce klavye
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Açık: Oyun penceresinde İngilizce klavye düzeni kullanılır, böylece başka bir dil girişi tuşları almaz.
GPU (part of its name) ||| GPU (adının bir parçası)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Birden fazla ekran kartı olan bir bilgisayarda oyunu hangi kartın çalıştıracağı. Otomatik, Windows ve oyunun seçmesine izin verir.
Frame gen paused in movies ||| Kare üretimi filmlerde duraklatılır
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Açık: Oyun bir film oynatırken kare üretimi duraklar. Dünyada oyun neredeyse her karede bir film üzerinde çalışır, bu yüzden açık bırakılırsa kare üretimi sürekli kapalı kalabilir.
Force 3x on RTX 40 (mod) ||| RTX 40'ta 3x'i zorla (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: MFG unlocker (bir mod) üzerinden 3x DLSS kare üretimi. RTX 40'ta flip ölçümü yok: Akış 2x'ten daha az düzenli. Kart daha azını verirse 2x kalır. Bir sonraki başlatmada uygulanır.
Light estimate ||| Işık tahmini
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Oyunun ışın izlemesiyle aydınlattığı yerler için ışık; onsuz yapılır. Daha yüksek, gölgede daha parlak. Kapalı: Yok, bu yüzden odalar ve gölgeler daha karanlık olur.
Gray shadow lift ||| Gri gölge yükseltme
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Arayüzden önce karanlık sahne piksellerini aydınlatır. %0 kapalı, %100 en yüksek gri yükseltmedir. Canlı uygulanır ve yeniden başlatmadan kaydedilir.
Neutral probe light ||| Nötr sonda ışığı
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Açık: Işık tahmininin olmadığı yerlerde renkli ton yerine düz gri ışık. Işın izleme açıkken veya ışık tahmini kapalıyken etkisi yoktur.
Reflection estimate ||| Yansıma tahmini
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Açık: Yansımalara, gökyüzü yerine gösterecekleri şeyin yer tutucusu verilir. Garip renkler alabilir: Yansımalar yanlış görünüyorsa kapatın.
Fog cap ||| Sis sınırı
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Sis ve puslu havanın alabileceği en fazla ışık. Düşük değer, sisin çok parlamasını önler. Yok: Oyunun yaptığı gibi.
Ray tracing ||| Işın izleme
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Oyunun ışın izlemesi: Işık, gölgeler, yansımalar. En iyi görünür, ama daha yavaştır ve daha fazla kart belleği ister. Kapalı: Işık tahmini yerini alır.
Water light ||| Su ışığı
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Açık: Su kendi derinliğinin ışığını alır. Kapalı: Su daha koyu ve mavi olur, biraz daha hızlı.
Face relocation and heat haze ||| Yüz yeniden konumlandırma ve sıcak hava bulanıklığı
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Dışarıda bırakılır: Oyunun iki adımı atlanır: yüz yeniden konumlandırma ve sıcak hava bulanıklığı. Daha hızlı, ama bazı kartlarda görüntüyü bozuyorlardı. Çalıştır: Oyun ikisini de yapar.
Repainted textures ||| Yeniden boyanan dokular
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Oyunun bunu söylemeden yeniden boyadığı dokulara bu sıklıkta bakılır. Daha sık, değişiklikleri daha erken gösterir ama zaman alır. Kapalı: Olağan kontroller.
Early depth test ||| Erken derinlik testi
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Açık: Konsoldaki gibi, arkasında kalan pikseller renklendirilmeden atılır. Daha hızlı. Kapalı yalnızca testler içindir.
Skip big copy-backs ||| Büyük geri kopyalamaları atla
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Açık: Shader'ların büyük tamponlara yazdığı veriler her karede bilgisayara geri kopyalanmaz, kartta kalır. Daha hızlı. Kapalı yalnızca görüntünün eksik bir parçasını test etmek içindir.
Soft views (no cut freezes) ||| Yumuşak görünümler (kesmelerde donma yok)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Açık: Oyunun iki kez eşlediği bellek, pencere görünümleri yerine kopya olarak tutulur; pencere görünümleri kesmelerde oyunu donduruyordu.
Texture no wait ||| Doku beklemesiz
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Açık: Hâlâ yüklenen bir doku, beklenmeden mevcut haliyle gösterilir. Daha az takılma, bir an için bulanık doku.
Relay (speed, triangles) ||| Aktarma (hız, üçgenler)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Oyunun çizimini bizim iş parçacıklarımızdan birinden karta gönderir. Yüksek aşamalar daha hızlıdır ve bazı bilgisayarlarda bozuk üçgenler gösterebilir: Gösteriyorsa düşürün.
Card steps ||| Kart adımları
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| CPU'da kartı bekleyen adımlar, sırayla kartta yapılır. Yüksek aşamalar daha hızlıdır: Görüntü bozulursa düşürün.
Constants after placed copies ||| Yerleştirilmiş kopyalardan sonra sabitler
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Açık: Bir kopyanın az önce yazdığını okuyan bir doldurma, beklemeden kartın kendisinden alır. Bazı bilgisayarlarda daha hızlı.
Narrow GPU barriers ||| Dar GPU bariyerleri
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Açık: GPU işleri arasındaki beklemeler yalnızca kullanılanı kapsar, her şeyi değil. Daha hızlı olabilir. Bir test: Görüntü bozulursa kapatın.
Indirect batch ||| Dolaylı toplu iş
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Kartın hesapladığı oyun çizimleri toplu halde gönderilir. Yüksek aşamalar daha çok toplar: Daha hızlı. Görüntünün parçaları kayboluyorsa düşürün.
Card compares from (KB) ||| Kart karşılaştırmaları (KB'den itibaren)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Değişiklikler için CPU yerine kartta kontrol edilen en küçük oyun tamponu. 64, orada daha fazla kontrol yapar: Daha az CPU süresi, daha fazla kart belleği.
Constants heap in place ||| Sabitler yığını yerinde
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Açık: Oyunun küçük grafik yığını kopya olarak değil, kart belleğinde yerinde yaşar. Bir test: Görüntü bozulursa kapatın.
Thin lists ||| İnce listeler
Video memory limit ||| Video belleği sınırı
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Oyunun kullandığı video belleğini sınırlar; diğer programlar için yer bırakır. MB cinsinden bir sayı, en az 2048. Boş: Windows'un bütçesi.
Clear shader cache ||| Shader önbelleğini temizle
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Açık: Başlangıçta çevrilmiş shader'ları siler, böylece yeniden oluşturulurlar. Bir güncelleme görüntüyü bozduktan sonra kullanın.
Preload shaders ||| Shader'ları önceden yükle
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Açık: Oyun başlamadan önce tüm shader'ları oluşturur. Sonradan daha az takılma, ama ilk beklemesi uzun.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Açık: Oyunun çizim çağrıları bizim iş parçacıklarımızda kaydedilir. Genellikle daha hızlı. Kare üretimi bunu veya asenkron gönderimi gerektirir.
Join parts ||| Parçaları birleştir
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Oyun işinin kaç parçasının karta tek parça olarak gönderileceği. 8, daha az ama daha büyük parça gönderir: Daha az CPU süresi.
Async submit (frame gen without thin) ||| Asenkron gönderim (ince listeler olmadan kare üretimi)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Açık: Kart için iş, sırayla bizim iş parçacığımızdan gönderilir. Kare üretiminin ince listeler kapalıyken çalışmasını sağlar.
Controls and display ||| Kontroller ve ekran
Frame generation ||| Kare üretimi
Performance (advanced) ||| Performans (gelişmiş)
Picture ||| Görüntü
Hardware ray tracing ||| Donanım ışın izleme
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Oyunun ışınları kartın ışın izleme çekirdeklerinde. Bir deneme: Yukarıdaki Işın izleme yerine, onunla birlikte değil. Işın izleme shader'ları yeniden çevrilir.
More options ||| Diğer seçenekler
Delete darner.exe in folder ||| Klasördeki darner.exe'yi sil
Deletes the darner.exe in the folder you chose. ||| Seçtiğiniz klasördeki darner.exe'yi siler.
Stop the game before deleting darner.exe. ||| darner.exe'yi silmeden önce oyunu durdurun.
There is no darner.exe to delete yet. Install the runner first. ||| Henüz silinecek bir darner.exe yok. Önce runner'ı kurun.
Could not delete darner.exe: {0} ||| darner.exe silinemedi: {0}
1. Custom Runner 1 ||| 1. Özel Runner 1
2. Custom Runner 2 ||| 2. Özel Runner 2
3. Custom Runner 3 ||| 3. Özel Runner 3
1. Get FoxHound ||| 1. FoxHound'u al
1080p to 1440p ||| 1080p'den 1440p'ye
1113x626 (Balanced) ||| 1113x626 (Dengeli)
1280x720 (Quality) ||| 1280x720 (Kalite)
2. Game Settings ||| 2. Oyun ayarları
3. Settings ||| 3. Ayarlar
30 (the game) ||| 30 (oyun)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra Performans, en hızlı)
6x (most) ||| 6x (en fazla)
960x540 (Performance) ||| 960x540 (Performans)
Auto ||| Otomatik
Auto (by mode) ||| Otomatik (moda göre)
Balanced ||| Dengeli
DARK AREAS (number, e.g. 0.8) ||| KARANLIK ALANLAR (sayı, ör. 0.8)
DISPLAY ||| EKRAN
DLAA (native) ||| DLAA (yerel)
Default ||| Varsayılan
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| En son sürümden foxhound-windows-x64.zip dosyasını indirir ve açar.
FRAME RATE ||| KARE HIZI
FSR 3 (older cards) ||| FSR 3 (eski kartlar)
Full (default) ||| Tam (varsayılan)
GAME EXE (game_scarlett_master.exe) ||| OYUN EXE'Sİ (game_scarlett_master.exe)
Half ||| Yarım
High ||| Yüksek
Install ||| Kur
LOG (e.g. warn) ||| GÜNLÜK (ör. warn)
Launch Game ||| Oyunu başlat
Low ||| Düşük
Medium ||| Orta
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Yeniden başlatma gerektirir. Yükleme ekranları ve menü grafikleri her ayarda tam çözünürlükte kalır.
None ||| Yok
Off ||| Kapalı
Open FoxHound ||| FoxHound'u aç
PROCESS PRIORITY ||| İŞLEM ÖNCELİĞİ
PROFILE ||| PROFİL
Quality ||| Kalite
RESOLUTION ||| ÇÖZÜNÜRLÜK
Releases page ||| Sürümler sayfası
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Bağımsız çalışır. Kur, FoxHound zip dosyasını indirir ve açar; FoxHound'u aç, kendi ayarlar penceresi olan Foxhound.exe'yi başlatır (ayarları için oyunda F1'e basın).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE KLASÖRÜ (DLSS için; NVIDIA'nın Streamline SDK'sının bin\x64 klasörü)
Series S (faster) ||| Series S (daha hızlı)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Foxhound.exe'yi başlatır. Ayarları (çözünürlük, DLSS, klasörler...) kendi penceresinde.
TEXTURE LOADING ||| DOKU YÜKLEME
TEXTURE QUALITY (lower uses less video memory) ||| DOKU KALİTESİ (düşük değerler daha az video belleği kullanır)
Ultra Performance ||| Ultra Performans
VRAM LIMIT (GB, or auto) ||| VRAM SINIRI (GB, veya otomatik)
WATER (value from launcher.ini) ||| SU (launcher.ini'deki değer)
Written as it is. Use the value your launcher.ini already has. ||| Olduğu gibi yazılır. launcher.ini dosyanızdaki mevcut değeri kullanın.
Americas Launcher crashed ||| Americas Launcher çöktü
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| "Fare ve klavye"yi açın ve kaydedin. Tuşları değiştirmek için oyunda F1 > Tuş atamaları (fare ve klavye) yolunu izleyin.
Could not save: ||| Kaydedilemedi:
Downloading FoxHound... ||| FoxHound indiriliyor...
Game exe (game_scarlett_master.exe) ||| Oyun exe'si (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Önce Foxhound.exe'yi bir kez çalıştırın: ayar dosyası o zaman oluşur.
Saved. FoxHound uses them the next time it starts. ||| Kaydedildi. FoxHound bunları bir sonraki başlatmasında kullanır.
Streamline folder (bin\x64) ||| Streamline klasörü (bin\x64)
Unpacking... ||| Açılıyor...
The mods folder could not be created: ||| Mod klasörü oluşturulamadı:
Could not check: ||| Kontrol edilemedi:
Custom Runner ||| Özel Runner
Auto Update failed: ||| Otomatik güncelleme başarısız:
Could not check for updates: ||| Güncellemeler kontrol edilemedi:
Failed to load: ||| Yüklenemedi:
Install failed: ||| Kurulum başarısız:
Loaded from ||| Şuradan yüklendi:
Update failed: ||| Güncelleme başarısız:
Custom Runner 1 ||| Özel Runner 1
Custom Runner 2 ||| Özel Runner 2
Custom Runner 3 ||| Özel Runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Hazır dosya: "Son sürümü kur" ya da "Eski sürümü kur" leila.exe indirir. Hiçbir şey derlenmez.
Could not load the FoxHound releases: {0} ||| FoxHound sürümleri yüklenemedi: {0}
(experimental) ||| (deneysel)
(installed) ||| (kurulu)
No releases with a foxhound zip were found. ||| foxhound zip'i içeren hiçbir sürüm bulunamadı.
Choose a FoxHound release to download: ||| İndirmek için bir FoxHound sürümü seçin:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Son sürümü kur» en yeni kararlı FoxHound'u indirir. «Eski sürümü kur» deneysel olanlar dahil her sürümü seçmenizi sağlar.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| En yeni kararlı foxhound-windows-x64.zip'i indirir. Deneysel sürümler kullanılmaz.
Pick any FoxHound release, including experimental ones. ||| Deneysel olanlar dahil herhangi bir FoxHound sürümünü seçin.
Darner Save ||| Darner Kayıtları
VIctory Based Runners Save ||| VIctory tabanlı runner'ların kayıtları
Darner Mods ||| Darner Modları
VIctory Based Runners Mods ||| VIctory tabanlı runner'ların modları
Works with the Victory based runners. ||| Victory tabanlı runner'larla çalışır.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Henüz kayıt klasörü yok. Bir Victory tabanlı runner'ı bir kez çalıştırın; klasör otomatik oluşturulur.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulunur: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Klasör burada değiştirilemez.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Yoksa launcher oluşturur. Klasör burada değiştirilemez.
Recommended Runners for now ||| Şimdilik önerilen runner'lar
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| Otomatik mod kurucu
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Güncellemeleri kontrol et
Delete ||| Sil
Clear all mods ||| Tüm modları temizle
Darner Mods Folder ||| Darner mod klasörü
VIctory Based Runners Mods Folder ||| VIctory tabanlı runner'ların mod klasörü
Not installed for any runner. ||| Hiçbir runner'a kurulu değil.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Uyarı: buradaki modların sorumluluğu yazarlarına aittir. Bir modu kurmadan veya güncellemeden önce GitHub sayfasını kendiniz kontrol edin ve modu güvendiğinizden emin olun. Bu launcher modların güvenliğini kontrol etmez.
Working... ||| Çalışıyor...
Check manually added exe ||| Elle eklenen exe'yi kontrol et
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Kendiniz yerleştirdiğiniz bir darner.exe seçin. İndirilmiş sayılır; sürümü bilinmiyor olarak gösterilir.
Delete everything about darner ||| Darner ile ilgili her şeyi sil
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| darner.exe ve %LOCALAPPDATA% içindeki darner klasörünü siler (ayarlar, önbellek, NVIDIA dosyaları, kayıtlar).
Stop the game before deleting darner. ||| Darner'ı silmeden önce oyunu kapatın.
There is nothing to delete yet. Install the runner first. ||| Henüz silinecek bir şey yok. Önce runner'ı kurun.
Wait until darner has finished. ||| Darner işlemi bitene kadar bekleyin.
Choose the darner.exe you added yourself ||| Kendiniz eklediğiniz darner.exe'yi seçin
The file must be darner.exe. ||| Dosya darner.exe olmalı.
Checking darner.exe against all releases... ||| darner.exe tüm sürümlerle karşılaştırılıyor...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe ayarlandı. Not: bu klasörde game_scarlett_master.exe bulunamadı; darner oyunun klasöründe olmalı.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Açık
On + Boost ||| Açık + Boost
UPSCALE ||| ÖLÇEKLEME
SERIES X INPUT (sets the DLSS mode) ||| SERIES X GİRİŞİ (DLSS modunu belirler)
SERIES S INPUT (sets the DLSS mode) ||| SERIES S GİRİŞİ (DLSS modunu belirler)
SERIES X OUTPUT ||| SERIES X ÇIKIŞI
SERIES S OUTPUT ||| SERIES S ÇIKIŞI
Off (no DLSS) ||| Kapalı (DLSS yok)
Off (no DLSS): 1280x720 ||| Kapalı (DLSS yok): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (Series S'te desteklenmez)
Quality: 1280x720 ||| Kalite: 1280x720
Balanced: 1113x626 ||| Dengeli: 1113x626
Performance: 960x540 ||| Performans: 960x540
Ultra Performance: 640x360 ||| Ultra Performans: 640x360
1920x1080 (the game's) ||| 1920x1080 (oyunun kendisi)
2560x1440 (experimental) ||| 2560x1440 (deneysel)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (deneysel, 8 GB kartlar bellek yetersizliği yaşayabilir)
Needs DLSS on, or FSR 4 as the frame generation type. ||| DLSS açık olmalı veya kare üretim türü FSR 4 olmalı.
Get NVIDIA DLSS files ||| NVIDIA DLSS dosyalarını al
Get AMD FSR files ||| AMD FSR dosyalarını al
Open darner-settings.txt ||| darner-settings.txt dosyasını aç
Preloads the shaders once, for this start only, then launches the game. ||| Shader'ları yalnızca bu başlatma için bir kez önceden yükler, sonra oyunu açar.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| İndirmeler: her düğme, Darner komutunu (darner get-dlss veya darner get-fsr) çalıştıran bir pencere açar ve siz kapatana kadar açık kalır.
Pipeline / shared cache for Darner ||| Darner için pipeline / paylaşılan önbellek
Storage & Cache ||| Depolama ve önbellek
Auto Save ||| Otomatik kayıt
Re-Save ||| Yeniden kaydet
Darner Save folder ||| Darner kayıt klasörü
VIctory Based Runners Save folder ||| VIctory tabanlı runner'ların kayıt klasörü
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| GitHub deposusundaki kayıtlar klasöründen kayıtlar. Kur, seçilen kaydı Darner'a, VIctory tabanlı runner'lara veya ikisine birden yerleştirir.
Controls and display ||| Kontroller ve ekran
Performance (advanced) ||| Performans (gelişmiş)
FPS and stats position ||| FPS ve istatistik konumu
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Kare hızı satırı ve istatistik panelinin hangi köşede duracağı. Oyunun kendi göstergelerini (ör. can: sol üst, para ve mermi: sağ üst) kapatmayan bir köşe seçin.
Top left ||| Sol üst
Top right ||| Sağ üst
Bottom left ||| Sol alt
Bottom right ||| Sağ alt
Stats panel transparency ||| İstatistik paneli saydamlığı
How see-through the stats panel is. ||| İstatistik panelinin ne kadar saydam olduğu.
HDR (turn on Windows HDR first) ||| HDR (önce Windows HDR'yi açın)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Açık: oyun HDR'yi ekranınızın parlaklığına göre çizer. Kapalı: önceki gibi SDR.
Map key speed ||| Harita tuş hızı
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Tuşların harita ve menülerde analog çubuğu ne kadar ittiği; WASD seçimi daha yavaş hareket ettirir. 1 oyunun kendi tam hızıdır. Yürürken tuşlar değişmez.
0.5 (default) ||| 0.5 (varsayılan)
1 (full) ||| 1 (tam)
Skip intro videos ||| Giriş videolarını atla
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Açık: başlangıçtaki logo ve giriş videolarını atlar. Oyun içi videolar yine oynar.
Sharpen amount ||| Keskinleştirme miktarı
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Arayüz çizilmeden önce DLSS'in ürettiği görüntüyü keskinleştirir. Yüksek değer daha keskin demektir. Yalnızca DLSS açıkken.
Sharpener ||| Keskinleştirici
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS kenarları izler. CAS ince dokuyu da keskinleştirir. CAS yalnızca 8 bit renkli görüntüde çalışır; aksi halde NIS.
Texture LOD bias ||| Doku LOD sapması
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Oyunun sampler'larına eklenen bir doku detay seviyesi (LOD) sapması. OFF, oyunun kendi değeridir.
AUTO (DLSS) ||| OTOMATİK (DLSS)
AUTO SOFT ||| OTOMATİK YUMUŞAK
Card reads game memory ||| Kart oyun belleğini okusun
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Açık: kart, oyun belleğinin bölümlerini kopya yerine olduğu yerden okur. Daha az PC belleği kullanır. Daha yavaş olabilir veya her kartta çalışmayabilir. Kapalı: önceki gibi kopyalar.
Off (copies) ||| Kapalı (kopyalar)
Part ||| Kısmi
Part and buffers ||| Kısmi ve tamponlar
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| worldsmith.dll şuraya kurulsun:
Choose at least one runner. ||| En az bir runner seçin.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| UYARI: Bu uyarı listedeki TÜM modlar için geçerlidir. Modlar yazarlarının sorumluluğundadır. Kurmadan önce her modun GitHub sayfasını kendiniz kontrol edin ve moda güvendiğinizden emin olun.
1. Get ReVIctory ||| 1. ReVIctory'yi al
Launch ReVIctory ||| ReVIctory'yi başlat
Running... ||| Çalışıyor...
Choose a ReVIctory release to download: ||| İndirmek için bir ReVIctory sürümü seçin:
Install downloads victory.exe into your Game Folder (set in Settings). Launch ReVIctory starts it; Stop ends it. ||| Install, victory.exe'yi Ayarlar'daki Oyun Klasörü'ne indirir. Launch ReVIctory'yi başlatır; Stop durdurur.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Önce Ayarlar'da Oyun Klasörü'nü seçin. victory.exe oraya indirilir.
Delete victory.exe in folder ||| Klasördeki victory.exe'yi sil
Delete everything about ReVIctory ||| ReVIctory hakkında her şeyi sil
ASPECT RATIO (Series X 1440p picture) ||| EN BOY ORANI (Series X 1440p görüntü)
1.5. Get Community Fix ||| 1.5. Community Fix'i al
3. Game settings ||| 3. Oyun ayarları
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| larp.exe için topluluk yaması/fix'i, ama zorunlu değil. Runner'ı normal şekilde güncellediğinizde bu yamayı tekrar uygulamanız gerekir.
(Patch applied) ||| (Yama uygulandı)
(Not applied, but not required) ||| (Uygulanmadı, ama zorunlu değil)
Install V ||| Install V
Delete Community fix ||| Community fix'i sil
Change game folder ||| Oyun klasörünü değiştir
Change folder ||| Klasörü değiştir
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Oyun klasörünü seçin. Bu, Ayarlar'daki Oyun Klasörü'dür ve game-dir.txt bu yolla yeniden yazılır.
Choose the game folder ||| Oyun klasörünü seçin
Choose a fix release (newest first): ||| Bir fix sürümü seçin (en yeniden eskiye):
Choose a CNF release to download: ||| İndirmek için bir CNF sürümü seçin:
Download the normal runner first: 1. Get the runner. ||| Önce normal runner'ı indirin: 1. Get the runner.
Not applied yet. Click Install V. ||| Henüz uygulanmadı. Install V'ye tıklayın.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Normal larp.exe'yi geri koyar (larp-original.exe). Yalnızca fix uygulanmışken çalışır.
Pipeline / shared cache for CNF ||| CNF için pipeline / ortak önbellek
Mods for CNF may not work yet. This has not been tested. ||| CNF modları henüz çalışmayabilir. Test edilmedi.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Eksikse launcher oluşturur. Klasör burada değiştirilemez.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulunur: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Klasör burada değiştirilemez.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Henüz bulunamadı. data\TITLE_ID\saves klasörü oluşsun diye CNF'i bir kez açın, sonra Refresh'e basın.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Henüz bulunamadı. data\TITLE_ID klasörü oluşsun diye CNF'i bir kez açın, sonra bu sayfayı tekrar açın.
Play Series S ||| Series S ile oyna
Play Series X ||| Series X ile oyna
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Runner'ların GitHub adresleri burada. Sayfasını tarayıcıda açmak için bir runner'a tıklayın.
Which runner's saves do you want to bring back? ||| Hangi runner'ın kayıtlarını geri getirmek istiyorsunuz?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Henüz geri getirilecek bir saves.old yedeği yok. Yedek, ilk Install'a bastığınızda oluşturulur.
Re-Save brings back the saves from before Install for: {0}. The current saves folder is deleted. Continue? ||| Re-Save, {0} için Install öncesi kayıtları geri getirir. Mevcut kayıt klasörü silinir. Devam edilsin mi?
Re-Saved: {0}. ||| Geri getirildi: {0}.
Installed {0} into {1}. ||| {0}, {1} içine kuruldu.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Önce {0} bir kez açın; kayıt klasörü (data\<TITLE_ID>\saves) oluşsun. Oraya hiçbir şey kurulmadı.
Choose a save in the list first. ||| Önce listeden bir kayıt seçin.
Loading saves... ||| Kayıtlar yükleniyor...
No saves in the list yet. ||| Listede henüz kayıt yok.
Wait until CNF has finished. ||| CNF bitene kadar bekleyin.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Önce Ayarlar'dan Game Folder'ı belirleyin. game-dir.txt bununla yazılır.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install, larp.zip'i indirir, açar ve game-dir.txt'yi Game Folder'ınızla yazar. Play, series-s.cmd veya series-x.cmd'yi çalıştırır.
Downloads the newest larp.zip. ||| En yeni larp.zip'i indirir.
Install save ||| Kayıt kurulumu
(applied) ||| (uygulandı)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| victory.exe ve {0} klasörünün tamamı, ayarları, önbelleği ve kayıtlarıyla birlikte silinir. Devam edilsin mi?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| darner.exe ve {0} klasörünün tamamı; ayarları, önbelleği, NVIDIA dosyaları ve tüm Darner kayıtlarıyla birlikte silinir. Devam edilsin mi?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| ViceX-Darner (vicex.dll ve vicex klasörü) şuradan silinsin mi: {0}? Diğer modlara dokunulmaz.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| worldsmith.dll şuradan silinsin mi: {0}? Diğer modlara dokunulmaz.
Could not check for updates (offline?). ||| Güncellemeler kontrol edilemedi (çevrimdışı mı?).
Could not check the release page: {0} ||| Sürüm sayfası kontrol edilemedi: {0}
Could not delete everything about ReVIctory: {0} ||| ReVIctory ile ilgili her şey silinemedi: {0}
Could not delete everything about darner: {0} ||| darner ile ilgili her şey silinemedi: {0}
Could not delete everything: {0} ||| Her şey silinemedi: {0}
Could not delete victory.exe: {0} ||| victory.exe silinemedi: {0}
Could not install ViceX-Darner: {0} ||| ViceX-Darner kurulamadı: {0}
Could not install World Smith Trainer VI: {0} ||| World Smith Trainer VI kurulamadı: {0}
Could not load the CNF releases: {0} ||| CNF sürümleri yüklenemedi: {0}
Could not load the ReVIctory releases: {0} ||| ReVIctory sürümleri yüklenemedi: {0}
Could not load the fix releases: {0} ||| Fix sürümleri yüklenemedi: {0}
Could not load the other releases from the release page: {0} ||| Sayfadaki diğer sürümler yüklenemedi: {0}
Could not load the saves list: {0} ||| Kayıt listesi yüklenemedi: {0}
Could not make the saves.old backup: {0} ||| saves.old yedeği oluşturulamadı: {0}
Could not open the file: {0} ||| Dosya açılamadı: {0}
Could not read the CNF release page: {0} ||| CNF sürüm sayfası okunamadı: {0}
Could not read the ViceX-Darner release page: {0} ||| ViceX-Darner sürüm sayfası okunamadı: {0}
Could not read the World Smith Trainer VI release page: {0} ||| World Smith Trainer VI sürüm sayfası okunamadı: {0}
Could not read the fix releases: {0} ||| Fix sürümleri okunamadı: {0}
Could not start Foxhound.exe: {0} ||| Foxhound.exe başlatılamadı: {0}
Could not start darner.exe: {0} ||| darner.exe başlatılamadı: {0}
Re-Save failed: {0} ||| Re-Save başarısız: {0}
Failed to delete Darner cache: {0} ||| Darner önbelleği silinemedi: {0}
Failed to delete the CNF cache: {0} ||| CNF önbelleği silinemedi: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Değişiklikler hemen {0} dosyasına yazılır. Bazıları bir sonraki başlatmada etkili olur.
Not written: {0} ||| Yazılamadı: {0}
Install failed (is the game still running?): {0} ||| Kurulum başarısız (oyun hâlâ çalışıyor mu?): {0}
Delete failed (is the game still running?): {0} ||| Silme başarısız (oyun hâlâ çalışıyor mu?): {0}
Downloading larp.zip... ||| larp.zip indiriliyor...
Downloading victory.exe... ||| victory.exe indiriliyor...
Downloads the newest leila.exe into the folder you choose. ||| En yeni leila.exe'yi seçtiğiniz klasöre indirir.
Downloads the newest victory.exe. ||| En yeni victory.exe'yi indirir.
Deletes the victory.exe in the game folder. ||| Oyun klasöründeki victory.exe'yi siler.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| victory.exe'yi ve %LOCALAPPDATA% içindeki revictory klasörünü siler (ayarlar, önbellek, kayıtlar).
Install darner.exe first (Install last or Install old). ||| Önce darner.exe'yi kurun (Install last veya Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last, en yeni victory.exe'yi indirir. Install old ise istediğiniz sürümü seçmenizi sağlar.
No Windows fix was found in the releases. ||| Sürümlerde Windows fix'i bulunamadı.
No darner.exe is in that folder yet. Click Install to download it there. ||| Bu klasörde henüz darner.exe yok. Oraya indirmek için Install'a tıklayın.
No releases with a larp.zip were found. ||| larp.zip içeren sürüm bulunamadı.
No releases with a leila.exe were found. ||| leila.exe içeren sürüm bulunamadı.
No releases with a victory.exe were found. ||| victory.exe içeren sürüm bulunamadı.
Open Release ||| Sürümü aç
Open this build's test report on portwatch-vi.xyz ||| Bu derlemenin test raporunu portwatch-vi.xyz'de aç
Open this project's repository ||| Projenin deposunu aç
Opens portwatch-vi.xyz in your browser to report a test. ||| Bir testi bildirmek için portwatch-vi.xyz'i tarayıcıda açar.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Kendiniz yerleştirdiğiniz bir victory.exe seçin. İndirilmiş sayılır; hiçbir sürüm eşleşmezse sürümü bilinmiyor olarak gösterilir.
Pick an earlier release of leila.exe. ||| Daha önceki bir leila.exe sürümü seçin.
Pick any ReVIctory release. ||| Herhangi bir ReVIctory sürümü seçin.
Pick any release. ||| Herhangi bir sürüm seçin.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| darner.exe'nin bulunduğu klasörü seçin (oyunun exe'sinin olduğu klasör). Hiçbir şey indirilmez.
Stop the game before deleting ReVIctory. ||| ReVIctory'yi silmeden önce oyunu durdurun.
Stop the game before deleting victory.exe. ||| victory.exe'yi silmeden önce oyunu durdurun.
The file must be victory.exe. ||| Dosya victory.exe olmalı.
Wait until victory.exe has finished. ||| victory.exe bitene kadar bekleyin.
Choose the victory.exe you added yourself ||| Kendiniz eklediğiniz victory.exe'yi seçin
Checking victory.exe against all releases... ||| victory.exe tüm sürümlerle karşılaştırılıyor...
Choose a release of leila.exe to download: ||| İndirmek için bir leila.exe sürümü seçin:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| leila.exe için klasörü seçin (Leila, oyun klasörünü ilk açılışta ayarlar)
Closest effort to playable ||| Oynanabilire en yakın çaba
CNF Mods Folder ||| CNF mod klasörü
CNF Save folder ||| CNF kayıt klasörü
Install "{0}" into: ||| "{0}" şuraya kurulsun:
Top 10 of The race, from ||| The race için ilk 10, kaynak:
The options of the game's F10 menu. Each change is written to settings.ini. ||| Oyunun F10 menüsündeki seçenekler. Her değişiklik settings.ini'ye yazılır.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 performans panelini (kare hızı ve süre, bellek) gösterir; F10 ayarlar menüsünü: upscaler'ı (DLSS veya FSR) modu ve keskinliğiyle, kare üretimini (DLSS veya FSR ile) ve Reflex'i gösterir; bir sonraki başlatma için saklanır.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Yalnızca ilk açılışta: CNF gölgelendiricileri derler — onlarca dakika sürebilir (16 GB'lık bir kartta bildirilen yaklaşık 30–40 dk); yüklemeler yavaştır, kapatmayın. Derleme sonrası ekran gri/boşta kalırsa oyun penceresinde bir kez Enter'a basın.
FSR 4 (experimental) ||| FSR 4 (deneysel)
Frame rate ||| Kare hızı
Graphical fidelity ||| Grafik kalitesi
Memory use ||| Bellek kullanımı
GPU: N/A ||| GPU: Yok
Game executable (*.exe) ||| Oyun çalıştırılabilir dosyası (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} giriş boyutunda çizer ve çıktı boyutuna ölçekler.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} bu boyutta çizer ve 1080p'ye ölçekler.
by {0} ||| {0} tarafından
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt henüz yok. Darner'ı bir kez açın: oyun dosyayı oluşturur.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| git.gtahub.st'e bağlanılamadı. Site ağınızda engellenmiş olabilir ya da geçici olarak erişilemiyor olabilir. İnternet bağlantınızı kontrol edin (veya başka bir ağı deneyin) ve tekrar deneyin.
Check manually added CNF ||| Elle eklenen CNF'yi kontrol et
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Kendiniz yerleştirdiğiniz bir CNF-Larp klasörünü seçin. Güncellemeler, ortak önbellek ve kayıtlar bu klasörü kullanır.
Move CNF folder ||| CNF klasörünü taşı
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| En yeni worldsmith.dll dosyasını indirir.
Original CNF Mods Folder ||| Original CNF mod klasörü
Mods for Original CNF do not work yet. This has not been tested. ||| Original CNF için modlar henüz çalışmıyor. Test edilmedi.
Larpcity (Community) Mods Folder ||| Larpcity (Community) mod klasörü
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Community CNF-Larp klasörünün içindeki mod klasörü. Eksikse launcher oluşturur. Klasör burada değiştirilemez.
Larp-AMD Mods Folder ||| Larp-AMD mod klasörü
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Larp-AMD klasörünün içindeki mod klasörü. Eksikse launcher oluşturur. Klasör burada değiştirilemez.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| worldsmith.dll'i seçtiğiniz runner'lara yükler: Darner, VIctory Based Runners, Community CNF-Larp ve Larp-AMD. Original CNF dahil değildir.
Choose a World Smith Trainer VI version to download: ||| İndirmek için bir World Smith Trainer VI sürümü seçin:
Install an older World Smith Trainer VI ||| Eski bir World Smith Trainer VI sürümünü kur
Could not read the World Smith Trainer VI releases: {0} ||| World Smith Trainer VI sürümleri okunamadı: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| worldsmith.dll içeren World Smith Trainer VI sürümü bulunamadı.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Orijinal CNF kayıt klasörü
Larpcity (Community) save folder ||| Topluluk CNF-Larp kayıt klasörü
Larp-AMD save folder ||| Larp-AMD kayıt klasörü
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp-Community klasöründe otomatik bulunur: data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı onu sizin için bulur. Klasör buradan değiştirilemez.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp-AMD klasöründe otomatik bulunur: data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı onu sizin için bulur. Klasör buradan değiştirilemez.
Install downloads the zip release from github.com/iceboerg00/larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install, github.com/iceboerg00/larp-amd üzerinden zip sürümünü indirir, ardından aşağıdaki logda configure.cmd çalıştırır. Play, series-s.cmd veya series-x.cmd çalıştırır.
Original CNF ||| Orijinal CNF
original CNF build ||| orijinal CNF derlemesi
Community CNF-Larp ||| Topluluk CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| AMD Gpu için topluluk Larp'ı
Install downloads the nvidia-FULL or amd-FULL release from github.com/gamingwithhomie/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install, github.com/gamingwithhomie/larp üzerinden nvidia-FULL veya amd-FULL sürümünü indirir, ardından aşağıdaki logda configure.cmd çalıştırır. Play, series-s.cmd veya series-x.cmd çalıştırır.
Broken for now. It will be fixed later. ||| Şu an bozuk. İleride düzeltilecek.
Please continue from the log below. ||| Lütfen aşağıdaki logdan ilerleyiniz.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install, larp.zip'i indirir, açar ve ardından aşağıdaki logda configure.cmd'yi çalıştırır. Play, series-s.cmd veya series-x.cmd'yi çalıştırır.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Önce Ayarlar'dan Game Folder'ı belirleyin. configure.cmd bunu ilk soru olarak sorar.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Manuel olarak indirip sağ üstteki çark simgesinden CNF klasörünü seçerek ayarlayabilirsiniz.
(please extract the file from the zip) ||| (lütfen zipten dosyayı çıkarın)
Set default folder ||| Varsayılan klasörü ayarla
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| AppData içindeki standart CNF-Larp klasörünü yeniden kullan. Dosyalar taşınmaz.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Tüm CNF-Larp klasörünü başka bir yere taşıyın. Güncellemeler, ortak önbellek ve kayıtlar yeni yeri kullanır.
Choose the CNF-Larp folder ||| CNF-Larp klasörünü seçin
Choose where to move CNF-Larp ||| CNF-Larp'ın taşınacağı yeri seçin
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Bu klasör CNF-Larp'a benzemiyor. bin\larp.exe, series-s.cmd veya series-x.cmd içeren klasörü seçin.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| CNF-Larp klasörü yeni bir yere taşınacak. Taşıma, eski klasöre işaret eden sistem ayarlarını (örneğin kısayolları veya bağlantıları) bozabilir. Dikkatli şekilde devam edilsin mi?
CNF is not installed here, so there is nothing to move. ||| CNF burada kurulu değil, taşınacak bir şey yok.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| {0} içinde zaten CNF-Larp adlı bir klasör var. Başka bir yer seçin.
Could not move CNF-Larp: {0} ||| CNF-Larp taşınamadı: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp şuraya taşındı: {0}
Pick a place outside the CNF-Larp folder. ||| CNF-Larp klasörünün dışında bir yer seçin.
Preparing the move... ||| Taşıma hazırlanıyor...
Moving CNF-Larp: {0}% ({1} of {2}) ||| CNF-Larp taşınıyor: %{0} ({1} / {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp klasörü içinde otomatik bulunur: data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Klasör burada değiştirilemez.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| CNF-Larp klasörü içindeki mod klasörü. Eksikse launcher oluşturur. Klasör burada değiştirilemez.
""";
}
