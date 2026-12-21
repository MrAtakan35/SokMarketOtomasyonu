using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SokMarketOtomasyon
{
    // Gorunum Form1.Designer.cs dosyasinda, islemler bu dosyada.
    public partial class Form1 : Form
    {
        // SQL Server adiniz farkliysa sadece "Data Source" kismini degistirin.
        internal static string BaglantiCumlesi =
            "Data Source=.;Initial Catalog=SokMarketDB;Integrated Security=True";

        internal static Action<string> Bildir = mesaj => MessageBox.Show(mesaj, "Şok Market");
        internal static Func<string, bool> Onayla = soru =>
            MessageBox.Show(soru, "Şok Market", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private readonly Dictionary<TabPage, Tablo> tablolar = new Dictionary<TabPage, Tablo>();
        private readonly DataTable sepet = new DataTable();
        private Alan musteri, odeme, kasiyer;

        public Form1()
        {
            InitializeComponent();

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
            ToplamiYaz();

            // Her sekmedeki kutularin hangi prosedur parametresine ait oldugu
            tablolar.Add(tabUrunler, new Tablo("Urunler", "UrunID", dgvUrunler,
                    new Alan("UrunAdi", "Ürün adı", txtUrunler_UrunAdi, true),
                    new Alan("Barkod", "Barkod", txtUrunler_Barkod, true),
                    new Alan("KategoriID", "Kategori", cmbUrunler_KategoriID, true).Kaynak("sp_Kategoriler_Listele", "KategoriID", "KategoriAdi"),
                    new Alan("MarkaID", "Marka", cmbUrunler_MarkaID, true).Kaynak("sp_Markalar_Listele", "MarkaID", "MarkaAdi"),
                    new Alan("TedarikciID", "Tedarikçi", cmbUrunler_TedarikciID, true).Kaynak("sp_Tedarikciler_Listele", "TedarikciID", "FirmaAdi"),
                    new Alan("BirimFiyat", "Birim fiyat", numUrunler_BirimFiyat, false),
                    new Alan("StokMiktari", "Stok", numUrunler_StokMiktari, false),
                    new Alan("AktifMi", "Satışta", chkUrunler_AktifMi, false)));
            tablolar.Add(tabKategoriler, new Tablo("Kategoriler", "KategoriID", dgvKategoriler,
                    new Alan("KategoriAdi", "Kategori adı", txtKategoriler_KategoriAdi, true),
                    new Alan("Aciklama", "Açıklama", txtKategoriler_Aciklama, false)));
            tablolar.Add(tabMarkalar, new Tablo("Markalar", "MarkaID", dgvMarkalar,
                    new Alan("MarkaAdi", "Marka adı", txtMarkalar_MarkaAdi, true),
                    new Alan("Ulke", "Ülke", txtMarkalar_Ulke, true)));
            tablolar.Add(tabTedarikciler, new Tablo("Tedarikciler", "TedarikciID", dgvTedarikciler,
                    new Alan("FirmaAdi", "Firma adı", txtTedarikciler_FirmaAdi, true),
                    new Alan("YetkiliKisi", "Yetkili kişi", txtTedarikciler_YetkiliKisi, false),
                    new Alan("Telefon", "Telefon", txtTedarikciler_Telefon, false),
                    new Alan("Email", "E-posta", txtTedarikciler_Email, false),
                    new Alan("Sehir", "Şehir", txtTedarikciler_Sehir, false)));
            tablolar.Add(tabMusteriler, new Tablo("Musteriler", "MusteriID", dgvMusteriler,
                    new Alan("AdSoyad", "Ad soyad", txtMusteriler_AdSoyad, true),
                    new Alan("Telefon", "Telefon", txtMusteriler_Telefon, false),
                    new Alan("Email", "E-posta", txtMusteriler_Email, false),
                    new Alan("KayitTarihi", "Kayıt tarihi", dtpMusteriler_KayitTarihi, false)));
            tablolar.Add(tabSatislar, new Tablo("Satislar", "SatisID", dgvSatislar,
                    new Alan("MusteriID", "Müşteri", cmbSatislar_MusteriID, true).Kaynak("sp_Musteriler_Listele", "MusteriID", "AdSoyad"),
                    new Alan("SatisTarihi", "Satış tarihi", dtpSatislar_SatisTarihi, false),
                    new Alan("OdemeTipi", "Ödeme tipi", cmbSatislar_OdemeTipi, false),
                    new Alan("KasiyerAdi", "Kasiyer", txtSatislar_KasiyerAdi, true)));
            tablolar.Add(tabSatisDetaylari, new Tablo("SatisDetaylari", "DetayID", dgvSatisDetaylari,
                    new Alan("SatisID", "Satış no", cmbSatisDetaylari_SatisID, true).Kaynak("sp_Satislar_Listele", "SatisID", "SatisID"),
                    new Alan("UrunID", "Ürün", cmbSatisDetaylari_UrunID, true).Kaynak("sp_Urunler_Listele", "UrunID", "UrunAdi"),
                    new Alan("Adet", "Adet", numSatisDetaylari_Adet, false),
                    new Alan("BirimFiyat", "Birim fiyat", numSatisDetaylari_BirimFiyat, false)));
            tablolar.Add(tabStokHareketLog, new Tablo("StokHareketLog", "LogID", dgvStokHareketLog,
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
            SekmeyiYenile();
        }

        // Acik sekmenin verilerini yeniden okur.
        private void SekmeyiYenile()
        {
            Veritabani.Dene(() =>
            {
                if (tabSekmeler.SelectedTab == tabSatis) SatisYenile();
                else Yenile(tablolar[tabSekmeler.SelectedTab]);
            });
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
            Temizle(tablo);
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

        private void btnSepettenCikar_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null) return;
            ((DataRowView)dgvSepet.CurrentRow.DataBoundItem).Row.Delete();
            sepet.AcceptChanges();
            ToplamiYaz();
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

            Bildir("Satış kaydedildi. Satış no: " + sonuc.Rows[0]["SatisID"] +
                   ", toplam: " + Convert.ToDecimal(sonuc.Rows[0]["ToplamTutar"]).ToString("N2") + " TL");
            sepet.Clear();
            ToplamiYaz();
            SekmeyiYenile();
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
                else if (hata.Number == 2627 || hata.Number == 2601)
                    Form1.Bildir("Bu kayıt zaten var (aynı ad veya barkod).");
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
        public readonly Alan[] Alanlar;
        public int? SeciliId;

        public Tablo(string ad, string idKolonu, DataGridView izgara, params Alan[] alanlar)
        {
            Ad = ad;
            IdKolonu = idKolonu;
            Izgara = izgara;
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
