using ParkAndWash.CarWash;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;
using ParkAndWash.Payment;
using ParkAndWash.Users;

namespace ParkAndWash.Tests;

internal static class Program
{
    private static int basarili;
    private static int basarisiz;

    private static int Main()
    {
        KullaniciTestleri();
        OtoparkTestleri();
        YikamaTestleri();
        YikamaSirasiTesti();
        OdemeTestleri();
        UctanUcaTest();

        Console.WriteLine($"Başarılı: {basarili}, başarısız: {basarisiz}");
        if (basarisiz > 0)
        {
            return 1;
        }

        return 0;
    }

    private static void KontrolEt(bool kosul, string test)
    {
        if (kosul)
        {
            basarili++;
            Console.WriteLine("Başarılı - " + test);
        }
        else
        {
            basarisiz++;
            Console.Error.WriteLine("Başarısız - " + test);
        }
    }

    private static bool Kaydet(string kullaniciAdi, string plaka)
    {
        return KullaniciIslemleri.KullaniciKaydet("Ada", "Örnek", kullaniciAdi, "DemoYeni8!",
            plaka, "Fiat", "Egea", out _);
    }

    private static void KullaniciTestleri()
    {
        OrnekVeriler.SenaryoYukle(DenemeSenaryosu.Kullanici);
        KontrolEt(!Kaydet(" ", "06 PW 999"), "Boş kullanıcı adı reddedilir");
        KontrolEt(!Kaydet(" MUSTERI1 ", "06 PW 999"), "Kullanıcı adı harf ve boşluk farkıyla tekrarlanamaz");
        KontrolEt(!Kaydet("aday", "34pw102"), "Plaka boşluk ve harf farkıyla tekrarlanamaz");
        KontrolEt(OrtakVeriler.Kullanicilar.Count == 4 && OrtakVeriler.Araclar.Count == 3,
            "Hatalı istek iki listeyi de değiştirmez");
        KontrolEt(Kaydet("aday", "06 PW 999"), "Müşteri ve araç birlikte kaydedilir");
        KontrolEt(!KullaniciIslemleri.GirisYap("aday", "yanlış", out _), "Yanlış şifre reddedilir");
        bool musteriGirdi = KullaniciIslemleri.GirisYap(" ADAY ", "DemoYeni8!", out _);
        Kullanici? musteri = OrtakVeriler.AktifKullanici;
        KontrolEt(musteriGirdi && musteri != null && musteri.Rol == KullaniciRolu.Musteri,
            "Müşteri girişi ve rolü");
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        KontrolEt(arac != null && musteri != null && arac.Kimlik == 5 && arac.KullaniciKimligi == musteri.Kimlik,
            "Örnek veri varken kimlik çakışmaz");
        KullaniciIslemleri.OturumuKapat();
        bool calisanGirdi = KullaniciIslemleri.GirisYap("calisan", "ParkDemo8!", out _);
        Kullanici? calisan = OrtakVeriler.AktifKullanici;
        bool calisaninAraciYok = KullaniciIslemleri.AktifMusterininAraci() == null;
        KontrolEt(calisanGirdi && calisan != null && calisan.Rol == KullaniciRolu.Calisan &&
            calisaninAraciYok, "Çalışan girişi ve rolü");
        KontrolEt(OrtakVeriler.Araclar.Count == 4, "Hesap geçişi araç kayıtlarını silmez");
        OrtakVeriler.BaslangicVerileriniHazirla();
        KontrolEt(OrtakVeriler.Kullanicilar.Count == 1 && OrtakVeriler.Araclar.Count == 0 &&
            !KullaniciIslemleri.GirisYap("musteri1", "Demo123!", out _), "Normal başlangıç örnek müşterileri içermez");
    }

