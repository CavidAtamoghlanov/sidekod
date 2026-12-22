using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace SideKod.Platforma;

/// <summary>
/// macOS: boş vaxt <c>CGEventSourceSecondsSinceLastEventType</c>; ekran <c>IOPMAssertion</c> ("PreventUserIdleDisplaySleep")
/// ilə oyaq saxlanılır, siçan isə <c>CGEventPost</c> ilə tərpədilir (bunun üçün Sistem Ayarları → Məxfilik → Əlçatanlıq-da
/// SideKod-a icazə lazımdır; icazəsiz də ekran oyaq qalır). Başlama: <c>~/Library/LaunchAgents/az.protokod.sidekod.plist</c>.
/// </summary>
[SupportedOSPlatform("macos")]
internal sealed class MacPlatforma : IPlatforma
{
    private const string CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";
    private const string CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
    private const string IOKit = "/System/Library/Frameworks/IOKit.framework/IOKit";
    private const string Etiket = "az.protokod.sidekod";

    private uint istek;

    private static string AgentFayli => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "LaunchAgents", Etiket + ".plist");

    public TimeSpan BosVaxt() => TimeSpan.FromSeconds(CGEventSourceSecondsSinceLastEventType(kCGEventSourceStateHIDSystemState, kCGAnyInputEventType));

    public void SicaniTerpet(int piksel)
    {
        var hadise = CGEventCreate(IntPtr.Zero);
        if (hadise == IntPtr.Zero)
        {
            return;
        }

        var yer = CGEventGetLocation(hadise);
        CFRelease(hadise);
        Apar(new CGPoint(yer.X - piksel, yer.Y));
        Apar(yer);
    }

    public void EkraniOyaqSaxla(bool saxla)
    {
        if (saxla && istek == 0)
        {
            var nov = CFStringCreateWithCString(IntPtr.Zero, "PreventUserIdleDisplaySleep", kCFStringEncodingUTF8);
            var ad = CFStringCreateWithCString(IntPtr.Zero, "SideKod: ekranı oyaq saxla", kCFStringEncodingUTF8);
            IOPMAssertionCreateWithName(nov, kIOPMAssertionLevelOn, ad, out istek);
            CFRelease(nov);
            CFRelease(ad);
        }
        else if (!saxla && istek != 0)
        {
            IOPMAssertionRelease(istek);
            istek = 0;
        }
    }

    public bool SistemleBaslayir
    {
        get
        {
            // Köhnə ad (Köməkçi): agent yeni adla yazılır.
            var kohne = Path.Combine(Path.GetDirectoryName(AgentFayli)!, "az.protokod.komekci.plist");
            if (File.Exists(kohne))
            {
                File.Delete(kohne);
                SistemleBaslayir = true;
            }

            return File.Exists(AgentFayli);
        }
        set
        {
            if (!value)
            {
                File.Delete(AgentFayli);
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(AgentFayli)!);
            File.WriteAllText(AgentFayli, $"""
                <?xml version="1.0" encoding="UTF-8"?>
                <!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
                <plist version="1.0">
                <dict>
                  <key>Label</key><string>{Etiket}</string>
                  <key>ProgramArguments</key><array><string>{Environment.ProcessPath}</string><string>{Program.FonArqumenti}</string></array>
                  <key>RunAtLoad</key><true/>
                </dict>
                </plist>
                """);
        }
    }

    public void YaddasiQaytar()
    {
        // macOS yaddaşı özü idarə edir.
    }

    // ----- Qısayollar: Carbon RegisterEventHotKey (Əlçatanlıq icazəsi istəmir) -----
    private readonly Dictionary<int, (IntPtr Ref, Action Is)> qisayollar = [];
    private HotKeyHandler? isleyici;

    public bool Qisayol(int id, char herf, Action? basildi)
    {
        if (qisayollar.Remove(id, out var kohne))
        {
            UnregisterEventHotKey(kohne.Ref);
        }

        if (basildi is null || !MacKodlari.TryGetValue(char.ToUpperInvariant(herf), out var kod))
        {
            return false;
        }

        if (isleyici is null)
        {
            isleyici = (_, hadise, _) =>
            {
                var hk = default(EventHotKeyID);
                if (GetEventParameter(hadise, kEventParamDirectObject, typeEventHotKeyID, IntPtr.Zero, (uint)Marshal.SizeOf<EventHotKeyID>(), IntPtr.Zero, ref hk) == 0
                    && qisayollar.TryGetValue((int)hk.Id, out var q))
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(q.Is);
                }

                return 0;
            };
            var nov = new EventTypeSpec { Sinif = kEventClassKeyboard, Nov = kEventHotKeyPressed };
            InstallEventHandler(GetApplicationEventTarget(), Marshal.GetFunctionPointerForDelegate(isleyici), 1, ref nov, IntPtr.Zero, IntPtr.Zero);
        }

        const uint Control = 0x1000, Option = 0x0800;
        var adi = new EventHotKeyID { Imza = 0x4B4D4B43, Id = (uint)id };
        if (RegisterEventHotKey(kod, Control | Option, adi, GetApplicationEventTarget(), 0, out var r) != 0)
        {
            return false;
        }

        qisayollar[id] = (r, basildi);
        return true;
    }

    /// <summary>ANSI klaviaturada hərflərin virtual kodları.</summary>
    private static readonly Dictionary<char, uint> MacKodlari = new()
    {
        ['A'] = 0, ['S'] = 1, ['D'] = 2, ['F'] = 3, ['H'] = 4, ['G'] = 5, ['Z'] = 6, ['X'] = 7, ['C'] = 8, ['V'] = 9, ['B'] = 11,
        ['Q'] = 12, ['W'] = 13, ['E'] = 14, ['R'] = 15, ['Y'] = 16, ['T'] = 17, ['O'] = 31, ['U'] = 32, ['I'] = 34, ['P'] = 35,
        ['L'] = 37, ['J'] = 38, ['K'] = 40, ['N'] = 45, ['M'] = 46,
    };

    // ----- Bufer: NSPasteboard-un changeCount-u saniyədə bir yoxlanır (macOS bildiriş vermir) -----
    private Avalonia.Threading.DispatcherTimer? buferSaati;
    private long buferSayi;

    public bool BuferIzle(Action<bool>? deyisdi)
    {
        buferSaati?.Stop();
        buferSaati = null;
        if (deyisdi is null)
        {
            return true;
        }

        var lovhe = Msg(Sinif("NSPasteboard"), "generalPasteboard");
        buferSayi = MsgLong(lovhe, "changeCount");
        buferSaati = new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        buferSaati.Tick += (_, _) =>
        {
            var say = MsgLong(lovhe, "changeCount");
            if (say != buferSayi)
            {
                buferSayi = say;
                deyisdi(LovheGizlidir(lovhe));
            }
        };
        buferSaati.Start();
        return true;
    }

    /// <summary>Parol menecerləri gizli kopyanı "org.nspasteboard.ConcealedType" (və ya Transient) növü ilə işarələyir.</summary>
    private static bool LovheGizlidir(IntPtr lovhe)
    {
        var novler = Msg(lovhe, "types");
        foreach (var ad in new[] { "org.nspasteboard.ConcealedType", "org.nspasteboard.TransientType" })
        {
            var metn = CFStringCreateWithCString(IntPtr.Zero, ad, kCFStringEncodingUTF8);
            var var_ = novler != IntPtr.Zero && MsgBool(novler, Sel("containsObject:"), metn);
            CFRelease(metn);
            if (var_)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>SideKod-u gizlədir (fokus əvvəlki proqrama qayıdır), sonra ⌘V göndərir.</summary>
    public async Task YapisdirAsync()
    {
        MsgObj(Msg(Sinif("NSApplication"), "sharedApplication"), Sel("hide:"), IntPtr.Zero);
        await Task.Delay(200);
        const ushort V = 9;
        const ulong Command = 0x100000;
        foreach (var basili in new[] { true, false })
        {
            var hadise = CGEventCreateKeyboardEvent(IntPtr.Zero, V, basili);
            if (hadise == IntPtr.Zero)
            {
                return;
            }

            CGEventSetFlags(hadise, Command);
            CGEventPost(kCGHIDEventTap, hadise);
            CFRelease(hadise);
        }
    }

    public void OneCixart(Avalonia.Controls.TopLevel pencere) =>
        objc_msgSend_byte(Msg(Sinif("NSApplication"), "sharedApplication"), Sel("activateIgnoringOtherApps:"), 1);

    private static IntPtr Sinif(string ad) => objc_getClass(ad);

    private static IntPtr Sel(string ad) => sel_registerName(ad);

    private static IntPtr Msg(IntPtr hedef, string secici) => objc_msgSend(hedef, Sel(secici));

    private static long MsgLong(IntPtr hedef, string secici) => objc_msgSend_long(hedef, Sel(secici));

    private static bool MsgBool(IntPtr hedef, IntPtr secici, IntPtr arq) => objc_msgSend_bool(hedef, secici, arq) != 0;

    private static void MsgObj(IntPtr hedef, IntPtr secici, IntPtr arq) => objc_msgSend_obj(hedef, secici, arq);

    private static void Apar(CGPoint yer)
    {
        var hadise = CGEventCreateMouseEvent(IntPtr.Zero, kCGEventMouseMoved, yer, kCGMouseButtonLeft);
        if (hadise == IntPtr.Zero)
        {
            return;
        }

        CGEventPost(kCGHIDEventTap, hadise);
        CFRelease(hadise);
    }

    private const int kCGEventSourceStateHIDSystemState = 1;
    private const uint kCGAnyInputEventType = uint.MaxValue;
    private const uint kCGEventMouseMoved = 5;
    private const uint kCGMouseButtonLeft = 0;
    private const uint kCGHIDEventTap = 0;
    private const uint kCFStringEncodingUTF8 = 0x08000100;
    private const uint kIOPMAssertionLevelOn = 255;

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct CGPoint(double X, double Y);

    [StructLayout(LayoutKind.Sequential)]
    private struct EventHotKeyID { public uint Imza; public uint Id; }

    [StructLayout(LayoutKind.Sequential)]
    private struct EventTypeSpec { public uint Sinif; public uint Nov; }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int HotKeyHandler(IntPtr cagiran, IntPtr hadise, IntPtr melumat);

    private const string Carbon = "/System/Library/Frameworks/Carbon.framework/Carbon";
    private const string ObjC = "/usr/lib/libobjc.A.dylib";
    private const uint kEventClassKeyboard = 0x6B657962; // 'keyb'
    private const uint kEventHotKeyPressed = 5;
    private const uint kEventParamDirectObject = 0x2D2D2D2D; // '----'
    private const uint typeEventHotKeyID = 0x686B6964; // 'hkid'

    [DllImport(Carbon)] private static extern IntPtr GetApplicationEventTarget();
    [DllImport(Carbon)] private static extern int InstallEventHandler(IntPtr target, IntPtr handler, uint count, ref EventTypeSpec types, IntPtr data, IntPtr outRef);
    [DllImport(Carbon)] private static extern int RegisterEventHotKey(uint code, uint modifiers, EventHotKeyID id, IntPtr target, uint options, out IntPtr outRef);
    [DllImport(Carbon)] private static extern int UnregisterEventHotKey(IntPtr hotKey);
    [DllImport(Carbon)] private static extern int GetEventParameter(IntPtr evt, uint name, uint type, IntPtr outType, uint size, IntPtr outSize, ref EventHotKeyID data);
    [DllImport(ObjC)] private static extern IntPtr objc_getClass(string name);
    [DllImport(ObjC)] private static extern IntPtr sel_registerName(string name);
    [DllImport(ObjC)] private static extern IntPtr objc_msgSend(IntPtr target, IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern long objc_msgSend_long(IntPtr target, IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern byte objc_msgSend_bool(IntPtr target, IntPtr selector, IntPtr arg);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern void objc_msgSend_obj(IntPtr target, IntPtr selector, IntPtr arg);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern void objc_msgSend_byte(IntPtr target, IntPtr selector, byte arg);
    [DllImport(CoreGraphics)] private static extern IntPtr CGEventCreateKeyboardEvent(IntPtr source, ushort key, bool down);
    [DllImport(CoreGraphics)] private static extern void CGEventSetFlags(IntPtr evt, ulong flags);

    [DllImport(CoreGraphics)] private static extern double CGEventSourceSecondsSinceLastEventType(int state, uint eventType);
    [DllImport(CoreGraphics)] private static extern IntPtr CGEventCreate(IntPtr source);
    [DllImport(CoreGraphics)] private static extern CGPoint CGEventGetLocation(IntPtr evt);
    [DllImport(CoreGraphics)] private static extern IntPtr CGEventCreateMouseEvent(IntPtr source, uint type, CGPoint position, uint button);
    [DllImport(CoreGraphics)] private static extern void CGEventPost(uint tap, IntPtr evt);
    [DllImport(CoreFoundation)] private static extern void CFRelease(IntPtr obj);
    [DllImport(CoreFoundation)] private static extern IntPtr CFStringCreateWithCString(IntPtr allocator, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, uint encoding);
    [DllImport(IOKit)] private static extern int IOPMAssertionCreateWithName(IntPtr type, uint level, IntPtr name, out uint id);
    [DllImport(IOKit)] private static extern int IOPMAssertionRelease(uint id);
}
