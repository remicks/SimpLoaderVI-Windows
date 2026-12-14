// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

public static partial class Localizer
{
    // New workflow labels, in Russian, Spanish, French, Turkish, Polish, Portuguese, Chinese and Italian.
    private static readonly Dictionary<string, string[]> ReviewTranslations = new()
    {
        ["Add runners"] = ["Добавить раннеры", "Añadir runners", "Ajouter des runners", "Çalıştırıcı ekle", "Dodaj runnery", "Adicionar runners", "添加运行器", "Aggiungi runner"],
        ["Library"] = ["Библиотека", "Biblioteca", "Bibliothèque", "Kitaplık", "Biblioteka", "Biblioteca", "库", "Libreria"],
        ["Choose icon"] = ["Выбрать значок", "Elegir icono", "Choisir une icône", "Simge seç", "Wybierz ikonę", "Escolher ícone", "选择图标", "Scegli icona"],
        ["Use default"] = ["По умолчанию", "Usar predeterminado", "Par défaut", "Varsayılanı kullan", "Użyj domyślnej", "Usar padrão", "使用默认值", "Usa predefinita"],
        ["No installed runners yet."] = ["Установленных раннеров пока нет.", "Todavía no hay runners instalados.", "Aucun runner installé.", "Henüz kurulu çalıştırıcı yok.", "Brak zainstalowanych runnerów.", "Nenhum runner instalado.", "尚未安装运行器。", "Nessun runner installato."],
        ["Add your favorite runners for quick access."] = ["Добавьте избранные раннеры для быстрого доступа.", "Añade tus runners favoritos para acceder rápidamente.", "Ajoutez vos runners favoris pour un accès rapide.", "Hızlı erişim için favori çalıştırıcılarınızı ekleyin.", "Dodaj ulubione runnery, aby mieć szybki dostęp.", "Adicione runners favoritos para acesso rápido.", "添加喜爱的运行器以便快速访问。", "Aggiungi i runner preferiti per un accesso rapido."],
        ["Install a runner, add a repository or register a local loader. Installed runners appear in Library."] = ["Установите раннер, добавьте репозиторий или локальный загрузчик. Установленные раннеры появятся в библиотеке.", "Instala un runner, añade un repositorio o registra un cargador local. Los instalados aparecen en Biblioteca.", "Installez un runner, ajoutez un dépôt ou un lanceur local. Les runners installés apparaissent dans la bibliothèque.", "Bir çalıştırıcı kurun, depo veya yerel yükleyici ekleyin. Kurulu çalıştırıcılar Kitaplık içinde görünür.", "Zainstaluj runner, dodaj repozytorium lub lokalny program uruchamiający. Zainstalowane runnery pojawią się w bibliotece.", "Instale um runner, adicione um repositório ou um carregador local. Os instalados aparecem na Biblioteca.", "安装运行器、添加仓库或注册本地加载器。已安装的运行器将显示在库中。", "Installa un runner, aggiungi un repository o un avviatore locale. I runner installati appaiono nella Libreria."],
        ["Keep current settings"] = ["Сохранить текущие файлы настроек", "Conservar ajustes actuales", "Conserver les paramètres actuels", "Geçerli ayarları koru", "Zachowaj bieżące ustawienia", "Manter configurações atuais", "保留当前设置", "Mantieni impostazioni attuali"],
        ["Runner setups"] = ["Настройки раннеров", "Configuraciones de runners", "Configurations des runners", "Çalıştırıcı kurulumları", "Konfiguracje runnerów", "Configurações de runners", "运行器配置", "Configurazioni runner"],
        ["Remove setup"] = ["Удалить конфигурацию", "Quitar configuración", "Retirer la configuration", "Kurulumu kaldır", "Usuń konfigurację", "Remover configuração", "移除配置", "Rimuovi configurazione"],
        ["Apply settings"] = ["Применить настройки", "Aplicar ajustes", "Appliquer les paramètres", "Ayarları uygula", "Zastosuj ustawienia", "Aplicar configurações", "应用设置", "Applica impostazioni"],

        ["Open backup folder"] = ["Открыть папку резервных копий", "Abrir carpeta de copias", "Ouvrir le dossier des sauvegardes", "Yedek klasörünü aç", "Otwórz folder kopii", "Abrir pasta de backups", "打开备份文件夹", "Apri cartella backup"],
        ["Mod sets"] = ["Наборы модов", "Conjuntos de mods", "Ensembles de mods", "Mod setleri", "Zestawy modów", "Conjuntos de mods", "模组集", "Set di mod"],
        ["Save current set"] = ["Сохранить текущий набор", "Guardar conjunto actual", "Enregistrer l’ensemble actuel", "Geçerli seti kaydet", "Zapisz bieżący zestaw", "Salvar conjunto atual", "保存当前模组集", "Salva set attuale"],
        ["Save Clean set"] = ["Сохранить чистый набор", "Guardar conjunto limpio", "Enregistrer un ensemble vide", "Temiz seti kaydet", "Zapisz czysty zestaw", "Salvar conjunto limpo", "保存纯净模组集", "Salva set pulito"],
        ["Preview and apply"] = ["Просмотр и применение", "Vista previa y aplicar", "Aperçu et application", "Önizle ve uygula", "Podgląd i zastosowanie", "Visualizar e aplicar", "预览并应用", "Anteprima e applica"],
        ["Undo last change"] = ["Отменить последнее изменение", "Deshacer último cambio", "Annuler la dernière modification", "Son değişikliği geri al", "Cofnij ostatnią zmianę", "Desfazer última alteração", "撤销上次更改", "Annulla ultima modifica"],
        ["Remove set"] = ["Удалить набор", "Quitar conjunto", "Retirer l’ensemble", "Seti kaldır", "Usuń zestaw", "Remover conjunto", "移除模组集", "Rimuovi set"],

        ["History"] = ["История", "Historial", "Historique", "Geçmiş", "Historia", "Histórico", "历史", "Cronologia"],
        ["Operation history"] = ["История операций", "Historial de operaciones", "Historique des opérations", "İşlem geçmişi", "Historia operacji", "Histórico de operações", "操作历史", "Cronologia operazioni"],
        ["Clear history"] = ["Очистить историю", "Borrar historial", "Effacer l’historique", "Geçmişi temizle", "Wyczyść historię", "Limpar histórico", "清除历史", "Cancella cronologia"],
        ["Retry"] = ["Повторить", "Reintentar", "Réessayer", "Yeniden dene", "Ponów", "Tentar novamente", "重试", "Riprova"],
        ["Open settings"] = ["Открыть настройки", "Abrir ajustes", "Ouvrir les paramètres", "Ayarları aç", "Otwórz ustawienia", "Abrir configurações", "打开设置", "Apri impostazioni"],

        ["Revert"] = ["Вернуть", "Revertir", "Rétablir", "Geri al", "Cofnij", "Reverter", "还原", "Ripristina"],
        ["Revert unsaved changes"] = ["Отменить несохранённые изменения", "Descartar cambios sin guardar", "Annuler les modifications non enregistrées", "Kaydedilmemiş değişiklikleri geri al", "Cofnij niezapisane zmiany", "Reverter alterações não salvas", "还原未保存的更改", "Annulla le modifiche non salvate"],
        ["Unsaved changes"] = ["Несохранённые изменения", "Cambios sin guardar", "Modifications non enregistrées", "Kaydedilmemiş değişiklikler", "Niezapisane zmiany", "Alterações não salvas", "未保存的更改", "Modifiche non salvate"],
        ["No unsaved changes"] = ["Нет несохранённых изменений", "Sin cambios pendientes", "Aucune modification en attente", "Kaydedilmemiş değişiklik yok", "Brak niezapisanych zmian", "Nenhuma alteração pendente", "没有未保存的更改", "Nessuna modifica in sospeso"],
        ["Discard unsaved changes?"] = ["Отменить несохранённые изменения?", "¿Descartar los cambios sin guardar?", "Abandonner les modifications non enregistrées ?", "Kaydedilmemiş değişiklikler silinsin mi?", "Odrzucić niezapisane zmiany?", "Descartar alterações não salvas?", "放弃未保存的更改？", "Scartare le modifiche non salvate?"],

        ["Graphics adapter"] = ["Графический адаптер", "Adaptador gráfico", "Carte graphique", "Grafik bağdaştırıcısı", "Karta graficzna", "Adaptador gráfico", "图形适配器", "Scheda grafica"],
        ["All detected adapters"] = ["Все обнаруженные адаптеры", "Todos los adaptadores detectados", "Toutes les cartes détectées", "Algılanan tüm bağdaştırıcılar", "Wszystkie wykryte karty", "Todos os adaptadores detectados", "所有检测到的适配器", "Tutte le schede rilevate"],
        ["Supported"] = ["Поддерживается", "Compatible", "Pris en charge", "Destekleniyor", "Obsługiwane", "Compatível", "支持", "Supportato"],
        ["Unsupported"] = ["Не поддерживается", "No compatible", "Non pris en charge", "Desteklenmiyor", "Nieobsługiwane", "Não compatível", "不支持", "Non supportato"],
        ["Check readiness"] = ["Проверить готовность", "Comprobar preparación", "Vérifier la préparation", "Hazır olma durumunu denetle", "Sprawdź gotowość", "Verificar preparação", "检查就绪状态", "Verifica preparazione"],
        ["Readiness report"] = ["Отчёт о готовности", "Informe de preparación", "Rapport de préparation", "Hazırlık raporu", "Raport gotowości", "Relatório de preparação", "就绪报告", "Rapporto di preparazione"],
        ["Browse backups"] = ["Просмотр резервных копий", "Explorar copias de seguridad", "Parcourir les sauvegardes", "Yedeklere göz at", "Przeglądaj kopie zapasowe", "Explorar cópias de segurança", "浏览备份", "Sfoglia backup"],
        ["Backup limits"] = ["Ограничения резервных копий", "Límites de copias", "Limites des sauvegardes", "Yedek sınırları", "Limity kopii zapasowych", "Limites das cópias", "备份限制", "Limiti dei backup"],
        ["Backup file changes"] = ["Изменения файлов копии", "Cambios en los archivos", "Modifications des fichiers", "Yedek dosya değişiklikleri", "Zmiany plików kopii", "Alterações nos arquivos", "备份文件更改", "Modifiche ai file del backup"],
        ["Preview changes"] = ["Просмотреть изменения", "Vista previa de cambios", "Aperçu des modifications", "Değişiklikleri önizle", "Podgląd zmian", "Visualizar alterações", "预览更改", "Anteprima modifiche"],
        ["Include game and runner paths"] = ["Включить пути игры и раннеров", "Incluir rutas del juego y runners", "Inclure les chemins du jeu et des runners", "Oyun ve çalıştırıcı yollarını ekle", "Dołącz ścieżki gry i runnerów", "Incluir caminhos do jogo e runners", "包含游戏和运行器路径", "Includi percorsi di gioco e runner"],
        ["Include local loaders, their paths and arguments"] = ["Включить локальные загрузчики, пути и аргументы", "Incluir loaders locales, rutas y argumentos", "Inclure les loaders locaux, chemins et arguments", "Yerel yükleyicileri, yollarını ve bağımsız değişkenlerini ekle", "Dołącz lokalne loadery, ścieżki i argumenty", "Incluir loaders locais, caminhos e argumentos", "包含本地加载器、路径和参数", "Includi loader locali, percorsi e argomenti"],
        ["Include launch options and presets"] = ["Включить параметры запуска и пресеты", "Incluir opciones de inicio y preajustes", "Inclure les options et préréglages de lancement", "Başlatma seçeneklerini ve ön ayarları ekle", "Dołącz opcje uruchamiania i ustawienia", "Incluir opções de inicialização e predefinições", "包含启动选项和预设", "Includi opzioni e preimpostazioni di avvio"],
        ["Import and restart"] = ["Импортировать и перезапустить", "Importar y reiniciar", "Importer et redémarrer", "İçe aktar ve yeniden başlat", "Importuj i uruchom ponownie", "Importar e reiniciar", "导入并重启", "Importa e riavvia"],
        ["Add recent Activity output"] = ["Добавить недавний журнал", "Añadir actividad reciente", "Ajouter l’activité récente", "Son etkinlik çıktısını ekle", "Dodaj ostatni dziennik aktywności", "Adicionar atividade recente", "添加最近的活动输出", "Aggiungi attività recente"],
        ["Game profiles"] = ["Профили игр", "Perfiles de juego", "Profils de jeu", "Oyun profilleri", "Profile gier", "Perfis de jogo", "游戏配置", "Profili di gioco"],
        ["Favorites"] = ["Избранное", "Favoritos", "Favoris", "Favoriler", "Ulubione", "Favoritos", "收藏夹", "Preferiti"],
        ["Add favorite"] = ["Добавить в избранное", "Añadir favorito", "Ajouter un favori", "Favori ekle", "Dodaj do ulubionych", "Adicionar favorito", "添加收藏", "Aggiungi preferito"],
        ["Use profile"] = ["Использовать профиль", "Usar perfil", "Utiliser le profil", "Profili kullan", "Użyj profilu", "Usar perfil", "使用配置", "Usa profilo"],
        ["Save current setup"] = ["Сохранить текущую настройку", "Guardar configuración actual", "Enregistrer la configuration", "Geçerli kurulumu kaydet", "Zapisz bieżącą konfigurację", "Salvar configuração atual", "保存当前设置", "Salva configurazione attuale"],
        ["Delete profile"] = ["Удалить профиль", "Eliminar perfil", "Supprimer le profil", "Profili sil", "Usuń profil", "Excluir perfil", "删除配置", "Elimina profilo"],
        ["Launch preset"] = ["Пресет запуска", "Preajuste de inicio", "Préréglage de lancement", "Başlatma ön ayarı", "Ustawienie uruchamiania", "Predefinição de inicialização", "启动预设", "Preimpostazione di avvio"],
        ["No preset"] = ["Без пресета", "Sin preajuste", "Aucun préréglage", "Ön ayar yok", "Bez ustawienia", "Sem predefinição", "无预设", "Nessuna preimpostazione"],
        ["Ready"] = ["Готово", "Listo", "Prêt", "Hazır", "Gotowe", "Pronto", "就绪", "Pronto"],
        ["Missing"] = ["Отсутствует", "Falta", "Manquant", "Eksik", "Brak", "Ausente", "缺失", "Mancante"],
        ["Busy"] = ["Занято", "Ocupado", "Occupé", "Meşgul", "Zajęte", "Ocupado", "忙碌", "Occupato"],
        ["Unknown"] = ["Неизвестно", "Desconocido", "Inconnu", "Bilinmiyor", "Nieznane", "Desconhecido", "未知", "Sconosciuto"],
        ["Local edits"] = ["Локальные изменения", "Cambios locales", "Modifications locales", "Yerel değişiklikler", "Lokalne zmiany", "Alterações locais", "本地更改", "Modifiche locali"],
        ["Edit the preview before sharing. Recent Activity output is excluded unless you add it."] = ["Проверьте текст перед отправкой. Недавний журнал не включён, пока вы его не добавите.", "Edita la vista previa antes de compartir. La actividad reciente se excluye hasta que la añadas.", "Modifiez l’aperçu avant de partager. L’activité récente est exclue sauf si vous l’ajoutez.", "Paylaşmadan önce önizlemeyi düzenleyin. Siz eklemedikçe son etkinlik çıktısı dahil edilmez.", "Edytuj podgląd przed udostępnieniem. Ostatni dziennik nie zostanie dołączony, dopóki go nie dodasz.", "Edite a prévia antes de compartilhar. A atividade recente só será incluída se você a adicionar.", "分享前请编辑预览。除非主动添加，否则不会包含最近的活动输出。", "Modifica l’anteprima prima di condividere. L’attività recente è esclusa finché non la aggiungi."],
        ["Play profile"] = ["Запустить профиль", "Iniciar perfil", "Lancer le profil", "Profili başlat", "Uruchom profil", "Iniciar perfil", "启动配置", "Avvia profilo"],
        ["Save profile"] = ["Сохранить профиль", "Guardar perfil", "Enregistrer le profil", "Profili kaydet", "Zapisz profil", "Salvar perfil", "保存配置", "Salva profilo"],
        ["Profile name"] = ["Имя профиля", "Nombre del perfil", "Nom du profil", "Profil adı", "Nazwa profilu", "Nome do perfil", "配置名称", "Nome profilo"],
        ["Include game profiles (paths, launch options and runner settings)"] = ["Включить профили (пути, параметры запуска и настройки раннеров)", "Incluir perfiles (rutas, opciones de inicio y ajustes de runners)", "Inclure les profils (chemins, options et paramètres des runners)", "Profilleri ekle (yollar, başlatma seçenekleri ve çalıştırıcı ayarları)", "Dołącz profile (ścieżki, opcje uruchamiania i ustawienia runnerów)", "Incluir perfis (caminhos, opções e configurações dos runners)", "包含配置（路径、启动选项和运行器设置）", "Includi profili (percorsi, opzioni e impostazioni runner)"],
        ["Hide"] = ["Скрыть", "Ocultar", "Masquer", "Gizle", "Ukryj", "Ocultar", "隐藏", "Nascondi"],
        ["Start SimpLoaderVI as a tray icon, including when opened manually. Click the icon to open its window."] = ["Запускать SimpLoaderVI только в трее, в том числе при ручном запуске. Нажмите значок, чтобы открыть окно.", "Inicia SimpLoaderVI en la bandeja, también al abrirlo manualmente. Haz clic en el icono para abrir la ventana.", "Démarrer SimpLoaderVI dans la zone de notification, même en ouverture manuelle. Cliquez sur son icône pour ouvrir la fenêtre.", "SimpLoaderVI elle açıldığında da tepsi simgesi olarak başlar. Pencereyi açmak için simgeye tıklayın.", "Uruchamiaj SimpLoaderVI w zasobniku, także przy ręcznym otwieraniu. Kliknij ikonę, aby otworzyć okno.", "Inicie o SimpLoaderVI na bandeja, inclusive ao abrir manualmente. Clique no ícone para abrir a janela.", "启动 SimpLoaderVI 时仅显示托盘图标，包括手动启动。单击图标打开窗口。", "Avvia SimpLoaderVI nella barra delle applicazioni, anche all’apertura manuale. Fai clic sull’icona per aprire la finestra."],
    };

    private static int ReviewLanguageIndex => Language switch
    { Spanish => 1, French => 2, Turkish => 3, Polish => 4, Portuguese => 5, SimplifiedChinese => 6, Italian => 7, _ => 0 };
}
