/* ============================================================
   SOK MARKET OTOMASYONU - VTYS FINAL PROJESI
   Veritabani: MS SQL Server (T-SQL)
   Konu: Sok Marketteki Urunler

   Icerik:
   - Veritabani ve tablo olusturma (8 tablo, 3NF, tumu FK iliskili)
   - Index tanimlari
   - Trigger'lar (stok azaltma/iade/guncelleme + stok hareket logu + satis toplami)
   - Ornek veriler (INSERT)
   - Her tablo icin CRUD Stored Procedure'leri (4x8=32)
   - usp_SatisYap: satisi tek islemde (transaction) kaydeden prosedur
   - Ozel sorgular ve VIEW'lar

   NOT: Script tek parca halinde calistirilabilir.
   SSMS'te Database Diagram: SokMarketDB > Database Diagrams > New Database Diagram
   ile tum FK iliskileri goruntulenebilir.
   ============================================================ */

---------------------------------------------------------------
-- 0) VERITABANI OLUSTURMA
---------------------------------------------------------------
IF DB_ID(N'SokMarketDB') IS NULL
BEGIN
    CREATE DATABASE SokMarketDB;
END
GO

USE SokMarketDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

---------------------------------------------------------------
-- 1) TEMIZLEME (tekrar calistirilabilirlik icin)
---------------------------------------------------------------
IF OBJECT_ID('dbo.trg_SatisDetay_StokAzalt', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_SatisDetay_StokAzalt;
IF OBJECT_ID('dbo.trg_SatisDetay_StokIade',  'TR') IS NOT NULL DROP TRIGGER dbo.trg_SatisDetay_StokIade;
GO

-- View'lar
IF OBJECT_ID('dbo.vw_Kategoriler_Liste', 'V') IS NOT NULL DROP VIEW dbo.vw_Kategoriler_Liste;
IF OBJECT_ID('dbo.vw_Markalar_Liste', 'V')     IS NOT NULL DROP VIEW dbo.vw_Markalar_Liste;
IF OBJECT_ID('dbo.vw_Tedarikciler_Liste', 'V') IS NOT NULL DROP VIEW dbo.vw_Tedarikciler_Liste;
IF OBJECT_ID('dbo.vw_Musteriler_Liste', 'V')   IS NOT NULL DROP VIEW dbo.vw_Musteriler_Liste;
IF OBJECT_ID('dbo.vw_Urunler_Detay', 'V')      IS NOT NULL DROP VIEW dbo.vw_Urunler_Detay;
IF OBJECT_ID('dbo.vw_Satislar_Detay', 'V')     IS NOT NULL DROP VIEW dbo.vw_Satislar_Detay;
IF OBJECT_ID('dbo.vw_SatisDetaylari_Detay', 'V') IS NOT NULL DROP VIEW dbo.vw_SatisDetaylari_Detay;
IF OBJECT_ID('dbo.vw_StokHareketLog_Detay', 'V') IS NOT NULL DROP VIEW dbo.vw_StokHareketLog_Detay;
IF OBJECT_ID('dbo.vw_EnPahaliUrunler', 'V')    IS NOT NULL DROP VIEW dbo.vw_EnPahaliUrunler;
IF OBJECT_ID('dbo.vw_EnCokAlisverisYapanMusteriler', 'V') IS NOT NULL DROP VIEW dbo.vw_EnCokAlisverisYapanMusteriler;
IF OBJECT_ID('dbo.vw_KategoriBazliSatisOzeti', 'V') IS NOT NULL DROP VIEW dbo.vw_KategoriBazliSatisOzeti;
IF OBJECT_ID('dbo.vw_MarkaBazliStokDurumu', 'V') IS NOT NULL DROP VIEW dbo.vw_MarkaBazliStokDurumu;
IF OBJECT_ID('dbo.vw_KritikStokUrunleri', 'V') IS NOT NULL DROP VIEW dbo.vw_KritikStokUrunleri;
IF OBJECT_ID('dbo.vw_AylikSatisOzeti', 'V')    IS NOT NULL DROP VIEW dbo.vw_AylikSatisOzeti;
GO

-- SP'ler (dbo altindaki sp_ ile baslayanlar)
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'DROP PROCEDURE ' + QUOTENAME(s.name) + N'.' + QUOTENAME(p.name) + N';'
FROM sys.procedures p
JOIN sys.schemas s ON p.schema_id = s.schema_id
WHERE s.name = 'dbo' AND p.name LIKE 'sp_%'
  AND p.name NOT LIKE '%diagram%'; -- SSMS diyagram prosedurlerine dokunma
IF (@sql <> N'') EXEC sp_executesql @sql;
GO

-- Satis proseduru ve kullandigi tablo tipi (once prosedur, sonra tip)
IF OBJECT_ID('dbo.usp_SatisYap', 'P') IS NOT NULL DROP PROCEDURE dbo.usp_SatisYap;
IF TYPE_ID(N'dbo.SatisSatirListesi') IS NOT NULL DROP TYPE dbo.SatisSatirListesi;
GO

-- Tablolar (bagimlilik sirasina gore - cocuktan ebeveyne)
-- mal_alimi.sql daha once calistirildiysa bu tablolar Urunler'e bagli oldugu icin once silinir
IF OBJECT_ID('dbo.MalAlimDetaylari', 'U') IS NOT NULL DROP TABLE dbo.MalAlimDetaylari;
IF OBJECT_ID('dbo.MalAlimlari', 'U')      IS NOT NULL DROP TABLE dbo.MalAlimlari;
IF OBJECT_ID('dbo.StokHareketLog', 'U') IS NOT NULL DROP TABLE dbo.StokHareketLog;
IF OBJECT_ID('dbo.SatisDetaylari', 'U') IS NOT NULL DROP TABLE dbo.SatisDetaylari;
IF OBJECT_ID('dbo.Satislar', 'U')       IS NOT NULL DROP TABLE dbo.Satislar;
IF OBJECT_ID('dbo.Urunler', 'U')        IS NOT NULL DROP TABLE dbo.Urunler;
IF OBJECT_ID('dbo.Musteriler', 'U')     IS NOT NULL DROP TABLE dbo.Musteriler;
IF OBJECT_ID('dbo.Tedarikciler', 'U')   IS NOT NULL DROP TABLE dbo.Tedarikciler;
IF OBJECT_ID('dbo.Markalar', 'U')       IS NOT NULL DROP TABLE dbo.Markalar;
IF OBJECT_ID('dbo.Kategoriler', 'U')    IS NOT NULL DROP TABLE dbo.Kategoriler;
GO

---------------------------------------------------------------
-- 2) TABLO TASARIMI (3NF, tumu PK-FK iliskili)
-- Iliski ozeti (SSMS Database Diagram'da gorunur):
--   Kategoriler  1---N  Urunler
--   Markalar     1---N  Urunler
--   Tedarikciler 1---N  Urunler
--   Musteriler   1---N  Satislar
--   Satislar     1---N  SatisDetaylari
--   Urunler      1---N  SatisDetaylari
--   Urunler      1---N  StokHareketLog
-- (Hicbir tablo bagimsiz degildir.)
---------------------------------------------------------------

CREATE TABLE dbo.Kategoriler (
    KategoriID   INT IDENTITY(1,1) NOT NULL,
    KategoriAdi  NVARCHAR(80)  NOT NULL,
    Aciklama     NVARCHAR(200) NULL,
    CONSTRAINT PK_Kategoriler PRIMARY KEY CLUSTERED (KategoriID),
    CONSTRAINT UQ_Kategoriler_Ad UNIQUE (KategoriAdi)
);
GO

CREATE TABLE dbo.Markalar (
    MarkaID   INT IDENTITY(1,1) NOT NULL,
    MarkaAdi  NVARCHAR(80)  NOT NULL,
    Ulke      NVARCHAR(50)  NOT NULL CONSTRAINT DF_Markalar_Ulke DEFAULT (N'Turkiye'),
    CONSTRAINT PK_Markalar PRIMARY KEY CLUSTERED (MarkaID),
    CONSTRAINT UQ_Markalar_Ad UNIQUE (MarkaAdi)
);
GO

CREATE TABLE dbo.Tedarikciler (
    TedarikciID INT IDENTITY(1,1) NOT NULL,
    FirmaAdi    NVARCHAR(120) NOT NULL,
    YetkiliKisi NVARCHAR(80)  NULL,
    Telefon     NVARCHAR(20)  NULL,
    Email       NVARCHAR(120) NULL,
    Sehir       NVARCHAR(50)  NULL,
    CONSTRAINT PK_Tedarikciler PRIMARY KEY CLUSTERED (TedarikciID)
);
GO

CREATE TABLE dbo.Musteriler (
    MusteriID    INT IDENTITY(1,1) NOT NULL,
    AdSoyad      NVARCHAR(100) NOT NULL,
    Telefon      NVARCHAR(20)  NULL,
    Email        NVARCHAR(120) NULL,
    KayitTarihi  DATE NOT NULL CONSTRAINT DF_Musteriler_Kayit DEFAULT (CAST(GETDATE() AS DATE)),
    CONSTRAINT PK_Musteriler PRIMARY KEY CLUSTERED (MusteriID)
);
GO

CREATE TABLE dbo.Urunler (
    UrunID       INT IDENTITY(1,1) NOT NULL,
    UrunAdi      NVARCHAR(120) NOT NULL,
    Barkod       NVARCHAR(30)  NOT NULL,
    KategoriID   INT NOT NULL,
    MarkaID      INT NOT NULL,
    TedarikciID  INT NOT NULL,
    BirimFiyat   DECIMAL(10,2) NOT NULL,
    StokMiktari  INT NOT NULL CONSTRAINT DF_Urunler_Stok DEFAULT (0),
    AktifMi      BIT NOT NULL CONSTRAINT DF_Urunler_Aktif DEFAULT (1),
    CONSTRAINT PK_Urunler PRIMARY KEY CLUSTERED (UrunID),
    CONSTRAINT UQ_Urunler_Barkod UNIQUE (Barkod),
    CONSTRAINT CK_Urunler_Fiyat CHECK (BirimFiyat >= 0),
    CONSTRAINT CK_Urunler_Stok CHECK (StokMiktari >= 0),
    CONSTRAINT FK_Urunler_Kategoriler  FOREIGN KEY (KategoriID)  REFERENCES dbo.Kategoriler(KategoriID),
    CONSTRAINT FK_Urunler_Markalar     FOREIGN KEY (MarkaID)     REFERENCES dbo.Markalar(MarkaID),
    CONSTRAINT FK_Urunler_Tedarikciler FOREIGN KEY (TedarikciID) REFERENCES dbo.Tedarikciler(TedarikciID)
);
GO

CREATE TABLE dbo.Satislar (
    SatisID      INT IDENTITY(1,1) NOT NULL,
    MusteriID    INT NOT NULL,
    SatisTarihi  DATETIME NOT NULL CONSTRAINT DF_Satislar_Tarih DEFAULT (GETDATE()),
    ToplamTutar  DECIMAL(12,2) NOT NULL CONSTRAINT DF_Satislar_Tutar DEFAULT (0),
    OdemeTipi    NVARCHAR(30) NOT NULL, -- Nakit / Kredi Karti / Banka Karti
    KasiyerAdi   NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_Satislar PRIMARY KEY CLUSTERED (SatisID),
    CONSTRAINT FK_Satislar_Musteriler FOREIGN KEY (MusteriID) REFERENCES dbo.Musteriler(MusteriID)
);
GO

CREATE TABLE dbo.SatisDetaylari (
    DetayID     INT IDENTITY(1,1) NOT NULL,
    SatisID     INT NOT NULL,
    UrunID      INT NOT NULL,
    Adet        INT NOT NULL,
    BirimFiyat  DECIMAL(10,2) NOT NULL,
    SatirToplam AS (CONVERT(DECIMAL(12,2), Adet * BirimFiyat)) PERSISTED,
    CONSTRAINT PK_SatisDetaylari PRIMARY KEY CLUSTERED (DetayID),
    CONSTRAINT CK_SatisDetay_Adet CHECK (Adet > 0),
    CONSTRAINT CK_SatisDetay_Fiyat CHECK (BirimFiyat >= 0),
    CONSTRAINT FK_SatisDetaylari_Satislar FOREIGN KEY (SatisID) REFERENCES dbo.Satislar(SatisID),
    CONSTRAINT FK_SatisDetaylari_Urunler  FOREIGN KEY (UrunID)  REFERENCES dbo.Urunler(UrunID)
);
GO

CREATE TABLE dbo.StokHareketLog (
    LogID       INT IDENTITY(1,1) NOT NULL,
    UrunID      INT NOT NULL,
    EskiStok    INT NOT NULL,
    YeniStok    INT NOT NULL,
    HareketTipi NVARCHAR(30) NOT NULL, -- SATIS / IADE / MANUEL
    Adet        INT NOT NULL,
    Tarih       DATETIME NOT NULL CONSTRAINT DF_StokHareketLog_Tarih DEFAULT (GETDATE()),
    Aciklama    NVARCHAR(200) NULL,
    CONSTRAINT PK_StokHareketLog PRIMARY KEY CLUSTERED (LogID),
    CONSTRAINT FK_StokHareketLog_Urunler FOREIGN KEY (UrunID) REFERENCES dbo.Urunler(UrunID)
);
GO
---------------------------------------------------------------
-- 3) INDEX TANIMLARI (performans icin anlamli Non-Clustered)
---------------------------------------------------------------
CREATE UNIQUE NONCLUSTERED INDEX IX_Urunler_Barkod
    ON dbo.Urunler (Barkod)
    INCLUDE (UrunAdi, BirimFiyat, StokMiktari);
