// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Polish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PlData = """
# ---- sidebar and window
- New Update available ||| - Dostępna nowa aktualizacja
Minimize ||| Minimalizuj
Maximize / Restore ||| Maksymalizuj / Przywróć
Close ||| Zamknij
Github Page ||| Strona GitHub
Home ||| Główna
Launch ||| Uruchamianie
Save ||| Zapisz
Mods ||| Mody
Port Status ||| Status portów
Runners ||| Runnery
Settings ||| Ustawienia
Language ||| Język
A new launcher update is available ||| Dostępna jest nowa aktualizacja launchera
Questions & Requests? ||| Pytania i prośby?
Click here ||| Kliknij tutaj
# ---- launch page
Rename this runner ||| Zmień nazwę tego runnera
Launch options for this runner ||| Opcje uruchamiania dla tego runnera
Runner Status ||| Status runnera
Please select a runner ||| Wybierz runnera
Runner Settings ||| Ustawienia runnera
GPU: Off ||| GPU: wył.
Console: N/A ||| Konsola: nd.
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Wybierz kartę graficzną (AMD, Nvidia lub Wył.). Przy ustawieniu Wył. zalecane ustawienia są wyłączone.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Kliknij, aby przełączać między Xbox Series X, Xbox Series S i WYŁ dla tego runnera.
↻  Update Source ||| ↻  Aktualizuj źródła
Download or update the runner's source with git. Nothing is built or run. ||| Pobiera lub aktualizuje źródła runnera przez git. Nic nie jest budowane ani uruchamiane.
Install / Update ||| Zainstaluj / Aktualizuj
⚙  Build ||| ⚙  Zbuduj
Build the source that is already downloaded. The source is not updated. ||| Buduje już pobrane źródła. Źródła nie są aktualizowane.
▶  Launch Game ||| ▶  Uruchom grę
Emulator version: - ||| Wersja emulatora: -
Emulator version: not installed ||| Wersja emulatora: nie zainstalowano
Emulator version: unknown ||| Wersja emulatora: nieznana
Emulator version: {0} ||| Wersja emulatora: {0}
Source: {0} · not built yet ||| Źródła: {0} · jeszcze nie zbudowano
Source: {0} · built: {1} ||| Źródła: {0} · zbudowano: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Nie wybrano folderu gry ani pliku exe gry. Wybierz je w ustawieniach.
Send ||| Wyślij
Git is unavailable ||| Git jest niedostępny
Downloaded, not built ||| Pobrano, nie zbudowano
Not installed ||| Nie zainstalowano
Checking for updates... ||| Sprawdzanie aktualizacji...
Source newer than build ||| Źródła nowsze niż zbudowana wersja
Up to date ||| Aktualne
New update available ||| Dostępna nowa aktualizacja
Could not check for updates ||| Nie udało się sprawdzić aktualizacji
Best with Both ||| Najlepszy z: oba
Best with AMD ||| Najlepszy z: AMD
Best with Nvidia ||| Najlepszy z: Nvidia
Best with Unknown ||| Najlepszy z: nieznane
Custom GitHub Repository ||| Własne repozytorium GitHub
Custom Runner 1 ||| Własny runner 1
Custom Runner 2 ||| Własny runner 2
Custom Runner 3 ||| Własny runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Gotowy plik: „Zainstaluj najnowszą” lub „Zainstaluj starszą” pobiera leila.exe. Nic nie jest budowane.
Green: Runner is installed and up to date. ||| Zielony: runner jest zainstalowany i aktualny.
Red: Runner repository was deleted or is no longer working. ||| Czerwony: repozytorium runnera zostało usunięte lub już nie działa.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Żółty: nowe źródła w repozytorium (Aktualizuj źródła) lub pobrane, ale jeszcze nie zbudowane (Zbuduj).
Yellow: Runner is installed, but an update is available. ||| Żółty: runner jest zainstalowany, ale dostępna jest aktualizacja.
Black: Runner is not built yet. ||| Czarny: runner nie został jeszcze zbudowany.
Black: Runner is not installed yet. ||| Czarny: runner nie został jeszcze zainstalowany.
# ---- home
Welcome to Americas Launcher ||| Witamy w Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Zainstaluj runnera, wybierz ustawienia i uruchom własną kopię gry. Launcher jest darmowy i zawsze taki pozostanie.
Quick Play ||| Szybka gra
Start setup ||| Rozpocznij konfigurację
Check Update ||| Sprawdź aktualizację
Build ||| Zbuduj
Play ||| Graj
Update ||| Aktualizuj
Quick Play settings ||| Ustawienia szybkiej gry
Change Settings ||| Zmień ustawienia
New Setup ||| Nowa konfiguracja
Delete Setup ||| Usuń konfigurację
Planned / Future Updates ||| Planowane / przyszłe aktualizacje
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Z czasem będą dodawane kolejne języki launchera (angielski, rosyjski, hiszpański, francuski, turecki, polski, portugalski i chiński uproszczony są już dostępne).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Zostanie dodany runner Kelvaroq. Jest jeszcze tworzony przez swojego autora i pojawi się tutaj po publikacji.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Aktualizacje runnerów będą wspierane, a launcher będzie z nimi na bieżąco aktualizowany.
Release Notes ||| Informacje o wydaniu
Buy me a coffee ||| Postaw mi kawę
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Sprawdź aktualizację, Zbuduj, a następnie Graj.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Skonfiguruj raz: wybierz runnera i jego ustawienia. Potem wystarczy Sprawdź aktualizację, Zbuduj i Graj.
Darner has nothing to build: Update downloads darner.exe. ||| Darner nie ma nic do zbudowania: Aktualizuj pobiera darner.exe.
Setup saved. Press Check Update. ||| Konfiguracja zapisana. Naciśnij Sprawdź aktualizację.
Checking... ||| Sprawdzanie...
darner.exe is not downloaded yet. Press Update. ||| darner.exe nie został jeszcze pobrany. Naciśnij Aktualizuj.
A new release is available ({0}). Press Update. ||| Dostępne jest nowe wydanie ({0}). Naciśnij Aktualizuj.
A new release is available. Press Update. ||| Dostępne jest nowe wydanie. Naciśnij Aktualizuj.
Up to date. ||| Aktualne.
Not installed yet. Press Update to download it, then Build. ||| Jeszcze nie zainstalowano. Naciśnij Aktualizuj, aby pobrać, a następnie Zbuduj.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Ten własny runner nie ma jeszcze adresu URL GitHub. Użyj koła zębatego > Zmień ustawienia.
Could not read the latest release. ||| Nie udało się odczytać najnowszego wydania.
Could not check (offline or git missing). ||| Nie udało się sprawdzić (brak sieci lub brak git).
Could not check: {0} ||| Nie udało się sprawdzić: {0}
Rename runner ||| Zmień nazwę runnera
Name for this Custom Runner: ||| Nazwa tego własnego runnera:
OK ||| OK
Cancel ||| Anuluj
Next ||| Dalej
1. Choose the runner for Quick Play: ||| 1. Wybierz runnera do szybkiej gry:
Darner: DLSS settings ||| Darner: ustawienia DLSS
{0}: Custom Runner settings ||| {0}: ustawienia własnego runnera
{0}: Recommended settings & Launch options ||| {0}: zalecane ustawienia i opcje uruchamiania
Save and finish setup ||| Zapisz i zakończ konfigurację
Save and close ||| Zapisz i zamknij
Enter the GitHub URL of this Custom Runner first. ||| Najpierw wprowadź adres URL GitHub tego własnego runnera.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Usunąć konfigurację szybkiej gry? Zainstalowane runnery i ich ustawienia zostaną zachowane.
Start a new setup? It replaces the current one. ||| Rozpocząć nową konfigurację? Zastąpi ona obecną.
# ---- nvidia page
  by TrustNo1-Coder |||   autor: TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Dawniej Nvidia - VIctory: zmieniono nazwę na Darner, ale działa tak samo. Najlepszy z Nvidia. „Zainstaluj” pobiera najnowszy darner.exe z wydań Darner na git.gtahub.st; „Graj z Framegen” uruchamia go i pokazuje jego dziennik poniżej.
