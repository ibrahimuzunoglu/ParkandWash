using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;

namespace ParkAndWash.Payment;

public partial class GunlukKazancFormu : Form
{
    public GunlukKazancFormu()
    {
        InitializeComponent();
    }

    private void Yenile_Click(object? gonderen, EventArgs e)
    {
        DateTime secilenGun = dtpGun.Value.Date;
        GunlukKazanc kazanc = OdemeIslemleri.GunlukKazanciHesapla(secilenGun);

        lblOtoparkGeliri.Text = "Net otopark: " + kazanc.OtoparkGeliri.ToString("N2") + " TL";
        lblYikamaGeliri.Text = "Yıkama geliri: " + kazanc.YikamaGeliri.ToString("N2") + " TL";
        lblToplamKazanc.Text = "Toplam kazanç: " + kazanc.ToplamKazanc.ToString("N2") + " TL";
        lblAracSayisi.Text = "Hizmet verilen araç: " + kazanc.AracSayisi;

        int doluYerSayisi = Sabitler.OtoparkKapasitesi - OtoparkIslemleri.BosYerSayisiniBul();
        lblDoluluk.Text = $"Anlık park doluluğu: {doluYerSayisi} / {Sabitler.OtoparkKapasitesi}";

        dgvOdemeler.Rows.Clear();
        for (int sira = OrtakVeriler.Odemeler.Count - 1; sira >= 0; sira--)
        {
            Odeme odeme = OrtakVeriler.Odemeler[sira];
            if (odeme.Tarih.Date != secilenGun)
            {
                continue;
            }

            Arac? arac = OrtakVeriler.AracBul(odeme.AracKimligi);
            string plaka = "";
            if (arac != null)
            {
                plaka = arac.Plaka;
            }

            dgvOdemeler.Rows.Add(odeme.Tarih.ToString("HH:mm"), plaka,
                odeme.OtoparkUcreti.ToString("N2"), odeme.YikamaUcreti.ToString("N2"),
                odeme.Indirim.ToString("N2"), odeme.ToplamUcret.ToString("N2"));
        }
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
