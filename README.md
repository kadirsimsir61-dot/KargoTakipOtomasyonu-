# Kargo ve Teslimat Takip Otomasyonu

MSSQL + C# WinForms (.NET Framework 4.8) ile geliştirilmiş, tek ekranlı ve sunuma hazır bir kargo/teslimat takip uygulaması.

## Özellikler
- **Tek ekran**: Sol menü, 6 KPI kartı, işlem formu, arama/filtre çubuğu, JOIN'li kargo listesi ve altta SP/Log durum şeridi.
- **Tema**: Koyu lacivert / turuncu kurumsal görünüm.
- **Veritabanı**: `KargoTakipDB` (3NF, PK/FK, UNIQUE, CHECK, index).
- **Güvenlik/Mimari**: C# tarafında inline SQL yok; tüm işlemler `Stored Procedure` üzerinden (`CommandType.StoredProcedure`). Bağlantı dizesi sadece `App.config` içindeki `KargoDB` alanında.
- **İş kuralları**: `trg_Kargolar_Kontrol` trigger'ı ücret `<= 0` olduğunda `THROW 50001` ile işlemi geri alır; ücret/durum güncellemelerinde `KargoLog` tablosuna kayıt yazar.
- **Kullanıcı deneyimi**: Şehir filtresi şubeleri ve listeyi günceller, grid satır seçimi formu doldurur, seçimsiz güncelleme/silme uyarısı, silme onayı ve `try/catch` ile kullanıcı dostu hata mesajları.

## v2.0 Güncellemeleri

- **Veritabanı**
  - `Kargolar` tablosuna `Desi` (`DECIMAL(6,2)`, varsayılan `1.00`, `CHECK Desi > 0`) ve `Oncelik` (`NVARCHAR(20)`, varsayılan `N'Standart'`, izinli değerler: `Standart`, `Ekspres`, `Kırılabilir`) alanları eklendi.
  - Yeni view: `dbo.vw_SehirOzetRaporu` — şehir bazında `ToplamKargo`, `TeslimEdilen`, `ToplamCiro`, `OrtalamaUcret` hesaplar.
  - Trigger `trg_Kargolar_Kontrol` artık `AFTER INSERT, UPDATE, DELETE`: `Ucret <= 0` için `THROW 50001`, `Desi <= 0` için `THROW 50002`; `DELETE` işleminde silinen kargonun son durum/ücreti `Islem = N'Silme'` olarak loglanır.
  - `sp_KargoListele` artık `@Sehir`, `@DurumId`, `@Arama` parametrelerini destekler ve `Desi`, `Oncelik` sütunlarını döndürür.
  - `sp_KargoEkle` / `sp_KargoGuncelle` `@Desi`, `@Oncelik` parametrelerini alır.
  - Yeni SP: `sp_SehirRaporu` (view üzerinden şehir özeti).
  - `sp_DashboardOzet` artık `ToplamKargoSayisi` ve `ToplamCiro` döndürür.
  - Seed verileri Desi/Öncelik alanlarıyla güncellendi; `IX_Kargolar_Oncelik` indexi eklendi.
  - **Mimari korundu:** C# tarafında inline SQL yok, tüm çağrılar `CommandType.StoredProcedure`, bağlantı dizesi yalnızca `App.config` > `KargoDB`.

