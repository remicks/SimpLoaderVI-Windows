// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Spanish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string EsData = """
# ---- sidebar and window
- New Update available ||| - Actualización disponible
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Cerrar
Github Page ||| Página de GitHub
Home ||| Inicio
Launch ||| Lanzar
Save ||| Guardar
Mods ||| Mods
Port Status ||| Estado del port
Runners ||| Runners
Settings ||| Ajustes
Language ||| Idioma
A new launcher update is available ||| Hay una nueva actualización del launcher
Questions & Requests? ||| ¿Preguntas y sugerencias?
Click here ||| Haz clic aquí
# ---- launch page
Rename this runner ||| Renombrar este runner
Launch options for this runner ||| Opciones de lanzamiento de este runner
Runner Status ||| Estado del runner
Please select a runner ||| Selecciona un runner
Runner Settings ||| Ajustes del runner
GPU: Off ||| GPU: desact.
Console: N/A ||| Consola: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Elige tu tarjeta gráfica (AMD, Nvidia o desactivada). Si está desactivada, los ajustes recomendados se desactivan.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Haz clic para alternar entre Xbox Series X, Xbox Series S y NO para este runner.
↻  Update Source ||| ↻  Actualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Descarga o actualiza el código fuente del runner con git. No se compila ni se ejecuta nada.
Install / Update ||| Instalar / Actualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila el código ya descargado. El código no se actualiza.
▶  Launch Game ||| ▶  Iniciar juego
Emulator version: - ||| Versión del emulador: -
Emulator version: not installed ||| Versión del emulador: no instalado
Emulator version: unknown ||| Versión del emulador: desconocida
Emulator version: {0} ||| Versión del emulador: {0}
Source: {0} · not built yet ||| Código: {0} · aún sin compilar
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| La carpeta del juego y el exe del juego no están seleccionados. Selecciónalos en Ajustes.
Send ||| Enviar
Git is unavailable ||| Git no está disponible
Downloaded, not built ||| Descargado, sin compilar
Not installed ||| No instalado
Source newer than build ||| Código más reciente que la compilación
Up to date ||| Al día
New update available ||| Actualización disponible
Could not check for updates ||| No se pudo buscar actualizaciones
Best with Both ||| Mejor con ambas
Best with AMD ||| Mejor con AMD
Best with Nvidia ||| Mejor con Nvidia
Best with Unknown ||| Mejor con desconocida
Custom GitHub Repository ||| Repositorio de GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: el runner está instalado y al día.
Red: Runner repository was deleted or is no longer working. ||| Rojo: el repositorio del runner fue eliminado o ya no funciona.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarillo: hay código nuevo en el repositorio (Actualizar código) o está descargado pero sin compilar (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarillo: el runner está instalado, pero hay una actualización disponible.
Black: Runner is not built yet. ||| Negro: el runner aún no está compilado.
Black: Runner is not installed yet. ||| Negro: el runner aún no está instalado.
# ---- home
Welcome to Americas Launcher ||| Te damos la bienvenida a Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instala un runner, elige tus ajustes y lanza tu propia copia del juego. El launcher es gratuito y siempre lo será.
Quick Play ||| Juego rápido
Start setup ||| Iniciar configuración
Check Update ||| Buscar actualización
Build ||| Compilar
Play ||| Jugar
Update ||| Actualizar
Quick Play settings ||| Ajustes de juego rápido
Change Settings ||| Cambiar ajustes
New Setup ||| Nueva configuración
Delete Setup ||| Eliminar configuración
Planned / Future Updates ||| Actualizaciones planificadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Se añadirán más idiomas al launcher (ya están disponibles inglés, ruso, español, francés, turco, polaco, portugués y chino simplificado).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Se añadirá el runner Kelvaroq. Su desarrollador todavía lo está creando y se añadirá aquí cuando se publique.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Se admitirán las actualizaciones de los runners, y el launcher se mantendrá al día con ellas.
Release Notes ||| Notas de la versión
Buy me a coffee ||| Invítame a un café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Buscar actualización, Compilar y luego Jugar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configúralo una vez: elige un runner y sus ajustes. Después solo queda Buscar actualización, Compilar y Jugar.
Darner has nothing to build: Update downloads darner.exe. ||| Darner no tiene nada que compilar: Actualizar descarga darner.exe.
Setup saved. Press Check Update. ||| Configuración guardada. Pulsa Buscar actualización.
Checking... ||| Comprobando...
darner.exe is not downloaded yet. Press Update. ||| darner.exe aún no está descargado. Pulsa Actualizar.
A new release is available ({0}). Press Update. ||| Hay una versión nueva ({0}). Pulsa Actualizar.
A new release is available. Press Update. ||| Hay una versión nueva. Pulsa Actualizar.
Up to date. ||| Al día.
Not installed yet. Press Update to download it, then Build. ||| Aún no está instalado. Pulsa Actualizar para descargarlo y luego Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este Custom Runner aún no tiene URL de GitHub. Usa el engranaje > Cambiar ajustes.
Could not read the latest release. ||| No se pudo leer la última versión.
Could not check (offline or git missing). ||| No se pudo comprobar (sin conexión o falta git).
Could not check: {0} ||| No se pudo comprobar: {0}
Rename runner ||| Renombrar runner
Name for this Custom Runner: ||| Nombre de este Custom Runner:
OK ||| Aceptar
Cancel ||| Cancelar
Next ||| Siguiente
1. Choose the runner for Quick Play: ||| 1. Elige el runner para el juego rápido:
Darner: DLSS settings ||| Darner: ajustes de DLSS
{0}: Custom Runner settings ||| {0}: ajustes del Custom Runner
{0}: Recommended settings & Launch options ||| {0}: ajustes recomendados y opciones de lanzamiento
Save and finish setup ||| Guardar y terminar la configuración
Save and close ||| Guardar y cerrar
Enter the GitHub URL of this Custom Runner first. ||| Primero introduce la URL de GitHub de este Custom Runner.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| ¿Eliminar la configuración de juego rápido? Los runners instalados y sus ajustes se conservan.
Start a new setup? It replaces the current one. ||| ¿Iniciar una nueva configuración? Reemplazará la actual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antes se llamaba Nvidia - VIctory: ahora se llama Darner, pero funciona igual. Mejor con Nvidia. Instalar descarga el darner.exe más reciente de las versiones de Darner en git.gtahub.st; Jugar con Framegen lo inicia y muestra su registro abajo.
1. Get the runner ||| 1. Obtener el runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar la última
Downloads the newest darner.exe. ||| Descarga el darner.exe más reciente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| «Instalar la última» descarga el darner.exe más reciente. «Instalar una antigua» te deja elegir una versión anterior. Ambas preguntan dónde guardarlo.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Elige una versión anterior de darner.exe, por si la más reciente falla.
Install an older version ||| Instalar una versión antigua
Choose a release of darner.exe to download: ||| Elige una versión de darner.exe para descargar:
Loading releases... ||| Cargando versiones...
Could not load the releases: {0} ||| No se pudieron cargar las versiones: {0}
No releases with a darner.exe were found. ||| No se encontraron versiones con darner.exe.
{0}  (installed) ||| {0}  (instalada)
Install old ||| Instalar una antigua
Checks whether the runner has a newer release. ||| Comprueba si el runner tiene una versión más reciente.
2. Play ||| 2. Jugar
Play with Framegen ||| Jugar con Framegen
Starts the downloaded darner.exe. ||| Inicia el darner.exe descargado.
Stop ||| Detener
3. DLSS settings ||| 3. Ajustes de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Los mismos ajustes que el menú F1 del juego, guardados en darner-settings.txt (solo se cambian estos; el resto del archivo se queda igual). Se aplican en el próximo inicio.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para cambiar estos ajustes, instala el runner Darner y ejecuta el juego una vez. El archivo de ajustes se crea automáticamente al ejecutarlo.
FRAME GEN TYPE ||| TIPO DE GENERACIÓN DE FOTOGRAMAS
FRAME RATE CAP ||| LÍMITE DE FPS
CONSOLE ||| CONSOLA
SERIES X PICTURE ||| IMAGEN SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEN SERIES S (define el modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Un mod que no es de este proyecto: generación de fotogramas DLSS en tarjetas RTX 20 y 30.
FPS at the top ||| FPS arriba
Shows the frame rate at the top of the picture. ||| Muestra la tasa de fotogramas en la parte superior de la imagen.
Stats panel (F3) ||| Panel de estadísticas (F3)
The stats panel in the game. ||| El panel de estadísticas del juego.
Fullscreen (no border) ||| Pantalla completa (sin bordes)
Mouse capture ||| Captura del ratón
Mouse and keyboard ||| Ratón y teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Se juega con ratón y teclado (las teclas se cambian en el juego: F1 > KEY BINDINGS).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Precargar shaders (solo en el próximo inicio)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Crea todos los shaders antes de iniciar el juego: tarda un rato, quizá mucho. Se hace una vez, en el próximo Jugar con Framegen.
Other settings ||| Otros ajustes
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| El resto del menú F1 del juego: ajustes de imagen, controles e interruptores de rendimiento. Se guardan con el mismo botón Guardar.
Save settings ||| Guardar ajustes
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Consejo: una vez dentro del juego, pulsa F1 para abrir su propio menú de ajustes (DLSS, generación de fotogramas, límite de FPS y más).
Log ||| Registro
Installed: {0} (release {1}) ||| Instalado: {0} (versión {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Aún no está instalado. Haz clic en Instalar.
Downloading darner.exe... ||| Descargando darner.exe...
Downloading darner.exe... {n0}% ||| Descargando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Descargando darner.exe... {n0} MB
Install failed: {0} ||| Error al instalar: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Última versión: {0}. La versión instalada se desconoce: haz clic en Instalar para actualizar.
Up to date (release {0}). ||| Al día (versión {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Hay una actualización disponible ({0} -> {1}). Haz clic en Instalar para actualizar.
Could not check (offline?). ||| No se pudo comprobar (¿sin conexión?).
Loaded from {0} ||| Cargado desde {0}
Saved. Applies at the next start of darner.exe. ||| Guardado. Se aplicará en el próximo inicio de darner.exe.
Could not save: {0} ||| No se pudo guardar: {0}
Choose the folder with your game files and exe ||| Elige la carpeta con los archivos y el exe del juego
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe debe descargarse en la carpeta donde están los archivos del juego y su exe (la carpeta que contiene game_scarlett_master.exe).
Next, choose that folder. ||| A continuación, elige esa carpeta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Valores por defecto de ratón y teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Activa «Ratón y teclado» y guarda. En el juego, pulsa F1 > Key bindings (mouse and keyboard) para cambiar las teclas. Se guardan en bindings.ini en {0}.
Sensitivity ||| Sensibilidad
Move up ||| Avanzar
Move down ||| Retroceder
Move left ||| Mover a la izquierda
Move right ||| Mover a la derecha
Right trigger (RT) ||| Gatillo derecho (RT)
Left trigger (LT) ||| Gatillo izquierdo (LT)
Left bumper (LB) ||| Botón izquierdo (LB)
Right bumper (RB) ||| Botón derecho (RB)
Left stick click (LS) ||| Pulsar stick izquierdo (LS)
Right stick click (RS) ||| Pulsar stick derecho (RS)
Menu ||| Menú
View ||| Vista
D-pad up ||| Cruceta arriba
D-pad down ||| Cruceta abajo
D-pad left ||| Cruceta izquierda
D-pad right ||| Cruceta derecha
# ---- port status
Data is fetched live from  ||| Los datos se obtienen en directo de
Loading... ||| Cargando...
Refresh ||| Actualizar
Overall progress · closest effort to playable ||| Progreso general · el proyecto más cercano a ser jugable
Top 3 avg: --% ||| Media del top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Media del top 3: {0}% · Alcanzado: {1}
Story progress ||| Progreso de la historia
Rendering ||| Renderizado
Performance ||| Rendimiento
Stability ||| Estabilidad
What changed ||| Qué ha cambiado
Click any runner to open its GitHub repository in your browser. ||| Haz clic en cualquier runner para abrir su repositorio de GitHub en el navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independiente. Abre su repositorio de GitHub.
Report a test ||| Informar de una prueba
Failed to load: {0} ||| Error al cargar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos los runners basados en Victory admiten esta página.
Save folder ||| Carpeta de partidas
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Se encuentra automáticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. Si hay más de uno, puedes elegir qué title usar.
Open save folder ||| Abrir carpeta de partidas
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Instala el runner Darner y ejecuta el juego una vez; la carpeta se crea automáticamente.
Only works with the Darner based runner. ||| Solo funciona con el runner basado en Darner.
Mods folder ||| Carpeta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. El launcher la crea si no existe. El runner carga todos los .dll de ella en el próximo inicio. La carpeta no se puede cambiar aquí.
Open mods folder ||| Abrir carpeta de mods
No mods are installed. ||| No hay mods instalados.
Installed in the mods folder: {0} ||| Instalados en la carpeta de mods: {0}
The mods folder could not be created: {0} ||| No se pudo crear la carpeta de mods: {0}
Open folder ||| Abrir carpeta
Could not open the folder: {0} ||| No se pudo abrir la carpeta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configura la carpeta del juego, la ruta del ejecutable, el almacenamiento y las actualizaciones del launcher.
Check for Updates ||| Buscar actualizaciones
Auto Update: OFF ||| Actualización automática: NO
Auto Update: ON ||| Actualización automática: SÍ
Current version ||| Versión actual
Current version: v{0} ||| Versión actual: v{0}
Update Now ||| Actualizar ahora
Game Folder ||| Carpeta del juego
Select Game Folder ||| Seleccionar carpeta del juego
Game Executable ||| Ejecutable del juego
Select Game Exe ||| Seleccionar exe del juego
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Tres ranuras para tus propios runners. Introduce la URL del repositorio de GitHub sin «.git» al final. Ejemplo: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Ajustes recomendados y opciones de lanzamiento
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Lo que recomienda el proyecto de cada runner (elige tu GPU en la pantalla de lanzamiento) y tus propios argumentos y variables adicionales. Los tuyos tienen prioridad sobre los recomendados.
Recommended settings ||| Ajustes recomendados
Recommended settings: ON ||| Ajustes recomendados: SÍ
Recommended settings: OFF ||| Ajustes recomendados: NO
Launch options ||| Opciones de lanzamiento
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS ADICIONALES
Added after the runner's own arguments, e.g. --console series-s ||| Se añaden después de los argumentos propios del runner, p. ej. --console series-s
ENVIRONMENT VARIABLES ||| VARIABLES DE ENTORNO
Name ||| Nombre
Value ||| Valor
Remove ||| Quitar
None yet. Add one, or paste a list of NAME=value lines. ||| Aún no hay ninguna. Añade una o pega una lista de líneas NAME=value.
+ Add ||| + Añadir
Add a variable ||| Añadir una variable
Paste list ||| Pegar lista
Add NAME=value lines from the clipboard ||| Añade líneas NAME=value desde el portapapeles
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variables como líneas NAME=value
Remove all ||| Quitar todas
Remove every variable for this runner ||| Quita todas las variables de este runner
Storage & Cache ||| Almacenamiento y caché
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners instalados, caché de pipelines / shaders y carpetas personalizadas. Cool Start lo restablece todo.
Cool Start (Reset) ||| Cool Start (restablecer)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Elimina todos los runners, la caché y los archivos locales de Americas Launcher para empezar de cero
Refresh Sizes ||| Actualizar tamaños
Custom Directories ||| Carpetas personalizadas
Runners Folder ||| Carpeta de runners
Browse... ||| Examinar...
Reset ||| Restablecer
Pipeline Cache ||| Caché de pipelines
Pipeline / Shader Cache ||| Caché de pipelines / shaders
Delete Cache ||| Eliminar caché
Installed Runners ||| Runners instalados
Delete ||| Eliminar
Review Before Build: OFF ||| Revisar antes de compilar: NO
Review Before Build: ON ||| Revisar antes de compilar: SÍ
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Actualizar en Actualizar código (descarga el runner con git, no compila ni ejecuta nada) y Compilar (compila el código descargado sin actualizarlo), para poder revisar el código nuevo de un runner antes de compilarlo.
Select Custom Runners Directory ||| Selecciona la carpeta de runners personalizados
Select Custom Pipeline / Shader Cache Directory ||| Selecciona la carpeta de la caché de pipelines / shaders
Select the game folder ||| Selecciona la carpeta del juego
Select the game exe (Game.exe) ||| Selecciona el exe del juego (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Los ajustes recomendados están desactivados para Darner (el runner gestiona sus propios ajustes).
GPU is set to Off — recommended settings are disabled. ||| La GPU está desactivada: los ajustes recomendados están desactivados.
This runner has no recommended settings. ||| Este runner no tiene ajustes recomendados.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variables de entorno: ninguna.
Environment variables: ||| Variables de entorno:
No runners are installed yet. Install one on the Launch page first. ||| Aún no hay runners instalados. Primero instala uno en la página de lanzamiento.
Nothing to paste: copy lines like NAME=value first. ||| Nada que pegar: primero copia líneas como NAME=value.
Nothing to copy yet. ||| Aún no hay nada que copiar.
Copied {n0} variable(s) to the clipboard. ||| Se copiaron {n0} variable(s) al portapapeles.
Could not copy: {0} ||| No se pudo copiar: {0}
Not saved: {0} ||| No guardado: {0}
Saved. No launch options. It starts normally. ||| Guardado. Sin opciones de lanzamiento. Se inicia con normalidad.
No launch options. It starts normally. ||| Sin opciones de lanzamiento. Se inicia con normalidad.
Saved. {n0} variable(s), arguments: {1}. ||| Guardado. {n0} variable(s), argumentos: {1}.
Saved. {n0} variable(s). ||| Guardado. {n0} variable(s).
{n0} variable(s), arguments: {1}. ||| {n0} variable(s), argumentos: {1}.
{n0} variable(s). ||| {n0} variable(s).
Add a name. ||| Añade un nombre.
A name cannot contain =. ||| Un nombre no puede contener «=».
This name is already in a row above. ||| Este nombre ya está en una fila anterior.
# ---- launcher update
Checking for updates... ||| Buscando actualizaciones...
No releases published yet (current: v{0}). ||| Aún no hay versiones publicadas (actual: v{0}).
Update available: {0} (current: v{1}). ||| Actualización disponible: {0} (actual: v{1}).
You are up to date (v{0}). ||| Estás al día (v{0}).
Latest release: {0} (current: v{1}). ||| Última versión: {0} (actual: v{1}).
Could not check for updates: {0} ||| No se pudo buscar actualizaciones: {0}
Update failed: {0} ||| Error al actualizar: {0}
Update {0} found, but its download is not ready yet. ||| Se encontró la actualización {0}, pero su descarga aún no está lista.
Updating to {0}... the launcher restarts by itself. ||| Actualizando a {0}... el launcher se reinicia solo.
Updating to {0}: {1} ||| Actualizando a {0}: {1}
Auto Update failed: {0} ||| Error en la actualización automática: {0}
Downloading update... ||| Descargando actualización...
Extracting update... ||| Extrayendo actualización...
Restarting launcher... ||| Reiniciando el launcher...
Downloading update... {0}% ||| Descargando actualización... {0}%
Checking the download... ||| Comprobando la descarga...
Installing update... ||| Instalando actualización...
Restore previous version ||| Restaurar la versión anterior
Puts back the version you had before the last update and restarts. ||| Recupera la versión que tenías antes de la última actualización y reinicia.
Restore v{0} ||| Restaurar v{0}
Updated from v{0} to v{1}. ||| Actualizado de v{0} a v{1}.
Updated to v{0}. ||| Actualizado a v{0}.
Put SimpLoaderVI v{0} back and restart? ||| ¿Recuperar SimpLoaderVI v{0} y reiniciar?
Restore failed: {0} ||| Error al restaurar: {0}
Install SimpLoaderVI {0} now? ||| ¿Instalar SimpLoaderVI {0} ahora?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI descarga y comprueba el instalador, se cierra, lo instala en silencio y vuelve a abrirse.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI descarga y comprueba la actualización, sustituye sus archivos de programa y se reinicia. La versión actual se conserva para que puedas restaurarla.
Your settings, loaders, saves and mods are not changed. ||| Tus ajustes, loaders, partidas y mods no cambian.
Update SimpLoaderVI ||| Actualizar SimpLoaderVI
Updating SimpLoaderVI ||| Actualizar SimpLoaderVI
Restoring the previous version ||| Restaurar la versión anterior
Updating to {0}... SimpLoaderVI restarts by itself. ||| Actualizando a {0}... SimpLoaderVI se reinicia solo.
it took too long. Nothing was installed. ||| tardó demasiado. No se instaló nada.
GitHub did not answer in time. ||| GitHub no respondió a tiempo.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Actualización disponible: {0} (actual: v{1}). Su descarga aún no está lista.
Checking the release checksums... ||| Comprobando las sumas de verificación de la versión...
Unpacking the update... ||| Descomprimiendo la actualización...
Starting the installer... ||| Iniciando el instalador...
GitHub is limiting update checks right now. Try again later. ||| GitHub está limitando las comprobaciones de actualizaciones. Inténtalo más tarde.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Esta copia de SimpLoaderVI no puede actualizarse sola. Descarga la nueva versión desde la página de la versión.
# ---- dialogs
Error ||| Error
Cool Start (Clean Reset) ||| Cool Start (restablecimiento completo)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start eliminará todos los runners instalados (Victory / XCL), la caché de pipelines/shaders y restablecerá los archivos locales de Americas Launcher.
Are you sure you want to start fresh? ||| ¿Seguro que quieres empezar de cero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start completado. Todos los runners y archivos locales se han restablecido.
Cool Start failed: {0} ||| Cool Start falló: {0}
Remove all {n0} environment variable(s) for {1}? ||| ¿Quitar las {n0} variable(s) de entorno de {1}?
Remove all variables ||| Quitar todas las variables
Failed to delete pipeline cache: {0} ||| No se pudo eliminar la caché de pipelines: {0}
Failed to delete {0}: {1} ||| No se pudo eliminar {0}: {1}
No GitHub URL is set for this runner yet. ||| Este runner aún no tiene URL de GitHub.
Could not open browser: {0} ||| No se pudo abrir el navegador: {0}
Before you launch ||| Antes de lanzar
Before the game starts: ||| Antes de iniciar el juego:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • La opción Pipeline ya no existe. El juego recopila su caché mientras juegas. Para la segunda o tercera vez que juegues, los pipelines ya estarán construidos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • La opción Xbox Series S / X no funciona con algunos runners. Si ves una pantalla negra o se cierra el juego, prueba la otra versión de Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Se aconseja usar los ajustes recomendados de cada runner. Puedes ver cuáles son y qué hacen en Ajustes.
What limits FPS (F2) ||| Qué limita los FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Una línea en la parte superior indica qué frena la tasa de fotogramas (la tarjeta, la CPU, shaders aún en creación) y qué puede ayudar. F2 la activa o desactiva mientras juegas.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicaciones de mando y, con ratón y teclado activados, las del teclado. Gamepad, DualSense: solo mandos. Keyboard: el juego siempre ve el teclado y el ratón.
Vehicle auto-center ||| Autocentrado en vehículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sí: el juego devuelve la cámara detrás del vehículo que conduces. No: la cámara se queda donde la giraste.
English keyboard ||| Teclado en inglés
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sí: en la ventana del juego se usa la distribución de teclado en inglés, para que la entrada de otro idioma no capture las teclas.
GPU (part of its name) ||| GPU (parte de su nombre)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qué tarjeta gráfica ejecuta el juego en un PC con más de una. Auto deja que elijan Windows y el juego.
Frame gen paused in movies ||| Generación de fotogramas en pausa en vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sí: la generación de fotogramas se pausa mientras el juego reproduce un vídeo. En el mundo, el juego trabaja con un vídeo casi en cada fotograma, así que «sí» puede dejar la generación de fotogramas apagada todo el tiempo.
Force 3x on RTX 40 (mod) ||| Forzar 3x en RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: generación de fotogramas DLSS 3x mediante MFG Unlocker (un mod). Las RTX 40 no tienen flip metering: el ritmo es menos uniforme que con 2x. Si la tarjeta da menos, se queda en 2x. Se aplica en el próximo inicio.
Light estimate ||| Estimación de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para los lugares que el juego ilumina con su trazado de rayos, creada sin él. Más alto es más brillante en la sombra. Off: ninguna, así que las habitaciones y las sombras son más oscuras.
Gray shadow lift ||| Elevación de sombras grises
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Aclara los píxeles oscuros de la escena antes de la interfaz. 0% es desactivado y 100% es la elevación máxima de grises. Se aplica al instante y se guarda sin reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sí: luz gris simple donde la estimación de luz no tiene ninguna, en lugar de un tinte de color. No tiene efecto con el trazado de rayos activado o la estimación de luz desactivada.
Reflection estimate ||| Estimación de reflejos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sí: los reflejos reciben un sustituto de lo que mostrarían, en lugar del cielo. Puede tomar colores raros: desactívalo si los reflejos se ven mal.
Fog cap ||| Límite de luz de la niebla
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| La máxima luz que pueden tener la niebla y la bruma. Más bajo evita que la niebla brille demasiado. None: tal como la hace el juego.
Ray tracing ||| Trazado de rayos
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| El trazado de rayos del juego: luz, sombras, reflejos. Se ve mejor, pero es más lento y necesita más memoria de la tarjeta. Off: lo sustituye la estimación de luz.
Water light ||| Luz del agua
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sí: el agua recibe la luz de su propia profundidad. No: el agua es más oscura y azulada, y algo más rápida.
Face relocation and heat haze ||| Reubicación de caras y calima
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: se omiten dos pasos del juego, la reubicación de caras y la calima. Más rápido; en algunas tarjetas estropeaban la imagen. Run: el juego hace ambos.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Las texturas que el juego repinta sin avisar se revisan con esta frecuencia. Más a menudo muestra los cambios antes, pero cuesta tiempo. Off: las comprobaciones habituales.
Early depth test ||| Prueba de profundidad temprana
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sí: los píxeles ocultos tras otros se descartan antes de colorearse, como en la consola. Más rápido. No es para pruebas.
Skip big copy-backs ||| Omitir copias de vuelta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sí: lo que los shaders escriben en búferes grandes se queda en la tarjeta y no se copia de vuelta al PC en cada fotograma. Más rápido. Desactívalo solo para probar si falta una parte de la imagen.
Soft views (no cut freezes) ||| Vistas suaves (sin congelaciones en cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sí: la memoria que el juego asigna dos veces se guarda como copias y no como vistas de ventana, que congelaban el juego en los cortes.
Texture no wait ||| Texturas sin espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sí: una textura que aún se carga se muestra con lo que hay, sin esperar. Menos parones, pero una textura borrosa por un momento.
Relay (speed, triangles) ||| Relé (velocidad, triángulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envía el dibujado del juego a la tarjeta desde un hilo nuestro. Los niveles más altos son más rápidos y pueden mostrar triángulos rotos en algunos PC: bájalo si ocurre.
Card steps ||| Pasos en la tarjeta
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Los pasos que esperaban a la tarjeta en la CPU se hacen en la tarjeta, en orden. Los niveles más altos son más rápidos: bájalo si la imagen se rompe.
Constants after placed copies ||| Constantes tras copias colocadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sí: un relleno que lee lo que acaba de escribir una copia lo toma de la tarjeta, sin esperar. Más rápido en algunos PC.
Narrow GPU barriers ||| Barreras de GPU estrechas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sí: las esperas entre trabajos de la GPU cubren solo lo que se usa, no todo. Puede ser más rápido. Es una prueba: desactívalo si la imagen se rompe.
Indirect batch ||| Lote indirecto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Los dibujados que el juego encarga calcular a la tarjeta se envían por lotes. Los niveles más altos agrupan más: más rápido. Bájalo si desaparecen partes de la imagen.
Card compares from (KB) ||| Comparación en la tarjeta desde (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| El búfer de juego más pequeño cuyos cambios se comprueban en la tarjeta en lugar de la CPU. Con 64 se comprueban más: menos tiempo de CPU, más memoria de la tarjeta.
Constants heap in place ||| Montón de constantes en su sitio
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sí: el pequeño montón gráfico del juego vive en la memoria de la tarjeta, en su sitio, y no como copias. Es una prueba: desactívalo si la imagen se rompe.
Thin lists ||| Listas finas
Video memory limit ||| Límite de memoria de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita la memoria de vídeo que usa el juego, dejando espacio a otros programas. Un número en MB, mínimo 2048. Vacío: el presupuesto de Windows.
Clear shader cache ||| Borrar caché de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sí: borra los shaders traducidos al iniciar, para que se vuelvan a construir. Úsalo si una actualización rompe la imagen.
Preload shaders ||| Precargar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sí: construye todos los shaders antes de que empiece el juego. Menos tirones después, pero una espera inicial larga.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sí: las llamadas de dibujado del juego se graban en nuestros hilos. Suele ser más rápido. La generación de fotogramas lo necesita, o el envío asíncrono.
Join parts ||| Unir partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Cuántas partes del trabajo del juego se envían a la tarjeta como una. Con 8 se envían menos porciones, pero más grandes: menos tiempo de CPU.
Async submit (frame gen without thin) ||| Envío asíncrono (generación de fotogramas sin listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sí: el trabajo para la tarjeta se envía desde un hilo nuestro, en orden. Permite que la generación de fotogramas funcione con las listas finas desactivadas.
Controls and display ||| Controles y pantalla
Frame generation ||| Generación de fotogramas
Performance (advanced) ||| Rendimiento (avanzado)
Picture ||| Imagen
Hardware ray tracing ||| Trazado de rayos por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Los rayos del juego en los núcleos de trazado de rayos de la tarjeta. Es un ensayo: en lugar del trazado de rayos de arriba, no junto con él. Los shaders de trazado de rayos se traducen de nuevo.
More options ||| Más opciones
Delete darner.exe in folder ||| Eliminar darner.exe de la carpeta
Deletes the darner.exe in the folder you chose. ||| Elimina el darner.exe de la carpeta que elegiste.
Stop the game before deleting darner.exe. ||| Detén el juego antes de eliminar darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Aún no hay ningún darner.exe que eliminar. Primero instala el runner.
Could not delete darner.exe: {0} ||| No se pudo eliminar darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obtener FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Calidad)
2. Game Settings ||| 2. Ajustes del juego
3. Settings ||| 3. Ajustes
30 (the game) ||| 30 (el juego)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra rendimiento, el más rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Rendimiento)
Auto ||| Automático
Auto (by mode) ||| Automático (según el modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ZONAS OSCURAS (número, p. ej. 0.8)
DISPLAY ||| PANTALLA
DLAA (native) ||| DLAA (nativo)
Default ||| Predeterminado
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Descarga foxhound-windows-x64.zip de la última versión y lo descomprime.
FSR 3 (older cards) ||| FSR 3 (tarjetas antiguas)
Full (default) ||| Completa (predeterminada)
Half ||| Mitad
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| REGISTRO (p. ej. warn)
Launch Game ||| Iniciar juego
Low ||| Baja
Medium ||| Media
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requiere reiniciar. Las pantallas de carga y el arte de los menús siguen a resolución completa con cualquier ajuste.
None ||| Ninguno
Off ||| Desactivado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDAD DEL PROCESO
PROFILE ||| PERFIL
Quality ||| Calidad
RESOLUTION ||| RESOLUCIÓN
Releases page ||| Página de versiones
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona por sí solo. Instalar descarga el zip de FoxHound y lo descomprime; Abrir FoxHound inicia Foxhound.exe, que tiene su propia ventana de ajustes (pulsa F1 en el juego para sus ajustes).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| CARPETA DE STREAMLINE (para DLSS; bin\x64 del SDK Streamline de NVIDIA)
Series S (faster) ||| Series S (más rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia Foxhound.exe. Sus ajustes (resolución, DLSS, carpetas...) están en su propia ventana.
TEXTURE LOADING ||| CARGA DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| CALIDAD DE TEXTURAS (las más bajas usan menos memoria de vídeo)
Ultra Performance ||| Ultra rendimiento
VRAM LIMIT (GB, or auto) ||| LÍMITE DE VRAM (GB, o automático)
WATER (value from launcher.ini) ||| AGUA (valor de launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Se escribe tal cual. Usa el valor que ya tiene tu launcher.ini.
Americas Launcher crashed ||| Americas Launcher se ha cerrado inesperadamente
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Activa "Ratón y teclado" y guarda. En el juego, pulsa F1 > Controles (ratón y teclado) para cambiar las teclas.
Could not save: ||| No se pudo guardar:
Downloading FoxHound... ||| Descargando FoxHound...
Game exe (game_scarlett_master.exe) ||| Ejecutable del juego (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Ejecuta Foxhound.exe una vez primero: entonces se crea el archivo de ajustes.
Saved. FoxHound uses them the next time it starts. ||| Guardado. FoxHound los usará la próxima vez que se inicie.
Streamline folder (bin\x64) ||| Carpeta de Streamline (bin\x64)
Unpacking... ||| Descomprimiendo...
The mods folder could not be created: ||| No se pudo crear la carpeta de mods:
Could not check: ||| No se pudo comprobar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| La actualización automática falló:
Could not check for updates: ||| No se pudo buscar actualizaciones:
Failed to load: ||| No se pudo cargar:
Install failed: ||| La instalación falló:
Loaded from ||| Cargado desde
Update failed: ||| La actualización falló:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Archivo ya compilado: «Instalar la última» o «Instalar una antigua» descarga leila.exe. No se compila nada.
Could not load the FoxHound releases: {0} ||| No se pudieron cargar las versiones de FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| No se encontró ninguna versión con el zip de foxhound.
Choose a FoxHound release to download: ||| Elige una versión de FoxHound para descargar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar la última» descarga la FoxHound estable más reciente. «Instalar una antigua» te deja elegir cualquier versión, incluidas las experimentales.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Descarga el foxhound-windows-x64.zip estable más reciente. No se usan las versiones experimentales.
Pick any FoxHound release, including experimental ones. ||| Elige cualquier versión de FoxHound, incluidas las experimentales.
Darner Save ||| Partidas de Darner
VIctory Based Runners Save ||| Partidas de runners basados en VIctory
Darner Mods ||| Mods de Darner
VIctory Based Runners Mods ||| Mods de runners basados en VIctory
Works with the Victory based runners. ||| Funciona con los runners basados en Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Ejecuta un runner basado en Victory una vez; la carpeta se crea automáticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Se encuentra automáticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. El title ID es distinto en cada ordenador, así que el launcher lo busca por ti. Si hay más de uno, puedes elegir qué title usar.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Mostrar u ocultar la navegación (Ctrl+B)
Cancel download ||| Cancelar descarga
Stop the download that is running ||| Detiene la descarga en curso
Activity ||| Actividad
Toggle activity panel (Ctrl+J) ||| Mostrar u ocultar el panel de actividad (Ctrl+J)
Hide activity ||| Ocultar actividad
Close activity ||| Cerrar actividad
Local loaders and runners ||| Loaders locales y runners
Local Loaders ||| Loaders locales
Saves ||| Partidas
Sources ||| Fuentes
A launcher update is available ||| Hay una actualización del launcher
Based on Americas Launcher ||| Basado en Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Añade archivos .bat, .cmd o .exe que ya tengas en tu PC. Añade solo archivos de confianza: se ejecutan con tus permisos actuales.
Add Loader ||| Añadir loader
_Name ||| _Nombre
_Loader file ||| _Archivo del loader
_Working folder (optional) ||| _Carpeta de trabajo (opcional)
Leave blank to use the loader's folder. ||| Déjalo vacío para usar la carpeta del loader.
_Arguments (one per line) ||| _Argumentos (uno por línea)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Escribe cada argumento en su propia línea, sin comillas. Los espacios dentro de una línea se mantienen juntos. Las líneas vacías se ignoran. Los archivos por lotes solo aceptan valores simples: sin comillas, %, !, ^, &, |, < ni >.
Show console window (for console programs and scripts) ||| Mostrar la ventana de consola (para programas de consola y scripts)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Guarda los cambios antes de lanzar. Quitar un loader solo quita esta entrada guardada; sus archivos se quedan en el disco.
No loaders yet. Choose Add Loader to get started. ||| Aún no hay loaders. Elige Añadir loader para empezar.
Save Loader ||| Guardar loader
Save and launch ||| Guardar y lanzar
Saves any changes to this loader, then starts it. ||| Guarda los cambios de este loader y luego lo inicia.
Stop Loader ||| Detener loader
Remove Entry ||| Quitar entrada
Remove loader entry ||| Quitar la entrada del loader
Edit settings or launch this saved loader. ||| Edita los ajustes o lanza este loader guardado.
Discard the unsaved loader changes? ||| ¿Descartar los cambios sin guardar del loader?
Choose Add Loader to create an entry. ||| Elige Añadir loader para crear una entrada.
Browse to a loader, give it a name, then choose Save Loader. ||| Busca un loader, ponle un nombre y elige Guardar loader.
Choose a local loader ||| Elige un loader local
Choose the loader's working folder ||| Elige la carpeta de trabajo del loader
Loader saved. Ready to launch. ||| Loader guardado. Listo para lanzar.
Could not save loader: {0} ||| No se pudo guardar el loader: {0}
Entry removed. No files were deleted. ||| Entrada quitada. No se borró ningún archivo.
Could not remove entry: {0} ||| No se pudo quitar la entrada: {0}
Could not run loader: {0} ||| No se pudo ejecutar el loader: {0}
Stopping loader... ||| Deteniendo el loader...
Could not stop loader: {0} ||| No se pudo detener el loader: {0}
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GPU: N/A ||| GPU: no aplica
Series X ||| Series X
Console: Off ||| Consola: desactivada
This runner has no graphics card setting. ||| Este runner no tiene ajuste de tarjeta gráfica.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| Tu tarjeta gráfica (AMD, Nvidia o desactivada). Si está desactivada, no se usan los ajustes recomendados.
The console this runner reports: Series X, Series S (faster), or Off. ||| La consola que indica este runner: Series X, Series S (más rápido) o desactivada.
This runner has no console selection. ||| Este runner no tiene selección de consola.
Install latest ||| Instalar la última
Other versions… ||| Otras versiones…
Other versions ||| Otras versiones
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Instalar la última descarga el leila.exe más reciente. Otras versiones te deja elegir una versión anterior. Ambas preguntan dónde guardarlo.
Downloads the newest leila.exe into the folder you choose. ||| Descarga el leila.exe más reciente en la carpeta que elijas.
Pick an earlier release of leila.exe. ||| Elige una versión anterior de leila.exe.
No releases with a leila.exe were found. ||| No se encontraron versiones con leila.exe.
Choose a release of leila.exe to download: ||| Elige la versión de leila.exe que quieres descargar:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Elige la carpeta para leila.exe (Leila configura su carpeta del juego al primer inicio)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Instalar la última descarga el darner.exe más reciente. Otras versiones te deja elegir una versión anterior. Ambas preguntan dónde guardarlo.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Antes Nvidia - VIctory: ahora se llama Darner, pero funciona igual. Mejor con Nvidia. Instalar descarga el darner.exe más reciente de las versiones de Darner en git.gtahub.st; Jugar con Framegen lo inicia; su salida está en el panel Actividad.
Show Darner's log ||| Ver el registro de Darner
Opens the Activity panel on Darner's output (Ctrl+J). ||| Abre el panel Actividad con la salida de Darner (Ctrl+J).
Could not load the releases from the release page: {0} ||| No se pudieron cargar las versiones de la página de versiones: {0}
No releases with a darner.exe were found on the release page. ||| No se encontraron versiones con darner.exe en la página de versiones.
Delete darner.exe from {0}? ||| ¿Borrar darner.exe de {0}?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| Tus archivos del juego y los ajustes de Darner se mantienen. Vuelve a instalarlo desde el menú Instalar.
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Guardado. Darner está en marcha: reinícialo para usarlos (mientras tanto, su menú F1 puede sobrescribirlos).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| Instalar la última descarga el FoxHound estable más reciente. Otras versiones te deja elegir cualquier versión, incluidas las experimentales.
Close FoxHound before installing another version. ||| Cierra FoxHound antes de instalar otra versión.
Could not check for updates (offline?). ||| No se pudo buscar actualizaciones (¿sin conexión?).
Latest release: {0}. Click Install to download it. ||| Última versión: {0}. Haz clic en Instalar para descargarla.
A new release is available ({0} -> {1}). Click Install to update. ||| Hay una versión nueva ({0} -> {1}). Haz clic en Instalar para actualizar.
Could not start Foxhound.exe: {0} ||| No se pudo iniciar Foxhound.exe: {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Guardado en {0}. FoxHound los lee al iniciarse. Las claves que esta página no muestra se mantienen como están.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Aún no hay ajustes de FoxHound. Ejecuta Foxhound.exe una vez y elige su carpeta del juego; después estos ajustes aparecen aquí.
Could not read FoxHound's settings: {0} ||| No se pudieron leer los ajustes de FoxHound: {0}
Saved. FoxHound is running: restart it to use them. ||| Guardado. FoxHound está en marcha: reinícialo para usarlos.
Fullscreen (borderless) ||| Pantalla completa (sin bordes)
Borderless window ||| Ventana sin bordes
Window with a title bar ||| Ventana con barra de título
Detail on demand ||| Detalle bajo demanda
All detail loaded ||| Todo el detalle cargado
Above normal ||| Superior a la normal
Profile {n0} ||| Perfil {n0}
Choose game folder ||| Elegir carpeta del juego
Pick the folder with the game; its exe is found for you. ||| Elige la carpeta del juego; su exe se encuentra automáticamente.
The game folder and game exe are not chosen yet. ||| Aún no se han elegido la carpeta ni el exe del juego.
A clear path from setup to play ||| Un camino claro de la configuración al juego
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Descarga un runner, revisa su código, compílalo y lánzalo. La salida de la compilación y del juego aparece en el panel Actividad.
Add a local .bat, .cmd, or .exe loader ||| Añade un loader local .bat, .cmd o .exe
Welcome to SimpLoaderVI ||| Bienvenido a SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Configura Juego rápido una vez; después busca actualizaciones y juega con tu propia copia del juego. Runners, loaders, partidas y mods tienen cada uno su página. SimpLoaderVI es gratis y siempre lo será.
Your own loaders ||| Tus propios loaders
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Añade un archivo .bat, .cmd o .exe existente. Guarda sus argumentos y carpeta de trabajo y lánzalo cuando lo necesites.
Open Local Loaders ||| Abrir Loaders locales
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Configúralo una vez: elige un runner y sus ajustes. Después solo es Buscar actualizaciones, Compilar y Jugar.
Setup saved. Press Check for updates. ||| Configuración guardada. Pulsa Buscar actualizaciones.
Top 10 of The race, from ||| Top 10 de The race, de
Opens portwatch-vi.xyz in your browser to report a test. ||| Abre portwatch-vi.xyz en tu navegador para informar de una prueba.
Closest effort to playable ||| El intento más cercano a jugable
Frame rate ||| Fotogramas por segundo
Graphical fidelity ||| Fidelidad gráfica
Memory use ||| Uso de memoria
View test report ||| Ver informe de prueba
Open this build's test report on portwatch-vi.xyz ||| Abre el informe de prueba de esta compilación en portwatch-vi.xyz
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Abre el repositorio de este proyecto
Where each runner and tool comes from. Click one to open its repository in your browser. ||| De dónde viene cada runner y herramienta. Haz clic en uno para abrir su repositorio en el navegador.
Darner saves folder ||| Carpeta de partidas de Darner
Victory-based runners saves folder ||| Carpeta de partidas de los runners basados en Victory
Darner mods folder ||| Carpeta de mods de Darner
Victory-based runners mods folder ||| Carpeta de mods de los runners basados en Victory
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| Partidas listas de la carpeta saves de github.com/isaac-btw/AmericasLauncher. Instalar la partida elegida la pone en Darner, en los runners basados en Victory o en ambos. Antes de cada instalación se hace una copia de tus partidas actuales (se guardan las 5 más recientes), para que puedas elegir una y restaurarla.
Install selected save ||| Instalar la partida elegida
Restore previous saves ||| Restaurar partidas anteriores
Loading saves... ||| Cargando partidas...
No saves in the list yet. ||| Aún no hay partidas en la lista.
Could not load the saves list: {0} ||| No se pudo cargar la lista de partidas: {0}
Choose a save in the list first. ||| Primero elige una partida de la lista.
VIctory Based Runners ||| Runners basados en VIctory
Install save ||| Instalar partida
Choose at least one runner. ||| Elige al menos un runner.
Install "{0}" into: ||| Instalar "{0}" en:
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Inicia {0} una vez primero para que se cree su carpeta de partidas (data\<TITLE_ID>\saves). No se instaló nada allí.
Installing {0}... ||| Instalando {0}...
Downloading ||| Descargando
Installed {0} into {1}. ||| {0} instalado en {1}.
Previous saves restored: {0}. ||| Partidas anteriores restauradas: {0}.
Restoring the previous saves failed: {0} ||| No se pudieron restaurar las partidas anteriores: {0}
Choose title ||| Elegir title
More than one title folder was found. Choose which one the launcher uses. ||| Se encontró más de una carpeta de title. Elige cuál usa el launcher.
Choose a backup of your saves to bring back. ||| Elige una copia de tus partidas para recuperarla.
last changed ||| modificado
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| Se encontraron varias carpetas de title para {0}. Elige aquella cuyas partidas quieres usar:
Use this title ||| Usar este title
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| Se encontraron {n0} carpetas de title. Se usa {1}. Pulsa Elegir title para usar otra.
Your current saves are backed up first, so you can restore them later. ||| Primero se hace una copia de tus partidas actuales para que puedas restaurarlas más tarde.
Some old backups could not be removed: ||| No se pudieron borrar algunas copias antiguas:
Backed up your saves, then installed {0} into {1}. ||| Se hizo una copia de tus partidas y luego se instaló {0} en {1}.
Looking for backups... ||| Buscando copias...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Aún no hay ninguna copia que recuperar. Se hace una copia cada vez que pulsas Instalar.
original backup ||| copia original
{n0} files ||| {n0} archivos
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Elige la copia que quieres recuperar. Antes se hace una copia de tus partidas actuales, así que puedes deshacerlo.
Restore ||| Restaurar
Replace the current {0} saves with the backup from {1}? ||| ¿Reemplazar las partidas actuales de {0} por la copia del {1}?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Apariencia, carpeta del juego, ajustes y opciones de lanzamiento de los runners, almacenamiento y limpieza.
Appearance and tray ||| Apariencia y bandeja
Theme mode ||| Modo de tema
Accent palette ||| Paleta de acento
Custom accent ||| Acento personalizado
Interface font ||| Fuente de la interfaz
Heading font ||| Fuente de los títulos
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Elige Personalizado en Paleta de acento para usar tu color hex. Las fuentes usan las fuentes instaladas en Windows, con Segoe UI como respaldo.
Minimize to the system tray ||| Minimizar a la bandeja del sistema
Close to the system tray (use Exit to quit) ||| Cerrar a la bandeja del sistema (usa Salir para cerrar)
Save appearance and tray settings ||| Guardar ajustes de apariencia y bandeja
Update automatically ||| Actualizar automáticamente
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Lo que recomienda el proyecto de cada runner (elige tu GPU en la página Runners) y tus propios argumentos y variables extra. Los tuyos tienen prioridad sobre los recomendados.
Use the recommended settings ||| Usar los ajustes recomendados
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Runners instalados, caché de pipelines / shaders y carpetas personalizadas. Cool Start quita runners y cachés; las partidas, mods y ajustes se mantienen.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| Borra los runners descargados, las cachés de shaders y los archivos propios de SimpLoaderVI. Tus partidas, mods y ajustes se conservan. Verás las carpetas exactas antes de borrar nada.
Pipeline / shared cache for Darner ||| Caché de pipelines / compartida de Darner
Review before build ||| Revisar antes de compilar
Enter a color in #RRGGBB format. ||| Escribe un color en formato #RRGGBB.
Appearance and tray settings saved. ||| Ajustes de apariencia y bandeja guardados.
Could not save settings: {0} ||| No se pudieron guardar los ajustes: {0}
Not saved. {0} ||| No guardado. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Borrado. Los botones de este Custom Runner quedan desactivados hasta que se indique una URL de GitHub.
That folder cannot be used: {0} ||| No se puede usar esa carpeta: {0}
Choose a folder ||| Elige una carpeta
Changing the runners folder ||| Cambiar la carpeta de runners
Changing the cache folder ||| Cambiar la carpeta de caché
The cache will be kept in its own folder inside the one you chose: ||| La caché se guardará en su propia carpeta dentro de la que elegiste:
Clearing the cache only ever removes that folder. ||| Al borrar la caché solo se quita esa carpeta.
Cache folder ||| Carpeta de caché
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| No hay nada que restablecer: no se encontraron carpetas de runners, caché ni SimpLoaderVI.
Cool Start permanently deletes these folders: ||| Cool Start borra para siempre estas carpetas:
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Tus partidas y mods se conservan. Tus ajustes y loaders locales se vuelven a guardar después.
Start fresh? ||| ¿Empezar de cero?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start completado. Se restablecieron los runners, las cachés y los archivos locales de SimpLoaderVI. Las partidas y mods se conservaron.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start terminó, pero estas carpetas no se tocaron porque no es seguro borrarlas:
No runners are installed yet. Install one on the Runners page first. ||| Aún no hay runners instalados. Instala uno primero en la página Runners.
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI no borrará {0}: {1}
Not deleted ||| No borrado
Permanently delete {0}? ||| ¿Borrar para siempre {0}?
Failed to delete Darner cache: {0} ||| No se pudo borrar la caché de Darner: {0}
This runner's URL cannot be opened. ||| No se puede abrir la URL de este runner.
The download was cancelled. ||| Se canceló la descarga.
Busy ||| Ocupado
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0} no está disponible mientras hay otra descarga, instalación u operación con partidas en curso. Espera a que termine.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0} no está disponible mientras hay un juego, loader, instalación, descarga u operación con partidas en curso. Detenlo o deja que termine.
Installing a save ||| Instalar una partida
Restoring previous saves ||| Restaurar partidas anteriores
Installing FoxHound ||| Instalar FoxHound
Starting Darner ||| Iniciar Darner
Updating the source ||| Actualizar el código
Installing or building ||| Instalar o compilar
Starting the game ||| Iniciar el juego
A download, install or save operation is still running. Wait for it to finish, then exit. ||| Todavía hay una descarga, instalación u operación con partidas en curso. Espera a que termine y luego sal.
A game or loader is still running. Exit the launcher anyway? ||| Todavía hay un juego o loader en marcha. ¿Salir del launcher de todos modos?
Show / Hide ||| Mostrar / Ocultar
No URL is set. ||| No hay ninguna URL.
The URL cannot start with '-'. ||| La URL no puede empezar por '-'.
The URL contains spaces, quotes or other characters a repository address does not have. ||| La URL contiene espacios, comillas u otros caracteres que una dirección de repositorio no tiene.
Use an https:// address, for example https://github.com/owner/repository. ||| Usa una dirección https://, por ejemplo https://github.com/owner/repository.
Remove the user name or password from the URL. ||| Quita el nombre de usuario o la contraseña de la URL.
Remove the ?query or #part from the URL. ||| Quita la parte ?consulta o #fragmento de la URL.
The URL needs a web host name, such as github.com. ||| La URL necesita un nombre de host web, como github.com.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| La URL necesita el propietario y el repositorio, por ejemplo https://github.com/owner/repository.
Background ||| Fondo
A picture behind the pages. It is dimmed so text stays readable. ||| Una imagen detrás de las páginas. Se atenúa para que el texto siga siendo legible.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Comprobar exe añadido a mano
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Elige un darner.exe que hayas colocado tú. Su versión se busca por su SHA-256; si no, se muestra como desconocida.
Delete everything about darner ||| Eliminar todo lo de darner
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| Elimina darner.exe y la carpeta de Darner (ajustes, caché, archivos de NVIDIA, mods y partidas de Darner).
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| Reduce el retraso de entrada en tarjetas NVIDIA. Boost además mantiene altas las frecuencias de la tarjeta.
On + Boost ||| Activado + Boost
SERIES X INPUT (sets the DLSS mode) ||| ENTRADA SERIES X (define el modo DLSS)
Off (no DLSS) ||| Desactivado (sin DLSS)
SERIES X OUTPUT ||| SALIDA SERIES X
SERIES S INPUT (sets the DLSS mode) ||| ENTRADA SERIES S (define el modo DLSS)
Off (no DLSS): 1280x720 ||| Desactivado (sin DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (no compatible con Series S)
Quality: 1280x720 ||| Calidad: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Rendimiento: 960x540
Ultra Performance: 640x360 ||| Ultra rendimiento: 640x360
SERIES S OUTPUT ||| SALIDA SERIES S
1920x1080 (the game's) ||| 1920x1080 (la del juego)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, a las tarjetas de 8 GB puede faltarles memoria)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Requiere DLSS activado, o FSR 4 como tipo de generación de fotogramas.
UPSCALE ||| ESCALADO
Input: ||| Entrada:
Output: ||| Salida:
Without DLSS the game draws at 1080p and shows 1440p. ||| Sin DLSS el juego dibuja a 1080p y muestra 1440p.
Without DLSS the game draws at the output size. ||| Sin DLSS el juego dibuja al tamaño de salida.
DLAA draws at the output size. ||| DLAA dibuja al tamaño de salida.
DLSS draws the input size and upscales it to the output. ||| DLSS dibuja al tamaño de entrada y lo escala a la salida.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| Con DLSS activado, la opción 1080p da los mismos tamaños que 1440p.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| Sin DLSS ni FSR 4, la Series S dibuja a 720p (el escalador propio del juego) y muestra 1080p. Las salidas 1440p y 4K requieren DLSS activado.
DLSS draws this size and upscales it to 1080p. ||| DLSS dibuja a este tamaño y lo escala a 1080p.
At 4K the Series S draws at 720p and shows 4K. ||| En 4K la Series S dibuja a 720p y muestra 4K.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| En 1440p la Series S dibuja a 720p (Ultra rendimiento: 480p) y muestra 1440p.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| Descargas: cada botón ejecuta el comando de Darner (darner get-dlss o darner get-fsr). Su salida y sus preguntas aparecen en el registro de Darner, donde el cuadro de entrada las responde.
Get NVIDIA DLSS files ||| Obtener archivos NVIDIA DLSS
Get AMD FSR files ||| Obtener archivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Auto Mod Installer ||| Instalador automático de mods
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, solo para Darner. Instalar y Actualizar ponen vicex.dll y la carpeta vicex en la carpeta de mods de Darner; los demás mods no se tocan.
Open project page ||| Abrir página del proyecto
Not installed for any runner. ||| No está instalado para ningún runner.
Installed for Darner: ||| Instalado para Darner:
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Advertencia: los mods son responsabilidad de sus autores. Revisa tú mismo la página del proyecto y asegúrate de que confías en un mod antes de instalarlo o actualizarlo. SimpLoaderVI no comprueba su seguridad y sus versiones no publican ninguna suma de comprobación.
Clear all mods ||| Borrar todos los mods
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Elimina todo lo que hay en la carpeta de mods de Darner. La carpeta se conserva.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Elimina todo lo que hay en la carpeta de mods de los runners basados en Victory. La carpeta se conserva.
The mods folder is already empty. ||| La carpeta de mods ya está vacía.
Some files could not be deleted: ||| Algunos archivos no se pudieron eliminar:
Install darner.exe first (Install last or Install old). ||| Instala darner.exe primero (Instalar última o Instalar antigua).
Wait until darner has finished. ||| Espera a que darner termine.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt aún no existe. Inicia Darner una vez: el juego lo crea.
Could not open the file: ||| No se pudo abrir el archivo:
Choose the darner.exe you added yourself ||| Elige el darner.exe que añadiste tú
The file must be darner.exe. ||| El archivo debe ser darner.exe.
Checking darner.exe against all releases... ||| Comprobando darner.exe con todas las versiones...
Could not check the release page: ||| No se pudo comprobar la página de versiones:
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe está configurado. Nota: no se encontró game_scarlett_master.exe en esa carpeta; darner debe estar en la carpeta del juego.
Stop the game before deleting darner. ||| Detén el juego antes de eliminar darner.
There is nothing to delete yet. Install the runner first. ||| Todavía no hay nada que eliminar. Instala primero el runner.
Could not delete everything about darner: ||| No se pudo eliminar todo lo de darner:
Working... ||| Trabajando...
Update available: ||| Actualización disponible:
Latest version: ||| Última versión:
Could not read the ViceX-Darner release page: ||| No se pudo leer la página de versiones de ViceX-Darner:
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| ¿Eliminar ViceX-Darner (vicex.dll y la carpeta vicex) de la carpeta de mods de Darner? Los demás mods no se tocan.
Could not delete ViceX-Darner: ||| No se pudo eliminar ViceX-Darner:
Downloading ViceX-Darner... ||| Descargando ViceX-Darner...
Could not install ViceX-Darner: ||| No se pudo instalar ViceX-Darner:
FPS and stats position ||| Posición de FPS y estadísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| En qué esquina se colocan la línea de FPS y el panel de estadísticas. Elige una donde no tapen la información del juego, como la salud (arriba a la izquierda) o el dinero y la munición (arriba a la derecha).
Top left ||| Arriba a la izquierda
Top right ||| Arriba a la derecha
Bottom left ||| Abajo a la izquierda
Bottom right ||| Abajo a la derecha
Stats panel transparency ||| Transparencia del panel de estadísticas
How see-through the stats panel is. ||| Cuánto se ve a través del panel de estadísticas.
HDR (turn on Windows HDR first) ||| HDR (activa antes el HDR de Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Activado: el juego renderiza en HDR según el brillo de tu pantalla. Desactivado: SDR, como antes.
Map key speed ||| Velocidad de teclas en el mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Cuánto empujan las teclas el stick en el mapa y los menús, para que WASD mueva la selección más despacio. 1 es la velocidad completa, como en el juego. Las teclas a pie no cambian.
0.5 (default) ||| 0.5 (predeterminado)
1 (full) ||| 1 (completa)
Skip intro videos ||| Saltar vídeos de introducción
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Activado: salta los logotipos y vídeos de introducción al inicio. Los vídeos durante la partida se siguen reproduciendo.
Sharpen amount ||| Nivel de nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Aumenta la nitidez de la imagen que genera DLSS, antes de dibujar la interfaz. Más alto es más nítido. Solo con DLSS activado.
Sharpener ||| Filtro de nitidez
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS sigue los bordes. CAS también realza las texturas finas. CAS solo funciona con imagen de color de 8 bits; si no, NIS.
Texture LOD bias ||| Sesgo de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Un sesgo de nivel de detalle de texturas añadido a los samplers que crea el juego. OFF es el propio del juego.
Card reads game memory ||| La tarjeta lee la memoria del juego
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Activado: la tarjeta lee partes de la memoria del juego donde están, no una copia. Menos memoria del PC. Puede ser más lento o no funcionar con todas las tarjetas. Desactivado: copias, como antes.
Off (copies) ||| Desactivado (copias)
Part ||| Parcial
Part and buffers ||| Parcial y búferes
version unknown ||| versión desconocida
Upscaling and frame generation ||| Escalado y generación de fotogramas
Console and resolution ||| Consola y resolución
Display and controls ||| Pantalla y controles
TEXTURE QUALITY ||| CALIDAD DE TEXTURAS
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Más baja usa menos memoria de vídeo. Requiere reiniciar. Las pantallas de carga y el arte de los menús siguen a resolución completa con cualquier ajuste.
2. Settings ||| 2. Ajustes
Advanced ||| Avanzado
Recommended runners for now ||| Runners recomendados por ahora
Files ||| Archivos
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| Se ejecuta junto al juego. Instalar descarga victory.exe en la carpeta del exe del juego; Iniciar ReVIctory lo inicia con ese juego. Su salida está en la pestaña ReVIctory del panel Actividad.
1. Get ReVIctory ||| 1. Obtener ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| Instalar la última descarga el victory.exe más reciente. Otras versiones te deja elegir cualquier versión.
Downloads the newest victory.exe into the game exe's folder. ||| Descarga el victory.exe más reciente en la carpeta del exe del juego.
Pick any ReVIctory release. ||| Elige cualquier versión de ReVIctory.
Show log ||| Mostrar registro
Launch ReVIctory ||| Iniciar ReVIctory
Starts victory.exe with the game exe chosen at install. ||| Inicia victory.exe con el exe del juego elegido al instalar.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Solo para Darner. Instalar y Actualizar ponen vicex.dll y la carpeta vicex en la carpeta de mods de Darner; los demás mods no se tocan.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Para Darner y los runners basados en Victory. Instalar y Actualizar ponen worldsmith.dll en las carpetas de mods que elijas; los demás mods no se tocan.
Asks which runners to install it for. Run it again to add another runner or update. ||| Pregunta para qué runners instalarlo. Vuelve a usarlo para añadir otro runner o actualizar.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Advertencia: esto se aplica a todos los mods de aquí y a los que añadas tú. Los mods son responsabilidad de sus autores. Revisa tú mismo la página de cada proyecto y asegúrate de confiar en un mod antes de instalarlo o actualizarlo. SimpLoaderVI no comprueba la seguridad de los mods.
Add mods... ||| Añadir mods...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Copia los archivos de mod que elijas (.dll y similares) en la carpeta de mods de Darner.
Add folder... ||| Añadir carpeta...
Copies a mod's folder into Darner's mods folder. ||| Copia la carpeta de un mod en la carpeta de mods de Darner.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| O suelta archivos y carpetas de mods sobre esta tarjeta. Se copian; los originales se quedan donde están.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Copia los archivos de mod que elijas (.dll y similares) en la carpeta de mods de los runners basados en Victory.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Copia la carpeta de un mod en la carpeta de mods de los runners basados en Victory.
this mods folder cannot be used: ||| no se puede usar esta carpeta de mods:
invalid path. ||| ruta no válida.
not found. ||| no encontrado.
links and shortcuts to folders are not copied. ||| los enlaces y accesos directos a carpetas no se copian.
it is already in the mods folder (or contains it). ||| ya está en la carpeta de mods (o la contiene).
it is larger than 4 GB. ||| pesa más de 4 GB.
the folder has more than 20,000 files. ||| la carpeta tiene más de 20.000 archivos.
the folder is larger than 4 GB. ||| la carpeta pesa más de 4 GB.
Choose mod files to add ||| Elige los archivos de mod que añadir
All files ||| Todos los archivos
Choose mod folders to add ||| Elige las carpetas de mod que añadir
Mods cannot be added to this folder: ||| No se pueden añadir mods a esta carpeta:
These are already in the mods folder: ||| Estos ya están en la carpeta de mods:
Replace them? No keeps the old ones and adds the rest. ||| ¿Reemplazarlos? No conserva los antiguos y añade el resto.
Added to {0}: ||| Añadido a {0}:
Kept as they were: ||| Se dejaron como estaban:
Not added: ||| No añadido:
Running... ||| En ejecución...
Installed: ||| Instalado:
release ||| versión
Could not load the ReVIctory releases: ||| No se pudieron cargar las versiones de ReVIctory:
No releases with a victory.exe were found. ||| No se encontraron versiones con un victory.exe.
Choose a ReVIctory release to download: ||| Elige una versión de ReVIctory para descargar:
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe debe descargarse en la carpeta donde están los archivos del juego y su exe (la carpeta que contiene game_scarlett_master.exe).
Next, choose the game's exe. ||| A continuación, elige el exe del juego.
Choose the game exe (game_scarlett_master.exe) ||| Elige el exe del juego (game_scarlett_master.exe)
Downloading victory.exe... ||| Descargando victory.exe...
The newest release has no victory.exe. ||| La versión más reciente no tiene victory.exe.
Latest release: ||| Última versión:
Click Install to download it. ||| Haz clic en Instalar para descargarla.
Click Install to update. ||| Haz clic en Instalar para actualizar.
The game exe chosen at install was not found. Click Install and choose it again. ||| No se encontró el exe del juego elegido al instalar. Haz clic en Instalar y elígelo de nuevo.
victory.exe exited with code {0}. ||| victory.exe terminó con el código {0}.
Stopped. ||| Detenido.
Installed for: ||| Instalado para:
the newest release has no worldsmith.dll. ||| la versión más reciente no tiene worldsmith.dll.
Could not read the World Smith Trainer VI release page: ||| No se pudo leer la página de versiones de World Smith Trainer VI:
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| ¿Eliminar worldsmith.dll de: {0}? Los demás mods no se tocan.
Could not delete everything: ||| No se pudo eliminar todo:
Victory-based runners ||| Runners basados en Victory
Install worldsmith.dll into: ||| Instalar worldsmith.dll en:
Downloading worldsmith.dll... ||| Descargando worldsmith.dll...
Could not install World Smith Trainer VI: ||| No se pudo instalar World Smith Trainer VI:
Appearance ||| Apariencia
Save appearance ||| Guardar apariencia
Appearance saved. ||| Apariencia guardada.
Startup, window and tray ||| Inicio, ventana y bandeja
Startup ||| Inicio
Start SimpLoaderVI with Windows ||| Iniciar SimpLoaderVI con Windows
Starts when you sign in to Windows (this Windows account only). ||| Se inicia al iniciar sesión en Windows (solo esta cuenta de Windows).
Start minimized to the tray ||| Iniciar minimizado en la bandeja
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Cuando Windows inicia SimpLoaderVI, se abre solo como icono de la bandeja. Haz clic en el icono para abrirlo.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows inicia un SimpLoaderVI de otra carpeta. Desactiva y activa el interruptor para usar esta copia.
Window and tray ||| Ventana y bandeja
Minimize to the tray ||| Minimizar a la bandeja
Minimizing hides the window; click the tray icon to open it again. ||| Minimizar oculta la ventana; haz clic en el icono de la bandeja para volver a abrirla.
Close to the tray (use Exit to quit) ||| Cerrar a la bandeja (usa Salir para cerrar)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| El botón de cerrar de la ventana la oculta. Haz clic derecho en el icono de la bandeja y elige Salir para cerrar.
Show SimpLoaderVI on the taskbar ||| Mostrar SimpLoaderVI en la barra de tareas
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Si está desactivado, solo se muestra el icono de la bandeja y minimizar siempre va a la bandeja.
Ask before exiting ||| Preguntar antes de salir
SimpLoaderVI always asks when a game, loader or download is still running. ||| SimpLoaderVI siempre pregunta cuando un juego, loader o descarga sigue en marcha.
Remember window size and position ||| Recordar tamaño y posición de la ventana
Opens where you left it, on a screen that is still connected. ||| Se abre donde la dejaste, en una pantalla que siga conectada.
Show tray notifications ||| Mostrar notificaciones de la bandeja
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Un aviso la primera vez que la ventana se oculta en la bandeja, y una nota cuando se encuentra una actualización mientras está oculta.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Solo se ejecuta un SimpLoaderVI a la vez: abrirlo de nuevo trae al frente el que ya está abierto. Un clic en el icono de la bandeja lo abre u oculta.
Exit SimpLoaderVI? ||| ¿Salir de SimpLoaderVI?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI sigue en marcha en la bandeja. Haz clic en su icono para abrirlo, o clic derecho para Salir.
Could not change starting with Windows: ||| No se pudo cambiar el inicio con Windows:
Saved. ||| Guardado.
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI se inicia con Windows, en la bandeja.
SimpLoaderVI starts with Windows. ||| SimpLoaderVI se inicia con Windows.
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI no se inicia con Windows.
SimpLoaderVI {0} is available. Open Settings to update. ||| SimpLoaderVI {0} está disponible. Abre Ajustes para actualizar.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| Se ejecuta junto al juego. Instalar descarga victory.exe en la carpeta del juego de Ajustes. ReVIctory Launcher lo inicia solo; Launch With Arguments lo inicia con el exe del juego. Su salida está en la pestaña ReVIctory del panel Actividad.
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Elige un victory.exe que hayas colocado tú. Su versión se busca por su SHA-256; si no, se muestra como desconocida.
Delete victory.exe in folder ||| Borrar victory.exe de la carpeta
Deletes the victory.exe in the game folder. ||| Borra el victory.exe de la carpeta del juego.
Delete everything about ReVIctory ||| Borrar todo lo de ReVIctory
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| Borra victory.exe y la carpeta revictory de %LOCALAPPDATA% (ajustes, caché y partidas).
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| Inicia victory.exe run <Game Exe> --execute, con el exe del juego de Ajustes.
Starts victory.exe on its own, with no arguments. ||| Inicia victory.exe solo, sin argumentos.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Primero configura la carpeta del juego en Ajustes. victory.exe se descarga en ella.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments necesita el exe del juego. Configúralo en Ajustes (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| Espera a que victory.exe termine.
Choose the victory.exe you added yourself ||| Elige el victory.exe que añadiste tú
The file must be victory.exe. ||| El archivo debe ser victory.exe.
Checking victory.exe against all releases... ||| Comprobando victory.exe con todas las versiones...
Stop the game before deleting victory.exe. ||| Detén el juego antes de borrar victory.exe.
There is no victory.exe to delete yet. Install it first. ||| Aún no hay victory.exe que borrar. Instálalo primero.
Delete victory.exe from {0}? ||| ¿Borrar victory.exe de {0}?
Your game files stay. Install it again from the Install menu. ||| Tus archivos del juego se quedan. Vuelve a instalarlo desde el menú Instalar.
Could not delete victory.exe: ||| No se pudo borrar victory.exe:
Stop the game before deleting ReVIctory. ||| Detén el juego antes de borrar ReVIctory.
There is nothing to delete yet. Install it first. ||| Aún no hay nada que borrar. Instálalo primero.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| La carpeta de ReVIctory {0} no se puede borrar desde aquí: {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| Esto borra para siempre victory.exe y toda la carpeta {0}, con sus ajustes, caché y partidas. No se puede deshacer. ¿Continuar?
Could not delete everything about ReVIctory: ||| No se pudo borrar todo lo de ReVIctory:
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| Los ajustes de la propia ventana de ReVIctory, guardados en launcher.txt y overlay.txt en %LOCALAPPDATA%\revictory (solo se cambian estos; el resto de cada archivo se queda igual). ReVIctory Launcher los usa en su próximo inicio; Launch With Arguments no.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Para cambiar estos ajustes, instala ReVIctory e inícialo una vez con ReVIctory Launcher. Entonces se crea su archivo de ajustes.
Open launcher.txt ||| Abrir launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| La partida que carga este runner: tus propias partidas o una instalada con Auto Save. Cargar partida la pone en la carpeta de partidas; tus propias partidas se conservan y las actuales se respaldan antes.
Load save ||| Cargar partida
ReVIctory saves folder ||| Carpeta de partidas de ReVIctory
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Se encuentra automáticamente: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, o save-profiles\<NAME> para el perfil de partidas con el que inicia ReVIctory. Si hay más de un título, puedes elegir cuál usar.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| El perfil de partidas con el que inicia ReVIctory: Default (tus propias partidas), un perfil creado en ReVIctory o una partida instalada con Auto Save (se convierte en un perfil). No se sobrescribe nada.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| Partidas listas de la carpeta saves de github.com/isaac-btw/AmericasLauncher. Instalar partida seleccionada pone la elegida en Darner, los runners basados en Victory o ReVIctory (como un perfil de partidas propio). Tus partidas actuales se respaldan antes de cada instalación (se conservan las 5 más recientes), así que puedes elegir una para restaurar. Las partidas instaladas se conservan, así que cada tarjeta de partidas puede volver a cargar una como partida predeterminada.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Para Darner, los runners basados en Victory y ReVIctory. Instalar y Actualizar ponen worldsmith.dll en las carpetas de mods que elijas; los demás mods no se tocan.
ReVIctory mods folder ||| Carpeta de mods de ReVIctory
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. El launcher la crea si falta. La carpeta no se puede cambiar aquí.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Copia los archivos de mods que elijas (.dll y similares) en la carpeta de mods de ReVIctory.
Copies a mod's folder into ReVIctory's mods folder. ||| Copia la carpeta de un mod en la carpeta de mods de ReVIctory.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| Borra todo lo que hay dentro de la carpeta de mods de ReVIctory. La carpeta se queda.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| Se convierte en un perfil de partidas propio en ReVIctory, usado en su próximo inicio. Las partidas propias de ReVIctory se quedan igual.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| ReVIctory ya tiene un perfil de partidas llamado {0}. ¿Reemplazarlo por esta partida? Antes se respalda. No lo usa tal como está.
Settings saved to ||| Ajustes guardados en
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt aún no existe. Inicia ReVIctory una vez con ReVIctory Launcher: crea el archivo.
installed save ||| partida instalada
Start {0} once first, so its saves folder is created. ||| Inicia {0} una vez primero para que se cree su carpeta de partidas.
Loading the save failed: ||| No se pudo cargar la partida:
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| No se guardó ninguna copia de tus propias partidas, así que no hay nada que recuperar. Restaurar partidas anteriores muestra todas las copias.
Bring your own saves back into {0}? ||| ¿Volver a poner tus propias partidas en {0}?
The saves there now are backed up first, so you can restore them later. ||| Las partidas que hay ahora se respaldan antes, así que puedes restaurarlas después.
This save is no longer kept. Install it again from the Auto Save list. ||| Esta partida ya no se conserva. Instálala de nuevo desde la lista de Auto Save.
Load "{0}" into {1}? ||| ¿Cargar "{0}" en {1}?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| Tus propias partidas se conservan, así que puedes recuperarlas aquí. Las partidas que hay ahora se respaldan antes.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| ReVIctory iniciará con el perfil de partidas {0} la próxima vez. Si su ventana está abierta, ciérrala antes.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Aún no hay carpeta de partidas. Ejecuta ReVIctory una vez; la carpeta se crea automáticamente.
{0} already loads this save. ||| {0} ya carga esta partida.
Default (your own saves) ||| Default (tus propias partidas)
Your own saves ||| Tus propias partidas
{0} now loads {1}. ||| {0} ahora carga {1}.
{0} loads your own saves again. ||| {0} vuelve a cargar tus propias partidas.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Guardado. ReVIctory se está ejecutando: ciérralo y vuelve a iniciarlo con ReVIctory Launcher.
Saved. ReVIctory Launcher uses them at its next start. ||| Guardado. ReVIctory Launcher los usa en su próximo inicio.
Default save ||| Partida predeterminada
Loading a save ||| Cargar una partida
Output resolution ||| Resolución de salida
The size of the picture the game makes. Native uses your main monitor's size. ||| El tamaño de la imagen que crea el juego. Nativa usa el tamaño de tu monitor principal.
Frame cap ||| Límite de fotogramas
The highest frame rate the game runs at. ||| La tasa de fotogramas más alta a la que funciona el juego.
Series S mode ||| Modo Series S
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Ejecuta el juego como una Xbox Series S: 1920×1080 como máximo y ajustes más ligeros. Para tarjetas con 8 GB de memoria o menos.
Ultrawide (Hor+) ||| Ultrapanorámico (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| Muestra más por los lados en una pantalla ancha en lugar de estirar la imagen.
Runs the game in a window without borders that fills the screen. ||| Ejecuta el juego en una ventana sin bordes que llena la pantalla.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Construye el trazado de rayos que usa el juego. Más lento y necesita más memoria de la tarjeta.
PC quality ||| Calidad de PC
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Sombras, niebla, agua y detalle más ligeros que en la consola, para más fotogramas.
Upscaler ||| Escalador
AMD FSR upscaling. Off keeps the game's own upscaler. ||| Escalado AMD FSR. Desactivado mantiene el escalador propio del juego.
FSR version ||| Versión de FSR
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4 se ve mejor en las tarjetas que lo ofrecen. FSR 3.1 funciona en más tarjetas.
FSR frame generation ||| Generación de fotogramas FSR
Adds generated frames between the game's own for a smoother picture. ||| Añade fotogramas generados entre los del juego para una imagen más fluida.
Use FSR 3.1 frame generation ||| Usar la generación de fotogramas de FSR 3.1
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| Generación de fotogramas con FSR 3.1 aunque se ofrezca la de FSR 4.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| Escalado NVIDIA DLSS en lugar de FSR. Solo tarjetas NVIDIA.
DLSS frame generation ||| Generación de fotogramas DLSS
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| Generación de fotogramas NVIDIA DLSS. Desactivado usa la de AMD FSR. Solo tarjetas NVIDIA.
NVIDIA compatibility mode ||| Modo de compatibilidad NVIDIA
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| Ajustes que necesitan las tarjetas NVIDIA. ReVIctory lo activa solo cuando encuentra una tarjeta NVIDIA.
Worker threads ||| Hilos de trabajo
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| En cuántos hilos de CPU se reparte el trabajo del juego. Automático se ajusta a tu CPU.
In-place memory ||| Memoria en el sitio
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Mantiene la memoria del juego en su sitio en lugar de copiarla. Ventanas + búferes es más rápido pero puede fallar en algunas tarjetas.
GPU (exact name) ||| GPU (nombre exacto)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Qué tarjeta gráfica ejecuta el juego en un PC con más de una. Vacío deja que Windows elija.
Fast path ||| Ruta rápida
ReVIctory's faster ways of sending work to the card. ||| Las formas más rápidas de ReVIctory de enviar trabajo a la tarjeta.
Faster streaming ||| Streaming más rápido
Loads the world's textures sooner. ||| Carga antes las texturas del mundo.
Soft pages ||| Páginas flexibles
Lets the game's memory grow as it needs it. ||| Deja que la memoria del juego crezca según la necesite.
GPU optimizations ||| Optimizaciones de GPU
Faster shaders and fewer waits on the card. ||| Shaders más rápidos y menos esperas en la tarjeta.
Other ||| Otros
Button prompts ||| Indicaciones de botones
Which buttons the game shows in its hints. ||| Qué botones muestra el juego en sus indicaciones.
Extra settings ||| Ajustes extra
NAME=value settings with ; between them. They go over all the others. For testing. ||| Ajustes NOMBRE=valor separados por ;. Se aplican por encima de todos los demás. Para pruebas.
Skip intro movie ||| Saltar el vídeo de inicio
Skips the game's startup movie. Cutscenes still play. ||| Salta el vídeo de inicio del juego. Las escenas siguen reproduciéndose.
Prepare before each start ||| Preparar antes de cada inicio
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Traduce los shaders y calienta las pipelines del juego antes de cada inicio. Tarda más en iniciar, menos tirones.
Write a log ||| Escribir un registro
Writes the play log in the logs folder. ||| Escribe el registro de juego en la carpeta logs.
3840×2160 (4K, default) ||| 3840×2160 (4K, predeterminado)
Native (monitor) ||| Nativa (monitor)
Uncapped ||| Sin límite
Game's own upscaler ||| Escalador propio del juego
Quality (1440p to 4K) ||| Calidad (1440p a 4K)
Balanced (1270p to 4K) ||| Equilibrado (1270p a 4K)
Performance (1080p to 4K) ||| Rendimiento (1080p a 4K)
Ultra Performance (720p to 4K) ||| Ultrarrendimiento (720p a 4K)
Native (100% native AA) ||| Nativa (AA nativo al 100%)
Windows + buffers ||| Ventanas + búferes
Xbox (default) ||| Xbox (predeterminado)
Off (FSR) ||| Desactivado (FSR)
Series S mode outputs 1920×1080 at most. ||| El modo Series S da como máximo 1920×1080.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, predeterminado)
{0} (1920×1080 on Series S) ||| {0} (1920×1080 en Series S)
Native ||| Nativa
Autosave ||| Autoguardado
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| Se hizo una copia de tus partidas y se cargó la partida editada en Save Garage en {0}.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Elige la partida que quieres editar. La compatibilidad de Save Garage con partidas de PC es experimental: conserva la copia que hace SimpLoaderVI al cargar la partida editada.
Could not install Save Garage: ||| No se pudo instalar Save Garage:
Could not open the saves in Save Garage: ||| No se pudieron abrir las partidas en Save Garage:
Could not remove Save Garage: ||| No se pudo quitar Save Garage:
Could not start Save Garage: ||| No se pudo iniciar Save Garage:
Downloading Save Garage... ||| Descargando Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Descarga el Save Garage más reciente para Windows y comprueba su firma y su suma de verificación antes de descomprimirlo.
Edit in Save Garage ||| Editar en Save Garage
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Experimental. Pasa estas partidas a Save Garage, te deja elegir una y la abre en el editor en tu navegador. Tus partidas no cambian.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Experimental. Trae a este runner la partida que editaste y guardaste en Save Garage. Antes se hace una copia de tus partidas actuales.
GitHub's checksum of the package differs from the signed one. ||| la suma de verificación de GitHub del paquete no coincide con la firmada.
Handing the saves to Save Garage... ||| Pasando las partidas a Save Garage...
Installed: version {0}. ||| Instalado: versión {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Se convierte en un nuevo perfil de partidas de ReVIctory, {0}, que se usa en el próximo inicio. El perfil de origen no cambia.
Load edited save ||| Cargar partida editada
Load the save edited in Save Garage ({0}) into {1}? ||| ¿Cargar la partida editada en Save Garage ({0}) en {1}?
Loading the edited save failed: ||| No se pudo cargar la partida editada:
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| Ahora no hay en Save Garage ninguna partida enviada desde aquí. Vuelve a pulsar Editar en Save Garage.
Not installed. ||| No instalado.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Solo se incluyen los cambios que guardaste en Save Garage. Experimental: Save Garage aún no se ha probado con partidas de PC.
Open Save Garage ||| Abrir Save Garage
Open in Save Garage ||| Abrir en Save Garage
Open in it: {0} ({1}). ||| Abierta en él: {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Primero pulsa Editar en Save Garage en la tarjeta de {0}, edita allí la partida y pulsa Guardar en Save Garage. Después vuelve aquí.
Project page ||| Página del proyecto
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| ¿Quitar Save Garage de SimpLoaderVI? Solo se elimina su carpeta de programa:
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Sus propias partidas, descargas y copias en %LOCALAPPDATA%\SaveGarage se conservan.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Quita la carpeta de programa de Save Garage. Sus propias partidas y copias en %LOCALAPPDATA%\SaveGarage se conservan.
Running. ||| En ejecución.
Save Garage (experimental) ||| Save Garage (experimental)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| Save Garage, de NotHGM, edita partidas del modo historia de GTA VI: dinero, munición, armas, el garaje, la lista del 100 % y más. Es un programa aparte: Instalar descarga su paquete oficial para Windows (unos 30 MB) y antes lo comprueba con las sumas de verificación firmadas de la versión. Usa Editar en Save Garage en una tarjeta de partidas de arriba para abrir en él las partidas de ese runner. Su compatibilidad con partidas de PC es experimental y aún no se ha probado, así que conserva tus copias.
Save Garage did not make the edited save. ||| Save Garage no creó la partida editada.
Save Garage did not start. ||| Save Garage no se inició.
Save Garage found no story save it can open in these saves. ||| Save Garage no encontró en estas partidas ninguna partida de historia que pueda abrir.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage aún no está instalado. Primero pulsa Instalar en la tarjeta de Save Garage.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage está en ejecución. ¿Detenerlo para actualizar? Se pierden los cambios que no hayas guardado allí.
Save Garage is up to date ({0}). ||| Save Garage está actualizado ({0}).
Save Garage's folder is a link, so it is not started. ||| La carpeta de Save Garage es un enlace, así que no se inicia.
Starting Save Garage... ||| Iniciando Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| Inicia Save Garage solo en este equipo y lo abre en tu navegador.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Detiene el Save Garage que inició esta aplicación. También se detiene al cerrar SimpLoaderVI.
The edited save is too large. ||| La partida editada es demasiado grande.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Antes se hace una copia de las partidas que hay ahora, para que puedas recuperarlas con Restaurar partidas anteriores.
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| Las partidas de {0} cambiaron después de abrirse en Save Garage, probablemente porque el juego guardó. Cargar la partida editada también sustituye esas partidas más nuevas (antes se copian). ¿Cargarla de todos modos?
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} aún no tiene partidas. Juega hasta que el juego guarde una vez y vuelve a intentarlo.
Uninstall ||| Desinstalar
untitled ||| sin título
the newest release has no plain version number. ||| la versión más reciente no tiene un número de versión normal.
the newest release has no signed Windows package. ||| la versión más reciente no tiene un paquete firmado para Windows.
the signed list does not name the Windows package. ||| la lista firmada no incluye el paquete para Windows.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| Hay otra partida abierta en Save Garage. ¿Cerrarla y abrir esta? Se pierden los cambios no guardados allí.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage necesita su archivo de claves para abrir estas partidas. En la página de Save Garage que se abre ahora, elige Download the key file (o Load the file myself) y vuelve a pulsar Editar en Save Garage.
■  Stop Game ||| ■  Detener juego
Open Release ||| Abrir versión
Loader exited with code {0}. Programs it started separately may still be running. ||| El loader terminó con el código {0}. Los programas que inició por separado pueden seguir en ejecución.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Las versiones nuevas se publican como descargas de versión.
{0} could not be loaded from this build, so headings use the interface font. ||| No se pudo cargar {0} en esta compilación, así que los títulos usan la fuente de la interfaz.
FSR 4 (experimental) ||| FSR 4 (experimental)
Save Garage could not finish: ||| Save Garage no pudo terminar:
Arguments cannot contain & | < > ^ or line breaks. ||| Los argumentos no pueden contener & | < > ^ ni saltos de línea.
A quote (") is not closed. ||| Hay una comilla (") sin cerrar.
Too long (the limit is 4,096 characters). ||| Demasiado largo (el límite es de 4096 caracteres).
Standalone program. Opens its repository on git.gtahub.st. ||| Programa independiente. Abre su repositorio en git.gtahub.st.
Open site ↗ ||| Abrir sitio ↗
Screen effects ||| Efectos de pantalla
Vignette ||| Viñeta
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| La viñeta propia de la imagen. Desactivado la quita. Activado es la del juego. Requiere reiniciar.
Aim and speed vignette ||| Viñeta al apuntar y a velocidad
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| La viñeta más oscura al apuntar o moverse rápido. Desactivado la quita; la medición de exposición se queda como está en esos momentos. Activado es la del juego. Requiere reiniciar.
Dark screen edges ||| Bordes de pantalla oscuros
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| El oscurecimiento arriba, abajo y a los lados. Desactivado lo quita. Activado es el del juego. Requiere reiniciar.
Screen overlay ||| Superposición de pantalla
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| La textura a pantalla completa sobre la imagen. Desactivado la quita. Activado es la del juego. Requiere reiniciar.
Lens flare ||| Destello de lente
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Destello de lente. Desactivado lo quita. Modifica el ejecutable 1.0.2.1; otras versiones no se tocan. Activado es el del juego. Requiere reiniciar.
Depth of field ||| Profundidad de campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| El desenfoque de lo que está más cerca o más lejos que el foco. Desactivado lo quita. Activado es el del juego. Requiere reiniciar.
ASPECT RATIO (Series X 1440p picture) ||| RELACIÓN DE ASPECTO (imagen 1440p de Series X)
Change folder ||| Cambiar carpeta
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Elige la carpeta donde está darner.exe (la carpeta con el exe del juego). No se descarga nada.
No darner.exe is in that folder yet. Click Install to download it there. ||| Todavía no hay ningún darner.exe en esa carpeta. Haz clic en Instalar para descargarlo allí.
A file did not unpack completely: ||| Un archivo no se descomprimió por completo:
Installing {0} ||| Instalando {0}
Updating {0} ||| Actualizando {0}
kept ||| conservada
That backup is kept: it is never removed automatically. ||| Esa copia se conserva: nunca se elimina automáticamente.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Esa copia ya no se conserva: se eliminará cuando sea antigua, como las demás.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| La actualización de SimpLoaderVI v{0} a v{1} no terminó, así que hay archivos de ambas versiones. ¿Restaurar v{0} ahora y reiniciar?
The zip has a suspicious compression ratio: ||| El zip tiene una tasa de compresión sospechosa:
The zip has no vicex.dll. ||| El zip no contiene vicex.dll.
The zip has too many entries. ||| El zip tiene demasiadas entradas.
The zip holds a link: ||| El zip contiene un enlace:
The zip is too large once unpacked. ||| El zip es demasiado grande una vez descomprimido.
Unsafe path in the zip: ||| Ruta no segura en el zip:
Restore failed: ||| La restauración falló:
{0} finished. ||| {0} terminó.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0} no terminó. Abre SimpLoaderVI para ver por qué.
Copy support info ||| Copiar información de soporte
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Copia las versiones y lo que está instalado para un informe de error. No incluye nombres, carpetas ni partidas.
Support info copied. Paste it into your bug report. ||| Información de soporte copiada. Pégala en tu informe de error.
The clipboard is busy. Try again. ||| El portapapeles está ocupado. Inténtalo de nuevo.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Elige la copia que quieres recuperar. Antes se hace una copia de tus partidas actuales, así que puedes deshacerlo. Conservar o dejar de conservar marca una copia para que nunca se elimine automáticamente.
Keep or stop keeping ||| Conservar o dejar de conservar
The original backup is always kept. ||| La copia original se conserva siempre.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {0} de la versión {1} no es el mismo archivo que cuando se descargó antes, así que no se instaló. Puede que la versión se haya reemplazado: revisa su página de versiones.
Saves folder ||| Carpeta de partidas
Copy saves ||| Copiar partidas
COPY SAVES TO ANOTHER RUNNER ||| COPIAR PARTIDAS A OTRO RUNNER
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| De quién son las partidas que muestra esta tarjeta: Darner, los runners basados en Victory (comparten una carpeta de partidas) o ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| De quién son los mods que muestra esta tarjeta: Darner, los runners basados en Victory (comparten una carpeta de mods) o ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| El runner que recibe una copia de estas partidas, para que tu progreso pase a él.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Copia las partidas de arriba en el runner elegido. Antes se hace una copia de seguridad de sus propias partidas, así que puedes restaurarlas. Estas partidas no cambian.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Copia los archivos de mods que elijas (.dll y similares) en la carpeta de mods de este runner.
Copies a mod's folder into this runner's mods folder. ||| Copia la carpeta de un mod en la carpeta de mods de este runner.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Elimina todos los mods de este runner, también los desactivados. La carpeta de mods se queda.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Desmarca un mod para desactivarlo: pasa a la carpeta mods.disabled junto a la carpeta de mods, así el runner no lo carga. Márcalo para volver a activarlo. También puedes soltar archivos y carpetas de mods en esta tarjeta para añadirlos; los originales se quedan donde están.
{0} has no saves to copy yet. ||| {0} todavía no tiene partidas que copiar.
the {0} save profile of ReVIctory ||| el perfil de partidas {0} de ReVIctory
Copy the saves of {0} into {1}? ||| ¿Copiar las partidas de {0} en {1}?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| Se copiaron las partidas de {0} en {1}. Las partidas que había tienen copia de seguridad.
Copying the saves failed: ||| No se pudieron copiar las partidas:
There is already a mod called {0} in {1}. Remove one of them first. ||| Ya hay un mod llamado {0} en {1}. Quita uno de los dos primero.
On: the runner loads it. Untick to turn it off. ||| Activado: el runner lo carga. Desmárcalo para desactivarlo.
Off: kept in mods.disabled. Tick to turn it on. ||| Desactivado: se guarda en mods.disabled. Márcalo para activarlo.
Mods: {0} on, {1} off. ||| Mods: {0} activados, {1} desactivados.
The first {0} are listed. ||| Se muestran los primeros {0}.
The mod could not be moved: ||| No se pudo mover el mod:
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| ¿Eliminar para siempre todos los mods de {0}, también los desactivados? No se puede deshacer.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| Partidas listas de la carpeta saves de github.com/isaac-btw/AmericasLauncher. Instalar partida seleccionada pone la elegida en Darner, los runners basados en Victory o ReVIctory (como un perfil de partidas propio). Tus partidas actuales se respaldan antes de cada instalación (se conservan las 5 más recientes), así que puedes elegir una para restaurar. Las partidas instaladas se conservan, así que la tarjeta de partidas puede volver a cargar una como partida predeterminada de un runner.
Move your settings ||| Llevar tus ajustes
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Exportar guarda tus ajustes, opciones de inicio y loaders en un archivo, para un PC nuevo o para compartir tu configuración. No incluye partidas, mods ni descargas. Importar los aplica; las carpetas que no existen en este PC se quedan como están.
Export settings... ||| Exportar ajustes...
Import settings... ||| Importar ajustes...
Export settings ||| Exportar ajustes
Import settings ||| Importar ajustes
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Guarda tus ajustes, opciones de inicio y loaders en un archivo .zip. Contiene las carpetas que elegiste, que pueden incluir tu nombre de usuario de Windows: revísalo antes de compartirlo.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Aplica los ajustes, opciones de inicio y loaders de un archivo exportado y luego reinicia SimpLoaderVI.
SimpLoaderVI settings ||| Ajustes de SimpLoaderVI
Settings exported to {0}. ||| Ajustes exportados a {0}.
The settings could not be exported: ||| No se pudieron exportar los ajustes:
The settings could not be imported: ||| No se pudieron importar los ajustes:
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| ¿Aplicar los ajustes, opciones de inicio y loaders de este archivo? SimpLoaderVI se reinicia para usarlos.
Loaders in the file: {0}. ||| Loaders en el archivo: {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| {0} apuntan a un programa que no está en este PC; corrígelos en la página Loaders.
These folders are not on this PC, so the ones set here stay: ||| Estas carpetas no están en este PC, así que se mantienen las de aquí:
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Ajustes importados. Cierra y vuelve a abrir SimpLoaderVI para usarlos todos.
Launch from the tray menu ||| Iniciar desde el menú de la bandeja
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Añade Iniciar y el nombre del runner al menú del clic derecho del icono de la bandeja, para iniciarlo sin abrir la ventana.
The tray menu launches nothing. ||| El menú de la bandeja no inicia nada.
Right-click the tray icon and choose Launch {0}. ||| Haz clic derecho en el icono de la bandeja y elige Iniciar {0}.
Launch {0} ||| Iniciar {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} aún no está instalado: instálalo aquí y luego el menú de la bandeja podrá iniciarlo.
Other runners ||| Otros runners
Other runners: Custom Runners and the runners built from source ||| Otros runners: runners personalizados y los que se compilan desde el código fuente
YOUR GAME ||| TU JUEGO
Restore previous build ||| Restaurar la compilación anterior
Show more ||| Mostrar más
Show less ||| Mostrar menos
Shows the notes of the last five versions ||| Muestra las notas de las últimas cinco versiones
Shows only the newest version's notes ||| Muestra solo las notas de la versión más reciente
Full release history on GitHub ||| Historial completo de versiones en GitHub
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Antes Nvidia - VIctory: ahora se llama Darner, pero funciona igual. Va mejor con Nvidia. Instalar descarga el darner.exe más reciente de las versiones de Darner en git.gtahub.st; Iniciar juego lo inicia; su salida aparece en la pestaña Darner del panel Actividad.
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Abre el panel Actividad con la salida de ReVIctory (Ctrl+J).
Use ||| Usar
Puts this preset's arguments and variables in the boxes below ||| Pone los argumentos y variables de este preajuste en los campos de abajo
Save as preset… ||| Guardar como preajuste…
Saves the selected runner's arguments and variables under a name ||| Guarda con un nombre los argumentos y variables del ejecutor seleccionado
Deletes this preset ||| Elimina este preajuste
Clean build files ||| Limpiar archivos de compilación
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Elimina los archivos que quedan de la compilación. El runner sigue funcionando; su próxima compilación tarda más.
Delete previous build ||| Eliminar la compilación anterior
Deletes the build kept for Restore previous build. ||| Elimina la compilación guardada para Restaurar la compilación anterior.
Back up saves before updates ||| Copia de seguridad de partidas antes de actualizar
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Antes de actualizar un runner, sus partidas se copian a una copia de seguridad y la copia se comprueba. Si la copia falla, la actualización se detiene.
Drag to resize ||| Arrastra para cambiar el tamaño
Report a problem ||| Informar de un problema
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Abre una incidencia en GitHub con este registro. Los datos personales se ocultan y ves todo antes de enviarlo.
Open in its own window ||| Abrir en su propia ventana
Dock ||| Acoplar
Put the Activity panel back in the main window ||| Devuelve el panel Actividad a la ventana principal
Using the preset {0}. ||| Usando el preajuste {0}.
Save as preset ||| Guardar como preajuste
Preset name ||| Nombre del preajuste
A preset name can be at most {0} characters. ||| El nombre de un preajuste puede tener como máximo {0} caracteres.
Replace the preset {0}? ||| ¿Reemplazar el preajuste {0}?
A runner can have at most {0} presets. Delete one first. ||| Un runner puede tener como máximo {0} preajustes. Elimina uno primero.
Saved the preset {0}. ||| Preajuste {0} guardado.
Delete the preset {0}? ||| ¿Eliminar el preajuste {0}?
Deleted the preset {0}. ||| Preajuste {0} eliminado.
Before the first install ||| Antes de la primera instalación
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} lo hacen otras personas, no SimpLoaderVI. Se descarga de:
Nobody here checks its code. Install it only if you trust where it comes from. ||| Nadie aquí revisa su código. Instálalo solo si confías en su origen.
Install {0}? ||| ¿Instalar {0}?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Copia de seguridad: aún no hay partidas que copiar.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Partidas copiadas y comprobadas antes de la actualización ({0} título(s)). Restáuralas desde la página Partidas.
The saves could not be backed up, so the update was stopped: ||| No se pudo hacer copia de las partidas, así que se detuvo la actualización:
The saves could not be backed up, so {0} was not updated. ||| No se pudo hacer copia de las partidas, así que {0} no se actualizó.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Si sigue pasando, usa Informar de un problema arriba del panel Actividad. Verás todo antes de que se envíe nada.
Open GitHub issue ||| Abrir incidencia en GitHub
Copy ||| Copiar
The browser could not be opened. Use Copy and paste the text into a new issue. ||| No se pudo abrir el navegador. Usa Copiar y pega el texto en una nueva incidencia.
Copied ||| Copiado
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Esto abre una nueva incidencia en GitHub con el texto de abajo. Se ocultan carpetas, nombres de usuario y de equipo, direcciones MAC e ID de Steam. No se envía nada hasta que pulses Submit en GitHub, y antes puedes cambiar el texto allí.
Build files ||| Archivos de compilación
No previous build ||| Sin compilación anterior
Previous build ||| Compilación anterior
Delete {0}'s build files? ||| ¿Eliminar los archivos de compilación de {0}?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| El runner sigue funcionando. Su próxima actualización o compilación tarda más, porque se vuelven a crear.
Could not delete {0}'s build files: {1} ||| No se pudieron eliminar los archivos de compilación de {0}: {1}
Could not delete {0}'s previous build: {1} ||| No se pudo eliminar la compilación anterior de {0}: {1}
{0}'s previous build ||| la compilación anterior de {0}
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Vuelve a la compilación anterior a la última actualización. La compilación actual se guarda, así que se puede deshacer de la misma forma.
Go back to {0}'s previous build? ||| ¿Volver a la compilación anterior de {0}?
The current build is kept in its place, so this can be undone the same way. ||| La compilación actual se guarda en su lugar, así que se puede deshacer de la misma forma.
Could not restore {0}'s previous build: {1} ||| No se pudo restaurar la compilación anterior de {0}: {1}
{0}: the previous build is back in use. ||| {0}: se vuelve a usar la compilación anterior.
PRESETS ||| PREAJUSTES
""";
}
