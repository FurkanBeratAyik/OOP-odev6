using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // Soru 5 (ADO.NET) için gerekli kütüphane
using System.Drawing;
using System.Linq; // LINQ kullanımı zorunludur
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace finalOdevi //16008123102 - furkan berat ayık
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        dbSinavOgrenciEntities db = new dbSinavOgrenciEntities();

        private void Form1_Load(object sender, EventArgs e)
        {
            // ComboBox'a Kulüpleri getiriyoruz.
            // ValueMember: Arka planda tutulacak ID değeri
            // DisplayMember: Kullanıcının göreceği İsim değeri

            var kulupler = db.TBLKULUPLER.Select(x => new
            {
                x.KULUPID,
                x.KULUPAD
            }).ToList();

            cmbKulup.DisplayMember = "KULUPAD";
            cmbKulup.ValueMember = "KULUPID";
            cmbKulup.DataSource = kulupler;

            //dersleri doldur
            var dersler = db.TBLDERSLER.Select(x => new
            {
                x.DERSID,
                x.DERSAD
            }).ToList();

            cmbDers.DisplayMember = "DERSAD"; // Kullanıcı ders adını görür
            cmbDers.ValueMember = "DERSID";   // Arka planda ID tutulur
            cmbDers.DataSource = dersler;
        }

        // ==========================================
        // CEVAP 2 ve 3: Öğrenci Listeleme ve Gizleme
        // ==========================================
        private void btnOgrenciListele_Click(object sender, EventArgs e)
        {
            // TBLOGRENCI tablosundaki verileri çeker
            var ogrenciler = db.TBLOGRENCI.ToList();
            dataGridView1.DataSource = ogrenciler;

            // CEVAP 3: OgrenciFoto alanının gizlenmesi
            if (dataGridView1.Columns["OgrenciFoto"] != null)
            {
                dataGridView1.Columns["OgrenciFoto"].Visible = false;
            }

            // İlişkili tablolardan gelen sanal kolonları da gizleme
            if (dataGridView1.Columns["TBLNOTLAR"] != null) dataGridView1.Columns["TBLNOTLAR"].Visible = false;
            if (dataGridView1.Columns["TBLKULUPLER"] != null) dataGridView1.Columns["TBLKULUPLER"].Visible = false;
        }

        // ==========================================
        // CEVAP 4: Dersleri EF ile Listeleme
        // ==========================================
        private void btnDersListele_Click(object sender, EventArgs e)
        {
            // Lambda Expression kullanımı (Basit select)
            var dersler = db.TBLDERSLER.ToList();
            dataGridView1.DataSource = dersler;

            // İlişkili tablo kolonunu gizleme
            if (dataGridView1.Columns["TBLNOTLAR"] != null) dataGridView1.Columns["TBLNOTLAR"].Visible = false;
        }

        // ==========================================
        // CEVAP 5: Dersleri ADO.NET ile Listeleme
        // ==========================================
        private void btnDersListeleADO_Click(object sender, EventArgs e)
        {
            // ADO.NET, veritabanına bağlanmak için SQL komutlarının manuel yazıldığı eski yöntemdir.

            // 1. Bağlantı Adresi (Connection String)

            string baglantiAdresi = "Data Source=.\\SQLEXPRESS;Initial Catalog=dbSinavOgrenci;Integrated Security=True";

            // 2. SQL Bağlantısı ve Komut
            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                baglanti.Open(); // Bağlantıyı aç
                SqlCommand komut = new SqlCommand("Select * From TBLDERSLER", baglanti); // Sorguyu yaz

                // 3. Veriyi Okuma ve Tabloya Dökme
                SqlDataAdapter da = new SqlDataAdapter(komut); // Köprü görevi görür
                DataTable dt = new DataTable(); // Hafızada sanal tablo oluşturur
                da.Fill(dt); // Veriyi doldurur

                dataGridView1.DataSource = dt; // Ekrana basar
            }
        }

        // ================================================================
        // SORU 6 ve 7: Navigation Property ile Gelişmiş Not Listesi (DÜZELTİLDİ)
        // ================================================================
        private void btnNotListele_Click(object sender, EventArgs e)
        {
            // Notları çekerken Ders Adını ve Öğrenci Adını ilişkili tablolardan alıyoruz.
            var notlar = db.TBLNOTLAR.Select(x => new
            {
                NotID = x.NOTID,

                // Ders adını ID yerine ismen getiriyoruz
                DersAdi = x.TBLDERSLER.DERSAD,

                // Ad ve Soyadı birleştiriyoruz
                Ogrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,

                x.SINAV1,
                x.SINAV2,
                x.SINAV3,

            }).ToList(); 

            dataGridView1.DataSource = notlar;
        }

        // ================================================================
        // SORU 9: Ad ve Soyadı Birleştirme
        // ================================================================
        private void btnBirlestir_Click(object sender, EventArgs e)
        {
            var liste = db.TBLOGRENCI.Select(x => new
            {
                AdSoyad = x.OgrenciAd + x.OgrenciSoyad,
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 10: Öğrenci ve Kulüp Listesi
        // ================================================================
        private void btnKulupListele_Click(object sender, EventArgs e)
        {
            var kulupListesi = db.TBLOGRENCI.Select(x => new
            {
                Ogrenci = x.OgrenciAd,

                Kulüp_Adı = x.TBLKULUPLER != null ? x.TBLKULUPLER.KULUPAD : "Kulübü Yok",
                Kulübün_Toplam_Üye_Sayısı = x.TBLKULUPLER != null ? x.TBLKULUPLER.UyeSayisi.ToString() : "0"
            }).ToList();

            dataGridView1.DataSource = kulupListesi;
        }

        // ================================================================
        // SORU 11: İstenilen Özel Rapor (Öğrenci - Ders - Ort - Durum)
        // ================================================================
        private void btnSoru11_Click(object sender, EventArgs e)
        {
            var rapor = db.TBLNOTLAR.Select(x => new
            {
                Öğrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,
                Ders = x.TBLDERSLER.DERSAD,
                Ortalama = x.ORTALAMA,
                Durum = x.DURUM == true ? "Geçti" : "Kaldı"
            }).ToList();

            dataGridView1.DataSource = rapor;
        }

        // ================================================================
        // SORU 12: Belirli Bir Öğrencinin Notlarını Bulma (TextBox ile)
        // ================================================================
        private void btnOgrenciDetay_Click(object sender, EventArgs e)
        {
            // TextBox boş mu kontrol edelim
            if (string.IsNullOrEmpty(txtOgrenciID.Text))
            {
                MessageBox.Show("Lütfen bir Öğrenci ID giriniz.");
                return;
            }

            // Textbox'tan ID'yi alıp sayıya çeviriyoruz
            int arananId = Convert.ToInt32(txtOgrenciID.Text);

            // Veritabanında bu ID'ye sahip öğrenciyi buluyoruz
            var ogrenci = db.TBLOGRENCI.Find(arananId);

            if (ogrenci != null)
            {
                // Öğrencinin notlarına Navigation Property ile ulaşıyoruz
                var notlari = ogrenci.TBLNOTLAR.Select(x => new
                {
                    Ogrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,
                    Ders = x.TBLDERSLER.DERSAD,
                    x.SINAV1,
                    x.SINAV2,
                    x.SINAV3,
                    Ortalama = x.ORTALAMA,
                    Durum = x.DURUM == true ? "Geçti" : "Kaldı"
                }).ToList();

                dataGridView1.DataSource = notlari;
            }
            else
            {
                MessageBox.Show("Bu numaralı öğrenci bulunamadı.");
            }
        }

        // ================================================================
        // SORU 13 ve 14: Öğrenci Ekleme
        // ================================================================
        private void btnEkle_Click(object sender, EventArgs e)
        {
            // 1. Yeni bir nesne oluşturuyoruz (Entity)
            TBLOGRENCI t = new TBLOGRENCI();

            // 2. TextBox'lardan verileri alıp nesneye atıyoruz
            t.OgrenciAd = txtOgrenciAd.Text;
            t.OgrenciSoyad = txtOgrenciSoyad.Text;
            t.OgrenciFoto = txtOgrenciFoto.Text;

            // ComboBox'tan seçilen kulübün ID'sini alıyoruz (SelectedValue)
            if (cmbKulup.SelectedValue != null)
            {
                t.KulupID = int.Parse(cmbKulup.SelectedValue.ToString());
            }

            // 3. Entity Framework ile ekleme komutu (State = Added)
            db.TBLOGRENCI.Add(t);

            // 4. Değişiklikleri veritabanına kaydediyoruz
            db.SaveChanges();

            MessageBox.Show("Öğrenci başarıyla eklendi.");

            // SORU 14: Ekleme sonrası listeyi otomatik yenileme
            // Daha önce yazdığımız Listeleme butonunu tetikliyoruz veya kodu tekrar çağırıyoruz.
            btnOgrenciListele_Click(sender, e);
        }

        // ================================================================
        // SORU 15: Öğrenci Silme
        // ================================================================
        private void btnSil_Click(object sender, EventArgs e)
        {
            // 1. KONTROL: Kutu boş mu?
            if (string.IsNullOrEmpty(txtOgrenciID.Text))
            {
                MessageBox.Show("Lütfen silinecek öğrencinin ID numarasını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. KONTROL: Girilen değer sayı mı?
            int id;
            if (!int.TryParse(txtOgrenciID.Text, out id))
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. KONTROL: Veritabanında var mı?
            var silinecekOgrenci = db.TBLOGRENCI.Find(id);

            if (silinecekOgrenci != null)
            {
                // Kayıt bulundu, siliyoruz
                db.TBLOGRENCI.Remove(silinecekOgrenci);
                db.SaveChanges();
                MessageBox.Show("Öğrenci başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Listeyi yenileme
                btnOgrenciListele_Click(sender, e);
            }
            else
            {   //uyarı
                MessageBox.Show("Bu ID'ye sahip bir öğrenci bulunamadı!", "Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // SORU 16 ve 17: Öğrenci Güncelleme 
        // ================================================================
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // 1. KONTROL: ID girilmiş mi?
            if (string.IsNullOrEmpty(txtOgrenciID.Text))
            {
                MessageBox.Show("Lütfen güncellenecek öğrencinin ID numarasını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. KONTROL: Girilen ID sayı mı?
            int id;
            if (!int.TryParse(txtOgrenciID.Text, out id))
            {
                MessageBox.Show("Geçersiz ID formatı! Lütfen bir sayı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. KONTROL: Öğrenci gerçekten var mı? (Soru 17)
            var x = db.TBLOGRENCI.Find(id);

            if (x != null)
            {
                // Kayıt bulundu, güncelliyoruz (State = Modified)
                x.OgrenciAd = txtOgrenciAd.Text;
                x.OgrenciSoyad = txtOgrenciSoyad.Text;
                x.OgrenciFoto = txtOgrenciFoto.Text;

                // Kulüp seçildiyse güncelle, seçilmediyse eski hali kalsın veya boşaltılsın
                if (cmbKulup.SelectedValue != null)
                {
                    x.KulupID = int.Parse(cmbKulup.SelectedValue.ToString());
                }

                db.SaveChanges();
                MessageBox.Show("Öğrenci bilgileri başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Listeyi yenile
                btnOgrenciListele_Click(sender, e);
            }
            else
            {
                // EĞER BULUNAMAZSA BURASI ÇALIŞIR VE UYARI VERİR
                MessageBox.Show("Bu ID'ye sahip bir öğrenci bulunamadı!", "Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================================================================
        // SORU 19: İsme Göre Canlı Arama (Contains)
        // ================================================================
        private void txtOgrenciAd_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtOgrenciAd.Text;

            var liste = db.TBLOGRENCI.Where(x => x.OgrenciAd.Contains(aranan)).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                Kulup = x.TBLKULUPLER.KULUPAD
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 20: Ada Göre Artan Sıralama (OrderBy)
        // ================================================================
        private void btnAdaGoreSirala_Click(object sender, EventArgs e)
        {
            var liste = db.TBLOGRENCI.OrderBy(x => x.OgrenciAd).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                // İlişkili tablodan (nesneden) sadece Adı alıyoruz
                Kulup = x.TBLKULUPLER.KULUPAD
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 21: Soyada Göre Azalan Sıralama (OrderByDescending)
        // ================================================================
        private void btnSoyadaGoreSirala_Click(object sender, EventArgs e)
        {
            var liste = db.TBLOGRENCI.OrderByDescending(x => x.OgrenciSoyad).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                Kulup = x.TBLKULUPLER.KULUPAD
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 22: İlk 3 Kayıt (Take)
        // ================================================================
        private void btnIlkUc_Click(object sender, EventArgs e)
        {
            var liste = db.TBLOGRENCI.OrderBy(x => x.OgrenciID).Take(3).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                Kulup = x.TBLKULUPLER.KULUPAD // Kulüp adını metin olarak çekiyoruz
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 23: ID Değeri Textbox'tan Okunarak Öğrenci Getirme
        // ================================================================
        private void btnSeciliOgrenci_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOgrenciID.Text))
            {
                MessageBox.Show("Lütfen aranacak ID'yi giriniz.");
                return;
            }

            int id = int.Parse(txtOgrenciID.Text);

            // Tek bir kayıt döneceği için Where ile filtreleyip listeye çeviriyoruz
            var ogrenci = db.TBLOGRENCI.Where(x => x.OgrenciID == id).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                Kulup = x.TBLKULUPLER.KULUPAD
            }).ToList();

            dataGridView1.DataSource = ogrenci;
        }

        // ================================================================
        // SORU 24: Adı "A" ile Başlayanlar (StartsWith)
        // ================================================================
        private void btnAWileBaslayan_Click(object sender, EventArgs e)
        {
            var liste = db.TBLOGRENCI.Where(x => x.OgrenciAd.StartsWith("A")).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                Kulup = x.TBLKULUPLER.KULUPAD
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 25: Adı "n" ile Bitenler (EndsWith)
        // ================================================================
        private void btnNIleBiten_Click(object sender, EventArgs e)
        {
            var liste = db.TBLOGRENCI.Where(x => x.OgrenciAd.EndsWith("n")).Select(x => new
            {
                ID = x.OgrenciID,
                Ad = x.OgrenciAd,
                Soyad = x.OgrenciSoyad,
                Foto = x.OgrenciFoto,
                Kulup = x.TBLKULUPLER.KULUPAD
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ================================================================
        // SORU 26: SINAV1 Notlarının Toplamı (Sum)
        // ================================================================
        private void btnToplam_Click(object sender, EventArgs e)
        {
            // LINQ Sum metodu ile toplama işlemi
            int? toplam = db.TBLNOTLAR.Sum(x => x.SINAV1);

            MessageBox.Show("Sınav 1 Toplam Puanı: " + toplam.ToString());
        }

        // ================================================================
        // SORU 27: SINAV1 Notlarının Ortalaması (Average)
        // ================================================================
        private void btnOrtalama_Click(object sender, EventArgs e)
        {
            // LINQ Average metodu
            double? ortalama = db.TBLNOTLAR.Average(x => x.SINAV1);

            // "F2" formatı virgülden sonra 2 basamak gösterir (Örn: 55.45)
            MessageBox.Show("Sınav 1 Genel Ortalaması: " + ortalama.Value.ToString("F2"));
        }

        // ================================================================
        // SORU 28: SINAV1 Ortalamasının Üstünde Alanlar
        // ================================================================
        private void btnOrtalamaUstu_Click(object sender, EventArgs e)
        {
            // 1. Adım: Önce ortalamayı hafızadaki bir değişkene alıyoruz
            double? ortalama = db.TBLNOTLAR.Average(x => x.SINAV1);

            // 2. Adım: Bu değişkeni kullanarak filtreleme yapıyoruz
            // Not: İlişkili tablolardan (TBLOGRENCI ve TBLDERSLER) veri çekiyoruz
            var liste = db.TBLNOTLAR.Where(x => x.SINAV1 > ortalama).Select(x => new
            {
                Öğrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,
                Ders = x.TBLDERSLER.DERSAD,
                Sınav1 = x.SINAV1,
                GenelOrtalama = ortalama // Referans olsun diye genel ortalamayı da yazdırdık
            }).ToList();

            dataGridView1.DataSource = liste;

            MessageBox.Show($"Genel Ortalama: {ortalama:F2}\nListelenen Öğrenci Sayısı: {liste.Count}");
        }

        // ================================================================
        // SORU 29: Anonim Tip ile Durum Gösterimi (Geçti/Kaldı)
        // ================================================================
        private void btnDurumAnaliz_Click(object sender, EventArgs e)
        {
            // Veritabanındaki DURUM sütunu (bool) verisini kullanıcıya metin olarak sunuyoruz.
            // (x.DURUM == true ? "..." : "...") yapısına "Ternary If" denir.

            var rapor = db.TBLNOTLAR.Select(x => new
            {
                Öğrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,
                Ders = x.TBLDERSLER.DERSAD,
                Ortalama = x.ORTALAMA,

                // Eğer DURUM true ise "GEÇTİ", değilse "KALDI" yaz.
                Durum = x.DURUM == true ? "GEÇTİ" : "KALDI"
            }).ToList();

            dataGridView1.DataSource = rapor;
        }

        // ================================================================
        // SORU 30 (A): Sadece GEÇİLEN Dersleri Listele
        // ================================================================
        private void btnGecilen_Click(object sender, EventArgs e)
        {
            // Durumu 'true' olanları filtreliyoruz
            var gecilenler = db.TBLNOTLAR.Where(x => x.DURUM == true).Select(x => new
            {
                Öğrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,
                Ders = x.TBLDERSLER.DERSAD,
                Ortalama = x.ORTALAMA,
                Durum = "GEÇTİ" // Zaten geçtiği için elle yazabiliriz
            }).ToList();

            dataGridView1.DataSource = gecilenler;
        }

        // ================================================================
        // SORU 30 (B): Sadece KALINAN Dersleri Listele
        // ================================================================
        private void btnKalinan_Click(object sender, EventArgs e)
        {
            // Durumu 'false' olanları filtreliyoruz
            var kalanlar = db.TBLNOTLAR.Where(x => x.DURUM == false).Select(x => new
            {
                Öğrenci = x.TBLOGRENCI.OgrenciAd + " " + x.TBLOGRENCI.OgrenciSoyad,
                Ders = x.TBLDERSLER.DERSAD,
                Ortalama = x.ORTALAMA,
                Durum = "KALDI"
            }).ToList();

            dataGridView1.DataSource = kalanlar;
        }

        // ================================================================
        // SORU 30 
        // ================================================================
        private void btnSpEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOgrenciID2.Text) ||
                string.IsNullOrEmpty(txtSinav1.Text) ||
                string.IsNullOrEmpty(txtSinav2.Text) ||
                string.IsNullOrEmpty(txtSinav3.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            try
            {
                // 1. Verileri Alıyoruz
                int ogrId = int.Parse(txtOgrenciID2.Text);
                int dersId = int.Parse(cmbDers.SelectedValue.ToString());
                int s1 = int.Parse(txtSinav1.Text);
                int s2 = int.Parse(txtSinav2.Text);
                int s3 = int.Parse(txtSinav3.Text);

                // 2. SP'yi Çağırıyoruz
                var spSonuc = db.sp_NotEkleKontrollu(ogrId, dersId, s1, s2, s3).FirstOrDefault();

                // 3. Sonucu Gösteriyoruz
                if (spSonuc != null && spSonuc.StartsWith("HATA"))
                {
                    MessageBox.Show(spSonuc, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(spSonuc, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnNotListele_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        // ================================================================
        // SORU 31: Stored Procedure ile Gelişmiş Öğrenci Karnesi
        // ================================================================
        private void btnSpKarne_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOgrenciID2.Text))
            {
                MessageBox.Show("Lütfen detayını görmek istediğiniz öğrencinin ID'sini giriniz.");
                return;
            }

            int id = int.Parse(txtOgrenciID2.Text);

            // sp_OgrenciDetayGetir fonksiyonunu çağırıyoruz
            // EF, SP sonuçlarını otomatik olarak bir listeye çevirir.
            var detay = db.sp_OgrenciDetayGetir(id).ToList();

            dataGridView1.DataSource = detay;
        }

        // ================================================================
        // SORU 32: Ders Bazlı Başarı Analizi (Stored Procedure)
        // ================================================================
        private void btnDersAnaliz_Click(object sender, EventArgs e)
        {
            // Ders seçili mi kontrol et
            if (cmbDers.SelectedValue == null)
            {
                MessageBox.Show("Lütfen analiz edilecek dersi seçiniz.");
                return;
            }

            // Seçilen dersin ID'sini al
            int secilenDersId = int.Parse(cmbDers.SelectedValue.ToString());

            // SP'yi çağır ve sonucu listeye çevir
            var rapor = db.sp_DersBasariRaporu(secilenDersId).ToList();

            // Sonucu Grid'de göster
            dataGridView1.DataSource = rapor;

            // Kullanıcıya bilgi
            MessageBox.Show("Ders analizi tamamlandı. Tabloyu inceleyiniz.");
        }
        //------------------------------------------------------------------------------
        // 33. SORU için; listede tıklanılan ID'yi NotID kısmına yaz.
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Eğer kullanıcı başlığa (-1) tıkladıysa işlem yapma, geri dön.
            if (e.RowIndex == -1) return;

            // 2. Tıklanan satırın indeksini "e" parametresinden alıyoruz
            int secilen = e.RowIndex;

            // 3. Verileri kutulara taşı (Hücre boşsa hata vermesin diye ?.ToString() kullandım)
            txtNotID.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtSinav1.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSinav2.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
        }
        // ================================================================
        // SORU 33: Stored Procedure ile Hesaplamalı Güncelleme
        // ================================================================
        private void btnSpGuncelle_Click(object sender, EventArgs e)
        {
            // ID ve Notlar girilmiş mi kontrol et
            if (string.IsNullOrEmpty(txtNotID.Text) || string.IsNullOrEmpty(txtSinav1.Text))
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin ve notları doldurun.");
                return;
            }

            // Verileri al
            int notId = int.Parse(txtNotID.Text);
            int s1 = int.Parse(txtSinav1.Text);
            int s2 = int.Parse(txtSinav2.Text);
            int s3 = int.Parse(txtSinav3.Text);

            // SP'yi çağır (EF otomatik çalıştırır)
            // Bu işlem SQL tarafında hesaplamayı yapar ve tabloyu günceller.
            db.sp_NotGuncelle(notId, s1, s2, s3);

            MessageBox.Show("Notlar güncellendi. Ortalama ve Durum yeniden hesaplandı.");

            // Listeyi yenile (Değişikliği görmek için)
            btnNotListele_Click(sender, e);
        }

        // ================================================================
        // SORU 34: Toplu Silme ve Silinen Adedi Gösterme
        // ================================================================
        private void btnTopluSil_Click(object sender, EventArgs e)
        {
            // 1. Güvenlik Kontrolü (Kullanıcı yanlışlıkla basmış olabilir)
            if (cmbKulup.SelectedValue == null)
            {
                MessageBox.Show("Lütfen notları silinecek kulübü seçiniz.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili kulüpteki tüm öğrencilerin notları silinecektir.\nBu işlem geri alınamaz! Emin misiniz?",
                "Toplu Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    // 2. Kulüp ID'sini Al
                    int kulupId = int.Parse(cmbKulup.SelectedValue.ToString());

                    // 3. SP'yi Çağır ve Sonucu (Silinen Sayısı) Yakala
                    // FirstOrDefault() kullanıyoruz çünkü SP tek bir sayı (int) döndürüyor.
                    var silinenAdet = db.sp_KulupNotlariniSil(kulupId).FirstOrDefault();

                    // 4. Sonucu Göster
                    if (silinenAdet > 0)
                    {
                        MessageBox.Show($"İşlem Tamamlandı.\nToplam {silinenAdet} adet not kaydı silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Listeyi yenile
                        btnNotListele_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Bu kulübe ait silinecek not kaydı bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        // ================================================================
        // SORU 35: Scalar Function Çağırma (SQL Sorgusu ile)
        // ================================================================
        private void btnGenelOrt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOgrenciID2.Text))
            {
                MessageBox.Show("Lütfen ID giriniz.");
                return;
            }

            int id = int.Parse(txtOgrenciID2.Text);

            // EF Scalar Function'ı direkt metod olarak desteklemediği için
            // Klasik SQL sorgusu gibi çağırıyoruz.
            // "Select dbo.fn_GenelBasariPuani(@p0)" sorgusunu çalıştırıyoruz.

            var genelOrtalama = db.Database.SqlQuery<decimal>("SELECT dbo.fn_GenelBasariPuani(@p0)", id).FirstOrDefault();

            MessageBox.Show($"Öğrencinin Tüm Derslerdeki Genel Başarı Puanı: {genelOrtalama:F2}");
        }

        // ================================================================
        // SORU 36: Table-Valued Function (TVF) Çağırma
        // ================================================================
        private void btnTvfDers_Click(object sender, EventArgs e)
        {
            // 1. Ders seçili mi kontrol et
            if (cmbDers.SelectedValue == null)
            {
                MessageBox.Show("Lütfen listelemek istediğiniz dersi seçiniz.");
                return;
            }

            // 2. Seçilen Ders ID'yi al
            int dersId = int.Parse(cmbDers.SelectedValue.ToString());

            // 3. Fonksiyonu Çağır
            // Entity Framework, TVF'leri sanki tabloyus gibi sorgulanabilir bir liste olarak getirir.
            // db.fn_DersNotListesi(parametre) şeklinde direkt metot olarak gelir.

            var notListesi = db.fn_DersNotListesi(dersId).ToList();

            // 4. Sonucu Göster
            dataGridView1.DataSource = notListesi;
        }

        // ================================================================
        // SORU 37: Çok Kriterli Dinamik Arama (TVF)
        // ================================================================
        private void btnGelismisAra_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Min ve Max Ortalama Değerleri (Varsayılan 0-100)
                decimal min = string.IsNullOrEmpty(txtMinOrt.Text) ? 0 : decimal.Parse(txtMinOrt.Text);
                decimal max = string.IsNullOrEmpty(txtMaxOrt.Text) ? 100 : decimal.Parse(txtMaxOrt.Text);

                // 2. Ders Parametresi (Seçili değilse NULL gidecek)
                int? dersId = null; // C#'ta int? (nullable int) demektir.
                if (cmbDers.SelectedValue != null)
                {
                    dersId = int.Parse(cmbDers.SelectedValue.ToString());
                }

                // 3. Durum Parametresi (Hepsi: -1, Geçti: 1, Kaldı: 0)
                int durum = -1; // Varsayılan Hepsi
                if (cmbFiltreDurum.SelectedIndex == 1) durum = 1; // Geçti
                if (cmbFiltreDurum.SelectedIndex == 2) durum = 0; // Kaldı

                // 4. Fonksiyonu Çağır
                // db.fn_GelismisNotArama(min, max, dersId, durum)
                var sonucListesi = db.fn_GelismisNotArama(min, max, dersId, durum).ToList();

                // 5. Sonucu Göster
                dataGridView1.DataSource = sonucListesi;

                MessageBox.Show($"{sonucListesi.Count} kayıt bulundu.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // ================================================================
        // SORU 38: Kulüp Başarı Analizi (Dashboard)
        // ================================================================
        private void btnKulupAnaliz_Click(object sender, EventArgs e)
        {
            // TVF'yi çağırıyoruz. Parametre istemiyor çünkü tüm kulüpleri analiz ediyor.
            var analiz = db.fn_KulupBasariAnalizi().ToList();

            // Veriyi Grid'e bağla
            dataGridView1.DataSource = analiz;

            // Dashboard Havası Vermek İçin Sütun Başlıklarını Düzenleyelim
            dataGridView1.Columns[0].HeaderText = "KULÜP ADI";
            dataGridView1.Columns[1].HeaderText = "ÜYE SAYISI";
            dataGridView1.Columns[2].HeaderText = "ORTALAMA NOT";
            dataGridView1.Columns[3].HeaderText = "BAŞARI ORANI (%)";

            // İsteğe Bağlı: Renklendirme (Başarılı kulüpleri yeşil yapalım)
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                // Eğer başarı oranı %50'den büyükse satırı yeşil yap
                // Not: 3. hücre (index 3) BaşarıYüzdesi sütunudur.
                var basari = Convert.ToInt32(dataGridView1.Rows[i].Cells[3].Value);
                if (basari >= 50)
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.LightSalmon;
                }
            }
        }

        // ================================================================
        // SORU 39: Inline TVF ile Zayıf Öğrenciler
        // ================================================================
        private void btnZayifListe_Click(object sender, EventArgs e)
        {
            // Inline TVF, parametre almasa bile bir tablo döndürür.
            var riskliListe = db.fn_ZayifOgrenciListesi().ToList();

            dataGridView1.DataSource = riskliListe;

            if (riskliListe.Count > 0)
            {
                MessageBox.Show($"Dikkat! Sınıf ortalamasının çok altında kalan {riskliListe.Count} öğrenci bulundu.", "Risk Raporu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Tebrikler! Sınıf ortalamasının kritik derecede altında kalan öğrenci yok.");
            }
        }

        // ================================================================
        // SORU 40: Fonksiyon Çıktısını DTO Class'a Map Etme
        // ================================================================
        private void btnDtoOzet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOgrenciID2.Text))
            {
                MessageBox.Show("Lütfen ID giriniz.");
                return;
            }

            int id = int.Parse(txtOgrenciID2.Text);

            // 1. Veritabanından Veriyi Çek (EF Complex Type olarak gelir)
            var dbVerisi = db.fn_OgrenciNotOzet(id).FirstOrDefault();

            if (dbVerisi != null)
            {
                // 2. Mapping (Haritalama): DB verisini DTO'ya aktar
                OgrenciOzetDTO ozet = new OgrenciOzetDTO();

                ozet.ToplamDers = (int)dbVerisi.ToplamDers;
                ozet.GecenDers = (int)dbVerisi.GecenDers;
                ozet.KalanDers = (int)dbVerisi.KalanDers;
                ozet.GenelOrtalama = (decimal)dbVerisi.GenelOrt;
                ozet.EnYuksekNot = (decimal)dbVerisi.EnYuksekNot;
                ozet.EnDusukNot = (decimal)dbVerisi.EnDusukNot;

                // 3. Listeye Koyup Göster (Grid bir liste bekler)
                List<OgrenciOzetDTO> liste = new List<OgrenciOzetDTO>();
                liste.Add(ozet);

                dataGridView1.DataSource = liste;
            }
            else
            {
                MessageBox.Show("Bu öğrenciye ait not kaydı bulunamadı.");
            }
        }

        // ================================================================
        // SORU 41: Transaction ile Çok Adımlı Kayıt
        // ================================================================
        private void btnTransaction_Click(object sender, EventArgs e)
        {
            // Veri doğrulama (Validation)
            if (string.IsNullOrEmpty(txtOgrenciAd.Text) || string.IsNullOrEmpty(txtOgrenciSoyad.Text))
            {
                MessageBox.Show("Lütfen öğrenci ad ve soyadını giriniz.");
                return;
            }

            // TRANSACTION BAŞLATIYORUZ
            using (var trans = db.Database.BeginTransaction())
            {
                try
                {
                    // -----------------------------------------------------------
                    // ADIM 1: Yeni Öğrenci Ekleme
                    // -----------------------------------------------------------
                    TBLOGRENCI yeniOgrenci = new TBLOGRENCI();
                    yeniOgrenci.OgrenciAd = txtOgrenciAd.Text;
                    yeniOgrenci.OgrenciSoyad = txtOgrenciSoyad.Text;
                    // Kulüp seçili değilse varsayılan 1 yapalım, seçiliyse onu alalım
                    yeniOgrenci.KulupID = cmbKulup.SelectedValue != null ? int.Parse(cmbKulup.SelectedValue.ToString()) : 1;

                    db.TBLOGRENCI.Add(yeniOgrenci);

                    // ÖNEMLİ: Burada SaveChanges diyoruz ki ÖğrenciID oluşsun.
                    // Ancak Transaction Commit edilmediği için veritabanına kalıcı yazılmaz.
                    db.SaveChanges();

                    // Ara Doğrulama: ID oluştu mu?
                    if (yeniOgrenci.OgrenciID <= 0)
                    {
                        throw new Exception("Öğrenci ID oluşturulamadı, işlem iptal ediliyor.");
                    }

                    // -----------------------------------------------------------
                    // ADIM 2: Bu Öğrenciye 3 Farklı Ders Ekleme (TBLNOTLAR Tablosuna)
                    // -----------------------------------------------------------
                    int[] dersIDleri = { 1, 2, 3 };

                    foreach (var dersId in dersIDleri)
                    {
                        TBLNOTLAR yeniNot = new TBLNOTLAR();
                        yeniNot.OGRENCI = yeniOgrenci.OgrenciID; // Az önce oluşan ID'yi kullanıyoruz
                        yeniNot.DERS = dersId;
                        yeniNot.SINAV1 = 0; // Başlangıç notları
                        yeniNot.SINAV2 = 0;
                        yeniNot.SINAV3 = 0;
                        yeniNot.DURUM = false;

                        db.TBLNOTLAR.Add(yeniNot);
                    }

                    // Notları kaydet
                    db.SaveChanges();

                    // -----------------------------------------------------------
                    // ADIM 3: (COMMIT)
                    // -----------------------------------------------------------
                    // Buraya kadar hata olmadıysa tüm işlemleri onayla
                    trans.Commit();

                    MessageBox.Show($"İşlem Başarılı!\nÖğrenci (ID: {yeniOgrenci.OgrenciID}) ve 3 ders kaydı eklendi.");

                    // Listeyi yenile
                    btnNotListele_Click(sender, e);
                }
                catch (Exception ex)
                {
                    // Herhangi bir adımda hata olursa her şeyi geri al (ROLLBACK)
                    trans.Rollback();
                    MessageBox.Show("Hata oluştu, tüm işlemler geri alındı.\nSebep: " + ex.Message);
                }
            }
        }

        // ================================================================
        // SORU 42: TransactionScope ile Toplu Not Güncelleme
        // ================================================================
        private void btnTopluGuncelle_Click(object sender, EventArgs e)
        {// 1. ADIM: Önce TextBox'lara girilen verileri kontrol edelim ve alalım
            int yeniS1, yeniS2, yeniS3;

            if (!int.TryParse(txtSinav1.Text, out yeniS1) ||
                !int.TryParse(txtSinav2.Text, out yeniS2) ||
                !int.TryParse(txtSinav3.Text, out yeniS3))
            {
                MessageBox.Show("Lütfen Sınav kutucuklarına sadece SAYI giriniz!");
                return; // İşlemi durdur
            }

            // 2. ADIM: Seçili öğrencileri listeye ekleyelim
            List<NotGuncellemeModel> guncellenecekler = new List<NotGuncellemeModel>();

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden en az bir öğrenci seçiniz.");
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    try
                    {
                        // Sadece ID'yi Grid'den alıyoruz. 
                        int id = Convert.ToInt32(row.Cells[0].Value);

                        // Notları artık Grid'den DEĞİL, yukarıda okuduğumuz kutucuklardan alıyoruz
                        decimal ort = (decimal)(yeniS1 + yeniS2 + yeniS3) / 3;
                        bool durum = ort >= 50;

                        guncellenecekler.Add(new NotGuncellemeModel
                        {
                            NotID = id,
                            Sinav1 = yeniS1, // Kutudan gelen veri
                            Sinav2 = yeniS2, // Kutudan gelen veri
                            Sinav3 = yeniS3, // Kutudan gelen veri
                            Ortalama = ort,
                            Durum = durum
                        });
                    }
                    catch
                    {
                        continue;
                    }
                }
            }

            // 3. ADIM: Veritabanına Kayıt (Transaction)
            if (guncellenecekler.Count > 0)
            {
                try
                {
                    Soru42Cozumu islem = new Soru42Cozumu();
                    islem.NotlariKaydet(guncellenecekler);

                    MessageBox.Show("Seçilen " + guncellenecekler.Count + " kaydın notları başarıyla değiştirildi!");

                    // Güncel halini görmek için listeyi yenilemek isteyebilirsin:
                    // btnListele.PerformClick(); veya Listele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        // ================================================================
        // SORU 43: Çok Tablolu Transaction İşlemi
        // ================================================================
        private void btnCokTabloluIslem_Click(object sender, EventArgs e)
        {
            // 1. Grid'den çoklu seçim yapılmış mı kontrol et
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek öğrencileri seçiniz (CTRL tuşu ile birden fazla seçebilirsiniz).");
                return;
            }

            // 2. Seçili satırlardaki Öğrenci ID'lerini bir listeye doldur
            List<int> silineceklerListesi = new List<int>();

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                if (!row.IsNewRow) // Boş satır değilse
                {
                    try
                    {
                        int id = Convert.ToInt32(row.Cells[0].Value);
                        silineceklerListesi.Add(id);
                    }
                    catch
                    {
                        continue; // Okuma hatası olursa o satırı geç
                    }
                }
            }

            // 3. Kullanıcıdan Onay Al
            DialogResult onay = MessageBox.Show(
                $"Seçilen {silineceklerListesi.Count} adet öğrenciyi, notlarını ve kayıtlarını tamamen silmek istiyor musunuz?",
                "Toplu Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    // Sınıfı çağır ve listeyi gönder
                    Soru43Cozumu islem = new Soru43Cozumu();
                    islem.TopluOgrenciSil(silineceklerListesi);

                    MessageBox.Show("İşlem Başarılı! Seçilen tüm öğrenciler ve notları silindi.");

                    btnOgrenciListele.PerformClick(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ================================================================
        // SORU 44: Transaction + SP Birlikte Kullanımı
        // ================================================================
        private void btnSpTransaction_Click(object sender, EventArgs e)
        {
            // 1. Öğrenci seçili mi kontrol et
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen öğrenci listesinden silinecek kişiyi seçiniz.");
                return;
            }

            // 2. ID'yi al (Öğrenci Tablosundaki 0. sütun ID varsayıyoruz)
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

            DialogResult onay = MessageBox.Show(id + " nolu öğrenciyi Stored Procedure kullanarak tamamen silmek istiyor musunuz?",
                                                "SP ile Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    // Sınıfı çağır
                    Soru44Cozumu islem = new Soru44Cozumu();
                    islem.SpIleGuvenliSilme(id);

                    MessageBox.Show("İşlem Başarılı!\nSP çalıştı, notlar silindi, öğrenci silindi, kulüp güncellendi.");

                    // Listeyi Yenile (Buton ismin btnOgrenciListele ise)
                    // btnOgrenciListele.PerformClick();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ================================================================
        // SORU 45: Transaction + Validation + File Check
        // ================================================================
        private void btnFotoGuncelle_Click(object sender, EventArgs e)
        {
            // 1. Seçim Kontrolü
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen fotoğrafını güncelleyeceğiniz öğrenciyi seçiniz.");
                return;
            }

            // 2. Dosya Yolu Kontrolü
            if (string.IsNullOrWhiteSpace(txtFotoYolu.Text))
            {
                MessageBox.Show("Lütfen dosya yolunu giriniz (Örn: C:\\resim.jpg).");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
            string girilenYol = txtFotoYolu.Text;

            try
            {
                Soru45Cozumu islem = new Soru45Cozumu();

                // İşlemi başlatıyoruz
                islem.FotoYolunuGuncelle(id, girilenYol);

                MessageBox.Show("İşlem Başarılı! Dosya doğrulandı ve veritabanı güncellendi.");

                // Listeyi yenile
                btnOgrenciListele.PerformClick();
            }
            catch (Exception ex)
            {
                // Eğer dosya yoksa buraya düşecek ve hata mesajını gösterecek
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}