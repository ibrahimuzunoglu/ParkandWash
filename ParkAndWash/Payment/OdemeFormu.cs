using ParkAndWash.Common.Models;
using ParkAndWash.Users;

namespace ParkAndWash.Payment;

public partial class OdemeFormu : Form
{
    public OdemeFormu()
    {
        InitializeComponent();
    }

    private void Yenile_Click(object? gonderen, EventArgs e)
    {
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        if (arac == null)
        {
            btnOdemeYap.Enabled = false;
            lblDurum.Text = "Ödeme için müşteri aracı gerekir.";
            return;
        }

        Odeme tutar = OdemeIslemleri.ToplamUcretHesapla(arac.Kimlik, DateTime.Now);
        lblOtoparkUcreti.Text = "Otopark ücreti: " + tutar.OtoparkUcreti.ToString("N2") + " TL";
        lblYikamaUcreti.Text = "Yıkama ücreti: " + tutar.YikamaUcreti.ToString("N2") + " TL";
        lblIndirim.Text = "İndirim: " + tutar.Indirim.ToString("N2") + " TL";
        lblToplamUcret.Text = "Toplam ücret: " + tutar.ToplamUcret.ToString("N2") + " TL";

        btnOdemeYap.Enabled = OdemeIslemleri.CikisYapabilirMi(arac.Kimlik, out string mesaj);
        if (btnOdemeYap.Enabled)
        {
            lblDurum.Text = "Tutarı kontrol edip ödeme yapabilirsiniz.";
        }
        else
        {
            lblDurum.Text = mesaj;
        }
    }

    private void OdemeYap_Click(object? gonderen, EventArgs e)
    {
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        if (arac == null)
        {
            return;
        }

        bool odendi = OdemeIslemleri.OdemeYap(arac.Kimlik, DateTime.Now, out string mesaj);
        Yenile_Click(gonderen, e);
        lblDurum.Text = mesaj;
        if (odendi)
        {
            MessageBox.Show(this, mesaj, "Ödeme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
