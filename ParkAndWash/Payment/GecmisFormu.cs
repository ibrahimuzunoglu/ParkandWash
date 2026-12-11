using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Payment;

public partial class GecmisFormu : Form
{
    public GecmisFormu()
    {
        InitializeComponent();
    }

    private void Yenile_Click(object? gonderen, EventArgs e)
    {
        dgvGecmis.Rows.Clear();

        Kullanici? kullanici = OrtakVeriler.AktifKullanici;
        if (kullanici == null || kullanici.Rol != KullaniciRolu.Musteri)
        {
            lblDurum.Text = "Geçmiş ekranı için müşteri oturumu gerekir.";
            return;
        }

        List<Odeme> gecmis = OdemeIslemleri.MusteriGecmisiniGetir(kullanici.Kimlik);
        for (int sira = gecmis.Count - 1; sira >= 0; sira--)
        {
            Odeme odeme = gecmis[sira];
            dgvGecmis.Rows.Add(odeme.Tarih.ToString("dd.MM.yyyy HH:mm"),
                odeme.OtoparkUcreti.ToString("N2"), odeme.YikamaUcreti.ToString("N2"),
                odeme.Indirim.ToString("N2"), odeme.ToplamUcret.ToString("N2"));
        }

        lblDurum.Text = "Tamamlanan işlem sayısı: " + gecmis.Count;
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
