// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Persian text. {0}, {1}: any text; {n0}: a number.
public static partial class Localizer
{
    private const string FaData = """
# Sidebar, launch and home
- New Update available ||| - به‌روزرسانی جدید در دسترس است
Minimize ||| کوچک‌کردن پنجره
Maximize / Restore ||| بزرگ‌کردن / بازگرداندن پنجره
Close ||| بستن
Github Page ||| صفحهٔ GitHub
Home ||| خانه
Launch ||| اجرا
Save ||| ذخیره
Mods ||| مادها
Port Status ||| وضعیت پورت
Runners ||| اجراکننده‌ها
Settings ||| تنظیمات
Language ||| زبان
A new launcher update is available ||| به‌روزرسانی جدیدی برای لانچر در دسترس است
Questions & Requests? ||| پرسش یا درخواستی دارید؟
Collapse menu ||| جمع کردن منو
Expand menu ||| باز کردن منو
General ||| عمومی
Library ||| کتابخانه
More ||| بیشتر
Show runner pages ||| نمایش صفحه‌های رانرها
Hide runner pages ||| پنهان کردن صفحه‌های رانرها
Latest ||| جدیدترین
Contributors ||| مشارکت‌کنندگان
release ||| نسخه
releases ||| نسخه
Newer ||| جدیدتر
Older ||| قدیمی‌تر
change ||| تغییر
changes ||| تغییر
areas ||| بخش
fix ||| رفع اشکال
fixes ||| رفع اشکال
Fix ||| رفع اشکال
Click here ||| اینجا کلیک کنید
Rename this runner ||| تغییر نام این اجراکننده
Launch options for this runner ||| گزینه‌های اجرای این اجراکننده
Runner Status ||| وضعیت اجراکننده
Please select a runner ||| لطفاً یک اجراکننده انتخاب کنید
Runner Settings ||| تنظیمات اجراکننده
GPU: Off ||| کارت گرافیک: خاموش
Console: OFF ||| کنسول: خاموش
Console: N/A ||| کنسول: ناموجود
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| کارت گرافیک خود را انتخاب کنید (AMD، Nvidia یا خاموش). در حالت خاموش، تنظیمات پیشنهادی غیرفعال می‌شوند.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| برای انتخاب Xbox Series X، Xbox Series S یا حالت خاموش برای این اجراکننده کلیک کنید.
↻  Update Source ||| ↻  به‌روزرسانی کد منبع
Download or update the runner's source with git. Nothing is built or run. ||| کد منبع اجراکننده را با git دریافت یا به‌روزرسانی می‌کند؛ چیزی ساخته یا اجرا نمی‌شود.
Install / Update ||| نصب / به‌روزرسانی
⚙  Build ||| ⚙  ساخت
Build the source that is already downloaded. The source is not updated. ||| کد منبع دریافت‌شده را می‌سازد. کد منبع به‌روزرسانی نمی‌شود.
▶  Launch Game ||| ▶  اجرای بازی
Ultrawide (native) ||| فوق عریض (وضوح اصلی)
Start maximized ||| شروع با پنجرهٔ بزرگ‌شده
Emulator version: - ||| نسخهٔ شبیه‌ساز: -
Emulator version: not installed ||| نسخهٔ شبیه‌ساز: نصب نشده
Emulator version: unknown ||| نسخهٔ شبیه‌ساز: نامشخص
Emulator version: {0} ||| نسخهٔ شبیه‌ساز: {0}
Source: {0} · not built yet ||| کد منبع: {0} · هنوز ساخته نشده
Source: {0} · built: {1} ||| کد منبع: {0} · نسخهٔ ساخته‌شده: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| پوشه و فایل اجرایی بازی انتخاب نشده‌اند. لطفاً آن‌ها را در تنظیمات انتخاب کنید.
Send ||| ارسال
Git is unavailable ||| Git در دسترس نیست
Downloaded, not built ||| دریافت شده، ساخته نشده
Not installed ||| نصب نشده
Checking for updates... ||| در حال بررسی به‌روزرسانی‌ها...
Source newer than build ||| کد منبع از نسخهٔ ساخته‌شده جدیدتر است
Up to date ||| به‌روز است
New update available ||| به‌روزرسانی جدید در دسترس است
Could not check for updates ||| بررسی به‌روزرسانی‌ها ممکن نشد
Best with Both ||| مناسب برای هر دو
Best with AMD ||| مناسب‌تر برای AMD
Best with Nvidia ||| مناسب‌تر برای Nvidia
Best with Unknown ||| سازگاری نامشخص
Custom GitHub Repository ||| مخزن دلخواه GitHub
Green: Runner is installed and up to date. ||| سبز: اجراکننده نصب و به‌روز است.
Red: Runner repository was deleted or is no longer working. ||| قرمز: مخزن اجراکننده حذف شده یا دیگر کار نمی‌کند.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| زرد: کد منبع جدیدی منتشر شده است (به‌روزرسانی کد منبع) یا کد دریافت شده اما هنوز ساخته نشده است (ساخت).
Yellow: Runner is installed, but an update is available. ||| زرد: اجراکننده نصب شده، اما به‌روزرسانی دارد.
Black: Runner is not built yet. ||| سیاه: اجراکننده هنوز ساخته نشده است.
Black: Runner is not installed yet. ||| سیاه: اجراکننده هنوز نصب نشده است.
Welcome to Americas Launcher ||| به Americas Launcher خوش آمدید
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| یک اجراکننده نصب کنید، تنظیمات دلخواهتان را انتخاب کنید و نسخهٔ خودتان از بازی را اجرا کنید. این لانچر رایگان است و همیشه رایگان می‌ماند.
Quick Play ||| اجرای سریع
Start setup ||| شروع راه‌اندازی
Check Update ||| بررسی به‌روزرسانی
Build ||| ساخت
Play ||| بازی
Update ||| به‌روزرسانی
Quick Play settings ||| تنظیمات اجرای سریع
Change Settings ||| تغییر تنظیمات
New Setup ||| راه‌اندازی جدید
Delete Setup ||| حذف تنظیمات
Planned / Future Updates ||| برنامه‌ها / به‌روزرسانی‌های آینده
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  زبان‌های بیشتری به‌مرور به لانچر اضافه می‌شوند (انگلیسی، روسی، اسپانیایی، فرانسوی، ترکی، لهستانی، پرتغالی و چینی ساده‌شده هم‌اکنون موجودند).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  اجراکنندهٔ Kelvaroq اضافه خواهد شد. توسعه‌دهندهٔ آن هنوز مشغول ساختش است و پس از انتشار به اینجا اضافه می‌شود.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  از به‌روزرسانی اجراکننده‌ها پشتیبانی خواهد شد و لانچر نیز با آن‌ها به‌روز نگه داشته می‌شود.
Release Notes ||| یادداشت‌های انتشار
Record run ||| ثبت اجرا
Frame count ||| تعداد فریم‌ها
Slowest {0} · FPS ||| کندترین {0} · FPS
Measure performance ||| سنجش عملکرد
Use the same route and settings. FPS is based on PresentMon intervals. ||| از مسیر و تنظیمات یکسان استفاده کنید. نرخ فریم از فاصله‌های PresentMon به دست می‌آید.
Import CSV ||| ورود CSV
Copy report ||| کپی گزارش
Export JSON ||| خروجی JSON
Clear results ||| پاک کردن نتایج
Average FPS ||| میانگین نرخ فریم
Duration (s) ||| مدت (ثانیه)
Swap chains ||| زنجیره‌های نمایش
Start a game or import a PresentMon CSV. ||| بازی را شروع کنید یا فایل CSV از PresentMon وارد کنید.
Run this PresentMon console? Capture starts after 5 seconds. ||| این کنسول PresentMon اجرا شود؟ ثبت پس از ۵ ثانیه آغاز می‌شود.
Reports include measurements only. ||| گزارش‌ها فقط شامل اندازه‌گیری‌ها هستند.
Capture failed. Check the game and PresentMon. ||| ثبت ناموفق بود. بازی و PresentMon را بررسی کنید.
Choose a CSV for one process with MsBetweenPresents. ||| یک CSV برای یک فرایند با ستون MsBetweenPresents انتخاب کنید.
Report copied. ||| گزارش کپی شد.
Copy or save log ||| کپی یا ذخیرهٔ گزارش
Copy log ||| کپی گزارش
Save log ||| ذخیرهٔ گزارش
Log copied. ||| گزارش کپی شد.
Common paths are hidden. Remove any remaining personal details before sharing. ||| مسیرهای رایج پنهان شده‌اند. پیش از اشتراک‌گذاری، سایر اطلاعات شخصی را حذف کنید.
Apply ||| اعمال
Vodka in Larp Based ||| Vodka در Larp Based
Gimzzy in Larp Based ||| Gimzzy در Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| برای اجرای بازی به همهٔ مؤلفه‌ها نیاز ندارید. فقط موارد موردنیاز را دانلود کنید.
Buy me a coffee ||| مهمانم کنید به یک قهوه
Runner: {0}. Check Update, Build, then Play. ||| اجراکننده: {0}. ابتدا به‌روزرسانی را بررسی کنید، سپس بسازید و بازی کنید.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| یک بار اجراکننده و تنظیماتش را انتخاب کنید؛ پس از آن کافی است به‌روزرسانی را بررسی کنید، بسازید و بازی کنید.
Darner has nothing to build: Update downloads darner.exe. ||| Darner نیازی به ساخت ندارد؛ به‌روزرسانی، فایل darner.exe را دریافت می‌کند.
Setup saved. Press Check Update. ||| تنظیمات ذخیره شد. «بررسی به‌روزرسانی» را بزنید.
Checking... ||| در حال بررسی...
darner.exe is not downloaded yet. Press Update. ||| فایل darner.exe هنوز دریافت نشده است. «به‌روزرسانی» را بزنید.
A new release is available ({0}). Press Update. ||| نسخهٔ جدیدی در دسترس است ({0}). «به‌روزرسانی» را بزنید.
A new release is available. Press Update. ||| نسخهٔ جدیدی در دسترس است. «به‌روزرسانی» را بزنید.
Up to date. ||| به‌روز است.
Not installed yet. Press Update to download it, then Build. ||| هنوز نصب نشده است. برای دریافت، «به‌روزرسانی» و سپس «ساخت» را بزنید.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| این اجراکنندهٔ دلخواه هنوز نشانی GitHub ندارد. از منوی چرخ‌دنده، «تغییر تنظیمات» را انتخاب کنید.
Could not read the latest release. ||| خواندن اطلاعات آخرین نسخه ممکن نشد.
Could not check (offline or git missing). ||| بررسی ممکن نشد (اتصال برقرار نیست یا git نصب نشده است).
Could not check: {0} ||| بررسی ممکن نشد: {0}
Rename runner ||| تغییر نام اجراکننده
Name for this Custom Runner: ||| نام این اجراکنندهٔ دلخواه:
OK ||| تأیید
Cancel ||| انصراف
Next ||| بعدی
1. Choose the runner for Quick Play: ||| ۱. اجراکنندهٔ اجرای سریع را انتخاب کنید:
Darner: DLSS settings ||| Darner: تنظیمات DLSS
{0}: Custom Runner settings ||| {0}: تنظیمات اجراکنندهٔ دلخواه
{0}: Recommended settings & Launch options ||| {0}: تنظیمات پیشنهادی و گزینه‌های اجرا
Save and finish setup ||| ذخیره و پایان راه‌اندازی
Save and close ||| ذخیره و بستن
New Custom Runner ||| اجراکنندهٔ دلخواه جدید
{0}: settings ||| {0}: تنظیمات
Add runner ||| افزودن اجراکننده
Enter the GitHub URL of this Custom Runner first. ||| ابتدا نشانی GitHub این اجراکنندهٔ دلخواه را وارد کنید.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| تنظیمات اجرای سریع حذف شود؟ اجراکننده‌های نصب‌شده و تنظیمات آن‌ها باقی می‌مانند.
Start a new setup? It replaces the current one. ||| راه‌اندازی جدید شروع شود؟ تنظیمات فعلی جایگزین می‌شوند.
  by TrustNo1-Coder |||   ساختهٔ TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| نام قبلی Nvidia - VIctory به Darner تغییر کرده، اما روش کار آن همان است. با Nvidia سازگاری بهتری دارد. گزینهٔ نصب، جدیدترین darner.exe را از انتشارهای Darner در git.gtahub.st دریافت می‌کند؛ «بازی با تولید فریم» آن را اجرا می‌کند و گزارشش را در پایین نشان می‌دهد.
1. Get the runner ||| ۱. دریافت اجراکننده
Install ▾ ||| نصب ▾
Install last ||| نصب آخرین نسخه
Install old ||| نصب نسخهٔ قدیمی
Downloads the newest darner.exe. ||| جدیدترین darner.exe را دریافت می‌کند.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «نصب آخرین نسخه» جدیدترین darner.exe را دریافت می‌کند. با «نصب نسخهٔ قدیمی» می‌توانید نسخه‌ای قدیمی‌تر انتخاب کنید. در هر دو حالت محل ذخیره از شما پرسیده می‌شود.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| اگر آخرین نسخهٔ darner.exe مشکل دارد، نسخه‌ای قدیمی‌تر انتخاب کنید.
Install an older version ||| نصب نسخه‌ای قدیمی‌تر
Choose a release of darner.exe to download: ||| نسخه‌ای از darner.exe را برای دریافت انتخاب کنید:
Loading releases... ||| در حال بارگذاری نسخه‌ها...
Could not load the releases: {0} ||| بارگذاری نسخه‌ها ممکن نشد: {0}
No releases with a darner.exe were found. ||| نسخه‌ای حاوی darner.exe پیدا نشد.
{0}  (installed) ||| {0}  (نصب‌شده)
Check for Updates ||| بررسی به‌روزرسانی‌ها
Checks whether the runner has a newer release. ||| بررسی می‌کند آیا نسخهٔ جدیدتری از اجراکننده وجود دارد یا نه.
2. Play ||| ۲. بازی
Play with Framegen ||| بازی با تولید فریم
Starts the downloaded darner.exe. ||| فایل darner.exe دریافت‌شده را اجرا می‌کند.
Stop ||| توقف
3. DLSS settings ||| ۳. تنظیمات DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| همان تنظیمات منوی F1 بازی که در darner-settings.txt ذخیره می‌شوند. فقط همین گزینه‌ها تغییر می‌کنند و بقیهٔ فایل دست‌نخورده می‌ماند. تغییرات در اجرای بعدی اعمال می‌شوند.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| برای تغییر این تنظیمات، اجراکنندهٔ Darner را نصب کنید و بازی را یک بار اجرا کنید. فایل تنظیمات هنگام اجرا به‌طور خودکار ساخته می‌شود.
Frame generation ||| تولید فریم
FRAME GEN TYPE ||| نوع تولید فریم
FRAME RATE CAP ||| سقف نرخ فریم
CONSOLE ||| کنسول
SERIES X PICTURE ||| تصویر SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| تصویر SERIES S (حالت DLSS را تنظیم می‌کند)
DLSS MODEL ||| مدل DLSS
MFG Unlocker (mod, RTX 20/30) ||| بازکنندهٔ MFG (ماد، RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| مادی خارج از این پروژه برای تولید فریم DLSS در کارت‌های RTX 20 و 30.
FPS at the top ||| نرخ فریم در بالا
Shows the frame rate at the top of the picture. ||| نرخ فریم را بالای تصویر نشان می‌دهد.
Stats panel (F3) ||| پنل آمار (F3)
The stats panel in the game. ||| پنل آمار داخل بازی.
Fullscreen (no border) ||| تمام‌صفحه (بدون حاشیه)
Mouse capture ||| گرفتن کنترل ماوس
Mouse and keyboard ||| ماوس و صفحه‌کلید
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| بازی با ماوس و صفحه‌کلید (برای تغییر کلیدها در بازی به F1 و سپس KEY BINDINGS بروید).
Keybinds ||| تنظیم کلیدها
Preload shaders (next start only) ||| پیش‌بارگذاری شیدرها (فقط اجرای بعدی)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| پیش از شروع بازی همهٔ شیدرها را می‌سازد؛ ممکن است زمان زیادی ببرد. این کار یک بار و در اجرای بعدی با تولید فریم انجام می‌شود.
Other settings ||| سایر تنظیمات
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| بقیهٔ گزینه‌های منوی F1 بازی: تنظیم تصویر، کنترل‌ها و گزینه‌های عملکرد. با همان دکمهٔ ذخیره ثبت می‌شوند.
Save settings ||| ذخیرهٔ تنظیمات
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| راهنما: پس از ورود به بازی، F1 را فشار دهید تا منوی تنظیمات خود بازی باز شود (DLSS، تولید فریم، سقف نرخ فریم و موارد دیگر).
Log ||| گزارش
Installed: {0} (release {1}) ||| نصب‌شده: {0} (نسخهٔ {1})
Installed: {0} ||| نصب‌شده: {0}
Not installed yet. Click Install. ||| هنوز نصب نشده است. روی «نصب» کلیک کنید.
Downloading darner.exe... ||| در حال دریافت darner.exe...
Downloading darner.exe... {n0}% ||| در حال دریافت darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| در حال دریافت darner.exe... {n0} مگابایت
Install failed: {0} ||| نصب ناموفق بود: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| آخرین نسخه: {0}. نسخهٔ نصب‌شده نامشخص است؛ برای به‌روزرسانی روی «نصب» کلیک کنید.
Up to date (release {0}). ||| به‌روز است (نسخهٔ {0}).
An update is available ({0} -> {1}). Click Install to update. ||| به‌روزرسانی در دسترس است ({0} -> {1}). برای به‌روزرسانی روی «نصب» کلیک کنید.
Could not check (offline?). ||| بررسی ممکن نشد (اینترنت قطع است؟).
Loaded from {0} ||| بارگذاری‌شده از {0}
Saved. Applies at the next start of darner.exe. ||| ذخیره شد. در اجرای بعدی darner.exe اعمال می‌شود.
Could not save: {0} ||| ذخیره ممکن نشد: {0}
Choose the folder with your game files and exe ||| پوشهٔ حاوی فایل‌ها و فایل اجرایی بازی را انتخاب کنید
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| فایل darner.exe باید در پوشهٔ فایل‌ها و فایل اجرایی بازی دریافت شود (پوشه‌ای که game_scarlett_master.exe را در خود دارد).
Next, choose that folder. ||| در مرحلهٔ بعد آن پوشه را انتخاب کنید.
Mouse and keyboard defaults (Darner) ||| کلیدهای پیش‌فرض ماوس و صفحه‌کلید (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| «ماوس و صفحه‌کلید» را روشن و ذخیره کنید. برای تغییر کلیدها در بازی، F1 و سپس Key bindings (mouse and keyboard) را بزنید. کلیدها در فایل bindings.ini در {0} ذخیره می‌شوند.
Sensitivity ||| حساسیت
Move up ||| حرکت به بالا
Move down ||| حرکت به پایین
Move left ||| حرکت به چپ
Move right ||| حرکت به راست
Right trigger (RT) ||| ماشهٔ راست (RT)
Left trigger (LT) ||| ماشهٔ چپ (LT)
Left bumper (LB) ||| دکمهٔ شانه‌ای چپ (LB)
Right bumper (RB) ||| دکمهٔ شانه‌ای راست (RB)
Left stick click (LS) ||| فشردن اهرم چپ (LS)
Right stick click (RS) ||| فشردن اهرم راست (RS)
Menu ||| منو
View ||| نمایش
D-pad up ||| دکمهٔ جهت بالا
D-pad down ||| دکمهٔ جهت پایین
D-pad left ||| دکمهٔ جهت چپ
D-pad right ||| دکمهٔ جهت راست
Data is fetched live from  ||| دریافت زندهٔ داده‌ها از 
Loading... ||| در حال بارگذاری...
Refresh ||| تازه‌سازی
Overall progress · closest effort to playable ||| پیشرفت کلی · نزدیک‌ترین تلاش به نسخهٔ قابل‌بازی
Top 3 avg: --% ||| میانگین سه مورد برتر: --%
Top 3 avg: {0}% · Reached: {1} ||| میانگین سه مورد برتر: {0}% · مرحلهٔ رسیده: {1}
Story progress ||| پیشرفت داستان
Rendering ||| رندر
Performance ||| عملکرد
Stability ||| پایداری
What changed ||| تغییرات
Click any runner to open its GitHub repository in your browser. ||| برای بازکردن مخزن GitHub هر اجراکننده در مرورگر، روی آن کلیک کنید.
Open GitHub ↗ ||| بازکردن GitHub ↗
Standalone program. Opens its GitHub repository. ||| برنامهٔ مستقل؛ مخزن GitHub آن را باز می‌کند.
Report a test ||| گزارش آزمایش
Failed to load: {0} ||| بارگذاری ناموفق بود: {0}
All Victory-based runners support this page. ||| همهٔ اجراکننده‌های مبتنی بر Victory از این صفحه پشتیبانی می‌کنند.
Save folder ||| پوشهٔ ذخیرهٔ بازی
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار پیدا می‌شود: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. شناسهٔ بازی در هر رایانه متفاوت است، بنابراین لانچر آن را پیدا می‌کند. این پوشه در اینجا قابل تغییر نیست.
Open save folder ||| بازکردن پوشهٔ ذخیرهٔ بازی
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| هنوز پوشهٔ ذخیره‌ای وجود ندارد. اجراکنندهٔ Darner را نصب و بازی را یک بار اجرا کنید؛ پوشه خودکار ساخته می‌شود.
Only works with the Darner based runner. ||| فقط با اجراکنندهٔ مبتنی بر Darner کار می‌کند.
Mods folder ||| پوشهٔ مادها
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. اگر پوشه وجود نداشته باشد، لانچر آن را می‌سازد. اجراکننده در شروع بعدی همهٔ فایل‌های .dll درون آن را بارگذاری می‌کند. این پوشه در اینجا قابل تغییر نیست.
Open mods folder ||| بازکردن پوشهٔ مادها
No mods are installed. ||| هیچ مادی نصب نشده است.
Installed in the mods folder: {0} ||| نصب‌شده در پوشهٔ مادها: {0}
The mods folder could not be created: {0} ||| ساخت پوشهٔ مادها ممکن نشد: {0}
Open folder ||| بازکردن پوشه
Could not open the folder: {0} ||| بازکردن پوشه ممکن نشد: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| پوشه و مسیر فایل اجرایی بازی، فضای ذخیره‌سازی و به‌روزرسانی لانچر را تنظیم کنید.
Auto Update: OFF ||| به‌روزرسانی خودکار: خاموش
Auto Update: ON ||| به‌روزرسانی خودکار: روشن
Discord RPC: OFF ||| Discord RPC: خاموش
Discord RPC: ON ||| Discord RPC: روشن
Show Build: OFF ||| نمایش نام نسخه: خاموش
Show Build: ON ||| نمایش نام نسخه: روشن
Current version ||| نسخهٔ فعلی
Current version: v{0} ||| نسخهٔ فعلی: v{0}
Update Now ||| همین حالا به‌روزرسانی کن
Game Folder ||| پوشهٔ بازی
Select Game Folder ||| انتخاب پوشهٔ بازی
Game Executable ||| فایل اجرایی بازی
Select Game Exe ||| انتخاب فایل اجرایی بازی
In Settings, select the folder containing your game files. ||| در تنظیمات، پوشهٔ حاوی فایل‌های بازی را انتخاب کنید.
In Settings, select the game's .exe file inside the Game Folder. ||| در تنظیمات، فایل ‎.exe بازی را از داخل پوشهٔ بازی انتخاب کنید.
Use the folder containing this .exe as your new Game Folder? ||| پوشهٔ حاوی این فایل ‎.exe به‌عنوان پوشهٔ جدید بازی انتخاب شود؟
Open Settings ||| باز کردن تنظیمات
Custom Runners ||| اجراکننده‌های دلخواه
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| اجراکننده‌هایی که از فهرست اجرا اضافه کرده‌اید. نشانی مخزن GitHub را بدون .git در انتها وارد کنید. نمونه: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| نام و نشانی آن پاک می‌شود. فایل‌های نصب‌شده باقی می‌مانند.
GitHub repository URL ||| نشانی مخزن GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| نمونه: https://github.com/Marvisak/VIctory (بدون .git در انتها)
Progress and logs for {0} are on its page. ||| پیشرفت و گزارش‌های {0} در صفحه خودش است.
Recommended Settings & Launch Options ||| تنظیمات پیشنهادی و گزینه‌های اجرا
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| پیشنهادهای پروژهٔ هر اجراکننده (کارت گرافیک را در صفحهٔ اجرا انتخاب کنید) و آرگومان‌ها و متغیرهای اضافی شما. تنظیمات شما بر مقادیر پیشنهادی اولویت دارند.
Recommended settings ||| تنظیمات پیشنهادی
Recommended settings: ON ||| تنظیمات پیشنهادی: روشن
Recommended settings: OFF ||| تنظیمات پیشنهادی: خاموش
Launch options ||| گزینه‌های اجرا
RUNNER ||| اجراکننده
EXTRA ARGUMENTS ||| آرگومان‌های اضافی
Added after the runner's own arguments, e.g. --console series-s ||| پس از آرگومان‌های خود اجراکننده اضافه می‌شوند؛ برای مثال --console series-s
ENVIRONMENT VARIABLES ||| متغیرهای محیطی
Name ||| نام
Value ||| مقدار
Remove ||| حذف
None yet. Add one, or paste a list of NAME=value lines. ||| هنوز موردی وجود ندارد. یک متغیر اضافه کنید یا فهرستی با قالب NAME=value بچسبانید.
+ Add ||| + افزودن
Add a variable ||| افزودن متغیر
Paste list ||| چسباندن فهرست
Add NAME=value lines from the clipboard ||| افزودن سطرهای NAME=value از حافظهٔ موقت
Copy list ||| کپی فهرست
Copy these variables as NAME=value lines ||| کپی این متغیرها به‌شکل سطرهای NAME=value
Remove all ||| حذف همه
Remove every variable for this runner ||| حذف همهٔ متغیرهای این اجراکننده
Storage & Cache ||| فضای ذخیره‌سازی و کش
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| شروع پاک، بیلدها و حافظه‌های نهان پیش‌فرض را حذف می‌کند. ذخیره‌های بازی، مادها و پوشه‌های سفارشی باقی می‌مانند.
Remove the builds and caches listed below? ||| بیلدها و حافظه‌های نهان فهرست زیر حذف شوند؟
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| فایل‌های این پوشه‌ها به‌جز data و saves و mods حذف می‌شوند. خروجی ذخیره‌های محلی، پوشه‌های سفارشی و فایل‌های بازی باقی می‌مانند.
Cool Start (Reset) ||| Cool Start (بازنشانی)
Review default builds and caches before deleting them ||| بیلدها و حافظه‌های نهان پیش‌فرض را پیش از حذف بررسی کنید
Refresh Sizes ||| به‌روزرسانی اندازه‌ها
Custom Directories ||| پوشه‌های دلخواه
Runners Folder ||| پوشهٔ اجراکننده‌ها
Browse... ||| انتخاب...
Reset ||| بازنشانی
Pipeline Cache ||| کش پایپ‌لاین
Pipeline / Shader Cache ||| کش پایپ‌لاین / شیدر
Delete Cache ||| حذف کش
Installed Runners ||| اجراکننده‌های نصب‌شده
Delete ||| حذف
Review Before Build: OFF ||| بازبینی پیش از ساخت: خاموش
Review Before Build: ON ||| بازبینی پیش از ساخت: روشن
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| «نصب / به‌روزرسانی» را به دو گزینه تقسیم می‌کند: «به‌روزرسانی کد منبع» (دریافت با git بدون ساخت یا اجرا) و «ساخت» (ساخت کد دریافت‌شده بدون به‌روزرسانی آن). به این ترتیب می‌توان کد جدید را پیش از ساخت بازبینی کرد.
Select Custom Runners Directory ||| پوشهٔ دلخواه اجراکننده‌ها را انتخاب کنید
Select Custom Pipeline / Shader Cache Directory ||| پوشهٔ دلخواه کش پایپ‌لاین / شیدر را انتخاب کنید
Select the game folder ||| پوشهٔ بازی را انتخاب کنید
Select the game exe (game_scarlett_master.exe) ||| فایل اجرایی بازی (game_scarlett_master.exe) را انتخاب کنید
Recommended settings are disabled for Darner (the runner manages its own settings). ||| تنظیمات پیشنهادی برای Darner غیرفعال است؛ این اجراکننده تنظیمات خود را مدیریت می‌کند.
GPU is set to Off — recommended settings are disabled. ||| کارت گرافیک روی «خاموش» است؛ تنظیمات پیشنهادی غیرفعال‌اند.
This runner has no recommended settings. ||| این اجراکننده تنظیمات پیشنهادی ندارد.
Arguments: {0} ||| آرگومان‌ها: {0}
Environment variables: none. ||| متغیرهای محیطی: هیچ‌کدام.
Environment variables: ||| متغیرهای محیطی:
No runners are installed yet. Install one on the Launch page first. ||| هنوز اجراکننده‌ای نصب نشده است. ابتدا یکی را در صفحهٔ اجرا نصب کنید.
Nothing to paste: copy lines like NAME=value first. ||| چیزی برای چسباندن وجود ندارد. ابتدا سطرهایی مانند NAME=value را کپی کنید.
Nothing to copy yet. ||| هنوز چیزی برای کپی‌کردن وجود ندارد.
Copied {n0} variable(s) to the clipboard. ||| {n0} متغیر در حافظهٔ موقت کپی شد.
Could not copy: {0} ||| کپی ممکن نشد: {0}
Not saved: {0} ||| ذخیره نشد: {0}
Saved. No launch options. It starts normally. ||| ذخیره شد. گزینهٔ اجرایی وجود ندارد و برنامه به‌صورت عادی شروع می‌شود.
No launch options. It starts normally. ||| گزینهٔ اجرایی وجود ندارد و برنامه به‌صورت عادی شروع می‌شود.
Saved. {n0} variable(s), arguments: {1}. ||| ذخیره شد. تعداد متغیرها: {n0}، آرگومان‌ها: {1}.
Saved. {n0} variable(s). ||| ذخیره شد. تعداد متغیرها: {n0}.
{n0} variable(s), arguments: {1}. ||| تعداد متغیرها: {n0}، آرگومان‌ها: {1}.
{n0} variable(s). ||| تعداد متغیرها: {n0}.
Add a name. ||| یک نام وارد کنید.
A name cannot contain =. ||| نام نمی‌تواند شامل = باشد.
This name is already in a row above. ||| این نام در یکی از سطرهای بالا وجود دارد.
No releases published yet (current: v{0}). ||| هنوز نسخه‌ای منتشر نشده است (نسخهٔ فعلی: v{0}).
Update available: {0} (current: v{1}). ||| به‌روزرسانی در دسترس است: {0} (نسخهٔ فعلی: v{1}).
You are up to date (v{0}). ||| برنامه به‌روز است (v{0}).
Latest release: {0} (current: v{1}). ||| آخرین نسخه: {0} (نسخهٔ فعلی: v{1}).
Could not check for updates: {0} ||| بررسی به‌روزرسانی‌ها ممکن نشد: {0}
Update failed: {0} ||| به‌روزرسانی ناموفق بود: {0}
Update {0} found, but its download is not ready yet. ||| به‌روزرسانی {0} پیدا شد، اما فایل دریافت آن هنوز آماده نیست.
Updating to {0}... the launcher restarts by itself. ||| در حال به‌روزرسانی به {0}... لانچر خودکار دوباره اجرا می‌شود.
Updating to {0}: {1} ||| در حال به‌روزرسانی به {0}: {1}
Auto Update failed: {0} ||| به‌روزرسانی خودکار ناموفق بود: {0}
Downloading update... ||| در حال دریافت به‌روزرسانی...
Extracting update... ||| در حال استخراج به‌روزرسانی...
Restarting launcher... ||| در حال اجرای دوبارهٔ لانچر...
Error ||| خطا
Cool Start (Clean Reset) ||| Cool Start (بازنشانی کامل)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start همهٔ اجراکننده‌های نصب‌شده (Victory / XCL) و کش پایپ‌لاین و شیدر را حذف می‌کند و فایل‌های محلی Americas Launcher را بازنشانی می‌کند.
Are you sure you want to start fresh? ||| مطمئنید که می‌خواهید از ابتدا شروع کنید؟
Cool Start complete. All runners and local files have been reset. ||| Cool Start پایان یافت. همهٔ اجراکننده‌ها و فایل‌های محلی بازنشانی شدند.
Cool Start failed: {0} ||| Cool Start ناموفق بود: {0}
Remove all {n0} environment variable(s) for {1}? ||| هر {n0} متغیر محیطی مربوط به {1} حذف شود؟
Remove all variables ||| حذف همهٔ متغیرها
Failed to delete pipeline cache: {0} ||| حذف کش پایپ‌لاین ناموفق بود: {0}
Failed to delete {0}: {1} ||| حذف {0} ناموفق بود: {1}
No GitHub URL is set for this runner yet. ||| هنوز نشانی GitHub برای این اجراکننده تعیین نشده است.
Could not open browser: {0} ||| بازکردن مرورگر ممکن نشد: {0}
Before you launch ||| پیش از اجرا
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| هیچ انتخاب‌کنندهٔ فایلی پیدا نشد. zenity یا kdialog را نصب کنید، یا مسیر را در کادر بنویسید و Enter بزنید.
The game folder does not exist: {0} ||| پوشهٔ بازی وجود ندارد: {0}
The game exe does not exist: {0} ||| فایل اجرایی بازی وجود ندارد: {0}
Local folder... ||| پوشهٔ محلی...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| از یک پوشهٔ منبع محلی به‌جای نشانی GitHub استفاده کنید: چیزی دانلود، به‌روزرسانی یا بررسی نمی‌شود.
Show Pre-launch Tips: ON ||| نمایش نکات پیش از اجرا: روشن
Show Pre-launch Tips: OFF ||| نمایش نکات پیش از اجرا: خاموش
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| نکات را پیش از شروع بازی نشان می‌دهد. برای رد کردن آن پنجره این را خاموش کنید؛ هر زمان بخواهید می‌توانید از همین‌جا دوباره روشنش کنید.
Don't show this again ||| دیگر نشان نده
Before the game starts: ||| پیش از شروع بازی:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • گزینهٔ Pipeline دیگر وجود ندارد. بازی هنگام بازی‌کردن کش خود را جمع‌آوری می‌کند و تا بار دوم یا سوم پایپ‌لاین‌ها ساخته می‌شوند.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • گزینهٔ Xbox Series S / X با بعضی اجراکننده‌ها کار نمی‌کند. اگر صفحه سیاه شد یا بازی بسته شد، نسخهٔ دیگر Xbox Series را امتحان کنید.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • توصیه می‌شود از تنظیمات پیشنهادی هر اجراکننده استفاده کنید. در بخش تنظیمات می‌توانید پیشنهادها و کاربردشان را ببینید.
What limits FPS (F2) ||| عامل محدودکنندهٔ نرخ فریم (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| سطری در بالای تصویر عامل محدودشدن نرخ فریم (کارت گرافیک، پردازنده یا شیدرهای در حال ساخت) و راهکار احتمالی را نشان می‌دهد. هنگام بازی با F2 روشن یا خاموش می‌شود.
Controls ||| کنترل‌ها
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| خودکار: راهنمای دسته نمایش داده می‌شود و با روشن‌بودن ماوس و صفحه‌کلید، راهنمای صفحه‌کلید. Gamepad و DualSense: فقط دسته. Keyboard: بازی همیشه ماوس و صفحه‌کلید را می‌شناسد.
Vehicle auto-center ||| مرکزکردن خودکار دوربین خودرو
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| روشن: دوربین خودکار به پشت خودروی در حال رانندگی برمی‌گردد. خاموش: دوربین در جهتی که چرخانده‌اید باقی می‌ماند.
English keyboard ||| صفحه‌کلید انگلیسی
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| روشن: در پنجرهٔ بازی از چیدمان انگلیسی صفحه‌کلید استفاده می‌شود تا ورودی زبان دیگر کلیدها را دریافت نکند.
GPU (part of its name) ||| کارت گرافیک (بخشی از نام)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| در رایانه‌ای با چند کارت گرافیک، مشخص می‌کند بازی با کدام کارت اجرا شود. در حالت خودکار، ویندوز و بازی انتخاب می‌کنند.
Frame gen paused in movies ||| توقف تولید فریم در ویدئوها
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| روشن: تولید فریم هنگام پخش ویدئو متوقف می‌شود. بازی در محیط جهان تقریباً در هر فریم روی یک ویدئو کار می‌کند، بنابراین روشن‌کردن این گزینه ممکن است تولید فریم را تمام مدت متوقف نگه دارد.
Force 3x on RTX 40 (mod) ||| اجبار به 3x در RTX 40 (ماد)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: تولید فریم 3x با DLSS از طریق ماد MFG Unlocker. در RTX 40 قابلیت flip metering وجود ندارد، پس زمان‌بندی فریم‌ها از حالت 2x نامنظم‌تر است. اگر کارت فریم کمتری بدهد، حالت 2x باقی می‌ماند. در اجرای بعدی اعمال می‌شود.
Light estimate ||| تخمین نور
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| تخمین نور برای قسمت‌هایی که بازی با رهگیری پرتو روشن می‌کند، بدون استفاده از آن. مقدار بیشتر سایه‌ها را روشن‌تر می‌کند. خاموش: نوری جایگزین نمی‌شود و اتاق‌ها و سایه‌ها تیره‌ترند.
Gray shadow lift ||| روشن‌سازی خاکستری سایه‌ها
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| پیکسل‌های تیرهٔ صحنه را پیش از نمایش رابط روشن می‌کند. 0% خاموش و 100% بیشترین روشن‌سازی خاکستری است. تغییر فوراً اعمال و بدون راه‌اندازی دوباره ذخیره می‌شود.
Neutral probe light ||| نور نمونهٔ خنثی
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| روشن: در قسمت‌های بدون تخمین نور، به‌جای ته‌رنگ، نور خاکستری ساده قرار می‌گیرد. با رهگیری پرتو روشن یا تخمین نور خاموش اثری ندارد.
Reflection estimate ||| تخمین بازتاب
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| روشن: به‌جای تصویر آسمان، نمایی تقریبی در بازتاب‌ها قرار می‌گیرد. ممکن است رنگ‌های غیرعادی ایجاد کند؛ اگر بازتاب‌ها نادرست‌اند خاموشش کنید.
Fog cap ||| سقف روشنایی مه
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| بیشترین روشنایی مجاز مه و غبار. مقدار کمتر از درخشش بیش‌ازحد مه جلوگیری می‌کند. هیچ‌کدام: همان مقدار اصلی بازی.
Ray tracing ||| رهگیری پرتو
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| رهگیری پرتو بازی برای نور، سایه و بازتاب. بهترین ظاهر را دارد، اما کندتر است و حافظهٔ گرافیکی بیشتری نیاز دارد. در حالت خاموش، تخمین نور جایگزین می‌شود.
Water light ||| نور آب
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| روشن: نور آب بر اساس عمق آن محاسبه می‌شود. خاموش: آب تیره‌تر و آبی‌تر است و اجرا کمی سریع‌تر می‌شود.
Face relocation and heat haze ||| جابه‌جایی چهره و اعوجاج گرما
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| حذف: دو مرحلهٔ جابه‌جایی چهره و اعوجاج گرما اجرا نمی‌شوند. این کار سریع‌تر است و از خرابی تصویر روی بعضی کارت‌ها جلوگیری می‌کند. اجرا: بازی هر دو مرحله را انجام می‌دهد.
Repainted textures ||| بافت‌های بازترسیم‌شده
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| تعداد دفعات بررسی بافت‌هایی که بازی بی‌اطلاع دوباره ترسیم می‌کند. بررسی بیشتر تغییرات را زودتر نشان می‌دهد، اما زمان می‌برد. خاموش: بررسی معمول.
Early depth test ||| آزمون زودهنگام عمق
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| روشن: پیکسل‌های پنهان پشت پیکسل‌های دیگر، مانند کنسول، پیش از رنگ‌آمیزی کنار گذاشته می‌شوند و کار سریع‌تر است. حالت خاموش برای آزمایش است.
Skip big copy-backs ||| صرف‌نظر از بازگرداندن بافرهای بزرگ
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| روشن: داده‌هایی که شیدرها در بافرهای بزرگ می‌نویسند روی کارت می‌مانند و هر فریم به رایانه برگردانده نمی‌شوند. سریع‌تر است. فقط برای بررسی بخش ازدست‌رفتهٔ تصویر خاموش کنید.
Soft views (no cut freezes) ||| نماهای نرم (بدون توقف هنگام کات)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| روشن: حافظه‌ای که بازی دو بار نگاشت می‌کند به‌شکل کپی نگه داشته می‌شود، نه نمای ویندوز که هنگام کات باعث توقف بازی می‌شد.
Texture no wait ||| بافت بدون انتظار
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| روشن: بافت در حال بارگذاری با داده‌های موجود نمایش داده می‌شود و منتظر تکمیلش نمی‌ماند. مکث کمتر می‌شود، اما ممکن است بافت لحظه‌ای تار باشد.
Relay (speed, triangles) ||| انتقال رندر (سرعت، مثلث‌ها)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| دستورهای ترسیم بازی را از یک رشتهٔ جداگانه به کارت می‌فرستد. مراحل بالاتر سریع‌ترند، اما ممکن است روی برخی رایانه‌ها مثلث‌ها خراب نمایش داده شوند؛ در این صورت مقدار را کم کنید.
Card steps ||| مراحل کارت گرافیک
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| مراحلی که پردازنده برای کارت منتظر می‌ماند به‌ترتیب روی خود کارت انجام می‌شوند. مراحل بالاتر سریع‌ترند؛ اگر تصویر خراب شد مقدار را کم کنید.
Constants after placed copies ||| ثابت‌ها پس از کپی‌های جانمایی‌شده
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| روشن: عملیاتی که دادهٔ تازه‌کپی‌شده را می‌خواند، آن را مستقیماً از کارت می‌گیرد و منتظر نمی‌ماند. روی برخی رایانه‌ها سریع‌تر است.
Narrow GPU barriers ||| موانع محدود GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| روشن: انتظار میان کارهای GPU فقط منابع مورد استفاده را دربر می‌گیرد، نه همه‌چیز را؛ ممکن است سریع‌تر باشد. آزمایشی است؛ اگر تصویر خراب شد خاموش کنید.
Indirect batch ||| دسته‌بندی غیرمستقیم
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| ترسیم‌هایی که بازی به کارت می‌سپارد به‌صورت دسته‌ای ارسال می‌شوند. مراحل بالاتر دسته‌های بیشتری می‌سازند و سریع‌ترند؛ اگر بخشی از تصویر ناپدید شد مقدار را کم کنید.
Card compares from (KB) ||| حداقل اندازهٔ مقایسه روی کارت (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| کمترین اندازهٔ بافر بازی که تغییرات آن به‌جای پردازنده روی کارت بررسی می‌شود. مقدار 64 بافرهای بیشتری را روی کارت بررسی می‌کند: زمان کمتر پردازنده و مصرف بیشتر حافظهٔ گرافیکی.
Constants heap in place ||| هیپ ثابت‌ها در محل
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| روشن: هیپ کوچک گرافیکی بازی به‌جای کپی‌شدن مستقیماً در حافظهٔ کارت قرار می‌گیرد. آزمایشی است؛ اگر تصویر خراب شد خاموش کنید.
Thin lists ||| فهرست‌های سبک
Video memory limit ||| محدودیت حافظهٔ گرافیکی
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| مصرف حافظهٔ گرافیکی بازی را محدود می‌کند تا برای برنامه‌های دیگر جا بماند. عددی بر حسب مگابایت و حداقل 2048 وارد کنید. خالی: سهم تعیین‌شده توسط ویندوز.
Clear shader cache ||| پاک‌کردن کش شیدر
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| روشن: شیدرهای ترجمه‌شده هنگام شروع حذف می‌شوند تا دوباره ساخته شوند. اگر پس از به‌روزرسانی تصویر خراب شد از این گزینه استفاده کنید.
Preload shaders ||| پیش‌بارگذاری شیدرها
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| روشن: همهٔ شیدرها پیش از شروع بازی ساخته می‌شوند. بعداً مکث کمتری خواهید داشت، اما انتظار اولیه طولانی است.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| روشن: فراخوانی‌های ترسیم بازی روی رشته‌های ما ثبت می‌شوند. معمولاً سریع‌تر است. تولید فریم به این گزینه یا ارسال ناهمگام نیاز دارد.
Join parts ||| ادغام بخش‌ها
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| تعداد بخش‌های کار بازی که یکجا به کارت ارسال می‌شوند. مقدار 8 قطعات کمتر و بزرگ‌تری می‌فرستد و زمان پردازنده را کاهش می‌دهد.
Async submit (frame gen without thin) ||| ارسال ناهمگام (تولید فریم بدون فهرست سبک)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| روشن: کارهای کارت به‌ترتیب از یک رشتهٔ جداگانه فرستاده می‌شوند و تولید فریم با فهرست‌های سبک خاموش نیز کار می‌کند.
Controls and display ||| کنترل‌ها و نمایش
Performance (advanced) ||| عملکرد (پیشرفته)
Picture ||| تصویر
Hardware ray tracing ||| رهگیری پرتوی سخت‌افزاری
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| پرتوهای بازی را روی هسته‌های رهگیری پرتوی کارت اجرا می‌کند. آزمایشی است و به‌جای گزینهٔ رهگیری پرتوی بالا استفاده می‌شود، نه همراه آن. شیدرهای رهگیری پرتو دوباره ترجمه می‌شوند.
More options ||| گزینه‌های بیشتر
Delete darner.exe in folder ||| حذف darner.exe در پوشه
Deletes the darner.exe in the folder you chose. ||| فایل darner.exe را از پوشهٔ انتخاب‌شده حذف می‌کند.
Stop the game before deleting darner.exe. ||| پیش از حذف darner.exe بازی را متوقف کنید.
There is no darner.exe to delete yet. Install the runner first. ||| هنوز فایل darner.exe برای حذف وجود ندارد. ابتدا اجراکننده را نصب کنید.
Could not delete darner.exe: {0} ||| حذف darner.exe ممکن نشد: {0}
1. Custom Runner 1 ||| ۱. اجراکنندهٔ دلخواه ۱
2. Custom Runner 2 ||| ۲. اجراکنندهٔ دلخواه ۲
3. Custom Runner 3 ||| ۳. اجراکنندهٔ دلخواه ۳
1. Get FoxHound ||| ۱. دریافت FoxHound
1080p to 1440p ||| از 1080p تا 1440p
1113x626 (Balanced) ||| 1113x626 (متعادل)
1280x720 (Quality) ||| 1280x720 (کیفیت)
2. Game Settings ||| ۲. تنظیمات بازی
3. Settings ||| ۳. تنظیمات
30 (the game) ||| 30 (بازی)
640x360 (Ultra Performance, fastest) ||| 640x360 (بیشترین عملکرد، سریع‌ترین)
6x (most) ||| 6x (بیشترین)
960x540 (Performance) ||| 960x540 (عملکرد)
Auto ||| خودکار
Auto (by mode) ||| خودکار (بسته به حالت)
Balanced ||| متعادل
DARK AREAS (number, e.g. 0.8) ||| بخش‌های تاریک (عدد، مثلاً 0.8)
DISPLAY ||| نمایش
DLAA (native) ||| DLAA (بومی)
Default ||| پیش‌فرض
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| فایل foxhound-windows-x64.zip را از آخرین نسخه دریافت و استخراج می‌کند.
FRAME RATE ||| نرخ فریم
FSR 3 (older cards) ||| FSR 3 (کارت‌های قدیمی‌تر)
Full (default) ||| کامل (پیش‌فرض)
Game exe (game_scarlett_master.exe) ||| فایل اجرایی بازی (game_scarlett_master.exe)
Half ||| نصف
High ||| بالا
Install ||| نصب
LOG (e.g. warn) ||| گزارش (مثلاً warn)
Launch Game ||| اجرای بازی
Low ||| کم
Medium ||| متوسط
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| به اجرای دوباره نیاز دارد. صفحه‌های بارگذاری و تصاویر منو در همهٔ حالت‌ها با وضوح کامل می‌مانند.
None ||| هیچ‌کدام
Off ||| خاموش
Open FoxHound ||| بازکردن FoxHound
PROCESS PRIORITY ||| اولویت پردازش
PROFILE ||| پروفایل
Quality ||| کیفیت
RESOLUTION ||| وضوح تصویر
Releases page ||| صفحهٔ نسخه‌ها
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| مستقل اجرا می‌شود. نصب، فایل zip مربوط به FoxHound را دریافت و استخراج می‌کند؛ «اجرای بازی» فایل Foxhound.exe را اجرا می‌کند که پنجرهٔ تنظیمات خود را دارد (برای تنظیمات آن در بازی F1 را فشار دهید).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| پوشهٔ STREAMLINE (برای DLSS؛ پوشهٔ bin\x64 در Streamline SDK انویدیا)
Series S (faster) ||| Series S (سریع‌تر)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| فایل Foxhound.exe را اجرا می‌کند. تنظیمات آن (وضوح تصویر، DLSS، پوشه‌ها و...) در پنجرهٔ خودش قرار دارند.
TEXTURE LOADING ||| بارگذاری بافت
TEXTURE QUALITY (lower uses less video memory) ||| کیفیت بافت (مقدار کمتر حافظهٔ گرافیکی کمتری مصرف می‌کند)
Ultra Performance ||| بیشترین عملکرد
VRAM LIMIT (GB, or auto) ||| محدودیت حافظهٔ گرافیکی (گیگابایت یا auto)
WATER (value from launcher.ini) ||| آب (مقدار از launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| همان‌طور که وارد شده نوشته می‌شود. از مقدار موجود در launcher.ini خود استفاده کنید.
Americas Launcher crashed ||| Americas Launcher به مشکل برخورد
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| «ماوس و صفحه‌کلید» را روشن و ذخیره کنید. برای تغییر کلیدها در بازی، F1 و سپس Key bindings (mouse and keyboard) را بزنید.
Could not save: ||| ذخیره ممکن نشد:
Downloading FoxHound... ||| در حال دریافت FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| ابتدا Foxhound.exe را یک بار اجرا کنید؛ فایل تنظیمات آن زمان ساخته می‌شود.
Saved. FoxHound uses them the next time it starts. ||| ذخیره شد. FoxHound در اجرای بعدی از آن‌ها استفاده می‌کند.
Streamline folder (bin\x64) ||| پوشهٔ Streamline ‏(bin\x64)
Unpacking... ||| در حال استخراج...
The mods folder could not be created: ||| ساخت پوشهٔ مادها ممکن نشد:
Could not check: ||| بررسی ممکن نشد:
Custom Runner ||| اجراکنندهٔ دلخواه
Auto Update failed: ||| به‌روزرسانی خودکار ناموفق بود:
Could not check for updates: ||| بررسی به‌روزرسانی‌ها ممکن نشد:
Failed to load: ||| بارگذاری ناموفق بود:
Install failed: ||| نصب ناموفق بود:
Loaded from ||| بارگذاری‌شده از
Update failed: ||| به‌روزرسانی ناموفق بود:
Checking the download... ||| در حال بررسی فایل دریافت‌شده...
Downloading update... {0}% ||| در حال دریافت به‌روزرسانی... {0}%
Installing update... ||| در حال نصب به‌روزرسانی...
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| بازکردن گزینه‌های اجرا ممکن نشد ({0}). تا راه‌اندازی دوبارهٔ لانچر، تغییرات ذخیره نخواهند شد.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| خواندن گزینه‌های اجرا ممکن نشد ({0}). تا راه‌اندازی دوبارهٔ لانچر، تغییرات ذخیره نخواهند شد.
Launch options could not be read ({0}). The file was kept as {1}. ||| خواندن گزینه‌های اجرا ممکن نشد ({0}). فایل با نام {1} نگه داشته شد.
The launch options file was damaged; it was kept as {0} and rewritten. ||| فایل گزینه‌های اجرا آسیب دیده بود؛ با نام {0} نگه داشته و دوباره نوشته شد.
Unknown error ||| خطای ناشناخته
# Darner settings and values
On ||| روشن
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
FSR 4 (experimental) ||| FSR 4 (آزمایشی)
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| حافظه
Tools ||| ابزارها
Keyboard ||| صفحه‌کلید
Gamepad ||| دستهٔ بازی
DualSense (native) ||| DualSense (بومی)
Left out ||| حذف‌شده
Run (slower, smears) ||| اجرا (کندتر، همراه با محوشدگی)
Every frame ||| هر فریم
Every 4 frames ||| هر ۴ فریم
0% (off) ||| 0% (خاموش)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (بیشینه)
1 (off) ||| 1 (خاموش)
0 (off) ||| 0 (خاموش)
# FoxHound
1080p class: Series S (lightest) ||| در حد 1080p: ‏Series S (سبک‌ترین)
1440p: Series X (tested) ||| 1440p: ‏Series X (آزموده‌شده)
4K: Series X profile ||| 4K: پروفایل Series X
Fullscreen (borderless) ||| تمام‌صفحه (بدون حاشیه)
Borderless window ||| پنجرهٔ بدون حاشیه
Window with a title bar ||| پنجره با نوار عنوان
30 fps (the title's own) ||| 30 فریم‌برثانیه (مقدار اصلی بازی)
60 fps (experimental) ||| 60 فریم‌برثانیه (آزمایشی)
Detail on demand ||| بارگذاری جزئیات هنگام نیاز
All detail loaded ||| بارگذاری همهٔ جزئیات
Normal ||| عادی
Above normal ||| بالاتر از عادی
Profile 1 ||| پروفایل ۱
Profile 2 ||| پروفایل ۲
Profile 3 ||| پروفایل ۳
Profile 4 ||| پروفایل ۴
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| در {0} ذخیره شد. FoxHound هنگام شروع آن‌ها را می‌خواند. کلیدهایی که در این صفحه نمایش داده نمی‌شوند بدون تغییر باقی می‌مانند.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| هنوز تنظیماتی برای FoxHound وجود ندارد. Foxhound.exe را یک بار اجرا و پوشهٔ بازی را انتخاب کنید؛ سپس تنظیمات اینجا ظاهر می‌شوند.
Check for updates ||| بررسی به‌روزرسانی‌ها
Custom Runner 1 ||| اجراکنندهٔ دلخواه ۱
Custom Runner 2 ||| اجراکنندهٔ دلخواه ۲
Custom Runner 3 ||| اجراکنندهٔ دلخواه ۳
FRAME GENERATION ||| تولید فریم
GAME EXE (game_scarlett_master.exe) ||| فایل اجرایی بازی (game_scarlett_master.exe)
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| ازپیش‌ساخته: نصب آخرین نسخه یا نسخهٔ قدیمی، leila.exe را دریافت می‌کند. چیزی ساخته نمی‌شود.
Could not load the FoxHound releases: {0} ||| بارگذاری نسخه‌های FoxHound ممکن نشد: {0}
(experimental) ||| (آزمایشی)
(installed) ||| (نصب‌شده)
No releases with a foxhound zip were found. ||| نسخه‌ای حاوی فایل zip مربوط به FoxHound پیدا نشد.
Choose a FoxHound release to download: ||| نسخه‌ای از FoxHound را برای دریافت انتخاب کنید:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «نصب آخرین نسخه» جدیدترین نسخهٔ پایدار FoxHound را دریافت می‌کند. با «نصب نسخهٔ قدیمی» می‌توانید هر نسخه‌ای، از جمله نسخه‌های آزمایشی، را انتخاب کنید.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| جدیدترین foxhound-windows-x64.zip پایدار را دریافت می‌کند. از نسخه‌های آزمایشی استفاده نمی‌شود.
Pick any FoxHound release, including experimental ones. ||| هر نسخه‌ای از FoxHound، از جمله نسخه‌های آزمایشی، را انتخاب کنید.
Darner Save ||| ذخیرهٔ Darner
VIctory Based Runners Save ||| ذخیرهٔ اجراکننده‌های مبتنی بر VIctory
Darner Mods ||| مادهای Darner
VIctory Based Runners Mods ||| مادهای اجراکننده‌های مبتنی بر VIctory
Works with the Victory based runners. ||| با اجراکننده‌های مبتنی بر Victory کار می‌کند.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| هنوز پوشهٔ ذخیره‌ای وجود ندارد. یک اجراکنندهٔ مبتنی بر Victory را یک بار اجرا کنید؛ پوشه خودکار ساخته می‌شود.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار پیدا می‌شود: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. شناسهٔ بازی در هر رایانه متفاوت است، بنابراین لانچر آن را پیدا می‌کند. این پوشه در اینجا قابل تغییر نیست.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. اگر پوشه وجود نداشته باشد، لانچر آن را می‌سازد. این پوشه در اینجا قابل تغییر نیست.
Recommended Runners for now ||| اجراکننده‌های پیشنهادی فعلی
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Auto Mod Installer ||| نصب‌کنندهٔ خودکار ماد
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Delete ||| حذف
Clear all mods ||| پاک‌کردن همهٔ مادها
Darner Mods Folder ||| پوشهٔ مادهای Darner
VIctory Based Runners Mods Folder ||| پوشهٔ مادهای اجراکننده‌های مبتنی بر VIctory
Not installed for any runner. ||| برای هیچ اجراکننده‌ای نصب نشده است.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| هشدار: مسئولیت مادهای این فهرست با سازندگان آن‌هاست. پیش از نصب یا به‌روزرسانی هر ماد، صفحهٔ GitHub آن را خودتان بررسی کنید و مطمئن شوید به آن اعتماد دارید. این لانچر ایمنی آن‌ها را بررسی نمی‌کند.
Working... ||| در حال انجام...
Check manually added exe ||| بررسی فایل اجرایی اضافه‌شده به‌صورت دستی
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| فایل darner.exe را که خودتان در محل قرار داده‌اید انتخاب کنید. دریافت‌شده محسوب می‌شود، اما نسخهٔ آن نامشخص نمایش داده می‌شود.
Delete everything about darner ||| حذف همهٔ داده‌های darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| فایل darner.exe و پوشهٔ darner را در %LOCALAPPDATA% حذف می‌کند (تنظیمات، کش، فایل‌های NVIDIA و ذخیره‌های بازی).
Stop the game before deleting darner. ||| پیش از حذف darner بازی را متوقف کنید.
There is nothing to delete yet. Install the runner first. ||| هنوز چیزی برای حذف وجود ندارد. ابتدا اجراکننده را نصب کنید.
Wait until darner has finished. ||| صبر کنید تا کار darner تمام شود.
Choose the darner.exe you added yourself ||| فایل darner.exe را که خودتان اضافه کرده‌اید انتخاب کنید
The file must be darner.exe. ||| فایل باید darner.exe باشد.
Checking darner.exe against all releases... ||| در حال بررسی darner.exe در برابر همهٔ نسخه‌ها...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| فایل darner.exe تنظیم شد. توجه: game_scarlett_master.exe در آن پوشه پیدا نشد؛ darner باید در پوشهٔ بازی باشد.
NVIDIA REFLEX ||| NVIDIA REFLEX
On + Boost ||| روشن + تقویت
UPSCALE ||| افزایش وضوح
SERIES X INPUT (sets the DLSS mode) ||| ورودی SERIES X (حالت DLSS را تنظیم می‌کند)
SERIES S INPUT (sets the DLSS mode) ||| ورودی SERIES S (حالت DLSS را تنظیم می‌کند)
SERIES X OUTPUT ||| خروجی SERIES X
SERIES S OUTPUT ||| خروجی SERIES S
Off (no DLSS) ||| خاموش (بدون DLSS)
Off (no DLSS): 1280x720 ||| خاموش (بدون DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (در Series S پشتیبانی نمی‌شود)
Quality: 1280x720 ||| کیفیت: 1280x720
Balanced: 1113x626 ||| متعادل: 1113x626
Performance: 960x540 ||| عملکرد: 960x540
Ultra Performance: 640x360 ||| بیشترین عملکرد: 640x360
1920x1080 (the game's) ||| 1920x1080 (مقدار اصلی بازی)
2560x1440 (experimental) ||| 2560x1440 (آزمایشی)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (آزمایشی؛ کارت‌های ۸ گیگابایتی ممکن است با کمبود حافظه روبه‌رو شوند)
Needs DLSS on, or FSR 4 as the frame generation type. ||| به DLSS روشن یا انتخاب FSR 4 به‌عنوان نوع تولید فریم نیاز دارد.
Get NVIDIA DLSS files ||| دریافت فایل‌های NVIDIA DLSS
Get AMD FSR files ||| دریافت فایل‌های AMD FSR
Open darner-settings.txt ||| بازکردن darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| شیدرها را فقط برای همین اجرا یک بار پیش‌بارگذاری و سپس بازی را اجرا می‌کند.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| دریافت‌ها: هر دکمه پنجره‌ای باز می‌کند که دستور Darner ‏(darner get-dlss یا darner get-fsr) را اجرا می‌کند و تا زمان بستن شما باز می‌ماند.
Pipeline / shared cache for Darner ||| کش پایپ‌لاین / مشترک Darner
Storage & Cache ||| فضای ذخیره‌سازی و کش
Auto Save ||| ذخیرهٔ خودکار
Re-Save ||| بازگردانی ذخیره
Darner Save folder ||| پوشهٔ ذخیرهٔ Darner
VIctory Based Runners Save folder ||| پوشهٔ ذخیرهٔ اجراکننده‌های مبتنی بر VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| ذخیره‌های پوشهٔ saves در مخزن GitHub. گزینهٔ نصب، ذخیرهٔ انتخاب‌شده را در Darner، اجراکننده‌های مبتنی بر Victory یا هر دو قرار می‌دهد.
Controls and display ||| کنترل‌ها و نمایش
Performance (advanced) ||| عملکرد (پیشرفته)
FPS and stats position ||| محل نرخ فریم و آمار
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| گوشه‌ای که سطر نرخ فریم و پنل آمار در آن قرار می‌گیرند. جایی را انتخاب کنید که اطلاعات خود بازی، مانند سلامتی (بالا چپ) یا پول و مهمات (بالا راست)، پوشانده نشود.
Top left ||| بالا چپ
Top right ||| بالا راست
Bottom left ||| پایین چپ
Bottom right ||| پایین راست
Stats panel transparency ||| شفافیت پنل آمار
How see-through the stats panel is. ||| میزان شفافیت پنل آمار.
HDR (turn on Windows HDR first) ||| HDR (ابتدا HDR ویندوز را روشن کنید)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| روشن: بازی HDR را متناسب با روشنایی نمایشگر رندر می‌کند. خاموش: مانند قبل SDR استفاده می‌شود.
Map key speed ||| سرعت کلیدها در نقشه
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| میزان فشار شبیه‌سازی‌شدهٔ اهرم با کلیدها در نقشه و منوها؛ مقدار کمتر باعث می‌شود WASD انتخاب را آهسته‌تر حرکت دهد. مقدار 1 سرعت کامل و پیش‌فرض بازی است. کلیدهای حرکت پیاده تغییر نمی‌کنند.
0.5 (default) ||| 0.5 (پیش‌فرض)
1 (full) ||| 1 (کامل)
Skip intro videos ||| ردکردن ویدئوهای آغازین
On: Skips the logos and intro videos at the start. Videos during play still play. ||| روشن: لوگوها و ویدئوهای آغازین رد می‌شوند. ویدئوهای حین بازی همچنان پخش می‌شوند.
Sharpen amount ||| میزان وضوح‌بخشی
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| تصویر ساخته‌شده با DLSS را پیش از ترسیم رابط واضح‌تر می‌کند. مقدار بیشتر یعنی وضوح بیشتر. فقط با DLSS روشن کار می‌کند.
Sharpener ||| روش وضوح‌بخشی
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS لبه‌ها را دنبال می‌کند. CAS جزئیات ریز بافت را نیز واضح‌تر می‌کند. CAS فقط با تصویر رنگی ۸ بیتی کار می‌کند؛ در غیر این صورت NIS استفاده می‌شود.
Texture LOD bias ||| انحراف سطح جزئیات بافت
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| میزان انحراف سطح جزئیات بافت که به نمونه‌بردارهای بازی اضافه می‌شود. خاموش یعنی مقدار خود بازی.
AUTO (DLSS) ||| خودکار (DLSS)
AUTO SOFT ||| خودکار نرم
Card reads game memory ||| خواندن حافظهٔ بازی توسط کارت
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| روشن: کارت بخش‌هایی از حافظهٔ بازی را مستقیم می‌خواند، نه از کپی آن‌ها. حافظهٔ رایانه کمتر مصرف می‌شود، اما ممکن است کندتر باشد یا روی بعضی کارت‌ها کار نکند. خاموش: استفاده از کپی‌ها مانند قبل.
Off (copies) ||| خاموش (کپی‌ها)
Part ||| بخشی
Part and buffers ||| بخشی و بافرها
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| نصب worldsmith.dll در:
Choose at least one runner. ||| دست‌کم یک اجراکننده انتخاب کنید.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| هشدار: این هشدار شامل همهٔ مادهای این فهرست می‌شود. مسئولیت مادها با سازندگان آن‌هاست. پیش از نصب هر ماد، صفحهٔ GitHub آن را خودتان بررسی کنید و مطمئن شوید به آن اعتماد دارید.
1. Get ReVIctory ||| ۱. دریافت ReVIctory
Launch ReVIctory ||| اجرای ReVIctory
Running... ||| در حال اجرا...
Choose a ReVIctory release to download: ||| نسخه‌ای از ReVIctory را برای دریافت انتخاب کنید:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| نصب، فایل victory.exe را در پوشهٔ بازی دریافت می‌کند (در تنظیمات تعیین می‌شود). «اجرای بازی» آن را شروع و «توقف بازی» آن را متوقف می‌کند.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| ابتدا پوشهٔ بازی را در تنظیمات تعیین کنید. فایل victory.exe در آن دریافت می‌شود.
Delete victory.exe in folder ||| حذف victory.exe در پوشه
Delete everything about ReVIctory ||| حذف همهٔ داده‌های ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| نسبت تصویر (تصویر 1440p در Series X)
# Additional interface text and messages
  by ReTerryDavis |||   ساختهٔ ReTerryDavis
  by readmet3xt-lab |||   ساختهٔ readmet3xt-lab
  by recklessfish |||   ساختهٔ recklessfish
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. اگر پوشه وجود نداشته باشد، لانچر آن را می‌سازد. این پوشه در اینجا قابل تغییر نیست.
3. Game settings ||| ۳. تنظیمات بازی
CNF Mods Folder ||| پوشهٔ مادهای CNF
CNF Save folder ||| پوشهٔ ذخیرهٔ CNF
Change folder ||| تغییر پوشه
Closest effort to playable ||| نزدیک‌ترین تلاش به نسخهٔ قابل‌بازی
Deletes the victory.exe in the game folder. ||| فایل victory.exe را در پوشهٔ بازی حذف می‌کند.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| فایل victory.exe و پوشهٔ revictory را در %LOCALAPPDATA% حذف می‌کند (تنظیمات، کش و ذخیره‌های بازی).
Downloads the newest larp.zip. ||| جدیدترین larp.zip را دریافت می‌کند.
Different build ||| بیلد متفاوت
Installed build: {0}. Use Install to switch to {1}. ||| بیلد نصب‌شده: {0}. برای تغییر به {1}، «نصب» را بزنید.
Downloads the newest leila.exe into the folder you choose. ||| جدیدترین leila.exe را در پوشهٔ انتخابی شما دریافت می‌کند.
Downloads the newest victory.exe. ||| جدیدترین victory.exe را دریافت می‌کند.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 پنل عملکرد را نشان می‌دهد (نرخ و زمان فریم و حافظه)؛ F10 منوی تنظیمات را باز می‌کند: افزایش وضوح (DLSS یا FSR) با حالت و وضوح‌بخشی آن، تولید فریم (با DLSS یا FSR) و Reflex. تنظیمات برای اجرای بعدی حفظ می‌شوند.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| فقط در اولین اجرا: CNF سایه‌زن‌ها را کامپایل می‌کند — ممکن است ده‌ها دقیقه طول بکشد (در کارت ۱۶ گیگابایتی حدود ۳۰ تا ۴۰ دقیقه گزارش شده است)؛ بارگذاری‌ها کند هستند، آن را نبندید. اگر پس از کامپایل صفحه خاکستری/بی‌کار ماند، یک‌بار در پنجرهٔ بازی Enter را فشار دهید.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار پیدا می‌شود: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. شناسهٔ بازی در هر رایانه متفاوت است، بنابراین لانچر آن را پیدا می‌کند. این پوشه در اینجا قابل تغییر نیست.
GPU: AMD ||| کارت گرافیک: AMD
GPU: Nvidia ||| کارت گرافیک: Nvidia
GPU: N/A ||| کارت گرافیک: ناموجود
GitHub ↗ ||| GitHub ↗
Graphical fidelity ||| کیفیت گرافیکی
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| نصب، فایل larp.zip را دریافت و استخراج می‌کند و پوشهٔ بازی را در game-dir.txt می‌نویسد. گزینهٔ بازی، series-s.cmd یا series-x.cmd را اجرا می‌کند.
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| «نصب آخرین نسخه» جدیدترین victory.exe را دریافت می‌کند. با «نصب نسخهٔ قدیمی» می‌توانید هر نسخه‌ای را انتخاب کنید.
Memory use ||| مصرف حافظه
Mods for CNF may not work yet. This has not been tested. ||| ممکن است مادها هنوز با CNF کار نکنند. این موضوع آزمایش نشده است.
Open this build's test report on portwatch-vi.xyz ||| بازکردن گزارش آزمایش این نسخه در portwatch-vi.xyz
Open this project's repository ||| بازکردن مخزن این پروژه
Opens portwatch-vi.xyz in your browser to report a test. ||| برای ثبت گزارش آزمایش، portwatch-vi.xyz را در مرورگر باز می‌کند.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| فایل victory.exe را که خودتان در محل قرار داده‌اید انتخاب کنید. دریافت‌شده محسوب می‌شود؛ اگر با هیچ نسخه‌ای تطبیق نداشته باشد، نسخهٔ آن نامشخص نمایش داده می‌شود.
Pick an earlier release of leila.exe. ||| نسخه‌ای قدیمی‌تر از leila.exe را انتخاب کنید.
Pick any ReVIctory release. ||| هر نسخه‌ای از ReVIctory را انتخاب کنید.
Pick any release. ||| هر نسخه‌ای را انتخاب کنید.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| پوشه‌ای را که darner.exe در آن قرار دارد انتخاب کنید (پوشهٔ فایل اجرایی بازی). چیزی دریافت نمی‌شود.
Play Series S ||| بازی با Series S
Play Series X ||| بازی با Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| نشانی‌های GitHub اجراکننده‌ها اینجاست. برای بازکردن صفحهٔ هر اجراکننده در مرورگر، روی آن کلیک کنید.
The options of the game's F10 menu. Each change is written to settings.ini. ||| گزینه‌های منوی F10 بازی. هر تغییر در settings.ini نوشته می‌شود.
Top 10 of The race, from  ||| ده مورد برتر The race، از 
•  CNF ||| •  CNF
Install darner.exe first (Install last or Install old). ||| ابتدا darner.exe را نصب کنید (نصب آخرین نسخه یا نسخهٔ قدیمی).
Could not start darner.exe: {0} ||| اجرای darner.exe ممکن نشد: {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| فایل darner-settings.txt هنوز وجود ندارد. Darner را یک بار اجرا کنید؛ بازی آن را می‌سازد.
Could not open the file: {0} ||| بازکردن فایل ممکن نشد: {0}
Choose a save in the list first. ||| ابتدا یک ذخیره از فهرست انتخاب کنید.
Could not make the saves.old backup: {0} ||| ساخت نسخهٔ پشتیبان saves.old ممکن نشد: {0}
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| ذخیرهٔ فعلی برای {0} در پوشهٔ پشتیبان saves.old، کنار پوشهٔ saves، نگه داشته شد.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| از این پس هرچند بار نصب کنید این نسخهٔ پشتیبان تغییر نمی‌کند. برای بازگرداندن ذخیرهٔ فعلی، «بازگردانی ذخیره» را بزنید.
Install save ||| نصب ذخیره
Install "{0}" into: ||| نصب «{0}» در:
VIctory Based Runners ||| اجراکننده‌های مبتنی بر VIctory
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| ابتدا {0} را یک بار اجرا کنید تا پوشهٔ ذخیرهٔ آن (data\<TITLE_ID>\saves) ساخته شود. چیزی در آنجا نصب نشده است.
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| هنوز نسخهٔ پشتیبان saves.old برای بازگردانی وجود ندارد. نخستین بار که «نصب» را بزنید نسخهٔ پشتیبان ساخته می‌شود.
Restore the original saves for {0}? ||| ذخیره‌های اصلی {0} بازیابی شوند؟
The oldest backup is from {0}. ||| قدیمی‌ترین نسخهٔ پشتیبان مربوط به {0} است.
Your current saves will move to saves.replaced and replace any previous copy there. ||| ذخیره‌های فعلی به saves.replaced منتقل می‌شوند و جای نسخهٔ قبلی موجود در آن پوشه را می‌گیرند.
Re-Save failed: {0} ||| بازگردانی ذخیره ناموفق بود: {0}
No releases with a leila.exe were found. ||| نسخه‌ای حاوی leila.exe پیدا نشد.
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| پوشهٔ leila.exe را انتخاب کنید (Leila در اولین اجرا پوشهٔ بازی خود را تنظیم می‌کند)
No releases with a victory.exe were found. ||| نسخه‌ای حاوی victory.exe پیدا نشد.
Wait until victory.exe has finished. ||| صبر کنید تا کار victory.exe تمام شود.
The file must be victory.exe. ||| فایل باید victory.exe باشد.
Could not check the release page: {0} ||| بررسی صفحهٔ نسخه‌ها ممکن نشد: {0}
Stop the game before deleting victory.exe. ||| پیش از حذف victory.exe بازی را متوقف کنید.
There is no victory.exe to delete yet. Install the runner first. ||| هنوز victory.exe برای حذف وجود ندارد. ابتدا اجراکننده را نصب کنید.
Could not delete victory.exe: {0} ||| حذف victory.exe ممکن نشد: {0}
Stop the game before deleting ReVIctory. ||| پیش از حذف ReVIctory بازی را متوقف کنید.
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| این کار victory.exe و کل پوشهٔ {0}، شامل تنظیمات، کش و ذخیره‌های بازی را حذف می‌کند. ادامه می‌دهید؟
Could not delete everything about ReVIctory: {0} ||| حذف همهٔ داده‌های ReVIctory ممکن نشد: {0}
No releases with a larp.zip were found. ||| نسخه‌ای حاوی larp.zip پیدا نشد.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| ابتدا پوشهٔ بازی را در تنظیمات تعیین کنید. نشانی آن در game-dir.txt نوشته می‌شود.
{0} is not in the CNF folder. Install CNF again. ||| فایل {0} در پوشهٔ CNF نیست. CNF را دوباره نصب کنید.
Could not read the World Smith Trainer VI release page: {0} ||| خواندن صفحهٔ نسخه‌های World Smith Trainer VI ممکن نشد: {0}
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| فایل worldsmith.dll از {0} حذف شود؟ به مادهای دیگر دست زده نمی‌شود.
Could not delete everything: {0} ||| حذف همهٔ موارد ممکن نشد: {0}
Could not install World Smith Trainer VI: {0} ||| نصب World Smith Trainer VI ممکن نشد: {0}
Could not load the other releases from the release page: {0} ||| بارگذاری نسخه‌های دیگر از صفحهٔ انتشار ممکن نشد: {0}
Could not read the ViceX-Darner release page: {0} ||| خواندن صفحهٔ نسخه‌های ViceX-Darner ممکن نشد: {0}
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| ViceX-Darner (فایل vicex.dll و پوشهٔ vicex) از {0} حذف شود؟ به مادهای دیگر دست زده نمی‌شود.
Could not install ViceX-Darner: {0} ||| نصب ViceX-Darner ممکن نشد: {0}
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| این کار darner.exe و کل پوشهٔ {0}، شامل تنظیمات، کش، فایل‌های NVIDIA و همهٔ ذخیره‌های Darner را حذف می‌کند. ادامه می‌دهید؟
Could not delete everything about darner: {0} ||| حذف همهٔ داده‌های darner ممکن نشد: {0}
No darner.exe is in that folder yet. Click Install to download it there. ||| هنوز darner.exe در آن پوشه نیست. برای دریافت آن در این پوشه روی «نصب» کلیک کنید.
Failed to delete Darner cache: {0} ||| حذف کش Darner ناموفق بود: {0}
Delete everything in the mods folder of {0}? ||| همهٔ محتویات پوشهٔ مادهای {0} حذف شود؟
Some files could not be deleted: ||| بعضی فایل‌ها حذف نشدند:
# CNF game settings
Frame-rate cap ||| سقف نرخ فریم
Upscaler ||| افزایش‌دهندهٔ وضوح
Upscaler mode ||| حالت افزایش وضوح
Upscaler sharpening ||| وضوح‌بخشی تصویر بزرگ‌شده
Frame generator ||| تولیدکنندهٔ فریم
Texture detail ||| جزئیات بافت
Render scale (title's) ||| مقیاس رندر (خود بازی)
Temporal anti-aliasing ||| هموارسازی زمانی لبه‌ها
Motion blur ||| تاری حرکت
Motion blur limit ||| محدودیت تاری حرکت
Motion blur scale ||| میزان تاری حرکت
Gamma ||| گاما
Sync interval ||| فاصلهٔ همگام‌سازی
Desired frame rate ||| نرخ فریم مطلوب
Sun shadow quality ||| کیفیت سایهٔ خورشید
Global illumination quality ||| کیفیت نورپردازی سراسری
Graphics quality preset ||| تنظیم آمادهٔ کیفیت گرافیک
Lighting quality ||| کیفیت نورپردازی
Local shadow quality ||| کیفیت سایهٔ نورهای محلی
Mirror quality ||| کیفیت آینه
Particle quality ||| کیفیت ذرات
Reflection quality ||| کیفیت بازتاب
Subsurface scattering ||| پراکندگی زیرسطحی
Tessellation ||| شبکه‌بندی
Texture quality ||| کیفیت بافت
Volumetrics quality ||| کیفیت جلوه‌های حجمی
Water quality ||| کیفیت آب
Asynchronous compute ||| پردازش ناهمگام
Light through thin surfaces ||| نور عبوری از سطوح نازک
Ray-tracing structure quality ||| کیفیت ساختار رهگیری پرتو
Damage models ||| مدل‌های آسیب
Decal quality ||| کیفیت نقش‌های سطحی
Decoration texture shift ||| کاهش وضوح بافت تزئینات
Deep surface quality ||| کیفیت سطوح عمق‌دار
Sun screen-space shadows ||| سایهٔ خورشید در فضای صفحه
Fur display quality ||| کیفیت نمایش خز
Grass detail distance ||| فاصلهٔ جزئیات چمن
Hair memory budget ||| سهم حافظهٔ مو
Hair simulation quality ||| کیفیت شبیه‌سازی مو
Object detail distance ||| فاصلهٔ جزئیات اشیا
Texture distance, all ||| فاصلهٔ بافت، همه
Texture distance, high mat ||| فاصلهٔ بافت، مواد با جزئیات بالا
Texture distance, medium mat ||| فاصلهٔ بافت، مواد با جزئیات متوسط
Texture distance, low mat ||| فاصلهٔ بافت، مواد با جزئیات کم
Texture distance, buildings ||| فاصلهٔ بافت، ساختمان‌ها
Texture distance, objects ||| فاصلهٔ بافت، اشیا
Texture distance, HD models ||| فاصلهٔ بافت، مدل‌های پرجزئیات
Texture distance, lone HD ||| فاصلهٔ بافت، مدل‌های پرجزئیات مستقل
Texture distance, distant ||| فاصلهٔ بافت، مدل‌های دور
Texture distance, far 1 ||| فاصلهٔ بافت، دوردست ۱
Texture distance, far 2 ||| فاصلهٔ بافت، دوردست ۲
Texture distance, far 3 ||| فاصلهٔ بافت، دوردست ۳
Texture distance, far 4 ||| فاصلهٔ بافت، دوردست ۴
Small object cull size ||| آستانهٔ حذف اشیای کوچک
Texture upgrades a frame ||| ارتقای بافت در هر فریم
Texture streaming quality ||| کیفیت بارگذاری تدریجی بافت
Lens flare resolution shift ||| کاهش وضوح شرارهٔ لنز
People texture limit ||| سقف کیفیت بافت افراد
People props texture limit ||| سقف کیفیت بافت لوازم افراد
Parallax occlusion quality ||| کیفیت پوشاندگی اختلاف منظر
Ray-traced sun shadows ||| سایهٔ خورشید با رهگیری پرتو
Ray-traced local shadows ||| سایه‌های محلی با رهگیری پرتو
Ray-traced distant lights ||| نورهای دور با رهگیری پرتو
Ray-traced moving shadows ||| سایه‌های متحرک با رهگیری پرتو
See-through shadow quality ||| کیفیت سایهٔ سطوح شفاف
Tinted see-through shadows ||| سایه‌های رنگی سطوح شفاف
Grass shadows ||| سایهٔ چمن
Long shadows ||| سایه‌های بلند
Particle shadows ||| سایهٔ ذرات
Soft shadows ||| سایه‌های نرم
Sharpening strength (adv.) ||| شدت وضوح‌بخشی (پیشرفته)
Screen-space samples ||| نمونه‌های فضای صفحه
Transfer queues ||| صف‌های انتقال
Tree quality ||| کیفیت درختان
Tree tessellation ||| شبکه‌بندی درختان
Imposter quality ||| کیفیت جایگزین‌های دوبعدی
Vehicle detail bias ||| انحراف جزئیات خودروها
Vehicle texture limit ||| سقف کیفیت بافت خودروها
High-detail vehicles ||| خودروهای پرجزئیات
Volumetric lighting quality ||| کیفیت نورپردازی حجمی
Volumetric full resolution ||| جلوهٔ حجمی با وضوح کامل
Water lighting quality ||| کیفیت نورپردازی آب
Water reflection width ||| عرض بازتاب آب
Water reflection height ||| ارتفاع بازتاب آب
Water screen-space reflection ||| بازتاب آب در فضای صفحه
Water simulation quality ||| کیفیت شبیه‌سازی آب
Water wave simulation ||| شبیه‌سازی موج آب
Water tessellation ||| شبکه‌بندی آب
Weapon texture limit ||| سقف کیفیت بافت سلاح‌ها
Height-map shadow quality ||| کیفیت سایهٔ نقشهٔ ارتفاع
Map multisampling ||| نمونه‌برداری چندگانهٔ نقشه
Variable-rate shading ||| سایه‌زنی با نرخ متغیر
Time-of-day quality ||| کیفیت جلوه‌های زمان روز
Texture level bias ||| انحراف سطح بافت
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| اندازهٔ خروجی رندر بازی: پنجره، بافرهای پشتی و مقصدهایی که اندازه‌شان از خروجی تعیین می‌شود (اندازهٔ رندر بخشی از آن است). در اجرای بعدی اعمال می‌شود؛ بازی پنجره و بافرهای پشتی را یک بار هنگام شروع با این اندازه می‌سازد.
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| تعداد فریم هدف بازی در ثانیه: فاصلهٔ فریم درخواستی و کمترین گام ساعت بازی. فوراً اعمال می‌شود.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| روش افزایش وضوح تصویر: NVIDIA DLSS یا AMD FSR (در کارت‌های پشتیبانی‌شده FSR 4 و در غیر این صورت FSR 3.1)، به‌جای روش خود بازی که با دو سوم اندازهٔ خروجی رندر می‌کند (خاموش). فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| اندازهٔ رندر هنگام افزایش وضوح با DLSS یا FSR، برای هر ضلع به نسبت خروجی: کیفیت 0.667، متعادل 0.58، عملکرد 0.5 و بیشترین عملکرد 0.333، گرد شده به نزدیک‌ترین مضرب ۱۶ پیکسل. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| وضوح‌بخشی تصویر بزرگ‌شده: در FSR از روش خود FSR و در DLSS از NVIDIA Image Scaling استفاده می‌شود؛ با افزایش وضوح خود بازی هیچ‌کدام فعال نیست. وضوح‌بخشی خود بازی همراه افزایش‌دهندهٔ وضوح اجرا نمی‌شود. فوراً اعمال می‌شود.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| تصویرهای تولیدشده بین فریم‌های بازی: به‌ازای هر فریم یک، دو یا سه تصویر (2x تا 4x؛ FSR یک تصویر می‌سازد). به افزایش وضوح DLSS یا FSR نیاز دارد. فوراً اعمال می‌شود.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| روش تولید تصویر میان فریم‌های بازی: تولید فریم NVIDIA DLSS یا AMD FSR. هرکدام با هر دو افزایش‌دهندهٔ وضوح کار می‌کنند. فوراً اعمال می‌شود.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| درایور هر گام بازی را تا آخرین زمانی که کارت می‌تواند فریم را دریافت کند به تأخیر می‌اندازد تا نتیجهٔ ورودی دسته زودتر نمایش داده شود. Boost همچنین فرکانس کارت را در بیشترین مقدار نگه می‌دارد. مخصوص کارت‌های NVIDIA؛ فوراً اعمال می‌شود.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| بافت‌های بارگذاری‌شده در همهٔ فاصله‌ها یک یا دو سطح کم‌جزئیات‌تر از درخواست بازی‌اند؛ هر سطح کاهش حدود سه‌چهارم حافظهٔ بافت‌های نزدیک را آزاد می‌کند. برای کارت‌هایی که حافظه‌شان پر می‌شود مناسب است (ردیف VRAM در پنل F9). فوراً اعمال می‌شود.
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| اندازهٔ رندر خود بازی به‌صورت نسبتی از خروجی؛ هنگام افزایش وضوح با DLSS یا FSR، اندازهٔ آن‌ها جایگزین می‌شود. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| هموارسازی زمانی لبه‌های بازی: 0 خاموش و بالاتر از 0 روشن است (1 پیش‌فرض بازی است). فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| تاری حرکت بازی. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| حداکثر طول تاری حرکت (پیش‌فرض بازی 16 است). فوراً اعمال می‌شود.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| شدت تاری حرکت، به‌صورت ضریبی برای طول آن (پیش‌فرض بازی 1 است). فوراً اعمال می‌شود.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| گامای تصویر؛ با مقدار پیش‌فرض 15 در بازی برابر 2.4 است (gamma x 0.0533 + 1.6). فوراً اعمال می‌شود.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| تعداد تازه‌سازی‌های نمایشگر برای هر فریم؛ فقط وقتی سقف نرخ فریم 0 باشد نرخ فریم را تعیین می‌کند. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| نرخ فریمی که بازی در کنار سقف فریم نگه می‌دارد؛ مصرف‌کننده‌ای برای آن پیدا نشده است. فوراً اعمال می‌شود.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت سایه‌های خورشید. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت نورپردازی سراسری. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| شمارهٔ تنظیم آمادهٔ گرافیکی بازی؛ مصرف‌کننده‌ای برای آن پیدا نشده است. فوراً اعمال می‌شود.
Quality of the lighting. Takes effect at once. ||| کیفیت نورپردازی. فوراً اعمال می‌شود.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت سایه‌های نورهای محلی. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت بازتاب آینه‌ها. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of particles. Takes effect at once. ||| کیفیت ذرات. فوراً اعمال می‌شود.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت بازتاب‌ها. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| کیفیت پراکندگی زیرسطحی (پوست و موارد مشابه). فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Tessellation level. Takes effect at once. ||| سطح شبکه‌بندی. فوراً اعمال می‌شود.
Texture quality; no reader of it was found. Takes effect at once. ||| کیفیت بافت؛ مصرف‌کننده‌ای برای آن پیدا نشده است. فوراً اعمال می‌شود.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| کیفیت جلوه‌های حجمی (مه و پرتوهای نور). فوراً اعمال می‌شود.
Quality of water. Takes effect at once. ||| کیفیت آب. فوراً اعمال می‌شود.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| به بازی اجازه می‌دهد کارها را در صف پردازش ناهمگام اجرا کند. فوراً اعمال می‌شود.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| کیفیت نور عبوری از سطوح نازک (برگ و پارچه). فوراً اعمال می‌شود.
Quality of the ray-tracing structures. Takes effect at once. ||| کیفیت ساختارهای رهگیری پرتو. فوراً اعمال می‌شود.
Damage models of vehicles and objects. Takes effect at once. ||| مدل‌های آسیب خودروها و اشیا. فوراً اعمال می‌شود.
Quality of decals. Takes effect at once. ||| کیفیت نقش‌های سطحی. فوراً اعمال می‌شود.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| وضوح بافت تزئینات، به‌صورت کاهش با ضریب توانی از دو. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| کیفیت سطوح عمق‌دار (برف، گل و شن تغییرشکل‌پذیر). فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of the sun's screen-space shadows. Takes effect at once. ||| کیفیت سایه‌های خورشید در فضای صفحه. فوراً اعمال می‌شود.
Quality of fur. Takes effect at once. ||| کیفیت خز. فوراً اعمال می‌شود.
Distance scale of grass detail. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات چمن. فوراً اعمال می‌شود.
Memory budget of hair on the card. Takes effect at once. ||| سهم حافظهٔ مو روی کارت گرافیک. فوراً اعمال می‌شود.
Quality of the hair simulation. Takes effect at once. ||| کیفیت شبیه‌سازی مو. فوراً اعمال می‌شود.
Distance scale of object detail. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات اشیا. فوراً اعمال می‌شود.
Texture detail distance scale, all textures. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت، برای همهٔ بافت‌ها. فوراً اعمال می‌شود.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت برای مواد پرجزئیات. فوراً اعمال می‌شود.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت برای مواد با جزئیات متوسط. فوراً اعمال می‌شود.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت برای مواد کم‌جزئیات. فوراً اعمال می‌شود.
Texture detail distance scale, buildings. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت ساختمان‌ها. فوراً اعمال می‌شود.
Texture detail distance scale, objects. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت اشیا. فوراً اعمال می‌شود.
Texture detail distance scale, high-detail models. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های پرجزئیات. فوراً اعمال می‌شود.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های پرجزئیات بدون مدل والد. فوراً اعمال می‌شود.
Texture detail distance scale, distant models. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های دور. فوراً اعمال می‌شود.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های دوردست، سطح ۱. فوراً اعمال می‌شود.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های دوردست، سطح ۲. فوراً اعمال می‌شود.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های دوردست، سطح ۳. فوراً اعمال می‌شود.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| مقیاس فاصلهٔ جزئیات بافت مدل‌های دوردست، سطح ۴. فوراً اعمال می‌شود.
Size under which small objects are not drawn. Takes effect at once. ||| اندازه‌ای که اشیای کوچک‌تر از آن ترسیم نمی‌شوند. فوراً اعمال می‌شود.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| بیشترین تعداد ارتقای جزئیات بافت توسط بارگذار تدریجی در هر فریم. فوراً اعمال می‌شود.
Quality of texture streaming. Takes effect at once. ||| کیفیت بارگذاری تدریجی بافت. فوراً اعمال می‌شود.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| وضوح شراره‌های لنز، به‌صورت تقسیم اندازهٔ صفحه بر توانی از دو. فوراً اعمال می‌شود.
Highest texture quality of people. Takes effect at once. ||| بیشترین کیفیت بافت افراد. فوراً اعمال می‌شود.
Highest texture quality of people's props. Takes effect at once. ||| بیشترین کیفیت بافت لوازم افراد. فوراً اعمال می‌شود.
Quality of parallax occlusion mapping. Takes effect at once. ||| کیفیت نگاشت پوشاندگی اختلاف منظر. فوراً اعمال می‌شود.
Ray-traced shadows of the sun. Takes effect at once. ||| سایه‌های خورشید با رهگیری پرتو. فوراً اعمال می‌شود.
Ray-traced shadows of local lights. Takes effect at once. ||| سایه‌های نورهای محلی با رهگیری پرتو. فوراً اعمال می‌شود.
Ray-traced shadows of distant lights. Takes effect at once. ||| سایه‌های نورهای دور با رهگیری پرتو. فوراً اعمال می‌شود.
Ray-traced shadows of moving objects. Takes effect at once. ||| سایه‌های اشیای متحرک با رهگیری پرتو. فوراً اعمال می‌شود.
Quality of shadows of see-through surfaces. Takes effect at once. ||| کیفیت سایه‌های سطوح شفاف. فوراً اعمال می‌شود.
Tinted shadows of see-through surfaces. Takes effect at once. ||| سایه‌های رنگی سطوح شفاف. فوراً اعمال می‌شود.
Quality of grass shadows. Takes effect at once. ||| کیفیت سایه‌های چمن. فوراً اعمال می‌شود.
Long shadows. Takes effect at once. ||| سایه‌های بلند. فوراً اعمال می‌شود.
Shadows of particles. Takes effect at once. ||| سایه‌های ذرات. فوراً اعمال می‌شود.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| سایه‌های نرم. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| شدت وضوح‌بخشی دوم در بخش پیشرفته؛ مصرف‌کننده‌ای برای آن پیدا نشده است. فوراً اعمال می‌شود.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| نمونه‌های بازتاب و پوشاندگی در فضای صفحه. فوراً اعمال می‌شود.
Lets the title use its transfer queues. Takes effect at once. ||| به بازی اجازه می‌دهد از صف‌های انتقال خود استفاده کند. فوراً اعمال می‌شود.
Quality of trees. Takes effect at once. ||| کیفیت درختان. فوراً اعمال می‌شود.
Tessellation of trees. Takes effect at once. ||| شبکه‌بندی درختان. فوراً اعمال می‌شود.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| کیفیت جایگزین‌های دوبعدی اشیای دور. فوراً اعمال می‌شود.
Detail bias of vehicles. Takes effect at once. ||| انحراف جزئیات خودروها. فوراً اعمال می‌شود.
Highest texture quality of vehicles. Takes effect at once. ||| بیشترین کیفیت بافت خودروها. فوراً اعمال می‌شود.
Vehicles in high detail at once. Takes effect at once. ||| تعداد خودروهایی که هم‌زمان با جزئیات بالا نمایش داده می‌شوند. فوراً اعمال می‌شود.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت نورپردازی جلوه‌های حجمی. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| پیمایش پرتو برای جلوه‌های حجمی با وضوح بدون محدودیت. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت نورپردازی آب. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Width of the water reflection. Takes effect at once. ||| عرض بازتاب آب. فوراً اعمال می‌شود.
Height of the water reflection. Takes effect at once. ||| ارتفاع بازتاب آب. فوراً اعمال می‌شود.
Screen-space reflections on water. Takes effect at once. ||| بازتاب‌های آب در فضای صفحه. فوراً اعمال می‌شود.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| کیفیت شبیه‌سازی آب. فوراً اعمال می‌شود و بازی منابع رندر را دوباره می‌سازد.
Quality of the water surface wave simulation. Takes effect at once. ||| کیفیت شبیه‌سازی موج سطح آب. فوراً اعمال می‌شود.
Tessellation of water. Takes effect at once. ||| شبکه‌بندی آب. فوراً اعمال می‌شود.
Highest texture quality of weapons. Takes effect at once. ||| بیشترین کیفیت بافت سلاح‌ها. فوراً اعمال می‌شود.
Quality of the world height-map shadows. Takes effect at once. ||| کیفیت سایه‌های نقشهٔ ارتفاع جهان. فوراً اعمال می‌شود.
Multisampling of the map. Takes effect at once. ||| نمونه‌برداری چندگانهٔ نقشه. فوراً اعمال می‌شود.
Variable-rate shading. Takes effect at once. ||| سایه‌زنی با نرخ متغیر. فوراً اعمال می‌شود.
Quality of the time-of-day effects. Takes effect at once. ||| کیفیت جلوه‌های زمان روز. فوراً اعمال می‌شود.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| انحراف سطح بافت که دستی اضافه می‌شود (کمتر از 0 واضح‌تر و بیشتر از 0 تارتر). فوراً اعمال می‌شود.
# Additional Darner, CNF and save states
Screen effects ||| جلوه‌های تصویر
Vignette ||| تیرگی حاشیهٔ تصویر
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| تیرگی حاشیهٔ خود تصویر. خاموش آن را حذف می‌کند و روشن همان حالت بازی است. به اجرای دوباره نیاز دارد.
Aim and speed vignette ||| تیرگی حاشیه هنگام نشانه‌گیری و سرعت
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| تیرگی بیشتر حاشیه هنگام نشانه‌گیری یا حرکت سریع. خاموش آن را حذف می‌کند؛ در آن لحظه‌ها نورسنجی بدون تغییر می‌ماند. روشن همان حالت بازی است. به اجرای دوباره نیاز دارد.
Dark screen edges ||| لبه‌های تیرهٔ صفحه
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| تیرگی بالا، پایین و کناره‌های تصویر. خاموش آن را حذف می‌کند و روشن همان حالت بازی است. به اجرای دوباره نیاز دارد.
Screen overlay ||| لایهٔ روی تصویر
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| بافت تمام‌صفحه روی تصویر. خاموش آن را حذف می‌کند و روشن همان حالت بازی است. به اجرای دوباره نیاز دارد.
Lens flare ||| شرارهٔ لنز
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| شرارهٔ لنز. خاموش آن را حذف می‌کند و فایل اجرایی نسخهٔ 1.0.2.1 را تغییر می‌دهد؛ نسخه‌های دیگر دست‌نخورده می‌مانند. روشن همان حالت بازی است. به اجرای دوباره نیاز دارد.
Depth of field ||| عمق میدان
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| تاری بخش‌هایی که جلوتر یا عقب‌تر از نقطهٔ فوکوس‌اند. خاموش آن را حذف می‌کند و روشن همان حالت بازی است. به اجرای دوباره نیاز دارد.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| رهگیری پرتوی بازی برای نور، سایه و بازتاب. خاموش: تخمین نور جایگزین می‌شود. نرم‌افزاری: رهگیری پرتوی خود بازی که کندتر است و حافظهٔ گرافیکی بیشتری نیاز دارد. سخت‌افزاری: پرتوها روی هسته‌های رهگیری پرتوی کارت اجرا می‌شوند. آزمایشی است.
Hardware ||| سخت‌افزاری
Software ||| نرم‌افزاری
Loading saves... ||| در حال بارگذاری ذخیره‌ها...
No saves in the list yet. ||| هنوز ذخیره‌ای در فهرست نیست.
Could not load the saves list: {0} ||| بارگذاری فهرست ذخیره‌ها ممکن نشد: {0}
Installing {0}... ||| در حال نصب {0}...
Installed {0} into {1}. ||| {0} در {1} نصب شد.
Re-Saved: {0}. ||| ذخیره بازگردانده شد: {0}.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| هنوز پیدا نشده است. CNF را یک بار اجرا کنید تا پوشهٔ data\TITLE_ID ساخته شود، سپس این صفحه را دوباره باز کنید.
Changes are written to {0} at once. Some take effect at the next start. ||| تغییرات فوراً در {0} نوشته می‌شوند. برخی در اجرای بعدی اعمال می‌شوند.
{0} = {1} written to settings.ini. ||| مقدار {0} = {1} در settings.ini نوشته شد.
Not written: {0} ||| نوشته نشد: {0}
Choose a CNF release to download: ||| نسخه‌ای از CNF را برای دریافت انتخاب کنید:
Choose a release of leila.exe to download: ||| نسخه‌ای از leila.exe را برای دریافت انتخاب کنید:
Choose the victory.exe you added yourself ||| فایل victory.exe را که خودتان اضافه کرده‌اید انتخاب کنید
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| هنوز پیدا نشده است. CNF را یک بار اجرا کنید تا پوشهٔ data\TITLE_ID\saves ساخته شود، سپس «تازه‌سازی» را بزنید.
Installed for: {0} ||| نصب‌شده برای: {0}
Update available: {0} ||| به‌روزرسانی در دسترس است: {0}
Latest version: {0} ||| آخرین نسخه: {0}
Up to date ({0}). ||| به‌روز است ({0}).
Installed: {0}. Update available: {1}. ||| نصب‌شده: {0}. به‌روزرسانی در دسترس است: {1}.
Installed: {0} (up to date). ||| نصب‌شده: {0} (به‌روز).
Could not read the CNF release page: {0} ||| خواندن صفحهٔ نسخه‌های CNF ممکن نشد: {0}
Latest release: {0}. Click Install to download it. ||| آخرین نسخه: {0}. برای دریافت آن روی «نصب» کلیک کنید.
Could not load the CNF releases: {0} ||| بارگذاری نسخه‌های CNF ممکن نشد: {0}
Downloading larp.zip... ||| در حال دریافت larp.zip...
Input: {0} ||| ورودی: {0}
Output: {0} ||| خروجی: {0}
■  Stop Game ||| ■  توقف بازی
Updated ||| به‌روزشده
Updated: {0} ||| به‌روزشده: {0}
1 level down ||| یک سطح کمتر
2 levels down ||| دو سطح کمتر
boost ||| تقویت
full ||| کامل
ultra ||| بسیار بالا
{0}  (experimental) ||| {0}  (آزمایشی)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| پاک شد. دکمه‌های این اجراکنندهٔ دلخواه تا تعیین نشانی GitHub غیرفعال‌اند.
Saved: {0} ||| ذخیره شد: {0}
This runner has no console selection. ||| این اجراکننده گزینهٔ انتخاب کنسول ندارد.
the latest release has no darner.exe. ||| آخرین نسخه فایل darner.exe ندارد.
the latest release has no {0}. ||| آخرین نسخه فایل {0} ندارد.
the latest release has no {0}. Use the Releases page. ||| آخرین نسخه فایل {0} ندارد. از صفحهٔ نسخه‌ها استفاده کنید.
Foxhound.exe was not found in the zip. ||| فایل Foxhound.exe در فایل zip پیدا نشد.
Could not check for updates (offline?). ||| بررسی به‌روزرسانی‌ها ممکن نشد (اینترنت قطع است؟).
Could not start Foxhound.exe: {0} ||| اجرای Foxhound.exe ممکن نشد: {0}
Installed in {0} ||| نصب‌شده در {0}
Installed in {0} (release {1}) ||| نصب‌شده در {0} (نسخهٔ {1})
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| نسخهٔ نصب‌شده نامشخص است. آخرین نسخه: {0}. برای دریافت آن روی «نصب» کلیک کنید.
Could not load the ReVIctory releases: {0} ||| بارگذاری نسخه‌های ReVIctory ممکن نشد: {0}
Downloading victory.exe... ||| در حال دریافت victory.exe...
Checking victory.exe against all releases... ||| در حال بررسی victory.exe در برابر همهٔ نسخه‌ها...
Add variable ||| افزودن متغیر
Open Release ||| بازکردن صفحهٔ نسخه
No GitHub URL set yet. Set it in Custom Runners above. ||| هنوز نشانی GitHub تعیین نشده است. آن را در بخش اجراکننده‌های دلخواه در بالا تعیین کنید.
Exe runs ||| فایل اجرایی اجرا می‌شود
First frame ||| نخستین فریم
Main menu ||| منوی اصلی
In the world ||| ورود به محیط بازی
Playable ||| قابل‌بازی
Complete ||| کامل
Groundwork ||| زیرساخت اولیه
RT on ||| رهگیری پرتو روشن
RT off ||| رهگیری پرتو خاموش
{n0} testers · {n1} with evidence ||| {n0} آزمایش‌کننده · {n1} گزارش همراه با مدرک
Game executable (*.exe) ||| فایل اجرایی بازی (*.exe)
All files ||| همهٔ فایل‌ها
1.5. Get Community Fix ||| ۱.۵. دریافت Community Fix
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| وصله/اصلاح جامعه برای larp.exe، ولی الزامی نیست. وقتی runner را معمولی به‌روز می‌کنید، باید این وصله را دوباره اعمال کنید.
(Patch applied) ||| (وصله اعمال شد)
(Not applied, but not required) ||| (اعمال نشده، ولی لازم نیست)
Install V ||| نصب V
Delete Community fix ||| حذف Community Fix
Change game folder ||| تغییر پوشه بازی
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| پوشه بازی را انتخاب کنید. این همان Game Folder در تنظیمات است و game-dir.txt با آن بازنویسی می‌شود.
Choose the game folder ||| پوشه بازی را انتخاب کنید
Choose a fix release (newest first): ||| یک نسخهٔ وصله انتخاب کنید (جدیدترین اول):
Download the normal runner first: 1. Get the runner. ||| ابتدا runner معمولی را دانلود کنید: ۱. دریافت runner
Not applied yet. Click Install V. ||| هنوز اعمال نشده. روی نصب V کلیک کنید.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| larp.exe معمولی (larp-original.exe) را برمی‌گرداند. فقط وقتی وصله اعمال شده کار می‌کند.
Only Install "Update" if you have a full build! ||| فقط در صورت داشتن نسخهٔ کامل، «Update» را نصب کنید!
Export/Import Save ||| خروجی/ورودی ذخیره
Export Save ||| خروجی ذخیره
Import Save ||| ورود ذخیره
Choose the runner whose save you want to export. ||| رانری را انتخاب کنید که می‌خواهید ذخیره‌اش را خروجی بگیرید.
No installed runner has a saves folder yet. ||| هیچ رانر نصب‌شده‌ای هنوز پوشهٔ ذخیره ندارد.
Exported {0}. ||| {0} خروجی گرفته شد.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| زیرپوشه یا پوشهٔ والد پوشهٔ ذخیره را انتخاب نکنید. باید خود پوشهٔ ذخیره را انتخاب کنید.
Name this save ||| این ذخیره را نام‌گذاری کنید
Give the save a name: ||| یک نام برای ذخیره وارد کنید:
A save with this name already exists. ||| ذخیره‌ای با این نام از قبل وجود دارد.
Imported {0}. ||| {0} وارد شد.
Export failed: {0} ||| خروجی ناموفق بود: {0}
Import failed: {0} ||| ورود ناموفق بود: {0}
The folder must be named "saves". Choose the saves folder itself. ||| پوشه باید «saves» نام داشته باشد. خود پوشهٔ ذخیره را انتخاب کنید.
The name contains characters that are not allowed in a file name. ||| نام شامل نویسه‌هایی است که در نام فایل مجاز نیستند.
Choose folder ||| انتخاب پوشه
MFG Unlocker for Nvidia ||| MFG Unlocker برای Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| قفل Multi Frame Generation را برای کارت‌های Nvidia باز می‌کند. روی کارت‌های AMD کار نمی‌کند!
Install MFG Unlocker into: ||| نصب MFG Unlocker در:
Could not read the MFG Unlocker release page: {0} ||| خواندن صفحهٔ انتشار MFG Unlocker ممکن نشد: {0}
The newest release has no MFGUnlocker zip. ||| جدیدترین انتشار فایل zip MFGUnlocker ندارد.
Could not read the MFG Unlocker releases: {0} ||| خواندن انتشارهای MFG Unlocker ممکن نشد: {0}
No MFG Unlocker release with a zip was found. ||| هیچ انتشار MFG Unlocker با فایل zip پیدا نشد.
Choose an MFG Unlocker version to download: ||| یک نسخهٔ MFG Unlocker برای دانلود انتخاب کنید:
Install an older MFG Unlocker ||| نصب نسخهٔ قدیمی‌تر MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| MFGUnlocker.dll از {0} حذف شود؟ سایر مودها تغییر نمی‌کنند.
Could not install MFG Unlocker: {0} ||| نصب MFG Unlocker ممکن نشد: {0}
The zip has no MFGUnlocker.dll. ||| فایل zip شامل MFGUnlocker.dll نیست.
(newest) ||| (جدیدترین)
Select Version (+ Pre-Release) ||| انتخاب نسخه (همه)
Stable Last ||| آخرین نسخهٔ پایدار
Controller Navigation: ON ||| ناوبری با کنترلر: روشن
Controller Navigation: OFF ||| ناوبری با کنترلر: خاموش
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| با کنترلر Xbox (XInput) در لانچر حرکت کنید: دکمه‌های جهت‌نما یا آنالوگ چپ برای حرکت، A برای انتخاب، B برای بازگشت، LB/RB برای تغییر صفحه. هنگام اجرای بازی متوقف می‌شود. کنترلرهای PlayStation از طریق Steam Input یا DS4Windows کار می‌کنند.
Delete the selected local save. GitHub saves cannot be deleted. ||| ذخیره محلی انتخاب‌شده را حذف می‌کند. ذخیره‌های GitHub قابل حذف نیستند.
Only local saves can be deleted. Saves from GitHub are not affected. ||| فقط ذخیره‌های محلی قابل حذف‌اند. ذخیره‌های GitHub تغییر نمی‌کنند.
Delete this local save? This cannot be undone. ||| این ذخیره محلی حذف شود؟ این کار قابل بازگشت نیست.
Could not delete the save: {0} ||| حذف ذخیره انجام نشد: {0}
Deleted {0}. ||| {0} حذف شد.
Quit ||| خروج
Quit Americas Launcher? ||| از Americas Launcher خارج می‌شوید؟
Game ||| بازی
Runners & Storage ||| رانرها و فضای ذخیره‌سازی
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| فایل folders.txt را بررسی کنید و جابه‌جایی ناتمام پوشه را در Darner به پایان برسانید. سپس صفحه را تازه کنید.
Check the Vodka data folder in Launch Options before managing saves. ||| پیش از مدیریت ذخیره‌ها، پوشهٔ داده‌های Vodka را در گزینه‌های اجرا بررسی کنید.
Limit startup update checks to once every 10 hours ||| بررسی به‌روزرسانی هنگام شروع حداکثر هر ۱۰ ساعت یک‌بار
Uninstall Darner… ||| حذف نصب Darner…
Uninstall ReVIctory… ||| حذف نصب ReVIctory…
Saves, data and mods are kept by default. ||| ذخیره‌ها، داده‌ها و مادها به‌طور پیش‌فرض حفظ می‌شوند.
Delete only {0}? Other files are kept. ||| فقط {0} حذف شود؟ سایر فایل‌ها حفظ می‌شوند.
Remove {0} and its local files? The game folder is kept. ||| {0} و فایل‌های محلی آن حذف شوند؟ پوشهٔ بازی حفظ می‌شود.
Clear this box to also delete saves, data and mods. ||| برای حذف ذخیره‌ها، داده‌ها و مادها نیز علامت این گزینه را بردارید.
Keep saves, data and mods ||| نگه‌داشتن ذخیره‌ها، داده‌ها و مادها
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| فقط bin\larp.exe حذف شود؟ سایر فایل‌های این پوشهٔ سفارشی حفظ می‌شوند.
Launcher updates ||| به‌روزرسانی‌های لانچر
Yes ||| بله
No ||| خیر
Folders ||| پوشه‌ها
soon ||| به‌زودی
Update Available ||| به‌روزرسانی موجود است
Launcher Language ||| زبان لانچر
Show Runners Name: ON ||| نمایش نام runner: روشن
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| هنگام اجرای بازی، نام runner را در Discord نشان می‌دهد. برای نمایش فقط GTA VI خاموش کنید.
Pipeline / shared cache for CNF ||| Pipeline / کش مشترک CNF
Pipeline / shared cache for Original CNF ||| Pipeline / کش مشترک Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / کش مشترک Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / کش مشترک Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| وقتی لانچر باز است، وضعیت Americas Launcher را در Discord نشان بده.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| هنگام اجرای بازی، نام نسخه فعال را در Discord نشان بده. برای نمایش فقط GTA VI این گزینه را خاموش کنید.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| اگر امنیت Windows دربارهٔ Original CNF هشدار داد، فایل را مسدود نگه دارید. منبع دانلود را بررسی کنید و پیش از اجرا از نگه‌دارندگان اجراکننده بخواهید هشدار را بررسی کنند.
Which runner's saves do you want to bring back? ||| ذخیره‌های کدام runner را می‌خواهید برگردانید؟
Wait until CNF has finished. ||| صبر کنید تا CNF تمام شود.
%LocalAppData%\CNF-Larp\cache ||| %LocalAppData%\CNF-Larp\cache
(applied) ||| (اعمال شد)
Could not load the fix releases: {0} ||| نسخه‌های وصله بارگذاری نشد: {0}
Could not read the fix releases: {0} ||| نسخه‌های وصله خوانده نشد: {0}
Failed to delete the CNF cache: {0} ||| کش CNF حذف نشد: {0}
Install failed (is the game still running?): {0} ||| نصب ناموفق بود (بازی هنوز در حال اجراست؟): {0}
Delete failed (is the game still running?): {0} ||| حذف ناموفق بود (بازی هنوز در حال اجراست؟): {0}
No Windows fix was found in the releases. ||| هیچ وصلهٔ ویندوز در نسخه‌ها پیدا نشد.
Top 10 of The race, from ||| ۱۰ برتر The race، از
Frame rate ||| نرخ فریم
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} اندازهٔ ورودی را رندر می‌کند و تا اندازهٔ خروجی بزرگ می‌کند.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} این اندازه را رندر می‌کند و به 1080p بزرگ می‌کند.
by {0} ||| توسط {0}
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| اتصال به git.gtahub.st برقرار نشد. ممکن است این سایت در شبکهٔ شما مسدود باشد یا موقتاً در دسترس نباشد. اتصال اینترنت خود را بررسی کنید (یا شبکهٔ دیگری را امتحان کنید) و دوباره تلاش کنید.
Check manually added CNF ||| بررسی CNF که دستی اضافه شده
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| یک پوشهٔ CNF-Larp را که خودتان گذاشته‌اید انتخاب کنید. به‌روزرسانی‌ها، کش مشترک و ذخیره‌ها از آن پوشه استفاده می‌کنند.
Move CNF folder ||| انتقال پوشهٔ CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| جدیدترین worldsmith.dll را دانلود می‌کند.
Original CNF Mods Folder ||| پوشهٔ مادهای Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| مادهای Original CNF هنوز کار نمی‌کنند. آزمایش نشده‌اند.
Larpcity (Community) Mods Folder ||| پوشهٔ مادهای Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| پوشهٔ مادها داخل پوشهٔ Community CNF-Larp. اگر نباشد، لانچر آن را می‌سازد. این پوشه اینجا قابل تغییر نیست.
Larp-AMD Mods Folder ||| پوشهٔ مادهای Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| پوشهٔ مادها داخل پوشهٔ Larp-AMD. اگر نباشد، لانچر آن را می‌سازد. این پوشه اینجا قابل تغییر نیست.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| worldsmith.dll را در runnerهای انتخابی نصب می‌کند: Darner، VIctory Based Runners، Vodka، Community CNF-Larp و Larp-AMD. Original CNF شامل نمی‌شود.
Choose a World Smith Trainer VI version to download: ||| یک نسخهٔ World Smith Trainer VI برای دانلود انتخاب کنید:
Install an older World Smith Trainer VI ||| نصب نسخهٔ قدیمی‌تر World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| خواندن نسخه‌های World Smith Trainer VI ممکن نشد: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| نسخه‌ای از World Smith Trainer VI با worldsmith.dll پیدا نشد.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| پوشهٔ ذخیرهٔ CNF اصلی
Larpcity (Community) save folder ||| پوشهٔ ذخیرهٔ CNF-Larp جامعه
Phone photos ||| عکس‌های گوشی
Export PNG ||| خروجی PNG
No phone photos found. Choose the game's storage folder. ||| عکسی یافت نشد. پوشهٔ storage بازی را انتخاب کنید.
Cannot read this folder. Choose the game's storage folder. ||| خواندن پوشه ممکن نیست. پوشهٔ storage بازی را انتخاب کنید.
Cannot read this photo. Try another file or refresh. ||| عکس خوانده نشد. فایل دیگری را امتحان یا فهرست را تازه کنید.
Could not export. Choose a new PNG file name. ||| خروجی ذخیره نشد. نام جدیدی برای فایل PNG انتخاب کنید.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| ممکن است بازی فایل‌های پوشهٔ دوم saves را نادیده بگیرد. پیش از هر تغییری از هر دو پوشه نسخهٔ پشتیبان بگیرید.
Gimzzy save folder ||| پوشهٔ ذخیرهٔ Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| هنوز پیدا نشده است. Gimzzy را یک بار اجرا کنید تا پوشهٔ data\TITLE_ID\saves ساخته شود، سپس «تازه‌سازی» را بزنید.
Achievements ||| دستاوردها
Only IDs and progress recorded on this PC are available. ||| فقط شناسه‌ها و میزان پیشرفت ثبت‌شده در این رایانه در دسترس است.
Recorded {0} · Completed {1} ||| ثبت‌شده {0} · تکمیل‌شده {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| هنوز پیشرفتی در این رایانه ثبت نشده است. نسخهٔ 1.3.1 و نسخه‌های قدیمی‌تر LarpCity دستاوردها را ثبت نمی‌کنند.
Some records could not be read. Check the data folder and refresh. ||| خواندن برخی رکوردها ممکن نبود. پوشهٔ داده‌ها را بررسی و فهرست را تازه کنید.
Choose data folder ||| انتخاب پوشهٔ داده‌ها
Larp-AMD save folder ||| پوشهٔ ذخیرهٔ Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار در پوشهٔ CNF-Larp-Community پیدا می‌شود: data\<TITLE_ID>\saves. شناسهٔ بازی روی هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. پوشه را اینجا نمی‌توان تغییر داد.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار در پوشهٔ CNF-Larp-AMD پیدا می‌شود: data\<TITLE_ID>\saves. شناسهٔ بازی روی هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. پوشه را اینجا نمی‌توان تغییر داد.
Install downloads the zip release from github.com/iceboerg00/larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install نسخهٔ zip را از github.com/iceboerg00/larp-amd دانلود می‌کند، سپس configure.cmd را در لاگ زیر اجرا می‌کند. Play فایل series-s.cmd یا series-x.cmd را اجرا می‌کند.
Original CNF ||| CNF اصلی
original CNF build ||| نسخهٔ اصلی CNF
Community CNF-Larp ||| CNF-Larp جامعه
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp جامعه برای GPU مربوط به AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install نسخهٔ nvidia-FULL یا amd-FULL را از github.com/larpcity/larp دانلود می‌کند، سپس configure.cmd را در لاگ زیر اجرا می‌کند. Play فایل series-s.cmd یا series-x.cmd را اجرا می‌کند.
Broken for now. It will be fixed later. ||| فعلاً خراب است. بعداً رفع خواهد شد.
Please continue from the log below. ||| لطفاً از گزارش زیر ادامه دهید.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| نصب، فایل larp.zip را دریافت و استخراج می‌کند و سپس configure.cmd را در گزارش زیر اجرا می‌کند. Play فایل series-s.cmd یا series-x.cmd را اجرا می‌کند.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| ابتدا Game Folder را در تنظیمات مشخص کنید. configure.cmd این را به‌عنوان اولین سؤال می‌پرسد.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| آن را به‌صورت دستی دانلود کنید و با انتخاب پوشهٔ CNF از آیکون چرخ‌دنده در بالا سمت راست، تنظیم کنید.
(please extract the file from the zip) ||| (ابتدا فایل را از zip خارج کنید)
Set default folder ||| تنظیم پوشهٔ پیش‌فرض
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| دوباره از پوشهٔ استاندارد CNF-Larp در AppData استفاده کنید. فایل‌ها منتقل نمی‌شوند.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| کل پوشهٔ CNF-Larp را به جای دیگری منتقل کنید. به‌روزرسانی‌ها، کش مشترک و ذخیره‌ها از محل جدید استفاده می‌کنند.
Choose the CNF-Larp folder ||| پوشهٔ CNF-Larp را انتخاب کنید
Choose where to move CNF-Larp ||| انتخاب کنید CNF-Larp کجا منتقل شود
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| این پوشه شبیه CNF-Larp نیست. پوشه‌ای را انتخاب کنید که bin\larp.exe یا series-s.cmd یا series-x.cmd در آن است.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| پوشهٔ CNF-Larp به جای جدیدی منتقل می‌شود. انتقال ممکن است تنظیمات سیستم را که به پوشهٔ قدیمی اشاره می‌کنند خراب کند، مثلاً میانبرها یا پیوندها. با احتیاط ادامه می‌دهید؟
CNF is not installed here, so there is nothing to move. ||| CNF اینجا نصب نیست، پس چیزی برای انتقال وجود ندارد.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| پوشهٔ CNF-Larp از قبل در {0} وجود دارد. محل دیگری را انتخاب کنید.
Could not move CNF-Larp: {0} ||| انتقال CNF-Larp ممکن نشد: {0}
CNF-Larp was moved to: {0} ||| CNF-Larp به این مکان منتقل شد: {0}
Pick a place outside the CNF-Larp folder. ||| محلی خارج از پوشهٔ CNF-Larp انتخاب کنید.
Preparing the move... ||| در حال آماده‌سازی انتقال...
Moving CNF-Larp: {0}% ({1} of {2}) ||| در حال انتقال CNF-Larp: {0}% ({1} از {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار در پوشهٔ CNF-Larp پیدا می‌شود: data\<TITLE_ID>\saves. شناسهٔ بازی روی هر رایانه فرق دارد، پس لانچر آن را برای شما پیدا می‌کند. پوشه را اینجا نمی‌توان تغییر داد.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| پوشهٔ مادها داخل پوشهٔ CNF-Larp. اگر نباشد لانچر آن را می‌سازد. پوشه را اینجا نمی‌توان تغییر داد.
Export/Import ▾ ||| برون‌بری / درون‌ریزی ▾
Export a save from this PC into a local zip, or import one back. ||| یک ذخیرهٔ بازی را از این رایانه به یک فایل ZIP محلی صادر کنید یا دوباره از یک فایل ZIP وارد کنید.
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| افزودن پوشه محلی
CNF-Larp was copied to  ||| CNF-Larp در این مسیر کپی شد: 
Change Console ||| تغییر کنسول
Choose the Game Folder and the Game Executable in Settings first. ||| ابتدا پوشه بازی و فایل اجرایی بازی را در تنظیمات انتخاب کنید.
Cool Start failed:  ||| Cool Start ناموفق بود: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start همه ران‌نرهای نصب‌شده (Victory / XCL)، کش pipeline/shader را حذف کرده و فایل‌های محلی Americas Launcher را بازنشانی می‌کند.\n\nآیا مطمئن هستید که می‌خواهید از نو شروع کنید؟
Could not check the release page:  ||| بررسی صفحه نسخه‌ها ممکن نشد: 
Could not delete darner.exe:  ||| حذف darner.exe ممکن نشد: 
Could not delete everything about ReVIctory:  ||| حذف کامل ReVIctory ممکن نشد: 
Could not delete everything about darner:  ||| حذف کامل darner ممکن نشد: 
Could not delete everything:  ||| حذف همه‌چیز ممکن نشد: 
Could not delete victory.exe:  ||| حذف victory.exe ممکن نشد: 
Could not install World Smith Trainer VI:  ||| نصب World Smith Trainer VI ممکن نشد: 
Could not load the other releases from the release page:  ||| بارگذاری سایر نسخه‌ها از صفحه نسخه‌ها ممکن نشد: 
Could not make the saves.old backup:  ||| ایجاد نسخه پشتیبان saves.old ممکن نشد: 
Could not move CNF-Larp:  ||| انتقال CNF-Larp ممکن نشد: 
Could not move everything:  ||| انتقال همه‌چیز ممکن نشد: 
Could not move the file:  ||| انتقال فایل ممکن نشد: 
Could not open browser:  ||| باز کردن مرورگر ممکن نشد: 
Could not open the file:  ||| باز کردن فایل ممکن نشد: 
Could not open the folder:  ||| باز کردن پوشه ممکن نشد: 
Could not read the World Smith Trainer VI release page:  ||| خواندن صفحه نسخه‌های World Smith Trainer VI ممکن نشد: 
Could not read the World Smith Trainer VI releases:  ||| خواندن نسخه‌های World Smith Trainer VI ممکن نشد: 
Could not rename the folder to CNF-Larp:  ||| تغییر نام پوشه به CNF-Larp ممکن نشد: 
Could not start darner.exe:  ||| اجرای darner.exe ممکن نشد: 
Delete everything in the mods folder of  ||| حذف همه موارد پوشه mods این مسیر: 
Delete worldsmith.dll from:  ||| حذف worldsmith.dll از: 
Failed to delete Darner cache:  ||| حذف کش Darner ممکن نشد: 
Failed to delete pipeline cache:  ||| حذف کش pipeline ممکن نشد: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌صورت خودکار در پوشه CNF-Larp پیدا شد: data\&lt;TITLE_ID&gt;\saves. شناسه عنوان در هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. این پوشه را اینجا نمی‌توان تغییر داد.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌صورت خودکار در پوشه CNF-Larp-AMD پیدا شد: data\&lt;TITLE_ID&gt;\saves. شناسه عنوان در هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. این پوشه را اینجا نمی‌توان تغییر داد.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌صورت خودکار در پوشه CNF-Larp-Community پیدا شد: data\&lt;TITLE_ID&gt;\saves. شناسه عنوان در هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. این پوشه را اینجا نمی‌توان تغییر داد.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌صورت خودکار پیدا شد: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. شناسه عنوان در هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. این پوشه را اینجا نمی‌توان تغییر داد.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌صورت خودکار پیدا شد: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. شناسه عنوان در هر رایانه متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. این پوشه را اینجا نمی‌توان تغییر داد.
Install failed:  ||| نصب ناموفق بود: 
Launch Options ||| گزینه‌های اجرا
Move folder ||| انتقال پوشه
New ||| جدید
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| هنوز پیدا نشد. یک بار CNF را اجرا کنید تا پوشه data\\TITLE_ID\\saves ساخته شود، سپس روی تازه‌سازی بزنید.
Open this runner's GitHub page in your browser. ||| صفحه GitHub این ران‌نر را در مرورگر باز کنید.
Please select the required information from the log. ||| لطفاً اطلاعات لازم را از گزارش انتخاب کنید.
Re-Save brings back the saves from before Install for:  ||| Re-Save ذخیره‌های قبل از نصب را برای این موارد بازمی‌گرداند: 
Re-Save failed:  ||| Re-Save ناموفق بود: 
Setup completed. ||| نصب کامل شد.
Some files could not be deleted:\n ||| برخی فایل‌ها حذف نشدند:\n
Start  ||| شروع 
Streamline folder (bin\\x64) ||| پوشه Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| نسخه کنسولی که اینجا انتخاب می‌کنید ذخیره می‌شود و اجراهای بعدی مستقیماً همان کنسول را راه‌اندازی می‌کنند. بعداً می‌توانید این گزینه را از تنظیمات بالا سمت راست Quick Play تغییر دهید.
The folder must be named \ ||| نام پوشه باید \ باشد
This deletes darner.exe and the whole folder  ||| این کار darner.exe و کل پوشه را حذف می‌کند: 
This deletes victory.exe and the whole folder  ||| این کار victory.exe و کل پوشه را حذف می‌کند: 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| این پوشه شبیه CNF-Larp نیست. پوشه‌ای را انتخاب کنید که bin\\larp.exe، series-s.cmd یا series-x.cmd در آن است.
Wait until the CNF runner has finished, then delete it. ||| صبر کنید تا ران‌نر CNF کارش تمام شود، سپس آن را حذف کنید.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| ذخیره فعلی شما در پوشه پشتیبانی به نام saves.old، کنار پوشه saves نگه داشته شد، برای: 
Your own extra arguments and environment variables for each runner. ||| آرگومان‌ها و متغیرهای محیطی اضافی خودتان برای هر ران‌نر.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe باید در پوشه‌ای دانلود شود که فایل‌های بازی و فایل exe بازی در آن قرار دارند 
Adding OptiScaler will be available from the mod list. ||| افزودن OptiScaler از فهرست mods در دسترس خواهد بود.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| راه‌اندازی ساده‌تر: یک راهنمای شروع اضافه می‌شود تا کاربران جدید سریع‌تر شروع کنند.
•  Larp-AMD in CNF ||| •  Larp-AMD در CNF
•  Larpcity in CNF ||| •  Larpcity در CNF
•  Original CNF in CNF ||| •  CNF اصلی در CNF
Quick Play will be more useful and better looking. ||| Quick Play کاربردی‌تر و زیباتر خواهد شد.
The Mods section will be improved and its mod list expanded. ||| بخش Mods بهبود می‌یابد و فهرست mods آن گسترش می‌یابد.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| ران‌نرهای Vodka، Larp-dilih و Gimzzy اضافه خواهند شد.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| زبان جدیدی برای لانچر می‌خواهید؟ درخواست زبان خود را از طریق پیوند پرسش‌ها و درخواست‌ها در پایین سمت چپ بفرستید.
Add Custom Runner ||| افزودن اجراکنندهٔ دلخواه
Add to favourites ||| افزودن به علاقه‌مندی‌ها
Remove from favourites ||| حذف از علاقه‌مندی‌ها
Remove this custom runner? ||| این اجراکنندهٔ دلخواه حذف شود؟
Open page ||| باز کردن صفحه
Installed ||| نصب شده
Has its own page: Launch > {0} ||| صفحهٔ جداگانهٔ خود را دارد: اجرا > {0}
Settings on its own page ||| تنظیمات در صفحهٔ خودش
Open its page: settings, updates and the log. ||| صفحهٔ آن را باز می‌کند: تنظیمات، به‌روزرسانی‌ها و گزارش.
Game Settings ||| تنظیمات بازی
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| نسخه کنسولی که اینجا انتخاب می‌کنید ذخیره می‌شود و اجراهای بعدی مستقیماً همان کنسول را راه‌اندازی می‌کنند. بعداً می‌توانید این گزینه را از تنظیمات بالا سمت راست Quick Play تغییر دهید.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| صفحهٔ GitHub مربوط به Vodka را در مرورگر باز می‌کند.
Select Version ||| انتخاب نسخه
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| هر نسخه‌ای از GitHub، از جمله پیش‌نسخه‌ها، را انتخاب کنید. کامیت آن دریافت و ساخته می‌شود.
Checks whether a newer release or commit is available. ||| بررسی می‌کند که نسخه یا کامیت جدیدتری هست یا نه.
New source is downloaded. Build it to get vodka.exe. ||| کد جدید دریافت شد. آن را بسازید تا vodka.exe به دست آید.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| فقط در اجرای اول: Vodka شیدرها را کامپایل می‌کند — این کار ممکن است ده‌ها دقیقه طول بکشد (حدود ۳۰ تا ۴۰ دقیقه روی کارت ۱۶ گیگابایتی)؛ بارگذاری کند است، آن را نبندید. اگر بعد از کامپایل صفحه خاکستری یا بی‌حرکت ماند، یک بار در پنجرهٔ بازی Enter را بزنید.
Larpcity in Larp Based ||| Larpcity در Larp Based
Original CNF in Larp Based ||| CNF اصلی در Larp Based
Larp-AMD in Larp Based ||| Larp-AMD در Larp Based
Built from source (Stable or Select Version) ||| ساخته‌شده از کد (پایدار یا نسخهٔ انتخابی)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - رانر Larp-CNF مبتنی بر Larp
Vodka Mods Folder ||| پوشهٔ مادهای Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| پوشهٔ مادها داخل پوشهٔ Vodka (به‌طور پیش‌فرض ‎%LOCALAPPDATA%\larp\mods‎). Vodka در اجرای بعدی همهٔ فایل‌های ‎.dll و ‎.asi داخل آن را بارگذاری می‌کند. مادهای پوشهٔ mods کنار vodka.exe را هم بارگذاری می‌کند که اینجا نشان داده نمی‌شود. پوشه را اینجا نمی‌توان تغییر داد.
Gimzzy Mods Folder ||| پوشهٔ مادهای Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| پوشهٔ مادها داخل پوشهٔ Gimzzy. لانچر آن را نمی‌سازد. پوشه را اینجا نمی‌توان تغییر داد.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy هنوز مادها را بارگذاری نمی‌کند. فایل‌های این پوشه اثری ندارند.
Pipeline / shared cache for Vodka ||| کش پایپ‌لاین / مشترک Vodka
Interface size ||| اندازهٔ رابط کاربری
# Catch-up for missing text
Default (the game's saved setting) ||| پیش‌فرض (تنظیم ذخیره‌شدهٔ بازی)
Game settings: to change the game's settings, press F10 in the game. ||| تنظیمات بازی: برای تغییر تنظیمات بازی، داخل بازی F10 را بزنید.
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| در اجرای بعدی بازی همهٔ DLLهای پوشهٔ مادهای Darner را بارگذاری می‌کند. فقط مادهایی را که به آن‌ها اعتماد دارید در آن پوشه نگه دارید.
Before you start the game, press Runtime and download the required files. ||| پیش از اجرای بازی، Runtime را بزنید و فایل‌های لازم را دریافت کنید.
Coming soon ||| به‌زودی
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| فایل‌های Runtime (DLSS، Streamline، FSR، ...) را کنار vodka.exe دریافت می‌کند.
Error fix ||| رفع خطا
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| برای Darner، هنگام نصب وقتی پرسیده شد مادها را فعال کنید. می‌توانید «بارگذاری مادها» را در تنظیمات بازی ← تنظیمات دیگر ← ابزارها هم تغییر دهید. بازی را دوباره اجرا کنید و سپس F8 را بزنید.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار پیدا می‌شود: ‎%LOCALAPPDATA%\larp\data\<TITLE_ID>\saves‎. شناسهٔ عنوان در هر رایانه فرق دارد، پس لانچر آن را برایتان پیدا می‌کند. پوشه را اینجا نمی‌توان تغییر داد.
Install Stable ||| نصب نسخهٔ پایدار
Larp-dilih and Gimzzy runners will be added. ||| رانرهای Larp-dilih و Gimzzy اضافه خواهند شد.
Load mods ||| بارگذاری مادها
Open the LarpCity error guide ||| باز کردن راهنمای خطاهای LarpCity
Runtime ||| Runtime
The commit of the latest GitHub release (recommended). ||| کامیت آخرین نسخهٔ GitHub (پیشنهادی).
Vodka (Inside of Launch page) ||| Vodka (داخل صفحهٔ اجرا)
Vodka Save folder ||| پوشهٔ ذخیرهٔ Vodka
# Play time
Play time ||| زمان بازی
No play time yet. It is counted from Play until the game closes. ||| هنوز زمان بازی ثبت نشده است. از زدن اجرا تا بسته شدن بازی شمرده می‌شود.
{n0} h {n1} min ||| {n0} ساعت {n1} دقیقه
{n0} h ||| {n0} ساعت
{n0} min ||| {n0} دقیقه
less than a minute ||| کمتر از یک دقیقه
Played: {0} ||| بازی شده: {0}
In all: {0} ||| در مجموع: {0}
Running now ||| در حال اجرا
Last played {0} ||| آخرین بازی {0}
Played {0} this time, {1} in all. ||| این بار {0} بازی کردید، در مجموع {1}.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| اجرای سریع هنوز تنظیم نشده است. اول آن را در خانه تنظیم کنید.
{0} is not installed. Install it on the Larp Based page first. ||| {0} نصب نیست. اول آن را در صفحهٔ Larp Based نصب کنید.
{0} is not installed. Install it in the launcher first. ||| {0} نصب نیست. اول آن را در لانچر نصب کنید.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| رانری به نام '{0}' وجود ندارد. از cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay یا شناسهٔ یک رانر (vodka، sandbar، ...) استفاده کنید.
# Discord button
Discord ||| Discord
Join our Discord for support ||| برای دریافت پشتیبانی به Discord ما بپیوندید
# Portwatch Mods
Browse Portwatch mods ||| مرور مادهای Portwatch
Portwatch Mods ||| مادهای Portwatch
Search mods or creators ||| جستجوی ماد یا سازنده
All categories ||| همهٔ دسته‌ها
Most liked ||| محبوب‌ترین
Newest ||| جدیدترین
Mod menus ||| منوهای ماد
Script hooks ||| هوک‌های اسکریپت
Graphics ||| گرافیک
Fun ||| سرگرمی
Multiplayer ||| چندنفره
Launchers ||| لانچرها
Other ||| سایر
Choose a runner ||| رانر را انتخاب کنید
No eligible runners ||| رانر مناسبی پیدا نشد
Only reported working ||| فقط مادهایی که کاربران تأیید کرده‌اند
Creator’s page ↗ ||| صفحهٔ سازنده ↗
Compatibility ||| سازگاری
Positive reports / total reports ||| گزارش‌های مثبت / کل گزارش‌ها
No compatibility reports yet. ||| هنوز گزارشی دربارهٔ سازگاری نیست.
Reported working ||| طبق گزارش‌ها کار می‌کند
No reports for this runner. Check compatibility with the creator. ||| برای این رانر گزارشی نیست. سازگاری را از سازنده بپرسید.
Compatibility is uncertain. Check the creator’s instructions. ||| سازگاری قطعی نیست. راهنمای سازنده را بخوانید.
Choose a runner in the built-in installer. ||| در نصب‌کنندهٔ داخلی یک رانر انتخاب کنید.
Follow the creator’s setup instructions for this project. ||| راهنمای راه‌اندازی سازنده را دنبال کنید.
Install a supported runner, then refresh. ||| یک رانر پشتیبانی‌شده نصب و فهرست را تازه‌سازی کنید.
Choose a runner to review the install. ||| برای بررسی نصب یک رانر انتخاب کنید.
Open installer ||| باز کردن نصب‌کننده
Review install ||| بررسی نصب
View project ||| مشاهدهٔ پروژه
Review installation ||| بررسی نصب
Only install mods from creators you trust. Mods can run code when you start the runner. ||| فقط مادهای سازندگان مورد اعتماد را نصب کنید. مادها ممکن است هنگام شروع رانر کد اجرا کنند.
Files to add ||| فایل‌هایی که اضافه می‌شوند
Existing files will not be replaced. ||| فایل‌های موجود جایگزین نمی‌شوند.
VIctory runners share their mods folder. ||| رانرهای VIctory از یک پوشهٔ ماد مشترک استفاده می‌کنند.
No matching mods. Try a different search or filter. ||| مادی پیدا نشد. جستجو یا فیلتر را تغییر دهید.
See the creator’s page for details. ||| برای جزئیات به صفحهٔ سازنده بروید.
Loading Portwatch mods… ||| در حال بارگیری مادهای Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| گزارش‌های زنده در دسترس نیستند. فهرست منتشرشدهٔ Portwatch نمایش داده می‌شود.
Could not load the Portwatch catalog. ||| بارگیری فهرست Portwatch ممکن نبود.
Checking the latest release… ||| در حال بررسی آخرین نسخه…
Choose the release file for your runner. ||| فایل نسخهٔ مناسب رانر خود را انتخاب کنید.
Downloading and checking files… ||| در حال دانلود و بررسی فایل‌ها…
Installing… ||| در حال نصب…
Cancelled. ||| لغو شد.
The request timed out. Try again. ||| مهلت درخواست تمام شد. دوباره تلاش کنید.
No published release was found. Open the creator’s page. ||| نسخهٔ منتشرشده‌ای پیدا نشد. صفحهٔ سازنده را باز کنید.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| فایل پشتیبانی‌شده‌ای با SHA-256 پیدا نشد. صفحهٔ سازنده را باز کنید.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| این بسته به تنظیمات ویژه نیاز دارد. راهنمای نصب را در صفحهٔ سازنده ببینید.
The runner changed or is busy. Check the selection and try again. ||| رانر تغییر کرده یا مشغول است. انتخاب را بررسی و دوباره تلاش کنید.
This file already exists. No existing files will be replaced. ||| این فایل از قبل وجود دارد. فایل‌های موجود جایگزین نمی‌شوند.
Install VISE with the required plugins in this runner first. ||| ابتدا VISE و افزونه‌های لازم را در این رانر نصب کنید.
This package needs ViceHook in the runner’s mods folder. ||| این بسته در پوشهٔ مادهای رانر به ViceHook نیاز دارد.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| این فایل ASI به یک بارگذار مشخص نیاز دارد. راهنمای سازنده دربارهٔ VISE یا ViceHook را بخوانید.
The download does not match GitHub’s SHA-256. No files were installed. ||| مقدار SHA-256 با GitHub مطابقت ندارد. فایلی نصب نشد.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub تعداد درخواست‌ها را محدود کرده است. بعداً تلاش کنید یا به صفحهٔ سازنده بروید.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| این رانر پوشهٔ اختصاصی ماد ندارد. تنظیمات رانر یا راهنمای سازنده را بررسی کنید.
Wait for the current operation or game to finish. ||| تا پایان عملیات فعلی یا خروج از بازی صبر کنید.
""";
}
