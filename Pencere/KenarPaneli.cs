using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using SideKod.Modullar;
using SideKod.Platforma;

namespace SideKod.Pencere;

/// <summary>Kənar panelinin ekranın hansı kənarında durduğu (yuxarı və aşağı sonra).</summary>
internal enum Teref
{
    Sol,
    Sag,
}

/// <summary>
/// Kənar paneli (<c>docs/dizayn.md</c>, "Kənar paneli"). İki pəncərə: nazik <see cref="XettPenceresi"/> (seçilmiş ekranın kənarı boyunca,
/// iş sahəsinin yuxarısından tapşırıq panelinə qədər; rəngi vəziyyəti göstərir; siçan gələndə qalınlaşıb parıldayır) və bu pəncərə:
/// üzən panel (kənardan, yuxarıdan, aşağıdan 8 px içəridə, yuvarlaq künclər, kölgə). Panel pəncərəsi ölçüsünü heç dəyişmir: bağlıyken
/// gizlidir, açılanda kənardan sürüşüb gəlir. Açılma: siçan gələndə (standart), kliklə və ya həmişə açıq. Sancaq və Ctrl+Alt+K
/// açıq saxlayır, Esc bağlayır. Tam ekranlı proqram önə çıxanda xətt gizlənir (ayarla). Fokus oğurlamır.
/// </summary>
internal sealed class KenarPaneli : Window
{
    /// <summary>Ekranın sırası (<c>Screens.All</c>-da); -1 əsas ekran.</summary>
    public const string EkranAcari = "Kenar.Ekran";
    public const string TerefAcari = "Kenar.Teref";
    /// <summary><c>Ustunde</c> (siçan gələndə), <c>Klik</c> və ya <c>Acik</c> (həmişə açıq).</summary>
    public const string AcilmaAcari = "Kenar.Acilma";
    /// <summary><c>Veziyyet</c> (yaşıl/qırmızı) və ya <c>Goy</c>.</summary>
    public const string RengAcari = "Kenar.Reng";
    public const string EnAcari = "Kenar.En";
    public const string TamEkranAcari = "Kenar.TamEkran";
    public const string QisayolAcari = "Kenar.Qisayol";

    /// <summary>0.7-nin açarı: <c>false</c> "həmişə açıq" idi.</summary>
    private const string KohneGizlenirAcari = "Kenar.Gizlenir";

    public const int EnStandart = 320;
    public const int EnAz = 280;
    public const int EnCox = 420;

    /// <summary>Panel kənardan, yuxarıdan və aşağıdan bu qədər içəridə "üzür"; iç tərəfdə kölgəyə yer.</summary>
    private const double Bosluq = 8;
    private const double KolgeYeri = 28;
    private static readonly TimeSpan AcilmaGecikmesi = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan Kecid = TimeSpan.FromMilliseconds(200);
    private static readonly TimeSpan BaglanmaGecikmesi = TimeSpan.FromMilliseconds(400);
    private static readonly TimeSpan TamEkranYoxlamasi = TimeSpan.FromSeconds(2);
    /// <summary>Sürüşmə əyrisi: sürətli başlayır, yumşaq dayanır (cubic-bezier(.2,.8,.2,1)).</summary>
    internal static readonly Easing Eyri = new SplineEasing(0.2, 0.8, 0.2, 1);

    private readonly IReadOnlyList<IModul> modullar;
    private readonly Action boyut;
    private readonly Action ayarlar;
    private readonly Action cix;
    private readonly XettPenceresi xett;
    private readonly Border panel = new();
    private readonly TranslateTransform surus = new();
    private readonly DispatcherTimer bagla = new() { Interval = Kecid };
    private StackPanel kartlar = new();
    private readonly Dictionary<IModul, ContentControl> kartYerleri = [];
    private TextBlock xulase = new();
    private Avalonia.Controls.Shapes.Ellipse noqte = new();
    private readonly DispatcherTimer gecikme = new();
    private readonly DispatcherTimer tamEkran = new() { Interval = TamEkranYoxlamasi };
    private Button sancaqDuymesi = new();
    private bool acilsin;
    private bool acik;
    private bool sancaq;
    private bool aktiv;

