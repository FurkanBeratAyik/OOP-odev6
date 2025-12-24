using System;
using System.IO; // Dosya işlemleri (File.Exists) için zorunlu
using System.Linq;
using System.Data.Entity;

namespace finalOdevi
{
    public class Soru45Cozumu
    {
        public void FotoYolunuGuncelle(int ogrenciId, string dosyaYolu)
        {
            using (var db = new dbSinavOgrenciEntities())
            {
                // Transaction Başlat
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. ADIM: İş Mantığı Kontrolü (Validation)
                        // Veritabanına dokunmadan önce dosya gerçekten diskte var mı bakıyoruz.
                        if (!File.Exists(dosyaYolu))
                        {
                            // Dosya yoksa hata fırlat. Bu hata catch bloğuna düşer ve Rollback olur.
                            throw new FileNotFoundException("Belirtilen yolda dosya bulunamadı! İşlem iptal ediliyor.");
                        }

                        // 2. ADIM: Dosya varsa veritabanı işlemini yap
                        var ogrenci = db.TBLOGRENCI.Find(ogrenciId);
                        if (ogrenci != null)
                        {
                            // Fotoğraf yolunu güncelle 
                            ogrenci.OgrenciFoto = dosyaYolu;

                            db.SaveChanges(); // Veritabanına kaydet (ama henüz onaylamadık)
                        }
                        else
                        {
                            throw new Exception("Öğrenci bulunamadı.");
                        }

                        // 3. ADIM: Her şey yolundaysa onayla (COMMIT)
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Hata varsa (Dosya yoksa veya DB hatası varsa) her şeyi geri al (ROLLBACK)
                        transaction.Rollback();

                        // Hatayı kullanıcıya göstermek için yukarı fırlat
                        throw new Exception("Güncelleme Başarısız: " + ex.Message);
                    }
                }
            }
        }
    }
}