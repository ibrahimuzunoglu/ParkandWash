#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Parking;

partial class OtoparkDurumFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private Label lblDoluluk = null!;
    private DataGridView dgvParkYerleri = null!;
    private Label lblDurum = null!;
    private Button btnYenile = null!;
    private Button btnKapat = null!;

    private DataGridViewTextBoxColumn clmPark = null!;
    private DataGridViewTextBoxColumn clmDurum = null!;
    private DataGridViewTextBoxColumn clmPlaka = null!;
    private DataGridViewTextBoxColumn clmGiris = null!;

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
        clmPark = new DataGridViewTextBoxColumn();
        clmDurum = new DataGridViewTextBoxColumn();
        clmPlaka = new DataGridViewTextBoxColumn();
        clmGiris = new DataGridViewTextBoxColumn();
        lblBaslik = new Label();
        lblAciklama = new Label();
        lblDoluluk = new Label();
        dgvParkYerleri = new DataGridView();
        lblDurum = new Label();
        btnYenile = new Button();
        btnKapat = new Button();
        ((ISupportInitialize)dgvParkYerleri).BeginInit();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "Otopark yönetimi";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Çalışan ekranı. Park yerleri ve doluluk bilgisi.";
        lblAciklama.TabIndex = 1;

        // lblDoluluk
        lblDoluluk.Location = new Point(48, 150);
        lblDoluluk.Name = "lblDoluluk";
        lblDoluluk.Size = new Size(540, 34);
        lblDoluluk.Text = "Doluluk";
        lblDoluluk.TabIndex = 2;

        // dgvParkYerleri
        dgvParkYerleri.Location = new Point(48, 199);
        dgvParkYerleri.Name = "dgvParkYerleri";
        dgvParkYerleri.Size = new Size(1096, 370);
        dgvParkYerleri.TabIndex = 3;
        dgvParkYerleri.AllowUserToAddRows = false;
        dgvParkYerleri.AllowUserToDeleteRows = false;
        dgvParkYerleri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvParkYerleri.BackgroundColor = Color.White;
        dgvParkYerleri.ReadOnly = true;
        dgvParkYerleri.RowHeadersVisible = false;
        dgvParkYerleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvParkYerleri.MultiSelect = false;

        // lblDurum
        lblDurum.Location = new Point(48, 592);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(1096, 32);
        lblDurum.Text = "Park kayıtlarını inceleyin.";
        lblDurum.TabIndex = 4;

        // btnYenile
        btnYenile.Location = new Point(48, 647);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(245, 48);
        btnYenile.Text = "Yenile";
        btnYenile.TabIndex = 5;
        btnYenile.Click += Yenile_Click;

        // btnKapat
        btnKapat.Location = new Point(309, 647);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(245, 48);
        btnKapat.Text = "Kapat";
        btnKapat.TabIndex = 6;
        btnKapat.Click += Kapat_Click;

        clmPark.HeaderText = "Park Yeri";
        clmPark.Name = "clmPark";
        clmPark.ReadOnly = true;
        clmDurum.HeaderText = "Durum";
        clmDurum.Name = "clmDurum";
        clmDurum.ReadOnly = true;
        clmPlaka.HeaderText = "Plaka";
        clmPlaka.Name = "clmPlaka";
        clmPlaka.ReadOnly = true;
        clmGiris.HeaderText = "Giriş Saati";
        clmGiris.Name = "clmGiris";
        clmGiris.ReadOnly = true;
        dgvParkYerleri.Columns.AddRange(new DataGridViewColumn[] { clmPark, clmDurum, clmPlaka, clmGiris });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "OtoparkDurumFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Otopark yönetimi | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(lblDoluluk);
        Controls.Add(dgvParkYerleri);
        Controls.Add(lblDurum);
        Controls.Add(btnYenile);
        Controls.Add(btnKapat);
        Load += Yenile_Click;
        ((ISupportInitialize)dgvParkYerleri).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