GO

CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID
    ON dbo.Urunler (KategoriID)
    INCLUDE (UrunAdi, BirimFiyat, StokMiktari);
GO

CREATE NONCLUSTERED INDEX IX_Urunler_MarkaID
    ON dbo.Urunler (MarkaID)
    INCLUDE (UrunAdi, StokMiktari);
GO

CREATE NONCLUSTERED INDEX IX_Satislar_SatisTarihi
    ON dbo.Satislar (SatisTarihi DESC)
    INCLUDE (MusteriID, ToplamTutar, OdemeTipi);
GO

CREATE NONCLUSTERED INDEX IX_SatisDetaylari_SatisID_UrunID
    ON dbo.SatisDetaylari (SatisID, UrunID)
    INCLUDE (Adet, BirimFiyat);
GO

CREATE NONCLUSTERED INDEX IX_Satislar_MusteriID
    ON dbo.Satislar (MusteriID)
    INCLUDE (SatisTarihi, ToplamTutar);
GO

---------------------------------------------------------------
-- 4) TRIGGER'LAR
---------------------------------------------------------------

/* TRIGGER 1: Satis detayi eklendiginde stoktan dus ve log yaz.
   Is mantigi: Kasada urun satildiginda SatisDetaylari'na kayit atilir;
   stok otomatik azalir ve StokHareketLog'a hareket kaydi dusulur. */
