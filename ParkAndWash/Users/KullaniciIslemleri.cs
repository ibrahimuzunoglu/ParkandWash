using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Users;

public static class KullaniciIslemleri
{
    public static bool KullaniciKaydet(string ad, string soyad, string kullaniciAdi,
        string sifre, string plaka, string marka, string model, out string mesaj)
    {
        if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) ||
            string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre) ||
            string.IsNullOrWhiteSpace(plaka) || string.IsNullOrWhiteSpace(marka) ||
            string.IsNullOrWhiteSpace(model))
        {
            mesaj = "Bütün alanları doldurun.";
            return false;
        }

        kullaniciAdi = kullaniciAdi.Trim();
        string plakaKarsilastirma = PlakayiDuzenle(plaka);
        int kullaniciKimligi = 1;
        int aracKimligi = 1;

        foreach (Kullanici kayit in OrtakVeriler.Kullanicilar)
        {
            if (string.Equals(kayit.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase))
            {
                mesaj = "Bu kullanıcı adı zaten kayıtlı.";
                return false;
            }

            if (kayit.Kimlik >= kullaniciKimligi)
            {
                kullaniciKimligi = kayit.Kimlik + 1;
            }
        }

        foreach (Arac arac in OrtakVeriler.Araclar)
        {
            if (PlakayiDuzenle(arac.Plaka) == plakaKarsilastirma)
            {
                mesaj = "Bu plaka zaten kayıtlı.";
                return false;
            }

            if (arac.Kimlik >= aracKimligi)
            {
                aracKimligi = arac.Kimlik + 1;
            }
        }

        Kullanici yeniKullanici = new Kullanici
        {
            Kimlik = kullaniciKimligi,
            Ad = ad.Trim(),
            Soyad = soyad.Trim(),
            KullaniciAdi = kullaniciAdi,
            Sifre = sifre,
            Rol = KullaniciRolu.Musteri
        };
        Arac yeniArac = new Arac
        {
            Kimlik = aracKimligi,
            KullaniciKimligi = kullaniciKimligi,
            Plaka = plaka.Trim().ToUpperInvariant(),
            Marka = marka.Trim(),
            Model = model.Trim()
        };

        OrtakVeriler.Kullanicilar.Add(yeniKullanici);
        OrtakVeriler.Araclar.Add(yeniArac);
        mesaj = "Kayıt tamamlandı. Giriş yapabilirsiniz.";
        return true;
    }

    private static string PlakayiDuzenle(string plaka)
    {
        string duzenliPlaka = "";
        foreach (char harf in plaka)
        {
            if (!char.IsWhiteSpace(harf))
            {
                duzenliPlaka += char.ToUpperInvariant(harf);
            }
        }

        return duzenliPlaka;
    }

    public static bool GirisYap(string kullaniciAdi, string sifre, out string mesaj)
    {
        OrtakVeriler.AktifKullanici = null;
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
        {
            mesaj = "Kullanıcı adı ve şifre girin.";
            return false;
        }

        foreach (Kullanici kullanici in OrtakVeriler.Kullanicilar)
        {
            bool adDogru = string.Equals(kullanici.KullaniciAdi, kullaniciAdi.Trim(),
                StringComparison.OrdinalIgnoreCase);
            if (adDogru && kullanici.Sifre == sifre)
            {
                OrtakVeriler.AktifKullanici = kullanici;
                mesaj = "";
                return true;
            }
        }

        mesaj = "Kullanıcı adı veya şifre hatalı.";
        return false;
    }

    public static void OturumuKapat()
    {
        OrtakVeriler.AktifKullanici = null;
    }

    public static Arac? AktifMusterininAraci()
    {
        Kullanici? kullanici = OrtakVeriler.AktifKullanici;
        if (kullanici == null || kullanici.Rol != KullaniciRolu.Musteri)
        {
            return null;
        }

        foreach (Arac arac in OrtakVeriler.Araclar)
        {
            if (arac.KullaniciKimligi == kullanici.Kimlik)
            {
                return arac;
            }
        }

        return null;
    }
}
