using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions; // TransactionScope için zorunlu

namespace finalOdevi //42. soru
{
    public class Soru42Cozumu
    {
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=dbSinavOgrenci;Integrated Security=True"; // Bağlantı

        public void NotlariKaydet(List<NotGuncellemeModel> notListesi)
        {
            // TransactionScope başlatıyoruz
            using (TransactionScope scope = new TransactionScope())
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (var kayit in notListesi)
                    {
                        // TBLNOTLAR
                        string sorgu = @"UPDATE TBLNOTLAR
                                         SET SINAV1=@s1, SINAV2=@s2, SINAV3=@s3, ORTALAMA=@ort, DURUM=@durum 
                                         WHERE NOTID=@id";

                        using (SqlCommand command = new SqlCommand(sorgu, connection))
                        {
                            command.Parameters.AddWithValue("@s1", kayit.Sinav1);
                            command.Parameters.AddWithValue("@s2", kayit.Sinav2);
                            command.Parameters.AddWithValue("@s3", kayit.Sinav3);
                            command.Parameters.AddWithValue("@ort", kayit.Ortalama);
                            command.Parameters.AddWithValue("@durum", kayit.Durum);
                            command.Parameters.AddWithValue("@id", kayit.NotID);

                            command.ExecuteNonQuery();
                        }
                    }
                }
                scope.Complete(); // Hata çıkmazsa işlemi onayla
            }
        }
    }

    // Veri taşıyıcı model (DTO)
    public class NotGuncellemeModel
    {
        public int NotID { get; set; } // Güncelleme anahtarımız bu
        public int Sinav1 { get; set; }
        public int Sinav2 { get; set; }
        public int Sinav3 { get; set; }
        public decimal Ortalama { get; set; } 
        public bool Durum { get; set; }
    }
}