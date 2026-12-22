using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace SideKod.Pencere;

/// <summary>
/// Qısa bildiriş: əsas ekranın sağ aşağı küncündə kart, 5 saniyə sonra özü bağlanır, fokus oğurlamır.
/// Eyni anda biri: yenisi köhnəni bağlayır. Ayarla söndürülür (<see cref="Acar"/>).
/// </summary>
internal sealed class Bildiris : Window
{
    public const string Acar = "Bildirisler";

    private const double En = 340;
    private static Bildiris? indiki;
    private readonly DispatcherTimer saat = new() { Interval = TimeSpan.FromSeconds(5) };

    private Bildiris(string basliq, string metn, IBrush nokte)
    {
        Title = Program.Ad;
        Width = En;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        WindowDecorations = WindowDecorations.None;
        Background = Reng.Al("Kart");

        var bagla = Ui.IkonDuymesi(Ikonlar.Bagla, "✕", Close, 12);
        bagla.VerticalAlignment = VerticalAlignment.Top;
        var metnler = new StackPanel
        {
            Spacing = 3,
            Children =
            {
                Ui.Setir(7, new Avalonia.Controls.Shapes.Ellipse { Width = 8, Height = 8, Fill = nokte }, Ui.Yazi(basliq, 13.5, FontWeight.SemiBold)),
                Ui.Solgun(metn, 12),
            },
        };
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 12 };
        Grid.SetColumn(metnler, 1);
        Grid.SetColumn(bagla, 2);
        g.Children.AddRange([Ui.Loqo(30), metnler, bagla]);
        Content = new Border { BorderBrush = Reng.Al("Xett"), BorderThickness = new Thickness(1), Padding = new Thickness(14, 12, 8, 12), Child = g };

        saat.Tick += (_, _) => Close();
        SizeChanged += (_, _) => Yerlesdir();
        PointerEntered += (_, _) => saat.Stop();
        PointerExited += (_, _) => saat.Start();
        Opened += (_, _) =>
        {
            Yerlesdir();
            saat.Start();
        };
        Closed += (_, _) =>
        {
            saat.Stop();
            if (ReferenceEquals(indiki, this))
            {
                indiki = null;
            }
        };
    }

    /// <summary>Ayar açıqdırsa, bildiriş göstərir (UI axınında).</summary>
    public static void Goster(string basliq, string metn, IBrush nokte, bool mecburi = false)
    {
        if (!mecburi && !Ayarlar.Oxu(Acar, true))
        {
            return;
        }

        indiki?.Close();
        indiki = new Bildiris(basliq, metn, nokte);
        indiki.Show();
    }

    private void Yerlesdir()
    {
        if (Screens.Primary is not { } ekran)
        {
            return;
        }

        var sahe = ekran.WorkingArea;
        var m = ekran.Scaling;
        var bosluq = (int)(16 * m);
        Position = new PixelPoint(sahe.Right - (int)(ClientSize.Width * m) - bosluq, sahe.Bottom - (int)(ClientSize.Height * m) - bosluq);
    }
}
