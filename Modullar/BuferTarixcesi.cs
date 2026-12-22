using System.Globalization;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using SideKod.Pencere;
using SideKod.Platforma;

namespace SideKod.Modullar;

/// <summary>
/// Bufer tarixçəsi: kopyalanan mətnlər (yalnız mətn). Son 30-u yalnız yaddaşda (çıxanda silinir), sancaqlananlar <c>bufer.json</c>-da.
/// Parol menecerlərinin gizli kopyaları yazılmır. Windows buferin dəyişdiyini özü xəbər verir; Mac-də saniyədə bir baxış.
/// Ctrl+Alt+V seçim pəncərəsini açır: seçilən mətn əvvəlki proqrama yapışır.
/// </summary>
internal sealed class BuferTarixcesi : IModul, ISecimMenbeyi
{
    private const string HalAcari = "BuferTarixcesi";
    private const string QisayolAcari = "BuferTarixcesi.Qisayol";
    private const string Fayl = "bufer.json";
    private const int EnCox = 30;
    private const int EnUzun = 100_000;

    private readonly List<Kopya> son = [];
    private readonly List<Kopya> sancaqlar;
    private bool isleyir;

    public BuferTarixcesi()
    {
        sancaqlar = Oxu();
        isleyir = Ayarlar.Oxu(HalAcari, true);
        // Mesaj pəncərəsi App-də modullardan sonra qurulur: izləmə növbəti addımda başlayır.
        Dispatcher.UIThread.Post(() =>
        {
            if (isleyir)
            {
                IPlatforma.Cari.BuferIzle(BuferDeyisdi);
            }
        });
    }

    public string Ad => Dil.T("bfAd");

    public string Ikon => Ikonlar.Bufer;

    public string Izah => Dil.T("bfIzah");

    public bool Isleyir => isleyir;

    public string Veziyyet => isleyir ? Dil.T("bfYazir", son.Count + sancaqlar.Count) : Dil.T("bfDayanib");

    public IReadOnlyList<(string Ad, string Deyer)> Gostericiler => [];

    public IReadOnlyList<ModulSecimi> Secimler => [QisayolSecimi.Yarat(QisayolAcari, 'V')];

    public ModulQisayolu? Qisayol => Ayarlar.Oxu(QisayolAcari, true) ? new('V', () => SecimPenceresi.Ac(this)) : null;

    public event EventHandler? Deyisdi;

    // ----- Seçim pəncərəsi -----
    public string Basliq => Ad;

    public string Qeyd => Dil.T("bfQeyd");

    public bool SancaqOlur => true;

    public IReadOnlyList<SecimSetri> Setirler(string axtar) =>
        [.. sancaqlar.Concat(son)
            .Where(q => axtar.Length == 0 || q.Metn.Contains(axtar, StringComparison.CurrentCultureIgnoreCase))
            .Select(q => new SecimSetri(q, q.Metn, Vaxt: Vaxt(q.Zaman), Kod: Koddur(q.Metn), Sancaqli: sancaqlar.Contains(q)))];

    public void Sec(SecimSetri setir) => _ = YapisdirAsync(((Kopya)setir.Acar).Metn);

    public void Sancaqla(SecimSetri setir)
    {
        var q = (Kopya)setir.Acar;
        if (sancaqlar.Remove(q))
        {
            son.Insert(0, q);
        }
        else
        {
            son.Remove(q);
            sancaqlar.Insert(0, q);
        }

        Yaz();
        Deyisdi?.Invoke(this, EventArgs.Empty);
    }

    public void Sil(SecimSetri setir)
    {
        var q = (Kopya)setir.Acar;
        if (sancaqlar.Remove(q))
        {
            Yaz();
        }

        son.Remove(q);
        Deyisdi?.Invoke(this, EventArgs.Empty);
    }

