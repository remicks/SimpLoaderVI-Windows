// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Italian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ItData = """
# ---- sidebar and window
- New Update available ||| - Nuovo aggiornamento disponibile
Minimize ||| Riduci a icona
Maximize / Restore ||| Ingrandisci / Ripristina
Close ||| Chiudi
Github Page ||| Pagina GitHub
Home ||| Home
Launch ||| Avvio
Save ||| Salva
Mods ||| Mod
Port Status ||| Stato del porting
Runners ||| Runner
Settings ||| Impostazioni
Language ||| Lingua
A new launcher update is available ||| È disponibile un aggiornamento del launcher
Questions & Requests? ||| Domande e richieste?
Click here ||| Fai clic qui
# ---- launch page
Rename this runner ||| Rinomina questo runner
Launch options for this runner ||| Opzioni di avvio di questo runner
Runner Status ||| Stato del runner
Please select a runner ||| Seleziona un runner
Runner Settings ||| Impostazioni del runner
GPU: Off ||| GPU: disattivata
Console: N/A ||| Console: N/D
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Scegli la scheda grafica (AMD, Nvidia o disattivata). Se disattivata, le impostazioni consigliate non vengono applicate.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Fai clic per alternare Xbox Series X, Xbox Series S e OFF per questo runner.
↻  Update Source ||| ↻  Aggiorna sorgenti
Download or update the runner's source with git. Nothing is built or run. ||| Scarica o aggiorna il codice sorgente del runner con git. Non viene compilato né eseguito nulla.
Install / Update ||| Installa / Aggiorna
⚙  Build ||| ⚙  Compila
Build the source that is already downloaded. The source is not updated. ||| Compila il codice sorgente già scaricato, senza aggiornarlo.
▶  Launch Game ||| ▶  Avvia gioco
Emulator version: - ||| Versione emulatore: -
Emulator version: not installed ||| Versione emulatore: non installato
Emulator version: unknown ||| Versione emulatore: sconosciuta
Emulator version: {0} ||| Versione emulatore: {0}
Source: {0} · not built yet ||| Sorgenti: {0} · non ancora compilati
Source: {0} · built: {1} ||| Sorgenti: {0} · compilati: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La cartella e l'eseguibile del gioco non sono selezionati. Selezionali nelle Impostazioni.
Send ||| Invia
Git is unavailable ||| Git non è disponibile
Downloaded, not built ||| Scaricato, non compilato
Not installed ||| Non installato
Source newer than build ||| Sorgenti più recenti della compilazione
Up to date ||| Aggiornato
New update available ||| Nuovo aggiornamento disponibile
Could not check for updates ||| Impossibile verificare gli aggiornamenti
Best with Both ||| Ottimale con entrambe
Best with AMD ||| Ottimale con AMD
Best with Nvidia ||| Ottimale con Nvidia
Best with Unknown ||| GPU ottimale sconosciuta
Custom GitHub Repository ||| Repository GitHub personalizzato
Green: Runner is installed and up to date. ||| Verde: il runner è installato e aggiornato.
Red: Runner repository was deleted or is no longer working. ||| Rosso: il repository del runner è stato eliminato o non funziona più.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Giallo: nuovi sorgenti nel repository (Aggiorna sorgenti) oppure scaricati ma non ancora compilati (Compila).
Yellow: Runner is installed, but an update is available. ||| Giallo: il runner è installato, ma è disponibile un aggiornamento.
Black: Runner is not built yet. ||| Nero: il runner non è ancora compilato.
Black: Runner is not installed yet. ||| Nero: il runner non è ancora installato.
# ---- home
Welcome to Americas Launcher ||| Benvenuto in Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Installa un runner, scegli le impostazioni e avvia la tua copia del gioco. Il launcher è gratuito e lo sarà sempre.
Quick Play ||| Avvio rapido
Start setup ||| Avvia configurazione
Check Update ||| Verifica aggiornamenti
Build ||| Compila
Play ||| Gioca
Update ||| Aggiorna
Quick Play settings ||| Impostazioni di avvio rapido
Change Settings ||| Modifica impostazioni
New Setup ||| Nuova configurazione
Delete Setup ||| Elimina configurazione
Planned / Future Updates ||| Aggiornamenti previsti / futuri
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Nel tempo verranno aggiunte altre lingue al launcher (sono già disponibili inglese, russo, spagnolo, francese, turco, polacco, portoghese e cinese semplificato).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Verrà aggiunto il runner Kelvaroq. È ancora in fase di sviluppo e sarà aggiunto non appena verrà pubblicato.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Gli aggiornamenti dei runner saranno supportati e il launcher sarà mantenuto aggiornato di conseguenza.
Release Notes ||| Note di rilascio
Buy me a coffee ||| Offrimi un caffè
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verifica aggiornamenti, Compila, poi Gioca.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configura una sola volta: scegli un runner e le relative impostazioni. Poi basta verificare gli aggiornamenti, compilare e giocare.
Darner has nothing to build: Update downloads darner.exe. ||| Darner non richiede compilazione: Aggiorna scarica darner.exe.
Setup saved. Press Check Update. ||| Configurazione salvata. Premi Verifica aggiornamenti.
Checking... ||| Verifica in corso...
darner.exe is not downloaded yet. Press Update. ||| darner.exe non è ancora stato scaricato. Premi Aggiorna.
A new release is available ({0}). Press Update. ||| È disponibile una nuova versione ({0}). Premi Aggiorna.
A new release is available. Press Update. ||| È disponibile una nuova versione. Premi Aggiorna.
Up to date. ||| Aggiornato.
Not installed yet. Press Update to download it, then Build. ||| Non ancora installato. Premi Aggiorna per scaricarlo, poi Compila.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Questo runner personalizzato non ha ancora un URL GitHub. Usa l'ingranaggio > Modifica impostazioni.
Could not read the latest release. ||| Impossibile leggere l'ultima versione.
Could not check (offline or git missing). ||| Verifica non riuscita (offline o git mancante).
Could not check: {0} ||| Verifica non riuscita: {0}
Rename runner ||| Rinomina runner
Name for this Custom Runner: ||| Nome di questo runner personalizzato:
OK ||| OK
Cancel ||| Annulla
Next ||| Avanti
1. Choose the runner for Quick Play: ||| 1. Scegli il runner per l'avvio rapido:
Darner: DLSS settings ||| Darner: impostazioni DLSS
{0}: Custom Runner settings ||| {0}: impostazioni del runner personalizzato
{0}: Recommended settings & Launch options ||| {0}: impostazioni consigliate e opzioni di avvio
Save and finish setup ||| Salva e termina configurazione
Save and close ||| Salva e chiudi
Enter the GitHub URL of this Custom Runner first. ||| Inserisci prima l'URL GitHub di questo runner personalizzato.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Eliminare la configurazione di avvio rapido? I runner installati e le relative impostazioni saranno conservati.
Start a new setup? It replaces the current one. ||| Avviare una nuova configurazione? Sostituirà quella attuale.
# ---- nvidia page
  by TrustNo1-Coder |||   di TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Precedentemente Nvidia - VIctory: ora si chiama Darner, ma funziona allo stesso modo. Ottimale con Nvidia. Installa scarica l'ultimo darner.exe dalle versioni di Darner su git.gtahub.st; Gioca con Framegen lo avvia e mostra il registro qui sotto.
