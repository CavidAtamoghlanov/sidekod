namespace SideKod.Platforma;

/// <summary>
/// Əməliyyat sisteminə bağlı hər şey burada: boş vaxt, siçan, ekranın oyaq saxlanması, sistemlə başlama, yaddaşın qaytarılması.
/// Proqramın qalanı sistemi tanımır. <see cref="Cari"/> işlədiyi sistemə görə Windows və ya macOS-u verir.
/// </summary>
internal interface IPlatforma
{
    /// <summary>Son siçan və ya klaviatura hərəkətindən bəri keçən vaxt.</summary>
    TimeSpan BosVaxt();

    /// <summary>Siçanı <paramref name="piksel"/> qədər sola aparıb yerinə qaytarır (sistem bunu hərəkət sayır).</summary>
    void SicaniTerpet(int piksel);

    /// <summary>
    /// Sistemdən ekranı söndürməməyi istəyir (macOS-da əsas yol budur; Windows-da yoxdur, orada siçan tərpədilir).
    /// <c>false</c> ilə istək geri götürülür.
    /// </summary>
    void EkraniOyaqSaxla(bool saxla);

    /// <summary>Girişdə proqram özü başlasın (<c>--fon</c> ilə).</summary>
    bool SistemleBaslayir { get; set; }

    /// <summary>Gizli halda istifadə olunmayan yaddaş səhifələrini sistemə qaytarır (olmayan sistemdə heç nə etmir).</summary>
    void YaddasiQaytar();

    /// <summary>
    /// Kənar panelinin pəncərəsini nazik xətt ola biləcək hala salır (Windows adi pəncərəni 32 pikseldən dar etmir; macOS-da ehtiyac yoxdur).
    /// </summary>
    void KenarPenceresi(IntPtr pencere)
    {
    }

    /// <summary>Önə çıxan pəncərə bu ekranı (piksellə) tam tutur: video, təqdimat (bilinməyən sistemdə <c>false</c>).</summary>
    bool TamEkrandir(Avalonia.PixelRect ekran) => false;

    /// <summary>
    /// Sistem mesajlarını (qısayol, buferin dəyişməsi) qəbul edən pəncərə: bir dəfə, qısayollardan və buferdən əvvəl verilir.
    /// Gizli olsa da mesajlar ona gəlir.
    /// </summary>
    void MesajPenceresi(Avalonia.Controls.TopLevel pencere)
    {
    }

    /// <summary>
    /// Ümumi qısayol Ctrl+Alt+<paramref name="herf"/> (Mac-də ⌃⌥): basılanda <paramref name="basildi"/> (UI axınında).
    /// <paramref name="basildi"/> = <c>null</c> qısayolu götürür. Qurulmadısa (məşğuldur, sistem bilmir), <c>false</c>.
    /// </summary>
    bool Qisayol(int id, char herf, Action? basildi) => false;

    /// <summary>
    /// Buferin dəyişməsini izləyir: dəyişəndə <paramref name="deyisdi"/>(gizlidir) UI axınında; gizli = parol menecerinin
    /// "tarixçəyə yazma" işarəli kopyası. <c>null</c> izləməni dayandırır.
    /// </summary>
    bool BuferIzle(Action<bool>? deyisdi) => false;

    /// <summary>Siçanın yeri (piksellə, bütün ekranlar üzrə); bilinmirsə <c>null</c>.</summary>
    Avalonia.PixelPoint? SicanYeri() => null;

    /// <summary>Pəncərəni önə çıxarır və klaviaturanı ona verir (qısayolla açılanda başqa proqram öndə olur).</summary>
    void OneCixart(Avalonia.Controls.TopLevel pencere)
    {
    }

    /// <summary>Seçim pəncərəsi açılmazdan əvvəl: hansı proqramda işlənirdi (sonra ora yapışdırmaq üçün).</summary>
    void OncekiniYaddaSaxla()
    {
    }

    /// <summary>Əvvəlki proqrama qayıdıb buferdəkini yapışdırır (Ctrl+V; Mac-də ⌘V, Əlçatanlıq icazəsi ilə).</summary>
    Task YapisdirAsync() => Task.CompletedTask;

    public static IPlatforma Cari { get; } = OperatingSystem.IsWindows() ? new WindowsPlatforma()
        : OperatingSystem.IsMacOS() ? new MacPlatforma()
        : new BosPlatforma();
}

/// <summary>Dəstəklənməyən sistem: proqram açılır, amma heç nəyi tərpətmir.</summary>
internal sealed class BosPlatforma : IPlatforma
{
    public TimeSpan BosVaxt() => TimeSpan.Zero;

    public void SicaniTerpet(int piksel)
    {
    }

    public void EkraniOyaqSaxla(bool saxla)
    {
    }

    public bool SistemleBaslayir { get; set; }

    public void YaddasiQaytar()
    {
    }
}
