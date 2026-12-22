using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace SideKod.Platforma;

/// <summary>Windows: boş vaxt <c>GetLastInputInfo</c>, siçan <c>SendInput</c> (bütün ekranlar üzrə), başlama <c>HKCU\...\Run</c>.</summary>
[SupportedOSPlatform("windows")]
internal sealed class WindowsPlatforma : IPlatforma
{
    private const string RunAcari = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunAdi = "SideKod";
    private const string KohneRunAdi = "Komekci";

    public TimeSpan BosVaxt()
    {
        var info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>() };
        return GetLastInputInfo(ref info)
            ? TimeSpan.FromMilliseconds(unchecked((uint)Environment.TickCount - info.dwTime))
            : TimeSpan.Zero;
    }

    public void SicaniTerpet(int piksel)
    {
        if (!GetCursorPos(out var yer))
        {
            return;
        }

        Apar(yer.X - piksel, yer.Y);
        Apar(yer.X, yer.Y);
        SetCursorPos(yer.X, yer.Y);
    }

    public void EkraniOyaqSaxla(bool saxla)
    {
        // Windows-da kilid siçanın tərpənməsi ilə saxlanılır; ayrıca istək lazım deyil.
    }

    public bool SistemleBaslayir
    {
        get
        {
            using var acar = Registry.CurrentUser.OpenSubKey(RunAcari, writable: true);
            if (acar?.GetValue(KohneRunAdi) is string)
            {
                // Köhnə ad (Köməkçi): yeni yola köçürülür.
                acar.DeleteValue(KohneRunAdi, throwOnMissingValue: false);
                acar.SetValue(RunAdi, $"\"{Environment.ProcessPath}\" {Program.FonArqumenti}");
            }

            return acar?.GetValue(RunAdi) is string;
        }
        set
        {
            using var acar = Registry.CurrentUser.CreateSubKey(RunAcari);
            if (value)
            {
                acar.SetValue(RunAdi, $"\"{Environment.ProcessPath}\" {Program.FonArqumenti}");
            }
            else
            {
                acar.DeleteValue(RunAdi, throwOnMissingValue: false);
            }
        }
    }

    public void YaddasiQaytar()
    {
        using var proses = System.Diagnostics.Process.GetCurrentProcess();
        SetProcessWorkingSetSize(proses.Handle, -1, -1);
    }

    /// <summary>Siçanı bütün ekranlar üzrə mütləq nöqtəyə aparır (həqiqi giriş kimi: boş vaxt sıfırlanır).</summary>
    private static void Apar(int x, int y)
    {
        var sol = GetSystemMetrics(SM_XVIRTUALSCREEN);
        var ust = GetSystemMetrics(SM_YVIRTUALSCREEN);
        var en = Math.Max(GetSystemMetrics(SM_CXVIRTUALSCREEN) - 1, 1);
        var hun = Math.Max(GetSystemMetrics(SM_CYVIRTUALSCREEN) - 1, 1);
        var giris = new INPUT
        {
            type = INPUT_MOUSE,
            mi = new MOUSEINPUT
            {
                dx = (int)Math.Round((x - sol) * 65535.0 / en),
                dy = (int)Math.Round((y - ust) * 65535.0 / hun),
                dwFlags = MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE | MOUSEEVENTF_VIRTUALDESK,
            },
        };
        SendInput(1, [giris], Marshal.SizeOf<INPUT>());
    }

    private const int SM_XVIRTUALSCREEN = 76, SM_YVIRTUALSCREEN = 77, SM_CXVIRTUALSCREEN = 78, SM_CYVIRTUALSCREEN = 79;
    private const uint INPUT_KEYBOARD = 1, INPUT_MOUSE = 0, MOUSEEVENTF_MOVE = 0x0001, MOUSEEVENTF_ABSOLUTE = 0x8000, MOUSEEVENTF_VIRTUALDESK = 0x4000;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }

    // INPUT birləşmədir (siçan və ya klaviatura): ikisi eyni yerdən başlayır, ölçü ən böyüyünə (MOUSEINPUT) görədir.
    [StructLayout(LayoutKind.Explicit)]
    private struct INPUT
    {
        [FieldOffset(0)] public uint type;
        [FieldOffset(8)] public MOUSEINPUT mi;
        [FieldOffset(8)] public KEYBDINPUT ki;
    }

    /// <summary>Önə çıxan pəncərə (iş masası və tapşırıq paneli deyil) ekranı tam tutur.</summary>
    public bool TamEkrandir(Avalonia.PixelRect ekran)
    {
        var pencere = GetForegroundWindow();
        if (pencere == IntPtr.Zero || pencere == GetShellWindow() || !GetWindowRect(pencere, out var r))
        {
            return false;
        }

        var sinif = new System.Text.StringBuilder(32);
        GetClassName(pencere, sinif, sinif.Capacity);
        if (sinif.ToString() is "WorkerW" or "Progman" or "Shell_TrayWnd")
        {
            return false;
        }

        return r.Left <= ekran.X && r.Top <= ekran.Y && r.Right >= ekran.Right && r.Bottom >= ekran.Bottom;
    }

    /// <summary>Üslubu <c>WS_POPUP</c> edir: adi (overlapped) pəncərənin Windows-un qoyduğu ən kiçik eni yoxdur.</summary>
    public void KenarPenceresi(IntPtr pencere)
    {
        const int Uslub = -16;
        const int Popup = unchecked((int)0x80000000);
        SetWindowLong(pencere, Uslub, GetWindowLong(pencere, Uslub) | Popup);
    }

    private readonly Dictionary<int, Action> qisayollar = [];
    private IntPtr mesajPenceresi;
    private Action<bool>? buferDeyisdi;
    private IntPtr onceki;

    /// <summary>Qısayol (<c>WM_HOTKEY</c>) və bufer (<c>WM_CLIPBOARDUPDATE</c>) mesajları pəncərənin öz prosedurundan tutulur.</summary>
    public void MesajPenceresi(Avalonia.Controls.TopLevel pencere)
    {
        if (mesajPenceresi != IntPtr.Zero || pencere.TryGetPlatformHandle()?.Handle is not { } tutacaq || tutacaq == IntPtr.Zero)
        {
            return;
        }

        mesajPenceresi = tutacaq;
        Avalonia.Controls.Win32Properties.AddWndProcHookCallback(pencere, (IntPtr _, uint mesaj, IntPtr w, IntPtr _, ref bool tutuldu) =>
        {
            const uint WmHotkey = 0x0312, WmClipboardUpdate = 0x031D;
            if (mesaj == WmHotkey && qisayollar.TryGetValue((int)w, out var is_))
            {
                tutuldu = true;
                is_();
            }
            else if (mesaj == WmClipboardUpdate && buferDeyisdi is { } deyisdi)
            {
                deyisdi(BuferGizlidir());
            }

            return IntPtr.Zero;
        });
    }

    /// <summary>Ctrl+Alt+hərf: <c>RegisterHotKey</c> (təkrar basılma sayılmır).</summary>
    public bool Qisayol(int id, char herf, Action? basildi)
    {
        if (qisayollar.Remove(id))
        {
            UnregisterHotKey(mesajPenceresi, id);
        }

        if (basildi is null || mesajPenceresi == IntPtr.Zero)
        {
            return false;
        }

        const uint Ctrl = 0x2, Alt = 0x1, TekrarYox = 0x4000;
        if (!RegisterHotKey(mesajPenceresi, id, Ctrl | Alt | TekrarYox, char.ToUpperInvariant(herf)))
        {
            return false;
        }

        qisayollar[id] = basildi;
        return true;
    }

    public bool BuferIzle(Action<bool>? deyisdi)
    {
        if (mesajPenceresi == IntPtr.Zero)
        {
            return false;
        }

        if (buferDeyisdi is not null)
        {
            RemoveClipboardFormatListener(mesajPenceresi);
        }

        buferDeyisdi = deyisdi;
        return deyisdi is null || AddClipboardFormatListener(mesajPenceresi);
    }

    /// <summary>Parol menecerləri gizli kopyanı bu formatlarla işarələyir: tarixçəyə yazılmır.</summary>
    private static bool BuferGizlidir() =>
        IsClipboardFormatAvailable(RegisterClipboardFormat("ExcludeClipboardContentFromMonitorProcessing"))
        || IsClipboardFormatAvailable(RegisterClipboardFormat("Clipboard Viewer Ignore"))
        || IsClipboardFormatAvailable(RegisterClipboardFormat("CanIncludeInClipboardHistory"));

    public Avalonia.PixelPoint? SicanYeri() => GetCursorPos(out var yer) ? new Avalonia.PixelPoint(yer.X, yer.Y) : null;

    public void OneCixart(Avalonia.Controls.TopLevel pencere)
    {
        if (pencere.TryGetPlatformHandle()?.Handle is { } tutacaq && tutacaq != IntPtr.Zero)
        {
            SetForegroundWindow(tutacaq);
        }
    }

    public void OncekiniYaddaSaxla() => onceki = GetForegroundWindow();

    /// <summary>Əvvəlki pəncərəni önə qaytarır, fokus keçəndən sonra Ctrl+V göndərir.</summary>
    public async Task YapisdirAsync()
    {
        if (onceki != IntPtr.Zero)
        {
            SetForegroundWindow(onceki);
        }

        await Task.Delay(120);
        const ushort Ctrl = 0x11, V = 0x56;
        const uint Burax = 0x0002;
        INPUT Duyme(ushort kod, uint bayraq) => new() { type = INPUT_KEYBOARD, ki = new KEYBDINPUT { wVk = kod, dwFlags = bayraq } };
        INPUT[] girisler = [Duyme(Ctrl, 0), Duyme(V, 0), Duyme(V, Burax), Duyme(Ctrl, Burax)];
        SendInput((uint)girisler.Length, girisler, Marshal.SizeOf<INPUT>());
    }

    [DllImport("user32.dll")] private static extern bool AddClipboardFormatListener(IntPtr window);
    [DllImport("user32.dll")] private static extern bool RemoveClipboardFormatListener(IntPtr window);
    [DllImport("user32.dll")] private static extern bool IsClipboardFormatAvailable(uint format);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern uint RegisterClipboardFormat(string name);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr window, int id);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr window, out RECT rect);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr window, System.Text.StringBuilder name, int size);
    [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr window, int index);
    [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr window, int index, int value);
    [DllImport("user32.dll")] private static extern bool GetLastInputInfo(ref LASTINPUTINFO info);
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT point);
    [DllImport("user32.dll")] private static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] private static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll", SetLastError = true)] private static extern uint SendInput(uint count, INPUT[] inputs, int size);
    [DllImport("kernel32.dll")] private static extern bool SetProcessWorkingSetSize(IntPtr process, nint min, nint max);
}
