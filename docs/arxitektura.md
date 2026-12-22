# Arxitektura

## Texnologiya
C#, .NET 9, **Avalonia 12** (Fluent mövzusu): bir kod Windows və macOS-da işləyir, dizayn tam bizdədir. Pəncərələr kodda qurulur, stillər və rənglər `App.axaml`-dadır. Sistemə aid iş (siçan, boş vaxt, sistemlə başlamaq, yuxu qadağası) `Platforma/` qatındadır. Windows-da rəsm proqram rejimindədir (GPU yox): yaddaş ~170 MB-dan ~40 MB-a düşür.

## Qovluqlar
| Yer | Nədir |
| --- | --- |
| `Program.cs` | Giriş: tək nüsxə (mutex `Local\SideKod.TekNusxe`), ikinci açılış `SideKod.Goster` boru kanalı ilə birincinin pəncərəsini önə çıxarır; `--fon` pəncərəsiz başladır |
| `App.axaml`, `App.axaml.cs` | Rənglər, stillər; proqramın özü: modulların siyahısı, ikon və menyusu, böyük və kiçik görünüş arasında keçid, çıxış |
| `Ayarlar.cs` | JSON ayarlar (`Ayarlar.Qovluq`): Windows `%APPDATA%\SideKod\ayarlar.json`, Mac `~/Library/Application Support/SideKod/ayarlar.json`. Köhnə ad (Köməkçi) ilə qalmış `Komekci` qovluğu ilk açılışda köçürülür (köhnəsi silinmir); avtomatik başlama da yeni ada keçir |
| `Jurnal.cs` | Gözlənilməz xətalar `xeta.log`-a (`Ayarlar.Qovluq`, 256 KB-dan sonra təzədən), proqram yıxılmır |
| `Platforma/IPlatforma.cs` | Sistem müqaviləsi; `Platforma.Indiki` sistemə görə seçilir (`BosPlatforma`: tanınmayan sistem) |
| `Platforma/WindowsPlatforma.cs` | `GetLastInputInfo`, `SendInput`, `Run` açarı (`--fon`), `SetProcessWorkingSetSize`, kənar paneli üçün `WS_POPUP` (Windows adi pəncərəni 32 px-dən dar etmir), tam ekran yoxlaması (`GetForegroundWindow`), qısayollar (`RegisterHotKey`), bufer izləmə (`AddClipboardFormatListener`, gizli formatlar keçilir), yapışdırma (`SetForegroundWindow` + Ctrl+V) |
| `Pencere/SecimPenceresi.cs` | Bufer və hazır mətnlər üçün ümumi seçim pəncərəsi (`ISecimMenbeyi`): axtarış, siyahı, sancaq, yazma forması |
| `Platforma/MacPlatforma.cs` | `CGEventSourceSecondsSinceLastEventType`, `CGEventPost` (Əlçatanlıq icazəsi), `IOPMAssertion` (ekran yuxusuna qadağa), `~/Library/LaunchAgents` plist, Carbon `RegisterEventHotKey` (Ctrl+Option), `NSPasteboard changeCount` (1 san), `NSApp hide:` + ⌘V (`CGEvent`), `activateIgnoringOtherApps:` |
| `Modullar/IModul.cs` | Modulun müqaviləsi |
| `Modullar/<Ad>.cs` | Hər modul bir fayl |
| `Pencere/AnaPencere.cs` | Böyük pəncərə: `SplitView` menyu (hamburger), modul səhifəsi, "Ayarlar" səhifəsi; uyğunlaşma enə görə |
| `Pencere/KenarPaneli.cs` | Kənar paneli: seçilmiş ekranın kənarı boyunca xətt, siçan gələndə ekran boyu panel; sancaq, tam ekran yoxlaması (2 san) |
| `Pencere/Ikonlar.cs` | İkonların cizgiləri (`PathIcon`), vəziyyət nöqtəsi, rəngin adı ilə alınması (`Reng`) |
| `qur.ps1`, `qur-mac.sh`, `paket.ps1` | Quraşdırma (Windows, Mac) və yayım faylı (Windows üçün tək exe, `cixis/`) |
| `sidekod.ico` | Proqramın ikonu (exe-yə və resurslara yığılır) |
| `qur.ps1`, `qur-mac.sh` | Windows və Mac üçün yığma və quraşdırma |

## Axın
1. `Program` → tək nüsxə → `App` (çıxış yalnız açıq əmrlə: `ShutdownMode.OnExplicitShutdown`). `--fon`: pəncərəsiz; kiçik görünüş seçilibsə, panel açılır.
2. Hər modul öz `DispatcherTimer`-i ilə UI axınında işləyir, dəyişəndə `Deyisdi` verir.
3. Pəncərələr və ikonun menyusu `Deyisdi`-yə qulaq asır və yenilənir. Modul pəncərəni tanımır, sistemi yalnız `Platforma.Indiki` ilə.
4. Böyük pəncərənin X-i (böyük görünüşdə) üç seçim verir: kənar panelinə keçmək, tam çıxmaq, ləğv; kənar görünüşündə (ayarlar üçün açılıbsa) X pəncərəni sadəcə gizlədir və yaddaşı qaytarır; "SideKod-dan çıx" modulları dayandırır, ikonu silir, prosesi bitirir.

