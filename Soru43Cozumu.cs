using System;
using System.Collections.Generic; // List için gerekli
using System.Linq;
using System.Data.Entity;

namespace finalOdevi
{
    public class Soru43Cozumu
    {
        // List<int> alıyoruz (Toplu Silme için)
        public void TopluOgrenciSil(List<int> silinecekIdListesi)
        {
            using (var db = new dbSinavOgrenciEntities())
            {
                // Transaction başlatıyoruz. Bu blok içindeki 100 işlemden 1'i bile hata verirse
                // hepsi iptal olur (Rollback).
                using (DbContextTransaction transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Listede gelen her bir ID için döngü kuruyoruz
                        foreach (int ogrId in silinecekIdListesi)
                        {
                            // 1. ADIM: O öğrencinin NOTLARINI bul ve sil
                            var notlar = db.TBLNOTLAR.Where(x => x.OGRENCI == ogrId).ToList();
                            if (notlar.Count > 0)
                            {
                                db.TBLNOTLAR.RemoveRange(notlar);
                            }

                            // 2. ADIM: Öğrenciyi bul
                            var ogrenci = db.TBLOGRENCI.Find(ogrId);
                            if (ogrenci != null)
                            {
                                // Kulüp ID'sini sakla (3. Adım için)
                                int? kulupId = ogrenci.KulupID;

                                // Öğrenciyi Sil
                                db.TBLOGRENCI.Remove(ogrenci);
                            }
                        }

                        // Döngü bitti, tüm silme emirleri verildi. Şimdi veritabanına yansıt.
                        db.SaveChanges();

                        // Hata çıkmadıysa onayla
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Herhangi bir satırda hata çıkarsa HİÇBİRİNİ silme, geri al.
                        transaction.Rollback();
                        throw new Exception("Toplu silme işlemi sırasında hata oluştu. İşlem iptal edildi.\nHata: " + ex.Message);
                    }
                }
            }
        }
    }
}