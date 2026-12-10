#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class CustomerDashboard
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblWelcome = null!;
    private Button btnParking = null!;
    private Button btnWash = null!;
    private Button btnPayment = null!;
    private Button btnHistory = null!;
    private Button btnLogout = null!;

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
        lblWelcome = new Label();
        btnParking = new Button();
        btnWash = new Button();
        btnPayment = new Button();
        btnHistory = new Button();
        btnLogout = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Müşteri paneli";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Aracınız için bir hizmet seçin.";
        lblSubtitle.TabIndex = 1;

        // lblWelcome
        lblWelcome.Location = new Point(48, 165);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(620, 32);
        lblWelcome.Text = "Oturum bilgisi";
        lblWelcome.TabIndex = 2;

        // btnParking
        btnParking.Location = new Point(48, 230);
        btnParking.Name = "btnParking";
        btnParking.Size = new Size(260, 48);
        btnParking.Text = "Otopark";
        btnParking.TabIndex = 3;
        btnParking.FlatStyle = FlatStyle.Flat;
        btnParking.FlatAppearance.BorderSize = 0;
        btnParking.BackColor = Theme.Button;
        btnParking.ForeColor = Theme.White;
        btnParking.UseVisualStyleBackColor = false;
        btnParking.Click += ParkingButtonClick;

        // btnWash
        btnWash.Location = new Point(328, 230);
        btnWash.Name = "btnWash";
        btnWash.Size = new Size(260, 48);
        btnWash.Text = "Oto yıkama";
        btnWash.TabIndex = 4;
        btnWash.FlatStyle = FlatStyle.Flat;
        btnWash.FlatAppearance.BorderSize = 0;
        btnWash.BackColor = Theme.Button;
        btnWash.ForeColor = Theme.White;
        btnWash.UseVisualStyleBackColor = false;
        btnWash.Click += WashButtonClick;

        // btnPayment
        btnPayment.Location = new Point(608, 230);
        btnPayment.Name = "btnPayment";
        btnPayment.Size = new Size(260, 48);
        btnPayment.Text = "Ödeme ve çıkış";
        btnPayment.TabIndex = 5;
        btnPayment.FlatStyle = FlatStyle.Flat;
        btnPayment.FlatAppearance.BorderSize = 0;
        btnPayment.BackColor = Theme.Button;
        btnPayment.ForeColor = Theme.White;
        btnPayment.UseVisualStyleBackColor = false;
        btnPayment.Click += PaymentButtonClick;

        // btnHistory
        btnHistory.Location = new Point(48, 304);
        btnHistory.Name = "btnHistory";
        btnHistory.Size = new Size(260, 48);
        btnHistory.Text = "İşlem geçmişi";
        btnHistory.TabIndex = 6;
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.FlatAppearance.BorderSize = 0;
        btnHistory.BackColor = Theme.Button;
        btnHistory.ForeColor = Theme.White;
        btnHistory.UseVisualStyleBackColor = false;
        btnHistory.Click += HistoryButtonClick;

        // btnLogout
        btnLogout.Location = new Point(48, 418);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(260, 48);
        btnLogout.Text = "Oturumu kapat";
        btnLogout.TabIndex = 7;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.BackColor = Theme.Button;
        btnLogout.ForeColor = Theme.White;
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += LogoutButtonClick;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Theme.Background;
        ClientSize = new Size(Theme.MainWidth, Theme.MainHeight);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "CustomerDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Müşteri paneli | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblWelcome);
        Controls.Add(btnParking);
        Controls.Add(btnWash);
        Controls.Add(btnPayment);
        Controls.Add(btnHistory);
        Controls.Add(btnLogout);
        Load += DashboardLoad;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
