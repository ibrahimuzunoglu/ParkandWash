#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Parking;

partial class OtoparkFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblBosYer = null!;
    private Label lblDoluYer = null!;
    private Label lblSaatlikUcret = null!;
    private Label lblParkBilgisi = null!;
    private Label lblParkSuresi = null!;
    private Label lblGuncelUcret = null!;
    private Label lblDurum = null!;
    private Button btnKapat = null!;
    private Button btnPark01 = null!;
    private Button btnPark02 = null!;
    private Button btnPark03 = null!;
    private Button btnPark04 = null!;
    private Button btnPark05 = null!;
    private Button btnPark06 = null!;
    private Button btnPark07 = null!;
    private Button btnPark08 = null!;
    private Button btnPark09 = null!;
    private Button btnPark10 = null!;
    private Button btnPark11 = null!;
    private Button btnPark12 = null!;

    private System.Windows.Forms.Timer tmrParkSuresi = null!;
    private GroupBox grpParkYerleri = null!;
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
        components = new Container();
        tmrParkSuresi = new System.Windows.Forms.Timer(components);
        grpParkYerleri = new GroupBox();
        grpArac = new GroupBox();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblBosYer = new Label();
        lblDoluYer = new Label();
        lblSaatlikUcret = new Label();
        lblParkBilgisi = new Label();
        lblParkSuresi = new Label();
        lblGuncelUcret = new Label();
        lblDurum = new Label();
        btnKapat = new Button();
        btnPark01 = new Button();
        btnPark02 = new Button();
        btnPark03 = new Button();
        btnPark04 = new Button();
        btnPark05 = new Button();
        btnPark06 = new Button();
        btnPark07 = new Button();
        btnPark08 = new Button();
        btnPark09 = new Button();
        btnPark10 = new Button();
        btnPark11 = new Button();
        btnPark12 = new Button();
        grpParkYerleri.SuspendLayout();
        grpArac.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Otopark";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Yeşil = Boş, kırmızı = Dolu. Park etmek için boş bir yere tıklayın.";
        lblAciklama.TabIndex = 1;

        // lblBosYer
        lblBosYer.Location = new Point(16, 25);
        lblBosYer.Name = "lblBosYer";
        lblBosYer.Size = new Size(240, 34);
        lblBosYer.Text = "Boş park yeri";
        lblBosYer.TabIndex = 0;

        // lblDoluYer
        lblDoluYer.Location = new Point(298, 25);
        lblDoluYer.Name = "lblDoluYer";
        lblDoluYer.Size = new Size(260, 32);
        lblDoluYer.Text = "Dolu park yeri";
        lblDoluYer.TabIndex = 1;

        // lblSaatlikUcret
        lblSaatlikUcret.Location = new Point(588, 25);
        lblSaatlikUcret.Name = "lblSaatlikUcret";
        lblSaatlikUcret.Size = new Size(480, 32);
        lblSaatlikUcret.Text = "Saatlik ücret";
        lblSaatlikUcret.TabIndex = 2;

        // lblParkBilgisi
        lblParkBilgisi.Location = new Point(16, 28);
        lblParkBilgisi.Name = "lblParkBilgisi";
        lblParkBilgisi.Size = new Size(540, 34);
        lblParkBilgisi.Text = "Aracınızın park yeri ve giriş saati";
        lblParkBilgisi.TabIndex = 0;

        // lblParkSuresi
        lblParkSuresi.Location = new Point(16, 67);
        lblParkSuresi.Name = "lblParkSuresi";
        lblParkSuresi.Size = new Size(540, 34);
        lblParkSuresi.Text = "Otopark süresi";
        lblParkSuresi.TabIndex = 1;

        // lblGuncelUcret
        lblGuncelUcret.Location = new Point(16, 106);
        lblGuncelUcret.Name = "lblGuncelUcret";
        lblGuncelUcret.Size = new Size(540, 34);
        lblGuncelUcret.Text = "Güncel otopark ücreti";
        lblGuncelUcret.TabIndex = 2;

        // lblDurum
        lblDurum.Location = new Point(48, 594);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(1096, 32);
        lblDurum.Text = "Park etmek için boş bir yer seçin.";
        lblDurum.TabIndex = 4;

        // btnKapat
        btnKapat.Location = new Point(48, 647);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 5;
        btnKapat.Click += Kapat_Click;

        // btnPark01
        btnPark01.Location = new Point(16, 80);
        btnPark01.Name = "btnPark01";
        btnPark01.Size = new Size(246, 48);
        btnPark01.Text = "P01";
        btnPark01.TabIndex = 3;
        btnPark01.BackColor = Gorunum.BosRengi;
        btnPark01.UseVisualStyleBackColor = false;
        btnPark01.Tag = "1";
        btnPark01.Click += ParkYeri_Click;

        // btnPark02
        btnPark02.Location = new Point(290, 80);
        btnPark02.Name = "btnPark02";
        btnPark02.Size = new Size(246, 48);
        btnPark02.Text = "P02";
        btnPark02.TabIndex = 4;
        btnPark02.BackColor = Gorunum.BosRengi;
        btnPark02.UseVisualStyleBackColor = false;
        btnPark02.Tag = "2";
        btnPark02.Click += ParkYeri_Click;

        // btnPark03
        btnPark03.Location = new Point(564, 80);
        btnPark03.Name = "btnPark03";
        btnPark03.Size = new Size(246, 48);
        btnPark03.Text = "P03";
        btnPark03.TabIndex = 5;
        btnPark03.BackColor = Gorunum.BosRengi;
        btnPark03.UseVisualStyleBackColor = false;
        btnPark03.Tag = "3";
        btnPark03.Click += ParkYeri_Click;

        // btnPark04
        btnPark04.Location = new Point(838, 80);
        btnPark04.Name = "btnPark04";
        btnPark04.Size = new Size(246, 48);
        btnPark04.Text = "P04";
        btnPark04.TabIndex = 6;
        btnPark04.BackColor = Gorunum.BosRengi;
        btnPark04.UseVisualStyleBackColor = false;
        btnPark04.Tag = "4";
        btnPark04.Click += ParkYeri_Click;

        // btnPark05
        btnPark05.Location = new Point(16, 152);
        btnPark05.Name = "btnPark05";
        btnPark05.Size = new Size(246, 48);
        btnPark05.Text = "P05";
        btnPark05.TabIndex = 7;
        btnPark05.BackColor = Gorunum.BosRengi;
        btnPark05.UseVisualStyleBackColor = false;
        btnPark05.Tag = "5";
        btnPark05.Click += ParkYeri_Click;

        // btnPark06
        btnPark06.Location = new Point(290, 152);
        btnPark06.Name = "btnPark06";
        btnPark06.Size = new Size(246, 48);
        btnPark06.Text = "P06";
        btnPark06.TabIndex = 8;
        btnPark06.BackColor = Gorunum.BosRengi;
        btnPark06.UseVisualStyleBackColor = false;
        btnPark06.Tag = "6";
        btnPark06.Click += ParkYeri_Click;

        // btnPark07
        btnPark07.Location = new Point(564, 152);
        btnPark07.Name = "btnPark07";
        btnPark07.Size = new Size(246, 48);
        btnPark07.Text = "P07";
        btnPark07.TabIndex = 9;
        btnPark07.BackColor = Gorunum.BosRengi;
        btnPark07.UseVisualStyleBackColor = false;
        btnPark07.Tag = "7";
        btnPark07.Click += ParkYeri_Click;

        // btnPark08
        btnPark08.Location = new Point(838, 152);
        btnPark08.Name = "btnPark08";
        btnPark08.Size = new Size(246, 48);
        btnPark08.Text = "P08";
        btnPark08.TabIndex = 10;
        btnPark08.BackColor = Gorunum.BosRengi;
        btnPark08.UseVisualStyleBackColor = false;
        btnPark08.Tag = "8";
        btnPark08.Click += ParkYeri_Click;

        // btnPark09
        btnPark09.Location = new Point(16, 224);
        btnPark09.Name = "btnPark09";
        btnPark09.Size = new Size(246, 48);
        btnPark09.Text = "P09";
        btnPark09.TabIndex = 11;
        btnPark09.BackColor = Gorunum.BosRengi;
        btnPark09.UseVisualStyleBackColor = false;
        btnPark09.Tag = "9";
        btnPark09.Click += ParkYeri_Click;

        // btnPark10
        btnPark10.Location = new Point(290, 224);
        btnPark10.Name = "btnPark10";
        btnPark10.Size = new Size(246, 48);
        btnPark10.Text = "P10";
        btnPark10.TabIndex = 12;
        btnPark10.BackColor = Gorunum.BosRengi;
        btnPark10.UseVisualStyleBackColor = false;
        btnPark10.Tag = "10";
        btnPark10.Click += ParkYeri_Click;

        // btnPark11
        btnPark11.Location = new Point(564, 224);
        btnPark11.Name = "btnPark11";
        btnPark11.Size = new Size(246, 48);
        btnPark11.Text = "P11";
        btnPark11.TabIndex = 13;
        btnPark11.BackColor = Gorunum.BosRengi;
        btnPark11.UseVisualStyleBackColor = false;
        btnPark11.Tag = "11";
        btnPark11.Click += ParkYeri_Click;

        // btnPark12
        btnPark12.Location = new Point(838, 224);
        btnPark12.Name = "btnPark12";
        btnPark12.Size = new Size(246, 48);
        btnPark12.Text = "P12";
        btnPark12.TabIndex = 14;
        btnPark12.BackColor = Gorunum.BosRengi;
        btnPark12.UseVisualStyleBackColor = false;
        btnPark12.Tag = "12";
        btnPark12.Click += ParkYeri_Click;

        tmrParkSuresi.Interval = 1000;
        tmrParkSuresi.Tick += ParkSuresi_Tick;

        grpParkYerleri.Location = new Point(32, 127);
        grpParkYerleri.Name = "grpParkYerleri";
        grpParkYerleri.Size = new Size(1110, 287);
        grpParkYerleri.Text = "Park Yerleri";
        grpParkYerleri.TabIndex = 2;
        grpParkYerleri.TabStop = false;
        grpParkYerleri.Controls.Add(lblBosYer);
        grpParkYerleri.Controls.Add(lblDoluYer);
        grpParkYerleri.Controls.Add(lblSaatlikUcret);
        grpParkYerleri.Controls.Add(btnPark01);
        grpParkYerleri.Controls.Add(btnPark02);
        grpParkYerleri.Controls.Add(btnPark03);
        grpParkYerleri.Controls.Add(btnPark04);
        grpParkYerleri.Controls.Add(btnPark05);
        grpParkYerleri.Controls.Add(btnPark06);
        grpParkYerleri.Controls.Add(btnPark07);
        grpParkYerleri.Controls.Add(btnPark08);
        grpParkYerleri.Controls.Add(btnPark09);
        grpParkYerleri.Controls.Add(btnPark10);
        grpParkYerleri.Controls.Add(btnPark11);
        grpParkYerleri.Controls.Add(btnPark12);
        Controls.Add(grpParkYerleri);

        grpArac.Location = new Point(32, 427);
        grpArac.Name = "grpArac";
        grpArac.Size = new Size(570, 151);
        grpArac.Text = "Aracınız";
        grpArac.TabIndex = 3;
        grpArac.TabStop = false;
        grpArac.Controls.Add(lblParkBilgisi);
        grpArac.Controls.Add(lblParkSuresi);
        grpArac.Controls.Add(lblGuncelUcret);
        Controls.Add(grpArac);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "OtoparkFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Otopark | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDurum);
        Controls.Add(btnKapat);
        Load += OtoparkFormu_Load;
        grpParkYerleri.ResumeLayout(false);
        grpParkYerleri.PerformLayout();
        grpArac.ResumeLayout(false);
        grpArac.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
