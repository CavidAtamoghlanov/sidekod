# Dizayn

## Rənglər (`App.axaml`, iki palitra)
| Ad | Açıq | Tünd | Harada |
| --- | --- | --- | --- |
| `Fon` / `Nav` | #F4F6FA / #FBFCFE | #0B1220 / #0E1628 | Pəncərə və panel fonu / sol menyu |
| `Kart` / `KartIkinci` | ağ / #F1F4F9 | #131C30 / #1A2540 | Kart / kafel, seqment qutusu |
| `Xett` | #E3E8EF | #24314C | Çərçivə, ayırıcı |
| `Yazi` / `Solgun` | #0F172A / #64748B | #E6EBF3 / #94A3B8 | Mətn / ikinci dərəcəli |
| `Esas` / `EsasAciq` / `EsasYazi` | #2563EB / #E0EAFF / #1D4ED8 | #3B82F6 / #1B2B52 / #93C5FD | Vurğu, açar; seçilmiş bənd; ikon kafeli |
| `Yasil(Aciq)` / `Qirmizi(Aciq)` / `Sari(Aciq)` | | | Nişanlar, çıxış, qonşu monitor xəbərdarlığı |
| `XettYasil` / `XettQirmizi` / `XettGoy` | #22C55E / #EF4444 / #3B82F6 | eyni | Kənar xətti, vəziyyət nöqtəsi |
| `Loqo` | #16233B | eyni | Loqonun fonu |

Şrift: Segoe UI Variable Text, Segoe UI (Windows), SF Pro Text (Mac). Fluent vurğusu #2563EB. Stillər: `Button.nav` (`.secili`, `.cixis`), `Button.ikon` (`.secili`), `Border.seqmentler` + `Button.seqment` (`.secili`), `Button.adi`, `Button.dilKarti` (`.secili`), `TextBlock.basliq/.solgun/.bolme`, `Border.kart`, `Border.kutu`, `ToggleSwitch` (yazısız). Kərpiclər `Pencere/Ui.cs`-də: `Kart`, `Nisan`, `IkonKafeli`, `Seqment`, `Acar`, `AyarSetiri`, `Qrup`, `Loqo` (ikon 6 vektorla).

