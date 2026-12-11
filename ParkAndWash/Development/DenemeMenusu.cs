using ParkAndWash.CarWash;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;
using ParkAndWash.Payment;
using ParkAndWash.Users;

namespace ParkAndWash.Development;

public partial class DenemeMenusu : Form
{
    public bool NormalUygulamayiAc { get; private set; }

    public DenemeMenusu()
    {
        InitializeComponent();
    }

    private void DenemeMenusu_Load(object? gonderen, EventArgs e)
    {
        cmbSenaryo.SelectedIndex = 0;
    }

    private void Senaryo_Degisti(object? gonderen, EventArgs e)
    {
        SenaryoyuHazirla();
    }

    private void SenaryoyuHazirla()
    {
        if (cmbSenaryo.SelectedIndex < 0)
        {
            return;
        }

        DenemeSenaryosu senaryo = (DenemeSenaryosu)cmbSenaryo.SelectedIndex;
        OrnekVeriler.SenaryoYukle(senaryo);
        cmbMusteri.Items.Clear();
        foreach (Kullanici kullanici in OrtakVeriler.Kullanicilar)
        {
            if (kullanici.Rol == KullaniciRolu.Musteri)
            {
                cmbMusteri.Items.Add(kullanici.KullaniciAdi);
            }
        }

        cmbMusteri.SelectedIndex = 0;
        cmbEkran.Items.Clear();
        switch (senaryo)
        {
            case DenemeSenaryosu.Odeme:
                cmbMusteri.SelectedIndex = 2;
                cmbEkran.Items.Add("Ödeme");
                cmbEkran.Items.Add("Müşteri işlem geçmişi");
                cmbEkran.Items.Add("Çalışan günlük kazanç");
                break;
            case DenemeSenaryosu.Otopark:
                cmbEkran.Items.Add("Müşteri otoparkı");
                cmbEkran.Items.Add("Çalışan otopark durumu");
                break;
            case DenemeSenaryosu.Yikama:
                cmbEkran.Items.Add("Müşteri yıkama");
                cmbEkran.Items.Add("Çalışan yıkama yönetimi");
                break;
            case DenemeSenaryosu.Kullanici:
                cmbEkran.Items.Add("Giriş");
                cmbEkran.Items.Add("Müşteri kaydı");
                cmbEkran.Items.Add("Müşteri paneli");
                cmbEkran.Items.Add("Çalışan paneli");
                break;
        }

        cmbEkran.SelectedIndex = 0;
        lblDenemeDurumu.Text = "Örnekler yüklendi. Aynı senaryonun ekranları arasında veriler korunur.";
    }

    private void Odeme_Click(object? gonderen, EventArgs e)
    {
        IlkEkraniAc(DenemeSenaryosu.Odeme);
    }

    private void Otopark_Click(object? gonderen, EventArgs e)
    {
        IlkEkraniAc(DenemeSenaryosu.Otopark);
    }

    private void Yikama_Click(object? gonderen, EventArgs e)
    {
        IlkEkraniAc(DenemeSenaryosu.Yikama);
    }

    private void Kullanicilar_Click(object? gonderen, EventArgs e)
    {
        IlkEkraniAc(DenemeSenaryosu.Kullanici);
    }

    private void IlkEkraniAc(DenemeSenaryosu senaryo)
    {
        cmbSenaryo.SelectedIndex = (int)senaryo;
        cmbEkran.SelectedIndex = 0;
        SeciliEkraniAc();
    }

    private void EkranAc_Click(object? gonderen, EventArgs e)
    {
        SeciliEkraniAc();
    }

    private void SeciliEkraniAc()
    {
        if (cmbSenaryo.SelectedIndex < 0 || cmbEkran.SelectedIndex < 0)
        {
            return;
        }

        DenemeSenaryosu senaryo = (DenemeSenaryosu)cmbSenaryo.SelectedIndex;
        int secim = cmbEkran.SelectedIndex;
        bool calisanEkrani = (senaryo == DenemeSenaryosu.Odeme && secim == 2) ||
            (senaryo == DenemeSenaryosu.Otopark && secim == 1) ||
            (senaryo == DenemeSenaryosu.Yikama && secim == 1) ||
            (senaryo == DenemeSenaryosu.Kullanici && secim == 3);
        bool girisVeyaKayit = senaryo == DenemeSenaryosu.Kullanici && secim < 2;

        if (!girisVeyaKayit)
        {
            string ad = cmbMusteri.Text;
            if (calisanEkrani)
            {
                ad = "calisan";
            }

            foreach (Kullanici kullanici in OrtakVeriler.Kullanicilar)
            {
                if (kullanici.KullaniciAdi == ad)
                {
                    OrtakVeriler.AktifKullanici = kullanici;
                    break;
                }
            }

            if (OrtakVeriler.AktifKullanici == null)
            {
                lblDenemeDurumu.Text = "Önce bir örnek hesap seçin.";
                return;
            }
        }

        Form ekran;
        switch (senaryo)
        {
            case DenemeSenaryosu.Odeme:
                if (secim == 0)
                {
                    ekran = new OdemeFormu();
                }
                else if (secim == 1)
                {
                    ekran = new GecmisFormu();
                }
                else
                {
                    ekran = new GunlukKazancFormu();
                }
                break;
            case DenemeSenaryosu.Otopark:
                if (secim == 0)
                {
                    ekran = new OtoparkFormu();
                }
                else
                {
                    ekran = new OtoparkDurumFormu();
                }
                break;
            case DenemeSenaryosu.Yikama:
                if (secim == 0)
                {
                    ekran = new YikamaFormu();
                }
                else
                {
                    ekran = new YikamaYonetimFormu();
                }
                break;
            default:
                switch (secim)
                {
                    case 0:
                        ekran = new GirisFormu();
                        break;
                    case 1:
                        ekran = new KayitFormu();
                        break;
                    case 2:
                        ekran = new MusteriFormu();
                        break;
                    default:
                        ekran = new CalisanFormu();
                        break;
                }
                break;
        }

        try
        {
            using (ekran)
            {
                ekran.ShowDialog(this);
            }
        }
        finally
        {
            KullaniciIslemleri.OturumuKapat();
        }
    }

    private void Sifirla_Click(object? gonderen, EventArgs e)
    {
        SenaryoyuHazirla();
    }

    private void NormalAc_Click(object? gonderen, EventArgs e)
    {
        NormalUygulamayiAc = true;
        Close();
    }
}