    private static void OtoparkTestleri()
    {
        OrnekVeriler.SenaryoYukle(DenemeSenaryosu.Otopark);
        DateTime simdi = OrnekVeriler.OrnekZamani;
        KontrolEt(OrtakVeriler.ParkYerleri.Length == 12 && OtoparkIslemleri.BosYerSayisiniBul() == 8,
            "Başlangıç kapasitesi ve doluluk");
        KontrolEt(!OtoparkIslemleri.AracParkEt(2, 1, simdi, out _), "Dolu yer reddedilir");
        KontrolEt(!OtoparkIslemleri.AracParkEt(2, 0, simdi, out _), "Dizi sınırı korunur");
        KontrolEt(!OtoparkIslemleri.AracParkEt(-1, 5, simdi, out _), "Kayıtsız araç park edemez");
        KontrolEt(OtoparkIslemleri.AracParkEt(2, 5, simdi, out _), "Boş yere park edilir");
        ParkYeri yer = OrtakVeriler.ParkYerleri[4];
        KontrolEt(yer.DoluMu && yer.AracKimligi == 2 && yer.GirisSaati == simdi,
            "Park yeri, araç ve giriş zamanı kaydedilir");
        KontrolEt(!OtoparkIslemleri.AracParkEt(2, 6, simdi, out _), "İkinci park yeri reddedilir");
        KontrolEt(OtoparkIslemleri.OtoparkUcretiHesapla(2, simdi) == 50m, "Giriş anı 50 TL");
        KontrolEt(OtoparkIslemleri.OtoparkUcretiHesapla(2, simdi.AddHours(1)) == 50m, "Tam bir saat 50 TL");
        KontrolEt(OtoparkIslemleri.OtoparkUcretiHesapla(2, simdi.AddHours(1).AddTicks(1)) == 100m,
            "Bir saat bir tick 100 TL");
        KontrolEt(OtoparkIslemleri.OtoparkUcretiHesapla(2, simdi.AddTicks(-1)) == 0m,
            "Girişten önceki zaman otopark ücreti üretmez");
        KontrolEt(OtoparkIslemleri.OtoparkUcretiHesapla(3, simdi) == 100m, "80 dakika 100 TL");
        KontrolEt(OtoparkIslemleri.ParkYeriniBosalt(2) && !yer.DoluMu && yer.GirisSaati == null &&
            yer.AracKimligi == null, "Parkın üç alanı sıfırlanır");
        for (int kimlik = 7; kimlik <= 14; kimlik++)
        {
            KontrolEt(OtoparkIslemleri.AracParkEt(kimlik, kimlik - 2, simdi, out _), "Son sekiz yerden biri doldurulur");
        }
        KontrolEt(OtoparkIslemleri.BosYerSayisiniBul() == 0 &&
            !OtoparkIslemleri.AracParkEt(2, 5, simdi, out _), "12 yer doluyken yeni araç alınmaz");
    }

    private static void YikamaTestleri()
    {
        OrnekVeriler.SenaryoYukle(DenemeSenaryosu.Yikama);
        DateTime simdi = OrnekVeriler.OrnekZamani;
        KontrolEt(YikamaIslemleri.YikamaUcretiHesapla(YikamaPaketi.DisYikama, false, false) == 200m,
            "Dış yıkama 200 TL");
        KontrolEt(YikamaIslemleri.YikamaUcretiHesapla(YikamaPaketi.IcDisYikama, true, true) == 575m,
            "İç-dış ve iki ekstra 575 TL");
        KontrolEt(YikamaIslemleri.YikamaUcretiHesapla(YikamaPaketi.DetayliTemizlik, false, false) == 600m,
            "Detaylı temizlik 600 TL");
        KontrolEt(YikamaIslemleri.YikamaTalebiOlustur(2, YikamaPaketi.IcDisYikama, true, false, simdi, out _),
            "Yeni yıkama talebi kabul edilir");
        YikamaIslemi? adayYikamasi = YikamaIslemleri.AracinYikamasiniBul(2);
        KontrolEt(YikamaIslemleri.BekleyenYikamalariGetir().Count == 4 &&
            adayYikamasi != null && adayYikamasi.Ucret == 500m, "Talep kuyruğa fiyatıyla eklenir");
        KontrolEt(!YikamaIslemleri.YikamaTalebiOlustur(7, YikamaPaketi.DisYikama, false, false, simdi, out _),
            "Tamamlanmış ama ödenmemiş yıkama yeni talebi engeller");
        bool basladi = YikamaIslemleri.YikamaBaslat(2, out _);
        YikamaIslemi? alandakiYikama = YikamaIslemleri.AlandakiYikamayiBul(2);
        KontrolEt(basladi && alandakiYikama != null && alandakiYikama.AracKimligi == 3,
            "Sıradaki en eski araç alan 2'ye alınır");
        KontrolEt(!YikamaIslemleri.YikamaBaslat(1, out _) && !YikamaIslemleri.YikamaBaslat(2, out _),
            "İki alan doluyken üçüncü araç başlamaz");
        bool tamamlandi = YikamaIslemleri.YikamaTamamla(1, out _);
        YikamaIslemi? tamamlananYikama = YikamaIslemleri.AracinYikamasiniBul(6);
        KontrolEt(tamamlandi && YikamaIslemleri.AlanBosMu(1) &&
            tamamlananYikama != null && tamamlananYikama.Durum == YikamaDurumu.Tamamlandi,
            "Tamamlama alanı açar ve müşteri durumunu günceller");
        KontrolEt(!YikamaIslemleri.YikamaTamamla(1, out _), "Boş alan tamamlanamaz");
    }

