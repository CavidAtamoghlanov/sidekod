using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Threading;
using SideKod.Modullar;
using SideKod.Pencere;
using SideKod.Platforma;

namespace SideKod;

/// <summary>
/// Proqramın özü: modulların siyahısı, sistem ikonu (Windows-da saatın yanında, macOS-da menyu zolağında), böyük pəncərə və
/// kənar paneli arasında keçid, qısayol, bildirişlər, dil və mövzu, tam çıxış. Pəncərəni bağlamaq proqramı bağlamır;
/// çıxış yalnız "SideKod-dan çıx" ilə (proses dayanır).
/// </summary>
public sealed class App : Application
{
    private const string KicikAcari = "Gorunus.Kicik";

    private IClassicDesktopStyleApplicationLifetime? hayat;
    private AnaPencere? ana;
    private KenarPaneli? kenar;
    private TrayIcon? ikon;
    private bool cixir;

    /// <summary>İşləyən proqram (modullar bufer, qısayol və pəncərə üçün buradan çağırır).</summary>
    internal static App Cari => (App)Current!;

    /// <summary>Sistem buferi (gizli kənar pəncərəsi üzərindən, həmişə var).</summary>
    internal Avalonia.Input.Platform.IClipboard? Bufer => kenar?.Clipboard;

    /// <summary>Bütün modullar. Yeni modul buraya (<c>docs/yeni-modul.md</c>).</summary>
    internal IReadOnlyList<IModul> Modullar { get; private set; } = [];

