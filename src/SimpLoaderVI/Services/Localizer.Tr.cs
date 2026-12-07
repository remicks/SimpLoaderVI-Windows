// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

// English text ||| Turkish text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string TrData = """
- New Update available ||| Yeni güncelleme var
Minimize ||| Küçült
Maximize / Restore ||| Büyüt / Geri yükle
Close ||| Kapat
Github Page ||| GitHub sayfası
Home ||| Ana sayfa
Launch ||| Başlat
Save ||| Kaydet
Mods ||| Modlar
Port Status ||| Port durumu
Runners ||| Runner'lar
Settings ||| Ayarlar
Language ||| Dil
A new launcher update is available ||| Yeni bir launcher güncellemesi mevcut
Questions & Requests? ||| Sorular ve istekler?
Click here ||| Buraya tıkla
Rename this runner ||| Bu runner'ı yeniden adlandır
Launch options for this runner ||| Bu runner için başlatma seçenekleri
Runner Status ||| Runner durumu
Please select a runner ||| Lütfen bir runner seçin
Runner Settings ||| Runner ayarları
GPU: Off ||| GPU: Kapalı
Console: N/A ||| Konsol: Yok
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Ekran kartınızı seçin (AMD, Nvidia veya Kapalı). Kapalıyken önerilen ayarlar devre dışı kalır.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Bu runner için Xbox Series X, Xbox Series S ve KAPALI arasında geçiş yapmak için tıklayın.
↻  Update Source ||| ↻  Kaynağı güncelle
Download or update the runner's source with git. Nothing is built or run. ||| Runner'ın kaynağını git ile indirin veya güncelleyin. Hiçbir şey derlenmez veya çalıştırılmaz.
Install / Update ||| Kur / Güncelle
⚙  Build ||| ⚙  Derle
Build the source that is already downloaded. The source is not updated. ||| Zaten indirilmiş kaynağı derleyin. Kaynak güncellenmez.
▶  Launch Game ||| ▶  Oyunu başlat
Emulator version: - ||| Emülatör sürümü: -
Emulator version: not installed ||| Emülatör sürümü: kurulu değil
Emulator version: unknown ||| Emülatör sürümü: bilinmiyor
Emulator version: {0} ||| Emülatör sürümü: {0}
Source: {0} · not built yet ||| Kaynak: {0} · henüz derlenmedi
Source: {0} · built: {1} ||| Kaynak: {0} · derlendi: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| Oyun klasörü ve oyun exe'si seçilmedi. Lütfen Ayarlar'dan seçin.
Send ||| Gönder
Git is unavailable ||| Git kullanılamıyor
Downloaded, not built ||| İndirildi, derlenmedi
Not installed ||| Kurulu değil
Source newer than build ||| Kaynak, derlemeden daha yeni
Up to date ||| Güncel
New update available ||| Yeni güncelleme var
Could not check for updates ||| Güncellemeler kontrol edilemedi
Best with Both ||| En iyisi: İkisi de
Best with AMD ||| En iyisi: AMD
Best with Nvidia ||| En iyisi: Nvidia
Best with Unknown ||| En iyisi: Bilinmiyor
Custom GitHub Repository ||| Özel GitHub deposu
Green: Runner is installed and up to date. ||| Yeşil: Runner kurulu ve güncel.
Red: Runner repository was deleted or is no longer working. ||| Kırmızı: Runner deposu silinmiş veya artık çalışmıyor.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Sarı: Üst akışta yeni kaynak var (Kaynağı güncelle) ya da indirildi ama henüz derlenmedi (Derle).
Yellow: Runner is installed, but an update is available. ||| Sarı: Runner kurulu, ama bir güncelleme var.
Black: Runner is not built yet. ||| Siyah: Runner henüz derlenmedi.
Black: Runner is not installed yet. ||| Siyah: Runner henüz kurulu değil.
Welcome to Americas Launcher ||| Americas Launcher'a hoş geldiniz
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Bir runner kurun, ayarlarınızı seçin ve oyunun kendi kopyanızı başlatın. Launcher ücretsizdir ve her zaman ücretsiz kalacaktır.
Quick Play ||| Hızlı oyun
Start setup ||| Kurulumu başlat
Check Update ||| Güncellemeyi kontrol et
Build ||| Derle
Play ||| Oyna
Update ||| Güncelle
Quick Play settings ||| Hızlı oyun ayarları
Change Settings ||| Ayarları değiştir
New Setup ||| Yeni kurulum
Delete Setup ||| Kurulumu sil
Planned / Future Updates ||| Planlanan / gelecek güncellemeler
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Zamanla daha fazla launcher dili eklenecek (İngilizce, Rusça, İspanyolca, Fransızca, Türkçe, Lehçe, Portekizce ve Basitleştirilmiş Çince zaten mevcut).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  Kelvaroq runner'ı eklenecek. Hâlâ geliştiricisi tarafından yapılıyor ve yayınlandığında buraya eklenecek.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  Runner güncellemeleri desteklenecek ve launcher bunlarla güncel tutulacak.
Release Notes ||| Sürüm notları
Buy me a coffee ||| Bana bir kahve ısmarla
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Güncellemeyi kontrol et, derle, sonra oyna.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Bir kez kurun: bir runner ve ayarlarını seçin. Bundan sonra yalnızca Güncellemeyi kontrol et, Derle ve Oyna.
Darner has nothing to build: Update downloads darner.exe. ||| Darner'ın derlenecek bir şeyi yok: Güncelle, darner.exe'yi indirir.
Setup saved. Press Check Update. ||| Kurulum kaydedildi. Güncellemeyi kontrol et'e basın.
Checking... ||| Kontrol ediliyor...
darner.exe is not downloaded yet. Press Update. ||| darner.exe henüz indirilmedi. Güncelle'ye basın.
A new release is available ({0}). Press Update. ||| Yeni bir sürüm var ({0}). Güncelle'ye basın.
A new release is available. Press Update. ||| Yeni bir sürüm var. Güncelle'ye basın.
Up to date. ||| Güncel.
Not installed yet. Press Update to download it, then Build. ||| Henüz kurulu değil. İndirmek için Güncelle'ye, sonra Derle'ye basın.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Bu Özel Runner'ın henüz bir GitHub adresi yok. Dişli > Ayarları değiştir'i kullanın.
Could not read the latest release. ||| En son sürüm okunamadı.
Could not check (offline or git missing). ||| Kontrol edilemedi (çevrimdışı veya git yok).
Could not check: {0} ||| Kontrol edilemedi: {0}
Rename runner ||| Runner'ı yeniden adlandır
Name for this Custom Runner: ||| Bu Özel Runner için ad:
OK ||| Tamam
Cancel ||| İptal
Next ||| İleri
1. Choose the runner for Quick Play: ||| 1. Hızlı oyun için runner'ı seçin:
Darner: DLSS settings ||| Darner: DLSS ayarları
{0}: Custom Runner settings ||| {0}: Özel Runner ayarları
{0}: Recommended settings & Launch options ||| {0}: Önerilen ayarlar ve başlatma seçenekleri
Save and finish setup ||| Kaydet ve kurulumu bitir
Save and close ||| Kaydet ve kapat
Enter the GitHub URL of this Custom Runner first. ||| Önce bu Özel Runner'ın GitHub adresini girin.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Hızlı oyun kurulumu silinsin mi? Kurulu runner'lar ve ayarları korunur.
Start a new setup? It replaces the current one. ||| Yeni bir kurulum başlatılsın mı? Mevcut kurulumun yerini alır.
  by TrustNo1-Coder |||   by TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Eski adı Nvidia - VIctory: Darner olarak yeniden adlandırıldı, ama aynı şekilde çalışıyor. En iyisi: Nvidia. Kur, git.gtahub.st'deki Darner sürümlerinden en yeni darner.exe'yi indirir; Play with Framegen bunu başlatır ve günlüğünü aşağıda gösterir.
