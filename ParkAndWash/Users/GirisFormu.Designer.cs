#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class GirisFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblKullaniciAdi = null!;
    private TextBox txtKullaniciAdi = null!;
    private Label lblSifre = null!;
    private TextBox txtSifre = null!;
    private Label lblDurum = null!;
    private Button btnGiris = null!;
    private Button btnKayitOl = null!;

    private GroupBox grpGiris = null!;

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
        grpGiris = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblKullaniciAdi = new Label();
        txtKullaniciAdi = new TextBox();
        lblSifre = new Label();
        txtSifre = new TextBox();
        lblDurum = new Label();
        btnGiris = new Button();
        btnKayitOl = new Button();
        grpGiris.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(624, 50);
        lblBaslik.Text = "Park & Wash";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(624, 29);
        lblAciklama.Text = "Otopark ve oto yıkama yönetim sistemi";
        lblAciklama.TabIndex = 1;

        // lblKullaniciAdi
        lblKullaniciAdi.Location = new Point(16, 23);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Size = new Size(320, 32);
        lblKullaniciAdi.Text = "Kullanıcı adı";
        lblKullaniciAdi.TabIndex = 0;

        // txtKullaniciAdi
        txtKullaniciAdi.Location = new Point(16, 59);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Size = new Size(320, 34);
        txtKullaniciAdi.TabIndex = 1;

        // lblSifre
        lblSifre.Location = new Point(16, 108);
        lblSifre.Name = "lblSifre";
        lblSifre.Size = new Size(320, 32);
        lblSifre.Text = "Şifre";
        lblSifre.TabIndex = 2;

        // txtSifre
        txtSifre.Location = new Point(16, 143);
        txtSifre.Name = "txtSifre";
        txtSifre.Size = new Size(320, 34);
        txtSifre.TabIndex = 3;
        txtSifre.UseSystemPasswordChar = true;

        // lblDurum
        lblDurum.Location = new Point(48, 328);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(620, 43);
        lblDurum.TabIndex = 3;

        // btnGiris
        btnGiris.Location = new Point(48, 393);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(228, 48);
        btnGiris.Text = "Giriş yap";
        btnGiris.TabIndex = 4;
        btnGiris.Click += Giris_Click;

        // btnKayitOl
        btnKayitOl.Location = new Point(292, 393);
        btnKayitOl.Name = "btnKayitOl";
        btnKayitOl.Size = new Size(228, 48);
        btnKayitOl.Text = "Müşteri kaydı";
        btnKayitOl.TabIndex = 5;
        btnKayitOl.Click += Kayit_Click;

        grpGiris.Location = new Point(32, 127);
        grpGiris.Name = "grpGiris";
        grpGiris.Size = new Size(525, 188);
        grpGiris.Text = "Oturum Bilgileri";
        grpGiris.TabIndex = 2;
        grpGiris.TabStop = false;
        grpGiris.Controls.Add(lblKullaniciAdi);
        grpGiris.Controls.Add(txtKullaniciAdi);
        grpGiris.Controls.Add(lblSifre);
        grpGiris.Controls.Add(txtSifre);
        Controls.Add(grpGiris);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(720, 510);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "GirisFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Park & Wash | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDurum);
        Controls.Add(btnGiris);
        Controls.Add(btnKayitOl);
        AcceptButton = btnGiris;
        grpGiris.ResumeLayout(false);
        grpGiris.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
