using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using SideKod.Modullar;
using SideKod.Platforma;

namespace SideKod.Pencere;

/// <summary>Böyük pəncərənin proqramdan istədikləri.</summary>
internal sealed record Emrler(Action Kicik, Action Cix, Action KenarDeyisdi, Action QisayolDeyisdi, Action Numune);

/// <summary>
/// Böyük pəncərə: modulların səhifələri və bütün ayarlar. Solda menyu (<see cref="SplitView"/>): loqo, "Modullar" (ikon, vəziyyət
/// nöqtəsi, ad), "Ayarlar" (Kənar paneli, Ümumi, Görünüş və dil, Haqqında), aşağıda "Kənar paneli" və "SideKod-dan çıx".
/// Uyğunlaşma (hədlər <c>docs/dizayn.md</c>): genişdə menyu daim açıq, darda gizlənir və yuxarıdakı "☰" ilə üstə açılır;
/// lap darda ayar sətirlərinin idarəsi yazının altına düşür. Yeni modul üçün burada heç nə dəyişmir.
/// </summary>
internal sealed class AnaPencere : Window
{
    private const double GenisHedd = 680;
    private const double DarSehife = 540;
    private const double MenyuEni = 232;


    private readonly IReadOnlyList<IModul> modullar;
    private readonly Emrler emr;
    private readonly SplitView bolgu = new() { OpenPaneLength = MenyuEni, UseLightDismissOverlayMode = true };
    private readonly Border ustZolaq = new() { Padding = new Thickness(8, 6), IsVisible = false, BorderThickness = new Thickness(0, 0, 0, 1) };
    private readonly ContentControl sehife = new();
    private readonly ScrollViewer surusme = new() { HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    private readonly List<(Button Duyme, object Hedef, Func<bool>? Isleyir, ContentControl IkonYeri, string Ikon)> menyu = [];
    private object secili;
    private string bolme = "kenar";
    private bool dar;

    public AnaPencere(IReadOnlyList<IModul> modullar, Emrler emr)
    {
        this.modullar = modullar;
        this.emr = emr;
        secili = modullar[0];
        Title = Program.Ad;
        Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://SideKod/sidekod.ico")));
        Width = 900;
        Height = 620;
        MinWidth = 380;
        MinHeight = 440;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        surusme.Content = sehife;
        var sag = new DockPanel();
        DockPanel.SetDock(ustZolaq, Dock.Top);
        sag.Children.AddRange([ustZolaq, surusme]);
        bolgu.Content = sag;
        Content = bolgu;

        foreach (var modul in modullar)
        {
            modul.Deyisdi += (_, _) =>
            {
                MenyunuYenile();
                if (ReferenceEquals(secili, modul))
                {
                    SehifeniQur();
                }
            };
        }

        SizeChanged += (_, _) => Uygunlas();
        Qur();
    }

    /// <summary>Modulun səhifəsini açır (modulun qısayolu, böyük görünüşdə).</summary>
    public void ModulAc(IModul modul)
    {
        secili = modul;
        MenyunuYenile();
        SehifeniQur();
    }

    /// <summary>Ayarların "Kənar paneli" bölməsini açır (panelin dişli düyməsi).</summary>
    public void AyarlariAc()
    {
        bolme = "kenar";
        Sec("ayarlar");
        Show();
        if (WindowState == WindowState.Minimized)
        {
            WindowState = WindowState.Normal;
        }

        Activate();
    }

    /// <summary>Dil və ya mövzu dəyişəndə hər şeyi təzədən qurur.</summary>
    public void Qur()
    {
        Background = Reng.Al("Fon");
        bolgu.PaneBackground = Reng.Al("Nav");
        bolgu.Pane = new Border { BorderBrush = Reng.Al("Xett"), BorderThickness = new Thickness(0, 0, 1, 0), Child = Menyu() };
        ustZolaq.Background = Reng.Al("Nav");
        ustZolaq.BorderBrush = Reng.Al("Xett");
        ustZolaq.Child = Ui.Setir(10, Ui.IkonDuymesi(Ikonlar.Menyu, Dil.T("menyu"), () => bolgu.IsPaneOpen = !bolgu.IsPaneOpen), Ui.Loqo(22), Ui.Yazi(Program.Ad, 14, FontWeight.SemiBold));
        MenyunuYenile();
        Uygunlas();
        SehifeniQur();
    }

    private void Uygunlas()
    {
        var en = Bounds.Width > 0 ? Bounds.Width : Width;
        var genis = en >= GenisHedd;
        bolgu.DisplayMode = genis ? SplitViewDisplayMode.Inline : SplitViewDisplayMode.Overlay;
        bolgu.IsPaneOpen = genis;
        ustZolaq.IsVisible = !genis;
        sehife.Margin = genis ? new Thickness(32, 28, 32, 28) : new Thickness(16, 16, 16, 20);

        var sehifeEni = en - (genis ? MenyuEni : 0);
        var yeniDar = sehifeEni < DarSehife;
        if (yeniDar != dar)
        {
            dar = yeniDar;
            SehifeniQur();
        }
    }

    private Control Menyu()
    {
        menyu.Clear();
        var bas = Ui.Setir(10, Ui.Loqo(28), Ui.Yazi(Program.Ad, 15, FontWeight.SemiBold));
        bas.Margin = new Thickness(16, 18, 16, 16);

        var ust = new StackPanel { Spacing = 2, Margin = new Thickness(10, 0) };
        ust.Children.Add(Bolme(Dil.T("modullar")));
        foreach (var modul in modullar)
        {
            ust.Children.Add(Bend(modul.Ikon, modul.Ad, modul, () => modul.Isleyir));
        }

        ust.Children.Add(new Border { Height = 1, Background = Reng.Al("Xett"), Margin = new Thickness(6, 10) });
        ust.Children.Add(Bend(Ikonlar.Ayarlar, Dil.T("ayarlar"), "ayarlar"));

        var asagi = new StackPanel { Spacing = 2, Margin = new Thickness(10, 8, 10, 12) };
        asagi.Children.Add(new Border { Height = 1, Background = Reng.Al("Xett"), Margin = new Thickness(6, 0, 6, 6) });
        asagi.Children.Add(Emr(Ikonlar.KicikGorunus, Dil.T("navKenar") + " →", emr.Kicik, false));
        asagi.Children.Add(Emr(Ikonlar.Cixis, Dil.T("cixTam"), emr.Cix, true));

        var kok = new DockPanel();
        DockPanel.SetDock(bas, Dock.Top);
        DockPanel.SetDock(asagi, Dock.Bottom);
        kok.Children.AddRange([bas, asagi, new ScrollViewer { Content = ust, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }]);
        return kok;
    }

    private static TextBlock Bolme(string ad) => new() { Text = ad.ToUpperInvariant(), Classes = { "bolme" }, Margin = new Thickness(10, 14, 0, 6) };

    private Button Bend(string ikon, string ad, object hedef, Func<bool>? isleyir = null)
    {
        var yer = new ContentControl();
        var yazi = Ui.Yazi(ad, 13);
        yazi.TextWrapping = TextWrapping.NoWrap;
        yazi.TextTrimming = TextTrimming.CharacterEllipsis;
        var d = new Button { Classes = { "nav" }, Content = Ui.Setir(11, yer, yazi), [Avalonia.Automation.AutomationProperties.NameProperty] = ad };
        d.Click += (_, _) =>
        {
            Sec(hedef);
            if (bolgu.DisplayMode == SplitViewDisplayMode.Overlay)
            {
                bolgu.IsPaneOpen = false;
            }
        };
        menyu.Add((d, hedef, isleyir, yer, ikon));
        return d;
    }

    private static Button Emr(string ikon, string ad, Action is_, bool cixis)
    {
        var d = new Button { Classes = { "nav" }, Content = Ui.Setir(11, Ikonlar.Yarat(ikon, 16), Ui.Yazi(ad, 13)), [Avalonia.Automation.AutomationProperties.NameProperty] = ad };
        d.Classes.Set("cixis", cixis);
        d.Click += (_, _) => is_();
        return d;
    }

    private void Sec(object hedef)
    {
        secili = hedef;
        MenyunuYenile();
        SehifeniQur();
        surusme.Offset = default;
    }

    private void MenyunuYenile()
    {
        foreach (var (duyme, hedef, isleyir, yer, ikon) in menyu)
        {
            duyme.Classes.Set("secili", Equals(hedef, secili));
            yer.Content = Ikonlar.Yarat(ikon, 16, isleyir is null ? null : Reng.Veziyyet(isleyir()));
        }
    }

    private void SehifeniQur()
    {
        sehife.Content = secili switch
        {
            IModul modul => ModulSehifesi(modul),
            _ => AyarlarSehifesi(),
        };
    }

    /// <summary>Bütün ayarlar bir səhifədə: yuxarıda bölmələr (Kənar paneli, Ümumi, Görünüş və dil, Haqqında), altında seçilən.</summary>
    private Control AyarlarSehifesi()
    {
        var tablar = Ui.Seqment(
            [("kenar", Dil.T("navKenar")), ("umumi", Dil.T("navUmumi")), ("gorunus", Dil.T("navGorunus")), ("haqqinda", Dil.T("navHaqqinda"))],
            bolme,
            kod =>
            {
                bolme = kod;
                SehifeniQur();
            });
        var icerik = bolme switch
        {
            "umumi" => UmumiSehife(),
            "gorunus" => GorunusSehifesi(),
            "haqqinda" => HaqqindaSehifesi(),
            _ => KenarSehifesi(),
        };
        var tabYeri = new ScrollViewer { Content = tablar, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled };
        return Sehife(Dil.T("ayarlar"), tabYeri, icerik);
    }

    private static StackPanel Bolmeler(params Control[] bloklar)
    {
        var yer = new StackPanel { Spacing = 14 };
        yer.Children.AddRange(bloklar);
        return yer;
    }

    private static StackPanel Sehife(string basliq, params Control[] bloklar)
    {
        var yer = new StackPanel { Spacing = 14, MaxWidth = 760, HorizontalAlignment = HorizontalAlignment.Stretch };
        yer.Children.Add(new TextBlock { Text = basliq, Classes = { "basliq" }, Margin = new Thickness(2, 0, 0, 6) });
        yer.Children.AddRange(bloklar);
        return yer;
    }

    /// <summary>Modulun səhifəsi: başlıq kartı (ikon, ad, nişan, açar, izah), göstəricilər, modulun ayarları.</summary>
    private Control ModulSehifesi(IModul modul)
    {
        Control acar = modul.AcarVar
            ? Ui.Acar(modul.Isleyir, ac => (ac ? (Action)modul.Baslat : modul.Dayandir)(), modul.Ad)
            : Ui.Setir(4, [.. modul.Duymeler.Select(d => Ui.IkonDuymesi(d.Ikon, d.Ad, d.Is, 17))]);
        var ad = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center, Children = { Ui.Yazi(modul.Ad, 19, FontWeight.SemiBold), modul.AcarVar ? Ui.Nisan(modul.Isleyir) : Ui.Solgun(modul.Veziyyet, 13) } };
        var bas = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 16 };
        Grid.SetColumn(ad, 1);
        Grid.SetColumn(acar, 2);
        bas.Children.AddRange([Ui.IkonKafeli(modul.Ikon, 52), ad, acar]);
        var basKart = Ui.Kart(new StackPanel { Spacing = 14, Children = { bas, Ui.Solgun(modul.Izah, 13) } }, new Thickness(20));

