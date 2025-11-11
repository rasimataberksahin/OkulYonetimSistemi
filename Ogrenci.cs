using System;
using System.Collections.Generic;

namespace OkulYonetimUygulamasi
{
    // Bu sınıf, her bir öğrencinin bilgilerini temsil eder.
    // Öğrencinin kimlik bilgileri, akademik durumu, adresi ve kitap/not kayıtlarını içerir.
    internal class Ogrenci
    {
        // -------------------- TEMEL BİLGİLER -------------------- //
        public int No { get; set; }               // Öğrencinin numarası (benzersiz)
        public string Ad { get; set; }            // Adı
        public string Soyad { get; set; }         // Soyadı
        public DateTime DogumTarihi { get; set; } // Doğum tarihi
        public float Ortalama { get; set; }       // Hesaplanan ortalama
        public SUBE Sube { get; set; }            // Şubesi (A/B/C)
        public CINSIYET Cinsiyet { get; set; }    // Cinsiyeti
        public Adres Adresi { get; set; }         // Öğrencinin adresi



        // -------------------- İLİŞKİLİ VERİLER -------------------- //
        public List<DersNotu> Notlar { get; set; } = new List<DersNotu>(); // Öğrencinin ders notları
        public List<string> Kitaplar { get; set; } = new List<string>();   // Öğrencinin okuduğu kitaplar


        // ToString metodu, listeleme işlemlerinde öğrenciyi düzenli biçimde ekrana yazdırır.
        public override string ToString()
        {
            string dogum = DogumTarihi.ToString("dd.MM.yyyy");
            string adres = Adresi != null ? $"{Adresi.Il}/{Adresi.Ilce}" : "Adres Yok";
            return $"{No,-5} | {Ad,-10} {Soyad,-12} | {Sube,-2} | {Cinsiyet,-6} | {dogum,-10} | {adres}";
        }
    }


    // -------------------- ENUMERASYONLAR -------------------- //
    public enum SUBE
    {
        Empty, A, B, C
    }

    public enum CINSIYET
    {
        Empty, Kiz, Erkek
    }
}
