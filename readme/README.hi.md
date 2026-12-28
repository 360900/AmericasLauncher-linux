<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>मुझे एक कॉफ़ी पिलाएँ</b></a></h1>
<p align="center"><b>Americas Launcher को सपोर्ट करने और विकसित करने के लिए आप मुझे एक कॉफ़ी पिला सकते हैं। याद रखें, Launcher मुफ़्त है और हमेशा मुफ़्त ही रहेगा!</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">मुझे एक बीयर पिलाएँ</a></h3>
<p align="center"><b>Linux पर गेम चल गया? चीयर्स! Linux पोर्ट का अगला राउंड आपकी तरफ़ से।</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | **हिन्दी** | [Українська](README.uk.md) | [Français](README.fr.md)

## विषय-सूची

- [मुख्य विशेषताएँ](#मुख्य-विशेषताएँ)
- [उपयोग कैसे करें](#उपयोग-कैसे-करें)
  - [1. अपना गेम सेट करें](#1-अपना-गेम-सेट-करें)
  - [2. एक runner चुनें](#2-एक-runner-चुनें)
  - [3. runner इंस्टॉल करें (डाउनलोड और बिल्ड)](#3-runner-इंस्टॉल-करें-डाउनलोड-और-बिल्ड)
  - [4. गेम शुरू करें](#4-गेम-शुरू-करें)
  - [अलग-अलग runner कैसे काम करते हैं](#अलग-अलग-runner-कैसे-काम-करते-हैं)
  - [कस्टम runner](#कस्टम-runner)
  - [Home स्क्रीन पर Quick Play](#home-स्क्रीन-पर-quick-play)
- [समर्थित रनर](#समर्थित-रनर)
- [उपयोग](#उपयोग)
- [लाइसेंस](#लाइसेंस)

# Americas Launcher

एक आधुनिक Windows लॉन्चर जो Windows पर Xbox Series X|S (GDK) कम्पैटिबिलिटी लेयर्स को अपने आप सेटअप, अपडेट, बिल्ड और लॉन्च करता है — लाइव पोर्ट प्रोग्रेस ट्रैकिंग के साथ।

> यह प्रोजेक्ट **केवल उन गेम्स के लिए है जिनके आप कानूनी मालिक हैं**, जो आपके अपने PC पर निकाले गए हैं। Americas Launcher कोई भी गेम, कीज़ या कंसोल SDK फ़ाइलें **शामिल, डाउनलोड या वितरित नहीं** करता है।

![Americas Launcher - Home](../docs/images/home-view.png)


## मुख्य विशेषताएँ

- **आधुनिक 720p UI:** 8 चयन करने योग्य रनर कार्ड के साथ डार्क इंटरफ़ेस।
- **एक-क्लिक इंस्टॉल / अपडेट:** `winget` (Git, Visual Studio C++ Build Tools, Rust) के ज़रिए निर्भरताएँ जाँचता और इंस्टॉल करता है, और रनर को लोकली बिल्ड करता है।
- **एकीकृत कंसोल आउटपुट:** रनर आउटपुट और शेडर/पाइपलाइन संकलन लॉग सीधे लॉन्चर में दिखते हैं।
- **Stop Game:** लॉन्च बटन **Stop Game** में बदल जाता है ताकि आप कभी भी गेम या संकलन रोक सकें।
- **प्रति-रनर सेटिंग्स:** प्रत्येक रनर के लिए अलग **Pipeline**, **Xbox Series X/S**, और **रिज़ॉल्यूशन** (`540p`, `720p`, `1080p`, `2K`, `4K`) विकल्प।
- **लाइव पोर्ट स्थिति:** [Portwatch VI](https://portwatch-vi.xyz/) द्वारा लाइव प्रोग्रेस ट्रैकिंग।
- **Custom Runners:** **Settings > Custom Runners** में आप अपने तीन तक रनर जोड़ सकते हैं (Custom Runner 1, 2 और 3): GitHub रिपॉज़िटरी का URL (`.git` के बिना) पेस्ट करें, और launcher उसे बाकी रनरों की तरह क्लोन, बिल्ड और लॉन्च करता है। रिपॉज़िटरी VIctory फ़ॉर्क की तरह बिल्ड होनी चाहिए (`cargo build --release`, `target\release\victory.exe`)। Launch पेज पर कार्ड की पेंसिल से नाम बदल सकते हैं।
- **Home:** launcher Home पेज पर खुलता है: **Quick Play** (रनर एक बार सेट करें, फिर Check Update, Build और Play), Release Notes और Planned / Future Updates की सूची।
- **Nvidia - VIctory पेज:** Launch के अंतर्गत अपना अलग पेज: Install / Check for updates, Play with Framegen, DLSS सेटिंग्स, माउस और कीबोर्ड, और अपना लॉग।
- **Save और Mods (केवल Nvidia - VIctory):** गेम का सेव फ़ोल्डर और mods फ़ोल्डर (`%LOCALAPPDATA%\victory\mods`) दिखाते हैं और उन्हें खोलने देते हैं।
- **Auto Update:** Settings में चालू होने पर launcher के नए संस्करण बिना किसी क्लिक के शुरू होते ही इंस्टॉल हो जाते हैं।

## उपयोग कैसे करें

यह भाग लॉन्चर को चरण-दर-चरण इस्तेमाल करने का तरीका बताता है, उन लोगों के लिए जिन्होंने इसे पहले कभी नहीं चलाया।

### 1. अपना गेम सेट करें

1. बाईं साइडबार में **Settings** खोलें।
2. अपना **Game Folder** (वह फ़ोल्डर जिसमें अनपैक्ड गेम फ़ाइलें हैं) और **Game Executable** (`Game.exe`) चुनें।

### 2. एक runner चुनें

*Runner* वह प्रोग्राम है जो आपका गेम शुरू करता है। **Launch** पर जाएँ और जिस runner का कार्ड चाहिए उस पर क्लिक करें। चुना हुआ कार्ड हाइलाइट होता है और उस पेज के सभी बटन उसी का उपयोग करते हैं।

### 3. runner इंस्टॉल करें (डाउनलोड और बिल्ड)

Launch पेज पर **Install / Update** पर क्लिक करें। लॉन्चर सब कुछ अपने-आप करता है:

- runner को चाहिए टूल (Git, Visual Studio C++ Build Tools और Rust) जाँचता है और जो नहीं हैं उन्हें `winget` से इंस्टॉल करता है। पहली बार इसमें कई मिनट लग सकते हैं।
- ज़्यादातर runner **सोर्स प्रोजेक्ट** हैं: लॉन्चर `git` से GitHub या Codefloe से कोड डाउनलोड करता है और आपके PC पर **बिल्ड** करता है। हर कदम नीचे के लॉग बॉक्स में दिखता है।
- पूरा होने पर कार्ड बताता है कि runner इंस्टॉल हो गया है। बाद में **Check Update / Update** नया संस्करण लेता है।

### 4. गेम शुरू करें

**Launch Game** पर क्लिक करें। पहले एक छोटी सूचना दिखेगी। गेम बंद करने के लिए **Stop Game** (वही बटन) दबाएँ। पहली बार खेलते समय गेम अपनी shader cache बनाता है, इसलिए दूसरी और तीसरी बार शुरू करने पर यह ज़्यादा सहज चलता है।

### अलग-अलग runner कैसे काम करते हैं

ज़्यादातर runner ऊपर के कदमों का पालन करते हैं। ये चार अलग तरीके से काम करते हैं:

- **Darner (Old Nvidia-VIctory):** इसका **Launch** में अपना पेज है, सामान्य कार्ड नहीं।
  - **Install last** [Codefloe releases](https://codefloe.com/TrustNo1/Darner/releases) से नवीनतम `darner.exe` डाउनलोड करता है। **Install old** आपको पिछला release चुनने देता है, जैसे जब नया वाला कोई समस्या दे रहा हो।
  - दोनों पहले गेम फ़ाइलों वाला फ़ोल्डर पूछते हैं।
  - **Check for updates** बताता है कि नया संस्करण है या नहीं।
  - **Play with Framegen** गेम शुरू करता है। उसका आउटपुट और एक इनपुट बॉक्स पेज पर दिखते हैं।
  - गेम के अंदर **F1** दबाकर गेम का अपना सेटिंग मेन्यू खोलें।
- **FoxHound:** यह अलग प्रोग्राम के रूप में स्वतंत्र चलता है। यह **Launch** का उप-पेज है, runner कार्ड नहीं।
  - **Install** नवीनतम release से FoxHound का zip डाउनलोड करके उसे खोल देता है।
  - **Open FoxHound** `Foxhound.exe` शुरू करता है, जिसकी अपनी सेटिंग्स विंडो है।
  - गेम में FoxHound की सेटिंग्स के लिए **F1** दबाएँ।
- **Leila:** यह तैयार `leila.exe` के रूप में डाउनलोड होता है, इसलिए कुछ भी बिल्ड नहीं होता।
  - Launch टैब पर **Install last** (नवीनतम release) या **Install old** (पिछला चुनें) का उपयोग करें। `leila.exe` कहाँ रखा जाए, यह आप चुनते हैं।
  - **Launch** बिना किसी अतिरिक्त विकल्प के `leila.exe` शुरू करता है। Leila अपना गेम फ़ोल्डर और सेटिंग्स खुद बनाता है।
  - Leila के GPU और Console बटन बंद रहते हैं और बदले नहीं जा सकते, क्योंकि Leila उनका उपयोग नहीं करता।
- **XCL:** आपके अनपैक्ड गेम फ़ोल्डर से सीधे गेम चलाता है। गेम की फ़ाइलें कभी नहीं बदली जातीं। पहली बार शुरू करने पर गेम के shaders अपनी विंडो में तैयार होते हैं, इसलिए समय ज़्यादा लगता है; आगे के स्टार्ट तेज़ होते हैं।

### कस्टम runner

आप अपने तीन runner जोड़ सकते हैं (**Custom Runner 1, 2 और 3**):

1. **Settings > Custom Runners** खोलें।
2. प्रोजेक्ट का GitHub पता चिपकाएँ (`.git` के बिना)।
3. लॉन्चर उसे बाकी runner की तरह डाउनलोड, बिल्ड और लॉन्च करता है।
4. नाम बदलने के लिए Launch पेज पर उसके कार्ड की पेंसिल पर क्लिक करें।

आपका प्रोजेक्ट VIctory fork की तरह बिल्ड होना चाहिए: `cargo build --release`, जो `target\release\victory.exe` बनाता है। नहीं तो बिल्ड विफल होगा।

### Home स्क्रीन पर Quick Play

**Home** स्क्रीन सबसे पहले खुलती है, और बाईं ओर **Quick Play** है।

1. runner का **गियर** दबाकर उसे एक बार सेट करें। उसकी सेटिंग्स पॉप-अप में खुलेंगी।
2. फिर तीन बटन इस्तेमाल करें:
   - **Check Update / Update** runner का नवीनतम संस्करण लेता है।
   - **Build** उसे फिर से बिल्ड करता है, जैसे अपडेट के बाद।
   - **Play** उस runner से गेम शुरू करता है।
3. गियर में **Change Settings**, **New Setup** (शुरू से फिर सेट करें) और **Delete Setup** (सेव की गई सेटिंग हटाएँ) भी हैं।

**Release Notes** Home के दाईं ओर हैं, और **Planned / Future Updates** सूची Quick Play के नीचे है।

## समर्थित रनर

| रनर | आधारित | किसके लिए बेहतर | रिपॉजिटरी |
|---|---|---|---|
| **XCL** | स्वतंत्र Xbox Series कम्पैटिबिलिटी लेयर | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Dexnom - VIctory Based** | VIctory फ़ॉर्क | Both | [DexNom/VIctory](https://github.com/DexNom/VIctory) |
| **KLBF-LAB** | VIctory फ़ॉर्क | AMD | [PastiiJay/klbf-lab](https://github.com/PastiiJay/klbf-lab) |
| **VIctory(Original)** | मूल VIctory कम्पैटिबिलिटी लेयर | Unknown | [Marvisak/VIctory](https://github.com/Marvisak/VIctory) |
| **hyphenn - VIctory Based** | VIctory फ़ॉर्क | Unknown | [fxceless/victory-fork](https://github.com/fxceless/victory-fork) |
| **Nvidia - VIctory Based** | VIctory फ़ॉर्क (AvatarManz पर आधारित) | Nvidia | [trustno1-coder/VIctory-NVIDIA](https://github.com/trustno1-coder/VIctory-NVIDIA) |
| **CGBJ - Victory Based** | VIctory फ़ॉर्क | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **Custom Runner 1 / 2 / 3** | आपकी अपनी रिपॉज़िटरी (VIctory फ़ॉर्क की तरह बिल्ड होती है) | Unknown | Settings > Custom Runners में दिया गया URL |

_Custom Runners तीसरे पक्ष के प्रोजेक्ट हैं जिन्हें आप स्वयं जोड़ते हैं; चलाने से पहले उनका कोड जाँच लें।_

## उपयोग

1. **Settings** खोलें और **Game Folder** तथा **Game Executable** (`Game.exe`) चुनें।
2. **Launch** टैब पर जाएँ और अपना रनर चुनें।
3. निर्भरताएँ इंस्टॉल करने और बिल्ड करने के लिए **Install / Update** पर क्लिक करें।
4. **Launch Game** पर क्लिक करें।

## लाइसेंस

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).
