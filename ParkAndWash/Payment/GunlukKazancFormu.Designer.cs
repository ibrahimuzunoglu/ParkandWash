#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Payment;

partial class GunlukKazancFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblTarih = null!;
    private DateTimePicker dtpGun = null!;
    private Label lblOtoparkGeliri = null!;
    private Label lblYikamaGeliri = null!;
    private Label lblToplamKazanc = null!;
    private Label lblAracSayisi = null!;
    private Label lblDoluluk = null!;
    private DataGridView dgvOdemeler = null!;
    private Button btnYenile = null!;
    private Button btnKapat = null!;

    private GroupBox grpGunlukOzet = null!;
    private DataGridViewTextBoxColumn clmSaat = null!;
    private DataGridViewTextBoxColumn clmPlaka = null!;
    private DataGridViewTextBoxColumn clmPark = null!;
    private DataGridViewTextBoxColumn clmYikama = null!;
    private DataGridViewTextBoxColumn clmIndirim = null!;
    private DataGridViewTextBoxColumn clmToplam = null!;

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
        grpGunlukOzet = new GroupBox();
        clmSaat = new DataGridViewTextBoxColumn();
        clmPlaka = new DataGridViewTextBoxColumn();
        clmPark = new DataGridViewTextBoxColumn();
        clmYikama = new DataGridViewTextBoxColumn();
        clmIndirim = new DataGridViewTextBoxColumn();
        clmToplam = new DataGridViewTextBoxColumn();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblTarih = new Label();
        dtpGun = new DateTimePicker();
        lblOtoparkGeliri = new Label();
        lblYikamaGeliri = new Label();
        lblToplamKazanc = new Label();
        lblAracSayisi = new Label();
        lblDoluluk = new Label();
        dgvOdemeler = new DataGridView();
        btnYenile = new Button();
        btnKapat = new Button();
        ((ISupportInitialize)dgvOdemeler).BeginInit();
        grpGunlukOzet.SuspendLayout();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Günlük kazanç";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Çalışan ekranı. Ödenmiş işlemler, araç sayısı ve otopark doluluğu.";
        lblAciklama.TabIndex = 1;

        // lblTarih
        lblTarih.Location = new Point(16, 25);
        lblTarih.Name = "lblTarih";
        lblTarih.Size = new Size(480, 32);
        lblTarih.Text = "Rapor günü";
        lblTarih.TabIndex = 0;

        // dtpGun
        dtpGun.Location = new Point(16, 59);
        dtpGun.Name = "dtpGun";
        dtpGun.Size = new Size(260, 34);
        dtpGun.TabIndex = 1;
        dtpGun.Format = DateTimePickerFormat.Short;
        dtpGun.ValueChanged += Yenile_Click;

        // lblOtoparkGeliri
        lblOtoparkGeliri.Location = new Point(16, 116);
        lblOtoparkGeliri.Name = "lblOtoparkGeliri";
        lblOtoparkGeliri.Size = new Size(470, 32);
        lblOtoparkGeliri.Text = "Otopark geliri";
        lblOtoparkGeliri.TabIndex = 3;

        // lblYikamaGeliri
        lblYikamaGeliri.Location = new Point(16, 154);
        lblYikamaGeliri.Name = "lblYikamaGeliri";
        lblYikamaGeliri.Size = new Size(470, 32);
        lblYikamaGeliri.Text = "Yıkama geliri";
        lblYikamaGeliri.TabIndex = 5;

        // lblToplamKazanc
        lblToplamKazanc.Location = new Point(548, 116);
        lblToplamKazanc.Name = "lblToplamKazanc";
        lblToplamKazanc.Size = new Size(500, 32);
        lblToplamKazanc.Text = "Toplam kazanç";
        lblToplamKazanc.TabIndex = 4;

        // lblAracSayisi
        lblAracSayisi.Location = new Point(548, 154);
        lblAracSayisi.Name = "lblAracSayisi";
        lblAracSayisi.Size = new Size(500, 32);
        lblAracSayisi.Text = "Hizmet verilen araç";
        lblAracSayisi.TabIndex = 6;

        // lblDoluluk
        lblDoluluk.Location = new Point(548, 59);
        lblDoluluk.Name = "lblDoluluk";
        lblDoluluk.Size = new Size(500, 32);
        lblDoluluk.Text = "Otopark doluluğu";
        lblDoluluk.TabIndex = 2;

        // dgvOdemeler
        dgvOdemeler.Location = new Point(48, 330);
        dgvOdemeler.Name = "dgvOdemeler";
        dgvOdemeler.Size = new Size(1096, 294);
        dgvOdemeler.TabIndex = 3;
        dgvOdemeler.AllowUserToAddRows = false;
        dgvOdemeler.AllowUserToDeleteRows = false;
        dgvOdemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOdemeler.BackgroundColor = Color.White;
        dgvOdemeler.ReadOnly = true;
        dgvOdemeler.RowHeadersVisible = false;
        dgvOdemeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOdemeler.MultiSelect = false;

        // btnYenile
        btnYenile.Location = new Point(48, 647);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(245, 48);
        btnYenile.Text = "Yenile";
        btnYenile.TabIndex = 4;
        btnYenile.Click += Yenile_Click;

        // btnKapat
        btnKapat.Location = new Point(309, 647);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 5;
        btnKapat.Click += Kapat_Click;

        grpGunlukOzet.Location = new Point(32, 126);
        grpGunlukOzet.Name = "grpGunlukOzet";
        grpGunlukOzet.Size = new Size(1112, 195);
        grpGunlukOzet.Text = "Günlük Özet";
        grpGunlukOzet.TabIndex = 2;
        grpGunlukOzet.TabStop = false;
        grpGunlukOzet.Controls.Add(lblTarih);
        grpGunlukOzet.Controls.Add(dtpGun);
        grpGunlukOzet.Controls.Add(lblOtoparkGeliri);
        grpGunlukOzet.Controls.Add(lblYikamaGeliri);
        grpGunlukOzet.Controls.Add(lblToplamKazanc);
        grpGunlukOzet.Controls.Add(lblAracSayisi);
        grpGunlukOzet.Controls.Add(lblDoluluk);
        Controls.Add(grpGunlukOzet);

        clmSaat.HeaderText = "Saat";
        clmSaat.Name = "clmSaat";
        clmSaat.ReadOnly = true;
        clmPlaka.HeaderText = "Plaka";
        clmPlaka.Name = "clmPlaka";
        clmPlaka.ReadOnly = true;
        clmPark.HeaderText = "Otopark (TL)";
        clmPark.Name = "clmPark";
        clmPark.ReadOnly = true;
        clmYikama.HeaderText = "Yıkama (TL)";
        clmYikama.Name = "clmYikama";
        clmYikama.ReadOnly = true;
        clmIndirim.HeaderText = "İndirim (TL)";
        clmIndirim.Name = "clmIndirim";
        clmIndirim.ReadOnly = true;
        clmToplam.HeaderText = "Ödenen (TL)";
        clmToplam.Name = "clmToplam";
        clmToplam.ReadOnly = true;
        dgvOdemeler.Columns.AddRange(new DataGridViewColumn[] { clmSaat, clmPlaka, clmPark, clmYikama, clmIndirim, clmToplam });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "GunlukKazancFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Günlük kazanç | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(dgvOdemeler);
        Controls.Add(btnYenile);
        Controls.Add(btnKapat);
        Load += Yenile_Click;
        ((ISupportInitialize)dgvOdemeler).EndInit();
        grpGunlukOzet.ResumeLayout(false);
        grpGunlukOzet.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
