// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Simplified Chinese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string ZhData = """
- New Update available ||| - 有新的更新可用
Minimize ||| 最小化
Maximize / Restore ||| 最大化 / 还原
Close ||| 关闭
Github Page ||| GitHub 页面
Home ||| 主页
Launch ||| 启动
Save ||| 保存
Mods ||| 模组
Port Status ||| 移植进度
Runners ||| 运行器
Settings ||| 设置
Language ||| 语言
A new launcher update is available ||| 启动器有新版本可用
Questions & Requests? ||| 有问题与建议？
Click here ||| 点击这里
Rename this runner ||| 重命名此运行器
Launch options for this runner ||| 此运行器的启动选项
Runner Status ||| 运行器状态
Please select a runner ||| 请选择运行器
Runner Settings ||| 运行器设置
GPU: Off ||| GPU：关闭
Console: N/A ||| 主机：不适用
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| 选择你的显卡（AMD、Nvidia 或关闭）。关闭时，推荐设置将被禁用。
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| 点击可在此运行器的 Xbox Series X、Xbox Series S 和关闭之间循环切换。
↻  Update Source ||| ↻  更新源码
Download or update the runner's source with git. Nothing is built or run. ||| 使用 git 下载或更新运行器的源码。不会构建或运行任何内容。
Install / Update ||| 安装 / 更新
⚙  Build ||| ⚙  构建
Build the source that is already downloaded. The source is not updated. ||| 构建已下载的源码。不会更新源码。
▶  Launch Game ||| ▶  启动游戏
Emulator version: - ||| 模拟器版本：-
Emulator version: not installed ||| 模拟器版本：未安装
Emulator version: unknown ||| 模拟器版本：未知
Emulator version: {0} ||| 模拟器版本：{0}
Source: {0} · not built yet ||| 源码：{0} · 尚未构建
Source: {0} · built: {1} ||| 源码：{0} · 已构建：{1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| 尚未选择游戏文件夹和游戏可执行文件。请在设置中选择。
Send ||| 发送
Git is unavailable ||| Git 不可用
Downloaded, not built ||| 已下载，未构建
Not installed ||| 未安装
Checking for updates... ||| 正在检查更新...
Source newer than build ||| 源码比构建版本新
Up to date ||| 已是最新
New update available ||| 有新的更新可用
Could not check for updates ||| 无法检查更新
Best with Both ||| 最佳搭配：两者
Best with AMD ||| 最佳搭配：AMD
Best with Nvidia ||| 最佳搭配：Nvidia
Best with Unknown ||| 最佳搭配：未知
Custom GitHub Repository ||| 自定义 GitHub 仓库
Green: Runner is installed and up to date. ||| 绿色：运行器已安装且为最新。
Red: Runner repository was deleted or is no longer working. ||| 红色：运行器仓库已被删除或已失效。
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| 黄色：上游有新源码（更新源码），或已下载但尚未构建（构建）。
Yellow: Runner is installed, but an update is available. ||| 黄色：运行器已安装，但有可用更新。
Black: Runner is not built yet. ||| 黑色：运行器尚未构建。
Black: Runner is not installed yet. ||| 黑色：运行器尚未安装。
Welcome to Americas Launcher ||| 欢迎使用 Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| 安装一个运行器，选择你的设置，然后启动你自己的游戏副本。本启动器永久免费。
Quick Play ||| 快速开始
Start setup ||| 开始配置
Check Update ||| 检查更新
Build ||| 构建
Play ||| 开始游戏
Update ||| 更新
Quick Play settings ||| 快速开始设置
Change Settings ||| 更改设置
New Setup ||| 新建配置
Delete Setup ||| 删除配置
Planned / Future Updates ||| 计划 / 未来更新
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  更多启动器语言将陆续添加（英语、俄语、西班牙语、法语、土耳其语、波兰语、葡萄牙语和简体中文已可用）。
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  将加入 Kelvaroq 运行器。它仍由其开发者制作中，发布后会加入这里。
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  将支持运行器更新，启动器也会随之保持最新。
Release Notes ||| 更新日志
Buy me a coffee ||| 请我喝杯咖啡
Runner: {0}. Check Update, Build, then Play. ||| 运行器：{0}。请依次检查更新、构建，然后开始游戏。
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| 只需配置一次：选择运行器及其设置。之后只需检查更新、构建和开始游戏。
Darner has nothing to build: Update downloads darner.exe. ||| Darner 无需构建：更新会直接下载 darner.exe。
Setup saved. Press Check Update. ||| 配置已保存。请按检查更新。
Checking... ||| 正在检查...
darner.exe is not downloaded yet. Press Update. ||| darner.exe 尚未下载。请按更新。
A new release is available ({0}). Press Update. ||| 有新版本可用（{0}）。请按更新。
A new release is available. Press Update. ||| 有新版本可用。请按更新。
Up to date. ||| 已是最新。
Not installed yet. Press Update to download it, then Build. ||| 尚未安装。请按更新下载，然后构建。
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| 此自定义运行器还没有 GitHub 网址。请使用齿轮 > 更改设置。
Could not read the latest release. ||| 无法读取最新版本。
Could not check (offline or git missing). ||| 无法检查（离线或缺少 git）。
Could not check: {0} ||| 无法检查：{0}
Rename runner ||| 重命名运行器
Name for this Custom Runner: ||| 此自定义运行器的名称：
OK ||| 确定
Cancel ||| 取消
Next ||| 下一步
1. Choose the runner for Quick Play: ||| 1. 选择用于快速开始的运行器：
Darner: DLSS settings ||| Darner：DLSS 设置
{0}: Custom Runner settings ||| {0}：自定义运行器设置
{0}: Recommended settings & Launch options ||| {0}：推荐设置与启动选项
Save and finish setup ||| 保存并完成配置
Save and close ||| 保存并关闭
Enter the GitHub URL of this Custom Runner first. ||| 请先输入此自定义运行器的 GitHub 网址。
Delete the Quick Play setup? Installed runners and their settings are kept. ||| 删除快速开始配置？已安装的运行器及其设置会保留。
Start a new setup? It replaces the current one. ||| 开始新的配置？它将替换当前配置。
  by TrustNo1-Coder |||   作者：TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| 原为 Nvidia - VIctory：已更名为 Darner，但运行方式不变。搭配 Nvidia 效果最佳。安装会从 git.gtahub.st 上的 Darner 发布页下载最新的 darner.exe；使用帧生成开始游戏会启动它并在下方显示日志。
1. Get the runner ||| 1. 获取运行器
Install ▾ ||| 安装 ▾
Install last ||| 安装最新版
Install old ||| 安装旧版
Downloads the newest darner.exe. ||| 下载最新的 darner.exe。
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| 安装最新版会下载最新的 darner.exe。安装旧版可选择较早的版本。两者都会询问保存位置。
Pick an earlier release of darner.exe, for when the newest one is broken. ||| 选择较早的 darner.exe 版本，用于最新版出现问题时。
Install an older version ||| 安装旧版本
Choose a release of darner.exe to download: ||| 选择要下载的 darner.exe 版本：
Loading releases... ||| 正在加载版本列表...
Could not load the releases: {0} ||| 无法加载版本列表：{0}
No releases with a darner.exe were found. ||| 未找到包含 darner.exe 的版本。
{0}  (installed) ||| {0}  （已安装）
Checks whether the runner has a newer release. ||| 检查运行器是否有更新的版本。
2. Play ||| 2. 开始游戏
Play with Framegen ||| 使用帧生成开始游戏
Starts the downloaded darner.exe. ||| 启动已下载的 darner.exe。
Stop ||| 停止
3. DLSS settings ||| 3. DLSS 设置
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| 与游戏内 F1 菜单相同的设置，保存到 darner-settings.txt（只修改这些项，文件其余内容保持不变）。在下次启动时生效。
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| 要更改这些设置，请安装 Darner 运行器并运行一次游戏。运行时设置文件会自动创建。
FRAME GEN TYPE ||| 帧生成类型
FRAME RATE CAP ||| 帧率上限
CONSOLE ||| 主机模式
SERIES X PICTURE ||| Series X 画面
SERIES S PICTURE (sets the DLSS mode) ||| Series S 画面（设置 DLSS 模式）
DLSS MODEL ||| DLSS 模型
MFG Unlocker (mod, RTX 20/30) ||| 多帧生成（MFG）解锁器（模组，RTX 20/30）
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| 非本项目提供的模组：在 RTX 20/30 系列显卡上启用 DLSS 帧生成。
FPS at the top ||| 顶部显示帧率
Shows the frame rate at the top of the picture. ||| 在画面顶部显示帧率。
Stats panel (F3) ||| 统计面板（F3）
The stats panel in the game. ||| 游戏内的统计面板。
Fullscreen (no border) ||| 全屏（无边框）
Mouse capture ||| 鼠标捕获
Mouse and keyboard ||| 鼠标和键盘
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| 使用鼠标和键盘游玩（游戏内 F1 > 按键绑定可更改按键）。
Keybinds ||| 按键绑定
Preload shaders (next start only) ||| 预加载着色器（仅下次启动）
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| 在游戏启动前生成所有着色器：需要一些时间，可能很久。仅在下次使用帧生成开始游戏时执行一次。
Other settings ||| 其他设置
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| 游戏 F1 菜单的其余部分：画面微调、控制方式和性能开关，使用同一个“保存设置”按钮保存。
Save settings ||| 保存设置
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| 提示：进入游戏后，按 F1 打开游戏自身的设置菜单（DLSS、帧生成、帧率上限等）。
Log ||| 日志
Installed: {0} (release {1}) ||| 已安装：{0}（版本 {1}）
Installed: {0} ||| 已安装：{0}
Not installed yet. Click Install. ||| 尚未安装。请点击安装。
Downloading darner.exe... ||| 正在下载 darner.exe...
Downloading darner.exe... {n0}% ||| 正在下载 darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| 正在下载 darner.exe... {n0} MB
Install failed: {0} ||| 安装失败：{0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| 最新版本：{0}。已安装版本未知：点击安装以更新。
Up to date (release {0}). ||| 已是最新（版本 {0}）。
An update is available ({0} -> {1}). Click Install to update. ||| 有可用更新（{0} -> {1}）。点击安装以更新。
Could not check (offline?). ||| 无法检查（离线？）。
Loaded from {0} ||| 已从 {0} 加载
Saved. Applies at the next start of darner.exe. ||| 已保存。在下次启动 darner.exe 时生效。
Could not save: {0} ||| 无法保存：{0}
Choose the folder with your game files and exe ||| 选择包含游戏文件和可执行文件的文件夹
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe 必须下载到包含游戏文件和游戏可执行文件的文件夹（即包含 game_scarlett_master.exe 的文件夹）。
Next, choose that folder. ||| 接下来，选择该文件夹。
Mouse and keyboard defaults (Darner) ||| 鼠标和键盘默认值（Darner）
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。按键保存在 {0} 的 bindings.ini 中。
Sensitivity ||| 灵敏度
Move up ||| 向上移动
Move down ||| 向下移动
Move left ||| 向左移动
Move right ||| 向右移动
Right trigger (RT) ||| 右扳机（RT）
Left trigger (LT) ||| 左扳机（LT）
Left bumper (LB) ||| 左肩键（LB）
Right bumper (RB) ||| 右肩键（RB）
Left stick click (LS) ||| 左摇杆按下（LS）
Right stick click (RS) ||| 右摇杆按下（RS）
Menu ||| 菜单
View ||| 视图
D-pad up ||| 方向键上
D-pad down ||| 方向键下
D-pad left ||| 方向键左
D-pad right ||| 方向键右
Data is fetched live from  ||| 数据实时获取自 
Loading... ||| 正在加载...
Refresh ||| 刷新
Overall progress · closest effort to playable ||| 总体进度 · 最接近可玩程度
Top 3 avg: --% ||| 前 3 平均：--%
Top 3 avg: {0}% · Reached: {1} ||| 前 3 平均：{0}% · 已达成：{1}
Story progress ||| 剧情进度
Rendering ||| 渲染
Performance ||| 性能
Stability ||| 稳定性
What changed ||| 更新内容
Click any runner to open its GitHub repository in your browser. ||| 点击任意运行器，在浏览器中打开其 GitHub 仓库。
Open GitHub ↗ ||| 打开 GitHub ↗
Standalone program. Opens its GitHub repository. ||| 独立程序。打开其 GitHub 仓库。
Report a test ||| 报告测试结果
Failed to load: {0} ||| 加载失败：{0}
All Victory-based runners support this page. ||| 所有基于 Victory 的运行器都支持此页面。
Save folder ||| 存档文件夹
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| 自动查找：%LOCALAPPDATA%\darner\data\<TITLE_ID>\saves。每台电脑的标题 ID 不同，因此启动器会为你查找。如果有多个，你可以选择要使用的标题。
Open save folder ||| 打开存档文件夹
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| 还没有存档文件夹。请安装 Darner 运行器并运行一次游戏；文件夹会自动创建。
Only works with the Darner based runner. ||| 仅适用于基于 Darner 的运行器。
Mods folder ||| 模组文件夹
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods。若不存在，启动器会创建它。运行器会在下次启动时加载其中的每个 .dll。此处无法更改文件夹。
Open mods folder ||| 打开模组文件夹
No mods are installed. ||| 未安装任何模组。
Installed in the mods folder: {0} ||| 模组文件夹中已安装：{0}
The mods folder could not be created: {0} ||| 无法创建模组文件夹：{0}
Open folder ||| 打开文件夹
Could not open the folder: {0} ||| 无法打开文件夹：{0}
Configure your game directory, executable path, storage, and launcher updates. ||| 配置游戏目录、可执行文件路径、存储和启动器更新。
Auto Update: OFF ||| 自动更新：关闭
Auto Update: ON ||| 自动更新：开启
Current version ||| 当前版本
Current version: v{0} ||| 当前版本：v{0}
Update Now ||| 立即更新
Game Folder ||| 游戏文件夹
Select Game Folder ||| 选择游戏文件夹
Game Executable ||| 游戏可执行文件
Select Game Exe ||| 选择游戏可执行文件
Custom Runners ||| 自定义运行器
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| 三个自定义运行器槽位。输入 GitHub 仓库网址，末尾不要带 .git。示例：https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| 推荐设置与启动选项
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| 各运行器项目推荐的设置（在启动页面选择你的 GPU），以及你自己为其添加的额外参数和变量。你的设置优先于推荐设置。
Recommended settings ||| 推荐设置
Recommended settings: ON ||| 推荐设置：开启
Recommended settings: OFF ||| 推荐设置：关闭
Launch options ||| 启动选项
RUNNER ||| 运行器
EXTRA ARGUMENTS ||| 额外参数
Added after the runner's own arguments, e.g. --console series-s ||| 添加在运行器自身参数之后，例如 --console series-s
ENVIRONMENT VARIABLES ||| 环境变量
Name ||| 名称
Value ||| 值
Remove ||| 移除
None yet. Add one, or paste a list of NAME=value lines. ||| 还没有。添加一个，或粘贴多行 NAME=value 列表。
+ Add ||| + 添加
Add a variable ||| 添加变量
Paste list ||| 粘贴列表
Add NAME=value lines from the clipboard ||| 从剪贴板添加 NAME=value 行
Copy list ||| 复制列表
Copy these variables as NAME=value lines ||| 将这些变量复制为 NAME=value 行
Remove all ||| 全部移除
Remove every variable for this runner ||| 移除此运行器的所有变量
Storage & Cache ||| 存储与缓存
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| 已安装的运行器、管线 / 着色器缓存和自定义文件夹。酷启会重置所有内容。
Cool Start (Reset) ||| 酷启（重置）
Delete all runners, cache, and Americas Launcher local files to start fresh ||| 删除所有运行器、缓存和 Americas Launcher 本地文件，以全新状态开始
Refresh Sizes ||| 刷新大小
Custom Directories ||| 自定义目录
Runners Folder ||| 运行器文件夹
Browse... ||| 浏览...
Reset ||| 重置
Pipeline Cache ||| 管线缓存
Pipeline / Shader Cache ||| 管线 / 着色器缓存
Delete Cache ||| 删除缓存
Installed Runners ||| 已安装的运行器
Delete ||| 删除
Review Before Build: OFF ||| 构建前审查：关闭
Review Before Build: ON ||| 构建前审查：开启
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| 将安装 / 更新拆分为“更新源码”（用 git 下载运行器，不构建也不运行）和“构建”（构建已下载的源码，不更新），以便在构建前检查运行器的新代码。
Select Custom Runners Directory ||| 选择自定义运行器目录
Select Custom Pipeline / Shader Cache Directory ||| 选择自定义管线 / 着色器缓存目录
Select the game folder ||| 选择游戏文件夹
Select the game exe (Game.exe) ||| 选择游戏可执行文件（Game.exe）
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner 的推荐设置已禁用（运行器自行管理设置）。
GPU is set to Off — recommended settings are disabled. ||| GPU 已设为关闭——推荐设置已禁用。
This runner has no recommended settings. ||| 此运行器没有推荐设置。
Arguments: {0} ||| 参数：{0}
Environment variables: none. ||| 环境变量：无。
Environment variables: ||| 环境变量：
No runners are installed yet. Install one on the Launch page first. ||| 尚未安装任何运行器。请先在启动页面安装一个。
Nothing to paste: copy lines like NAME=value first. ||| 没有可粘贴的内容：请先复制 NAME=value 格式的行。
Nothing to copy yet. ||| 还没有可复制的内容。
Copied {n0} variable(s) to the clipboard. ||| 已将 {n0} 个变量复制到剪贴板。
Could not copy: {0} ||| 无法复制：{0}
Not saved: {0} ||| 未保存：{0}
Saved. No launch options. It starts normally. ||| 已保存。没有启动选项。将正常启动。
No launch options. It starts normally. ||| 没有启动选项。将正常启动。
Saved. {n0} variable(s), arguments: {1}. ||| 已保存。{n0} 个变量，参数：{1}。
Saved. {n0} variable(s). ||| 已保存。{n0} 个变量。
{n0} variable(s), arguments: {1}. ||| {n0} 个变量，参数：{1}。
{n0} variable(s). ||| {n0} 个变量。
Add a name. ||| 请输入名称。
A name cannot contain =. ||| 名称不能包含 =。
This name is already in a row above. ||| 该名称已在上方某行中存在。
No releases published yet (current: v{0}). ||| 尚未发布任何版本（当前：v{0}）。
Update available: {0} (current: v{1}). ||| 有可用更新：{0}（当前：v{1}）。
You are up to date (v{0}). ||| 已是最新（v{0}）。
Latest release: {0} (current: v{1}). ||| 最新版本：{0}（当前：v{1}）。
Could not check for updates: {0} ||| 无法检查更新：{0}
Update failed: {0} ||| 更新失败：{0}
Update {0} found, but its download is not ready yet. ||| 发现更新 {0}，但其下载尚未准备好。
Updating to {0}... the launcher restarts by itself. ||| 正在更新到 {0}... 启动器会自动重启。
Updating to {0}: {1} ||| 正在更新到 {0}：{1}
Auto Update failed: {0} ||| 自动更新失败：{0}
Downloading update... ||| 正在下载更新...
Extracting update... ||| 正在解压更新...
Restarting launcher... ||| 正在重启启动器...
Error ||| 错误
Cool Start (Clean Reset) ||| 酷启（完全重置）
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| 酷启将删除所有已安装的运行器（Victory / XCL）、管线/着色器缓存，并重置 Americas Launcher 本地文件。
Are you sure you want to start fresh? ||| 确定要重新开始吗？
Cool Start complete. All runners and local files have been reset. ||| 酷启完成。所有运行器和本地文件已重置。
Cool Start failed: {0} ||| 酷启失败：{0}
Remove all {n0} environment variable(s) for {1}? ||| 要移除 {n0} 个环境变量（{1}）吗？
Remove all variables ||| 移除所有变量
Failed to delete pipeline cache: {0} ||| 删除管线缓存失败：{0}
Failed to delete {0}: {1} ||| 删除 {0} 失败：{1}
No GitHub URL is set for this runner yet. ||| 此运行器尚未设置 GitHub 网址。
Could not open browser: {0} ||| 无法打开浏览器：{0}
Before you launch ||| 启动之前
Before the game starts: ||| 游戏开始前：
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • 管线选项已不存在。游戏会在游玩时自行收集缓存。到第二次或第三次游玩时，管线就已构建完成。
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X 选项在某些运行器上无效。如果出现黑屏或崩溃，请尝试另一个 Xbox Series 版本。
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • 建议使用各运行器的推荐设置。可在设置中查看推荐设置及其作用。
What limits FPS (F2) ||| 帧率瓶颈提示（F2）
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| 屏幕顶部会显示当前限制帧率的因素（显卡、CPU、仍在编译的着色器）以及可尝试的优化方向；游戏中按 F2 开关。
Controls ||| 控制方式
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| 自动：根据当前输入设备显示手柄或键鼠提示。手柄 / DualSense：只显示手柄提示。键盘：游戏始终接收键盘和鼠标输入。
Vehicle auto-center ||| 载具镜头自动回正
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| 开启：驾驶载具时，镜头会自动摆回车尾方向。关闭：镜头停在你转动到的位置。
English keyboard ||| 英文键盘布局
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| 开启：游戏窗口使用英文键盘布局，避免其他输入法截获按键。
GPU (part of its name) ||| 显卡（名称片段）
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| 多显卡电脑上指定由哪块显卡运行游戏。自动：交给 Windows 和游戏选择。
Frame gen paused in movies ||| 过场动画暂停帧生成
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| 开启：播放过场动画时暂停帧生成。由于世界场景中几乎每帧都在处理类似过场的数据，开启后可能导致帧生成长时间无法启用。
Force 3x on RTX 40 (mod) ||| RTX 40 强制 3 倍帧生成（模组）
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40 显卡通过 MFG 解锁器（模组）实现 3 倍 DLSS 帧生成。RTX 40 不支持翻转计量，帧节奏不如 2 倍均匀；显卡性能不足时会回退到 2 倍。下次启动生效。
Light estimate ||| 光照估算
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| 为开启光线追踪的区域生成替代光照，数值越高阴影处越亮。关闭：不生成替代光照，房间和阴影会更暗。
Gray shadow lift ||| 暗部阴影提亮
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| 在界面绘制前提亮画面中的暗部像素。0% 关闭，100% 为最大提亮幅度；实时生效，无需重启。
Neutral probe light ||| 中性补光
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| 开启：光照估算没有光照时，用纯灰色光代替带色偏的光。开启光线追踪或关闭光照估算时无效。
Reflection estimate ||| 反射估算
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| 开启：用替代内容代替天空反射。可能出现颜色异常；反射不正确时请关闭。
Fog cap ||| 雾气亮度上限
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| 雾和霾允许的最大亮度。数值越低，雾气越不容易过亮；无：保持游戏默认。
Ray tracing ||| 光线追踪
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| 游戏的光线追踪：光照、阴影、反射。画质最好，但速度较慢且占用更多显存。关闭：由光照估算替代。
Water light ||| 水面光照
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| 开启：水面会根据自身深度获得光照。关闭：水面更暗、更蓝，速度略快。
Face relocation and heat haze ||| 面部重定位与热浪
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| 省略：跳过游戏的两个后处理步骤——面部重定位与热浪扭曲。速度更快，但部分显卡上会破坏画面。运行：执行这两个步骤。
Repainted textures ||| 纹理重绘检测
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| 检查游戏静默重绘纹理的频率。频率越高，变化显示越及时，但更耗时；关闭：使用默认检查频率。
Early depth test ||| 提前深度测试
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| 开启：被其他物体遮挡的像素在着色前就被剔除，与主机版一致，速度更快。关闭仅用于测试。
Skip big copy-backs ||| 跳过大缓冲回读
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| 开启：着色器写入大缓冲的内容留在显卡上，不再每帧回读到内存，速度更快。仅在排查画面缺失时关闭。
Soft views (no cut freezes) ||| 软视图（过场不卡死）
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| 开启：游戏重复映射的内存保存为副本，而不是窗口视图；窗口视图曾导致过场动画卡死。
Texture no wait ||| 纹理异步加载
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| 开启：仍在加载的纹理先显示已有内容，不阻塞等待，可减少卡顿；纹理可能短暂模糊。
Relay (speed, triangles) ||| 绘制中继（提速，可能三角形异常）
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| 用独立线程把游戏的绘制指令提交给显卡。级别越高越快，但部分电脑可能出现三角形破损；出现异常时调低。
Card steps ||| GPU 端步骤
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| 原本在 CPU 上等待显卡的步骤改为在显卡上按顺序执行。级别越高越快；画面异常时调低。
Constants after placed copies ||| 副本写入后常量直读
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| 开启：填充操作读取刚写入副本的数据时直接从显卡读取，不再等待。部分电脑上更快。
Narrow GPU barriers ||| 精简 GPU 同步屏障
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| 开启：GPU 任务之间的等待只覆盖实际用到的资源，而不是全部。可能更快；属于试验项，画面异常时关闭。
Indirect batch ||| 间接绘制批处理
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| 由显卡计算的绘制指令会分批提交。级别越高批处理越多、速度越快；画面缺失时调低。
Card compares from (KB) ||| GPU 端变更检测阈值（KB）
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| 改为在显卡上检测变化的最小缓冲大小。64 表示更多缓冲交给显卡检测：减少 CPU 占用，但增加显存占用。
Constants heap in place ||| 常量堆原地驻留
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| 开启：游戏的小型图形常量堆直接驻留在显存中，而不是创建副本。属于试验项，画面异常时关闭。
Thin lists ||| 精简绘制列表
Video memory limit ||| 显存上限
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| 限制游戏可用的显存，为其他程序留出空间。输入 MB 数值，至少 2048；留空则使用 Windows 的默认预算。
Clear shader cache ||| 清除着色器缓存
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| 开启：启动时删除已转换的着色器并重新构建。更新导致画面异常后使用。
Preload shaders ||| 预加载着色器
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| 开启：在游戏启动前编译全部着色器。之后卡顿更少，但首次启动等待较久。
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| 开启：游戏的绘制调用记录在独立线程上，通常更快。帧生成需要它，或改用异步提交。
Join parts ||| 合并提交批次
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| 把多少份游戏工作合并为一次提交给显卡。8 表示更少、更大的批次：减少 CPU 占用。
Async submit (frame gen without thin) ||| 异步提交（无需精简列表的帧生成）
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| 开启：发往显卡的工作由独立线程按顺序提交。可在关闭精简绘制列表时启用帧生成。
Controls and display ||| 控制与显示
Performance (advanced) ||| 性能（高级）
Picture ||| 画面
Hardware ray tracing ||| 硬件光线追踪
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| 使用显卡的光线追踪核心处理游戏光线。试验项：替代上方的光线追踪，不能同时使用。光线追踪着色器会重新转换。
More options ||| 更多选项
Delete darner.exe in folder ||| 删除文件夹中的 darner.exe
Deletes the darner.exe in the folder you chose. ||| 删除你所选文件夹中的 darner.exe。
Stop the game before deleting darner.exe. ||| 删除 darner.exe 前请先停止游戏。
There is no darner.exe to delete yet. Install the runner first. ||| 还没有可删除的 darner.exe。请先安装运行器。
Could not delete darner.exe: {0} ||| 无法删除 darner.exe：{0}
1. Custom Runner 1 ||| 1. 自定义运行器 1
2. Custom Runner 2 ||| 2. 自定义运行器 2
3. Custom Runner 3 ||| 3. 自定义运行器 3
1. Get FoxHound ||| 1. 获取 FoxHound
1080p to 1440p ||| 1080p 到 1440p
1113x626 (Balanced) ||| 1113x626（均衡）
1280x720 (Quality) ||| 1280x720（质量）
2. Game Settings ||| 2. 游戏设置
3. Settings ||| 3. 设置
30 (the game) ||| 30（游戏默认）
640x360 (Ultra Performance, fastest) ||| 640x360（超级性能，最快）
6x (most) ||| 6 倍（最高）
960x540 (Performance) ||| 960x540（性能）
Auto ||| 自动
Auto (by mode) ||| 自动（按模式）
Balanced ||| 均衡
DARK AREAS (number, e.g. 0.8) ||| 暗部区域（数值，例如 0.8）
DISPLAY ||| 显示
DLAA (native) ||| DLAA（原生）
Default ||| 默认
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| 从最新版本下载 foxhound-windows-x64.zip 并解压。
FSR 3 (older cards) ||| FSR 3（较旧显卡）
Full (default) ||| 完整（默认）
Half ||| 一半
High ||| 高
Install ||| 安装
LOG (e.g. warn) ||| 日志（例如 warn）
Launch Game ||| 启动游戏
Low ||| 低
Medium ||| 中
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| 需要重启。无论何种设置，加载界面和菜单美术都保持完整分辨率。
None ||| 无
Off ||| 关闭
Open FoxHound ||| 打开 FoxHound
PROCESS PRIORITY ||| 进程优先级
PROFILE ||| 配置文件
Quality ||| 质量
RESOLUTION ||| 分辨率
Releases page ||| 发布页面
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| 独立运行。安装会下载 FoxHound 压缩包并解压；打开 FoxHound 会启动 Foxhound.exe，它有自己的设置窗口（在游戏中按 F1 打开其设置）。
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE 文件夹（用于 DLSS；NVIDIA Streamline SDK 的 bin\x64）
Series S (faster) ||| Series S（更快）
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| 启动 Foxhound.exe。其设置（分辨率、DLSS、文件夹等）在其自己的窗口中。
TEXTURE LOADING ||| 纹理加载
TEXTURE QUALITY (lower uses less video memory) ||| 纹理质量（越低占用显存越少）
Ultra Performance ||| 超级性能
VRAM LIMIT (GB, or auto) ||| 显存限制（GB，或自动）
WATER (value from launcher.ini) ||| 水面（取自 launcher.ini 的值）
Written as it is. Use the value your launcher.ini already has. ||| 按原样写入。请使用 launcher.ini 中已有的值。
Americas Launcher crashed ||| Americas Launcher 意外退出
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| 开启“鼠标和键盘”并保存。在游戏内按 F1 > 按键绑定（鼠标和键盘）更改按键。
Could not save: ||| 无法保存：
Downloading FoxHound... ||| 正在下载 FoxHound...
Run Foxhound.exe once first: the settings file is created then. ||| 请先运行一次 Foxhound.exe：设置文件会在那时创建。
Saved. FoxHound uses them the next time it starts. ||| 已保存。FoxHound 下次启动时会使用这些设置。
Streamline folder (bin\x64) ||| Streamline 文件夹（bin\x64）
Unpacking... ||| 正在解压...
The mods folder could not be created: ||| 无法创建模组文件夹：
Could not check: ||| 无法检查：
Custom Runner ||| 自定义运行器
Auto Update failed: ||| 自动更新失败：
Could not check for updates: ||| 无法检查更新：
Failed to load: ||| 加载失败：
Install failed: ||| 安装失败：
Loaded from ||| 已从以下位置加载
Update failed: ||| 更新失败：
Checking the download... ||| 正在校验下载文件…
Downloading update... {0}% ||| 正在下载更新… {0}%
Installing update... ||| 正在安装更新…
Restore previous version ||| 恢复上一版本
Puts back the version you had before the last update and restarts. ||| 恢复上次更新前的版本并重新启动。
Restore v{0} ||| 恢复 v{0}
Updated from v{0} to v{1}. ||| 已从 v{0} 更新到 v{1}。
Updated to v{0}. ||| 已更新到 v{0}。
Put SimpLoaderVI v{0} back and restart? ||| 恢复 SimpLoaderVI v{0} 并重新启动？
Restore failed: {0} ||| 恢复失败：{0}
Install SimpLoaderVI {0} now? ||| 现在安装 SimpLoaderVI {0}？
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI 会下载并校验安装程序，然后关闭、静默安装并重新打开。
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI 会下载并校验更新，替换程序文件后重新启动。当前版本会被保留，以便恢复。
Your settings, loaders, saves and mods are not changed. ||| 你的设置、加载器、存档和模组不会改变。
Update SimpLoaderVI ||| 更新 SimpLoaderVI
Updating SimpLoaderVI ||| 更新 SimpLoaderVI
Restoring the previous version ||| 恢复上一版本
Updating to {0}... SimpLoaderVI restarts by itself. ||| 正在更新到 {0}... SimpLoaderVI 会自动重新启动。
it took too long. Nothing was installed. ||| 耗时过长。未安装任何内容。
GitHub did not answer in time. ||| GitHub 未及时响应。
Update available: {0} (current: v{1}). Its download is not ready yet. ||| 有可用更新：{0}（当前：v{1}）。其下载尚未就绪。
Checking the release checksums... ||| 正在校验版本的校验和...
Unpacking the update... ||| 正在解压更新...
Starting the installer... ||| 正在启动安装程序...
GitHub is limiting update checks right now. Try again later. ||| GitHub 目前正在限制更新检查。请稍后再试。
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| 此 SimpLoaderVI 副本无法自行更新。请从发布页面下载新版本。
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| 无法打开启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| 无法读取启动选项（{0}）。重启启动器之前，所做的更改不会保存。
Launch options could not be read ({0}). The file was kept as {1}. ||| 无法读取启动选项（{0}）。原文件已保留为 {1}。
The launch options file was damaged; it was kept as {0} and rewritten. ||| 启动选项文件已损坏。原文件已保留为 {0}，并已重新生成配置。
Unknown error ||| 未知错误
# Darner settings: drop-down values and the extra groups of the F1 menu page.
On ||| 开启
2x ||| 2 倍
3x ||| 3 倍
4x ||| 4 倍
5x ||| 5 倍
FSR 4 (experimental) ||| FSR 4（实验性）
1920x1080 (DLAA) ||| 1920x1080（DLAA）
Memory ||| 显存
Tools ||| 工具
Keyboard ||| 键盘
Gamepad ||| 手柄
DualSense (native) ||| DualSense（原生）
Left out ||| 省略
Run (slower, smears) ||| 运行（较慢，有拖影）
Every frame ||| 每帧
Every 4 frames ||| 每 4 帧
0% (off) ||| 0%（关闭）
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100%（最大）
1 (off) ||| 1（关闭）
0 (off) ||| 0（关闭）
# FoxHound page: values filled by MainWindow.FoxHound.cs.
1080p class: Series S (lightest) ||| 1080p 档：Series S（最轻量）
1440p: Series X (tested) ||| 1440p：Series X（已测试）
4K: Series X profile ||| 4K：Series X 配置
Fullscreen (borderless) ||| 全屏（无边框）
Borderless window ||| 无边框窗口
Window with a title bar ||| 带标题栏的窗口
30 fps (the title's own) ||| 30 fps（游戏自带）
60 fps (experimental) ||| 60 fps（实验性）
Detail on demand ||| 按需加载细节
All detail loaded ||| 全部细节已加载
Normal ||| 普通
Above normal ||| 高于普通
Profile 1 ||| 配置文件 1
Profile 2 ||| 配置文件 2
Profile 3 ||| 配置文件 3
Profile 4 ||| 配置文件 4
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| 已保存至 {0}。FoxHound 启动时会读取这些设置；本页未显示的键保持原样。
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| 还没有 FoxHound 设置。请先运行一次 Foxhound.exe 并选择游戏文件夹，然后这些设置会显示在这里。
Check for updates ||| 检查更新
Custom Runner 1 ||| 自定义 runner 1
Custom Runner 2 ||| 自定义 runner 2
Custom Runner 3 ||| 自定义 runner 3
FRAME GENERATION ||| 帧生成
GAME EXE (game_scarlett_master.exe) ||| 游戏可执行文件 (game_scarlett_master.exe)
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| 预编译文件：“安装最新版”或“安装旧版”会下载 leila.exe，不会编译任何内容。
Could not load the FoxHound releases: {0} ||| 无法加载 FoxHound 版本列表：{0}
(experimental) ||| （实验性）
(installed) ||| （已安装）
No releases with a foxhound zip were found. ||| 未找到包含 foxhound zip 的版本。
Choose a FoxHound release to download: ||| 选择要下载的 FoxHound 版本：
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| “安装最新版”下载最新的稳定版 FoxHound。“安装旧版”可选择任意版本，包括实验版。
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| 下载最新的稳定版 foxhound-windows-x64.zip。不会使用实验版。
Pick any FoxHound release, including experimental ones. ||| 选择任意 FoxHound 版本，包括实验版。
Darner Save ||| Darner 存档
VIctory Based Runners Save ||| 基于 VIctory 的运行器存档
Darner Mods ||| Darner 模组
VIctory Based Runners Mods ||| 基于 VIctory 的运行器模组
Works with the Victory based runners. ||| 适用于基于 Victory 的运行器。
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| 尚无存档文件夹。运行一次基于 Victory 的运行器，文件夹会自动创建。
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| 自动查找：%LOCALAPPDATA%\victory\data\<TITLE_ID>\saves。每台电脑的 title ID 不同，启动器会为您查找。如果有多个，你可以选择要使用的标题。
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods。缺失时启动器会自动创建。此处无法更改该文件夹。
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| 显示或隐藏导航 (Ctrl+B)
Cancel download ||| 取消下载
Stop the download that is running ||| 停止正在进行的下载
Activity ||| 活动
Toggle activity panel (Ctrl+J) ||| 显示或隐藏活动面板 (Ctrl+J)
Hide activity ||| 隐藏活动
Close activity ||| 关闭活动
Local loaders and runners ||| 本地加载器和运行器
Local Loaders ||| 本地加载器
Saves ||| 存档
Sources ||| 来源
A launcher update is available ||| 启动器有可用更新
Based on Americas Launcher ||| 基于 Americas Launcher
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| 添加电脑上已有的 .bat、.cmd 或 .exe 文件。只添加你信任的文件：它们以你当前的权限运行。
Add Loader ||| 添加加载器
_Name ||| 名称(_N)
_Loader file ||| 加载器文件(_L)
_Working folder (optional) ||| 工作文件夹(可选)(_W)
Leave blank to use the loader's folder. ||| 留空则使用加载器所在的文件夹。
_Arguments (one per line) ||| 参数(每行一个)(_A)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| 每个参数单独一行，不加引号。同一行中的空格会保留在一起。空行会被忽略。批处理文件只接受普通值：不能有引号、%、!、^、&、|、< 或 >。
Show console window (for console programs and scripts) ||| 显示控制台窗口(用于控制台程序和脚本)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| 启动前请保存更改。移除加载器只会移除这条保存的记录，其文件仍留在磁盘上。
No loaders yet. Choose Add Loader to get started. ||| 还没有加载器。选择“添加加载器”开始。
Save Loader ||| 保存加载器
Save and launch ||| 保存并启动
Saves any changes to this loader, then starts it. ||| 保存此加载器的更改，然后启动它。
Stop Loader ||| 停止加载器
Remove Entry ||| 移除记录
Remove loader entry ||| 移除加载器记录
Edit settings or launch this saved loader. ||| 编辑设置或启动这个已保存的加载器。
Discard the unsaved loader changes? ||| 放弃加载器未保存的更改吗？
Choose Add Loader to create an entry. ||| 选择“添加加载器”创建一条记录。
Browse to a loader, give it a name, then choose Save Loader. ||| 浏览选择加载器，为它命名，然后选择“保存加载器”。
Choose a local loader ||| 选择本地加载器
Choose the loader's working folder ||| 选择加载器的工作文件夹
Loader saved. Ready to launch. ||| 加载器已保存，可以启动。
Could not save loader: {0} ||| 无法保存加载器：{0}
Entry removed. No files were deleted. ||| 记录已移除。没有删除任何文件。
Could not remove entry: {0} ||| 无法移除记录：{0}
Could not run loader: {0} ||| 无法运行加载器：{0}
Stopping loader... ||| 正在停止加载器...
Could not stop loader: {0} ||| 无法停止加载器：{0}
GPU: AMD ||| GPU：AMD
GPU: Nvidia ||| GPU：Nvidia
GPU: N/A ||| GPU：不适用
Series X ||| Series X
Console: Off ||| 主机：关闭
This runner has no graphics card setting. ||| 此运行器没有显卡设置。
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| 你的显卡(AMD、Nvidia 或关闭)。关闭时不使用推荐设置。
The console this runner reports: Series X, Series S (faster), or Off. ||| 此运行器报告的主机：Series X、Series S(更快)或关闭。
This runner has no console selection. ||| 此运行器没有主机选项。
Install latest ||| 安装最新版
Other versions… ||| 其他版本…
Other versions ||| 其他版本
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| “安装最新版”下载最新的 leila.exe。“其他版本”可选择更早的版本。两者都会询问保存位置。
Downloads the newest leila.exe into the folder you choose. ||| 将最新的 leila.exe 下载到你选择的文件夹。
Pick an earlier release of leila.exe. ||| 选择 leila.exe 的较早版本。
No releases with a leila.exe were found. ||| 未找到包含 leila.exe 的版本。
Choose a release of leila.exe to download: ||| 选择要下载的 leila.exe 版本：
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| 选择 leila.exe 的文件夹(Leila 会在首次启动时设置其游戏文件夹)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| “安装最新版”下载最新的 darner.exe。“其他版本”可选择更早的版本。两者都会询问保存位置。
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| 原名 Nvidia - VIctory：已更名为 Darner，但运行方式不变。最适合 Nvidia。“安装”会从 git.gtahub.st 上的 Darner 版本下载最新的 darner.exe；“使用 Framegen 游玩”会启动它；其输出显示在活动面板中。
Show Darner's log ||| 显示 Darner 日志
Opens the Activity panel on Darner's output (Ctrl+J). ||| 在活动面板中打开 Darner 的输出 (Ctrl+J)。
Could not load the releases from the release page: {0} ||| 无法从版本页面加载版本：{0}
No releases with a darner.exe were found on the release page. ||| 版本页面上未找到包含 darner.exe 的版本。
Delete darner.exe from {0}? ||| 要从 {0} 删除 darner.exe 吗？
Your game files and Darner's settings stay. Install it again from the Install menu. ||| 你的游戏文件和 Darner 的设置会保留。可从“安装”菜单重新安装。
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| 已保存。Darner 正在运行：重启后生效(在此期间其 F1 菜单可能会覆盖这些设置)。
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| “安装最新版”下载最新的稳定版 FoxHound。“其他版本”可选择任意版本，包括实验版。
Close FoxHound before installing another version. ||| 安装其他版本前请先关闭 FoxHound。
Could not check for updates (offline?). ||| 无法检查更新(是否离线？)。
Latest release: {0}. Click Install to download it. ||| 最新版本：{0}。点击“安装”下载。
A new release is available ({0} -> {1}). Click Install to update. ||| 有新版本 ({0} -> {1})。点击“安装”更新。
Could not start Foxhound.exe: {0} ||| 无法启动 Foxhound.exe：{0}
Could not read FoxHound's settings: {0} ||| 无法读取 FoxHound 的设置：{0}
Saved. FoxHound is running: restart it to use them. ||| 已保存。FoxHound 正在运行：重启后生效。
Profile {n0} ||| 配置 {n0}
Choose game folder ||| 选择游戏文件夹
Pick the folder with the game; its exe is found for you. ||| 选择游戏所在文件夹，会自动找到它的 exe。
The game folder and game exe are not chosen yet. ||| 尚未选择游戏文件夹和游戏 exe。
A clear path from setup to play ||| 从设置到游玩，一目了然
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| 下载运行器，查看其源码，然后构建并启动。构建和游戏输出显示在活动面板中。
Add a local .bat, .cmd, or .exe loader ||| 添加本地 .bat、.cmd 或 .exe 加载器
Welcome to SimpLoaderVI ||| 欢迎使用 SimpLoaderVI
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| 只需设置一次快速游玩，之后检查更新即可游玩你自己的游戏副本。运行器、加载器、存档和模组各有独立页面。SimpLoaderVI 免费，并将永远免费。
Your own loaders ||| 你自己的加载器
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| 添加现有的 .bat、.cmd 或 .exe 文件。保存其参数和工作文件夹，需要时随时启动。
Open Local Loaders ||| 打开本地加载器
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| 只需设置一次：选择运行器及其设置。之后只需“检查更新”“构建”和“游玩”。
Setup saved. Press Check for updates. ||| 设置已保存。请点击“检查更新”。
Top 10 of The race, from ||| The race 前 10 名，来自
Opens portwatch-vi.xyz in your browser to report a test. ||| 在浏览器中打开 portwatch-vi.xyz 以提交测试报告。
Closest effort to playable ||| 最接近可玩的尝试
Frame rate ||| 帧率
Graphical fidelity ||| 画面保真度
Memory use ||| 内存占用
View test report ||| 查看测试报告
Open this build's test report on portwatch-vi.xyz ||| 在 portwatch-vi.xyz 上打开此构建的测试报告
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| 打开此项目的代码仓库
Where each runner and tool comes from. Click one to open its repository in your browser. ||| 每个运行器和工具的来源。点击即可在浏览器中打开其代码仓库。
Darner saves folder ||| Darner 存档文件夹
Victory-based runners saves folder ||| 基于 Victory 的运行器存档文件夹
Darner mods folder ||| Darner 模组文件夹
Victory-based runners mods folder ||| 基于 Victory 的运行器模组文件夹
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| 来自 github.com/isaac-btw/AmericasLauncher 的 saves 文件夹的现成存档。“安装所选存档”会将其放入 Darner、基于 Victory 的运行器或两者。每次安装前都会备份当前存档（保留最新的 5 份），你可以选择其中一份恢复。
Install selected save ||| 安装所选存档
Restore previous saves ||| 恢复之前的存档
Loading saves... ||| 正在加载存档...
No saves in the list yet. ||| 列表中还没有存档。
Could not load the saves list: {0} ||| 无法加载存档列表：{0}
Choose a save in the list first. ||| 请先在列表中选择一个存档。
VIctory Based Runners ||| 基于 VIctory 的运行器
Install save ||| 安装存档
Choose at least one runner. ||| 请至少选择一个运行器。
Install "{0}" into: ||| 将“{0}”安装到：
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| 请先启动一次 {0}，以创建其存档文件夹 (data\<TITLE_ID>\saves)。未在那里安装任何内容。
Installing {0}... ||| 正在安装 {0}...
Downloading ||| 正在下载
Installed {0} into {1}. ||| 已将 {0} 安装到 {1}。
Previous saves restored: {0}. ||| 已恢复之前的存档：{0}。
Restoring the previous saves failed: {0} ||| 恢复之前的存档失败：{0}
Choose title ||| 选择标题
More than one title folder was found. Choose which one the launcher uses. ||| 找到了多个标题文件夹。请选择启动器使用哪一个。
Choose a backup of your saves to bring back. ||| 选择要恢复的存档备份。
last changed ||| 修改于
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| 为 {0} 找到了多个标题文件夹。请选择要使用其存档的那个：
Use this title ||| 使用此标题
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| 找到 {n0} 个标题文件夹。正在使用 {1}。点击“选择标题”可改用其他文件夹。
Your current saves are backed up first, so you can restore them later. ||| 会先备份当前存档，以便之后恢复。
Some old backups could not be removed: ||| 部分旧备份无法删除：
Backed up your saves, then installed {0} into {1}. ||| 已备份存档，然后将 {0} 安装到 {1}。
Looking for backups... ||| 正在查找备份...
There is no backup to bring back yet. A backup is made each time you press Install. ||| 还没有可恢复的备份。每次点击“安装”都会创建一个备份。
original backup ||| 原始备份
{n0} files ||| {n0} 个文件
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| 选择要恢复的备份。会先备份当前存档，因此可以撤销。
Restore ||| 恢复
Replace the current {0} saves with the backup from {1}? ||| 用 {1} 的备份替换当前的 {0} 存档？
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| 外观、游戏文件夹、运行器设置和启动选项、存储与清理。
Appearance and tray ||| 外观和托盘
Theme mode ||| 主题模式
Accent palette ||| 强调色方案
Custom accent ||| 自定义强调色
Interface font ||| 界面字体
Heading font ||| 标题字体
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| 在“强调色方案”中选择“自定义”即可使用你的十六进制颜色。字体使用 Windows 已安装的字体，后备为 Segoe UI。
Minimize to the system tray ||| 最小化到系统托盘
Close to the system tray (use Exit to quit) ||| 关闭到系统托盘(使用“退出”来退出)
Save appearance and tray settings ||| 保存外观和托盘设置
Update automatically ||| 自动更新
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| 每个运行器项目推荐的设置(在“运行器”页面选择你的 GPU)以及你自己额外的参数和变量。你的设置优先于推荐设置。
Use the recommended settings ||| 使用推荐设置
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| 已安装的运行器、管线/着色器缓存和自定义文件夹。Cool Start 会移除运行器和缓存；存档、模组和设置会保留。
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| 删除已下载的运行器、着色器缓存和 SimpLoaderVI 自身的文件。你的存档、模组和设置会保留。删除前会显示确切的文件夹。
Pipeline / shared cache for Darner ||| Darner 的管线/共享缓存
Review before build ||| 构建前审查
Enter a color in #RRGGBB format. ||| 请输入 #RRGGBB 格式的颜色。
Appearance and tray settings saved. ||| 外观和托盘设置已保存。
Could not save settings: {0} ||| 无法保存设置：{0}
Not saved. {0} ||| 未保存。{0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| 已清除。在设置 GitHub URL 之前，此 Custom Runner 的按钮不可用。
That folder cannot be used: {0} ||| 无法使用该文件夹：{0}
Choose a folder ||| 选择文件夹
Changing the runners folder ||| 更改运行器文件夹
Changing the cache folder ||| 更改缓存文件夹
The cache will be kept in its own folder inside the one you chose: ||| 缓存将保存在你所选文件夹内的独立文件夹中：
Clearing the cache only ever removes that folder. ||| 清除缓存只会删除该文件夹。
Cache folder ||| 缓存文件夹
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| 没有可重置的内容：未找到运行器、缓存或 SimpLoaderVI 文件夹。
Cool Start permanently deletes these folders: ||| Cool Start 将永久删除以下文件夹：
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| 你的游戏存档和模组会保留。之后会重新保存你的设置和本地加载器。
Start fresh? ||| 重新开始吗？
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start 已完成。运行器、缓存和 SimpLoaderVI 的本地文件已重置。存档和模组已保留。
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start 已结束，但以下文件夹删除不安全，因此未做处理：
No runners are installed yet. Install one on the Runners page first. ||| 尚未安装运行器。请先在“运行器”页面安装一个。
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI 不会删除 {0}：{1}
Not deleted ||| 未删除
Permanently delete {0}? ||| 要永久删除 {0} 吗？
Failed to delete Darner cache: {0} ||| 删除 Darner 缓存失败：{0}
This runner's URL cannot be opened. ||| 无法打开此运行器的 URL。
The download was cancelled. ||| 下载已取消。
Busy ||| 忙碌
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0}：另一个下载、安装或存档操作正在进行时不可用。请等待其完成。
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0}：游戏、加载器、安装、下载或存档操作正在进行时不可用。请先停止或等待其完成。
Installing a save ||| 安装存档
Restoring previous saves ||| 恢复之前的存档
Installing FoxHound ||| 安装 FoxHound
Starting Darner ||| 启动 Darner
Updating the source ||| 更新源码
Installing or building ||| 安装或构建
Starting the game ||| 启动游戏
A download, install or save operation is still running. Wait for it to finish, then exit. ||| 仍有下载、安装或存档操作在进行。请等待其完成后再退出。
A game or loader is still running. Exit the launcher anyway? ||| 游戏或加载器仍在运行。仍要退出启动器吗？
Show / Hide ||| 显示/隐藏
No URL is set. ||| 未设置 URL。
The URL cannot start with '-'. ||| URL 不能以“-”开头。
The URL contains spaces, quotes or other characters a repository address does not have. ||| URL 含有空格、引号或代码仓库地址中不会出现的其他字符。
Use an https:// address, for example https://github.com/owner/repository. ||| 请使用 https:// 地址，例如 https://github.com/owner/repository。
Remove the user name or password from the URL. ||| 请从 URL 中删除用户名或密码。
Remove the ?query or #part from the URL. ||| 请从 URL 中删除 ?查询 或 #片段 部分。
The URL needs a web host name, such as github.com. ||| URL 需要包含网站主机名，例如 github.com。
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| URL 需要包含所有者和仓库，例如 https://github.com/owner/repository。
Background ||| 背景
A picture behind the pages. It is dimmed so text stays readable. ||| 页面后面的图片。会被调暗，让文字保持清晰可读。
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| 检查手动添加的 exe
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| 选择你自己放置的 darner.exe。会按 SHA-256 查找其版本；找不到时显示为未知。
Delete everything about darner ||| 删除 darner 的全部内容
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| 删除 darner.exe 和 Darner 主文件夹（设置、缓存、NVIDIA 文件、模组和 Darner 存档）。
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| 降低 NVIDIA 显卡的输入延迟。Boost 还会让显卡保持高频率。
On + Boost ||| 开启 + Boost
SERIES X INPUT (sets the DLSS mode) ||| SERIES X 输入（决定 DLSS 模式）
Off (no DLSS) ||| 关闭（无 DLSS）
SERIES X OUTPUT ||| SERIES X 输出
SERIES S INPUT (sets the DLSS mode) ||| SERIES S 输入（决定 DLSS 模式）
Off (no DLSS): 1280x720 ||| 关闭（无 DLSS）：1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA：1920x1080（Series S 不支持）
Quality: 1280x720 ||| 质量：1280x720
Balanced: 1113x626 ||| 平衡：1113x626
Performance: 960x540 ||| 性能：960x540
Ultra Performance: 640x360 ||| 超级性能：640x360
SERIES S OUTPUT ||| SERIES S 输出
1920x1080 (the game's) ||| 1920x1080（游戏自带）
2560x1440 (experimental) ||| 2560x1440（实验性）
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160（实验性，8 GB 显卡可能显存不足）
Needs DLSS on, or FSR 4 as the frame generation type. ||| 需要开启 DLSS，或将帧生成类型设为 FSR 4。
UPSCALE ||| 放大
Input: ||| 输入：
Output: ||| 输出：
Without DLSS the game draws at 1080p and shows 1440p. ||| 不使用 DLSS 时，游戏以 1080p 绘制并以 1440p 显示。
Without DLSS the game draws at the output size. ||| 不使用 DLSS 时，游戏按输出尺寸绘制。
DLAA draws at the output size. ||| DLAA 按输出尺寸绘制。
DLSS draws the input size and upscales it to the output. ||| DLSS 按输入尺寸绘制，并放大到输出尺寸。
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| 开启 DLSS 时，1080p 选项与 1440p 的尺寸相同。
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| 不使用 DLSS 或 FSR 4 时，Series S 以 720p 绘制（游戏自带放大）并以 1080p 显示。1440p 和 4K 输出需要开启 DLSS。
DLSS draws this size and upscales it to 1080p. ||| DLSS 按此尺寸绘制并放大到 1080p。
At 4K the Series S draws at 720p and shows 4K. ||| 4K 时 Series S 以 720p 绘制并以 4K 显示。
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| 1440p 时 Series S 以 720p 绘制（超级性能：480p）并以 1440p 显示。
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| 下载：每个按钮都会运行 Darner 命令（darner get-dlss 或 darner get-fsr）。其输出和提问显示在 Darner 日志中，可在输入框中回答。
Get NVIDIA DLSS files ||| 获取 NVIDIA DLSS 文件
Get AMD FSR files ||| 获取 AMD FSR 文件
Open darner-settings.txt ||| 打开 darner-settings.txt
Auto Mod Installer ||| 自动模组安装器
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner，仅适用于 Darner。安装和更新会把 vicex.dll 和 vicex 文件夹放入 Darner 的模组文件夹；其他模组不受影响。
Open project page ||| 打开项目页面
Not installed for any runner. ||| 尚未为任何运行器安装。
Installed for Darner: ||| 已为 Darner 安装：
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| 警告：模组由其作者负责。安装或更新前，请亲自查看项目页面并确认你信任该模组。SimpLoaderVI 不检查其安全性，其发布版本也不提供校验和。
Clear all mods ||| 清除所有模组
Deletes everything inside Darner's mods folder. The folder itself stays. ||| 删除 Darner 模组文件夹中的全部内容。文件夹本身保留。
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| 删除基于 Victory 的运行器模组文件夹中的全部内容。文件夹本身保留。
The mods folder is already empty. ||| 模组文件夹已经是空的。
Some files could not be deleted: ||| 部分文件无法删除：
Install darner.exe first (Install last or Install old). ||| 请先安装 darner.exe（安装最新版或安装旧版）。
Wait until darner has finished. ||| 请等待 darner 完成。
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt 还不存在。先启动一次 Darner：游戏会创建它。
Could not open the file: ||| 无法打开文件：
Choose the darner.exe you added yourself ||| 选择你自己添加的 darner.exe
The file must be darner.exe. ||| 文件必须是 darner.exe。
Checking darner.exe against all releases... ||| 正在将 darner.exe 与所有版本比对...
Could not check the release page: ||| 无法检查发布页面：
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| 已设置 darner.exe。注意：该文件夹中未找到 game_scarlett_master.exe；darner 必须位于游戏文件夹中。
Stop the game before deleting darner. ||| 删除 darner 前请先停止游戏。
There is nothing to delete yet. Install the runner first. ||| 还没有可删除的内容。请先安装运行器。
Could not delete everything about darner: ||| 无法删除 darner 的全部内容：
Working... ||| 正在处理...
Update available: ||| 有可用更新：
Latest version: ||| 最新版本：
Could not read the ViceX-Darner release page: ||| 无法读取 ViceX-Darner 发布页面：
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| 从 Darner 的模组文件夹中删除 ViceX-Darner（vicex.dll 和 vicex 文件夹）？其他模组不受影响。
Could not delete ViceX-Darner: ||| 无法删除 ViceX-Darner：
Downloading ViceX-Darner... ||| 正在下载 ViceX-Darner...
Could not install ViceX-Darner: ||| 无法安装 ViceX-Darner：
FPS and stats position ||| FPS 和统计信息位置
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| 帧率行和统计面板所在的角落。请选择不会遮挡游戏自身信息的位置，例如生命值（左上）或金钱和弹药（右上）。
Top left ||| 左上
Top right ||| 右上
Bottom left ||| 左下
Bottom right ||| 右下
Stats panel transparency ||| 统计面板透明度
How see-through the stats panel is. ||| 统计面板的透明程度。
HDR (turn on Windows HDR first) ||| HDR（请先开启 Windows HDR）
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| 开启：游戏按你屏幕的亮度渲染 HDR。关闭：与之前一样使用 SDR。
Map key speed ||| 地图按键速度
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| 按键在地图和菜单中推动摇杆的幅度，使 WASD 移动选择更慢。1 为游戏原本的全速。步行按键不受影响。
0.5 (default) ||| 0.5（默认）
1 (full) ||| 1（全速）
Skip intro videos ||| 跳过开场视频
On: Skips the logos and intro videos at the start. Videos during play still play. ||| 开启：跳过启动时的标志和开场视频。游戏过程中的视频仍会播放。
Sharpen amount ||| 锐化强度
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| 在绘制界面前锐化 DLSS 生成的画面。数值越高越锐利。仅在开启 DLSS 时有效。
Sharpener ||| 锐化器
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS 沿边缘锐化。CAS 也会锐化细微纹理。CAS 仅适用于 8 位色彩的画面，否则使用 NIS。
Texture LOD bias ||| 纹理 LOD 偏移
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| 加到游戏所建采样器上的纹理细节级别偏移。OFF 为游戏自身的设置。
Card reads game memory ||| 显卡读取游戏内存
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| 开启：显卡直接读取游戏内存中的部分内容，而不是副本。占用更少的电脑内存。可能更慢，或不适用于所有显卡。关闭：与之前一样使用副本。
Off (copies) ||| 关闭（副本）
Part ||| 部分
Part and buffers ||| 部分及缓冲区
version unknown ||| 版本未知
Upscaling and frame generation ||| 超分辨率与帧生成
Console and resolution ||| 主机与分辨率
Display and controls ||| 显示与控制
TEXTURE QUALITY ||| 纹理质量
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| 越低占用的显存越少。需要重启。加载画面和菜单图片在任何设置下都保持全分辨率。
2. Settings ||| 2. 设置
Advanced ||| 高级
Recommended runners for now ||| 目前推荐的运行器
Files ||| 文件
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| 在游戏旁运行。“安装”会把 victory.exe 下载到游戏 exe 所在的文件夹；“启动 ReVIctory”会用该游戏启动它。其输出在“活动”面板的 ReVIctory 标签页中。
1. Get ReVIctory ||| 1. 获取 ReVIctory
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| “安装最新版”会下载最新的 victory.exe。“其他版本”可选择任意发布版本。
Downloads the newest victory.exe into the game exe's folder. ||| 将最新的 victory.exe 下载到游戏 exe 所在的文件夹。
Pick any ReVIctory release. ||| 选择任意 ReVIctory 发布版本。
Show log ||| 显示日志
Launch ReVIctory ||| 启动 ReVIctory
Starts victory.exe with the game exe chosen at install. ||| 使用安装时选择的游戏 exe 启动 victory.exe。
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| 仅适用于 Darner。“安装”和“更新”会把 vicex.dll 和 vicex 文件夹放入 Darner 的 mods 文件夹；其他模组不受影响。
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| 适用于 Darner 和基于 Victory 的运行器。“安装”和“更新”会把 worldsmith.dll 放入你选择的 mods 文件夹；其他模组不受影响。
Asks which runners to install it for. Run it again to add another runner or update. ||| 询问要为哪些运行器安装。再次使用可添加其他运行器或更新。
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| 警告：这适用于此处的每个模组，以及你自己添加的模组。模组由其作者负责。在安装或更新之前，请自行查看每个项目页面并确认你信任该模组。SimpLoaderVI 不会检查模组的安全性。
Add mods... ||| 添加模组...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| 将你选择的模组文件（.dll 等）复制到 Darner 的 mods 文件夹。
Add folder... ||| 添加文件夹...
Copies a mod's folder into Darner's mods folder. ||| 将模组的文件夹复制到 Darner 的 mods 文件夹。
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| 或者将模组文件和文件夹拖放到此卡片上。它们会被复制；原文件保留在原处。
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| 将你选择的模组文件（.dll 等）复制到基于 Victory 的运行器的 mods 文件夹。
Copies a mod's folder into the Victory-based runners' mods folder. ||| 将模组的文件夹复制到基于 Victory 的运行器的 mods 文件夹。
this mods folder cannot be used: ||| 无法使用此 mods 文件夹：
invalid path. ||| 路径无效。
not found. ||| 未找到。
links and shortcuts to folders are not copied. ||| 不会复制指向文件夹的链接和快捷方式。
it is already in the mods folder (or contains it). ||| 它已在 mods 文件夹中（或包含该文件夹）。
it is larger than 4 GB. ||| 大于 4 GB。
the folder has more than 20,000 files. ||| 该文件夹包含超过 20,000 个文件。
the folder is larger than 4 GB. ||| 该文件夹大于 4 GB。
Choose mod files to add ||| 选择要添加的模组文件
All files ||| 所有文件
Choose mod folders to add ||| 选择要添加的模组文件夹
Mods cannot be added to this folder: ||| 无法向此文件夹添加模组：
These are already in the mods folder: ||| 以下内容已在 mods 文件夹中：
Replace them? No keeps the old ones and adds the rest. ||| 要替换它们吗？选择“否”会保留旧的并添加其余的。
Added to {0}: ||| 已添加到 {0}：
Kept as they were: ||| 保持原样：
Not added: ||| 未添加：
Running... ||| 运行中...
Installed: ||| 已安装：
release ||| 版本
Could not load the ReVIctory releases: ||| 无法加载 ReVIctory 发布版本：
No releases with a victory.exe were found. ||| 未找到包含 victory.exe 的发布版本。
Choose a ReVIctory release to download: ||| 选择要下载的 ReVIctory 发布版本：
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe 必须下载到游戏文件和游戏 exe 所在的文件夹（即包含 game_scarlett_master.exe 的文件夹）。
Next, choose the game's exe. ||| 接下来，选择游戏的 exe。
Choose the game exe (game_scarlett_master.exe) ||| 选择游戏 exe（game_scarlett_master.exe）
Downloading victory.exe... ||| 正在下载 victory.exe...
The newest release has no victory.exe. ||| 最新发布版本中没有 victory.exe。
Latest release: ||| 最新发布版本：
Click Install to download it. ||| 点击“安装”下载。
Click Install to update. ||| 点击“安装”更新。
The game exe chosen at install was not found. Click Install and choose it again. ||| 未找到安装时选择的游戏 exe。请点击“安装”并重新选择。
victory.exe exited with code {0}. ||| victory.exe 已退出，代码 {0}。
Stopped. ||| 已停止。
Installed for: ||| 已为以下项安装：
the newest release has no worldsmith.dll. ||| 最新发布版本中没有 worldsmith.dll。
Could not read the World Smith Trainer VI release page: ||| 无法读取 World Smith Trainer VI 的发布页面：
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| 从以下位置删除 worldsmith.dll：{0}？其他模组不受影响。
Could not delete everything: ||| 无法全部删除：
Victory-based runners ||| 基于 Victory 的运行器
Install worldsmith.dll into: ||| 将 worldsmith.dll 安装到：
Downloading worldsmith.dll... ||| 正在下载 worldsmith.dll...
Could not install World Smith Trainer VI: ||| 无法安装 World Smith Trainer VI：
Appearance ||| 外观
Save appearance ||| 保存外观
Appearance saved. ||| 外观已保存。
Startup, window and tray ||| 启动、窗口与托盘
Startup ||| 启动
Start SimpLoaderVI with Windows ||| 随 Windows 启动 SimpLoaderVI
Starts when you sign in to Windows (this Windows account only). ||| 登录 Windows 时启动（仅限此 Windows 帐户）。
Start minimized to the tray ||| 启动时最小化到托盘
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| 当 Windows 启动 SimpLoaderVI 时，它只以托盘图标打开。点击图标即可打开。
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows 启动的是另一个文件夹中的 SimpLoaderVI。关闭再打开此开关即可使用这份副本。
Window and tray ||| 窗口与托盘
Minimize to the tray ||| 最小化到托盘
Minimizing hides the window; click the tray icon to open it again. ||| 最小化会隐藏窗口；点击托盘图标可再次打开。
Close to the tray (use Exit to quit) ||| 关闭到托盘（使用“退出”来退出）
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| 窗口的关闭按钮会隐藏窗口。右键点击托盘图标并选择“退出”即可退出。
Show SimpLoaderVI on the taskbar ||| 在任务栏上显示 SimpLoaderVI
When off, only the tray icon shows, and minimizing always goes to the tray. ||| 关闭后只显示托盘图标，最小化总是进入托盘。
Ask before exiting ||| 退出前询问
SimpLoaderVI always asks when a game, loader or download is still running. ||| 当游戏、加载器或下载仍在运行时，SimpLoaderVI 总会询问。
Remember window size and position ||| 记住窗口大小和位置
Opens where you left it, on a screen that is still connected. ||| 在你上次离开的位置打开（限仍连接的屏幕）。
Show tray notifications ||| 显示托盘通知
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| 窗口第一次隐藏到托盘时提醒一次，隐藏期间发现更新时也会通知。
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| 同一时间只运行一个 SimpLoaderVI：再次打开会把正在运行的那个带到前台。单击托盘图标即可打开或隐藏它。
Exit SimpLoaderVI? ||| 退出 SimpLoaderVI？
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI 仍在托盘中运行。点击其图标即可打开，右键点击可选择“退出”。
Could not change starting with Windows: ||| 无法更改随 Windows 启动：
Saved. ||| 已保存。
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI 随 Windows 在托盘中启动。
SimpLoaderVI starts with Windows. ||| SimpLoaderVI 随 Windows 启动。
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI 不随 Windows 启动。
SimpLoaderVI {0} is available. Open Settings to update. ||| SimpLoaderVI {0} 已可用。打开设置即可更新。
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| 在游戏旁运行。“安装”会把 victory.exe 下载到设置中的游戏文件夹。ReVIctory Launcher 单独启动它；Launch With Arguments 会带上游戏 exe 启动它。其输出在“活动”面板的 ReVIctory 标签页中。
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| 选择你自己放置的 victory.exe。会通过 SHA-256 查找其版本；找不到则显示为未知。
Delete victory.exe in folder ||| 删除文件夹中的 victory.exe
Deletes the victory.exe in the game folder. ||| 删除游戏文件夹中的 victory.exe。
Delete everything about ReVIctory ||| 删除 ReVIctory 的全部内容
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| 删除 victory.exe 以及 %LOCALAPPDATA% 中的 revictory 文件夹（设置、缓存和存档）。
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| 以设置中的游戏 exe 运行 victory.exe run <Game Exe> --execute。
Starts victory.exe on its own, with no arguments. ||| 不带任何参数单独启动 victory.exe。
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| 请先在设置中设定游戏文件夹。victory.exe 会下载到其中。
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments 需要游戏 exe。请在设置中设定（game_scarlett_master.exe）。
Wait until victory.exe has finished. ||| 请等待 victory.exe 结束。
Choose the victory.exe you added yourself ||| 选择你自己添加的 victory.exe
The file must be victory.exe. ||| 文件必须是 victory.exe。
Checking victory.exe against all releases... ||| 正在将 victory.exe 与所有发布版本比对...
Stop the game before deleting victory.exe. ||| 删除 victory.exe 前请先停止游戏。
There is no victory.exe to delete yet. Install it first. ||| 还没有可删除的 victory.exe。请先安装。
Delete victory.exe from {0}? ||| 从 {0} 删除 victory.exe？
Your game files stay. Install it again from the Install menu. ||| 游戏文件会保留。可从“安装”菜单重新安装。
Could not delete victory.exe: ||| 无法删除 victory.exe：
Stop the game before deleting ReVIctory. ||| 删除 ReVIctory 前请先停止游戏。
There is nothing to delete yet. Install it first. ||| 还没有可删除的内容。请先安装。
ReVIctory's folder {0} cannot be deleted from here: {1} ||| 无法在此删除 ReVIctory 的文件夹 {0}：{1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| 这将永久删除 victory.exe 以及整个文件夹 {0}，包括其设置、缓存和存档。无法撤销。是否继续？
Could not delete everything about ReVIctory: ||| 无法删除 ReVIctory 的全部内容：
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| ReVIctory 自身启动器窗口的设置，保存到 %LOCALAPPDATA%\revictory 中的 launcher.txt 和 overlay.txt（只修改这些项，文件其余内容保持不变）。ReVIctory Launcher 会在下次启动时使用它们；Launch With Arguments 不会。
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| 要修改这些设置，请安装 ReVIctory 并用 ReVIctory Launcher 启动一次。设置文件会在那时创建。
Open launcher.txt ||| 打开 launcher.txt
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| 此运行器加载的存档：你自己的存档，或用 Auto Save 安装的存档。“加载存档”会把它放入存档文件夹；你自己的存档会保留，当前存档会先备份。
Load save ||| 加载存档
ReVIctory saves folder ||| ReVIctory 存档文件夹
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| 自动查找：%LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves，或 ReVIctory 启动时使用的存档配置文件 save-profiles\<NAME>。如果有多个标题，可以选择使用哪一个。
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| ReVIctory 启动时使用的存档配置文件：Default（你自己的存档）、在 ReVIctory 中创建的配置文件，或用 Auto Save 安装的存档（会成为一个配置文件）。不会覆盖任何内容。
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| 来自 github.com/isaac-btw/AmericasLauncher 的 saves 文件夹的现成存档。“安装所选存档”会把它放入 Darner、基于 Victory 的运行器或 ReVIctory（作为独立的存档配置文件）。每次安装前都会备份你当前的存档（保留最新 5 个），你可以选择其中一个恢复。已安装的存档会保留，因此每张存档卡片都可以再次把它加载为默认存档。
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| 适用于 Darner、基于 Victory 的运行器和 ReVIctory。“安装”和“更新”会把 worldsmith.dll 放入你选择的 mods 文件夹；其他模组不受影响。
ReVIctory mods folder ||| ReVIctory mods 文件夹
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods。如果不存在，启动器会创建它。此处无法更改该文件夹。
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| 把你选择的模组文件（.dll 等）复制到 ReVIctory 的 mods 文件夹。
Copies a mod's folder into ReVIctory's mods folder. ||| 把模组的文件夹复制到 ReVIctory 的 mods 文件夹。
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| 删除 ReVIctory 的 mods 文件夹中的所有内容。文件夹本身保留。
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| 会成为 ReVIctory 中一个独立的存档配置文件，在下次启动时使用。ReVIctory 自己的存档保持不变。
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| ReVIctory 已有名为 {0} 的存档配置文件。要用此存档替换它吗？会先备份。选“否”则按原样使用。
Settings saved to ||| 设置已保存到
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt 还不存在。用 ReVIctory Launcher 启动一次 ReVIctory：它会创建该文件。
installed save ||| 已安装的存档
Start {0} once first, so its saves folder is created. ||| 请先启动一次 {0}，以便创建其存档文件夹。
Loading the save failed: ||| 加载存档失败：
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| 没有保留你自己存档的副本，因此没有可恢复的内容。“恢复以前的存档”会列出所有备份。
Bring your own saves back into {0}? ||| 要把你自己的存档放回 {0} 吗？
The saves there now are backed up first, so you can restore them later. ||| 当前的存档会先备份，以后可以恢复。
This save is no longer kept. Install it again from the Auto Save list. ||| 此存档已不再保留。请从 Auto Save 列表重新安装。
Load "{0}" into {1}? ||| 要把“{0}”加载到 {1} 吗？
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| 你自己的存档会保留，可以在这里恢复。当前的存档会先备份。
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| ReVIctory 下次会以 {0} 存档配置文件启动。如果它的窗口已打开，请先关闭。
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| 还没有存档文件夹。运行一次 ReVIctory，文件夹会自动创建。
{0} already loads this save. ||| {0} 已经在加载此存档。
Default (your own saves) ||| Default（你自己的存档）
Your own saves ||| 你自己的存档
{0} now loads {1}. ||| {0} 现在加载 {1}。
{0} loads your own saves again. ||| {0} 重新加载你自己的存档。
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| 已保存。ReVIctory 正在运行：请关闭它，然后用 ReVIctory Launcher 重新启动。
Saved. ReVIctory Launcher uses them at its next start. ||| 已保存。ReVIctory Launcher 会在下次启动时使用它们。
Default save ||| 默认存档
Loading a save ||| 加载存档
Output resolution ||| 输出分辨率
The size of the picture the game makes. Native uses your main monitor's size. ||| 游戏输出画面的尺寸。“原生”使用主显示器的尺寸。
Frame cap ||| 帧率上限
The highest frame rate the game runs at. ||| 游戏运行的最高帧率。
Series S mode ||| Series S 模式
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| 以 Xbox Series S 方式运行游戏：最高 1920×1080，设置更轻。适用于显存 8 GB 或更少的显卡。
Ultrawide (Hor+) ||| 超宽屏（Hor+）
Shows more at the sides on a wide screen instead of stretching the picture. ||| 在宽屏上显示两侧更多内容，而不是拉伸画面。
Runs the game in a window without borders that fills the screen. ||| 在填满屏幕的无边框窗口中运行游戏。
Builds the ray tracing the game uses. Slower and needs more card memory. ||| 构建游戏使用的光线追踪。更慢，需要更多显存。
PC quality ||| PC 画质
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| 阴影、雾、水面和细节比主机版更轻，以获得更高帧率。
Upscaler ||| 超分辨率
AMD FSR upscaling. Off keeps the game's own upscaler. ||| AMD FSR 超分辨率。关闭则保留游戏自带的超分辨率。
FSR version ||| FSR 版本
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4 在支持它的显卡上效果更好。FSR 3.1 可在更多显卡上运行。
FSR frame generation ||| FSR 帧生成
Adds generated frames between the game's own for a smoother picture. ||| 在游戏自身帧之间插入生成的帧，使画面更流畅。
Use FSR 3.1 frame generation ||| 使用 FSR 3.1 帧生成
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| 即使提供 FSR 4 的帧生成，也使用 FSR 3.1 的帧生成。
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| 用 NVIDIA DLSS 超分辨率代替 FSR。仅限 NVIDIA 显卡。
DLSS frame generation ||| DLSS 帧生成
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| NVIDIA DLSS 帧生成。关闭则使用 AMD FSR 帧生成。仅限 NVIDIA 显卡。
NVIDIA compatibility mode ||| NVIDIA 兼容模式
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| NVIDIA 显卡需要的设置。ReVIctory 检测到 NVIDIA 显卡时会自动开启。
Worker threads ||| 工作线程
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| 游戏工作分配到多少个 CPU 线程。自动会适配你的 CPU。
In-place memory ||| 就地内存
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| 将游戏内存保留在原处而不是复制。“窗口 + 缓冲区”更快，但在某些显卡上可能崩溃。
GPU (exact name) ||| GPU（准确名称）
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| 在有多块显卡的电脑上由哪块显卡运行游戏。留空则由 Windows 选择。
Fast path ||| 快速路径
ReVIctory's faster ways of sending work to the card. ||| ReVIctory 向显卡发送工作的更快方式。
Faster streaming ||| 更快的流式加载
Loads the world's textures sooner. ||| 更早加载世界纹理。
Soft pages ||| 软分页
Lets the game's memory grow as it needs it. ||| 让游戏内存按需增长。
GPU optimizations ||| GPU 优化
Faster shaders and fewer waits on the card. ||| 更快的着色器，显卡等待更少。
Other ||| 其他
Button prompts ||| 按键提示
Which buttons the game shows in its hints. ||| 游戏提示中显示哪种按键。
Extra settings ||| 额外设置
NAME=value settings with ; between them. They go over all the others. For testing. ||| 以 ; 分隔的 名称=值 设置。会覆盖其他所有设置。用于测试。
Skip intro movie ||| 跳过开场视频
Skips the game's startup movie. Cutscenes still play. ||| 跳过游戏的启动视频。过场动画照常播放。
Prepare before each start ||| 每次启动前预处理
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| 每次启动前翻译着色器并预热游戏管线。启动更慢，卡顿更少。
Write a log ||| 写入日志
Writes the play log in the logs folder. ||| 在 logs 文件夹中写入游戏日志。
3840×2160 (4K, default) ||| 3840×2160（4K，默认）
Native (monitor) ||| 原生（显示器）
Uncapped ||| 不限
Game's own upscaler ||| 游戏自带的超分辨率
Quality (1440p to 4K) ||| 质量（1440p 到 4K）
Balanced (1270p to 4K) ||| 平衡（1270p 到 4K）
Performance (1080p to 4K) ||| 性能（1080p 到 4K）
Ultra Performance (720p to 4K) ||| 超级性能（720p 到 4K）
Native (100% native AA) ||| 原生（100% 原生抗锯齿）
Windows + buffers ||| 窗口 + 缓冲区
Xbox (default) ||| Xbox（默认）
Off (FSR) ||| 关闭（FSR）
Series S mode outputs 1920×1080 at most. ||| Series S 模式最高输出 1920×1080。
1920×1080 (Series S, default) ||| 1920×1080（Series S，默认）
{0} (1920×1080 on Series S) ||| {0}（Series S 下为 1920×1080）
Native ||| 原生
Autosave ||| 自动存档
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| 已备份你的存档，然后将在 Save Garage 中编辑的存档载入 {0}。
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| 选择要编辑的存档。Save Garage 对 PC 存档的支持仍是实验性的：请保留 SimpLoaderVI 载入编辑后存档时生成的备份。
Could not install Save Garage: ||| 无法安装 Save Garage：
Could not open the saves in Save Garage: ||| 无法在 Save Garage 中打开存档：
Could not remove Save Garage: ||| 无法移除 Save Garage：
Could not start Save Garage: ||| 无法启动 Save Garage：
Downloading Save Garage... ||| 正在下载 Save Garage...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| 下载最新的 Windows 版 Save Garage，并在解压前检查其签名和校验和。
Edit in Save Garage ||| 在 Save Garage 中编辑
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| 实验性功能。将这些存档交给 Save Garage，让你选择其中一个，并在浏览器的编辑器中打开。你的存档不会被更改。
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| 实验性功能。将你在 Save Garage 中编辑并保存的存档带回此运行器。会先备份你当前的存档。
GitHub's checksum of the package differs from the signed one. ||| GitHub 提供的软件包校验和与签名的不一致。
Handing the saves to Save Garage... ||| 正在将存档交给 Save Garage...
Installed: version {0}. ||| 已安装：版本 {0}。
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| 它会成为新的 ReVIctory 存档配置 {0}，在下次启动时使用。原来的配置保持不变。
Load edited save ||| 载入编辑后的存档
Load the save edited in Save Garage ({0}) into {1}? ||| 将在 Save Garage 中编辑的存档（{0}）载入 {1}？
Loading the edited save failed: ||| 载入编辑后的存档失败：
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| Save Garage 中当前没有打开从这里交过去的存档。请再次点击“在 Save Garage 中编辑”。
Not installed. ||| 未安装。
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| 只包括你在 Save Garage 中已保存的修改。实验性功能：Save Garage 尚未在 PC 存档上测试过。
Open Save Garage ||| 打开 Save Garage
Open in Save Garage ||| 在 Save Garage 中打开
Open in it: {0} ({1}). ||| 其中已打开：{0}（{1}）。
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| 请先在 {0} 卡片上点击“在 Save Garage 中编辑”，在那里编辑存档并在 Save Garage 中点击保存，然后再回到这里。
Project page ||| 项目页面
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| 要从 SimpLoaderVI 中移除 Save Garage 吗？只会删除它的程序文件夹：
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| 它自己在 %LOCALAPPDATA%\SaveGarage 中的存档、下载和备份会保留。
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| 移除 Save Garage 的程序文件夹。它自己在 %LOCALAPPDATA%\SaveGarage 中的存档和备份会保留。
Running. ||| 正在运行。
Save Garage (experimental) ||| Save Garage（实验性）
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| NotHGM 制作的 Save Garage 可编辑 GTA VI 故事模式存档：金钱、弹药、枪械、车库、100% 清单等。它是一个独立程序：“安装”会下载其官方 Windows 软件包（约 30 MB），并先用该版本签名的校验和进行检查。在上方的存档卡片上点击“在 Save Garage 中编辑”，即可在其中打开该运行器的存档。它对 PC 存档的支持仍是实验性的，尚未测试，请保留好备份。
Save Garage did not make the edited save. ||| Save Garage 未生成编辑后的存档。
Save Garage did not start. ||| Save Garage 未能启动。
Save Garage found no story save it can open in these saves. ||| Save Garage 在这些存档中没有找到可以打开的故事存档。
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage 尚未安装。请先在 Save Garage 卡片上点击“安装”。
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage 正在运行。要停止它以便更新吗？在其中未保存的修改将会丢失。
Save Garage is up to date ({0}). ||| Save Garage 已是最新版本（{0}）。
Save Garage's folder is a link, so it is not started. ||| Save Garage 的文件夹是一个链接，因此不会启动。
Starting Save Garage... ||| 正在启动 Save Garage...
Starts Save Garage on this computer only and opens it in your browser. ||| 仅在本机启动 Save Garage，并在浏览器中打开。
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| 停止由本应用启动的 Save Garage。关闭 SimpLoaderVI 时它也会停止。
The edited save is too large. ||| 编辑后的存档太大。
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| 会先备份那里现有的存档，你可以通过“恢复之前的存档”找回它们。
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| {0} 的存档在 Save Garage 中打开后发生了变化，可能是游戏进行了保存。载入编辑后的存档也会替换这些较新的存档（会先备份）。仍要载入吗？
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} 还没有存档。请先游戏直到游戏保存一次，然后再试。
Uninstall ||| 卸载
untitled ||| 未命名
the newest release has no plain version number. ||| 最新版本没有常规的版本号。
the newest release has no signed Windows package. ||| 最新版本没有签名的 Windows 软件包。
the signed list does not name the Windows package. ||| 签名列表中没有 Windows 软件包。
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| Save Garage 中已打开另一个存档。要关闭它并打开这个吗？其中未保存的修改将会丢失。
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage 需要密钥文件才能打开这些存档。在现在打开的 Save Garage 页面中选择 Download the key file（或 Load the file myself），然后再次点击“在 Save Garage 中编辑”。
■  Stop Game ||| ■  停止游戏
Open Release ||| 打开发布页
Loader exited with code {0}. Programs it started separately may still be running. ||| 加载器已退出，代码 {0}。它单独启动的程序可能仍在运行。
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}。新版本以发布下载的形式提供。
{0} could not be loaded from this build, so headings use the interface font. ||| 无法从此版本加载 {0}，因此标题使用界面字体。
Save Garage could not finish: ||| Save Garage 无法完成：
Arguments cannot contain & | < > ^ or line breaks. ||| 参数不能包含 & | < > ^ 或换行。
A quote (") is not closed. ||| 引号 (") 未闭合。
Too long (the limit is 4,096 characters). ||| 太长（上限为 4,096 个字符）。
Standalone program. Opens its repository on git.gtahub.st. ||| 独立程序。打开它在 git.gtahub.st 上的仓库。
Open site ↗ ||| 打开网站 ↗
Screen effects ||| 屏幕效果
Vignette ||| 暗角
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| 画面自带的暗角。关闭会移除它。开启为游戏原样。需要重启。
Aim and speed vignette ||| 瞄准和高速暗角
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| 瞄准或快速移动时更暗的暗角。关闭会移除它；此时曝光测光保持不变。开启为游戏原样。需要重启。
Dark screen edges ||| 屏幕边缘变暗
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| 顶部、底部和两侧的变暗。关闭会移除它。开启为游戏原样。需要重启。
Screen overlay ||| 屏幕叠加层
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| 覆盖在画面上的全屏纹理。关闭会移除它。开启为游戏原样。需要重启。
Lens flare ||| 镜头光晕
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| 镜头光晕。关闭会移除它。会修补 1.0.2.1 可执行文件；其他版本保持不变。开启为游戏原样。需要重启。
Depth of field ||| 景深
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| 比焦点更近或更远处的模糊。关闭会移除它。开启为游戏原样。需要重启。
ASPECT RATIO (Series X 1440p picture) ||| 宽高比（Series X 1440p 画面）
Change folder ||| 更改文件夹
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| 选择 darner.exe 所在的文件夹（包含游戏 exe 的文件夹）。不会下载任何内容。
No darner.exe is in that folder yet. Click Install to download it there. ||| 该文件夹中还没有 darner.exe。点击“安装”将其下载到那里。
A file did not unpack completely: ||| 有文件未完整解压：
Installing {0} ||| 正在安装 {0}
Updating {0} ||| 正在更新 {0}
kept ||| 已保留
That backup is kept: it is never removed automatically. ||| 该备份已保留：永远不会被自动删除。
That backup is no longer kept: it is removed when it gets old, like the others. ||| 该备份不再保留：和其他备份一样，过旧时会被删除。
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| SimpLoaderVI 从 v{0} 到 v{1} 的更新未完成，部分文件来自两个不同版本。现在恢复 v{0} 并重新启动吗？
The zip has a suspicious compression ratio: ||| 该 zip 的压缩率可疑：
The zip has no vicex.dll. ||| 该 zip 中没有 vicex.dll。
The zip has too many entries. ||| 该 zip 的条目过多。
The zip holds a link: ||| 该 zip 包含链接：
The zip is too large once unpacked. ||| 该 zip 解压后过大。
Unsafe path in the zip: ||| zip 中有不安全的路径：
Restore failed: ||| 恢复失败：
{0} finished. ||| {0}已完成。
{0} did not finish. Open SimpLoaderVI to see why. ||| {0}未完成。打开 SimpLoaderVI 查看原因。
Copy support info ||| 复制支持信息
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| 复制版本和已安装内容，用于错误报告。不包含名称、文件夹或存档。
Support info copied. Paste it into your bug report. ||| 支持信息已复制。请粘贴到你的错误报告中。
The clipboard is busy. Try again. ||| 剪贴板正忙。请重试。
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| 选择要恢复的备份。会先备份你当前的存档，因此可以撤销。“保留或取消保留”可标记一个备份，使其永远不会被自动删除。
Keep or stop keeping ||| 保留或取消保留
The original backup is always kept. ||| 原始备份始终保留。
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| 版本 {1} 的 {0} 与之前下载的文件不同，因此未安装。该版本可能已被替换：请查看其发布页面。
Saves folder ||| 存档文件夹
Copy saves ||| 复制存档
COPY SAVES TO ANOTHER RUNNER ||| 将存档复制到另一个运行器
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| 此卡片显示谁的存档：Darner、基于 Victory 的运行器（它们共用一个存档文件夹）或 ReVIctory。
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| 此卡片显示谁的模组：Darner、基于 Victory 的运行器（它们共用一个模组文件夹）或 ReVIctory。
The runner that gets a copy of these saves, so your progress carries over. ||| 接收这些存档副本的运行器，这样你的进度会被带过去。
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| 将上方的存档复制到所选运行器。会先备份它自己的存档，因此可以恢复。这些存档不会改变。
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| 将你选择的模组文件（.dll 等）复制到此运行器的模组文件夹。
Copies a mod's folder into this runner's mods folder. ||| 将模组的文件夹复制到此运行器的模组文件夹。
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| 删除此运行器的所有模组，包括已关闭的。模组文件夹本身保留。
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| 取消勾选模组即可将其关闭：它会移到模组文件夹旁的 mods.disabled 文件夹，运行器不会加载它。重新勾选即可再次开启。也可以将模组文件和文件夹拖到此卡片上来添加；原文件保留在原处。
{0} has no saves to copy yet. ||| {0} 还没有可复制的存档。
the {0} save profile of ReVIctory ||| ReVIctory 的 {0} 存档配置文件
Copy the saves of {0} into {1}? ||| 将 {0} 的存档复制到 {1}？
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| 已将 {0} 的存档复制到 {1}。原有存档已备份。
Copying the saves failed: ||| 复制存档失败：
There is already a mod called {0} in {1}. Remove one of them first. ||| {1} 中已有名为 {0} 的模组。请先删除其中一个。
On: the runner loads it. Untick to turn it off. ||| 开启：运行器会加载它。取消勾选即可关闭。
Off: kept in mods.disabled. Tick to turn it on. ||| 关闭：保存在 mods.disabled 中。勾选即可开启。
Mods: {0} on, {1} off. ||| 模组：{0} 个开启，{1} 个关闭。
The first {0} are listed. ||| 仅列出前 {0} 个。
The mod could not be moved: ||| 无法移动该模组：
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| 永久删除 {0} 的所有模组（包括已关闭的）？此操作无法撤销。
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| 来自 github.com/isaac-btw/AmericasLauncher 的 saves 文件夹的现成存档。“安装所选存档”会把它放入 Darner、基于 Victory 的运行器或 ReVIctory（作为独立的存档配置文件）。每次安装前都会备份你当前的存档（保留最新 5 个），你可以选择其中一个恢复。已安装的存档会保留，因此存档卡片可以再次把它加载为某个运行器的默认存档。
Move your settings ||| 迁移你的设置
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| 导出会把你的设置、启动选项和加载器保存到一个文件中，用于新电脑或分享你的配置。其中不含存档、模组和下载内容。导入会应用它们；此电脑上不存在的文件夹保持不变。
Export settings... ||| 导出设置...
Import settings... ||| 导入设置...
Export settings ||| 导出设置
Import settings ||| 导入设置
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| 将你的设置、启动选项和加载器保存为 .zip 文件。其中包含你选择的文件夹，可能含有你的 Windows 用户名：分享前请检查。
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| 从导出的文件中应用设置、启动选项和加载器，然后重新启动 SimpLoaderVI。
SimpLoaderVI settings ||| SimpLoaderVI 设置
Settings exported to {0}. ||| 设置已导出到 {0}。
The settings could not be exported: ||| 无法导出设置：
The settings could not be imported: ||| 无法导入设置：
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| 要应用此文件中的设置、启动选项和加载器吗？SimpLoaderVI 会重新启动以使用它们。
Loaders in the file: {0}. ||| 文件中的加载器：{0}。
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| 其中 {0} 个指向此电脑上没有的程序；请在加载器页面修正。
These folders are not on this PC, so the ones set here stay: ||| 这些文件夹不在此电脑上，因此保留这里设置的文件夹：
Settings imported. Close and start SimpLoaderVI again to use them all. ||| 设置已导入。关闭并重新启动 SimpLoaderVI 以全部生效。
Launch from the tray menu ||| 从托盘菜单启动
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| 在托盘图标的右键菜单中添加“启动”和运行器名称，无需打开窗口即可启动它。
The tray menu launches nothing. ||| 托盘菜单不启动任何内容。
Right-click the tray icon and choose Launch {0}. ||| 右键单击托盘图标并选择“启动 {0}”。
Launch {0} ||| 启动 {0}
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} 尚未安装：请在此处安装，之后托盘菜单即可启动它。
Other runners ||| 其他运行器
Other runners: Custom Runners and the runners built from source ||| 其他运行器：自定义运行器和从源码构建的运行器
YOUR GAME ||| 你的游戏
Restore previous build ||| 恢复上一个构建
Show more ||| 显示更多
Show less ||| 显示更少
Shows the notes of the last five versions ||| 显示最近五个版本的说明
Shows only the newest version's notes ||| 只显示最新版本的说明
Full release history on GitHub ||| GitHub 上的完整发布历史
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| 原 Nvidia - VIctory：已更名为 Darner，但运行方式不变。最适合 Nvidia。“安装”会从 git.gtahub.st 上的 Darner 发布页下载最新的 darner.exe；“启动游戏”会运行它；它的输出显示在活动面板的 Darner 标签页中。
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| 在活动面板中打开 ReVIctory 的输出（Ctrl+J）。
Use ||| 使用
Puts this preset's arguments and variables in the boxes below ||| 将此预设的参数和变量填入下方的框中
Save as preset… ||| 另存为预设…
Saves the selected runner's arguments and variables under a name ||| 将所选运行器的参数和变量保存为命名预设
Deletes this preset ||| 删除此预设
Clean build files ||| 清理构建文件
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| 删除构建后残留的文件。运行器仍可使用；下次构建会更久。
Delete previous build ||| 删除上一个构建
Deletes the build kept for Restore previous build. ||| 删除为“恢复上一个构建”保留的构建。
Back up saves before updates ||| 更新前备份存档
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| 更新运行器之前，会先把它的存档复制到备份并校验副本。如果备份失败，更新会停止。
Drag to resize ||| 拖动以调整大小
Report a problem ||| 报告问题
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| 用此日志在 GitHub 上新建问题。个人信息会被隐藏，发送前你能看到全部内容。
Open in its own window ||| 在单独窗口中打开
Dock ||| 停靠
Put the Activity panel back in the main window ||| 将活动面板放回主窗口
Using the preset {0}. ||| 正在使用预设 {0}。
Save as preset ||| 另存为预设
Preset name ||| 预设名称
A preset name can be at most {0} characters. ||| 预设名称最多 {0} 个字符。
Replace the preset {0}? ||| 替换预设 {0}？
A runner can have at most {0} presets. Delete one first. ||| 一个运行器最多有 {0} 个预设。请先删除一个。
Saved the preset {0}. ||| 已保存预设 {0}。
Delete the preset {0}? ||| 删除预设 {0}？
Deleted the preset {0}. ||| 已删除预设 {0}。
Before the first install ||| 首次安装之前
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0} 由其他人制作，并非 SimpLoaderVI。下载来源：
Nobody here checks its code. Install it only if you trust where it comes from. ||| 这里没有人检查它的代码。只有在你信任其来源时才安装。
Install {0}? ||| 安装 {0}？
[ok] Save backup: there are no saves to back up yet. ||| [ok] 存档备份：还没有可备份的存档。
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] 已在更新前备份并校验存档（{0} 个游戏）。可在“存档”页面恢复。
The saves could not be backed up, so the update was stopped: ||| 无法备份存档，因此已停止更新：
The saves could not be backed up, so {0} was not updated. ||| 无法备份存档，因此未更新 {0}。
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] 如果反复出现，请使用活动面板顶部的“报告问题”。发送前你能看到全部内容。
Open GitHub issue ||| 打开 GitHub 问题
Copy ||| 复制
The browser could not be opened. Use Copy and paste the text into a new issue. ||| 无法打开浏览器。请使用“复制”并把文本粘贴到新问题中。
Copied ||| 已复制
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| 这会用下方文本在 GitHub 上新建一个问题。文件夹、用户名和计算机名、MAC 地址和 Steam ID 都会被隐藏。在你于 GitHub 上点击 Submit 之前不会发送任何内容，你也可以先在那里修改文本。
Build files ||| 构建文件
No previous build ||| 没有上一个构建
Previous build ||| 上一个构建
Delete {0}'s build files? ||| 删除 {0} 的构建文件？
The runner keeps working. Its next update or build takes longer, because they are made again. ||| 运行器仍可使用。下次更新或构建会更久，因为这些文件要重新生成。
Could not delete {0}'s build files: {1} ||| 无法删除 {0} 的构建文件：{1}
Could not delete {0}'s previous build: {1} ||| 无法删除 {0} 的上一个构建：{1}
{0}'s previous build ||| {0} 的上一个构建
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| 回到上次更新前的构建。当前构建会被保留，因此可以用同样方式撤销。
Go back to {0}'s previous build? ||| 回到 {0} 的上一个构建？
The current build is kept in its place, so this can be undone the same way. ||| 当前构建会保留在它的位置，因此可以用同样方式撤销。
Could not restore {0}'s previous build: {1} ||| 无法恢复 {0} 的上一个构建：{1}
{0}: the previous build is back in use. ||| {0}：已重新使用上一个构建。
PRESETS ||| 预设
""";
}
