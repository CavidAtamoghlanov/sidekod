using System.Globalization;
using Avalonia.Threading;
using SideKod.Platforma;

namespace SideKod.Modullar;

/// <summary>
/// Kompüter seçilmiş müddət boşdursa (nə siçan, nə klaviatura; standart 1 dəqiqə), siçanı 20 piksel sola aparıb yerinə qaytarır,
/// ekran kilidə düşmür. macOS-da üstəlik sistemdən ekranı söndürməməyi istəyir (<see cref="IPlatforma.EkraniOyaqSaxla"/>).
/// Yoxlama 10 saniyədən bir. Son tərpənmənin vaxtı və günün sayı yadda qalır.
/// </summary>
internal sealed class EkranOyaq : IModul
{
    private const int Piksel = 20;
    private const string HalAcari = "EkranOyaq";
    private const string BosAcari = "EkranOyaq.BosSaniye";
    private const string SonAcari = "EkranOyaq.Son";
    private const string SayAcari = "EkranOyaq.BuGun";

    /// <summary>Boşluq müddətinin variantları (saniyə) və adlarının açarları.</summary>
    private static readonly (int Saniye, string Acar)[] Muddetler = [(30, "san30"), (60, "deq1"), (120, "deq2"), (300, "deq5")];

    private readonly IPlatforma platforma = IPlatforma.Cari;
    private readonly DispatcherTimer saat = new() { Interval = TimeSpan.FromSeconds(10) };
    private DateTime? son;
    private int buGun;
    private bool bosdur;

    public EkranOyaq()
    {
        if (DateTime.TryParse(Ayarlar.OxuMetn(SonAcari), CultureInfo.InvariantCulture, DateTimeStyles.None, out var vaxt))
        {
            son = vaxt;
            buGun = vaxt.Date == DateTime.Today ? Ayarlar.OxuEded(SayAcari, 0) : 0;
        }

        saat.Tick += (_, _) => Yoxla();
        if (Ayarlar.Oxu(HalAcari, true))
        {
            saat.Start();
            platforma.EkraniOyaqSaxla(true);
        }
    }

    public string Ad => Dil.T("eoAd");

    public string Ikon => Pencere.Ikonlar.Monitor;

    public string Izah => Dil.T("eoIzah", MuddetAdi(BosSaniye));

    public bool Isleyir => saat.IsEnabled;

    public string Veziyyet => Dil.T(!Isleyir ? "eoSondurulub" : bosdur ? "eoBos" : "eoIslenir");

    public IReadOnlyList<(string Ad, string Deyer)> Gostericiler
    {
        get
        {
            var sonYazi = son is { } vaxt
                ? (vaxt.Date == DateTime.Today ? $"{vaxt:HH:mm}" : vaxt.ToString("dd.MM HH:mm", CultureInfo.InvariantCulture))
                : "—";
            var say = son?.Date == DateTime.Today ? buGun : 0;
            return [(Dil.T("eoSon"), sonYazi), (Dil.T("eoBuGun"), Dil.T("eoDefe", say))];
        }
    }

    public IReadOnlyList<ModulSecimi> Secimler =>
    [
        new(Dil.T("eoBosluq"), Dil.T("eoBosluqIzah"),
            [.. Muddetler.Select(m => (m.Saniye.ToString(CultureInfo.InvariantCulture), Dil.T(m.Acar)))],
            BosSaniye.ToString(CultureInfo.InvariantCulture),
            kod =>
            {
                Ayarlar.YazEded(BosAcari, int.Parse(kod, CultureInfo.InvariantCulture));
                Deyisdi?.Invoke(this, EventArgs.Empty);
            }),
    ];

    public event EventHandler? Deyisdi;

    private static int BosSaniye
    {
        get
        {
            var s = Ayarlar.OxuEded(BosAcari, 60);
            return Muddetler.Any(m => m.Saniye == s) ? s : 60;
        }
    }

    public void Baslat() => Qoy(true);

    public void Dayandir() => Qoy(false);

    public void Dispose()
    {
        saat.Stop();
        platforma.EkraniOyaqSaxla(false);
    }

    private static string MuddetAdi(int saniye) => Dil.T(Muddetler.First(m => m.Saniye == saniye).Acar);

    private void Qoy(bool isleyir)
    {
        saat.IsEnabled = isleyir;
        platforma.EkraniOyaqSaxla(isleyir);
        Ayarlar.Yaz(HalAcari, isleyir);
        bosdur = false;
        Deyisdi?.Invoke(this, EventArgs.Empty);
    }

    private void Yoxla()
    {
        var bos = platforma.BosVaxt() >= TimeSpan.FromSeconds(BosSaniye);
        if (bos)
        {
            platforma.SicaniTerpet(Piksel);
            var indi = DateTime.Now;
            buGun = son?.Date == indi.Date ? buGun + 1 : 1;
            son = indi;
            Ayarlar.YazMetn(SonAcari, indi.ToString("s", CultureInfo.InvariantCulture));
            Ayarlar.YazEded(SayAcari, buGun);
            bosdur = true;
            Deyisdi?.Invoke(this, EventArgs.Empty);
            return;
        }

        // Göstəricilər yalnız tərpənmədə dəyişir: hal dəyişməyibsə, pəncərələr boş yerə yenidən çəkilmir.
        if (bosdur)
        {
            bosdur = false;
            Deyisdi?.Invoke(this, EventArgs.Empty);
        }
    }
}
