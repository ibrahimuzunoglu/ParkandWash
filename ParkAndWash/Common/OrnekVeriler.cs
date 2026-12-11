using ParkAndWash.Common.Models;

namespace ParkAndWash.Common;

internal enum DenemeSenaryosu { Odeme, Otopark, Yikama, Kullanici }

internal static class OrnekVeriler
{
    internal static DateTime OrnekZamani { get; private set; }

    internal static void SenaryoYukle(DenemeSenaryosu senaryo)
    {
        OrtakVeriler.BaslangicVerileriniHazirla();
        OrnekZamani = DateTime.Now;

        switch (senaryo)
        {
            case DenemeSenaryosu.Odeme:
                OdemeOrnekleriniEkle();
                break;
            case DenemeSenaryosu.Otopark:
                OtoparkOrnekleriniEkle();
                break;
            case DenemeSenaryosu.Yikama:
                YikamaOrnekleriniEkle();
                break;
            case DenemeSenaryosu.Kullanici:
                OrnekMusteriEkle(2, "musteri1");
                OrnekMusteriEkle(3, "musteri2");
                OrnekMusteriEkle(4, "musteri3");
                break;
        }
    }

    private static void OdemeOrnekleriniEkle()
    {
        OrnekMusteriEkle(2, "sadecepark");
        OrnekMusteriEkle(3, "sadeceyikama");
        OrnekMusteriEkle(4, "birlesik");
        OrnekMusteriEkle(5, "yikamabekliyor");
        OrnekMusteriEkle(6, "gecmis");
        OrnekMusteriEkle(7, "yikaniyor");
        OrnekParkEkle(1, 2, 175);
        OrnekParkEkle(2, 4, 175);
        OrnekParkEkle(3, 5, 80);
        OrnekYikamaEkle(3, YikamaDurumu.Tamamlandi);
        OrnekYikamaEkle(4, YikamaDurumu.Tamamlandi);
        OrnekYikamaEkle(5, YikamaDurumu.Bekliyor);
        OrnekYikamaEkle(7, YikamaDurumu.Yikaniyor, 1);

        OrtakVeriler.Odemeler.Add(new Odeme
        {
            Kimlik = 1, KullaniciKimligi = 6, AracKimligi = 6, OtoparkUcreti = 100m,
            YikamaUcreti = 350m, Indirim = 20m, ToplamUcret = 430m, Tarih = OrnekZamani.Date
        });
        OrtakVeriler.Odemeler.Add(new Odeme
        {
            Kimlik = 2, KullaniciKimligi = 6, AracKimligi = 6, OtoparkUcreti = 50m,
            ToplamUcret = 50m, Tarih = OrnekZamani.Date.AddDays(-1)
        });
    }

    private static void OtoparkOrnekleriniEkle()
    {
        OrnekMusteriEkle(2, "parketmemis");
        OrnekMusteriEkle(3, "parketmis");
        OrnekParkEkle(1, 3, 80);

        for (int kimlik = 4; kimlik <= 14; kimlik++)
        {
            OrnekMusteriEkle(kimlik, "park" + kimlik);
            if (kimlik <= 6)
            {
                OrnekParkEkle(kimlik - 2, kimlik, 80);
            }
        }
    }

    private static void YikamaOrnekleriniEkle()
    {
        OrnekMusteriEkle(2, "yikamayaaday");
        for (int kimlik = 3; kimlik <= 7; kimlik++)
        {
            OrnekMusteriEkle(kimlik, "yikama" + kimlik);
            if (kimlik <= 5)
            {
                OrnekYikamaEkle(kimlik, YikamaDurumu.Bekliyor);
            }
            else if (kimlik == 6)
            {
                OrnekYikamaEkle(kimlik, YikamaDurumu.Yikaniyor, 1);
            }
            else
            {
                OrnekYikamaEkle(kimlik, YikamaDurumu.Tamamlandi);
            }
        }
    }

    private static void OrnekMusteriEkle(int kimlik, string kullaniciAdi)
    {
        OrtakVeriler.Kullanicilar.Add(new Kullanici
        {
            Kimlik = kimlik, Ad = "Örnek", Soyad = "Müşteri " + kimlik,
            KullaniciAdi = kullaniciAdi, Sifre = "Demo123!", Rol = KullaniciRolu.Musteri
        });
        OrtakVeriler.Araclar.Add(new Arac
        {
            Kimlik = kimlik, KullaniciKimligi = kimlik, Plaka = "34 PW " + (100 + kimlik),
            Marka = "Fiat", Model = "Egea"
        });
    }

    private static void OrnekParkEkle(int parkNumarasi, int aracKimligi, int dakika)
    {
        ParkYeri yer = OrtakVeriler.ParkYerleri[parkNumarasi - 1];
        yer.DoluMu = true;
        yer.AracKimligi = aracKimligi;
        yer.GirisSaati = OrnekZamani.AddMinutes(-dakika);
    }

    private static void OrnekYikamaEkle(int aracKimligi, YikamaDurumu durum, int? alan = null)
    {
        OrtakVeriler.Yikamalar.Add(new YikamaIslemi
        {
            Kimlik = OrtakVeriler.Yikamalar.Count + 1,
            AracKimligi = aracKimligi, Paket = YikamaPaketi.IcDisYikama,
            Ucret = Sabitler.IcDisYikamaUcreti, Durum = durum,
            AlanNumarasi = alan, TalepZamani = OrnekZamani.AddMinutes(-60 + aracKimligi)
        });
    }
}
