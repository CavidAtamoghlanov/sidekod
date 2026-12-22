using Avalonia.Input.Platform;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;

namespace SideKod.Pencere;

/// <summary><c>App.axaml</c>-dakı rənglərə koddan çıxış (indiki mövzuya görə).</summary>
internal static class Reng
{
    public static IBrush Al(string ad)
    {
        var app = Application.Current!;
        return app.TryGetResource(ad, app.ActualThemeVariant, out var deyer) && deyer is IBrush firca ? firca : Brushes.Magenta;
    }

    public static IBrush Veziyyet(bool isleyir) => Al(isleyir ? "XettYasil" : "XettQirmizi");
}

/// <summary>Pəncərələrin ortaq kərpicləri: yazı, sətir, kart, seqment seçimi, açar, ayar sətri, loqo.</summary>
internal static class Ui
{
    public static TextBlock Yazi(string metn, double olcu = 13, FontWeight? qalinliq = null, IBrush? reng = null)
    {
        var yazi = new TextBlock { Text = metn, FontSize = olcu, FontWeight = qalinliq ?? FontWeight.Normal, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        if (reng is not null)
        {
            yazi.Foreground = reng;
        }

        return yazi;
    }

    public static TextBlock Solgun(string metn, double olcu = 12.5)
    {
        var yazi = new TextBlock { Text = metn, Classes = { "solgun" }, FontSize = olcu };
        return yazi;
    }

    public static StackPanel Setir(double ara, params Control[] idareler)
    {
        var setir = new StackPanel { Orientation = Orientation.Horizontal, Spacing = ara, VerticalAlignment = VerticalAlignment.Center };
        setir.Children.AddRange(idareler);
        return setir;
    }

    public static Border Kart(Control icerik, Thickness? padding = null) => new() { Classes = { "kart" }, Padding = padding ?? new Thickness(16), Child = icerik };

    /// <summary>Vəziyyət nişanı: nöqtə və "İşləyir"/"Dayanıb", açıq fonda.</summary>
    public static Border Nisan(bool isleyir) => new()
    {
        Background = Reng.Al(isleyir ? "YasilAciq" : "QirmiziAciq"),
        CornerRadius = new CornerRadius(20),
        Padding = new Thickness(8, 3, 10, 3),
        HorizontalAlignment = HorizontalAlignment.Left,
        VerticalAlignment = VerticalAlignment.Center,
        Child = Setir(6,
            new Ellipse { Width = 7, Height = 7, Fill = Reng.Veziyyet(isleyir) },
            Yazi(Dil.T(isleyir ? "isleyir" : "dayanib"), 11.5, FontWeight.SemiBold, Reng.Al(isleyir ? "Yasil" : "Qirmizi"))),
    };

    /// <summary>İkon kafeli: açıq göy fonda modulun ikonu.</summary>
    public static Border IkonKafeli(string cizgi, double olcu)
    {
        var ikon = new PathIcon { Data = Geometry.Parse(cizgi), Width = olcu * 0.5, Height = olcu * 0.5, Foreground = Reng.Al("EsasYazi") };
        return new Border { Width = olcu, Height = olcu, CornerRadius = new CornerRadius(olcu * 0.28), Background = Reng.Al("EsasAciq"), Child = ikon };
    }

    /// <summary>Bir neçə variantdan biri: qutuda düymələr, seçilən ağ "ada".</summary>
    public static Border Seqment(IEnumerable<(string Kod, string Ad)> variantlar, string indiki, Action<string> secildi)
    {
        var yer = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        var duymeler = new List<(Button D, string Kod)>();
        foreach (var (kod, ad) in variantlar)
        {
            var d = new Button { Content = ad, Classes = { "seqment" }, [Avalonia.Automation.AutomationProperties.NameProperty] = ad };
            d.Classes.Set("secili", kod == indiki);
            d.Click += (_, _) =>
            {
                foreach (var (diger, k) in duymeler)
                {
                    diger.Classes.Set("secili", k == kod);
                }

                secildi(kod);
            };
            duymeler.Add((d, kod));
            yer.Children.Add(d);
        }

        return new Border { Classes = { "seqmentler" }, Child = yer, HorizontalAlignment = HorizontalAlignment.Left };
    }

    public static ToggleSwitch Acar(bool deyer, Action<bool> deyisdi, string ad)
    {
        var a = new ToggleSwitch { IsChecked = deyer, VerticalAlignment = VerticalAlignment.Center, [Avalonia.Automation.AutomationProperties.NameProperty] = ad };
        a.IsCheckedChanged += (_, _) => deyisdi(a.IsChecked == true);
        return a;
    }

    /// <summary>Ayar sətri: solda ad və izah, sağda idarə; darda idarə alta düşür.</summary>
    public static Control AyarSetiri(string ad, string? izah, Control idare, bool dar, Control? elave = null)
    {
        var metn = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
        metn.Children.Add(Yazi(ad, 13.5, FontWeight.SemiBold));
        if (!string.IsNullOrEmpty(izah))
        {
            metn.Children.Add(Solgun(izah, 12));
        }

        Control kok;
        if (dar)
        {
            idare.HorizontalAlignment = HorizontalAlignment.Left;
            kok = new StackPanel { Spacing = 10, Children = { metn, idare } };
        }
        else
        {
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 20 };
            idare.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(idare, 1);
            g.Children.Add(metn);
            g.Children.Add(idare);
            kok = g;
        }

        if (elave is null)
        {
            return new Border { Padding = new Thickness(18, 14), Child = kok };
        }

        return new Border { Padding = new Thickness(18, 14), Child = new StackPanel { Spacing = 10, Children = { kok, elave } } };
    }

