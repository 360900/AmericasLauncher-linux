<h1 align="center">☕ <a href="https://buymeacoffee.com/americaslauncher"><b>OFFREZ-MOI UN CAFÉ</b></a></h1>
<p align="center"><b>Vous pouvez m'offrir un café pour soutenir et développer Americas Launcher. N'oubliez pas : le Launcher est gratuit et le restera toujours !</b></p>

<h3 align="center">🍺 <a href="https://buymeacoffee.com/americaslauncherlinux">OFFREZ-MOI UNE BIÈRE</a></h3>
<p align="center"><b>Le jeu tourne sous Linux ? Santé ! La prochaine tournée de la version Linux est pour vous.</b></p>

[English](../README.md) | [Türkçe](README.tr.md) | [Русский](README.ru.md) | [中文](README.zh.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Polski](README.pl.md) | [Português (BR)](README.pt-BR.md) | [हिन्दी](README.hi.md) | [Українська](README.uk.md) | **Français**

**Build Windows :** ✅ Fonctionnel &nbsp;·&nbsp;

**Build Linux :** 🚧 En cours de développement &nbsp;·&nbsp;

**Build Mac :** ✅ Pris en charge, maintenu par [JzM1ckey](https://github.com/JzM1ckey) : [AmericasLauncher-MacOS](https://github.com/JzM1ckey/AmericasLauncher-MacOS)

## Sommaire

- [Fonctionnalités](#fonctionnalités)
- [Mode d'emploi](#mode-demploi)
  - [1. Configurer votre jeu](#1-configurer-votre-jeu)
  - [2. Choisir un runner](#2-choisir-un-runner)
  - [3. Installer (télécharger et compiler) le runner](#3-installer-télécharger-et-compiler-le-runner)
  - [4. Lancer le jeu](#4-lancer-le-jeu)
  - [Fonctionnement des différents runners](#fonctionnement-des-différents-runners)
  - [Runners personnalisés](#runners-personnalisés)
  - [Quick Play sur l'écran d'accueil](#quick-play-sur-lécran-daccueil)
- [Runners pris en charge](#runners-pris-en-charge)
- [État des ports](#état-des-ports)
- [Paramètres](#paramètres)
- [Configuration requise](#configuration-requise)
- [Compiler le launcher](#compiler-le-launcher)
- [Utilisation](#utilisation)
- [Ajouter un runner](#ajouter-un-runner)
- [Licence](#licence)
- [Avertissement](#avertissement)

# Americas Launcher

Un launcher Windows moderne qui installe, met à jour, compile et lance automatiquement les couches de compatibilité Xbox Series X|S (GDK) sous Windows, avec un suivi intégré de la progression des ports.

> Ce projet est destiné **uniquement aux jeux que vous possédez légalement**, décompressés sur votre propre PC. Americas Launcher **n'inclut, ne télécharge et ne distribue** ni jeux, ni clés, ni fichiers SDK de console.

![Americas Launcher - Accueil](../docs/images/home-view.png)


## Fonctionnalités

- **Interface moderne :** thème sombre bleu nuit aux couleurs patriotiques, commandes de fenêtre personnalisées et 8 cartes de runner au choix.
- **Installation / mise à jour en un clic :**
  - Vérifie et installe automatiquement les dépendances manquantes avec `winget` (Git, Visual Studio C++ Build Tools, Rust).
  - Clone et met à jour chaque runner basé sur les sources avec `git`, puis le compile localement. Leila et Darner téléchargent à la place un exe précompilé depuis leurs releases.
  - Affiche le hash du commit installé et vérifie si une mise à jour est disponible en amont.
- **Sortie console intégrée :** la sortie de compilation et de mise à jour du runner s'affiche directement dans la zone de log du launcher ; aucune fenêtre CMD séparée ne s'ouvre.
- **Arrêter le jeu à tout moment :** le bouton Launch devient **Stop Game** dès que vous cliquez dessus. Il ferme le jeu ainsi que tout processus de runner resté en arrière-plan (comme `victory.exe`).
- **Sélecteur Xbox Series X / S :** un bouton dans les Runner Settings choisit la console pour chaque runner (forks VIctory : `--console series-x|series-s` ; XCL : `XCL_DEVICE_TYPE`). Affiche « N/A » pour les runners qui n'ont pas cette option. Chaque runner démarre avec ce réglage désactivé : choisissez X ou S vous-même si le runner en a besoin. Certains runners ne fonctionnent qu'avec l'une des deux options : en cas d'écran noir ou de plantage, essayez l'autre.
- **Page Darner :** **Darner (Old Nvidia-VIctory)** a sa propre page sous **Launch** dans la barre latérale, au lieu d'une carte de runner. **Install** propose deux options : **Install last** télécharge le `darner.exe` le plus récent depuis les [releases](https://codefloe.com/TrustNo1/Darner/releases) du runner, et **Install old** liste les versions précédentes pour en choisir une (par exemple si la plus récente est cassée) ; les deux demandent d'abord le dossier de vos fichiers de jeu et l'exe ; **Check for updates** indique si une version plus récente existe ; **Play with Framegen** le lance, et sa sortie (ainsi qu'une zone de saisie) apparaît dans le log de la page. Une fois dans le jeu, appuyez sur **F1** pour ouvrir le menu de réglages du jeu.
- **Langue :** anglais, russe (Русский), espagnol et français. Choisissez-la dans la liste sous le numéro de version, dans la barre latérale. Les logs et les notes de version restent en anglais.
- **Accueil :** le launcher s'ouvre sur l'accueil. **Quick Play** est à gauche et les **Release Notes** (ouvertes par défaut, repliables) à droite, avec une liste **Planned / Future Updates** sous Quick Play.
- **Saisie dans le log :** le log Launch et le log Nvidia ont toujours une zone de saisie en bas, pour écrire au jeu en cours d'exécution.
- **Quick Play (Accueil) :** configurez un runner une seule fois (ses réglages s'ouvrent dans une fenêtre), puis utilisez **Check Update / Update**, **Build** et **Play**. La roue dentée propose **Change Settings**, **New Setup** et **Delete Setup**.
- **Runners personnalisés :** **Settings > Custom Runners** vous permet d'ajouter jusqu'à trois runners à vous (**Custom Runner 1, 2 et 3**) : collez l'URL d'un dépôt GitHub (sans `.git`) et le launcher le clone, le compile et le lance comme n'importe quel autre runner. Le dépôt doit se compiler comme un fork VIctory (`cargo build --release`, `target\release\victory.exe`). Renommez-les sur la page Launch avec le crayon de la carte.
- **Sauvegardes et mods (runners basés sur VIctory) :** **Save** affiche le dossier de sauvegarde du jeu (`%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves`, trouvé automatiquement) et **Mods** affiche `%LOCALAPPDATA%\victory\mods` et son contenu. Les deux ouvrent seulement le dossier ; elles ne peuvent pas le modifier.
- **XCL :** XCL lance le jeu directement depuis son dossier décompressé ; le launcher exécute donc `xcl.exe run "<Game Folder>"` et utilise le réglage Game Folder (et non Game Executable). XCL ne modifie jamais le dossier du jeu : ses écritures vont dans un overlay. Au premier lancement, il prépare les shaders du jeu dans sa propre fenêtre avant l'apparition du jeu ; les lancements suivants réutilisent ce cache. XCL a besoin du DXC du Windows SDK et de XGameRuntime du système, et ne fonctionne que sur des fichiers de jeu décompressés que vous possédez.
- **Sélecteur GPU et réglages recommandés :** chaque runner démarre avec le réglage GPU désactivé. Choisissez **AMD** ou **Nvidia** dans les Runner Settings si vous le souhaitez. Le launcher applique les réglages recommandés par le projet de chaque runner pour cette carte (les mêmes pour les deux si le projet ne fait pas de différence ; par exemple ReVIctory a des réglages distincts AMD et Nvidia). **Settings > Recommended Settings** les affiche et explique leur effet ; vos propres Launch Options l'emportent sur eux, et ils peuvent être désactivés.
- **Sortie du jeu dans un fichier log :** la sortie du jeu est écrite dans `%LocalAppData%\AmericasLauncher\logs\game.log` et affichée par lots dans la zone de log, pour que le launcher ne bloque jamais le jeu.
- **Notification de mise à jour :** au démarrage, le launcher vérifie les mises à jour et affiche « - New Update available » à côté du titre, ainsi qu'un point jaune à côté de Settings.
- **Paramètres et vérification des mises à jour :** configurez les chemins Game Folder et Game Exe, et vérifiez les GitHub Releases pour les nouvelles versions d'Americas Launcher. L'option **Auto Update** installe les nouvelles versions dès l'ouverture du launcher, sans clic.
- **Suivi des ports en direct :** un suivi intégré propulsé par [Portwatch VI](https://portwatch-vi.xyz/).

La page **Nvidia - VIctory** (sous **Launch**) :


## Mode d'emploi

Cette partie explique pas à pas comment utiliser le launcher, pour ceux qui ne l'ont jamais utilisé.

### 1. Configurer votre jeu

1. Ouvrez **Settings** dans la barre latérale gauche.
2. Choisissez votre **Game Folder** (le dossier contenant vos fichiers de jeu décompressés) et votre **Game Executable** (`Game.exe`).

### 2. Choisir un runner

Un *runner* est le programme qui lance votre jeu. Allez dans **Launch** et cliquez sur la carte du runner voulu. La carte choisie est mise en évidence et utilisée par tous les boutons de la page.

### 3. Installer (télécharger et compiler) le runner

Cliquez sur **Install / Update** sur la page Launch. Le launcher fait tout pour vous :

- Il vérifie les outils dont un runner a besoin (Git, Visual Studio C++ Build Tools et Rust) et installe ceux qui manquent avec `winget`. La première fois, cela peut prendre plusieurs minutes.
- La plupart des runners sont des **projets sources** : le launcher télécharge le code source depuis GitHub ou Codefloe avec `git`, puis le **compile** sur votre PC. Vous pouvez suivre chaque étape dans la zone de log en bas.
- Une fois terminé, la carte indique que le runner est installé ; **Check Update / Update** récupère ensuite la version la plus récente.

### 4. Lancer le jeu

Cliquez sur **Launch Game**. Un court avertissement s'affiche d'abord. Cliquez sur **Stop Game** (le même bouton) pour fermer le jeu. La première fois, le jeu construit son cache de shaders ; les deuxième et troisième lancements sont donc plus fluides.

### Fonctionnement des différents runners

La plupart des runners suivent les étapes ci-dessus. Ces quatre-là fonctionnent différemment :

- **Darner (Old Nvidia-VIctory) :** Darner a sa propre page sous **Launch**, au lieu d'une carte classique.
  - **Install last** télécharge le `darner.exe` le plus récent depuis ses [releases Codefloe](https://codefloe.com/TrustNo1/Darner/releases). **Install old** vous permet de choisir une version antérieure, par exemple si la plus récente pose problème.
  - Les deux demandent d'abord le dossier de vos fichiers de jeu.
  - **Check for updates** indique si une version plus récente existe.
  - **Play with Framegen** lance le jeu. Sa sortie et une zone de saisie apparaissent sur la page.
  - Une fois dans le jeu, appuyez sur **F1** pour ouvrir le menu de réglages du jeu.
- **FoxHound :** FoxHound fonctionne seul, comme programme séparé. C'est une sous-page de **Launch**, et non une carte de runner.
  - **Install** télécharge le zip FoxHound de sa dernière version et le décompresse pour vous.
  - **Open FoxHound** lance `Foxhound.exe`, qui a sa propre fenêtre de réglages.
  - Dans le jeu, appuyez sur **F1** pour les réglages de FoxHound.
- **Leila :** Leila est téléchargé sous forme de `leila.exe` prêt à l'emploi ; rien n'est compilé.
  - Utilisez **Install last** (la version la plus récente) ou **Install old** (choisir une version antérieure) dans l'onglet Launch. Vous choisissez le dossier où placer `leila.exe`.
  - **Launch** lance `leila.exe` sans option supplémentaire. Leila gère son propre dossier de jeu et ses réglages.
  - Les boutons GPU et Console de Leila sont désactivés et ne peuvent pas être modifiés, car Leila ne les utilise pas.
- **XCL :** XCL lance le jeu directement depuis votre dossier de jeu décompressé. Les fichiers du jeu ne sont jamais modifiés. Le premier lancement prépare les shaders du jeu dans sa propre fenêtre, il est donc plus long ; les lancements suivants sont plus rapides.

### Runners personnalisés

Vous pouvez ajouter jusqu'à trois runners à vous (**Custom Runner 1, 2 et 3**) :

1. Ouvrez **Settings > Custom Runners**.
2. Collez l'adresse GitHub du projet (sans `.git`).
3. Le launcher télécharge, compile et lance le projet comme n'importe quel autre runner.
4. Pour lui donner le nom de votre choix, cliquez sur le crayon de sa carte sur la page Launch.

Votre projet doit se compiler comme un fork VIctory : `cargo build --release`, qui crée `target\release\victory.exe`. Sinon, la compilation échouera.

### Quick Play sur l'écran d'accueil

L'écran **Home** s'ouvre en premier et affiche **Quick Play** à gauche.

1. Cliquez sur la **roue dentée** du runner et configurez-le une seule fois. Ses réglages s'ouvrent dans une fenêtre.
2. Ensuite, utilisez les trois boutons :
   - **Check Update / Update** récupère la version la plus récente du runner.
   - **Build** le recompile, par exemple après une mise à jour.
   - **Play** lance le jeu avec ce runner.
3. La roue dentée propose aussi **Change Settings**, **New Setup** (reconfigurer le runner à zéro) et **Delete Setup** (supprimer la configuration enregistrée).

Les **Release Notes** sont à droite de l'accueil, et la liste **Planned / Future Updates** est sous Quick Play.

## Runners pris en charge

Les runners sont configurés dans [`src/AmericasLauncher/Data/runners.json`](../src/AmericasLauncher/Data/runners.json). Cliquez sur une carte de runner dans l'écran **Launch** pour passer de l'un à l'autre (cinq runners intégrés et trois emplacements Custom Runner). La colonne « Best with » est l'indication affichée sur chaque carte.

| Runner | Basé sur | Best with | Dépôt |
|---|---|---|---|
| **XCL** | Couche de compatibilité Xbox Series indépendante | Both | [xcl-dev/xcl](https://github.com/xcl-dev/xcl) |
| **Darner (Old Nvidia-VIctory)** | Fork VIctory (Nvidia) | Nvidia | [TrustNo1/Darner](https://codefloe.com/TrustNo1/Darner) (Codefloe) |
| **CGBJ - Victory Based** | Fork VIctory | Nvidia | [DoubleGhosty/cool_fox](https://github.com/DoubleGhosty/cool_fox) |
| **ReVIctory** | Fork VIctory (AMD RDNA 4) | Both | [ReTerryDavis/ReVIctory](https://github.com/ReTerryDavis/ReVIctory) |
| **Leila** | Indépendant (`leila.exe` précompilé, rien n'est compilé) | Inconnu | [tshadofr/Leila](https://github.com/tshadofr/Leila) |
| **Custom Runner 1 / 2 / 3** | Votre propre dépôt (se compile comme un fork VIctory) | Inconnu | L'URL GitHub saisie dans **Settings > Custom Runners** |

Les runners sont des projets tiers que le launcher compile depuis les sources sur votre PC. Examinez le code d'un runner avant de l'exécuter. Cela vaut aussi pour les Custom Runners : c'est vous qui choisissez le dépôt, vérifiez donc son code avant.

## État des ports

L'onglet **Port Status** récupère les données en direct directement depuis **[Portwatch VI](https://portwatch-vi.xyz/)** ([`4lwayz/portwatch-vi`](https://github.com/4lwayz/portwatch-vi)) :

- **Progression globale · effort le plus proche d'être jouable :** affiche la version en tête, le score global en pourcentage, la moyenne du top 3, la progression par jalons (`Groundwork` → `Exe runs` → `First frame` → `Main menu` → `In the world` → `Playable` → `Complete`) et les quatre axes de qualité (`Story progress`, `Rendering`, `Performance`, `Stability`).
- **Ce qui a changé :** affiche les dernières mises à jour suivies et les nouvelles initiatives de la communauté.

## Paramètres

![Americas Launcher - Paramètres](../docs/images/settings-view.png)

- **Game Folder et Game Executable :** sélectionnez une fois le dossier du jeu et son fichier `.exe` ; le launcher les retient automatiquement.
- **Storage & Cache :** affiche l'espace disque utilisé par chaque runner installé et par le cache shaders/pipelines de VIctory (`%LocalAppData%\victory\cache`), et permet de supprimer un runner ou de vider le cache des pipelines en un clic.
- **Mises à jour dans l'application :** cliquez sur **Check for Updates** pour vérifier les GitHub Releases. Quand une nouvelle version est disponible, cliquez sur **Update Now** pour la télécharger, l'extraire et redémarrer automatiquement sur la dernière version, sans passer par GitHub.

## Configuration requise

- Windows 10/11 (64 bits) avec [winget](https://learn.microsoft.com/windows/package-manager/) (Installateur d'application)
- Un GPU D3D12 avec Shader Model 6.6 et mesh shaders (XCL a aussi besoin du DXC du Windows SDK et de XGameRuntime du système)
- Plusieurs Go d'espace disque libre et une connexion Internet pour la première installation (Visual Studio Build Tools et Rust sont volumineux)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) pour compiler le launcher depuis les sources, ou utilisez une version compilée

## Compiler le launcher

```powershell
git clone https://github.com/isaac-btw/AmericasLauncher.git
cd AmericasLauncher/src/AmericasLauncher
dotnet run
```

Pour créer une version de publication :

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## Utilisation

1. Ouvrez **Settings** dans la barre latérale et sélectionnez votre **Game Folder** et votre **Game Executable** (`Game.exe`).
2. Allez dans **Launch** et cliquez sur la carte du runner que vous voulez utiliser.
3. Cliquez sur **Install / Update** pour installer les dépendances et compiler le runner. Suivez la zone de log en bas.
4. Cliquez sur **Launch Game**. Un court avertissement s'affiche d'abord. *(Le jeu collecte son cache de shaders/pipelines pendant que vous jouez ; la deuxième ou troisième fois, il tourne mieux.)* Avec **XCL**, le premier lancement prépare les shaders du jeu dans la fenêtre de XCL avant l'apparition du jeu ; les lancements suivants réutilisent ce cache.
5. Cliquez sur **Stop Game** (le même bouton) pour fermer le jeu à tout moment.

La configuration du launcher et les sources des runners compilés sont stockées dans `%LocalAppData%\AmericasLauncher\`.

## Ajouter un runner

Ajoutez une entrée dans `src/AmericasLauncher/Data/runners.json` :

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
  "notes": "Texte facultatif affiché après une installation réussie."
}
```

| Champ | Description |
|---|---|
| `gitUrl` | Dépôt cloné dans `%LocalAppData%\AmericasLauncher\sources\<id>` |
| `dependencies` | Paquets `winget` à installer s'ils manquent (`command:<exe>` ou `vsbuildtools`) |
| `buildCommands` | Commandes exécutées avec `cmd.exe` dans le dossier source |
| `exe` | Exécutable compilé, relatif au dossier source |
| `recommended` | Réglages recommandés facultatifs par carte graphique (`amd`, `nvidia` ou `both`) : liste `env` de `name`/`value`/`desc`, plus `args` facultatif |
| `launchArgs` | Arguments de l'exécutable (`{gameFolder}` et `{gameExe}` sont remplacés automatiquement) |

## Licence

[GNU GPL v3](../LICENSE) (`GPL-3.0-only`).

## Avertissement

Americas Launcher est un projet open source indépendant et n'a **aucune affiliation, association, autorisation, approbation ni aucun lien avec Grand Theft Auto (GTA), Rockstar Games ou Take-Two Interactive**. Il n'est pas non plus affilié aux développeurs de XCL, VIctory ou Portwatch VI : ces projets sont développés séparément, sous leurs propres licences. Les contenus piratés ou fuités ne sont pas pris en charge.
