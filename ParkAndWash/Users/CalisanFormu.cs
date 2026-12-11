using ParkAndWash.CarWash;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;
using ParkAndWash.Payment;

namespace ParkAndWash.Users;

public partial class CalisanFormu : Form
{
    public CalisanFormu()
    {
        InitializeComponent();
    }

    private void Panel_Load(object? gonderen, EventArgs e)
    {
        Kullanici? kullanici = OrtakVeriler.AktifKullanici;
        if (kullanici != null)
        {
            lblKarsilama.Text = "Çalışan: " + kullanici.Ad + " " + kullanici.Soyad +
                " (" + kullanici.KullaniciAdi + ")";
        }
    }

    private void Otopark_Click(object? gonderen, EventArgs e)
    {
        using (OtoparkDurumFormu ekran = new OtoparkDurumFormu())
        {
            ekran.ShowDialog(this);
        }
    }

    private void Yikama_Click(object? gonderen, EventArgs e)
    {
        using (YikamaYonetimFormu ekran = new YikamaYonetimFormu())
        {
            ekran.ShowDialog(this);
        }
    }

    private void GunlukKazanc_Click(object? gonderen, EventArgs e)
    {
        using (GunlukKazancFormu ekran = new GunlukKazancFormu())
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