1. Get the runner ||| 1. Runner'ı al
Install ▾ ||| Kur ▾
Install last ||| Son sürümü kur
Downloads the newest darner.exe. ||| En yeni darner.exe'yi indirir.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| Son sürümü kur en yeni darner.exe'yi indirir. Eski sürümü kur daha önceki bir sürümü seçmenizi sağlar. İkisi de nereye kaydedileceğini sorar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| En yeni sürüm bozuksa darner.exe'nin önceki bir sürümünü seçin.
Install an older version ||| Eski bir sürümü kur
Choose a release of darner.exe to download: ||| İndirmek için bir darner.exe sürümü seçin:
Loading releases... ||| Sürümler yükleniyor...
Could not load the releases: {0} ||| Sürümler yüklenemedi: {0}
No releases with a darner.exe were found. ||| darner.exe içeren hiçbir sürüm bulunamadı.
{0}  (installed) ||| {0}  (kurulu)
Install old ||| Eski sürümü kur
Checks whether the runner has a newer release. ||| Runner'ın daha yeni bir sürümü olup olmadığını kontrol eder.
2. Play ||| 2. Oyna
Play with Framegen ||| Framegen ile oyna
Starts the downloaded darner.exe. ||| İndirilen darner.exe'yi başlatır.
Stop ||| Durdur
3. DLSS settings ||| 3. DLSS ayarları
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| Oyunun F1 menüsüyle aynı ayarlar, darner-settings.txt dosyasına kaydedilir (yalnızca bunlar değişir; dosyanın geri kalanı olduğu gibi kalır). Bir sonraki başlatmada uygulanır.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Bu ayarları değiştirmek için Darner runner'ını kurun ve oyunu bir kez çalıştırın. Ayar dosyası çalıştığında otomatik oluşturulur.
FRAME GEN TYPE ||| KARE ÜRETİM TÜRÜ
FRAME RATE CAP ||| KARE HIZI SINIRI
CONSOLE ||| KONSOL
SERIES X PICTURE ||| SERIES X GÖRÜNTÜSÜ
SERIES S PICTURE (sets the DLSS mode) ||| SERIES S GÖRÜNTÜSÜ (DLSS modunu ayarlar)
DLSS MODEL ||| DLSS MODELİ
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Bu projeden olmayan bir mod: RTX 20 ve 30 kartlarında DLSS kare üretimi.
FPS at the top ||| Üstte FPS
Shows the frame rate at the top of the picture. ||| Kare hızını görüntünün üstünde gösterir.
Stats panel (F3) ||| İstatistik paneli (F3)
The stats panel in the game. ||| Oyundaki istatistik paneli.
Fullscreen (no border) ||| Tam ekran (kenarlıksız)
Mouse capture ||| Fare yakalama
Mouse and keyboard ||| Fare ve klavye
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Fare ve klavyeyle oynanır (oyunda F1 > KEY BINDINGS tuşları değiştirir).
Keybinds ||| Tuş atamaları
Preload shaders (next start only) ||| Shader'ları önceden yükle (yalnızca bir sonraki başlatmada)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Oyun başlamadan önce her shader'ı oluşturur: biraz, belki uzun sürer. Bir kez yapılır, bir sonraki Framegen ile oynamada.
Other settings ||| Diğer ayarlar
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| Oyunun F1 menüsünün geri kalanı: görüntü ince ayarları, kontroller ve performans anahtarları. Aynı Kaydet düğmesiyle kaydedilir.
Save settings ||| Ayarları kaydet
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| İpucu: oyunun içindeyken, oyunun kendi ayarlar menüsünü açmak için F1'e basın (DLSS, kare üretimi, kare hızı sınırı ve daha fazlası).
Log ||| Günlük
Installed: {0} (release {1}) ||| Kurulu: {0} (sürüm {1})
Installed: {0} ||| Kurulu: {0}
Not installed yet. Click Install. ||| Henüz kurulu değil. Kur'a tıklayın.
Downloading darner.exe... ||| darner.exe indiriliyor...
Downloading darner.exe... {n0}% ||| darner.exe indiriliyor... %{n0}
Downloading darner.exe... {n0} MB ||| darner.exe indiriliyor... {n0} MB
Install failed: {0} ||| Kurulum başarısız: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| En son sürüm: {0}. Kurulu sürüm bilinmiyor: güncellemek için Kur'a tıklayın.
Up to date (release {0}). ||| Güncel (sürüm {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Bir güncelleme var ({0} -> {1}). Güncellemek için Kur'a tıklayın.
Could not check (offline?). ||| Kontrol edilemedi (çevrimdışı mı?).
Loaded from {0} ||| {0} konumundan yüklendi
Saved. Applies at the next start of darner.exe. ||| Kaydedildi. darner.exe'nin bir sonraki başlatmasında uygulanır.
Could not save: {0} ||| Kaydedilemedi: {0}
Choose the folder with your game files and exe ||| Oyun dosyalarınızın ve exe'nin bulunduğu klasörü seçin
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| darner.exe, oyun dosyalarınızın ve oyunun exe'sinin bulunduğu klasöre indirilmelidir (game_scarlett_master.exe'nin bulunduğu klasör).
Next, choose that folder. ||| Ardından bu klasörü seçin.
Mouse and keyboard defaults (Darner) ||| Fare ve klavye varsayılanları (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| "Fare ve klavye" seçeneğini açın ve kaydedin. Oyunda tuşları değiştirmek için F1 > Tuş atamaları (fare ve klavye) yolunu izleyin. {0} içindeki bindings.ini dosyasına kaydedilirler.
Sensitivity ||| Hassasiyet
Move up ||| Yukarı hareket
Move down ||| Aşağı hareket
Move left ||| Sola hareket
Move right ||| Sağa hareket
Right trigger (RT) ||| Sağ tetik (RT)
Left trigger (LT) ||| Sol tetik (LT)
Left bumper (LB) ||| Sol tampon (LB)
Right bumper (RB) ||| Sağ tampon (RB)
Left stick click (LS) ||| Sol analog tıklama (LS)
Right stick click (RS) ||| Sağ analog tıklama (RS)
Menu ||| Menü
View ||| Görünüm
D-pad up ||| D-pad yukarı
D-pad down ||| D-pad aşağı
D-pad left ||| D-pad sol
D-pad right ||| D-pad sağ
Data is fetched live from  ||| Veriler canlı olarak şuradan alınır:
Loading... ||| Yükleniyor...
Refresh ||| Yenile
Overall progress · closest effort to playable ||| Genel ilerleme · oynanabilirliğe en yakın çaba
Top 3 avg: --% ||| İlk 3 ort.: --%
Top 3 avg: {0}% · Reached: {1} ||| İlk 3 ort.: %{0} · Ulaşılan: {1}
Story progress ||| Hikâye ilerlemesi
Rendering ||| Render
Performance ||| Performans
Stability ||| Kararlılık
What changed ||| Neler değişti
Click any runner to open its GitHub repository in your browser. ||| Tarayıcınızda GitHub deposunu açmak için herhangi bir runner'a tıklayın.
Open GitHub ↗ ||| GitHub'ı aç ↗
Standalone program. Opens its GitHub repository. ||| Bağımsız program. GitHub deposunu açar.
Report a test ||| Test bildir
Failed to load: {0} ||| Yüklenemedi: {0}
All Victory-based runners support this page. ||| Tüm Victory tabanlı runner'lar bu sayfayı destekler.
Save folder ||| Kayıt klasörü
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Otomatik bulundu: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. Oyun kimliği her bilgisayarda farklıdır, bu yüzden launcher bunu sizin için bulur. Birden fazla varsa hangi oyun kimliğinin kullanılacağını seçebilirsiniz.
Open save folder ||| Kayıt klasörünü aç
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Henüz kayıt klasörü yok. Darner runner'ını kurun ve oyunu bir kez çalıştırın; klasör otomatik oluşturulur.
Only works with the Darner based runner. ||| Yalnızca Darner tabanlı runner ile çalışır.
Mods folder ||| Mod klasörü
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. Eksikse launcher bunu oluşturur. Runner bir sonraki başlatmada içindeki her .dll dosyasını yükler. Klasör buradan değiştirilemez.
Open mods folder ||| Mod klasörünü aç
No mods are installed. ||| Hiçbir mod kurulu değil.
Installed in the mods folder: {0} ||| Mod klasöründe kurulu: {0}
The mods folder could not be created: {0} ||| Mod klasörü oluşturulamadı: {0}
Open folder ||| Klasörü aç
Could not open the folder: {0} ||| Klasör açılamadı: {0}
Configure your game directory, executable path, storage, and launcher updates. ||| Oyun dizinini, exe yolunu, depolamayı ve launcher güncellemelerini yapılandırın.
Check for Updates ||| Güncellemeleri kontrol et
Auto Update: OFF ||| Otomatik güncelleme: KAPALI
Auto Update: ON ||| Otomatik güncelleme: AÇIK
Current version ||| Geçerli sürüm
Current version: v{0} ||| Geçerli sürüm: v{0}
Update Now ||| Şimdi güncelle
Game Folder ||| Oyun klasörü
Select Game Folder ||| Oyun klasörünü seç
Game Executable ||| Oyun exe'si
Select Game Exe ||| Oyun exe'sini seç
Custom Runners ||| Özel runner'lar
Three slots for your own runners. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Kendi runner'larınız için üç yuva. GitHub deposunun adresini sonunda .git olmadan girin. Örnek: https://github.com/Marvisak/VIctory
Recommended Settings & Launch Options ||| Önerilen ayarlar ve başlatma seçenekleri
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Her runner projesinin önerdikleri (Başlat ekranında ekran kartınızı seçin) ve buna ait kendi ek argümanlarınız ve değişkenleriniz. Sizinkiler önerilenlerin yerine geçer.
Recommended settings ||| Önerilen ayarlar
Recommended settings: ON ||| Önerilen ayarlar: AÇIK
Recommended settings: OFF ||| Önerilen ayarlar: KAPALI
Launch options ||| Başlatma seçenekleri
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| EK ARGÜMANLAR
Added after the runner's own arguments, e.g. --console series-s ||| Runner'ın kendi argümanlarından sonra eklenir, ör. --console series-s
ENVIRONMENT VARIABLES ||| ORTAM DEĞİŞKENLERİ
Name ||| Ad
Value ||| Değer
Remove ||| Kaldır
None yet. Add one, or paste a list of NAME=value lines. ||| Henüz yok. Bir tane ekleyin veya NAME=value satırlarından oluşan bir liste yapıştırın.
+ Add ||| + Ekle
Add a variable ||| Değişken ekle
Paste list ||| Listeyi yapıştır
Add NAME=value lines from the clipboard ||| Panodan NAME=value satırları ekle
Copy list ||| Listeyi kopyala
Copy these variables as NAME=value lines ||| Bu değişkenleri NAME=value satırları olarak kopyala
Remove all ||| Tümünü kaldır
Remove every variable for this runner ||| Bu runner için tüm değişkenleri kaldır
Storage & Cache ||| Depolama ve önbellek
Installed runners, the pipeline / shader cache and custom folders. Cool Start resets everything. ||| Kurulu runner'lar, pipeline / shader önbelleği ve özel klasörler. Cool Start her şeyi sıfırlar.
Cool Start (Reset) ||| Cool Start (Sıfırla)
Delete all runners, cache, and Americas Launcher local files to start fresh ||| Baştan başlamak için tüm runner'ları, önbelleği ve Americas Launcher yerel dosyalarını sil
Refresh Sizes ||| Boyutları yenile
Custom Directories ||| Özel dizinler
Runners Folder ||| Runner klasörü
Browse... ||| Gözat...
Reset ||| Sıfırla
Pipeline Cache ||| Pipeline önbelleği
Pipeline / Shader Cache ||| Pipeline / shader önbelleği
Delete Cache ||| Önbelleği sil
Installed Runners ||| Kurulu runner'lar
Delete ||| Sil
Review Before Build: OFF ||| Derlemeden önce incele: KAPALI
Review Before Build: ON ||| Derlemeden önce incele: AÇIK
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Kur / Güncelle'yi, Kaynağı güncelle (runner'ı git ile indirir, hiçbir şey derlemez veya çalıştırmaz) ve Derle (indirilen kaynağı güncellemeden derler) olarak böler; böylece runner'ın yeni kodu derlenmeden önce incelenebilir.
Select Custom Runners Directory ||| Özel runner'lar dizinini seç
Select Custom Pipeline / Shader Cache Directory ||| Özel pipeline / shader önbellek dizinini seç
Select the game folder ||| Oyun klasörünü seçin
Select the game exe (Game.exe) ||| Oyun exe'sini seçin (Game.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| Darner için önerilen ayarlar devre dışı (runner kendi ayarlarını yönetir).
GPU is set to Off — recommended settings are disabled. ||| GPU kapalı olarak ayarlandı — önerilen ayarlar devre dışı.
This runner has no recommended settings. ||| Bu runner'ın önerilen ayarı yok.
Arguments: {0} ||| Argümanlar: {0}
Environment variables: none. ||| Ortam değişkenleri: yok.
Environment variables: ||| Ortam değişkenleri:
No runners are installed yet. Install one on the Launch page first. ||| Henüz hiçbir runner kurulu değil. Önce Başlat sayfasından birini kurun.
Nothing to paste: copy lines like NAME=value first. ||| Yapıştırılacak bir şey yok: önce NAME=value gibi satırlar kopyalayın.
Nothing to copy yet. ||| Henüz kopyalanacak bir şey yok.
Copied {n0} variable(s) to the clipboard. ||| {n0} değişken panoya kopyalandı.
Could not copy: {0} ||| Kopyalanamadı: {0}
Not saved: {0} ||| Kaydedilmedi: {0}
Saved. No launch options. It starts normally. ||| Kaydedildi. Başlatma seçeneği yok. Normal şekilde başlar.
No launch options. It starts normally. ||| Başlatma seçeneği yok. Normal şekilde başlar.
Saved. {n0} variable(s), arguments: {1}. ||| Kaydedildi. {n0} değişken, argümanlar: {1}.
Saved. {n0} variable(s). ||| Kaydedildi. {n0} değişken.
{n0} variable(s), arguments: {1}. ||| {n0} değişken, argümanlar: {1}.
{n0} variable(s). ||| {n0} değişken.
Add a name. ||| Bir ad ekleyin.
A name cannot contain =. ||| Bir ad = içeremez.
This name is already in a row above. ||| Bu ad yukarıdaki bir satırda zaten var.
Checking for updates... ||| Güncellemeler kontrol ediliyor...
No releases published yet (current: v{0}). ||| Henüz yayınlanmış sürüm yok (geçerli: v{0}).
Update available: {0} (current: v{1}). ||| Güncelleme var: {0} (geçerli: v{1}).
You are up to date (v{0}). ||| Güncelsiniz (v{0}).
Latest release: {0} (current: v{1}). ||| En son sürüm: {0} (geçerli: v{1}).
Could not check for updates: {0} ||| Güncellemeler kontrol edilemedi: {0}
Update failed: {0} ||| Güncelleme başarısız: {0}
Update {0} found, but its download is not ready yet. ||| Güncelleme {0} bulundu, ama indirmesi henüz hazır değil.
Updating to {0}... the launcher restarts by itself. ||| {0} sürümüne güncelleniyor... launcher kendi kendini yeniden başlatır.
Updating to {0}: {1} ||| {0} sürümüne güncelleniyor: {1}
Auto Update failed: {0} ||| Otomatik güncelleme başarısız: {0}
Downloading update... ||| Güncelleme indiriliyor...
Extracting update... ||| Güncelleme çıkarılıyor...
Restarting launcher... ||| Launcher yeniden başlatılıyor...
Downloading update... {0}% ||| Güncelleme indiriliyor... %{0}
Checking the download... ||| İndirme kontrol ediliyor...
Installing update... ||| Güncelleme kuruluyor...
Restore previous version ||| Önceki sürümü geri yükle
Puts back the version you had before the last update and restarts. ||| Son güncellemeden önceki sürümü geri getirir ve yeniden başlatır.
Restore v{0} ||| v{0} sürümünü geri yükle
Updated from v{0} to v{1}. ||| v{0} sürümünden v{1} sürümüne güncellendi.
Updated to v{0}. ||| v{0} sürümüne güncellendi.
Put SimpLoaderVI v{0} back and restart? ||| SimpLoaderVI v{0} geri yüklenip yeniden başlatılsın mı?
Restore failed: {0} ||| Geri yükleme başarısız: {0}
Install SimpLoaderVI {0} now? ||| SimpLoaderVI {0} şimdi yüklensin mi?
SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again. ||| SimpLoaderVI yükleyiciyi indirip doğrular, kapanır, sessizce yükler ve yeniden açılır.
SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it. ||| SimpLoaderVI güncellemeyi indirip doğrular, program dosyalarını değiştirir ve yeniden başlar. Mevcut sürüm, geri yükleyebilmeniz için saklanır.
Your settings, loaders, saves and mods are not changed. ||| Ayarlarınız, loader'larınız, kayıtlarınız ve modlarınız değişmez.
Update SimpLoaderVI ||| SimpLoaderVI'ı güncelle
Updating SimpLoaderVI ||| SimpLoaderVI güncellemesi
Restoring the previous version ||| Önceki sürümü geri yükleme
Updating to {0}... SimpLoaderVI restarts by itself. ||| {0} sürümüne güncelleniyor... SimpLoaderVI kendiliğinden yeniden başlar.
it took too long. Nothing was installed. ||| çok uzun sürdü. Hiçbir şey yüklenmedi.
GitHub did not answer in time. ||| GitHub zamanında yanıt vermedi.
Update available: {0} (current: v{1}). Its download is not ready yet. ||| Güncelleme mevcut: {0} (mevcut: v{1}). İndirmesi henüz hazır değil.
Checking the release checksums... ||| Sürüm sağlama toplamları kontrol ediliyor...
Unpacking the update... ||| Güncelleme açılıyor...
Starting the installer... ||| Yükleyici başlatılıyor...
GitHub is limiting update checks right now. Try again later. ||| GitHub şu anda güncelleme kontrollerini sınırlıyor. Daha sonra tekrar deneyin.
This copy of SimpLoaderVI cannot update itself. Download the new version from the release page. ||| Bu SimpLoaderVI kopyası kendini güncelleyemez. Yeni sürümü sürüm sayfasından indirin.
Error ||| Hata
Cool Start (Clean Reset) ||| Cool Start (Temiz sıfırlama)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| Cool Start, kurulu tüm runner'ları (Victory / XCL), pipeline/shader önbelleğini siler ve Americas Launcher yerel dosyalarını sıfırlar.
Are you sure you want to start fresh? ||| Baştan başlamak istediğinizden emin misiniz?
Cool Start complete. All runners and local files have been reset. ||| Cool Start tamamlandı. Tüm runner'lar ve yerel dosyalar sıfırlandı.
Cool Start failed: {0} ||| Cool Start başarısız: {0}
Remove all {n0} environment variable(s) for {1}? ||| {1} için tüm {n0} ortam değişkeni kaldırılsın mı?
Remove all variables ||| Tüm değişkenleri kaldır
Failed to delete pipeline cache: {0} ||| Pipeline önbelleği silinemedi: {0}
Failed to delete {0}: {1} ||| {0} silinemedi: {1}
No GitHub URL is set for this runner yet. ||| Bu runner için henüz bir GitHub adresi ayarlanmadı.
Could not open browser: {0} ||| Tarayıcı açılamadı: {0}
Before you launch ||| Başlatmadan önce
Before the game starts: ||| Oyun başlamadan önce:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • Pipeline seçeneği artık yok. Oyun önbelleğini oynarken zaten toplar. İkinci veya üçüncü oynayışta pipeline'lar oluşturulmuş olur.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • Xbox Series S / X seçeneği bazı runner'larla çalışmaz. Siyah ekran veya çökme alırsanız diğer Xbox Series sürümünü deneyin.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • Her runner'ın önerilen ayarlarını kullanmanız önerilir. Önerilen ayarları ve ne işe yaradıklarını Ayarlar'da görebilirsiniz.
What limits FPS (F2) ||| Kare hızını ne sınırlıyor (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Üstteki bir satır kare hızını neyin sınırladığını (kart, işlemci, hâlâ üretilen shader'lar) ve neyin yardımcı olabileceğini gösterir. F2, oynarken bunu açar veya kapatır.
Controls ||| Kontroller
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Otomatik: Kontrolcü ipuçları; fare ve klavye açıkken klavye ipuçları. Gamepad, DualSense: Yalnızca kontrolcüler. Klavye: Oyun her zaman klavye ve fareyi görür.
Vehicle auto-center ||| Araç otomatik ortalama
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Açık: Oyun, sürdüğünüz aracın arkasına kamerayı geri döndürür. Kapalı: Kamera çevirdiğiniz yerde kalır.
English keyboard ||| İngilizce klavye
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Açık: Oyun penceresinde İngilizce klavye düzeni kullanılır, böylece başka bir dil girişi tuşları almaz.
GPU (part of its name) ||| GPU (adının bir parçası)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Birden fazla ekran kartı olan bir bilgisayarda oyunu hangi kartın çalıştıracağı. Otomatik, Windows ve oyunun seçmesine izin verir.
Frame gen paused in movies ||| Kare üretimi filmlerde duraklatılır
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Açık: Oyun bir film oynatırken kare üretimi duraklar. Dünyada oyun neredeyse her karede bir film üzerinde çalışır, bu yüzden açık bırakılırsa kare üretimi sürekli kapalı kalabilir.
Force 3x on RTX 40 (mod) ||| RTX 40'ta 3x'i zorla (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: MFG unlocker (bir mod) üzerinden 3x DLSS kare üretimi. RTX 40'ta flip ölçümü yok: Akış 2x'ten daha az düzenli. Kart daha azını verirse 2x kalır. Bir sonraki başlatmada uygulanır.
Light estimate ||| Işık tahmini
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Oyunun ışın izlemesiyle aydınlattığı yerler için ışık; onsuz yapılır. Daha yüksek, gölgede daha parlak. Kapalı: Yok, bu yüzden odalar ve gölgeler daha karanlık olur.
Gray shadow lift ||| Gri gölge yükseltme
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Arayüzden önce karanlık sahne piksellerini aydınlatır. %0 kapalı, %100 en yüksek gri yükseltmedir. Canlı uygulanır ve yeniden başlatmadan kaydedilir.
Neutral probe light ||| Nötr sonda ışığı
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Açık: Işık tahmininin olmadığı yerlerde renkli ton yerine düz gri ışık. Işın izleme açıkken veya ışık tahmini kapalıyken etkisi yoktur.
Reflection estimate ||| Yansıma tahmini
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Açık: Yansımalara, gökyüzü yerine gösterecekleri şeyin yer tutucusu verilir. Garip renkler alabilir: Yansımalar yanlış görünüyorsa kapatın.
Fog cap ||| Sis sınırı
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| Sis ve puslu havanın alabileceği en fazla ışık. Düşük değer, sisin çok parlamasını önler. Yok: Oyunun yaptığı gibi.
Ray tracing ||| Işın izleme
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| Oyunun ışın izlemesi: Işık, gölgeler, yansımalar. En iyi görünür, ama daha yavaştır ve daha fazla kart belleği ister. Kapalı: Işık tahmini yerini alır.
Water light ||| Su ışığı
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Açık: Su kendi derinliğinin ışığını alır. Kapalı: Su daha koyu ve mavi olur, biraz daha hızlı.
Face relocation and heat haze ||| Yüz yeniden konumlandırma ve sıcak hava bulanıklığı
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Dışarıda bırakılır: Oyunun iki adımı atlanır: yüz yeniden konumlandırma ve sıcak hava bulanıklığı. Daha hızlı, ama bazı kartlarda görüntüyü bozuyorlardı. Çalıştır: Oyun ikisini de yapar.
Repainted textures ||| Yeniden boyanan dokular
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Oyunun bunu söylemeden yeniden boyadığı dokulara bu sıklıkta bakılır. Daha sık, değişiklikleri daha erken gösterir ama zaman alır. Kapalı: Olağan kontroller.
Early depth test ||| Erken derinlik testi
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Açık: Konsoldaki gibi, arkasında kalan pikseller renklendirilmeden atılır. Daha hızlı. Kapalı yalnızca testler içindir.
Skip big copy-backs ||| Büyük geri kopyalamaları atla
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Açık: Shader'ların büyük tamponlara yazdığı veriler her karede bilgisayara geri kopyalanmaz, kartta kalır. Daha hızlı. Kapalı yalnızca görüntünün eksik bir parçasını test etmek içindir.
Soft views (no cut freezes) ||| Yumuşak görünümler (kesmelerde donma yok)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Açık: Oyunun iki kez eşlediği bellek, pencere görünümleri yerine kopya olarak tutulur; pencere görünümleri kesmelerde oyunu donduruyordu.
Texture no wait ||| Doku beklemesiz
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Açık: Hâlâ yüklenen bir doku, beklenmeden mevcut haliyle gösterilir. Daha az takılma, bir an için bulanık doku.
Relay (speed, triangles) ||| Aktarma (hız, üçgenler)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Oyunun çizimini bizim iş parçacıklarımızdan birinden karta gönderir. Yüksek aşamalar daha hızlıdır ve bazı bilgisayarlarda bozuk üçgenler gösterebilir: Gösteriyorsa düşürün.
Card steps ||| Kart adımları
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| CPU'da kartı bekleyen adımlar, sırayla kartta yapılır. Yüksek aşamalar daha hızlıdır: Görüntü bozulursa düşürün.
Constants after placed copies ||| Yerleştirilmiş kopyalardan sonra sabitler
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Açık: Bir kopyanın az önce yazdığını okuyan bir doldurma, beklemeden kartın kendisinden alır. Bazı bilgisayarlarda daha hızlı.
Narrow GPU barriers ||| Dar GPU bariyerleri
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Açık: GPU işleri arasındaki beklemeler yalnızca kullanılanı kapsar, her şeyi değil. Daha hızlı olabilir. Bir test: Görüntü bozulursa kapatın.
Indirect batch ||| Dolaylı toplu iş
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Kartın hesapladığı oyun çizimleri toplu halde gönderilir. Yüksek aşamalar daha çok toplar: Daha hızlı. Görüntünün parçaları kayboluyorsa düşürün.
Card compares from (KB) ||| Kart karşılaştırmaları (KB'den itibaren)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| Değişiklikler için CPU yerine kartta kontrol edilen en küçük oyun tamponu. 64, orada daha fazla kontrol yapar: Daha az CPU süresi, daha fazla kart belleği.
Constants heap in place ||| Sabitler yığını yerinde
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Açık: Oyunun küçük grafik yığını kopya olarak değil, kart belleğinde yerinde yaşar. Bir test: Görüntü bozulursa kapatın.
Thin lists ||| İnce listeler
Video memory limit ||| Video belleği sınırı
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Oyunun kullandığı video belleğini sınırlar; diğer programlar için yer bırakır. MB cinsinden bir sayı, en az 2048. Boş: Windows'un bütçesi.
Clear shader cache ||| Shader önbelleğini temizle
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Açık: Başlangıçta çevrilmiş shader'ları siler, böylece yeniden oluşturulurlar. Bir güncelleme görüntüyü bozduktan sonra kullanın.
Preload shaders ||| Shader'ları önceden yükle
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Açık: Oyun başlamadan önce tüm shader'ları oluşturur. Sonradan daha az takılma, ama ilk beklemesi uzun.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Açık: Oyunun çizim çağrıları bizim iş parçacıklarımızda kaydedilir. Genellikle daha hızlı. Kare üretimi bunu veya asenkron gönderimi gerektirir.
Join parts ||| Parçaları birleştir
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Oyun işinin kaç parçasının karta tek parça olarak gönderileceği. 8, daha az ama daha büyük parça gönderir: Daha az CPU süresi.
Async submit (frame gen without thin) ||| Asenkron gönderim (ince listeler olmadan kare üretimi)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Açık: Kart için iş, sırayla bizim iş parçacığımızdan gönderilir. Kare üretiminin ince listeler kapalıyken çalışmasını sağlar.
Controls and display ||| Kontroller ve ekran
Frame generation ||| Kare üretimi
Performance (advanced) ||| Performans (gelişmiş)
Picture ||| Görüntü
Hardware ray tracing ||| Donanım ışın izleme
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Oyunun ışınları kartın ışın izleme çekirdeklerinde. Bir deneme: Yukarıdaki Işın izleme yerine, onunla birlikte değil. Işın izleme shader'ları yeniden çevrilir.
More options ||| Diğer seçenekler
Delete darner.exe in folder ||| Klasördeki darner.exe'yi sil
Deletes the darner.exe in the folder you chose. ||| Seçtiğiniz klasördeki darner.exe'yi siler.
Stop the game before deleting darner.exe. ||| darner.exe'yi silmeden önce oyunu durdurun.
There is no darner.exe to delete yet. Install the runner first. ||| Henüz silinecek bir darner.exe yok. Önce runner'ı kurun.
Could not delete darner.exe: {0} ||| darner.exe silinemedi: {0}
1. Custom Runner 1 ||| 1. Özel Runner 1
2. Custom Runner 2 ||| 2. Özel Runner 2
3. Custom Runner 3 ||| 3. Özel Runner 3
1. Get FoxHound ||| 1. FoxHound'u al
1080p to 1440p ||| 1080p'den 1440p'ye
1113x626 (Balanced) ||| 1113x626 (Dengeli)
1280x720 (Quality) ||| 1280x720 (Kalite)
2. Game Settings ||| 2. Oyun ayarları
3. Settings ||| 3. Ayarlar
30 (the game) ||| 30 (oyun)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra Performans, en hızlı)
6x (most) ||| 6x (en fazla)
960x540 (Performance) ||| 960x540 (Performans)
Auto ||| Otomatik
Auto (by mode) ||| Otomatik (moda göre)
Balanced ||| Dengeli
DARK AREAS (number, e.g. 0.8) ||| KARANLIK ALANLAR (sayı, ör. 0.8)
DISPLAY ||| EKRAN
DLAA (native) ||| DLAA (yerel)
Default ||| Varsayılan
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| En son sürümden foxhound-windows-x64.zip dosyasını indirir ve açar.
FSR 3 (older cards) ||| FSR 3 (eski kartlar)
Full (default) ||| Tam (varsayılan)
Half ||| Yarım
High ||| Yüksek
Install ||| Kur
LOG (e.g. warn) ||| GÜNLÜK (ör. warn)
Launch Game ||| Oyunu başlat
Low ||| Düşük
Medium ||| Orta
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Yeniden başlatma gerektirir. Yükleme ekranları ve menü grafikleri her ayarda tam çözünürlükte kalır.
None ||| Yok
Off ||| Kapalı
Open FoxHound ||| FoxHound'u aç
PROCESS PRIORITY ||| İŞLEM ÖNCELİĞİ
PROFILE ||| PROFİL
Quality ||| Kalite
RESOLUTION ||| ÇÖZÜNÜRLÜK
Releases page ||| Sürümler sayfası
Runs standalone. Install downloads the FoxHound zip and unpacks it; Open FoxHound starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Bağımsız çalışır. Kur, FoxHound zip dosyasını indirir ve açar; FoxHound'u aç, kendi ayarlar penceresi olan Foxhound.exe'yi başlatır (ayarları için oyunda F1'e basın).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| STREAMLINE KLASÖRÜ (DLSS için; NVIDIA'nın Streamline SDK'sının bin\x64 klasörü)
Series S (faster) ||| Series S (daha hızlı)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Foxhound.exe'yi başlatır. Ayarları (çözünürlük, DLSS, klasörler...) kendi penceresinde.
TEXTURE LOADING ||| DOKU YÜKLEME
TEXTURE QUALITY (lower uses less video memory) ||| DOKU KALİTESİ (düşük değerler daha az video belleği kullanır)
Ultra Performance ||| Ultra Performans
VRAM LIMIT (GB, or auto) ||| VRAM SINIRI (GB, veya otomatik)
WATER (value from launcher.ini) ||| SU (launcher.ini'deki değer)
Written as it is. Use the value your launcher.ini already has. ||| Olduğu gibi yazılır. launcher.ini dosyanızdaki mevcut değeri kullanın.
Americas Launcher crashed ||| Americas Launcher çöktü
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| "Fare ve klavye"yi açın ve kaydedin. Tuşları değiştirmek için oyunda F1 > Tuş atamaları (fare ve klavye) yolunu izleyin.
Could not save: ||| Kaydedilemedi:
Downloading FoxHound... ||| FoxHound indiriliyor...
Game exe (game_scarlett_master.exe) ||| Oyun exe'si (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Önce Foxhound.exe'yi bir kez çalıştırın: ayar dosyası o zaman oluşur.
Saved. FoxHound uses them the next time it starts. ||| Kaydedildi. FoxHound bunları bir sonraki başlatmasında kullanır.
Streamline folder (bin\x64) ||| Streamline klasörü (bin\x64)
Unpacking... ||| Açılıyor...
The mods folder could not be created: ||| Mod klasörü oluşturulamadı:
Could not check: ||| Kontrol edilemedi:
Custom Runner ||| Özel Runner
Auto Update failed: ||| Otomatik güncelleme başarısız:
Could not check for updates: ||| Güncellemeler kontrol edilemedi:
Failed to load: ||| Yüklenemedi:
Install failed: ||| Kurulum başarısız:
Loaded from ||| Şuradan yüklendi:
Update failed: ||| Güncelleme başarısız:
Custom Runner 1 ||| Özel Runner 1
Custom Runner 2 ||| Özel Runner 2
Custom Runner 3 ||| Özel Runner 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Hazır dosya: "Son sürümü kur" ya da "Eski sürümü kur" leila.exe indirir. Hiçbir şey derlenmez.
Could not load the FoxHound releases: {0} ||| FoxHound sürümleri yüklenemedi: {0}
(experimental) ||| (deneysel)
(installed) ||| (kurulu)
No releases with a foxhound zip were found. ||| foxhound zip'i içeren hiçbir sürüm bulunamadı.
Choose a FoxHound release to download: ||| İndirmek için bir FoxHound sürümü seçin:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Son sürümü kur» en yeni kararlı FoxHound'u indirir. «Eski sürümü kur» deneysel olanlar dahil her sürümü seçmenizi sağlar.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| En yeni kararlı foxhound-windows-x64.zip'i indirir. Deneysel sürümler kullanılmaz.
Pick any FoxHound release, including experimental ones. ||| Deneysel olanlar dahil herhangi bir FoxHound sürümünü seçin.
Darner Save ||| Darner Kayıtları
VIctory Based Runners Save ||| VIctory tabanlı runner'ların kayıtları
Darner Mods ||| Darner Modları
VIctory Based Runners Mods ||| VIctory tabanlı runner'ların modları
Works with the Victory based runners. ||| Victory tabanlı runner'larla çalışır.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Henüz kayıt klasörü yok. Bir Victory tabanlı runner'ı bir kez çalıştırın; klasör otomatik oluşturulur.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use. ||| Otomatik bulunur: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. Title ID her bilgisayarda farklıdır, bu yüzden launcher onu sizin için bulur. Birden fazla varsa hangi oyun kimliğinin kullanılacağını seçebilirsiniz.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. Yoksa launcher oluşturur. Klasör burada değiştirilemez.
# ---- pages and messages added in 2.2.2
Toggle navigation (Ctrl+B) ||| Gezinmeyi göster veya gizle (Ctrl+B)
Cancel download ||| İndirmeyi iptal et
Stop the download that is running ||| Devam eden indirmeyi durdurur
Activity ||| Etkinlik
Toggle activity panel (Ctrl+J) ||| Etkinlik panelini göster veya gizle (Ctrl+J)
Hide activity ||| Etkinliği gizle
Close activity ||| Etkinliği kapat
Local loaders and runners ||| Yerel yükleyiciler ve runner'lar
Local Loaders ||| Yerel yükleyiciler
Saves ||| Kayıtlar
Sources ||| Kaynaklar
A launcher update is available ||| Bir başlatıcı güncellemesi var
Based on Americas Launcher ||| Americas Launcher tabanlı
Add .bat, .cmd, or .exe files already on your PC. Only add files you trust; they run with your current permissions. ||| Bilgisayarınızda zaten olan .bat, .cmd veya .exe dosyalarını ekleyin. Yalnızca güvendiğiniz dosyaları ekleyin; mevcut izinlerinizle çalışırlar.
Add Loader ||| Yükleyici ekle
_Name ||| _Ad
_Loader file ||| _Yükleyici dosyası
_Working folder (optional) ||| _Çalışma klasörü (isteğe bağlı)
Leave blank to use the loader's folder. ||| Yükleyicinin klasörünü kullanmak için boş bırakın.
_Arguments (one per line) ||| _Bağımsız değişkenler (satır başına bir)
Enter each argument on its own line, without surrounding quotes. Spaces within a line stay together. Blank lines are ignored. Batch files accept plain values only: no quotes, %, !, ^, &, |, <, or >. ||| Her bağımsız değişkeni tırnak olmadan kendi satırına yazın. Bir satırdaki boşluklar bir arada kalır. Boş satırlar yok sayılır. Toplu iş dosyaları yalnızca düz değerleri kabul eder: tırnak, %, !, ^, &, |, < veya > olmaz.
Show console window (for console programs and scripts) ||| Konsol penceresini göster (konsol programları ve betikler için)
Save changes before launching. Removing a loader only removes this saved entry; its files stay on disk. ||| Başlatmadan önce değişiklikleri kaydedin. Bir yükleyiciyi kaldırmak yalnızca bu kaydı kaldırır; dosyaları diskte kalır.
No loaders yet. Choose Add Loader to get started. ||| Henüz yükleyici yok. Başlamak için Yükleyici ekle'yi seçin.
Save Loader ||| Yükleyiciyi kaydet
Save and launch ||| Kaydet ve başlat
Saves any changes to this loader, then starts it. ||| Bu yükleyicideki değişiklikleri kaydeder, sonra başlatır.
Stop Loader ||| Yükleyiciyi durdur
Remove Entry ||| Kaydı kaldır
Remove loader entry ||| Yükleyici kaydını kaldır
Edit settings or launch this saved loader. ||| Ayarları düzenleyin veya kayıtlı bu yükleyiciyi başlatın.
Discard the unsaved loader changes? ||| Kaydedilmemiş yükleyici değişiklikleri atılsın mı?
Choose Add Loader to create an entry. ||| Kayıt oluşturmak için Yükleyici ekle'yi seçin.
Browse to a loader, give it a name, then choose Save Loader. ||| Bir yükleyiciye göz atın, ad verin, sonra Yükleyiciyi kaydet'i seçin.
Choose a local loader ||| Yerel bir yükleyici seçin
Choose the loader's working folder ||| Yükleyicinin çalışma klasörünü seçin
Loader saved. Ready to launch. ||| Yükleyici kaydedildi. Başlatmaya hazır.
Could not save loader: {0} ||| Yükleyici kaydedilemedi: {0}
Entry removed. No files were deleted. ||| Kayıt kaldırıldı. Hiçbir dosya silinmedi.
Could not remove entry: {0} ||| Kayıt kaldırılamadı: {0}
Could not run loader: {0} ||| Yükleyici çalıştırılamadı: {0}
Stopping loader... ||| Yükleyici durduruluyor...
Could not stop loader: {0} ||| Yükleyici durdurulamadı: {0}
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GPU: N/A ||| GPU: yok
Series X ||| Series X
Console: Off ||| Konsol: Kapalı
This runner has no graphics card setting. ||| Bu runner'ın ekran kartı ayarı yok.
Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used. ||| Ekran kartınız (AMD, Nvidia veya Kapalı). Kapalıyken önerilen ayarlar kullanılmaz.
The console this runner reports: Series X, Series S (faster), or Off. ||| Bu runner'ın bildirdiği konsol: Series X, Series S (daha hızlı) veya Kapalı.
This runner has no console selection. ||| Bu runner'da konsol seçimi yok.
Install latest ||| En yenisini yükle
Other versions… ||| Diğer sürümler…
Other versions ||| Diğer sürümler
Install latest downloads the newest leila.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| En yenisini yükle en yeni leila.exe'yi indirir. Diğer sürümler daha eski bir sürümü seçmenizi sağlar. İkisi de nereye kaydedileceğini sorar.
Downloads the newest leila.exe into the folder you choose. ||| En yeni leila.exe'yi seçtiğiniz klasöre indirir.
Pick an earlier release of leila.exe. ||| leila.exe'nin daha eski bir sürümünü seçin.
No releases with a leila.exe were found. ||| leila.exe içeren sürüm bulunamadı.
Choose a release of leila.exe to download: ||| İndirilecek leila.exe sürümünü seçin:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| leila.exe için klasör seçin (Leila oyun klasörünü ilk açılışta ayarlar)
Install latest downloads the newest darner.exe. Other versions lets you pick an earlier release. Both ask where to save it. ||| En yenisini yükle en yeni darner.exe'yi indirir. Diğer sürümler daha eski bir sürümü seçmenizi sağlar. İkisi de nereye kaydedileceğini sorar.
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it; its output is in the Activity panel. ||| Eski adı Nvidia - VIctory: adı Darner oldu ama aynı şekilde çalışır. En iyisi Nvidia ile. Yükle, git.gtahub.st üzerindeki Darner sürümlerinden en yeni darner.exe'yi indirir; Framegen ile oyna onu başlatır; çıktısı Etkinlik panelindedir.
Show Darner's log ||| Darner günlüğünü göster
Opens the Activity panel on Darner's output (Ctrl+J). ||| Etkinlik panelini Darner çıktısında açar (Ctrl+J).
Could not load the releases from the release page: {0} ||| Sürümler sürüm sayfasından yüklenemedi: {0}
No releases with a darner.exe were found on the release page. ||| Sürüm sayfasında darner.exe içeren sürüm bulunamadı.
Delete darner.exe from {0}? ||| darner.exe {0} konumundan silinsin mi?
Your game files and Darner's settings stay. Install it again from the Install menu. ||| Oyun dosyalarınız ve Darner ayarları kalır. Yükle menüsünden yeniden yükleyin.
Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile). ||| Kaydedildi. Darner çalışıyor: kullanmak için yeniden başlatın (bu arada F1 menüsü bunların üzerine yazabilir).
Install latest downloads the newest stable FoxHound. Other versions lets you pick any release, experimental ones included. ||| En yenisini yükle en yeni kararlı FoxHound'u indirir. Diğer sürümler deneysel olanlar dahil herhangi bir sürümü seçmenizi sağlar.
Close FoxHound before installing another version. ||| Başka bir sürüm yüklemeden önce FoxHound'u kapatın.
Could not check for updates (offline?). ||| Güncellemeler denetlenemedi (çevrimdışı mı?).
Latest release: {0}. Click Install to download it. ||| Son sürüm: {0}. İndirmek için Yükle'ye tıklayın.
A new release is available ({0} -> {1}). Click Install to update. ||| Yeni bir sürüm var ({0} -> {1}). Güncellemek için Yükle'ye tıklayın.
Could not start Foxhound.exe: {0} ||| Foxhound.exe başlatılamadı: {0}
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| {0} içine kaydedildi. FoxHound bunları başlarken okur. Bu sayfanın göstermediği anahtarlar olduğu gibi kalır.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Henüz FoxHound ayarı yok. Foxhound.exe'yi bir kez çalıştırıp oyun klasörünü seçin; ardından bu ayarlar burada görünür.
Could not read FoxHound's settings: {0} ||| FoxHound ayarları okunamadı: {0}
Saved. FoxHound is running: restart it to use them. ||| Kaydedildi. FoxHound çalışıyor: kullanmak için yeniden başlatın.
Fullscreen (borderless) ||| Tam ekran (kenarlıksız)
Borderless window ||| Kenarlıksız pencere
Window with a title bar ||| Başlık çubuklu pencere
Detail on demand ||| İsteğe bağlı ayrıntı
All detail loaded ||| Tüm ayrıntılar yüklü
Above normal ||| Normalin üstü
Profile {n0} ||| Profil {n0}
Choose game folder ||| Oyun klasörünü seç
Pick the folder with the game; its exe is found for you. ||| Oyunun klasörünü seçin; exe dosyası sizin için bulunur.
The game folder and game exe are not chosen yet. ||| Oyun klasörü ve oyun exe'si henüz seçilmedi.
A clear path from setup to play ||| Kurulumdan oyuna net bir yol
Download a runner, review its source, then build and launch. Build and game output appear in the Activity panel. ||| Bir runner indirin, kaynağını inceleyin, sonra derleyip başlatın. Derleme ve oyun çıktısı Etkinlik panelinde görünür.
Add a local .bat, .cmd, or .exe loader ||| Yerel bir .bat, .cmd veya .exe yükleyici ekleyin
Welcome to SimpLoaderVI ||| SimpLoaderVI'ya hoş geldiniz
Set up Quick Play once, then check for updates and play your own copy of the game. Runners, loaders, saves and mods each have their own page. SimpLoaderVI is free and always will be. ||| Hızlı Oyun'u bir kez kurun, sonra güncellemeleri denetleyip kendi oyun kopyanızı oynayın. Runner'lar, yükleyiciler, kayıtlar ve modların her birinin kendi sayfası var. SimpLoaderVI ücretsizdir ve hep öyle kalacak.
Your own loaders ||| Kendi yükleyicileriniz
Add an existing .bat, .cmd, or .exe file. Save its arguments and working folder, then launch it whenever you need it. ||| Var olan bir .bat, .cmd veya .exe dosyası ekleyin. Bağımsız değişkenlerini ve çalışma klasörünü kaydedin, sonra istediğinizde başlatın.
Open Local Loaders ||| Yerel yükleyicileri aç
Set up once: pick a runner and its settings. After that it is just Check for updates, Build and Play. ||| Bir kez kurun: bir runner ve ayarlarını seçin. Sonrası yalnızca Güncellemeleri denetle, Derle ve Oyna.
Setup saved. Press Check for updates. ||| Kurulum kaydedildi. Güncellemeleri denetle'ye basın.
Top 10 of The race, from ||| The race ilk 10, kaynak:
Opens portwatch-vi.xyz in your browser to report a test. ||| Bir test bildirmek için portwatch-vi.xyz'yi tarayıcınızda açar.
Closest effort to playable ||| Oynanabilire en yakın çaba
Frame rate ||| Kare hızı
Graphical fidelity ||| Grafik doğruluğu
Memory use ||| Bellek kullanımı
View test report ||| Test raporunu görüntüle
Open this build's test report on portwatch-vi.xyz ||| Bu derlemenin test raporunu portwatch-vi.xyz'de aç
GitHub ↗ ||| GitHub ↗
Open this project's repository ||| Bu projenin deposunu aç
Where each runner and tool comes from. Click one to open its repository in your browser. ||| Her runner ve aracın nereden geldiği. Deposunu tarayıcıda açmak için birine tıklayın.
Darner saves folder ||| Darner kayıt klasörü
Victory-based runners saves folder ||| Victory tabanlı runner'ların kayıt klasörü
Darner mods folder ||| Darner mod klasörü
Victory-based runners mods folder ||| Victory tabanlı runner'ların mod klasörü
Auto Save ||| Auto Save
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners, or both. Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. ||| github.com/isaac-btw/AmericasLauncher saves klasöründen hazır kayıtlar. Seçili kaydı yükle, seçileni Darner'a, Victory tabanlı runner'lara veya ikisine koyar. Her yüklemeden önce mevcut kayıtlarınızın yedeği alınır (en yeni 5 yedek saklanır), böylece geri yüklemek için birini seçebilirsiniz.
Install selected save ||| Seçili kaydı yükle
Restore previous saves ||| Önceki kayıtları geri yükle
Loading saves... ||| Kayıtlar yükleniyor...
No saves in the list yet. ||| Listede henüz kayıt yok.
Could not load the saves list: {0} ||| Kayıt listesi yüklenemedi: {0}
Choose a save in the list first. ||| Önce listeden bir kayıt seçin.
VIctory Based Runners ||| VIctory tabanlı runner'lar
Install save ||| Kaydı yükle
Choose at least one runner. ||| En az bir runner seçin.
Install "{0}" into: ||| "{0}" şuraya yüklensin:
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Önce {0} uygulamasını bir kez başlatın ki kayıt klasörü (data\<TITLE_ID>\saves) oluşsun. Oraya hiçbir şey yüklenmedi.
Installing {0}... ||| {0} yükleniyor...
Downloading ||| İndiriliyor
Installed {0} into {1}. ||| {0}, {1} içine yüklendi.
Previous saves restored: {0}. ||| Önceki kayıtlar geri yüklendi: {0}.
Restoring the previous saves failed: {0} ||| Önceki kayıtlar geri yüklenemedi: {0}
Choose title ||| Oyun kimliği seç
More than one title folder was found. Choose which one the launcher uses. ||| Birden fazla oyun kimliği klasörü bulundu. Launcher'ın hangisini kullanacağını seçin.
Choose a backup of your saves to bring back. ||| Geri getirmek için kayıtlarınızın bir yedeğini seçin.
last changed ||| değiştirilme
Several title folders were found for {0}. Choose the one whose saves you want to use: ||| {0} için birden fazla oyun kimliği klasörü bulundu. Kayıtlarını kullanmak istediğinizi seçin:
Use this title ||| Bu kimliği kullan
{n0} title folders were found. Using {1}. Press Choose title to use another. ||| {n0} oyun kimliği klasörü bulundu. Kullanılan: {1}. Başkasını kullanmak için Oyun kimliği seç'e basın.
Your current saves are backed up first, so you can restore them later. ||| Önce mevcut kayıtlarınızın yedeği alınır, böylece daha sonra geri yükleyebilirsiniz.
Some old backups could not be removed: ||| Bazı eski yedekler silinemedi:
Backed up your saves, then installed {0} into {1}. ||| Kayıtlarınız yedeklendi, ardından {0} {1} içine yüklendi.
Looking for backups... ||| Yedekler aranıyor...
There is no backup to bring back yet. A backup is made each time you press Install. ||| Henüz geri getirilecek bir yedek yok. Yükle'ye her bastığınızda bir yedek alınır.
original backup ||| ilk yedek
{n0} files ||| {n0} dosya
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. ||| Geri getirilecek yedeği seçin. Önce mevcut kayıtlarınızın yedeği alınır, böylece bunu geri alabilirsiniz.
Restore ||| Geri yükle
Replace the current {0} saves with the backup from {1}? ||| Mevcut {0} kayıtları {1} tarihli yedekle değiştirilsin mi?
Appearance, game folder, runner settings and launch options, storage and cleanup. ||| Görünüm, oyun klasörü, runner ayarları ve başlatma seçenekleri, depolama ve temizlik.
Appearance and tray ||| Görünüm ve tepsi
Theme mode ||| Tema modu
Accent palette ||| Vurgu paleti
Custom accent ||| Özel vurgu
Interface font ||| Arayüz yazı tipi
Heading font ||| Başlık yazı tipi
Choose Custom in Accent palette to use your hex color. Font choices use installed Windows fonts with a Segoe UI fallback. ||| Hex renginizi kullanmak için Vurgu paletinde Özel'i seçin. Yazı tipleri Windows'ta yüklü olanlardan gelir, yedek olarak Segoe UI kullanılır.
Minimize to the system tray ||| Sistem tepsisine küçült
Close to the system tray (use Exit to quit) ||| Sistem tepsisine kapat (çıkmak için Çıkış'ı kullanın)
Save appearance and tray settings ||| Görünüm ve tepsi ayarlarını kaydet
Update automatically ||| Otomatik güncelle
What each runner's project recommends (pick your GPU on the Runners page) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| Her runner'ın projesinin önerdikleri (GPU'nuzu Runner'lar sayfasında seçin) ve kendi ek bağımsız değişkenleriniz ve değişkenleriniz. Sizinkiler önerilenlerin önüne geçer.
Use the recommended settings ||| Önerilen ayarları kullan
Installed runners, the pipeline / shader cache and custom folders. Cool Start removes runners and caches; saves, mods and settings stay. ||| Yüklü runner'lar, pipeline / shader önbelleği ve özel klasörler. Cool Start runner'ları ve önbellekleri kaldırır; kayıtlar, modlar ve ayarlar kalır.
Deletes the downloaded runners, the shader caches and SimpLoaderVI's own files. Your saves, mods and settings are kept. You see the exact folders before anything is deleted. ||| İndirilen runner'ları, shader önbelleklerini ve SimpLoaderVI'nın kendi dosyalarını siler. Kayıtlarınız, modlarınız ve ayarlarınız korunur. Bir şey silinmeden önce tam klasörleri görürsünüz.
Pipeline / shared cache for Darner ||| Darner için pipeline / paylaşılan önbellek
Review before build ||| Derlemeden önce incele
Enter a color in #RRGGBB format. ||| #RRGGBB biçiminde bir renk girin.
Appearance and tray settings saved. ||| Görünüm ve tepsi ayarları kaydedildi.
Could not save settings: {0} ||| Ayarlar kaydedilemedi: {0}
Not saved. {0} ||| Kaydedilmedi. {0}
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Temizlendi. Bir GitHub URL'si ayarlanana kadar bu Custom Runner'ın düğmeleri devre dışı.
That folder cannot be used: {0} ||| Bu klasör kullanılamaz: {0}
Choose a folder ||| Bir klasör seçin
Changing the runners folder ||| Runner klasörünü değiştirme
Changing the cache folder ||| Önbellek klasörünü değiştirme
The cache will be kept in its own folder inside the one you chose: ||| Önbellek, seçtiğiniz klasörün içindeki kendi klasöründe tutulacak:
Clearing the cache only ever removes that folder. ||| Önbelleği temizlemek yalnızca o klasörü kaldırır.
Cache folder ||| Önbellek klasörü
There is nothing to reset: no runner, cache or SimpLoaderVI folders were found. ||| Sıfırlanacak bir şey yok: runner, önbellek veya SimpLoaderVI klasörü bulunamadı.
Cool Start permanently deletes these folders: ||| Cool Start bu klasörleri kalıcı olarak siler:
Your game saves and mods are kept. Your settings and local loaders are saved again afterwards. ||| Oyun kayıtlarınız ve modlarınız korunur. Ayarlarınız ve yerel yükleyicileriniz ardından yeniden kaydedilir.
Start fresh? ||| Sıfırdan başlansın mı?
Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept. ||| Cool Start tamamlandı. Runner'lar, önbellekler ve SimpLoaderVI'nın yerel dosyaları sıfırlandı. Kayıtlar ve modlar korundu.
Cool Start finished, but these folders were left alone because they are not safe to delete: ||| Cool Start bitti, ancak bu klasörler silinmesi güvenli olmadığı için olduğu gibi bırakıldı:
No runners are installed yet. Install one on the Runners page first. ||| Henüz yüklü runner yok. Önce Runner'lar sayfasından birini yükleyin.
SimpLoaderVI will not delete {0}: {1} ||| SimpLoaderVI {0} öğesini silmeyecek: {1}
Not deleted ||| Silinmedi
Permanently delete {0}? ||| {0} kalıcı olarak silinsin mi?
Failed to delete Darner cache: {0} ||| Darner önbelleği silinemedi: {0}
This runner's URL cannot be opened. ||| Bu runner'ın URL'si açılamıyor.
The download was cancelled. ||| İndirme iptal edildi.
Busy ||| Meşgul
{0} is not available while another download, install or save operation is running. Wait for it to finish. ||| {0}, başka bir indirme, yükleme veya kayıt işlemi sürerken kullanılamaz. Bitmesini bekleyin.
{0} is not available while a game, loader, install, download or save operation is running. Stop or finish it first. ||| {0}, bir oyun, yükleyici, yükleme, indirme veya kayıt işlemi sürerken kullanılamaz. Önce durdurun ya da bitmesini bekleyin.
Installing a save ||| Kayıt yükleme
Restoring previous saves ||| Önceki kayıtları geri yükleme
Installing FoxHound ||| FoxHound yükleme
Starting Darner ||| Darner'ı başlatma
Updating the source ||| Kaynağı güncelleme
Installing or building ||| Yükleme veya derleme
Starting the game ||| Oyunu başlatma
A download, install or save operation is still running. Wait for it to finish, then exit. ||| Bir indirme, yükleme veya kayıt işlemi hâlâ sürüyor. Bitmesini bekleyin, sonra çıkın.
A game or loader is still running. Exit the launcher anyway? ||| Bir oyun veya yükleyici hâlâ çalışıyor. Yine de başlatıcıdan çıkılsın mı?
Show / Hide ||| Göster / Gizle
No URL is set. ||| URL ayarlanmadı.
The URL cannot start with '-'. ||| URL '-' ile başlayamaz.
The URL contains spaces, quotes or other characters a repository address does not have. ||| URL, bir depo adresinde olmayan boşluk, tırnak veya başka karakterler içeriyor.
Use an https:// address, for example https://github.com/owner/repository. ||| Bir https:// adresi kullanın, örneğin https://github.com/owner/repository.
Remove the user name or password from the URL. ||| URL'den kullanıcı adını veya parolayı kaldırın.
Remove the ?query or #part from the URL. ||| URL'den ?sorgu veya #parça kısmını kaldırın.
The URL needs a web host name, such as github.com. ||| URL'de github.com gibi bir web ana bilgisayar adı olmalı.
The URL needs the owner and the repository, for example https://github.com/owner/repository. ||| URL'de sahip ve depo olmalı, örneğin https://github.com/owner/repository.
Background ||| Arka plan
A picture behind the pages. It is dimmed so text stays readable. ||| Sayfaların arkasında bir resim. Metin okunaklı kalsın diye soluklaştırılır.
# ---- ported from AmericasLauncher 2.2.4
Check manually added exe ||| Elle eklenen exe'yi denetle
Pick a darner.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Kendi yerleştirdiğiniz bir darner.exe seçin. Sürümü SHA-256 ile bulunur; bulunamazsa bilinmiyor olarak gösterilir.
Delete everything about darner ||| darner ile ilgili her şeyi sil
Deletes darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and Darner saves). ||| darner.exe'yi ve Darner klasörünü (ayarlar, önbellek, NVIDIA dosyaları, modlar ve Darner kayıtları) siler.
NVIDIA REFLEX ||| NVIDIA REFLEX
Lowers input lag on NVIDIA cards. Boost also keeps the card's clocks up. ||| NVIDIA kartlarda giriş gecikmesini azaltır. Boost ayrıca kartın saat hızlarını yüksek tutar.
On + Boost ||| Açık + Boost
SERIES X INPUT (sets the DLSS mode) ||| SERIES X GİRİŞİ (DLSS modunu belirler)
Off (no DLSS) ||| Kapalı (DLSS yok)
SERIES X OUTPUT ||| SERIES X ÇIKIŞI
SERIES S INPUT (sets the DLSS mode) ||| SERIES S GİRİŞİ (DLSS modunu belirler)
Off (no DLSS): 1280x720 ||| Kapalı (DLSS yok): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (Series S'te desteklenmez)
Quality: 1280x720 ||| Kalite: 1280x720
Balanced: 1113x626 ||| Dengeli: 1113x626
Performance: 960x540 ||| Performans: 960x540
Ultra Performance: 640x360 ||| Ultra Performans: 640x360
SERIES S OUTPUT ||| SERIES S ÇIKIŞI
1920x1080 (the game's) ||| 1920x1080 (oyunun kendi değeri)
2560x1440 (experimental) ||| 2560x1440 (deneysel)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (deneysel, 8 GB kartlarda bellek yetmeyebilir)
Needs DLSS on, or FSR 4 as the frame generation type. ||| DLSS'in açık olması ya da kare üretme türü olarak FSR 4 gerekir.
UPSCALE ||| ÖLÇEKLEME
Input: ||| Giriş:
Output: ||| Çıkış:
Without DLSS the game draws at 1080p and shows 1440p. ||| DLSS olmadan oyun 1080p'de çizer ve 1440p gösterir.
Without DLSS the game draws at the output size. ||| DLSS olmadan oyun çıkış boyutunda çizer.
DLAA draws at the output size. ||| DLAA çıkış boyutunda çizer.
DLSS draws the input size and upscales it to the output. ||| DLSS giriş boyutunda çizer ve çıkış boyutuna ölçekler.
With DLSS on, the 1080p option gives the same sizes as 1440p. ||| DLSS açıkken 1080p seçeneği 1440p ile aynı boyutları verir.
Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on. ||| DLSS veya FSR 4 olmadan Series S 720p'de çizer (oyunun kendi ölçekleyicisi) ve 1080p gösterir. 1440p ve 4K çıkışları DLSS gerektirir.
DLSS draws this size and upscales it to 1080p. ||| DLSS bu boyutta çizer ve 1080p'ye ölçekler.
At 4K the Series S draws at 720p and shows 4K. ||| 4K'da Series S 720p'de çizer ve 4K gösterir.
At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p. ||| 1440p'de Series S 720p'de çizer (Ultra Performans: 480p) ve 1440p gösterir.
Downloads: each button runs the Darner command (darner get-dlss, or darner get-fsr). Its output and any questions appear in the Darner log, where the input box answers them. ||| İndirmeler: her düğme Darner komutunu çalıştırır (darner get-dlss veya darner get-fsr). Çıktısı ve soruları Darner günlüğünde görünür; giriş kutusundan yanıtlanır.
Get NVIDIA DLSS files ||| NVIDIA DLSS dosyalarını al
Get AMD FSR files ||| AMD FSR dosyalarını al
Open darner-settings.txt ||| darner-settings.txt'yi aç
Auto Mod Installer ||| Otomatik Mod Yükleyici
ViceX-Darner, for Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| ViceX-Darner, yalnızca Darner için. Yükle ve Güncelle, vicex.dll'yi ve vicex klasörünü Darner'ın mod klasörüne koyar; diğer modlara dokunulmaz.
Open project page ||| Proje sayfasını aç
Not installed for any runner. ||| Hiçbir runner için yüklü değil.
Installed for Darner: ||| Darner için yüklü:
Warning: mods are the responsibility of their authors. Check the project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check them for safety, and their releases publish no checksum to verify. ||| Uyarı: modların sorumluluğu yazarlarına aittir. Bir modu yüklemeden veya güncellemeden önce proje sayfasını kendiniz inceleyin ve ona güvendiğinizden emin olun. SimpLoaderVI modların güvenliğini denetlemez ve sürümleri doğrulanacak bir sağlama toplamı yayımlamaz.
Clear all mods ||| Tüm modları temizle
Deletes everything inside Darner's mods folder. The folder itself stays. ||| Darner'ın mod klasörünün içindeki her şeyi siler. Klasörün kendisi kalır.
Deletes everything inside the Victory-based runners' mods folder. The folder itself stays. ||| Victory tabanlı runner'ların mod klasörünün içindeki her şeyi siler. Klasörün kendisi kalır.
The mods folder is already empty. ||| Mod klasörü zaten boş.
Some files could not be deleted: ||| Bazı dosyalar silinemedi:
Install darner.exe first (Install last or Install old). ||| Önce darner.exe'yi yükleyin (Son sürümü yükle veya Eski sürümü yükle).
Wait until darner has finished. ||| darner'ın bitmesini bekleyin.
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| darner-settings.txt henüz yok. Darner'ı bir kez başlatın: oyun dosyayı oluşturur.
Could not open the file: ||| Dosya açılamadı:
Choose the darner.exe you added yourself ||| Kendi eklediğiniz darner.exe'yi seçin
The file must be darner.exe. ||| Dosya darner.exe olmalıdır.
Checking darner.exe against all releases... ||| darner.exe tüm sürümlerle karşılaştırılıyor...
Could not check the release page: ||| Sürüm sayfası denetlenemedi:
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe ayarlandı. Not: bu klasörde game_scarlett_master.exe bulunamadı; darner oyunun klasöründe olmalıdır.
Stop the game before deleting darner. ||| darner'ı silmeden önce oyunu durdurun.
There is nothing to delete yet. Install the runner first. ||| Henüz silinecek bir şey yok. Önce runner'ı yükleyin.
Could not delete everything about darner: ||| darner ile ilgili her şey silinemedi:
Working... ||| Çalışıyor...
Update available: ||| Güncelleme var:
Latest version: ||| Son sürüm:
Could not read the ViceX-Darner release page: ||| ViceX-Darner sürüm sayfası okunamadı:
Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched. ||| ViceX-Darner (vicex.dll ve vicex klasörü) Darner'ın mod klasöründen silinsin mi? Diğer modlara dokunulmaz.
Could not delete ViceX-Darner: ||| ViceX-Darner silinemedi:
Downloading ViceX-Darner... ||| ViceX-Darner indiriliyor...
Could not install ViceX-Darner: ||| ViceX-Darner yüklenemedi:
FPS and stats position ||| FPS ve istatistik konumu
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| FPS satırının ve istatistik panelinin hangi köşede duracağı. Oyunun kendi göstergelerini, örneğin canı (sol üst) ya da parayı ve cephaneyi (sağ üst) kapatmayan birini seçin.
Top left ||| Sol üst
Top right ||| Sağ üst
Bottom left ||| Sol alt
Bottom right ||| Sağ alt
Stats panel transparency ||| İstatistik paneli saydamlığı
How see-through the stats panel is. ||| İstatistik panelinin ne kadar saydam olduğu.
HDR (turn on Windows HDR first) ||| HDR (önce Windows HDR'yi açın)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Açık: Oyun ekranınızın parlaklığına göre HDR işler. Kapalı: Önceki gibi SDR.
Map key speed ||| Haritada tuş hızı
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Tuşların haritada ve menülerde çubuğu ne kadar ittiği; böylece WASD seçimi daha yavaş hareket ettirir. 1, oyundaki gibi tam hızdır. Yürürkenki tuşlar değişmez.
0.5 (default) ||| 0.5 (varsayılan)
1 (full) ||| 1 (tam)
Skip intro videos ||| Giriş videolarını atla
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Açık: Başlangıçtaki logoları ve giriş videolarını atlar. Oyun sırasındaki videolar yine oynar.
Sharpen amount ||| Keskinleştirme miktarı
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| DLSS'in ürettiği görüntüyü arayüz çizilmeden önce keskinleştirir. Yüksek değer daha keskindir. Yalnızca DLSS açıkken.
Sharpener ||| Keskinleştirici
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS kenarları izler. CAS ince dokuları da keskinleştirir. CAS yalnızca 8 bit renkli görüntüde çalışır; aksi halde NIS.
Texture LOD bias ||| Doku LOD sapması
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Oyunun oluşturduğu örnekleyicilere eklenen doku ayrıntı düzeyi sapması. OFF oyunun kendi değeridir.
Card reads game memory ||| Kart oyun belleğini okur
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Açık: Kart, oyun belleğinin bölümlerini kopyalarından değil bulundukları yerden okur. Daha az PC belleği. Daha yavaş olabilir veya her kartla çalışmayabilir. Kapalı: Önceki gibi kopyalar.
Off (copies) ||| Kapalı (kopyalar)
Part ||| Kısmi
Part and buffers ||| Kısmi ve arabellekler
version unknown ||| sürüm bilinmiyor
Upscaling and frame generation ||| Ölçekleme ve kare oluşturma
Console and resolution ||| Konsol ve çözünürlük
Display and controls ||| Ekran ve kontroller
TEXTURE QUALITY ||| DOKU KALİTESİ
Lower uses less video memory. Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Düşük olan daha az video belleği kullanır. Yeniden başlatma gerekir. Yükleme ekranları ve menü görselleri her ayarda tam çözünürlükte kalır.
2. Settings ||| 2. Ayarlar
Advanced ||| Gelişmiş
Recommended runners for now ||| Şimdilik önerilen runner'lar
Files ||| Dosyalar
Runs next to the game. Install downloads victory.exe into the folder with the game's exe; Launch ReVIctory starts it with that game. Its output is in the Activity panel's ReVIctory tab. ||| Oyunun yanında çalışır. Yükle, victory.exe'yi oyunun exe dosyasının klasörüne indirir; ReVIctory'yi Başlat onu bu oyunla başlatır. Çıktısı Etkinlik panelinin ReVIctory sekmesindedir.
1. Get ReVIctory ||| 1. ReVIctory'yi edinin
Install latest downloads the newest victory.exe. Other versions lets you pick any release. ||| En sonuncuyu yükle en yeni victory.exe'yi indirir. Diğer sürümler istediğiniz sürümü seçmenizi sağlar.
Downloads the newest victory.exe into the game exe's folder. ||| En yeni victory.exe'yi oyunun exe klasörüne indirir.
Pick any ReVIctory release. ||| İstediğiniz ReVIctory sürümünü seçin.
Show log ||| Günlüğü göster
Launch ReVIctory ||| ReVIctory'yi başlat
Starts victory.exe with the game exe chosen at install. ||| victory.exe'yi kurulumda seçilen oyun exe'siyle başlatır.
For Darner only. Install and Update put vicex.dll and the vicex folder into Darner's mods folder; other mods are not touched. ||| Yalnızca Darner için. Yükle ve Güncelle, vicex.dll'yi ve vicex klasörünü Darner'ın mod klasörüne koyar; diğer modlara dokunulmaz.
For Darner and the Victory-based runners. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Darner ve Victory tabanlı runner'lar için. Yükle ve Güncelle, worldsmith.dll'yi seçtiğiniz mod klasörlerine koyar; diğer modlara dokunulmaz.
Asks which runners to install it for. Run it again to add another runner or update. ||| Hangi runner'lar için kurulacağını sorar. Başka bir runner eklemek veya güncellemek için tekrar çalıştırın.
Warning: this applies to every mod here, and to mods you add yourself. Mods are the responsibility of their authors. Check each project page yourself and make sure you trust a mod before you install or update it. SimpLoaderVI does not check mods for safety. ||| Uyarı: bu, buradaki her mod ve kendi eklediğiniz modlar için geçerlidir. Modlar yazarlarının sorumluluğundadır. Her projenin sayfasını kendiniz kontrol edin ve yüklemeden veya güncellemeden önce moda güvendiğinizden emin olun. SimpLoaderVI modların güvenliğini kontrol etmez.
Add mods... ||| Mod ekle...
Copies the mod files you choose (.dll and the like) into Darner's mods folder. ||| Seçtiğiniz mod dosyalarını (.dll ve benzerleri) Darner'ın mod klasörüne kopyalar.
Add folder... ||| Klasör ekle...
Copies a mod's folder into Darner's mods folder. ||| Bir modun klasörünü Darner'ın mod klasörüne kopyalar.
Or drop mod files and folders onto this card. They are copied; the originals stay where they are. ||| Ya da mod dosyalarını ve klasörlerini bu karta bırakın. Kopyalanırlar; orijinaller yerinde kalır.
Copies the mod files you choose (.dll and the like) into the Victory-based runners' mods folder. ||| Seçtiğiniz mod dosyalarını (.dll ve benzerleri) Victory tabanlı runner'ların mod klasörüne kopyalar.
Copies a mod's folder into the Victory-based runners' mods folder. ||| Bir modun klasörünü Victory tabanlı runner'ların mod klasörüne kopyalar.
this mods folder cannot be used: ||| bu mod klasörü kullanılamaz:
invalid path. ||| geçersiz yol.
not found. ||| bulunamadı.
links and shortcuts to folders are not copied. ||| klasör bağlantıları ve kısayolları kopyalanmaz.
it is already in the mods folder (or contains it). ||| zaten mod klasöründe (ya da onu içeriyor).
it is larger than 4 GB. ||| 4 GB'tan büyük.
the folder has more than 20,000 files. ||| klasörde 20.000'den fazla dosya var.
the folder is larger than 4 GB. ||| klasör 4 GB'tan büyük.
Choose mod files to add ||| Eklenecek mod dosyalarını seçin
All files ||| Tüm dosyalar
Choose mod folders to add ||| Eklenecek mod klasörlerini seçin
Mods cannot be added to this folder: ||| Bu klasöre mod eklenemez:
These are already in the mods folder: ||| Bunlar zaten mod klasöründe:
Replace them? No keeps the old ones and adds the rest. ||| Değiştirilsin mi? Hayır eskileri korur ve gerisini ekler.
Added to {0}: ||| {0} için eklendi:
Kept as they were: ||| Olduğu gibi bırakıldı:
Not added: ||| Eklenmedi:
Running... ||| Çalışıyor...
Installed: ||| Yüklü:
release ||| sürüm
Could not load the ReVIctory releases: ||| ReVIctory sürümleri yüklenemedi:
No releases with a victory.exe were found. ||| victory.exe içeren sürüm bulunamadı.
Choose a ReVIctory release to download: ||| İndirilecek ReVIctory sürümünü seçin:
victory.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| victory.exe, oyun dosyalarınızın ve oyunun exe dosyasının bulunduğu klasöre (game_scarlett_master.exe'yi içeren klasör) indirilmelidir.
Next, choose the game's exe. ||| Ardından oyunun exe dosyasını seçin.
Choose the game exe (game_scarlett_master.exe) ||| Oyunun exe dosyasını seçin (game_scarlett_master.exe)
Downloading victory.exe... ||| victory.exe indiriliyor...
The newest release has no victory.exe. ||| En yeni sürümde victory.exe yok.
Latest release: ||| En son sürüm:
Click Install to download it. ||| İndirmek için Yükle'ye tıklayın.
Click Install to update. ||| Güncellemek için Yükle'ye tıklayın.
The game exe chosen at install was not found. Click Install and choose it again. ||| Kurulumda seçilen oyun exe'si bulunamadı. Yükle'ye tıklayıp yeniden seçin.
victory.exe exited with code {0}. ||| victory.exe {0} koduyla kapandı.
Stopped. ||| Durduruldu.
Installed for: ||| Şunlar için yüklü:
the newest release has no worldsmith.dll. ||| en yeni sürümde worldsmith.dll yok.
Could not read the World Smith Trainer VI release page: ||| World Smith Trainer VI sürüm sayfası okunamadı:
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| worldsmith.dll şuradan silinsin mi: {0}? Diğer modlara dokunulmaz.
Could not delete everything: ||| Her şey silinemedi:
Victory-based runners ||| Victory tabanlı runner'lar
Install worldsmith.dll into: ||| worldsmith.dll'yi şuraya yükle:
Downloading worldsmith.dll... ||| worldsmith.dll indiriliyor...
Could not install World Smith Trainer VI: ||| World Smith Trainer VI yüklenemedi:
Appearance ||| Görünüm
Save appearance ||| Görünümü kaydet
Appearance saved. ||| Görünüm kaydedildi.
Startup, window and tray ||| Başlangıç, pencere ve tepsi
Startup ||| Başlangıç
Start SimpLoaderVI with Windows ||| SimpLoaderVI'yi Windows ile başlat
Starts when you sign in to Windows (this Windows account only). ||| Windows'ta oturum açtığınızda başlar (yalnızca bu Windows hesabı).
Start minimized to the tray ||| Tepsiye küçültülmüş başlat
When Windows starts SimpLoaderVI, it opens only as the tray icon. Click the icon to open it. ||| Windows SimpLoaderVI'yi başlattığında yalnızca tepsi simgesi olarak açılır. Açmak için simgeye tıklayın.
Windows starts a SimpLoaderVI from another folder. Turn the switch off and on to use this copy. ||| Windows başka bir klasördeki SimpLoaderVI'yi başlatıyor. Bu kopyayı kullanmak için anahtarı kapatıp açın.
Window and tray ||| Pencere ve tepsi
Minimize to the tray ||| Tepsiye küçült
Minimizing hides the window; click the tray icon to open it again. ||| Küçültmek pencereyi gizler; yeniden açmak için tepsi simgesine tıklayın.
Close to the tray (use Exit to quit) ||| Tepsiye kapat (çıkmak için Çıkış'ı kullanın)
The window's close button hides it. Right-click the tray icon and choose Exit to quit. ||| Pencerenin kapatma düğmesi onu gizler. Çıkmak için tepsi simgesine sağ tıklayıp Çıkış'ı seçin.
Show SimpLoaderVI on the taskbar ||| SimpLoaderVI'yi görev çubuğunda göster
When off, only the tray icon shows, and minimizing always goes to the tray. ||| Kapalıyken yalnızca tepsi simgesi görünür ve küçültme her zaman tepsiye gider.
Ask before exiting ||| Çıkmadan önce sor
SimpLoaderVI always asks when a game, loader or download is still running. ||| SimpLoaderVI, bir oyun, loader veya indirme hâlâ sürüyorsa her zaman sorar.
Remember window size and position ||| Pencere boyutunu ve konumunu hatırla
Opens where you left it, on a screen that is still connected. ||| Bıraktığınız yerde, hâlâ bağlı bir ekranda açılır.
Show tray notifications ||| Tepsi bildirimlerini göster
A reminder the first time the window hides to the tray, and a note when an update is found while it is hidden. ||| Pencere ilk kez tepsiye gizlendiğinde bir hatırlatma ve gizliyken güncelleme bulunduğunda bir not.
Only one SimpLoaderVI runs at a time: opening it again brings the running one to the front. One click on the tray icon opens or hides it. ||| Aynı anda yalnızca bir SimpLoaderVI çalışır: yeniden açmak çalışanı öne getirir. Tepsi simgesine tek tıklama onu açar veya gizler.
Exit SimpLoaderVI? ||| SimpLoaderVI'den çıkılsın mı?
SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit. ||| SimpLoaderVI hâlâ tepside çalışıyor. Açmak için simgesine tıklayın ya da Çıkış için sağ tıklayın.
Could not change starting with Windows: ||| Windows ile başlatma değiştirilemedi:
Saved. ||| Kaydedildi.
SimpLoaderVI starts with Windows, in the tray. ||| SimpLoaderVI Windows ile tepside başlar.
SimpLoaderVI starts with Windows. ||| SimpLoaderVI Windows ile başlar.
SimpLoaderVI does not start with Windows. ||| SimpLoaderVI Windows ile başlamaz.
SimpLoaderVI {0} is available. Open Settings to update. ||| SimpLoaderVI {0} kullanılabilir. Güncellemek için Ayarlar'ı açın.
Runs next to the game. Install downloads victory.exe into the Game Folder from Settings. ReVIctory Launcher starts it on its own; Launch With Arguments starts it with the Game Exe. Its output is in the Activity panel's ReVIctory tab. ||| Oyunun yanında çalışır. Yükle, victory.exe'yi Ayarlar'daki oyun klasörüne indirir. ReVIctory Launcher onu tek başına başlatır; Launch With Arguments oyunun exe'siyle başlatır. Çıktısı Etkinlik panelinin ReVIctory sekmesindedir.
Pick a victory.exe you put in place yourself. Its release is found by its SHA-256; otherwise the version is shown as unknown. ||| Kendiniz yerleştirdiğiniz bir victory.exe seçin. Sürümü SHA-256 ile bulunur; bulunamazsa sürüm bilinmiyor olarak gösterilir.
Delete victory.exe in folder ||| Klasördeki victory.exe'yi sil
Deletes the victory.exe in the game folder. ||| Oyun klasöründeki victory.exe'yi siler.
Delete everything about ReVIctory ||| ReVIctory ile ilgili her şeyi sil
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache and saves). ||| victory.exe'yi ve %LOCALAPPDATA% içindeki revictory klasörünü (ayarlar, önbellek ve kayıtlar) siler.
Starts victory.exe run <Game Exe> --execute, with the Game Exe from Settings. ||| victory.exe run <Game Exe> --execute komutunu Ayarlar'daki oyun exe'siyle başlatır.
Starts victory.exe on its own, with no arguments. ||| victory.exe'yi argümansız, tek başına başlatır.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Önce Ayarlar'da oyun klasörünü ayarlayın. victory.exe oraya indirilir.
Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe). ||| Launch With Arguments için oyunun exe'si gerekir. Ayarlar'da ayarlayın (game_scarlett_master.exe).
Wait until victory.exe has finished. ||| victory.exe bitene kadar bekleyin.
Choose the victory.exe you added yourself ||| Kendiniz eklediğiniz victory.exe'yi seçin
The file must be victory.exe. ||| Dosya victory.exe olmalıdır.
Checking victory.exe against all releases... ||| victory.exe tüm sürümlerle karşılaştırılıyor...
Stop the game before deleting victory.exe. ||| victory.exe'yi silmeden önce oyunu durdurun.
There is no victory.exe to delete yet. Install it first. ||| Henüz silinecek bir victory.exe yok. Önce yükleyin.
Delete victory.exe from {0}? ||| victory.exe {0} konumundan silinsin mi?
Your game files stay. Install it again from the Install menu. ||| Oyun dosyalarınız kalır. Yükle menüsünden yeniden yükleyin.
Could not delete victory.exe: ||| victory.exe silinemedi:
Stop the game before deleting ReVIctory. ||| ReVIctory'yi silmeden önce oyunu durdurun.
There is nothing to delete yet. Install it first. ||| Henüz silinecek bir şey yok. Önce yükleyin.
ReVIctory's folder {0} cannot be deleted from here: {1} ||| ReVIctory klasörü {0} buradan silinemez: {1}
This permanently deletes victory.exe and the whole folder {0}, including its settings, cache and saves. It cannot be undone. Continue? ||| Bu, victory.exe'yi ve ayarları, önbelleği ve kayıtlarıyla birlikte {0} klasörünün tamamını kalıcı olarak siler. Geri alınamaz. Devam edilsin mi?
Could not delete everything about ReVIctory: ||| ReVIctory ile ilgili her şey silinemedi:
The settings of ReVIctory's own launcher window, saved to launcher.txt and overlay.txt in %LOCALAPPDATA%\revictory (only these are changed; the rest of each file stays as it is). ReVIctory Launcher uses them at its next start; Launch With Arguments does not. ||| ReVIctory'nin kendi penceresinin ayarları, %LOCALAPPDATA%\revictory içindeki launcher.txt ve overlay.txt dosyalarına kaydedilir (yalnızca bunlar değişir; dosyaların geri kalanı olduğu gibi kalır). ReVIctory Launcher bunları bir sonraki başlatmada kullanır; Launch With Arguments kullanmaz.
To change these settings, install ReVIctory and start it once with ReVIctory Launcher. Its settings file is created then. ||| Bu ayarları değiştirmek için ReVIctory'yi yükleyin ve ReVIctory Launcher ile bir kez başlatın. Ayar dosyası o zaman oluşturulur.
Open launcher.txt ||| launcher.txt'yi aç
The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first. ||| Bu runner'ın yüklediği kayıt: kendi kayıtlarınız veya Auto Save ile yüklenen bir kayıt. Kaydı yükle onu kayıt klasörüne koyar; kendi kayıtlarınız saklanır ve mevcut olanlar önce yedeklenir.
Load save ||| Kaydı yükle
ReVIctory saves folder ||| ReVIctory kayıt klasörü
Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use. ||| Otomatik bulunur: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves veya ReVIctory'nin başladığı kayıt profili için save-profiles\<NAME>. Birden fazla başlık varsa hangisinin kullanılacağını seçebilirsiniz.
The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten. ||| ReVIctory'nin başladığı kayıt profili: Default (kendi kayıtlarınız), ReVIctory'de oluşturulan bir profil veya Auto Save ile yüklenen bir kayıt (profil olur). Hiçbir şeyin üzerine yazılmaz.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so each saves card can load one again as its default save. ||| github.com/isaac-btw/AmericasLauncher saves klasöründen hazır kayıtlar. Seçili kaydı yükle, seçileni Darner'a, Victory tabanlı runner'lara veya ReVIctory'ye (kendi kayıt profili olarak) koyar. Mevcut kayıtlarınız her yüklemeden önce yedeklenir (en yeni 5'i saklanır), böylece geri yüklemek için birini seçebilirsiniz. Yüklenen kayıtlar saklanır, böylece her kayıt kartı birini yeniden varsayılan kayıt olarak yükleyebilir.
For Darner, the Victory-based runners and ReVIctory. Install and Update put worldsmith.dll into the mods folders you choose; other mods are not touched. ||| Darner, Victory tabanlı runner'lar ve ReVIctory için. Yükle ve Güncelle, worldsmith.dll'yi seçtiğiniz mod klasörlerine koyar; diğer modlara dokunulmaz.
ReVIctory mods folder ||| ReVIctory mod klasörü
%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\revictory\mods. Yoksa başlatıcı oluşturur. Klasör burada değiştirilemez.
Copies the mod files you choose (.dll and the like) into ReVIctory's mods folder. ||| Seçtiğiniz mod dosyalarını (.dll vb.) ReVIctory'nin mod klasörüne kopyalar.
Copies a mod's folder into ReVIctory's mods folder. ||| Bir modun klasörünü ReVIctory'nin mod klasörüne kopyalar.
Deletes everything inside ReVIctory's mods folder. The folder itself stays. ||| ReVIctory'nin mod klasöründeki her şeyi siler. Klasörün kendisi kalır.
Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are. ||| ReVIctory'de kendi kayıt profili olur ve bir sonraki başlatmada kullanılır. ReVIctory'nin kendi kayıtları olduğu gibi kalır.
ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is. ||| ReVIctory'de zaten {0} adlı bir kayıt profili var. Bu kayıtla değiştirilsin mi? Önce yedeklenir. Hayır, olduğu gibi kullanır.
Settings saved to ||| Ayarlar şuraya kaydedildi:
launcher.txt does not exist yet. Start ReVIctory once with ReVIctory Launcher: it creates the file. ||| launcher.txt henüz yok. ReVIctory'yi ReVIctory Launcher ile bir kez başlatın: dosyayı oluşturur.
installed save ||| yüklü kayıt
Start {0} once first, so its saves folder is created. ||| Önce {0} uygulamasını bir kez başlatın ki kayıt klasörü oluşsun.
Loading the save failed: ||| Kayıt yüklenemedi:
No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup. ||| Kendi kayıtlarınızın kopyası saklanmadı, geri getirilecek bir şey yok. Önceki kayıtları geri yükle tüm yedekleri listeler.
Bring your own saves back into {0}? ||| Kendi kayıtlarınız {0} içine geri getirilsin mi?
The saves there now are backed up first, so you can restore them later. ||| Oradaki mevcut kayıtlar önce yedeklenir, böylece daha sonra geri yükleyebilirsiniz.
This save is no longer kept. Install it again from the Auto Save list. ||| Bu kayıt artık saklanmıyor. Auto Save listesinden yeniden yükleyin.
Load "{0}" into {1}? ||| "{0}" {1} içine yüklensin mi?
Your own saves are kept, so you can bring them back here. The saves there now are backed up first. ||| Kendi kayıtlarınız saklanır, buradan geri getirebilirsiniz. Oradaki mevcut kayıtlar önce yedeklenir.
ReVIctory starts with the {0} save profile next time. If its window is open, close it first. ||| ReVIctory bir dahaki sefere {0} kayıt profiliyle başlar. Penceresi açıksa önce kapatın.
No save folder yet. Run ReVIctory once; the folder is created automatically. ||| Henüz kayıt klasörü yok. ReVIctory'yi bir kez çalıştırın; klasör otomatik oluşturulur.
{0} already loads this save. ||| {0} zaten bu kaydı yüklüyor.
Default (your own saves) ||| Default (kendi kayıtlarınız)
Your own saves ||| Kendi kayıtlarınız
{0} now loads {1}. ||| {0} artık {1} kaydını yüklüyor.
{0} loads your own saves again. ||| {0} yeniden kendi kayıtlarınızı yüklüyor.
Saved. ReVIctory is running: close it, then start it again with ReVIctory Launcher. ||| Kaydedildi. ReVIctory çalışıyor: kapatın, sonra ReVIctory Launcher ile yeniden başlatın.
Saved. ReVIctory Launcher uses them at its next start. ||| Kaydedildi. ReVIctory Launcher bunları bir sonraki başlatmada kullanır.
Default save ||| Varsayılan kayıt
Loading a save ||| Kayıt yükleme
Output resolution ||| Çıkış çözünürlüğü
The size of the picture the game makes. Native uses your main monitor's size. ||| Oyunun ürettiği görüntünün boyutu. Yerel, ana monitörünüzün boyutunu kullanır.
Frame cap ||| Kare sınırı
The highest frame rate the game runs at. ||| Oyunun çalıştığı en yüksek kare hızı.
Series S mode ||| Series S modu
Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less. ||| Oyunu Xbox Series S gibi çalıştırır: en fazla 1920×1080 ve daha hafif ayarlar. 8 GB veya daha az belleğe sahip kartlar için.
Ultrawide (Hor+) ||| Ultra geniş (Hor+)
Shows more at the sides on a wide screen instead of stretching the picture. ||| Geniş ekranda görüntüyü germek yerine yanlarda daha fazlasını gösterir.
Runs the game in a window without borders that fills the screen. ||| Oyunu ekranı dolduran kenarlıksız bir pencerede çalıştırır.
Builds the ray tracing the game uses. Slower and needs more card memory. ||| Oyunun kullandığı ışın izlemeyi oluşturur. Daha yavaştır ve daha fazla kart belleği gerektirir.
PC quality ||| PC kalitesi
Lighter shadows, fog, water and detail than the console's, for a higher frame rate. ||| Daha yüksek kare hızı için konsoldakinden daha hafif gölgeler, sis, su ve ayrıntı.
Upscaler ||| Ölçekleyici
AMD FSR upscaling. Off keeps the game's own upscaler. ||| AMD FSR ölçekleme. Kapalı, oyunun kendi ölçekleyicisini korur.
FSR version ||| FSR sürümü
FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards. ||| FSR 4, onu sunan kartlarda daha iyi görünür. FSR 3.1 daha fazla kartta çalışır.
FSR frame generation ||| FSR kare oluşturma
Adds generated frames between the game's own for a smoother picture. ||| Daha akıcı bir görüntü için oyunun karelerinin arasına üretilmiş kareler ekler.
Use FSR 3.1 frame generation ||| FSR 3.1 kare oluşturmayı kullan
Frame generation by FSR 3.1 even where FSR 4's is offered. ||| FSR 4'ünki sunulsa bile FSR 3.1 ile kare oluşturma.
NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only. ||| FSR yerine NVIDIA DLSS ölçekleme. Yalnızca NVIDIA kartlar.
DLSS frame generation ||| DLSS kare oluşturma
NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only. ||| NVIDIA DLSS kare oluşturma. Kapalı, AMD FSR kare oluşturmayı kullanır. Yalnızca NVIDIA kartlar.
NVIDIA compatibility mode ||| NVIDIA uyumluluk modu
Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card. ||| NVIDIA kartların ihtiyaç duyduğu ayarlar. ReVIctory bir NVIDIA kart bulduğunda bunu kendisi açar.
Worker threads ||| Çalışan iş parçacıkları
How many CPU threads the game's work is spread over. Auto fits your CPU. ||| Oyunun işinin kaç CPU iş parçacığına dağıtılacağı. Otomatik, CPU'nuza uyar.
In-place memory ||| Yerinde bellek
Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards. ||| Oyun belleğini kopyalamak yerine yerinde tutar. Pencereler + arabellekler daha hızlıdır ama bazı kartlarda çökebilir.
GPU (exact name) ||| GPU (tam adı)
Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick. ||| Birden fazla kartı olan bir PC'de oyunu hangi ekran kartının çalıştıracağı. Boş bırakılırsa Windows seçer.
Fast path ||| Hızlı yol
ReVIctory's faster ways of sending work to the card. ||| ReVIctory'nin karta iş göndermenin daha hızlı yolları.
Faster streaming ||| Daha hızlı akış
Loads the world's textures sooner. ||| Dünyanın dokularını daha erken yükler.
Soft pages ||| Esnek sayfalar
Lets the game's memory grow as it needs it. ||| Oyunun belleğinin ihtiyaç duydukça büyümesine izin verir.
GPU optimizations ||| GPU iyileştirmeleri
Faster shaders and fewer waits on the card. ||| Daha hızlı gölgelendiriciler ve kartta daha az bekleme.
Other ||| Diğer
Button prompts ||| Düğme ipuçları
Which buttons the game shows in its hints. ||| Oyunun ipuçlarında hangi düğmeleri gösterdiği.
Extra settings ||| Ek ayarlar
NAME=value settings with ; between them. They go over all the others. For testing. ||| ; ile ayrılmış AD=değer ayarları. Diğer tüm ayarların üzerine geçer. Test içindir.
Skip intro movie ||| Giriş videosunu atla
Skips the game's startup movie. Cutscenes still play. ||| Oyunun başlangıç videosunu atlar. Ara sahneler yine oynatılır.
Prepare before each start ||| Her başlatmadan önce hazırla
Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters. ||| Her başlatmadan önce gölgelendiricileri çevirir ve oyunun hatlarını ısıtır. Başlangıç daha yavaş, takılmalar daha az.
Write a log ||| Günlük yaz
Writes the play log in the logs folder. ||| Oyun günlüğünü logs klasörüne yazar.
3840×2160 (4K, default) ||| 3840×2160 (4K, varsayılan)
Native (monitor) ||| Yerel (monitör)
Uncapped ||| Sınırsız
Game's own upscaler ||| Oyunun kendi ölçekleyicisi
Quality (1440p to 4K) ||| Kalite (1440p'den 4K'ya)
Balanced (1270p to 4K) ||| Dengeli (1270p'den 4K'ya)
Performance (1080p to 4K) ||| Performans (1080p'den 4K'ya)
Ultra Performance (720p to 4K) ||| Ultra performans (720p'den 4K'ya)
Native (100% native AA) ||| Yerel (%100 yerel AA)
Windows + buffers ||| Pencereler + arabellekler
Xbox (default) ||| Xbox (varsayılan)
Off (FSR) ||| Kapalı (FSR)
Series S mode outputs 1920×1080 at most. ||| Series S modu en fazla 1920×1080 verir.
1920×1080 (Series S, default) ||| 1920×1080 (Series S, varsayılan)
{0} (1920×1080 on Series S) ||| {0} (Series S'te 1920×1080)
Native ||| Yerel
Autosave ||| Otomatik kayıt
Backed up your saves, then loaded the save edited in Save Garage into {0}. ||| Kayıtlarınız yedeklendi, ardından Save Garage'da düzenlenen kayıt {0} içine yüklendi.
Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save. ||| Düzenlenecek kaydı seçin. Save Garage'ın PC kayıtları desteği deneyseldir: düzenlenen kaydı yüklerken SimpLoaderVI'ın aldığı yedeği saklayın.
Could not install Save Garage: ||| Save Garage kurulamadı:
Could not open the saves in Save Garage: ||| Kayıtlar Save Garage'da açılamadı:
Could not remove Save Garage: ||| Save Garage kaldırılamadı:
Could not start Save Garage: ||| Save Garage başlatılamadı:
Downloading Save Garage... ||| Save Garage indiriliyor...
Downloads the newest Save Garage for Windows and checks its signature and checksum before it is unpacked. ||| Windows için en yeni Save Garage'ı indirir ve açmadan önce imzasını ve sağlama toplamını denetler.
Edit in Save Garage ||| Save Garage'da düzenle
Experimental. Hands these saves to Save Garage, lets you choose one, and opens it in the editor in your browser. Your saves are not changed. ||| Deneysel. Bu kayıtları Save Garage'a verir, birini seçmenizi sağlar ve onu tarayıcınızdaki düzenleyicide açar. Kayıtlarınız değişmez.
Experimental. Takes the save you edited and saved in Save Garage back into this runner. Your current saves are backed up first. ||| Deneysel. Save Garage'da düzenleyip kaydettiğiniz kaydı bu çalıştırıcıya geri getirir. Önce mevcut kayıtlarınız yedeklenir.
GitHub's checksum of the package differs from the signed one. ||| paketin GitHub sağlama toplamı imzalı olandan farklı.
Handing the saves to Save Garage... ||| Kayıtlar Save Garage'a veriliyor...
Installed: version {0}. ||| Kurulu: sürüm {0}.
It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is. ||| Yeni bir ReVIctory kayıt profili olur ({0}) ve bir sonraki başlatmada kullanılır. Geldiği profil olduğu gibi kalır.
Load edited save ||| Düzenlenen kaydı yükle
Load the save edited in Save Garage ({0}) into {1}? ||| Save Garage'da düzenlenen kayıt ({0}) {1} içine yüklensin mi?
Loading the edited save failed: ||| Düzenlenen kayıt yüklenemedi:
No save handed over from here is open in Save Garage now. Press Edit in Save Garage again. ||| Şu anda Save Garage'da buradan verilen bir kayıt açık değil. Save Garage'da düzenle'ye yeniden basın.
Not installed. ||| Kurulu değil.
Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet. ||| Yalnızca Save Garage'da kaydettiğiniz düzenlemeler dahil edilir. Deneysel: Save Garage henüz PC kayıtlarıyla denenmedi.
Open Save Garage ||| Save Garage'ı aç
Open in Save Garage ||| Save Garage'da aç
Open in it: {0} ({1}). ||| Açık olan: {0} ({1}).
Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here. ||| Önce {0} kartında Save Garage'da düzenle'ye basın, kaydı orada düzenleyip Save Garage'da Kaydet'e basın. Sonra buraya dönün.
Project page ||| Proje sayfası
Remove Save Garage from SimpLoaderVI? Only its program folder goes: ||| Save Garage SimpLoaderVI'dan kaldırılsın mı? Yalnızca program klasörü silinir:
Its own saves, downloads and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Kendi kayıtları, indirmeleri ve yedekleri %LOCALAPPDATA%\SaveGarage içinde kalır.
Removes Save Garage's program folder. Its own saves and backups in %LOCALAPPDATA%\SaveGarage are kept. ||| Save Garage'ın program klasörünü kaldırır. Kendi kayıtları ve yedekleri %LOCALAPPDATA%\SaveGarage içinde kalır.
Running. ||| Çalışıyor.
Save Garage (experimental) ||| Save Garage (deneysel)
Save Garage by NotHGM edits GTA VI story saves: money, ammo, guns, the garage, the 100% checklist and more. It is a separate program: Install downloads its official Windows package (about 30 MB) and checks it against the release's signed checksums first. Use Edit in Save Garage on a saves card above to open that runner's saves in it. Its support for PC saves is experimental and not tested yet, so keep your backups. ||| NotHGM'in Save Garage'ı GTA VI hikâye kayıtlarını düzenler: para, cephane, silahlar, garaj, %100 listesi ve fazlası. Ayrı bir programdır: Kur, resmî Windows paketini (yaklaşık 30 MB) indirir ve önce sürümün imzalı sağlama toplamlarıyla denetler. Bir çalıştırıcının kayıtlarını onda açmak için yukarıdaki kayıt kartındaki Save Garage'da düzenle'yi kullanın. PC kayıtları desteği deneyseldir ve henüz denenmedi, bu yüzden yedeklerinizi saklayın.
Save Garage did not make the edited save. ||| Save Garage düzenlenen kaydı oluşturmadı.
Save Garage did not start. ||| Save Garage başlamadı.
Save Garage found no story save it can open in these saves. ||| Save Garage bu kayıtlarda açabileceği bir hikâye kaydı bulamadı.
Save Garage is not installed yet. Press Install on the Save Garage card first. ||| Save Garage henüz kurulu değil. Önce Save Garage kartında Kur'a basın.
Save Garage is running. Stop it to update? Edits you have not saved there are lost. ||| Save Garage çalışıyor. Güncellemek için durdurulsun mu? Orada kaydetmediğiniz düzenlemeler kaybolur.
Save Garage is up to date ({0}). ||| Save Garage güncel ({0}).
Save Garage's folder is a link, so it is not started. ||| Save Garage klasörü bir bağlantı olduğundan başlatılmadı.
Starting Save Garage... ||| Save Garage başlatılıyor...
Starts Save Garage on this computer only and opens it in your browser. ||| Save Garage'ı yalnızca bu bilgisayarda başlatır ve tarayıcınızda açar.
Stops the Save Garage this app started. It also stops when SimpLoaderVI closes. ||| Bu uygulamanın başlattığı Save Garage'ı durdurur. SimpLoaderVI kapanınca da durur.
The edited save is too large. ||| Düzenlenen kayıt çok büyük.
The saves there now are backed up first, so you can restore them with Restore previous saves. ||| Oradaki kayıtlar önce yedeklenir, böylece Önceki kayıtları geri yükle ile geri alabilirsiniz.
The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway? ||| {0} kayıtları Save Garage'da açıldıktan sonra değişti; muhtemelen oyun kayıt aldı. Düzenlenen kaydı yüklemek bu yeni kayıtları da değiştirir (önce yedeklenirler). Yine de yüklensin mi?
{0} has no saves yet. Play until the game saves once, then try again. ||| {0} için henüz kayıt yok. Oyun bir kez kayıt alana kadar oynayın, sonra yeniden deneyin.
Uninstall ||| Kaldır
untitled ||| adsız
the newest release has no plain version number. ||| en yeni sürümün düz bir sürüm numarası yok.
the newest release has no signed Windows package. ||| en yeni sürümün imzalı bir Windows paketi yok.
the signed list does not name the Windows package. ||| imzalı liste Windows paketini içermiyor.
Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost. ||| Save Garage'da başka bir kayıt açık. Kapatılıp bu açılsın mı? Orada kaydedilmemiş düzenlemeler kaybolur.
Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again. ||| Save Garage'ın bu kayıtları açmak için anahtar dosyasına ihtiyacı var. Şimdi açılan Save Garage sayfasında Download the key file'ı (veya Load the file myself'i) seçin, sonra Save Garage'da düzenle'ye yeniden basın.
■  Stop Game ||| ■  Oyunu durdur
Open Release ||| Sürümü aç
Loader exited with code {0}. Programs it started separately may still be running. ||| Loader {0} koduyla kapandı. Ayrıca başlattığı programlar hâlâ çalışıyor olabilir.
SimpLoaderVI v{0}. New versions are shared as release downloads. ||| SimpLoaderVI v{0}. Yeni sürümler sürüm indirmeleri olarak paylaşılır.
{0} could not be loaded from this build, so headings use the interface font. ||| {0} bu sürümden yüklenemedi, bu yüzden başlıklar arayüz yazı tipini kullanıyor.
FSR 4 (experimental) ||| FSR 4 (deneysel)
Save Garage could not finish: ||| Save Garage işlemi bitiremedi:
Arguments cannot contain & | < > ^ or line breaks. ||| Argümanlar & | < > ^ veya satır sonu içeremez.
A quote (") is not closed. ||| Bir tırnak işareti (") kapatılmamış.
Too long (the limit is 4,096 characters). ||| Çok uzun (sınır 4.096 karakter).
Standalone program. Opens its repository on git.gtahub.st. ||| Bağımsız program. git.gtahub.st üzerindeki deposunu açar.
Open site ↗ ||| Siteyi aç ↗
Screen effects ||| Ekran efektleri
Vignette ||| Vinyet
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| Görüntünün kendi vinyeti. Kapalı onu kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Aim and speed vignette ||| Nişan ve hız vinyeti
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| Nişan alırken veya hızlı giderken çıkan koyu vinyet. Kapalı onu kaldırır; pozlama ölçümü o anlarda olduğu gibi kalır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Dark screen edges ||| Koyu ekran kenarları
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| Üstte, altta ve yanlardaki kararma. Kapalı onu kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Screen overlay ||| Ekran kaplaması
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| Görüntünün üzerindeki tam ekran doku. Kapalı onu kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Lens flare ||| Mercek parlaması
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Mercek parlaması. Kapalı onu kaldırır. 1.0.2.1 çalıştırılabilir dosyasını yamalar; diğer sürümlere dokunmaz. Açık oyunun kendisidir. Yeniden başlatma gerekir.
Depth of field ||| Alan derinliği
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| Odaktan daha yakın veya uzak olanın bulanıklığı. Kapalı onu kaldırır. Açık oyunun kendisidir. Yeniden başlatma gerekir.
ASPECT RATIO (Series X 1440p picture) ||| EN BOY ORANI (Series X 1440p görüntü)
Change folder ||| Klasörü değiştir
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| darner.exe'nin bulunduğu klasörü seçin (oyunun exe dosyasının olduğu klasör). Hiçbir şey indirilmez.
No darner.exe is in that folder yet. Click Install to download it there. ||| O klasörde henüz darner.exe yok. Oraya indirmek için Yükle'ye tıklayın.
A file did not unpack completely: ||| Bir dosya tamamen açılamadı:
Installing {0} ||| {0} kuruluyor
Updating {0} ||| {0} güncelleniyor
kept ||| saklanıyor
That backup is kept: it is never removed automatically. ||| Bu yedek saklanıyor: asla otomatik olarak silinmez.
That backup is no longer kept: it is removed when it gets old, like the others. ||| Bu yedek artık saklanmıyor: diğerleri gibi eskidiğinde silinir.
The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart? ||| SimpLoaderVI v{0} sürümünden v{1} sürümüne güncelleme tamamlanmadı, bu yüzden dosyaların bir kısmı her iki sürümden. v{0} şimdi geri yüklenip yeniden başlatılsın mı?
The zip has a suspicious compression ratio: ||| Zip dosyasının sıkıştırma oranı şüpheli:
The zip has no vicex.dll. ||| Zip dosyasında vicex.dll yok.
The zip has too many entries. ||| Zip dosyasında çok fazla öğe var.
The zip holds a link: ||| Zip dosyası bir bağlantı içeriyor:
The zip is too large once unpacked. ||| Zip dosyası açıldığında çok büyük.
Unsafe path in the zip: ||| Zip dosyasında güvenli olmayan yol:
Restore failed: ||| Geri yükleme başarısız oldu:
{0} finished. ||| {0} tamamlandı.
{0} did not finish. Open SimpLoaderVI to see why. ||| {0} tamamlanmadı. Nedenini görmek için SimpLoaderVI'yı açın.
Copy support info ||| Destek bilgisini kopyala
Copies versions and what is installed for a bug report. No names, folders or saves are included. ||| Hata bildirimi için sürümleri ve kurulu olanları kopyalar. Ad, klasör veya kayıt içermez.
Support info copied. Paste it into your bug report. ||| Destek bilgisi kopyalandı. Hata bildiriminize yapıştırın.
The clipboard is busy. Try again. ||| Pano meşgul. Yeniden deneyin.
Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically. ||| Geri getirilecek yedeği seçin. Önce mevcut kayıtlarınız yedeklenir, böylece bunu geri alabilirsiniz. Sakla veya saklamayı bırak, bir yedeği asla otomatik olarak silinmeyecek şekilde işaretler.
Keep or stop keeping ||| Sakla veya saklamayı bırak
The original backup is always kept. ||| Orijinal yedek her zaman saklanır.
{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page. ||| {1} sürümündeki {0}, daha önce indirilen dosyayla aynı değil, bu yüzden kurulmadı. Sürüm değiştirilmiş olabilir: sürümler sayfasını kontrol edin.
Saves folder ||| Kayıt klasörü
Copy saves ||| Kayıtları kopyala
COPY SAVES TO ANOTHER RUNNER ||| KAYITLARI BAŞKA BİR RUNNER'A KOPYALA
Whose saves this card shows: Darner, the Victory-based runners (they share one saves folder) or ReVIctory. ||| Bu kartın gösterdiği kayıtlar: Darner, Victory tabanlı runner'lar (tek bir kayıt klasörünü paylaşırlar) veya ReVIctory.
Whose mods this card shows: Darner, the Victory-based runners (they share one mods folder) or ReVIctory. ||| Bu kartın gösterdiği modlar: Darner, Victory tabanlı runner'lar (tek bir mod klasörünü paylaşırlar) veya ReVIctory.
The runner that gets a copy of these saves, so your progress carries over. ||| Bu kayıtların bir kopyasını alacak runner; böylece ilerlemeniz ona taşınır.
Copies the saves shown above into the chosen runner. Its own saves are backed up first, so you can restore them. These saves are not changed. ||| Yukarıdaki kayıtları seçilen runner'a kopyalar. Önce onun kendi kayıtları yedeklenir, böylece geri yükleyebilirsiniz. Bu kayıtlar değişmez.
Copies the mod files you choose (.dll and the like) into this runner's mods folder. ||| Seçtiğiniz mod dosyalarını (.dll ve benzerleri) bu runner'ın mod klasörüne kopyalar.
Copies a mod's folder into this runner's mods folder. ||| Bir modun klasörünü bu runner'ın mod klasörüne kopyalar.
Deletes every mod of this runner, the ones turned off too. The mods folder itself stays. ||| Bu runner'ın tüm modlarını, kapalı olanlar dahil siler. Mod klasörünün kendisi kalır.
Untick a mod to turn it off: it moves to the mods.disabled folder beside the mods folder, so the runner does not load it. Tick it to turn it back on. Or drop mod files and folders onto this card to add them; the originals stay where they are. ||| Bir modu kapatmak için işaretini kaldırın: mod klasörünün yanındaki mods.disabled klasörüne taşınır, böylece runner onu yüklemez. Yeniden açmak için işaretleyin. Ayrıca eklemek için mod dosyalarını ve klasörlerini bu karta bırakabilirsiniz; orijinaller yerinde kalır.
{0} has no saves to copy yet. ||| {0} henüz kopyalanacak kayda sahip değil.
the {0} save profile of ReVIctory ||| ReVIctory'nin {0} kayıt profili
Copy the saves of {0} into {1}? ||| {0} kayıtları {1} içine kopyalansın mı?
Copied the saves of {0} into {1}. The saves that were there are backed up. ||| {0} kayıtları {1} içine kopyalandı. Oradaki kayıtlar yedeklendi.
Copying the saves failed: ||| Kayıtlar kopyalanamadı:
There is already a mod called {0} in {1}. Remove one of them first. ||| {1} içinde zaten {0} adlı bir mod var. Önce birini kaldırın.
On: the runner loads it. Untick to turn it off. ||| Açık: runner onu yükler. Kapatmak için işaretini kaldırın.
Off: kept in mods.disabled. Tick to turn it on. ||| Kapalı: mods.disabled içinde saklanır. Açmak için işaretleyin.
Mods: {0} on, {1} off. ||| Modlar: {0} açık, {1} kapalı.
The first {0} are listed. ||| İlk {0} tanesi listelenir.
The mod could not be moved: ||| Mod taşınamadı:
Permanently delete every mod of {0}, the ones turned off too? It cannot be undone. ||| {0} için tüm modlar, kapalı olanlar dahil, kalıcı olarak silinsin mi? Bu geri alınamaz.
Ready-made saves from the saves folder of github.com/isaac-btw/AmericasLauncher. Install selected save puts the chosen one into Darner, the Victory-based runners or ReVIctory (as a save profile of its own). Your current saves are backed up before every install (the newest 5 are kept), so you can choose one to restore. Installed saves are kept, so the Saves card can load one again as a runner's default save. ||| github.com/isaac-btw/AmericasLauncher saves klasöründen hazır kayıtlar. Seçili kaydı yükle, seçileni Darner'a, Victory tabanlı runner'lara veya ReVIctory'ye (kendi kayıt profili olarak) koyar. Mevcut kayıtlarınız her yüklemeden önce yedeklenir (en yeni 5'i saklanır), böylece geri yüklemek için birini seçebilirsiniz. Yüklenen kayıtlar saklanır, böylece kayıt kartı birini yeniden bir runner'ın varsayılan kaydı olarak yükleyebilir.
Move your settings ||| Ayarlarınızı taşıyın
Export saves your settings, launch options and loaders in one file, for a new PC or to share your setup. Saves, mods and downloads are not in it. Import takes them over; folders that do not exist on this PC are left as they are. ||| Dışa aktar; ayarlarınızı, başlatma seçeneklerinizi ve yükleyicilerinizi yeni bir bilgisayar için ya da kurulumunuzu paylaşmak için tek bir dosyaya kaydeder. Kayıtlar, modlar ve indirmeler dahil değildir. İçe aktar bunları alır; bu bilgisayarda olmayan klasörler olduğu gibi kalır.
Export settings... ||| Ayarları dışa aktar...
Import settings... ||| Ayarları içe aktar...
Export settings ||| Ayarları dışa aktar
Import settings ||| Ayarları içe aktar
Saves your settings, launch options and loaders to a .zip file. It holds the folders you chose, which can include your Windows user name: check it before you share it. ||| Ayarlarınızı, başlatma seçeneklerinizi ve yükleyicilerinizi bir .zip dosyasına kaydeder. Seçtiğiniz klasörleri içerir ve bunlar Windows kullanıcı adınızı içerebilir: paylaşmadan önce kontrol edin.
Takes over the settings, launch options and loaders from an exported file, then restarts SimpLoaderVI. ||| Dışa aktarılmış bir dosyadaki ayarları, başlatma seçeneklerini ve yükleyicileri alır, ardından SimpLoaderVI'yı yeniden başlatır.
SimpLoaderVI settings ||| SimpLoaderVI ayarları
Settings exported to {0}. ||| Ayarlar {0} dosyasına aktarıldı.
The settings could not be exported: ||| Ayarlar dışa aktarılamadı:
The settings could not be imported: ||| Ayarlar içe aktarılamadı:
Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them. ||| Bu dosyadaki ayarlar, başlatma seçenekleri ve yükleyiciler alınsın mı? SimpLoaderVI bunları kullanmak için yeniden başlar.
Loaders in the file: {0}. ||| Dosyadaki yükleyiciler: {0}.
{0} of them point to a program that is not on this PC; fix them on the Loaders page. ||| Bunlardan {0} tanesi bu bilgisayarda olmayan bir programı gösteriyor; Yükleyiciler sayfasında düzeltin.
These folders are not on this PC, so the ones set here stay: ||| Bu klasörler bu bilgisayarda yok, bu yüzden buradakiler kalır:
Settings imported. Close and start SimpLoaderVI again to use them all. ||| Ayarlar içe aktarıldı. Hepsini kullanmak için SimpLoaderVI'yı kapatıp yeniden başlatın.
Launch from the tray menu ||| Tepsi menüsünden başlat
Adds Launch and the runner's name to the tray icon's right-click menu, so you can start it without opening the window. ||| Tepsi simgesinin sağ tık menüsüne Başlat ve runner'ın adını ekler; böylece pencereyi açmadan başlatabilirsiniz.
The tray menu launches nothing. ||| Tepsi menüsü hiçbir şey başlatmaz.
Right-click the tray icon and choose Launch {0}. ||| Tepsi simgesine sağ tıklayıp {0} başlat'ı seçin.
Launch {0} ||| {0} başlat
{0} is not installed yet: install it here, then the tray menu can launch it. ||| {0} henüz kurulu değil: burada kurun, ardından tepsi menüsü onu başlatabilir.
Other runners ||| Diğer runner'lar
Other runners: Custom Runners and the runners built from source ||| Diğer runner'lar: özel runner'lar ve kaynaktan derlenen runner'lar
YOUR GAME ||| OYUNUN
Restore previous build ||| Önceki derlemeyi geri yükle
Show more ||| Daha fazla göster
Show less ||| Daha az göster
Shows the notes of the last five versions ||| Son beş sürümün notlarını gösterir
Shows only the newest version's notes ||| Yalnızca en yeni sürümün notlarını gösterir
Full release history on GitHub ||| GitHub'da tüm sürüm geçmişi
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Launch Game starts it; its output is in the Activity panel's Darner tab. ||| Eski adıyla Nvidia - VIctory: adı Darner oldu ama aynı şekilde çalışır. En iyisi Nvidia ile. Yükle, git.gtahub.st üzerindeki Darner sürümlerinden en yeni darner.exe'yi indirir; Oyunu Başlat onu başlatır; çıktısı Etkinlik panelinin Darner sekmesindedir.
Opens the Activity panel on ReVIctory's output (Ctrl+J). ||| Etkinlik panelini ReVIctory çıktısında açar (Ctrl+J).
Use ||| Kullan
Puts this preset's arguments and variables in the boxes below ||| Bu ön ayarın argümanlarını ve değişkenlerini aşağıdaki kutulara koyar
Save as preset… ||| Ön ayar olarak kaydet…
Saves the selected runner's arguments and variables under a name ||| Seçili çalıştırıcının argümanlarını ve değişkenlerini bir adla kaydeder
Deletes this preset ||| Bu ön ayarı siler
Clean build files ||| Derleme dosyalarını temizle
Deletes the files left over from building. The runner keeps working; its next build takes longer. ||| Derlemeden kalan dosyaları siler. Runner çalışmaya devam eder; bir sonraki derlemesi daha uzun sürer.
Delete previous build ||| Önceki derlemeyi sil
Deletes the build kept for Restore previous build. ||| Önceki derlemeyi geri yükle için saklanan derlemeyi siler.
Back up saves before updates ||| Güncellemelerden önce kayıtları yedekle
Before a runner is updated, its saves are copied to a backup and the copy is checked. If the backup fails, the update stops. ||| Bir runner güncellenmeden önce kayıtları bir yedeğe kopyalanır ve kopya kontrol edilir. Yedekleme başarısız olursa güncelleme durur.
Drag to resize ||| Yeniden boyutlandırmak için sürükleyin
Report a problem ||| Sorun bildir
Opens a GitHub issue with this log. Personal details are hidden and you see everything before it is sent. ||| Bu günlükle GitHub'da bir sorun kaydı açar. Kişisel bilgiler gizlenir ve gönderilmeden önce her şeyi görürsünüz.
Open in its own window ||| Kendi penceresinde aç
Dock ||| Yerleştir
Put the Activity panel back in the main window ||| Etkinlik panelini ana pencereye geri koyar
Using the preset {0}. ||| {0} ön ayarı kullanılıyor.
Save as preset ||| Ön ayar olarak kaydet
Preset name ||| Ön ayar adı
A preset name can be at most {0} characters. ||| Bir ön ayar adı en fazla {0} karakter olabilir.
Replace the preset {0}? ||| {0} ön ayarı değiştirilsin mi?
A runner can have at most {0} presets. Delete one first. ||| Bir runner en fazla {0} ön ayara sahip olabilir. Önce birini silin.
Saved the preset {0}. ||| {0} ön ayarı kaydedildi.
Delete the preset {0}? ||| {0} ön ayarı silinsin mi?
Deleted the preset {0}. ||| {0} ön ayarı silindi.
Before the first install ||| İlk kurulumdan önce
{0} is made by other people, not by SimpLoaderVI. It is downloaded from: ||| {0}, SimpLoaderVI tarafından değil, başka kişiler tarafından yapılır. Şuradan indirilir:
Nobody here checks its code. Install it only if you trust where it comes from. ||| Buradaki kimse kodunu kontrol etmez. Yalnızca kaynağına güveniyorsanız yükleyin.
Install {0}? ||| {0} yüklensin mi?
[ok] Save backup: there are no saves to back up yet. ||| [ok] Kayıt yedeği: henüz yedeklenecek kayıt yok.
[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page. ||| [ok] Kayıtlar güncellemeden önce yedeklendi ve kontrol edildi ({0} başlık). Kayıtlar sayfasından geri yükleyebilirsiniz.
The saves could not be backed up, so the update was stopped: ||| Kayıtlar yedeklenemedi, bu yüzden güncelleme durduruldu:
The saves could not be backed up, so {0} was not updated. ||| Kayıtlar yedeklenemedi, bu yüzden {0} güncellenmedi.
[!!] If this keeps happening, use Report a problem at the top of the Activity panel. You see everything before anything is sent. ||| [!!] Bu sürerse Etkinlik panelinin üstündeki Sorun bildir'i kullanın. Bir şey gönderilmeden önce her şeyi görürsünüz.
Open GitHub issue ||| GitHub sorun kaydı aç
Copy ||| Kopyala
The browser could not be opened. Use Copy and paste the text into a new issue. ||| Tarayıcı açılamadı. Kopyala'yı kullanıp metni yeni bir sorun kaydına yapıştırın.
Copied ||| Kopyalandı
This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Nothing is sent until you press Submit on GitHub, and you can change the text there first. ||| Bu, aşağıdaki metinle GitHub'da yeni bir sorun kaydı açar. Klasörler, kullanıcı ve bilgisayar adları, MAC adresleri ve Steam kimlikleri gizlenir. GitHub'da Submit'e basana kadar hiçbir şey gönderilmez ve metni önce orada değiştirebilirsiniz.
Build files ||| Derleme dosyaları
No previous build ||| Önceki derleme yok
Previous build ||| Önceki derleme
Delete {0}'s build files? ||| {0} derleme dosyaları silinsin mi?
The runner keeps working. Its next update or build takes longer, because they are made again. ||| Runner çalışmaya devam eder. Dosyalar yeniden oluşturulduğu için bir sonraki güncelleme veya derleme daha uzun sürer.
Could not delete {0}'s build files: {1} ||| {0} derleme dosyaları silinemedi: {1}
Could not delete {0}'s previous build: {1} ||| {0} önceki derlemesi silinemedi: {1}
{0}'s previous build ||| {0} önceki derlemesi
Goes back to the build before the last update. The current build is kept, so this can be undone the same way. ||| Son güncellemeden önceki derlemeye döner. Geçerli derleme saklanır, böylece aynı şekilde geri alınabilir.
Go back to {0}'s previous build? ||| {0} önceki derlemesine dönülsün mü?
The current build is kept in its place, so this can be undone the same way. ||| Geçerli derleme onun yerine saklanır, böylece aynı şekilde geri alınabilir.
Could not restore {0}'s previous build: {1} ||| {0} önceki derlemesi geri yüklenemedi: {1}
{0}: the previous build is back in use. ||| {0}: önceki derleme yeniden kullanılıyor.
PRESETS ||| ÖN AYARLAR
""";
}
