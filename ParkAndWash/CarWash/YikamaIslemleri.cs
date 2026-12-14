using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.CarWash;

public static class YikamaIslemleri
{
    public static decimal YikamaUcretiHesapla(YikamaPaketi paket, bool cila, bool jantTemizligi)
    {
        decimal ucret;
        switch (paket)
        {
            case YikamaPaketi.DisYikama:
                ucret = Sabitler.DisYikamaUcreti;
                break;
            case YikamaPaketi.IcDisYikama:
                ucret = Sabitler.IcDisYikamaUcreti;
                break;
            case YikamaPaketi.DetayliTemizlik:
                ucret = Sabitler.DetayliTemizlikUcreti;
                break;
            default:
                return 0m;
        }

        if (cila)
        {
            ucret += Sabitler.CilaUcreti;
        }

        if (jantTemizligi)
        {
            ucret += Sabitler.JantTemizligiUcreti;
        }

        return ucret;
    }

    public static bool YikamaTalebiOlustur(int aracKimligi, YikamaPaketi paket, bool cila,
        bool jantTemizligi, DateTime talepZamani, out string mesaj)
    {
        if (OrtakVeriler.AracBul(aracKimligi) == null)
        {
            mesaj = "Araç bulunamadı.";
            return false;
        }

        decimal ucret = YikamaUcretiHesapla(paket, cila, jantTemizligi);
        if (ucret == 0m)
        {
            mesaj = "Geçerli bir paket seçin.";
            return false;
        }

        if (AracinYikamasiniBul(aracKimligi) != null)
        {
            mesaj = "Bu araç için açık bir yıkama kaydı var.";
            return false;
        }

        int yeniKimlik = 1;
        foreach (YikamaIslemi kayit in OrtakVeriler.Yikamalar)
        {
            if (kayit.Kimlik >= yeniKimlik)
            {
                yeniKimlik = kayit.Kimlik + 1;
            }
        }

        OrtakVeriler.Yikamalar.Add(new YikamaIslemi
        {
            Kimlik = yeniKimlik,
            AracKimligi = aracKimligi,
            Paket = paket,
            CilaVarMi = cila,
            JantTemizligiVarMi = jantTemizligi,
            Ucret = ucret,
            Durum = YikamaDurumu.Bekliyor,
            TalepZamani = talepZamani
        });
        mesaj = "Aracınız yıkama sırasına eklendi.";
        return true;
    }

    public static List<YikamaIslemi> BekleyenYikamalariGetir()
    {
        List<YikamaIslemi> bekleyenler = new List<YikamaIslemi>();
        foreach (YikamaIslemi islem in OrtakVeriler.Yikamalar)
        {
            if (islem.Durum != YikamaDurumu.Bekliyor)
            {
                continue;
            }

            // Önce talep zamanı, eşitlikte küçük kimlik.
            int sira = 0;
            while (sira < bekleyenler.Count)
            {
                YikamaIslemi siradaki = bekleyenler[sira];
                bool dahaEski = islem.TalepZamani < siradaki.TalepZamani;
                bool ayniZaman = islem.TalepZamani == siradaki.TalepZamani;
                bool kimligiOnce = islem.Kimlik < siradaki.Kimlik;
                if (dahaEski || (ayniZaman && kimligiOnce))
                {
                    break;
                }

                sira++;
            }

            bekleyenler.Insert(sira, islem);
        }

        return bekleyenler;
    }

    public static bool YikamaBaslat(int alanNumarasi, out string mesaj)
    {
        if (!AlanBosMu(alanNumarasi))
        {
            mesaj = "Seçilen alan dolu veya geçersiz.";
            return false;
        }

        List<YikamaIslemi> bekleyenler = BekleyenYikamalariGetir();
        if (bekleyenler.Count == 0)
        {
            mesaj = "Bekleyen araç yok.";
            return false;
        }

        YikamaIslemi yikama = bekleyenler[0];
        yikama.Durum = YikamaDurumu.Yikaniyor;
        yikama.AlanNumarasi = alanNumarasi;
        mesaj = "Yıkama " + alanNumarasi + ". alanda başladı.";
        return true;
    }

    public static bool YikamaTamamla(int alanNumarasi, out string mesaj)
    {
        YikamaIslemi? yikama = AlandakiYikamayiBul(alanNumarasi);
        if (yikama == null)
        {
            mesaj = "Seçilen alanda devam eden yıkama yok.";
            return false;
        }

        yikama.Durum = YikamaDurumu.Tamamlandi;
        yikama.AlanNumarasi = null;
        mesaj = "Yıkama tamamlandı. Alan tekrar boş.";
        return true;
    }

    public static YikamaIslemi? AracinYikamasiniBul(int aracKimligi)
    {
        foreach (YikamaIslemi yikama in OrtakVeriler.Yikamalar)
        {
            if (yikama.AracKimligi == aracKimligi)
            {
                return yikama;
            }
        }

        return null;
    }

    public static YikamaIslemi? AlandakiYikamayiBul(int alanNumarasi)
    {
        if (alanNumarasi < 1 || alanNumarasi > Sabitler.YikamaAlaniSayisi)
        {
            return null;
        }

        foreach (YikamaIslemi yikama in OrtakVeriler.Yikamalar)
        {
            if (yikama.Durum == YikamaDurumu.Yikaniyor && yikama.AlanNumarasi == alanNumarasi)
            {
                return yikama;
            }
        }

        return null;
    }

    public static bool AlanBosMu(int alanNumarasi)
    {
        return alanNumarasi >= 1 && alanNumarasi <= Sabitler.YikamaAlaniSayisi &&
            AlandakiYikamayiBul(alanNumarasi) == null;
    }
}
