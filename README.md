# Şok Market Otomasyonu

MS SQL Server (T-SQL) veritabanı ve C# Windows Forms arayüzü ile hazırlanmış bir market otomasyonu projesidir. Ürün, stok, satış, mal alımı, müşteri ve tedarikçi kayıtlarını yönetir.

## Özellikler

**Veritabanı**
- Birbiriyle ilişkili tablolar, kısıtlamalar (PK, FK, UNIQUE, CHECK) ve indeksler
- Satış, iade ve güncellemede stoğu otomatik ayarlayan trigger'lar
- Satış toplamının ve stok hareketlerinin otomatik tutulması
- Satışı tek işlemde (transaction) kaydeden `usp_SatisYap`
- Tedarikçiden mal alımını kaydeden `usp_MalAlimiYap` (stok girişi) ve iptal prosedürü
- Her tablo için listeleme, ekleme, güncelleme ve silme prosedürleri
- Kritik stok, ciro, kasiyer ve ürün raporları (view)

**Arayüz (Windows Forms)**
- Koyu yan menü, özet paneli (ciro, stok değeri, kritik stok kartları, aylık ve kategori grafikleri)
- Satış Yap: sepete ürün ekleme, barkod kutusuna yazıp Enter ile hızlı ekleme, satış fişi
- Mal Kabul: tedarikçiden stok girişi, alım iptali
- Raporlar: 14 rapor ve CSV olarak kaydetme
- Her tablo için ekleme, güncelleme, silme, arama ve (aramayla süzülmüş) listeyi CSV'ye aktarma
- Ürünler listesinde kritik stoktaki (50 ve altı) ürünler kırmızı gösterilir
- Satış iadesi: Satışlar sayfasından seçili satışı iade etme (stok geri gelir, iade kaydı tutulur)
- Alt çubukta kritik stok uyarısı
- Müşteri puan kartı: her 5 TL = 1 puan, Bronz / Gümüş / Altın seviyeleri, satış ekranında ve fişte gösterilir
- Koyu / açık tema anahtarı (seçim hatırlanır)
- Klavye kısayolları: `F5` yenile, `Ctrl+F` arama kutusu, `Ctrl+B` barkod kutusu

**Test:** `testler.sql` satış, mal alımı, iptal, hatalı giriş ve tutarlılık kurallarını otomatik sınar.

## Ekran Görüntüleri

Ekranlardaki müşteri ve ürün verileri tamamen örnektir.

| Ana Sayfa | Özet (açık tema) |
|---|---|
| ![Ana Sayfa](docs/ana-sayfa.png) | ![Özet](docs/ozet.png) |

| Satış Yap (müşteri puan kartı ile) | Özet (koyu tema) |
|---|---|
| ![Satış Yap](docs/satis-yap.png) | ![Koyu tema](docs/ozet-koyu-tema.png) |