        var bloklar = new List<Control> { basKart };
        if (modul.AcarVar || modul.Gostericiler.Count > 0)
        {
            var kafeller = new UniformGrid { Columns = dar ? 1 : 3, ColumnSpacing = 12, RowSpacing = 12 };
            if (modul.AcarVar)
            {
                kafeller.Children.Add(Kafel(Dil.T(modul.Isleyir ? "isleyir" : "dayanib"), modul.Veziyyet));
            }

            foreach (var (gAd, deyer) in modul.Gostericiler)
            {
                kafeller.Children.Add(Kafel(gAd, deyer));
            }

            bloklar.Add(kafeller);
        }

        if (modul.Mezmun(false) is { } mezmun)
        {
            bloklar.Add(Ui.Kart(mezmun, new Thickness(18)));
        }

        if (modul.Secimler.Count > 0)
        {
            bloklar.Add(Ui.Qrup([.. modul.Secimler.Select(s => Ui.AyarSetiri(s.Ad, s.Izah, Ui.Seqment(s.Variantlar, s.Indiki, s.Sec), dar))]));
        }

        var yer = Sehife(Dil.T("modullar"), [.. bloklar]);
        return yer;
    }

    private static Border Kafel(string ad, string deyer) => Ui.Kart(new StackPanel
    {
        Spacing = 4,
        Children = { Ui.Solgun(ad, 11.5), Ui.Yazi(deyer, 15, FontWeight.SemiBold) },
    }, new Thickness(16, 12));

    /// <summary>Kənar panelinin ayarları: dəyişən kimi panelə tətbiq olunur.</summary>
    private Control KenarSehifesi()
    {
        var xeberdarliq = new Border
        {
            Background = Reng.Al("SariAciq"),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(10, 7),
            Child = new TextBlock { Text = Dil.T("qonsu"), FontSize = 12, Foreground = Reng.Al("Sari"), TextWrapping = TextWrapping.Wrap },
        };
        void Yoxla() => xeberdarliq.IsVisible = KenarPaneli.QonsuVar(Screens);

        var ekranlar = new ComboBox { MinWidth = 240 };
        ekranlar.Items.Add(Dil.T("esasEkran"));
        var hamisi = Screens.All;
        for (var i = 0; i < hamisi.Count; i++)
        {
            var e = hamisi[i];
            ekranlar.Items.Add($"{i + 1}. {e.DisplayName ?? Dil.T("ekran")} · {e.Bounds.Width}×{e.Bounds.Height}");
        }

        var sira = Ayarlar.OxuEded(KenarPaneli.EkranAcari, -1);
        ekranlar.SelectedIndex = sira >= 0 && sira < hamisi.Count ? sira + 1 : 0;
        ekranlar.SelectionChanged += (_, _) => Deyis(() => Ayarlar.YazEded(KenarPaneli.EkranAcari, ekranlar.SelectedIndex - 1), Yoxla);

        var teref = Ayarlar.OxuMetn(KenarPaneli.TerefAcari) == nameof(Teref.Sol) ? nameof(Teref.Sol) : nameof(Teref.Sag);
        var terefler = Ui.Seqment([(nameof(Teref.Sol), Dil.T("sol")), (nameof(Teref.Sag), Dil.T("sag"))], teref, v => Deyis(() => Ayarlar.YazMetn(KenarPaneli.TerefAcari, v), Yoxla));

        var acilma = Ayarlar.OxuMetn(KenarPaneli.AcilmaAcari) is "Klik" or "Acik" ? Ayarlar.OxuMetn(KenarPaneli.AcilmaAcari)! : "Ustunde";
        var acilmalar = Ui.Seqment([("Ustunde", Dil.T("sicanGelende")), ("Klik", Dil.T("klikleyende")), ("Acik", Dil.T("hemiseAcik"))], acilma,
            v => Deyis(() => Ayarlar.YazMetn(KenarPaneli.AcilmaAcari, v), null));

        var reng = Ui.Seqment([("Veziyyet", Dil.T("veziyyeteGore")), ("Goy", Dil.T("goy"))], Ayarlar.OxuMetn(KenarPaneli.RengAcari) == "Goy" ? "Goy" : "Veziyyet",
            v => Deyis(() => Ayarlar.YazMetn(KenarPaneli.RengAcari, v), null));

        var en = Math.Clamp(Ayarlar.OxuEded(KenarPaneli.EnAcari, KenarPaneli.EnStandart), KenarPaneli.EnAz, KenarPaneli.EnCox);
        var enYazi = Ui.Yazi($"{en} px", 12.5);
        enYazi.MinWidth = 52;
        var surgu = new Slider { Minimum = KenarPaneli.EnAz, Maximum = KenarPaneli.EnCox, TickFrequency = 10, IsSnapToTickEnabled = true, Value = en, Width = 200 };
        surgu.ValueChanged += (_, e) =>
        {
            enYazi.Text = $"{(int)e.NewValue} px";
            Deyis(() => Ayarlar.YazEded(KenarPaneli.EnAcari, (int)e.NewValue), null);
        };

        var tamEkran = Ui.Acar(Ayarlar.Oxu(KenarPaneli.TamEkranAcari, true), v => Ayarlar.Yaz(KenarPaneli.TamEkranAcari, v), Dil.T("tamEkran"));
        var qisayol = Ui.Acar(Ayarlar.Oxu(KenarPaneli.QisayolAcari, true), v => Deyis(() => Ayarlar.Yaz(KenarPaneli.QisayolAcari, v), emr.QisayolDeyisdi), Dil.T("qisayol"));

        Yoxla();
        return Bolmeler(
            Ui.Qrup(
                Ui.AyarSetiri(Dil.T("ekran"), Dil.T("ekranIzah"), ekranlar, dar, xeberdarliq),
                Ui.AyarSetiri(Dil.T("kenar"), Dil.T("kenarIzah"), terefler, dar),
                Ui.AyarSetiri(Dil.T("acilma"), Dil.T("acilmaIzah"), acilmalar, dar),
                Ui.AyarSetiri(Dil.T("xettRengi"), Dil.T("xettRengiIzah"), reng, dar),
                Ui.AyarSetiri(Dil.T("panelEni"), Dil.T("panelEniIzah", KenarPaneli.EnAz, KenarPaneli.EnCox), Ui.Setir(10, surgu, enYazi), dar)),
            Ui.Qrup(
                Ui.AyarSetiri(Dil.T("tamEkran"), Dil.T("tamEkranIzah"), tamEkran, dar),
                Ui.AyarSetiri(Dil.T("qisayol"), Dil.T("qisayolIzah"), qisayol, dar)));
    }

    private Control UmumiSehife()
    {
        var platforma = IPlatforma.Cari;
        var avto = Ui.Acar(platforma.SistemleBaslayir, v => platforma.SistemleBaslayir = v, Dil.T("sistemleBasla"));
        var numune = new Button { Classes = { "adi" }, Content = Dil.T("numuneDuyme"), [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("numuneDuyme") };
        numune.Click += (_, _) => emr.Numune();
        var bildiris = Ui.Acar(Ayarlar.Oxu(Bildiris.Acar, true), v => Ayarlar.Yaz(Bildiris.Acar, v), Dil.T("bildirisler"));
        var qeyd = Ui.Solgun(Dil.T("bagliQeyd"), 12);
        qeyd.Margin = new Thickness(4, 0);
        return Bolmeler(
            Ui.Qrup(
                Ui.AyarSetiri(Dil.T("sistemleBasla"), Dil.T("sistemleBaslaIzah"), avto, dar),
                Ui.AyarSetiri(Dil.T("bildirisler"), Dil.T("bildirislerIzah"), Ui.Setir(12, numune, bildiris), dar)),
            qeyd);
    }

    private Control GorunusSehifesi()
    {
        var movzu = Ui.Seqment([("Sistem", Dil.T("sistem")), ("Acig", Dil.T("acig")), ("Tund", Dil.T("tund"))], Tema.Kod, Tema.Sec);

        var diller = new WrapPanel { ItemSpacing = 8, LineSpacing = 8 };
        foreach (var (kod, ad) in Dil.Hamisi)
        {
            var d = new Button
            {
                Classes = { "dilKarti" },
                Content = new StackPanel { Spacing = 1, Children = { Ui.Yazi(ad, 13, FontWeight.SemiBold), Ui.Solgun(kod.ToUpperInvariant(), 11) } },
                [Avalonia.Automation.AutomationProperties.NameProperty] = ad,
            };
            d.Classes.Set("secili", kod == Dil.Kod);
            d.Click += (_, _) => Dil.Sec(kod);
            diller.Children.Add(d);
        }

        return Bolmeler(
            Ui.Qrup(Ui.AyarSetiri(Dil.T("movzu"), Dil.T("movzuIzah"), movzu, dar)),
            Ui.Qrup(Ui.AyarSetiri(Dil.T("dil"), Dil.T("dilIzah"), new Panel(), dar, diller)));
    }

    private Control HaqqindaSehifesi()
    {
        var bas = Ui.Setir(16, Ui.Loqo(56), new StackPanel
        {
            Spacing = 2,
            Children = { Ui.Yazi(Program.Ad, 20, FontWeight.SemiBold), Ui.Solgun($"{Dil.T("versiya")} {Program.Versiya}", 12.5) },
        });
        Control Yol(string yol) => new SelectableTextBlock { Text = yol, FontSize = 12, Foreground = Reng.Al("Solgun"), TextWrapping = TextWrapping.Wrap, MaxWidth = 380 };
        return Bolmeler(
            Ui.Kart(bas, new Thickness(20)),
            Ui.Qrup(
                Ui.AyarSetiri(Dil.T("versiya"), null, Ui.Yazi(Program.Versiya, 13), dar),
                Ui.AyarSetiri(Dil.T("yenilendi"), null, Ui.Yazi($"{Program.Yenilendi:dd.MM.yyyy HH:mm}", 13), dar),
                Ui.AyarSetiri(Dil.T("ayarlarFayli"), null, Yol(Ayarlar.Qovluq), dar),
                Ui.AyarSetiri(Dil.T("xetaJurnali"), null, Yol(Jurnal.Fayl), dar)));
    }

    private void Deyis(Action yaz, Action? sonra)
    {
        yaz();
        emr.KenarDeyisdi();
        sonra?.Invoke();
    }
}
