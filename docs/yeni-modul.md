# Yeni modul

1. `Modullar/<Ad>.cs`: `IModul`-u yazan `internal sealed` sinif. `Ad`, `Izah`, `Ikon` (`Pencere/Ikonlar.cs`-dəki cizgi; yoxdursa oraya əlavə et). Halı konstruktorda `Ayarlar.Oxu(nameof(<Ad>), standart)`-dan oxu.
2. İş seyrək timer ilə (`DispatcherTimer`, ≥ 1 san; mümkünsə 10 san+). Uzun iş varsa `async` ilə, UI axınını saxlamadan.
3. Sistemə aid iş lazımdırsa, `Platforma/IPlatforma.cs`-ə metod, həm `WindowsPlatforma`, həm `MacPlatforma`-da yazılır (olmursa, sakit `false`/boş qaytarır).
4. Mətnlər `Dil.cs`-də dörd dildə (`Dil.T`). `Veziyyet`: bir sətir; `Gostericiler`: 1–3 kafel; `Secimler`: modulun ayarları (`ModulSecimi`, açarı `<Ad>.<Ayar>`). Nəsə dəyişəndə `Deyisdi` ver, dəyişməyəndə vermə.
5. Açarı yoxdursa `AcarVar => false`. Kartda öz görünüşü: `Mezmun(panelde)`, ikon düymələri: `Duymeler`, qlobal qısayol: `Qisayol` (`ModulQisayolu`, açarı `<Ad>.Qisayol`, `QisayolSecimi.Yarat`). Məlumat faylı: `Ayarlar.FaylOxu`/`FaylYaz`.
6. `Baslat`/`Dayandir`: halı `Ayarlar.Yaz`-la saxla, `Deyisdi` ver.
7. `App.axaml.cs`-də siyahıya əlavə: `Modullar = [new EkranOyaq(), new <Ad>()]`.
8. `README.md`-nin cədvəlinə sətir, `docs/arxitektura.md`-də ayarlarının açarları, `CHANGELOG.md`, `Version`.

Menyuya, kiçik panelə və ikonun menyusuna heç nə yazılmır: modul siyahıdan özü görünür.