![Ürünler](docs/urunler.png)
## Veritabanı Diyagramı

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "icerir"
    Markalar ||--o{ Urunler : "uretir"
    Tedarikciler ||--o{ Urunler : "tedarik eder"
    Tedarikciler ||--o{ MalAlimlari : "satar"
    MalAlimlari ||--o{ MalAlimDetaylari : "icerir"
    Urunler ||--o{ MalAlimDetaylari : "alinir"
    Musteriler ||--o{ Satislar : "yapar"
    Kasiyerler ||--o{ Satislar : "kesar"
    OdemeTipleri ||--o{ Satislar : "odenir"
    Satislar ||--o{ SatisDetaylari : "icerir"
    Urunler ||--o{ SatisDetaylari : "satilir"
    Urunler ||--o{ StokHareketLog : "kaydedilir"
    Musteriler ||--o{ SatisIadeleri : "iade eder"
    Kategoriler {
        int KategoriID PK
        nvarchar KategoriAdi UK
        nvarchar Aciklama
    }
    Markalar {
        int MarkaID PK
        nvarchar MarkaAdi UK
        nvarchar Ulke
    }
    Tedarikciler {
        int TedarikciID PK
        nvarchar FirmaAdi
        nvarchar YetkiliKisi
        nvarchar Telefon
        nvarchar Email
        nvarchar Sehir
    }
    Musteriler {
        int MusteriID PK
        nvarchar AdSoyad
        nvarchar Telefon
        nvarchar Email
        date KayitTarihi
    }
    Urunler {
        int UrunID PK
        nvarchar UrunAdi
        nvarchar Barkod UK
        int KategoriID FK
        int MarkaID FK
        int TedarikciID FK
        decimal BirimFiyat
        int StokMiktari
        bit AktifMi
    }
    Satislar {
        int SatisID PK
        int MusteriID FK
        datetime SatisTarihi
        decimal ToplamTutar
        nvarchar OdemeTipi FK
        nvarchar KasiyerAdi FK
    }
    SatisDetaylari {
        int DetayID PK
        int SatisID FK
        int UrunID FK
        int Adet
        decimal BirimFiyat
        decimal SatirToplam
    }
    StokHareketLog {
        int LogID PK
        int UrunID FK
        int EskiStok
        int YeniStok
        nvarchar HareketTipi
        int Adet
        datetime Tarih
        nvarchar Aciklama
    }
    MalAlimlari {
        int AlimID PK
        int TedarikciID FK
        datetime AlimTarihi
        decimal ToplamMaliyet
        nvarchar Aciklama
    }
    MalAlimDetaylari {
        int DetayID PK
        int AlimID FK
        int UrunID FK
        int Adet
        decimal BirimMaliyet
        decimal SatirToplam
    }
    SatisIadeleri {
        int IadeID PK
        int SatisID
        int MusteriID FK
        decimal ToplamTutar
        datetime IadeTarihi
    }
    Kasiyerler {
        int KasiyerID PK
        nvarchar AdSoyad UK
        date IseGirisTarihi
        bit AktifMi
    }
    OdemeTipleri {
        int OdemeTipiID PK
        nvarchar OdemeAdi UK
    }
```

## Satış Akışı

```mermaid
flowchart TD
    A["usp_SatisYap çağrılır"] --> B{"Sepet dolu ve ürünler satışta mı?"}
    B -- Hayır --> X["Hata verilir, kayıt yapılmaz"]
    B -- Evet --> C["Satış kaydı açılır"]
    C --> D["Satış satırları eklenir"]
    D --> E{"Stok yeterli mi?"}
    E -- Hayır --> X
    E -- Evet --> F["Stok düşer, hareket kaydedilir"]
    F --> G["Satış toplamı hesaplanır"]
    G --> H["İşlem onaylanır"]
```

## Mal Alımı Akışı

```mermaid
flowchart TD
    A["usp_MalAlimiYap çağrılır"] --> B{"Ürünler bu tedarikçinin mi?"}
    B -- Hayır --> X["Hata verilir, kayıt yapılmaz"]
    B -- Evet --> C["Alım kaydı ve satırları eklenir"]
    C --> D["Stok artar, GIRIS hareketi yazılır"]
    D --> E["Toplam maliyet hesaplanır"]
    E --> F["İşlem onaylanır"]
```

## Kurulum

1. SQL Server Management Studio'da dosyaları **bu sırayla** açıp `F5` ile çalıştırın:
   1. `database.sql` (ana veritabanı, örnek verilerle)
   2. `kasiyer_odeme.sql` (isteğe bağlı: kasiyer ve ödeme tipi tabloları)
   3. `mal_alimi.sql`
   4. `raporlar.sql`
   5. `sadakat.sql` (müşteri puan kartı: puan görünümü ve seviyeler)
   6. `iade.sql` (satış iadesi: iade tablosu ve prosedürü)
   7. `testler.sql` (isteğe bağlı: 20 otomatik test, işlem sonunda geri alınır, verinize dokunmaz)
2. `arayuz/SokMarketOtomasyon.slnx` dosyasını Visual Studio'da açın.
3. SQL Server adınız farklıysa (örneğin `.\SQLEXPRESS`) `arayuz/SokMarketOtomasyon/App.config` içindeki `Data Source` kısmını değiştirin. Kod açmaya gerek yoktur.
4. Yeşil ▶ butonuyla çalıştırın.

`database.sql` tekrar çalıştırılırsa tablolar silinip örnek verilerle yeniden kurulur. Diğer dosyalar mevcut verileri silmez.

## Örnek Kullanım

```sql
USE SokMarketDB;

-- Satış
DECLARE @Sepet dbo.SatisSatirListesi;
INSERT INTO @Sepet (UrunID, Adet) VALUES (1, 2), (4, 1);
EXEC dbo.usp_SatisYap @MusteriID = 1, @OdemeTipi = N'Nakit',
     @KasiyerAdi = N'Ayse K.', @Satirlar = @Sepet;

-- Mal alımı (UrunID 1 ve 2 aynı tedarikçinin ürünleri)
DECLARE @Alim dbo.MalAlimSatirListesi;
INSERT INTO @Alim (UrunID, Adet, BirimMaliyet) VALUES (1, 50, 25.00), (2, 20, 70.00);
EXEC dbo.usp_MalAlimiYap @TedarikciID = 3, @Aciklama = N'Haftalık sipariş', @Satirlar = @Alim;
```

## Not

Bu proje öğrenme amaçlıdır, Şok Marketler ile resmi bir bağlantısı yoktur. Örnek veriler gerçek kişilere ait değildir.