1. Get the runner ||| 1. Pobierz runnera
Install ▾ ||| Zainstaluj ▾
Install last ||| Zainstaluj najnowszą
Install old ||| Zainstaluj starszą
Downloads the newest darner.exe. ||| Pobiera najnowszy darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| „Zainstaluj najnowszą” pobiera najnowszy darner.exe. „Zainstaluj starszą” pozwala wybrać wcześniejsze wydanie. W obu przypadkach zapytamy, gdzie zapisać.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Wybierz wcześniejsze wydanie darner.exe — na wypadek, gdy najnowsze jest uszkodzone.
Install an older version ||| Instalacja starszej wersji
Choose a release of darner.exe to download: ||| Wybierz wydanie darner.exe do pobrania:
Loading releases... ||| Ładowanie wydań...
Could not load the releases: {0} ||| Nie udało się załadować wydań: {0}
No releases with a darner.exe were found. ||| Nie znaleziono wydań z plikiem darner.exe.
{0}  (installed) ||| {0}  (zainstalowano)
Checks whether the runner has a newer release. ||| Sprawdza, czy runner ma nowsze wydanie.
2. Play ||| 2. Graj
Play with Framegen ||| Graj z Framegen
Starts the downloaded darner.exe. ||| Uruchamia pobrany darner.exe.
Stop ||| Zatrzymaj
3. DLSS settings ||| 3. Ustawienia DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Te same ustawienia co w menu F1 gry, zapisywane w darner-settings.txt (zmieniane są tylko one; reszta pliku pozostaje bez zmian). Stosowane przy następnym uruchomieniu.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Aby zmienić te ustawienia, zainstaluj runnera Darner i uruchom grę raz. Plik ustawień tworzy się automatycznie przy uruchomieniu.
FRAME GEN TYPE ||| TYP GENEROWANIA KLATEK
FRAME RATE CAP ||| LIMIT KLATEK
CONSOLE ||| KONSOLA
SERIES X PICTURE ||| OBRAZ SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| OBRAZ SERIES S (ustawia tryb DLSS)
DLSS MODEL ||| MODEL DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Mod, spoza tego projektu: generowanie klatek DLSS na kartach RTX 20 i 30.
FPS at the top ||| FPS na górze
Shows the frame rate at the top of the picture. ||| Pokazuje liczbę klatek na górze obrazu.
Stats panel (F3) ||| Panel statystyk (F3)
The stats panel in the game. ||| Panel statystyk w grze.
Fullscreen (no border) ||| Pełny ekran (bez ramki)
Mouse capture ||| Przechwytywanie myszy
Mouse and keyboard ||| Mysz i klawiatura
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Gra z myszą i klawiaturą (klawisze zmienisz w grze: F1 > KEY BINDINGS).
Keybinds ||| Klawisze
Preload shaders (next start only) ||| Wstępne ładowanie shaderów (tylko następny start)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Tworzy wszystkie shadery przed startem gry: trochę to trwa, czasem długo. Wykonywane raz, przy następnym „Graj z Framegen”.
Other settings ||| Inne ustawienia
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Reszta menu F1 gry: poprawki obrazu, sterowanie i przełączniki wydajności. Zapisywane tym samym przyciskiem Zapisz ustawienia.
Save settings ||| Zapisz ustawienia
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Wskazówka: gdy jesteś już w grze, naciśnij F1, aby otworzyć jej własne menu ustawień (DLSS, generowanie klatek, limit klatek i więcej).
Log ||| Dziennik
Installed: {0} (release {1}) ||| Zainstalowano: {0} (wydanie {1})
Installed: {0} ||| Zainstalowano: {0}
Not installed yet. Click Install. ||| Jeszcze nie zainstalowano. Kliknij Zainstaluj.
Downloading darner.exe... ||| Pobieranie darner.exe...
Downloading darner.exe... {n0}% ||| Pobieranie darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Pobieranie darner.exe... {n0} MB
Install failed: {0} ||| Instalacja nie powiodła się: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Najnowsze wydanie: {0}. Zainstalowana wersja jest nieznana: kliknij Zainstaluj, aby zaktualizować.
Up to date (release {0}). ||| Aktualne (wydanie {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Dostępna jest aktualizacja ({0} -> {1}). Kliknij Zainstaluj, aby zaktualizować.
Could not check (offline?). ||| Nie udało się sprawdzić (brak sieci?).
Loaded from {0} ||| Wczytano z {0}
Saved. Applies at the next start of darner.exe. ||| Zapisano. Zostanie zastosowane przy następnym uruchomieniu darner.exe.
Could not save: {0} ||| Nie udało się zapisać: {0}
Choose the folder with your game files and exe ||| Wybierz folder z plikami gry i plikiem exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe trzeba pobrać do folderu, w którym znajdują się pliki gry i jej plik exe (folder zawierający game_scarlett_master.exe).
Next, choose that folder. ||| Teraz wybierz ten folder.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Domyślne ustawienia myszy i klawiatury (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Włącz „Mysz i klawiatura” i zapisz. W grze naciśnij F1 > Key bindings (mouse and keyboard), aby zmienić klawisze. Są zapisywane w bindings.ini w {0}.
Sensitivity ||| Czułość
Move up ||| Ruch do przodu
Move down ||| Ruch do tyłu
Move left ||| Ruch w lewo
Move right ||| Ruch w prawo
Right trigger (RT) ||| Prawy spust (RT)
Left trigger (LT) ||| Lewy spust (LT)
Left bumper (LB) ||| Lewy bumper (LB)
Right bumper (RB) ||| Prawy bumper (RB)
Left stick click (LS) ||| Kliknięcie lewego drążka (LS)
Right stick click (RS) ||| Kliknięcie prawego drążka (RS)
Menu ||| Menu
View ||| Widok
D-pad up ||| Krzyżak w górę
D-pad down ||| Krzyżak w dół
D-pad left ||| Krzyżak w lewo
D-pad right ||| Krzyżak w prawo
# ---- port status
Data is fetched live from  ||| Dane pobierane są na żywo z
Loading... ||| Ładowanie...
Refresh ||| Odśwież
Overall progress · closest effort to playable ||| Ogólny postęp · najbliżej grywalności
Top 3 avg: --% ||| Średnia top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Średnia top 3: {0}% · Osiągnięto: {1}
Story progress ||| Postęp fabuły
Rendering ||| Renderowanie
Performance ||| Wydajność
Stability ||| Stabilność
What changed ||| Co się zmieniło
Click any runner to open its GitHub repository in your browser. ||| Kliknij dowolnego runnera, aby otworzyć jego repozytorium GitHub w przeglądarce.
Open GitHub ↗ ||| Otwórz GitHub ↗
Standalone program. Opens its GitHub repository. ||| Samodzielny program. Otwiera jego repozytorium GitHub.
Report a test ||| Zgłoś test
Failed to load: {0} ||| Nie udało się załadować: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Tę stronę obsługują wszystkie runnery oparte na Victory.
Save folder ||| Folder zapisów
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Znajdowany automatycznie: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Title ID jest inny na każdym komputerze, więc launcher ustala go za Ciebie. Jeśli jest ich kilka, możesz wybrać, którego tytułu używać.
Open save folder ||| Otwórz folder zapisów
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Zainstaluj runnera Darner i uruchom grę raz; folder tworzy się automatycznie.
Only works with the Darner based runner. ||| Działa tylko z runnerem opartym na Darner.
Mods folder ||| Folder modów
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Launcher tworzy go, jeśli go nie ma. Runner ładuje każdy plik .dll z niego przy następnym uruchomieniu. Folderu nie można tu zmienić.
Open mods folder ||| Otwórz folder modów
No mods are installed. ||| Nie zainstalowano żadnych modów.
Installed in the mods folder: {0} ||| Zainstalowane w folderze modów: {0}
The mods folder could not be created: {0} ||| Nie udało się utworzyć folderu modów: {0}
Open folder ||| Otwórz folder
Could not open the folder: {0} ||| Nie udało się otworzyć folderu: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Skonfiguruj folder gry, ścieżkę do pliku wykonywalnego, pamięć i aktualizacje launchera.
Check for Updates ||| Sprawdź aktualizacje
Auto Update: OFF ||| Autoaktualizacja: WYŁ
Auto Update: ON ||| Autoaktualizacja: WŁ
Current version ||| Bieżąca wersja
Current version: v{0} ||| Bieżąca wersja: v{0}
Update Now ||| Aktualizuj teraz
Game Folder ||| Folder gry
Select Game Folder ||| Wybierz folder gry
Game Executable ||| Plik wykonywalny gry
Select Game Exe ||| Wybierz exe gry
Custom Runners ||| Własne runnery
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Trzy sloty na własne runnery. Wprowadź adres URL repozytorium GitHub bez „.git” na końcu. Przykład: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Zalecane ustawienia i opcje uruchamiania
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| To, co zaleca projekt każdego runnera (wybierz GPU na ekranie uruchamiania) oraz Twoje dodatkowe argumenty i zmienne. Twoje mają pierwszeństwo przed zalecanymi.
Recommended settings ||| Zalecane ustawienia
Recommended settings: ON ||| Zalecane ustawienia: WŁ
Recommended settings: OFF ||| Zalecane ustawienia: WYŁ
Launch options ||| Opcje uruchamiania
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| DODATKOWE ARGUMENTY
Added after the runner's own arguments, e.g. --console series-s ||| Dodawane po własnych argumentach runnera, np. --console series-s
ENVIRONMENT VARIABLES ||| ZMIENNE ŚRODOWISKOWE
Name ||| Nazwa
Value ||| Wartość
Remove ||| Usuń
None yet. Add one, or paste a list of NAME=value lines. ||| Jeszcze nic. Dodaj zmienną lub wklej listę wierszy NAZWA=wartość.
+ Add ||| + Dodaj
Add a variable ||| Dodaj zmienną
Paste list ||| Wklej listę
Add NAME=value lines from the clipboard ||| Dodaj wiersze NAZWA=wartość ze schowka
Copy list ||| Kopiuj listę
Copy these variables as NAME=value lines ||| Skopiuj te zmienne jako wiersze NAZWA=wartość
Remove all ||| Usuń wszystkie
Remove every variable for this runner ||| Usuń wszystkie zmienne tego runnera
Storage & Cache ||| Pamięć i pamięć podręczna
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Zainstalowane runnery, pamięć podręczna potoków / shaderów i własne foldery. Cool Start resetuje wszystko.
Cool Start (Reset) ||| Cool Start (reset)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Usuń wszystkie runnery, pamięć podręczną i pliki lokalne Americas Launcher, aby zacząć od nowa
Refresh Sizes ||| Odśwież rozmiary
Custom Directories ||| Własne foldery
Runners Folder ||| Folder runnerów
Browse... ||| Przeglądaj...
Reset ||| Resetuj
Pipeline Cache ||| Pamięć podręczna potoków
Pipeline / Shader Cache ||| Pamięć podręczna potoków / shaderów
Delete Cache ||| Usuń pamięć podręczną
Installed Runners ||| Zainstalowane runnery
Delete ||| Usuń
Review Before Build: OFF ||| Przegląd przed budową: WYŁ
Review Before Build: ON ||| Przegląd przed budową: WŁ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Dzieli „Zainstaluj / Aktualizuj” na „Aktualizuj źródła” (pobiera runnera przez git, nic nie buduje ani nie uruchamia) i „Zbuduj” (buduje pobrane źródła bez ich aktualizacji), aby nowy kod runnera można było sprawdzić przed zbudowaniem.
Select Custom Runners Directory ||| Wybierz folder na własne runnery
Select Custom Pipeline / Shader Cache Directory ||| Wybierz folder na pamięć podręczną potoków / shaderów
Select the game folder ||| Wybierz folder gry
Select the game exe (Game.exe) ||| Wybierz exe gry (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Zalecane ustawienia są wyłączone dla Darner (runner sam zarządza swoimi ustawieniami).
GPU is set to Off — recommended settings are disabled. ||| GPU ustawiono na Wył. — zalecane ustawienia są wyłączone.
This runner has no recommended settings. ||| Ten runner nie ma zalecanych ustawień.
Arguments: {0} ||| Argumenty: {0}
Environment variables: none. ||| Zmienne środowiskowe: brak.
Environment variables: ||| Zmienne środowiskowe:
No runners are installed yet. Install one on the Launch page first. ||| Nie zainstalowano jeszcze żadnych runnerów. Najpierw zainstaluj jednego na stronie uruchamiania.
Nothing to paste: copy lines like NAME=value first. ||| Nie ma czego wkleić: najpierw skopiuj wiersze typu NAZWA=wartość.
Nothing to copy yet. ||| Nie ma jeszcze czego kopiować.
Copied {n0} variable(s) to the clipboard. ||| Skopiowano do schowka zmienne: {n0}.
Could not copy: {0} ||| Nie udało się skopiować: {0}
Not saved: {0} ||| Nie zapisano: {0}
Saved. No launch options. It starts normally. ||| Zapisano. Brak opcji uruchamiania. Startuje normalnie.
No launch options. It starts normally. ||| Brak opcji uruchamiania. Startuje normalnie.
Saved. {n0} variable(s), arguments: {1}. ||| Zapisano. Zmienne: {n0}, argumenty: {1}.
Saved. {n0} variable(s). ||| Zapisano. Zmienne: {n0}.
{n0} variable(s), arguments: {1}. ||| Zmienne: {n0}, argumenty: {1}.
{n0} variable(s). ||| Zmienne: {n0}.
Add a name. ||| Podaj nazwę.
A name cannot contain =. ||| Nazwa nie może zawierać znaku =.
This name is already in a row above. ||| Ta nazwa jest już w wierszu powyżej.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nie opublikowano jeszcze żadnych wydań (bieżąca: v{0}).
Update available: {0} (current: v{1}). ||| Dostępna aktualizacja: {0} (bieżąca: v{1}).
You are up to date (v{0}). ||| Masz aktualną wersję (v{0}).
Latest release: {0} (current: v{1}). ||| Najnowsze wydanie: {0} (bieżąca: v{1}).
Could not check for updates: {0} ||| Nie udało się sprawdzić aktualizacji: {0}
Update failed: {0} ||| Aktualizacja nie powiodła się: {0}
Update {0} found, but its download is not ready yet. ||| Znaleziono aktualizację {0}, ale plik do pobrania nie jest jeszcze gotowy.
Updating to {0}... the launcher restarts by itself. ||| Aktualizacja do {0}... launcher uruchomi się ponownie samodzielnie.
Updating to {0}: {1} ||| Aktualizacja do {0}: {1}
Auto Update failed: {0} ||| Autoaktualizacja nie powiodła się: {0}
Downloading update... ||| Pobieranie aktualizacji...
Extracting update... ||| Rozpakowywanie aktualizacji...
Restarting launcher... ||| Ponowne uruchamianie launchera...
Downloading update... {0}% ||| Pobieranie aktualizacji... {0}%
Checking the download... ||| Sprawdzanie pobranego pliku...
Installing update... ||| Instalowanie aktualizacji...
Restore previous version ||| Przywróć poprzednią wersję
Puts back the version you had before the last update and restarts. ||| Przywraca wersję sprzed ostatniej aktualizacji i uruchamia ponownie.
Restore v{0} ||| Przywróć v{0}
Updated from v{0} to v{1}. ||| Zaktualizowano z v{0} do v{1}.
Updated to v{0}. ||| Zaktualizowano do v{0}.
Put SimpLoaderVI v{0} back and restart? ||| Przywrócić SimpLoaderVI v{0} i uruchomić ponownie?
Restore failed: {0} ||| Przywracanie nie powiodło się: {0}
Install SimpLoaderVI {0} now? ||| Zainstalować teraz SimpLoaderVI {0}?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI pobierze i sprawdzi instalator, zamknie się, zainstaluje go po cichu i otworzy ponownie.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI pobierze i sprawdzi aktualizację, podmieni swoje pliki programu i uruchomi się ponownie. Obecna wersja zostaje zachowana, więc można ją przywrócić.
Your settings, loaders, saves and mods are not changed. ||| Twoje ustawienia, loadery, zapisy i mody nie są zmieniane.
Update SimpLoaderVI ||| Aktualizuj SimpLoaderVI
Updating SimpLoaderVI ||| Aktualizacja SimpLoaderVI
Restoring the previous version ||| Przywracanie poprzedniej wersji
Updating to {0}... SimpLoaderVI restarts by itself. ||| Aktualizacja do {0}... SimpLoaderVI uruchomi się ponownie sam.
it took too long. Nothing was installed. ||| trwało to zbyt długo. Nic nie zostało zainstalowane.
GitHub did not answer in time. ||| GitHub nie odpowiedział na czas.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Dostępna aktualizacja: {0} (obecna: v{1}). Jej pobieranie nie jest jeszcze gotowe.
Checking the release checksums... ||| Sprawdzanie sum kontrolnych wydania...
Unpacking the update... ||| Rozpakowywanie aktualizacji...
Starting the installer... ||| Uruchamianie instalatora...
GitHub is limiting update checks right now. Try again later. ||| GitHub ogranicza teraz sprawdzanie aktualizacji. Spróbuj później.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Ta kopia SimpLoaderVI nie może sama się zaktualizować. Pobierz nową wersję ze strony wydania.
# ---- dialogs
Error ||| Błąd
Cool Start (Clean Reset) ||| Cool Start (pełny reset)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start usunie wszystkie zainstalowane runnery (Victory / XCL), pamięć podręczną potoków/shaderów i zresetuje pliki lokalne Americas Launcher.
Are you sure you want to start fresh? ||| Czy na pewno chcesz zacząć od nowa?
Cool Start complete. All runners and local files have been reset. ||| Cool Start zakończony. Wszystkie runnery i pliki lokalne zostały zresetowane.
Cool Start failed: {0} ||| Cool Start nie powiódł się: {0}
Remove all {n0} environment variable(s) for {1}? ||| Usunąć wszystkie zmienne środowiskowe ({n0}) dla {1}?
Remove all variables ||| Usuń wszystkie zmienne
Failed to delete pipeline cache: {0} ||| Nie udało się usunąć pamięci podręcznej potoków: {0}
Failed to delete {0}: {1} ||| Nie udało się usunąć {0}: {1}
No GitHub URL is set for this runner yet. ||| Dla tego runnera nie ustawiono jeszcze adresu URL GitHub.
Could not open browser: {0} ||| Nie udało się otworzyć przeglądarki: {0}
Before you launch ||| Przed uruchomieniem
Before the game starts: ||| Zanim gra się uruchomi:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Opcja Pipeline już nie istnieje. Gra sama zbiera pamięć podręczną podczas grania. Do drugiego lub trzeciego uruchomienia potoki zostają zbudowane.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Opcja Xbox Series S / X nie działa z niektórymi runnerami. Jeśli pojawi się czarny ekran lub awaria, spróbuj drugiej wersji Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Zaleca się używanie zalecanych ustawień każdego runnera. Zalecane ustawienia i ich działanie zobaczysz w Ustawieniach.
What limits FPS (F2) ||| Co ogranicza FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Wiersz u góry pokazuje, co ogranicza liczbę klatek (karta, procesor, wciąż tworzone shadery) i co może pomóc. F2 włącza i wyłącza go podczas grania.
Controls ||| Sterowanie
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: podpowiedzi kontrolera, a przy włączonej myszy i klawiaturze — klawiaturowe. Gamepad, DualSense: tylko kontrolery. Keyboard: gra zawsze widzi klawiaturę i mysz.
Vehicle auto-center ||| Autocentrowanie w pojeździe
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Wł.: gra odchyla kamerę z powrotem za pojazd, którym jedziesz. Wył.: kamera pozostaje tam, gdzie ją obróciłeś.
English keyboard ||| Angielski układ klawiatury
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Wł.: w oknie gry używany jest angielski układ klawiatury, aby wprowadzanie w innym języku nie przejmowało klawiszy.
GPU (part of its name) ||| GPU (część nazwy)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Która karta graficzna uruchamia grę na komputerze z kilkoma kartami. Auto pozostawia wybór Windows i grze.
Frame gen paused in movies ||| Generowanie klatek wstrzymane w filmach
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Wł.: generowanie klatek jest wstrzymywane, gdy gra odtwarza film. W świecie gry gra pracuje nad filmem niemal w każdej klatce, więc „wł.” może pozostawić generowanie klatek wyłączone przez cały czas.
Force 3x on RTX 40 (mod) ||| Wymuś 3x na RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generowanie klatek DLSS 3x przez MFG unlocker (mod). Brak flip metering na RTX 40: tempo klatek mniej równe niż przy 2x. Jeśli karta daje mniej, pozostaje 2x. Stosowane przy następnym uruchomieniu.
Light estimate ||| Szacowanie światła
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Światło dla miejsc, które gra oświetla śledzeniem promieni, tworzone bez niego. Wyższe jest jaśniejsze w cieniu. Off: brak, więc pomieszczenia i cienie są ciemniejsze.
Gray shadow lift ||| Rozjaśnienie szarych cieni
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Rozjaśnia ciemne piksele sceny przed interfejsem. 0% to wył., 100% to maksymalne rozjaśnienie. Stosowane na bieżąco i zapisywane bez ponownego uruchamiania.
Neutral probe light ||| Neutralne światło sond
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Wł.: zwykłe szare światło tam, gdzie szacowanie światła go nie ma, zamiast kolorowego odcienia. Bez efektu przy włączonym śledzeniu promieni lub wyłączonym szacowaniu światła.
Reflection estimate ||| Szacowanie odbić
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Wł.: odbicia otrzymują namiastkę tego, co by pokazały, zamiast nieba. Mogą przyjmować dziwne kolory: wyłącz, jeśli odbicia wyglądają źle.
Fog cap ||| Limit światła mgły
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Najwięcej światła, jakie mogą mieć mgła i zamglenie. Niżej — mgła nie świeci zbyt jasno. None: tak, jak robi to gra.
Ray tracing ||| Śledzenie promieni
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Śledzenie promieni w grze: światło, cienie, odbicia. Wygląda najlepiej, ale jest wolniejsze i potrzebuje więcej pamięci karty. Off: zastępuje je szacowanie światła.
Water light ||| Światło wody
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Wł.: woda otrzymuje światło własnej głębi. Wył.: woda jest ciemniejsza i bardziej niebieska, nieco szybciej.
Face relocation and heat haze ||| Przenoszenie twarzy i drżenie powietrza
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: dwa kroki gry są pomijane — przenoszenie twarzy i drżenie powietrza. Szybciej; na niektórych kartach psuły obraz. Run: gra wykonuje oba.
Repainted textures ||| Przemalowane tekstury
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Tekstury, które gra przemalowuje po cichu, są sprawdzane tak często. Częściej — zmiany widać szybciej, ale kosztuje to czas. Off: zwykłe sprawdzenia.
Early depth test ||| Wczesny test głębi
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Wł.: piksele ukryte za innymi są odrzucane przed pokolorowaniem, jak na konsoli. Szybciej. Wył. służy do testów.
Skip big copy-backs ||| Pomijaj duże kopie zwrotne
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Wł.: to, co shadery zapisują do dużych buforów, zostaje na karcie i nie jest kopiowane z powrotem do komputera w każdej klatce. Szybciej. Wyłączaj tylko po to, by sprawdzić brakujący fragment obrazu.
Soft views (no cut freezes) ||| Miękkie widoki (bez zacięć na przerywnikach)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Wł.: pamięć, którą gra mapuje dwukrotnie, jest przechowywana jako kopie, a nie jako widoki okien, które zawieszały grę na przerywnikach.
Texture no wait ||| Tekstury bez oczekiwania
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Wł.: wciąż ładująca się tekstura jest pokazywana w takim stanie, w jakim jest, bez czekania. Mniej przestojów, przez chwilę rozmyta tekstura.
Relay (speed, triangles) ||| Przekazywanie (szybkość, trójkąty)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Wysyła rysowanie gry do karty z naszego wątku. Wyższe poziomy są szybsze i na niektórych komputerach mogą pokazywać uszkodzone trójkąty: jeśli tak, zmniejsz.
Card steps ||| Kroki na karcie
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Kroki, które czekały na kartę na procesorze, są wykonywane na karcie po kolei. Wyższe poziomy są szybsze: zmniejsz, jeśli obraz się psuje.
Constants after placed copies ||| Stałe po umieszczonych kopiach
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Wł.: wypełnienie, które odczytuje to, co właśnie zapisała kopia, pobiera to z karty, a nie po oczekiwaniu. Szybsze na niektórych komputerach.
Narrow GPU barriers ||| Wąskie bariery GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Wł.: oczekiwania między pracą GPU obejmują tylko to, co jest używane, a nie wszystko. Może być szybsze. Test: wyłącz, jeśli obraz się psuje.
Indirect batch ||| Partie pośrednich wywołań
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Rysunki, których obliczenie gra zleca karcie, są wysyłane w partiach. Wyższe poziomy łączą więcej: szybciej. Zmniejsz, jeśli znikają fragmenty obrazu.
Card compares from (KB) ||| Porównania na karcie od (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Najmniejszy bufor gry sprawdzany pod kątem zmian na karcie zamiast na procesorze. 64 sprawdza ich tam więcej: mniej czasu procesora, więcej pamięci karty.
Constants heap in place ||| Sterta stałych w miejscu
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Wł.: mała sterta graficzna gry znajduje się w pamięci karty w miejscu, a nie jako kopie. Test: wyłącz, jeśli obraz się psuje.
Thin lists ||| Cienkie listy
Video memory limit ||| Limit pamięci wideo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Ogranicza pamięć wideo używaną przez grę, zostawiając miejsce dla innych programów. Liczba w MB, co najmniej 2048. Puste: budżet Windows.
Clear shader cache ||| Wyczyść pamięć podręczną shaderów
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Wł.: usuwa przetłumaczone shadery przy starcie, aby zostały zbudowane ponownie. Użyj, gdy aktualizacja popsuła obraz.
Preload shaders ||| Wstępne ładowanie shaderów
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Wł.: buduje wszystkie shadery przed startem gry. Później mniej zacięć, ale długie pierwsze oczekiwanie.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Wł.: wywołania rysowania gry są rejestrowane w naszych wątkach. Zwykle szybciej. Potrzebuje tego generowanie klatek — lub asynchronicznego wysyłania.
Join parts ||| Łączenie części
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Ile części pracy gry jest wysyłanych do karty jako jedna. 8 wysyła mniej, większych porcji: mniej czasu procesora.
Async submit (frame gen without thin) ||| Wysyłanie asynchroniczne (gen. klatek bez cienkich list)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Wł.: praca dla karty jest wysyłana z naszego wątku, po kolei. Pozwala generowaniu klatek działać przy wyłączonych cienkich listach.
Controls and display ||| Sterowanie i ekran
Frame generation ||| Generowanie klatek
Performance (advanced) ||| Wydajność (zaawansowane)
Picture ||| Obraz
Hardware ray tracing ||| Sprzętowe śledzenie promieni
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Promienie gry na rdzeniach śledzenia promieni karty. Próba: zamiast Śledzenia promieni powyżej, nie razem z nim. Shadery śledzenia promieni są tłumaczone ponownie.
More options ||| Więcej opcji
Delete darner.exe in folder ||| Usuń darner.exe w folderze
Deletes the darner.exe in the folder you chose. ||| Usuwa darner.exe w wybranym przez Ciebie folderze.
Stop the game before deleting darner.exe. ||| Zatrzymaj grę przed usunięciem darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Nie ma jeszcze darner.exe do usunięcia. Najpierw zainstaluj runnera.
Could not delete darner.exe: {0} ||| Nie udało się usunąć darner.exe: {0}
1. Custom Runner 1 ||| 1. Własny runner 1
2. Custom Runner 2 ||| 2. Własny runner 2
3. Custom Runner 3 ||| 3. Własny runner 3
1. Get FoxHound ||| 1. Pobierz FoxHound
1080p to 1440p ||| 1080p do 1440p
1113x626 (Balanced) ||| 1113x626 (Zrównoważony)
1280x720 (Quality) ||| 1280x720 (Jakość)
2. Game Settings ||| 2. Ustawienia gry
3. Settings ||| 3. Ustawienia
30 (the game) ||| 30 (gra)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra wydajność, najszybszy)
6x (most) ||| 6x (maksimum)
960x540 (Performance) ||| 960x540 (Wydajność)
Auto ||| Auto
Auto (by mode) ||| Auto (wg trybu)
Balanced ||| Zrównoważony
DARK AREAS (number, e.g. 0.8) ||| CIEMNE OBSZARY (liczba, np. 0.8)
DISPLAY ||| EKRAN
DLAA (native) ||| DLAA (natywny)
Default ||| Domyślny
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Pobiera foxhound-windows-x64.zip z najnowszego wydania i rozpakowuje go.
FSR 3 (older cards) ||| FSR 3 (starsze karty)
Full (default) ||| Pełna (domyślnie)
Half ||| Połowiczna
High ||| Wysoka
Install ||| Zainstaluj
LOG (e.g. warn) ||| LOG (np. warn)
Launch Game ||| Uruchom grę
Low ||| Niska
Medium ||| Średnia
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Wymaga ponownego uruchomienia. Ekrany ładowania i grafika menu pozostają w pełnej rozdzielczości przy każdym ustawieniu.
None ||| Brak
Off ||| Wył.
Open FoxHound ||| Otwórz FoxHound
PROCESS PRIORITY ||| PRIORYTET PROCESU
PROFILE ||| PROFIL
Quality ||| Jakość
RESOLUTION ||| ROZDZIELCZOŚĆ
Releases page ||| Strona wydań
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Działa samodzielnie. „Zainstaluj” pobiera archiwum zip FoxHound i rozpakowuje je; „Otwórz FoxHound” uruchamia Foxhound.exe, który ma własne okno ustawień (w grze naciśnij F1, aby otworzyć jej ustawienia).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| FOLDER STREAMLINE (dla DLSS; bin\x64 z SDK Streamline firmy NVIDIA)
Series S (faster) ||| Series S (szybciej)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Uruchamia Foxhound.exe. Jego ustawienia (rozdzielczość, DLSS, foldery...) znajdują się w jego własnym oknie.
TEXTURE LOADING ||| ŁADOWANIE TEKSTUR
TEXTURE QUALITY (lower uses less video memory) ||| JAKOŚĆ TEKSTUR (niższa zużywa mniej pamięci wideo)
Ultra Performance ||| Ultra wydajność
VRAM LIMIT (GB, or auto) ||| LIMIT VRAM (GB lub auto)
WATER (value from launcher.ini) ||| WODA (wartość z launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Zapisywane bez zmian. Użyj wartości, którą już masz w launcher.ini.
Americas Launcher crashed ||| Americas Launcher uległ awarii
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Włącz „Mysz i klawiatura” i zapisz. W grze naciśnij F1 > Key bindings (mouse and keyboard), aby zmienić klawisze.
Could not save: ||| Nie udało się zapisać:
Downloading FoxHound... ||| Pobieranie FoxHound...
Game exe (game_scarlett_master.exe) ||| Exe gry (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Najpierw uruchom Foxhound.exe raz: wtedy tworzony jest plik ustawień.
Saved. FoxHound uses them the next time it starts. ||| Zapisano. FoxHound użyje ich przy następnym uruchomieniu.
Streamline folder (bin\x64) ||| Folder Streamline (bin\x64)
Unpacking... ||| Rozpakowywanie...
The mods folder could not be created: ||| Nie udało się utworzyć folderu modów:
Could not check: ||| Nie udało się sprawdzić:
Custom Runner ||| Własny runner
Auto Update failed: ||| Autoaktualizacja nie powiodła się:
Could not check for updates: ||| Nie udało się sprawdzić aktualizacji:
Failed to load: ||| Nie udało się załadować:
Install failed: ||| Instalacja nie powiodła się:
Loaded from ||| Wczytano z
Update failed: ||| Aktualizacja nie powiodła się:
Could not load the FoxHound releases: {0} ||| Nie udało się wczytać wydań FoxHound: {0}
(experimental) ||| (eksperymentalne)
(installed) ||| (zainstalowana)
No releases with a foxhound zip were found. ||| Nie znaleziono wydań z plikiem zip foxhound.
Choose a FoxHound release to download: ||| Wybierz wydanie FoxHound do pobrania:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| „Instaluj najnowszą” pobiera najnowszy stabilny FoxHound. „Instaluj starą” pozwala wybrać dowolne wydanie, także eksperymentalne.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Pobiera najnowszy stabilny foxhound-windows-x64.zip. Wydania eksperymentalne nie są używane.
Pick any FoxHound release, including experimental ones. ||| Wybierz dowolne wydanie FoxHound, także eksperymentalne.
Darner Save ||| Zapisy Darner
VIctory Based Runners Save ||| Zapisy runnerów opartych na VIctory
Darner Mods ||| Mody Darner
VIctory Based Runners Mods ||| Mody runnerów opartych na VIctory
Works with the Victory based runners. ||| Działa z runnerami opartymi na Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Uruchom runner oparty na Victory raz; folder tworzy się automatycznie.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Znajdowany automatycznie: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID jest inny na każdym komputerze, więc launcher szuka go za Ciebie. Jeśli jest ich kilka, możesz wybrać, którego tytułu używać.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Pokaż lub ukryj nawigację (Ctrl+B)
Cancel download ||| Anuluj pobieranie
Stop the download that is running ||| Zatrzymuje trwające pobieranie
Activity ||| Aktywność
Toggle activity panel (Ctrl+J) ||| Pokaż lub ukryj panel aktywności (Ctrl+J)
Hide activity ||| Ukryj aktywność
Close activity ||| Zamknij aktywność
Local loaders and runners ||| Lokalne loadery i runnery
Local Loaders ||| Lokalne loadery
Saves ||| Zapisy
Sources ||| Źródła
A launcher update is available ||| Dostępna jest aktualizacja launchera
Based on Americas Launcher ||| Na podstawie Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Dodaj pliki .bat, .cmd lub .exe, które już są na komputerze. Dodawaj tylko zaufane pliki: działają z Twoimi obecnymi uprawnieniami.
Add Loader ||| Dodaj loader
_Name ||| _Nazwa
_Loader file ||| _Plik loadera
_Working folder (optional) ||| _Folder roboczy (opcjonalnie)
Leave blank to use the loader's folder. ||| Zostaw puste, aby użyć folderu loadera.
_Arguments (one per line) ||| _Argumenty (jeden w wierszu)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Wpisz każdy argument w osobnym wierszu, bez cudzysłowów. Spacje w wierszu zostają razem. Puste wiersze są pomijane. Pliki wsadowe przyjmują tylko proste wartości: bez cudzysłowów, %, !, ^, &, |, < ani >.
Show console window (for console programs and scripts) ||| Pokaż okno konsoli (dla programów konsolowych i skryptów)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Zapisz zmiany przed uruchomieniem. Usunięcie loadera usuwa tylko ten zapisany wpis; jego pliki zostają na dysku.
No loaders yet. Choose Add Loader to get started. ||| Brak loaderów. Wybierz Dodaj loader, aby zacząć.
Save Loader ||| Zapisz loader
Save and launch ||| Zapisz i uruchom
Saves any changes to this loader, then starts it. ||| Zapisuje zmiany tego loadera, a potem go uruchamia.
Stop Loader ||| Zatrzymaj loader
Remove Entry ||| Usuń wpis
Remove loader entry ||| Usuń wpis loadera
Edit settings or launch this saved loader. ||| Edytuj ustawienia lub uruchom ten zapisany loader.
Discard the unsaved loader changes? ||| Odrzucić niezapisane zmiany loadera?
Choose Add Loader to create an entry. ||| Wybierz Dodaj loader, aby utworzyć wpis.
Browse to a loader, give it a name, then choose Save Loader. ||| Wskaż loader, nadaj mu nazwę i wybierz Zapisz loader.
Choose a local loader ||| Wybierz lokalny loader
Choose the loader's working folder ||| Wybierz folder roboczy loadera
Loader saved. Ready to launch. ||| Loader zapisany. Gotowy do uruchomienia.
Could not save loader: {0} ||| Nie można zapisać loadera: {0}
Entry removed. No files were deleted. ||| Wpis usunięty. Żadne pliki nie zostały usunięte.
Could not remove entry: {0} ||| Nie można usunąć wpisu: {0}
Could not run loader: {0} ||| Nie można uruchomić loadera: {0}
Stopping loader... ||| Zatrzymywanie loadera...
Could not stop loader: {0} ||| Nie można zatrzymać loadera: {0}
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GPU: N/A ||| GPU: nie dotyczy
Series X ||| Series X
Console: Off ||| Konsola: wyłączona
This runner has no graphics card setting. ||| Ten runner nie ma ustawienia karty graficznej.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| Twoja karta graficzna (AMD, Nvidia lub wyłączona). Gdy wyłączona, zalecane ustawienia nie są używane.
The console this runner reports: Series X, Series S (faster), or Off. ||| Konsola zgłaszana przez ten runner: Series X, Series S (szybsza) lub wyłączona.
This runner has no console selection. ||| Ten runner nie ma wyboru konsoli.
Install latest ||| Zainstaluj najnowszą
Other versions… ||| Inne wersje…
Other versions ||| Inne wersje
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Zainstaluj najnowszą pobiera najnowszy leila.exe. Inne wersje pozwala wybrać starsze wydanie. Obie pytają, gdzie go zapisać.
Downloads the newest leila.exe into the folder you choose. ||| Pobiera najnowszy leila.exe do wybranego folderu.
Pick an earlier release of leila.exe. ||| Wybierz starsze wydanie leila.exe.
No releases with a leila.exe were found. ||| Nie znaleziono wydań z plikiem leila.exe.
Choose a release of leila.exe to download: ||| Wybierz wydanie leila.exe do pobrania:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Wybierz folder dla leila.exe (Leila ustawia folder gry przy pierwszym uruchomieniu)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Zainstaluj najnowszą pobiera najnowszy darner.exe. Inne wersje pozwala wybrać starsze wydanie. Obie pytają, gdzie go zapisać.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Dawniej Nvidia - VIctory: teraz Darner, ale działa tak samo. Najlepszy z Nvidia. Instaluj pobiera najnowszy darner.exe z wydań Darnera na git.gtahub.st; Graj z Framegen go uruchamia; jego wyjście jest w panelu Aktywność.
Show Darner's log ||| Pokaż dziennik Darnera
Opens the Activity panel on Darner's output (Ctrl+J). ||| Otwiera panel Aktywność z wyjściem Darnera (Ctrl+J).
Could not load the releases from the release page: {0} ||| Nie można wczytać wydań ze strony wydań: {0}
No releases with a darner.exe were found on the release page. ||| Na stronie wydań nie znaleziono wydań z plikiem darner.exe.
Delete darner.exe from {0}? ||| Usunąć darner.exe z {0}?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| Pliki gry i ustawienia Darnera zostają. Zainstaluj go ponownie z menu Instaluj.
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Zapisano. Darner działa: uruchom go ponownie, aby ich użyć (w międzyczasie jego menu F1 może je nadpisać).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| Zainstaluj najnowszą pobiera najnowszy stabilny FoxHound. Inne wersje pozwala wybrać dowolne wydanie, także eksperymentalne.
Close FoxHound before installing another version. ||| Zamknij FoxHound przed instalacją innej wersji.
Could not check for updates (offline?). ||| Nie można sprawdzić aktualizacji (brak połączenia?).
Latest release: {0}. Click Install to download it. ||| Najnowsze wydanie: {0}. Kliknij Instaluj, aby je pobrać.
A new release is available ({0} -> {1}). Click Install to update. ||| Dostępne jest nowe wydanie ({0} -> {1}). Kliknij Instaluj, aby zaktualizować.
Could not start Foxhound.exe: {0} ||| Nie można uruchomić Foxhound.exe: {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Zapisano w {0}. FoxHound odczytuje je przy starcie. Klucze, których ta strona nie pokazuje, pozostają bez zmian.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Brak ustawień FoxHound. Uruchom raz Foxhound.exe i wybierz folder gry; potem ustawienia pojawią się tutaj.
Could not read FoxHound's settings: {0} ||| Nie można odczytać ustawień FoxHound: {0}
Saved. FoxHound is running: restart it to use them. ||| Zapisano. FoxHound działa: uruchom go ponownie, aby ich użyć.
Fullscreen (borderless) ||| Pełny ekran (bez ramki)
Borderless window ||| Okno bez ramki
Window with a title bar ||| Okno z paskiem tytułu
Detail on demand ||| Szczegóły na żądanie
All detail loaded ||| Wszystkie szczegóły wczytane
Above normal ||| Powyżej normalnego
Profile {n0} ||| Profil {n0}
Choose game folder ||| Wybierz folder gry
Pick the folder with the game; its exe is found for you. ||| Wybierz folder z grą; jej plik exe zostanie znaleziony automatycznie.
The game folder and game exe are not chosen yet. ||| Folder i plik exe gry nie są jeszcze wybrane.
A clear path from setup to play ||| Prosta droga od konfiguracji do gry
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Pobierz runner, przejrzyj jego źródło, a potem zbuduj i uruchom. Wyjście kompilacji i gry pojawia się w panelu Aktywność.
Add a local .bat, .cmd, or .exe loader ||| Dodaj lokalny loader .bat, .cmd lub .exe
Welcome to SimpLoaderVI ||| Witaj w SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Skonfiguruj Szybką grę raz, a potem sprawdzaj aktualizacje i graj we własną kopię gry. Runnery, loadery, zapisy i mody mają własne strony. SimpLoaderVI jest darmowy i zawsze będzie.
Your own loaders ||| Twoje własne loadery
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Dodaj istniejący plik .bat, .cmd lub .exe. Zapisz jego argumenty i folder roboczy, a potem uruchamiaj go, kiedy chcesz.
Open Local Loaders ||| Otwórz Lokalne loadery
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Skonfiguruj raz: wybierz runner i jego ustawienia. Potem wystarczy Sprawdź aktualizacje, Zbuduj i Graj.
Setup saved. Press Check for updates. ||| Konfiguracja zapisana. Naciśnij Sprawdź aktualizacje.
Top 10 of The race, from ||| Top 10 z The race, z
Opens portwatch-vi.xyz in your browser to report a test. ||| Otwiera portwatch-vi.xyz w przeglądarce, aby zgłosić test.
Closest effort to playable ||| Najbliżej grywalności
Frame rate ||| Liczba klatek
Graphical fidelity ||| Wierność grafiki
Memory use ||| Użycie pamięci
View test report ||| Zobacz raport z testu
Open this build's test report on portwatch-vi.xyz ||| Otwórz raport z testu tej kompilacji na portwatch-vi.xyz
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Otwórz repozytorium tego projektu
Where each runner and tool comes from. Click one to open its repository in your browser. ||| Skąd pochodzi każdy runner i narzędzie. Kliknij, aby otworzyć jego repozytorium w przeglądarce.
Darner saves folder ||| Folder zapisów Darnera
Victory-based runners saves folder ||| Folder zapisów runnerów opartych na Victory
Darner mods folder ||| Folder modów Darnera
Victory-based runners mods folder ||| Folder modów runnerów opartych na Victory
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| Gotowe zapisy z folderu saves na github.com/isaac-btw/AmericasLauncher. Zainstaluj wybrany zapis umieszcza go w Darnerze, w runnerach opartych na Victory lub w obu. Przed każdą instalacją tworzona jest kopia obecnych zapisów (zachowywanych jest 5 najnowszych), więc możesz wybrać jedną do przywrócenia.
Install selected save ||| Zainstaluj wybrany zapis
Restore previous saves ||| Przywróć poprzednie zapisy
Loading saves... ||| Wczytywanie zapisów...
No saves in the list yet. ||| Na liście nie ma jeszcze zapisów.
Could not load the saves list: {0} ||| Nie można wczytać listy zapisów: {0}
Choose a save in the list first. ||| Najpierw wybierz zapis z listy.
VIctory Based Runners ||| Runnery oparte na VIctory
Install save ||| Zainstaluj zapis
Choose at least one runner. ||| Wybierz co najmniej jeden runner.
Install "{0}" into: ||| Zainstaluj „{0}” w:
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Najpierw uruchom raz {0}, aby utworzyć folder zapisów (data\<TITLE_ID>\saves). Nic tam nie zainstalowano.
Installing {0}... ||| Instalowanie {0}...
Downloading ||| Pobieranie
Installed {0} into {1}. ||| Zainstalowano {0} w {1}.
Previous saves restored: {0}. ||| Przywrócono poprzednie zapisy: {0}.
Restoring the previous saves failed: {0} ||| Nie udało się przywrócić poprzednich zapisów: {0}
Choose title ||| Wybierz tytuł
More than one title folder was found. Choose which one the launcher uses. ||| Znaleziono więcej niż jeden folder tytułu. Wybierz, którego używa launcher.
Choose a backup of your saves to bring back. ||| Wybierz kopię zapisów do przywrócenia.
last changed ||| zmieniono
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| Znaleziono kilka folderów tytułu dla {0}. Wybierz ten, którego zapisów chcesz używać:
Use this title ||| Użyj tego tytułu
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| Znaleziono folderów tytułu: {n0}. Używany: {1}. Naciśnij Wybierz tytuł, aby użyć innego.
Your current saves are backed up first, so you can restore them later. ||| Najpierw tworzona jest kopia obecnych zapisów, więc możesz je później przywrócić.
Some old backups could not be removed: ||| Nie można usunąć niektórych starych kopii:
Backed up your saves, then installed {0} into {1}. ||| Utworzono kopię zapisów, a potem zainstalowano {0} w {1}.
Looking for backups... ||| Szukanie kopii...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Nie ma jeszcze kopii do przywrócenia. Kopia powstaje przy każdym naciśnięciu Instaluj.
original backup ||| kopia pierwotna
{n0} files ||| plików: {n0}
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Wybierz kopię do przywrócenia. Najpierw tworzona jest kopia obecnych zapisów, więc można to cofnąć.
Restore ||| Przywróć
Replace the current {0} saves with the backup from {1}? ||| Zastąpić obecne zapisy {0} kopią z {1}?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Wygląd, folder gry, ustawienia i opcje uruchamiania runnerów, miejsce na dysku i czyszczenie.
Appearance and tray ||| Wygląd i zasobnik
Theme mode ||| Tryb motywu
Accent palette ||| Paleta akcentów
Custom accent ||| Własny akcent
Interface font ||| Czcionka interfejsu
Heading font ||| Czcionka nagłówków
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Wybierz Własny w Palecie akcentów, aby użyć swojego koloru hex. Czcionki pochodzą z zainstalowanych w Windows, z Segoe UI jako zapasową.
Minimize to the system tray ||| Minimalizuj do zasobnika systemowego
Close to the system tray (use Exit to quit) ||| Zamykaj do zasobnika systemowego (użyj Zakończ, aby wyjść)
Save appearance and tray settings ||| Zapisz ustawienia wyglądu i zasobnika
Update automatically ||| Aktualizuj automatycznie
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Co zaleca projekt każdego runnera (wybierz GPU na stronie Runnery) oraz Twoje własne argumenty i zmienne. Twoje mają pierwszeństwo przed zalecanymi.
Use the recommended settings ||| Używaj zalecanych ustawień
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Zainstalowane runnery, pamięć podręczna potoków / shaderów i własne foldery. Cool Start usuwa runnery i pamięć podręczną; zapisy, mody i ustawienia zostają.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| Usuwa pobrane runnery, pamięć podręczną shaderów i własne pliki SimpLoaderVI. Twoje zapisy, mody i ustawienia zostają. Przed usunięciem zobaczysz dokładne foldery.
Pipeline / shared cache for Darner ||| Pamięć podręczna potoków / współdzielona dla Darnera
Review before build ||| Przejrzyj przed kompilacją
Enter a color in #RRGGBB format. ||| Wpisz kolor w formacie #RRGGBB.
Appearance and tray settings saved. ||| Ustawienia wyglądu i zasobnika zapisane.
Could not save settings: {0} ||| Nie można zapisać ustawień: {0}
Not saved. {0} ||| Nie zapisano. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Wyczyszczono. Przyciski tego Custom Runnera są wyłączone, dopóki nie ustawisz adresu GitHub.
That folder cannot be used: {0} ||| Tego folderu nie można użyć: {0}
Choose a folder ||| Wybierz folder
Changing the runners folder ||| Zmiana folderu runnerów
Changing the cache folder ||| Zmiana folderu pamięci podręcznej
The cache will be kept in its own folder inside the one you chose: ||| Pamięć podręczna będzie w osobnym folderze wewnątrz wybranego:
Clearing the cache only ever removes that folder. ||| Czyszczenie pamięci podręcznej usuwa zawsze tylko ten folder.
Cache folder ||| Folder pamięci podręcznej
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| Nie ma czego resetować: nie znaleziono folderów runnerów, pamięci podręcznej ani SimpLoaderVI.
Cool Start permanently deletes these folders: ||| Cool Start trwale usuwa te foldery:
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Twoje zapisy i mody zostają. Ustawienia i lokalne loadery są potem zapisywane ponownie.
Start fresh? ||| Zacząć od nowa?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start zakończony. Zresetowano runnery, pamięć podręczną i lokalne pliki SimpLoaderVI. Zapisy i mody zostały zachowane.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start zakończony, ale tych folderów nie ruszono, bo ich usunięcie nie jest bezpieczne:
No runners are installed yet. Install one on the Runners page first. ||| Nie zainstalowano jeszcze żadnego runnera. Najpierw zainstaluj go na stronie Runnery.
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI nie usunie {0}: {1}
Not deleted ||| Nie usunięto
Permanently delete {0}? ||| Trwale usunąć {0}?
Failed to delete Darner cache: {0} ||| Nie udało się usunąć pamięci podręcznej Darnera: {0}
This runner's URL cannot be opened. ||| Nie można otworzyć adresu tego runnera.
The download was cancelled. ||| Pobieranie zostało anulowane.
Busy ||| Zajęte
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0} jest niedostępne, gdy trwa inne pobieranie, instalacja lub operacja na zapisach. Poczekaj, aż się skończy.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0} jest niedostępne, gdy działa gra, loader, instalacja, pobieranie lub operacja na zapisach. Najpierw ją zatrzymaj lub dokończ.
Installing a save ||| Instalacja zapisu
Restoring previous saves ||| Przywracanie poprzednich zapisów
Installing FoxHound ||| Instalacja FoxHound
Starting Darner ||| Uruchamianie Darnera
Updating the source ||| Aktualizacja źródła
Installing or building ||| Instalacja lub kompilacja
Starting the game ||| Uruchamianie gry
A download, install or save operation is still running. Wait for it to finish, then exit. ||| Nadal trwa pobieranie, instalacja lub operacja na zapisach. Poczekaj, aż się skończy, i wtedy wyjdź.
A game or loader is still running. Exit the launcher anyway? ||| Gra lub loader nadal działa. Mimo to zamknąć launcher?
Show / Hide ||| Pokaż / Ukryj
No URL is set. ||| Nie ustawiono adresu URL.
The URL cannot start with '-'. ||| Adres URL nie może zaczynać się od „-”.
The URL contains spaces, quotes or other characters a repository address does not have. ||| Adres URL zawiera spacje, cudzysłowy lub inne znaki, których nie ma adres repozytorium.
Use an https:// address, for example https://github.com/owner/repository. ||| Użyj adresu https://, na przykład https://github.com/owner/repository.
Remove the user name or password from the URL. ||| Usuń nazwę użytkownika lub hasło z adresu URL.
Remove the ?query or #part from the URL. ||| Usuń część ?zapytanie lub #fragment z adresu URL.
The URL needs a web host name, such as github.com. ||| Adres URL musi zawierać nazwę hosta, np. github.com.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| Adres URL musi zawierać właściciela i repozytorium, np. https://github.com/owner/repository.
Background ||| Tło
A picture behind the pages. It is dimmed so text stays readable. ||| Obraz za stronami. Jest przyciemniony, aby tekst pozostał czytelny.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Sprawdź ręcznie dodany exe
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Wybierz darner.exe umieszczony samodzielnie. Jego wydanie jest wyszukiwane po SHA-256; w przeciwnym razie wersja jest nieznana.
Delete everything about darner ||| Usuń wszystko, co dotyczy darnera
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| Usuwa darner.exe i folder Darnera (ustawienia, pamięć podręczną, pliki NVIDIA, mody i zapisy Darnera).
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| Zmniejsza opóźnienie sterowania na kartach NVIDIA. Boost dodatkowo utrzymuje wysokie taktowanie karty.
On + Boost ||| Wł. + Boost
SERIES X INPUT (sets the DLSS mode) ||| WEJŚCIE SERIES X (ustawia tryb DLSS)
Off (no DLSS) ||| Wył. (bez DLSS)
SERIES X OUTPUT ||| WYJŚCIE SERIES X
SERIES S INPUT (sets the DLSS mode) ||| WEJŚCIE SERIES S (ustawia tryb DLSS)
Off (no DLSS): 1280x720 ||| Wył. (bez DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (nieobsługiwane na Series S)
Quality: 1280x720 ||| Jakość: 1280x720
Balanced: 1113x626 ||| Zrównoważony: 1113x626
Performance: 960x540 ||| Wydajność: 960x540
Ultra Performance: 640x360 ||| Ultra wydajność: 640x360
SERIES S OUTPUT ||| WYJŚCIE SERIES S
1920x1080 (the game's) ||| 1920x1080 (z gry)
2560x1440 (experimental) ||| 2560x1440 (eksperymentalne)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (eksperymentalne, kartom 8 GB może zabraknąć pamięci)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Wymaga włączonego DLSS albo FSR 4 jako typu generowania klatek.
UPSCALE ||| SKALOWANIE
Input: ||| Wejście:
Output: ||| Wyjście:
Without DLSS the game draws at 1080p and shows 1440p. ||| Bez DLSS gra rysuje w 1080p i wyświetla w 1440p.
Without DLSS the game draws at the output size. ||| Bez DLSS gra rysuje w rozmiarze wyjściowym.
DLAA draws at the output size. ||| DLAA rysuje w rozmiarze wyjściowym.
DLSS draws the input size and upscales it to the output. ||| DLSS rysuje w rozmiarze wejściowym i skaluje go do wyjściowego.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| Przy włączonym DLSS opcja 1080p daje te same rozmiary co 1440p.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| Bez DLSS lub FSR 4 Series S rysuje w 720p (własne skalowanie gry) i wyświetla w 1080p. Wyjścia 1440p i 4K wymagają włączonego DLSS.
DLSS draws this size and upscales it to 1080p. ||| DLSS rysuje w tym rozmiarze i skaluje do 1080p.
At 4K the Series S draws at 720p and shows 4K. ||| W 4K Series S rysuje w 720p i wyświetla w 4K.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| W 1440p Series S rysuje w 720p (Ultra wydajność: 480p) i wyświetla w 1440p.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| Pobieranie: każdy przycisk uruchamia polecenie Darnera (darner get-dlss lub darner get-fsr). Jego wynik i pytania pojawiają się w dzienniku Darnera, gdzie odpowiada się w polu wprowadzania.
Get NVIDIA DLSS files ||| Pobierz pliki NVIDIA DLSS
Get AMD FSR files ||| Pobierz pliki AMD FSR
Open darner-settings.txt ||| Otwórz darner-settings.txt
Auto Mod Installer ||| Automatyczny instalator modów
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, tylko dla Darnera. Instaluj i Aktualizuj umieszczają vicex.dll i folder vicex w folderze modów Darnera; inne mody pozostają nietknięte.
Open project page ||| Otwórz stronę projektu
Not installed for any runner. ||| Nie zainstalowano dla żadnego runnera.
Installed for Darner: ||| Zainstalowano dla Darnera:
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Uwaga: za mody odpowiadają ich autorzy. Sprawdź samodzielnie stronę projektu i upewnij się, że ufasz modowi, zanim go zainstalujesz lub zaktualizujesz. SimpLoaderVI nie sprawdza ich bezpieczeństwa, a ich wydania nie publikują sum kontrolnych.
Clear all mods ||| Wyczyść wszystkie mody
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Usuwa całą zawartość folderu modów Darnera. Sam folder zostaje.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Usuwa całą zawartość folderu modów runnerów opartych na Victory. Sam folder zostaje.
The mods folder is already empty. ||| Folder modów jest już pusty.
Some files could not be deleted: ||| Nie udało się usunąć niektórych plików:
Install darner.exe first (Install last or Install old). ||| Najpierw zainstaluj darner.exe (Zainstaluj najnowszą lub Zainstaluj starszą).
Wait until darner has finished. ||| Poczekaj, aż darner skończy.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt jeszcze nie istnieje. Uruchom Darnera raz: gra go utworzy.
Could not open the file: ||| Nie udało się otworzyć pliku:
Choose the darner.exe you added yourself ||| Wybierz darner.exe dodany samodzielnie
The file must be darner.exe. ||| Plik musi nazywać się darner.exe.
Checking darner.exe against all releases... ||| Sprawdzanie darner.exe względem wszystkich wydań...
Could not check the release page: ||| Nie udało się sprawdzić strony wydań:
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe ustawiony. Uwaga: w tym folderze nie znaleziono game_scarlett_master.exe; darner musi być w folderze gry.
Stop the game before deleting darner. ||| Zatrzymaj grę przed usunięciem darnera.
There is nothing to delete yet. Install the runner first. ||| Nie ma jeszcze czego usuwać. Najpierw zainstaluj runnera.
Could not delete everything about darner: ||| Nie udało się usunąć wszystkiego, co dotyczy darnera:
Working... ||| Pracuję...
Update available: ||| Dostępna aktualizacja:
Latest version: ||| Najnowsza wersja:
Could not read the ViceX-Darner release page: ||| Nie udało się odczytać strony wydań ViceX-Darner:
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| Usunąć ViceX-Darner (vicex.dll i folder vicex) z folderu modów Darnera? Inne mody pozostają nietknięte.
Could not delete ViceX-Darner: ||| Nie udało się usunąć ViceX-Darner:
Downloading ViceX-Darner... ||| Pobieranie ViceX-Darner...
Could not install ViceX-Darner: ||| Nie udało się zainstalować ViceX-Darner:
FPS and stats position ||| Położenie FPS i statystyk
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| W którym rogu są linia FPS i panel statystyk. Wybierz taki, w którym nie zasłaniają informacji gry, np. zdrowia (lewy górny) albo pieniędzy i amunicji (prawy górny).
Top left ||| Lewy górny
Top right ||| Prawy górny
Bottom left ||| Lewy dolny
Bottom right ||| Prawy dolny
Stats panel transparency ||| Przezroczystość panelu statystyk
How see-through the stats panel is. ||| Jak bardzo przezroczysty jest panel statystyk.
HDR (turn on Windows HDR first) ||| HDR (najpierw włącz HDR w Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Wł.: gra renderuje w HDR dla jasności ekranu. Wył.: SDR, jak wcześniej.
Map key speed ||| Szybkość klawiszy na mapie
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Jak mocno klawisze wychylają gałkę na mapie i w menu, by WASD przesuwało wybór wolniej. 1 to pełna prędkość, jak w grze. Klawisze poruszania pieszo się nie zmieniają.
0.5 (default) ||| 0.5 (domyślnie)
1 (full) ||| 1 (pełna)
Skip intro videos ||| Pomiń filmy wprowadzające
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Wł.: pomija loga i filmy wprowadzające na starcie. Filmy w trakcie gry nadal są odtwarzane.
Sharpen amount ||| Siła wyostrzania
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Wyostrza obraz z DLSS przed narysowaniem interfejsu. Wyżej oznacza ostrzej. Tylko z włączonym DLSS.
Sharpener ||| Filtr wyostrzania
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS podąża za krawędziami. CAS wyostrza też drobne tekstury. CAS działa tylko na obrazie z 8-bitowym kolorem; w innym razie NIS.
Texture LOD bias ||| Przesunięcie LOD tekstur
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Przesunięcie poziomu szczegółów tekstur dodawane do samplerów tworzonych przez grę. OFF to ustawienie gry.
Card reads game memory ||| Karta czyta pamięć gry
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Wł.: karta czyta fragmenty pamięci gry tam, gdzie są, a nie kopię. Mniej pamięci PC. Może być wolniej lub nie działać z każdą kartą. Wył.: kopie, jak wcześniej.
Off (copies) ||| Wył. (kopie)
Part ||| Częściowo
Part and buffers ||| Częściowo i bufory
version unknown ||| wersja nieznana
Upscaling and frame generation ||| Skalowanie i generowanie klatek
Console and resolution ||| Konsola i rozdzielczość
Display and controls ||| Ekran i sterowanie
TEXTURE QUALITY ||| JAKOŚĆ TEKSTUR
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Niższa zużywa mniej pamięci wideo. Wymaga ponownego uruchomienia. Ekrany ładowania i grafiki menu zostają w pełnej rozdzielczości przy każdym ustawieniu.
2. Settings ||| 2. Ustawienia
Advanced ||| Zaawansowane
Recommended runners for now ||| Polecane runnery na teraz
Files ||| Pliki
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| Działa obok gry. Zainstaluj pobiera victory.exe do folderu z plikiem exe gry; Uruchom ReVIctory uruchamia go z tą grą. Jego wyjście jest na karcie ReVIctory w panelu Aktywność.
1. Get ReVIctory ||| 1. Pobierz ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| Zainstaluj najnowszą pobiera najnowszy victory.exe. Inne wersje pozwala wybrać dowolne wydanie.
Downloads the newest victory.exe into the game exe's folder. ||| Pobiera najnowszy victory.exe do folderu z plikiem exe gry.
Pick any ReVIctory release. ||| Wybierz dowolne wydanie ReVIctory.
Show log ||| Pokaż dziennik
Launch ReVIctory ||| Uruchom ReVIctory
Starts victory.exe with the game exe chosen at install. ||| Uruchamia victory.exe z plikiem exe gry wybranym przy instalacji.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Tylko dla Darner. Zainstaluj i Aktualizuj umieszczają vicex.dll i folder vicex w folderze modów Darner; inne mody pozostają nietknięte.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Dla Darner i runnerów opartych na Victory. Zainstaluj i Aktualizuj umieszczają worldsmith.dll w wybranych folderach modów; inne mody pozostają nietknięte.
Asks which runners to install it for. Run it again to add another runner or update. ||| Pyta, dla których runnerów go zainstalować. Użyj ponownie, aby dodać inny runner lub zaktualizować.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Uwaga: dotyczy to każdego moda tutaj oraz modów dodanych przez Ciebie. Za mody odpowiadają ich autorzy. Sprawdź samodzielnie stronę każdego projektu i upewnij się, że ufasz modowi, zanim go zainstalujesz lub zaktualizujesz. SimpLoaderVI nie sprawdza bezpieczeństwa modów.
Add mods... ||| Dodaj mody...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Kopiuje wybrane pliki modów (.dll i podobne) do folderu modów Darner.
Add folder... ||| Dodaj folder...
Copies a mod's folder into Darner's mods folder. ||| Kopiuje folder moda do folderu modów Darner.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| Albo upuść pliki i foldery modów na tę kartę. Są kopiowane; oryginały zostają na miejscu.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Kopiuje wybrane pliki modów (.dll i podobne) do folderu modów runnerów opartych na Victory.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Kopiuje folder moda do folderu modów runnerów opartych na Victory.
this mods folder cannot be used: ||| nie można użyć tego folderu modów:
invalid path. ||| nieprawidłowa ścieżka.
not found. ||| nie znaleziono.
links and shortcuts to folders are not copied. ||| łącza i skróty do folderów nie są kopiowane.
it is already in the mods folder (or contains it). ||| jest już w folderze modów (lub go zawiera).
it is larger than 4 GB. ||| jest większy niż 4 GB.
the folder has more than 20,000 files. ||| folder ma ponad 20 000 plików.
the folder is larger than 4 GB. ||| folder jest większy niż 4 GB.
Choose mod files to add ||| Wybierz pliki modów do dodania
All files ||| Wszystkie pliki
Choose mod folders to add ||| Wybierz foldery modów do dodania
Mods cannot be added to this folder: ||| Nie można dodać modów do tego folderu:
These are already in the mods folder: ||| Te są już w folderze modów:
Replace them? No keeps the old ones and adds the rest. ||| Zastąpić je? Nie zachowuje stare i dodaje resztę.
Added to {0}: ||| Dodano do {0}:
Kept as they were: ||| Pozostawione bez zmian:
Not added: ||| Nie dodano:
Running... ||| Działa...
Installed: ||| Zainstalowano:
release ||| wydanie
Could not load the ReVIctory releases: ||| Nie udało się wczytać wydań ReVIctory:
No releases with a victory.exe were found. ||| Nie znaleziono wydań z plikiem victory.exe.
Choose a ReVIctory release to download: ||| Wybierz wydanie ReVIctory do pobrania:
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe musi zostać pobrany do folderu, w którym są pliki gry i jej plik exe (folder zawierający game_scarlett_master.exe).
Next, choose the game's exe. ||| Następnie wybierz plik exe gry.
Choose the game exe (game_scarlett_master.exe) ||| Wybierz plik exe gry (game_scarlett_master.exe)
Downloading victory.exe... ||| Pobieranie victory.exe...
The newest release has no victory.exe. ||| Najnowsze wydanie nie ma pliku victory.exe.
Latest release: ||| Najnowsze wydanie:
Click Install to download it. ||| Kliknij Zainstaluj, aby go pobrać.
Click Install to update. ||| Kliknij Zainstaluj, aby zaktualizować.
The game exe chosen at install was not found. Click Install and choose it again. ||| Nie znaleziono pliku exe gry wybranego przy instalacji. Kliknij Zainstaluj i wybierz go ponownie.
victory.exe exited with code {0}. ||| victory.exe zakończył działanie z kodem {0}.
Stopped. ||| Zatrzymano.
Installed for: ||| Zainstalowano dla:
the newest release has no worldsmith.dll. ||| najnowsze wydanie nie ma pliku worldsmith.dll.
Could not read the World Smith Trainer VI release page: ||| Nie udało się odczytać strony wydań World Smith Trainer VI:
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Usunąć worldsmith.dll z: {0}? Inne mody pozostają nietknięte.
Could not delete everything: ||| Nie udało się usunąć wszystkiego:
Victory-based runners ||| Runnery oparte na Victory
Install worldsmith.dll into: ||| Zainstaluj worldsmith.dll w:
Downloading worldsmith.dll... ||| Pobieranie worldsmith.dll...
Could not install World Smith Trainer VI: ||| Nie udało się zainstalować World Smith Trainer VI:
Appearance ||| Wygląd
Save appearance ||| Zapisz wygląd
Appearance saved. ||| Zapisano wygląd.
Startup, window and tray ||| Uruchamianie, okno i zasobnik
Startup ||| Uruchamianie
Start SimpLoaderVI with Windows ||| Uruchamiaj SimpLoaderVI razem z Windows
Starts when you sign in to Windows (this Windows account only). ||| Uruchamia się po zalogowaniu do Windows (tylko to konto Windows).
Start minimized to the tray ||| Uruchamiaj zminimalizowany do zasobnika
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Gdy Windows uruchamia SimpLoaderVI, otwiera się tylko jako ikona w zasobniku. Kliknij ikonę, aby go otworzyć.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows uruchamia SimpLoaderVI z innego folderu. Wyłącz i włącz przełącznik, aby używać tej kopii.
Window and tray ||| Okno i zasobnik
Minimize to the tray ||| Minimalizuj do zasobnika
Minimizing hides the window; click the tray icon to open it again. ||| Minimalizacja ukrywa okno; kliknij ikonę w zasobniku, aby je ponownie otworzyć.
Close to the tray (use Exit to quit) ||| Zamykaj do zasobnika (użyj Zakończ, aby wyjść)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| Przycisk zamykania ukrywa okno. Kliknij prawym przyciskiem ikonę w zasobniku i wybierz Zakończ, aby wyjść.
Show SimpLoaderVI on the taskbar ||| Pokazuj SimpLoaderVI na pasku zadań
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Gdy wyłączone, widoczna jest tylko ikona w zasobniku, a minimalizacja zawsze trafia do zasobnika.
Ask before exiting ||| Pytaj przed wyjściem
SimpLoaderVI always asks when a game, loader or download is still running. ||| SimpLoaderVI zawsze pyta, gdy gra, loader lub pobieranie nadal trwa.
Remember window size and position ||| Zapamiętuj rozmiar i położenie okna
Opens where you left it, on a screen that is still connected. ||| Otwiera się tam, gdzie je zostawiono, na wciąż podłączonym ekranie.
Show tray notifications ||| Pokazuj powiadomienia w zasobniku
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Przypomnienie przy pierwszym ukryciu okna w zasobniku i informacja, gdy podczas ukrycia zostanie znaleziona aktualizacja.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Działa tylko jeden SimpLoaderVI naraz: ponowne otwarcie przywołuje działający na wierzch. Jedno kliknięcie ikony w zasobniku otwiera go lub ukrywa.
Exit SimpLoaderVI? ||| Zamknąć SimpLoaderVI?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI nadal działa w zasobniku. Kliknij jego ikonę, aby go otworzyć, lub kliknij prawym przyciskiem, aby wybrać Zakończ.
Could not change starting with Windows: ||| Nie udało się zmienić uruchamiania z Windows:
Saved. ||| Zapisano.
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI uruchamia się z Windows, w zasobniku.
SimpLoaderVI starts with Windows. ||| SimpLoaderVI uruchamia się z Windows.
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI nie uruchamia się z Windows.
SimpLoaderVI {0} is available. Open Settings to update. ||| SimpLoaderVI {0} jest dostępny. Otwórz Ustawienia, aby zaktualizować.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| Działa obok gry. Zainstaluj pobiera victory.exe do folderu gry z Ustawień. ReVIctory Launcher uruchamia go samodzielnie; Launch With Arguments uruchamia go z plikiem exe gry. Jego wyjście jest na karcie ReVIctory w panelu Aktywność.
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Wybierz victory.exe umieszczony samodzielnie. Jego wydanie jest wyszukiwane po SHA-256; w przeciwnym razie wersja jest nieznana.
Delete victory.exe in folder ||| Usuń victory.exe z folderu
Deletes the victory.exe in the game folder. ||| Usuwa victory.exe z folderu gry.
Delete everything about ReVIctory ||| Usuń wszystko z ReVIctory
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| Usuwa victory.exe i folder revictory w %LOCALAPPDATA% (ustawienia, pamięć podręczna i zapisy).
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| Uruchamia victory.exe run <Game Exe> --execute z plikiem exe gry z Ustawień.
Starts victory.exe on its own, with no arguments. ||| Uruchamia samo victory.exe, bez argumentów.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Najpierw ustaw folder gry w Ustawieniach. victory.exe zostanie do niego pobrany.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments wymaga pliku exe gry. Ustaw go w Ustawieniach (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| Poczekaj, aż victory.exe skończy.
Choose the victory.exe you added yourself ||| Wybierz victory.exe dodany samodzielnie
The file must be victory.exe. ||| Plik musi być victory.exe.
Checking victory.exe against all releases... ||| Sprawdzanie victory.exe ze wszystkimi wydaniami...
Stop the game before deleting victory.exe. ||| Zatrzymaj grę przed usunięciem victory.exe.
There is no victory.exe to delete yet. Install it first. ||| Nie ma jeszcze victory.exe do usunięcia. Najpierw go zainstaluj.
Delete victory.exe from {0}? ||| Usunąć victory.exe z {0}?
Your game files stay. Install it again from the Install menu. ||| Pliki gry zostają. Zainstaluj go ponownie z menu Zainstaluj.
Could not delete victory.exe: ||| Nie udało się usunąć victory.exe:
Stop the game before deleting ReVIctory. ||| Zatrzymaj grę przed usunięciem ReVIctory.
There is nothing to delete yet. Install it first. ||| Nie ma jeszcze nic do usunięcia. Najpierw zainstaluj.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| Folderu ReVIctory {0} nie można usunąć stąd: {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| To trwale usuwa victory.exe i cały folder {0}, w tym ustawienia, pamięć podręczną i zapisy. Nie można tego cofnąć. Kontynuować?
Could not delete everything about ReVIctory: ||| Nie udało się usunąć wszystkiego z ReVIctory:
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| Ustawienia okna ReVIctory, zapisywane w launcher.txt i overlay.txt w %LOCALAPPDATA%\revictory (zmieniane są tylko one; reszta każdego pliku zostaje bez zmian). ReVIctory Launcher używa ich przy następnym uruchomieniu; Launch With Arguments nie.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Aby zmienić te ustawienia, zainstaluj ReVIctory i uruchom go raz przez ReVIctory Launcher. Wtedy powstanie plik ustawień.
Open launcher.txt ||| Otwórz launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| Zapis, który wczytuje ten runner: Twoje własne zapisy albo zapis zainstalowany przez Auto Save. Wczytaj zapis umieszcza go w folderze zapisów; Twoje zapisy zostają zachowane, a obecne najpierw kopiowane.
Load save ||| Wczytaj zapis
ReVIctory saves folder ||| Folder zapisów ReVIctory
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Znajdowany automatycznie: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves albo save-profiles\<NAME> dla profilu zapisów, z którym startuje ReVIctory. Jeśli tytułów jest więcej, możesz wybrać, którego użyć.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| Profil zapisów, z którym startuje ReVIctory: Default (Twoje własne zapisy), profil utworzony w ReVIctory albo zapis zainstalowany przez Auto Save (staje się profilem). Nic nie zostaje nadpisane.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| Gotowe zapisy z folderu saves w github.com/isaac-btw/AmericasLauncher. Zainstaluj wybrany zapis umieszcza go w Darner, runnerach opartych na Victory albo w ReVIctory (jako osobny profil zapisów). Obecne zapisy są kopiowane przed każdą instalacją (zostaje 5 najnowszych), więc możesz wybrać jeden do przywrócenia. Zainstalowane zapisy są przechowywane, więc każda karta zapisów może ponownie wczytać jeden jako domyślny.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Dla Darner, runnerów opartych na Victory i ReVIctory. Zainstaluj i Aktualizuj umieszczają worldsmith.dll w wybranych folderach modów; inne mody pozostają nietknięte.
ReVIctory mods folder ||| Folder modów ReVIctory
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. Launcher tworzy go, jeśli go brakuje. Folderu nie można tu zmienić.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Kopiuje wybrane pliki modów (.dll i podobne) do folderu modów ReVIctory.
Copies a mod's folder into ReVIctory's mods folder. ||| Kopiuje folder moda do folderu modów ReVIctory.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| Usuwa całą zawartość folderu modów ReVIctory. Sam folder zostaje.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| Staje się osobnym profilem zapisów w ReVIctory, używanym przy następnym uruchomieniu. Zapisy ReVIctory pozostają bez zmian.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| ReVIctory ma już profil zapisów o nazwie {0}. Zastąpić go tym zapisem? Najpierw zostanie skopiowany. Nie używa go bez zmian.
Settings saved to ||| Ustawienia zapisane w
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt jeszcze nie istnieje. Uruchom ReVIctory raz przez ReVIctory Launcher: utworzy plik.
installed save ||| zainstalowany zapis
Start {0} once first, so its saves folder is created. ||| Najpierw uruchom raz {0}, aby powstał jego folder zapisów.
Loading the save failed: ||| Wczytanie zapisu nie powiodło się:
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| Nie zachowano kopii Twoich własnych zapisów, więc nie ma czego przywrócić. Przywróć poprzednie zapisy pokazuje wszystkie kopie.
Bring your own saves back into {0}? ||| Przywrócić Twoje własne zapisy do {0}?
The saves there now are backed up first, so you can restore them later. ||| Obecne zapisy zostaną najpierw skopiowane, więc możesz je później przywrócić.
This save is no longer kept. Install it again from the Auto Save list. ||| Ten zapis nie jest już przechowywany. Zainstaluj go ponownie z listy Auto Save.
Load "{0}" into {1}? ||| Wczytać „{0}” do {1}?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| Twoje własne zapisy są zachowane, więc możesz je tu przywrócić. Obecne zapisy zostaną najpierw skopiowane.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| Następnym razem ReVIctory wystartuje z profilem zapisów {0}. Jeśli jego okno jest otwarte, najpierw je zamknij.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Nie ma jeszcze folderu zapisów. Uruchom raz ReVIctory; folder zostanie utworzony automatycznie.
{0} already loads this save. ||| {0} już wczytuje ten zapis.
Default (your own saves) ||| Default (Twoje własne zapisy)
Your own saves ||| Twoje własne zapisy
{0} now loads {1}. ||| {0} wczytuje teraz {1}.
{0} loads your own saves again. ||| {0} znów wczytuje Twoje własne zapisy.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Zapisano. ReVIctory działa: zamknij go, a potem uruchom ponownie przez ReVIctory Launcher.
Saved. ReVIctory Launcher uses them at its next start. ||| Zapisano. ReVIctory Launcher użyje ich przy następnym uruchomieniu.
Default save ||| Domyślny zapis
Loading a save ||| Wczytywanie zapisu
Output resolution ||| Rozdzielczość wyjściowa
The size of the picture the game makes. Native uses your main monitor's size. ||| Rozmiar obrazu tworzonego przez grę. Natywna używa rozmiaru głównego monitora.
Frame cap ||| Limit klatek
The highest frame rate the game runs at. ||| Najwyższa liczba klatek, z jaką działa gra.
Series S mode ||| Tryb Series S
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Uruchamia grę jak Xbox Series S: najwyżej 1920×1080 i lżejsze ustawienia. Dla kart z 8 GB pamięci lub mniej.
Ultrawide (Hor+) ||| Ultrawide (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| Na szerokim ekranie pokazuje więcej po bokach zamiast rozciągać obraz.
Runs the game in a window without borders that fills the screen. ||| Uruchamia grę w oknie bez ramek wypełniającym ekran.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Buduje ray tracing używany przez grę. Wolniejsze i wymaga więcej pamięci karty.
PC quality ||| Jakość PC
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Lżejsze cienie, mgła, woda i szczegóły niż na konsoli, dla większej liczby klatek.
Upscaler ||| Skaler
AMD FSR upscaling. Off keeps the game's own upscaler. ||| Skalowanie AMD FSR. Wyłączone zostawia skaler gry.
FSR version ||| Wersja FSR
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4 wygląda lepiej na kartach, które go oferują. FSR 3.1 działa na większej liczbie kart.
FSR frame generation ||| Generowanie klatek FSR
Adds generated frames between the game's own for a smoother picture. ||| Dodaje wygenerowane klatki między klatkami gry, dla płynniejszego obrazu.
Use FSR 3.1 frame generation ||| Używaj generowania klatek FSR 3.1
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| Generowanie klatek przez FSR 3.1, nawet gdy dostępne jest FSR 4.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| Skalowanie NVIDIA DLSS zamiast FSR. Tylko karty NVIDIA.
DLSS frame generation ||| Generowanie klatek DLSS
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| Generowanie klatek NVIDIA DLSS. Wyłączone używa AMD FSR. Tylko karty NVIDIA.
NVIDIA compatibility mode ||| Tryb zgodności NVIDIA
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| Ustawienia potrzebne kartom NVIDIA. ReVIctory włącza to sam, gdy wykryje kartę NVIDIA.
Worker threads ||| Wątki robocze
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| Na ile wątków CPU dzielona jest praca gry. Auto dopasowuje się do procesora.
In-place memory ||| Pamięć w miejscu
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Trzyma pamięć gry w miejscu zamiast ją kopiować. Okna + bufory jest szybsze, ale na niektórych kartach może się wywracać.
GPU (exact name) ||| GPU (dokładna nazwa)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Która karta graficzna uruchamia grę na PC z więcej niż jedną. Puste pozwala wybrać Windowsowi.
Fast path ||| Szybka ścieżka
ReVIctory's faster ways of sending work to the card. ||| Szybsze sposoby ReVIctory na wysyłanie pracy do karty.
Faster streaming ||| Szybsze strumieniowanie
Loads the world's textures sooner. ||| Wczytuje tekstury świata wcześniej.
Soft pages ||| Miękkie strony
Lets the game's memory grow as it needs it. ||| Pozwala pamięci gry rosnąć w miarę potrzeb.
GPU optimizations ||| Optymalizacje GPU
Faster shaders and fewer waits on the card. ||| Szybsze shadery i mniej oczekiwania na karcie.
Other ||| Inne
Button prompts ||| Podpowiedzi przycisków
Which buttons the game shows in its hints. ||| Jakie przyciski gra pokazuje w podpowiedziach.
Extra settings ||| Dodatkowe ustawienia
NAME=value settings with ; between them. They go over all the others. For testing. ||| Ustawienia NAZWA=wartość oddzielone ;. Mają pierwszeństwo przed wszystkimi innymi. Do testów.
Skip intro movie ||| Pomiń film wprowadzający
Skips the game's startup movie. Cutscenes still play. ||| Pomija film startowy gry. Przerywniki nadal są odtwarzane.
Prepare before each start ||| Przygotuj przed każdym uruchomieniem
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Tłumaczy shadery i rozgrzewa potoki gry przed każdym uruchomieniem. Wolniejszy start, mniej przycięć.
Write a log ||| Zapisuj dziennik
Writes the play log in the logs folder. ||| Zapisuje dziennik gry w folderze logs.
3840×2160 (4K, default) ||| 3840×2160 (4K, domyślnie)
Native (monitor) ||| Natywna (monitor)
Uncapped ||| Bez limitu
Game's own upscaler ||| Skaler gry
Quality (1440p to 4K) ||| Jakość (1440p do 4K)
Balanced (1270p to 4K) ||| Zrównoważony (1270p do 4K)
Performance (1080p to 4K) ||| Wydajność (1080p do 4K)
Ultra Performance (720p to 4K) ||| Ultra wydajność (720p do 4K)
Native (100% native AA) ||| Natywna (100% natywny AA)
Windows + buffers ||| Okna + bufory
Xbox (default) ||| Xbox (domyślnie)
Off (FSR) ||| Wyłączone (FSR)
Series S mode outputs 1920×1080 at most. ||| Tryb Series S daje najwyżej 1920×1080.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, domyślnie)
{0} (1920×1080 on Series S) ||| {0} (1920×1080 w Series S)
Native ||| Natywna
Autosave ||| Autozapis
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| Utworzono kopię zapasową zapisów, a potem wczytano zapis edytowany w Save Garage do {0}.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Wybierz zapis do edycji. Obsługa zapisów z PC w Save Garage jest eksperymentalna: zachowaj kopię, którą SimpLoaderVI tworzy przy wczytywaniu edytowanego zapisu.
Could not install Save Garage: ||| Nie udało się zainstalować Save Garage:
Could not open the saves in Save Garage: ||| Nie udało się otworzyć zapisów w Save Garage:
Could not remove Save Garage: ||| Nie udało się usunąć Save Garage:
Could not start Save Garage: ||| Nie udało się uruchomić Save Garage:
Downloading Save Garage... ||| Pobieranie Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Pobiera najnowszy Save Garage dla Windows i sprawdza jego podpis oraz sumę kontrolną przed rozpakowaniem.
Edit in Save Garage ||| Edytuj w Save Garage
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Eksperymentalne. Przekazuje te zapisy do Save Garage, pozwala wybrać jeden i otwiera go w edytorze w przeglądarce. Twoje zapisy się nie zmieniają.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Eksperymentalne. Przenosi do tego runnera zapis edytowany i zapisany w Save Garage. Najpierw powstaje kopia zapasowa obecnych zapisów.
GitHub's checksum of the package differs from the signed one. ||| suma kontrolna pakietu z GitHub różni się od podpisanej.
Handing the saves to Save Garage... ||| Przekazywanie zapisów do Save Garage...
Installed: version {0}. ||| Zainstalowano: wersja {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Staje się nowym profilem zapisów ReVIctory, {0}, używanym przy następnym uruchomieniu. Profil, z którego pochodzi, zostaje bez zmian.
Load edited save ||| Wczytaj edytowany zapis
Load the save edited in Save Garage ({0}) into {1}? ||| Wczytać zapis edytowany w Save Garage ({0}) do {1}?
Loading the edited save failed: ||| Nie udało się wczytać edytowanego zapisu:
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| W Save Garage nie jest teraz otwarty żaden zapis przekazany stąd. Kliknij ponownie Edytuj w Save Garage.
Not installed. ||| Nie zainstalowano.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Uwzględniane są tylko zmiany zapisane w Save Garage. Eksperymentalne: Save Garage nie był jeszcze testowany z zapisami z PC.
Open Save Garage ||| Otwórz Save Garage
Open in Save Garage ||| Otwórz w Save Garage
Open in it: {0} ({1}). ||| Otwarty w nim: {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Najpierw kliknij Edytuj w Save Garage na karcie {0}, zmień tam zapis i kliknij Zapisz w Save Garage. Potem wróć tutaj.
Project page ||| Strona projektu
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| Usunąć Save Garage z SimpLoaderVI? Usunięty zostanie tylko jego folder programu:
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Jego własne zapisy, pobrane pliki i kopie w %LOCALAPPDATA%\SaveGarage zostają.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Usuwa folder programu Save Garage. Jego własne zapisy i kopie w %LOCALAPPDATA%\SaveGarage zostają.
Running. ||| Działa.
Save Garage (experimental) ||| Save Garage (eksperymentalne)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| Save Garage od NotHGM edytuje zapisy fabuły GTA VI: pieniądze, amunicję, broń, garaż, listę 100% i więcej. To osobny program: Instaluj pobiera jego oficjalny pakiet dla Windows (około 30 MB) i najpierw sprawdza go z podpisanymi sumami kontrolnymi wydania. Użyj Edytuj w Save Garage na karcie zapisów powyżej, aby otworzyć w nim zapisy danego runnera. Obsługa zapisów z PC jest eksperymentalna i jeszcze nietestowana, więc zachowuj kopie.
Save Garage did not make the edited save. ||| Save Garage nie utworzył edytowanego zapisu.
Save Garage did not start. ||| Save Garage się nie uruchomił.
Save Garage found no story save it can open in these saves. ||| Save Garage nie znalazł w tych zapisach żadnego zapisu fabuły, który może otworzyć.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage nie jest jeszcze zainstalowany. Najpierw kliknij Instaluj na karcie Save Garage.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage działa. Zatrzymać go, aby zaktualizować? Niezapisane tam zmiany przepadną.
Save Garage is up to date ({0}). ||| Save Garage jest aktualny ({0}).
Save Garage's folder is a link, so it is not started. ||| Folder Save Garage jest dowiązaniem, więc nie zostanie uruchomiony.
Starting Save Garage... ||| Uruchamianie Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| Uruchamia Save Garage tylko na tym komputerze i otwiera go w przeglądarce.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Zatrzymuje Save Garage uruchomiony przez tę aplikację. Zatrzymuje się też po zamknięciu SimpLoaderVI.
The edited save is too large. ||| Edytowany zapis jest za duży.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Obecne zapisy są najpierw kopiowane, więc możesz je przywrócić przez Przywróć poprzednie zapisy.
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| Zapisy {0} zmieniły się po otwarciu w Save Garage, pewnie dlatego, że gra zapisała stan. Wczytanie edytowanego zapisu zastąpi też te nowsze zapisy (najpierw zostaną skopiowane). Wczytać mimo to?
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} nie ma jeszcze zapisów. Graj, aż gra raz zapisze stan, potem spróbuj ponownie.
Uninstall ||| Odinstaluj
untitled ||| bez tytułu
the newest release has no plain version number. ||| najnowsze wydanie nie ma zwykłego numeru wersji.
the newest release has no signed Windows package. ||| najnowsze wydanie nie ma podpisanego pakietu dla Windows.
the signed list does not name the Windows package. ||| podpisana lista nie wymienia pakietu dla Windows.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| W Save Garage jest otwarty inny zapis. Zamknąć go i otworzyć ten? Niezapisane tam zmiany przepadną.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage potrzebuje pliku kluczy, aby otworzyć te zapisy. Na stronie Save Garage, która się teraz otworzy, wybierz Download the key file (lub Load the file myself), a potem kliknij ponownie Edytuj w Save Garage.
■  Stop Game ||| ■  Zatrzymaj grę
Open Release ||| Otwórz wydanie
Loader exited with code {0}. Programs it started separately may still be running. ||| Loader zakończył działanie z kodem {0}. Programy uruchomione przez niego osobno mogą nadal działać.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Nowe wersje są udostępniane jako pliki wydań.
{0} could not be loaded from this build, so headings use the interface font. ||| Nie udało się wczytać {0} z tej wersji, więc nagłówki używają czcionki interfejsu.
FSR 4 (experimental) ||| FSR 4 (eksperymentalne)
Save Garage could not finish: ||| Save Garage nie mógł dokończyć:
Arguments cannot contain & | < > ^ or line breaks. ||| Argumenty nie mogą zawierać & | < > ^ ani podziałów wiersza.
A quote (") is not closed. ||| Cudzysłów (") nie jest zamknięty.
Too long (the limit is 4,096 characters). ||| Za długie (limit to 4096 znaków).
Standalone program. Opens its repository on git.gtahub.st. ||| Samodzielny program. Otwiera jego repozytorium na git.gtahub.st.
Open site ↗ ||| Otwórz stronę ↗
Screen effects ||| Efekty ekranu
Vignette ||| Winieta
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Winieta samego obrazu. Wył. ją usuwa. Wł. to winieta gry. Wymaga ponownego uruchomienia.
Aim and speed vignette ||| Winieta celowania i prędkości
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Ciemniejsza winieta przy celowaniu lub szybkim ruchu. Wył. ją usuwa; pomiar ekspozycji zostaje wtedy bez zmian. Wł. to winieta gry. Wymaga ponownego uruchomienia.
Dark screen edges ||| Ciemne krawędzie ekranu
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Przyciemnienie u góry, na dole i po bokach. Wył. je usuwa. Wł. to ustawienie gry. Wymaga ponownego uruchomienia.
Screen overlay ||| Nakładka ekranu
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Pełnoekranowa tekstura na obrazie. Wył. ją usuwa. Wł. to tekstura gry. Wymaga ponownego uruchomienia.
Lens flare ||| Flara obiektywu
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Flara obiektywu. Wył. ją usuwa. Łata plik wykonywalny 1.0.2.1; inne wersje zostają bez zmian. Wł. to ustawienie gry. Wymaga ponownego uruchomienia.
Depth of field ||| Głębia ostrości
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Rozmycie tego, co jest bliżej lub dalej niż ostrość. Wył. je usuwa. Wł. to ustawienie gry. Wymaga ponownego uruchomienia.
ASPECT RATIO (Series X 1440p picture) ||| PROPORCJE OBRAZU (obraz 1440p Series X)
Change folder ||| Zmień folder
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Wybierz folder, w którym jest darner.exe (folder z plikiem exe gry). Nic nie jest pobierane.
No darner.exe is in that folder yet. Click Install to download it there. ||| W tym folderze nie ma jeszcze darner.exe. Kliknij Zainstaluj, aby go tam pobrać.
A file did not unpack completely: ||| Plik nie został w pełni rozpakowany:
Installing {0} ||| Instalowanie {0}
Updating {0} ||| Aktualizowanie {0}
kept ||| zachowana
That backup is kept: it is never removed automatically. ||| Ta kopia jest zachowana: nigdy nie zostanie usunięta automatycznie.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Ta kopia nie jest już zachowana: zostanie usunięta, gdy będzie stara, jak pozostałe.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| Aktualizacja SimpLoaderVI z v{0} do v{1} nie została ukończona, więc część plików pochodzi z każdej wersji. Przywrócić teraz v{0} i uruchomić ponownie?
The zip has a suspicious compression ratio: ||| Zip ma podejrzany stopień kompresji:
The zip has no vicex.dll. ||| Zip nie zawiera pliku vicex.dll.
The zip has too many entries. ||| Zip zawiera zbyt wiele pozycji.
The zip holds a link: ||| Zip zawiera dowiązanie:
The zip is too large once unpacked. ||| Zip jest za duży po rozpakowaniu.
Unsafe path in the zip: ||| Niebezpieczna ścieżka w pliku zip:
Restore failed: ||| Przywracanie nie powiodło się:
{0} finished. ||| {0}: zakończono.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0}: nie zakończono. Otwórz SimpLoaderVI, aby zobaczyć dlaczego.
Copy support info ||| Kopiuj informacje dla pomocy
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Kopiuje wersje i to, co jest zainstalowane, do zgłoszenia błędu. Bez nazw, folderów i zapisów.
Support info copied. Paste it into your bug report. ||| Skopiowano informacje dla pomocy. Wklej je do zgłoszenia błędu.
The clipboard is busy. Try again. ||| Schowek jest zajęty. Spróbuj ponownie.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Wybierz kopię do przywrócenia. Najpierw tworzona jest kopia obecnych zapisów, więc możesz to cofnąć. Zachowaj lub przestań zachowywać oznacza kopię tak, by nigdy nie była usuwana automatycznie.
Keep or stop keeping ||| Zachowaj lub przestań zachowywać
The original backup is always kept. ||| Kopia oryginalna jest zawsze zachowywana.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {0} z wydania {1} to nie ten sam plik co przy wcześniejszym pobraniu, więc nie został zainstalowany. Wydanie mogło zostać podmienione: sprawdź jego stronę wydań.
Saves folder ||| Folder zapisów
Copy saves ||| Kopiuj zapisy
COPY SAVES TO ANOTHER RUNNER ||| KOPIUJ ZAPISY DO INNEGO RUNNERA
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| Czyje zapisy pokazuje ta karta: Darner, runnery oparte na Victory (mają wspólny folder zapisów) albo ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| Czyje mody pokazuje ta karta: Darner, runnery oparte na Victory (mają wspólny folder modów) albo ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| Runner, który dostanie kopię tych zapisów, aby twój postęp został przeniesiony.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Kopiuje powyższe zapisy do wybranego runnera. Najpierw tworzona jest kopia jego własnych zapisów, więc możesz je przywrócić. Te zapisy się nie zmieniają.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Kopiuje wybrane pliki modów (.dll i podobne) do folderu modów tego runnera.
Copies a mod's folder into this runner's mods folder. ||| Kopiuje folder moda do folderu modów tego runnera.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Usuwa wszystkie mody tego runnera, także wyłączone. Sam folder modów zostaje.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Odznacz mod, aby go wyłączyć: trafia do folderu mods.disabled obok folderu modów, więc runner go nie wczytuje. Zaznacz go, aby znów go włączyć. Możesz też upuścić pliki i foldery modów na tę kartę, aby je dodać; oryginały zostają na miejscu.
{0} has no saves to copy yet. ||| {0} nie ma jeszcze zapisów do skopiowania.
the {0} save profile of ReVIctory ||| profil zapisów {0} w ReVIctory
Copy the saves of {0} into {1}? ||| Skopiować zapisy z {0} do {1}?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| Skopiowano zapisy z {0} do {1}. Zapisy, które tam były, mają kopię zapasową.
Copying the saves failed: ||| Kopiowanie zapisów nie powiodło się:
There is already a mod called {0} in {1}. Remove one of them first. ||| W {1} jest już mod o nazwie {0}. Najpierw usuń jeden z nich.
On: the runner loads it. Untick to turn it off. ||| Wł.: runner go wczytuje. Odznacz, aby wyłączyć.
Off: kept in mods.disabled. Tick to turn it on. ||| Wył.: przechowywany w mods.disabled. Zaznacz, aby włączyć.
Mods: {0} on, {1} off. ||| Mody: {0} wł., {1} wył.
The first {0} are listed. ||| Wyświetlono pierwsze {0}.
The mod could not be moved: ||| Nie udało się przenieść moda:
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| Trwale usunąć wszystkie mody {0}, także wyłączone? Tego nie można cofnąć.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| Gotowe zapisy z folderu saves w github.com/isaac-btw/AmericasLauncher. Zainstaluj wybrany zapis umieszcza go w Darner, runnerach opartych na Victory albo w ReVIctory (jako osobny profil zapisów). Obecne zapisy są kopiowane przed każdą instalacją (zostaje 5 najnowszych), więc możesz wybrać jeden do przywrócenia. Zainstalowane zapisy są przechowywane, więc karta zapisów może ponownie wczytać jeden jako domyślny dla runnera.
Move your settings ||| Przenieś ustawienia
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Eksport zapisuje ustawienia, opcje uruchamiania i loadery w jednym pliku, na nowy komputer lub do udostępnienia konfiguracji. Nie ma w nim zapisów, modów ani pobranych plików. Import je przejmuje; foldery, których nie ma na tym komputerze, zostają bez zmian.
Export settings... ||| Eksportuj ustawienia...
Import settings... ||| Importuj ustawienia...
Export settings ||| Eksportuj ustawienia
Import settings ||| Importuj ustawienia
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Zapisuje ustawienia, opcje uruchamiania i loadery w pliku .zip. Zawiera wybrane foldery, które mogą zawierać twoją nazwę użytkownika Windows: sprawdź go przed udostępnieniem.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Przejmuje ustawienia, opcje uruchamiania i loadery z wyeksportowanego pliku, a potem uruchamia SimpLoaderVI ponownie.
SimpLoaderVI settings ||| Ustawienia SimpLoaderVI
Settings exported to {0}. ||| Ustawienia wyeksportowano do {0}.
The settings could not be exported: ||| Nie udało się wyeksportować ustawień:
The settings could not be imported: ||| Nie udało się zaimportować ustawień:
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| Przejąć ustawienia, opcje uruchamiania i loadery z tego pliku? SimpLoaderVI uruchomi się ponownie, aby ich użyć.
Loaders in the file: {0}. ||| Loadery w pliku: {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| {0} z nich wskazuje program, którego nie ma na tym komputerze; popraw je na stronie Loadery.
These folders are not on this PC, so the ones set here stay: ||| Tych folderów nie ma na tym komputerze, więc zostają tutejsze:
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Ustawienia zaimportowano. Zamknij i uruchom ponownie SimpLoaderVI, aby użyć wszystkich.
Launch from the tray menu ||| Uruchamiaj z menu w zasobniku
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Dodaje Uruchom i nazwę runnera do menu prawego przycisku ikony w zasobniku, aby uruchomić go bez otwierania okna.
The tray menu launches nothing. ||| Menu w zasobniku niczego nie uruchamia.
Right-click the tray icon and choose Launch {0}. ||| Kliknij prawym przyciskiem ikonę w zasobniku i wybierz Uruchom {0}.
Launch {0} ||| Uruchom {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} nie jest jeszcze zainstalowany: zainstaluj go tutaj, a potem menu w zasobniku będzie mogło go uruchomić.
Other runners ||| Inne runnery
Other runners: Custom Runners and the runners built from source ||| Inne runnery: własne runnery i runnery budowane ze źródeł
YOUR GAME ||| TWOJA GRA
Restore previous build ||| Przywróć poprzednią kompilację
Show more ||| Pokaż więcej
Show less ||| Pokaż mniej
Shows the notes of the last five versions ||| Pokazuje informacje o pięciu ostatnich wersjach
Shows only the newest version's notes ||| Pokazuje tylko informacje o najnowszej wersji
Full release history on GitHub ||| Pełna historia wydań na GitHubie
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Dawniej Nvidia - VIctory: teraz nazywa się Darner, ale działa tak samo. Najlepszy z Nvidią. Instaluj pobiera najnowszy darner.exe z wydań Darnera na git.gtahub.st; Uruchom grę go uruchamia; jego wyjście jest na karcie Darner w panelu Aktywność.
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Otwiera panel Aktywność z wyjściem ReVIctory (Ctrl+J).
Use ||| Użyj
Puts this preset's arguments and variables in the boxes below ||| Wstawia argumenty i zmienne tego presetu do pól poniżej
Save as preset… ||| Zapisz jako preset…
Saves the selected runner's arguments and variables under a name ||| Zapisuje argumenty i zmienne wybranego runnera pod nazwą
Deletes this preset ||| Usuwa ten preset
Clean build files ||| Wyczyść pliki kompilacji
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Usuwa pliki pozostałe po kompilacji. Runner nadal działa; jego następna kompilacja trwa dłużej.
Delete previous build ||| Usuń poprzednią kompilację
Deletes the build kept for Restore previous build. ||| Usuwa kompilację zachowaną dla Przywróć poprzednią kompilację.
Back up saves before updates ||| Kopia zapisów przed aktualizacjami
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Przed aktualizacją runnera jego zapisy są kopiowane do kopii zapasowej, a kopia jest sprawdzana. Jeśli kopia się nie uda, aktualizacja zostaje zatrzymana.
Drag to resize ||| Przeciągnij, aby zmienić rozmiar
Report a problem ||| Zgłoś problem
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Otwiera zgłoszenie na GitHubie z tym dziennikiem. Dane osobiste są ukryte i widzisz wszystko przed wysłaniem.
Open in its own window ||| Otwórz w osobnym oknie
Dock ||| Zadokuj
Put the Activity panel back in the main window ||| Przywraca panel Aktywność do okna głównego
Using the preset {0}. ||| Używany preset: {0}.
Save as preset ||| Zapisz jako preset
Preset name ||| Nazwa presetu
A preset name can be at most {0} characters. ||| Nazwa presetu może mieć najwyżej {0} znaków.
Replace the preset {0}? ||| Zastąpić preset {0}?
A runner can have at most {0} presets. Delete one first. ||| Runner może mieć najwyżej {0} presetów. Najpierw usuń jeden.
Saved the preset {0}. ||| Zapisano preset {0}.
Delete the preset {0}? ||| Usunąć preset {0}?
Deleted the preset {0}. ||| Usunięto preset {0}.
Before the first install ||| Przed pierwszą instalacją
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} tworzą inne osoby, nie SimpLoaderVI. Jest pobierany z:
Nobody here checks its code. Install it only if you trust where it comes from. ||| Nikt tutaj nie sprawdza jego kodu. Zainstaluj go tylko, jeśli ufasz jego źródłu.
Install {0}? ||| Zainstalować {0}?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Kopia zapisów: nie ma jeszcze zapisów do skopiowania.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Zapisy skopiowane i sprawdzone przed aktualizacją (tytuły: {0}). Przywrócisz je na stronie Zapisy.
The saves could not be backed up, so the update was stopped: ||| Nie udało się skopiować zapisów, więc aktualizację zatrzymano:
The saves could not be backed up, so {0} was not updated. ||| Nie udało się skopiować zapisów, więc {0} nie został zaktualizowany.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Jeśli to się powtarza, użyj Zgłoś problem u góry panelu Aktywność. Zobaczysz wszystko, zanim cokolwiek zostanie wysłane.
Open GitHub issue ||| Otwórz zgłoszenie na GitHubie
Copy ||| Kopiuj
The browser could not be opened. Use Copy and paste the text into a new issue. ||| Nie udało się otworzyć przeglądarki. Użyj Kopiuj i wklej tekst do nowego zgłoszenia.
Copied ||| Skopiowano
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Otwiera nowe zgłoszenie na GitHubie z tekstem poniżej. Foldery, nazwy użytkownika i komputera, adresy MAC i identyfikatory Steam są ukryte. Nic nie zostanie wysłane, dopóki nie naciśniesz Submit na GitHubie, a wcześniej możesz tam zmienić tekst.
Build files ||| Pliki kompilacji
No previous build ||| Brak poprzedniej kompilacji
Previous build ||| Poprzednia kompilacja
Delete {0}'s build files? ||| Usunąć pliki kompilacji {0}?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| Runner nadal działa. Jego następna aktualizacja lub kompilacja potrwa dłużej, bo pliki powstaną od nowa.
Could not delete {0}'s build files: {1} ||| Nie udało się usunąć plików kompilacji {0}: {1}
Could not delete {0}'s previous build: {1} ||| Nie udało się usunąć poprzedniej kompilacji {0}: {1}
{0}'s previous build ||| poprzednią kompilację {0}
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Wraca do kompilacji sprzed ostatniej aktualizacji. Obecna kompilacja jest zachowana, więc można to cofnąć tak samo.
Go back to {0}'s previous build? ||| Wrócić do poprzedniej kompilacji {0}?
The current build is kept in its place, so this can be undone the same way. ||| Obecna kompilacja zostaje zachowana na jej miejscu, więc można to cofnąć tak samo.
Could not restore {0}'s previous build: {1} ||| Nie udało się przywrócić poprzedniej kompilacji {0}: {1}
{0}: the previous build is back in use. ||| {0}: znów używana jest poprzednia kompilacja.
PRESETS ||| PRESETY
""";
}
