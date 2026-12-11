using ParkAndWash.CarWash;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;
using ParkAndWash.Users;

namespace ParkAndWash.Payment;

public static class OdemeIslemleri
{
    public static bool CikisYapabilirMi(int aracKimligi, out string mesaj)
    {
        YikamaIslemi? yikama = YikamaIslemleri.AracinYikamasiniBul(aracKimligi);
        if (yikama != null && yikama.Durum != YikamaDurumu.Tamamlandi)
        {
            mesaj = "Yıkama tamamlanmadan çıkış yapılamaz.";
            return false;
        }

        if (yikama == null && OtoparkIslemleri.AracinParkYeriniBul(aracKimligi) == null)
        {
            mesaj = "Bu araca ait ödenecek hizmet yok.";
            return false;
        }

        mesaj = "";
        return true;
    }

    public static Odeme ToplamUcretHesapla(int aracKimligi, DateTime simdi)
    {
        decimal otoparkUcreti = OtoparkIslemleri.OtoparkUcretiHesapla(aracKimligi, simdi);
        decimal yikamaUcreti = 0m;
        YikamaIslemi? yikama = YikamaIslemleri.AracinYikamasiniBul(aracKimligi);
        if (yikama != null && yikama.Durum == YikamaDurumu.Tamamlandi)
        {
            yikamaUcreti = yikama.Ucret;
        }

        decimal indirim = 0m;
        if (otoparkUcreti > 0m && yikamaUcreti > 0m)
        {
            indirim = otoparkUcreti * Sabitler.BirlesikIndirimOrani;
        }

        Arac? arac = OrtakVeriler.AracBul(aracKimligi);
        int kullaniciKimligi = 0;
        if (arac != null)
        {
            kullaniciKimligi = arac.KullaniciKimligi;
        }

        return new Odeme
        {
            AracKimligi = aracKimligi,
            KullaniciKimligi = kullaniciKimligi,
            OtoparkUcreti = otoparkUcreti,
            YikamaUcreti = yikamaUcreti,
            Indirim = indirim,
            ToplamUcret = otoparkUcreti + yikamaUcreti - indirim,
            Tarih = simdi
        };
    }

    public static bool OdemeYap(int aracKimligi, DateTime simdi, out string mesaj)
    {
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        if (arac == null || arac.Kimlik != aracKimligi)
        {
            mesaj = "Yalnızca kendi aracınız için ödeme yapabilirsiniz.";
            return false;
        }

        if (!CikisYapabilirMi(aracKimligi, out mesaj))
        {
            return false;
        }

        Odeme odeme = ToplamUcretHesapla(aracKimligi, simdi);
        if (odeme.ToplamUcret <= 0m)
        {
            mesaj = "Ödenecek tutar hesaplanamadı.";
            return false;
        }

        // Saat geriye alınmışsa geçersiz park süresiyle çıkışa izin vermiyoruz.
        ParkYeri? parkYeri = OtoparkIslemleri.AracinParkYeriniBul(aracKimligi);
        if (parkYeri != null && odeme.OtoparkUcreti == 0m)
        {
            mesaj = "Otopark giriş saati henüz geçerli değil.";
            return false;
        }

        YikamaIslemi? yikama = YikamaIslemleri.AracinYikamasiniBul(aracKimligi);

        // Ödenen hizmetleri kapatınca aynı işlem tekrar ödenemez.
        odeme.Kimlik = OrtakVeriler.Odemeler.Count + 1;
        OrtakVeriler.Odemeler.Add(odeme);
        if (parkYeri != null)
        {
            OtoparkIslemleri.ParkYeriniBosalt(aracKimligi);
        }

        if (yikama != null)
        {
            OrtakVeriler.Yikamalar.Remove(yikama);
        }

        mesaj = "Ödeme simülasyonu tamamlandı. Ödenen tutar: " +
            odeme.ToplamUcret.ToString("N2") + " TL.";
        return true;
    }

    public static List<Odeme> MusteriGecmisiniGetir(int kullaniciKimligi)
    {
        List<Odeme> gecmis = new List<Odeme>();
        foreach (Odeme odeme in OrtakVeriler.Odemeler)
        {
            if (odeme.KullaniciKimligi == kullaniciKimligi)
            {
                gecmis.Add(odeme);
            }
        }

        return gecmis;
    }

    public static void GunlukKazanciHesapla(DateTime gun, out decimal otoparkGeliri,
        out decimal yikamaGeliri, out decimal toplamKazanc, out int aracSayisi)
    {
        otoparkGeliri = 0m;
        yikamaGeliri = 0m;
        toplamKazanc = 0m;
        List<int> aracKimlikleri = new List<int>();

        foreach (Odeme odeme in OrtakVeriler.Odemeler)
        {
            if (odeme.Tarih.Date != gun.Date)
            {
                continue;
            }

            otoparkGeliri += odeme.OtoparkUcreti - odeme.Indirim;
            yikamaGeliri += odeme.YikamaUcreti;
            toplamKazanc += odeme.ToplamUcret;
            if (!aracKimlikleri.Contains(odeme.AracKimligi))
            {
                aracKimlikleri.Add(odeme.AracKimligi);
            }
        }

        aracSayisi = aracKimlikleri.Count;
    }
}