## Modulun müqaviləsi (`IModul`)
| Üzv | Məna |
| --- | --- |
| `Ad`, `Izah`, `Ikon` | Menyuda ad və ikon; başlıqda ad; kartda izah |
| `Isleyir` | Yaşıl/qırmızı, "İşləyir"/"Dayanıb" |
| `Veziyyet` | İndiki halın bir sətri |
| `Gostericiler` | Kafellər: ad və dəyər (son hadisə, say) |
| `Secimler` | Modulun öz ayarları (`ModulSecimi`: ad, izah, variantlar, indiki, seç); səhifədə seqment kimi |
| `Baslat()`, `Dayandir()` | Düymələr; hal `Ayarlar`-da saxlanır |
| `Deyisdi` | Hal və ya məlumat dəyişəndə; mətn dəyişməyibsə verilmir |
| `AcarVar` | Açar (Başlat/Dayandır) varmı (standart `true`; Tez qeyd və Hazır mətnlərdə yox) |
| `Duymeler` | Kartın sağında ikon düymələri (`ModulDuymesi`) |
| `Mezmun(panelde)` | Kartın içində modulun öz görünüşü (paneldə yığcam) |
| `Qisayol` | Qlobal Ctrl+Alt+hərf (`ModulQisayolu`); `App.QisayoluQur` qeyd edir |

## Ayarlar (`ayarlar.json`)
| Açar | Növ | Məna |
| --- | --- | --- |
| `Gorunus.Kicik` | bool | Kənar paneli seçilib (böyük pəncərənin yerinə) |
| `Kenar.Ekran` | ədəd | Ekranın sırası; -1 əsas ekran |
| `Kenar.Teref` | mətn | `Sol`, `Sag` (standart `Sag`; yuxarı və aşağı sonra) |
| `Kenar.Acilma` | mətn | `Ustunde` (siçan gələndə, standart), `Klik`, `Acik` (həmişə açıq). Köhnə `Kenar.Gizlenir: false` → `Acik` |
| `Kenar.TamEkran` | bool | Tam ekranlı proqramda xətt gizlənsin (standart `true`) |
| `Kenar.Qisayol` | bool | Ctrl+Alt+K (standart `true`; Windows-da `RegisterHotKey`, Mac-də Carbon, Ctrl+Option+K) |
| `Kenar.Reng` | mətn | `Veziyyet` (yaşıl/qırmızı, standart) və ya `Goy` |
| `Kenar.En` | ədəd | Açıq panelin eni, 280–420 (standart 320) |
| `Dil` | mətn | `az`, `en`, `ru`, `tr` (`Dil.cs`; yoxdursa, `az`) |
| `Movzu` | mətn | `Sistem` (standart), `Acig`, `Tund` (`Tema.cs`) |
| `Bildirisler` | bool | Bildirişlər (standart `true`) |
| `EkranOyaq.BosSaniye` | ədəd | Boşluq müddəti: 30, 60 (standart), 120, 300 |
| `EkranOyaq` | bool | Modul işləyir |
| `EkranOyaq.Son` | mətn (`s`) | Son tərpənmə |
| `EkranOyaq.BuGun` | ədəd | Son tərpənmə günündəki say |
| `BuferTarixcesi` | bool | Bufer yazılır |
| `TezQeyd.Qisayol`, `BuferTarixcesi.Qisayol`, `HazirMetnler.Qisayol` | bool | Ctrl+Alt+N / V / H (standart `true`) |

Modulların məlumatı ayrıca fayllardadır (`Ayarlar.FaylOxu`/`FaylYaz`, eyni qovluq): `qeyd.txt`, `bufer.json` (yalnız sancaqlananlar), `hazir.json`.

"Sistemlə başla" faylda deyil, sistemdədir (Windows `Run` açarı, Mac LaunchAgent).

## Yaddaş və prosessor
Gizlənəndə Windows-da `SetProcessWorkingSetSize(-1, -1)` istifadə olunmayan səhifələri qaytarır. GC iş stansiyası rejimindədir, fon GC-si yoxdur. Ölçü (Windows, 0.8): ~34 MB şəxsi.

## Dil və mövzu
Mətnlər `Dil.cs`-də dörd dildə; kod `Dil.T("acar")` ilə alır. `Dil.Deyisdi` və mövzunun dəyişməsi (`ActualThemeVariantChanged`) `App.HamisiniQur`-u çağırır: böyük pəncərə, panel və ikonun menyusu təzədən qurulur. Rənglər `App.axaml`-da iki palitrada (`Light`, `Dark`); stillər `DynamicResource` ilə, kod `Reng.Al` ilə indiki mövzudan alır.
