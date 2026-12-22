using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using SideKod.Platforma;

namespace SideKod.Pencere;

/// <summary>Seçim pəncərəsinin bir sətri. <see cref="Ad"/> varsa iki sətir (ad və mətnin önbaxışı), yoxsa mətnin özü.</summary>
internal sealed record SecimSetri(object Acar, string Metn, string? Ad = null, string? Vaxt = null, bool Kod = false, bool Sancaqli = false);

/// <summary>Seçim pəncərəsinə məlumat verən modul (bufer tarixçəsi, hazır mətnlər).</summary>
internal interface ISecimMenbeyi
{
    string Basliq { get; }

    /// <summary>Aşağıdakı ikinci sətir (məxfilik, saxlanma).</summary>
    string Qeyd { get; }

    IReadOnlyList<SecimSetri> Setirler(string axtar);

    /// <summary>Seçildi: pəncərə bağlanıb, mətn buferə qoyulub əvvəlki proqrama yapışdırılmalıdır.</summary>
    void Sec(SecimSetri setir);

    bool SancaqOlur => false;

    void Sancaqla(SecimSetri setir)
    {
    }

    void Sil(SecimSetri setir);

    /// <summary>Yeni əlavə etmək və düzəltmək olur (ad və mətn).</summary>
    bool YazmaqOlur => false;

    void Saxla(SecimSetri? kohne, string ad, string metn)
    {
    }
}

/// <summary>
/// Qısayolla açılan kiçik seçim pəncərəsi (Ctrl+Alt+V, Ctrl+Alt+H): siçanın olduğu ekranın ortasında, axtarış, siyahı,
/// klaviatura ilə idarə (↑↓, Enter, 1–9, Ctrl+P, Del, F2, Esc). Başqa yerə klikləyəndə bağlanır. Eyni anda biri.
/// </summary>
internal sealed class SecimPenceresi : Window
{
    private const double En = 440;
    private const double Hundurluk = 560;
    private static SecimPenceresi? indiki;

