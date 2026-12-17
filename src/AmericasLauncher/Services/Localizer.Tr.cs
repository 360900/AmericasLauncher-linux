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
Collapse menu ||| Menüyü daralt
Expand menu ||| Menüyü genişlet
General ||| Genel
Library ||| Kütüphane
More ||| Daha fazla
Show runner pages ||| Runner sayfalarını göster
Hide runner pages ||| Runner sayfalarını gizle
Latest ||| En yeni
Contributors ||| Katkıda bulunanlar
release ||| sürüm
releases ||| sürüm
Newer ||| Daha yeni
Older ||| Daha eski
change ||| değişiklik
changes ||| değişiklik
areas ||| alan
fix ||| düzeltme
fixes ||| düzeltme
Fix ||| Düzeltme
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
Ultrawide (native) ||| Ultra geniş (yerel)
Start maximized ||| Pencereyi büyütülmüş olarak başlat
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
Record run ||| Ölçümü kaydet
Frame count ||| Kare sayısı
Slowest {0} · FPS ||| En yavaş {0} · FPS
Measure performance ||| Performansı ölç
Use the same route and settings. FPS is based on PresentMon intervals. ||| Aynı rotayı ve ayarları kullanın. FPS, PresentMon aralıklarından hesaplanır.
Import CSV ||| CSV içe aktar
Copy report ||| Raporu kopyala
Export JSON ||| JSON dışa aktar
Clear results ||| Sonuçları temizle
Average FPS ||| Ortalama FPS
Duration (s) ||| Süre (sn)
Swap chains ||| Takas zincirleri
Start a game or import a PresentMon CSV. ||| Bir oyun başlatın veya PresentMon CSV dosyasını içe aktarın.
Run this PresentMon console? Capture starts after 5 seconds. ||| Bu PresentMon konsolu çalıştırılsın mı? Kayıt 5 saniye sonra başlar.
Reports include measurements only. ||| Raporlarda yalnızca ölçümler bulunur.
Capture failed. Check the game and PresentMon. ||| Kayıt başarısız. Oyunu ve PresentMon’u kontrol edin.
Choose a CSV for one process with MsBetweenPresents. ||| MsBetweenPresents içeren tek işlemli bir CSV seçin.
Report copied. ||| Rapor kopyalandı.
Copy or save log ||| Günlüğü kopyala veya kaydet
Copy log ||| Günlüğü kopyala
Save log ||| Günlüğü kaydet
Log copied. ||| Günlük kopyalandı.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Yaygın dosya yolları gizlendi. Paylaşmadan önce diğer kişisel bilgileri kaldırın.
Apply ||| Uygula
Vodka in Larp Based ||| Vodka, Larp Based içinde
Gimzzy in Larp Based ||| Gimzzy, Larp Based içinde
Not every runtime is required to run the game. You can download only the ones you need. ||| Oyunu çalıştırmak için tüm bileşenler gerekli değildir. Yalnızca ihtiyacınız olanları indirin.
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
New Custom Runner ||| Yeni Özel Runner
{0}: settings ||| {0}: ayarlar
Add runner ||| Runner ekle
Enter the GitHub URL of this Custom Runner first. ||| Önce bu Özel Runner'ın GitHub adresini girin.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Hızlı oyun kurulumu silinsin mi? Kurulu runner'lar ve ayarları korunur.
Start a new setup? It replaces the current one. ||| Yeni bir kurulum başlatılsın mı? Mevcut kurulumun yerini alır.
  by TrustNo1-Coder |||   TrustNo1-Coder tarafından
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
Overall progress · closest effort to playable ||| Genel ilerleme · oynanabilirliğe en yakın proje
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
Discord RPC: OFF ||| Discord RPC: KAPALI
Discord RPC: ON ||| Discord RPC: AÇIK
Show Build: OFF ||| Derlemeyi göster: KAPALI
Show Build: ON ||| Derlemeyi göster: AÇIK
Current version ||| Geçerli sürüm
Current version: v{0} ||| Geçerli sürüm: v{0}
Update Now ||| Şimdi güncelle
Game Folder ||| Oyun klasörü
Select Game Folder ||| Oyun klasörünü seç
Game Executable ||| Oyun exe'si
Select Game Exe ||| Oyun exe'sini seç
In Settings, select the folder containing your game files. ||| Ayarlardan oyun dosyalarını içeren klasörü seçin.
In Settings, select the game's .exe file inside the Game Folder. ||| Ayarlardan oyun klasöründeki oyuna ait .exe dosyasını seçin.
Use the folder containing this .exe as your new Game Folder? ||| Bu .exe dosyasının bulunduğu klasör yeni oyun klasörü olarak kullanılsın mı?
Open Settings ||| Ayarları aç
Custom Runners ||| Özel runner'lar
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Başlat listesinden eklediğiniz runner'lar. GitHub deposunun adresini sonunda .git olmadan girin. Örnek: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Adı ve adresi silinir. Kurulu dosyalar korunur.
GitHub repository URL ||| GitHub deposu adresi
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Örnek: https://github.com/Marvisak/VIctory (sonunda .git olmadan)
Progress and logs for {0} are on its page. ||| {0} için ilerleme ve günlükler kendi sayfasındadır.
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
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start varsayılan konumlardaki derlemeleri ve önbellekleri siler. Kayıtlar, modlar ve özel klasörler korunur.
Remove the builds and caches listed below? ||| Aşağıdaki derlemeler ve önbellekler silinsin mi?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Bu klasörlerdeki data, saves ve mods dışındaki dosyalar silinir. Dışa aktarılan kayıtlar, özel klasörler ve oyun dosyaları korunur.
Cool Start (Reset) ||| Cool Start (Sıfırla)
Review default builds and caches before deleting them ||| Varsayılan derlemeleri ve önbellekleri silmeden önce gözden geçir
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
Select the game exe (game_scarlett_master.exe) ||| Oyun exe'sini seçin (game_scarlett_master.exe)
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
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| Dosya seçici bulunamadı. zenity veya kdialog kurun ya da yolu kutuya yazıp Enter'a basın.
The game folder does not exist: {0} ||| Oyun klasörü yok: {0}
The game exe does not exist: {0} ||| Oyun exe dosyası yok: {0}
Local folder... ||| Yerel klasör...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| GitHub URL'si yerine yerel bir kaynak klasörü kullan: hiçbir şey indirilmez, güncellenmez veya denetlenmez.
Show Pre-launch Tips: ON ||| Oyun öncesi ipuçlarını göster: AÇIK
Show Pre-launch Tips: OFF ||| Oyun öncesi ipuçlarını göster: KAPALI
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| İpuçlarını oyun başlamadan önce gösterir. Bu pencereyi atlamak için kapatın; buradan istediğiniz zaman tekrar açabilirsiniz.
Don't show this again ||| Bunu bir daha gösterme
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
Frame gen paused in movies ||| Kare üretimi ara sahnelerde duraklatılır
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
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Açık: Yansımalar, gökyüzü yerine göstermeleri gereken şeyin yaklaşık bir karşılığını kullanır. Garip renkler çıkabilir: yansımalar yanlış görünüyorsa kapatın.
Fog cap ||| Sis sınırı
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Sis ve puslu havanın alabileceği en fazla ışık. Düşük değer, sisin çok parlamasını önler. Yok: Oyunun yaptığı gibi.
Ray tracing ||| Işın izleme
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Oyunun ışın izlemesi: Işık, gölgeler, yansımalar. En iyi görünür, ama daha yavaştır ve daha fazla kart belleği ister. Kapalı: Işık tahmini yerini alır.
Water light ||| Su ışığı
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Açık: Su kendi derinliğinin ışığını alır. Kapalı: Su daha koyu ve mavi olur, biraz daha hızlı.
Face relocation and heat haze ||| Yüz yeniden konumlandırma ve sıcak hava bulanıklığı
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Dışarıda bırakılır: Oyunun iki adımı atlanır: yüz yeniden konumlandırma ve sıcak hava bulanıklığı. Daha hızlı, ama bazı kartlarda görüntüyü bozuyorlardı. Çalıştır: Oyun ikisini de yapar.
Repainted textures ||| Yeniden boyanan dokular
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Oyunun haber vermeden yeniden çizdiği dokular bu sıklıkta kontrol edilir. Daha sık kontrol değişiklikleri daha erken gösterir ama zaman alır. Kapalı: Olağan kontroller.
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
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Açık: Kopyalanan veriyi okuyan işlemler beklemek yerine veriyi doğrudan ekran kartından alır. Bazı bilgisayarlarda daha hızlı.
Narrow GPU barriers ||| Dar GPU bariyerleri
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Açık: GPU işleri arasındaki beklemeler yalnızca kullanılanı kapsar, her şeyi değil. Daha hızlı olabilir. Bir test: Görüntü bozulursa kapatın.
Indirect batch ||| Dolaylı toplu iş
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Kartın hesapladığı oyun çizimleri toplu halde gönderilir. Yüksek aşamalar daha çok toplar: Daha hızlı. Görüntünün parçaları kayboluyorsa düşürün.
Card compares from (KB) ||| Kart karşılaştırmaları (KB'den itibaren)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Değişiklikler için CPU yerine kartta kontrol edilen en küçük oyun tamponu. 64, orada daha fazla kontrol yapar: Daha az CPU süresi, daha fazla kart belleği.
Constants heap in place ||| Sabitler yığını yerinde
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Açık: Oyunun küçük grafik yığını, kopyalar halinde değil, doğrudan kart belleğinde bulunur. Bir test: Görüntü bozulursa kapalıdır.
Thin lists ||| İnce listeler
Video memory limit ||| Video belleği sınırı
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Oyunun kullandığı video belleğini sınırlar ve diğer programlara yer bırakır. MB cinsinden bir sayı, en az 2048. Boş bırakılırsa Windows'un belirlediği bütçe kullanılır.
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
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Bağımsız çalışır. Kur, FoxHound zip dosyasını indirir ve açar; Oyunu başlat, kendi ayarlar penceresi olan Foxhound.exe'yi başlatır (ayarları için oyunda F1'e basın).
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
Install failed:  ||| Kurulum başarısız: 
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
Mods Installer ||| Mod kurucu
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
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install, victory.exe'yi Ayarlar'daki Oyun Klasörü'ne indirir. Oyunu başlat onu başlatır; Oyunu durdur durdurur.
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
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Başlatma seçenekleri açılamadı ({0}). Launcher yeniden başlatılana kadar değişiklikler kaydedilmeyecek.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Başlatma seçenekleri okunamadı ({0}). Launcher yeniden başlatılana kadar değişiklikler kaydedilmeyecek.
Launch options could not be read ({0}). The file was kept as {1}. ||| Başlatma seçenekleri okunamadı ({0}). Dosya {1} olarak saklandı.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Başlatma seçenekleri dosyası bozuktu; {0} olarak saklandı ve yeniden yazıldı.
Unknown error ||| Bilinmeyen hata
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Bellek
Tools ||| Araçlar
Keyboard ||| Klavye
Gamepad ||| Gamepad
DualSense (native) ||| DualSense (yerel)
Left out ||| Dışarıda bırakıldı
Run (slower, smears) ||| Çalıştır (daha yavaş, bulanıklık)
Every frame ||| Her kare
Every 4 frames ||| Her 4 karede bir
0% (off) ||| %0 (kapalı)
10% ||| %10
20% ||| %20
30% ||| %30
40% ||| %40
50% ||| %50
60% ||| %60
70% ||| %70
80% ||| %80
90% ||| %90
100% (max) ||| %100 (maks.)
1 (off) ||| 1 (kapalı)
0 (off) ||| 0 (kapalı)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| {0} konumuna kaydedildi. FoxHound bunları başlarken okur. Bu sayfada gösterilmeyen anahtarlar olduğu gibi kalır.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Henüz FoxHound ayarı yok. Foxhound.exe'yi bir kez çalıştırın ve oyun klasörünü seçin; sonra bu ayarlar burada görünür.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Mevcut kayıt, kayıtlar klasörünün yanındaki saves.old adlı yedek klasörde saklandı: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Bu yedek bundan sonra değişmez, kaç kez kurarsanız kurun. Mevcut kaydı geri getirmek için Re-Save'e basın.
VIctory Based Runners ||| VIctory tabanlı runner'lar
There is no victory.exe to delete yet. Install the runner first. ||| Henüz silinecek victory.exe yok. Önce runner'ı kurun.
{0} is not in the CNF folder. Install CNF again. ||| {0} CNF klasöründe değil. CNF'yi yeniden kurun.
Delete everything in the mods folder of {0}? ||| {0} mod klasöründeki her şey silinsin mi?
Some files could not be deleted: ||| Bazı dosyalar silinemedi:
Frame-rate cap ||| Kare hızı sınırı
Upscaler ||| Upscaler
Upscaler mode ||| Upscaler modu
Upscaler sharpening ||| Upscaler keskinliği
Frame generator ||| Kare üretici
Texture detail ||| Doku ayrıntısı
Render scale (title's) ||| Render ölçeği (oyunun)
Temporal anti-aliasing ||| Zamansal kenar yumuşatma
Motion blur ||| Hareket bulanıklığı
Motion blur limit ||| Hareket bulanıklığı sınırı
Motion blur scale ||| Hareket bulanıklığı ölçeği
Gamma ||| Gama
Sync interval ||| Senkron aralığı
Desired frame rate ||| İstenen kare hızı
Sun shadow quality ||| Güneş gölge kalitesi
Global illumination quality ||| Global aydınlatma kalitesi
Graphics quality preset ||| Grafik kalitesi hazır ayarı
Lighting quality ||| Aydınlatma kalitesi
Local shadow quality ||| Yerel gölge kalitesi
Mirror quality ||| Ayna kalitesi
Particle quality ||| Parçacık kalitesi
Reflection quality ||| Yansıma kalitesi
Subsurface scattering ||| Yüzey altı saçılımı
Tessellation ||| Tessellation
Texture quality ||| Doku kalitesi
Volumetrics quality ||| Hacimsel efekt kalitesi
Water quality ||| Su kalitesi
Asynchronous compute ||| Eşzamansız hesaplama
Light through thin surfaces ||| İnce yüzeylerden ışık geçişi
Ray-tracing structure quality ||| Işın izleme yapı kalitesi
Damage models ||| Hasar modelleri
Decal quality ||| Çıkartma kalitesi
Decoration texture shift ||| Süsleme doku kaydırması
Deep surface quality ||| Derin yüzey kalitesi
Sun screen-space shadows ||| Güneş ekran alanı gölgeleri
Fur display quality ||| Kürk gösterim kalitesi
Grass detail distance ||| Çimen ayrıntı mesafesi
Hair memory budget ||| Saç bellek bütçesi
Hair simulation quality ||| Saç simülasyon kalitesi
Object detail distance ||| Nesne ayrıntı mesafesi
Texture distance, all ||| Doku mesafesi, tümü
Texture distance, high mat ||| Doku mesafesi, yüksek malzeme
Texture distance, medium mat ||| Doku mesafesi, orta malzeme
Texture distance, low mat ||| Doku mesafesi, düşük malzeme
Texture distance, buildings ||| Doku mesafesi, binalar
Texture distance, objects ||| Doku mesafesi, nesneler
Texture distance, HD models ||| Doku mesafesi, HD modeller
Texture distance, lone HD ||| Doku mesafesi, tek HD
Texture distance, distant ||| Doku mesafesi, uzak
Texture distance, far 1 ||| Doku mesafesi, uzak 1
Texture distance, far 2 ||| Doku mesafesi, uzak 2
Texture distance, far 3 ||| Doku mesafesi, uzak 3
Texture distance, far 4 ||| Doku mesafesi, uzak 4
Small object cull size ||| Küçük nesne eleme boyutu
Texture upgrades a frame ||| Kare başına doku yükseltmesi
Texture streaming quality ||| Doku akış kalitesi
Lens flare resolution shift ||| Lens flare çözünürlük kaydırması
People texture limit ||| İnsan doku sınırı
People props texture limit ||| İnsan rekvizit doku sınırı
Parallax occlusion quality ||| Paralaks oklüzyon kalitesi
Ray-traced sun shadows ||| Işın izlemeli güneş gölgeleri
Ray-traced local shadows ||| Işın izlemeli yerel gölgeler
Ray-traced distant lights ||| Işın izlemeli uzak ışıklar
Ray-traced moving shadows ||| Işın izlemeli hareketli gölgeler
See-through shadow quality ||| Geçirgen yüzey gölge kalitesi
Tinted see-through shadows ||| Renkli geçirgen yüzey gölgeleri
Grass shadows ||| Çimen gölgeleri
Long shadows ||| Uzun gölgeler
Particle shadows ||| Parçacık gölgeleri
Soft shadows ||| Yumuşak gölgeler
Sharpening strength (adv.) ||| Keskinleştirme gücü (gelişmiş)
Screen-space samples ||| Ekran alanı örnekleri
Transfer queues ||| Aktarım kuyrukları
Tree quality ||| Ağaç kalitesi
Tree tessellation ||| Ağaç tessellation'ı
Imposter quality ||| Taklitçi kalitesi
Vehicle detail bias ||| Araç ayrıntı sapması
Vehicle texture limit ||| Araç doku sınırı
High-detail vehicles ||| Yüksek ayrıntılı araçlar
Volumetric lighting quality ||| Hacimsel aydınlatma kalitesi
Volumetric full resolution ||| Hacimsel efektler tam çözünürlükte
Water lighting quality ||| Su aydınlatma kalitesi
Water reflection width ||| Su yansıma genişliği
Water reflection height ||| Su yansıma yüksekliği
Water screen-space reflection ||| Su ekran alanı yansıması
Water simulation quality ||| Su simülasyon kalitesi
Water wave simulation ||| Su dalgası simülasyonu
Water tessellation ||| Su tessellation'ı
Weapon texture limit ||| Silah doku sınırı
Height-map shadow quality ||| Yükseklik haritası gölge kalitesi
Map multisampling ||| Harita çoklu örnekleme
Variable-rate shading ||| Değişken oranlı gölgelendirme
Time-of-day quality ||| Gün zamanı kalitesi
Texture level bias ||| Doku seviye sapması
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Oyunun render ettiği çıktı boyutu: penceresi, arka tamponları ve çıktıya göre boyutlandırılan hedefler (render boyutu bunun bir parçası). Bir sonraki başlatmada uygulanır (oyun penceresini ve arka tamponlarını başlangıçta bu boyutta bir kez oluşturur).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Oyunun hedeflediği saniyedeki kare sayısı: istediği kare aralığı ve oyun saatinin en küçük adımı. Hemen uygulanır.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Görüntüyü ölçekleyen: NVIDIA DLSS veya AMD FSR (destekleyen AMD kartlarda FSR 4, yoksa FSR 3.1); oyunun kendi ölçekleyicisi yerine, o da çıktı boyutunun üçte ikisinde render eder (kapalı). Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| DLSS veya FSR ölçeklerken render boyutu, her kenar çıktının bir parçası olarak: kalite 0,667, dengeli 0,58, performans 0,5, ultra performans 0,333; en yakın 16 piksel katına yuvarlanır. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Büyütülmüş görüntünün keskinliği: FSR ile FSR'nin, DLSS ile NVIDIA Image Scaling'in; oyunun kendi ölçekleyicisiyle hiçbiri. Oyunun kendi keskinliği bir ölçekleyiciyle asla çalışmaz. Hemen uygulanır.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Oyunun kareleri arasında üretilen kareler: her biri için bir, iki veya üç (2x–4x; FSR bir tane üretir). DLSS veya FSR ölçeklemesi gerekir. Hemen uygulanır.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Oyunun kareleri arasındaki kareleri üreten: NVIDIA DLSS kare üretimi veya AMD FSR'ninki. İkisi de her ölçekleyiciyle çalışır. Hemen uygulanır.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Sürücü, her karenin oyun tikini kartın o kareyi işleyebileceği en geç zamanda başlatır; böylece kumandadaki hareketler daha erken görünür. Boost özelliği ayrıca kartı en yüksek saat hızında tutar. NVIDIA kartları. Etkisi anında başlar.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Oyunun istediğinden bir veya iki seviye daha kaba akıtılan dokular, her mesafede: her bir seviye düşüş, karttaki en yakın dokuların belleğinin yaklaşık dörtte üçünü azaltır. Belleği dolan kartlar için (panelin VRAM satırı, F9). Hemen uygulanır.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Oyunun zamansal kenar yumuşatması: 0 kapatır, 0'ın üzerinde açar (1 oyunun varsayılanıdır). Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| En uzun bulanıklık, hareket bulanıklığının uzunluk sınırı (oyunun varsayılanı 16). Hemen uygulanır.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Hareket bulanıklığının gücü, uzunluğu üzerinde bir çarpan (oyunun varsayılanı 1). Hemen uygulanır.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| Ekran yenileme hızı bir kareyi belirler; kare hızını yalnızca kare sınırı 0 iken ayarlar. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Güneş gölgelerinin kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Global aydınlatmanın kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Oyunun grafik hazır ayar numarası; bunu okuyan bir şey bulunamadı. Hemen uygulanır.
Quality of the lighting. Takes effect at once. ||| Aydınlatmanın kalitesi. Hemen uygulanır.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Ayna yansımalarının kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of particles. Takes effect at once. ||| Parçacıkların kalitesi. Hemen uygulanır.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Yansımaların kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Yüzey altı saçılımının kalitesi (deri ve benzerleri). Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Tessellation level. Takes effect at once. ||| Tessellation seviyesi. Hemen uygulanır.
Texture quality; no reader of it was found. Takes effect at once. ||| Doku kalitesi; bunu okuyan bir şey bulunamadı. Hemen uygulanır.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Hacimsel efektlerin kalitesi (sis, ışık huzmeleri). Hemen uygulanır.
Quality of water. Takes effect at once. ||| Su kalitesi. Hemen uygulanır.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| İnce yüzeylerden (yapraklar, kumaş) geçen ışığın kalitesi. Hemen uygulanır.
Quality of the ray-tracing structures. Takes effect at once. ||| Işın izleme yapılarının kalitesi. Hemen uygulanır.
Damage models of vehicles and objects. Takes effect at once. ||| Araç ve nesnelerin hasar modelleri. Hemen uygulanır.
Quality of decals. Takes effect at once. ||| Çıkartmaların kalitesi. Hemen uygulanır.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Derin yüzeylerin kalitesi (kar, çamur, deforme olan kum). Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Güneşin ekran alanı gölgelerinin kalitesi. Hemen uygulanır.
Quality of fur. Takes effect at once. ||| Kürk kalitesi. Hemen uygulanır.
Distance scale of grass detail. Takes effect at once. ||| Çimen ayrıntısının mesafe ölçeği. Hemen uygulanır.
Memory budget of hair on the card. Takes effect at once. ||| Kart üzerindeki saç bellek bütçesi. Hemen uygulanır.
Quality of the hair simulation. Takes effect at once. ||| Saç simülasyonunun kalitesi. Hemen uygulanır.
Distance scale of object detail. Takes effect at once. ||| Nesne ayrıntısının mesafe ölçeği. Hemen uygulanır.
Size under which small objects are not drawn. Takes effect at once. ||| Küçük nesnelerin çizilmediği boyut. Hemen uygulanır.
Quality of texture streaming. Takes effect at once. ||| Doku akışının kalitesi. Hemen uygulanır.
Quality of parallax occlusion mapping. Takes effect at once. ||| Paralaks oklüzyon eşlemesinin kalitesi. Hemen uygulanır.
Ray-traced shadows of the sun. Takes effect at once. ||| Işın izlemeli güneş gölgeleri. Hemen uygulanır.
Ray-traced shadows of local lights. Takes effect at once. ||| Işın izlemeli yerel ışık gölgeleri. Hemen uygulanır.
Ray-traced shadows of distant lights. Takes effect at once. ||| Işın izlemeli uzak ışık gölgeleri. Hemen uygulanır.
Ray-traced shadows of moving objects. Takes effect at once. ||| Işın izlemeli hareketli nesne gölgeleri. Hemen uygulanır.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Geçirgen yüzeylerin gölgelerinin kalitesi. Hemen uygulanır.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Geçirgen yüzeylerin renkli gölgeleri. Hemen uygulanır.
Quality of grass shadows. Takes effect at once. ||| Çimen gölgelerinin kalitesi. Hemen uygulanır.
Long shadows. Takes effect at once. ||| Uzun gölgeler. Hemen uygulanır.
Shadows of particles. Takes effect at once. ||| Parçacık gölgeleri. Hemen uygulanır.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Yumuşak gölgeler. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Ekran alanı yansıma ve oklüzyonunun örnekleri. Hemen uygulanır.
Quality of trees. Takes effect at once. ||| Ağaçların kalitesi. Hemen uygulanır.
Tessellation of trees. Takes effect at once. ||| Ağaçların tessellation'ı. Hemen uygulanır.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Sahte nesnelerin kalitesi (uzaktaki nesnelerin düz yedekleri). Etkisi anında başlar.
Detail bias of vehicles. Takes effect at once. ||| Araçların ayrıntı sapması. Hemen uygulanır.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Hacimsel efektlerin aydınlatma kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Su aydınlatmasının kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Width of the water reflection. Takes effect at once. ||| Su yansımasının genişliği. Hemen uygulanır.
Height of the water reflection. Takes effect at once. ||| Su yansımasının yüksekliği. Hemen uygulanır.
Screen-space reflections on water. Takes effect at once. ||| Suda ekran alanı yansımaları. Hemen uygulanır.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Su simülasyonunun kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of the water surface wave simulation. Takes effect at once. ||| Su yüzeyi dalga simülasyonunun kalitesi. Hemen uygulanır.
Tessellation of water. Takes effect at once. ||| Su tessellation'ı. Hemen uygulanır.
Quality of the world height-map shadows. Takes effect at once. ||| Dünyanın yükseklik haritası gölgelerinin kalitesi. Hemen uygulanır.
Multisampling of the map. Takes effect at once. ||| Haritanın çoklu örneklemesi. Hemen uygulanır.
Variable-rate shading. Takes effect at once. ||| Değişken oranlı gölgelendirme. Hemen uygulanır.
Quality of the time-of-day effects. Takes effect at once. ||| Gün zamanı efektlerinin kalitesi. Hemen uygulanır.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Elle eklenen doku seviyesi sapması (0'ın altı daha keskin, üstü daha bulanık). Hemen uygulanır.
Screen effects ||| Ekran efektleri
Vignette ||| Vinyet
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Görüntünün kendi vinyeti. Kapalı kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Aim and speed vignette ||| Nişan ve hız vinyeti
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Nişan alırken veya hızlı hareket ederken daha koyu vinyet. Kapalı kaldırır; o anlarda pozlama ölçümü olduğu gibi kalır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Dark screen edges ||| Karanlık ekran kenarları
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Üst, alt ve yanlardaki karartma. Kapalı kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Screen overlay ||| Ekran kaplaması
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Görüntünün üzerindeki tam ekran doku. Kapalı kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Lens flare ||| Lens flare
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Lens flare. Kapalı kaldırır. 1.0.2.1 çalıştırılabilir dosyasını yamalar; başka sürümlere dokunulmaz. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Depth of field ||| Alan derinliği
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Odak noktasından daha yakın veya uzak olanların bulanıklığı. Kapalı kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Oyunun ray tracing'i: ışık, gölgeler, yansımalar. Kapalı: ışık tahmini devreye girer. Yazılım: oyunun kendi ray tracing'i, daha yavaş ve daha fazla kart belleği gerektirir. Donanım: ışınları kartın ray tracing çekirdeklerinde çalışır. Deneme.
Hardware ||| Donanım
Software ||| Yazılım
Installing {0}... ||| {0} kuruluyor...
{0} = {1} written to settings.ini. ||| {0} = {1} settings.ini dosyasına yazıldı.
Installed for: {0} ||| Şunun için kuruldu: {0}
Update available: {0} ||| Güncelleme var: {0}
Latest version: {0} ||| Son sürüm: {0}
Up to date ({0}). ||| Güncel ({0}).
Installed: {0}. Update available: {1}. ||| Kurulu: {0}. Güncelleme var: {1}.
Installed: {0} (up to date). ||| Kurulu: {0} (güncel).
Latest release: {0}. Click Install to download it. ||| Son sürüm: {0}. İndirmek için Kur'a tıklayın.
Input: {0} ||| Girdi: {0}
Output: {0} ||| Çıktı: {0}
■  Stop Game ||| ■  Oyunu durdur
Updated ||| Güncellendi
Updated: {0} ||| Güncellendi: {0}
1 level down ||| 1 seviye düşük
2 levels down ||| 2 seviye düşük
boost ||| boost
full ||| tam
ultra ||| ultra
{0}  (experimental) ||| {0}  (deneysel)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Temizlendi. GitHub adresi ayarlanana kadar bu özel runner'ın düğmeleri devre dışı.
Saved: {0} ||| Kaydedildi: {0}
This runner has no console selection. ||| Bu runner'da konsol seçimi yok.
the latest release has no darner.exe. ||| son sürümde darner.exe yok.
the latest release has no {0}. ||| son sürümde {0} yok.
the latest release has no {0}. Use the Releases page. ||| son sürümde {0} yok. Sürümler sayfasını kullanın.
Foxhound.exe was not found in the zip. ||| Foxhound.exe zip dosyasında bulunamadı.
Installed in {0} ||| {0} içine kuruldu
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| Kurulu sürüm bilinmiyor. Son sürüm: {0}. Almak için Kur'a tıklayın.
Add variable ||| Değişken ekle
No GitHub URL set yet. Set it in Custom Runners above. ||| Henüz GitHub adresi yok. Yukarıdaki Özel Runner'lardan ayarlayın.
Exe runs ||| Exe çalışıyor
First frame ||| İlk kare
Main menu ||| Ana menü
In the world ||| Dünyada
Playable ||| Oynanabilir
Complete ||| Tamamlandı
Groundwork ||| Temel çalışma
RT on ||| RT açık
RT off ||| RT kapalı
{n0} testers · {n1} with evidence ||| {n0} test eden · {n1} kanıtlı
All files ||| Tüm dosyalar
1080p class: Series S (lightest) ||| 1080p sınıfı: Series S (en hafif)
1440p: Series X (tested) ||| 1440p: Series X (test edildi)
4K: Series X profile ||| 4K: Series X profili
Fullscreen (borderless) ||| Tam ekran (kenarlıksız)
Borderless window ||| Kenarlıksız pencere
Window with a title bar ||| Başlık çubuklu pencere
30 fps (the title's own) ||| 30 fps (oyunun kendi değeri)
60 fps (experimental) ||| 60 fps (deneysel)
Detail on demand ||| İsteğe bağlı ayrıntı
All detail loaded ||| Tüm ayrıntılar yüklendi
Normal ||| Normal
Above normal ||| Normalin üstü
Profile 1 ||| Profil 1
Profile 2 ||| Profil 2
Profile 3 ||| Profil 3
Profile 4 ||| Profil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| Oyunun kendi render boyutu, çıkış boyutunun bir parçası olarak; DLSS veya FSR ölçeklerken onun boyutu kullanılır. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Yerel ışık gölgelerinin kalitesi. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Oyunun eşzamansız hesaplama kuyruğunda iş yapmasına izin verir. Hemen uygulanır.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Süsleme dokularının çözünürlüğü, ikinin kuvvetiyle aşağı kaydırma olarak. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Texture detail distance scale, all textures. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, tüm dokular. Hemen uygulanır.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, yüksek ayrıntılı malzemeler. Hemen uygulanır.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, orta ayrıntılı malzemeler. Hemen uygulanır.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, düşük ayrıntılı malzemeler. Hemen uygulanır.
Texture detail distance scale, buildings. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, binalar. Hemen uygulanır.
Texture detail distance scale, objects. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, nesneler. Hemen uygulanır.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, yüksek ayrıntılı modeller. Hemen uygulanır.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, üst öğesi olmayan yüksek ayrıntılı modeller. Hemen uygulanır.
Texture detail distance scale, distant models. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, uzak modeller. Hemen uygulanır.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, uzak modeller, seviye 1. Hemen uygulanır.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, uzak modeller, seviye 2. Hemen uygulanır.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, uzak modeller, seviye 3. Hemen uygulanır.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Doku ayrıntısının mesafe ölçeği, uzak modeller, seviye 4. Hemen uygulanır.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Akışçının bir karede en fazla yaptığı doku ayrıntısı yükseltmeleri. Hemen uygulanır.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Lens flare çözünürlüğü, ekranın ikinin kuvvetiyle bölünmesi olarak. Hemen uygulanır.
Highest texture quality of people. Takes effect at once. ||| İnsanların en yüksek doku kalitesi. Hemen uygulanır.
Highest texture quality of people's props. Takes effect at once. ||| İnsan rekvizitlerinin en yüksek doku kalitesi. Hemen uygulanır.
Lets the title use its transfer queues. Takes effect at once. ||| Oyunun kendi aktarım kuyruklarını kullanmasına izin verir. Hemen uygulanır.
Highest texture quality of vehicles. Takes effect at once. ||| Araçların en yüksek doku kalitesi. Hemen uygulanır.
Vehicles in high detail at once. Takes effect at once. ||| Aynı anda yüksek ayrıntılı araçlar. Hemen uygulanır.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Hacimsel efektlerin sınırsız çözünürlükte ray marching'i. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
Highest texture quality of weapons. Takes effect at once. ||| Silahların en yüksek doku kalitesi. Hemen uygulanır.
  by ReTerryDavis ||| ReTerryDavis tarafından
  by readmet3xt-lab ||| readmet3xt-lab tarafından
  by recklessfish ||| recklessfish tarafından
Top 10 of The race, from  ||| The race ilk 10, kaynak:
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Oyunun hareket bulanıklığı. Hemen uygulanır: oyun render kaynaklarını yeniden oluşturur.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Görüntünün gama değeri; oyunun varsayılan 15 değerinde 2,4 (gamma x 0,0533 + 1,6). Hemen uygulanır.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Oyunun kare sınırına ek olarak tuttuğu kare hızı değeri (oyun içinde kullanıldığı bir yer tespit edilemedi). Hemen uygulanır.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Gelişmiş bölümdeki ikinci keskinleştirme gücü; bunu okuyan bir şey bulunamadı. Hemen uygulanır.
Installed in {0} (release {1}) ||| {0} konumuna kuruldu (sürüm {1})
Only Install "Update" if you have a full build! ||| "Update" paketini yalnızca tam bir sürümünüz varsa kurun!
Export/Import Save ||| Kaydı dışa/içe aktar
Export Save ||| Kaydı dışa aktar
Import Save ||| Kaydı içe aktar
Choose the runner whose save you want to export. ||| Dışa aktarmak istediğiniz runner'ı seçin.
No installed runner has a saves folder yet. ||| Henüz kayıt klasörü olan kurulu bir runner yok.
Exported {0}. ||| {0} dışa aktarıldı.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Kayıt klasörünün alt klasörünü ya da üst klasörünü seçmeyin. Doğrudan kayıt klasörünü seçmelisiniz.
Name this save ||| Bu kaydı adlandır
Give the save a name: ||| Kayda bir ad verin:
A save with this name already exists. ||| Bu adla bir kayıt zaten var.
Imported {0}. ||| {0} içe aktarıldı.
Export failed: {0} ||| Dışa aktarma başarısız: {0}
Import failed: {0} ||| İçe aktarma başarısız: {0}
The folder must be named "saves". Choose the saves folder itself. ||| Klasörün adı "saves" olmalı. Kayıt klasörünün kendisini seçin.
The name contains characters that are not allowed in a file name. ||| Ad, dosya adında kullanılamayan karakterler içeriyor.
Choose folder ||| Klasör seç
MFG Unlocker for Nvidia ||| Nvidia için MFG Unlocker
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Nvidia kartlar için Multi Frame Generation kilidini açar. AMD kartlarda ÇALIŞMAZ!
Install MFG Unlocker into: ||| MFG Unlocker şuraya kurulsun:
Could not read the MFG Unlocker release page: {0} ||| MFG Unlocker sürüm sayfası okunamadı: {0}
The newest release has no MFGUnlocker zip. ||| En yeni sürümde MFGUnlocker zip dosyası yok.
Could not read the MFG Unlocker releases: {0} ||| MFG Unlocker sürümleri okunamadı: {0}
No MFG Unlocker release with a zip was found. ||| Zip dosyası olan bir MFG Unlocker sürümü bulunamadı.
Choose an MFG Unlocker version to download: ||| İndirmek için bir MFG Unlocker sürümü seçin:
Install an older MFG Unlocker ||| Eski bir MFG Unlocker sürümü kur
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| MFGUnlocker.dll şuradan silinsin mi: {0}? Diğer modlara dokunulmaz.
Could not install MFG Unlocker: {0} ||| MFG Unlocker kurulamadı: {0}
The zip has no MFGUnlocker.dll. ||| Zip dosyasında MFGUnlocker.dll yok.
(newest) ||| (en yeni)
Select Version (+ Pre-Release) ||| Derleme seç (tümü)
Stable Last ||| Son kararlı
Controller Navigation: ON ||| Kumanda ile gezinme: AÇIK
Controller Navigation: OFF ||| Kumanda ile gezinme: KAPALI
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Launcher'da Xbox (XInput) kumandasıyla gezin: yön tuşları veya sol analog ile hareket, A ile seç, B ile geri dön, LB/RB ile sayfa değiştir. Bir oyun çalışırken duraklatılır. PlayStation kumandaları Steam Input veya DS4Windows ile çalışır.
Delete the selected local save. GitHub saves cannot be deleted. ||| Seçili yerel kaydı siler. GitHub kayıtları silinemez.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Yalnızca yerel kayıtlar silinebilir. GitHub kayıtları etkilenmez.
Delete this local save? This cannot be undone. ||| Bu yerel kayıt silinsin mi? Bu işlem geri alınamaz.
Could not delete the save: {0} ||| Kayıt silinemedi: {0}
Deleted {0}. ||| {0} silindi.
Quit ||| Çıkış
Quit Americas Launcher? ||| Americas Launcher kapatılsın mı?
Game ||| Oyun
Runners & Storage ||| Runner'lar ve Depolama
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| folders.txt dosyasını kontrol edin ve Darner’da bekleyen klasör taşıma işlemini tamamlayın. Ardından sayfayı yenileyin.
Check the Vodka data folder in Launch Options before managing saves. ||| Kayıtları yönetmeden önce başlatma seçeneklerindeki Vodka veri klasörünü kontrol edin.
Limit startup update checks to once every 10 hours ||| Başlangıçta güncellemeleri en fazla 10 saatte bir denetle
Uninstall Darner… ||| Darner’ı kaldır…
Uninstall ReVIctory… ||| ReVIctory’yi kaldır…
Saves, data and mods are kept by default. ||| Kayıtlar, veriler ve modlar varsayılan olarak korunur.
Delete only {0}? Other files are kept. ||| Yalnızca {0} silinsin mi? Diğer dosyalar korunur.
Remove {0} and its local files? The game folder is kept. ||| {0} ve yerel dosyaları kaldırılsın mı? Oyun klasörü korunur.
Clear this box to also delete saves, data and mods. ||| Kayıtları, verileri ve modları da silmek için bu kutunun işaretini kaldırın.
Keep saves, data and mods ||| Kayıtları, verileri ve modları koru
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Yalnızca bin\larp.exe kaldırılsın mı? Bu özel klasördeki diğer dosyalar korunur.
Launcher updates ||| Başlatıcı güncellemeleri
Yes ||| Evet
No ||| Hayır
Folders ||| Klasörler
soon ||| yakında
Update Available ||| Güncelleme mevcut
Launcher Language ||| Launcher dili
Show Runners Name: ON ||| Runner adını göster: AÇIK
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Bir oyun çalışırken Discord'da runner adını gösterir. Yalnızca GTA VI göstermek için kapatın.
Pipeline / shared cache for CNF ||| CNF için pipeline / ortak önbellek
Pipeline / shared cache for Original CNF ||| Original CNF için pipeline / ortak önbellek
Pipeline / shared cache for Larpcity ||| Larpcity için pipeline / ortak önbellek
Pipeline / shared cache for Larp-AMD ||| Larp-AMD için pipeline / ortak önbellek
Show your Americas Launcher status on Discord while the launcher is open. ||| Launcher açıkken Americas Launcher durumunu Discord'da göster.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Oyun çalışırken etkin derleme adını Discord'da göster. Yalnızca GTA VI göstermek için kapatın.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Windows Güvenliği, Original CNF için uyarı verirse dosyanın engelini kaldırmayın. İndirme kaynağını kontrol edin ve çalıştırmadan önce geliştiricilerden uyarıyı incelemelerini isteyin.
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
Restore the original saves for {0}? ||| {0} için ilk kayıtlar geri yüklensin mi?
The oldest backup is from {0}. ||| En eski yedek {0} tarihinde oluşturuldu.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Mevcut kayıtlar saves.replaced klasörüne taşınacak ve varsa oradaki önceki kopyanın yerini alacak.
Re-Saved: {0}. ||| Geri getirildi: {0}.
Installed {0} into {1}. ||| {0}, {1} içine kuruldu.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Önce {0} bir kez açın; kayıt klasörü (data\<TITLE_ID>\saves) oluşsun. Oraya hiçbir şey kurulmadı.
Choose a save in the list first. ||| Önce listeden bir kayıt seçin.
Loading saves... ||| Kayıtlar yükleniyor...
No saves in the list yet. ||| Listede henüz kayıt yok.
Wait until CNF has finished. ||| CNF bitene kadar bekleyin.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Öncelikle Ayarlar'dan Oyun Klasörünü belirleyin. game-dir.txt dosyası bu bilgiyle birlikte yazılır.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install, larp.zip'i indirir, açar ve game-dir.txt'yi Game Folder'ınızla yazar. Play, series-s.cmd veya series-x.cmd'yi çalıştırır.
Downloads the newest larp.zip. ||| En yeni larp.zip'i indirir.
Different build ||| Farklı derleme
Installed build: {0}. Use Install to switch to {1}. ||| Yüklü derleme: {0}. {1} sürümüne geçmek için Yükle’ye tıklayın.
Install save ||| Kayıt kurulumu
(applied) ||| (uygulandı)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Bu işlem, victory.exe dosyasını ve {0} klasörünün tamamını (ayarları, önbelleği ve kaydedilmiş verileri dahil) silecektir. Devam etmek istiyor musunuz?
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
Closest effort to playable ||| Oynanabilirliğe en yakın proje
CNF Mods Folder ||| CNF mod klasörü
CNF Save folder ||| CNF kayıt klasörü
Install "{0}" into: ||| "{0}" şuraya kurulsun:
Top 10 of The race, from ||| The race için ilk 10, kaynak:
The options of the game's F10 menu. Each change is written to settings.ini. ||| Oyunun F10 menüsündeki seçenekler. Her değişiklik settings.ini'ye yazılır.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 performans panelini (kare hızı ve süre, bellek) gösterir; F10 ayarlar menüsünü: upscaler'ı (DLSS veya FSR) modu ve keskinliğiyle, kare üretimini (DLSS veya FSR ile) ve Reflex'i gösterir; bir sonraki başlatma için saklanır.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Yalnızca ilk başlatmada: CNF, gölgelendiricileri derler — bu işlem onlarca dakika sürebilir (16 GB’lık bir kartta yaklaşık 30–40 dakika sürdüğü bildirilmiştir); yükleme işlemi yavaştır, programı kapatmayın. Derleme işleminden sonra ekran gri/boşta kalırsa, oyun penceresinde bir kez Enter tuşuna basın.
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
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| worldsmith.dll'i seçtiğiniz runner'lara yükler: Darner, VIctory Based Runners, Vodka, Community CNF-Larp ve Larp-AMD. Original CNF dahil değildir.
Choose a World Smith Trainer VI version to download: ||| İndirmek için bir World Smith Trainer VI sürümü seçin:
Install an older World Smith Trainer VI ||| Eski bir World Smith Trainer VI sürümünü kur
Could not read the World Smith Trainer VI releases: {0} ||| World Smith Trainer VI sürümleri okunamadı: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| worldsmith.dll içeren World Smith Trainer VI sürümü bulunamadı.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Orijinal CNF kayıt klasörü
Larpcity (Community) save folder ||| Topluluk CNF-Larp kayıt klasörü
Phone photos ||| Telefon fotoğrafları
Export PNG ||| PNG olarak aktar
No phone photos found. Choose the game's storage folder. ||| Fotoğraf bulunamadı. Oyunun storage klasörünü seçin.
Cannot read this folder. Choose the game's storage folder. ||| Klasör okunamıyor. Oyunun storage klasörünü seçin.
Cannot read this photo. Try another file or refresh. ||| Fotoğraf okunamıyor. Başka bir dosya deneyin veya listeyi yenileyin.
Could not export. Choose a new PNG file name. ||| Dışa aktarılamadı. Yeni bir PNG dosya adı seçin.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Oyun ikinci saves klasöründeki dosyaları görmeyebilir. Değişiklik yapmadan önce iki klasörü de yedekleyin.
Gimzzy save folder ||| Gimzzy kayıt klasörü
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Henüz bulunamadı. data\TITLE_ID\saves klasörü oluşsun diye Gimzzy'i bir kez açın, sonra Refresh'e basın.
Achievements ||| Başarımlar
Only IDs and progress recorded on this PC are available. ||| Yalnızca bu bilgisayara kaydedilen kimlikler ve ilerleme bilgileri gösterilir.
Recorded {0} · Completed {1} ||| Kaydedilen {0} · Tamamlanan {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Henüz yerel ilerleme yok. LarpCity v1.3.1 ve önceki sürümler başarımları kaydetmez.
Some records could not be read. Check the data folder and refresh. ||| Bazı kayıtlar okunamadı. Veri klasörünü kontrol edin ve listeyi yenileyin.
Choose data folder ||| Veri klasörünü seç
Larp-AMD save folder ||| Larp-AMD kayıt klasörü
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp-Community klasöründe otomatik bulunur: data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı onu sizin için bulur. Klasör buradan değiştirilemez.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp-AMD klasöründe otomatik bulunur: data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı onu sizin için bulur. Klasör buradan değiştirilemez.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install, git.gtahub.st/github/iceboerg00--larp-amd üzerinden zip sürümünü indirir, ardından aşağıdaki logda configure.cmd çalıştırır. Play, series-s.cmd veya series-x.cmd çalıştırır.
Original CNF ||| Orijinal CNF
original CNF build ||| orijinal CNF derlemesi
Community CNF-Larp ||| Topluluk CNF-Larp
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| AMD Gpu için topluluk Larp'ı
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install, github.com/larpcity/larp üzerinden nvidia-FULL veya amd-FULL sürümünü indirir, ardından aşağıdaki logda configure.cmd çalıştırır. Play, series-s.cmd veya series-x.cmd çalıştırır.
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
  by ReTerryDavis |||   ReTerryDavis tarafından
  by TrustNo1-Coder |||   TrustNo1-Coder tarafından
  by readmet3xt-lab |||   readmet3xt-lab tarafından
  by recklessfish |||   recklessfish tarafından
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Yerel klasör ekle
CNF-Larp was copied to  ||| CNF-Larp şuraya kopyalandı: 
Change Console ||| Konsolu Değiştir
Choose the Game Folder and the Game Executable in Settings first. ||| Önce Ayarlar'dan Oyun Klasörünü ve Oyun Çalıştırılabilirini seçin.
Cool Start failed:  ||| Cool Start başarısız oldu: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start, yüklü tüm runner'ları (Victory / XCL), pipeline/shader önbelleğini siler ve Americas Launcher yerel dosyalarını sıfırlar.\n\nSıfırdan başlamak istediğinizden emin misiniz?
Could not check the release page:  ||| Sürüm sayfası kontrol edilemedi: 
Could not delete darner.exe:  ||| darner.exe silinemedi: 
Could not delete everything about ReVIctory:  ||| ReVIctory ile ilgili her şey silinemedi: 
Could not delete everything about darner:  ||| darner ile ilgili her şey silinemedi: 
Could not delete everything:  ||| Her şey silinemedi: 
Could not delete victory.exe:  ||| victory.exe silinemedi: 
Could not install World Smith Trainer VI:  ||| World Smith Trainer VI yüklenemedi: 
Could not load the other releases from the release page:  ||| Sürüm sayfasındaki diğer sürümler yüklenemedi: 
Could not make the saves.old backup:  ||| saves.old yedeği oluşturulamadı: 
Could not move CNF-Larp:  ||| CNF-Larp taşınamadı: 
Could not move everything:  ||| Her şey taşınamadı: 
Could not move the file:  ||| Dosya taşınamadı: 
Could not open browser:  ||| Tarayıcı açılamadı: 
Could not open the file:  ||| Dosya açılamadı: 
Could not open the folder:  ||| Klasör açılamadı: 
Could not read the World Smith Trainer VI release page:  ||| World Smith Trainer VI sürüm sayfası okunamadı: 
Could not read the World Smith Trainer VI releases:  ||| World Smith Trainer VI sürümleri okunamadı: 
Could not rename the folder to CNF-Larp:  ||| Klasör CNF-Larp olarak yeniden adlandırılamadı: 
Could not start darner.exe:  ||| darner.exe başlatılamadı: 
Data is fetched live from  ||| Veriler canlı olarak şuradan alınır: 
Delete everything in the mods folder of  ||| Şunun mods klasöründeki her şeyi sil: 
Delete worldsmith.dll from:  ||| worldsmith.dll dosyasını şuradan sil: 
Export a save from this PC into a local zip, or import one back. ||| Bu PC'deki bir kaydı yerel bir zip'e aktarın veya geri içe aktarın.
Export/Import ▾ ||| Dışa/İçe Aktar ▾
Failed to delete Darner cache:  ||| Darner önbelleği silinemedi: 
Failed to delete pipeline cache:  ||| Pipeline önbelleği silinemedi: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp klasöründe otomatik bulundu: data\&lt;TITLE_ID&gt;\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Bu klasör burada değiştirilemez.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp-AMD klasöründe otomatik bulundu: data\&lt;TITLE_ID&gt;\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Bu klasör burada değiştirilemez.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| CNF-Larp-Community klasöründe otomatik bulundu: data\&lt;TITLE_ID&gt;\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Bu klasör burada değiştirilemez.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Bu klasör burada değiştirilemez.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Bu klasör burada değiştirilemez.
Install failed:  ||| Kurulum başarısız oldu: 
Launch Options ||| Başlatma Seçenekleri
Move folder ||| Klasörü taşı
Shared saves ||| Paylaşılan kayıtlar
Share progress across runners and keep each runner’s original saves. ||| İlerlemeyi çalıştırıcılar arasında paylaşın ve her çalıştırıcının özgün kayıtlarını koruyun.
Sharing with {0} ||| Paylaşılan çalıştırıcılar {0}
Shared progress is kept. Turn on to resume or change runners. ||| Paylaşılan ilerleme korunuyor. Devam etmek veya çalıştırıcıları değiştirmek için paylaşımı açın.
Shared save folder ||| Paylaşılan kayıt klasörü
View saves ||| Kayıtları göster
Choose runners ||| Çalıştırıcıları seçin
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Aynı oyun için en az iki çalıştırıcı seçin. Başlangıç çalıştırıcısındaki tüm kayıtlar kopyalanacak.
Use compatible save versions. The launcher does not merge or convert saves. ||| Uyumlu kayıt sürümleri kullanın. Başlatıcı kayıtları birleştirmez veya dönüştürmez.
Start here ||| Buradan başla
Turn on ||| Aç
Resume shared saves ||| Paylaşılan kayıtlardan devam et
Choose at least two runners. Progress made while sharing was off stays separate. ||| En az iki çalıştırıcı seçin. Paylaşım kapalıyken kaydedilen ilerleme ayrı tutulur.
Resume ||| Devam et
No readable saves ||| Okunabilir kayıt yok
Different game title. ||| Farklı oyun.
Start two runners for the same game and save in at least one of them. ||| Aynı oyun için iki çalıştırıcıyı başlatın ve en az birinde oyunu kaydedin.
Last saved by {0} ||| Son kaydı yapan çalıştırıcı {0}
Unknown runner ||| Bilinmeyen çalıştırıcı
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Her çalıştırıcının özgün kayıtları geri yüklensin mi? Paylaşılan ilerleme bu klasörde kalacak.
Could not read shared saves. Check the folder and refresh. ||| Paylaşılan kayıtlar okunamadı. Klasörü kontrol edip yenileyin.
Finish the interrupted move or restore before playing. ||| Oynamadan önce yarıda kalan taşıma veya geri yükleme işlemini tamamlayın.
Turn off sharing to finish restoring the original saves. ||| Özgün kayıtları geri yüklemeyi tamamlamak için paylaşımı kapatın.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows, {0} için kayıt klasörünü değiştiremedi. Kayıt klasörlerini veya alt klasörlerini kullanan Dosya Gezgini sekmelerini ve uygulamaları kapatıp tekrar deneyin.
Close the game and wait for save or folder operations to finish first. ||| Önce oyunu kapatın ve kayıt ya da klasör işlemlerinin bitmesini bekleyin.
The selected runner folder or its shared link changed. ||| Seçilen çalıştırıcının klasörü veya paylaşılan kayıtlara bağlantısı değişti.
A saved original already exists. ||| Özgün kayıtların bir kopyası zaten var.
Shared save backups ||| Paylaşılan kayıt yedekleri
Move back to the default folder ||| Varsayılan klasöre geri taşı
Move shared saves to this folder? ||| Paylaşılan kayıtlar bu klasöre taşınsın mı?
Private saves and backup history will stay where they are. ||| Özel kayıtlar ve yedekleme geçmişi mevcut konumlarında kalır.
Restore the shared backup from {0}? ||| {0} tarihli paylaşılan yedek geri yüklensin mi?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| Tüm katılımcı çalıştırıcıların paylaşılan ilerlemesi değiştirilecek. Başlatıcı önce bir yedeği doğrulayacak. Özel kayıtlar değişmeyecek.
Shared saves and the best independent save each get {0} backup slots. ||| Paylaşılan kayıtlar ve en iyi bağımsız kayıt için ayrı ayrı {0} yedekleme yuvası bulunur.
New ||| Yeni
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Henüz bulunamadı. data\\TITLE_ID\\saves klasörü oluşsun diye CNF'yi bir kez başlatın, ardından Yenile'ye basın.
Open this runner's GitHub page in your browser. ||| Bu runner'ın GitHub sayfasını tarayıcınızda açın.
Please select the required information from the log. ||| Lütfen günlükten gerekli bilgileri seçin.
Re-Save brings back the saves from before Install for:  ||| Re-Save, şunun için Kurulumdan önceki kayıtları geri getirir: 
Re-Save failed:  ||| Re-Save başarısız oldu: 
Setup completed. ||| Kurulum tamamlandı.
Some files could not be deleted:\n ||| Bazı dosyalar silinemedi:\n
Start  ||| Başlat 
Streamline folder (bin\\x64) ||| Streamline klasörü (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| Burada seçtiğiniz konsol sürümü kaydedilecek ve sonraki başlatmalar seçilen konsolu doğrudan açacak. Bu seçeneği daha sonra Quick Play'in sağ üstündeki ayarlardan değiştirebilirsiniz.
The folder must be named \ ||| Klasör şu adla olmalı: \
This deletes darner.exe and the whole folder  ||| Bu, darner.exe dosyasını ve tüm klasörü siler: 
This deletes victory.exe and the whole folder  ||| Bu, victory.exe dosyasını ve tüm klasörü siler: 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Bu klasör CNF-Larp gibi görünmüyor. bin\\larp.exe, series-s.cmd veya series-x.cmd içeren klasörü seçin.
Top 10 of The race, from  ||| Yarışın İlk 10'u, kaynak: 
Wait until the CNF runner has finished, then delete it. ||| CNF runner'ı tamamlanana kadar bekleyin, sonra silin.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Mevcut kaydınız, saves klasörünün yanındaki saves.old adlı bir yedek klasöre alındı: 
Your own extra arguments and environment variables for each runner. ||| Her runner için kendi ek argümanlarınız ve ortam değişkenleriniz.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe, oyun dosyalarınızın ve oyunun exe dosyasının bulunduğu klasöre indirilmelidir 
Adding OptiScaler will be available from the mod list. ||| OptiScaler ekleme, mod listesinden kullanılabilir olacak.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Daha kolay kurulum: yeni kullanıcıların hızlı başlaması için bir başlangıç rehberi eklenecek.
•  Larp-AMD in CNF ||| •  CNF içinde Larp-AMD
•  Larpcity in CNF ||| •  CNF içinde Larpcity
•  Original CNF in CNF ||| •  CNF içinde orijinal CNF
Quick Play will be more useful and better looking. ||| Quick Play daha kullanışlı ve daha güzel olacak.
The Mods section will be improved and its mod list expanded. ||| Mods bölümü geliştirilecek ve mod listesi genişletilecek.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Vodka, Larp-dilih ve Gimzzy runner'ları eklenecek.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Launcher'da yeni bir dil mi istiyorsunuz? Sol alttaki Sorular ve İstekler bağlantısından dil talebinizi gönderin.
Add Custom Runner ||| Özel Runner ekle
Add to favourites ||| Favorilere ekle
Remove from favourites ||| Favorilerden çıkar
Remove this custom runner? ||| Bu Özel Runner kaldırılsın mı?
Open page ||| Sayfayı aç
Installed ||| Kurulu
Has its own page: Launch > {0} ||| Kendi sayfası var: Başlat > {0}
Settings on its own page ||| Ayarlar kendi sayfasında
Open its page: settings, updates and the log. ||| Kendi sayfasını açar: ayarlar, güncellemeler ve günlük.
Game Settings ||| Oyun ayarları
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| Burada seçtiğiniz konsol sürümü kaydedilecek ve sonraki başlatmalar seçilen konsolu doğrudan açacak. Bu seçeneği daha sonra Quick Play'in sağ üstündeki ayarlardan değiştirebilirsiniz.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Vodka'nın GitHub sayfasını tarayıcıda açar.
Select Version ||| Sürüm seç
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Ön sürümler dahil herhangi bir GitHub sürümünü seçin. Commit'i indirilip derlenir.
Checks whether a newer release or commit is available. ||| Daha yeni bir sürüm ya da commit olup olmadığını kontrol eder.
New source is downloaded. Build it to get vodka.exe. ||| Yeni kaynak kod indirildi. vodka.exe'yi almak için derleyin.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Yalnızca ilk açılışta: Vodka shader'ları derler — bu onlarca dakika sürebilir (16 GB'lık bir kartta yaklaşık 30–40 dk bildirildi); yüklemeler yavaştır, kapatmayın. Derlemeden sonra ekran gri ya da hareketsiz kalırsa oyun penceresinde bir kez Enter'a basın.
Larpcity in Larp Based ||| Larp Based içinde Larpcity
Original CNF in Larp Based ||| Larp Based içinde orijinal CNF
Larp-AMD in Larp Based ||| Larp Based içinde Larp-AMD
Built from source (Stable or Select Version) ||| Kaynaktan derlenir (kararlı ya da seçilen sürüm)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Larp tabanlı Larp-CNF çalıştırıcısı
Vodka Mods Folder ||| Vodka mod klasörü
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Vodka klasörünün içindeki mod klasörü (varsayılan %LOCALAPPDATA%\larp\mods). Vodka sonraki açılışta içindeki tüm .dll ve .asi dosyalarını yükler. vodka.exe'nin yanındaki mods klasöründeki modları da yükler; o klasör burada gösterilmez. Klasör burada değiştirilemez.
Gimzzy Mods Folder ||| Gimzzy mod klasörü
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Gimzzy klasörünün içindeki mod klasörü. Başlatıcı onu oluşturmaz. Klasör burada değiştirilemez.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy henüz mod yüklemiyor. Bu klasördeki dosyaların etkisi yok.
Pipeline / shared cache for Vodka ||| Vodka için pipeline / paylaşılan önbellek
Interface size ||| Arayüz boyutu
# Play time
Play time ||| Oynama süresi
No play time yet. It is counted from Play until the game closes. ||| Henüz oynama süresi yok. Oyna'dan oyun kapanana kadar sayılır.
{n0} h {n1} min ||| {n0} sa {n1} dk
{n0} h ||| {n0} sa
{n0} min ||| {n0} dk
less than a minute ||| bir dakikadan az
Played: {0} ||| Oynandı: {0}
In all: {0} ||| Toplam: {0}
Running now ||| Şu an çalışıyor
Last played {0} ||| Son oynama {0}
Played {0} this time, {1} in all. ||| Bu sefer {0} oynandı, toplam {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Hızlı Oyna henüz ayarlanmadı. Önce Ana Sayfa'da ayarlayın.
{0} is not installed. Install it on the Larp Based page first. ||| {0} kurulu değil. Önce Larp Based sayfasından kurun.
{0} is not installed. Install it in the launcher first. ||| {0} kurulu değil. Önce başlatıcıdan kurun.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| '{0}' adında bir çalıştırıcı yok. cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay ya da bir çalıştırıcının id'sini (vodka, sandbar, ...) kullanın.
# Discord button
Discord ||| Discord
Join our Discord for support ||| Destek için Discord sunucumuza katılın
# Portwatch Mods
Browse Portwatch mods ||| Portwatch modlarına göz at
Portwatch Mods ||| Portwatch modları
Search mods or creators ||| Mod veya geliştirici ara
All categories ||| Tüm kategoriler
Most liked ||| En çok beğenilenler
Newest ||| En yeniler
Mod menus ||| Mod menüleri
Script hooks ||| Betik kancaları
Graphics ||| Grafikler
Fun ||| Eğlence
Multiplayer ||| Çok oyunculu
Launchers ||| Başlatıcılar
Other ||| Diğer
Choose a runner ||| Bir çalıştırıcı seçin
No eligible runners ||| Uygun çalıştırıcı yok
Only reported working ||| Yalnızca çalıştığı bildirilenler
Creator’s page ↗ ||| Geliştiricinin sayfası ↗
Compatibility ||| Uyumluluk
Positive reports / total reports ||| Olumlu bildirimler / tüm bildirimler
No compatibility reports yet. ||| Henüz uyumluluk bildirimi yok.
Reported working ||| Çalıştığı bildirildi
No reports for this runner. Check compatibility with the creator. ||| Bu çalıştırıcı için bildirim yok. Uyumluluğu geliştiriciye sorun.
Compatibility is uncertain. Check the creator’s instructions. ||| Uyumluluk belirsiz. Geliştiricinin yönergelerine bakın.
Choose a runner in the built-in installer. ||| Dahili yükleyicide bir çalıştırıcı seçin.
Follow the creator’s setup instructions for this project. ||| Bu proje için geliştiricinin kurulum yönergelerini izleyin.
Install a supported runner, then refresh. ||| Desteklenen bir çalıştırıcı yükleyip listeyi yenileyin.
Choose a runner to review the install. ||| Kurulumu gözden geçirmek için bir çalıştırıcı seçin.
Open installer ||| Yükleyiciyi aç
Review install ||| Kurulumu incele
View project ||| Projeyi görüntüle
Review installation ||| Kurulumu incele
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Yalnızca güvendiğiniz geliştiricilerin modlarını yükleyin. Modlar, çalıştırıcı başlatıldığında kod yürütebilir.
Files to add ||| Eklenecek dosyalar
Existing files will not be replaced. ||| Mevcut dosyaların üzerine yazılmaz.
VIctory runners share their mods folder. ||| VIctory çalıştırıcıları aynı mod klasörünü kullanır.
No matching mods. Try a different search or filter. ||| Eşleşen mod yok. Aramayı veya filtreyi değiştirin.
See the creator’s page for details. ||| Ayrıntılar için geliştiricinin sayfasına bakın.
Loading Portwatch mods… ||| Portwatch modları yükleniyor…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Canlı bildirimler alınamadı. Portwatch’ın yayımladığı katalog gösteriliyor.
Could not load the Portwatch catalog. ||| Portwatch kataloğu yüklenemedi.
Checking the latest release… ||| En son sürüm denetleniyor…
Choose the release file for your runner. ||| Çalıştırıcınıza uygun sürüm dosyasını seçin.
Downloading and checking files… ||| Dosyalar indiriliyor ve denetleniyor…
Installing… ||| Yükleniyor…
Cancelled. ||| İptal edildi.
The request timed out. Try again. ||| İstek zaman aşımına uğradı. Yeniden deneyin.
No published release was found. Open the creator’s page. ||| Yayımlanmış sürüm bulunamadı. Geliştiricinin sayfasını açın.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| SHA-256 değeri olan desteklenen bir dosya bulunamadı. Geliştiricinin sayfasını açın.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Bu paket özel kurulum gerektiriyor. Geliştiricinin sayfasındaki kurulum yönergelerine bakın.
The runner changed or is busy. Check the selection and try again. ||| Çalıştırıcı değişti veya meşgul. Seçiminizi kontrol edip yeniden deneyin.
This file already exists. No existing files will be replaced. ||| Bu dosya zaten var. Mevcut dosyaların üzerine yazılmaz.
Install VISE with the required plugins in this runner first. ||| Önce bu çalıştırıcıya VISE ve gerekli eklentileri yükleyin.
This package needs ViceHook in the runner’s mods folder. ||| Bu paket, çalıştırıcının mod klasöründe ViceHook gerektiriyor.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Bu ASI için tek bir yükleyici algılanmalı. Geliştiricinin VISE veya ViceHook yönergelerine bakın.
The download does not match GitHub’s SHA-256. No files were installed. ||| SHA-256 değeri GitHub’dakiyle eşleşmiyor. Hiçbir dosya yüklenmedi.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub istekleri sınırlıyor. Daha sonra yeniden deneyin veya geliştiricinin sayfasını açın.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Bu çalıştırıcının özel bir mod klasörü yok. Ayarlarını veya geliştiricinin yönergelerini kontrol edin.
Wait for the current operation or game to finish. ||| Geçerli işlemin veya oyunun bitmesini bekleyin.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Steam'e, başlatıcıyı açan bir kısayol ekler. Eklenirken Steam kapalı olmalıdır.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Radyo çarkına kendi istasyonunuzu ekler: yerel müzik, YouTube, Plex veya Spotify. Kur, seçilen her runner için yazarın kurucusunu çalıştırır (VISE yoksa o da kurulur). Sil, müziğinizi ve ayarlarınızı korur. Başka hiçbir mod kullanmıyorsa VISE de kaldırılır.
Allow Co-Op ||| Co-Op'a izin ver
Before you start the game, press Runtime and download the required files. ||| Oyunu başlatmadan önce Çalışma zamanı'na basın ve gerekli dosyaları indirin.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Direct3D Agility SDK eksik. Oynamayı etkinleştirmek için Çalışma zamanı'nda indirin.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Depodaki GitHub sürümlerinden hazır bir derleme indirin. Hiçbir şey derlenmez.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Çalışma zamanı dosyalarını (DLSS, Streamline, FSR, ...) vodka.exe'nin yanına indirin.
Download the runtime files MiniXS uses, into its folder. ||| MiniXS'in kullandığı çalışma zamanı dosyalarını klasörüne indirin.
Downloads the newest release and runs its installer. ||| En yeni sürümü indirir ve kurucusunu çalıştırır.
Downloads the newest stable MiniXS.exe. ||| En yeni kararlı MiniXS.exe'yi indirir.
Drop a runner folder to use it ||| Kullanmak için bir runner klasörünü bırakın
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Darner için kurulum sırasında sorulduğunda modları etkinleştirin. Ayrıca Oyun Ayarları → Diğer ayarlar → Araçlar altında Modları yükle'yi değiştirebilirsiniz. Oyunu yeniden başlatın, sonra F8'e basın.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı onu sizin için bulur. Klasör burada değiştirilemez.
Game settings: to change the game's settings, press F10 in the game. ||| Oyun ayarları: oyunun ayarlarını değiştirmek için oyunda F10'a basın.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| VIctory, darner ve larp runner'ları için oynanış modu. Kurulum hangi runner için olduğunu sorar.
Install Stable ||| Kararlıyı Kur
Install latest release ||| En yeni sürümü kur
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Vodka için klavye ve fare kontrolleri, sürümün kendi kurucusu aracılığıyla. Kur, en yeni sürümü indirir ve denetler.
More runners will be added in the future. ||| Gelecekte daha fazla runner eklenecek.
Music folder ||| Müzik klasörü
New Mods ||| Yeni Modlar
Nothing is copied, moved or downloaded. ||| Hiçbir şey kopyalanmaz, taşınmaz veya indirilmez.
Open the LarpCity error guide ||| LarpCity hata kılavuzunu aç
Pick any release, pre-releases included. ||| Ön sürümler dahil herhangi bir sürümü seçin.
Remove truekeys from Vodka ||| Vodka'dan truekeys'i kaldır
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam, Americas Launcher kısayolu için bu adı gösterir. Değiştirdikten sonra "Runner'ınızı Steam'e ekle"ye yeniden tıklayın.
The commit of the latest GitHub release (recommended). ||| GitHub'ın en son sürümünün commit'i (önerilir).
The newest release with a Windows zip or exe. ||| Windows zip veya exe içeren en yeni sürüm.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Kilit açma bildirimleri, ilerleme listesi ve %100 kontrol listesi. Seçtiğiniz runner'lara Achievements.dll kurar: Vodka, Topluluk CNF-Larp, Larp-AMD ve MiniXS. Listeyi görmek için oyunda F11'e basın.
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
original ||| Orijinal
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| Değişiklikler hemen kaydedilir. Oyun çalışırken çoğunu okur.
Choose a SumoNoir Achievements version to download: ||| İndirilecek bir SumoNoir Achievements sürümü seçin:
Choose a Vise Mod + Custom Radio version to download: ||| İndirilecek bir Vise Mod + Custom Radio sürümü seçin:
Choose the folder that has {0} ||| {0} içeren klasörü seçin
Choose the parent folder of Vodka's data, cache or mods folder. ||| Vodka'nın veri, önbellek veya mod klasörünün üst klasörünü seçin.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Önce Steam'i kapatın, sonra tekrar deneyin. Steam çalışırken kısayol dosyasını yeniden yazar, değişiklik kaybolur.
Close the game first, then install or remove truekeys. ||| Önce oyunu kapatın, sonra truekeys'i kurun veya kaldırın.
Close the game first. A save cannot be restored while a game is running. ||| Önce oyunu kapatın. Oyun çalışırken kayıt geri yüklenemez.
Continue? ||| Devam edilsin mi?
Contributions ||| Katkılar
Cool Start ||| Temiz Başlangıç
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Temiz Başlangıç tamamlandı. Kayıt dışa aktarımlarınız, veriler, modlar ve özel klasörleriniz korundu.
Could not download Kerosene:  ||| Kerosene indirilemedi: 
Could not download Menyoo DX12:  ||| Menyoo DX12 indirilemedi: 
Could not download Vise Mod + Custom Radio:  ||| Vise Mod + Custom Radio indirilemedi: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Kaldırmak için Vise Mod + Custom Radio kurucusu alınamadı: 
Could not install SumoNoir Achievements:  ||| SumoNoir Achievements kurulamadı: 
Could not move the MiniXS folder:  ||| MiniXS klasörü taşınamadı: 
Could not move the Vodka folder:  ||| Vodka klasörü taşınamadı: 
Could not open the music folder:  ||| Müzik klasörü açılamadı: 
Could not open truekeys.ini:  ||| truekeys.ini açılamadı: 
Could not read the SumoNoir Achievements release page:  ||| SumoNoir Achievements sürüm sayfası okunamadı: 
Could not read the SumoNoir Achievements releases:  ||| SumoNoir Achievements sürümleri okunamadı: 
Could not read the Vise Mod + Custom Radio release page:  ||| Vise Mod + Custom Radio sürüm sayfası okunamadı: 
Could not read the Vise Mod + Custom Radio releases:  ||| Vise Mod + Custom Radio sürümleri okunamadı: 
Could not start the Kerosene script:  ||| Kerosene betiği başlatılamadı: 
Could not start the Menyoo installer:  ||| Menyoo kurucusu başlatılamadı: 
Could not start the Vise Mod + Custom Radio installer:  ||| Vise Mod + Custom Radio kurucusu başlatılamadı: 
Delete Achievements.dll from:  ||| Achievements.dll şuradan silinsin: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Vodka'nın kullandığı çalışma zamanı dosyalarını indirin. "Tümünü indir" her dosyayı vodka.exe'nin yanına koyar.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Darner için modlar etkinleştirilsin mi? Darner, bir sonraki başlatılışında mod klasöründeki her DLL'i yükleyecek.
Install Achievements.dll into: ||| Achievements.dll şuraya kurulsun:
Install an older SumoNoir Achievements ||| Daha eski bir SumoNoir Achievements kur
Install an older Vise Mod + Custom Radio ||| Daha eski bir Vise Mod + Custom Radio kur
Install into the plugins folder of: ||| Şunun plugins klasörüne kurun:
Installs on this PC ||| Bu PC'ye kurulur
Kerosene is not installed for any runner. ||| Kerosene hiçbir runner için kurulu değil.
Larp build (not recognised) ||| Larp derlemesi (tanınmadı)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Vodka klasörünü taşı
No SumoNoir Achievements release with an Achievements.dll was found. ||| Achievements.dll içeren bir SumoNoir Achievements sürümü bulunamadı.
No Vise Mod + Custom Radio release with  ||| Şunu içeren bir Vise Mod + Custom Radio sürümü bulunamadı: 
No default builds or caches to remove. Custom folders are kept. ||| Silinecek varsayılan derleme veya önbellek yok. Özel klasörler korunur.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Oyun exe'si olan bir larp veya Vodka runner'ı bulunamadı. Önce runner'ın klasörünü ayarlayın (Oyna düğmesinin altında).
No releases with a Windows zip or exe were found. ||| Windows zip veya exe içeren sürüm bulunamadı.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Henüz hiçbir runner'ın kayıt klasörü yok. Kayıt klasörü (data\TITLE_ID\saves) oluşsun diye bir runner'ı bir kez başlatın.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Bu klasörde runner bulunamadı. Runner'ın .exe dosyasını içeren klasörü bırakın.
No runner with its game exe was found. Install the runner first, then try again. ||| Oyun exe'si olan runner bulunamadı. Önce runner'ı kurun, sonra tekrar deneyin.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Oyun exe'si olan runner bulunamadı. Önce runner'ın klasörünü ayarlayın (Oyna düğmesinin altında).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Bu klasörde kayıt bulunamadı. Bir kayıt klasörü, TITLE_ID\saves klasörünü içeren data klasörü veya data klasörünü içeren runner klasörü seçin.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Bir şey bulunamadı. Bunun yerine runner'ın klasörünü başlatıcının üzerine sürükleyin.
Pick a place outside the Vodka folder. ||| Vodka klasörünün dışında bir yer seçin.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Taşınabilir mod, yazılabilir bir klasör gerektirir. Başlatıcıyı yazabileceğiniz bir klasöre taşıyın.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Oyun klasöründeki truekeys kaldırılsın mı? truekeys.ini dosyanız (tuş atamalarınız) da silinir. Bu dosyayı tutmak istiyorsanız önce kopyalayın.
Restore this save into  ||| Bu kaydı şuraya geri yükle 
Search finished. ||| Arama tamamlandı.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Önce oyunu ayarlayın (klasörü ve game.exe). truekeys oyunun klasörüne gider.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Birkaç runner bu klasörü kullanıyor. Silmeden önce her runner'ın Oyna düğmesinin altında gösterilen klasöre bakın.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Bir sorun oluştu. Başlatıcı açık kalır; beklendiği gibi çalışmazsa yeniden başlatın. Ayrıntılar crash.log dosyasında da bulunur.
That folder is gone. ||| Bu klasör yok.
The Vodka folder was moved to:  ||| Vodka klasörü şuraya taşındı: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| Oradaki mevcut kayıt önce yedeklenir, sonra değiştirilir. Değiştirilen klasör de bir sonraki geri yükleme veya kurulumdan önce saves.replaced olarak tutulur.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Oyun henüz ayar dosyasını oluşturmadı. Oyunu bir kez başlatın (Oyunu Başlat), sonra Oyun Ayarları'nı yeniden açın.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Oyun birden fazla klasörde. Oynanacak olanı seçin; Ayarlar'dan değiştirebilirsiniz.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Oyun bulunamadı. Oyun Klasörünü ve Oyun Çalıştırılabilirini kendiniz seçin.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Başlatıcı bu derlemeyi tanımıyor. Bunu çalıştıracak sayfayı seçin. O sayfadaki Kur veya Güncelle dosyalarını değiştirir; başlatıcı işlemden önce sorar.
The minixs folder in that location is not empty. Pick another folder. ||| Bu konumdaki minixs klasörü boş değil. Başka bir klasör seçin.
The save folder is gone. Start Vodka once, then press Refresh. ||| Kayıt klasörü yok. Vodka'yı bir kez başlatın, sonra Yenile'ye basın.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Kayıt klasörü yok. Victory tabanlı bir runner'ı bir kez başlatın, sonra Yenile'ye basın.
The save folder is gone. Start the runner once, then press Refresh. ||| Kayıt klasörü yok. Runner'ı bir kez başlatın, sonra Yenile'ye basın.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| Kurulum tamamlanmadı: yapılandırma bitmedi. Günlüğü kontrol edin, sonra bu CNF sürümünü Hızlı Oyun'da tekrar seçerek yapılandırmayı yeniden çalıştırın.
This backup is locked. ||| Bu yedek kilitli.
This replaces the runner files in a folder you chose yourself: ||| Bu, kendi seçtiğiniz bir klasördeki runner dosyalarının yerine geçer:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Bu, aşağıdaki programı nvprofile ile çalıştırır. vodka.exe ve bu profili paylaşan diğer uygulamalar için NVIDIA sürücü profilini değiştirir. Ayar, Vodka kaldırıldıktan sonra da kalır.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Bu truekeys sürümünün SHA-256 listesi yok, indirmesi doğrulanamaz. Yine de kurulsun mu?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Bu victory.exe hangi runner olduğunu belirtmiyor. Bunu kullanacak runner'ı seçin.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Kendi indirdiğiniz bir CNF klasörü eklemek için Oyna düğmesinin altındaki Klasör seç'e tıklayın veya klasörü başlatıcının üzerine sürükleyin.
Use this folder for {0}? ||| Bu klasör {0} için kullanılsın mı?
VISE was not removed, because its installer could not be downloaded:  ||| VISE, kurucusu indirilemediği için kaldırılmadı: 
VIctory build (not recognised) ||| VIctory derlemesi (tanınmadı)
Vodka now uses  ||| Vodka artık şunu kullanıyor: 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Özel Runner'ı değiştirmeden önce geçerli işlemin veya oyunun bitmesini bekleyin.
Wait for the current operation or game to finish before changing the folder. ||| Klasörü değiştirmeden önce geçerli işlemin veya oyunun bitmesini bekleyin.
Wait for the current operation or game to finish before deleting files. ||| Dosyaları silmeden önce geçerli işlemin veya oyunun bitmesini bekleyin.
Wait for the current operation or game to finish before resetting storage. ||| Depolamayı sıfırlamadan önce geçerli işlemin veya oyunun bitmesini bekleyin.
Which CNF version should Quick Play use? ||| Hızlı Oyun hangi CNF sürümünü kullanmalı?
Which copy of the game? ||| Oyunun hangi kopyası?
Which runner is Kerosene for? ||| Kerosene hangi runner için?
Which runner is Menyoo for? ||| Menyoo hangi runner için?
Which runner is this? ||| Bu hangi runner?
You can change it in Settings. ||| Bunu Ayarlar'dan değiştirebilirsiniz.
You have ||| Elinizde
Your game was found and selected: ||| Oyununuz bulundu ve seçildi:
is ready to install ||| kurulmaya hazır
truekeys is not installed in the game folder yet. ||| truekeys oyun klasöründe henüz kurulu değil.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} bu klasörde değil. Exe'sini içeren klasörü seçin.
Select your language ||| Dilinizi seçin
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Americas Launcher'a hoş geldiniz. Bu launcher, Xbox Series X|S (GDK) uyumluluk katmanlarını otomatik olarak kurar, günceller, derler ve başlatır. Bu proje yalnızca yasal olarak sahip olduğunuz ve kendi bilgisayarınızda açtığınız oyunlar içindir. Americas Launcher oyun, anahtar veya konsol SDK dosyası içermez, indirmez ve dağıtmaz.
Lets Start: ||| Başlayalım:
Select Game folder and exe: ||| Oyun klasörünü ve exe'yi seçin:
We recommend selecting the game folder and exe. ||| Oyun klasörünü ve exe'yi seçmenizi öneririz.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| Oyunun exe'si doğrudan oyun klasörünün içinde olmalıdır. Değilse, önce oyunun exe'sini oyun klasörünün içine taşıyın.
Let's begin ||| Başlayalım
Welcome to ||| Hoş geldiniz:
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Oyunu runner'ınızla başlatmak için Oyna'ya basın. Runner adımını atladıysanız önce buradan Kurulumu başlat'a basın.
Install, update and start the other runners. ||| Diğer runner'ları kurun, güncelleyin ve başlatın.
Add mods to your runners and open their mod folders. ||| Runner'larınıza mod ekleyin ve mod klasörlerini açın.
Change the game folder, the exe, the language and more. ||| Oyun klasörünü, exe dosyasını, dili ve daha fazlasını değiştirin.
You can choose them on the first page of this setup. ||| Bunları bu kurulumun ilk sayfasında seçebilirsiniz.
Set folder and exe ||| Klasör ve exe
How to use ||| Nasıl kullanılır
empty ||| boş
Back ||| Geri
Skip ||| Atla
Finish ||| Bitir
Welcome ||| Hoş geldiniz
to |||  
Setup your Runner ||| Runner'ınızı kurun
Xbox console ||| Xbox konsolu
Resolution ||| Çözünürlük
Installing ||| Kuruluyor
Install Done ||| Kurulum tamamlandı
Building ||| Derleniyor
Build Done ||| Derleme tamamlandı
The install did not finish. Check the log. ||| Kurulum tamamlanamadı. Günlüğü kontrol edin.
The build did not finish. Check the log. ||| Derleme tamamlanamadı. Günlüğü kontrol edin.
Building can take 5 to 10 minutes. Please wait. ||| Derleme 5 ila 10 dakika sürebilir. Lütfen bekleyin.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS en son kararlı sürümü kurar. Derlenecek bir şey yok.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Kurmak için aşağıdaki runner'lardan birine tıklayın veya diğer runner'ları kurmak için Diğer runner'lar'a tıklayın.
Other runners ||| Diğer runner'lar
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Bu runner'ın kaynak kodundaki bazı dosyalar bu bilgisayarda değiştirilmiş ve güncelleme de onları değiştiriyor:
Replace them with the new version? A copy of your files is saved first. ||| Yeni sürümle değiştirilsin mi? Önce dosyalarınızın bir kopyası kaydedilir.
Uninstall ||| Kaldır
Uninstall this recomp from your device. ||| Bu recomp'u cihazınızdan kaldırın.
Uninstall Darner from your device. ||| Darner'ı cihazınızdan kaldırın.
Uninstall this CNF runner from your device. ||| Bu CNF çalıştırıcısını cihazınızdan kaldırın.
Delete FoxHound's installed files? ||| FoxHound'un kurulu dosyaları silinsin mi?
The launcher did not download this copy, so it does not delete it. ||| Bu kopyayı başlatıcı indirmedi, bu yüzden silmiyor.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Daha çeşitli hava durumu
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Bu mod çalıştığında Vodka'nın kendi Weather fix ayarı kapatılır.
Weather Settings ||| Hava durumu ayarları
Opens VarIableWeather.ini in the mods folder. ||| Mod klasöründeki VarIableWeather.ini dosyasını açar.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Hava durumu dönemler halinde gelir: önce oyunun kendi havası, ardından bulutlu, yağmurlu, gök gürültülü ve fırtınalı değişken hava. Kurulum hangi runner için olduğunu sorar. Hava durumu ayarları VarIableWeather.ini dosyasını düzenler (dönem uzunluğu, değişkenlik, kasırgalar).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Oyunda SixM menüsünü açmak için F8'e bas. Birlikte oynamak için bir sunucu seç.
Host server ||| Sunucu barındır
Opens the hosting guide. ||| Barındırma rehberini açar.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Larp için çok oyunculu mod: birbirinizi görün, araç kullanın, savaşın ve birlikte konuşun. Kurulum hangi runner için olduğunu sorar. Sunucu barındır, bir sunucunun nasıl çalıştırılacağını anlatır.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Koyu
Light ||| Açık
System ||| Sistem
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Varsayılan olarak kapalı. Aynı oyunun runner'ları arasında tek bir kayıt klasörü paylaşmak için açın. Her runner kendi ayarlarını korur.
""";
}