## Loqo
"Gövdə": tünd kafel (#16233B, künc 14), K-nın gövdəsi yaşıl kənar xətti (#22C55E, Side), qolları ağ (Kod); 64 şəbəkəsində, xətt 7. Kodda `Ui.Loqo`, fayl `sidekod.ico` (`alet/ikon.ps1 -Cixis sidekod.ico`).

## İkonlar (`Pencere/Ikonlar.cs`)
Ölçü 16 (paneldə 13–16). Hər bəndin öz ikonu: `Menyu`, modul (`Monitor` və s.), `Kenar`, `Ayarlar`, `Gunes` (görünüş), `Melumat` (haqqında), `KicikGorunus`, `Cixis`, `Sancaq`, `Boyut`, `Bagla`. Menyuda modulun ikonunun küncündə vəziyyət nöqtəsi. Proqramın ikonu: `sidekod.ico`, `alet/ikon.ps1` ilə yaradılır (16–256 px).

## Vəziyyətin dili
- İşləyir: yaşıl nöqtə, açıq yaşıl fonda "İşləyir" nişanı, açar açıq.
- Dayanıb: qırmızı nöqtə, açıq qırmızı fonda "Dayanıb", açar bağlı.
- Eyni dil menyuda, paneldə, bildirişdə və ikonun menyusunda.

## Uyğunlaşma (`AnaPencere`)
| En | Menyu | Nə olur |
| --- | --- | --- |
| ≥ 680 | yanda, daim açıq (232 px) | Loqo, "MODULLAR", ayırıcı, "Ayarlar" (bir bənd; səhifənin yuxarısında bölmələr: Kənar paneli, Ümumi, Görünüş və dil, Haqqında), aşağıda "Kənar paneli →", "SideKod-dan çıx" |
| < 680 | gizli | Yuxarıda zolaq: hamburger, loqo, ad; menyu üstdə açılır. Kənar boşluq 32 → 16 |
| səhifə < 540 | | Ayar sətrində idarə yazının altına düşür; kafellər bir sütunda |
| 380 | | Ən kiçik en (`MinWidth`) |

Pəncərə 900×620, səhifə ən çox 760 px, başlıq 22.

## Kənar paneli
- **İki pəncərə:** 6 px enində xətt pəncərəsi (yeri dəyişmir) və ondan içəridə üzən panel pəncərəsi (ölçüsü dəyişmir, bağlıykən gizlidir). Hover zamanı pəncərə ölçüsü dəyişmir, ona görə titrəmə olmur.
- **Bağlı:** seçilmiş kənar boyunca 3 px xətt (üstünə gələndə 6 px, parıltı ilə), iş sahəsinin yuxarısından tapşırıq panelinə qədər (boşluqsuz). Rəng: `XettYasil` (hamısı işləyir), `XettQirmizi` (nəsə dayanıb) və ya həmişə `XettGoy`.
- **Açılma (`Kenar.Acilma`):** siçan gələndə (100 ms; panel kənardan 200 ms-də, `SplineEasing(.2,.8,.2,1)`, sürüşüb şəffaflıqdan gəlir, bağlananda geri sürüşür), kliklə və ya həmişə açıq. Ctrl+Alt+K açıb sancaqlayır, yenə basanda bağlayır.
- **Açıq:** en `Kenar.En` (320), kənardan 8 px aralı üzən kart (künc 14, kölgə), fon `Nav`. Yuxarıda loqo, "SideKod", xülasə ("1 modul · hamısı işləyir"), sancaq, dişli (ayarlar ayrıca pəncərədə, panel yerində qalır); "MODULLAR"; hər modul kartda (ikon kafeli, ad, nişan, açar; hal sətri; iki kafel); "Modullar"; kartda `Duymeler`, `Mezmun`; aşağıda versiya, "Böyük pəncərə", çıxış.
- Siçan çıxanda 400 ms sonra bağlanır; sancaq açıq saxlayır; Esc bağlayır. Tam ekranlı proqramda bağlı xətt gizlənir (`Kenar.TamEkran`).
- Kənarın yanında başqa monitor varsa, ayarlarda sarı xəbərdarlıq (siçan orada dayanmır).

## Seçim pəncərəsi (`SecimPenceresi`)
440×560, siçanın olduğu ekranın ortasında, həmişə üstdə. Başlıq, say, "+ Yeni", axtarış; "Sancaqlanmış" və "Son" bölmələri. ↑↓, Enter (yapışdırır), 1–9 (axtarış boşdursa), Del, Ctrl+P, F2, Esc. Fokus itəndə bağlanır (forma açıq deyilsə).

## Təsdiq
Kiçik təsdiq pəncərəsi (`Pencere/Tesdiq.cs`), çağıran pəncərənin (böyük pəncərə və ya kənar paneli) **ekranının ortasında**: loqo, sual, izah, solda "Ləğv et", sağda seçimlər. Çıxışda: qırmızı "Çıx" (`Button.tehluke`). Böyük pəncərənin X-ində: "Pəncərə bağlansın?", qırmızı "SideKod-dan çıx" və mavi "Kənar panelinə keç" (`Button.esas`). Enter sonuncu (təhlükəsiz) seçim, Esc ləğv.

## Bildiriş
Əsas ekranın sağ aşağı küncündə kart (loqo, nöqtə, başlıq, mətn, ✕), 5 san sonra bağlanır (siçan üstündə olanda gözləyir), fokus oğurlamır. Modulun halı dəyişəndə (heç bir pəncərə görünmürsə) və xəta yazılanda.

## Yeni ümumi əməl
Bütün modullara aid əməl menyunun aşağı hissəsinə ("Ayarlar"-ın yanına), öz ikonu ilə. Modula aid düymə kartın içinə.
