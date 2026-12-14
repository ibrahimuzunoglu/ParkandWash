using System.Drawing;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.CarWash;

public partial class YikamaYonetimFormu : Form
{
    public YikamaYonetimFormu()
    {
        InitializeComponent();
    }

    private void YikamaYonetimFormu_Load(object? gonderen, EventArgs e)
    {
        cmbYikamaAlani.SelectedIndex = 0;
        Yenile_Click(gonderen, e);
    }

    private void YikamaBaslat_Click(object? gonderen, EventArgs e)
    {
        int alanNumarasi = cmbYikamaAlani.SelectedIndex + 1;
        YikamaIslemleri.YikamaBaslat(alanNumarasi, out string mesaj);
        lblDurum.Text = mesaj;
        Yenile_Click(gonderen, e);
    }

    private void YikamaTamamla_Click(object? gonderen, EventArgs e)
    {
        int alanNumarasi = cmbYikamaAlani.SelectedIndex + 1;
        YikamaIslemleri.YikamaTamamla(alanNumarasi, out string mesaj);
        lblDurum.Text = mesaj;
        Yenile_Click(gonderen, e);
    }

    private void Yenile_Click(object? gonderen, EventArgs e)
    {
        List<YikamaIslemi> bekleyenler = YikamaIslemleri.BekleyenYikamalariGetir();
        lblBekleyenAraclar.Text = $"Bekleyen araçlar ({bekleyenler.Count})";
        lstBekleyenAraclar.Items.Clear();
        if (bekleyenler.Count > 0)
        {
            lstBekleyenAraclar.BackColor = Gorunum.BekliyorRengi;
        }
        else
        {
            lstBekleyenAraclar.BackColor = SystemColors.Window;
        }

        foreach (YikamaIslemi yikama in bekleyenler)
        {
            Arac? arac = OrtakVeriler.AracBul(yikama.AracKimligi);
            if (arac != null)
            {
                lstBekleyenAraclar.Items.Add(arac.Plaka + " — " + yikama.TalepZamani.ToString("HH:mm"));
            }
        }

        AlanDurumunuGoster(lblBirinciAlan, 1);
        AlanDurumunuGoster(lblIkinciAlan, 2);

        int alanNumarasi = cmbYikamaAlani.SelectedIndex + 1;
        btnYikamaBaslat.Enabled = bekleyenler.Count > 0 && YikamaIslemleri.AlanBosMu(alanNumarasi);
        btnYikamaTamamla.Enabled = YikamaIslemleri.AlandakiYikamayiBul(alanNumarasi) != null;
    }

    private void AlanDurumunuGoster(Label etiket, int alanNumarasi)
    {
        YikamaIslemi? yikama = YikamaIslemleri.AlandakiYikamayiBul(alanNumarasi);
        if (yikama == null)
        {
            etiket.Text = "Alan " + alanNumarasi + ": Müsait";
            return;
        }

        Arac? arac = OrtakVeriler.AracBul(yikama.AracKimligi);
        string plaka = "";
        if (arac != null)
        {
            plaka = arac.Plaka;
        }

        etiket.Text = "Alan " + alanNumarasi + ": " + plaka + " — Yıkanıyor";
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
