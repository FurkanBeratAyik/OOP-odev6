using System;
using System.Linq;
using System.Data.Entity; // Transaction için gerekli

namespace finalOdevi
{
    public class Soru44Cozumu
    {
        public void SpIleGuvenliSilme(int silinecekID)
        {
            using (var db = new dbSinavOgrenciEntities())
            {
                // EF Transaction Başlatıyoruz
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // SP'yi Çağırıyoruz.
                        // ExecuteSqlCommand, ham SQL komutu çalıştırmamızı sağlar.
                        // @p0 parametresi, silinecekID'yi temsil eder.
                        db.Database.ExecuteSqlCommand("exec sp_OgrenciyiTamamenSil @p0", silinecekID);

                        // Eğer SP sorunsuz çalışırsa işlemi onayla
                        db.SaveChanges(); // (SP zaten işi yaptı ama alışkanlık olarak dursun)
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // SP çalışırken veya bağlantıda bir sorun olursa Geri Al
                        transaction.Rollback();
                        throw new Exception("SP çalıştırılırken hata oluştu, işlem geri alındı.\nHata: " + ex.Message);
                    }
                }
            }
        }
    }
}