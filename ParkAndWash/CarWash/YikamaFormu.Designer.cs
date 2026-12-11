#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.CarWash;

partial class YikamaFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblPaket = null!;
    private ComboBox cmbYikamaPaketi = null!;
    private CheckBox chkCila = null!;
    private CheckBox chkJantTemizligi = null!;
    private Label lblToplamUcret = null!;
    private Label lblBirinciAlan = null!;
    private Label lblIkinciAlan = null!;
    private Label lblBekleyenSayisi = null!;
    private Label lblYikamaDurumu = null!;
    private Label lblDurum = null!;
    private Button btnTalepOlustur = null!;
    private Button btnYenile = null!;
    private Button btnKapat = null!;

    private GroupBox grpPaket = null!;
    private GroupBox grpYikamaDurumu = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer tarafından yönetilen kod

    private void InitializeComponent()
    {
        grpPaket = new GroupBox();
        grpYikamaDurumu = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblPaket = new Label();
        cmbYikamaPaketi = new ComboBox();
        chkCila = new CheckBox();
        chkJantTemizligi = new CheckBox();
        lblToplamUcret = new Label();
        lblBirinciAlan = new Label();
        lblIkinciAlan = new Label();
        lblBekleyenSayisi = new Label();
        lblYikamaDurumu = new Label();
        lblDurum = new Label();
        btnTalepOlustur = new Button();
        btnYenile = new Button();
        btnKapat = new Button();
        grpPaket.SuspendLayout();
        grpYikamaDurumu.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Oto yıkama";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Paket seçimi, yıkama alanları ve aracınızın durumu.";
        lblAciklama.TabIndex = 1;

        // lblPaket
        lblPaket.Location = new Point(16, 28);
        lblPaket.Name = "lblPaket";
        lblPaket.Size = new Size(480, 32);
        lblPaket.Text = "Yıkama paketi";
        lblPaket.TabIndex = 0;

        // cmbYikamaPaketi
        cmbYikamaPaketi.Location = new Point(16, 63);
        cmbYikamaPaketi.Name = "cmbYikamaPaketi";
        cmbYikamaPaketi.Size = new Size(320, 38);
        cmbYikamaPaketi.TabIndex = 1;
        cmbYikamaPaketi.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbYikamaPaketi.Items.AddRange(new object[] { "Dış yıkama", "İç-dış yıkama", "Detaylı temizlik" });
        cmbYikamaPaketi.SelectedIndexChanged += Secim_Degisti;

        // chkCila
        chkCila.Location = new Point(16, 119);
        chkCila.Name = "chkCila";
        chkCila.Size = new Size(280, 34);
        chkCila.Text = "Cila";
        chkCila.TabIndex = 2;
        chkCila.CheckedChanged += Secim_Degisti;

        // chkJantTemizligi
        chkJantTemizligi.Location = new Point(16, 161);
        chkJantTemizligi.Name = "chkJantTemizligi";
        chkJantTemizligi.Size = new Size(280, 34);
        chkJantTemizligi.Text = "Jant temizliği";
        chkJantTemizligi.TabIndex = 3;
        chkJantTemizligi.CheckedChanged += Secim_Degisti;

        // lblToplamUcret
        lblToplamUcret.Location = new Point(16, 217);
        lblToplamUcret.Name = "lblToplamUcret";
        lblToplamUcret.Size = new Size(540, 34);
        lblToplamUcret.Text = "Toplam ücret";
        lblToplamUcret.TabIndex = 4;

        // lblBirinciAlan
        lblBirinciAlan.Location = new Point(16, 33);
        lblBirinciAlan.Name = "lblBirinciAlan";
        lblBirinciAlan.Size = new Size(480, 32);
        lblBirinciAlan.Text = "Yıkama alanı 1";
        lblBirinciAlan.TabIndex = 0;

        // lblIkinciAlan
        lblIkinciAlan.Location = new Point(16, 76);
        lblIkinciAlan.Name = "lblIkinciAlan";
        lblIkinciAlan.Size = new Size(480, 32);
        lblIkinciAlan.Text = "Yıkama alanı 2";
        lblIkinciAlan.TabIndex = 1;

        // lblBekleyenSayisi
        lblBekleyenSayisi.Location = new Point(16, 119);
        lblBekleyenSayisi.Name = "lblBekleyenSayisi";
        lblBekleyenSayisi.Size = new Size(480, 32);
        lblBekleyenSayisi.Text = "Bekleyen araç";
        lblBekleyenSayisi.TabIndex = 2;

        // lblYikamaDurumu
        lblYikamaDurumu.Location = new Point(16, 162);
        lblYikamaDurumu.Name = "lblYikamaDurumu";
        lblYikamaDurumu.Size = new Size(480, 32);
        lblYikamaDurumu.Text = "Aracınızın yıkama durumu";
        lblYikamaDurumu.TabIndex = 3;

        // lblDurum
        lblDurum.Location = new Point(48, 457);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(1096, 32);
        lblDurum.Text = "Talep oluşturmak için bir paket seçin.";
        lblDurum.TabIndex = 4;

        // btnTalepOlustur
        btnTalepOlustur.Location = new Point(48, 521);
        btnTalepOlustur.Name = "btnTalepOlustur";
        btnTalepOlustur.Size = new Size(245, 48);
        btnTalepOlustur.Text = "Talep oluştur";
        btnTalepOlustur.TabIndex = 5;
        btnTalepOlustur.Click += TalepOlustur_Click;

        // btnYenile
        btnYenile.Location = new Point(309, 521);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(245, 48);
        btnYenile.Text = "Durumu yenile";
        btnYenile.TabIndex = 6;
        btnYenile.Click += Yenile_Click;

        // btnKapat
        btnKapat.Location = new Point(570, 521);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 7;
        btnKapat.Click += Kapat_Click;

        grpPaket.Location = new Point(32, 128);
        grpPaket.Name = "grpPaket";
        grpPaket.Size = new Size(571, 274);
        grpPaket.Text = "Paket ve Ekstralar";
        grpPaket.TabIndex = 2;
        grpPaket.TabStop = false;
        grpPaket.Controls.Add(lblPaket);
        grpPaket.Controls.Add(cmbYikamaPaketi);
        grpPaket.Controls.Add(chkCila);
        grpPaket.Controls.Add(chkJantTemizligi);
        grpPaket.Controls.Add(lblToplamUcret);
        Controls.Add(grpPaket);

        grpYikamaDurumu.Location = new Point(614, 128);
        grpYikamaDurumu.Name = "grpYikamaDurumu";
        grpYikamaDurumu.Size = new Size(522, 214);
        grpYikamaDurumu.Text = "Yıkama Durumu";
        grpYikamaDurumu.TabIndex = 3;
        grpYikamaDurumu.TabStop = false;
        grpYikamaDurumu.Controls.Add(lblBirinciAlan);
        grpYikamaDurumu.Controls.Add(lblIkinciAlan);
        grpYikamaDurumu.Controls.Add(lblBekleyenSayisi);
        grpYikamaDurumu.Controls.Add(lblYikamaDurumu);
        Controls.Add(grpYikamaDurumu);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "YikamaFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Oto yıkama | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDurum);
        Controls.Add(btnTalepOlustur);
        Controls.Add(btnYenile);
        Controls.Add(btnKapat);
        Load += YikamaFormu_Load;
        grpPaket.ResumeLayout(false);
        grpPaket.PerformLayout();
        grpYikamaDurumu.ResumeLayout(false);
        grpYikamaDurumu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
