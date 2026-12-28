// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Persian text. {0}, {1}: any text; {n0}: a number.
public static partial class Localizer
{
    private const string FaData = """
Actions ||| عملیات
Updates ||| به‌روزرسانی‌ها
Check for all updates ||| بررسی همهٔ به‌روزرسانی‌ها
Checks installed runners in this list ||| نسخه‌های نصب‌شده در این فهرست را بررسی می‌کند
No installed runners ||| نسخه‌ای نصب نشده است
Not checked ||| بررسی نشده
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
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| نسخه‌های به این قدیمی اشکال‌های زیادی دارند که تاکنون رفع شده‌اند. برای دریافت تازه‌ترین امکانات و تجربه‌ای روان‌تر به‌روزرسانی کنید.
Your launcher is very out of date ||| نسخه لانچر شما بسیار قدیمی است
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
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| یک رانر برای هر دو سازنده. بالای آن دکمه AMD | NVIDIA وجود دارد: کارت شما را پیدا می‌کند و نسخه مناسب را باز می‌کند.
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
Install failed:  ||| نصب ناموفق بود: 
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
Backups ||| پشتیبان‌ها
Selected save ||| ذخیره انتخاب‌شده
Search saves ||| جستجوی ذخیره‌ها
Pick a save from the list ||| یک ذخیره از فهرست انتخاب کنید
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
Mods Installer ||| نصب‌کنندهٔ ماد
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
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense ‏(USB یا بلوتوث). برای حرکت از کلیدهای جهت یا آنالوگ چپ، برای انتخاب از A/×، برای بازگشت از B/○، برای تغییر صفحه از LB/RB یا L1/R1 و برای اجرای سریع از Start/Options استفاده کنید. هنگام بازی پیمایش متوقف می‌شود.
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
Truekeys for Vodka ||| Truekeys برای Vodka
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
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install نسخهٔ zip را از git.gtahub.st/github/iceboerg00--larp-amd دانلود می‌کند، سپس configure.cmd را در لاگ زیر اجرا می‌کند. Play فایل series-s.cmd یا series-x.cmd را اجرا می‌کند.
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
Shared saves ||| ذخیره‌های مشترک
Share progress across runners and keep each runner’s original saves. ||| پیشرفت بازی را بین رانرها به اشتراک بگذارید و ذخیره‌های اصلی هر رانر را نگه دارید.
Sharing with {0} ||| مشترک با {0}
Shared progress is kept. Turn on to resume or change runners. ||| پیشرفت مشترک حفظ شده است. برای ادامه یا تغییر رانرها، اشتراک‌گذاری را روشن کنید.
Shared save folder ||| پوشهٔ ذخیره‌های مشترک
View saves ||| نمایش ذخیره‌ها
Choose runners ||| انتخاب رانرها
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| حداقل دو رانر برای یک بازی انتخاب کنید. همهٔ ذخیره‌های رانر آغازین کپی می‌شوند.
Use compatible save versions. The launcher does not merge or convert saves. ||| از نسخه‌های سازگار ذخیره‌ها استفاده کنید. لانچر ذخیره‌ها را ادغام یا تبدیل نمی‌کند.
Start here ||| شروع از اینجا
Turn on ||| روشن کردن
Resume shared saves ||| ادامه با ذخیره‌های مشترک
Choose at least two runners. Progress made while sharing was off stays separate. ||| حداقل دو رانر انتخاب کنید. پیشرفت بازی در زمان خاموش بودن اشتراک‌گذاری جدا می‌ماند.
Resume ||| ادامه
No readable saves ||| ذخیرهٔ قابل خواندنی وجود ندارد
Different game title. ||| بازی متفاوت است.
Start two runners for the same game and save in at least one of them. ||| دو رانر را برای یک بازی اجرا کنید و بازی را در حداقل یکی از آن‌ها ذخیره کنید.
Last saved by {0} ||| آخرین ذخیره با {0}
Unknown runner ||| رانر ناشناخته
Restore each runner’s original saves? Shared progress will stay in this folder. ||| ذخیره‌های اصلی هر رانر بازیابی شوند؟ پیشرفت مشترک در این پوشه باقی می‌ماند.
Could not read shared saves. Check the folder and refresh. ||| خواندن ذخیره‌های مشترک ممکن نیست. پوشه را بررسی و فهرست را تازه‌سازی کنید.
Finish the interrupted move or restore before playing. ||| پیش از بازی، جابه‌جایی یا بازیابی نیمه‌تمام را تکمیل کنید.
Turn off sharing to finish restoring the original saves. ||| برای تکمیل بازیابی ذخیره‌های اصلی، اشتراک‌گذاری را خاموش کنید.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| ویندوز نتوانست پوشهٔ ذخیره‌های {0} را عوض کند. زبانه‌های File Explorer و برنامه‌هایی را که از پوشه‌های ذخیره یا زیرپوشه‌های آن‌ها استفاده می‌کنند ببندید و دوباره تلاش کنید.
Close the game and wait for save or folder operations to finish first. ||| ابتدا بازی را ببندید و منتظر بمانید تا عملیات مربوط به ذخیره‌ها یا پوشه‌ها تمام شود.
The selected runner folder or its shared link changed. ||| پوشهٔ رانر انتخاب‌شده یا پیوند آن به ذخیره‌های مشترک تغییر کرده است.
A saved original already exists. ||| نسخه‌ای از ذخیره‌های اصلی از قبل وجود دارد.
Shared save backups ||| نسخه‌های پشتیبان ذخیره‌های مشترک
Move back to the default folder ||| بازگرداندن به پوشهٔ پیش‌فرض
Move shared saves to this folder? ||| ذخیره‌های مشترک به این پوشه منتقل شوند؟
Private saves and backup history will stay where they are. ||| ذخیره‌های شخصی و تاریخچهٔ پشتیبان‌ها در جای خود می‌مانند.
Restore the shared backup from {0}? ||| نسخهٔ پشتیبان مشترک مربوط به {0} بازیابی شود؟
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| پیشرفت مشترک برای همهٔ اجراکننده‌های عضو جایگزین می‌شود. راه‌انداز ابتدا یک نسخهٔ پشتیبان را بررسی می‌کند. ذخیره‌های شخصی تغییری نمی‌کنند.
Shared saves and the best independent save each get {0} backup slots. ||| ذخیره‌های مشترک و بهترین ذخیرهٔ مستقل هر کدام {0} جایگاه پشتیبان دارند.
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
# Save Backup: dialogs and status text
Vodka's data folder (not set) ||| پوشهٔ دادهٔ Vodka (تعیین نشده)
{0}: no saves folder found. ||| {0}: پوشهٔ saves پیدا نشد.
{0} has not changed since the last backup. ||| {0} از آخرین نسخهٔ پشتیبان تغییری نکرده است.
{0} is being written by the game. The next check tries again. ||| بازی در حال نوشتن در {0} است. بررسی بعدی دوباره تلاش می‌کند.
{0}: the saves folder is empty. ||| {0}: پوشهٔ saves خالی است.
Backed up {0}: {1}, {2}. ||| از {0} نسخهٔ پشتیبان گرفته شد: {1}، {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| از {0} نسخهٔ پشتیبان گرفته شد: {1}، {2}. قدیمی‌ترین نسخهٔ پشتیبان جا باز کرد.
Backed up {0}. ||| از {0} نسخهٔ پشتیبان گرفته شد.
Backed up {0}. The oldest backup made room. ||| از {0} نسخهٔ پشتیبان گرفته شد. قدیمی‌ترین نسخهٔ پشتیبان جا باز کرد.
{0} is already backed up ({1}). ||| از {0} قبلاً نسخهٔ پشتیبان گرفته شده است ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| هر {n0} جایگاه قفل است. برای باز کردن جا، قفل یک نسخهٔ پشتیبان را بردارید یا آن را حذف کنید.
No saves found yet. ||| هنوز ذخیره‌ای پیدا نشده است.
{0}: automatic backup failed: {1} ||| {0}: پشتیبان‌گیری خودکار ناموفق بود: {1}
A backup is running. Try again in a moment. ||| پشتیبان‌گیری در حال انجام است. کمی بعد دوباره امتحان کنید.
{0} (launcher started): {1} ||| {0} (شروع لانچر): {1}
{0} (game closed): {1} ||| {0} (بسته شدن بازی): {1}
{0} (turned on): {1} ||| {0} (روشن شد): {1}
{0} (every {n1} min): {2} ||| {0} (هر {n1} دقیقه): {2}
Automatic backup ||| پشتیبان‌گیری خودکار
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| در همهٔ اجراکننده‌ها بهترین ذخیره را پیدا می‌کند (بیشترین پیشرفت داستان یا جدیدترین؛ «بهترین ذخیره» را ببینید) و آن را در یکی از {n0} جایگاه پشتیبان نگه می‌دارد. هنگام شروع لانچر، هر چند دقیقه یک بار و پس از بسته شدن بازی اجرا می‌شود. از ذخیرهٔ بدون تغییر دو بار نسخهٔ پشتیبان گرفته نمی‌شود؛ وقتی جایگاه‌ها پر باشند، قدیمی‌ترین نسخهٔ پشتیبانِ قفل‌نشده جا باز می‌کند.
Automatic backup: ON ||| پشتیبان‌گیری خودکار: روشن
Automatic backup: OFF ||| پشتیبان‌گیری خودکار: خاموش
Most progress, then newest ||| بیشترین پیشرفت، سپس جدیدترین
Newest, then most progress ||| جدیدترین، سپس بیشترین پیشرفت
Only on start and after a game ||| فقط هنگام شروع و پس از بازی
Every {n0} minutes ||| هر {n0} دقیقه
Best save ||| بهترین ذخیره
No saves found yet. Start a runner and save the game once, or add a folder below. ||| هنوز ذخیره‌ای پیدا نشده است. یک اجراکننده را اجرا کنید و یک بار بازی را ذخیره کنید، یا در پایین پوشه‌ای اضافه کنید.
Best save now: {0} · {1} · {2} · saved {3} ||| بهترین ذخیرهٔ فعلی: {0} · {1} · {2} · ذخیره‌شده در {3}
Back up best save now ||| همین حالا از بهترین ذخیره پشتیبان بگیر
Backing up {0}... ||| در حال پشتیبان‌گیری از {0}...
Open backups folder ||| باز کردن پوشهٔ پشتیبان‌ها
Last check: {0} ||| آخرین بررسی: {0}
Add folder ||| افزودن پوشه
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| یک پوشهٔ saves که لانچر نمی‌شناسد اضافه کنید، مثلاً یک کپی روی درایو دیگر
Saves found ||| ذخیره‌های پیدا‌شده
No saves folder yet: {0}. ||| هنوز پوشهٔ saves ندارند: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| اجراکننده پوشهٔ saves خود (data\TITLE_ID\saves) را در اولین اجرا می‌سازد.
Added folder ||| پوشهٔ افزوده‌شده
Could not read: {0} ||| خوانده نشد: {0}
No saves folder found in {0} ||| پوشهٔ saves در {0} پیدا نشد
No save slots in this folder yet. ||| هنوز جایگاه ذخیره‌ای در این پوشه نیست.
Last: {0} · {n1} save slot ||| آخرین: {0} · {n1} جایگاه ذخیره
Last: {0} · {n1} save slots ||| آخرین: {0} · {n1} جایگاه‌های ذخیره
untitled ||| بی‌عنوان
Restore ||| بازگردانی
Unlock ||| باز کردن قفل
Lock ||| قفل کردن
Manual ||| دستی
Locked ||| قفل‌شده
Put this save back into a runner's saves folder ||| این ذخیره را به پوشهٔ saves یک اجراکننده برگردان
Locked: this backup is kept when the slots fill up. ||| قفل شد: این نسخهٔ پشتیبان هنگام پر شدن جایگاه‌ها نگه داشته می‌شود.
Unlocked: this backup can make room for newer ones. ||| قفل باز شد: این نسخهٔ پشتیبان می‌تواند برای نسخه‌های جدیدتر جا باز کند.
Let the rotation delete this backup when the slots are full ||| اجازه بده این نسخهٔ پشتیبان هنگام پر شدن جایگاه‌ها حذف شود
Keep this backup: the rotation never deletes a locked backup ||| این نسخهٔ پشتیبان را نگه دار: نسخه‌های قفل‌شده هرگز حذف نمی‌شوند
Empty slot ||| جایگاه خالی
Untitled save ||| ذخیرهٔ بی‌عنوان
Saved in game {0} · backed up {1} · {2} ||| ذخیره در بازی {0} · پشتیبان‌گیری {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| ذخیره در بازی {0} · پشتیبان‌گیری {1} · {2} · پیش از بازگردانی
backed up {0} · {1} ||| پشتیبان‌گیری {0} · {1}
backed up {0} · {1} · Before restore ||| پشتیبان‌گیری {0} · {1} · پیش از بازگردانی
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| در آن پوشه ذخیره‌ای پیدا نشد. یک پوشهٔ saves، پوشهٔ data که TITLE_ID\saves را دارد یا پوشهٔ اجراکننده‌ای که data را دارد انتخاب کنید.
Delete the backup "{0}" from {1}? This cannot be undone. ||| نسخهٔ پشتیبان «{0}» از {1} حذف شود؟ این کار برگشت‌پذیر نیست.
This backup is locked. ||| این نسخهٔ پشتیبان قفل است.
Deleting... ||| در حال حذف...
Deleted the backup from {0}. ||| نسخهٔ پشتیبان {0} حذف شد.
Close the game first. A save cannot be restored while a game is running. ||| ابتدا بازی را ببندید. تا وقتی بازی در حال اجراست، نمی‌توان ذخیره را بازگرداند.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| هنوز هیچ اجراکننده‌ای پوشهٔ saves ندارد. یک بار اجراکننده‌ای را اجرا کنید تا پوشهٔ saves آن (data\TITLE_ID\saves) ساخته شود.
Restore this save into {0}? ||| این ذخیره در {0} بازگردانده شود؟
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| ابتدا از ذخیرهٔ فعلی آنجا نسخهٔ پشتیبان گرفته می‌شود و سپس جایگزین می‌شود. پوشهٔ جایگزین‌شده هم تا بازگردانی یا نصب بعدی با نام saves.replaced نگه داشته می‌شود.
Restoring into {0}... ||| در حال بازگردانی در {0}...
Before restore ||| پیش از بازگردانی
Restored "{0}" into {1}. {2} ||| «{0}» در {1} بازگردانده شد. {2}
Restore "{0}" into: ||| بازگردانی «{0}» در:
{0}  (where it came from) ||| {0}  (محل اصلی آن)
# Steam: dialogs and status text
Add to Steam ||| افزودن به Steam
Steam was not found on this computer (no SteamPath in the registry). ||| Steam روی این رایانه پیدا نشد (SteamPath در رجیستری نیست).
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| ابتدا Steam را ببندید و دوباره امتحان کنید. Steam هنگام اجرا فایل میانبرهایش را بازنویسی می‌کند، پس تغییر از بین می‌رود.
Added "{0}" to {n1} Steam account(s). ||| «{0}» به {n1} حساب Steam اضافه شد.
Updated "{0}" in {n1} Steam account(s). ||| «{0}» در {n1} حساب Steam به‌روزرسانی شد.
No Steam account folder was found. ||| پوشهٔ حساب Steam پیدا نشد.
Start Steam again to see it in your library. ||| Steam را دوباره اجرا کنید تا آن را در کتابخانه‌تان ببینید.
# truekeys: dialogs and status text
Set the game first: its folder and game.exe. ||| ابتدا بازی را تعیین کنید: پوشه و game.exe آن.
Installed: version unknown. ||| نصب‌شده: نسخه نامشخص.
Installed: version unknown. Up to date. ||| نصب‌شده: نسخه نامشخص. به‌روز است.
Installed: {0}. Up to date. ||| نصب‌شده: {0}. به‌روز است.
Installed: version unknown. Newer version {0} is out: press Install. ||| نصب‌شده: نسخه نامشخص. نسخهٔ جدیدتر {0} منتشر شده است: «نصب» را بزنید.
Installed: {0}. Newer version {1} is out: press Install. ||| نصب‌شده: {0}. نسخهٔ جدیدتر {1} منتشر شده است: «نصب» را بزنید.
Not installed. ||| نصب نشده است.
Not installed. Latest version: {0}. ||| نصب نشده است. جدیدترین نسخه: {0}.
truekeys is not installed in the game folder yet. ||| truekeys هنوز در پوشهٔ بازی نصب نشده است.
Could not open truekeys.ini: {0} ||| باز کردن truekeys.ini ممکن نشد: {0}
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| truekeys از پوشهٔ بازی حذف شود؟ فایل truekeys.ini آن (کلیدهای تنظیم‌شدهٔ شما) هم حذف می‌شود. اگر می‌خواهید نگهش دارید، اول از آن کپی بگیرید.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| ابتدا بازی را تعیین کنید (پوشه و game.exe آن). truekeys در پوشهٔ بازی نصب می‌شود.
Close the game first, then install or remove truekeys. ||| ابتدا بازی را ببندید، سپس truekeys را نصب یا حذف کنید.
Done. ||| انجام شد.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| فایل bindings.ini مربوط به VODKA پیدا نشد، بنابراین حالت صفحه‌کلید VODKA خاموش نشد. یک بار VODKA را اجرا کنید و سپس truekeys را دوباره نصب کنید.
Could not change VODKA's bindings.ini: {0} ||| تغییر bindings.ini مربوط به VODKA ممکن نشد: {0}
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| این نسخهٔ truekeys فهرست SHA-256 ندارد، پس دریافت آن قابل بررسی نیست. با این حال نصب شود؟
truekeys-installer.exe did not start. ||| truekeys-installer.exe اجرا نشد.
# Vodka Game Settings: dialogs and status text
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| بازی هنوز فایل تنظیماتش را نساخته است. یک بار بازی را اجرا کنید (اجرای بازی)، سپس دوباره «تنظیمات بازی» را باز کنید.
Graphics (settings.ini) ||| گرافیک (settings.ini)
Changes are saved at once. The game reads most of them while it runs. ||| تغییرات بی‌درنگ ذخیره می‌شوند. بازی بیشتر آن‌ها را هنگام اجرا می‌خواند.
Window mode ||| حالت پنجره
Draw distance ||| فاصلهٔ دید
Crowd density ||| تراکم جمعیت
Traffic density ||| تراکم ترافیک
# Kerosene: dialogs and status text
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| هیچ اجراکننده‌ای با فایل اجرایی بازی پیدا نشد. ابتدا پوشهٔ اجراکننده را تعیین کنید (زیر دکمهٔ «بازی» آن).
Install Kerosene ||| نصب Kerosene
Which runner is Kerosene for? ||| Kerosene برای کدام اجراکننده است؟
Could not start the Kerosene script: {0} ||| اجرای اسکریپت Kerosene ممکن نشد: {0}
Kerosene log ||| گزارش Kerosene
Could not start the Kerosene script. ||| اجرای اسکریپت Kerosene ممکن نشد.
Finished. ||| تمام شد.
Downloading the newest Kerosene... ||| در حال دریافت جدیدترین Kerosene...
Could not download Kerosene: {0} ||| دریافت Kerosene ممکن نشد: {0}
Running the Kerosene installer... ||| در حال اجرای نصب‌کنندهٔ Kerosene...
Kerosene is not installed for any runner. ||| Kerosene برای هیچ اجراکننده‌ای نصب نشده است.
Delete Kerosene ||| حذف Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| Kerosene از {n0} پوشهٔ ماد حذف شود؟
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| Kerosene.asi، ViceHook.dll و لودر larp ‏(xinput1_4.dll) حذف می‌شوند.
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| پوشهٔ Kerosene (تنظیمات، نشانک‌ها، لباس‌ها) نگه داشته می‌شود.
Removing Kerosene... ||| در حال حذف Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| {n0} فایل حذف شد. پوشهٔ Kerosene (تنظیمات، نشانک‌ها، لباس‌ها) نگه داشته شد.
Could not remove: ||| حذف نشد:
Close the game and try again. ||| بازی را ببندید و دوباره امتحان کنید.
Removed. ||| حذف شد.
Some files could not be removed. ||| برخی فایل‌ها حذف نشدند.
Running the Kerosene updater... ||| در حال اجرای به‌روزرسان Kerosene...
# Menyoo DX12: dialogs and status text
Which runner is Menyoo for? ||| Menyoo برای کدام اجراکننده است؟
Install Menyoo DX12 ||| نصب Menyoo DX12
No runner with its game exe was found. Install the runner first, then try again. ||| هیچ اجراکننده‌ای با فایل اجرایی بازی پیدا نشد. ابتدا اجراکننده را نصب کنید و دوباره امتحان کنید.
1   Trainer (solo mod menu) ||| 1   ترینر (منوی ماد تک‌نفره)
2   Online Co-Op (shared world) ||| 2   بازی گروهی آنلاین (دنیای مشترک)
3   Both (Trainer + Online Co-Op) ||| 3   هر دو (ترینر + بازی گروهی آنلاین)
Install mode ||| حالت نصب
Could not start the Menyoo installer: {0} ||| اجرای نصب‌کنندهٔ Menyoo ممکن نشد: {0}
Menyoo DX12 log ||| گزارش Menyoo DX12
Could not start the installer. ||| اجرای نصب‌کننده ممکن نشد.
Downloading the newest Menyoo DX12... ||| در حال دریافت جدیدترین Menyoo DX12...
Could not download Menyoo DX12: {0} ||| دریافت Menyoo DX12 ممکن نشد: {0}
Running the Menyoo installer... ||| در حال اجرای نصب‌کنندهٔ Menyoo...
Update Menyoo DX12 ||| به‌روزرسانی Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 برای هیچ اجراکننده‌ای نصب نشده است. ابتدا از «نصب» استفاده کنید.
Running the Menyoo updater... ||| در حال اجرای به‌روزرسان Menyoo...
Delete Menyoo DX12 ||| حذف Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 برای هیچ اجراکننده‌ای نصب نشده است.
Remove Menyoo DX12 from {0}? ||| Menyoo DX12 از {0} حذف شود؟
Running the Menyoo uninstaller... ||| در حال اجرای حذف‌کنندهٔ Menyoo...
Preparing the Menyoo package... ||| در حال آماده‌سازی بستهٔ Menyoo...
Opening the Co-Op firewall rule... ||| در حال باز کردن قانون فایروال برای بازی گروهی...
# Custom Radio with Vise Mod: dialogs and status text
Could not read the Custom Radio with Vise Mod release page: {0} ||| خواندن صفحهٔ نسخهٔ Custom Radio with Vise Mod ممکن نشد: {0}
Could not open the music folder: {0} ||| باز کردن پوشهٔ موسیقی ممکن نشد: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| Custom Radio with Vise Mod از اینها حذف شود: {0}؟ موسیقی و تنظیمات شما نگه داشته می‌شوند. VISE نصب‌شده می‌ماند. ابتدا بازی را ببندید.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| دریافت نصب‌کنندهٔ Custom Radio with Vise Mod برای حذف آن ممکن نشد: {0}
Remove Custom Radio with Vise Mod ||| حذف Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| در حال اجرای حذف‌کنندهٔ Custom Radio with Vise Mod...
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| هیچ اجراکنندهٔ larp یا Vodka با فایل اجرایی بازی پیدا نشد. ابتدا پوشهٔ اجراکننده را تعیین کنید (زیر دکمهٔ «بازی» آن).
Install into the plugins folder of: ||| نصب در پوشهٔ plugins این موارد:
Could not read the Custom Radio with Vise Mod releases: {0} ||| خواندن نسخه‌های Custom Radio with Vise Mod ممکن نشد: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| هیچ نسخه‌ای از Custom Radio with Vise Mod با {0} پیدا نشد.
Install an older Custom Radio with Vise Mod ||| نصب نسخهٔ قدیمی‌تر Custom Radio with Vise Mod
Choose a Custom Radio with Vise Mod version to download: ||| نسخه‌ای از Custom Radio with Vise Mod را برای دریافت انتخاب کنید:
Could not download Custom Radio with Vise Mod: {0} ||| دریافت Custom Radio with Vise Mod ممکن نشد: {0}
Running the Custom Radio with Vise Mod installer... ||| در حال اجرای نصب‌کنندهٔ Custom Radio with Vise Mod...
Could not start the Custom Radio with Vise Mod installer: {0} ||| اجرای نصب‌کنندهٔ Custom Radio with Vise Mod ممکن نشد: {0}
Custom Radio with Vise Mod log ||| گزارش Custom Radio with Vise Mod
# MiniXS: dialogs and status text
Not installed. Click Install. ||| نصب نشده است. روی «نصب» کلیک کنید.
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| نصب‌شده: {0}. ابتدا Direct3D Agility SDK را از Runtime دریافت کنید؛ تا آن موقع «بازی» غیرفعال می‌ماند.
Installed: {0}. Set the Game Executable in Settings. ||| نصب‌شده: {0}. فایل اجرایی بازی را در تنظیمات تعیین کنید.
unknown ||| نامشخص
No stable release was found. ||| هیچ نسخهٔ پایداری پیدا نشد.
No version was picked. ||| هیچ نسخه‌ای انتخاب نشد.
Select MiniXS version ||| انتخاب نسخهٔ MiniXS
Up to date: {0} is the newest stable release. ||| به‌روز است: {0} جدیدترین نسخهٔ پایدار است.
Up to date: {0} is the newest release, pre-releases included. ||| به‌روز است: {0} جدیدترین نسخه است، با احتساب پیش‌نسخه‌ها.
New stable release: {0} -> {1}. Use Install to update. ||| نسخهٔ پایدار جدید: {0} -> {1}. برای به‌روزرسانی از «نصب» استفاده کنید.
New release: {0} -> {1}. Use Install to update. ||| نسخهٔ جدید: {0} -> {1}. برای به‌روزرسانی از «نصب» استفاده کنید.
Wait until MiniXS has finished. ||| صبر کنید تا کار MiniXS تمام شود.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| پوشه‌ای برای MiniXS انتخاب کنید (یک پوشهٔ minixs داخل آن ساخته می‌شود)
The minixs folder in that location is not empty. Pick another folder. ||| پوشهٔ minixs در آن مکان خالی نیست. پوشهٔ دیگری انتخاب کنید.
Could not move the MiniXS folder: {0} ||| جابه‌جایی پوشهٔ MiniXS ممکن نشد: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| سورس Vodka دریافت نشده است. ابتدا در منوی منبع نصب Vodka گزینهٔ «نصب نسخهٔ پایدار» را انتخاب کنید.
Download all ||| دریافت همه
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| پروفایل درایور NVIDIA با نام «Larp (shader heap)» را می‌سازد. یک بار آن را از یک کنسول با دسترسی مدیر اجرا کنید.
NV-Profile did not start: {0} ||| NV-Profile اجرا نشد: {0}
MiniXS runtime ||| Runtime برای MiniXS
# SumoNoir Achievements: dialogs and status text
Could not read the SumoNoir Achievements release page: {0} ||| خواندن صفحهٔ نسخهٔ SumoNoir Achievements ممکن نشد: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| Achievements.dll از اینها حذف شود: {0}؟ به مادهای دیگر دست زده نمی‌شود. پیشرفت و تنظیمات شما نگه داشته می‌شوند.
Install Achievements.dll into: ||| نصب Achievements.dll در:
Could not read the SumoNoir Achievements releases: {0} ||| خواندن نسخه‌های SumoNoir Achievements ممکن نشد: {0}
No SumoNoir Achievements release with an Achievements.dll was found. ||| هیچ نسخه‌ای از SumoNoir Achievements با Achievements.dll پیدا نشد.
Install an older SumoNoir Achievements ||| نصب نسخهٔ قدیمی‌تر SumoNoir Achievements
Choose a SumoNoir Achievements version to download: ||| نسخه‌ای از SumoNoir Achievements را برای دریافت انتخاب کنید:
Could not install SumoNoir Achievements: {0} ||| نصب SumoNoir Achievements ممکن نشد: {0}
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
# Save Backup, Steam, Install Release and the new mods
Save Backup ||| پشتیبان‌گیری از ذخیره‌ها
New Mods ||| مادهای جدید
Resolution and the game's graphics settings. ||| وضوح تصویر و تنظیمات گرافیکی بازی.
Install Release ▾ ||| نصب نسخهٔ منتشرشده ▾
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| یک بیلد آماده را از نسخه‌های منتشرشدهٔ مخزن در GitHub دریافت کنید. چیزی ساخته نمی‌شود.
Install latest release ||| نصب جدیدترین نسخه
The newest release with a Windows zip or exe. ||| جدیدترین نسخه‌ای که فایل zip یا exe ویندوز دارد.
Choose a release ||| انتخاب نسخهٔ منتشرشده
Pick any release, pre-releases included. ||| هر نسخه‌ای را انتخاب کنید، از جمله پیش‌نسخه‌ها.
Download the runtime files MiniXS uses, into its folder. ||| فایل‌های Runtime موردنیاز MiniXS را در پوشهٔ آن دریافت کنید.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Direct3D Agility SDK وجود ندارد. برای فعال شدن «بازی»، آن را از Runtime دریافت کنید.
Downloads the newest stable MiniXS.exe. ||| جدیدترین نسخهٔ پایدار MiniXS.exe را دریافت می‌کند.
More runners will be added in the future. ||| اجراکننده‌های بیشتری در آینده اضافه می‌شوند.
Vodka - Nvidia Only ||| Vodka - فقط Nvidia
Only for Nvidia ||| فقط برای Nvidia
Experimental: Native PC renderer ||| آزمایشی: رندرر بومی PC
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| به Vodka Continued 1.1.2 یا جدیدتر نیاز دارد. HDR، Ray Reconstruction، FSR، XeSS و مادها هنوز با آن کار نمی‌کنند و روی بعضی کارت‌ها از کار می‌افتد. پیش از اجرا از ذخیره‌ها پشتیبان گرفته می‌شود.
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| کنترل با صفحه‌کلید و ماوس برای Vodka، از طریق نصب‌کنندهٔ خود نسخه. «نصب» جدیدترین نسخه را دریافت و بررسی می‌کند.
Remove truekeys from Vodka ||| حذف truekeys از Vodka
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| منوی ترینر و بازی گروهی آنلاین (Co-Op) برای اجراکننده‌های DirectX 12. «نصب» می‌پرسد برای کدام اجراکننده است.
Allow Co-Op ||| اجازهٔ بازی گروهی (Co-Op)
Custom Radio with Vise Mod ||| Vise Mod + رادیوی سفارشی
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| ایستگاه خودتان را به چرخهٔ رادیو اضافه می‌کند: موسیقی محلی، YouTube، Plex یا Spotify. «نصب» نصب‌کنندهٔ سازنده را برای هر اجراکنندهٔ انتخاب‌شده اجرا می‌کند (اگر VISE نصب نباشد، آن هم نصب می‌شود). «حذف» موسیقی، تنظیمات و VISE شما را نگه می‌دارد.
Music folder ||| پوشهٔ موسیقی
Downloads the newest release and runs its installer. ||| جدیدترین نسخه را دریافت می‌کند و نصب‌کننده‌اش را اجرا می‌کند.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| اعلان باز شدن دستاوردها، فهرست پیشرفت و چک‌لیست 100%. فایل Achievements.dll را در اجراکننده‌هایی که انتخاب می‌کنید نصب می‌کند: Vodka، Community CNF-Larp، Larp-AMD و MiniXS. در بازی F11 را بزنید تا فهرست را ببینید.
Downloads the newest Achievements.dll. ||| جدیدترین Achievements.dll را دریافت می‌کند.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| ماد گیم‌پلی برای VIctory، darner و اجراکننده‌های larp. «نصب» می‌پرسد برای کدام اجراکننده است.
Find my game ||| پیدا کردن بازی من
Show game name in Steam: OFF ||| نمایش نام بازی در Steam: خاموش
Show game name in Steam: ON ||| نمایش نام بازی در Steam: روشن
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam این نام را برای میانبر Americas Launcher نشان می‌دهد. پس از تغییر آن، دوباره «افزودن اجراکننده به Steam» را بزنید.
Game name shown in Steam ||| نام بازی در Steam
Add your runner to steam ||| افزودن اجراکننده به Steam
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| یک میانبر به Steam اضافه می‌کند که لانچر را باز می‌کند. هنگام افزودن، Steam باید بسته باشد.
Drop a runner folder to use it ||| یک پوشهٔ اجراکننده را اینجا رها کنید تا از آن استفاده شود
Nothing is copied, moved or downloaded. ||| هیچ چیزی کپی، جابه‌جا یا دریافت نمی‌شود.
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
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| ایستگاه شخصی خودتان را به چرخ رادیو اضافه می‌کند: موسیقی محلی، YouTube، Plex یا Spotify. نصب، نصب‌کنندهٔ نویسنده را برای هر runner انتخاب‌شده اجرا می‌کند (در صورت نبودن VISE، آن هم نصب می‌شود). حذف، موسیقی و تنظیمات شما را نگه می‌دارد. اگر هیچ mod دیگری از VISE استفاده نکند، VISE هم حذف می‌شود.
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
original ||| اصلی
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Choose the folder that has {0} ||| پوشه‌ای را که {0} در آن است انتخاب کنید
Choose the parent folder of Vodka's data, cache or mods folder. ||| پوشهٔ والد داده، کش یا پوشهٔ mods مربوط به Vodka را انتخاب کنید.
Continue? ||| ادامه می‌دهید؟
Contributions ||| مشارکت‌ها
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start تمام شد. خروجی‌های ذخیره، داده‌ها، mod ها و پوشه‌های سفارشی شما نگه داشته شدند.
Could not download Kerosene:  ||| Kerosene دانلود نشد: 
Could not download Menyoo DX12:  ||| Menyoo DX12 دانلود نشد: 
Could not download Custom Radio with Vise Mod:  ||| Custom Radio with Vise Mod دانلود نشد: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| نصب‌کنندهٔ Custom Radio with Vise Mod برای حذف آن دریافت نشد: 
Could not install SumoNoir Achievements:  ||| SumoNoir Achievements نصب نشد: 
Could not move the MiniXS folder:  ||| پوشهٔ MiniXS جابه‌جا نشد: 
Could not move the Vodka folder:  ||| پوشهٔ Vodka جابه‌جا نشد: 
Could not open the music folder:  ||| پوشهٔ موسیقی باز نشد: 
Could not open truekeys.ini:  ||| truekeys.ini باز نشد: 
Could not read the SumoNoir Achievements release page:  ||| صفحهٔ ریلیز SumoNoir Achievements خوانده نشد: 
Could not read the SumoNoir Achievements releases:  ||| ریلیزهای SumoNoir Achievements خوانده نشدند: 
Could not read the Custom Radio with Vise Mod release page:  ||| صفحهٔ ریلیز Custom Radio with Vise Mod خوانده نشد: 
Could not read the Custom Radio with Vise Mod releases:  ||| ریلیزهای Custom Radio with Vise Mod خوانده نشدند: 
Could not start the Kerosene script:  ||| اسکریپت Kerosene شروع نشد: 
Could not start the Menyoo installer:  ||| نصب‌کنندهٔ Menyoo شروع نشد: 
Could not start the Custom Radio with Vise Mod installer:  ||| نصب‌کنندهٔ Custom Radio with Vise Mod شروع نشد: 
Delete Achievements.dll from:  ||| Achievements.dll را از این مسیر حذف کنید: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| فایل‌های runtime مورد استفادهٔ Vodka را دانلود کنید. «دانلود همه» هر فایل را کنار vodka.exe قرار می‌دهد.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| mod ها برای Darner فعال شوند؟ Darner در دفعهٔ بعدی اجرا، هر DLL موجود در پوشهٔ mods خود را بارگذاری می‌کند.
Installs on this PC ||| روی این کامپیوتر نصب شده
Larp build (not recognised) ||| Build لارپ (شناسایی نشد)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| جابه‌جایی پوشهٔ Vodka
No Custom Radio with Vise Mod release with  ||| هیچ ریلیز Custom Radio with Vise Mod با 
No default builds or caches to remove. Custom folders are kept. ||| هیچ build یا کش پیش‌فرضی برای حذف وجود ندارد. پوشه‌های سفارشی حفظ می‌شوند.
No releases with a Windows zip or exe were found. ||| هیچ ریلیزی با فایل zip یا exe ویندوز پیدا نشد.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| هیچ runnerی در این پوشه پیدا نشد. پوشه‌ای را که فایل .exe runner را دارد رها کنید.
Nothing found. Drag the runner's folder onto the launcher instead. ||| چیزی پیدا نشد. به‌جای آن، پوشهٔ runner را روی لانچر بکشید.
Pick a place outside the Vodka folder. ||| یک مکان بیرون از پوشهٔ Vodka انتخاب کنید.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| حالت پرتابل به یک پوشهٔ قابل‌نوشتن نیاز دارد. لانچر را به پوشه‌ای منتقل کنید که بتوانید در آن بنویسید.
Restore this save into  ||| بازیابی این ذخیره در 
Search finished. ||| جستجو تمام شد.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| چند runner از این پوشه استفاده می‌کنند. پیش از حذف، پوشهٔ نمایش‌داده‌شده زیر دکمهٔ Play هر runner را بررسی کنید.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| مشکلی پیش آمد. لانچر باز می‌ماند؛ اگر رفتار غیرمنتظره داشت، آن را دوباره راه‌اندازی کنید. جزئیات در crash.log هم ثبت شده است.
That folder is gone. ||| آن پوشه دیگر وجود ندارد.
The Vodka folder was moved to:  ||| پوشهٔ Vodka به این مسیر منتقل شد: 
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| بازی در بیش از یک پوشه است. پوشه‌ای را که می‌خواهید با آن بازی کنید انتخاب کنید؛ می‌توانید آن را در تنظیمات تغییر دهید.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| بازی پیدا نشد. پوشهٔ بازی و فایل اجرایی بازی (Game Executable) را خودتان انتخاب کنید.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| لانچر این build را نمی‌شناسد. صفحه‌ای را انتخاب کنید که باید آن را اجرا کند. نصب یا به‌روزرسانی در آن صفحه فایل‌هایش را جایگزین می‌کند و لانچر پیش از آن می‌پرسد.
The save folder is gone. Start Vodka once, then press Refresh. ||| پوشهٔ ذخیره وجود ندارد. یک بار Vodka را اجرا کنید، سپس Refresh را فشار دهید.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| پوشهٔ ذخیره وجود ندارد. یک بار یک runner مبتنی بر Victory را اجرا کنید، سپس Refresh را فشار دهید.
The save folder is gone. Start the runner once, then press Refresh. ||| پوشهٔ ذخیره وجود ندارد. یک بار runner را اجرا کنید، سپس Refresh را فشار دهید.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| راه‌اندازی کامل نشد: configure تمام نشد. گزارش را بررسی کنید، سپس این نسخهٔ CNF را در Quick Play دوباره انتخاب کنید تا configure دوباره اجرا شود.
This replaces the runner files in a folder you chose yourself: ||| این کار فایل‌های runner را در پوشه‌ای که خودتان انتخاب کرده‌اید جایگزین می‌کند:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| این برنامهٔ زیر را با nvprofile اجرا می‌کند. پروفایل درایور NVIDIA را برای vodka.exe و هر برنامهٔ دیگری که آن را به اشتراک می‌گذارد تغییر می‌دهد. این تنظیم پس از حذف Vodka باقی می‌ماند.
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| این victory.exe مشخص نمی‌کند متعلق به کدام runner است. runnerای را که باید از آن استفاده کند انتخاب کنید.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| برای افزودن پوشهٔ CNF که خودتان دانلود کرده‌اید، روی «انتخاب پوشه» زیر دکمهٔ Play کلیک کنید، یا پوشه را روی لانچر رها کنید.
Use this folder for {0}? ||| از این پوشه برای {0} استفاده شود؟
VISE was not removed, because its installer could not be downloaded:  ||| VISE حذف نشد، چون نصب‌کنندهٔ آن دانلود نشد: 
VIctory build (not recognised) ||| Build VIctory (شناسایی نشد)
Vodka now uses  ||| Vodka اکنون از این استفاده می‌کند 
Wait for the current operation or game to finish before changing a Custom Runner. ||| پیش از تغییر Custom Runner، صبر کنید تا عملیات یا بازی فعلی تمام شود.
Wait for the current operation or game to finish before changing the folder. ||| پیش از تغییر پوشه، صبر کنید تا عملیات یا بازی فعلی تمام شود.
Wait for the current operation or game to finish before deleting files. ||| پیش از حذف فایل‌ها، صبر کنید تا عملیات یا بازی فعلی تمام شود.
Wait for the current operation or game to finish before resetting storage. ||| پیش از بازنشانی فضای ذخیره‌سازی، صبر کنید تا عملیات یا بازی فعلی تمام شود.
Which CNF version should Quick Play use? ||| Quick Play باید از کدام نسخهٔ CNF استفاده کند؟
Which copy of the game? ||| کدام نسخهٔ بازی؟
Which runner is this? ||| این runner کدام است؟
You can change it in Settings. ||| می‌توانید آن را در تنظیمات تغییر دهید.
You have ||| شما دارید
Your game was found and selected: ||| بازی شما پیدا و انتخاب شد:
is ready to install ||| آماده نصب است
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} در این پوشه نیست. پوشه‌ای را که فایل .exe آن را دارد انتخاب کنید.
Select your language ||| زبان خود را انتخاب کنید
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| به Americas Launcher خوش آمدید. این لانچر به‌طور خودکار لایه‌های سازگاری Xbox Series X|S (GDK) را راه‌اندازی، به‌روزرسانی، ساخت و اجرا می‌کند. این پروژه تنها برای بازی‌هایی در نظر گرفته شده که قانونی مالک آن‌ها هستید و روی رایانه شخصی خودتان از حالت فشرده خارج شده‌اند. Americas Launcher بازی، کلید یا فایل‌های SDK کنسول را شامل نمی‌شود، دانلود نمی‌کند و توزیع نمی‌کند.
Lets Start: ||| شروع کنیم:
Select Game folder and exe: ||| پوشه بازی و فایل exe را انتخاب کنید:
We recommend selecting the game folder and exe. ||| توصیه می‌کنیم پوشه بازی و فایل exe را انتخاب کنید.
Back up saves ||| پشتیبان‌گیری از ذخیره‌ها
Keyboard controls ||| کلیدهای صفحه‌کلید
Runner folder ||| پوشه رانر
Saves folder ||| پوشه ذخیره‌ها
Stop game ||| توقف بازی
Use the rest of the launcher ||| استفاده از بقیه لانچر
Game running ||| بازی در حال اجراست
Live log ||| گزارش زنده
While you play ||| هنگام بازی
Type here to answer a question from the runner, then press Enter. ||| برای پاسخ به پرسش رانر اینجا بنویسید و Enter را بزنید.
Stopping… ||| در حال توقف…
Return to game screen ||| بازگشت به صفحه بازی
The game is not waiting for any input. ||| بازی منتظر هیچ ورودی‌ای نیست.
Total play time ||| کل زمان بازی
That folder does not exist yet. ||| آن پوشه هنوز وجود ندارد.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| نکته: داخل بازی، برای منوی خود بازی F1 را بزنید. تنظیماتی که اینجا تغییر می‌دهید از اجرای بعدی بازی اعمال می‌شوند.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| فایل exe بازی باید مستقیماً داخل پوشه بازی باشد. اگر نیست، ابتدا فایل exe بازی را داخل پوشه بازی منتقل کنید.
Let's begin ||| شروع کنیم
Welcome to ||| خوش آمدید به
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| برای اجرای بازی با رانر خود، بازی را بزنید. اگر رانر را رد کرده‌اید، ابتدا اینجا شروع راه‌اندازی را بزنید.
Install, update and start the other runners. ||| رانرهای دیگر را نصب، به‌روزرسانی و اجرا کنید.
Add mods to your runners and open their mod folders. ||| به رانرهای خود ماد اضافه کنید و پوشه‌های مادشان را باز کنید.
Change the game folder, the exe, the language and more. ||| پوشه بازی، فایل exe، زبان و موارد دیگر را تغییر دهید.
You can choose them on the first page of this setup. ||| می‌توانید آن‌ها را در صفحه اول همین راه‌اندازی انتخاب کنید.
Set folder and exe ||| پوشه و exe
How to use ||| نحوه استفاده
empty ||| خالی
Back ||| بازگشت
Skip ||| رد کردن
Finish ||| پایان
Welcome ||| خوش آمدید
to ||| به
Setup your Runner ||| راه‌اندازی runner شما
Xbox console ||| کنسول Xbox
Resolution ||| وضوح تصویر
Installing ||| در حال نصب
Install Done ||| نصب انجام شد
Building ||| در حال ساخت
Build Done ||| ساخت انجام شد
The install did not finish. Check the log. ||| نصب تمام نشد. گزارش را بررسی کنید.
The build did not finish. Check the log. ||| ساخت تمام نشد. گزارش را بررسی کنید.
Building can take 5 to 10 minutes. Please wait. ||| ساخت ممکن است ۵ تا ۱۰ دقیقه طول بکشد. لطفاً صبر کنید.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS آخرین نسخه پایدار را نصب می‌کند. نیازی به ساخت نیست.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| برای راه‌اندازی runner خود یکی از runnerهای زیر را انتخاب کنید، یا برای نصب runnerهای دیگر روی runnerهای دیگر کلیک کنید.
Other runners ||| runnerهای دیگر
Some files in this runner's source were changed on this PC, and the update changes them too: ||| برخی فایل‌های سورس این رانر روی این رایانه تغییر کرده‌اند و به‌روزرسانی هم آن‌ها را تغییر می‌دهد:
Replace them with the new version? A copy of your files is saved first. ||| با نسخه جدید جایگزین شوند؟ ابتدا یک کپی از فایل‌های شما ذخیره می‌شود.
Uninstall ||| حذف نصب
Uninstall this recomp from your device. ||| این recomp را از دستگاه خود حذف کنید.
Uninstall Darner from your device. ||| Darner را از دستگاه خود حذف کنید.
Uninstall this CNF runner from your device. ||| این اجراکننده CNF را از دستگاه خود حذف کنید.
Delete FoxHound's installed files? ||| فایل‌های نصب‌شده FoxHound حذف شوند؟
The launcher did not download this copy, so it does not delete it. ||| لانچر این نسخه را دانلود نکرده است، بنابراین آن را حذف نمی‌کند.
Stop the running game before starting another one. ||| پیش از اجرای بازی دیگر، بازی در حال اجرا را متوقف کنید.
This game was already running, so its live log and input are not available here. ||| این بازی از قبل در حال اجرا بود، بنابراین گزارش زنده و ورودی آن اینجا در دسترس نیست.
Could not stop the game. Close it from the game itself or Task Manager. ||| توقف بازی ممکن نشد. آن را از خود بازی یا Task Manager ببندید.
Back up your progress, install saves and open the save folders. ||| از پیشرفت خود پشتیبان بگیرید، سیوها را نصب کنید و پوشه‌های سیو را باز کنید.
Trainers, menus and add-ons for your runners. ||| ترینرها، منوها و افزونه‌ها برای اجراکننده‌های شما.
Trainer ||| ترینر
About ||| درباره
Trainer and co-op menu ||| ترینر و منوی همکاری
Radio ||| رادیو
Gameplay ||| گیم‌پلی
The version you have, and when the launcher looks for a new one. ||| نسخه‌ای که دارید و زمانی که لانچر دنبال نسخه جدید می‌گردد.
Where your copy of the game is. Every runner reads it from here. ||| محل نسخه بازی شما. همه اجراکننده‌ها آن را از اینجا می‌خوانند.
Your own runners, their addresses and their launch options. ||| اجراکننده‌های خودتان، نشانی‌ها و گزینه‌های اجرای آن‌ها.
What the launcher keeps on this PC, and how to free space. ||| چیزهایی که لانچر روی این رایانه نگه می‌دارد و راه آزاد کردن فضا.
Add the launcher to your Steam library. ||| لانچر را به کتابخانه Steam خود اضافه کنید.
Language, size and how the launcher behaves. ||| زبان، اندازه و رفتار لانچر.
Now playing ||| در حال بازی
Back to launcher ||| بازگشت به لانچر
This session ||| این نشست
Started ||| شروع
Last save backup ||| آخرین پشتیبان سیو
Shortcuts ||| میان‌برها
Session details ||| جزئیات نشست
Play time by runner ||| زمان بازی به تفکیک اجراکننده
Open game screen ||| باز کردن صفحه بازی
Play is locked until this game is closed. ||| تا بسته شدن این بازی، دکمه بازی قفل است.
Version ||| نسخه
None yet ||| هنوز نیست
Backup history ||| تاریخچه پشتیبان‌ها
No backups yet ||| هنوز پشتیبانی نیست
The first one appears here after a runner has saved the game. ||| اولین مورد پس از ذخیره بازی توسط یک اجراکننده اینجا ظاهر می‌شود.
Best save now ||| بهترین سیو فعلی
Copy path ||| کپی مسیر
Copied ||| کپی شد
Installed: release {0} ||| نصب‌شده: انتشار {0}
Keeps your best save in {0} backup slots. ||| بهترین سیو شما را در {0} جایگاه پشتیبان نگه می‌دارد.
{0} of {1} ||| {0} از {1}
Check ||| بررسی
Back up ||| پشتیبان‌گیری
Modmee Character Editor ||| ویرایشگر شخصیت Modmee
Character editor ||| ویرایشگر شخصیت
Downloads the newest release. ||| جدیدترین نسخه را دانلود می‌کند.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| فقط با مود VISE کار می‌کند. اگر VISE نصب نباشد کار نخواهد کرد.
Edit your character in the game. Install asks which runner it is for. ||| شخصیت خود را در بازی ویرایش کنید. هنگام نصب، اجراکننده پرسیده می‌شود.
Latest release: {0} ||| آخرین انتشار: {0}
Could not read latest version. ||| خواندن آخرین نسخه ممکن نشد.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| آب‌وهوای متنوع‌تر
When this mod runs, Vodka's own Weather fix setting is turned off. ||| وقتی این مود اجرا می‌شود، تنظیم Weather fix خود Vodka خاموش می‌شود.
Weather Settings ||| تنظیمات آب‌وهوا
Opens VarIableWeather.ini in the mods folder. ||| فایل VarIableWeather.ini را در پوشه مودها باز می‌کند.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| آب‌وهوا در دوره‌ها می‌آید: ابتدا آب‌وهوای خود بازی، سپس آب‌وهوای ناپایدار با ابر، باران، رعد و توفان. نصب می‌پرسد برای کدام runner است. تنظیمات آب‌وهوا فایل VarIableWeather.ini را ویرایش می‌کند (طول دوره‌ها، تنوع، طوفان‌های گردبادی).
Host server ||| میزبانی سرور
Opens the hosting guide. ||| راهنمای میزبانی را باز می‌کند.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| پوسته
Dark ||| تیره
Light ||| روشن (حالت روز)
System ||| هماهنگ با سیستم
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| به‌طور پیش‌فرض خاموش است. روشنش کنید تا یک پوشهٔ ذخیره بین runnerهای همان بازی مشترک شود. هر runner تنظیمات خودش را نگه می‌دارد.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| هنوز هیچ اجراکننده پشتیبانی‌شده‌ای نصب نیست (Vodka، Vodka-RDNA، Larpcity، Larp More Better یا VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| نصب‌شده در {0}: {1}. نسخه {2} منتشر شده: نصب را بزنید.
Installed in {0}: {1}. Up to date. ||| نصب‌شده در {0}: {1}. به‌روز است.
Installed in {0}: {1}. ||| نصب‌شده در {0}: {1}.
Installed in {0}. ||| نصب‌شده در {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} با فهرست SHA-256 نسخه مطابقت ندارد. از دانلود استفاده نشد.
Add Exit Game to which runner? ||| Exit Game به کدام اجراکننده اضافه شود؟
Close the game first, then install Exit Game. ||| اول بازی را ببندید، سپس Exit Game را نصب کنید.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| این نسخه Exit Game فهرست SHA-256 ندارد، پس دانلود آن قابل بررسی نیست. با این حال نصب شود؟
Close the game first, then remove Exit Game. ||| اول بازی را ببندید، سپس Exit Game را حذف کنید.
No Exit Game release with larp_exit_game.dll was found. ||| هیچ نسخه‌ای از Exit Game با larp_exit_game.dll پیدا نشد.
Quit to desktop from the pause menu ||| خروج به دسکتاپ از منوی توقف
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| Exit Game را زیر توقف > بازی نشان می‌دهد و کاری می‌کند که بازی را مثل دکمه بستن پنجره تمام کند، تا بدون Alt+F4 و با دسته به دسکتاپ برگردید.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 در گزینه‌های اجرای اجراکننده، منو را به بازی می‌سپارد. ساخته‌شده از سورس بازبینی‌شده در Geofferey/larp-exit-game؛ بسته‌بندی‌شده به‌صورت ماد توسط SavageCore، از PR شماره 2857 در Vodka.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| سازگار با: Vodka، Vodka-RDNA، Larpcity (Community)، Larp More Better، VIctory - Bogdy. ماد کد خود بازی را در حافظه تغییر می‌دهد، پس اجراکننده مهم نیست. نصب می‌پرسد کدام آن را بگیرد و larp_exit_game.dll را در پوشه mods آن کپی می‌کند. فقط نسخه 1.0.2.1 بازی: در هر نسخه دیگری ماد چیزی را تغییر نمی‌دهد.
Remove Exit Game ||| حذف Exit Game
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| Exit Game {0} در {1} نصب شد. در اجرای بعدی زیر توقف > بازی نمایش داده می‌شود.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| Exit Game حذف شود؟ DLL آن از هر اجراکننده‌ای که آن را دارد پاک می‌شود.
Any runner ||| هر اجراکننده‌ای
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| میان‌بر
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| یک میان‌بر روی دسکتاپ یا در منوی استارت بسازید که بازی را با این اجراکننده اجرا کند.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| یک میان‌بر روی دسکتاپ یا در منوی استارت بسازید که بازی را با این نسخه CNF و این کنسول اجرا کند.
Create shortcut ||| ساخت میان‌بر
Could not determine the launcher executable path. ||| مسیر فایل اجرایی لانچر مشخص نشد.
Desktop ||| دسکتاپ
Start menu ||| منوی استارت
Keep the launcher minimized ||| لانچر کوچک بماند
Start the launcher in the tray ||| اجرای لانچر در ناحیه اعلان‌ها
Close the launcher once the game has started ||| بستن لانچر پس از شروع بازی
Close the launcher when the game exits ||| بستن لانچر هنگام خروج از بازی
Create ||| ساخت
Choose the Desktop, the Start menu or both. ||| دسکتاپ، منوی استارت یا هر دو را انتخاب کنید.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| بازی را با این اجراکننده اجرا می‌کند، درست مثل زدن اجرا یا بازی در اینجا. قرار دادن در:
While the game runs: ||| هنگام اجرای بازی:
Shortcut created: ||| میان‌بر ساخته شد:
Could not create: ||| ساخته نشد:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| لانچر را به کتابخانه Steam خود اضافه کنید، یا اجراکننده‌ای که بازی را مستقیم اجرا می‌کند.
Play in Steam starts ||| دکمه بازی در Steam اجرا می‌کند
What Play in Steam starts ||| آنچه دکمه بازی در Steam اجرا می‌کند
Americas Launcher only ||| فقط Americas Launcher
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| لانچر پنهان اجرا می‌شود، با یک آیکون کنار ساعت. برای باز کردن آن روی آیکون کلیک کنید.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| لانچر به‌محض اجرای بازی بسته می‌شود. در این حالت Steam نمی‌تواند خودش بازی را دنبال کند.
Steam then sees the game end, so playtime and the Playing status are right. ||| در این حالت Steam پایان بازی را می‌بیند و زمان بازی و وضعیت «در حال بازی» درست است.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| برای مورد انتخاب‌شده در بالا یک میان‌بر به Steam اضافه می‌کند. هنگام افزودن، Steam باید بسته باشد.
The game's splash image was not found, so Steam shows its own library art. ||| تصویر آغازین بازی پیدا نشد، بنابراین Steam تصاویر کتابخانه خودش را نشان می‌دهد.
The library art could not be written for every account (see the log). ||| تصاویر کتابخانه برای همه حساب‌ها نوشته نشد (گزارش را ببینید).
Added "{0}" to {n0} Steam account(s). ||| «{0}» به {n0} حساب Steam اضافه شد.
Updated "{0}" in {n0} Steam account(s). ||| «{0}» در {n0} حساب Steam به‌روز شد.
Show Americas Launcher ||| نمایش Americas Launcher
Exit ||| خروج
{0} could not be updated. Check the messages in the launcher. ||| {0} به‌روز نشد. پیام‌های لانچر را بررسی کنید.
Could not select {0}. Open its card in the launcher and try again. ||| {0} انتخاب نشد. کارت آن را در لانچر باز کنید و دوباره امتحان کنید.
Start the launcher in the tray: ON ||| اجرای لانچر در ناحیه اعلان‌ها: روشن
Start the launcher in the tray: OFF ||| اجرای لانچر در ناحیه اعلان‌ها: خاموش
Close the launcher once the game has started: ON ||| بستن لانچر پس از شروع بازی: روشن
Close the launcher once the game has started: OFF ||| بستن لانچر پس از شروع بازی: خاموش
Close the launcher when the game exits: ON ||| بستن لانچر هنگام خروج از بازی: روشن
Close the launcher when the game exits: OFF ||| بستن لانچر هنگام خروج از بازی: خاموش
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better نصب نیست. اول آن را در صفحهٔ Larp Based نصب کنید.
Put the runner's name in the shortcut's name ||| نام اجراکننده در نام میان‌بر بیاید
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| خاموش: میان‌بر فقط نام بازی را دارد. میان‌بر اجراکننده دیگر در این حالت همان نام را می‌گیرد و جای آن را می‌گیرد.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| یک میان‌بر روی دسکتاپ یا در منوی استارت بسازید که Larp More Better را با این کنسول اجرا کند.
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| سه جای خالی برای رانرهای شما. آدرس مخزن GitHub را بدون .git در انتها وارد کنید. مثال: https://github.com/Marvisak/VIctory
Data is fetched live from ||| داده‌ها به‌صورت زنده از این منبع دریافت می‌شود
A new release is available ({0} -> {1}). Click Install to update. ||| نسخه جدیدی موجود است ({0} -> {1}). برای به‌روزرسانی روی نصب کلیک کنید.
by ReTerryDavis ||| توسط ReTerryDavis
by TrustNo1-Coder ||| توسط TrustNo1-Coder
by recklessfish ||| توسط recklessfish
by readmet3xt-lab ||| توسط readmet3xt-lab
A folder named {0} already exists in {1}. Pick another place. ||| پوشه‌ای به نام {0} از قبل در {1} وجود دارد. مکان دیگری انتخاب کنید.
Could not rename the folder to CNF-Larp: {0} ||| تغییر نام پوشه به CNF-Larp انجام نشد: {0}
Failed to delete the {0} cache: {1} ||| حذف کش {0} انجام نشد: {1}
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| پوشه‌ای به نام CNF-Larp از قبل در {0} وجود دارد. ابتدا آن را تغییر نام دهید یا جابه‌جا کنید.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| CNF-Larp به {0} کپی شد و CNF اکنون از آن پوشه استفاده می‌کند. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| {0} حذف شود؟ کل پوشه آن، از جمله هر چیزی که در آن ذخیره شده، حذف خواهد شد.
•  Adding OptiScaler will be available from the mod list. ||| •  افزودن OptiScaler از فهرست مودها در دسترس خواهد بود.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  راه‌اندازی ساده‌تر: راهنمای شروع کار اضافه می‌شود تا کاربران جدید سریع‌تر شروع کنند.
•  Quick Play will be more useful and better looking. ||| •  Quick Play کاربردی‌تر و زیباتر خواهد شد.
•  The Mods section will be improved and its mod list expanded. ||| •  بخش مودها بهبود می‌یابد و فهرست مودهای آن گسترش پیدا می‌کند.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  رانرهای Vodka، Larp-dilih و Gimzzy اضافه خواهند شد.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  زبان جدیدی در لانچر می‌خواهید؟ درخواست زبان خود را از طریق لینک سوال‌ها و درخواست‌ها در پایین سمت چپ ارسال کنید.
Delete winmm.dll from: {0}? Other mods are not touched. ||| winmm.dll از {0} حذف شود؟ سایر مودها تغییر نمی‌کنند.
Output ||| خروجی
Mouse ||| ماوس
Camera ||| دوربین
Vehicle ||| وسیله نقلیه
Controller ||| کنترلر
Bindings ||| کلیدها
Other controls ||| سایر کنترل‌ها
HUD and stats ||| HUD و آمار
On-screen indicators ||| نشانگرهای روی صفحه
Performance panels ||| پنل‌های عملکرد
Small panel ||| پنل کوچک
Memory budgets ||| سهمیه حافظه
Pipeline cache ||| کش پایپ‌لاین
Upscaling ||| افزایش وضوح
Detail ||| جزئیات
Frames ||| فریم‌ها
Compatibility mods ||| مودهای سازگاری
Latency ||| تأخیر
Shadows ||| سایه‌ها
Textures ||| بافت‌ها
Water and volumetrics ||| آب و حجمی‌ها
Untested: read by the title, their effect here is not known ||| تست نشده: از روی عنوان خوانده شده، اثر آن‌ها اینجا مشخص نیست
Movement and interaction ||| حرکت و تعامل
Combat ||| نبرد
Driving ||| رانندگی
Aircraft ||| هواپیما
Camera and puzzles ||| دوربین و پازل‌ها
D-pad and menus ||| D-pad و منوها
Folder: {0} ||| پوشه: {0}
Folder not found ||| پوشه پیدا نشد
Build: {0} ||| نسخه بیلد: {0}
xbs_logo_480.png was not found in the Game Folder. ||| xbs_logo_480.png در پوشه بازی پیدا نشد.
The game reads these changes at its next start. Title settings: {0} ||| بازی این تغییرات را در اجرای بعدی می‌خواند. تنظیمات عنوان: {0}
Windows HDR is off or unavailable on {0}. ||| HDR ویندوز روی {0} خاموش یا در دسترس نیست.
{0} does not support HDR in its current configuration. ||| {0} در پیکربندی فعلی از HDR پشتیبانی نمی‌کند.
Windows display information is unavailable. Manual HDR settings are available. ||| اطلاعات نمایشگر ویندوز در دسترس نیست. تنظیمات دستی HDR در دسترس است.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| نصب، نسخه nvidia-FULL یا amd-FULL را از git.gtahub.st/gamingwithhomie69/larpcity دانلود می‌کند و سپس configure.cmd را در لاگ زیر اجرا می‌کند. Play فایل series-s.cmd یا series-x.cmd را اجرا می‌کند.
Small ||| کوچک
Classic PC (default) ||| PC کلاسیک (پیش‌فرض)
Modern PC ||| PC مدرن
Custom ||| سفارشی
Menu style ||| سبک منو
Appearance of the F10 menu. ||| ظاهر منوی F10.
Menu background transparency (%) ||| شفافیت پس‌زمینه منو (%)
Amount of the game visible behind the new menu. ||| میزان نمایش بازی پشت منوی جدید.
Menu text size ||| اندازه متن منو
Text and button size in the new menu. ||| اندازه متن و دکمه در منوی جدید.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| کنسول پیش‌فرض رانر. دکمه‌های Play Series S و Play Series X لانچر، کنسول مربوطه را انتخاب می‌کنند.
Window mode at startup. ||| حالت پنجره هنگام شروع.
Stretch to the window ||| کشیدن به اندازه پنجره
Stretch the picture to fill the window. ||| تصویر را برای پر کردن پنجره بکشید.
Input mode ||| حالت ورودی
Automatic, mouse and keyboard, or gamepad. ||| خودکار، ماوس و کیبورد، یا گیم‌پد.
Button icons ||| آیکون دکمه‌ها
Choose which button icons the game displays. ||| انتخاب آیکون‌های دکمه‌ای که بازی نمایش می‌دهد.
DualSense adaptive triggers ||| تریگرهای تطبیقی DualSense
Enable adaptive trigger effects on DualSense controllers. ||| فعال‌سازی افکت‌های تریگر تطبیقی روی کنترلرهای DualSense.
DualSense trigger intensity ||| شدت تریگر DualSense
Force applied by DualSense adaptive triggers. ||| نیروی اعمال‌شده توسط تریگرهای تطبیقی DualSense.
DualSense light bar ||| نوار نور DualSense
Follow the game or use a fixed lightbar color. ||| دنبال کردن بازی یا استفاده از رنگ ثابت نوار نور.
DualSense USB haptics ||| هپتیک USB برای DualSense
Send haptic audio to the USB controller. ||| ارسال صوت هپتیک به کنترلر USB.
DualSense haptics gain ||| بهره هپتیک DualSense
Gain applied to the controller haptics. ||| بهره اعمال‌شده روی هپتیک کنترلر.
Frame generation pacing ||| ریتم تولید فریم
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| انتخاب ریتم LarpCity یا Streamline برای تولید فریم NVIDIA.
Enable the installed multi-frame generation unlocker. ||| فعال‌سازی آنلاک‌کننده تولید چندفریمی نصب‌شده.
Start-up advice ||| توصیه هنگام راه‌اندازی
Check memory speed and shader heap at startup. ||| بررسی سرعت حافظه و shader heap هنگام راه‌اندازی.
Performance panel at start (F9) ||| پنل عملکرد هنگام شروع (F9)
Start with no panel, a small panel, or the medium panel. ||| شروع بدون پنل، با پنل کوچک یا پنل متوسط.
Panels size ||| اندازه پنل‌ها
Size of the performance panel. ||| اندازه پنل عملکرد.
Panel corner ||| گوشه پنل
Position of the performance panel. ||| موقعیت پنل عملکرد.
Panel background ||| پس‌زمینه پنل
Opacity of the panel background. ||| شفافیت پس‌زمینه پنل.
Panel colour ||| رنگ پنل
Color of the panel background. ||| رنگ پس‌زمینه پنل.
Frame time and 1% low ||| زمان فریم و ۱٪ پایین
Show frame time and 1% low in the small performance panel. ||| نمایش زمان فریم و ۱٪ پایین در پنل کوچک عملکرد.
Start the game once to generate its title settings. ||| بازی را یک بار اجرا کنید تا تنظیمات عنوان آن ساخته شود.
Could not read settings: {0} ||| خواندن تنظیمات انجام نشد: {0}
Turn on Windows HDR first. Applies at the next launch. ||| ابتدا HDR ویندوز را روشن کنید. در اجرای بعدی اعمال می‌شود.
Enable HDR10 ||| فعال‌سازی HDR10
Game monitor ||| نمایشگر بازی
Move the game window to this display after launch and use its HDR brightness values. ||| پس از اجرا، پنجره بازی را به این نمایشگر منتقل کنید و مقادیر روشنایی HDR آن را استفاده کنید.
Peak luminance (nits) ||| روشنایی اوج (nits)
HUD paper white (nits) ||| سفیدی کاغذی HUD (nits)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| ویندوز این مقدار را خودکار پر می‌کند. برای بازنویسی، مقداری از {0} تا {1} ذخیره کنید.
Use the current display value ||| استفاده از مقدار فعلی نمایشگر
Could not save the monitor name: {0} ||| ذخیره نام نمایشگر انجام نشد: {0}
{0} · Windows HDR on ||| {0} · HDR ویندوز روشن
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · HDR ویندوز روشن · اوج ویندوز {1} nits
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · HDR ویندوز روشن · اوج ویندوز {1} nits · سفیدی SDR {2} nits
{0} · Windows HDR on · Windows peak unavailable ||| {0} · HDR ویندوز روشن · اوج ویندوز در دسترس نیست
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · HDR ویندوز روشن · اوج ویندوز در دسترس نیست · سفیدی SDR {1} nits
Enter a whole number from {0} to {1}. ||| یک عدد صحیح از {0} تا {1} وارد کنید.
Active streaming budget: {0} MB (package) ||| سهمیه استریم فعال: {0} MB (بسته)
Active streaming budget: {0} MB (F10) ||| سهمیه استریم فعال: {0} MB (F10)
Active streaming budget: console default ||| سهمیه استریم فعال: پیش‌فرض کنسول
The Series S and X scripts take their frame-rate cap from options.ini. ||| اسکریپت‌های Series S و Series X سقف نرخ فریم را از options.ini می‌گیرند.
Package streaming budget (MB) ||| سهمیه استریم بسته (MB)
Default uses the F10 streaming budget. ||| پیش‌فرض از سهمیه استریم F10 استفاده می‌کند.
Used when the package budget is default. Choose default to clear the F10 override. ||| وقتی سهمیه بسته پیش‌فرض باشد استفاده می‌شود. برای پاک کردن بازنویسی F10، پیش‌فرض را انتخاب کنید.
The F10 streaming budget changed. Reopen settings. ||| سهمیه استریم F10 تغییر کرد. تنظیمات را دوباره باز کنید.
The installed launch.ps1 sets LARP_{0} to {1}. ||| launch.ps1 نصب‌شده، LARP_{0} را روی {1} تنظیم می‌کند.
GPU memory budget (MiB) ||| سهمیه حافظه GPU (MiB)
1 to 1048576. Leave blank for the system budget. ||| از 1 تا 1048576. برای سهمیه سیستم خالی بگذارید.
Saved. ||| ذخیره شد.
The saved game monitor ||| نمایشگر ذخیره‌شده بازی
{0} (runner default) ||| {0} (پیش‌فرض رانر)
{0} is unavailable. Using {1} until it reconnects. ||| {0} در دسترس نیست. تا اتصال مجدد از {1} استفاده می‌شود.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| LarpCity v1.3.0 وقتی HDR ویندوز روی خروجی اول ({0}) خاموش است به SDR برمی‌گردد.
Larp (shader heap) ||| Larp (shader heap)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| اعمال، larp.exe را به «{0}» اختصاص می‌دهد و heap را برای همه برنامه‌هایی که از آن پروفایل استفاده می‌کنند تغییر می‌دهد.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| پروفایل NVIDIA «{0}». تغییرات روی همه برنامه‌هایی که از این پروفایل استفاده می‌کنند اعمال می‌شود.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| اعمال هر دو «{0}» و «{1}» را به‌روز می‌کند. تغییرات روی همه برنامه‌هایی که از هر یک از این پروفایل‌ها استفاده می‌کنند اعمال می‌شود.
Move forward / Gas ||| حرکت به جلو / گاز
Move backward / Brake ||| حرکت به عقب / ترمز
Move left / Steer left ||| حرکت به چپ / فرمان به چپ
Move right / Steer right ||| حرکت به راست / فرمان به راست
Jump / Confirm (A) ||| پرش / تأیید (A)
Melee (X) ||| ضربه نزدیک (X)
Crouch / Back (B) ||| خم شدن / بازگشت (B)
Enter / Hijack (Y) ||| ورود / ربودن (Y)
Interact (D-pad Right) ||| تعامل (D-pad Right)
Weapon wheel (LB) ||| چرخ سلاح (LB)
Cover / Next inventory (RB) ||| پوشش / موجودی بعدی (RB)
Sprint / Horn (LS) ||| دویدن / بوق (LS)
Look behind (RS) ||| نگاه به عقب (RS)
Focus / Special (LS+RS) ||| تمرکز / ویژه (LS+RS)
Pause / Menu (Start) ||| مکث / منو (Start)
Camera / View (Back) ||| دوربین / نما (Back)
D-pad Up (Phone) ||| D-pad Up (گوشی)
Shoot fallback (RT) ||| شلیک جایگزین (RT)
Aim fallback (LT) ||| نشانه‌گیری جایگزین (LT)
Driving handbrake (A) ||| ترمز دستی رانندگی (A)
Mouse -> Right stick ||| ماوس -> استیک راست
Walk (hold) ||| راه رفتن (نگه دارید)
Horn (in vehicle) ||| بوق (داخل وسیله نقلیه)
Radio / vehicle menu (in vehicle) ||| رادیو / منوی وسیله نقلیه (داخل وسیله نقلیه)
Headlights (in vehicle) ||| چراغ جلو (داخل وسیله نقلیه)
Puzzle drag: left stick (hold) ||| کشیدن پازل: استیک چپ (نگه دارید)
Puzzle drag: right stick (R icon) ||| کشیدن پازل: استیک راست (آیکون R)
Aircraft: throttle up / climb ||| هواپیما: افزایش گاز / صعود
Aircraft: throttle down / descend ||| هواپیما: کاهش گاز / فرود
Aircraft: yaw left (X) ||| هواپیما: یاو به چپ (X)
Aircraft: yaw right (B) ||| هواپیما: یاو به راست (B)
Aircraft: pitch forward (nose down) ||| هواپیما: پیچ به جلو (دماغه پایین)
Aircraft: pitch back (nose up) ||| هواپیما: پیچ به عقب (دماغه بالا)
Aircraft: roll left ||| هواپیما: رول به چپ
Aircraft: roll right ||| هواپیما: رول به راست
Aircraft: fire (RB) ||| هواپیما: شلیک (RB)
Aircraft: landing gear (L3) ||| هواپیما: چرخ‌های فرود (L3)
Additional melee key (X) ||| کلید ضربه نزدیک اضافی (X)
Confirm (A) ||| تأیید (A)
Cancel (B) ||| لغو (B)
Pause (Start) ||| مکث (Start)
Map (Start) ||| نقشه (Start)
Unknown controls profile. ||| پروفایل کنترل ناشناخته.
This action accepts one key or mouse button. ||| این عمل فقط یک کلید یا یک دکمه ماوس می‌پذیرد.
Bindings changed on disk. Reopen the settings and try again. ||| کلیدها روی دیسک تغییر کرده‌اند. تنظیمات را دوباره باز کنید و دوباره امتحان کنید.
Enter a recognized key, record a key or mouse button, or enter none. ||| یک کلید شناخته‌شده وارد کنید، کلید یا دکمه ماوس را ضبط کنید، یا «none» را وارد کنید.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| پروفایل درایور NVIDIA را برای larp.exe تغییر می‌دهد. هنگام اعمال تغییر، ویندوز دسترسی مدیر می‌خواهد.
Reading NVIDIA driver profile... ||| در حال خواندن پروفایل درایور NVIDIA...
Current: {0} MiB ||| فعلی: {0} MiB
Current: driver default (512 MiB) ||| فعلی: پیش‌فرض درایور (512 MiB)
Could not start LarpCity. ||| اجرای LarpCity انجام نشد.
Choose the folder for FoxHound ||| پوشه FoxHound را انتخاب کنید
Choose the folder with your game files and victory.exe ||| پوشه‌ای را که فایل‌های بازی و victory.exe در آن است انتخاب کنید
Choose the new folder ||| پوشه جدید را انتخاب کنید
{0} already exists in that folder. Remove it or pick another folder. ||| {0} از قبل در آن پوشه وجود دارد. آن را حذف کنید یا پوشه دیگری انتخاب کنید.
Choose the new folder for FoxHound ||| پوشه جدید FoxHound را انتخاب کنید
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| برای ذخیره کنترل‌ها اینجا، LarpCity را ببندید، یا آن‌ها را از منوی F10 بازی تغییر دهید.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| نسخه نصب‌شده LarpCity تغییر کرده است. پیش از ذخیره کلیدها تنظیمات را دوباره باز کنید.
Controls profile ||| پروفایل کنترل
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| PC کلاسیک و PC مدرن پیش‌تنظیم‌ها را اعمال می‌کنند. ذخیره یک کلید تغییریافته به حالت سفارشی می‌رود و سایر کلیدها حفظ می‌شوند.
Enable mouse and keyboard ||| فعال‌سازی ماوس و کیبورد
Mouse sensitivity ||| حساسیت ماوس
Invert mouse Y axis ||| معکوس کردن محور Y ماوس
Invert mouse wheel ||| معکوس کردن چرخ ماوس
Auto-center the camera when driving ||| تنظیم خودکار مرکز دوربین هنگام رانندگی
Keyboard driving ||| رانندگی با کیبورد
Walking speed ||| سرعت راه رفتن
Left-click melee ||| ضربه نزدیک با کلیک چپ
Aim-down-sights sensitivity ||| حساسیت نشانه‌گیری
Stick drag range ||| محدوده کشیدن استیک
Mouse flight controls ||| کنترل پرواز با ماوس
The control changed on disk. Reopen settings. ||| این کنترل روی دیسک تغییر کرده است. تنظیمات را دوباره باز کنید.
Used when Input mode is Auto. ||| وقتی حالت ورودی خودکار باشد استفاده می‌شود.
Enter {0} from {1} to {2}. ||| {0} را از {1} تا {2} وارد کنید.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| هر کلید یا دکمه ماوس فهرست‌شده این عمل را فعال می‌کند. گزینه‌های جایگزین را با کاما جدا کنید.
controls.ini ({0}). {1} Enter none to clear. ||| "controls.ini ({0}). {1} برای پاک کردن، none را وارد کنید."
Replace ||| جایگزین
Record ||| ضبط
Record a new binding. ||| ضبط یک کلید جدید.
Add key ||| افزودن کلید
Keep the current bindings and record another. ||| کلیدهای فعلی را نگه دارید و کلید دیگری ضبط کنید.
Revert edit ||| بازگردانی ویرایش
Restore this binding’s last saved keys. ||| آخرین کلیدهای ذخیره‌شده این کلید را بازیابی کنید.
Unsaved binding discarded. ||| کلید ذخیره‌نشده حذف شد.
Press a key or mouse button. Esc cancels. ||| یک کلید یا دکمه ماوس را فشار دهید. Esc لغو می‌کند.
Press input… ||| ورودی را فشار دهید…
HDR10 output ||| خروجی HDR10
•  Vodka (Inside of Launch page) ||| •  Vodka (داخل صفحه Launch)
•  Larpcity in Larp-CNF ||| •  Larpcity در Larp-CNF
•  Original CNF in Larp-CNF ||| •  Original CNF در Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD در Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  رابط کاربری کاملاً تغییر می‌کند و به یک رابط مدرن‌تر منتقل می‌شود.
•  Larp-dilih and Gimzzy runners will be added. ||| •  رانرهای Larp-dilih و Gimzzy اضافه خواهند شد.
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌صورت خودکار پیدا شد: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. شناسه عنوان روی هر کامپیوتر متفاوت است، بنابراین لانچر آن را برای شما پیدا می‌کند. این پوشه را اینجا نمی‌توان تغییر داد.
Show Runners Name: OFF ||| نمایش نام رانرها: خاموش
xbs_splash.png was not found in the Game Folder. ||| xbs_splash.png در پوشه بازی پیدا نشد.
Larpcity in Larp-CNF ||| Larpcity در Larp-CNF
Original CNF in Larp-CNF ||| Original CNF در Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD در Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| رابط کاربری کاملاً تغییر می‌کند و به یک رابط مدرن‌تر منتقل می‌شود.
Română ||| Română
Install Experimental ||| نصب نسخه آزمایشی
The latest commit of the development branch. May be unstable. ||| آخرین کامیت شاخه توسعه. ممکن است ناپایدار باشد.
Failed to delete Darner cache: ||| حذف کش Darner انجام نشد:
Failed to delete pipeline cache: ||| حذف کش خط لوله انجام نشد:
Re-Save brings back the saves from before Install for: ||| Re-Save ذخیره‌های قبل از نصب را برای این بازیابی می‌کند:
This deletes darner.exe and the whole folder ||| این کار darner.exe و کل پوشه را حذف می‌کند
This deletes victory.exe and the whole folder ||| این کار victory.exe و کل پوشه را حذف می‌کند
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| نصب‌شده: نسخه {0} ({1}). به نسخه جدیدتر به‌روز کنید یا نسخه دیگری انتخاب کنید.
Continue ||| ادامه
Which runner is Modmee Character Editor for? ||| Modmee Character Editor برای کدام رانر است؟
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| ممکن است برای همه رانرها کار نکند. روی Vodka، Larpcity و Original Larp کار می‌کند.
Fetching latest release... ||| در حال دریافت آخرین نسخه...
No zip asset found in latest release. ||| فایل zip در آخرین نسخه پیدا نشد.
Fetching releases... ||| در حال دریافت نسخه‌ها...
No releases found. ||| نسخه‌ای پیدا نشد.
Installing... ||| در حال نصب...
Ultimate Edition and Vice City Pack added in your game. ||| Ultimate Edition و Vice City Pack به بازی شما اضافه شد.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| شناسه‌های فروشگاه Ultimate Edition و Vice City Pack را به گزینه‌های اجرای Vodka (LARP_OWNED) اضافه می‌کند.
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| وقتی VarIable Weather Everywhere برای Vodka نصب است (صفحه Mods) خاموش می‌شود.
Skip intro ||| رد کردن مقدمه
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| تصویر بازی پس از راه‌اندازی Quick Play اینجا نمایش داده می‌شود.
Runner default ||| پیش‌فرض رانر
F10 streaming budget (MB) ||| سهمیه استریم F10 (MB)
ready ||| آماده
Downloading... ||| در حال دانلود...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| یک نسخه انتخاب کنید. کامیت آن دانلود و ساخته می‌شود. پیش‌انتشارها هم شامل می‌شوند.
Install Source ▾ ||| منبع نصب ▾
Update Source ▾ ||| منبع به‌روزرسانی ▾
Gimzzy - Based from Larp ||| Gimzzy - بر پایه Larp
Resolution the game starts with ||| وضوحی که بازی با آن شروع می‌شود
Truekeys-Only for ||| فقط برای Truekeys
Update Release ▾ ||| به‌روزرسانی نسخه ▾
(pre-release) ||| (پیش‌انتشار)
New release available ||| نسخه جدید موجود است
Move folder… ||| انتقال پوشه…
Move… ||| انتقال…
Open saves folder ||| باز کردن پوشه ذخیره‌ها
Use the launcher's own folder ||| استفاده از پوشه خود لانچر
Open saves and mods folder ||| باز کردن پوشه ذخیره‌ها و مودها
Use another saves folder… ||| استفاده از پوشه ذخیره دیگر…
Move saves, cache and mods… ||| انتقال ذخیره‌ها، کش و مودها…
Reset saves folder ||| بازنشانی پوشه ذخیره‌ها
Using your copy ||| در حال استفاده از نسخه شما
Your copy is no longer there ||| نسخه شما دیگر آنجا نیست
Installed in ||| نصب‌شده در
Source downloaded, not built ||| منبع دانلود شد، ساخته نشد
Already have it? ||| از قبل دارید؟
Use the copy on your PC instead of downloading it again. ||| به‌جای دانلود دوباره، از نسخه موجود روی PC خود استفاده کنید.
Find it for me ||| برای من پیدا کن
Open ||| باز کردن
Manage ||| مدیریت
Use a different copy… ||| استفاده از نسخه دیگر…
Search this PC… ||| جستجو در این PC…
Stop using this copy ||| توقف استفاده از این نسخه
Searching your drives… ||| در حال جستجوی درایوهای شما…
In use ||| در حال استفاده
Use this ||| استفاده از این
Searching ||| در حال جستجو
Best ||| بهترین
Take this folder off the list. Nothing is deleted. ||| این پوشه را از فهرست حذف کنید. چیزی پاک نمی‌شود.
Choose a saves folder, a runner's data folder, or the runner folder ||| یک پوشه ذخیره، پوشه داده رانر یا پوشه خود رانر را انتخاب کنید
Open release page ||| باز کردن صفحه نسخه
Available ||| موجود
All ||| همه
Security ||| امنیت
Improved ||| بهبود‌یافته
Changed ||| تغییریافته
Refactored ||| بازسازی‌شده
Fixed ||| رفع‌شده
Removed ||| حذف‌شده
This page is outside the launcher and opens in your web browser: ||| این صفحه خارج از لانچر است و در مرورگر وب شما باز می‌شود:
Open it? ||| باز شود؟
Open in browser ||| باز کردن در مرورگر
Unverified download ||| دانلود تأیید‌نشده
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| این فایل .exe یک برنامه 32 بیتی است، نه خود بازی. در تنظیمات، game_scarlett_master.exe را داخل پوشه بازی انتخاب کنید.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| Game Exe لانچر یا یک رانر است، نه خود بازی. در تنظیمات، فایل .exe خود بازی (معمولاً game_scarlett_master.exe) را انتخاب کنید.
The runner does not recognise this game file ||| رانر این فایل بازی را نمی‌شناسد
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| در تنظیمات، Game Exe را روی game_scarlett_master.exe از نسخه بازی خودتان تنظیم کنید. فایل exe وصله‌شده یا مودشده، نسخه متفاوت بازی یا exe خود لانچر کار نمی‌کنند. اگر فایل درست است، منبع رانر را به‌روز کنید و دوباره بسازید.
The game ran on the wrong graphics card or out of video memory ||| بازی روی کارت گرافیک اشتباه یا با کمبود حافظه تصویری اجرا شد
Replacement shaders are missing ||| شیدرهای جایگزین موجود نیستند
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| فایل‌های رانر ناقص است. آن را دوباره نصب یا بیلد کنید و پوشه shader-replace را کنار exe آن نگه دارید.
This graphics card or driver is not supported ||| این کارت گرافیک یا درایور پشتیبانی نمی‌شود
The Direct3D runtime is too old ||| runtime مربوط به Direct3D خیلی قدیمی است
The graphics driver reset (device removed) ||| درایور گرافیک بازنشانی شد (دستگاه حذف شد)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: shader heap درایور را افزایش دهید (Vodka: Runtime، سپس پروفایل NVIDIA؛ LarpCity: Game Settings، Shader Heap). روی کارت‌های 12 گیگابایت یا کمتر از Series S استفاده کنید، درایور گرافیک را به‌روز کنید و اورکلاک و آندروولت‌ها را حذف کنید.
The AMD graphics driver crashed ||| درایور گرافیک AMD کرش کرد
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| درایور AMD و رانر را به‌روز کنید، سپس کش شیدر رانر را حذف کنید (Settings، Storage) و دوباره شروع کنید.
The game crashed (access violation) ||| بازی کرش کرد (access violation)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| رانر را به‌روز کنید، مودها را خاموش کنید، اورکلاک CPU و گرافیک را حذف کنید و Series S را امتحان کنید. اگر دوباره رخ داد، فایل crashes.log رانر را به پروژه رانر بفرستید.
This processor is missing an instruction the runner uses ||| این پردازنده دستوری را که رانر استفاده می‌کند ندارد
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| CPU به AVX2 نیاز دارد. اگر رانر را خودتان ساخته‌اید، هر تنظیم RUSTFLAGS target-cpu=native را پاک کنید و دوباره بسازید.
Installed {0} to {1}. ||| {0} در {1} نصب شد.
Removed from {0}. ||| از {0} حذف شد.
No {0} in {1}. ||| {0} در {1} وجود ندارد.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| VarIable Weather Everywhere از {0} حذف شود؟ تنظیمات VarIableWeather.ini آن هم حذف می‌شود.
New Setup: {0} ||| راه‌اندازی جدید: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| رانر: {0}. ابتدا Check Update را بزنید، سپس Play Series S یا Series X.
Install latest release ({0}) ||| نصب آخرین نسخه ({0})
Reinstall latest release ({0}) ||| نصب مجدد آخرین نسخه ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| نسخه {0} نصب است، اما Launch Game بیلد ساخته‌شده از منبع را اجرا می‌کند. برای استفاده دوباره، یک نسخه نصب کنید.
Choose a {0} release to download: ||| یک نسخه {0} برای دانلود انتخاب کنید:
{n0} of {n1} ||| {n0} از {n1}
{n0} of {n1} components ||| {n0} از {n1} جزء
Use Pre-Settings ||| استفاده از Pre-Settings
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| فایل‌های runtime، Ultimate Edition، گزینه‌های اجرا و تنظیمات بازی را برای کارت AMD یا NVIDIA تنظیم می‌کند.
The newest release whose tag starts with v. ||| جدیدترین نسخه‌ای که تگ آن با v شروع می‌شود.
Pick any release whose tag starts with v, from the list. ||| از فهرست، هر نسخه‌ای را که تگ آن با v شروع می‌شود انتخاب کنید.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| منوی F10 بازی: تصویر، افزایش وضوح، تأخیر، ray tracing و بقیه.
Hide this notice ||| پنهان کردن این اعلان
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| به‌صورت خودکار پیدا شد: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. این پوشه را اینجا نمی‌توان تغییر داد.
Larp More Better Save folder ||| پوشه ذخیره Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| worldsmith.dll را در رانرهایی که انتخاب می‌کنید نصب می‌کند: Darner، VIctory - Bogdy، Vodka، Vodka-RDNA، Community CNF-Larp و Larp-AMD. Original CNF شامل نمی‌شود. توجه: برای Vodka و Vodka-RDNA، مود فقط وقتی بارگذاری می‌شود که از AmericasLauncher اجرا شود.
Trading mod ||| مود معاملات
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| این بخش About توضیح می‌دهد Leonida Exchange چیست و دکمه‌هایش چه کاری انجام می‌دهند. این یک مود معاملاتی برای بازی است: Install آن را به رانر انتخاب‌شده اضافه می‌کند، Update نسخه‌های نصب‌شده را به جدیدترین نسخه می‌برد و Delete آن را دوباره حذف می‌کند. GitHub صفحه پروژه را با سورس، یادداشت‌های انتشار و گزارش باگ‌ها باز می‌کند تا پیش از نصب بتوانید ببینید مود چه چیزی را تغییر می‌دهد.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| Leonida Exchange 1.1.0 (VISE 0.6.0) را در رانر انتخاب‌شده نصب می‌کند. به بیلد بازی 1.0.2.1 نیاز دارد. فهرست سازگاری نویسنده شامل VIctory - Bogdy نیست، بنابراین آنجا تست نشده است. پیش از نصب یا حذف، بازی را ببندید.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| Delete فقط فایل‌هایی را که لانچر نصب کرده حذف می‌کند و فایل‌هایی را که جایگزین کرده بازمی‌گرداند. ذخیره‌ها و LeonidaExchange.history شما نگه داشته می‌شوند.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| Truekeys در برخی ماموریت‌ها کار نمی‌کند و ممکن است مانع تکمیل آن‌ها شود. سازندگان مود روی این مشکلات کار می‌کنند.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| Menyoo ممکن است به‌اشتباه هشدار ویروس ایجاد کند. اگر نمی‌توانید آن را دانلود کنید، مود دیگری را امتحان کنید. سازندگان مود روی این مشکل کار می‌کنند.
Add a mod: a zip, a .dll or a .asi ||| افزودن مود: یک zip، یک .dll یا یک .asi
VIctory - Bogdy Mods Folder ||| پوشه مودهای VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| یک zip ساختار خودش را حفظ می‌کند: اگر داخل آن پوشه mods باشد، اینجا قرار می‌گیرد؛ هر چیز دیگر کنار victory-amd.exe می‌رود. یک .dll اینجا می‌رود و یک .asi کنار بازی. پوشه داده هرگز توسط مود نوشته نمی‌شود.
Launcher settings ||| تنظیمات لانچر
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| نسخه‌ای که دارید، زمانی که لانچر نسخه جدید را جستجو می‌کند، محل بازی و گزینه‌های اجرای هر رانر.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| وقتی روشن باشد، لانچر هر بار که شروع می‌شود تمام صفحه باز می‌شود. برای باز شدن در پنجره معمولی خاموشش کنید.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (روی کنترلر، نگه دارید
, then press ||| ، سپس فشار دهید
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . Install می‌پرسد آن را در کدام رانرها قرار دهد. فقط رانرهای نصب‌شده قابل انتخاب‌اند. نصب‌کننده، Install-VISE.cmd خود VISE از جدیدترین نسخه VISE است و vise.ini و تنظیمات شما را نگه می‌دارد.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ; اگر F7 با مود دیگری تداخل داشت، open_key را در menyooStuff\menyooConfig.ini تغییر دهید.
Americas Launcher ||| Americas Launcher
Build commit ||| کامیت بیلد
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| ویرایشگر شخصیت: ظاهر شخصیت خود را در بازی تغییر دهید، مانند بدن، چهره و لباس. Install می‌پرسد این برای کدام رانر است. ویرایشگر را در بازی با
Checks whether a newer release is available. ||| بررسی می‌کند آیا نسخه جدیدتری موجود است.
Console ||| کنسول
Copy ||| کپی
D-pad Right ||| دکمهٔ جهت راست
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| Delete فایل‌های VISE را از رانرها حذف می‌کند. مودهایی که از VISE استفاده می‌کنند (Custom Radio، Leonida Exchange، Ober Driver، مودهای Portwatch) تا زمانی که VISE دوباره نصب نشود کار نمی‌کنند.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| همراه با مود کیبورد و ماوس دیگر استفاده نکنید (برای مثال Truekeys). آن‌ها کنترل‌های یکسان را تغییر می‌دهند و با هم تداخل دارند.
Download the runtime files next to the game exe. ||| فایل‌های runtime را کنار exe بازی دانلود کنید.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| برای Darner، هنگام نصب در صورت پرسیده شدن، مودها را فعال کنید. همچنین می‌توانید Load mods را در Game Settings → Other settings → Tools تغییر دهید.
Français ||| Français
Galego ||| Galego
Game Extension ||| افزونه بازی
PC Specific and Fixes ||| ویژه رایانه و اصلاحات
Game folder ||| پوشهٔ بازی
Game settings ||| تنظیمات بازی
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| مسیریابی GPS داخل بازی و زوم نقشه کوچک
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene یک مود گیم‌پلی است که منوی ابزارهای گیم‌پلی را به رانرهای پشتیبانی‌شده اضافه می‌کند. Install می‌پرسد این برای کدام رانر است و Update نسخه‌های نصب‌شده را به جدیدترین نسخه می‌برد. منوی آن را در بازی با
Keybind settings ||| تنظیمات کلیدها
LMB ||| LMB
Larp Based ||| بر پایه Larp
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| پوشه مودهای Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| با Series S یا Series X اجرا کنید، فایل‌های runtime را دریافت کنید، نصب یا به‌روزرسانی کنید.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange یک مود معاملاتی برای بازی است. Install آن را به رانر انتخاب‌شده اضافه می‌کند، Update نسخه‌های نصب‌شده را به جدیدترین نسخه می‌برد و Delete آن را دوباره حذف می‌کند. GitHub صفحه پروژه را با سورس، یادداشت‌های انتشار و گزارش باگ‌ها باز می‌کند.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| مودهای VIctory و رانرهای larp
Native keyboard and mouse ||| کیبورد و ماوس بومی
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| کیبورد و ماوس بومی برای بازی. کلیدها و دکمه‌های ماوس به اکشن‌های خود بازی می‌روند، بنابراین هر اکشن می‌تواند کلید اختصاصی داشته باشد، نشانه‌های روی صفحه همان کلید را نشان می‌دهند و ماوس دوربین را ۱:۱ می‌چرخاند. همچنین: فرمان با ماوس در وسایل نقلیه، گوشی لمسی که با ماوس لمس می‌کنید، و مینی‌بازی‌های ماوسی مانند باشگاه، پول و ماهیگیری.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver یک اسکریپت VISE است. ابتدا باید Vise Mod در رانر نصب شده باشد.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver یک شغل تاکسی‌اینترنتی در گوشی است. در برنامه Ober Driver خود شیفت را شروع کنید، درخواست‌های سفر را با مبدأ و مقصد بپذیرید یا رد کنید و کرایه‌ها را با تقریباً هر وسیله نقلیه‌ای برانید. مسافران بیرون منتظر می‌مانند یا از در بیرون می‌آیند، راه خود را به ماشین شما پیدا می‌کنند و به شیوه رانندگی شما واکنش نشان می‌دهند. پرداخت و انعام به حساب BuckMe شما یا نقدی می‌رود و آمار برای هر ذخیره جداگانه نگه داشته می‌شود. Install اسکریپت‌ها را در هر رانر انتخاب‌شده کپی می‌کند. Check for updates با جدیدترین نسخه مقایسه می‌کند و Delete فقط فایل‌های Ober Driver را حذف می‌کند.
Open settings ||| باز کردن تنظیمات
Open the Larp More Better GitHub page in your browser. ||| صفحه GitHub مربوط به Larp More Better را در مرورگر باز کنید.
Other Runners ||| runnerهای دیگر
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| PandaMart یک فروشگاه به حالت داستانی VODKA اضافه می‌کند. برنامه گوشی آن ماشین، خانه، کسب‌وکار، قایق و مبلمان را از کاتالوگ Pandakea می‌فروشد. برای مرور و خرید، گوشی را در بازی باز کنید. فقط در حالت داستانی و به‌صورت آفلاین کار می‌کند. Install مود را در Vodka کپی می‌کند. نصب اول کل بسته را دانلود می‌کند؛ نصب‌ها و به‌روزرسانی‌های بعدی فقط DLL را دانلود می‌کنند.
Phone Apps ||| Phone Apps
Pick a release from the list. ||| یک نسخه را از فهرست انتخاب کنید.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| فشار دهید
Remove JF PC Native Controls ||| حذف JF PC Native Controls
Remove Ober Driver from the runners ||| حذف Ober Driver از رانرها
Remove VISE from the runners ||| حذف VISE از رانرها
Remove the ViceX files (only the ones ViceX added) ||| حذف فایل‌های ViceX (فقط فایل‌هایی که ViceX اضافه کرده)
Remove x3GPS.dll (only the copy the launcher made) ||| حذف x3GPS.dll (فقط نسخه‌ای که لانچر ساخته)
Ride-hailing job ||| شغل تاکسی‌اینترنتی
Runner ||| اجراکننده
Shop mod ||| مود فروشگاه
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| گزینه‌های گرافیکی بازی (وضوح، نرخ فریم، افزایش‌دهنده وضوح و موارد دیگر).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| پوشه مودهای Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). پس از نصب Larp More Better نمایش داده می‌شود. این پوشه را اینجا نمی‌توان تغییر داد.
The newest release. ||| جدیدترین نسخه.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| منوی Trainer و Online Co-Op برای رانرهای DirectX 12. وسیله نقلیه و شخصیت بسازید، گزینه‌های بازیکن و دنیا را تغییر دهید و به‌صورت آنلاین در جلسات co-op بازی کنید. Install می‌پرسد این برای کدام رانر است. آن را در بازی با
Trainer menu and script loader ||| منوی Trainer و بارگذار اسکریپت
Trainers ||| Trainerها
Update now ||| همین حالا به‌روزرسانی کن
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| نسخه: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX یک ترینر رایگان حالت داستانی GTA VI است: ۴۳۸ گزینه در ۱۲ زبان، بدون تله‌متری. برای باز کردن منو کلید
in the game to open the menu. ||| را در بازی فشار دهید.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod همان افزونه اسکریپتی است که منوی Trainer، اسکریپت‌های Luau و بسیاری از مودها روی آن اجرا می‌شوند. منوی Trainer را در بازی با
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| World Smith Trainer VI یک منوی Trainer اضافه می‌کند که از داخل بازی باز می‌کنید، با گزینه‌هایی که هنگام بازی روشن می‌کنید. Install، worldsmith.dll را دانلود و در هر رانر انتخاب‌شده کپی می‌کند. فقط رانرهای نصب‌شده پیشنهاد می‌شوند. بازی را دوباره راه‌اندازی کنید، سپس فشار دهید
for Darner, and ||| برای Darner، و
for ReVIctory. ||| برای ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| برای Vodka، Larpcity، Larp More Better، Larp-AMD، MiniXS، Gimzzy و Original CNF،
opens and closes its menu. Works on game build 1.0.2.1 only. ||| منوی آن را باز و بسته می‌کند. فقط روی بیلد بازی 1.0.2.1 کار می‌کند.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| هنگام بازی برای باز کردن منوی کلیدها. روی یک کلید کلیک کنید، سپس کلید جدید را فشار دهید. تنظیمات کلیدها فایل native-bindings.ini را باز می‌کند که کلیدها در آن ذخیره می‌شوند.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS، GPS داخل بازی را بهبود می‌دهد. مسیر آن از جاده‌های منطقی عبور می‌کند، از جمله جاده‌های یک‌طرفه در جهت مخالف، و به سمت طرف بهتر پین می‌رود. مسیر را بر اساس کوتاه‌ترین فاصله محاسبه می‌کند نه سریع‌ترین، و به شما اجازه می‌دهد زوم نقشه کوچک را تنظیم کنید. کلید:
Add JF PC Native Controls to which runner? ||| JF PC Native Controls را به کدام رانر اضافه کنیم؟
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| شناسه‌های فروشگاه Ultimate Edition و Vice City Pack را به گزینه‌های اجرا اضافه می‌کند (
Auto Save cannot replace a shared saves folder. ||| ذخیره خودکار نمی‌تواند پوشه ذخیره اشتراکی را جایگزین کند.
Automatic backup: ||| پشتیبان‌گیری خودکار:
CNF-Larp was copied to ||| CNF-Larp به این مسیر کپی شد
Check failed: ||| بررسی انجام نشد:
Check the Custom Runner URL and source folder ||| آدرس URL رانر سفارشی و پوشه منبع را بررسی کنید
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| جدیدترین نسخه VIctory - Bogdy را با نسخه نصب‌شده مقایسه می‌کند. چیزی دانلود نمی‌شود.
Choose a VIctory - Bogdy mod ||| یک مود VIctory - Bogdy انتخاب کنید
Choose a VIctory - Bogdy release to install: ||| یک نسخه VIctory - Bogdy برای نصب انتخاب کنید:
Choose a release to install. ||| یک نسخه برای نصب انتخاب کنید.
Choose a release: ||| یک نسخه انتخاب کنید:
Choose the saves folder ||| پوشه ذخیره‌ها را انتخاب کنید
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| کارت گرافیک خود را انتخاب کنید. فایل‌های runtime، گزینه‌های اجرا و تنظیمات بازی برای آن تنظیم می‌شوند.
Close any running game and wait for save or folder operations to finish before restoring. ||| هر بازی در حال اجرا را ببندید و پیش از بازیابی منتظر پایان عملیات ذخیره یا پوشه بمانید.
Close any running game and wait for save or folder operations to finish first. ||| ابتدا هر بازی در حال اجرا را ببندید و منتظر پایان عملیات ذخیره یا پوشه بمانید.
Close the game first, then install JF PC Native Controls. ||| ابتدا بازی را ببندید، سپس JF PC Native Controls را نصب کنید.
Close the game first, then install PandaMart. ||| ابتدا بازی را ببندید، سپس PandaMart را نصب کنید.
Close the game first, then remove JF PC Native Controls. ||| ابتدا بازی را ببندید، سپس JF PC Native Controls را حذف کنید.
Close the game first, then remove PandaMart. ||| ابتدا بازی را ببندید، سپس PandaMart را حذف کنید.
Cool Start failed: ||| Cool Start انجام نشد:
Could not check for updates. See the log. ||| بررسی به‌روزرسانی‌ها انجام نشد. لاگ را ببینید.
Could not check the release page: ||| بررسی صفحه نسخه انجام نشد:
Could not delete darner.exe: ||| حذف darner.exe انجام نشد:
Could not delete everything about ReVIctory: ||| حذف همه چیز مربوط به ReVIctory انجام نشد:
Could not delete everything about darner: ||| حذف همه چیز مربوط به darner انجام نشد:
Could not delete everything: ||| حذف همه چیز انجام نشد:
Could not delete victory.exe: ||| حذف victory.exe انجام نشد:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| پوشه داده Vodka تعیین نشد. LARP_DATA_DIR را در Launch Options بررسی کنید.
Could not download Custom Radio with Vise Mod: ||| دانلود Custom Radio with Vise Mod انجام نشد:
Could not download Kerosene: ||| دانلود Kerosene انجام نشد:
Could not download Menyoo DX12: ||| دانلود Menyoo DX12 انجام نشد:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| پوشه داده Vodka پیدا نشد. LARP_DATA_DIR را در Launch Options بررسی کنید.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| نصب‌کننده Custom Radio with Vise Mod برای حذف آن دریافت نشد:
Could not install SumoNoir Achievements: ||| نصب SumoNoir Achievements انجام نشد:
Could not install World Smith Trainer VI: ||| نصب World Smith Trainer VI انجام نشد:
Could not load the other releases from the release page: ||| بارگذاری نسخه‌های دیگر از صفحه نسخه انجام نشد:
Could not load the saves list: ||| بارگذاری فهرست ذخیره‌ها انجام نشد:
Could not move CNF-Larp: ||| انتقال CNF-Larp انجام نشد:
Could not move everything: ||| انتقال همه چیز انجام نشد:
Could not move the MiniXS folder: ||| انتقال پوشه MiniXS انجام نشد:
Could not move the Vodka folder: ||| انتقال پوشه Vodka انجام نشد:
Could not move the file: ||| انتقال فایل انجام نشد:
Could not open browser: ||| باز کردن مرورگر انجام نشد:
Could not open native-bindings.ini: ||| باز کردن native-bindings.ini انجام نشد:
Could not open the file: ||| باز کردن فایل انجام نشد:
Could not open the folder: ||| باز کردن پوشه انجام نشد:
Could not open the music folder: ||| باز کردن پوشه موسیقی انجام نشد:
Could not open truekeys.ini: ||| باز کردن truekeys.ini انجام نشد:
Could not read local saves: ||| خواندن ذخیره‌های محلی انجام نشد:
Could not read settings: ||| خواندن تنظیمات انجام نشد:
Could not read the Custom Radio with Vise Mod release page: ||| خواندن صفحه نسخه Custom Radio with Vise Mod انجام نشد:
Could not read the Custom Radio with Vise Mod releases: ||| خواندن نسخه‌های Custom Radio with Vise Mod انجام نشد:
Could not read the Ober Driver release page: ||| خواندن صفحه نسخه Ober Driver انجام نشد:
Could not read the SumoNoir Achievements release page: ||| خواندن صفحه نسخه SumoNoir Achievements انجام نشد:
Could not read the SumoNoir Achievements releases: ||| خواندن نسخه‌های SumoNoir Achievements انجام نشد:
Could not read the VISE release page: ||| خواندن صفحه نسخه VISE انجام نشد:
Could not read the World Smith Trainer VI release page: ||| خواندن صفحه نسخه World Smith Trainer VI انجام نشد:
Could not read the World Smith Trainer VI releases: ||| خواندن نسخه‌های World Smith Trainer VI انجام نشد:
Could not rename the folder to CNF-Larp: ||| تغییر نام پوشه به CNF-Larp انجام نشد:
Could not start darner.exe: ||| اجرای darner.exe انجام نشد:
Could not start the Custom Radio with Vise Mod installer: ||| اجرای نصب‌کننده Custom Radio with Vise Mod انجام نشد:
Could not start the Kerosene script: ||| اجرای اسکریپت Kerosene انجام نشد:
Could not start the Menyoo installer: ||| اجرای نصب‌کننده Menyoo انجام نشد:
Delete Achievements.dll from: ||| حذف Achievements.dll از:
Delete everything in the mods folder of ||| حذف همه چیز در پوشه مودهای
Delete failed: ||| حذف انجام نشد:
Delete worldsmith.dll from: ||| حذف worldsmith.dll از:
Download ||| دانلود
Download the newest Stable or Experimental source and build it. ||| جدیدترین سورس پایدار یا آزمایشی را دانلود و بیلد کنید.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| فایل‌های runtime مربوط به Larp More Better را دانلود کنید. "Download all" همه فایل‌ها را در پوشه bin کنار larp.exe قرار می‌دهد.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| جدیدترین نسخه VIctory - Bogdy را دانلود و در این پوشه استخراج می‌کند:
ERROR: ||| خطا:
Failed to delete FoxHound: ||| حذف FoxHound انجام نشد:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| فقط اجرای اول: Vodka-RDNA شیدرها را روی کارت AMD شما کامپایل می‌کند. ممکن است حدود ۱۰ تا ۲۵ دقیقه طول بکشد و بارگذاری‌ها کند هستند، پس آن را نبندید.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| GitHub برای این دانلود PandaMart هش SHA-256 نداد، بنابراین بررسی نمی‌شود. با این حال نصب شود؟
Input: ||| ورودی:
Install " ||| نصب "
Install Larp More Better first. ||| ابتدا Larp More Better را نصب کنید.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| VISE را در رانرهای انتخابی نصب کنید. رانرهایی که نصب نشده‌اند قابل انتخاب نیستند.
Install VIctory - Bogdy first (Install / Update). ||| ابتدا VIctory - Bogdy را نصب کنید (Install / Update).
Install ViceX ||| نصب ViceX
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| ابتدا Vodka را نصب کنید. PandaMart در پوشه mods کنار vodka.exe قرار می‌گیرد.
Install cancelled because a game, backup, or folder operation started while downloading. ||| نصب لغو شد، زیرا هنگام دانلود، یک بازی، پشتیبان‌گیری یا عملیات پوشه شروع شد.
Install cancelled. ||| نصب لغو شد.
Install did not finish. Check the log. ||| نصب تمام نشد. لاگ را ببینید.
Install failed: ||| نصب انجام نشد:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| اسکریپت Ober Driver را در رانرهای انتخابی نصب کنید. رانرهایی که VISE 0.9.0 یا جدیدتر ندارند قابل انتخاب نیستند.
Install x3GPS ||| نصب x3GPS
Installed (manual install). ||| نصب شد (نصب دستی).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| Leonida Exchange نصب نشد:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| ممکن است برای همه رانرها کار نکند. روی Vodka، Larpcity، Larp More Better و Original Larp کار می‌کند.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| NV-Profile شروع نشد:
NVIDIA driver profile ||| پروفایل درایور NVIDIA
NVIDIA profile command timed out. ||| دستور پروفایل NVIDIA زمان آن تمام شد.
NVIDIA profile query timed out. ||| درخواست پروفایل NVIDIA زمان آن تمام شد.
NVIDIA profile… ||| پروفایل NVIDIA…
NVIDIA shader heap unavailable. ||| shader heap در NVIDIA در دسترس نیست.
New Setup: MiniXS ||| راه‌اندازی جدید: MiniXS
No Custom Radio with Vise Mod release with ||| هیچ نسخه Custom Radio with Vise Mod با
No ViceX release with a vX.Y.Z tag was found. ||| هیچ نسخه ViceX با تگ vX.Y.Z پیدا نشد.
No release with a zip was found on the release page. ||| هیچ نسخه‌ای با فایل zip در صفحه نسخه پیدا نشد.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| هیچ رانری VISE 0.9.0 یا جدیدتر ندارد. ابتدا VISE را نصب کنید (کارت Vise Mod).
No saves folder yet: ||| هنوز پوشه ذخیره‌ای وجود ندارد:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| هنوز رانر پشتیبانی‌شده‌ای نصب نشده است. ابتدا Vodka، Vodka-RDNA، Larpcity، Larp More Better یا VIctory - Bogdy را نصب کنید.
No supported runner was found on this computer. ||| هیچ رانر پشتیبانی‌شده‌ای روی این کامپیوتر پیدا نشد.
No verified saves folder is available for the selected runners. ||| برای رانرهای انتخاب‌شده هیچ پوشه ذخیره تأییدشده‌ای موجود نیست.
No x3GPS release with a vX.Y.Z tag was found. ||| هیچ نسخه x3GPS با تگ vX.Y.Z پیدا نشد.
Not saved: ||| ذخیره نشد:
Other mods in these runners still use VISE: ||| مودهای دیگر در این رانرها هنوز از VISE استفاده می‌کنند:
Output: ||| خروجی:
Pre-Settings did not finish: ||| Pre-Settings تمام نشد:
PresentMon ||| PresentMon
Re-Save failed: ||| Re-Save انجام نشد:
Re-Saved: ||| Re-Saved:
Remove Leonida Exchange from: ||| حذف Leonida Exchange از:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| PandaMart از پوشه mods مربوط به VODKA حذف شود؟ DLL و کاتالوگ آن حذف می‌شوند. pandamart.ini (تنظیمات شما) و ذخیره‌هایتان نگه داشته می‌شوند.
Removed the ViceX files. ||| فایل‌های ViceX حذف شدند.
Removed x3GPS. ||| x3GPS حذف شد.
Restore " ||| بازیابی "
Runtime - ||| Runtime -
Runtime - Larp More Better ||| Runtime - Larp More Better
SHA-256 ||| SHA-256
Select ||| انتخاب
Select Modmee Version ||| انتخاب نسخه Modmee
Select Version - VIctory - Bogdy ||| انتخاب نسخه - VIctory - Bogdy
Select version ||| انتخاب نسخه
Set your Game Folder in the launcher settings first. ||| ابتدا Game Folder را در تنظیمات لانچر تنظیم کنید.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| در حال راه‌اندازی Pre-Settings. اعمال پروفایل NVIDIA…
Setting up Pre-Settings. Downloading: ||| در حال راه‌اندازی Pre-Settings. در حال دانلود:
Setting up Pre-Settings. Writing launch options… ||| در حال راه‌اندازی Pre-Settings. نوشتن گزینه‌های اجرا…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| راه‌اندازی کامل شد. بازی را یک بار اجرا کنید: تنظیمات گرافیکی آن به محض ساخته شدن فایل تنظیماتش نوشته می‌شود.
Setup complete. You can start the game now. ||| راه‌اندازی کامل شد. اکنون می‌توانید بازی را شروع کنید.
Shader Replace ||| Shader Replace
Skipped ||| رد شد
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| چیزی برای این رانر هنوز در حال اجراست. صبر کنید تا تمام شود، یا بازی را در صفحه آن متوقف کنید.
That runner no longer has a saves folder. ||| این رانر دیگر پوشه ذخیره ندارد.
The Vodka folder was moved to: ||| پوشه Vodka به این مسیر منتقل شد:
The game's settings file is not there yet. Run Configure and start the game once. ||| فایل تنظیمات بازی هنوز وجود ندارد. Configure را اجرا کنید و بازی را یک بار شروع کنید.
The previous shared saves were kept at ||| ذخیره‌های اشتراکی قبلی در این مسیر نگه داشته شدند:
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| دانلود runtime تمام نشد. چیز دیگری تغییر نکرد. لاگ را ببینید و دوباره امتحان کنید.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| همان گزینه‌های منوی F10 بازی. تغییرات فوراً ذخیره می‌شوند؛ بازی هنگام شروع آن‌ها را می‌خواند.
The save folder is gone. Start the game once, then press Refresh. ||| پوشه ذخیره از بین رفته است. بازی را یک بار شروع کنید، سپس Refresh را بزنید.
The settings file could not be read: ||| فایل تنظیمات خوانده نشد:
The update is ready. It installs when the running install or game has finished. ||| به‌روزرسانی آماده است. پس از پایان نصب یا بازی در حال اجرا نصب می‌شود.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| این نسخه JF PC Native Controls فهرست SHA-256 ندارد، بنابراین دانلود آن بررسی نمی‌شود. با این حال نصب شود؟
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| استفاده از Pre-Settings -
Use Pre-Settings for AMD ||| استفاده از Pre-Settings برای AMD
Use Pre-Settings for Nvidia ||| استفاده از Pre-Settings برای Nvidia
VISE was not removed, because its installer could not be downloaded: ||| VISE حذف نشد، زیرا نصب‌کننده آن دانلود نشد:
ViceX is not installed for any runner. ||| ViceX برای هیچ رانری نصب نشده است.
Vodka now uses ||| Vodka اکنون از این استفاده می‌کند
Wait until LMB has finished. ||| صبر کنید تا LMB تمام شود.
Which runner is ViceX for? ||| ViceX برای کدام رانر است؟
Which runner is x3GPS for? ||| x3GPS برای کدام رانر است؟
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| darner.exe باید در پوشه‌ای دانلود شود که فایل‌های بازی و exe بازی در آن قرار دارند
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| native-bindings.ini در اولین اجرای بازی با مود ساخته می‌شود. یک بار بازی را اجرا کنید، آن را ببندید، سپس دوباره این را بزنید.
x3GPS is not installed for any runner. ||| x3GPS برای هیچ رانری نصب نشده است.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| با این کار می‌کند: Darner, Larpcity (جامعه), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| با این کار می‌کند: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| با این کار می‌کند: Vodka, Larpcity (جامعه), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| با این کار می‌کند: Vodka, Larpcity (جامعه), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| با این کار می‌کند: Vodka, Larpcity (جامعه), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| با این کار می‌کند: Vodka, Vodka-RDNA, Larpcity (جامعه), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| با این کار می‌کند: Vodka, Vodka-RDNA, Larpcity (جامعه), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| با این کار می‌کند: Vodka, Vodka-RDNA, Larpcity (جامعه), Larp More Better, VIctory - Bogdy. نصب آن را به هر کدام از این‌ها که نصب شده باشد اضافه می‌کند. فایل env.ini در Larpcity، Larp More Better و VIctory - Bogdy تغییر می‌کند؛ env.ini شما به‌صورت env-old.ini نگه داشته می‌شود و با حذف بازگردانده می‌شود.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| با این کار می‌کند: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (جامعه), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| با این کار می‌کند: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (جامعه), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| با این کار می‌کند: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: هیچ اجراکنندهٔ نصب‌شده‌ای برای به‌روزرسانی پیدا نشد.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| از آنجا که Vodka دیگر از ساخت‌ها اجرا نمی‌شود، مودهای شما حذف شده‌اند. مودها را دوباره از صفحهٔ Mods دانلود کنید.
# ---- VI:MP: the mod card, the Servers tab and its messages
Install VI:MP ||| نصب VI:MP
Stable ||| پایدار
Staging (beta) ||| Staging (بتا)
Another version ||| نسخه‌ای دیگر
Installs the newest stable release and keeps following Stable. ||| جدیدترین نسخهٔ پایدار را نصب می‌کند و از آن پس نسخه‌های پایدار را دنبال می‌کند.
Installs the newest beta and keeps following Staging, to play on servers that run it. ||| جدیدترین نسخهٔ بتا را نصب می‌کند و از آن پس Staging را دنبال می‌کند، برای بازی در سرورهایی که از آن استفاده می‌کنند.
Pick any release and stay on it, to join a server that runs it. ||| هر نسخه‌ای را انتخاب کنید و روی همان بمانید، برای پیوستن به سروری که از آن استفاده می‌کند.
Servers ||| سرورها
Servers for VI:MP ||| سرورهای VI:MP
Opens the list of public servers. ||| فهرست سرورهای عمومی را باز می‌کند.
Install VI:MP from the Mods tab to see its servers and join them. ||| برای دیدن سرورهای VI:MP و پیوستن به آن‌ها، آن را از زبانهٔ مادها نصب کنید.
Install it for a runner, then pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2. ||| آن را برای یک اجراکننده نصب کنید، سپس در زبانهٔ «سرورهای VI:MP» یک سرور انتخاب کنید و «پیوستن» را بزنید، یا بازی را اجرا کنید و F2 را فشار دهید.
Pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2 to choose one in the game. ||| در زبانهٔ «سرورهای VI:MP» یک سرور انتخاب کنید و «پیوستن» را بزنید، یا بازی را اجرا کنید و با F2 سرور را داخل بازی انتخاب کنید.
Multiplayer for Larp and its forks, with servers and resources in FiveM's style: see each other, drive, fight, chat and talk together. Install asks which runner it is for and keeps VI:MP up to date with its own updater. Host server explains how to run a server. ||| بازی چندنفره برای Larp و انشعاب‌های آن، با سرورها و منابعی به سبک FiveM: یکدیگر را ببینید، با هم رانندگی کنید، بجنگید، پیام بدهید و صحبت کنید. «نصب» می‌پرسد برای کدام اجراکننده است و VI:MP را با به‌روزرسان خودش به‌روز نگه می‌دارد. «Host server» توضیح می‌دهد چگونه سرور راه‌اندازی کنید.
Works with: Vodka, Vodka-RDNA, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| با این کار می‌کند: Vodka, Vodka-RDNA, VIctory - Bogdy, Larpcity (جامعه), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Public VI:MP servers, from  ||| سرورهای عمومی VI:MP، از 
vimp.app ||| vimp.app
Install VI:MP to join these servers ||| برای پیوستن به این سرورها VI:MP را نصب کنید
VI:MP is the multiplayer mod these servers run. Install it once for a runner on the Mods page, then Join starts that runner's game on the server you pick. ||| VI:MP ماد چندنفره‌ای است که این سرورها از آن استفاده می‌کنند. یک بار آن را در صفحهٔ مادها برای یک اجراکننده نصب کنید؛ سپس «پیوستن» بازی را با همان اجراکننده در سروری که انتخاب می‌کنید اجرا می‌کند.
Play on ||| بازی با
Your name ||| نام شما
The name over your head. Empty: VI:MP's own setting, else this PC's name. ||| نامی که بالای سرتان دیده می‌شود. اگر خالی باشد: تنظیم خود VI:MP، وگرنه نام این رایانه.
Search ||| جستجو
Server ||| سرور
Players ||| بازیکنان
Server version ||| نسخهٔ سرور
Official ||| رسمی
Asks for a password ||| گذرواژه می‌خواهد
Join ||| پیوستن
Join server ||| پیوستن به سرور
No servers are online right now. ||| اکنون هیچ سروری آنلاین نیست.
No server matches your search. ||| هیچ سروری با جستجوی شما مطابقت ندارد.
{n0} servers · {n1} players · updated {2} ||| سرورها: {n0} · بازیکنان: {n1} · به‌روزرسانی {2}
Could not load the list: {0} ||| بارگذاری فهرست ممکن نشد: {0}
VI:MP is not installed for any runner yet. Install it now? ||| VI:MP هنوز برای هیچ اجراکننده‌ای نصب نشده است. اکنون نصب شود؟
A game is already starting or running from the launcher. Close it first. ||| یک بازی از طریق لانچر در حال شروع یا اجراست. ابتدا آن را ببندید.
{0} runs VI:MP {1} and you have {2}. Switch to {3} and join? ||| {0} از VI:MP نسخهٔ {1} استفاده می‌کند و شما {2} را دارید. به {3} تغییر کند و بپیوندید؟
No joins with {0}: most servers refuse an older version. ||| «خیر» با {0} می‌پیوندد: بیشتر سرورها نسخهٔ قدیمی‌تر را نمی‌پذیرند.
Could not switch the version: {0} ||| تغییر نسخه ممکن نشد: {0}
Starting {0} on {1}... ||| در حال اجرای {0} در {1}...
{0} is starting on {1}. The game connects once it has loaded. ||| {0} در {1} در حال شروع است. بازی پس از بارگذاری متصل می‌شود.
Could not join: {0} ||| پیوستن ممکن نشد: {0}
{0} asks for a password. ||| {0} گذرواژه می‌خواهد.
Which runner is VI:MP for? ||| VI:MP برای کدام اجراکننده است؟
Install VI:MP (Old) ||| نصب VI:MP (نسخهٔ قدیمی)
Select VI:MP Version ||| انتخاب نسخهٔ VI:MP
Could not read the latest version. ||| خواندن جدیدترین نسخه ممکن نشد.
Check failed: {0} ||| بررسی ناموفق بود: {0}
No {0} release found. ||| هیچ نسخهٔ {0} پیدا نشد.
vimp.exe is missing. ||| فایل vimp.exe وجود ندارد.
vimp.exe is missing, so the client cannot be removed. ||| فایل vimp.exe وجود ندارد، بنابراین کلاینت را نمی‌توان حذف کرد.
Switching VI:MP to {0}... ||| در حال تغییر VI:MP به {0}...
No VI:MP zip in {0}. ||| فایل zip مربوط به VI:MP در {0} نیست.
{0} has no vimp.exe. ||| {0} فایل vimp.exe ندارد.
Installing the client for {0}... ||| در حال نصب کلاینت برای {0}...
Installed for {0}. Join a server from the Servers for VI:MP tab, or start the game and press F2. ||| برای {0} نصب شد. از زبانهٔ «سرورهای VI:MP» به یک سرور بپیوندید، یا بازی را اجرا کنید و F2 را فشار دهید.
Delete VI:MP ||| حذف VI:MP
Delete VI:MP from {0}? ||| VI:MP از {0} حذف شود؟
VI:MP is not installed for any runner. ||| VI:MP برای هیچ اجراکننده‌ای نصب نشده است.
Delete failed: {0} ||| حذف ناموفق بود: {0}
Also delete VI:MP's program files ({0})? ||| فایل‌های برنامهٔ VI:MP ({0}) هم حذف شوند؟
VI:MP was deleted. ||| VI:MP حذف شد.
# ---- Save folders of Vodka-RDNA and VIctory - Bogdy, and Lost your saves
Vodka-RDNA Save folder ||| پوشهٔ ذخیرهٔ Vodka-RDNA
VIctory - Bogdy Save folder ||| پوشهٔ ذخیرهٔ VIctory - Bogdy
Found automatically: %LOCALAPPDATA%\vodka-rdna\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار پیدا می‌شود: %LOCALAPPDATA%\vodka-rdna\data\<TITLE_ID>\saves. شناسهٔ بازی در هر رایانه متفاوت است، بنابراین لانچر آن را پیدا می‌کند. این پوشه در اینجا قابل تغییر نیست.
Found automatically: VIctory - Bogdy data folder\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| به‌طور خودکار پیدا می‌شود: پوشهٔ دادهٔ VIctory - Bogdy و سپس ‎\<TITLE_ID>\saves‎. شناسهٔ بازی در هر رایانه متفاوت است، بنابراین لانچر آن را پیدا می‌کند. این پوشه در اینجا قابل تغییر نیست.
Lost your saves? Click here ||| ذخیره‌هایتان گم شده؟ اینجا کلیک کنید
Moves your saves from the old larp folder into the Vodka folder. ||| ذخیره‌های شما را از پوشهٔ قدیمی larp به پوشهٔ Vodka منتقل می‌کند.
Shared saves are on for Vodka. Moving the saves now would break the next launch. ||| ذخیره‌های مشترک برای Vodka روشن است. انتقال ذخیره‌ها در این لحظه اجرای بعدی را خراب می‌کند.
Turn shared saves off in Save > Folders first, then press this button again. ||| ابتدا ذخیره‌های مشترک را در ذخیره > پوشه‌ها خاموش کنید، سپس دوباره این دکمه را بزنید.
No saves were found in the old larp folder. ||| هیچ ذخیره‌ای در پوشهٔ قدیمی larp پیدا نشد.
If you lost your saves, ask for help on Discord: {0} ||| اگر ذخیره‌هایتان گم شده است، در Discord کمک بخواهید: {0}
Your saves could not be moved: {0} ||| انتقال ذخیره‌های شما ممکن نشد: {0}
Close Vodka and any game windows, then try again. ||| Vodka و همهٔ پنجره‌های بازی را ببندید، سپس دوباره امتحان کنید.
Your saves were recovered. ||| ذخیره‌های شما بازیابی شدند.
They are now in {0}. ||| اکنون در {0} هستند.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| مستقیم به بازی، بدون فشردن هیچ دکمه‌ای
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| دو فشاری را که بازی پیش از شروع منتظرشان است رد می‌کند: صفحه شروع ACCOUNT PICKER / PLAYER و پیام «Controller Disconnected» که بعد از آن می‌آمد. بازی مستقیم از کامپایل شیدرها به بارگذاری آخرین ذخیره شما می‌رود.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| هیچ ورودی‌ای فرستاده یا جعل نمی‌شود: ماد همان کد خود بازی را اجرا می‌کند که یک فشار به آن می‌رسد. صفحه‌کلید، ماوس یا دسته بعد از آن مثل همیشه کار می‌کنند.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| سازگار با: Vodka، Vodka-RDNA، Larpcity (Community)، Larp More Better، VIctory - Bogdy. ماد کد خود بازی را در حافظه تغییر می‌دهد، پس اجراکننده مهم نیست. نصب می‌پرسد کدام آن را بگیرد و larp_skip_player_inputs.dll را در پوشه mods آن کپی می‌کند. فقط نسخه 1.0.2.1 بازی: در هر نسخه دیگری ماد چیزی را تغییر نمی‌دهد.
Open log ||| باز کردن گزارش
Remove Skip Player Inputs ||| حذف Skip Player Inputs
Add Skip Player Inputs to which runner? ||| Skip Player Inputs به کدام اجراکننده اضافه شود؟
Close the game first, then install Skip Player Inputs. ||| اول بازی را ببندید، سپس Skip Player Inputs را نصب کنید.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| این نسخه Skip Player Inputs فهرست SHA-256 ندارد، پس دانلود آن قابل بررسی نیست. با این حال نصب شود؟
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| Skip Player Inputs {0} در {1} نصب شد. اجرای بعدی مستقیم به بازی می‌رود.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| ماد گزارش خود را اولین باری که بازی با آن اجرا می‌شود می‌نویسد. یک بار بازی را اجرا کنید، سپس دوباره اینجا را بزنید.
Could not open the log: {0} ||| گزارش باز نشد: {0}
Close the game first, then remove Skip Player Inputs. ||| اول بازی را ببندید، سپس Skip Player Inputs را حذف کنید.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| Skip Player Inputs حذف شود؟ DLL آن از هر اجراکننده‌ای که آن را دارد پاک می‌شود. صفحه شروع در اجرای بعدی برمی‌گردد.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| هیچ نسخه‌ای از Skip Player Inputs با larp_skip_player_inputs.dll پیدا نشد.
Get DLSS Runtime ||| دریافت فایل‌های DLSS
Get FSR Runtime ||| دریافت فایل‌های FSR
Get SDL3 (Controller Support) ||| دریافت SDL3 (پشتیبانی دسته بازی)
Downloading SDL3... ||| در حال دانلود SDL3...
SDL3.dll is in the Darner folder. ||| فایل SDL3.dll در پوشه Darner است.
SDL3 download failed. See the log. ||| دانلود SDL3 ناموفق بود. گزارش را ببینید.
Download the DLSS, FSR and SDL3 files Darner can use. ||| فایل‌های DLSS، FSR و SDL3 قابل استفاده در Darner را دانلود کنید.
Graphics card ||| کارت گرافیک
Move Runner folder to another location ||| انتقال پوشهٔ اجراکننده به مکان دیگر
Check updates for all mods ||| بررسی به‌روزرسانی همه مادها
Update all mods ||| به‌روزرسانی همه مادها
Another mod is being installed or checked. Wait for it to finish. ||| ماد دیگری در حال نصب یا بررسی است. منتظر بمانید تا تمام شود.
Close the game first, then update the mods. ||| ابتدا بازی را ببندید، سپس مادها را به‌روزرسانی کنید.
Checking {0}... ||| در حال بررسی {0}...
Updating {0}... ||| در حال به‌روزرسانی {0}...
Updates available: ||| به‌روزرسانی‌های موجود:
Updated: ||| به‌روز شد:
Could not check or update: ||| بررسی یا به‌روزرسانی ناموفق بود:
All installed mods are up to date. ||| همه مادهای نصب‌شده به‌روز هستند.
Music in the game's radio ||| موسیقی در رادیوی بازی
""";
}
