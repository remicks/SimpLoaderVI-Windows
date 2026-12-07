// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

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
Save ||| Enregistrer
Mods ||| Mods
Port Status ||| État du port
Runners ||| Runners
Settings ||| Paramètres
Language ||| Langue
A new launcher update is available ||| Une nouvelle mise à jour du launcher est disponible
Questions & Requests? ||| Questions et suggestions ?
Click here ||| Cliquez ici
# ---- launch page
Rename this runner ||| Renommer ce runner
Launch options for this runner ||| Options de lancement de ce runner
Runner Status ||| État du runner
Please select a runner ||| Sélectionnez un runner
Runner Settings ||| Paramètres du runner
GPU: Off ||| GPU : désact.
Console: N/A ||| Console : n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Choisissez votre carte graphique (AMD, Nvidia ou désactivée). Si elle est désactivée, les réglages recommandés sont désactivés.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Cliquez pour passer entre Xbox Series X, Xbox Series S et NON pour ce runner.
↻  Update Source ||| ↻  Mettre à jour le code
Download or update the runner's source with git. Nothing is built or run. ||| Télécharge ou met à jour le code source du runner avec git. Rien n'est compilé ni lancé.
Install / Update ||| Installer / Mettre à jour
⚙  Build ||| ⚙  Compiler
Build the source that is already downloaded. The source is not updated. ||| Compile le code déjà téléchargé. Le code n'est pas mis à jour.
▶  Launch Game ||| ▶  Lancer le jeu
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
Enter the GitHub URL of this Custom Runner first. ||| Saisissez d'abord l'URL GitHub de ce Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Supprimer la configuration du jeu rapide ? Les runners installés et leurs réglages sont conservés.
Start a new setup? It replaces the current one. ||| Démarrer une nouvelle configuration ? Elle remplacera la configuration actuelle.
# ---- nvidia page
  by TrustNo1-Coder |||   par TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Anciennement Nvidia - VIctory : renommé Darner, mais il fonctionne de la même façon. Idéal avec Nvidia. Installer télécharge le darner.exe le plus récent depuis les versions de Darner sur git.gtahub.st ; Jouer avec Framegen le lance et affiche son journal ci-dessous.