    private static void YikamaSirasiTesti()
    {
        OrnekVeriler.SenaryoYukle(DenemeSenaryosu.Kullanici);
        DateTime simdi = OrnekVeriler.OrnekZamani;
        DateTime once = simdi.AddMinutes(-1);
        bool gecTalep = YikamaIslemleri.YikamaTalebiOlustur(
            2, YikamaPaketi.DisYikama, false, false, simdi, out _);
        bool ilkEsitTalep = YikamaIslemleri.YikamaTalebiOlustur(
            3, YikamaPaketi.DisYikama, false, false, once, out _);
        bool ikinciEsitTalep = YikamaIslemleri.YikamaTalebiOlustur(
            4, YikamaPaketi.DisYikama, false, false, once, out _);
        KontrolEt(gecTalep && ilkEsitTalep && ikinciEsitTalep, "Üç sıra testi talebi kaydedilir");

        // Eşit saat kuralını, küçük kimlik listeye daha sonra geliyormuş gibi deniyoruz.
        if (OrtakVeriler.Yikamalar.Count == 3)
        {
            YikamaIslemi eskiIkinci = OrtakVeriler.Yikamalar[1];
            OrtakVeriler.Yikamalar[1] = OrtakVeriler.Yikamalar[2];
            OrtakVeriler.Yikamalar[2] = eskiIkinci;
        }

        List<YikamaIslemi> bekleyenler = YikamaIslemleri.BekleyenYikamalariGetir();
        KontrolEt(bekleyenler.Count == 3 && bekleyenler[0].AracKimligi == 3 &&
            bekleyenler[1].AracKimligi == 4 && bekleyenler[2].AracKimligi == 2,
            "Talep saati önce, eşit saatte küçük işlem kimliği önde");
    }

    private static void OdemeTestleri()
    {
        OrnekVeriler.SenaryoYukle(DenemeSenaryosu.Odeme);
        DateTime simdi = OrnekVeriler.OrnekZamani;
        KontrolEt(OdemeIslemleri.ToplamUcretHesapla(2, simdi).ToplamUcret == 150m,
            "Yalnız otopark 150 TL");
        KontrolEt(KullaniciIslemleri.GirisYap("sadecepark", "Demo123!", out _) &&
            OdemeIslemleri.OdemeYap(2, simdi, out _) &&
            OtoparkIslemleri.AracinParkYeriniBul(2) == null, "Yalnız otopark ödenir ve yer boşalır");
        KontrolEt(OdemeIslemleri.ToplamUcretHesapla(3, simdi).ToplamUcret == 350m,
            "Yalnız yıkama 350 TL");
        KontrolEt(KullaniciIslemleri.GirisYap("sadeceyikama", "Demo123!", out _) &&
            OdemeIslemleri.OdemeYap(3, simdi, out _) &&
            YikamaIslemleri.AracinYikamasiniBul(3) == null, "Yalnız yıkama ödenir ve kayıt temizlenir");

        Odeme tutar = OdemeIslemleri.ToplamUcretHesapla(4, simdi);
        KontrolEt(tutar.OtoparkUcreti == 150m && tutar.YikamaUcreti == 350m &&
            tutar.Indirim == 30m && tutar.ToplamUcret == 470m, "Birleşik hizmet 470 TL");
        KontrolEt(!OdemeIslemleri.OdemeYap(4, simdi, out _), "Başka aracın ödemesi reddedilir");
        KontrolEt(KullaniciIslemleri.GirisYap("yikamabekliyor", "Demo123!", out _) &&
            !OdemeIslemleri.OdemeYap(5, simdi, out _) && OtoparkIslemleri.AracinParkYeriniBul(5) != null,
            "Bekleyen yıkama park çıkışına izin vermez");
        KontrolEt(KullaniciIslemleri.GirisYap("yikaniyor", "Demo123!", out _) &&
            !OdemeIslemleri.OdemeYap(7, simdi, out _), "Devam eden yıkama ödenemez");
        KontrolEt(KullaniciIslemleri.GirisYap("birlesik", "Demo123!", out _) &&
            OdemeIslemleri.OdemeYap(4, simdi, out _), "Müşteri birleşik hizmeti öder");
        KontrolEt(!OdemeIslemleri.OdemeYap(4, simdi, out _) &&
            OdemeIslemleri.MusteriGecmisiniGetir(4).Count == 1, "Aynı hizmet ikinci kez ücretlendirilmez");
        KontrolEt(OtoparkIslemleri.AracinParkYeriniBul(4) == null &&
            YikamaIslemleri.AracinYikamasiniBul(4) == null, "Park ve tamamlanan yıkama temizlenir");
        KontrolEt(OdemeIslemleri.MusteriGecmisiniGetir(6).Count == 2, "Geçmiş doğru müşteriye filtrelenir");

        GunlukKazanc kazanc = OdemeIslemleri.GunlukKazanciHesapla(simdi);
        KontrolEt(kazanc.OtoparkGeliri == 350m && kazanc.YikamaGeliri == 1050m &&
            kazanc.ToplamKazanc == 1400m && kazanc.AracSayisi == 4,
            "Günlük toplam yalnız bugünün ödemelerini içerir");
        GunlukKazanc bosGun = OdemeIslemleri.GunlukKazanciHesapla(simdi.AddDays(1));
        KontrolEt(bosGun.OtoparkGeliri == 0m && bosGun.YikamaGeliri == 0m &&
            bosGun.ToplamKazanc == 0m && bosGun.AracSayisi == 0, "Ödemesiz günün toplamları sıfırdır");
    }

