using System;

namespace OkulYonetimUygulamasi
{
    //-----------------------------------//
    // ----------- PROGRAM.CS -----------//
    //-----------------------------------//
    /*
     *  BU SINIFIN AMACI:
     *  --------------------------------
     *  Program.cs, okul yönetim sisteminin “arayüz” (user interface) katmanıdır.
     *  Kullanıcıyla doğrudan etkileşim kurar, menüleri gösterir,
     *  alınan seçimlere göre Okul.cs içindeki işlemleri tetikler.
     *  
     *  Kısacası:
     *  - Program.cs → Kullanıcı etkileşimi, menü yönetimi, giriş-çıkış işlemleri.
     *  
     *  Yani kullanıcı ne yaparsa (ekleme, silme, rapor vb.),
     *  asıl işlem Okul.cs’te yapılır; Program.cs sadece yönlendiricidir.
     */


    internal class Program
    {
        static Okul okul = new Okul(); // Okul sınıfından bir nesne oluşturuluyor.

        static void Main(string[] args)
        {
            okul.SahteVeriYukle();
            Uygulama();
        }
        //-----------------------------------//
        // ----------- MENU YAZ -------------//
        //-----------------------------------//
        static void MenuYaz()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║               OKUL YÖNETİM UYGULAMASI              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.ResetColor();

            // Menü maddelerini diziye almak daha düzenli olur
            string[] menuler =
            {
                "Bütün öğrencileri listele",
                "Şubeye göre öğrencileri listele",
                "Cinsiyetine göre öğrencileri listele",
                "Şu tarihten sonra doğan öğrencileri listele",
                "İllere göre öğrencileri listele",
                "Öğrencinin tüm notlarını listele",
                "Öğrencinin kitaplarını listele",
                "En yüksek notlu 5 öğrenciyi listele",
                "En düşük notlu 3 öğrenciyi listele",
                "Şubedeki en yüksek notlu 5 öğrenciyi listele",
                "Şubedeki en düşük notlu 3 öğrenciyi listele",
                "Öğrencinin ortalamasını gör",
                "Şubenin ortalamasını gör",
                "Öğrencinin son okuduğu kitabı gör",
                "Öğrenci ekle",
                "Öğrenci güncelle",
                "Öğrenci sil",
                "Adres gir",
                "Kitap gir",
                "Not gir"
            };

            // Menüleri sırayla yazdır
            for (int i = 0; i < menuler.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Cyan; // Sayı rengi (mavi ton)
                Console.Write($"{i + 1,2}");                 // Sayı hizalı (2 karakter)
                Console.ResetColor();
                Console.WriteLine($" - {menuler[i]}");       // Menü metni beyaz
            }

