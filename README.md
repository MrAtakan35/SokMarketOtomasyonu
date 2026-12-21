# Şok Market Otomasyonu

MS SQL Server (T-SQL) ile hazırlanmış bir market otomasyonu veritabanı projesidir. Ürün, stok, satış, müşteri ve tedarikçi kayıtlarını tutar.

## Özellikler

- Birbiriyle ilişkili 8 tablo
- Satış, iade ve güncellemede stoğu otomatik ayarlayan trigger'lar
- Satış toplamının otomatik hesaplanması
- Stok hareketlerinin kayıt altına alınması
- Satışı tek işlemde (transaction) kaydeden `usp_SatisYap` prosedürü
- Her tablo için listeleme, ekleme, güncelleme ve silme prosedürleri
- Kritik stok, aylık satış ve kategori bazlı ciro raporları (view)

## Veritabanı Diyagramı

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "icerir"
    Markalar ||--o{ Urunler : "uretir"
    Tedarikciler ||--o{ Urunler : "tedarik eder"
    Musteriler ||--o{ Satislar : "yapar"
    Satislar ||--o{ SatisDetaylari : "icerir"
    Urunler ||--o{ SatisDetaylari : "satilir"
    Urunler ||--o{ StokHareketLog : "kaydedilir"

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
        nvarchar OdemeTipi
        nvarchar KasiyerAdi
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

## Kurulum

1. `database.sql` dosyasını SQL Server Management Studio'da açın.
2. `F5` ile çalıştırın.

Script tekrar çalıştırıldığında tablolar silinip örnek verilerle yeniden kurulur.

## Örnek Satış

```sql
USE SokMarketDB;
DECLARE @Sepet dbo.SatisSatirListesi;
INSERT INTO @Sepet (UrunID, Adet) VALUES (1, 2), (4, 1);
EXEC dbo.usp_SatisYap @MusteriID = 1, @OdemeTipi = N'Nakit',
     @KasiyerAdi = N'Ayse K.', @Satirlar = @Sepet;
```

## Not

Bu proje öğrenme amaçlıdır, Şok Marketler ile resmi bir bağlantısı yoktur. Örnek veriler gerçek kişilere ait değildir.