CREATE TRIGGER dbo.trg_SatisDetay_StokAzalt
ON dbo.SatisDetaylari
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Stok yetersizse islemi iptal et (veri butunlugu)
    -- Ayni urun birden fazla satirda olabilir, bu yuzden adetler toplanir.
    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM inserted GROUP BY UrunID) i
            ON u.UrunID = i.UrunID
        WHERE u.StokMiktari < i.Adet
    )
    BEGIN
        RAISERROR(N'Yetersiz stok! Satis islemi iptal edildi.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Log kaydi (eski/yeni stok hesapli)
    INSERT INTO dbo.StokHareketLog (UrunID, EskiStok, YeniStok, HareketTipi, Adet, Tarih, Aciklama)
    SELECT
        i.UrunID,
        u.StokMiktari - SUM(i.Adet) OVER (PARTITION BY i.UrunID ORDER BY i.DetayID ROWS UNBOUNDED PRECEDING) + i.Adet AS EskiStok,
        u.StokMiktari - SUM(i.Adet) OVER (PARTITION BY i.UrunID ORDER BY i.DetayID ROWS UNBOUNDED PRECEDING) AS YeniStok,
        N'SATIS',
        i.Adet,
        GETDATE(),
        N'SatisDetayID=' + CAST(i.DetayID AS NVARCHAR(20)) + N' SatisID=' + CAST(i.SatisID AS NVARCHAR(20))
    FROM inserted i
    INNER JOIN dbo.Urunler u ON u.UrunID = i.UrunID;

    -- Stok dus
    UPDATE u
    SET u.StokMiktari = u.StokMiktari - i.Adet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM inserted GROUP BY UrunID) i
        ON u.UrunID = i.UrunID;
END
GO

/* TRIGGER 2: Satis detayi silindiginde (iade/iptal) stogu geri ekle ve log yaz.
   Is mantigi: Yanlis girilen satis satiri silindiginde stok iade edilir. */
CREATE TRIGGER dbo.trg_SatisDetay_StokIade
ON dbo.SatisDetaylari
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.StokHareketLog (UrunID, EskiStok, YeniStok, HareketTipi, Adet, Tarih, Aciklama)
    SELECT
        d.UrunID,
        u.StokMiktari + SUM(d.Adet) OVER (PARTITION BY d.UrunID ORDER BY d.DetayID ROWS UNBOUNDED PRECEDING) - d.Adet AS EskiStok,
        u.StokMiktari + SUM(d.Adet) OVER (PARTITION BY d.UrunID ORDER BY d.DetayID ROWS UNBOUNDED PRECEDING) AS YeniStok,
        N'IADE',
        d.Adet,
        GETDATE(),
        N'Iptal/Iade. SatisDetayID=' + CAST(d.DetayID AS NVARCHAR(20)) + N' SatisID=' + CAST(d.SatisID AS NVARCHAR(20))
    FROM deleted d
    INNER JOIN dbo.Urunler u ON u.UrunID = d.UrunID;

    UPDATE u
    SET u.StokMiktari = u.StokMiktari + d.Adet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM deleted GROUP BY UrunID) d
        ON u.UrunID = d.UrunID;
END
GO

/* TRIGGER 3: Satis detayi guncellendiginde (adet veya urun degisirse)
   aradaki farki stoga yansit ve log yaz. */
CREATE TRIGGER dbo.trg_SatisDetay_StokGuncelle
ON dbo.SatisDetaylari
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Urun bazinda net fark: eski adet stoga doner (+), yeni adet stoktan cikar (-)
    DECLARE @Fark TABLE (UrunID INT PRIMARY KEY, Fark INT NOT NULL);

    INSERT INTO @Fark (UrunID, Fark)
    SELECT UrunID, SUM(Adet)
    FROM (
        SELECT UrunID, Adet FROM deleted
        UNION ALL
        SELECT UrunID, -Adet FROM inserted
    ) x
    GROUP BY UrunID
    HAVING SUM(Adet) <> 0;

    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        INNER JOIN @Fark f ON f.UrunID = u.UrunID
        WHERE u.StokMiktari + f.Fark < 0
    )
    BEGIN
        RAISERROR(N'Yetersiz stok! Guncelleme iptal edildi.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    INSERT INTO dbo.StokHareketLog (UrunID, EskiStok, YeniStok, HareketTipi, Adet, Tarih, Aciklama)
    SELECT
        f.UrunID,
        u.StokMiktari,
        u.StokMiktari + f.Fark,
        CASE WHEN f.Fark < 0 THEN N'SATIS' ELSE N'IADE' END,
        ABS(f.Fark),
        GETDATE(),
        N'Satis detayi guncellendi'
    FROM @Fark f
    INNER JOIN dbo.Urunler u ON u.UrunID = f.UrunID;

    UPDATE u
    SET u.StokMiktari = u.StokMiktari + f.Fark
    FROM dbo.Urunler u
    INNER JOIN @Fark f ON f.UrunID = u.UrunID;
END
GO

/* TRIGGER 4: Satis detayi degistiginde satisin ToplamTutar alanini
   satirlardan yeniden hesapla. Toplam elle girilmez. */
CREATE TRIGGER dbo.trg_SatisDetay_ToplamHesapla
ON dbo.SatisDetaylari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE s
    SET s.ToplamTutar = ISNULL((SELECT SUM(sd.SatirToplam)
                                FROM dbo.SatisDetaylari sd
                                WHERE sd.SatisID = s.SatisID), 0)
    FROM dbo.Satislar s
    WHERE s.SatisID IN (SELECT SatisID FROM inserted
                        UNION
                        SELECT SatisID FROM deleted);
END
GO
---------------------------------------------------------------
-- 5) ORNEK / GERCEKCI VERILER
-- Not: SatisDetaylari insert'leri trg_SatisDetay_StokAzalt'i tetikler;
-- stoklar otomatik dusulur ve StokHareketLog'a kayit atilir.
---------------------------------------------------------------

INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Temel Gida',         N'Un, seker, yag, pirinc, makarna vb.'),
(N'Sut ve Kahvaltilik', N'Sut, peynir, yogurt, zeytin, yumurta'),
(N'Icecekler',          N'Su, meyve suyu, cay, kahve, gazli icecek'),
(N'Atistirmalik',       N'Cikolata, biskuvi, cips, kuruyemis'),
(N'Temizlik',           N'Deterjan, yumusatici, temizlik malzemeleri'),
(N'Kisisel Bakim',      N'Sampuan, sabun, dis macunu, kagit urunleri'),
(N'Et ve Tavuk',        N'Dondurulmus ve taze et/tavuk urunleri'),
(N'Meyve ve Sebze',     N'Taze meyve ve sebzeler');
GO

INSERT INTO dbo.Markalar (MarkaAdi, Ulke) VALUES
(N'Mis',     N'Turkiye'),  -- Sok sut/kahvaltilik markasi
(N'Dost',    N'Turkiye'),  -- Sok temel gida markasi
(N'Tosla',   N'Turkiye'),  -- Sok atistirmalik markasi
(N'Piyale',  N'Turkiye'),
(N'Caykur',  N'Turkiye'),
(N'Ulker',   N'Turkiye'),
(N'Eti',     N'Turkiye'),
(N'Dimes',   N'Turkiye'),
(N'Solo',    N'Turkiye'),
(N'Ariel',   N'Almanya');
GO

INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Email, Sehir) VALUES
(N'Yildiz Holding Dagitim A.S.', N'Mehmet Kaya',   N'02125551001', N'mehmet.kaya@yildiz.com',     N'Istanbul'),
(N'Caykur Pazarlama A.S.',       N'Ayse Demir',    N'04622112000', N'ayse.demir@caykur.com',      N'Rize'),
(N'Pinar Sut Mamulleri A.S.',    N'Hakan Ozturk',  N'02324822000', N'hakan.ozturk@pinar.com',     N'Izmir'),
(N'Unilever Turkiye',            N'Zeynep Arslan', N'02125606000', N'zeynep.arslan@unilever.com', N'Istanbul'),
(N'Anadolu Et ve Sut Gida',      N'Serkan Yilmaz', N'03124455000', N'serkan.yilmaz@anadoluet.com',N'Ankara'),
(N'Dimes Gida A.S.',             N'Elif Celik',    N'02327165000', N'elif.celik@dimes.com',       N'Izmir');
GO

