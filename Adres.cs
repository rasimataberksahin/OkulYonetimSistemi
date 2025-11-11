using System;

namespace OkulYonetimUygulamasi
{
    // Öğrencinin yaşadığı il ve ilçeyi temsil eder.
    // Her öğrenciye ait 1 adet Adres nesnesi bulunabilir.
    internal class Adres
    {
        public string Il { get; set; }   // Örn: İstanbul
        public string Ilce { get; set; } // Örn: Kadıköy

        public override string ToString()
        {
            return $"{Il}/{Ilce}";
        }
    }
}
