namespace SokMarketOtomasyon
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabSatis = new System.Windows.Forms.TabPage();
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.pnlSatis = new System.Windows.Forms.Panel();
            this.lbl_Musteri_Satis = new System.Windows.Forms.Label();
            this.cmbSatis_Musteri = new System.Windows.Forms.ComboBox();
            this.lbl_Odeme_Satis = new System.Windows.Forms.Label();
            this.cmbSatis_Odeme = new System.Windows.Forms.ComboBox();
            this.lbl_Kasiyer_Satis = new System.Windows.Forms.Label();
            this.txtSatis_Kasiyer = new System.Windows.Forms.TextBox();
            this.lbl_Urun_Satis = new System.Windows.Forms.Label();
            this.cmbSatis_Urun = new System.Windows.Forms.ComboBox();
            this.lbl_Adet_Satis = new System.Windows.Forms.Label();
            this.numSatis_Adet = new System.Windows.Forms.NumericUpDown();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.btnSepettenCikar = new System.Windows.Forms.Button();
            this.btnSatisiTamamla = new System.Windows.Forms.Button();
            this.lblToplam = new System.Windows.Forms.Label();
            this.tabMal = new System.Windows.Forms.TabPage();
            this.dgvMalGecmis = new System.Windows.Forms.DataGridView();
            this.lblMalToplam = new System.Windows.Forms.Label();
            this.dgvMalSepet = new System.Windows.Forms.DataGridView();
            this.pnlMal = new System.Windows.Forms.Panel();
            this.lbl_Tedarikci_Mal = new System.Windows.Forms.Label();
            this.cmbMal_Tedarikci = new System.Windows.Forms.ComboBox();
            this.lbl_Urun_Mal = new System.Windows.Forms.Label();
            this.cmbMal_Urun = new System.Windows.Forms.ComboBox();
            this.lbl_Adet_Mal = new System.Windows.Forms.Label();
            this.numMal_Adet = new System.Windows.Forms.NumericUpDown();
            this.lbl_Maliyet_Mal = new System.Windows.Forms.Label();
            this.numMal_Maliyet = new System.Windows.Forms.NumericUpDown();
            this.lbl_Aciklama_Mal = new System.Windows.Forms.Label();
            this.txtMal_Aciklama = new System.Windows.Forms.TextBox();
            this.btnMalEkle = new System.Windows.Forms.Button();
            this.btnMalCikar = new System.Windows.Forms.Button();
            this.btnMalKaydet = new System.Windows.Forms.Button();
            this.btnMalIptal = new System.Windows.Forms.Button();
            this.tabRapor = new System.Windows.Forms.TabPage();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.pnlRapor = new System.Windows.Forms.Panel();
            this.lbl_Tur_Rapor = new System.Windows.Forms.Label();
            this.cmbRapor_Tur = new System.Windows.Forms.ComboBox();
            this.btnRaporCsv = new System.Windows.Forms.Button();
            this.tabUrunler = new System.Windows.Forms.TabPage();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.pnlAraUrunler = new System.Windows.Forms.Panel();
            this.lblAraUrunler = new System.Windows.Forms.Label();
            this.txtAraUrunler = new System.Windows.Forms.TextBox();
            this.pnlUrunler = new System.Windows.Forms.Panel();
            this.lbl_UrunAdi_Urunler = new System.Windows.Forms.Label();
            this.txtUrunler_UrunAdi = new System.Windows.Forms.TextBox();
            this.lbl_Barkod_Urunler = new System.Windows.Forms.Label();
            this.txtUrunler_Barkod = new System.Windows.Forms.TextBox();
            this.lbl_KategoriID_Urunler = new System.Windows.Forms.Label();
            this.cmbUrunler_KategoriID = new System.Windows.Forms.ComboBox();
            this.lbl_MarkaID_Urunler = new System.Windows.Forms.Label();
            this.cmbUrunler_MarkaID = new System.Windows.Forms.ComboBox();
            this.lbl_TedarikciID_Urunler = new System.Windows.Forms.Label();
            this.cmbUrunler_TedarikciID = new System.Windows.Forms.ComboBox();
            this.lbl_BirimFiyat_Urunler = new System.Windows.Forms.Label();
            this.numUrunler_BirimFiyat = new System.Windows.Forms.NumericUpDown();
            this.lbl_StokMiktari_Urunler = new System.Windows.Forms.Label();
            this.numUrunler_StokMiktari = new System.Windows.Forms.NumericUpDown();
            this.lbl_AktifMi_Urunler = new System.Windows.Forms.Label();
            this.chkUrunler_AktifMi = new System.Windows.Forms.CheckBox();
            this.btnUrunler_Ekle = new System.Windows.Forms.Button();
            this.btnUrunler_Guncelle = new System.Windows.Forms.Button();
            this.btnUrunler_Sil = new System.Windows.Forms.Button();
            this.btnUrunler_Temizle = new System.Windows.Forms.Button();
            this.tabKategoriler = new System.Windows.Forms.TabPage();
            this.dgvKategoriler = new System.Windows.Forms.DataGridView();
            this.pnlAraKategoriler = new System.Windows.Forms.Panel();
            this.lblAraKategoriler = new System.Windows.Forms.Label();
            this.txtAraKategoriler = new System.Windows.Forms.TextBox();
            this.pnlKategoriler = new System.Windows.Forms.Panel();
            this.lbl_KategoriAdi_Kategoriler = new System.Windows.Forms.Label();
            this.txtKategoriler_KategoriAdi = new System.Windows.Forms.TextBox();
            this.lbl_Aciklama_Kategoriler = new System.Windows.Forms.Label();
            this.txtKategoriler_Aciklama = new System.Windows.Forms.TextBox();
            this.btnKategoriler_Ekle = new System.Windows.Forms.Button();
            this.btnKategoriler_Guncelle = new System.Windows.Forms.Button();
            this.btnKategoriler_Sil = new System.Windows.Forms.Button();
            this.btnKategoriler_Temizle = new System.Windows.Forms.Button();
            this.tabMarkalar = new System.Windows.Forms.TabPage();
            this.dgvMarkalar = new System.Windows.Forms.DataGridView();
            this.pnlAraMarkalar = new System.Windows.Forms.Panel();
            this.lblAraMarkalar = new System.Windows.Forms.Label();
            this.txtAraMarkalar = new System.Windows.Forms.TextBox();
            this.pnlMarkalar = new System.Windows.Forms.Panel();
            this.lbl_MarkaAdi_Markalar = new System.Windows.Forms.Label();
            this.txtMarkalar_MarkaAdi = new System.Windows.Forms.TextBox();
            this.lbl_Ulke_Markalar = new System.Windows.Forms.Label();
            this.txtMarkalar_Ulke = new System.Windows.Forms.TextBox();
            this.btnMarkalar_Ekle = new System.Windows.Forms.Button();
            this.btnMarkalar_Guncelle = new System.Windows.Forms.Button();
            this.btnMarkalar_Sil = new System.Windows.Forms.Button();
            this.btnMarkalar_Temizle = new System.Windows.Forms.Button();
            this.tabTedarikciler = new System.Windows.Forms.TabPage();
            this.dgvTedarikciler = new System.Windows.Forms.DataGridView();
            this.pnlAraTedarikciler = new System.Windows.Forms.Panel();
            this.lblAraTedarikciler = new System.Windows.Forms.Label();
            this.txtAraTedarikciler = new System.Windows.Forms.TextBox();
            this.pnlTedarikciler = new System.Windows.Forms.Panel();
            this.lbl_FirmaAdi_Tedarikciler = new System.Windows.Forms.Label();
            this.txtTedarikciler_FirmaAdi = new System.Windows.Forms.TextBox();
            this.lbl_YetkiliKisi_Tedarikciler = new System.Windows.Forms.Label();
            this.txtTedarikciler_YetkiliKisi = new System.Windows.Forms.TextBox();
            this.lbl_Telefon_Tedarikciler = new System.Windows.Forms.Label();
            this.txtTedarikciler_Telefon = new System.Windows.Forms.TextBox();
            this.lbl_Email_Tedarikciler = new System.Windows.Forms.Label();
            this.txtTedarikciler_Email = new System.Windows.Forms.TextBox();
            this.lbl_Sehir_Tedarikciler = new System.Windows.Forms.Label();
            this.txtTedarikciler_Sehir = new System.Windows.Forms.TextBox();
            this.btnTedarikciler_Ekle = new System.Windows.Forms.Button();
            this.btnTedarikciler_Guncelle = new System.Windows.Forms.Button();
            this.btnTedarikciler_Sil = new System.Windows.Forms.Button();
            this.btnTedarikciler_Temizle = new System.Windows.Forms.Button();
            this.tabMusteriler = new System.Windows.Forms.TabPage();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.pnlAraMusteriler = new System.Windows.Forms.Panel();
            this.lblAraMusteriler = new System.Windows.Forms.Label();
            this.txtAraMusteriler = new System.Windows.Forms.TextBox();
            this.pnlMusteriler = new System.Windows.Forms.Panel();
            this.lbl_AdSoyad_Musteriler = new System.Windows.Forms.Label();
            this.txtMusteriler_AdSoyad = new System.Windows.Forms.TextBox();
            this.lbl_Telefon_Musteriler = new System.Windows.Forms.Label();
            this.txtMusteriler_Telefon = new System.Windows.Forms.TextBox();
            this.lbl_Email_Musteriler = new System.Windows.Forms.Label();
            this.txtMusteriler_Email = new System.Windows.Forms.TextBox();
            this.lbl_KayitTarihi_Musteriler = new System.Windows.Forms.Label();
            this.dtpMusteriler_KayitTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnMusteriler_Ekle = new System.Windows.Forms.Button();
            this.btnMusteriler_Guncelle = new System.Windows.Forms.Button();
            this.btnMusteriler_Sil = new System.Windows.Forms.Button();
            this.btnMusteriler_Temizle = new System.Windows.Forms.Button();
            this.tabSatislar = new System.Windows.Forms.TabPage();
            this.dgvSatislar = new System.Windows.Forms.DataGridView();
            this.pnlAraSatislar = new System.Windows.Forms.Panel();
            this.lblAraSatislar = new System.Windows.Forms.Label();
            this.txtAraSatislar = new System.Windows.Forms.TextBox();
            this.pnlSatislar = new System.Windows.Forms.Panel();
            this.lbl_MusteriID_Satislar = new System.Windows.Forms.Label();
            this.cmbSatislar_MusteriID = new System.Windows.Forms.ComboBox();
            this.lbl_SatisTarihi_Satislar = new System.Windows.Forms.Label();
            this.dtpSatislar_SatisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lbl_OdemeTipi_Satislar = new System.Windows.Forms.Label();
            this.cmbSatislar_OdemeTipi = new System.Windows.Forms.ComboBox();
            this.lbl_KasiyerAdi_Satislar = new System.Windows.Forms.Label();
            this.txtSatislar_KasiyerAdi = new System.Windows.Forms.TextBox();
            this.btnSatislar_Ekle = new System.Windows.Forms.Button();
            this.btnSatislar_Guncelle = new System.Windows.Forms.Button();
            this.btnSatislar_Sil = new System.Windows.Forms.Button();
            this.btnSatislar_Temizle = new System.Windows.Forms.Button();
            this.tabSatisDetaylari = new System.Windows.Forms.TabPage();
            this.dgvSatisDetaylari = new System.Windows.Forms.DataGridView();
            this.pnlAraSatisDetaylari = new System.Windows.Forms.Panel();
            this.lblAraSatisDetaylari = new System.Windows.Forms.Label();
            this.txtAraSatisDetaylari = new System.Windows.Forms.TextBox();
            this.pnlSatisDetaylari = new System.Windows.Forms.Panel();
            this.lbl_SatisID_SatisDetaylari = new System.Windows.Forms.Label();
            this.cmbSatisDetaylari_SatisID = new System.Windows.Forms.ComboBox();
            this.lbl_UrunID_SatisDetaylari = new System.Windows.Forms.Label();
            this.cmbSatisDetaylari_UrunID = new System.Windows.Forms.ComboBox();
            this.lbl_Adet_SatisDetaylari = new System.Windows.Forms.Label();
            this.numSatisDetaylari_Adet = new System.Windows.Forms.NumericUpDown();
            this.lbl_BirimFiyat_SatisDetaylari = new System.Windows.Forms.Label();
            this.numSatisDetaylari_BirimFiyat = new System.Windows.Forms.NumericUpDown();
            this.btnSatisDetaylari_Ekle = new System.Windows.Forms.Button();
            this.btnSatisDetaylari_Guncelle = new System.Windows.Forms.Button();
            this.btnSatisDetaylari_Sil = new System.Windows.Forms.Button();
            this.btnSatisDetaylari_Temizle = new System.Windows.Forms.Button();
            this.tabStokHareketLog = new System.Windows.Forms.TabPage();
            this.dgvStokHareketLog = new System.Windows.Forms.DataGridView();
            this.pnlAraStokHareketLog = new System.Windows.Forms.Panel();
            this.lblAraStokHareketLog = new System.Windows.Forms.Label();
            this.txtAraStokHareketLog = new System.Windows.Forms.TextBox();
            this.pnlStokHareketLog = new System.Windows.Forms.Panel();
            this.lbl_UrunID_StokHareketLog = new System.Windows.Forms.Label();
            this.cmbStokHareketLog_UrunID = new System.Windows.Forms.ComboBox();
            this.lbl_EskiStok_StokHareketLog = new System.Windows.Forms.Label();
            this.numStokHareketLog_EskiStok = new System.Windows.Forms.NumericUpDown();
            this.lbl_YeniStok_StokHareketLog = new System.Windows.Forms.Label();
            this.numStokHareketLog_YeniStok = new System.Windows.Forms.NumericUpDown();
            this.lbl_HareketTipi_StokHareketLog = new System.Windows.Forms.Label();
            this.txtStokHareketLog_HareketTipi = new System.Windows.Forms.TextBox();
            this.lbl_Adet_StokHareketLog = new System.Windows.Forms.Label();
            this.numStokHareketLog_Adet = new System.Windows.Forms.NumericUpDown();
            this.lbl_Tarih_StokHareketLog = new System.Windows.Forms.Label();
            this.dtpStokHareketLog_Tarih = new System.Windows.Forms.DateTimePicker();
            this.lbl_Aciklama_StokHareketLog = new System.Windows.Forms.Label();
            this.txtStokHareketLog_Aciklama = new System.Windows.Forms.TextBox();
            this.btnStokHareketLog_Ekle = new System.Windows.Forms.Button();
            this.btnStokHareketLog_Guncelle = new System.Windows.Forms.Button();
            this.btnStokHareketLog_Sil = new System.Windows.Forms.Button();
            this.btnStokHareketLog_Temizle = new System.Windows.Forms.Button();
            this.tabSekmeler = new System.Windows.Forms.TabControl();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatis_Adet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMalGecmis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMalSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMal_Adet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMal_Maliyet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUrunler_BirimFiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUrunler_StokMiktari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarkalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisDetaylari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatisDetaylari_Adet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatisDetaylari_BirimFiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokHareketLog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStokHareketLog_EskiStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStokHareketLog_YeniStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStokHareketLog_Adet)).BeginInit();
            this.tabSekmeler.SuspendLayout();
            this.tabSatis.SuspendLayout();
            this.pnlSatis.SuspendLayout();
            this.tabMal.SuspendLayout();
            this.pnlMal.SuspendLayout();
            this.tabRapor.SuspendLayout();
            this.pnlRapor.SuspendLayout();
            this.tabUrunler.SuspendLayout();
            this.pnlUrunler.SuspendLayout();
            this.pnlAraUrunler.SuspendLayout();
            this.tabKategoriler.SuspendLayout();
            this.pnlKategoriler.SuspendLayout();
            this.pnlAraKategoriler.SuspendLayout();
            this.tabMarkalar.SuspendLayout();
            this.pnlMarkalar.SuspendLayout();
            this.pnlAraMarkalar.SuspendLayout();
            this.tabTedarikciler.SuspendLayout();
            this.pnlTedarikciler.SuspendLayout();
            this.pnlAraTedarikciler.SuspendLayout();
            this.tabMusteriler.SuspendLayout();
            this.pnlMusteriler.SuspendLayout();
            this.pnlAraMusteriler.SuspendLayout();
            this.tabSatislar.SuspendLayout();
            this.pnlSatislar.SuspendLayout();
            this.pnlAraSatislar.SuspendLayout();
            this.tabSatisDetaylari.SuspendLayout();
            this.pnlSatisDetaylari.SuspendLayout();
            this.pnlAraSatisDetaylari.SuspendLayout();
            this.tabStokHareketLog.SuspendLayout();
            this.pnlStokHareketLog.SuspendLayout();
            this.pnlAraStokHareketLog.SuspendLayout();
            this.SuspendLayout();
            // tabSatis
            this.tabSatis.Name = "tabSatis";
            this.tabSatis.Text = "Satış Yap";
            this.tabSatis.UseVisualStyleBackColor = true;
            this.tabSatis.Location = new System.Drawing.Point(4, 26);
            this.tabSatis.Size = new System.Drawing.Size(1092, 570);
            this.tabSatis.TabIndex = 0;
            // dgvSepet
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSepet.ReadOnly = true;
            this.dgvSepet.AllowUserToAddRows = false;
            this.dgvSepet.AllowUserToDeleteRows = false;
            this.dgvSepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSepet.MultiSelect = false;
            this.dgvSepet.RowHeadersVisible = false;
            this.dgvSepet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvSepet.BackgroundColor = System.Drawing.Color.White;
            this.dgvSepet.ColumnHeadersHeight = 29;
            this.dgvSepet.TabIndex = 20;
            // pnlSatis
            this.pnlSatis.Name = "pnlSatis";
            this.pnlSatis.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSatis.AutoScroll = true;
            this.pnlSatis.Size = new System.Drawing.Size(340, 570);
            // lbl_Musteri_Satis
            this.lbl_Musteri_Satis.Name = "lbl_Musteri_Satis";
            this.lbl_Musteri_Satis.Location = new System.Drawing.Point(12, 17);
            this.lbl_Musteri_Satis.Size = new System.Drawing.Size(105, 23);
            this.lbl_Musteri_Satis.TabIndex = 0;
            this.lbl_Musteri_Satis.Text = "Müşteri";
            // cmbSatis_Musteri
            this.cmbSatis_Musteri.Name = "cmbSatis_Musteri";
            this.cmbSatis_Musteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatis_Musteri.Location = new System.Drawing.Point(124, 14);
            this.cmbSatis_Musteri.Size = new System.Drawing.Size(200, 25);
            this.cmbSatis_Musteri.TabIndex = 1;
            // lbl_Odeme_Satis
            this.lbl_Odeme_Satis.Name = "lbl_Odeme_Satis";
            this.lbl_Odeme_Satis.Location = new System.Drawing.Point(12, 53);
            this.lbl_Odeme_Satis.Size = new System.Drawing.Size(105, 23);
            this.lbl_Odeme_Satis.TabIndex = 0;
            this.lbl_Odeme_Satis.Text = "Ödeme tipi";
            // cmbSatis_Odeme
            this.cmbSatis_Odeme.Name = "cmbSatis_Odeme";
            this.cmbSatis_Odeme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatis_Odeme.Items.AddRange(new object[] { "Nakit", "Kredi Karti", "Banka Karti" });
            this.cmbSatis_Odeme.Location = new System.Drawing.Point(124, 50);
            this.cmbSatis_Odeme.Size = new System.Drawing.Size(200, 25);
            this.cmbSatis_Odeme.TabIndex = 2;
            // lbl_Kasiyer_Satis
            this.lbl_Kasiyer_Satis.Name = "lbl_Kasiyer_Satis";
            this.lbl_Kasiyer_Satis.Location = new System.Drawing.Point(12, 89);
            this.lbl_Kasiyer_Satis.Size = new System.Drawing.Size(105, 23);
            this.lbl_Kasiyer_Satis.TabIndex = 0;
            this.lbl_Kasiyer_Satis.Text = "Kasiyer";
            // txtSatis_Kasiyer
            this.txtSatis_Kasiyer.Name = "txtSatis_Kasiyer";
            this.txtSatis_Kasiyer.MaxLength = 80;
            this.txtSatis_Kasiyer.Location = new System.Drawing.Point(124, 86);
            this.txtSatis_Kasiyer.Size = new System.Drawing.Size(200, 25);
            this.txtSatis_Kasiyer.TabIndex = 3;
            // lbl_Urun_Satis
            this.lbl_Urun_Satis.Name = "lbl_Urun_Satis";
            this.lbl_Urun_Satis.Location = new System.Drawing.Point(12, 125);
            this.lbl_Urun_Satis.Size = new System.Drawing.Size(105, 23);
            this.lbl_Urun_Satis.TabIndex = 0;
            this.lbl_Urun_Satis.Text = "Ürün";
            // cmbSatis_Urun
            this.cmbSatis_Urun.Name = "cmbSatis_Urun";
            this.cmbSatis_Urun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatis_Urun.Location = new System.Drawing.Point(124, 122);
            this.cmbSatis_Urun.Size = new System.Drawing.Size(200, 25);
            this.cmbSatis_Urun.TabIndex = 4;
            // lbl_Adet_Satis
            this.lbl_Adet_Satis.Name = "lbl_Adet_Satis";
            this.lbl_Adet_Satis.Location = new System.Drawing.Point(12, 161);
            this.lbl_Adet_Satis.Size = new System.Drawing.Size(105, 23);
            this.lbl_Adet_Satis.TabIndex = 0;
            this.lbl_Adet_Satis.Text = "Adet";
            // numSatis_Adet
            this.numSatis_Adet.Name = "numSatis_Adet";
            this.numSatis_Adet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSatis_Adet.Location = new System.Drawing.Point(124, 158);
            this.numSatis_Adet.Size = new System.Drawing.Size(200, 25);
            this.numSatis_Adet.TabIndex = 5;
            this.numSatis_Adet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSatis_Adet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // btnSepeteEkle
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Location = new System.Drawing.Point(12, 200);
            this.btnSepeteEkle.Size = new System.Drawing.Size(312, 36);
            this.btnSepeteEkle.TabIndex = 10;
            this.btnSepeteEkle.Text = "Sepete Ekle";
            this.btnSepeteEkle.BackColor = System.Drawing.Color.Gold;
            this.btnSepeteEkle.UseVisualStyleBackColor = false;
            this.btnSepeteEkle.Click += new System.EventHandler(this.btnSepeteEkle_Click);
            // btnSepettenCikar
            this.btnSepettenCikar.Name = "btnSepettenCikar";
            this.btnSepettenCikar.Location = new System.Drawing.Point(12, 242);
            this.btnSepettenCikar.Size = new System.Drawing.Size(312, 36);
            this.btnSepettenCikar.TabIndex = 11;
            this.btnSepettenCikar.Text = "Seçileni Sepetten Çıkar";
            this.btnSepettenCikar.BackColor = System.Drawing.Color.Gold;
            this.btnSepettenCikar.UseVisualStyleBackColor = false;
            this.btnSepettenCikar.Click += new System.EventHandler(this.btnSepettenCikar_Click);
            // btnSatisiTamamla
            this.btnSatisiTamamla.Name = "btnSatisiTamamla";
            this.btnSatisiTamamla.Location = new System.Drawing.Point(12, 284);
            this.btnSatisiTamamla.Size = new System.Drawing.Size(312, 36);
            this.btnSatisiTamamla.TabIndex = 12;
            this.btnSatisiTamamla.Text = "Satışı Tamamla";
            this.btnSatisiTamamla.BackColor = System.Drawing.Color.Gold;
            this.btnSatisiTamamla.UseVisualStyleBackColor = false;
            this.btnSatisiTamamla.Click += new System.EventHandler(this.btnSatisiTamamla_Click);
            // lblToplam
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblToplam.Size = new System.Drawing.Size(1092, 45);
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblToplam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblToplam.Text = "Toplam: 0,00 TL";
            this.pnlSatis.Controls.Add(this.lbl_Musteri_Satis);
            this.pnlSatis.Controls.Add(this.cmbSatis_Musteri);
            this.pnlSatis.Controls.Add(this.lbl_Odeme_Satis);
            this.pnlSatis.Controls.Add(this.cmbSatis_Odeme);
            this.pnlSatis.Controls.Add(this.lbl_Kasiyer_Satis);
            this.pnlSatis.Controls.Add(this.txtSatis_Kasiyer);
            this.pnlSatis.Controls.Add(this.lbl_Urun_Satis);
            this.pnlSatis.Controls.Add(this.cmbSatis_Urun);
            this.pnlSatis.Controls.Add(this.lbl_Adet_Satis);
            this.pnlSatis.Controls.Add(this.numSatis_Adet);
            this.pnlSatis.Controls.Add(this.btnSepeteEkle);
            this.pnlSatis.Controls.Add(this.btnSepettenCikar);
            this.pnlSatis.Controls.Add(this.btnSatisiTamamla);
            this.tabSatis.Controls.Add(this.dgvSepet);
            this.tabSatis.Controls.Add(this.lblToplam);
            this.tabSatis.Controls.Add(this.pnlSatis);
            // tabMal
            this.tabMal.Name = "tabMal";
            this.tabMal.Text = "Mal Kabul";
            this.tabMal.UseVisualStyleBackColor = true;
            this.tabMal.Location = new System.Drawing.Point(4, 26);
            this.tabMal.Size = new System.Drawing.Size(1092, 570);
            this.tabMal.TabIndex = 1;
            // dgvMalGecmis
            this.dgvMalGecmis.Name = "dgvMalGecmis";
            this.dgvMalGecmis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMalGecmis.ReadOnly = true;
            this.dgvMalGecmis.AllowUserToAddRows = false;
            this.dgvMalGecmis.AllowUserToDeleteRows = false;
            this.dgvMalGecmis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMalGecmis.MultiSelect = false;
            this.dgvMalGecmis.RowHeadersVisible = false;
            this.dgvMalGecmis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvMalGecmis.BackgroundColor = System.Drawing.Color.White;
            this.dgvMalGecmis.ColumnHeadersHeight = 29;
            this.dgvMalGecmis.TabIndex = 20;
            // lblMalToplam
            this.lblMalToplam.Name = "lblMalToplam";
            this.lblMalToplam.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMalToplam.Size = new System.Drawing.Size(750, 36);
            this.lblMalToplam.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMalToplam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMalToplam.Text = "Alım toplamı: 0,00 TL    |    Geçmiş alımlar aşağıda";
            // dgvMalSepet
            this.dgvMalSepet.Name = "dgvMalSepet";
            this.dgvMalSepet.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvMalSepet.Size = new System.Drawing.Size(750, 200);
            this.dgvMalSepet.ReadOnly = true;
            this.dgvMalSepet.AllowUserToAddRows = false;
            this.dgvMalSepet.AllowUserToDeleteRows = false;
            this.dgvMalSepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMalSepet.MultiSelect = false;
            this.dgvMalSepet.RowHeadersVisible = false;
            this.dgvMalSepet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvMalSepet.BackgroundColor = System.Drawing.Color.White;
            this.dgvMalSepet.ColumnHeadersHeight = 29;
            this.dgvMalSepet.TabIndex = 20;
            // pnlMal
            this.pnlMal.Name = "pnlMal";
            this.pnlMal.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMal.AutoScroll = true;
            this.pnlMal.Size = new System.Drawing.Size(340, 570);
            // lbl_Tedarikci_Mal
            this.lbl_Tedarikci_Mal.Name = "lbl_Tedarikci_Mal";
            this.lbl_Tedarikci_Mal.Location = new System.Drawing.Point(12, 17);
            this.lbl_Tedarikci_Mal.Size = new System.Drawing.Size(105, 23);
            this.lbl_Tedarikci_Mal.TabIndex = 0;
            this.lbl_Tedarikci_Mal.Text = "Tedarikçi";
            // cmbMal_Tedarikci
            this.cmbMal_Tedarikci.Name = "cmbMal_Tedarikci";
            this.cmbMal_Tedarikci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMal_Tedarikci.Location = new System.Drawing.Point(124, 14);
            this.cmbMal_Tedarikci.Size = new System.Drawing.Size(200, 25);
            this.cmbMal_Tedarikci.TabIndex = 1;
            // lbl_Urun_Mal
            this.lbl_Urun_Mal.Name = "lbl_Urun_Mal";
            this.lbl_Urun_Mal.Location = new System.Drawing.Point(12, 53);
            this.lbl_Urun_Mal.Size = new System.Drawing.Size(105, 23);
            this.lbl_Urun_Mal.TabIndex = 0;
            this.lbl_Urun_Mal.Text = "Ürün";
            // cmbMal_Urun
            this.cmbMal_Urun.Name = "cmbMal_Urun";
            this.cmbMal_Urun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMal_Urun.Location = new System.Drawing.Point(124, 50);
            this.cmbMal_Urun.Size = new System.Drawing.Size(200, 25);
            this.cmbMal_Urun.TabIndex = 2;
            // lbl_Adet_Mal
            this.lbl_Adet_Mal.Name = "lbl_Adet_Mal";
            this.lbl_Adet_Mal.Location = new System.Drawing.Point(12, 89);
            this.lbl_Adet_Mal.Size = new System.Drawing.Size(105, 23);
            this.lbl_Adet_Mal.TabIndex = 0;
            this.lbl_Adet_Mal.Text = "Adet";
            // numMal_Adet
            this.numMal_Adet.Name = "numMal_Adet";
            this.numMal_Adet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numMal_Adet.Location = new System.Drawing.Point(124, 86);
            this.numMal_Adet.Size = new System.Drawing.Size(200, 25);
            this.numMal_Adet.TabIndex = 3;
            this.numMal_Adet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMal_Adet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // lbl_Maliyet_Mal
            this.lbl_Maliyet_Mal.Name = "lbl_Maliyet_Mal";
            this.lbl_Maliyet_Mal.Location = new System.Drawing.Point(12, 125);
            this.lbl_Maliyet_Mal.Size = new System.Drawing.Size(105, 23);
            this.lbl_Maliyet_Mal.TabIndex = 0;
            this.lbl_Maliyet_Mal.Text = "Birim maliyet";
            // numMal_Maliyet
            this.numMal_Maliyet.Name = "numMal_Maliyet";
            this.numMal_Maliyet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numMal_Maliyet.DecimalPlaces = 2;
            this.numMal_Maliyet.Location = new System.Drawing.Point(124, 122);
            this.numMal_Maliyet.Size = new System.Drawing.Size(200, 25);
            this.numMal_Maliyet.TabIndex = 4;
            // lbl_Aciklama_Mal
            this.lbl_Aciklama_Mal.Name = "lbl_Aciklama_Mal";
            this.lbl_Aciklama_Mal.Location = new System.Drawing.Point(12, 161);
            this.lbl_Aciklama_Mal.Size = new System.Drawing.Size(105, 23);
            this.lbl_Aciklama_Mal.TabIndex = 0;
            this.lbl_Aciklama_Mal.Text = "Açıklama";
            // txtMal_Aciklama
            this.txtMal_Aciklama.Name = "txtMal_Aciklama";
            this.txtMal_Aciklama.MaxLength = 200;
            this.txtMal_Aciklama.Location = new System.Drawing.Point(124, 158);
            this.txtMal_Aciklama.Size = new System.Drawing.Size(200, 25);
            this.txtMal_Aciklama.TabIndex = 5;
            // btnMalEkle
            this.btnMalEkle.Name = "btnMalEkle";
            this.btnMalEkle.Location = new System.Drawing.Point(12, 204);
            this.btnMalEkle.Size = new System.Drawing.Size(312, 36);
            this.btnMalEkle.TabIndex = 10;
            this.btnMalEkle.Text = "Alıma Ekle";
            this.btnMalEkle.BackColor = System.Drawing.Color.Gold;
            this.btnMalEkle.UseVisualStyleBackColor = false;
            this.btnMalEkle.Click += new System.EventHandler(this.btnMalEkle_Click);
            // btnMalCikar
            this.btnMalCikar.Name = "btnMalCikar";
            this.btnMalCikar.Location = new System.Drawing.Point(12, 246);
            this.btnMalCikar.Size = new System.Drawing.Size(312, 36);
            this.btnMalCikar.TabIndex = 11;
            this.btnMalCikar.Text = "Seçileni Alımdan Çıkar";
            this.btnMalCikar.BackColor = System.Drawing.Color.Gold;
            this.btnMalCikar.UseVisualStyleBackColor = false;
            this.btnMalCikar.Click += new System.EventHandler(this.btnMalCikar_Click);
            // btnMalKaydet
            this.btnMalKaydet.Name = "btnMalKaydet";
            this.btnMalKaydet.Location = new System.Drawing.Point(12, 288);
            this.btnMalKaydet.Size = new System.Drawing.Size(312, 36);
            this.btnMalKaydet.TabIndex = 12;
            this.btnMalKaydet.Text = "Alımı Kaydet";
            this.btnMalKaydet.BackColor = System.Drawing.Color.Gold;
            this.btnMalKaydet.UseVisualStyleBackColor = false;
            this.btnMalKaydet.Click += new System.EventHandler(this.btnMalKaydet_Click);
            // btnMalIptal
            this.btnMalIptal.Name = "btnMalIptal";
            this.btnMalIptal.Location = new System.Drawing.Point(12, 330);
            this.btnMalIptal.Size = new System.Drawing.Size(312, 36);
            this.btnMalIptal.TabIndex = 13;
            this.btnMalIptal.Text = "Alt Listeden Seçili Alımı İptal Et";
            this.btnMalIptal.BackColor = System.Drawing.Color.Gold;
            this.btnMalIptal.UseVisualStyleBackColor = false;
            this.btnMalIptal.Click += new System.EventHandler(this.btnMalIptal_Click);
            this.pnlMal.Controls.Add(this.lbl_Tedarikci_Mal);
            this.pnlMal.Controls.Add(this.cmbMal_Tedarikci);
            this.pnlMal.Controls.Add(this.lbl_Urun_Mal);
            this.pnlMal.Controls.Add(this.cmbMal_Urun);
            this.pnlMal.Controls.Add(this.lbl_Adet_Mal);
            this.pnlMal.Controls.Add(this.numMal_Adet);
            this.pnlMal.Controls.Add(this.lbl_Maliyet_Mal);
            this.pnlMal.Controls.Add(this.numMal_Maliyet);
            this.pnlMal.Controls.Add(this.lbl_Aciklama_Mal);
            this.pnlMal.Controls.Add(this.txtMal_Aciklama);
            this.pnlMal.Controls.Add(this.btnMalEkle);
            this.pnlMal.Controls.Add(this.btnMalCikar);
            this.pnlMal.Controls.Add(this.btnMalKaydet);
            this.pnlMal.Controls.Add(this.btnMalIptal);
            this.tabMal.Controls.Add(this.dgvMalGecmis);
            this.tabMal.Controls.Add(this.lblMalToplam);
            this.tabMal.Controls.Add(this.dgvMalSepet);
            this.tabMal.Controls.Add(this.pnlMal);
            this.cmbMal_Tedarikci.SelectedIndexChanged += new System.EventHandler(this.cmbMal_Tedarikci_SelectedIndexChanged);
            this.cmbMal_Urun.SelectedIndexChanged += new System.EventHandler(this.cmbMal_Urun_SelectedIndexChanged);
            // tabRapor
            this.tabRapor.Name = "tabRapor";
            this.tabRapor.Text = "Raporlar";
            this.tabRapor.UseVisualStyleBackColor = true;
            this.tabRapor.Location = new System.Drawing.Point(4, 26);
            this.tabRapor.Size = new System.Drawing.Size(1092, 570);
            this.tabRapor.TabIndex = 2;
            // dgvRapor
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.MultiSelect = false;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvRapor.BackgroundColor = System.Drawing.Color.White;
            this.dgvRapor.ColumnHeadersHeight = 29;
            this.dgvRapor.TabIndex = 20;
            // pnlRapor
            this.pnlRapor.Name = "pnlRapor";
            this.pnlRapor.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlRapor.AutoScroll = true;
            this.pnlRapor.Size = new System.Drawing.Size(340, 570);
            // lbl_Tur_Rapor
            this.lbl_Tur_Rapor.Name = "lbl_Tur_Rapor";
            this.lbl_Tur_Rapor.Location = new System.Drawing.Point(12, 17);
            this.lbl_Tur_Rapor.Size = new System.Drawing.Size(105, 23);
            this.lbl_Tur_Rapor.TabIndex = 0;
            this.lbl_Tur_Rapor.Text = "Rapor";
            // cmbRapor_Tur
            this.cmbRapor_Tur.Name = "cmbRapor_Tur";
            this.cmbRapor_Tur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRapor_Tur.Items.AddRange(new object[] { "En pahalı ürünler", "En çok satan ürünler", "En çok alışveriş yapan müşteriler", "Kategori bazlı satış özeti", "Marka bazlı stok durumu", "Kritik stok ürünleri", "Aylık satış özeti", "Günlük ciro", "Kasiyer performansı", "Ödeme tipi dağılımı", "Hiç satılmayan ürünler", "Mal alımları" });
            this.cmbRapor_Tur.Location = new System.Drawing.Point(124, 14);
            this.cmbRapor_Tur.Size = new System.Drawing.Size(200, 25);
            this.cmbRapor_Tur.TabIndex = 1;
            this.lbl_Tur_Rapor.Text = "Rapor";
            // btnRaporCsv
            this.btnRaporCsv.Name = "btnRaporCsv";
            this.btnRaporCsv.Location = new System.Drawing.Point(12, 64);
            this.btnRaporCsv.Size = new System.Drawing.Size(312, 36);
            this.btnRaporCsv.TabIndex = 10;
            this.btnRaporCsv.Text = "CSV Olarak Kaydet";
            this.btnRaporCsv.BackColor = System.Drawing.Color.Gold;
            this.btnRaporCsv.UseVisualStyleBackColor = false;
            this.btnRaporCsv.Click += new System.EventHandler(this.btnRaporCsv_Click);
            this.pnlRapor.Controls.Add(this.lbl_Tur_Rapor);
            this.pnlRapor.Controls.Add(this.cmbRapor_Tur);
            this.pnlRapor.Controls.Add(this.btnRaporCsv);
            this.tabRapor.Controls.Add(this.dgvRapor);
            this.tabRapor.Controls.Add(this.pnlRapor);
            this.cmbRapor_Tur.SelectedIndexChanged += new System.EventHandler(this.cmbRapor_Tur_SelectedIndexChanged);
            // tabUrunler
            this.tabUrunler.Name = "tabUrunler";
            this.tabUrunler.Text = "Ürünler";
            this.tabUrunler.UseVisualStyleBackColor = true;
            this.tabUrunler.Location = new System.Drawing.Point(4, 26);
            this.tabUrunler.Size = new System.Drawing.Size(1092, 570);
            this.tabUrunler.TabIndex = 3;
            // dgvUrunler
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.RowHeadersVisible = false;
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUrunler.ColumnHeadersHeight = 29;
            this.dgvUrunler.TabIndex = 20;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraUrunler
            this.pnlAraUrunler.Name = "pnlAraUrunler";
            this.pnlAraUrunler.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraUrunler.Size = new System.Drawing.Size(750, 40);
            // lblAraUrunler
            this.lblAraUrunler.Name = "lblAraUrunler";
            this.lblAraUrunler.Location = new System.Drawing.Point(8, 10);
            this.lblAraUrunler.Size = new System.Drawing.Size(50, 23);
            this.lblAraUrunler.Text = "Ara:";
            // txtAraUrunler
            this.txtAraUrunler.Name = "txtAraUrunler";
            this.txtAraUrunler.Location = new System.Drawing.Point(64, 7);
            this.txtAraUrunler.Size = new System.Drawing.Size(320, 25);
            this.txtAraUrunler.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraUrunler.Controls.Add(this.lblAraUrunler);
            this.pnlAraUrunler.Controls.Add(this.txtAraUrunler);
            // pnlUrunler
            this.pnlUrunler.Name = "pnlUrunler";
            this.pnlUrunler.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlUrunler.AutoScroll = true;
            this.pnlUrunler.Size = new System.Drawing.Size(340, 570);
            // lbl_UrunAdi_Urunler
            this.lbl_UrunAdi_Urunler.Name = "lbl_UrunAdi_Urunler";
            this.lbl_UrunAdi_Urunler.Location = new System.Drawing.Point(12, 17);
            this.lbl_UrunAdi_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_UrunAdi_Urunler.TabIndex = 0;
            this.lbl_UrunAdi_Urunler.Text = "Ürün adı";
            // txtUrunler_UrunAdi
            this.txtUrunler_UrunAdi.Name = "txtUrunler_UrunAdi";
            this.txtUrunler_UrunAdi.MaxLength = 120;
            this.txtUrunler_UrunAdi.Location = new System.Drawing.Point(124, 14);
            this.txtUrunler_UrunAdi.Size = new System.Drawing.Size(200, 25);
            this.txtUrunler_UrunAdi.TabIndex = 1;
            // lbl_Barkod_Urunler
            this.lbl_Barkod_Urunler.Name = "lbl_Barkod_Urunler";
            this.lbl_Barkod_Urunler.Location = new System.Drawing.Point(12, 53);
            this.lbl_Barkod_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Barkod_Urunler.TabIndex = 0;
            this.lbl_Barkod_Urunler.Text = "Barkod";
            // txtUrunler_Barkod
            this.txtUrunler_Barkod.Name = "txtUrunler_Barkod";
            this.txtUrunler_Barkod.MaxLength = 30;
            this.txtUrunler_Barkod.Location = new System.Drawing.Point(124, 50);
            this.txtUrunler_Barkod.Size = new System.Drawing.Size(200, 25);
            this.txtUrunler_Barkod.TabIndex = 2;
            // lbl_KategoriID_Urunler
            this.lbl_KategoriID_Urunler.Name = "lbl_KategoriID_Urunler";
            this.lbl_KategoriID_Urunler.Location = new System.Drawing.Point(12, 89);
            this.lbl_KategoriID_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_KategoriID_Urunler.TabIndex = 0;
            this.lbl_KategoriID_Urunler.Text = "Kategori";
            // cmbUrunler_KategoriID
            this.cmbUrunler_KategoriID.Name = "cmbUrunler_KategoriID";
            this.cmbUrunler_KategoriID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrunler_KategoriID.Location = new System.Drawing.Point(124, 86);
            this.cmbUrunler_KategoriID.Size = new System.Drawing.Size(200, 25);
            this.cmbUrunler_KategoriID.TabIndex = 3;
            // lbl_MarkaID_Urunler
            this.lbl_MarkaID_Urunler.Name = "lbl_MarkaID_Urunler";
            this.lbl_MarkaID_Urunler.Location = new System.Drawing.Point(12, 125);
            this.lbl_MarkaID_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_MarkaID_Urunler.TabIndex = 0;
            this.lbl_MarkaID_Urunler.Text = "Marka";
            // cmbUrunler_MarkaID
            this.cmbUrunler_MarkaID.Name = "cmbUrunler_MarkaID";
            this.cmbUrunler_MarkaID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrunler_MarkaID.Location = new System.Drawing.Point(124, 122);
            this.cmbUrunler_MarkaID.Size = new System.Drawing.Size(200, 25);
            this.cmbUrunler_MarkaID.TabIndex = 4;
            // lbl_TedarikciID_Urunler
            this.lbl_TedarikciID_Urunler.Name = "lbl_TedarikciID_Urunler";
            this.lbl_TedarikciID_Urunler.Location = new System.Drawing.Point(12, 161);
            this.lbl_TedarikciID_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_TedarikciID_Urunler.TabIndex = 0;
            this.lbl_TedarikciID_Urunler.Text = "Tedarikçi";
            // cmbUrunler_TedarikciID
            this.cmbUrunler_TedarikciID.Name = "cmbUrunler_TedarikciID";
            this.cmbUrunler_TedarikciID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrunler_TedarikciID.Location = new System.Drawing.Point(124, 158);
            this.cmbUrunler_TedarikciID.Size = new System.Drawing.Size(200, 25);
            this.cmbUrunler_TedarikciID.TabIndex = 5;
            // lbl_BirimFiyat_Urunler
            this.lbl_BirimFiyat_Urunler.Name = "lbl_BirimFiyat_Urunler";
            this.lbl_BirimFiyat_Urunler.Location = new System.Drawing.Point(12, 197);
            this.lbl_BirimFiyat_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_BirimFiyat_Urunler.TabIndex = 0;
            this.lbl_BirimFiyat_Urunler.Text = "Birim fiyat";
            // numUrunler_BirimFiyat
            this.numUrunler_BirimFiyat.Name = "numUrunler_BirimFiyat";
            this.numUrunler_BirimFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numUrunler_BirimFiyat.DecimalPlaces = 2;
            this.numUrunler_BirimFiyat.Location = new System.Drawing.Point(124, 194);
            this.numUrunler_BirimFiyat.Size = new System.Drawing.Size(200, 25);
            this.numUrunler_BirimFiyat.TabIndex = 6;
            // lbl_StokMiktari_Urunler
            this.lbl_StokMiktari_Urunler.Name = "lbl_StokMiktari_Urunler";
            this.lbl_StokMiktari_Urunler.Location = new System.Drawing.Point(12, 233);
            this.lbl_StokMiktari_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_StokMiktari_Urunler.TabIndex = 0;
            this.lbl_StokMiktari_Urunler.Text = "Stok";
            // numUrunler_StokMiktari
            this.numUrunler_StokMiktari.Name = "numUrunler_StokMiktari";
            this.numUrunler_StokMiktari.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numUrunler_StokMiktari.Location = new System.Drawing.Point(124, 230);
            this.numUrunler_StokMiktari.Size = new System.Drawing.Size(200, 25);
            this.numUrunler_StokMiktari.TabIndex = 7;
            // lbl_AktifMi_Urunler
            this.lbl_AktifMi_Urunler.Name = "lbl_AktifMi_Urunler";
            this.lbl_AktifMi_Urunler.Location = new System.Drawing.Point(12, 269);
            this.lbl_AktifMi_Urunler.Size = new System.Drawing.Size(105, 23);
            this.lbl_AktifMi_Urunler.TabIndex = 0;
            this.lbl_AktifMi_Urunler.Text = "Satışta";
            // chkUrunler_AktifMi
            this.chkUrunler_AktifMi.Name = "chkUrunler_AktifMi";
            this.chkUrunler_AktifMi.Checked = true;
            this.chkUrunler_AktifMi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUrunler_AktifMi.Location = new System.Drawing.Point(124, 266);
            this.chkUrunler_AktifMi.Size = new System.Drawing.Size(200, 25);
            this.chkUrunler_AktifMi.TabIndex = 8;
            // btnUrunler_Ekle
            this.btnUrunler_Ekle.Name = "btnUrunler_Ekle";
            this.btnUrunler_Ekle.Location = new System.Drawing.Point(12, 312);
            this.btnUrunler_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnUrunler_Ekle.TabIndex = 10;
            this.btnUrunler_Ekle.Text = "Ekle";
            this.btnUrunler_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnUrunler_Ekle.UseVisualStyleBackColor = false;
            this.btnUrunler_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnUrunler_Guncelle
            this.btnUrunler_Guncelle.Name = "btnUrunler_Guncelle";
            this.btnUrunler_Guncelle.Location = new System.Drawing.Point(12, 354);
            this.btnUrunler_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnUrunler_Guncelle.TabIndex = 11;
            this.btnUrunler_Guncelle.Text = "Seçileni Güncelle";
            this.btnUrunler_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnUrunler_Guncelle.UseVisualStyleBackColor = false;
            this.btnUrunler_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnUrunler_Sil
            this.btnUrunler_Sil.Name = "btnUrunler_Sil";
            this.btnUrunler_Sil.Location = new System.Drawing.Point(12, 396);
            this.btnUrunler_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnUrunler_Sil.TabIndex = 12;
            this.btnUrunler_Sil.Text = "Seçileni Sil";
            this.btnUrunler_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnUrunler_Sil.UseVisualStyleBackColor = false;
            this.btnUrunler_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnUrunler_Temizle
            this.btnUrunler_Temizle.Name = "btnUrunler_Temizle";
            this.btnUrunler_Temizle.Location = new System.Drawing.Point(12, 438);
            this.btnUrunler_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnUrunler_Temizle.TabIndex = 13;
            this.btnUrunler_Temizle.Text = "Temizle";
            this.btnUrunler_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnUrunler_Temizle.UseVisualStyleBackColor = false;
            this.btnUrunler_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlUrunler.Controls.Add(this.lbl_UrunAdi_Urunler);
            this.pnlUrunler.Controls.Add(this.txtUrunler_UrunAdi);
            this.pnlUrunler.Controls.Add(this.lbl_Barkod_Urunler);
            this.pnlUrunler.Controls.Add(this.txtUrunler_Barkod);
            this.pnlUrunler.Controls.Add(this.lbl_KategoriID_Urunler);
            this.pnlUrunler.Controls.Add(this.cmbUrunler_KategoriID);
            this.pnlUrunler.Controls.Add(this.lbl_MarkaID_Urunler);
            this.pnlUrunler.Controls.Add(this.cmbUrunler_MarkaID);
            this.pnlUrunler.Controls.Add(this.lbl_TedarikciID_Urunler);
            this.pnlUrunler.Controls.Add(this.cmbUrunler_TedarikciID);
            this.pnlUrunler.Controls.Add(this.lbl_BirimFiyat_Urunler);
            this.pnlUrunler.Controls.Add(this.numUrunler_BirimFiyat);
            this.pnlUrunler.Controls.Add(this.lbl_StokMiktari_Urunler);
            this.pnlUrunler.Controls.Add(this.numUrunler_StokMiktari);
            this.pnlUrunler.Controls.Add(this.lbl_AktifMi_Urunler);
            this.pnlUrunler.Controls.Add(this.chkUrunler_AktifMi);
            this.pnlUrunler.Controls.Add(this.btnUrunler_Ekle);
            this.pnlUrunler.Controls.Add(this.btnUrunler_Guncelle);
            this.pnlUrunler.Controls.Add(this.btnUrunler_Sil);
            this.pnlUrunler.Controls.Add(this.btnUrunler_Temizle);
            this.tabUrunler.Controls.Add(this.dgvUrunler);
            this.tabUrunler.Controls.Add(this.pnlAraUrunler);
            this.tabUrunler.Controls.Add(this.pnlUrunler);
            // tabKategoriler
            this.tabKategoriler.Name = "tabKategoriler";
            this.tabKategoriler.Text = "Kategoriler";
            this.tabKategoriler.UseVisualStyleBackColor = true;
            this.tabKategoriler.Location = new System.Drawing.Point(4, 26);
            this.tabKategoriler.Size = new System.Drawing.Size(1092, 570);
            this.tabKategoriler.TabIndex = 4;
            // dgvKategoriler
            this.dgvKategoriler.Name = "dgvKategoriler";
            this.dgvKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKategoriler.ReadOnly = true;
            this.dgvKategoriler.AllowUserToAddRows = false;
            this.dgvKategoriler.AllowUserToDeleteRows = false;
            this.dgvKategoriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKategoriler.MultiSelect = false;
            this.dgvKategoriler.RowHeadersVisible = false;
            this.dgvKategoriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvKategoriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvKategoriler.ColumnHeadersHeight = 29;
            this.dgvKategoriler.TabIndex = 20;
            this.dgvKategoriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraKategoriler
            this.pnlAraKategoriler.Name = "pnlAraKategoriler";
            this.pnlAraKategoriler.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraKategoriler.Size = new System.Drawing.Size(750, 40);
            // lblAraKategoriler
            this.lblAraKategoriler.Name = "lblAraKategoriler";
            this.lblAraKategoriler.Location = new System.Drawing.Point(8, 10);
            this.lblAraKategoriler.Size = new System.Drawing.Size(50, 23);
            this.lblAraKategoriler.Text = "Ara:";
            // txtAraKategoriler
            this.txtAraKategoriler.Name = "txtAraKategoriler";
            this.txtAraKategoriler.Location = new System.Drawing.Point(64, 7);
            this.txtAraKategoriler.Size = new System.Drawing.Size(320, 25);
            this.txtAraKategoriler.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraKategoriler.Controls.Add(this.lblAraKategoriler);
            this.pnlAraKategoriler.Controls.Add(this.txtAraKategoriler);
            // pnlKategoriler
            this.pnlKategoriler.Name = "pnlKategoriler";
            this.pnlKategoriler.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKategoriler.AutoScroll = true;
            this.pnlKategoriler.Size = new System.Drawing.Size(340, 570);
            // lbl_KategoriAdi_Kategoriler
            this.lbl_KategoriAdi_Kategoriler.Name = "lbl_KategoriAdi_Kategoriler";
            this.lbl_KategoriAdi_Kategoriler.Location = new System.Drawing.Point(12, 17);
            this.lbl_KategoriAdi_Kategoriler.Size = new System.Drawing.Size(105, 23);
            this.lbl_KategoriAdi_Kategoriler.TabIndex = 0;
            this.lbl_KategoriAdi_Kategoriler.Text = "Kategori adı";
            // txtKategoriler_KategoriAdi
            this.txtKategoriler_KategoriAdi.Name = "txtKategoriler_KategoriAdi";
            this.txtKategoriler_KategoriAdi.MaxLength = 80;
            this.txtKategoriler_KategoriAdi.Location = new System.Drawing.Point(124, 14);
            this.txtKategoriler_KategoriAdi.Size = new System.Drawing.Size(200, 25);
            this.txtKategoriler_KategoriAdi.TabIndex = 1;
            // lbl_Aciklama_Kategoriler
            this.lbl_Aciklama_Kategoriler.Name = "lbl_Aciklama_Kategoriler";
            this.lbl_Aciklama_Kategoriler.Location = new System.Drawing.Point(12, 53);
            this.lbl_Aciklama_Kategoriler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Aciklama_Kategoriler.TabIndex = 0;
            this.lbl_Aciklama_Kategoriler.Text = "Açıklama";
            // txtKategoriler_Aciklama
            this.txtKategoriler_Aciklama.Name = "txtKategoriler_Aciklama";
            this.txtKategoriler_Aciklama.MaxLength = 200;
            this.txtKategoriler_Aciklama.Location = new System.Drawing.Point(124, 50);
            this.txtKategoriler_Aciklama.Size = new System.Drawing.Size(200, 25);
            this.txtKategoriler_Aciklama.TabIndex = 2;
            // btnKategoriler_Ekle
            this.btnKategoriler_Ekle.Name = "btnKategoriler_Ekle";
            this.btnKategoriler_Ekle.Location = new System.Drawing.Point(12, 96);
            this.btnKategoriler_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnKategoriler_Ekle.TabIndex = 10;
            this.btnKategoriler_Ekle.Text = "Ekle";
            this.btnKategoriler_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnKategoriler_Ekle.UseVisualStyleBackColor = false;
            this.btnKategoriler_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnKategoriler_Guncelle
            this.btnKategoriler_Guncelle.Name = "btnKategoriler_Guncelle";
            this.btnKategoriler_Guncelle.Location = new System.Drawing.Point(12, 138);
            this.btnKategoriler_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnKategoriler_Guncelle.TabIndex = 11;
            this.btnKategoriler_Guncelle.Text = "Seçileni Güncelle";
            this.btnKategoriler_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnKategoriler_Guncelle.UseVisualStyleBackColor = false;
            this.btnKategoriler_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnKategoriler_Sil
            this.btnKategoriler_Sil.Name = "btnKategoriler_Sil";
            this.btnKategoriler_Sil.Location = new System.Drawing.Point(12, 180);
            this.btnKategoriler_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnKategoriler_Sil.TabIndex = 12;
            this.btnKategoriler_Sil.Text = "Seçileni Sil";
            this.btnKategoriler_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnKategoriler_Sil.UseVisualStyleBackColor = false;
            this.btnKategoriler_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnKategoriler_Temizle
            this.btnKategoriler_Temizle.Name = "btnKategoriler_Temizle";
            this.btnKategoriler_Temizle.Location = new System.Drawing.Point(12, 222);
            this.btnKategoriler_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnKategoriler_Temizle.TabIndex = 13;
            this.btnKategoriler_Temizle.Text = "Temizle";
            this.btnKategoriler_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnKategoriler_Temizle.UseVisualStyleBackColor = false;
            this.btnKategoriler_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlKategoriler.Controls.Add(this.lbl_KategoriAdi_Kategoriler);
            this.pnlKategoriler.Controls.Add(this.txtKategoriler_KategoriAdi);
            this.pnlKategoriler.Controls.Add(this.lbl_Aciklama_Kategoriler);
            this.pnlKategoriler.Controls.Add(this.txtKategoriler_Aciklama);
            this.pnlKategoriler.Controls.Add(this.btnKategoriler_Ekle);
            this.pnlKategoriler.Controls.Add(this.btnKategoriler_Guncelle);
            this.pnlKategoriler.Controls.Add(this.btnKategoriler_Sil);
            this.pnlKategoriler.Controls.Add(this.btnKategoriler_Temizle);
            this.tabKategoriler.Controls.Add(this.dgvKategoriler);
            this.tabKategoriler.Controls.Add(this.pnlAraKategoriler);
            this.tabKategoriler.Controls.Add(this.pnlKategoriler);
            // tabMarkalar
            this.tabMarkalar.Name = "tabMarkalar";
            this.tabMarkalar.Text = "Markalar";
            this.tabMarkalar.UseVisualStyleBackColor = true;
            this.tabMarkalar.Location = new System.Drawing.Point(4, 26);
            this.tabMarkalar.Size = new System.Drawing.Size(1092, 570);
            this.tabMarkalar.TabIndex = 5;
            // dgvMarkalar
            this.dgvMarkalar.Name = "dgvMarkalar";
            this.dgvMarkalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMarkalar.ReadOnly = true;
            this.dgvMarkalar.AllowUserToAddRows = false;
            this.dgvMarkalar.AllowUserToDeleteRows = false;
            this.dgvMarkalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMarkalar.MultiSelect = false;
            this.dgvMarkalar.RowHeadersVisible = false;
            this.dgvMarkalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvMarkalar.BackgroundColor = System.Drawing.Color.White;
            this.dgvMarkalar.ColumnHeadersHeight = 29;
            this.dgvMarkalar.TabIndex = 20;
            this.dgvMarkalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraMarkalar
            this.pnlAraMarkalar.Name = "pnlAraMarkalar";
            this.pnlAraMarkalar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraMarkalar.Size = new System.Drawing.Size(750, 40);
            // lblAraMarkalar
            this.lblAraMarkalar.Name = "lblAraMarkalar";
            this.lblAraMarkalar.Location = new System.Drawing.Point(8, 10);
            this.lblAraMarkalar.Size = new System.Drawing.Size(50, 23);
            this.lblAraMarkalar.Text = "Ara:";
            // txtAraMarkalar
            this.txtAraMarkalar.Name = "txtAraMarkalar";
            this.txtAraMarkalar.Location = new System.Drawing.Point(64, 7);
            this.txtAraMarkalar.Size = new System.Drawing.Size(320, 25);
            this.txtAraMarkalar.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraMarkalar.Controls.Add(this.lblAraMarkalar);
            this.pnlAraMarkalar.Controls.Add(this.txtAraMarkalar);
            // pnlMarkalar
            this.pnlMarkalar.Name = "pnlMarkalar";
            this.pnlMarkalar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarkalar.AutoScroll = true;
            this.pnlMarkalar.Size = new System.Drawing.Size(340, 570);
            // lbl_MarkaAdi_Markalar
            this.lbl_MarkaAdi_Markalar.Name = "lbl_MarkaAdi_Markalar";
            this.lbl_MarkaAdi_Markalar.Location = new System.Drawing.Point(12, 17);
            this.lbl_MarkaAdi_Markalar.Size = new System.Drawing.Size(105, 23);
            this.lbl_MarkaAdi_Markalar.TabIndex = 0;
            this.lbl_MarkaAdi_Markalar.Text = "Marka adı";
            // txtMarkalar_MarkaAdi
            this.txtMarkalar_MarkaAdi.Name = "txtMarkalar_MarkaAdi";
            this.txtMarkalar_MarkaAdi.MaxLength = 80;
            this.txtMarkalar_MarkaAdi.Location = new System.Drawing.Point(124, 14);
            this.txtMarkalar_MarkaAdi.Size = new System.Drawing.Size(200, 25);
            this.txtMarkalar_MarkaAdi.TabIndex = 1;
            // lbl_Ulke_Markalar
            this.lbl_Ulke_Markalar.Name = "lbl_Ulke_Markalar";
            this.lbl_Ulke_Markalar.Location = new System.Drawing.Point(12, 53);
            this.lbl_Ulke_Markalar.Size = new System.Drawing.Size(105, 23);
            this.lbl_Ulke_Markalar.TabIndex = 0;
            this.lbl_Ulke_Markalar.Text = "Ülke";
            // txtMarkalar_Ulke
            this.txtMarkalar_Ulke.Name = "txtMarkalar_Ulke";
            this.txtMarkalar_Ulke.MaxLength = 50;
            this.txtMarkalar_Ulke.Location = new System.Drawing.Point(124, 50);
            this.txtMarkalar_Ulke.Size = new System.Drawing.Size(200, 25);
            this.txtMarkalar_Ulke.TabIndex = 2;
            // btnMarkalar_Ekle
            this.btnMarkalar_Ekle.Name = "btnMarkalar_Ekle";
            this.btnMarkalar_Ekle.Location = new System.Drawing.Point(12, 96);
            this.btnMarkalar_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnMarkalar_Ekle.TabIndex = 10;
            this.btnMarkalar_Ekle.Text = "Ekle";
            this.btnMarkalar_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnMarkalar_Ekle.UseVisualStyleBackColor = false;
            this.btnMarkalar_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnMarkalar_Guncelle
            this.btnMarkalar_Guncelle.Name = "btnMarkalar_Guncelle";
            this.btnMarkalar_Guncelle.Location = new System.Drawing.Point(12, 138);
            this.btnMarkalar_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnMarkalar_Guncelle.TabIndex = 11;
            this.btnMarkalar_Guncelle.Text = "Seçileni Güncelle";
            this.btnMarkalar_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnMarkalar_Guncelle.UseVisualStyleBackColor = false;
            this.btnMarkalar_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnMarkalar_Sil
            this.btnMarkalar_Sil.Name = "btnMarkalar_Sil";
            this.btnMarkalar_Sil.Location = new System.Drawing.Point(12, 180);
            this.btnMarkalar_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnMarkalar_Sil.TabIndex = 12;
            this.btnMarkalar_Sil.Text = "Seçileni Sil";
            this.btnMarkalar_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnMarkalar_Sil.UseVisualStyleBackColor = false;
            this.btnMarkalar_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnMarkalar_Temizle
            this.btnMarkalar_Temizle.Name = "btnMarkalar_Temizle";
            this.btnMarkalar_Temizle.Location = new System.Drawing.Point(12, 222);
            this.btnMarkalar_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnMarkalar_Temizle.TabIndex = 13;
            this.btnMarkalar_Temizle.Text = "Temizle";
            this.btnMarkalar_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnMarkalar_Temizle.UseVisualStyleBackColor = false;
            this.btnMarkalar_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlMarkalar.Controls.Add(this.lbl_MarkaAdi_Markalar);
            this.pnlMarkalar.Controls.Add(this.txtMarkalar_MarkaAdi);
            this.pnlMarkalar.Controls.Add(this.lbl_Ulke_Markalar);
            this.pnlMarkalar.Controls.Add(this.txtMarkalar_Ulke);
            this.pnlMarkalar.Controls.Add(this.btnMarkalar_Ekle);
            this.pnlMarkalar.Controls.Add(this.btnMarkalar_Guncelle);
            this.pnlMarkalar.Controls.Add(this.btnMarkalar_Sil);
            this.pnlMarkalar.Controls.Add(this.btnMarkalar_Temizle);
            this.tabMarkalar.Controls.Add(this.dgvMarkalar);
            this.tabMarkalar.Controls.Add(this.pnlAraMarkalar);
            this.tabMarkalar.Controls.Add(this.pnlMarkalar);
            // tabTedarikciler
            this.tabTedarikciler.Name = "tabTedarikciler";
            this.tabTedarikciler.Text = "Tedarikçiler";
            this.tabTedarikciler.UseVisualStyleBackColor = true;
            this.tabTedarikciler.Location = new System.Drawing.Point(4, 26);
            this.tabTedarikciler.Size = new System.Drawing.Size(1092, 570);
            this.tabTedarikciler.TabIndex = 6;
            // dgvTedarikciler
            this.dgvTedarikciler.Name = "dgvTedarikciler";
            this.dgvTedarikciler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTedarikciler.ReadOnly = true;
            this.dgvTedarikciler.AllowUserToAddRows = false;
            this.dgvTedarikciler.AllowUserToDeleteRows = false;
            this.dgvTedarikciler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTedarikciler.MultiSelect = false;
            this.dgvTedarikciler.RowHeadersVisible = false;
            this.dgvTedarikciler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvTedarikciler.BackgroundColor = System.Drawing.Color.White;
            this.dgvTedarikciler.ColumnHeadersHeight = 29;
            this.dgvTedarikciler.TabIndex = 20;
            this.dgvTedarikciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraTedarikciler
            this.pnlAraTedarikciler.Name = "pnlAraTedarikciler";
            this.pnlAraTedarikciler.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraTedarikciler.Size = new System.Drawing.Size(750, 40);
            // lblAraTedarikciler
            this.lblAraTedarikciler.Name = "lblAraTedarikciler";
            this.lblAraTedarikciler.Location = new System.Drawing.Point(8, 10);
            this.lblAraTedarikciler.Size = new System.Drawing.Size(50, 23);
            this.lblAraTedarikciler.Text = "Ara:";
            // txtAraTedarikciler
            this.txtAraTedarikciler.Name = "txtAraTedarikciler";
            this.txtAraTedarikciler.Location = new System.Drawing.Point(64, 7);
            this.txtAraTedarikciler.Size = new System.Drawing.Size(320, 25);
            this.txtAraTedarikciler.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraTedarikciler.Controls.Add(this.lblAraTedarikciler);
            this.pnlAraTedarikciler.Controls.Add(this.txtAraTedarikciler);
            // pnlTedarikciler
            this.pnlTedarikciler.Name = "pnlTedarikciler";
            this.pnlTedarikciler.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTedarikciler.AutoScroll = true;
            this.pnlTedarikciler.Size = new System.Drawing.Size(340, 570);
            // lbl_FirmaAdi_Tedarikciler
            this.lbl_FirmaAdi_Tedarikciler.Name = "lbl_FirmaAdi_Tedarikciler";
            this.lbl_FirmaAdi_Tedarikciler.Location = new System.Drawing.Point(12, 17);
            this.lbl_FirmaAdi_Tedarikciler.Size = new System.Drawing.Size(105, 23);
            this.lbl_FirmaAdi_Tedarikciler.TabIndex = 0;
            this.lbl_FirmaAdi_Tedarikciler.Text = "Firma adı";
            // txtTedarikciler_FirmaAdi
            this.txtTedarikciler_FirmaAdi.Name = "txtTedarikciler_FirmaAdi";
            this.txtTedarikciler_FirmaAdi.MaxLength = 120;
            this.txtTedarikciler_FirmaAdi.Location = new System.Drawing.Point(124, 14);
            this.txtTedarikciler_FirmaAdi.Size = new System.Drawing.Size(200, 25);
            this.txtTedarikciler_FirmaAdi.TabIndex = 1;
            // lbl_YetkiliKisi_Tedarikciler
            this.lbl_YetkiliKisi_Tedarikciler.Name = "lbl_YetkiliKisi_Tedarikciler";
            this.lbl_YetkiliKisi_Tedarikciler.Location = new System.Drawing.Point(12, 53);
            this.lbl_YetkiliKisi_Tedarikciler.Size = new System.Drawing.Size(105, 23);
            this.lbl_YetkiliKisi_Tedarikciler.TabIndex = 0;
            this.lbl_YetkiliKisi_Tedarikciler.Text = "Yetkili kişi";
            // txtTedarikciler_YetkiliKisi
            this.txtTedarikciler_YetkiliKisi.Name = "txtTedarikciler_YetkiliKisi";
            this.txtTedarikciler_YetkiliKisi.MaxLength = 80;
            this.txtTedarikciler_YetkiliKisi.Location = new System.Drawing.Point(124, 50);
            this.txtTedarikciler_YetkiliKisi.Size = new System.Drawing.Size(200, 25);
            this.txtTedarikciler_YetkiliKisi.TabIndex = 2;
            // lbl_Telefon_Tedarikciler
            this.lbl_Telefon_Tedarikciler.Name = "lbl_Telefon_Tedarikciler";
            this.lbl_Telefon_Tedarikciler.Location = new System.Drawing.Point(12, 89);
            this.lbl_Telefon_Tedarikciler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Telefon_Tedarikciler.TabIndex = 0;
            this.lbl_Telefon_Tedarikciler.Text = "Telefon";
            // txtTedarikciler_Telefon
            this.txtTedarikciler_Telefon.Name = "txtTedarikciler_Telefon";
            this.txtTedarikciler_Telefon.MaxLength = 20;
            this.txtTedarikciler_Telefon.Location = new System.Drawing.Point(124, 86);
            this.txtTedarikciler_Telefon.Size = new System.Drawing.Size(200, 25);
            this.txtTedarikciler_Telefon.TabIndex = 3;
            // lbl_Email_Tedarikciler
            this.lbl_Email_Tedarikciler.Name = "lbl_Email_Tedarikciler";
            this.lbl_Email_Tedarikciler.Location = new System.Drawing.Point(12, 125);
            this.lbl_Email_Tedarikciler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Email_Tedarikciler.TabIndex = 0;
            this.lbl_Email_Tedarikciler.Text = "E-posta";
            // txtTedarikciler_Email
            this.txtTedarikciler_Email.Name = "txtTedarikciler_Email";
            this.txtTedarikciler_Email.MaxLength = 120;
            this.txtTedarikciler_Email.Location = new System.Drawing.Point(124, 122);
            this.txtTedarikciler_Email.Size = new System.Drawing.Size(200, 25);
            this.txtTedarikciler_Email.TabIndex = 4;
            // lbl_Sehir_Tedarikciler
            this.lbl_Sehir_Tedarikciler.Name = "lbl_Sehir_Tedarikciler";
            this.lbl_Sehir_Tedarikciler.Location = new System.Drawing.Point(12, 161);
            this.lbl_Sehir_Tedarikciler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Sehir_Tedarikciler.TabIndex = 0;
            this.lbl_Sehir_Tedarikciler.Text = "Şehir";
            // txtTedarikciler_Sehir
            this.txtTedarikciler_Sehir.Name = "txtTedarikciler_Sehir";
            this.txtTedarikciler_Sehir.MaxLength = 50;
            this.txtTedarikciler_Sehir.Location = new System.Drawing.Point(124, 158);
            this.txtTedarikciler_Sehir.Size = new System.Drawing.Size(200, 25);
            this.txtTedarikciler_Sehir.TabIndex = 5;
            // btnTedarikciler_Ekle
            this.btnTedarikciler_Ekle.Name = "btnTedarikciler_Ekle";
            this.btnTedarikciler_Ekle.Location = new System.Drawing.Point(12, 204);
            this.btnTedarikciler_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnTedarikciler_Ekle.TabIndex = 10;
            this.btnTedarikciler_Ekle.Text = "Ekle";
            this.btnTedarikciler_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnTedarikciler_Ekle.UseVisualStyleBackColor = false;
            this.btnTedarikciler_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnTedarikciler_Guncelle
            this.btnTedarikciler_Guncelle.Name = "btnTedarikciler_Guncelle";
            this.btnTedarikciler_Guncelle.Location = new System.Drawing.Point(12, 246);
            this.btnTedarikciler_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnTedarikciler_Guncelle.TabIndex = 11;
            this.btnTedarikciler_Guncelle.Text = "Seçileni Güncelle";
            this.btnTedarikciler_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnTedarikciler_Guncelle.UseVisualStyleBackColor = false;
            this.btnTedarikciler_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnTedarikciler_Sil
            this.btnTedarikciler_Sil.Name = "btnTedarikciler_Sil";
            this.btnTedarikciler_Sil.Location = new System.Drawing.Point(12, 288);
            this.btnTedarikciler_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnTedarikciler_Sil.TabIndex = 12;
            this.btnTedarikciler_Sil.Text = "Seçileni Sil";
            this.btnTedarikciler_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnTedarikciler_Sil.UseVisualStyleBackColor = false;
            this.btnTedarikciler_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnTedarikciler_Temizle
            this.btnTedarikciler_Temizle.Name = "btnTedarikciler_Temizle";
            this.btnTedarikciler_Temizle.Location = new System.Drawing.Point(12, 330);
            this.btnTedarikciler_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnTedarikciler_Temizle.TabIndex = 13;
            this.btnTedarikciler_Temizle.Text = "Temizle";
            this.btnTedarikciler_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnTedarikciler_Temizle.UseVisualStyleBackColor = false;
            this.btnTedarikciler_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlTedarikciler.Controls.Add(this.lbl_FirmaAdi_Tedarikciler);
            this.pnlTedarikciler.Controls.Add(this.txtTedarikciler_FirmaAdi);
            this.pnlTedarikciler.Controls.Add(this.lbl_YetkiliKisi_Tedarikciler);
            this.pnlTedarikciler.Controls.Add(this.txtTedarikciler_YetkiliKisi);
            this.pnlTedarikciler.Controls.Add(this.lbl_Telefon_Tedarikciler);
            this.pnlTedarikciler.Controls.Add(this.txtTedarikciler_Telefon);
            this.pnlTedarikciler.Controls.Add(this.lbl_Email_Tedarikciler);
            this.pnlTedarikciler.Controls.Add(this.txtTedarikciler_Email);
            this.pnlTedarikciler.Controls.Add(this.lbl_Sehir_Tedarikciler);
            this.pnlTedarikciler.Controls.Add(this.txtTedarikciler_Sehir);
            this.pnlTedarikciler.Controls.Add(this.btnTedarikciler_Ekle);
            this.pnlTedarikciler.Controls.Add(this.btnTedarikciler_Guncelle);
            this.pnlTedarikciler.Controls.Add(this.btnTedarikciler_Sil);
            this.pnlTedarikciler.Controls.Add(this.btnTedarikciler_Temizle);
            this.tabTedarikciler.Controls.Add(this.dgvTedarikciler);
            this.tabTedarikciler.Controls.Add(this.pnlAraTedarikciler);
            this.tabTedarikciler.Controls.Add(this.pnlTedarikciler);
            // tabMusteriler
            this.tabMusteriler.Name = "tabMusteriler";
            this.tabMusteriler.Text = "Müşteriler";
            this.tabMusteriler.UseVisualStyleBackColor = true;
            this.tabMusteriler.Location = new System.Drawing.Point(4, 26);
            this.tabMusteriler.Size = new System.Drawing.Size(1092, 570);
            this.tabMusteriler.TabIndex = 7;
            // dgvMusteriler
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.MultiSelect = false;
            this.dgvMusteriler.RowHeadersVisible = false;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvMusteriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvMusteriler.ColumnHeadersHeight = 29;
            this.dgvMusteriler.TabIndex = 20;
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraMusteriler
            this.pnlAraMusteriler.Name = "pnlAraMusteriler";
            this.pnlAraMusteriler.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraMusteriler.Size = new System.Drawing.Size(750, 40);
            // lblAraMusteriler
            this.lblAraMusteriler.Name = "lblAraMusteriler";
            this.lblAraMusteriler.Location = new System.Drawing.Point(8, 10);
            this.lblAraMusteriler.Size = new System.Drawing.Size(50, 23);
            this.lblAraMusteriler.Text = "Ara:";
            // txtAraMusteriler
            this.txtAraMusteriler.Name = "txtAraMusteriler";
            this.txtAraMusteriler.Location = new System.Drawing.Point(64, 7);
            this.txtAraMusteriler.Size = new System.Drawing.Size(320, 25);
            this.txtAraMusteriler.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraMusteriler.Controls.Add(this.lblAraMusteriler);
            this.pnlAraMusteriler.Controls.Add(this.txtAraMusteriler);
            // pnlMusteriler
            this.pnlMusteriler.Name = "pnlMusteriler";
            this.pnlMusteriler.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMusteriler.AutoScroll = true;
            this.pnlMusteriler.Size = new System.Drawing.Size(340, 570);
            // lbl_AdSoyad_Musteriler
            this.lbl_AdSoyad_Musteriler.Name = "lbl_AdSoyad_Musteriler";
            this.lbl_AdSoyad_Musteriler.Location = new System.Drawing.Point(12, 17);
            this.lbl_AdSoyad_Musteriler.Size = new System.Drawing.Size(105, 23);
            this.lbl_AdSoyad_Musteriler.TabIndex = 0;
            this.lbl_AdSoyad_Musteriler.Text = "Ad soyad";
            // txtMusteriler_AdSoyad
            this.txtMusteriler_AdSoyad.Name = "txtMusteriler_AdSoyad";
            this.txtMusteriler_AdSoyad.MaxLength = 100;
            this.txtMusteriler_AdSoyad.Location = new System.Drawing.Point(124, 14);
            this.txtMusteriler_AdSoyad.Size = new System.Drawing.Size(200, 25);
            this.txtMusteriler_AdSoyad.TabIndex = 1;
            // lbl_Telefon_Musteriler
            this.lbl_Telefon_Musteriler.Name = "lbl_Telefon_Musteriler";
            this.lbl_Telefon_Musteriler.Location = new System.Drawing.Point(12, 53);
            this.lbl_Telefon_Musteriler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Telefon_Musteriler.TabIndex = 0;
            this.lbl_Telefon_Musteriler.Text = "Telefon";
            // txtMusteriler_Telefon
            this.txtMusteriler_Telefon.Name = "txtMusteriler_Telefon";
            this.txtMusteriler_Telefon.MaxLength = 20;
            this.txtMusteriler_Telefon.Location = new System.Drawing.Point(124, 50);
            this.txtMusteriler_Telefon.Size = new System.Drawing.Size(200, 25);
            this.txtMusteriler_Telefon.TabIndex = 2;
            // lbl_Email_Musteriler
            this.lbl_Email_Musteriler.Name = "lbl_Email_Musteriler";
            this.lbl_Email_Musteriler.Location = new System.Drawing.Point(12, 89);
            this.lbl_Email_Musteriler.Size = new System.Drawing.Size(105, 23);
            this.lbl_Email_Musteriler.TabIndex = 0;
            this.lbl_Email_Musteriler.Text = "E-posta";
            // txtMusteriler_Email
            this.txtMusteriler_Email.Name = "txtMusteriler_Email";
            this.txtMusteriler_Email.MaxLength = 120;
            this.txtMusteriler_Email.Location = new System.Drawing.Point(124, 86);
            this.txtMusteriler_Email.Size = new System.Drawing.Size(200, 25);
            this.txtMusteriler_Email.TabIndex = 3;
            // lbl_KayitTarihi_Musteriler
            this.lbl_KayitTarihi_Musteriler.Name = "lbl_KayitTarihi_Musteriler";
            this.lbl_KayitTarihi_Musteriler.Location = new System.Drawing.Point(12, 125);
            this.lbl_KayitTarihi_Musteriler.Size = new System.Drawing.Size(105, 23);
            this.lbl_KayitTarihi_Musteriler.TabIndex = 0;
            this.lbl_KayitTarihi_Musteriler.Text = "Kayıt tarihi";
            // dtpMusteriler_KayitTarihi
            this.dtpMusteriler_KayitTarihi.Name = "dtpMusteriler_KayitTarihi";
            this.dtpMusteriler_KayitTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMusteriler_KayitTarihi.CustomFormat = "dd.MM.yyyy";
            this.dtpMusteriler_KayitTarihi.Location = new System.Drawing.Point(124, 122);
            this.dtpMusteriler_KayitTarihi.Size = new System.Drawing.Size(200, 25);
            this.dtpMusteriler_KayitTarihi.TabIndex = 4;
            // btnMusteriler_Ekle
            this.btnMusteriler_Ekle.Name = "btnMusteriler_Ekle";
            this.btnMusteriler_Ekle.Location = new System.Drawing.Point(12, 168);
            this.btnMusteriler_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnMusteriler_Ekle.TabIndex = 10;
            this.btnMusteriler_Ekle.Text = "Ekle";
            this.btnMusteriler_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnMusteriler_Ekle.UseVisualStyleBackColor = false;
            this.btnMusteriler_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnMusteriler_Guncelle
            this.btnMusteriler_Guncelle.Name = "btnMusteriler_Guncelle";
            this.btnMusteriler_Guncelle.Location = new System.Drawing.Point(12, 210);
            this.btnMusteriler_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnMusteriler_Guncelle.TabIndex = 11;
            this.btnMusteriler_Guncelle.Text = "Seçileni Güncelle";
            this.btnMusteriler_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnMusteriler_Guncelle.UseVisualStyleBackColor = false;
            this.btnMusteriler_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnMusteriler_Sil
            this.btnMusteriler_Sil.Name = "btnMusteriler_Sil";
            this.btnMusteriler_Sil.Location = new System.Drawing.Point(12, 252);
            this.btnMusteriler_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnMusteriler_Sil.TabIndex = 12;
            this.btnMusteriler_Sil.Text = "Seçileni Sil";
            this.btnMusteriler_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnMusteriler_Sil.UseVisualStyleBackColor = false;
            this.btnMusteriler_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnMusteriler_Temizle
            this.btnMusteriler_Temizle.Name = "btnMusteriler_Temizle";
            this.btnMusteriler_Temizle.Location = new System.Drawing.Point(12, 294);
            this.btnMusteriler_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnMusteriler_Temizle.TabIndex = 13;
            this.btnMusteriler_Temizle.Text = "Temizle";
            this.btnMusteriler_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnMusteriler_Temizle.UseVisualStyleBackColor = false;
            this.btnMusteriler_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlMusteriler.Controls.Add(this.lbl_AdSoyad_Musteriler);
            this.pnlMusteriler.Controls.Add(this.txtMusteriler_AdSoyad);
            this.pnlMusteriler.Controls.Add(this.lbl_Telefon_Musteriler);
            this.pnlMusteriler.Controls.Add(this.txtMusteriler_Telefon);
            this.pnlMusteriler.Controls.Add(this.lbl_Email_Musteriler);
            this.pnlMusteriler.Controls.Add(this.txtMusteriler_Email);
            this.pnlMusteriler.Controls.Add(this.lbl_KayitTarihi_Musteriler);
            this.pnlMusteriler.Controls.Add(this.dtpMusteriler_KayitTarihi);
            this.pnlMusteriler.Controls.Add(this.btnMusteriler_Ekle);
            this.pnlMusteriler.Controls.Add(this.btnMusteriler_Guncelle);
            this.pnlMusteriler.Controls.Add(this.btnMusteriler_Sil);
            this.pnlMusteriler.Controls.Add(this.btnMusteriler_Temizle);
            this.tabMusteriler.Controls.Add(this.dgvMusteriler);
            this.tabMusteriler.Controls.Add(this.pnlAraMusteriler);
            this.tabMusteriler.Controls.Add(this.pnlMusteriler);
            // tabSatislar
            this.tabSatislar.Name = "tabSatislar";
            this.tabSatislar.Text = "Satışlar";
            this.tabSatislar.UseVisualStyleBackColor = true;
            this.tabSatislar.Location = new System.Drawing.Point(4, 26);
            this.tabSatislar.Size = new System.Drawing.Size(1092, 570);
            this.tabSatislar.TabIndex = 8;
            // dgvSatislar
            this.dgvSatislar.Name = "dgvSatislar";
            this.dgvSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSatislar.ReadOnly = true;
            this.dgvSatislar.AllowUserToAddRows = false;
            this.dgvSatislar.AllowUserToDeleteRows = false;
            this.dgvSatislar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatislar.MultiSelect = false;
            this.dgvSatislar.RowHeadersVisible = false;
            this.dgvSatislar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvSatislar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatislar.ColumnHeadersHeight = 29;
            this.dgvSatislar.TabIndex = 20;
            this.dgvSatislar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraSatislar
            this.pnlAraSatislar.Name = "pnlAraSatislar";
            this.pnlAraSatislar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraSatislar.Size = new System.Drawing.Size(750, 40);
            // lblAraSatislar
            this.lblAraSatislar.Name = "lblAraSatislar";
            this.lblAraSatislar.Location = new System.Drawing.Point(8, 10);
            this.lblAraSatislar.Size = new System.Drawing.Size(50, 23);
            this.lblAraSatislar.Text = "Ara:";
            // txtAraSatislar
            this.txtAraSatislar.Name = "txtAraSatislar";
            this.txtAraSatislar.Location = new System.Drawing.Point(64, 7);
            this.txtAraSatislar.Size = new System.Drawing.Size(320, 25);
            this.txtAraSatislar.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraSatislar.Controls.Add(this.lblAraSatislar);
            this.pnlAraSatislar.Controls.Add(this.txtAraSatislar);
            // pnlSatislar
            this.pnlSatislar.Name = "pnlSatislar";
            this.pnlSatislar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSatislar.AutoScroll = true;
            this.pnlSatislar.Size = new System.Drawing.Size(340, 570);
            // lbl_MusteriID_Satislar
            this.lbl_MusteriID_Satislar.Name = "lbl_MusteriID_Satislar";
            this.lbl_MusteriID_Satislar.Location = new System.Drawing.Point(12, 17);
            this.lbl_MusteriID_Satislar.Size = new System.Drawing.Size(105, 23);
            this.lbl_MusteriID_Satislar.TabIndex = 0;
            this.lbl_MusteriID_Satislar.Text = "Müşteri";
            // cmbSatislar_MusteriID
            this.cmbSatislar_MusteriID.Name = "cmbSatislar_MusteriID";
            this.cmbSatislar_MusteriID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatislar_MusteriID.Location = new System.Drawing.Point(124, 14);
            this.cmbSatislar_MusteriID.Size = new System.Drawing.Size(200, 25);
            this.cmbSatislar_MusteriID.TabIndex = 1;
            // lbl_SatisTarihi_Satislar
            this.lbl_SatisTarihi_Satislar.Name = "lbl_SatisTarihi_Satislar";
            this.lbl_SatisTarihi_Satislar.Location = new System.Drawing.Point(12, 53);
            this.lbl_SatisTarihi_Satislar.Size = new System.Drawing.Size(105, 23);
            this.lbl_SatisTarihi_Satislar.TabIndex = 0;
            this.lbl_SatisTarihi_Satislar.Text = "Satış tarihi";
            // dtpSatislar_SatisTarihi
            this.dtpSatislar_SatisTarihi.Name = "dtpSatislar_SatisTarihi";
            this.dtpSatislar_SatisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSatislar_SatisTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpSatislar_SatisTarihi.Location = new System.Drawing.Point(124, 50);
            this.dtpSatislar_SatisTarihi.Size = new System.Drawing.Size(200, 25);
            this.dtpSatislar_SatisTarihi.TabIndex = 2;
            // lbl_OdemeTipi_Satislar
            this.lbl_OdemeTipi_Satislar.Name = "lbl_OdemeTipi_Satislar";
            this.lbl_OdemeTipi_Satislar.Location = new System.Drawing.Point(12, 89);
            this.lbl_OdemeTipi_Satislar.Size = new System.Drawing.Size(105, 23);
            this.lbl_OdemeTipi_Satislar.TabIndex = 0;
            this.lbl_OdemeTipi_Satislar.Text = "Ödeme tipi";
            // cmbSatislar_OdemeTipi
            this.cmbSatislar_OdemeTipi.Name = "cmbSatislar_OdemeTipi";
            this.cmbSatislar_OdemeTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatislar_OdemeTipi.Items.AddRange(new object[] { "Nakit", "Kredi Karti", "Banka Karti" });
            this.cmbSatislar_OdemeTipi.Location = new System.Drawing.Point(124, 86);
            this.cmbSatislar_OdemeTipi.Size = new System.Drawing.Size(200, 25);
            this.cmbSatislar_OdemeTipi.TabIndex = 3;
            // lbl_KasiyerAdi_Satislar
            this.lbl_KasiyerAdi_Satislar.Name = "lbl_KasiyerAdi_Satislar";
            this.lbl_KasiyerAdi_Satislar.Location = new System.Drawing.Point(12, 125);
            this.lbl_KasiyerAdi_Satislar.Size = new System.Drawing.Size(105, 23);
            this.lbl_KasiyerAdi_Satislar.TabIndex = 0;
            this.lbl_KasiyerAdi_Satislar.Text = "Kasiyer";
            // txtSatislar_KasiyerAdi
            this.txtSatislar_KasiyerAdi.Name = "txtSatislar_KasiyerAdi";
            this.txtSatislar_KasiyerAdi.MaxLength = 80;
            this.txtSatislar_KasiyerAdi.Location = new System.Drawing.Point(124, 122);
            this.txtSatislar_KasiyerAdi.Size = new System.Drawing.Size(200, 25);
            this.txtSatislar_KasiyerAdi.TabIndex = 4;
            // btnSatislar_Ekle
            this.btnSatislar_Ekle.Name = "btnSatislar_Ekle";
            this.btnSatislar_Ekle.Location = new System.Drawing.Point(12, 168);
            this.btnSatislar_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnSatislar_Ekle.TabIndex = 10;
            this.btnSatislar_Ekle.Text = "Ekle";
            this.btnSatislar_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnSatislar_Ekle.UseVisualStyleBackColor = false;
            this.btnSatislar_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnSatislar_Guncelle
            this.btnSatislar_Guncelle.Name = "btnSatislar_Guncelle";
            this.btnSatislar_Guncelle.Location = new System.Drawing.Point(12, 210);
            this.btnSatislar_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnSatislar_Guncelle.TabIndex = 11;
            this.btnSatislar_Guncelle.Text = "Seçileni Güncelle";
            this.btnSatislar_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnSatislar_Guncelle.UseVisualStyleBackColor = false;
            this.btnSatislar_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnSatislar_Sil
            this.btnSatislar_Sil.Name = "btnSatislar_Sil";
            this.btnSatislar_Sil.Location = new System.Drawing.Point(12, 252);
            this.btnSatislar_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnSatislar_Sil.TabIndex = 12;
            this.btnSatislar_Sil.Text = "Seçileni Sil";
            this.btnSatislar_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnSatislar_Sil.UseVisualStyleBackColor = false;
            this.btnSatislar_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnSatislar_Temizle
            this.btnSatislar_Temizle.Name = "btnSatislar_Temizle";
            this.btnSatislar_Temizle.Location = new System.Drawing.Point(12, 294);
            this.btnSatislar_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnSatislar_Temizle.TabIndex = 13;
            this.btnSatislar_Temizle.Text = "Temizle";
            this.btnSatislar_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnSatislar_Temizle.UseVisualStyleBackColor = false;
            this.btnSatislar_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlSatislar.Controls.Add(this.lbl_MusteriID_Satislar);
            this.pnlSatislar.Controls.Add(this.cmbSatislar_MusteriID);
            this.pnlSatislar.Controls.Add(this.lbl_SatisTarihi_Satislar);
            this.pnlSatislar.Controls.Add(this.dtpSatislar_SatisTarihi);
            this.pnlSatislar.Controls.Add(this.lbl_OdemeTipi_Satislar);
            this.pnlSatislar.Controls.Add(this.cmbSatislar_OdemeTipi);
            this.pnlSatislar.Controls.Add(this.lbl_KasiyerAdi_Satislar);
            this.pnlSatislar.Controls.Add(this.txtSatislar_KasiyerAdi);
            this.pnlSatislar.Controls.Add(this.btnSatislar_Ekle);
            this.pnlSatislar.Controls.Add(this.btnSatislar_Guncelle);
            this.pnlSatislar.Controls.Add(this.btnSatislar_Sil);
            this.pnlSatislar.Controls.Add(this.btnSatislar_Temizle);
            this.tabSatislar.Controls.Add(this.dgvSatislar);
            this.tabSatislar.Controls.Add(this.pnlAraSatislar);
            this.tabSatislar.Controls.Add(this.pnlSatislar);
            // tabSatisDetaylari
            this.tabSatisDetaylari.Name = "tabSatisDetaylari";
            this.tabSatisDetaylari.Text = "Satış Detayları";
            this.tabSatisDetaylari.UseVisualStyleBackColor = true;
            this.tabSatisDetaylari.Location = new System.Drawing.Point(4, 26);
            this.tabSatisDetaylari.Size = new System.Drawing.Size(1092, 570);
            this.tabSatisDetaylari.TabIndex = 9;
            // dgvSatisDetaylari
            this.dgvSatisDetaylari.Name = "dgvSatisDetaylari";
            this.dgvSatisDetaylari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSatisDetaylari.ReadOnly = true;
            this.dgvSatisDetaylari.AllowUserToAddRows = false;
            this.dgvSatisDetaylari.AllowUserToDeleteRows = false;
            this.dgvSatisDetaylari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatisDetaylari.MultiSelect = false;
            this.dgvSatisDetaylari.RowHeadersVisible = false;
            this.dgvSatisDetaylari.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvSatisDetaylari.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatisDetaylari.ColumnHeadersHeight = 29;
            this.dgvSatisDetaylari.TabIndex = 20;
            this.dgvSatisDetaylari.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraSatisDetaylari
            this.pnlAraSatisDetaylari.Name = "pnlAraSatisDetaylari";
            this.pnlAraSatisDetaylari.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraSatisDetaylari.Size = new System.Drawing.Size(750, 40);
            // lblAraSatisDetaylari
            this.lblAraSatisDetaylari.Name = "lblAraSatisDetaylari";
            this.lblAraSatisDetaylari.Location = new System.Drawing.Point(8, 10);
            this.lblAraSatisDetaylari.Size = new System.Drawing.Size(50, 23);
            this.lblAraSatisDetaylari.Text = "Ara:";
            // txtAraSatisDetaylari
            this.txtAraSatisDetaylari.Name = "txtAraSatisDetaylari";
            this.txtAraSatisDetaylari.Location = new System.Drawing.Point(64, 7);
            this.txtAraSatisDetaylari.Size = new System.Drawing.Size(320, 25);
            this.txtAraSatisDetaylari.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraSatisDetaylari.Controls.Add(this.lblAraSatisDetaylari);
            this.pnlAraSatisDetaylari.Controls.Add(this.txtAraSatisDetaylari);
            // pnlSatisDetaylari
            this.pnlSatisDetaylari.Name = "pnlSatisDetaylari";
            this.pnlSatisDetaylari.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSatisDetaylari.AutoScroll = true;
            this.pnlSatisDetaylari.Size = new System.Drawing.Size(340, 570);
            // lbl_SatisID_SatisDetaylari
            this.lbl_SatisID_SatisDetaylari.Name = "lbl_SatisID_SatisDetaylari";
            this.lbl_SatisID_SatisDetaylari.Location = new System.Drawing.Point(12, 17);
            this.lbl_SatisID_SatisDetaylari.Size = new System.Drawing.Size(105, 23);
            this.lbl_SatisID_SatisDetaylari.TabIndex = 0;
            this.lbl_SatisID_SatisDetaylari.Text = "Satış no";
            // cmbSatisDetaylari_SatisID
            this.cmbSatisDetaylari_SatisID.Name = "cmbSatisDetaylari_SatisID";
            this.cmbSatisDetaylari_SatisID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatisDetaylari_SatisID.Location = new System.Drawing.Point(124, 14);
            this.cmbSatisDetaylari_SatisID.Size = new System.Drawing.Size(200, 25);
            this.cmbSatisDetaylari_SatisID.TabIndex = 1;
            // lbl_UrunID_SatisDetaylari
            this.lbl_UrunID_SatisDetaylari.Name = "lbl_UrunID_SatisDetaylari";
            this.lbl_UrunID_SatisDetaylari.Location = new System.Drawing.Point(12, 53);
            this.lbl_UrunID_SatisDetaylari.Size = new System.Drawing.Size(105, 23);
            this.lbl_UrunID_SatisDetaylari.TabIndex = 0;
            this.lbl_UrunID_SatisDetaylari.Text = "Ürün";
            // cmbSatisDetaylari_UrunID
            this.cmbSatisDetaylari_UrunID.Name = "cmbSatisDetaylari_UrunID";
            this.cmbSatisDetaylari_UrunID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSatisDetaylari_UrunID.Location = new System.Drawing.Point(124, 50);
            this.cmbSatisDetaylari_UrunID.Size = new System.Drawing.Size(200, 25);
            this.cmbSatisDetaylari_UrunID.TabIndex = 2;
            // lbl_Adet_SatisDetaylari
            this.lbl_Adet_SatisDetaylari.Name = "lbl_Adet_SatisDetaylari";
            this.lbl_Adet_SatisDetaylari.Location = new System.Drawing.Point(12, 89);
            this.lbl_Adet_SatisDetaylari.Size = new System.Drawing.Size(105, 23);
            this.lbl_Adet_SatisDetaylari.TabIndex = 0;
            this.lbl_Adet_SatisDetaylari.Text = "Adet";
            // numSatisDetaylari_Adet
            this.numSatisDetaylari_Adet.Name = "numSatisDetaylari_Adet";
            this.numSatisDetaylari_Adet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSatisDetaylari_Adet.Location = new System.Drawing.Point(124, 86);
            this.numSatisDetaylari_Adet.Size = new System.Drawing.Size(200, 25);
            this.numSatisDetaylari_Adet.TabIndex = 3;
            // lbl_BirimFiyat_SatisDetaylari
            this.lbl_BirimFiyat_SatisDetaylari.Name = "lbl_BirimFiyat_SatisDetaylari";
            this.lbl_BirimFiyat_SatisDetaylari.Location = new System.Drawing.Point(12, 125);
            this.lbl_BirimFiyat_SatisDetaylari.Size = new System.Drawing.Size(105, 23);
            this.lbl_BirimFiyat_SatisDetaylari.TabIndex = 0;
            this.lbl_BirimFiyat_SatisDetaylari.Text = "Birim fiyat";
            // numSatisDetaylari_BirimFiyat
            this.numSatisDetaylari_BirimFiyat.Name = "numSatisDetaylari_BirimFiyat";
            this.numSatisDetaylari_BirimFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSatisDetaylari_BirimFiyat.DecimalPlaces = 2;
            this.numSatisDetaylari_BirimFiyat.Location = new System.Drawing.Point(124, 122);
            this.numSatisDetaylari_BirimFiyat.Size = new System.Drawing.Size(200, 25);
            this.numSatisDetaylari_BirimFiyat.TabIndex = 4;
            // btnSatisDetaylari_Ekle
            this.btnSatisDetaylari_Ekle.Name = "btnSatisDetaylari_Ekle";
            this.btnSatisDetaylari_Ekle.Location = new System.Drawing.Point(12, 168);
            this.btnSatisDetaylari_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnSatisDetaylari_Ekle.TabIndex = 10;
            this.btnSatisDetaylari_Ekle.Text = "Ekle";
            this.btnSatisDetaylari_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnSatisDetaylari_Ekle.UseVisualStyleBackColor = false;
            this.btnSatisDetaylari_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnSatisDetaylari_Guncelle
            this.btnSatisDetaylari_Guncelle.Name = "btnSatisDetaylari_Guncelle";
            this.btnSatisDetaylari_Guncelle.Location = new System.Drawing.Point(12, 210);
            this.btnSatisDetaylari_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnSatisDetaylari_Guncelle.TabIndex = 11;
            this.btnSatisDetaylari_Guncelle.Text = "Seçileni Güncelle";
            this.btnSatisDetaylari_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnSatisDetaylari_Guncelle.UseVisualStyleBackColor = false;
            this.btnSatisDetaylari_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnSatisDetaylari_Sil
            this.btnSatisDetaylari_Sil.Name = "btnSatisDetaylari_Sil";
            this.btnSatisDetaylari_Sil.Location = new System.Drawing.Point(12, 252);
            this.btnSatisDetaylari_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnSatisDetaylari_Sil.TabIndex = 12;
            this.btnSatisDetaylari_Sil.Text = "Seçileni Sil";
            this.btnSatisDetaylari_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnSatisDetaylari_Sil.UseVisualStyleBackColor = false;
            this.btnSatisDetaylari_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnSatisDetaylari_Temizle
            this.btnSatisDetaylari_Temizle.Name = "btnSatisDetaylari_Temizle";
            this.btnSatisDetaylari_Temizle.Location = new System.Drawing.Point(12, 294);
            this.btnSatisDetaylari_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnSatisDetaylari_Temizle.TabIndex = 13;
            this.btnSatisDetaylari_Temizle.Text = "Temizle";
            this.btnSatisDetaylari_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnSatisDetaylari_Temizle.UseVisualStyleBackColor = false;
            this.btnSatisDetaylari_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlSatisDetaylari.Controls.Add(this.lbl_SatisID_SatisDetaylari);
            this.pnlSatisDetaylari.Controls.Add(this.cmbSatisDetaylari_SatisID);
            this.pnlSatisDetaylari.Controls.Add(this.lbl_UrunID_SatisDetaylari);
            this.pnlSatisDetaylari.Controls.Add(this.cmbSatisDetaylari_UrunID);
            this.pnlSatisDetaylari.Controls.Add(this.lbl_Adet_SatisDetaylari);
            this.pnlSatisDetaylari.Controls.Add(this.numSatisDetaylari_Adet);
            this.pnlSatisDetaylari.Controls.Add(this.lbl_BirimFiyat_SatisDetaylari);
            this.pnlSatisDetaylari.Controls.Add(this.numSatisDetaylari_BirimFiyat);
            this.pnlSatisDetaylari.Controls.Add(this.btnSatisDetaylari_Ekle);
            this.pnlSatisDetaylari.Controls.Add(this.btnSatisDetaylari_Guncelle);
            this.pnlSatisDetaylari.Controls.Add(this.btnSatisDetaylari_Sil);
            this.pnlSatisDetaylari.Controls.Add(this.btnSatisDetaylari_Temizle);
            this.tabSatisDetaylari.Controls.Add(this.dgvSatisDetaylari);
            this.tabSatisDetaylari.Controls.Add(this.pnlAraSatisDetaylari);
            this.tabSatisDetaylari.Controls.Add(this.pnlSatisDetaylari);
            // tabStokHareketLog
            this.tabStokHareketLog.Name = "tabStokHareketLog";
            this.tabStokHareketLog.Text = "Stok Hareketleri";
            this.tabStokHareketLog.UseVisualStyleBackColor = true;
            this.tabStokHareketLog.Location = new System.Drawing.Point(4, 26);
            this.tabStokHareketLog.Size = new System.Drawing.Size(1092, 570);
            this.tabStokHareketLog.TabIndex = 10;
            // dgvStokHareketLog
            this.dgvStokHareketLog.Name = "dgvStokHareketLog";
            this.dgvStokHareketLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStokHareketLog.ReadOnly = true;
            this.dgvStokHareketLog.AllowUserToAddRows = false;
            this.dgvStokHareketLog.AllowUserToDeleteRows = false;
            this.dgvStokHareketLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStokHareketLog.MultiSelect = false;
            this.dgvStokHareketLog.RowHeadersVisible = false;
            this.dgvStokHareketLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvStokHareketLog.BackgroundColor = System.Drawing.Color.White;
            this.dgvStokHareketLog.ColumnHeadersHeight = 29;
            this.dgvStokHareketLog.TabIndex = 20;
            this.dgvStokHareketLog.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // pnlAraStokHareketLog
            this.pnlAraStokHareketLog.Name = "pnlAraStokHareketLog";
            this.pnlAraStokHareketLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraStokHareketLog.Size = new System.Drawing.Size(750, 40);
            // lblAraStokHareketLog
            this.lblAraStokHareketLog.Name = "lblAraStokHareketLog";
            this.lblAraStokHareketLog.Location = new System.Drawing.Point(8, 10);
            this.lblAraStokHareketLog.Size = new System.Drawing.Size(50, 23);
            this.lblAraStokHareketLog.Text = "Ara:";
            // txtAraStokHareketLog
            this.txtAraStokHareketLog.Name = "txtAraStokHareketLog";
            this.txtAraStokHareketLog.Location = new System.Drawing.Point(64, 7);
            this.txtAraStokHareketLog.Size = new System.Drawing.Size(320, 25);
            this.txtAraStokHareketLog.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            this.pnlAraStokHareketLog.Controls.Add(this.lblAraStokHareketLog);
            this.pnlAraStokHareketLog.Controls.Add(this.txtAraStokHareketLog);
            // pnlStokHareketLog
            this.pnlStokHareketLog.Name = "pnlStokHareketLog";
            this.pnlStokHareketLog.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStokHareketLog.AutoScroll = true;
            this.pnlStokHareketLog.Size = new System.Drawing.Size(340, 570);
            // lbl_UrunID_StokHareketLog
            this.lbl_UrunID_StokHareketLog.Name = "lbl_UrunID_StokHareketLog";
            this.lbl_UrunID_StokHareketLog.Location = new System.Drawing.Point(12, 17);
            this.lbl_UrunID_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_UrunID_StokHareketLog.TabIndex = 0;
            this.lbl_UrunID_StokHareketLog.Text = "Ürün";
            // cmbStokHareketLog_UrunID
            this.cmbStokHareketLog_UrunID.Name = "cmbStokHareketLog_UrunID";
            this.cmbStokHareketLog_UrunID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStokHareketLog_UrunID.Location = new System.Drawing.Point(124, 14);
            this.cmbStokHareketLog_UrunID.Size = new System.Drawing.Size(200, 25);
            this.cmbStokHareketLog_UrunID.TabIndex = 1;
            // lbl_EskiStok_StokHareketLog
            this.lbl_EskiStok_StokHareketLog.Name = "lbl_EskiStok_StokHareketLog";
            this.lbl_EskiStok_StokHareketLog.Location = new System.Drawing.Point(12, 53);
            this.lbl_EskiStok_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_EskiStok_StokHareketLog.TabIndex = 0;
            this.lbl_EskiStok_StokHareketLog.Text = "Eski stok";
            // numStokHareketLog_EskiStok
            this.numStokHareketLog_EskiStok.Name = "numStokHareketLog_EskiStok";
            this.numStokHareketLog_EskiStok.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numStokHareketLog_EskiStok.Location = new System.Drawing.Point(124, 50);
            this.numStokHareketLog_EskiStok.Size = new System.Drawing.Size(200, 25);
            this.numStokHareketLog_EskiStok.TabIndex = 2;
            // lbl_YeniStok_StokHareketLog
            this.lbl_YeniStok_StokHareketLog.Name = "lbl_YeniStok_StokHareketLog";
            this.lbl_YeniStok_StokHareketLog.Location = new System.Drawing.Point(12, 89);
            this.lbl_YeniStok_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_YeniStok_StokHareketLog.TabIndex = 0;
            this.lbl_YeniStok_StokHareketLog.Text = "Yeni stok";
            // numStokHareketLog_YeniStok
            this.numStokHareketLog_YeniStok.Name = "numStokHareketLog_YeniStok";
            this.numStokHareketLog_YeniStok.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numStokHareketLog_YeniStok.Location = new System.Drawing.Point(124, 86);
            this.numStokHareketLog_YeniStok.Size = new System.Drawing.Size(200, 25);
            this.numStokHareketLog_YeniStok.TabIndex = 3;
            // lbl_HareketTipi_StokHareketLog
            this.lbl_HareketTipi_StokHareketLog.Name = "lbl_HareketTipi_StokHareketLog";
            this.lbl_HareketTipi_StokHareketLog.Location = new System.Drawing.Point(12, 125);
            this.lbl_HareketTipi_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_HareketTipi_StokHareketLog.TabIndex = 0;
            this.lbl_HareketTipi_StokHareketLog.Text = "Hareket tipi";
            // txtStokHareketLog_HareketTipi
            this.txtStokHareketLog_HareketTipi.Name = "txtStokHareketLog_HareketTipi";
            this.txtStokHareketLog_HareketTipi.MaxLength = 30;
            this.txtStokHareketLog_HareketTipi.Location = new System.Drawing.Point(124, 122);
            this.txtStokHareketLog_HareketTipi.Size = new System.Drawing.Size(200, 25);
            this.txtStokHareketLog_HareketTipi.TabIndex = 4;
            // lbl_Adet_StokHareketLog
            this.lbl_Adet_StokHareketLog.Name = "lbl_Adet_StokHareketLog";
            this.lbl_Adet_StokHareketLog.Location = new System.Drawing.Point(12, 161);
            this.lbl_Adet_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_Adet_StokHareketLog.TabIndex = 0;
            this.lbl_Adet_StokHareketLog.Text = "Adet";
            // numStokHareketLog_Adet
            this.numStokHareketLog_Adet.Name = "numStokHareketLog_Adet";
            this.numStokHareketLog_Adet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numStokHareketLog_Adet.Location = new System.Drawing.Point(124, 158);
            this.numStokHareketLog_Adet.Size = new System.Drawing.Size(200, 25);
            this.numStokHareketLog_Adet.TabIndex = 5;
            // lbl_Tarih_StokHareketLog
            this.lbl_Tarih_StokHareketLog.Name = "lbl_Tarih_StokHareketLog";
            this.lbl_Tarih_StokHareketLog.Location = new System.Drawing.Point(12, 197);
            this.lbl_Tarih_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_Tarih_StokHareketLog.TabIndex = 0;
            this.lbl_Tarih_StokHareketLog.Text = "Tarih";
            // dtpStokHareketLog_Tarih
            this.dtpStokHareketLog_Tarih.Name = "dtpStokHareketLog_Tarih";
            this.dtpStokHareketLog_Tarih.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStokHareketLog_Tarih.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpStokHareketLog_Tarih.Location = new System.Drawing.Point(124, 194);
            this.dtpStokHareketLog_Tarih.Size = new System.Drawing.Size(200, 25);
            this.dtpStokHareketLog_Tarih.TabIndex = 6;
            // lbl_Aciklama_StokHareketLog
            this.lbl_Aciklama_StokHareketLog.Name = "lbl_Aciklama_StokHareketLog";
            this.lbl_Aciklama_StokHareketLog.Location = new System.Drawing.Point(12, 233);
            this.lbl_Aciklama_StokHareketLog.Size = new System.Drawing.Size(105, 23);
            this.lbl_Aciklama_StokHareketLog.TabIndex = 0;
            this.lbl_Aciklama_StokHareketLog.Text = "Açıklama";
            // txtStokHareketLog_Aciklama
            this.txtStokHareketLog_Aciklama.Name = "txtStokHareketLog_Aciklama";
            this.txtStokHareketLog_Aciklama.MaxLength = 200;
            this.txtStokHareketLog_Aciklama.Location = new System.Drawing.Point(124, 230);
            this.txtStokHareketLog_Aciklama.Size = new System.Drawing.Size(200, 25);
            this.txtStokHareketLog_Aciklama.TabIndex = 7;
            // btnStokHareketLog_Ekle
            this.btnStokHareketLog_Ekle.Name = "btnStokHareketLog_Ekle";
            this.btnStokHareketLog_Ekle.Location = new System.Drawing.Point(12, 276);
            this.btnStokHareketLog_Ekle.Size = new System.Drawing.Size(312, 36);
            this.btnStokHareketLog_Ekle.TabIndex = 10;
            this.btnStokHareketLog_Ekle.Text = "Ekle";
            this.btnStokHareketLog_Ekle.BackColor = System.Drawing.Color.Gold;
            this.btnStokHareketLog_Ekle.UseVisualStyleBackColor = false;
            this.btnStokHareketLog_Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // btnStokHareketLog_Guncelle
            this.btnStokHareketLog_Guncelle.Name = "btnStokHareketLog_Guncelle";
            this.btnStokHareketLog_Guncelle.Location = new System.Drawing.Point(12, 318);
            this.btnStokHareketLog_Guncelle.Size = new System.Drawing.Size(312, 36);
            this.btnStokHareketLog_Guncelle.TabIndex = 11;
            this.btnStokHareketLog_Guncelle.Text = "Seçileni Güncelle";
            this.btnStokHareketLog_Guncelle.BackColor = System.Drawing.Color.Gold;
            this.btnStokHareketLog_Guncelle.UseVisualStyleBackColor = false;
            this.btnStokHareketLog_Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // btnStokHareketLog_Sil
            this.btnStokHareketLog_Sil.Name = "btnStokHareketLog_Sil";
            this.btnStokHareketLog_Sil.Location = new System.Drawing.Point(12, 360);
            this.btnStokHareketLog_Sil.Size = new System.Drawing.Size(312, 36);
            this.btnStokHareketLog_Sil.TabIndex = 12;
            this.btnStokHareketLog_Sil.Text = "Seçileni Sil";
            this.btnStokHareketLog_Sil.BackColor = System.Drawing.Color.Gold;
            this.btnStokHareketLog_Sil.UseVisualStyleBackColor = false;
            this.btnStokHareketLog_Sil.Click += new System.EventHandler(this.btnSil_Click);
            // btnStokHareketLog_Temizle
            this.btnStokHareketLog_Temizle.Name = "btnStokHareketLog_Temizle";
            this.btnStokHareketLog_Temizle.Location = new System.Drawing.Point(12, 402);
            this.btnStokHareketLog_Temizle.Size = new System.Drawing.Size(312, 36);
            this.btnStokHareketLog_Temizle.TabIndex = 13;
            this.btnStokHareketLog_Temizle.Text = "Temizle";
            this.btnStokHareketLog_Temizle.BackColor = System.Drawing.Color.Gold;
            this.btnStokHareketLog_Temizle.UseVisualStyleBackColor = false;
            this.btnStokHareketLog_Temizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.pnlStokHareketLog.Controls.Add(this.lbl_UrunID_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.cmbStokHareketLog_UrunID);
            this.pnlStokHareketLog.Controls.Add(this.lbl_EskiStok_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.numStokHareketLog_EskiStok);
            this.pnlStokHareketLog.Controls.Add(this.lbl_YeniStok_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.numStokHareketLog_YeniStok);
            this.pnlStokHareketLog.Controls.Add(this.lbl_HareketTipi_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.txtStokHareketLog_HareketTipi);
            this.pnlStokHareketLog.Controls.Add(this.lbl_Adet_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.numStokHareketLog_Adet);
            this.pnlStokHareketLog.Controls.Add(this.lbl_Tarih_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.dtpStokHareketLog_Tarih);
            this.pnlStokHareketLog.Controls.Add(this.lbl_Aciklama_StokHareketLog);
            this.pnlStokHareketLog.Controls.Add(this.txtStokHareketLog_Aciklama);
            this.pnlStokHareketLog.Controls.Add(this.btnStokHareketLog_Ekle);
            this.pnlStokHareketLog.Controls.Add(this.btnStokHareketLog_Guncelle);
            this.pnlStokHareketLog.Controls.Add(this.btnStokHareketLog_Sil);
            this.pnlStokHareketLog.Controls.Add(this.btnStokHareketLog_Temizle);
            this.tabStokHareketLog.Controls.Add(this.dgvStokHareketLog);
            this.tabStokHareketLog.Controls.Add(this.pnlAraStokHareketLog);
            this.tabStokHareketLog.Controls.Add(this.pnlStokHareketLog);
            // tabSekmeler
            this.tabSekmeler.Name = "tabSekmeler";
            this.tabSekmeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSekmeler.SelectedIndex = 0;
            this.tabSekmeler.Location = new System.Drawing.Point(0, 50);
            this.tabSekmeler.Size = new System.Drawing.Size(1100, 600);
            this.tabSekmeler.TabIndex = 0;
            this.tabSekmeler.Controls.Add(this.tabSatis);
            this.tabSekmeler.Controls.Add(this.tabMal);
            this.tabSekmeler.Controls.Add(this.tabRapor);
            this.tabSekmeler.Controls.Add(this.tabUrunler);
            this.tabSekmeler.Controls.Add(this.tabKategoriler);
            this.tabSekmeler.Controls.Add(this.tabMarkalar);
            this.tabSekmeler.Controls.Add(this.tabTedarikciler);
            this.tabSekmeler.Controls.Add(this.tabMusteriler);
            this.tabSekmeler.Controls.Add(this.tabSatislar);
            this.tabSekmeler.Controls.Add(this.tabSatisDetaylari);
            this.tabSekmeler.Controls.Add(this.tabStokHareketLog);
            this.tabSekmeler.SelectedIndexChanged += new System.EventHandler(this.tabSekmeler_SelectedIndexChanged);
            // lblDurum
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDurum.Size = new System.Drawing.Size(1100, 28);
            this.lblDurum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblBaslik
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Size = new System.Drawing.Size(1100, 50);
            this.lblBaslik.BackColor = System.Drawing.Color.Gold;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBaslik.Text = "ŞOK MARKET OTOMASYONU";
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tabSekmeler);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Şok Market Otomasyonu";
            this.Shown += new System.EventHandler(this.Form1_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatis_Adet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMalGecmis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMalSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMal_Adet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMal_Maliyet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUrunler_BirimFiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUrunler_StokMiktari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarkalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisDetaylari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatisDetaylari_Adet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatisDetaylari_BirimFiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokHareketLog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStokHareketLog_EskiStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStokHareketLog_YeniStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStokHareketLog_Adet)).EndInit();
            this.tabSekmeler.ResumeLayout(false);
            this.tabSekmeler.PerformLayout();
            this.tabSatis.ResumeLayout(false);
            this.tabSatis.PerformLayout();
            this.pnlSatis.ResumeLayout(false);
            this.pnlSatis.PerformLayout();
            this.tabMal.ResumeLayout(false);
            this.tabMal.PerformLayout();
            this.pnlMal.ResumeLayout(false);
            this.pnlMal.PerformLayout();
            this.tabRapor.ResumeLayout(false);
            this.tabRapor.PerformLayout();
            this.pnlRapor.ResumeLayout(false);
            this.pnlRapor.PerformLayout();
            this.tabUrunler.ResumeLayout(false);
            this.tabUrunler.PerformLayout();
            this.pnlUrunler.ResumeLayout(false);
            this.pnlUrunler.PerformLayout();
            this.pnlAraUrunler.ResumeLayout(false);
            this.pnlAraUrunler.PerformLayout();
            this.tabKategoriler.ResumeLayout(false);
            this.tabKategoriler.PerformLayout();
            this.pnlKategoriler.ResumeLayout(false);
            this.pnlKategoriler.PerformLayout();
            this.pnlAraKategoriler.ResumeLayout(false);
            this.pnlAraKategoriler.PerformLayout();
            this.tabMarkalar.ResumeLayout(false);
            this.tabMarkalar.PerformLayout();
            this.pnlMarkalar.ResumeLayout(false);
            this.pnlMarkalar.PerformLayout();
            this.pnlAraMarkalar.ResumeLayout(false);
            this.pnlAraMarkalar.PerformLayout();
            this.tabTedarikciler.ResumeLayout(false);
            this.tabTedarikciler.PerformLayout();
            this.pnlTedarikciler.ResumeLayout(false);
            this.pnlTedarikciler.PerformLayout();
            this.pnlAraTedarikciler.ResumeLayout(false);
            this.pnlAraTedarikciler.PerformLayout();
            this.tabMusteriler.ResumeLayout(false);
            this.tabMusteriler.PerformLayout();
            this.pnlMusteriler.ResumeLayout(false);
            this.pnlMusteriler.PerformLayout();
            this.pnlAraMusteriler.ResumeLayout(false);
            this.pnlAraMusteriler.PerformLayout();
            this.tabSatislar.ResumeLayout(false);
            this.tabSatislar.PerformLayout();
            this.pnlSatislar.ResumeLayout(false);
            this.pnlSatislar.PerformLayout();
            this.pnlAraSatislar.ResumeLayout(false);
            this.pnlAraSatislar.PerformLayout();
            this.tabSatisDetaylari.ResumeLayout(false);
            this.tabSatisDetaylari.PerformLayout();
            this.pnlSatisDetaylari.ResumeLayout(false);
            this.pnlSatisDetaylari.PerformLayout();
            this.pnlAraSatisDetaylari.ResumeLayout(false);
            this.pnlAraSatisDetaylari.PerformLayout();
            this.tabStokHareketLog.ResumeLayout(false);
            this.tabStokHareketLog.PerformLayout();
            this.pnlStokHareketLog.ResumeLayout(false);
            this.pnlStokHareketLog.PerformLayout();
            this.pnlAraStokHareketLog.ResumeLayout(false);
            this.pnlAraStokHareketLog.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabPage tabSatis;
        private System.Windows.Forms.DataGridView dgvSepet;
        private System.Windows.Forms.Panel pnlSatis;
        private System.Windows.Forms.Label lbl_Musteri_Satis;
        private System.Windows.Forms.ComboBox cmbSatis_Musteri;
        private System.Windows.Forms.Label lbl_Odeme_Satis;
        private System.Windows.Forms.ComboBox cmbSatis_Odeme;
        private System.Windows.Forms.Label lbl_Kasiyer_Satis;
        private System.Windows.Forms.TextBox txtSatis_Kasiyer;
        private System.Windows.Forms.Label lbl_Urun_Satis;
        private System.Windows.Forms.ComboBox cmbSatis_Urun;
        private System.Windows.Forms.Label lbl_Adet_Satis;
        private System.Windows.Forms.NumericUpDown numSatis_Adet;
        private System.Windows.Forms.Button btnSepeteEkle;
        private System.Windows.Forms.Button btnSepettenCikar;
        private System.Windows.Forms.Button btnSatisiTamamla;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.TabPage tabMal;
        private System.Windows.Forms.DataGridView dgvMalGecmis;
        private System.Windows.Forms.Label lblMalToplam;
        private System.Windows.Forms.DataGridView dgvMalSepet;
        private System.Windows.Forms.Panel pnlMal;
        private System.Windows.Forms.Label lbl_Tedarikci_Mal;
        private System.Windows.Forms.ComboBox cmbMal_Tedarikci;
        private System.Windows.Forms.Label lbl_Urun_Mal;
        private System.Windows.Forms.ComboBox cmbMal_Urun;
        private System.Windows.Forms.Label lbl_Adet_Mal;
        private System.Windows.Forms.NumericUpDown numMal_Adet;
        private System.Windows.Forms.Label lbl_Maliyet_Mal;
        private System.Windows.Forms.NumericUpDown numMal_Maliyet;
        private System.Windows.Forms.Label lbl_Aciklama_Mal;
        private System.Windows.Forms.TextBox txtMal_Aciklama;
        private System.Windows.Forms.Button btnMalEkle;
        private System.Windows.Forms.Button btnMalCikar;
        private System.Windows.Forms.Button btnMalKaydet;
        private System.Windows.Forms.Button btnMalIptal;
        private System.Windows.Forms.TabPage tabRapor;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Panel pnlRapor;
        private System.Windows.Forms.Label lbl_Tur_Rapor;
        private System.Windows.Forms.ComboBox cmbRapor_Tur;
        private System.Windows.Forms.Button btnRaporCsv;
        private System.Windows.Forms.TabPage tabUrunler;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Panel pnlAraUrunler;
        private System.Windows.Forms.Label lblAraUrunler;
        private System.Windows.Forms.TextBox txtAraUrunler;
        private System.Windows.Forms.Panel pnlUrunler;
        private System.Windows.Forms.Label lbl_UrunAdi_Urunler;
        private System.Windows.Forms.TextBox txtUrunler_UrunAdi;
        private System.Windows.Forms.Label lbl_Barkod_Urunler;
        private System.Windows.Forms.TextBox txtUrunler_Barkod;
        private System.Windows.Forms.Label lbl_KategoriID_Urunler;
        private System.Windows.Forms.ComboBox cmbUrunler_KategoriID;
        private System.Windows.Forms.Label lbl_MarkaID_Urunler;
        private System.Windows.Forms.ComboBox cmbUrunler_MarkaID;
        private System.Windows.Forms.Label lbl_TedarikciID_Urunler;
        private System.Windows.Forms.ComboBox cmbUrunler_TedarikciID;
        private System.Windows.Forms.Label lbl_BirimFiyat_Urunler;
        private System.Windows.Forms.NumericUpDown numUrunler_BirimFiyat;
        private System.Windows.Forms.Label lbl_StokMiktari_Urunler;
        private System.Windows.Forms.NumericUpDown numUrunler_StokMiktari;
        private System.Windows.Forms.Label lbl_AktifMi_Urunler;
        private System.Windows.Forms.CheckBox chkUrunler_AktifMi;
        private System.Windows.Forms.Button btnUrunler_Ekle;
        private System.Windows.Forms.Button btnUrunler_Guncelle;
        private System.Windows.Forms.Button btnUrunler_Sil;
        private System.Windows.Forms.Button btnUrunler_Temizle;
        private System.Windows.Forms.TabPage tabKategoriler;
        private System.Windows.Forms.DataGridView dgvKategoriler;
        private System.Windows.Forms.Panel pnlAraKategoriler;
        private System.Windows.Forms.Label lblAraKategoriler;
        private System.Windows.Forms.TextBox txtAraKategoriler;
        private System.Windows.Forms.Panel pnlKategoriler;
        private System.Windows.Forms.Label lbl_KategoriAdi_Kategoriler;
        private System.Windows.Forms.TextBox txtKategoriler_KategoriAdi;
        private System.Windows.Forms.Label lbl_Aciklama_Kategoriler;
        private System.Windows.Forms.TextBox txtKategoriler_Aciklama;
        private System.Windows.Forms.Button btnKategoriler_Ekle;
        private System.Windows.Forms.Button btnKategoriler_Guncelle;
        private System.Windows.Forms.Button btnKategoriler_Sil;
        private System.Windows.Forms.Button btnKategoriler_Temizle;
        private System.Windows.Forms.TabPage tabMarkalar;
        private System.Windows.Forms.DataGridView dgvMarkalar;
        private System.Windows.Forms.Panel pnlAraMarkalar;
        private System.Windows.Forms.Label lblAraMarkalar;
        private System.Windows.Forms.TextBox txtAraMarkalar;
        private System.Windows.Forms.Panel pnlMarkalar;
        private System.Windows.Forms.Label lbl_MarkaAdi_Markalar;
        private System.Windows.Forms.TextBox txtMarkalar_MarkaAdi;
        private System.Windows.Forms.Label lbl_Ulke_Markalar;
        private System.Windows.Forms.TextBox txtMarkalar_Ulke;
        private System.Windows.Forms.Button btnMarkalar_Ekle;
        private System.Windows.Forms.Button btnMarkalar_Guncelle;
        private System.Windows.Forms.Button btnMarkalar_Sil;
        private System.Windows.Forms.Button btnMarkalar_Temizle;
        private System.Windows.Forms.TabPage tabTedarikciler;
        private System.Windows.Forms.DataGridView dgvTedarikciler;
        private System.Windows.Forms.Panel pnlAraTedarikciler;
        private System.Windows.Forms.Label lblAraTedarikciler;
        private System.Windows.Forms.TextBox txtAraTedarikciler;
        private System.Windows.Forms.Panel pnlTedarikciler;
        private System.Windows.Forms.Label lbl_FirmaAdi_Tedarikciler;
        private System.Windows.Forms.TextBox txtTedarikciler_FirmaAdi;
        private System.Windows.Forms.Label lbl_YetkiliKisi_Tedarikciler;
        private System.Windows.Forms.TextBox txtTedarikciler_YetkiliKisi;
        private System.Windows.Forms.Label lbl_Telefon_Tedarikciler;
        private System.Windows.Forms.TextBox txtTedarikciler_Telefon;
        private System.Windows.Forms.Label lbl_Email_Tedarikciler;
        private System.Windows.Forms.TextBox txtTedarikciler_Email;
        private System.Windows.Forms.Label lbl_Sehir_Tedarikciler;
        private System.Windows.Forms.TextBox txtTedarikciler_Sehir;
        private System.Windows.Forms.Button btnTedarikciler_Ekle;
        private System.Windows.Forms.Button btnTedarikciler_Guncelle;
        private System.Windows.Forms.Button btnTedarikciler_Sil;
        private System.Windows.Forms.Button btnTedarikciler_Temizle;
        private System.Windows.Forms.TabPage tabMusteriler;
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.Panel pnlAraMusteriler;
        private System.Windows.Forms.Label lblAraMusteriler;
        private System.Windows.Forms.TextBox txtAraMusteriler;
        private System.Windows.Forms.Panel pnlMusteriler;
        private System.Windows.Forms.Label lbl_AdSoyad_Musteriler;
        private System.Windows.Forms.TextBox txtMusteriler_AdSoyad;
        private System.Windows.Forms.Label lbl_Telefon_Musteriler;
        private System.Windows.Forms.TextBox txtMusteriler_Telefon;
        private System.Windows.Forms.Label lbl_Email_Musteriler;
        private System.Windows.Forms.TextBox txtMusteriler_Email;
        private System.Windows.Forms.Label lbl_KayitTarihi_Musteriler;
        private System.Windows.Forms.DateTimePicker dtpMusteriler_KayitTarihi;
        private System.Windows.Forms.Button btnMusteriler_Ekle;
        private System.Windows.Forms.Button btnMusteriler_Guncelle;
        private System.Windows.Forms.Button btnMusteriler_Sil;
        private System.Windows.Forms.Button btnMusteriler_Temizle;
        private System.Windows.Forms.TabPage tabSatislar;
        private System.Windows.Forms.DataGridView dgvSatislar;
        private System.Windows.Forms.Panel pnlAraSatislar;
        private System.Windows.Forms.Label lblAraSatislar;
        private System.Windows.Forms.TextBox txtAraSatislar;
        private System.Windows.Forms.Panel pnlSatislar;
        private System.Windows.Forms.Label lbl_MusteriID_Satislar;
        private System.Windows.Forms.ComboBox cmbSatislar_MusteriID;
        private System.Windows.Forms.Label lbl_SatisTarihi_Satislar;
        private System.Windows.Forms.DateTimePicker dtpSatislar_SatisTarihi;
        private System.Windows.Forms.Label lbl_OdemeTipi_Satislar;
        private System.Windows.Forms.ComboBox cmbSatislar_OdemeTipi;
        private System.Windows.Forms.Label lbl_KasiyerAdi_Satislar;
        private System.Windows.Forms.TextBox txtSatislar_KasiyerAdi;
        private System.Windows.Forms.Button btnSatislar_Ekle;
        private System.Windows.Forms.Button btnSatislar_Guncelle;
        private System.Windows.Forms.Button btnSatislar_Sil;
        private System.Windows.Forms.Button btnSatislar_Temizle;
        private System.Windows.Forms.TabPage tabSatisDetaylari;
        private System.Windows.Forms.DataGridView dgvSatisDetaylari;
        private System.Windows.Forms.Panel pnlAraSatisDetaylari;
        private System.Windows.Forms.Label lblAraSatisDetaylari;
        private System.Windows.Forms.TextBox txtAraSatisDetaylari;
        private System.Windows.Forms.Panel pnlSatisDetaylari;
        private System.Windows.Forms.Label lbl_SatisID_SatisDetaylari;
        private System.Windows.Forms.ComboBox cmbSatisDetaylari_SatisID;
        private System.Windows.Forms.Label lbl_UrunID_SatisDetaylari;
        private System.Windows.Forms.ComboBox cmbSatisDetaylari_UrunID;
        private System.Windows.Forms.Label lbl_Adet_SatisDetaylari;
        private System.Windows.Forms.NumericUpDown numSatisDetaylari_Adet;
        private System.Windows.Forms.Label lbl_BirimFiyat_SatisDetaylari;
        private System.Windows.Forms.NumericUpDown numSatisDetaylari_BirimFiyat;
        private System.Windows.Forms.Button btnSatisDetaylari_Ekle;
        private System.Windows.Forms.Button btnSatisDetaylari_Guncelle;
        private System.Windows.Forms.Button btnSatisDetaylari_Sil;
        private System.Windows.Forms.Button btnSatisDetaylari_Temizle;
        private System.Windows.Forms.TabPage tabStokHareketLog;
        private System.Windows.Forms.DataGridView dgvStokHareketLog;
        private System.Windows.Forms.Panel pnlAraStokHareketLog;
        private System.Windows.Forms.Label lblAraStokHareketLog;
        private System.Windows.Forms.TextBox txtAraStokHareketLog;
        private System.Windows.Forms.Panel pnlStokHareketLog;
        private System.Windows.Forms.Label lbl_UrunID_StokHareketLog;
        private System.Windows.Forms.ComboBox cmbStokHareketLog_UrunID;
        private System.Windows.Forms.Label lbl_EskiStok_StokHareketLog;
        private System.Windows.Forms.NumericUpDown numStokHareketLog_EskiStok;
        private System.Windows.Forms.Label lbl_YeniStok_StokHareketLog;
        private System.Windows.Forms.NumericUpDown numStokHareketLog_YeniStok;
        private System.Windows.Forms.Label lbl_HareketTipi_StokHareketLog;
        private System.Windows.Forms.TextBox txtStokHareketLog_HareketTipi;
        private System.Windows.Forms.Label lbl_Adet_StokHareketLog;
        private System.Windows.Forms.NumericUpDown numStokHareketLog_Adet;
        private System.Windows.Forms.Label lbl_Tarih_StokHareketLog;
        private System.Windows.Forms.DateTimePicker dtpStokHareketLog_Tarih;
        private System.Windows.Forms.Label lbl_Aciklama_StokHareketLog;
        private System.Windows.Forms.TextBox txtStokHareketLog_Aciklama;
        private System.Windows.Forms.Button btnStokHareketLog_Ekle;
        private System.Windows.Forms.Button btnStokHareketLog_Guncelle;
        private System.Windows.Forms.Button btnStokHareketLog_Sil;
        private System.Windows.Forms.Button btnStokHareketLog_Temizle;
        private System.Windows.Forms.TabControl tabSekmeler;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblBaslik;
    }
}