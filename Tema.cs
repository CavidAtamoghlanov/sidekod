using Avalonia;
using Avalonia.Styling;

namespace SideKod;

/// <summary>Mövzu: sistemə uyğun, açıq və ya tünd (ayarlarda <c>Movzu</c>). Rənglər <c>App.axaml</c>-ın iki palitrasındadır.</summary>
internal static class Tema
{
    public const string Acar = "Movzu";

    /// <summary><c>Sistem</c>, <c>Acig</c> və ya <c>Tund</c>.</summary>
    public static string Kod => Ayarlar.OxuMetn(Acar) is "Acig" or "Tund" ? Ayarlar.OxuMetn(Acar)! : "Sistem";

    public static void Tetbiq()
    {
        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = Kod switch
            {
                "Acig" => ThemeVariant.Light,
                "Tund" => ThemeVariant.Dark,
                _ => ThemeVariant.Default,
            };
        }
    }

    public static void Sec(string kod)
    {
        Ayarlar.YazMetn(Acar, kod);
        Tetbiq();
    }
}
