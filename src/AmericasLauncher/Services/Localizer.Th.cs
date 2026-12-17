// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// Thai UI translation.
public static partial class Localizer
{
    private const string ThData = """
- New Update available ||| - มีอัปเดตใหม่
Minimize ||| ย่อหน้าต่าง
Maximize / Restore ||| ขยาย / คืนขนาด
Close ||| ปิด
Github Page ||| หน้า GitHub
Home ||| หน้าหลัก
Launch ||| เปิดเกม
Save ||| เซฟเกม
Mods ||| ม็อด
Port Status ||| สถานะ Port
Runners ||| Runner
Settings ||| ตั้งค่า
Language ||| ภาษา
A new launcher update is available ||| มีอัปเดต Launcher ใหม่
Questions & Requests? ||| คำถามและข้อเสนอแนะ?
Collapse menu ||| ย่อเมนู
Expand menu ||| ขยายเมนู
General ||| ทั่วไป
Library ||| คลัง
More ||| เพิ่มเติม
Show runner pages ||| แสดงหน้ารันเนอร์
Hide runner pages ||| ซ่อนหน้ารันเนอร์
Latest ||| ล่าสุด
Contributors ||| ผู้ร่วมพัฒนา
release ||| รุ่น
releases ||| รุ่น
Newer ||| ใหม่กว่า
Older ||| เก่ากว่า
change ||| การเปลี่ยนแปลง
changes ||| การเปลี่ยนแปลง
areas ||| ส่วน
fix ||| การแก้ไข
fixes ||| การแก้ไข
Fix ||| แก้ไข
Click here ||| คลิกที่นี่
Rename this runner ||| เปลี่ยนชื่อ Runner
Launch options for this runner ||| ตัวเลือกการเปิดเกมของ Runner
Runner Status ||| สถานะ Runner
Please select a runner ||| โปรดเลือก Runner
Runner Settings ||| ตั้งค่า Runner
GPU: Off ||| GPU: ปิด
Console: OFF ||| คอนโซล: ปิด
Console: N/A ||| คอนโซล: ไม่รองรับ
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| เลือกการ์ดจอ (AMD, Nvidia หรือปิด) หากปิด จะไม่ใช้การตั้งค่าที่แนะนำ
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| คลิกเพื่อสลับระหว่าง Xbox Series X, Xbox Series S และปิด สำหรับ Runner นี้
↻  Update Source ||| ↻  อัปเดตซอร์สโค้ด
Download or update the runner's source with git. Nothing is built or run. ||| ดาวน์โหลดหรืออัปเดตซอร์สโค้ดของ Runner ผ่าน git โดยไม่คอมไพล์หรือเรียกใช้งาน
Install / Update ||| ติดตั้ง / อัปเดต
⚙  Build ||| ⚙  คอมไพล์
Build the source that is already downloaded. The source is not updated. ||| คอมไพล์ซอร์สโค้ดที่ดาวน์โหลดไว้แล้ว โดยไม่อัปเดตซอร์สโค้ด
▶  Launch Game ||| ▶  เปิดเกม
Ultrawide (native) ||| จอกว้างพิเศษ (ความละเอียดดั้งเดิม)
Start maximized ||| เริ่มโปรแกรมโดยขยายหน้าต่างใหญ่สุด
Emulator version: - ||| เวอร์ชันอีมูเลเตอร์: -
Emulator version: not installed ||| เวอร์ชันอีมูเลเตอร์: ยังไม่ได้ติดตั้ง
Emulator version: unknown ||| เวอร์ชันอีมูเลเตอร์: ไม่ทราบ
Emulator version: {0} ||| เวอร์ชันอีมูเลเตอร์: {0}
Source: {0} · not built yet ||| ซอร์สโค้ด: {0} · ยังไม่ได้คอมไพล์
Source: {0} · built: {1} ||| ซอร์สโค้ด: {0} · คอมไพล์แล้ว: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| ยังไม่ได้เลือกโฟลเดอร์เกมและไฟล์เปิดเกม โปรดเลือกในหน้าตั้งค่า
Send ||| ส่ง
Git is unavailable ||| ไม่สามารถใช้งาน Git ได้
Downloaded, not built ||| ดาวน์โหลดแล้ว แต่ยังไม่ได้คอมไพล์
Not installed ||| ยังไม่ได้ติดตั้ง
Checking for updates... ||| กำลังตรวจสอบอัปเดต...
Source newer than build ||| ซอร์สโค้ดใหม่กว่าเวอร์ชันที่คอมไพล์ไว้
Up to date ||| เป็นเวอร์ชันล่าสุด
New update available ||| มีอัปเดตใหม่
Could not check for updates ||| ไม่สามารถตรวจสอบอัปเดตได้
Best with Both ||| เหมาะกับทั้งสองค่าย
Best with AMD ||| เหมาะกับ AMD
Best with Nvidia ||| เหมาะกับ NVIDIA
Best with Unknown ||| ไม่ทราบการ์ดจอที่เหมาะสม
Custom GitHub Repository ||| คลังซอร์สโค้ด GitHub แบบกำหนดเอง
Green: Runner is installed and up to date. ||| สีเขียว: ติดตั้ง Runner แล้วและเป็นเวอร์ชันล่าสุด
Red: Runner repository was deleted or is no longer working. ||| สีแดง: คลังซอร์สโค้ดของ Runner ถูกลบหรือใช้งานไม่ได้แล้ว
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| สีเหลือง: มีซอร์สโค้ดใหม่ (อัปเดตซอร์สโค้ด) หรือดาวน์โหลดแล้วแต่ยังไม่ได้คอมไพล์ (คอมไพล์)
Yellow: Runner is installed, but an update is available. ||| สีเหลือง: ติดตั้ง Runner แล้ว แต่มีอัปเดตใหม่
Black: Runner is not built yet. ||| สีดำ: ยังไม่ได้คอมไพล์ Runner
Black: Runner is not installed yet. ||| สีดำ: ยังไม่ได้ติดตั้ง Runner
Welcome to Americas Launcher ||| ยินดีต้อนรับสู่ Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| ติดตั้ง Runner เลือกการตั้งค่า และเปิดเกมจากไฟล์เกมของคุณ Launcher นี้ใช้งานฟรีและจะฟรีตลอดไป
Quick Play ||| เล่นด่วน
Start setup ||| เริ่มตั้งค่า
Check Update ||| ตรวจสอบอัปเดต
Build ||| คอมไพล์
Play ||| เล่น
Update ||| อัปเดต
Quick Play settings ||| ตั้งค่าการเล่นด่วน
Change Settings ||| เปลี่ยนการตั้งค่า
New Setup ||| ตั้งค่าใหม่
Delete Setup ||| ลบการตั้งค่า
Planned / Future Updates ||| แผนการอัปเดตในอนาคต
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  จะเพิ่มภาษาให้ Launcher อีกในอนาคต (ปัจจุบันรองรับภาษาอังกฤษ รัสเซีย สเปน ฝรั่งเศส ตุรกี โปแลนด์ โปรตุเกส และจีนตัวย่อแล้ว)
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  จะเพิ่ม Runner Kelvaroq เมื่อผู้พัฒนาสร้างเสร็จและเผยแพร่แล้ว
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  จะรองรับการอัปเดต Runner และปรับ Launcher ให้ทันกับเวอร์ชันใหม่อยู่เสมอ
Release Notes ||| บันทึกการอัปเดต
Record run ||| บันทึกการทดสอบ
Frame count ||| จำนวนเฟรม
Slowest {0} · FPS ||| ช้าที่สุด {0} · FPS
Measure performance ||| วัดประสิทธิภาพ
Use the same route and settings. FPS is based on PresentMon intervals. ||| ใช้เส้นทางและการตั้งค่าเดียวกัน ค่า FPS คำนวณจากช่วงเวลาของ PresentMon
Import CSV ||| นำเข้า CSV
Copy report ||| คัดลอกรายงาน
Export JSON ||| ส่งออก JSON
Clear results ||| ล้างผลลัพธ์
Average FPS ||| FPS เฉลี่ย
Duration (s) ||| ระยะเวลา (วินาที)
Swap chains ||| ชุดบัฟเฟอร์ภาพ
Start a game or import a PresentMon CSV. ||| เริ่มเกมหรือนำเข้าไฟล์ CSV ของ PresentMon
Run this PresentMon console? Capture starts after 5 seconds. ||| เรียกใช้คอนโซล PresentMon นี้หรือไม่ การบันทึกจะเริ่มใน 5 วินาที
Reports include measurements only. ||| รายงานมีเฉพาะค่าที่วัดได้
Capture failed. Check the game and PresentMon. ||| บันทึกไม่สำเร็จ ตรวจสอบเกมและ PresentMon
Choose a CSV for one process with MsBetweenPresents. ||| เลือก CSV ของโปรเซสเดียวที่มีคอลัมน์ MsBetweenPresents
Report copied. ||| คัดลอกรายงานแล้ว
Copy or save log ||| คัดลอกหรือบันทึกล็อก
Copy log ||| คัดลอกล็อก
Save log ||| บันทึกล็อก
Log copied. ||| คัดลอกล็อกแล้ว
Common paths are hidden. Remove any remaining personal details before sharing. ||| ซ่อนพาธที่ใช้บ่อยแล้ว โปรดลบข้อมูลส่วนบุคคลที่เหลือก่อนแชร์
Apply ||| นำไปใช้
Vodka in Larp Based ||| Vodka ใน Larp Based
Gimzzy in Larp Based ||| Gimzzy ใน Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| ไม่จำเป็นต้องใช้รันไทม์ทั้งหมดเพื่อเล่นเกม ดาวน์โหลดเฉพาะที่คุณต้องการได้
Buy me a coffee ||| สนับสนุนผู้พัฒนา
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0} ตรวจสอบอัปเดต คอมไพล์ แล้วเล่น
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| ตั้งค่าเพียงครั้งเดียว โดยเลือก Runner และปรับการตั้งค่า หลังจากนั้นเพียงตรวจสอบอัปเดต คอมไพล์ แล้วเล่น
Darner has nothing to build: Update downloads darner.exe. ||| Darner ไม่ต้องคอมไพล์: กดอัปเดตเพื่อดาวน์โหลด darner.exe
Setup saved. Press Check Update. ||| บันทึกการตั้งค่าแล้ว กดตรวจสอบอัปเดต
Checking... ||| กำลังตรวจสอบ...
darner.exe is not downloaded yet. Press Update. ||| ยังไม่ได้ดาวน์โหลด darner.exe กดอัปเดต
A new release is available ({0}). Press Update. ||| มีเวอร์ชันใหม่ ({0}) กดอัปเดต
A new release is available. Press Update. ||| มีเวอร์ชันใหม่ กดอัปเดต
Up to date. ||| เป็นเวอร์ชันล่าสุดแล้ว
Not installed yet. Press Update to download it, then Build. ||| ยังไม่ได้ติดตั้ง กดอัปเดตเพื่อดาวน์โหลด แล้วคอมไพล์
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Runner แบบกำหนดเองนี้ยังไม่มี URL ของ GitHub ให้กดไอคอนเฟือง > เปลี่ยนการตั้งค่า
Could not read the latest release. ||| ไม่สามารถอ่านข้อมูลเวอร์ชันล่าสุดได้
Could not check (offline or git missing). ||| ตรวจสอบไม่ได้ (ออฟไลน์หรือไม่มี git)
Could not check: {0} ||| ตรวจสอบไม่ได้: {0}
Rename runner ||| เปลี่ยนชื่อ Runner
Name for this Custom Runner: ||| ชื่อ Runner แบบกำหนดเองนี้:
OK ||| ตกลง
Cancel ||| ยกเลิก
Next ||| ถัดไป
1. Choose the runner for Quick Play: ||| 1. เลือก Runner สำหรับเล่นด่วน:
Darner: DLSS settings ||| Darner: ตั้งค่า DLSS
{0}: Custom Runner settings ||| {0}: ตั้งค่า Runner แบบกำหนดเอง
{0}: Recommended settings & Launch options ||| {0}: การตั้งค่าที่แนะนำและตัวเลือกการเปิดเกม
Save and finish setup ||| บันทึกและเสร็จสิ้นการตั้งค่า
Save and close ||| บันทึกและปิด
New Custom Runner ||| Runner แบบกำหนดเองใหม่
{0}: settings ||| {0}: ตั้งค่า
Add runner ||| เพิ่ม Runner
Enter the GitHub URL of this Custom Runner first. ||| กรอก URL ของ GitHub สำหรับ Runner นี้ก่อน
Delete the Quick Play setup? Installed runners and their settings are kept. ||| ลบการตั้งค่าการเล่นด่วนหรือไม่? Runner ที่ติดตั้งและการตั้งค่าของ Runner จะยังคงอยู่
Start a new setup? It replaces the current one. ||| เริ่มตั้งค่าใหม่หรือไม่? การตั้งค่าเดิมจะถูกแทนที่
by TrustNo1-Coder ||| โดย TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| เดิมชื่อ Nvidia - VIctory เปลี่ยนชื่อเป็น Darner แต่ยังทำงานเหมือนเดิม เหมาะกับ NVIDIA การติดตั้งจะดาวน์โหลด darner.exe ล่าสุดจาก git.gtahub.st ส่วนเล่นพร้อม Frame Generation จะเปิดโปรแกรมและแสดงบันทึกด้านล่าง
1. Get the runner ||| 1. ติดตั้ง Runner
Install ▾ ||| ติดตั้ง ▾
Install last ||| ติดตั้งเวอร์ชันล่าสุด
Install old ||| ติดตั้งเวอร์ชันเก่า
Downloads the newest darner.exe. ||| ดาวน์โหลด darner.exe เวอร์ชันล่าสุด
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| ติดตั้งเวอร์ชันล่าสุดจะดาวน์โหลด darner.exe ใหม่ที่สุด ส่วนติดตั้งเวอร์ชันเก่าให้เลือกเวอร์ชันก่อนหน้า ทั้งสองแบบจะถามตำแหน่งบันทึกไฟล์
Pick an earlier release of darner.exe, for when the newest one is broken. ||| เลือก darner.exe เวอร์ชันก่อนหน้า ในกรณีที่เวอร์ชันล่าสุดมีปัญหา
Install an older version ||| ติดตั้งเวอร์ชันก่อนหน้า
Choose a release of darner.exe to download: ||| เลือกเวอร์ชัน darner.exe ที่จะดาวน์โหลด:
Loading releases... ||| กำลังโหลดรายการเวอร์ชัน...
Could not load the releases: {0} ||| โหลดรายการเวอร์ชันไม่ได้: {0}
No releases with a darner.exe were found. ||| ไม่พบเวอร์ชันที่มี darner.exe
{0}  (installed) ||| {0}  (ติดตั้งแล้ว)
Check for updates ||| ตรวจสอบอัปเดต
Checks whether the runner has a newer release. ||| ตรวจสอบว่ามี Runner เวอร์ชันใหม่หรือไม่
2. Play ||| 2. เล่น
Play with Framegen ||| เล่นพร้อม Frame Generation
Starts the downloaded darner.exe. ||| เปิด darner.exe ที่ดาวน์โหลดไว้
Stop ||| หยุด
3. DLSS settings ||| 3. ตั้งค่า DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| การตั้งค่าเดียวกับเมนู F1 ในเกม บันทึกลง darner-settings.txt (เปลี่ยนเฉพาะรายการเหล่านี้ ส่วนอื่นของไฟล์คงเดิม) มีผลเมื่อเปิดเกมครั้งถัดไป
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| หากต้องการเปลี่ยนการตั้งค่า ให้ติดตั้ง Darner และเปิดเกมหนึ่งครั้ง ระบบจะสร้างไฟล์ตั้งค่าโดยอัตโนมัติ
FRAME GENERATION ||| การสร้างเฟรม
FRAME GEN TYPE ||| ประเภท Frame Generation
FRAME RATE CAP ||| จำกัด FPS
CONSOLE ||| คอนโซล
SERIES X PICTURE ||| ภาพ Series X
SERIES S PICTURE (sets the DLSS mode) ||| ภาพ Series S (กำหนดโหมด DLSS)
DLSS MODEL ||| โมเดล DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (ม็อด, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| ม็อดจากภายนอกโปรเจกต์นี้: เปิดใช้ DLSS Frame Generation บนการ์ด RTX 20 และ 30
FPS at the top ||| แสดง FPS ด้านบน
Shows the frame rate at the top of the picture. ||| แสดงอัตราเฟรมด้านบนของภาพ
Stats panel (F3) ||| แผงสถิติ (F3)
The stats panel in the game. ||| แผงแสดงสถิติภายในเกม
Fullscreen (no border) ||| เต็มหน้าจอ (ไร้ขอบ)
Mouse capture ||| ล็อกเมาส์ในหน้าต่างเกม
Mouse and keyboard ||| เมาส์และคีย์บอร์ด
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| เล่นด้วยเมาส์และคีย์บอร์ด (เปลี่ยนปุ่มได้ที่ F1 > KEY BINDINGS ในเกม)
Keybinds ||| ตั้งค่าปุ่ม
Preload shaders (next start only) ||| โหลด Shader ล่วงหน้า (เฉพาะการเปิดเกมครั้งถัดไป)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| คอมไพล์ Shader ทั้งหมดก่อนเริ่มเกม อาจใช้เวลานาน ทำเพียงครั้งเดียวเมื่อกดเล่นพร้อม Frame Generation ครั้งถัดไป
Other settings ||| การตั้งค่าอื่น ๆ
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| การตั้งค่าอื่นในเมนู F1 ของเกม ได้แก่ ภาพ การควบคุม และประสิทธิภาพ บันทึกด้วยปุ่มบันทึกเดียวกัน
Save settings ||| บันทึกการตั้งค่า
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| เคล็ดลับ: เมื่อเข้าเกมแล้ว กด F1 เพื่อเปิดเมนูตั้งค่าของเกม (DLSS, Frame Generation, จำกัด FPS และอื่น ๆ)
Log ||| บันทึกการทำงาน
Installed: {0} (release {1}) ||| ติดตั้งแล้ว: {0} (เวอร์ชัน {1})
Installed: {0} ||| ติดตั้งแล้ว: {0}
Not installed yet. Click Install. ||| ยังไม่ได้ติดตั้ง คลิกติดตั้ง
Downloading darner.exe... ||| กำลังดาวน์โหลด darner.exe...
Downloading darner.exe... {n0}% ||| กำลังดาวน์โหลด darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| กำลังดาวน์โหลด darner.exe... {n0} MB
Install failed: {0} ||| ติดตั้งไม่สำเร็จ: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| เวอร์ชันล่าสุด: {0} ไม่ทราบเวอร์ชันที่ติดตั้ง คลิกติดตั้งเพื่ออัปเดต
Up to date (release {0}). ||| เป็นเวอร์ชันล่าสุดแล้ว (เวอร์ชัน {0})
An update is available ({0} -> {1}). Click Install to update. ||| มีอัปเดตใหม่ ({0} -> {1}) คลิกติดตั้งเพื่ออัปเดต
Could not check (offline?). ||| ตรวจสอบไม่ได้ (ออฟไลน์หรือไม่?)
Loaded from {0} ||| โหลดจาก {0}
Saved. Applies at the next start of darner.exe. ||| บันทึกแล้ว มีผลเมื่อเปิด darner.exe ครั้งถัดไป
Could not save: {0} ||| บันทึกไม่ได้: {0}
Choose the folder with your game files and exe ||| เลือกโฟลเดอร์ที่มีไฟล์เกมและไฟล์ exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| ต้องดาวน์โหลด darner.exe ลงในโฟลเดอร์ที่มีไฟล์เกมและไฟล์ exe ของเกม (โฟลเดอร์ที่มี game_scarlett_master.exe)
Next, choose that folder. ||| จากนั้นเลือกโฟลเดอร์ดังกล่าว
Mouse and keyboard defaults (Darner) ||| ค่าเริ่มต้นของเมาส์และคีย์บอร์ด (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| เปิด "เมาส์และคีย์บอร์ด" แล้วบันทึก ในเกมกด F1 > Key bindings (mouse and keyboard) เพื่อเปลี่ยนปุ่ม ระบบจะบันทึกใน bindings.ini ที่ {0}
Sensitivity ||| ความไว
Move up ||| เดินหน้า
Move down ||| ถอยหลัง
Move left ||| ไปทางซ้าย
Move right ||| ไปทางขวา
Right trigger (RT) ||| ทริกเกอร์ขวา (RT)
Left trigger (LT) ||| ทริกเกอร์ซ้าย (LT)
Left bumper (LB) ||| ปุ่มไหล่ซ้าย (LB)
Right bumper (RB) ||| ปุ่มไหล่ขวา (RB)
Left stick click (LS) ||| กดสติ๊กซ้าย (LS)
Right stick click (RS) ||| กดสติ๊กขวา (RS)
Menu ||| เมนู
View ||| มุมมอง
D-pad up ||| ปุ่มทิศทางขึ้น
D-pad down ||| ปุ่มทิศทางลง
D-pad left ||| ปุ่มทิศทางซ้าย
D-pad right ||| ปุ่มทิศทางขวา
Data is fetched live from ||| ดึงข้อมูลสดจาก
Loading... ||| กำลังโหลด...
Refresh ||| รีเฟรช
Overall progress · closest effort to playable ||| ความคืบหน้าโดยรวม · โปรเจกต์ที่ใกล้เล่นได้ที่สุด
Top 3 avg: --% ||| ค่าเฉลี่ย 3 อันดับแรก: --%
Top 3 avg: {0}% · Reached: {1} ||| ค่าเฉลี่ย 3 อันดับแรก: {0}% · ไปถึง: {1}
Story progress ||| ความคืบหน้าเนื้อเรื่อง
Rendering ||| การแสดงผล
Performance ||| ประสิทธิภาพ
Stability ||| ความเสถียร
What changed ||| สิ่งที่เปลี่ยนแปลง
Click any runner to open its GitHub repository in your browser. ||| คลิก Runner เพื่อเปิดคลังซอร์สโค้ด GitHub ในเบราว์เซอร์
Open GitHub ↗ ||| เปิด GitHub ↗
Standalone program. Opens its GitHub repository. ||| โปรแกรมแยกต่างหาก เปิดคลังซอร์สโค้ด GitHub
Report a test ||| รายงานผลทดสอบ
Failed to load: {0} ||| โหลดไม่สำเร็จ: {0}
All Victory-based runners support this page. ||| Runner ที่พัฒนาจาก VIctory ทุกตัวรองรับหน้านี้
Save folder ||| โฟลเดอร์เซฟ
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| ค้นหาโดยอัตโนมัติ: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves โดย Title ID ของแต่ละเครื่องต่างกัน Launcher จึงค้นหาให้เอง ไม่สามารถเปลี่ยนโฟลเดอร์ที่นี่ได้
Open save folder ||| เปิดโฟลเดอร์เซฟ
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| ยังไม่มีโฟลเดอร์เซฟ ให้ติดตั้ง Darner และเปิดเกมหนึ่งครั้ง ระบบจะสร้างโฟลเดอร์ให้อัตโนมัติ
Only works with the Darner based runner. ||| ใช้ได้เฉพาะ Runner ที่พัฒนาจาก Darner
Mods folder ||| โฟลเดอร์ม็อด
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods หากไม่มี Launcher จะสร้างให้ Runner จะโหลดไฟล์ .dll ทั้งหมดเมื่อเปิดครั้งถัดไป ไม่สามารถเปลี่ยนโฟลเดอร์ที่นี่ได้
Open mods folder ||| เปิดโฟลเดอร์ม็อด
No mods are installed. ||| ยังไม่ได้ติดตั้งม็อด
Installed in the mods folder: {0} ||| ติดตั้งในโฟลเดอร์ม็อดแล้ว: {0}
The mods folder could not be created: {0} ||| ไม่สามารถสร้างโฟลเดอร์ม็อดได้: {0}
Open folder ||| เปิดโฟลเดอร์
Could not open the folder: {0} ||| ไม่สามารถเปิดโฟลเดอร์ได้: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| ตั้งค่าโฟลเดอร์เกม ตำแหน่งไฟล์เปิดเกม พื้นที่จัดเก็บ และการอัปเดต Launcher
Check for Updates ||| ตรวจสอบอัปเดต
Auto Update: OFF ||| อัปเดตอัตโนมัติ: ปิด
Auto Update: ON ||| อัปเดตอัตโนมัติ: เปิด
Discord RPC: OFF ||| Discord RPC: ปิด
Discord RPC: ON ||| Discord RPC: เปิด
Show Build: OFF ||| แสดง Build: ปิด
Show Build: ON ||| แสดง Build: เปิด
Current version ||| เวอร์ชันปัจจุบัน
Current version: v{0} ||| เวอร์ชันปัจจุบัน: v{0}
Update Now ||| อัปเดตทันที
Game Folder ||| โฟลเดอร์เกม
Select Game Folder ||| เลือกโฟลเดอร์เกม
Game Executable ||| ไฟล์เปิดเกม
Select Game Exe ||| เลือกไฟล์เปิดเกม
In Settings, select the folder containing your game files. ||| เลือกโฟลเดอร์ที่มีไฟล์เกมในการตั้งค่า
In Settings, select the game's .exe file inside the Game Folder. ||| เลือกไฟล์ .exe ของเกมในโฟลเดอร์เกมที่หน้าการตั้งค่า
Use the folder containing this .exe as your new Game Folder? ||| ใช้โฟลเดอร์ที่มีไฟล์ .exe นี้เป็นโฟลเดอร์เกมใหม่หรือไม่
Open Settings ||| เปิดการตั้งค่า
Custom Runners ||| Runner แบบกำหนดเอง
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runner ที่คุณเพิ่มจากรายการเปิดเกม ป้อน URL ของ GitHub โดยไม่ต้องใส่ .git ต่อท้าย ตัวอย่าง: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| ชื่อและ URL จะถูกล้าง ไฟล์ที่ติดตั้งแล้วจะยังคงอยู่
GitHub repository URL ||| URL ของ GitHub repository
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| ตัวอย่าง: https://github.com/Marvisak/VIctory (ไม่ต้องใส่ .git ต่อท้าย)
Progress and logs for {0} are on its page. ||| ความคืบหน้าและบันทึกของ {0} อยู่ในหน้าของมันเอง
Recommended Settings & Launch Options ||| การตั้งค่าที่แนะนำและตัวเลือกการเปิดเกม
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| การตั้งค่าที่แต่ละโปรเจกต์แนะนำ (เลือก GPU ในหน้าเปิดเกม) รวมถึงอาร์กิวเมนต์และตัวแปรเพิ่มเติมของคุณ โดยค่าของคุณจะมีลำดับความสำคัญสูงกว่า
Recommended settings ||| การตั้งค่าที่แนะนำ
Recommended settings: ON ||| การตั้งค่าที่แนะนำ: เปิด
Recommended settings: OFF ||| การตั้งค่าที่แนะนำ: ปิด
Launch options ||| ตัวเลือกการเปิดเกม
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| อาร์กิวเมนต์เพิ่มเติม
Added after the runner's own arguments, e.g. --console series-s ||| เพิ่มต่อท้ายอาร์กิวเมนต์ของ Runner เช่น --console series-s
ENVIRONMENT VARIABLES ||| ตัวแปรสภาพแวดล้อม
Name ||| ชื่อ
Value ||| ค่า
Remove ||| ลบ
None yet. Add one, or paste a list of NAME=value lines. ||| ยังไม่มี เพิ่มตัวแปรหรือวางรายการในรูปแบบ NAME=value
+ Add ||| + เพิ่ม
Add a variable ||| เพิ่มตัวแปร
Paste list ||| วางรายการ
Add NAME=value lines from the clipboard ||| เพิ่มบรรทัด NAME=value จากคลิปบอร์ด
Copy list ||| คัดลอกรายการ
Copy these variables as NAME=value lines ||| คัดลอกตัวแปรเหล่านี้ในรูปแบบ NAME=value
Remove all ||| ลบทั้งหมด
Remove every variable for this runner ||| ลบตัวแปรทั้งหมดของ Runner นี้
Storage & Cache ||| พื้นที่จัดเก็บและแคช
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start จะลบบิลด์และแคชในตำแหน่งเริ่มต้น โดยเก็บไฟล์เซฟ ม็อด และโฟลเดอร์ที่กำหนดเองไว้
Remove the builds and caches listed below? ||| ลบบิลด์และแคชในรายการด้านล่างหรือไม่
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| ไฟล์ในโฟลเดอร์เหล่านี้จะถูกลบ ยกเว้น data, saves และ mods ไฟล์เซฟที่ส่งออก โฟลเดอร์ที่กำหนดเอง และไฟล์เกมจะยังอยู่
Cool Start (Reset) ||| Cool Start (รีเซ็ต)
Review default builds and caches before deleting them ||| ตรวจสอบบิลด์และแคชในตำแหน่งเริ่มต้นก่อนลบ
Refresh Sizes ||| ตรวจสอบขนาดอีกครั้ง
Custom Directories ||| โฟลเดอร์ที่กำหนดเอง
Runners Folder ||| โฟลเดอร์ Runner
Browse... ||| เรียกดู...
Reset ||| รีเซ็ต
Pipeline Cache ||| แคช Pipeline
Pipeline / Shader Cache ||| แคช Pipeline / Shader
Delete Cache ||| ลบแคช
Installed Runners ||| Runner ที่ติดตั้งแล้ว
Delete ||| ลบ
Review Before Build: OFF ||| ตรวจสอบก่อนคอมไพล์: ปิด
Review Before Build: ON ||| ตรวจสอบก่อนคอมไพล์: เปิด
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| แยกติดตั้ง / อัปเดตเป็น อัปเดตซอร์สโค้ด (ดาวน์โหลด Runner ด้วย git โดยไม่คอมไพล์หรือเรียกใช้) และคอมไพล์ (คอมไพล์ซอร์สที่ดาวน์โหลดไว้โดยไม่อัปเดต) เพื่อให้ตรวจสอบโค้ดใหม่ก่อนคอมไพล์ได้
Select Custom Runners Directory ||| เลือกโฟลเดอร์ Runner แบบกำหนดเอง
Select Custom Pipeline / Shader Cache Directory ||| เลือกโฟลเดอร์แคช Pipeline / Shader แบบกำหนดเอง
Select the game folder ||| เลือกโฟลเดอร์เกม
Select the game exe (game_scarlett_master.exe) ||| เลือกไฟล์เปิดเกม (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| ปิดการตั้งค่าที่แนะนำสำหรับ Darner (Runner จัดการการตั้งค่าเอง)
GPU is set to Off — recommended settings are disabled. ||| GPU ถูกตั้งเป็นปิด จึงไม่ใช้การตั้งค่าที่แนะนำ
This runner has no recommended settings. ||| Runner นี้ไม่มีการตั้งค่าที่แนะนำ
Arguments: {0} ||| อาร์กิวเมนต์: {0}
Environment variables: none. ||| ตัวแปรสภาพแวดล้อม: ไม่มี
Environment variables: ||| ตัวแปรสภาพแวดล้อม:
No runners are installed yet. Install one on the Launch page first. ||| ยังไม่มี Runner ที่ติดตั้ง ให้ติดตั้งจากหน้าเปิดเกมก่อน
Nothing to paste: copy lines like NAME=value first. ||| ไม่มีข้อมูลให้วาง ให้คัดลอกบรรทัดรูปแบบ NAME=value ก่อน
Nothing to copy yet. ||| ยังไม่มีข้อมูลให้คัดลอก
Copied {n0} variable(s) to the clipboard. ||| คัดลอกตัวแปร {n0} รายการไปยังคลิปบอร์ดแล้ว
Could not copy: {0} ||| ไม่สามารถคัดลอกได้: {0}
Not saved: {0} ||| ไม่ได้บันทึก: {0}
Saved. No launch options. It starts normally. ||| บันทึกแล้ว ไม่มีตัวเลือกการเปิดเกมเพิ่มเติม โปรแกรมจะเปิดตามปกติ
No launch options. It starts normally. ||| ไม่มีตัวเลือกการเปิดเกมเพิ่มเติม โปรแกรมจะเปิดตามปกติ
Saved. {n0} variable(s), arguments: {1}. ||| บันทึกแล้ว ตัวแปร {n0} รายการ อาร์กิวเมนต์: {1}
Saved. {n0} variable(s). ||| บันทึกตัวแปร {n0} รายการแล้ว
{n0} variable(s), arguments: {1}. ||| ตัวแปร {n0} รายการ อาร์กิวเมนต์: {1}
{n0} variable(s). ||| ตัวแปร {n0} รายการ
Add a name. ||| เพิ่มชื่อ
A name cannot contain =. ||| ชื่อไม่สามารถมีเครื่องหมาย = ได้
This name is already in a row above. ||| ชื่อนี้มีอยู่ในแถวด้านบนแล้ว
No releases published yet (current: v{0}). ||| ยังไม่มีเวอร์ชันที่เผยแพร่ (ปัจจุบัน: v{0})
Update available: {0} (current: v{1}). ||| มีอัปเดต: {0} (ปัจจุบัน: v{1})
You are up to date (v{0}). ||| คุณใช้เวอร์ชันล่าสุดแล้ว (v{0})
Latest release: {0} (current: v{1}). ||| เวอร์ชันล่าสุด: {0} (ปัจจุบัน: v{1})
Could not check for updates: {0} ||| ไม่สามารถตรวจสอบอัปเดตได้: {0}
Update failed: {0} ||| อัปเดตไม่สำเร็จ: {0}
Update {0} found, but its download is not ready yet. ||| พบอัปเดต {0} แต่ยังไม่พร้อมให้ดาวน์โหลด
Updating to {0}... the launcher restarts by itself. ||| กำลังอัปเดตเป็น {0}... Launcher จะเริ่มใหม่โดยอัตโนมัติ
Updating to {0}: {1} ||| กำลังอัปเดตเป็น {0}: {1}
Auto Update failed: {0} ||| อัปเดตอัตโนมัติไม่สำเร็จ: {0}
Downloading update... ||| กำลังดาวน์โหลดอัปเดต...
Extracting update... ||| กำลังแตกไฟล์อัปเดต...
Restarting launcher... ||| กำลังเริ่ม Launcher ใหม่...
Downloading update... {0}% ||| กำลังดาวน์โหลดอัปเดต... {0}%
Checking the download... ||| กำลังตรวจสอบไฟล์ดาวน์โหลด...
Installing update... ||| กำลังติดตั้งอัปเดต...
Error ||| ข้อผิดพลาด
Cool Start (Clean Reset) ||| Cool Start (รีเซ็ตทั้งหมด)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start จะลบ Runner ที่ติดตั้งทั้งหมด (Victory / XCL) แคช Pipeline/Shader และรีเซ็ตไฟล์ภายในเครื่องของ Americas Launcher
Are you sure you want to start fresh? ||| คุณแน่ใจหรือไม่ว่าต้องการเริ่มใหม่ทั้งหมด?
Cool Start complete. All runners and local files have been reset. ||| Cool Start เสร็จแล้ว รีเซ็ต Runner และไฟล์ภายในเครื่องทั้งหมดแล้ว
Cool Start failed: {0} ||| Cool Start ไม่สำเร็จ: {0}
Remove all {n0} environment variable(s) for {1}? ||| ลบตัวแปรสภาพแวดล้อมทั้งหมด {n0} รายการสำหรับ {1} หรือไม่?
Remove all variables ||| ลบตัวแปรทั้งหมด
Failed to delete pipeline cache: {0} ||| ลบแคช Pipeline ไม่สำเร็จ: {0}
Failed to delete {0}: {1} ||| ลบ {0} ไม่สำเร็จ: {1}
No GitHub URL is set for this runner yet. ||| ยังไม่ได้กำหนด URL GitHub สำหรับ Runner นี้
Could not open browser: {0} ||| เปิดเบราว์เซอร์ไม่ได้: {0}
Before you launch ||| ก่อนเปิดเกม
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| ไม่พบตัวเลือกไฟล์ ติดตั้ง zenity หรือ kdialog หรือพิมพ์พาธในช่องแล้วกด Enter
The game folder does not exist: {0} ||| ไม่มีโฟลเดอร์เกมนี้: {0}
The game exe does not exist: {0} ||| ไม่มีไฟล์ exe ของเกมนี้: {0}
Local folder... ||| โฟลเดอร์ในเครื่อง...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| ใช้โฟลเดอร์ต้นทางในเครื่องแทน URL ของ GitHub: จะไม่มีการดาวน์โหลด อัปเดต หรือตรวจสอบใด ๆ
Show Pre-launch Tips: ON ||| แสดงคำแนะนำก่อนเริ่มเกม: เปิด
Show Pre-launch Tips: OFF ||| แสดงคำแนะนำก่อนเริ่มเกม: ปิด
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| แสดงคำแนะนำก่อนเริ่มเกม ปิดเพื่อข้ามกล่องข้อความนี้ แล้วกลับมาเปิดใหม่ได้ที่นี่ทุกเมื่อ
Don't show this again ||| ไม่ต้องแสดงอีก
Before the game starts: ||| ก่อนเริ่มเกม:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • ไม่มีตัวเลือก Pipeline แล้ว เกมจะสะสมแคชระหว่างเล่น เมื่อเล่นครั้งที่สองหรือสาม Pipeline จะถูกสร้างขึ้นแล้ว
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • ตัวเลือก Xbox Series S / X ใช้ไม่ได้กับ Runner บางตัว หากจอดำหรือเกมค้าง ให้ลองสลับรุ่น Xbox Series
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • แนะนำให้ใช้การตั้งค่าที่เหมาะกับแต่ละ Runner ดูรายละเอียดและผลของการตั้งค่าได้ในเมนูตั้งค่า
What limits FPS (F2) ||| สิ่งที่จำกัด FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| ข้อความด้านบนจะแสดงสิ่งที่จำกัด FPS (การ์ดจอ, CPU หรือ Shader ที่กำลังสร้าง) และวิธีที่อาจช่วยได้ กด F2 เพื่อเปิดหรือปิดระหว่างเล่น
Controls ||| การควบคุม
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| อัตโนมัติ: แสดงปุ่มจอย หรือปุ่มคีย์บอร์ดเมื่อเปิดใช้เมาส์และคีย์บอร์ด Gamepad, DualSense: ใช้จอยเท่านั้น Keyboard: เกมจะรับรู้เมาส์และคีย์บอร์ดเสมอ
Vehicle auto-center ||| ปรับกล้องรถกลับอัตโนมัติ
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| เปิด: กล้องจะหมุนกลับไปด้านหลังรถที่ขับ ปิด: กล้องจะอยู่ในทิศทางที่คุณหมุนไว้
English keyboard ||| คีย์บอร์ดภาษาอังกฤษ
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| เปิด: ใช้ผังคีย์บอร์ดภาษาอังกฤษในหน้าต่างเกม เพื่อไม่ให้ระบบป้อนภาษาอื่นแย่งการกดปุ่ม
GPU (part of its name) ||| GPU (ส่วนหนึ่งของชื่อ)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| เลือกการ์ดจอที่ใช้รันเกมเมื่อเครื่องมีหลายตัว อัตโนมัติ: ให้ Windows และเกมเลือกเอง
Frame gen paused in movies ||| หยุดสร้างเฟรมระหว่างคัตซีน
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| เปิด: หยุด Frame Generation ระหว่างเล่นวิดีโอ ในโลกเกมมีการประมวลผลวิดีโอแทบทุกเฟรม จึงอาจทำให้ Frame Generation ถูกปิดตลอดเวลา
Force 3x on RTX 40 (mod) ||| บังคับ 3x บน RTX 40 (ม็อด)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: ใช้ DLSS Frame Generation 3x ผ่าน MFG Unlocker (ม็อด) RTX 40 ไม่มี Flip Metering จึงมีจังหวะเฟรมไม่สม่ำเสมอเท่า 2x หากการ์ดรองรับน้อยกว่า จะยังใช้ 2x มีผลเมื่อเปิดเกมครั้งถัดไป
Light estimate ||| ประมาณค่าแสง
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| จำลองแสงในบริเวณที่เกมใช้ Ray Tracing โดยไม่ใช้ Ray Tracing ค่ายิ่งสูง เงายิ่งสว่าง ปิด: ไม่จำลองแสง ทำให้ห้องและเงามืดลง
Gray shadow lift ||| เพิ่มความสว่างเงาด้วยสีเทา
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| เพิ่มความสว่างพิกเซลมืดของฉากก่อนแสดง UI 0% คือปิด 100% คือเพิ่มสูงสุด มีผลทันทีและบันทึกได้โดยไม่ต้องเปิดเกมใหม่
Neutral probe light ||| แสง Probe สีกลาง
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| เปิด: ใช้แสงสีเทากลางในบริเวณที่ไม่มีแสงประมาณค่า แทนแสงที่ติดสี ไม่มีผลเมื่อเปิด Ray Tracing หรือปิดการประมาณค่าแสง
Reflection estimate ||| ประมาณค่าภาพสะท้อน
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| เปิด: จำลองสิ่งที่ควรปรากฏในภาพสะท้อนแทนท้องฟ้า อาจมีสีผิดเพี้ยน ให้ปิดหากภาพสะท้อนผิดปกติ
Fog cap ||| จำกัดความสว่างหมอก
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| กำหนดความสว่างสูงสุดของหมอกและไอหมอก ค่าต่ำช่วยไม่ให้หมอกสว่างเกินไป ไม่จำกัด: ใช้ค่าของเกม
Ray tracing ||| Ray Tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Ray Tracing ของเกมสำหรับแสง เงา และภาพสะท้อน ให้ภาพดีที่สุด แต่ช้าลงและใช้ VRAM มากขึ้น ปิด: ใช้การประมาณค่าแสงแทน
Water light ||| แสงในน้ำ
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| เปิด: น้ำได้รับแสงตามระดับความลึก ปิด: น้ำจะมืดและออกสีน้ำเงินมากขึ้น แต่เร็วขึ้นเล็กน้อย
Face relocation and heat haze ||| การย้ายตำแหน่งใบหน้าและไอความร้อน
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| ข้าม: ข้ามสองขั้นตอนของเกม ได้แก่ การย้ายตำแหน่งใบหน้าและไอความร้อน ช่วยให้เร็วขึ้นและลดปัญหาภาพผิดปกติบนการ์ดบางรุ่น ทำงาน: ใช้ทั้งสองขั้นตอน
Repainted textures ||| Texture ที่วาดใหม่
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| กำหนดความถี่ในการตรวจสอบ Texture ที่เกมวาดใหม่โดยไม่แจ้ง การตรวจถี่ขึ้นแสดงการเปลี่ยนแปลงเร็วขึ้นแต่ใช้เวลามากขึ้น ปิด: ตรวจสอบตามปกติ
Early depth test ||| ทดสอบความลึกล่วงหน้า
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| เปิด: ตัดพิกเซลที่ถูกบังออกก่อนลงสีเหมือนบนคอนโซล ช่วยให้เร็วขึ้น ปิดเพื่อทดสอบ
Skip big copy-backs ||| ข้ามการคัดลอกข้อมูลขนาดใหญ่กลับ
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| เปิด: ข้อมูลที่ Shader เขียนลงบัฟเฟอร์ขนาดใหญ่จะอยู่บน GPU โดยไม่คัดลอกกลับทุกเฟรม ช่วยให้เร็วขึ้น ปิดเพื่อทดสอบเมื่อภาพบางส่วนหายไป
Soft views (no cut freezes) ||| Soft Views (ลดการค้างตอนตัดฉาก)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| เปิด: เก็บหน่วยความจำที่เกมแมปซ้ำเป็นสำเนาแทน Windows Views ซึ่งเคยทำให้เกมค้างตอนตัดฉาก
Texture no wait ||| ไม่รอโหลด Texture
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| เปิด: แสดง Texture จากข้อมูลที่โหลดได้แล้วโดยไม่รอ ลดการสะดุด แต่อาจเห็น Texture เบลอชั่วคราว
Relay (speed, triangles) ||| Relay (ความเร็วและสามเหลี่ยม)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| ส่งงานวาดภาพของเกมไปยัง GPU จากเธรดของโปรแกรม ระดับสูงจะเร็วขึ้น แต่อาจเกิดสามเหลี่ยมผิดปกติในบางเครื่อง ให้ลดระดับหากพบปัญหา
Card steps ||| ขั้นตอนประมวลผลบน GPU
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| ขั้นตอนที่ CPU เคยรอ GPU จะทำบน GPU ตามลำดับ ระดับสูงจะเร็วขึ้น ให้ลดระดับหากภาพผิดปกติ
Constants after placed copies ||| ค่าคงที่หลังคัดลอกข้อมูล
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| เปิด: งานเติมข้อมูลที่อ่านผลจากการคัดลอกล่าสุดจะอ่านจาก GPU โดยไม่ต้องรอ ช่วยให้เร็วขึ้นในบางเครื่อง
Narrow GPU barriers ||| จำกัดขอบเขต GPU Barrier
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| เปิด: จำกัดการรอระหว่างงาน GPU เฉพาะทรัพยากรที่ใช้ อาจช่วยให้เร็วขึ้น เป็นตัวเลือกทดลอง ให้ปิดหากภาพผิดปกติ
Indirect batch ||| จัดกลุ่มคำสั่งวาดแบบ Indirect
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| ส่งคำสั่งวาดที่ GPU คำนวณเป็นกลุ่ม ระดับสูงจะรวมงานมากขึ้นและเร็วขึ้น ให้ลดระดับหากภาพบางส่วนหายไป
Card compares from (KB) ||| ตรวจสอบบน GPU ตั้งแต่ (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| ขนาดบัฟเฟอร์ขั้นต่ำที่ตรวจการเปลี่ยนแปลงบน GPU แทน CPU ค่า 64 จะตรวจบน GPU มากขึ้น ลดภาระ CPU แต่ใช้ VRAM เพิ่มขึ้น
Constants heap in place ||| เก็บ Constants Heap บน GPU โดยตรง
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| เปิด: เก็บ Graphics Heap ขนาดเล็กของเกมใน VRAM โดยตรงแทนการสร้างสำเนา เป็นตัวเลือกทดลอง ให้ปิดหากภาพผิดปกติ
Thin lists ||| Thin Lists
Video memory limit ||| จำกัด VRAM
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| จำกัด VRAM ที่เกมใช้เพื่อเหลือพื้นที่ให้โปรแกรมอื่น ระบุเป็น MB ขั้นต่ำ 2048 เว้นว่าง: ใช้ค่าที่ Windows กำหนด
Clear shader cache ||| ล้างแคช Shader
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| เปิด: ลบ Shader ที่แปลแล้วเมื่อเริ่มเกมเพื่อสร้างใหม่ ใช้เมื่อภาพผิดปกติหลังอัปเดต
Preload shaders ||| โหลด Shader ล่วงหน้า
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| เปิด: สร้าง Shader ทั้งหมดก่อนเริ่มเกม ลดการสะดุดระหว่างเล่น แต่ต้องรอนานในครั้งแรก
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| เปิด: บันทึกคำสั่งวาดภาพของเกมบนเธรดของโปรแกรม โดยทั่วไปจะเร็วขึ้น Frame Generation ต้องใช้ตัวเลือกนี้หรือ Async Submit
Join parts ||| รวมส่วนงาน
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| จำนวนส่วนงานของเกมที่ส่งไปยัง GPU พร้อมกัน ค่า 8 จะส่งงานชิ้นใหญ่ขึ้นและน้อยครั้งลง ลดภาระ CPU
Async submit (frame gen without thin) ||| Async Submit (สร้างเฟรมโดยไม่ใช้ Thin Lists)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| เปิด: ส่งงานไปยัง GPU จากเธรดของโปรแกรมตามลำดับ ทำให้ใช้ Frame Generation ได้แม้ปิด Thin Lists
Controls and display ||| การควบคุมและการแสดงผล
Frame generation ||| การสร้างเฟรม
Performance (advanced) ||| ประสิทธิภาพ (ขั้นสูง)
Picture ||| ภาพ
Hardware ray tracing ||| Ray Tracing ด้วยฮาร์ดแวร์
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| ประมวลผลรังสีของเกมด้วยแกน Ray Tracing ของ GPU เป็นตัวเลือกทดลอง ใช้แทน Ray Tracing ด้านบน ไม่ใช่ใช้ร่วมกัน โดยจะมีการแปล Shader ของ Ray Tracing ใหม่
More options ||| ตัวเลือกเพิ่มเติม
Delete darner.exe in folder ||| ลบ darner.exe ในโฟลเดอร์
Deletes the darner.exe in the folder you chose. ||| ลบ darner.exe ในโฟลเดอร์ที่คุณเลือก
Stop the game before deleting darner.exe. ||| หยุดเกมก่อนลบ darner.exe
There is no darner.exe to delete yet. Install the runner first. ||| ยังไม่มี darner.exe ให้ลบ โปรดติดตั้ง Runner ก่อน
Could not delete darner.exe: {0} ||| ไม่สามารถลบ darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner แบบกำหนดเอง 1
2. Custom Runner 2 ||| 2. Runner แบบกำหนดเอง 2
3. Custom Runner 3 ||| 3. Runner แบบกำหนดเอง 3
1. Get FoxHound ||| 1. ดาวน์โหลด FoxHound
1080p to 1440p ||| 1080p ถึง 1440p
1113x626 (Balanced) ||| 1113x626 (สมดุล)
1280x720 (Quality) ||| 1280x720 (คุณภาพ)
2. Game Settings ||| 2. ตั้งค่าเกม
3. Settings ||| 3. ตั้งค่า
30 (the game) ||| 30 (ค่าของเกม)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra Performance, เร็วที่สุด)
6x (most) ||| 6x (สูงสุด)
960x540 (Performance) ||| 960x540 (ประสิทธิภาพ)
Auto ||| อัตโนมัติ
Auto (by mode) ||| อัตโนมัติ (ตามโหมด)
Balanced ||| สมดุล
DARK AREAS (number, e.g. 0.8) ||| พื้นที่มืด (ตัวเลข เช่น 0.8)
DISPLAY ||| การแสดงผล
DLAA (native) ||| DLAA (ความละเอียดจริง)
Default ||| ค่าเริ่มต้น
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| ดาวน์โหลด foxhound-windows-x64.zip จากเวอร์ชันล่าสุดแล้วแตกไฟล์
FRAME RATE ||| อัตราเฟรม
FSR 3 (older cards) ||| FSR 3 (การ์ดจอรุ่นเก่า)
Full (default) ||| เต็ม (ค่าเริ่มต้น)
GAME EXE (game_scarlett_master.exe) ||| ไฟล์เปิดเกม (game_scarlett_master.exe)
Half ||| ครึ่งหนึ่ง
High ||| สูง
Install ||| ติดตั้ง
LOG (e.g. warn) ||| บันทึกการทำงาน (เช่น warn)
Launch Game ||| เปิดเกม
Low ||| ต่ำ
Medium ||| ปานกลาง
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| ต้องเปิดเกมใหม่ หน้าจอโหลดและภาพในเมนูยังคงใช้ความละเอียดเต็มทุกการตั้งค่า
None ||| ไม่มี
Off ||| ปิด
Open FoxHound ||| เปิด FoxHound
PROCESS PRIORITY ||| ลำดับความสำคัญของโปรเซส
PROFILE ||| โปรไฟล์
Quality ||| คุณภาพ
RESOLUTION ||| ความละเอียด
Releases page ||| หน้าเผยแพร่เวอร์ชัน
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| ทำงานแยกได้เอง ปุ่มติดตั้งจะดาวน์โหลดและแตกไฟล์ ZIP ของ FoxHound ส่วนปุ่มเปิดเกม จะเปิด Foxhound.exe ซึ่งมีหน้าตั้งค่าของตัวเอง (กด F1 ในเกมเพื่อตั้งค่า)
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| โฟลเดอร์ STREAMLINE (สำหรับ DLSS; bin\x64 ของ NVIDIA Streamline SDK)
Series S (faster) ||| Series S (เร็วกว่า)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| เปิด Foxhound.exe โดยมีการตั้งค่าความละเอียด DLSS และโฟลเดอร์ต่าง ๆ ในหน้าต่างของตัวเอง
TEXTURE LOADING ||| การโหลด Texture
TEXTURE QUALITY (lower uses less video memory) ||| คุณภาพ Texture (ค่าต่ำใช้ VRAM น้อยกว่า)
Ultra Performance ||| ประสิทธิภาพสูงสุด
VRAM LIMIT (GB, or auto) ||| จำกัด VRAM (GB หรืออัตโนมัติ)
WATER (value from launcher.ini) ||| น้ำ (ค่าจาก launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| บันทึกค่าตามที่ป้อน ใช้ค่าเดิมจาก launcher.ini ของคุณ
Americas Launcher crashed ||| Americas Launcher หยุดทำงานผิดปกติ
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| เปิดใช้เมาส์และคีย์บอร์ดแล้วบันทึก ในเกมกด F1 > Key bindings (mouse and keyboard) เพื่อเปลี่ยนปุ่มควบคุม
Could not save: ||| ไม่สามารถบันทึก:
Downloading FoxHound... ||| กำลังดาวน์โหลด FoxHound...
Game exe (game_scarlett_master.exe) ||| ไฟล์เปิดเกม (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| เปิด Foxhound.exe หนึ่งครั้งก่อนเพื่อสร้างไฟล์ตั้งค่า
Saved. FoxHound uses them the next time it starts. ||| บันทึกแล้ว FoxHound จะใช้ค่าเหล่านี้เมื่อเปิดครั้งถัดไป
Streamline folder (bin\x64) ||| โฟลเดอร์ Streamline (bin\x64)
Unpacking... ||| กำลังแตกไฟล์...
The mods folder could not be created: ||| ไม่สามารถสร้างโฟลเดอร์ม็อด:
Could not check: ||| ไม่สามารถตรวจสอบ:
Custom Runner ||| Runner แบบกำหนดเอง
Auto Update failed: ||| อัปเดตอัตโนมัติไม่สำเร็จ:
Could not check for updates: ||| ไม่สามารถตรวจสอบอัปเดต:
Failed to load: ||| โหลดไม่สำเร็จ:
Install failed:  ||| ติดตั้งไม่สำเร็จ: 
Loaded from ||| โหลดจาก
Update failed: ||| อัปเดตไม่สำเร็จ:
Custom Runner 1 ||| Runner แบบกำหนดเอง 1
Custom Runner 2 ||| Runner แบบกำหนดเอง 2
Custom Runner 3 ||| Runner แบบกำหนดเอง 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| คอมไพล์มาแล้ว: ติดตั้งเวอร์ชันล่าสุดหรือเวอร์ชันเก่าเพื่อดาวน์โหลด leila.exe โดยไม่ต้องคอมไพล์
Could not load the FoxHound releases: {0} ||| ไม่สามารถโหลดรายการเวอร์ชัน FoxHound: {0}
(experimental) ||| (ทดลอง)
(installed) ||| (ติดตั้งแล้ว)
No releases with a foxhound zip were found. ||| ไม่พบเวอร์ชันที่มีไฟล์ ZIP ของ FoxHound
Choose a FoxHound release to download: ||| เลือกเวอร์ชัน FoxHound ที่ต้องการดาวน์โหลด:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| ติดตั้งเวอร์ชันล่าสุดจะดาวน์โหลด FoxHound รุ่นเสถียรล่าสุด ส่วนติดตั้งเวอร์ชันเก่าสามารถเลือกได้ทุกเวอร์ชัน รวมถึงรุ่นทดลอง
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| ดาวน์โหลด foxhound-windows-x64.zip รุ่นเสถียรล่าสุด ไม่ใช้รุ่นทดลอง
Pick any FoxHound release, including experimental ones. ||| เลือก FoxHound ได้ทุกเวอร์ชัน รวมถึงรุ่นทดลอง
Darner Save ||| เซฟเกม Darner
VIctory Based Runners Save ||| เซฟเกม Runner ที่ใช้ VIctory เป็นพื้นฐาน
Darner Mods ||| ม็อด Darner
VIctory Based Runners Mods ||| ม็อด Runner ที่ใช้ VIctory เป็นพื้นฐาน
Works with the Victory based runners. ||| ใช้งานได้กับ Runner ที่ใช้ VIctory เป็นพื้นฐาน
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| ยังไม่มีโฟลเดอร์เซฟ เปิด Runner ที่ใช้ VIctory เป็นพื้นฐานหนึ่งครั้ง ระบบจะสร้างโฟลเดอร์ให้อัตโนมัติ
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| ค้นหาอัตโนมัติ: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves โดย Title ID แตกต่างกันในแต่ละเครื่อง Launcher จะค้นหาให้ ไม่สามารถเปลี่ยนโฟลเดอร์จากหน้านี้ได้
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods หากไม่มีโฟลเดอร์ Launcher จะสร้างให้ ไม่สามารถเปลี่ยนโฟลเดอร์จากหน้านี้ได้
Recommended Runners for now ||| Port ที่แนะนำในขณะนี้
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| ติดตั้งม็อด
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| ล้างม็อดทั้งหมด
Darner Mods Folder ||| โฟลเดอร์ม็อด Darner
VIctory Based Runners Mods Folder ||| โฟลเดอร์ม็อด Runner ที่ใช้ VIctory เป็นพื้นฐาน
Not installed for any runner. ||| ยังไม่ได้ติดตั้งใน Runner ใดเลย
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| คำเตือน: ม็อดในรายการนี้อยู่ในความรับผิดชอบของผู้สร้าง โปรดตรวจสอบหน้า GitHub และให้แน่ใจว่าคุณไว้วางใจม็อดก่อนติดตั้งหรืออัปเดต Launcher นี้ไม่ได้ตรวจสอบความปลอดภัยของม็อด
Working... ||| กำลังทำงาน...
Check manually added exe ||| ตรวจสอบไฟล์ exe ที่เพิ่มเอง
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| เลือก darner.exe ที่คุณนำมาวางเอง ระบบจะนับว่าดาวน์โหลดแล้ว แต่จะแสดงว่าไม่ทราบเวอร์ชัน
Delete everything about darner ||| ลบข้อมูลทั้งหมดของ Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| ลบ darner.exe และโฟลเดอร์ darner ใน %LOCALAPPDATA% (การตั้งค่า แคช ไฟล์ NVIDIA และเซฟเกม)
Stop the game before deleting darner. ||| ปิดเกมก่อนลบ Darner
There is nothing to delete yet. Install the runner first. ||| ยังไม่มีข้อมูลให้ลบ โปรดติดตั้ง Runner ก่อน
Wait until darner has finished. ||| รอจนกว่า Darner จะทำงานเสร็จ
Choose the darner.exe you added yourself ||| เลือกไฟล์ darner.exe ที่คุณเพิ่มเอง
The file must be darner.exe. ||| ไฟล์ต้องเป็น darner.exe
Checking darner.exe against all releases... ||| กำลังตรวจสอบ darner.exe เทียบกับทุกเวอร์ชัน...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| ตั้งค่า darner.exe แล้ว หมายเหตุ: ไม่พบ game_scarlett_master.exe ในโฟลเดอร์นั้น ต้องวาง darner ไว้ในโฟลเดอร์เกม
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| เปิด
On + Boost ||| เปิด + Boost
UPSCALE ||| การอัปสเกล
SERIES X INPUT (sets the DLSS mode) ||| ความละเอียดต้นทาง SERIES X (กำหนดโหมด DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ความละเอียดต้นทาง SERIES S (กำหนดโหมด DLSS)
SERIES X OUTPUT ||| ความละเอียดปลายทาง SERIES X
SERIES S OUTPUT ||| ความละเอียดปลายทาง SERIES S
Off (no DLSS) ||| ปิด (ไม่ใช้ DLSS)
Off (no DLSS): 1280x720 ||| ปิด (ไม่ใช้ DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (ไม่รองรับบน Series S)
Quality: 1280x720 ||| Quality (คุณภาพ): 1280x720
Balanced: 1113x626 ||| Balanced (สมดุล): 1113x626
Performance: 960x540 ||| Performance (ประสิทธิภาพ): 960x540
Ultra Performance: 640x360 ||| Ultra Performance: 640x360
1920x1080 (the game's) ||| 1920x1080 (ตามเกม)
2560x1440 (experimental) ||| 2560x1440 (ทดลอง)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (ทดลอง การ์ดจอ 8 GB อาจมี VRAM ไม่พอ)
Needs DLSS on, or FSR 4 as the frame generation type. ||| ต้องเปิด DLSS หรือเลือก FSR 4 เป็นประเภทการสร้างเฟรม
Get NVIDIA DLSS files ||| ดาวน์โหลดไฟล์ NVIDIA DLSS
Get AMD FSR files ||| ดาวน์โหลดไฟล์ AMD FSR
Open darner-settings.txt ||| เปิด darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| โหลด Shader ล่วงหน้าหนึ่งครั้ง เฉพาะการเปิดเกมครั้งนี้ แล้วจึงเปิดเกม
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| ดาวน์โหลด: แต่ละปุ่มจะเปิดหน้าต่างรันคำสั่ง Darner (darner get-dlss หรือ darner get-fsr) ซึ่งจะเปิดค้างไว้จนกว่าคุณจะปิด
Pipeline / shared cache for Darner ||| แคช Pipeline / แคชที่ใช้ร่วมกันของ Darner
Auto Save ||| บันทึกอัตโนมัติ
Re-Save ||| กู้คืนเซฟเดิม
Darner Save folder ||| โฟลเดอร์เซฟ Darner
VIctory Based Runners Save folder ||| โฟลเดอร์เซฟ Runner ที่ใช้ VIctory เป็นพื้นฐาน
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| เซฟจากโฟลเดอร์ saves ใน GitHub เมื่อติดตั้งจะนำเซฟที่เลือกไปใส่ใน Darner, Runner ที่ใช้ VIctory เป็นพื้นฐาน หรือทั้งสองแบบ
FPS and stats position ||| ตำแหน่ง FPS และสถิติ
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| เลือกมุมที่จะแสดง FPS และแผงสถิติ โดยไม่บังข้อมูลของเกม เช่น พลังชีวิต (ซ้ายบน) หรือเงินและกระสุน (ขวาบน)
Top left ||| ซ้ายบน
Top right ||| ขวาบน
Bottom left ||| ซ้ายล่าง
Bottom right ||| ขวาล่าง
Stats panel transparency ||| ความโปร่งใสของแผงสถิติ
How see-through the stats panel is. ||| ปรับความโปร่งใสของแผงสถิติ
HDR (turn on Windows HDR first) ||| HDR (เปิด HDR ใน Windows ก่อน)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| เปิด: เกมเรนเดอร์ HDR ตามความสว่างของหน้าจอ ปิด: ใช้ SDR ตามเดิม
Map key speed ||| ความเร็วปุ่มในแผนที่
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| กำหนดระดับการจำลองการดันอนาล็อกในแผนที่และเมนู เพื่อให้ WASD เลื่อนตัวเลือกช้าลง ค่า 1 คือความเร็วเต็มตามเกม ไม่กระทบปุ่มขณะเดินเท้า
0.5 (default) ||| 0.5 (ค่าเริ่มต้น)
1 (full) ||| 1 (เต็ม)
Skip intro videos ||| ข้ามวิดีโอเปิดเกม
On: Skips the logos and intro videos at the start. Videos during play still play. ||| เปิด: ข้ามโลโก้และวิดีโอเปิดเกม วิดีโอระหว่างเล่นยังแสดงตามปกติ
Sharpen amount ||| ระดับความคมชัด
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| เพิ่มความคมชัดของภาพจาก DLSS ก่อนวาด UI ค่ายิ่งสูงภาพยิ่งคม ใช้ได้เมื่อเปิด DLSS เท่านั้น
Sharpener ||| ตัวเพิ่มความคมชัด
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS เพิ่มความคมตามขอบภาพ ส่วน CAS เพิ่มความคมของรายละเอียด Texture ด้วย CAS ใช้ได้กับภาพสี 8 บิตเท่านั้น นอกนั้นใช้ NIS
Texture LOD bias ||| ค่า Texture LOD Bias
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| ค่าออฟเซ็ตระดับรายละเอียด Texture ที่เพิ่มให้ Sampler ของเกม ปิด: ใช้ค่าของเกมเอง
AUTO (DLSS) ||| อัตโนมัติ (DLSS)
AUTO SOFT ||| อัตโนมัติ (นุ่มนวล)
Card reads game memory ||| ให้ GPU อ่านหน่วยความจำเกมโดยตรง
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| เปิด: GPU อ่านหน่วยความจำเกมบางส่วนจากตำแหน่งเดิมโดยไม่สร้างสำเนา ใช้ RAM น้อยลง แต่อาจช้าลงหรือไม่รองรับการ์ดจอบางรุ่น ปิด: ใช้สำเนาตามเดิม
Off (copies) ||| ปิด (ใช้สำเนา)
Part ||| บางส่วน
Part and buffers ||| บางส่วนและบัฟเฟอร์
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| ติดตั้ง worldsmith.dll ไปยัง:
Choose at least one runner. ||| เลือก Runner อย่างน้อยหนึ่งตัว
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| คำเตือน: ใช้กับม็อดทั้งหมดในรายการนี้ ม็อดอยู่ในความรับผิดชอบของผู้สร้าง โปรดตรวจสอบหน้า GitHub ของแต่ละม็อดด้วยตนเองและติดตั้งเฉพาะม็อดที่คุณไว้วางใจ
1. Get ReVIctory ||| 1. ดาวน์โหลด ReVIctory
Launch ReVIctory ||| เปิด ReVIctory
Running... ||| กำลังทำงาน...
Choose a ReVIctory release to download: ||| เลือกเวอร์ชัน ReVIctory ที่ต้องการดาวน์โหลด:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| ปุ่มติดตั้งจะดาวน์โหลด victory.exe ไปยังโฟลเดอร์เกมที่กำหนดในหน้าตั้งค่า ปุ่มเปิดเกมจะเริ่มทำงาน และปุ่มหยุดเกมจะปิดการทำงาน
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| กำหนดโฟลเดอร์เกมในหน้าตั้งค่าก่อน ระบบจะดาวน์โหลด victory.exe ไปไว้ที่นั่น
Delete victory.exe in folder ||| ลบ victory.exe ในโฟลเดอร์
Delete everything about ReVIctory ||| ลบข้อมูลทั้งหมดของ ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| อัตราส่วนภาพ (ภาพ Series X 1440p)
1.5. Get Community Fix ||| 1.5. ดาวน์โหลด Community Fix
3. Game settings ||| 3. ตั้งค่าเกม
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| แพตช์แก้ไข larp.exe จากชุมชน ซึ่งไม่จำเป็นต้องติดตั้ง เมื่ออัปเดต Runner ตามปกติจะต้องลงแพตช์นี้อีกครั้ง
(Patch applied) ||| (ลงแพตช์แล้ว)
(Not applied, but not required) ||| (ยังไม่ได้ลงแพตช์ แต่ไม่จำเป็น)
Install V ||| ติดตั้ง V
Delete Community fix ||| ลบ Community Fix
Change game folder ||| เปลี่ยนโฟลเดอร์เกม
Change folder ||| เปลี่ยนโฟลเดอร์
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| เลือกโฟลเดอร์เกม ซึ่งจะใช้เป็นโฟลเดอร์เกมในหน้าตั้งค่าด้วย และเขียน game-dir.txt ใหม่ตามตำแหน่งนี้
Choose the game folder ||| เลือกโฟลเดอร์เกม
Choose a fix release (newest first): ||| เลือกเวอร์ชันแพตช์ (ล่าสุดอยู่ด้านบน):
Choose a CNF release to download: ||| เลือกเวอร์ชัน CNF ที่ต้องการดาวน์โหลด:
Download the normal runner first: 1. Get the runner. ||| ดาวน์โหลด Runner ปกติก่อน: 1. ดาวน์โหลด Runner
Not applied yet. Click Install V. ||| ยังไม่ได้ลงแพตช์ คลิกติดตั้ง V
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| คืนค่า larp.exe ปกติ (larp-original.exe) ใช้ได้เฉพาะเมื่อลงแพตช์อยู่
  by ReTerryDavis ||| โดย ReTerryDavis
  by readmet3xt-lab ||| โดย readmet3xt-lab
  by recklessfish ||| โดย recklessfish
  by TrustNo1-Coder ||| โดย TrustNo1-Coder
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| เฉพาะการเปิดครั้งแรก: CNF คอมไพล์เชเดอร์ อาจใช้เวลาหลายสิบนาที (รายงานราว 30–40 นาทีบนการ์ด 16 GB) การโหลดจะช้า อย่าปิดโปรแกรม หากหน้าจอค้างเป็นสีเทาหรือไม่ขยับหลังคอมไพล์ ให้กด Enter ในหน้าต่างเกมหนึ่งครั้ง
Only Install "Update" if you have a full build! ||| ติดตั้ง "Update" เฉพาะเมื่อคุณมีบิลด์เต็มเท่านั้น!
Export/Import Save ||| ส่งออก/นำเข้าเซฟ
Export Save ||| ส่งออกเซฟ
Import Save ||| นำเข้าเซฟ
Choose the runner whose save you want to export. ||| เลือกรันเนอร์ที่ต้องการส่งออกเซฟ
No installed runner has a saves folder yet. ||| ยังไม่มีรันเนอร์ที่ติดตั้งแล้วซึ่งมีโฟลเดอร์เซฟ
Exported {0}. ||| ส่งออก {0} แล้ว
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| อย่าเลือกโฟลเดอร์ย่อยหรือโฟลเดอร์แม่ของโฟลเดอร์เซฟ คุณต้องเลือกโฟลเดอร์เซฟโดยตรง
Name this save ||| ตั้งชื่อเซฟนี้
Give the save a name: ||| ตั้งชื่อให้เซฟ:
A save with this name already exists. ||| มีเซฟชื่อนี้อยู่แล้ว
Imported {0}. ||| นำเข้า {0} แล้ว
Export failed: {0} ||| ส่งออกไม่สำเร็จ: {0}
Import failed: {0} ||| นำเข้าไม่สำเร็จ: {0}
The folder must be named "saves". Choose the saves folder itself. ||| โฟลเดอร์ต้องชื่อ "saves" เลือกโฟลเดอร์เซฟเอง
The name contains characters that are not allowed in a file name. ||| ชื่อมีอักขระที่ใช้ในชื่อไฟล์ไม่ได้
Choose folder ||| เลือกโฟลเดอร์
MFG Unlocker for Nvidia ||| MFG Unlocker สำหรับ Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| ปลดล็อก Multi Frame Generation สำหรับการ์ด Nvidia ใช้ไม่ได้กับการ์ด AMD!
Install MFG Unlocker into: ||| ติดตั้ง MFG Unlocker ลงใน:
Could not read the MFG Unlocker release page: {0} ||| อ่านหน้ารุ่นของ MFG Unlocker ไม่ได้: {0}
The newest release has no MFGUnlocker zip. ||| รุ่นล่าสุดไม่มีไฟล์ zip ของ MFGUnlocker
Could not read the MFG Unlocker releases: {0} ||| อ่านรุ่นของ MFG Unlocker ไม่ได้: {0}
No MFG Unlocker release with a zip was found. ||| ไม่พบรุ่นของ MFG Unlocker ที่มีไฟล์ zip
Choose an MFG Unlocker version to download: ||| เลือกเวอร์ชัน MFG Unlocker ที่ต้องการดาวน์โหลด:
Install an older MFG Unlocker ||| ติดตั้ง MFG Unlocker รุ่นเก่า
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| ลบ MFGUnlocker.dll จาก {0} ใช่ไหม? มอดอื่นจะไม่ถูกแตะต้อง
Could not install MFG Unlocker: {0} ||| ติดตั้ง MFG Unlocker ไม่ได้: {0}
The zip has no MFGUnlocker.dll. ||| ไฟล์ zip ไม่มี MFGUnlocker.dll
(newest) ||| (ล่าสุด)
Select Version (+ Pre-Release) ||| เลือกบิลด์ (ทั้งหมด)
Stable Last ||| เวอร์ชันเสถียรล่าสุด
Controller Navigation: ON ||| นำทางด้วยจอย: เปิด
Controller Navigation: OFF ||| นำทางด้วยจอย: ปิด
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| ใช้จอย Xbox (XInput) เลื่อนดูในลอนเชอร์: ปุ่มทิศทางหรือสติกซ้ายเพื่อเลื่อน A เลือก B ย้อนกลับ LB/RB สลับหน้า หยุดชั่วคราวขณะเกมทำงาน จอย PlayStation ใช้ได้ผ่าน Steam Input หรือ DS4Windows
Delete the selected local save. GitHub saves cannot be deleted. ||| ลบเซฟในเครื่องที่เลือก เซฟจาก GitHub ลบไม่ได้
Only local saves can be deleted. Saves from GitHub are not affected. ||| ลบได้เฉพาะเซฟในเครื่องเท่านั้น เซฟจาก GitHub ไม่ได้รับผลกระทบ
Delete this local save? This cannot be undone. ||| ลบเซฟในเครื่องนี้ใช่ไหม? ไม่สามารถย้อนกลับได้
Could not delete the save: {0} ||| ลบเซฟไม่สำเร็จ: {0}
Deleted {0}. ||| ลบ {0} แล้ว
Quit ||| ออก
Quit Americas Launcher? ||| ออกจาก Americas Launcher หรือไม่?
Game ||| เกม
Runners & Storage ||| รันเนอร์และพื้นที่จัดเก็บ
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| ตรวจสอบ folders.txt และย้ายโฟลเดอร์ที่ค้างอยู่ใน Darner ให้เสร็จ จากนั้นรีเฟรชหน้า
Check the Vodka data folder in Launch Options before managing saves. ||| ตรวจสอบโฟลเดอร์ข้อมูลของ Vodka ในตัวเลือกการเปิดเกมก่อนจัดการไฟล์บันทึก
Limit startup update checks to once every 10 hours ||| ตรวจหาการอัปเดตเมื่อเริ่มโปรแกรมไม่เกินหนึ่งครั้งทุก 10 ชั่วโมง
Uninstall Darner… ||| ถอนการติดตั้ง Darner…
Uninstall ReVIctory… ||| ถอนการติดตั้ง ReVIctory…
Saves, data and mods are kept by default. ||| ตามค่าเริ่มต้นจะเก็บไฟล์บันทึกเกม ข้อมูล และม็อดไว้
Delete only {0}? Other files are kept. ||| ลบเฉพาะ {0} หรือไม่ ไฟล์อื่นจะยังอยู่
Remove {0} and its local files? The game folder is kept. ||| ลบ {0} และไฟล์ในเครื่องหรือไม่ โฟลเดอร์เกมจะยังอยู่
Clear this box to also delete saves, data and mods. ||| เอาเครื่องหมายถูกออกเพื่อลบไฟล์บันทึกเกม ข้อมูล และม็อดด้วย
Keep saves, data and mods ||| เก็บไฟล์บันทึกเกม ข้อมูล และม็อดไว้
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| ลบเฉพาะ bin\larp.exe หรือไม่ ไฟล์อื่นในโฟลเดอร์ที่กำหนดเองนี้จะยังอยู่
Launcher updates ||| การอัปเดตตัวเปิดเกม
Yes ||| ใช่
No ||| ไม่
Folders ||| โฟลเดอร์
soon ||| เร็วๆ นี้
Update Available ||| มีการอัปเดตใหม่
Launcher Language ||| ภาษาของลอนเชอร์
Show Runners Name: ON ||| แสดงชื่อ runner: เปิด
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| แสดงชื่อ runner บน Discord ขณะเกมทำงาน ปิดเพื่อแสดงเฉพาะ GTA VI
Pipeline / shared cache for CNF ||| แคช Pipeline / แคชที่ใช้ร่วมกันของ CNF
Pipeline / shared cache for Original CNF ||| แคช Pipeline / แคชที่ใช้ร่วมกันของ Original CNF
Pipeline / shared cache for Larpcity ||| แคช Pipeline / แคชที่ใช้ร่วมกันของ Larpcity
Pipeline / shared cache for Larp-AMD ||| แคช Pipeline / แคชที่ใช้ร่วมกันของ Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| แสดงสถานะ Americas Launcher บน Discord ขณะที่เปิดตัวเรียกใช้งานอยู่
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| แสดงชื่อ Build ที่ใช้งานอยู่บน Discord ขณะที่เกมทำงานอยู่ ปิดเพื่อแสดงเฉพาะ GTA VI
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| หากความปลอดภัยของ Windows แจ้งเตือนเกี่ยวกับ Original CNF ให้คงการบล็อกไฟล์ไว้ ตรวจสอบแหล่งดาวน์โหลดและขอให้ผู้ดูแลรันเนอร์ตรวจสอบคำเตือนก่อนเรียกใช้
Mods for CNF may not work yet. This has not been tested. ||| ม็อดสำหรับ CNF อาจยังใช้ไม่ได้ เนื่องจากยังไม่ได้ทดสอบ
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods หากไม่มี Launcher จะสร้างให้ ไม่สามารถเปลี่ยนโฟลเดอร์ได้ที่นี่
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| ค้นหาอัตโนมัติ: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves เนื่องจาก Title ID ของแต่ละเครื่องต่างกัน Launcher จะค้นหาให้ ไม่สามารถเปลี่ยนโฟลเดอร์ได้ที่นี่
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| ยังไม่พบ เปิด CNF หนึ่งครั้งเพื่อสร้างโฟลเดอร์ data\TITLE_ID\saves แล้วกดรีเฟรช
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| ยังไม่พบ เปิด CNF หนึ่งครั้งเพื่อสร้างโฟลเดอร์ data\TITLE_ID แล้วกลับมาเปิดหน้านี้อีกครั้ง
Play Series S ||| เล่นแบบ Series S
Play Series X ||| เล่นแบบ Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| รวมลิงก์ GitHub ของ Runner ไว้ที่นี่ คลิก Runner เพื่อเปิดหน้าเว็บในเบราว์เซอร์
Which runner's saves do you want to bring back? ||| ต้องการกู้คืนเซฟของ Runner ตัวใด?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| ยังไม่มีข้อมูลสำรอง saves.old ให้กู้คืน ระบบจะสำรองข้อมูลเมื่อกดติดตั้งครั้งแรก
Restore the original saves for {0}? ||| ต้องการกู้คืนเซฟเดิมของ {0} หรือไม่
The oldest backup is from {0}. ||| สำเนาสำรองที่เก่าที่สุดสร้างเมื่อ {0}
Your current saves will move to saves.replaced and replace any previous copy there. ||| เซฟปัจจุบันจะถูกย้ายไปยังโฟลเดอร์ saves.replaced และแทนที่สำเนาเดิมในโฟลเดอร์นั้นหากมีอยู่
Re-Saved: {0}. ||| กู้คืนเซฟแล้ว: {0}
Installed {0} into {1}. ||| ติดตั้ง {0} ไปยัง {1} แล้ว
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| เปิด {0} หนึ่งครั้งก่อนเพื่อสร้างโฟลเดอร์เซฟ (data\<TITLE_ID>\saves) ยังไม่มีการติดตั้งอะไรลงไปที่นั่น
Choose a save in the list first. ||| เลือกเซฟจากรายการก่อน
Loading saves... ||| กำลังโหลดเซฟ...
No saves in the list yet. ||| ยังไม่มีเซฟในรายการ
Wait until CNF has finished. ||| รอจนกว่า CNF จะทำงานเสร็จ
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| ตั้งค่าโฟลเดอร์เกมในหน้าตั้งค่าก่อน ระบบจะบันทึกตำแหน่งลงใน game-dir.txt
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| การติดตั้งจะดาวน์โหลด larp.zip แตกไฟล์ และบันทึกตำแหน่งโฟลเดอร์เกมลงใน game-dir.txt ส่วนการเล่นจะเรียกใช้ series-s.cmd หรือ series-x.cmd
Downloads the newest larp.zip. ||| ดาวน์โหลด larp.zip เวอร์ชันล่าสุด
Different build ||| บิลด์ต่างกัน
Installed build: {0}. Use Install to switch to {1}. ||| บิลด์ที่ติดตั้ง: {0} กดติดตั้งเพื่อเปลี่ยนเป็น {1}
Install save ||| ติดตั้งเซฟเกม
(applied) ||| (นำไปใช้แล้ว)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| การดำเนินการนี้จะลบ victory.exe และโฟลเดอร์ {0} ทั้งหมด รวมถึงการตั้งค่า แคช และเซฟเกม ต้องการดำเนินการต่อหรือไม่?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| การดำเนินการนี้จะลบ darner.exe และโฟลเดอร์ {0} ทั้งหมด รวมถึงการตั้งค่า แคช ไฟล์ NVIDIA และเซฟเกมของ Darner ต้องการดำเนินการต่อหรือไม่?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| ลบ ViceX-Darner (vicex.dll และโฟลเดอร์ vicex) จาก: {0} หรือไม่? ม็อดอื่นจะไม่ได้รับผลกระทบ
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| ลบ worldsmith.dll จาก: {0} หรือไม่? ม็อดอื่นจะไม่ได้รับผลกระทบ
Could not check for updates (offline?). ||| ตรวจสอบอัปเดตไม่สำเร็จ (ไม่ได้เชื่อมต่ออินเทอร์เน็ต?)
Could not check the release page: {0} ||| ตรวจสอบหน้ารายการเวอร์ชันไม่สำเร็จ: {0}
Could not delete everything about ReVIctory: {0} ||| ลบข้อมูลทั้งหมดของ ReVIctory ไม่สำเร็จ: {0}
Could not delete everything about darner: {0} ||| ลบข้อมูลทั้งหมดของ Darner ไม่สำเร็จ: {0}
Could not delete everything: {0} ||| ลบข้อมูลทั้งหมดไม่สำเร็จ: {0}
Could not delete victory.exe: {0} ||| ลบ victory.exe ไม่สำเร็จ: {0}
Could not install ViceX-Darner: {0} ||| ติดตั้ง ViceX-Darner ไม่สำเร็จ: {0}
Could not install World Smith Trainer VI: {0} ||| ติดตั้ง World Smith Trainer VI ไม่สำเร็จ: {0}
Could not load the CNF releases: {0} ||| โหลดรายการเวอร์ชัน CNF ไม่สำเร็จ: {0}
Could not load the ReVIctory releases: {0} ||| โหลดรายการเวอร์ชัน ReVIctory ไม่สำเร็จ: {0}
Could not load the fix releases: {0} ||| โหลดรายการเวอร์ชันแพตช์แก้ไขไม่สำเร็จ: {0}
Could not load the other releases from the release page: {0} ||| โหลดเวอร์ชันอื่นจากหน้ารายการเวอร์ชันไม่สำเร็จ: {0}
Could not load the saves list: {0} ||| โหลดรายการเซฟเกมไม่สำเร็จ: {0}
Could not make the saves.old backup: {0} ||| สร้างไฟล์สำรอง saves.old ไม่สำเร็จ: {0}
Could not open the file: {0} ||| เปิดไฟล์ไม่สำเร็จ: {0}
Could not read the CNF release page: {0} ||| อ่านหน้ารายการเวอร์ชัน CNF ไม่สำเร็จ: {0}
Could not read the ViceX-Darner release page: {0} ||| อ่านหน้ารายการเวอร์ชัน ViceX-Darner ไม่สำเร็จ: {0}
Could not read the World Smith Trainer VI release page: {0} ||| อ่านหน้ารายการเวอร์ชัน World Smith Trainer VI ไม่สำเร็จ: {0}
Could not read the fix releases: {0} ||| อ่านรายการเวอร์ชันแพตช์แก้ไขไม่สำเร็จ: {0}
Could not start Foxhound.exe: {0} ||| เปิด Foxhound.exe ไม่สำเร็จ: {0}
Could not start darner.exe: {0} ||| เปิด darner.exe ไม่สำเร็จ: {0}
Re-Save failed: {0} ||| บันทึกซ้ำไม่สำเร็จ: {0}
Failed to delete Darner cache: {0} ||| ลบแคช Darner ไม่สำเร็จ: {0}
Failed to delete the CNF cache: {0} ||| ลบแคช CNF ไม่สำเร็จ: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| การเปลี่ยนแปลงจะถูกบันทึกลงใน {0} ทันที บางรายการจะมีผลเมื่อเปิดเกมครั้งถัดไป
Not written: {0} ||| ไม่ได้บันทึก: {0}
Install failed (is the game still running?): {0} ||| ติดตั้งไม่สำเร็จ (เกมยังเปิดอยู่หรือไม่?): {0}
Delete failed (is the game still running?): {0} ||| ลบไม่สำเร็จ (เกมยังเปิดอยู่หรือไม่?): {0}
Downloading larp.zip... ||| กำลังดาวน์โหลด larp.zip...
Downloading victory.exe... ||| กำลังดาวน์โหลด victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| ดาวน์โหลด leila.exe เวอร์ชันล่าสุดลงในโฟลเดอร์ที่คุณเลือก
Downloads the newest victory.exe. ||| ดาวน์โหลด victory.exe เวอร์ชันล่าสุด
Deletes the victory.exe in the game folder. ||| ลบ victory.exe ในโฟลเดอร์เกม
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| ลบ victory.exe และโฟลเดอร์ revictory ใน %LOCALAPPDATA% (การตั้งค่า แคช และเซฟเกม)
Install darner.exe first (Install last or Install old). ||| ติดตั้ง darner.exe ก่อน (ติดตั้งเวอร์ชันล่าสุดหรือเวอร์ชันเก่า)
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| ติดตั้งเวอร์ชันล่าสุดจะดาวน์โหลด victory.exe ตัวล่าสุด ส่วนติดตั้งเวอร์ชันเก่าจะให้เลือกเวอร์ชันใดก็ได้
No Windows fix was found in the releases. ||| ไม่พบแพตช์แก้ไขสำหรับ Windows ในรายการเวอร์ชัน
No darner.exe is in that folder yet. Click Install to download it there. ||| ยังไม่มี darner.exe ในโฟลเดอร์นั้น คลิกติดตั้งเพื่อดาวน์โหลดลงในโฟลเดอร์ดังกล่าว
No releases with a larp.zip were found. ||| ไม่พบเวอร์ชันที่มี larp.zip
No releases with a leila.exe were found. ||| ไม่พบเวอร์ชันที่มี leila.exe
No releases with a victory.exe were found. ||| ไม่พบเวอร์ชันที่มี victory.exe
Open Release ||| เปิดหน้าเวอร์ชัน
Open this build's test report on portwatch-vi.xyz ||| เปิดรายงานการทดสอบ Build นี้บน portwatch-vi.xyz
Open this project's repository ||| เปิดคลังซอร์สโค้ดของโปรเจกต์นี้
Opens portwatch-vi.xyz in your browser to report a test. ||| เปิด portwatch-vi.xyz ในเบราว์เซอร์เพื่อรายงานผลการทดสอบ
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| เลือก victory.exe ที่คุณนำมาวางเอง ระบบจะถือว่าดาวน์โหลดแล้ว หากไม่ตรงกับเวอร์ชันใดจะแสดงว่าไม่ทราบเวอร์ชัน
Pick an earlier release of leila.exe. ||| เลือก leila.exe เวอร์ชันก่อนหน้า
Pick any ReVIctory release. ||| เลือก ReVIctory เวอร์ชันใดก็ได้
Pick any release. ||| เลือกเวอร์ชันใดก็ได้
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| เลือกโฟลเดอร์ที่มี darner.exe (โฟลเดอร์ที่มีไฟล์ exe ของเกม) โดยไม่มีการดาวน์โหลดไฟล์
Stop the game before deleting ReVIctory. ||| ปิดเกมก่อนลบ ReVIctory
Stop the game before deleting victory.exe. ||| ปิดเกมก่อนลบ victory.exe
The file must be victory.exe. ||| ไฟล์ต้องเป็น victory.exe
Wait until victory.exe has finished. ||| รอจนกว่า victory.exe จะทำงานเสร็จ
Choose the victory.exe you added yourself ||| เลือก victory.exe ที่คุณเพิ่มเอง
Checking victory.exe against all releases... ||| กำลังตรวจสอบ victory.exe เทียบกับทุกเวอร์ชัน...
Choose a release of leila.exe to download: ||| เลือกเวอร์ชัน leila.exe ที่ต้องการดาวน์โหลด:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| เลือกโฟลเดอร์สำหรับ leila.exe (Leila จะตั้งค่าโฟลเดอร์เกมเมื่อเปิดครั้งแรก)
Closest effort to playable ||| โปรเจกต์ที่ใกล้พร้อมเล่นมากที่สุด
CNF Mods Folder ||| โฟลเดอร์ม็อด CNF
CNF Save folder ||| โฟลเดอร์เซฟ CNF
Install "{0}" into: ||| ติดตั้ง "{0}" ลงใน:
Top 10 of The race, from ||| 10 อันดับแรกของการแข่งขัน จาก
The options of the game's F10 menu. Each change is written to settings.ini. ||| ตัวเลือกจากเมนู F10 ในเกม การเปลี่ยนแปลงแต่ละรายการจะถูกบันทึกลงใน settings.ini
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 แสดงแผงประสิทธิภาพ (FPS เวลาเรนเดอร์เฟรม และหน่วยความจำ) ส่วน F10 เปิดเมนูตั้งค่า Upscaler (DLSS หรือ FSR) พร้อมโหมดและความคมชัด การสร้างเฟรม (DLSS หรือ FSR) และ Reflex โดยจะบันทึกไว้สำหรับการเปิดเกมครั้งถัดไป
FSR 4 (experimental) ||| FSR 4 (ทดลอง)
Frame rate ||| อัตราเฟรม
Graphical fidelity ||| ความสมจริงของกราฟิก
Memory use ||| การใช้หน่วยความจำ
GPU: N/A ||| GPU: ไม่ระบุ
Game executable (*.exe) ||| ไฟล์เปิดเกม (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} เรนเดอร์ภาพตามความละเอียดต้นทางแล้วอัปสเกลเป็นความละเอียดปลายทาง
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} เรนเดอร์ภาพที่ความละเอียดนี้แล้วอัปสเกลเป็น 1080p
by {0} ||| โดย {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| ยังไม่มี darner-settings.txt ให้เปิด Darner หนึ่งครั้ง เกมจะสร้างไฟล์นี้ขึ้นมา
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| เชื่อมต่อ git.gtahub.st ไม่สำเร็จ เว็บไซต์อาจถูกบล็อกบนเครือข่ายของคุณหรือไม่สามารถใช้งานได้ชั่วคราว ตรวจสอบการเชื่อมต่ออินเทอร์เน็ต (หรือลองใช้เครือข่ายอื่น) แล้วลองอีกครั้ง
Check manually added CNF ||| ตรวจสอบ CNF ที่เพิ่มเอง
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| เลือกโฟลเดอร์ CNF-Larp ที่คุณนำมาวางเอง จากนั้นระบบอัปเดต แคชที่ใช้ร่วมกัน และเซฟเกมจะใช้โฟลเดอร์นั้น
Move CNF folder ||| ย้ายโฟลเดอร์ CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| ดาวน์โหลด worldsmith.dll เวอร์ชันล่าสุด
Original CNF Mods Folder ||| โฟลเดอร์ม็อด Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| ม็อดของ Original CNF ยังใช้งานไม่ได้ ยังไม่ได้ทดสอบ
Larpcity (Community) Mods Folder ||| โฟลเดอร์ม็อด Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| โฟลเดอร์ม็อดที่อยู่ในโฟลเดอร์ Community CNF-Larp ตัวเปิดจะสร้างให้หากไม่มี ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้จากที่นี่
Larp-AMD Mods Folder ||| โฟลเดอร์ม็อด Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| โฟลเดอร์ม็อดที่อยู่ในโฟลเดอร์ Larp-AMD ตัวเปิดจะสร้างให้หากไม่มี ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้จากที่นี่
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| ติดตั้ง worldsmith.dll ลงในรันเนอร์ที่คุณเลือก: Darner, VIctory Based Runners, Vodka, Community CNF-Larp และ Larp-AMD ไม่รวม Original CNF
Choose a World Smith Trainer VI version to download: ||| เลือกเวอร์ชัน World Smith Trainer VI ที่จะดาวน์โหลด:
Install an older World Smith Trainer VI ||| ติดตั้งเวอร์ชันเก่าของ World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| อ่านรายการเวอร์ชัน World Smith Trainer VI ไม่สำเร็จ: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| ไม่พบเวอร์ชัน World Smith Trainer VI ที่มี worldsmith.dll
Broken for now. It will be fixed later. ||| ยังใช้งานไม่ได้ในขณะนี้ จะได้รับการแก้ไขภายหลัง
Please continue from the log below. ||| โปรดดำเนินการต่อในบันทึกการทำงานด้านล่าง
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| การติดตั้งจะดาวน์โหลด larp.zip แตกไฟล์ แล้วเรียกใช้ configure.cmd ในบันทึกการทำงานด้านล่าง ส่วนการเล่นจะเรียกใช้ series-s.cmd หรือ series-x.cmd
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| ตั้งค่าโฟลเดอร์เกมในหน้าตั้งค่าก่อน configure.cmd จะถามตำแหน่งนี้เป็นคำถามแรก
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| ดาวน์โหลดด้วยตนเองแล้วตั้งค่าโดยเลือกโฟลเดอร์ CNF ผ่านไอคอนรูปเฟืองด้านขวาบน
(please extract the file from the zip) ||| (โปรดแตกไฟล์ออกจาก ZIP)
Set default folder ||| ตั้งค่าโฟลเดอร์เริ่มต้น
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| กลับไปใช้โฟลเดอร์ CNF-Larp มาตรฐานใน AppData โดยจะไม่มีการย้ายไฟล์
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| ย้ายโฟลเดอร์ CNF-Larp ทั้งหมดไปยังตำแหน่งอื่น จากนั้นระบบอัปเดต แคชที่ใช้ร่วมกัน และเซฟเกมจะใช้ตำแหน่งใหม่
Choose the CNF-Larp folder ||| เลือกโฟลเดอร์ CNF-Larp
Choose where to move CNF-Larp ||| เลือกตำแหน่งที่จะย้าย CNF-Larp ไปไว้
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| โฟลเดอร์นี้ดูเหมือนไม่ใช่ CNF-Larp โปรดเลือกโฟลเดอร์ที่มี bin\larp.exe, series-s.cmd หรือ series-x.cmd
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| โฟลเดอร์ CNF-Larp จะถูกย้ายไปยังตำแหน่งใหม่ การย้ายอาจทำให้การตั้งค่าระบบที่อ้างถึงโฟลเดอร์เดิมใช้งานไม่ได้ เช่น ทางลัดหรือลิงก์ ต้องการดำเนินการต่อหรือไม่?
CNF is not installed here, so there is nothing to move. ||| ไม่ได้ติดตั้ง CNF ไว้ที่นี่ จึงไม่มีข้อมูลให้ย้าย
A folder named CNF-Larp already exists in {0}. Pick another place. ||| มีโฟลเดอร์ชื่อ CNF-Larp อยู่ใน {0} แล้ว โปรดเลือกตำแหน่งอื่น
Could not move CNF-Larp: {0} ||| ย้าย CNF-Larp ไม่สำเร็จ: {0}
CNF-Larp was moved to: {0} ||| ย้าย CNF-Larp ไปยัง: {0} แล้ว
Pick a place outside the CNF-Larp folder. ||| เลือกตำแหน่งภายนอกโฟลเดอร์ CNF-Larp
Preparing the move... ||| กำลังเตรียมการย้าย...
Moving CNF-Larp: {0}% ({1} of {2}) ||| กำลังย้าย CNF-Larp: {0}% ({1} จาก {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| ค้นหาโดยอัตโนมัติในโฟลเดอร์ CNF-Larp: data\<TITLE_ID>\saves โดย Title ID ของแต่ละเครื่องจะแตกต่างกัน Launcher จึงค้นหาให้โดยอัตโนมัติ ไม่สามารถเปลี่ยนโฟลเดอร์จากหน้านี้ได้
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| โฟลเดอร์ม็อดภายในโฟลเดอร์ CNF-Larp หากไม่มี Launcher จะสร้างให้โดยอัตโนมัติ ไม่สามารถเปลี่ยนโฟลเดอร์จากหน้านี้ได้
# ---- Thai UI polishing
1080p class: Series S (lightest) ||| ระดับ 1080p: Series S (เบาที่สุด)
1440p: Series X (tested) ||| 1440p: Series X (ผ่านการทดสอบ)
4K: Series X profile ||| 4K: โปรไฟล์ Series X
Fullscreen (borderless) ||| เต็มหน้าจอ (ไร้ขอบ)
Borderless window ||| หน้าต่างไร้ขอบ
Window with a title bar ||| หน้าต่างแบบมีแถบชื่อ
30 fps (the title's own) ||| 30 FPS (ค่าเดิมของเกม)
60 fps (experimental) ||| 60 FPS (ทดลอง)
Detail on demand ||| โหลดรายละเอียดเมื่อจำเป็น
All detail loaded ||| โหลดรายละเอียดทั้งหมด
Normal ||| ปกติ
Above normal ||| สูงกว่าปกติ
Profile 1 ||| โปรไฟล์ 1
Profile 2 ||| โปรไฟล์ 2
Profile 3 ||| โปรไฟล์ 3
Profile 4 ||| โปรไฟล์ 4
Installed in {0} (release {1}) ||| ติดตั้งใน {0} (เวอร์ชัน {1})
Installed in {0} ||| ติดตั้งใน {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| บันทึกใน {0} แล้ว FoxHound จะอ่านการตั้งค่าเมื่อเปิดใช้งาน โดยคงค่าที่ไม่ได้แสดงในหน้านี้ไว้ตามเดิม
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| ยังไม่มีการตั้งค่า FoxHound ให้เปิด Foxhound.exe หนึ่งครั้งและเลือกโฟลเดอร์เกม จากนั้นการตั้งค่าจะแสดงที่นี่
Latest release: {0}. Click Install to download it. ||| เวอร์ชันล่าสุด: {0} คลิกติดตั้งเพื่อดาวน์โหลด
A new release is available ({0} -> {1}). Click Install to update. ||| มีเวอร์ชันใหม่ ({0} -> {1}) คลิกติดตั้งเพื่ออัปเดต
Exe runs ||| เปิดไฟล์ EXE ได้
First frame ||| แสดงภาพเฟรมแรกได้
Main menu ||| เมนูหลัก
In the world ||| เข้าสู่โลกของเกมได้
Playable ||| สามารถเล่นได้
Complete ||| สมบูรณ์
Groundwork ||| อยู่ในขั้นวางรากฐาน
RT on ||| เปิด Ray Tracing
RT off ||| ปิด Ray Tracing
{n0} testers · {n1} with evidence ||| ผู้ทดสอบ {n0} คน · มีหลักฐาน {n1} รายการ
Updated ||| อัปเดตแล้ว
Updated: {0} ||| อัปเดตเมื่อ: {0}
GitHub ↗ ||| เปิด GitHub ↗
No GitHub URL set yet. Set it in Custom Runners above. ||| ยังไม่ได้ระบุ URL ของ GitHub ให้ตั้งค่าในส่วน Runner แบบกำหนดเองด้านบน
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| ล้างค่าแล้ว ปุ่มของ Runner นี้จะใช้งานไม่ได้จนกว่าจะระบุ URL ของ GitHub
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
0 (off) ||| 0 (ปิด)
0% (off) ||| 0% (ปิด)
1 (off) ||| 1 (ปิด)
1 level down ||| ลดลง 1 ระดับ
10% ||| 10%
100% (max) ||| 100% (สูงสุด)
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
2 levels down ||| ลดลง 2 ระดับ
20% ||| 20%
2x ||| 2x
30% ||| 30%
3x ||| 3x
40% ||| 40%
4x ||| 4x
50% ||| 50%
5x ||| 5x
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| อัตราเฟรมที่เกมตั้งไว้ข้างค่าจำกัด ยังไม่พบตัวอ่านค่านี้ มีผลทันที
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| ความแรงการเพิ่มความคมระดับที่สอง (ส่วนขั้นสูง) ยังไม่พบตัวอ่านค่านี้ มีผลทันที
Add variable ||| เพิ่มตัวแปร
Aim and speed vignette ||| ขอบมืดตอนเล็งและวิ่งเร็ว
All files ||| ทุกไฟล์
Asynchronous compute ||| Asynchronous compute
Community CNF-Larp ||| CNF-Larp ของชุมชน
Community Larp for AMD Gpu ||| Community Larp สำหรับการ์ด AMD
Damage models ||| โมเดลความเสียหาย
Damage models of vehicles and objects. Takes effect at once. ||| โมเดลความเสียหายของยานพาหนะและวัตถุ มีผลทันที
Dark screen edges ||| ขอบจอมืด
Data is fetched live from  ||| ข้อมูลดึงมาแบบสดจาก 
Decal quality ||| คุณภาพ Decal
Decoration texture shift ||| การเลื่อนความละเอียดพื้นผิวตกแต่ง
Deep surface quality ||| คุณภาพพื้นผิวลึก
Delete everything in the mods folder of {0}? ||| ลบทุกอย่างในโฟลเดอร์ม็อดของ {0} ใช่หรือไม่?
Depth of field ||| ระยะชัดลึก
Desired frame rate ||| อัตราเฟรมที่ต้องการ
Detail bias of vehicles. Takes effect at once. ||| ค่าปรับรายละเอียดของยานพาหนะ มีผลทันที
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| จอรีเฟรชหนึ่งเฟรม ค่านี้กำหนดอัตราเฟรมเฉพาะเมื่อจำกัดอัตราเฟรมเป็น 0 มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Distance scale of grass detail. Takes effect at once. ||| สเกลระยะรายละเอียดของหญ้า มีผลทันที
Distance scale of object detail. Takes effect at once. ||| สเกลระยะรายละเอียดของวัตถุ มีผลทันที
DualSense (native) ||| DualSense (ตัวเครื่อง)
Every 4 frames ||| ทุก 4 เฟรม
Every frame ||| ทุกเฟรม
Foxhound.exe was not found in the zip. ||| ไม่พบ Foxhound.exe ในไฟล์ zip
Frame generator ||| ตัวสร้างเฟรม
Frame-rate cap ||| จำกัดอัตราเฟรม
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| จำนวนเฟรมต่อวินาทีที่เกมตั้งเป้าไว้ มีผลทันที
Fur display quality ||| คุณภาพการแสดงขน
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
Gamepad ||| จอยเกม
Gamma ||| Gamma
Global illumination quality ||| คุณภาพ Global illumination
Graphics quality preset ||| ค่าตั้งคุณภาพกราฟิกล่วงหน้า
Grass detail distance ||| ระยะรายละเอียดหญ้า
Grass shadows ||| เงาหญ้า
Hair memory budget ||| งบหน่วยความจำของเส้นผม
Hair simulation quality ||| คุณภาพการจำลองเส้นผม
Hardware ||| ฮาร์ดแวร์
Height of the water reflection. Takes effect at once. ||| ความสูงของภาพสะท้อนน้ำ มีผลทันที
Height-map shadow quality ||| คุณภาพเงาจากแผนที่ความสูง
High-detail vehicles ||| ยานพาหนะรายละเอียดสูง
Highest texture quality of people's props. Takes effect at once. ||| คุณภาพพื้นผิวสูงสุดของ props ของตัวละคร มีผลทันที
Highest texture quality of people. Takes effect at once. ||| คุณภาพพื้นผิวสูงสุดของตัวละคร มีผลทันที
Highest texture quality of vehicles. Takes effect at once. ||| คุณภาพพื้นผิวสูงสุดของยานพาหนะ มีผลทันที
Highest texture quality of weapons. Takes effect at once. ||| คุณภาพพื้นผิวสูงสุดของอาวุธ มีผลทันที
Imposter quality ||| คุณภาพ Imposter
Input: {0} ||| อินพุต: {0}
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install ดาวน์โหลดเวอร์ชัน nvidia-FULL หรือ amd-FULL จาก github.com/larpcity/larp แล้วรัน configure.cmd ในล็อกด้านล่าง Play รัน series-s.cmd หรือ series-x.cmd
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install ดาวน์โหลดเวอร์ชัน zip จาก git.gtahub.st/github/iceboerg00--larp-amd แล้วรัน configure.cmd ในล็อกด้านล่าง Play รัน series-s.cmd หรือ series-x.cmd
Installed for: {0} ||| ติดตั้งสำหรับ: {0}
Installed: {0} (up to date). ||| ติดตั้งแล้ว: {0} (เป็นเวอร์ชันล่าสุด)
Installed: {0}. Update available: {1}. ||| ติดตั้งแล้ว: {0} มีอัปเดตใหม่: {1}
Installing {0}... ||| กำลังติดตั้ง {0}...
Keyboard ||| คีย์บอร์ด
Larp-AMD ||| Larp-AMD
Latest version: {0} ||| เวอร์ชันล่าสุด: {0}
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| เปิดไฟล์ตัวเลือกการเปิดเกมไม่ได้ ({0}) การเปลี่ยนแปลงจะไม่ถูกบันทึกจนกว่าจะเริ่มตัวเรียกใหม่
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| อ่านไฟล์ตัวเลือกการเปิดเกมไม่ได้ ({0}) การเปลี่ยนแปลงจะไม่ถูกบันทึกจนกว่าจะเริ่มตัวเรียกใหม่
Launch options could not be read ({0}). The file was kept as {1}. ||| อ่านไฟล์ตัวเลือกการเปิดเกมไม่ได้ ({0}) ไฟล์ถูกเก็บไว้เป็น {1}
Left out ||| ไม่รวม
Lens flare ||| แฟลร์เลนส์
Lens flare resolution shift ||| การเลื่อนความละเอียดแฟลร์เลนส์
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| แฟลร์เลนส์ ปิดเพื่อลบออก (แพตช์เฉพาะไฟล์ 1.0.2.1 บิลด์อื่นจะไม่ถูกแตะ) เปิดคือค่าของเกม ต้องเริ่มใหม่
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| ให้เกมประมวลผลงานผ่านคิว asynchronous compute มีผลทันที
Lets the title use its transfer queues. Takes effect at once. ||| ให้เกมใช้คิวการถ่ายโอนข้อมูล มีผลทันที
Light through thin surfaces ||| แสงผ่านพื้นผิวบาง
Lighting quality ||| คุณภาพแสง
Local shadow quality ||| คุณภาพเงาจากแสงท้องถิ่น
Long shadows ||| เงายาว
Long shadows. Takes effect at once. ||| เงายาว มีผลทันที
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| ความยาวเบลอสูงสุด (ค่าเริ่มต้นของเกมคือ 16) มีผลทันที
Map multisampling ||| Multisampling ของแผนที่
Memory ||| หน่วยความจำ
Memory budget of hair on the card. Takes effect at once. ||| งบหน่วยความจำของเส้นผมบนการ์ด มีผลทันที
Mirror quality ||| คุณภาพกระจก
Motion blur ||| เบลอตามการเคลื่อนไหว
Motion blur limit ||| ขีดจำกัดเบลอตามการเคลื่อนไหว
Motion blur scale ||| ระดับเบลอตามการเคลื่อนไหว
Multisampling of the map. Takes effect at once. ||| Multisampling ของแผนที่ มีผลทันที
Object detail distance ||| ระยะรายละเอียดวัตถุ
Original CNF ||| CNF ดั้งเดิม
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| ขนาดภาพที่เกมเรนเดอร์: หน้าต่าง บัฟเฟอร์ และเป้าหมายที่คำนวณจากขนาดเอาต์พุต (ขนาดการเรนเดอร์เป็นส่วนหนึ่งของค่านี้) มีผลตอนเริ่มเกมครั้งถัดไป (เกมสร้างหน้าต่างและบัฟเฟอร์ที่ขนาดนี้ครั้งเดียวตอนเริ่ม)
Output: {0} ||| เอาต์พุต: {0}
Parallax occlusion quality ||| คุณภาพ Parallax occlusion
Particle quality ||| คุณภาพอนุภาค
Particle shadows ||| เงาอนุภาค
People props texture limit ||| ขีดจำกัดพื้นผิว props ของตัวละคร
People texture limit ||| ขีดจำกัดพื้นผิวตัวละคร
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| ภาพที่สร้างระหว่างเฟรมของเกม: หนึ่ง สอง หรือสามภาพต่อเฟรม (2x ถึง 4x; FSR สร้างได้หนึ่งภาพ) ต้องใช้การอัพสเกลด้วย DLSS หรือ FSR มีผลทันที
Quality of decals. Takes effect at once. ||| คุณภาพ Decal มีผลทันที
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพพื้นผิวลึก (หิมะ โคลน ทรายที่เปลี่ยนรูปได้) มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of fur. Takes effect at once. ||| คุณภาพขน มีผลทันที
Quality of grass shadows. Takes effect at once. ||| คุณภาพเงาหญ้า มีผลทันที
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| คุณภาพ Imposter (ภาพแบนแทนวัตถุที่อยู่ไกล) มีผลทันที
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| คุณภาพแสงที่ผ่านพื้นผิวบาง (ใบไม้ ผ้า) มีผลทันที
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพภาพสะท้อนกระจก มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of parallax occlusion mapping. Takes effect at once. ||| คุณภาพ Parallax occlusion mapping มีผลทันที
Quality of particles. Takes effect at once. ||| คุณภาพอนุภาค มีผลทันที
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพการสะท้อน มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of shadows of see-through surfaces. Takes effect at once. ||| คุณภาพเงาของพื้นผิวโปร่งแสง มีผลทันที
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพ Subsurface scattering (ผิวหนังและอื่นๆ) มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of texture streaming. Takes effect at once. ||| คุณภาพการสตรีมพื้นผิว มีผลทันที
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพ Global illumination มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of the hair simulation. Takes effect at once. ||| คุณภาพการจำลองเส้นผม มีผลทันที
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพแสงของเอฟเฟกต์ volumetric มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพแสงบนน้ำ มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of the lighting. Takes effect at once. ||| คุณภาพแสง มีผลทันที
Quality of the ray-tracing structures. Takes effect at once. ||| คุณภาพโครงสร้าง ray tracing มีผลทันที
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพเงาจากแสงท้องถิ่น มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of the sun's screen-space shadows. Takes effect at once. ||| คุณภาพเงาพื้นที่หน้าจอของดวงอาทิตย์ มีผลทันที
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพเงาของดวงอาทิตย์ มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of the time-of-day effects. Takes effect at once. ||| คุณภาพเอฟเฟกต์ช่วงเวลาของวัน มีผลทันที
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| คุณภาพการจำลองน้ำ มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Quality of the water surface wave simulation. Takes effect at once. ||| คุณภาพการจำลองคลื่นบนผิวน้ำ มีผลทันที
Quality of the world height-map shadows. Takes effect at once. ||| คุณภาพเงาจากแผนที่ความสูงของโลก มีผลทันที
Quality of trees. Takes effect at once. ||| คุณภาพต้นไม้ มีผลทันที
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| คุณภาพเอฟเฟกต์ volumetric (หมอก ลำแสง) มีผลทันที
Quality of water. Takes effect at once. ||| คุณภาพน้ำ มีผลทันที
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching ของเอฟเฟกต์ volumetric ที่ความละเอียดไม่จำกัด มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Ray-traced distant lights ||| แสงไกลแบบ ray tracing
Ray-traced local shadows ||| เงาแสงท้องถิ่นแบบ ray tracing
Ray-traced moving shadows ||| เงาวัตถุที่เคลื่อนไหวแบบ ray tracing
Ray-traced shadows of distant lights. Takes effect at once. ||| เงาของแสงไกลแบบ ray tracing มีผลทันที
Ray-traced shadows of local lights. Takes effect at once. ||| เงาของแสงท้องถิ่นแบบ ray tracing มีผลทันที
Ray-traced shadows of moving objects. Takes effect at once. ||| เงาของวัตถุที่เคลื่อนไหวแบบ ray tracing มีผลทันที
Ray-traced shadows of the sun. Takes effect at once. ||| เงาของดวงอาทิตย์แบบ ray tracing มีผลทันที
Ray-traced sun shadows ||| เงาดวงอาทิตย์แบบ ray tracing
Ray-tracing structure quality ||| คุณภาพโครงสร้าง ray tracing
Reflection quality ||| คุณภาพการสะท้อน
Render scale (title's) ||| สเกลการเรนเดอร์ (ของเกม)
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| ขนาดการเรนเดอร์ขณะที่ DLSS หรือ FSR อัพสเกล (แต่ละด้านเป็นส่วนหนึ่งของเอาต์พุต): quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333 ปัดไปยังทวีคูณ 16 พิกเซลที่ใกล้ที่สุด มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| ความละเอียดพื้นผิวตกแต่ง (เลื่อนลงเป็นกำลังสองของ 2) มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| ความละเอียดแฟลร์เลนส์ (หารหน้าจอเป็นกำลังสองของ 2) มีผลทันที
Run (slower, smears) ||| Run (ช้ากว่า ภาพเบลอ)
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| จำนวนตัวอย่างของการสะท้อนและเงาพื้นที่หน้าจอ มีผลทันที
Saved: {0} ||| บันทึกแล้ว: {0}
Screen effects ||| เอฟเฟกต์หน้าจอ
Screen overlay ||| ภาพซ้อนหน้าจอ
Screen-space reflections on water. Takes effect at once. ||| การสะท้อนพื้นที่หน้าจอบนน้ำ มีผลทันที
Screen-space samples ||| จำนวนตัวอย่างพื้นที่หน้าจอ
See-through shadow quality ||| คุณภาพเงาพื้นผิวโปร่งแสง
Shadows of particles. Takes effect at once. ||| เงาของอนุภาค มีผลทันที
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| การเพิ่มความคมของภาพที่อัพสเกล: ใช้ของ FSR เมื่อใช้ FSR, ใช้ NVIDIA Image Scaling เมื่อใช้ DLSS, ไม่ใช้เมื่อใช้ตัวอัพสเกลของเกม การเพิ่มความคมของเกมจะไม่ทำงานเมื่อมีตัวอัพสเกล มีผลทันที
Sharpening strength (adv.) ||| ความแรงการเพิ่มความคม (ขั้นสูง)
Size under which small objects are not drawn. Takes effect at once. ||| ขนาดที่วัตถุเล็กกว่านี้จะไม่ถูกวาด มีผลทันที
Small object cull size ||| ขนาดตัดวัตถุเล็ก
Soft shadows ||| เงานุ่ม
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| เงานุ่ม มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Software ||| ซอฟต์แวร์
Some files could not be deleted: ||| ลบบางไฟล์ไม่ได้:
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| พื้นผิวที่สตรีมจะหยาบลงหนึ่งหรือสองระดับจากที่เกมขอ ทุกระยะ แต่ละระดับลดหน่วยความจำของพื้นผิวที่ใกล้ที่สุดบนการ์ดได้ราวสามในสี่ สำหรับการ์ดที่หน่วยความจำเต็ม (แถว VRAM ในแผง F9) มีผลทันที
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| ความแรงของเบลอตามการเคลื่อนไหว (ตัวคูณความยาว ค่าเริ่มต้นของเกมคือ 1) มีผลทันที
Subsurface scattering ||| Subsurface scattering
Sun screen-space shadows ||| เงาพื้นที่หน้าจอของดวงอาทิตย์
Sun shadow quality ||| คุณภาพเงาดวงอาทิตย์
Sync interval ||| ช่วงซิงค์
Temporal anti-aliasing ||| Temporal anti-aliasing
Tessellation ||| Tessellation
Tessellation level. Takes effect at once. ||| ระดับ Tessellation มีผลทันที
Tessellation of trees. Takes effect at once. ||| Tessellation ของต้นไม้ มีผลทันที
Tessellation of water. Takes effect at once. ||| Tessellation ของน้ำ มีผลทันที
Texture detail ||| รายละเอียดพื้นผิว
Texture detail distance scale, all textures. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวทั้งหมด มีผลทันที
Texture detail distance scale, buildings. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของอาคาร มีผลทันที
Texture detail distance scale, distant models. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลที่อยู่ไกล มีผลทันที
Texture detail distance scale, far models, level 1. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลไกล ระดับ 1 มีผลทันที
Texture detail distance scale, far models, level 2. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลไกล ระดับ 2 มีผลทันที
Texture detail distance scale, far models, level 3. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลไกล ระดับ 3 มีผลทันที
Texture detail distance scale, far models, level 4. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลไกล ระดับ 4 มีผลทันที
Texture detail distance scale, high-detail materials. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของวัสดุรายละเอียดสูง มีผลทันที
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลรายละเอียดสูงที่ไม่มีต้นแบบ มีผลทันที
Texture detail distance scale, high-detail models. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของโมเดลรายละเอียดสูง มีผลทันที
Texture detail distance scale, low-detail materials. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของวัสดุรายละเอียดต่ำ มีผลทันที
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของวัสดุรายละเอียดกลาง มีผลทันที
Texture detail distance scale, objects. Takes effect at once. ||| ระยะรายละเอียดพื้นผิวของวัตถุ มีผลทันที
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| การอัพเกรดรายละเอียดพื้นผิวที่สตรีมทำได้มากที่สุดต่อเฟรม มีผลทันที
Texture distance, HD models ||| ระยะพื้นผิว โมเดล HD
Texture distance, all ||| ระยะพื้นผิว ทั้งหมด
Texture distance, buildings ||| ระยะพื้นผิว อาคาร
Texture distance, distant ||| ระยะพื้นผิว ไกล
Texture distance, far 1 ||| ระยะพื้นผิว ไกล 1
Texture distance, far 2 ||| ระยะพื้นผิว ไกล 2
Texture distance, far 3 ||| ระยะพื้นผิว ไกล 3
Texture distance, far 4 ||| ระยะพื้นผิว ไกล 4
Texture distance, high mat ||| ระยะพื้นผิว วัสดุรายละเอียดสูง
Texture distance, lone HD ||| ระยะพื้นผิว HD ที่ไม่มีต้นแบบ
Texture distance, low mat ||| ระยะพื้นผิว วัสดุรายละเอียดต่ำ
Texture distance, medium mat ||| ระยะพื้นผิว วัสดุรายละเอียดกลาง
Texture distance, objects ||| ระยะพื้นผิว วัตถุ
Texture level bias ||| ค่าปรับระดับพื้นผิว
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| ค่าปรับระดับพื้นผิวด้วยมือ (ต่ำกว่า 0 คมขึ้น สูงกว่า 0 เบลอขึ้น) มีผลทันที
Texture quality ||| คุณภาพพื้นผิว
Texture quality; no reader of it was found. Takes effect at once. ||| คุณภาพพื้นผิว ยังไม่พบตัวอ่านค่านี้ มีผลทันที
Texture streaming quality ||| คุณภาพการสตรีมพื้นผิว
Texture upgrades a frame ||| การอัพเกรดพื้นผิวต่อเฟรม
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| การเบลอของสิ่งที่อยู่ใกล้หรือไกลกว่าจุดโฟกัส ปิดเพื่อลบออก เปิดคือค่าของเกม ต้องเริ่มใหม่
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| การทำให้มืดที่ด้านบน ด้านล่าง และด้านข้าง ปิดเพื่อลบออก เปิดคือค่าของเกม ต้องเริ่มใหม่
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| ขอบมืดขณะเล็งหรือเคลื่อนที่เร็ว ปิดเพื่อลบออก (การวัดแสงจะคงเดิมในช่วงนั้น) เปิดคือค่าของเกม ต้องเริ่มใหม่
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| ไดรเวอร์เริ่มเฟรมของเกมให้ช้าที่สุดเท่าที่การ์ดรับได้ ทำให้การกดจอยแสดงผลเร็วขึ้น Boost จะล็อกการ์ดไว้ที่สัญญาณนาฬิกาสูงสุดด้วย สำหรับการ์ด NVIDIA มีผลทันที
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| พื้นผิวเต็มจอที่ซ้อนทับภาพ ปิดเพื่อลบออก เปิดคือค่าของเกม ต้องเริ่มใหม่
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| ไม่ทราบเวอร์ชันที่ติดตั้ง เวอร์ชันล่าสุด: {0} กด Install เพื่อรับ
The launch options file was damaged; it was kept as {0} and rewritten. ||| ไฟล์ตัวเลือกการเปิดเกมเสียหาย เก็บไว้เป็น {0} และเขียนใหม่แล้ว
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma ของภาพ 2.4 ที่ค่าเริ่มต้น 15 ของเกม (gamma x 0.0533 + 1.6) มีผลทันที
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| ขอบมืดของภาพเอง ปิดเพื่อลบออก เปิดคือค่าของเกม ต้องเริ่มใหม่
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing ของเกม: แสง เงา การสะท้อน ปิด: ใช้การประมาณแสงแทน ซอฟต์แวร์: ray tracing ของเกมเอง ช้ากว่าและใช้หน่วยความจำการ์ดมากกว่า ฮาร์ดแวร์: รังสีทำงานบนคอร์ ray tracing ของการ์ด (ทดลอง)
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| หมายเลขค่าตั้งกราฟิกล่วงหน้าของเกม ยังไม่พบตัวอ่านค่านี้ มีผลทันที
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| เบลอตามการเคลื่อนไหวของเกม มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| ขนาดการเรนเดอร์ของเกมเป็นส่วนหนึ่งของขนาดเอาต์พุต ขณะที่ DLSS หรือ FSR อัพสเกลจะใช้ขนาดของตัวอัพสเกลแทน มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| Temporal anti-aliasing ของเกม: 0 ปิด มากกว่า 0 เปิด (1 คือค่าเริ่มต้นของเกม) มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
There is no victory.exe to delete yet. Install the runner first. ||| ยังไม่มี victory.exe ให้ลบ ติดตั้ง Runner ก่อน
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| สำรองนี้จะคงเดิมจากนี้ไป ไม่ว่าจะติดตั้งกี่ครั้ง หากต้องการนำเซฟปัจจุบันกลับมา กด Re-Save
This runner has no console selection. ||| Runner นี้ไม่มีการเลือกคอนโซล
Time-of-day quality ||| คุณภาพช่วงเวลาของวัน
Tinted see-through shadows ||| เงาพื้นผิวโปร่งแสงแบบมีสี
Tinted shadows of see-through surfaces. Takes effect at once. ||| เงาแบบมีสีของพื้นผิวโปร่งแสง มีผลทันที
Tools ||| เครื่องมือ
Top 10 of The race, from  ||| 10 อันดับแรกของ The Race จาก 
Transfer queues ||| คิวการถ่ายโอนข้อมูล
Tree quality ||| คุณภาพต้นไม้
Tree tessellation ||| Tessellation ต้นไม้
Unknown error ||| ข้อผิดพลาดที่ไม่ทราบสาเหตุ
Up to date ({0}). ||| เป็นเวอร์ชันล่าสุดแล้ว ({0})
Update available: {0} ||| มีอัปเดตใหม่: {0}
Upscaler ||| ตัวอัพสเกล
Upscaler mode ||| โหมดตัวอัพสเกล
Upscaler sharpening ||| การเพิ่มความคมของตัวอัพสเกล
VIctory Based Runners ||| Runner ที่อิงจาก VIctory
Variable-rate shading ||| Variable-rate shading
Variable-rate shading. Takes effect at once. ||| Variable-rate shading มีผลทันที
Vehicle detail bias ||| ค่าปรับรายละเอียดยานพาหนะ
Vehicle texture limit ||| ขีดจำกัดพื้นผิวยานพาหนะ
Vehicles in high detail at once. Takes effect at once. ||| จำนวนยานพาหนะรายละเอียดสูงพร้อมกัน มีผลทันที
Vignette ||| ขอบมืด
Volumetric full resolution ||| Volumetric ความละเอียดเต็ม
Volumetric lighting quality ||| คุณภาพแสง volumetric
Volumetrics quality ||| คุณภาพ volumetric
Water lighting quality ||| คุณภาพแสงบนน้ำ
Water quality ||| คุณภาพน้ำ
Water reflection height ||| ความสูงภาพสะท้อนน้ำ
Water reflection width ||| ความกว้างภาพสะท้อนน้ำ
Water screen-space reflection ||| การสะท้อนพื้นที่หน้าจอบนน้ำ
Water simulation quality ||| คุณภาพการจำลองน้ำ
Water tessellation ||| Tessellation น้ำ
Water wave simulation ||| การจำลองคลื่นน้ำ
Weapon texture limit ||| ขีดจำกัดพื้นผิวอาวุธ
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| ตัวที่สร้างภาพระหว่างเฟรมของเกม: NVIDIA DLSS frame generation หรือ AMD FSR อย่างใดอย่างหนึ่ง ใช้ได้กับตัวอัพสเกลทั้งสองแบบ มีผลทันที
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| ตัวอัพสเกลภาพ: NVIDIA DLSS หรือ AMD FSR (FSR 4 บนการ์ด AMD ที่รองรับ มิฉะนั้นใช้ FSR 3.1) แทนของเกม ซึ่งเรนเดอร์ที่สองในสามของขนาดเอาต์พุต (ปิด) มีผลทันที: เกมสร้างทรัพยากรการเรนเดอร์ใหม่
Width of the water reflection. Takes effect at once. ||| ความกว้างของภาพสะท้อนน้ำ มีผลทันที
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| เซฟปัจจุบันถูกเก็บไว้ในโฟลเดอร์สำรองชื่อ saves.old ข้างโฟลเดอร์ saves สำหรับ: {0}
boost ||| Boost
by ReTerryDavis ||| โดย ReTerryDavis
by readmet3xt-lab ||| โดย readmet3xt-lab
by recklessfish ||| โดย recklessfish
full ||| เต็ม
original CNF build ||| บิลด์ CNF ดั้งเดิม
the latest release has no darner.exe. ||| เวอร์ชันล่าสุดไม่มี darner.exe
the latest release has no {0}. ||| เวอร์ชันล่าสุดไม่มี {0}
the latest release has no {0}. Use the Releases page. ||| เวอร์ชันล่าสุดไม่มี {0} ใช้หน้า Releases
ultra ||| สูงสุด (ultra)
{0}  (experimental) ||| {0}  (ทดลอง)
{0} = {1} written to settings.ini. ||| {0} = {1} ถูกเขียนลง settings.ini แล้ว
{0} is not in the CNF folder. Install CNF again. ||| {0} ไม่อยู่ในโฟลเดอร์ CNF ติดตั้ง CNF อีกครั้ง
•  CNF ||| •  CNF
■  Stop Game ||| ■  หยุดเกม
Original CNF save folder ||| โฟลเดอร์เซฟของ CNF ดั้งเดิม
Larpcity (Community) save folder ||| โฟลเดอร์เซฟของ CNF-Larp ของชุมชน
Phone photos ||| รูปจากโทรศัพท์
Export PNG ||| ส่งออก PNG
No phone photos found. Choose the game's storage folder. ||| ไม่พบรูปภาพ โปรดเลือกโฟลเดอร์ storage ของเกม
Cannot read this folder. Choose the game's storage folder. ||| อ่านโฟลเดอร์นี้ไม่ได้ โปรดเลือกโฟลเดอร์ storage ของเกม
Cannot read this photo. Try another file or refresh. ||| อ่านรูปนี้ไม่ได้ ลองเลือกไฟล์อื่นหรือรีเฟรช
Could not export. Choose a new PNG file name. ||| ส่งออกไม่ได้ เลือกชื่อไฟล์ PNG ใหม่
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| เกมอาจไม่อ่านไฟล์ในโฟลเดอร์ saves ที่ซ้อนอยู่ โปรดสำรองข้อมูลทั้งสองโฟลเดอร์ก่อนทำการเปลี่ยนแปลง
Gimzzy save folder ||| โฟลเดอร์เซฟของ Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| ยังไม่พบ เปิด Gimzzy หนึ่งครั้งเพื่อสร้างโฟลเดอร์ data\TITLE_ID\saves แล้วกดรีเฟรช
Achievements ||| ความสำเร็จ
Only IDs and progress recorded on this PC are available. ||| แสดงเฉพาะรหัสและความคืบหน้าที่บันทึกไว้ในพีซีเครื่องนี้
Recorded {0} · Completed {1} ||| บันทึกแล้ว {0} · สำเร็จแล้ว {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| ยังไม่มีความคืบหน้าในเครื่อง LarpCity เวอร์ชัน 1.3.1 และเก่ากว่าไม่บันทึกความสำเร็จ
Some records could not be read. Check the data folder and refresh. ||| อ่านบางรายการไม่ได้ ตรวจสอบโฟลเดอร์ข้อมูลแล้วรีเฟรชรายการ
Choose data folder ||| เลือกโฟลเดอร์ข้อมูล
Larp-AMD save folder ||| โฟลเดอร์เซฟของ Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติในโฟลเดอร์ CNF-Larp-Community: data\<TITLE_ID>\saves รหัสเกมต่างกันในแต่ละคอมพิวเตอร์ ตัวเรียกใช้จึงค้นหาให้ คุณเปลี่ยนโฟลเดอร์นี้ที่นี่ไม่ได้
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติในโฟลเดอร์ CNF-Larp-AMD: data\<TITLE_ID>\saves รหัสเกมต่างกันในแต่ละคอมพิวเตอร์ ตัวเรียกใช้จึงค้นหาให้ คุณเปลี่ยนโฟลเดอร์นี้ที่นี่ไม่ได้
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
  by ReTerryDavis |||   โดย ReTerryDavis
  by TrustNo1-Coder |||   โดย TrustNo1-Coder
  by readmet3xt-lab |||   โดย readmet3xt-lab
  by recklessfish |||   โดย recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| เพิ่มโฟลเดอร์ในเครื่อง
CNF-Larp was copied to  ||| คัดลอก CNF-Larp ไปยัง 
Change Console ||| เปลี่ยนคอนโซล
Choose the Game Folder and the Game Executable in Settings first. ||| โปรดเลือกโฟลเดอร์เกมและไฟล์ .exe ของเกมในการตั้งค่าก่อน
Cool Start failed:  ||| Cool Start ล้มเหลว: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start จะลบ runner ทั้งหมดที่ติดตั้งไว้ (Victory / XCL), แคชไปป์ไลน์/เชเดอร์ และรีเซ็ตไฟล์ในเครื่องของ Americas Launcher\n\nคุณแน่ใจหรือไม่ว่าต้องการเริ่มใหม่?
Could not check the release page:  ||| ไม่สามารถตรวจสอบหน้าเวอร์ชันได้: 
Could not delete darner.exe:  ||| ไม่สามารถลบ darner.exe ได้: 
Could not delete everything about ReVIctory:  ||| ไม่สามารถลบทุกอย่างเกี่ยวกับ ReVIctory ได้: 
Could not delete everything about darner:  ||| ไม่สามารถลบทุกอย่างเกี่ยวกับ darner ได้: 
Could not delete everything:  ||| ไม่สามารถลบทุกอย่างได้: 
Could not delete victory.exe:  ||| ไม่สามารถลบ victory.exe ได้: 
Could not install World Smith Trainer VI:  ||| ไม่สามารถติดตั้ง World Smith Trainer VI ได้: 
Could not load the other releases from the release page:  ||| ไม่สามารถโหลดเวอร์ชันอื่นจากหน้าเวอร์ชันได้: 
Could not make the saves.old backup:  ||| ไม่สามารถสร้างสำรอง saves.old ได้: 
Could not move CNF-Larp:  ||| ไม่สามารถย้าย CNF-Larp ได้: 
Could not move everything:  ||| ไม่สามารถย้ายทุกอย่างได้: 
Could not move the file:  ||| ไม่สามารถย้ายไฟล์ได้: 
Could not open browser:  ||| ไม่สามารถเปิดเบราว์เซอร์ได้: 
Could not open the file:  ||| ไม่สามารถเปิดไฟล์ได้: 
Could not open the folder:  ||| ไม่สามารถเปิดโฟลเดอร์ได้: 
Could not read the World Smith Trainer VI release page:  ||| ไม่สามารถอ่านหน้าเวอร์ชันของ World Smith Trainer VI ได้: 
Could not read the World Smith Trainer VI releases:  ||| ไม่สามารถอ่านเวอร์ชันของ World Smith Trainer VI ได้: 
Could not rename the folder to CNF-Larp:  ||| ไม่สามารถเปลี่ยนชื่อโฟลเดอร์เป็น CNF-Larp ได้: 
Could not start darner.exe:  ||| ไม่สามารถเริ่ม darner.exe ได้: 
Data is fetched live from  ||| ดึงข้อมูลแบบสดจาก 
Delete everything in the mods folder of  ||| ลบทุกอย่างในโฟลเดอร์ mods ของ 
Delete worldsmith.dll from:  ||| ลบ worldsmith.dll จาก: 
Export a save from this PC into a local zip, or import one back. ||| ส่งออกเซฟจากพีซีเครื่องนี้เป็นไฟล์ zip ในเครื่อง หรือนำเข้าเซฟกลับมา
Export/Import ▾ ||| ส่งออก/นำเข้า ▾
Failed to delete Darner cache:  ||| ไม่สามารถลบแคช Darner ได้: 
Failed to delete pipeline cache:  ||| ไม่สามารถลบแคชไปป์ไลน์ได้: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติในโฟลเดอร์ CNF-Larp: data\&lt;TITLE_ID&gt;\saves รหัสชื่อเกมแตกต่างกันในแต่ละคอมพิวเตอร์ ดังนั้นลอนเชอร์จะค้นหาให้คุณ ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้ที่นี่
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติในโฟลเดอร์ CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves รหัสชื่อเกมแตกต่างกันในแต่ละคอมพิวเตอร์ ดังนั้นลอนเชอร์จะค้นหาให้คุณ ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้ที่นี่
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติในโฟลเดอร์ CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves รหัสชื่อเกมแตกต่างกันในแต่ละคอมพิวเตอร์ ดังนั้นลอนเชอร์จะค้นหาให้คุณ ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้ที่นี่
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติ: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves รหัสชื่อเกมแตกต่างกันในแต่ละคอมพิวเตอร์ ดังนั้นลอนเชอร์จะค้นหาให้คุณ ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้ที่นี่
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบโดยอัตโนมัติ: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves รหัสชื่อเกมแตกต่างกันในแต่ละคอมพิวเตอร์ ดังนั้นลอนเชอร์จะค้นหาให้คุณ ไม่สามารถเปลี่ยนโฟลเดอร์นี้ได้ที่นี่
Install failed:  ||| การติดตั้งล้มเหลว: 
Launch Options ||| ตัวเลือกการเปิดเกม
Move folder ||| ย้ายโฟลเดอร์
Shared saves ||| เซฟที่ใช้ร่วมกัน
Share progress across runners and keep each runner’s original saves. ||| ใช้ความคืบหน้าร่วมกันระหว่างตัวรันและเก็บเซฟเดิมของแต่ละตัวรันไว้
Sharing with {0} ||| ใช้ร่วมกับ {0}
Shared progress is kept. Turn on to resume or change runners. ||| เก็บความคืบหน้าที่ใช้ร่วมกันไว้แล้ว เปิดเพื่อเล่นต่อหรือเปลี่ยนตัวรัน
Shared save folder ||| โฟลเดอร์เซฟที่ใช้ร่วมกัน
View saves ||| ดูเซฟ
Choose runners ||| เลือกตัวรัน
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| เลือกตัวรันอย่างน้อยสองตัวสำหรับเกมเดียวกัน ระบบจะคัดลอกเซฟทั้งหมดจากตัวรันที่เลือกเป็นจุดเริ่มต้น
Use compatible save versions. The launcher does not merge or convert saves. ||| ใช้เซฟเวอร์ชันที่เข้ากันได้ ตัวเปิดเกมจะไม่รวมหรือแปลงเซฟ
Start here ||| เริ่มที่นี่
Turn on ||| เปิด
Resume shared saves ||| เล่นต่อจากเซฟที่ใช้ร่วมกัน
Choose at least two runners. Progress made while sharing was off stays separate. ||| เลือกตัวรันอย่างน้อยสองตัว ความคืบหน้าขณะปิดการใช้เซฟร่วมกันจะเก็บแยกไว้
Resume ||| เล่นต่อ
No readable saves ||| ไม่มีเซฟที่อ่านได้
Different game title. ||| เป็นคนละเกม
Start two runners for the same game and save in at least one of them. ||| เริ่มเกมเดียวกันด้วยตัวรันสองตัว แล้วบันทึกเกมในตัวรันอย่างน้อยหนึ่งตัว
Last saved by {0} ||| บันทึกล่าสุดด้วย {0}
Unknown runner ||| ไม่ทราบตัวรัน
Restore each runner’s original saves? Shared progress will stay in this folder. ||| คืนค่าเซฟเดิมของแต่ละตัวรันหรือไม่ ความคืบหน้าที่ใช้ร่วมกันจะยังอยู่ในโฟลเดอร์นี้
Could not read shared saves. Check the folder and refresh. ||| อ่านเซฟที่ใช้ร่วมกันไม่ได้ ตรวจสอบโฟลเดอร์แล้วรีเฟรช
Finish the interrupted move or restore before playing. ||| ดำเนินการย้ายหรือคืนค่าที่ถูกขัดจังหวะให้เสร็จก่อนเล่น
Turn off sharing to finish restoring the original saves. ||| ปิดการใช้เซฟร่วมกันเพื่อคืนค่าเซฟเดิมให้เสร็จ
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows เปลี่ยนโฟลเดอร์เซฟของ {0} ไม่ได้ ปิดแท็บ File Explorer และแอปที่ใช้โฟลเดอร์เซฟหรือโฟลเดอร์ย่อย แล้วลองอีกครั้ง
Close the game and wait for save or folder operations to finish first. ||| ปิดเกมและรอให้การดำเนินการกับเซฟหรือโฟลเดอร์เสร็จสิ้นก่อน
The selected runner folder or its shared link changed. ||| โฟลเดอร์ของตัวรันที่เลือกหรือลิงก์ไปยังเซฟที่ใช้ร่วมกันเปลี่ยนไป
A saved original already exists. ||| มีสำเนาของเซฟเดิมอยู่แล้ว
Shared save backups ||| ข้อมูลสำรองของเซฟที่ใช้ร่วมกัน
Move back to the default folder ||| ย้ายกลับไปยังโฟลเดอร์เริ่มต้น
Move shared saves to this folder? ||| ย้ายเซฟที่ใช้ร่วมกันไปยังโฟลเดอร์นี้หรือไม่
Private saves and backup history will stay where they are. ||| เซฟส่วนตัวและประวัติการสำรองข้อมูลจะยังอยู่ที่เดิม
Restore the shared backup from {0}? ||| คืนค่าข้อมูลสำรองที่ใช้ร่วมกันจาก {0} หรือไม่
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| การดำเนินการนี้จะแทนที่ความคืบหน้าที่ใช้ร่วมกันของตัวรันทุกตัวที่เข้าร่วม ตัวเปิดเกมจะตรวจสอบข้อมูลสำรองก่อน เซฟส่วนตัวจะไม่เปลี่ยนแปลง
Shared saves and the best independent save each get {0} backup slots. ||| เซฟที่ใช้ร่วมกันและเซฟแยกที่ดีที่สุดมีช่องสำรองข้อมูลอย่างละ {0} ช่อง
New ||| ใหม่
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| ยังไม่พบ เปิด CNF หนึ่งครั้งเพื่อให้สร้างโฟลเดอร์ data\\TITLE_ID\\saves แล้วกดรีเฟรช
Open this runner's GitHub page in your browser. ||| เปิดหน้า GitHub ของ runner นี้ในเบราว์เซอร์ของคุณ
Please select the required information from the log. ||| โปรดเลือกข้อมูลที่จำเป็นจากบันทึก
Re-Save brings back the saves from before Install for:  ||| Re-Save จะนำเซฟจากก่อนการติดตั้งกลับมาสำหรับ: 
Re-Save failed:  ||| Re-Save ล้มเหลว: 
Setup completed. ||| การตั้งค่าเสร็จสมบูรณ์
Some files could not be deleted:\n ||| ไม่สามารถลบบางไฟล์ได้:\n
Start  ||| เริ่ม 
Streamline folder (bin\\x64) ||| โฟลเดอร์ Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| เวอร์ชันคอนโซลที่คุณเลือกที่นี่จะถูกบันทึก และการเปิดครั้งต่อไปจะเปิดคอนโซลที่เลือกโดยตรง คุณเปลี่ยนตัวเลือกนี้ทีหลังได้จากการตั้งค่ามุมขวาบนของ Quick Play
The folder must be named \ ||| ชื่อโฟลเดอร์ต้องเป็น \
This deletes darner.exe and the whole folder  ||| การดำเนินการนี้จะลบ darner.exe และทั้งโฟลเดอร์ 
This deletes victory.exe and the whole folder  ||| การดำเนินการนี้จะลบ victory.exe และทั้งโฟลเดอร์ 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| โฟลเดอร์นี้ไม่เหมือน CNF-Larp โปรดเลือกโฟลเดอร์ที่มี bin\\larp.exe, series-s.cmd หรือ series-x.cmd
Top 10 of The race, from  ||| 10 อันดับแรกของการแข่งขัน จาก 
Wait until the CNF runner has finished, then delete it. ||| รอจนกว่า runner CNF จะทำงานเสร็จ แล้วจึงลบ
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| เซฟปัจจุบันของคุณถูกเก็บไว้ในโฟลเดอร์สำรองชื่อ saves.old ข้างโฟลเดอร์ saves สำหรับ: 
Your own extra arguments and environment variables for each runner. ||| อาร์กิวเมนต์เพิ่มเติมและตัวแปรสภาพแวดล้อมของคุณเองสำหรับแต่ละ runner
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe ต้องดาวน์โหลดไปยังโฟลเดอร์ที่มีไฟล์เกมและไฟล์ exe ของเกม 
Adding OptiScaler will be available from the mod list. ||| การเพิ่ม OptiScaler จะพร้อมใช้งานจากรายการ mod
Easier setup: a getting-started guide will be added so new users can get going faster. ||| ตั้งค่าได้ง่ายขึ้น: จะเพิ่มคู่มือเริ่มต้นใช้งาน เพื่อให้ผู้ใช้ใหม่เริ่มได้เร็วขึ้น
•  Larp-AMD in CNF ||| •  Larp-AMD ใน CNF
•  Larpcity in CNF ||| •  Larpcity ใน CNF
•  Original CNF in CNF ||| •  CNF ดั้งเดิมใน CNF
Quick Play will be more useful and better looking. ||| Quick Play จะมีประโยชน์และดูดีขึ้น
The Mods section will be improved and its mod list expanded. ||| ส่วน Mods จะถูกปรับปรุงและขยายรายการ mod
Vodka, Larp-dilih and Gimzzy runners will be added. ||| จะเพิ่ม runner Vodka, Larp-dilih และ Gimzzy
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| อยากได้ภาษาใหม่ในลอนเชอร์หรือไม่? ส่งคำขอภาษาผ่านลิงก์คำถามและคำขอที่มุมล่างซ้าย
Add Custom Runner ||| เพิ่ม Runner แบบกำหนดเอง
Add to favourites ||| เพิ่มในรายการโปรด
Remove from favourites ||| นำออกจากรายการโปรด
Remove this custom runner? ||| ลบ Runner แบบกำหนดเองนี้หรือไม่?
Open page ||| เปิดหน้า
Installed ||| ติดตั้งแล้ว
Has its own page: Launch > {0} ||| มีหน้าของตัวเอง: เปิดเกม > {0}
Settings on its own page ||| ตั้งค่าในหน้าของตัวเอง
Open its page: settings, updates and the log. ||| เปิดหน้าของมัน: การตั้งค่า การอัปเดต และบันทึก
Game Settings ||| ตั้งค่าเกม
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| เวอร์ชันคอนโซลที่คุณเลือกที่นี่จะถูกบันทึก และการเปิดครั้งต่อไปจะเปิดคอนโซลที่เลือกโดยตรง คุณเปลี่ยนตัวเลือกนี้ทีหลังได้จากการตั้งค่ามุมขวาบนของ Quick Play
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| เปิดหน้า GitHub ของ Vodka ในเบราว์เซอร์
Select Version ||| เลือกเวอร์ชัน
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| เลือกเวอร์ชันใดก็ได้บน GitHub รวมถึงรุ่นก่อนเผยแพร่ ระบบจะดาวน์โหลดคอมมิตนั้นแล้วบิลด์
Checks whether a newer release or commit is available. ||| ตรวจสอบว่ามีเวอร์ชันหรือคอมมิตที่ใหม่กว่าหรือไม่
New source is downloaded. Build it to get vodka.exe. ||| ดาวน์โหลดซอร์สใหม่แล้ว บิลด์เพื่อให้ได้ vodka.exe
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| เฉพาะการเปิดครั้งแรก: Vodka จะคอมไพล์เชเดอร์ — อาจใช้เวลาหลายสิบนาที (มีรายงานประมาณ 30–40 นาทีบนการ์ด 16 GB) การโหลดจะช้า อย่าปิด หากหน้าจอยังเป็นสีเทาหรือนิ่งหลังคอมไพล์ ให้กด Enter หนึ่งครั้งในหน้าต่างเกม
Larpcity in Larp Based ||| Larpcity ใน Larp Based
Original CNF in Larp Based ||| CNF ต้นฉบับใน Larp Based
Larp-AMD in Larp Based ||| Larp-AMD ใน Larp Based
Built from source (Stable or Select Version) ||| บิลด์จากซอร์ส (เสถียรหรือเวอร์ชันที่เลือก)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - รันเนอร์ Larp-CNF ที่อิง Larp
Vodka Mods Folder ||| โฟลเดอร์ม็อด Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| โฟลเดอร์ม็อดในโฟลเดอร์ Vodka (ค่าเริ่มต้น %LOCALAPPDATA%\larp\mods) Vodka จะโหลดไฟล์ .dll และ .asi ทั้งหมดในโฟลเดอร์นี้เมื่อเริ่มครั้งถัดไป และยังโหลดม็อดในโฟลเดอร์ mods ข้าง vodka.exe ซึ่งไม่แสดงที่นี่ เปลี่ยนโฟลเดอร์ที่นี่ไม่ได้
Gimzzy Mods Folder ||| โฟลเดอร์ม็อด Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| โฟลเดอร์ม็อดในโฟลเดอร์ Gimzzy ตัวเปิดจะไม่สร้างให้ เปลี่ยนโฟลเดอร์ที่นี่ไม่ได้
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy ยังไม่โหลดม็อด ไฟล์ในโฟลเดอร์นี้จะไม่มีผล
Pipeline / shared cache for Vodka ||| แคช Pipeline / แคชที่ใช้ร่วมกันของ Vodka
Interface size ||| ขนาดอินเทอร์เฟซ
# Play time
Play time ||| เวลาเล่น
No play time yet. It is counted from Play until the game closes. ||| ยังไม่มีเวลาเล่น นับตั้งแต่กดเล่นจนเกมปิด
{n0} h {n1} min ||| {n0} ชม. {n1} นาที
{n0} h ||| {n0} ชม.
{n0} min ||| {n0} นาที
less than a minute ||| น้อยกว่าหนึ่งนาที
Played: {0} ||| เล่นไปแล้ว: {0}
In all: {0} ||| รวมทั้งหมด: {0}
Running now ||| กำลังทำงาน
Last played {0} ||| เล่นล่าสุด {0}
Played {0} this time, {1} in all. ||| ครั้งนี้เล่น {0} รวมทั้งหมด {1}
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| ยังไม่ได้ตั้งค่าเล่นด่วน ตั้งค่าที่หน้าหลักก่อน
{0} is not installed. Install it on the Larp Based page first. ||| {0} ยังไม่ได้ติดตั้ง ติดตั้งที่หน้า Larp Based ก่อน
{0} is not installed. Install it in the launcher first. ||| {0} ยังไม่ได้ติดตั้ง ติดตั้งในตัวเปิดก่อน
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| ไม่มีรันเนอร์ชื่อ '{0}' ใช้ cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay หรือ id ของรันเนอร์ (vodka, sandbar, ...)
# Discord button
Discord ||| Discord
Join our Discord for support ||| เข้าร่วม Discord ของเราเพื่อขอความช่วยเหลือ
# Portwatch Mods
Browse Portwatch mods ||| เรียกดูม็อดจาก Portwatch
Portwatch Mods ||| ม็อดจาก Portwatch
Search mods or creators ||| ค้นหาม็อดหรือผู้สร้าง
All categories ||| ทุกหมวดหมู่
Most liked ||| ถูกใจมากที่สุด
Newest ||| ใหม่ล่าสุด
Mod menus ||| เมนูม็อด
Script hooks ||| ฮุกสคริปต์
Graphics ||| กราฟิก
Fun ||| ความสนุก
Multiplayer ||| ผู้เล่นหลายคน
Launchers ||| ตัวเปิดเกม
Other ||| อื่น ๆ
Choose a runner ||| เลือกตัวรัน
No eligible runners ||| ไม่มีตัวรันที่ใช้ได้
Only reported working ||| เฉพาะม็อดที่มีรายงานว่าใช้ได้
Creator’s page ↗ ||| หน้าผู้สร้าง ↗
Compatibility ||| ความเข้ากันได้
Positive reports / total reports ||| รายงานว่าใช้ได้ / รายงานทั้งหมด
No compatibility reports yet. ||| ยังไม่มีรายงานความเข้ากันได้
Reported working ||| มีรายงานว่าใช้ได้
No reports for this runner. Check compatibility with the creator. ||| ไม่มีรายงานสำหรับตัวรันนี้ โปรดสอบถามผู้สร้างเรื่องความเข้ากันได้
Compatibility is uncertain. Check the creator’s instructions. ||| ยังไม่แน่ใจว่าเข้ากันได้ โปรดอ่านคำแนะนำของผู้สร้าง
Choose a runner in the built-in installer. ||| เลือกตัวรันในตัวติดตั้งที่มีให้
Follow the creator’s setup instructions for this project. ||| ทำตามคำแนะนำของผู้สร้างเพื่อตั้งค่าโครงการนี้
Install a supported runner, then refresh. ||| ติดตั้งตัวรันที่รองรับแล้วรีเฟรช
Choose a runner to review the install. ||| เลือกตัวรันเพื่อตรวจสอบการติดตั้ง
Open installer ||| เปิดตัวติดตั้ง
Review install ||| ตรวจสอบการติดตั้ง
View project ||| ดูโครงการ
Review installation ||| ตรวจสอบการติดตั้ง
Only install mods from creators you trust. Mods can run code when you start the runner. ||| ติดตั้งม็อดจากผู้สร้างที่คุณไว้วางใจเท่านั้น ม็อดอาจเรียกใช้โค้ดเมื่อเปิดตัวรัน
Files to add ||| ไฟล์ที่จะเพิ่ม
Existing files will not be replaced. ||| จะไม่เขียนทับไฟล์ที่มีอยู่
VIctory runners share their mods folder. ||| ตัวรัน VIctory ใช้โฟลเดอร์ม็อดร่วมกัน
No matching mods. Try a different search or filter. ||| ไม่พบม็อดที่ตรงกัน ลองเปลี่ยนคำค้นหาหรือตัวกรอง
See the creator’s page for details. ||| ดูรายละเอียดได้ที่หน้าผู้สร้าง
Loading Portwatch mods… ||| กำลังโหลดม็อดจาก Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| ไม่สามารถดูรายงานล่าสุดได้ กำลังแสดงแค็ตตาล็อกที่ Portwatch เผยแพร่ไว้
Could not load the Portwatch catalog. ||| โหลดแค็ตตาล็อก Portwatch ไม่ได้
Checking the latest release… ||| กำลังตรวจสอบรุ่นล่าสุด…
Choose the release file for your runner. ||| เลือกไฟล์รุ่นที่เหมาะกับตัวรันของคุณ
Downloading and checking files… ||| กำลังดาวน์โหลดและตรวจสอบไฟล์…
Installing… ||| กำลังติดตั้ง…
Cancelled. ||| ยกเลิกแล้ว
The request timed out. Try again. ||| คำขอหมดเวลา โปรดลองอีกครั้ง
No published release was found. Open the creator’s page. ||| ไม่พบรุ่นที่เผยแพร่ โปรดเปิดหน้าผู้สร้าง
No supported release file with a SHA-256 was found. Open the creator’s page. ||| ไม่พบไฟล์ที่รองรับพร้อมค่า SHA-256 โปรดเปิดหน้าผู้สร้าง
This package needs a custom setup. Open the creator’s page for installation instructions. ||| แพ็กเกจนี้ต้องตั้งค่าเป็นพิเศษ โปรดดูคำแนะนำการติดตั้งในหน้าผู้สร้าง
The runner changed or is busy. Check the selection and try again. ||| ตัวรันเปลี่ยนไปหรือกำลังทำงาน โปรดตรวจสอบตัวเลือกแล้วลองอีกครั้ง
This file already exists. No existing files will be replaced. ||| มีไฟล์นี้อยู่แล้ว จะไม่เขียนทับไฟล์ที่มีอยู่
Install VISE with the required plugins in this runner first. ||| ติดตั้ง VISE พร้อมปลั๊กอินที่จำเป็นในตัวรันนี้ก่อน
This package needs ViceHook in the runner’s mods folder. ||| แพ็กเกจนี้ต้องใช้ ViceHook ในโฟลเดอร์ม็อดของตัวรัน
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| ไฟล์ ASI นี้ต้องมีตัวโหลดที่ระบุได้เพียงตัวเดียว โปรดดูคำแนะนำของผู้สร้างสำหรับ VISE หรือ ViceHook
The download does not match GitHub’s SHA-256. No files were installed. ||| ค่า SHA-256 ไม่ตรงกับข้อมูลใน GitHub ไม่ได้ติดตั้งไฟล์ใด ๆ
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub กำลังจำกัดคำขอ โปรดลองใหม่ภายหลังหรือเปิดหน้าผู้สร้าง
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| ตัวรันนี้ไม่มีโฟลเดอร์ม็อดเฉพาะ โปรดตรวจสอบการตั้งค่าหรือดูคำแนะนำของผู้สร้าง
Wait for the current operation or game to finish. ||| รอให้การทำงานปัจจุบันหรือเกมสิ้นสุดก่อน
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| เพิ่มทางลัด Steam หนึ่งรายการที่เปิด Launcher ต้องปิด Steam ไว้ระหว่างการเพิ่ม
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| เพิ่มสถานีของคุณเองลงในวงล้อวิทยุ: เพลงในเครื่อง, YouTube, Plex หรือ Spotify การติดตั้งจะรันตัวติดตั้งของผู้พัฒนาสำหรับ runner ที่เลือกแต่ละตัว (ติดตั้ง VISE ด้วยหากยังไม่มี) การลบจะเก็บเพลงและการตั้งค่าของคุณไว้ VISE จะถูกลบด้วยเมื่อไม่มี mod อื่นใช้งาน
Allow Co-Op ||| อนุญาต Co-Op
Before you start the game, press Runtime and download the required files. ||| ก่อนเริ่มเกม กด Runtime แล้วดาวน์โหลดไฟล์ที่จำเป็น
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| ไม่พบ Direct3D Agility SDK ดาวน์โหลดได้ใน Runtime เพื่อเปิดใช้ Play
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| ดาวน์โหลดบิลด์สำเร็จรูปจาก GitHub releases ของ repository ไม่มีการคอมไพล์ใดๆ
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| ดาวน์โหลดไฟล์ runtime (DLSS, Streamline, FSR, ...) ไปไว้ข้าง vodka.exe
Download the runtime files MiniXS uses, into its folder. ||| ดาวน์โหลดไฟล์ runtime ที่ MiniXS ใช้ ลงในโฟลเดอร์ของมัน
Downloads the newest release and runs its installer. ||| ดาวน์โหลด release ล่าสุดและรันตัวติดตั้งของมัน
Downloads the newest stable MiniXS.exe. ||| ดาวน์โหลด MiniXS.exe เวอร์ชันเสถียรล่าสุด
Drop a runner folder to use it ||| ลากโฟลเดอร์ runner มาวางเพื่อใช้งาน
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| สำหรับ Darner ให้เปิดใช้ mods เมื่อถูกถามระหว่างการติดตั้ง คุณยังเปลี่ยน Load mods ได้ที่ การตั้งค่าเกม → การตั้งค่าอื่นๆ → Tools เริ่มเกมใหม่แล้วกด F8
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| พบอัตโนมัติ: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves ค่า title ID ต่างกันในแต่ละคอมพิวเตอร์ Launcher จึงค้นหาให้อัตโนมัติ ไม่สามารถเปลี่ยนโฟลเดอร์นี้ที่นี่ได้
Game settings: to change the game's settings, press F10 in the game. ||| การตั้งค่าเกม: หากต้องการเปลี่ยนการตั้งค่าของเกม กด F10 ในเกม
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| mod เกมเพลย์สำหรับ VIctory, darner และ runner ของ larp การติดตั้งจะถามว่าใช้กับ runner ตัวใด
Install Stable ||| ติดตั้งเวอร์ชันเสถียร
Install latest release ||| ติดตั้ง release ล่าสุด
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| การควบคุมด้วยคีย์บอร์ดและเมาส์สำหรับ Vodka ผ่านตัวติดตั้งของ release นั้นเอง การติดตั้งจะดาวน์โหลด release ล่าสุดและตรวจสอบ
More runners will be added in the future. ||| จะมี runner เพิ่มเติมในอนาคต
Music folder ||| โฟลเดอร์เพลง
New Mods ||| Mod ใหม่
Nothing is copied, moved or downloaded. ||| ไม่มีการคัดลอก ย้าย หรือดาวน์โหลดสิ่งใด
Open the LarpCity error guide ||| เปิดคู่มือข้อผิดพลาดของ LarpCity
Pick any release, pre-releases included. ||| เลือก release ใดก็ได้ รวมถึง pre-release
Remove truekeys from Vodka ||| ลบ truekeys ออกจาก Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam จะแสดงชื่อนี้สำหรับทางลัดของ Americas Launcher หลังจากเปลี่ยนแล้ว ให้กดปุ่มเพิ่ม runner ของคุณไปยัง Steam อีกครั้ง
The commit of the latest GitHub release (recommended). ||| commit ของ GitHub release ล่าสุด (แนะนำ)
The newest release with a Windows zip or exe. ||| release ล่าสุดที่มีไฟล์ zip หรือ exe สำหรับ Windows
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| เปิดการแจ้งเตือนความสำเร็จ รายการความคืบหน้า และเช็กลิสต์ 100% ติดตั้ง Achievements.dll ลงใน runner ที่คุณเลือก ได้แก่ Vodka, Community CNF-Larp, Larp-AMD และ MiniXS กด F11 ในเกมเพื่อดูรายการ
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
original ||| ต้นฉบับ
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| การเปลี่ยนแปลงจะถูกบันทึกทันที เกมอ่านค่าส่วนใหญ่ขณะที่กำลังทำงาน
Choose a SumoNoir Achievements version to download: ||| เลือกเวอร์ชัน SumoNoir Achievements ที่จะดาวน์โหลด:
Choose a Vise Mod + Custom Radio version to download: ||| เลือกเวอร์ชัน Vise Mod + Custom Radio ที่จะดาวน์โหลด:
Choose the folder that has {0} ||| เลือกโฟลเดอร์ที่มี {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| เลือกโฟลเดอร์แม่ของโฟลเดอร์ data, cache หรือ mods ของ Vodka
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| ปิด Steam ก่อนแล้วลองใหม่ Steam จะเขียนไฟล์ทางลัดใหม่ขณะที่ทำงาน ทำให้การเปลี่ยนแปลงจะหายไป
Close the game first, then install or remove truekeys. ||| ปิดเกมก่อน แล้วจึงติดตั้งหรือลบ truekeys
Close the game first. A save cannot be restored while a game is running. ||| ปิดเกมก่อน ไม่สามารถกู้คืนเซฟได้ขณะที่เกมกำลังทำงาน
Continue? ||| ดำเนินการต่อ?
Contributions ||| ผู้มีส่วนร่วม
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start เสร็จสิ้น ไฟล์ส่งออกเซฟ ข้อมูล โฟลเดอร์ mods และโฟลเดอร์ที่กำหนดเองของคุณยังคงอยู่
Could not download Kerosene:  ||| ไม่สามารถดาวน์โหลด Kerosene ได้: 
Could not download Menyoo DX12:  ||| ไม่สามารถดาวน์โหลด Menyoo DX12 ได้: 
Could not download Vise Mod + Custom Radio:  ||| ไม่สามารถดาวน์โหลด Vise Mod + Custom Radio ได้: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| ไม่สามารถดึงตัวติดตั้ง Vise Mod + Custom Radio เพื่อลบได้: 
Could not install SumoNoir Achievements:  ||| ไม่สามารถติดตั้ง SumoNoir Achievements ได้: 
Could not move the MiniXS folder:  ||| ไม่สามารถย้ายโฟลเดอร์ MiniXS ได้: 
Could not move the Vodka folder:  ||| ไม่สามารถย้ายโฟลเดอร์ Vodka ได้: 
Could not open the music folder:  ||| ไม่สามารถเปิดโฟลเดอร์เพลงได้: 
Could not open truekeys.ini:  ||| ไม่สามารถเปิด truekeys.ini ได้: 
Could not read the SumoNoir Achievements release page:  ||| ไม่สามารถอ่านหน้า release ของ SumoNoir Achievements ได้: 
Could not read the SumoNoir Achievements releases:  ||| ไม่สามารถอ่าน release ของ SumoNoir Achievements ได้: 
Could not read the Vise Mod + Custom Radio release page:  ||| ไม่สามารถอ่านหน้า release ของ Vise Mod + Custom Radio ได้: 
Could not read the Vise Mod + Custom Radio releases:  ||| ไม่สามารถอ่าน release ของ Vise Mod + Custom Radio ได้: 
Could not start the Kerosene script:  ||| ไม่สามารถเริ่มสคริปต์ Kerosene ได้: 
Could not start the Menyoo installer:  ||| ไม่สามารถเริ่มตัวติดตั้ง Menyoo ได้: 
Could not start the Vise Mod + Custom Radio installer:  ||| ไม่สามารถเริ่มตัวติดตั้ง Vise Mod + Custom Radio ได้: 
Delete Achievements.dll from:  ||| ลบ Achievements.dll จาก: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| ดาวน์โหลดไฟล์ runtime ที่ Vodka ใช้ "ดาวน์โหลดทั้งหมด" จะวางทุกไฟล์ไว้ข้าง vodka.exe
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| เปิดใช้ mods สำหรับ Darner ไหม Darner จะโหลดทุกไฟล์ DLL ในโฟลเดอร์ mods ตอนเริ่มครั้งถัดไป
Install Achievements.dll into: ||| ติดตั้ง Achievements.dll ลงใน:
Install an older SumoNoir Achievements ||| ติดตั้ง SumoNoir Achievements เวอร์ชันเก่า
Install an older Vise Mod + Custom Radio ||| ติดตั้ง Vise Mod + Custom Radio เวอร์ชันเก่า
Install into the plugins folder of: ||| ติดตั้งลงในโฟลเดอร์ plugins ของ:
Installs on this PC ||| ติดตั้งบนพีซีเครื่องนี้
Kerosene is not installed for any runner. ||| ยังไม่ได้ติดตั้ง Kerosene ให้กับ runner ใดเลย
Larp build (not recognised) ||| บิลด์ Larp (ไม่รู้จัก)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| ย้ายโฟลเดอร์ Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| ไม่พบ release ของ SumoNoir Achievements ที่มี Achievements.dll
No Vise Mod + Custom Radio release with  ||| ไม่พบ release ของ Vise Mod + Custom Radio ที่มี 
No default builds or caches to remove. Custom folders are kept. ||| ไม่มีบิลด์เริ่มต้นหรือแคชให้ลบ โฟลเดอร์ที่กำหนดเองจะถูกเก็บไว้
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| ไม่พบ runner ของ larp หรือ Vodka ที่มีไฟล์ exe ของเกม ตั้งค่าโฟลเดอร์ของ runner ก่อน (ใต้ปุ่ม Play ของ runner นั้น)
No releases with a Windows zip or exe were found. ||| ไม่พบ release ที่มีไฟล์ zip หรือ exe สำหรับ Windows
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| ยังไม่มี runner ใดที่มีโฟลเดอร์ saves เริ่ม runner หนึ่งครั้งเพื่อให้สร้างโฟลเดอร์ saves (data\TITLE_ID\saves)
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| ไม่พบ runner ในโฟลเดอร์นั้น ลากโฟลเดอร์ที่มีไฟล์ .exe ของ runner มาวาง
No runner with its game exe was found. Install the runner first, then try again. ||| ไม่พบ runner ที่มีไฟล์ exe ของเกม ติดตั้ง runner ก่อนแล้วลองใหม่
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| ไม่พบ runner ที่มีไฟล์ exe ของเกม ตั้งค่าโฟลเดอร์ของ runner ก่อน (ใต้ปุ่ม Play ของ runner นั้น)
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| ไม่พบเซฟในโฟลเดอร์นั้น เลือกโฟลเดอร์ saves โฟลเดอร์ data ที่มี TITLE_ID\saves หรือโฟลเดอร์ runner ที่มีโฟลเดอร์ data
Nothing found. Drag the runner's folder onto the launcher instead. ||| ไม่พบอะไร ลากโฟลเดอร์ของ runner มาวางที่ Launcher แทน
Pick a place outside the Vodka folder. ||| เลือกตำแหน่งที่อยู่นอกโฟลเดอร์ Vodka
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| โหมดพกพาต้องใช้โฟลเดอร์ที่เขียนข้อมูลได้ ย้าย Launcher ไปยังโฟลเดอร์ที่คุณเขียนข้อมูลได้
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| ลบ truekeys ออกจากโฟลเดอร์เกมไหม truekeys.ini (การกำหนดปุ่มของคุณ) จะถูกลบไปด้วย หากต้องการเก็บไว้ ให้คัดลอกไฟล์นั้นก่อน
Restore this save into  ||| กู้คืนเซฟนี้ไปยัง 
Search finished. ||| การค้นหาเสร็จสิ้น
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| ตั้งค่าเกมก่อน (โฟลเดอร์และ game.exe) truekeys จะถูกวางไว้ในโฟลเดอร์ของเกม
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| มีหลาย runner ใช้โฟลเดอร์นี้ ตรวจสอบโฟลเดอร์ที่แสดงใต้ปุ่ม Play ของแต่ละ runner ก่อนลบ
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| เกิดข้อผิดพลาดบางอย่าง Launcher จะยังเปิดอยู่ หากทำงานไม่ถูกต้องให้เริ่มใหม่ รายละเอียดยังอยู่ใน crash.log ด้วย
That folder is gone. ||| ไม่พบโฟลเดอร์นั้นแล้ว
The Vodka folder was moved to:  ||| ย้ายโฟลเดอร์ Vodka ไปยัง: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| เซฟปัจจุบันที่นั่นจะถูกสำรองไว้ก่อน แล้วจึงแทนที่ โฟลเดอร์ที่ถูกแทนที่จะถูกเก็บไว้เป็น saves.replaced จนกว่าจะมีการกู้คืนหรือติดตั้งครั้งถัดไป
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| เกมยังไม่ได้สร้างไฟล์การตั้งค่า เริ่มเกมหนึ่งครั้ง (Launch Game) แล้วเปิด Game Settings อีกครั้ง
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| เกมอยู่ในมากกว่าหนึ่งโฟลเดอร์ เลือกโฟลเดอร์ที่จะเล่น คุณเปลี่ยนได้ในการตั้งค่า
The game was not found. Choose the Game Folder and Game Executable yourself. ||| ไม่พบเกม เลือกโฟลเดอร์เกมและไฟล์ที่รันได้ของเกมด้วยตนเอง
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Launcher ไม่รู้จักบิลด์นี้ เลือกหน้าที่ควรใช้รันบิลด์นี้ การกด Install หรือ Update ในหน้านั้นจะแทนที่ไฟล์ และ Launcher จะถามก่อนดำเนินการ
The minixs folder in that location is not empty. Pick another folder. ||| โฟลเดอร์ minixs ในตำแหน่งนั้นไม่ว่างเปล่า เลือกโฟลเดอร์อื่น
The save folder is gone. Start Vodka once, then press Refresh. ||| ไม่พบโฟลเดอร์ saves แล้ว เริ่ม Vodka หนึ่งครั้ง แล้วกดรีเฟรช
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| ไม่พบโฟลเดอร์ saves แล้ว เริ่ม runner ที่อิงจาก Victory หนึ่งครั้ง แล้วกดรีเฟรช
The save folder is gone. Start the runner once, then press Refresh. ||| ไม่พบโฟลเดอร์ saves แล้ว เริ่ม runner หนึ่งครั้ง แล้วกดรีเฟรช
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| การตั้งค่าไม่เสร็จสมบูรณ์: configure ไม่ได้ทำงานจนเสร็จ ตรวจสอบ log แล้วเลือกเวอร์ชัน CNF นี้ใน Quick Play อีกครั้งเพื่อรัน configure ใหม่
This backup is locked. ||| สำรองข้อมูลนี้ถูกล็อก
This replaces the runner files in a folder you chose yourself: ||| การดำเนินการนี้จะแทนที่ไฟล์ runner ในโฟลเดอร์ที่คุณเลือกเอง:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| การดำเนินการนี้จะรันโปรแกรมด้านล่างด้วย nvprofile โดยจะเปลี่ยนโปรไฟล์ไดรเวอร์ NVIDIA สำหรับ vodka.exe และแอปพลิเคชันอื่นที่ใช้ร่วมกัน การตั้งค่านี้จะคงอยู่แม้ถอนการติดตั้ง Vodka แล้ว
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| release ของ truekeys นี้ไม่มีรายการ SHA-256 จึงตรวจสอบการดาวน์โหลดไม่ได้ ยังจะติดตั้งต่อไหม?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| victory.exe นี้ไม่ได้ระบุว่าเป็น runner ตัวใด เลือก runner ที่ควรใช้งานไฟล์นี้
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| หากต้องการเพิ่มโฟลเดอร์ CNF ที่คุณดาวน์โหลดเอง ให้กด Choose folder ใต้ปุ่ม Play หรือลากโฟลเดอร์มาวางที่ Launcher
Use this folder for {0}? ||| ใช้โฟลเดอร์นี้สำหรับ {0} ไหม?
VISE was not removed, because its installer could not be downloaded:  ||| ไม่ได้ลบ VISE เนื่องจากไม่สามารถดาวน์โหลดตัวติดตั้งได้: 
VIctory build (not recognised) ||| บิลด์ VIctory (ไม่รู้จัก)
Vodka now uses  ||| Vodka ตอนนี้ใช้ 
Wait for the current operation or game to finish before changing a Custom Runner. ||| รอให้การดำเนินการปัจจุบันหรือเกมเสร็จก่อน แล้วจึงเปลี่ยน Custom Runner
Wait for the current operation or game to finish before changing the folder. ||| รอให้การดำเนินการปัจจุบันหรือเกมเสร็จก่อน แล้วจึงเปลี่ยนโฟลเดอร์
Wait for the current operation or game to finish before deleting files. ||| รอให้การดำเนินการปัจจุบันหรือเกมเสร็จก่อน แล้วจึงลบไฟล์
Wait for the current operation or game to finish before resetting storage. ||| รอให้การดำเนินการปัจจุบันหรือเกมเสร็จก่อน แล้วจึงรีเซ็ตพื้นที่จัดเก็บ
Which CNF version should Quick Play use? ||| Quick Play ควรใช้เวอร์ชัน CNF ใด?
Which copy of the game? ||| เกมชุดไหน?
Which runner is Kerosene for? ||| Kerosene ใช้กับ runner ตัวใด?
Which runner is Menyoo for? ||| Menyoo ใช้กับ runner ตัวใด?
Which runner is this? ||| นี่คือ runner ตัวใด?
You can change it in Settings. ||| คุณสามารถเปลี่ยนได้ในการตั้งค่า
You have ||| คุณมี
Your game was found and selected: ||| พบเกมของคุณและเลือกแล้ว:
is ready to install ||| พร้อมติดตั้งแล้ว
truekeys is not installed in the game folder yet. ||| ยังไม่ได้ติดตั้ง truekeys ในโฟลเดอร์เกม
{0} is not in that folder. Pick the folder that holds its .exe. ||| ไม่พบ {0} ในโฟลเดอร์นั้น เลือกโฟลเดอร์ที่มีไฟล์ .exe ของมัน
Select your language ||| เลือกภาษาของคุณ
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| ยินดีต้อนรับสู่ Americas Launcher ตัวเรียกใช้นี้จะตั้งค่า อัปเดต คอมไพล์ และเปิดใช้ชั้นความเข้ากันได้ของ Xbox Series X|S (GDK) โดยอัตโนมัติ โปรเจกต์นี้มีไว้สำหรับเกมที่คุณเป็นเจ้าของอย่างถูกกฎหมายและแตกไฟล์บนพีซีของคุณเองเท่านั้น Americas Launcher ไม่ได้รวม ดาวน์โหลด หรือแจกจ่ายเกม คีย์ หรือไฟล์ SDK ของคอนโซล
Lets Start: ||| มาเริ่มกันเลย:
Select Game folder and exe: ||| เลือกโฟลเดอร์เกมและไฟล์ exe:
We recommend selecting the game folder and exe. ||| แนะนำให้เลือกโฟลเดอร์เกมและไฟล์ exe
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| ไฟล์ exe ของเกมต้องอยู่ในโฟลเดอร์เกมโดยตรง หากไม่ได้อยู่ ให้ย้ายไฟล์ exe ของเกมไปไว้ในโฟลเดอร์เกมก่อน
Let's begin ||| มาเริ่มกันเลย
Welcome to ||| ยินดีต้อนรับสู่
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| กด เล่น เพื่อเริ่มเกมด้วยรันเนอร์ของคุณ หากคุณข้ามรันเนอร์ไป ให้กด เริ่มตั้งค่า ที่นี่ก่อน
Install, update and start the other runners. ||| ติดตั้ง อัปเดต และเปิดรันเนอร์อื่น ๆ
Add mods to your runners and open their mod folders. ||| เพิ่มม็อดให้รันเนอร์ของคุณและเปิดโฟลเดอร์ม็อด
Change the game folder, the exe, the language and more. ||| เปลี่ยนโฟลเดอร์เกม ไฟล์ exe ภาษา และอื่น ๆ
You can choose them on the first page of this setup. ||| คุณเลือกได้ที่หน้าแรกของการตั้งค่านี้
Set folder and exe ||| โฟลเดอร์และ exe
How to use ||| วิธีใช้งาน
empty ||| ว่าง
Back ||| ย้อนกลับ
Skip ||| ข้าม
Finish ||| เสร็จสิ้น
Welcome ||| ยินดีต้อนรับ
to ||| สู่
Setup your Runner ||| ตั้งค่า runner ของคุณ
Xbox console ||| คอนโซล Xbox
Resolution ||| ความละเอียด
Installing ||| กำลังติดตั้ง
Install Done ||| ติดตั้งเสร็จแล้ว
Building ||| กำลังบิลด์
Build Done ||| บิลด์เสร็จแล้ว
The install did not finish. Check the log. ||| การติดตั้งยังไม่เสร็จ ตรวจสอบบันทึก
The build did not finish. Check the log. ||| การบิลด์ยังไม่เสร็จ ตรวจสอบบันทึก
Building can take 5 to 10 minutes. Please wait. ||| การบิลด์อาจใช้เวลา 5 ถึง 10 นาที โปรดรอ
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS ติดตั้งเวอร์ชันเสถียรล่าสุด ไม่ต้องบิลด์อะไรเพิ่ม
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| คลิกที่ runner ด้านล่างเพื่อตั้งค่า runner ของคุณ หรือคลิก runner อื่น เพื่อติดตั้ง runner อื่น
Other runners ||| runner อื่น
Some files in this runner's source were changed on this PC, and the update changes them too: ||| ไฟล์บางไฟล์ในซอร์สของรันเนอร์นี้ถูกแก้ไขบนพีซีเครื่องนี้ และการอัปเดตก็เปลี่ยนไฟล์เหล่านี้ด้วย:
Replace them with the new version? A copy of your files is saved first. ||| แทนที่ด้วยเวอร์ชันใหม่หรือไม่ ระบบจะบันทึกสำเนาไฟล์ของคุณไว้ก่อน
Uninstall ||| ถอนการติดตั้ง
Uninstall this recomp from your device. ||| ถอนการติดตั้ง recomp นี้จากอุปกรณ์ของคุณ
Uninstall Darner from your device. ||| ถอนการติดตั้ง Darner จากอุปกรณ์ของคุณ
Uninstall this CNF runner from your device. ||| ถอนการติดตั้งรันเนอร์ CNF นี้จากอุปกรณ์ของคุณ
Delete FoxHound's installed files? ||| ลบไฟล์ที่ติดตั้งไว้ของ FoxHound หรือไม่
The launcher did not download this copy, so it does not delete it. ||| ตัวเรียกใช้ไม่ได้ดาวน์โหลดสำเนานี้ จึงไม่ลบ
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| สภาพอากาศที่หลากหลายขึ้น
When this mod runs, Vodka's own Weather fix setting is turned off. ||| เมื่อมอดนี้ทำงาน การตั้งค่า Weather fix ของ Vodka จะถูกปิด
Weather Settings ||| การตั้งค่าสภาพอากาศ
Opens VarIableWeather.ini in the mods folder. ||| เปิด VarIableWeather.ini ในโฟลเดอร์มอด
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| สภาพอากาศมาเป็นช่วง: เริ่มด้วยสภาพอากาศของเกม แล้วตามด้วยสภาพอากาศไม่แน่นอนที่มีเมฆ ฝน ฟ้าร้อง และพายุ การติดตั้งจะถามว่าใช้กับรันเนอร์ใด การตั้งค่าสภาพอากาศแก้ไข VarIableWeather.ini (ความยาวของช่วง ความแปรปรวน เฮอริเคน)
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| กด F8 ในเกมเพื่อเปิดเมนู SixM เลือกเซิร์ฟเวอร์เพื่อเล่นด้วยกัน
Host server ||| โฮสต์เซิร์ฟเวอร์
Opens the hosting guide. ||| เปิดคู่มือการโฮสต์
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| มัลติเพลเยอร์สำหรับ Larp: เห็นกัน ขับ สู้ และคุยด้วยกัน การติดตั้งจะถามว่าใช้กับรันเนอร์ใด โฮสต์เซิร์ฟเวอร์อธิบายวิธีเปิดเซิร์ฟเวอร์
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| ธีม
Dark ||| มืด
Light ||| สว่าง
System ||| ตามระบบ
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| ปิดไว้เป็นค่าเริ่มต้น เปิดเพื่อใช้โฟลเดอร์เซฟร่วมกันระหว่างรันเนอร์ของเกมเดียวกัน แต่ละรันเนอร์ยังคงการตั้งค่าของตัวเอง
""";
}
