using System;

namespace OgrenciNotSistemi
{
    internal class Program
    {
        // Sınıf düzeyinde değişken kapsamı (static alanlar / sabitler)
        const double VIZE_ORANI = 0.40;
        const double FINAL_ORANI = 0.60;
        const double GECME_NOTU = 50.0;
        const double FINAL_BARAJ = 45.0; // Geçmek için final notu 45'ten büyük olmalıdır
        const int MAKS_OGRENCI = 50;

        // Öğrenci verileri (bellekte dizilerde tutulur)
        static string[] ogrenciAdlari = new string[MAKS_OGRENCI];
        static string[] ogrenciNumaralari = new string[MAKS_OGRENCI];
        static double[,] notlar = new double[MAKS_OGRENCI, 2]; // [i, 0] = Vize, [i, 1] = Final
        static double[] ortalamalar = new double[MAKS_OGRENCI];
        static string[] harfNotlari = new string[MAKS_OGRENCI];
        static int ogrenciSayisi = 0;

        static void Main(string[] args)
        {
            Console.Title = "Öğrenci Ders Notu ve Başarı Analiz Otomasyonu";
            OrnekVerileriYukle();

            bool devam = true;
            while (devam)
            {
                MenuGoster();
                Console.Write("Seçiminiz (1-7): ");
                string secim = Console.ReadLine()?.Trim() ?? "";

                switch (secim)
                {
                    case "1":
                        OgrenciEkle();
                        break;
                    case "2":
                        TumOgrencileriListele();
                        break;
                    case "3":
                        OgrenciAra();
                        break;
                    case "4":
                        OrtalamayaGoreSirala();
                        break;
                    case "5":
                        SinifAnaliziniGoster();
                        break;
                    case "6":
                        OgrenciSil();
                        break;
                    case "7":
                        devam = false;
                        Console.WriteLine("\nProgramdan çıkılıyor. İyi çalışmalar!");
                        break;
                    default:
                        Console.WriteLine("\n[Uyarı] Lütfen 1 ile 7 arasında geçerli bir seçim yapınız.");
                        break;
                }

                if (devam)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basınız...");
                    Console.ReadKey();
                }
            }
        }

        // Başlangıçta test kolaylığı için 4 örnek kayıt yüklenir
        static void OrnekVerileriYukle()
        {
            KayitEkle("2618009001", "Ahmet Yılmaz", 70, 85);
            KayitEkle("2618009002", "Ayşe Demir", 75, 44);   // Ort: 56.40 ama Final >= 45 Sağlamadı -> FF (Kaldı)
            KayitEkle("2618009003", "Mehmet Kaya", 88, 94);
            KayitEkle("2618009004", "Zeynep Çelik", 30, 42);
        }

        static void MenuGoster()
        {
            Console.Clear();
            Console.WriteLine("=======================================================");
            Console.WriteLine("   ÖĞRENCİ DERS NOTU VE BAŞARI ANALİZ OTOMASYONU");
            Console.WriteLine("=======================================================");
            Console.WriteLine("1 - Yeni Öğrenci ve Not Ekle");
            Console.WriteLine("2 - Tüm Öğrencileri ve Harf Notlarını Listele");
            Console.WriteLine("3 - Öğrenci Ara (Numara veya Ad Soyad)");
            Console.WriteLine("4 - Ortalamaya Göre Sıralı Liste Getir");
            Console.WriteLine("5 - Genel Sınıf Analizi Raporu");
            Console.WriteLine("6 - Öğrenci Kaydı Sil");
            Console.WriteLine("7 - Çıkış");
            Console.WriteLine("-------------------------------------------------------");
        }

        // 1. Menü: Kullanıcıdan veri alıp doğrulama yapan metot
        static void OgrenciEkle()
        {
            if (ogrenciSayisi >= MAKS_OGRENCI)
            {
                Console.WriteLine("\n[Hata] Maksimum öğrenci kapasitesine ulaşıldı!");
                return;
            }

            Console.WriteLine("\n--- Yeni Öğrenci Kaydı ---");
            Console.Write("Öğrenci Numarası: ");
            string numara = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(numara))
            {
                Console.WriteLine("[Hata] Öğrenci numarası boş bırakılamaz.");
                return;
            }
            for (int i = 0; i < ogrenciSayisi; i++)
            {
            if (string.Equals(ogrenciNumaralari[i], numara,
                      StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("[Hata] Bu öğrenci numarası zaten kayıtlı.");
                return;
        }
}

            Console.Write("Adı Soyadı: ");
            string adSoyad = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(adSoyad))
            {
                Console.WriteLine("[Hata] Ad soyad boş bırakılamaz.");
                return;
            }

            double vize = GecerliNotAl("Vize Notu (0-100): ");
            double final = GecerliNotAl("Final Notu (0-100): ");