    public KenarPaneli(IReadOnlyList<IModul> modullar, Action boyut, Action ayarlar, Action cix)
    {
        this.modullar = modullar;
        this.boyut = boyut;
        this.ayarlar = ayarlar;
        this.cix = cix;
        Title = Program.Ad;
        Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://SideKod/sidekod.ico")));
        CanResize = false;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        WindowDecorations = WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        // Şəffaf pəncərə: panel kənardan sürüşüb gəlir, kölgəsi arxadakı proqramın üstünə düşür.
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        Background = Brushes.Transparent;
        panel.RenderTransform = surus;
        panel.Opacity = 0;
        panel.CornerRadius = new CornerRadius(14);
        panel.BorderThickness = new Thickness(1);
        panel.Transitions = [new DoubleTransition { Property = OpacityProperty, Duration = Kecid, Easing = Eyri }];
        surus.Transitions = [new DoubleTransition { Property = TranslateTransform.XProperty, Duration = Kecid, Easing = Eyri }];
        bagla.Tick += (_, _) =>
        {
            bagla.Stop();
            if (!acik)
            {
                Hide();
                IPlatforma.Cari.YaddasiQaytar();
            }
        };
        Content = panel;

        xett = new XettPenceresi();
        xett.PointerEntered += (_, _) =>
        {
            xett.Vurgula(true);
            if (Acilma == "Ustunde" || acik)
            {
                Planla(true);
            }
        };
        xett.PointerExited += (_, _) =>
        {
            xett.Vurgula(false);
            Planla(false);
        };
        xett.PointerPressed += (_, _) =>
        {
            if (Acilma == "Klik")
            {
                Gorunusu(true);
            }
        };

        if (Ayarlar.OxuMetn(AcilmaAcari) is null && !Ayarlar.Oxu(KohneGizlenirAcari, true))
        {
            Ayarlar.YazMetn(AcilmaAcari, "Acik");
        }

        foreach (var modul in modullar)
        {
            // Yalnız dəyişən modulun kartı təzələnir: başqa kartda yazılan (qeyd) itmir.
            // Kart klik bitəndən sonra təzələnir: açar basılı ikən silinsə, siçan paneldən çıxmış sayılırdı (panel bağlanıb-açılırdı).
            modul.Deyisdi += (_, _) => Dispatcher.UIThread.Post(() =>
            {
                XulaseniYenile();
                if (kartYerleri.TryGetValue(modul, out var yer))
                {
                    yer.Content = Kart(modul, true);
                }
            }, DispatcherPriority.Background);
        }

        gecikme.Tick += (_, _) =>
        {
            gecikme.Stop();
            if (acilsin == SicanIcindedir())
            {
                Gorunusu(acilsin);
            }
        };
        tamEkran.Tick += (_, _) => TamEkraniYoxla();
        PointerEntered += (_, _) => Planla(true);
        PointerExited += (_, _) => Planla(false);
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && Acilma != "Acik")
            {
                sancaq = false;
                Gorunusu(false);
            }
        };

        Qur();
    }

    /// <summary>Panel açıqdır və görünür (bildiriş lazım deyil).</summary>
    public bool Acikdir => IsVisible && acik;

    /// <summary>Kənar görünüşü işləyir (xətt ekrandadır).</summary>
    public bool Aktivdir => aktiv;

    private static string Acilma => Ayarlar.OxuMetn(AcilmaAcari) is "Klik" or "Acik" ? Ayarlar.OxuMetn(AcilmaAcari)! : "Ustunde";

    internal static Teref Teref => Ayarlar.OxuMetn(TerefAcari) == nameof(Teref.Sol) ? Teref.Sol : Teref.Sag;

    private static double PanelEni => Math.Clamp(Ayarlar.OxuEded(EnAcari, EnStandart), EnAz, EnCox);

    /// <summary>Kənar görünüşünü başladır: xətt (və rejim "həmişə açıq"dırsa, panel).</summary>
    public void Goster()
    {
        aktiv = true;
        Yerlesdir();
        xett.Yerlesdir();
        xett.Show();
        tamEkran.Start();
        Gorunusu(Acilma == "Acik" || sancaq);
    }

    /// <summary>Xətti və paneli gizlədir; <see cref="Goster"/>-ə qədər geri gəlmir.</summary>
    public void Gizlet()
    {
        aktiv = false;
        tamEkran.Stop();
        sancaq = false;
        acik = false;
        bagla.Stop();
        Hide();
        xett.Hide();
    }

    /// <summary>Paneli açıb sancaqlayır və fokusu alır (modulun qısayolu: məs. Ctrl+Alt+N qeydə yazmaq üçün).</summary>
    public void Ac()
    {
        if (!aktiv)
        {
            Goster();
        }

        sancaq = true;
        Gorunusu(true);
        IPlatforma.Cari.OneCixart(this);
        Activate();
    }

    /// <summary>Ctrl+Alt+K: bağlıdırsa açıb sancaqlayır, açıqdırsa bağlayır.</summary>
    public void Qisayol()
    {
        if (!aktiv)
        {
            Goster();
        }

        if (acik && Acilma != "Acik")
        {
            sancaq = false;
            Gorunusu(false);
            return;
        }

        sancaq = true;
        Gorunusu(true);
        Activate();
    }

    /// <summary>Ayarlar dəyişəndə: rejim, rəng, en və yer təzədən.</summary>
    public void Tetbiq()
    {
        if (Acilma == "Acik")
        {
            sancaq = false;
        }

        Yenile();
        xett.Yerlesdir();
        if (aktiv)
        {
            Gorunusu(Acilma == "Acik");
        }
    }

    /// <summary>Dil və ya mövzu dəyişəndə bütün paneli təzədən qurur.</summary>
    public void Qur()
    {
        xett.Cursor = Acilma == "Klik" ? new Cursor(StandardCursorType.Hand) : Cursor.Default;

        sancaqDuymesi = Ui.IkonDuymesi(Ikonlar.Sancaq, Dil.T("sancaqla"), () =>
        {
            sancaq = !sancaq;
            Gorunusu(true);
            if (!sancaq)
            {
                Planla(false);
            }
        }, 15);
        var ayarDuymesi = Ui.IkonDuymesi(Ikonlar.Ayarlar, Dil.T("ayarlar"), ayarlar, 16);

        // Hər dəfə təzə idarələr: köhnələri əvvəlki ağacda qalır, ikinci valideyn ola bilməz.
        xulase = new TextBlock { Classes = { "solgun" }, FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.NoWrap };
        noqte = new Avalonia.Controls.Shapes.Ellipse { Width = 7, Height = 7, VerticalAlignment = VerticalAlignment.Center };
        kartlar = new StackPanel { Spacing = 8 };
        var basMetn = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { Ui.Yazi(Program.Ad, 15, FontWeight.SemiBold), XulaseSetri() } };
        var bas = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto"), ColumnSpacing = 10, Margin = new Thickness(16, 16, 12, 14) };
        Grid.SetColumn(basMetn, 1);
        Grid.SetColumn(sancaqDuymesi, 2);
        Grid.SetColumn(ayarDuymesi, 3);
        bas.Children.AddRange([Ui.Loqo(36), basMetn, sancaqDuymesi, ayarDuymesi]);

        var bolme = new TextBlock { Text = Dil.T("modullar"), Classes = { "solgun" }, FontSize = 12, FontWeight = FontWeight.SemiBold, Margin = new Thickness(16, 4, 0, 8) };

        var versiya = Ui.Solgun($"{Dil.T("versiya")} {Program.Versiya}", 11);
        var boyukDuyme = new Button { Classes = { "adi" }, Content = Ui.Setir(7, Ikonlar.Yarat(Ikonlar.Boyut, 13), Ui.Yazi(Dil.T("boyukPencere"), 12.5)), [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("boyukPencere") };
        boyukDuyme.Click += (_, _) => boyut();
        var cixDuyme = Ui.IkonDuymesi(Ikonlar.Cixis, Dil.T("cixTam"), cix, 15);
        cixDuyme.Foreground = Reng.Al("Qirmizi");
        var asagi = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), ColumnSpacing = 6, Margin = new Thickness(16, 10, 10, 12) };
        Grid.SetColumn(boyukDuyme, 1);
        Grid.SetColumn(cixDuyme, 2);
        asagi.Children.AddRange([versiya, boyukDuyme, cixDuyme]);
        var asagiKok = new StackPanel { Children = { new Border { Height = 1, Background = Reng.Al("Xett") }, asagi } };

        var dock = new DockPanel();
        DockPanel.SetDock(bas, Dock.Top);
        DockPanel.SetDock(bolme, Dock.Top);
        DockPanel.SetDock(asagiKok, Dock.Bottom);
        dock.Children.AddRange([bas, bolme, asagiKok, new ScrollViewer { Content = kartlar, Padding = new Thickness(10, 0, 10, 10), HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }]);

        panel.Background = Reng.Al("Nav");
        panel.BorderBrush = Reng.Al("Xett");
        panel.BoxShadow = BoxShadows.Parse(ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark
            ? "0 8 28 0 #73000000, 0 1 4 0 #40000000"
            : "0 8 28 0 #380F172A, 0 1 4 0 #1A0F172A");
        panel.Child = dock;
        Yenile();
        if (aktiv)
        {
            Gorunusu(acik);
        }
    }

    /// <summary>Nöqtə və xülasə: dar paneldə xülasə üç nöqtə ilə qısalır.</summary>
    private Grid XulaseSetri()
    {
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), ColumnSpacing = 6 };
        Grid.SetColumn(xulase, 1);
        g.Children.AddRange([noqte, xulase]);
        return g;
    }

    /// <summary>Ayarlardakı ekran; yoxdursa (çıxarılıb), əsas ekran.</summary>
    public static Screen? SecilmisEkran(Screens ekranlar)
    {
        var sira = Ayarlar.OxuEded(EkranAcari, -1);
        var hamisi = ekranlar.All;
        return sira >= 0 && sira < hamisi.Count ? hamisi[sira] : ekranlar.Primary ?? hamisi.FirstOrDefault();
    }

    /// <summary>Seçilmiş kənarın yanında başqa ekran var: siçan orada dayanmır, xətti tutmaq çətindir.</summary>
    public static bool QonsuVar(Screens ekranlar)
    {
        if (SecilmisEkran(ekranlar) is not { } ekran)
        {
            return false;
        }

        var b = ekran.Bounds;
        return ekranlar.All.Any(diger => !ReferenceEquals(diger, ekran)
            && diger.Bounds.Y < b.Bottom && diger.Bounds.Bottom > b.Y
            && (Teref == Teref.Sol ? diger.Bounds.Right == b.X : diger.Bounds.X == b.Right));
    }

    /// <summary>Siçan paneldə və ya xəttdədirmi: sistemdən soruşulur (olmursa Avalonia-nın halı).</summary>
    private bool SicanIcindedir()
    {
        if (IPlatforma.Cari.SicanYeri() is not { } yer)
        {
            return IsPointerOver || xett.IsPointerOver;
        }

        return Icinde(panel, yer) || Icinde(xett, yer);

        static bool Icinde(Visual v, PixelPoint yer)
        {
            if (!v.IsEffectivelyVisible || TopLevel.GetTopLevel(v) is not { IsVisible: true } p)
            {
                return false;
            }

            var a = v.PointToScreen(default);
            var b = v.PointToScreen(new Point(v.Bounds.Width, v.Bounds.Height));
            return yer.X >= a.X && yer.Y >= a.Y && yer.X < b.X && yer.Y < b.Y;
        }
    }

    private void Planla(bool ac)
    {
        if (Acilma == "Acik" || sancaq)
        {
            return;
        }

        acilsin = ac;
        gecikme.Stop();
        gecikme.Interval = ac ? AcilmaGecikmesi : BaglanmaGecikmesi;
        gecikme.Start();
    }

    /// <summary>Açanda panel pəncərəsi (ölçüsü sabit) görünür, panel kənardan sürüşüb gəlir; bağlayanda geri sürüşür, sonra gizlənir.</summary>
    private void Gorunusu(bool ac)
    {
        var evvel = acik;
        acik = aktiv && (ac || sancaq || Acilma == "Acik");
        var gizli = (PanelEni + Bosluq + 16) * (Teref == Teref.Sag ? 1 : -1);
        if (acik)
        {
            bagla.Stop();
            if (!IsVisible)
            {
                // Panel kənarda, şəffaf halda göstərilir, sonrakı kadrda sürüşüb gəlir.
                SurusuQoy(gizli);
                panel.Opacity = 0;
                Yerlesdir();
                Show();
                Dispatcher.UIThread.Post(() =>
                {
                    if (acik)
                    {
                        surus.X = 0;
                        panel.Opacity = 1;
                    }
                }, DispatcherPriority.Render);
            }
            else
            {
                surus.X = 0;
                panel.Opacity = 1;
            }
        }
        else if (evvel && IsVisible)
        {
            surus.X = gizli;
            panel.Opacity = 0;
            bagla.Start();
        }
        else if (!bagla.IsEnabled)
        {
            Hide();
        }

        sancaqDuymesi.IsVisible = Acilma != "Acik";
        sancaqDuymesi.Classes.Set("secili", sancaq);
        var ipucu = Dil.T(sancaq ? "sancagiCixar" : "sancaqla");
        ToolTip.SetTip(sancaqDuymesi, ipucu);
        Avalonia.Automation.AutomationProperties.SetName(sancaqDuymesi, ipucu);
    }

    /// <summary>Sürüşməni keçidsiz qoyur (görünməyən paneli başlanğıc yerinə aparmaq üçün).</summary>
    private void SurusuQoy(double x)
    {
        var kecidler = surus.Transitions;
        surus.Transitions = null;
        surus.X = x;
        surus.Transitions = kecidler;
    }

    /// <summary>Panel pəncərəsi xəttin yanında, iş sahəsinin bütün hündürlüyündə; panel onun içində kənardan 8 px aralı.</summary>
    private void Yerlesdir()
    {
        if (SecilmisEkran(Screens) is not { } ekran)
        {
            return;
        }

        var sag = Teref == Teref.Sag;
        var xettEni = XettPenceresi.En;
        var ara = Bosluq - xettEni;
        panel.Width = PanelEni;
        panel.HorizontalAlignment = sag ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        panel.Margin = sag ? new Thickness(KolgeYeri, Bosluq, ara, Bosluq) : new Thickness(ara, Bosluq, KolgeYeri, Bosluq);

        var sahe = ekran.WorkingArea;
        var miqyas = ekran.Scaling;
        Width = PanelEni + ara + KolgeYeri;
        Height = sahe.Height / miqyas;
        var en = (int)Math.Ceiling(Width * miqyas);
        var xettPiksel = (int)Math.Ceiling(xettEni * miqyas);
        var yeni = new PixelPoint(sag ? sahe.Right - xettPiksel - en : sahe.X + xettPiksel, sahe.Y);
        if (yeni != Position)
        {
            Position = yeni;
        }
    }

    /// <summary>Tam ekranlı proqram (video, təqdimat) seçilmiş ekranı tutanda bağlı xətt gizlənir, çıxanda qayıdır.</summary>
    private void TamEkraniYoxla()
    {
        if (!aktiv || acik || SecilmisEkran(Screens) is not { } ekran)
        {
            return;
        }

        var tam = Ayarlar.Oxu(TamEkranAcari, true) && IPlatforma.Cari.TamEkrandir(ekran.Bounds);
        if (tam && xett.IsVisible)
        {
            xett.Hide();
        }
        else if (!tam && !xett.IsVisible)
        {
            xett.Show();
        }
    }

    private void Yenile()
    {
        XulaseniYenile();
        kartlar.Children.Clear();
        kartYerleri.Clear();
        foreach (var modul in modullar)
        {
            var yer = new ContentControl { Content = Kart(modul, true) };
            kartYerleri[modul] = yer;
            kartlar.Children.Add(yer);
        }
    }

    private void XulaseniYenile()
    {
        var dayanib = modullar.Count(modul => !modul.Isleyir);
        xett.Reng = Ayarlar.OxuMetn(RengAcari) == "Goy" ? "XettGoy" : dayanib == 0 ? "XettYasil" : "XettQirmizi";
        noqte.Fill = Reng.Veziyyet(dayanib == 0);
        xulase.Text = dayanib == 0 ? Dil.T("xulaseHamisi", modullar.Count) : Dil.T("xulaseDayanib", modullar.Count, dayanib);
    }

    /// <summary>
    /// Modulun kartı: ikon, ad və altında hal sətri, sağda açar (və ya modulun ikon düymələri); altında göstərici kafelləri
    /// və modulun öz məzmunu. <paramref name="panelde"/>: kənar paneli (yığcam).
    /// </summary>
    internal static Control Kart(IModul modul, bool panelde)
    {
        Control sag;
        if (modul.AcarVar)
        {
            sag = Ui.Acar(modul.Isleyir, ac => (ac ? (Action)modul.Baslat : modul.Dayandir)(), modul.Ad);
        }
        else
        {
            sag = Ui.Setir(2, [.. modul.Duymeler.Select(d => Ui.IkonDuymesi(d.Ikon, d.Ad, d.Is, 15))]);
        }

        var ad = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { Ui.Yazi(modul.Ad, 14, FontWeight.SemiBold), Ui.Solgun(modul.Veziyyet, 12) } };
        var bas = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 12 };
        Grid.SetColumn(ad, 1);
        Grid.SetColumn(sag, 2);
        bas.Children.AddRange([Ui.IkonKafeli(modul.Ikon, 38), ad, sag]);

        var yer = new StackPanel { Spacing = 12, Children = { bas } };
        if (modul.Gostericiler.Count > 0)
        {
            var kafeller = new UniformGrid { Columns = 2, ColumnSpacing = 8 };
            foreach (var (gAd, deyer) in modul.Gostericiler)
            {
                kafeller.Children.Add(new Border
                {
                    Classes = { "kutu" },
                    Child = new StackPanel { Spacing = 2, Children = { Ui.Solgun(gAd, 11), Ui.Yazi(deyer, 14, FontWeight.SemiBold) } },
                });
            }

            yer.Children.Add(kafeller);
        }

        if (modul.Mezmun(panelde) is { } mezmun)
        {
            yer.Children.Add(mezmun);
        }

        return Ui.Kart(yer, new Thickness(14));
    }
}

