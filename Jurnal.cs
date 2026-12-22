namespace SideKod;

/// <summary>Xətaların jurnalı: ayarların yanında <c>xeta.log</c>, 256 KB-dan böyüyəndə təzədən başlayır.</summary>
internal static class Jurnal
{
    private const long MaksimumOlcu = 256 * 1024;

    public static readonly string Fayl = Path.Combine(Ayarlar.Qovluq, "xeta.log");

    /// <summary>Xəta yazılanda (istənilən axında): bildiriş üçün.</summary>
    public static event Action? Yazildi;

    public static void Yaz(Exception? xeta)
    {
        try
        {
            Directory.CreateDirectory(Ayarlar.Qovluq);
            if (File.Exists(Fayl) && new FileInfo(Fayl).Length > MaksimumOlcu)
            {
                File.Delete(Fayl);
            }

            File.AppendAllText(Fayl, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {Program.Versiya}{Environment.NewLine}{xeta}{Environment.NewLine}{Environment.NewLine}");
            Yazildi?.Invoke();
        }
        catch (IOException)
        {
            // Jurnal yazılmırsa, proqram yenə işləyir.
        }
    }
}
