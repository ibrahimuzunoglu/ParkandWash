#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Payment;

partial class OdemeFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblOtoparkUcreti = null!;
    private Label lblYikamaUcreti = null!;
    private Label lblIndirim = null!;
    private Label lblToplamUcret = null!;
    private Label lblDurum = null!;
    private Button btnOdemeYap = null!;
    private Button btnYenile = null!;
    private Button btnKapat = null!;

    private GroupBox grpUcretler = null!;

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
        grpUcretler = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblOtoparkUcreti = new Label();
        lblYikamaUcreti = new Label();
        lblIndirim = new Label();
        lblToplamUcret = new Label();
        lblDurum = new Label();
        btnOdemeYap = new Button();
        btnYenile = new Button();
        btnKapat = new Button();
        grpUcretler.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Ödeme ve çıkış";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Aktif hizmetlerinizin ücretleri ve ödeme simülasyonu.";
        lblAciklama.TabIndex = 1;

        // lblOtoparkUcreti
        lblOtoparkUcreti.Location = new Point(16, 25);
        lblOtoparkUcreti.Name = "lblOtoparkUcreti";
        lblOtoparkUcreti.Size = new Size(540, 34);
        lblOtoparkUcreti.Text = "Otopark ücreti";
        lblOtoparkUcreti.TabIndex = 0;

        // lblYikamaUcreti
        lblYikamaUcreti.Location = new Point(16, 76);
        lblYikamaUcreti.Name = "lblYikamaUcreti";
        lblYikamaUcreti.Size = new Size(540, 34);
        lblYikamaUcreti.Text = "Yıkama ücreti";
        lblYikamaUcreti.TabIndex = 1;

        // lblIndirim
        lblIndirim.Location = new Point(16, 127);
        lblIndirim.Name = "lblIndirim";
        lblIndirim.Size = new Size(540, 34);
        lblIndirim.Text = "Kampanya indirimi";
        lblIndirim.TabIndex = 2;

        // lblToplamUcret
        lblToplamUcret.Location = new Point(16, 178);
        lblToplamUcret.Name = "lblToplamUcret";
        lblToplamUcret.Size = new Size(540, 34);
        lblToplamUcret.Text = "Toplam ödenecek tutar";
        lblToplamUcret.TabIndex = 3;

        // lblDurum
        lblDurum.Location = new Point(48, 396);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(1096, 32);
        lblDurum.Text = "Hesaplanan tutarı kontrol edin.";
        lblDurum.TabIndex = 3;

        // btnOdemeYap
        btnOdemeYap.Location = new Point(48, 468);
        btnOdemeYap.Name = "btnOdemeYap";
        btnOdemeYap.Size = new Size(245, 48);
        btnOdemeYap.Text = "Ödeme yap";
        btnOdemeYap.TabIndex = 4;
        btnOdemeYap.Click += OdemeYap_Click;

        // btnYenile
        btnYenile.Location = new Point(309, 468);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(245, 48);
        btnYenile.Text = "Tutarı yenile";
        btnYenile.TabIndex = 5;
        btnYenile.Click += Yenile_Click;

        // btnKapat
        btnKapat.Location = new Point(570, 468);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 6;
        btnKapat.Click += Kapat_Click;

        grpUcretler.Location = new Point(32, 128);
        grpUcretler.Name = "grpUcretler";
        grpUcretler.Size = new Size(574, 236);
        grpUcretler.Text = "Ücretler";
        grpUcretler.TabIndex = 2;
        grpUcretler.TabStop = false;
        grpUcretler.Controls.Add(lblOtoparkUcreti);
        grpUcretler.Controls.Add(lblYikamaUcreti);
        grpUcretler.Controls.Add(lblIndirim);
        grpUcretler.Controls.Add(lblToplamUcret);
        Controls.Add(grpUcretler);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "OdemeFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ödeme ve çıkış | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDurum);
        Controls.Add(btnOdemeYap);
        Controls.Add(btnYenile);
        Controls.Add(btnKapat);
        Load += Yenile_Click;
        grpUcretler.ResumeLayout(false);
        grpUcretler.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
