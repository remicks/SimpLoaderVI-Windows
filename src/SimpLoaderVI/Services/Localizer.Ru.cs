// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Russian text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string RuData = """
# ---- sidebar and window
- New Update available ||| - Доступно обновление
Minimize ||| Свернуть
Maximize / Restore ||| Развернуть / Восстановить
Close ||| Закрыть
Github Page ||| Страница на GitHub
Home ||| Главная
Launch ||| Запуск
Save ||| Сохранить
Mods ||| Моды
Port Status ||| Статус порта
Runners ||| Раннеры
Settings ||| Настройки
Language ||| Язык
A new launcher update is available ||| Доступно обновление лаунчера
Questions & Requests? ||| Вопросы и предложения?
Click here ||| Нажмите здесь
# ---- launch page
Rename this runner ||| Переименовать этот раннер
Launch options for this runner ||| Параметры запуска для этого раннера
Runner Status ||| Статус раннера
Please select a runner ||| Выберите раннер
Runner Settings ||| Настройки раннера
GPU: Off ||| GPU: выкл.
Console: N/A ||| Консоль: н/д
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Выберите видеокарту (AMD, Nvidia или выкл.). При значении «выкл.» рекомендуемые настройки отключены.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Нажмите, чтобы переключать Xbox Series X, Xbox Series S и ВЫКЛ для этого раннера.
↻  Update Source ||| ↻  Обновить исходники
Download or update the runner's source with git. Nothing is built or run. ||| Скачать или обновить исходный код раннера через git. Ничего не собирается и не запускается.
Install / Update ||| Установить / Обновить
⚙  Build ||| ⚙  Собрать
Build the source that is already downloaded. The source is not updated. ||| Собрать уже скачанные исходники. Исходники не обновляются.
▶  Launch Game ||| ▶  Запустить игру
Emulator version: - ||| Версия эмулятора: -
Emulator version: not installed ||| Версия эмулятора: не установлена
Emulator version: unknown ||| Версия эмулятора: неизвестна
Emulator version: {0} ||| Версия эмулятора: {0}
Source: {0} · not built yet ||| Исходники: {0} · ещё не собрано
Source: {0} · built: {1} ||| Исходники: {0} · собрано: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Папка игры и exe-файл игры не выбраны. Выберите их в настройках.
Send ||| Отправить
Git is unavailable ||| Git недоступен
Downloaded, not built ||| Скачано, не собрано
Not installed ||| Не установлен
Source newer than build ||| Исходники новее сборки
Up to date ||| Актуально
New update available ||| Доступно обновление
Could not check for updates ||| Не удалось проверить обновления
Best with Both ||| Лучше всего: оба
Best with AMD ||| Лучше всего: AMD
Best with Nvidia ||| Лучше всего: Nvidia
Best with Unknown ||| Лучше всего: неизвестно
Custom GitHub Repository ||| Свой репозиторий GitHub
Green: Runner is installed and up to date. ||| Зелёный: раннер установлен и актуален.
Red: Runner repository was deleted or is no longer working. ||| Красный: репозиторий раннера удалён или больше не работает.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Жёлтый: в репозитории есть новые исходники («Обновить исходники») или они скачаны, но ещё не собраны («Собрать»).
Yellow: Runner is installed, but an update is available. ||| Жёлтый: раннер установлен, но доступно обновление.
Black: Runner is not built yet. ||| Чёрный: раннер ещё не собран.
Black: Runner is not installed yet. ||| Чёрный: раннер ещё не установлен.
# ---- home
Welcome to Americas Launcher ||| Добро пожаловать в Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Установите раннер, выберите настройки и запустите свою копию игры. Лаунчер бесплатен и всегда останется бесплатным.
Quick Play ||| Быстрая игра
Start setup ||| Начать настройку
Check Update ||| Проверить обновления
Build ||| Собрать
Play ||| Играть
Update ||| Обновить
Quick Play settings ||| Настройки быстрой игры
Change Settings ||| Изменить настройки
New Setup ||| Новая настройка
Delete Setup ||| Удалить настройку
Planned / Future Updates ||| Планируемые обновления
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Языки лаунчера будут добавляться (уже доступны английский, русский, испанский, французский, турецкий, польский, португальский и упрощённый китайский).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Будет добавлен раннер Kelvaroq. Его ещё разрабатывает автор, и он появится здесь после публичного выпуска.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Обновления раннеров будут поддерживаться, и лаунчер будет к ним обновляться.
Release Notes ||| Примечания к выпуску
Buy me a coffee ||| Угостите меня кофе
Runner: {0}. Check Update, Build, then Play. ||| Раннер: {0}. Проверить обновления, Собрать, затем Играть.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Настройте один раз: выберите раннер и его настройки. Дальше остаётся: «Проверить обновления», «Собрать» и «Играть».
Darner has nothing to build: Update downloads darner.exe. ||| У Darner нечего собирать: «Обновить» скачивает darner.exe.
Setup saved. Press Check Update. ||| Настройка сохранена. Нажмите «Проверить обновления».
Checking... ||| Проверка...
darner.exe is not downloaded yet. Press Update. ||| darner.exe ещё не скачан. Нажмите «Обновить».
A new release is available ({0}). Press Update. ||| Доступен новый релиз ({0}). Нажмите «Обновить».
A new release is available. Press Update. ||| Доступен новый релиз. Нажмите «Обновить».
Up to date. ||| Актуально.
Not installed yet. Press Update to download it, then Build. ||| Ещё не установлено. Нажмите «Обновить», чтобы скачать, затем «Собрать».
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| У этого Custom Runner ещё нет URL GitHub. Откройте шестерёнку > «Изменить настройки».
Could not read the latest release. ||| Не удалось прочитать последний релиз.
Could not check (offline or git missing). ||| Не удалось проверить (нет сети или не установлен git).
Could not check: {0} ||| Не удалось проверить: {0}
Rename runner ||| Переименовать раннер
Name for this Custom Runner: ||| Название этого Custom Runner:
OK ||| OK
Cancel ||| Отмена
Next ||| Далее
1. Choose the runner for Quick Play: ||| 1. Выберите раннер для быстрой игры:
Darner: DLSS settings ||| Darner: настройки DLSS
{0}: Custom Runner settings ||| {0}: настройки Custom Runner
{0}: Recommended settings & Launch options ||| {0}: рекомендуемые настройки и параметры запуска
Save and finish setup ||| Сохранить и завершить настройку
Save and close ||| Сохранить и закрыть
Enter the GitHub URL of this Custom Runner first. ||| Сначала введите URL GitHub для этого Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Удалить настройку быстрой игры? Установленные раннеры и их настройки сохранятся.
Start a new setup? It replaces the current one. ||| Начать новую настройку? Она заменит текущую.
# ---- nvidia page
  by TrustNo1-Coder |||   от TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Раньше назывался Nvidia - VIctory: переименован в Darner, но работает так же. Лучше всего с Nvidia. «Установить» скачивает новейший darner.exe из релизов Darner на git.gtahub.st; «Играть с Framegen» запускает его и показывает лог ниже.
