/* ============================================================
   KASIYER VE ODEME TIPI TABLOLARI
   database.sql calistirildiktan SONRA calistirilir.
   Tekrar calistirilabilir, mevcut verileri silmez.

   Amac: Satislarda kasiyer adi ve odeme tipi serbest yazi olmasin,
   yalnizca tabloda kayitli degerler kullanilabilsin.
   ============================================================ */
USE SokMarketDB;
GO
SET XACT_ABORT ON;
GO

IF OBJECT_ID('dbo.OdemeTipleri', 'U') IS NULL
CREATE TABLE dbo.OdemeTipleri (
    OdemeTipiID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OdemeTipleri PRIMARY KEY,
    OdemeAdi    NVARCHAR(30) NOT NULL CONSTRAINT UQ_OdemeTipleri_Ad UNIQUE
);
GO

IF OBJECT_ID('dbo.Kasiyerler', 'U') IS NULL
CREATE TABLE dbo.Kasiyerler (
    KasiyerID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kasiyerler PRIMARY KEY,
    AdSoyad        NVARCHAR(80) NOT NULL CONSTRAINT UQ_Kasiyerler_Ad UNIQUE,
    IseGirisTarihi DATE NOT NULL CONSTRAINT DF_Kasiyerler_Giris DEFAULT (CAST(GETDATE() AS DATE)),
    AktifMi        BIT  NOT NULL CONSTRAINT DF_Kasiyerler_Aktif DEFAULT (1)
);
GO

-- Temel kayitlar ve satislarda daha once kullanilmis degerler
INSERT INTO dbo.OdemeTipleri (OdemeAdi)
SELECT v.Ad
FROM (
    SELECT Ad FROM (VALUES (N'Nakit'), (N'Kredi Karti'), (N'Banka Karti')) t (Ad)
    UNION
    SELECT OdemeTipi FROM dbo.Satislar
) v
WHERE NOT EXISTS (SELECT 1 FROM dbo.OdemeTipleri o WHERE o.OdemeAdi = v.Ad);

INSERT INTO dbo.Kasiyerler (AdSoyad)
SELECT v.Ad
FROM (
    SELECT Ad FROM (VALUES (N'Ayse K.'), (N'Mehmet T.'), (N'Fatma S.')) t (Ad)
    UNION
    SELECT KasiyerAdi FROM dbo.Satislar
) v
WHERE NOT EXISTS (SELECT 1 FROM dbo.Kasiyerler k WHERE k.AdSoyad = v.Ad);
GO

-- Satislar tablosunu yeni tablolara bagla
IF OBJECT_ID('dbo.FK_Satislar_OdemeTipleri', 'F') IS NULL
    ALTER TABLE dbo.Satislar ADD CONSTRAINT FK_Satislar_OdemeTipleri
        FOREIGN KEY (OdemeTipi) REFERENCES dbo.OdemeTipleri (OdemeAdi);

IF OBJECT_ID('dbo.FK_Satislar_Kasiyerler', 'F') IS NULL
    ALTER TABLE dbo.Satislar ADD CONSTRAINT FK_Satislar_Kasiyerler
        FOREIGN KEY (KasiyerAdi) REFERENCES dbo.Kasiyerler (AdSoyad);
GO

CREATE OR ALTER PROCEDURE dbo.usp_Kasiyer_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KasiyerID, AdSoyad, IseGirisTarihi, AktifMi
    FROM dbo.Kasiyerler
    ORDER BY AdSoyad;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Kasiyer_Ekle
    @AdSoyad NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Kasiyerler (AdSoyad) VALUES (@AdSoyad);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

-- Kasiyer bazli satis raporu
CREATE OR ALTER VIEW dbo.vw_KasiyerSatisOzeti
AS
    SELECT
        k.KasiyerID,
        k.AdSoyad,
        COUNT(s.SatisID)             AS SatisSayisi,
        ISNULL(SUM(s.ToplamTutar), 0) AS ToplamCiro
    FROM dbo.Kasiyerler k
    LEFT JOIN dbo.Satislar s ON s.KasiyerAdi = k.AdSoyad
    GROUP BY k.KasiyerID, k.AdSoyad;
GO

SELECT * FROM dbo.vw_KasiyerSatisOzeti ORDER BY ToplamCiro DESC;
GO
