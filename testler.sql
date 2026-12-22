/* ============================================================
   SOK MARKET OTOMASYONU - OTOMATIK TESTLER
   Veritabanindaki is kurallarini (stok, toplam, loglar) kontrol eder.
   Tum islemler bir transaction icinde yapilir ve SONUNDA GERI ALINIR,
   yani gercek verinize hicbir sey eklenmez / degismez.

   Onkosul: database.sql ve mal_alimi.sql calistirilmis olmali.
   Calistirma: scripti ac -> Execute (F5). "Messages" sekmesinde
   her test icin PASS / FAIL ve en altta ozet gorunur.
   ============================================================ */
USE SokMarketDB;
GO
SET NOCOUNT ON;

DECLARE @gecen INT = 0, @kalan INT = 0;
DECLARE @sonuclar TABLE (Sira INT IDENTITY, Test NVARCHAR(120), Sonuc NVARCHAR(4));

DECLARE @UrunID INT, @TedarikciID INT, @MusteriID INT, @Kasiyer NVARCHAR(80);
DECLARE @Fiyat DECIMAL(10,2), @StokOnce INT, @StokSonra INT;
DECLARE @SatisID INT, @AlimID INT, @Toplam DECIMAL(12,2), @Beklenen DECIMAL(12,2);

-- Stogu bol, aktif bir urun, bir musteri ve var olan bir kasiyer sec
SELECT TOP (1) @UrunID = UrunID, @TedarikciID = TedarikciID, @Fiyat = BirimFiyat, @StokOnce = StokMiktari
FROM dbo.Urunler WHERE AktifMi = 1 AND StokMiktari >= 20 ORDER BY UrunID;
SELECT TOP (1) @MusteriID = MusteriID FROM dbo.Musteriler ORDER BY MusteriID;
SELECT TOP (1) @Kasiyer = KasiyerAdi FROM dbo.Satislar WHERE KasiyerAdi IS NOT NULL ORDER BY SatisID DESC;

BEGIN TRANSACTION;

-- ---------- 1) Satis: stok dusuyor, toplam dogru hesaplaniyor ----------
DECLARE @satir dbo.SatisSatirListesi;
INSERT INTO @satir VALUES (@UrunID, 3);
DECLARE @onceSatis INT = (SELECT ISNULL(MAX(SatisID), 0) FROM dbo.Satislar);
EXEC dbo.usp_SatisYap @MusteriID = @MusteriID, @OdemeTipi = N'Nakit', @KasiyerAdi = @Kasiyer, @Satirlar = @satir;
SELECT @SatisID = MAX(SatisID) FROM dbo.Satislar;
SELECT @StokSonra = StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID;
SELECT @Toplam = ToplamTutar FROM dbo.Satislar WHERE SatisID = @SatisID;

INSERT INTO @sonuclar VALUES (N'Satis kaydi olustu', CASE WHEN @SatisID > @onceSatis THEN N'PASS' ELSE N'FAIL' END);
INSERT INTO @sonuclar VALUES (N'Satis sonrasi stok 3 azaldi', CASE WHEN @StokSonra = @StokOnce - 3 THEN N'PASS' ELSE N'FAIL' END);
INSERT INTO @sonuclar VALUES (N'Satis toplami = adet x fiyat', CASE WHEN @Toplam = 3 * @Fiyat THEN N'PASS' ELSE N'FAIL' END);
INSERT INTO @sonuclar VALUES (N'Satis stok logu yazildi',
    CASE WHEN EXISTS (SELECT 1 FROM dbo.StokHareketLog WHERE UrunID = @UrunID AND EskiStok = @StokOnce AND YeniStok = @StokSonra) THEN N'PASS' ELSE N'FAIL' END);

