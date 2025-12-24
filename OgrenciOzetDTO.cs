using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalOdevi //40. soru
{
    // DTO: Data Transfer Object (Veri Transfer Nesnesi)
    // Veritabanı tablolarından bağımsız, sadece ekran için veri taşıyan sınıftır.
    public class OgrenciOzetDTO
    {
        public int ToplamDers { get; set; }
        public int GecenDers { get; set; }
        public int KalanDers { get; set; }
        public decimal GenelOrtalama { get; set; }
        public decimal EnYuksekNot { get; set; }
        public decimal EnDusukNot { get; set; }

        // Ekstra: Durum yorumu (Veritabanında yok, sınıfta üretiyoruz)
        public string BasariYorumu
        {
            get
            {
                return GenelOrtalama >= 50 ? "Başarılı" : "Riskli";
            }
        }
    }
}