INSERT INTO dbo.Musteriler (AdSoyad, Telefon, Email, KayitTarihi) VALUES
(N'Ahmet Yilmaz',  N'05321110001', N'ahmet.yilmaz@mail.com',  '2025-11-10'),
(N'Fatma Kaya',    N'05332220002', N'fatma.kaya@mail.com',    '2025-12-05'),
(N'Mustafa Demir', N'05443330003', N'mustafa.demir@mail.com', '2026-01-15'),
(N'Elif Sahin',    N'05554440004', N'elif.sahin@mail.com',    '2026-02-20'),
(N'Huseyin Celik', N'05365550005', NULL,                      '2026-03-01'),
(N'Zeynep Aydin',  N'05476660006', N'zeynep.aydin@mail.com',  '2026-03-18');
GO

INSERT INTO dbo.Urunler (UrunAdi, Barkod, KategoriID, MarkaID, TedarikciID, BirimFiyat, StokMiktari, AktifMi) VALUES
(N'Mis Sut 1 Lt',                   N'8690001000001', 2, 1, 3,  32.50,  120, 1),
(N'Mis Beyaz Peynir 500 gr',        N'8690001000002', 2, 1, 3,  89.90,   60, 1),
(N'Mis Yogurt 1 Kg',                N'8690001000003', 2, 1, 3,  54.75,   80, 1),
(N'Dost Pilavlik Pirinc 1 Kg',      N'8690002000001', 1, 2, 1,  64.90,  100, 1),
(N'Dost Aycicek Yagi 1 Lt',         N'8690002000002', 1, 2, 1,  79.90,   90, 1),
(N'Piyale Spagetti Makarna 500 gr', N'8690503000001', 1, 4, 1,  22.50,  150, 1),
(N'Caykur Rize Turist Cayi 1 Kg',   N'8690704000001', 3, 5, 2, 189.90,   70, 1),
(N'Dimes Kayisi Nektari 1 Lt',      N'8690605000001', 3, 8, 6,  34.90,  110, 1),
(N'Ulker Cikolata Sutlu 80 gr',     N'8690506000001', 4, 6, 1,  27.50,  200, 1),
(N'Eti Negro Biskuvi 100 gr',       N'8690507000001', 4, 7, 1,  18.90,  180, 1),
(N'Tosla Findikli Cikolata 200 gr', N'8690008000001', 4, 3, 1,  59.90,   75, 1),
(N'Solo Kagit Havlu 6li',           N'8690009000001', 5, 9, 4,  79.90,   65, 1),
(N'Ariel Matik 1.5 Kg',             N'8690010000001', 5,10, 4, 199.90,   50, 1),
(N'Dost Dana Kiyma 400 gr',         N'8690011000001', 7, 2, 5, 159.90,   40, 1),
(N'Dost Tavuk But 1 Kg',            N'8690011000002', 7, 2, 5, 119.90,   45, 1),
(N'Dost Domates 1 Kg',              N'8690012000001', 8, 2, 5,  39.90,  100, 1);
GO

INSERT INTO dbo.Satislar (MusteriID, SatisTarihi, ToplamTutar, OdemeTipi, KasiyerAdi) VALUES
(1, '2026-04-01 10:15:00', 254.70,N'Nakit',       N'Ayse K.'),
(2, '2026-04-05 14:30:00', 297.30, N'Kredi Karti', N'Mehmet T.'),
(3, '2026-04-10 18:45:00', 214.80, N'Banka Karti', N'Ayse K.'),
(1, '2026-04-12 09:20:00', 359.70, N'Nakit',       N'Fatma S.'),
(4, '2026-04-15 16:10:00', 239.70, N'Kredi Karti', N'Mehmet T.'),
(5, '2026-04-18 12:05:00', 179.80, N'Nakit',       N'Ayse K.');
GO

-- SatisDetaylari: trigger stoktan dusurur ve StokHareketLog'a yazar.
INSERT INTO dbo.SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat) VALUES
(1, 1, 2, 32.50),   -- Mis Sut
(1, 4, 1, 64.90),   -- Pirinc
(1, 8, 2, 34.90),   -- Meyve suyu
(1, 9, 2, 27.50),   -- Ulker cikolata
(2, 7, 1, 189.90),  -- Caykur cay
(2, 5, 1, 79.90),   -- Aycicek yagi
(2, 9, 1, 27.50),   -- Cikolata
(3, 14, 1, 159.90), -- Dana kiyma
(3, 16, 1, 39.90),  -- Domates
(3, 6, 1, 15.00),   -- Makarna (kampanya fiyati)
(4, 13, 1, 199.90), -- Ariel
(4, 12, 2, 79.90),  -- Kagit havlu
(5, 2, 2, 89.90),   -- Beyaz peynir
(5, 11, 1, 59.90),  -- Tosla cikolata
(6, 15, 1, 119.90), -- Tavuk but
(6, 10, 2, 18.90),  -- Eti Negro
(6, 6, 1, 22.10);   -- Makarna
GO

-- EK ORNEK VERILER BASLANGIC
-- Kayitlar ID yerine ad / barkod / e-posta ile eslestirilir.
INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Dondurma',        N'Dondurma ve dondurulmus tatlilar'),
(N'Bebek Urunleri',  N'Bebek bezi, islak mendil, mama'),
(N'Ekmek ve Unlu Mamul', N'Ekmek, simit, kek'),
(N'Ev ve Mutfak',    N'Mutfak gerecleri, pil, ampul');

INSERT INTO dbo.Markalar (MarkaAdi, Ulke) VALUES
(N'Pinar',     N'Turkiye'),
(N'Torku',     N'Turkiye'),
(N'Algida',    N'Turkiye'),
(N'Erikli',    N'Turkiye'),
(N'Uno',       N'Turkiye'),
(N'Selpak',    N'Turkiye'),
(N'Prima',     N'Amerika'),
(N'Nescafe',   N'Isvicre');

INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Email, Sehir) VALUES
(N'Ornek Icecek Dagitim',  N'Ali Ornek',   N'02120000001', N'icecek@example.com', N'Istanbul'),
(N'Ornek Unlu Mamuller',   N'Ayla Ornek',  N'03120000002', N'unlu@example.com',   N'Ankara'),
(N'Ornek Bebek Urunleri',  N'Can Ornek',   N'02320000003', N'bebek@example.com',  N'Izmir'),
(N'Ornek Soguk Zincir',    N'Derya Ornek', N'02240000004', N'soguk@example.com',  N'Bursa');

INSERT INTO dbo.Musteriler (AdSoyad, Telefon, Email, KayitTarihi) VALUES
(N'Burak Aslan',   N'05000000007', N'burak@example.com',  '2026-03-22'),
(N'Selin Koc',     N'05000000008', N'selin@example.com',  '2026-04-02'),
(N'Emre Arslan',   N'05000000009', N'emre@example.com',   '2026-04-09'),
(N'Merve Polat',   N'05000000010', N'merve@example.com',  '2026-04-16'),
(N'Kerem Yildiz',  N'05000000011', N'kerem@example.com',  '2026-04-20'),
(N'Derya Kurt',    N'05000000012', N'derya@example.com',  '2026-04-27'),
(N'Onur Ozkan',    N'05000000013', N'onur@example.com',   '2026-05-03'),
(N'Gizem Acar',    N'05000000014', N'gizem@example.com',  '2026-05-08'),
(N'Tolga Sen',     N'05000000015', N'tolga@example.com',  '2026-05-11'),
(N'Ece Gunes',     N'05000000016', N'ece@example.com',    '2026-05-19');