    private static void UctanUcaTest()
    {
        OrtakVeriler.BaslangicVerileriniHazirla();
        DateTime giris = new DateTime(2030, 3, 4, 10, 0, 0);
        KontrolEt(Kaydet("sunum", "06 PW 555") && KullaniciIslemleri.GirisYap("sunum", "DemoYeni8!", out _),
            "Demo müşteri kaydı ve giriş");
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        if (arac == null)
        {
            KontrolEt(false, "Demo aracı bulunamadı");
            return;
        }
        KontrolEt(OtoparkIslemleri.AracParkEt(arac.Kimlik, 1, giris, out _) &&
            YikamaIslemleri.YikamaTalebiOlustur(arac.Kimlik, YikamaPaketi.IcDisYikama, false, false, giris, out _),
            "Demo parkı ve yıkama talebi");
        KullaniciIslemleri.OturumuKapat();
        KontrolEt(KullaniciIslemleri.GirisYap("calisan", "ParkDemo8!", out _) &&
            YikamaIslemleri.YikamaBaslat(1, out _), "Çalışan sıradaki yıkamayı başlatır");
        ParkYeri? yer = OtoparkIslemleri.AracinParkYeriniBul(arac.Kimlik);
        KontrolEt(yer != null && yer.Numara == 1 &&
            YikamaIslemleri.YikamaTamamla(1, out _), "Yıkama sırasında park yeri korunur");
        KullaniciIslemleri.OturumuKapat();
        KontrolEt(KullaniciIslemleri.GirisYap("sunum", "DemoYeni8!", out _) &&
            OdemeIslemleri.OdemeYap(arac.Kimlik, giris.AddHours(3), out _) &&
            OtoparkIslemleri.BosYerSayisiniBul() == 12, "Müşteri öder ve park yeri boşalır");
        KontrolEt(OtoparkIslemleri.AracParkEt(arac.Kimlik, 1, giris.AddHours(4), out _) &&
            OdemeIslemleri.OdemeYap(arac.Kimlik, giris.AddHours(4), out _), "Yeni park hizmeti ayrı işlem olarak ödenir");
        GunlukKazanc kazanc = OdemeIslemleri.GunlukKazanciHesapla(giris);
        KontrolEt(kazanc.OtoparkGeliri == 170m && kazanc.YikamaGeliri == 350m &&
            kazanc.ToplamKazanc == 520m && kazanc.AracSayisi == 1,
            "İki işlem de gelire girer, araç bir kez sayılır");
    }
}
