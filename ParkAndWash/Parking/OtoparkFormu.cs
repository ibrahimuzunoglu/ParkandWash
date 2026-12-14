using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Users;

namespace ParkAndWash.Parking;

public partial class OtoparkFormu : Form
{
    public OtoparkFormu()
    {
        InitializeComponent();
    }

    private void OtoparkFormu_Load(object? gonderen, EventArgs e)
    {
        ParkYerleriniGuncelle();
        tmrParkSuresi.Start();
    }

    private void ParkYerleriniGuncelle()
    {
        Button[] parkButonlari =
        {
            btnPark01, btnPark02, btnPark03, btnPark04, btnPark05, btnPark06,
            btnPark07, btnPark08, btnPark09, btnPark10, btnPark11, btnPark12
        };

        for (int sira = 0; sira < parkButonlari.Length; sira++)
        {
            ParkYeri yer = OrtakVeriler.ParkYerleri[sira];
            Button buton = parkButonlari[sira];
            buton.Text = "P" + yer.Numara.ToString("00");

            if (yer.DoluMu)
            {
                buton.BackColor = Gorunum.DoluRengi;
                buton.AccessibleDescription = "Dolu park yeri";
                buton.Enabled = false;
            }
            else
            {
                buton.BackColor = Gorunum.BosRengi;
                buton.AccessibleDescription = "Boş park yeri";
                buton.Enabled = true;
            }
        }

        int bosYerSayisi = OtoparkIslemleri.BosYerSayisiniBul();
        lblBosYer.Text = "Boş park yeri: " + bosYerSayisi;
        lblDoluYer.Text = "Dolu park yeri: " + (Sabitler.OtoparkKapasitesi - bosYerSayisi);
        lblSaatlikUcret.Text = "Başlayan saat: " + Sabitler.SaatlikOtoparkUcreti.ToString("N2") + " TL";
        ParkSuresiniGuncelle();
    }

    private void ParkSuresiniGuncelle()
    {
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        ParkYeri? yer = null;
        if (arac != null)
        {
            yer = OtoparkIslemleri.AracinParkYeriniBul(arac.Kimlik);
        }

        if (arac == null || yer == null || !yer.GirisSaati.HasValue)
        {
            lblParkBilgisi.Text = "Aracınız otoparkta değil.";
            lblParkSuresi.Text = "Park süresi: —";
            lblGuncelUcret.Text = "Güncel ücret: 0,00 TL";
            return;
        }

        DateTime simdi = DateTime.Now;
        TimeSpan parkSuresi = simdi - yer.GirisSaati.Value;
        if (parkSuresi < TimeSpan.Zero)
        {
            parkSuresi = TimeSpan.Zero;
        }

        decimal ucret = OtoparkIslemleri.OtoparkUcretiHesapla(arac.Kimlik, simdi);
        string parkNumarasi = yer.Numara.ToString("00");
        string girisSaati = yer.GirisSaati.Value.ToString("dd.MM.yyyy HH:mm");
        int gecenSaat = (int)parkSuresi.TotalHours;
        lblParkBilgisi.Text = "Yer: P" + parkNumarasi + "   Giriş: " + girisSaati;
        lblParkSuresi.Text = "Park süresi: " + gecenSaat + " saat " +
            parkSuresi.Minutes + " dk " + parkSuresi.Seconds + " sn";
        lblGuncelUcret.Text = "Güncel ücret: " + ucret.ToString("N2") + " TL";
    }

    private void ParkSuresi_Tick(object? gonderen, EventArgs e)
    {
        ParkSuresiniGuncelle();
    }

    private void ParkYeri_Click(object? gonderen, EventArgs e)
    {
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        Button? buton = gonderen as Button;
        if (arac == null || buton == null)
        {
            lblDurum.Text = "Park etmek için bir müşteri aracı ve park yeri gerekir.";
            return;
        }

        string? parkEtiketi = Convert.ToString(buton.Tag);
        int parkNumarasi;
        bool numaraOkundu = int.TryParse(parkEtiketi, out parkNumarasi);
        if (!numaraOkundu)
        {
            lblDurum.Text = "Park etmek için bir müşteri aracı ve park yeri gerekir.";
            return;
        }

        OtoparkIslemleri.AracParkEt(arac.Kimlik, parkNumarasi, DateTime.Now, out string mesaj);
        lblDurum.Text = mesaj;
        ParkYerleriniGuncelle();
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
