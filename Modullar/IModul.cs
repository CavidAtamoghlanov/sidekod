namespace SideKod.Modullar;

/// <summary>
/// SideKod-un bir işi. Pəncərələr, panel və menyu hər modulu eyni cür göstərir: ikon, ad, izah, vəziyyət, göstəricilər,
/// açar (başlat/dayandır) və modulun öz seçimləri. Mətnlər indiki dildədir (<see cref="Dil"/>), hər oxunuşda təzə.
/// Yeni iş: bu interfeysi yazan sinif, sonra <c>App.Modullar</c>-a əlavə (<c>docs/yeni-modul.md</c>).
/// </summary>
internal interface IModul : IDisposable
{
    /// <summary>Qısa ad (menyuda və başlıqda).</summary>
    string Ad { get; }

    /// <summary>İkonun cizgisi: <c>Pencere/Ikonlar.cs</c>-də.</summary>
    string Ikon { get; }

    /// <summary>Bir-iki cümlə: nə edir.</summary>
    string Izah { get; }

    bool Isleyir { get; }

    /// <summary>İndiki halın bir sətri, məs. "Kompüter boşdur: oyaq saxlanılır".</summary>
    string Veziyyet { get; }

    /// <summary>Kiçik kafellər: ad və dəyər, məs. ("Son tərpənmə", "13:05").</summary>
    IReadOnlyList<(string Ad, string Deyer)> Gostericiler { get; }

    /// <summary>Modulun öz ayarları (modulun səhifəsində seqment kimi görünür).</summary>
    IReadOnlyList<ModulSecimi> Secimler { get; }

    /// <summary>Açar (başlat/dayandır) var. Yoxdursa modul həmişə işləyir, kartda açarın yerinə <see cref="Duymeler"/>.</summary>
    bool AcarVar => true;

    /// <summary>Kartın başlığındakı kiçik ikon düymələri (açar olmayanda).</summary>
    IReadOnlyList<ModulDuymesi> Duymeler => [];

    /// <summary>
    /// Kartın içi: modulun öz idarələri. <paramref name="panelde"/>: kənar panelinin kartı (yığcam), yoxsa böyük pəncərənin səhifəsi.
    /// Hər çağırışda təzə idarələr; yoxdursa <c>null</c>.
    /// </summary>
    Avalonia.Controls.Control? Mezmun(bool panelde) => null;

    /// <summary>Ümumi qısayol Ctrl+Alt+hərf (Mac-də ⌃⌥); söndürülübsə və ya yoxdursa <c>null</c>.</summary>
    ModulQisayolu? Qisayol => null;

    void Baslat();

    void Dayandir();

    /// <summary>Vəziyyət və ya göstəricilər dəyişəndə (UI axınında); heç nə dəyişməyibsə verilmir.</summary>
    event EventHandler? Deyisdi;
}

/// <summary>Modulun bir ayarı: variantlardan biri seçilir.</summary>
internal sealed record ModulSecimi(string Ad, string Izah, IReadOnlyList<(string Kod, string Ad)> Variantlar, string Indiki, Action<string> Sec);

/// <summary>Kartın başlığında ikon düyməsi: cizgi (<c>Pencere/Ikonlar.cs</c>), ad (ipucu), iş.</summary>
internal sealed record ModulDuymesi(string Ikon, string Ad, Action Is);

/// <summary>Modulun ümumi qısayolu: Ctrl+Alt+<see cref="Herf"/>.</summary>
internal sealed record ModulQisayolu(char Herf, Action Basildi);