/// <summary>
/// Kənar xətti: ölçüsü heç dəyişməyən dar pəncərə (6 px). Bağlı halda 3 px xətt, siçan gələndə 6 px və parıltı.
/// Ölçü dəyişmədiyi üçün açılışda "köhnə kadr" görünmür, siçan hadisələri titrəmir.
/// </summary>
internal sealed class XettPenceresi : Window
{
    /// <summary>Pəncərənin eni: siçanın tutduğu zolaq (ekranın kənarındakı proqramlardan az yer alır).</summary>
    public const double En = 6;
    private const double Ince = 3;

    private readonly Border xett = new() { VerticalAlignment = VerticalAlignment.Stretch };
    private bool vurgu;
    private string reng = "XettYasil";

    public XettPenceresi()
    {
        Title = Program.Ad;
        CanResize = false;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        WindowDecorations = WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        Background = Brushes.Transparent;
        Width = En;
        xett.Transitions = [new DoubleTransition { Property = WidthProperty, Duration = TimeSpan.FromMilliseconds(120), Easing = KenarPaneli.Eyri }];
        // Fon şəffaf, amma siçanı tutur: xəttin yanındakı boş piksellər də bu pəncərəyə aiddir.
        Content = new Panel { Background = Brushes.Transparent, Children = { xett } };
        Opened += (_, _) =>
        {
            if (TryGetPlatformHandle()?.Handle is { } tutacaq)
            {
                IPlatforma.Cari.KenarPenceresi(tutacaq);
            }

            // Sistem adi pəncərəni darlığa görə genişlətmişdi: üslub dəyişəndən sonra eni təzədən verilir.
            Width = En + 1;
            Width = En;
            Yerlesdir();
        };
        Cek();
    }

