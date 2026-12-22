using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SokMarketOtomasyon
{
    // Gorunum Form1.Designer.cs dosyasinda, islemler bu dosyada.
    public partial class Form1 : Form
    {
        // Baglanti cumlesi App.config dosyasindaki "SokMarketDB" kaydindan okunur.
        // SQL Server adiniz farkliysa kod yerine App.config icindeki "Data Source" kismini degistirin.
        internal static string BaglantiCumlesi = BaglantiCumlesiniOku();

        private static string BaglantiCumlesiniOku()
        {
            var kayit = System.Configuration.ConfigurationManager.ConnectionStrings["SokMarketDB"];
            return kayit != null && !string.IsNullOrWhiteSpace(kayit.ConnectionString)
                ? kayit.ConnectionString
                : "Data Source=.;Initial Catalog=SokMarketDB;Integrated Security=True;Connect Timeout=5";
        }

        internal static Action<string> Bildir = mesaj => MessageBox.Show(mesaj, "Şok Market");
        internal static Func<string, bool> Onayla = soru =>
            MessageBox.Show(soru, "Şok Market", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private readonly Dictionary<TabPage, Tablo> tablolar = new Dictionary<TabPage, Tablo>();
        private readonly DataTable sepet = new DataTable();
        private readonly DataTable malSepet = new DataTable();
        private DataTable malUrunleri;
        private bool malYukleniyor;
        private Alan musteri, odeme, kasiyer;

        // Rapor adi -> veritabanindaki view adi
        private static readonly Dictionary<string, string> raporlar = new Dictionary<string, string>
        {
            { "En pahalı ürünler", "vw_EnPahaliUrunler" },
            { "En çok satan ürünler", "vw_EnCokSatanUrunler" },
            { "En çok alışveriş yapan müşteriler", "vw_EnCokAlisverisYapanMusteriler" },
            { "Kategori bazlı satış özeti", "vw_KategoriBazliSatisOzeti" },
            { "Marka bazlı stok durumu", "vw_MarkaBazliStokDurumu" },
            { "Kritik stok ürünleri", "vw_KritikStokUrunleri" },
            { "Aylık satış özeti", "vw_AylikSatisOzeti" },
            { "Günlük ciro", "vw_GunlukCiro" },
            { "Kasiyer performansı", "vw_KasiyerPerformansi" },
            { "Ödeme tipi dağılımı", "vw_OdemeTipiDagilimi" },
            { "Hiç satılmayan ürünler", "vw_HicSatilmayanUrunler" },
            { "Mal alımları", "vw_MalAlimlari" },
            { "Müşteri puan durumu", "vw_MusteriPuanlari" },
            { "Satış iadeleri", "vw_SatisIadeleri" }
        };

        public Form1()
        {
            InitializeComponent();

            // Tum tablolarda sutun basliklari Turkce ve duzgun yazilir.
            foreach (var izgara in IzgaralariBul(this))
                izgara.DataBindingComplete += Izgara_DataBindingComplete;

            // Cizimli paneller titremesin
            foreach (Control c in new Control[] { pnlHero })
            {
                typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(c, true, null);
                c.Resize += (o, a) => ((Control)o).Invalidate();
            }

            // Ust sekme basliklari gizlenir, gezinme soldaki menuden yapilir.
            // (Tasarim ekraninda sekmeler duzenleme icin gorunur kalir.)
            tabSekmeler.Appearance = TabAppearance.FlatButtons;
            tabSekmeler.ItemSize = new Size(0, 1);
            tabSekmeler.SizeMode = TabSizeMode.Fixed;
            lblTarih.Text = DateTime.Now.ToString("d MMMM yyyy, dddd", new CultureInfo("tr-TR"));
            lblTarih.Font = new Font("Segoe UI", 10F);
            KayitliTemayiYukle();

            musteri = new Alan("MusteriID", "Müşteri", cmbSatis_Musteri, true)
                .Kaynak("sp_Musteriler_Listele", "MusteriID", "AdSoyad");
            odeme = new Alan("OdemeTipi", "Ödeme tipi", cmbSatis_Odeme, true);
            kasiyer = new Alan("KasiyerAdi", "Kasiyer", txtSatis_Kasiyer, true);
            odeme.Temizle();

            sepet.Columns.Add("UrunID", typeof(int));
            sepet.Columns.Add("Urun", typeof(string));
            sepet.Columns.Add("Adet", typeof(int));
            sepet.Columns.Add("BirimFiyat", typeof(decimal));
            sepet.Columns.Add("Tutar", typeof(decimal), "Adet * BirimFiyat");
            dgvSepet.DataSource = sepet;
            dgvSepet.Columns["UrunID"].Visible = false;
            ToplamiYaz();

            malSepet.Columns.Add("UrunID", typeof(int));
            malSepet.Columns.Add("Urun", typeof(string));
            malSepet.Columns.Add("Adet", typeof(int));
            malSepet.Columns.Add("BirimMaliyet", typeof(decimal));
            malSepet.Columns.Add("Tutar", typeof(decimal), "Adet * BirimMaliyet");
            dgvMalSepet.DataSource = malSepet;
            dgvMalSepet.Columns["UrunID"].Visible = false;
            MalToplamiYaz();

            // Her sekmedeki kutularin hangi prosedur parametresine ait oldugu
            tablolar.Add(tabUrunler, new Tablo("Urunler", "UrunID", dgvUrunler, txtAraUrunler,
                    new Alan("UrunAdi", "Ürün adı", txtUrunler_UrunAdi, true),
                    new Alan("Barkod", "Barkod", txtUrunler_Barkod, true),
                    new Alan("KategoriID", "Kategori", cmbUrunler_KategoriID, true).Kaynak("sp_Kategoriler_Listele", "KategoriID", "KategoriAdi"),
                    new Alan("MarkaID", "Marka", cmbUrunler_MarkaID, true).Kaynak("sp_Markalar_Listele", "MarkaID", "MarkaAdi"),
                    new Alan("TedarikciID", "Tedarikçi", cmbUrunler_TedarikciID, true).Kaynak("sp_Tedarikciler_Listele", "TedarikciID", "FirmaAdi"),
                    new Alan("BirimFiyat", "Birim fiyat", numUrunler_BirimFiyat, false),
                    new Alan("StokMiktari", "Stok", numUrunler_StokMiktari, false),
                    new Alan("AktifMi", "Satışta", chkUrunler_AktifMi, false)));
            tablolar.Add(tabKategoriler, new Tablo("Kategoriler", "KategoriID", dgvKategoriler, txtAraKategoriler,
                    new Alan("KategoriAdi", "Kategori adı", txtKategoriler_KategoriAdi, true),
                    new Alan("Aciklama", "Açıklama", txtKategoriler_Aciklama, false)));
            tablolar.Add(tabMarkalar, new Tablo("Markalar", "MarkaID", dgvMarkalar, txtAraMarkalar,
                    new Alan("MarkaAdi", "Marka adı", txtMarkalar_MarkaAdi, true),
                    new Alan("Ulke", "Ülke", txtMarkalar_Ulke, true)));
            tablolar.Add(tabTedarikciler, new Tablo("Tedarikciler", "TedarikciID", dgvTedarikciler, txtAraTedarikciler,
                    new Alan("FirmaAdi", "Firma adı", txtTedarikciler_FirmaAdi, true),
                    new Alan("YetkiliKisi", "Yetkili kişi", txtTedarikciler_YetkiliKisi, false),
                    new Alan("Telefon", "Telefon", txtTedarikciler_Telefon, false),
                    new Alan("Email", "E-posta", txtTedarikciler_Email, false),
                    new Alan("Sehir", "Şehir", txtTedarikciler_Sehir, false)));
            tablolar.Add(tabMusteriler, new Tablo("Musteriler", "MusteriID", dgvMusteriler, txtAraMusteriler,
                    new Alan("AdSoyad", "Ad soyad", txtMusteriler_AdSoyad, true),
                    new Alan("Telefon", "Telefon", txtMusteriler_Telefon, false),
                    new Alan("Email", "E-posta", txtMusteriler_Email, false),
                    new Alan("KayitTarihi", "Kayıt tarihi", dtpMusteriler_KayitTarihi, false)));
            tablolar.Add(tabSatislar, new Tablo("Satislar", "SatisID", dgvSatislar, txtAraSatislar,
                    new Alan("MusteriID", "Müşteri", cmbSatislar_MusteriID, true).Kaynak("sp_Musteriler_Listele", "MusteriID", "AdSoyad"),
                    new Alan("SatisTarihi", "Satış tarihi", dtpSatislar_SatisTarihi, false),
                    new Alan("OdemeTipi", "Ödeme tipi", cmbSatislar_OdemeTipi, false),
                    new Alan("KasiyerAdi", "Kasiyer", txtSatislar_KasiyerAdi, true)));
            tablolar.Add(tabSatisDetaylari, new Tablo("SatisDetaylari", "DetayID", dgvSatisDetaylari, txtAraSatisDetaylari,
                    new Alan("SatisID", "Satış no", cmbSatisDetaylari_SatisID, true).Kaynak("sp_Satislar_Listele", "SatisID", "SatisID"),
                    new Alan("UrunID", "Ürün", cmbSatisDetaylari_UrunID, true).Kaynak("sp_Urunler_Listele", "UrunID", "UrunAdi"),
                    new Alan("Adet", "Adet", numSatisDetaylari_Adet, false),
                    new Alan("BirimFiyat", "Birim fiyat", numSatisDetaylari_BirimFiyat, false)));
            tablolar.Add(tabStokHareketLog, new Tablo("StokHareketLog", "LogID", dgvStokHareketLog, txtAraStokHareketLog,
                    new Alan("UrunID", "Ürün", cmbStokHareketLog_UrunID, true).Kaynak("sp_Urunler_Listele", "UrunID", "UrunAdi"),
                    new Alan("EskiStok", "Eski stok", numStokHareketLog_EskiStok, false),
                    new Alan("YeniStok", "Yeni stok", numStokHareketLog_YeniStok, false),
                    new Alan("HareketTipi", "Hareket tipi", txtStokHareketLog_HareketTipi, true),
                    new Alan("Adet", "Adet", numStokHareketLog_Adet, false),
                    new Alan("Tarih", "Tarih", dtpStokHareketLog_Tarih, false),
                    new Alan("Aciklama", "Açıklama", txtStokHareketLog_Aciklama, false)));
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            SekmeyiYenile();
        }

        private void tabSekmeler_SelectedIndexChanged(object sender, EventArgs e)
        {
            MenuyuBoya();
            SekmeyiYenile();
        }

        // ---------------- Tablo gorunumu ----------------
        private static readonly Dictionary<string, string> Basliklar = new Dictionary<string, string>
        {
            { "UrunID", "Ürün No" }, { "KategoriID", "Kategori No" }, { "MarkaID", "Marka No" }, { "TedarikciID", "Tedarikçi No" },
            { "MusteriID", "Müşteri No" }, { "SatisID", "Satış No" }, { "DetayID", "Detay No" }, { "LogID", "Kayıt No" }, { "AlimID", "Alım No" },
            { "UrunAdi", "Ürün Adı" }, { "Urun", "Ürün" }, { "KategoriAdi", "Kategori" }, { "MarkaAdi", "Marka" },
            { "TedarikciAdi", "Tedarikçi" }, { "Tedarikci", "Tedarikçi" }, { "TedarikciTelefon", "Tedarikçi Telefon" },
            { "BirimFiyat", "Birim Fiyat" }, { "BirimMaliyet", "Birim Maliyet" }, { "StokMiktari", "Stok" }, { "AktifMi", "Satışta" },
            { "Aciklama", "Açıklama" }, { "Ulke", "Ülke" }, { "FirmaAdi", "Firma" }, { "YetkiliKisi", "Yetkili" },
            { "Email", "E-posta" }, { "Sehir", "Şehir" }, { "AdSoyad", "Ad Soyad" }, { "KayitTarihi", "Kayıt Tarihi" },
            { "MusteriAdi", "Müşteri" }, { "SatisTarihi", "Satış Tarihi" }, { "AlimTarihi", "Alım Tarihi" },
            { "ToplamTutar", "Toplam Tutar" }, { "ToplamMaliyet", "Toplam Maliyet" }, { "OdemeTipi", "Ödeme Tipi" },
            { "KasiyerAdi", "Kasiyer" }, { "SatirToplam", "Satır Toplamı" }, { "EskiStok", "Eski Stok" }, { "YeniStok", "Yeni Stok" },
            { "HareketTipi", "Hareket" }, { "ToplamCiro", "Toplam Ciro" }, { "SatisSayisi", "Satış Sayısı" }, { "KalemSayisi", "Kalem Sayısı" },
            { "ToplamAdet", "Toplam Adet" }, { "ToplamSatilanAdet", "Satılan Adet" }, { "UrunCesidi", "Ürün Çeşidi" },
            { "ToplamStok", "Toplam Stok" }, { "StokDegeriTL", "Stok Değeri (TL)" }, { "AlisverisSayisi", "Alışveriş Sayısı" },
            { "ToplamHarcama", "Toplam Harcama" }, { "OrtalamaSepetTutari", "Ort. Sepet" }, { "OrtalamaSepet", "Ort. Sepet" },
            { "SonAlisverisTarihi", "Son Alışveriş" }, { "Yil", "Yıl" }, { "AyAdi", "Ay Adı" }, { "Gun", "Gün" }, { "YuzdePay", "Yüzde (%)" }
        };

        private static IEnumerable<DataGridView> IzgaralariBul(Control kap)
        {
            foreach (Control c in kap.Controls)
            {
                var izgara = c as DataGridView;
                if (izgara != null) yield return izgara;
                foreach (var alt in IzgaralariBul(c)) yield return alt;
            }
        }

        // Sutun basliklarini duzeltir, son sutunu bos alani dolduracak sekilde genisletir.
        private void Izgara_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var izgara = (DataGridView)sender;
            foreach (DataGridViewColumn sutun in izgara.Columns)
            {
                string baslik;
                sutun.HeaderText = Basliklar.TryGetValue(sutun.Name, out baslik)
                    ? baslik
                    : Regex.Replace(sutun.Name, "(?<=[a-z])(?=[A-Z])", " ");
            }

            // Urunler listesinde kritik stoktaki (50 ve alti) satirlar kirmizi yazilir.
            if (izgara == dgvUrunler && izgara.Columns.Contains("StokMiktari"))
                foreach (DataGridViewRow satir in izgara.Rows)
                {
                    object stok = satir.Cells["StokMiktari"].Value;
                    if (stok != null && stok != DBNull.Value && Convert.ToInt32(stok) <= 50)
                    {
                        satir.DefaultCellStyle.ForeColor = koyuTema ? Color.FromArgb(252, 165, 165) : Color.FromArgb(185, 28, 28);
                        satir.Cells["StokMiktari"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    }
                }

            if (izgara.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.Fill) return;
            var son = izgara.Columns.Cast<DataGridViewColumn>().LastOrDefault(c => c.Visible);
            if (son != null)
            {
                son.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                son.MinimumWidth = 120;
            }
        }

        // ---------------- Ana sayfa cizimleri (logo, desen) ----------------
        private static void SepetCiz(Graphics g, RectangleF r, Color renk)
        {
            using (var kalem = new Pen(renk, Math.Max(2f, r.Width / 11f)) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round, LineJoin = System.Drawing.Drawing2D.LineJoin.Round })
            using (var firca = new SolidBrush(renk))
            {
                Func<float, float, PointF> n = (x, y) => new PointF(r.X + r.Width * x, r.Y + r.Height * y);
                g.DrawLines(kalem, new[] { n(0.16f, 0.27f), n(0.28f, 0.27f), n(0.38f, 0.64f), n(0.76f, 0.64f), n(0.84f, 0.38f), n(0.31f, 0.38f) });
                float tekerlek = r.Width * 0.07f;
                var a = n(0.42f, 0.76f); var b = n(0.72f, 0.76f);
                g.FillEllipse(firca, a.X - tekerlek, a.Y - tekerlek, tekerlek * 2, tekerlek * 2);
                g.FillEllipse(firca, b.X - tekerlek, b.Y - tekerlek, tekerlek * 2, tekerlek * 2);
            }
        }

        private static void LogoCiz(Graphics g, RectangleF alan)
        {
            using (var sari = new SolidBrush(Color.FromArgb(255, 194, 14)))
                g.FillEllipse(sari, alan);
            SepetCiz(g, new RectangleF(alan.X + alan.Width * 0.12f, alan.Y + alan.Height * 0.08f, alan.Width * 0.76f, alan.Height * 0.76f), Color.FromArgb(17, 24, 39));
        }

        private void lblLogo_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            LogoCiz(e.Graphics, new RectangleF(22, 12, 42, 42));
        }

        // Kisayol kartlarina yari saydam dairelerden desen cizer (yazinin altinda kalir).
        private void btnHizli_Paint(object sender, PaintEventArgs e)
        {
            var d = (Control)sender;
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var acik = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
            {
                g.FillEllipse(acik, d.Width - 70, -40, 120, 120);
                g.FillEllipse(acik, -30, d.Height - 50, 90, 90);
            }
            using (var kalem = new Pen(Color.FromArgb(90, 255, 255, 255), 3))
                g.DrawLine(kalem, d.Width / 2 - 22, d.Height - 26, d.Width / 2 + 22, d.Height - 26);
        }

        private void pnlHero_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var p = (Control)sender;
            int w = p.ClientSize.Width, h = p.ClientSize.Height;
            if (w < 10 || h < 10) return;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var zemin = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, 0, w, h), Color.FromArgb(17, 24, 39), Color.FromArgb(55, 65, 81), 20f))
                g.FillRectangle(zemin, 0, 0, w, h);

            // nokta deseni
            using (var nokta = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                for (int x = 14; x < w; x += 26)
                    for (int y = 14; y < h; y += 26)
                        g.FillEllipse(nokta, x, y, 3, 3);

            // sag taraf: sari serit ve daireler
            using (var serit1 = new SolidBrush(Color.FromArgb(255, 194, 14)))
                g.FillPolygon(serit1, new[] { new Point(w - 300, 0), new Point(w - 210, 0), new Point(w - 330, h), new Point(w - 420, h) });
            using (var serit2 = new SolidBrush(Color.FromArgb(90, 255, 194, 14)))
                g.FillPolygon(serit2, new[] { new Point(w - 190, 0), new Point(w - 150, 0), new Point(w - 270, h), new Point(w - 310, h) });
            using (var daire = new SolidBrush(Color.FromArgb(40, 255, 194, 14)))
            {
                g.FillEllipse(daire, w - 190, -60, 260, 260);
                g.FillEllipse(daire, w - 110, 90, 170, 170);
            }
            using (var kalem = new Pen(Color.FromArgb(70, 255, 255, 255), 2))
                g.DrawEllipse(kalem, w - 160, 30, 120, 120);
            LogoCiz(g, new RectangleF(w - 150, 40, 100, 100));

            // sol taraf: logo ve yazilar
            LogoCiz(g, new RectangleF(40, 42, 118, 118));
            using (var buyuk = new Font("Segoe UI", 30F, FontStyle.Bold))
            using (var orta = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (var kucuk = new Font("Segoe UI", 11F))
            {
                g.DrawString("Hoş geldiniz", buyuk, Brushes.White, 182, 34);
                using (var sari = new SolidBrush(Color.FromArgb(255, 194, 14)))
                    g.DrawString("ŞOK MARKET OTOMASYON SİSTEMİ", orta, sari, 186, 96);
                using (var gri = new SolidBrush(Color.FromArgb(209, 213, 219)))
                    g.DrawString(DateTime.Now.ToString("d MMMM yyyy, dddd", new CultureInfo("tr-TR")), kucuk, gri, 187, 128);
            }
        }

        private void AnaYenile()
        {
            var k = Veritabani.Sorgu(
                "SELECT (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Satislar) AS Ciro, " +
                "(SELECT COUNT(*) FROM dbo.Satislar) AS Satis, " +
                "(SELECT COUNT(*) FROM dbo.vw_KritikStokUrunleri) AS Kritik").Rows[0];
            lblKartDeger_AnaCiro.Text = Convert.ToDecimal(k["Ciro"]).ToString("N0", new CultureInfo("tr-TR")) + " TL";
            lblKartDeger_AnaSatis.Text = Convert.ToInt32(k["Satis"]).ToString();
            lblKartDeger_AnaKritik.Text = Convert.ToInt32(k["Kritik"]).ToString();
            pnlHero.Invalidate();
        }

        // ---------------- Koyu / acik tema ----------------
        private bool koyuTema;

        private static readonly string TemaDosyasi = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SokMarketOtomasyon", "tema.txt");

        private static Color Rgb(int r, int g, int b) { return Color.FromArgb(r, g, b); }

        // Acik temadaki renk -> koyu temadaki karsiligi
        private static readonly Color[][] ArkaPlanCiftleri =
        {
            new[] { Rgb(255, 255, 255), Rgb(30, 41, 59) },
            new[] { Rgb(248, 250, 252), Rgb(15, 23, 42) },
            new[] { Rgb(241, 245, 249), Rgb(51, 65, 85) },
            new[] { Rgb(226, 232, 240), Rgb(71, 85, 105) }
        };
        private static readonly Color[][] YaziCiftleri =
        {
            new[] { Rgb(0, 0, 0),       Rgb(241, 245, 250) },
            new[] { Rgb(17, 24, 39),    Rgb(241, 245, 249) },
            new[] { Rgb(31, 41, 55),    Rgb(241, 245, 248) },
            new[] { Rgb(55, 65, 81),    Rgb(203, 213, 225) },
            new[] { Rgb(75, 85, 99),    Rgb(203, 213, 224) },
            new[] { Rgb(107, 114, 128), Rgb(148, 163, 184) }
        };

        private static Color Cevir(Color renk, Color[][] ciftler, bool kuruya)
        {
            foreach (var cift in ciftler)
            {
                var kaynak = cift[kuruya ? 0 : 1];
                if (renk.ToArgb() == kaynak.ToArgb()) return cift[kuruya ? 1 : 0];
            }
            return renk;
        }

        private void TemaUygula(Control kap, bool koyuya)
        {
            foreach (Control c in kap.Controls)
            {
                c.BackColor = Cevir(c.BackColor, ArkaPlanCiftleri, koyuya);
                c.ForeColor = Cevir(c.ForeColor, YaziCiftleri, koyuya);
                TemaUygula(c, koyuya);
            }
        }

        private void IzgaraTemasi(DataGridView g)
        {
            Color kenar = koyuTema ? Rgb(51, 65, 85) : Rgb(229, 231, 235);
            Color zemin = koyuTema ? Rgb(30, 41, 59) : Color.White;
            Color yazi = koyuTema ? Rgb(226, 232, 240) : Rgb(31, 41, 55);
            Color secZemin = koyuTema ? Rgb(71, 85, 105) : Rgb(254, 243, 199);
            Color secYazi = koyuTema ? Color.White : Rgb(17, 24, 39);
            var bosluk = new Padding(8, 0, 4, 0);

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle(g.ColumnHeadersDefaultCellStyle)
            {
                BackColor = koyuTema ? Rgb(51, 65, 85) : Rgb(241, 245, 249),
                SelectionBackColor = koyuTema ? Rgb(51, 65, 85) : Rgb(241, 245, 249),
                ForeColor = koyuTema ? Rgb(226, 232, 240) : Rgb(55, 65, 81),
                SelectionForeColor = koyuTema ? Rgb(226, 232, 240) : Rgb(55, 65, 81)
            };
            g.DefaultCellStyle = new DataGridViewCellStyle(g.DefaultCellStyle)
            {
                BackColor = zemin, ForeColor = yazi, SelectionBackColor = secZemin, SelectionForeColor = secYazi, Padding = bosluk
            };
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle(g.AlternatingRowsDefaultCellStyle)
            {
                BackColor = koyuTema ? Rgb(36, 49, 68) : Color.White,
                ForeColor = yazi, SelectionBackColor = secZemin, SelectionForeColor = secYazi, Padding = bosluk
            };
            g.GridColor = kenar;
            g.BackgroundColor = zemin;
        }
        private void TemayiUygula(bool koyu, bool degisti)
        {
            if (degisti) TemaUygula(this, koyu);
            BackColor = Cevir(BackColor, ArkaPlanCiftleri, koyu);
            koyuTema = koyu;
            foreach (var g in IzgaralariBul(this)) IzgaraTemasi(g);
            btnTema.Text = koyu ? "Açık tema" : "Koyu tema";
            btnTema.FlatAppearance.MouseOverBackColor = koyu ? Rgb(51, 65, 85) : Rgb(241, 245, 249);
            lblMusteriPuan.BackColor = koyu ? Rgb(68, 54, 24) : Rgb(254, 243, 199);
            lblMusteriPuan.ForeColor = koyu ? Rgb(253, 224, 71) : Rgb(120, 53, 15);
            MenuyuBoya();
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            TemayiUygula(!koyuTema, true);
            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(TemaDosyasi));
                System.IO.File.WriteAllText(TemaDosyasi, koyuTema ? "koyu" : "acik");
            }
            catch (Exception) { /* secim kaydedilemezse onemli degil */ }
            SekmeyiYenile();
        }

        private void KayitliTemayiYukle()
        {
            try
            {
                if (System.IO.File.Exists(TemaDosyasi) && System.IO.File.ReadAllText(TemaDosyasi).Trim() == "koyu")
                    TemayiUygula(true, true);
                else
                    TemayiUygula(false, false);
            }
            catch (Exception) { TemayiUygula(false, false); }
        }

        // ---------------- Yan menu ----------------
        private void btnMenu_Click(object sender, EventArgs e)
        {
            int sira = int.Parse((string)((Button)sender).Tag);
            if (tabSekmeler.SelectedIndex == sira) SekmeyiYenile();
            else tabSekmeler.SelectedIndex = sira;
        }

        // Acik sayfanin dugmesini sari yapar, sayfa basligini gunceller.
        private void MenuyuBoya()
        {
            lblSayfa.Text = tabSekmeler.SelectedTab == null ? "" : tabSekmeler.SelectedTab.Text;
            foreach (Button dugme in pnlMenu.Controls.OfType<Button>())
            {
                bool secili = int.Parse((string)dugme.Tag) == tabSekmeler.SelectedIndex;
                Color seciliZemin = koyuTema ? Rgb(68, 54, 24) : Rgb(254, 243, 199);
                Color zemin = koyuTema ? Rgb(30, 41, 59) : Color.White;
                dugme.BackColor = secili ? seciliZemin : zemin;
                dugme.ForeColor = secili ? (koyuTema ? Rgb(253, 224, 71) : Rgb(120, 53, 15)) : (koyuTema ? Rgb(203, 213, 224) : Rgb(75, 85, 99));
                dugme.Font = new Font("Segoe UI", 10F, secili ? FontStyle.Bold : FontStyle.Regular);
                dugme.FlatAppearance.MouseOverBackColor = secili ? seciliZemin : (koyuTema ? Rgb(51, 65, 85) : Rgb(241, 245, 249));
            }
        }

        // ---------------- Ozet paneli ----------------
        private void OzetYenile()
        {
            var k = Veritabani.Sorgu(
                "SELECT (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Satislar) AS Ciro, " +
                "(SELECT COUNT(*) FROM dbo.Satislar) AS Satis, " +
                "(SELECT COUNT(*) FROM dbo.Urunler WHERE AktifMi = 1) AS Urun, " +
                "(SELECT ISNULL(SUM(StokMiktari * BirimFiyat), 0) FROM dbo.Urunler) AS StokDeger, " +
                "(SELECT COUNT(*) FROM dbo.Musteriler) AS Musteri, " +
                "(SELECT COUNT(*) FROM dbo.vw_KritikStokUrunleri) AS Kritik").Rows[0];
            var tr = new CultureInfo("tr-TR");
            lblKartDeger_Ciro.Text = Convert.ToDecimal(k["Ciro"]).ToString("N0", tr) + " TL";
            lblKartDeger_Satis.Text = Convert.ToInt32(k["Satis"]).ToString();
            lblKartDeger_Urun.Text = Convert.ToInt32(k["Urun"]).ToString();
            lblKartDeger_Stok.Text = Convert.ToDecimal(k["StokDeger"]).ToString("N0", tr) + " TL";
            lblKartDeger_Musteri.Text = Convert.ToInt32(k["Musteri"]).ToString();
            lblKartDeger_Kritik.Text = Convert.ToInt32(k["Kritik"]).ToString();

            var koyu = koyuTema ? Color.FromArgb(226, 232, 240) : Color.FromArgb(31, 41, 55);
            var cizgi = koyuTema ? Color.FromArgb(51, 65, 85) : Color.FromArgb(229, 231, 235);

            // Aylik ciro (sutun grafik)
            var aylik = Veritabani.Sorgu("SELECT Yil, Ay, ToplamCiro FROM dbo.vw_AylikSatisOzeti ORDER BY Yil, Ay");
            var seri1 = new Series("Ciro") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(255, 194, 14), IsValueShownAsLabel = true, LabelFormat = "N0", LabelForeColor = koyu };
            seri1["PointWidth"] = "0.55";
            foreach (DataRow satir in aylik.Rows)
                seri1.Points.AddXY(tr.DateTimeFormat.GetMonthName(Convert.ToInt32(satir["Ay"])) + " " + satir["Yil"], satir["ToplamCiro"]);
            chartAylik.Series.Clear();
            chartAylik.Series.Add(seri1);
            chartAylik.Titles.Clear();
            chartAylik.Titles.Add(new Title("Aylık ciro (TL)", Docking.Top, new Font("Segoe UI", 11F, FontStyle.Bold), koyu));
            chartAreaAylik.AxisX.MajorGrid.Enabled = false;
            chartAreaAylik.AxisY.MajorGrid.LineColor = cizgi;
            chartAreaAylik.AxisY.LabelStyle.Format = "N0";
            chartAreaAylik.AxisX.LineColor = cizgi;
            chartAreaAylik.AxisY.LineColor = cizgi;

            // Kategori bazli ciro (halka grafik)
            var kategori = Veritabani.Sorgu("SELECT KategoriAdi, ToplamCiro FROM dbo.vw_KategoriBazliSatisOzeti ORDER BY ToplamCiro DESC");
            var seri2 = new Series("Kategori") { ChartType = SeriesChartType.Doughnut, IsValueShownAsLabel = true, LabelFormat = "N0" };
            seri2["DoughnutRadius"] = "55";
            seri2["PieLabelStyle"] = "Disabled";
            seri2.Label = "";
            seri2.LegendText = "#VALX";
            var renkler = new[]
            {
                Color.FromArgb(255, 194, 14), Color.FromArgb(100, 116, 139), Color.FromArgb(37, 99, 235), Color.FromArgb(22, 163, 74),
                Color.FromArgb(220, 38, 38), Color.FromArgb(147, 51, 234), Color.FromArgb(14, 165, 233), Color.FromArgb(249, 115, 22),
                Color.FromArgb(236, 72, 153), Color.FromArgb(107, 114, 128), Color.FromArgb(132, 204, 22), Color.FromArgb(20, 184, 166)
            };
            int sira = 0;
            foreach (DataRow satir in kategori.Rows)
            {
                int nokta = seri2.Points.AddXY(satir["KategoriAdi"], satir["ToplamCiro"]);
                seri2.Points[nokta].Color = renkler[sira++ % renkler.Length];
                seri2.Points[nokta].ToolTip = satir["KategoriAdi"] + ": " + Convert.ToDecimal(satir["ToplamCiro"]).ToString("N0", tr) + " TL";
            }
            chartKategori.Series.Clear();
            chartKategori.Series.Add(seri2);
            chartKategori.Titles.Clear();
            chartKategori.Titles.Add(new Title("Kategoriye göre ciro", Docking.Top, new Font("Segoe UI", 11F, FontStyle.Bold), koyu));
            legendKategori.Docking = Docking.Right;
            legendKategori.Font = new Font("Segoe UI", 9F);
            legendKategori.ForeColor = koyu;
            legendKategori.BackColor = Color.Transparent;
            chartAreaAylik.BackColor = Color.Transparent;
            chartAreaKategori.BackColor = Color.Transparent;
            chartAreaAylik.AxisX.LabelStyle.ForeColor = koyu;
            chartAreaAylik.AxisY.LabelStyle.ForeColor = koyu;

            dgvKritik.DataSource = Veritabani.Sorgu(
                "SELECT UrunAdi AS [Ürün], StokMiktari AS [Stok], TedarikciAdi AS [Tedarikçi] " +
                "FROM dbo.vw_KritikStokUrunleri ORDER BY StokMiktari");
            dgvSonSatis.DataSource = Veritabani.Sorgu(
                "SELECT TOP 8 SatisID AS [No], SatisTarihi AS [Tarih], MusteriAdi AS [Müşteri], ToplamTutar AS [Tutar] " +
                "FROM dbo.vw_Satislar_Detay ORDER BY SatisID DESC");
            dgvKritik.Columns[0].FillWeight = 170;
            dgvKritik.Columns[1].FillWeight = 50;
            dgvSonSatis.Columns[0].FillWeight = 45;
            dgvSonSatis.Columns[1].FillWeight = 150;
            foreach (DataGridViewColumn sutun in dgvSonSatis.Columns)
            {
                if (sutun.ValueType == typeof(decimal)) sutun.DefaultCellStyle.Format = "N2";
                if (sutun.ValueType == typeof(DateTime)) sutun.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
        }

        // Acik sekmenin verilerini yeniden okur.
        private void SekmeyiYenile()
        {
            Veritabani.Dene(() =>
            {
                if (tabSekmeler.SelectedTab == tabAna) AnaYenile();
                else if (tabSekmeler.SelectedTab == tabOzet) OzetYenile();
                else if (tabSekmeler.SelectedTab == tabSatis) SatisYenile();
                else if (tabSekmeler.SelectedTab == tabMal) MalYenile();
                else if (tabSekmeler.SelectedTab == tabRapor) RaporuGoster();
                else Yenile(tablolar[tabSekmeler.SelectedTab]);
            });
            DurumuYaz();
        }

        // Alt cubukta kritik stoktaki urun sayisini gosterir.
        private void DurumuYaz()
        {
            try
            {
                var kritik = Convert.ToInt32(Veritabani.Sorgu("SELECT COUNT(*) FROM dbo.vw_KritikStokUrunleri").Rows[0][0]);
                lblDurum.Text = kritik == 0
                    ? "  Tüm ürünlerin stoğu yeterli."
                    : "  ⚠ Kritik stokta " + kritik + " ürün var (Raporlar → Kritik stok ürünleri).";
                lblDurum.ForeColor = kritik == 0 ? (koyuTema ? Color.FromArgb(134, 239, 172) : Color.FromArgb(22, 101, 52)) : (koyuTema ? Color.FromArgb(252, 165, 165) : Color.FromArgb(185, 28, 28));
            }
            catch (SqlException)
            {
                lblDurum.Text = "";
            }
        }

        // ---------------- Tablo sekmeleri ----------------
        private Tablo Acik
        {
            get { return tablolar[tabSekmeler.SelectedTab]; }
        }

        private void Yenile(Tablo tablo)
        {
            foreach (var alan in tablo.Alanlar)
                alan.ListeyiDoldur();
            tablo.Izgara.DataSource = Veritabani.Getir("sp_" + tablo.Ad + "_Listele");
            Filtrele(tablo);
            Temizle(tablo);
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Filtrele(Acik);
        }

        // Arama kutusuna yazilan metni tum sutunlarda arar.
        private static void Filtrele(Tablo tablo)
        {
            var veri = tablo.Izgara.DataSource as DataTable;
            if (veri == null) return;

            string aranan = tablo.Ara.Text.Trim().Replace("'", "''")
                .Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            if (aranan == "")
            {
                veri.DefaultView.RowFilter = "";
                return;
            }

            var kosullar = veri.Columns.Cast<DataColumn>()
                .Select(k => "Convert([" + k.ColumnName + "], 'System.String') LIKE '%" + aranan + "%'");
            veri.DefaultView.RowFilter = string.Join(" OR ", kosullar);
        }

        private void Temizle(Tablo tablo)
        {
            tablo.SeciliId = null;
            tablo.Izgara.ClearSelection();
            foreach (var alan in tablo.Alanlar)
                alan.Temizle();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sec(e.RowIndex);
        }

        private void Sec(int satirNo)
        {
            var satir = ((DataRowView)Acik.Izgara.Rows[satirNo].DataBoundItem).Row;
            Acik.SeciliId = Convert.ToInt32(satir[Acik.IdKolonu]);
            foreach (var alan in Acik.Alanlar)
                alan.Yaz(satir[alan.Ad]);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            Kaydet("sp_" + Acik.Ad + "_Ekle", null);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (Acik.SeciliId == null) { Bildir("Önce listeden bir kayıt seçin."); return; }
            Kaydet("sp_" + Acik.Ad + "_Guncelle", Acik.SeciliId);
        }

        private void Kaydet(string prosedur, int? id)
        {
            var eksik = Acik.Alanlar.FirstOrDefault(a => a.Zorunlu && a.Oku() == DBNull.Value);
            if (eksik != null) { Bildir(eksik.Etiket + " boş bırakılamaz."); return; }

            var parametreler = Acik.Alanlar.Select(a => new SqlParameter("@" + a.Ad, a.Oku())).ToList();
            if (id != null) parametreler.Add(new SqlParameter("@" + Acik.IdKolonu, id.Value));

            if (Veritabani.Dene(() => Veritabani.Getir(prosedur, parametreler.ToArray())))
                SekmeyiYenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (Acik.SeciliId == null) { Bildir("Önce listeden bir kayıt seçin."); return; }
            if (!Onayla("Seçili kayıt silinsin mi?")) return;

            var id = new SqlParameter("@" + Acik.IdKolonu, Acik.SeciliId.Value);
            if (Veritabani.Dene(() => Veritabani.Getir("sp_" + Acik.Ad + "_Sil", id)))
                SekmeyiYenile();
        }

        // Secili satisi iade eder (iade.sql): stok geri eklenir, satis kaydi silinir, iade kaydi tutulur.
        private void btnSatisIade_Click(object sender, EventArgs e)
        {
            if (Acik.SeciliId == null) { Bildir("Önce listeden iade edilecek satışı seçin."); return; }
            int satisNo = Acik.SeciliId.Value;
            if (!Onayla("Satış no " + satisNo + " iade edilsin mi?\n\nÜrünler stoğa geri eklenir, satış kaydı silinir ve iade kaydı tutulur.")) return;

            DataTable sonuc = null;
            bool oldu = Veritabani.Dene(() => sonuc = Veritabani.Getir("usp_SatisIade",
                new SqlParameter("@SatisID", satisNo),
                new SqlParameter("@Aciklama", "Arayüzden iade")));
            if (!oldu) return;

            Bildir("Satış iade edildi. Satış no: " + satisNo + ", iade tutarı: " +
                   Convert.ToDecimal(sonuc.Rows[0]["ToplamTutar"]).ToString("N2") + " TL.\nÜrünler stoğa geri eklendi.");
            SekmeyiYenile();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle(Acik);
        }

        // ---------------- Satis Yap sekmesi (usp_SatisYap) ----------------
        private void SatisYenile()
        {
            musteri.ListeyiDoldur();

            var urunler = Veritabani.Getir("sp_Urunler_Listele");
            urunler.DefaultView.RowFilter = "AktifMi = true";
            cmbSatis_Urun.ValueMember = "UrunID";
            cmbSatis_Urun.DisplayMember = "UrunAdi";
            cmbSatis_Urun.DataSource = urunler.DefaultView;
            MusteriPuaniYaz();
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            var secili = cmbSatis_Urun.SelectedItem as DataRowView;
            if (secili == null) { Bildir("Önce bir ürün seçin."); return; }

            int id = (int)secili["UrunID"];
            var satir = sepet.Rows.Cast<DataRow>().FirstOrDefault(r => (int)r["UrunID"] == id);
            if (satir == null)
                sepet.Rows.Add(id, secili["UrunAdi"], (int)numSatis_Adet.Value, secili["BirimFiyat"]);
            else
                satir["Adet"] = (int)satir["Adet"] + (int)numSatis_Adet.Value;

            numSatis_Adet.Value = 1;
            ToplamiYaz();
        }

        // Barkod okuyucu / klavye: barkodu yazip Enter'a basinca urun sepete eklenir.
        private void txtSatis_Barkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string barkod = txtSatis_Barkod.Text.Trim();
            if (barkod == "") return;
            var urunler = (DataView)cmbSatis_Urun.DataSource;
            for (int i = 0; i < urunler.Count; i++)
            {
                if (Convert.ToString(urunler[i]["Barkod"]) == barkod)
                {
                    cmbSatis_Urun.SelectedIndex = i;
                    btnSepeteEkle.PerformClick();
                    txtSatis_Barkod.Clear();
                    return;
                }
            }
            Bildir("Bu barkoda ait satışta olan bir ürün bulunamadı: " + barkod);
            txtSatis_Barkod.SelectAll();
        }

        // Klavye kisayollari: F5 yenile, Ctrl+F arama kutusuna git, Ctrl+B barkod kutusuna git.
        protected override bool ProcessCmdKey(ref Message msg, Keys tus)
        {
            if (tus == Keys.F5) { SekmeyiYenile(); return true; }
            if (tus == (Keys.Control | Keys.F) && tablolar.ContainsKey(tabSekmeler.SelectedTab))
            {
                Acik.Ara.Focus(); Acik.Ara.SelectAll(); return true;
            }
            if (tus == (Keys.Control | Keys.B) && tabSekmeler.SelectedTab == tabSatis)
            {
                txtSatis_Barkod.Focus(); return true;
            }
            return base.ProcessCmdKey(ref msg, tus);
        }

        private void btnSepettenCikar_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null) return;
            ((DataRowView)dgvSepet.CurrentRow.DataBoundItem).Row.Delete();
            sepet.AcceptChanges();
            ToplamiYaz();
        }

        // ---------------- Musteri puan karti (sadakat.sql) ----------------
        // Secili musterinin puanini okur; sadakat.sql kurulu degilse null doner.
        private string MusteriPuanMetni()
        {
            if (musteri.Oku() == DBNull.Value) return null;
            try
            {
                var tablo = Veritabani.Getir("usp_MusteriPuanGetir", new SqlParameter("@MusteriID", musteri.Oku()));
                if (tablo.Rows.Count == 0) return null;
                var r = tablo.Rows[0];
                string metin = "Puan: " + r["Puan"] + "  (" + r["Seviye"] + ")";
                int kalan = Convert.ToInt32(r["SonrakiSeviyeIcinKalan"]);
                return metin + (kalan > 0 ? " - sonraki seviyeye " + kalan + " puan" : " - en üst seviye");
            }
            catch (SqlException)
            {
                return null;
            }
        }

        private void MusteriPuaniYaz()
        {
            string metin = musteri.Oku() == DBNull.Value ? null : MusteriPuanMetni();
            lblMusteriPuan.Text = metin == null
                ? "Müşteri puanı: (sadakat.sql kurulu değil ya da müşteri seçilmedi)"
                : "Müşteri kartı\n" + metin;
        }

        private void cmbSatis_Musteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            MusteriPuaniYaz();
        }

        private void ToplamiYaz()
        {
            object tutar = sepet.Compute("SUM(Tutar)", "");
            lblToplam.Text = "Toplam: " + (tutar == DBNull.Value ? 0m : Convert.ToDecimal(tutar)).ToString("N2") + " TL";
        }

        private void btnSatisiTamamla_Click(object sender, EventArgs e)
        {
            if (musteri.Oku() == DBNull.Value) { Bildir("Müşteri seçin."); return; }
            if (kasiyer.Oku() == DBNull.Value) { Bildir("Kasiyer adını yazın."); return; }

            var satirlar = sepet.DefaultView.ToTable(false, "UrunID", "Adet");
            DataTable sonuc = null;
            bool oldu = Veritabani.Dene(() => sonuc = Veritabani.Getir("usp_SatisYap",
                new SqlParameter("@MusteriID", musteri.Oku()),
                new SqlParameter("@OdemeTipi", odeme.Oku()),
                new SqlParameter("@KasiyerAdi", kasiyer.Oku()),
                new SqlParameter("@Satirlar", SqlDbType.Structured) { TypeName = "dbo.SatisSatirListesi", Value = satirlar }));
            if (!oldu) return;

            var fis = new System.Text.StringBuilder();
            fis.AppendLine("ŞOK MARKET - SATIŞ FİŞİ");
            fis.AppendLine("Satış no: " + sonuc.Rows[0]["SatisID"] + "    " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            fis.AppendLine("Müşteri: " + cmbSatis_Musteri.Text + "    Kasiyer: " + txtSatis_Kasiyer.Text);
            fis.AppendLine(new string('-', 40));
            foreach (DataRow satir in sepet.Rows)
                fis.AppendLine(satir["Adet"] + " x " + satir["Urun"] + "  =  " + Convert.ToDecimal(satir["Tutar"]).ToString("N2"));
            fis.AppendLine(new string('-', 40));
            fis.AppendLine("TOPLAM: " + Convert.ToDecimal(sonuc.Rows[0]["ToplamTutar"]).ToString("N2") + " TL   (" + cmbSatis_Odeme.Text + ")");
            string puanMetni = MusteriPuanMetni();
            if (puanMetni != null) fis.AppendLine(puanMetni);
            Bildir(fis.ToString());

            sepet.Clear();
            ToplamiYaz();
            SekmeyiYenile();
        }

        // ---------------- Mal Kabul sekmesi (usp_MalAlimiYap) ----------------
        private void MalYenile()
        {
            malYukleniyor = true;
            malUrunleri = Veritabani.Getir("sp_Urunler_Listele");
            cmbMal_Tedarikci.ValueMember = "TedarikciID";
            cmbMal_Tedarikci.DisplayMember = "FirmaAdi";
            cmbMal_Tedarikci.DataSource = Veritabani.Getir("sp_Tedarikciler_Listele");
            malYukleniyor = false;

            MalUrunleriFiltrele();
            dgvMalGecmis.DataSource = Veritabani.Sorgu("SELECT * FROM dbo.vw_MalAlimlari ORDER BY AlimID DESC");
        }

        private void cmbMal_Tedarikci_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (malYukleniyor) return;
            malSepet.Clear();          // sepet tek tedarikciye aittir
            MalToplamiYaz();
            MalUrunleriFiltrele();
        }

        // Yalnizca secili tedarikcinin urunleri gosterilir.
        private void MalUrunleriFiltrele()
        {
            if (malUrunleri == null || cmbMal_Tedarikci.SelectedValue == null) return;
            var gorunum = new DataView(malUrunleri) { RowFilter = "TedarikciID = " + Convert.ToInt32(cmbMal_Tedarikci.SelectedValue) };
            cmbMal_Urun.ValueMember = "UrunID";
            cmbMal_Urun.DisplayMember = "UrunAdi";
            cmbMal_Urun.DataSource = gorunum;
        }

        // Urun secilince maliyet icin satis fiyatinin %70'i onerilir.
        private void cmbMal_Urun_SelectedIndexChanged(object sender, EventArgs e)
        {
            var secili = cmbMal_Urun.SelectedItem as DataRowView;
            if (secili != null)
                numMal_Maliyet.Value = Math.Round(Convert.ToDecimal(secili["BirimFiyat"]) * 0.7m, 2);
        }

        private void btnMalEkle_Click(object sender, EventArgs e)
        {
            var secili = cmbMal_Urun.SelectedItem as DataRowView;
            if (secili == null) { Bildir("Önce bir ürün seçin."); return; }

            int id = (int)secili["UrunID"];
            var satir = malSepet.Rows.Cast<DataRow>().FirstOrDefault(r => (int)r["UrunID"] == id);
            if (satir == null)
                malSepet.Rows.Add(id, secili["UrunAdi"], (int)numMal_Adet.Value, numMal_Maliyet.Value);
            else
            {
                satir["Adet"] = (int)satir["Adet"] + (int)numMal_Adet.Value;
                satir["BirimMaliyet"] = numMal_Maliyet.Value;
            }
            numMal_Adet.Value = 1;
            MalToplamiYaz();
        }

        private void btnMalCikar_Click(object sender, EventArgs e)
        {
            if (dgvMalSepet.CurrentRow == null) return;
            ((DataRowView)dgvMalSepet.CurrentRow.DataBoundItem).Row.Delete();
            malSepet.AcceptChanges();
            MalToplamiYaz();
        }

        private void MalToplamiYaz()
        {
            object tutar = malSepet.Compute("SUM(Tutar)", "");
            lblMalToplam.Text = "Alım toplamı: " + (tutar == DBNull.Value ? 0m : Convert.ToDecimal(tutar)).ToString("N2") +
                                " TL    |    Geçmiş alımlar aşağıda";
        }

        private void btnMalKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMal_Tedarikci.SelectedValue == null) { Bildir("Tedarikçi seçin."); return; }

            var satirlar = malSepet.DefaultView.ToTable(false, "UrunID", "Adet", "BirimMaliyet");
            object aciklama = txtMal_Aciklama.Text.Trim() == "" ? (object)DBNull.Value : txtMal_Aciklama.Text.Trim();
            DataTable sonuc = null;
            bool oldu = Veritabani.Dene(() => sonuc = Veritabani.Getir("usp_MalAlimiYap",
                new SqlParameter("@TedarikciID", cmbMal_Tedarikci.SelectedValue),
                new SqlParameter("@Aciklama", aciklama),
                new SqlParameter("@Satirlar", SqlDbType.Structured) { TypeName = "dbo.MalAlimSatirListesi", Value = satirlar }));
            if (!oldu) return;

            Bildir("Mal alımı kaydedildi, stoklar güncellendi. Alım no: " + sonuc.Rows[0]["AlimID"] +
                   ", toplam: " + Convert.ToDecimal(sonuc.Rows[0]["ToplamMaliyet"]).ToString("N2") + " TL");
            malSepet.Clear();
            txtMal_Aciklama.Clear();
            MalToplamiYaz();
            SekmeyiYenile();
        }

        // Alt listede secili alimi iptal eder, stoklar geri duser.
        private void btnMalIptal_Click(object sender, EventArgs e)
        {
            if (dgvMalGecmis.CurrentRow == null) { Bildir("Alt listeden iptal edilecek alımı seçin."); return; }
            var alim = ((DataRowView)dgvMalGecmis.CurrentRow.DataBoundItem).Row;
            if (!Onayla("Alım no " + alim["AlimID"] + " iptal edilsin mi? Stoklar geri düşer.")) return;

            if (Veritabani.Dene(() => Veritabani.Getir("usp_MalAlimiIptal", new SqlParameter("@AlimID", alim["AlimID"]))))
                SekmeyiYenile();
        }

        // ---------------- Raporlar sekmesi ----------------
        private void cmbRapor_Tur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabSekmeler.SelectedTab == tabRapor)
                Veritabani.Dene(RaporuGoster);
        }

        private void RaporuGoster()
        {
            if (cmbRapor_Tur.SelectedIndex < 0) cmbRapor_Tur.SelectedIndex = 0;
            // Rapor adi sabit listeden gelir (kullanici yazmaz).
            dgvRapor.DataSource = Veritabani.Sorgu("SELECT * FROM dbo." + raporlar[cmbRapor_Tur.Text]);

            // Para ve ortalama sutunlari 2 basamakla gosterilir
            foreach (DataGridViewColumn sutun in dgvRapor.Columns)
                if (sutun.ValueType == typeof(decimal))
                    sutun.DefaultCellStyle.Format = "N2";
        }

        private void btnRaporCsv_Click(object sender, EventArgs e)
        {
            CsvKaydet(dgvRapor.DataSource as DataTable, cmbRapor_Tur.Text, "Rapor");
        }

        // Tablo sekmelerinde: aramayla suzulmus listeyi CSV olarak kaydeder.
        private void btnCsv_Click(object sender, EventArgs e)
        {
            var veri = Acik.Izgara.DataSource as DataTable;
            CsvKaydet(veri == null ? null : veri.DefaultView.ToTable(), tabSekmeler.SelectedTab.Text, "Liste");
        }

        private void CsvKaydet(DataTable veri, string ad, string tur)
        {
            if (veri == null || veri.Rows.Count == 0) { Bildir("Kaydedilecek kayıt yok."); return; }

            using (var pencere = new SaveFileDialog { Filter = "CSV dosyası|*.csv", FileName = ad + ".csv" })
            {
                if (pencere.ShowDialog() != DialogResult.OK) return;

                var metin = new System.Text.StringBuilder();
                metin.AppendLine(string.Join(";", veri.Columns.Cast<DataColumn>().Select(k => Tirnakla(k.ColumnName))));
                foreach (DataRow satir in veri.Rows)
                    metin.AppendLine(string.Join(";", satir.ItemArray.Select(d => Tirnakla(Convert.ToString(d)))));

                // BOM'lu UTF-8: Excel Turkce karakterleri dogru acar
                System.IO.File.WriteAllText(pencere.FileName, metin.ToString(), new System.Text.UTF8Encoding(true));
                Bildir(tur + " kaydedildi:\n" + pencere.FileName);
            }
        }

        private static string Tirnakla(string deger)
        {
            return "\"" + (deger ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
    // ---------------- Veritabani islemleri (hepsi stored procedure ile) ----------------
    internal static class Veritabani
    {
        public static DataTable Getir(string prosedur, params SqlParameter[] parametreler)
        {
            using (var baglanti = new SqlConnection(Form1.BaglantiCumlesi))
            using (var komut = new SqlCommand(prosedur, baglanti) { CommandType = CommandType.StoredProcedure })
            using (var adaptor = new SqlDataAdapter(komut))
            {
                komut.Parameters.AddRange(parametreler);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // Sadece okuma amacli SELECT (rapor ve ozet bilgileri icin)
        public static DataTable Sorgu(string sql)
        {
            using (var baglanti = new SqlConnection(Form1.BaglantiCumlesi))
            using (var adaptor = new SqlDataAdapter(sql, baglanti))
            {
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // Hata olursa kullaniciya gosterir ve false dondurur.
        public static bool Dene(Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (SqlException hata)
            {
                if (hata.Number == 547 && hata.Message.Contains("REFERENCE"))
                    Form1.Bildir("Bu kayıt başka tablolarda kullanıldığı için silinemez veya değiştirilemez.");
                else if (hata.Number == 547 && hata.Message.Contains("FK_Satislar_Kasiyerler"))
                    Form1.Bildir("Bu kasiyer kayıtlı değil. Önce veritabanına ekleyin:\nEXEC dbo.usp_Kasiyer_Ekle N'Ad Soyad';");
                else if (hata.Number == 547 && hata.Message.Contains("FK_Satislar_OdemeTipleri"))
                    Form1.Bildir("Bu ödeme tipi kayıtlı değil.");
                else if (hata.Number == 2627 || hata.Number == 2601)
                    Form1.Bildir("Bu kayıt zaten var (aynı ad veya barkod).");
                else if (hata.Number == 2812 || hata.Number == 208)
                    Form1.Bildir("Bu özellik için gerekli SQL dosyası henüz çalıştırılmamış.\nREADME'deki kurulum sırasına bakın (sadakat.sql, iade.sql ...).");
                else if (hata.Number == 4060)
                    Form1.Bildir("SokMarketDB veritabanı bulunamadı.\nÖnce SQL Server'da database.sql dosyasını çalıştırın.");
                else if (hata.Number == 18456)
                    Form1.Bildir("SQL Server'a Windows hesabınızla giriş yapılamadı.\nApp.config içindeki bağlantı ayarını kontrol edin.");
                else if (hata.Number == -1 || hata.Number == 2 || hata.Number == 53 || hata.Number == 26 || hata.Number == 40)
                    Form1.Bildir("SQL Server'a bağlanılamadı.\nSunucu adı doğru mu? Uygulamanın yanındaki SokMarketOtomasyon.exe.config dosyasında (projede App.config) 'Data Source' kısmını kendi sunucu adınızla değiştirin (örnek: .\\SQLEXPRESS) ve uygulamayı yeniden başlatın.");
                else
                    Form1.Bildir(hata.Errors[0].Message);
                return false;
            }
        }
    }

    // ---------------- Tablo ve alan tanimlari ----------------
    internal class Tablo
    {
        public readonly string Ad, IdKolonu;
        public readonly DataGridView Izgara;
        public readonly TextBox Ara;
        public readonly Alan[] Alanlar;
        public int? SeciliId;

        public Tablo(string ad, string idKolonu, DataGridView izgara, TextBox ara, params Alan[] alanlar)
        {
            Ad = ad;
            IdKolonu = idKolonu;
            Izgara = izgara;
            Ara = ara;
            Alanlar = alanlar;
        }
    }

    // Formdaki bir kutuyu bir prosedur parametresine baglar.
    internal class Alan
    {
        public readonly string Ad, Etiket;
        public readonly Control Kutu;
        public readonly bool Zorunlu;
        private string prosedur, idKolonu, yaziKolonu;

        public Alan(string ad, string etiket, Control kutu, bool zorunlu)
        {
            Ad = ad;
            Etiket = etiket;
            Kutu = kutu;
            Zorunlu = zorunlu;
        }

        // Secenekleri baska tablodan gelen alan (foreign key)
        public Alan Kaynak(string prosedur, string idKolonu, string yaziKolonu)
        {
            this.prosedur = prosedur;
            this.idKolonu = idKolonu;
            this.yaziKolonu = yaziKolonu;
            return this;
        }

        public void ListeyiDoldur()
        {
            if (prosedur == null) return;
            var liste = (ComboBox)Kutu;
            liste.ValueMember = idKolonu;
            liste.DisplayMember = yaziKolonu;
            liste.DataSource = Veritabani.Getir(prosedur);
        }

        public object Oku()
        {
            var sayi = Kutu as NumericUpDown;
            if (sayi != null) return sayi.DecimalPlaces == 0 ? (object)(int)sayi.Value : sayi.Value;
            if (Kutu is CheckBox) return ((CheckBox)Kutu).Checked;
            if (Kutu is DateTimePicker) return ((DateTimePicker)Kutu).Value;
            if (prosedur != null) return ((ComboBox)Kutu).SelectedValue ?? DBNull.Value;
            return Kutu.Text.Trim() == "" ? (object)DBNull.Value : Kutu.Text.Trim();
        }

        public void Yaz(object deger)
        {
            if (Kutu is NumericUpDown) ((NumericUpDown)Kutu).Value = Convert.ToDecimal(deger);
            else if (Kutu is CheckBox) ((CheckBox)Kutu).Checked = Convert.ToBoolean(deger);
            else if (Kutu is DateTimePicker) ((DateTimePicker)Kutu).Value = Convert.ToDateTime(deger);
            else if (prosedur != null) ((ComboBox)Kutu).SelectedValue = deger;
            else if (Kutu is ComboBox) ((ComboBox)Kutu).SelectedItem = Convert.ToString(deger);
            else Kutu.Text = Convert.ToString(deger);
        }

        public void Temizle()
        {
            if (Kutu is NumericUpDown) ((NumericUpDown)Kutu).Value = 0;
            else if (Kutu is CheckBox) ((CheckBox)Kutu).Checked = true;
            else if (Kutu is DateTimePicker) ((DateTimePicker)Kutu).Value = DateTime.Now;
            else if (prosedur != null) ((ComboBox)Kutu).SelectedIndex = -1;
            else if (Kutu is ComboBox) ((ComboBox)Kutu).SelectedIndex = 0;
            else Kutu.Text = "";
        }
    }
}
