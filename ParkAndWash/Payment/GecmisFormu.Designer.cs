#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Payment;

partial class GecmisFormu
{
    private IContainer? components = null;
    private Label lblBaslik = null!;
    private Label lblAciklama = null!;
    private DataGridView dgvGecmis = null!;
    private Label lblDurum = null!;
    private Button btnYenile = null!;
    private Button btnKapat = null!;

    private DataGridViewTextBoxColumn clmTarih = null!;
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
        clmTarih = new DataGridViewTextBoxColumn();
        clmPark = new DataGridViewTextBoxColumn();
        clmYikama = new DataGridViewTextBoxColumn();
        clmIndirim = new DataGridViewTextBoxColumn();
        clmToplam = new DataGridViewTextBoxColumn();
        lblBaslik = new Label();
        lblAciklama = new Label();
        dgvGecmis = new DataGridView();
        lblDurum = new Label();
        btnYenile = new Button();
        btnKapat = new Button();
        ((ISupportInitialize)dgvGecmis).BeginInit();
        SuspendLayout();

        // lblBaslik
        lblBaslik.ForeColor = Gorunum.BaslikRengi;
        lblBaslik.Location = new Point(48, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1104, 50);
        lblBaslik.Text = "İşlem geçmişi";
        lblBaslik.TabIndex = 0;
        lblBaslik.Font = new Font(Gorunum.YaziTipi, Gorunum.BaslikBoyutu, FontStyle.Bold);

        // lblAciklama
        lblAciklama.Location = new Point(48, 91);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1104, 29);
        lblAciklama.Text = "Tamamlanan ödemeleriniz.";
        lblAciklama.TabIndex = 1;

        // dgvGecmis
        dgvGecmis.Location = new Point(48, 154);
        dgvGecmis.Name = "dgvGecmis";
        dgvGecmis.Size = new Size(1096, 410);
        dgvGecmis.TabIndex = 2;
        dgvGecmis.AllowUserToAddRows = false;
        dgvGecmis.AllowUserToDeleteRows = false;
        dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGecmis.BackgroundColor = Color.White;
        dgvGecmis.ReadOnly = true;
        dgvGecmis.RowHeadersVisible = false;
        dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGecmis.MultiSelect = false;

        // lblDurum
        lblDurum.Location = new Point(48, 587);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(1096, 32);
        lblDurum.Text = "İşlem sayısı";
        lblDurum.TabIndex = 3;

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

        clmTarih.HeaderText = "Tarih";
        clmTarih.Name = "clmTarih";
        clmTarih.ReadOnly = true;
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
        dgvGecmis.Columns.AddRange(new DataGridViewColumn[] { clmTarih, clmPark, clmYikama, clmIndirim, clmToplam });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Gorunum.ArkaPlan;
        ClientSize = new Size(Gorunum.PencereGenisligi, Gorunum.PencereYuksekligi);
        Font = new Font(Gorunum.YaziTipi, Gorunum.YaziBoyutu);
        Name = "GecmisFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "İşlem geçmişi | Park & Wash";
        Controls.Add(lblBaslik);
        Controls.Add(lblAciklama);
        Controls.Add(dgvGecmis);
        Controls.Add(lblDurum);
        Controls.Add(btnYenile);
        Controls.Add(btnKapat);
        Load += Yenile_Click;
        ((ISupportInitialize)dgvGecmis).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
