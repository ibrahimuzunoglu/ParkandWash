using ParkAndWash.Common.Models;

namespace ParkAndWash.Common;

public static class OrtakVeriler
{
    public static List<Kullanici> Kullanicilar { get; } = new List<Kullanici>();
    public static List<Arac> Araclar { get; } = new List<Arac>();
    public static ParkYeri[] ParkYerleri { get; } = new ParkYeri[Sabitler.OtoparkKapasitesi];
    public static List<YikamaIslemi> Yikamalar { get; } = new List<YikamaIslemi>();
    public static List<Odeme> Odemeler { get; } = new List<Odeme>();
    public static Kullanici? AktifKullanici { get; set; }

    static OrtakVeriler()
    {
        BaslangicVerileriniHazirla();
    }

    internal static void BaslangicVerileriniHazirla()
    {
        AktifKullanici = null;
        Kullanicilar.Clear();
        Araclar.Clear();
        Yikamalar.Clear();
        Odemeler.Clear();

        for (int sira = 0; sira < ParkYerleri.Length; sira++)
        {
            ParkYerleri[sira] = new ParkYeri { Numara = sira + 1 };
        }

        // Sadece ders demosunda kullanılacak örnek çalışan.
        Kullanicilar.Add(new Kullanici
        {
            Kimlik = 1,
            Ad = "İşletme",
            Soyad = "Çalışanı",
            KullaniciAdi = "calisan",
            Sifre = "ParkDemo8!",
            Rol = KullaniciRolu.Calisan
        });
    }

    public static Arac? AracBul(int aracKimligi)
    {
        foreach (Arac arac in Araclar)
        {
            if (arac.Kimlik == aracKimligi)
            {
                return arac;
            }
        }

        return null;
    }
}
