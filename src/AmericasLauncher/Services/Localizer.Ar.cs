// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Arabic text. {0}, {1}: any text; {n0}: a number.
public static partial class Localizer
{
    private const string ArData = """
Actions ||| الإجراءات
Updates ||| التحديثات
Check for all updates ||| التحقق من كل التحديثات
Checks installed runners in this list ||| يفحص الإصدارات المثبتة في هذه القائمة
No installed runners ||| لا توجد إصدارات مثبتة
Not checked ||| لم يتم الفحص
- New Update available ||| - يتوفر تحديث جديد
Minimize ||| تصغير
Maximize / Restore ||| تكبير / استعادة
Close ||| إغلاق
Github Page ||| صفحة GitHub
Home ||| الرئيسية
Launch ||| التشغيل
Save ||| الحفظ
Mods ||| المودات
Port Status ||| حالة البورت
Runners ||| المشغّلات
Settings ||| الإعدادات
Language ||| اللغة
A new launcher update is available ||| يتوفر تحديث جديد للانشر
Questions & Requests? ||| أسئلة وطلبات؟
Click here ||| اضغط هنا
Rename this runner ||| إعادة تسمية هذا المشغّل
Launch options for this runner ||| خيارات التشغيل لهذا المشغّل
Runner Status ||| حالة المشغّل
Please select a runner ||| يرجى اختيار مشغّل
Runner Settings ||| إعدادات المشغّل
GPU: Off ||| كرت الشاشة: إيقاف
Console: OFF ||| الكونسول: إيقاف
Console: N/A ||| الكونسول: غير متاح
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| اختر كرت الشاشة (AMD أو Nvidia أو إيقاف). عند الإيقاف تُعطَّل الإعدادات الموصى بها.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| اضغط للتبديل بين Xbox Series X وXbox Series S والإيقاف لهذا المشغّل.
↻  Update Source ||| ↻  تحديث الكود المصدري
Download or update the runner's source with git. Nothing is built or run. ||| تنزيل الكود المصدري للمشغّل أو تحديثه عبر git. لا يتم بناء أو تشغيل أي شيء.
Install / Update ||| تثبيت / تحديث
⚙  Build ||| ⚙  بناء
Build the source that is already downloaded. The source is not updated. ||| بناء الكود المصدري الذي تم تنزيله مسبقًا. لا يتم تحديث الكود المصدري.
▶  Launch Game ||| ▶  تشغيل اللعبة
Ultrawide (native) ||| شاشة فائقة العرض (الدقة الأصلية)
Start maximized ||| بدء التشغيل بنافذة مكبّرة
Emulator version: - ||| إصدار المحاكي: -
Emulator version: not installed ||| إصدار المحاكي: غير مثبّت
Emulator version: unknown ||| إصدار المحاكي: غير معروف
Emulator version: {0} ||| إصدار المحاكي: {0}
Source: {0} · not built yet ||| المصدر: {0} · لم يُبنَ بعد
Source: {0} · built: {1} ||| المصدر: {0} · تم البناء: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| لم يتم اختيار مجلد اللعبة وملف تشغيلها. يرجى اختيارهما من الإعدادات.
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| الإصدارات القديمة إلى هذا الحد فيها أخطاء كثيرة تم إصلاحها. حدّث للحصول على أحدث الميزات وتجربة أكثر سلاسة.
Your launcher is very out of date ||| إصدار المشغّل لديك قديم جدًا
Send ||| إرسال
Git is unavailable ||| Git غير متاح
Downloaded, not built ||| تم التنزيل، لم يُبنَ بعد
Not installed ||| غير مثبّت
Checking for updates... ||| جارٍ البحث عن تحديثات...
Source newer than build ||| المصدر أحدث من النسخة المبنية
Up to date ||| محدَّث
New update available ||| يتوفر تحديث جديد
Could not check for updates ||| تعذّر البحث عن تحديثات
Best with Both ||| الأفضل مع الاثنين
One runner for both makers. It has an AMD | NVIDIA button at the top: it finds your card and opens the right edition. ||| مشغّل واحد لكلا المصنّعين. يوجد في الأعلى زر AMD | NVIDIA: يتعرف على بطاقتك ويفتح الإصدار المناسب.
Best with Nvidia ||| الأفضل مع Nvidia
Best with Unknown ||| الأفضل مع: غير معروف
Custom GitHub Repository ||| مستودع GitHub مخصص
Green: Runner is installed and up to date. ||| الأخضر: المشغّل مثبّت ومحدَّث.
Red: Runner repository was deleted or is no longer working. ||| الأحمر: مستودع المشغّل محذوف أو لم يعد يعمل.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| الأصفر: يوجد كود مصدري جديد (تحديث الكود المصدري)، أو تم التنزيل ولم يُبنَ بعد (بناء).
Yellow: Runner is installed, but an update is available. ||| الأصفر: المشغّل مثبّت، لكن يتوفر تحديث.
Black: Runner is not built yet. ||| الأسود: المشغّل لم يُبنَ بعد.
Black: Runner is not installed yet. ||| الأسود: المشغّل غير مثبّت بعد.
Welcome to Americas Launcher ||| مرحبًا بك في Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| ثبّت مشغّلًا، واختر إعداداتك، وشغّل نسختك الخاصة من اللعبة. اللانشر مجاني وسيبقى مجانيًا دائمًا.
Quick Play ||| اللعب السريع
Start setup ||| بدء الإعداد
Check Update ||| البحث عن تحديث
Build ||| بناء
Play ||| لعب
Update ||| تحديث
Quick Play settings ||| إعدادات اللعب السريع
Change Settings ||| تغيير الإعدادات
New Setup ||| إعداد جديد
Delete Setup ||| حذف الإعداد
Planned / Future Updates ||| التحديثات المخطط لها / القادمة
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  ستُضاف لغات أخرى إلى اللانشر مع الوقت (الإنجليزية والروسية والإسبانية والفرنسية والتركية والبولندية والبرتغالية والصينية المبسطة متوفرة بالفعل).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  سيُضاف مشغّل Kelvaroq. لا يزال مطوّره يعمل عليه، وسيُضاف هنا فور نشره.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  ستُدعم تحديثات المشغّلات، وسيبقى اللانشر محدَّثًا معها.
Release Notes ||| ملاحظات الإصدار
Record run ||| تسجيل الجولة
Frame count ||| عدد الإطارات
Slowest {0} · FPS ||| أبطأ {0} · FPS
Measure performance ||| قياس الأداء
Use the same route and settings. FPS is based on PresentMon intervals. ||| استخدم المسار والإعدادات ذاتها. يُحسب معدل الإطارات من فواصل PresentMon.
Import CSV ||| استيراد CSV
Copy report ||| نسخ التقرير
Export JSON ||| تصدير JSON
Clear results ||| مسح النتائج
Average FPS ||| متوسط الإطارات في الثانية
Duration (s) ||| المدة (ث)
Swap chains ||| سلاسل العرض
Start a game or import a PresentMon CSV. ||| ابدأ لعبة أو استورد ملف CSV من PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| هل تريد تشغيل أداة PresentMon هذه؟ يبدأ القياس بعد 5 ثوانٍ.
Reports include measurements only. ||| تتضمن التقارير القياسات فقط.
Capture failed. Check the game and PresentMon. ||| فشل القياس. تحقق من اللعبة وPresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| اختر ملف CSV لعملية واحدة يتضمن MsBetweenPresents.
Report copied. ||| تم نسخ التقرير.
Copy or save log ||| نسخ السجل أو حفظه
Copy log ||| نسخ السجل
Save log ||| حفظ السجل
Log copied. ||| تم نسخ السجل.
Common paths are hidden. Remove any remaining personal details before sharing. ||| تم إخفاء المسارات الشائعة. احذف أي معلومات شخصية متبقية قبل المشاركة.
Vodka in Larp Based ||| Vodka ضمن Larp Based
Gimzzy in Larp Based ||| Gimzzy ضمن Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| لا تحتاج إلى كل مكونات التشغيل لتشغيل اللعبة. نزّل ما تحتاج إليه فقط.
Buy me a coffee ||| ادعمني بقهوة
Runner: {0}. Check Update, Build, then Play. ||| المشغّل: {0}. ابحث عن تحديث، ثم ابنِ، ثم العب.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| الإعداد مرة واحدة فقط: اختر مشغّلًا وإعداداته. بعد ذلك يكفي البحث عن تحديث ثم البناء ثم اللعب.
Darner has nothing to build: Update downloads darner.exe. ||| لا يحتاج Darner إلى بناء: زر التحديث ينزّل darner.exe.
Setup saved. Press Check Update. ||| تم حفظ الإعداد. اضغط «البحث عن تحديث».
Checking... ||| جارٍ البحث...
darner.exe is not downloaded yet. Press Update. ||| لم يتم تنزيل darner.exe بعد. اضغط «تحديث».
A new release is available ({0}). Press Update. ||| يتوفر إصدار جديد ({0}). اضغط «تحديث».
A new release is available. Press Update. ||| يتوفر إصدار جديد. اضغط «تحديث».
Up to date. ||| محدَّث.
Not installed yet. Press Update to download it, then Build. ||| غير مثبّت بعد. اضغط «تحديث» لتنزيله، ثم «بناء».
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| لا يحتوي هذا المشغّل المخصص على رابط GitHub بعد. استخدم الترس > تغيير الإعدادات.
Could not read the latest release. ||| تعذّرت قراءة أحدث إصدار.
Could not check (offline or git missing). ||| تعذّر البحث (لا يوجد اتصال أو git غير مثبّت).
Could not check: {0} ||| تعذّر البحث: {0}
Rename runner ||| إعادة تسمية المشغّل
Name for this Custom Runner: ||| اسم هذا المشغّل المخصص:
OK ||| موافق
Cancel ||| إلغاء
Next ||| التالي
1. Choose the runner for Quick Play: ||| 1. اختر المشغّل للعب السريع:
Darner: DLSS settings ||| Darner: إعدادات DLSS
{0}: Custom Runner settings ||| {0}: إعدادات المشغّل المخصص
{0}: Recommended settings & Launch options ||| {0}: الإعدادات الموصى بها وخيارات التشغيل
Save and finish setup ||| حفظ وإنهاء الإعداد
Save and close ||| حفظ وإغلاق
Enter the GitHub URL of this Custom Runner first. ||| أدخل رابط GitHub لهذا المشغّل المخصص أولًا.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| حذف إعداد اللعب السريع؟ ستبقى المشغّلات المثبّتة وإعداداتها كما هي.
Start a new setup? It replaces the current one. ||| بدء إعداد جديد؟ سيحل محل الإعداد الحالي.
  by TrustNo1-Coder |||   بواسطة TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| كان اسمه سابقًا Nvidia - VIctory: تغيّر اسمه إلى Darner، لكنه يعمل بالطريقة نفسها. الأفضل مع Nvidia. زر التثبيت ينزّل أحدث darner.exe من إصدارات Darner على git.gtahub.st، وزر «اللعب مع Framegen» يشغّله ويعرض سجله في الأسفل.
1. Get the runner ||| 1. احصل على المشغّل
Install ▾ ||| تثبيت ▾
Install last ||| تثبيت الأحدث
Install old ||| تثبيت إصدار قديم
Downloads the newest darner.exe. ||| ينزّل أحدث darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «تثبيت الأحدث» ينزّل أحدث darner.exe. «تثبيت إصدار قديم» يتيح لك اختيار إصدار سابق. كلاهما يسألك أين تحفظه.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| اختر إصدارًا سابقًا من darner.exe، لحالات تعطّل أحدث إصدار.
Install an older version ||| تثبيت إصدار أقدم
Choose a release of darner.exe to download: ||| اختر إصدار darner.exe الذي تريد تنزيله:
Loading releases... ||| جارٍ تحميل الإصدارات...
Could not load the releases: {0} ||| تعذّر تحميل الإصدارات: {0}
No releases with a darner.exe were found. ||| لم يُعثر على إصدارات تحتوي على darner.exe.
{0}  (installed) ||| {0}  (مثبّت)
Check for Updates ||| البحث عن تحديثات
Checks whether the runner has a newer release. ||| يتحقق مما إذا كان للمشغّل إصدار أحدث.
2. Play ||| 2. العب
Play with Framegen ||| اللعب مع Framegen
Starts the downloaded darner.exe. ||| يشغّل darner.exe الذي تم تنزيله.
Stop ||| إنهاء
3. DLSS settings ||| 3. إعدادات DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| الإعدادات نفسها الموجودة في قائمة F1 داخل اللعبة، وتُحفظ في darner-settings.txt (تتغير هذه الإعدادات فقط ويبقى باقي الملف كما هو). تُطبَّق عند التشغيل التالي.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| لتغيير هذه الإعدادات، ثبّت مشغّل Darner وشغّل اللعبة مرة واحدة. يُنشأ ملف الإعدادات تلقائيًا عند تشغيلها.
Frame generation ||| توليد الإطارات
FRAME GEN TYPE ||| نوع توليد الإطارات
FRAME RATE CAP ||| حدّ معدل الإطارات
CONSOLE ||| الكونسول
SERIES X PICTURE ||| صورة SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| صورة SERIES S (تحدد وضع DLSS)
DLSS MODEL ||| نموذج DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (مود، RTX ‎20‎/30‎)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| مود ليس من هذا المشروع: توليد إطارات DLSS على كروت RTX 20 و30.
FPS at the top ||| عدد الإطارات في الأعلى
Shows the frame rate at the top of the picture. ||| يعرض معدل الإطارات أعلى الصورة.
Stats panel (F3) ||| لوحة الإحصائيات (F3)
The stats panel in the game. ||| لوحة الإحصائيات داخل اللعبة.
Fullscreen (no border) ||| ملء الشاشة (بلا إطار)
Mouse capture ||| حجز مؤشر الفأرة
Mouse and keyboard ||| الفأرة ولوحة المفاتيح
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| اللعب بالفأرة ولوحة المفاتيح (يمكن تغيير الأزرار من F1 > KEY BINDINGS داخل اللعبة).
Keybinds ||| تخصيص الأزرار
Preload shaders (next start only) ||| تحميل الشيدرات مسبقًا (للتشغيل التالي فقط)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| يبني كل الشيدرات قبل بدء اللعبة: يستغرق بعض الوقت، وقد يطول كثيرًا. يتم مرة واحدة عند الضغط التالي على «اللعب مع Framegen».
Other settings ||| إعدادات أخرى
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| باقي قائمة F1 في اللعبة: تحسينات الصورة والتحكم ومفاتيح الأداء. تُحفظ بزر الحفظ نفسه.
Save settings ||| حفظ الإعدادات
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| نصيحة: بعد دخولك إلى اللعبة، اضغط F1 لفتح قائمة إعدادات اللعبة نفسها (DLSS وتوليد الإطارات وحدّ معدل الإطارات وغيرها).
Log ||| السجل
Installed: {0} (release {1}) ||| مثبّت: {0} (الإصدار {1})
Installed: {0} ||| مثبّت: {0}
Not installed yet. Click Install. ||| غير مثبّت بعد. اضغط «تثبيت».
Downloading darner.exe... ||| جارٍ تنزيل darner.exe...
Downloading darner.exe... {n0}% ||| جارٍ تنزيل darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| جارٍ تنزيل darner.exe... {n0} ميغابايت
Install failed: {0} ||| فشل التثبيت: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| أحدث إصدار: {0}. الإصدار المثبّت غير معروف: اضغط «تثبيت» للتحديث.
Up to date (release {0}). ||| محدَّث (الإصدار {0}).
An update is available ({0} -> {1}). Click Install to update. ||| يتوفر تحديث ({0} -> {1}). اضغط «تثبيت» للتحديث.
Could not check (offline?). ||| تعذّر البحث (لا يوجد اتصال؟).
Loaded from {0} ||| تم التحميل من {0}
Saved. Applies at the next start of darner.exe. ||| تم الحفظ. يُطبَّق عند التشغيل التالي لـ darner.exe.
Could not save: {0} ||| تعذّر الحفظ: {0}
Choose the folder with your game files and exe ||| اختر المجلد الذي يحتوي على ملفات اللعبة وملف تشغيلها
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| يجب تنزيل darner.exe في المجلد الذي توجد فيه ملفات اللعبة وملف تشغيلها (المجلد الذي يحتوي على game_scarlett_master.exe).
Next, choose that folder. ||| بعد ذلك، اختر هذا المجلد.
Mouse and keyboard defaults (Darner) ||| الإعدادات الافتراضية للفأرة ولوحة المفاتيح (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| فعّل «الفأرة ولوحة المفاتيح» واحفظ. داخل اللعبة اضغط F1 > Key bindings (mouse and keyboard) لتغيير الأزرار. تُحفظ في bindings.ini داخل {0}.
Sensitivity ||| الحساسية
Move up ||| تحرّك للأعلى
Move down ||| تحرّك للأسفل
Move left ||| تحرّك لليسار
Move right ||| تحرّك لليمين
Right trigger (RT) ||| الزناد الأيمن (RT)
Left trigger (LT) ||| الزناد الأيسر (LT)
Left bumper (LB) ||| الزر العلوي الأيسر (LB)
Right bumper (RB) ||| الزر العلوي الأيمن (RB)
Left stick click (LS) ||| ضغطة العصا اليسرى (LS)
Right stick click (RS) ||| ضغطة العصا اليمنى (RS)
Menu ||| القائمة
View ||| العرض
D-pad up ||| الأسهم: أعلى
D-pad down ||| الأسهم: أسفل
D-pad left ||| الأسهم: يسار
D-pad right ||| الأسهم: يمين
Data is fetched live from  ||| تُجلب البيانات مباشرةً من 
Loading... ||| جارٍ التحميل...
Refresh ||| إعادة تحميل
Overall progress · closest effort to playable ||| التقدّم العام · أقرب محاولة إلى قابلية اللعب
Top 3 avg: --% ||| متوسط أفضل 3: --%
Top 3 avg: {0}% · Reached: {1} ||| متوسط أفضل 3: {0}% · تم الوصول إلى: {1}
Story progress ||| التقدّم في القصة
Rendering ||| الرسوميات
Performance ||| الأداء
Stability ||| الثبات
What changed ||| ما الذي تغيّر
Click any runner to open its GitHub repository in your browser. ||| اضغط على أي مشغّل لفتح مستودع GitHub الخاص به في المتصفح.
Open GitHub ↗ ||| فتح GitHub ↗
Standalone program. Opens its GitHub repository. ||| برنامج مستقل. يفتح مستودع GitHub الخاص به.
Report a test ||| الإبلاغ عن تجربة
Failed to load: {0} ||| فشل التحميل: {0}
All Victory-based runners support this page. ||| كل المشغّلات المبنية على Victory تدعم هذه الصفحة.
Save folder ||| مجلد الحفظ
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\darner\data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Open save folder ||| فتح مجلد الحفظ
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| لا يوجد مجلد حفظ بعد. ثبّت مشغّل Darner وشغّل اللعبة مرة واحدة؛ سيُنشأ المجلد تلقائيًا.
Only works with the Darner based runner. ||| يعمل فقط مع المشغّل المبني على Darner.
Mods folder ||| مجلد المودات
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| ‎%LOCALAPPDATA%\darner\mods‎. ينشئه اللانشر إذا لم يكن موجودًا. يحمّل المشغّل كل ملفات .dll الموجودة فيه عند التشغيل التالي. لا يمكن تغيير المجلد من هنا.
Open mods folder ||| فتح مجلد المودات
No mods are installed. ||| لا توجد مودات مثبّتة.
Installed in the mods folder: {0} ||| المثبّت في مجلد المودات: {0}
The mods folder could not be created: {0} ||| تعذّر إنشاء مجلد المودات: {0}
Open folder ||| فتح المجلد
Could not open the folder: {0} ||| تعذّر فتح المجلد: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| اضبط مجلد اللعبة ومسار ملف التشغيل والتخزين وتحديثات اللانشر.
Auto Update: OFF ||| التحديث التلقائي: إيقاف
Auto Update: ON ||| التحديث التلقائي: تشغيل
Discord RPC: OFF ||| Discord RPC: إيقاف
Discord RPC: ON ||| Discord RPC: تشغيل
Show Build: OFF ||| عرض البناء: إيقاف
Show Build: ON ||| عرض البناء: تشغيل
Current version ||| الإصدار الحالي
Current version: v{0} ||| الإصدار الحالي: {0}
Update Now ||| التحديث الآن
Game Folder ||| مجلد اللعبة
Select Game Folder ||| اختيار مجلد اللعبة
Game Executable ||| ملف تشغيل اللعبة
Select Game Exe ||| اختيار ملف تشغيل اللعبة
In Settings, select the folder containing your game files. ||| في الإعدادات، اختر المجلد الذي يحتوي على ملفات اللعبة.
In Settings, select the game's .exe file inside the Game Folder. ||| في الإعدادات، اختر ملف اللعبة ‎.exe من داخل مجلد اللعبة.
Use the folder containing this .exe as your new Game Folder? ||| هل تريد استخدام المجلد الذي يحتوي على ملف ‎.exe هذا كمجلد جديد للعبة؟
Open Settings ||| فتح الإعدادات
Custom Runners ||| المشغّلات المخصصة
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| ثلاث خانات لمشغّلاتك الخاصة. أدخل رابط مستودع GitHub بدون .git في آخره. مثال: https://‎github.com/Marvisak/VIctory‎
Recommended Settings & Launch Options ||| الإعدادات الموصى بها وخيارات التشغيل
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| ما يوصي به مشروع كل مشغّل (اختر كرت الشاشة من شاشة التشغيل)، بالإضافة إلى الوسائط والمتغيرات الإضافية الخاصة بك. إعداداتك لها الأولوية على الإعدادات الموصى بها.
Recommended settings ||| الإعدادات الموصى بها
Recommended settings: ON ||| الإعدادات الموصى بها: تشغيل
Recommended settings: OFF ||| الإعدادات الموصى بها: إيقاف
Launch options ||| خيارات التشغيل
RUNNER ||| المشغّل
EXTRA ARGUMENTS ||| وسائط إضافية
Added after the runner's own arguments, e.g. --console series-s ||| تُضاف بعد وسائط المشغّل نفسه، مثل --console series-s
ENVIRONMENT VARIABLES ||| متغيرات البيئة
Name ||| الاسم
Value ||| القيمة
Remove ||| إزالة
None yet. Add one, or paste a list of NAME=value lines. ||| لا يوجد شيء بعد. أضف متغيرًا، أو الصق قائمة من أسطر NAME=value.
+ Add ||| + إضافة
Add a variable ||| إضافة متغيّر
Paste list ||| لصق قائمة
Add NAME=value lines from the clipboard ||| إضافة أسطر NAME=value من الحافظة
Copy list ||| نسخ القائمة
Copy these variables as NAME=value lines ||| نسخ هذه المتغيرات كأسطر NAME=value
Remove all ||| إزالة الكل
Remove every variable for this runner ||| إزالة كل المتغيرات لهذا المشغّل
Storage & Cache ||| التخزين والكاش
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| تزيل «البداية النظيفة» الإصدارات وملفات التخزين المؤقت في المواقع الافتراضية. تبقى ملفات الحفظ والتعديلات والمجلدات المخصصة.
Remove the builds and caches listed below? ||| هل تريد إزالة الإصدارات وملفات التخزين المؤقت المدرجة أدناه؟
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| ستُحذف الملفات في هذه المجلدات باستثناء data وsaves وmods. ستبقى ملفات الحفظ المصدّرة محليًا والمجلدات المخصصة وملفات اللعبة.
Cool Start (Reset) ||| البداية النظيفة (إعادة ضبط)
Review default builds and caches before deleting them ||| مراجعة الإصدارات وملفات التخزين المؤقت الافتراضية قبل حذفها
Refresh Sizes ||| تحديث الأحجام
Custom Directories ||| مجلدات مخصصة
Runners Folder ||| مجلد المشغّلات
Browse... ||| استعراض...
Reset ||| إعادة ضبط
Pipeline Cache ||| كاش البايبلاين
Pipeline / Shader Cache ||| كاش البايبلاين / الشيدرات
Delete Cache ||| حذف الكاش
Installed Runners ||| المشغّلات المثبّتة
Delete ||| حذف
Review Before Build: OFF ||| المراجعة قبل البناء: إيقاف
Review Before Build: ON ||| المراجعة قبل البناء: تشغيل
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| يقسم «تثبيت / تحديث» إلى «تحديث الكود المصدري» (ينزّل المشغّل عبر git دون بناء أو تشغيل أي شيء) و«بناء» (يبني الكود المصدري الذي تم تنزيله دون تحديثه)، حتى يمكن مراجعة الكود الجديد للمشغّل قبل بنائه.
Select Custom Runners Directory ||| اختر مجلد المشغّلات المخصص
Select Custom Pipeline / Shader Cache Directory ||| اختر مجلد كاش البايبلاين / الشيدرات المخصص
Select the game folder ||| اختر مجلد اللعبة
Select the game exe (game_scarlett_master.exe) ||| اختر ملف تشغيل اللعبة (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| الإعدادات الموصى بها معطّلة لـ Darner (المشغّل يدير إعداداته بنفسه).
GPU is set to Off — recommended settings are disabled. ||| كرت الشاشة على وضع الإيقاف — الإعدادات الموصى بها معطّلة.
This runner has no recommended settings. ||| لا توجد إعدادات موصى بها لهذا المشغّل.
Arguments: {0} ||| الوسائط: {0}
Environment variables: none. ||| متغيرات البيئة: لا يوجد.
Environment variables: ||| متغيرات البيئة:
No runners are installed yet. Install one on the Launch page first. ||| لا توجد مشغّلات مثبّتة بعد. ثبّت واحدًا من صفحة التشغيل أولًا.
Nothing to paste: copy lines like NAME=value first. ||| لا يوجد ما يُلصق: انسخ أسطرًا مثل NAME=value أولًا.
Nothing to copy yet. ||| لا يوجد ما يُنسخ بعد.
Copied {n0} variable(s) to the clipboard. ||| تم نسخ المتغيرات إلى الحافظة: {n0}.
Could not copy: {0} ||| تعذّر النسخ: {0}
Not saved: {0} ||| لم يُحفظ: {0}
Saved. No launch options. It starts normally. ||| تم الحفظ. لا توجد خيارات تشغيل. سيبدأ بشكل عادي.
No launch options. It starts normally. ||| لا توجد خيارات تشغيل. سيبدأ بشكل عادي.
Saved. {n0} variable(s), arguments: {1}. ||| تم الحفظ. عدد المتغيرات: {n0}، الوسائط: {1}.
Saved. {n0} variable(s). ||| تم الحفظ. عدد المتغيرات: {n0}.
{n0} variable(s), arguments: {1}. ||| عدد المتغيرات: {n0}، الوسائط: {1}.
{n0} variable(s). ||| عدد المتغيرات: {n0}.
Add a name. ||| أضف اسمًا.
A name cannot contain =. ||| لا يمكن أن يحتوي الاسم على =.
This name is already in a row above. ||| هذا الاسم موجود بالفعل في صف أعلاه.
No releases published yet (current: v{0}). ||| لم تُنشر أي إصدارات بعد (الحالي: {0}).
Update available: {0} (current: v{1}). ||| يتوفر تحديث: {0} (الحالي: {1}).
You are up to date (v{0}). ||| لديك أحدث إصدار ({0}).
Latest release: {0} (current: v{1}). ||| أحدث إصدار: {0} (الحالي: {1}).
Could not check for updates: {0} ||| تعذّر البحث عن تحديثات: {0}
Update failed: {0} ||| فشل التحديث: {0}
Update {0} found, but its download is not ready yet. ||| تم العثور على التحديث {0}، لكن تنزيله غير جاهز بعد.
Updating to {0}... the launcher restarts by itself. ||| جارٍ التحديث إلى {0}... سيُعاد تشغيل اللانشر تلقائيًا.
Updating to {0}: {1} ||| جارٍ التحديث إلى {0}: {1}
Auto Update failed: {0} ||| فشل التحديث التلقائي: {0}
Downloading update... ||| جارٍ تنزيل التحديث...
Extracting update... ||| جارٍ فك ضغط التحديث...
Restarting launcher... ||| جارٍ إعادة تشغيل اللانشر...
Downloading update... {0}% ||| جارٍ تنزيل التحديث... {0}%
Checking the download... ||| جارٍ التحقق من التنزيل...
Installing update... ||| جارٍ تثبيت التحديث...
Error ||| خطأ
Cool Start (Clean Reset) ||| البداية النظيفة (إعادة ضبط كاملة)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| ستحذف «البداية النظيفة» كل المشغّلات المثبّتة (Victory / XCL) وكاش البايبلاين/الشيدرات، وتعيد ضبط ملفات Americas Launcher المحلية.
Are you sure you want to start fresh? ||| هل أنت متأكد أنك تريد البدء من جديد؟
Cool Start complete. All runners and local files have been reset. ||| اكتملت البداية النظيفة. تمت إعادة ضبط كل المشغّلات والملفات المحلية.
Cool Start failed: {0} ||| فشلت البداية النظيفة: {0}
Remove all {n0} environment variable(s) for {1}? ||| إزالة كل متغيرات البيئة لـ {1}؟ (العدد: {n0})
Remove all variables ||| إزالة كل المتغيرات
Failed to delete pipeline cache: {0} ||| فشل حذف كاش البايبلاين: {0}
Failed to delete {0}: {1} ||| فشل حذف {0}: {1}
No GitHub URL is set for this runner yet. ||| لم يتم تعيين رابط GitHub لهذا المشغّل بعد.
Could not open browser: {0} ||| تعذّر فتح المتصفح: {0}
Before you launch ||| قبل التشغيل
Show Pre-launch Tips: ON ||| عرض نصائح ما قبل التشغيل: تشغيل
Show Pre-launch Tips: OFF ||| عرض نصائح ما قبل التشغيل: إيقاف
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| يعرض النصائح قبل بدء اللعبة. أوقفه لتخطي هذه النافذة؛ ويمكن إعادة تفعيله من هنا في أي وقت.
Don't show this again ||| لا تعرض هذا مرة أخرى
Before the game starts: ||| قبل بدء اللعبة:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • خيار Pipeline لم يعد موجودًا. اللعبة تجمع الكاش الخاص بها أثناء اللعب. بحلول المرة الثانية أو الثالثة من اللعب تكون البايبلاينات قد بُنيت.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • خيار Xbox Series S / X لا يعمل مع بعض المشغّلات. إذا ظهرت لك شاشة سوداء أو تعطلت اللعبة، جرّب إصدار Xbox Series الآخر.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • يُنصح باستخدام الإعدادات الموصى بها لكل مشغّل. يمكنك رؤية الإعدادات الموصى بها ووظيفتها من الإعدادات.
What limits FPS (F2) ||| ما الذي يحدّ من الإطارات (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| سطر في الأعلى يوضح ما الذي يعيق معدل الإطارات (كرت الشاشة، المعالج، الشيدرات التي لا تزال قيد البناء) وما قد يساعد. F2 يفعّله أو يوقفه أثناء اللعب.
Controls ||| التحكم
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| تلقائي: أزرار يد التحكم، وأزرار لوحة المفاتيح عند تفعيل الفأرة ولوحة المفاتيح. Gamepad وDualSense: يد التحكم فقط. Keyboard: اللعبة ترى لوحة المفاتيح والفأرة دائمًا.
Vehicle auto-center ||| التوسيط التلقائي للمركبة
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| تشغيل: تعيد اللعبة الكاميرا خلف المركبة التي تقودها. إيقاف: تبقى الكاميرا حيث أدرتها.
English keyboard ||| لوحة مفاتيح إنجليزية
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| تشغيل: يُستخدم تخطيط لوحة مفاتيح إنجليزي في نافذة اللعبة، حتى لا تستحوذ لغة إدخال أخرى على الأزرار.
GPU (part of its name) ||| كرت الشاشة (جزء من اسمه)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| أي كرت شاشة يشغّل اللعبة، في الأجهزة التي تحتوي على أكثر من كرت. «تلقائي» يترك الاختيار لويندوز واللعبة.
Frame gen paused in movies ||| إيقاف توليد الإطارات مؤقتًا في المقاطع السينمائية
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| تشغيل: يتوقف توليد الإطارات مؤقتًا أثناء عرض اللعبة لمقطع سينمائي. في العالم المفتوح تعالج اللعبة مقطعًا تقريبًا في كل إطار، لذا قد يُبقي التشغيل توليد الإطارات متوقفًا طوال الوقت.
Force 3x on RTX 40 (mod) ||| فرض 3x على RTX 40 (مود)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: توليد إطارات DLSS بمعدل 3x عبر MFG unlocker (مود). لا يوجد flip metering على RTX 40: الإيقاع أقل انتظامًا من 2x. إذا كان الكرت يدعم أقل من ذلك، يبقى 2x. يُطبَّق عند التشغيل التالي.
Light estimate ||| تقدير الإضاءة
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| إضاءة بديلة للأماكن التي تضيئها اللعبة بتتبع الأشعة، تُصنع بدونه. القيمة الأعلى أكثر سطوعًا في الظل. إيقاف: بلا إضاءة بديلة، فتكون الغرف والظلال أغمق.
Gray shadow lift ||| رفع الظلال الرمادي
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| يزيد سطوع البكسلات الداكنة في المشهد قبل رسم الواجهة. 0% يعني إيقاف، و100% أقصى رفع رمادي. يُطبَّق مباشرةً ويُحفظ دون إعادة تشغيل.
Neutral probe light ||| إضاءة مسبار محايدة
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| تشغيل: إضاءة رمادية بسيطة حيث لا يوجد تقدير للإضاءة، بدلًا من صبغة ملونة. لا تأثير له عند تفعيل تتبع الأشعة أو إيقاف تقدير الإضاءة.
Reflection estimate ||| تقدير الانعكاسات
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| تشغيل: تحصل الانعكاسات على بديل تقريبي لما يجب أن تعرضه، بدلًا من السماء. قد تظهر بألوان غريبة: أوقفه إذا بدت الانعكاسات خاطئة.
Fog cap ||| حدّ الضباب
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| أقصى قدر من الضوء يمكن أن يحمله الضباب والغبار. القيمة الأقل تمنع الضباب من التوهج بشدة. بلا: كما تصنعه اللعبة.
Ray tracing ||| تتبع الأشعة
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| تتبع الأشعة الخاص باللعبة: الإضاءة والظلال والانعكاسات. يعطي أفضل مظهر لكنه أبطأ ويحتاج ذاكرة أكبر في كرت الشاشة. إيقاف: يحل تقدير الإضاءة محله.
Water light ||| إضاءة الماء
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| تشغيل: يحصل الماء على الإضاءة المناسبة لعمقه. إيقاف: يكون الماء أغمق وأكثر زرقة، وأسرع قليلًا.
Face relocation and heat haze ||| إعادة تموضع الوجوه وتموّج الحرارة
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| مُستبعد: تتخطى اللعبة خطوتين، إعادة تموضع الوجوه وتموّج الحرارة. أسرع، وكانتا تفسدان الصورة على بعض الكروت. تشغيل: تنفّذ اللعبة الخطوتين.
Repainted textures ||| الخامات المُعاد رسمها
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| الخامات التي تعيد اللعبة رسمها دون إشعار تُفحص بهذا التكرار. التكرار الأعلى يُظهر التغييرات أسرع لكنه يستهلك وقتًا. إيقاف: الفحوصات المعتادة.
Early depth test ||| اختبار العمق المبكر
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| تشغيل: تُستبعد البكسلات المخفية خلف غيرها قبل تلوينها، كما في الكونسول. أسرع. الإيقاف للاختبار فقط.
Skip big copy-backs ||| تخطي النسخ العكسي الكبير
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| تشغيل: ما تكتبه الشيدرات في المخازن الكبيرة يبقى على كرت الشاشة ولا يُنسخ إلى الجهاز في كل إطار. أسرع. أوقفه فقط لاختبار جزء مفقود من الصورة.
Soft views (no cut freezes) ||| عروض مرنة (بلا تجمّد عند المقاطع)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| تشغيل: الذاكرة التي تربطها اللعبة مرتين تُحفظ كنسخ، لا كعروض نوافذ، وهو ما كان يجمّد اللعبة عند المقاطع.
Texture no wait ||| الخامات بلا انتظار
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| تشغيل: الخامة التي لا تزال قيد التحميل تُعرض بما هو متوفر منها دون انتظار. تقطيع أقل، مع خامة ضبابية للحظة.
Relay (speed, triangles) ||| الترحيل (السرعة، المثلثات)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| يرسل رسوميات اللعبة إلى كرت الشاشة من خيط معالجة خاص بنا. المراحل الأعلى أسرع، وقد تُظهر مثلثات مشوّهة على بعض الأجهزة: اخفضها إذا حدث ذلك.
Card steps ||| خطوات كرت الشاشة
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| الخطوات التي كانت تنتظر كرت الشاشة على المعالج تُنفَّذ على كرت الشاشة بالترتيب. المراحل الأعلى أسرع: اخفضها إذا تشوّهت الصورة.
Constants after placed copies ||| الثوابت بعد النسخ المُوضَعة
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| تشغيل: عملية التعبئة التي تقرأ ما كتبته عملية نسخ للتو تأخذه من كرت الشاشة دون انتظار. أسرع على بعض الأجهزة.
Narrow GPU barriers ||| حواجز GPU ضيقة
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| تشغيل: فترات الانتظار بين أعمال كرت الشاشة تشمل ما يُستخدم فقط، لا كل شيء. قد يكون أسرع. تجريبي: أوقفه إذا تشوّهت الصورة.
Indirect batch ||| الدفعات غير المباشرة
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| عمليات الرسم التي تجعل اللعبة كرت الشاشة يحسبها تُرسل على دفعات. المراحل الأعلى تجمع أكثر: أسرع. اخفضها إذا اختفت أجزاء من الصورة.
Card compares from (KB) ||| المقارنة على كرت الشاشة بدءًا من (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| أصغر مخزن من مخازن اللعبة يُفحص على كرت الشاشة بحثًا عن تغييرات بدلًا من المعالج. القيمة 64 تفحص عددًا أكبر منها هناك: وقت معالج أقل، وذاكرة كرت شاشة أكثر.
Constants heap in place ||| كومة الثوابت في مكانها
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| تشغيل: الكومة الرسومية الصغيرة للعبة تبقى في ذاكرة كرت الشاشة في مكانها، لا كنسخ. تجريبي: أوقفه إذا تشوّهت الصورة.
Thin lists ||| القوائم الخفيفة
Video memory limit ||| حدّ ذاكرة الفيديو
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| يحدد ذاكرة الفيديو التي تستخدمها اللعبة، ليبقى مجال لبرامج أخرى. رقم بالميغابايت، 2048 على الأقل. فارغ: ميزانية ويندوز.
Clear shader cache ||| مسح كاش الشيدرات
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| تشغيل: يحذف الشيدرات المترجمة عند البدء لتُبنى من جديد. استخدمه بعد تحديث يفسد الصورة.
Preload shaders ||| تحميل الشيدرات مسبقًا
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| تشغيل: يبني كل الشيدرات قبل بدء اللعبة. تقطيع أقل لاحقًا، لكن انتظار أول طويل.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| تشغيل: تُسجَّل أوامر الرسم الخاصة باللعبة على خيوط المعالجة الخاصة بنا. أسرع عادةً. توليد الإطارات يحتاجه، أو الإرسال غير المتزامن.
Join parts ||| دمج الأجزاء
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| كم جزءًا من عمل اللعبة يُرسل إلى كرت الشاشة دفعة واحدة. القيمة 8 ترسل قطعًا أقل وأكبر: وقت معالج أقل.
Async submit (frame gen without thin) ||| الإرسال غير المتزامن (توليد الإطارات بدون القوائم الخفيفة)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| تشغيل: يُرسل العمل إلى كرت الشاشة من خيط معالجة خاص بنا، بالترتيب. يتيح تشغيل توليد الإطارات مع إيقاف القوائم الخفيفة.
Controls and display ||| التحكم والعرض
Performance (advanced) ||| الأداء (متقدم)
Picture ||| الصورة
Hardware ray tracing ||| تتبع الأشعة عبر العتاد
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| أشعة اللعبة على أنوية تتبع الأشعة في كرت الشاشة. تجريبي: بديل لـ«تتبع الأشعة» أعلاه، لا يعمل معه. تُترجم شيدرات تتبع الأشعة من جديد.
More options ||| خيارات إضافية
Delete darner.exe in folder ||| حذف darner.exe من المجلد
Deletes the darner.exe in the folder you chose. ||| يحذف darner.exe الموجود في المجلد الذي اخترته.
Stop the game before deleting darner.exe. ||| أوقف اللعبة قبل حذف darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| لا يوجد darner.exe لحذفه بعد. ثبّت المشغّل أولًا.
Could not delete darner.exe: {0} ||| تعذّر حذف darner.exe: {0}
1. Custom Runner 1 ||| 1. المشغّل المخصص 1
2. Custom Runner 2 ||| 2. المشغّل المخصص 2
3. Custom Runner 3 ||| 3. المشغّل المخصص 3
1. Get FoxHound ||| 1. احصل على FoxHound
1080p to 1440p ||| من 1080p إلى 1440p
1113x626 (Balanced) ||| 1113x626 (متوازن)
1280x720 (Quality) ||| 1280x720 (جودة)
2. Game Settings ||| 2. إعدادات اللعبة
3. Settings ||| 3. الإعدادات
30 (the game) ||| 30 (اللعبة)
640x360 (Ultra Performance, fastest) ||| 640x360 (أداء فائق، الأسرع)
6x (most) ||| 6x (الأقصى)
960x540 (Performance) ||| 960x540 (أداء)
Auto ||| تلقائي
Auto (by mode) ||| تلقائي (حسب الوضع)
Balanced ||| متوازن
DARK AREAS (number, e.g. 0.8) ||| المناطق المظلمة (رقم، مثل 0.8)
DISPLAY ||| الشاشة
DLAA (native) ||| DLAA (الدقة الأصلية)
Default ||| افتراضي
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| ينزّل foxhound-windows-x64.zip من أحدث إصدار ويفك ضغطه.
Frame rate ||| معدل الإطارات
FSR 3 (older cards) ||| FSR 3 (للكروت الأقدم)
Full (default) ||| كامل (افتراضي)
Game exe (game_scarlett_master.exe) ||| ملف تشغيل اللعبة (game_scarlett_master.exe)
Half ||| نصف
High ||| عالٍ
Install ||| تثبيت
LOG (e.g. warn) ||| السجل (مثل warn)
Launch Game ||| تشغيل اللعبة
Low ||| منخفض
Medium ||| متوسط
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| يحتاج إلى إعادة تشغيل. شاشات التحميل ورسومات القوائم تبقى بالدقة الكاملة في كل الإعدادات.
None ||| بلا
Off ||| إيقاف
Open FoxHound ||| فتح FoxHound
PROCESS PRIORITY ||| أولوية العملية
PROFILE ||| الملف الشخصي
Quality ||| جودة
RESOLUTION ||| الدقة
Releases page ||| صفحة الإصدارات
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| يعمل بشكل مستقل. زر التثبيت ينزّل ملف FoxHound المضغوط ويفك ضغطه؛ و«تشغيل اللعبة» يشغّل Foxhound.exe الذي له نافذة إعدادات خاصة (اضغط F1 داخل اللعبة لإعداداته).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| مجلد STREAMLINE (لـ DLSS؛ مجلد ‎bin\x64‎ من Streamline SDK من NVIDIA)
Series S (faster) ||| Series S (أسرع)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| يشغّل Foxhound.exe. إعداداته (الدقة، DLSS، المجلدات ...) موجودة في نافذته الخاصة.
TEXTURE LOADING ||| تحميل الخامات
TEXTURE QUALITY (lower uses less video memory) ||| جودة الخامات (الأقل يستهلك ذاكرة فيديو أقل)
Ultra Performance ||| أداء فائق
VRAM LIMIT (GB, or auto) ||| حدّ ذاكرة الفيديو (GB، أو auto)
WATER (value from launcher.ini) ||| الماء (القيمة من launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| تُكتب كما هي. استخدم القيمة الموجودة أصلًا في ملف launcher.ini لديك.
Americas Launcher crashed ||| تعطّل Americas Launcher
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| فعّل «الفأرة ولوحة المفاتيح» واحفظ. داخل اللعبة اضغط F1 > Key bindings (mouse and keyboard) لتغيير الأزرار.
Could not save: ||| تعذّر الحفظ:
Downloading FoxHound... ||| جارٍ تنزيل FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| شغّل Foxhound.exe مرة واحدة أولًا: يُنشأ ملف الإعدادات حينها.
Saved. FoxHound uses them the next time it starts. ||| تم الحفظ. سيستخدمها FoxHound عند تشغيله في المرة القادمة.
Streamline folder (bin\x64) ||| مجلد Streamline (‎bin\x64‎)
Unpacking... ||| جارٍ فك الضغط...
The mods folder could not be created: ||| تعذّر إنشاء مجلد المودات:
Could not check: ||| تعذّر البحث:
Custom Runner ||| مشغّل مخصص
Auto Update failed: ||| فشل التحديث التلقائي:
Could not check for updates: ||| تعذّر البحث عن تحديثات:
Failed to load: ||| فشل التحميل:
Install failed:  ||| فشل التثبيت: 
Loaded from ||| تم التحميل من
Update failed: ||| فشل التحديث:
Custom Runner 1 ||| المشغّل المخصص 1
Custom Runner 2 ||| المشغّل المخصص 2
Custom Runner 3 ||| المشغّل المخصص 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| جاهز مسبقًا: «تثبيت الأحدث» أو «تثبيت إصدار قديم» ينزّل leila.exe. لا يتم بناء أي شيء.
Could not load the FoxHound releases: {0} ||| تعذّر تحميل إصدارات FoxHound: {0}
(experimental) ||| (تجريبي)
(installed) ||| (مثبّت)
No releases with a foxhound zip were found. ||| لم يُعثر على إصدارات تحتوي على ملف FoxHound مضغوط.
Choose a FoxHound release to download: ||| اختر إصدار FoxHound الذي تريد تنزيله:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «تثبيت الأحدث» ينزّل أحدث إصدار مستقر من FoxHound. «تثبيت إصدار قديم» يتيح لك اختيار أي إصدار، بما فيها الإصدارات التجريبية.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| ينزّل أحدث إصدار مستقر من foxhound-windows-x64.zip. لا تُستخدم الإصدارات التجريبية.
Pick any FoxHound release, including experimental ones. ||| اختر أي إصدار من FoxHound، بما فيها الإصدارات التجريبية.
Darner Save ||| حفظ Darner
VIctory Based Runners Save ||| حفظ المشغّلات المبنية على VIctory
Darner Mods ||| مودات Darner
VIctory Based Runners Mods ||| مودات المشغّلات المبنية على VIctory
Works with the Victory based runners. ||| يعمل مع المشغّلات المبنية على Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| لا يوجد مجلد حفظ بعد. شغّل مشغّلًا مبنيًا على Victory مرة واحدة؛ سيُنشأ المجلد تلقائيًا.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| ‎%LOCALAPPDATA%\victory\mods‎. ينشئه اللانشر إذا لم يكن موجودًا. لا يمكن تغيير المجلد من هنا.
Recommended Runners for now ||| المشغّلات الموصى بها حاليًا
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| مثبّت المودات
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Clear all mods ||| مسح كل المودات
Darner Mods Folder ||| مجلد مودات Darner
VIctory Based Runners Mods Folder ||| مجلد مودات المشغّلات المبنية على VIctory
Not installed for any runner. ||| غير مثبّت لأي مشغّل.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| تحذير: المودات المدرجة هنا على مسؤولية مطوّريها. راجع صفحة GitHub بنفسك وتأكد من ثقتك بالمود قبل تثبيته أو تحديثه. هذا اللانشر لا يفحص أمانها.
Working... ||| جارٍ العمل...
Check manually added exe ||| التحقق من ملف exe أُضيف يدويًا
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| اختر ملف darner.exe وضعته بنفسك. يُعامل كأنه تم تنزيله، ويظهر إصداره كغير معروف.
Delete everything about darner ||| حذف كل ما يخص darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| يحذف darner.exe ومجلد darner في %LOCALAPPDATA% (الإعدادات، الكاش، ملفات NVIDIA، ملفات الحفظ).
Stop the game before deleting darner. ||| أوقف اللعبة قبل حذف darner.
There is nothing to delete yet. Install the runner first. ||| لا يوجد ما يُحذف بعد. ثبّت المشغّل أولًا.
Wait until darner has finished. ||| انتظر حتى ينتهي darner.
Choose the darner.exe you added yourself ||| اختر ملف darner.exe الذي أضفته بنفسك
The file must be darner.exe. ||| يجب أن يكون الملف darner.exe.
Checking darner.exe against all releases... ||| جارٍ مطابقة darner.exe مع كل الإصدارات...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| تم تعيين darner.exe. ملاحظة: لم يُعثر على game_scarlett_master.exe في ذلك المجلد؛ يجب أن يكون darner داخل مجلد اللعبة.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| تشغيل
On + Boost ||| تشغيل + Boost
UPSCALE ||| رفع الدقة
SERIES X INPUT (sets the DLSS mode) ||| دقة الإدخال لـ SERIES X (تحدد وضع DLSS)
SERIES S INPUT (sets the DLSS mode) ||| دقة الإدخال لـ SERIES S (تحدد وضع DLSS)
SERIES X OUTPUT ||| دقة الإخراج لـ SERIES X
SERIES S OUTPUT ||| دقة الإخراج لـ SERIES S
Off (no DLSS) ||| إيقاف (بدون DLSS)
Off (no DLSS): 1280x720 ||| إيقاف (بدون DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (غير مدعوم على Series S)
Quality: 1280x720 ||| جودة: 1280x720
Balanced: 1113x626 ||| متوازن: 1113x626
Performance: 960x540 ||| أداء: 960x540
Ultra Performance: 640x360 ||| أداء فائق: 640x360
1920x1080 (the game's) ||| 1920x1080 (دقة اللعبة)
2560x1440 (experimental) ||| 2560x1440 (تجريبي)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (تجريبي، قد تنفد ذاكرة الكروت ذات 8 GB)
Needs DLSS on, or FSR 4 as the frame generation type. ||| يحتاج إلى تفعيل DLSS، أو اختيار FSR 4 كنوع توليد الإطارات.
Get NVIDIA DLSS files ||| الحصول على ملفات NVIDIA DLSS
Get AMD FSR files ||| الحصول على ملفات AMD FSR
Open darner-settings.txt ||| فتح darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| يحمّل الشيدرات مسبقًا مرة واحدة، لهذا التشغيل فقط، ثم يشغّل اللعبة.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| التنزيلات: كل زر يفتح نافذة تنفّذ أمر Darner (darner get-dlss أو darner get-fsr) وتبقى مفتوحة حتى تغلقها.
Pipeline / shared cache for Darner ||| كاش البايبلاين / الكاش المشترك لـ Darner
Auto Save ||| الحفظ التلقائي
Re-Save ||| إعادة الحفظ
Darner Save folder ||| مجلد حفظ Darner
VIctory Based Runners Save folder ||| مجلد حفظ المشغّلات المبنية على VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| ملفات حفظ من مجلد saves في مستودع GitHub. زر التثبيت يضع ملف الحفظ المختار في Darner أو في المشغّلات المبنية على Victory أو في كليهما.
FPS and stats position ||| موضع عدد الإطارات والإحصائيات
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| الزاوية التي يظهر فيها سطر معدل الإطارات ولوحة الإحصائيات. اختر زاوية لا تغطي عناصر اللعبة نفسها، مثل الصحة (أعلى اليسار) أو المال والذخيرة (أعلى اليمين).
Top left ||| أعلى اليسار
Top right ||| أعلى اليمين
Bottom left ||| أسفل اليسار
Bottom right ||| أسفل اليمين
Stats panel transparency ||| شفافية لوحة الإحصائيات
How see-through the stats panel is. ||| مدى شفافية لوحة الإحصائيات.
HDR (turn on Windows HDR first) ||| HDR (فعّل HDR في ويندوز أولًا)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| تشغيل: ترسم اللعبة بتقنية HDR حسب سطوع شاشتك. إيقاف: SDR كما كان سابقًا.
Map key speed ||| سرعة الأزرار في الخريطة
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| مقدار دفع الأزرار للعصا في الخريطة والقوائم، حتى يحرّك WASD التحديد ببطء أكبر. القيمة 1 هي السرعة الكاملة كما في اللعبة. لا تتغير أزرار المشي.
0.5 (default) ||| 0.5 (افتراضي)
1 (full) ||| 1 (كامل)
Skip intro videos ||| تخطي مقاطع المقدمة
On: Skips the logos and intro videos at the start. Videos during play still play. ||| تشغيل: يتخطى الشعارات ومقاطع المقدمة عند البدء. المقاطع أثناء اللعب تُعرض كالمعتاد.
Sharpen amount ||| مقدار الحدة
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| يزيد حدة الصورة التي ينتجها DLSS قبل رسم الواجهة. القيمة الأعلى أكثر حدة. يعمل فقط مع تفعيل DLSS.
Sharpener ||| أداة الحدة
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS يتبع الحواف. CAS يزيد حدة التفاصيل الدقيقة في الخامات أيضًا. CAS يعمل فقط على صورة بألوان 8-bit؛ وإلا يُستخدم NIS.
Texture LOD bias ||| انحياز مستوى تفاصيل الخامات (LOD bias)
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| انحياز لمستوى تفاصيل الخامات يُضاف إلى أدوات أخذ العينات التي تنشئها اللعبة. OFF يعني قيمة اللعبة نفسها.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SOFT
Card reads game memory ||| كرت الشاشة يقرأ ذاكرة اللعبة
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| تشغيل: يقرأ كرت الشاشة أجزاء من ذاكرة اللعبة في مكانها، لا نسخة منها. ذاكرة أقل على الجهاز. قد يكون أبطأ أو لا يعمل مع كل الكروت. إيقاف: نسخ، كما كان سابقًا.
Off (copies) ||| إيقاف (نسخ)
Part ||| جزئي
Part and buffers ||| جزئي والمخازن
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| تثبيت worldsmith.dll في:
Choose at least one runner. ||| اختر مشغّلًا واحدًا على الأقل.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| تحذير: هذا التحذير يشمل كل المودات في هذه القائمة. المودات على مسؤولية مطوّريها. راجع صفحة GitHub لكل مود بنفسك وتأكد من ثقتك به قبل تثبيته.
1. Get ReVIctory ||| 1. احصل على ReVIctory
Launch ReVIctory ||| تشغيل ReVIctory
Running... ||| قيد التشغيل...
Choose a ReVIctory release to download: ||| اختر إصدار ReVIctory الذي تريد تنزيله:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| زر التثبيت ينزّل victory.exe إلى مجلد اللعبة (المحدد في الإعدادات). «تشغيل اللعبة» يشغّله، و«إيقاف اللعبة» ينهيه.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| حدد مجلد اللعبة في الإعدادات أولًا. يُنزَّل victory.exe إليه.
Delete victory.exe in folder ||| حذف victory.exe من المجلد
Delete everything about ReVIctory ||| حذف كل ما يخص ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| نسبة العرض إلى الارتفاع (صورة Series X بدقة 1440p)
1.5. Get Community Fix ||| 1.5. احصل على إصلاح المجتمع
3. Game settings ||| 3. إعدادات اللعبة
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| رقعة/إصلاح من المجتمع لـ larp.exe، لكنه غير ضروري. عند تحديث المشغّل بالطريقة العادية، ستحتاج إلى تطبيق هذه الرقعة من جديد.
(Patch applied) ||| (تم تطبيق الرقعة)
(Not applied, but not required) ||| (غير مطبّق، لكنه غير ضروري)
Install V ||| تثبيت V
Delete Community fix ||| حذف إصلاح المجتمع
Change game folder ||| تغيير مجلد اللعبة
Change folder ||| تغيير المجلد
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| اختر مجلد اللعبة. هو نفسه مجلد اللعبة في الإعدادات، وسيُعاد كتابة game-dir.txt به.
Choose the game folder ||| اختر مجلد اللعبة
Choose a fix release (newest first): ||| اختر إصدار الإصلاح (الأحدث أولًا):
Choose a CNF release to download: ||| اختر إصدار CNF الذي تريد تنزيله:
Download the normal runner first: 1. Get the runner. ||| نزّل المشغّل العادي أولًا: 1. احصل على المشغّل.
Not applied yet. Click Install V. ||| لم يُطبَّق بعد. اضغط «تثبيت V».
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| يعيد ملف larp.exe العادي (larp-original.exe). يعمل فقط أثناء تطبيق الإصلاح.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| تعذّر فتح خيارات التشغيل ({0}). لن تُحفظ التغييرات حتى إعادة تشغيل اللانشر.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| تعذّرت قراءة خيارات التشغيل ({0}). لن تُحفظ التغييرات حتى إعادة تشغيل اللانشر.
Launch options could not be read ({0}). The file was kept as {1}. ||| تعذّرت قراءة خيارات التشغيل ({0}). تم الاحتفاظ بالملف باسم {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| ملف خيارات التشغيل كان تالفًا؛ تم الاحتفاظ به باسم {0} وإعادة كتابته.
Unknown error ||| خطأ غير معروف
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| الذاكرة
Tools ||| الأدوات
Keyboard ||| لوحة المفاتيح
Gamepad ||| يد التحكم (Gamepad)
DualSense (native) ||| DualSense (أصلي)
Left out ||| مُستبعد
Run (slower, smears) ||| تشغيل (أبطأ، يسبب تلطيخًا)
Every frame ||| كل إطار
Every 4 frames ||| كل 4 إطارات
0% (off) ||| 0% (إيقاف)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
Backups ||| النسخ الاحتياطية
Selected save ||| الحفظ المحدد
Search saves ||| البحث في الحفظات
Pick a save from the list ||| اختر حفظًا من القائمة
100% (max) ||| 100% (الأقصى)
1 (off) ||| 1 (إيقاف)
0 (off) ||| 0 (إيقاف)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| محفوظة في {0}. يقرأها FoxHound عند تشغيله. المفاتيح التي لا تعرضها هذه الصفحة تبقى كما هي.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| لا توجد إعدادات FoxHound بعد. شغّل Foxhound.exe مرة واحدة واختر مجلد اللعبة فيه؛ بعدها ستظهر هذه الإعدادات هنا.
GPU: AMD ||| كرت الشاشة: AMD
GPU: Nvidia ||| كرت الشاشة: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| تم الاحتفاظ بملف حفظك الحالي في مجلد نسخ احتياطي اسمه saves.old بجوار مجلد saves، لـ: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| تبقى هذه النسخة الاحتياطية كما هي من الآن فصاعدًا، مهما كررت التثبيت. لاستعادة ملف حفظك الحالي، اضغط «إعادة الحفظ».
VIctory Based Runners ||| المشغّلات المبنية على VIctory
There is no victory.exe to delete yet. Install the runner first. ||| لا يوجد victory.exe لحذفه بعد. ثبّت المشغّل أولًا.
{0} is not in the CNF folder. Install CNF again. ||| {0} غير موجود في مجلد CNF. ثبّت CNF من جديد.
Delete everything in the mods folder of {0}? ||| حذف كل ما في مجلد المودات لـ {0}؟
Some files could not be deleted: ||| تعذّر حذف بعض الملفات:
Frame-rate cap ||| حدّ معدل الإطارات
Upscaler ||| رافع الدقة
Upscaler mode ||| وضع رفع الدقة
Upscaler sharpening ||| حدة رفع الدقة
Frame generator ||| مولّد الإطارات
Texture detail ||| تفاصيل الخامات
Render scale (title's) ||| مقياس الرسم (الخاص باللعبة)
Temporal anti-aliasing ||| منع التعرج الزمني (TAA)
Motion blur ||| ضبابية الحركة
Motion blur limit ||| حدّ ضبابية الحركة
Motion blur scale ||| مقياس ضبابية الحركة
Gamma ||| غاما
Sync interval ||| فاصل المزامنة
Desired frame rate ||| معدل الإطارات المطلوب
Sun shadow quality ||| جودة ظلال الشمس
Global illumination quality ||| جودة الإضاءة الشاملة
Graphics quality preset ||| الإعداد المسبق لجودة الرسوميات
Lighting quality ||| جودة الإضاءة
Local shadow quality ||| جودة الظلال المحلية
Mirror quality ||| جودة المرايا
Particle quality ||| جودة الجسيمات
Reflection quality ||| جودة الانعكاسات
Subsurface scattering ||| التشتت تحت السطحي
Tessellation ||| التقسيم (Tessellation)
Texture quality ||| جودة الخامات
Volumetrics quality ||| جودة التأثيرات الحجمية
Water quality ||| جودة الماء
Asynchronous compute ||| الحوسبة غير المتزامنة
Light through thin surfaces ||| الضوء عبر الأسطح الرقيقة
Ray-tracing structure quality ||| جودة بنية تتبع الأشعة
Damage models ||| نماذج الأضرار
Decal quality ||| جودة الملصقات (Decals)
Decoration texture shift ||| إزاحة خامات الزينة
Deep surface quality ||| جودة الأسطح العميقة
Sun screen-space shadows ||| ظلال الشمس في فضاء الشاشة
Fur display quality ||| جودة عرض الفرو
Grass detail distance ||| مسافة تفاصيل العشب
Hair memory budget ||| ميزانية ذاكرة الشعر
Hair simulation quality ||| جودة محاكاة الشعر
Object detail distance ||| مسافة تفاصيل الأجسام
Texture distance, all ||| مسافة الخامات، الكل
Texture distance, high mat ||| مسافة الخامات، المواد العالية
Texture distance, medium mat ||| مسافة الخامات، المواد المتوسطة
Texture distance, low mat ||| مسافة الخامات، المواد المنخفضة
Texture distance, buildings ||| مسافة الخامات، المباني
Texture distance, objects ||| مسافة الخامات، الأجسام
Texture distance, HD models ||| مسافة الخامات، النماذج عالية الدقة
Texture distance, lone HD ||| مسافة الخامات، النماذج المنفردة عالية الدقة
Texture distance, distant ||| مسافة الخامات، البعيدة
Texture distance, far 1 ||| مسافة الخامات، بعيدة 1
Texture distance, far 2 ||| مسافة الخامات، بعيدة 2
Texture distance, far 3 ||| مسافة الخامات، بعيدة 3
Texture distance, far 4 ||| مسافة الخامات، بعيدة 4
Small object cull size ||| حجم استبعاد الأجسام الصغيرة
Texture upgrades a frame ||| ترقيات الخامات لكل إطار
Texture streaming quality ||| جودة بث الخامات
Lens flare resolution shift ||| إزاحة دقة توهج العدسة
People texture limit ||| حدّ خامات الأشخاص
People props texture limit ||| حدّ خامات إكسسوارات الأشخاص
Parallax occlusion quality ||| جودة الانسداد بالمنظور (Parallax)
Ray-traced sun shadows ||| ظلال الشمس بتتبع الأشعة
Ray-traced local shadows ||| الظلال المحلية بتتبع الأشعة
Ray-traced distant lights ||| الأضواء البعيدة بتتبع الأشعة
Ray-traced moving shadows ||| الظلال المتحركة بتتبع الأشعة
See-through shadow quality ||| جودة الظلال الشفافة
Tinted see-through shadows ||| الظلال الشفافة الملونة
Grass shadows ||| ظلال العشب
Long shadows ||| الظلال الطويلة
Particle shadows ||| ظلال الجسيمات
Soft shadows ||| الظلال الناعمة
Sharpening strength (adv.) ||| قوة الحدة (متقدم)
Screen-space samples ||| عينات فضاء الشاشة
Transfer queues ||| طوابير النقل
Tree quality ||| جودة الأشجار
Tree tessellation ||| تقسيم الأشجار (Tessellation)
Imposter quality ||| جودة النماذج البديلة (Imposters)
Vehicle detail bias ||| انحياز تفاصيل المركبات
Vehicle texture limit ||| حدّ خامات المركبات
High-detail vehicles ||| مركبات عالية التفاصيل
Volumetric lighting quality ||| جودة الإضاءة الحجمية
Volumetric full resolution ||| التأثيرات الحجمية بالدقة الكاملة
Water lighting quality ||| جودة إضاءة الماء
Water reflection width ||| عرض انعكاس الماء
Water reflection height ||| ارتفاع انعكاس الماء
Water screen-space reflection ||| انعكاسات الماء في فضاء الشاشة
Water simulation quality ||| جودة محاكاة الماء
Water wave simulation ||| محاكاة أمواج الماء
Water tessellation ||| تقسيم الماء (Tessellation)
Weapon texture limit ||| حدّ خامات الأسلحة
Height-map shadow quality ||| جودة ظلال خريطة الارتفاعات
Map multisampling ||| تنعيم الخريطة (Multisampling)
Variable-rate shading ||| التظليل متغيّر المعدل (VRS)
Time-of-day quality ||| جودة الوقت من اليوم
Texture level bias ||| انحياز مستوى الخامات
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| دقة الإخراج التي ترسم بها اللعبة: نافذتها ومخازنها الخلفية والأهداف المأخوذة من دقة الإخراج (دقة الرسم جزء منها). يُطبَّق عند التشغيل التالي (تنشئ اللعبة نافذتها ومخازنها الخلفية بهذه الدقة مرة واحدة عند البدء).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| عدد الإطارات في الثانية الذي تستهدفه اللعبة: الفاصل بين الإطارات الذي تطلبه وأصغر خطوة في ساعة اللعب. يُطبَّق فورًا.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| ما الذي يرفع دقة الصورة: NVIDIA DLSS أو AMD FSR (FSR 4 على كروت AMD التي تدعمه، وإلا FSR 3.1)، بدلًا من رافع الدقة الخاص باللعبة الذي يرسم بثلثي دقة الإخراج (إيقاف). يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| دقة الرسم أثناء رفع الدقة بـ DLSS أو FSR، كل ضلع كنسبة من دقة الإخراج: الجودة 0.667، المتوازن 0.58، الأداء 0.5، الأداء الفائق 0.333، مقرّبة لأقرب مضاعف لـ 16 بكسل. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| حدة الصورة بعد رفع الدقة: حدة FSR نفسه مع FSR، وحدة NVIDIA Image Scaling مع DLSS، ولا شيء مع رافع الدقة الخاص باللعبة. حدة اللعبة نفسها لا تعمل أبدًا مع رافع دقة. يُطبَّق فورًا.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| الصور المولَّدة بين إطارات اللعبة: صورة أو اثنتان أو ثلاث لكل إطار (من 2x إلى 4x؛ FSR يولّد صورة واحدة). يحتاج إلى رفع الدقة بـ DLSS أو FSR. يُطبَّق فورًا.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| ما الذي يولّد الصور بين إطارات اللعبة: توليد إطارات NVIDIA DLSS أو توليد إطارات AMD FSR. كلاهما يعمل مع أي من رافعي الدقة. يُطبَّق فورًا.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| يبدأ التعريف تحديث اللعبة في كل إطار في أقرب وقت ممكن قبل أن يستقبل كرت الشاشة الإطار، فتظهر استجابة يد التحكم أسرع. Boost يُبقي كرت الشاشة أيضًا على أعلى تردد له. لكروت NVIDIA. يُطبَّق فورًا.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| خامات البث أقل دقة بمستوى أو مستويين مما تطلبه اللعبة، على كل المسافات: كل مستوى أقل يوفّر نحو ثلاثة أرباع ذاكرة أقرب الخامات على كرت الشاشة. للكروت التي تمتلئ ذاكرتها (صف VRAM في اللوحة، F9). يُطبَّق فورًا.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| منع التعرج الزمني الخاص باللعبة: القيمة 0 توقفه، وما فوق 0 يشغّله (1 هي القيمة الافتراضية للعبة). يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| أطول ضبابية، أي الحد الأقصى لطول ضبابية الحركة (القيمة الافتراضية للعبة 16). يُطبَّق فورًا.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| قوة ضبابية الحركة، معامل يُضرب في طولها (القيمة الافتراضية للعبة 1). يُطبَّق فورًا.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| عدد تحديثات الشاشة لكل إطار؛ يحدد معدل الإطارات فقط عندما يكون حدّ معدل الإطارات 0. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| جودة ظلال الشمس. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| جودة الإضاءة الشاملة. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| رقم الإعداد المسبق للرسوميات في اللعبة؛ لم يُعثر على ما يقرأه. يُطبَّق فورًا.
Quality of the lighting. Takes effect at once. ||| جودة الإضاءة. يُطبَّق فورًا.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| جودة انعكاسات المرايا. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of particles. Takes effect at once. ||| جودة الجسيمات. يُطبَّق فورًا.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| جودة الانعكاسات. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| جودة التشتت تحت السطحي (البشرة وما شابهها). يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Tessellation level. Takes effect at once. ||| مستوى التقسيم (Tessellation). يُطبَّق فورًا.
Texture quality; no reader of it was found. Takes effect at once. ||| جودة الخامات؛ لم يُعثر على ما يقرأها. يُطبَّق فورًا.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| جودة التأثيرات الحجمية (الضباب، أشعة الضوء). يُطبَّق فورًا.
Quality of water. Takes effect at once. ||| جودة الماء. يُطبَّق فورًا.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| جودة الضوء عبر الأسطح الرقيقة (أوراق الشجر، القماش). يُطبَّق فورًا.
Quality of the ray-tracing structures. Takes effect at once. ||| جودة بُنى تتبع الأشعة. يُطبَّق فورًا.
Damage models of vehicles and objects. Takes effect at once. ||| نماذج الأضرار للمركبات والأجسام. يُطبَّق فورًا.
Quality of decals. Takes effect at once. ||| جودة الملصقات (Decals). يُطبَّق فورًا.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| جودة الأسطح العميقة (الثلج والطين والرمل الذي يتشكّل). يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of the sun's screen-space shadows. Takes effect at once. ||| جودة ظلال الشمس في فضاء الشاشة. يُطبَّق فورًا.
Quality of fur. Takes effect at once. ||| جودة الفرو. يُطبَّق فورًا.
Distance scale of grass detail. Takes effect at once. ||| مقياس مسافة تفاصيل العشب. يُطبَّق فورًا.
Memory budget of hair on the card. Takes effect at once. ||| ميزانية ذاكرة الشعر على كرت الشاشة. يُطبَّق فورًا.
Quality of the hair simulation. Takes effect at once. ||| جودة محاكاة الشعر. يُطبَّق فورًا.
Distance scale of object detail. Takes effect at once. ||| مقياس مسافة تفاصيل الأجسام. يُطبَّق فورًا.
Size under which small objects are not drawn. Takes effect at once. ||| الحجم الذي لا تُرسم الأجسام الصغيرة دونه. يُطبَّق فورًا.
Quality of texture streaming. Takes effect at once. ||| جودة بث الخامات. يُطبَّق فورًا.
Quality of parallax occlusion mapping. Takes effect at once. ||| جودة خرائط الانسداد بالمنظور (Parallax occlusion). يُطبَّق فورًا.
Ray-traced shadows of the sun. Takes effect at once. ||| ظلال الشمس بتتبع الأشعة. يُطبَّق فورًا.
Ray-traced shadows of local lights. Takes effect at once. ||| ظلال الأضواء المحلية بتتبع الأشعة. يُطبَّق فورًا.
Ray-traced shadows of distant lights. Takes effect at once. ||| ظلال الأضواء البعيدة بتتبع الأشعة. يُطبَّق فورًا.
Ray-traced shadows of moving objects. Takes effect at once. ||| ظلال الأجسام المتحركة بتتبع الأشعة. يُطبَّق فورًا.
Quality of shadows of see-through surfaces. Takes effect at once. ||| جودة ظلال الأسطح الشفافة. يُطبَّق فورًا.
Tinted shadows of see-through surfaces. Takes effect at once. ||| ظلال ملونة للأسطح الشفافة. يُطبَّق فورًا.
Quality of grass shadows. Takes effect at once. ||| جودة ظلال العشب. يُطبَّق فورًا.
Long shadows. Takes effect at once. ||| الظلال الطويلة. يُطبَّق فورًا.
Shadows of particles. Takes effect at once. ||| ظلال الجسيمات. يُطبَّق فورًا.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| الظلال الناعمة. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| عينات الانعكاسات والانسداد في فضاء الشاشة. يُطبَّق فورًا.
Quality of trees. Takes effect at once. ||| جودة الأشجار. يُطبَّق فورًا.
Tessellation of trees. Takes effect at once. ||| تقسيم الأشجار (Tessellation). يُطبَّق فورًا.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| جودة النماذج البديلة (بدائل مسطحة للأجسام البعيدة). يُطبَّق فورًا.
Detail bias of vehicles. Takes effect at once. ||| انحياز تفاصيل المركبات. يُطبَّق فورًا.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| جودة إضاءة التأثيرات الحجمية. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| جودة إضاءة الماء. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Width of the water reflection. Takes effect at once. ||| عرض انعكاس الماء. يُطبَّق فورًا.
Height of the water reflection. Takes effect at once. ||| ارتفاع انعكاس الماء. يُطبَّق فورًا.
Screen-space reflections on water. Takes effect at once. ||| انعكاسات فضاء الشاشة على الماء. يُطبَّق فورًا.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| جودة محاكاة الماء. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of the water surface wave simulation. Takes effect at once. ||| جودة محاكاة أمواج سطح الماء. يُطبَّق فورًا.
Tessellation of water. Takes effect at once. ||| تقسيم الماء (Tessellation). يُطبَّق فورًا.
Quality of the world height-map shadows. Takes effect at once. ||| جودة ظلال خريطة ارتفاعات العالم. يُطبَّق فورًا.
Multisampling of the map. Takes effect at once. ||| تنعيم الخريطة (Multisampling). يُطبَّق فورًا.
Variable-rate shading. Takes effect at once. ||| التظليل متغيّر المعدل (VRS). يُطبَّق فورًا.
Quality of the time-of-day effects. Takes effect at once. ||| جودة تأثيرات الوقت من اليوم. يُطبَّق فورًا.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| انحياز مستوى الخامات يُضاف يدويًا (أقل من 0 أكثر حدة، وأعلى من 0 أكثر ضبابية). يُطبَّق فورًا.
Screen effects ||| تأثيرات الشاشة
Vignette ||| التظليل الجانبي (Vignette)
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| التظليل الجانبي للصورة نفسها. الإيقاف يزيله. التشغيل هو إعداد اللعبة الأصلي. يحتاج إلى إعادة تشغيل.
Aim and speed vignette ||| التظليل الجانبي عند التصويب والسرعة
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| التظليل الجانبي الأغمق عند التصويب أو التحرك بسرعة. الإيقاف يزيله؛ ويبقى قياس التعريض حينها كما هو في تلك اللحظات. التشغيل هو إعداد اللعبة الأصلي. يحتاج إلى إعادة تشغيل.
Dark screen edges ||| حواف الشاشة الداكنة
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| التعتيم في الأعلى والأسفل والجوانب. الإيقاف يزيله. التشغيل هو إعداد اللعبة الأصلي. يحتاج إلى إعادة تشغيل.
Screen overlay ||| طبقة الشاشة
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| الخامة التي تغطي الصورة بملء الشاشة. الإيقاف يزيلها. التشغيل هو إعداد اللعبة الأصلي. يحتاج إلى إعادة تشغيل.
Lens flare ||| توهج العدسة
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| توهج العدسة. الإيقاف يزيله. يعدّل ملف التشغيل للإصدار 1.0.2.1؛ ولا يمس أي بناء آخر. التشغيل هو إعداد اللعبة الأصلي. يحتاج إلى إعادة تشغيل.
Depth of field ||| عمق الميدان
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| ضبابية ما هو أقرب أو أبعد من نقطة التركيز. الإيقاف يزيلها. التشغيل هو إعداد اللعبة الأصلي. يحتاج إلى إعادة تشغيل.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| تتبع الأشعة الخاص باللعبة: الإضاءة والظلال والانعكاسات. إيقاف: يحل تقدير الإضاءة محله. برمجي: تتبع الأشعة الخاص باللعبة، أبطأ ويحتاج ذاكرة أكبر في كرت الشاشة. عتادي: تعمل الأشعة على أنوية تتبع الأشعة في كرت الشاشة. تجريبي.
Hardware ||| عتادي
Software ||| برمجي
Installing {0}... ||| جارٍ تثبيت {0}...
{0} = {1} written to settings.ini. ||| تمت كتابة {0} = {1} في settings.ini.
Installed for: {0} ||| مثبّت لـ: {0}
Update available: {0} ||| يتوفر تحديث: {0}
Latest version: {0} ||| أحدث إصدار: {0}
Up to date ({0}). ||| محدَّث ({0}).
Installed: {0}. Update available: {1}. ||| مثبّت: {0}. يتوفر تحديث: {1}.
Installed: {0} (up to date). ||| مثبّت: {0} (محدَّث).
Latest release: {0}. Click Install to download it. ||| أحدث إصدار: {0}. اضغط «تثبيت» لتنزيله.
Input: {0} ||| الإدخال: {0}
Output: {0} ||| الإخراج: {0}
■  Stop Game ||| ■  إيقاف اللعبة
Updated ||| تم التحديث
Updated: {0} ||| تم التحديث: {0}
1 level down ||| أقل بمستوى واحد
2 levels down ||| أقل بمستويين
boost ||| boost
full ||| كامل
ultra ||| فائق
{0}  (experimental) ||| {0}  (تجريبي)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| تم المسح. أزرار هذا المشغّل المخصص معطّلة حتى يتم تعيين رابط GitHub.
Saved: {0} ||| تم الحفظ: {0}
This runner has no console selection. ||| لا يوجد اختيار للكونسول في هذا المشغّل.
the latest release has no darner.exe. ||| أحدث إصدار لا يحتوي على darner.exe.
the latest release has no {0}. ||| أحدث إصدار لا يحتوي على {0}.
the latest release has no {0}. Use the Releases page. ||| أحدث إصدار لا يحتوي على {0}. استخدم صفحة الإصدارات.
Foxhound.exe was not found in the zip. ||| لم يُعثر على Foxhound.exe داخل الملف المضغوط.
Installed in {0} ||| مثبّت في {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| الإصدار المثبّت غير معروف. أحدث إصدار: {0}. اضغط «تثبيت» للحصول عليه.
Add variable ||| إضافة متغيّر
No GitHub URL set yet. Set it in Custom Runners above. ||| لم يتم تعيين رابط GitHub بعد. عيّنه من «المشغّلات المخصصة» أعلاه.
Exe runs ||| يعمل ملف التشغيل
First frame ||| أول إطار
Main menu ||| القائمة الرئيسية
In the world ||| داخل العالم
Playable ||| قابلة للعب
Complete ||| مكتملة
Groundwork ||| الأساسيات
RT on ||| تتبع الأشعة مفعّل
RT off ||| تتبع الأشعة متوقف
{n0} testers · {n1} with evidence ||| {n0} مختبِر · {n1} مع إثبات
All files ||| كل الملفات
1080p class: Series S (lightest) ||| فئة 1080p: Series S (الأخف)
1440p: Series X (tested) ||| 1440p: Series X (تم اختباره)
4K: Series X profile ||| 4K: ملف Series X
Fullscreen (borderless) ||| ملء الشاشة (بلا إطار)
Borderless window ||| نافذة بلا إطار
Window with a title bar ||| نافذة بشريط عنوان
30 fps (the title's own) ||| 30 fps (الخاص باللعبة)
60 fps (experimental) ||| 60 fps (تجريبي)
Detail on demand ||| التفاصيل عند الطلب
All detail loaded ||| تحميل كل التفاصيل
Normal ||| عادي
Above normal ||| أعلى من العادي
Profile 1 ||| الملف 1
Profile 2 ||| الملف 2
Profile 3 ||| الملف 3
Profile 4 ||| الملف 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| دقة الرسم الخاصة باللعبة كنسبة من دقة الإخراج؛ أثناء رفع الدقة بـ DLSS أو FSR تُستخدم دقتهما بدلًا منها. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| جودة ظلال الأضواء المحلية. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| يسمح للعبة بتنفيذ العمل على طابور الحوسبة غير المتزامنة. يُطبَّق فورًا.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| دقة خامات الزينة، كإزاحة تخفيض بقوى العدد 2. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Texture detail distance scale, all textures. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، كل الخامات. يُطبَّق فورًا.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، المواد عالية التفاصيل. يُطبَّق فورًا.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، المواد متوسطة التفاصيل. يُطبَّق فورًا.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، المواد منخفضة التفاصيل. يُطبَّق فورًا.
Texture detail distance scale, buildings. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، المباني. يُطبَّق فورًا.
Texture detail distance scale, objects. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، الأجسام. يُطبَّق فورًا.
Texture detail distance scale, high-detail models. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج عالية التفاصيل. يُطبَّق فورًا.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج عالية التفاصيل بلا عنصر أب. يُطبَّق فورًا.
Texture detail distance scale, distant models. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج البعيدة. يُطبَّق فورًا.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج البعيدة، المستوى 1. يُطبَّق فورًا.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج البعيدة، المستوى 2. يُطبَّق فورًا.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج البعيدة، المستوى 3. يُطبَّق فورًا.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| مقياس مسافة تفاصيل الخامات، النماذج البعيدة، المستوى 4. يُطبَّق فورًا.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| أقصى عدد من ترقيات تفاصيل الخامات التي ينفذها نظام البث في كل إطار. يُطبَّق فورًا.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| دقة توهج العدسة، كقسمة على الشاشة بقوى العدد 2. يُطبَّق فورًا.
Highest texture quality of people. Takes effect at once. ||| أعلى جودة لخامات الأشخاص. يُطبَّق فورًا.
Highest texture quality of people's props. Takes effect at once. ||| أعلى جودة لخامات إكسسوارات الأشخاص. يُطبَّق فورًا.
Lets the title use its transfer queues. Takes effect at once. ||| يسمح للعبة باستخدام طوابير النقل. يُطبَّق فورًا.
Highest texture quality of vehicles. Takes effect at once. ||| أعلى جودة لخامات المركبات. يُطبَّق فورًا.
Vehicles in high detail at once. Takes effect at once. ||| عدد المركبات عالية التفاصيل في الوقت نفسه. يُطبَّق فورًا.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| تتبع التأثيرات الحجمية بدقة غير مقيّدة. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
Highest texture quality of weapons. Takes effect at once. ||| أعلى جودة لخامات الأسلحة. يُطبَّق فورًا.
  by ReTerryDavis |||   بواسطة ReTerryDavis
  by readmet3xt-lab |||   بواسطة readmet3xt-lab
  by recklessfish |||   بواسطة recklessfish
Top 10 of The race, from  ||| أفضل 10 في السباق، من 
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| ضبابية الحركة الخاصة باللعبة. يُطبَّق فورًا: تعيد اللعبة إنشاء موارد الرسم الخاصة بها.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| غاما الصورة، 2.4 عند القيمة الافتراضية للعبة 15 (gamma x 0.0533 + 1.6). يُطبَّق فورًا.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| معدل إطارات تحتفظ به اللعبة بجانب الحد؛ لم يُعثر على ما يقرأه. يُطبَّق فورًا.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| قوة حدة ثانية، من الجزء المتقدم؛ لم يُعثر على ما يقرأها. يُطبَّق فورًا.
Installed in {0} (release {1}) ||| مثبّت في {0} (الإصدار {1})
Only Install "Update" if you have a full build! ||| لا تثبّت «Update» إلا إذا كان لديك بناء كامل!
Export/Import Save ||| تصدير/استيراد الحفظ
Export Save ||| تصدير الحفظ
Import Save ||| استيراد الحفظ
Choose the runner whose save you want to export. ||| اختر المشغّل الذي تريد تصدير ملف حفظه.
No installed runner has a saves folder yet. ||| لا يوجد مشغّل مثبّت لديه مجلد saves بعد.
Exported {0}. ||| تم تصدير {0}.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| لا تختر مجلدًا فرعيًا أو مجلدًا أبًا لمجلد saves. يجب أن تختار مجلد saves نفسه.
Name this save ||| تسمية هذا الحفظ
Give the save a name: ||| أدخل اسمًا للحفظ:
A save with this name already exists. ||| يوجد حفظ بهذا الاسم بالفعل.
Imported {0}. ||| تم استيراد {0}.
Export failed: {0} ||| فشل التصدير: {0}
Import failed: {0} ||| فشل الاستيراد: {0}
The folder must be named "saves". Choose the saves folder itself. ||| يجب أن يكون اسم المجلد "saves". اختر مجلد saves نفسه.
The name contains characters that are not allowed in a file name. ||| الاسم يحتوي على أحرف غير مسموح بها في أسماء الملفات.
Choose folder ||| اختيار مجلد
MFG Unlocker for Nvidia ||| MFG Unlocker لكروت Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| يفتح ميزة توليد الإطارات المتعدد (Multi Frame Generation) لكروت Nvidia. لا يعمل على كروت AMD!
Install MFG Unlocker into: ||| تثبيت MFG Unlocker في:
Could not read the MFG Unlocker release page: {0} ||| تعذّرت قراءة صفحة إصدار MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| أحدث إصدار لا يحتوي على ملف MFGUnlocker مضغوط.
Could not read the MFG Unlocker releases: {0} ||| تعذّرت قراءة إصدارات MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| لم يُعثر على إصدار من MFG Unlocker يحتوي على ملف مضغوط.
Choose an MFG Unlocker version to download: ||| اختر إصدار MFG Unlocker الذي تريد تنزيله:
Install an older MFG Unlocker ||| تثبيت إصدار أقدم من MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| حذف MFGUnlocker.dll من: {0}؟ لن تُمس المودات الأخرى.
Could not install MFG Unlocker: {0} ||| تعذّر تثبيت MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| الملف المضغوط لا يحتوي على MFGUnlocker.dll.
(newest) ||| (الأحدث)
Pipeline / shared cache for CNF ||| كاش البايبلاين / الكاش المشترك لـ CNF
Pipeline / shared cache for Original CNF ||| كاش البايبلاين / الكاش المشترك لـ CNF الأصلي
Pipeline / shared cache for Larpcity ||| كاش البايبلاين / الكاش المشترك لـ Larpcity
Pipeline / shared cache for Larp-AMD ||| كاش البايبلاين / الكاش المشترك لـ Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| اعرض حالتك في Americas Launcher على Discord أثناء فتح اللانشر.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| اعرض اسم البناء النشط على Discord أثناء تشغيل اللعبة. أوقف هذا الخيار لعرض GTA VI فقط.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| إذا ظهر تحذير من أمن Windows بشأن Original CNF، فأبقِ الملف محظورًا. تحقق من مصدر التنزيل واطلب من القائمين على المشغّل مراجعة التحذير قبل تشغيله.
Mods for CNF may not work yet. This has not been tested. ||| قد لا تعمل مودات CNF بعد. لم يتم اختبار ذلك.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| ‎%LOCALAPPDATA%\CNF-Larp\mods‎. ينشئه اللانشر إذا لم يكن موجودًا. لا يمكن تغيير المجلد من هنا.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| لم يُعثر عليه بعد. شغّل CNF مرة واحدة حتى يُنشأ مجلد ‎data\TITLE_ID\saves‎ الخاص به، ثم اضغط «تحديث».
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| لم يُعثر عليه بعد. شغّل CNF مرة واحدة حتى يُنشأ مجلد ‎data\TITLE_ID‎ الخاص به، ثم افتح هذه الصفحة مجددًا.
Play Series S ||| العب Series S
Play Series X ||| العب Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| روابط GitHub للمشغّلات موجودة هنا. اضغط على أي مشغّل لفتح صفحته في المتصفح.
Which runner's saves do you want to bring back? ||| ملفات حفظ أي مشغّل تريد استعادتها؟
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| لا توجد نسخة احتياطية saves.old لاستعادتها بعد. تُنشأ نسخة احتياطية في أول مرة تضغط فيها «تثبيت».
Restore the original saves for {0}? ||| هل تريد استعادة ملفات الحفظ الأصلية لـ {0}؟
The oldest backup is from {0}. ||| يعود تاريخ أقدم نسخة احتياطية إلى {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| ستُنقل ملفات الحفظ الحالية إلى saves.replaced وستحلّ محل أي نسخة سابقة هناك.
Re-Saved: {0}. ||| تمت إعادة الحفظ: {0}.
Installed {0} into {1}. ||| تم تثبيت {0} في {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| شغّل {0} مرة واحدة أولًا حتى يُنشأ مجلد الحفظ الخاص به (‎data\<TITLE_ID>\saves‎). لم يتم تثبيت أي شيء هناك.
Choose a save in the list first. ||| اختر ملف حفظ من القائمة أولًا.
Loading saves... ||| جارٍ تحميل ملفات الحفظ...
No saves in the list yet. ||| لا توجد ملفات حفظ في القائمة بعد.
Wait until CNF has finished. ||| انتظر حتى ينتهي CNF.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| حدد مجلد اللعبة في الإعدادات أولًا. تُكتب game-dir.txt به.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| زر التثبيت ينزّل larp.zip ويفك ضغطه ويكتب game-dir.txt بمجلد اللعبة الخاص بك. زر اللعب يشغّل series-s.cmd أو series-x.cmd.
Downloads the newest larp.zip. ||| ينزّل أحدث larp.zip.
Different build ||| إصدار مختلف
Installed build: {0}. Use Install to switch to {1}. ||| الإصدار المثبّت: {0}. اضغط «تثبيت» للتبديل إلى {1}.
Install save ||| تثبيت الحفظ
(applied) ||| (مطبّق)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| سيؤدي هذا إلى حذف victory.exe والمجلد {0} بالكامل، بما فيه إعداداته والكاش وملفات الحفظ. هل تريد المتابعة؟
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| سيؤدي هذا إلى حذف darner.exe والمجلد {0} بالكامل، بما فيه إعداداته والكاش وملفات NVIDIA وأي ملفات حفظ لـ Darner. هل تريد المتابعة؟
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| حذف ViceX-Darner (vicex.dll ومجلد vicex) من: {0}؟ لن تُمس المودات الأخرى.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| حذف worldsmith.dll من: {0}؟ لن تُمس المودات الأخرى.
Could not check for updates (offline?). ||| تعذّر البحث عن تحديثات (لا يوجد اتصال؟).
Could not check the release page: {0} ||| تعذّر التحقق من صفحة الإصدار: {0}
Could not delete everything about ReVIctory: {0} ||| تعذّر حذف كل ما يخص ReVIctory: {0}
Could not delete everything about darner: {0} ||| تعذّر حذف كل ما يخص darner: {0}
Could not delete everything: {0} ||| تعذّر حذف كل شيء: {0}
Could not delete victory.exe: {0} ||| تعذّر حذف victory.exe: {0}
Could not install ViceX-Darner: {0} ||| تعذّر تثبيت ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| تعذّر تثبيت World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| تعذّر تحميل إصدارات CNF: {0}
Could not load the ReVIctory releases: {0} ||| تعذّر تحميل إصدارات ReVIctory: {0}
Could not load the fix releases: {0} ||| تعذّر تحميل إصدارات الإصلاح: {0}
Could not load the other releases from the release page: {0} ||| تعذّر تحميل الإصدارات الأخرى من صفحة الإصدار: {0}
Could not load the saves list: {0} ||| تعذّر تحميل قائمة ملفات الحفظ: {0}
Could not make the saves.old backup: {0} ||| تعذّر إنشاء النسخة الاحتياطية saves.old: {0}
Could not open the file: {0} ||| تعذّر فتح الملف: {0}
Could not read the CNF release page: {0} ||| تعذّرت قراءة صفحة إصدار CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| تعذّرت قراءة صفحة إصدار ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| تعذّرت قراءة صفحة إصدار World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| تعذّرت قراءة إصدارات الإصلاح: {0}
Could not start Foxhound.exe: {0} ||| تعذّر تشغيل Foxhound.exe: {0}
Could not start darner.exe: {0} ||| تعذّر تشغيل darner.exe: {0}
Re-Save failed: {0} ||| فشلت إعادة الحفظ: {0}
Failed to delete Darner cache: {0} ||| فشل حذف كاش Darner: {0}
Failed to delete the CNF cache: {0} ||| فشل حذف كاش CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| تُكتب التغييرات في {0} فورًا. بعضها يُطبَّق عند التشغيل التالي.
Not written: {0} ||| لم تُكتب: {0}
Install failed (is the game still running?): {0} ||| فشل التثبيت (هل اللعبة لا تزال قيد التشغيل؟): {0}
Delete failed (is the game still running?): {0} ||| فشل الحذف (هل اللعبة لا تزال قيد التشغيل؟): {0}
Downloading larp.zip... ||| جارٍ تنزيل larp.zip...
Downloading victory.exe... ||| جارٍ تنزيل victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| ينزّل أحدث leila.exe إلى المجلد الذي تختاره.
Downloads the newest victory.exe. ||| ينزّل أحدث victory.exe.
Deletes the victory.exe in the game folder. ||| يحذف victory.exe الموجود في مجلد اللعبة.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| يحذف victory.exe ومجلد revictory في %LOCALAPPDATA% (الإعدادات، الكاش، ملفات الحفظ).
Install darner.exe first (Install last or Install old). ||| ثبّت darner.exe أولًا («تثبيت الأحدث» أو «تثبيت إصدار قديم»).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| «تثبيت الأحدث» ينزّل أحدث victory.exe. «تثبيت إصدار قديم» يتيح لك اختيار أي إصدار.
No Windows fix was found in the releases. ||| لم يُعثر على إصلاح لويندوز في الإصدارات.
No darner.exe is in that folder yet. Click Install to download it there. ||| لا يوجد darner.exe في ذلك المجلد بعد. اضغط «تثبيت» لتنزيله هناك.
No releases with a larp.zip were found. ||| لم يُعثر على إصدارات تحتوي على larp.zip.
No releases with a leila.exe were found. ||| لم يُعثر على إصدارات تحتوي على leila.exe.
No releases with a victory.exe were found. ||| لم يُعثر على إصدارات تحتوي على victory.exe.
Open Release ||| فتح الإصدار
Open this build's test report on portwatch-vi.xyz ||| افتح تقرير اختبار هذا البناء على portwatch-vi.xyz
Open this project's repository ||| افتح مستودع هذا المشروع
Opens portwatch-vi.xyz in your browser to report a test. ||| يفتح portwatch-vi.xyz في المتصفح للإبلاغ عن تجربة.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| اختر ملف victory.exe وضعته بنفسك. يُعامل كأنه تم تنزيله، ويظهر إصداره كغير معروف إذا لم يطابق أي إصدار.
Pick an earlier release of leila.exe. ||| اختر إصدارًا سابقًا من leila.exe.
Pick any ReVIctory release. ||| اختر أي إصدار من ReVIctory.
Pick any release. ||| اختر أي إصدار.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| اختر المجلد الذي يوجد فيه darner.exe (المجلد الذي يحتوي على ملف تشغيل اللعبة). لن يتم تنزيل أي شيء.
Stop the game before deleting ReVIctory. ||| أوقف اللعبة قبل حذف ReVIctory.
Stop the game before deleting victory.exe. ||| أوقف اللعبة قبل حذف victory.exe.
The file must be victory.exe. ||| يجب أن يكون الملف victory.exe.
Wait until victory.exe has finished. ||| انتظر حتى ينتهي victory.exe.
Choose the victory.exe you added yourself ||| اختر ملف victory.exe الذي أضفته بنفسك
Checking victory.exe against all releases... ||| جارٍ مطابقة victory.exe مع كل الإصدارات...
Choose a release of leila.exe to download: ||| اختر إصدار leila.exe الذي تريد تنزيله:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| اختر مجلد leila.exe (يُعِدّ Leila مجلد اللعبة الخاص به عند أول تشغيل)
Closest effort to playable ||| أقرب محاولة إلى قابلية اللعب
CNF Mods Folder ||| مجلد مودات CNF
CNF Save folder ||| مجلد حفظ CNF
Install "{0}" into: ||| تثبيت "{0}" في:
Top 10 of The race, from ||| أفضل 10 في السباق، من
The options of the game's F10 menu. Each change is written to settings.ini. ||| خيارات قائمة F10 في اللعبة. كل تغيير يُكتب في settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 يعرض لوحة الأداء (معدل الإطارات وزمنها، الذاكرة)؛ وF10 يعرض قائمة الإعدادات: رافع الدقة (DLSS أو FSR) مع وضعه وحدّته، وتوليد الإطارات (عبر DLSS أو FSR) وReflex، وتُحفظ للتشغيل التالي.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| عند أول تشغيل فقط: يبني CNF الشيدرات — قد يستغرق ذلك عشرات الدقائق (أُبلغ عن نحو 30–40 دقيقة على كرت بذاكرة 16 GB)؛ التحميل بطيء، فلا تغلقه. إذا بقيت الشاشة رمادية/متوقفة بعد البناء، اضغط Enter مرة واحدة في نافذة اللعبة.
FSR 4 (experimental) ||| FSR 4 (تجريبي)
Graphical fidelity ||| جودة الرسوميات
Memory use ||| استهلاك الذاكرة
GPU: N/A ||| كرت الشاشة: غير متاح
Game executable (*.exe) ||| ملف تشغيل اللعبة (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} يرسم بدقة الإدخال ويرفعها إلى دقة الإخراج.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} يرسم بهذه الدقة ويرفعها إلى 1080p.
by {0} ||| بواسطة {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| ملف darner-settings.txt غير موجود بعد. شغّل Darner مرة واحدة: ستنشئه اللعبة.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| تعذّر الاتصال بـ git.gtahub.st. قد يكون الموقع محظورًا على شبكتك أو غير متاح مؤقتًا. تحقق من اتصالك بالإنترنت (أو جرّب شبكة أخرى)، ثم حاول مجددًا.
Check manually added CNF ||| التحقق من CNF أُضيف يدويًا
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| اختر مجلد CNF-Larp وضعته بنفسك. ستستخدم التحديثات والكاش المشترك وملفات الحفظ ذلك المجلد.
Move CNF folder ||| نقل مجلد CNF
Larpcity (Community) ||| Larpcity (المجتمع)
Downloads the newest worldsmith.dll. ||| ينزّل أحدث worldsmith.dll.
Original CNF Mods Folder ||| مجلد مودات CNF الأصلي
Mods for Original CNF do not work yet. This has not been tested. ||| مودات CNF الأصلي لا تعمل بعد. لم يتم اختبار ذلك.
Larpcity (Community) Mods Folder ||| مجلد مودات Larpcity (المجتمع)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| مجلد المودات داخل مجلد CNF-Larp الخاص بالمجتمع. ينشئه اللانشر إذا لم يكن موجودًا. لا يمكن تغيير المجلد من هنا.
Larp-AMD Mods Folder ||| مجلد مودات Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| مجلد المودات داخل مجلد Larp-AMD. ينشئه اللانشر إذا لم يكن موجودًا. لا يمكن تغيير المجلد من هنا.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| يثبّت worldsmith.dll في المشغّلات التي تختارها: Darner والمشغّلات المبنية على VIctory وVodka وCNF-Larp الخاص بالمجتمع وLarp-AMD. لا يشمل CNF الأصلي.
Choose a World Smith Trainer VI version to download: ||| اختر إصدار World Smith Trainer VI الذي تريد تنزيله:
Install an older World Smith Trainer VI ||| تثبيت إصدار أقدم من World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| تعذّرت قراءة إصدارات World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| لم يُعثر على إصدار من World Smith Trainer VI يحتوي على worldsmith.dll.
•  Larpcity (Community) ||| •  Larpcity (المجتمع)
•  Original CNF ||| •  CNF الأصلي
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| مجلد حفظ CNF الأصلي
Larpcity (Community) save folder ||| مجلد حفظ Larpcity (المجتمع)
Phone photos ||| صور الهاتف
Export PNG ||| تصدير PNG
No phone photos found. Choose the game's storage folder. ||| لم يتم العثور على صور للهاتف. اختر مجلد storage للعبة.
Cannot read this folder. Choose the game's storage folder. ||| تعذرت قراءة هذا المجلد. اختر مجلد storage للعبة.
Cannot read this photo. Try another file or refresh. ||| تعذرت قراءة الصورة. جرّب ملفًا آخر أو حدّث القائمة.
Could not export. Choose a new PNG file name. ||| تعذر التصدير. اختر اسمًا جديدًا لملف PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| قد تتجاهل اللعبة الملفات الموجودة في مجلد saves المتداخل. أنشئ نسخة احتياطية من المجلدين قبل إجراء أي تغييرات.
Gimzzy save folder ||| مجلد حفظ Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| لم يُعثر عليه بعد. شغّل Gimzzy مرة واحدة حتى يُنشأ مجلد ‎data\TITLE_ID\saves‎ الخاص به، ثم اضغط «تحديث».
Achievements ||| الإنجازات
Only IDs and progress recorded on this PC are available. ||| لا تتوفر سوى المعرّفات ونسب التقدّم المسجّلة على هذا الكمبيوتر.
Recorded {0} · Completed {1} ||| المسجّلة {0} · المكتملة {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| لا يوجد تقدّم محلي بعد. لا يسجّل LarpCity الإصدار 1.3.1 والإصدارات الأقدم الإنجازات.
Some records could not be read. Check the data folder and refresh. ||| تعذّرت قراءة بعض السجلات. تحقّق من مجلد البيانات وحدّث القائمة.
Choose data folder ||| اختيار مجلد البيانات
Larp-AMD save folder ||| مجلد حفظ Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا في مجلد CNF-Larp-Community: ‎data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا في مجلد CNF-Larp-AMD: ‎data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| زر التثبيت ينزّل الإصدار المضغوط من ‎github.com/iceboerg00‎/larp-amd‎، ثم يشغّل configure.cmd في السجل أدناه. زر اللعب يشغّل series-s.cmd أو series-x.cmd.
Original CNF ||| CNF الأصلي
original CNF build ||| بناء CNF الأصلي
Community CNF-Larp ||| CNF-Larp الخاص بالمجتمع
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp من المجتمع لكروت AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| زر التثبيت ينزّل إصدار nvidia-FULL أو amd-FULL من ‎github.com/larpcity/larp‎، ثم يشغّل configure.cmd في السجل أدناه. زر اللعب يشغّل series-s.cmd أو series-x.cmd.
Broken for now. It will be fixed later. ||| معطّل حاليًا. سيتم إصلاحه لاحقًا.
Please continue from the log below. ||| يرجى المتابعة من السجل أدناه.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| زر التثبيت ينزّل larp.zip ويفك ضغطه ثم يشغّل configure.cmd في السجل أدناه. زر اللعب يشغّل series-s.cmd أو series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| حدد مجلد اللعبة في الإعدادات أولًا. يسأل configure.cmd عنه في أول سؤال.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| نزّله يدويًا وأعدّه باختيار مجلد CNF من أيقونة الترس في أعلى الصفحة.
(please extract the file from the zip) ||| (يرجى فك ضغط الملف من الملف المضغوط)
Set default folder ||| تعيين المجلد الافتراضي
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| استخدام مجلد CNF-Larp القياسي في AppData مجددًا. لا يتم نقل الملفات.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| نقل مجلد CNF-Larp بالكامل إلى مكان آخر. ستستخدم التحديثات والكاش المشترك وملفات الحفظ المكان الجديد.
Choose the CNF-Larp folder ||| اختر مجلد CNF-Larp
Choose where to move CNF-Larp ||| اختر المكان الذي تريد نقل CNF-Larp إليه
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| لا يبدو أن هذا المجلد هو CNF-Larp. اختر المجلد الذي يحتوي على ‎bin\larp.exe‎ أو series-s.cmd أو series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| سيُنقل مجلد CNF-Larp إلى مكان جديد. قد يؤدي نقله إلى تعطيل إعدادات النظام التي تشير إلى المجلد القديم، مثل الاختصارات أو الروابط. هل تريد المتابعة بحذر؟
CNF is not installed here, so there is nothing to move. ||| CNF غير مثبّت هنا، لذا لا يوجد ما يُنقل.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| يوجد مجلد باسم CNF-Larp بالفعل في {0}. اختر مكانًا آخر.
Could not move CNF-Larp: {0} ||| تعذّر نقل CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| تم نقل CNF-Larp إلى: {0}
Pick a place outside the CNF-Larp folder. ||| اختر مكانًا خارج مجلد CNF-Larp.
Preparing the move... ||| جارٍ التحضير للنقل...
Moving CNF-Larp: {0}% ({1} of {2}) ||| جارٍ نقل CNF-Larp: {0}% ({1} من {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا في مجلد CNF-Larp: ‎data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| مجلد المودات داخل مجلد CNF-Larp. ينشئه اللانشر إذا لم يكن موجودًا. لا يمكن تغيير المجلد من هنا.
Export/Import ▾ ||| تصدير/استيراد ▾
Export a save from this PC into a local zip, or import one back. ||| صدّر ملف حفظ من هذا الجهاز إلى ملف مضغوط محلي، أو استورده مجددًا.
Data is fetched live from ||| تُجلب البيانات مباشرةً من
A new release is available ({0} -> {1}). Click Install to update. ||| يتوفر إصدار جديد ({0} -> {1}). اضغط «تثبيت» للتحديث.
by ReTerryDavis ||| بواسطة ReTerryDavis
by TrustNo1-Coder ||| بواسطة TrustNo1-Coder
by recklessfish ||| بواسطة recklessfish
by readmet3xt-lab ||| بواسطة readmet3xt-lab
%LocalAppData%\CNF-Larp\cache ||| ‎%LocalAppData%\CNF-Larp\cache‎
Please select the required information from the log. ||| يرجى اختيار المعلومات المطلوبة من السجل.
Choose the Game Folder and the Game Executable in Settings first. ||| اختر مجلد اللعبة وملف تشغيل اللعبة من الإعدادات أولًا.
A folder named {0} already exists in {1}. Pick another place. ||| يوجد مجلد باسم {0} بالفعل في {1}. اختر مكانًا آخر.
Could not rename the folder to CNF-Larp: {0} ||| تعذّرت إعادة تسمية المجلد إلى CNF-Larp: {0}
Setup completed. ||| اكتمل الإعداد.
Failed to delete the {0} cache: {1} ||| فشل حذف كاش {0}: {1}
Wait until the CNF runner has finished, then delete it. ||| انتظر حتى ينتهي مشغّل CNF، ثم احذفه.
A folder named CNF-Larp already exists in {0}. Rename or move it first. ||| يوجد مجلد باسم CNF-Larp بالفعل في {0}. أعد تسميته أو انقله أولًا.
CNF-Larp was copied to {0}, and CNF now uses that folder. {1} ||| تم نسخ CNF-Larp إلى {0}، وأصبح CNF يستخدم ذلك المجلد. {1}
Delete {0}? Its whole folder is removed, including everything saved in it. ||| حذف {0}؟ سيُزال مجلده بالكامل، بما فيه كل ما حُفظ داخله.
%LocalAppData%\darner\cache ||| ‎%LocalAppData%\darner\cache‎
Add local folder ||| إضافة مجلد محلي
CNF-Larp was copied to  ||| تم نسخ CNF-Larp إلى 
Change Console ||| تغيير الكونسول
Controller Navigation: OFF ||| التنقل بيد التحكم: إيقاف
Controller Navigation: ON ||| التنقل بيد التحكم: تشغيل
Cool Start failed:  ||| فشلت البداية النظيفة: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| ستحذف «البداية النظيفة» كل المشغّلات المثبّتة (Victory / XCL) وكاش البايبلاين/الشيدرات، وتعيد ضبط ملفات Americas Launcher المحلية.\n\nهل أنت متأكد أنك تريد البدء من جديد؟
Could not check the release page:  ||| تعذّر التحقق من صفحة الإصدار: 
Could not delete darner.exe:  ||| تعذّر حذف darner.exe: 
Could not delete everything about ReVIctory:  ||| تعذّر حذف كل ما يخص ReVIctory: 
Could not delete everything about darner:  ||| تعذّر حذف كل ما يخص darner: 
Could not delete everything:  ||| تعذّر حذف كل شيء: 
Could not delete the save: {0} ||| تعذّر حذف ملف الحفظ: {0}
Could not delete victory.exe:  ||| تعذّر حذف victory.exe: 
Could not install World Smith Trainer VI:  ||| تعذّر تثبيت World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| تعذّر تحميل الإصدارات الأخرى من صفحة الإصدار: 
Could not make the saves.old backup:  ||| تعذّر إنشاء النسخة الاحتياطية saves.old: 
Could not move CNF-Larp:  ||| تعذّر نقل CNF-Larp: 
Could not move everything:  ||| تعذّر نقل كل شيء: 
Could not move the file:  ||| تعذّر نقل الملف: 
Could not open browser:  ||| تعذّر فتح المتصفح: 
Could not open the file:  ||| تعذّر فتح الملف: 
Could not open the folder:  ||| تعذّر فتح المجلد: 
Could not read the World Smith Trainer VI release page:  ||| تعذّرت قراءة صفحة إصدار World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| تعذّرت قراءة إصدارات World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| تعذّرت إعادة تسمية المجلد إلى CNF-Larp: 
Could not start darner.exe:  ||| تعذّر تشغيل darner.exe: 
Delete everything in the mods folder of  ||| حذف كل ما في مجلد المودات لـ 
Delete the selected local save. GitHub saves cannot be deleted. ||| حذف ملف الحفظ المحلي المحدد. لا يمكن حذف ملفات الحفظ من GitHub.
Delete this local save? This cannot be undone. ||| حذف ملف الحفظ المحلي هذا؟ لا يمكن التراجع عن ذلك.
Delete worldsmith.dll from:  ||| حذف worldsmith.dll من: 
Deleted {0}. ||| تم حذف {0}.
Failed to delete Darner cache:  ||| فشل حذف كاش Darner: 
Failed to delete pipeline cache:  ||| فشل حذف كاش البايبلاين: 
Folders ||| المجلدات
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا في مجلد CNF-Larp: ‎data\&lt;TITLE_ID&gt;\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا في مجلد CNF-Larp-AMD: ‎data\&lt;TITLE_ID&gt;\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا في مجلد CNF-Larp-Community: ‎data\&lt;TITLE_ID&gt;\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Install failed:  ||| فشل التثبيت: 
Launcher Language ||| لغة اللانشر
Move folder ||| نقل المجلد
Shared saves ||| الحفظات المشتركة
Share progress across runners and keep each runner’s original saves. ||| شارك التقدم بين المشغّلات واحتفظ بالحفظات الأصلية لكل مشغّل.
Sharing with {0} ||| تتم المشاركة مع {0}
Shared progress is kept. Turn on to resume or change runners. ||| تم الاحتفاظ بالتقدم المشترك. فعّل المشاركة للمتابعة أو لتغيير المشغّلات.
Shared save folder ||| مجلد الحفظات المشتركة
View saves ||| عرض الحفظات
Choose runners ||| اختيار المشغّلات
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| اختر مشغّلَين على الأقل للعبة نفسها. ستُنسخ جميع الحفظات من مشغّل البداية.
Use compatible save versions. The launcher does not merge or convert saves. ||| استخدم إصدارات حفظ متوافقة. لا يدمج اللانشر الحفظات ولا يحوّلها.
Start here ||| ابدأ من هنا
Turn on ||| تفعيل
Resume shared saves ||| استئناف الحفظات المشتركة
Choose at least two runners. Progress made while sharing was off stays separate. ||| اختر مشغّلَين على الأقل. يظل التقدم المحرز أثناء إيقاف المشاركة منفصلًا.
Resume ||| استئناف
No readable saves ||| لا توجد حفظات قابلة للقراءة
Different game title. ||| لعبة مختلفة.
Start two runners for the same game and save in at least one of them. ||| شغّل مشغّلَين للعبة نفسها واحفظ اللعبة في واحد منهما على الأقل.
Last saved by {0} ||| تم آخر حفظ باستخدام {0}
Unknown runner ||| مشغّل غير معروف
Restore each runner’s original saves? Shared progress will stay in this folder. ||| هل تريد استعادة الحفظات الأصلية لكل مشغّل؟ سيبقى التقدم المشترك في هذا المجلد.
Could not read shared saves. Check the folder and refresh. ||| تعذّرت قراءة الحفظات المشتركة. تحقّق من المجلد وحدّث العرض.
Finish the interrupted move or restore before playing. ||| أكمل عملية النقل أو الاستعادة المتوقفة قبل اللعب.
Turn off sharing to finish restoring the original saves. ||| أوقف المشاركة لإكمال استعادة الحفظات الأصلية.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| تعذّر على Windows تبديل مجلد الحفظات الخاص بـ {0}. أغلق علامات تبويب مستكشف الملفات والتطبيقات التي تستخدم مجلدات الحفظات أو مجلداتها الفرعية، ثم حاول مرة أخرى.
Close the game and wait for save or folder operations to finish first. ||| أغلق اللعبة وانتظر انتهاء عمليات الحفظات أو المجلدات أولًا.
The selected runner folder or its shared link changed. ||| تغيّر مجلد المشغّل المحدد أو رابط الحفظات المشتركة الخاص به.
A saved original already exists. ||| توجد نسخة محفوظة من الأصل بالفعل.
Shared save backups ||| النسخ الاحتياطية للحفظات المشتركة
Move back to the default folder ||| نقل إلى المجلد الافتراضي مجددًا
Move shared saves to this folder? ||| هل تريد نقل الحفظات المشتركة إلى هذا المجلد؟
Private saves and backup history will stay where they are. ||| ستبقى الحفظات الخاصة وسجل النسخ الاحتياطية في مكانهما.
Restore the shared backup from {0}? ||| هل تريد استعادة النسخة الاحتياطية المشتركة من {0}؟
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| سيؤدي هذا إلى استبدال التقدم المشترك لكل مشغّل مشارك. سيتحقق المشغّل من نسخة احتياطية أولًا. ستبقى الحفظات الخاصة كما هي.
Shared saves and the best independent save each get {0} backup slots. ||| تتوفر {0} خانات نسخ احتياطي لكل من الحفظات المشتركة وأفضل حفظ مستقل.
Xbox / PS5 DualSense (USB or Bluetooth). D-pad or left stick to move, A/× to select, B/○ to go back, LB/RB or L1/R1 to switch pages, Start/Options for Quick Play. Paused while a game is running. ||| Xbox / PS5 DualSense ‏(USB أو Bluetooth). استخدم أزرار الاتجاهات أو العصا اليسرى للتنقل، وA/× للاختيار، وB/○ للرجوع، وLB/RB أو L1/R1 لتبديل الصفحات، وStart/Options للتشغيل السريع. يتوقف التنقل أثناء اللعب.
New ||| جديد
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| لم يُعثر عليه بعد. شغّل CNF مرة واحدة حتى يُنشأ مجلد data\\TITLE_ID\\saves الخاص به، ثم اضغط «تحديث».
Only local saves can be deleted. Saves from GitHub are not affected. ||| يمكن حذف ملفات الحفظ المحلية فقط. لا تتأثر ملفات الحفظ من GitHub.
Open this runner's GitHub page in your browser. ||| افتح صفحة GitHub لهذا المشغّل في المتصفح.
Quit ||| خروج
Re-Save brings back the saves from before Install for:  ||| «إعادة الحفظ» تستعيد ملفات الحفظ التي كانت قبل التثبيت لـ: 
Re-Save failed:  ||| فشلت إعادة الحفظ: 
Select Version (+ Pre-Release) ||| اختيار البناء (الكل)
Show Runners Name: ON ||| عرض اسم المشغّل: تشغيل
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| اعرض اسم المشغّل على Discord أثناء تشغيل اللعبة. أوقف هذا الخيار لعرض GTA VI فقط.
Some files could not be deleted:\n ||| تعذّر حذف بعض الملفات:\n
Stable Last ||| آخر إصدار مستقر
Start  ||| شغّل 
Streamline folder (bin\\x64) ||| مجلد Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| سيُحفظ إصدار الكونسول الذي تختاره هنا، وستبدأ مرات التشغيل اللاحقة بالكونسول المختار مباشرةً. يمكنك تغيير هذا الخيار لاحقًا من الإعدادات (أيقونة الترس) في بطاقة اللعب السريع.
The folder must be named \ ||| يجب أن يكون اسم المجلد \
This deletes darner.exe and the whole folder  ||| سيؤدي هذا إلى حذف darner.exe والمجلد بالكامل 
This deletes victory.exe and the whole folder  ||| سيؤدي هذا إلى حذف victory.exe والمجلد بالكامل 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| لا يبدو أن هذا المجلد هو CNF-Larp. اختر المجلد الذي يحتوي على bin\\larp.exe أو series-s.cmd أو series-x.cmd.
Update Available ||| يتوفر تحديث
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| تم الاحتفاظ بملف حفظك الحالي في مجلد نسخ احتياطي اسمه saves.old بجوار مجلد saves، لـ: 
Your own extra arguments and environment variables for each runner. ||| الوسائط ومتغيرات البيئة الإضافية الخاصة بك لكل مشغّل.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| يجب تنزيل darner.exe في المجلد الذي توجد فيه ملفات اللعبة وملف تشغيلها 
soon ||| قريبًا
•  Adding OptiScaler will be available from the mod list. ||| •  ستتوفر إضافة OptiScaler من قائمة المودات.
•  Easier setup: a getting-started guide will be added so new users can get going faster. ||| •  إعداد أسهل: سيُضاف دليل للبدء حتى ينطلق المستخدمون الجدد بسرعة أكبر.
•  Larp-AMD in CNF ||| •  Larp-AMD في CNF
•  Larpcity in CNF ||| •  Larpcity في CNF
•  Original CNF in CNF ||| •  CNF الأصلي في CNF
•  Quick Play will be more useful and better looking. ||| •  سيصبح اللعب السريع أكثر فائدة وأجمل مظهرًا.
•  The Mods section will be improved and its mod list expanded. ||| •  سيتم تحسين قسم المودات وتوسيع قائمة المودات فيه.
•  Vodka, Larp-dilih and Gimzzy runners will be added. ||| •  ستُضاف مشغّلات Vodka وLarp-dilih وGimzzy.
•  Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| •  تريد لغة جديدة في اللانشر؟ أرسل طلبك عبر زر «أسئلة وطلبات؟» أسفل القائمة الجانبية.
# Other
Delete winmm.dll from: {0}? Other mods are not touched. ||| حذف winmm.dll من: {0}؟ لن تُمس المودات الأخرى.
# Newer launcher text that the other languages do not translate yet
Output ||| الإخراج
Other ||| أخرى
Mouse ||| الفأرة
Camera ||| الكاميرا
Vehicle ||| المركبة
Controller ||| يد التحكم
Bindings ||| تعيين الأزرار
Other controls ||| عناصر تحكم أخرى
HUD and stats ||| الواجهة والإحصائيات
On-screen indicators ||| المؤشرات على الشاشة
Performance panels ||| لوحات الأداء
Small panel ||| اللوحة الصغيرة
Memory budgets ||| ميزانيات الذاكرة
Pipeline cache ||| كاش البايبلاين
Upscaling ||| رفع الدقة
Detail ||| التفاصيل
Frames ||| الإطارات
Compatibility mods ||| مودات التوافق
Latency ||| زمن الاستجابة
Shadows ||| الظلال
Textures ||| الخامات
Water and volumetrics ||| الماء والتأثيرات الحجمية
Untested: read by the title, their effect here is not known ||| غير مُختبَر: تقرؤها اللعبة، لكن تأثيرها هنا غير معروف
Movement and interaction ||| الحركة والتفاعل
Combat ||| القتال
Driving ||| القيادة
Aircraft ||| الطائرات
Camera and puzzles ||| الكاميرا والألغاز
D-pad and menus ||| الأسهم والقوائم
Folder: {0} ||| المجلد: {0}
Folder not found ||| المجلد غير موجود
Build: {0} ||| البناء: {0}
xbs_logo_480.png was not found in the Game Folder. ||| لم يُعثر على xbs_logo_480.png في مجلد اللعبة.
The game reads these changes at its next start. Title settings: {0} ||| تقرأ اللعبة هذه التغييرات عند تشغيلها التالي. ملف إعدادات اللعبة: {0}
Windows HDR is off or unavailable on {0}. ||| HDR في ويندوز متوقف أو غير متاح على {0}.
{0} does not support HDR in its current configuration. ||| {0} لا يدعم HDR في إعداداته الحالية.
Windows display information is unavailable. Manual HDR settings are available. ||| معلومات الشاشة من ويندوز غير متاحة. إعدادات HDR اليدوية متاحة.
Install downloads the nvidia-FULL or amd-FULL release from git.gtahub.st/gamingwithhomie69/larpcity, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| زر التثبيت ينزّل إصدار nvidia-FULL أو amd-FULL من ‎git.gtahub.st/gamingwithhomie69‎/larpcity‎، ثم يشغّل configure.cmd في السجل أدناه. زر اللعب يشغّل series-s.cmd أو series-x.cmd.
# The CNF (LarpCity) settings panel
Small ||| صغيرة
Classic PC (default) ||| كمبيوتر كلاسيكي (افتراضي)
Modern PC ||| كمبيوتر حديث
Custom ||| مخصص
Menu style ||| نمط القائمة
Appearance of the F10 menu. ||| مظهر قائمة F10.
Menu background transparency (%) ||| شفافية خلفية القائمة (%)
Amount of the game visible behind the new menu. ||| مقدار ما يظهر من اللعبة خلف القائمة الجديدة.
Menu text size ||| حجم نص القائمة
Text and button size in the new menu. ||| حجم النصوص والأزرار في القائمة الجديدة.
Default console for the runner. The launcher?s Play Series S and Play Series X buttons select the corresponding console. ||| الكونسول الافتراضي للمشغّل. زرّا «العب Series S» و«العب Series X» في اللانشر يختاران الكونسول المناسب.
Window mode ||| وضع النافذة
Window mode at startup. ||| وضع النافذة عند بدء التشغيل.
Stretch to the window ||| تمديد إلى النافذة
Stretch the picture to fill the window. ||| يمدّ الصورة لتملأ النافذة.
Input mode ||| وضع الإدخال
Automatic, mouse and keyboard, or gamepad. ||| تلقائي، أو الفأرة ولوحة المفاتيح، أو يد التحكم.
Button icons ||| أيقونات الأزرار
Choose which button icons the game displays. ||| اختر أيقونات الأزرار التي تعرضها اللعبة.
DualSense adaptive triggers ||| الزنادات التكيفية في DualSense
Enable adaptive trigger effects on DualSense controllers. ||| تفعيل تأثيرات الزنادات التكيفية في أيادي DualSense.
DualSense trigger intensity ||| شدة زنادات DualSense
Force applied by DualSense adaptive triggers. ||| القوة التي تطبّقها زنادات DualSense التكيفية.
DualSense light bar ||| شريط إضاءة DualSense
Follow the game or use a fixed lightbar color. ||| اتباع اللعبة أو استخدام لون ثابت لشريط الإضاءة.
DualSense USB haptics ||| الاهتزاز اللمسي لـ DualSense عبر USB
Send haptic audio to the USB controller. ||| إرسال الصوت اللمسي إلى يد التحكم المتصلة عبر USB.
DualSense haptics gain ||| قوة الاهتزاز اللمسي لـ DualSense
Gain applied to the controller haptics. ||| مقدار التضخيم المطبّق على اهتزاز يد التحكم.
Frame generation pacing ||| إيقاع توليد الإطارات
Choose LarpCity or Streamline pacing for NVIDIA frame generation. ||| اختر إيقاع LarpCity أو Streamline لتوليد إطارات NVIDIA.
Enable the installed multi-frame generation unlocker. ||| تفعيل أداة فتح توليد الإطارات المتعدد المثبّتة.
Start-up advice ||| نصائح بدء التشغيل
Check memory speed and shader heap at startup. ||| فحص سرعة الذاكرة وكومة الشيدرات عند بدء التشغيل.
Performance panel at start (F9) ||| لوحة الأداء عند البدء (F9)
Start with no panel, a small panel, or the medium panel. ||| البدء بدون لوحة، أو بلوحة صغيرة، أو باللوحة المتوسطة.
Panels size ||| حجم اللوحات
Size of the performance panel. ||| حجم لوحة الأداء.
Panel corner ||| زاوية اللوحة
Position of the performance panel. ||| موضع لوحة الأداء.
Panel background ||| خلفية اللوحة
Opacity of the panel background. ||| عتامة خلفية اللوحة.
Truekeys for Vodka ||| Truekeys لمشغّل Vodka
Panel colour ||| لون اللوحة
Color of the panel background. ||| لون خلفية اللوحة.
Frame time and 1% low ||| زمن الإطار وأدنى 1%
Show frame time and 1% low in the small performance panel. ||| عرض زمن الإطار وأدنى 1% في لوحة الأداء الصغيرة.
Start the game once to generate its title settings. ||| شغّل اللعبة مرة واحدة لإنشاء ملف إعداداتها.
Could not read settings: {0} ||| تعذّرت قراءة الإعدادات: {0}
Turn on Windows HDR first. Applies at the next launch. ||| فعّل HDR في ويندوز أولًا. يُطبَّق عند التشغيل التالي.
Enable HDR10 ||| تفعيل HDR10
Game monitor ||| شاشة اللعبة
Move the game window to this display after launch and use its HDR brightness values. ||| نقل نافذة اللعبة إلى هذه الشاشة بعد التشغيل واستخدام قيم سطوع HDR الخاصة بها.
Peak luminance (nits) ||| أقصى سطوع (nits)
HUD paper white (nits) ||| سطوع الأبيض للواجهة (nits)
Windows fills this value automatically. Save a value from {0} to {1} to override it. ||| يملأ ويندوز هذه القيمة تلقائيًا. احفظ قيمة من {0} إلى {1} لتجاوزها.
Use the current display value ||| استخدام قيمة الشاشة الحالية
Could not save the monitor name: {0} ||| تعذّر حفظ اسم الشاشة: {0}
{0} · Windows HDR on ||| {0} · HDR في ويندوز مفعّل
{0} · Windows HDR on · Windows peak {1} nits ||| {0} · HDR في ويندوز مفعّل · أقصى سطوع في ويندوز {1} nits
{0} · Windows HDR on · Windows peak {1} nits · SDR white {2} nits ||| {0} · HDR في ويندوز مفعّل · أقصى سطوع في ويندوز {1} nits · أبيض SDR {2} nits
{0} · Windows HDR on · Windows peak unavailable ||| {0} · HDR في ويندوز مفعّل · أقصى سطوع في ويندوز غير متاح
{0} · Windows HDR on · Windows peak unavailable · SDR white {1} nits ||| {0} · HDR في ويندوز مفعّل · أقصى سطوع في ويندوز غير متاح · أبيض SDR {1} nits
Enter a whole number from {0} to {1}. ||| أدخل عددًا صحيحًا من {0} إلى {1}.
Active streaming budget: {0} MB (package) ||| ميزانية البث الفعّالة: {0} ميغابايت (الحزمة)
Active streaming budget: {0} MB (F10) ||| ميزانية البث الفعّالة: {0} ميغابايت (F10)
Active streaming budget: console default ||| ميزانية البث الفعّالة: افتراضي الكونسول
The Series S and X scripts take their frame-rate cap from options.ini. ||| سكربتا Series S وX يأخذان حدّ معدل الإطارات من options.ini.
Package streaming budget (MB) ||| ميزانية بث الحزمة (ميغابايت)
Default uses the F10 streaming budget. ||| «افتراضي» يستخدم ميزانية البث من F10.
Used when the package budget is default. Choose default to clear the F10 override. ||| تُستخدم عندما تكون ميزانية الحزمة على «افتراضي». اختر «افتراضي» لإلغاء تجاوز F10.
The F10 streaming budget changed. Reopen settings. ||| تغيّرت ميزانية البث في F10. أعد فتح الإعدادات.
The installed launch.ps1 sets LARP_{0} to {1}. ||| ملف launch.ps1 المثبّت يضبط LARP_{0} على {1}.
GPU memory budget (MiB) ||| ميزانية ذاكرة كرت الشاشة (MiB)
1 to 1048576. Leave blank for the system budget. ||| من 1 إلى 1048576. اتركه فارغًا لاستخدام ميزانية النظام.
Saved. ||| تم الحفظ.
The saved game monitor ||| شاشة اللعبة المحفوظة
{0} (runner default) ||| {0} (افتراضي المشغّل)
{0} is unavailable. Using {1} until it reconnects. ||| {0} غير متاحة. يُستخدم {1} حتى تعود للاتصال.
LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({0}). ||| يعود LarpCity v1.3.0 إلى SDR ما دام HDR في ويندوز متوقفًا على أول شاشة إخراج له ({0}).
Larp (shader heap) ||| Larp (كومة الشيدرات)
Apply assigns larp.exe to “{0}” and changes the heap for every application using that profile. ||| زر «تطبيق» يربط larp.exe بالملف الشخصي «{0}» ويغيّر الكومة لكل تطبيق يستخدم ذلك الملف.
NVIDIA profile “{0}”. Changes apply to every application using this profile. ||| ملف NVIDIA الشخصي «{0}». تُطبَّق التغييرات على كل تطبيق يستخدم هذا الملف.
Apply updates both “{0}” and “{1}”. Changes apply to every application using either profile. ||| زر «تطبيق» يحدّث «{0}» و«{1}» معًا. تُطبَّق التغييرات على كل تطبيق يستخدم أيًّا من الملفين.
Move forward / Gas ||| تحرّك للأمام / تسارع
Move backward / Brake ||| تحرّك للخلف / فرامل
Move left / Steer left ||| تحرّك لليسار / توجيه لليسار
Move right / Steer right ||| تحرّك لليمين / توجيه لليمين
Jump / Confirm (A) ||| قفز / تأكيد (A)
Melee (X) ||| قتال قريب (X)
Crouch / Back (B) ||| انحناء / رجوع (B)
Enter / Hijack (Y) ||| ركوب / اختطاف مركبة (Y)
Interact (D-pad Right) ||| تفاعل (سهم يمين)
Weapon wheel (LB) ||| عجلة الأسلحة (LB)
Cover / Next inventory (RB) ||| احتماء / العنصر التالي (RB)
Sprint / Horn (LS) ||| ركض / بوق (LS)
Look behind (RS) ||| النظر للخلف (RS)
Focus / Special (LS+RS) ||| تركيز / قدرة خاصة (LS+RS)
Pause / Menu (Start) ||| إيقاف مؤقت / القائمة (Start)
Camera / View (Back) ||| الكاميرا / العرض (Back)
D-pad Up (Phone) ||| سهم أعلى (الهاتف)
Shoot fallback (RT) ||| إطلاق احتياطي (RT)
Aim fallback (LT) ||| تصويب احتياطي (LT)
Driving handbrake (A) ||| فرامل اليد أثناء القيادة (A)
Mouse -> Right stick ||| الفأرة -> العصا اليمنى
Walk (hold) ||| مشي (مع الضغط المستمر)
Horn (in vehicle) ||| بوق (داخل المركبة)
Radio / vehicle menu (in vehicle) ||| الراديو / قائمة المركبة (داخل المركبة)
Headlights (in vehicle) ||| المصابيح الأمامية (داخل المركبة)
Puzzle drag: left stick (hold) ||| سحب الألغاز: العصا اليسرى (مع الضغط المستمر)
Puzzle drag: right stick (R icon) ||| سحب الألغاز: العصا اليمنى (أيقونة R)
Aircraft: throttle up / climb ||| الطائرات: زيادة الدفع / صعود
Aircraft: throttle down / descend ||| الطائرات: تقليل الدفع / هبوط
Aircraft: yaw left (X) ||| الطائرات: انعراج لليسار (X)
Aircraft: yaw right (B) ||| الطائرات: انعراج لليمين (B)
Aircraft: pitch forward (nose down) ||| الطائرات: ميل للأمام (المقدمة للأسفل)
Aircraft: pitch back (nose up) ||| الطائرات: ميل للخلف (المقدمة للأعلى)
Aircraft: roll left ||| الطائرات: دوران لليسار
Aircraft: roll right ||| الطائرات: دوران لليمين
Aircraft: fire (RB) ||| الطائرات: إطلاق (RB)
Aircraft: landing gear (L3) ||| الطائرات: عجلات الهبوط (L3)
Additional melee key (X) ||| زر قتال قريب إضافي (X)
Confirm (A) ||| تأكيد (A)
Cancel (B) ||| إلغاء (B)
Pause (Start) ||| إيقاف مؤقت (Start)
Map (Start) ||| الخريطة (Start)
Unknown controls profile. ||| ملف تحكم غير معروف.
This action accepts one key or mouse button. ||| هذا الإجراء يقبل زرًا واحدًا من لوحة المفاتيح أو الفأرة.
Bindings changed on disk. Reopen the settings and try again. ||| تغيّر تعيين الأزرار على القرص. أعد فتح الإعدادات وحاول مجددًا.
Enter a recognized key, record a key or mouse button, or enter none. ||| أدخل زرًا معروفًا، أو سجّل زرًا من لوحة المفاتيح أو الفأرة، أو أدخل none.
Changes the NVIDIA driver profile for larp.exe. Windows asks for administrator access when you apply a change. ||| يغيّر ملف تعريف NVIDIA الخاص بـ larp.exe. يطلب ويندوز صلاحيات المسؤول عند تطبيق أي تغيير.
Apply ||| تطبيق
Reading NVIDIA driver profile... ||| جارٍ قراءة ملف تعريف NVIDIA...
Current: {0} MiB ||| الحالي: {0} MiB
Current: driver default (512 MiB) ||| الحالي: افتراضي التعريف (512 MiB)
Could not start LarpCity. ||| تعذّر تشغيل LarpCity.
Choose the folder for FoxHound ||| اختر مجلد FoxHound
Choose the folder with your game files and victory.exe ||| اختر المجلد الذي يحتوي على ملفات اللعبة وvictory.exe
Choose the new folder ||| اختر المجلد الجديد
{0} already exists in that folder. Remove it or pick another folder. ||| {0} موجود بالفعل في ذلك المجلد. احذفه أو اختر مجلدًا آخر.
Choose the new folder for FoxHound ||| اختر المجلد الجديد لـ FoxHound
Close LarpCity to save controls here, or change them in the game's F10 menu. ||| أغلق LarpCity لحفظ عناصر التحكم من هنا، أو غيّرها من قائمة F10 داخل اللعبة.
The installed LarpCity version changed. Reopen settings before saving bindings. ||| تغيّر إصدار LarpCity المثبّت. أعد فتح الإعدادات قبل حفظ تعيين الأزرار.
Controls profile ||| ملف التحكم
Classic PC and Modern PC apply presets. Saving a changed binding switches to Custom and keeps the other bindings. ||| «كمبيوتر كلاسيكي» و«كمبيوتر حديث» يطبّقان إعدادات جاهزة. حفظ تعيين مُعدَّل يحوّل الملف إلى «مخصص» ويُبقي باقي التعيينات.
Enable mouse and keyboard ||| تفعيل الفأرة ولوحة المفاتيح
Mouse sensitivity ||| حساسية الفأرة
Invert mouse Y axis ||| عكس المحور العمودي للفأرة
Invert mouse wheel ||| عكس عجلة الفأرة
Auto-center the camera when driving ||| توسيط الكاميرا تلقائيًا أثناء القيادة
Keyboard driving ||| القيادة بلوحة المفاتيح
Walking speed ||| سرعة المشي
Left-click melee ||| قتال قريب بالزر الأيسر
Aim-down-sights sensitivity ||| حساسية التصويب بالمنظار
Stick drag range ||| مدى سحب العصا
Mouse flight controls ||| التحكم بالطيران عبر الفأرة
The control changed on disk. Reopen settings. ||| تغيّر هذا الإعداد على القرص. أعد فتح الإعدادات.
Used when Input mode is Auto. ||| يُستخدم عندما يكون وضع الإدخال «تلقائي».
Enter {0} from {1} to {2}. ||| أدخل {0} من {1} إلى {2}.
Each listed key or mouse button triggers this action. Separate alternatives with commas. ||| كل زر مدرج من لوحة المفاتيح أو الفأرة يشغّل هذا الإجراء. افصل بين البدائل بفواصل.
controls.ini ({0}). {1} Enter none to clear. ||| controls.ini ({0}). {1} أدخل none للمسح.
Replace ||| استبدال
Record ||| تسجيل
Record a new binding. ||| تسجيل تعيين جديد.
Add key ||| إضافة زر
Keep the current bindings and record another. ||| الإبقاء على التعيينات الحالية وتسجيل تعيين آخر.
Revert edit ||| تراجع عن التعديل
Restore this binding’s last saved keys. ||| استعادة آخر أزرار محفوظة لهذا التعيين.
Unsaved binding discarded. ||| تم تجاهل التعيين غير المحفوظ.
Press a key or mouse button. Esc cancels. ||| اضغط زرًا من لوحة المفاتيح أو الفأرة. Esc للإلغاء.
Press input… ||| اضغط على زر…
HDR10 output ||| إخراج HDR10
# Launcher 2.7.0
Load mods ||| تحميل المودات
Loads all DLLs in Darner's mods folder the next time the game starts. Only keep mods you trust in that folder. ||| يحمّل كل ملفات DLL الموجودة في مجلد مودات Darner عند تشغيل اللعبة في المرة القادمة. لا تضع في هذا المجلد إلا المودات التي تثق بها.
Coming soon ||| قادم قريبًا
Runtime ||| ملفات التشغيل
Game ||| اللعبة
Game settings: to change the game's settings, press F10 in the game. ||| إعدادات اللعبة: لتغيير إعدادات اللعبة، اضغط F10 داخل اللعبة.
Before you start the game, press Runtime and download the required files. ||| قبل تشغيل اللعبة، اضغط «ملفات التشغيل» ونزّل الملفات المطلوبة.
Default (the game's saved setting) ||| الافتراضي (الإعداد المحفوظ في اللعبة)
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| نزّل ملفات التشغيل (DLSS وStreamline وFSR...) بجانب vodka.exe.
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| سيُحفظ إصدار الجهاز الذي تختاره هنا، وستبدأ مرات التشغيل القادمة بالجهاز المختار مباشرةً. يمكنك تغيير هذا الخيار لاحقًا من الإعدادات (أيقونة الترس) في أعلى بطاقة اللعب السريع.
•  Vodka (Inside of Launch page) ||| •  Vodka (داخل صفحة التشغيل)
•  Larpcity in Larp-CNF ||| •  Larpcity ضمن Larp-CNF
•  Original CNF in Larp-CNF ||| •  CNF الأصلي ضمن Larp-CNF
•  Larp-AMD in Larp-CNF ||| •  Larp-AMD ضمن Larp-CNF
•  The UI will be completely changed and moved to a more modern UI. ||| •  ستتغيّر الواجهة بالكامل إلى تصميم أحدث.
•  Larp-dilih and Gimzzy runners will be added. ||| •  ستُضاف مشغّلات Larp-dilih وGimzzy.
Vodka Save folder ||| مجلد حفظ Vodka
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| في Darner، فعّل المودات عندما يُطلب منك ذلك أثناء التثبيت. يمكنك أيضًا تغيير «تحميل المودات» من إعدادات اللعبة ← إعدادات أخرى ← الأدوات. أعد تشغيل اللعبة، ثم اضغط F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\larp\data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically: %LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\larp\data\&lt;TITLE_ID&gt;\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Show Runners Name: OFF ||| عرض اسم المشغّل: إيقاف
xbs_splash.png was not found in the Game Folder. ||| لم يُعثر على xbs_splash.png في مجلد اللعبة.
Collapse menu ||| طي القائمة
Expand menu ||| توسيع القائمة
General ||| عام
Library ||| المكتبة
More ||| المزيد
Show runner pages ||| إظهار صفحات المشغّلات
Hide runner pages ||| إخفاء صفحات المشغّلات
Latest ||| الأحدث
Contributors ||| المساهمون
release ||| إصدار
releases ||| إصدارات
Newer ||| أحدث
Older ||| أقدم
change ||| تغيير
changes ||| تغييرات
areas ||| أقسام
fix ||| إصلاح
fixes ||| إصلاحات
New Custom Runner ||| مشغّل مخصص جديد
{0}: settings ||| {0}: الإعدادات
Add runner ||| إضافة مشغّل
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| المشغّلات التي أضفتها من قائمة التشغيل. أدخل رابط مستودع GitHub بدون ‎.git في النهاية. مثال: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| سيُمسح اسمه ورابطه. تبقى الملفات المثبتة.
GitHub repository URL ||| رابط مستودع GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| مثال: https://github.com/Marvisak/VIctory (بدون ‎.git في النهاية)
Progress and logs for {0} are on its page. ||| التقدم والسجلات الخاصة بـ {0} موجودة في صفحته.
Quit Americas Launcher? ||| إغلاق Americas Launcher؟
Runners & Storage ||| المشغّلات والتخزين
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| تحقق من folders.txt وأكمل أي نقل معلّق للمجلد في Darner، ثم حدّث الصفحة.
Check the Vodka data folder in Launch Options before managing saves. ||| تحقّق من مجلد بيانات Vodka في خيارات التشغيل قبل إدارة ملفات الحفظ.
Limit startup update checks to once every 10 hours ||| حصر فحص التحديثات عند بدء التشغيل في مرة كل 10 ساعات
Uninstall Darner… ||| إلغاء تثبيت Darner…
Uninstall ReVIctory… ||| إلغاء تثبيت ReVIctory…
Saves, data and mods are kept by default. ||| يُحتفظ بملفات الحفظ والبيانات والتعديلات افتراضيًا.
Delete only {0}? Other files are kept. ||| هل تريد حذف {0} فقط؟ ستبقى الملفات الأخرى.
Remove {0} and its local files? The game folder is kept. ||| هل تريد إزالة {0} وملفاته المحلية؟ سيبقى مجلد اللعبة.
Clear this box to also delete saves, data and mods. ||| أزل علامة الاختيار لحذف ملفات الحفظ والبيانات والتعديلات أيضًا.
Keep saves, data and mods ||| الاحتفاظ بملفات الحفظ والبيانات والتعديلات
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| هل تريد إزالة bin\larp.exe فقط؟ ستبقى الملفات الأخرى في هذا المجلد المخصص.
Launcher updates ||| تحديثات اللانشر
Yes ||| نعم
No ||| لا
Adding OptiScaler will be available from the mod list. ||| ستتوفر إضافة OptiScaler من قائمة المودات.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| إعداد أسهل: سيُضاف دليل للبدء ليتمكن المستخدمون الجدد من الانطلاق بسرعة أكبر.
Quick Play will be more useful and better looking. ||| سيصبح اللعب السريع أكثر فائدة وأجمل شكلاً.
The Mods section will be improved and its mod list expanded. ||| سيُحسَّن قسم المودات وتُوسَّع قائمته.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| ستُضاف مشغّلات Vodka وLarp-dilih وGimzzy.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| تريد لغة جديدة في اللانشر؟ أرسل طلبك عبر رابط الأسئلة والطلبات في أسفل اليسار.
Add Custom Runner ||| إضافة مشغّل مخصص
Add to favourites ||| إضافة إلى المفضلة
Remove from favourites ||| إزالة من المفضلة
Remove this custom runner? ||| هل تريد إزالة هذا المشغّل المخصص؟
Open page ||| فتح الصفحة
Installed ||| مثبّت
Has its own page: Launch > {0} ||| له صفحة خاصة: التشغيل > {0}
Settings on its own page ||| الإعدادات في صفحته الخاصة
Open its page: settings, updates and the log. ||| يفتح صفحته: الإعدادات والتحديثات والسجل.
Game Settings ||| إعدادات اللعبة
Vodka (Inside of Launch page) ||| Vodka (داخل صفحة التشغيل)
Larpcity in Larp-CNF ||| Larpcity في Larp-CNF
Original CNF in Larp-CNF ||| Original CNF في Larp-CNF
Larp-AMD in Larp-CNF ||| Larp-AMD في Larp-CNF
The UI will be completely changed and moved to a more modern UI. ||| ستتغير الواجهة بالكامل إلى واجهة أكثر حداثة.
Larp-dilih and Gimzzy runners will be added. ||| ستُضاف مشغّلات Larp-dilih وGimzzy.
Error fix ||| إصلاح الأخطاء
Open the LarpCity error guide ||| فتح دليل أخطاء LarpCity
Română ||| Română
Install Stable ||| تثبيت الإصدار المستقر
Install Experimental ||| تثبيت الإصدار التجريبي
The commit of the latest GitHub release (recommended). ||| الالتزام الخاص بأحدث إصدار على GitHub (موصى به).
The latest commit of the development branch. May be unstable. ||| أحدث التزام في فرع التطوير. قد يكون غير مستقر.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| افتح صفحة Vodka على GitHub في المتصفح.
Select Version ||| اختيار الإصدار
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| اختر أي إصدار على GitHub، بما فيها الإصدارات التجريبية. يُنزَّل الكومِت الخاص به ويُبنى.
Checks whether a newer release or commit is available. ||| يتحقق مما إذا كان هناك إصدار أو كومِت أحدث.
New source is downloaded. Build it to get vodka.exe. ||| تم تنزيل كود جديد. ابنِه للحصول على vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| عند التشغيل الأول فقط: يبني Vodka الشيدرات — قد يستغرق ذلك عشرات الدقائق (نحو 30–40 دقيقة على كرت بذاكرة 16 GB)؛ التحميل بطيء، فلا تغلقه. إذا بقيت الشاشة رمادية أو متوقفة بعد البناء، فاضغط Enter مرة واحدة في نافذة اللعبة.
Larpcity in Larp Based ||| Larpcity في Larp Based
Original CNF in Larp Based ||| CNF الأصلي في Larp Based
Larp-AMD in Larp Based ||| Larp-AMD في Larp Based
Built from source (Stable or Select Version) ||| مبني من الكود (المستقر أو اختيار الإصدار)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - مشغّل Larp-CNF مبني على Larp
Vodka Mods Folder ||| مجلد مودات Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| مجلد المودات داخل مجلد Vodka (افتراضيًا ‎%LOCALAPPDATA%\larp\mods‎). يحمّل Vodka كل ملفات ‎.dll و‎.asi فيه عند التشغيل التالي. ويحمّل أيضًا المودات في مجلد mods بجانب vodka.exe، وهو غير معروض هنا. لا يمكن تغيير المجلد من هنا.
Gimzzy Mods Folder ||| مجلد مودات Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| مجلد المودات داخل مجلد Gimzzy. لا ينشئه اللانشر. لا يمكن تغيير المجلد من هنا.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| لا يحمّل Gimzzy المودات بعد. الملفات في هذا المجلد ليس لها أي تأثير.
Pipeline / shared cache for Vodka ||| كاش البايبلاين / الكاش المشترك لـ Vodka
Interface size ||| حجم الواجهة
# Save Backup: dialogs and status text
Vodka's data folder (not set) ||| مجلد بيانات Vodka (غير محدد)
{0}: no saves folder found. ||| {0}: لم يُعثر على مجلد saves.
{0} has not changed since the last backup. ||| لم يتغير {0} منذ آخر نسخة احتياطية.
{0} is being written by the game. The next check tries again. ||| اللعبة تكتب في {0} الآن. سيُعاد المحاولة في الفحص التالي.
{0}: the saves folder is empty. ||| {0}: مجلد saves فارغ.
Backed up {0}: {1}, {2}. ||| تم نسخ {0} احتياطيًا: {1}، {2}.
Backed up {0}: {1}, {2}. The oldest backup made room. ||| تم نسخ {0} احتياطيًا: {1}، {2}. حُذفت أقدم نسخة احتياطية لإفساح المجال.
Backed up {0}. ||| تم نسخ {0} احتياطيًا.
Backed up {0}. The oldest backup made room. ||| تم نسخ {0} احتياطيًا. حُذفت أقدم نسخة احتياطية لإفساح المجال.
{0} is already backed up ({1}). ||| لدى {0} نسخة احتياطية بالفعل ({1}).
All {n0} slots are locked. Unlock or delete a backup to make room. ||| جميع الخانات ({n0}) مقفلة. ألغِ قفل نسخة احتياطية أو احذفها لإفساح المجال.
No saves found yet. ||| لم يُعثر على ملفات حفظ بعد.
{0}: automatic backup failed: {1} ||| {0}: فشل النسخ الاحتياطي التلقائي: {1}
A backup is running. Try again in a moment. ||| يجري نسخ احتياطي الآن. حاول مرة أخرى بعد لحظة.
{0} (launcher started): {1} ||| {0} (بدء اللانشر): {1}
{0} (game closed): {1} ||| {0} (إغلاق اللعبة): {1}
{0} (turned on): {1} ||| {0} (عند التفعيل): {1}
{0} (every {n1} min): {2} ||| {0} (كل {n1} دقيقة): {2}
Automatic backup ||| النسخ الاحتياطي التلقائي
Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of {n0} backup slots. Runs when the launcher starts, every few minutes, and after a game closes. An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room. ||| يبحث في كل مشغّل عن أفضل ملف حفظ (الأكثر تقدمًا في القصة أو الأحدث: انظر «أفضل ملف حفظ») ويحتفظ به في إحدى خانات النسخ الاحتياطي ({n0}). يعمل عند بدء اللانشر، وكل بضع دقائق، وبعد إغلاق اللعبة. لا يُنسخ ملف الحفظ نفسه مرتين دون تغيير؛ وعندما تمتلئ الخانات، تُحذف أقدم نسخة احتياطية غير مقفلة لإفساح المجال.
Automatic backup: ON ||| النسخ الاحتياطي التلقائي: تشغيل
Automatic backup: OFF ||| النسخ الاحتياطي التلقائي: إيقاف
Most progress, then newest ||| الأكثر تقدمًا ثم الأحدث
Newest, then most progress ||| الأحدث ثم الأكثر تقدمًا
Only on start and after a game ||| عند البدء وبعد اللعب فقط
Every {n0} minutes ||| كل {n0} دقيقة
Best save ||| أفضل ملف حفظ
No saves found yet. Start a runner and save the game once, or add a folder below. ||| لم يُعثر على ملفات حفظ بعد. شغّل مشغّلًا واحفظ اللعبة مرة واحدة، أو أضف مجلدًا أدناه.
Best save now: {0} · {1} · {2} · saved {3} ||| أفضل ملف حفظ الآن: {0} · {1} · {2} · حُفظ {3}
Back up best save now ||| انسخ أفضل ملف حفظ احتياطيًا الآن
Backing up {0}... ||| جارٍ النسخ الاحتياطي لـ {0}...
Open backups folder ||| فتح مجلد النسخ الاحتياطية
Last check: {0} ||| آخر فحص: {0}
Add folder ||| إضافة مجلد
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| أضف مجلد saves لا يعرفه اللانشر، مثل نسخة على قرص آخر
Saves found ||| ملفات الحفظ التي عُثر عليها
No saves folder yet: {0}. ||| لا يوجد مجلد saves بعد: {0}.
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| ينشئ المشغّل مجلد saves الخاص به (data\TITLE_ID\saves) عند تشغيله أول مرة.
Added folder ||| مجلد مضاف
Could not read: {0} ||| تعذّرت القراءة: {0}
No saves folder found in {0} ||| لم يُعثر على مجلد saves في {0}
No save slots in this folder yet. ||| لا توجد خانات حفظ في هذا المجلد بعد.
Last: {0} · {n1} save slot ||| الأخير: {0} · خانة حفظ واحدة ({n1})
Last: {0} · {n1} save slots ||| الأخير: {0} · خانات الحفظ: {n1}
untitled ||| بلا عنوان
Restore ||| استعادة
Unlock ||| إلغاء القفل
Lock ||| قفل
Manual ||| يدوي
Locked ||| مقفلة
Put this save back into a runner's saves folder ||| أعِد ملف الحفظ هذا إلى مجلد saves لأحد المشغّلات
Locked: this backup is kept when the slots fill up. ||| مقفلة: تبقى هذه النسخة الاحتياطية عند امتلاء الخانات.
Unlocked: this backup can make room for newer ones. ||| أُلغي القفل: يمكن حذف هذه النسخة الاحتياطية لإفساح المجال لنسخ أحدث.
Let the rotation delete this backup when the slots are full ||| اسمح بحذف هذه النسخة الاحتياطية عند امتلاء الخانات
Keep this backup: the rotation never deletes a locked backup ||| احتفظ بهذه النسخة الاحتياطية: لا تُحذف النسخ المقفلة أبدًا
Empty slot ||| خانة فارغة
Untitled save ||| ملف حفظ بلا عنوان
Saved in game {0} · backed up {1} · {2} ||| حُفظ في اللعبة {0} · نُسخ احتياطيًا {1} · {2}
Saved in game {0} · backed up {1} · {2} · Before restore ||| حُفظ في اللعبة {0} · نُسخ احتياطيًا {1} · {2} · قبل الاستعادة
backed up {0} · {1} ||| نُسخ احتياطيًا {0} · {1}
backed up {0} · {1} · Before restore ||| نُسخ احتياطيًا {0} · {1} · قبل الاستعادة
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| لم يُعثر على ملفات حفظ في ذلك المجلد. اختر مجلد saves، أو مجلد data الذي يحتوي على TITLE_ID\saves، أو مجلد المشغّل الذي يحتوي على data.
Delete the backup "{0}" from {1}? This cannot be undone. ||| حذف النسخة الاحتياطية «{0}» من {1}؟ لا يمكن التراجع عن ذلك.
This backup is locked. ||| هذه النسخة الاحتياطية مقفلة.
Deleting... ||| جارٍ الحذف...
Deleted the backup from {0}. ||| حُذفت النسخة الاحتياطية من {0}.
Close the game first. A save cannot be restored while a game is running. ||| أغلق اللعبة أولًا. لا يمكن استعادة ملف حفظ أثناء تشغيل لعبة.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| لا يملك أي مشغّل مجلد saves بعد. شغّل مشغّلًا مرة واحدة ليُنشأ مجلد saves الخاص به (data\TITLE_ID\saves).
Restore this save into {0}? ||| استعادة ملف الحفظ هذا إلى {0}؟
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| يُنسخ ملف الحفظ الحالي هناك احتياطيًا أولًا ثم يُستبدل. ويُحتفظ أيضًا بالمجلد المستبدل باسم saves.replaced حتى الاستعادة أو التثبيت التالي.
Restoring into {0}... ||| جارٍ الاستعادة إلى {0}...
Before restore ||| قبل الاستعادة
Restored "{0}" into {1}. {2} ||| استُعيد «{0}» إلى {1}. {2}
Restore "{0}" into: ||| استعادة «{0}» إلى:
{0}  (where it came from) ||| {0}  (مصدره الأصلي)
# Steam: dialogs and status text
Add to Steam ||| إضافة إلى Steam
Steam was not found on this computer (no SteamPath in the registry). ||| لم يُعثر على Steam على هذا الكمبيوتر (لا يوجد SteamPath في السجل).
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| أغلق Steam أولًا ثم حاول مرة أخرى. يعيد Steam كتابة ملف الاختصارات أثناء تشغيله، فيضيع التغيير.
Added "{0}" to {n1} Steam account(s). ||| أُضيف «{0}» إلى حسابات Steam: {n1}.
Updated "{0}" in {n1} Steam account(s). ||| حُدّث «{0}» في حسابات Steam: {n1}.
No Steam account folder was found. ||| لم يُعثر على مجلد حساب Steam.
Start Steam again to see it in your library. ||| شغّل Steam مرة أخرى لتراه في مكتبتك.
# truekeys: dialogs and status text
Set the game first: its folder and game.exe. ||| حدّد اللعبة أولًا: مجلدها وgame.exe.
Installed: version unknown. ||| مثبّت: الإصدار غير معروف.
Installed: version unknown. Up to date. ||| مثبّت: الإصدار غير معروف. محدَّث.
Installed: {0}. Up to date. ||| مثبّت: {0}. محدَّث.
Installed: version unknown. Newer version {0} is out: press Install. ||| مثبّت: الإصدار غير معروف. صدر إصدار أحدث {0}: اضغط «تثبيت».
Installed: {0}. Newer version {1} is out: press Install. ||| مثبّت: {0}. صدر إصدار أحدث {1}: اضغط «تثبيت».
Not installed. ||| غير مثبّت.
Not installed. Latest version: {0}. ||| غير مثبّت. أحدث إصدار: {0}.
truekeys is not installed in the game folder yet. ||| truekeys غير مثبّت في مجلد اللعبة بعد.
Could not open truekeys.ini: {0} ||| تعذّر فتح truekeys.ini: {0}
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| إزالة truekeys من مجلد اللعبة؟ سيُحذف أيضًا ملف truekeys.ini (تعيينات المفاتيح الخاصة بك). انسخ هذا الملف أولًا إذا أردت الاحتفاظ به.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| حدّد اللعبة أولًا (مجلدها وgame.exe). يُثبَّت truekeys في مجلد اللعبة.
Close the game first, then install or remove truekeys. ||| أغلق اللعبة أولًا، ثم ثبّت truekeys أو أزله.
Done. ||| تم.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| لم يُعثر على bindings.ini الخاص بـ VODKA، لذا تعذّر إيقاف وضع لوحة المفاتيح في VODKA. شغّل VODKA مرة واحدة، ثم أعد تثبيت truekeys.
Could not change VODKA's bindings.ini: {0} ||| تعذّر تعديل bindings.ini الخاص بـ VODKA: {0}
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| لا يحتوي إصدار truekeys هذا على قائمة SHA-256، لذا لا يمكن التحقق من التنزيل. هل تريد تثبيته على أي حال؟
truekeys-installer.exe did not start. ||| لم يبدأ truekeys-installer.exe.
# Vodka Game Settings: dialogs and status text
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| لم تُنشئ اللعبة ملف إعداداتها بعد. شغّل اللعبة مرة واحدة (تشغيل اللعبة)، ثم افتح «إعدادات اللعبة» مجددًا.
Graphics (settings.ini) ||| الرسوميات (settings.ini)
Changes are saved at once. The game reads most of them while it runs. ||| تُحفظ التغييرات فورًا. وتقرأ اللعبة معظمها أثناء تشغيلها.
Draw distance ||| مسافة الرؤية
Crowd density ||| كثافة الحشود
Traffic density ||| كثافة حركة المرور
# Kerosene: dialogs and status text
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| لم يُعثر على مشغّل لديه ملف تشغيل اللعبة. حدّد مجلد المشغّل أولًا (أسفل زر اللعب الخاص به).
Install Kerosene ||| تثبيت Kerosene
Which runner is Kerosene for? ||| لأي مشغّل Kerosene؟
Could not start the Kerosene script: {0} ||| تعذّر بدء سكربت Kerosene: {0}
Kerosene log ||| سجل Kerosene
Could not start the Kerosene script. ||| تعذّر بدء سكربت Kerosene.
Finished. ||| انتهى.
Downloading the newest Kerosene... ||| جارٍ تنزيل أحدث إصدار من Kerosene...
Could not download Kerosene: {0} ||| تعذّر تنزيل Kerosene: {0}
Running the Kerosene installer... ||| جارٍ تشغيل أداة تثبيت Kerosene...
Kerosene is not installed for any runner. ||| Kerosene غير مثبّت لأي مشغّل.
Delete Kerosene ||| حذف Kerosene
Remove Kerosene from {n0} mods folder(s)? ||| إزالة Kerosene من مجلدات المودات ({n0})؟
Kerosene.asi, ViceHook.dll and the larp loader (xinput1_4.dll) are deleted. ||| سيُحذف Kerosene.asi وViceHook.dll ومُحمّل larp ‏(xinput1_4.dll).
The Kerosene folder (settings, bookmarks, outfits) is kept. ||| يُحتفظ بمجلد Kerosene (الإعدادات والإشارات المرجعية والأزياء).
Removing Kerosene... ||| جارٍ إزالة Kerosene...
Removed {n0} file(s). The Kerosene folder (settings, bookmarks, outfits) was kept. ||| أُزيلت الملفات: {n0}. احتُفظ بمجلد Kerosene (الإعدادات والإشارات المرجعية والأزياء).
Could not remove: ||| تعذّرت إزالة:
Close the game and try again. ||| أغلق اللعبة وحاول مرة أخرى.
Removed. ||| أُزيل.
Some files could not be removed. ||| تعذّرت إزالة بعض الملفات.
Running the Kerosene updater... ||| جارٍ تشغيل أداة تحديث Kerosene...
# Menyoo DX12: dialogs and status text
Which runner is Menyoo for? ||| لأي مشغّل Menyoo؟
Install Menyoo DX12 ||| تثبيت Menyoo DX12
No runner with its game exe was found. Install the runner first, then try again. ||| لم يُعثر على مشغّل لديه ملف تشغيل اللعبة. ثبّت المشغّل أولًا، ثم حاول مرة أخرى.
1   Trainer (solo mod menu) ||| 1   مدرّب (قائمة مودات للعب الفردي)
2   Online Co-Op (shared world) ||| 2   لعب تعاوني عبر الإنترنت (عالم مشترك)
3   Both (Trainer + Online Co-Op) ||| 3   كلاهما (مدرّب + لعب تعاوني عبر الإنترنت)
Install mode ||| وضع التثبيت
Could not start the Menyoo installer: {0} ||| تعذّر بدء أداة تثبيت Menyoo: {0}
Menyoo DX12 log ||| سجل Menyoo DX12
Could not start the installer. ||| تعذّر بدء أداة التثبيت.
Downloading the newest Menyoo DX12... ||| جارٍ تنزيل أحدث إصدار من Menyoo DX12...
Could not download Menyoo DX12: {0} ||| تعذّر تنزيل Menyoo DX12: {0}
Running the Menyoo installer... ||| جارٍ تشغيل أداة تثبيت Menyoo...
Update Menyoo DX12 ||| تحديث Menyoo DX12
Menyoo DX12 is not installed for any runner. Use Install first. ||| Menyoo DX12 غير مثبّت لأي مشغّل. استخدم «تثبيت» أولًا.
Running the Menyoo updater... ||| جارٍ تشغيل أداة تحديث Menyoo...
Delete Menyoo DX12 ||| حذف Menyoo DX12
Menyoo DX12 is not installed for any runner. ||| Menyoo DX12 غير مثبّت لأي مشغّل.
Remove Menyoo DX12 from {0}? ||| إزالة Menyoo DX12 من {0}؟
Running the Menyoo uninstaller... ||| جارٍ تشغيل أداة إزالة Menyoo...
Preparing the Menyoo package... ||| جارٍ تجهيز حزمة Menyoo...
Opening the Co-Op firewall rule... ||| جارٍ فتح قاعدة الجدار الناري للعب التعاوني...
# Custom Radio with Vise Mod: dialogs and status text
Could not read the Custom Radio with Vise Mod release page: {0} ||| تعذّرت قراءة صفحة إصدار Custom Radio with Vise Mod: {0}
Could not open the music folder: {0} ||| تعذّر فتح مجلد الموسيقى: {0}
Remove Custom Radio with Vise Mod from: {0}? Your music and settings are kept. VISE stays installed. Close the game first. ||| إزالة Custom Radio with Vise Mod من: {0}؟ يُحتفظ بموسيقاك وإعداداتك. ويبقى VISE مثبّتًا. أغلق اللعبة أولًا.
Could not get the Custom Radio with Vise Mod installer to remove it: {0} ||| تعذّر الحصول على أداة تثبيت Custom Radio with Vise Mod لإزالته: {0}
Remove Custom Radio with Vise Mod ||| إزالة Custom Radio with Vise Mod
Running the Custom Radio with Vise Mod uninstaller... ||| جارٍ تشغيل أداة إزالة Custom Radio with Vise Mod...
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| لم يُعثر على مشغّل larp أو Vodka لديه ملف تشغيل اللعبة. حدّد مجلد المشغّل أولًا (أسفل زر اللعب الخاص به).
Install into the plugins folder of: ||| التثبيت في مجلد plugins الخاص بـ:
Could not read the Custom Radio with Vise Mod releases: {0} ||| تعذّرت قراءة إصدارات Custom Radio with Vise Mod: {0}
No Custom Radio with Vise Mod release with {0} was found. ||| لم يُعثر على إصدار من Custom Radio with Vise Mod يحتوي على {0}.
Install an older Custom Radio with Vise Mod ||| تثبيت إصدار أقدم من Custom Radio with Vise Mod
Choose a Custom Radio with Vise Mod version to download: ||| اختر إصدار Custom Radio with Vise Mod الذي تريد تنزيله:
Could not download Custom Radio with Vise Mod: {0} ||| تعذّر تنزيل Custom Radio with Vise Mod: {0}
Running the Custom Radio with Vise Mod installer... ||| جارٍ تشغيل أداة تثبيت Custom Radio with Vise Mod...
Could not start the Custom Radio with Vise Mod installer: {0} ||| تعذّر بدء أداة تثبيت Custom Radio with Vise Mod: {0}
Custom Radio with Vise Mod log ||| سجل Custom Radio with Vise Mod
# MiniXS: dialogs and status text
Not installed. Click Install. ||| غير مثبّت. اضغط «تثبيت».
Installed: {0}. Download the Direct3D Agility SDK in Runtime first, Play stays off until then. ||| مثبّت: {0}. نزّل Direct3D Agility SDK من «ملفات التشغيل» أولًا، ويبقى زر اللعب معطّلًا حتى ذلك الحين.
Installed: {0}. Set the Game Executable in Settings. ||| مثبّت: {0}. حدّد ملف تشغيل اللعبة في الإعدادات.
unknown ||| غير معروف
No stable release was found. ||| لم يُعثر على إصدار مستقر.
No version was picked. ||| لم يُختر أي إصدار.
Select MiniXS version ||| اختيار إصدار MiniXS
Up to date: {0} is the newest stable release. ||| محدّث: {0} هو أحدث إصدار مستقر.
Up to date: {0} is the newest release, pre-releases included. ||| محدّث: {0} هو أحدث إصدار، بما فيها الإصدارات التجريبية.
New stable release: {0} -> {1}. Use Install to update. ||| إصدار مستقر جديد: {0} -> {1}. استخدم «تثبيت» للتحديث.
New release: {0} -> {1}. Use Install to update. ||| إصدار جديد: {0} -> {1}. استخدم «تثبيت» للتحديث.
Wait until MiniXS has finished. ||| انتظر حتى ينتهي MiniXS.
Choose the folder for MiniXS (a minixs folder is created inside it) ||| اختر المجلد الخاص بـ MiniXS (سيُنشأ داخله مجلد minixs)
The minixs folder in that location is not empty. Pick another folder. ||| مجلد minixs في ذلك الموقع ليس فارغًا. اختر مجلدًا آخر.
Could not move the MiniXS folder: {0} ||| تعذّر نقل مجلد MiniXS: {0}
Vodka's source is not downloaded. Pick Install Stable in the Vodka Install Source menu first. ||| لم يُنزَّل مصدر Vodka. اختر «تثبيت الإصدار المستقر» من قائمة مصدر تثبيت Vodka أولًا.
Download all ||| تنزيل الكل
Creates the "Larp (shader heap)" NVIDIA driver profile. Run it once, from an administrator console. ||| يُنشئ ملف تعريف برنامج تشغيل NVIDIA باسم «Larp (shader heap)». شغّله مرة واحدة من موجّه أوامر بصلاحيات المسؤول.
NV-Profile did not start: {0} ||| لم يبدأ NV-Profile: {0}
MiniXS runtime ||| ملفات تشغيل MiniXS
# SumoNoir Achievements: dialogs and status text
Could not read the SumoNoir Achievements release page: {0} ||| تعذّرت قراءة صفحة إصدار SumoNoir Achievements: {0}
Delete Achievements.dll from: {0}? Other mods are not touched. Your progress and settings are kept. ||| حذف Achievements.dll من: {0}؟ لن تُمسّ المودات الأخرى. ويُحتفظ بتقدمك وإعداداتك.
Install Achievements.dll into: ||| تثبيت Achievements.dll في:
Could not read the SumoNoir Achievements releases: {0} ||| تعذّرت قراءة إصدارات SumoNoir Achievements: {0}
No SumoNoir Achievements release with an Achievements.dll was found. ||| لم يُعثر على إصدار من SumoNoir Achievements يحتوي على Achievements.dll.
Install an older SumoNoir Achievements ||| تثبيت إصدار أقدم من SumoNoir Achievements
Choose a SumoNoir Achievements version to download: ||| اختر إصدار SumoNoir Achievements الذي تريد تنزيله:
Could not install SumoNoir Achievements: {0} ||| تعذّر تثبيت SumoNoir Achievements: {0}
# Play time
Play time ||| وقت اللعب
No play time yet. It is counted from Play until the game closes. ||| لا يوجد وقت لعب بعد. يُحسب من الضغط على تشغيل حتى تُغلق اللعبة.
{n0} h {n1} min ||| {n0} س {n1} د
{n0} h ||| {n0} س
{n0} min ||| {n0} د
less than a minute ||| أقل من دقيقة
Played: {0} ||| وقت اللعب: {0}
In all: {0} ||| المجموع: {0}
Running now ||| قيد التشغيل الآن
Last played {0} ||| آخر لعب {0}
Played {0} this time, {1} in all. ||| لعبت {0} هذه المرة، و{1} في المجموع.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| لم يتم إعداد التشغيل السريع بعد. أعدّه من الصفحة الرئيسية أولًا.
{0} is not installed. Install it on the Larp Based page first. ||| {0} غير مثبّت. ثبّته من صفحة Larp Based أولًا.
{0} is not installed. Install it in the launcher first. ||| {0} غير مثبّت. ثبّته من اللانشر أولًا.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| لا يوجد مشغّل باسم '{0}'. استخدم cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay أو معرّف مشغّل (vodka، sandbar، ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| انضم إلى خادمنا على Discord للحصول على الدعم
# Save Backup, Steam, Install Release and the new mods
Save Backup ||| النسخ الاحتياطي للحفظ
New Mods ||| مودات جديدة
Resolution and the game's graphics settings. ||| الدقة وإعدادات الرسوميات في اللعبة.
Install Release ▾ ||| تثبيت إصدار ▾
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| تنزيل نسخة جاهزة من إصدارات المستودع على GitHub. لا يُبنى أي شيء.
Install latest release ||| تثبيت أحدث إصدار
The newest release with a Windows zip or exe. ||| أحدث إصدار يحتوي على ملف zip أو exe لنظام Windows.
Choose a release ||| اختيار إصدار
Pick any release, pre-releases included. ||| اختر أي إصدار، بما فيها الإصدارات التجريبية.
Download the runtime files MiniXS uses, into its folder. ||| تنزيل ملفات التشغيل التي يستخدمها MiniXS إلى مجلده.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Direct3D Agility SDK غير موجود. نزّله من «ملفات التشغيل» لتفعيل زر اللعب.
Downloads the newest stable MiniXS.exe. ||| ينزّل أحدث إصدار مستقر من MiniXS.exe.
More runners will be added in the future. ||| ستُضاف مشغّلات أخرى في المستقبل.
Vodka - Nvidia Only ||| Vodka - لكروت Nvidia فقط
Only for Nvidia ||| لكروت Nvidia فقط
Experimental: Native PC renderer ||| تجريبي: عارض PC الأصلي
Needs Vodka Continued 1.1.2 or newer. HDR, Ray Reconstruction, FSR, XeSS and mods do not work with it yet, and it crashes on some cards. Your saves are backed up before it starts. ||| يتطلب Vodka Continued 1.1.2 أو أحدث. لا تعمل معه بعد HDR وRay Reconstruction وFSR وXeSS والتعديلات، وينهار على بعض البطاقات. تُنسخ ملفات الحفظ احتياطيًا قبل تشغيله.
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| التحكم بلوحة المفاتيح والفأرة في Vodka عبر أداة التثبيت الخاصة بالإصدار. يُنزّل «تثبيت» أحدث إصدار ويتحقق منه.
Remove truekeys from Vodka ||| إزالة truekeys من Vodka
Trainer and Online Co-Op menu for DirectX 12 runners. Install asks which runner it is for. ||| قائمة مدرّب ولعب تعاوني عبر الإنترنت لمشغّلات DirectX 12. يسألك «تثبيت» عن المشغّل المقصود.
Allow Co-Op ||| السماح باللعب التعاوني
Custom Radio with Vise Mod ||| Vise Mod + راديو مخصص
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music, settings and VISE. ||| يضيف محطتك الخاصة إلى عجلة الراديو: موسيقى محلية أو YouTube أو Plex أو Spotify. يشغّل «تثبيت» أداة التثبيت الخاصة بالمطوّر لكل مشغّل تختاره (ويُثبَّت VISE أيضًا إن لم يكن موجودًا). يحتفظ «حذف» بموسيقاك وإعداداتك وVISE.
Music folder ||| مجلد الموسيقى
Downloads the newest release and runs its installer. ||| ينزّل أحدث إصدار ويشغّل أداة التثبيت الخاصة به.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| إشعارات عند فتح الإنجازات، وقائمة بالتقدّم، وقائمة تحقق للوصول إلى 100%. يثبّت Achievements.dll في المشغّلات التي تختارها: Vodka وCommunity CNF-Larp وLarp-AMD وMiniXS. اضغط F11 داخل اللعبة لعرض القائمة.
Downloads the newest Achievements.dll. ||| ينزّل أحدث نسخة من Achievements.dll.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| مود لأسلوب اللعب لمشغّلات VIctory وdarner وlarp. يسألك «تثبيت» عن المشغّل المقصود.
Find my game ||| البحث عن لعبتي
Show game name in Steam: OFF ||| إظهار اسم اللعبة في Steam: إيقاف
Show game name in Steam: ON ||| إظهار اسم اللعبة في Steam: تشغيل
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| يعرض Steam هذا الاسم لاختصار Americas Launcher. بعد تغييره، اضغط «أضف المشغّل إلى Steam» مرة أخرى.
Game name shown in Steam ||| اسم اللعبة الظاهر في Steam
Add your runner to steam ||| أضف المشغّل إلى Steam
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| يضيف اختصارًا واحدًا إلى Steam يفتح اللانشر. يجب إغلاق Steam أثناء الإضافة.
Drop a runner folder to use it ||| أفلِت مجلد مشغّل هنا لاستخدامه
Nothing is copied, moved or downloaded. ||| لا يُنسخ أي شيء ولا يُنقل ولا يُنزَّل.
# Portwatch Mods
Browse Portwatch mods ||| تصفّح مودات Portwatch
Portwatch Mods ||| مودات Portwatch
Search mods or creators ||| ابحث عن مود أو مطوّر
All categories ||| كل الفئات
Most liked ||| الأكثر إعجابًا
Newest ||| الأحدث
Mod menus ||| قوائم المودات
Script hooks ||| أدوات ربط السكربتات
Graphics ||| الرسوميات
Fun ||| ترفيه
Multiplayer ||| لعب جماعي
Launchers ||| برامج التشغيل
Choose a runner ||| اختر مشغّلًا
No eligible runners ||| لا يوجد مشغّل مناسب
Only reported working ||| المودات التي أفاد المستخدمون بأنها تعمل فقط
Creator’s page ↗ ||| صفحة المطوّر ↗
Compatibility ||| التوافق
Positive reports / total reports ||| التقارير الإيجابية / إجمالي التقارير
No compatibility reports yet. ||| لا توجد تقارير توافق بعد.
Reported working ||| أفاد المستخدمون بأنه يعمل
No reports for this runner. Check compatibility with the creator. ||| لا توجد تقارير لهذا المشغّل. تحقّق من التوافق مع المطوّر.
Compatibility is uncertain. Check the creator’s instructions. ||| التوافق غير مؤكّد. راجع تعليمات المطوّر.
Choose a runner in the built-in installer. ||| اختر مشغّلًا في أداة التثبيت المدمجة.
Follow the creator’s setup instructions for this project. ||| اتّبع تعليمات المطوّر لإعداد هذا المشروع.
Install a supported runner, then refresh. ||| ثبّت مشغّلًا مدعومًا ثم أعد التحميل.
Choose a runner to review the install. ||| اختر مشغّلًا لمراجعة التثبيت.
Open installer ||| فتح أداة التثبيت
Review install ||| مراجعة التثبيت
View project ||| عرض المشروع
Review installation ||| مراجعة التثبيت
Only install mods from creators you trust. Mods can run code when you start the runner. ||| ثبّت المودات من مطوّرين تثق بهم فقط. يمكن للمودات تنفيذ تعليمات برمجية عند بدء المشغّل.
Files to add ||| الملفات التي ستُضاف
Existing files will not be replaced. ||| لن تُستبدل الملفات الموجودة.
VIctory runners share their mods folder. ||| تستخدم مشغّلات VIctory مجلد مودات مشتركًا.
No matching mods. Try a different search or filter. ||| لا توجد مودات مطابقة. غيّر البحث أو عامل التصفية.
See the creator’s page for details. ||| راجع صفحة المطوّر للتفاصيل.
Loading Portwatch mods… ||| جارٍ تحميل مودات Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| التقارير المباشرة غير متاحة. يُعرض كتالوج Portwatch المنشور.
Could not load the Portwatch catalog. ||| تعذّر تحميل كتالوج Portwatch.
Checking the latest release… ||| جارٍ التحقّق من آخر إصدار…
Choose the release file for your runner. ||| اختر ملف الإصدار المناسب لمشغّلك.
Downloading and checking files… ||| جارٍ تنزيل الملفات والتحقّق منها…
Installing… ||| جارٍ التثبيت…
Cancelled. ||| أُلغي الطلب.
The request timed out. Try again. ||| انتهت مهلة الطلب. حاول مجددًا.
No published release was found. Open the creator’s page. ||| لم يُعثر على إصدار منشور. افتح صفحة المطوّر.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| لم يُعثر على ملف مدعوم بقيمة SHA-256. افتح صفحة المطوّر.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| تتطلّب هذه الحزمة إعدادًا خاصًا. راجع تعليمات التثبيت في صفحة المطوّر.
The runner changed or is busy. Check the selection and try again. ||| تغيّر المشغّل أو أنه مشغول. تحقّق من اختيارك وحاول مجددًا.
This file already exists. No existing files will be replaced. ||| هذا الملف موجود بالفعل. لن تُستبدل أي ملفات موجودة.
Install VISE with the required plugins in this runner first. ||| ثبّت VISE والإضافات المطلوبة في هذا المشغّل أولًا.
This package needs ViceHook in the runner’s mods folder. ||| تحتاج هذه الحزمة إلى ViceHook في مجلد مودات المشغّل.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| يتطلّب ملف ASI هذا أداة تحميل واحدة معروفة. راجع تعليمات المطوّر حول VISE أو ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| قيمة SHA-256 للملف لا تطابق القيمة على GitHub. لم تُثبّت أي ملفات.
GitHub is limiting requests. Try again later or open the creator’s page. ||| يحدّ GitHub من عدد الطلبات. حاول لاحقًا أو افتح صفحة المطوّر.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| لا يوجد مجلد مودات مخصّص لهذا المشغّل. راجع إعداداته أو تعليمات المطوّر.
Wait for the current operation or game to finish. ||| انتظر انتهاء العملية الحالية أو إغلاق اللعبة.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| يضيف محطتك الخاصة إلى عجلة الراديو: موسيقى محلية أو YouTube أو Plex أو Spotify. يشغّل التثبيت مُثبِّت المؤلف لكل مشغّل مختار (يُثبَّت VISE أيضًا إذا كان مفقودًا). يحتفظ الحذف بموسيقاك وإعداداتك. يُزال VISE أيضًا عندما لا يستخدمه أي مود آخر.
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
original ||| original
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Choose the folder that has {0} ||| اختر المجلد الذي يحتوي على {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| اختر المجلد الأب لبيانات Vodka أو ذاكرته المؤقتة أو مجلد المودات الخاص به.
Continue? ||| متابعة؟
Contributions ||| المساهمات
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| انتهى Cool Start. تم الاحتفاظ بعمليات تصدير حفظك وبياناتك والمودات والمجلدات المخصصة.
Could not download Kerosene:  ||| تعذر تنزيل Kerosene: 
Could not download Menyoo DX12:  ||| تعذر تنزيل Menyoo DX12: 
Could not download Custom Radio with Vise Mod:  ||| تعذر تنزيل Custom Radio with Vise Mod: 
Could not get the Custom Radio with Vise Mod installer to remove it:  ||| تعذر الحصول على مُثبِّت Custom Radio with Vise Mod لإزالته: 
Could not install SumoNoir Achievements:  ||| تعذر تثبيت SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| تعذر نقل مجلد MiniXS: 
Could not move the Vodka folder:  ||| تعذر نقل مجلد Vodka: 
Could not open the music folder:  ||| تعذر فتح مجلد الموسيقى: 
Could not open truekeys.ini:  ||| تعذر فتح truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| تعذر قراءة صفحة إصدارات SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| تعذر قراءة إصدارات SumoNoir Achievements: 
Could not read the Custom Radio with Vise Mod release page:  ||| تعذر قراءة صفحة إصدارات Custom Radio with Vise Mod: 
Could not read the Custom Radio with Vise Mod releases:  ||| تعذر قراءة إصدارات Custom Radio with Vise Mod: 
Could not start the Kerosene script:  ||| تعذر تشغيل سكربت Kerosene: 
Could not start the Menyoo installer:  ||| تعذر تشغيل مُثبِّت Menyoo: 
Could not start the Custom Radio with Vise Mod installer:  ||| تعذر تشغيل مُثبِّت Custom Radio with Vise Mod: 
Delete Achievements.dll from:  ||| احذف Achievements.dll من: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| حمّل ملفات التشغيل التي يستخدمها Vodka. يضع "تنزيل الكل" كل ملف بجوار vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| هل تفعّل المودات لـ Darner؟ سيحمّل Darner كل ملف DLL في مجلد المودات الخاص به في المرة القادمة التي يبدأ فيها.
Installs on this PC ||| مثبّت على هذا الجهاز
Larp build (not recognised) ||| بناء larp (غير معروف)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| نقل مجلد Vodka
No Custom Radio with Vise Mod release with  ||| لم يُعثر على إصدار Custom Radio with Vise Mod يحتوي على 
No default builds or caches to remove. Custom folders are kept. ||| لا توجد بناءات افتراضية أو ذاكرات مؤقتة لإزالتها. المجلدات المخصصة محفوظة.
No releases with a Windows zip or exe were found. ||| لم يُعثر على إصدارات تحتوي على ملف zip أو exe لنظام Windows.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| لم يُعثر على أي مشغّل في هذا المجلد. اسحب المجلد الذي يحتوي على ملف .exe الخاص بالمشغّل.
Nothing found. Drag the runner's folder onto the launcher instead. ||| لم يُعثر على شيء. اسحب مجلد المشغّل إلى المشغّل بدلًا من ذلك.
Pick a place outside the Vodka folder. ||| اختر مكانًا خارج مجلد Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| يحتاج الوضع المحمول إلى مجلد قابل للكتابة. انقل المشغّل إلى مجلد يمكنك الكتابة فيه.
Restore this save into  ||| استعادة هذا الحفظ إلى 
Search finished. ||| انتهى البحث.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| يستخدم عدة مشغّلات هذا المجلد. تحقق من المجلد الظاهر تحت زر التشغيل لكل مشغّل قبل الحذف.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| حدث خطأ ما. يبقى المشغّل مفتوحًا؛ أعد تشغيله إذا لم يعمل كما هو متوقع. التفاصيل موجودة أيضًا في crash.log.
That folder is gone. ||| هذا المجلد لم يعد موجودًا.
The Vodka folder was moved to:  ||| تم نقل مجلد Vodka إلى: 
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| توجد اللعبة في أكثر من مجلد. اختر المجلد الذي تريد اللعب منه؛ يمكنك تغييره في الإعدادات.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| لم يُعثر على اللعبة. اختر مجلد اللعبة وملف تشغيل اللعبة بنفسك.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| المشغّل لا يعرف هذا البناء. اختر الصفحة التي يجب أن تشغّله. سيؤدي التثبيت أو التحديث في تلك الصفحة إلى استبدال ملفاتها، وسيسألك المشغّل قبل ذلك.
The save folder is gone. Start Vodka once, then press Refresh. ||| مجلد الحفظ لم يعد موجودًا. شغّل Vodka مرة واحدة ثم اضغط تحديث.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| مجلد الحفظ لم يعد موجودًا. شغّل مشغّلًا مبنيًا على Victory مرة واحدة ثم اضغط تحديث.
The save folder is gone. Start the runner once, then press Refresh. ||| مجلد الحفظ لم يعد موجودًا. شغّل المشغّل مرة واحدة ثم اضغط تحديث.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| لم يكتمل الإعداد: لم ينتهِ configure. تحقق من السجل، ثم اختر إصدار CNF هذا في اللعب السريع لتشغيل configure مرة أخرى.
This replaces the runner files in a folder you chose yourself: ||| يستبدل هذا ملفات المشغّل في مجلد اخترته بنفسك:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| هذا يشغّل البرنامج التالي باستخدام nvprofile. يغيّر ملف تعريف برنامج تشغيل NVIDIA لـ vodka.exe وأي تطبيقات أخرى تشاركه. يبقى الإعداد بعد إلغاء تثبيت Vodka.
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| لا يحدد ملف victory.exe هذا أي مشغّل هو. اختر المشغّل الذي يجب أن يستخدمه.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| لإضافة مجلد CNF نزّلته بنفسك، اضغط اختيار مجلد أسفل زر التشغيل أو اسحب المجلد إلى المشغّل.
Use this folder for {0}? ||| هل تستخدم هذا المجلد لـ {0}؟
VISE was not removed, because its installer could not be downloaded:  ||| لم تتم إزالة VISE، لأنه تعذر تنزيل مُثبِّته: 
VIctory build (not recognised) ||| بناء VIctory (غير معروف)
Vodka now uses  ||| يستخدم Vodka الآن 
Wait for the current operation or game to finish before changing a Custom Runner. ||| انتظر حتى تنتهي العملية أو اللعبة الحالية قبل تغيير Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| انتظر حتى تنتهي العملية أو اللعبة الحالية قبل تغيير المجلد.
Wait for the current operation or game to finish before deleting files. ||| انتظر حتى تنتهي العملية أو اللعبة الحالية قبل حذف الملفات.
Wait for the current operation or game to finish before resetting storage. ||| انتظر حتى تنتهي العملية أو اللعبة الحالية قبل إعادة ضبط التخزين.
Which CNF version should Quick Play use? ||| أي إصدار من CNF يجب أن يستخدمه اللعب السريع؟
Which copy of the game? ||| أي نسخة من اللعبة؟
Which runner is this? ||| أي مشغّل هذا؟
You can change it in Settings. ||| يمكنك تغييره في الإعدادات.
You have ||| لديك
Your game was found and selected: ||| تم العثور على لعبتك وتحديدها:
is ready to install ||| جاهز للتثبيت
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} ليس في ذلك المجلد. اختر المجلد الذي يحتوي على ملف .exe الخاص به.
Failed to delete Darner cache: ||| فشل حذف ذاكرة Darner المؤقتة:
Failed to delete pipeline cache: ||| فشل حذف ذاكرة خط المعالجة المؤقتة:
Re-Save brings back the saves from before Install for: ||| إعادة الحفظ تستعيد الحفظات من ما قبل التثبيت لـ:
This deletes darner.exe and the whole folder ||| يحذف هذا darner.exe والمجلد بأكمله
This deletes victory.exe and the whole folder ||| يحذف هذا victory.exe والمجلد بأكمله
Back up saves ||| نسخ الحفظات احتياطيًا
Keyboard controls ||| أزرار لوحة المفاتيح
Runner folder ||| مجلد المشغّل
Saves folder ||| مجلد الحفظات
Stop game ||| إيقاف اللعبة
Use the rest of the launcher ||| استخدام بقية المشغّل
Game running ||| اللعبة قيد التشغيل
Live log ||| السجل المباشر
While you play ||| أثناء اللعب
Type here to answer a question from the runner, then press Enter. ||| اكتب هنا للإجابة عن سؤال من المشغّل، ثم اضغط Enter.
Stopping… ||| جارٍ الإيقاف…
Return to game screen ||| العودة إلى شاشة اللعبة
The game is not waiting for any input. ||| اللعبة لا تنتظر أي إدخال.
Total play time ||| إجمالي وقت اللعب
That folder does not exist yet. ||| هذا المجلد غير موجود بعد.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| تلميح: داخل اللعبة، اضغط F1 لفتح قائمة اللعبة نفسها. الإعدادات التي تغيّرها هنا تُطبَّق عند تشغيل اللعبة في المرة القادمة.
Select your language ||| اختر لغتك
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| مرحباً بكم في Americas Launcher. يقوم هذا المشغّل تلقائياً بإعداد طبقات التوافق الخاصة بـ Xbox Series X|S (GDK) وتحديثها وبنائها وتشغيلها. هذا المشروع مخصص فقط للألعاب التي تملكها بشكل قانوني والمستخرجة على جهازك الشخصي. لا يتضمن Americas Launcher الألعاب أو المفاتيح أو ملفات SDK الخاصة بالأجهزة، ولا يقوم بتنزيلها أو توزيعها.
Lets Start: ||| لنبدأ:
Select Game folder and exe: ||| اختر مجلد اللعبة وملف exe:
We recommend selecting the game folder and exe. ||| نوصي باختيار مجلد اللعبة وملف exe.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| يجب أن يكون ملف exe للعبة موجوداً مباشرةً داخل مجلد اللعبة. إذا لم يكن كذلك، فانقل ملف exe إلى مجلد اللعبة أولاً.
Let's begin ||| لنبدأ
Welcome to ||| مرحبًا بك في
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| اضغط لعب لبدء اللعبة باستخدام المشغّل. إذا تخطيت المشغّل، فاضغط بدء الإعداد هنا أولًا.
Install, update and start the other runners. ||| ثبّت المشغّلات الأخرى وحدّثها وشغّلها.
Add mods to your runners and open their mod folders. ||| أضف المودات إلى مشغّلاتك وافتح مجلدات المودات.
Change the game folder, the exe, the language and more. ||| غيّر مجلد اللعبة وملف exe واللغة وغير ذلك.
You can choose them on the first page of this setup. ||| يمكنك اختيارها في الصفحة الأولى من هذا الإعداد.
Set folder and exe ||| المجلد وexe
How to use ||| طريقة الاستخدام
empty ||| فارغ
Back ||| رجوع
Skip ||| تخطي
Finish ||| إنهاء
Welcome ||| مرحباً بكم
to ||| في
Setup your Runner ||| إعداد المشغّل الخاص بك
Xbox console ||| وحدة التحكم في Xbox
Resolution ||| الدقة
Installing ||| جارٍ التثبيت
Install Done ||| اكتمل التثبيت
Building ||| جارٍ البناء
Build Done ||| اكتمل البناء
The install did not finish. Check the log. ||| لم ينتهِ التثبيت. تحقق من السجل.
The build did not finish. Check the log. ||| لم ينتهِ البناء. تحقق من السجل.
Building can take 5 to 10 minutes. Please wait. ||| قد يستغرق البناء من 5 إلى 10 دقائق. يُرجى الانتظار.
MiniXS installs its latest stable release. Nothing needs to be built. ||| يثبّت MiniXS أحدث إصدار مستقر. لا حاجة إلى بناء أي شيء.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| اضغط على أحد المشغّلات أدناه لإعداد المشغّل الخاص بك، أو اضغط على مشغّلات أخرى لتثبيت مشغّلات أخرى.
Other runners ||| مشغّلات أخرى
Some files in this runner's source were changed on this PC, and the update changes them too: ||| بعض ملفات مصدر هذا المشغّل تم تغييرها على هذا الكمبيوتر، والتحديث يغيّرها أيضًا:
Replace them with the new version? A copy of your files is saved first. ||| هل تريد استبدالها بالإصدار الجديد؟ تُحفظ نسخة من ملفاتك أولًا.
Uninstall ||| إلغاء التثبيت
Uninstall this recomp from your device. ||| إلغاء تثبيت هذا الـ recomp من جهازك.
Uninstall Darner from your device. ||| إلغاء تثبيت Darner من جهازك.
Uninstall this CNF runner from your device. ||| إلغاء تثبيت مشغّل CNF هذا من جهازك.
Delete FoxHound's installed files? ||| هل تريد حذف ملفات FoxHound المثبتة؟
The launcher did not download this copy, so it does not delete it. ||| لم ينزّل المشغّل هذه النسخة، لذلك لا يحذفها.
Stop the running game before starting another one. ||| أوقف اللعبة التي تعمل قبل تشغيل لعبة أخرى.
This game was already running, so its live log and input are not available here. ||| كانت هذه اللعبة تعمل بالفعل، لذا لا يتوفر هنا سجلها المباشر ولا الإدخال.
Could not stop the game. Close it from the game itself or Task Manager. ||| تعذّر إيقاف اللعبة. أغلقها من داخل اللعبة أو من إدارة المهام.
Back up your progress, install saves and open the save folders. ||| انسخ تقدمك احتياطيًا وثبّت ملفات الحفظ وافتح مجلدات الحفظ.
Trainers, menus and add-ons for your runners. ||| مدرّبات وقوائم وإضافات لمشغّلاتك.
Trainer ||| مدرّب
About ||| حول
Trainer and co-op menu ||| مدرّب وقائمة اللعب التعاوني
Radio ||| الراديو
Gameplay ||| أسلوب اللعب
The version you have, and when the launcher looks for a new one. ||| الإصدار الذي لديك، ومتى يبحث المشغّل عن إصدار جديد.
Where your copy of the game is. Every runner reads it from here. ||| مكان نسختك من اللعبة. يقرأها كل مشغّل من هنا.
Your own runners, their addresses and their launch options. ||| مشغّلاتك الخاصة وعناوينها وخيارات تشغيلها.
What the launcher keeps on this PC, and how to free space. ||| ما يحتفظ به المشغّل على هذا الكمبيوتر، وكيفية تحرير مساحة.
Add the launcher to your Steam library. ||| أضف المشغّل إلى مكتبة Steam.
Language, size and how the launcher behaves. ||| اللغة والحجم وطريقة عمل المشغّل.
Now playing ||| قيد اللعب الآن
Back to launcher ||| العودة إلى المشغّل
This session ||| هذه الجلسة
Started ||| بدأت
Last save backup ||| آخر نسخة احتياطية للحفظ
Shortcuts ||| اختصارات
Session details ||| تفاصيل الجلسة
Play time by runner ||| وقت اللعب حسب المشغّل
Open game screen ||| فتح شاشة اللعبة
Play is locked until this game is closed. ||| زر اللعب مقفل حتى تُغلق هذه اللعبة.
Version ||| الإصدار
None yet ||| لا يوجد بعد
Backup history ||| سجل النسخ الاحتياطية
No backups yet ||| لا توجد نسخ احتياطية بعد
The first one appears here after a runner has saved the game. ||| تظهر أول نسخة هنا بعد أن يحفظ أحد المشغّلات اللعبة.
Best save now ||| أفضل حفظ الآن
Copy path ||| نسخ المسار
Copied ||| تم النسخ
Installed: release {0} ||| مثبّت: الإصدار {0}
Keeps your best save in {0} backup slots. ||| يحتفظ بأفضل ملف حفظ لديك في {0} من خانات النسخ الاحتياطي.
{0} of {1} ||| {0} من {1}
Check ||| التحقق
Back up ||| نسخ احتياطي
Modmee Character Editor ||| محرر شخصيات Modmee
Character editor ||| محرر الشخصيات
Downloads the newest release. ||| ينزّل أحدث إصدار.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| يعمل فقط مع مود VISE. إذا لم يكن VISE مثبتًا فلن يعمل.
Edit your character in the game. Install asks which runner it is for. ||| عدّل شخصيتك داخل اللعبة. يسألك التثبيت عن المشغّل المطلوب.
Latest release: {0} ||| أحدث إصدار: {0}
Could not read latest version. ||| تعذّرت قراءة أحدث إصدار.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
More varied weather ||| طقس أكثر تنوعًا
When this mod runs, Vodka's own Weather fix setting is turned off. ||| عند تشغيل هذا المود، يتم إيقاف إعداد Weather fix الخاص بـ Vodka.
Weather Settings ||| إعدادات الطقس
Opens VarIableWeather.ini in the mods folder. ||| يفتح VarIableWeather.ini في مجلد المودات.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| يأتي الطقس على شكل فترات: طقس صافٍ من اللعبة، ثم طقس متقلب من غيوم ومطر ورعد وعواصف. يسأل التثبيت لأي مشغّل هو. إعدادات الطقس تعدّل VarIableWeather.ini (مدة الفترات، والتقلب، والأعاصير).
Host server ||| استضافة خادم
Opens the hosting guide. ||| يفتح دليل الاستضافة.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| فودكا - AMD Radeon
Theme ||| المظهر
Dark ||| داكن
Light ||| فاتح
System ||| النظام
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| متوقف افتراضيًا. فعّله لمشاركة مجلد حفظ واحد بين المشغّلات للعبة نفسها. يحتفظ كل مشغّل بإعداداته.
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| المثبّت: الإصدار {0} ({1}). حدّث إلى إصدار أحدث أو اختر إصدارًا آخر.
Continue ||| متابعة
Which runner is Modmee Character Editor for? ||| لأي مشغّل تريد تثبيت Modmee Character Editor؟
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| قد لا يعمل مع كل المشغّلات. من المعروف أنه يعمل مع Vodka وLarpcity وLarp الأصلي.
Fetching latest release... ||| جارٍ جلب أحدث إصدار...
No zip asset found in latest release. ||| لا يوجد ملف zip في أحدث إصدار.
Fetching releases... ||| جارٍ جلب الإصدارات...
No releases found. ||| لم يتم العثور على إصدارات.
Installing... ||| جارٍ التثبيت...
Ultimate Edition and Vice City Pack added in your game. ||| تمت إضافة Ultimate Edition وVice City Pack إلى لعبتك.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| يضيف معرّفات المتجر الخاصة بـ Ultimate Edition وVice City Pack إلى خيارات تشغيل Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| متوقف ما دام VarIable Weather Everywhere مثبّتًا لـ Vodka (صفحة المودات).
Skip intro ||| تخطّي المقدمة
Series S ||| Series S
Series X ||| Series X
The game picture will show here after the Quick Play setup. ||| ستظهر صورة اللعبة هنا بعد إعداد اللعب السريع.
Runner default ||| افتراضي المشغّل
F10 streaming budget (MB) ||| ميزانية البث في F10 (ميغابايت)
ready ||| جاهز
Downloading... ||| جارٍ التنزيل...
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| اختر إصدارًا. يُنزَّل الكومِت الخاص به ويُبنى. القائمة تشمل الإصدارات التجريبية.
Install Source ▾ ||| تثبيت الكود المصدري ▾
Update Source ▾ ||| تحديث الكود المصدري ▾
Gimzzy - Based from Larp ||| Gimzzy - مبني على Larp
Resolution the game starts with ||| الدقة التي تبدأ بها اللعبة
Truekeys-Only for ||| Truekeys - فقط لـ
Update Release ▾ ||| تحديث الإصدار ▾
(pre-release) ||| (إصدار تجريبي)
New release available ||| يتوفر إصدار جديد
Move folder… ||| نقل المجلد…
Move… ||| نقل…
Open saves folder ||| فتح مجلد الحفظ
Use the launcher's own folder ||| استخدام مجلد اللانشر الافتراضي
Open saves and mods folder ||| فتح مجلد الحفظ والمودات
Use another saves folder… ||| استخدام مجلد حفظ آخر…
Move saves, cache and mods… ||| نقل ملفات الحفظ والكاش والمودات…
Reset saves folder ||| إعادة ضبط مجلد الحفظ
Using your copy ||| يستخدم نسختك
Your copy is no longer there ||| نسختك لم تعد موجودة
Installed in ||| مثبّت في
Source downloaded, not built ||| تم تنزيل الكود المصدري، ولم يُبنَ بعد
Already have it? ||| موجود لديك مسبقًا؟
Use the copy on your PC instead of downloading it again. ||| استخدم النسخة الموجودة على جهازك بدلًا من تنزيلها مجددًا.
Find it for me ||| ابحث عنه
Open ||| فتح
Manage ||| إدارة
Use a different copy… ||| استخدام نسخة أخرى…
Search this PC… ||| البحث في هذا الجهاز…
Stop using this copy ||| التوقف عن استخدام هذه النسخة
Searching your drives… ||| جارٍ البحث في أقراصك…
In use ||| قيد الاستخدام
Use this ||| استخدام هذه
Searching ||| جارٍ البحث
Best ||| الأفضل
Take this folder off the list. Nothing is deleted. ||| إزالة هذا المجلد من القائمة. لا يُحذف أي شيء.
Choose a saves folder, a runner's data folder, or the runner folder ||| اختر مجلد حفظ، أو مجلد بيانات أحد المشغّلات، أو مجلد المشغّل
Open release page ||| فتح صفحة الإصدار
Available ||| متاح
All ||| الكل
Security ||| أمان
Improved ||| تحسين
Changed ||| تغيير
Refactored ||| إعادة هيكلة
Fixed ||| إصلاح
Removed ||| إزالة
This page is outside the launcher and opens in your web browser: ||| هذه الصفحة خارج اللانشر وتُفتح في متصفحك:
Open it? ||| هل تريد فتحها؟
Open in browser ||| فتح في المتصفح
Unverified download ||| تنزيل لم يتم التحقق منه
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| ملف .exe هذا برنامج 32-bit وليس اللعبة. من الإعدادات، اختر game_scarlett_master.exe داخل مجلد اللعبة.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| ملف تشغيل اللعبة المحدد هو اللانشر أو أحد المشغّلات، وليس اللعبة. من الإعدادات، اختر ملف .exe الخاص باللعبة نفسها (عادةً game_scarlett_master.exe).
The runner does not recognise this game file ||| المشغّل لا يتعرّف على ملف اللعبة هذا
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| من الإعدادات، اجعل ملف تشغيل اللعبة game_scarlett_master.exe من نسخة اللعبة التي استخرجتها بنفسك. لن يعمل ملف exe معدّل أو مُرقَّع، ولا إصدار مختلف من اللعبة، ولا ملف exe الخاص باللانشر. إذا كان الملف صحيحًا، فحدّث الكود المصدري للمشغّل وابنِه من جديد.
The game ran on the wrong graphics card or out of video memory ||| عملت اللعبة على كرت الشاشة الخطأ أو نفدت ذاكرة الفيديو
Replacement shaders are missing ||| الشيدرات البديلة مفقودة
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| ملفات المشغّل غير مكتملة. ثبّته أو ابنِه من جديد، وأبقِ مجلد shader-replace بجانب ملف exe الخاص به.
This graphics card or driver is not supported ||| كرت الشاشة هذا أو تعريفه غير مدعوم
The Direct3D runtime is too old ||| إصدار ملفات تشغيل Direct3D قديم جدًا
The graphics driver reset (device removed) ||| أُعيد تشغيل تعريف كرت الشاشة (device removed)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA: ارفع كومة الشيدرات في التعريف (Vodka: ملفات التشغيل، ثم ملف تعريف NVIDIA؛ LarpCity: إعدادات اللعبة، ثم كومة الشيدرات). استخدم Series S مع الكروت ذات 12 غيغابايت أو أقل، وحدّث تعريف كرت الشاشة، وألغِ كسر السرعة وخفض الجهد.
The AMD graphics driver crashed ||| تعطّل تعريف كرت الشاشة من AMD
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| حدّث تعريف AMD والمشغّل، ثم احذف كاش الشيدرات الخاص بالمشغّل (الإعدادات، ثم التخزين) وشغّل اللعبة من جديد.
The game crashed (access violation) ||| تعطّلت اللعبة (access violation)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| حدّث المشغّل، وأوقف المودات، وألغِ كسر سرعة المعالج وكرت الشاشة، وجرّب Series S. إذا استمرت المشكلة، فأرسل ملف crashes.log الخاص بالمشغّل إلى مشروع المشغّل.
This processor is missing an instruction the runner uses ||| هذا المعالج لا يدعم تعليمة يستخدمها المشغّل
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| يجب أن يدعم المعالج AVX2. إذا بنيت المشغّل بنفسك، فأزل أي إعداد target-cpu=native من RUSTFLAGS وابنِه من جديد.
Installed {0} to {1}. ||| تم تثبيت {0} في {1}.
Removed from {0}. ||| تمت الإزالة من {0}.
No {0} in {1}. ||| لا يوجد {0} في {1}.
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| حذف VarIable Weather Everywhere من {0}؟ ستُحذف أيضًا إعداداته في VarIableWeather.ini.
New Setup: {0} ||| إعداد جديد: {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| المشغّل: {0}. اضغط «البحث عن تحديث»، ثم «العب Series S» أو «العب Series X».
Install latest release ({0}) ||| تثبيت أحدث إصدار ({0})
Reinstall latest release ({0}) ||| إعادة تثبيت أحدث إصدار ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| الإصدار {0} مثبّت، لكن «تشغيل اللعبة» يشغّل النسخة المبنية من الكود المصدري. ثبّت إصدارًا لاستخدامه من جديد.
Choose a {0} release to download: ||| اختر إصدار {0} الذي تريد تنزيله:
{n0} of {n1} ||| {n0} من {n1}
{n0} of {n1} components ||| {n0} من {n1} مكوّنات
Use Pre-Settings ||| استخدام الإعدادات الجاهزة
Sets the runtime files, Ultimate Edition, launch options and game settings for an AMD or NVIDIA card. ||| يضبط ملفات التشغيل وUltimate Edition وخيارات التشغيل وإعدادات اللعبة لكرت AMD أو NVIDIA.
# ---- Mods page: Exit Game
No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy). ||| لا يوجد مشغّل مدعوم مثبّت بعد (Vodka أو Vodka-RDNA أو Larpcity أو Larp More Better أو VIctory - Bogdy).
Installed in {0}: {1}. Newer version {2} is out: press Install. ||| مثبّت في {0}: {1}. صدر الإصدار {2}: اضغط تثبيت.
Installed in {0}: {1}. Up to date. ||| مثبّت في {0}: {1}. محدَّث.
Installed in {0}: {1}. ||| مثبّت في {0}: {1}.
Installed in {0}. ||| مثبّت في {0}.
{0} does not match the release's SHA-256 list. The download was not used. ||| {0} لا يطابق قائمة SHA-256 للنسخة. لم يُستخدم التنزيل.
Add Exit Game to which runner? ||| إلى أي مشغّل تريد إضافة Exit Game؟
Close the game first, then install Exit Game. ||| أغلق اللعبة أولًا، ثم ثبّت Exit Game.
This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| لا تحتوي هذه النسخة من Exit Game على قائمة SHA-256، لذا لا يمكن التحقق من التنزيل. هل تريد التثبيت على أي حال؟
Close the game first, then remove Exit Game. ||| أغلق اللعبة أولًا، ثم أزل Exit Game.
No Exit Game release with larp_exit_game.dll was found. ||| لم يُعثر على نسخة من Exit Game تحتوي على larp_exit_game.dll.
Quit to desktop from the pause menu ||| الخروج إلى سطح المكتب من قائمة الإيقاف المؤقت
Shows Exit Game under Pause > Game and makes it end the game the way the window's close button does, so you can quit to the desktop with a controller, without Alt+F4. ||| يُظهر Exit Game تحت الإيقاف المؤقت > اللعبة ويجعله ينهي اللعبة كما يفعل زر إغلاق النافذة، فتخرج إلى سطح المكتب بوحدة التحكم دون Alt+F4.
LARP_EXIT_GAME=0 in the runner's launch options leaves the menu to the game. Built from the reviewed source in Geofferey/larp-exit-game; packaged as a mod by SavageCore, from Vodka PR #2857. ||| LARP_EXIT_GAME=0 في خيارات تشغيل المشغّل يترك القائمة للعبة. بُني من الشيفرة المراجَعة في Geofferey/larp-exit-game؛ وحزمه SavageCore كمود من طلب الدمج ‎#2857 في Vodka.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_exit_game.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| يعمل مع: Vodka وVodka-RDNA وLarpcity (Community) وLarp More Better وVIctory - Bogdy. يغيّر شيفرة اللعبة نفسها في الذاكرة، لذا لا يهم المشغّل. يسأل التثبيت أيّها يحصل عليه وينسخ larp_exit_game.dll إلى مجلد mods الخاص به. إصدار اللعبة 1.0.2.1 فقط: في أي إصدار آخر لا يغيّر المود شيئًا.
Remove Exit Game ||| إزالة Exit Game
Exit Game {0} is installed in {1}. It shows under Pause > Game on the next start. ||| تم تثبيت Exit Game {0} في {1}. يظهر تحت الإيقاف المؤقت > اللعبة في التشغيل التالي.
Remove Exit Game? Its DLL is deleted from each runner that has it. ||| إزالة Exit Game؟ يُحذف ملف DLL الخاص به من كل مشغّل يحتويه.
Any runner ||| أي مشغّل
# ---- Shortcut dialog, start options (--tray, --close-on-start) and Steam runner
Shortcut ||| اختصار
Create a Desktop or Start menu shortcut that starts the game with this runner. ||| أنشئ اختصارًا على سطح المكتب أو في قائمة ابدأ يشغّل اللعبة بهذا المشغّل.
Create a Desktop or Start menu shortcut that starts the game with this CNF version and console. ||| أنشئ اختصارًا على سطح المكتب أو في قائمة ابدأ يشغّل اللعبة بإصدار CNF هذا وهذا الكونسول.
Create shortcut ||| إنشاء اختصار
Could not determine the launcher executable path. ||| تعذّر تحديد مسار الملف التنفيذي للانشر.
Desktop ||| سطح المكتب
Start menu ||| قائمة ابدأ
Keep the launcher minimized ||| إبقاء اللانشر مصغّرًا
Start the launcher in the tray ||| تشغيل اللانشر في منطقة الإشعارات
Close the launcher once the game has started ||| إغلاق اللانشر بعد بدء اللعبة
Close the launcher when the game exits ||| إغلاق اللانشر عند الخروج من اللعبة
Create ||| إنشاء
Choose the Desktop, the Start menu or both. ||| اختر سطح المكتب أو قائمة ابدأ أو كليهما.
Starts the game with this runner, the same as pressing Launch or Play here. Put it on: ||| يشغّل اللعبة بهذا المشغّل، تمامًا مثل الضغط على التشغيل أو لعب هنا. ضعه في:
While the game runs: ||| أثناء تشغيل اللعبة:
Shortcut created: ||| تم إنشاء الاختصار:
Could not create: ||| تعذّر الإنشاء:
Add the launcher to your Steam library, or a runner that starts the game straight away. ||| أضف اللانشر إلى مكتبة Steam، أو مشغّلًا يبدأ اللعبة مباشرة.
Play in Steam starts ||| زر اللعب في Steam يشغّل
What Play in Steam starts ||| ما يشغّله زر اللعب في Steam
Americas Launcher only ||| Americas Launcher فقط
The launcher starts hidden, with an icon by the clock. Click the icon to open it. ||| يبدأ اللانشر مخفيًا مع أيقونة بجانب الساعة. انقر على الأيقونة لفتحه.
The launcher closes as soon as the game is running. Steam then cannot track the game itself. ||| يُغلق اللانشر بمجرد تشغيل اللعبة. لن يتمكن Steam حينها من تتبّع اللعبة بنفسه.
Steam then sees the game end, so playtime and the Playing status are right. ||| يرى Steam حينها انتهاء اللعبة، فيكون وقت اللعب وحالة «يلعب» صحيحين.
Adds a shortcut to Steam for what is picked above. Steam must be closed while it is added. ||| يضيف اختصارًا إلى Steam لما تم اختياره أعلاه. يجب إغلاق Steam أثناء الإضافة.
The game's splash image was not found, so Steam shows its own library art. ||| لم يُعثر على صورة البداية للعبة، لذا يعرض Steam صور المكتبة الخاصة به.
The library art could not be written for every account (see the log). ||| تعذّرت كتابة صور المكتبة لكل الحسابات (راجع السجل).
Added "{0}" to {n0} Steam account(s). ||| تمت إضافة "{0}" إلى {n0} من حسابات Steam.
Updated "{0}" in {n0} Steam account(s). ||| تم تحديث "{0}" في {n0} من حسابات Steam.
Show Americas Launcher ||| إظهار Americas Launcher
Exit ||| خروج
{0} could not be updated. Check the messages in the launcher. ||| تعذّر تحديث {0}. راجع الرسائل في اللانشر.
Could not select {0}. Open its card in the launcher and try again. ||| تعذّر اختيار {0}. افتح بطاقته في اللانشر وحاول مرة أخرى.
Start the launcher in the tray: ON ||| تشغيل اللانشر في منطقة الإشعارات: تشغيل
Start the launcher in the tray: OFF ||| تشغيل اللانشر في منطقة الإشعارات: إيقاف
Close the launcher once the game has started: ON ||| إغلاق اللانشر بعد بدء اللعبة: تشغيل
Close the launcher once the game has started: OFF ||| إغلاق اللانشر بعد بدء اللعبة: إيقاف
Close the launcher when the game exits: ON ||| إغلاق اللانشر عند الخروج من اللعبة: تشغيل
Close the launcher when the game exits: OFF ||| إغلاق اللانشر عند الخروج من اللعبة: إيقاف
Larp More Better is not installed. Install it on the Larp Based page first. ||| Larp More Better غير مثبّت. ثبّته من صفحة Larp Based أولًا.
Put the runner's name in the shortcut's name ||| أضف اسم المشغّل إلى اسم الاختصار
Off: the shortcut is named after the game only. A shortcut for another runner then gets the same name and replaces it. ||| عند الإيقاف: يحمل الاختصار اسم اللعبة فقط. سيحمل اختصار مشغّل آخر حينها الاسم نفسه ويحلّ محله.
Create a Desktop or Start menu shortcut that starts Larp More Better with this console. ||| أنشئ اختصارًا على سطح المكتب أو في قائمة ابدأ يشغّل Larp More Better بهذا الكونسول.
Fix ||| إصلاح
Check for updates ||| البحث عن تحديثات
FRAME GENERATION ||| توليد الإطارات
FRAME RATE ||| معدل الإطارات
GAME EXE (game_scarlett_master.exe) ||| ملف تشغيل اللعبة (game_scarlett_master.exe)
Launch Options ||| خيارات التشغيل
The newest release whose tag starts with v. ||| أحدث إصدار يبدأ وسمه بحرف v.
Pick any release whose tag starts with v, from the list. ||| اختر أي إصدار يبدأ وسمه بحرف v من القائمة.
The game's F10 menu: picture, upscaling, latency, ray tracing and the rest. ||| قائمة F10 في اللعبة: الصورة، والتكبير، وزمن الاستجابة، وتتبع الأشعة، وغيرها.
Hide this notice ||| إخفاء هذا التنبيه
Found automatically: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. The folder cannot be changed here. ||| تم العثور عليه تلقائياً: %LOCALAPPDATA%\larp-more-better\data\<TITLE_ID>\saves. لا يمكن تغيير المجلد من هنا.
Larp More Better Save folder ||| مجلد حفظ Larp More Better
Installs worldsmith.dll into the runners you choose: Darner, VIctory - Bogdy, Vodka, Vodka-RDNA, Community CNF-Larp and Larp-AMD. Original CNF is not included. Note: For Vodka and Vodka-RDNA, the mod only loads when started from AmericasLauncher. ||| يثبّت worldsmith.dll في المشغّلات التي تختارها: Darner وVIctory - Bogdy وVodka وVodka-RDNA وCommunity CNF-Larp وLarp-AMD. لا يشمل Original CNF. ملاحظة: مع Vodka وVodka-RDNA، لا يُحمَّل المود إلا عند التشغيل من AmericasLauncher.
Trading mod ||| مود التداول
This About section explains what Leonida Exchange is and what its buttons do. It is a trading mod for the game; Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports, so you can read what the mod changes before you install it. ||| يشرح قسم «حول» هذا ما هو Leonida Exchange وما تفعله أزراره. وهو مود تداول للعبة؛ يضيفه «تثبيت» إلى المشغّل الذي تختاره، ويرفع «تحديث» النسخ المثبتة إلى أحدث إصدار، ويزيله «حذف» مرة أخرى. يفتح «GitHub» صفحة المشروع مع شيفرته المصدرية وملاحظات الإصدار وتقارير الأخطاء، حتى تقرأ ما الذي يغيّره المود قبل تثبيته.
Installs Leonida Exchange 1.1.0 (VISE 0.6.0) into the runner you choose. Needs game build 1.0.2.1. The author's compatibility list does not include VIctory - Bogdy, so it is not tested there. Close the game before you install or delete. ||| يثبّت Leonida Exchange 1.1.0 (VISE 0.6.0) في المشغّل الذي تختاره. يحتاج إصدار اللعبة 1.0.2.1. قائمة التوافق لدى المؤلف لا تتضمن VIctory - Bogdy، لذا لم يُختبر عليه. أغلق اللعبة قبل التثبيت أو الحذف.
Delete removes only the files the launcher installed and restores the files it replaced. Your saves and LeonidaExchange.history are kept. ||| يحذف «حذف» الملفات التي ثبّتها المشغّل فقط، ويستعيد الملفات التي استبدلها. تبقى حفظاتك وملف LeonidaExchange.history محفوظة.
Truekeys does not work in some missions and may prevent you from completing them. Mod makers are working on these issues. ||| لا يعمل Truekeys في بعض المهام وقد يمنعك من إكمالها. مطورو المودات يعملون على حل هذه المشكلات.
Menyoo may trigger a virus warning as a false positive. If you cannot download it, try another mod. Mod makers are working on this issue. ||| قد يُظهر Menyoo تحذيراً من فيروس بشكل خاطئ (إنذار كاذب). إن تعذّر عليك تنزيله فجرّب مودا آخر. مطورو المودات يعملون على هذه المشكلة.
Add a mod: a zip, a .dll or a .asi ||| إضافة مود: ملف zip أو ‏.dll أو ‏.asi
VIctory - Bogdy Mods Folder ||| مجلد مودات VIctory - Bogdy
A zip keeps its own layout: a mods folder inside it goes here, anything else goes beside victory-amd.exe. A .dll goes here, a .asi goes beside the game. The data folder is never written by a mod. ||| ملف zip يحتفظ بترتيبه الخاص: مجلد mods الموجود داخله يوضع هنا، وأي شيء آخر يوضع بجوار victory-amd.exe. ملف ‏.dll يوضع هنا، وملف ‏.asi يوضع بجوار اللعبة. لا يكتب أي مود في مجلد البيانات أبداً.
Launcher settings ||| إعدادات المشغّل
The version you have, when the launcher looks for a new one, where the game is, and the launch options of each runner. ||| الإصدار الذي لديك، ومتى يبحث المشغّل عن إصدار جديد، ومكان اللعبة، وخيارات التشغيل لكل مشغّل.
When on, the launcher opens filling the screen every time it starts. Turn it off to open it in a normal window. ||| عند التفعيل، يفتح المشغّل بملء الشاشة في كل مرة يبدأ فيها. أوقفه ليفتح في نافذة عادية.
%LocalAppData%\larp\cache ||| %LocalAppData%\larp\cache
(on a controller, hold ||| (على وحدة التحكم، اضغط مع الاستمرار على
, then press ||| ، ثم اضغط
. Install asks which runners to put it in. Only runners that are already installed can be picked. The installer is VISE's own Install-VISE.cmd, from the newest VISE release, and it keeps your vise.ini and settings. ||| . يسألك «تثبيت» في أي المشغّلات تضعه. يمكن اختيار المشغّلات المثبتة فقط. المثبِّت هو Install-VISE.cmd الخاص بـ VISE، من أحدث إصدار لـ VISE، ويحتفظ بملف vise.ini وإعداداتك.
; if F7 clashes with another mod, change open_key in menyooStuff\menyooConfig.ini. ||| ؛ إذا تعارض F7 مع مود آخر، فغيّر open_key في menyooStuff\menyooConfig.ini.
Americas Launcher ||| Americas Launcher
Build commit ||| التزام البناء
CNF ||| CNF
Català ||| Català
Character editor: change your character's looks in the game, such as body, face and outfit. Install asks which runner it is for. Open the editor in the game with ||| محرر الشخصية: غيّر مظهر شخصيتك في اللعبة، مثل الجسم والوجه والملابس. يسألك «تثبيت» لأي مشغّل هو. افتح المحرر داخل اللعبة باستخدام
Checks whether a newer release is available. ||| يتحقق مما إذا كان هناك إصدار أحدث متاح.
Console ||| الكونسول
Copy ||| نسخ
D-pad Right ||| الأسهم: يمين
DLSS ||| dlss
Darner ||| Darner
Delete removes VISE files from the runners. Mods that use VISE (Custom Radio, Leonida Exchange, Ober Driver, Portwatch mods) stop working until VISE is installed again. ||| يحذف «حذف» ملفات VISE من المشغّلات. ستتوقف المودات التي تستخدم VISE (Custom Radio وLeonida Exchange وOber Driver ومودات Portwatch) عن العمل حتى يُعاد تثبيت VISE.
Deutsch ||| Deutsch
Do not use it together with another keyboard and mouse mod (for example Truekeys). They change the same controls and fight. ||| لا تستخدمه مع مود آخر للوحة المفاتيح والفأرة (مثل Truekeys)، لأنهما يغيّران نفس عناصر التحكم ويتعارضان.
Download the runtime files next to the game exe. ||| نزّل ملفات التشغيل بجوار ملف تشغيل اللعبة.
English ||| English
Español ||| Español
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. ||| بالنسبة إلى Darner، فعّل المودات عند السؤال أثناء التثبيت. يمكنك أيضاً تغيير «Load mods» من إعدادات اللعبة ← إعدادات أخرى ← الأدوات.
Français ||| Français
Galego ||| Galego
Game Extension ||| امتداد اللعبة
PC Specific and Fixes ||| خاص بالكمبيوتر وإصلاحات
Game folder ||| مجلد اللعبة
Game settings ||| إعدادات اللعبة
Gimzzy ||| gimzzy
High-End-PC ||| High-End-PC
In-game GPS routing and minimap zoom ||| توجيه GPS داخل اللعبة وتكبير الخريطة المصغرة
Insert ||| Insert
Italiano ||| Italiano
JF PC Native Controls ||| JF PC Native Controls
Kerosene ||| Kerosene
Kerosene is a gameplay mod that adds an in-game menu of gameplay tools to the runners it supports. Install asks which runner it is for, and Update moves installed copies to the newest release. Open its menu in the game with ||| Kerosene مود لعب يضيف قائمة داخل اللعبة بأدوات اللعب إلى المشغّلات التي يدعمها. يسألك «تثبيت» لأي مشغّل هو، ويرفع «تحديث» النسخ المثبتة إلى أحدث إصدار. افتح قائمته داخل اللعبة باستخدام
Keybind settings ||| إعدادات اختصارات المفاتيح
LMB ||| LMB
Larp Based ||| Larp Based
Larp More Better ||| Larp More Better
Larp More Better Mods Folder ||| مجلد مودات Larp More Better
Larpcity ||| Larpcity
Launch with Series S or Series X, get the runtime files, install or update. ||| شغّل باستخدام Series S أو Series X، ونزّل ملفات التشغيل، ثم ثبّت أو حدّث.
Leonida Exchange ||| Leonida Exchange
Leonida Exchange is a trading mod for the game. Install adds it to the runner you choose, Update moves installed copies to the newest release, and Delete removes it again. GitHub opens the project page with its source, release notes and bug reports. ||| Leonida Exchange مود تداول للعبة. يضيفه «تثبيت» إلى المشغّل الذي تختاره، ويرفع «تحديث» النسخ المثبتة إلى أحدث إصدار، ويزيله «حذف» مرة أخرى. يفتح «GitHub» صفحة المشروع مع شيفرته المصدرية وملاحظات الإصدار وتقارير الأخطاء.
Linux ||| Linux
Menyoo DX12 ||| Menyoo DX12
MiniXS ||| minixs
Mods for VIctory and the larp runners ||| مودات VIctory ومشغّلات Larp
Native keyboard and mouse ||| لوحة المفاتيح والفأرة الأصلية
Native keyboard and mouse for the game. Keys and mouse buttons go to the game's own actions, so each action can have its own key, the on-screen prompts show that key, and the mouse turns the camera 1:1. Also: steering with the mouse in vehicles, a touchscreen phone you tap with the mouse, and mouse minigames such as the gym, pool and fishing. ||| دعم لوحة المفاتيح والفأرة الأصلية في اللعبة. تُرسل المفاتيح وأزرار الفأرة إلى إجراءات اللعبة نفسها، فيمكن لكل إجراء أن يملك مفتاحه الخاص، وتعرض التلميحات على الشاشة هذا المفتاح، وتحرّك الفأرة الكاميرا بنسبة 1:1. كذلك: التوجيه بالفأرة في المركبات، وهاتف بشاشة لمس تنقر عليه بالفأرة، وألعاب فرعية بالفأرة مثل الصالة الرياضية والبلياردو وصيد الأسماك.
Nederlands ||| Nederlands
Ober Driver ||| Ober Driver
Ober Driver is a VISE script. Vise Mod must be installed in the runner first. ||| Ober Driver سكربت VISE. يجب تثبيت Vise Mod في المشغّل أولاً.
Ober Driver is a ride-hailing job on the phone. Start a shift in its Ober Driver app, take or decline ride offers with a pickup and a destination, and drive fares in almost any vehicle. Fares wait outside or come out of the door, find their way to your car, and react to how you drive. Pay and tips go to your BuckMe account or in cash, and stats are kept per save. Install copies the scripts into each runner you choose. Check for updates compares with the newest release, and Delete removes only the Ober Driver files. ||| Ober Driver وظيفة لنقل الركاب عبر الهاتف. ابدأ مناوبة في تطبيق Ober Driver الخاص بها، واقبل عروض الرحلات أو ارفضها مع نقطة انطلاق ووجهة، وقُد الركاب في أي مركبة تقريباً. ينتظر الركاب خارجاً أو يخرجون من الباب، ويجدون طريقهم إلى سيارتك، ويتفاعلون مع طريقة قيادتك. تذهب الأجرة والبقشيش إلى حسابك في BuckMe أو نقداً، وتُحفظ الإحصائيات لكل حفظ. ينسخ «تثبيت» السكربتات إلى كل مشغّل تختاره. يقارن «التحقق من التحديثات» مع أحدث إصدار، ويحذف «حذف» ملفات Ober Driver فقط.
Open settings ||| فتح الإعدادات
Open the Larp More Better GitHub page in your browser. ||| افتح صفحة Larp More Better على GitHub في متصفحك.
Other Runners ||| مشغّلات أخرى
PS5 Pro ||| PS5 Pro
PandaMart ||| PandaMart
PandaMart adds a shop to VODKA's story mode. Its phone app sells cars, homes, businesses, boats and furniture from the Pandakea catalog. Open the phone in the game to browse and buy. It works offline, in story mode only. Install copies the mod into Vodka. The first install downloads the full package; later installs and updates download only the DLL. ||| يضيف PandaMart متجراً إلى وضع القصة في VODKA. يبيع تطبيق الهاتف الخاص به سيارات ومنازل وأعمالاً وقوارب وأثاثاً من كتالوج Pandakea. افتح الهاتف داخل اللعبة للتصفح والشراء. يعمل دون اتصال، وفي وضع القصة فقط. ينسخ «تثبيت» المود إلى Vodka. يُنزّل التثبيت الأول الحزمة كاملة، أما التثبيتات والتحديثات اللاحقة فتنزّل ملف DLL فقط.
Phone Apps ||| تطبيقات الهاتف
Pick a release from the list. ||| اختر إصداراً من القائمة.
Polski ||| Polski
Português (BR) ||| Português (BR)
Press ||| اضغط
Remove JF PC Native Controls ||| إزالة JF PC Native Controls
Remove Ober Driver from the runners ||| إزالة Ober Driver من المشغّلات
Remove VISE from the runners ||| إزالة VISE من المشغّلات
Remove the ViceX files (only the ones ViceX added) ||| إزالة ملفات ViceX (فقط التي أضافها ViceX)
Remove x3GPS.dll (only the copy the launcher made) ||| إزالة x3GPS.dll (فقط النسخة التي أنشأها المشغّل)
Ride-hailing job ||| وظيفة نقل الركاب
Runner ||| المشغّل
Shop mod ||| مود متجر
Steam ||| Steam
SumoNoir Achievements ||| SumoNoir Achievements
The game's graphics options (resolution, frame rate, upscaler and more). ||| خيارات رسومات اللعبة (الدقة ومعدل الإطارات ومُرقّي الدقة وغيرها).
The mods folder of Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). Shown once Larp More Better is installed. The folder cannot be changed here. ||| مجلد مودات Larp More Better (%LOCALAPPDATA%\larp-more-better\mods). يظهر بعد تثبيت Larp More Better. لا يمكن تغيير المجلد من هنا.
The newest release. ||| أحدث إصدار.
Trainer and Online Co-Op menu for DirectX 12 runners. Spawn vehicles and characters, change player and world options, and play together online in co-op sessions. Install asks which runner it is for. Open it in the game with ||| قائمة المدرب والتعاون عبر الإنترنت لمشغّلات DirectX 12. استدعاء المركبات والشخصيات، وتغيير خيارات اللاعب والعالم، واللعب معاً عبر الإنترنت في جلسات التعاون. يسألك «تثبيت» لأي مشغّل هو. افتحها داخل اللعبة باستخدام
Trainer menu and script loader ||| قائمة المدرب ومحمّل السكربتات
Trainers ||| المدربون
Update now ||| التحديث الآن
VIctory - Bogdy ||| VIctory - Bogdy
Version: - ||| الإصدار: -
ViceX ||| ViceX
ViceX is a free story mode trainer for GTA VI: 438 options in 12 languages, no telemetry. Press ||| ViceX هو مدرب مجاني لوضع القصة في GTA VI: 438 خيارًا بـ 12 لغة، دون أي قياس عن بُعد. اضغط
in the game to open the menu. ||| داخل اللعبة لفتح القائمة.
Vise Mod ||| Vise Mod
Vise Mod is the script extender that the trainer menu, Luau scripts and many mods run on. Open the trainer menu in the game with ||| Vise Mod هو موسّع السكربتات الذي تعمل عليه قائمة المدرب وسكربتات Luau وكثير من المودات. افتح قائمة المدرب داخل اللعبة باستخدام
Vodka ||| vodka
Windows-AMD ||| Windows-AMD
Windows-Arc ||| Windows-Arc
Windows-Nvidia ||| Windows-Nvidia
World Smith Trainer VI adds a trainer menu you open from inside the game, with options you switch on while you play. Install downloads worldsmith.dll and copies it into each runner you choose. Only runners that are installed are offered. Restart the game, then press ||| يضيف World Smith Trainer VI قائمة مدرب تفتحها من داخل اللعبة، مع خيارات تفعّلها أثناء اللعب. ينزّل «تثبيت» worldsmith.dll وينسخه إلى كل مشغّل تختاره. لا تُعرض إلا المشغّلات المثبتة. أعد تشغيل اللعبة، ثم اضغط
for Darner, and ||| لـ Darner، و
for ReVIctory. ||| لـ ReVIctory.
for Vodka, Larpcity, Larp More Better, Larp-AMD, MiniXS, Gimzzy and Original CNF, ||| لـ Vodka وLarpcity وLarp More Better وLarp-AMD وMiniXS وGimzzy وOriginal CNF،
opens and closes its menu. Works on game build 1.0.2.1 only. ||| تفتح القائمة وتغلقها. يعمل على إصدار اللعبة 1.0.2.1 فقط.
while you play to open the key menu. Click a key, then press the new one. Keybind settings opens native-bindings.ini, where the keys are kept. ||| أثناء اللعب لفتح قائمة المفاتيح. انقر على مفتاح، ثم اضغط المفتاح الجديد. تفتح «إعدادات اختصارات المفاتيح» الملف native-bindings.ini الذي تُحفظ فيه المفاتيح.
x3GPS ||| x3GPS
x3GPS improves the in-game GPS. Its route takes sensible roads, including wrong-way roads, and heads for the better side of the pin. It plans by shortest distance rather than quickest, and lets you set the minimap zoom. Key: ||| x3GPS يحسّن GPS داخل اللعبة. يسلك مساره طرقاً منطقية، بما في ذلك الطرق عكسية الاتجاه، ويتجه نحو الجانب الأفضل من الدبوس. يخطط حسب أقصر مسافة لا أسرع وقت، ويتيح لك ضبط تكبير الخريطة المصغرة. المفتاح:
Add JF PC Native Controls to which runner? ||| أضف JF PC Native Controls إلى أي مشغّل؟
Adds the Ultimate Edition and Vice City Pack store ids to the launch options ( ||| يضيف معرّفات المتجر الخاصة بـ Ultimate Edition وVice City Pack إلى خيارات التشغيل (
Auto Save cannot replace a shared saves folder. ||| لا يمكن للحفظ التلقائي أن يستبدل مجلد حفظ مشترك.
Automatic backup: ||| نسخ احتياطي تلقائي:
CNF-Larp was copied to ||| تم نسخ CNF-Larp إلى
Check failed: ||| فشل التحقق:
Check the Custom Runner URL and source folder ||| تحقق من رابط المشغّل المخصص ومجلد المصدر
Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded. ||| يقارن أحدث إصدار من VIctory - Bogdy بالإصدار المثبت. لا يتم تنزيل أي شيء.
Choose a VIctory - Bogdy mod ||| اختر مود VIctory - Bogdy
Choose a VIctory - Bogdy release to install: ||| اختر إصدار VIctory - Bogdy للتثبيت:
Choose a release to install. ||| اختر إصداراً للتثبيت.
Choose a release: ||| اختر إصداراً:
Choose the saves folder ||| اختر مجلد الحفظ
Choose your graphics card. The runtime files, launch options and game settings are set for it. ||| اختر بطاقة الرسوميات لديك. تُضبط ملفات التشغيل وخيارات التشغيل وإعدادات اللعبة لها.
Close any running game and wait for save or folder operations to finish before restoring. ||| أغلق أي لعبة تعمل وانتظر حتى تنتهي عمليات الحفظ أو المجلدات قبل الاستعادة.
Close any running game and wait for save or folder operations to finish first. ||| أغلق أي لعبة تعمل وانتظر انتهاء عمليات الحفظ أو المجلدات أولاً.
Close the game first, then install JF PC Native Controls. ||| أغلق اللعبة أولاً، ثم ثبّت JF PC Native Controls.
Close the game first, then install PandaMart. ||| أغلق اللعبة أولاً، ثم ثبّت PandaMart.
Close the game first, then remove JF PC Native Controls. ||| أغلق اللعبة أولاً، ثم أزل JF PC Native Controls.
Close the game first, then remove PandaMart. ||| أغلق اللعبة أولاً، ثم أزل PandaMart.
Cool Start failed: ||| فشل Cool Start:
Could not check for updates. See the log. ||| تعذّر التحقق من التحديثات. راجع السجل.
Could not check the release page: ||| تعذّر فحص صفحة الإصدار:
Could not delete darner.exe: ||| تعذّر حذف darner.exe:
Could not delete everything about ReVIctory: ||| تعذّر حذف كل ما يخص ReVIctory:
Could not delete everything about darner: ||| تعذّر حذف كل ما يخص darner:
Could not delete everything: ||| تعذّر حذف كل شيء:
Could not delete victory.exe: ||| تعذّر حذف victory.exe:
Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| تعذّر تحديد مجلد بيانات Vodka. تحقق من LARP_DATA_DIR في خيارات التشغيل.
Could not download Custom Radio with Vise Mod: ||| تعذّر تنزيل Custom Radio with Vise Mod:
Could not download Kerosene: ||| تعذّر تنزيل Kerosene:
Could not download Menyoo DX12: ||| تعذّر تنزيل Menyoo DX12:
Could not find the Vodka data folder. Check LARP_DATA_DIR in Launch Options. ||| تعذّر العثور على مجلد بيانات Vodka. تحقق من LARP_DATA_DIR في خيارات التشغيل.
Could not get the Custom Radio with Vise Mod installer to remove it: ||| تعذّر الحصول على مثبّت Custom Radio with Vise Mod لإزالته:
Could not install SumoNoir Achievements: ||| تعذّر تثبيت SumoNoir Achievements:
Could not install World Smith Trainer VI: ||| تعذّر تثبيت World Smith Trainer VI:
Could not load the other releases from the release page: ||| تعذّر تحميل الإصدارات الأخرى من صفحة الإصدار:
Could not load the saves list: ||| تعذّر تحميل قائمة الحفظ:
Could not move CNF-Larp: ||| تعذّر نقل CNF-Larp:
Could not move everything: ||| تعذّر نقل كل شيء:
Could not move the MiniXS folder: ||| تعذّر نقل مجلد MiniXS:
Could not move the Vodka folder: ||| تعذّر نقل مجلد Vodka:
Could not move the file: ||| تعذّر نقل الملف:
Could not open browser: ||| تعذّر فتح المتصفح:
Could not open native-bindings.ini: ||| تعذّر فتح native-bindings.ini:
Could not open the file: ||| تعذّر فتح الملف:
Could not open the folder: ||| تعذّر فتح المجلد:
Could not open the music folder: ||| تعذّر فتح مجلد الموسيقى:
Could not open truekeys.ini: ||| تعذّر فتح truekeys.ini:
Could not read local saves: ||| تعذّر قراءة الحفظات المحلية:
Could not read settings: ||| تعذّر قراءة الإعدادات:
Could not read the Custom Radio with Vise Mod release page: ||| تعذّر قراءة صفحة إصدار Custom Radio with Vise Mod:
Could not read the Custom Radio with Vise Mod releases: ||| تعذّر قراءة إصدارات Custom Radio with Vise Mod:
Could not read the Ober Driver release page: ||| تعذّر قراءة صفحة إصدار Ober Driver:
Could not read the SumoNoir Achievements release page: ||| تعذّر قراءة صفحة إصدار SumoNoir Achievements:
Could not read the SumoNoir Achievements releases: ||| تعذّر قراءة إصدارات SumoNoir Achievements:
Could not read the VISE release page: ||| تعذّر قراءة صفحة إصدار VISE:
Could not read the World Smith Trainer VI release page: ||| تعذّر قراءة صفحة إصدار World Smith Trainer VI:
Could not read the World Smith Trainer VI releases: ||| تعذّر قراءة إصدارات World Smith Trainer VI:
Could not rename the folder to CNF-Larp: ||| تعذّر إعادة تسمية المجلد إلى CNF-Larp:
Could not start darner.exe: ||| تعذّر تشغيل darner.exe:
Could not start the Custom Radio with Vise Mod installer: ||| تعذّر تشغيل مثبّت Custom Radio with Vise Mod:
Could not start the Kerosene script: ||| تعذّر تشغيل سكربت Kerosene:
Could not start the Menyoo installer: ||| تعذّر تشغيل مثبّت Menyoo:
Delete Achievements.dll from: ||| احذف Achievements.dll من:
Delete everything in the mods folder of ||| احذف كل شيء في مجلد mods الخاص بـ
Delete failed: ||| فشل الحذف:
Delete worldsmith.dll from: ||| احذف worldsmith.dll من:
Download ||| تنزيل
Download the newest Stable or Experimental source and build it. ||| نزّل أحدث مصدر Stable أو Experimental وابنِه.
Download the runtime files for Larp More Better. "Download all" puts every file in its bin folder, next to larp.exe. ||| نزّل ملفات التشغيل الخاصة بـ Larp More Better. يضع "تنزيل الكل" كل ملف في مجلد bin الخاص به، بجوار larp.exe.
Downloads the newest VIctory - Bogdy release and unpacks it into ||| ينزّل أحدث إصدار من VIctory - Bogdy ويفك ضغطه داخل
ERROR: ||| خطأ:
Failed to delete FoxHound: ||| فشل حذف FoxHound:
First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. ||| عند التشغيل الأول فقط: يقوم Vodka-RDNA بتجميع الـ shader على بطاقة AMD لديك. قد يستغرق ذلك من 10 إلى 25 دقيقة، والتحميل يكون بطيئاً، لذا لا تُغلقه.
GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway? ||| لم يُرجع GitHub قيمة SHA-256 لتنزيل PandaMart هذا، لذا لا يمكن التحقق منه. هل تريد تثبيته على أي حال؟
Input: ||| الإدخال:
Install " ||| تثبيت "
Install Larp More Better first. ||| ثبّت Larp More Better أولاً.
Install VISE into the runners you pick. Runners that are not installed cannot be picked. ||| ثبّت VISE في المشغّلات التي تختارها. لا يمكن اختيار المشغّلات غير المثبتة.
Install VIctory - Bogdy first (Install / Update). ||| ثبّت VIctory - Bogdy أولاً (تثبيت / تحديث).
Install ViceX ||| تثبيت ViceX
Install Vodka first. PandaMart goes into the mods folder beside vodka.exe. ||| ثبّت Vodka أولاً. يوضع PandaMart في مجلد mods بجوار vodka.exe.
Install cancelled because a game, backup, or folder operation started while downloading. ||| أُلغي التثبيت لأن عملية لعبة أو نسخ احتياطي أو مجلد بدأت أثناء التنزيل.
Install cancelled. ||| أُلغي التثبيت.
Install did not finish. Check the log. ||| لم يكتمل التثبيت. راجع السجل.
Install failed: ||| فشل التثبيت:
Install the Ober Driver script into the runners you pick. Runners without VISE 0.9.0 or newer cannot be picked. ||| ثبّت سكربت Ober Driver في المشغّلات التي تختارها. لا يمكن اختيار المشغّلات التي لا تحتوي على VISE 0.9.0 أو أحدث.
Install x3GPS ||| تثبيت x3GPS
Installed (manual install). ||| مثبّت (تثبيت يدوي).
LARP_DATA_DIR ||| LARP_DATA_DIR
LarpCity · ||| LarpCity ·
Leonida Exchange could not be installed: ||| تعذّر تثبيت Leonida Exchange:
May not work for all runners. Known to work on Vodka, Larpcity, Larp More Better, and Original Larp. ||| قد لا يعمل مع جميع المشغّلات. المعروف أنه يعمل على Vodka وLarpcity وLarp More Better وOriginal Larp.
NV-Profile ||| NV-Profile
NV-Profile did not start: ||| لم يبدأ NV-Profile:
NVIDIA driver profile ||| ملف تعريف تشغيل NVIDIA
NVIDIA profile command timed out. ||| انتهت مهلة أمر ملف تعريف NVIDIA.
NVIDIA profile query timed out. ||| انتهت مهلة استعلام ملف تعريف NVIDIA.
NVIDIA profile… ||| ملف تعريف NVIDIA…
NVIDIA shader heap unavailable. ||| مساحة shader heap الخاصة بـ NVIDIA غير متاحة.
New Setup: MiniXS ||| إعداد جديد: MiniXS
No Custom Radio with Vise Mod release with ||| لا يوجد إصدار Custom Radio with Vise Mod يحمل
No ViceX release with a vX.Y.Z tag was found. ||| لم يُعثر على إصدار ViceX يحمل وسم vX.Y.Z.
No release with a zip was found on the release page. ||| لم يُعثر على أي إصدار يحتوي على zip في صفحة الإصدار.
No runner has VISE 0.9.0 or newer installed. Install VISE first (Vise Mod card). ||| لا يوجد مشغّل مثبت عليه VISE 0.9.0 أو أحدث. ثبّت VISE أولاً (بطاقة Vise Mod).
No saves folder yet: ||| لا يوجد مجلد حفظ بعد:
No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first. ||| لا يوجد مشغّل مدعوم مثبت بعد. ثبّت Vodka أو Vodka-RDNA أو Larpcity أو Larp More Better أو VIctory - Bogdy أولاً.
No supported runner was found on this computer. ||| لم يُعثر على أي مشغّل مدعوم على هذا الكمبيوتر.
No verified saves folder is available for the selected runners. ||| لا يوجد مجلد حفظ موثّق متاح للمشغّلات المختارة.
No x3GPS release with a vX.Y.Z tag was found. ||| لم يُعثر على إصدار x3GPS يحمل وسم vX.Y.Z.
Not saved: ||| لم يُحفظ:
Other mods in these runners still use VISE: ||| مودات أخرى في هذه المشغّلات ما زالت تستخدم VISE:
Output: ||| المخرجات:
Pre-Settings did not finish: ||| لم تكتمل الإعدادات المسبقة:
PresentMon ||| PresentMon
Re-Save failed: ||| فشلت إعادة الحفظ:
Re-Saved: ||| أُعيد الحفظ:
Remove Leonida Exchange from: ||| أزل Leonida Exchange من:
Remove PandaMart from VODKA's mods folder? Its DLL and catalog are deleted. pandamart.ini (your settings) and your saves are kept. ||| هل تريد إزالة PandaMart من مجلد mods الخاص بـ VODKA؟ سيتم حذف ملف DLL والكتالوج الخاصين به. يبقى pandamart.ini (إعداداتك) وحفظاتك محفوظة.
Removed the ViceX files. ||| أُزيلت ملفات ViceX.
Removed x3GPS. ||| أُزيل x3GPS.
Restore " ||| استعادة "
Runtime - ||| وقت التشغيل -
Runtime - Larp More Better ||| وقت التشغيل - Larp More Better
SHA-256 ||| SHA-256
Select ||| اختيار
Select Modmee Version ||| اختر إصدار Modmee
Select Version - VIctory - Bogdy ||| اختر الإصدار - VIctory - Bogdy
Select version ||| اختيار الإصدار
Set your Game Folder in the launcher settings first. ||| عيّن مجلد اللعبة في إعدادات المشغّل أولاً.
Setting up Pre-Settings. Applying the NVIDIA profile… ||| جارٍ إعداد الإعدادات المسبقة. تطبيق ملف تعريف NVIDIA…
Setting up Pre-Settings. Downloading: ||| جارٍ إعداد الإعدادات المسبقة. جارٍ التنزيل:
Setting up Pre-Settings. Writing launch options… ||| جارٍ إعداد الإعدادات المسبقة. كتابة خيارات التشغيل…
Setup complete. Start the game once: its graphics settings are written as soon as the game creates its settings file. ||| اكتمل الإعداد. شغّل اللعبة مرة واحدة: تُكتب إعدادات رسوماتها فور إنشائها لملف الإعدادات.
Setup complete. You can start the game now. ||| اكتمل الإعداد. يمكنك تشغيل اللعبة الآن.
Shader Replace ||| استبدال Shader
Skipped ||| تم التخطي
Something is still running for this runner. Wait until it has finished, or stop the game on its page. ||| شيء ما ما زال يعمل لهذا المشغّل. انتظر حتى ينتهي، أو أوقف اللعبة من صفحتها.
That runner no longer has a saves folder. ||| لم يعد لهذا المشغّل مجلد حفظ.
The Vodka folder was moved to: ||| نُقل مجلد Vodka إلى:
The game's settings file is not there yet. Run Configure and start the game once. ||| ملف إعدادات اللعبة غير موجود بعد. شغّل «Configure» وابدأ اللعبة مرة واحدة.
The previous shared saves were kept at ||| تم الاحتفاظ بالحفظات المشتركة السابقة في
The runtime download did not finish. Nothing else was changed. Check the log, then try again. ||| لم يكتمل تنزيل وقت التشغيل. لم يتغير أي شيء آخر. راجع السجل، ثم حاول مرة أخرى.
The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts. ||| نفس الخيارات الموجودة في قائمة F10 الخاصة باللعبة. تُحفظ التغييرات فوراً؛ وتقرؤها اللعبة عند بدء تشغيلها.
The save folder is gone. Start the game once, then press Refresh. ||| مجلد الحفظ غير موجود. شغّل اللعبة مرة واحدة، ثم اضغط «تحديث».
The settings file could not be read: ||| تعذّر قراءة ملف الإعدادات:
The update is ready. It installs when the running install or game has finished. ||| التحديث جاهز. سيُثبَّت عند انتهاء التثبيت أو اللعبة الجارية.
This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| لا يحتوي إصدار JF PC Native Controls هذا على قائمة SHA-256، لذا لا يمكن التحقق من تنزيله. هل تريد تثبيته على أي حال؟
Ultimate Edition ||| Ultimate Edition
Use Pre-Settings - ||| استخدم الإعدادات المسبقة -
Use Pre-Settings for AMD ||| استخدم الإعدادات المسبقة لـ AMD
Use Pre-Settings for Nvidia ||| استخدم الإعدادات المسبقة لـ Nvidia
VISE was not removed, because its installer could not be downloaded: ||| لم تتم إزالة VISE لأن مثبّته تعذّر تنزيله:
ViceX is not installed for any runner. ||| ViceX غير مثبت على أي مشغّل.
Vodka now uses ||| تستخدم Vodka الآن
Wait until LMB has finished. ||| انتظر حتى ينتهي LMB.
Which runner is ViceX for? ||| لأي مشغّل ViceX؟
Which runner is x3GPS for? ||| لأي مشغّل x3GPS؟
darner.exe must be downloaded into the folder where your game files and the game's exe are ||| يجب تنزيل darner.exe إلى المجلد الذي توجد فيه ملفات اللعبة وملف تشغيلها
native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again. ||| يُنشأ native-bindings.ini في أول مرة تبدأ فيها اللعبة مع المود. شغّل اللعبة مرة واحدة، ثم أغلقها، واضغط هذا مرة أخرى.
x3GPS is not installed for any runner. ||| x3GPS غير مثبت على أي مشغّل.
Works with: Darner, Larpcity (Community), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy ||| يعمل مع: Darner, Larpcity (المجتمع), Larp More Better, Larp-AMD, Vodka, Vodka-RDNA, VIctory - Bogdy
Works with: Vodka ||| يعمل مع: Vodka
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS ||| يعمل مع: Vodka, Larpcity (المجتمع), Larp More Better, Larp-AMD, MiniXS
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy ||| يعمل مع: Vodka, Larpcity (المجتمع), Larp More Better, Larp-AMD, Original CNF, Gimzzy
Works with: Vodka, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| يعمل مع: Vodka, Larpcity (المجتمع), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Darner ||| يعمل مع: Vodka, Vodka-RDNA, Larpcity (المجتمع), Larp More Better, Darner
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy ||| يعمل مع: Vodka, Vodka-RDNA, Larpcity (المجتمع), Larp More Better, Larp-AMD, MiniXS, Gimzzy, ReVIctory, Darner, VIctory - Bogdy
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. Install adds it to each of these that is installed. Larpcity, Larp More Better and VIctory - Bogdy get their env.ini changed; your own env.ini is kept as env-old.ini and put back by Delete. ||| يعمل مع: Vodka, Vodka-RDNA, Larpcity (المجتمع), Larp More Better, VIctory - Bogdy. يضيفه التثبيت إلى كل واحد من هؤلاء المثبت. سيتم تغيير env.ini الخاص بـ Larpcity وLarp More Better وVIctory - Bogdy؛ ويُحفظ env.ini الخاص بك كملف env-old.ini ويُعاد عند الحذف.
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| يعمل مع: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (المجتمع), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Works with: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory ||| يعمل مع: Vodka, Vodka-RDNA, Project-Kovak, VIctory - Bogdy, Larpcity (المجتمع), Larp More Better, Larp-AMD, Original CNF, Gimzzy, MiniXS, Darner, ReVIctory
Works with: {0} ||| يعمل مع: {0}
Leonida Exchange: no installed runner was found to update. ||| Leonida Exchange: لم يُعثر على مشغّل مثبّت لتحديثه.
Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page. ||| لم يعد Vodka يعمل من البناء، لذلك حُذفت مودّاتك. أعد تنزيل المودات من صفحة Mods.
# ---- VI:MP: the mod card, the Servers tab and its messages
Install VI:MP ||| تثبيت VI:MP
Stable ||| مستقر
Staging (beta) ||| Staging (تجريبي)
Another version ||| إصدار آخر
Installs the newest stable release and keeps following Stable. ||| يثبّت أحدث إصدار مستقر ويواصل متابعة الإصدارات المستقرة.
Installs the newest beta and keeps following Staging, to play on servers that run it. ||| يثبّت أحدث إصدار تجريبي ويواصل متابعة Staging، للعب على الخوادم التي تستخدمه.
Pick any release and stay on it, to join a server that runs it. ||| اختر أي إصدار وابقَ عليه، للانضمام إلى خادم يستخدمه.
Servers ||| الخوادم
Servers for VI:MP ||| خوادم VI:MP
Opens the list of public servers. ||| يفتح قائمة الخوادم العامة.
Install VI:MP from the Mods tab to see its servers and join them. ||| ثبّت VI:MP من تبويب المودات لترى خوادمه وتنضم إليها.
Install it for a runner, then pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2. ||| ثبّته لأحد المشغّلات، ثم اختر خادمًا من تبويب «خوادم VI:MP» واضغط «انضمام»، أو ابدأ اللعبة واضغط F2.
Pick a server in the Servers for VI:MP tab and press Join, or start the game and press F2 to choose one in the game. ||| اختر خادمًا من تبويب «خوادم VI:MP» واضغط «انضمام»، أو ابدأ اللعبة واضغط F2 لاختيار خادم من داخلها.
Multiplayer for Larp and its forks, with servers and resources in FiveM's style: see each other, drive, fight, chat and talk together. Install asks which runner it is for and keeps VI:MP up to date with its own updater. Host server explains how to run a server. ||| لعب جماعي لـ Larp والمشغّلات المتفرعة منه، بخوادم وموارد على طريقة FiveM: شاهدوا بعضكم، وقودوا، وقاتلوا، وتراسلوا، وتحدّثوا معًا. يسألك «تثبيت» لأي مشغّل هو، ويُبقي VI:MP محدّثًا عبر أداة التحديث الخاصة به. يشرح «Host server» كيفية تشغيل خادم.
Works with: Vodka, Vodka-RDNA, VIctory - Bogdy, Larpcity (Community), Larp More Better, Larp-AMD, Gimzzy, MiniXS ||| يعمل مع: Vodka, Vodka-RDNA, VIctory - Bogdy, Larpcity (المجتمع), Larp More Better, Larp-AMD, Gimzzy, MiniXS
Public VI:MP servers, from  ||| خوادم VI:MP العامة، من 
vimp.app ||| vimp.app
Install VI:MP to join these servers ||| ثبّت VI:MP للانضمام إلى هذه الخوادم
VI:MP is the multiplayer mod these servers run. Install it once for a runner on the Mods page, then Join starts that runner's game on the server you pick. ||| VI:MP هو مود اللعب الجماعي الذي تستخدمه هذه الخوادم. ثبّته مرة واحدة لأحد المشغّلات من صفحة المودات، وبعدها يبدأ «انضمام» اللعبة بذلك المشغّل على الخادم الذي تختاره.
Play on ||| اللعب عبر
Your name ||| اسمك
The name over your head. Empty: VI:MP's own setting, else this PC's name. ||| الاسم الظاهر فوق رأسك. إذا تُرك فارغًا: إعداد VI:MP نفسه، وإلا فاسم هذا الجهاز.
Search ||| بحث
Server ||| الخادم
Players ||| اللاعبون
Server version ||| إصدار الخادم
Official ||| رسمي
Asks for a password ||| يطلب كلمة مرور
Join ||| انضمام
Join server ||| الانضمام إلى الخادم
No servers are online right now. ||| لا توجد خوادم متصلة الآن.
No server matches your search. ||| لا يوجد خادم يطابق بحثك.
{n0} servers · {n1} players · updated {2} ||| الخوادم: {n0} · اللاعبون: {n1} · آخر تحديث {2}
Could not load the list: {0} ||| تعذّر تحميل القائمة: {0}
VI:MP is not installed for any runner yet. Install it now? ||| VI:MP غير مثبّت لأي مشغّل بعد. هل تريد تثبيته الآن؟
A game is already starting or running from the launcher. Close it first. ||| هناك لعبة تبدأ أو تعمل بالفعل من اللانشر. أغلقها أولًا.
{0} runs VI:MP {1} and you have {2}. Switch to {3} and join? ||| يستخدم {0} الإصدار {1} من VI:MP ولديك {2}. هل تريد التبديل إلى {3} والانضمام؟
No joins with {0}: most servers refuse an older version. ||| «لا» ينضم بالإصدار {0}: معظم الخوادم ترفض الإصدارات الأقدم.
Could not switch the version: {0} ||| تعذّر تبديل الإصدار: {0}
Starting {0} on {1}... ||| جارٍ تشغيل {0} على {1}...
{0} is starting on {1}. The game connects once it has loaded. ||| يبدأ {0} على {1}. تتصل اللعبة بعد اكتمال تحميلها.
Could not join: {0} ||| تعذّر الانضمام: {0}
{0} asks for a password. ||| يطلب {0} كلمة مرور.
Which runner is VI:MP for? ||| لأي مشغّل تريد VI:MP؟
Install VI:MP (Old) ||| تثبيت VI:MP (إصدار قديم)
Select VI:MP Version ||| اختيار إصدار VI:MP
Could not read the latest version. ||| تعذّرت قراءة أحدث إصدار.
Check failed: {0} ||| فشل التحقق: {0}
No {0} release found. ||| لم يُعثر على إصدار {0}.
vimp.exe is missing. ||| ملف vimp.exe مفقود.
vimp.exe is missing, so the client cannot be removed. ||| ملف vimp.exe مفقود، لذا لا يمكن إزالة العميل.
Switching VI:MP to {0}... ||| جارٍ تبديل VI:MP إلى {0}...
No VI:MP zip in {0}. ||| لا يوجد ملف zip لـ VI:MP في {0}.
{0} has no vimp.exe. ||| لا يحتوي {0} على vimp.exe.
Installing the client for {0}... ||| جارٍ تثبيت العميل لـ {0}...
Installed for {0}. Join a server from the Servers for VI:MP tab, or start the game and press F2. ||| تم التثبيت لـ {0}. انضم إلى خادم من تبويب «خوادم VI:MP»، أو ابدأ اللعبة واضغط F2.
Delete VI:MP ||| حذف VI:MP
Delete VI:MP from {0}? ||| هل تريد حذف VI:MP من {0}؟
VI:MP is not installed for any runner. ||| VI:MP غير مثبّت لأي مشغّل.
Delete failed: {0} ||| فشل الحذف: {0}
Also delete VI:MP's program files ({0})? ||| هل تريد أيضًا حذف ملفات برنامج VI:MP ({0})؟
VI:MP was deleted. ||| تم حذف VI:MP.
# ---- Save folders of Vodka-RDNA and VIctory - Bogdy, and Lost your saves
Vodka-RDNA Save folder ||| مجلد حفظ Vodka-RDNA
VIctory - Bogdy Save folder ||| مجلد حفظ VIctory - Bogdy
Found automatically: %LOCALAPPDATA%\vodka-rdna\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: ‎%LOCALAPPDATA%\vodka-rdna\data\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Found automatically: VIctory - Bogdy data folder\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| يُعثر عليه تلقائيًا: مجلد بيانات VIctory - Bogdy ثم ‎\<TITLE_ID>\saves‎. يختلف معرّف اللعبة (Title ID) من جهاز لآخر، لذلك يبحث عنه اللانشر نيابةً عنك. لا يمكن تغيير المجلد من هنا.
Lost your saves? Click here ||| فقدت حفظاتك؟ انقر هنا
Moves your saves from the old larp folder into the Vodka folder. ||| ينقل حفظاتك من مجلد larp القديم إلى مجلد Vodka.
Shared saves are on for Vodka. Moving the saves now would break the next launch. ||| الحفظات المشتركة مفعّلة لـ Vodka. نقل الحفظات الآن سيعطّل التشغيل التالي.
Turn shared saves off in Save > Folders first, then press this button again. ||| أوقف الحفظات المشتركة أولًا من الحفظ > المجلدات، ثم اضغط هذا الزر مرة أخرى.
No saves were found in the old larp folder. ||| لم يُعثر على حفظات في مجلد larp القديم.
If you lost your saves, ask for help on Discord: {0} ||| إذا فقدت حفظاتك، فاطلب المساعدة على Discord: {0}
Your saves could not be moved: {0} ||| تعذّر نقل حفظاتك: {0}
Close Vodka and any game windows, then try again. ||| أغلق Vodka وأي نوافذ للعبة، ثم حاول مرة أخرى.
Your saves were recovered. ||| تمت استعادة حفظاتك.
They are now in {0}. ||| هي الآن في {0}.
# ---- Mods page: Skip Player Inputs
Straight into the game, nothing pressed ||| مباشرة إلى اللعبة دون ضغط أي زر
Skips the two presses the game waits for before it starts: the ACCOUNT PICKER / PLAYER start screen, and the "Controller Disconnected" message that would follow it. The game goes straight from the shader compile to loading your most recent save. ||| يتخطى الضغطتين اللتين تنتظرهما اللعبة قبل أن تبدأ: شاشة البداية ACCOUNT PICKER / PLAYER، ورسالة "Controller Disconnected" التي تليها. تنتقل اللعبة مباشرة من تجميع الشيدرات إلى تحميل أحدث حفظ لديك.
No input is sent or made up: the mod runs the game's own code that a press leads to. Any keyboard, mouse or controller works as usual afterwards. ||| لا يُرسل أي إدخال ولا يُزيَّف: يشغّل المود شيفرة اللعبة نفسها التي تؤدي إليها الضغطة. تعمل لوحة المفاتيح أو الفأرة أو وحدة التحكم بعدها كالمعتاد.
Works with: Vodka, Vodka-RDNA, Larpcity (Community), Larp More Better, VIctory - Bogdy. It changes the game's own code in memory, so the runner does not matter. Install asks which one gets it and copies larp_skip_player_inputs.dll into its mods folder. Game build 1.0.2.1 only: on any other build the mod changes nothing. ||| يعمل مع: Vodka وVodka-RDNA وLarpcity (Community) وLarp More Better وVIctory - Bogdy. يغيّر شيفرة اللعبة نفسها في الذاكرة، لذا لا يهم المشغّل. يسأل التثبيت أيّها يحصل عليه وينسخ larp_skip_player_inputs.dll إلى مجلد mods الخاص به. إصدار اللعبة 1.0.2.1 فقط: في أي إصدار آخر لا يغيّر المود شيئًا.
Open log ||| فتح السجل
Remove Skip Player Inputs ||| إزالة Skip Player Inputs
Add Skip Player Inputs to which runner? ||| إلى أي مشغّل تريد إضافة Skip Player Inputs؟
Close the game first, then install Skip Player Inputs. ||| أغلق اللعبة أولًا، ثم ثبّت Skip Player Inputs.
This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| لا تحتوي هذه النسخة من Skip Player Inputs على قائمة SHA-256، لذا لا يمكن التحقق من التنزيل. هل تريد التثبيت على أي حال؟
Skip Player Inputs {0} is installed in {1}. The next start goes straight into the game. ||| تم تثبيت Skip Player Inputs {0} في {1}. التشغيل التالي يدخل اللعبة مباشرة.
The mod writes its log the first time the game starts with it. Start the game once, then press this again. ||| يكتب المود سجله أول مرة تبدأ فيها اللعبة معه. شغّل اللعبة مرة واحدة، ثم اضغط هنا مجددًا.
Could not open the log: {0} ||| تعذّر فتح السجل: {0}
Close the game first, then remove Skip Player Inputs. ||| أغلق اللعبة أولًا، ثم أزل Skip Player Inputs.
Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start. ||| إزالة Skip Player Inputs؟ يُحذف ملف DLL الخاص به من كل مشغّل يحتويه. تعود شاشة البداية في التشغيل التالي.
No Skip Player Inputs release with larp_skip_player_inputs.dll was found. ||| لم يُعثر على نسخة من Skip Player Inputs تحتوي على larp_skip_player_inputs.dll.
Get DLSS Runtime ||| تنزيل ملفات DLSS
Get FSR Runtime ||| تنزيل ملفات FSR
Get SDL3 (Controller Support) ||| تنزيل SDL3 (دعم أذرع التحكم)
Downloading SDL3... ||| جارٍ تنزيل SDL3...
SDL3.dll is in the Darner folder. ||| ملف SDL3.dll موجود في مجلد Darner.
SDL3 download failed. See the log. ||| فشل تنزيل SDL3. راجع السجل.
Download the DLSS, FSR and SDL3 files Darner can use. ||| نزّل ملفات DLSS وFSR وSDL3 التي يمكن لـ Darner استخدامها.
Graphics card ||| بطاقة الرسوميات
Move Runner folder to another location ||| نقل مجلد المشغّل إلى موقع آخر
Check updates for all mods ||| التحقق من تحديثات كل التعديلات
Update all mods ||| تحديث كل التعديلات
Another mod is being installed or checked. Wait for it to finish. ||| يجري تثبيت تعديل آخر أو التحقق منه. انتظر حتى ينتهي.
Close the game first, then update the mods. ||| أغلق اللعبة أولاً ثم حدّث التعديلات.
Checking {0}... ||| جارٍ التحقق من {0}...
Updating {0}... ||| جارٍ تحديث {0}...
Updates available: ||| تحديثات متوفرة:
Updated: ||| تم التحديث:
Could not check or update: ||| تعذّر التحقق أو التحديث:
All installed mods are up to date. ||| كل التعديلات المثبتة محدّثة.
Music in the game's radio ||| موسيقى في راديو اللعبة
""";
}