1. Get the runner ||| 1. Получить раннер
Install ▾ ||| Установить ▾
Install last ||| Установить последнюю
Downloads the newest darner.exe. ||| Скачивает свежий darner.exe.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Установить последнюю» скачивает свежий darner.exe, «Установить старую» позволяет выбрать более ранний релиз. В обоих случаях спросит, куда сохранить.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Выберите более ранний релиз darner.exe — на случай, если последняя версия сломана.
Install an older version ||| Установка старой версии
Choose a release of darner.exe to download: ||| Выберите релиз darner.exe для скачивания:
Loading releases... ||| Загрузка списка релизов...
Could not load the releases: {0} ||| Не удалось загрузить список релизов: {0}
No releases with a darner.exe were found. ||| Релизы с darner.exe не найдены.
{0}  (installed) ||| {0}  (установлена)
Install old ||| Установить старую
Checks whether the runner has a newer release. ||| Проверяет, есть ли у раннера более новый релиз.
2. Play ||| 2. Игра
Play with Framegen ||| Играть с Framegen
Starts the downloaded darner.exe. ||| Запускает скачанный darner.exe.
Stop ||| Остановить
3. DLSS settings ||| 3. Настройки DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Те же настройки, что в меню F1 игры; сохраняются в darner-settings.txt (меняются только они, остальная часть файла не затрагивается). Применяются при следующем запуске.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Чтобы менять эти настройки, установите раннер Darner и один раз запустите игру. Файл настроек создаётся автоматически при запуске.
FRAME GEN TYPE ||| ТИП ГЕНЕРАЦИИ КАДРОВ
FRAME RATE CAP ||| ОГРАНИЧЕНИЕ FPS
CONSOLE ||| КОНСОЛЬ
SERIES X PICTURE ||| КАРТИНКА SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| КАРТИНКА SERIES S (задаёт режим DLSS)
DLSS MODEL ||| МОДЕЛЬ DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (мод, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Мод, не из этого проекта: генерация кадров DLSS на картах RTX 20 и 30.
FPS at the top ||| FPS сверху
Shows the frame rate at the top of the picture. ||| Показывает частоту кадров в верхней части картинки.
Stats panel (F3) ||| Панель статистики (F3)
The stats panel in the game. ||| Панель статистики в игре.
Fullscreen (no border) ||| Полный экран (без рамки)
Mouse capture ||| Захват мыши
Mouse and keyboard ||| Мышь и клавиатура
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Игра с мышью и клавиатурой (клавиши меняются в игре: F1 > KEY BINDINGS).
Keybinds ||| Клавиши
Preload shaders (next start only) ||| Предзагрузка шейдеров (только при следующем запуске)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Создаёт все шейдеры до начала игры: это занимает время, возможно, долгое. Выполняется один раз, при следующем запуске через «Играть с Framegen».
Other settings ||| Другие настройки
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Остальное меню F1 игры: настройки картинки, управление и переключатели производительности. Сохраняются той же кнопкой «Сохранить настройки».
Save settings ||| Сохранить настройки
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Совет: оказавшись в игре, нажмите F1, чтобы открыть её собственное меню настроек (DLSS, генерация кадров, ограничение FPS и другое).
Log ||| Журнал
Installed: {0} (release {1}) ||| Установлено: {0} (релиз {1})
Installed: {0} ||| Установлено: {0}
Not installed yet. Click Install. ||| Ещё не установлено. Нажмите «Установить».
Downloading darner.exe... ||| Скачивание darner.exe...
Downloading darner.exe... {n0}% ||| Скачивание darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Скачивание darner.exe... {n0} МБ
Install failed: {0} ||| Не удалось установить: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Последний релиз: {0}. Установленная версия неизвестна: нажмите «Установить», чтобы обновить.
Up to date (release {0}). ||| Актуально (релиз {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Доступно обновление ({0} -> {1}). Нажмите «Установить», чтобы обновить.
Could not check (offline?). ||| Не удалось проверить (нет сети?).
Loaded from {0} ||| Загружено из {0}
Saved. Applies at the next start of darner.exe. ||| Сохранено. Применится при следующем запуске darner.exe.
Could not save: {0} ||| Не удалось сохранить: {0}
Choose the folder with your game files and exe ||| Выберите папку с файлами игры и exe
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe нужно скачать в папку, где лежат файлы игры и её exe (папка с game_scarlett_master.exe).
Next, choose that folder. ||| Сейчас выберите эту папку.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Клавиши мыши и клавиатуры по умолчанию (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Включите «Мышь и клавиатура» и сохраните. В игре нажмите F1 > Key bindings (mouse and keyboard), чтобы изменить клавиши. Они сохраняются в bindings.ini в {0}.
Sensitivity ||| Чувствительность
Move up ||| Движение вперёд
Move down ||| Движение назад
Move left ||| Движение влево
Move right ||| Движение вправо
Right trigger (RT) ||| Правый триггер (RT)
Left trigger (LT) ||| Левый триггер (LT)
Left bumper (LB) ||| Левый бампер (LB)
Right bumper (RB) ||| Правый бампер (RB)
Left stick click (LS) ||| Нажатие левого стика (LS)
Right stick click (RS) ||| Нажатие правого стика (RS)
Menu ||| Меню
View ||| Вид
D-pad up ||| Крестовина вверх
D-pad down ||| Крестовина вниз
D-pad left ||| Крестовина влево
D-pad right ||| Крестовина вправо
# ---- port status
Data is fetched live from  ||| Данные загружаются напрямую с 
Loading... ||| Загрузка...
Refresh ||| Обновить
Overall progress · closest effort to playable ||| Общий прогресс · ближайший к играбельности проект
Top 3 avg: --% ||| Среднее топ-3: --%
Top 3 avg: {0}% · Reached: {1} ||| Среднее топ-3: {0}% · Достигнуто: {1}
Story progress ||| Прогресс сюжета
Rendering ||| Рендеринг
Performance ||| Производительность
Stability ||| Стабильность
What changed ||| Что изменилось
Click any runner to open its GitHub repository in your browser. ||| Нажмите на любой раннер, чтобы открыть его репозиторий GitHub в браузере.
Open GitHub ↗ ||| Открыть GitHub ↗
Standalone program. Opens its GitHub repository. ||| Самостоятельная программа. Открывает её репозиторий GitHub.
Report a test ||| Сообщить о тесте
Failed to load: {0} ||| Не удалось загрузить: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Эту страницу поддерживают все раннеры на основе Victory.
Save folder ||| Папка сохранений
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Находится автоматически: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Title ID у каждого компьютера свой, поэтому лаунчер определяет его сам. Если их несколько, можно выбрать, какой title использовать.
Open save folder ||| Открыть папку сохранений
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Папки сохранений пока нет. Установите раннер Darner и один раз запустите игру: папка создаётся автоматически.
Only works with the Darner based runner. ||| Работает только с раннером на основе Darner.
Mods folder ||| Папка модов
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Лаунчер создаёт её, если её нет. Раннер загружает все .dll из неё при следующем запуске. Папку здесь изменить нельзя.
Open mods folder ||| Открыть папку модов
No mods are installed. ||| Моды не установлены.
Installed in the mods folder: {0} ||| В папке модов: {0}
The mods folder could not be created: {0} ||| Не удалось создать папку модов: {0}
Open folder ||| Открыть папку
Could not open the folder: {0} ||| Не удалось открыть папку: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Настройте папку игры, путь к exe, хранилище и обновления лаунчера.
Check for Updates ||| Проверить обновления
Auto Update: OFF ||| Автообновление: ВЫКЛ
Auto Update: ON ||| Автообновление: ВКЛ
Current version ||| Текущая версия
Current version: v{0} ||| Текущая версия: v{0}
Update Now ||| Обновить сейчас
Game Folder ||| Папка игры
Select Game Folder ||| Выбрать папку игры
Game Executable ||| Исполняемый файл игры
Select Game Exe ||| Выбрать exe игры
Custom Runners ||| Свои раннеры
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Три слота для ваших раннеров. Введите URL репозитория GitHub без «.git» в конце. Пример: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Рекомендуемые настройки и параметры запуска
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Что рекомендует проект каждого раннера (выберите свой GPU на экране запуска), а также ваши дополнительные аргументы и переменные. Ваши значения имеют приоритет над рекомендуемыми.
Recommended settings ||| Рекомендуемые настройки
Recommended settings: ON ||| Рекомендуемые настройки: ВКЛ
Recommended settings: OFF ||| Рекомендуемые настройки: ВЫКЛ
Launch options ||| Параметры запуска
RUNNER ||| РАННЕР
EXTRA ARGUMENTS ||| ДОПОЛНИТЕЛЬНЫЕ АРГУМЕНТЫ
Added after the runner's own arguments, e.g. --console series-s ||| Добавляются после собственных аргументов раннера, например --console series-s
ENVIRONMENT VARIABLES ||| ПЕРЕМЕННЫЕ СРЕДЫ
Name ||| Имя
Value ||| Значение
Remove ||| Удалить
None yet. Add one, or paste a list of NAME=value lines. ||| Пока нет. Добавьте переменную или вставьте список строк вида NAME=value.
+ Add ||| + Добавить
Add a variable ||| Добавить переменную
Paste list ||| Вставить список
Add NAME=value lines from the clipboard ||| Добавить строки NAME=value из буфера обмена
Copy list ||| Копировать список
Copy these variables as NAME=value lines ||| Скопировать эти переменные как строки NAME=value
Remove all ||| Удалить все
Remove every variable for this runner ||| Удалить все переменные этого раннера
Storage & Cache ||| Хранилище и кэш
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Установленные раннеры, кэш конвейеров / шейдеров и пользовательские папки. Cool Start сбрасывает всё.
Cool Start (Reset) ||| Cool Start (сброс)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Удалить все раннеры, кэш и локальные файлы Americas Launcher, чтобы начать с чистого листа
Refresh Sizes ||| Обновить размеры
Custom Directories ||| Пользовательские папки
Runners Folder ||| Папка раннеров
Browse... ||| Обзор...
Reset ||| Сбросить
Pipeline Cache ||| Кэш конвейеров
Pipeline / Shader Cache ||| Кэш конвейеров / шейдеров
Delete Cache ||| Удалить кэш
Installed Runners ||| Установленные раннеры
Delete ||| Удалить
Review Before Build: OFF ||| Проверка перед сборкой: ВЫКЛ
Review Before Build: ON ||| Проверка перед сборкой: ВКЛ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Разделяет «Установить / Обновить» на «Обновить исходники» (скачивает раннер через git, ничего не собирает и не запускает) и «Собрать» (собирает скачанные исходники без обновления), чтобы новый код раннера можно было проверить до сборки.
Select Custom Runners Directory ||| Выберите папку для своих раннеров
Select Custom Pipeline / Shader Cache Directory ||| Выберите папку для кэша конвейеров / шейдеров
Select the game folder ||| Выберите папку игры
Select the game exe (Game.exe) ||| Выберите exe игры (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Для Darner рекомендуемые настройки отключены (раннер управляет настройками сам).
GPU is set to Off — recommended settings are disabled. ||| GPU выключен — рекомендуемые настройки отключены.
This runner has no recommended settings. ||| У этого раннера нет рекомендуемых настроек.
Arguments: {0} ||| Аргументы: {0}
Environment variables: none. ||| Переменные среды: нет.
Environment variables: ||| Переменные среды:
No runners are installed yet. Install one on the Launch page first. ||| Раннеры ещё не установлены. Сначала установите один на странице запуска.
Nothing to paste: copy lines like NAME=value first. ||| Нечего вставлять: сначала скопируйте строки вида NAME=value.
Nothing to copy yet. ||| Пока нечего копировать.
Copied {n0} variable(s) to the clipboard. ||| Скопировано переменных в буфер обмена: {n0}.
Could not copy: {0} ||| Не удалось скопировать: {0}
Not saved: {0} ||| Не сохранено: {0}
Saved. No launch options. It starts normally. ||| Сохранено. Параметров запуска нет, запуск обычный.
No launch options. It starts normally. ||| Параметров запуска нет, запуск обычный.
Saved. {n0} variable(s), arguments: {1}. ||| Сохранено. Переменных: {n0}, аргументы: {1}.
Saved. {n0} variable(s). ||| Сохранено. Переменных: {n0}.
{n0} variable(s), arguments: {1}. ||| Переменных: {n0}, аргументы: {1}.
{n0} variable(s). ||| Переменных: {n0}.
Add a name. ||| Укажите имя.
A name cannot contain =. ||| Имя не может содержать «=».
This name is already in a row above. ||| Это имя уже есть в строке выше.
# ---- launcher update
Checking for updates... ||| Проверка обновлений...
No releases published yet (current: v{0}). ||| Релизов пока нет (текущая: v{0}).
Update available: {0} (current: v{1}). ||| Доступно обновление: {0} (текущая: v{1}).
You are up to date (v{0}). ||| У вас актуальная версия (v{0}).
Latest release: {0} (current: v{1}). ||| Последний релиз: {0} (текущая: v{1}).
Could not check for updates: {0} ||| Не удалось проверить обновления: {0}
Update failed: {0} ||| Не удалось обновиться: {0}
Update {0} found, but its download is not ready yet. ||| Найдено обновление {0}, но файл для загрузки ещё не готов.
Updating to {0}... the launcher restarts by itself. ||| Обновление до {0}... лаунчер перезапустится сам.
Updating to {0}: {1} ||| Обновление до {0}: {1}
Auto Update failed: {0} ||| Автообновление не удалось: {0}
Downloading update... ||| Загрузка обновления...
Extracting update... ||| Распаковка обновления...
Restarting launcher... ||| Перезапуск лаунчера...
Downloading update... {0}% ||| Загрузка обновления... {0}%
Checking the download... ||| Проверка загрузки...
Installing update... ||| Установка обновления...
Restore previous version ||| Восстановить прежнюю версию
Puts back the version you had before the last update and restarts. ||| Возвращает версию, которая была до последнего обновления, и перезапускает.
Restore v{0} ||| Вернуть v{0}
Updated from v{0} to v{1}. ||| Обновлено с v{0} до v{1}.
Updated to v{0}. ||| Обновлено до v{0}.
Put SimpLoaderVI v{0} back and restart? ||| Вернуть SimpLoaderVI v{0} и перезапустить?
Restore failed: {0} ||| Не удалось восстановить: {0}
Install SimpLoaderVI {0} now? ||| Установить SimpLoaderVI {0} сейчас?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI скачает и проверит установщик, закроется, тихо установит его и откроется снова.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI скачает и проверит обновление, заменит свои программные файлы и перезапустится. Текущая версия сохраняется, чтобы её можно было вернуть.
Your settings, loaders, saves and mods are not changed. ||| Ваши настройки, загрузчики, сохранения и моды не меняются.
Update SimpLoaderVI ||| Обновить SimpLoaderVI
Updating SimpLoaderVI ||| Обновление SimpLoaderVI
Restoring the previous version ||| Восстановление прежней версии
Updating to {0}... SimpLoaderVI restarts by itself. ||| Обновление до {0}... SimpLoaderVI перезапустится сам.
it took too long. Nothing was installed. ||| это заняло слишком много времени. Ничего не установлено.
GitHub did not answer in time. ||| GitHub не ответил вовремя.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Доступно обновление: {0} (текущая: v{1}). Его загрузка ещё не готова.
Checking the release checksums... ||| Проверка контрольных сумм релиза...
Unpacking the update... ||| Распаковка обновления...
Starting the installer... ||| Запуск установщика...
GitHub is limiting update checks right now. Try again later. ||| GitHub сейчас ограничивает проверки обновлений. Попробуйте позже.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Эта копия SimpLoaderVI не может обновиться сама. Скачайте новую версию со страницы релиза.
# ---- dialogs
Error ||| Ошибка
Cool Start (Clean Reset) ||| Cool Start (полный сброс)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start удалит все установленные раннеры (Victory / XCL), кэш конвейеров/шейдеров и сбросит локальные файлы Americas Launcher.
Are you sure you want to start fresh? ||| Вы уверены, что хотите начать с чистого листа?
Cool Start complete. All runners and local files have been reset. ||| Cool Start завершён. Все раннеры и локальные файлы сброшены.
Cool Start failed: {0} ||| Cool Start не удался: {0}
Remove all {n0} environment variable(s) for {1}? ||| Удалить все переменные среды ({n0}) для {1}?
Remove all variables ||| Удалить все переменные
Failed to delete pipeline cache: {0} ||| Не удалось удалить кэш конвейеров: {0}
Failed to delete {0}: {1} ||| Не удалось удалить {0}: {1}
No GitHub URL is set for this runner yet. ||| Для этого раннера ещё не задан URL GitHub.
Could not open browser: {0} ||| Не удалось открыть браузер: {0}
Before you launch ||| Перед запуском
Before the game starts: ||| Перед запуском игры:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Параметра «Pipeline» больше нет. Игра сама собирает кэш во время игры. К второму-третьему запуску конвейеры будут построены.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Параметр Xbox Series S / X не работает с некоторыми раннерами. Если появляется чёрный экран или происходит сбой, попробуйте другую версию Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Рекомендуется использовать рекомендуемые настройки каждого раннера. Увидеть их и узнать, что они делают, можно в настройках.
What limits FPS (F2) ||| Что ограничивает FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Строка вверху показывает, что сдерживает частоту кадров (видеокарта, процессор, ещё создающиеся шейдеры) и что может помочь. F2 включает и выключает её прямо во время игры.
Controls ||| Управление
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: подсказки геймпада, а при включённых мыши и клавиатуре — клавиатурные. Gamepad, DualSense: только контроллеры. Keyboard: игра всегда видит клавиатуру и мышь.
Vehicle auto-center ||| Автоцентрирование в транспорте
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Вкл.: игра возвращает камеру за транспорт, которым вы управляете. Выкл.: камера остаётся там, куда вы её повернули.
English keyboard ||| Английская раскладка
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Вкл.: в окне игры используется английская раскладка, чтобы ввод на другом языке не перехватывал клавиши.
GPU (part of its name) ||| GPU (часть названия)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Какая видеокарта запускает игру на ПК с несколькими картами. Auto — выбор остаётся за Windows и игрой.
Frame gen paused in movies ||| Генерация кадров на паузе в роликах
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Вкл.: генерация кадров ставится на паузу, пока игра показывает ролик. В игровом мире игра работает с роликом почти каждый кадр, поэтому «вкл.» может отключить генерацию кадров совсем.
Force 3x on RTX 40 (mod) ||| Принудительно 3x на RTX 40 (мод)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: генерация кадров DLSS 3x через MFG Unlocker (мод). На RTX 40 нет flip metering: темп кадров менее ровный, чем при 2x. Если карта выдаёт меньше, остаётся 2x. Применяется при следующем запуске.
Light estimate ||| Оценка освещения
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Свет для мест, которые игра освещает трассировкой лучей, но она отключена. Чем выше значение, тем ярче тени. Off: света нет, поэтому комнаты и тени темнее.
Gray shadow lift ||| Подъём серых теней
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Осветляет тёмные пиксели сцены до интерфейса. 0% — выкл., 100% — максимальный подъём. Применяется сразу и сохраняется без перезапуска.
Neutral probe light ||| Нейтральный свет зондов
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Вкл.: простой серый свет там, где у оценки освещения его нет, вместо цветного оттенка. Не действует при включённой трассировке лучей или выключенной оценке освещения.
Reflection estimate ||| Оценка отражений
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Вкл.: отражения получают замену тому, что они показали бы, вместо неба. Цвета могут получиться странными: выключите, если отражения выглядят неправильно.
Fog cap ||| Предел света тумана
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Максимум света, который может быть у тумана и дымки. Меньше — туман не светится слишком ярко. None: как делает игра.
Ray tracing ||| Трассировка лучей
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Трассировка лучей в игре: свет, тени, отражения. Выглядит лучше всего, но медленнее и требует больше памяти видеокарты. Off: вместо неё используется оценка освещения.
Water light ||| Освещение воды
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Вкл.: вода получает свет своей глубины. Выкл.: вода темнее и синее, немного быстрее.
Face relocation and heat haze ||| Перенос лиц и тепловое марево
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: два шага игры пропускаются — перенос лиц и тепловое марево. Быстрее; на некоторых картах они портили картинку. Run: игра выполняет оба.
Repainted textures ||| Перерисованные текстуры
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Текстуры, которые игра перерисовывает молча, проверяются так часто. Чаще — изменения видны раньше, но это стоит времени. Off: обычные проверки.
Early depth test ||| Ранний тест глубины
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Вкл.: пиксели, скрытые за другими, отбрасываются до закраски, как на консоли. Быстрее. Выкл. — для тестов.
Skip big copy-backs ||| Пропуск больших обратных копий
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Вкл.: то, что шейдеры пишут в большие буферы, остаётся на видеокарте и не копируется обратно в ПК каждый кадр. Быстрее. Выключайте только чтобы проверить пропавшую часть картинки.
Soft views (no cut freezes) ||| Мягкие представления (без зависаний на кат-сценах)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Вкл.: память, которую игра отображает дважды, хранится как копии, а не как окна-представления, которые вызывали зависания на кат-сценах.
Texture no wait ||| Текстуры без ожидания
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Вкл.: текстура, которая ещё загружается, показывается в том виде, какой есть, без ожидания. Меньше задержек, но на мгновение текстура может быть размытой.
Relay (speed, triangles) ||| Ретрансляция (скорость, треугольники)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Отправляет отрисовку игры на видеокарту из нашего потока. Чем выше уровень, тем быстрее, но на некоторых ПК могут появиться сломанные треугольники: если так, уменьшите.
Card steps ||| Шаги на видеокарте
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Шаги, которые ждали видеокарту на процессоре, выполняются на видеокарте по порядку. Чем выше уровень, тем быстрее; если картинка ломается, уменьшите.
Constants after placed copies ||| Константы после размещённых копий
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Вкл.: заполнение, читающее то, что только что записала копия, берёт данные с видеокарты, а не после ожидания. На некоторых ПК быстрее.
Narrow GPU barriers ||| Узкие барьеры GPU
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Вкл.: ожидания между задачами GPU охватывают только используемое, а не всё. Может быть быстрее. Тест: выключите, если картинка ломается.
Indirect batch ||| Пакеты непрямых вызовов
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Отрисовки, которые игра поручает вычислить видеокарте, отправляются пакетами. Чем выше уровень, тем крупнее пакеты и быстрее. Уменьшите, если части картинки пропадают.
Card compares from (KB) ||| Сравнение на карте от (КБ)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Наименьший буфер игры, изменения которого проверяются на видеокарте вместо процессора. 64 — проверяется больше буферов: меньше нагрузка на процессор, больше памяти видеокарты.
Constants heap in place ||| Куча констант на месте
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Вкл.: небольшая графическая куча игры хранится в памяти видеокарты на месте, а не в виде копий. Тест: выключите, если картинка ломается.
Thin lists ||| Тонкие списки
Video memory limit ||| Лимит видеопамяти
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Ограничивает видеопамять, которую использует игра, оставляя место другим программам. Число в МБ, не меньше 2048. Пусто: бюджет Windows.
Clear shader cache ||| Очистить кэш шейдеров
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Вкл.: удаляет переведённые шейдеры при запуске, чтобы они собрались заново. Используйте, если после обновления картинка сломалась.
Preload shaders ||| Предзагрузка шейдеров
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Вкл.: собирает все шейдеры до запуска игры. Меньше подвисаний потом, но долгое первое ожидание.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Вкл.: вызовы отрисовки игры записываются в наших потоках. Обычно быстрее. Генерации кадров это нужно, как и асинхронная отправка.
Join parts ||| Объединение частей
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Сколько частей работы игры отправляется на видеокарту как одна. 8 — меньше, но крупнее порции: меньше нагрузка на процессор.
Async submit (frame gen without thin) ||| Асинхронная отправка (генерация кадров без тонких списков)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Вкл.: работа для видеокарты отправляется из нашего потока по порядку. Позволяет работать генерации кадров при выключенных тонких списках.
Controls and display ||| Управление и экран
Frame generation ||| Генерация кадров
Performance (advanced) ||| Производительность (расширенно)
Picture ||| Картинка
Hardware ray tracing ||| Аппаратная трассировка лучей
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Лучи игры на RT-ядрах видеокарты. Эксперимент: вместо трассировки лучей выше, а не вместе с ней. Шейдеры трассировки лучей транслируются заново.
More options ||| Дополнительные параметры
Delete darner.exe in folder ||| Удалить darner.exe в папке
Deletes the darner.exe in the folder you chose. ||| Удаляет darner.exe в выбранной вами папке.
Stop the game before deleting darner.exe. ||| Остановите игру перед удалением darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Удалять пока нечего: darner.exe не скачан. Сначала установите раннер.
Could not delete darner.exe: {0} ||| Не удалось удалить darner.exe: {0}
1. Custom Runner 1 ||| 1. Пользовательский runner 1
2. Custom Runner 2 ||| 2. Пользовательский runner 2
3. Custom Runner 3 ||| 3. Пользовательский runner 3
1. Get FoxHound ||| 1. Получить FoxHound
1080p to 1440p ||| 1080p до 1440p
1113x626 (Balanced) ||| 1113x626 (Сбалансированный)
1280x720 (Quality) ||| 1280x720 (Качество)
2. Game Settings ||| 2. Настройки игры
3. Settings ||| 3. Настройки
30 (the game) ||| 30 (игра)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ультрапроизводительность, самый быстрый)
6x (most) ||| 6x (максимум)
960x540 (Performance) ||| 960x540 (Производительность)
Auto ||| Авто
Auto (by mode) ||| Авто (по режиму)
Balanced ||| Сбалансированный
DARK AREAS (number, e.g. 0.8) ||| ТЁМНЫЕ ОБЛАСТИ (число, например 0.8)
DISPLAY ||| ЭКРАН
DLAA (native) ||| DLAA (нативный)
Default ||| По умолчанию
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Скачивает foxhound-windows-x64.zip из последнего релиза и распаковывает его.
FSR 3 (older cards) ||| FSR 3 (старые карты)
Full (default) ||| Полная (по умолчанию)
Half ||| Половинная
High ||| Высокая
Install ||| Установить
LOG (e.g. warn) ||| ЛОГ (например, warn)
Launch Game ||| Запустить игру
Low ||| Низкая
Medium ||| Средняя
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Требуется перезапуск. Экраны загрузки и графика меню остаются в полном разрешении при любой настройке.
None ||| Нет
Off ||| Выкл.
Open FoxHound ||| Открыть FoxHound
PROCESS PRIORITY ||| ПРИОРИТЕТ ПРОЦЕССА
PROFILE ||| ПРОФИЛЬ
Quality ||| Качество
RESOLUTION ||| РАЗРЕШЕНИЕ
Releases page ||| Страница релизов
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Работает автономно. Установить скачивает zip FoxHound и распаковывает его; Открыть FoxHound запускает Foxhound.exe, у которого есть своё окно настроек (в игре нажмите F1 для её настроек).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| ПАПКА STREAMLINE (для DLSS; bin\x64 из SDK Streamline от NVIDIA)
Series S (faster) ||| Series S (быстрее)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Запускает Foxhound.exe. Его настройки (разрешение, DLSS, папки...) находятся в его собственном окне.
TEXTURE LOADING ||| ЗАГРУЗКА ТЕКСТУР
TEXTURE QUALITY (lower uses less video memory) ||| КАЧЕСТВО ТЕКСТУР (низкие значения используют меньше видеопамяти)
Ultra Performance ||| Ультрапроизводительность
VRAM LIMIT (GB, or auto) ||| ЛИМИТ VRAM (ГБ или авто)
WATER (value from launcher.ini) ||| ВОДА (значение из launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Записывается как есть. Используйте значение, которое уже есть в launcher.ini.
Americas Launcher crashed ||| Americas Launcher аварийно завершил работу
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Включите «Мышь и клавиатура» и сохраните. В игре нажмите F1 > Управление (мышь и клавиатура), чтобы изменить клавиши.
Could not save: ||| Не удалось сохранить:
Downloading FoxHound... ||| Скачивание FoxHound...
Game exe (game_scarlett_master.exe) ||| EXE игры (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Сначала запустите Foxhound.exe один раз: тогда создаётся файл настроек.
Saved. FoxHound uses them the next time it starts. ||| Сохранено. FoxHound применит их при следующем запуске.
Streamline folder (bin\x64) ||| Папка Streamline (bin\x64)
Unpacking... ||| Распаковка...
The mods folder could not be created: ||| Не удалось создать папку модов:
Could not check: ||| Не удалось проверить:
Custom Runner ||| Пользовательский runner
Auto Update failed: ||| Автообновление не удалось:
Could not check for updates: ||| Не удалось проверить обновления:
Failed to load: ||| Не удалось загрузить:
Install failed: ||| Установка не удалась:
Loaded from ||| Загружено из
Update failed: ||| Обновление не удалось:
Custom Runner 1 ||| Пользовательский runner 1
Custom Runner 2 ||| Пользовательский runner 2
Custom Runner 3 ||| Пользовательский runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Готовый файл: «Установить последнюю» или «Установить старую» скачивает leila.exe. Ничего не собирается.
Could not load the FoxHound releases: {0} ||| Не удалось загрузить релизы FoxHound: {0}
(experimental) ||| (экспериментальная)
(installed) ||| (установлена)
No releases with a foxhound zip were found. ||| Релизы с архивом foxhound не найдены.
Choose a FoxHound release to download: ||| Выберите релиз FoxHound для скачивания:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Установить последнюю» скачивает новейший стабильный FoxHound. «Установить старую» позволяет выбрать любой релиз, включая экспериментальные.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Скачивает новейший стабильный foxhound-windows-x64.zip. Экспериментальные релизы не используются.
Pick any FoxHound release, including experimental ones. ||| Выбрать любой релиз FoxHound, включая экспериментальные.
Darner Save ||| Сохранения Darner
VIctory Based Runners Save ||| Сохранения раннеров на базе VIctory
Darner Mods ||| Моды Darner
VIctory Based Runners Mods ||| Моды раннеров на базе VIctory
Works with the Victory based runners. ||| Работает с раннерами на базе Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Папки сохранений пока нет. Запустите раннер на базе Victory один раз; папка создастся автоматически.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Находится автоматически: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID у каждого компьютера свой, поэтому лаунчер находит его сам. Если их несколько, можно выбрать, какой title использовать.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Лаунчер создаёт её, если её нет. Папку здесь нельзя изменить.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Показать или скрыть навигацию (Ctrl+B)
Cancel download ||| Отменить загрузку
Stop the download that is running ||| Останавливает текущую загрузку
Activity ||| Активность
Toggle activity panel (Ctrl+J) ||| Показать или скрыть панель активности (Ctrl+J)
Hide activity ||| Скрыть активность
Close activity ||| Закрыть активность
Local loaders and runners ||| Локальные загрузчики и раннеры
Local Loaders ||| Локальные загрузчики
Saves ||| Сохранения
Sources ||| Источники
A launcher update is available ||| Доступно обновление лаунчера
Based on Americas Launcher ||| Основан на Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Добавьте файлы .bat, .cmd или .exe, которые уже есть на компьютере. Добавляйте только файлы, которым доверяете: они запускаются с вашими текущими правами.
Add Loader ||| Добавить загрузчик
_Name ||| _Имя
_Loader file ||| _Файл загрузчика
_Working folder (optional) ||| _Рабочая папка (необязательно)
Leave blank to use the loader's folder. ||| Оставьте пустым, чтобы использовать папку загрузчика.
_Arguments (one per line) ||| _Аргументы (по одному в строке)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Вводите каждый аргумент на отдельной строке, без кавычек. Пробелы внутри строки сохраняются. Пустые строки пропускаются. Пакетные файлы принимают только простые значения: без кавычек, %, !, ^, &, |, < и >.
Show console window (for console programs and scripts) ||| Показывать окно консоли (для консольных программ и скриптов)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Сохраните изменения перед запуском. Удаление загрузчика удаляет только эту запись; его файлы остаются на диске.
No loaders yet. Choose Add Loader to get started. ||| Загрузчиков пока нет. Нажмите «Добавить загрузчик», чтобы начать.
Save Loader ||| Сохранить загрузчик
Save and launch ||| Сохранить и запустить
Saves any changes to this loader, then starts it. ||| Сохраняет изменения этого загрузчика и запускает его.
Stop Loader ||| Остановить загрузчик
Remove Entry ||| Удалить запись
Remove loader entry ||| Удалить запись загрузчика
Edit settings or launch this saved loader. ||| Измените настройки или запустите этот сохранённый загрузчик.
Discard the unsaved loader changes? ||| Отменить несохранённые изменения загрузчика?
Choose Add Loader to create an entry. ||| Нажмите «Добавить загрузчик», чтобы создать запись.
Browse to a loader, give it a name, then choose Save Loader. ||| Выберите загрузчик, дайте ему имя и нажмите «Сохранить загрузчик».
Choose a local loader ||| Выберите локальный загрузчик
Choose the loader's working folder ||| Выберите рабочую папку загрузчика
Loader saved. Ready to launch. ||| Загрузчик сохранён. Можно запускать.
Could not save loader: {0} ||| Не удалось сохранить загрузчик: {0}
Entry removed. No files were deleted. ||| Запись удалена. Файлы не удалялись.
Could not remove entry: {0} ||| Не удалось удалить запись: {0}
Could not run loader: {0} ||| Не удалось запустить загрузчик: {0}
Stopping loader... ||| Остановка загрузчика...
Could not stop loader: {0} ||| Не удалось остановить загрузчик: {0}
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GPU: N/A ||| GPU: не применимо
Series X ||| Series X
Console: Off ||| Консоль: выкл.
This runner has no graphics card setting. ||| У этого раннера нет настройки видеокарты.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| Ваша видеокарта (AMD, Nvidia или выкл.). Когда выключено, рекомендуемые настройки не используются.
The console this runner reports: Series X, Series S (faster), or Off. ||| Консоль, которую сообщает раннер: Series X, Series S (быстрее) или выкл.
This runner has no console selection. ||| У этого раннера нет выбора консоли.
Install latest ||| Установить последнюю
Other versions… ||| Другие версии…
Other versions ||| Другие версии
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| «Установить последнюю» скачивает новейший leila.exe. «Другие версии» позволяет выбрать более ранний выпуск. Оба спрашивают, куда сохранить.
Downloads the newest leila.exe into the folder you choose. ||| Скачивает новейший leila.exe в выбранную папку.
Pick an earlier release of leila.exe. ||| Выберите более ранний выпуск leila.exe.
No releases with a leila.exe were found. ||| Выпуски с leila.exe не найдены.
Choose a release of leila.exe to download: ||| Выберите выпуск leila.exe для загрузки:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Выберите папку для leila.exe (Leila настроит папку игры при первом запуске)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| «Установить последнюю» скачивает новейший darner.exe. «Другие версии» позволяет выбрать более ранний выпуск. Оба спрашивают, куда сохранить.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Раньше Nvidia - VIctory: теперь называется Darner, но работает так же. Лучше всего с Nvidia. «Установить» скачивает новейший darner.exe из выпусков Darner на git.gtahub.st; «Играть с Framegen» запускает его; его вывод — на панели «Активность».
Show Darner's log ||| Показать журнал Darner
Opens the Activity panel on Darner's output (Ctrl+J). ||| Открывает панель «Активность» с выводом Darner (Ctrl+J).
Could not load the releases from the release page: {0} ||| Не удалось загрузить выпуски со страницы выпусков: {0}
No releases with a darner.exe were found on the release page. ||| На странице выпусков не найдено выпусков с darner.exe.
Delete darner.exe from {0}? ||| Удалить darner.exe из {0}?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| Файлы игры и настройки Darner останутся. Установите его снова из меню «Установить».
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Сохранено. Darner запущен: перезапустите его, чтобы применить (пока он работает, меню F1 может их перезаписать).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| «Установить последнюю» скачивает новейший стабильный FoxHound. «Другие версии» позволяет выбрать любой выпуск, включая экспериментальные.
Close FoxHound before installing another version. ||| Закройте FoxHound перед установкой другой версии.
Could not check for updates (offline?). ||| Не удалось проверить обновления (нет сети?).
Latest release: {0}. Click Install to download it. ||| Последний выпуск: {0}. Нажмите «Установить», чтобы скачать его.
A new release is available ({0} -> {1}). Click Install to update. ||| Доступен новый выпуск ({0} -> {1}). Нажмите «Установить», чтобы обновить.
Could not start Foxhound.exe: {0} ||| Не удалось запустить Foxhound.exe: {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Сохранено в {0}. FoxHound читает их при запуске. Ключи, которых нет на этой странице, остаются как есть.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Настроек FoxHound пока нет. Запустите Foxhound.exe один раз и выберите папку игры, после этого настройки появятся здесь.
Could not read FoxHound's settings: {0} ||| Не удалось прочитать настройки FoxHound: {0}
Saved. FoxHound is running: restart it to use them. ||| Сохранено. FoxHound запущен: перезапустите его, чтобы применить.
Fullscreen (borderless) ||| Полный экран (без рамки)
Borderless window ||| Окно без рамки
Window with a title bar ||| Окно с заголовком
Detail on demand ||| Детали по запросу
All detail loaded ||| Все детали загружены
Above normal ||| Выше среднего
Profile {n0} ||| Профиль {n0}
Choose game folder ||| Выбрать папку игры
Pick the folder with the game; its exe is found for you. ||| Выберите папку с игрой; её exe будет найден автоматически.
The game folder and game exe are not chosen yet. ||| Папка игры и exe игры ещё не выбраны.
A clear path from setup to play ||| Понятный путь от настройки до игры
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Скачайте раннер, проверьте исходный код, затем соберите и запустите. Вывод сборки и игры появляется на панели «Активность».
Add a local .bat, .cmd, or .exe loader ||| Добавьте локальный загрузчик .bat, .cmd или .exe
Welcome to SimpLoaderVI ||| Добро пожаловать в SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Настройте «Быструю игру» один раз, затем проверяйте обновления и играйте в свою копию игры. У раннеров, загрузчиков, сохранений и модов есть свои страницы. SimpLoaderVI бесплатен и всегда будет бесплатным.
Your own loaders ||| Ваши загрузчики
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Добавьте существующий файл .bat, .cmd или .exe. Сохраните его аргументы и рабочую папку и запускайте, когда нужно.
Open Local Loaders ||| Открыть локальные загрузчики
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Настройте один раз: выберите раннер и его настройки. Дальше — только «Проверить обновления», «Собрать» и «Играть».
Setup saved. Press Check for updates. ||| Настройка сохранена. Нажмите «Проверить обновления».
Top 10 of The race, from ||| Топ-10 The race, с
Opens portwatch-vi.xyz in your browser to report a test. ||| Открывает portwatch-vi.xyz в браузере, чтобы сообщить о тесте.
Closest effort to playable ||| Ближе всего к играбельному
Frame rate ||| Частота кадров
Graphical fidelity ||| Качество графики
Memory use ||| Использование памяти
View test report ||| Открыть отчёт о тесте
Open this build's test report on portwatch-vi.xyz ||| Открыть отчёт о тесте этой сборки на portwatch-vi.xyz
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Открыть репозиторий этого проекта
Where each runner and tool comes from. Click one to open its repository in your browser. ||| Откуда взят каждый раннер и инструмент. Нажмите, чтобы открыть его репозиторий в браузере.
Darner saves folder ||| Папка сохранений Darner
Victory-based runners saves folder ||| Папка сохранений раннеров на основе Victory
Darner mods folder ||| Папка модов Darner
Victory-based runners mods folder ||| Папка модов раннеров на основе Victory
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| Готовые сохранения из папки saves в github.com/isaac-btw/AmericasLauncher. «Установить выбранное сохранение» помещает его в Darner, в раннеры на основе Victory или в оба. Перед каждой установкой текущие сохранения копируются (хранятся 5 последних копий), и любую из них можно восстановить.
Install selected save ||| Установить выбранное сохранение
Restore previous saves ||| Восстановить прежние сохранения
Loading saves... ||| Загрузка сохранений...
No saves in the list yet. ||| В списке пока нет сохранений.
Could not load the saves list: {0} ||| Не удалось загрузить список сохранений: {0}
Choose a save in the list first. ||| Сначала выберите сохранение в списке.
VIctory Based Runners ||| Раннеры на основе VIctory
Install save ||| Установить сохранение
Choose at least one runner. ||| Выберите хотя бы один раннер.
Install "{0}" into: ||| Установить «{0}» в:
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Сначала запустите {0} один раз, чтобы создать папку сохранений (data\<TITLE_ID>\saves). Туда ничего не установлено.
Installing {0}... ||| Установка {0}...
Downloading ||| Загрузка
Installed {0} into {1}. ||| {0} установлено в {1}.
Previous saves restored: {0}. ||| Прежние сохранения восстановлены: {0}.
Restoring the previous saves failed: {0} ||| Не удалось восстановить прежние сохранения: {0}
Choose title ||| Выбрать title
More than one title folder was found. Choose which one the launcher uses. ||| Найдено несколько папок title. Выберите, какую использует лаунчер.
Choose a backup of your saves to bring back. ||| Выберите резервную копию сохранений для восстановления.
last changed ||| изменено
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| Для {0} найдено несколько папок title. Выберите ту, сохранения которой нужно использовать:
Use this title ||| Использовать этот title
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| Найдено папок title: {n0}. Используется {1}. Нажмите «Выбрать title», чтобы выбрать другую.
Your current saves are backed up first, so you can restore them later. ||| Сначала создаётся резервная копия текущих сохранений, чтобы их можно было восстановить позже.
Some old backups could not be removed: ||| Не удалось удалить некоторые старые копии:
Backed up your saves, then installed {0} into {1}. ||| Сохранения скопированы, затем {0} установлено в {1}.
Looking for backups... ||| Поиск резервных копий...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Резервных копий для восстановления пока нет. Копия создаётся при каждом нажатии «Установить».
original backup ||| исходная копия
{n0} files ||| файлов: {n0}
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Выберите копию для восстановления. Сначала создаётся копия текущих сохранений, так что это можно отменить.
Restore ||| Восстановить
Replace the current {0} saves with the backup from {1}? ||| Заменить текущие сохранения {0} копией от {1}?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Внешний вид, папка игры, настройки и параметры запуска раннеров, хранилище и очистка.
Appearance and tray ||| Внешний вид и трей
Theme mode ||| Режим темы
Accent palette ||| Палитра акцента
Custom accent ||| Свой акцент
Interface font ||| Шрифт интерфейса
Heading font ||| Шрифт заголовков
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Выберите «Свой» в палитре акцента, чтобы использовать свой hex-цвет. Шрифты берутся из установленных в Windows, запасной — Segoe UI.
Minimize to the system tray ||| Сворачивать в системный трей
Close to the system tray (use Exit to quit) ||| Закрывать в системный трей (для выхода — «Выход»)
Save appearance and tray settings ||| Сохранить настройки внешнего вида и трея
Update automatically ||| Обновлять автоматически
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Что рекомендует проект каждого раннера (выберите GPU на странице «Раннеры»), и ваши собственные аргументы и переменные. Ваши важнее рекомендуемых.
Use the recommended settings ||| Использовать рекомендуемые настройки
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Установленные раннеры, кэш конвейеров / шейдеров и свои папки. Cool Start удаляет раннеры и кэши; сохранения, моды и настройки остаются.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| Удаляет скачанные раннеры, кэши шейдеров и собственные файлы SimpLoaderVI. Ваши сохранения, моды и настройки остаются. Перед удалением вы увидите точный список папок.
Pipeline / shared cache for Darner ||| Кэш конвейеров / общий кэш для Darner
Review before build ||| Проверять перед сборкой
Enter a color in #RRGGBB format. ||| Введите цвет в формате #RRGGBB.
Appearance and tray settings saved. ||| Настройки внешнего вида и трея сохранены.
Could not save settings: {0} ||| Не удалось сохранить настройки: {0}
Not saved. {0} ||| Не сохранено. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Очищено. Кнопки этого Custom Runner отключены, пока не задан адрес GitHub.
That folder cannot be used: {0} ||| Эту папку нельзя использовать: {0}
Choose a folder ||| Выберите папку
Changing the runners folder ||| Смена папки раннеров
Changing the cache folder ||| Смена папки кэша
The cache will be kept in its own folder inside the one you chose: ||| Кэш будет храниться в отдельной папке внутри выбранной:
Clearing the cache only ever removes that folder. ||| Очистка кэша удаляет только эту папку.
Cache folder ||| Папка кэша
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| Сбрасывать нечего: папки раннеров, кэша или SimpLoaderVI не найдены.
Cool Start permanently deletes these folders: ||| Cool Start безвозвратно удалит эти папки:
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Сохранения и моды останутся. Настройки и локальные загрузчики будут сохранены заново.
Start fresh? ||| Начать с чистого листа?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start завершён. Раннеры, кэши и локальные файлы SimpLoaderVI сброшены. Сохранения и моды остались.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start завершён, но эти папки не тронуты, так как удалять их небезопасно:
No runners are installed yet. Install one on the Runners page first. ||| Раннеры ещё не установлены. Сначала установите один на странице «Раннеры».
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI не будет удалять {0}: {1}
Not deleted ||| Не удалено
Permanently delete {0}? ||| Безвозвратно удалить {0}?
Failed to delete Darner cache: {0} ||| Не удалось удалить кэш Darner: {0}
This runner's URL cannot be opened. ||| Адрес этого раннера нельзя открыть.
The download was cancelled. ||| Загрузка отменена.
Busy ||| Занято
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0}: недоступно, пока идёт другая загрузка, установка или операция с сохранениями. Дождитесь завершения.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0}: недоступно, пока работает игра, загрузчик, установка, загрузка или операция с сохранениями. Сначала остановите или дождитесь завершения.
Installing a save ||| Установка сохранения
Restoring previous saves ||| Восстановление прежних сохранений
Installing FoxHound ||| Установка FoxHound
Starting Darner ||| Запуск Darner
Updating the source ||| Обновление исходного кода
Installing or building ||| Установка или сборка
Starting the game ||| Запуск игры
A download, install or save operation is still running. Wait for it to finish, then exit. ||| Ещё идёт загрузка, установка или операция с сохранениями. Дождитесь завершения, затем выйдите.
A game or loader is still running. Exit the launcher anyway? ||| Игра или загрузчик ещё работает. Всё равно выйти из лаунчера?
Show / Hide ||| Показать / Скрыть
No URL is set. ||| Адрес не задан.
The URL cannot start with '-'. ||| Адрес не может начинаться с «-».
The URL contains spaces, quotes or other characters a repository address does not have. ||| Адрес содержит пробелы, кавычки или другие символы, которых нет в адресе репозитория.
Use an https:// address, for example https://github.com/owner/repository. ||| Используйте адрес https://, например https://github.com/owner/repository.
Remove the user name or password from the URL. ||| Уберите из адреса имя пользователя или пароль.
Remove the ?query or #part from the URL. ||| Уберите из адреса часть ?запрос или #фрагмент.
The URL needs a web host name, such as github.com. ||| В адресе нужно имя веб-узла, например github.com.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| В адресе нужны владелец и репозиторий, например https://github.com/owner/repository.
Background ||| Фон
A picture behind the pages. It is dimmed so text stays readable. ||| Картинка за страницами. Она затемнена, чтобы текст оставался читаемым.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Проверить вручную добавленный exe
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Выберите darner.exe, который вы положили сами. Его выпуск определяется по SHA-256, иначе версия будет неизвестна.
Delete everything about darner ||| Удалить всё, что связано с darner
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| Удаляет darner.exe и папку Darner (настройки, кэш, файлы NVIDIA, моды и сохранения Darner).
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| Снижает задержку ввода на картах NVIDIA. Boost также удерживает высокие частоты карты.
On + Boost ||| Вкл. + Boost
SERIES X INPUT (sets the DLSS mode) ||| ВХОД SERIES X (задаёт режим DLSS)
Off (no DLSS) ||| Выкл. (без DLSS)
SERIES X OUTPUT ||| ВЫХОД SERIES X
SERIES S INPUT (sets the DLSS mode) ||| ВХОД SERIES S (задаёт режим DLSS)
Off (no DLSS): 1280x720 ||| Выкл. (без DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (не поддерживается на Series S)
Quality: 1280x720 ||| Качество: 1280x720
Balanced: 1113x626 ||| Баланс: 1113x626
Performance: 960x540 ||| Производительность: 960x540
Ultra Performance: 640x360 ||| Ультрапроизводительность: 640x360
SERIES S OUTPUT ||| ВЫХОД SERIES S
1920x1080 (the game's) ||| 1920x1080 (как в игре)
2560x1440 (experimental) ||| 2560x1440 (экспериментально)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (экспериментально, картам с 8 ГБ может не хватить памяти)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Нужен включённый DLSS или FSR 4 как тип генерации кадров.
UPSCALE ||| МАСШТАБИРОВАНИЕ
Input: ||| Вход:
Output: ||| Выход:
Without DLSS the game draws at 1080p and shows 1440p. ||| Без DLSS игра рисует в 1080p и показывает 1440p.
Without DLSS the game draws at the output size. ||| Без DLSS игра рисует в выходном размере.
DLAA draws at the output size. ||| DLAA рисует в выходном размере.
DLSS draws the input size and upscales it to the output. ||| DLSS рисует во входном размере и масштабирует до выходного.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| С включённым DLSS вариант 1080p даёт те же размеры, что и 1440p.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| Без DLSS или FSR 4 Series S рисует в 720p (собственное масштабирование игры) и показывает 1080p. Для выходов 1440p и 4K нужен DLSS.
DLSS draws this size and upscales it to 1080p. ||| DLSS рисует в этом размере и масштабирует до 1080p.
At 4K the Series S draws at 720p and shows 4K. ||| В 4K Series S рисует в 720p и показывает 4K.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| В 1440p Series S рисует в 720p (ультрапроизводительность: 480p) и показывает 1440p.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| Загрузки: каждая кнопка запускает команду Darner (darner get-dlss или darner get-fsr). Её вывод и вопросы появляются в журнале Darner, где на них отвечает поле ввода.
Get NVIDIA DLSS files ||| Получить файлы NVIDIA DLSS
Get AMD FSR files ||| Получить файлы AMD FSR
Open darner-settings.txt ||| Открыть darner-settings.txt
Auto Mod Installer ||| Автоустановщик модов
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, только для Darner. «Установить» и «Обновить» кладут vicex.dll и папку vicex в папку модов Darner; другие моды не затрагиваются.
Open project page ||| Открыть страницу проекта
Not installed for any runner. ||| Не установлен ни для одного раннера.
Installed for Darner: ||| Установлен для Darner:
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Внимание: за моды отвечают их авторы. Сами проверьте страницу проекта и убедитесь, что доверяете моду, прежде чем устанавливать или обновлять его. SimpLoaderVI не проверяет их безопасность, а их выпуски не публикуют контрольных сумм.
Clear all mods ||| Удалить все моды
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Удаляет всё содержимое папки модов Darner. Сама папка остаётся.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Удаляет всё содержимое папки модов раннеров на основе Victory. Сама папка остаётся.
The mods folder is already empty. ||| Папка модов уже пуста.
Some files could not be deleted: ||| Не удалось удалить некоторые файлы:
Install darner.exe first (Install last or Install old). ||| Сначала установите darner.exe («Установить последнюю» или «Установить старую»).
Wait until darner has finished. ||| Дождитесь завершения darner.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt ещё не существует. Запустите Darner один раз: игра создаст его.
Could not open the file: ||| Не удалось открыть файл:
Choose the darner.exe you added yourself ||| Выберите darner.exe, который вы добавили сами
The file must be darner.exe. ||| Файл должен называться darner.exe.
Checking darner.exe against all releases... ||| Проверка darner.exe по всем выпускам...
Could not check the release page: ||| Не удалось проверить страницу выпусков:
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe задан. Внимание: в этой папке нет game_scarlett_master.exe; darner должен лежать в папке игры.
Stop the game before deleting darner. ||| Остановите игру перед удалением darner.
There is nothing to delete yet. Install the runner first. ||| Пока нечего удалять. Сначала установите раннер.
Could not delete everything about darner: ||| Не удалось удалить всё, что связано с darner:
Working... ||| Выполняется...
Update available: ||| Доступно обновление:
Latest version: ||| Последняя версия:
Could not read the ViceX-Darner release page: ||| Не удалось прочитать страницу выпусков ViceX-Darner:
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| Удалить ViceX-Darner (vicex.dll и папку vicex) из папки модов Darner? Другие моды не затрагиваются.
Could not delete ViceX-Darner: ||| Не удалось удалить ViceX-Darner:
Downloading ViceX-Darner... ||| Загрузка ViceX-Darner...
Could not install ViceX-Darner: ||| Не удалось установить ViceX-Darner:
FPS and stats position ||| Положение FPS и статистики
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| В каком углу находятся строка FPS и панель статистики. Выберите тот, где они не закрывают данные игры, например здоровье (слева вверху) или деньги и патроны (справа вверху).
Top left ||| Слева вверху
Top right ||| Справа вверху
Bottom left ||| Слева внизу
Bottom right ||| Справа внизу
Stats panel transparency ||| Прозрачность панели статистики
How see-through the stats panel is. ||| Насколько прозрачна панель статистики.
HDR (turn on Windows HDR first) ||| HDR (сначала включите HDR в Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Вкл.: игра выводит HDR под яркость вашего экрана. Выкл.: SDR, как раньше.
Map key speed ||| Скорость клавиш на карте
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Насколько клавиши отклоняют стик на карте и в меню, чтобы WASD двигал выбор медленнее. 1 — полная скорость, как в игре. Клавиши ходьбы не меняются.
0.5 (default) ||| 0.5 (по умолчанию)
1 (full) ||| 1 (полная)
Skip intro videos ||| Пропускать вступительные видео
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Вкл.: пропускает логотипы и вступительные видео при запуске. Видео во время игры по-прежнему воспроизводятся.
Sharpen amount ||| Сила резкости
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Повышает резкость картинки DLSS до отрисовки интерфейса. Чем выше, тем резче. Только с включённым DLSS.
Sharpener ||| Фильтр резкости
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS следует за краями. CAS повышает резкость и мелких текстур. CAS работает только с 8-битным цветом; иначе NIS.
Texture LOD bias ||| Смещение LOD текстур
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Смещение уровня детализации текстур, добавляемое к сэмплерам игры. OFF — как в самой игре.
Card reads game memory ||| Карта читает память игры
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Вкл.: карта читает части памяти игры на месте, а не копию. Меньше памяти ПК. Может быть медленнее или не работать с некоторыми картами. Выкл.: копии, как раньше.
Off (copies) ||| Выкл. (копии)
Part ||| Частично
Part and buffers ||| Частично и буферы
version unknown ||| версия неизвестна
Upscaling and frame generation ||| Масштабирование и генерация кадров
Console and resolution ||| Консоль и разрешение
Display and controls ||| Экран и управление
TEXTURE QUALITY ||| КАЧЕСТВО ТЕКСТУР
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Ниже — меньше видеопамяти. Нужен перезапуск. Экраны загрузки и картинки меню остаются в полном разрешении при любом значении.
2. Settings ||| 2. Настройки
Advanced ||| Дополнительно
Recommended runners for now ||| Рекомендуемые раннеры на сейчас
Files ||| Файлы
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| Работает рядом с игрой. «Установить» скачивает victory.exe в папку с exe игры; «Запустить ReVIctory» запускает его с этой игрой. Его вывод — на вкладке ReVIctory панели «Активность».
1. Get ReVIctory ||| 1. Получить ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| «Установить последнюю» скачивает самый новый victory.exe. «Другие версии» позволяет выбрать любой релиз.
Downloads the newest victory.exe into the game exe's folder. ||| Скачивает самый новый victory.exe в папку с exe игры.
Pick any ReVIctory release. ||| Выберите любой релиз ReVIctory.
Show log ||| Показать журнал
Launch ReVIctory ||| Запустить ReVIctory
Starts victory.exe with the game exe chosen at install. ||| Запускает victory.exe с exe игры, выбранным при установке.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Только для Darner. «Установить» и «Обновить» кладут vicex.dll и папку vicex в папку модов Darner; другие моды не затрагиваются.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Для Darner и раннеров на базе Victory. «Установить» и «Обновить» кладут worldsmith.dll в выбранные папки модов; другие моды не затрагиваются.
Asks which runners to install it for. Run it again to add another runner or update. ||| Спрашивает, для каких раннеров установить. Запустите снова, чтобы добавить другой раннер или обновить.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Внимание: это относится ко всем модам здесь и к модам, которые вы добавляете сами. За моды отвечают их авторы. Сами проверьте страницу каждого проекта и убедитесь, что доверяете моду, прежде чем устанавливать или обновлять его. SimpLoaderVI не проверяет безопасность модов.
Add mods... ||| Добавить моды...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Копирует выбранные файлы модов (.dll и т. п.) в папку модов Darner.
Add folder... ||| Добавить папку...
Copies a mod's folder into Darner's mods folder. ||| Копирует папку мода в папку модов Darner.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| Или перетащите файлы и папки модов на эту карточку. Они копируются; оригиналы остаются на месте.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Копирует выбранные файлы модов (.dll и т. п.) в папку модов раннеров на базе Victory.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Копирует папку мода в папку модов раннеров на базе Victory.
this mods folder cannot be used: ||| эту папку модов нельзя использовать:
invalid path. ||| недопустимый путь.
not found. ||| не найдено.
links and shortcuts to folders are not copied. ||| ссылки и ярлыки на папки не копируются.
it is already in the mods folder (or contains it). ||| он уже в папке модов (или содержит её).
it is larger than 4 GB. ||| он больше 4 ГБ.
the folder has more than 20,000 files. ||| в папке больше 20 000 файлов.
the folder is larger than 4 GB. ||| папка больше 4 ГБ.
Choose mod files to add ||| Выберите файлы модов для добавления
All files ||| Все файлы
Choose mod folders to add ||| Выберите папки модов для добавления
Mods cannot be added to this folder: ||| В эту папку нельзя добавить моды:
These are already in the mods folder: ||| Они уже есть в папке модов:
Replace them? No keeps the old ones and adds the rest. ||| Заменить их? «Нет» оставит старые и добавит остальное.
Added to {0}: ||| Добавлено в {0}:
Kept as they were: ||| Оставлены как были:
Not added: ||| Не добавлено:
Running... ||| Работает...
Installed: ||| Установлено:
release ||| релиз
Could not load the ReVIctory releases: ||| Не удалось загрузить релизы ReVIctory:
No releases with a victory.exe were found. ||| Релизы с victory.exe не найдены.
Choose a ReVIctory release to download: ||| Выберите релиз ReVIctory для загрузки:
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe нужно скачать в папку, где лежат файлы игры и её exe (папка с game_scarlett_master.exe).
Next, choose the game's exe. ||| Далее выберите exe игры.
Choose the game exe (game_scarlett_master.exe) ||| Выберите exe игры (game_scarlett_master.exe)
Downloading victory.exe... ||| Загрузка victory.exe...
The newest release has no victory.exe. ||| В самом новом релизе нет victory.exe.
Latest release: ||| Последний релиз:
Click Install to download it. ||| Нажмите «Установить», чтобы скачать его.
Click Install to update. ||| Нажмите «Установить», чтобы обновить.
The game exe chosen at install was not found. Click Install and choose it again. ||| Exe игры, выбранный при установке, не найден. Нажмите «Установить» и выберите его снова.
victory.exe exited with code {0}. ||| victory.exe завершился с кодом {0}.
Stopped. ||| Остановлено.
Installed for: ||| Установлено для:
the newest release has no worldsmith.dll. ||| в самом новом релизе нет worldsmith.dll.
Could not read the World Smith Trainer VI release page: ||| Не удалось прочитать страницу релизов World Smith Trainer VI:
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Удалить worldsmith.dll из: {0}? Другие моды не затрагиваются.
Could not delete everything: ||| Не удалось удалить всё:
Victory-based runners ||| Раннеры на базе Victory
Install worldsmith.dll into: ||| Установить worldsmith.dll в:
Downloading worldsmith.dll... ||| Загрузка worldsmith.dll...
Could not install World Smith Trainer VI: ||| Не удалось установить World Smith Trainer VI:
Appearance ||| Оформление
Save appearance ||| Сохранить оформление
Appearance saved. ||| Оформление сохранено.
Startup, window and tray ||| Запуск, окно и трей
Startup ||| Запуск
Start SimpLoaderVI with Windows ||| Запускать SimpLoaderVI вместе с Windows
Starts when you sign in to Windows (this Windows account only). ||| Запускается при входе в Windows (только для этой учётной записи Windows).
Start minimized to the tray ||| Запускать свёрнутым в трей
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Когда Windows запускает SimpLoaderVI, он открывается только значком в трее. Нажмите на значок, чтобы открыть его.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows запускает SimpLoaderVI из другой папки. Выключите и снова включите переключатель, чтобы использовать эту копию.
Window and tray ||| Окно и трей
Minimize to the tray ||| Сворачивать в трей
Minimizing hides the window; click the tray icon to open it again. ||| Сворачивание скрывает окно; нажмите на значок в трее, чтобы открыть его снова.
Close to the tray (use Exit to quit) ||| Закрывать в трей (для выхода — «Выход»)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| Кнопка закрытия скрывает окно. Чтобы выйти, щёлкните правой кнопкой по значку в трее и выберите «Выход».
Show SimpLoaderVI on the taskbar ||| Показывать SimpLoaderVI на панели задач
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Если выключено, виден только значок в трее, а сворачивание всегда уводит в трей.
Ask before exiting ||| Спрашивать перед выходом
SimpLoaderVI always asks when a game, loader or download is still running. ||| SimpLoaderVI всегда спрашивает, если игра, загрузчик или загрузка ещё работают.
Remember window size and position ||| Запоминать размер и положение окна
Opens where you left it, on a screen that is still connected. ||| Открывается там, где вы его оставили, на всё ещё подключённом экране.
Show tray notifications ||| Показывать уведомления в трее
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Напоминание при первом скрытии окна в трей и уведомление, если найдено обновление, пока окно скрыто.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Одновременно работает только один SimpLoaderVI: повторный запуск выводит уже открытый на передний план. Один щелчок по значку в трее открывает или скрывает его.
Exit SimpLoaderVI? ||| Выйти из SimpLoaderVI?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI всё ещё работает в трее. Нажмите на его значок, чтобы открыть, или щёлкните правой кнопкой для выхода.
Could not change starting with Windows: ||| Не удалось изменить запуск вместе с Windows:
Saved. ||| Сохранено.
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI запускается вместе с Windows, в трее.
SimpLoaderVI starts with Windows. ||| SimpLoaderVI запускается вместе с Windows.
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI не запускается вместе с Windows.
SimpLoaderVI {0} is available. Open Settings to update. ||| Доступен SimpLoaderVI {0}. Откройте настройки, чтобы обновить.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| Работает рядом с игрой. «Установить» скачивает victory.exe в папку игры из настроек. ReVIctory Launcher запускает его сам по себе; Launch With Arguments — вместе с exe игры. Его вывод — на вкладке ReVIctory панели «Активность».
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Выберите victory.exe, который вы положили сами. Его релиз ищется по SHA-256; иначе версия будет неизвестна.
Delete victory.exe in folder ||| Удалить victory.exe из папки
Deletes the victory.exe in the game folder. ||| Удаляет victory.exe из папки игры.
Delete everything about ReVIctory ||| Удалить всё, что связано с ReVIctory
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| Удаляет victory.exe и папку revictory в %LOCALAPPDATA% (настройки, кэш и сохранения).
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| Запускает victory.exe run <Game Exe> --execute с exe игры из настроек.
Starts victory.exe on its own, with no arguments. ||| Запускает только victory.exe, без аргументов.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Сначала укажите папку игры в настройках. victory.exe скачивается в неё.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Для Launch With Arguments нужен exe игры. Укажите его в настройках (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| Дождитесь завершения victory.exe.
Choose the victory.exe you added yourself ||| Выберите victory.exe, который вы добавили сами
The file must be victory.exe. ||| Файл должен быть victory.exe.
Checking victory.exe against all releases... ||| Проверка victory.exe по всем релизам...
Stop the game before deleting victory.exe. ||| Остановите игру перед удалением victory.exe.
There is no victory.exe to delete yet. Install it first. ||| Пока нет victory.exe для удаления. Сначала установите его.
Delete victory.exe from {0}? ||| Удалить victory.exe из {0}?
Your game files stay. Install it again from the Install menu. ||| Файлы игры останутся. Установите его снова из меню «Установить».
Could not delete victory.exe: ||| Не удалось удалить victory.exe:
Stop the game before deleting ReVIctory. ||| Остановите игру перед удалением ReVIctory.
There is nothing to delete yet. Install it first. ||| Пока нечего удалять. Сначала установите.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| Папку ReVIctory {0} нельзя удалить отсюда: {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| Это навсегда удалит victory.exe и всю папку {0}, включая настройки, кэш и сохранения. Отменить нельзя. Продолжить?
Could not delete everything about ReVIctory: ||| Не удалось удалить всё, что связано с ReVIctory:
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| Настройки собственного окна ReVIctory; сохраняются в launcher.txt и overlay.txt в %LOCALAPPDATA%\revictory (меняются только они, остальное в файлах не трогается). ReVIctory Launcher применяет их при следующем запуске; Launch With Arguments — нет.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Чтобы изменить эти настройки, установите ReVIctory и запустите его один раз через ReVIctory Launcher. Тогда будет создан файл настроек.
Open launcher.txt ||| Открыть launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| Сохранение, которое загружает этот раннер: ваши собственные сохранения или установленные через Auto Save. «Загрузить сохранение» помещает его в папку сохранений; ваши сохранения остаются, а текущие сначала копируются.
Load save ||| Загрузить сохранение
ReVIctory saves folder ||| Папка сохранений ReVIctory
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Находится автоматически: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves или save-profiles\<NAME> для профиля сохранений, с которым запускается ReVIctory. Если тайтлов несколько, можно выбрать нужный.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| Профиль сохранений, с которым запускается ReVIctory: Default (ваши собственные сохранения), профиль, созданный в ReVIctory, или сохранение из Auto Save (оно становится профилем). Ничего не перезаписывается.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| Готовые сохранения из папки saves в github.com/isaac-btw/AmericasLauncher. «Установить выбранное» помещает его в Darner, раннеры на базе Victory или ReVIctory (как отдельный профиль сохранений). Текущие сохранения копируются перед каждой установкой (хранятся 5 последних), так что можно выбрать одно для восстановления. Установленные сохранения хранятся, поэтому каждая карточка сохранений может снова загрузить одно как сохранение по умолчанию.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Для Darner, раннеров на базе Victory и ReVIctory. «Установить» и «Обновить» кладут worldsmith.dll в выбранные папки модов; другие моды не затрагиваются.
ReVIctory mods folder ||| Папка модов ReVIctory
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. Лаунчер создаёт её, если её нет. Папку здесь изменить нельзя.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Копирует выбранные файлы модов (.dll и подобные) в папку модов ReVIctory.
Copies a mod's folder into ReVIctory's mods folder. ||| Копирует папку мода в папку модов ReVIctory.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| Удаляет всё содержимое папки модов ReVIctory. Сама папка остаётся.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| Становится отдельным профилем сохранений в ReVIctory и используется при следующем запуске. Сохранения ReVIctory остаются как есть.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| В ReVIctory уже есть профиль сохранений {0}. Заменить его этим сохранением? Сначала он будет скопирован. «Нет» — использовать как есть.
Settings saved to ||| Настройки сохранены в
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt ещё не существует. Запустите ReVIctory один раз через ReVIctory Launcher: он создаст файл.
installed save ||| установленное сохранение
Start {0} once first, so its saves folder is created. ||| Сначала запустите {0} один раз, чтобы создалась папка сохранений.
Loading the save failed: ||| Не удалось загрузить сохранение:
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| Копия ваших собственных сохранений не сохранялась, поэтому возвращать нечего. «Восстановить прежние сохранения» показывает все копии.
Bring your own saves back into {0}? ||| Вернуть ваши собственные сохранения в {0}?
The saves there now are backed up first, so you can restore them later. ||| Текущие сохранения сначала копируются, так что их можно будет восстановить.
This save is no longer kept. Install it again from the Auto Save list. ||| Это сохранение больше не хранится. Установите его снова из списка Auto Save.
Load "{0}" into {1}? ||| Загрузить «{0}» в {1}?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| Ваши собственные сохранения сохраняются, и их можно вернуть здесь. Текущие сохранения сначала копируются.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| В следующий раз ReVIctory запустится с профилем сохранений {0}. Если его окно открыто, сначала закройте его.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Папки сохранений пока нет. Запустите ReVIctory один раз; папка создастся автоматически.
{0} already loads this save. ||| {0} уже загружает это сохранение.
Default (your own saves) ||| Default (ваши собственные сохранения)
Your own saves ||| Ваши собственные сохранения
{0} now loads {1}. ||| {0} теперь загружает {1}.
{0} loads your own saves again. ||| {0} снова загружает ваши собственные сохранения.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Сохранено. ReVIctory запущен: закройте его и запустите снова через ReVIctory Launcher.
Saved. ReVIctory Launcher uses them at its next start. ||| Сохранено. ReVIctory Launcher применит их при следующем запуске.
Default save ||| Сохранение по умолчанию
Loading a save ||| Загрузка сохранения
Output resolution ||| Выходное разрешение
The size of the picture the game makes. Native uses your main monitor's size. ||| Размер картинки, которую выдаёт игра. «Родное» берёт размер основного монитора.
Frame cap ||| Ограничение кадров
The highest frame rate the game runs at. ||| Максимальная частота кадров игры.
Series S mode ||| Режим Series S
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Запускает игру как Xbox Series S: не выше 1920×1080 и облегчённые настройки. Для видеокарт с 8 ГБ памяти или меньше.
Ultrawide (Hor+) ||| Сверхширокий (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| На широком экране показывает больше по бокам, а не растягивает картинку.
Runs the game in a window without borders that fills the screen. ||| Запускает игру в окне без рамки на весь экран.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Строит трассировку лучей, которую использует игра. Медленнее и требует больше видеопамяти.
PC quality ||| Качество для ПК
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Тени, туман, вода и детализация легче, чем на консоли, ради большей частоты кадров.
Upscaler ||| Апскейлер
AMD FSR upscaling. Off keeps the game's own upscaler. ||| Апскейлинг AMD FSR. «Выкл.» оставляет апскейлер самой игры.
FSR version ||| Версия FSR
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4 выглядит лучше на картах, которые его поддерживают. FSR 3.1 работает на большем числе карт.
FSR frame generation ||| Генерация кадров FSR
Adds generated frames between the game's own for a smoother picture. ||| Добавляет сгенерированные кадры между кадрами игры для более плавной картинки.
Use FSR 3.1 frame generation ||| Использовать генерацию кадров FSR 3.1
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| Генерация кадров FSR 3.1, даже где доступна FSR 4.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| Апскейлинг NVIDIA DLSS вместо FSR. Только для карт NVIDIA.
DLSS frame generation ||| Генерация кадров DLSS
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| Генерация кадров NVIDIA DLSS. «Выкл.» использует генерацию AMD FSR. Только для карт NVIDIA.
NVIDIA compatibility mode ||| Режим совместимости NVIDIA
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| Настройки, нужные картам NVIDIA. ReVIctory включает это сам, если находит карту NVIDIA.
Worker threads ||| Рабочие потоки
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| На сколько потоков ЦП делится работа игры. «Авто» подстраивается под ваш процессор.
In-place memory ||| Память на месте
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Держит память игры на месте, а не копирует её. «Окна + буферы» быстрее, но на некоторых картах может падать.
GPU (exact name) ||| GPU (точное название)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Какая видеокарта запускает игру на ПК с несколькими. Пусто — выбирает Windows.
Fast path ||| Быстрый путь
ReVIctory's faster ways of sending work to the card. ||| Более быстрые способы ReVIctory отправлять работу на видеокарту.
Faster streaming ||| Ускоренная подгрузка
Loads the world's textures sooner. ||| Загружает текстуры мира раньше.
Soft pages ||| Мягкие страницы
Lets the game's memory grow as it needs it. ||| Позволяет памяти игры расти по мере надобности.
GPU optimizations ||| Оптимизации GPU
Faster shaders and fewer waits on the card. ||| Более быстрые шейдеры и меньше ожиданий на видеокарте.
Other ||| Прочее
Button prompts ||| Подсказки кнопок
Which buttons the game shows in its hints. ||| Какие кнопки игра показывает в подсказках.
Extra settings ||| Дополнительные настройки
NAME=value settings with ; between them. They go over all the others. For testing. ||| Настройки ИМЯ=значение через ;. Перекрывают все остальные. Для тестов.
Skip intro movie ||| Пропускать вступительный ролик
Skips the game's startup movie. Cutscenes still play. ||| Пропускает стартовый ролик игры. Катсцены по-прежнему воспроизводятся.
Prepare before each start ||| Подготовка перед каждым запуском
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Переводит шейдеры и прогревает конвейеры игры перед каждым запуском. Дольше запуск, меньше подтормаживаний.
Write a log ||| Вести журнал
Writes the play log in the logs folder. ||| Записывает журнал игры в папку logs.
3840×2160 (4K, default) ||| 3840×2160 (4K, по умолчанию)
Native (monitor) ||| Родное (монитор)
Uncapped ||| Без ограничения
Game's own upscaler ||| Апскейлер игры
Quality (1440p to 4K) ||| Качество (1440p в 4K)
Balanced (1270p to 4K) ||| Баланс (1270p в 4K)
Performance (1080p to 4K) ||| Производительность (1080p в 4K)
Ultra Performance (720p to 4K) ||| Ультрапроизводительность (720p в 4K)
Native (100% native AA) ||| Родное (100% родное AA)
Windows + buffers ||| Окна + буферы
Xbox (default) ||| Xbox (по умолчанию)
Off (FSR) ||| Выкл. (FSR)
Series S mode outputs 1920×1080 at most. ||| Режим Series S выдаёт не больше 1920×1080.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, по умолчанию)
{0} (1920×1080 on Series S) ||| {0} (1920×1080 в Series S)
Native ||| Родное
Autosave ||| Автосохранение
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| Сохранения скопированы, затем сохранение, изменённое в Save Garage, загружено в {0}.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Выберите сохранение для изменения. Поддержка сохранений с ПК в Save Garage экспериментальная: храните копию, которую SimpLoaderVI делает при загрузке изменённого сохранения.
Could not install Save Garage: ||| Не удалось установить Save Garage:
Could not open the saves in Save Garage: ||| Не удалось открыть сохранения в Save Garage:
Could not remove Save Garage: ||| Не удалось удалить Save Garage:
Could not start Save Garage: ||| Не удалось запустить Save Garage:
Downloading Save Garage... ||| Загрузка Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Загружает последнюю версию Save Garage для Windows и проверяет её подпись и контрольную сумму перед распаковкой.
Edit in Save Garage ||| Изменить в Save Garage
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Экспериментально. Передаёт эти сохранения в Save Garage, даёт выбрать одно и открывает его в редакторе в браузере. Ваши сохранения не меняются.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Экспериментально. Возвращает в этот раннер сохранение, изменённое и сохранённое в Save Garage. Сначала текущие сохранения копируются.
GitHub's checksum of the package differs from the signed one. ||| контрольная сумма пакета на GitHub отличается от подписанной.
Handing the saves to Save Garage... ||| Передача сохранений в Save Garage...
Installed: version {0}. ||| Установлено: версия {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Оно станет новым профилем сохранений ReVIctory, {0}, который используется при следующем запуске. Исходный профиль останется как есть.
Load edited save ||| Загрузить изменённое сохранение
Load the save edited in Save Garage ({0}) into {1}? ||| Загрузить сохранение, изменённое в Save Garage ({0}), в {1}?
Loading the edited save failed: ||| Не удалось загрузить изменённое сохранение:
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| Сейчас в Save Garage не открыто сохранение, переданное отсюда. Снова нажмите «Изменить в Save Garage».
Not installed. ||| Не установлено.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Учитываются только изменения, сохранённые в Save Garage. Экспериментально: Save Garage ещё не проверялся с сохранениями с ПК.
Open Save Garage ||| Открыть Save Garage
Open in Save Garage ||| Открыть в Save Garage
Open in it: {0} ({1}). ||| Открыто в нём: {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Сначала нажмите «Изменить в Save Garage» на карточке {0}, измените там сохранение и нажмите «Сохранить» в Save Garage. Затем вернитесь сюда.
Project page ||| Страница проекта
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| Удалить Save Garage из SimpLoaderVI? Удаляется только папка программы:
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Его собственные сохранения, загрузки и копии в %LOCALAPPDATA%\SaveGarage остаются.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Удаляет папку программы Save Garage. Его собственные сохранения и копии в %LOCALAPPDATA%\SaveGarage остаются.
Running. ||| Запущен.
Save Garage (experimental) ||| Save Garage (экспериментально)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| Save Garage от NotHGM изменяет сюжетные сохранения GTA VI: деньги, патроны, оружие, гараж, список на 100% и многое другое. Это отдельная программа: «Установить» загружает её официальный пакет для Windows (около 30 МБ) и сначала проверяет его по подписанным контрольным суммам выпуска. Нажмите «Изменить в Save Garage» на карточке сохранений выше, чтобы открыть в нём сохранения этого раннера. Поддержка сохранений с ПК экспериментальная и ещё не проверена, поэтому храните копии.
Save Garage did not make the edited save. ||| Save Garage не создал изменённое сохранение.
Save Garage did not start. ||| Save Garage не запустился.
Save Garage found no story save it can open in these saves. ||| Save Garage не нашёл в этих сохранениях сюжетного сохранения, которое может открыть.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage ещё не установлен. Сначала нажмите «Установить» на карточке Save Garage.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage запущен. Остановить его для обновления? Несохранённые там изменения пропадут.
Save Garage is up to date ({0}). ||| Save Garage обновлён ({0}).
Save Garage's folder is a link, so it is not started. ||| Папка Save Garage является ссылкой, поэтому он не запускается.
Starting Save Garage... ||| Запуск Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| Запускает Save Garage только на этом компьютере и открывает его в браузере.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Останавливает Save Garage, запущенный этим приложением. Он также останавливается при закрытии SimpLoaderVI.
The edited save is too large. ||| Изменённое сохранение слишком большое.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Текущие сохранения сначала копируются, и их можно вернуть через «Восстановить прежние сохранения».
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| Сохранения {0} изменились после открытия в Save Garage, вероятно, потому что игра сохранилась. Загрузка изменённого сохранения заменит и эти более новые сохранения (сначала они копируются). Загрузить всё равно?
{0} has no saves yet. Play until the game saves once, then try again. ||| У {0} ещё нет сохранений. Играйте, пока игра не сохранится, затем попробуйте снова.
Uninstall ||| Удалить
untitled ||| без названия
the newest release has no plain version number. ||| у последнего выпуска нет обычного номера версии.
the newest release has no signed Windows package. ||| у последнего выпуска нет подписанного пакета для Windows.
the signed list does not name the Windows package. ||| в подписанном списке нет пакета для Windows.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| В Save Garage открыто другое сохранение. Закрыть его и открыть это? Несохранённые там изменения пропадут.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage нужен файл ключей, чтобы открыть эти сохранения. На открывшейся странице Save Garage выберите Download the key file (или Load the file myself), затем снова нажмите «Изменить в Save Garage».
■  Stop Game ||| ■  Остановить игру
Open Release ||| Открыть релиз
Loader exited with code {0}. Programs it started separately may still be running. ||| Загрузчик завершился с кодом {0}. Программы, запущенные им отдельно, могут продолжать работать.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Новые версии публикуются как загрузки релизов.
{0} could not be loaded from this build, so headings use the interface font. ||| Не удалось загрузить {0} из этой сборки, поэтому заголовки используют шрифт интерфейса.
FSR 4 (experimental) ||| FSR 4 (экспериментально)
Save Garage could not finish: ||| Save Garage не удалось завершить:
Arguments cannot contain & | < > ^ or line breaks. ||| Аргументы не могут содержать & | < > ^ или переносы строк.
A quote (") is not closed. ||| Кавычка (") не закрыта.
Too long (the limit is 4,096 characters). ||| Слишком длинно (предел — 4096 символов).
Standalone program. Opens its repository on git.gtahub.st. ||| Отдельная программа. Открывает её репозиторий на git.gtahub.st.
Open site ↗ ||| Открыть сайт ↗
Screen effects ||| Эффекты экрана
Vignette ||| Виньетка
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Собственная виньетка изображения. «Выкл.» убирает её. «Вкл.» — как в игре. Нужен перезапуск.
Aim and speed vignette ||| Виньетка при прицеливании и скорости
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Более тёмная виньетка при прицеливании или быстром движении. «Выкл.» убирает её; замер экспозиции в эти моменты остаётся как есть. «Вкл.» — как в игре. Нужен перезапуск.
Dark screen edges ||| Тёмные края экрана
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Затемнение сверху, снизу и по бокам. «Выкл.» убирает его. «Вкл.» — как в игре. Нужен перезапуск.
Screen overlay ||| Наложение на экран
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Полноэкранная текстура поверх изображения. «Выкл.» убирает её. «Вкл.» — как в игре. Нужен перезапуск.
Lens flare ||| Блики объектива
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Блики объектива. «Выкл.» убирает их. Изменяет исполняемый файл 1.0.2.1; другие сборки не трогает. «Вкл.» — как в игре. Нужен перезапуск.
Depth of field ||| Глубина резкости
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Размытие того, что ближе или дальше фокуса. «Выкл.» убирает его. «Вкл.» — как в игре. Нужен перезапуск.
ASPECT RATIO (Series X 1440p picture) ||| СООТНОШЕНИЕ СТОРОН (картинка 1440p Series X)
Change folder ||| Сменить папку
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Выберите папку, где лежит darner.exe (папка с exe игры). Ничего не скачивается.
No darner.exe is in that folder yet. Click Install to download it there. ||| В этой папке пока нет darner.exe. Нажмите «Установить», чтобы скачать его туда.
A file did not unpack completely: ||| Файл распакован не полностью:
Installing {0} ||| Установка {0}
Updating {0} ||| Обновление {0}
kept ||| сохранена
That backup is kept: it is never removed automatically. ||| Эта копия сохранена: она никогда не удаляется автоматически.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Эта копия больше не сохраняется: она будет удалена, когда устареет, как и остальные.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| Обновление SimpLoaderVI с v{0} до v{1} не завершилось, поэтому часть файлов от одной версии, часть от другой. Вернуть v{0} сейчас и перезапустить?
The zip has a suspicious compression ratio: ||| У zip-архива подозрительная степень сжатия:
The zip has no vicex.dll. ||| В zip-архиве нет vicex.dll.
The zip has too many entries. ||| В zip-архиве слишком много записей.
The zip holds a link: ||| В zip-архиве есть ссылка:
The zip is too large once unpacked. ||| После распаковки zip-архив слишком большой.
Unsafe path in the zip: ||| Небезопасный путь в zip-архиве:
Restore failed: ||| Не удалось восстановить:
{0} finished. ||| {0}: готово.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0}: не завершено. Откройте SimpLoaderVI, чтобы узнать причину.
Copy support info ||| Копировать сведения для поддержки
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Копирует версии и список установленного для отчёта об ошибке. Имена, папки и сохранения не включаются.
Support info copied. Paste it into your bug report. ||| Сведения для поддержки скопированы. Вставьте их в отчёт об ошибке.
The clipboard is busy. Try again. ||| Буфер обмена занят. Попробуйте ещё раз.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Выберите копию для восстановления. Сначала создаётся копия текущих сохранений, так что это можно отменить. «Сохранить или перестать сохранять» отмечает копию, чтобы она никогда не удалялась автоматически.
Keep or stop keeping ||| Сохранить или перестать сохранять
The original backup is always kept. ||| Исходная копия сохраняется всегда.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {0} из выпуска {1} — не тот же файл, что был загружен раньше, поэтому он не установлен. Возможно, выпуск заменили: проверьте его страницу выпусков.
Saves folder ||| Папка сохранений
Copy saves ||| Копировать сохранения
COPY SAVES TO ANOTHER RUNNER ||| КОПИРОВАТЬ СОХРАНЕНИЯ В ДРУГОЙ РАННЕР
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| Чьи сохранения показывает эта карточка: Darner, раннеры на базе Victory (у них одна папка сохранений) или ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| Чьи моды показывает эта карточка: Darner, раннеры на базе Victory (у них одна папка модов) или ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| Раннер, который получит копию этих сохранений, чтобы перенести прогресс.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Копирует показанные выше сохранения в выбранный раннер. Сначала создаётся копия его собственных сохранений, так что их можно восстановить. Эти сохранения не меняются.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Копирует выбранные файлы модов (.dll и подобные) в папку модов этого раннера.
Copies a mod's folder into this runner's mods folder. ||| Копирует папку мода в папку модов этого раннера.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Удаляет все моды этого раннера, в том числе выключенные. Сама папка модов остаётся.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Снимите флажок, чтобы выключить мод: он переместится в папку mods.disabled рядом с папкой модов, и раннер не будет его загружать. Поставьте флажок, чтобы снова включить. Также можно перетащить файлы и папки модов на эту карточку, чтобы добавить их; оригиналы остаются на месте.
{0} has no saves to copy yet. ||| У {0} пока нет сохранений для копирования.
the {0} save profile of ReVIctory ||| профиль сохранений {0} в ReVIctory
Copy the saves of {0} into {1}? ||| Скопировать сохранения {0} в {1}?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| Сохранения {0} скопированы в {1}. Для прежних сохранений создана резервная копия.
Copying the saves failed: ||| Не удалось скопировать сохранения:
There is already a mod called {0} in {1}. Remove one of them first. ||| В {1} уже есть мод с именем {0}. Сначала удалите один из них.
On: the runner loads it. Untick to turn it off. ||| Вкл.: раннер загружает его. Снимите флажок, чтобы выключить.
Off: kept in mods.disabled. Tick to turn it on. ||| Выкл.: хранится в mods.disabled. Поставьте флажок, чтобы включить.
Mods: {0} on, {1} off. ||| Моды: {0} вкл., {1} выкл.
The first {0} are listed. ||| Показаны первые {0}.
The mod could not be moved: ||| Не удалось переместить мод:
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| Удалить навсегда все моды {0}, в том числе выключенные? Это нельзя отменить.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| Готовые сохранения из папки saves в github.com/isaac-btw/AmericasLauncher. «Установить выбранное» помещает его в Darner, раннеры на базе Victory или ReVIctory (как отдельный профиль сохранений). Текущие сохранения копируются перед каждой установкой (хранятся 5 последних), так что можно выбрать одно для восстановления. Установленные сохранения хранятся, поэтому карточка сохранений может снова загрузить одно как сохранение раннера по умолчанию.
Move your settings ||| Перенос настроек
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Экспорт сохраняет настройки, параметры запуска и загрузчики в один файл — для нового ПК или чтобы поделиться настройкой. Сохранений, модов и загрузок в нём нет. Импорт переносит их; папки, которых нет на этом ПК, остаются как есть.
Export settings... ||| Экспорт настроек...
Import settings... ||| Импорт настроек...
Export settings ||| Экспорт настроек
Import settings ||| Импорт настроек
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Сохраняет настройки, параметры запуска и загрузчики в файл .zip. В нём есть выбранные папки, где может быть ваше имя пользователя Windows: проверьте файл перед тем, как делиться им.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Переносит настройки, параметры запуска и загрузчики из экспортированного файла, затем перезапускает SimpLoaderVI.
SimpLoaderVI settings ||| Настройки SimpLoaderVI
Settings exported to {0}. ||| Настройки экспортированы в {0}.
The settings could not be exported: ||| Не удалось экспортировать настройки:
The settings could not be imported: ||| Не удалось импортировать настройки:
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| Перенести настройки, параметры запуска и загрузчики из этого файла? SimpLoaderVI перезапустится, чтобы их применить.
Loaders in the file: {0}. ||| Загрузчиков в файле: {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| {0} из них указывают на программу, которой нет на этом ПК; исправьте их на странице загрузчиков.
These folders are not on this PC, so the ones set here stay: ||| Этих папок нет на этом ПК, поэтому остаются заданные здесь:
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Настройки импортированы. Закройте и снова запустите SimpLoaderVI, чтобы применить их все.
Launch from the tray menu ||| Запуск из меню в трее
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Добавляет «Запустить» и имя раннера в меню правой кнопки значка в трее, чтобы запускать его, не открывая окно.
The tray menu launches nothing. ||| Меню в трее ничего не запускает.
Right-click the tray icon and choose Launch {0}. ||| Щёлкните правой кнопкой по значку в трее и выберите «Запустить {0}».
Launch {0} ||| Запустить {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} ещё не установлен: установите его здесь, и тогда меню в трее сможет его запускать.
Other runners ||| Другие раннеры
Other runners: Custom Runners and the runners built from source ||| Другие раннеры: свои раннеры и раннеры, собираемые из исходников
YOUR GAME ||| ВАША ИГРА
Restore previous build ||| Вернуть предыдущую сборку
Show more ||| Показать больше
Show less ||| Показать меньше
Shows the notes of the last five versions ||| Показывает заметки пяти последних версий
Shows only the newest version's notes ||| Показывает только заметки последней версии
Full release history on GitHub ||| Полная история выпусков на GitHub
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Раньше Nvidia - VIctory: теперь называется Darner, но работает так же. Лучше всего с Nvidia. «Установить» скачивает новейший darner.exe из выпусков Darner на git.gtahub.st; «Запустить игру» запускает его; его вывод — на вкладке Darner панели «Активность».
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Открывает панель «Активность» с выводом ReVIctory (Ctrl+J).
Use ||| Применить
Puts this preset's arguments and variables in the boxes below ||| Подставляет аргументы и переменные этого пресета в поля ниже
Save as preset… ||| Сохранить как пресет…
Saves the selected runner's arguments and variables under a name ||| Сохраняет аргументы и переменные выбранного раннера под именем
Deletes this preset ||| Удаляет этот пресет
Clean build files ||| Очистить файлы сборки
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Удаляет файлы, оставшиеся после сборки. Раннер продолжает работать; следующая сборка займёт больше времени.
Delete previous build ||| Удалить предыдущую сборку
Deletes the build kept for Restore previous build. ||| Удаляет сборку, сохранённую для «Вернуть предыдущую сборку».
Back up saves before updates ||| Резервная копия сохранений перед обновлениями
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Перед обновлением раннера его сохранения копируются в резервную копию, и копия проверяется. Если копирование не удалось, обновление останавливается.
Drag to resize ||| Перетащите, чтобы изменить размер
Report a problem ||| Сообщить о проблеме
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Открывает задачу на GitHub с этим журналом. Личные данные скрыты, и вы видите всё до отправки.
Open in its own window ||| Открыть в отдельном окне
Dock ||| Закрепить
Put the Activity panel back in the main window ||| Возвращает панель «Активность» в главное окно
Using the preset {0}. ||| Используется пресет {0}.
Save as preset ||| Сохранить как пресет
Preset name ||| Имя пресета
A preset name can be at most {0} characters. ||| Имя пресета может содержать не больше {0} символов.
Replace the preset {0}? ||| Заменить пресет {0}?
A runner can have at most {0} presets. Delete one first. ||| У раннера может быть не больше {0} пресетов. Сначала удалите один.
Saved the preset {0}. ||| Пресет {0} сохранён.
Delete the preset {0}? ||| Удалить пресет {0}?
Deleted the preset {0}. ||| Пресет {0} удалён.
Before the first install ||| Перед первой установкой
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} делают другие люди, а не SimpLoaderVI. Он скачивается отсюда:
Nobody here checks its code. Install it only if you trust where it comes from. ||| Здесь никто не проверяет его код. Устанавливайте, только если доверяете источнику.
Install {0}? ||| Установить {0}?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Резервная копия: сохранений пока нет.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Сохранения скопированы и проверены перед обновлением (игр: {0}). Восстановить их можно на странице «Сохранения».
The saves could not be backed up, so the update was stopped: ||| Не удалось сделать резервную копию сохранений, поэтому обновление остановлено:
The saves could not be backed up, so {0} was not updated. ||| Не удалось сделать резервную копию сохранений, поэтому {0} не обновлён.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Если это повторяется, нажмите «Сообщить о проблеме» вверху панели «Активность». Вы увидите всё до отправки.
Open GitHub issue ||| Открыть задачу на GitHub
Copy ||| Копировать
The browser could not be opened. Use Copy and paste the text into a new issue. ||| Не удалось открыть браузер. Нажмите «Копировать» и вставьте текст в новую задачу.
Copied ||| Скопировано
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Откроется новая задача на GitHub с текстом ниже. Папки, имена пользователя и компьютера, MAC-адреса и Steam ID скрыты. Ничего не отправляется, пока вы не нажмёте Submit на GitHub, и там можно сначала изменить текст.
Build files ||| Файлы сборки
No previous build ||| Предыдущей сборки нет
Previous build ||| Предыдущая сборка
Delete {0}'s build files? ||| Удалить файлы сборки {0}?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| Раннер продолжает работать. Следующее обновление или сборка займёт больше времени, потому что файлы создаются заново.
Could not delete {0}'s build files: {1} ||| Не удалось удалить файлы сборки {0}: {1}
Could not delete {0}'s previous build: {1} ||| Не удалось удалить предыдущую сборку {0}: {1}
{0}'s previous build ||| предыдущую сборку {0}
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Возвращает сборку, которая была до последнего обновления. Текущая сборка сохраняется, так что это можно отменить тем же способом.
Go back to {0}'s previous build? ||| Вернуть предыдущую сборку {0}?
The current build is kept in its place, so this can be undone the same way. ||| Текущая сборка сохраняется вместо неё, так что это можно отменить тем же способом.
Could not restore {0}'s previous build: {1} ||| Не удалось вернуть предыдущую сборку {0}: {1}
{0}: the previous build is back in use. ||| {0}: снова используется предыдущая сборка.
PRESETS ||| ПРЕСЕТЫ
""";
}
