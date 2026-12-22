/* ============================================================
   MAL ALIMI (TEDARIKCIDEN STOK GIRISI)
   database.sql calistirildiktan SONRA calistirilir.
   Tekrar calistirilabilir, mevcut verileri silmez.

   Is mantigi:
   - Tedarikciden mal alinca stok artar ve StokHareketLog'a 'GIRIS' yazilir.
   - Bir tedarikciden yalnizca kendi urunleri alinabilir.
   - Alim iptal edilirse stok geri dusulur; urun cok satildiysa iptal reddedilir.
   - usp_MalAlimiYap alimi tek islemde (transaction) kaydeder.
   ============================================================ */
USE SokMarketDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID('dbo.MalAlimlari', 'U') IS NULL
CREATE TABLE dbo.MalAlimlari (
    AlimID        INT IDENTITY(1,1) NOT NULL,
    TedarikciID   INT NOT NULL,
    AlimTarihi    DATETIME NOT NULL CONSTRAINT DF_MalAlimlari_Tarih DEFAULT (GETDATE()),
    ToplamMaliyet DECIMAL(12,2) NOT NULL CONSTRAINT DF_MalAlimlari_Toplam DEFAULT (0),
    Aciklama      NVARCHAR(200) NULL,
    CONSTRAINT PK_MalAlimlari PRIMARY KEY CLUSTERED (AlimID),
    CONSTRAINT FK_MalAlimlari_Tedarikciler FOREIGN KEY (TedarikciID) REFERENCES dbo.Tedarikciler(TedarikciID)
);
GO

IF OBJECT_ID('dbo.MalAlimDetaylari', 'U') IS NULL
CREATE TABLE dbo.MalAlimDetaylari (
    DetayID      INT IDENTITY(1,1) NOT NULL,
    AlimID       INT NOT NULL,
    UrunID       INT NOT NULL,
    Adet         INT NOT NULL,
    BirimMaliyet DECIMAL(10,2) NOT NULL,
    SatirToplam  AS (CONVERT(DECIMAL(12,2), Adet * BirimMaliyet)) PERSISTED,
    CONSTRAINT PK_MalAlimDetaylari PRIMARY KEY CLUSTERED (DetayID),
    CONSTRAINT CK_MalAlimDetay_Adet CHECK (Adet > 0),
    CONSTRAINT CK_MalAlimDetay_Maliyet CHECK (BirimMaliyet >= 0),
    CONSTRAINT FK_MalAlimDetaylari_MalAlimlari FOREIGN KEY (AlimID) REFERENCES dbo.MalAlimlari(AlimID),
    CONSTRAINT FK_MalAlimDetaylari_Urunler     FOREIGN KEY (UrunID) REFERENCES dbo.Urunler(UrunID)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MalAlimDetaylari_AlimID')
    CREATE NONCLUSTERED INDEX IX_MalAlimDetaylari_AlimID
        ON dbo.MalAlimDetaylari (AlimID) INCLUDE (UrunID, Adet, BirimMaliyet);
GO

---------------------------------------------------------------
-- TRIGGER'LAR
---------------------------------------------------------------

-- Alim satiri eklenince stogu artir ve log yaz
CREATE OR ALTER TRIGGER dbo.trg_MalAlim_StokArttir
ON dbo.MalAlimDetaylari
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.StokHareketLog (UrunID, EskiStok, YeniStok, HareketTipi, Adet, Tarih, Aciklama)
    SELECT
        i.UrunID,
        u.StokMiktari + SUM(i.Adet) OVER (PARTITION BY i.UrunID ORDER BY i.DetayID ROWS UNBOUNDED PRECEDING) - i.Adet,
        u.StokMiktari + SUM(i.Adet) OVER (PARTITION BY i.UrunID ORDER BY i.DetayID ROWS UNBOUNDED PRECEDING),
        N'GIRIS',
        i.Adet,
        GETDATE(),
        N'MalAlimID=' + CAST(i.AlimID AS NVARCHAR(20))
    FROM inserted i
    INNER JOIN dbo.Urunler u ON u.UrunID = i.UrunID;

    UPDATE u
    SET u.StokMiktari = u.StokMiktari + i.Adet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM inserted GROUP BY UrunID) i
        ON u.UrunID = i.UrunID;
END
GO

-- Alim satiri silinince (iptal) stogu geri dus ve log yaz
CREATE OR ALTER TRIGGER dbo.trg_MalAlim_StokAzalt
ON dbo.MalAlimDetaylari
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM deleted GROUP BY UrunID) d
            ON u.UrunID = d.UrunID
        WHERE u.StokMiktari < d.Adet
    )
    BEGIN
        RAISERROR(N'Bu alimdaki urunlerin bir kismi satildigi icin alim iptal edilemez.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    INSERT INTO dbo.StokHareketLog (UrunID, EskiStok, YeniStok, HareketTipi, Adet, Tarih, Aciklama)
    SELECT
        d.UrunID,
        u.StokMiktari - SUM(d.Adet) OVER (PARTITION BY d.UrunID ORDER BY d.DetayID ROWS UNBOUNDED PRECEDING) + d.Adet,
        u.StokMiktari - SUM(d.Adet) OVER (PARTITION BY d.UrunID ORDER BY d.DetayID ROWS UNBOUNDED PRECEDING),
        N'ALIM IPTAL',
        d.Adet,
        GETDATE(),
        N'MalAlimID=' + CAST(d.AlimID AS NVARCHAR(20))
    FROM deleted d
    INNER JOIN dbo.Urunler u ON u.UrunID = d.UrunID;

    UPDATE u
    SET u.StokMiktari = u.StokMiktari - d.Adet
    FROM dbo.Urunler u
    INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM deleted GROUP BY UrunID) d
        ON u.UrunID = d.UrunID;