    // ----- Kart -----
    public Control? Mezmun(bool panelde)
    {
        var xeber = Ui.Solgun(string.Empty, 11);
        xeber.IsVisible = false;
        var yer = new StackPanel { Spacing = 2 };
        foreach (var q in sancaqlar.Concat(son).Take(panelde ? 3 : 10))
        {
            var setir = Ui.SiyahiSetri((sancaqlar.Contains(q) ? "● " : string.Empty) + q.Metn, Vaxt(q.Zaman), () =>
            {
                _ = Ui.BuferYazAsync(q.Metn);
                Ui.Xeber(xeber, Dil.T("kocuruldu"));
            }, Koddur(q.Metn));
            yer.Children.Add(setir);
        }

        if (yer.Children.Count == 0)
        {
            yer.Children.Add(Ui.Solgun(Dil.T("bfBos"), 12));
        }

        yer.Children.Add(xeber);
        var hamisi = Ui.GenisDuyme(Dil.T("bfHamisi", son.Count + sancaqlar.Count), () => SecimPenceresi.Ac(this));
        hamisi.Margin = new Avalonia.Thickness(0, 4, 0, 0);
        yer.Children.Add(hamisi);
        return yer;
    }

    public void Baslat() => Qoy(true);

    public void Dayandir() => Qoy(false);

    public void Dispose() => IPlatforma.Cari.BuferIzle(null);

    private void Qoy(bool ac)
    {
        isleyir = ac;
        Ayarlar.Yaz(HalAcari, ac);
        IPlatforma.Cari.BuferIzle(ac ? BuferDeyisdi : null);
        Deyisdi?.Invoke(this, EventArgs.Empty);
    }

    private async void BuferDeyisdi(bool gizli)
    {
        if (gizli || !isleyir || App.Cari.Bufer is not { } bufer)
        {
            return;
        }

        string? metn;
        try
        {
            metn = await bufer.TryGetTextAsync();
        }
        catch (Exception xeta)
        {
            // Bufer başqa proqramda açıq qala bilər: bu kopya buraxılır.
            Jurnal.Yaz(xeta);
            return;
        }

        if (string.IsNullOrWhiteSpace(metn) || metn.Length > EnUzun || sancaqlar.Any(q => q.Metn == metn))
        {
            return;
        }

        son.RemoveAll(q => q.Metn == metn);
        son.Insert(0, new Kopya(metn, DateTime.Now));
        if (son.Count > EnCox)
        {
            son.RemoveRange(EnCox, son.Count - EnCox);
        }

        Deyisdi?.Invoke(this, EventArgs.Empty);
    }

    private static async Task YapisdirAsync(string metn)
    {
        await Ui.BuferYazAsync(metn);
        await IPlatforma.Cari.YapisdirAsync();
    }

    internal static string Vaxt(DateTime zaman) => zaman.Date == DateTime.Today
        ? zaman.ToString("HH:mm", CultureInfo.InvariantCulture)
        : zaman.ToString("dd.MM", CultureInfo.InvariantCulture);

    /// <summary>Kod, yol, komanda kimi görünür: eni bərabər şriftlə göstərilir.</summary>
    private static bool Koddur(string metn) => metn.IndexOfAny(['\\', '{', '}', ';', '$', '=', '<']) >= 0 && !metn.Contains(". ", StringComparison.Ordinal);

    private static List<Kopya> Oxu()
    {
        try
        {
            return Ayarlar.FaylOxu(Fayl) is { } json ? JsonSerializer.Deserialize<List<Kopya>>(json) ?? [] : [];
        }
        catch (JsonException xeta)
        {
            Jurnal.Yaz(xeta);
            return [];
        }
    }

    private void Yaz() => Ayarlar.FaylYaz(Fayl, JsonSerializer.Serialize(sancaqlar));

    /// <summary>Bir kopya: mətn və zaman (sinif: eyni mətn iki dəfə ola bilməz, amma obyekt kimi müqayisə olunur).</summary>
    internal sealed record class Kopya(string Metn, DateTime Zaman)
    {
        public bool Equals(Kopya? diger) => ReferenceEquals(this, diger);

        public override int GetHashCode() => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);
    }
}