-- ---------- 2) Ayni urun iki satirda: stok ikisi kadar dusuyor ----------
DELETE FROM @satir;
INSERT INTO @satir VALUES (@UrunID, 1), (@UrunID, 2);
SET @StokOnce = @StokSonra;
EXEC dbo.usp_SatisYap @MusteriID = @MusteriID, @OdemeTipi = N'Nakit', @KasiyerAdi = @Kasiyer, @Satirlar = @satir;
SELECT @StokSonra = StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID;
INSERT INTO @sonuclar VALUES (N'Ayni urun 2 satirda: stok 3 azaldi', CASE WHEN @StokSonra = @StokOnce - 3 THEN N'PASS' ELSE N'FAIL' END);

-- ---------- 3) Mal alimi: stok artiyor, toplam maliyet dogru ----------
DECLARE @alim dbo.MalAlimSatirListesi;
INSERT INTO @alim VALUES (@UrunID, 10, 5.00);
SET @StokOnce = @StokSonra;
EXEC dbo.usp_MalAlimiYap @TedarikciID = @TedarikciID, @Aciklama = N'otomatik test', @Satirlar = @alim;
SELECT @AlimID = MAX(AlimID) FROM dbo.MalAlimlari;
SELECT @StokSonra = StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID;
INSERT INTO @sonuclar VALUES (N'Mal alimi sonrasi stok 10 artti', CASE WHEN @StokSonra = @StokOnce + 10 THEN N'PASS' ELSE N'FAIL' END);
INSERT INTO @sonuclar VALUES (N'Mal alimi toplam maliyeti 50',
    CASE WHEN (SELECT ToplamMaliyet FROM dbo.MalAlimlari WHERE AlimID = @AlimID) = 50.00 THEN N'PASS' ELSE N'FAIL' END);

-- ---------- 4) Mal alimi iptali: stok geri aliniyor ----------
EXEC dbo.usp_MalAlimiIptal @AlimID = @AlimID;
SELECT @StokSonra = StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID;
INSERT INTO @sonuclar VALUES (N'Alim iptali stogu geri aldi', CASE WHEN @StokSonra = @StokOnce THEN N'PASS' ELSE N'FAIL' END);

-- iade.sql calistirildiysa satis iadesi de sinanir
IF OBJECT_ID('dbo.usp_SatisIade', 'P') IS NOT NULL
BEGIN
    DECLARE @iadeSatis INT = (SELECT MAX(SatisID) FROM dbo.Satislar);
    DECLARE @iadeAdet INT = (SELECT ISNULL(SUM(Adet), 0) FROM dbo.SatisDetaylari WHERE SatisID = @iadeSatis AND UrunID = @UrunID);
    DECLARE @iadeStokOnce INT = (SELECT StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID);
    DECLARE @iadeTutar DECIMAL(12,2) = (SELECT ToplamTutar FROM dbo.Satislar WHERE SatisID = @iadeSatis);
    EXEC dbo.usp_SatisIade @SatisID = @iadeSatis, @Aciklama = N'otomatik test';
    INSERT INTO @sonuclar VALUES (N'Iade: satis kaydi silindi',
        CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @iadeSatis) THEN N'PASS' ELSE N'FAIL' END);
    INSERT INTO @sonuclar VALUES (N'Iade: urunler stoga geri eklendi',
        CASE WHEN (SELECT StokMiktari FROM dbo.Urunler WHERE UrunID = @UrunID) = @iadeStokOnce + @iadeAdet THEN N'PASS' ELSE N'FAIL' END);
    INSERT INTO @sonuclar VALUES (N'Iade: iade kaydi ve tutar dogru',
        CASE WHEN EXISTS (SELECT 1 FROM dbo.SatisIadeleri WHERE SatisID = @iadeSatis AND ToplamTutar = @iadeTutar) THEN N'PASS' ELSE N'FAIL' END);
    INSERT INTO @sonuclar VALUES (N'Iade: stok logu IADE olarak yazildi',
        CASE WHEN EXISTS (SELECT 1 FROM dbo.StokHareketLog WHERE UrunID = @UrunID AND HareketTipi = N'IADE' AND Aciklama LIKE N'%SatisID=' + CAST(@iadeSatis AS NVARCHAR(20))) THEN N'PASS' ELSE N'FAIL' END);
END

