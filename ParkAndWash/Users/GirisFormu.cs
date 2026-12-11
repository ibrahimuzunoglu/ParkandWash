using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Users;

public partial class GirisFormu : Form
{
    public GirisFormu()
    {
        InitializeComponent();
    }

    private void Giris_Click(object? gonderen, EventArgs e)
    {
        if (!KullaniciIslemleri.GirisYap(txtKullaniciAdi.Text, txtSifre.Text, out string mesaj))
        {
            lblDurum.Text = mesaj;
            txtSifre.Clear();
            txtSifre.Focus();
            return;
        }

        txtSifre.Clear();
        lblDurum.Text = "";
        Form panel;
        if (OrtakVeriler.AktifKullanici?.Rol == KullaniciRolu.Calisan)
        {
            panel = new CalisanFormu();
        }
        else
        {
            panel = new MusteriFormu();
        }

        Hide();
        try
        {
            using (panel)
            {
                panel.ShowDialog();
            }
        }
        finally
        {
            KullaniciIslemleri.OturumuKapat();
            Show();
            txtKullaniciAdi.Focus();
        }
    }

    private void Kayit_Click(object? gonderen, EventArgs e)
    {
        using (KayitFormu kayit = new KayitFormu())
        {
            if (kayit.ShowDialog(this) == DialogResult.OK)
            {
                txtKullaniciAdi.Text = kayit.KayitliKullaniciAdi;
                txtSifre.Clear();
                lblDurum.Text = "Kayıt tamamlandı. Şifrenizle giriş yapın.";
                txtSifre.Focus();
            }
        }
    }
}
