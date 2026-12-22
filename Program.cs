using System.IO.Pipes;
using Avalonia;

namespace SideKod;

internal static class Program
{
    public const string FonArqumenti = "--fon";
    /// <summary>Proqramın adı: başlıqlarda, ikonda, menyuda.</summary>
    public const string Ad = "SideKod";

    private const string TekNusxe = @"Local\SideKod.TekNusxe";
    private const string GosterBorusu = "SideKod.Goster";

    public static string Versiya { get; } = typeof(Program).Assembly.GetName().Version?.ToString(3) ?? "0";

    /// <summary>Proqramın son yeniləndiyi (quraşdırıldığı) an: faylın tarixi.</summary>
    public static DateTime Yenilendi { get; } = File.GetLastWriteTime(Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "SideKod"));

    [STAThread]
    public static void Main(string[] args)
    {
        // Eyni anda bir nüsxə. İkinci açılış (Start menyusu, Dock) birincinin pəncərəsini önə çıxarır və bağlanır.
        using var tek = new Mutex(true, TekNusxe, out var birinci);
        if (!birinci)
        {
            try
            {
                using var boru = new NamedPipeClientStream(".", GosterBorusu, PipeDirection.Out);
                boru.Connect(1000);
            }
            catch (Exception xeta) when (xeta is IOException or TimeoutException)
            {
                // Birinci nüsxə cavab vermir: sakitcə çıxırıq.
            }

            return;
        }

        AppDomain.CurrentDomain.UnhandledException += (_, e) => Jurnal.Yaz(e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => Jurnal.Yaz(e.Exception);
        _ = Task.Run(GozleAsync);

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args, Avalonia.Controls.ShutdownMode.OnExplicitShutdown);
    }

    /// <summary>Windows-da proqram çəkilişi (GPU yox): sadə ekranlar üçün kifayətdir, yaddaşı xeyli az tutur.</summary>
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .With(new Win32PlatformOptions { RenderingMode = [Win32RenderingMode.Software] })
        .LogToTrace();

    /// <summary>İkinci nüsxənin "göstər" siqnalını gözləyir.</summary>
    private static async Task GozleAsync()
    {
        while (true)
        {
            try
            {
                await using var boru = new NamedPipeServerStream(GosterBorusu, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                await boru.WaitForConnectionAsync();
                Avalonia.Threading.Dispatcher.UIThread.Post(() => (Application.Current as App)?.Goster());
            }
            catch (IOException xeta)
            {
                Jurnal.Yaz(xeta);
                await Task.Delay(1000);
            }
        }
    }
}
