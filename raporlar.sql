/* ============================================================
   EK RAPORLAR (VIEW)
   database.sql calistirildiktan SONRA calistirilir.
   Tekrar calistirilabilir, mevcut verileri silmez.
   ============================================================ */
USE SokMarketDB;
GO

-- En cok satan 10 urun (adete gore)
CREATE OR ALTER VIEW dbo.vw_EnCokSatanUrunler
AS
    SELECT TOP 10
        u.UrunID, u.UrunAdi, k.KategoriAdi,
        SUM(sd.Adet)        AS ToplamAdet,
        SUM(sd.SatirToplam) AS ToplamCiro
    FROM dbo.SatisDetaylari sd
    INNER JOIN dbo.Urunler     u ON u.UrunID = sd.UrunID
    INNER JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    GROUP BY u.UrunID, u.UrunAdi, k.KategoriAdi
    ORDER BY ToplamAdet DESC;
GO

-- Gunluk ciro
CREATE OR ALTER VIEW dbo.vw_GunlukCiro
AS
    SELECT
        CAST(SatisTarihi AS DATE) AS Gun,
        COUNT(SatisID)            AS SatisSayisi,
        SUM(ToplamTutar)          AS ToplamCiro,
        AVG(ToplamTutar)          AS OrtalamaSepet
    FROM dbo.Satislar
    GROUP BY CAST(SatisTarihi AS DATE);
GO

-- Kasiyer performansi
CREATE OR ALTER VIEW dbo.vw_KasiyerPerformansi
AS
    SELECT
        KasiyerAdi,
        COUNT(SatisID)   AS SatisSayisi,
        SUM(ToplamTutar) AS ToplamCiro,
        AVG(ToplamTutar) AS OrtalamaSepet
    FROM dbo.Satislar
    GROUP BY KasiyerAdi;
GO

-- Odeme tipi dagilimi
CREATE OR ALTER VIEW dbo.vw_OdemeTipiDagilimi
AS
    SELECT
        OdemeTipi,
        COUNT(SatisID)   AS SatisSayisi,
        SUM(ToplamTutar) AS ToplamTutar,
        CAST(100.0 * SUM(ToplamTutar) / NULLIF((SELECT SUM(ToplamTutar) FROM dbo.Satislar), 0) AS DECIMAL(5,2)) AS YuzdePay
    FROM dbo.Satislar
    GROUP BY OdemeTipi;
GO

-- Hic satilmamis urunler
CREATE OR ALTER VIEW dbo.vw_HicSatilmayanUrunler
AS
    SELECT u.UrunID, u.UrunAdi, k.KategoriAdi, u.StokMiktari, u.BirimFiyat
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SatisDetaylari sd WHERE sd.UrunID = u.UrunID);
GO

SELECT * FROM dbo.vw_GunlukCiro ORDER BY Gun;
SELECT * FROM dbo.vw_EnCokSatanUrunler ORDER BY ToplamAdet DESC;
GO
