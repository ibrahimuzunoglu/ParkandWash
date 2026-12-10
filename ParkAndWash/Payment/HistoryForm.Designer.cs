#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Payment;

partial class HistoryForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private DataGridView dgvHistory = null!;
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
        dgvHistory = new DataGridView();
        lblStatus = new Label();
        btnRefresh = new Button();
        btnClose = new Button();
        ((ISupportInitialize)dgvHistory).BeginInit();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "İşlem geçmişi";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Tamamlanan ödemeleriniz.";
        lblSubtitle.TabIndex = 1;

        // dgvHistory
        dgvHistory.Location = new Point(48, 154);
        dgvHistory.Name = "dgvHistory";
        dgvHistory.Size = new Size(1096, 410);
        dgvHistory.TabIndex = 2;
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHistory.BackgroundColor = Theme.White;
        dgvHistory.ReadOnly = true;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.MultiSelect = false;

        // lblStatus
        lblStatus.Location = new Point(48, 587);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1096, 32);
        lblStatus.Text = "İşlem sayısı";
        lblStatus.TabIndex = 3;

        // btnRefresh
        btnRefresh.Location = new Point(48, 647);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(245, 48);
        btnRefresh.Text = "Yenile";
        btnRefresh.TabIndex = 4;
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
        btnClose.TabIndex = 5;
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
        Name = "HistoryForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "İşlem geçmişi | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(dgvHistory);
        Controls.Add(lblStatus);
        Controls.Add(btnRefresh);
        Controls.Add(btnClose);
        Load += RefreshButtonClick;
        ((ISupportInitialize)dgvHistory).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
