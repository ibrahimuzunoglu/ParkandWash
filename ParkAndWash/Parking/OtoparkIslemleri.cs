using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Parking;

public static class OtoparkIslemleri
{
    public static bool AracParkEt(int aracKimligi, int parkNumarasi, DateTime girisSaati, out string mesaj)
    {
        if (OrtakVeriler.AracBul(aracKimligi) == null)
        {
            mesaj = "Araç bulunamadı.";
            return false;
        }

        if (parkNumarasi < 1 || parkNumarasi > OrtakVeriler.ParkYerleri.Length)
        {
            mesaj = "Geçerli bir park yeri seçin.";
            return false;
        }

        if (AracinParkYeriniBul(aracKimligi) != null)
        {
            mesaj = "Aracınız zaten otoparkta.";
            return false;
        }

        ParkYeri yer = OrtakVeriler.ParkYerleri[parkNumarasi - 1];
        if (yer.DoluMu)
        {
            mesaj = "Bu park yeri dolu.";
            return false;
        }

        yer.DoluMu = true;
        yer.AracKimligi = aracKimligi;
        yer.GirisSaati = girisSaati;
        mesaj = "Aracınız P" + parkNumarasi.ToString("00") + " yerine park edildi.";
        return true;
    }

    public static decimal OtoparkUcretiHesapla(int aracKimligi, DateTime simdi)
    {
        ParkYeri? yer = AracinParkYeriniBul(aracKimligi);
        if (yer == null || !yer.GirisSaati.HasValue || simdi < yer.GirisSaati.Value)
        {
            return 0m;
        }

        TimeSpan parkSuresi = simdi - yer.GirisSaati.Value;
        long tamSaat = parkSuresi.Ticks / TimeSpan.TicksPerHour;
        long kalan = parkSuresi.Ticks % TimeSpan.TicksPerHour;

        // Bir saatten artan süre varsa sıradaki saat başlamıştır.
        if (kalan > 0)
        {
            tamSaat++;
        }

        if (tamSaat == 0)
        {
            tamSaat = 1;
        }

        return tamSaat * Sabitler.SaatlikOtoparkUcreti;
    }

    public static bool ParkYeriniBosalt(int aracKimligi)
    {
        ParkYeri? yer = AracinParkYeriniBul(aracKimligi);
        if (yer == null)
        {
            return false;
        }

        yer.DoluMu = false;
        yer.AracKimligi = null;
        yer.GirisSaati = null;
        return true;
    }

    public static ParkYeri? AracinParkYeriniBul(int aracKimligi)
    {
        foreach (ParkYeri yer in OrtakVeriler.ParkYerleri)
        {
            if (yer.DoluMu && yer.AracKimligi == aracKimligi)
            {
                return yer;
            }
        }

        return null;
    }

    public static int BosYerSayisiniBul()
    {
        int bosYerSayisi = 0;
        foreach (ParkYeri yer in OrtakVeriler.ParkYerleri)
        {
            if (!yer.DoluMu)
            {
                bosYerSayisi++;
            }
        }

        return bosYerSayisi;
    }
}
