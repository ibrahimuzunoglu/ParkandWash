#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class CalisanFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblKarsilama = null!;
    private Button btnOtopark = null!;
    private Button btnYikama = null!;
    private Button btnGunlukKazanc = null!;
    private Button btnCikis = null!;

    private GroupBox grpYonetim = null!;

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
        grpYonetim = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblKarsilama = new Label();
        btnOtopark = new Button();
        btnYikama = new Button();
        btnGunlukKazanc = new Button();
        btnCikis = new Button();
        grpYonetim.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Çalışan paneli";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "İşletme ekranlarından birini seçin.";
        lblAciklama.TabIndex = 1;

        // lblKarsilama
        lblKarsilama.Location = new Point(48, 165);
        lblKarsilama.Name = "lblKarsilama";
        lblKarsilama.Size = new Size(620, 32);
        lblKarsilama.Text = "Oturum bilgisi";
        lblKarsilama.TabIndex = 2;

        // btnOtopark
        btnOtopark.Location = new Point(16, 31);
        btnOtopark.Name = "btnOtopark";
        btnOtopark.Size = new Size(260, 48);
        btnOtopark.Text = "Otopark Durumu";
        btnOtopark.TabIndex = 0;
        btnOtopark.Click += Otopark_Click;

        // btnYikama
        btnYikama.Location = new Point(296, 31);
        btnYikama.Name = "btnYikama";
        btnYikama.Size = new Size(260, 48);
        btnYikama.Text = "Yıkama yönetimi";
        btnYikama.TabIndex = 1;
        btnYikama.Click += Yikama_Click;

        // btnGunlukKazanc
        btnGunlukKazanc.Location = new Point(576, 31);
        btnGunlukKazanc.Name = "btnGunlukKazanc";
        btnGunlukKazanc.Size = new Size(260, 48);
        btnGunlukKazanc.Text = "Günlük kazanç";
        btnGunlukKazanc.TabIndex = 2;
        btnGunlukKazanc.Click += GunlukKazanc_Click;

        // btnCikis
        btnCikis.Location = new Point(48, 418);
        btnCikis.Name = "btnCikis";
        btnCikis.Size = new Size(260, 48);
        btnCikis.Text = "Hesaptan Çıkış";
        btnCikis.TabIndex = 4;
        btnCikis.Click += Cikis_Click;

        grpYonetim.Location = new Point(32, 199);
        grpYonetim.Name = "grpYonetim";
        grpYonetim.Size = new Size(900, 100);
        grpYonetim.Text = "Çalışan İşlemleri";
        grpYonetim.TabIndex = 3;
        grpYonetim.TabStop = false;
        grpYonetim.Controls.Add(btnOtopark);
        grpYonetim.Controls.Add(btnYikama);
        grpYonetim.Controls.Add(btnGunlukKazanc);
        Controls.Add(grpYonetim);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "CalisanFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çalışan paneli | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblKarsilama);
        Controls.Add(btnCikis);
        Load += Panel_Load;
        grpYonetim.ResumeLayout(false);
        grpYonetim.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