- **Arayüz (tek ekran, koyu lacivert/turuncu tema korundu)**
  - Sol menüye **Şehir Raporu** sekmesi eklendi (`sp_SehirRaporu` sonucunu grid'de gösterir).
  - Üst form alanına **Desi** ve **Öncelik** girdileri eklendi; grid satır seçiminde bu alanlar da doldurulur.
  - Grid üstüne canlı arama/filtre çubuğu eklendi: Takip No / Alıcı Adı arama, Durum filtresi (Tümü + durumlar), Ara, Filtreleri Sıfırla.
  - **CSV Dışa Aktar** eklendi: açık tablo (Kargolar / Loglar / Şehir Raporu) `SaveFileDialog` ile UTF-8 CSV olarak kaydedilir.
  - Durum hücresi koşullu renklendirildi: Teslim Edildi = yeşil, Dağıtımda = turuncu, Yolda = açık mavi, Şubede = sarı, Hazırlanıyor = gri.
  - KPI kartları 6'ya çıkarıldı: Aktif Şube Sayısı, Durum Sayısı, **Toplam Kargo Sayısı**, **Toplam Ciro (₺)**, Ortalama Ücret, Son Güncelleme.
  - `HataMesaji` metodu 50002 (Desi) trigger hatası için kullanıcı dostu Türkçe mesajla güncellendi.
  - UI yerleşim/taşma (clipping/overflow) hataları giderildi: başlık, KPI, işlem ve filtre panelleri ile grid sütun hizalaması düzenlendi.

## Ekran Görüntüleri

![Kargo listesi - filtreler, Desi/Öncelik ve 6 KPI kartı](docs/ekran-01-kargo-listesi.png)

![Şehir Raporu - vw_SehirOzetRaporu / sp_SehirRaporu](docs/ekran-02-sehir-raporu.png)

![SP / Log Özeti - trg_Kargolar_Kontrol kayıtları](docs/ekran-03-log-ozeti.png)

## Proje Yapısı
```
KargoTakip/
├─ App.config
├─ Program.cs
├─ Db.cs
├─ Tema.cs
├─ MainForm.cs
├─ MainForm.Ui.cs
├─ MainForm.Ozet.cs
├─ KargoTakip.csproj
├─ Kurulum.cmd
├─ README.md
├─ docs/
│  ├─ ekran-01-kargo-listesi.png
│  ├─ ekran-02-sehir-raporu.png
│  └─ ekran-03-log-ozeti.png
├─ Properties/
│  └─ AssemblyInfo.cs
└─ Database/
   ├─ 00_RunAll.sql
   ├─ 01_CreateDatabase.sql
   ├─ 02_Tables.sql
   ├─ 03_SeedData.sql
   ├─ 04_StoredProcedures.sql
   ├─ 05_Trigger.sql
   └─ 06_DemoLog.sql
```

## Kurulum (Veritabanı)

### Seçenek A — Tek tık (önerilen)
1. SQL Server Express yüklü ve `.\SQLEXPRESS` erişilebilir olsun.
2. Proje kökünde `Kurulum.cmd` dosyasını çift tıklayın.
3. Script sırasıyla `01..06` dosyalarını `sqlcmd` ile çalıştırır.

> Farklı bir sunucu kullanıyorsanız `Kurulum.cmd` içindeki `SERVER` değişkenini düzenleyin.

### Seçenek B — SSMS ile
1. SSMS'te `Database/00_RunAll.sql` dosyasını açın.
2. **Query -> SQLCMD Mode**'u açın.
3. Çalıştırın (00 script'i 01-06 dosyalarını sırayla dahil eder).

### Seçenek C — Manuel
`Database/` altındaki scriptleri sırayla çalıştırın:
`01_CreateDatabase.sql` → `02_Tables.sql` → `03_SeedData.sql` → `04_StoredProcedures.sql` → `05_Trigger.sql` → `06_DemoLog.sql`

## Çalıştırma (Uygulama)
1. `KargoTakip.csproj` dosyasını Visual Studio ile açın.
2. Gerekirse `App.config` içindeki bağlantı dizesini kendi SQL Server örneğinize göre düzenleyin:
   ```xml
   <connectionStrings>
     <add name="KargoDB"
          connectionString="Server=.\SQLEXPRESS;Database=KargoTakipDB;Trusted_Connection=True;TrustServerCertificate=True;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
3. Derleyip çalıştırın (`F5`).

## Veritabanı Tasarımı (Özet)
- **Subeler**: `SubeId (PK)`, `SubeAdi`, `Sehir`, `AktifMi`, `UNIQUE(SubeAdi, Sehir)`, `IX_Subeler_Sehir`
- **KargoDurumlari**: `DurumId (PK)`, `DurumAdi (UNIQUE)` (Hazırlanıyor, Şubede, Yolda, Dağıtımda, Teslim Edildi)
- **Kargolar**: `KargoId (PK)`, `TakipNo (UNIQUE)`, `SubeId (FK)`, `DurumId (FK)`, `AliciAd`, `Ucret (CHECK > 0)`, `GuncellemeTarihi`, indexler: `IX_Kargolar_SubeId`, `IX_Kargolar_DurumId`, `IX_Kargolar_GuncellemeTarihi`
- **KargoLog**: `LogId (PK)`, `KargoId`, `EskiUcret`, `YeniUcret`, `EskiDurum`, `YeniDurum`, `Islem`, `LogTarihi` (**FK yok** — kargo silinse bile log kalır)

## Stored Procedure'ler
- `sp_SehirListele` — Aktif şehirleri listeler
- `sp_SubeListele (@Sehir)` — Şehre göre şubeleri listeler (opsiyonel filtre)
- `sp_DurumListele` — Durumları listeler
- `sp_KargoListele (@Sehir)` — Şube + Durum JOIN'li kargo listesi
- `sp_KargoEkle` — Yeni kargo ekler
- `sp_KargoGuncelle` — Kargo günceller
- `sp_KargoSil` — Kargo siler
- `sp_DashboardOzet` — KPI özet (şube sayısı, durum sayısı, ortalama ücret, son güncelleme)
- `sp_LogOzeti` — Son 10 log kaydı

## Trigger
- `trg_Kargolar_Kontrol` (`AFTER INSERT, UPDATE` on `Kargolar`)
  - `Ucret <= 0` ise: `THROW 50001, 'Ücret 0 veya negatif olamaz. İşlem geri alındı.', 1`
  - `UPDATE` sırasında ücret veya durum değiştiyse `KargoLog`'a eski/yeni değerleri yazar.
  - `INSERT` sonrası bilgilendirme amaçlı log kaydı oluşturur (demo/sunum için görünürlük).

## Ekran Kullanımı
- **Şehir filtresi**: Şehir seçildiğinde şube listesi ve kargo grid'i filtrelenir.
- **Ekle**: Alıcı/ücret girip şube+durum seçerek yeni kargo oluşturur (takip no otomatik üretilir).
- **Güncelle/Sil**: Grid'den satır seçin; seçim yoksa uyarı verilir. Silme öncesi onay istenir.
- **SP / Log Özeti**: Alt şeritte son log görünür; menüden "SP / Log Özeti" ile yenilenir.
- **Yenile**: Tüm verileri ve KPI kartlarını tazeler.

## Notlar
- Uygulama `.NET Framework 4.8` WinForms içindir; Visual Studio 2019+ veya uygun Build Tools ile derlenir.
- SQL Server Express varsayılan örnek adı: `.\SQLEXPRESS`.
