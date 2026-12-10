#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Payment;

partial class PaymentForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblParkingFee = null!;
    private Label lblWashFee = null!;
    private Label lblDiscount = null!;
    private Label lblTotal = null!;
    private Label lblStatus = null!;
    private Button btnPay = null!;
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
        lblParkingFee = new Label();
        lblWashFee = new Label();
        lblDiscount = new Label();
        lblTotal = new Label();
        lblStatus = new Label();
        btnPay = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Ödeme ve çıkış";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Aktif hizmetlerinizin ücretleri ve ödeme simülasyonu.";
        lblSubtitle.TabIndex = 1;

        // lblParkingFee
        lblParkingFee.Location = new Point(48, 153);
        lblParkingFee.Name = "lblParkingFee";
        lblParkingFee.Size = new Size(540, 34);
        lblParkingFee.Text = "Otopark ücreti";
        lblParkingFee.TabIndex = 2;

        // lblWashFee
        lblWashFee.Location = new Point(48, 204);
        lblWashFee.Name = "lblWashFee";
        lblWashFee.Size = new Size(540, 34);
        lblWashFee.Text = "Yıkama ücreti";
        lblWashFee.TabIndex = 3;

        // lblDiscount
        lblDiscount.Location = new Point(48, 255);
        lblDiscount.Name = "lblDiscount";
        lblDiscount.Size = new Size(540, 34);
        lblDiscount.Text = "Kampanya indirimi";
        lblDiscount.TabIndex = 4;

        // lblTotal
        lblTotal.Location = new Point(48, 306);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(540, 34);
        lblTotal.Text = "Toplam ödenecek tutar";
        lblTotal.TabIndex = 5;

        // lblStatus
        lblStatus.Location = new Point(48, 396);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1096, 32);
        lblStatus.Text = "Hesaplanan tutarı kontrol edin.";
        lblStatus.TabIndex = 6;

        // btnPay
        btnPay.Location = new Point(48, 468);
        btnPay.Name = "btnPay";
        btnPay.Size = new Size(245, 48);
        btnPay.Text = "Ödeme yap";
        btnPay.TabIndex = 7;
        btnPay.FlatStyle = FlatStyle.Flat;
        btnPay.FlatAppearance.BorderSize = 0;
        btnPay.BackColor = Theme.Button;
        btnPay.ForeColor = Theme.White;
        btnPay.UseVisualStyleBackColor = false;
        btnPay.Click += PayButtonClick;

        // btnRefresh
        btnRefresh.Location = new Point(309, 468);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(245, 48);
        btnRefresh.Text = "Tutarı yenile";
        btnRefresh.TabIndex = 8;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.BackColor = Theme.Button;
        btnRefresh.ForeColor = Theme.White;
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += RefreshButtonClick;

        // btnClose
        btnClose.Location = new Point(570, 468);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(245, 48);
        btnClose.Text = "Kapat";
        btnClose.TabIndex = 9;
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
        Name = "PaymentForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ödeme ve çıkış | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblParkingFee);
        Controls.Add(lblWashFee);
        Controls.Add(lblDiscount);
        Controls.Add(lblTotal);
        Controls.Add(lblStatus);
        Controls.Add(btnPay);
        Controls.Add(btnRefresh);
        Controls.Add(btnClose);
        Load += RefreshButtonClick;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