-- ---------- 5) Genel tutarlilik: toplamlar ve stok zinciri ----------
INSERT INTO @sonuclar VALUES (N'Tum satis toplamlari detaylarla eslesiyor',
    CASE WHEN NOT EXISTS (
        SELECT 1 FROM dbo.Satislar s
        WHERE s.ToplamTutar <> ISNULL((SELECT SUM(Adet * BirimFiyat) FROM dbo.SatisDetaylari d WHERE d.SatisID = s.SatisID), 0)
    ) THEN N'PASS' ELSE N'FAIL' END);
INSERT INTO @sonuclar VALUES (N'Negatif stoklu urun yok',
    CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE StokMiktari < 0) THEN N'PASS' ELSE N'FAIL' END);
INSERT INTO @sonuclar VALUES (N'Tum tetikleyiciler (trigger) acik',
    CASE WHEN NOT EXISTS (SELECT 1 FROM sys.triggers WHERE is_disabled = 1 AND parent_class = 1) THEN N'PASS' ELSE N'FAIL' END);


-- sadakat.sql calistirildiysa puan kurallari da sinanir
IF OBJECT_ID('dbo.vw_MusteriPuanlari', 'V') IS NOT NULL
BEGIN
    INSERT INTO @sonuclar VALUES (N'Puan = harcama / 5 (asagi yuvarlanir)',
        CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.vw_MusteriPuanlari WHERE Puan <> FLOOR(ToplamHarcama / 5)) THEN N'PASS' ELSE N'FAIL' END);
    INSERT INTO @sonuclar VALUES (N'Seviyeler dogru (Bronz/Gumus/Altin)',
        CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.vw_MusteriPuanlari
                              WHERE Seviye <> CASE WHEN Puan >= 150 THEN N'Altın' WHEN Puan >= 50 THEN N'Gümüş' ELSE N'Bronz' END)
             THEN N'PASS' ELSE N'FAIL' END);
END

-- ---------- 6) Hatali girisler reddediliyor ----------
-- (Prosedurler hatada kendi transaction''ini geri alir; bu yuzden en sonda.)
DECLARE @hata INT;
DELETE FROM @satir;
SET @hata = 0;
BEGIN TRY EXEC dbo.usp_SatisYap @MusteriID = @MusteriID, @OdemeTipi = N'Nakit', @KasiyerAdi = @Kasiyer, @Satirlar = @satir; END TRY
BEGIN CATCH SET @hata = 1; END CATCH
INSERT INTO @sonuclar VALUES (N'Bos sepetle satis reddedilir', CASE WHEN @hata = 1 THEN N'PASS' ELSE N'FAIL' END);

DELETE FROM @alim;
SET @hata = 0;
BEGIN TRY EXEC dbo.usp_MalAlimiYap @TedarikciID = @TedarikciID, @Aciklama = NULL, @Satirlar = @alim; END TRY
BEGIN CATCH SET @hata = 1; END CATCH
INSERT INTO @sonuclar VALUES (N'Bos listeyle mal alimi reddedilir', CASE WHEN @hata = 1 THEN N'PASS' ELSE N'FAIL' END);

SET @hata = 0;
INSERT INTO @alim VALUES (@UrunID, 1, 1.00);
BEGIN TRY EXEC dbo.usp_MalAlimiYap @TedarikciID = -1, @Aciklama = NULL, @Satirlar = @alim; END TRY
BEGIN CATCH SET @hata = 1; END CATCH
INSERT INTO @sonuclar VALUES (N'Olmayan tedarikciden alim reddedilir', CASE WHEN @hata = 1 THEN N'PASS' ELSE N'FAIL' END);

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;   -- test verilerini geri al

SELECT Sira, Test, Sonuc FROM @sonuclar ORDER BY Sira;
SELECT @gecen = COUNT(*) FROM @sonuclar WHERE Sonuc = N'PASS';
SELECT @kalan = COUNT(*) FROM @sonuclar WHERE Sonuc = N'FAIL';
PRINT CONCAT(N'SONUC: ', @gecen, N' test gecti, ', @kalan, N' test kaldi. (Test verileri geri alindi.)');
GO
