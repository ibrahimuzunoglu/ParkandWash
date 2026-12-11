namespace ParkAndWash.Users;

public partial class KayitFormu : Form
{
    public string KayitliKullaniciAdi { get; private set; } = "";

    public KayitFormu()
    {
        InitializeComponent();
    }

    private void Kayit_Click(object? gonderen, EventArgs e)
    {
        bool kaydedildi = KullaniciIslemleri.KullaniciKaydet(txtAd.Text, txtSoyad.Text,
            txtKullaniciAdi.Text, txtSifre.Text, txtPlaka.Text, txtMarka.Text,
            txtAracModeli.Text, out string mesaj);

        if (!kaydedildi)
        {
            lblDurum.Text = mesaj;
            return;
        }

        KayitliKullaniciAdi = txtKullaniciAdi.Text.Trim();
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
