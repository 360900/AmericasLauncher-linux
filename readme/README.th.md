<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>เลี้ยงกาแฟผมสักแก้ว</b></a></h1>
<p align="center"><b>คุณสามารถเลี้ยงกาแฟผมเพื่อสนับสนุนและพัฒนา Americas Launcher ต่อไปได้ อย่าลืมว่า Launcher นี้ฟรี และจะฟรีตลอดไป!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">เลี้ยงเบียร์ผมสักแก้ว</a></h3>
<p align="center"><b>เกมรันบน Linux ได้แล้ว? ชนแก้ว! รอบต่อไปของเวอร์ชัน Linux คุณเลี้ยงนะ</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | [Français](README.fr.md) | **ไทย**

**Windows Build:** ✅ ใช้งานได้ &nbsp;·&nbsp;

**Linux Build:** 🚧 กำลังพัฒนา &nbsp;·&nbsp;

**Mac Build:** ✅ รองรับแล้ว ดูแลโดย [JzM1ckey](https://github.com/JzM1ckey): [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

## สารบัญ

- [ฟีเจอร์](#ฟีเจอร์)
- [วิธีใช้งาน](#วิธีใช้งาน)
  - [1. ตั้งค่าเกมของคุณ](#1-ตั้งค่าเกมของคุณ)
  - [2. เลือก runner](#2-เลือก-runner)
  - [3. ติดตั้ง (ดาวน์โหลดและ build) runner](#3-ติดตั้ง-ดาวน์โหลดและ-build-runner)
  - [4. เปิดเกม](#4-เปิดเกม)
  - [runner แต่ละตัวทำงานอย่างไร](#runner-แต่ละตัวทำงานอย่างไร)
  - [Custom Runner](#custom-runner)
  - [Quick Play บนหน้า Home](#quick-play-บนหน้า-home)
- [runner ที่รองรับ](#runner-ที่รองรับ)
- [สถานะการพอร์ต](#สถานะการพอร์ต)
- [การตั้งค่า](#การตั้งค่า)
- [ความต้องการของระบบ](#ความต้องการของระบบ)
- [การ build ตัว Launcher](#การ-build-ตัว-launcher)
- [การใช้งาน](#การใช้งาน)
- [การเพิ่ม runner](#การเพิ่ม-runner)
- [สัญญาอนุญาต](#สัญญาอนุญาต)
- [ข้อจำกัดความรับผิดชอบ](#ข้อจำกัดความรับผิดชอบ)

# Americas Launcher

Launcher สำหรับ Windows ยุคใหม่ ที่ช่วยตั้งค่า อัปเดต build และเปิดใช้งาน compatibility layer ของ Xbox Series X|S (GDK) บน Windows ให้โดยอัตโนมัติ พร้อมระบบติดตามความคืบหน้าของการพอร์ตแบบเรียลไทม์ในตัว

> โปรเจกต์นี้มีไว้สำหรับ **เกมที่คุณเป็นเจ้าของอย่างถูกกฎหมายเท่านั้น** โดยแตกไฟล์ไว้บนพีซีของคุณเอง Americas Launcher **ไม่ได้** รวม ดาวน์โหลด หรือแจกจ่ายเกม คีย์ หรือไฟล์ SDK ของเครื่องคอนโซลใด ๆ ทั้งสิ้น

![Americas Launcher - หน้า Home](../docs/images/home-view.png)


## ฟีเจอร์

- **UI ทันสมัย:** อินเทอร์เฟซโทนสีกรมท่าเข้มสไตล์ patriot ที่สะอาดตา พร้อมปุ่มควบคุมหน้าต่างแบบกำหนดเอง และการ์ด runner ให้เลือก 8 ใบ
- **ติดตั้ง / อัปเดตในคลิกเดียว:**
  - ตรวจสอบและติดตั้ง dependency ที่ขาดหายไปผ่าน `winget` โดยอัตโนมัติ (Git, Visual Studio C++ Build Tools, Rust)
  - clone และอัปเดต runner แต่ละตัวที่เป็นแบบซอร์สโค้ดด้วย `git` แล้วคอมไพล์บนเครื่องของคุณ ส่วน Leila และ Darner จะดาวน์โหลดไฟล์ exe ที่ build ไว้แล้วจากหน้า release ของโปรเจกต์นั้นแทน
  - แสดง commit hash ที่ติดตั้งอยู่ และตรวจสอบว่าต้นทาง (upstream) มีอัปเดตหรือไม่
- **หน้าต่าง Console ในตัว:** ข้อความระหว่าง build และอัปเดต runner จะแสดงในกล่อง log ของ launcher โดยตรง ไม่มีหน้าต่าง CMD แยกเด้งขึ้นมา
- **หยุดเกมได้ทุกเมื่อ:** ปุ่ม Launch จะเปลี่ยนเป็น **Stop Game** ทันทีที่คุณกด ปุ่มนี้จะปิดเกมและโปรเซส runner ที่ยังค้างทำงานอยู่เบื้องหลัง (เช่น `victory.exe`)
- **ตัวเลือก Xbox Series X / S:** ปุ่มใน Runner Settings ใช้เลือกรุ่นคอนโซลแยกตาม runner (VIctory fork: `--console series-x|series-s`; XCL: `XCL_DEVICE_TYPE`) จะแสดง "N/A" สำหรับ runner ที่ไม่มีตัวเลือกนี้ ทุก runner เริ่มต้นด้วยการปิด (OFF) ไว้ ให้เลือก X หรือ S เองหาก runner ต้องการ runner บางตัวใช้กับรุ่นใดรุ่นหนึ่งไม่ได้ หากเจอจอดำหรือเกมแครช ให้ลองอีกรุ่นหนึ่ง
- **หน้า Darner:** **Darner (Old Nvidia-VIctory)** มีหน้าของตัวเองใต้เมนู **Launch** ในแถบด้านข้าง แทนที่จะเป็นการ์ด runner ปุ่ม **Install** มีสองตัวเลือก: **Install last** ดาวน์โหลด `darner.exe` เวอร์ชันล่าสุดจาก[หน้า release](https://codefloe.com/TrustNo1/Darner/releases) ของ runner และ **Install old** แสดงรายการ release ก่อนหน้าให้คุณเลือก (เช่น เมื่อเวอร์ชันล่าสุดมีปัญหา) ทั้งสองแบบจะถามหาโฟลเดอร์ที่มีไฟล์เกมและ exe ของคุณก่อน **Check for updates** จะบอกว่ามีเวอร์ชันใหม่กว่าหรือไม่ **Play with Framegen** จะเริ่มเกม และข้อความ output (พร้อมช่องพิมพ์ input) จะแสดงใน log ของหน้านั้นเอง เมื่อเข้าเกมแล้ว กด **F1** เพื่อเปิดเมนูตั้งค่าของตัวเกม
- **ภาษา:** อังกฤษและรัสเซีย (Русский) เลือกได้จากกล่องใต้หมายเลขเวอร์ชันในแถบด้านข้าง ส่วน log และ release notes จะยังเป็นภาษาอังกฤษ
- **Home:** launcher จะเปิดที่หน้า Home โดยมี **Quick Play** อยู่ด้านซ้าย และ **Release Notes** (เปิดไว้เป็นค่าเริ่มต้น ยุบได้) อยู่ด้านขวา พร้อมรายการ **Planned / Future Updates** อยู่ใต้ Quick Play
- **ช่อง input ใน log:** log ของหน้า Launch และหน้า Nvidia จะมีช่องพิมพ์ input อยู่ด้านล่างเสมอ สำหรับพิมพ์ส่งไปยังเกมที่กำลังทำงานอยู่
- **Quick Play (Home):** ตั้งค่า runner เพียงครั้งเดียว (หน้าตั้งค่าจะเปิดเป็นป๊อปอัป) จากนั้นใช้ **Check Update / Update**, **Build** และ **Play** ได้เลย ปุ่มรูปเฟืองมี **Change Settings**, **New Setup** และ **Delete Setup**
- **Custom Runner:** **Settings > Custom Runners** ให้คุณเพิ่ม runner ของคุณเองได้สูงสุดสามตัว (**Custom Runner 1, 2 และ 3**) เพียงวาง URL ของ GitHub repository (ไม่ต้องมี `.git`) แล้ว launcher จะ clone, build และเปิดใช้งานให้เหมือน runner ตัวอื่น ๆ repository นั้นต้อง build แบบเดียวกับ VIctory fork (`cargo build --release`, `target\release\victory.exe`) เปลี่ยนชื่อได้ที่หน้า Launch โดยกดรูปดินสอบนการ์ด
- **Save และ Mods (runner ที่อิง Victory):** **Save** แสดงโฟลเดอร์เซฟของเกม (`%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves` ค้นหาให้อัตโนมัติ) และ **Mods** แสดง `%LOCALAPPDATA%\victory\mods` พร้อมสิ่งที่อยู่ข้างใน ทั้งสองปุ่มเพียงเปิดโฟลเดอร์ให้ดูเท่านั้น ไม่สามารถแก้ไขอะไรได้
- **XCL:** XCL รันเกมจากโฟลเดอร์ที่แตกไฟล์ไว้โดยตรง launcher จึงสั่ง `xcl.exe run "<Game Folder>"` และใช้ค่า Game Folder (ไม่ใช่ Game Executable) XCL ไม่แก้ไขโฟลเดอร์เกมเลย การเขียนไฟล์ทั้งหมดจะไปอยู่ใน overlay ในการเปิดครั้งแรก มันจะเตรียม shader ของเกมในหน้าต่างของตัวเองก่อนที่เกมจะปรากฏ ครั้งต่อ ๆ ไปจะใช้ cache นั้นซ้ำ XCL ต้องใช้ DXC จาก Windows SDK และ XGameRuntime ของระบบ และใช้ได้กับไฟล์เกมที่แตกไว้ซึ่งคุณเป็นเจ้าของเท่านั้น
- **ตัวเลือก GPU และการตั้งค่าที่แนะนำ:** ทุก runner เริ่มต้นด้วยการตั้งค่า GPU แบบปิด (OFF) เลือก **AMD** หรือ **Nvidia** ใน Runner Settings หากต้องการ launcher จะใช้ค่าที่โปรเจกต์ของ runner แต่ละตัวแนะนำสำหรับการ์ดจอนั้น (ใช้ค่าเดียวกันทั้งสองแบบหากโปรเจกต์ไม่ได้ระบุความแตกต่าง ตัวอย่างเช่น ReVIctory มีค่าแยกสำหรับ AMD และ Nvidia) **Settings > Recommended Settings** จะแสดงค่าเหล่านั้นและหน้าที่ของแต่ละค่า Launch Options ที่คุณตั้งเองจะมีผลเหนือกว่า และสามารถปิดค่าที่แนะนำได้
- **บันทึก output ของเกมลงไฟล์ log:** output ของเกมจะถูกเขียนลง `%LocalAppData%\AmericasLauncher\logs\game.log` และแสดงในกล่อง log เป็นชุด ๆ เพื่อไม่ให้ launcher ไปบล็อกการทำงานของเกม
- **แจ้งเตือนอัปเดต:** เมื่อเปิดโปรแกรม launcher จะตรวจหาอัปเดต และแสดง "- New Update available" ข้างชื่อโปรแกรม พร้อมจุดสีเหลืองข้างเมนู Settings
- **การตั้งค่าและการตรวจอัปเดตตัวเอง:** ตั้งค่า path ของ Game Folder และ Game Exe และตรวจดู GitHub Releases ว่ามี Americas Launcher เวอร์ชันใหม่กว่าหรือไม่ สวิตช์ **Auto Update** (ไม่บังคับ) จะติดตั้งเวอร์ชันใหม่ทันทีที่เปิด launcher โดยไม่ต้องกดอะไรเลย
- **สถานะการพอร์ตแบบเรียลไทม์:** ตัวติดตามในตัวที่ขับเคลื่อนโดย [Portwatch VI](https://portwatch-vi.xyz/)

หน้า **Nvidia - VIctory** (ใต้เมนู **Launch**):


## วิธีใช้งาน

ส่วนนี้อธิบายวิธีใช้ launcher ทีละขั้นตอน สำหรับผู้ที่ไม่เคยใช้มาก่อน

### 1. ตั้งค่าเกมของคุณ

1. เปิด **Settings** ในแถบด้านซ้าย
2. เลือก **Game Folder** (โฟลเดอร์ที่มีไฟล์เกมที่แตกไว้) และ **Game Executable** (`Game.exe`)

### 2. เลือก runner

*runner* คือโปรแกรมที่ใช้เริ่มเกมของคุณ ไปที่ **Launch** แล้วคลิกการ์ด runner ที่ต้องการ การ์ดที่เลือกจะถูกไฮไลต์ และทุกปุ่มบนหน้านั้นจะใช้ runner ตัวนี้

### 3. ติดตั้ง (ดาวน์โหลดและ build) runner

คลิก **Install / Update** บนหน้า Launch แล้ว launcher จะจัดการทุกอย่างให้:

- ตรวจสอบเครื่องมือที่ runner ต้องใช้ (Git, Visual Studio C++ Build Tools และ Rust) และติดตั้งตัวที่ขาดด้วย `winget` ครั้งแรกอาจใช้เวลาหลายนาที
- runner ส่วนใหญ่เป็น **โปรเจกต์แบบซอร์สโค้ด**: launcher จะดาวน์โหลดซอร์สโค้ดจาก GitHub หรือ Codefloe ด้วย `git` แล้ว **build** บนพีซีของคุณ คุณสามารถดูทุกขั้นตอนได้ในกล่อง log ด้านล่าง
- เมื่อเสร็จแล้ว การ์ดจะแสดงว่าติดตั้ง runner แล้ว และในภายหลังใช้ **Check Update / Update** เพื่อรับเวอร์ชันล่าสุด

### 4. เปิดเกม

คลิก **Launch Game** จะมีข้อความแจ้งสั้น ๆ ขึ้นมาก่อน คลิก **Stop Game** (ปุ่มเดียวกัน) เมื่อต้องการปิดเกม ในการเล่นครั้งแรก เกมจะสร้าง shader cache ดังนั้นการเปิดครั้งที่สองและสามจะลื่นขึ้น

### runner แต่ละตัวทำงานอย่างไร

runner ส่วนใหญ่ทำตามขั้นตอนข้างต้น แต่สี่ตัวนี้ทำงานต่างออกไป:

- **Darner (Old Nvidia-VIctory):** Darner มีหน้าของตัวเองใต้เมนู **Launch** แทนการ์ดปกติ
  - **Install last** ดาวน์โหลด `darner.exe` เวอร์ชันล่าสุดจาก[หน้า release บน Codefloe](https://codefloe.com/TrustNo1/Darner/releases) ส่วน **Install old** ให้คุณเลือก release ก่อนหน้า เช่น เมื่อเวอร์ชันล่าสุดมีปัญหา
  - ทั้งสองแบบจะถามหาโฟลเดอร์ที่มีไฟล์เกมของคุณก่อน
  - **Check for updates** จะบอกว่ามีเวอร์ชันใหม่กว่าหรือไม่
  - **Play with Framegen** เริ่มเกม output และช่องพิมพ์ input จะแสดงบนหน้านั้น
  - เมื่อเข้าเกมแล้ว กด **F1** เพื่อเปิดเมนูตั้งค่าของตัวเกม
- **FoxHound:** FoxHound ทำงานแยกเป็นโปรแกรมของตัวเอง เป็นหน้าย่อยของ **Launch** ไม่ใช่การ์ด runner
  - **Install** ดาวน์โหลดไฟล์ zip ของ FoxHound จาก release ล่าสุดและแตกไฟล์ให้
  - **Open FoxHound** เปิด `Foxhound.exe` ซึ่งมีหน้าต่างตั้งค่าของตัวเอง
  - ในเกม กด **F1** เพื่อเปิดการตั้งค่าของ FoxHound
- **Leila:** Leila ดาวน์โหลดมาเป็น `leila.exe` ที่พร้อมใช้งาน จึงไม่ต้อง build อะไร
  - ใช้ **Install last** (release ล่าสุด) หรือ **Install old** (เลือก release ก่อนหน้า) บนแท็บ Launch คุณจะเลือกโฟลเดอร์ที่จะวาง `leila.exe`
  - **Launch** เริ่ม `leila.exe` โดยไม่มีตัวเลือกเพิ่มเติม Leila จะตั้งค่าโฟลเดอร์เกมและการตั้งค่าต่าง ๆ เอง
  - ปุ่ม GPU และ Console ของ Leila ถูกปิดไว้และเปลี่ยนไม่ได้ เพราะ Leila ไม่ได้ใช้
- **XCL:** XCL รันเกมจากโฟลเดอร์เกมที่แตกไว้โดยตรง ไฟล์เกมจะไม่ถูกแก้ไขเลย การเปิดครั้งแรกจะเตรียม shader ของเกมในหน้าต่างของตัวเอง จึงใช้เวลานานกว่า ครั้งต่อ ๆ ไปจะเร็วขึ้น

### Custom Runner

คุณสามารถเพิ่ม runner ของคุณเองได้สูงสุดสามตัว (**Custom Runner 1, 2 และ 3**):

1. เปิด **Settings > Custom Runners**
2. วางที่อยู่ GitHub ของโปรเจกต์ (ไม่ต้องมี `.git`)
3. launcher จะดาวน์โหลด build และเปิดใช้งานให้เหมือน runner ตัวอื่น ๆ
4. หากต้องการตั้งชื่อเอง คลิกรูปดินสอบนการ์ดในหน้า Launch

โปรเจกต์ของคุณต้อง build แบบเดียวกับ VIctory fork คือ `cargo build --release` ซึ่งจะสร้าง `target\release\victory.exe` มิฉะนั้นการ build จะล้มเหลว

### Quick Play บนหน้า Home

หน้า **Home** จะเปิดขึ้นเป็นหน้าแรก และมี **Quick Play** อยู่ด้านซ้าย

1. คลิก **รูปเฟือง** ของ runner แล้วตั้งค่าเพียงครั้งเดียว หน้าตั้งค่าจะเปิดเป็นป๊อปอัป
2. หลังจากนั้นใช้สามปุ่มนี้:
   - **Check Update / Update** รับ runner เวอร์ชันล่าสุด
   - **Build** build ใหม่อีกครั้ง เช่น หลังจากอัปเดต
   - **Play** เริ่มเกมด้วย runner นั้น
3. ปุ่มรูปเฟืองยังมี **Change Settings**, **New Setup** (ตั้งค่า runner ใหม่ตั้งแต่ต้น) และ **Delete Setup** (ลบการตั้งค่าที่บันทึกไว้)

**Release Notes** อยู่ด้านขวาของหน้า Home และรายการ **Planned / Future Updates** อยู่ใต้ Quick Play

## runner ที่รองรับ

runner ถูกกำหนดค่าไว้ใน [`src/AmericasLauncher/Data/runners.json`](../src/AmericasLauncher/Data/runners.json) คลิกการ์ด runner ใดก็ได้บนหน้า **Launch** เพื่อสลับระหว่างกัน (runner ในตัวห้าตัว และช่อง Custom Runner สามช่อง) คอลัมน์ "Best with" คือคำแนะนำที่แสดงบนการ์ดแต่ละใบ

| Runner | พื้นฐานจาก | Best with | Repository |
|---|---|---|---|
| **XCL** | compatibility layer ของ Xbox Series แบบอิสระ | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Darner (Old Nvidia-VIctory)** | VIctory fork (Nvidia) | Nvidia | [TrustNo1/Darner](https://codefloe.com/TrustNo1/Darner) (Codefloe) |
| **CGBJ - Victory Based** | VIctory fork | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **ReVIctory** | VIctory fork (AMD RDNA 4) | Both | [ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| **Leila** | อิสระ (`leila.exe` ที่ build ไว้แล้ว ไม่ต้อง build) | Unknown | [tshadofr/Leila](https://github.com/tshadofr/Leila) |
| **Custom Runner 1 / 2 / 3** | repository ของคุณเอง (build แบบ VIctory fork) | Unknown | URL ของ GitHub ที่คุณกรอกใน **Settings > Custom Runners** |

runner เป็นโปรเจกต์ของบุคคลที่สามที่ launcher นำมา build จากซอร์สโค้ดบนพีซีของคุณ ควรตรวจสอบโค้ดของ runner ก่อนรัน รวมถึง Custom Runner ด้วย เพราะคุณเป็นผู้เลือก repository เอง จึงควรตรวจสอบโค้ดก่อน

## สถานะการพอร์ต

แท็บ **Port Status** ดึงข้อมูลแบบเรียลไทม์โดยตรงจาก **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)):

- **Overall progress · closest effort to playable:** แสดง build ที่นำอยู่ คะแนนรวมเป็นเปอร์เซ็นต์ ค่าเฉลี่ยของ 3 อันดับแรก ความคืบหน้าตาม milestone (`Groundwork` → `Exe runs` → `First frame` → `Main menu` → `In the world` → `Playable` → `Complete`) และสี่ด้านคุณภาพ (`Story progress`, `Rendering`, `Performance`, `Stability`)
- **What changed:** แสดงอัปเดตล่าสุดที่ติดตามไว้ และโปรเจกต์ใหม่ ๆ จากคอมมูนิตี้ที่เพิ่งค้นพบ

## การตั้งค่า

![Americas Launcher - การตั้งค่า](../docs/images/settings-view.png)

- **Game Folder และ Game Executable:** เลือกไดเรกทอรีเกมและไฟล์ `.exe` เพียงครั้งเดียว launcher จะจำไว้ให้อัตโนมัติ
- **Storage & Cache:** ดูพื้นที่ดิสก์ที่ runner แต่ละตัวที่ติดตั้งไว้ และ shader/pipeline cache ของ VIctory (`%LocalAppData%\victory\cache`) ใช้อยู่ และลบ runner ใดก็ได้หรือล้าง pipeline cache ได้ในคลิกเดียว
- **อัปเดตภายในแอป:** คลิก **Check for Updates** เพื่อตรวจสอบ GitHub Releases เมื่อมีเวอร์ชันใหม่ คลิก **Update Now** เพื่อดาวน์โหลด แตกไฟล์ และรีสตาร์ตเข้าสู่เวอร์ชันล่าสุดโดยอัตโนมัติ โดยไม่ต้องเข้าไปที่ GitHub

## ความต้องการของระบบ

- Windows 10/11 (64-bit) ที่มี [winget](https://learn.microsoft.com/windows/package-manager/) (App Installer)
- GPU ที่รองรับ D3D12 พร้อม Shader Model 6.6 และ mesh shader (XCL ยังต้องใช้ DXC จาก Windows SDK และ XGameRuntime ของระบบ)
- พื้นที่ดิสก์ว่างหลาย GB และการเชื่อมต่ออินเทอร์เน็ตสำหรับการตั้งค่าครั้งแรก (Visual Studio Build Tools และ Rust มีขนาดใหญ่)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) สำหรับ build launcher จากซอร์สโค้ด หรือใช้ release build แทน

## การ build ตัว Launcher

```powershell
git clone https://github.com/isaac-btw/AmericasLauncher.git
cd AmericasLauncher/src/AmericasLauncher
dotnet run
```

สร้าง release build:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## การใช้งาน

1. เปิด **Settings** จากแถบด้านซ้าย แล้วเลือก **Game Folder** และ **Game Executable** (`Game.exe`)
2. ไปที่ **Launch** แล้วคลิกการ์ด runner ที่ต้องการใช้
3. คลิก **Install / Update** เพื่อติดตั้ง dependency และ build runner ดูความคืบหน้าได้ในกล่อง log ด้านล่าง
4. คลิก **Launch Game** จะมีข้อความแจ้งสั้น ๆ ขึ้นมาก่อน *(เกมจะสะสม shader/pipeline cache ระหว่างที่คุณเล่น ดังนั้นการเล่นครั้งที่สองหรือสามจะลื่นขึ้น)* สำหรับ **XCL** การเปิดครั้งแรกจะเตรียม shader ของเกมในหน้าต่างของ XCL เองก่อนที่เกมจะปรากฏ และครั้งต่อ ๆ ไปจะใช้ cache นั้นซ้ำ
5. คลิก **Stop Game** (ปุ่มเดียวกัน) เมื่อใดก็ได้ที่ต้องการปิดเกม

การตั้งค่าของ launcher และซอร์สโค้ดของ runner ที่ build แล้วจะถูกเก็บไว้ใน `%LocalAppData%\AmericasLauncher\`

## การเพิ่ม runner

เพิ่มรายการลงใน `src/AmericasLauncher/Data/runners.json`:

```json
{
  "id": "example",
  "name": "Example",
  "gitUrl": "https://github.com/owner/repo.git",
  "dependencies": [
    { "name": "Git", "wingetId": "Git.Git", "check": "command:git" }
  ],
  "buildCommands": [ "cargo build --release" ],
  "exe": "target\\release\\example.exe",
  "launchArgs": "run \"{gameExe}\" --execute",
  "notes": "Optional text shown after a successful setup."
}
```

| ฟิลด์ | คำอธิบาย |
|---|---|
| `gitUrl` | repository ที่จะถูก clone ไปไว้ที่ `%LocalAppData%\AmericasLauncher\sources\<id>` |
| `dependencies` | แพ็กเกจ `winget` ที่จะติดตั้งหากยังไม่มี (`command:<exe>` หรือ `vsbuildtools`) |
| `buildCommands` | คำสั่งที่รันด้วย `cmd.exe` ภายในโฟลเดอร์ซอร์สโค้ด |
| `exe` | ไฟล์ executable ที่ build แล้ว โดยอ้างอิงจากโฟลเดอร์ซอร์สโค้ด |
| `recommended` | ค่าที่แนะนำแยกตามการ์ดจอ (ไม่บังคับ) (`amd`, `nvidia` หรือ `both`): รายการ `env` ที่มี `name`/`value`/`desc` และ `args` (ไม่บังคับ) |
| `launchArgs` | อาร์กิวเมนต์สำหรับ executable (`{gameFolder}` และ `{gameExe}` จะถูกแทนที่ให้อัตโนมัติ) |

## สัญญาอนุญาต

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`)

## ข้อจำกัดความรับผิดชอบ

Americas Launcher เป็นโปรเจกต์โอเพนซอร์สอิสระ และ **ไม่มีความเกี่ยวข้อง ความร่วมมือ การได้รับอนุญาต การรับรอง หรือการเชื่อมโยงใด ๆ ทั้งสิ้นกับ Grand Theft Auto (GTA), Rockstar Games หรือ Take-Two Interactive** และไม่มีความเกี่ยวข้องกับผู้พัฒนา XCL, VIctory หรือ Portwatch VI ด้วย โปรเจกต์เหล่านั้นพัฒนาแยกกันภายใต้สัญญาอนุญาตของตนเอง ไม่สนับสนุนการใช้เนื้อหาที่ละเมิดลิขสิทธิ์หรือรั่วไหล
