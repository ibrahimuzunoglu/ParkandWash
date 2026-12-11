#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.CarWash;

partial class YikamaYonetimFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblBekleyenAraclar = null!;
    private ListBox lstBekleyenAraclar = null!;
    private Label lblSecilenAlan = null!;
    private ComboBox cmbYikamaAlani = null!;
    private Label lblBirinciAlan = null!;
    private Label lblIkinciAlan = null!;
    private Button btnYikamaBaslat = null!;
    private Button btnYikamaTamamla = null!;
    private Label lblDurum = null!;
    private Button btnYenile = null!;
    private Button btnKapat = null!;

    private GroupBox grpBekleyenler = null!;
    private GroupBox grpAlanlar = null!;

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
        grpBekleyenler = new GroupBox();
        grpAlanlar = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblBekleyenAraclar = new Label();
        lstBekleyenAraclar = new ListBox();
        lblSecilenAlan = new Label();
        cmbYikamaAlani = new ComboBox();
        lblBirinciAlan = new Label();
        lblIkinciAlan = new Label();
        btnYikamaBaslat = new Button();
        btnYikamaTamamla = new Button();
        lblDurum = new Label();
        btnYenile = new Button();
        btnKapat = new Button();
        grpBekleyenler.SuspendLayout();
        grpAlanlar.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Yıkama yönetimi";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Çalışan ekranı. Sırayı ve iki yıkama alanını yönetin.";
        lblAciklama.TabIndex = 1;

        // lblBekleyenAraclar
        lblBekleyenAraclar.Location = new Point(16, 26);
        lblBekleyenAraclar.Name = "lblBekleyenAraclar";
        lblBekleyenAraclar.Size = new Size(480, 32);
        lblBekleyenAraclar.Text = "Bekleyen araçlar";
        lblBekleyenAraclar.TabIndex = 0;

        // lstBekleyenAraclar
        lstBekleyenAraclar.Location = new Point(16, 71);
        lstBekleyenAraclar.Name = "lstBekleyenAraclar";
        lstBekleyenAraclar.Size = new Size(465, 235);
        lstBekleyenAraclar.TabIndex = 1;

        // lblSecilenAlan
        lblSecilenAlan.Location = new Point(16, 26);
        lblSecilenAlan.Name = "lblSecilenAlan";
        lblSecilenAlan.Size = new Size(480, 32);
        lblSecilenAlan.Text = "İşlem yapılacak alan";
        lblSecilenAlan.TabIndex = 0;

        // cmbYikamaAlani
        cmbYikamaAlani.Location = new Point(16, 71);
        cmbYikamaAlani.Name = "cmbYikamaAlani";
        cmbYikamaAlani.Size = new Size(260, 38);
        cmbYikamaAlani.TabIndex = 1;
        cmbYikamaAlani.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbYikamaAlani.SelectedIndexChanged += Yenile_Click;
        cmbYikamaAlani.Items.AddRange(new object[] { "1. alan", "2. alan" });

        // lblBirinciAlan
        lblBirinciAlan.Location = new Point(16, 128);
        lblBirinciAlan.Name = "lblBirinciAlan";
        lblBirinciAlan.Size = new Size(480, 32);
        lblBirinciAlan.Text = "Yıkama alanı 1";
        lblBirinciAlan.TabIndex = 2;

        // lblIkinciAlan
        lblIkinciAlan.Location = new Point(16, 170);
        lblIkinciAlan.Name = "lblIkinciAlan";
        lblIkinciAlan.Size = new Size(480, 32);
        lblIkinciAlan.Text = "Yıkama alanı 2";
        lblIkinciAlan.TabIndex = 3;

        // btnYikamaBaslat
        btnYikamaBaslat.Location = new Point(16, 229);
        btnYikamaBaslat.Name = "btnYikamaBaslat";
        btnYikamaBaslat.Size = new Size(245, 48);
        btnYikamaBaslat.Text = "Yıkamayı başlat";
        btnYikamaBaslat.TabIndex = 4;
        btnYikamaBaslat.Click += YikamaBaslat_Click;

        // btnYikamaTamamla
        btnYikamaTamamla.Location = new Point(276, 229);
        btnYikamaTamamla.Name = "btnYikamaTamamla";
        btnYikamaTamamla.Size = new Size(245, 48);
        btnYikamaTamamla.Text = "Yıkamayı tamamla";
        btnYikamaTamamla.TabIndex = 5;
        btnYikamaTamamla.Click += YikamaTamamla_Click;

        // lblDurum
        lblDurum.Location = new Point(48, 477);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(1096, 32);
        lblDurum.Text = "İşlem yapılacak alanı seçin.";
        lblDurum.TabIndex = 4;

        // btnYenile
        btnYenile.Location = new Point(48, 544);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(245, 48);
        btnYenile.Text = "Yenile";
        btnYenile.TabIndex = 5;
        btnYenile.Click += Yenile_Click;

        // btnKapat
        btnKapat.Location = new Point(309, 544);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 6;
        btnKapat.Click += Kapat_Click;

        grpBekleyenler.Location = new Point(32, 125);
        grpBekleyenler.Name = "grpBekleyenler";
        grpBekleyenler.Size = new Size(512, 320);
        grpBekleyenler.Text = "Yıkama Sırası";
        grpBekleyenler.TabIndex = 2;
        grpBekleyenler.TabStop = false;
        grpBekleyenler.Controls.Add(lblBekleyenAraclar);
        grpBekleyenler.Controls.Add(lstBekleyenAraclar);
        Controls.Add(grpBekleyenler);

        grpAlanlar.Location = new Point(562, 125);
        grpAlanlar.Name = "grpAlanlar";
        grpAlanlar.Size = new Size(543, 296);
        grpAlanlar.Text = "Yıkama Alanları";
        grpAlanlar.TabIndex = 3;
        grpAlanlar.TabStop = false;
        grpAlanlar.Controls.Add(lblSecilenAlan);
        grpAlanlar.Controls.Add(cmbYikamaAlani);
        grpAlanlar.Controls.Add(lblBirinciAlan);
        grpAlanlar.Controls.Add(lblIkinciAlan);
        grpAlanlar.Controls.Add(btnYikamaBaslat);
        grpAlanlar.Controls.Add(btnYikamaTamamla);
        Controls.Add(grpAlanlar);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "YikamaYonetimFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Yıkama yönetimi | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDurum);
        Controls.Add(btnYenile);
        Controls.Add(btnKapat);
        Load += YikamaYonetimFormu_Load;
        grpBekleyenler.ResumeLayout(false);
        grpBekleyenler.PerformLayout();
        grpAlanlar.ResumeLayout(false);
        grpAlanlar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