            KayitEkle(numara, adSoyad, vize, final);
            Console.WriteLine("\n[Başarılı] Öğrenci kaydı eklendi ve ortalama hesaplandı.");
            if (final <= FINAL_BARAJ)
            {
                Console.WriteLine($"[Bilgi] Final notu {FINAL_BARAJ}'ten büyük olmadığı için harf notu FF (Kaldı) olarak belirlendi.");
            }
        }

        // Sayısal veri ve aralık kontrolü (TryParse + döngü)
        static double GecerliNotAl(string mesaj)
        {
            double notDegeri;
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine()?.Trim() ?? "";
                if (double.TryParse(giris, out notDegeri) && notDegeri >= 0 && notDegeri <= 100)
                {
                    return notDegeri;
                }
                Console.WriteLine("[Uyarı] Lütfen 0 ile 100 arasında geçerli bir sayı giriniz.");
            }
        }

        static void KayitEkle(string numara, string adSoyad, double vize, double final)
        {
            ogrenciNumaralari[ogrenciSayisi] = numara.Trim();
            ogrenciAdlari[ogrenciSayisi] = adSoyad.Trim();
            notlar[ogrenciSayisi, 0] = vize;
            notlar[ogrenciSayisi, 1] = final;
            ortalamalar[ogrenciSayisi] = OrtalamaHesapla(vize, final);
            harfNotlari[ogrenciSayisi] = HarfNotuBelirle(ortalamalar[ogrenciSayisi], final);
            ogrenciSayisi++;
        }

        // Ağırlıklı ortalama hesaplayan değer döndüren metot
        static double OrtalamaHesapla(double vize, double final)
        {
            return Math.Round((vize * VIZE_ORANI) + (final * FINAL_ORANI), 2);
        }

        // Karar yapıları (if-else if) ile harf notu belirleme
        // Kriter: Final notu 45'ten büyük değilse (<= 45) doğrudan FF verilir
        static string HarfNotuBelirle(double ortalama, double final)
        {
            if (final <= FINAL_BARAJ)
                return "FF";
            else if (ortalama >= 90)
                return "AA";
            else if (ortalama >= 80)
                return "BA";
            else if (ortalama >= 70)
                return "BB";
            else if (ortalama >= 60)
                return "CB";
            else if (ortalama >= 50)
                return "CC";
            else if (ortalama >= 45)
                return "DC";
            else
                return "FF";
        }

        // 2. Menü: Listeleme
        static void TumOgrencileriListele()
        {
            Console.WriteLine("\n--- Kayıtlı Öğrenciler ---");
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Listelenecek öğrenci kaydı bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"{"No",-13} {"Ad Soyad",-20} {"Vize",6} {"Final",6} {"Ort.",7} {"Harf",5} {"Durum",-8}");
            Console.WriteLine(new string('-', 70));

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                string durum = (notlar[i, 1] > FINAL_BARAJ && ortalamalar[i] >= GECME_NOTU && harfNotlari[i] != "FF")
                    ? "Geçti"
                    : "Kaldı";
                Console.WriteLine($"{ogrenciNumaralari[i],-13} {ogrenciAdlari[i],-20} {notlar[i, 0],6:F1} {notlar[i, 1],6:F1} {ortalamalar[i],7:F2} {harfNotlari[i],5} {durum,-8}");
            }
        }

        // 3. Menü: String metotlarıyla arama
        static void OgrenciAra()
        {
            Console.Write("\nAranacak numara veya ad soyad: ");
            string aranan = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (string.IsNullOrEmpty(aranan))
            {
                Console.WriteLine("[Uyarı] Arama metni boş olamaz.");
                return;
            }

            bool bulundu = false;
            Console.WriteLine("\n--- Arama Sonuçları ---");
            for (int i = 0; i < ogrenciSayisi; i++)
            {
                if (ogrenciAdlari[i].ToUpper().Contains(aranan) ||
                    ogrenciNumaralari[i].ToUpper().Contains(aranan))
                {
                    string durum = (notlar[i, 1] > FINAL_BARAJ && ortalamalar[i] >= GECME_NOTU && harfNotlari[i] != "FF")
                        ? "Geçti"
                        : "Kaldı";
                    Console.WriteLine($"{ogrenciNumaralari[i]} - {ogrenciAdlari[i]} | Vize: {notlar[i, 0]:F1} | Final: {notlar[i, 1]:F1} | Ort: {ortalamalar[i]:F2} | Harf: {harfNotlari[i]} ({durum})");
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Aranan kritere uygun öğrenci bulunamadı.");
            }
        }

        // 4. Menü: Array.Sort ve Array.Reverse kullanarak ortalamaya göre sıralama
        static void OrtalamayaGoreSirala()
        {
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("\nSıralanacak öğrenci kaydı bulunmamaktadır.");
                return;
            }

            // Orijinal dizilerin sırasını bozmamak için geçici kopya diziler
            double[] kopyaOrtalamalar = new double[ogrenciSayisi];
            string[] kopyaBilgiler = new string[ogrenciSayisi];

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                kopyaOrtalamalar[i] = ortalamalar[i];
                kopyaBilgiler[i] = $"{ogrenciNumaralari[i],-13} {ogrenciAdlari[i],-20} Ort: {ortalamalar[i],6:F2} ({harfNotlari[i]})";
            }

            Array.Sort(kopyaOrtalamalar, kopyaBilgiler);
            Array.Reverse(kopyaOrtalamalar);
            Array.Reverse(kopyaBilgiler);

            Console.WriteLine("\n--- Ortalamaya Göre Büyükten Küçüğe Sıralı Liste ---");
            for (int i = 0; i < ogrenciSayisi; i++)
            {
                Console.WriteLine($"{i + 1}. {kopyaBilgiler[i]}");
            }
        }

        // 5. Menü: Öz yinelemeli (recursive) sınıf ortalaması ve başarı sayacı
        static void SinifAnaliziniGoster()
        {
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("\nAnaliz yapılacak öğrenci kaydı bulunmamaktadır.");
                return;
            }

            double toplamOrtalama = RecursiveToplamHesapla(0);
            double sinifOrtalamasi = toplamOrtalama / ogrenciSayisi;
            int gecenSayisi = RecursiveGecenSayisi(0);
            int kalanSayisi = ogrenciSayisi - gecenSayisi;
            double basariYuzdesi = ((double)gecenSayisi / ogrenciSayisi) * 100.0;

            double enYuksek = ortalamalar[0];
            double enDusuk = ortalamalar[0];
            int enYuksekIndex = 0;

            for (int i = 1; i < ogrenciSayisi; i++)
            {
                if (ortalamalar[i] > enYuksek)
                {
                    enYuksek = ortalamalar[i];
                    enYuksekIndex = i;
                }
                if (ortalamalar[i] < enDusuk)
                {
                    enDusuk = ortalamalar[i];
                }
            }

            Console.WriteLine("\n--- Sınıf Başarı Analizi ---");
            Console.WriteLine($"Geçme Kriteri         : Ortalama >= {GECME_NOTU} ve Final > {FINAL_BARAJ}");
            Console.WriteLine($"Toplam Öğrenci Sayısı : {ogrenciSayisi}");
            Console.WriteLine($"Sınıf Ortalaması      : {sinifOrtalamasi:F2}");
            Console.WriteLine($"Geçen Öğrenci Sayısı  : {gecenSayisi} (%{basariYuzdesi:F1})");
            Console.WriteLine($"Kalan Öğrenci Sayısı  : {kalanSayisi}");
            Console.WriteLine($"En Yüksek Ortalama    : {enYuksek:F2} ({ogrenciAdlari[enYuksekIndex]})");
            Console.WriteLine($"En Düşük Ortalama     : {enDusuk:F2}");
        }

        // Öz yinelemeli (recursive) toplam ortalama hesabı
        static double RecursiveToplamHesapla(int index)
        {
            if (index >= ogrenciSayisi)
                return 0;

            return ortalamalar[index] + RecursiveToplamHesapla(index + 1);
        }

        // Öz yinelemeli (recursive) dersten geçen öğrenci sayacı
        // Kriter: Ortalama >= 50 VE Final > 45
        static int RecursiveGecenSayisi(int index)
        {
            if (index >= ogrenciSayisi)
                return 0;

            int gectiMi = (ortalamalar[index] >= GECME_NOTU && notlar[index, 1] > FINAL_BARAJ && harfNotlari[index] != "FF") ? 1 : 0;
            return gectiMi + RecursiveGecenSayisi(index + 1);
        }

        // 6. Menü: Öğrenci kaydı silme
        static void OgrenciSil()
        {
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("\nSilinecek öğrenci kaydı bulunmamaktadır.");
                return;
            }

            Console.Write("\nSilinecek öğrencinin numarası: ");
            string numara = Console.ReadLine()?.Trim() ?? "";
            int silinecekIndex = -1;

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                if (ogrenciNumaralari[i].Equals(numara, StringComparison.OrdinalIgnoreCase))
                {
                    silinecekIndex = i;
                    break;
                }
            }

            if (silinecekIndex == -1)
            {
                Console.WriteLine("Bu numaraya sahip bir öğrenci bulunamadı.");
                return;
            }
            
            Console.WriteLine("Silinecek öğrenci: "
                  + ogrenciAdlari[silinecekIndex]);

            Console.Write("Silmek istediğinize emin misiniz? (E/H): ");

            string onay = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (onay != "E")
            {
                Console.WriteLine("Silme işlemi iptal edildi.");
                return;
            }

            for (int i = silinecekIndex; i < ogrenciSayisi - 1; i++)
            {
                ogrenciNumaralari[i] = ogrenciNumaralari[i + 1];
                ogrenciAdlari[i] = ogrenciAdlari[i + 1];
                notlar[i, 0] = notlar[i + 1, 0];
                notlar[i, 1] = notlar[i + 1, 1];
                ortalamalar[i] = ortalamalar[i + 1];
                harfNotlari[i] = harfNotlari[i + 1];
            }

            ogrenciSayisi--;
            Console.WriteLine("[Başarılı] Öğrenci kaydı silindi.");
        }
    }
}