1. Get the runner ||| 1. Scarica il runner
Install ▾ ||| Installa ▾
Install last ||| Installa ultima versione
Downloads the newest darner.exe. ||| Scarica l'ultimo darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Installa ultima versione scarica l'ultimo darner.exe. Installa versione precedente consente di scegliere una versione meno recente. Entrambe chiedono dove salvarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Scegli una versione precedente di darner.exe se quella più recente non funziona.
Install an older version ||| Installa una versione precedente
Choose a release of darner.exe to download: ||| Scegli una versione di darner.exe da scaricare:
Loading releases... ||| Caricamento versioni...
Could not load the releases: {0} ||| Impossibile caricare le versioni: {0}
No releases with a darner.exe were found. ||| Nessuna versione contenente darner.exe trovata.
{0}  (installed) ||| {0}  (installata)
Install old ||| Installa versione precedente
Checks whether the runner has a newer release. ||| Verifica se è disponibile una versione più recente del runner.
2. Play ||| 2. Gioca
Play with Framegen ||| Gioca con Framegen
Starts the downloaded darner.exe. ||| Avvia il darner.exe scaricato.
Stop ||| Arresta
3. DLSS settings ||| 3. Impostazioni DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Le stesse impostazioni del menu F1 del gioco, salvate in darner-settings.txt (vengono modificate solo queste; il resto del file rimane invariato). Si applicano al prossimo avvio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Per modificare queste impostazioni, installa il runner Darner e avvia il gioco una volta. Il file delle impostazioni viene creato automaticamente all'avvio.
FRAME GEN TYPE ||| TIPO DI GENERAZIONE FOTOGRAMMI
FRAME RATE CAP ||| LIMITE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMMAGINE SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMMAGINE SERIES S (imposta la modalità DLSS)
DLSS MODEL ||| MODELLO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Una mod esterna a questo progetto: generazione fotogrammi DLSS su schede RTX 20 e 30.
FPS at the top ||| FPS in alto
Shows the frame rate at the top of the picture. ||| Mostra gli FPS nella parte superiore dell'immagine.
Stats panel (F3) ||| Pannello statistiche (F3)
The stats panel in the game. ||| Il pannello delle statistiche nel gioco.
Fullscreen (no border) ||| Schermo intero (senza bordi)
Mouse capture ||| Cattura del mouse
Mouse and keyboard ||| Mouse e tastiera
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Consente di giocare con mouse e tastiera (F1 > KEY BINDINGS nel gioco per modificare i tasti).
Keybinds ||| Assegnazione tasti
Preload shaders (next start only) ||| Precarica shader (solo al prossimo avvio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Compila tutti gli shader prima dell'avvio del gioco: può richiedere molto tempo. Viene eseguito una sola volta, al prossimo avvio con Framegen.
Other settings ||| Altre impostazioni
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Le altre opzioni del menu F1 del gioco: regolazioni grafiche, comandi e opzioni prestazionali. Si salvano con lo stesso pulsante Salva.
Save settings ||| Salva impostazioni
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Suggerimento: una volta nel gioco, premi F1 per aprire il menu delle impostazioni del gioco (DLSS, generazione fotogrammi, limite FPS e altro).
Log ||| Registro
Installed: {0} (release {1}) ||| Installato: {0} (versione {1})
Installed: {0} ||| Installato: {0}
Not installed yet. Click Install. ||| Non ancora installato. Fai clic su Installa.
Downloading darner.exe... ||| Download di darner.exe...
Downloading darner.exe... {n0}% ||| Download di darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Download di darner.exe... {n0} MB
Install failed: {0} ||| Installazione non riuscita: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Ultima versione: {0}. La versione installata è sconosciuta: fai clic su Installa per aggiornare.
Up to date (release {0}). ||| Aggiornato (versione {0}).
An update is available ({0} -> {1}). Click Install to update. ||| È disponibile un aggiornamento ({0} -> {1}). Fai clic su Installa per aggiornare.
Could not check (offline?). ||| Verifica non riuscita (offline?).
Loaded from {0} ||| Caricato da {0}
Saved. Applies at the next start of darner.exe. ||| Salvato. Si applica al prossimo avvio di darner.exe.
Could not save: {0} ||| Impossibile salvare: {0}
Choose the folder with your game files and exe ||| Scegli la cartella contenente i file e l'eseguibile del gioco
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe deve essere scaricato nella cartella contenente i file e l'eseguibile del gioco (la cartella che contiene game_scarlett_master.exe).
Next, choose that folder. ||| Ora seleziona quella cartella.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Comandi predefiniti di mouse e tastiera (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Attiva "Mouse e tastiera" e salva. Nel gioco, premi F1 > Key bindings (mouse and keyboard) per modificare i tasti. Vengono salvati in bindings.ini in {0}.
Sensitivity ||| Sensibilità
Move up ||| Avanti
Move down ||| Indietro
Move left ||| Sposta a sinistra
Move right ||| Sposta a destra
Right trigger (RT) ||| Grilletto destro (RT)
Left trigger (LT) ||| Grilletto sinistro (LT)
Left bumper (LB) ||| Dorsale sinistro (LB)
Right bumper (RB) ||| Dorsale destro (RB)
Left stick click (LS) ||| Pressione stick sinistro (LS)
Right stick click (RS) ||| Pressione stick destro (RS)
Menu ||| Menu
View ||| Visualizza
D-pad up ||| Croce direzionale su
D-pad down ||| Croce direzionale giù
D-pad left ||| Croce direzionale sinistra
D-pad right ||| Croce direzionale destra
# ---- port status
Data is fetched live from  ||| I dati vengono recuperati in tempo reale da 
Loading... ||| Caricamento...
Refresh ||| Aggiorna
Overall progress · closest effort to playable ||| Avanzamento complessivo · progetto più vicino alla giocabilità
Top 3 avg: --% ||| Media primi 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media primi 3: {0}% · Raggiunto: {1}
Story progress ||| Avanzamento storia
Rendering ||| Rendering
Performance ||| Prestazioni
Stability ||| Stabilità
What changed ||| Novità
Click any runner to open its GitHub repository in your browser. ||| Fai clic su un runner per aprire il relativo repository GitHub nel browser.
Open GitHub ↗ ||| Apri GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programma autonomo. Apre il relativo repository GitHub.
Report a test ||| Segnala un test
Failed to load: {0} ||| Caricamento non riuscito: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tutti i runner basati su Victory supportano questa pagina.
Save folder ||| Cartella salvataggi
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Individuata automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. L'ID del titolo varia da computer a computer, quindi il launcher lo individua automaticamente. Se ce ne sono più di uno, puoi scegliere quale titolo usare.
Open save folder ||| Apri cartella salvataggi
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nessuna cartella salvataggi. Installa il runner Darner e avvia il gioco una volta; la cartella viene creata automaticamente.
Only works with the Darner based runner. ||| Funziona solo con il runner basato su Darner.
Mods folder ||| Cartella mod
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Il launcher la crea se non esiste. Il runner carica tutti i file .dll presenti al prossimo avvio. La cartella non può essere modificata qui.
Open mods folder ||| Apri cartella mod
No mods are installed. ||| Nessuna mod installata.
Installed in the mods folder: {0} ||| Installati nella cartella mod: {0}
The mods folder could not be created: {0} ||| Impossibile creare la cartella mod: {0}
Open folder ||| Apri cartella
Could not open the folder: {0} ||| Impossibile aprire la cartella: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la cartella del gioco, il percorso dell'eseguibile, l'archiviazione e gli aggiornamenti del launcher.
Check for Updates ||| Verifica aggiornamenti
Auto Update: OFF ||| Aggiornamento automatico: OFF
Auto Update: ON ||| Aggiornamento automatico: ON
Current version ||| Versione attuale
Current version: v{0} ||| Versione attuale: v{0}
Update Now ||| Aggiorna ora
Game Folder ||| Cartella del gioco
Select Game Folder ||| Seleziona cartella del gioco
Game Executable ||| Eseguibile del gioco
Select Game Exe ||| Seleziona eseguibile del gioco
Custom Runners ||| Runner personalizzati
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tre slot per i tuoi runner. Inserisci l'URL del repository GitHub senza .git alla fine. Esempio: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Impostazioni consigliate e opzioni di avvio
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Le impostazioni consigliate dal progetto di ciascun runner (scegli la GPU nella schermata Avvio) e i tuoi argomenti e variabili aggiuntivi. I tuoi hanno la precedenza.
Recommended settings ||| Impostazioni consigliate
Recommended settings: ON ||| Impostazioni consigliate: ON
Recommended settings: OFF ||| Impostazioni consigliate: OFF
Launch options ||| Opzioni di avvio
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGOMENTI AGGIUNTIVI
Added after the runner's own arguments, e.g. --console series-s ||| Aggiunti dopo gli argomenti del runner, ad es. --console series-s
ENVIRONMENT VARIABLES ||| VARIABILI D'AMBIENTE
Name ||| Nome
Value ||| Valore
Remove ||| Rimuovi
None yet. Add one, or paste a list of NAME=value lines. ||| Nessuna variabile. Aggiungine una o incolla un elenco di righe NAME=value.
+ Add ||| + Aggiungi
Add a variable ||| Aggiungi una variabile
Paste list ||| Incolla elenco
Add NAME=value lines from the clipboard ||| Aggiungi righe NAME=value dagli appunti
Copy list ||| Copia elenco
Copy these variables as NAME=value lines ||| Copia queste variabili come righe NAME=value
Remove all ||| Rimuovi tutte
Remove every variable for this runner ||| Rimuovi tutte le variabili di questo runner
Storage & Cache ||| Archiviazione e cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runner installati, cache di pipeline e shader e cartelle personalizzate. Cool Start ripristina tutto.
Cool Start (Reset) ||| Cool Start (Ripristino)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Elimina tutti i runner, la cache e i file locali di Americas Launcher per ricominciare da zero
Refresh Sizes ||| Aggiorna dimensioni
Custom Directories ||| Cartelle personalizzate
Runners Folder ||| Cartella runner
Browse... ||| Sfoglia...
Reset ||| Ripristina
Pipeline Cache ||| Cache pipeline
Pipeline / Shader Cache ||| Cache pipeline / shader
Delete Cache ||| Elimina cache
Installed Runners ||| Runner installati
Delete ||| Elimina
Review Before Build: OFF ||| Revisione prima della compilazione: OFF
Review Before Build: ON ||| Revisione prima della compilazione: ON
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Installa / Aggiorna in Aggiorna sorgenti (scarica il runner con git, senza compilare o eseguire nulla) e Compila (compila i sorgenti scaricati senza aggiornarli), per consentire la revisione del nuovo codice prima della compilazione.
Select Custom Runners Directory ||| Seleziona cartella dei runner personalizzati
Select Custom Pipeline / Shader Cache Directory ||| Seleziona cartella personalizzata della cache pipeline / shader
Select the game folder ||| Seleziona la cartella del gioco
Select the game exe (Game.exe) ||| Seleziona l'eseguibile del gioco (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Le impostazioni consigliate sono disattivate per Darner (il runner gestisce le proprie impostazioni).
GPU is set to Off — recommended settings are disabled. ||| GPU impostata su Off — impostazioni consigliate disattivate.
This runner has no recommended settings. ||| Questo runner non ha impostazioni consigliate.
Arguments: {0} ||| Argomenti: {0}
Environment variables: none. ||| Variabili d'ambiente: nessuna.
Environment variables: ||| Variabili d'ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Nessun runner installato. Installane uno dalla pagina Avvio.
Nothing to paste: copy lines like NAME=value first. ||| Nulla da incollare: copia prima righe come NAME=value.
Nothing to copy yet. ||| Nulla da copiare.
Copied {n0} variable(s) to the clipboard. ||| Copiate {n0} variabili negli appunti.
Could not copy: {0} ||| Impossibile copiare: {0}
Not saved: {0} ||| Non salvato: {0}
Saved. No launch options. It starts normally. ||| Salvato. Nessuna opzione di avvio. Avvio normale.
No launch options. It starts normally. ||| Nessuna opzione di avvio. Avvio normale.
Saved. {n0} variable(s), arguments: {1}. ||| Salvato. {n0} variabili, argomenti: {1}.
Saved. {n0} variable(s). ||| Salvato. {n0} variabili.
{n0} variable(s), arguments: {1}. ||| {n0} variabili, argomenti: {1}.
{n0} variable(s). ||| {n0} variabili.
Add a name. ||| Aggiungi un nome.
A name cannot contain =. ||| Un nome non può contenere =.
This name is already in a row above. ||| Questo nome è già presente in una riga precedente.
# ---- launcher update
Checking for updates... ||| Ricerca aggiornamenti...
No releases published yet (current: v{0}). ||| Nessuna versione ancora pubblicata (attuale: v{0}).
Update available: {0} (current: v{1}). ||| Aggiornamento disponibile: {0} (attuale: v{1}).
You are up to date (v{0}). ||| Il launcher è aggiornato (v{0}).
Latest release: {0} (current: v{1}). ||| Ultima versione: {0} (attuale: v{1}).
Could not check for updates: {0} ||| Impossibile verificare gli aggiornamenti: {0}
Update failed: {0} ||| Aggiornamento non riuscito: {0}
Update {0} found, but its download is not ready yet. ||| Aggiornamento {0} trovato, ma il download non è ancora disponibile.
Updating to {0}... the launcher restarts by itself. ||| Aggiornamento a {0}... il launcher si riavvia automaticamente.
Updating to {0}: {1} ||| Aggiornamento a {0}: {1}
Auto Update failed: {0} ||| Aggiornamento automatico non riuscito: {0}
Downloading update... ||| Download aggiornamento...
Extracting update... ||| Estrazione aggiornamento...
Restarting launcher... ||| Riavvio del launcher...
Downloading update... {0}% ||| Download aggiornamento... {0}%
Checking the download... ||| Verifica del download...
Installing update... ||| Installazione aggiornamento...
Restore previous version ||| Ripristina la versione precedente
Puts back the version you had before the last update and restarts. ||| Rimette la versione che avevi prima dell'ultimo aggiornamento e riavvia.
Restore v{0} ||| Ripristina v{0}
Updated from v{0} to v{1}. ||| Aggiornato da v{0} a v{1}.
Updated to v{0}. ||| Aggiornato a v{0}.
Put SimpLoaderVI v{0} back and restart? ||| Rimettere SimpLoaderVI v{0} e riavviare?
Restore failed: {0} ||| Ripristino non riuscito: {0}
Install SimpLoaderVI {0} now? ||| Installare SimpLoaderVI {0} ora?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI scarica e controlla il programma di installazione, si chiude, lo installa in silenzio e si riapre.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI scarica e controlla l'aggiornamento, sostituisce i suoi file di programma e si riavvia. La versione attuale viene conservata per poterla ripristinare.
Your settings, loaders, saves and mods are not changed. ||| Impostazioni, loader, salvataggi e mod non vengono modificati.
Update SimpLoaderVI ||| Aggiorna SimpLoaderVI
Updating SimpLoaderVI ||| L'aggiornamento di SimpLoaderVI
Restoring the previous version ||| Il ripristino della versione precedente
Updating to {0}... SimpLoaderVI restarts by itself. ||| Aggiornamento a {0}... SimpLoaderVI si riavvia da solo.
it took too long. Nothing was installed. ||| ci è voluto troppo tempo. Non è stato installato nulla.
GitHub did not answer in time. ||| GitHub non ha risposto in tempo.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Aggiornamento disponibile: {0} (attuale: v{1}). Il download non è ancora pronto.
Checking the release checksums... ||| Controllo dei checksum della release...
Unpacking the update... ||| Estrazione dell'aggiornamento...
Starting the installer... ||| Avvio del programma di installazione...
GitHub is limiting update checks right now. Try again later. ||| GitHub sta limitando i controlli degli aggiornamenti. Riprova più tardi.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Questa copia di SimpLoaderVI non può aggiornarsi da sola. Scarica la nuova versione dalla pagina della release.
# ---- dialogs
Error ||| Errore
Cool Start (Clean Reset) ||| Cool Start (Ripristino completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminerà tutti i runner installati (Victory / XCL), la cache pipeline/shader e ripristinerà i file locali di Americas Launcher.
Are you sure you want to start fresh? ||| Vuoi davvero ricominciare da zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completato. Tutti i runner e i file locali sono stati ripristinati.
Cool Start failed: {0} ||| Cool Start non riuscito: {0}
Remove all {n0} environment variable(s) for {1}? ||| Rimuovere tutte le {n0} variabili d'ambiente di {1}?
Remove all variables ||| Rimuovi tutte le variabili
Failed to delete pipeline cache: {0} ||| Impossibile eliminare la cache pipeline: {0}
Failed to delete {0}: {1} ||| Impossibile eliminare {0}: {1}
No GitHub URL is set for this runner yet. ||| Nessun URL GitHub impostato per questo runner.
Could not open browser: {0} ||| Impossibile aprire il browser: {0}
Before you launch ||| Prima di avviare
Before the game starts: ||| Prima dell'avvio del gioco:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • L'opzione Pipeline non esiste più. Il gioco popola la cache mentre giochi. Al secondo o terzo avvio le pipeline saranno compilate.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • L'opzione Xbox Series S / X non funziona con alcuni runner. In caso di schermata nera o arresto anomalo, prova l'altra versione di Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Si consiglia di utilizzare le impostazioni consigliate di ciascun runner. Puoi consultarle e scoprirne la funzione nelle Impostazioni.
What limits FPS (F2) ||| Cosa limita gli FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una riga in alto indica cosa limita gli FPS (scheda grafica, CPU, shader ancora in compilazione) e cosa può aiutare. F2 la attiva o disattiva durante il gioco.
Controls ||| Comandi
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicazioni del controller, o della tastiera quando mouse e tastiera sono attivi. Gamepad, DualSense: solo controller. Keyboard: il gioco rileva sempre tastiera e mouse.
Vehicle auto-center ||| Ricentraggio automatico nei veicoli
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| On: il gioco riporta la telecamera dietro il veicolo che guidi. Off: la telecamera rimane nella posizione scelta.
English keyboard ||| Tastiera inglese
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| On: nella finestra del gioco viene utilizzato il layout di tastiera inglese, per evitare che un altro metodo di input intercetti i tasti.
GPU (part of its name) ||| GPU (parte del nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Scheda grafica utilizzata dal gioco su un PC con più GPU. Auto lascia scegliere Windows e il gioco.
Frame gen paused in movies ||| Generazione fotogrammi in pausa nei filmati
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| On: la generazione fotogrammi viene sospesa durante i filmati. Nel mondo di gioco viene elaborato un filmato quasi a ogni fotogramma, quindi On potrebbe lasciare la generazione sempre disattivata.
Force 3x on RTX 40 (mod) ||| Forza 3x su RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generazione fotogrammi DLSS 3x tramite MFG Unlocker (una mod). Le RTX 40 non hanno flip metering: la cadenza è meno uniforme rispetto a 2x. Se la scheda ne produce meno, rimane 2x. Si applica al prossimo avvio.
Light estimate ||| Stima illuminazione
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Illuminazione approssimata delle zone normalmente illuminate dal ray tracing del gioco, senza utilizzarlo. Valori più alti schiariscono le ombre. Off: nessuna stima, quindi stanze e ombre più scure.
Gray shadow lift ||| Schiarimento grigio delle ombre
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Schiarisce i pixel scuri della scena prima dell'interfaccia. 0% disattiva, 100% applica lo schiarimento massimo. Si applica in tempo reale e si salva senza riavvio.
Neutral probe light ||| Illuminazione neutra delle sonde
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| On: luce grigia neutra dove manca la stima dell'illuminazione, al posto di una dominante cromatica. Nessun effetto con ray tracing attivo o stima disattivata.
Reflection estimate ||| Stima riflessi
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| On: i riflessi utilizzano un'approssimazione di ciò che dovrebbero mostrare, anziché il cielo. Può produrre colori insoliti: disattiva se i riflessi non sono corretti.
Fog cap ||| Limite luminosità nebbia
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Luminosità massima di nebbia e foschia. Valori inferiori evitano che la nebbia sia troppo luminosa. None: come generata dal gioco.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Ray tracing del gioco: illuminazione, ombre e riflessi. Qualità migliore, ma prestazioni inferiori e maggiore uso di memoria video. Off: sostituito dalla stima dell'illuminazione.
Water light ||| Illuminazione acqua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| On: l'acqua riceve l'illuminazione in base alla propria profondità. Off: acqua più scura e blu, prestazioni leggermente migliori.
Face relocation and heat haze ||| Riposizionamento volti e distorsione termica
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: vengono saltate due fasi del gioco, il riposizionamento dei volti e la distorsione termica. Più veloce; su alcune schede causavano artefatti. Run: il gioco esegue entrambe.
Repainted textures ||| Texture ridisegnate
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Frequenza di controllo delle texture che il gioco ridisegna senza segnalarlo. Controlli più frequenti mostrano prima le modifiche, ma richiedono più tempo. Off: controlli normali.
Early depth test ||| Test di profondità anticipato
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| On: i pixel nascosti dietro altri vengono scartati prima di essere colorati, come su console. Più veloce. Off solo per test.
Skip big copy-backs ||| Salta copie di ritorno di grandi dimensioni
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| On: i dati scritti dagli shader nei buffer di grandi dimensioni restano sulla GPU, senza essere ricopiati sul PC a ogni fotogramma. Più veloce. Off solo per verificare parti mancanti dell'immagine.
Soft views (no cut freezes) ||| Viste software (senza blocchi nei cambi scena)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| On: la memoria mappata due volte dal gioco viene mantenuta come copie, anziché come viste di Windows, che causavano blocchi nei cambi scena.
Texture no wait ||| Texture senza attesa
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| On: una texture ancora in caricamento viene mostrata con i dati disponibili, senza attendere. Meno blocchi, ma texture temporaneamente sfocate.
Relay (speed, triangles) ||| Relay (velocità, triangoli)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Invia il rendering del gioco alla GPU da un thread del runner. Livelli più alti sono più veloci, ma possono mostrare triangoli difettosi su alcuni PC: riduci il livello se accade.
Card steps ||| Operazioni sulla GPU
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Le operazioni che attendevano la GPU sulla CPU vengono eseguite in ordine sulla GPU. Livelli più alti sono più veloci: riducili in caso di artefatti.
Constants after placed copies ||| Costanti dopo copie posizionate
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| On: un riempimento che legge i dati appena scritti da una copia li recupera dalla GPU senza attendere. Più veloce su alcuni PC.
Narrow GPU barriers ||| Barriere GPU mirate
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| On: le attese tra operazioni GPU riguardano solo le risorse utilizzate, non tutte. Può essere più veloce. Sperimentale: disattiva in caso di artefatti.
Indirect batch ||| Batch indiretto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Le operazioni di disegno calcolate dalla GPU vengono inviate in batch. Livelli più alti raggruppano più operazioni: più veloce. Riduci il livello se scompaiono parti dell'immagine.
Card compares from (KB) ||| Confronti su GPU da (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Dimensione minima del buffer di gioco controllato per modifiche sulla GPU anziché sulla CPU. Con 64 vengono controllati più buffer: meno tempo CPU, più memoria GPU.
Constants heap in place ||| Heap delle costanti in loco
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| On: il piccolo heap grafico del gioco risiede direttamente nella memoria GPU, senza copie. Sperimentale: disattiva in caso di artefatti.
Thin lists ||| Liste leggere
Video memory limit ||| Limite memoria video
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria video utilizzata dal gioco, lasciando spazio ad altri programmi. Valore in MB, minimo 2048. Vuoto: budget di Windows.
Clear shader cache ||| Svuota cache shader
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| On: elimina gli shader tradotti all'avvio, affinché vengano ricompilati. Usa questa opzione se un aggiornamento causa artefatti.
Preload shaders ||| Precarica shader
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| On: compila tutti gli shader prima dell'avvio del gioco. Meno scatti in seguito, ma una lunga attesa iniziale.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| On: le chiamate di disegno del gioco vengono registrate sui thread del runner. Di solito più veloce. La generazione fotogrammi richiede questa opzione o l'invio asincrono.
Join parts ||| Unisci parti
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Numero di parti del lavoro del gioco inviate alla GPU come una sola. Con 8 vengono inviati meno blocchi, più grandi: meno tempo CPU.
Async submit (frame gen without thin) ||| Invio asincrono (generazione fotogrammi senza liste leggere)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| On: il lavoro destinato alla GPU viene inviato in ordine da un thread del runner. Consente la generazione fotogrammi con le liste leggere disattivate.
Controls and display ||| Comandi e schermo
Frame generation ||| Generazione fotogrammi
Performance (advanced) ||| Prestazioni (avanzate)
Picture ||| Immagine
Hardware ray tracing ||| Ray tracing hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| I raggi del gioco vengono elaborati dai core ray tracing della GPU. Sperimentale: sostituisce il ray tracing sopra indicato, non si usa insieme a esso. Gli shader ray tracing vengono tradotti nuovamente.
More options ||| Altre opzioni
Delete darner.exe in folder ||| Elimina darner.exe dalla cartella
Deletes the darner.exe in the folder you chose. ||| Elimina darner.exe dalla cartella selezionata.
Stop the game before deleting darner.exe. ||| Arresta il gioco prima di eliminare darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Nessun darner.exe da eliminare. Installa prima il runner.
Could not delete darner.exe: {0} ||| Impossibile eliminare darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizzato 1
2. Custom Runner 2 ||| 2. Runner personalizzato 2
3. Custom Runner 3 ||| 3. Runner personalizzato 3
1. Get FoxHound ||| 1. Scarica FoxHound
1080p to 1440p ||| Da 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Bilanciato)
1280x720 (Quality) ||| 1280x720 (Qualità)
2. Game Settings ||| 2. Impostazioni gioco
3. Settings ||| 3. Impostazioni
30 (the game) ||| 30 (del gioco)
640x360 (Ultra Performance, fastest) ||| 640x360 (Prestazioni ultra, più veloce)
6x (most) ||| 6x (massimo)
960x540 (Performance) ||| 960x540 (Prestazioni)
Auto ||| Automatico
Auto (by mode) ||| Automatico (in base alla modalità)
Balanced ||| Bilanciato
DARK AREAS (number, e.g. 0.8) ||| ZONE SCURE (numero, ad es. 0.8)
DISPLAY ||| SCHERMO
DLAA (native) ||| DLAA (nativo)
Default ||| Predefinito
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Scarica foxhound-windows-x64.zip dall'ultima versione e lo estrae.
FSR 3 (older cards) ||| FSR 3 (schede meno recenti)
Full (default) ||| Completa (predefinita)
Half ||| Metà
High ||| Alta
Install ||| Installa
LOG (e.g. warn) ||| REGISTRO (ad es. warn)
Launch Game ||| Avvia gioco
Low ||| Bassa
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Richiede un riavvio. Le schermate di caricamento e la grafica dei menu rimangono a piena risoluzione con qualsiasi impostazione.
None ||| Nessuno
Off ||| Disattivato
Open FoxHound ||| Apri FoxHound
PROCESS PRIORITY ||| PRIORITÀ PROCESSO
PROFILE ||| PROFILO
Quality ||| Qualità
RESOLUTION ||| RISOLUZIONE
Releases page ||| Pagina delle versioni
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funziona autonomamente. Installa scarica lo ZIP di FoxHound e lo estrae; Apri FoxHound avvia Foxhound.exe, che dispone di una propria finestra delle impostazioni (premi F1 nel gioco per le relative impostazioni).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARTELLA STREAMLINE (per DLSS; bin\x64 dell'SDK Streamline di NVIDIA)
Series S (faster) ||| Series S (più veloce)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Avvia Foxhound.exe. Le relative impostazioni (risoluzione, DLSS, cartelle...) sono nella sua finestra.
TEXTURE LOADING ||| CARICAMENTO TEXTURE
TEXTURE QUALITY (lower uses less video memory) ||| QUALITÀ TEXTURE (valori inferiori usano meno memoria video)
Ultra Performance ||| Prestazioni ultra
VRAM LIMIT (GB, or auto) ||| LIMITE VRAM (GB, o auto)
WATER (value from launcher.ini) ||| ACQUA (valore da launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Scritto così com'è. Usa il valore già presente in launcher.ini.
Americas Launcher crashed ||| Americas Launcher si è arrestato in modo anomalo
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Attiva "Mouse e tastiera" e salva. Nel gioco, premi F1 > Key bindings (mouse and keyboard) per modificare i tasti.
Could not save: ||| Impossibile salvare:
Downloading FoxHound... ||| Download di FoxHound...
Game exe (game_scarlett_master.exe) ||| Eseguibile gioco (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Avvia prima Foxhound.exe una volta: verrà creato il file delle impostazioni.
Saved. FoxHound uses them the next time it starts. ||| Salvato. FoxHound utilizzerà le impostazioni al prossimo avvio.
Streamline folder (bin\x64) ||| Cartella Streamline (bin\x64)
Unpacking... ||| Estrazione...
The mods folder could not be created: ||| Impossibile creare la cartella mod:
Could not check: ||| Verifica non riuscita:
Custom Runner ||| Runner personalizzato
Auto Update failed: ||| Aggiornamento automatico non riuscito:
Could not check for updates: ||| Impossibile verificare gli aggiornamenti:
Failed to load: ||| Caricamento non riuscito:
Install failed: ||| Installazione non riuscita:
Loaded from ||| Caricato da
Update failed: ||| Aggiornamento non riuscito:
Custom Runner 1 ||| Runner personalizzato 1
Custom Runner 2 ||| Runner personalizzato 2
Custom Runner 3 ||| Runner personalizzato 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Precompilato: Installa ultima versione o Installa versione precedente scarica leila.exe. Non viene compilato nulla.
Could not load the FoxHound releases: {0} ||| Impossibile caricare le versioni di FoxHound: {0}
(experimental) ||| (sperimentale)
(installed) ||| (installata)
No releases with a foxhound zip were found. ||| Nessuna versione contenente uno ZIP di FoxHound trovata.
Choose a FoxHound release to download: ||| Scegli una versione di FoxHound da scaricare:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| Installa ultima versione scarica l'ultima versione stabile di FoxHound. Installa versione precedente consente di scegliere qualsiasi versione, incluse quelle sperimentali.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Scarica l'ultimo foxhound-windows-x64.zip stabile. Le versioni sperimentali non vengono utilizzate.
Pick any FoxHound release, including experimental ones. ||| Scegli qualsiasi versione di FoxHound, incluse quelle sperimentali.
Darner Save ||| Salvataggi Darner
VIctory Based Runners Save ||| Salvataggi runner basati su VIctory
Darner Mods ||| Mod Darner
VIctory Based Runners Mods ||| Mod runner basati su VIctory
Works with the Victory based runners. ||| Funziona con i runner basati su Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nessuna cartella salvataggi. Avvia un runner basato su Victory una volta; la cartella viene creata automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Individuata automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. L'ID del titolo varia da computer a computer, quindi il launcher lo individua automaticamente. Se ce ne sono più di uno, puoi scegliere quale titolo usare.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Il launcher la crea se non esiste. La cartella non può essere modificata qui.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Mostra o nascondi la navigazione (Ctrl+B)
Cancel download ||| Annulla download
Stop the download that is running ||| Interrompe il download in corso
Activity ||| Attività
Toggle activity panel (Ctrl+J) ||| Mostra o nascondi il pannello attività (Ctrl+J)
Hide activity ||| Nascondi attività
Close activity ||| Chiudi attività
Local loaders and runners ||| Loader locali e runner
Local Loaders ||| Loader locali
Saves ||| Salvataggi
Sources ||| Sorgenti
A launcher update is available ||| È disponibile un aggiornamento del launcher
Based on Americas Launcher ||| Basato su Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Aggiungi file .bat, .cmd o .exe già presenti sul PC. Aggiungi solo file affidabili: vengono eseguiti con i tuoi permessi attuali.
Add Loader ||| Aggiungi loader
_Name ||| _Nome
_Loader file ||| _File del loader
_Working folder (optional) ||| _Cartella di lavoro (facoltativa)
Leave blank to use the loader's folder. ||| Lascia vuoto per usare la cartella del loader.
_Arguments (one per line) ||| _Argomenti (uno per riga)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Inserisci ogni argomento su una riga, senza virgolette. Gli spazi in una riga restano uniti. Le righe vuote vengono ignorate. I file batch accettano solo valori semplici: niente virgolette, %, !, ^, &, |, < o >.
Show console window (for console programs and scripts) ||| Mostra la finestra della console (per programmi console e script)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Salva le modifiche prima di avviare. Rimuovere un loader rimuove solo questa voce salvata; i suoi file restano sul disco.
No loaders yet. Choose Add Loader to get started. ||| Ancora nessun loader. Scegli Aggiungi loader per iniziare.
Save Loader ||| Salva loader
Save and launch ||| Salva e avvia
Saves any changes to this loader, then starts it. ||| Salva le modifiche a questo loader, poi lo avvia.
Stop Loader ||| Ferma loader
Remove Entry ||| Rimuovi voce
Remove loader entry ||| Rimuovi la voce del loader
Edit settings or launch this saved loader. ||| Modifica le impostazioni o avvia questo loader salvato.
Discard the unsaved loader changes? ||| Scartare le modifiche non salvate del loader?
Choose Add Loader to create an entry. ||| Scegli Aggiungi loader per creare una voce.
Browse to a loader, give it a name, then choose Save Loader. ||| Scegli un loader, dagli un nome, poi scegli Salva loader.
Choose a local loader ||| Scegli un loader locale
Choose the loader's working folder ||| Scegli la cartella di lavoro del loader
Loader saved. Ready to launch. ||| Loader salvato. Pronto per l'avvio.
Could not save loader: {0} ||| Impossibile salvare il loader: {0}
Entry removed. No files were deleted. ||| Voce rimossa. Nessun file è stato eliminato.
Could not remove entry: {0} ||| Impossibile rimuovere la voce: {0}
Could not run loader: {0} ||| Impossibile avviare il loader: {0}
Stopping loader... ||| Arresto del loader...
Could not stop loader: {0} ||| Impossibile fermare il loader: {0}
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GPU: N/A ||| GPU: non applicabile
Series X ||| Series X
Console: Off ||| Console: disattivata
This runner has no graphics card setting. ||| Questo runner non ha un'impostazione per la scheda grafica.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| La tua scheda grafica (AMD, Nvidia o disattivata). Se disattivata, le impostazioni consigliate non vengono usate.
The console this runner reports: Series X, Series S (faster), or Off. ||| La console indicata da questo runner: Series X, Series S (più veloce) o disattivata.
This runner has no console selection. ||| Questo runner non ha la scelta della console.
Install latest ||| Installa l'ultima
Other versions… ||| Altre versioni…
Other versions ||| Altre versioni
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Installa l'ultima scarica il leila.exe più recente. Altre versioni ti fa scegliere una versione precedente. Entrambe chiedono dove salvarlo.
Downloads the newest leila.exe into the folder you choose. ||| Scarica il leila.exe più recente nella cartella che scegli.
Pick an earlier release of leila.exe. ||| Scegli una versione precedente di leila.exe.
No releases with a leila.exe were found. ||| Nessuna versione con leila.exe trovata.
Choose a release of leila.exe to download: ||| Scegli la versione di leila.exe da scaricare:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Scegli la cartella per leila.exe (Leila imposta la cartella del gioco al primo avvio)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Installa l'ultima scarica il darner.exe più recente. Altre versioni ti fa scegliere una versione precedente. Entrambe chiedono dove salvarlo.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Prima Nvidia - VIctory: rinominato Darner, ma funziona allo stesso modo. Ideale con Nvidia. Installa scarica il darner.exe più recente dalle versioni di Darner su git.gtahub.st; Gioca con Framegen lo avvia; il suo output è nel pannello Attività.
Show Darner's log ||| Mostra il log di Darner
Opens the Activity panel on Darner's output (Ctrl+J). ||| Apre il pannello Attività sull'output di Darner (Ctrl+J).
Could not load the releases from the release page: {0} ||| Impossibile caricare le versioni dalla pagina delle versioni: {0}
No releases with a darner.exe were found on the release page. ||| Nessuna versione con darner.exe trovata nella pagina delle versioni.
Delete darner.exe from {0}? ||| Eliminare darner.exe da {0}?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| I file del gioco e le impostazioni di Darner restano. Reinstallalo dal menu Installa.
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Salvato. Darner è in esecuzione: riavvialo per usarle (nel frattempo il suo menu F1 può sovrascriverle).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| Installa l'ultima scarica il FoxHound stabile più recente. Altre versioni ti fa scegliere qualsiasi versione, anche sperimentale.
Close FoxHound before installing another version. ||| Chiudi FoxHound prima di installare un'altra versione.
Could not check for updates (offline?). ||| Impossibile cercare aggiornamenti (offline?).
Latest release: {0}. Click Install to download it. ||| Ultima versione: {0}. Fai clic su Installa per scaricarla.
A new release is available ({0} -> {1}). Click Install to update. ||| È disponibile una nuova versione ({0} -> {1}). Fai clic su Installa per aggiornare.
Could not start Foxhound.exe: {0} ||| Impossibile avviare Foxhound.exe: {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Salvato in {0}. FoxHound le legge all'avvio. Le chiavi che questa pagina non mostra restano invariate.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Ancora nessuna impostazione di FoxHound. Avvia Foxhound.exe una volta e scegli la cartella del gioco; poi le impostazioni appaiono qui.
Could not read FoxHound's settings: {0} ||| Impossibile leggere le impostazioni di FoxHound: {0}
Saved. FoxHound is running: restart it to use them. ||| Salvato. FoxHound è in esecuzione: riavvialo per usarle.
Fullscreen (borderless) ||| Schermo intero (senza bordi)
Borderless window ||| Finestra senza bordi
Window with a title bar ||| Finestra con barra del titolo
Detail on demand ||| Dettagli su richiesta
All detail loaded ||| Tutti i dettagli caricati
Above normal ||| Superiore al normale
Profile {n0} ||| Profilo {n0}
Choose game folder ||| Scegli la cartella del gioco
Pick the folder with the game; its exe is found for you. ||| Scegli la cartella del gioco; il suo exe viene trovato automaticamente.
The game folder and game exe are not chosen yet. ||| La cartella e l'exe del gioco non sono ancora stati scelti.
A clear path from setup to play ||| Un percorso chiaro dalla configurazione al gioco
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Scarica un runner, controlla il sorgente, poi compila e avvia. L'output di compilazione e del gioco appare nel pannello Attività.
Add a local .bat, .cmd, or .exe loader ||| Aggiungi un loader locale .bat, .cmd o .exe
Welcome to SimpLoaderVI ||| Benvenuto in SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Configura il Gioco rapido una volta, poi cerca aggiornamenti e gioca con la tua copia del gioco. Runner, loader, salvataggi e mod hanno ciascuno la propria pagina. SimpLoaderVI è gratuito e lo sarà sempre.
Your own loaders ||| I tuoi loader
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Aggiungi un file .bat, .cmd o .exe esistente. Salva argomenti e cartella di lavoro, poi avvialo quando serve.
Open Local Loaders ||| Apri Loader locali
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Configura una volta: scegli un runner e le sue impostazioni. Poi basta Cerca aggiornamenti, Compila e Gioca.
Setup saved. Press Check for updates. ||| Configurazione salvata. Premi Cerca aggiornamenti.
Top 10 of The race, from ||| Top 10 di The race, da
Opens portwatch-vi.xyz in your browser to report a test. ||| Apre portwatch-vi.xyz nel browser per segnalare un test.
Closest effort to playable ||| Il tentativo più vicino al giocabile
Frame rate ||| Frame rate
Graphical fidelity ||| Fedeltà grafica
Memory use ||| Uso della memoria
View test report ||| Vedi rapporto di test
Open this build's test report on portwatch-vi.xyz ||| Apri il rapporto di test di questa build su portwatch-vi.xyz
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Apri il repository di questo progetto
Where each runner and tool comes from. Click one to open its repository in your browser. ||| Da dove proviene ogni runner e strumento. Fai clic su uno per aprirne il repository nel browser.
Darner saves folder ||| Cartella dei salvataggi di Darner
Victory-based runners saves folder ||| Cartella dei salvataggi dei runner basati su Victory
Darner mods folder ||| Cartella delle mod di Darner
Victory-based runners mods folder ||| Cartella delle mod dei runner basati su Victory
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| Salvataggi pronti dalla cartella saves di github.com/isaac-btw/AmericasLauncher. Installa salvataggio selezionato lo mette in Darner, nei runner basati su Victory o in entrambi. Prima di ogni installazione viene fatta una copia dei salvataggi attuali (si conservano le 5 più recenti), così puoi sceglierne una da ripristinare.
Install selected save ||| Installa salvataggio selezionato
Restore previous saves ||| Ripristina salvataggi precedenti
Loading saves... ||| Caricamento dei salvataggi...
No saves in the list yet. ||| Ancora nessun salvataggio nell'elenco.
Could not load the saves list: {0} ||| Impossibile caricare l'elenco dei salvataggi: {0}
Choose a save in the list first. ||| Prima scegli un salvataggio dall'elenco.
VIctory Based Runners ||| Runner basati su VIctory
Install save ||| Installa salvataggio
Choose at least one runner. ||| Scegli almeno un runner.
Install "{0}" into: ||| Installa "{0}" in:
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Avvia prima {0} una volta, così viene creata la cartella dei salvataggi (data\<TITLE_ID>\saves). Lì non è stato installato nulla.
Installing {0}... ||| Installazione di {0}...
Downloading ||| Download in corso
Installed {0} into {1}. ||| {0} installato in {1}.
Previous saves restored: {0}. ||| Salvataggi precedenti ripristinati: {0}.
Restoring the previous saves failed: {0} ||| Ripristino dei salvataggi precedenti non riuscito: {0}
Choose title ||| Scegli titolo
More than one title folder was found. Choose which one the launcher uses. ||| È stata trovata più di una cartella del titolo. Scegli quale usa il launcher.
Choose a backup of your saves to bring back. ||| Scegli una copia dei salvataggi da ripristinare.
last changed ||| modificato
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| Per {0} sono state trovate più cartelle del titolo. Scegli quella di cui vuoi usare i salvataggi:
Use this title ||| Usa questo titolo
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| Trovate {n0} cartelle del titolo. In uso: {1}. Premi Scegli titolo per usarne un'altra.
Your current saves are backed up first, so you can restore them later. ||| Prima viene fatta una copia dei salvataggi attuali, così potrai ripristinarli in seguito.
Some old backups could not be removed: ||| Non è stato possibile eliminare alcune vecchie copie:
Backed up your saves, then installed {0} into {1}. ||| Copia dei salvataggi fatta, poi {0} installato in {1}.
Looking for backups... ||| Ricerca delle copie...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Non c'è ancora nessuna copia da ripristinare. Viene fatta una copia ogni volta che premi Installa.
original backup ||| copia originale
{n0} files ||| {n0} file
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Scegli la copia da ripristinare. Prima viene fatta una copia dei salvataggi attuali, quindi puoi annullare.
Restore ||| Ripristina
Replace the current {0} saves with the backup from {1}? ||| Sostituire i salvataggi attuali di {0} con la copia del {1}?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Aspetto, cartella del gioco, impostazioni e opzioni di avvio dei runner, spazio e pulizia.
Appearance and tray ||| Aspetto e area di notifica
Theme mode ||| Modalità tema
Accent palette ||| Tavolozza d'accento
Custom accent ||| Accento personalizzato
Interface font ||| Carattere dell'interfaccia
Heading font ||| Carattere dei titoli
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Scegli Personalizzato in Tavolozza d'accento per usare il tuo colore esadecimale. I caratteri usano quelli installati in Windows, con Segoe UI come riserva.
Minimize to the system tray ||| Riduci a icona nell'area di notifica
Close to the system tray (use Exit to quit) ||| Chiudi nell'area di notifica (usa Esci per uscire)
Save appearance and tray settings ||| Salva aspetto e area di notifica
Update automatically ||| Aggiorna automaticamente
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Ciò che consiglia il progetto di ogni runner (scegli la GPU nella pagina Runner) e i tuoi argomenti e variabili aggiuntivi. I tuoi prevalgono su quelli consigliati.
Use the recommended settings ||| Usa le impostazioni consigliate
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Runner installati, cache di pipeline / shader e cartelle personalizzate. Cool Start rimuove runner e cache; salvataggi, mod e impostazioni restano.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| Elimina i runner scaricati, le cache degli shader e i file di SimpLoaderVI. Salvataggi, mod e impostazioni vengono conservati. Vedi le cartelle esatte prima che venga eliminato qualcosa.
Pipeline / shared cache for Darner ||| Cache di pipeline / condivisa per Darner
Review before build ||| Controlla prima di compilare
Enter a color in #RRGGBB format. ||| Inserisci un colore nel formato #RRGGBB.
Appearance and tray settings saved. ||| Impostazioni di aspetto e area di notifica salvate.
Could not save settings: {0} ||| Impossibile salvare le impostazioni: {0}
Not saved. {0} ||| Non salvato. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Cancellato. I pulsanti di questo Custom Runner sono disattivati finché non imposti un URL GitHub.
That folder cannot be used: {0} ||| Quella cartella non può essere usata: {0}
Choose a folder ||| Scegli una cartella
Changing the runners folder ||| Cambiare la cartella dei runner
Changing the cache folder ||| Cambiare la cartella della cache
The cache will be kept in its own folder inside the one you chose: ||| La cache sarà conservata in una propria cartella dentro quella scelta:
Clearing the cache only ever removes that folder. ||| Svuotare la cache rimuove sempre e solo quella cartella.
Cache folder ||| Cartella della cache
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| Non c'è nulla da reimpostare: nessuna cartella di runner, cache o SimpLoaderVI trovata.
Cool Start permanently deletes these folders: ||| Cool Start elimina definitivamente queste cartelle:
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Salvataggi e mod vengono conservati. Impostazioni e loader locali vengono salvati di nuovo dopo.
Start fresh? ||| Ricominciare da capo?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start completato. Runner, cache e file locali di SimpLoaderVI sono stati reimpostati. Salvataggi e mod conservati.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start è terminato, ma queste cartelle non sono state toccate perché eliminarle non è sicuro:
No runners are installed yet. Install one on the Runners page first. ||| Nessun runner è ancora installato. Installane uno prima nella pagina Runner.
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI non eliminerà {0}: {1}
Not deleted ||| Non eliminato
Permanently delete {0}? ||| Eliminare definitivamente {0}?
Failed to delete Darner cache: {0} ||| Impossibile eliminare la cache di Darner: {0}
This runner's URL cannot be opened. ||| Impossibile aprire l'URL di questo runner.
The download was cancelled. ||| Il download è stato annullato.
Busy ||| Occupato
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0} non è disponibile mentre è in corso un altro download, un'installazione o un'operazione sui salvataggi. Attendi che finisca.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0} non è disponibile mentre è in corso un gioco, un loader, un'installazione, un download o un'operazione sui salvataggi. Fermalo o attendi che finisca.
Installing a save ||| L'installazione di un salvataggio
Restoring previous saves ||| Il ripristino dei salvataggi precedenti
Installing FoxHound ||| L'installazione di FoxHound
Starting Darner ||| L'avvio di Darner
Updating the source ||| L'aggiornamento del sorgente
Installing or building ||| L'installazione o la compilazione
Starting the game ||| L'avvio del gioco
A download, install or save operation is still running. Wait for it to finish, then exit. ||| È ancora in corso un download, un'installazione o un'operazione sui salvataggi. Attendi che finisca, poi esci.
A game or loader is still running. Exit the launcher anyway? ||| Un gioco o un loader è ancora in esecuzione. Uscire comunque dal launcher?
Show / Hide ||| Mostra / Nascondi
No URL is set. ||| Nessun URL impostato.
The URL cannot start with '-'. ||| L'URL non può iniziare con '-'.
The URL contains spaces, quotes or other characters a repository address does not have. ||| L'URL contiene spazi, virgolette o altri caratteri che un indirizzo di repository non ha.
Use an https:// address, for example https://github.com/owner/repository. ||| Usa un indirizzo https://, ad esempio https://github.com/owner/repository.
Remove the user name or password from the URL. ||| Rimuovi nome utente o password dall'URL.
Remove the ?query or #part from the URL. ||| Rimuovi la parte ?query o #frammento dall'URL.
The URL needs a web host name, such as github.com. ||| L'URL deve avere un nome host web, come github.com.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| L'URL deve contenere proprietario e repository, ad esempio https://github.com/owner/repository.
Background ||| Sfondo
A picture behind the pages. It is dimmed so text stays readable. ||| Un'immagine dietro le pagine. È attenuata perché il testo resti leggibile.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Controlla exe aggiunto a mano
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Scegli un darner.exe che hai messo tu. La sua versione viene trovata tramite lo SHA-256; altrimenti è indicata come sconosciuta.
Delete everything about darner ||| Elimina tutto di darner
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| Elimina darner.exe e la cartella di Darner (impostazioni, cache, file NVIDIA, mod e salvataggi di Darner).
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| Riduce la latenza di input sulle schede NVIDIA. Boost mantiene anche alte le frequenze della scheda.
On + Boost ||| Attivo + Boost
SERIES X INPUT (sets the DLSS mode) ||| INGRESSO SERIES X (imposta la modalità DLSS)
Off (no DLSS) ||| Disattivato (senza DLSS)
SERIES X OUTPUT ||| USCITA SERIES X
SERIES S INPUT (sets the DLSS mode) ||| INGRESSO SERIES S (imposta la modalità DLSS)
Off (no DLSS): 1280x720 ||| Disattivato (senza DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (non supportato su Series S)
Quality: 1280x720 ||| Qualità: 1280x720
Balanced: 1113x626 ||| Bilanciato: 1113x626
Performance: 960x540 ||| Prestazioni: 960x540
Ultra Performance: 640x360 ||| Ultra prestazioni: 640x360
SERIES S OUTPUT ||| USCITA SERIES S
1920x1080 (the game's) ||| 1920x1080 (quella del gioco)
2560x1440 (experimental) ||| 2560x1440 (sperimentale)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (sperimentale, le schede da 8 GB possono esaurire la memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Richiede DLSS attivo, o FSR 4 come tipo di generazione dei fotogrammi.
UPSCALE ||| UPSCALING
Input: ||| Ingresso:
Output: ||| Uscita:
Without DLSS the game draws at 1080p and shows 1440p. ||| Senza DLSS il gioco disegna a 1080p e mostra a 1440p.
Without DLSS the game draws at the output size. ||| Senza DLSS il gioco disegna alla dimensione di uscita.
DLAA draws at the output size. ||| DLAA disegna alla dimensione di uscita.
DLSS draws the input size and upscales it to the output. ||| DLSS disegna alla dimensione di ingresso e la scala all'uscita.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| Con DLSS attivo, l'opzione 1080p dà le stesse dimensioni di 1440p.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| Senza DLSS né FSR 4 la Series S disegna a 720p (lo scaler del gioco) e mostra a 1080p. Le uscite 1440p e 4K richiedono DLSS attivo.
DLSS draws this size and upscales it to 1080p. ||| DLSS disegna a questa dimensione e la scala a 1080p.
At 4K the Series S draws at 720p and shows 4K. ||| In 4K la Series S disegna a 720p e mostra in 4K.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| In 1440p la Series S disegna a 720p (Ultra prestazioni: 480p) e mostra in 1440p.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| Download: ogni pulsante esegue il comando di Darner (darner get-dlss o darner get-fsr). L'output e le eventuali domande compaiono nel log di Darner, dove la casella di input risponde.
Get NVIDIA DLSS files ||| Scarica i file NVIDIA DLSS
Get AMD FSR files ||| Scarica i file AMD FSR
Open darner-settings.txt ||| Apri darner-settings.txt
Auto Mod Installer ||| Installatore automatico di mod
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, solo per Darner. Installa e Aggiorna mettono vicex.dll e la cartella vicex nella cartella mod di Darner; le altre mod non vengono toccate.
Open project page ||| Apri la pagina del progetto
Not installed for any runner. ||| Non installato per nessun runner.
Installed for Darner: ||| Installato per Darner:
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Attenzione: le mod sono responsabilità dei loro autori. Controlla tu stesso la pagina del progetto e assicurati di fidarti di una mod prima di installarla o aggiornarla. SimpLoaderVI non ne verifica la sicurezza e le loro release non pubblicano alcun checksum.
Clear all mods ||| Cancella tutte le mod
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Elimina tutto il contenuto della cartella mod di Darner. La cartella resta.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Elimina tutto il contenuto della cartella mod dei runner basati su Victory. La cartella resta.
The mods folder is already empty. ||| La cartella mod è già vuota.
Some files could not be deleted: ||| Alcuni file non sono stati eliminati:
Install darner.exe first (Install last or Install old). ||| Installa prima darner.exe (Installa ultima o Installa vecchia).
Wait until darner has finished. ||| Attendi che darner abbia finito.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt non esiste ancora. Avvia Darner una volta: il gioco lo crea.
Could not open the file: ||| Impossibile aprire il file:
Choose the darner.exe you added yourself ||| Scegli il darner.exe che hai aggiunto tu
The file must be darner.exe. ||| Il file deve essere darner.exe.
Checking darner.exe against all releases... ||| Controllo di darner.exe rispetto a tutte le release...
Could not check the release page: ||| Impossibile controllare la pagina delle release:
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe è impostato. Nota: game_scarlett_master.exe non è stato trovato in quella cartella; darner deve stare nella cartella del gioco.
Stop the game before deleting darner. ||| Chiudi il gioco prima di eliminare darner.
There is nothing to delete yet. Install the runner first. ||| Non c'è ancora niente da eliminare. Installa prima il runner.
Could not delete everything about darner: ||| Impossibile eliminare tutto di darner:
Working... ||| In corso...
Update available: ||| Aggiornamento disponibile:
Latest version: ||| Ultima versione:
Could not read the ViceX-Darner release page: ||| Impossibile leggere la pagina delle release di ViceX-Darner:
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| Eliminare ViceX-Darner (vicex.dll e la cartella vicex) dalla cartella mod di Darner? Le altre mod non vengono toccate.
Could not delete ViceX-Darner: ||| Impossibile eliminare ViceX-Darner:
Downloading ViceX-Darner... ||| Download di ViceX-Darner...
Could not install ViceX-Darner: ||| Impossibile installare ViceX-Darner:
FPS and stats position ||| Posizione di FPS e statistiche
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| L'angolo in cui stanno la riga degli FPS e il pannello delle statistiche. Scegline uno dove non coprano le informazioni del gioco, come la salute (in alto a sinistra) o soldi e munizioni (in alto a destra).
Top left ||| In alto a sinistra
Top right ||| In alto a destra
Bottom left ||| In basso a sinistra
Bottom right ||| In basso a destra
Stats panel transparency ||| Trasparenza del pannello statistiche
How see-through the stats panel is. ||| Quanto è trasparente il pannello delle statistiche.
HDR (turn on Windows HDR first) ||| HDR (attiva prima l'HDR di Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Attivo: il gioco esegue il rendering in HDR per la luminosità del tuo schermo. Disattivato: SDR, come prima.
Map key speed ||| Velocità dei tasti sulla mappa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quanto i tasti spingono lo stick nella mappa e nei menu, così WASD sposta la selezione più lentamente. 1 è la velocità piena, come nel gioco. I tasti a piedi non cambiano.
0.5 (default) ||| 0.5 (predefinito)
1 (full) ||| 1 (piena)
Skip intro videos ||| Salta i video introduttivi
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Attivo: salta i loghi e i video introduttivi all'avvio. I video durante il gioco vengono comunque riprodotti.
Sharpen amount ||| Intensità della nitidezza
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Rende più nitida l'immagine prodotta da DLSS, prima che venga disegnata l'interfaccia. Più alto è più nitido. Solo con DLSS attivo.
Sharpener ||| Filtro di nitidezza
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segue i bordi. CAS rende nitide anche le texture fini. CAS funziona solo con immagini a colori a 8 bit; altrimenti NIS.
Texture LOD bias ||| Bias LOD delle texture
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un bias del livello di dettaglio delle texture aggiunto ai sampler creati dal gioco. OFF è quello del gioco.
Card reads game memory ||| La scheda legge la memoria del gioco
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Attivo: la scheda legge parti della memoria del gioco dove si trovano, non una copia. Meno memoria del PC. Può essere più lento o non funzionare con tutte le schede. Disattivato: copie, come prima.
Off (copies) ||| Disattivato (copie)
Part ||| Parziale
Part and buffers ||| Parziale e buffer
version unknown ||| versione sconosciuta
Upscaling and frame generation ||| Upscaling e generazione dei fotogrammi
Console and resolution ||| Console e risoluzione
Display and controls ||| Schermo e comandi
TEXTURE QUALITY ||| QUALITÀ DELLE TEXTURE
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Più bassa usa meno memoria video. Richiede un riavvio. Le schermate di caricamento e le immagini dei menu restano a piena risoluzione con ogni impostazione.
2. Settings ||| 2. Impostazioni
Advanced ||| Avanzate
Recommended runners for now ||| Runner consigliati per ora
Files ||| File
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| Funziona accanto al gioco. Installa scarica victory.exe nella cartella dell'exe del gioco; Avvia ReVIctory lo avvia con quel gioco. Il suo output è nella scheda ReVIctory del pannello Attività.
1. Get ReVIctory ||| 1. Ottieni ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| Installa l'ultima scarica il victory.exe più recente. Altre versioni ti permette di scegliere qualsiasi release.
Downloads the newest victory.exe into the game exe's folder. ||| Scarica il victory.exe più recente nella cartella dell'exe del gioco.
Pick any ReVIctory release. ||| Scegli qualsiasi release di ReVIctory.
Show log ||| Mostra log
Launch ReVIctory ||| Avvia ReVIctory
Starts victory.exe with the game exe chosen at install. ||| Avvia victory.exe con l'exe del gioco scelto durante l'installazione.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Solo per Darner. Installa e Aggiorna mettono vicex.dll e la cartella vicex nella cartella delle mod di Darner; le altre mod non vengono toccate.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Per Darner e i runner basati su Victory. Installa e Aggiorna mettono worldsmith.dll nelle cartelle delle mod che scegli; le altre mod non vengono toccate.
Asks which runners to install it for. Run it again to add another runner or update. ||| Chiede per quali runner installarlo. Usalo di nuovo per aggiungere un altro runner o aggiornare.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Attenzione: vale per ogni mod qui e per quelle che aggiungi tu. Le mod sono responsabilità dei loro autori. Controlla tu stesso la pagina di ogni progetto e assicurati di fidarti di una mod prima di installarla o aggiornarla. SimpLoaderVI non controlla la sicurezza delle mod.
Add mods... ||| Aggiungi mod...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Copia i file delle mod che scegli (.dll e simili) nella cartella delle mod di Darner.
Add folder... ||| Aggiungi cartella...
Copies a mod's folder into Darner's mods folder. ||| Copia la cartella di una mod nella cartella delle mod di Darner.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| Oppure trascina file e cartelle delle mod su questa scheda. Vengono copiati; gli originali restano dove sono.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Copia i file delle mod che scegli (.dll e simili) nella cartella delle mod dei runner basati su Victory.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Copia la cartella di una mod nella cartella delle mod dei runner basati su Victory.
this mods folder cannot be used: ||| questa cartella delle mod non può essere usata:
invalid path. ||| percorso non valido.
not found. ||| non trovato.
links and shortcuts to folders are not copied. ||| i collegamenti alle cartelle non vengono copiati.
it is already in the mods folder (or contains it). ||| è già nella cartella delle mod (o la contiene).
it is larger than 4 GB. ||| è più grande di 4 GB.
the folder has more than 20,000 files. ||| la cartella contiene più di 20.000 file.
the folder is larger than 4 GB. ||| la cartella è più grande di 4 GB.
Choose mod files to add ||| Scegli i file delle mod da aggiungere
All files ||| Tutti i file
Choose mod folders to add ||| Scegli le cartelle delle mod da aggiungere
Mods cannot be added to this folder: ||| Non è possibile aggiungere mod a questa cartella:
These are already in the mods folder: ||| Questi sono già nella cartella delle mod:
Replace them? No keeps the old ones and adds the rest. ||| Sostituirli? No mantiene i vecchi e aggiunge il resto.
Added to {0}: ||| Aggiunto a {0}:
Kept as they were: ||| Lasciati com'erano:
Not added: ||| Non aggiunto:
Running... ||| In esecuzione...
Installed: ||| Installato:
release ||| release
Could not load the ReVIctory releases: ||| Impossibile caricare le release di ReVIctory:
No releases with a victory.exe were found. ||| Non è stata trovata nessuna release con un victory.exe.
Choose a ReVIctory release to download: ||| Scegli una release di ReVIctory da scaricare:
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe deve essere scaricato nella cartella dove si trovano i file del gioco e il suo exe (la cartella che contiene game_scarlett_master.exe).
Next, choose the game's exe. ||| Quindi scegli l'exe del gioco.
Choose the game exe (game_scarlett_master.exe) ||| Scegli l'exe del gioco (game_scarlett_master.exe)
Downloading victory.exe... ||| Download di victory.exe...
The newest release has no victory.exe. ||| La release più recente non ha victory.exe.
Latest release: ||| Ultima release:
Click Install to download it. ||| Fai clic su Installa per scaricarla.
Click Install to update. ||| Fai clic su Installa per aggiornare.
The game exe chosen at install was not found. Click Install and choose it again. ||| L'exe del gioco scelto durante l'installazione non è stato trovato. Fai clic su Installa e sceglilo di nuovo.
victory.exe exited with code {0}. ||| victory.exe è terminato con codice {0}.
Stopped. ||| Fermato.
Installed for: ||| Installato per:
the newest release has no worldsmith.dll. ||| la release più recente non ha worldsmith.dll.
Could not read the World Smith Trainer VI release page: ||| Impossibile leggere la pagina delle release di World Smith Trainer VI:
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Eliminare worldsmith.dll da: {0}? Le altre mod non vengono toccate.
Could not delete everything: ||| Impossibile eliminare tutto:
Victory-based runners ||| Runner basati su Victory
Install worldsmith.dll into: ||| Installa worldsmith.dll in:
Downloading worldsmith.dll... ||| Download di worldsmith.dll...
Could not install World Smith Trainer VI: ||| Impossibile installare World Smith Trainer VI:
Appearance ||| Aspetto
Save appearance ||| Salva aspetto
Appearance saved. ||| Aspetto salvato.
Startup, window and tray ||| Avvio, finestra e area di notifica
Startup ||| Avvio
Start SimpLoaderVI with Windows ||| Avvia SimpLoaderVI con Windows
Starts when you sign in to Windows (this Windows account only). ||| Si avvia quando accedi a Windows (solo questo account Windows).
Start minimized to the tray ||| Avvia ridotto nell'area di notifica
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Quando Windows avvia SimpLoaderVI, si apre solo come icona nell'area di notifica. Fai clic sull'icona per aprirlo.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows avvia un SimpLoaderVI da un'altra cartella. Disattiva e riattiva l'interruttore per usare questa copia.
Window and tray ||| Finestra e area di notifica
Minimize to the tray ||| Riduci nell'area di notifica
Minimizing hides the window; click the tray icon to open it again. ||| Ridurre nasconde la finestra; fai clic sull'icona nell'area di notifica per riaprirla.
Close to the tray (use Exit to quit) ||| Chiudi nell'area di notifica (usa Esci per uscire)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| Il pulsante di chiusura nasconde la finestra. Fai clic destro sull'icona nell'area di notifica e scegli Esci per uscire.
Show SimpLoaderVI on the taskbar ||| Mostra SimpLoaderVI sulla barra delle applicazioni
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Se disattivato, si vede solo l'icona nell'area di notifica e ridurre manda sempre lì.
Ask before exiting ||| Chiedi prima di uscire
SimpLoaderVI always asks when a game, loader or download is still running. ||| SimpLoaderVI chiede sempre quando un gioco, un loader o un download è ancora in corso.
Remember window size and position ||| Ricorda dimensioni e posizione della finestra
Opens where you left it, on a screen that is still connected. ||| Si apre dove l'hai lasciata, su uno schermo ancora collegato.
Show tray notifications ||| Mostra le notifiche dell'area di notifica
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Un promemoria la prima volta che la finestra si nasconde nell'area di notifica e un avviso quando viene trovato un aggiornamento mentre è nascosta.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Funziona un solo SimpLoaderVI alla volta: riaprirlo porta in primo piano quello già aperto. Un clic sull'icona nell'area di notifica lo apre o lo nasconde.
Exit SimpLoaderVI? ||| Uscire da SimpLoaderVI?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI è ancora in esecuzione nell'area di notifica. Fai clic sulla sua icona per aprirlo, o clic destro per Esci.
Could not change starting with Windows: ||| Impossibile modificare l'avvio con Windows:
Saved. ||| Salvato.
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI si avvia con Windows, nell'area di notifica.
SimpLoaderVI starts with Windows. ||| SimpLoaderVI si avvia con Windows.
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI non si avvia con Windows.
SimpLoaderVI {0} is available. Open Settings to update. ||| SimpLoaderVI {0} è disponibile. Apri Impostazioni per aggiornare.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| Funziona accanto al gioco. Installa scarica victory.exe nella cartella del gioco impostata in Impostazioni. ReVIctory Launcher lo avvia da solo; Launch With Arguments lo avvia con l'exe del gioco. Il suo output è nella scheda ReVIctory del pannello Attività.
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Scegli un victory.exe che hai messo tu. La sua release viene trovata tramite SHA-256; altrimenti la versione risulta sconosciuta.
Delete victory.exe in folder ||| Elimina victory.exe dalla cartella
Deletes the victory.exe in the game folder. ||| Elimina il victory.exe nella cartella del gioco.
Delete everything about ReVIctory ||| Elimina tutto di ReVIctory
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| Elimina victory.exe e la cartella revictory in %LOCALAPPDATA% (impostazioni, cache e salvataggi).
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| Avvia victory.exe run <Game Exe> --execute, con l'exe del gioco impostato in Impostazioni.
Starts victory.exe on its own, with no arguments. ||| Avvia victory.exe da solo, senza argomenti.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Imposta prima la cartella del gioco in Impostazioni. victory.exe viene scaricato lì.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments richiede l'exe del gioco. Impostalo in Impostazioni (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| Attendi che victory.exe abbia finito.
Choose the victory.exe you added yourself ||| Scegli il victory.exe che hai aggiunto tu
The file must be victory.exe. ||| Il file deve essere victory.exe.
Checking victory.exe against all releases... ||| Controllo di victory.exe con tutte le release...
Stop the game before deleting victory.exe. ||| Ferma il gioco prima di eliminare victory.exe.
There is no victory.exe to delete yet. Install it first. ||| Non c'è ancora nessun victory.exe da eliminare. Installalo prima.
Delete victory.exe from {0}? ||| Eliminare victory.exe da {0}?
Your game files stay. Install it again from the Install menu. ||| I file del gioco restano. Reinstallalo dal menu Installa.
Could not delete victory.exe: ||| Impossibile eliminare victory.exe:
Stop the game before deleting ReVIctory. ||| Ferma il gioco prima di eliminare ReVIctory.
There is nothing to delete yet. Install it first. ||| Non c'è ancora niente da eliminare. Installalo prima.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| La cartella di ReVIctory {0} non può essere eliminata da qui: {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| Questo elimina definitivamente victory.exe e l'intera cartella {0}, con impostazioni, cache e salvataggi. Non si può annullare. Continuare?
Could not delete everything about ReVIctory: ||| Impossibile eliminare tutto di ReVIctory:
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| Le impostazioni della finestra di ReVIctory, salvate in launcher.txt e overlay.txt in %LOCALAPPDATA%\revictory (vengono modificate solo queste; il resto di ogni file resta com'è). ReVIctory Launcher le usa al prossimo avvio; Launch With Arguments no.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Per cambiare queste impostazioni, installa ReVIctory e avvialo una volta con ReVIctory Launcher. Il file delle impostazioni viene creato allora.
Open launcher.txt ||| Apri launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| Il salvataggio che questo runner carica: i tuoi salvataggi o uno installato con Auto Save. Carica salvataggio lo mette nella cartella dei salvataggi; i tuoi salvataggi vengono conservati e quelli attuali copiati prima.
Load save ||| Carica salvataggio
ReVIctory saves folder ||| Cartella dei salvataggi di ReVIctory
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Trovata automaticamente: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, oppure save-profiles\<NAME> per il profilo di salvataggio con cui si avvia ReVIctory. Se c'è più di un titolo, puoi scegliere quale usare.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| Il profilo di salvataggio con cui si avvia ReVIctory: Default (i tuoi salvataggi), un profilo creato in ReVIctory o un salvataggio installato con Auto Save (diventa un profilo). Non viene sovrascritto nulla.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| Salvataggi pronti dalla cartella saves di github.com/isaac-btw/AmericasLauncher. Installa salvataggio selezionato mette quello scelto in Darner, nei runner basati su Victory o in ReVIctory (come profilo di salvataggio a sé). I salvataggi attuali vengono copiati prima di ogni installazione (si tengono i 5 più recenti), così puoi sceglierne uno da ripristinare. I salvataggi installati vengono conservati, così ogni scheda dei salvataggi può ricaricarne uno come salvataggio predefinito.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Per Darner, i runner basati su Victory e ReVIctory. Installa e Aggiorna mettono worldsmith.dll nelle cartelle mod che scegli; le altre mod non vengono toccate.
ReVIctory mods folder ||| Cartella mod di ReVIctory
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. Il launcher la crea se manca. La cartella non si può cambiare qui.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Copia i file mod scelti (.dll e simili) nella cartella mod di ReVIctory.
Copies a mod's folder into ReVIctory's mods folder. ||| Copia la cartella di una mod nella cartella mod di ReVIctory.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| Elimina tutto il contenuto della cartella mod di ReVIctory. La cartella resta.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| Diventa un profilo di salvataggio a sé in ReVIctory, usato al prossimo avvio. I salvataggi di ReVIctory restano come sono.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| ReVIctory ha già un profilo di salvataggio chiamato {0}. Sostituirlo con questo salvataggio? Prima viene copiato. No lo usa così com'è.
Settings saved to ||| Impostazioni salvate in
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt non esiste ancora. Avvia ReVIctory una volta con ReVIctory Launcher: crea il file.
installed save ||| salvataggio installato
Start {0} once first, so its saves folder is created. ||| Avvia prima {0} una volta, così viene creata la sua cartella dei salvataggi.
Loading the save failed: ||| Caricamento del salvataggio non riuscito:
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| Non è stata tenuta nessuna copia dei tuoi salvataggi, quindi non c'è niente da riportare. Ripristina salvataggi precedenti elenca tutte le copie.
Bring your own saves back into {0}? ||| Riportare i tuoi salvataggi in {0}?
The saves there now are backed up first, so you can restore them later. ||| I salvataggi attuali vengono copiati prima, così potrai ripristinarli in seguito.
This save is no longer kept. Install it again from the Auto Save list. ||| Questo salvataggio non è più conservato. Installalo di nuovo dall'elenco di Auto Save.
Load "{0}" into {1}? ||| Caricare "{0}" in {1}?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| I tuoi salvataggi vengono conservati, così puoi riportarli qui. I salvataggi attuali vengono copiati prima.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| ReVIctory si avvierà con il profilo di salvataggio {0} la prossima volta. Se la sua finestra è aperta, chiudila prima.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Nessuna cartella dei salvataggi per ora. Avvia ReVIctory una volta; la cartella viene creata automaticamente.
{0} already loads this save. ||| {0} carica già questo salvataggio.
Default (your own saves) ||| Default (i tuoi salvataggi)
Your own saves ||| I tuoi salvataggi
{0} now loads {1}. ||| {0} ora carica {1}.
{0} loads your own saves again. ||| {0} carica di nuovo i tuoi salvataggi.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Salvato. ReVIctory è in esecuzione: chiudilo, poi riavvialo con ReVIctory Launcher.
Saved. ReVIctory Launcher uses them at its next start. ||| Salvato. ReVIctory Launcher le usa al prossimo avvio.
Default save ||| Salvataggio predefinito
Loading a save ||| Caricare un salvataggio
Output resolution ||| Risoluzione di uscita
The size of the picture the game makes. Native uses your main monitor's size. ||| La dimensione dell'immagine prodotta dal gioco. Nativa usa la dimensione del monitor principale.
Frame cap ||| Limite fotogrammi
The highest frame rate the game runs at. ||| La frequenza massima a cui gira il gioco.
Series S mode ||| Modalità Series S
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Esegue il gioco come una Xbox Series S: al massimo 1920×1080 e impostazioni più leggere. Per schede con 8 GB di memoria o meno.
Ultrawide (Hor+) ||| Ultrawide (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| Mostra di più ai lati su uno schermo largo invece di allargare l'immagine.
Runs the game in a window without borders that fills the screen. ||| Esegue il gioco in una finestra senza bordi che riempie lo schermo.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Costruisce il ray tracing usato dal gioco. Più lento e richiede più memoria della scheda.
PC quality ||| Qualità PC
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Ombre, nebbia, acqua e dettagli più leggeri della console, per più fotogrammi.
Upscaler ||| Upscaler
AMD FSR upscaling. Off keeps the game's own upscaler. ||| Upscaling AMD FSR. Disattivato mantiene l'upscaler del gioco.
FSR version ||| Versione FSR
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4 è più bello sulle schede che lo offrono. FSR 3.1 funziona su più schede.
FSR frame generation ||| Generazione fotogrammi FSR
Adds generated frames between the game's own for a smoother picture. ||| Aggiunge fotogrammi generati tra quelli del gioco per un'immagine più fluida.
Use FSR 3.1 frame generation ||| Usa la generazione fotogrammi FSR 3.1
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| Generazione fotogrammi con FSR 3.1 anche dove è offerta quella di FSR 4.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| Upscaling NVIDIA DLSS al posto di FSR. Solo schede NVIDIA.
DLSS frame generation ||| Generazione fotogrammi DLSS
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| Generazione fotogrammi NVIDIA DLSS. Disattivato usa quella di AMD FSR. Solo schede NVIDIA.
NVIDIA compatibility mode ||| Modalità compatibilità NVIDIA
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| Impostazioni necessarie alle schede NVIDIA. ReVIctory lo attiva da solo quando trova una scheda NVIDIA.
Worker threads ||| Thread di lavoro
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| Su quanti thread della CPU viene diviso il lavoro del gioco. Auto si adatta alla tua CPU.
In-place memory ||| Memoria sul posto
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Tiene la memoria del gioco sul posto invece di copiarla. Finestre + buffer è più veloce ma può bloccarsi su alcune schede.
GPU (exact name) ||| GPU (nome esatto)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Quale scheda grafica esegue il gioco, su un PC con più di una. Vuoto lascia scegliere a Windows.
Fast path ||| Percorso rapido
ReVIctory's faster ways of sending work to the card. ||| I modi più veloci di ReVIctory per inviare lavoro alla scheda.
Faster streaming ||| Streaming più veloce
Loads the world's textures sooner. ||| Carica prima le texture del mondo.
Soft pages ||| Pagine flessibili
Lets the game's memory grow as it needs it. ||| Lascia crescere la memoria del gioco quando serve.
GPU optimizations ||| Ottimizzazioni GPU
Faster shaders and fewer waits on the card. ||| Shader più veloci e meno attese sulla scheda.
Other ||| Altro
Button prompts ||| Icone dei pulsanti
Which buttons the game shows in its hints. ||| Quali pulsanti mostra il gioco nei suggerimenti.
Extra settings ||| Impostazioni extra
NAME=value settings with ; between them. They go over all the others. For testing. ||| Impostazioni NOME=valore separate da ;. Hanno la precedenza su tutte le altre. Per i test.
Skip intro movie ||| Salta il video iniziale
Skips the game's startup movie. Cutscenes still play. ||| Salta il video di avvio del gioco. Le scene d'intermezzo vengono comunque riprodotte.
Prepare before each start ||| Prepara prima di ogni avvio
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Traduce gli shader e prepara le pipeline del gioco prima di ogni avvio. Avvio più lento, meno scatti.
Write a log ||| Scrivi un log
Writes the play log in the logs folder. ||| Scrive il log di gioco nella cartella logs.
3840×2160 (4K, default) ||| 3840×2160 (4K, predefinito)
Native (monitor) ||| Nativa (monitor)
Uncapped ||| Senza limite
Game's own upscaler ||| Upscaler del gioco
Quality (1440p to 4K) ||| Qualità (da 1440p a 4K)
Balanced (1270p to 4K) ||| Bilanciato (da 1270p a 4K)
Performance (1080p to 4K) ||| Prestazioni (da 1080p a 4K)
Ultra Performance (720p to 4K) ||| Ultra prestazioni (da 720p a 4K)
Native (100% native AA) ||| Nativa (AA nativo al 100%)
Windows + buffers ||| Finestre + buffer
Xbox (default) ||| Xbox (predefinito)
Off (FSR) ||| Disattivato (FSR)
Series S mode outputs 1920×1080 at most. ||| La modalità Series S esce al massimo a 1920×1080.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, predefinito)
{0} (1920×1080 on Series S) ||| {0} (1920×1080 su Series S)
Native ||| Nativa
Autosave ||| Salvataggio automatico
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| È stata fatta una copia dei tuoi salvataggi, poi il salvataggio modificato in Save Garage è stato caricato in {0}.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Scegli il salvataggio da modificare. Il supporto di Save Garage per i salvataggi PC è sperimentale: conserva la copia che SimpLoaderVI crea quando carichi il salvataggio modificato.
Could not install Save Garage: ||| Impossibile installare Save Garage:
Could not open the saves in Save Garage: ||| Impossibile aprire i salvataggi in Save Garage:
Could not remove Save Garage: ||| Impossibile rimuovere Save Garage:
Could not start Save Garage: ||| Impossibile avviare Save Garage:
Downloading Save Garage... ||| Download di Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Scarica l'ultima versione di Save Garage per Windows e ne controlla firma e checksum prima di estrarla.
Edit in Save Garage ||| Modifica in Save Garage
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Sperimentale. Passa questi salvataggi a Save Garage, ti fa sceglierne uno e lo apre nell'editor nel browser. I tuoi salvataggi non vengono modificati.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Sperimentale. Riporta in questo runner il salvataggio che hai modificato e salvato in Save Garage. Prima viene fatta una copia dei salvataggi attuali.
GitHub's checksum of the package differs from the signed one. ||| il checksum di GitHub del pacchetto è diverso da quello firmato.
Handing the saves to Save Garage... ||| Passaggio dei salvataggi a Save Garage...
Installed: version {0}. ||| Installato: versione {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Diventa un nuovo profilo di salvataggio di ReVIctory, {0}, usato al prossimo avvio. Il profilo di origine resta com'è.
Load edited save ||| Carica salvataggio modificato
Load the save edited in Save Garage ({0}) into {1}? ||| Caricare il salvataggio modificato in Save Garage ({0}) in {1}?
Loading the edited save failed: ||| Caricamento del salvataggio modificato non riuscito:
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| In Save Garage non è aperto alcun salvataggio passato da qui. Premi di nuovo Modifica in Save Garage.
Not installed. ||| Non installato.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Sono incluse solo le modifiche salvate in Save Garage. Sperimentale: Save Garage non è ancora stato provato con i salvataggi PC.
Open Save Garage ||| Apri Save Garage
Open in Save Garage ||| Apri in Save Garage
Open in it: {0} ({1}). ||| Aperto: {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Prima premi Modifica in Save Garage nella scheda di {0}, modifica lì il salvataggio e premi Salva in Save Garage. Poi torna qui.
Project page ||| Pagina del progetto
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| Rimuovere Save Garage da SimpLoaderVI? Viene eliminata solo la sua cartella del programma:
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| I suoi salvataggi, download e backup in %LOCALAPPDATA%\SaveGarage vengono mantenuti.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Rimuove la cartella del programma di Save Garage. I suoi salvataggi e backup in %LOCALAPPDATA%\SaveGarage vengono mantenuti.
Running. ||| In esecuzione.
Save Garage (experimental) ||| Save Garage (sperimentale)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| Save Garage di NotHGM modifica i salvataggi della storia di GTA VI: soldi, munizioni, armi, il garage, la lista del 100% e altro. È un programma separato: Installa scarica il suo pacchetto ufficiale per Windows (circa 30 MB) e prima lo controlla con i checksum firmati della versione. Usa Modifica in Save Garage su una scheda dei salvataggi qui sopra per aprirvi i salvataggi di quel runner. Il supporto per i salvataggi PC è sperimentale e non ancora provato, quindi conserva i tuoi backup.
Save Garage did not make the edited save. ||| Save Garage non ha creato il salvataggio modificato.
Save Garage did not start. ||| Save Garage non si è avviato.
Save Garage found no story save it can open in these saves. ||| Save Garage non ha trovato in questi salvataggi nessun salvataggio della storia che possa aprire.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage non è ancora installato. Prima premi Installa nella scheda di Save Garage.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage è in esecuzione. Fermarlo per aggiornare? Le modifiche non salvate lì andranno perse.
Save Garage is up to date ({0}). ||| Save Garage è aggiornato ({0}).
Save Garage's folder is a link, so it is not started. ||| La cartella di Save Garage è un collegamento, quindi non viene avviato.
Starting Save Garage... ||| Avvio di Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| Avvia Save Garage solo su questo computer e lo apre nel browser.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Ferma il Save Garage avviato da questa app. Si ferma anche quando SimpLoaderVI si chiude.
The edited save is too large. ||| Il salvataggio modificato è troppo grande.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Prima viene fatta una copia dei salvataggi presenti, così puoi recuperarli con Ripristina salvataggi precedenti.
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| I salvataggi di {0} sono cambiati dopo l'apertura in Save Garage, probabilmente perché il gioco ha salvato. Caricare il salvataggio modificato sostituisce anche quelli più recenti (prima vengono copiati). Caricarlo comunque?
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} non ha ancora salvataggi. Gioca finché il gioco salva una volta, poi riprova.
Uninstall ||| Disinstalla
untitled ||| senza titolo
the newest release has no plain version number. ||| l'ultima versione non ha un numero di versione semplice.
the newest release has no signed Windows package. ||| l'ultima versione non ha un pacchetto Windows firmato.
the signed list does not name the Windows package. ||| l'elenco firmato non indica il pacchetto Windows.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| In Save Garage è aperto un altro salvataggio. Chiuderlo e aprire questo? Le modifiche non salvate lì andranno perse.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage ha bisogno del suo file delle chiavi per aprire questi salvataggi. Nella pagina di Save Garage che si apre ora, scegli Download the key file (o Load the file myself), poi premi di nuovo Modifica in Save Garage.
■  Stop Game ||| ■  Ferma il gioco
Open Release ||| Apri la versione
Loader exited with code {0}. Programs it started separately may still be running. ||| Il loader è terminato con il codice {0}. I programmi avviati separatamente potrebbero essere ancora in esecuzione.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Le nuove versioni sono pubblicate come download di release.
{0} could not be loaded from this build, so headings use the interface font. ||| Impossibile caricare {0} in questa build, quindi i titoli usano il carattere dell'interfaccia.
FSR 4 (experimental) ||| FSR 4 (sperimentale)
Save Garage could not finish: ||| Save Garage non è riuscito a finire:
Arguments cannot contain & | < > ^ or line breaks. ||| Gli argomenti non possono contenere & | < > ^ o interruzioni di riga.
A quote (") is not closed. ||| Una virgoletta (") non è chiusa.
Too long (the limit is 4,096 characters). ||| Troppo lungo (il limite è di 4.096 caratteri).
Standalone program. Opens its repository on git.gtahub.st. ||| Programma autonomo. Apre il suo repository su git.gtahub.st.
Open site ↗ ||| Apri il sito ↗
Screen effects ||| Effetti schermo
Vignette ||| Vignettatura
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| La vignettatura propria dell'immagine. Disattivato la rimuove. Attivato è quella del gioco. Richiede un riavvio.
Aim and speed vignette ||| Vignettatura di mira e velocità
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| La vignettatura più scura quando si mira o ci si muove veloci. Disattivato la rimuove; la misurazione dell'esposizione resta com'è in quei momenti. Attivato è quella del gioco. Richiede un riavvio.
Dark screen edges ||| Bordi dello schermo scuri
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| L'oscuramento in alto, in basso e ai lati. Disattivato lo rimuove. Attivato è quello del gioco. Richiede un riavvio.
Screen overlay ||| Sovrapposizione schermo
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La texture a schermo intero sopra l'immagine. Disattivato la rimuove. Attivato è quella del gioco. Richiede un riavvio.
Lens flare ||| Riflesso dell'obiettivo
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Riflesso dell'obiettivo. Disattivato lo rimuove. Modifica l'eseguibile 1.0.2.1; le altre build restano come sono. Attivato è quello del gioco. Richiede un riavvio.
Depth of field ||| Profondità di campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| La sfocatura di ciò che è più vicino o più lontano del punto di fuoco. Disattivato la rimuove. Attivato è quella del gioco. Richiede un riavvio.
ASPECT RATIO (Series X 1440p picture) ||| PROPORZIONI (immagine 1440p Series X)
Change folder ||| Cambia cartella
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Scegli la cartella in cui si trova darner.exe (la cartella con l'exe del gioco). Non viene scaricato nulla.
No darner.exe is in that folder yet. Click Install to download it there. ||| In quella cartella non c'è ancora nessun darner.exe. Fai clic su Installa per scaricarlo lì.
A file did not unpack completely: ||| Un file non è stato estratto completamente:
Installing {0} ||| Installazione di {0}
Updating {0} ||| Aggiornamento di {0}
kept ||| conservato
That backup is kept: it is never removed automatically. ||| Quel backup è conservato: non viene mai rimosso automaticamente.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Quel backup non è più conservato: verrà rimosso quando sarà vecchio, come gli altri.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| L'aggiornamento di SimpLoaderVI da v{0} a v{1} non è terminato, quindi alcuni file sono di una versione e altri dell'altra. Ripristinare v{0} ora e riavviare?
The zip has a suspicious compression ratio: ||| Lo zip ha un rapporto di compressione sospetto:
The zip has no vicex.dll. ||| Lo zip non contiene vicex.dll.
The zip has too many entries. ||| Lo zip contiene troppe voci.
The zip holds a link: ||| Lo zip contiene un collegamento:
The zip is too large once unpacked. ||| Lo zip è troppo grande una volta estratto.
Unsafe path in the zip: ||| Percorso non sicuro nello zip:
Restore failed: ||| Ripristino non riuscito:
{0} finished. ||| {0} completato.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0} non è stato completato. Apri SimpLoaderVI per vedere perché.
Copy support info ||| Copia info per il supporto
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Copia le versioni e ciò che è installato per una segnalazione di bug. Non include nomi, cartelle o salvataggi.
Support info copied. Paste it into your bug report. ||| Info per il supporto copiate. Incollale nella tua segnalazione di bug.
The clipboard is busy. Try again. ||| Gli appunti sono occupati. Riprova.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Scegli il backup da ripristinare. Prima viene fatto un backup dei salvataggi attuali, quindi puoi annullare. Conserva o non conservare segna un backup in modo che non venga mai rimosso automaticamente.
Keep or stop keeping ||| Conserva o non conservare
The original backup is always kept. ||| Il backup originale viene sempre conservato.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {0} della release {1} non è lo stesso file scaricato in precedenza, quindi non è stato installato. La release potrebbe essere stata sostituita: controlla la sua pagina delle release.
Saves folder ||| Cartella dei salvataggi
Copy saves ||| Copia salvataggi
COPY SAVES TO ANOTHER RUNNER ||| COPIA I SALVATAGGI IN UN ALTRO RUNNER
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| Di chi sono i salvataggi mostrati da questa scheda: Darner, i runner basati su Victory (condividono una cartella dei salvataggi) o ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| Di chi sono le mod mostrate da questa scheda: Darner, i runner basati su Victory (condividono una cartella delle mod) o ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| Il runner che riceve una copia di questi salvataggi, così i tuoi progressi passano anche lì.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Copia i salvataggi qui sopra nel runner scelto. Prima viene fatto un backup dei suoi salvataggi, così puoi ripristinarli. Questi salvataggi non vengono modificati.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Copia i file delle mod che scegli (.dll e simili) nella cartella delle mod di questo runner.
Copies a mod's folder into this runner's mods folder. ||| Copia la cartella di una mod nella cartella delle mod di questo runner.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Elimina tutte le mod di questo runner, anche quelle disattivate. La cartella delle mod resta.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Togli la spunta a una mod per disattivarla: passa nella cartella mods.disabled accanto alla cartella delle mod, così il runner non la carica. Spuntala per riattivarla. Puoi anche trascinare file e cartelle di mod su questa scheda per aggiungerli; gli originali restano dove sono.
{0} has no saves to copy yet. ||| {0} non ha ancora salvataggi da copiare.
the {0} save profile of ReVIctory ||| il profilo di salvataggio {0} di ReVIctory
Copy the saves of {0} into {1}? ||| Copiare i salvataggi di {0} in {1}?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| Salvataggi di {0} copiati in {1}. Di quelli che c'erano è stato fatto un backup.
Copying the saves failed: ||| Copia dei salvataggi non riuscita:
There is already a mod called {0} in {1}. Remove one of them first. ||| In {1} c'è già una mod chiamata {0}. Rimuovine prima una delle due.
On: the runner loads it. Untick to turn it off. ||| Attivata: il runner la carica. Togli la spunta per disattivarla.
Off: kept in mods.disabled. Tick to turn it on. ||| Disattivata: tenuta in mods.disabled. Spuntala per attivarla.
Mods: {0} on, {1} off. ||| Mod: {0} attivate, {1} disattivate.
The first {0} are listed. ||| Sono elencati i primi {0}.
The mod could not be moved: ||| Non è stato possibile spostare la mod:
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| Eliminare definitivamente tutte le mod di {0}, anche quelle disattivate? Non si può annullare.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| Salvataggi pronti dalla cartella saves di github.com/isaac-btw/AmericasLauncher. Installa salvataggio selezionato mette quello scelto in Darner, nei runner basati su Victory o in ReVIctory (come profilo di salvataggio a sé). I salvataggi attuali vengono copiati prima di ogni installazione (si tengono i 5 più recenti), così puoi sceglierne uno da ripristinare. I salvataggi installati vengono conservati, così la scheda dei salvataggi può ricaricarne uno come salvataggio predefinito di un runner.
Move your settings ||| Sposta le tue impostazioni
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Esporta salva impostazioni, opzioni di avvio e loader in un unico file, per un nuovo PC o per condividere la tua configurazione. Salvataggi, mod e download non sono inclusi. Importa li applica; le cartelle che non esistono su questo PC restano come sono.
Export settings... ||| Esporta impostazioni...
Import settings... ||| Importa impostazioni...
Export settings ||| Esporta impostazioni
Import settings ||| Importa impostazioni
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Salva impostazioni, opzioni di avvio e loader in un file .zip. Contiene le cartelle che hai scelto, che possono includere il tuo nome utente di Windows: controllalo prima di condividerlo.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Applica impostazioni, opzioni di avvio e loader da un file esportato, poi riavvia SimpLoaderVI.
SimpLoaderVI settings ||| Impostazioni di SimpLoaderVI
Settings exported to {0}. ||| Impostazioni esportate in {0}.
The settings could not be exported: ||| Non è stato possibile esportare le impostazioni:
The settings could not be imported: ||| Non è stato possibile importare le impostazioni:
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| Applicare impostazioni, opzioni di avvio e loader da questo file? SimpLoaderVI si riavvia per usarli.
Loaders in the file: {0}. ||| Loader nel file: {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| {0} puntano a un programma che non è su questo PC; correggili nella pagina Loader.
These folders are not on this PC, so the ones set here stay: ||| Queste cartelle non sono su questo PC, quindi restano quelle impostate qui:
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Impostazioni importate. Chiudi e riavvia SimpLoaderVI per usarle tutte.
Launch from the tray menu ||| Avvia dal menu dell'area di notifica
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Aggiunge Avvia e il nome del runner al menu del clic destro dell'icona, così puoi avviarlo senza aprire la finestra.
The tray menu launches nothing. ||| Il menu dell'area di notifica non avvia nulla.
Right-click the tray icon and choose Launch {0}. ||| Fai clic destro sull'icona e scegli Avvia {0}.
Launch {0} ||| Avvia {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} non è ancora installato: installalo qui, poi il menu dell'area di notifica potrà avviarlo.
Other runners ||| Altri runner
Other runners: Custom Runners and the runners built from source ||| Altri runner: runner personalizzati e quelli compilati dal sorgente
YOUR GAME ||| IL TUO GIOCO
Restore previous build ||| Ripristina la build precedente
Show more ||| Mostra di più
Show less ||| Mostra meno
Shows the notes of the last five versions ||| Mostra le note delle ultime cinque versioni
Shows only the newest version's notes ||| Mostra solo le note della versione più recente
Full release history on GitHub ||| Cronologia completa delle versioni su GitHub
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Prima Nvidia - VIctory: ora si chiama Darner, ma funziona allo stesso modo. Ideale con Nvidia. Installa scarica il darner.exe più recente dalle release di Darner su git.gtahub.st; Avvia gioco lo avvia; il suo output è nella scheda Darner del pannello Attività.
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Apre il pannello Attività sull'output di ReVIctory (Ctrl+J).
Use ||| Usa
Puts this preset's arguments and variables in the boxes below ||| Inserisce argomenti e variabili di questo preset nei campi sotto
Save as preset… ||| Salva come preset…
Saves the selected runner's arguments and variables under a name ||| Salva con un nome gli argomenti e le variabili del runner selezionato
Deletes this preset ||| Elimina questo preset
Clean build files ||| Pulisci i file di build
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Elimina i file rimasti dalla build. Il runner continua a funzionare; la prossima build richiede più tempo.
Delete previous build ||| Elimina la build precedente
Deletes the build kept for Restore previous build. ||| Elimina la build conservata per Ripristina la build precedente.
Back up saves before updates ||| Backup dei salvataggi prima degli aggiornamenti
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Prima di aggiornare un runner, i suoi salvataggi vengono copiati in un backup e la copia viene verificata. Se il backup non riesce, l'aggiornamento si ferma.
Drag to resize ||| Trascina per ridimensionare
Report a problem ||| Segnala un problema
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Apre una segnalazione su GitHub con questo log. I dati personali sono nascosti e vedi tutto prima dell'invio.
Open in its own window ||| Apri in una finestra separata
Dock ||| Aggancia
Put the Activity panel back in the main window ||| Riporta il pannello Attività nella finestra principale
Using the preset {0}. ||| Preset {0} in uso.
Save as preset ||| Salva come preset
Preset name ||| Nome del preset
A preset name can be at most {0} characters. ||| Il nome di un preset può avere al massimo {0} caratteri.
Replace the preset {0}? ||| Sostituire il preset {0}?
A runner can have at most {0} presets. Delete one first. ||| Un runner può avere al massimo {0} preset. Eliminane prima uno.
Saved the preset {0}. ||| Preset {0} salvato.
Delete the preset {0}? ||| Eliminare il preset {0}?
Deleted the preset {0}. ||| Preset {0} eliminato.
Before the first install ||| Prima della prima installazione
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} è realizzato da altre persone, non da SimpLoaderVI. Viene scaricato da:
Nobody here checks its code. Install it only if you trust where it comes from. ||| Nessuno qui controlla il suo codice. Installalo solo se ti fidi della sua provenienza.
Install {0}? ||| Installare {0}?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Backup: non ci sono ancora salvataggi da copiare.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Salvataggi copiati e verificati prima dell'aggiornamento ({0} titolo/i). Ripristinali dalla pagina Salvataggi.
The saves could not be backed up, so the update was stopped: ||| Non è stato possibile copiare i salvataggi, quindi l'aggiornamento è stato fermato:
The saves could not be backed up, so {0} was not updated. ||| Non è stato possibile copiare i salvataggi, quindi {0} non è stato aggiornato.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Se continua a succedere, usa Segnala un problema in cima al pannello Attività. Vedi tutto prima che venga inviato qualcosa.
Open GitHub issue ||| Apri segnalazione GitHub
Copy ||| Copia
The browser could not be opened. Use Copy and paste the text into a new issue. ||| Impossibile aprire il browser. Usa Copia e incolla il testo in una nuova segnalazione.
Copied ||| Copiato
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Apre una nuova segnalazione su GitHub con il testo sotto. Cartelle, nomi utente e computer, indirizzi MAC e ID Steam sono nascosti. Non viene inviato nulla finché non premi Submit su GitHub, e lì puoi prima modificare il testo.
Build files ||| File di build
No previous build ||| Nessuna build precedente
Previous build ||| Build precedente
Delete {0}'s build files? ||| Eliminare i file di build di {0}?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| Il runner continua a funzionare. Il prossimo aggiornamento o build richiede più tempo, perché vengono ricreati.
Could not delete {0}'s build files: {1} ||| Impossibile eliminare i file di build di {0}: {1}
Could not delete {0}'s previous build: {1} ||| Impossibile eliminare la build precedente di {0}: {1}
{0}'s previous build ||| la build precedente di {0}
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Torna alla build precedente all'ultimo aggiornamento. La build attuale viene conservata, quindi puoi annullare allo stesso modo.
Go back to {0}'s previous build? ||| Tornare alla build precedente di {0}?
The current build is kept in its place, so this can be undone the same way. ||| La build attuale viene conservata al suo posto, quindi puoi annullare allo stesso modo.
Could not restore {0}'s previous build: {1} ||| Impossibile ripristinare la build precedente di {0}: {1}
{0}: the previous build is back in use. ||| {0}: la build precedente è di nuovo in uso.
PRESETS ||| PRESET
""";
}