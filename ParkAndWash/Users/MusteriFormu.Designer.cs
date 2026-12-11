#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class MusteriFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblKarsilama = null!;
    private Button btnOtopark = null!;
    private Button btnYikama = null!;
    private Button btnOdeme = null!;
    private Button btnGecmis = null!;
    private Button btnCikis = null!;

    private Label lblAracBilgisi = null!;
    private GroupBox grpHizmetler = null!;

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
        lblAracBilgisi = new Label();
        grpHizmetler = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblKarsilama = new Label();
        btnOtopark = new Button();
        btnYikama = new Button();
        btnOdeme = new Button();
        btnGecmis = new Button();
        btnCikis = new Button();
        grpHizmetler.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Müşteri paneli";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Aracınız için bir hizmet seçin.";
        lblAciklama.TabIndex = 1;

        // lblKarsilama
        lblKarsilama.Location = new Point(48, 146);
        lblKarsilama.Name = "lblKarsilama";
        lblKarsilama.Size = new Size(620, 32);
        lblKarsilama.Text = "Oturum bilgisi";
        lblKarsilama.TabIndex = 2;

        // btnOtopark
        btnOtopark.Location = new Point(16, 29);
        btnOtopark.Name = "btnOtopark";
        btnOtopark.Size = new Size(260, 48);
        btnOtopark.Text = "Otopark";
        btnOtopark.TabIndex = 0;
        btnOtopark.Click += Otopark_Click;

        // btnYikama
        btnYikama.Location = new Point(296, 29);
        btnYikama.Name = "btnYikama";
        btnYikama.Size = new Size(260, 48);
        btnYikama.Text = "Oto yıkama";
        btnYikama.TabIndex = 1;
        btnYikama.Click += Yikama_Click;

        // btnOdeme
        btnOdeme.Location = new Point(576, 29);
        btnOdeme.Name = "btnOdeme";
        btnOdeme.Size = new Size(260, 48);
        btnOdeme.Text = "Ödeme ve çıkış";
        btnOdeme.TabIndex = 2;
        btnOdeme.Click += Odeme_Click;

        // btnGecmis
        btnGecmis.Location = new Point(16, 88);
        btnGecmis.Name = "btnGecmis";
        btnGecmis.Size = new Size(260, 48);
        btnGecmis.Text = "İşlem geçmişi";
        btnGecmis.TabIndex = 3;
        btnGecmis.Click += Gecmis_Click;

        // btnCikis
        btnCikis.Location = new Point(48, 418);
        btnCikis.Name = "btnCikis";
        btnCikis.Size = new Size(260, 48);
        btnCikis.Text = "Hesaptan Çıkış";
        btnCikis.TabIndex = 5;
        btnCikis.Click += Cikis_Click;

        lblAracBilgisi.Location = new Point(48, 184);
        lblAracBilgisi.Name = "lblAracBilgisi";
        lblAracBilgisi.Size = new Size(780, 29);
        lblAracBilgisi.Text = "Araç bilgisi";
        lblAracBilgisi.TabIndex = 3;
        Controls.Add(lblAracBilgisi);

        grpHizmetler.Location = new Point(32, 221);
        grpHizmetler.Name = "grpHizmetler";
        grpHizmetler.Size = new Size(900, 150);
        grpHizmetler.Text = "Hizmetler";
        grpHizmetler.TabIndex = 4;
        grpHizmetler.TabStop = false;
        grpHizmetler.Controls.Add(btnOtopark);
        grpHizmetler.Controls.Add(btnYikama);
        grpHizmetler.Controls.Add(btnOdeme);
        grpHizmetler.Controls.Add(btnGecmis);
        Controls.Add(grpHizmetler);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "MusteriFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Müşteri paneli | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblKarsilama);
        Controls.Add(btnCikis);
        Load += Panel_Load;
        grpHizmetler.ResumeLayout(false);
        grpHizmetler.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
