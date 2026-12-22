/* ============================================================
   SOK MARKET OTOMASYONU - MUSTERI PUAN (SADAKAT) KARTI
   Kural: Her 5 TL'lik alisveris = 1 puan.
   Seviyeler: Bronz (0-49 puan), Gumus (50-149), Altin (150 ve uzeri)

   Puan ayri bir tabloda tutulmaz; satislardan hesaplanir. Boylece
   satis eklenince/silinince puan kendiliginden dogru kalir.

   Onkosul: database.sql calistirilmis olmali.
   Tekrar calistirilabilir (CREATE OR ALTER), mevcut verilere dokunmaz.
   ============================================================ */
USE SokMarketDB;
GO

CREATE OR ALTER FUNCTION dbo.fn_MusteriSeviyesi (@Puan INT)
RETURNS NVARCHAR(10)
AS
BEGIN
    RETURN CASE
        WHEN @Puan >= 150 THEN N'Altın'
        WHEN @Puan >= 50  THEN N'Gümüş'
        ELSE N'Bronz'
    END;
END
GO

CREATE OR ALTER VIEW dbo.vw_MusteriPuanlari
AS
    SELECT
        m.MusteriID,
        m.AdSoyad,
        COUNT(s.SatisID)                              AS SatisSayisi,
        ISNULL(SUM(s.ToplamTutar), 0)                 AS ToplamHarcama,
        CAST(FLOOR(ISNULL(SUM(s.ToplamTutar), 0) / 5) AS INT) AS Puan,
        dbo.fn_MusteriSeviyesi(CAST(FLOOR(ISNULL(SUM(s.ToplamTutar), 0) / 5) AS INT)) AS Seviye,
        CASE
            WHEN FLOOR(ISNULL(SUM(s.ToplamTutar), 0) / 5) < 50  THEN 50  - CAST(FLOOR(ISNULL(SUM(s.ToplamTutar), 0) / 5) AS INT)
            WHEN FLOOR(ISNULL(SUM(s.ToplamTutar), 0) / 5) < 150 THEN 150 - CAST(FLOOR(ISNULL(SUM(s.ToplamTutar), 0) / 5) AS INT)
            ELSE 0
        END                                           AS SonrakiSeviyeIcinKalan
    FROM dbo.Musteriler m
    LEFT JOIN dbo.Satislar s ON s.MusteriID = m.MusteriID
    GROUP BY m.MusteriID, m.AdSoyad;
GO

CREATE OR ALTER PROCEDURE dbo.usp_MusteriPuanGetir
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, AdSoyad, SatisSayisi, ToplamHarcama, Puan, Seviye, SonrakiSeviyeIcinKalan
    FROM dbo.vw_MusteriPuanlari
    WHERE MusteriID = @MusteriID;
END
GO

-- Ornek: en cok puani olan musteriler
-- SELECT TOP (10) * FROM dbo.vw_MusteriPuanlari ORDER BY Puan DESC;
