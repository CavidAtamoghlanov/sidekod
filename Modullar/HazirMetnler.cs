using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using SideKod.Pencere;
using SideKod.Platforma;

namespace SideKod.Modullar;

/// <summary>
/// Hazır mətnlər: tez-tez yazılan mətnlər (VÖEN, hesab, imza, standart cavab, SQL) <c>hazir.json</c>-da. Paneldə adı ilə düymə:
/// klik buferə köçürür. Ctrl+Alt+H seçim pəncərəsini açır: seçilən əvvəlki proqrama yapışır; orada əlavə et, F2 düzəlt, Del sil.
/// </summary>
internal sealed class HazirMetnler : IModul, ISecimMenbeyi
{
    private const string QisayolAcari = "HazirMetnler.Qisayol";
    private const string Fayl = "hazir.json";

    private readonly List<Metn> metnler;

    public HazirMetnler() => metnler = Oxu();

    public string Ad => Dil.T("hmAd");

    public string Ikon => Ikonlar.Mesaj;

    public string Izah => Dil.T("hmIzah");

    public bool Isleyir => true;

    public bool AcarVar => false;

    public string Veziyyet => Dil.T("hmSay", metnler.Count);

    public IReadOnlyList<(string Ad, string Deyer)> Gostericiler => [];

    public IReadOnlyList<ModulSecimi> Secimler => [QisayolSecimi.Yarat(QisayolAcari, 'H')];

    public IReadOnlyList<ModulDuymesi> Duymeler => [new(Ikonlar.Elave, Dil.T("yeni"), () => SecimPenceresi.Ac(this, yeni: true))];

    public ModulQisayolu? Qisayol => Ayarlar.Oxu(QisayolAcari, true) ? new('H', () => SecimPenceresi.Ac(this)) : null;

    public event EventHandler? Deyisdi;

    // ----- Seçim pəncərəsi -----
    public string Basliq => Ad;

    public string Qeyd => Dil.T("hmQeyd");

    public bool YazmaqOlur => true;

    public IReadOnlyList<SecimSetri> Setirler(string axtar) =>
        [.. metnler
            .Where(m => axtar.Length == 0 || m.Ad.Contains(axtar, StringComparison.CurrentCultureIgnoreCase) || m.Yazi.Contains(axtar, StringComparison.CurrentCultureIgnoreCase))
            .Select(m => new SecimSetri(m, m.Yazi, m.Ad))];

    public void Sec(SecimSetri setir) => _ = YapisdirAsync(((Metn)setir.Acar).Yazi);

    public void Sil(SecimSetri setir)
    {
        metnler.Remove((Metn)setir.Acar);
        Yaz();
    }

    public void Saxla(SecimSetri? kohne, string ad, string metn)
    {
        var yeni = new Metn(ad, metn);
        var yer = kohne is null ? -1 : metnler.IndexOf((Metn)kohne.Acar);
        if (yer >= 0)
        {
            metnler[yer] = yeni;
        }
        else
        {
            metnler.Add(yeni);
        }

        Yaz();
    }

    // ----- Kart -----
    public Control? Mezmun(bool panelde)
    {
        var xeber = Ui.Solgun(string.Empty, 11);
        xeber.IsVisible = false;
        var yer = new StackPanel { Spacing = 6 };
        if (metnler.Count == 0)
        {
            yer.Children.Add(Ui.Solgun(Dil.T("hmBos"), 12));
        }
        else
        {
            var setka = new UniformGrid { Columns = panelde ? 2 : 3, ColumnSpacing = 6, RowSpacing = 6 };
            foreach (var m in metnler.Take(panelde ? 6 : 30))
            {
                var d = new Button
                {
                    Classes = { "adi" },
                    Content = new TextBlock { Text = m.Ad, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis },
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
                    [ToolTip.TipProperty] = m.Yazi,
                    [Avalonia.Automation.AutomationProperties.NameProperty] = m.Ad,
                };
                d.Click += (_, _) =>
                {
                    _ = Ui.BuferYazAsync(m.Yazi);
                    Ui.Xeber(xeber, Dil.T("kocurulduAd", m.Ad));
                };
                setka.Children.Add(d);
            }

            yer.Children.Add(setka);
        }

        yer.Children.Add(xeber);
        yer.Children.Add(Ui.GenisDuyme(Dil.T("hmHamisi"), () => SecimPenceresi.Ac(this)));
        return yer;
    }

    public void Baslat()
    {
    }

    public void Dayandir()
    {
    }

    public void Dispose()
    {
    }

    private static async Task YapisdirAsync(string metn)
    {
        await Ui.BuferYazAsync(metn);
        await IPlatforma.Cari.YapisdirAsync();
    }

    private static List<Metn> Oxu()
    {
        try
        {
            return Ayarlar.FaylOxu(Fayl) is { } json ? JsonSerializer.Deserialize<List<Metn>>(json) ?? [] : [];
        }
        catch (JsonException xeta)
        {
            Jurnal.Yaz(xeta);
            return [];
        }
    }

    private void Yaz()
    {
        Ayarlar.FaylYaz(Fayl, JsonSerializer.Serialize(metnler, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
        Deyisdi?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Bir hazır mətn: kartdakı ad və buferə düşən yazı.</summary>
    internal sealed record class Metn(string Ad, string Yazi)
    {
        public bool Equals(Metn? diger) => ReferenceEquals(this, diger);

        public override int GetHashCode() => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);
    }
}
