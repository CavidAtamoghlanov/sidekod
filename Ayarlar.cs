using System.Text.Json;
using System.Text.Json.Nodes;

namespace SideKod;

/// <summary>
/// Kiçik ayarlar bir JSON faylında: Windows-da <c>%APPDATA%\SideKod\ayarlar.json</c>, macOS-da
/// <c>~/Library/Application Support/SideKod/ayarlar.json</c>. Açar adı <c>&lt;Modul&gt;.&lt;Ad&gt;</c>.
/// Hər yazışda fayl bütöv yenidən yazılır (kiçikdir).
/// </summary>
internal static class Ayarlar
{
    public static readonly string Qovluq = QovluguHazirla();

    /// <summary>Köhnə ad (Köməkçi) ilə saxlanmış ayarlar və məlumat ilk açılışda yeni qovluğa köçürülür (köhnə qovluq qalır).</summary>
    private static string QovluguHazirla()
    {
        var kok = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var yeni = Path.Combine(kok, "SideKod");
        var kohne = Path.Combine(kok, "Komekci");
        try
        {
            if (!Directory.Exists(yeni) && Directory.Exists(kohne))
            {
                Directory.CreateDirectory(yeni);
                foreach (var fayl in Directory.GetFiles(kohne))
                {
                    File.Copy(fayl, Path.Combine(yeni, Path.GetFileName(fayl)));
                }
            }
        }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException)
        {
            // Köçmədisə, təzə ayarlarla açılır.
        }

        return yeni;
    }

    private static readonly string Fayl = Path.Combine(Qovluq, "ayarlar.json");
    private static readonly Lock Kilid = new();
    private static readonly JsonObject Deyerler = Oxu();

    public static bool Oxu(string ad, bool standart) => Al(ad)?.GetValueKind() is JsonValueKind.True or JsonValueKind.False ? Al(ad)!.GetValue<bool>() : standart;

    public static int OxuEded(string ad, int standart) => Al(ad)?.GetValueKind() == JsonValueKind.Number ? Al(ad)!.GetValue<int>() : standart;

    public static string? OxuMetn(string ad) => Al(ad)?.GetValueKind() == JsonValueKind.String ? Al(ad)!.GetValue<string>() : null;

    public static void Yaz(string ad, bool deyer) => Qoy(ad, JsonValue.Create(deyer));

    public static void YazEded(string ad, int deyer) => Qoy(ad, JsonValue.Create(deyer));

    public static void YazMetn(string ad, string deyer) => Qoy(ad, JsonValue.Create(deyer));

    /// <summary>Modulun öz məlumat faylı (qeyd, mətnlər) ayarlar qovluğunda; yoxdursa <c>null</c>.</summary>
    public static string? FaylOxu(string ad)
    {
        try
        {
            var yol = Path.Combine(Qovluq, ad);
            return File.Exists(yol) ? File.ReadAllText(yol) : null;
        }
        catch (IOException xeta)
        {
            Jurnal.Yaz(xeta);
            return null;
        }
    }

    public static void FaylYaz(string ad, string metn)
    {
        try
        {
            Directory.CreateDirectory(Qovluq);
            File.WriteAllText(Path.Combine(Qovluq, ad), metn);
        }
        catch (IOException xeta)
        {
            Jurnal.Yaz(xeta);
        }
    }

    private static JsonNode? Al(string ad)
    {
        lock (Kilid)
        {
            return Deyerler[ad]?.DeepClone();
        }
    }

    private static void Qoy(string ad, JsonNode? deyer)
    {
        lock (Kilid)
        {
            Deyerler[ad] = deyer;
            try
            {
                Directory.CreateDirectory(Qovluq);
                File.WriteAllText(Fayl, Deyerler.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (IOException xeta)
            {
                Jurnal.Yaz(xeta);
            }
        }
    }

    private static JsonObject Oxu()
    {
        try
        {
            return File.Exists(Fayl) ? JsonNode.Parse(File.ReadAllText(Fayl)) as JsonObject ?? [] : [];
        }
        catch (Exception xeta) when (xeta is IOException or JsonException)
        {
            Jurnal.Yaz(xeta);
            return [];
        }
    }
}