END
GO

-- Alim satirlari degistirilemez: stok tutarsiz kalmasin diye silinip yeniden eklenir
CREATE OR ALTER TRIGGER dbo.trg_MalAlim_Guncelleme
ON dbo.MalAlimDetaylari
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    RAISERROR(N'Alim satiri guncellenemez. Alimi iptal edip yeniden girin.', 16, 1);
    ROLLBACK TRANSACTION;
END
GO

-- Alim toplam maliyetini satirlardan hesapla
CREATE OR ALTER TRIGGER dbo.trg_MalAlim_ToplamHesapla
ON dbo.MalAlimDetaylari
AFTER INSERT, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE a
    SET a.ToplamMaliyet = ISNULL((SELECT SUM(d.SatirToplam)
                                  FROM dbo.MalAlimDetaylari d
                                  WHERE d.AlimID = a.AlimID), 0)
    FROM dbo.MalAlimlari a
    WHERE a.AlimID IN (SELECT AlimID FROM inserted
                       UNION
                       SELECT AlimID FROM deleted);
END
GO

---------------------------------------------------------------
-- PROSEDURLER
---------------------------------------------------------------
IF TYPE_ID(N'dbo.MalAlimSatirListesi') IS NULL
CREATE TYPE dbo.MalAlimSatirListesi AS TABLE (
    UrunID       INT NOT NULL,
    Adet         INT NOT NULL CHECK (Adet > 0),
    BirimMaliyet DECIMAL(10,2) NOT NULL CHECK (BirimMaliyet >= 0)
);
GO

/* Kullanim:
     DECLARE @Alim dbo.MalAlimSatirListesi;
     INSERT INTO @Alim (UrunID, Adet, BirimMaliyet) VALUES (1, 50, 25.00), (2, 20, 70.00);
     EXEC dbo.usp_MalAlimiYap @TedarikciID = 3, @Aciklama = N'Haftalik siparis', @Satirlar = @Alim;
*/
CREATE OR ALTER PROCEDURE dbo.usp_MalAlimiYap
    @TedarikciID INT,
    @Aciklama    NVARCHAR(200) = NULL,
    @Satirlar    dbo.MalAlimSatirListesi READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM @Satirlar)
            THROW 50011, N'Alim listesi bos.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
            THROW 50012, N'Tedarikci bulunamadi.', 1;

        IF EXISTS (
            SELECT 1
            FROM @Satirlar s
            LEFT JOIN dbo.Urunler u ON u.UrunID = s.UrunID AND u.TedarikciID = @TedarikciID
            WHERE u.UrunID IS NULL
        )
            THROW 50013, N'Listedeki urunlerden biri bu tedarikcinin urunu degil.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.MalAlimlari (TedarikciID, Aciklama)
        VALUES (@TedarikciID, @Aciklama);

        DECLARE @AlimID INT = SCOPE_IDENTITY();

        -- Stok artisi, log ve toplam maliyet trigger'lar tarafindan yapilir
        INSERT INTO dbo.MalAlimDetaylari (AlimID, UrunID, Adet, BirimMaliyet)
        SELECT @AlimID, UrunID, Adet, BirimMaliyet FROM @Satirlar;

        COMMIT TRANSACTION;

        SELECT AlimID, ToplamMaliyet FROM dbo.MalAlimlari WHERE AlimID = @AlimID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_MalAlimiIptal
    @AlimID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.MalAlimlari WHERE AlimID = @AlimID)
            THROW 50014, N'Alim kaydi bulunamadi.', 1;

        BEGIN TRANSACTION;
        DELETE FROM dbo.MalAlimDetaylari WHERE AlimID = @AlimID;
        DELETE FROM dbo.MalAlimlari      WHERE AlimID = @AlimID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

---------------------------------------------------------------
-- VIEW'LAR
---------------------------------------------------------------
CREATE OR ALTER VIEW dbo.vw_MalAlimlari
AS
    SELECT
        a.AlimID, a.AlimTarihi, t.FirmaAdi AS Tedarikci,
        (SELECT COUNT(*) FROM dbo.MalAlimDetaylari d WHERE d.AlimID = a.AlimID) AS KalemSayisi,
        a.ToplamMaliyet, a.Aciklama
    FROM dbo.MalAlimlari a
    INNER JOIN dbo.Tedarikciler t ON t.TedarikciID = a.TedarikciID;
GO

CREATE OR ALTER VIEW dbo.vw_MalAlimDetaylari_Detay
AS
    SELECT
        d.DetayID, d.AlimID, a.AlimTarihi, t.FirmaAdi AS Tedarikci,
        u.UrunAdi, d.Adet, d.BirimMaliyet, d.SatirToplam
    FROM dbo.MalAlimDetaylari d
    INNER JOIN dbo.MalAlimlari  a ON a.AlimID = d.AlimID
    INNER JOIN dbo.Tedarikciler t ON t.TedarikciID = a.TedarikciID
    INNER JOIN dbo.Urunler      u ON u.UrunID = d.UrunID;
GO