    /// <summary>Sətirləri xətlə ayırıb bir karta yığır.</summary>
    public static Border Qrup(params Control[] setirler)
    {
        var yer = new StackPanel();
        for (var i = 0; i < setirler.Length; i++)
        {
            if (i > 0)
            {
                yer.Children.Add(new Border { Height = 1, Background = Reng.Al("Xett"), Margin = new Thickness(18, 0) });
            }

            yer.Children.Add(setirler[i]);
        }

        return Kart(yer, new Thickness(0, 2));
    }

    public static Button IkonDuymesi(string cizgi, string ad, Action is_, double olcu = 16)
    {
        var d = new Button { Classes = { "ikon" }, Content = Ikonlar.Yarat(cizgi, olcu), VerticalAlignment = VerticalAlignment.Center, [ToolTip.TipProperty] = ad, [Avalonia.Automation.AutomationProperties.NameProperty] = ad };
        d.Click += (_, _) => is_();
        return d;
    }

    /// <summary>Mətni sistem buferinə qoyur.</summary>
    public static async Task BuferYazAsync(string metn)
    {
        if (App.Cari.Bufer is { } bufer)
        {
            await bufer.SetTextAsync(metn);
        }
    }

    /// <summary>Qısa xəbər (məs. "Buferə köçürüldü"): yazı 1,6 saniyə görünür, sonra silinir.</summary>
    public static void Xeber(TextBlock yer, string metn)
    {
        yer.Text = metn;
        yer.IsVisible = true;
        var saat = new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1.6) };
        saat.Tick += (_, _) =>
        {
            saat.Stop();
            if (yer.Text == metn)
            {
                yer.Text = string.Empty;
                yer.IsVisible = false;
            }
        };
        saat.Start();
    }

    /// <summary>Siyahı sətri: bütün eni tutan düymə, solda mətn (bir sətir, qısalır), sağda solğun əlavə (vaxt).</summary>
    public static Button SiyahiSetri(string metn, string? sag, Action is_, bool kod = false)
    {
        var yazi = new TextBlock
        {
            Text = metn.ReplaceLineEndings(" · "),
            FontSize = 12.5,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            FontFamily = kod ? new FontFamily("Cascadia Mono, Consolas, Menlo, monospace") : FontFamily.Default,
        };
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
        g.Children.Add(yazi);
        if (sag is not null)
        {
            var s = Solgun(sag, 11);
            s.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(s, 1);
            g.Children.Add(s);
        }

        var d = new Button { Classes = { "setir" }, Content = g, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch, [Avalonia.Automation.AutomationProperties.NameProperty] = metn };
        d.Click += (_, _) => is_();
        return d;
    }

    /// <summary>Kartın aşağısındakı geniş ikinci dərəcəli düymə (məs. "Hamısı · Ctrl+Alt+V").</summary>
    public static Button GenisDuyme(string ad, Action is_)
    {
        var d = new Button { Classes = { "adi" }, Content = ad, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center, [Avalonia.Automation.AutomationProperties.NameProperty] = ad };
        d.Click += (_, _) => is_();
        return d;
    }

    /// <summary>Proqramın loqosu vektorla (ikon 6, "K və xətt"): tünd göy kvadrat, ağ K, sağda yaşıl xətt.</summary>
    public static Control Loqo(double olcu)
    {
        var kanva = new Canvas { Width = 64, Height = 64 };
        var fon = new Border { Width = 60, Height = 60, CornerRadius = new CornerRadius(14), Background = Reng.Al("Loqo") };
        Canvas.SetLeft(fon, 2);
        Canvas.SetTop(fon, 2);
        // "Gövdə": K-nın gövdəsi yaşıl kənar xəttidir (Side), qolları ağdır (Kod).
        var xett = new Border { Width = 7, Height = 46, CornerRadius = new CornerRadius(3.5), Background = Reng.Al("XettYasil") };
        Canvas.SetLeft(xett, 15);
        Canvas.SetTop(xett, 9);
        var k = new Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse("M44,13 L26,32 L44,51"),
            Stroke = Brushes.White,
            StrokeThickness = 7,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
        };
        kanva.Children.AddRange([fon, xett, k]);
        return new Viewbox { Width = olcu, Height = olcu, Child = kanva };
    }
}
