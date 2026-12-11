#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Development;

partial class DenemeMenusu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblSenaryo = null!;
    private ComboBox cmbSenaryo = null!;
    private Label lblMusteri = null!;
    private ComboBox cmbMusteri = null!;
    private Label lblDenemeDurumu = null!;
    private Button btnOdeme = null!;
    private Button btnOtopark = null!;
    private Button btnYikama = null!;
    private Button btnKullanicilar = null!;
    private Label lblEkran = null!;
    private ComboBox cmbEkran = null!;
    private Button btnEkranAc = null!;
    private Button btnSifirla = null!;
    private Button btnNormalAc = null!;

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
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblSenaryo = new Label();
        cmbSenaryo = new ComboBox();
        lblMusteri = new Label();
        cmbMusteri = new ComboBox();
        lblDenemeDurumu = new Label();
        btnOdeme = new Button();
        btnOtopark = new Button();
        btnYikama = new Button();
        btnKullanicilar = new Button();
        lblEkran = new Label();
        cmbEkran = new ComboBox();
        btnEkranAc = new Button();
        btnSifirla = new Button();
        btnNormalAc = new Button();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Geliştirici test menüsü";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Bir senaryo seçin. Alt ekranları açmadan önce müşteri hesabını seçebilirsiniz.";
        lblAciklama.TabIndex = 1;

        // lblSenaryo
        lblSenaryo.Location = new Point(48, 152);
        lblSenaryo.Name = "lblSenaryo";
        lblSenaryo.Size = new Size(480, 32);
        lblSenaryo.Text = "Test senaryosu";
        lblSenaryo.TabIndex = 2;

        // cmbSenaryo
        cmbSenaryo.Location = new Point(48, 191);
        cmbSenaryo.Name = "cmbSenaryo";
        cmbSenaryo.Size = new Size(330, 38);
        cmbSenaryo.TabIndex = 4;
        cmbSenaryo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSenaryo.Items.AddRange(new object[] { "İbrahim · Ödeme", "Emre · Otopark", "Devrim · Oto yıkama", "Ömer · Kullanıcılar" });
        cmbSenaryo.SelectedIndexChanged += Senaryo_Degisti;

        // lblMusteri
        lblMusteri.Location = new Point(407, 152);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Size = new Size(480, 32);
        lblMusteri.Text = "Örnek müşteri";
        lblMusteri.TabIndex = 3;

        // cmbMusteri
        cmbMusteri.Location = new Point(407, 191);
        cmbMusteri.Name = "cmbMusteri";
        cmbMusteri.Size = new Size(310, 38);
        cmbMusteri.TabIndex = 5;
        cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;

        // lblDenemeDurumu
        lblDenemeDurumu.Location = new Point(48, 241);
        lblDenemeDurumu.Name = "lblDenemeDurumu";
        lblDenemeDurumu.Size = new Size(1060, 32);
        lblDenemeDurumu.TabIndex = 6;

        // btnOdeme
        btnOdeme.Location = new Point(48, 306);
        btnOdeme.Name = "btnOdeme";
        btnOdeme.Size = new Size(350, 48);
        btnOdeme.Text = "İbrahim · Ödeme modülünü aç";
        btnOdeme.TabIndex = 7;
        btnOdeme.Click += Odeme_Click;

        // btnOtopark
        btnOtopark.Location = new Point(418, 306);
        btnOtopark.Name = "btnOtopark";
        btnOtopark.Size = new Size(350, 48);
        btnOtopark.Text = "Emre · Otopark modülünü aç";
        btnOtopark.TabIndex = 8;
        btnOtopark.Click += Otopark_Click;

        // btnYikama
        btnYikama.Location = new Point(48, 368);
        btnYikama.Name = "btnYikama";
        btnYikama.Size = new Size(350, 48);
        btnYikama.Text = "Devrim · Yıkama modülünü aç";
        btnYikama.TabIndex = 9;
        btnYikama.Click += Yikama_Click;

        // btnKullanicilar
        btnKullanicilar.Location = new Point(418, 368);
        btnKullanicilar.Name = "btnKullanicilar";
        btnKullanicilar.Size = new Size(350, 48);
        btnKullanicilar.Text = "Ömer · Kullanıcı modülünü aç";
        btnKullanicilar.TabIndex = 10;
        btnKullanicilar.Click += Kullanicilar_Click;

        // lblEkran
        lblEkran.Location = new Point(48, 450);
        lblEkran.Name = "lblEkran";
        lblEkran.Size = new Size(700, 32);
        lblEkran.Text = "Seçili modülde doğrudan ekran aç";
        lblEkran.TabIndex = 11;

        // cmbEkran
        cmbEkran.Location = new Point(48, 491);
        cmbEkran.Name = "cmbEkran";
        cmbEkran.Size = new Size(330, 38);
        cmbEkran.TabIndex = 13;
        cmbEkran.DropDownStyle = ComboBoxStyle.DropDownList;

        // btnEkranAc
        btnEkranAc.Location = new Point(397, 484);
        btnEkranAc.Name = "btnEkranAc";
        btnEkranAc.Size = new Size(245, 48);
        btnEkranAc.Text = "Seçili ekranı aç";
        btnEkranAc.TabIndex = 12;
        btnEkranAc.Click += EkranAc_Click;

        // btnSifirla
        btnSifirla.Location = new Point(48, 579);
        btnSifirla.Name = "btnSifirla";
        btnSifirla.Size = new Size(275, 48);
        btnSifirla.Text = "Test verilerini sıfırla";
        btnSifirla.TabIndex = 14;
        btnSifirla.Click += Sifirla_Click;

        // btnNormalAc
        btnNormalAc.Location = new Point(343, 579);
        btnNormalAc.Name = "btnNormalAc";
        btnNormalAc.Size = new Size(278, 48);
        btnNormalAc.Text = "Normal uygulamayı aç";
        btnNormalAc.TabIndex = 15;
        btnNormalAc.Click += NormalAc_Click;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "DenemeMenusu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Geliştirici test menüsü | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblSenaryo);
        Controls.Add(cmbSenaryo);
        Controls.Add(lblMusteri);
        Controls.Add(cmbMusteri);
        Controls.Add(lblDenemeDurumu);
        Controls.Add(btnOdeme);
        Controls.Add(btnOtopark);
        Controls.Add(btnYikama);
        Controls.Add(btnKullanicilar);
        Controls.Add(lblEkran);
        Controls.Add(cmbEkran);
        Controls.Add(btnEkranAc);
        Controls.Add(btnSifirla);
        Controls.Add(btnNormalAc);
        Load += DenemeMenusu_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
