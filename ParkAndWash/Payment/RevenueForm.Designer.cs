#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Payment;

partial class RevenueForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblDate = null!;
    private DateTimePicker dtpDay = null!;
    private Label lblParkingRevenue = null!;
    private Label lblWashRevenue = null!;
    private Label lblTotalRevenue = null!;
    private Label lblVehicleCount = null!;
    private Label lblOccupancy = null!;
    private DataGridView dgvTransactions = null!;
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
        lblDate = new Label();
        dtpDay = new DateTimePicker();
        lblParkingRevenue = new Label();
        lblWashRevenue = new Label();
        lblTotalRevenue = new Label();
        lblVehicleCount = new Label();
        lblOccupancy = new Label();
        dgvTransactions = new DataGridView();
        btnRefresh = new Button();
        btnClose = new Button();
        ((ISupportInitialize)dgvTransactions).BeginInit();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Günlük kazanç";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Çalışan ekranı. Ödenmiş işlemler, araç sayısı ve otopark doluluğu.";
        lblSubtitle.TabIndex = 1;

        // lblDate
        lblDate.Location = new Point(48, 151);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(480, 32);
        lblDate.Text = "Rapor günü";
        lblDate.TabIndex = 2;

        // dtpDay
        dtpDay.Location = new Point(48, 185);
        dtpDay.Name = "dtpDay";
        dtpDay.Size = new Size(260, 34);
        dtpDay.TabIndex = 3;
        dtpDay.Format = DateTimePickerFormat.Short;
        dtpDay.ValueChanged += RefreshButtonClick;

        // lblParkingRevenue
        lblParkingRevenue.Location = new Point(48, 242);
        lblParkingRevenue.Name = "lblParkingRevenue";
        lblParkingRevenue.Size = new Size(470, 32);
        lblParkingRevenue.Text = "Otopark geliri";
        lblParkingRevenue.TabIndex = 4;

        // lblWashRevenue
        lblWashRevenue.Location = new Point(48, 280);
        lblWashRevenue.Name = "lblWashRevenue";
        lblWashRevenue.Size = new Size(470, 32);
        lblWashRevenue.Text = "Yıkama geliri";
        lblWashRevenue.TabIndex = 5;

        // lblTotalRevenue
        lblTotalRevenue.Location = new Point(580, 242);
        lblTotalRevenue.Name = "lblTotalRevenue";
        lblTotalRevenue.Size = new Size(500, 32);
        lblTotalRevenue.Text = "Toplam kazanç";
        lblTotalRevenue.TabIndex = 6;

        // lblVehicleCount
        lblVehicleCount.Location = new Point(580, 280);
        lblVehicleCount.Name = "lblVehicleCount";
        lblVehicleCount.Size = new Size(500, 32);
        lblVehicleCount.Text = "Hizmet verilen araç";
        lblVehicleCount.TabIndex = 7;

        // lblOccupancy
        lblOccupancy.Location = new Point(580, 185);
        lblOccupancy.Name = "lblOccupancy";
        lblOccupancy.Size = new Size(500, 32);
        lblOccupancy.Text = "Otopark doluluğu";
        lblOccupancy.TabIndex = 8;

        // dgvTransactions
        dgvTransactions.Location = new Point(48, 330);
        dgvTransactions.Name = "dgvTransactions";
        dgvTransactions.Size = new Size(1096, 294);
        dgvTransactions.TabIndex = 9;
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AllowUserToDeleteRows = false;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.BackgroundColor = Theme.White;
        dgvTransactions.ReadOnly = true;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.MultiSelect = false;

        // btnRefresh
        btnRefresh.Location = new Point(48, 647);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(245, 48);
        btnRefresh.Text = "Yenile";
        btnRefresh.TabIndex = 10;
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
        btnClose.TabIndex = 11;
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
        Name = "RevenueForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Günlük kazanç | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblDate);
        Controls.Add(dtpDay);
        Controls.Add(lblParkingRevenue);
        Controls.Add(lblWashRevenue);
        Controls.Add(lblTotalRevenue);
        Controls.Add(lblVehicleCount);
        Controls.Add(lblOccupancy);
        Controls.Add(dgvTransactions);
        Controls.Add(btnRefresh);
        Controls.Add(btnClose);
        Load += RefreshButtonClick;
        ((ISupportInitialize)dgvTransactions).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
