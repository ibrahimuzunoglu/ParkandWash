#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class KayitFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblAd = null!;
    private TextBox txtAd = null!;
    private Label lblSoyad = null!;
    private TextBox txtSoyad = null!;
    private Label lblKullaniciAdi = null!;
    private TextBox txtKullaniciAdi = null!;
    private Label lblSifre = null!;
    private TextBox txtSifre = null!;
    private Label lblPlaka = null!;
    private TextBox txtPlaka = null!;
    private Label lblMarka = null!;
    private TextBox txtMarka = null!;
    private Label lblAracModeli = null!;
    private TextBox txtAracModeli = null!;
    private Label lblDurum = null!;
    private Button btnKayitOl = null!;
    private Button btnKapat = null!;

    private GroupBox grpKullanici = null!;
    private GroupBox grpArac = null!;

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
        grpKullanici = new GroupBox();
        grpArac = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblAd = new Label();
        txtAd = new TextBox();
        lblSoyad = new Label();
        txtSoyad = new TextBox();
        lblKullaniciAdi = new Label();
        txtKullaniciAdi = new TextBox();
        lblSifre = new Label();
        txtSifre = new TextBox();
        lblPlaka = new Label();
        txtPlaka = new TextBox();
        lblMarka = new Label();
        txtMarka = new TextBox();
        lblAracModeli = new Label();
        txtAracModeli = new TextBox();
        lblDurum = new Label();
        btnKayitOl = new Button();
        btnKapat = new Button();
        grpKullanici.SuspendLayout();
        grpArac.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(714, 50);
        lblBaslik.Text = "Müşteri kaydı";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(714, 29);
        lblAciklama.Text = "Hesap ve araç bilgilerinizi girin.";
        lblAciklama.TabIndex = 1;

        // lblAd
        lblAd.Location = new Point(16, 26);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(320, 32);
        lblAd.Text = "Ad";
        lblAd.TabIndex = 0;

        // txtAd
        txtAd.Location = new Point(16, 59);
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(320, 34);
        txtAd.TabIndex = 1;

        // lblSoyad
        lblSoyad.Location = new Point(16, 105);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Size = new Size(320, 32);
        lblSoyad.Text = "Soyad";
        lblSoyad.TabIndex = 2;

        // txtSoyad
        txtSoyad.Location = new Point(16, 138);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Size = new Size(320, 34);
        txtSoyad.TabIndex = 3;

        // lblKullaniciAdi
        lblKullaniciAdi.Location = new Point(16, 184);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Size = new Size(320, 32);
        lblKullaniciAdi.Text = "Kullanıcı adı";
        lblKullaniciAdi.TabIndex = 4;

        // txtKullaniciAdi
        txtKullaniciAdi.Location = new Point(16, 217);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Size = new Size(320, 34);
        txtKullaniciAdi.TabIndex = 5;

        // lblSifre
        lblSifre.Location = new Point(16, 263);
        lblSifre.Name = "lblSifre";
        lblSifre.Size = new Size(320, 32);
        lblSifre.Text = "Şifre";
        lblSifre.TabIndex = 6;

        // txtSifre
        txtSifre.Location = new Point(16, 296);
        txtSifre.Name = "txtSifre";
        txtSifre.Size = new Size(320, 34);
        txtSifre.TabIndex = 7;
        txtSifre.UseSystemPasswordChar = true;

        // lblPlaka
        lblPlaka.Location = new Point(16, 26);
        lblPlaka.Name = "lblPlaka";
        lblPlaka.Size = new Size(320, 32);
        lblPlaka.Text = "Araç plakası";
        lblPlaka.TabIndex = 0;

        // txtPlaka
        txtPlaka.Location = new Point(16, 59);
        txtPlaka.Name = "txtPlaka";
        txtPlaka.Size = new Size(320, 34);
        txtPlaka.TabIndex = 1;

        // lblMarka
        lblMarka.Location = new Point(16, 105);
        lblMarka.Name = "lblMarka";
        lblMarka.Size = new Size(320, 32);
        lblMarka.Text = "Araç markası";
        lblMarka.TabIndex = 2;

        // txtMarka
        txtMarka.Location = new Point(16, 138);
        txtMarka.Name = "txtMarka";
        txtMarka.Size = new Size(320, 34);
        txtMarka.TabIndex = 3;

        // lblAracModeli
        lblAracModeli.Location = new Point(16, 184);
        lblAracModeli.Name = "lblAracModeli";
        lblAracModeli.Size = new Size(320, 32);
        lblAracModeli.Text = "Araç modeli";
        lblAracModeli.TabIndex = 4;

        // txtAracModeli
        txtAracModeli.Location = new Point(16, 217);
        txtAracModeli.Name = "txtAracModeli";
        txtAracModeli.Size = new Size(320, 34);
        txtAracModeli.TabIndex = 5;

        // lblDurum
        lblDurum.Location = new Point(48, 487);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(700, 43);
        lblDurum.TabIndex = 4;

        // btnKayitOl
        btnKayitOl.Location = new Point(48, 553);
        btnKayitOl.Name = "btnKayitOl";
        btnKayitOl.Size = new Size(245, 48);
        btnKayitOl.Text = "Kayıt ol";
        btnKayitOl.TabIndex = 5;
        btnKayitOl.Click += Kayit_Click;

        // btnKapat
        btnKapat.Location = new Point(309, 553);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 6;
        btnKapat.Click += Kapat_Click;

        grpKullanici.Location = new Point(32, 122);
        grpKullanici.Name = "grpKullanici";
        grpKullanici.Size = new Size(370, 352);
        grpKullanici.Text = "Kullanıcı Bilgileri";
        grpKullanici.TabIndex = 2;
        grpKullanici.TabStop = false;
        grpKullanici.Controls.Add(lblAd);
        grpKullanici.Controls.Add(txtAd);
        grpKullanici.Controls.Add(lblSoyad);
        grpKullanici.Controls.Add(txtSoyad);
        grpKullanici.Controls.Add(lblKullaniciAdi);
        grpKullanici.Controls.Add(txtKullaniciAdi);
        grpKullanici.Controls.Add(lblSifre);
        grpKullanici.Controls.Add(txtSifre);
        Controls.Add(grpKullanici);

        grpArac.Location = new Point(414, 122);
        grpArac.Name = "grpArac";
        grpArac.Size = new Size(367, 352);
        grpArac.Text = "Araç Bilgileri";
        grpArac.TabIndex = 3;
        grpArac.TabStop = false;
        grpArac.Controls.Add(lblPlaka);
        grpArac.Controls.Add(txtPlaka);
        grpArac.Controls.Add(lblMarka);
        grpArac.Controls.Add(txtMarka);
        grpArac.Controls.Add(lblAracModeli);
        grpArac.Controls.Add(txtAracModeli);
        Controls.Add(grpArac);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(810, 650);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "KayitFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Müşteri kaydı | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDurum);
        Controls.Add(btnKayitOl);
        Controls.Add(btnKapat);
        AcceptButton = btnKayitOl;
        grpKullanici.ResumeLayout(false);
        grpKullanici.PerformLayout();
        grpArac.ResumeLayout(false);
        grpArac.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