    /// <summary>Rəngin adı (<c>App.axaml</c>): XettYasil, XettQirmizi, XettGoy.</summary>
    public string Reng
    {
        get => reng;
        set
        {
            reng = value;
            Cek();
        }
    }

    public void Vurgula(bool var)
    {
        if (vurgu != var)
        {
            vurgu = var;
            Cek();
        }
    }

    /// <summary>Seçilmiş ekranın seçilmiş kənarında, iş sahəsinin bütün hündürlüyündə.</summary>
    public void Yerlesdir()
    {
        if (KenarPaneli.SecilmisEkran(Screens) is not { } ekran)
        {
            return;
        }

        var sahe = ekran.WorkingArea;
        var miqyas = ekran.Scaling;
        Height = sahe.Height / miqyas;
        var en = (int)Math.Ceiling(En * miqyas);
        var sag = KenarPaneli.Teref == Teref.Sag;
        xett.HorizontalAlignment = sag ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        var yeni = new PixelPoint(sag ? sahe.Right - en : sahe.X, sahe.Y);
        if (yeni != Position)
        {
            Position = yeni;
        }
    }

    private void Cek()
    {
        var firca = Pencere.Reng.Al(reng);
        xett.Background = firca;
        xett.Width = vurgu ? En : Ince;
        xett.BoxShadow = vurgu && firca is ISolidColorBrush rengli
            ? new BoxShadows(new BoxShadow { Blur = 8, Color = rengli.Color })
            : default;
    }
}