    private static bool Kicikdir => Ayarlar.Oxu(KicikAcari, false);

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            base.OnFrameworkInitializationCompleted();
            return;
        }

        hayat = desktop;
        Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            Jurnal.Yaz(e.Exception);
            e.Handled = true;
        };
        Tema.Tetbiq();

        Modullar = [new EkranOyaq(), new TezQeyd(), new BuferTarixcesi(), new HazirMetnler()];
        ana = new AnaPencere(Modullar, new Emrler(KiciyeKec, Cix, () => kenar?.Tetbiq(), QisayoluQur, Numune));
        kenar = new KenarPaneli(Modullar, PencereniGoster, AyarlaraKec, Cix);
        IPlatforma.Cari.MesajPenceresi(kenar);
        foreach (Window pencere in new Window[] { ana, kenar })
        {
            pencere.Closing += (_, e) =>
            {
                if (cixir)
                {
                    return;
                }

                e.Cancel = true;
                if (pencere == ana && e.CloseReason == WindowCloseReason.WindowClosing)
                {
                    // Böyük pəncərənin X-i: kənar panelinə keç, tam çıx və ya ləğv et.
                    BaglamaSuali();
                    return;
                }

                pencere.Hide();
                IPlatforma.Cari.YaddasiQaytar();
            };
        }

        foreach (var modul in Modullar)
        {
            var isleyirdi = modul.Isleyir;
            modul.Deyisdi += (_, _) =>
            {
                if (modul.Isleyir != isleyirdi)
                {
                    isleyirdi = modul.Isleyir;
                    VeziyyetBildirisi(modul);
                }
            };
        }

        Jurnal.Yazildi += () => Dispatcher.UIThread.Post(() =>
            Bildiris.Goster(Dil.T("bildirisXeta"), Dil.T("bildirisXetaMetn"), Reng.Al("XettQirmizi")));
        Dil.Deyisdi += HamisiniQur;
        ActualThemeVariantChanged += (_, _) => HamisiniQur();

        IkonuQur();
        _ = IPlatforma.Cari.SistemleBaslayir; // köhnə adla (Köməkçi) qeyd olunmuş avtomatik başlama yeni ada köçür
        QisayoluQur();
        desktop.Exit += (_, _) => Temizle();

        var fonda = desktop.Args?.Contains(Program.FonArqumenti) == true;
        if (!fonda || Kicikdir)
        {
            Goster();
        }
        else
        {
            IPlatforma.Cari.YaddasiQaytar();
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Seçilmiş görünüşü açır: kənar paneli və ya böyük pəncərə.</summary>
    internal void Goster()
    {
        if (Kicikdir)
        {
            kenar!.Goster();
            return;
        }

        PencereniGoster();
    }

    /// <summary>Böyük pəncərəni açır; kənar paneli seçilibsə, o da yerində qalır.</summary>
    private void PencereniGoster()
    {
        ana!.Show();
        if (ana.WindowState == WindowState.Minimized)
        {
            ana.WindowState = WindowState.Normal;
        }

        ana.Activate();
    }

    private void KiciyeKec()
    {
        Ayarlar.Yaz(KicikAcari, true);
        ana!.Hide();
        Goster();
        IPlatforma.Cari.YaddasiQaytar();
    }


    /// <summary>Panelin dişlisi: ayarlar ayrıca pəncərədə açılır, panel yerində qalır.</summary>
    private void AyarlaraKec() => ana!.AyarlariAc();

    /// <summary>Ctrl+Alt+K: kənar görünüşündə paneli açıb-bağlayır, böyük görünüşdə pəncərəni.</summary>
    private void Qisayol()
    {
        if (Kicikdir)
        {
            kenar!.Qisayol();
        }
        else if (ana!.IsVisible && ana.IsActive)
        {
            ana.Hide();
        }
        else
        {
            PencereniGoster();
        }
    }

    /// <summary>Ctrl+Alt+K (ayarla) və modulların qısayolları. Ayar dəyişəndə təzədən çağırılır.</summary>
    internal void QisayoluQur()
    {
        var platforma = IPlatforma.Cari;
        platforma.Qisayol(1, 'K', Ayarlar.Oxu(KenarPaneli.QisayolAcari, true) ? Qisayol : null);
        for (var i = 0; i < Modullar.Count; i++)
        {
            var q = Modullar[i].Qisayol;
            platforma.Qisayol(10 + i, q?.Herf ?? ' ', q?.Basildi);
        }
    }

    /// <summary>Modulu göstərir: kənar görünüşündə panel açılıb sancaqlanır, böyük görünüşdə pəncərədə modulun səhifəsi.</summary>
    internal void ModuluGoster(IModul modul)
    {
        if (Kicikdir)
        {
            kenar!.Ac();
            return;
        }

        PencereniGoster();
        ana!.ModulAc(modul);
    }

    /// <summary>Modul özü dayananda və ya başlayanda, heç bir pəncərə görünmürsə, bildiriş.</summary>
    private void VeziyyetBildirisi(IModul modul)
    {
        if (ana!.IsVisible || kenar!.Acikdir)
        {
            return;
        }

        Bildiris.Goster(
            Dil.T(modul.Isleyir ? "bildirisBasladi" : "bildirisDayandi", modul.Ad),
            modul.Isleyir ? modul.Veziyyet : Dil.T("bildirisDayandiMetn"),
            Reng.Veziyyet(modul.Isleyir));
    }

    private void Numune() => Bildiris.Goster(Dil.T("numuneBasliq"), Dil.T("numuneMetn"), Reng.Al("XettYasil"), mecburi: true);

    /// <summary>Dil və ya mövzu dəyişəndə: pəncərələr, panel və menyu təzədən.</summary>
    private void HamisiniQur()
    {
        ana?.Qur();
        kenar?.Qur();
        if (ikon is not null)
        {
            ikon.Menu = Menyu();
            IkonYazisi();
        }
    }

    /// <summary>Çıxışdan əvvəl təsdiq: bütün modullar dayanır, proses bağlanır.</summary>
    private void Cix() => Tesdiq.Sor(Dil.T("cixSual"), Dil.T("cixMetn"), YaxinPencere(), new Secim(Dil.T("cix"), "tehluke", TamCix));

    /// <summary>Böyük pəncərənin X-i: kənar panelinə keçmək, tam çıxmaq və ya ləğv.</summary>
    private void BaglamaSuali() => Tesdiq.Sor(Dil.T("baglaSual"), Dil.T("baglaMetn"), ana,
        new Secim(Dil.T("cixTam"), "tehluke", TamCix),
        new Secim(Dil.T("kenaraKec"), "esas", KiciyeKec));

    private void TamCix()
    {
        cixir = true;
        hayat?.Shutdown();
    }

    /// <summary>Sualın açılacağı ekran üçün: aktiv pəncərə, yoxsa görünən, yoxsa böyük pəncərənin son yeri.</summary>
    private Window? YaxinPencere()
    {
        if (kenar is { IsActive: true })
        {
            return kenar;
        }

        if (ana is { IsVisible: true })
        {
            return ana;
        }

        return kenar is { Aktivdir: true } ? kenar : ana;
    }

    private void IkonuQur()
    {
        using var axin = AssetLoader.Open(new Uri("avares://SideKod/sidekod.ico"));
        ikon = new TrayIcon { Icon = new WindowIcon(axin), Menu = Menyu(), IsVisible = true };
        ikon.Clicked += (_, _) => Goster();
        TrayIcon.SetIcons(this, [ikon]);
        foreach (var modul in Modullar)
        {
            modul.Deyisdi += (_, _) => IkonYazisi();
        }

        IkonYazisi();
    }

    private NativeMenu Menyu()
    {
        var menyu = new NativeMenu();
        menyu.Items.Add(Bend(Dil.T("tepsiAc"), Goster));
        menyu.Items.Add(Bend(Dil.T("boyukPencere"), PencereniGoster));
        menyu.Items.Add(Bend(Dil.T("navKenar"), KiciyeKec));
        menyu.Items.Add(new NativeMenuItemSeparator());
        foreach (var modul in Modullar)
        {
            var bend = new NativeMenuItem(modul.Ad) { ToggleType = MenuItemToggleType.CheckBox, IsChecked = modul.Isleyir };
            bend.Click += (_, _) => (modul.Isleyir ? (Action)modul.Dayandir : modul.Baslat)();
            modul.Deyisdi += (_, _) => bend.IsChecked = modul.Isleyir;
            menyu.Items.Add(bend);
        }

        menyu.Items.Add(new NativeMenuItemSeparator());
        menyu.Items.Add(Bend(Dil.T("ayarlar"), AyarlaraKec));
        menyu.Items.Add(Bend(Dil.T("cixTam"), Cix));
        return menyu;
    }

    private void IkonYazisi()
    {
        if (ikon is not null)
        {
            var dayanib = Modullar.Count(modul => !modul.Isleyir);
            ikon.ToolTipText = Program.Ad + " · " + (dayanib == 0 ? Dil.T("xulaseHamisi", Modullar.Count) : Dil.T("xulaseDayanib", Modullar.Count, dayanib));
        }
    }

    private static NativeMenuItem Bend(string ad, Action is_)
    {
        var bend = new NativeMenuItem(ad);
        bend.Click += (_, _) => is_();
        return bend;
    }

    private void Temizle()
    {
        IPlatforma.Cari.Qisayol(1, 'K', null);
        for (var i = 0; i < Modullar.Count; i++)
        {
            IPlatforma.Cari.Qisayol(10 + i, ' ', null);
        }

        if (ikon is not null)
        {
            ikon.IsVisible = false;
            ikon.Dispose();
        }

        foreach (var modul in Modullar)
        {
            modul.Dispose();
        }
    }
}
