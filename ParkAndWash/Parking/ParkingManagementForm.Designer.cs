#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Parking;

partial class ParkingManagementForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblOccupancy = null!;
    private DataGridView dgvParking = null!;
    private Label lblStatus = null!;
    private Button btnRefresh = null!;
    private Button btnClose = null!;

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
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblOccupancy = new Label();
        dgvParking = new DataGridView();
        lblStatus = new Label();
        btnRefresh = new Button();
        btnClose = new Button();
        ((ISupportInitialize)dgvParking).BeginInit();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Otopark yönetimi";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Çalışan ekranı. Park yerleri ve doluluk bilgisi.";
        lblSubtitle.TabIndex = 1;

        // lblOccupancy
        lblOccupancy.Location = new Point(48, 150);
        lblOccupancy.Name = "lblOccupancy";
        lblOccupancy.Size = new Size(540, 34);
        lblOccupancy.Text = "Doluluk";
        lblOccupancy.TabIndex = 2;

        // dgvParking
        dgvParking.Location = new Point(48, 199);
        dgvParking.Name = "dgvParking";
        dgvParking.Size = new Size(1096, 370);
        dgvParking.TabIndex = 3;
        dgvParking.AllowUserToAddRows = false;
        dgvParking.AllowUserToDeleteRows = false;
        dgvParking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvParking.BackgroundColor = Theme.White;
        dgvParking.ReadOnly = true;
        dgvParking.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvParking.MultiSelect = false;

        // lblStatus
        lblStatus.Location = new Point(48, 592);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1096, 32);
        lblStatus.Text = "Park kayıtlarını inceleyin.";
        lblStatus.TabIndex = 4;

        // btnRefresh
        btnRefresh.Location = new Point(48, 647);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(245, 48);
        btnRefresh.Text = "Yenile";
        btnRefresh.TabIndex = 5;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.BackColor = Theme.Button;
        btnRefresh.ForeColor = Theme.White;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += RefreshButtonClick;

        // btnClose
        btnClose.Location = new Point(309, 647);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(245, 48);
        btnClose.Text = "Kapat";
        btnClose.TabIndex = 6;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.BackColor = Theme.Button;
        btnClose.ForeColor = Theme.White;
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += CloseButtonClick;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Theme.Background;
        ClientSize = new Size(Theme.MainWidth, Theme.MainHeight);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "ParkingManagementForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Otopark yönetimi | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblOccupancy);
        Controls.Add(dgvParking);
        Controls.Add(lblStatus);
        Controls.Add(btnRefresh);
        Controls.Add(btnClose);
        Load += RefreshButtonClick;
        ((ISupportInitialize)dgvParking).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
