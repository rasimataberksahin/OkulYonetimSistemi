using System;
using System.Collections.Generic;
using System.Linq;

namespace OkulYonetimUygulamasi
{
    //-----------------------------------//
    // ----------- OKUL.CS --------------//
    //-----------------------------------//
    /*
     *  BU SINIFIN AMACI:
     *  --------------------------------
     *  Okul.cs sınıfı, okul sisteminin "iş mantığı (business logic)" katmanıdır.
     *  Program.cs kullanıcıyla etkileşimi sağlarken,
     *  Okul.cs öğrenci verilerini yönetir (veri yönetimi, ekleme, silme, güncelleme,
     *  adres gir, kitap ekle, not gir, listeleme işlemleri, not ve ortalama raporları, ekstra raporlar).
     *  
     *  Kısacası: Program.cs “arayüz” — Okul.cs “beyin”dir.
     *  Tüm veri işlemleri burada gerçekleşir.
     */

    internal class Okul
    {

        public List<Ogrenci> Ogrenciler = new List<Ogrenci>(); // Okuldaki tüm öğrencilerin tutulduğu ana koleksiyon.

        //-----------------------------------//
        // ------- SAHTE VERİ YÜKLEME -------//
        //-----------------------------------//
        /*
         * Uygulama ilk açıldığında test verisi ekler.
         * Gerçek veri olmadan sistemin çalışmasını test etmek içindir.
         */
        public void SahteVeriYukle()// program açıldığında boş gözükmesin diye.
        {
            // Örnek öğrenciler
            OgrenciEkle(1, "Rümeysa", "Yılmaz", new DateTime(2005, 5, 4), CINSIYET.Erkek, SUBE.A);
            OgrenciEkle(2, "Fatih", "Demir", new DateTime(2006, 3, 12), CINSIYET.Kiz, SUBE.A);
            OgrenciEkle(3, "Oğuzhan", "Yalçın", new DateTime(2004, 11, 21), CINSIYET.Erkek, SUBE.B);
            OgrenciEkle(4, "Merve", "Bağcı", new DateTime(2005, 1, 1), CINSIYET.Kiz, SUBE.C);
            OgrenciEkle(5, "Ataberk", "Şahin", new DateTime(2004, 9, 2), CINSIYET.Erkek, SUBE.B);

            // Adres bilgileri
            OgrencininAdresiniGir(1, "İstanbul", "Beşiktaş");
            OgrencininAdresiniGir(2, "Ankara", "Çankaya");
            OgrencininAdresiniGir(3, "İstanbul", "Kadıköy");
            OgrencininAdresiniGir(4, "İzmir", "Konak");
            OgrencininAdresiniGir(5, "İstanbul", "Üsküdar");

            // Notlar
            NotEkle(1, "Matematik", 90);
            NotEkle(1, "Fizik", 85);
            NotEkle(2, "Türkçe", 95);
            NotEkle(3, "Fizik", 50);
            NotEkle(4, "Biyoloji", 100);
            NotEkle(5, "Matematik", 60);

            // Kitaplar
            OgrencininKitapEkle(1, "Suç ve Ceza");
            OgrencininKitapEkle(2, "Küçük Prens");
            OgrencininKitapEkle(3, "Şeker Portakalı");
            OgrencininKitapEkle(4, "İnce Memed");
        }


        //-----------------------------------//
        // ------- ÖĞRENCİ EKLEME -----------//
        //-----------------------------------//
        public void OgrenciEkle(int no, string ad, string soyad, DateTime dogum, CINSIYET cinsiyet, SUBE sube)
        {
            if (Ogrenciler.Any(o => o.No == no))//öğrenciler listesindeki herhangi bir öğrencinin numarası, girilen numaraya denkse; ekleme yapılamaz.
            {
                // Eğer bu numarada öğrenci varsa ekleme yapılmaz.
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bu numarada öğrenci zaten var.");
                Console.ResetColor();
                return;
            }

            // yukardaki şarttan geçtiyse yeni bir öğrenci nesnesi oluşturulur.
            // Nesne oluşturulurken "object initializer" (özelliklerle birlikte tanımlama) kullandım. böylece ogr.diye teker teker yazmama gerek kalmadı.(daha okunabilir ve temiz bir hale geldi.)
            Ogrenci ogr = new Ogrenci
            {
                No = no,
                Ad = ad,
                Soyad = soyad,
                DogumTarihi = dogum,
                Cinsiyet = cinsiyet,
                Sube = sube,
                Adresi = null
            };

            Ogrenciler.Add(ogr);// Oluşturulan öğrenci nesnesi okulun ana öğrenci listesine eklenir.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Öğrenci başarıyla eklendi.");
            Console.ResetColor();
        }


