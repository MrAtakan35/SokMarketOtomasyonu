/* ============================================================
   SOK MARKET OTOMASYONU - SATIS IADESI
   Bir satisi tamamen iade eder:
     1) Iade bilgisi SatisIadeleri tablosuna yazilir (denetim kaydi)
     2) Satis kalemleri silinir -> trg_SatisDetay_StokIade tetikleyicisi
        urunleri stoga geri ekler ve StokHareketLog'a 'IADE' yazar
     3) Satis kaydi silinir -> ciro ve musteri puani kendiliginden duser
   Hepsi tek islemde (transaction) yapilir; hata olursa hicbir sey degismez.

   Onkosul: database.sql calistirilmis olmali.
   Tekrar calistirilabilir, mevcut verilere dokunmaz.
   ============================================================ */
USE SokMarketDB;
GO

IF OBJECT_ID('dbo.SatisIadeleri', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SatisIadeleri (
        IadeID       INT IDENTITY(1,1) NOT NULL,
        SatisID      INT           NOT NULL,   -- iade edilen satisin eski numarasi (satis silindigi icin FK yok)
        MusteriID    INT           NOT NULL,
        MusteriAdi   NVARCHAR(100) NOT NULL,
        SatisTarihi  DATETIME      NOT NULL,
        IadeTarihi   DATETIME      NOT NULL CONSTRAINT DF_SatisIadeleri_Tarih DEFAULT (GETDATE()),
        ToplamTutar  DECIMAL(12,2) NOT NULL,
        KalemSayisi  INT           NOT NULL,
        Urunler      NVARCHAR(1000) NULL,
        OdemeTipi    NVARCHAR(30)  NOT NULL,
        KasiyerAdi   NVARCHAR(80)  NOT NULL,
        Aciklama     NVARCHAR(200) NULL,
        CONSTRAINT PK_SatisIadeleri PRIMARY KEY CLUSTERED (IadeID)
    );
END
GO

-- Musteriler ile iliski (tablo daha once kurulduysa da eklenir)
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_SatisIadeleri_Musteriler')
    ALTER TABLE dbo.SatisIadeleri
        ADD CONSTRAINT FK_SatisIadeleri_Musteriler FOREIGN KEY (MusteriID) REFERENCES dbo.Musteriler(MusteriID);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_SatisIadeleri_MusteriID' AND object_id = OBJECT_ID('dbo.SatisIadeleri'))
    CREATE NONCLUSTERED INDEX IX_SatisIadeleri_MusteriID ON dbo.SatisIadeleri (MusteriID);
GO

CREATE OR ALTER VIEW dbo.vw_SatisIadeleri
AS
    SELECT IadeID, SatisID, MusteriAdi, SatisTarihi, IadeTarihi, ToplamTutar,
           KalemSayisi, Urunler, OdemeTipi, KasiyerAdi, Aciklama
    FROM dbo.SatisIadeleri;
GO

CREATE OR ALTER PROCEDURE dbo.usp_SatisIade
    @SatisID  INT,
    @Aciklama NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
            THROW 50021, N'Iade edilecek satis bulunamadi.', 1;

        BEGIN TRANSACTION;

        -- Denetim kaydi (urun listesi: "2 x Mis Ayran 1 Lt; 1 x ...")
        INSERT INTO dbo.SatisIadeleri
            (SatisID, MusteriID, MusteriAdi, SatisTarihi, ToplamTutar, KalemSayisi, Urunler, OdemeTipi, KasiyerAdi, Aciklama)
        SELECT
            s.SatisID, s.MusteriID, m.AdSoyad, s.SatisTarihi, s.ToplamTutar,
            (SELECT COUNT(*) FROM dbo.SatisDetaylari d WHERE d.SatisID = s.SatisID),
            LEFT(STUFF((SELECT N'; ' + CAST(d.Adet AS NVARCHAR(10)) + N' x ' + u.UrunAdi
                        FROM dbo.SatisDetaylari d
                        INNER JOIN dbo.Urunler u ON u.UrunID = d.UrunID
                        WHERE d.SatisID = s.SatisID
                        ORDER BY d.DetayID
                        FOR XML PATH(N''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N''), 1000),
            s.OdemeTipi, s.KasiyerAdi, @Aciklama
        FROM dbo.Satislar s
        INNER JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
        WHERE s.SatisID = @SatisID;

        DECLARE @IadeID INT = SCOPE_IDENTITY();

        DELETE FROM dbo.SatisDetaylari WHERE SatisID = @SatisID;  -- tetikleyici stogu geri ekler
        DELETE FROM dbo.Satislar       WHERE SatisID = @SatisID;

        COMMIT TRANSACTION;

        SELECT IadeID, SatisID, ToplamTutar, KalemSayisi FROM dbo.SatisIadeleri WHERE IadeID = @IadeID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Ornek: EXEC dbo.usp_SatisIade @SatisID = 5, @Aciklama = N'Musteri vazgecti';
-- Ornek: SELECT * FROM dbo.vw_SatisIadeleri ORDER BY IadeID DESC;
