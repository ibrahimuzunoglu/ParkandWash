using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Parking;

public partial class OtoparkDurumFormu : Form
{
    public OtoparkDurumFormu()
    {
        InitializeComponent();
    }

    private void Yenile_Click(object? gonderen, EventArgs e)
    {
        int bosYerSayisi = OtoparkIslemleri.BosYerSayisiniBul();
        int doluYerSayisi = Sabitler.OtoparkKapasitesi - bosYerSayisi;
        lblDoluluk.Text = $"Dolu: {doluYerSayisi} / {Sabitler.OtoparkKapasitesi}   Boş: {bosYerSayisi}";

        dgvParkYerleri.Rows.Clear();
        foreach (ParkYeri yer in OrtakVeriler.ParkYerleri)
        {
            string durum = "Boş";
            string plaka = "";
            string giris = "";
            if (yer.DoluMu)
            {
                durum = "Dolu";
                if (yer.AracKimligi.HasValue)
                {
                    Arac? arac = OrtakVeriler.AracBul(yer.AracKimligi.Value);
                    if (arac != null)
                    {
                        plaka = arac.Plaka;
                    }
                }

                if (yer.GirisSaati.HasValue)
                {
                    giris = yer.GirisSaati.Value.ToString("dd.MM.yyyy HH:mm");
                }
            }

            dgvParkYerleri.Rows.Add("P" + yer.Numara.ToString("00"), durum, plaka, giris);
        }

        lblDurum.Text = "Toplam " + doluYerSayisi + " araç otoparkta.";
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
