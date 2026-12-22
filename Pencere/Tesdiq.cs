using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;

namespace SideKod.Pencere;

/// <summary>Təsdiq pəncərəsinin bir düyməsi: yazı, stil sinfi (<c>adi</c>, <c>esas</c>, <c>tehluke</c>) və işi.</summary>
internal sealed record Secim(string Ad, string Sinif, Action Is);

/// <summary>
/// Kiçik təsdiq pəncərəsi: loqo, sual, izah, solda "Ləğv et", sağda seçimlər. Çağıran pəncərənin ekranının ortasında
/// (böyük pəncərə və ya kənar paneli hansı monitordadırsa), hər şeyin üstündə.
/// Esc ləğv, Enter sonuncu seçim. Eyni anda biri.
/// </summary>
internal sealed class Tesdiq : Window
{
    private static Tesdiq? indiki;

    private readonly Screen? ekran;

    private Tesdiq(string sual, string metn, IReadOnlyList<Secim> secimler, Window? yaxin)
    {
        Title = Program.Ad;
        Width = secimler.Count > 1 ? 480 : 400;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        Topmost = true;
        ShowInTaskbar = false;
        WindowDecorations = WindowDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        Background = Reng.Al("Kart");

        var legv = new Button { Content = Dil.T("legv"), Classes = { "adi", "boyuk" }, [Avalonia.Automation.AutomationProperties.NameProperty] = Dil.T("legv") };
        legv.Click += (_, _) => Close();
        var sag = new List<Control>();
        foreach (var secim in secimler)
        {
            var duyme = new Button { Content = secim.Ad, Classes = { secim.Sinif }, [Avalonia.Automation.AutomationProperties.NameProperty] = secim.Ad };
            duyme.Click += (_, _) => Sec(secim);
            sag.Add(duyme);
        }

        var sagSetir = Ui.Setir(10, sag.ToArray());
        var duymeler = new DockPanel { LastChildFill = false };
        DockPanel.SetDock(legv, Dock.Left);
        DockPanel.SetDock(sagSetir, Dock.Right);
        duymeler.Children.Add(legv);
        duymeler.Children.Add(sagSetir);

        var ust = Ui.Setir(14, Ui.Loqo(40), Ui.Yazi(sual, 16, FontWeight.SemiBold));
        var izah = Ui.Solgun(metn, 13);
        Content = new Border
        {
            BorderBrush = Reng.Al("Xett"),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(22, 20, 20, 18),
            Child = new StackPanel { Spacing = 14, Children = { ust, izah, duymeler } },
        };

        // Ekran: çağıran pəncərənin monitoru; o gizlidirsə, son durduğu yer; heç biri yoxdursa, əsas ekran.
        if (yaxin is not null)
        {
            ekran = (yaxin.IsVisible ? Screens.ScreenFromWindow(yaxin) : null) ?? Screens.ScreenFromPoint(yaxin.Position);
        }

        ekran ??= Screens.Primary;
        if (ekran is not null)
        {
            // Hündürlük hələ bilinmir: təxmini ortaya qoyulur, ölçü bilinəndə dəqiqləşir.
            Position = Orta(ekran, Width, 190);
        }

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                Close();
            }
            else if (e.Key == Key.Enter)
            {
                Sec(secimler[^1]);
            }
        };
        // Açılanda hündürlük hələ yekun deyil (SizeToContent sonra hesablanır): ölçü dəyişdikcə ortaya qayıdır.
        SizeChanged += (_, e) =>
        {
            if (ekran is not null)
            {
                Position = Orta(ekran, e.NewSize.Width, e.NewSize.Height);
            }
        };
        Opened += (_, _) =>
        {
            Activate();
            legv.Focus();
        };
        Closed += (_, _) =>
        {
            if (ReferenceEquals(indiki, this))
            {
                indiki = null;
            }
        };
    }

    private void Sec(Secim secim)
    {
        Close();
        secim.Is();
    }

    /// <summary>Ölçüsü DIP-lə verilən pəncərənin ekranın iş sahəsinin ortasındakı yeri (piksellə).</summary>
    private static PixelPoint Orta(Screen ekran, double en, double hundurluk)
    {
        var sahe = ekran.WorkingArea;
        var olcu = ekran.Scaling;
        return new PixelPoint(
            sahe.X + (int)((sahe.Width - en * olcu) / 2),
            sahe.Y + (int)((sahe.Height - hundurluk * olcu) / 2));
    }

    /// <summary>Sual verir; <paramref name="yaxin"/> hansı ekrandadırsa, orada açılır.</summary>
    public static void Sor(string sual, string metn, Window? yaxin, params Secim[] secimler)
    {
        if (indiki is not null)
        {
            indiki.Activate();
            return;
        }

        indiki = new Tesdiq(sual, metn, secimler, yaxin);
        indiki.Show();
    }
}
