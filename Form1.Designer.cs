namespace finalOdevi
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnOgrenciListele = new System.Windows.Forms.Button();
            this.btnDersListele = new System.Windows.Forms.Button();
            this.btnDersListeleADO = new System.Windows.Forms.Button();
            this.btnNotListele = new System.Windows.Forms.Button();
            this.btnBirlestir = new System.Windows.Forms.Button();
            this.btnKulupListele = new System.Windows.Forms.Button();
            this.btnOgrenciDetay = new System.Windows.Forms.Button();
            this.btnSoru11 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOgrenciID = new System.Windows.Forms.TextBox();
            this.txtOgrenciFoto = new System.Windows.Forms.TextBox();
            this.txtOgrenciAd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtOgrenciSoyad = new System.Windows.Forms.TextBox();
            this.cmbKulup = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnNIleBiten = new System.Windows.Forms.Button();
            this.btnAWileBaslayan = new System.Windows.Forms.Button();
            this.btnIlkUc = new System.Windows.Forms.Button();
            this.btnSoyadaGoreSirala = new System.Windows.Forms.Button();
            this.btnAdaGoreSirala = new System.Windows.Forms.Button();
            this.btnSeciliOgrenci = new System.Windows.Forms.Button();
            this.btnOrtalamaUstu = new System.Windows.Forms.Button();
            this.btnOrtalama = new System.Windows.Forms.Button();
            this.btnToplam = new System.Windows.Forms.Button();
            this.btnDurumAnaliz = new System.Windows.Forms.Button();
            this.btnGecilen = new System.Windows.Forms.Button();
            this.btnKalinan = new System.Windows.Forms.Button();
            this.btnSpEkle = new System.Windows.Forms.Button();
            this.txtOgrenciID2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSinav3 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSinav1 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSinav2 = new System.Windows.Forms.TextBox();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnSpKarne = new System.Windows.Forms.Button();
            this.btnDersAnaliz = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txtNotID = new System.Windows.Forms.TextBox();
            this.btnSpGuncelle = new System.Windows.Forms.Button();
            this.btnTopluSil = new System.Windows.Forms.Button();
            this.btnGenelOrt = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnGelismisAra = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbFiltreDurum = new System.Windows.Forms.ComboBox();
            this.txtMaxOrt = new System.Windows.Forms.TextBox();
            this.txtMinOrt = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.btnKulupAnaliz = new System.Windows.Forms.Button();
            this.backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
            this.btnZayifListe = new System.Windows.Forms.Button();
            this.btnDtoOzet = new System.Windows.Forms.Button();
            this.btnTransaction = new System.Windows.Forms.Button();
            this.btnTopluGuncelle = new System.Windows.Forms.Button();
            this.btnCokTabloluIslem = new System.Windows.Forms.Button();
            this.btnSpTransaction = new System.Windows.Forms.Button();
            this.txtFotoYolu = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFotoGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(31, 1);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1881, 328);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // btnOgrenciListele
            // 
            this.btnOgrenciListele.Location = new System.Drawing.Point(1248, 911);
            this.btnOgrenciListele.Name = "btnOgrenciListele";
            this.btnOgrenciListele.Size = new System.Drawing.Size(206, 32);
            this.btnOgrenciListele.TabIndex = 1;
            this.btnOgrenciListele.Text = "Öğrenci Listele (EF)";
            this.btnOgrenciListele.UseVisualStyleBackColor = true;
            this.btnOgrenciListele.Click += new System.EventHandler(this.btnOgrenciListele_Click);
            // 
            // btnDersListele
            // 
            this.btnDersListele.Location = new System.Drawing.Point(1474, 911);
            this.btnDersListele.Name = "btnDersListele";
            this.btnDersListele.Size = new System.Drawing.Size(206, 32);
            this.btnDersListele.TabIndex = 2;
            this.btnDersListele.Text = "Ders Listele (EF)";
            this.btnDersListele.UseVisualStyleBackColor = true;
            this.btnDersListele.Click += new System.EventHandler(this.btnDersListele_Click);
            // 
            // btnDersListeleADO
            // 
            this.btnDersListeleADO.Location = new System.Drawing.Point(1700, 911);
            this.btnDersListeleADO.Name = "btnDersListeleADO";
            this.btnDersListeleADO.Size = new System.Drawing.Size(206, 32);
            this.btnDersListeleADO.TabIndex = 3;
            this.btnDersListeleADO.Text = "Ders Listele (ADO.NET)";
            this.btnDersListeleADO.UseVisualStyleBackColor = true;
            this.btnDersListeleADO.Click += new System.EventHandler(this.btnDersListeleADO_Click);
            // 
            // btnNotListele
            // 
            this.btnNotListele.Location = new System.Drawing.Point(17, 911);
            this.btnNotListele.Name = "btnNotListele";
            this.btnNotListele.Size = new System.Drawing.Size(160, 33);
            this.btnNotListele.TabIndex = 4;
            this.btnNotListele.Text = "Notları Listele ";
            this.btnNotListele.UseVisualStyleBackColor = true;
            this.btnNotListele.Click += new System.EventHandler(this.btnNotListele_Click);
            // 
            // btnBirlestir
            // 
            this.btnBirlestir.Location = new System.Drawing.Point(228, 911);
            this.btnBirlestir.Name = "btnBirlestir";
            this.btnBirlestir.Size = new System.Drawing.Size(159, 33);
            this.btnBirlestir.TabIndex = 5;
            this.btnBirlestir.Text = "Ad Soyad Birleştir";
            this.btnBirlestir.UseVisualStyleBackColor = true;
            this.btnBirlestir.Click += new System.EventHandler(this.btnBirlestir_Click);
            // 
            // btnKulupListele
            // 
            this.btnKulupListele.Location = new System.Drawing.Point(448, 911);
            this.btnKulupListele.Name = "btnKulupListele";
            this.btnKulupListele.Size = new System.Drawing.Size(173, 33);
            this.btnKulupListele.TabIndex = 6;
            this.btnKulupListele.Text = "Öğrenci Kulüp Listesi";
            this.btnKulupListele.UseVisualStyleBackColor = true;
            this.btnKulupListele.Click += new System.EventHandler(this.btnKulupListele_Click);
            // 
            // btnOgrenciDetay
            // 
            this.btnOgrenciDetay.Location = new System.Drawing.Point(918, 911);
            this.btnOgrenciDetay.Name = "btnOgrenciDetay";
            this.btnOgrenciDetay.Size = new System.Drawing.Size(221, 33);
            this.btnOgrenciDetay.TabIndex = 7;
            this.btnOgrenciDetay.Text = "Seçili Öğrencinin Tüm Notları";
            this.btnOgrenciDetay.UseVisualStyleBackColor = true;
            this.btnOgrenciDetay.Click += new System.EventHandler(this.btnOgrenciDetay_Click);
            // 
            // btnSoru11
            // 
            this.btnSoru11.Location = new System.Drawing.Point(677, 911);
            this.btnSoru11.Name = "btnSoru11";
            this.btnSoru11.Size = new System.Drawing.Size(183, 33);
            this.btnSoru11.TabIndex = 8;
            this.btnSoru11.Text = "Tabloları Birleştir Listele";
            this.btnSoru11.UseVisualStyleBackColor = true;
            this.btnSoru11.Click += new System.EventHandler(this.btnSoru11_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 828);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Öğrenci ID girin:";
            // 
            // txtOgrenciID
            // 
            this.txtOgrenciID.Location = new System.Drawing.Point(123, 825);
            this.txtOgrenciID.Name = "txtOgrenciID";
            this.txtOgrenciID.Size = new System.Drawing.Size(76, 22);
            this.txtOgrenciID.TabIndex = 10;
            // 
            // txtOgrenciFoto
            // 
            this.txtOgrenciFoto.Location = new System.Drawing.Point(1046, 798);
            this.txtOgrenciFoto.Name = "txtOgrenciFoto";
            this.txtOgrenciFoto.Size = new System.Drawing.Size(211, 22);
            this.txtOgrenciFoto.TabIndex = 12;
            // 
            // txtOgrenciAd
            // 
            this.txtOgrenciAd.Location = new System.Drawing.Point(344, 827);
            this.txtOgrenciAd.Name = "txtOgrenciAd";
            this.txtOgrenciAd.Size = new System.Drawing.Size(188, 22);
            this.txtOgrenciAd.TabIndex = 13;
            this.txtOgrenciAd.TextChanged += new System.EventHandler(this.txtOgrenciAd_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(579, 830);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "Öğrenci Soyadı Girin:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(890, 801);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 16);
            this.label4.TabIndex = 16;
            this.label4.Text = "Öğrenci Fotoğraf Linki:";
            // 
            // txtOgrenciSoyad
            // 
            this.txtOgrenciSoyad.Location = new System.Drawing.Point(718, 827);
            this.txtOgrenciSoyad.Name = "txtOgrenciSoyad";
            this.txtOgrenciSoyad.Size = new System.Drawing.Size(131, 22);
            this.txtOgrenciSoyad.TabIndex = 17;
            // 
            // cmbKulup
            // 
            this.cmbKulup.FormattingEnabled = true;
            this.cmbKulup.Location = new System.Drawing.Point(1046, 828);
            this.cmbKulup.Name = "cmbKulup";
            this.cmbKulup.Size = new System.Drawing.Size(211, 24);
            this.cmbKulup.TabIndex = 18;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(890, 831);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 16);
            this.label5.TabIndex = 19;
            this.label5.Text = "Öğrenci Kulübü Seçin:";
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(1352, 816);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(173, 33);
            this.btnEkle.TabIndex = 20;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(1541, 816);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(173, 33);
            this.btnGuncelle.TabIndex = 21;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(1733, 816);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(173, 33);
            this.btnSil.TabIndex = 22;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnNIleBiten
            // 
            this.btnNIleBiten.Location = new System.Drawing.Point(1296, 719);
            this.btnNIleBiten.Name = "btnNIleBiten";
            this.btnNIleBiten.Size = new System.Drawing.Size(196, 33);
            this.btnNIleBiten.TabIndex = 23;
            this.btnNIleBiten.Text = "Adı \'n\' ile Bitenler";
            this.btnNIleBiten.UseVisualStyleBackColor = true;
            this.btnNIleBiten.Click += new System.EventHandler(this.btnNIleBiten_Click);
            // 
            // btnAWileBaslayan
            // 
            this.btnAWileBaslayan.Location = new System.Drawing.Point(1068, 719);
            this.btnAWileBaslayan.Name = "btnAWileBaslayan";
            this.btnAWileBaslayan.Size = new System.Drawing.Size(196, 33);
            this.btnAWileBaslayan.TabIndex = 24;
            this.btnAWileBaslayan.Text = "Adı \'A\' ile Başlayanlar";
            this.btnAWileBaslayan.UseVisualStyleBackColor = true;
            this.btnAWileBaslayan.Click += new System.EventHandler(this.btnAWileBaslayan_Click);
            // 
            // btnIlkUc
            // 
            this.btnIlkUc.Location = new System.Drawing.Point(615, 719);
            this.btnIlkUc.Name = "btnIlkUc";
            this.btnIlkUc.Size = new System.Drawing.Size(173, 33);
            this.btnIlkUc.TabIndex = 25;
            this.btnIlkUc.Text = "İlk 3 Kayıt";
            this.btnIlkUc.UseVisualStyleBackColor = true;
            this.btnIlkUc.Click += new System.EventHandler(this.btnIlkUc_Click);
            // 
            // btnSoyadaGoreSirala
            // 
            this.btnSoyadaGoreSirala.Location = new System.Drawing.Point(365, 719);
            this.btnSoyadaGoreSirala.Name = "btnSoyadaGoreSirala";
            this.btnSoyadaGoreSirala.Size = new System.Drawing.Size(211, 33);
            this.btnSoyadaGoreSirala.TabIndex = 26;
            this.btnSoyadaGoreSirala.Text = "Soyada Göre Sırala [Z-A]";
            this.btnSoyadaGoreSirala.UseVisualStyleBackColor = true;
            this.btnSoyadaGoreSirala.Click += new System.EventHandler(this.btnSoyadaGoreSirala_Click);
            // 
            // btnAdaGoreSirala
            // 
            this.btnAdaGoreSirala.Location = new System.Drawing.Point(122, 719);
            this.btnAdaGoreSirala.Name = "btnAdaGoreSirala";
            this.btnAdaGoreSirala.Size = new System.Drawing.Size(211, 33);
            this.btnAdaGoreSirala.TabIndex = 27;
            this.btnAdaGoreSirala.Text = "Ada Göre Sırala [A-Z]";
            this.btnAdaGoreSirala.UseVisualStyleBackColor = true;
            this.btnAdaGoreSirala.Click += new System.EventHandler(this.btnAdaGoreSirala_Click);
            // 
            // btnSeciliOgrenci
            // 
            this.btnSeciliOgrenci.Location = new System.Drawing.Point(820, 719);
            this.btnSeciliOgrenci.Name = "btnSeciliOgrenci";
            this.btnSeciliOgrenci.Size = new System.Drawing.Size(216, 33);
            this.btnSeciliOgrenci.TabIndex = 28;
            this.btnSeciliOgrenci.Text = "Seçilen Öğrenciyi Getir";
            this.btnSeciliOgrenci.UseVisualStyleBackColor = true;
            this.btnSeciliOgrenci.Click += new System.EventHandler(this.btnSeciliOgrenci_Click);
            // 
            // btnOrtalamaUstu
            // 
            this.btnOrtalamaUstu.Location = new System.Drawing.Point(589, 635);
            this.btnOrtalamaUstu.Name = "btnOrtalamaUstu";
            this.btnOrtalamaUstu.Size = new System.Drawing.Size(211, 33);
            this.btnOrtalamaUstu.TabIndex = 29;
            this.btnOrtalamaUstu.Text = "Ortalama Üstündekiler";
            this.btnOrtalamaUstu.UseVisualStyleBackColor = true;
            this.btnOrtalamaUstu.Click += new System.EventHandler(this.btnOrtalamaUstu_Click);
            // 
            // btnOrtalama
            // 
            this.btnOrtalama.Location = new System.Drawing.Point(353, 635);
            this.btnOrtalama.Name = "btnOrtalama";
            this.btnOrtalama.Size = new System.Drawing.Size(211, 33);
            this.btnOrtalama.TabIndex = 30;
            this.btnOrtalama.Text = "Sınav 1 Ortalaması";
            this.btnOrtalama.UseVisualStyleBackColor = true;
            this.btnOrtalama.Click += new System.EventHandler(this.btnOrtalama_Click);
            // 
            // btnToplam
            // 
            this.btnToplam.Location = new System.Drawing.Point(122, 635);
            this.btnToplam.Name = "btnToplam";
            this.btnToplam.Size = new System.Drawing.Size(211, 33);
            this.btnToplam.TabIndex = 31;
            this.btnToplam.Text = "Sınav 1 Toplamı";
            this.btnToplam.UseVisualStyleBackColor = true;
            this.btnToplam.Click += new System.EventHandler(this.btnToplam_Click);
            // 
            // btnDurumAnaliz
            // 
            this.btnDurumAnaliz.Location = new System.Drawing.Point(825, 635);
            this.btnDurumAnaliz.Name = "btnDurumAnaliz";
            this.btnDurumAnaliz.Size = new System.Drawing.Size(211, 33);
            this.btnDurumAnaliz.TabIndex = 32;
            this.btnDurumAnaliz.Text = "Durum Hesaplama";
            this.btnDurumAnaliz.UseVisualStyleBackColor = true;
            this.btnDurumAnaliz.Click += new System.EventHandler(this.btnDurumAnaliz_Click);
            // 
            // btnGecilen
            // 
            this.btnGecilen.Location = new System.Drawing.Point(1053, 635);
            this.btnGecilen.Name = "btnGecilen";
            this.btnGecilen.Size = new System.Drawing.Size(211, 33);
            this.btnGecilen.TabIndex = 33;
            this.btnGecilen.Text = "Geçilen Dersler";
            this.btnGecilen.UseVisualStyleBackColor = true;
            this.btnGecilen.Click += new System.EventHandler(this.btnGecilen_Click);
            // 
            // btnKalinan
            // 
            this.btnKalinan.Location = new System.Drawing.Point(1281, 635);
            this.btnKalinan.Name = "btnKalinan";
            this.btnKalinan.Size = new System.Drawing.Size(211, 33);
            this.btnKalinan.TabIndex = 34;
            this.btnKalinan.Text = "Kalınan Dersler";
            this.btnKalinan.UseVisualStyleBackColor = true;
            this.btnKalinan.Click += new System.EventHandler(this.btnKalinan_Click);
            // 
            // btnSpEkle
            // 
            this.btnSpEkle.Location = new System.Drawing.Point(1222, 508);
            this.btnSpEkle.Name = "btnSpEkle";
            this.btnSpEkle.Size = new System.Drawing.Size(271, 33);
            this.btnSpEkle.TabIndex = 35;
            this.btnSpEkle.Text = "Not Ekle Ve Tekrar Kaydı Kontrolü";
            this.btnSpEkle.UseVisualStyleBackColor = true;
            this.btnSpEkle.Click += new System.EventHandler(this.btnSpEkle_Click);
            // 
            // txtOgrenciID2
            // 
            this.txtOgrenciID2.Location = new System.Drawing.Point(206, 520);
            this.txtOgrenciID2.Name = "txtOgrenciID2";
            this.txtOgrenciID2.Size = new System.Drawing.Size(100, 22);
            this.txtOgrenciID2.TabIndex = 36;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(124, 523);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 16);
            this.label6.TabIndex = 37;
            this.label6.Text = "Öğrenci ID:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(706, 523);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 16);
            this.label7.TabIndex = 39;
            this.label7.Text = "Sınav 3:";
            // 
            // txtSinav3
            // 
            this.txtSinav3.Location = new System.Drawing.Point(766, 520);
            this.txtSinav3.Name = "txtSinav3";
            this.txtSinav3.Size = new System.Drawing.Size(100, 22);
            this.txtSinav3.TabIndex = 38;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(330, 523);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 16);
            this.label8.TabIndex = 41;
            this.label8.Text = "Sınav 1:";
            // 
            // txtSinav1
            // 
            this.txtSinav1.Location = new System.Drawing.Point(390, 520);
            this.txtSinav1.Name = "txtSinav1";
            this.txtSinav1.Size = new System.Drawing.Size(100, 22);
            this.txtSinav1.TabIndex = 40;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(516, 524);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 16);
            this.label9.TabIndex = 43;
            this.label9.Text = "Sınav 2:";
            // 
            // txtSinav2
            // 
            this.txtSinav2.Location = new System.Drawing.Point(576, 521);
            this.txtSinav2.Name = "txtSinav2";
            this.txtSinav2.Size = new System.Drawing.Size(100, 22);
            this.txtSinav2.TabIndex = 42;
            // 
            // cmbDers
            // 
            this.cmbDers.FormattingEnabled = true;
            this.cmbDers.Location = new System.Drawing.Point(1007, 516);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(183, 24);
            this.cmbDers.TabIndex = 44;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(912, 521);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(76, 16);
            this.label10.TabIndex = 45;
            this.label10.Text = "Ders Seçin:";
            // 
            // btnSpKarne
            // 
            this.btnSpKarne.Location = new System.Drawing.Point(122, 553);
            this.btnSpKarne.Name = "btnSpKarne";
            this.btnSpKarne.Size = new System.Drawing.Size(160, 33);
            this.btnSpKarne.TabIndex = 46;
            this.btnSpKarne.Text = "Öğrenci Detay Raporu";
            this.btnSpKarne.UseVisualStyleBackColor = true;
            this.btnSpKarne.Click += new System.EventHandler(this.btnSpKarne_Click);
            // 
            // btnDersAnaliz
            // 
            this.btnDersAnaliz.Location = new System.Drawing.Point(300, 553);
            this.btnDersAnaliz.Name = "btnDersAnaliz";
            this.btnDersAnaliz.Size = new System.Drawing.Size(190, 32);
            this.btnDersAnaliz.TabIndex = 47;
            this.btnDersAnaliz.Text = "Ders Bazında Başarı Analizi";
            this.btnDersAnaliz.UseVisualStyleBackColor = true;
            this.btnDersAnaliz.Click += new System.EventHandler(this.btnDersAnaliz_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(500, 565);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 16);
            this.label11.TabIndex = 49;
            this.label11.Text = "Not ID:";
            // 
            // txtNotID
            // 
            this.txtNotID.Location = new System.Drawing.Point(553, 562);
            this.txtNotID.Name = "txtNotID";
            this.txtNotID.Size = new System.Drawing.Size(56, 22);
            this.txtNotID.TabIndex = 48;
            // 
            // btnSpGuncelle
            // 
            this.btnSpGuncelle.Location = new System.Drawing.Point(615, 554);
            this.btnSpGuncelle.Name = "btnSpGuncelle";
            this.btnSpGuncelle.Size = new System.Drawing.Size(193, 33);
            this.btnSpGuncelle.TabIndex = 50;
            this.btnSpGuncelle.Text = "Not Güncelleme (SP)";
            this.btnSpGuncelle.UseVisualStyleBackColor = true;
            this.btnSpGuncelle.Click += new System.EventHandler(this.btnSpGuncelle_Click);
            // 
            // btnTopluSil
            // 
            this.btnTopluSil.Location = new System.Drawing.Point(827, 554);
            this.btnTopluSil.Name = "btnTopluSil";
            this.btnTopluSil.Size = new System.Drawing.Size(246, 31);
            this.btnTopluSil.TabIndex = 51;
            this.btnTopluSil.Text = "Toplu Silme ve Kayıt Sayısı Döndürme";
            this.btnTopluSil.UseVisualStyleBackColor = true;
            this.btnTopluSil.Click += new System.EventHandler(this.btnTopluSil_Click);
            // 
            // btnGenelOrt
            // 
            this.btnGenelOrt.Location = new System.Drawing.Point(1099, 555);
            this.btnGenelOrt.Name = "btnGenelOrt";
            this.btnGenelOrt.Size = new System.Drawing.Size(175, 30);
            this.btnGenelOrt.TabIndex = 52;
            this.btnGenelOrt.Text = "Genel Başarı Puanı";
            this.btnGenelOrt.UseVisualStyleBackColor = true;
            this.btnGenelOrt.Click += new System.EventHandler(this.btnGenelOrt_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1296, 555);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(191, 30);
            this.button1.TabIndex = 53;
            this.button1.Text = "Ders Not Listesi (TVF)";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnTvfDers_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnGelismisAra);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.cmbFiltreDurum);
            this.groupBox1.Controls.Add(this.txtMaxOrt);
            this.groupBox1.Controls.Add(this.txtMinOrt);
            this.groupBox1.Location = new System.Drawing.Point(1633, 508);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(273, 214);
            this.groupBox1.TabIndex = 54;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Çok Parametreli TVF";
            // 
            // btnGelismisAra
            // 
            this.btnGelismisAra.Location = new System.Drawing.Point(46, 171);
            this.btnGelismisAra.Name = "btnGelismisAra";
            this.btnGelismisAra.Size = new System.Drawing.Size(161, 27);
            this.btnGelismisAra.TabIndex = 55;
            this.btnGelismisAra.Text = "Filtrele";
            this.btnGelismisAra.UseVisualStyleBackColor = true;
            this.btnGelismisAra.Click += new System.EventHandler(this.btnGelismisAra_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 86);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(93, 16);
            this.label13.TabIndex = 6;
            this.label13.Text = "Max Ortalama:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(29, 130);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(49, 16);
            this.label14.TabIndex = 5;
            this.label14.Text = "Durum:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 45);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 16);
            this.label12.TabIndex = 3;
            this.label12.Text = "Min Ortalama:";
            // 
            // cmbFiltreDurum
            // 
            this.cmbFiltreDurum.FormattingEnabled = true;
            this.cmbFiltreDurum.Items.AddRange(new object[] {
            "Hepsi",
            "Geçti",
            "Kaldı"});
            this.cmbFiltreDurum.Location = new System.Drawing.Point(95, 127);
            this.cmbFiltreDurum.Name = "cmbFiltreDurum";
            this.cmbFiltreDurum.Size = new System.Drawing.Size(123, 24);
            this.cmbFiltreDurum.TabIndex = 2;
            // 
            // txtMaxOrt
            // 
            this.txtMaxOrt.Location = new System.Drawing.Point(105, 83);
            this.txtMaxOrt.Name = "txtMaxOrt";
            this.txtMaxOrt.Size = new System.Drawing.Size(125, 22);
            this.txtMaxOrt.TabIndex = 1;
            // 
            // txtMinOrt
            // 
            this.txtMinOrt.Location = new System.Drawing.Point(105, 42);
            this.txtMinOrt.Name = "txtMinOrt";
            this.txtMinOrt.Size = new System.Drawing.Size(125, 22);
            this.txtMinOrt.TabIndex = 0;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(231, 830);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(102, 16);
            this.label15.TabIndex = 55;
            this.label15.Text = "Örenci Adı Girin:";
            // 
            // btnKulupAnaliz
            // 
            this.btnKulupAnaliz.Location = new System.Drawing.Point(31, 335);
            this.btnKulupAnaliz.Name = "btnKulupAnaliz";
            this.btnKulupAnaliz.Size = new System.Drawing.Size(176, 31);
            this.btnKulupAnaliz.TabIndex = 56;
            this.btnKulupAnaliz.Text = "Kulüplerin Başarı Oranı";
            this.btnKulupAnaliz.UseVisualStyleBackColor = true;
            this.btnKulupAnaliz.Click += new System.EventHandler(this.btnKulupAnaliz_Click);
            // 
            // btnZayifListe
            // 
            this.btnZayifListe.Location = new System.Drawing.Point(234, 336);
            this.btnZayifListe.Name = "btnZayifListe";
            this.btnZayifListe.Size = new System.Drawing.Size(298, 30);
            this.btnZayifListe.TabIndex = 57;
            this.btnZayifListe.Text = "Zayıf Başarı Gösteren Öğrenciler (Inline TVF)";
            this.btnZayifListe.UseVisualStyleBackColor = true;
            this.btnZayifListe.Click += new System.EventHandler(this.btnZayifListe_Click);
            // 
            // btnDtoOzet
            // 
            this.btnDtoOzet.Location = new System.Drawing.Point(562, 336);
            this.btnDtoOzet.Name = "btnDtoOzet";
            this.btnDtoOzet.Size = new System.Drawing.Size(298, 30);
            this.btnDtoOzet.TabIndex = 58;
            this.btnDtoOzet.Text = " Fonksiyon Çıkışını DTO’ya Map Etme";
            this.btnDtoOzet.UseVisualStyleBackColor = true;
            this.btnDtoOzet.Click += new System.EventHandler(this.btnDtoOzet_Click);
            // 
            // btnTransaction
            // 
            this.btnTransaction.Location = new System.Drawing.Point(893, 336);
            this.btnTransaction.Name = "btnTransaction";
            this.btnTransaction.Size = new System.Drawing.Size(298, 30);
            this.btnTransaction.TabIndex = 59;
            this.btnTransaction.Text = "Transaction: Çok Adımlı Öğrenci Kayıt Süreci";
            this.btnTransaction.UseVisualStyleBackColor = true;
            this.btnTransaction.Click += new System.EventHandler(this.btnTransaction_Click);
            // 
            // btnTopluGuncelle
            // 
            this.btnTopluGuncelle.Location = new System.Drawing.Point(1222, 336);
            this.btnTopluGuncelle.Name = "btnTopluGuncelle";
            this.btnTopluGuncelle.Size = new System.Drawing.Size(320, 30);
            this.btnTopluGuncelle.TabIndex = 60;
            this.btnTopluGuncelle.Text = "TransactionScope ile Toplu Not Güncelleme";
            this.btnTopluGuncelle.UseVisualStyleBackColor = true;
            this.btnTopluGuncelle.Click += new System.EventHandler(this.btnTopluGuncelle_Click);
            // 
            // btnCokTabloluIslem
            // 
            this.btnCokTabloluIslem.Location = new System.Drawing.Point(1568, 336);
            this.btnCokTabloluIslem.Name = "btnCokTabloluIslem";
            this.btnCokTabloluIslem.Size = new System.Drawing.Size(344, 30);
            this.btnCokTabloluIslem.TabIndex = 62;
            this.btnCokTabloluIslem.Text = "Çok Tablolu Transaction İşlemi (öğrenci listesinden)";
            this.btnCokTabloluIslem.UseVisualStyleBackColor = true;
            this.btnCokTabloluIslem.Click += new System.EventHandler(this.btnCokTabloluIslem_Click);
            // 
            // btnSpTransaction
            // 
            this.btnSpTransaction.Location = new System.Drawing.Point(31, 390);
            this.btnSpTransaction.Name = "btnSpTransaction";
            this.btnSpTransaction.Size = new System.Drawing.Size(387, 31);
            this.btnSpTransaction.TabIndex = 63;
            this.btnSpTransaction.Text = "Transaction + SP Birlikte Kullanımı (öğrenci listesinden)";
            this.btnSpTransaction.UseVisualStyleBackColor = true;
            this.btnSpTransaction.Click += new System.EventHandler(this.btnSpTransaction_Click);
            // 
            // txtFotoYolu
            // 
            this.txtFotoYolu.Location = new System.Drawing.Point(643, 394);
            this.txtFotoYolu.Name = "txtFotoYolu";
            this.txtFotoYolu.Size = new System.Drawing.Size(298, 22);
            this.txtFotoYolu.TabIndex = 64;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(516, 397);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 16);
            this.label2.TabIndex = 65;
            this.label2.Text = "Tam Fotoğraf Yolu:";
            // 
            // btnFotoGuncelle
            // 
            this.btnFotoGuncelle.Location = new System.Drawing.Point(980, 390);
            this.btnFotoGuncelle.Name = "btnFotoGuncelle";
            this.btnFotoGuncelle.Size = new System.Drawing.Size(211, 29);
            this.btnFotoGuncelle.TabIndex = 66;
            this.btnFotoGuncelle.Text = "Fotoğraf Yolunu Güncelle";
            this.btnFotoGuncelle.UseVisualStyleBackColor = true;
            this.btnFotoGuncelle.Click += new System.EventHandler(this.btnFotoGuncelle_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 963);
            this.Controls.Add(this.btnFotoGuncelle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtFotoYolu);
            this.Controls.Add(this.btnSpTransaction);
            this.Controls.Add(this.btnCokTabloluIslem);
            this.Controls.Add(this.btnTopluGuncelle);
            this.Controls.Add(this.btnTransaction);
            this.Controls.Add(this.btnDtoOzet);
            this.Controls.Add(this.btnZayifListe);
            this.Controls.Add(this.btnKulupAnaliz);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnGenelOrt);
            this.Controls.Add(this.btnTopluSil);
            this.Controls.Add(this.btnSpGuncelle);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtNotID);
            this.Controls.Add(this.btnDersAnaliz);
            this.Controls.Add(this.btnSpKarne);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cmbDers);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtSinav2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSinav1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtSinav3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtOgrenciID2);
            this.Controls.Add(this.btnSpEkle);
            this.Controls.Add(this.btnKalinan);
            this.Controls.Add(this.btnGecilen);
            this.Controls.Add(this.btnDurumAnaliz);
            this.Controls.Add(this.btnToplam);
            this.Controls.Add(this.btnOrtalama);
            this.Controls.Add(this.btnOrtalamaUstu);
            this.Controls.Add(this.btnSeciliOgrenci);
            this.Controls.Add(this.btnAdaGoreSirala);
            this.Controls.Add(this.btnSoyadaGoreSirala);
            this.Controls.Add(this.btnIlkUc);
            this.Controls.Add(this.btnAWileBaslayan);
            this.Controls.Add(this.btnNIleBiten);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbKulup);
            this.Controls.Add(this.txtOgrenciSoyad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtOgrenciAd);
            this.Controls.Add(this.txtOgrenciFoto);
            this.Controls.Add(this.txtOgrenciID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSoru11);
            this.Controls.Add(this.btnOgrenciDetay);
            this.Controls.Add(this.btnKulupListele);
            this.Controls.Add(this.btnBirlestir);
            this.Controls.Add(this.btnNotListele);
            this.Controls.Add(this.btnDersListeleADO);
            this.Controls.Add(this.btnDersListele);
            this.Controls.Add(this.btnOgrenciListele);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnOgrenciListele;
        private System.Windows.Forms.Button btnDersListele;
        private System.Windows.Forms.Button btnDersListeleADO;
        private System.Windows.Forms.Button btnNotListele;
        private System.Windows.Forms.Button btnBirlestir;
        private System.Windows.Forms.Button btnKulupListele;
        private System.Windows.Forms.Button btnOgrenciDetay;
        private System.Windows.Forms.Button btnSoru11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOgrenciID;
        private System.Windows.Forms.TextBox txtOgrenciFoto;
        private System.Windows.Forms.TextBox txtOgrenciAd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtOgrenciSoyad;
        private System.Windows.Forms.ComboBox cmbKulup;
        private System.Windows.Forms.Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnNIleBiten;
        private System.Windows.Forms.Button btnAWileBaslayan;
        private System.Windows.Forms.Button btnIlkUc;
        private System.Windows.Forms.Button btnSoyadaGoreSirala;
        private System.Windows.Forms.Button btnAdaGoreSirala;
        private System.Windows.Forms.Button btnSeciliOgrenci;
        private System.Windows.Forms.Button btnOrtalamaUstu;
        private System.Windows.Forms.Button btnOrtalama;
        private System.Windows.Forms.Button btnToplam;
        private System.Windows.Forms.Button btnDurumAnaliz;
        private System.Windows.Forms.Button btnGecilen;
        private System.Windows.Forms.Button btnKalinan;
        private System.Windows.Forms.Button btnSpEkle;
        private System.Windows.Forms.TextBox txtOgrenciID2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSinav3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSinav1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtSinav2;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnSpKarne;
        private System.Windows.Forms.Button btnDersAnaliz;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtNotID;
        private System.Windows.Forms.Button btnSpGuncelle;
        private System.Windows.Forms.Button btnTopluSil;
        private System.Windows.Forms.Button btnGenelOrt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbFiltreDurum;
        private System.Windows.Forms.TextBox txtMaxOrt;
        private System.Windows.Forms.TextBox txtMinOrt;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnGelismisAra;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnKulupAnaliz;
        private System.ComponentModel.BackgroundWorker backgroundWorker3;
        private System.Windows.Forms.Button btnZayifListe;
        private System.Windows.Forms.Button btnDtoOzet;
        private System.Windows.Forms.Button btnTransaction;
        private System.Windows.Forms.Button btnTopluGuncelle;
        private System.Windows.Forms.Button btnCokTabloluIslem;
        private System.Windows.Forms.Button btnSpTransaction;
        private System.Windows.Forms.TextBox txtFotoYolu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnFotoGuncelle;
    }
}

