// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

// English text ||| French text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string FrData = """
# ---- sidebar and window
- New Update available ||| - Mise à jour disponible
Minimize ||| Réduire
Maximize / Restore ||| Agrandir / Restaurer
Close ||| Fermer
Github Page ||| Page GitHub
Home ||| Accueil
Launch ||| Lancer
Save ||| Sauvegardes
Mods ||| Mods
Port Status ||| État du port
Runners ||| Runners
Settings ||| Paramètres
Language ||| Langue
A new launcher update is available ||| Une nouvelle mise à jour du launcher est disponible
Questions & Requests? ||| Questions et suggestions ?
Collapse menu ||| Réduire le menu
Expand menu ||| Développer le menu
General ||| Général
Library ||| Bibliothèque
More ||| Plus
Show runner pages ||| Afficher les pages des runners
Hide runner pages ||| Masquer les pages des runners
Latest ||| Dernière
Contributors ||| Contributeurs
release ||| version
releases ||| versions
Newer ||| Plus récente
Older ||| Plus ancienne
change ||| modification
changes ||| modifications
areas ||| sections
fix ||| correctif
fixes ||| correctifs
Fix ||| Correctif
Click here ||| Cliquez ici
# ---- launch page
Rename this runner ||| Renommer ce runner
Launch options for this runner ||| Options de lancement de ce runner
Runner Status ||| État du runner
Please select a runner ||| Sélectionnez un runner
Runner Settings ||| Paramètres du runner
GPU: Off ||| GPU : désact.
Console: OFF ||| Console : NON
Console: N/A ||| Console : n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Choisissez votre carte graphique (AMD, Nvidia ou désactivée). Si elle est désactivée, les réglages recommandés sont désactivés.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Cliquez pour passer entre Xbox Series X, Xbox Series S et NON pour ce runner.
↻  Update Source ||| ↻  Mettre à jour le code
Download or update the runner's source with git. Nothing is built or run. ||| Télécharge ou met à jour le code source du runner avec git. Rien n'est compilé ni lancé.
Install / Update ||| Installer / Mettre à jour
⚙  Build ||| ⚙  Compiler
Build the source that is already downloaded. The source is not updated. ||| Compile le code déjà téléchargé. Le code n'est pas mis à jour.
▶  Launch Game ||| ▶  Lancer le jeu
Ultrawide (native) ||| Ultra-large (natif)
Start maximized ||| Démarrer avec la fenêtre agrandie
Emulator version: - ||| Version de l'émulateur : -
Emulator version: not installed ||| Version de l'émulateur : non installée
Emulator version: unknown ||| Version de l'émulateur : inconnue
Emulator version: {0} ||| Version de l'émulateur : {0}
Source: {0} · not built yet ||| Code : {0} · pas encore compilé
Source: {0} · built: {1} ||| Code : {0} · compilé : {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Le dossier du jeu et l'exe du jeu ne sont pas sélectionnés. Sélectionnez-les dans les paramètres.
Send ||| Envoyer
Git is unavailable ||| Git est indisponible
Downloaded, not built ||| Téléchargé, non compilé
Not installed ||| Non installé
Checking for updates... ||| Recherche de mises à jour...
Source newer than build ||| Code plus récent que la compilation
Up to date ||| À jour
New update available ||| Mise à jour disponible
Could not check for updates ||| Impossible de rechercher les mises à jour
Best with Both ||| Idéal avec les deux
Best with AMD ||| Idéal avec AMD
Best with Nvidia ||| Idéal avec Nvidia
Best with Unknown ||| Idéal avec inconnu
Custom GitHub Repository ||| Dépôt GitHub personnalisé
Green: Runner is installed and up to date. ||| Vert : le runner est installé et à jour.
Red: Runner repository was deleted or is no longer working. ||| Rouge : le dépôt du runner a été supprimé ou ne fonctionne plus.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Jaune : nouveau code disponible sur le dépôt (Mettre à jour le code) ou téléchargé mais pas encore compilé (Compiler).
Yellow: Runner is installed, but an update is available. ||| Jaune : le runner est installé, mais une mise à jour est disponible.
Black: Runner is not built yet. ||| Noir : le runner n'est pas encore compilé.
Black: Runner is not installed yet. ||| Noir : le runner n'est pas encore installé.
# ---- home
Welcome to Americas Launcher ||| Bienvenue dans Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installez un runner, choisissez vos réglages et lancez votre propre copie du jeu. Le launcher est gratuit et le restera toujours.
Quick Play ||| Jeu rapide
Start setup ||| Démarrer la configuration
Check Update ||| Vérifier les mises à jour
Build ||| Compiler
Play ||| Jouer
Update ||| Mettre à jour
Quick Play settings ||| Réglages du jeu rapide
Change Settings ||| Modifier les réglages
New Setup ||| Nouvelle configuration
Delete Setup ||| Supprimer la configuration
Planned / Future Updates ||| Mises à jour prévues / à venir
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  D'autres langues seront ajoutées au lanceur (anglais, russe, espagnol, français, turc, polonais, portugais et chinois simplifié sont déjà disponibles).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Le runner Kelvaroq sera ajouté. Son développeur travaille encore dessus, il sera ajouté ici une fois publié.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Les mises à jour des runners seront prises en charge, et le lanceur sera maintenu à jour en conséquence.
Release Notes ||| Notes de version
Record run ||| Enregistrer
Frame count ||| Images
Slowest {0} · FPS ||| {0} les plus lentes · FPS
Measure performance ||| Mesurer les performances
Use the same route and settings. FPS is based on PresentMon intervals. ||| Gardez le même trajet et les mêmes réglages. Les FPS sont calculés à partir des intervalles de PresentMon.
Import CSV ||| Importer CSV
Copy report ||| Copier le rapport
Export JSON ||| Exporter JSON
Clear results ||| Effacer les résultats
Average FPS ||| FPS moyens
Duration (s) ||| Durée (s)
Swap chains ||| Chaînes de permutation
Start a game or import a PresentMon CSV. ||| Lancez un jeu ou importez un CSV de PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Exécuter cette console PresentMon ? La capture commence après 5 secondes.
Reports include measurements only. ||| Les rapports contiennent uniquement les mesures.
Capture failed. Check the game and PresentMon. ||| Échec de la capture. Vérifiez le jeu et PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Choisissez un CSV pour un seul processus avec MsBetweenPresents.
Report copied. ||| Rapport copié.
Copy or save log ||| Copier ou enregistrer le journal
Copy log ||| Copier le journal
Save log ||| Enregistrer le journal
Log copied. ||| Journal copié.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Les chemins habituels sont masqués. Supprimez les autres données personnelles avant le partage.
Apply ||| Appliquer
Vodka in Larp Based ||| Vodka dans Larp Based
Gimzzy in Larp Based ||| Gimzzy dans Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| Le jeu ne nécessite pas tous les composants d’exécution. Téléchargez uniquement ceux dont vous avez besoin.
Buy me a coffee ||| Offrez-moi un café
Runner: {0}. Check Update, Build, then Play. ||| Runner : {0}. Vérifier les mises à jour, Compiler, puis Jouer.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configurez une fois : choisissez un runner et ses réglages. Ensuite, il ne reste que Vérifier les mises à jour, Compiler et Jouer.
Darner has nothing to build: Update downloads darner.exe. ||| Darner n'a rien à compiler : Mettre à jour télécharge darner.exe.
Setup saved. Press Check Update. ||| Configuration enregistrée. Appuyez sur Vérifier les mises à jour.
Checking... ||| Vérification...
darner.exe is not downloaded yet. Press Update. ||| darner.exe n'est pas encore téléchargé. Appuyez sur Mettre à jour.
A new release is available ({0}). Press Update. ||| Une nouvelle version est disponible ({0}). Appuyez sur Mettre à jour.
A new release is available. Press Update. ||| Une nouvelle version est disponible. Appuyez sur Mettre à jour.
Up to date. ||| À jour.
Not installed yet. Press Update to download it, then Build. ||| Pas encore installé. Appuyez sur Mettre à jour pour le télécharger, puis sur Compiler.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ce Custom Runner n'a pas encore d'URL GitHub. Utilisez l'engrenage > Modifier les réglages.
Could not read the latest release. ||| Impossible de lire la dernière version.
Could not check (offline or git missing). ||| Impossible de vérifier (hors ligne ou git absent).
Could not check: {0} ||| Impossible de vérifier : {0}
Rename runner ||| Renommer le runner
Name for this Custom Runner: ||| Nom de ce Custom Runner :
OK ||| OK
Cancel ||| Annuler
Next ||| Suivant
1. Choose the runner for Quick Play: ||| 1. Choisissez le runner pour le jeu rapide :
Darner: DLSS settings ||| Darner : réglages DLSS
{0}: Custom Runner settings ||| {0} : réglages du Custom Runner
{0}: Recommended settings & Launch options ||| {0} : réglages recommandés et options de lancement
Save and finish setup ||| Enregistrer et terminer la configuration
Save and close ||| Enregistrer et fermer
New Custom Runner ||| Nouveau Custom Runner
{0}: settings ||| {0} : réglages
Add runner ||| Ajouter le runner
Enter the GitHub URL of this Custom Runner first. ||| Saisissez d'abord l'URL GitHub de ce Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Supprimer la configuration du jeu rapide ? Les runners installés et leurs réglages sont conservés.
Start a new setup? It replaces the current one. ||| Démarrer une nouvelle configuration ? Elle remplacera la configuration actuelle.
# ---- nvidia page
  by TrustNo1-Coder |||   par TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Anciennement Nvidia - VIctory : renommé Darner, mais il fonctionne de la même façon. Idéal avec Nvidia. Installer télécharge le darner.exe le plus récent depuis les versions de Darner sur git.gtahub.st ; Jouer avec Framegen le lance et affiche son journal ci-dessous.
1. Get the runner ||| 1. Obtenir le runner
Install ▾ ||| Installer ▾
Install last ||| Installer la dernière
Install old ||| Installer une ancienne
Downloads the newest darner.exe. ||| Télécharge le darner.exe le plus récent.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| « Installer la dernière » télécharge le darner.exe le plus récent. « Installer une ancienne » vous laisse choisir une version antérieure. Les deux demandent où l'enregistrer.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Choisissez une version antérieure de darner.exe, au cas où la plus récente ne fonctionne pas.
Install an older version ||| Installer une version antérieure
Choose a release of darner.exe to download: ||| Choisissez une version de darner.exe à télécharger :
Loading releases... ||| Chargement des versions...
Could not load the releases: {0} ||| Impossible de charger les versions : {0}
No releases with a darner.exe were found. ||| Aucune version avec un darner.exe n'a été trouvée.
{0}  (installed) ||| {0}  (installée)
Install old ||| Installer une ancienne
Check for updates ||| Vérifier les mises à jour
Checks whether the runner has a newer release. ||| Vérifie si le runner a une version plus récente.
2. Play ||| 2. Jouer
Play with Framegen ||| Jouer avec Framegen
Starts the downloaded darner.exe. ||| Lance le darner.exe téléchargé.
Stop ||| Arrêter
3. DLSS settings ||| 3. Réglages DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Les mêmes réglages que le menu F1 du jeu, enregistrés dans darner-settings.txt (seuls ceux-ci sont modifiés ; le reste du fichier reste tel quel). Ils s'appliquent au prochain démarrage.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Pour modifier ces réglages, installez le runner Darner et lancez le jeu une fois. Le fichier de réglages est créé automatiquement au lancement.
FRAME GENERATION ||| GÉNÉRATION D'IMAGES
FRAME GEN TYPE ||| TYPE DE GÉNÉRATION D'IMAGES
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGE SERIES S (définit le mode DLSS)
DLSS MODEL ||| MODÈLE DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod qui ne vient pas de ce projet : génération d'images DLSS sur les cartes RTX 20 et 30.
FPS at the top ||| FPS en haut
Shows the frame rate at the top of the picture. ||| Affiche la fréquence d'images en haut de l'image.
Stats panel (F3) ||| Panneau de statistiques (F3)
The stats panel in the game. ||| Le panneau de statistiques du jeu.
Fullscreen (no border) ||| Plein écran (sans bordure)
Mouse capture ||| Capture de la souris
Mouse and keyboard ||| Souris et clavier
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Jouer à la souris et au clavier (les touches se modifient dans le jeu : F1 > KEY BINDINGS).
Keybinds ||| Touches
Preload shaders (next start only) ||| Précharger les shaders (au prochain démarrage uniquement)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crée tous les shaders avant le lancement du jeu : cela prend un moment, peut-être longtemps. Fait une seule fois, au prochain Jouer avec Framegen.
Other settings ||| Autres réglages
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Le reste du menu F1 du jeu : réglages d'image, commandes et interrupteurs de performance. Enregistrés avec le même bouton Enregistrer.
Save settings ||| Enregistrer les réglages
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Astuce : une fois dans le jeu, appuyez sur F1 pour ouvrir son propre menu de réglages (DLSS, génération d'images, limite de FPS et plus).
Log ||| Journal
Installed: release {0} ({1}). Update to a newer release or pick another one. ||| Installée : version {0} ({1}). Passez à une version plus récente ou choisissez-en une autre.
Installed: {0} (release {1}) ||| Installée : {0} (version {1})
Installed: {0} ||| Installée : {0}
Not installed yet. Click Install. ||| Pas encore installé. Cliquez sur Installer.
Downloading darner.exe... ||| Téléchargement de darner.exe...
Downloading darner.exe... {n0}% ||| Téléchargement de darner.exe... {n0} %
Downloading darner.exe... {n0} MB ||| Téléchargement de darner.exe... {n0} Mo
Install failed: {0} ||| Échec de l'installation : {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Dernière version : {0}. La version installée est inconnue : cliquez sur Installer pour mettre à jour.
Up to date (release {0}). ||| À jour (version {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Une mise à jour est disponible ({0} -> {1}). Cliquez sur Installer pour mettre à jour.
Could not check (offline?). ||| Impossible de vérifier (hors ligne ?).
Loaded from {0} ||| Chargé depuis {0}
Saved. Applies at the next start of darner.exe. ||| Enregistré. S'appliquera au prochain lancement de darner.exe.
Could not save: {0} ||| Impossible d'enregistrer : {0}
Choose the folder with your game files and exe ||| Choisissez le dossier contenant les fichiers et l'exe du jeu
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe doit être téléchargé dans le dossier où se trouvent les fichiers et l'exe du jeu (le dossier qui contient game_scarlett_master.exe).
Next, choose that folder. ||| Ensuite, choisissez ce dossier.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Touches souris et clavier par défaut (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activez « Souris et clavier » et enregistrez. Dans le jeu, appuyez sur F1 > Key bindings (mouse and keyboard) pour modifier les touches. Elles sont enregistrées dans bindings.ini dans {0}.
Sensitivity ||| Sensibilité
Move up ||| Avancer
Move down ||| Reculer
Move left ||| Aller à gauche
Move right ||| Aller à droite
Right trigger (RT) ||| Gâchette droite (RT)
Left trigger (LT) ||| Gâchette gauche (LT)
Left bumper (LB) ||| Bouton gauche (LB)
Right bumper (RB) ||| Bouton droit (RB)
Left stick click (LS) ||| Clic du stick gauche (LS)
Right stick click (RS) ||| Clic du stick droit (RS)
Menu ||| Menu
View ||| Vue
D-pad up ||| Croix directionnelle haut
D-pad down ||| Croix directionnelle bas
D-pad left ||| Croix directionnelle gauche
D-pad right ||| Croix directionnelle droite
# ---- port status
Data is fetched live from  ||| Les données sont récupérées en direct depuis
Loading... ||| Chargement...
Refresh ||| Actualiser
Overall progress · closest effort to playable ||| Progression globale · le projet le plus proche d'être jouable
Top 3 avg: --% ||| Moyenne du top 3 : --%
Top 3 avg: {0}% · Reached: {1} ||| Moyenne du top 3 : {0} % · Atteint : {1}
Story progress ||| Progression de l'histoire
Rendering ||| Rendu
Performance ||| Performance
Stability ||| Stabilité
What changed ||| Ce qui a changé
Click any runner to open its GitHub repository in your browser. ||| Cliquez sur un runner pour ouvrir son dépôt GitHub dans le navigateur.
Open GitHub ↗ ||| Ouvrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programme autonome. Ouvre son dépôt GitHub.
Report a test ||| Signaler un test
Failed to load: {0} ||| Échec du chargement : {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tous les runners basés sur Victory prennent en charge cette page.
Save folder ||| Dossier des sauvegardes
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\\darner\\data\\<TITLE_ID>\\saves. L'ID du titre est différent sur chaque ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
Open save folder ||| Ouvrir le dossier des sauvegardes
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Installez le runner Darner et lancez le jeu une fois ; le dossier est créé automatiquement.
Only works with the Darner based runner. ||| Ne fonctionne qu'avec le runner basé sur Darner.
Mods folder ||| Dossier des mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\\darner\\mods. Le launcher le crée s'il est absent. Le runner charge tous les .dll qu'il contient au prochain démarrage. Le dossier ne peut pas être modifié ici.
Open mods folder ||| Ouvrir le dossier des mods
No mods are installed. ||| Aucun mod n'est installé.
Installed in the mods folder: {0} ||| Installés dans le dossier des mods : {0}
The mods folder could not be created: {0} ||| Impossible de créer le dossier des mods : {0}
Open folder ||| Ouvrir le dossier
Could not open the folder: {0} ||| Impossible d'ouvrir le dossier : {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configurez le dossier du jeu, le chemin de l'exécutable, le stockage et les mises à jour du launcher.
Check for Updates ||| Vérifier les mises à jour
Auto Update: OFF ||| Mise à jour automatique : NON
Auto Update: ON ||| Mise à jour automatique : OUI
Discord RPC: OFF ||| Discord RPC: NON
Discord RPC: ON ||| Discord RPC: OUI
Show Build: OFF ||| Afficher le build : NON
Show Build: ON ||| Afficher le build : OUI
Current version ||| Version actuelle
Current version: v{0} ||| Version actuelle : v{0}
Update Now ||| Mettre à jour maintenant
Game Folder ||| Dossier du jeu
Select Game Folder ||| Choisir le dossier du jeu
Game Executable ||| Exécutable du jeu
Select Game Exe ||| Choisir l'exe du jeu
In Settings, select the folder containing your game files. ||| Dans les paramètres, sélectionnez le dossier qui contient les fichiers du jeu.
In Settings, select the game's .exe file inside the Game Folder. ||| Dans les paramètres, sélectionnez le fichier .exe du jeu dans le dossier du jeu.
Use the folder containing this .exe as your new Game Folder? ||| Utiliser le dossier contenant ce fichier .exe comme nouveau dossier du jeu ?
Open Settings ||| Ouvrir les paramètres
Custom Runners ||| Runners personnalisés
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runners que vous avez ajoutés depuis la liste Lancer. Saisissez l'URL du dépôt GitHub sans « .git » à la fin. Exemple : https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| Son nom et son URL sont effacés. Les fichiers installés sont conservés.
GitHub repository URL ||| URL du dépôt GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Exemple : https://github.com/Marvisak/VIctory (sans « .git » à la fin)
Progress and logs for {0} are on its page. ||| La progression et les journaux de {0} se trouvent sur sa page.
Recommended Settings & Launch Options ||| Réglages recommandés et options de lancement
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Ce que recommande le projet de chaque runner (choisissez votre GPU sur l'écran de lancement), ainsi que vos propres arguments et variables supplémentaires. Les vôtres ont la priorité sur les réglages recommandés.
Recommended settings ||| Réglages recommandés
Recommended settings: ON ||| Réglages recommandés : OUI
Recommended settings: OFF ||| Réglages recommandés : NON
Launch options ||| Options de lancement
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTS SUPPLÉMENTAIRES
Added after the runner's own arguments, e.g. --console series-s ||| Ajoutés après les arguments propres du runner, p. ex. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES D'ENVIRONNEMENT
Name ||| Nom
Value ||| Valeur
Remove ||| Retirer
None yet. Add one, or paste a list of NAME=value lines. ||| Aucune pour l'instant. Ajoutez-en une, ou collez une liste de lignes NAME=value.
+ Add ||| + Ajouter
Add a variable ||| Ajouter une variable
Paste list ||| Coller la liste
Add NAME=value lines from the clipboard ||| Ajoute des lignes NAME=value depuis le presse-papiers
Copy list ||| Copier la liste
Copy these variables as NAME=value lines ||| Copie ces variables sous forme de lignes NAME=value
Remove all ||| Tout retirer
Remove every variable for this runner ||| Retire toutes les variables de ce runner
Storage & Cache ||| Stockage et cache
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start supprime les versions et caches par défaut. Les sauvegardes, mods et dossiers personnalisés sont conservés.
Remove the builds and caches listed below? ||| Supprimer les versions et caches ci-dessous ?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Les fichiers de ces dossiers seront supprimés, sauf data, saves et mods. Les sauvegardes exportées, les dossiers personnalisés et les fichiers du jeu seront conservés.
Cool Start (Reset) ||| Cool Start (réinitialiser)
Review default builds and caches before deleting them ||| Vérifier les versions et caches par défaut avant de les supprimer
Refresh Sizes ||| Actualiser les tailles
Custom Directories ||| Dossiers personnalisés
Runners Folder ||| Dossier des runners
Browse... ||| Parcourir...
Reset ||| Réinitialiser
Pipeline Cache ||| Cache des pipelines
Pipeline / Shader Cache ||| Cache des pipelines / shaders
Delete Cache ||| Supprimer le cache
Installed Runners ||| Runners installés
Delete ||| Supprimer
Review Before Build: OFF ||| Vérifier avant compilation : NON
Review Before Build: ON ||| Vérifier avant compilation : OUI
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Sépare Installer / Mettre à jour en Mettre à jour le code (télécharge le runner avec git, ne compile ni ne lance rien) et Compiler (compile le code téléchargé sans le mettre à jour), afin de pouvoir vérifier le nouveau code d'un runner avant de le compiler.
Select Custom Runners Directory ||| Sélectionnez le dossier des runners personnalisés
Select Custom Pipeline / Shader Cache Directory ||| Sélectionnez le dossier du cache des pipelines / shaders
Select the game folder ||| Sélectionnez le dossier du jeu
Select the game exe (game_scarlett_master.exe) ||| Sélectionnez l'exe du jeu (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Les réglages recommandés sont désactivés pour Darner (le runner gère ses propres réglages).
GPU is set to Off — recommended settings are disabled. ||| Le GPU est désactivé : les réglages recommandés sont désactivés.
This runner has no recommended settings. ||| Ce runner n'a pas de réglages recommandés.
Arguments: {0} ||| Arguments : {0}
Environment variables: none. ||| Variables d'environnement : aucune.
Environment variables: ||| Variables d'environnement :
No runners are installed yet. Install one on the Launch page first. ||| Aucun runner n'est encore installé. Installez-en un d'abord sur la page de lancement.
Nothing to paste: copy lines like NAME=value first. ||| Rien à coller : copiez d'abord des lignes comme NAME=value.
Nothing to copy yet. ||| Rien à copier pour l'instant.
Copied {n0} variable(s) to the clipboard. ||| {n0} variable(s) copiée(s) dans le presse-papiers.
Could not copy: {0} ||| Impossible de copier : {0}
Not saved: {0} ||| Non enregistré : {0}
Saved. No launch options. It starts normally. ||| Enregistré. Aucune option de lancement. Il démarre normalement.
No launch options. It starts normally. ||| Aucune option de lancement. Il démarre normalement.
Saved. {n0} variable(s), arguments: {1}. ||| Enregistré. {n0} variable(s), arguments : {1}.
Saved. {n0} variable(s). ||| Enregistré. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), arguments : {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Ajoutez un nom.
A name cannot contain =. ||| Un nom ne peut pas contenir « = ».
This name is already in a row above. ||| Ce nom est déjà présent dans une ligne au-dessus.
# ---- launcher update
Checking for updates... ||| Recherche de mises à jour...
No releases published yet (current: v{0}). ||| Aucune version publiée pour l'instant (actuelle : v{0}).
Update available: {0} (current: v{1}). ||| Mise à jour disponible : {0} (actuelle : v{1}).
You are up to date (v{0}). ||| Vous êtes à jour (v{0}).
Latest release: {0} (current: v{1}). ||| Dernière version : {0} (actuelle : v{1}).
Could not check for updates: {0} ||| Impossible de rechercher les mises à jour : {0}
Update failed: {0} ||| Échec de la mise à jour : {0}
Update {0} found, but its download is not ready yet. ||| La mise à jour {0} a été trouvée, mais son téléchargement n'est pas encore prêt.
Updating to {0}... the launcher restarts by itself. ||| Mise à jour vers {0}... le launcher redémarre tout seul.
Updating to {0}: {1} ||| Mise à jour vers {0} : {1}
Auto Update failed: {0} ||| Échec de la mise à jour automatique : {0}
Downloading update... ||| Téléchargement de la mise à jour...
Extracting update... ||| Extraction de la mise à jour...
Restarting launcher... ||| Redémarrage du launcher...
Downloading update... {0}% ||| Téléchargement de la mise à jour... {0} %
Checking the download... ||| Vérification du téléchargement...
Installing update... ||| Installation de la mise à jour...
# ---- saves backup, LarpCity settings and bindings, play screen, run problems
Versions this old have many bugs that are already fixed. Update to get the latest features and a smoother experience. ||| Les versions aussi anciennes ont beaucoup de bugs déjà corrigés. Mettez à jour pour profiter des nouveautés et d'une meilleure fluidité.
Your launcher is very out of date ||| Votre launcher est très en retard
Back up your progress, install saves and open the save folders. ||| Copiez votre progression, installez des sauvegardes et ouvrez leurs dossiers.
Search saves ||| Rechercher une sauvegarde
Selected save ||| Sauvegarde choisie
Vodka Save folder ||| Dossier de sauvegarde de Vodka
Trainers, menus and add-ons for your runners. ||| Trainers, menus et ajouts pour vos runners.
About ||| À propos
Character editor ||| Éditeur de personnage
Downloads the newest release. ||| Télécharge la dernière version.
Downloads the newest Achievements.dll. ||| Télécharge le dernier Achievements.dll.
Only works with the VISE mod. If VISE is not installed, it will not work. ||| Ne marche qu'avec le mod VISE. Sans VISE, il ne marchera pas.
Edit your character in the game. Install asks which runner it is for. ||| Modifiez votre personnage dans le jeu. L'installation demande pour quel runner.
The version you have, and when the launcher looks for a new one. ||| Votre version, et quand le launcher en cherche une nouvelle.
Where your copy of the game is. Every runner reads it from here. ||| L'emplacement de votre copie du jeu. Tous les runners la lisent ici.
Your own runners, their addresses and their launch options. ||| Vos propres runners, leurs adresses et leurs options de lancement.
What the launcher keeps on this PC, and how to free space. ||| Ce que le launcher garde sur ce PC, et comment libérer de la place.
Add the launcher to your Steam library. ||| Ajoutez le launcher à votre bibliothèque Steam.
Language, size and how the launcher behaves. ||| Langue, taille et comportement du launcher.
Now playing ||| En cours
Back to launcher ||| Retour au launcher
Stop game ||| Arrêter le jeu
Stopping… ||| Arrêt…
This session ||| Cette partie
Total play time ||| Temps de jeu total
Started ||| Début
Last save backup ||| Dernière copie
Shortcuts ||| Raccourcis
Keyboard controls ||| Touches du clavier
Back up saves ||| Copier les sauvegardes
Saves folder ||| Dossier des sauvegardes
Runner folder ||| Dossier du runner
Session details ||| Détails de la partie
Live log ||| Journal en direct
Type here to answer a question from the runner, then press Enter. ||| Répondez ici à une question du runner, puis appuyez sur Entrée.
Play time by runner ||| Temps de jeu par runner
This game was already running, so its live log and input are not available here. ||| Ce jeu tournait déjà : son journal en direct et sa saisie ne sont pas disponibles ici.
Open game screen ||| Ouvrir l'écran du jeu
Play is locked until this game is closed. ||| Lancer est bloqué tant que ce jeu est ouvert.
Stop the running game before starting another one. ||| Arrêtez le jeu en cours avant d'en lancer un autre.
Continue ||| Continuer
Which runner is Modmee Character Editor for? ||| Pour quel runner est Modmee Character Editor ?
May not work for all runners. Known to work on Vodka, Larpcity, and Original Larp. ||| Peut ne pas marcher avec tous les runners. Marche avec Vodka, Larpcity et Original Larp.
Could not read latest version. ||| Impossible de lire la dernière version.
Fetching latest release... ||| Recherche de la dernière version…
No zip asset found in latest release. ||| Aucun zip dans la dernière version.
Fetching releases... ||| Recherche des versions…
No releases found. ||| Aucune version trouvée.
Installing... ||| Installation…
Best save now ||| Meilleure sauvegarde actuelle
Backup history ||| Historique des copies
No backups yet ||| Pas encore de copie
The first one appears here after a runner has saved the game. ||| La première apparaîtra ici après une sauvegarde dans un jeu.
Tip: inside the game, press F1 for the game's own menu. Settings changed here apply the next time the game starts. ||| Astuce : dans le jeu, F1 ouvre son propre menu. Les réglages changés ici s'appliquent au prochain démarrage.
None yet ||| Aucune
The game is not waiting for any input. ||| Le jeu n'attend aucune saisie.
That folder does not exist yet. ||| Ce dossier n'existe pas encore.
Ultimate Edition and Vice City Pack added in your game. ||| L'Ultimate Edition et le Vice City Pack sont ajoutés à votre jeu.
Adds the Ultimate Edition and Vice City Pack store ids to Vodka's launch options (LARP_OWNED). ||| Ajoute les identifiants de l'Ultimate Edition et du Vice City Pack aux options de lancement de Vodka (LARP_OWNED).
Turned off while VarIable Weather Everywhere is installed for Vodka (Mods page). ||| Désactivé tant que VarIable Weather Everywhere est installé pour Vodka (page Mods).
Skip intro ||| Passer l'intro
Copy path ||| Copier le chemin
Copied ||| Copié
Series S ||| Series S
Series X ||| Series X
Saved. ||| Enregistré.
Replace ||| Remplacer
Record ||| Enregistrer la touche
Add key ||| Ajouter une touche
Press input… ||| Appuyez sur une touche…
Unsaved binding discarded. ||| Modification de la touche annulée.
Bindings ||| Touches
HUD and stats ||| HUD et statistiques
Shadows ||| Ombres
Water and volumetrics ||| Eau et volumétrie
Output ||| Sortie
Mouse ||| Souris
Camera ||| Caméra
Vehicle ||| Véhicule
Controller ||| Manette
On-screen indicators ||| Indicateurs à l'écran
Performance panels ||| Panneaux de performances
Small panel ||| Petit panneau
Memory budgets ||| Budgets mémoire
Detail ||| Détail
Latency ||| Latence
The game picture will show here after the Quick Play setup. ||| L'image du jeu s'affichera ici après la configuration du Jeu rapide.
Untested: read by the title, their effect here is not known ||| Non testés : lus par le jeu, leur effet ici n'est pas connu
Runner default ||| Par défaut du runner
Controls profile ||| Profil de commandes
Classic PC (default) ||| PC classique (par défaut)
Modern PC ||| PC moderne
Custom ||| Personnalisé
Enable mouse and keyboard ||| Activer souris et clavier
Mouse sensitivity ||| Sensibilité de la souris
Invert mouse Y axis ||| Inverser l'axe Y de la souris
Invert mouse wheel ||| Inverser la molette
Auto-center the camera when driving ||| Recentrer la caméra en conduisant
Keyboard driving ||| Conduite au clavier
Walking speed ||| Vitesse de marche
Left-click melee ||| Corps à corps au clic gauche
Aim-down-sights sensitivity ||| Sensibilité en visée
Stick drag range ||| Course du glisser de stick
Mouse flight controls ||| Pilotage d'avion à la souris
Input mode ||| Mode de saisie
Button icons ||| Icônes des boutons
DualSense adaptive triggers ||| Gâchettes adaptatives DualSense
DualSense trigger intensity ||| Force des gâchettes DualSense
DualSense light bar ||| Barre lumineuse DualSense
DualSense USB haptics ||| Vibrations haptiques USB DualSense
DualSense haptics gain ||| Gain haptique DualSense
Menu style ||| Style du menu
Menu background transparency (%) ||| Transparence du fond du menu (%)
Menu text size ||| Taille du texte du menu
Window mode ||| Mode de fenêtre
Stretch to the window ||| Étirer à la fenêtre
Frame generation pacing ||| Cadence de la génération d'images
Start-up advice ||| Conseils au démarrage
Performance panel at start (F9) ||| Panneau de performances au démarrage (F9)
Panels size ||| Taille des panneaux
Panel corner ||| Coin du panneau
Panel background ||| Fond du panneau
Panel colour ||| Couleur du panneau
Frame time and 1% low ||| Temps d'image et 1 % bas
Small ||| Petit
Package streaming budget (MB) ||| Budget de streaming du paquet (Mo)
F10 streaming budget (MB) ||| Budget de streaming F10 (Mo)
GPU memory budget (MiB) ||| Budget mémoire de la carte (Mio)
Move forward / Gas ||| Avancer / Accélérer
Move backward / Brake ||| Reculer / Freiner
Move left / Steer left ||| Gauche / Tourner à gauche
Move right / Steer right ||| Droite / Tourner à droite
Jump / Confirm (A) ||| Sauter / Valider (A)
Melee (X) ||| Corps à corps (X)
Crouch / Back (B) ||| S'accroupir / Retour (B)
Enter / Hijack (Y) ||| Monter / Voler un véhicule (Y)
Interact (D-pad Right) ||| Interagir (croix droite)
Weapon wheel (LB) ||| Roue des armes (LB)
Cover / Next inventory (RB) ||| Couvert / Inventaire suivant (RB)
Sprint / Horn (LS) ||| Sprinter / Klaxon (LS)
Look behind (RS) ||| Regarder derrière (RS)
Focus / Special (LS+RS) ||| Concentration / Spécial (LS+RS)
Pause / Menu (Start) ||| Pause / Menu (Start)
Camera / View (Back) ||| Caméra / Vue (Back)
D-pad Up (Phone) ||| Croix haut (téléphone)
Shoot fallback (RT) ||| Tir de secours (RT)
Aim fallback (LT) ||| Visée de secours (LT)
Driving handbrake (A) ||| Frein à main (A)
Mouse -> Right stick ||| Souris -> stick droit
Walk (hold) ||| Marcher (maintenir)
Horn (in vehicle) ||| Klaxon (en véhicule)
Radio / vehicle menu (in vehicle) ||| Radio / menu véhicule (en véhicule)
Headlights (in vehicle) ||| Phares (en véhicule)
Additional melee key (X) ||| Touche de corps à corps supplémentaire (X)
Confirm (A) ||| Valider (A)
Cancel (B) ||| Annuler (B)
Pause (Start) ||| Pause (Start)
Map (Start) ||| Carte (Start)
Aircraft: throttle up / climb ||| Avion : plus de gaz / monter
Aircraft: throttle down / descend ||| Avion : moins de gaz / descendre
Aircraft: yaw left (X) ||| Avion : lacet gauche (X)
Aircraft: yaw right (B) ||| Avion : lacet droite (B)
Aircraft: pitch forward (nose down) ||| Avion : piquer
Aircraft: pitch back (nose up) ||| Avion : cabrer
Aircraft: roll left ||| Avion : roulis gauche
Aircraft: roll right ||| Avion : roulis droite
Aircraft: fire (RB) ||| Avion : tirer (RB)
Aircraft: landing gear (L3) ||| Avion : train d'atterrissage (L3)
Puzzle drag: left stick (hold) ||| Glisser (énigmes) : stick gauche (maintenir)
Puzzle drag: right stick (R icon) ||| Glisser (énigmes) : stick droit (icône R)
ready ||| prêt
Downloading... ||| Téléchargement...
Folder not found ||| Dossier introuvable
unknown ||| inconnue
Revert edit ||| Annuler la modification
Restore this binding’s last saved keys. ||| Remet les dernières touches enregistrées de cette commande.
Movement and interaction ||| Déplacements et interaction
Combat ||| Combat
Driving ||| Conduite
Aircraft ||| Aéronefs
Camera and puzzles ||| Caméra et énigmes
D-pad and menus ||| Croix directionnelle et menus
Other controls ||| Autres commandes
Choose the new folder ||| Choisissez le nouveau dossier
Choose the new folder for FoxHound ||| Choisissez le nouveau dossier de FoxHound
The installed LarpCity version changed. Reopen settings before saving bindings. ||| La version de LarpCity installée a changé. Rouvrez les réglages avant d'enregistrer les touches.
Pick a release. Its commit is downloaded and built. Pre-releases are included. ||| Choisissez une version. Son commit est téléchargé puis compilé. Les préversions sont incluses.
Install Source ▾ ||| Installer la source ▾
Update Source ▾ ||| Mettre à jour la source ▾
Gimzzy - Based from Larp ||| Gimzzy - basé sur Larp
Resolution the game starts with ||| Résolution de démarrage du jeu
Save Backup ||| Copie des sauvegardes
Not installed. ||| Non installé.
Truekeys-Only for ||| Truekeys seulement pour
Install Release ▾ ||| Installer une version ▾
Update Release ▾ ||| Mettre à jour la version ▾
Choose a release ||| Choisir une version
(pre-release) ||| (préversion)
New release available ||| Nouvelle version disponible
Error fix ||| Aide aux erreurs
Find my game ||| Trouver mon jeu
Show game name in Steam: OFF ||| Afficher le nom du jeu dans Steam : NON
Show game name in Steam: ON ||| Afficher le nom du jeu dans Steam : OUI
Game name shown in Steam ||| Nom du jeu affiché dans Steam
Add your runner to steam ||| Ajouter votre runner à Steam
Add to Steam ||| Ajouter à Steam
Move folder… ||| Déplacer le dossier…
Move… ||| Déplacer…
Open saves folder ||| Ouvrir le dossier des sauvegardes
Use the launcher's own folder ||| Utiliser le dossier du launcher
Open saves and mods folder ||| Ouvrir le dossier des sauvegardes et mods
Use another saves folder… ||| Utiliser un autre dossier de sauvegardes…
Move saves, cache and mods… ||| Déplacer sauvegardes, cache et mods…
Reset saves folder ||| Rétablir le dossier des sauvegardes
Using your copy ||| Votre copie est utilisée
Your copy is no longer there ||| Votre copie n'est plus là
Installed in ||| Installé dans
Source downloaded, not built ||| Source téléchargée, non compilée
Already have it? ||| Vous l'avez déjà ?
Use the copy on your PC instead of downloading it again. ||| Utilisez la copie de votre PC au lieu de la télécharger de nouveau.
Find it for me ||| Le trouver pour moi
Open ||| Ouvrir
Manage ||| Gérer
Use a different copy… ||| Utiliser une autre copie…
Search this PC… ||| Chercher sur ce PC…
Stop using this copy ||| Ne plus utiliser cette copie
Searching your drives… ||| Recherche sur vos disques…
In use ||| Utilisé
Use this ||| Utiliser
Searching ||| Recherche :
Most progress, then newest ||| La plus avancée, puis la plus récente
Newest, then most progress ||| La plus récente, puis la plus avancée
Only on start and after a game ||| Au démarrage et après un jeu
Best save ||| Meilleure sauvegarde
Check ||| Vérifier
No saves found yet. Start a runner and save the game once, or add a folder below. ||| Aucune sauvegarde trouvée. Lancez un runner et sauvegardez une fois, ou ajoutez un dossier ci-dessous.
Back up best save now ||| Copier la meilleure maintenant
Open backups folder ||| Ouvrir le dossier des copies
Add folder ||| Ajouter un dossier
Add a saves folder the launcher does not know, e.g. a copy on another drive ||| Ajouter un dossier de sauvegardes que le launcher ne connaît pas, par exemple une copie sur un autre disque
Saves found ||| Sauvegardes trouvées
A runner makes its saves folder (data\TITLE_ID\saves) the first time it runs. ||| Un runner crée son dossier de sauvegardes (data\TITLE_ID\saves) à son premier lancement.
Best ||| Meilleure
Added folder ||| Dossier ajouté
No save slots in this folder yet. ||| Pas encore de sauvegarde dans ce dossier.
Back up ||| Copier
Take this folder off the list. Nothing is deleted. ||| Retire ce dossier de la liste. Rien n'est supprimé.
Backups ||| Copies
Untitled save ||| Sauvegarde sans titre
Manual ||| Manuelle
Locked ||| Verrouillée
Restore ||| Restaurer
Lock ||| Verrouiller
Unlock ||| Déverrouiller
Put this save back into a runner's saves folder ||| Remettre cette sauvegarde dans le dossier d'un runner
Let the rotation delete this backup when the slots are full ||| Autoriser la suppression de cette copie quand tous les emplacements sont pris
Keep this backup: the rotation never deletes a locked backup ||| Garder cette copie : une copie verrouillée n'est jamais supprimée automatiquement
Choose a saves folder, a runner's data folder, or the runner folder ||| Choisissez un dossier de sauvegardes, le dossier data d'un runner ou le dossier du runner
Open release page ||| Ouvrir la page de la version
Available ||| Disponible
All ||| Tout
Security ||| Sécurité
Improved ||| Amélioré
Changed ||| Modifié
Refactored ||| Réorganisé
Fixed ||| Corrigé
Removed ||| Supprimé
This page is outside the launcher and opens in your web browser: ||| Cette page est hors du launcher et s'ouvre dans votre navigateur :
Open it? ||| L'ouvrir ?
Open in browser ||| Ouvrir dans le navigateur
Unverified download ||| Téléchargement non vérifié
That .exe is a 32-bit program, not the game. In Settings, select game_scarlett_master.exe inside the Game Folder. ||| Ce .exe est un programme 32 bits, pas le jeu. Dans les Paramètres, choisissez game_scarlett_master.exe dans le dossier du jeu.
Game Exe is the launcher or a runner, not the game. In Settings, select the game's own .exe (usually game_scarlett_master.exe). ||| L'exécutable choisi est le launcher ou un runner, pas le jeu. Dans les Paramètres, choisissez le .exe du jeu (en général game_scarlett_master.exe).
The runner does not recognise this game file ||| Le runner ne reconnaît pas ce fichier de jeu
In Settings, set Game Exe to game_scarlett_master.exe from your own game dump. A patched or modded exe, a different game version, or the launcher's own exe will not work. If it is the right file, update the runner's source and build it again. ||| Dans les Paramètres, choisissez le game_scarlett_master.exe de votre propre copie du jeu. Un exe modifié, une autre version du jeu ou l'exe du launcher ne marchent pas. Si c'est le bon fichier, mettez à jour la source du runner et recompilez-le.
The game ran on the wrong graphics card or out of video memory ||| Le jeu a utilisé la mauvaise carte graphique ou manqué de mémoire vidéo
Replacement shaders are missing ||| Il manque les shaders de remplacement
The runner's files are incomplete. Install it again, or build it again, and keep the shader-replace folder next to its exe. ||| Les fichiers du runner sont incomplets. Réinstallez-le ou recompilez-le, et gardez le dossier shader-replace à côté de son exe.
This graphics card or driver is not supported ||| Cette carte graphique ou ce pilote n'est pas pris en charge
The Direct3D runtime is too old ||| Le moteur Direct3D est trop ancien
The graphics driver reset (device removed) ||| Le pilote graphique a redémarré (carte perdue)
NVIDIA: raise the driver's shader heap (Vodka: Runtime, then NVIDIA profile; LarpCity: Game Settings, Shader Heap). Use Series S on cards with 12 GB or less, update the graphics driver, and remove overclocks and undervolts. ||| NVIDIA : augmentez le shader heap du pilote (Vodka : Runtime, puis profil NVIDIA ; LarpCity : Paramètres du jeu, Shader Heap). Passez en Series S si la carte a 12 Go ou moins, mettez à jour le pilote graphique et retirez les overclocks et undervolts.
The AMD graphics driver crashed ||| Le pilote graphique AMD a planté
Update the AMD driver and the runner, then delete the runner's shader cache (Settings, Storage) and start again. ||| Mettez à jour le pilote AMD et le runner, supprimez le cache de shaders du runner (Paramètres, Stockage), puis relancez.
The game crashed (access violation) ||| Le jeu a planté (violation d'accès)
Update the runner, turn off mods, remove CPU and graphics overclocks, and try Series S. If it keeps happening, send the runner's crashes.log to the runner's project. ||| Mettez à jour le runner, coupez les mods, retirez les overclocks du processeur et de la carte graphique, et essayez la Series S. Si cela continue, envoyez le crashes.log du runner à son projet.
This processor is missing an instruction the runner uses ||| Il manque à ce processeur une instruction utilisée par le runner
The CPU needs AVX2. If you built the runner yourself, clear any RUSTFLAGS target-cpu=native setting and build it again. ||| Le processeur doit gérer AVX2. Si vous avez compilé le runner vous-même, retirez tout réglage RUSTFLAGS target-cpu=native et recompilez.
Set the game first: its folder and game.exe. ||| Choisissez d'abord le jeu : son dossier et son exe.
Installed: version unknown. ||| Installé : version inconnue.
VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys. ||| Le bindings.ini de Vodka est introuvable : son mode clavier n'a pas pu être coupé. Lancez Vodka une fois, puis réinstallez truekeys.
Resolution and the game's graphics settings. ||| Résolution et réglages graphiques du jeu.
Graphics (settings.ini) ||| Graphismes (settings.ini)
Draw distance ||| Distance d'affichage
Crowd density ||| Densité des passants
Traffic density ||| Densité du trafic

# ---- dialogs
Error ||| Erreur
Cool Start (Clean Reset) ||| Cool Start (réinitialisation complète)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start supprimera tous les runners installés (Victory / XCL), le cache des pipelines/shaders et réinitialisera les fichiers locaux d'Americas Launcher.
Are you sure you want to start fresh? ||| Voulez-vous vraiment repartir de zéro ?
Cool Start complete. All runners and local files have been reset. ||| Cool Start terminé. Tous les runners et fichiers locaux ont été réinitialisés.
Cool Start failed: {0} ||| Échec de Cool Start : {0}
Remove all {n0} environment variable(s) for {1}? ||| Retirer les {n0} variable(s) d'environnement de {1} ?
Remove all variables ||| Retirer toutes les variables
Failed to delete pipeline cache: {0} ||| Impossible de supprimer le cache des pipelines : {0}
Failed to delete {0}: {1} ||| Impossible de supprimer {0} : {1}
No GitHub URL is set for this runner yet. ||| Aucune URL GitHub n'est encore définie pour ce runner.
Could not open browser: {0} ||| Impossible d'ouvrir le navigateur : {0}
Before you launch ||| Avant de lancer
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| Aucun sélecteur de fichiers trouvé. Installez zenity ou kdialog, ou saisissez le chemin dans le champ et appuyez sur Entrée.
The game folder does not exist: {0} ||| Le dossier du jeu n'existe pas : {0}
The game exe does not exist: {0} ||| L'exécutable du jeu n'existe pas : {0}
Local folder... ||| Dossier local...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| Utiliser un dossier source local au lieu d'une URL GitHub : rien n'est téléchargé, mis à jour ou vérifié.
Show Pre-launch Tips: ON ||| Afficher les conseils avant lancement : OUI
Show Pre-launch Tips: OFF ||| Afficher les conseils avant lancement : NON
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Affiche les conseils avant le démarrage du jeu. Désactivez pour passer ce dialogue ; vous pouvez le réactiver ici à tout moment.
Don't show this again ||| Ne plus afficher
Before the game starts: ||| Avant le lancement du jeu :
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'option Pipeline n'existe plus. Le jeu collecte déjà son cache pendant que vous jouez. À la deuxième ou troisième partie, les pipelines sont construits.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'option Xbox Series S / X ne fonctionne pas avec certains runners. Si vous avez un écran noir ou un plantage, essayez l'autre version de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Il est conseillé d'utiliser les réglages recommandés de chaque runner. Vous pouvez voir lesquels sont recommandés et ce qu'ils font dans les paramètres.
What limits FPS (F2) ||| Ce qui limite les FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Une ligne en haut indique ce qui freine la fréquence d'images (la carte, le processeur, les shaders encore en création) et ce qui peut aider. F2 l'active ou la désactive pendant le jeu.
Controls ||| Commandes
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto : indications de manette et, avec souris et clavier activés, celles du clavier. Gamepad, DualSense : manettes uniquement. Keyboard : le jeu voit toujours le clavier et la souris.
Vehicle auto-center ||| Centrage automatique des véhicules
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Oui : le jeu replace la caméra derrière le véhicule que vous conduisez. Non : la caméra reste là où vous l'avez tournée.
English keyboard ||| Clavier anglais
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Oui : une disposition de clavier anglaise est utilisée dans la fenêtre du jeu, pour qu'une autre langue de saisie ne capte pas les touches.
GPU (part of its name) ||| GPU (partie de son nom)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Quelle carte graphique fait tourner le jeu, sur un PC qui en a plusieurs. Auto laisse Windows et le jeu choisir.
Frame gen paused in movies ||| Génération d'images suspendue dans les vidéos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Oui : la génération d'images se met en pause pendant la lecture d'une vidéo. Dans le monde du jeu, le jeu travaille avec une vidéo presque à chaque image, donc « oui » peut laisser la génération d'images désactivée en permanence.
Force 3x on RTX 40 (mod) ||| Forcer 3x sur RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 : génération d'images DLSS 3x via MFG Unlocker (un mod). Pas de flip metering sur RTX 40 : le rythme est moins régulier qu'en 2x. Si la carte en donne moins, on reste en 2x. S'applique au prochain démarrage.
Light estimate ||| Estimation de la lumière
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Lumière pour les endroits que le jeu éclaire avec son ray tracing, créée sans lui. Plus haut, plus lumineux à l'ombre. Off : aucune, donc les pièces et les ombres sont plus sombres.
Gray shadow lift ||| Éclaircissement des ombres grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Éclaircit les pixels sombres de la scène avant l'interface. 0 % est désactivé, 100 % est l'éclaircissement maximal. S'applique immédiatement et s'enregistre sans redémarrer.
Neutral probe light ||| Lumière neutre des sondes
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Oui : lumière grise neutre là où l'estimation de la lumière n'en a pas, à la place d'une dominante colorée. Sans effet avec le ray tracing activé ou l'estimation désactivée.
Reflection estimate ||| Estimation des reflets
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Oui : les reflets reçoivent un substitut de ce qu'ils devraient montrer, à la place du ciel. Les couleurs peuvent être bizarres : désactivez si les reflets semblent faux.
Fog cap ||| Plafond de lumière du brouillard
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La lumière maximale que peuvent avoir le brouillard et la brume. Plus bas, le brouillard ne brille pas trop. None : tel que le fait le jeu.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Le ray tracing du jeu : lumière, ombres, reflets. C'est le plus beau, mais plus lent, et il demande plus de mémoire graphique. Off : l'estimation de la lumière le remplace.
Water light ||| Lumière de l'eau
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Oui : l'eau reçoit la lumière de sa propre profondeur. Non : l'eau est plus sombre et plus bleue, et un peu plus rapide.
Face relocation and heat haze ||| Relocalisation des visages et brume de chaleur
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out : deux étapes du jeu sont sautées, la relocalisation des visages et la brume de chaleur. Plus rapide ; sur certaines cartes, elles abîmaient l'image. Run : le jeu fait les deux.
Repainted textures ||| Textures repeintes
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Les textures que le jeu repeint sans le signaler sont contrôlées à cette fréquence. Plus souvent, les changements apparaissent plus tôt, mais cela coûte du temps. Off : les contrôles habituels.
Early depth test ||| Test de profondeur précoce
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Oui : les pixels cachés derrière d'autres sont supprimés avant d'être colorés, comme sur la console. Plus rapide. Non sert aux tests.
Skip big copy-backs ||| Ignorer les grandes copies retour
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Oui : ce que les shaders écrivent dans de grands tampons reste sur la carte, et n'est pas recopié vers le PC à chaque image. Plus rapide. Non seulement pour tester une partie manquante de l'image.
Soft views (no cut freezes) ||| Vues souples (sans gel aux coupures)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Oui : la mémoire que le jeu mappe deux fois est conservée sous forme de copies, et non de vues de fenêtre, qui gelaient le jeu aux coupures.
Texture no wait ||| Textures sans attente
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Oui : une texture encore en chargement est affichée avec ce qui est disponible, sans attendre. Moins de saccades, mais une texture floue un instant.
Relay (speed, triangles) ||| Relais (vitesse, triangles)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envoie le dessin du jeu à la carte depuis un de nos threads. Les niveaux plus élevés sont plus rapides, mais peuvent afficher des triangles cassés sur certains PC : baissez-le si c'est le cas.
Card steps ||| Étapes sur la carte
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Les étapes qui attendaient la carte sur le processeur sont faites sur la carte, dans l'ordre. Les niveaux plus élevés sont plus rapides : baissez-le si l'image se casse.
Constants after placed copies ||| Constantes après les copies placées
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Oui : un remplissage qui lit ce qu'une copie vient d'écrire le prend sur la carte, sans attendre. Plus rapide sur certains PC.
Narrow GPU barriers ||| Barrières GPU étroites
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Oui : les attentes entre les travaux GPU ne couvrent que ce qui est utilisé, et non tout. Peut être plus rapide. Un test : désactivez si l'image se casse.
Indirect batch ||| Lot indirect
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Les dessins que le jeu confie à la carte sont envoyés par lots. Les niveaux plus élevés regroupent davantage : plus rapide. Baissez-le si des parties de l'image disparaissent.
Card compares from (KB) ||| Comparaison sur la carte à partir de (Ko)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Le plus petit tampon du jeu dont les changements sont vérifiés sur la carte au lieu du processeur. Avec 64, davantage de tampons sont vérifiés : moins de temps processeur, plus de mémoire graphique.
Constants heap in place ||| Tas de constantes en place
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Oui : le petit tas graphique du jeu vit dans la mémoire de la carte, sur place, et non sous forme de copies. Un test : désactivez si l'image se casse.
Thin lists ||| Listes fines
Video memory limit ||| Limite de mémoire vidéo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limite la mémoire vidéo utilisée par le jeu, pour laisser de la place aux autres programmes. Un nombre en Mo, au moins 2048. Vide : le budget de Windows.
Clear shader cache ||| Vider le cache des shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Oui : supprime les shaders traduits au démarrage pour qu'ils soient reconstruits. À utiliser si une mise à jour casse l'image.
Preload shaders ||| Précharger les shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Oui : construit tous les shaders avant le lancement du jeu. Moins de saccades ensuite, mais une longue attente au départ.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Oui : les appels de dessin du jeu sont enregistrés sur nos threads. Généralement plus rapide. La génération d'images en a besoin, ou l'envoi asynchrone.
Join parts ||| Regrouper les parties
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Combien de parties du travail du jeu sont envoyées à la carte d'un seul coup. 8 envoie moins de morceaux, plus gros : moins de temps processeur.
Async submit (frame gen without thin) ||| Envoi asynchrone (génération d'images sans listes fines)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Oui : le travail pour la carte est envoyé depuis un de nos threads, dans l'ordre. Permet à la génération d'images de fonctionner avec les listes fines désactivées.
Controls and display ||| Commandes et affichage
Frame generation ||| Génération d'images
Performance (advanced) ||| Performance (avancé)
Picture ||| Image
Hardware ray tracing ||| Ray tracing matériel
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Les rayons du jeu sur les cœurs de ray tracing de la carte. Un essai : à la place du ray tracing ci-dessus, et non avec lui. Les shaders de ray tracing sont de nouveau traduits.
More options ||| Plus d'options
Delete darner.exe in folder ||| Supprimer darner.exe du dossier
Deletes the darner.exe in the folder you chose. ||| Supprime le darner.exe du dossier que vous avez choisi.
Stop the game before deleting darner.exe. ||| Arrêtez le jeu avant de supprimer darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Il n'y a pas encore de darner.exe à supprimer. Installez d'abord le runner.
Could not delete darner.exe: {0} ||| Impossible de supprimer darner.exe : {0}
1. Custom Runner 1 ||| 1. Runner personnalisé 1
2. Custom Runner 2 ||| 2. Runner personnalisé 2
3. Custom Runner 3 ||| 3. Runner personnalisé 3
1. Get FoxHound ||| 1. Obtenir FoxHound
1080p to 1440p ||| 1080p vers 1440p
1113x626 (Balanced) ||| 1113x626 (Équilibré)
1280x720 (Quality) ||| 1280x720 (Qualité)
2. Game Settings ||| 2. Réglages du jeu
3. Settings ||| 3. Paramètres
30 (the game) ||| 30 (le jeu)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra performance, le plus rapide)
6x (most) ||| 6x (maximum)
960x540 (Performance) ||| 960x540 (Performance)
Auto ||| Automatique
Auto (by mode) ||| Automatique (selon le mode)
Balanced ||| Équilibré
DARK AREAS (number, e.g. 0.8) ||| ZONES SOMBRES (nombre, p. ex. 0.8)
DISPLAY ||| AFFICHAGE
DLAA (native) ||| DLAA (natif)
Default ||| Par défaut
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Télécharge foxhound-windows-x64.zip depuis la dernière version et le décompresse.
FRAME RATE ||| FRÉQUENCE D'IMAGES
FSR 3 (older cards) ||| FSR 3 (cartes anciennes)
Full (default) ||| Complète (par défaut)
GAME EXE (game_scarlett_master.exe) ||| EXE DU JEU (game_scarlett_master.exe)
Half ||| Moitié
High ||| Élevée
Install ||| Installer
LOG (e.g. warn) ||| JOURNAL (p. ex. warn)
Launch Game ||| Lancer le jeu
Low ||| Basse
Medium ||| Moyenne
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Nécessite un redémarrage. Les écrans de chargement et les illustrations des menus restent en pleine résolution à chaque réglage.
None ||| Aucune
Off ||| Désactivé
Open FoxHound ||| Ouvrir FoxHound
PROCESS PRIORITY ||| PRIORITÉ DU PROCESSUS
PROFILE ||| PROFIL
Quality ||| Qualité
RESOLUTION ||| RÉSOLUTION
Releases page ||| Page des versions
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Fonctionne en autonome. Installer télécharge le zip de FoxHound et le décompresse ; Lancer le jeu lance Foxhound.exe, qui a sa propre fenêtre de réglages (appuyez sur F1 dans le jeu pour ses réglages).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| DOSSIER STREAMLINE (pour DLSS ; bin\\x64 du SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (plus rapide)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Lance Foxhound.exe. Ses réglages (résolution, DLSS, dossiers...) sont dans sa propre fenêtre.
TEXTURE LOADING ||| CHARGEMENT DES TEXTURES
TEXTURE QUALITY (lower uses less video memory) ||| QUALITÉ DES TEXTURES (les plus basses utilisent moins de mémoire vidéo)
Ultra Performance ||| Ultra performance
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (Go, ou automatique)
WATER (value from launcher.ini) ||| EAU (valeur de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Écrit tel quel. Utilisez la valeur que votre launcher.ini contient déjà.
Americas Launcher crashed ||| Americas Launcher s'est fermé de façon inattendue
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activez « Souris et clavier » et enregistrez. Dans le jeu, appuyez sur F1 > Commandes (souris et clavier) pour modifier les touches.
Could not save: ||| Impossible d'enregistrer :
Downloading FoxHound... ||| Téléchargement de FoxHound...
Game exe (game_scarlett_master.exe) ||| Exe du jeu (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Lancez d'abord Foxhound.exe une fois : le fichier de réglages est alors créé.
Saved. FoxHound uses them the next time it starts. ||| Enregistré. FoxHound les utilisera au prochain démarrage.
Streamline folder (bin\x64) ||| Dossier Streamline (bin\\x64)
Unpacking... ||| Décompression...
The mods folder could not be created: ||| Impossible de créer le dossier des mods :
Could not check: ||| Impossible de vérifier :
Custom Runner ||| Runner personnalisé
Auto Update failed: ||| Échec de la mise à jour automatique :
Could not check for updates: ||| Impossible de rechercher les mises à jour :
Failed to load: ||| Échec du chargement :
Install failed:  ||| Échec de l'installation : 
Loaded from ||| Chargé depuis
Update failed: ||| Échec de la mise à jour :
Custom Runner 1 ||| Runner personnalisé 1
Custom Runner 2 ||| Runner personnalisé 2
Custom Runner 3 ||| Runner personnalisé 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Fichier prêt à l'emploi : « Installer la dernière » ou « Installer une ancienne » télécharge leila.exe. Rien n'est compilé.
Could not load the FoxHound releases: {0} ||| Impossible de charger les versions de FoxHound : {0}
(experimental) ||| (expérimentale)
(installed) ||| (installée)
No releases with a foxhound zip were found. ||| Aucune version avec le zip de foxhound n'a été trouvée.
Choose a FoxHound release to download: ||| Choisissez une version de FoxHound à télécharger :
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| « Installer la dernière » télécharge la dernière version stable de FoxHound. « Installer une ancienne » vous laisse choisir n'importe quelle version, expérimentales comprises.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Télécharge le foxhound-windows-x64.zip stable le plus récent. Les versions expérimentales ne sont pas utilisées.
Pick any FoxHound release, including experimental ones. ||| Choisissez n'importe quelle version de FoxHound, expérimentales comprises.
Darner Save ||| Sauvegardes Darner
VIctory Based Runners Save ||| Sauvegardes des runners basés sur VIctory
Darner Mods ||| Mods Darner
VIctory Based Runners Mods ||| Mods des runners basés sur VIctory
Works with the Victory based runners. ||| Fonctionne avec les runners basés sur Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Pas encore de dossier de sauvegarde. Lancez un runner basé sur Victory une fois ; le dossier est créé automatiquement.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Le title ID est différent sur chaque ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Le launcher le crée s'il manque. Le dossier ne peut pas être modifié ici.
Recommended Runners for now ||| Runners recommandés pour le moment
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Installateur de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Rechercher des mises à jour
Delete ||| Supprimer
Clear all mods ||| Supprimer tous les mods
Darner Mods Folder ||| Dossier des mods de Darner
VIctory Based Runners Mods Folder ||| Dossier des mods des runners basés sur VIctory
Not installed for any runner. ||| Non installé pour aucun runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Avertissement : les mods listés ici sont sous la responsabilité de leurs auteurs. Consultez vous-même la page GitHub et assurez-vous de faire confiance à un mod avant de l'installer ou de le mettre à jour. Ce launcher ne vérifie pas leur sécurité.
Working... ||| En cours...
Check manually added exe ||| Vérifier l'exe ajouté manuellement
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Choisissez un darner.exe que vous avez placé vous-même. Il est considéré comme téléchargé ; sa version est affichée comme inconnue.
Delete everything about darner ||| Supprimer tout ce qui concerne Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Supprime darner.exe et le dossier darner dans %LOCALAPPDATA% (réglages, cache, fichiers NVIDIA, sauvegardes).
Stop the game before deleting darner. ||| Arrêtez le jeu avant de supprimer darner.
There is nothing to delete yet. Install the runner first. ||| Rien à supprimer pour le moment. Installez d'abord le runner.
Wait until darner has finished. ||| Attendez que darner ait fini.
Choose the darner.exe you added yourself ||| Choisissez le darner.exe que vous avez ajouté
The file must be darner.exe. ||| Le fichier doit être darner.exe.
Checking darner.exe against all releases... ||| Vérification de darner.exe avec toutes les versions...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe est défini. Remarque : game_scarlett_master.exe est introuvable dans ce dossier ; darner doit être dans le dossier du jeu.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Activé
On + Boost ||| Activé + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| ENTRÉE SERIES X (définit le mode DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ENTRÉE SERIES S (définit le mode DLSS)
SERIES X OUTPUT ||| SORTIE SERIES X
SERIES S OUTPUT ||| SORTIE SERIES S
Off (no DLSS) ||| Désactivé (sans DLSS)
Off (no DLSS): 1280x720 ||| Désactivé (sans DLSS) : 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA : 1920x1080 (non pris en charge sur Series S)
Quality: 1280x720 ||| Qualité : 1280x720
Balanced: 1113x626 ||| Équilibré : 1113x626
Performance: 960x540 ||| Performance : 960x540
Ultra Performance: 640x360 ||| Ultra performance : 640x360
1920x1080 (the game's) ||| 1920x1080 (celle du jeu)
2560x1440 (experimental) ||| 2560x1440 (expérimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (expérimental, les cartes de 8 Go peuvent manquer de mémoire)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Nécessite DLSS activé, ou FSR 4 comme type de génération d'images.
Get NVIDIA DLSS files ||| Obtenir les fichiers NVIDIA DLSS
Get AMD FSR files ||| Obtenir les fichiers AMD FSR
Open darner-settings.txt ||| Ouvrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Précharge les shaders une seule fois, pour ce lancement seulement, puis lance le jeu.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Téléchargements : chaque bouton ouvre une fenêtre qui exécute la commande Darner (darner get-dlss ou darner get-fsr) et reste ouverte jusqu'à ce que vous la fermiez.
Pipeline / shared cache for Darner ||| Cache de pipeline / partagé pour Darner
Storage & Cache ||| Stockage et cache
Auto Save ||| Sauvegarde automatique
Re-Save ||| Restaurer la sauvegarde
Darner Save folder ||| Dossier de sauvegarde de Darner
VIctory Based Runners Save folder ||| Dossier de sauvegarde des runners basés sur VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Sauvegardes du dossier saves du dépôt GitHub. Installer place la sauvegarde choisie dans Darner, les runners basés sur VIctory, ou les deux.
Controls and display ||| Commandes et affichage
Performance (advanced) ||| Performances (avancé)
FPS and stats position ||| Position des FPS et des statistiques
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Le coin où s'affichent la ligne d'images par seconde et le panneau de statistiques. Choisissez-en un qui ne masque pas les indicateurs du jeu, comme la santé (en haut à gauche) ou l'argent et les munitions (en haut à droite).
Top left ||| En haut à gauche
Top right ||| En haut à droite
Bottom left ||| En bas à gauche
Bottom right ||| En bas à droite
Stats panel transparency ||| Transparence du panneau de statistiques
How see-through the stats panel is. ||| Degré de transparence du panneau de statistiques.
HDR (turn on Windows HDR first) ||| HDR (activez d'abord le HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activé : le jeu affiche le HDR selon la luminosité de votre écran. Désactivé : SDR, comme avant.
Map key speed ||| Vitesse des touches sur la carte
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Jusqu'où les touches poussent le stick sur la carte et dans les menus ; WASD déplace donc la sélection plus lentement. 1 correspond à la vitesse normale du jeu. Les touches à pied ne sont pas modifiées.
0.5 (default) ||| 0,5 (par défaut)
1 (full) ||| 1 (pleine)
Skip intro videos ||| Passer les vidéos d'introduction
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activé : passe les logos et vidéos d'introduction au démarrage. Les vidéos en cours de jeu sont toujours lues.
Sharpen amount ||| Intensité de netteté
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Affine l'image produite par DLSS avant l'affichage de l'interface. Plus la valeur est élevée, plus l'image est nette. Seulement si DLSS est activé.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS suit les contours. CAS accentue aussi les textures fines. CAS ne fonctionne qu'avec une image en couleurs 8 bits ; sinon, NIS.
Texture LOD bias ||| Biais de LOD des textures
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un biais de niveau de détail de texture ajouté aux échantillonneurs du jeu. OFF correspond à la valeur d'origine du jeu.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO DOUX
Card reads game memory ||| La carte lit la mémoire du jeu
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activé : la carte lit des parties de la mémoire du jeu à leur emplacement, sans copie. Moins de mémoire PC. Peut être plus lent ou ne pas fonctionner avec toutes les cartes. Désactivé : copies, comme avant.
Off (copies) ||| Désactivé (copies)
Part ||| Partiel
Part and buffers ||| Partiel et tampons
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Installer worldsmith.dll dans :
Choose at least one runner. ||| Choisissez au moins un runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| AVERTISSEMENT : cet avertissement s'applique à TOUS les mods de cette liste. Les mods relèvent de la responsabilité de leurs auteurs. Consultez vous-même la page GitHub de chaque mod et assurez-vous de lui faire confiance avant de l'installer.
1. Get ReVIctory ||| 1. Obtenir ReVIctory
Launch ReVIctory ||| Lancer ReVIctory
Running... ||| En cours...
Choose a ReVIctory release to download: ||| Choisissez une version de ReVIctory à télécharger :
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install télécharge victory.exe dans votre Dossier du jeu (dans Paramètres). Lancer le jeu le lance ; Arrêter le jeu l'arrête.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Définissez d'abord le Dossier du jeu dans Paramètres. victory.exe y sera téléchargé.
Delete victory.exe in folder ||| Supprimer victory.exe du dossier
Delete everything about ReVIctory ||| Supprimer tout ce qui concerne ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| FORMAT D'IMAGE (image 1440p Series X)
1.5. Get Community Fix ||| 1.5. Obtenir le Community Fix
3. Game settings ||| 3. Paramètres du jeu
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Un correctif communautaire pour larp.exe, mais il n'est pas obligatoire. Quand vous mettez à jour le runner normalement, il faut réappliquer ce patch.
(Patch applied) ||| (Patch appliqué)
(Not applied, but not required) ||| (Non appliqué, mais pas obligatoire)
Install V ||| Installer V
Delete Community fix ||| Supprimer le Community Fix
Change game folder ||| Changer le dossier du jeu
Change folder ||| Changer de dossier
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Choisissez le dossier du jeu. C'est aussi le Game Folder des Paramètres, et game-dir.txt est réécrit avec lui.
Choose the game folder ||| Choisissez le dossier du jeu
Choose a fix release (newest first): ||| Choisissez une version du fix (les plus récentes d'abord) :
Choose a CNF release to download: ||| Choisissez une version de CNF à télécharger :
Download the normal runner first: 1. Get the runner. ||| Téléchargez d'abord le runner normal : 1. Obtenir le runner.
Not applied yet. Click Install V. ||| Pas encore appliqué. Cliquez sur Installer V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Remet le larp.exe normal (larp-original.exe). Ne fonctionne que tant que le fix est appliqué.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Impossible d'ouvrir les options de lancement ({0}). Les modifications ne seront pas enregistrées tant que le lanceur n'est pas redémarré.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Impossible de lire les options de lancement ({0}). Les modifications ne seront pas enregistrées tant que le lanceur n'est pas redémarré.
Launch options could not be read ({0}). The file was kept as {1}. ||| Impossible de lire les options de lancement ({0}). Le fichier a été conservé sous le nom {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| Le fichier des options de lancement était endommagé ; il a été conservé sous le nom {0} puis réécrit.
Unknown error ||| Erreur inconnue
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Mémoire
Tools ||| Outils
Keyboard ||| Clavier
Gamepad ||| Manette
DualSense (native) ||| DualSense (natif)
Left out ||| Non utilisé
Run (slower, smears) ||| Exécuter (plus lent, traînée)
Every frame ||| Chaque image
Every 4 frames ||| Toutes les 4 images
0% (off) ||| 0 % (désactivé)
10% ||| 10 %
20% ||| 20 %
30% ||| 30 %
40% ||| 40 %
50% ||| 50 %
60% ||| 60 %
70% ||| 70 %
80% ||| 80 %
90% ||| 90 %
100% (max) ||| 100 % (max)
1 (off) ||| 1 (désactivé)
0 (off) ||| 0 (désactivé)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Enregistré dans {0}. FoxHound les lit au démarrage. Les clés que cette page n'affiche pas sont conservées telles quelles.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Aucun paramètre FoxHound pour l'instant. Lancez Foxhound.exe une fois et choisissez son dossier de jeu ; ces paramètres apparaîtront alors ici.
GPU: AMD ||| GPU : AMD
GPU: Nvidia ||| GPU : Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Votre sauvegarde actuelle a été conservée dans un dossier de sauvegarde nommé saves.old, à côté du dossier des sauvegardes, pour : {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Cette sauvegarde reste identique désormais, quel que soit le nombre d'installations. Pour restaurer votre sauvegarde actuelle, appuyez sur Re-Save.
VIctory Based Runners ||| Runners basés sur VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Il n'y a pas encore de victory.exe à supprimer. Installez d'abord le runner.
{0} is not in the CNF folder. Install CNF again. ||| {0} n'est pas dans le dossier CNF. Réinstallez CNF.
Delete everything in the mods folder of {0}? ||| Supprimer tout le contenu du dossier mods de {0} ?
Some files could not be deleted: ||| Certains fichiers n'ont pas pu être supprimés :
Frame-rate cap ||| Limite de fréquence d'images
Upscaler ||| Upscaler
Upscaler mode ||| Mode de l'upscaler
Upscaler sharpening ||| Netteté de l'upscaler
Frame generator ||| Générateur d'images
Texture detail ||| Détail des textures
Render scale (title's) ||| Échelle de rendu (du jeu)
Temporal anti-aliasing ||| Anticrénelage temporel
Motion blur ||| Flou de mouvement
Motion blur limit ||| Limite du flou de mouvement
Motion blur scale ||| Échelle du flou de mouvement
Gamma ||| Gamma
Sync interval ||| Intervalle de synchronisation
Desired frame rate ||| Fréquence d'images souhaitée
Sun shadow quality ||| Qualité des ombres du soleil
Global illumination quality ||| Qualité de l'éclairage global
Graphics quality preset ||| Préréglage de qualité graphique
Lighting quality ||| Qualité de l'éclairage
Local shadow quality ||| Qualité des ombres locales
Mirror quality ||| Qualité des miroirs
Particle quality ||| Qualité des particules
Reflection quality ||| Qualité des reflets
Subsurface scattering ||| Diffusion sous-surface
Tessellation ||| Tessellation
Texture quality ||| Qualité des textures
Volumetrics quality ||| Qualité des volumétriques
Water quality ||| Qualité de l'eau
Asynchronous compute ||| Calcul asynchrone
Light through thin surfaces ||| Lumière à travers les surfaces fines
Ray-tracing structure quality ||| Qualité des structures de ray tracing
Damage models ||| Modèles de dégâts
Decal quality ||| Qualité des décalques
Decoration texture shift ||| Décalage des textures de décoration
Deep surface quality ||| Qualité des surfaces profondes
Sun screen-space shadows ||| Ombres du soleil en espace écran
Fur display quality ||| Qualité d'affichage de la fourrure
Grass detail distance ||| Distance de détail de l'herbe
Hair memory budget ||| Budget mémoire des cheveux
Hair simulation quality ||| Qualité de la simulation des cheveux
Object detail distance ||| Distance de détail des objets
Texture distance, all ||| Distance des textures, toutes
Texture distance, high mat ||| Distance des textures, matériaux élevés
Texture distance, medium mat ||| Distance des textures, matériaux moyens
Texture distance, low mat ||| Distance des textures, matériaux bas
Texture distance, buildings ||| Distance des textures, bâtiments
Texture distance, objects ||| Distance des textures, objets
Texture distance, HD models ||| Distance des textures, modèles HD
Texture distance, lone HD ||| Distance des textures, HD isolé
Texture distance, distant ||| Distance des textures, lointain
Texture distance, far 1 ||| Distance des textures, lointain 1
Texture distance, far 2 ||| Distance des textures, lointain 2
Texture distance, far 3 ||| Distance des textures, lointain 3
Texture distance, far 4 ||| Distance des textures, lointain 4
Small object cull size ||| Taille de suppression des petits objets
Texture upgrades a frame ||| Améliorations de textures par image
Texture streaming quality ||| Qualité du streaming de textures
Lens flare resolution shift ||| Décalage de résolution des reflets de lentille
People texture limit ||| Limite des textures des personnes
People props texture limit ||| Limite des textures des accessoires des personnes
Parallax occlusion quality ||| Qualité de l'occlusion de parallaxe
Ray-traced sun shadows ||| Ombres du soleil en ray tracing
Ray-traced local shadows ||| Ombres locales en ray tracing
Ray-traced distant lights ||| Lumières lointaines en ray tracing
Ray-traced moving shadows ||| Ombres mobiles en ray tracing
See-through shadow quality ||| Qualité des ombres des surfaces translucides
Tinted see-through shadows ||| Ombres teintées des surfaces translucides
Grass shadows ||| Ombres de l'herbe
Long shadows ||| Ombres longues
Particle shadows ||| Ombres des particules
Soft shadows ||| Ombres douces
Sharpening strength (adv.) ||| Force de la netteté (avancé)
Screen-space samples ||| Échantillons en espace écran
Transfer queues ||| Files de transfert
Tree quality ||| Qualité des arbres
Tree tessellation ||| Tessellation des arbres
Imposter quality ||| Qualité des imposteurs
Vehicle detail bias ||| Biais de détail des véhicules
Vehicle texture limit ||| Limite des textures des véhicules
High-detail vehicles ||| Véhicules haute définition
Volumetric lighting quality ||| Qualité de l'éclairage volumétrique
Volumetric full resolution ||| Volumétriques en pleine résolution
Water lighting quality ||| Qualité de l'éclairage de l'eau
Water reflection width ||| Largeur du reflet de l'eau
Water reflection height ||| Hauteur du reflet de l'eau
Water screen-space reflection ||| Reflet de l'eau en espace écran
Water simulation quality ||| Qualité de la simulation de l'eau
Water wave simulation ||| Simulation des vagues de l'eau
Water tessellation ||| Tessellation de l'eau
Weapon texture limit ||| Limite des textures des armes
Height-map shadow quality ||| Qualité des ombres en carte de hauteur
Map multisampling ||| Multimuestreo del mapa
Variable-rate shading ||| Ombrage à débit variable
Time-of-day quality ||| Qualité du cycle jour/nuit
Texture level bias ||| Biais de niveau de texture
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Taille de sortie à laquelle le jeu rend : sa fenêtre, ses tampons arrière et les cibles dimensionnées selon la sortie (la taille de rendu en fait partie). Prend effet au prochain démarrage (le jeu crée sa fenêtre et ses tampons arrière à cette taille une fois, au démarrage).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Images par seconde visées par le jeu : l'intervalle d'images qu'il demande et le plus petit pas de son horloge de jeu. Prend effet immédiatement.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| Ce qui upscale l'image : NVIDIA DLSS ou AMD FSR (FSR 4 sur les cartes AMD qui le supportent, sinon FSR 3.1), à la place de celui du jeu, qui rend aux deux tiers de la taille de sortie (désactivé). Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Taille de rendu pendant l'upscaling DLSS ou FSR, chaque côté en fraction de celle de sortie : qualité 0,667, équilibré 0,58, performance 0,5, performance maximale 0,333, arrondi au multiple de 16 pixels le plus proche. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Netteté de l'image agrandie : celle de FSR avec FSR, celle de NVIDIA Image Scaling avec DLSS, aucune avec l'upscaler du jeu. La netteté propre au jeu ne s'applique jamais avec un upscaler. Prend effet immédiatement.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Images générées entre les images du jeu : une, deux ou trois par image (2x à 4x ; FSR en fait une). Nécessite l'upscaling DLSS ou FSR. Prend effet immédiatement.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| Ce qui génère les images entre celles du jeu : la génération d'images NVIDIA DLSS ou celle d'AMD FSR. L'une ou l'autre fonctionne avec l'un ou l'autre upscaler. Prend effet immédiatement.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| Le pilote lance le tick de jeu de chaque image aussi tard que la carte peut la prendre, ainsi ce que fait la manette s'affiche plus tôt. Boost maintient aussi la carte à sa fréquence la plus haute. Cartes NVIDIA. Prend effet immédiatement.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Textures en streaming une ou deux échelles plus grossières que ce que demande le jeu, à toutes les distances : chaque niveau en moins retire environ les trois quarts de la mémoire des textures les plus proches sur la carte. Pour une carte dont la mémoire se remplit (la ligne VRAM du panneau, F9). Prend effet immédiatement.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| L'anticrénelage temporel du jeu : 0 le désactive, au-dessus de 0 il est activé (1 est la valeur par défaut du jeu). Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Flou le plus long, la limite de la longueur du flou de mouvement (la valeur par défaut du jeu est 16). Prend effet immédiatement.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Force du flou de mouvement, un facteur appliqué à sa longueur (la valeur par défaut du jeu est 1). Prend effet immédiatement.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| La fréquence de rafraîchissement de l'écran définit une image ; elle ne fixe la fréquence d'images que lorsque la limite de fréquence est à 0. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Qualité des ombres du soleil. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Qualité de l'éclairage global. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Numéro de préréglage graphique du jeu ; aucun lecteur n'a été trouvé. Prend effet immédiatement.
Quality of the lighting. Takes effect at once. ||| Qualité de l'éclairage. Prend effet immédiatement.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualité des reflets miroir. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of particles. Takes effect at once. ||| Qualité des particules. Prend effet immédiatement.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualité des reflets. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Qualité de la diffusion sous-surface (peau et similaires). Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Tessellation level. Takes effect at once. ||| Niveau de tessellation. Prend effet immédiatement.
Texture quality; no reader of it was found. Takes effect at once. ||| Qualité des textures ; aucun lecteur n'a été trouvé. Prend effet immédiatement.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Qualité des effets volumétriques (brouillard, rais de lumière). Prend effet immédiatement.
Quality of water. Takes effect at once. ||| Qualité de l'eau. Prend effet immédiatement.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Qualité de la lumière à travers les surfaces fines (feuilles, tissus). Prend effet immédiatement.
Quality of the ray-tracing structures. Takes effect at once. ||| Qualité des structures de ray tracing. Prend effet immédiatement.
Damage models of vehicles and objects. Takes effect at once. ||| Modèles de dégâts des véhicules et des objets. Prend effet immédiatement.
Quality of decals. Takes effect at once. ||| Qualité des décalques. Prend effet immédiatement.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Qualité des surfaces profondes (neige, boue, sable qui se déforme). Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Qualité des ombres en espace écran du soleil. Prend effet immédiatement.
Quality of fur. Takes effect at once. ||| Qualité de la fourrure. Prend effet immédiatement.
Distance scale of grass detail. Takes effect at once. ||| Échelle de distance du détail de l'herbe. Prend effet immédiatement.
Memory budget of hair on the card. Takes effect at once. ||| Budget mémoire des cheveux sur la carte. Prend effet immédiatement.
Quality of the hair simulation. Takes effect at once. ||| Qualité de la simulation des cheveux. Prend effet immédiatement.
Distance scale of object detail. Takes effect at once. ||| Échelle de distance du détail des objets. Prend effet immédiatement.
Size under which small objects are not drawn. Takes effect at once. ||| Taille en dessous de laquelle les petits objets ne sont pas dessinés. Prend effet immédiatement.
Quality of texture streaming. Takes effect at once. ||| Qualité du streaming de textures. Prend effet immédiatement.
Quality of parallax occlusion mapping. Takes effect at once. ||| Qualité du mapping d'occlusion de parallaxe. Prend effet immédiatement.
Ray-traced shadows of the sun. Takes effect at once. ||| Ombres du soleil en ray tracing. Prend effet immédiatement.
Ray-traced shadows of local lights. Takes effect at once. ||| Ombres des lumières locales en ray tracing. Prend effet immédiatement.
Ray-traced shadows of distant lights. Takes effect at once. ||| Ombres des lumières lointaines en ray tracing. Prend effet immédiatement.
Ray-traced shadows of moving objects. Takes effect at once. ||| Ombres des objets mobiles en ray tracing. Prend effet immédiatement.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Qualité des ombres des surfaces translucides. Prend effet immédiatement.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Ombres teintées des surfaces translucides. Prend effet immédiatement.
Quality of grass shadows. Takes effect at once. ||| Qualité des ombres de l'herbe. Prend effet immédiatement.
Long shadows. Takes effect at once. ||| Ombres longues. Prend effet immédiatement.
Shadows of particles. Takes effect at once. ||| Ombres des particules. Prend effet immédiatement.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Ombres douces. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Échantillons de la réflexion et de l'occlusion en espace écran. Prend effet immédiatement.
Quality of trees. Takes effect at once. ||| Qualité des arbres. Prend effet immédiatement.
Tessellation of trees. Takes effect at once. ||| Tessellation des arbres. Prend effet immédiatement.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Qualité des imposteurs (substituts plats d'objets lointains). Prend effet immédiatement.
Detail bias of vehicles. Takes effect at once. ||| Biais de détail des véhicules. Prend effet immédiatement.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Qualité de l'éclairage des effets volumétriques. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Qualité de l'éclairage de l'eau. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Width of the water reflection. Takes effect at once. ||| Largeur du reflet de l'eau. Prend effet immédiatement.
Height of the water reflection. Takes effect at once. ||| Hauteur du reflet de l'eau. Prend effet immédiatement.
Screen-space reflections on water. Takes effect at once. ||| Reflets en espace écran sur l'eau. Prend effet immédiatement.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Qualité de la simulation de l'eau. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of the water surface wave simulation. Takes effect at once. ||| Qualité de la simulation des vagues à la surface de l'eau. Prend effet immédiatement.
Tessellation of water. Takes effect at once. ||| Tessellation de l'eau. Prend effet immédiatement.
Quality of the world height-map shadows. Takes effect at once. ||| Qualité des ombres de la carte de hauteur du monde. Prend effet immédiatement.
Multisampling of the map. Takes effect at once. ||| Multisampling de la carte. Prend effet immédiatement.
Variable-rate shading. Takes effect at once. ||| Ombrage à débit variable. Prend effet immédiatement.
Quality of the time-of-day effects. Takes effect at once. ||| Qualité des effets du cycle jour/nuit. Prend effet immédiatement.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Biais de niveau de texture ajouté manuellement (en dessous de 0 plus net, au-dessus de 0 plus flou). Prend effet immédiatement.
Screen effects ||| Effets d'écran
Vignette ||| Vignettage
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Le vignettage propre à l'image. Désactivé le supprime. Activé correspond à celui du jeu. Redémarrage nécessaire.
Aim and speed vignette ||| Vignettage en visée et à grande vitesse
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Le vignettage plus sombre lors de la visée ou d'un déplacement rapide. Désactivé le supprime ; la mesure d'exposition reste alors telle quelle. Activé correspond à celui du jeu. Redémarrage nécessaire.
Dark screen edges ||| Bords d'écran sombres
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| L'assombrissement en haut, en bas et sur les côtés. Désactivé le supprime. Activé correspond à celui du jeu. Redémarrage nécessaire.
Screen overlay ||| Superposition d'écran
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La texture plein écran par-dessus l'image. Désactivé la supprime. Activé correspond à celle du jeu. Redémarrage nécessaire.
Lens flare ||| Reflets de lentille
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Reflets de lentille. Désactivé les supprime. Modifie l'exécutable 1.0.2.1 ; une autre version n'est pas touchée. Activé correspond à celui du jeu. Redémarrage nécessaire.
Depth of field ||| Profondeur de champ
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Le flou de ce qui est plus proche ou plus loin que la mise au point. Désactivé le supprime. Activé correspond à celui du jeu. Redémarrage nécessaire.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing du jeu : lumière, ombres, reflets. Désactivé : l'estimation de lumière prend le relais. Logiciel : le ray tracing propre au jeu, plus lent et plus gourmand en mémoire de carte. Matériel : ses rayons s'exécutent sur les cœurs ray tracing de la carte. Un essai.
Hardware ||| Matériel
Software ||| Logiciel
Installing {0}... ||| Installation de {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} écrit dans settings.ini.
Installed for: {0} ||| Installé pour : {0}
Update available: {0} ||| Mise à jour disponible : {0}
Latest version: {0} ||| Dernière version : {0}
Up to date ({0}). ||| À jour ({0}).
Installed: {0}. Update available: {1}. ||| Installé : {0}. Mise à jour disponible : {1}.
Installed: {0} (up to date). ||| Installé : {0} (à jour).
Latest release: {0}. Click Install to download it. ||| Dernière version : {0}. Cliquez sur Installer pour la télécharger.
Input: {0} ||| Entrée : {0}
Output: {0} ||| Sortie : {0}
■  Stop Game ||| ■  Arrêter le jeu
Updated ||| Mis à jour
Updated: {0} ||| Mis à jour : {0}
1 level down ||| 1 niveau plus bas
2 levels down ||| 2 niveaux plus bas
boost ||| boost
full ||| complet
ultra ||| ultra
{0}  (experimental) ||| {0}  (expérimental)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Effacé. Les boutons de ce runner personnalisé sont désactivés tant qu'aucune URL GitHub n'est définie.
Saved: {0} ||| Enregistré : {0}
This runner has no console selection. ||| Ce runner n'a pas de sélection de console.
the latest release has no darner.exe. ||| la dernière version ne contient pas darner.exe.
the latest release has no {0}. ||| la dernière version ne contient pas {0}.
the latest release has no {0}. Use the Releases page. ||| la dernière version ne contient pas {0}. Utilisez la page des versions.
Foxhound.exe was not found in the zip. ||| Foxhound.exe introuvable dans le zip.
Installed in {0} ||| Installé dans {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| La version installée est inconnue. Dernière version : {0}. Cliquez sur Installer pour l'obtenir.
Add variable ||| Ajouter une variable
No GitHub URL set yet. Set it in Custom Runners above. ||| Aucune URL GitHub définie. Définissez-la dans Runners personnalisés ci-dessus.
Exe runs ||| L'exe se lance
First frame ||| Première image
Main menu ||| Menu principal
In the world ||| Dans le monde
Playable ||| Jouable
Complete ||| Terminé
Groundwork ||| Travaux préparatoires
RT on ||| RT activé
RT off ||| RT désactivé
{n0} testers · {n1} with evidence ||| {n0} testeurs · {n1} avec preuves
All files ||| Tous les fichiers
1080p class: Series S (lightest) ||| Classe 1080p : Series S (la plus légère)
1440p: Series X (tested) ||| 1440p : Series X (testé)
4K: Series X profile ||| 4K : profil Series X
Fullscreen (borderless) ||| Plein écran (sans bordure)
Borderless window ||| Fenêtre sans bordure
Window with a title bar ||| Fenêtre avec barre de titre
30 fps (the title's own) ||| 30 fps (celui du jeu)
60 fps (experimental) ||| 60 fps (expérimental)
Detail on demand ||| Détail à la demande
All detail loaded ||| Tout le détail chargé
Normal ||| Normal
Above normal ||| Au-dessus de la normale
Profile 1 ||| Profil 1
Profile 2 ||| Profil 2
Profile 3 ||| Profil 3
Profile 4 ||| Profil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| La taille de rendu propre au jeu, comme partie de la taille de sortie ; pendant que DLSS ou FSR upscalent, c'est sa taille qui est utilisée à la place. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Qualité des ombres des lumières locales. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Permet au jeu d'exécuter des tâches sur sa file de calcul asynchrone. Prend effet immédiatement.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Résolution des textures de décoration, en décalage de puissance de deux vers le bas. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Texture detail distance scale, all textures. Takes effect at once. ||| Échelle de distance du détail des textures, toutes les textures. Prend effet immédiatement.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Échelle de distance du détail des textures, matériaux haute définition. Prend effet immédiatement.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Échelle de distance du détail des textures, matériaux de détail moyen. Prend effet immédiatement.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Échelle de distance du détail des textures, matériaux à faible détail. Prend effet immédiatement.
Texture detail distance scale, buildings. Takes effect at once. ||| Échelle de distance du détail des textures, bâtiments. Prend effet immédiatement.
Texture detail distance scale, objects. Takes effect at once. ||| Échelle de distance du détail des textures, objets. Prend effet immédiatement.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Échelle de distance du détail des textures, modèles haute définition. Prend effet immédiatement.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Échelle de distance du détail des textures, modèles haute définition sans parent. Prend effet immédiatement.
Texture detail distance scale, distant models. Takes effect at once. ||| Échelle de distance du détail des textures, modèles lointains. Prend effet immédiatement.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Échelle de distance du détail des textures, modèles lointains, niveau 1. Prend effet immédiatement.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Échelle de distance du détail des textures, modèles lointains, niveau 2. Prend effet immédiatement.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Échelle de distance du détail des textures, modèles lointains, niveau 3. Prend effet immédiatement.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Échelle de distance du détail des textures, modèles lointains, niveau 4. Prend effet immédiatement.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Améliorations de détail des textures que le streamer effectue au maximum par image. Prend effet immédiatement.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Résolution des reflets de lentille, en division de puissance de deux de l'écran. Prend effet immédiatement.
Highest texture quality of people. Takes effect at once. ||| Qualité de texture maximale des personnes. Prend effet immédiatement.
Highest texture quality of people's props. Takes effect at once. ||| Qualité de texture maximale des accessoires des personnes. Prend effet immédiatement.
Lets the title use its transfer queues. Takes effect at once. ||| Permet au jeu d'utiliser ses files de transfert. Prend effet immédiatement.
Highest texture quality of vehicles. Takes effect at once. ||| Qualité de texture maximale des véhicules. Prend effet immédiatement.
Vehicles in high detail at once. Takes effect at once. ||| Véhicules en haute définition à la fois. Prend effet immédiatement.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching des effets volumétriques à une résolution non bornée. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
Highest texture quality of weapons. Takes effect at once. ||| Qualité de texture maximale des armes. Prend effet immédiatement.
  by ReTerryDavis ||| par ReTerryDavis
  by readmet3xt-lab ||| par readmet3xt-lab
  by recklessfish ||| par recklessfish
Top 10 of The race, from  ||| Top 10 de The race, depuis
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Flou de mouvement du jeu. Prend effet immédiatement : le jeu recrée ses ressources de rendu.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gamma de l'image, 2,4 pour la valeur par défaut du jeu de 15 (gamma x 0,0533 + 1,6). Prend effet immédiatement.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Un taux d'images que le jeu conserve à côté du plafond ; aucun lecteur n'a été trouvé. Prend effet immédiatement.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Une seconde force de netteté, de la partie avancée ; aucun lecteur n'a été trouvé. Prend effet immédiatement.
Installed in {0} (release {1}) ||| Installé dans {0} (version {1})
Only Install "Update" if you have a full build! ||| N'installez « Update » que si vous avez une version complète !
Export/Import Save ||| Exporter/Importer une sauvegarde
Export Save ||| Exporter la sauvegarde
Import Save ||| Importer une sauvegarde
Choose the runner whose save you want to export. ||| Choisissez le runner dont vous voulez exporter la sauvegarde.
No installed runner has a saves folder yet. ||| Aucun runner installé n'a encore de dossier de sauvegardes.
Exported {0}. ||| {0} exporté.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Ne sélectionnez ni un sous-dossier ni un dossier parent du dossier de sauvegardes. Vous devez sélectionner le dossier de sauvegardes lui-même.
Name this save ||| Nommer cette sauvegarde
Give the save a name: ||| Donnez un nom à la sauvegarde :
A save with this name already exists. ||| Une sauvegarde portant ce nom existe déjà.
Imported {0}. ||| {0} importé.
Export failed: {0} ||| Échec de l'exportation : {0}
Import failed: {0} ||| Échec de l'importation : {0}
The folder must be named "saves". Choose the saves folder itself. ||| Le dossier doit s'appeler « saves ». Choisissez le dossier de sauvegardes lui-même.
The name contains characters that are not allowed in a file name. ||| Le nom contient des caractères interdits dans un nom de fichier.
Choose folder ||| Choisir le dossier
MFG Unlocker for Nvidia ||| MFG Unlocker pour Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Débloque le Multi Frame Generation pour les cartes Nvidia. Il NE fonctionne PAS sur les cartes AMD !
Install MFG Unlocker into: ||| Installer MFG Unlocker dans :
Could not read the MFG Unlocker release page: {0} ||| Impossible de lire la page des versions de MFG Unlocker : {0}
The newest release has no MFGUnlocker zip. ||| La dernière version n'a pas de zip MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Impossible de lire les versions de MFG Unlocker : {0}
No MFG Unlocker release with a zip was found. ||| Aucune version de MFG Unlocker avec un zip n'a été trouvée.
Choose an MFG Unlocker version to download: ||| Choisissez une version de MFG Unlocker à télécharger :
Install an older MFG Unlocker ||| Installer une ancienne version de MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Supprimer MFGUnlocker.dll de : {0} ? Les autres mods ne sont pas touchés.
Could not install MFG Unlocker: {0} ||| Impossible d'installer MFG Unlocker : {0}
The zip has no MFGUnlocker.dll. ||| Le zip ne contient pas MFGUnlocker.dll.
(newest) ||| (la plus récente)
Select Version (+ Pre-Release) ||| Choisir un build (tous)
Stable Last ||| Dernière stable
Controller Navigation: ON ||| Navigation manette : ON
Controller Navigation: OFF ||| Navigation manette : OFF
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Naviguez dans le launcher avec une manette Xbox (XInput) : croix directionnelle ou stick gauche pour vous déplacer, A pour valider, B pour revenir, LB/RB pour changer de page. Mis en pause pendant un jeu. Les manettes PlayStation fonctionnent via Steam Input ou DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Supprime la sauvegarde locale sélectionnée. Les sauvegardes GitHub ne peuvent pas être supprimées.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Seules les sauvegardes locales peuvent être supprimées. Les sauvegardes GitHub ne sont pas touchées.
Delete this local save? This cannot be undone. ||| Supprimer cette sauvegarde locale ? Action irréversible.
Could not delete the save: {0} ||| Impossible de supprimer la sauvegarde : {0}
Deleted {0}. ||| {0} supprimé.
Quit ||| Quitter
Quit Americas Launcher? ||| Quitter Americas Launcher ?
Game ||| Jeu
Runners & Storage ||| Runners et stockage
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Vérifiez folders.txt et terminez tout déplacement de dossier en attente dans Darner, puis actualisez la page.
Check the Vodka data folder in Launch Options before managing saves. ||| Vérifiez le dossier de données de Vodka dans les options de lancement avant de gérer les sauvegardes.
Limit startup update checks to once every 10 hours ||| Au démarrage, vérifier les mises à jour au plus toutes les 10 heures
Uninstall Darner… ||| Désinstaller Darner…
Uninstall ReVIctory… ||| Désinstaller ReVIctory…
Saves, data and mods are kept by default. ||| Par défaut, les sauvegardes, les données et les mods sont conservés.
Delete only {0}? Other files are kept. ||| Supprimer uniquement {0} ? Les autres fichiers seront conservés.
Remove {0} and its local files? The game folder is kept. ||| Supprimer {0} et ses fichiers locaux ? Le dossier du jeu sera conservé.
Clear this box to also delete saves, data and mods. ||| Décochez cette case pour supprimer aussi les sauvegardes, les données et les mods.
Keep saves, data and mods ||| Conserver les sauvegardes, les données et les mods
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Supprimer uniquement bin\larp.exe ? Les autres fichiers de ce dossier personnalisé seront conservés.
Launcher updates ||| Mises à jour du launcher
Yes ||| Oui
No ||| Non
Folders ||| Dossiers
soon ||| bientôt
Update Available ||| Mise à jour disponible
Launcher Language ||| Langue du launcher
Show Runners Name: ON ||| Afficher le nom du runner : ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Affiche le nom du runner sur Discord pendant qu'un jeu tourne. Désactivez pour n'afficher que GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / cache partagé pour CNF
Pipeline / shared cache for Original CNF ||| Pipeline / cache partagé pour Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / cache partagé pour Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / cache partagé pour Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Affiche l'état d'Americas Launcher sur Discord pendant que le lanceur est ouvert.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Affiche le nom du build actif sur Discord pendant qu'un jeu tourne. Désactivez cette option pour n'afficher que GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Si Sécurité Windows signale Original CNF, laissez le fichier bloqué. Vérifiez la source du téléchargement et demandez à l’équipe du runner d’examiner l’alerte avant de le lancer.
Mods for CNF may not work yet. This has not been tested. ||| Les mods pour CNF ne fonctionnent peut-être pas encore. Cela n'a pas été testé.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. Le lanceur la crée si elle manque. Le dossier ne peut pas être modifié ici.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. L'ID du jeu est différent sur chaque ordinateur, le lanceur le cherche donc pour vous. Le dossier ne peut pas être modifié ici.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Pas encore trouvé. Lancez CNF une fois pour créer le dossier data\TITLE_ID\saves, puis cliquez sur Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Pas encore trouvé. Lancez CNF une fois pour créer le dossier data\TITLE_ID, puis rouvrez cette page.
Play Series S ||| Jouer Series S
Play Series X ||| Jouer Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Voici les adresses GitHub des runners. Cliquez sur un runner pour ouvrir sa page dans le navigateur.
Which runner's saves do you want to bring back? ||| Les sauvegardes de quel runner voulez-vous restaurer ?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Aucune sauvegarde saves.old à restaurer pour l'instant. Elle est créée la première fois que vous cliquez sur Install.
Restore the original saves for {0}? ||| Restaurer les sauvegardes d’origine de {0} ?
The oldest backup is from {0}. ||| La copie de sauvegarde la plus ancienne date du {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Les sauvegardes actuelles seront déplacées vers saves.replaced et y remplaceront toute copie précédente.
Re-Saved: {0}. ||| Restauré : {0}.
Installed {0} into {1}. ||| {0} installé dans {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Lancez d'abord {0} une fois, pour créer son dossier de sauvegardes (data\<TITLE_ID>\saves). Rien n'a été installé là-bas.
Choose a save in the list first. ||| Choisissez d'abord une sauvegarde dans la liste.
Loading saves... ||| Chargement des sauvegardes...
No saves in the list yet. ||| Aucune sauvegarde dans la liste pour l'instant.
Wait until CNF has finished. ||| Attendez que CNF ait terminé.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Définissez d'abord le Game Folder dans les Paramètres. game-dir.txt y sera écrit.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install télécharge larp.zip, l'extrait et écrit game-dir.txt avec votre Game Folder. Play lance series-s.cmd ou series-x.cmd.
Downloads the newest larp.zip. ||| Télécharge le larp.zip le plus récent.
Different build ||| Version différente
Installed build: {0}. Use Install to switch to {1}. ||| Version installée : {0}. Cliquez sur Installer pour passer à {1}.
Install save ||| Installer la sauvegarde
(applied) ||| (appliqué)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Cela supprime victory.exe et tout le dossier {0}, y compris ses paramètres, son cache et ses sauvegardes. Continuer ?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Cela supprime darner.exe et tout le dossier {0}, y compris ses paramètres, son cache, les fichiers NVIDIA et toutes les sauvegardes Darner. Continuer ?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Supprimer ViceX-Darner (vicex.dll et le dossier vicex) de : {0} ? Les autres mods ne sont pas touchés.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Supprimer worldsmith.dll de : {0} ? Les autres mods ne sont pas touchés.
Could not check for updates (offline?). ||| Impossible de vérifier les mises à jour (hors ligne ?).
Could not check the release page: {0} ||| Impossible de consulter la page des versions : {0}
Could not delete everything about ReVIctory: {0} ||| Impossible de tout supprimer de ReVIctory : {0}
Could not delete everything about darner: {0} ||| Impossible de tout supprimer de darner : {0}
Could not delete everything: {0} ||| Impossible de tout supprimer : {0}
Could not delete victory.exe: {0} ||| Impossible de supprimer victory.exe : {0}
Could not install ViceX-Darner: {0} ||| Impossible d'installer ViceX-Darner : {0}
Could not install World Smith Trainer VI: {0} ||| Impossible d'installer World Smith Trainer VI : {0}
Could not load the CNF releases: {0} ||| Impossible de charger les versions de CNF : {0}
Could not load the ReVIctory releases: {0} ||| Impossible de charger les versions de ReVIctory : {0}
Could not load the fix releases: {0} ||| Impossible de charger les versions du fix : {0}
Could not load the other releases from the release page: {0} ||| Impossible de charger les autres versions depuis la page : {0}
Could not load the saves list: {0} ||| Impossible de charger la liste des sauvegardes : {0}
Could not make the saves.old backup: {0} ||| Impossible de créer la sauvegarde saves.old : {0}
Could not open the file: {0} ||| Impossible d'ouvrir le fichier : {0}
Could not read the CNF release page: {0} ||| Impossible de lire la page des versions de CNF : {0}
Could not read the ViceX-Darner release page: {0} ||| Impossible de lire la page des versions de ViceX-Darner : {0}
Could not read the World Smith Trainer VI release page: {0} ||| Impossible de lire la page des versions de World Smith Trainer VI : {0}
Could not read the fix releases: {0} ||| Impossible de lire les versions du fix : {0}
Could not start Foxhound.exe: {0} ||| Impossible de lancer Foxhound.exe : {0}
Could not start darner.exe: {0} ||| Impossible de lancer darner.exe : {0}
Re-Save failed: {0} ||| Échec de Re-Save : {0}
Failed to delete Darner cache: {0} ||| Impossible de supprimer le cache de Darner : {0}
Failed to delete the CNF cache: {0} ||| Impossible de supprimer le cache de CNF : {0}
Changes are written to {0} at once. Some take effect at the next start. ||| Les modifications sont écrites dans {0} immédiatement. Certaines prennent effet au prochain lancement.
Not written: {0} ||| Non écrit : {0}
Install failed (is the game still running?): {0} ||| Échec de l'installation (le jeu tourne-t-il encore ?) : {0}
Delete failed (is the game still running?): {0} ||| Échec de la suppression (le jeu tourne-t-il encore ?) : {0}
Downloading larp.zip... ||| Téléchargement de larp.zip...
Downloading victory.exe... ||| Téléchargement de victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Télécharge le leila.exe le plus récent dans le dossier choisi.
Downloads the newest victory.exe. ||| Télécharge le victory.exe le plus récent.
Deletes the victory.exe in the game folder. ||| Supprime le victory.exe du dossier du jeu.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Supprime victory.exe et le dossier revictory dans %LOCALAPPDATA% (paramètres, cache, sauvegardes).
Install darner.exe first (Install last or Install old). ||| Installez d'abord darner.exe (Install last ou Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last télécharge le victory.exe le plus récent. Install old permet de choisir n'importe quelle version.
No Windows fix was found in the releases. ||| Aucun fix Windows trouvé dans les versions.
No darner.exe is in that folder yet. Click Install to download it there. ||| Il n'y a pas encore de darner.exe dans ce dossier. Cliquez sur Install pour le télécharger ici.
No releases with a larp.zip were found. ||| Aucune version avec larp.zip trouvée.
No releases with a leila.exe were found. ||| Aucune version avec leila.exe trouvée.
No releases with a victory.exe were found. ||| Aucune version avec victory.exe trouvée.
Open Release ||| Ouvrir la version
Open this build's test report on portwatch-vi.xyz ||| Ouvrir le rapport de test de cette version sur portwatch-vi.xyz
Open this project's repository ||| Ouvrir le dépôt du projet
Opens portwatch-vi.xyz in your browser to report a test. ||| Ouvre portwatch-vi.xyz dans le navigateur pour signaler un test.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Choisissez un victory.exe que vous avez placé vous-même. Il est considéré comme téléchargé ; si aucune version ne correspond, sa version s'affiche comme inconnue.
Pick an earlier release of leila.exe. ||| Choisissez une version antérieure de leila.exe.
Pick any ReVIctory release. ||| Choisissez n'importe quelle version de ReVIctory.
Pick any release. ||| Choisissez n'importe quelle version.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Choisissez le dossier où se trouve darner.exe (celui qui contient l'exe du jeu). Rien n'est téléchargé.
Stop the game before deleting ReVIctory. ||| Arrêtez le jeu avant de supprimer ReVIctory.
Stop the game before deleting victory.exe. ||| Arrêtez le jeu avant de supprimer victory.exe.
The file must be victory.exe. ||| Le fichier doit être victory.exe.
Wait until victory.exe has finished. ||| Attendez que victory.exe ait terminé.
Choose the victory.exe you added yourself ||| Choisissez le victory.exe que vous avez ajouté vous-même
Checking victory.exe against all releases... ||| Vérification de victory.exe par rapport à toutes les versions...
Choose a release of leila.exe to download: ||| Choisissez une version de leila.exe à télécharger :
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Choisissez le dossier de leila.exe (Leila configure son dossier de jeu au premier lancement)
Closest effort to playable ||| Le plus proche d'être jouable
CNF Mods Folder ||| Dossier des mods CNF
CNF Save folder ||| Dossier des sauvegardes CNF
Install "{0}" into: ||| Installer « {0} » dans :
Top 10 of The race, from ||| Top 10 de The race, depuis
The options of the game's F10 menu. Each change is written to settings.ini. ||| Les options du menu F10 du jeu. Chaque modification est écrite dans settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 affiche le panneau de performance (fréquence d'images et temps, mémoire) ; F10 le menu des paramètres : l'upscaler (DLSS ou FSR) avec son mode et sa netteté, la génération d'images (par DLSS ou FSR) et Reflex, conservés pour le prochain lancement.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Premier lancement uniquement : CNF compile les shaders — cela peut prendre des dizaines de minutes (environ 30 à 40 min signalées sur une carte de 16 Go) ; les chargements sont lents, ne fermez pas. Si l'écran reste gris/inactif après la compilation, appuyez une fois sur Entrée dans la fenêtre du jeu.
FSR 4 (experimental) ||| FSR 4 (expérimental)
Frame rate ||| Fréquence d'images
Graphical fidelity ||| Qualité graphique
Memory use ||| Utilisation de la mémoire
GPU: N/A ||| GPU: N/D
Game executable (*.exe) ||| Exécutable du jeu (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} calcule à la taille d'entrée puis agrandit jusqu'à la sortie.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} calcule à cette taille puis agrandit en 1080p.
by {0} ||| par {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt n'existe pas encore. Lancez Darner une fois : le jeu le crée.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Impossible de se connecter à git.gtahub.st. Le site est peut-être bloqué sur votre réseau ou temporairement indisponible. Vérifiez votre connexion internet (ou essayez un autre réseau) puis réessayez.
Check manually added CNF ||| Vérifier un CNF ajouté manuellement
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Choisissez un dossier CNF-Larp que vous avez installé vous-même. Les mises à jour, le cache partagé et les sauvegardes utiliseront ce dossier.
Move CNF folder ||| Déplacer le dossier CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Télécharge le worldsmith.dll le plus récent.
Original CNF Mods Folder ||| Dossier de mods Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Les mods pour Original CNF ne fonctionnent pas encore. Ce n'a pas été testé.
Larpcity (Community) Mods Folder ||| Dossier de mods Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Dossier de mods dans le dossier Community CNF-Larp. Le lanceur le crée s'il manque. Le dossier ne peut pas être modifié ici.
Larp-AMD Mods Folder ||| Dossier de mods Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Dossier de mods dans le dossier Larp-AMD. Le lanceur le crée s'il manque. Le dossier ne peut pas être modifié ici.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Installe worldsmith.dll dans les runners de votre choix : Darner, VIctory Based Runners, Vodka, Community CNF-Larp et Larp-AMD. Original CNF n'est pas inclus.
Choose a World Smith Trainer VI version to download: ||| Choisissez une version de World Smith Trainer VI à télécharger :
Install an older World Smith Trainer VI ||| Installer une version antérieure de World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Impossible de lire les versions de World Smith Trainer VI : {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Aucune version de World Smith Trainer VI avec worldsmith.dll n'a été trouvée.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Dossier des sauvegardes de CNF original
Larpcity (Community) save folder ||| Dossier des sauvegardes de CNF-Larp communautaire
Phone photos ||| Photos du téléphone
Export PNG ||| Exporter en PNG
No phone photos found. Choose the game's storage folder. ||| Aucune photo trouvée. Choisissez le dossier storage du jeu.
Cannot read this folder. Choose the game's storage folder. ||| Dossier illisible. Choisissez le dossier storage du jeu.
Cannot read this photo. Try another file or refresh. ||| Photo illisible. Essayez un autre fichier ou actualisez la liste.
Could not export. Choose a new PNG file name. ||| Échec de l’exportation. Choisissez un nouveau nom de fichier PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| Le jeu risque d’ignorer les fichiers du second dossier saves. Sauvegardez les deux dossiers avant toute modification.
Gimzzy save folder ||| Dossier des sauvegardes de Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Pas encore trouvé. Lancez Gimzzy une fois pour créer le dossier data\TITLE_ID\saves, puis cliquez sur Refresh.
Achievements ||| Succès
Only IDs and progress recorded on this PC are available. ||| Seuls les identifiants et la progression enregistrés sur ce PC sont disponibles.
Recorded {0} · Completed {1} ||| Enregistrés {0} · Terminés {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Aucune progression locale pour le moment. LarpCity v1.3.1 et les versions antérieures n’enregistrent pas les succès.
Some records could not be read. Check the data folder and refresh. ||| Certaines données sont illisibles. Vérifiez le dossier de données et actualisez la liste.
Choose data folder ||| Choisir le dossier de données
Larp-AMD save folder ||| Dossier des sauvegardes de Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement dans le dossier CNF-Larp-Community : data\<TITLE_ID>\saves. L'ID du titre diffère selon l'ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement dans le dossier CNF-Larp-AMD : data\<TITLE_ID>\saves. L'ID du titre diffère selon l'ordinateur, le launcher le recherche donc pour vous. Le dossier ne peut pas être modifié ici.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install télécharge la version zip depuis git.gtahub.st/github/iceboerg00--larp-amd, puis lance configure.cmd dans le journal ci-dessous. Play lance series-s.cmd ou series-x.cmd.
Original CNF ||| CNF original
original CNF build ||| build CNF original
Community CNF-Larp ||| CNF-Larp communautaire
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp communautaire pour GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install télécharge la version nvidia-FULL ou amd-FULL depuis github.com/larpcity/larp, puis lance configure.cmd dans le journal ci-dessous. Play lance series-s.cmd ou series-x.cmd.
Broken for now. It will be fixed later. ||| Actuellement cassé. Il sera corrigé plus tard.
Please continue from the log below. ||| Veuillez continuer à partir du journal ci-dessous.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install télécharge larp.zip, l'extrait puis lance configure.cmd dans le journal ci-dessous. Play lance series-s.cmd ou series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Définissez d'abord le Game Folder dans les Paramètres. configure.cmd le demande en première question.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Téléchargez-le manuellement puis configurez-le en choisissant le dossier CNF avec l'icône en forme d'engrenage en haut à droite.
(please extract the file from the zip) ||| (extrayez d'abord le fichier du zip)
Set default folder ||| Définir le dossier par défaut
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Revenir au dossier standard de CNF-Larp dans AppData. Les fichiers ne sont pas déplacés.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Déplacez tout le dossier CNF-Larp ailleurs. Les mises à jour, le cache partagé et les sauvegardes utiliseront le nouvel emplacement.
Choose the CNF-Larp folder ||| Choisissez le dossier CNF-Larp
Choose where to move CNF-Larp ||| Choisissez où déplacer CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Ce dossier ne ressemble pas à CNF-Larp. Choisissez le dossier qui contient bin\larp.exe, series-s.cmd ou series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| Le dossier CNF-Larp va être déplacé. Ce déplacement peut casser des paramètres système qui pointent vers l'ancien dossier, par exemple des raccourcis ou des liens. Continuer avec prudence ?
CNF is not installed here, so there is nothing to move. ||| CNF n'est pas installé ici, il n'y a donc rien à déplacer.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Un dossier CNF-Larp existe déjà dans {0}. Choisissez un autre emplacement.
Could not move CNF-Larp: {0} ||| Impossible de déplacer CNF-Larp : {0}
CNF-Larp was moved to: {0} ||| CNF-Larp a été déplacé vers : {0}
Pick a place outside the CNF-Larp folder. ||| Choisissez un emplacement en dehors du dossier CNF-Larp.
Preparing the move... ||| Préparation du déplacement...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Déplacement de CNF-Larp : {0} % ({1} sur {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement dans le dossier CNF-Larp : data\<TITLE_ID>\saves. L'ID du jeu est différent sur chaque ordinateur, le lanceur le cherche donc pour vous. Le dossier ne peut pas être modifié ici.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Le dossier des mods dans le dossier CNF-Larp. Le lanceur le crée s'il manque. Le dossier ne peut pas être modifié ici.
  by ReTerryDavis |||   par ReTerryDavis
  by TrustNo1-Coder |||   par TrustNo1-Coder
  by readmet3xt-lab |||   par readmet3xt-lab
  by recklessfish |||   par recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Ajouter un dossier local
CNF-Larp was copied to  ||| CNF-Larp a été copié dans 
Change Console ||| Changer de console
Choose the Game Folder and the Game Executable in Settings first. ||| Choisissez d'abord le dossier du jeu et l'exécutable du jeu dans les paramètres.
Cool Start failed:  ||| Échec de Cool Start : 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| Cool Start supprimera tous les runners installés (Victory / XCL), le cache des pipelines et shaders, et réinitialisera les fichiers locaux d'Americas Launcher.\n\nÊtes-vous sûr de vouloir repartir de zéro ?
Could not check the release page:  ||| Impossible de vérifier la page des versions : 
Could not delete darner.exe:  ||| Impossible de supprimer darner.exe : 
Could not delete everything about ReVIctory:  ||| Impossible de tout supprimer concernant ReVIctory : 
Could not delete everything about darner:  ||| Impossible de tout supprimer concernant darner : 
Could not delete everything:  ||| Impossible de tout supprimer : 
Could not delete victory.exe:  ||| Impossible de supprimer victory.exe : 
Could not install World Smith Trainer VI:  ||| Impossible d'installer World Smith Trainer VI : 
Could not load the other releases from the release page:  ||| Impossible de charger les autres versions depuis la page des versions : 
Could not make the saves.old backup:  ||| Impossible de créer la sauvegarde saves.old : 
Could not move CNF-Larp:  ||| Impossible de déplacer CNF-Larp : 
Could not move everything:  ||| Impossible de tout déplacer : 
Could not move the file:  ||| Impossible de déplacer le fichier : 
Could not open browser:  ||| Impossible d'ouvrir le navigateur : 
Could not open the file:  ||| Impossible d'ouvrir le fichier : 
Could not open the folder:  ||| Impossible d'ouvrir le dossier : 
Could not read the World Smith Trainer VI release page:  ||| Impossible de lire la page de version de World Smith Trainer VI : 
Could not read the World Smith Trainer VI releases:  ||| Impossible de lire les versions de World Smith Trainer VI : 
Could not rename the folder to CNF-Larp:  ||| Impossible de renommer le dossier en CNF-Larp : 
Could not start darner.exe:  ||| Impossible de démarrer darner.exe : 
Data is fetched live from  ||| Les données sont récupérées en direct depuis 
Delete everything in the mods folder of  ||| Supprimer tout le contenu du dossier mods de 
Delete worldsmith.dll from:  ||| Supprimer worldsmith.dll de : 
Export a save from this PC into a local zip, or import one back. ||| Exportez une sauvegarde de ce PC dans un zip local, ou réimportez-en une.
Export/Import ▾ ||| Exporter/Importer ▾
Failed to delete Darner cache:  ||| Échec de la suppression du cache de Darner : 
Failed to delete pipeline cache:  ||| Échec de la suppression du cache des pipelines : 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement dans le dossier CNF-Larp : data\&lt;TITLE_ID&gt;\saves. L'identifiant du titre est différent sur chaque ordinateur, donc le launcher le recherche pour vous. Ce dossier ne peut pas être modifié ici.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement dans le dossier CNF-Larp-AMD : data\&lt;TITLE_ID&gt;\saves. L'identifiant du titre est différent sur chaque ordinateur, donc le launcher le recherche pour vous. Ce dossier ne peut pas être modifié ici.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement dans le dossier CNF-Larp-Community : data\&lt;TITLE_ID&gt;\saves. L'identifiant du titre est différent sur chaque ordinateur, donc le launcher le recherche pour vous. Ce dossier ne peut pas être modifié ici.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. L'identifiant du titre est différent sur chaque ordinateur, donc le launcher le recherche pour vous. Ce dossier ne peut pas être modifié ici.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. L'identifiant du titre est différent sur chaque ordinateur, donc le launcher le recherche pour vous. Ce dossier ne peut pas être modifié ici.
Install failed:  ||| Échec de l'installation : 
Launch Options ||| Options de lancement
Move folder ||| Déplacer le dossier
Shared saves ||| Sauvegardes partagées
Share progress across runners and keep each runner’s original saves. ||| Partagez la progression entre les runners tout en conservant les sauvegardes d’origine de chacun.
Sharing with {0} ||| Partage avec {0}
Shared progress is kept. Turn on to resume or change runners. ||| La progression partagée est conservée. Activez le partage pour reprendre ou changer de runners.
Shared save folder ||| Dossier des sauvegardes partagées
View saves ||| Voir les sauvegardes
Choose runners ||| Choisir les runners
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Choisissez au moins deux runners pour le même jeu. Toutes les sauvegardes du runner de départ seront copiées.
Use compatible save versions. The launcher does not merge or convert saves. ||| Utilisez des versions de sauvegardes compatibles. Le lanceur ne fusionne ni ne convertit les sauvegardes.
Start here ||| Commencer ici
Turn on ||| Activer
Resume shared saves ||| Reprendre les sauvegardes partagées
Choose at least two runners. Progress made while sharing was off stays separate. ||| Choisissez au moins deux runners. Les progrès réalisés pendant la désactivation du partage restent séparés.
Resume ||| Reprendre
No readable saves ||| Aucune sauvegarde lisible
Different game title. ||| Jeu différent.
Start two runners for the same game and save in at least one of them. ||| Lancez deux runners pour le même jeu et sauvegardez avec au moins l’un d’eux.
Last saved by {0} ||| Dernière sauvegarde avec {0}
Unknown runner ||| Runner inconnu
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Restaurer les sauvegardes d’origine de chaque runner ? La progression partagée restera dans ce dossier.
Could not read shared saves. Check the folder and refresh. ||| Impossible de lire les sauvegardes partagées. Vérifiez le dossier et actualisez la vue.
Finish the interrupted move or restore before playing. ||| Terminez le déplacement ou la restauration interrompus avant de jouer.
Turn off sharing to finish restoring the original saves. ||| Désactivez le partage pour terminer la restauration des sauvegardes d’origine.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| Windows n’a pas pu changer le dossier de sauvegarde de {0}. Fermez les onglets de l’Explorateur de fichiers et les applications qui utilisent les dossiers de sauvegarde ou leurs sous-dossiers, puis réessayez.
Close the game and wait for save or folder operations to finish first. ||| Fermez le jeu et attendez la fin des opérations sur les sauvegardes ou les dossiers.
The selected runner folder or its shared link changed. ||| Le dossier du runner sélectionné ou son lien de partage a changé.
A saved original already exists. ||| Une copie de l’original existe déjà.
Shared save backups ||| Copies des sauvegardes partagées
Move back to the default folder ||| Replacer dans le dossier par défaut
Move shared saves to this folder? ||| Déplacer les sauvegardes partagées dans ce dossier ?
Private saves and backup history will stay where they are. ||| Les sauvegardes privées et l’historique des copies resteront à leur emplacement actuel.
Restore the shared backup from {0}? ||| Restaurer la copie partagée du {0} ?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| La progression partagée sera remplacée pour tous les lanceurs participants. Une copie de sauvegarde sera d’abord vérifiée. Les sauvegardes privées resteront intactes.
Shared saves and the best independent save each get {0} backup slots. ||| Les sauvegardes partagées et la meilleure sauvegarde indépendante disposent chacune de {0} emplacements.
New ||| Nouveau
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Introuvable pour l'instant. Lancez CNF une fois pour créer son dossier data\\TITLE_ID\\saves, puis appuyez sur Actualiser.
Open this runner's GitHub page in your browser. ||| Ouvrir la page GitHub de ce runner dans votre navigateur.
Please select the required information from the log. ||| Veuillez sélectionner les informations requises dans le journal.
Re-Save brings back the saves from before Install for:  ||| Re-Save restaure les sauvegardes d'avant l'installation pour : 
Re-Save failed:  ||| Échec de Re-Save : 
Setup completed. ||| Installation terminée.
Some files could not be deleted:\n ||| Certains fichiers n'ont pas pu être supprimés :\n
Start  ||| Démarrer 
Streamline folder (bin\\x64) ||| Dossier Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| La version de console sélectionnée ici sera enregistrée, et les lancements suivants démarreront directement cette console. Vous pourrez modifier cette option plus tard dans les paramètres en haut à droite de Quick Play.
The folder must be named \ ||| Le dossier doit s'appeler \
This deletes darner.exe and the whole folder  ||| Cela supprime darner.exe et tout le dossier 
This deletes victory.exe and the whole folder  ||| Cela supprime victory.exe et tout le dossier 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Ce dossier ne ressemble pas à CNF-Larp. Choisissez le dossier qui contient bin\\larp.exe, series-s.cmd ou series-x.cmd.
Top 10 of The race, from  ||| Top 10 de la course, depuis 
Wait until the CNF runner has finished, then delete it. ||| Attendez que le runner CNF ait terminé, puis supprimez-le.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Votre sauvegarde actuelle a été conservée dans un dossier de secours nommé saves.old, à côté du dossier saves, pour : 
Your own extra arguments and environment variables for each runner. ||| Vos propres arguments supplémentaires et variables d'environnement pour chaque runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| darner.exe doit être téléchargé dans le dossier où se trouvent vos fichiers de jeu et l'exe du jeu 
Adding OptiScaler will be available from the mod list. ||| L'ajout d'OptiScaler sera disponible depuis la liste des mods.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Installation plus simple : un guide de démarrage sera ajouté pour aider les nouveaux utilisateurs à prendre en main l'outil plus vite.
•  Larp-AMD in CNF ||| •  Larp-AMD dans CNF
•  Larpcity in CNF ||| •  Larpcity dans CNF
•  Original CNF in CNF ||| •  CNF original dans CNF
Quick Play will be more useful and better looking. ||| Quick Play sera plus utile et plus soigné.
The Mods section will be improved and its mod list expanded. ||| La section Mods sera améliorée et sa liste de mods élargie.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Les runners Vodka, Larp-dilih et Gimzzy seront ajoutés.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Vous voulez une nouvelle langue dans le launcher ? Envoyez votre demande via le lien Questions et demandes en bas à gauche.
Add Custom Runner ||| Ajouter un Custom Runner
Add to favourites ||| Ajouter aux favoris
Remove from favourites ||| Retirer des favoris
Remove this custom runner? ||| Retirer ce Custom Runner ?
Open page ||| Ouvrir la page
Installed ||| Installé
Has its own page: Launch > {0} ||| A sa propre page : Lancer > {0}
Settings on its own page ||| Réglages sur sa propre page
Open its page: settings, updates and the log. ||| Ouvre sa page : paramètres, mises à jour et journal.
Game Settings ||| Paramètres du jeu
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| La version de console sélectionnée ici sera enregistrée, et les lancements suivants démarreront directement cette console. Vous pourrez modifier cette option plus tard dans les paramètres en haut à droite de Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Ouvre la page GitHub de Vodka dans le navigateur.
Select Version ||| Choisir une version
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Choisissez n'importe quelle version GitHub, préversions comprises. Son commit est téléchargé et compilé.
Checks whether a newer release or commit is available. ||| Vérifie si une version ou un commit plus récent est disponible.
New source is downloaded. Build it to get vodka.exe. ||| Un nouveau code source a été téléchargé. Compilez-le pour obtenir vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Premier lancement uniquement : Vodka compile les shaders — cela peut prendre des dizaines de minutes (environ 30–40 min signalées sur une carte de 16 Go) ; les chargements sont lents, ne le fermez pas. Si l'écran reste gris ou figé après la compilation, appuyez une fois sur Entrée dans la fenêtre du jeu.
Larpcity in Larp Based ||| Larpcity dans Larp Based
Original CNF in Larp Based ||| CNF d'origine dans Larp Based
Larp-AMD in Larp Based ||| Larp-AMD dans Larp Based
Built from source (Stable or Select Version) ||| Compilé depuis le code (stable ou version choisie)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF basé sur Larp
Vodka Mods Folder ||| Dossier des mods de Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| Le dossier des mods dans le dossier de Vodka (%LOCALAPPDATA%\larp\mods par défaut). Vodka charge chaque .dll et .asi qu'il contient au prochain démarrage. Il charge aussi les mods du dossier mods à côté de vodka.exe, qui n'est pas affiché ici. Le dossier ne peut pas être changé ici.
Gimzzy Mods Folder ||| Dossier des mods de Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| Le dossier des mods dans le dossier de Gimzzy. Le lanceur ne le crée pas. Le dossier ne peut pas être changé ici.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| Gimzzy ne charge pas encore de mods. Les fichiers de ce dossier n'ont aucun effet.
Pipeline / shared cache for Vodka ||| Cache de pipeline / partagé pour Vodka
Interface size ||| Taille de l'interface
# Play time
Play time ||| Temps de jeu
No play time yet. It is counted from Play until the game closes. ||| Pas encore de temps de jeu. Il est compté de Jouer jusqu'à la fermeture du jeu.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| moins d'une minute
Played: {0} ||| Joué : {0}
In all: {0} ||| Au total : {0}
Running now ||| En cours
Last played {0} ||| Dernière partie {0}
Played {0} this time, {1} in all. ||| Joué {0} cette fois, {1} au total.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| Quick Play n'est pas encore configuré. Configurez-le d'abord sur l'Accueil.
{0} is not installed. Install it on the Larp Based page first. ||| {0} n'est pas installé. Installez-le d'abord sur la page Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} n'est pas installé. Installez-le d'abord dans le lanceur.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Aucun runner ne s'appelle '{0}'. Utilisez cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay ou l'identifiant d'un runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Rejoignez notre Discord pour obtenir de l'aide
# Portwatch Mods
Browse Portwatch mods ||| Parcourir les mods Portwatch
Portwatch Mods ||| Mods Portwatch
Search mods or creators ||| Rechercher un mod ou un auteur
All categories ||| Toutes les catégories
Most liked ||| Les plus aimés
Newest ||| Les plus récents
Mod menus ||| Menus de mods
Script hooks ||| Hooks de scripts
Graphics ||| Graphismes
Fun ||| Divertissement
Multiplayer ||| Multijoueur
Launchers ||| Lanceurs
Other ||| Autres
Choose a runner ||| Choisir un runner
No eligible runners ||| Aucun runner adapté
Only reported working ||| Uniquement les mods signalés comme fonctionnels
Creator’s page ↗ ||| Page de l’auteur ↗
Compatibility ||| Compatibilité
Positive reports / total reports ||| Avis positifs / total des avis
No compatibility reports yet. ||| Aucun avis sur la compatibilité pour le moment.
Reported working ||| Fonctionne selon les avis
No reports for this runner. Check compatibility with the creator. ||| Aucun avis pour ce runner. Vérifiez la compatibilité auprès de l’auteur.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilité incertaine. Consultez les instructions de l’auteur.
Choose a runner in the built-in installer. ||| Choisissez un runner dans le programme d’installation intégré.
Follow the creator’s setup instructions for this project. ||| Suivez les instructions de l’auteur pour ce projet.
Install a supported runner, then refresh. ||| Installez un runner pris en charge, puis actualisez la liste.
Choose a runner to review the install. ||| Choisissez un runner pour vérifier l’installation.
Open installer ||| Ouvrir l’installateur
Review install ||| Vérifier l’installation
View project ||| Voir le projet
Review installation ||| Vérifier l’installation
Only install mods from creators you trust. Mods can run code when you start the runner. ||| N’installez que des mods d’auteurs de confiance. Les mods peuvent exécuter du code au démarrage du runner.
Files to add ||| Fichiers à ajouter
Existing files will not be replaced. ||| Les fichiers existants seront conservés.
VIctory runners share their mods folder. ||| Les runners VIctory partagent leur dossier de mods.
No matching mods. Try a different search or filter. ||| Aucun mod trouvé. Modifiez la recherche ou le filtre.
See the creator’s page for details. ||| Consultez la page de l’auteur pour en savoir plus.
Loading Portwatch mods… ||| Chargement des mods Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Avis en direct indisponibles. Affichage du catalogue publié par Portwatch.
Could not load the Portwatch catalog. ||| Impossible de charger le catalogue Portwatch.
Checking the latest release… ||| Vérification de la dernière version…
Choose the release file for your runner. ||| Choisissez le fichier adapté à votre runner.
Downloading and checking files… ||| Téléchargement et vérification des fichiers…
Installing… ||| Installation…
Cancelled. ||| Annulé.
The request timed out. Try again. ||| Délai dépassé. Réessayez.
No published release was found. Open the creator’s page. ||| Aucune version publiée. Ouvrez la page de l’auteur.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Aucun fichier compatible avec une empreinte SHA-256. Ouvrez la page de l’auteur.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Ce paquet nécessite une configuration particulière. Consultez le guide d’installation de l’auteur.
The runner changed or is busy. Check the selection and try again. ||| Le runner a changé ou est occupé. Vérifiez votre choix et réessayez.
This file already exists. No existing files will be replaced. ||| Ce fichier existe déjà. Aucun fichier existant ne sera remplacé.
Install VISE with the required plugins in this runner first. ||| Installez d’abord VISE et les extensions requises dans ce runner.
This package needs ViceHook in the runner’s mods folder. ||| Ce paquet nécessite ViceHook dans le dossier de mods du runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Ce fichier ASI nécessite un seul chargeur identifiable. Consultez les instructions de l’auteur pour VISE ou ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| L’empreinte SHA-256 diffère de celle de GitHub. Aucun fichier n’a été installé.
GitHub is limiting requests. Try again later or open the creator’s page. ||| GitHub limite les requêtes. Réessayez plus tard ou consultez la page de l’auteur.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Ce runner n’a pas de dossier réservé aux mods. Vérifiez ses paramètres ou consultez les instructions de l’auteur.
Wait for the current operation or game to finish. ||| Attendez la fin de l’opération en cours ou du jeu.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Ajoute un raccourci vers Steam qui ouvre le lanceur. Steam doit être fermé pendant l'ajout.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Ajoute votre propre station à la roue radio : musique locale, YouTube, Plex ou Spotify. Installer lance l'installateur de l'auteur pour chaque runner choisi (VISE est aussi installé s'il manque). Supprimer conserve votre musique et vos paramètres. VISE est aussi supprimé si aucun autre mod ne l'utilise.
Allow Co-Op ||| Autoriser le Co-Op
Before you start the game, press Runtime and download the required files. ||| Avant de lancer le jeu, appuyez sur Runtime et téléchargez les fichiers requis.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| Direct3D Agility SDK est manquant. Téléchargez-le dans Runtime pour activer Jouer.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Téléchargez une version prête à l'emploi depuis les releases GitHub du dépôt. Rien n'est compilé.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Téléchargez les fichiers d'exécution (DLSS, Streamline, FSR, ...) à côté de vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Téléchargez les fichiers d'exécution utilisés par MiniXS, dans son dossier.
Downloads the newest release and runs its installer. ||| Télécharge la version la plus récente et lance son installateur.
Downloads the newest stable MiniXS.exe. ||| Télécharge le dernier MiniXS.exe stable.
Drop a runner folder to use it ||| Déposez un dossier de runner pour l'utiliser
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Pour Darner, activez les mods lorsque cela est demandé pendant l'installation. Vous pouvez aussi modifier Charger les mods dans Paramètres du jeu → Autres paramètres → Outils. Redémarrez le jeu, puis appuyez sur F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Trouvé automatiquement : %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. L'ID du titre est différent sur chaque ordinateur, le lanceur le recherche pour vous. Le dossier ne peut pas être modifié ici.
Game settings: to change the game's settings, press F10 in the game. ||| Paramètres du jeu : pour modifier les paramètres du jeu, appuyez sur F10 en jeu.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod de gameplay pour VIctory, darner et les runners larp. L'installation demande pour quel runner il est destiné.
Install Stable ||| Installer Stable
Install latest release ||| Installer la dernière version
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Commandes clavier et souris pour Vodka, via l'installateur propre à la version. Installer télécharge la version la plus récente et la vérifie.
More runners will be added in the future. ||| D'autres runners seront ajoutés à l'avenir.
Music folder ||| Dossier de musique
New Mods ||| Nouveaux mods
Nothing is copied, moved or downloaded. ||| Rien n'est copié, déplacé ni téléchargé.
Open the LarpCity error guide ||| Ouvrir le guide d'erreurs LarpCity
Pick any release, pre-releases included. ||| Choisissez n'importe quelle version, y compris les préversions.
Remove truekeys from Vodka ||| Supprimer truekeys de Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| Steam affiche ce nom pour le raccourci Americas Launcher. Cliquez de nouveau sur Ajouter votre runner à Steam après l'avoir modifié.
The commit of the latest GitHub release (recommended). ||| Le commit de la dernière version GitHub (recommandé).
The newest release with a Windows zip or exe. ||| La version la plus récente avec un zip ou un exe Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notifications de déblocage, liste de progression et liste de contrôle 100 %. Installe Achievements.dll dans les runners choisis : Vodka, Community CNF-Larp, Larp-AMD et MiniXS. Appuyez sur F11 en jeu pour voir la liste.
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
Changes are saved at once. The game reads most of them while it runs. ||| Les modifications sont enregistrées immédiatement. Le jeu lit la plupart d'entre elles pendant son exécution.
Choose a SumoNoir Achievements version to download: ||| Choisissez une version de SumoNoir Achievements à télécharger :
Choose a Vise Mod + Custom Radio version to download: ||| Choisissez une version de Vise Mod + Custom Radio à télécharger :
Choose the folder that has {0} ||| Choisissez le dossier qui contient {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Choisissez le dossier parent du dossier de données, de cache ou de mods de Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Fermez Steam d'abord, puis réessayez. Steam réécrit son fichier de raccourci pendant son exécution, la modification serait perdue.
Close the game first, then install or remove truekeys. ||| Fermez le jeu d'abord, puis installez ou supprimez truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Fermez le jeu d'abord. Une sauvegarde ne peut pas être restaurée pendant qu'un jeu est en cours.
Continue? ||| Continuer ?
Contributions ||| Contributions
Cool Start ||| Démarrage à froid
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Démarrage à froid terminé. Vos exports de sauvegarde, données, mods et dossiers personnalisés ont été conservés.
Could not download Kerosene:  ||| Impossible de télécharger Kerosene : 
Could not download Menyoo DX12:  ||| Impossible de télécharger Menyoo DX12 : 
Could not download Vise Mod + Custom Radio:  ||| Impossible de télécharger Vise Mod + Custom Radio : 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Impossible d'obtenir l'installateur de Vise Mod + Custom Radio pour le supprimer : 
Could not install SumoNoir Achievements:  ||| Impossible d'installer SumoNoir Achievements : 
Could not move the MiniXS folder:  ||| Impossible de déplacer le dossier MiniXS : 
Could not move the Vodka folder:  ||| Impossible de déplacer le dossier Vodka : 
Could not open the music folder:  ||| Impossible d'ouvrir le dossier de musique : 
Could not open truekeys.ini:  ||| Impossible d'ouvrir truekeys.ini : 
Could not read the SumoNoir Achievements release page:  ||| Impossible de lire la page des versions de SumoNoir Achievements : 
Could not read the SumoNoir Achievements releases:  ||| Impossible de lire les versions de SumoNoir Achievements : 
Could not read the Vise Mod + Custom Radio release page:  ||| Impossible de lire la page des versions de Vise Mod + Custom Radio : 
Could not read the Vise Mod + Custom Radio releases:  ||| Impossible de lire les versions de Vise Mod + Custom Radio : 
Could not start the Kerosene script:  ||| Impossible de lancer le script Kerosene : 
Could not start the Menyoo installer:  ||| Impossible de lancer l'installateur de Menyoo : 
Could not start the Vise Mod + Custom Radio installer:  ||| Impossible de lancer l'installateur de Vise Mod + Custom Radio : 
Delete Achievements.dll from:  ||| Supprimer Achievements.dll de : 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Téléchargez les fichiers d'exécution utilisés par Vodka. « Tout télécharger » place chaque fichier à côté de vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Activer les mods pour Darner ? Darner chargera toutes les DLL de son dossier mods au prochain démarrage.
Install Achievements.dll into: ||| Installer Achievements.dll dans :
Install an older SumoNoir Achievements ||| Installer une version plus ancienne de SumoNoir Achievements
Install an older Vise Mod + Custom Radio ||| Installer une version plus ancienne de Vise Mod + Custom Radio
Install into the plugins folder of: ||| Installer dans le dossier plugins de :
Installs on this PC ||| Installé sur ce PC
Kerosene is not installed for any runner. ||| Kerosene n'est installé pour aucun runner.
Larp build (not recognised) ||| Build larp (non reconnu)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Déplacer le dossier Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Aucune version de SumoNoir Achievements contenant un Achievements.dll n'a été trouvée.
No Vise Mod + Custom Radio release with  ||| Aucune version de Vise Mod + Custom Radio avec 
No default builds or caches to remove. Custom folders are kept. ||| Aucune build ou cache par défaut à supprimer. Les dossiers personnalisés sont conservés.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Aucun runner larp ou Vodka avec son exe de jeu n'a été trouvé. Définissez d'abord le dossier du runner (sous son bouton Jouer).
No releases with a Windows zip or exe were found. ||| Aucune version avec un zip ou un exe Windows n'a été trouvée.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Aucun runner n'a encore de dossier de sauvegardes. Lancez un runner une fois pour créer son dossier de sauvegardes (data\TITLE_ID\saves).
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Aucun runner trouvé dans ce dossier. Déposez le dossier qui contient le .exe du runner.
No runner with its game exe was found. Install the runner first, then try again. ||| Aucun runner avec son exe de jeu n'a été trouvé. Installez d'abord le runner, puis réessayez.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Aucun runner avec son exe de jeu n'a été trouvé. Définissez d'abord le dossier du runner (sous son bouton Jouer).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Aucune sauvegarde trouvée dans ce dossier. Choisissez un dossier de sauvegardes, le dossier data qui contient TITLE_ID\saves, ou le dossier du runner qui contient data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Rien trouvé. Faites plutôt glisser le dossier du runner sur le lanceur.
Pick a place outside the Vodka folder. ||| Choisissez un emplacement en dehors du dossier Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| Le mode portable nécessite un dossier accessible en écriture. Déplacez le lanceur dans un dossier où vous pouvez écrire.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Supprimer truekeys du dossier du jeu ? Son truekeys.ini (vos raccourcis clavier) est aussi supprimé. Copiez d'abord ce fichier si vous voulez le conserver.
Restore this save into  ||| Restaurer cette sauvegarde dans 
Search finished. ||| Recherche terminée.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Définissez d'abord le jeu (son dossier et game.exe). truekeys est placé dans le dossier du jeu.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Plusieurs runners utilisent ce dossier. Vérifiez le dossier affiché sous le bouton Jouer de chaque runner avant de le supprimer.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Une erreur s'est produite. Le lanceur reste ouvert ; redémarrez-le si son comportement est anormal. Les détails figurent aussi dans crash.log.
That folder is gone. ||| Ce dossier n'existe plus.
The Vodka folder was moved to:  ||| Le dossier Vodka a été déplacé vers : 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| La sauvegarde actuelle est d'abord sauvegardée, puis remplacée. Le dossier remplacé est aussi conservé sous saves.replaced jusqu'à la prochaine restauration ou installation.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| Le jeu n'a pas encore créé son fichier de paramètres. Lancez le jeu une fois (Lancer le jeu), puis rouvrez Paramètres du jeu.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| Le jeu se trouve dans plusieurs dossiers. Choisissez celui à lancer ; vous pouvez le modifier dans Paramètres.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| Le jeu est introuvable. Choisissez vous-même le dossier du jeu et l'exécutable du jeu.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| Le lanceur ne connaît pas cette build. Choisissez la page qui doit l'exécuter. Installer ou Mettre à jour sur cette page remplacerait ses fichiers, et le lanceur demandera confirmation avant.
The minixs folder in that location is not empty. Pick another folder. ||| Le dossier minixs à cet emplacement n'est pas vide. Choisissez un autre dossier.
The save folder is gone. Start Vodka once, then press Refresh. ||| Le dossier de sauvegardes n'existe plus. Lancez Vodka une fois, puis appuyez sur Actualiser.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| Le dossier de sauvegardes n'existe plus. Lancez un runner basé sur Victory une fois, puis appuyez sur Actualiser.
The save folder is gone. Start the runner once, then press Refresh. ||| Le dossier de sauvegardes n'existe plus. Lancez le runner une fois, puis appuyez sur Actualiser.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| La configuration n'est pas terminée : configure ne s'est pas achevé. Consultez le journal, puis choisissez à nouveau cette version de CNF dans Lancement rapide pour relancer configure.
This backup is locked. ||| Cette sauvegarde est verrouillée.
This replaces the runner files in a folder you chose yourself: ||| Ceci remplace les fichiers du runner dans un dossier que vous avez choisi :
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Ceci lance le programme ci-dessous avec nvprofile. Cela modifie le profil du pilote NVIDIA pour vodka.exe et toutes les autres applications qui le partagent. Ce réglage reste après la désinstallation de Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Cette version de truekeys ne contient pas de liste SHA-256, son téléchargement ne peut donc pas être vérifié. L'installer quand même ?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Ce victory.exe n'indique pas quel runner il est. Choisissez le runner qui doit l'utiliser.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Pour ajouter un dossier CNF que vous avez téléchargé vous-même, cliquez sur Choisir un dossier sous le bouton Jouer, ou déposez le dossier sur le lanceur.
Use this folder for {0}? ||| Utiliser ce dossier pour {0} ?
VISE was not removed, because its installer could not be downloaded:  ||| VISE n'a pas été supprimé, car son installateur n'a pas pu être téléchargé : 
VIctory build (not recognised) ||| Build VIctory (non reconnu)
Vodka now uses  ||| Vodka utilise désormais 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Attendez la fin de l'opération ou du jeu en cours avant de modifier un Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Attendez la fin de l'opération ou du jeu en cours avant de modifier le dossier.
Wait for the current operation or game to finish before deleting files. ||| Attendez la fin de l'opération ou du jeu en cours avant de supprimer des fichiers.
Wait for the current operation or game to finish before resetting storage. ||| Attendez la fin de l'opération ou du jeu en cours avant de réinitialiser le stockage.
Which CNF version should Quick Play use? ||| Quelle version de CNF Lancement rapide doit-il utiliser ?
Which copy of the game? ||| Quelle copie du jeu ?
Which runner is Kerosene for? ||| Pour quel runner est Kerosene ?
Which runner is Menyoo for? ||| Pour quel runner est Menyoo ?
Which runner is this? ||| De quel runner s'agit-il ?
You can change it in Settings. ||| Vous pouvez le modifier dans Paramètres.
You have ||| Vous avez
Your game was found and selected: ||| Votre jeu a été trouvé et sélectionné :
is ready to install ||| est prêt à installer
truekeys is not installed in the game folder yet. ||| truekeys n'est pas encore installé dans le dossier du jeu.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} n'est pas dans ce dossier. Choisissez le dossier qui contient son .exe.
Latest release: {0} ||| Dernière version : {0}
Installed {0} to {1}. ||| {0} installé dans {1}.
Removed from {0}. ||| Retiré de {0}.
Keeps your best save in {0} backup slots. ||| Garde votre meilleure sauvegarde dans {0} emplacements.
No {0} in {1}. ||| Pas de {0} dans {1}.
Delete SixM from {0}? ||| Supprimer SixM de {0} ?
Delete VarIable Weather Everywhere from {0}? Its VarIableWeather.ini settings are deleted too. ||| Supprimer VarIable Weather Everywhere de {0} ? Ses réglages VarIableWeather.ini sont supprimés aussi.
New Setup: {0} ||| Nouvelle configuration : {0}
Runner: {0}. Check Update, then Play Series S or Series X. ||| Runner : {0}. Vérifier les mises à jour, puis Jouer en Series S ou Series X.
Install latest release ({0}) ||| Installer la dernière version ({0})
Reinstall latest release ({0}) ||| Réinstaller la dernière version ({0})
Release {0} is installed, but Launch Game starts the build from source. Install a release to use it again. ||| La version {0} est installée, mais Lancer le jeu démarre la compilation locale. Installez une version pour l'utiliser de nouveau.
Choose a {0} release to download: ||| Choisissez une version de {0} à télécharger :
{n0} of {n1} ||| {n0} sur {n1}
{n0} of {n1} components ||| {n0} composants sur {n1}
Select your language ||| Choisissez votre langue
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Bienvenue dans Americas Launcher. Ce lanceur configure, met à jour, compile et lance automatiquement les couches de compatibilité Xbox Series X|S (GDK). Ce projet est destiné uniquement aux jeux que vous possédez légalement, décompressés sur votre propre PC. Americas Launcher n'inclut, ne télécharge ni ne distribue aucun jeu, clé ou fichier SDK de console.
Lets Start: ||| Commençons :
Select Game folder and exe: ||| Choisissez le dossier et l'exe du jeu :
We recommend selecting the game folder and exe. ||| Nous vous recommandons de choisir le dossier et l'exe du jeu.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| L'exe du jeu doit se trouver directement dans le dossier du jeu. Sinon, déplacez d'abord l'exe du jeu dans le dossier du jeu.
Let's begin ||| Commençons
Welcome to ||| Bienvenue sur
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Appuyez sur Jouer pour lancer le jeu avec votre runner. Si vous avez passé le runner, appuyez d'abord ici sur Démarrer la configuration.
Install, update and start the other runners. ||| Installez, mettez à jour et lancez les autres runners.
Add mods to your runners and open their mod folders. ||| Ajoutez des mods à vos runners et ouvrez leurs dossiers de mods.
Change the game folder, the exe, the language and more. ||| Changez le dossier du jeu, l'exe, la langue et plus encore.
You can choose them on the first page of this setup. ||| Vous pouvez les choisir sur la première page de cette configuration.
Set folder and exe ||| Dossier et exe
How to use ||| Mode d'emploi
empty ||| vide
Back ||| Retour
Skip ||| Passer
Finish ||| Terminer
Welcome ||| Bienvenue
to ||| dans
Setup your Runner ||| Configurez votre runner
Xbox console ||| Console Xbox
Resolution ||| Résolution
Installing ||| Installation en cours
Install Done ||| Installation terminée
Building ||| Compilation en cours
Build Done ||| Compilation terminée
The install did not finish. Check the log. ||| L'installation ne s'est pas terminée. Consultez le journal.
The build did not finish. Check the log. ||| La compilation ne s'est pas terminée. Consultez le journal.
Building can take 5 to 10 minutes. Please wait. ||| La compilation peut prendre 5 à 10 minutes. Veuillez patienter.
MiniXS installs its latest stable release. Nothing needs to be built. ||| MiniXS installe la dernière version stable. Rien à compiler.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Cliquez sur un des runners ci-dessous pour configurer votre runner, ou sur Autres runners pour installer d'autres runners.
Other runners ||| Autres runners
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Certains fichiers du code source de ce runner ont été modifiés sur ce PC, et la mise à jour les modifie aussi :
Replace them with the new version? A copy of your files is saved first. ||| Les remplacer par la nouvelle version ? Une copie de vos fichiers est d'abord enregistrée.
Uninstall ||| Désinstaller
Uninstall this recomp from your device. ||| Désinstaller ce recomp de votre appareil.
Uninstall Darner from your device. ||| Désinstaller Darner de votre appareil.
Uninstall this CNF runner from your device. ||| Désinstaller ce runner CNF de votre appareil.
Delete FoxHound's installed files? ||| Supprimer les fichiers installés de FoxHound ?
The launcher did not download this copy, so it does not delete it. ||| Le lanceur n'a pas téléchargé cette copie, il ne la supprime donc pas.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Une météo plus variée
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Quand ce mod tourne, l'option Weather fix propre à Vodka est désactivée.
Weather Settings ||| Paramètres météo
Opens VarIableWeather.ini in the mods folder. ||| Ouvre VarIableWeather.ini dans le dossier des mods.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| La météo vient par périodes : d'abord la météo du jeu, puis une météo instable faite de nuages, pluie, tonnerre et orages. L'installation demande pour quel runner elle est. Paramètres météo modifie VarIableWeather.ini (durée des périodes, variance, ouragans).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Appuyez sur F8 dans le jeu pour ouvrir le menu SixM. Choisissez un serveur pour jouer ensemble.
Host server ||| Héberger un serveur
Opens the hosting guide. ||| Ouvre le guide d'hébergement.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Multijoueur pour Larp : se voir, conduire, combattre et discuter ensemble. L'installation demande pour quel runner elle est. Héberger un serveur explique comment en lancer un.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Thème
Dark ||| Sombre
Light ||| Clair
System ||| Système
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Désactivé par défaut. Activez-le pour partager un seul dossier de sauvegardes entre les runners du même jeu. Chaque runner garde ses propres réglages.
""";
}