INSERT INTO dbo.Urunler (UrunAdi, Barkod, KategoriID, MarkaID, TedarikciID, BirimFiyat, StokMiktari)
SELECT v.UrunAdi, v.Barkod, k.KategoriID, m.MarkaID, t.TedarikciID, v.Fiyat, v.Stok
FROM (VALUES
    (N'Pinar Labne 400 gr',        N'2000000000001', N'Sut ve Kahvaltilik',  N'Pinar',   N'soguk@example.com',  69.90,  55),
    (N'Pinar Kasar Peyniri 400 gr',N'2000000000002', N'Sut ve Kahvaltilik',  N'Pinar',   N'soguk@example.com', 129.90,  35),
    (N'Torku Toz Seker 1 Kg',      N'2000000000003', N'Temel Gida',          N'Torku',   N'unlu@example.com',   42.50, 140),
    (N'Torku Banada 350 gr',       N'2000000000004', N'Sut ve Kahvaltilik',  N'Torku',   N'unlu@example.com',   74.90,  60),
    (N'Algida Maras Usulu 500 ml', N'2000000000005', N'Dondurma',            N'Algida',  N'soguk@example.com',  99.90,  40),
    (N'Algida Cornetto',           N'2000000000006', N'Dondurma',            N'Algida',  N'soguk@example.com',  35.00, 120),
    (N'Erikli Su 5 Lt',            N'2000000000007', N'Icecekler',           N'Erikli',  N'icecek@example.com', 34.90, 200),
    (N'Erikli Su 6x1.5 Lt',        N'2000000000008', N'Icecekler',           N'Erikli',  N'icecek@example.com', 69.90,  90),
    (N'Nescafe Classic 100 gr',    N'2000000000009', N'Icecekler',           N'Nescafe', N'icecek@example.com',149.90,  45),
    (N'Uno Tost Ekmegi',           N'2000000000010', N'Ekmek ve Unlu Mamul', N'Uno',     N'unlu@example.com',   44.90,  70),
    (N'Uno Hamburger Ekmegi',      N'2000000000011', N'Ekmek ve Unlu Mamul', N'Uno',     N'unlu@example.com',   39.90,  30),
    (N'Eti Popkek 60 gr',          N'2000000000012', N'Ekmek ve Unlu Mamul', N'Eti',     N'unlu@example.com',   12.50, 160),
    (N'Ulker Krispi 150 gr',       N'2000000000013', N'Atistirmalik',        N'Ulker',   N'unlu@example.com',   29.90, 110),
    (N'Selpak Tuvalet Kagidi 16li',N'2000000000014', N'Kisisel Bakim',       N'Selpak',  N'bebek@example.com', 159.90,  50),
    (N'Selpak Pecete 100lu',       N'2000000000015', N'Kisisel Bakim',       N'Selpak',  N'bebek@example.com',  24.90,  95),
    (N'Prima Bebek Bezi 4 Numara', N'2000000000016', N'Bebek Urunleri',      N'Prima',   N'bebek@example.com', 349.90,  25),
    (N'Prima Islak Mendil',        N'2000000000017', N'Bebek Urunleri',      N'Prima',   N'bebek@example.com',  49.90,  80),
    (N'Solo Bulasik Sungeri 5li',  N'2000000000018', N'Ev ve Mutfak',        N'Solo',    N'bebek@example.com',  34.90,  65),
    (N'Dost Kirmizi Mercimek 1 Kg',N'2000000000019', N'Temel Gida',          N'Dost',    N'unlu@example.com',   59.90,  85),
    (N'Mis Ayran 1 Lt',            N'2000000000020', N'Icecekler',           N'Mis',     N'soguk@example.com',  36.90, 100)
) v (UrunAdi, Barkod, Kategori, Marka, TedarikciEmail, Fiyat, Stok)
INNER JOIN dbo.Kategoriler  k ON k.KategoriAdi = v.Kategori
INNER JOIN dbo.Markalar     m ON m.MarkaAdi    = v.Marka
INNER JOIN dbo.Tedarikciler t ON t.Email       = v.TedarikciEmail;

INSERT INTO dbo.Satislar (MusteriID, SatisTarihi, OdemeTipi, KasiyerAdi)
SELECT m.MusteriID, v.Tarih, v.Odeme, v.Kasiyer
FROM (VALUES
    (N'burak@example.com', CAST('2026-05-02T09:40:00' AS DATETIME), N'Nakit',       N'Ayse K.'),
    (N'selin@example.com', '2026-05-04T13:15:00', N'Kredi Karti', N'Mehmet T.'),
    (N'emre@example.com',  '2026-05-07T17:50:00', N'Banka Karti', N'Fatma S.'),
    (N'merve@example.com', '2026-05-09T11:05:00', N'Kredi Karti', N'Ayse K.'),
    (N'kerem@example.com', '2026-05-12T19:20:00', N'Nakit',       N'Mehmet T.'),
    (N'derya@example.com', '2026-05-15T10:30:00', N'Kredi Karti', N'Fatma S.'),
    (N'onur@example.com',  '2026-05-18T14:45:00', N'Banka Karti', N'Ayse K.'),
    (N'gizem@example.com', '2026-05-22T16:00:00', N'Nakit',       N'Mehmet T.'),
    (N'tolga@example.com', '2026-05-27T12:25:00', N'Kredi Karti', N'Fatma S.'),
    (N'ece@example.com',   '2026-06-01T18:10:00', N'Banka Karti', N'Ayse K.'),
    (N'selin@example.com', '2026-06-05T09:55:00', N'Nakit',       N'Mehmet T.'),
    (N'burak@example.com', '2026-06-09T15:35:00', N'Kredi Karti', N'Fatma S.')
) v (Email, Tarih, Odeme, Kasiyer)
INNER JOIN dbo.Musteriler m ON m.Email = v.Email;

-- Stok dusumu ve satis toplami trigger'lar ile yapilir
INSERT INTO dbo.SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat)
SELECT s.SatisID, u.UrunID, v.Adet, u.BirimFiyat
FROM (VALUES
    (CAST('2026-05-02T09:40:00' AS DATETIME), N'2000000000010', 2), ('2026-05-02T09:40:00', N'2000000000001', 1),
    ('2026-05-04T13:15:00', N'2000000000016', 1), ('2026-05-04T13:15:00', N'2000000000017', 3),
    ('2026-05-07T17:50:00', N'2000000000007', 4), ('2026-05-07T17:50:00', N'2000000000013', 2),
    ('2026-05-09T11:05:00', N'2000000000009', 1), ('2026-05-09T11:05:00', N'2000000000003', 2),
    ('2026-05-12T19:20:00', N'2000000000006', 5), ('2026-05-12T19:20:00', N'2000000000005', 1),
    ('2026-05-15T10:30:00', N'2000000000002', 1), ('2026-05-15T10:30:00', N'2000000000004', 1),
    ('2026-05-18T14:45:00', N'2000000000014', 1), ('2026-05-18T14:45:00', N'2000000000015', 4),
    ('2026-05-22T16:00:00', N'2000000000011', 2), ('2026-05-22T16:00:00', N'2000000000020', 3),
    ('2026-05-27T12:25:00', N'2000000000019', 2), ('2026-05-27T12:25:00', N'2000000000018', 1),
    ('2026-06-01T18:10:00', N'2000000000008', 2), ('2026-06-01T18:10:00', N'2000000000012', 6),
    ('2026-06-05T09:55:00', N'2000000000010', 1), ('2026-06-05T09:55:00', N'2000000000020', 2),
    ('2026-06-09T15:35:00', N'2000000000016', 1), ('2026-06-09T15:35:00', N'2000000000007', 3)
) v (Tarih, Barkod, Adet)
INNER JOIN dbo.Satislar s ON s.SatisTarihi = v.Tarih
INNER JOIN dbo.Urunler  u ON u.Barkod      = v.Barkod;
-- EK ORNEK VERILER BITIS
GO
---------------------------------------------------------------
-- 6) STORED PROCEDURE'LER (CRUD) - Her tablo icin 4 adet
--    Toplam: 8 tablo x 4 islem = 32 SP
--    Kurali: Uygulama tum islemleri bu SP'ler uzerinden yapar.
---------------------------------------------------------------

/* ===================== KATEGORILER ===================== */
CREATE PROCEDURE dbo.sp_Kategoriler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriID, KategoriAdi, Aciklama
    FROM dbo.Kategoriler
    ORDER BY KategoriID DESC;
END
GO

