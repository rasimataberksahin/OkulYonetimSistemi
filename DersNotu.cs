using System;

namespace OkulYonetimUygulamasi
{
    // Her bir dersin adını ve notunu tutar.
    // Öğrencinin not listesinde, her ders bu sınıftan bir nesneyle temsil edilir.
    internal class DersNotu
    {
        public string DersAdi { get; set; } // Ders adı
        public int Not { get; set; }        // Not değeri


        // Yapıcı metot (constructor): ders adı ve not girilerek nesne oluşturulur.
        public DersNotu(string dersAdi, int not)
        {
            DersAdi = dersAdi;
            Not = not;
        }


        // ToString metodu, öğrencinin not listesinde düzgün görüntüleme sağlar.
        public override string ToString()
        {
            return $"{DersAdi,-15} : {Not}";
        }
    }
}