    private readonly ISecimMenbeyi menbe;
    private readonly TextBox axtar = new() { Classes = { "axtar" } };
    private readonly StackPanel siyahi = new() { Spacing = 1 };
    private readonly ScrollViewer surusme = new() { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
    private readonly ContentControl orta = new();
    private readonly DockPanel siyahiYeri = new();
    private readonly TextBlock say = new() { Classes = { "solgun" }, FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
    private List<SecimSetri> setirler = [];
    private int secilen;
    private bool formda;

    private SecimPenceresi(ISecimMenbeyi menbe)
    {
        this.menbe = menbe;
        Title = menbe.Basliq;
        Width = En;
        Height = Hundurluk;
        CanResize = false;
        Topmost = true;
        ShowInTaskbar = false;
        WindowDecorations = WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Background = Reng.Al("Kart");

        var basliq = Ui.Yazi(menbe.Basliq, 14, FontWeight.SemiBold);
        var bas = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto"), ColumnSpacing = 8, Margin = new Thickness(16, 12, 10, 8) };
        Grid.SetColumn(say, 1);
        bas.Children.AddRange([basliq, say]);
        if (menbe.YazmaqOlur)
        {
            var yeni = new Button { Content = Dil.T("yeni"), Classes = { "esas", "kicik" }, [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("yeni") };
            yeni.Click += (_, _) => Forma(null);
            Grid.SetColumn(yeni, 2);
            bas.Children.Add(yeni);
        }

        var bagla = Ui.IkonDuymesi(Ikonlar.Bagla, Dil.T("bagla"), Close, 14);
        Grid.SetColumn(bagla, 3);
        bas.Children.Add(bagla);

        axtar.PlaceholderText = Dil.T("axtarIpucu");
        axtar.Margin = new Thickness(12, 0, 12, 8);
        Avalonia.Automation.AutomationProperties.SetName(axtar, Dil.T("axtar"));
        axtar.TextChanged += (_, _) =>
        {
            secilen = 0;
            Doldur();
        };
        surusme.Content = siyahi;
        DockPanel.SetDock(axtar, Dock.Top);
        siyahiYeri.Children.AddRange([axtar, surusme]);
        surusme.Padding = new Thickness(6, 0);

        var ipucu = Ui.Solgun(Dil.T(menbe.YazmaqOlur ? "hazirIpucu" : "buferIpucu"), 11);
        ipucu.TextWrapping = TextWrapping.Wrap;
        var asagi = new Border
        {
            BorderBrush = Reng.Al("Xett"),
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(16, 8, 16, 10),
            Child = new StackPanel { Spacing = 3, Children = { ipucu, Ui.Solgun(menbe.Qeyd, 11) } },
        };

        var dock = new DockPanel();
        DockPanel.SetDock(bas, Dock.Top);
        DockPanel.SetDock(asagi, Dock.Bottom);
        dock.Children.AddRange([bas, asagi, orta]);
        Content = new Border { BorderBrush = Reng.Al("Xett"), BorderThickness = new Thickness(1), Child = dock };
        SiyahiniGoster();

        AddHandler(KeyDownEvent, Duyme, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        Deactivated += (_, _) =>
        {
            if (!formda)
            {
                Close();
            }
        };
        Opened += (_, _) =>
        {
            IPlatforma.Cari.OneCixart(this);
            Activate();
            axtar.Focus();
        };
        Closed += (_, _) =>
        {
            if (ReferenceEquals(indiki, this))
            {
                indiki = null;
            }
        };
    }

    /// <summary>Pəncərəni açır (açıqdırsa, bağlayır: qısayol ikinci dəfə basılanda).</summary>
    public static void Ac(ISecimMenbeyi menbe, bool yeni = false)
    {
        if (indiki is not null)
        {
            indiki.Close();
            return;
        }

        IPlatforma.Cari.OncekiniYaddaSaxla();
        indiki = new SecimPenceresi(menbe);
        indiki.Yerlesdir();
        indiki.Show();
        if (yeni)
        {
            indiki.Forma(null);
        }
    }

    /// <summary>Siçanın olduğu ekranın ortası (bilinmirsə, əsas ekran).</summary>
    private void Yerlesdir()
    {
        var ekran = IPlatforma.Cari.SicanYeri() is { } yer ? Screens.ScreenFromPoint(yer) : null;
        ekran ??= Screens.Primary;
        if (ekran is null)
        {
            return;
        }

        var sahe = ekran.WorkingArea;
        Position = new PixelPoint(
            sahe.X + (int)((sahe.Width - En * ekran.Scaling) / 2),
            sahe.Y + (int)((sahe.Height - Hundurluk * ekran.Scaling) / 2));
    }

    private void SiyahiniGoster()
    {
        formda = false;
        orta.Content = siyahiYeri;
        Doldur();
        axtar.Focus();
    }

    private void Doldur()
    {
        setirler = [.. menbe.Setirler(axtar.Text ?? string.Empty)];
        secilen = Math.Clamp(secilen, 0, Math.Max(setirler.Count - 1, 0));
        say.Text = Dil.T("saySetir", setirler.Count);
        siyahi.Children.Clear();
        if (setirler.Count == 0)
        {
            siyahi.Children.Add(new TextBlock { Text = Dil.T("tapilmadi"), Classes = { "solgun" }, FontSize = 13, Margin = new Thickness(10, 14) });
            return;
        }

        var sancaqVar = menbe.SancaqOlur && setirler.Any(s => s.Sancaqli);
        for (var i = 0; i < setirler.Count; i++)
        {
            var s = setirler[i];
            if (sancaqVar && i == 0)
            {
                siyahi.Children.Add(Bolme(Dil.T("sancaqlanmis")));
            }
            else if (sancaqVar && !s.Sancaqli && setirler[i - 1].Sancaqli)
            {
                siyahi.Children.Add(Bolme(Dil.T("son")));
            }

            siyahi.Children.Add(Setir(s, i));
        }
    }

    private static TextBlock Bolme(string ad) => new() { Text = ad.ToUpperInvariant(), Classes = { "bolme" }, Margin = new Thickness(10, 8, 0, 4) };

    private Control Setir(SecimSetri s, int i)
    {
        var nomre = Ui.Solgun(i < 9 ? (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty, 11);
        nomre.Width = 16;
        nomre.VerticalAlignment = s.Ad is null ? VerticalAlignment.Center : VerticalAlignment.Top;
        var metn = new TextBlock
        {
            Text = s.Metn.ReplaceLineEndings(" · "),
            FontSize = s.Ad is null ? 13 : 12,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            FontFamily = s.Kod ? new FontFamily("Cascadia Mono, Consolas, Menlo, monospace") : FontFamily.Default,
        };
        if (s.Ad is not null)
        {
            metn.Classes.Add("solgun");
        }

        Control icerik = s.Ad is null ? metn : new StackPanel { Spacing = 1, Children = { new TextBlock { Text = s.Ad, FontSize = 13, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis }, metn } };
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto"), ColumnSpacing = 8 };
        Grid.SetColumn(icerik, 1);
        g.Children.AddRange([nomre, icerik]);
        if (s.Vaxt is not null)
        {
            var vaxt = Ui.Solgun(s.Vaxt, 11);
            vaxt.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(vaxt, 2);
            g.Children.Add(vaxt);
        }

        var duyme = new Button
        {
            Classes = { "setir" },
            Content = g,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            [Avalonia.Automation.AutomationProperties.NameProperty] = s.Ad ?? s.Metn,
        };
        duyme.Classes.Set("secili", i == secilen);
        duyme.Click += (_, _) => Sec(s);

        if (!menbe.SancaqOlur)
        {
            return duyme;
        }

        var ad = Dil.T(s.Sancaqli ? "sancagiCixar" : "sancaqla");
        var sanc = Ui.IkonDuymesi(Ikonlar.Sancaq, ad, () =>
        {
            menbe.Sancaqla(s);
            Doldur();
        }, 13);
        sanc.Opacity = s.Sancaqli ? 1 : 0.45;
        var setir = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        Grid.SetColumn(sanc, 1);
        setir.Children.AddRange([duyme, sanc]);
        return setir;
    }

    private void Sec(SecimSetri s)
    {
        Close();
        menbe.Sec(s);
    }

    private void Duyme(object? gonderen, KeyEventArgs e)
    {
        if (formda)
        {
            if (e.Key == Key.Escape)
            {
                SiyahiniGoster();
                e.Handled = true;
            }

            return;
        }

        var bosdur = string.IsNullOrEmpty(axtar.Text);
        var reqem = e.Key is >= Key.D1 and <= Key.D9 ? e.Key - Key.D1 : e.Key is >= Key.NumPad1 and <= Key.NumPad9 ? e.Key - Key.NumPad1 : -1;
        var indiki = setirler.Count > 0 ? setirler[Math.Clamp(secilen, 0, setirler.Count - 1)] : null;
        switch (e.Key)
        {
            case Key.Escape:
                Close();
                break;
            case Key.Down:
            case Key.Up:
                if (setirler.Count > 0)
                {
                    secilen = (secilen + (e.Key == Key.Down ? 1 : -1) + setirler.Count) % setirler.Count;
                    Doldur();
                    if (siyahi.Children.OfType<Control>().SelectMany(Duymeler).FirstOrDefault(b => b.Classes.Contains("secili")) is { } b)
                    {
                        b.BringIntoView();
                    }
                }

                break;
            case Key.Enter when indiki is not null:
                Sec(indiki);
                break;
            case Key.Delete when indiki is not null && (bosdur || e.KeyModifiers.HasFlag(KeyModifiers.Shift)):
                menbe.Sil(indiki);
                Doldur();
                break;
            case Key.P when indiki is not null && menbe.SancaqOlur && e.KeyModifiers.HasFlag(KeyModifiers.Control):
                menbe.Sancaqla(indiki);
                Doldur();
                break;
            case Key.F2 when indiki is not null && menbe.YazmaqOlur:
                Forma(indiki);
                break;
            default:
                if (reqem >= 0 && bosdur && e.KeyModifiers == KeyModifiers.None && reqem < setirler.Count)
                {
                    Sec(setirler[reqem]);
                    break;
                }

                return;
        }

        e.Handled = true;
    }

    private static IEnumerable<Button> Duymeler(Control c) => c switch
    {
        Button b => [b],
        Panel p => p.Children.OfType<Button>(),
        _ => [],
    };

    /// <summary>Yeni mətn və ya düzəliş: ad, mətn, "Ləğv et" və "Saxla".</summary>
    private void Forma(SecimSetri? kohne)
    {
        formda = true;
        var ad = new TextBox { Text = kohne?.Ad ?? string.Empty, PlaceholderText = Dil.T("adIpucu") };
        var metn = new TextBox { Text = kohne?.Metn ?? string.Empty, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 200, PlaceholderText = Dil.T("metnIpucu") };
        Avalonia.Automation.AutomationProperties.SetName(ad, Dil.T("ad"));
        Avalonia.Automation.AutomationProperties.SetName(metn, Dil.T("metn"));
        var xeta = Ui.Solgun(string.Empty, 12);
        var legv = new Button { Content = Dil.T("legv"), Classes = { "adi", "boyuk" }, [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("legv") };
        legv.Click += (_, _) => SiyahiniGoster();
        var saxla = new Button { Content = Dil.T("saxla"), Classes = { "esas" }, [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("saxla") };
        saxla.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(ad.Text) || string.IsNullOrWhiteSpace(metn.Text))
            {
                xeta.Text = Dil.T("adMetnLazim");
                return;
            }

            menbe.Saxla(kohne, ad.Text.Trim(), metn.Text);
            SiyahiniGoster();
        };
        var duymeler = Ui.Setir(8, legv, saxla);
        duymeler.HorizontalAlignment = HorizontalAlignment.Right;
        orta.Content = new StackPanel
        {
            Spacing = 10,
            Margin = new Thickness(16, 4, 16, 12),
            Children =
            {
                Ui.Solgun(Dil.T("adBasliq"), 12), ad,
                Ui.Solgun(Dil.T("metn"), 12), metn,
                xeta, duymeler,
            },
        };
        ad.Focus();
    }
}
