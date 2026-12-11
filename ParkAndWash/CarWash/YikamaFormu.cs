using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Users;

namespace ParkAndWash.CarWash;

public partial class YikamaFormu : Form
{
    public YikamaFormu()
    {
        InitializeComponent();
    }

    private void YikamaFormu_Load(object? gonderen, EventArgs e)
    {
        cmbYikamaPaketi.SelectedIndex = 0;
        Yenile_Click(gonderen, e);
    }

    private void Secim_Degisti(object? gonderen, EventArgs e)
    {
        if (cmbYikamaPaketi.SelectedIndex < 0)
        {
            return;
        }

        YikamaPaketi secilenPaket = (YikamaPaketi)cmbYikamaPaketi.SelectedIndex;
        decimal ucret = YikamaIslemleri.YikamaUcretiHesapla(secilenPaket, chkCila.Checked, chkJantTemizligi.Checked);
        lblToplamUcret.Text = "Toplam ücret: " + ucret.ToString("N2") + " TL";
    }

    private void Yenile_Click(object? gonderen, EventArgs e)
    {
        AlanDurumunuGoster(lblBirinciAlan, 1);
        AlanDurumunuGoster(lblIkinciAlan, 2);
        lblBekleyenSayisi.Text = "Bekleyen araç: " + YikamaIslemleri.BekleyenYikamalariGetir().Count;

        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        YikamaIslemi? yikama = null;
        if (arac != null)
        {
            yikama = YikamaIslemleri.AracinYikamasiniBul(arac.Kimlik);
        }

        btnTalepOlustur.Enabled = arac != null && yikama == null;
        cmbYikamaPaketi.Enabled = btnTalepOlustur.Enabled;
        chkCila.Enabled = btnTalepOlustur.Enabled;
        chkJantTemizligi.Enabled = btnTalepOlustur.Enabled;

        if (yikama == null)
        {
            lblYikamaDurumu.Text = "Aracınızın yıkama talebi yok.";
            lblYikamaDurumu.BackColor = Gorunum.ArkaPlan;
            Secim_Degisti(gonderen, e);
            return;
        }

        cmbYikamaPaketi.SelectedIndex = (int)yikama.Paket;
        chkCila.Checked = yikama.CilaVarMi;
        chkJantTemizligi.Checked = yikama.JantTemizligiVarMi;
        lblToplamUcret.Text = "Kayıtlı ücret: " + yikama.Ucret.ToString("N2") + " TL";
        switch (yikama.Durum)
        {
            case YikamaDurumu.Bekliyor:
                lblYikamaDurumu.Text = "Aracınız: Bekliyor";
                lblYikamaDurumu.BackColor = Gorunum.BekliyorRengi;
                break;
            case YikamaDurumu.Yikaniyor:
                lblYikamaDurumu.Text = "Aracınız: Yıkanıyor (Alan " + yikama.AlanNumarasi + ")";
                lblYikamaDurumu.BackColor = Gorunum.ArkaPlan;
                break;
            case YikamaDurumu.Tamamlandi:
                lblYikamaDurumu.Text = "Aracınız: Tamamlandı";
                lblYikamaDurumu.BackColor = Gorunum.BosRengi;
                break;
        }
    }

    private void AlanDurumunuGoster(Label etiket, int alanNumarasi)
    {
        if (YikamaIslemleri.AlanBosMu(alanNumarasi))
        {
            etiket.Text = "Alan " + alanNumarasi + ": Müsait";
        }
        else
        {
            etiket.Text = "Alan " + alanNumarasi + ": Dolu";
        }
    }

    private void TalepOlustur_Click(object? gonderen, EventArgs e)
    {
        Arac? arac = KullaniciIslemleri.AktifMusterininAraci();
        if (arac == null || cmbYikamaPaketi.SelectedIndex < 0)
        {
            lblDurum.Text = "Bir araç ve yıkama paketi gerekir.";
            return;
        }

        YikamaPaketi secilenPaket = (YikamaPaketi)cmbYikamaPaketi.SelectedIndex;
        YikamaIslemleri.YikamaTalebiOlustur(arac.Kimlik, secilenPaket,
            chkCila.Checked, chkJantTemizligi.Checked, DateTime.Now, out string mesaj);
        lblDurum.Text = mesaj;
        Yenile_Click(gonderen, e);
    }

    private void Kapat_Click(object? gonderen, EventArgs e)
    {
        Close();
    }
}
