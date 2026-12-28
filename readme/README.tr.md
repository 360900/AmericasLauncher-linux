<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>BANA BİR KAHVE ISMARLA</b></a></h1>
<p align="center"><b>Americas Launcher'ı desteklemek ve geliştirmek için bana bir kahve ısmarlayabilirsiniz. Unutmayın, Launcher ücretsizdir ve her zaman ücretsiz kalacaktır!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">BANA BİR BİRA ISMARLA</a></h3>
<p align="center"><b>Oyun Linux'ta çalıştı mı? Şerefe! Linux sürümü için sıradaki tur sizden.</b></p>

[English](../README.md) | **Türkçe** | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md)

## İçindekiler

- [Özellikler](#özellikler)
- [Nasıl kullanılır](#nasıl-kullanılır)
  - [1. Oyununuzu ayarlayın](#1-oyununuzu-ayarlayın)
  - [2. Bir runner seçin](#2-bir-runner-seçin)
  - [3. Runner'ı kurun (indirin ve derleyin)](#3-runnerı-kurun-indirin-ve-derleyin)
  - [4. Oyunu başlatın](#4-oyunu-başlatın)
  - [Runner'lar nasıl çalışır?](#runnerlar-nasıl-çalışır)
  - [Özel runner'lar (Custom Runners)](#özel-runnerlar-custom-runners)
  - [Home ekranında Quick Play](#home-ekranında-quick-play)
- [Desteklenen Runnerlar](#desteklenen-runnerlar)
- [Kullanım](#kullanım)
- [Lisans](#lisans)

# Americas Launcher

Windows üzerinde Xbox Series X|S (GDK) uyumluluk katmanlarını otomatik olarak kuran, güncelleyen, derleyen ve başlatan modern bir Windows başlatıcısıdır — dahili canlı port ilerleme takibi içerir.

> Bu proje **yalnızca yasal olarak sahip olduğunuz**, kendi PC'nize çıkarılmış oyunlar içindir. Americas Launcher oyun, anahtar veya konsol SDK dosyalarını **içermez, indirmez veya dağıtmaz**.

![Americas Launcher - Home](../docs/images/home-view.png)


## Özellikler

- **Modern 720p Arayüz:** Özel pencere kontrollerine ve 8 seçilebilir runner kartına sahip koyu lacivert & patriot temalı arayüz.
- **Tek Tıkla Kurulum / Güncelleme:**
  - Eksik bağımlılıkları `winget` üzerinden otomatik kontrol edip kurar (Git, Visual Studio C++ Build Tools, Rust).
  - Her runner'ın kaynak reposunu `git` ile klonlar, günceller ve yerel olarak derler.
- **Entegre Konsol Çıktısı:** Runner çıktıları ve ön-başlatma shader/pipeline derleme logları doğrudan launcher içindeki log kutusuna akar.
- **Stop Game:** Başlat butonuna bastıktan sonra buton **Stop Game**'e dönüşür; pipeline derlemesi sırasında bile tıklayarak işlemi ve arka plandaki runner sürecini durdurabilirsiniz.
- **Runner Ayarları:** Her runner için ayrı **Pipeline**, **Xbox Series X/S** ve **Çözünürlük** (`540p`, `720p`, `1080p`, `2K`, `4K`) ayarları.
- **Canlı Port Durumu:** [Portwatch VI](https://portwatch-vi.xyz/) üzerinden canlı ilerleme takibi.
- **Custom Runner'lar:** **Settings > Custom Runners** ile kendi runner'ınızdan üçe kadar ekleyebilirsiniz (Custom Runner 1, 2 ve 3): bir GitHub repo adresini (`.git` olmadan) yapıştırın, launcher onu diğer runner'lar gibi klonlar, derler ve başlatır. Repo bir VIctory fork'u gibi derlenmelidir (`cargo build --release`, `target\release\victory.exe`). Launch sayfasında karttaki kalemle yeniden adlandırabilirsiniz.
- **Home:** launcher Home sayfasıyla açılır: **Quick Play** (runner'ı bir kez kurun, sonra Check Update, Build ve Play), Release Notes ve Planned / Future Updates listesi.
- **Nvidia - VIctory sayfası:** Launch altında kendi sayfası var: Install / Check for updates, Play with Framegen, DLSS ayarları, fare ve klavye, kendi log kutusu.
- **Save ve Mods (yalnızca Nvidia - VIctory):** oyunun kayıt klasörünü ve mods klasörünü (`%LOCALAPPDATA%\victory\mods`) gösterir ve açar.
- **Auto Update:** Settings'te açıksa yeni launcher sürümleri, hiçbir şeye tıklamadan açılışta kurulur.

## Nasıl kullanılır

Bu bölüm, launcher'ı daha önce hiç kullanmamış kişiler için adım adım neyi nasıl yapacağınızı anlatır.

### 1. Oyununuzu ayarlayın

1. Sol kenar çubuğundan **Settings** bölümünü açın.
2. **Game Folder** (paketi açılmış oyun dosyalarının bulunduğu klasör) ve **Game Executable** (`Game.exe`) seçin.

### 2. Bir runner seçin

*Runner*, oyununuzu başlatan programdır. **Launch** sekmesine gidin ve kullanmak istediğiniz runner kartına tıklayın. Seçilen kart vurgulanır ve bu sayfadaki tüm düğmeler onu kullanır.

### 3. Runner'ı kurun (indirin ve derleyin)

Launch sayfasında **Install / Update** düğmesine tıklayın. Launcher her şeyi sizin yerinize yapar:

- Runner'ın ihtiyaç duyduğu araçları (Git, Visual Studio C++ Build Tools ve Rust) kontrol eder, eksik olanları `winget` ile kurar. İlk seferde birkaç dakika sürebilir.
- Çoğu runner bir **kaynak kod projesidir**: launcher kodu `git` ile GitHub veya Codefloe'den indirir ve bilgisayarınızda **derler**. Her adımı alttaki günlük kutusunda izleyebilirsiniz.
- Bittiğinde kart, runner'ın kurulduğunu gösterir. Daha sonra **Check Update / Update** en yeni sürümü alır.

### 4. Oyunu başlatın

**Launch Game**'e tıklayın. Önce kısa bir bildirim çıkar. Oyunu kapatmak için **Stop Game** (aynı düğme) tıklayın. Oyunu ilk oynadığınızda shader önbelleği oluşturulur, bu yüzden ikinci ve üçüncü açılışlar daha akıcıdır.

### Runner'lar nasıl çalışır?

Çoğu runner yukarıdaki adımları izler. Şu dördü farklı çalışır:

- **Darner (Old Nvidia-VIctory):** Normal bir kart yerine **Launch** altında kendi sayfasına sahiptir.
  - **Install last**, en yeni `darner.exe` dosyasını [Codefloe sürümlerinden](https://codefloe.com/TrustNo1/Darner/releases) indirir. **Install old** daha eski bir sürüm seçmenizi sağlar; örneğin en yenisi sorun çıkarıyorsa.
  - İkisi de önce oyun dosyalarının klasörünü sorar.
  - **Check for updates** daha yeni bir sürüm olup olmadığını söyler.
  - **Play with Framegen** oyunu başlatır. Çıktısı ve bir giriş kutusu sayfada görünür.
  - Oyunun içindeyken oyunun kendi ayarlar menüsünü açmak için **F1** tuşuna basın.
- **FoxHound:** Ayrı bir program olarak kendi başına çalışır. Bir runner kartı değil, **Launch** altında bir alt sayfadır.
  - **Install**, en son sürümden FoxHound zip dosyasını indirir ve sizin için açar.
  - **Open FoxHound**, kendi ayarlar penceresi olan `Foxhound.exe` dosyasını başlatır.
  - Oyunda FoxHound ayarları için **F1** tuşuna basın.
- **Leila:** Hazır bir `leila.exe` olarak indirilir, bu yüzden hiçbir şey derlenmez.
  - Launch sekmesinde **Install last** (en yeni sürüm) veya **Install old** (eski bir sürüm seçin) kullanın. `leila.exe`'nin nereye konacağını siz seçersiniz.
  - **Launch**, `leila.exe` dosyasını ek seçenek olmadan başlatır. Leila kendi oyun klasörünü ve ayarlarını kendisi oluşturur.
  - Leila'nın GPU ve Console düğmeleri kapalıdır ve değiştirilemez, çünkü Leila bunları kullanmaz.
- **XCL:** Oyunu doğrudan paketi açılmış oyun klasöründen çalıştırır. Oyun dosyaları asla değiştirilmez. İlk başlatmada oyunun shader'ları kendi penceresinde hazırlanır, bu yüzden daha uzun sürer; sonraki başlatmalar daha hızlıdır.

### Özel runner'lar (Custom Runners)

En fazla üç kendi runner'ınızı ekleyebilirsiniz (**Custom Runner 1, 2 ve 3**):

1. **Settings > Custom Runners** bölümünü açın.
2. Projenin GitHub adresini yapıştırın (`.git` olmadan).
3. Launcher onu diğer runner'lar gibi indirir, derler ve başlatır.
4. Adını değiştirmek için Launch sayfasında kartındaki kaleme tıklayın.

Projeniz bir VIctory fork'u gibi derlenmelidir: `cargo build --release`, bu da `target\release\victory.exe` dosyasını oluşturur. Aksi halde derleme başarısız olur.

### Home ekranında Quick Play

**Home** ekranı ilk açılır ve solda **Quick Play** bulunur.

1. Runner'ın **dişli** simgesine tıklayıp bir kez ayarlayın. Ayarları açılır pencerede görünür.
2. Sonra üç düğmeyi kullanın:
   - **Check Update / Update** runner'ın en yeni sürümünü alır.
   - **Build** onu yeniden derler, örneğin bir güncellemeden sonra.
   - **Play** oyunu o runner ile başlatır.
3. Dişlide ayrıca **Change Settings**, **New Setup** (baştan yeniden kurun) ve **Delete Setup** (kayıtlı kurulumu silin) bulunur.

**Release Notes** Home'un sağında, **Planned / Future Updates** listesi ise Quick Play'in altındadır.

## Desteklenen Runnerlar

| Runner | Taban | En İyi GPU | Repo |
|---|---|---|---|
| **XCL** | Bağımsız Xbox Series uyumluluk katmanı | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | VIctory fork | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | VIctory fork | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | Orijinal VIctory uyumluluk katmanı | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | VIctory fork | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | VIctory fork (AvatarManz tabanlı) | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | VIctory fork | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | Kendi reponuz (VIctory fork gibi derlenir) | Unknown | Settings > Custom Runners'a girdiğiniz URL |

_Custom Runner'lar sizin eklediğiniz üçüncü taraf projelerdir; çalıştırmadan önce kodlarını inceleyin._

## Kullanım

1. Sol menüden **Settings**'i açın ve **Game Folder** ile **Game Executable** (`Game.exe`) yollarını seçin.
2. **Launch** sekmesine gidin ve kullanmak istediğiniz runner kartına tıklayın.
3. Bağımlılıkları kurmak ve runner'ı derlemek için **Install / Update** butonuna tıklayın.
4. **Launch Game** butonuna tıklayın. *(İlk kez shader/pipeline derlemesi birkaç dakika sürebilir.)*

## Lisans

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