        //-----------------------------------//
        // ------- ÖĞRENCİ GÜNCELLEME -------//
        //-----------------------------------//
        public void OgrenciGuncelle(int no, string yeniAd, string yeniSoyad, SUBE? yeniSube) // Öğrenci numarasına göre bilgileri günceller
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no); //eğer bu o adlı öğrencinin No değeri, aradığım no parametresine eşitse onu bul.
            if (ogr == null) // Eğer öğrenci yoksa
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(yeniAd)) // Ad boş değilse
                ogr.Ad = yeniAd; // Yeni adı atar

            if (!string.IsNullOrWhiteSpace(yeniSoyad)) // Soyad boş değilse
                ogr.Soyad = yeniSoyad; // Yeni soyadı atar

            if (yeniSube.HasValue) // Şube değeri girilmişse
                ogr.Sube = yeniSube.Value; // Şubeyi günceller

            Console.WriteLine("Öğrenci bilgileri güncellendi."); // İşlemin başarıyla tamamlandığını bildirir
        }



        //-----------------------------------//
        // ------- ÖĞRENCİ SİLME ------------//
        //-----------------------------------//
        public void OgrenciSil(int no)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no);//eğer aradığım o numaralı öğrencinin numarası girilen no ile uyuşuyosa döngüye başlıycaz. 
            if (ogr == null)
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            Ogrenciler.Remove(ogr);
            Console.WriteLine("Öğrenci sistemden silindi.");
        }


        //-----------------------------------//
        // ------- ADRES / KİTAP / NOT -------//
        //-----------------------------------//
        /*
         * Öğrencinin alt bilgilerini (adres, kitap, not) yöneten metotlar.
         * Her biri öğrenciye ulaşır, ilgili bilgiyi ekler veya günceller.
         */

        public void OgrencininAdresiniGir(int no, string il, string ilce)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no);
            if (ogr == null)
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            ogr.Adresi = new Adres { Il = il, Ilce = ilce };
            Console.WriteLine("Adres bilgisi eklendi.");
        }

        public void OgrencininKitapEkle(int no, string kitap)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no);
            if (ogr == null)
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            ogr.Kitaplar.Add(kitap);
            Console.WriteLine("Kitap kaydedildi.");
        }

        public void NotEkle(int no, string ders, int not)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no);
            if (ogr == null)
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            ogr.Notlar.Add(new DersNotu(ders, not));
            Console.WriteLine("Not eklendi.");
        }


        //-----------------------------------//
        // ------- LİSTELEME İŞLEMLERİ ------//
        //-----------------------------------//
        /*
         * Farklı kriterlere göre (şube, cinsiyet, tarih vb.)
         * öğrenci listelerini ekrana yazdırır.
         */

        //-----------------------------------//
        // ------- TÜM ÖĞRENCİLERİ LİSTELE -//
        //-----------------------------------//
        /*
         * Bu metot, okul sistemindeki tüm öğrencileri
         * hizalı, sabit genişlikli ve görsel olarak düzenli biçimde listeler.
         * Uzun isimler tabloyu bozmaz; gerekirse otomatik olarak kısaltılır (...).
         */
        public void ListeleButunOgrenciler()
        {
            if (!Ogrenciler.Any())
            {
                Console.WriteLine("Sistemde öğrenci bulunmamaktadır.");
                return;
            }

            // Başlık kısmı
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                             ÖĞRENCİ LİSTESİ                                 ║");
            Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            // Sütun başlıkları
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"No",-4} {"Ad Soyad",-35} {"Şube",-6} {"Cinsiyet",-10} {"Doğum Tarihi",-12}");// sayılar burada kaç karakter yer kapladığını anlatıyo.
            Console.ResetColor();

            // Öğrencileri sırayla listeler
            foreach (var o in Ogrenciler.OrderBy(x => x.No))
            {
                // Uzun isimleri kısaltma
                string adSoyad = $"{o.Ad} {o.Soyad}";
                if (adSoyad.Length > 35)
                    adSoyad = adSoyad.Substring(0, 32) + "..."; // 32 + 3 = 35 karakter  bu şekilde yapmamın sebebi; çok çok uzun bir isim girildiğinde kyma yaşanması istememem

                // Satırı hizalı biçimde yazdır
                Console.WriteLine($"{o.No,-4} {adSoyad,-35} {o.Sube,-6} {o.Cinsiyet,-10} {o.DogumTarihi:dd.MM.yyyy}");
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.ResetColor();
        }


        //------------------------------//
        //--- LİSTELEME METOTLARI -----//
        //------------------------------//

        // Şubeye göre öğrenci listeler (örnek: sadece A şubesi öğrencileri)
        public void ListeleSubeyeGore(SUBE sube)
        {
            var liste = Ogrenciler.Where(o => o.Sube == sube); // Belirtilen şubedeki öğrencileri filtreler
            if (!liste.Any()) // Eğer o şubede hiç öğrenci yoksa
            {
                Console.WriteLine("Bu şubede öğrenci bulunmamaktadır.");
                return;
            }

            foreach (var o in liste) // Eşleşen her öğrenciyi sırayla yazdırır
                Console.WriteLine($"{o.No} - {o.Ad} {o.Soyad}");
        }


        // Cinsiyete göre öğrenci listeler (Kız veya Erkek)
        public void ListeleCinsiyeteGore(CINSIYET cinsiyet)
        {
            var liste = Ogrenciler.Where(o => o.Cinsiyet == cinsiyet); // İstenen cinsiyetteki öğrencileri seçer
            if (!liste.Any()) // Eğer o cinsiyette öğrenci yoksa
            {
                Console.WriteLine("Bu cinsiyette öğrenci yok.");
                return;
            }

            foreach (var o in liste) // Uyan her öğrenciyi ekrana yazdırır
                Console.WriteLine($"{o.No} - {o.Ad} {o.Soyad}");
        }


        // Girilen tarihten sonra doğan öğrencileri listeler
        public void ListeleTarihtenSonraDoganlar(DateTime tarih)
        {
            var liste = Ogrenciler.Where(o => o.DogumTarihi > tarih); // Doğum tarihi girilen tarihten büyük olanları bulur
            if (!liste.Any()) // Eğer bulunmazsa
            {
                Console.WriteLine("Bu tarihten sonra doğan öğrenci bulunamadı.");
                return;
            }

            foreach (var o in liste) // Bulunanları tarihleriyle birlikte listeler
                Console.WriteLine($"{o.Ad} {o.Soyad} - {o.DogumTarihi:dd.MM.yyyy}");
        }


        // Öğrencileri illere ve ilçelere göre sıralı şekilde listeler
        public void ListeleIllereGore()
        {
            var liste = Ogrenciler.Where(o => o.Adresi != null)
                                  .OrderBy(o => o.Adresi.Il)
                                  .ThenBy(o => o.Adresi.Ilce);

            if (!liste.Any())
            {
                Console.WriteLine("Adres bilgisi olan öğrenci yok.");
                return;
            }

            foreach (var o in liste)
                Console.WriteLine($"{o.Adresi.Il,-10} {o.Adresi.Ilce,-10} -> {o.No} {o.Ad} {o.Soyad}");
        }


        //-----------------------------------//
        // ------- NOT RAPORLARI ------------//
        //-----------------------------------//
        /*
         * Notlara göre sıralama, ortalama hesaplama,
         * en yüksek ve düşük ortalamalı öğrencilerin listesi.
         */

        // En yüksek ortalamalı ilk 5 öğrenciyi listeler
        public void EnYuksekNotluIlk5()
        {
            var liste = Ogrenciler
                .Where(o => o.Notlar.Any()) // notu olan öğrencileri al
                .Select(o => new { Ogrenci = o, Ortalama = o.Notlar.Average(n => n.Not) }) // ortalama hesapla
                .OrderByDescending(x => x.Ortalama) // yüksekten düşüğe sırala
                .Take(5); // ilk 5 öğrenciyi al

            Console.WriteLine("En yüksek ortalamalı 5 öğrenci:");
            foreach (var o in liste)
                Console.WriteLine($"{o.Ogrenci.Ad} {o.Ogrenci.Soyad} -> {o.Ortalama:F2}");
        }

        // En düşük ortalamalı ilk 3 öğrenciyi listeler
        public void EnDusukNotluIlk3()
        {
            var liste = Ogrenciler
                .Where(o => o.Notlar.Any()) // notu olan öğrencileri al
                .Select(o => new { Ogrenci = o, Ortalama = o.Notlar.Average(n => n.Not) }) // ortalama hesapla
                .OrderBy(x => x.Ortalama) // düşükten yükseğe sırala
                .Take(3); // ilk 3 öğrenciyi al

            Console.WriteLine("En düşük ortalamalı 3 öğrenci:");
            foreach (var o in liste)
                Console.WriteLine($"{o.Ogrenci.Ad} {o.Ogrenci.Soyad} -> {o.Ortalama:F2}");
        }

        // Girilen numaralı öğrencinin ortalamasını gösterir
        public void OgrencininOrtalamasiniGoster(int no)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no); // numaraya göre bul
            if (ogr == null || !ogr.Notlar.Any()) // öğrenci yoksa veya not girmemişse
            {
                Console.WriteLine("Öğrenci bulunamadı veya notu yok.");
                return;
            }

            double ort = ogr.Notlar.Average(n => n.Not); // ortalama hesapla
            Console.WriteLine($"{ogr.Ad} {ogr.Soyad} ortalaması: {ort:F2}");
        }

        // Şubenin genel not ortalamasını gösterir
        public void SubeninOrtalamasiniGoster(SUBE sube)
        {
            var liste = Ogrenciler
                .Where(o => o.Sube == sube && o.Notlar.Any()) // o şubedeki notu olan öğrenciler
                .Select(o => o.Notlar.Average(n => n.Not)); // her öğrencinin ortalamasını al

            if (!liste.Any()) // hiç not yoksa
            {
                Console.WriteLine("Bu şubede notu olan öğrenci yok.");
                return;
            }

            Console.WriteLine($"{sube} şubesinin ortalaması: {liste.Average():F2}"); // genel ortalamayı yaz
        }


        //-----------------------------------//
        // ------- DETAYLI LİSTELER ---------//
        //-----------------------------------//

        // Girilen numaralı öğrencinin tüm notlarını listeler
        public void ListeleOgrencininNotlari(int no)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no); // öğrenci numarasına göre bul
            if (ogr == null) // öğrenci yoksa
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            if (!ogr.Notlar.Any()) // hiç not girmemişse
            {
                Console.WriteLine("Bu öğrencinin notu yok.");
                return;
            }

            Console.WriteLine($"{ogr.Ad} {ogr.Soyad} adlı öğrencinin notları:");
            foreach (var n in ogr.Notlar) // her dersi ve notunu yazdır
                Console.WriteLine($"- {n.DersAdi}: {n.Not}");
        }

        // Öğrencinin kitap listesini gösterir
        public void ListeleOgrencininKitaplari(int no)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no); // öğrenci numarasına göre bul
            if (ogr == null)
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            if (!ogr.Kitaplar.Any()) // hiç kitap eklenmemişse
            {
                Console.WriteLine("Bu öğrencinin kitap kaydı yok.");
                return;
            }

            Console.WriteLine($"{ogr.Ad} {ogr.Soyad} adlı öğrencinin kitap listesi:");
            foreach (var k in ogr.Kitaplar) // tüm kitapları sırayla yazdır
                Console.WriteLine("- " + k);
        }

        // Şubedeki en yüksek ortalamalı ilk 5 öğrenciyi listeler
        public void SubedekiEnYuksekNotluIlk5(SUBE sube)
        {
            var liste = Ogrenciler
                .Where(o => o.Sube == sube && o.Notlar.Any()) // belirtilen şubedeki notu olan öğrencileri seç
                .Select(o => new { Ogrenci = o, Ortalama = o.Notlar.Average(n => n.Not) }) // ortalama hesapla
                .OrderByDescending(x => x.Ortalama) // azalan sıraya göre sırala
                .Take(5); // ilk 5 öğrenciyi al

            if (!liste.Any()) // eğer sonuç yoksa
            {
                Console.WriteLine("Bu şubede notu olan öğrenci yok.");
                return;
            }

            Console.WriteLine($"{sube} şubesindeki en yüksek ortalamalı 5 öğrenci:");
            foreach (var x in liste)
                Console.WriteLine($"{x.Ogrenci.Ad} {x.Ogrenci.Soyad} - Ortalama: {x.Ortalama:F2}");
        }

        // Şubedeki en düşük ortalamalı ilk 3 öğrenciyi listeler
        public void SubedekiEnDusukNotluIlk3(SUBE sube)
        {
            var liste = Ogrenciler
                .Where(o => o.Sube == sube && o.Notlar.Any()) // o şubedeki notu olan öğrencileri seç
                .Select(o => new { Ogrenci = o, Ortalama = o.Notlar.Average(n => n.Not) }) // ortalamayı hesapla
                .OrderBy(x => x.Ortalama) // küçükten büyüğe sırala
                .Take(3); // ilk 3 öğrenciyi al

            if (!liste.Any())
            {
                Console.WriteLine("Bu şubede notu olan öğrenci yok.");
                return;
            }

            Console.WriteLine($"{sube} şubesindeki en düşük ortalamalı 3 öğrenci:");
            foreach (var x in liste)
                Console.WriteLine($"{x.Ogrenci.Ad} {x.Ogrenci.Soyad} - Ortalama: {x.Ortalama:F2}");
        }

        // Girilen öğrencinin son okuduğu kitabı gösterir
        public void OgrencininSonKitabiniGoster(int no)
        {
            var ogr = Ogrenciler.FirstOrDefault(o => o.No == no); // öğrenci numarasına göre bul
            if (ogr == null)
            {
                Console.WriteLine("Öğrenci bulunamadı.");
                return;
            }

            if (!ogr.Kitaplar.Any()) // kitap listesi boşsa
            {
                Console.WriteLine("Bu öğrencinin kitap kaydı yok.");
                return;
            }

            Console.WriteLine($"{ogr.Ad} {ogr.Soyad} öğrencisinin son okuduğu kitap: {ogr.Kitaplar.Last()}");
        }


        //-----------------------------------//
        // ----- MEVCUT ÖĞRENCİLERİ GÖSTER --//
        //-----------------------------------//
        /*
         * Tüm öğrencileri sade ve hizalı bir tablo halinde ekrana bastırır.
         * İşlem öncesinde kullanıcıya mevcut kayıtları hızlıca gösterir.
         */
        public void MevcutOgrencileriGoster()
        {
            if (!Ogrenciler.Any()) // sistemde hiç öğrenci yoksa
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Sistemde kayıtlı öğrenci bulunmamaktadır.");
                Console.ResetColor();
                return;
            }

            // Başlık (pembe kutu tasarımı)
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╔═════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                MEVCUT ÖĞRENCİLER LİSTESİ (İŞLEM ÖNCESİ)             ║");
            Console.WriteLine("╚═════════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            // Renkli tablo başlıkları
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"No",-4} {"Ad Soyad",-28} {"Şube",-6} {"Cinsiyet",-10} {"Doğum Tarihi",-12}");
            Console.ResetColor();
            Console.WriteLine(new string('-', 70));

            // Öğrenci listesini yazdır (numaraya göre sırala)
            foreach (var o in Ogrenciler.OrderBy(x => x.No))
            {
                string adSoyad = $"{o.Ad} {o.Soyad}"; // ad + soyad birleştir
                if (adSoyad.Length > 28) // uzun isimler tabloyu taşırmasın
                    adSoyad = adSoyad.Substring(0, 25) + "..."; // 25 karakterden sonrası kesilir

                // Bilgileri hizalı şekilde göster
                Console.WriteLine($"{o.No,-4} {adSoyad,-28} {o.Sube,-6} {o.Cinsiyet,-10} {o.DogumTarihi:dd.MM.yyyy}");
            }

            Console.WriteLine(new string('-', 70)); // alt çizgi
            Console.WriteLine(); // bir satır boşluk bırak
        }



    }
}
