using ParkAndWash.CarWash;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;
using ParkAndWash.Payment;

namespace ParkAndWash.Users;

public partial class MusteriFormu : Form
{
    public MusteriFormu()
    {
        InitializeComponent();
    }

    private void Panel_Load(object? gonderen, EventArgs e)
    {
        Kullanici? kullanici = OrtakVeriler.AktifKullanici;
        if (kullanici != null)
        {
            lblKarsilama.Text = "Hoş geldiniz, " + kullanici.Ad + " " + kullanici.Soyad;
        }

        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        if (arac != null)
        {
            lblAracBilgisi.Text = "Araç: " + arac.Plaka + " | " + arac.Marka + " " + arac.Model;
        }
    }

    private void Otopark_Click(object? gonderen, EventArgs e)
    {
        using (OtoparkFormu ekran = new OtoparkFormu())
        {
            ekran.ShowDialog(this);
        }
    }

    private void Yikama_Click(object? gonderen, EventArgs e)
    {
        using (YikamaFormu ekran = new YikamaFormu())
        {
            ekran.ShowDialog(this);
        }
    }

    private void Odeme_Click(object? gonderen, EventArgs e)
    {
        using (OdemeFormu ekran = new OdemeFormu())
        {
            ekran.ShowDialog(this);
        }
    }

    private void Gecmis_Click(object? gonderen, EventArgs e)
    {
        using (GecmisFormu ekran = new GecmisFormu())
        {
            ekran.ShowDialog(this);
        }
    }

    private void Cikis_Click(object? gonderen, EventArgs e)
    {
        KullaniciIslemleri.OturumuKapat();
        Close();
    }
}