CREATE PROCEDURE dbo.sp_Kategoriler_Ekle
    @KategoriAdi NVARCHAR(80),
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama)
    VALUES (@KategoriAdi, @Aciklama);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_Kategoriler_Guncelle
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(80),
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Kategoriler
    SET KategoriAdi = @KategoriAdi,
        Aciklama    = @Aciklama
    WHERE KategoriID = @KategoriID;
END
GO

CREATE PROCEDURE dbo.sp_Kategoriler_Sil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
END
GO

/* ===================== MARKALAR ===================== */
CREATE PROCEDURE dbo.sp_Markalar_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MarkaID, MarkaAdi, Ulke
    FROM dbo.Markalar
    ORDER BY MarkaID DESC;
END
GO

CREATE PROCEDURE dbo.sp_Markalar_Ekle
    @MarkaAdi NVARCHAR(80),
    @Ulke     NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Markalar (MarkaAdi, Ulke)
    VALUES (@MarkaAdi, @Ulke);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_Markalar_Guncelle
    @MarkaID  INT,
    @MarkaAdi NVARCHAR(80),
    @Ulke     NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Markalar
    SET MarkaAdi = @MarkaAdi,
        Ulke     = @Ulke
    WHERE MarkaID = @MarkaID;
END
GO

CREATE PROCEDURE dbo.sp_Markalar_Sil
    @MarkaID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Markalar WHERE MarkaID = @MarkaID;
END
GO

/* ===================== TEDARIKCILER ===================== */
CREATE PROCEDURE dbo.sp_Tedarikciler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Email, Sehir
    FROM dbo.Tedarikciler
    ORDER BY TedarikciID DESC;
END
GO

CREATE PROCEDURE dbo.sp_Tedarikciler_Ekle
    @FirmaAdi    NVARCHAR(120),
    @YetkiliKisi NVARCHAR(80)  = NULL,
    @Telefon     NVARCHAR(20)  = NULL,
    @Email       NVARCHAR(120) = NULL,
    @Sehir       NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Email, Sehir)
    VALUES (@FirmaAdi, @YetkiliKisi, @Telefon, @Email, @Sehir);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_Tedarikciler_Guncelle
    @TedarikciID INT,
    @FirmaAdi    NVARCHAR(120),
    @YetkiliKisi NVARCHAR(80)  = NULL,
    @Telefon     NVARCHAR(20)  = NULL,
    @Email       NVARCHAR(120) = NULL,
    @Sehir       NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Tedarikciler
    SET FirmaAdi    = @FirmaAdi,
        YetkiliKisi = @YetkiliKisi,
        Telefon     = @Telefon,
        Email       = @Email,
        Sehir       = @Sehir
    WHERE TedarikciID = @TedarikciID;
END
GO

CREATE PROCEDURE dbo.sp_Tedarikciler_Sil
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;
END
GO
/* ===================== MUSTERILER ===================== */
CREATE PROCEDURE dbo.sp_Musteriler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, AdSoyad, Telefon, Email, KayitTarihi
    FROM dbo.Musteriler
    ORDER BY MusteriID DESC;
END
GO

CREATE PROCEDURE dbo.sp_Musteriler_Ekle
    @AdSoyad     NVARCHAR(100),
    @Telefon     NVARCHAR(20)  = NULL,
    @Email       NVARCHAR(120) = NULL,
    @KayitTarihi DATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Musteriler (AdSoyad, Telefon, Email, KayitTarihi)
    VALUES (@AdSoyad, @Telefon, @Email, @KayitTarihi);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_Musteriler_Guncelle
    @MusteriID   INT,
    @AdSoyad     NVARCHAR(100),
    @Telefon     NVARCHAR(20)  = NULL,
    @Email       NVARCHAR(120) = NULL,
    @KayitTarihi DATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Musteriler
    SET AdSoyad     = @AdSoyad,
        Telefon     = @Telefon,
        Email       = @Email,
        KayitTarihi = @KayitTarihi
    WHERE MusteriID = @MusteriID;
END
GO

CREATE PROCEDURE dbo.sp_Musteriler_Sil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
END
GO

/* ===================== URUNLER ===================== */
CREATE PROCEDURE dbo.sp_Urunler_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UrunID, u.UrunAdi, u.Barkod,
        u.KategoriID, k.KategoriAdi,
        u.MarkaID,    m.MarkaAdi,
        u.TedarikciID, t.FirmaAdi AS TedarikciAdi,
        u.BirimFiyat, u.StokMiktari, u.AktifMi
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler  k ON u.KategoriID  = k.KategoriID
    INNER JOIN dbo.Markalar     m ON u.MarkaID     = m.MarkaID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    ORDER BY u.UrunID DESC;
END
GO

CREATE PROCEDURE dbo.sp_Urunler_Ekle
    @UrunAdi     NVARCHAR(120),
    @Barkod      NVARCHAR(30),
    @KategoriID  INT,
    @MarkaID     INT,
    @TedarikciID INT,
    @BirimFiyat  DECIMAL(10,2),
    @StokMiktari INT,
    @AktifMi     BIT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Urunler (UrunAdi, Barkod, KategoriID, MarkaID, TedarikciID, BirimFiyat, StokMiktari, AktifMi)
    VALUES (@UrunAdi, @Barkod, @KategoriID, @MarkaID, @TedarikciID, @BirimFiyat, @StokMiktari, @AktifMi);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_Urunler_Guncelle
    @UrunID      INT,
    @UrunAdi     NVARCHAR(120),
    @Barkod      NVARCHAR(30),
    @KategoriID  INT,
    @MarkaID     INT,
    @TedarikciID INT,
    @BirimFiyat  DECIMAL(10,2),
    @StokMiktari INT,
    @AktifMi     BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Urunler
    SET UrunAdi     = @UrunAdi,
        Barkod      = @Barkod,
        KategoriID  = @KategoriID,
        MarkaID     = @MarkaID,
        TedarikciID = @TedarikciID,
        BirimFiyat  = @BirimFiyat,
        StokMiktari = @StokMiktari,
        AktifMi     = @AktifMi
    WHERE UrunID = @UrunID;
END
GO

CREATE PROCEDURE dbo.sp_Urunler_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;
END
GO

/* ===================== SATISLAR ===================== */
CREATE PROCEDURE dbo.sp_Satislar_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.SatisID, s.MusteriID, m.AdSoyad AS MusteriAdi,
        s.SatisTarihi, s.ToplamTutar, s.OdemeTipi, s.KasiyerAdi
    FROM dbo.Satislar s
    INNER JOIN dbo.Musteriler m ON s.MusteriID = m.MusteriID
    ORDER BY s.SatisID DESC;
END
GO

CREATE PROCEDURE dbo.sp_Satislar_Ekle
    @MusteriID   INT,
    @SatisTarihi DATETIME,
    @ToplamTutar DECIMAL(12,2) = NULL, -- kullanilmaz, toplam trigger ile hesaplanir
    @OdemeTipi   NVARCHAR(30),
    @KasiyerAdi  NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Satislar (MusteriID, SatisTarihi, OdemeTipi, KasiyerAdi)
    VALUES (@MusteriID, @SatisTarihi, @OdemeTipi, @KasiyerAdi);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_Satislar_Guncelle
    @SatisID     INT,
    @MusteriID   INT,
    @SatisTarihi DATETIME,
    @ToplamTutar DECIMAL(12,2) = NULL, -- kullanilmaz, toplam trigger ile hesaplanir
    @OdemeTipi   NVARCHAR(30),
    @KasiyerAdi  NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Satislar
    SET MusteriID   = @MusteriID,
        SatisTarihi = @SatisTarihi,
        OdemeTipi   = @OdemeTipi,
        KasiyerAdi  = @KasiyerAdi
    WHERE SatisID = @SatisID;
END
GO