            // Çıkış seçeneği
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" X - Çıkış");
            Console.ResetColor();
        }

        //-----------------------------------//
        // ----------- UYGULAMA -------------//
        //-----------------------------------//
        static void Uygulama()
        {
            while (true)
            {
                Console.Clear();
                MenuYaz();

                Console.Write("\nYapmak istediğiniz işlemi seçiniz: ");
                string secim = Console.ReadLine()?.Trim().ToUpper();

                if (string.IsNullOrWhiteSpace(secim))
                {
                    Console.WriteLine(" Seçim boş bırakılamaz!");
                    continue;
                }

                if (secim == "X" || secim == "ÇIKIŞ" || secim == "CIKIS")
                {
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;
                }

                Console.WriteLine();

                try
                {
                    switch (secim)
                    {
                        case "1": okul.ListeleButunOgrenciler(); break;

                        case "2":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Şube (A/B/C): ");
                            if (!Enum.TryParse(Console.ReadLine()?.ToUpper(), out SUBE sube2))
                            {
                                Console.WriteLine(" Geçersiz şube girdiniz. (A, B veya C yazın)");
                                break;
                            }
                            okul.ListeleSubeyeGore(sube2);
                            break;

                        case "3":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Cinsiyet (Kiz/Erkek): ");
                            if (!Enum.TryParse(Console.ReadLine(), true, out CINSIYET cinsiyet3))
                            {
                                Console.WriteLine(" Geçersiz cinsiyet girdiniz!");
                                break;
                            }
                            okul.ListeleCinsiyeteGore(cinsiyet3);
                            break;

                        case "4":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Tarih (yyyy-aa-gg): ");
                            if (!DateTime.TryParse(Console.ReadLine(), out DateTime tarih))
                            {
                                Console.WriteLine(" Geçersiz tarih formatı. (örnek: 2002-09-02)");
                                break;
                            }
                            okul.ListeleTarihtenSonraDoganlar(tarih);
                            break;

                        case "5":
                            okul.MevcutOgrencileriGoster();
                            okul.ListeleIllereGore();
                            break;

                        case "6":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Öğrenci No: ");
                            if (!int.TryParse(Console.ReadLine(), out int no6))
                            {
                                Console.WriteLine(" Geçersiz numara girdiniz!");
                                break;
                            }
                            okul.ListeleOgrencininNotlari(no6);
                            break;

                        case "7":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Öğrenci No: ");
                            if (!int.TryParse(Console.ReadLine(), out int no7))
                            {
                                Console.WriteLine(" Geçersiz numara girdiniz!");
                                break;
                            }
                            okul.ListeleOgrencininKitaplari(no7);
                            break;

                        case "8": okul.MevcutOgrencileriGoster(); okul.EnYuksekNotluIlk5(); break;
                        case "9": okul.MevcutOgrencileriGoster(); okul.EnDusukNotluIlk3(); break;

                        case "10":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Şube (A/B/C): ");
                            if (!Enum.TryParse(Console.ReadLine()?.ToUpper(), out SUBE sube10))
                            {
                                Console.WriteLine(" Geçersiz şube girdiniz!");
                                break;
                            }
                            okul.SubedekiEnYuksekNotluIlk5(sube10);
                            break;

                        case "11":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Şube (A/B/C): ");
                            if (!Enum.TryParse(Console.ReadLine()?.ToUpper(), out SUBE sube11))
                            {
                                Console.WriteLine(" Geçersiz şube girdiniz!");
                                break;
                            }
                            okul.SubedekiEnDusukNotluIlk3(sube11);
                            break;

                        case "12":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Öğrenci No: ");
                            if (!int.TryParse(Console.ReadLine(), out int no12))
                            {
                                Console.WriteLine(" Geçersiz numara girdiniz!");
                                break;
                            }
                            okul.OgrencininOrtalamasiniGoster(no12);
                            break;

                        case "13":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Şube (A/B/C): ");
                            if (!Enum.TryParse(Console.ReadLine()?.ToUpper(), out SUBE sube13))
                            {
                                Console.WriteLine(" Geçersiz şube girdiniz!");
                                break;
                            }
                            okul.SubeninOrtalamasiniGoster(sube13);
                            break;

                        case "14":
                            okul.MevcutOgrencileriGoster();
                            Console.Write("Öğrenci No: ");
                            if (!int.TryParse(Console.ReadLine(), out int no14))
                            {
                                Console.WriteLine(" Geçersiz numara girdiniz!");
                                break;
                            }
                            okul.OgrencininSonKitabiniGoster(no14);
                            break;

                        case "15": 
                            okul.MevcutOgrencileriGoster(); OgrenciEkle(); 
                            break;
                        case "16": 
                            okul.MevcutOgrencileriGoster(); OgrenciGuncelle();
                            break;
                        case "17":
                            okul.MevcutOgrencileriGoster(); OgrenciSil();
                            break;
                        case "18":
                            okul.MevcutOgrencileriGoster(); AdresGir(); 
                            break;
                        case "19":
                            okul.MevcutOgrencileriGoster(); KitapGir();
                            break;
                        case "20":
                            okul.MevcutOgrencileriGoster(); NotGir();
                            break;

                        default:
                            Console.WriteLine(" Geçersiz seçim yaptınız!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // Beklenmeyen bir hata olsa bile program kapanmaz, mesaj verir.
                    Console.WriteLine($" Beklenmeyen hata: {ex.Message}");
                }

                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                Console.ReadKey();
            }
        }

        //-----------------------------------//
        // ------- ÖĞRENCİ EKLEME -----------//
        //-----------------------------------//
        static void OgrenciEkle()
        {
            Console.Write("No: ");
            if (!int.TryParse(Console.ReadLine(), out int no))
            {
                Console.WriteLine(" Geçersiz numara girdiniz.");
                return;
            }

            Console.Write("Ad: ");
            string ad = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine(" Ad boş olamaz.");
                return;
            }

            Console.Write("Soyad: ");
            string soyad = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(soyad))
            {
                Console.WriteLine(" Soyad boş olamaz.");
                return;
            }

            //  Ad ve soyadı biçimlendir → İlk harf büyük, diğerleri küçük
            ad = char.ToUpper(ad[0]) + ad.Substring(1).ToLower();
            soyad = char.ToUpper(soyad[0]) + soyad.Substring(1).ToLower();

            Console.Write("Doğum Tarihi (yyyy-aa-gg): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dogum))
            {
                Console.WriteLine(" Geçersiz tarih formatı.");
                return;
            }

            Console.Write("Cinsiyet (Kiz/Erkek): ");
            if (!Enum.TryParse(Console.ReadLine(), true, out CINSIYET cinsiyet))
            {
                Console.WriteLine(" Geçersiz cinsiyet.");
                return;
            }

            Console.Write("Şube (A/B/C): ");
            if (!Enum.TryParse(Console.ReadLine()?.ToUpper(), out SUBE sube))
            {
                Console.WriteLine(" Geçersiz şube.");
                return;
            }

            okul.OgrenciEkle(no, ad, soyad, dogum, cinsiyet, sube);
            Console.WriteLine($" {ad} {soyad} başarıyla eklendi!");
        }


        //-----------------------------------//
        // ------- ÖĞRENCİ GÜNCELLE ---------//
        //-----------------------------------//
        static void OgrenciGuncelle()
        {
            Console.Write("Öğrenci No: ");
            if (!int.TryParse(Console.ReadLine(), out int no))
            {
                Console.WriteLine(" Geçersiz numara girdiniz!");
                return;
            }

            Console.Write("Yeni Ad (boş geçilebilir): ");
            string ad = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(ad))
                ad = char.ToUpper(ad[0]) + ad.Substring(1).ToLower(); //ADI FORMATLA

            Console.Write("Yeni Soyad (boş geçilebilir): ");
            string soyad = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(soyad))
                soyad = char.ToUpper(soyad[0]) + soyad.Substring(1).ToLower(); //  Soyadı formatla

            Console.Write("Yeni Şube (A/B/C veya boş): ");
            string subeStr = Console.ReadLine()?.Trim().ToUpper();
            SUBE? sube = null;

            if (!string.IsNullOrWhiteSpace(subeStr))
            {
                if (!Enum.TryParse(subeStr, out SUBE parsedSube))
                {
                    Console.WriteLine(" Geçersiz şube girdiniz!");
                    return;
                }
                sube = parsedSube;
            }

            okul.OgrenciGuncelle(no, ad, soyad, sube);
            Console.WriteLine(" Öğrenci bilgileri başarıyla güncellendi!");
        }


        //-----------------------------------//
        // -------- ÖĞRENCİ SİLME -----------//
        //-----------------------------------//
        static void OgrenciSil()
        {
            Console.Write("Silinecek öğrenci no: ");
            okul.OgrenciSil(int.Parse(Console.ReadLine()));
        }

        //-----------------------------------//
        // ---------- ADRES GİR -------------//
        //-----------------------------------//
        static void AdresGir()
        {
            Console.Write("Öğrenci No: ");
            int no = int.Parse(Console.ReadLine());
            Console.Write("İl: ");
            string il = Console.ReadLine();
            Console.Write("İlçe: ");
            string ilce = Console.ReadLine();
            okul.OgrencininAdresiniGir(no, il, ilce);
        }

        //-----------------------------------//
        // ---------- KİTAP GİR -------------//
        //-----------------------------------//
        static void KitapGir()
        {
            Console.Write("Öğrenci No: ");
            int no = int.Parse(Console.ReadLine());
            Console.Write("Kitap Adı: ");
            string kitap = Console.ReadLine();
            okul.OgrencininKitapEkle(no, kitap);
        }

        //-----------------------------------//
        // ---------- NOT GİR ---------------//
        //-----------------------------------//
        static void NotGir()
        {
            Console.Write("Öğrenci No: ");
            int no = int.Parse(Console.ReadLine());
            Console.Write("Ders Adı: ");
            string ders = Console.ReadLine();
            Console.Write("Kaç not gireceksiniz: ");
            int adet = int.Parse(Console.ReadLine());

            for (int i = 1; i <= adet; i++)
            {
                Console.Write($"{i}. Not: ");
                int not = int.Parse(Console.ReadLine());
                okul.NotEkle(no, ders, not);
            }
        }
    }
}