1. Get the runner ||| 1. Obtenir le runner
Install ▾ ||| Installer ▾
Install last ||| Installer la dernière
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
Checks whether the runner has a newer release. ||| Vérifie si le runner a une version plus récente.
2. Play ||| 2. Jouer
Play with Framegen ||| Jouer avec Framegen
Starts the downloaded darner.exe. ||| Lance le darner.exe téléchargé.
Stop ||| Arrêter
3. DLSS settings ||| 3. Réglages DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Les mêmes réglages que le menu F1 du jeu, enregistrés dans darner-settings.txt (seuls ceux-ci sont modifiés ; le reste du fichier reste tel quel). Ils s'appliquent au prochain démarrage.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Pour modifier ces réglages, installez le runner Darner et lancez le jeu une fois. Le fichier de réglages est créé automatiquement au lancement.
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
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Trouvé automatiquement : %LOCALAPPDATA%\\darner\\data\\<TITLE_ID>\\saves. L'ID du titre est différent sur chaque ordinateur, le launcher le recherche donc pour vous. S'il y en a plusieurs, vous pouvez choisir le titre à utiliser.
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
Current version ||| Version actuelle
Current version: v{0} ||| Version actuelle : v{0}
Update Now ||| Mettre à jour maintenant
Game Folder ||| Dossier du jeu
Select Game Folder ||| Choisir le dossier du jeu
Game Executable ||| Exécutable du jeu
Select Game Exe ||| Choisir l'exe du jeu
Custom Runners ||| Runners personnalisés
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trois emplacements pour vos propres runners. Saisissez l'URL du dépôt GitHub sans « .git » à la fin. Exemple : https://github.com/Marvisak/VIctory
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
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners installés, cache des pipelines / shaders et dossiers personnalisés. Cool Start réinitialise tout.
Cool Start (Reset) ||| Cool Start (réinitialiser)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Supprime tous les runners, le cache et les fichiers locaux d'Americas Launcher pour repartir de zéro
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
Select the game exe (Game.exe) ||| Sélectionnez l'exe du jeu (Game.exe)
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
Restore previous version ||| Restaurer la version précédente
Puts back the version you had before the last update and restarts. ||| Remet la version que vous aviez avant la dernière mise à jour et redémarre.
Restore v{0} ||| Restaurer v{0}
Updated from v{0} to v{1}. ||| Mis à jour de v{0} vers v{1}.
Updated to v{0}. ||| Mis à jour vers v{0}.
Put SimpLoaderVI v{0} back and restart? ||| Remettre SimpLoaderVI v{0} et redémarrer ?
Restore failed: {0} ||| Échec de la restauration : {0}
Install SimpLoaderVI {0} now? ||| Installer SimpLoaderVI {0} maintenant ?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI télécharge et vérifie l'installateur, se ferme, l'installe en silence et se rouvre.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI télécharge et vérifie la mise à jour, remplace ses fichiers de programme et redémarre. La version actuelle est conservée pour pouvoir la restaurer.
Your settings, loaders, saves and mods are not changed. ||| Vos paramètres, loaders, sauvegardes et mods ne sont pas modifiés.
Update SimpLoaderVI ||| Mettre à jour SimpLoaderVI
Updating SimpLoaderVI ||| La mise à jour de SimpLoaderVI
Restoring the previous version ||| La restauration de la version précédente
Updating to {0}... SimpLoaderVI restarts by itself. ||| Mise à jour vers {0}... SimpLoaderVI redémarre tout seul.
it took too long. Nothing was installed. ||| cela a pris trop de temps. Rien n'a été installé.
GitHub did not answer in time. ||| GitHub n'a pas répondu à temps.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Mise à jour disponible : {0} (actuelle : v{1}). Son téléchargement n'est pas encore prêt.
Checking the release checksums... ||| Vérification des sommes de contrôle de la version...
Unpacking the update... ||| Décompression de la mise à jour...
Starting the installer... ||| Démarrage de l'installateur...
GitHub is limiting update checks right now. Try again later. ||| GitHub limite les vérifications de mise à jour pour le moment. Réessayez plus tard.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Cette copie de SimpLoaderVI ne peut pas se mettre à jour seule. Téléchargez la nouvelle version depuis la page de la version.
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
FSR 3 (older cards) ||| FSR 3 (cartes anciennes)
Full (default) ||| Complète (par défaut)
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
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Fonctionne en autonome. Installer télécharge le zip de FoxHound et le décompresse ; Ouvrir FoxHound lance Foxhound.exe, qui a sa propre fenêtre de réglages (appuyez sur F1 dans le jeu pour ses réglages).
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
Install failed: ||| Échec de l'installation :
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
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Trouvé automatiquement : %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Le title ID est différent sur chaque ordinateur, le launcher le recherche donc pour vous. S'il y en a plusieurs, vous pouvez choisir le titre à utiliser.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Le launcher le crée s'il manque. Le dossier ne peut pas être modifié ici.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Afficher ou masquer la navigation (Ctrl+B)
Cancel download ||| Annuler le téléchargement
Stop the download that is running ||| Arrête le téléchargement en cours
Activity ||| Activité
Toggle activity panel (Ctrl+J) ||| Afficher ou masquer le panneau d'activité (Ctrl+J)
Hide activity ||| Masquer l'activité
Close activity ||| Fermer l'activité
Local loaders and runners ||| Loaders locaux et runners
Local Loaders ||| Loaders locaux
Saves ||| Sauvegardes
Sources ||| Sources
A launcher update is available ||| Une mise à jour du launcher est disponible
Based on Americas Launcher ||| Basé sur Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Ajoutez des fichiers .bat, .cmd ou .exe déjà présents sur votre PC. N'ajoutez que des fichiers de confiance : ils s'exécutent avec vos droits actuels.
Add Loader ||| Ajouter un loader
_Name ||| _Nom
_Loader file ||| _Fichier du loader
_Working folder (optional) ||| _Dossier de travail (facultatif)
Leave blank to use the loader's folder. ||| Laissez vide pour utiliser le dossier du loader.
_Arguments (one per line) ||| _Arguments (un par ligne)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Saisissez chaque argument sur sa propre ligne, sans guillemets. Les espaces d'une ligne restent ensemble. Les lignes vides sont ignorées. Les fichiers batch n'acceptent que des valeurs simples : pas de guillemets, %, !, ^, &, |, < ni >.
Show console window (for console programs and scripts) ||| Afficher la fenêtre de console (pour les programmes console et les scripts)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Enregistrez les modifications avant de lancer. Retirer un loader ne retire que cette entrée ; ses fichiers restent sur le disque.
No loaders yet. Choose Add Loader to get started. ||| Aucun loader pour l'instant. Choisissez Ajouter un loader pour commencer.
Save Loader ||| Enregistrer le loader
Save and launch ||| Enregistrer et lancer
Saves any changes to this loader, then starts it. ||| Enregistre les modifications de ce loader, puis le lance.
Stop Loader ||| Arrêter le loader
Remove Entry ||| Retirer l'entrée
Remove loader entry ||| Retirer l'entrée du loader
Edit settings or launch this saved loader. ||| Modifiez les réglages ou lancez ce loader enregistré.
Discard the unsaved loader changes? ||| Abandonner les modifications non enregistrées du loader ?
Choose Add Loader to create an entry. ||| Choisissez Ajouter un loader pour créer une entrée.
Browse to a loader, give it a name, then choose Save Loader. ||| Choisissez un loader, donnez-lui un nom, puis choisissez Enregistrer le loader.
Choose a local loader ||| Choisissez un loader local
Choose the loader's working folder ||| Choisissez le dossier de travail du loader
Loader saved. Ready to launch. ||| Loader enregistré. Prêt à lancer.
Could not save loader: {0} ||| Impossible d'enregistrer le loader : {0}
Entry removed. No files were deleted. ||| Entrée retirée. Aucun fichier n'a été supprimé.
Could not remove entry: {0} ||| Impossible de retirer l'entrée : {0}
Could not run loader: {0} ||| Impossible de lancer le loader : {0}
Stopping loader... ||| Arrêt du loader...
Could not stop loader: {0} ||| Impossible d'arrêter le loader : {0}
GPU: AMD ||| GPU : AMD
GPU: Nvidia ||| GPU : Nvidia
GPU: N/A ||| GPU : sans objet
Series X ||| Series X
Console: Off ||| Console : désactivée
This runner has no graphics card setting. ||| Ce runner n'a pas de réglage de carte graphique.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| Votre carte graphique (AMD, Nvidia ou désactivée). Désactivée, les réglages recommandés ne sont pas utilisés.
The console this runner reports: Series X, Series S (faster), or Off. ||| La console indiquée par ce runner : Series X, Series S (plus rapide) ou désactivée.
This runner has no console selection. ||| Ce runner n'a pas de choix de console.
Install latest ||| Installer la dernière
Other versions… ||| Autres versions…
Other versions ||| Autres versions
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Installer la dernière télécharge le leila.exe le plus récent. Autres versions permet de choisir une version antérieure. Les deux demandent où l'enregistrer.
Downloads the newest leila.exe into the folder you choose. ||| Télécharge le leila.exe le plus récent dans le dossier choisi.
Pick an earlier release of leila.exe. ||| Choisissez une version antérieure de leila.exe.
No releases with a leila.exe were found. ||| Aucune version avec un leila.exe n'a été trouvée.
Choose a release of leila.exe to download: ||| Choisissez la version de leila.exe à télécharger :
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Choisissez le dossier de leila.exe (Leila configure son dossier de jeu au premier lancement)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Installer la dernière télécharge le darner.exe le plus récent. Autres versions permet de choisir une version antérieure. Les deux demandent où l'enregistrer.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Anciennement Nvidia - VIctory : renommé Darner, il fonctionne toujours pareil. Idéal avec Nvidia. Installer télécharge le darner.exe le plus récent depuis les versions de Darner sur git.gtahub.st ; Jouer avec Framegen le lance ; sa sortie est dans le panneau Activité.
Show Darner's log ||| Afficher le journal de Darner
Opens the Activity panel on Darner's output (Ctrl+J). ||| Ouvre le panneau Activité sur la sortie de Darner (Ctrl+J).
Could not load the releases from the release page: {0} ||| Impossible de charger les versions depuis la page des versions : {0}
No releases with a darner.exe were found on the release page. ||| Aucune version avec un darner.exe n'a été trouvée sur la page des versions.
Delete darner.exe from {0}? ||| Supprimer darner.exe de {0} ?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| Vos fichiers de jeu et les réglages de Darner restent. Réinstallez-le depuis le menu Installer.
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Enregistré. Darner est lancé : redémarrez-le pour les appliquer (son menu F1 peut les écraser entre-temps).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| Installer la dernière télécharge le FoxHound stable le plus récent. Autres versions permet de choisir n'importe quelle version, expérimentales comprises.
Close FoxHound before installing another version. ||| Fermez FoxHound avant d'installer une autre version.
Could not check for updates (offline?). ||| Impossible de rechercher des mises à jour (hors ligne ?).
Latest release: {0}. Click Install to download it. ||| Dernière version : {0}. Cliquez sur Installer pour la télécharger.
A new release is available ({0} -> {1}). Click Install to update. ||| Une nouvelle version est disponible ({0} -> {1}). Cliquez sur Installer pour mettre à jour.
Could not start Foxhound.exe: {0} ||| Impossible de lancer Foxhound.exe : {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Enregistré dans {0}. FoxHound les lit au démarrage. Les clés que cette page n'affiche pas restent inchangées.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Pas encore de réglages FoxHound. Lancez Foxhound.exe une fois et choisissez son dossier de jeu ; ces réglages apparaîtront ici.
Could not read FoxHound's settings: {0} ||| Impossible de lire les réglages de FoxHound : {0}
Saved. FoxHound is running: restart it to use them. ||| Enregistré. FoxHound est lancé : redémarrez-le pour les appliquer.
Fullscreen (borderless) ||| Plein écran (sans bordure)
Borderless window ||| Fenêtre sans bordure
Window with a title bar ||| Fenêtre avec barre de titre
Detail on demand ||| Détails à la demande
All detail loaded ||| Tous les détails chargés
Above normal ||| Supérieure à la normale
Profile {n0} ||| Profil {n0}
Choose game folder ||| Choisir le dossier du jeu
Pick the folder with the game; its exe is found for you. ||| Choisissez le dossier du jeu ; son exe est trouvé automatiquement.
The game folder and game exe are not chosen yet. ||| Le dossier et l'exe du jeu ne sont pas encore choisis.
A clear path from setup to play ||| Un chemin clair de l'installation au jeu
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Téléchargez un runner, examinez sa source, puis compilez et lancez. La sortie de compilation et du jeu apparaît dans le panneau Activité.
Add a local .bat, .cmd, or .exe loader ||| Ajoutez un loader local .bat, .cmd ou .exe
Welcome to SimpLoaderVI ||| Bienvenue dans SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Configurez le Jeu rapide une fois, puis recherchez les mises à jour et jouez à votre propre copie du jeu. Runners, loaders, sauvegardes et mods ont chacun leur page. SimpLoaderVI est gratuit et le restera.
Your own loaders ||| Vos propres loaders
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Ajoutez un fichier .bat, .cmd ou .exe existant. Enregistrez ses arguments et son dossier de travail, puis lancez-le quand vous voulez.
Open Local Loaders ||| Ouvrir les loaders locaux
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Configurez une fois : choisissez un runner et ses réglages. Ensuite, il suffit de Rechercher des mises à jour, Compiler et Jouer.
Setup saved. Press Check for updates. ||| Configuration enregistrée. Appuyez sur Rechercher des mises à jour.
Top 10 of The race, from ||| Top 10 de The race, depuis
Opens portwatch-vi.xyz in your browser to report a test. ||| Ouvre portwatch-vi.xyz dans votre navigateur pour signaler un test.
Closest effort to playable ||| L'effort le plus proche du jouable
Frame rate ||| Fréquence d'images
Graphical fidelity ||| Fidélité graphique
Memory use ||| Utilisation de la mémoire
View test report ||| Voir le rapport de test
Open this build's test report on portwatch-vi.xyz ||| Ouvre le rapport de test de cette version sur portwatch-vi.xyz
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Ouvre le dépôt de ce projet
Where each runner and tool comes from. Click one to open its repository in your browser. ||| D'où vient chaque runner et outil. Cliquez sur l'un d'eux pour ouvrir son dépôt dans votre navigateur.
Darner saves folder ||| Dossier des sauvegardes de Darner
Victory-based runners saves folder ||| Dossier des sauvegardes des runners basés sur Victory
Darner mods folder ||| Dossier des mods de Darner
Victory-based runners mods folder ||| Dossier des mods des runners basés sur Victory
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| Sauvegardes prêtes à l'emploi depuis le dossier saves de github.com/isaac-btw/AmericasLauncher. Installer la sauvegarde choisie la place dans Darner, dans les runners basés sur Victory ou dans les deux. Vos sauvegardes actuelles sont copiées avant chaque installation (les 5 plus récentes sont conservées), pour que vous puissiez en choisir une à restaurer.
Install selected save ||| Installer la sauvegarde choisie
Restore previous saves ||| Restaurer les sauvegardes précédentes
Loading saves... ||| Chargement des sauvegardes...
No saves in the list yet. ||| Aucune sauvegarde dans la liste pour l'instant.
Could not load the saves list: {0} ||| Impossible de charger la liste des sauvegardes : {0}
Choose a save in the list first. ||| Choisissez d'abord une sauvegarde dans la liste.
VIctory Based Runners ||| Runners basés sur VIctory
Install save ||| Installer la sauvegarde
Choose at least one runner. ||| Choisissez au moins un runner.
Install "{0}" into: ||| Installer « {0} » dans :
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Lancez d'abord {0} une fois pour créer son dossier de sauvegardes (data\<TITLE_ID>\saves). Rien n'y a été installé.
Installing {0}... ||| Installation de {0}...
Downloading ||| Téléchargement
Installed {0} into {1}. ||| {0} installé dans {1}.
Previous saves restored: {0}. ||| Sauvegardes précédentes restaurées : {0}.
Restoring the previous saves failed: {0} ||| La restauration des sauvegardes précédentes a échoué : {0}
Choose title ||| Choisir le titre
More than one title folder was found. Choose which one the launcher uses. ||| Plusieurs dossiers de titre ont été trouvés. Choisissez celui que le launcher utilise.
Choose a backup of your saves to bring back. ||| Choisissez une copie de vos sauvegardes à récupérer.
last changed ||| modifié le
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| Plusieurs dossiers de titre ont été trouvés pour {0}. Choisissez celui dont vous voulez utiliser les sauvegardes :
Use this title ||| Utiliser ce titre
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| {n0} dossiers de titre trouvés. {1} est utilisé. Appuyez sur Choisir le titre pour en utiliser un autre.
Your current saves are backed up first, so you can restore them later. ||| Vos sauvegardes actuelles sont d'abord copiées, pour pouvoir les restaurer plus tard.
Some old backups could not be removed: ||| Certaines anciennes copies n'ont pas pu être supprimées :
Backed up your saves, then installed {0} into {1}. ||| Vos sauvegardes ont été copiées, puis {0} a été installé dans {1}.
Looking for backups... ||| Recherche des copies...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Il n'y a encore aucune copie à récupérer. Une copie est faite à chaque fois que vous appuyez sur Installer.
original backup ||| copie d'origine
{n0} files ||| {n0} fichiers
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Choisissez la copie à récupérer. Vos sauvegardes actuelles sont d'abord copiées, vous pourrez donc annuler.
Restore ||| Restaurer
Replace the current {0} saves with the backup from {1}? ||| Remplacer les sauvegardes actuelles de {0} par la copie du {1} ?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Apparence, dossier du jeu, réglages et options de lancement des runners, stockage et nettoyage.
Appearance and tray ||| Apparence et zone de notification
Theme mode ||| Mode du thème
Accent palette ||| Palette d'accent
Custom accent ||| Accent personnalisé
Interface font ||| Police de l'interface
Heading font ||| Police des titres
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Choisissez Personnalisé dans Palette d'accent pour utiliser votre couleur hex. Les polices utilisent celles installées dans Windows, avec Segoe UI en secours.
Minimize to the system tray ||| Réduire dans la zone de notification
Close to the system tray (use Exit to quit) ||| Fermer dans la zone de notification (utilisez Quitter pour quitter)
Save appearance and tray settings ||| Enregistrer l'apparence et la zone de notification
Update automatically ||| Mettre à jour automatiquement
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Ce que recommande le projet de chaque runner (choisissez votre GPU sur la page Runners) et vos propres arguments et variables. Les vôtres l'emportent sur les recommandés.
Use the recommended settings ||| Utiliser les réglages recommandés
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Runners installés, cache de pipelines / shaders et dossiers personnalisés. Cool Start retire les runners et les caches ; sauvegardes, mods et réglages restent.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| Supprime les runners téléchargés, les caches de shaders et les fichiers propres à SimpLoaderVI. Vos sauvegardes, mods et réglages sont conservés. Vous voyez les dossiers exacts avant toute suppression.
Pipeline / shared cache for Darner ||| Cache de pipelines / partagé pour Darner
Review before build ||| Vérifier avant de compiler
Enter a color in #RRGGBB format. ||| Saisissez une couleur au format #RRGGBB.
Appearance and tray settings saved. ||| Réglages d'apparence et de zone de notification enregistrés.
Could not save settings: {0} ||| Impossible d'enregistrer les réglages : {0}
Not saved. {0} ||| Non enregistré. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Effacé. Les boutons de ce Custom Runner sont désactivés jusqu'à ce qu'une URL GitHub soit définie.
That folder cannot be used: {0} ||| Ce dossier ne peut pas être utilisé : {0}
Choose a folder ||| Choisissez un dossier
Changing the runners folder ||| Changer le dossier des runners
Changing the cache folder ||| Changer le dossier du cache
The cache will be kept in its own folder inside the one you chose: ||| Le cache sera conservé dans son propre dossier, à l'intérieur de celui choisi :
Clearing the cache only ever removes that folder. ||| Vider le cache ne supprime jamais que ce dossier.
Cache folder ||| Dossier du cache
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| Rien à réinitialiser : aucun dossier de runner, de cache ou de SimpLoaderVI n'a été trouvé.
Cool Start permanently deletes these folders: ||| Cool Start supprime définitivement ces dossiers :
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Vos sauvegardes et mods sont conservés. Vos réglages et loaders locaux sont réenregistrés ensuite.
Start fresh? ||| Repartir de zéro ?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start terminé. Les runners, les caches et les fichiers locaux de SimpLoaderVI ont été réinitialisés. Sauvegardes et mods conservés.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start est terminé, mais ces dossiers n'ont pas été touchés car leur suppression n'est pas sûre :
No runners are installed yet. Install one on the Runners page first. ||| Aucun runner n'est encore installé. Installez-en un d'abord sur la page Runners.
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI ne supprimera pas {0} : {1}
Not deleted ||| Non supprimé
Permanently delete {0}? ||| Supprimer définitivement {0} ?
Failed to delete Darner cache: {0} ||| Impossible de supprimer le cache de Darner : {0}
This runner's URL cannot be opened. ||| L'URL de ce runner ne peut pas être ouverte.
The download was cancelled. ||| Le téléchargement a été annulé.
Busy ||| Occupé
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0} n'est pas disponible pendant qu'un autre téléchargement, une installation ou une opération sur les sauvegardes est en cours. Attendez la fin.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0} n'est pas disponible pendant qu'un jeu, un loader, une installation, un téléchargement ou une opération sur les sauvegardes est en cours. Arrêtez-le ou laissez-le finir.
Installing a save ||| L'installation d'une sauvegarde
Restoring previous saves ||| La restauration des sauvegardes précédentes
Installing FoxHound ||| L'installation de FoxHound
Starting Darner ||| Le lancement de Darner
Updating the source ||| La mise à jour de la source
Installing or building ||| L'installation ou la compilation
Starting the game ||| Le lancement du jeu
A download, install or save operation is still running. Wait for it to finish, then exit. ||| Un téléchargement, une installation ou une opération sur les sauvegardes est encore en cours. Attendez la fin, puis quittez.
A game or loader is still running. Exit the launcher anyway? ||| Un jeu ou un loader est encore lancé. Quitter le launcher quand même ?
Show / Hide ||| Afficher / Masquer
No URL is set. ||| Aucune URL n'est définie.
The URL cannot start with '-'. ||| L'URL ne peut pas commencer par « - ».
The URL contains spaces, quotes or other characters a repository address does not have. ||| L'URL contient des espaces, des guillemets ou d'autres caractères absents d'une adresse de dépôt.
Use an https:// address, for example https://github.com/owner/repository. ||| Utilisez une adresse https://, par exemple https://github.com/owner/repository.
Remove the user name or password from the URL. ||| Retirez le nom d'utilisateur ou le mot de passe de l'URL.
Remove the ?query or #part from the URL. ||| Retirez la partie ?requête ou #fragment de l'URL.
The URL needs a web host name, such as github.com. ||| L'URL doit contenir un nom d'hôte web, comme github.com.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| L'URL doit contenir le propriétaire et le dépôt, par exemple https://github.com/owner/repository.
Background ||| Arrière-plan
A picture behind the pages. It is dimmed so text stays readable. ||| Une image derrière les pages. Elle est assombrie pour que le texte reste lisible.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Vérifier l'exe ajouté à la main
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Choisissez un darner.exe que vous avez placé vous-même. Sa version est retrouvée par son SHA-256 ; sinon elle est indiquée comme inconnue.
Delete everything about darner ||| Supprimer tout ce qui concerne darner
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| Supprime darner.exe et le dossier de Darner (réglages, cache, fichiers NVIDIA, mods et sauvegardes Darner).
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| Réduit la latence d'entrée sur les cartes NVIDIA. Boost garde aussi les fréquences de la carte élevées.
On + Boost ||| Activé + Boost
SERIES X INPUT (sets the DLSS mode) ||| ENTRÉE SERIES X (règle le mode DLSS)
Off (no DLSS) ||| Désactivé (sans DLSS)
SERIES X OUTPUT ||| SORTIE SERIES X
SERIES S INPUT (sets the DLSS mode) ||| ENTRÉE SERIES S (règle le mode DLSS)
Off (no DLSS): 1280x720 ||| Désactivé (sans DLSS) : 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA : 1920x1080 (non pris en charge sur Series S)
Quality: 1280x720 ||| Qualité : 1280x720
Balanced: 1113x626 ||| Équilibré : 1113x626
Performance: 960x540 ||| Performances : 960x540
Ultra Performance: 640x360 ||| Ultra performances : 640x360
SERIES S OUTPUT ||| SORTIE SERIES S
1920x1080 (the game's) ||| 1920x1080 (celle du jeu)
2560x1440 (experimental) ||| 2560x1440 (expérimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (expérimental, les cartes de 8 Go peuvent manquer de mémoire)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Nécessite DLSS activé, ou FSR 4 comme type de génération d'images.
UPSCALE ||| MISE À L'ÉCHELLE
Input: ||| Entrée :
Output: ||| Sortie :
Without DLSS the game draws at 1080p and shows 1440p. ||| Sans DLSS, le jeu dessine en 1080p et affiche en 1440p.
Without DLSS the game draws at the output size. ||| Sans DLSS, le jeu dessine à la taille de sortie.
DLAA draws at the output size. ||| DLAA dessine à la taille de sortie.
DLSS draws the input size and upscales it to the output. ||| DLSS dessine à la taille d'entrée et la met à l'échelle de la sortie.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| Avec DLSS activé, l'option 1080p donne les mêmes tailles que 1440p.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| Sans DLSS ni FSR 4, la Series S dessine en 720p (la mise à l'échelle du jeu) et affiche en 1080p. Les sorties 1440p et 4K nécessitent DLSS.
DLSS draws this size and upscales it to 1080p. ||| DLSS dessine à cette taille et la met à l'échelle en 1080p.
At 4K the Series S draws at 720p and shows 4K. ||| En 4K, la Series S dessine en 720p et affiche en 4K.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| En 1440p, la Series S dessine en 720p (Ultra performances : 480p) et affiche en 1440p.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| Téléchargements : chaque bouton lance la commande Darner (darner get-dlss ou darner get-fsr). Sa sortie et ses questions apparaissent dans le journal Darner, où la zone de saisie y répond.
Get NVIDIA DLSS files ||| Obtenir les fichiers NVIDIA DLSS
Get AMD FSR files ||| Obtenir les fichiers AMD FSR
Open darner-settings.txt ||| Ouvrir darner-settings.txt
Auto Mod Installer ||| Installateur automatique de mods
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, pour Darner uniquement. Installer et Mettre à jour placent vicex.dll et le dossier vicex dans le dossier des mods de Darner ; les autres mods ne sont pas touchés.
Open project page ||| Ouvrir la page du projet
Not installed for any runner. ||| Installé pour aucun runner.
Installed for Darner: ||| Installé pour Darner :
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Attention : les mods sont sous la responsabilité de leurs auteurs. Consultez vous-même la page du projet et assurez-vous de faire confiance à un mod avant de l'installer ou de le mettre à jour. SimpLoaderVI ne vérifie pas leur sécurité et leurs versions ne publient aucune somme de contrôle.
Clear all mods ||| Effacer tous les mods
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Supprime tout le contenu du dossier des mods de Darner. Le dossier lui-même reste.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Supprime tout le contenu du dossier des mods des runners basés sur Victory. Le dossier lui-même reste.
The mods folder is already empty. ||| Le dossier des mods est déjà vide.
Some files could not be deleted: ||| Certains fichiers n'ont pas pu être supprimés :
Install darner.exe first (Install last or Install old). ||| Installez d'abord darner.exe (Installer la dernière ou Installer une ancienne).
Wait until darner has finished. ||| Attendez que darner ait terminé.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt n'existe pas encore. Lancez Darner une fois : le jeu le crée.
Could not open the file: ||| Impossible d'ouvrir le fichier :
Choose the darner.exe you added yourself ||| Choisissez le darner.exe que vous avez ajouté
The file must be darner.exe. ||| Le fichier doit être darner.exe.
Checking darner.exe against all releases... ||| Vérification de darner.exe par rapport à toutes les versions...
Could not check the release page: ||| Impossible de vérifier la page des versions :
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe est défini. Remarque : game_scarlett_master.exe est introuvable dans ce dossier ; darner doit être dans le dossier du jeu.
Stop the game before deleting darner. ||| Arrêtez le jeu avant de supprimer darner.
There is nothing to delete yet. Install the runner first. ||| Il n'y a encore rien à supprimer. Installez d'abord le runner.
Could not delete everything about darner: ||| Impossible de supprimer tout ce qui concerne darner :
Working... ||| En cours...
Update available: ||| Mise à jour disponible :
Latest version: ||| Dernière version :
Could not read the ViceX-Darner release page: ||| Impossible de lire la page des versions de ViceX-Darner :
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| Supprimer ViceX-Darner (vicex.dll et le dossier vicex) du dossier des mods de Darner ? Les autres mods ne sont pas touchés.
Could not delete ViceX-Darner: ||| Impossible de supprimer ViceX-Darner :
Downloading ViceX-Darner... ||| Téléchargement de ViceX-Darner...
Could not install ViceX-Darner: ||| Impossible d'installer ViceX-Darner :
FPS and stats position ||| Position des FPS et des statistiques
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Le coin où se placent la ligne des FPS et le panneau de statistiques. Choisissez-en un où ils ne cachent pas l'affichage du jeu, comme la santé (en haut à gauche) ou l'argent et les munitions (en haut à droite).
Top left ||| En haut à gauche
Top right ||| En haut à droite
Bottom left ||| En bas à gauche
Bottom right ||| En bas à droite
Stats panel transparency ||| Transparence du panneau de statistiques
How see-through the stats panel is. ||| Le degré de transparence du panneau de statistiques.
HDR (turn on Windows HDR first) ||| HDR (activez d'abord le HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activé : le jeu effectue un rendu HDR adapté à la luminosité de votre écran. Désactivé : SDR, comme avant.
Map key speed ||| Vitesse des touches sur la carte
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Jusqu'où les touches poussent le stick sur la carte et dans les menus, pour que WASD déplace la sélection plus lentement. 1 est la pleine vitesse, comme dans le jeu. Les touches à pied ne changent pas.
0.5 (default) ||| 0.5 (par défaut)
1 (full) ||| 1 (pleine)
Skip intro videos ||| Passer les vidéos d'introduction
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activé : passe les logos et les vidéos d'introduction au démarrage. Les vidéos en cours de jeu sont toujours lues.
Sharpen amount ||| Intensité de la netteté
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Rend plus nette l'image produite par DLSS, avant le dessin de l'interface. Plus haut est plus net. Seulement avec DLSS activé.
Sharpener ||| Filtre de netteté
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS suit les contours. CAS accentue aussi les textures fines. CAS ne fonctionne qu'avec une image en couleur 8 bits ; sinon NIS.
Texture LOD bias ||| Biais de LOD des textures
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un biais de niveau de détail des textures ajouté aux échantillonneurs créés par le jeu. OFF correspond au réglage du jeu.
Card reads game memory ||| La carte lit la mémoire du jeu
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activé : la carte lit des parties de la mémoire du jeu là où elles sont, pas une copie. Moins de mémoire PC. Peut être plus lent ou ne pas fonctionner avec toutes les cartes. Désactivé : copies, comme avant.
Off (copies) ||| Désactivé (copies)
Part ||| Partiel
Part and buffers ||| Partiel et tampons
version unknown ||| version inconnue
Upscaling and frame generation ||| Mise à l'échelle et génération d'images
Console and resolution ||| Console et résolution
Display and controls ||| Affichage et commandes
TEXTURE QUALITY ||| QUALITÉ DES TEXTURES
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Plus bas utilise moins de mémoire vidéo. Nécessite un redémarrage. Les écrans de chargement et les images des menus restent en pleine résolution quel que soit le réglage.
2. Settings ||| 2. Paramètres
Advanced ||| Avancé
Recommended runners for now ||| Runners recommandés pour le moment
Files ||| Fichiers
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| S'exécute à côté du jeu. Installer télécharge victory.exe dans le dossier de l'exe du jeu ; Lancer ReVIctory le démarre avec ce jeu. Sa sortie est dans l'onglet ReVIctory du panneau Activité.
1. Get ReVIctory ||| 1. Obtenir ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| Installer la dernière télécharge le victory.exe le plus récent. Autres versions permet de choisir n'importe quelle version.
Downloads the newest victory.exe into the game exe's folder. ||| Télécharge le victory.exe le plus récent dans le dossier de l'exe du jeu.
Pick any ReVIctory release. ||| Choisissez n'importe quelle version de ReVIctory.
Show log ||| Afficher le journal
Launch ReVIctory ||| Lancer ReVIctory
Starts victory.exe with the game exe chosen at install. ||| Démarre victory.exe avec l'exe du jeu choisi à l'installation.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Pour Darner uniquement. Installer et Mettre à jour placent vicex.dll et le dossier vicex dans le dossier des mods de Darner ; les autres mods ne sont pas touchés.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Pour Darner et les runners basés sur Victory. Installer et Mettre à jour placent worldsmith.dll dans les dossiers de mods choisis ; les autres mods ne sont pas touchés.
Asks which runners to install it for. Run it again to add another runner or update. ||| Demande pour quels runners l'installer. Relancez-le pour ajouter un autre runner ou mettre à jour.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Attention : ceci s'applique à tous les mods ici et à ceux que vous ajoutez vous-même. Les mods sont sous la responsabilité de leurs auteurs. Vérifiez vous-même la page de chaque projet et assurez-vous de faire confiance à un mod avant de l'installer ou de le mettre à jour. SimpLoaderVI ne vérifie pas la sécurité des mods.
Add mods... ||| Ajouter des mods...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Copie les fichiers de mod choisis (.dll et autres) dans le dossier des mods de Darner.
Add folder... ||| Ajouter un dossier...
Copies a mod's folder into Darner's mods folder. ||| Copie le dossier d'un mod dans le dossier des mods de Darner.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| Ou déposez des fichiers et dossiers de mods sur cette carte. Ils sont copiés ; les originaux restent où ils sont.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Copie les fichiers de mod choisis (.dll et autres) dans le dossier des mods des runners basés sur Victory.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Copie le dossier d'un mod dans le dossier des mods des runners basés sur Victory.
this mods folder cannot be used: ||| ce dossier de mods ne peut pas être utilisé :
invalid path. ||| chemin non valide.
not found. ||| introuvable.
links and shortcuts to folders are not copied. ||| les liens et raccourcis vers des dossiers ne sont pas copiés.
it is already in the mods folder (or contains it). ||| il est déjà dans le dossier des mods (ou le contient).
it is larger than 4 GB. ||| il fait plus de 4 Go.
the folder has more than 20,000 files. ||| le dossier contient plus de 20 000 fichiers.
the folder is larger than 4 GB. ||| le dossier fait plus de 4 Go.
Choose mod files to add ||| Choisissez les fichiers de mod à ajouter
All files ||| Tous les fichiers
Choose mod folders to add ||| Choisissez les dossiers de mod à ajouter
Mods cannot be added to this folder: ||| Impossible d'ajouter des mods à ce dossier :
These are already in the mods folder: ||| Ceux-ci sont déjà dans le dossier des mods :
Replace them? No keeps the old ones and adds the rest. ||| Les remplacer ? Non garde les anciens et ajoute le reste.
Added to {0}: ||| Ajouté à {0} :
Kept as they were: ||| Laissés tels quels :
Not added: ||| Non ajouté :
Running... ||| En cours d'exécution...
Installed: ||| Installé :
release ||| version
Could not load the ReVIctory releases: ||| Impossible de charger les versions de ReVIctory :
No releases with a victory.exe were found. ||| Aucune version contenant un victory.exe n'a été trouvée.
Choose a ReVIctory release to download: ||| Choisissez une version de ReVIctory à télécharger :
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe doit être téléchargé dans le dossier où se trouvent les fichiers du jeu et son exe (le dossier qui contient game_scarlett_master.exe).
Next, choose the game's exe. ||| Ensuite, choisissez l'exe du jeu.
Choose the game exe (game_scarlett_master.exe) ||| Choisissez l'exe du jeu (game_scarlett_master.exe)
Downloading victory.exe... ||| Téléchargement de victory.exe...
The newest release has no victory.exe. ||| La version la plus récente n'a pas de victory.exe.
Latest release: ||| Dernière version :
Click Install to download it. ||| Cliquez sur Installer pour la télécharger.
Click Install to update. ||| Cliquez sur Installer pour mettre à jour.
The game exe chosen at install was not found. Click Install and choose it again. ||| L'exe du jeu choisi à l'installation est introuvable. Cliquez sur Installer et choisissez-le à nouveau.
victory.exe exited with code {0}. ||| victory.exe s'est terminé avec le code {0}.
Stopped. ||| Arrêté.
Installed for: ||| Installé pour :
the newest release has no worldsmith.dll. ||| la version la plus récente n'a pas de worldsmith.dll.
Could not read the World Smith Trainer VI release page: ||| Impossible de lire la page des versions de World Smith Trainer VI :
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Supprimer worldsmith.dll de : {0} ? Les autres mods ne sont pas touchés.
Could not delete everything: ||| Impossible de tout supprimer :
Victory-based runners ||| Runners basés sur Victory
Install worldsmith.dll into: ||| Installer worldsmith.dll dans :
Downloading worldsmith.dll... ||| Téléchargement de worldsmith.dll...
Could not install World Smith Trainer VI: ||| Impossible d'installer World Smith Trainer VI :
Appearance ||| Apparence
Save appearance ||| Enregistrer l'apparence
Appearance saved. ||| Apparence enregistrée.
Startup, window and tray ||| Démarrage, fenêtre et zone de notification
Startup ||| Démarrage
Start SimpLoaderVI with Windows ||| Démarrer SimpLoaderVI avec Windows
Starts when you sign in to Windows (this Windows account only). ||| Démarre quand vous ouvrez une session Windows (ce compte Windows uniquement).
Start minimized to the tray ||| Démarrer réduit dans la zone de notification
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Quand Windows démarre SimpLoaderVI, il s'ouvre uniquement en icône dans la zone de notification. Cliquez sur l'icône pour l'ouvrir.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows démarre un SimpLoaderVI d'un autre dossier. Désactivez puis réactivez l'interrupteur pour utiliser cette copie.
Window and tray ||| Fenêtre et zone de notification
Minimize to the tray ||| Réduire dans la zone de notification
Minimizing hides the window; click the tray icon to open it again. ||| Réduire masque la fenêtre ; cliquez sur l'icône de la zone de notification pour la rouvrir.
Close to the tray (use Exit to quit) ||| Fermer dans la zone de notification (utilisez Quitter pour quitter)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| Le bouton de fermeture masque la fenêtre. Faites un clic droit sur l'icône de la zone de notification et choisissez Quitter pour quitter.
Show SimpLoaderVI on the taskbar ||| Afficher SimpLoaderVI dans la barre des tâches
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Désactivé, seule l'icône de la zone de notification s'affiche et la réduction va toujours dans la zone de notification.
Ask before exiting ||| Demander avant de quitter
SimpLoaderVI always asks when a game, loader or download is still running. ||| SimpLoaderVI demande toujours quand un jeu, un loader ou un téléchargement est encore en cours.
Remember window size and position ||| Mémoriser la taille et la position de la fenêtre
Opens where you left it, on a screen that is still connected. ||| S'ouvre là où vous l'avez laissée, sur un écran encore connecté.
Show tray notifications ||| Afficher les notifications de la zone de notification
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Un rappel la première fois que la fenêtre se masque dans la zone de notification, et une note quand une mise à jour est trouvée pendant qu'elle est masquée.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Un seul SimpLoaderVI tourne à la fois : le rouvrir ramène celui qui tourne au premier plan. Un clic sur l'icône de la zone de notification l'ouvre ou le masque.
Exit SimpLoaderVI? ||| Quitter SimpLoaderVI ?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI tourne toujours dans la zone de notification. Cliquez sur son icône pour l'ouvrir, ou faites un clic droit pour Quitter.
Could not change starting with Windows: ||| Impossible de modifier le démarrage avec Windows :
Saved. ||| Enregistré.
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI démarre avec Windows, dans la zone de notification.
SimpLoaderVI starts with Windows. ||| SimpLoaderVI démarre avec Windows.
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI ne démarre pas avec Windows.
SimpLoaderVI {0} is available. Open Settings to update. ||| SimpLoaderVI {0} est disponible. Ouvrez Paramètres pour mettre à jour.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| S'exécute à côté du jeu. Installer télécharge victory.exe dans le dossier du jeu défini dans Paramètres. ReVIctory Launcher le démarre seul ; Launch With Arguments le démarre avec l'exe du jeu. Sa sortie est dans l'onglet ReVIctory du panneau Activité.
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Choisissez un victory.exe que vous avez placé vous-même. Sa version est trouvée par son SHA-256 ; sinon elle est indiquée comme inconnue.
Delete victory.exe in folder ||| Supprimer victory.exe du dossier
Deletes the victory.exe in the game folder. ||| Supprime le victory.exe du dossier du jeu.
Delete everything about ReVIctory ||| Tout supprimer de ReVIctory
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| Supprime victory.exe et le dossier revictory dans %LOCALAPPDATA% (paramètres, cache et sauvegardes).
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| Démarre victory.exe run <Game Exe> --execute, avec l'exe du jeu défini dans Paramètres.
Starts victory.exe on its own, with no arguments. ||| Démarre victory.exe seul, sans arguments.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Définissez d'abord le dossier du jeu dans Paramètres. victory.exe y est téléchargé.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments a besoin de l'exe du jeu. Définissez-le dans Paramètres (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| Attendez que victory.exe ait terminé.
Choose the victory.exe you added yourself ||| Choisissez le victory.exe que vous avez ajouté
The file must be victory.exe. ||| Le fichier doit être victory.exe.
Checking victory.exe against all releases... ||| Vérification de victory.exe avec toutes les versions...
Stop the game before deleting victory.exe. ||| Arrêtez le jeu avant de supprimer victory.exe.
There is no victory.exe to delete yet. Install it first. ||| Il n'y a pas encore de victory.exe à supprimer. Installez-le d'abord.
Delete victory.exe from {0}? ||| Supprimer victory.exe de {0} ?
Your game files stay. Install it again from the Install menu. ||| Vos fichiers de jeu restent. Réinstallez-le depuis le menu Installer.
Could not delete victory.exe: ||| Impossible de supprimer victory.exe :
Stop the game before deleting ReVIctory. ||| Arrêtez le jeu avant de supprimer ReVIctory.
There is nothing to delete yet. Install it first. ||| Il n'y a encore rien à supprimer. Installez-le d'abord.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| Le dossier de ReVIctory {0} ne peut pas être supprimé d'ici : {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| Ceci supprime définitivement victory.exe et tout le dossier {0}, avec ses paramètres, son cache et ses sauvegardes. C'est irréversible. Continuer ?
Could not delete everything about ReVIctory: ||| Impossible de tout supprimer de ReVIctory :
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| Les réglages de la fenêtre de ReVIctory, enregistrés dans launcher.txt et overlay.txt dans %LOCALAPPDATA%\revictory (seuls ceux-ci sont modifiés ; le reste de chaque fichier reste tel quel). ReVIctory Launcher les utilise à son prochain démarrage ; Launch With Arguments non.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Pour modifier ces réglages, installez ReVIctory et lancez-le une fois avec ReVIctory Launcher. Son fichier de réglages est alors créé.
Open launcher.txt ||| Ouvrir launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| La sauvegarde que ce runner charge : vos propres sauvegardes ou une sauvegarde installée avec Auto Save. Charger la place dans le dossier des sauvegardes ; vos propres sauvegardes sont conservées et les actuelles sont copiées avant.
Load save ||| Charger la sauvegarde
ReVIctory saves folder ||| Dossier des sauvegardes de ReVIctory
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Trouvé automatiquement : %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, ou save-profiles\<NAME> pour le profil de sauvegarde avec lequel ReVIctory démarre. S'il y a plusieurs titres, vous pouvez choisir lequel utiliser.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| Le profil de sauvegarde avec lequel ReVIctory démarre : Default (vos propres sauvegardes), un profil créé dans ReVIctory ou une sauvegarde installée avec Auto Save (elle devient un profil). Rien n'est écrasé.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| Des sauvegardes prêtes à l'emploi du dossier saves de github.com/isaac-btw/AmericasLauncher. Installer la sauvegarde sélectionnée place celle choisie dans Darner, les runners basés sur Victory ou ReVIctory (comme profil de sauvegarde à part). Vos sauvegardes actuelles sont copiées avant chaque installation (les 5 plus récentes sont gardées), vous pouvez donc en choisir une à restaurer. Les sauvegardes installées sont conservées : chaque carte de sauvegardes peut en recharger une comme sauvegarde par défaut.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Pour Darner, les runners basés sur Victory et ReVIctory. Installer et Mettre à jour placent worldsmith.dll dans les dossiers de mods choisis ; les autres mods ne sont pas touchés.
ReVIctory mods folder ||| Dossier des mods de ReVIctory
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. Le launcher le crée s'il manque. Le dossier ne peut pas être changé ici.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Copie les fichiers de mods choisis (.dll et autres) dans le dossier des mods de ReVIctory.
Copies a mod's folder into ReVIctory's mods folder. ||| Copie le dossier d'un mod dans le dossier des mods de ReVIctory.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| Supprime tout le contenu du dossier des mods de ReVIctory. Le dossier lui-même reste.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| Devient un profil de sauvegarde à part dans ReVIctory, utilisé à son prochain démarrage. Les sauvegardes de ReVIctory restent telles quelles.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| ReVIctory a déjà un profil de sauvegarde nommé {0}. Le remplacer par cette sauvegarde ? Il est copié avant. Non l'utilise tel quel.
Settings saved to ||| Réglages enregistrés dans
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt n'existe pas encore. Lancez ReVIctory une fois avec ReVIctory Launcher : il crée le fichier.
installed save ||| sauvegarde installée
Start {0} once first, so its saves folder is created. ||| Lancez d'abord {0} une fois pour que son dossier de sauvegardes soit créé.
Loading the save failed: ||| Le chargement de la sauvegarde a échoué :
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| Aucune copie de vos propres sauvegardes n'a été gardée, il n'y a donc rien à remettre. Restaurer les sauvegardes précédentes liste toutes les copies.
Bring your own saves back into {0}? ||| Remettre vos propres sauvegardes dans {0} ?
The saves there now are backed up first, so you can restore them later. ||| Les sauvegardes actuelles sont copiées avant, vous pourrez donc les restaurer plus tard.
This save is no longer kept. Install it again from the Auto Save list. ||| Cette sauvegarde n'est plus conservée. Installez-la à nouveau depuis la liste Auto Save.
Load "{0}" into {1}? ||| Charger « {0} » dans {1} ?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| Vos propres sauvegardes sont conservées, vous pouvez donc les remettre ici. Les sauvegardes actuelles sont copiées avant.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| ReVIctory démarrera avec le profil de sauvegarde {0} la prochaine fois. Si sa fenêtre est ouverte, fermez-la d'abord.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Pas encore de dossier de sauvegardes. Lancez ReVIctory une fois ; le dossier est créé automatiquement.
{0} already loads this save. ||| {0} charge déjà cette sauvegarde.
Default (your own saves) ||| Default (vos propres sauvegardes)
Your own saves ||| Vos propres sauvegardes
{0} now loads {1}. ||| {0} charge maintenant {1}.
{0} loads your own saves again. ||| {0} charge de nouveau vos propres sauvegardes.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Enregistré. ReVIctory est en cours d'exécution : fermez-le, puis relancez-le avec ReVIctory Launcher.
Saved. ReVIctory Launcher uses them at its next start. ||| Enregistré. ReVIctory Launcher les utilise à son prochain démarrage.
Default save ||| Sauvegarde par défaut
Loading a save ||| Charger une sauvegarde
Output resolution ||| Résolution de sortie
The size of the picture the game makes. Native uses your main monitor's size. ||| La taille de l'image que produit le jeu. Native utilise la taille de votre écran principal.
Frame cap ||| Limite d'images
The highest frame rate the game runs at. ||| La fréquence d'images maximale du jeu.
Series S mode ||| Mode Series S
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Lance le jeu comme une Xbox Series S : 1920×1080 au plus et des réglages plus légers. Pour les cartes de 8 Go de mémoire ou moins.
Ultrawide (Hor+) ||| Ultra-large (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| Montre davantage sur les côtés sur un écran large au lieu d'étirer l'image.
Runs the game in a window without borders that fills the screen. ||| Lance le jeu dans une fenêtre sans bordures qui remplit l'écran.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Construit le ray tracing utilisé par le jeu. Plus lent et demande plus de mémoire graphique.
PC quality ||| Qualité PC
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Ombres, brouillard, eau et détails plus légers que sur la console, pour plus d'images par seconde.
Upscaler ||| Upscaler
AMD FSR upscaling. Off keeps the game's own upscaler. ||| Mise à l'échelle AMD FSR. Désactivé garde l'upscaler du jeu.
FSR version ||| Version de FSR
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4 est plus beau sur les cartes qui le proposent. FSR 3.1 fonctionne sur plus de cartes.
FSR frame generation ||| Génération d'images FSR
Adds generated frames between the game's own for a smoother picture. ||| Ajoute des images générées entre celles du jeu pour une image plus fluide.
Use FSR 3.1 frame generation ||| Utiliser la génération d'images FSR 3.1
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| Génération d'images par FSR 3.1 même quand celle de FSR 4 est proposée.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| Mise à l'échelle NVIDIA DLSS à la place de FSR. Cartes NVIDIA uniquement.
DLSS frame generation ||| Génération d'images DLSS
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| Génération d'images NVIDIA DLSS. Désactivé utilise celle d'AMD FSR. Cartes NVIDIA uniquement.
NVIDIA compatibility mode ||| Mode de compatibilité NVIDIA
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| Réglages nécessaires aux cartes NVIDIA. ReVIctory l'active de lui-même quand il trouve une carte NVIDIA.
Worker threads ||| Threads de travail
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| Sur combien de threads CPU le travail du jeu est réparti. Auto s'adapte à votre CPU.
In-place memory ||| Mémoire sur place
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Garde la mémoire du jeu sur place au lieu de la copier. Fenêtres + tampons est plus rapide mais peut planter sur certaines cartes.
GPU (exact name) ||| GPU (nom exact)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Quelle carte graphique fait tourner le jeu, sur un PC qui en a plusieurs. Vide laisse Windows choisir.
Fast path ||| Chemin rapide
ReVIctory's faster ways of sending work to the card. ||| Les moyens plus rapides de ReVIctory pour envoyer le travail à la carte.
Faster streaming ||| Streaming plus rapide
Loads the world's textures sooner. ||| Charge plus tôt les textures du monde.
Soft pages ||| Pages souples
Lets the game's memory grow as it needs it. ||| Laisse la mémoire du jeu grandir selon ses besoins.
GPU optimizations ||| Optimisations GPU
Faster shaders and fewer waits on the card. ||| Shaders plus rapides et moins d'attentes sur la carte.
Other ||| Autres
Button prompts ||| Icônes des boutons
Which buttons the game shows in its hints. ||| Les boutons que le jeu affiche dans ses indications.
Extra settings ||| Réglages supplémentaires
NAME=value settings with ; between them. They go over all the others. For testing. ||| Réglages NOM=valeur séparés par ;. Ils passent avant tous les autres. Pour les tests.
Skip intro movie ||| Passer la vidéo d'introduction
Skips the game's startup movie. Cutscenes still play. ||| Passe la vidéo de démarrage du jeu. Les cinématiques sont toujours jouées.
Prepare before each start ||| Préparer avant chaque démarrage
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Traduit les shaders et prépare les pipelines du jeu avant chaque démarrage. Démarrage plus lent, moins de saccades.
Write a log ||| Écrire un journal
Writes the play log in the logs folder. ||| Écrit le journal de jeu dans le dossier logs.
3840×2160 (4K, default) ||| 3840×2160 (4K, par défaut)
Native (monitor) ||| Native (écran)
Uncapped ||| Illimité
Game's own upscaler ||| Upscaler du jeu
Quality (1440p to 4K) ||| Qualité (1440p vers 4K)
Balanced (1270p to 4K) ||| Équilibré (1270p vers 4K)
Performance (1080p to 4K) ||| Performance (1080p vers 4K)
Ultra Performance (720p to 4K) ||| Ultra performance (720p vers 4K)
Native (100% native AA) ||| Native (AA natif à 100 %)
Windows + buffers ||| Fenêtres + tampons
Xbox (default) ||| Xbox (par défaut)
Off (FSR) ||| Désactivé (FSR)
Series S mode outputs 1920×1080 at most. ||| Le mode Series S sort au plus en 1920×1080.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, par défaut)
{0} (1920×1080 on Series S) ||| {0} (1920×1080 en Series S)
Native ||| Native
Autosave ||| Sauvegarde auto
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| Vos sauvegardes ont été copiées, puis la sauvegarde modifiée dans Save Garage a été chargée dans {0}.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Choisissez la sauvegarde à modifier. La prise en charge des sauvegardes PC par Save Garage est expérimentale : gardez la copie que SimpLoaderVI fait quand vous chargez la sauvegarde modifiée.
Could not install Save Garage: ||| Impossible d'installer Save Garage :
Could not open the saves in Save Garage: ||| Impossible d'ouvrir les sauvegardes dans Save Garage :
Could not remove Save Garage: ||| Impossible de supprimer Save Garage :
Could not start Save Garage: ||| Impossible de démarrer Save Garage :
Downloading Save Garage... ||| Téléchargement de Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Télécharge la dernière version de Save Garage pour Windows et vérifie sa signature et sa somme de contrôle avant de la décompresser.
Edit in Save Garage ||| Modifier dans Save Garage
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Expérimental. Transmet ces sauvegardes à Save Garage, vous laisse en choisir une et l'ouvre dans l'éditeur de votre navigateur. Vos sauvegardes ne sont pas modifiées.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Expérimental. Ramène dans ce runner la sauvegarde que vous avez modifiée et enregistrée dans Save Garage. Vos sauvegardes actuelles sont d'abord copiées.
GitHub's checksum of the package differs from the signed one. ||| la somme de contrôle GitHub du paquet diffère de celle qui est signée.
Handing the saves to Save Garage... ||| Transmission des sauvegardes à Save Garage...
Installed: version {0}. ||| Installé : version {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Elle devient un nouveau profil de sauvegarde ReVIctory, {0}, utilisé au prochain démarrage. Le profil d'origine reste tel quel.
Load edited save ||| Charger la sauvegarde modifiée
Load the save edited in Save Garage ({0}) into {1}? ||| Charger la sauvegarde modifiée dans Save Garage ({0}) dans {1} ?
Loading the edited save failed: ||| Le chargement de la sauvegarde modifiée a échoué :
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| Aucune sauvegarde transmise d'ici n'est ouverte dans Save Garage. Cliquez de nouveau sur Modifier dans Save Garage.
Not installed. ||| Non installé.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Seules les modifications enregistrées dans Save Garage sont incluses. Expérimental : Save Garage n'a pas encore été testé avec des sauvegardes PC.
Open Save Garage ||| Ouvrir Save Garage
Open in Save Garage ||| Ouvrir dans Save Garage
Open in it: {0} ({1}). ||| Ouverte dedans : {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Cliquez d'abord sur Modifier dans Save Garage sur la carte {0}, modifiez-y la sauvegarde et cliquez sur Enregistrer dans Save Garage. Puis revenez ici.
Project page ||| Page du projet
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| Retirer Save Garage de SimpLoaderVI ? Seul son dossier de programme est supprimé :
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Ses propres sauvegardes, téléchargements et copies dans %LOCALAPPDATA%\SaveGarage sont conservés.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Supprime le dossier de programme de Save Garage. Ses propres sauvegardes et copies dans %LOCALAPPDATA%\SaveGarage sont conservées.
Running. ||| En cours d'exécution.
Save Garage (experimental) ||| Save Garage (expérimental)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| Save Garage, de NotHGM, modifie les sauvegardes du mode histoire de GTA VI : argent, munitions, armes, garage, liste des 100 % et plus. C'est un programme séparé : Installer télécharge son paquet Windows officiel (environ 30 Mo) et le vérifie d'abord avec les sommes de contrôle signées de la version. Utilisez Modifier dans Save Garage sur une carte de sauvegardes ci-dessus pour y ouvrir les sauvegardes de ce runner. Sa prise en charge des sauvegardes PC est expérimentale et pas encore testée : gardez vos copies.
Save Garage did not make the edited save. ||| Save Garage n'a pas créé la sauvegarde modifiée.
Save Garage did not start. ||| Save Garage n'a pas démarré.
Save Garage found no story save it can open in these saves. ||| Save Garage n'a trouvé dans ces sauvegardes aucune sauvegarde d'histoire qu'il puisse ouvrir.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage n'est pas encore installé. Cliquez d'abord sur Installer sur la carte Save Garage.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage est en cours d'exécution. L'arrêter pour le mettre à jour ? Les modifications non enregistrées y seront perdues.
Save Garage is up to date ({0}). ||| Save Garage est à jour ({0}).
Save Garage's folder is a link, so it is not started. ||| Le dossier de Save Garage est un lien, il n'est donc pas démarré.
Starting Save Garage... ||| Démarrage de Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| Démarre Save Garage sur cet ordinateur uniquement et l'ouvre dans votre navigateur.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Arrête le Save Garage démarré par cette application. Il s'arrête aussi quand SimpLoaderVI se ferme.
The edited save is too large. ||| La sauvegarde modifiée est trop volumineuse.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Les sauvegardes actuelles sont d'abord copiées, pour que vous puissiez les récupérer avec Restaurer les sauvegardes précédentes.
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| Les sauvegardes de {0} ont changé après leur ouverture dans Save Garage, sans doute parce que le jeu a sauvegardé. Charger la sauvegarde modifiée remplace aussi ces sauvegardes plus récentes (elles sont d'abord copiées). La charger quand même ?
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} n'a pas encore de sauvegardes. Jouez jusqu'à ce que le jeu sauvegarde une fois, puis réessayez.
Uninstall ||| Désinstaller
untitled ||| sans titre
the newest release has no plain version number. ||| la dernière version n'a pas de numéro de version simple.
the newest release has no signed Windows package. ||| la dernière version n'a pas de paquet Windows signé.
the signed list does not name the Windows package. ||| la liste signée ne mentionne pas le paquet Windows.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| Une autre sauvegarde est ouverte dans Save Garage. La fermer et ouvrir celle-ci ? Les modifications non enregistrées y seront perdues.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage a besoin de son fichier de clés pour ouvrir ces sauvegardes. Dans la page Save Garage qui s'ouvre, choisissez Download the key file (ou Load the file myself), puis cliquez de nouveau sur Modifier dans Save Garage.
■  Stop Game ||| ■  Arrêter le jeu
Open Release ||| Ouvrir la version
Loader exited with code {0}. Programs it started separately may still be running. ||| Le loader s'est arrêté avec le code {0}. Les programmes qu'il a lancés séparément peuvent encore tourner.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Les nouvelles versions sont publiées en téléchargement de version.
{0} could not be loaded from this build, so headings use the interface font. ||| {0} n'a pas pu être chargée dans cette version, les titres utilisent donc la police de l'interface.
FSR 4 (experimental) ||| FSR 4 (expérimental)
Save Garage could not finish: ||| Save Garage n'a pas pu terminer :
Arguments cannot contain & | < > ^ or line breaks. ||| Les arguments ne peuvent pas contenir & | < > ^ ni de sauts de ligne.
A quote (") is not closed. ||| Un guillemet (") n'est pas fermé.
Too long (the limit is 4,096 characters). ||| Trop long (la limite est de 4 096 caractères).
Standalone program. Opens its repository on git.gtahub.st. ||| Programme autonome. Ouvre son dépôt sur git.gtahub.st.
Open site ↗ ||| Ouvrir le site ↗
Screen effects ||| Effets d'écran
Vignette ||| Vignettage
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Le vignettage propre à l'image. Désactivé le supprime. Activé correspond à celui du jeu. Nécessite un redémarrage.
Aim and speed vignette ||| Vignettage de visée et de vitesse
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Le vignettage plus sombre en visant ou en allant vite. Désactivé le supprime ; la mesure d'exposition reste alors telle quelle à ces moments. Activé correspond à celui du jeu. Nécessite un redémarrage.
Dark screen edges ||| Bords d'écran sombres
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| L'assombrissement en haut, en bas et sur les côtés. Désactivé le supprime. Activé correspond à celui du jeu. Nécessite un redémarrage.
Screen overlay ||| Superposition d'écran
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La texture plein écran par-dessus l'image. Désactivé la supprime. Activé correspond à celle du jeu. Nécessite un redémarrage.
Lens flare ||| Reflet d'objectif
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Reflet d'objectif. Désactivé le supprime. Modifie l'exécutable 1.0.2.1 ; les autres versions ne sont pas touchées. Activé correspond à celui du jeu. Nécessite un redémarrage.
Depth of field ||| Profondeur de champ
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Le flou de ce qui est plus proche ou plus loin que la mise au point. Désactivé le supprime. Activé correspond à celui du jeu. Nécessite un redémarrage.
ASPECT RATIO (Series X 1440p picture) ||| FORMAT D'IMAGE (image 1440p Series X)
Change folder ||| Changer de dossier
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Choisissez le dossier où se trouve darner.exe (le dossier avec l'exe du jeu). Rien n'est téléchargé.
No darner.exe is in that folder yet. Click Install to download it there. ||| Il n'y a pas encore de darner.exe dans ce dossier. Cliquez sur Installer pour l'y télécharger.
A file did not unpack completely: ||| Un fichier n'a pas été entièrement décompressé :
Installing {0} ||| Installation de {0}
Updating {0} ||| Mise à jour de {0}
kept ||| conservée
That backup is kept: it is never removed automatically. ||| Cette sauvegarde est conservée : elle n'est jamais supprimée automatiquement.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Cette sauvegarde n'est plus conservée : elle sera supprimée quand elle sera ancienne, comme les autres.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| La mise à jour de SimpLoaderVI v{0} vers v{1} ne s'est pas terminée : certains fichiers sont de chaque version. Remettre v{0} maintenant et redémarrer ?
The zip has a suspicious compression ratio: ||| Le zip a un taux de compression suspect :
The zip has no vicex.dll. ||| Le zip ne contient pas vicex.dll.
The zip has too many entries. ||| Le zip contient trop d'entrées.
The zip holds a link: ||| Le zip contient un lien :
The zip is too large once unpacked. ||| Le zip est trop volumineux une fois décompressé.
Unsafe path in the zip: ||| Chemin dangereux dans le zip :
Restore failed: ||| La restauration a échoué :
{0} finished. ||| {0} est terminé.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0} ne s'est pas terminé. Ouvrez SimpLoaderVI pour savoir pourquoi.
Copy support info ||| Copier les infos d'assistance
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Copie les versions et ce qui est installé pour un rapport de bug. Aucun nom, dossier ni sauvegarde n'est inclus.
Support info copied. Paste it into your bug report. ||| Infos d'assistance copiées. Collez-les dans votre rapport de bug.
The clipboard is busy. Try again. ||| Le presse-papiers est occupé. Réessayez.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Choisissez la sauvegarde à remettre. Vos sauvegardes actuelles sont d'abord sauvegardées, vous pouvez donc annuler. Conserver ou ne plus conserver marque une sauvegarde pour qu'elle ne soit jamais supprimée automatiquement.
Keep or stop keeping ||| Conserver ou ne plus conserver
The original backup is always kept. ||| La sauvegarde d'origine est toujours conservée.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {0} de la version {1} n'est pas le même fichier que lors du téléchargement précédent, il n'a donc pas été installé. La version a peut-être été remplacée : consultez sa page des versions.
Saves folder ||| Dossier des sauvegardes
Copy saves ||| Copier les sauvegardes
COPY SAVES TO ANOTHER RUNNER ||| COPIER LES SAUVEGARDES VERS UN AUTRE RUNNER
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| Les sauvegardes affichées par cette carte : Darner, les runners basés sur Victory (ils partagent un dossier de sauvegardes) ou ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| Les mods affichés par cette carte : Darner, les runners basés sur Victory (ils partagent un dossier de mods) ou ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| Le runner qui reçoit une copie de ces sauvegardes, pour que votre progression le suive.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Copie les sauvegardes ci-dessus dans le runner choisi. Ses propres sauvegardes sont d'abord sauvegardées, vous pouvez donc les restaurer. Ces sauvegardes-ci ne changent pas.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Copie les fichiers de mods choisis (.dll et autres) dans le dossier de mods de ce runner.
Copies a mod's folder into this runner's mods folder. ||| Copie le dossier d'un mod dans le dossier de mods de ce runner.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Supprime tous les mods de ce runner, y compris ceux désactivés. Le dossier de mods reste.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Décochez un mod pour le désactiver : il passe dans le dossier mods.disabled à côté du dossier de mods, et le runner ne le charge plus. Cochez-le pour le réactiver. Vous pouvez aussi déposer des fichiers et dossiers de mods sur cette carte pour les ajouter ; les originaux restent où ils sont.
{0} has no saves to copy yet. ||| {0} n'a pas encore de sauvegardes à copier.
the {0} save profile of ReVIctory ||| le profil de sauvegarde {0} de ReVIctory
Copy the saves of {0} into {1}? ||| Copier les sauvegardes de {0} dans {1} ?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| Les sauvegardes de {0} ont été copiées dans {1}. Celles qui s'y trouvaient sont sauvegardées.
Copying the saves failed: ||| La copie des sauvegardes a échoué :
There is already a mod called {0} in {1}. Remove one of them first. ||| Il y a déjà un mod nommé {0} dans {1}. Supprimez d'abord l'un des deux.
On: the runner loads it. Untick to turn it off. ||| Activé : le runner le charge. Décochez pour le désactiver.
Off: kept in mods.disabled. Tick to turn it on. ||| Désactivé : gardé dans mods.disabled. Cochez pour l'activer.
Mods: {0} on, {1} off. ||| Mods : {0} activés, {1} désactivés.
The first {0} are listed. ||| Les {0} premiers sont affichés.
The mod could not be moved: ||| Le mod n'a pas pu être déplacé :
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| Supprimer définitivement tous les mods de {0}, y compris ceux désactivés ? C'est irréversible.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| Des sauvegardes prêtes à l'emploi du dossier saves de github.com/isaac-btw/AmericasLauncher. Installer la sauvegarde sélectionnée place celle choisie dans Darner, les runners basés sur Victory ou ReVIctory (comme profil de sauvegarde à part). Vos sauvegardes actuelles sont copiées avant chaque installation (les 5 plus récentes sont gardées), vous pouvez donc en choisir une à restaurer. Les sauvegardes installées sont conservées : la carte des sauvegardes peut en recharger une comme sauvegarde par défaut d'un runner.
Move your settings ||| Transférer vos paramètres
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Exporter enregistre vos paramètres, options de lancement et loaders dans un fichier, pour un nouveau PC ou pour partager votre configuration. Les sauvegardes, mods et téléchargements n'y sont pas. Importer les reprend ; les dossiers qui n'existent pas sur ce PC restent tels quels.
Export settings... ||| Exporter les paramètres...
Import settings... ||| Importer les paramètres...
Export settings ||| Exporter les paramètres
Import settings ||| Importer les paramètres
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Enregistre vos paramètres, options de lancement et loaders dans un fichier .zip. Il contient les dossiers choisis, qui peuvent inclure votre nom d'utilisateur Windows : vérifiez-le avant de le partager.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Reprend les paramètres, options de lancement et loaders d'un fichier exporté, puis redémarre SimpLoaderVI.
SimpLoaderVI settings ||| Paramètres SimpLoaderVI
Settings exported to {0}. ||| Paramètres exportés vers {0}.
The settings could not be exported: ||| Les paramètres n'ont pas pu être exportés :
The settings could not be imported: ||| Les paramètres n'ont pas pu être importés :
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| Reprendre les paramètres, options de lancement et loaders de ce fichier ? SimpLoaderVI redémarre pour les utiliser.
Loaders in the file: {0}. ||| Loaders dans le fichier : {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| {0} pointent vers un programme absent de ce PC ; corrigez-les dans la page Loaders.
These folders are not on this PC, so the ones set here stay: ||| Ces dossiers n'existent pas sur ce PC, donc ceux définis ici restent :
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Paramètres importés. Fermez et relancez SimpLoaderVI pour tous les utiliser.
Launch from the tray menu ||| Lancer depuis le menu de la zone de notification
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Ajoute Lancer et le nom du runner au menu du clic droit de l'icône, pour le lancer sans ouvrir la fenêtre.
The tray menu launches nothing. ||| Le menu de la zone de notification ne lance rien.
Right-click the tray icon and choose Launch {0}. ||| Faites un clic droit sur l'icône et choisissez Lancer {0}.
Launch {0} ||| Lancer {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} n'est pas encore installé : installez-le ici, puis le menu de la zone de notification pourra le lancer.
Other runners ||| Autres runners
Other runners: Custom Runners and the runners built from source ||| Autres runners : runners personnalisés et runners compilés depuis les sources
YOUR GAME ||| VOTRE JEU
Restore previous build ||| Restaurer la version précédente
Show more ||| Afficher plus
Show less ||| Afficher moins
Shows the notes of the last five versions ||| Affiche les notes des cinq dernières versions
Shows only the newest version's notes ||| Affiche seulement les notes de la dernière version
Full release history on GitHub ||| Historique complet des versions sur GitHub
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Anciennement Nvidia - VIctory : renommé Darner, mais il fonctionne de la même façon. Idéal avec Nvidia. Installer télécharge le dernier darner.exe depuis les versions de Darner sur git.gtahub.st ; Lancer le jeu le démarre ; sa sortie s'affiche dans l'onglet Darner du panneau Activité.
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Ouvre le panneau Activité sur la sortie de ReVIctory (Ctrl+J).
Use ||| Utiliser
Puts this preset's arguments and variables in the boxes below ||| Place les arguments et variables de ce préréglage dans les champs ci-dessous
Save as preset… ||| Enregistrer comme préréglage…
Saves the selected runner's arguments and variables under a name ||| Enregistre les arguments et variables du lanceur sélectionné sous un nom
Deletes this preset ||| Supprime ce préréglage
Clean build files ||| Nettoyer les fichiers de compilation
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Supprime les fichiers restants de la compilation. Le runner continue de fonctionner ; sa prochaine compilation prend plus de temps.
Delete previous build ||| Supprimer la version précédente
Deletes the build kept for Restore previous build. ||| Supprime la version conservée pour Restaurer la version précédente.
Back up saves before updates ||| Sauvegarder les parties avant les mises à jour
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Avant la mise à jour d'un runner, ses parties sont copiées dans une sauvegarde, puis la copie est vérifiée. Si la sauvegarde échoue, la mise à jour s'arrête.
Drag to resize ||| Faites glisser pour redimensionner
Report a problem ||| Signaler un problème
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Ouvre un ticket GitHub avec ce journal. Les informations personnelles sont masquées et vous voyez tout avant l'envoi.
Open in its own window ||| Ouvrir dans sa propre fenêtre
Dock ||| Ancrer
Put the Activity panel back in the main window ||| Remet le panneau Activité dans la fenêtre principale
Using the preset {0}. ||| Préréglage {0} utilisé.
Save as preset ||| Enregistrer comme préréglage
Preset name ||| Nom du préréglage
A preset name can be at most {0} characters. ||| Un nom de préréglage peut comporter au plus {0} caractères.
Replace the preset {0}? ||| Remplacer le préréglage {0} ?
A runner can have at most {0} presets. Delete one first. ||| Un runner peut avoir au plus {0} préréglages. Supprimez-en un d'abord.
Saved the preset {0}. ||| Préréglage {0} enregistré.
Delete the preset {0}? ||| Supprimer le préréglage {0} ?
Deleted the preset {0}. ||| Préréglage {0} supprimé.
Before the first install ||| Avant la première installation
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} est fait par d'autres personnes, pas par SimpLoaderVI. Il est téléchargé depuis :
Nobody here checks its code. Install it only if you trust where it comes from. ||| Personne ici ne vérifie son code. Installez-le seulement si vous faites confiance à sa provenance.
Install {0}? ||| Installer {0} ?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Sauvegarde : il n'y a encore aucune partie à sauvegarder.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Parties sauvegardées et vérifiées avant la mise à jour ({0} titre(s)). Restaurez-les depuis la page Sauvegardes.
The saves could not be backed up, so the update was stopped: ||| Les parties n'ont pas pu être sauvegardées, la mise à jour a donc été arrêtée :
The saves could not be backed up, so {0} was not updated. ||| Les parties n'ont pas pu être sauvegardées, {0} n'a donc pas été mis à jour.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Si cela se reproduit, utilisez Signaler un problème en haut du panneau Activité. Vous voyez tout avant tout envoi.
Open GitHub issue ||| Ouvrir un ticket GitHub
Copy ||| Copier
The browser could not be opened. Use Copy and paste the text into a new issue. ||| Le navigateur n'a pas pu être ouvert. Utilisez Copier et collez le texte dans un nouveau ticket.
Copied ||| Copié
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Cela ouvre un nouveau ticket sur GitHub avec le texte ci-dessous. Les dossiers, noms d'utilisateur et d'ordinateur, adresses MAC et identifiants Steam sont masqués. Rien n'est envoyé avant que vous appuyiez sur Submit sur GitHub, et vous pouvez d'abord y modifier le texte.
Build files ||| Fichiers de compilation
No previous build ||| Aucune version précédente
Previous build ||| Version précédente
Delete {0}'s build files? ||| Supprimer les fichiers de compilation de {0} ?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| Le runner continue de fonctionner. Sa prochaine mise à jour ou compilation prend plus de temps, car ils sont recréés.
Could not delete {0}'s build files: {1} ||| Impossible de supprimer les fichiers de compilation de {0} : {1}
Could not delete {0}'s previous build: {1} ||| Impossible de supprimer la version précédente de {0} : {1}
{0}'s previous build ||| la version précédente de {0}
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Revient à la version d'avant la dernière mise à jour. La version actuelle est conservée, vous pouvez donc annuler de la même façon.
Go back to {0}'s previous build? ||| Revenir à la version précédente de {0} ?
The current build is kept in its place, so this can be undone the same way. ||| La version actuelle est conservée à sa place, vous pouvez donc annuler de la même façon.
Could not restore {0}'s previous build: {1} ||| Impossible de restaurer la version précédente de {0} : {1}
{0}: the previous build is back in use. ||| {0} : la version précédente est de nouveau utilisée.
PRESETS ||| PRÉRÉGLAGES
""";
}
