namespace SideKod;

/// <summary>
/// Proqramın mətnləri dörd dildə: Azərbaycanca, English, Русский, Türkçe. Seçim ayarlarda (<c>Dil</c>), dərhal dəyişir:
/// pəncərələr və modullar <see cref="Deyisdi"/>-yə qulaq asır. Yeni mətn: buraya dörd dildə sətir, kodda <c>Dil.T("acar")</c>.
/// </summary>
internal static class Dil
{
    public const string Acar = "Dil";

    /// <summary>Dillər: kod və öz dilində adı (ayarların siyahısı bu sıradadır).</summary>
    public static readonly (string Kod, string Ad)[] Hamisi = [("az", "Azərbaycanca"), ("en", "English"), ("ru", "Русский"), ("tr", "Türkçe")];

    private static readonly Dictionary<string, string[]> Metnler = new(StringComparer.Ordinal)
    {
        ["modullar"] = ["Modullar", "Modules", "Модули", "Modüller"],
        ["ayarlar"] = ["Ayarlar", "Settings", "Настройки", "Ayarlar"],
        ["boyukPencere"] = ["Böyük pəncərə", "Full window", "Большое окно", "Büyük pencere"],
        ["cix"] = ["Çıx", "Quit", "Выйти", "Çıkış"],
        ["cixTam"] = ["SideKod-dan çıx", "Quit SideKod", "Выйти из SideKod", "SideKod'dan çık"],
        ["sancaqla"] = ["Sancaqla: açıq qalsın", "Pin: keep open", "Закрепить: не скрывать", "Sabitle: açık kalsın"],
        ["sancagiCixar"] = ["Sancağı çıxar", "Unpin", "Открепить", "Sabitlemeyi kaldır"],
        ["xulaseHamisi"] = ["{0} modul · hamısı işləyir", "{0} module(s) · all running", "Модулей: {0} · все работают", "{0} modül · hepsi çalışıyor"],
        ["xulaseDayanib"] = ["{0} modul · {1} dayanıb", "{0} module(s) · {1} stopped", "Модулей: {0} · остановлено: {1}", "{0} modül · {1} durdu"],
        ["yeniModullar"] = ["Yeni modullar burada görünəcək", "New modules will appear here", "Новые модули появятся здесь", "Yeni modüller burada görünecek"],
        ["isleyir"] = ["İşləyir", "Running", "Работает", "Çalışıyor"],
        ["dayanib"] = ["Dayanıb", "Stopped", "Остановлен", "Durdu"],
        ["navKenar"] = ["Kənar paneli", "Edge panel", "Боковая панель", "Kenar paneli"],
        ["navUmumi"] = ["Ümumi", "General", "Общие", "Genel"],
        ["navGorunus"] = ["Görünüş və dil", "Appearance and language", "Вид и язык", "Görünüm ve dil"],
        ["navHaqqinda"] = ["Haqqında", "About", "О программе", "Hakkında"],
        ["ekran"] = ["Ekran", "Display", "Экран", "Ekran"],
        ["ekranIzah"] = ["Panel hansı monitorda görünsün", "Which monitor shows the panel", "На каком мониторе показывать панель", "Panel hangi monitörde görünsün"],
        ["esasEkran"] = ["Əsas ekran", "Main display", "Основной экран", "Ana ekran"],
        ["kenar"] = ["Kənar", "Edge", "Край", "Kenar"],
        ["kenarIzah"] = ["Xətt ekranın hansı tərəfində dursun", "Which side of the screen holds the line", "С какой стороны экрана линия", "Çizgi ekranın hangi tarafında dursun"],
        ["sol"] = ["Sol", "Left", "Слева", "Sol"],
        ["sag"] = ["Sağ", "Right", "Справа", "Sağ"],
        ["acilma"] = ["Necə açılsın", "How it opens", "Как открывать", "Nasıl açılsın"],
        ["acilmaIzah"] = ["Siçan xəttə gələndə özü, ya da kliklə", "By itself when the mouse reaches the line, or on click", "Сама при наведении мыши или по щелчку", "Fare çizgiye gelince kendiliğinden ya da tıklayınca"],
        ["sicanGelende"] = ["Siçan gələndə", "On hover", "При наведении", "Fare gelince"],
        ["klikleyende"] = ["Klikləyəndə", "On click", "По щелчку", "Tıklayınca"],
        ["hemiseAcik"] = ["Həmişə açıq", "Always open", "Всегда открыта", "Her zaman açık"],
        ["hemiseAcikIzah"] = ["Xətt yerinə panel daim görünsün", "Show the panel instead of the line", "Показывать панель вместо линии", "Çizgi yerine panel hep görünsün"],
        ["xettRengi"] = ["Xəttin rəngi", "Line color", "Цвет линии", "Çizgi rengi"],
        ["xettRengiIzah"] = ["Yaşıl: hamısı işləyir, qırmızı: nəsə dayanıb", "Green: all running, red: something stopped", "Зелёный: всё работает, красный: что-то остановлено", "Yeşil: hepsi çalışıyor, kırmızı: bir şey durdu"],
        ["veziyyeteGore"] = ["Vəziyyətə görə", "By status", "По состоянию", "Duruma göre"],
        ["goy"] = ["Göy", "Blue", "Синий", "Mavi"],
        ["panelEni"] = ["Panelin eni", "Panel width", "Ширина панели", "Panel genişliği"],
        ["panelEniIzah"] = ["{0}–{1} piksel", "{0}–{1} pixels", "{0}–{1} пикселей", "{0}–{1} piksel"],
        ["tamEkran"] = ["Tam ekranda gizlənsin", "Hide in full screen", "Скрывать в полноэкранном режиме", "Tam ekranda gizlensin"],
        ["tamEkranIzah"] = ["Video və təqdimat zamanı xətt görünməsin", "No line during videos and presentations", "Не показывать линию во время видео и презентаций", "Video ve sunum sırasında çizgi görünmesin"],
        ["qisayol"] = ["Qısayol: Ctrl+Alt+K", "Shortcut: Ctrl+Alt+K", "Сочетание: Ctrl+Alt+K", "Kısayol: Ctrl+Alt+K"],
        ["qisayolIzah"] = ["Paneli klaviaturadan açıb-bağla", "Open and close the panel from the keyboard", "Открывать и закрывать панель с клавиатуры", "Paneli klavyeden aç ve kapat"],
        ["qonsu"] = ["Bu kənarın yanında başqa monitor var: siçan orada dayanmır, xətti tutmaq çətin olacaq.", "Another monitor touches this edge: the mouse will not stop there, so the line is hard to reach.", "К этому краю примыкает другой монитор: мышь там не останавливается, линию трудно поймать.", "Bu kenarın yanında başka monitör var: fare orada durmaz, çizgiyi yakalamak zor olur."],
        ["sistemleBasla"] = ["Sistemlə başla", "Start with the system", "Запускать вместе с системой", "Sistemle başlat"],
        ["sistemleBaslaIzah"] = ["Kompüter açılanda SideKod özü işə düşsün", "SideKod starts when the computer starts", "SideKod запускается при включении компьютера", "Bilgisayar açılınca SideKod kendiliğinden başlasın"],
        ["bildirisler"] = ["Bildirişlər", "Notifications", "Уведомления", "Bildirimler"],
        ["bildirislerIzah"] = ["Modul dayananda və ya xəta olanda qısa xəbər", "A short note when a module stops or an error occurs", "Короткое сообщение, когда модуль остановлен или произошла ошибка", "Modül durunca ya da hata olunca kısa bilgi"],
        ["numuneDuyme"] = ["Nümunə göstər", "Show a sample", "Показать пример", "Örnek göster"],
        ["numuneBasliq"] = ["Bildirişlər işləyir", "Notifications are on", "Уведомления включены", "Bildirimler açık"],
        ["numuneMetn"] = ["Belə görünəcək.", "This is how they look.", "Вот так они выглядят.", "Böyle görünecek."],
        ["bildirisDayandi"] = ["{0}: dayandı", "{0}: stopped", "{0}: остановлен", "{0}: durdu"],
        ["bildirisBasladi"] = ["{0}: işə düşdü", "{0}: started", "{0}: запущен", "{0}: başladı"],
        ["bildirisDayandiMetn"] = ["Yenidən başlatmaq üçün paneli aç.", "Open the panel to start it again.", "Откройте панель, чтобы запустить снова.", "Yeniden başlatmak için paneli açın."],
        ["bildirisXeta"] = ["Xəta baş verdi", "An error occurred", "Произошла ошибка", "Bir hata oluştu"],
        ["bildirisXetaMetn"] = ["Ətraflı: xeta.log (Ayarlar → Haqqında).", "Details: xeta.log (Settings → About).", "Подробности: xeta.log (Настройки → О программе).", "Ayrıntılar: xeta.log (Ayarlar → Hakkında)."],
        ["movzu"] = ["Mövzu", "Theme", "Тема", "Tema"],
        ["movzuIzah"] = ["Sistem: Windows və Mac-in öz seçiminə uyğun", "System: follows Windows or macOS", "Система: как в Windows или macOS", "Sistem: Windows ve macOS'a uyar"],
        ["sistem"] = ["Sistem", "System", "Система", "Sistem"],
        ["acig"] = ["Açıq", "Light", "Светлая", "Açık"],
        ["tund"] = ["Tünd", "Dark", "Тёмная", "Koyu"],
        ["dil"] = ["Dil", "Language", "Язык", "Dil"],
        ["dilIzah"] = ["Dərhal dəyişir, yenidən başlatmaq lazım deyil", "Changes at once, no restart needed", "Меняется сразу, перезапуск не нужен", "Hemen değişir, yeniden başlatma gerekmez"],
        ["versiya"] = ["Versiya", "Version", "Версия", "Sürüm"],
        ["yenilendi"] = ["Yeniləndi", "Updated", "Обновлено", "Güncellendi"],
        ["ayarlarFayli"] = ["Ayarlar faylı", "Settings file", "Файл настроек", "Ayar dosyası"],
        ["xetaJurnali"] = ["Xəta jurnalı", "Error log", "Журнал ошибок", "Hata günlüğü"],
        ["bagliQeyd"] = ["Pəncərənin X-ini basanda SideKod soruşur: kənar panelinə keçsin, tam çıxsın və ya heç nə etməsin.", "When you click the window's X, SideKod asks: move to the edge panel, quit fully, or do nothing.", "При нажатии на X окна SideKod спросит: перейти на боковую панель, выйти полностью или ничего не делать.", "Pencerenin X'ine basınca SideKod sorar: kenar paneline geçsin, tamamen çıksın ya da hiçbir şey yapmasın."],
        ["tepsiAc"] = ["SideKod-u aç", "Open SideKod", "Открыть SideKod", "SideKod'u aç"],
        ["cixSual"] = ["SideKod-dan çıxırsan?", "Quit SideKod?", "Выйти из SideKod?", "SideKod'dan çıkılsın mı?"],
        ["cixMetn"] = ["Bütün modullar dayanacaq və proses bağlanacaq. Çıxmaq istədiyinə əminsən?", "All modules will stop and the process will close. Are you sure you want to quit?", "Все модули остановятся, процесс будет закрыт. Вы уверены, что хотите выйти?", "Tüm modüller duracak ve işlem kapanacak. Çıkmak istediğinize emin misiniz?"],
        ["baglaSual"] = ["Pəncərə bağlansın?", "Close the window?", "Закрыть окно?", "Pencere kapatılsın mı?"],
        ["baglaMetn"] = ["Kənar panelinə keçsən, modullar işləməyə davam edir, SideKod ekranın kənarında qalır. Tam çıxsan, bütün modullar dayanır və proses bağlanır.", "Move to the edge panel and the modules keep running, SideKod stays at the screen edge. Quit fully and all modules stop, the process closes.", "На боковой панели модули продолжат работать, SideKod останется у края экрана. При полном выходе все модули остановятся, процесс закроется.", "Kenar paneline geçersen modüller çalışmaya devam eder, SideKod ekranın kenarında kalır. Tamamen çıkarsan tüm modüller durur ve işlem kapanır."],
        ["kenaraKec"] = ["Kənar panelinə keç", "Move to edge panel", "На боковую панель", "Kenar paneline geç"],
        ["yeni"] = ["+ Yeni", "+ New", "+ Новый", "+ Yeni"],
        ["bagla"] = ["Bağla", "Close", "Закрыть", "Kapat"],
        ["axtar"] = ["Axtar", "Search", "Поиск", "Ara"],
        ["axtarIpucu"] = ["Yazmağa başla: axtarır", "Start typing to search", "Начните печатать для поиска", "Aramak için yazmaya başla"],
        ["saySetir"] = ["{0}", "{0}", "{0}", "{0}"],
        ["tapilmadi"] = ["Heç nə tapılmadı", "Nothing found", "Ничего не найдено", "Hiçbir şey bulunamadı"],
        ["sancaqlanmis"] = ["Sancaqlanmış", "Pinned", "Закреплённые", "Sabitlenmiş"],
        ["son"] = ["Son", "Recent", "Недавние", "Son"],
        ["buferIpucu"] = ["↑↓ seç · Enter yapışdır · 1–9 tez seç · Ctrl+P sancaqla · Del sil · Esc bağla", "↑↓ select · Enter paste · 1–9 quick pick · Ctrl+P pin · Del delete · Esc close", "↑↓ выбор · Enter вставить · 1–9 быстрый выбор · Ctrl+P закрепить · Del удалить · Esc закрыть", "↑↓ seç · Enter yapıştır · 1–9 hızlı seç · Ctrl+P sabitle · Del sil · Esc kapat"],
        ["hazirIpucu"] = ["↑↓ seç · Enter yapışdır · 1–9 tez seç · F2 düzəlt · Del sil · Esc bağla", "↑↓ select · Enter paste · 1–9 quick pick · F2 edit · Del delete · Esc close", "↑↓ выбор · Enter вставить · 1–9 быстрый выбор · F2 изменить · Del удалить · Esc закрыть", "↑↓ seç · Enter yapıştır · 1–9 hızlı seç · F2 düzenle · Del sil · Esc kapat"],
        ["ad"] = ["Ad", "Name", "Название", "Ad"],
        ["adBasliq"] = ["Ad (kartda görünür)", "Name (shown on the card)", "Название (видно на карточке)", "Ad (kartta görünür)"],
        ["adIpucu"] = ["məs. Bank rekvizitləri", "e.g. Bank details", "напр. Банковские реквизиты", "örn. Banka bilgileri"],
        ["metn"] = ["Mətn", "Text", "Текст", "Metin"],
        ["metnIpucu"] = ["Buferə düşəcək mətn", "Text to put on the clipboard", "Текст для буфера обмена", "Panoya gidecek metin"],
        ["adMetnLazim"] = ["Ad və mətn lazımdır", "Name and text are required", "Нужны название и текст", "Ad ve metin gerekli"],
        ["saxla"] = ["Saxla", "Save", "Сохранить", "Kaydet"],
        ["kocuruldu"] = ["Buferə köçürüldü", "Copied to clipboard", "Скопировано в буфер", "Panoya kopyalandı"],
        ["kocurulduAd"] = ["{0}: buferə köçürüldü", "{0}: copied to clipboard", "{0}: скопировано в буфер", "{0}: panoya kopyalandı"],
        ["acik"] = ["Açıq", "On", "Вкл.", "Açık"],
        ["bagli"] = ["Bağlı", "Off", "Выкл.", "Kapalı"],
        ["qisayolSecim"] = ["Qısayol Ctrl+Alt+{0}", "Shortcut Ctrl+Alt+{0}", "Сочетание Ctrl+Alt+{0}", "Kısayol Ctrl+Alt+{0}"],
        ["qisayolSecimIzah"] = ["Mac-də ⌃⌥ ilə. Başqa proqramın qısayolu ilə toqquşursa, söndür.", "On Mac with ⌃⌥. Turn off if it clashes with another app.", "На Mac — ⌃⌥. Отключите, если мешает другой программе.", "Mac'te ⌃⌥ ile. Başka bir programla çakışırsa kapat."],
        ["tqAd"] = ["Tez qeyd", "Quick note", "Быстрая заметка", "Hızlı not"],
        ["tqIzah"] = ["Nömrə, fikir, link üçün kiçik qeyd. Yazılan özü saxlanır.", "A small note for numbers, ideas, links. Saved automatically.", "Небольшая заметка для номеров, мыслей, ссылок. Сохраняется сама.", "Numara, fikir, bağlantı için küçük not. Kendiliğinden kaydedilir."],
        ["tqVeziyyet"] = ["Özü saxlanır", "Saved automatically", "Сохраняется сама", "Kendiliğinden kaydedilir"],
        ["tqIpucu"] = ["Nömrə, fikir, link…", "Number, idea, link…", "Номер, мысль, ссылка…", "Numara, fikir, bağlantı…"],
        ["tqQisayol"] = ["Ctrl+Alt+N: panel açılır, kursor qeyddə", "Ctrl+Alt+N: opens the panel, cursor in the note", "Ctrl+Alt+N: открывает панель, курсор в заметке", "Ctrl+Alt+N: panel açılır, imleç notta"],
        ["tqKopyala"] = ["Qeydi kopyala", "Copy note", "Копировать заметку", "Notu kopyala"],
        ["tqTemizle"] = ["Təmizlə", "Clear", "Очистить", "Temizle"],
        ["tqTemizleSual"] = ["Qeyd təmizlənsin?", "Clear the note?", "Очистить заметку?", "Not temizlensin mi?"],
        ["tqTemizleMetn"] = ["Qeydin bütün mətni silinəcək.", "The whole note will be deleted.", "Весь текст заметки будет удалён.", "Notun tüm metni silinecek."],
        ["bfAd"] = ["Bufer tarixçəsi", "Clipboard history", "История буфера", "Pano geçmişi"],
        ["bfIzah"] = ["Kopyaladığın son 30 mətn. Ctrl+Alt+V ilə seç, işlədiyin proqrama özü yapışır. Lazım olanı sancaqla.", "The last 30 texts you copied. Pick with Ctrl+Alt+V and it is pasted into your app. Pin what you need.", "Последние 30 скопированных текстов. Выберите через Ctrl+Alt+V — вставится в вашу программу. Нужное закрепите.", "Kopyaladığın son 30 metin. Ctrl+Alt+V ile seç, çalıştığın programa yapıştırılır. Gerekenleri sabitle."],
        ["bfYazir"] = ["Yazır · {0} mətn", "Recording · {0} texts", "Записывает · {0} текстов", "Kaydediyor · {0} metin"],
        ["bfDayanib"] = ["Dayanıb: yeni kopyalar yazılmır", "Stopped: new copies are not saved", "Остановлено: новые копии не сохраняются", "Durdu: yeni kopyalar kaydedilmiyor"],
        ["bfBos"] = ["Hələ heç nə kopyalanmayıb", "Nothing copied yet", "Пока ничего не скопировано", "Henüz bir şey kopyalanmadı"],
        ["bfHamisi"] = ["Hamısı ({0}) · Ctrl+Alt+V", "All ({0}) · Ctrl+Alt+V", "Все ({0}) · Ctrl+Alt+V", "Tümü ({0}) · Ctrl+Alt+V"],
        ["bfQeyd"] = ["Son 30 yaddaşda, sancaqlananlar diskdə; parol menecerlərinin gizli kopyaları yazılmır", "Last 30 kept in memory, pinned on disk; password manager copies are skipped", "Последние 30 — в памяти, закреплённые — на диске; скрытые копии менеджеров паролей не сохраняются", "Son 30 bellekte, sabitlenenler diskte; parola yöneticilerinin gizli kopyaları kaydedilmez"],
        ["hmAd"] = ["Hazır mətnlər", "Snippets", "Шаблоны текста", "Hazır metinler"],
        ["hmIzah"] = ["Tez-tez yazılan mətnlər: VÖEN, hesab, imza, standart cavab. Kartda klik buferə köçürür, Ctrl+Alt+H ilə seçilən proqrama yapışır.", "Text you type often: tax ID, account, signature, standard reply. Click on the card copies; Ctrl+Alt+H pastes into your app.", "Часто набираемые тексты: ИНН, счёт, подпись, стандартный ответ. Клик на карточке копирует, Ctrl+Alt+H вставляет в программу.", "Sık yazılan metinler: vergi no, hesap, imza, standart cevap. Karttaki tıklama kopyalar, Ctrl+Alt+H programa yapıştırır."],
        ["hmSay"] = ["{0} mətn", "{0} texts", "{0} текстов", "{0} metin"],
        ["hmBos"] = ["Hələ mətn yoxdur: \"+ Yeni\" ilə əlavə et", "No snippets yet: add one with \"+ New\"", "Пока нет шаблонов: добавьте через «+ Новый»", "Henüz metin yok: \"+ Yeni\" ile ekle"],
        ["hmHamisi"] = ["Hamısı · Ctrl+Alt+H", "All · Ctrl+Alt+H", "Все · Ctrl+Alt+H", "Tümü · Ctrl+Alt+H"],
        ["hmQeyd"] = ["Mətnlər bu kompüterdə saxlanır", "Snippets are stored on this computer", "Шаблоны хранятся на этом компьютере", "Metinler bu bilgisayarda saklanır"],
        ["legv"] = ["Ləğv et", "Cancel", "Отмена", "Vazgeç"],
        ["menyu"] = ["Menyu", "Menu", "Меню", "Menü"],
        ["eoAd"] = ["Ekranı oyaq saxla", "Keep screen awake", "Не давать экрану гаснуть", "Ekranı uyanık tut"],
        ["eoIzah"] = ["Kompüter {0} boş qalanda siçanı 20 piksel tərpədib yerinə qaytarır, ekran kilidə düşmür. Sən işləyəndə heç nə etmir.", "When the computer is idle for {0}, it nudges the mouse 20 pixels and back so the screen does not lock. It does nothing while you work.", "Если компьютер простаивает {0}, сдвигает мышь на 20 пикселей и обратно, чтобы экран не блокировался. Пока вы работаете, ничего не делает.", "Bilgisayar {0} boş kalınca fareyi 20 piksel oynatıp geri getirir, ekran kilitlenmez. Sen çalışırken hiçbir şey yapmaz."],
        ["eoBos"] = ["Kompüter boşdur: oyaq saxlanılır", "Idle: keeping the screen awake", "Простой: экран не гаснет", "Bilgisayar boşta: uyanık tutuluyor"],
        ["eoIslenir"] = ["Kompüter işlənir: tərpətməyə ehtiyac yoxdur", "In use: no need to nudge", "Компьютер используется: двигать не нужно", "Bilgisayar kullanılıyor: oynatmaya gerek yok"],
        ["eoSondurulub"] = ["Söndürülüb: ekran kilidlənə bilər", "Off: the screen may lock", "Выключено: экран может заблокироваться", "Kapalı: ekran kilitlenebilir"],
        ["eoSon"] = ["Son tərpənmə", "Last nudge", "Последнее движение", "Son hareket"],
        ["eoBuGun"] = ["Bu gün", "Today", "Сегодня", "Bugün"],
        ["eoDefe"] = ["{0} dəfə", "{0} times", "{0} раз", "{0} kez"],
        ["eoBosluq"] = ["Boşluq müddəti", "Idle time", "Время простоя", "Boşta kalma süresi"],
        ["eoBosluqIzah"] = ["Siçan nə qədər tərpənməyəndə işə düşsün", "How long without input before it acts", "Через сколько бездействия срабатывать", "Ne kadar hareketsizlikten sonra devreye girsin"],
        ["san30"] = ["30 san", "30 sec", "30 сек", "30 sn"],
        ["deq1"] = ["1 dəq", "1 min", "1 мин", "1 dk"],
        ["deq2"] = ["2 dəq", "2 min", "2 мин", "2 dk"],
        ["deq5"] = ["5 dəq", "5 min", "5 мин", "5 dk"],
    };

    private static int indeks = Indeks(Ayarlar.OxuMetn(Acar));

    /// <summary>Dil dəyişəndə (UI axınında).</summary>
    public static event Action? Deyisdi;

    public static string Kod => Hamisi[indeks].Kod;

    /// <summary>Mətn indiki dildə; açar yoxdursa, açarın özü (səhv dərhal görünsün).</summary>
    public static string T(string acar) => Metnler.TryGetValue(acar, out var m) ? m[indeks] : acar;

    public static string T(string acar, params object[] deyerler) => string.Format(T(acar), deyerler);

    public static void Sec(string kod)
    {
        var yeni = Indeks(kod);
        if (yeni == indeks)
        {
            return;
        }

        indeks = yeni;
        Ayarlar.YazMetn(Acar, Hamisi[yeni].Kod);
        Deyisdi?.Invoke();
    }

    /// <summary>Saxlanmış dil; yoxdursa, sistemin dili (dəstəklənirsə), yoxsa Azərbaycanca.</summary>
    private static int Indeks(string? kod)
    {
        kod ??= System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var i = Array.FindIndex(Hamisi, d => d.Kod == kod);
        return i < 0 ? 0 : i;
    }
}
