// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| Turkish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string TrData = """
Actions ||| İşlemler
Updates ||| Güncellemeler
Check for all updates ||| Tüm güncellemeleri denetle
Checks installed runners in this list ||| Bu listedeki yüklü çalıştırıcıları denetler
No installed runners ||| Yüklü çalıştırıcı yok
Not checked ||| Denetlenmedi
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
Fix ||| düzeltme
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
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| İki üretici için tek runner. Üstte bir AMD | NVIDIA düğmesi var: ekran kartınızı bulur ve doğru sürümü açar.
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
Frame generation ||| KARE ÜRETİMİ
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
Game exe (game_scarlett_master.exe) ||| OYUN EXE'Sİ (game_scarlett_master.exe)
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
Install V ||| Kur V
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
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense (USB veya Bluetooth). Yön tuşları veya sol çubukla gezinin, A/× ile seçin, B/○ ile geri dönün, LB/RB veya L1/R1 ile sayfa değiştirin, Start/Options ile hızlı başlatın. Oyun sırasında duraklatılır.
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
Frame rate ||| KARE HIZI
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
  by ReTerryDavis ||| ReTerryDavis tarafından
  by TrustNo1-Coder |||   TrustNo1-Coder tarafından
  by readmet3xt-lab ||| readmet3xt-lab tarafından
  by recklessfish ||| recklessfish tarafından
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
Install failed:  ||| Kurulum başarısız: 
Launch Options ||| Başlatma seçenekleri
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
Top 10 of The race, from  ||| The race ilk 10, kaynak:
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
Choose a Custom Radio with Vise Mod version to download: ||| İndirilecek bir Custom Radio with Vise Mod sürümü seçin:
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
Could not download Custom Radio with Vise Mod:  ||| Custom Radio with Vise Mod indirilemedi: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| Kaldırmak için Custom Radio with Vise Mod kurucusu alınamadı: 
Could not install SumoNoir Achievements:  ||| SumoNoir Achievements kurulamadı: 
Could not move the MiniXS folder:  ||| MiniXS klasörü taşınamadı: 
Could not move the Vodka folder:  ||| Vodka klasörü taşınamadı: 
Could not open the music folder:  ||| Müzik klasörü açılamadı: 
Could not open truekeys.ini:  ||| truekeys.ini açılamadı: 
Could not read the SumoNoir Achievements release page:  ||| SumoNoir Achievements sürüm sayfası okunamadı: 
Could not read the SumoNoir Achievements releases:  ||| SumoNoir Achievements sürümleri okunamadı: 
Could not read the Custom Radio with Vise Mod release page:  ||| Custom Radio with Vise Mod sürüm sayfası okunamadı: 
Could not read the Custom Radio with Vise Mod releases:  ||| Custom Radio with Vise Mod sürümleri okunamadı: 
Could not start the Kerosene script:  ||| Kerosene betiği başlatılamadı: 
Could not start the Menyoo installer:  ||| Menyoo kurucusu başlatılamadı: 
Could not start the Custom Radio with Vise Mod installer:  ||| Custom Radio with Vise Mod kurucusu başlatılamadı: 
Delete Achievements.dll from:  ||| Achievements.dll şuradan silinsin: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Vodka'nın kullandığı çalışma zamanı dosyalarını indirin. "Tümünü indir" her dosyayı vodka.exe'nin yanına koyar.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Darner için modlar etkinleştirilsin mi? Darner, bir sonraki başlatılışında mod klasöründeki her DLL'i yükleyecek.
Install Achievements.dll into: ||| Achievements.dll şuraya kurulsun:
Install an older SumoNoir Achievements ||| Daha eski bir SumoNoir Achievements kur
Install an older Custom Radio with Vise Mod ||| Daha eski bir Custom Radio with Vise Mod kur
Install into the plugins folder of: ||| Şunun plugins klasörüne kurun:
Installs on this PC ||| Bu PC'ye kurulur
Kerosene is not installed for any runner. ||| Kerosene hiçbir runner için kurulu değil.
Larp build (not recognised) ||| Larp derlemesi (tanınmadı)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Vodka klasörünü taşı
No SumoNoir Achievements release with an Achievements.dll was found. ||| Achievements.dll içeren bir SumoNoir Achievements sürümü bulunamadı.
No Custom Radio with Vise Mod release with  ||| Şunu içeren bir Custom Radio with Vise Mod sürümü bulunamadı: 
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
Resolution ||| ÇÖZÜNÜRLÜK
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
More varied weather ||| Daha çeşitli hava durumu
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Bu mod çalıştığında Vodka'nın kendi Weather fix ayarı kapatılır.
Weather Settings ||| Hava durumu ayarları
Opens VarIableWeather.ini in the mods folder. ||| Mod klasöründeki VarIableWeather.ini dosyasını açar.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| Hava durumu dönemler halinde gelir: önce oyunun kendi havası, ardından bulutlu, yağmurlu, gök gürültülü ve fırtınalı değişken hava. Kurulum hangi runner için olduğunu sorar. Hava durumu ayarları VarIableWeather.ini dosyasını düzenler (dönem uzunluğu, değişkenlik, kasırgalar).
Host server ||| Sunucu barındır
Opens the hosting guide. ||| Barındırma rehberini açar.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Koyu
Light ||| Açık
System ||| Sistem
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Varsayılan olarak kapalı. Aynı oyunun runner'ları arasında tek bir kayıt klasörü paylaşmak için açın. Her runner kendi ayarlarını korur.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| Henüz desteklenen bir runner kurulu değil (Vodka, Vodka-RDNA, Larpcity, Larp More Better veya VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| {0} içinde kurulu: {1}. {2} sürümü çıktı: Kur'a basın.
Installed in {0}: {1}. Up to date. ||| {0} içinde kurulu: {1}. Güncel.
Installed in {0}: {1}. ||| {0} içinde kurulu: {1}.
Installed in {0}. ||| {0} içinde kurulu.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0}, sürümün SHA-256 listesiyle eşleşmiyor. İndirilen dosya kullanılmadı.
Add Exit Game to which runner? ||| Exit Game hangi runner'a eklensin?
Close the game first, then install Exit Game. ||| Önce oyunu kapatın, ardından Exit Game'u kurun.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Bu Exit Game sürümünde SHA-256 listesi yok, bu yüzden indirme doğrulanamıyor. Yine de kurulsun mu?
Close the game first, then remove Exit Game. ||| Önce oyunu kapatın, ardından Exit Game'u kaldırın.
No Exit Game release with larp_exit_game.dll was found. ||| larp_exit_game.dll içeren bir Exit Game sürümü bulunamadı.
Quit to desktop from the pause menu ||| Duraklatma menüsünden masaüstüne çık
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Exit Game'i Duraklat > Oyun altında gösterir ve oyunu pencerenin kapatma düğmesi gibi kapatmasını sağlar; böylece Alt+F4 olmadan kumandayla masaüstüne çıkarsınız.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| Runner'ın başlatma seçeneklerinde LARP_EXIT_GAME=0, menüyü oyuna bırakır. Geofferey/larp-exit-game içindeki incelenmiş kaynaktan derlendi; SavageCore tarafından Vodka PR #2857'den mod olarak paketlendi.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Uyumlu: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Oyunun kendi kodunu bellekte değiştirir, bu yüzden runner fark etmez. Kur, hangisinin alacağını sorar ve larp_exit_game.dll dosyasını onun mods klasörüne kopyalar. Yalnızca oyun sürümü 1.0.2.1: başka herhangi bir sürümde mod hiçbir şeyi değiştirmez.
Remove Exit Game ||| Exit Game'i kaldır
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0}, {1} içine kuruldu. Bir sonraki başlatmada Duraklat > Oyun altında görünür.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| Exit Game kaldırılsın mı? DLL'i, ona sahip her runner'dan silinir.
Any runner ||| Her runner
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| Kısayol
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| Oyunu bu runner ile başlatan bir Masaüstü veya Başlat menüsü kısayolu oluştur.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| Oyunu bu CNF sürümü ve konsolla başlatan bir Masaüstü veya Başlat menüsü kısayolu oluştur.
Create shortcut ||| Kısayol oluştur
Could not determine the launcher executable path. ||| Başlatıcının çalıştırılabilir dosya yolu belirlenemedi.
Desktop ||| Masaüstü
Start menu ||| Başlat menüsü
Keep the launcher minimized ||| Başlatıcıyı simge durumunda tut
Start the launcher in the tray ||| Başlatıcıyı sistem tepsisinde başlat
Close the launcher once the game has started ||| Oyun başladığında başlatıcıyı kapat
Close the launcher when the game exits ||| Oyundan çıkıldığında başlatıcıyı kapat
Create ||| Oluştur
Choose the Desktop, the Start menu or both. ||| Masaüstünü, Başlat menüsünü ya da ikisini seçin.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| Oyunu bu runner ile başlatır; burada Başlat veya Oyna'ya basmakla aynıdır. Şuraya koy:
While the game runs: ||| Oyun çalışırken:
Shortcut created: ||| Kısayol oluşturuldu:
Could not create: ||| Oluşturulamadı:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| Başlatıcıyı Steam kütüphanenize ekleyin ya da oyunu hemen başlatan bir runner ekleyin.
Play in Steam starts ||| Steam'de Oyna şunu başlatır
What Play in Steam starts ||| Steam'de Oyna'nın başlattığı
Americas Launcher only ||| Yalnızca Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| Başlatıcı gizli başlar, saatin yanında bir simgeyle. Açmak için simgeye tıklayın.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| Başlatıcı, oyun çalışır çalışmaz kapanır. Steam bu durumda oyunu kendisi izleyemez.
Steam then sees the game end, so playtime and the Playing status are right. ||| Böylece Steam oyunun bittiğini görür; oyun süresi ve Oynuyor durumu doğru olur.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| Yukarıda seçilen için Steam'e bir kısayol ekler. Eklenirken Steam kapalı olmalıdır.
The game's splash image was not found, so Steam shows its own library art. ||| Oyunun açılış görseli bulunamadı, bu yüzden Steam kendi kütüphane görsellerini gösterir.
The library art could not be written for every account (see the log). ||| Kütüphane görselleri her hesap için yazılamadı (günlüğe bakın).
Add to Steam ||| Steam'e ekle
Added "{0}" to {n0} Steam account(s). ||| "{0}", {n0} Steam hesabına eklendi.
Updated "{0}" in {n0} Steam account(s). ||| "{0}", {n0} Steam hesabında güncellendi.
No Steam account folder was found. ||| Steam hesap klasörü bulunamadı.
Start Steam again to see it in your library. ||| Kütüphanenizde görmek için Steam'i yeniden başlatın.
Steam was not found on this computer (no SteamPath in the registry). ||| Bu bilgisayarda Steam bulunamadı (kayıt defterinde SteamPath yok).
Show Americas Launcher ||| Americas Launcher'ı göster
Exit ||| Çıkış
{0} could not be updated. Check the messages in the launcher. ||| {0} güncellenemedi. Başlatıcıdaki mesajlara bakın.
Could not select {0}. Open its card in the launcher and try again. ||| {0} seçilemedi. Başlatıcıda kartını açıp yeniden deneyin.
Start the launcher in the tray: ON ||| Başlatıcıyı sistem tepsisinde başlat: AÇIK
Start the launcher in the tray: OFF ||| Başlatıcıyı sistem tepsisinde başlat: KAPALI
Close the launcher once the game has started: ON ||| Oyun başladığında başlatıcıyı kapat: AÇIK
Close the launcher once the game has started: OFF ||| Oyun başladığında başlatıcıyı kapat: KAPALI
Close the launcher when the game exits: ON ||| Oyundan çıkıldığında başlatıcıyı kapat: AÇIK
Close the launcher when the game exits: OFF ||| Oyundan çıkıldığında başlatıcıyı kapat: KAPALI
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better kurulu değil. Önce Larp Based sayfasından kurun.
Put the runner's name in the shortcut's name ||| Runner'ın adını kısayolun adına ekle
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| Kapalı: kısayol yalnızca oyunun adını alır. Başka bir runner için kısayol aynı adı alır ve bunun yerine geçer.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| Larp More Better'ı bu konsolla başlatan bir Masaüstü veya Başlat menüsü kısayolu oluştur.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| Bu kadar eski sürümlerde düzeltilmiş birçok hata var. En son özellikler ve daha akıcı bir deneyim için güncelleyin.
Your launcher is very out of date ||| Başlatıcınız çok eski
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Kendi runner'larınız için üç yuva. GitHub depo URL'sini sonunda .git olmadan girin. Örnek: https://github.com/Marvisak/VIctory
Backups ||| Yedekler
Selected save ||| Seçili kayıt
Search saves ||| Kayıtlarda ara
Pick a save from the list ||| Listeden bir kayıt seçin
Data is fetched live from ||| Veriler canlı olarak şuradan alınıyor:
A new release is available ({0} -> {1}). Click Install to update. ||| Yeni bir sürüm mevcut ({0} -> {1}). Güncellemek için Kur'a tıklayın.
by ReTerryDavis ||| ReTerryDavis tarafından
by TrustNo1-Coder ||| TrustNo1-Coder tarafından
by recklessfish ||| recklessfish tarafından
by readmet3xt-lab ||| readmet3xt-lab tarafından
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
A folder named {0} already exists in {1}. Pick another place. ||| {1} içinde {0} adlı bir klasör zaten var. Başka bir konum seçin.
Could not rename the folder to CNF-Larp: {0} ||| Klasör CNF-Larp olarak yeniden adlandırılamadı: {0}
Failed to delete the {0} cache: {1} ||| {0} önbelleği silinemedi: {1}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| {0} içinde CNF-Larp adlı bir klasör zaten var. Önce yeniden adlandırın veya taşıyın.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp, {0} konumuna kopyalandı ve CNF artık bu klasörü kullanıyor. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| {0} silinsin mi? Klasörünün tamamı, içindeki her şey dahil, kaldırılır.
•  Adding OptiScaler will be available from the mod list. ||| •  OptiScaler eklemek mod listesinden yapılabilecek.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  Daha kolay kurulum: yeni kullanıcıların daha hızlı başlayabilmesi için bir başlangıç kılavuzu eklenecek.
•  Quick Play will be more useful and better looking. ||| •  Hızlı Oyun daha kullanışlı ve daha güzel görünümlü olacak.
•  The Mods section will be improved and its mod list expanded. ||| •  Modlar bölümü iyileştirilecek ve mod listesi genişletilecek.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  Vodka, Larp-dilih ve Gimzzy runner'ları eklenecek.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  Başlatıcıda yeni bir dil mi istiyorsunuz? Dil talebinizi sol alttaki sorular ve talepler bağlantısından gönderin.
Delete winmm.dll from: {0}? Other mods are not touched. ||| winmm.dll şuradan silinsin mi: {0}? Diğer modlara dokunulmaz.
Output ||| Çıktı
Mouse ||| Fare
Camera ||| Kamera
Vehicle ||| Araç
Controller ||| Kumanda
Bindings ||| Tuş atamaları
Other controls ||| Diğer kontroller
HUD and stats ||| HUD ve istatistikler
On-screen indicators ||| Ekran göstergeleri
Performance panels ||| Performans panelleri
Small panel ||| Küçük panel
Memory budgets ||| Bellek bütçeleri
Pipeline cache ||| Pipeline önbelleği
Upscaling ||| Ölçek büyütme
Detail ||| Detay
Frames ||| Kareler
Compatibility mods ||| Uyumluluk modları
Latency ||| Gecikme
Shadows ||| Gölgeler
Textures ||| Dokular
Water and volumetrics ||| Su ve hacimsel efektler
Untested: read by the title, their effect here is not known ||| Test edilmedi: başlık tarafından okunur, buradaki etkisi bilinmiyor
Movement and interaction ||| Hareket ve etkileşim
Combat ||| Dövüş
Driving ||| Sürüş
Aircraft ||| Uçak
Camera and puzzles ||| Kamera ve bulmacalar
D-pad and menus ||| D-pad ve menüler
Folder: {0} ||| Klasör: {0}
Folder not found ||| Klasör bulunamadı
Build: {0} ||| Derleme: {0}
xbs_logo_480.png was not found in the Game Folder. ||| xbs_logo_480.png oyun klasöründe bulunamadı.
The game reads these changes at its next start. Title settings: {0} ||| Oyun bu değişiklikleri bir sonraki başlatmada okur. Başlık ayarları: {0}
Windows HDR is off or unavailable on {0}. ||| {0} üzerinde Windows HDR kapalı veya kullanılamıyor.
{0} does not support HDR in its current configuration. ||| {0}, mevcut yapılandırmasında HDR'yi desteklemiyor.
Windows display information is unavailable. Manual HDR settings are available. ||| Windows ekran bilgisi kullanılamıyor. Manuel HDR ayarları kullanılabilir.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Kur, git.gtahub.st/gamingwithhomie69/larpcity adresinden nvidia-FULL veya amd-FULL sürümünü indirir, ardından aşağıdaki günlükte configure.cmd dosyasını çalıştırır. Oyna, series-s.cmd veya series-x.cmd dosyasını çalıştırır.
Small ||| Küçük
Classic PC (default) ||| Klasik PC (varsayılan)
Modern PC ||| Modern PC
Custom ||| Özel
Menu style ||| Menü stili
Appearance of the F10 menu. ||| F10 menüsünün görünümü.
Menu background transparency (%) ||| Menü arka plan saydamlığı (%)
Amount of the game visible behind the new menu. ||| Yeni menünün arkasında görünen oyun miktarı.
Menu text size ||| Menü yazı boyutu
Text and button size in the new menu. ||| Yeni menüdeki yazı ve düğme boyutu.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| Runner için varsayılan konsol. Başlatıcının Series S ile Oyna ve Series X ile Oyna düğmeleri ilgili konsolu seçer.
Window mode ||| Pencere modu
Window mode at startup. ||| Başlangıçtaki pencere modu.
Stretch to the window ||| Pencereye uyacak şekilde genişlet
Stretch the picture to fill the window. ||| Görüntüyü pencereyi dolduracak şekilde genişletin.
Input mode ||| Giriş modu
Automatic, mouse and keyboard, or gamepad. ||| Otomatik, fare ve klavye veya oyun kumandası.
Button icons ||| Düğme simgeleri
Choose which button icons the game displays. ||| Oyunun gösterdiği düğme simgelerini seçin.
DualSense adaptive triggers ||| DualSense uyarlanabilir tetikleyiciler
Enable adaptive trigger effects on DualSense controllers. ||| DualSense kumandalarda uyarlanabilir tetikleyici efektlerini etkinleştir.
DualSense trigger intensity ||| DualSense tetikleyici yoğunluğu
Force applied by DualSense adaptive triggers. ||| DualSense uyarlanabilir tetikleyicilerin uyguladığı kuvvet.
DualSense light bar ||| DualSense ışık çubuğu
Follow the game or use a fixed lightbar color. ||| Oyunu takip et veya sabit bir ışık çubuğu rengi kullan.
DualSense USB haptics ||| DualSense USB haptik
Send haptic audio to the USB controller. ||| USB kumandaya haptik ses gönder.
DualSense haptics gain ||| DualSense haptik kazancı
Gain applied to the controller haptics. ||| Kumanda haptiklerine uygulanan kazanç.
Frame generation pacing ||| Kare üretimi temposu
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| NVIDIA kare üretimi için LarpCity veya Streamline temposunu seçin.
Enable the installed multi-frame generation unlocker. ||| Yüklü çoklu kare üretimi kilit açıcısını etkinleştir.
Start-up advice ||| Başlangıç önerileri
Check memory speed and shader heap at startup. ||| Başlangıçta bellek hızını ve shader heap'i kontrol et.
Performance panel at start (F9) ||| Başlangıçta performans paneli (F9)
Start with no panel, a small panel, or the medium panel. ||| Panelsiz, küçük veya orta panelle başlat.
Panels size ||| Panel boyutu
Size of the performance panel. ||| Performans panelinin boyutu.
Panel corner ||| Panel köşesi
Position of the performance panel. ||| Performans panelinin konumu.
Panel background ||| Panel arka planı
Opacity of the panel background. ||| Panel arka planının opaklığı.
Truekeys for Vodka ||| Vodka için Truekeys
Panel colour ||| Panel rengi
Color of the panel background. ||| Panel arka planının rengi.
Frame time and 1% low ||| Kare süresi ve %1 düşük
Show frame time and 1% low in the small performance panel. ||| Küçük performans panelinde kare süresini ve %1 düşük değeri göster.
Start the game once to generate its title settings. ||| Başlık ayarlarını oluşturmak için oyunu bir kez başlatın.
Could not read settings: {0} ||| Ayarlar okunamadı: {0}
Turn on Windows HDR first. Applies at the next launch. ||| Önce Windows HDR'yi açın. Bir sonraki başlatmada uygulanır.
Enable HDR10 ||| HDR10'u etkinleştir
Game monitor ||| Oyun monitörü
Move the game window to this display after launch and use its HDR brightness values. ||| Başlatmadan sonra oyun penceresini bu ekrana taşı ve HDR parlaklık değerlerini kullan.
Peak luminance (nits) ||| Tepe parlaklık (nit)
HUD paper white (nits) ||| HUD kağıt beyazı (nit)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| Bu değeri Windows otomatik doldurur. Geçersiz kılmak için {0} ile {1} arasında bir değer kaydedin.
Use the current display value ||| Mevcut ekran değerini kullan
Could not save the monitor name: {0} ||| Monitör adı kaydedilemedi: {0}
{0} · Windows HDR on ||| {0} · Windows HDR açık
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · Windows HDR açık · Windows tepe {1} nit
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · Windows HDR açık · Windows tepe {1} nit · SDR beyaz {2} nit
{0} · Windows HDR on · Windows peak unavailable ||| {0} · Windows HDR açık · Windows tepe değeri kullanılamıyor
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · Windows HDR açık · Windows tepe değeri kullanılamıyor · SDR beyaz {1} nit
Enter a whole number from {0} to {1}. ||| {0} ile {1} arasında bir tam sayı girin.
Active streaming budget: {0} MB (package) ||| Etkin akış bütçesi: {0} MB (paket)
Active streaming budget: {0} MB (F10) ||| Etkin akış bütçesi: {0} MB (F10)
Active streaming budget: console default ||| Etkin akış bütçesi: konsol varsayılanı
The Series S and X scripts take their frame-rate cap from options.ini. ||| Series S ve X betikleri kare hızı sınırını options.ini dosyasından alır.
Package streaming budget (MB) ||| Paket akış bütçesi (MB)
Default uses the F10 streaming budget. ||| Varsayılan, F10 akış bütçesini kullanır.
Used when the package budget is default. Choose default to clear the F10 override. ||| Paket bütçesi varsayılan olduğunda kullanılır. F10 geçersiz kılmasını temizlemek için varsayılanı seçin.
The F10 streaming budget changed. Reopen settings. ||| F10 akış bütçesi değişti. Ayarları yeniden açın.
The installed launch.ps1 sets LARP_{0} to {1}. ||| Yüklü launch.ps1, LARP_{0} değerini {1} olarak ayarlar.
GPU memory budget (MiB) ||| GPU bellek bütçesi (MiB)
1 to 1048576. Leave blank for the system budget. ||| 1 ile 1048576 arası. Sistem bütçesi için boş bırakın.
Saved. ||| Kaydedildi.
The saved game monitor ||| Kaydedilen oyun monitörü
{0} (runner default) ||| {0} (runner varsayılanı)
{0} is unavailable. Using {1} until it reconnects. ||| {0} kullanılamıyor. Yeniden bağlanana kadar {1} kullanılıyor.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| Windows HDR ilk çıkışta ({0}) kapalıyken LarpCity v1.3.0 SDR'ye geri döner.
Larp (shader heap) ||| Larp (shader heap)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| Uygula, larp.exe'yi “{0}” profiline atar ve bu profili kullanan her uygulama için heap'i değiştirir.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| NVIDIA profili “{0}”. Değişiklikler bu profili kullanan her uygulamaya uygulanır.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| Uygula hem “{0}” hem “{1}” profilini günceller. Değişiklikler bu profillerden birini kullanan her uygulamaya uygulanır.
Move forward / Gas ||| İleri git / Gaz
Move backward / Brake ||| Geri git / Fren
Move left / Steer left ||| Sola git / Sola dön
Move right / Steer right ||| Sağa git / Sağa dön
Jump / Confirm (A) ||| Zıpla / Onayla (A)
Melee (X) ||| Yakın dövüş (X)
Crouch / Back (B) ||| Eğil / Geri (B)
Enter / Hijack (Y) ||| Gir / Araca el koy (Y)
Interact (D-pad Right) ||| Etkileşim (D-pad Sağ)
Weapon wheel (LB) ||| Silah çarkı (LB)
Cover / Next inventory (RB) ||| Siper / Sonraki envanter (RB)
Sprint / Horn (LS) ||| Koşu / Korna (LS)
Look behind (RS) ||| Arkaya bak (RS)
Focus / Special (LS+RS) ||| Odaklan / Özel (LS+RS)
Pause / Menu (Start) ||| Duraklat / Menü (Start)
Camera / View (Back) ||| Kamera / Görünüm (Back)
D-pad Up (Phone) ||| D-pad Yukarı (Telefon)
Shoot fallback (RT) ||| Yedek ateş (RT)
Aim fallback (LT) ||| Yedek nişan (LT)
Driving handbrake (A) ||| Sürüş el freni (A)
Mouse -> Right stick ||| Fare -> Sağ çubuk
Walk (hold) ||| Yürü (basılı tut)
Horn (in vehicle) ||| Korna (araçta)
Radio / vehicle menu (in vehicle) ||| Radyo / araç menüsü (araçta)
Headlights (in vehicle) ||| Farlar (araçta)
Puzzle drag: left stick (hold) ||| Bulmaca sürükleme: sol çubuk (basılı tut)
Puzzle drag: right stick (R icon) ||| Bulmaca sürükleme: sağ çubuk (R simgesi)
Aircraft: throttle up / climb ||| Uçak: gazı artır / yüksel
Aircraft: throttle down / descend ||| Uçak: gazı azalt / alçal
Aircraft: yaw left (X) ||| Uçak: sola yaw (X)
Aircraft: yaw right (B) ||| Uçak: sağa yaw (B)
Aircraft: pitch forward (nose down) ||| Uçak: öne pitch (burun aşağı)
Aircraft: pitch back (nose up) ||| Uçak: geriye pitch (burun yukarı)
Aircraft: roll left ||| Uçak: sola roll
Aircraft: roll right ||| Uçak: sağa roll
Aircraft: fire (RB) ||| Uçak: ateş (RB)
Aircraft: landing gear (L3) ||| Uçak: iniş takımı (L3)
Additional melee key (X) ||| Ek yakın dövüş tuşu (X)
Confirm (A) ||| Onayla (A)
Cancel (B) ||| İptal (B)
Pause (Start) ||| Duraklat (Start)
Map (Start) ||| Harita (Start)
Unknown controls profile. ||| Bilinmeyen kontrol profili.
This action accepts one key or mouse button. ||| Bu eylem tek bir tuş veya fare düğmesini kabul eder.
Bindings changed on disk. Reopen the settings and try again. ||| Tuş atamaları diskte değişti. Ayarları yeniden açıp tekrar deneyin.
Enter a recognized key, record a key or mouse button, or enter none. ||| Tanınan bir tuş girin, bir tuş veya fare düğmesi kaydedin ya da hiçbirini girmeyin.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| larp.exe için NVIDIA sürücü profilini değiştirir. Bir değişikliği uygularken Windows yönetici erişimi ister.
Reading NVIDIA driver profile... ||| NVIDIA sürücü profili okunuyor...
Current: {0} MiB ||| Mevcut: {0} MiB
Current: driver default (512 MiB) ||| Mevcut: sürücü varsayılanı (512 MiB)
Could not start LarpCity. ||| LarpCity başlatılamadı.
Choose the folder for FoxHound ||| FoxHound için klasör seçin
Choose the folder with your game files and victory.exe ||| Oyun dosyalarınızın ve victory.exe'nin bulunduğu klasörü seçin
Choose the new folder ||| Yeni klasörü seçin
{0} already exists in that folder. Remove it or pick another folder. ||| {0} bu klasörde zaten var. Kaldırın veya başka bir klasör seçin.
Choose the new folder for FoxHound ||| FoxHound için yeni klasörü seçin
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| Kontrolleri burada kaydetmek için LarpCity'yi kapatın veya oyunun F10 menüsünden değiştirin.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| Yüklü LarpCity sürümü değişti. Tuş atamalarını kaydetmeden önce ayarları yeniden açın.
Controls profile ||| Kontrol profili
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| Klasik PC ve Modern PC hazır ayarları uygular. Değiştirilmiş bir atamayı kaydetmek Özel moda geçirir ve diğer atamaları korur.
Enable mouse and keyboard ||| Fare ve klavyeyi etkinleştir
Mouse sensitivity ||| Fare hassasiyeti
Invert mouse Y axis ||| Fare Y eksenini ters çevir
Invert mouse wheel ||| Fare tekerleğini ters çevir
Auto-center the camera when driving ||| Sürerken kamerayı otomatik ortala
Keyboard driving ||| Klavye ile sürüş
Walking speed ||| Yürüme hızı
Left-click melee ||| Sol tıkla yakın dövüş
Aim-down-sights sensitivity ||| Nişan alma hassasiyeti
Stick drag range ||| Çubuk sürükleme aralığı
Mouse flight controls ||| Fare ile uçuş kontrolleri
The control changed on disk. Reopen settings. ||| Kontrol diskte değişti. Ayarları yeniden açın.
Used when Input mode is Auto. ||| Giriş modu Otomatik olduğunda kullanılır.
Enter {0} from {1} to {2}. ||| {1} ile {2} arasında {0} girin.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| Listelenen her tuş veya fare düğmesi bu eylemi tetikler. Alternatifleri virgülle ayırın.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} Temizlemek için hiçbirini girmeyin.
Replace ||| Değiştir
Record ||| Kaydet
Record a new binding. ||| Yeni bir atama kaydedin.
Add key ||| Tuş ekle
Keep the current bindings and record another. ||| Mevcut atamaları koru ve başka bir tane kaydet.
Revert edit ||| Düzenlemeyi geri al
Restore this binding’s last saved keys. ||| Bu atamanın son kaydedilen tuşlarını geri yükle.
Unsaved binding discarded. ||| Kaydedilmemiş atama silindi.
Press a key or mouse button. Esc cancels. ||| Bir tuşa veya fare düğmesine basın. Esc iptal eder.
Press input… ||| Girişe basın…
HDR10 output ||| HDR10 çıkışı
Load mods ||| Modları yükle
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| Oyun bir sonraki başlatmada Darner'ın mods klasöründeki tüm DLL'leri yükler. Bu klasörde yalnızca güvendiğiniz modları tutun.
Coming soon ||| Yakında
Runtime ||| Runtime
Default (the game's saved setting) ||| Varsayılan (oyunun kayıtlı ayarı)
•  Vodka (Inside of Launch page) ||| •  Vodka (Başlat sayfasının içinde)
•  Larpcity in Larp-CNF ||| •  Larp-CNF içinde Larpcity
•  Original CNF in Larp-CNF ||| •  Larp-CNF içinde Original CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-CNF içinde Larp-AMD
•  The UI will be completely changed and moved to a more modern UI. ||| •  Arayüz tamamen değiştirilip daha modern bir arayüze taşınacak.
•  Larp-dilih and Gimzzy runners will be added. ||| •  Larp-dilih ve Gimzzy runner'ları eklenecek.
Vodka Save folder ||| Vodka kayıt klasörü
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. Başlık kimliği her bilgisayarda farklıdır, bu yüzden başlatıcı bunu sizin için bulur. Klasör burada değiştirilemez.
Show Runners Name: OFF ||| Runner Adını Göster: KAPALI
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png oyun klasöründe bulunamadı.
Vodka (Inside of Launch page) ||| Vodka (Başlat sayfasının içinde)
Larpcity in Larp-CNF ||| Larp-CNF içinde Larpcity
Original CNF in Larp-CNF ||| Larp-CNF içinde Original CNF
Larp-AMD in Larp-CNF ||| Larp-CNF içinde Larp-AMD
The UI will be completely changed and moved to a more modern UI. ||| Arayüz tamamen değiştirilip daha modern bir arayüze taşınacak.
Larp-dilih and Gimzzy runners will be added. ||| Larp-dilih ve Gimzzy runner'ları eklenecek.
Error fix ||| Hata düzeltmesi
Română ||| Română
Install Experimental ||| Deneysel Sürümü Kur
The latest commit of the development branch. May be unstable. ||| Geliştirme dalının en son commit'i. Kararsız olabilir.
Vodka's data folder (not set) ||| Vodka veri klasörü (ayarlanmadı)
{0}: no saves folder found. ||| {0}: kayıt klasörü bulunamadı.
{0} has not changed since the last backup. ||| {0} son yedeklemeden beri değişmedi.
{0} is being written by the game. The next check tries again. ||| {0} oyun tarafından yazılıyor. Bir sonraki kontrolde tekrar denenecek.
{0}: the saves folder is empty. ||| {0}: kayıt klasörü boş.
Backed up {0}: {1}, {2}. ||| {0} yedeklendi: {1}, {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| {0} yedeklendi: {1}, {2}. En eski yedek yer açtı.
Backed up {0}. ||| {0} yedeklendi.
Backed up {0}. The oldest backup made room. ||| {0} yedeklendi. En eski yedek yer açtı.
{0} is already backed up ({1}). ||| {0} zaten yedeklendi ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| Tüm {n0} yuva kilitli. Yer açmak için bir yedeğin kilidini açın veya silin.
No saves found yet. ||| Henüz kayıt bulunamadı.
{0}: automatic backup failed: {1} ||| {0}: otomatik yedekleme başarısız: {1}
A backup is running. Try again in a moment. ||| Bir yedekleme çalışıyor. Birazdan tekrar deneyin.
{0} (launcher started): {1} ||| {0} (başlatıcı başlatıldı): {1}
{0} (game closed): {1} ||| {0} (oyun kapatıldı): {1}
{0} (turned on): {1} ||| {0} (açıldı): {1}
{0} (every {n1} min): {2} ||| {0} (her {n1} dakikada): {2}
Automatic backup ||| Otomatik yedekleme
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| Her runner'da en iyi kaydı (en çok hikaye ilerlemesi veya en yeni olan; bkz. En iyi kayıt) arar ve {n0} yedek yuvasından birinde tutar. Başlatıcı açıldığında, birkaç dakikada bir ve bir oyun kapandığında çalışır. Değişmemiş bir kayıt iki kez yedeklenmez; yuvalar dolduğunda kilitli olmayan en eski yedek yer açar.
Automatic backup: ON ||| Otomatik yedekleme: AÇIK
Automatic backup: OFF ||| Otomatik yedekleme: KAPALI
Most progress, then newest ||| En çok ilerleme, sonra en yeni
Newest, then most progress ||| En yeni, sonra en çok ilerleme
Only on start and after a game ||| Yalnızca başlatmada ve oyundan sonra
Every {n0} minutes ||| Her {n0} dakikada
Best save ||| En iyi kayıt
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Henüz kayıt bulunamadı. Bir runner başlatın ve oyunu bir kez kaydedin veya aşağıya bir klasör ekleyin.
Best save now: {0} · {1} · {2} · saved {3} ||| Şu anki en iyi kayıt: {0} · {1} · {2} · kaydedilme {3}
Back up best save now ||| En iyi kaydı şimdi yedekle
Backing up {0}... ||| {0} yedekleniyor...
Open backups folder ||| Yedekler klasörünü aç
Last check: {0} ||| Son kontrol: {0}
Add folder ||| Klasör ekle
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Başlatıcının bilmediği bir kayıt klasörü ekleyin, ör. başka bir sürücüdeki kopya
Saves found ||| Bulunan kayıtlar
No saves folder yet: {0}. ||| Henüz kayıt klasörü yok: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Bir runner ilk çalıştığında kayıt klasörünü (data\TITLE_ID\saves) oluşturur.
Added folder ||| Klasör eklendi
Could not read: {0} ||| Okunamadı: {0}
No saves folder found in {0} ||| {0} içinde kayıt klasörü bulunamadı
No save slots in this folder yet. ||| Bu klasörde henüz kayıt yuvası yok.
Last: {0} · {n1} save slot ||| Son: {0} · {n1} kayıt yuvası
Last: {0} · {n1} save slots ||| Son: {0} · {n1} kayıt yuvası
untitled ||| adsız
Restore ||| Geri yükle
Unlock ||| Kilidi aç
Lock ||| Kilitle
Manual ||| Elle
Locked ||| Kilitli
Put this save back into a runner's saves folder ||| Bu kaydı bir runner'ın kayıt klasörüne geri koy
Locked: this backup is kept when the slots fill up. ||| Kilitli: yuvalar dolduğunda bu yedek tutulur.
Unlocked: this backup can make room for newer ones. ||| Kilidi açık: bu yedek daha yeniler için yer açabilir.
Let the rotation delete this backup when the slots are full ||| Yuvalar dolduğunda döngünün bu yedeği silmesine izin ver
Keep this backup: the rotation never deletes a locked backup ||| Bu yedeği tut: döngü kilitli bir yedeği asla silmez
Empty slot ||| Boş yuva
Untitled save ||| Adsız kayıt
Saved in game {0} · backed up {1} · {2} ||| Oyunda kaydedildi {0} · yedeklendi {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| Oyunda kaydedildi {0} · yedeklendi {1} · {2} · Geri yüklemeden önce
backed up {0} · {1} ||| yedeklendi {0} · {1}
backed up {0} · {1} · Before restore ||| yedeklendi {0} · {1} · Geri yüklemeden önce
Delete the backup "{0}" from {1}? This cannot be undone. ||| "{0}" yedeği {1} konumundan silinsin mi? Bu işlem geri alınamaz.
Deleting... ||| Siliniyor...
Deleted the backup from {0}. ||| Yedek {0} konumundan silindi.
Restore this save into {0}? ||| Bu kayıt {0} içine geri yüklensin mi?
Restoring into {0}... ||| {0} içine geri yükleniyor...
Before restore ||| Geri yüklemeden önce
Restored "{0}" into {1}. {2} ||| "{0}" kaydı {1} içine geri yüklendi. {2}
Restore "{0}" into: ||| "{0}" kaydını şuraya geri yükle:
{0}  (where it came from) ||| {0}  (kaynağı)
Added "{0}" to {n1} Steam account(s). ||| "{0}" {n1} Steam hesabına eklendi.
Updated "{0}" in {n1} Steam account(s). ||| "{0}" {n1} Steam hesabında güncellendi.
Set the game first: its folder and game.exe. ||| Önce oyunu ayarlayın: klasörü ve game.exe.
Installed: version unknown. ||| Yüklü: sürüm bilinmiyor.
Installed: version unknown. Up to date. ||| Yüklü: sürüm bilinmiyor. Güncel.
Installed: {0}. Up to date. ||| Yüklü: {0}. Güncel.
Installed: version unknown. Newer version {0} is out: press Install. ||| Yüklü: sürüm bilinmiyor. Daha yeni {0} sürümü çıktı: Kur'a basın.
Installed: {0}. Newer version {1} is out: press Install. ||| Yüklü: {0}. Daha yeni {1} sürümü çıktı: Kur'a basın.
Not installed. ||| Yüklü değil.
Not installed. Latest version: {0}. ||| Yüklü değil. En son sürüm: {0}.
Could not open truekeys.ini: {0} ||| truekeys.ini açılamadı: {0}
Done. ||| Tamamlandı.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| VODKA'nın bindings.ini dosyası bulunamadığı için VODKA'nın klavye modu kapatılamadı. VODKA'yı bir kez başlatın, sonra truekeys'i yeniden kurun.
Could not change VODKA's bindings.ini: {0} ||| VODKA'nın bindings.ini dosyası değiştirilemedi: {0}
truekeys-installer.exe did not start. ||| truekeys-installer.exe başlamadı.
Graphics (settings.ini) ||| Grafik (settings.ini)
Draw distance ||| Çizim mesafesi
Crowd density ||| Kalabalık yoğunluğu
Traffic density ||| Trafik yoğunluğu
Install Kerosene ||| Kerosene'i Kur
Could not start the Kerosene script: {0} ||| Kerosene betiği başlatılamadı: {0}
Kerosene log ||| Kerosene günlüğü
Could not start the Kerosene script. ||| Kerosene betiği başlatılamadı.
Finished. ||| Bitti.
Downloading the newest Kerosene... ||| En yeni Kerosene indiriliyor...
Could not download Kerosene: {0} ||| Kerosene indirilemedi: {0}
Running the Kerosene installer... ||| Kerosene kurulumu çalıştırılıyor...
Delete Kerosene ||| Kerosene'i Sil
Remove Kerosene from {n0} mods folder(s)? ||| Kerosene {n0} mod klasöründen kaldırılsın mı?
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Kerosene.asi, ViceHook.dll ve larp yükleyicisi (xinput1_4.dll) silinir.
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| Kerosene klasörü (ayarlar, yer imleri, kıyafetler) korunur.
Removing Kerosene... ||| Kerosene kaldırılıyor...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| {n0} dosya kaldırıldı. Kerosene klasörü (ayarlar, yer imleri, kıyafetler) korundu.
Could not remove: ||| Kaldırılamadı:
Close the game and try again. ||| Oyunu kapatıp tekrar deneyin.
Removed. ||| Kaldırıldı.
Some files could not be removed. ||| Bazı dosyalar kaldırılamadı.
Running the Kerosene updater... ||| Kerosene güncelleyicisi çalıştırılıyor...
Install Menyoo DX12 ||| Menyoo DX12'yi Kur
1   Trainer (solo mod menu) ||| 1   Trainer (tek kişilik mod menüsü)
2   Online Co-Op (shared world) ||| 2   Online Co-Op (ortak dünya)
3   Both (Trainer + Online Co-Op) ||| 3   İkisi de (Trainer + Online Co-Op)
Install mode ||| Kurulum modu
Could not start the Menyoo installer: {0} ||| Menyoo kurucusu başlatılamadı: {0}
Menyoo DX12 log ||| Menyoo DX12 günlüğü
Could not start the installer. ||| Kurucu başlatılamadı.
Downloading the newest Menyoo DX12... ||| En yeni Menyoo DX12 indiriliyor...
Could not download Menyoo DX12: {0} ||| Menyoo DX12 indirilemedi: {0}
Running the Menyoo installer... ||| Menyoo kurucusu çalıştırılıyor...
Update Menyoo DX12 ||| Menyoo DX12'yi Güncelle
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 hiçbir runner'a yüklü değil. Önce Kur'u kullanın.
Running the Menyoo updater... ||| Menyoo güncelleyicisi çalıştırılıyor...
Delete Menyoo DX12 ||| Menyoo DX12'yi Sil
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 hiçbir runner'a yüklü değil.
Remove Menyoo DX12 from {0}? ||| Menyoo DX12 {0} konumundan kaldırılsın mı?
Running the Menyoo uninstaller... ||| Menyoo kaldırıcısı çalıştırılıyor...
Preparing the Menyoo package... ||| Menyoo paketi hazırlanıyor...
Opening the Co-Op firewall rule... ||| Co-Op güvenlik duvarı kuralı açılıyor...
Could not read the Custom Radio with Vise Mod release page: {0} ||| Custom Radio with Vise Mod sürüm sayfası okunamadı: {0}
Could not open the music folder: {0} ||| Müzik klasörü açılamadı: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| Custom Radio with Vise Mod şuradan kaldırılsın mı: {0}? Müziğiniz ve ayarlarınız korunur. VISE yüklü kalır. Önce oyunu kapatın.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| Kaldırmak için Custom Radio with Vise Mod kurucusu alınamadı: {0}
Remove Custom Radio with Vise Mod ||| Custom Radio with Vise Mod'u Kaldır
Running the Custom Radio with Vise Mod uninstaller... ||| Custom Radio with Vise Mod kaldırıcısı çalıştırılıyor...
Could not read the Custom Radio with Vise Mod releases: {0} ||| Custom Radio with Vise Mod sürümleri okunamadı: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| {0} içeren bir Custom Radio with Vise Mod sürümü bulunamadı.
Could not download Custom Radio with Vise Mod: {0} ||| Custom Radio with Vise Mod indirilemedi: {0}
Running the Custom Radio with Vise Mod installer... ||| Custom Radio with Vise Mod kurucusu çalıştırılıyor...
Could not start the Custom Radio with Vise Mod installer: {0} ||| Custom Radio with Vise Mod kurucusu başlatılamadı: {0}
Custom Radio with Vise Mod log ||| Custom Radio with Vise Mod günlüğü
Not installed. Click Install. ||| Yüklü değil. Kur'a tıklayın.
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| Yüklü: {0}. Runtime'da önce Direct3D Agility SDK'yı indirin, o zamana kadar Oyna kapalı kalır.
Installed: {0}. Set the Game Executable in Settings. ||| Yüklü: {0}. Ayarlarda Oyun Yürütülebilirini ayarlayın.
unknown ||| bilinmiyor
No stable release was found. ||| Kararlı bir sürüm bulunamadı.
No version was picked. ||| Bir sürüm seçilmedi.
Select MiniXS version ||| MiniXS sürümünü seçin
Up to date: {0} is the newest stable release. ||| Güncel: {0} en yeni kararlı sürüm.
Up to date: {0} is the newest release, pre-releases included. ||| Güncel: {0} en yeni sürüm, ön sürümler dahil.
New stable release: {0} -> {1}. Use Install to update. ||| Yeni kararlı sürüm: {0} -> {1}. Güncellemek için Kur'u kullanın.
New release: {0} -> {1}. Use Install to update. ||| Yeni sürüm: {0} -> {1}. Güncellemek için Kur'u kullanın.
Wait until MiniXS has finished. ||| MiniXS işlemi bitene kadar bekleyin.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| MiniXS için klasör seçin (içinde bir minixs klasörü oluşturulur)
Could not move the MiniXS folder: {0} ||| MiniXS klasörü taşınamadı: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| Vodka kaynağı indirilmemiş. Önce Vodka Kurulum Kaynağı menüsünden Kararlı Sürümü Kur'u seçin.
Download all ||| Tümünü indir
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| "Larp (shader heap)" NVIDIA sürücü profilini oluşturur. Bir kez, yönetici konsolundan çalıştırın.
NV-Profile did not start: {0} ||| NV-Profile başlamadı: {0}
MiniXS runtime ||| MiniXS runtime
Could not read the SumoNoir Achievements release page: {0} ||| SumoNoir Achievements sürüm sayfası okunamadı: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| Achievements.dll şuradan silinsin mi: {0}? Diğer modlara dokunulmaz. İlerlemeniz ve ayarlarınız korunur.
Could not read the SumoNoir Achievements releases: {0} ||| SumoNoir Achievements sürümleri okunamadı: {0}
Could not install SumoNoir Achievements: {0} ||| SumoNoir Achievements kurulamadı: {0}
Save Backup ||| Kayıt Yedeği
Resolution and the game's graphics settings. ||| Çözünürlük ve oyunun grafik ayarları.
Install Release ▾ ||| Sürümü Kur ▾
Choose a release ||| Bir sürüm seçin
Vodka - Nvidia Only ||| Vodka - Yalnızca Nvidia
Only for Nvidia ||| Yalnızca Nvidia
Experimental: Native PC renderer ||| Deneysel: Yerel PC oluşturucu
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| Vodka Continued 1.1.2 veya daha yenisi gerekir. HDR, Ray Reconstruction, FSR, XeSS ve modlar henüz bununla çalışmaz; bazı ekran kartlarında çöker. Başlamadan önce kayıtların yedeklenir.
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| DirectX 12 runner'ları için Trainer ve Online Co-Op menüsü. Kur, hangi runner için olduğunu sorar.
Custom Radio with Vise Mod ||| Custom Radio with Vise Mod
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| Radyo çarkına kendi istasyonunuzu ekler: yerel müzik, YouTube, Plex veya Spotify. Kur, seçilen her runner için yazarın kurucusunu çalıştırır (eksikse VISE de kurulur). Sil, müziğinizi, ayarlarınızı ve VISE'yi korur.
Downloads the newest Achievements.dll. ||| En yeni Achievements.dll'i indirir.
Find my game ||| Oyunumu bul
Show game name in Steam: OFF ||| Steam'de oyun adını göster: KAPALI
Show game name in Steam: ON ||| Steam'de oyun adını göster: AÇIK
Game name shown in Steam ||| Steam'de gösterilen oyun adı
Add your runner to steam ||| Runner'ınızı Steam'e ekleyin
Failed to delete Darner cache: ||| Darner önbelleği silinemedi:
Failed to delete pipeline cache: ||| Pipeline önbelleği silinemedi:
Re-Save brings back the saves from before Install for: ||| Yeniden Kaydet, şunlar için Kurulumdan önceki kayıtları geri getirir:
This deletes darner.exe and the whole folder ||| Bu işlem darner.exe'yi ve tüm klasörü siler
This deletes victory.exe and the whole folder ||| Bu işlem victory.exe'yi ve tüm klasörü siler
Back up saves ||| Kayıtları yedekle
Keyboard controls ||| Klavye kontrolleri
Runner folder ||| Runner klasörü
Saves folder ||| Kayıt klasörü
Stop game ||| Oyunu durdur
Use the rest of the launcher ||| Başlatıcının geri kalanını kullan
Game running ||| Oyun çalışıyor
Live log ||| Canlı günlük
While you play ||| Oynarken
Type here to answer a question from the runner, then press Enter. ||| Runner'ın sorusunu yanıtlamak için buraya yazın, sonra Enter'a basın.
Stopping… ||| Durduruluyor…
Return to game screen ||| Oyun ekranına dön
The game is not waiting for any input. ||| Oyun herhangi bir girdi beklemiyor.
Total play time ||| Toplam oynama süresi
That folder does not exist yet. ||| Bu klasör henüz yok.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| İpucu: oyun içinde oyunun kendi menüsü için F1'e basın. Burada yapılan ayarlar oyun bir sonraki başlatmada uygulanır.
Stop the running game before starting another one. ||| Başka bir oyun başlatmadan önce çalışan oyunu durdurun.
This game was already running, so its live log and input are not available here. ||| Bu oyun zaten çalışıyordu, bu yüzden canlı günlüğü ve girişi burada kullanılamıyor.
Could not stop the game. Close it from the game itself or Task Manager. ||| Oyun durdurulamadı. Oyunun kendisinden veya Görev Yöneticisi'nden kapatın.
Back up your progress, install saves and open the save folders. ||| İlerlemenizi yedekleyin, kayıtları kurun ve kayıt klasörlerini açın.
Trainers, menus and add-ons for your runners. ||| Runner'larınız için trainer'lar, menüler ve eklentiler.
Trainer ||| Trainer
About ||| Hakkında
Trainer and co-op menu ||| Trainer ve co-op menüsü
Radio ||| Radyo
Gameplay ||| Oynanış
The version you have, and when the launcher looks for a new one. ||| Sahip olduğunuz sürüm ve başlatıcının yeni bir sürümü ne zaman arayacağı.
Where your copy of the game is. Every runner reads it from here. ||| Oyun kopyanızın konumu. Her runner buradan okur.
Your own runners, their addresses and their launch options. ||| Kendi runner'larınız, adresleri ve başlatma seçenekleri.
What the launcher keeps on this PC, and how to free space. ||| Başlatıcının bu bilgisayarda tuttukları ve yer açma yolları.
Add the launcher to your Steam library. ||| Başlatıcıyı Steam kitaplığınıza ekleyin.
Language, size and how the launcher behaves. ||| Dil, boyut ve başlatıcının davranışı.
Now playing ||| Şimdi oynanıyor
Back to launcher ||| Başlatıcıya dön
This session ||| Bu oturum
Started ||| Başlangıç
Last save backup ||| Son kayıt yedeği
Shortcuts ||| Kısayollar
Session details ||| Oturum ayrıntıları
Play time by runner ||| Runner'a göre oynama süresi
Open game screen ||| Oyun ekranını aç
Play is locked until this game is closed. ||| Bu oyun kapatılana kadar Oyna kilitli.
Version ||| Sürüm
None yet ||| Henüz yok
Backup history ||| Yedek geçmişi
No backups yet ||| Henüz yedek yok
The first one appears here after a runner has saved the game. ||| Bir runner oyunu kaydettikten sonra ilki burada görünür.
Best save now ||| Şu anki en iyi kayıt
Copy path ||| Yolu kopyala
Copied ||| Kopyalandı
Installed: release {0} ||| Yüklü: sürüm {0}
Keeps your best save in {0} backup slots. ||| En iyi kaydınızı {0} yedek yuvasında tutar.
{0} of {1} ||| {0} / {1}
Check ||| Kontrol Et
Back up ||| Yedekle
Modmee Character Editor ||| Modmee Character Editor
Character editor ||| Karakter düzenleyici
Downloads the newest release. ||| En yeni sürümü indirir.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Yalnızca VISE modu ile çalışır. VISE yüklü değilse çalışmaz.
Edit your character in the game. Install asks which runner it is for. ||| Karakterinizi oyunda düzenleyin. Kur, hangi runner için olduğunu sorar.
Latest release: {0} ||| En son sürüm: {0}
Could not read latest version. ||| En son sürüm okunamadı.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Yüklü: sürüm {0} ({1}). Daha yeni bir sürüme güncelleyin veya başka birini seçin.
Continue ||| Devam
Which runner is Modmee Character Editor for? ||| Modmee Character Editor hangi runner için?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Tüm runner'larda çalışmayabilir. Vodka, Larpcity ve Original Larp'ta çalıştığı bilinir.
Fetching latest release... ||| En son sürüm alınıyor...
No zip asset found in latest release. ||| En son sürümde zip dosyası bulunamadı.
Fetching releases... ||| Sürümler alınıyor...
No releases found. ||| Hiç sürüm bulunamadı.
Installing... ||| Kuruluyor...
Ultimate Edition and Vice City Pack added in your game. ||| Ultimate Edition ve Vice City Pack oyununuza eklendi.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Ultimate Edition ve Vice City Pack mağaza kimliklerini Vodka'nın başlatma seçeneklerine (LARP_OWNED) ekler.
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Vodka için VarIable Weather Everywhere yüklüyken kapatıldı (Modlar sayfası).
Skip intro ||| Girişi atla
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| Hızlı Oyun kurulumundan sonra oyun görüntüsü burada gösterilecek.
Runner default ||| Runner varsayılanı
F10 streaming budget (MB) ||| F10 akış bütçesi (MB)
ready ||| hazır
Downloading... ||| İndiriliyor...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Bir sürüm seçin. Commit'i indirilir ve derlenir. Ön sürümler dahildir.
Install Source ▾ ||| Kurulum Kaynağı ▾
Update Source ▾ ||| Güncelleme Kaynağı ▾
Gimzzy - Based from Larp ||| Gimzzy - Larp temelli
Resolution the game starts with ||| Oyunun başladığı çözünürlük
Truekeys-Only for ||| Yalnızca Truekeys için
Update Release ▾ ||| Sürümü Güncelle ▾
(pre-release) ||| (ön sürüm)
New release available ||| Yeni sürüm mevcut
Move folder… ||| Klasörü taşı…
Move… ||| Taşı…
Open saves folder ||| Kayıt klasörünü aç
Use the launcher's own folder ||| Başlatıcının kendi klasörünü kullan
Open saves and mods folder ||| Kayıt ve mod klasörünü aç
Use another saves folder… ||| Başka bir kayıt klasörü kullan…
Move saves, cache and mods… ||| Kayıtları, önbelleği ve modları taşı…
Reset saves folder ||| Kayıt klasörünü sıfırla
Using your copy ||| Kopyanızı kullanıyor
Your copy is no longer there ||| Kopyanız artık yok
Installed in ||| Yüklü konum
Source downloaded, not built ||| Kaynak indirildi, derlenmedi
Already have it? ||| Zaten sahip misiniz?
Use the copy on your PC instead of downloading it again. ||| Bilgisayarınızdaki kopyayı yeniden indirmek yerine kullanın.
Find it for me ||| Benim için bul
Open ||| Aç
Manage ||| Yönet
Use a different copy… ||| Farklı bir kopya kullan…
Search this PC… ||| Bu bilgisayarda ara…
Stop using this copy ||| Bu kopyayı kullanmayı bırak
Searching your drives… ||| Sürücüleriniz aranıyor…
In use ||| Kullanımda
Use this ||| Bunu kullan
Searching ||| Aranıyor
Best ||| En iyi
Take this folder off the list. Nothing is deleted. ||| Bu klasörü listeden çıkarın. Hiçbir şey silinmez.
Choose a saves folder, a runner's data folder, or the runner folder ||| Bir kayıt klasörü, runner'ın veri klasörü veya runner klasörü seçin
Open release page ||| Sürüm sayfasını aç
Available ||| Mevcut
All ||| Tümü
Security ||| Güvenlik
Improved ||| Geliştirildi
Changed ||| Değişti
Refactored ||| Yeniden düzenlendi
Fixed ||| Düzeltildi
Removed ||| Kaldırıldı
This page is outside the launcher and opens in your web browser: ||| Bu sayfa başlatıcının dışında, web tarayıcınızda açılır:
Open it? ||| Açılsın mı?
Open in browser ||| Tarayıcıda aç
Unverified download ||| Doğrulanmamış indirme
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Bu .exe 32 bit bir program, oyun değil. Ayarlarda Oyun Klasörü içindeki game_scarlett_master.exe'yi seçin.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Oyun Exe başlatıcı veya bir runner'dır, oyun değil. Ayarlarda oyunun kendi .exe dosyasını seçin (genellikle game_scarlett_master.exe).
The runner does not recognise this game file ||| Runner bu oyun dosyasını tanımıyor
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| Ayarlarda Oyun Exe'yi kendi oyun dökümünüzdeki game_scarlett_master.exe olarak ayarlayın. Yamalı veya modlu exe, farklı bir oyun sürümü veya başlatıcının kendi exe'si çalışmaz. Doğru dosyaysa runner'ın kaynağını güncelleyip yeniden derleyin.
The game ran on the wrong graphics card or out of video memory ||| Oyun yanlış ekran kartında çalıştı veya video belleği yetersiz kaldı
Replacement shaders are missing ||| Yedek shader'lar eksik
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| Runner'ın dosyaları eksik. Yeniden kurun veya yeniden derleyin ve shader-replace klasörünü exe'sinin yanında tutun.
This graphics card or driver is not supported ||| Bu ekran kartı veya sürücü desteklenmiyor
The Direct3D runtime is too old ||| Direct3D runtime çok eski
The graphics driver reset (device removed) ||| Grafik sürücüsü sıfırlandı (aygıt kaldırıldı)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: sürücünün shader heap'ini artırın (Vodka: Runtime, sonra NVIDIA profili; LarpCity: Oyun Ayarları, Shader Heap). 12 GB veya daha az bellekli kartlarda Series S kullanın, grafik sürücüsünü güncelleyin ve overclock/undervolt ayarlarını kaldırın.
The AMD graphics driver crashed ||| AMD grafik sürücüsü çöktü
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| AMD sürücüsünü ve runner'ı güncelleyin, ardından runner'ın shader önbelleğini (Ayarlar, Depolama) silip tekrar başlatın.
The game crashed (access violation) ||| Oyun çöktü (erişim ihlali)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Runner'ı güncelleyin, modları kapatın, CPU ve grafik overclock'larını kaldırın ve Series S'i deneyin. Sorun devam ederse runner'ın crashes.log dosyasını runner'ın projesine gönderin.
This processor is missing an instruction the runner uses ||| Bu işlemci runner'ın kullandığı bir komutu desteklemiyor
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| CPU AVX2 gerektirir. Runner'ı kendiniz derlediyseniz RUSTFLAGS target-cpu=native ayarını temizleyip yeniden derleyin.
Installed {0} to {1}. ||| {0} dosyası {1} konumuna kuruldu.
Removed from {0}. ||| {0} konumundan kaldırıldı.
No {0} in {1}. ||| {1} içinde {0} yok.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| VarIable Weather Everywhere {0} konumundan silinsin mi? VarIableWeather.ini ayarları da silinir.
New Setup: {0} ||| Yeni Kurulum: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Runner: {0}. Güncellemeyi kontrol edin, sonra Series S veya Series X ile Oyna.
Install latest release ({0}) ||| En son sürümü kur ({0})
Reinstall latest release ({0}) ||| En son sürümü yeniden kur ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| {0} sürümü kurulu, ancak Oyunu Başlat oyunu kaynaktan derlenmiş olarak başlatır. Yeniden kullanmak için bir sürüm kurun.
Choose a {0} release to download: ||| İndirmek için bir {0} sürümü seçin:
{n0} of {n1} ||| {n0} / {n1}
{n0} of {n1} components ||| {n0} / {n1} bileşen
Use Pre-Settings ||| Ön Ayarları Kullan
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| AMD veya NVIDIA kartı için runtime dosyalarını, Ultimate Edition'ı, başlatma seçeneklerini ve oyun ayarlarını ayarlar.
The newest release whose tag starts with v. ||| Etiketi v ile başlayan en yeni sürüm.
Pick any release whose tag starts with v, from the list. ||| Listeden etiketi v ile başlayan herhangi bir sürümü seçin.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| Oyunun F10 menüsü: görüntü, ölçek büyütme, gecikme, ışın izleme ve diğerleri.
Hide this notice ||| Bu bildirimi gizle
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| Otomatik bulundu: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. Klasör burada değiştirilemez.
Larp More Better Save folder ||| Larp More Better Kayıt klasörü
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| worldsmith.dll'i seçtiğiniz runner'lara kurar: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp ve Larp-AMD. Original CNF dahil değildir. Not: Vodka ve Vodka-RDNA için mod yalnızca AmericasLauncher'dan başlatıldığında yüklenir.
Trading mod ||| Ticaret modu
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| Bu Hakkında bölümü Leonida Exchange'in ne olduğunu ve düğmelerinin ne yaptığını açıklar. Oyun için bir ticaret modudur; Kur, seçtiğiniz runner'a ekler, Güncelle kurulu kopyaları en yeni sürüme taşır ve Sil onu tekrar kaldırır. GitHub, kaynak kodu, sürüm notları ve hata raporlarıyla proje sayfasını açar; böylece kurmadan önce modun neyi değiştirdiğini okuyabilirsiniz.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Leonida Exchange 1.1.0'ı (VISE 0.6.0) seçtiğiniz runner'a kurar. Oyun derlemesi 1.0.2.1 gerekir. Yazarın uyumluluk listesinde VIctory - Bogdy yok, bu yüzden orada test edilmedi. Kurmadan veya silmeden önce oyunu kapatın.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Sil yalnızca başlatıcının kurduğu dosyaları kaldırır ve değiştirdiği dosyaları geri yükler. Kayıtlarınız ve LeonidaExchange.history korunur.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys bazı görevlerde çalışmaz ve bunları tamamlamanızı engelleyebilir. Mod yapımcıları bu sorunlar üzerinde çalışıyor.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo yanlış pozitif olarak virüs uyarısı verebilir. İndiremiyorsanız başka bir mod deneyin. Mod yapımcıları bu sorun üzerinde çalışıyor.
Add a mod: a zip, a .dll or a .asi ||| Mod ekleyin: zip, .dll veya .asi
VIctory - Bogdy Mods Folder ||| VIctory - Bogdy Mods Klasörü
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| Zip kendi düzenini korur: içindeki mods klasörü buraya gider, diğer her şey victory-amd.exe'nin yanına gider. .dll buraya, .asi oyunun yanına gider. Veri klasörüne bir mod hiçbir zaman yazmaz.
Launcher settings ||| Başlatıcı ayarları
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| Sahip olduğunuz sürüm, başlatıcının yeni sürümü ne zaman aradığı, oyunun konumu ve her runner'ın başlatma seçenekleri.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| Açıkken başlatıcı her başlatıldığında ekranı kaplayacak şekilde açılır. Normal bir pencerede açmak için kapatın.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (kumandada basılı tutun
, then press ||| , sonra
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| ye basın. Kur, bunu hangi runner'lara koyacağınızı sorar. Yalnızca yüklü runner'lar seçilebilir. Kurucu, en yeni VISE sürümündeki VISE'nin kendi Install-VISE.cmd dosyasıdır ve vise.ini ile ayarlarınızı korur.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; F7 başka bir modla çakışıyorsa, menyooStuff\menyooConfig.ini içindeki open_key değerini değiştirin.
Americas Launcher ||| Americas Launcher
Build commit ||| Derleme commit'i
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| Karakter düzenleyici: karakterinizin vücut, yüz ve kıyafet gibi görünümünü oyunda değiştirin. Kur, hangi runner için olduğunu sorar. Düzenleyiciyi oyunda şu tuşla açın:
Checks whether a newer release is available. ||| Daha yeni bir sürüm olup olmadığını kontrol eder.
Console ||| KONSOL
Copy ||| Kopyala
D-pad Right ||| D-pad sağ
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Sil, VISE dosyalarını runner'lardan kaldırır. VISE kullanan modlar (Custom Radio, Leonida Exchange, Ober Driver, Portwatch modları) VISE tekrar kurulana kadar çalışmaz.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| Başka bir klavye ve fare modu (ör. Truekeys) ile birlikte kullanmayın. Aynı kontrolleri değiştirirler ve çakışırlar.
Download the runtime files next to the game exe. ||| Runtime dosyalarını oyunun exe'sinin yanına indirin.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| Darner için kurulum sırasında sorulduğunda modları etkinleştirin. Ayrıca Oyun Ayarları → Diğer ayarlar → Araçlar altında Modları yükle seçeneğini değiştirebilirsiniz.
Français ||| Français
Galego ||| Galego
Game Extension ||| Oyun Uzantısı
MK Trainer VI is a single-player trainer menu that opens inside the game: spawn and customise vehicles, teleport, change weapons, police, money, weather and time, control the radio and see ESP information. It works with keyboard and controller. Install copies mktrainervi.dll into the mods folder of each runner you choose. Restart the game, then press F11 (on a controller, RB + D-pad Left). ||| MK Trainer VI, oyunun içinde açılan tek oyunculu bir trainer menüsüdür: araç çağırıp özelleştir, ışınlan, silahları, polisi, parayı, havayı ve saati değiştir, radyoyu kontrol et ve ESP bilgilerini gör. Klavye ve kontrolcüyle çalışır. Kur, seçtiğin her runner'ın mods klasörüne mktrainervi.dll dosyasını kopyalar. Oyunu yeniden başlat, sonra F11'e bas (kontrolcüde RB + D-pad Sol).
Single player only. Back up your saves before using a trainer. ||| Yalnızca tek oyunculu. Trainer kullanmadan önce kayıtlarını yedekle.
VR Mod shows the game in a VR headset: the camera follows your head, and you can aim and drive with the headset controllers. It is made for Meta Quest 3 with Virtual Desktop (VDXR as the OpenXR runtime); other headsets are untested. Install copies the mod files into the mods folder of each runner you choose. Connect the headset before you start the game. With NumLock on, Numpad0 turns VR on or off, Numpad5 recenters and Ctrl+Alt+M opens the VR menu. ||| VR Mod oyunu bir VR gözlüğünde gösterir: kamera kafanı takip eder, gözlüğün kontrolcüleriyle nişan alıp araç sürebilirsin. Virtual Desktop kullanan Meta Quest 3 için yapılmıştır (OpenXR runtime olarak VDXR); diğer gözlükler denenmemiştir. Kur, mod dosyalarını seçtiğin her runner'ın mods klasörüne kopyalar. Oyunu başlatmadan önce gözlüğü bağla. NumLock açıkken Numpad0 VR'ı açıp kapatır, Numpad5 ortalar, Ctrl+Alt+M VR menüsünü açar.
Experimental, expect crashes. Needs game build 1.0.2.1. Turn frame generation and HDR off (F10). The author supports larp and VODKA; other runners are not tested by the author. ||| Deneyseldir, çökmeler olabilir. Oyunun 1.0.2.1 sürümü gerekir. Kare üretimini ve HDR'ı kapat (F10). Yapımcı larp ve VODKA'yı destekliyor; diğer runner'ları denememiştir.
Sawgrass is an unofficial fan-made multiplayer platform. Its launcher lists servers: pick one and press Play, and it downloads and checks the files that server needs. Friends can join a server with its SG- code, and you can host your own on a Linux server. Install downloads SawgrassLauncher.exe and Launch opens it. You need your own copy of the game that already reaches free roam. ||| Sawgrass, hayranların yaptığı resmi olmayan bir çok oyunculu platformdur. Başlatıcısı sunucuları listeler: birini seçip Play'e bas, sunucunun istediği dosyaları indirip kontrol eder. Arkadaşların SG- koduyla sunucuya katılabilir, kendi sunucunu bir Linux sunucuda barındırabilirsin. Kur, SawgrassLauncher.exe dosyasını indirir, Başlat onu açar. Serbest dolaşıma ulaşabilen kendi oyun kopyan gerekir.
Unofficial and early. The launcher updates itself. ||| Resmi değildir ve erken aşamadadır. Başlatıcı kendini günceller.
Multiplayer launcher ||| Çok oyunculu başlatıcı
Play in a VR headset ||| VR gözlüğünde oyna
Install mktrainervi.dll into: ||| mktrainervi.dll şuraya kurulsun:
Install the VR mod into: ||| VR mod şuraya kurulsun:
Delete mktrainervi.dll from: ||| mktrainervi.dll şuradan silinsin:
Delete the VR mod (your .toml settings are kept) from: ||| VR mod şuradan silinsin (.toml ayarların korunur):
Delete the Sawgrass launcher? Its own settings are kept. ||| Sawgrass başlatıcısı silinsin mi? Kendi ayarları korunur.
None of the supported runners is installed. ||| Desteklenen runner'ların hiçbiri kurulu değil.
Downloads the newest mktrainervi.dll. ||| En yeni mktrainervi.dll dosyasını indirir.
Choose a version to download: ||| İndirilecek sürümü seç:
A single-player superhero mod: levitate, fly at high speed, punch, use heat vision, and grab and throw people and cars. It is a VISE mod, so the runner needs Vise Mod first. Install opens the mod's own installer in a console window for each runner you choose; answer its questions there. In the game, M opens its menu (on a controller, RB + D-pad Up): choose Powers there, or press P to turn the powers on and off. Delete runs the mod's own remover. ||| Tek oyunculu bir süper kahraman modu: havada süzül, çok hızlı uç, yumruk at, ısı görüşü kullan, insanları ve arabaları tutup fırlat. Bir VISE modudur, bu yüzden önce runner'a Vise Mod kurulmalı. Kur, seçtiğin her runner için modun kendi kurucusunu konsol penceresinde açar; sorularını orada yanıtla. Oyunda menüsü M ile açılır (kontrolcüde RB + D-pad Yukarı): oradan Powers'ı seç ya da güçleri açıp kapatmak için P'ye bas. Silme tuşu modun kendi kaldırıcısını çalıştırır.
Single player only. Windows may ask whether to run the installer. ||| Yalnızca tek oyunculu. Windows kurucuyu çalıştırmak isteyip istemediğini sorabilir.
Works with: the runners Vise Mod supports ||| Uyumlu: Vise Mod'un desteklediği runner'lar
VISE is not installed. Install Vise Mod (Trainers group) into a runner first. ||| VISE yüklü değil. Önce bir runner'a Vise Mod (Trainers grubu) kur.
Install the Superhero Mod into: ||| Superhero Mod şuraya kurulsun:
Real car brands ||| Gerçek araba markaları
Replaces the made-up car badges of the game with those of real brands, on traffic cars too, and 179 vehicles show their real names, in all 13 game languages. Your game files are not changed: the installer builds the mod from your game into the mods folder of each runner you choose, which takes a few minutes per runner. It opens in a console window; answer its questions there. Delete runs the mod's own remover. ||| Oyunun uydurma araba logolarını gerçek markalarınkiyle değiştirir (trafikteki arabalarda da) ve 179 araç gerçek adını gösterir, oyunun 13 dilinin hepsinde. Oyun dosyaların değişmez: kurucu, modu oyunundan üretip seçtiğin her runner'ın mods klasörüne koyar; runner başına birkaç dakika sürer. Konsol penceresinde açılır, sorularını orada yanıtla. Silme tuşu modun kendi kaldırıcısını çalıştırır.
Single player only. Needs game build 1.0.2.1 and about 3 GB of free space per runner. The program is not signed, so Windows may show a warning. ||| Yalnızca tek oyunculu. Oyunun 1.0.2.1 sürümü ve runner başına yaklaşık 3 GB boş alan gerekir. Program imzasız olduğu için Windows uyarı gösterebilir.
Real city brands ||| Gerçek şehir markaları
Replaces the made-up brands of the city with real ones on signs, shop fronts, gas stations and billboards, and turns Vice City and Leonida into Miami and Florida. Your game files are not changed: the installer builds the mod from your game into the mods folder of each runner you choose, which takes about ten minutes per runner. It opens in a console window; answer its questions there. For cars, add Real Car Logos. Delete runs the mod's own remover. ||| Şehrin uydurma markalarını tabelalarda, vitrinlerde, benzin istasyonlarında ve reklam panolarında gerçekleriyle değiştirir; Vice City ve Leonida, Miami ve Florida olur. Oyun dosyaların değişmez: kurucu, modu oyunundan üretip seçtiğin her runner'ın mods klasörüne koyar; runner başına yaklaşık on dakika sürer. Konsol penceresinde açılır, sorularını orada yanıtla. Arabalar için Real Car Logos'u ekle. Silme tuşu modun kendi kaldırıcısını çalıştırır.
Single player only. Needs game build 1.0.2.1 and about 12 GB of free space per runner. After installing, empty the runner's dstorage cache if it has one. The program is not signed, so Windows may show a warning. ||| Yalnızca tek oyunculu. Oyunun 1.0.2.1 sürümü ve runner başına yaklaşık 12 GB boş alan gerekir. Kurulumdan sonra runner'ın dstorage önbelleği varsa boşalt. Program imzasız olduğu için Windows uyarı gösterebilir.
Set the game folder (the one with game_scarlett_master.exe) in the launcher's settings first. ||| Önce launcher ayarlarından oyun klasörünü (game_scarlett_master.exe'nin olduğu klasör) seç.
PC Specific and Fixes ||| PC'ye Özel ve Düzeltmeler
Game folder ||| Oyun klasörü
Game settings ||| Oyun ayarları
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| Oyun içi GPS rotası ve mini harita yakınlaştırma
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene, desteklediği runner'lara oyun içi bir oynanış araçları menüsü ekleyen bir oynanış modudur. Kur, hangi runner için olduğunu sorar; Güncelle yüklü kopyaları en yeni sürüme taşır. Menüsünü oyunda şu tuşla açın:
Keybind settings ||| Tuş atama ayarları
LMB ||| LMB
Larp Based ||| Larp Tabanlı
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| Larp More Better Mod Klasörü
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| Series S veya Series X ile başlatın, runtime dosyalarını alın, kurun veya güncelleyin.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange, oyun için bir ticaret modudur. Kur, seçtiğiniz runner'a ekler, Güncelle yüklü kopyaları en yeni sürüme taşır, Sil ise onu kaldırır. GitHub, kaynak kodu, sürüm notları ve hata raporlarıyla proje sayfasını açar.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| VIctory ve larp runner'ları için modlar
Native keyboard and mouse ||| Yerel klavye ve fare
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| Oyun için yerel klavye ve fare. Tuşlar ve fare düğmeleri oyunun kendi eylemlerine gider; böylece her eylemin kendi tuşu olabilir, ekrandaki ipuçları bu tuşu gösterir ve fare kamerayı 1:1 döndürür. Ayrıca: araçlarda fare ile direksiyon, fareyle dokunduğunuz dokunmatik telefon ve spor salonu, bilardo ve balıkçılık gibi fare mini oyunları.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver bir VISE betiğidir. Önce runner'a Vise Mod yüklenmelidir.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver, telefondaki bir yolcu çağırma işidir. Ober Driver uygulamasında vardiyaya başlayın, bir alış ve varış noktası olan yolculuk tekliflerini kabul edin veya reddedin ve neredeyse her araçla yolcu taşıyın. Yolcular dışarıda bekler veya kapıdan çıkar, arabanıza kendileri gelir ve nasıl sürdüğünüze tepki verir. Ücret ve bahşişler BuckMe hesabınıza veya nakit olarak gider; istatistikler kayıt başına tutulur. Kur, betikleri seçtiğiniz her runner'a kopyalar. Güncellemeleri kontrol et en yeni sürümle karşılaştırır; Sil yalnızca Ober Driver dosyalarını kaldırır.
Open settings ||| Ayarları aç
Open the Larp More Better GitHub page in your browser. ||| Larp More Better GitHub sayfasını tarayıcınızda açın.
Other Runners ||| Diğer runner'lar
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart, VODKA'nın hikaye moduna bir mağaza ekler. Telefon uygulaması Pandakea kataloğundan araba, ev, işletme, tekne ve mobilya satar. Göz atmak ve satın almak için oyunda telefonu açın. Çevrimdışı çalışır, yalnızca hikaye modunda. Kur, modu Vodka'ya kopyalar. İlk kurulum tam paketi indirir; sonraki kurulum ve güncellemeler yalnızca DLL'i indirir.
Phone Apps ||| Telefon Uygulamaları
Pick a release from the list. ||| Listeden bir sürüm seçin.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| Bas
Remove JF PC Native Controls ||| JF PC Native Controls'ü Kaldır
Remove Ober Driver from the runners ||| Ober Driver'ı runner'lardan kaldır
Remove VISE from the runners ||| VISE'yi runner'lardan kaldır
Remove the ViceX files (only the ones ViceX added) ||| ViceX dosyalarını kaldır (yalnızca ViceX'in eklediklerini)
Remove x3GPS.dll (only the copy the launcher made) ||| x3GPS.dll'i kaldır (yalnızca başlatıcının oluşturduğu kopya)
Ride-hailing job ||| Yolcu çağırma işi
Runner ||| RUNNER
Shop mod ||| Mağaza modu
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| Oyunun grafik seçenekleri (çözünürlük, kare hızı, ölçek büyütücü ve daha fazlası).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| Larp More Better mod klasörü (%LOCALAPPDATA%\larp-more-better\mods). Larp More Better kurulduktan sonra gösterilir. Klasör burada değiştirilemez.
The newest release. ||| En yeni sürüm.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| DirectX 12 runner'ları için Trainer ve Online Co-Op menüsü. Araç ve karakter çağırın, oyuncu ve dünya seçeneklerini değiştirin ve co-op oturumlarında çevrimiçi birlikte oynayın. Kur, hangi runner için olduğunu sorar. Oyunda şu tuşla açın:
Trainer menu and script loader ||| Trainer menüsü ve betik yükleyici
Trainers ||| Trainer'lar
Update now ||| Şimdi güncelle
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| Sürüm: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX, GTA VI hikâye modu için ücretsiz bir trainer'dır: 12 dilde 438 seçenek, telemetri yok. Menüyü açmak için oyunda
in the game to open the menu. ||| tuşuna basın.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod, trainer menüsünün, Luau betiklerinin ve birçok modun üzerinde çalıştığı betik genişleticidir. Trainer menüsünü oyunda şu tuşla açın:
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI, oyun içinden açtığınız bir trainer menüsü ekler; oynarken açtığınız seçenekler vardır. Kur, worldsmith.dll'i indirir ve seçtiğiniz her runner'a kopyalar. Yalnızca yüklü runner'lar sunulur. Oyunu yeniden başlatın, ardından şuna basın:
for Darner, and ||| Darner için ve
for ReVIctory. ||| ReVIctory için.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy ve Original CNF için,
opens and closes its menu. Works on game build 1.0.2.1 only. ||| menüsünü açar ve kapatır. Yalnızca oyun derlemesi 1.0.2.1 ile çalışır.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| oynarken tuş menüsünü açmak için. Bir tuşa tıklayın, ardından yeni tuşa basın. Tuş atama ayarları, tuşların saklandığı native-bindings.ini dosyasını açar.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS, oyun içi GPS'i iyileştirir. Rotası mantıklı yolları kullanır, ters yönlü yollar dahil, ve işaretin daha iyi tarafına yönelir. En hızlıdan çok en kısa mesafeye göre planlar ve mini harita yakınlaştırmasını ayarlamanıza izin verir. Tuş:
Add JF PC Native Controls to which runner? ||| JF PC Native Controls hangi runner'a eklensin?
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| Ultimate Edition ve Vice City Pack mağaza kimliklerini başlatma seçeneklerine ekler (
Auto Save cannot replace a shared saves folder. ||| Otomatik Kayıt, paylaşılan bir kayıt klasörünün yerini alamaz.
Automatic backup: ||| Otomatik yedekleme:
CNF-Larp was copied to ||| CNF-Larp şuraya kopyalandı:
Check failed: ||| Kontrol başarısız:
Check the Custom Runner URL and source folder ||| Özel Runner URL'sini ve kaynak klasörünü kontrol edin
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| En yeni VIctory - Bogdy sürümünü yüklü olanla karşılaştırır. Hiçbir şey indirilmez.
Choose a VIctory - Bogdy mod ||| Bir VIctory - Bogdy modu seçin
Choose a VIctory - Bogdy release to install: ||| Kurmak için bir VIctory - Bogdy sürümü seçin:
Choose a release to install. ||| Kurmak için bir sürüm seçin.
Choose a release: ||| Bir sürüm seçin:
Choose the saves folder ||| Kayıt klasörünü seçin
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| Ekran kartınızı seçin. Runtime dosyaları, başlatma seçenekleri ve oyun ayarları buna göre ayarlanır.
Close any running game and wait for save or folder operations to finish before restoring. ||| Geri yüklemeden önce çalışan oyunu kapatın ve kayıt veya klasör işlemlerinin bitmesini bekleyin.
Close any running game and wait for save or folder operations to finish first. ||| Önce çalışan oyunu kapatın ve kayıt veya klasör işlemlerinin bitmesini bekleyin.
Close the game first, then install JF PC Native Controls. ||| Önce oyunu kapatın, sonra JF PC Native Controls'ü kurun.
Close the game first, then install PandaMart. ||| Önce oyunu kapatın, sonra PandaMart'ı kurun.
Close the game first, then remove JF PC Native Controls. ||| Önce oyunu kapatın, sonra JF PC Native Controls'ü kaldırın.
Close the game first, then remove PandaMart. ||| Önce oyunu kapatın, sonra PandaMart'ı kaldırın.
Cool Start failed: ||| Cool Start başarısız oldu:
Could not check for updates. See the log. ||| Güncellemeler kontrol edilemedi. Günlüğe bakın.
Could not check the release page: ||| Sürüm sayfası kontrol edilemedi:
Could not delete darner.exe: ||| darner.exe silinemedi:
Could not delete everything about ReVIctory: ||| ReVIctory ile ilgili her şey silinemedi:
Could not delete everything about darner: ||| darner ile ilgili her şey silinemedi:
Could not delete everything: ||| Her şey silinemedi:
Could not delete victory.exe: ||| victory.exe silinemedi:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Vodka veri klasörü belirlenemedi. Başlatma Seçeneklerinde LARP_DATA_DIR'i kontrol edin.
Could not download Custom Radio with Vise Mod: ||| Custom Radio with Vise Mod indirilemedi:
Could not download Kerosene: ||| Kerosene indirilemedi:
Could not download Menyoo DX12: ||| Menyoo DX12 indirilemedi:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| Vodka veri klasörü bulunamadı. Başlatma Seçeneklerinde LARP_DATA_DIR'i kontrol edin.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| Kaldırmak için Custom Radio with Vise Mod kurucusu alınamadı:
Could not install SumoNoir Achievements: ||| SumoNoir Achievements kurulamadı:
Could not install World Smith Trainer VI: ||| World Smith Trainer VI kurulamadı:
Could not load the other releases from the release page: ||| Sürüm sayfasındaki diğer sürümler yüklenemedi:
Could not load the saves list: ||| Kayıt listesi yüklenemedi:
Could not move CNF-Larp: ||| CNF-Larp taşınamadı:
Could not move everything: ||| Her şey taşınamadı:
Could not move the MiniXS folder: ||| MiniXS klasörü taşınamadı:
Could not move the Vodka folder: ||| Vodka klasörü taşınamadı:
Could not move the file: ||| Dosya taşınamadı:
Could not open browser: ||| Tarayıcı açılamadı:
Could not open native-bindings.ini: ||| native-bindings.ini açılamadı:
Could not open the file: ||| Dosya açılamadı:
Could not open the folder: ||| Klasör açılamadı:
Could not open the music folder: ||| Müzik klasörü açılamadı:
Could not open truekeys.ini: ||| truekeys.ini açılamadı:
Could not read local saves: ||| Yerel kayıtlar okunamadı:
Could not read settings: ||| Ayarlar okunamadı:
Could not read the Custom Radio with Vise Mod release page: ||| Custom Radio with Vise Mod sürüm sayfası okunamadı:
Could not read the Custom Radio with Vise Mod releases: ||| Custom Radio with Vise Mod sürümleri okunamadı:
Could not read the Ober Driver release page: ||| Ober Driver sürüm sayfası okunamadı:
Could not read the SumoNoir Achievements release page: ||| SumoNoir Achievements sürüm sayfası okunamadı:
Could not read the SumoNoir Achievements releases: ||| SumoNoir Achievements sürümleri okunamadı:
Could not read the VISE release page: ||| VISE sürüm sayfası okunamadı:
Could not read the World Smith Trainer VI release page: ||| World Smith Trainer VI sürüm sayfası okunamadı:
Could not read the World Smith Trainer VI releases: ||| World Smith Trainer VI sürümleri okunamadı:
Could not rename the folder to CNF-Larp: ||| Klasör CNF-Larp olarak yeniden adlandırılamadı:
Could not start darner.exe: ||| darner.exe başlatılamadı:
Could not start the Custom Radio with Vise Mod installer: ||| Custom Radio with Vise Mod kurucusu başlatılamadı:
Could not start the Kerosene script: ||| Kerosene betiği başlatılamadı:
Could not start the Menyoo installer: ||| Menyoo kurucusu başlatılamadı:
Delete Achievements.dll from: ||| Achievements.dll şuradan silinsin mi:
Delete everything in the mods folder of ||| Şunun mod klasöründeki her şeyi sil:
Delete failed: ||| Silme başarısız:
Delete worldsmith.dll from: ||| worldsmith.dll şuradan silinsin mi:
Download ||| İndir
Download the newest Stable or Experimental source and build it. ||| En yeni Kararlı veya Deneysel kaynağı indirin ve derleyin.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| Larp More Better için runtime dosyalarını indirin. "Tümünü indir", her dosyayı larp.exe'nin yanındaki bin klasörüne koyar.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| En yeni VIctory - Bogdy sürümünü indirir ve şuraya açar:
ERROR: ||| HATA:
Failed to delete FoxHound: ||| FoxHound silinemedi:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| Yalnızca ilk başlatmada: Vodka-RDNA, AMD kartınızda shader'ları derler. Bu yaklaşık 10 ila 25 dakika sürebilir ve yüklemeler yavaştır, bu yüzden kapatmayın.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub, bu PandaMart indirmesi için SHA-256 özeti vermedi, bu yüzden doğrulanamaz. Yine de kurulsun mu?
Input: ||| Girdi:
Install " ||| Kur "
Install Larp More Better first. ||| Önce Larp More Better'ı kurun.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| VISE'yi seçtiğiniz runner'lara kurun. Yüklü olmayan runner'lar seçilemez.
Install VIctory - Bogdy first (Install / Update). ||| Önce VIctory - Bogdy'yi kurun (Kur / Güncelle).
Install ViceX ||| ViceX'i Kur
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| Önce Vodka'yı kurun. PandaMart, vodka.exe'nin yanındaki mods klasörüne gider.
Install cancelled because a game, backup, or folder operation started while downloading. ||| İndirme sırasında bir oyun, yedekleme veya klasör işlemi başladığı için kurulum iptal edildi.
Install cancelled. ||| Kurulum iptal edildi.
Install did not finish. Check the log. ||| Kurulum tamamlanmadı. Günlüğe bakın.
Install failed: ||| Kurulum başarısız:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| Ober Driver betiğini seçtiğiniz runner'lara kurun. VISE 0.9.0 veya daha yeni olmayan runner'lar seçilemez.
Install x3GPS ||| x3GPS'i Kur
Installed (manual install). ||| Kuruldu (elle kurulum).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| Leonida Exchange kurulamadı:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| Tüm runner'larda çalışmayabilir. Vodka, Larpcity, Larp More Better ve Original Larp'ta çalıştığı bilinir.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile başlamadı:
NVIDIA driver profile ||| NVIDIA sürücü profili
NVIDIA profile command timed out. ||| NVIDIA profil komutu zaman aşımına uğradı.
NVIDIA profile query timed out. ||| NVIDIA profil sorgusu zaman aşımına uğradı.
NVIDIA profile… ||| NVIDIA profili…
NVIDIA shader heap unavailable. ||| NVIDIA shader heap kullanılamıyor.
New Setup: MiniXS ||| Yeni Kurulum: MiniXS
No Custom Radio with Vise Mod release with ||| Şununla birlikte Custom Radio with Vise Mod sürümü yok:
No ViceX release with a vX.Y.Z tag was found. ||| vX.Y.Z etiketli bir ViceX sürümü bulunamadı.
No release with a zip was found on the release page. ||| Sürüm sayfasında zip içeren bir sürüm bulunamadı.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| Hiçbir runner'da VISE 0.9.0 veya daha yeni yüklü değil. Önce VISE'yi kurun (Vise Mod kartı).
No saves folder yet: ||| Henüz kayıt klasörü yok:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| Henüz desteklenen bir runner yüklü değil. Önce Vodka, Vodka-RDNA, Larpcity, Larp More Better veya VIctory - Bogdy'yi kurun.
No supported runner was found on this computer. ||| Bu bilgisayarda desteklenen bir runner bulunamadı.
No verified saves folder is available for the selected runners. ||| Seçili runner'lar için doğrulanmış bir kayıt klasörü yok.
No x3GPS release with a vX.Y.Z tag was found. ||| vX.Y.Z etiketli bir x3GPS sürümü bulunamadı.
Not saved: ||| Kaydedilmedi:
Other mods in these runners still use VISE: ||| Bu runner'lardaki diğer modlar hâlâ VISE kullanıyor:
Output: ||| Çıktı:
Pre-Settings did not finish: ||| Ön Ayarlar tamamlanmadı:
PresentMon ||| PresentMon
Re-Save failed: ||| Yeniden Kaydet başarısız:
Re-Saved: ||| Yeniden kaydedildi:
Remove Leonida Exchange from: ||| Leonida Exchange şuradan kaldırılsın:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| PandaMart, VODKA'nın mods klasöründen kaldırılsın mı? DLL'i ve kataloğu silinir. pandamart.ini (ayarlarınız) ve kayıtlarınız korunur.
Removed the ViceX files. ||| ViceX dosyaları kaldırıldı.
Removed x3GPS. ||| x3GPS kaldırıldı.
Restore " ||| Geri yükle "
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| Seç
Select Modmee Version ||| Modmee Sürümünü Seç
Select Version - VIctory - Bogdy ||| Sürüm Seç - VIctory - Bogdy
Select version ||| Sürüm seç
Set your Game Folder in the launcher settings first. ||| Önce başlatıcı ayarlarında Oyun Klasörünü ayarlayın.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| Ön Ayarlar kuruluyor. NVIDIA profili uygulanıyor…
Setting up Pre-Settings. Downloading: ||| Ön Ayarlar kuruluyor. İndiriliyor:
Setting up Pre-Settings. Writing launch options… ||| Ön Ayarlar kuruluyor. Başlatma seçenekleri yazılıyor…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| Kurulum tamamlandı. Oyunu bir kez başlatın: grafik ayarları, oyun ayar dosyasını oluşturduğu anda yazılır.
Setup complete. You can start the game now. ||| Kurulum tamamlandı. Artık oyunu başlatabilirsiniz.
Shader Replace ||| Shader Değiştirme
Skipped ||| Atlandı
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| Bu runner için hâlâ bir şey çalışıyor. Bitene kadar bekleyin veya sayfasındaki oyunu durdurun.
That runner no longer has a saves folder. ||| Bu runner'ın artık kayıt klasörü yok.
The Vodka folder was moved to: ||| Vodka klasörü şuraya taşındı:
The game's settings file is not there yet. Run Configure and start the game once. ||| Oyunun ayar dosyası henüz yok. Configure'ı çalıştırın ve oyunu bir kez başlatın.
The previous shared saves were kept at ||| Önceki paylaşılan kayıtlar şurada tutuldu:
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| Runtime indirmesi tamamlanmadı. Başka hiçbir şey değiştirilmedi. Günlüğe bakın, sonra tekrar deneyin.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| Oyunun F10 menüsüyle aynı seçenekler. Değişiklikler hemen kaydedilir; oyun bunları başlatıldığında okur.
The save folder is gone. Start the game once, then press Refresh. ||| Kayıt klasörü yok. Oyunu bir kez başlatın, ardından Yenile'ye basın.
The settings file could not be read: ||| Ayar dosyası okunamadı:
The update is ready. It installs when the running install or game has finished. ||| Güncelleme hazır. Çalışan kurulum veya oyun bittiğinde kurulur.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Bu JF PC Native Controls sürümünde SHA-256 listesi yok, bu yüzden indirmesi doğrulanamaz. Yine de kurulsun mu?
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| Ön Ayarları Kullan -
Use Pre-Settings for AMD ||| AMD için Ön Ayarları Kullan
Use Pre-Settings for Nvidia ||| Nvidia için Ön Ayarları Kullan
VISE was not removed, because its installer could not be downloaded: ||| VISE kaldırılmadı, çünkü kurucusu indirilemedi:
ViceX is not installed for any runner. ||| ViceX hiçbir runner'a yüklü değil.
Vodka now uses ||| Vodka artık şunu kullanıyor:
Wait until LMB has finished. ||| LMB bitene kadar bekleyin.
Which runner is ViceX for? ||| ViceX hangi runner için?
Which runner is x3GPS for? ||| x3GPS hangi runner için?
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe, oyun dosyalarınızın ve oyunun exe'sinin bulunduğu klasöre indirilmelidir
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini, oyun modla ilk kez başladığında oluşturulur. Oyunu bir kez başlatın, kapatın, sonra bunu tekrar tıklayın.
x3GPS is not installed for any runner. ||| x3GPS hiçbir runner'a yüklü değil.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| Şununla çalışır: Darner, Larpcity (Topluluk), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| Şununla çalışır: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| Şununla çalışır: Vodka, Larpcity (Topluluk), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| Şununla çalışır: Vodka, Larpcity (Topluluk), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Şununla çalışır: Vodka, Larpcity (Topluluk), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| Şununla çalışır: Vodka, Vodka-RDNA, Larpcity (Topluluk), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| Şununla çalışır: Vodka, Vodka-RDNA, Larpcity (Topluluk), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| Şununla çalışır: Vodka, Vodka-RDNA, Larpcity (Topluluk), Larp More Better, VIctory - Bogdy. Yükle, bunlardan yüklü olan her birine ekler. Larpcity, Larp More Better ve VIctory - Bogdy için env.ini değiştirilir; kendi env.ini dosyanız env-old.ini olarak saklanır ve Sil ile geri konur.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| Şununla çalışır: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Topluluk), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| Şununla çalışır: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Topluluk), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| Şununla çalışır: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: güncellenecek kurulu bir çalıştırıcı bulunamadı.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| Vodka artık build temelli çalışmadığı için modlarınız silinmiştir. Modları Mods sayfasından tekrar indirin.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| Doğrudan oyuna, hiçbir şeye basmadan
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| Oyunun başlamadan önce beklediği iki basışı atlar: ACCOUNT PICKER / PLAYER başlangıç ekranını ve ardından gelecek "Controller Disconnected" mesajını. Oyun, shader derlemesinden doğrudan son kaydınızın yüklenmesine geçer.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| Hiçbir giriş gönderilmez veya taklit edilmez: mod, bir basışın yol açtığı oyunun kendi kodunu çalıştırır. Klavye, fare veya kumanda sonrasında her zamanki gibi çalışır.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| Uyumlu: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Oyunun kendi kodunu bellekte değiştirir, bu yüzden runner fark etmez. Kur, hangisinin alacağını sorar ve larp_skip_player_inputs.dll dosyasını onun mods klasörüne kopyalar. Yalnızca oyun sürümü 1.0.2.1: başka herhangi bir sürümde mod hiçbir şeyi değiştirmez.
Open log ||| Günlüğü aç
Remove Skip Player Inputs ||| Skip Player Inputs'u kaldır
Add Skip Player Inputs to which runner? ||| Skip Player Inputs hangi runner'a eklensin?
Close the game first, then install Skip Player Inputs. ||| Önce oyunu kapatın, ardından Skip Player Inputs'u kurun.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Bu Skip Player Inputs sürümünde SHA-256 listesi yok, bu yüzden indirme doğrulanamıyor. Yine de kurulsun mu?
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0}, {1} içine kuruldu. Bir sonraki başlatma doğrudan oyuna gider.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| Mod günlüğünü, oyun onunla ilk kez başladığında yazar. Oyunu bir kez başlatın, sonra buraya tekrar basın.
Could not open the log: {0} ||| Günlük açılamadı: {0}
Close the game first, then remove Skip Player Inputs. ||| Önce oyunu kapatın, ardından Skip Player Inputs'u kaldırın.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| Skip Player Inputs kaldırılsın mı? DLL'i, ona sahip her runner'dan silinir. Bir sonraki başlatmada başlangıç ekranı geri gelir.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| larp_skip_player_inputs.dll içeren bir Skip Player Inputs sürümü bulunamadı.
Get DLSS Runtime ||| DLSS Runtime'ı indir
Get FSR Runtime ||| FSR Runtime'ı indir
Get SDL3 (Controller Support) ||| SDL3'ü indir (Kontrolcü Desteği)
Downloading SDL3... ||| SDL3 indiriliyor...
SDL3.dll is in the Darner folder. ||| SDL3.dll Darner klasöründe.
SDL3 download failed. See the log. ||| SDL3 indirilemedi. Günlüğe bakın.
Download the DLSS, FSR and SDL3 files Darner can use. ||| Darner'ın kullanabileceği DLSS, FSR ve SDL3 dosyalarını indirin.
Graphics card ||| Ekran kartı
Move Runner folder to another location ||| Runner klasörünü başka bir konuma taşı
Check updates for all mods ||| Tüm modlar için güncellemeleri denetle
Update all mods ||| Tüm modları güncelle
Another mod is being installed or checked. Wait for it to finish. ||| Başka bir mod kuruluyor veya denetleniyor. Bitmesini bekleyin.
Close the game first, then update the mods. ||| Önce oyunu kapatın, ardından modları güncelleyin.
Checking {0}... ||| {0} denetleniyor...
Updating {0}... ||| {0} güncelleniyor...
Updates available: ||| Güncelleme var:
Updated: ||| Güncellendi:
Could not check or update: ||| Denetlenemedi veya güncellenemedi:
All installed mods are up to date. ||| Yüklü tüm modlar güncel.
Music in the game's radio ||| Oyunun radyosunda müzik
Real names and logos ||| Gerçek isimler ve logolar
Needs VISE 1.0.0 or newer and game build 1.0.2.1. The download is large. Pictures cannot load when the runner folder is on drive G:. ||| VISE 1.0.0 veya üstü ve oyun sürümü 1.0.2.1 gerekir. İndirme boyutu büyüktür. Runner klasörü G: sürücüsündeyse resimler yüklenemez.
Puts real brands on the things the game made up: real car, bike, boat, helicopter, gun and clothing names, real badges on 3D cars, and real clothes, shoes, team jerseys, drinks, snacks and ammo boxes. It is a VISE mod, so only runners with VISE installed are offered. Install copies it into the folder with vise_core.dll of each runner you pick, in a console window: press Enter when it is done. Your game files are not changed. Delete runs the mod's own uninstaller. ||| Oyunun uydurma markalarını gerçekleriyle değiştirir: gerçek araba, motosiklet, tekne, helikopter, silah ve kıyafet isimleri, 3D arabalarda gerçek logolar ve gerçek kıyafet, ayakkabı, takım forması, içecek, atıştırmalık ve mermi kutuları. Bir VISE modudur, bu yüzden yalnızca VISE kurulu runner'lar sunulur. Install, modu seçtiğiniz her runner'ın vise_core.dll bulunan klasörüne bir konsol penceresinde kurar: bitince Enter'a basın. Oyun dosyalarınız değiştirilmez. Silme, modun kendi kaldırıcısını çalıştırır.
No lamp star glare ||| Lambalarda yıldız parlaması yok
iPhone 18 Pro in game ||| Oyunda iPhone 18 Pro
Removes the ugly star-shaped glare around bright lamps. It is a single VISE script that is copied into the scripts folder of each runner you pick, and your game files are not changed. In game, press Ctrl+L to switch between: flares off (the default), lamp flares and halos off, flares, halos and bloom off, and the original look. Delete removes the script. ||| Parlak lambaların etrafındaki çirkin yıldız şeklindeki parlamayı kaldırır. Seçtiğiniz her runner'ın scripts klasörüne kopyalanan tek bir VISE scriptidir; oyun dosyalarınız değiştirilmez. Oyunda Ctrl+L ile modlar arasında geçiş yapın: parlamalar kapalı (varsayılan), lamba parlamaları ve haleler kapalı, parlama, hale ve bloom kapalı, ve orijinal görünüm. Silme, scripti kaldırır.
Turns the phone in GTA VI into a white iPhone 18 Pro: a new 3D model, an iOS home screen, official icons and screens for the apps, iPhone wallpapers and the Apple logo in shops. It is a VISE mod, so only runners with VISE installed are offered. Install copies it into the folder with vise_core.dll of each runner you pick, in a console window: press Enter when it is done. Your game files are not changed. Delete runs the mod's own uninstaller. ||| GTA VI'daki telefonu beyaz bir iPhone 18 Pro'ya dönüştürür: yeni 3D model, iOS ana ekranı, uygulamalar için resmi simgeler ve ekranlar, iPhone duvar kağıtları ve mağazalarda Apple logosu. Bir VISE modudur, bu yüzden yalnızca VISE kurulu runner'lar sunulur. Install, modu seçtiğiniz her runner'ın vise_core.dll bulunan klasörüne bir konsol penceresinde kurar: bitince Enter'a basın. Oyun dosyalarınız değiştirilmez. Silme, modun kendi kaldırıcısını çalıştırır.
Needs VISE 0.9 or newer. Turn it on or off with Ctrl+L while playing. ||| VISE 0.9 veya üstü gerekir. Oyun sırasında Ctrl+L ile açıp kapatın.
Needs game build 1.0.2.1 and VISE 1.0.0 or newer for the iOS home screen. Signal, Wi-Fi and battery are part of the wallpaper and do not change. ||| iOS ana ekranı için oyun sürümü 1.0.2.1 ve VISE 1.0.0 veya üstü gerekir. Sinyal, Wi-Fi ve pil duvar kağıdının parçasıdır, değişmez.
Snow in Leonida, F11 ||| Leonida'da kar, F11
Turns on the snow system the game has but never uses: roads, grass, roofs, trees and parked cars turn white, and rain falls as snow. Press F11 in game to turn the snow on or off. Nothing goes into your save or game files. Install copies VI-Snow.dll into the mods folder of each runner you choose. ||| Oyunda olan ama hiç kullanılmayan kar sistemini açar: yollar, çimenler, çatılar, ağaçlar ve park halindeki arabalar beyaza döner, yağmur kar olarak yağar. Karı açıp kapatmak için oyunda F11'e basın. Kaydınıza veya oyun dosyalarınıza hiçbir şey yazılmaz. Install, VI-Snow.dll dosyasını seçtiğiniz her runner'ın mods klasörüne kopyalar.
Key: F11. Works on game build 1.0.2.1 only. Distant fields can stay green, and falling flakes can look dark at night. ||| Tuş: F11. Yalnızca oyun sürümü 1.0.2.1'de çalışır. Uzaktaki tarlalar yeşil kalabilir, kar taneleri gece koyu görünebilir.
99 spots in every garage ||| Her garajda 99 yer
Expands every base garage to 99 spots and raises the limit of registered vehicles from 40 to 400 (one tower garage keeps its original size). It is a VISE mod: AllGarages99.asi is copied into the plugins folder of each runner you pick. It works by itself, with no key to press. Delete removes the file. ||| Tüm ana garajları 99 yere genişletir ve kayıtlı araç sınırını 40'tan 400'e çıkarır (bir kule garajı orijinal boyutunda kalır). Bir VISE modudur: AllGarages99.asi, seçtiğiniz her runner'ın plugins klasörüne kopyalanır. Kendiliğinden çalışır, tuşa basmanız gerekmez. Silme, dosyayı kaldırır.
Needs VISE 0.6.0 or newer. Back up your save before you install or delete it. Tested by its author with VODKA. ||| VISE 0.6.0 veya üstü gerekir. Kurmadan veya silmeden önce kaydınızı yedekleyin. Yazarı tarafından VODKA ile test edildi.
Call 911 from your phone ||| Telefondan 911'i arayın
Adds a 911 app to your phone in GTA VI: call the police, the fire department or an ambulance, and they drive to you and deal with what is happening around you. A Tow Truck contact sends a tow truck for your car or the nearest wreck. It is a VISE script that is copied with its sounds into the scripts folder of each runner you pick. Delete removes them. ||| GTA VI'daki telefonunuza bir 911 uygulaması ekler: polisi, itfaiyeyi veya ambulansı arayın; yanınıza gelip etrafınızda olanlarla ilgilenirler. Tow Truck kişisi, arabanız veya en yakın hurda için çekici gönderir. Sesleriyle birlikte seçtiğiniz her runner'ın scripts klasörüne kopyalanan bir VISE scriptidir. Silme, bunları kaldırır.
Needs VISE 0.9.0 or newer and game build 1.0.2.1. ||| VISE 0.9.0 veya üstü ve oyun sürümü 1.0.2.1 gerekir.
Back up your save first: without this mod the game may drop vehicles above its normal garage limit. ||| Önce kaydınızı yedekleyin: bu mod olmadan oyun, normal garaj sınırının üstündeki araçları silebilir.
Burning plane wrecks ||| Yanan uçak enkazları
Makes a crashed plane burn: a line of fire along the wreck and a tall black smoke column that stands for minutes, a slower fireball and effects you can see from far away. Helicopters too. Press Insert in game to open its menu and change the burn time and size. Install copies x3Inferno.dll into the mods folder of each runner you choose. Delete removes the DLL and keeps your x3inferno.ini settings. ||| Düşen uçağın yanmasını sağlar: enkaz boyunca bir ateş hattı, dakikalarca kalan uzun bir siyah duman sütunu, daha yavaş bir ateş topu ve uzaktan görülebilen efektler. Helikopterler de dahil. Menüsünü açıp yanma süresini ve boyutu değiştirmek için oyunda Insert'e basın. Install, x3Inferno.dll dosyasını seçtiğiniz her runner'ın mods klasörüne kopyalar. Silme, DLL'i kaldırır ve x3inferno.ini ayarlarınızı korur.
Key: Insert opens and closes the menu; arrows and Enter change it. Works on game build 1.0.2.1 only. ||| Tuş: Insert menüyü açıp kapatır; oklar ve Enter ile değiştirilir. Yalnızca oyun sürümü 1.0.2.1'de çalışır.
Homes, cars and businesses ||| Evler, arabalar ve işletmeler
Live in Vice City: buy homes, furniture, garages, businesses, cars, clothes and pets from the game's own phone, then live in them, with a career and an underworld. It is a VISE mod for the phone apps, so only runners with VISE installed are offered. Install runs the mod's own installer in a console window for each runner you pick: answer its questions and press Enter when it is done. Delete removes the mod and keeps what you own. ||| Vice City'de yaşayın: oyunun telefonundan ev, mobilya, garaj, işletme, araba, kıyafet ve evcil hayvan satın alıp onlarla yaşayın; kariyer ve yeraltı dünyası da var. Telefon uygulamaları için bir VISE modudur, bu yüzden yalnızca VISE kurulu runner'lar sunulur. Install, seçtiğiniz her runner için modun kendi kurucusunu bir konsol penceresinde çalıştırır: sorularını yanıtlayın ve bitince Enter'a basın. Silme, modu kaldırır ve sahip olduklarınızı korur.
Needs VISE 0.6 or newer (skip 0.9.0) and Microsoft Edge WebView2. The download is about 330 MB. Tested by its developer only on VODKA, larp-more-better and Tequila; other runners with VISE are offered but untested. ||| VISE 0.6 veya üstü (0.9.0 hariç) ve Microsoft Edge WebView2 gerekir. İndirme yaklaşık 330 MB. Geliştiricisi yalnızca VODKA, larp-more-better ve Tequila'da test etti; VISE kurulu diğer runner'lar da sunulur ama test edilmedi.
""";
}
