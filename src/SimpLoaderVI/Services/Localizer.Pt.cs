// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Brazilian Portuguese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PtData = """
# ---- sidebar and window
- New Update available ||| - Nova atualização disponível
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Fechar
Github Page ||| Página do GitHub
Home ||| Início
Launch ||| Iniciar
Save ||| Salvar
Mods ||| Mods
Port Status ||| Status do port
Runners ||| Runners
Settings ||| Configurações
Language ||| Idioma
A new launcher update is available ||| Há uma nova atualização do launcher disponível
Questions & Requests? ||| Perguntas e sugestões?
Click here ||| Clique aqui
# ---- launch page
Rename this runner ||| Renomear este runner
Launch options for this runner ||| Opções de inicialização deste runner
Runner Status ||| Status do runner
Please select a runner ||| Selecione um runner
Runner Settings ||| Configurações do runner
GPU: Off ||| GPU: desat.
Console: N/A ||| Console: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Escolha sua placa de vídeo (AMD, Nvidia ou desativada). Quando desativada, as configurações recomendadas ficam desativadas.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Clique para alternar entre Xbox Series X, Xbox Series S e NÃO para este runner.
↻  Update Source ||| ↻  Atualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Baixa ou atualiza o código-fonte do runner com o git. Nada é compilado nem executado.
Install / Update ||| Instalar / Atualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila o código-fonte já baixado. O código não é atualizado.
▶  Launch Game ||| ▶  Iniciar jogo
Emulator version: - ||| Versão do emulador: -
Emulator version: not installed ||| Versão do emulador: não instalado
Emulator version: unknown ||| Versão do emulador: desconhecida
Emulator version: {0} ||| Versão do emulador: {0}
Source: {0} · not built yet ||| Código: {0} · ainda não compilado
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| A pasta do jogo e o executável do jogo não foram selecionados. Selecione-os em Configurações.
Send ||| Enviar
Git is unavailable ||| O Git não está disponível
Downloaded, not built ||| Baixado, não compilado
Not installed ||| Não instalado
Checking for updates... ||| Verificando atualizações...
Source newer than build ||| Código mais novo que a compilação
Up to date ||| Em dia
New update available ||| Nova atualização disponível
Could not check for updates ||| Não foi possível verificar atualizações
Best with Both ||| Melhor com ambas
Best with AMD ||| Melhor com AMD
Best with Nvidia ||| Melhor com Nvidia
Best with Unknown ||| Melhor com: desconhecido
Custom GitHub Repository ||| Repositório do GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: o runner está instalado e em dia.
Red: Runner repository was deleted or is no longer working. ||| Vermelho: o repositório do runner foi excluído ou não funciona mais.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarelo: há código novo no repositório (Atualizar código), ou ele foi baixado mas ainda não compilado (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarelo: o runner está instalado, mas há uma atualização disponível.
Black: Runner is not built yet. ||| Preto: o runner ainda não foi compilado.
Black: Runner is not installed yet. ||| Preto: o runner ainda não foi instalado.
# ---- home
Welcome to Americas Launcher ||| Boas-vindas ao Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instale um runner, escolha suas configurações e inicie sua própria cópia do jogo. O launcher é gratuito e sempre será.
Quick Play ||| Jogo rápido
Start setup ||| Iniciar configuração
Check Update ||| Verificar atualização
Build ||| Compilar
Play ||| Jogar
Update ||| Atualizar
Quick Play settings ||| Configurações do jogo rápido
Change Settings ||| Alterar configurações
New Setup ||| Nova configuração
Delete Setup ||| Excluir configuração
Planned / Future Updates ||| Atualizações planejadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Mais idiomas serão adicionados ao launcher com o tempo (inglês, russo, espanhol, francês, turco, polonês, português e chinês simplificado já estão disponíveis).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  O runner Kelvaroq será adicionado. Ele ainda está sendo criado pelo próprio desenvolvedor e será adicionado aqui quando for publicado.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  As atualizações dos runners terão suporte, e o launcher será mantido em dia com elas.
Release Notes ||| Notas da versão
Buy me a coffee ||| Me pague um café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verificar atualização, Compilar e depois Jogar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configure uma vez: escolha um runner e suas configurações. Depois disso, é só Verificar atualização, Compilar e Jogar.
Darner has nothing to build: Update downloads darner.exe. ||| O Darner não tem nada para compilar: Atualizar baixa o darner.exe.
Setup saved. Press Check Update. ||| Configuração salva. Pressione Verificar atualização.
Checking... ||| Verificando...
darner.exe is not downloaded yet. Press Update. ||| O darner.exe ainda não foi baixado. Pressione Atualizar.
A new release is available ({0}). Press Update. ||| Há uma nova versão disponível ({0}). Pressione Atualizar.
A new release is available. Press Update. ||| Há uma nova versão disponível. Pressione Atualizar.
Up to date. ||| Em dia.
Not installed yet. Press Update to download it, then Build. ||| Ainda não instalado. Pressione Atualizar para baixar e depois Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este runner personalizado ainda não tem URL do GitHub. Use a engrenagem > Alterar configurações.
Could not read the latest release. ||| Não foi possível ler a versão mais recente.
Could not check (offline or git missing). ||| Não foi possível verificar (sem conexão ou falta o git).
Could not check: {0} ||| Não foi possível verificar: {0}
Rename runner ||| Renomear runner
Name for this Custom Runner: ||| Nome deste runner personalizado:
OK ||| OK
Cancel ||| Cancelar
Next ||| Avançar
1. Choose the runner for Quick Play: ||| 1. Escolha o runner do jogo rápido:
Darner: DLSS settings ||| Darner: configurações de DLSS
{0}: Custom Runner settings ||| {0}: configurações do runner personalizado
{0}: Recommended settings & Launch options ||| {0}: configurações recomendadas e opções de inicialização
Save and finish setup ||| Salvar e concluir a configuração
Save and close ||| Salvar e fechar
Enter the GitHub URL of this Custom Runner first. ||| Informe primeiro a URL do GitHub deste runner personalizado.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Excluir a configuração do jogo rápido? Os runners instalados e suas configurações são mantidos.
Start a new setup? It replaces the current one. ||| Iniciar uma nova configuração? Ela substitui a atual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antigo Nvidia - VIctory: agora se chama Darner, mas continua funcionando igual. Melhor com Nvidia. Instalar baixa o darner.exe mais recente das versões do Darner no git.gtahub.st; Jogar com Framegen o inicia e mostra o log dele abaixo.
1. Get the runner ||| 1. Obter o runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar a mais recente
Install old ||| Instalar uma antiga
Downloads the newest darner.exe. ||| Baixa o darner.exe mais recente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| "Instalar a mais recente" baixa o darner.exe mais recente. "Instalar uma antiga" permite escolher uma versão anterior. As duas perguntam onde salvar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Escolha uma versão anterior do darner.exe, caso a mais recente esteja com problema.
Install an older version ||| Instalar uma versão antiga
Choose a release of darner.exe to download: ||| Escolha uma versão do darner.exe para baixar:
Loading releases... ||| Carregando versões...
Could not load the releases: {0} ||| Não foi possível carregar as versões: {0}
No releases with a darner.exe were found. ||| Nenhuma versão com darner.exe foi encontrada.
{0}  (installed) ||| {0}  (instalada)
Checks whether the runner has a newer release. ||| Verifica se o runner tem uma versão mais recente.
2. Play ||| 2. Jogar
Play with Framegen ||| Jogar com Framegen
Starts the downloaded darner.exe. ||| Inicia o darner.exe baixado.
Stop ||| Parar
3. DLSS settings ||| 3. Configurações de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| As mesmas configurações do menu F1 do jogo, salvas em darner-settings.txt (só estas são alteradas; o resto do arquivo fica como está). Aplicam-se na próxima inicialização.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para alterar estas configurações, instale o runner Darner e execute o jogo uma vez. O arquivo de configurações é criado automaticamente ao executá-lo.
FRAME GEN TYPE ||| TIPO DE GERAÇÃO DE QUADROS
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGEM SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEM SERIES S (define o modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Um mod que não é deste projeto: geração de quadros DLSS em placas RTX 20 e 30.
FPS at the top ||| FPS no topo
Shows the frame rate at the top of the picture. ||| Mostra a taxa de quadros no topo da imagem.
Stats panel (F3) ||| Painel de estatísticas (F3)
The stats panel in the game. ||| O painel de estatísticas dentro do jogo.
Fullscreen (no border) ||| Tela cheia (sem bordas)
Mouse capture ||| Captura do mouse
Mouse and keyboard ||| Mouse e teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Joga com mouse e teclado (F1 > KEY BINDINGS no jogo altera as teclas).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Pré-carregar shaders (só na próxima inicialização)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Cria todos os shaders antes de o jogo iniciar: demora um pouco, talvez bastante. Feito uma vez, no próximo Jogar com Framegen.
Other settings ||| Outras configurações
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| O restante do menu F1 do jogo: ajustes de imagem, controles e opções de desempenho. Salvo com o mesmo botão Salvar.
Save settings ||| Salvar configurações
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Dica: dentro do jogo, pressione F1 para abrir o menu de configurações do próprio jogo (DLSS, geração de quadros, limite de FPS e mais).
Log ||| Log
Installed: {0} (release {1}) ||| Instalado: {0} (versão {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Ainda não instalado. Clique em Instalar.
Downloading darner.exe... ||| Baixando darner.exe...
Downloading darner.exe... {n0}% ||| Baixando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Baixando darner.exe... {n0} MB
Install failed: {0} ||| Falha na instalação: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Versão mais recente: {0}. A versão instalada é desconhecida: clique em Instalar para atualizar.
Up to date (release {0}). ||| Em dia (versão {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Há uma atualização disponível ({0} -> {1}). Clique em Instalar para atualizar.
Could not check (offline?). ||| Não foi possível verificar (sem conexão?).
Loaded from {0} ||| Carregado de {0}
Saved. Applies at the next start of darner.exe. ||| Salvo. Aplica-se na próxima inicialização do darner.exe.
Could not save: {0} ||| Não foi possível salvar: {0}
Choose the folder with your game files and exe ||| Escolha a pasta com os arquivos e o exe do jogo
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| O darner.exe precisa ser baixado na pasta onde estão os arquivos do jogo e o exe do jogo (a pasta que contém game_scarlett_master.exe).
Next, choose that folder. ||| Em seguida, escolha essa pasta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Padrões de mouse e teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas. Elas são salvas em bindings.ini em {0}.
Sensitivity ||| Sensibilidade
Move up ||| Mover para a frente
Move down ||| Mover para trás
Move left ||| Mover para a esquerda
Move right ||| Mover para a direita
Right trigger (RT) ||| Gatilho direito (RT)
Left trigger (LT) ||| Gatilho esquerdo (LT)
Left bumper (LB) ||| Botão superior esquerdo (LB)
Right bumper (RB) ||| Botão superior direito (RB)
Left stick click (LS) ||| Clique do analógico esquerdo (LS)
Right stick click (RS) ||| Clique do analógico direito (RS)
Menu ||| Menu
View ||| View
D-pad up ||| Direcional para cima
D-pad down ||| Direcional para baixo
D-pad left ||| Direcional para a esquerda
D-pad right ||| Direcional para a direita
# ---- port status
Data is fetched live from  ||| Os dados são obtidos ao vivo de
Loading... ||| Carregando...
Refresh ||| Recarregar
Overall progress · closest effort to playable ||| Progresso geral · projeto mais próximo de ser jogável
Top 3 avg: --% ||| Média do top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Média do top 3: {0}% · Alcançado: {1}
Story progress ||| Progresso da história
Rendering ||| Renderização
Performance ||| Desempenho
Stability ||| Estabilidade
What changed ||| O que mudou
Click any runner to open its GitHub repository in your browser. ||| Clique em qualquer runner para abrir o repositório dele no GitHub no seu navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independente. Abre o repositório dele no GitHub.
Report a test ||| Relatar um teste
Failed to load: {0} ||| Falha ao carregar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos os runners baseados no Victory têm suporte a esta página.
Save folder ||| Pasta de saves
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Encontrada automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, então o launcher o procura para você. Se houver mais de um, você pode escolher qual title usar.
Open save folder ||| Abrir pasta de saves
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Ainda não há pasta de saves. Instale o runner Darner e execute o jogo uma vez; a pasta é criada automaticamente.
Only works with the Darner based runner. ||| Funciona apenas com o runner baseado no Darner.
Mods folder ||| Pasta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. O launcher a cria se não existir. O runner carrega todos os .dll dela na próxima inicialização. A pasta não pode ser alterada aqui.
Open mods folder ||| Abrir pasta de mods
No mods are installed. ||| Nenhum mod instalado.
Installed in the mods folder: {0} ||| Instalados na pasta de mods: {0}
The mods folder could not be created: {0} ||| Não foi possível criar a pasta de mods: {0}
Open folder ||| Abrir pasta
Could not open the folder: {0} ||| Não foi possível abrir a pasta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configure a pasta do jogo, o caminho do executável, o armazenamento e as atualizações do launcher.
Check for Updates ||| Verificar atualizações
Auto Update: OFF ||| Atualização automática: NÃO
Auto Update: ON ||| Atualização automática: SIM
Current version ||| Versão atual
Current version: v{0} ||| Versão atual: v{0}
Update Now ||| Atualizar agora
Game Folder ||| Pasta do jogo
Select Game Folder ||| Selecionar pasta do jogo
Game Executable ||| Executável do jogo
Select Game Exe ||| Selecionar exe do jogo
Custom Runners ||| Runners personalizados
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Três espaços para seus próprios runners. Informe a URL do repositório do GitHub sem .git no final. Exemplo: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Configurações recomendadas e opções de inicialização
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| O que o projeto de cada runner recomenda (escolha sua GPU na tela Iniciar) e seus próprios argumentos e variáveis extras para ele. Os seus têm prioridade sobre os recomendados.
Recommended settings ||| Configurações recomendadas
Recommended settings: ON ||| Configurações recomendadas: SIM
Recommended settings: OFF ||| Configurações recomendadas: NÃO
Launch options ||| Opções de inicialização
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS EXTRAS
Added after the runner's own arguments, e.g. --console series-s ||| Adicionados depois dos argumentos do próprio runner, ex.: --console series-s
ENVIRONMENT VARIABLES ||| VARIÁVEIS DE AMBIENTE
Name ||| Nome
Value ||| Valor
Remove ||| Remover
None yet. Add one, or paste a list of NAME=value lines. ||| Nenhuma ainda. Adicione uma ou cole uma lista de linhas NAME=value.
+ Add ||| + Adicionar
Add a variable ||| Adicionar uma variável
Paste list ||| Colar lista
Add NAME=value lines from the clipboard ||| Adiciona linhas NAME=value da área de transferência
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variáveis como linhas NAME=value
Remove all ||| Remover todas
Remove every variable for this runner ||| Remove todas as variáveis deste runner
Storage & Cache ||| Armazenamento e cache
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Runners instalados, cache de pipelines / shaders e pastas personalizadas. O Cool Start redefine tudo.
Cool Start (Reset) ||| Cool Start (redefinir)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Exclui todos os runners, o cache e os arquivos locais do Americas Launcher para começar do zero
Refresh Sizes ||| Recalcular tamanhos
Custom Directories ||| Pastas personalizadas
Runners Folder ||| Pasta de runners
Browse... ||| Procurar...
Reset ||| Redefinir
Pipeline Cache ||| Cache de pipelines
Pipeline / Shader Cache ||| Cache de pipelines / shaders
Delete Cache ||| Excluir cache
Installed Runners ||| Runners instalados
Delete ||| Excluir
Review Before Build: OFF ||| Revisar antes de compilar: NÃO
Review Before Build: ON ||| Revisar antes de compilar: SIM
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Atualizar em Atualizar código (baixa o runner com o git, sem compilar nem executar nada) e Compilar (compila o código baixado sem atualizá-lo), para que o código novo de um runner possa ser conferido antes de ser compilado.
Select Custom Runners Directory ||| Selecione a pasta de runners personalizada
Select Custom Pipeline / Shader Cache Directory ||| Selecione a pasta personalizada do cache de pipelines / shaders
Select the game folder ||| Selecione a pasta do jogo
Select the game exe (Game.exe) ||| Selecione o exe do jogo (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| As configurações recomendadas ficam desativadas para o Darner (o runner gerencia as próprias configurações).
GPU is set to Off — recommended settings are disabled. ||| A GPU está desativada: as configurações recomendadas ficam desativadas.
This runner has no recommended settings. ||| Este runner não tem configurações recomendadas.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variáveis de ambiente: nenhuma.
Environment variables: ||| Variáveis de ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Ainda não há runners instalados. Instale um primeiro na página Iniciar.
Nothing to paste: copy lines like NAME=value first. ||| Nada para colar: copie antes linhas como NAME=value.
Nothing to copy yet. ||| Ainda não há nada para copiar.
Copied {n0} variable(s) to the clipboard. ||| {n0} variável(is) copiada(s) para a área de transferência.
Could not copy: {0} ||| Não foi possível copiar: {0}
Not saved: {0} ||| Não salvo: {0}
Saved. No launch options. It starts normally. ||| Salvo. Sem opções de inicialização. Inicia normalmente.
No launch options. It starts normally. ||| Sem opções de inicialização. Inicia normalmente.
Saved. {n0} variable(s), arguments: {1}. ||| Salvo. {n0} variável(is), argumentos: {1}.
Saved. {n0} variable(s). ||| Salvo. {n0} variável(is).
{n0} variable(s), arguments: {1}. ||| {n0} variável(is), argumentos: {1}.
{n0} variable(s). ||| {n0} variável(is).
Add a name. ||| Adicione um nome.
A name cannot contain =. ||| Um nome não pode conter =.
This name is already in a row above. ||| Este nome já está em uma linha acima.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nenhuma versão publicada ainda (atual: v{0}).
Update available: {0} (current: v{1}). ||| Atualização disponível: {0} (atual: v{1}).
You are up to date (v{0}). ||| Você está em dia (v{0}).
Latest release: {0} (current: v{1}). ||| Versão mais recente: {0} (atual: v{1}).
Could not check for updates: {0} ||| Não foi possível verificar atualizações: {0}
Update failed: {0} ||| Falha na atualização: {0}
Update {0} found, but its download is not ready yet. ||| Atualização {0} encontrada, mas o download dela ainda não está pronto.
Updating to {0}... the launcher restarts by itself. ||| Atualizando para {0}... o launcher reinicia sozinho.
Updating to {0}: {1} ||| Atualizando para {0}: {1}
Auto Update failed: {0} ||| Falha na atualização automática: {0}
Downloading update... ||| Baixando atualização...
Extracting update... ||| Extraindo atualização...
Restarting launcher... ||| Reiniciando o launcher...
Downloading update... {0}% ||| Baixando atualização... {0}%
Checking the download... ||| Verificando o download...
Installing update... ||| Instalando atualização...
Restore previous version ||| Restaurar a versão anterior
Puts back the version you had before the last update and restarts. ||| Coloca de volta a versão que você tinha antes da última atualização e reinicia.
Restore v{0} ||| Restaurar v{0}
Updated from v{0} to v{1}. ||| Atualizado de v{0} para v{1}.
Updated to v{0}. ||| Atualizado para v{0}.
Put SimpLoaderVI v{0} back and restart? ||| Colocar SimpLoaderVI v{0} de volta e reiniciar?
Restore failed: {0} ||| Falha ao restaurar: {0}
Install SimpLoaderVI {0} now? ||| Instalar SimpLoaderVI {0} agora?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| O SimpLoaderVI baixa e verifica o instalador, fecha, instala em silêncio e abre de novo.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| O SimpLoaderVI baixa e verifica a atualização, substitui seus arquivos de programa e reinicia. A versão atual é mantida para você poder restaurá-la.
Your settings, loaders, saves and mods are not changed. ||| Suas configurações, loaders, saves e mods não são alterados.
Update SimpLoaderVI ||| Atualizar SimpLoaderVI
Updating SimpLoaderVI ||| Atualizar o SimpLoaderVI
Restoring the previous version ||| Restaurar a versão anterior
Updating to {0}... SimpLoaderVI restarts by itself. ||| Atualizando para {0}... o SimpLoaderVI reinicia sozinho.
it took too long. Nothing was installed. ||| demorou demais. Nada foi instalado.
GitHub did not answer in time. ||| O GitHub não respondeu a tempo.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Atualização disponível: {0} (atual: v{1}). O download ainda não está pronto.
Checking the release checksums... ||| Verificando os checksums da versão...
Unpacking the update... ||| Descompactando a atualização...
Starting the installer... ||| Iniciando o instalador...
GitHub is limiting update checks right now. Try again later. ||| O GitHub está limitando as verificações de atualização agora. Tente mais tarde.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Esta cópia do SimpLoaderVI não pode se atualizar sozinha. Baixe a nova versão na página da versão.
# ---- dialogs
Error ||| Erro
Cool Start (Clean Reset) ||| Cool Start (redefinição completa)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| O Cool Start vai excluir todos os runners instalados (Victory / XCL) e o cache de pipelines/shaders, e redefinir os arquivos locais do Americas Launcher.
Are you sure you want to start fresh? ||| Tem certeza de que deseja começar do zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start concluído. Todos os runners e arquivos locais foram redefinidos.
Cool Start failed: {0} ||| Falha no Cool Start: {0}
Remove all {n0} environment variable(s) for {1}? ||| Remover todas as {n0} variável(is) de ambiente de {1}?
Remove all variables ||| Remover todas as variáveis
Failed to delete pipeline cache: {0} ||| Não foi possível excluir o cache de pipelines: {0}
Failed to delete {0}: {1} ||| Não foi possível excluir {0}: {1}
No GitHub URL is set for this runner yet. ||| Ainda não há URL do GitHub definida para este runner.
Could not open browser: {0} ||| Não foi possível abrir o navegador: {0}
Before you launch ||| Antes de iniciar
Before the game starts: ||| Antes de o jogo começar:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • A opção Pipeline não existe mais. O jogo já cria o cache enquanto você joga. Na segunda ou terceira vez que jogar, os pipelines já estarão prontos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • A opção Xbox Series S / X não funciona com alguns runners. Se aparecer uma tela preta ou o jogo travar, tente a outra versão do Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • É recomendável usar as configurações recomendadas de cada runner. Você pode ver quais são e o que fazem em Configurações.
What limits FPS (F2) ||| O que limita os FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Uma linha no topo mostra o que está segurando a taxa de quadros (a placa, a CPU, shaders ainda sendo criados) e o que pode ajudar. F2 a liga ou desliga enquanto você joga.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicações de controle, ou de teclado quando mouse e teclado estão ativados. Gamepad, DualSense: só controles. Keyboard: o jogo sempre vê o teclado e o mouse.
Vehicle auto-center ||| Centralização automática em veículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sim: o jogo volta a câmera para trás do veículo que você dirige. Não: a câmera fica onde você a virou.
English keyboard ||| Teclado em inglês
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sim: a janela do jogo usa o layout de teclado em inglês, para que a entrada de outro idioma não capture as teclas.
GPU (part of its name) ||| GPU (parte do nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qual placa de vídeo roda o jogo em um PC com mais de uma. Auto deixa o Windows e o jogo escolherem.
Frame gen paused in movies ||| Geração de quadros pausada em vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sim: a geração de quadros pausa enquanto o jogo exibe um vídeo. No mundo aberto, o jogo trabalha com um vídeo em quase todo quadro, então ativar pode deixar a geração de quadros desligada o tempo todo.
Force 3x on RTX 40 (mod) ||| Forçar 3x em RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: geração de quadros DLSS 3x pelo MFG Unlocker (um mod). Sem flip metering na RTX 40: o ritmo é menos uniforme que em 2x. Se a placa entregar menos, fica em 2x. Aplica-se na próxima inicialização.
Light estimate ||| Estimativa de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para lugares que o jogo ilumina com ray tracing, feita sem ele. Mais alto deixa as sombras mais claras. Off: nenhuma, então ambientes internos e sombras ficam mais escuros.
Gray shadow lift ||| Realce de sombras cinza
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Clareia os pixels escuros da cena antes da interface. 0% é desligado, 100% é o realce máximo de cinza. Aplica na hora e salva sem reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sim: luz cinza simples onde a estimativa de luz não tem nenhuma, em vez de um tom colorido. Sem efeito com ray tracing ligado ou estimativa de luz desligada.
Reflection estimate ||| Estimativa de reflexos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sim: os reflexos recebem um substituto do que mostrariam, em vez do céu. Pode pegar cores estranhas: desative se os reflexos parecerem errados.
Fog cap ||| Limite de luz da névoa
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| O máximo de luz que a névoa e a neblina podem ter. Mais baixo evita que a névoa brilhe demais. None: como o jogo a faz.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| O ray tracing do jogo: luz, sombras, reflexos. Fica mais bonito, mas é mais lento e exige mais memória da placa. Off: a estimativa de luz o substitui.
Water light ||| Luz da água
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sim: a água recebe a luz da própria profundidade. Não: a água fica mais escura e azulada, e um pouco mais rápida.
Face relocation and heat haze ||| Realocação de rostos e distorção de calor
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: duas etapas do jogo são puladas, a realocação de rostos e a distorção de calor. Mais rápido, e elas quebravam a imagem em algumas placas. Run: o jogo faz as duas.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Texturas que o jogo repinta sem avisar são verificadas com esta frequência. Mais vezes mostra as mudanças antes, mas custa tempo. Off: as verificações normais.
Early depth test ||| Teste de profundidade antecipado
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sim: pixels escondidos atrás de outros são descartados antes de serem coloridos, como no console. Mais rápido. Desativar serve para testes.
Skip big copy-backs ||| Pular cópias de volta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sim: o que os shaders escrevem em buffers grandes fica na placa e não é copiado de volta ao PC a cada quadro. Mais rápido. Desative só para testar se falta uma parte da imagem.
Soft views (no cut freezes) ||| Visões suaves (sem travar nos cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sim: a memória que o jogo mapeia duas vezes é mantida como cópias, e não como visões do Windows, que travavam o jogo nos cortes.
Texture no wait ||| Texturas sem espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sim: uma textura ainda carregando é mostrada com o que já existe, sem esperar. Menos travadas, mas uma textura borrada por um momento.
Relay (speed, triangles) ||| Relay (velocidade, triângulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envia o desenho do jogo para a placa a partir de uma thread nossa. Níveis mais altos são mais rápidos e podem mostrar triângulos quebrados em alguns PCs: reduza se isso acontecer.
Card steps ||| Etapas na placa
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Etapas que esperavam pela placa na CPU são feitas na placa, em ordem. Níveis mais altos são mais rápidos: reduza se a imagem quebrar.
Constants after placed copies ||| Constantes após cópias posicionadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sim: um preenchimento que lê o que uma cópia acabou de escrever o pega da placa, sem esperar. Mais rápido em alguns PCs.
Narrow GPU barriers ||| Barreiras de GPU estreitas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sim: as esperas entre trabalhos da GPU cobrem só o que é usado, e não tudo. Pode ser mais rápido. É um teste: desative se a imagem quebrar.
Indirect batch ||| Lote indireto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Os desenhos que o jogo manda a placa calcular são enviados em lotes. Níveis mais altos agrupam mais: mais rápido. Reduza se partes da imagem sumirem.
Card compares from (KB) ||| Comparação na placa a partir de (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| O menor buffer do jogo cujas mudanças são verificadas na placa em vez da CPU. 64 verifica mais deles lá: menos tempo de CPU, mais memória da placa.
Constants heap in place ||| Heap de constantes no lugar
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sim: o pequeno heap gráfico do jogo fica na memória da placa, no lugar, e não como cópias. É um teste: desative se a imagem quebrar.
Thin lists ||| Listas finas
Video memory limit ||| Limite de memória de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita a memória de vídeo que o jogo usa, deixando espaço para outros programas. Um número em MB, no mínimo 2048. Vazio: o limite do Windows.
Clear shader cache ||| Limpar cache de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sim: exclui os shaders traduzidos ao iniciar, para que sejam criados de novo. Use se uma atualização quebrar a imagem.
Preload shaders ||| Pré-carregar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sim: cria todos os shaders antes de o jogo iniciar. Menos travadas depois, mas uma espera inicial longa.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sim: as chamadas de desenho do jogo são gravadas nas nossas threads. Costuma ser mais rápido. A geração de quadros precisa disso ou do envio assíncrono.
Join parts ||| Juntar partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Quantas partes do trabalho do jogo são enviadas à placa como uma só. 8 envia menos pedaços, porém maiores: menos tempo de CPU.
Async submit (frame gen without thin) ||| Envio assíncrono (geração de quadros sem listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sim: o trabalho para a placa é enviado de uma thread nossa, em ordem. Permite que a geração de quadros funcione com as listas finas desativadas.
Controls and display ||| Controles e tela
Frame generation ||| Geração de quadros
Performance (advanced) ||| Desempenho (avançado)
Picture ||| Imagem
Hardware ray tracing ||| Ray tracing por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Os raios do jogo nos núcleos de ray tracing da placa. Um experimento: no lugar do Ray tracing acima, não junto com ele. Os shaders de ray tracing são traduzidos de novo.
More options ||| Mais opções
Delete darner.exe in folder ||| Excluir darner.exe da pasta
Deletes the darner.exe in the folder you chose. ||| Exclui o darner.exe da pasta que você escolheu.
Stop the game before deleting darner.exe. ||| Pare o jogo antes de excluir o darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Ainda não há darner.exe para excluir. Instale o runner primeiro.
Could not delete darner.exe: {0} ||| Não foi possível excluir o darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obter o FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Qualidade)
2. Game Settings ||| 2. Configurações do jogo
3. Settings ||| 3. Configurações
30 (the game) ||| 30 (o jogo)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra desempenho, o mais rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Desempenho)
Auto ||| Automático
Auto (by mode) ||| Automático (conforme o modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ÁREAS ESCURAS (número, ex.: 0.8)
DISPLAY ||| TELA
DLAA (native) ||| DLAA (nativo)
Default ||| Padrão
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Baixa o foxhound-windows-x64.zip da versão mais recente e o descompacta.
FSR 3 (older cards) ||| FSR 3 (placas antigas)
Full (default) ||| Completa (padrão)
Half ||| Metade
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| LOG (ex.: warn)
Launch Game ||| Iniciar jogo
Low ||| Baixa
Medium ||| Média
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requer reinicialização. As telas de carregamento e a arte dos menus ficam em resolução total em qualquer opção.
None ||| Nenhum
Off ||| Desativado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDADE DO PROCESSO
PROFILE ||| PERFIL
Quality ||| Qualidade
RESOLUTION ||| RESOLUÇÃO
Releases page ||| Página de versões
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona sozinho. Instalar baixa o zip do FoxHound e o descompacta; Abrir FoxHound inicia o Foxhound.exe, que tem a própria janela de configurações (pressione F1 no jogo para as configurações dele).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| PASTA DO STREAMLINE (para DLSS; bin\x64 do SDK Streamline da NVIDIA)
Series S (faster) ||| Series S (mais rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia o Foxhound.exe. As configurações dele (resolução, DLSS, pastas...) ficam na própria janela.
TEXTURE LOADING ||| CARREGAMENTO DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| QUALIDADE DAS TEXTURAS (mais baixa usa menos memória de vídeo)
Ultra Performance ||| Ultra desempenho
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (GB, ou automático)
WATER (value from launcher.ini) ||| ÁGUA (valor do launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Gravado como está. Use o valor que o seu launcher.ini já tem.
Americas Launcher crashed ||| O Americas Launcher travou
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas.
Could not save: ||| Não foi possível salvar:
Downloading FoxHound... ||| Baixando o FoxHound...
Game exe (game_scarlett_master.exe) ||| Executável do jogo (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Execute o Foxhound.exe uma vez primeiro: o arquivo de configurações é criado nesse momento.
Saved. FoxHound uses them the next time it starts. ||| Salvo. O FoxHound as usará na próxima vez que iniciar.
Streamline folder (bin\x64) ||| Pasta do Streamline (bin\x64)
Unpacking... ||| Descompactando...
The mods folder could not be created: ||| Não foi possível criar a pasta de mods:
Could not check: ||| Não foi possível verificar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| Falha na atualização automática:
Could not check for updates: ||| Não foi possível verificar atualizações:
Failed to load: ||| Falha ao carregar:
Install failed: ||| Falha na instalação:
Loaded from ||| Carregado de
Update failed: ||| Falha na atualização:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Arquivo pronto: «Instalar a última» ou «Instalar uma antiga» baixa o leila.exe. Nada é compilado.
Could not load the FoxHound releases: {0} ||| Não foi possível carregar as versões do FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| Nenhuma versão com o zip do foxhound foi encontrada.
Choose a FoxHound release to download: ||| Escolha uma versão do FoxHound para baixar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar a última» baixa o FoxHound estável mais recente. «Instalar uma antiga» permite escolher qualquer versão, inclusive as experimentais.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Baixa o foxhound-windows-x64.zip estável mais recente. Versões experimentais não são usadas.
Pick any FoxHound release, including experimental ones. ||| Escolha qualquer versão do FoxHound, inclusive as experimentais.
Darner Save ||| Salvamentos do Darner
VIctory Based Runners Save ||| Salvamentos dos runners baseados em VIctory
Darner Mods ||| Mods do Darner
VIctory Based Runners Mods ||| Mods dos runners baseados em VIctory
Works with the Victory based runners. ||| Funciona com os runners baseados em Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Ainda não há pasta de salvamentos. Execute um runner baseado em Victory uma vez; a pasta é criada automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Encontrada automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, por isso o launcher o procura para você. Se houver mais de um, você pode escolher qual title usar.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Mostrar ou ocultar a navegação (Ctrl+B)
Cancel download ||| Cancelar download
Stop the download that is running ||| Interrompe o download em andamento
Activity ||| Atividade
Toggle activity panel (Ctrl+J) ||| Mostrar ou ocultar o painel de atividade (Ctrl+J)
Hide activity ||| Ocultar atividade
Close activity ||| Fechar atividade
Local loaders and runners ||| Loaders locais e runners
Local Loaders ||| Loaders locais
Saves ||| Saves
Sources ||| Fontes
A launcher update is available ||| Há uma atualização do launcher
Based on Americas Launcher ||| Baseado no Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Adicione arquivos .bat, .cmd ou .exe que já estão no seu PC. Adicione só arquivos confiáveis: eles rodam com suas permissões atuais.
Add Loader ||| Adicionar loader
_Name ||| _Nome
_Loader file ||| _Arquivo do loader
_Working folder (optional) ||| _Pasta de trabalho (opcional)
Leave blank to use the loader's folder. ||| Deixe em branco para usar a pasta do loader.
_Arguments (one per line) ||| _Argumentos (um por linha)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Digite cada argumento em uma linha, sem aspas. Os espaços dentro de uma linha ficam juntos. Linhas em branco são ignoradas. Arquivos em lote aceitam só valores simples: sem aspas, %, !, ^, &, |, < ou >.
Show console window (for console programs and scripts) ||| Mostrar a janela do console (para programas de console e scripts)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Salve as alterações antes de iniciar. Remover um loader só remove esta entrada salva; os arquivos continuam no disco.
No loaders yet. Choose Add Loader to get started. ||| Ainda não há loaders. Escolha Adicionar loader para começar.
Save Loader ||| Salvar loader
Save and launch ||| Salvar e iniciar
Saves any changes to this loader, then starts it. ||| Salva as alterações deste loader e depois o inicia.
Stop Loader ||| Parar loader
Remove Entry ||| Remover entrada
Remove loader entry ||| Remover a entrada do loader
Edit settings or launch this saved loader. ||| Edite as configurações ou inicie este loader salvo.
Discard the unsaved loader changes? ||| Descartar as alterações não salvas do loader?
Choose Add Loader to create an entry. ||| Escolha Adicionar loader para criar uma entrada.
Browse to a loader, give it a name, then choose Save Loader. ||| Procure um loader, dê um nome e escolha Salvar loader.
Choose a local loader ||| Escolha um loader local
Choose the loader's working folder ||| Escolha a pasta de trabalho do loader
Loader saved. Ready to launch. ||| Loader salvo. Pronto para iniciar.
Could not save loader: {0} ||| Não foi possível salvar o loader: {0}
Entry removed. No files were deleted. ||| Entrada removida. Nenhum arquivo foi excluído.
Could not remove entry: {0} ||| Não foi possível remover a entrada: {0}
Could not run loader: {0} ||| Não foi possível executar o loader: {0}
Stopping loader... ||| Parando o loader...
Could not stop loader: {0} ||| Não foi possível parar o loader: {0}
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GPU: N/A ||| GPU: não se aplica
Series X ||| Series X
Console: Off ||| Console: desativado
This runner has no graphics card setting. ||| Este runner não tem configuração de placa de vídeo.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| Sua placa de vídeo (AMD, Nvidia ou desativado). Desativado, as configurações recomendadas não são usadas.
The console this runner reports: Series X, Series S (faster), or Off. ||| O console que este runner informa: Series X, Series S (mais rápido) ou desativado.
This runner has no console selection. ||| Este runner não tem seleção de console.
Install latest ||| Instalar a mais recente
Other versions… ||| Outras versões…
Other versions ||| Outras versões
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Instalar a mais recente baixa o leila.exe mais novo. Outras versões permite escolher uma versão anterior. As duas perguntam onde salvar.
Downloads the newest leila.exe into the folder you choose. ||| Baixa o leila.exe mais novo na pasta que você escolher.
Pick an earlier release of leila.exe. ||| Escolha uma versão anterior do leila.exe.
No releases with a leila.exe were found. ||| Nenhuma versão com leila.exe foi encontrada.
Choose a release of leila.exe to download: ||| Escolha a versão do leila.exe para baixar:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Escolha a pasta do leila.exe (o Leila configura a pasta do jogo na primeira execução)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| Instalar a mais recente baixa o darner.exe mais novo. Outras versões permite escolher uma versão anterior. As duas perguntam onde salvar.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Antes Nvidia - VIctory: agora se chama Darner, mas funciona igual. Melhor com Nvidia. Instalar baixa o darner.exe mais novo das versões do Darner em git.gtahub.st; Jogar com Framegen o inicia; a saída fica no painel Atividade.
Show Darner's log ||| Mostrar o log do Darner
Opens the Activity panel on Darner's output (Ctrl+J). ||| Abre o painel Atividade com a saída do Darner (Ctrl+J).
Could not load the releases from the release page: {0} ||| Não foi possível carregar as versões da página de versões: {0}
No releases with a darner.exe were found on the release page. ||| Nenhuma versão com darner.exe foi encontrada na página de versões.
Delete darner.exe from {0}? ||| Excluir o darner.exe de {0}?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| Seus arquivos do jogo e as configurações do Darner ficam. Instale de novo pelo menu Instalar.
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Salvo. O Darner está rodando: reinicie-o para usá-las (enquanto isso, o menu F1 dele pode sobrescrevê-las).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| Instalar a mais recente baixa o FoxHound estável mais novo. Outras versões permite escolher qualquer versão, inclusive experimentais.
Close FoxHound before installing another version. ||| Feche o FoxHound antes de instalar outra versão.
Could not check for updates (offline?). ||| Não foi possível procurar atualizações (sem conexão?).
Latest release: {0}. Click Install to download it. ||| Versão mais recente: {0}. Clique em Instalar para baixá-la.
A new release is available ({0} -> {1}). Click Install to update. ||| Há uma versão nova ({0} -> {1}). Clique em Instalar para atualizar.
Could not start Foxhound.exe: {0} ||| Não foi possível iniciar o Foxhound.exe: {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Salvo em {0}. O FoxHound lê ao iniciar. As chaves que esta página não mostra ficam como estão.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Ainda não há configurações do FoxHound. Execute o Foxhound.exe uma vez e escolha a pasta do jogo; depois as configurações aparecem aqui.
Could not read FoxHound's settings: {0} ||| Não foi possível ler as configurações do FoxHound: {0}
Saved. FoxHound is running: restart it to use them. ||| Salvo. O FoxHound está rodando: reinicie-o para usá-las.
Fullscreen (borderless) ||| Tela cheia (sem bordas)
Borderless window ||| Janela sem bordas
Window with a title bar ||| Janela com barra de título
Detail on demand ||| Detalhes sob demanda
All detail loaded ||| Todos os detalhes carregados
Above normal ||| Acima do normal
Profile {n0} ||| Perfil {n0}
Choose game folder ||| Escolher pasta do jogo
Pick the folder with the game; its exe is found for you. ||| Escolha a pasta do jogo; o exe é encontrado automaticamente.
The game folder and game exe are not chosen yet. ||| A pasta e o exe do jogo ainda não foram escolhidos.
A clear path from setup to play ||| Um caminho claro da configuração ao jogo
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Baixe um runner, revise o código, depois compile e inicie. A saída da compilação e do jogo aparece no painel Atividade.
Add a local .bat, .cmd, or .exe loader ||| Adicione um loader local .bat, .cmd ou .exe
Welcome to SimpLoaderVI ||| Bem-vindo ao SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Configure o Jogo rápido uma vez; depois procure atualizações e jogue sua própria cópia do jogo. Runners, loaders, saves e mods têm cada um a sua página. O SimpLoaderVI é gratuito e sempre será.
Your own loaders ||| Seus próprios loaders
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Adicione um arquivo .bat, .cmd ou .exe existente. Salve os argumentos e a pasta de trabalho e inicie quando precisar.
Open Local Loaders ||| Abrir Loaders locais
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Configure uma vez: escolha um runner e as configurações dele. Depois é só Procurar atualizações, Compilar e Jogar.
Setup saved. Press Check for updates. ||| Configuração salva. Clique em Procurar atualizações.
Top 10 of The race, from ||| Top 10 do The race, de
Opens portwatch-vi.xyz in your browser to report a test. ||| Abre o portwatch-vi.xyz no navegador para relatar um teste.
Closest effort to playable ||| O esforço mais próximo do jogável
Frame rate ||| Taxa de quadros
Graphical fidelity ||| Fidelidade gráfica
Memory use ||| Uso de memória
View test report ||| Ver relatório de teste
Open this build's test report on portwatch-vi.xyz ||| Abrir o relatório de teste desta compilação no portwatch-vi.xyz
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Abrir o repositório deste projeto
Where each runner and tool comes from. Click one to open its repository in your browser. ||| De onde vem cada runner e ferramenta. Clique em um para abrir o repositório no navegador.
Darner saves folder ||| Pasta de saves do Darner
Victory-based runners saves folder ||| Pasta de saves dos runners baseados no Victory
Darner mods folder ||| Pasta de mods do Darner
Victory-based runners mods folder ||| Pasta de mods dos runners baseados no Victory
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| Saves prontos da pasta saves de github.com/isaac-btw/AmericasLauncher. Instalar save selecionado coloca o escolhido no Darner, nos runners baseados no Victory ou em ambos. Antes de cada instalação é feito um backup dos seus saves atuais (os 5 mais recentes são guardados), para você poder escolher um e restaurá-lo.
Install selected save ||| Instalar save selecionado
Restore previous saves ||| Restaurar saves anteriores
Loading saves... ||| Carregando saves...
No saves in the list yet. ||| Ainda não há saves na lista.
Could not load the saves list: {0} ||| Não foi possível carregar a lista de saves: {0}
Choose a save in the list first. ||| Primeiro escolha um save da lista.
VIctory Based Runners ||| Runners baseados no VIctory
Install save ||| Instalar save
Choose at least one runner. ||| Escolha pelo menos um runner.
Install "{0}" into: ||| Instalar "{0}" em:
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Inicie {0} uma vez antes, para criar a pasta de saves (data\<TITLE_ID>\saves). Nada foi instalado lá.
Installing {0}... ||| Instalando {0}...
Downloading ||| Baixando
Installed {0} into {1}. ||| {0} instalado em {1}.
Previous saves restored: {0}. ||| Saves anteriores restaurados: {0}.
Restoring the previous saves failed: {0} ||| Falha ao restaurar os saves anteriores: {0}
Choose title ||| Escolher title
More than one title folder was found. Choose which one the launcher uses. ||| Foi encontrada mais de uma pasta de title. Escolha qual o launcher usa.
Choose a backup of your saves to bring back. ||| Escolha um backup dos seus saves para restaurar.
last changed ||| alterado em
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| Foram encontradas várias pastas de title para {0}. Escolha aquela cujos saves você quer usar:
Use this title ||| Usar este title
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| {n0} pastas de title encontradas. Usando {1}. Clique em Escolher title para usar outra.
Your current saves are backed up first, so you can restore them later. ||| Antes é feito um backup dos seus saves atuais, para você poder restaurá-los depois.
Some old backups could not be removed: ||| Não foi possível remover alguns backups antigos:
Backed up your saves, then installed {0} into {1}. ||| Foi feito um backup dos seus saves e depois {0} foi instalado em {1}.
Looking for backups... ||| Procurando backups...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Ainda não há nenhum backup para restaurar. Um backup é feito sempre que você clica em Instalar.
original backup ||| backup original
{n0} files ||| {n0} arquivos
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Escolha o backup para restaurar. Antes é feito um backup dos seus saves atuais, então dá para desfazer.
Restore ||| Restaurar
Replace the current {0} saves with the backup from {1}? ||| Substituir os saves atuais de {0} pelo backup de {1}?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Aparência, pasta do jogo, configurações e opções de inicialização dos runners, armazenamento e limpeza.
Appearance and tray ||| Aparência e bandeja
Theme mode ||| Modo do tema
Accent palette ||| Paleta de destaque
Custom accent ||| Destaque personalizado
Interface font ||| Fonte da interface
Heading font ||| Fonte dos títulos
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Escolha Personalizado em Paleta de destaque para usar sua cor hex. As fontes usam as instaladas no Windows, com Segoe UI como reserva.
Minimize to the system tray ||| Minimizar para a bandeja do sistema
Close to the system tray (use Exit to quit) ||| Fechar para a bandeja do sistema (use Sair para encerrar)
Save appearance and tray settings ||| Salvar aparência e bandeja
Update automatically ||| Atualizar automaticamente
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| O que o projeto de cada runner recomenda (escolha sua GPU na página Runners) e seus próprios argumentos e variáveis extras. Os seus têm prioridade sobre os recomendados.
Use the recommended settings ||| Usar as configurações recomendadas
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Runners instalados, cache de pipelines / shaders e pastas personalizadas. O Cool Start remove runners e caches; saves, mods e configurações ficam.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| Exclui os runners baixados, os caches de shaders e os arquivos próprios do SimpLoaderVI. Seus saves, mods e configurações são mantidos. Você vê as pastas exatas antes de qualquer exclusão.
Pipeline / shared cache for Darner ||| Cache de pipelines / compartilhado do Darner
Review before build ||| Revisar antes de compilar
Enter a color in #RRGGBB format. ||| Digite uma cor no formato #RRGGBB.
Appearance and tray settings saved. ||| Configurações de aparência e bandeja salvas.
Could not save settings: {0} ||| Não foi possível salvar as configurações: {0}
Not saved. {0} ||| Não salvo. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Limpo. Os botões deste Custom Runner ficam desativados até que uma URL do GitHub seja definida.
That folder cannot be used: {0} ||| Essa pasta não pode ser usada: {0}
Choose a folder ||| Escolha uma pasta
Changing the runners folder ||| Alterar a pasta dos runners
Changing the cache folder ||| Alterar a pasta de cache
The cache will be kept in its own folder inside the one you chose: ||| O cache ficará em uma pasta própria dentro da que você escolheu:
Clearing the cache only ever removes that folder. ||| Limpar o cache só remove essa pasta.
Cache folder ||| Pasta de cache
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| Não há nada para redefinir: nenhuma pasta de runner, cache ou SimpLoaderVI foi encontrada.
Cool Start permanently deletes these folders: ||| O Cool Start exclui permanentemente estas pastas:
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Seus saves e mods são mantidos. Suas configurações e loaders locais são salvos de novo depois.
Start fresh? ||| Começar do zero?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start concluído. Runners, caches e arquivos locais do SimpLoaderVI foram redefinidos. Saves e mods foram mantidos.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| O Cool Start terminou, mas estas pastas não foram mexidas porque não é seguro excluí-las:
No runners are installed yet. Install one on the Runners page first. ||| Ainda não há runners instalados. Instale um primeiro na página Runners.
SimpLoaderVI will not delete {0}: {1} ||| O SimpLoaderVI não vai excluir {0}: {1}
Not deleted ||| Não excluído
Permanently delete {0}? ||| Excluir permanentemente {0}?
Failed to delete Darner cache: {0} ||| Falha ao excluir o cache do Darner: {0}
This runner's URL cannot be opened. ||| Não é possível abrir a URL deste runner.
The download was cancelled. ||| O download foi cancelado.
Busy ||| Ocupado
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0} não está disponível enquanto outro download, instalação ou operação de saves está em andamento. Aguarde terminar.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0} não está disponível enquanto um jogo, loader, instalação, download ou operação de saves está em andamento. Pare ou deixe terminar primeiro.
Installing a save ||| Instalar um save
Restoring previous saves ||| Restaurar saves anteriores
Installing FoxHound ||| Instalar o FoxHound
Starting Darner ||| Iniciar o Darner
Updating the source ||| Atualizar o código
Installing or building ||| Instalar ou compilar
Starting the game ||| Iniciar o jogo
A download, install or save operation is still running. Wait for it to finish, then exit. ||| Ainda há um download, instalação ou operação de saves em andamento. Aguarde terminar e depois saia.
A game or loader is still running. Exit the launcher anyway? ||| Um jogo ou loader ainda está rodando. Sair do launcher mesmo assim?
Show / Hide ||| Mostrar / Ocultar
No URL is set. ||| Nenhuma URL definida.
The URL cannot start with '-'. ||| A URL não pode começar com '-'.
The URL contains spaces, quotes or other characters a repository address does not have. ||| A URL contém espaços, aspas ou outros caracteres que um endereço de repositório não tem.
Use an https:// address, for example https://github.com/owner/repository. ||| Use um endereço https://, por exemplo https://github.com/owner/repository.
Remove the user name or password from the URL. ||| Remova o nome de usuário ou a senha da URL.
Remove the ?query or #part from the URL. ||| Remova a parte ?consulta ou #fragmento da URL.
The URL needs a web host name, such as github.com. ||| A URL precisa de um nome de host web, como github.com.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| A URL precisa do dono e do repositório, por exemplo https://github.com/owner/repository.
Background ||| Plano de fundo
A picture behind the pages. It is dimmed so text stays readable. ||| Uma imagem atrás das páginas. Ela é escurecida para o texto continuar legível.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Verificar exe adicionado manualmente
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Escolha um darner.exe que você mesmo colocou. A versão é encontrada pelo SHA-256; caso contrário, aparece como desconhecida.
Delete everything about darner ||| Excluir tudo do darner
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| Exclui o darner.exe e a pasta do Darner (configurações, cache, arquivos da NVIDIA, mods e saves do Darner).
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| Reduz o atraso de entrada em placas NVIDIA. O Boost também mantém os clocks da placa altos.
On + Boost ||| Ligado + Boost
SERIES X INPUT (sets the DLSS mode) ||| ENTRADA SERIES X (define o modo DLSS)
Off (no DLSS) ||| Desligado (sem DLSS)
SERIES X OUTPUT ||| SAÍDA SERIES X
SERIES S INPUT (sets the DLSS mode) ||| ENTRADA SERIES S (define o modo DLSS)
Off (no DLSS): 1280x720 ||| Desligado (sem DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (não suportado no Series S)
Quality: 1280x720 ||| Qualidade: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Desempenho: 960x540
Ultra Performance: 640x360 ||| Ultra desempenho: 640x360
SERIES S OUTPUT ||| SAÍDA SERIES S
1920x1080 (the game's) ||| 1920x1080 (a do jogo)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, placas de 8 GB podem ficar sem memória)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Requer DLSS ligado, ou FSR 4 como tipo de geração de quadros.
UPSCALE ||| UPSCALE
Input: ||| Entrada:
Output: ||| Saída:
Without DLSS the game draws at 1080p and shows 1440p. ||| Sem DLSS o jogo desenha em 1080p e mostra em 1440p.
Without DLSS the game draws at the output size. ||| Sem DLSS o jogo desenha no tamanho de saída.
DLAA draws at the output size. ||| DLAA desenha no tamanho de saída.
DLSS draws the input size and upscales it to the output. ||| O DLSS desenha no tamanho de entrada e o amplia para a saída.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| Com o DLSS ligado, a opção 1080p dá os mesmos tamanhos que 1440p.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| Sem DLSS ou FSR 4 o Series S desenha em 720p (o upscaler do próprio jogo) e mostra 1080p. As saídas 1440p e 4K requerem DLSS ligado.
DLSS draws this size and upscales it to 1080p. ||| O DLSS desenha neste tamanho e amplia para 1080p.
At 4K the Series S draws at 720p and shows 4K. ||| Em 4K o Series S desenha em 720p e mostra 4K.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| Em 1440p o Series S desenha em 720p (Ultra desempenho: 480p) e mostra 1440p.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| Downloads: cada botão executa o comando do Darner (darner get-dlss ou darner get-fsr). A saída e as perguntas aparecem no log do Darner, onde a caixa de entrada as responde.
Get NVIDIA DLSS files ||| Obter arquivos NVIDIA DLSS
Get AMD FSR files ||| Obter arquivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Auto Mod Installer ||| Instalador automático de mods
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, só para o Darner. Instalar e Atualizar colocam o vicex.dll e a pasta vicex na pasta de mods do Darner; os outros mods não são alterados.
Open project page ||| Abrir página do projeto
Not installed for any runner. ||| Não instalado para nenhum runner.
Installed for Darner: ||| Instalado para o Darner:
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Aviso: os mods são de responsabilidade de seus autores. Verifique você mesmo a página do projeto e confie no mod antes de instalá-lo ou atualizá-lo. O SimpLoaderVI não verifica a segurança deles, e as versões não publicam checksum.
Clear all mods ||| Limpar todos os mods
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Exclui tudo dentro da pasta de mods do Darner. A pasta continua.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Exclui tudo dentro da pasta de mods dos runners baseados no Victory. A pasta continua.
The mods folder is already empty. ||| A pasta de mods já está vazia.
Some files could not be deleted: ||| Alguns arquivos não puderam ser excluídos:
Install darner.exe first (Install last or Install old). ||| Instale o darner.exe primeiro (Instalar a última ou Instalar antiga).
Wait until darner has finished. ||| Aguarde o darner terminar.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| O darner-settings.txt ainda não existe. Inicie o Darner uma vez: o jogo o cria.
Could not open the file: ||| Não foi possível abrir o arquivo:
Choose the darner.exe you added yourself ||| Escolha o darner.exe que você adicionou
The file must be darner.exe. ||| O arquivo deve ser o darner.exe.
Checking darner.exe against all releases... ||| Verificando o darner.exe com todas as versões...
Could not check the release page: ||| Não foi possível verificar a página de versões:
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| O darner.exe foi definido. Observação: game_scarlett_master.exe não foi encontrado nessa pasta; o darner precisa estar na pasta do jogo.
Stop the game before deleting darner. ||| Pare o jogo antes de excluir o darner.
There is nothing to delete yet. Install the runner first. ||| Ainda não há nada para excluir. Instale o runner primeiro.
Could not delete everything about darner: ||| Não foi possível excluir tudo do darner:
Working... ||| Trabalhando...
Update available: ||| Atualização disponível:
Latest version: ||| Versão mais recente:
Could not read the ViceX-Darner release page: ||| Não foi possível ler a página de versões do ViceX-Darner:
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| Excluir o ViceX-Darner (vicex.dll e a pasta vicex) da pasta de mods do Darner? Os outros mods não são alterados.
Could not delete ViceX-Darner: ||| Não foi possível excluir o ViceX-Darner:
Downloading ViceX-Darner... ||| Baixando o ViceX-Darner...
Could not install ViceX-Darner: ||| Não foi possível instalar o ViceX-Darner:
FPS and stats position ||| Posição de FPS e estatísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| Em qual canto ficam a linha de FPS e o painel de estatísticas. Escolha um onde não cubram as informações do jogo, como a vida (superior esquerdo) ou dinheiro e munição (superior direito).
Top left ||| Superior esquerdo
Top right ||| Superior direito
Bottom left ||| Inferior esquerdo
Bottom right ||| Inferior direito
Stats panel transparency ||| Transparência do painel de estatísticas
How see-through the stats panel is. ||| O quanto o painel de estatísticas é transparente.
HDR (turn on Windows HDR first) ||| HDR (ative o HDR do Windows antes)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Ligado: o jogo renderiza em HDR para o brilho da sua tela. Desligado: SDR, como antes.
Map key speed ||| Velocidade das teclas no mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quanto as teclas empurram o analógico no mapa e nos menus, para que WASD mova a seleção mais devagar. 1 é a velocidade total, como no jogo. As teclas a pé não mudam.
0.5 (default) ||| 0.5 (padrão)
1 (full) ||| 1 (total)
Skip intro videos ||| Pular vídeos de introdução
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Ligado: pula os logotipos e vídeos de introdução no início. Os vídeos durante o jogo continuam.
Sharpen amount ||| Intensidade da nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Aumenta a nitidez da imagem do DLSS, antes de a interface ser desenhada. Maior é mais nítido. Só com DLSS ligado.
Sharpener ||| Filtro de nitidez
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| O NIS segue as bordas. O CAS também realça texturas finas. O CAS só funciona com imagem de cor de 8 bits; caso contrário, NIS.
Texture LOD bias ||| Viés de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Um viés de nível de detalhe de texturas adicionado aos samplers que o jogo cria. OFF é o do próprio jogo.
Card reads game memory ||| A placa lê a memória do jogo
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Ligado: a placa lê partes da memória do jogo onde estão, não uma cópia. Menos memória do PC. Pode ser mais lento ou não funcionar com todas as placas. Desligado: cópias, como antes.
Off (copies) ||| Desligado (cópias)
Part ||| Parcial
Part and buffers ||| Parcial e buffers
version unknown ||| versão desconhecida
Upscaling and frame generation ||| Upscaling e geração de quadros
Console and resolution ||| Console e resolução
Display and controls ||| Tela e controles
TEXTURE QUALITY ||| QUALIDADE DAS TEXTURAS
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Mais baixa usa menos memória de vídeo. Precisa reiniciar. As telas de carregamento e a arte dos menus ficam em resolução total em qualquer configuração.
2. Settings ||| 2. Configurações
Advanced ||| Avançado
Recommended runners for now ||| Runners recomendados por enquanto
Files ||| Arquivos
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| Roda ao lado do jogo. Instalar baixa o victory.exe na pasta do exe do jogo; Iniciar ReVIctory o inicia com esse jogo. A saída fica na aba ReVIctory do painel Atividade.
1. Get ReVIctory ||| 1. Obter o ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| Instalar a mais recente baixa o victory.exe mais novo. Outras versões permite escolher qualquer versão.
Downloads the newest victory.exe into the game exe's folder. ||| Baixa o victory.exe mais novo na pasta do exe do jogo.
Pick any ReVIctory release. ||| Escolha qualquer versão do ReVIctory.
Show log ||| Mostrar log
Launch ReVIctory ||| Iniciar ReVIctory
Starts victory.exe with the game exe chosen at install. ||| Inicia o victory.exe com o exe do jogo escolhido na instalação.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Só para o Darner. Instalar e Atualizar colocam o vicex.dll e a pasta vicex na pasta de mods do Darner; os outros mods não são alterados.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Para o Darner e os runners baseados no Victory. Instalar e Atualizar colocam o worldsmith.dll nas pastas de mods que você escolher; os outros mods não são alterados.
Asks which runners to install it for. Run it again to add another runner or update. ||| Pergunta para quais runners instalar. Use de novo para adicionar outro runner ou atualizar.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Aviso: isto vale para todos os mods aqui e para os que você adicionar. Os mods são responsabilidade dos seus autores. Confira você mesmo a página de cada projeto e tenha certeza de que confia em um mod antes de instalá-lo ou atualizá-lo. O SimpLoaderVI não verifica a segurança dos mods.
Add mods... ||| Adicionar mods...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Copia os arquivos de mod que você escolher (.dll e afins) para a pasta de mods do Darner.
Add folder... ||| Adicionar pasta...
Copies a mod's folder into Darner's mods folder. ||| Copia a pasta de um mod para a pasta de mods do Darner.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| Ou solte arquivos e pastas de mods neste cartão. Eles são copiados; os originais ficam onde estão.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Copia os arquivos de mod que você escolher (.dll e afins) para a pasta de mods dos runners baseados no Victory.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Copia a pasta de um mod para a pasta de mods dos runners baseados no Victory.
this mods folder cannot be used: ||| esta pasta de mods não pode ser usada:
invalid path. ||| caminho inválido.
not found. ||| não encontrado.
links and shortcuts to folders are not copied. ||| links e atalhos para pastas não são copiados.
it is already in the mods folder (or contains it). ||| já está na pasta de mods (ou a contém).
it is larger than 4 GB. ||| tem mais de 4 GB.
the folder has more than 20,000 files. ||| a pasta tem mais de 20.000 arquivos.
the folder is larger than 4 GB. ||| a pasta tem mais de 4 GB.
Choose mod files to add ||| Escolha os arquivos de mod para adicionar
All files ||| Todos os arquivos
Choose mod folders to add ||| Escolha as pastas de mod para adicionar
Mods cannot be added to this folder: ||| Não é possível adicionar mods a esta pasta:
These are already in the mods folder: ||| Estes já estão na pasta de mods:
Replace them? No keeps the old ones and adds the rest. ||| Substituí-los? Não mantém os antigos e adiciona o resto.
Added to {0}: ||| Adicionado a {0}:
Kept as they were: ||| Mantidos como estavam:
Not added: ||| Não adicionado:
Running... ||| Em execução...
Installed: ||| Instalado:
release ||| versão
Could not load the ReVIctory releases: ||| Não foi possível carregar as versões do ReVIctory:
No releases with a victory.exe were found. ||| Nenhuma versão com um victory.exe foi encontrada.
Choose a ReVIctory release to download: ||| Escolha uma versão do ReVIctory para baixar:
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| O victory.exe precisa ser baixado na pasta onde estão os arquivos do jogo e o exe dele (a pasta que contém game_scarlett_master.exe).
Next, choose the game's exe. ||| Em seguida, escolha o exe do jogo.
Choose the game exe (game_scarlett_master.exe) ||| Escolha o exe do jogo (game_scarlett_master.exe)
Downloading victory.exe... ||| Baixando o victory.exe...
The newest release has no victory.exe. ||| A versão mais nova não tem victory.exe.
Latest release: ||| Versão mais recente:
Click Install to download it. ||| Clique em Instalar para baixá-la.
Click Install to update. ||| Clique em Instalar para atualizar.
The game exe chosen at install was not found. Click Install and choose it again. ||| O exe do jogo escolhido na instalação não foi encontrado. Clique em Instalar e escolha-o de novo.
victory.exe exited with code {0}. ||| O victory.exe terminou com o código {0}.
Stopped. ||| Parado.
Installed for: ||| Instalado para:
the newest release has no worldsmith.dll. ||| a versão mais nova não tem worldsmith.dll.
Could not read the World Smith Trainer VI release page: ||| Não foi possível ler a página de versões do World Smith Trainer VI:
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Excluir o worldsmith.dll de: {0}? Os outros mods não são alterados.
Could not delete everything: ||| Não foi possível excluir tudo:
Victory-based runners ||| Runners baseados no Victory
Install worldsmith.dll into: ||| Instalar o worldsmith.dll em:
Downloading worldsmith.dll... ||| Baixando o worldsmith.dll...
Could not install World Smith Trainer VI: ||| Não foi possível instalar o World Smith Trainer VI:
Appearance ||| Aparência
Save appearance ||| Salvar aparência
Appearance saved. ||| Aparência salva.
Startup, window and tray ||| Inicialização, janela e bandeja
Startup ||| Inicialização
Start SimpLoaderVI with Windows ||| Iniciar o SimpLoaderVI com o Windows
Starts when you sign in to Windows (this Windows account only). ||| Inicia quando você entra no Windows (só nesta conta do Windows).
Start minimized to the tray ||| Iniciar minimizado na bandeja
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Quando o Windows inicia o SimpLoaderVI, ele abre só como ícone na bandeja. Clique no ícone para abri-lo.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| O Windows inicia um SimpLoaderVI de outra pasta. Desligue e ligue a chave para usar esta cópia.
Window and tray ||| Janela e bandeja
Minimize to the tray ||| Minimizar para a bandeja
Minimizing hides the window; click the tray icon to open it again. ||| Minimizar esconde a janela; clique no ícone da bandeja para abri-la de novo.
Close to the tray (use Exit to quit) ||| Fechar para a bandeja (use Sair para encerrar)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| O botão de fechar esconde a janela. Clique com o botão direito no ícone da bandeja e escolha Sair para encerrar.
Show SimpLoaderVI on the taskbar ||| Mostrar o SimpLoaderVI na barra de tarefas
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Desligado, só o ícone da bandeja aparece e minimizar sempre vai para a bandeja.
Ask before exiting ||| Perguntar antes de sair
SimpLoaderVI always asks when a game, loader or download is still running. ||| O SimpLoaderVI sempre pergunta quando um jogo, loader ou download ainda está em andamento.
Remember window size and position ||| Lembrar tamanho e posição da janela
Opens where you left it, on a screen that is still connected. ||| Abre onde você a deixou, numa tela que ainda esteja conectada.
Show tray notifications ||| Mostrar notificações da bandeja
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Um lembrete na primeira vez que a janela vai para a bandeja, e um aviso quando uma atualização é encontrada enquanto ela está escondida.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Só um SimpLoaderVI roda por vez: abri-lo de novo traz o que já está aberto para a frente. Um clique no ícone da bandeja abre ou esconde.
Exit SimpLoaderVI? ||| Sair do SimpLoaderVI?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| O SimpLoaderVI continua rodando na bandeja. Clique no ícone para abri-lo, ou com o botão direito para Sair.
Could not change starting with Windows: ||| Não foi possível alterar a inicialização com o Windows:
Saved. ||| Salvo.
SimpLoaderVI starts with Windows, in the tray. ||| O SimpLoaderVI inicia com o Windows, na bandeja.
SimpLoaderVI starts with Windows. ||| O SimpLoaderVI inicia com o Windows.
SimpLoaderVI does not start with Windows. ||| O SimpLoaderVI não inicia com o Windows.
SimpLoaderVI {0} is available. Open Settings to update. ||| O SimpLoaderVI {0} está disponível. Abra Configurações para atualizar.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| Roda ao lado do jogo. Instalar baixa o victory.exe na pasta do jogo definida em Configurações. ReVIctory Launcher o inicia sozinho; Launch With Arguments o inicia com o exe do jogo. A saída fica na aba ReVIctory do painel Atividade.
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Escolha um victory.exe que você colocou. A versão é encontrada pelo SHA-256; senão aparece como desconhecida.
Delete victory.exe in folder ||| Excluir victory.exe da pasta
Deletes the victory.exe in the game folder. ||| Exclui o victory.exe da pasta do jogo.
Delete everything about ReVIctory ||| Excluir tudo do ReVIctory
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| Exclui o victory.exe e a pasta revictory em %LOCALAPPDATA% (configurações, cache e saves).
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| Inicia victory.exe run <Game Exe> --execute, com o exe do jogo das Configurações.
Starts victory.exe on its own, with no arguments. ||| Inicia o victory.exe sozinho, sem argumentos.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Defina primeiro a pasta do jogo em Configurações. O victory.exe é baixado nela.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments precisa do exe do jogo. Defina-o em Configurações (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| Espere o victory.exe terminar.
Choose the victory.exe you added yourself ||| Escolha o victory.exe que você adicionou
The file must be victory.exe. ||| O arquivo precisa ser victory.exe.
Checking victory.exe against all releases... ||| Conferindo o victory.exe com todas as versões...
Stop the game before deleting victory.exe. ||| Pare o jogo antes de excluir o victory.exe.
There is no victory.exe to delete yet. Install it first. ||| Ainda não há victory.exe para excluir. Instale-o primeiro.
Delete victory.exe from {0}? ||| Excluir o victory.exe de {0}?
Your game files stay. Install it again from the Install menu. ||| Os arquivos do jogo ficam. Instale de novo pelo menu Instalar.
Could not delete victory.exe: ||| Não foi possível excluir o victory.exe:
Stop the game before deleting ReVIctory. ||| Pare o jogo antes de excluir o ReVIctory.
There is nothing to delete yet. Install it first. ||| Ainda não há nada para excluir. Instale primeiro.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| A pasta do ReVIctory {0} não pode ser excluída daqui: {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| Isto exclui para sempre o victory.exe e a pasta {0} inteira, com configurações, cache e saves. Não dá para desfazer. Continuar?
Could not delete everything about ReVIctory: ||| Não foi possível excluir tudo do ReVIctory:
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| As configurações da janela do ReVIctory, salvas em launcher.txt e overlay.txt em %LOCALAPPDATA%\revictory (só estas mudam; o resto de cada arquivo fica como está). O ReVIctory Launcher as usa no próximo início; o Launch With Arguments não.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Para mudar estas configurações, instale o ReVIctory e inicie-o uma vez com o ReVIctory Launcher. O arquivo de configurações é criado então.
Open launcher.txt ||| Abrir launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| O save que este runner carrega: seus próprios saves ou um instalado com o Auto Save. Carregar save o coloca na pasta de saves; seus saves são guardados e os atuais recebem backup antes.
Load save ||| Carregar save
ReVIctory saves folder ||| Pasta de saves do ReVIctory
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Encontrada automaticamente: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, ou save-profiles\<NAME> para o perfil de save com que o ReVIctory inicia. Se houver mais de um título, você pode escolher qual usar.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| O perfil de save com que o ReVIctory inicia: Default (seus próprios saves), um perfil criado no ReVIctory ou um save instalado com o Auto Save (ele vira um perfil). Nada é sobrescrito.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| Saves prontos da pasta saves de github.com/isaac-btw/AmericasLauncher. Instalar save selecionado coloca o escolhido no Darner, nos runners baseados no Victory ou no ReVIctory (como um perfil de save próprio). Seus saves atuais recebem backup antes de cada instalação (os 5 mais recentes são mantidos), então você pode escolher um para restaurar. Os saves instalados são guardados, então cada cartão de saves pode carregar um de novo como save padrão.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Para o Darner, os runners baseados no Victory e o ReVIctory. Instalar e Atualizar colocam o worldsmith.dll nas pastas de mods escolhidas; os outros mods não são tocados.
ReVIctory mods folder ||| Pasta de mods do ReVIctory
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Copia os arquivos de mods escolhidos (.dll e afins) para a pasta de mods do ReVIctory.
Copies a mod's folder into ReVIctory's mods folder. ||| Copia a pasta de um mod para a pasta de mods do ReVIctory.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| Exclui tudo dentro da pasta de mods do ReVIctory. A pasta em si fica.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| Vira um perfil de save próprio no ReVIctory, usado no próximo início. Os saves do ReVIctory ficam como estão.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| O ReVIctory já tem um perfil de save chamado {0}. Substituí-lo por este save? Ele recebe backup antes. Não o usa como está.
Settings saved to ||| Configurações salvas em
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| O launcher.txt ainda não existe. Inicie o ReVIctory uma vez com o ReVIctory Launcher: ele cria o arquivo.
installed save ||| save instalado
Start {0} once first, so its saves folder is created. ||| Inicie {0} uma vez primeiro, para que a pasta de saves seja criada.
Loading the save failed: ||| Falha ao carregar o save:
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| Nenhuma cópia dos seus próprios saves foi guardada, então não há nada para trazer de volta. Restaurar saves anteriores lista todos os backups.
Bring your own saves back into {0}? ||| Trazer seus próprios saves de volta para {0}?
The saves there now are backed up first, so you can restore them later. ||| Os saves que estão lá agora recebem backup antes, então você pode restaurá-los depois.
This save is no longer kept. Install it again from the Auto Save list. ||| Este save não está mais guardado. Instale-o de novo pela lista do Auto Save.
Load "{0}" into {1}? ||| Carregar "{0}" no {1}?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| Seus próprios saves são guardados, então você pode trazê-los de volta aqui. Os saves que estão lá agora recebem backup antes.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| O ReVIctory vai iniciar com o perfil de save {0} da próxima vez. Se a janela dele estiver aberta, feche-a antes.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Ainda não há pasta de saves. Execute o ReVIctory uma vez; a pasta é criada automaticamente.
{0} already loads this save. ||| {0} já carrega este save.
Default (your own saves) ||| Default (seus próprios saves)
Your own saves ||| Seus próprios saves
{0} now loads {1}. ||| {0} agora carrega {1}.
{0} loads your own saves again. ||| {0} carrega seus próprios saves de novo.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Salvo. O ReVIctory está em execução: feche-o e inicie-o de novo com o ReVIctory Launcher.
Saved. ReVIctory Launcher uses them at its next start. ||| Salvo. O ReVIctory Launcher as usa no próximo início.
Default save ||| Save padrão
Loading a save ||| Carregar um save
Output resolution ||| Resolução de saída
The size of the picture the game makes. Native uses your main monitor's size. ||| O tamanho da imagem que o jogo gera. Nativa usa o tamanho do seu monitor principal.
Frame cap ||| Limite de quadros
The highest frame rate the game runs at. ||| A taxa de quadros mais alta em que o jogo roda.
Series S mode ||| Modo Series S
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Roda o jogo como um Xbox Series S: no máximo 1920×1080 e configurações mais leves. Para placas com 8 GB de memória ou menos.
Ultrawide (Hor+) ||| Ultrawide (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| Mostra mais nas laterais em uma tela larga, em vez de esticar a imagem.
Runs the game in a window without borders that fills the screen. ||| Roda o jogo em uma janela sem bordas que preenche a tela.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Monta o ray tracing que o jogo usa. Mais lento e precisa de mais memória da placa.
PC quality ||| Qualidade de PC
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Sombras, névoa, água e detalhes mais leves que os do console, para mais quadros.
Upscaler ||| Upscaler
AMD FSR upscaling. Off keeps the game's own upscaler. ||| Upscaling AMD FSR. Desligado mantém o upscaler do próprio jogo.
FSR version ||| Versão do FSR
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| O FSR 4 fica melhor nas placas que o oferecem. O FSR 3.1 funciona em mais placas.
FSR frame generation ||| Geração de quadros FSR
Adds generated frames between the game's own for a smoother picture. ||| Adiciona quadros gerados entre os do jogo para uma imagem mais suave.
Use FSR 3.1 frame generation ||| Usar a geração de quadros do FSR 3.1
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| Geração de quadros pelo FSR 3.1 mesmo onde a do FSR 4 é oferecida.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| Upscaling NVIDIA DLSS no lugar do FSR. Só placas NVIDIA.
DLSS frame generation ||| Geração de quadros DLSS
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| Geração de quadros NVIDIA DLSS. Desligado usa a do AMD FSR. Só placas NVIDIA.
NVIDIA compatibility mode ||| Modo de compatibilidade NVIDIA
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| Configurações de que as placas NVIDIA precisam. O ReVIctory liga isso sozinho quando encontra uma placa NVIDIA.
Worker threads ||| Threads de trabalho
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| Em quantos threads da CPU o trabalho do jogo é dividido. Auto se ajusta à sua CPU.
In-place memory ||| Memória no lugar
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Mantém a memória do jogo no lugar em vez de copiá-la. Janelas + buffers é mais rápido, mas pode travar em algumas placas.
GPU (exact name) ||| GPU (nome exato)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Qual placa de vídeo roda o jogo, num PC com mais de uma. Vazio deixa o Windows escolher.
Fast path ||| Caminho rápido
ReVIctory's faster ways of sending work to the card. ||| As formas mais rápidas do ReVIctory de mandar trabalho para a placa.
Faster streaming ||| Streaming mais rápido
Loads the world's textures sooner. ||| Carrega as texturas do mundo mais cedo.
Soft pages ||| Páginas flexíveis
Lets the game's memory grow as it needs it. ||| Deixa a memória do jogo crescer conforme precisa.
GPU optimizations ||| Otimizações de GPU
Faster shaders and fewer waits on the card. ||| Shaders mais rápidos e menos esperas na placa.
Other ||| Outros
Button prompts ||| Ícones de botões
Which buttons the game shows in its hints. ||| Quais botões o jogo mostra nas dicas.
Extra settings ||| Configurações extras
NAME=value settings with ; between them. They go over all the others. For testing. ||| Configurações NOME=valor separadas por ;. Elas valem acima de todas as outras. Para testes.
Skip intro movie ||| Pular o vídeo de introdução
Skips the game's startup movie. Cutscenes still play. ||| Pula o vídeo de início do jogo. As cenas continuam sendo exibidas.
Prepare before each start ||| Preparar antes de cada início
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Traduz os shaders e aquece os pipelines do jogo antes de cada início. Inicia mais devagar, com menos engasgos.
Write a log ||| Gravar um log
Writes the play log in the logs folder. ||| Grava o log de jogo na pasta logs.
3840×2160 (4K, default) ||| 3840×2160 (4K, padrão)
Native (monitor) ||| Nativa (monitor)
Uncapped ||| Sem limite
Game's own upscaler ||| Upscaler do próprio jogo
Quality (1440p to 4K) ||| Qualidade (1440p para 4K)
Balanced (1270p to 4K) ||| Equilibrado (1270p para 4K)
Performance (1080p to 4K) ||| Desempenho (1080p para 4K)
Ultra Performance (720p to 4K) ||| Ultra desempenho (720p para 4K)
Native (100% native AA) ||| Nativa (AA nativo 100%)
Windows + buffers ||| Janelas + buffers
Xbox (default) ||| Xbox (padrão)
Off (FSR) ||| Desligado (FSR)
Series S mode outputs 1920×1080 at most. ||| O modo Series S sai no máximo em 1920×1080.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, padrão)
{0} (1920×1080 on Series S) ||| {0} (1920×1080 no Series S)
Native ||| Nativa
Autosave ||| Salvamento automático
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| Foi feita uma cópia dos seus saves e o save editado no Save Garage foi carregado em {0}.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Escolha o save para editar. O suporte do Save Garage a saves de PC é experimental: guarde a cópia que o SimpLoaderVI faz ao carregar o save editado.
Could not install Save Garage: ||| Não foi possível instalar o Save Garage:
Could not open the saves in Save Garage: ||| Não foi possível abrir os saves no Save Garage:
Could not remove Save Garage: ||| Não foi possível remover o Save Garage:
Could not start Save Garage: ||| Não foi possível iniciar o Save Garage:
Downloading Save Garage... ||| Baixando o Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Baixa o Save Garage mais recente para Windows e verifica a assinatura e o checksum antes de descompactar.
Edit in Save Garage ||| Editar no Save Garage
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Experimental. Envia estes saves ao Save Garage, deixa você escolher um e o abre no editor no seu navegador. Seus saves não são alterados.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Experimental. Traz para este runner o save que você editou e salvou no Save Garage. Antes é feita uma cópia dos seus saves atuais.
GitHub's checksum of the package differs from the signed one. ||| o checksum do GitHub para o pacote é diferente do assinado.
Handing the saves to Save Garage... ||| Enviando os saves ao Save Garage...
Installed: version {0}. ||| Instalado: versão {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Ele vira um novo perfil de saves do ReVIctory, {0}, usado na próxima inicialização. O perfil de origem fica como está.
Load edited save ||| Carregar save editado
Load the save edited in Save Garage ({0}) into {1}? ||| Carregar o save editado no Save Garage ({0}) em {1}?
Loading the edited save failed: ||| Falha ao carregar o save editado:
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| Nenhum save enviado daqui está aberto no Save Garage agora. Clique de novo em Editar no Save Garage.
Not installed. ||| Não instalado.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Só entram as edições que você salvou no Save Garage. Experimental: o Save Garage ainda não foi testado com saves de PC.
Open Save Garage ||| Abrir o Save Garage
Open in Save Garage ||| Abrir no Save Garage
Open in it: {0} ({1}). ||| Aberto nele: {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Primeiro clique em Editar no Save Garage no cartão de {0}, edite o save lá e clique em Salvar no Save Garage. Depois volte aqui.
Project page ||| Página do projeto
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| Remover o Save Garage do SimpLoaderVI? Só a pasta do programa é apagada:
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Os saves, downloads e backups dele em %LOCALAPPDATA%\SaveGarage são mantidos.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Remove a pasta do programa do Save Garage. Os saves e backups dele em %LOCALAPPDATA%\SaveGarage são mantidos.
Running. ||| Em execução.
Save Garage (experimental) ||| Save Garage (experimental)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| O Save Garage, do NotHGM, edita saves do modo história de GTA VI: dinheiro, munição, armas, a garagem, a lista de 100% e mais. É um programa separado: Instalar baixa o pacote oficial para Windows (cerca de 30 MB) e antes o verifica com os checksums assinados da versão. Use Editar no Save Garage em um cartão de saves acima para abrir nele os saves daquele runner. O suporte a saves de PC é experimental e ainda não foi testado, então guarde seus backups.
Save Garage did not make the edited save. ||| O Save Garage não criou o save editado.
Save Garage did not start. ||| O Save Garage não iniciou.
Save Garage found no story save it can open in these saves. ||| O Save Garage não encontrou nestes saves nenhum save de história que consiga abrir.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| O Save Garage ainda não está instalado. Primeiro clique em Instalar no cartão do Save Garage.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| O Save Garage está em execução. Pará-lo para atualizar? As edições não salvas lá serão perdidas.
Save Garage is up to date ({0}). ||| O Save Garage está atualizado ({0}).
Save Garage's folder is a link, so it is not started. ||| A pasta do Save Garage é um link, então ele não é iniciado.
Starting Save Garage... ||| Iniciando o Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| Inicia o Save Garage só neste computador e o abre no seu navegador.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Para o Save Garage iniciado por este app. Ele também para quando o SimpLoaderVI fecha.
The edited save is too large. ||| O save editado é grande demais.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Os saves atuais são copiados antes, para que você possa recuperá-los com Restaurar saves anteriores.
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| Os saves de {0} mudaram depois de abertos no Save Garage, provavelmente porque o jogo salvou. Carregar o save editado também substitui esses saves mais novos (eles são copiados antes). Carregar mesmo assim?
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} ainda não tem saves. Jogue até o jogo salvar uma vez e tente de novo.
Uninstall ||| Desinstalar
untitled ||| sem título
the newest release has no plain version number. ||| a versão mais recente não tem um número de versão simples.
the newest release has no signed Windows package. ||| a versão mais recente não tem um pacote assinado para Windows.
the signed list does not name the Windows package. ||| a lista assinada não cita o pacote para Windows.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| Outro save está aberto no Save Garage. Fechá-lo e abrir este? As edições não salvas lá serão perdidas.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| O Save Garage precisa do arquivo de chaves para abrir estes saves. Na página do Save Garage que abre agora, escolha Download the key file (ou Load the file myself) e clique de novo em Editar no Save Garage.
■  Stop Game ||| ■  Parar jogo
Open Release ||| Abrir versão
Loader exited with code {0}. Programs it started separately may still be running. ||| O loader terminou com o código {0}. Programas que ele iniciou separadamente ainda podem estar em execução.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Novas versões são publicadas como downloads de versão.
{0} could not be loaded from this build, so headings use the interface font. ||| Não foi possível carregar {0} nesta versão, então os títulos usam a fonte da interface.
FSR 4 (experimental) ||| FSR 4 (experimental)
Save Garage could not finish: ||| O Save Garage não conseguiu concluir:
Arguments cannot contain & | < > ^ or line breaks. ||| Os argumentos não podem conter & | < > ^ nem quebras de linha.
A quote (") is not closed. ||| Uma aspa (") não foi fechada.
Too long (the limit is 4,096 characters). ||| Longo demais (o limite é de 4.096 caracteres).
Standalone program. Opens its repository on git.gtahub.st. ||| Programa independente. Abre o repositório dele no git.gtahub.st.
Open site ↗ ||| Abrir site ↗
Screen effects ||| Efeitos de tela
Vignette ||| Vinheta
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| A vinheta da própria imagem. Desativado a remove. Ativado é a do jogo. Requer reiniciar.
Aim and speed vignette ||| Vinheta de mira e velocidade
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| A vinheta mais escura ao mirar ou se mover rápido. Desativado a remove; a medição de exposição fica como está nesses momentos. Ativado é a do jogo. Requer reiniciar.
Dark screen edges ||| Bordas escuras da tela
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| O escurecimento no topo, embaixo e nas laterais. Desativado o remove. Ativado é o do jogo. Requer reiniciar.
Screen overlay ||| Sobreposição de tela
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| A textura em tela cheia sobre a imagem. Desativado a remove. Ativado é a do jogo. Requer reiniciar.
Lens flare ||| Reflexo de lente
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Reflexo de lente. Desativado o remove. Altera o executável 1.0.2.1; outras versões não são tocadas. Ativado é o do jogo. Requer reiniciar.
Depth of field ||| Profundidade de campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| O desfoque do que está mais perto ou mais longe que o foco. Desativado o remove. Ativado é o do jogo. Requer reiniciar.
ASPECT RATIO (Series X 1440p picture) ||| PROPORÇÃO (imagem 1440p do Series X)
Change folder ||| Alterar pasta
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Escolha a pasta onde está o darner.exe (a pasta com o exe do jogo). Nada é baixado.
No darner.exe is in that folder yet. Click Install to download it there. ||| Ainda não há darner.exe nessa pasta. Clique em Instalar para baixá-lo lá.
A file did not unpack completely: ||| Um arquivo não foi descompactado por completo:
Installing {0} ||| Instalando {0}
Updating {0} ||| Atualizando {0}
kept ||| mantido
That backup is kept: it is never removed automatically. ||| Esse backup é mantido: nunca é removido automaticamente.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Esse backup não é mais mantido: será removido quando ficar antigo, como os outros.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| A atualização do SimpLoaderVI de v{0} para v{1} não terminou, então há arquivos das duas versões. Restaurar a v{0} agora e reiniciar?
The zip has a suspicious compression ratio: ||| O zip tem uma taxa de compressão suspeita:
The zip has no vicex.dll. ||| O zip não contém vicex.dll.
The zip has too many entries. ||| O zip tem entradas demais.
The zip holds a link: ||| O zip contém um link:
The zip is too large once unpacked. ||| O zip fica grande demais depois de descompactado.
Unsafe path in the zip: ||| Caminho inseguro no zip:
Restore failed: ||| A restauração falhou:
{0} finished. ||| {0} concluído.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0} não foi concluído. Abra o SimpLoaderVI para ver o motivo.
Copy support info ||| Copiar informações de suporte
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Copia as versões e o que está instalado para um relatório de erro. Não inclui nomes, pastas nem saves.
Support info copied. Paste it into your bug report. ||| Informações de suporte copiadas. Cole-as no seu relatório de erro.
The clipboard is busy. Try again. ||| A área de transferência está ocupada. Tente novamente.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Escolha o backup a restaurar. Antes é feito um backup dos seus saves atuais, então você pode desfazer. Manter ou deixar de manter marca um backup para que nunca seja removido automaticamente.
Keep or stop keeping ||| Manter ou deixar de manter
The original backup is always kept. ||| O backup original é sempre mantido.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {0} da versão {1} não é o mesmo arquivo de quando foi baixado antes, então não foi instalado. A versão pode ter sido substituída: confira a página de versões.
Saves folder ||| Pasta de saves
Copy saves ||| Copiar saves
COPY SAVES TO ANOTHER RUNNER ||| COPIAR SAVES PARA OUTRO RUNNER
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| De quem são os saves que este cartão mostra: Darner, os runners baseados no Victory (compartilham uma pasta de saves) ou ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| De quem são os mods que este cartão mostra: Darner, os runners baseados no Victory (compartilham uma pasta de mods) ou ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| O runner que recebe uma cópia destes saves, para que seu progresso passe para ele.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Copia os saves acima para o runner escolhido. Antes é feito um backup dos saves dele, então você pode restaurá-los. Estes saves não são alterados.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Copia os arquivos de mods que você escolher (.dll e afins) para a pasta de mods deste runner.
Copies a mod's folder into this runner's mods folder. ||| Copia a pasta de um mod para a pasta de mods deste runner.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Exclui todos os mods deste runner, inclusive os desativados. A pasta de mods continua.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Desmarque um mod para desativá-lo: ele vai para a pasta mods.disabled ao lado da pasta de mods, então o runner não o carrega. Marque-o para ativá-lo de novo. Você também pode soltar arquivos e pastas de mods neste cartão para adicioná-los; os originais ficam onde estão.
{0} has no saves to copy yet. ||| {0} ainda não tem saves para copiar.
the {0} save profile of ReVIctory ||| o perfil de save {0} do ReVIctory
Copy the saves of {0} into {1}? ||| Copiar os saves de {0} para {1}?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| Os saves de {0} foram copiados para {1}. Os saves que estavam lá têm backup.
Copying the saves failed: ||| A cópia dos saves falhou:
There is already a mod called {0} in {1}. Remove one of them first. ||| Já existe um mod chamado {0} em {1}. Remova um deles primeiro.
On: the runner loads it. Untick to turn it off. ||| Ativado: o runner o carrega. Desmarque para desativar.
Off: kept in mods.disabled. Tick to turn it on. ||| Desativado: guardado em mods.disabled. Marque para ativar.
Mods: {0} on, {1} off. ||| Mods: {0} ativados, {1} desativados.
The first {0} are listed. ||| Os primeiros {0} são listados.
The mod could not be moved: ||| Não foi possível mover o mod:
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| Excluir permanentemente todos os mods de {0}, inclusive os desativados? Não dá para desfazer.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| Saves prontos da pasta saves de github.com/isaac-btw/AmericasLauncher. Instalar save selecionado coloca o escolhido no Darner, nos runners baseados no Victory ou no ReVIctory (como um perfil de save próprio). Seus saves atuais recebem backup antes de cada instalação (os 5 mais recentes são mantidos), então você pode escolher um para restaurar. Os saves instalados são guardados, então o cartão de saves pode carregar um de novo como save padrão de um runner.
Move your settings ||| Levar suas configurações
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Exportar salva suas configurações, opções de inicialização e loaders em um arquivo, para um PC novo ou para compartilhar sua configuração. Saves, mods e downloads não entram. Importar aplica tudo; pastas que não existem neste PC ficam como estão.
Export settings... ||| Exportar configurações...
Import settings... ||| Importar configurações...
Export settings ||| Exportar configurações
Import settings ||| Importar configurações
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Salva suas configurações, opções de inicialização e loaders em um arquivo .zip. Ele contém as pastas que você escolheu, que podem incluir seu nome de usuário do Windows: confira antes de compartilhar.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Aplica as configurações, opções de inicialização e loaders de um arquivo exportado e depois reinicia o SimpLoaderVI.
SimpLoaderVI settings ||| Configurações do SimpLoaderVI
Settings exported to {0}. ||| Configurações exportadas para {0}.
The settings could not be exported: ||| Não foi possível exportar as configurações:
The settings could not be imported: ||| Não foi possível importar as configurações:
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| Aplicar as configurações, opções de inicialização e loaders deste arquivo? O SimpLoaderVI reinicia para usá-los.
Loaders in the file: {0}. ||| Loaders no arquivo: {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| {0} deles apontam para um programa que não está neste PC; corrija-os na página Loaders.
These folders are not on this PC, so the ones set here stay: ||| Estas pastas não estão neste PC, então as definidas aqui continuam:
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Configurações importadas. Feche e abra o SimpLoaderVI de novo para usar todas.
Launch from the tray menu ||| Iniciar pelo menu da bandeja
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Adiciona Iniciar e o nome do runner ao menu do clique direito do ícone da bandeja, para iniciá-lo sem abrir a janela.
The tray menu launches nothing. ||| O menu da bandeja não inicia nada.
Right-click the tray icon and choose Launch {0}. ||| Clique com o botão direito no ícone da bandeja e escolha Iniciar {0}.
Launch {0} ||| Iniciar {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} ainda não está instalado: instale-o aqui e depois o menu da bandeja poderá iniciá-lo.
Other runners ||| Outros runners
Other runners: Custom Runners and the runners built from source ||| Outros runners: runners personalizados e os compilados a partir do código-fonte
YOUR GAME ||| SEU JOGO
Restore previous build ||| Restaurar a compilação anterior
Show more ||| Mostrar mais
Show less ||| Mostrar menos
Shows the notes of the last five versions ||| Mostra as notas das últimas cinco versões
Shows only the newest version's notes ||| Mostra apenas as notas da versão mais recente
Full release history on GitHub ||| Histórico completo de versões no GitHub
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Antes Nvidia - VIctory: agora se chama Darner, mas funciona do mesmo jeito. Melhor com Nvidia. Instalar baixa o darner.exe mais recente das versões do Darner em git.gtahub.st; Iniciar jogo o inicia; a saída aparece na aba Darner do painel Atividade.
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Abre o painel Atividade na saída do ReVIctory (Ctrl+J).
Use ||| Usar
Puts this preset's arguments and variables in the boxes below ||| Coloca os argumentos e variáveis desta predefinição nos campos abaixo
Save as preset… ||| Salvar como predefinição…
Saves the selected runner's arguments and variables under a name ||| Salva com um nome os argumentos e variáveis do executor selecionado
Deletes this preset ||| Exclui esta predefinição
Clean build files ||| Limpar arquivos de compilação
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Exclui os arquivos que sobraram da compilação. O runner continua funcionando; a próxima compilação demora mais.
Delete previous build ||| Excluir a compilação anterior
Deletes the build kept for Restore previous build. ||| Exclui a compilação guardada para Restaurar a compilação anterior.
Back up saves before updates ||| Backup dos saves antes das atualizações
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Antes de atualizar um runner, os saves são copiados para um backup e a cópia é verificada. Se o backup falhar, a atualização para.
Drag to resize ||| Arraste para redimensionar
Report a problem ||| Relatar um problema
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Abre uma issue no GitHub com este log. Os dados pessoais ficam ocultos e você vê tudo antes de enviar.
Open in its own window ||| Abrir em uma janela própria
Dock ||| Encaixar
Put the Activity panel back in the main window ||| Coloca o painel Atividade de volta na janela principal
Using the preset {0}. ||| Usando a predefinição {0}.
Save as preset ||| Salvar como predefinição
Preset name ||| Nome da predefinição
A preset name can be at most {0} characters. ||| O nome de uma predefinição pode ter no máximo {0} caracteres.
Replace the preset {0}? ||| Substituir a predefinição {0}?
A runner can have at most {0} presets. Delete one first. ||| Um runner pode ter no máximo {0} predefinições. Exclua uma primeiro.
Saved the preset {0}. ||| Predefinição {0} salva.
Delete the preset {0}? ||| Excluir a predefinição {0}?
Deleted the preset {0}. ||| Predefinição {0} excluída.
Before the first install ||| Antes da primeira instalação
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} é feito por outras pessoas, não pelo SimpLoaderVI. Ele é baixado de:
Nobody here checks its code. Install it only if you trust where it comes from. ||| Ninguém aqui verifica o código dele. Instale apenas se você confia na origem.
Install {0}? ||| Instalar {0}?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Backup: ainda não há saves para copiar.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Saves copiados e verificados antes da atualização ({0} título(s)). Restaure-os na página Saves.
The saves could not be backed up, so the update was stopped: ||| Não foi possível fazer backup dos saves, então a atualização foi interrompida:
The saves could not be backed up, so {0} was not updated. ||| Não foi possível fazer backup dos saves, então {0} não foi atualizado.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Se isso continuar, use Relatar um problema no topo do painel Atividade. Você vê tudo antes de qualquer envio.
Open GitHub issue ||| Abrir issue no GitHub
Copy ||| Copiar
The browser could not be opened. Use Copy and paste the text into a new issue. ||| Não foi possível abrir o navegador. Use Copiar e cole o texto em uma nova issue.
Copied ||| Copiado
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Isto abre uma nova issue no GitHub com o texto abaixo. Pastas, nomes de usuário e de computador, endereços MAC e IDs do Steam ficam ocultos. Nada é enviado até você clicar em Submit no GitHub, e antes você pode alterar o texto lá.
Build files ||| Arquivos de compilação
No previous build ||| Nenhuma compilação anterior
Previous build ||| Compilação anterior
Delete {0}'s build files? ||| Excluir os arquivos de compilação de {0}?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| O runner continua funcionando. A próxima atualização ou compilação demora mais, porque eles são criados de novo.
Could not delete {0}'s build files: {1} ||| Não foi possível excluir os arquivos de compilação de {0}: {1}
Could not delete {0}'s previous build: {1} ||| Não foi possível excluir a compilação anterior de {0}: {1}
{0}'s previous build ||| a compilação anterior de {0}
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Volta para a compilação de antes da última atualização. A compilação atual é guardada, então dá para desfazer do mesmo jeito.
Go back to {0}'s previous build? ||| Voltar para a compilação anterior de {0}?
The current build is kept in its place, so this can be undone the same way. ||| A compilação atual é guardada no lugar dela, então dá para desfazer do mesmo jeito.
Could not restore {0}'s previous build: {1} ||| Não foi possível restaurar a compilação anterior de {0}: {1}
{0}: the previous build is back in use. ||| {0}: a compilação anterior voltou a ser usada.
PRESETS ||| PREDEFINIÇÕES
""";
}