CREATE PROCEDURE dbo.sp_Satislar_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;
END
GO
/* ===================== SATIS DETAYLARI ===================== */
CREATE PROCEDURE dbo.sp_SatisDetaylari_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        sd.DetayID, sd.SatisID, sd.UrunID,
        u.UrunAdi,
        sd.Adet, sd.BirimFiyat, sd.SatirToplam
    FROM dbo.SatisDetaylari sd
    INNER JOIN dbo.Urunler u ON sd.UrunID = u.UrunID
    ORDER BY sd.DetayID DESC;
END
GO

CREATE PROCEDURE dbo.sp_SatisDetaylari_Ekle
    @SatisID    INT,
    @UrunID     INT,
    @Adet       INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat)
    VALUES (@SatisID, @UrunID, @Adet, @BirimFiyat);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_SatisDetaylari_Guncelle
    @DetayID    INT,
    @SatisID    INT,
    @UrunID     INT,
    @Adet       INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    -- Stok farki ve satis toplami UPDATE trigger'lari ile otomatik guncellenir.
    UPDATE dbo.SatisDetaylari
    SET SatisID    = @SatisID,
        UrunID     = @UrunID,
        Adet       = @Adet,
        BirimFiyat = @BirimFiyat
    WHERE DetayID = @DetayID;
END
GO

CREATE PROCEDURE dbo.sp_SatisDetaylari_Sil
    @DetayID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.SatisDetaylari WHERE DetayID = @DetayID;
END
GO

/* ===================== STOK HAREKET LOG ===================== */
/* Log kayitlari normalde trigger ile olusur. Yonetim ekraninda
   listeleme/silme ve manuel duzeltme ihtiyaci icin CRUD tanimlanmistir. */
CREATE PROCEDURE dbo.sp_StokHareketLog_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        l.LogID, l.UrunID, u.UrunAdi,
        l.EskiStok, l.YeniStok, l.HareketTipi, l.Adet, l.Tarih, l.Aciklama
    FROM dbo.StokHareketLog l
    INNER JOIN dbo.Urunler u ON l.UrunID = u.UrunID
    ORDER BY l.LogID DESC;
END
GO

CREATE PROCEDURE dbo.sp_StokHareketLog_Ekle
    @UrunID      INT,
    @EskiStok    INT,
    @YeniStok    INT,
    @HareketTipi NVARCHAR(30),
    @Adet        INT,
    @Tarih       DATETIME,
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.StokHareketLog (UrunID, EskiStok, YeniStok, HareketTipi, Adet, Tarih, Aciklama)
    VALUES (@UrunID, @EskiStok, @YeniStok, @HareketTipi, @Adet, @Tarih, @Aciklama);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE PROCEDURE dbo.sp_StokHareketLog_Guncelle
    @LogID       INT,
    @UrunID      INT,
    @EskiStok    INT,
    @YeniStok    INT,
    @HareketTipi NVARCHAR(30),
    @Adet        INT,
    @Tarih       DATETIME,
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.StokHareketLog
    SET UrunID      = @UrunID,
        EskiStok    = @EskiStok,
        YeniStok    = @YeniStok,
        HareketTipi = @HareketTipi,
        Adet        = @Adet,
        Tarih       = @Tarih,
        Aciklama    = @Aciklama
    WHERE LogID = @LogID;
END
GO

CREATE PROCEDURE dbo.sp_StokHareketLog_Sil
    @LogID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.StokHareketLog WHERE LogID = @LogID;
END
GO
/* ===================== SATIS YAP ===================== */
/* Satisi ve tum satirlarini tek transaction icinde kaydeder.
   Fiyat Urunler tablosundan alinir. Herhangi bir hata olursa hicbir sey kaydedilmez.

   Kullanim:
     DECLARE @Sepet dbo.SatisSatirListesi;
     INSERT INTO @Sepet (UrunID, Adet) VALUES (1, 2), (4, 1);
     EXEC dbo.usp_SatisYap @MusteriID = 1, @OdemeTipi = N'Nakit',
                           @KasiyerAdi = N'Ayse K.', @Satirlar = @Sepet;
*/
CREATE TYPE dbo.SatisSatirListesi AS TABLE (
    UrunID INT NOT NULL,
    Adet   INT NOT NULL CHECK (Adet > 0)
);
GO

CREATE PROCEDURE dbo.usp_SatisYap
    @MusteriID  INT,
    @OdemeTipi  NVARCHAR(30),
    @KasiyerAdi NVARCHAR(80),
    @Satirlar   dbo.SatisSatirListesi READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM @Satirlar)
            THROW 50001, N'Sepet bos, satis yapilamaz.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Satirlar s
            LEFT JOIN dbo.Urunler u ON u.UrunID = s.UrunID AND u.AktifMi = 1
            WHERE u.UrunID IS NULL
        )
            THROW 50002, N'Sepette bulunmayan veya satisa kapali urun var.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.Satislar (MusteriID, OdemeTipi, KasiyerAdi)
        VALUES (@MusteriID, @OdemeTipi, @KasiyerAdi);

        DECLARE @SatisID INT = SCOPE_IDENTITY();

        -- Stok dusme ve toplam hesaplama trigger'lar tarafindan yapilir
        INSERT INTO dbo.SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat)
        SELECT @SatisID, s.UrunID, s.Adet, u.BirimFiyat
        FROM @Satirlar s
        INNER JOIN dbo.Urunler u ON u.UrunID = s.UrunID;

        COMMIT TRANSACTION;

        SELECT SatisID, ToplamTutar
        FROM dbo.Satislar
        WHERE SatisID = @SatisID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
---------------------------------------------------------------
-- 7) VIEW'LAR (Tum listelemeler ve ozel sorgular VIEW olarak)
---------------------------------------------------------------

-- 7.1 Temel listeleme VIEW'lari
CREATE VIEW dbo.vw_Kategoriler_Liste
AS
    SELECT KategoriID, KategoriAdi, Aciklama
    FROM dbo.Kategoriler;
GO

CREATE VIEW dbo.vw_Markalar_Liste
AS
    SELECT MarkaID, MarkaAdi, Ulke
    FROM dbo.Markalar;
GO

CREATE VIEW dbo.vw_Tedarikciler_Liste
AS
    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Email, Sehir
    FROM dbo.Tedarikciler;
GO

CREATE VIEW dbo.vw_Musteriler_Liste
AS
    SELECT MusteriID, AdSoyad, Telefon, Email, KayitTarihi
    FROM dbo.Musteriler;
GO

CREATE VIEW dbo.vw_Urunler_Detay
AS
    SELECT
        u.UrunID, u.UrunAdi, u.Barkod,
        u.KategoriID, k.KategoriAdi,
        u.MarkaID,    m.MarkaAdi,
        u.TedarikciID, t.FirmaAdi AS TedarikciAdi,
        u.BirimFiyat, u.StokMiktari, u.AktifMi
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler  k ON u.KategoriID  = k.KategoriID
    INNER JOIN dbo.Markalar     m ON u.MarkaID     = m.MarkaID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID;
GO

CREATE VIEW dbo.vw_Satislar_Detay
AS
    SELECT
        s.SatisID, s.MusteriID, m.AdSoyad AS MusteriAdi,
        s.SatisTarihi, s.ToplamTutar, s.OdemeTipi, s.KasiyerAdi
    FROM dbo.Satislar s
    INNER JOIN dbo.Musteriler m ON s.MusteriID = m.MusteriID;
GO

CREATE VIEW dbo.vw_SatisDetaylari_Detay
AS
    SELECT
        sd.DetayID, sd.SatisID, sd.UrunID,
        u.UrunAdi,
        k.KategoriAdi,
        mr.MarkaAdi,
        sd.Adet, sd.BirimFiyat, sd.SatirToplam
    FROM dbo.SatisDetaylari sd
    INNER JOIN dbo.Urunler     u  ON sd.UrunID   = u.UrunID
    INNER JOIN dbo.Kategoriler k  ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Markalar    mr ON u.MarkaID    = mr.MarkaID;
GO

