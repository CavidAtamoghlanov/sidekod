using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using SideKod.Pencere;

namespace SideKod.Modullar;

/// <summary>
/// Tez qeyd: paneldə kiçik yazı sahəsi (nömrə, müvəqqəti fikir). Yazılan özü saxlanır (yazmağı dayandırandan 1 san sonra və
/// sahədən çıxanda) <c>qeyd.txt</c>-yə. Ctrl+Alt+N paneli açır, kursor qeyddə. Açarı yoxdur: həmişə işləyir.
/// </summary>
internal sealed class TezQeyd : IModul
{
    private const string Fayl = "qeyd.txt";
    private const string QisayolAcari = "TezQeyd.Qisayol";

    private readonly DispatcherTimer saxla = new() { Interval = TimeSpan.FromSeconds(1) };
    private string metn;
    private TextBox? son;

    public TezQeyd()
    {
        metn = Ayarlar.FaylOxu(Fayl) ?? string.Empty;
        saxla.Tick += (_, _) => Saxla();
    }

    public string Ad => Dil.T("tqAd");

    public string Ikon => Ikonlar.Qeyd;

    public string Izah => Dil.T("tqIzah");

    public bool Isleyir => true;

    public bool AcarVar => false;

    public string Veziyyet => Dil.T("tqVeziyyet");

    public IReadOnlyList<(string Ad, string Deyer)> Gostericiler => [];

    public IReadOnlyList<ModulSecimi> Secimler => [QisayolSecimi.Yarat(QisayolAcari, 'N')];

    public IReadOnlyList<ModulDuymesi> Duymeler =>
    [
        new(Ikonlar.Kopyala, Dil.T("tqKopyala"), () => _ = Ui.BuferYazAsync(metn)),
        new(Ikonlar.Sil, Dil.T("tqTemizle"), () => Tesdiq.Sor(Dil.T("tqTemizleSual"), Dil.T("tqTemizleMetn"), TopLevel.GetTopLevel(son) as Window,
            new Secim(Dil.T("tqTemizle"), "tehluke", Temizle))),
    ];

    public ModulQisayolu? Qisayol => Ayarlar.Oxu(QisayolAcari, true)
        ? new('N', () =>
        {
            App.Cari.ModuluGoster(this);
            Dispatcher.UIThread.Post(() =>
            {
                son?.Focus();
                son?.SelectAll();
            }, DispatcherPriority.Input);
        })
        : null;

    public event EventHandler? Deyisdi;

    public Control? Mezmun(bool panelde)
    {
        var qutu = new TextBox
        {
            Text = metn,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            Height = panelde ? 140 : 320,
            PlaceholderText = Dil.T("tqIpucu"),
            FontSize = 13,
            [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("tqAd"),
        };
        qutu.TextChanged += (_, _) =>
        {
            metn = qutu.Text ?? string.Empty;
            saxla.Stop();
            saxla.Start();
        };
        qutu.LostFocus += (_, _) => Saxla();
        son = qutu;
        return new StackPanel { Spacing = 6, Children = { qutu, Ui.Solgun(Dil.T("tqQisayol"), 11) } };
    }

    public void Baslat()
    {
    }

    public void Dayandir()
    {
    }

    public void Dispose() => Saxla();

    private void Saxla()
    {
        saxla.Stop();
        if (Ayarlar.FaylOxu(Fayl) != metn)
        {
            Ayarlar.FaylYaz(Fayl, metn);
        }
    }

    private void Temizle()
    {
        metn = string.Empty;
        Saxla();
        Deyisdi?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>Modulun qısayolunu söndürüb-yandırmaq üçün ortaq seçim (dəyişəndə qısayollar təzədən qurulur).</summary>
internal static class QisayolSecimi
{
    public static ModulSecimi Yarat(string acar, char herf) => new(
        Dil.T("qisayolSecim", herf),
        Dil.T("qisayolSecimIzah"),
        [("1", Dil.T("acik")), ("0", Dil.T("bagli"))],
        Ayarlar.Oxu(acar, true) ? "1" : "0",
        kod =>
        {
            Ayarlar.Yaz(acar, kod == "1");
            App.Cari.QisayoluQur();
        });
}