CREATE VIEW dbo.vw_StokHareketLog_Detay
AS
    SELECT
        l.LogID, l.UrunID, u.UrunAdi,
        l.EskiStok, l.YeniStok, l.HareketTipi, l.Adet, l.Tarih, l.Aciklama
    FROM dbo.StokHareketLog l
    INNER JOIN dbo.Urunler u ON l.UrunID = u.UrunID;
GO

-- 7.2 Ozel is mantigi VIEW'lari

-- En pahali 10 urun
CREATE VIEW dbo.vw_EnPahaliUrunler
AS
    SELECT TOP 10
        u.UrunID, u.UrunAdi, u.Barkod,
        k.KategoriAdi, m.MarkaAdi,
        u.BirimFiyat, u.StokMiktari
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
    INNER JOIN dbo.Markalar    m ON u.MarkaID    = m.MarkaID
    WHERE u.AktifMi = 1
    ORDER BY u.BirimFiyat DESC;
GO

-- En cok alisveris yapan musteriler (toplam harcama ve islem sayisi)
CREATE VIEW dbo.vw_EnCokAlisverisYapanMusteriler
AS
    SELECT TOP 10
        m.MusteriID,
        m.AdSoyad,
        COUNT(s.SatisID)        AS AlisverisSayisi,
        SUM(s.ToplamTutar)      AS ToplamHarcama,
        AVG(s.ToplamTutar)      AS OrtalamaSepetTutari,
        MAX(s.SatisTarihi)      AS SonAlisverisTarihi
    FROM dbo.Musteriler m
    INNER JOIN dbo.Satislar s ON m.MusteriID = s.MusteriID
    GROUP BY m.MusteriID, m.AdSoyad
    ORDER BY ToplamHarcama DESC;
GO

-- Kategori bazli satis ozeti
CREATE VIEW dbo.vw_KategoriBazliSatisOzeti
AS
    SELECT
        k.KategoriID,
        k.KategoriAdi,
        COUNT(DISTINCT sd.SatisID) AS SatisSayisi,
        SUM(sd.Adet)               AS ToplamSatilanAdet,
        SUM(sd.SatirToplam)        AS ToplamCiro
    FROM dbo.Kategoriler k
    INNER JOIN dbo.Urunler u       ON k.KategoriID = u.KategoriID
    INNER JOIN dbo.SatisDetaylari sd ON u.UrunID    = sd.UrunID
    GROUP BY k.KategoriID, k.KategoriAdi;
GO

-- Marka bazli stok durumu
CREATE VIEW dbo.vw_MarkaBazliStokDurumu
AS
    SELECT
        m.MarkaID,
        m.MarkaAdi,
        COUNT(u.UrunID)        AS UrunCesidi,
        SUM(u.StokMiktari)     AS ToplamStok,
        SUM(u.StokMiktari * u.BirimFiyat) AS StokDegeriTL
    FROM dbo.Markalar m
    INNER JOIN dbo.Urunler u ON m.MarkaID = u.MarkaID
    GROUP BY m.MarkaID, m.MarkaAdi;
GO

-- Kritik stok urunleri (stok 50 ve altinda)
CREATE VIEW dbo.vw_KritikStokUrunleri
AS
    SELECT
        u.UrunID, u.UrunAdi, u.Barkod,
        k.KategoriAdi, m.MarkaAdi,
        t.FirmaAdi AS TedarikciAdi, t.Telefon AS TedarikciTelefon,
        u.StokMiktari, u.BirimFiyat
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler  k ON u.KategoriID  = k.KategoriID
    INNER JOIN dbo.Markalar     m ON u.MarkaID     = m.MarkaID
    INNER JOIN dbo.Tedarikciler t ON u.TedarikciID = t.TedarikciID
    WHERE u.StokMiktari <= 50 AND u.AktifMi = 1;
GO

-- Aylik satis ozeti
CREATE VIEW dbo.vw_AylikSatisOzeti
AS
    SELECT
        YEAR(SatisTarihi)  AS Yil,
        MONTH(SatisTarihi) AS Ay,
        DATENAME(MONTH, SatisTarihi) AS AyAdi,
        COUNT(SatisID)     AS SatisAdedi,
        SUM(ToplamTutar)   AS ToplamCiro,
        AVG(ToplamTutar)   AS OrtalamaSepet
    FROM dbo.Satislar
    GROUP BY YEAR(SatisTarihi), MONTH(SatisTarihi), DATENAME(MONTH, SatisTarihi);
GO

---------------------------------------------------------------
-- 8) OZEL SORGULAR (Raporlama / calistirip kontrol etmek icin)
--    Ayni sorgular yukarida VIEW olarak da olusturuldu.
---------------------------------------------------------------

-- 8.1 En pahali urunler
SELECT * FROM dbo.vw_EnPahaliUrunler ORDER BY BirimFiyat DESC;

-- 8.2 En cok alisveris yapan musteriler
SELECT * FROM dbo.vw_EnCokAlisverisYapanMusteriler ORDER BY ToplamHarcama DESC;

-- 8.3 Kategori bazli toplam satis / ciro
SELECT * FROM dbo.vw_KategoriBazliSatisOzeti ORDER BY ToplamCiro DESC;

-- 8.4 Marka bazli stok durumu
SELECT * FROM dbo.vw_MarkaBazliStokDurumu ORDER BY StokDegeriTL DESC;

-- 8.5 Kritik stoktaki urunler (50 ve alti)
SELECT * FROM dbo.vw_KritikStokUrunleri ORDER BY StokMiktari ASC;

-- 8.6 Aylik satis ozeti
SELECT * FROM dbo.vw_AylikSatisOzeti ORDER BY Yil, Ay;

-- 8.7 Ek: Belirli tarihte satilan urunlerin detayi (join ornegi)
SELECT
    s.SatisID, s.SatisTarihi, m.AdSoyad,
    u.UrunAdi, sd.Adet, sd.BirimFiyat, sd.SatirToplam,
    s.OdemeTipi, s.KasiyerAdi
FROM dbo.Satislar s
INNER JOIN dbo.Musteriler m      ON s.MusteriID = m.MusteriID
INNER JOIN dbo.SatisDetaylari sd ON s.SatisID   = sd.SatisID
INNER JOIN dbo.Urunler u         ON sd.UrunID   = u.UrunID
WHERE s.SatisTarihi >= '2026-04-01' AND s.SatisTarihi < '2026-05-01'
ORDER BY s.SatisTarihi DESC;

-- 8.8 Ek: Hic satisi olmayan urunler (LEFT JOIN / stokta bekleyen)
SELECT
    u.UrunID, u.UrunAdi, k.KategoriAdi, u.StokMiktari, u.BirimFiyat
FROM dbo.Urunler u
INNER JOIN dbo.Kategoriler k ON u.KategoriID = k.KategoriID
LEFT JOIN dbo.SatisDetaylari sd ON u.UrunID = sd.UrunID
WHERE sd.DetayID IS NULL
ORDER BY u.StokMiktari DESC;
GO

---------------------------------------------------------------
-- 9) HIZLI KONTROL SORGULARI
---------------------------------------------------------------
SELECT 'Kategoriler' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Kategoriler
UNION ALL SELECT 'Markalar', COUNT(*) FROM dbo.Markalar
UNION ALL SELECT 'Tedarikciler', COUNT(*) FROM dbo.Tedarikciler
UNION ALL SELECT 'Musteriler', COUNT(*) FROM dbo.Musteriler
UNION ALL SELECT 'Urunler', COUNT(*) FROM dbo.Urunler
UNION ALL SELECT 'Satislar', COUNT(*) FROM dbo.Satislar
UNION ALL SELECT 'SatisDetaylari', COUNT(*) FROM dbo.SatisDetaylari
UNION ALL SELECT 'StokHareketLog', COUNT(*) FROM dbo.StokHareketLog;
GO

-- Trigger kontrolu: loglar olusmus mu?
SELECT TOP 10 * FROM dbo.vw_StokHareketLog_Detay ORDER BY LogID DESC;
GO
