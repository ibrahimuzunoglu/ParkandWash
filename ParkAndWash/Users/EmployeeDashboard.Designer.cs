#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class EmployeeDashboard
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblWelcome = null!;
    private Button btnParking = null!;
    private Button btnWash = null!;
    private Button btnRevenue = null!;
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
        btnRevenue = new Button();
        btnLogout = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Çalışan paneli";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "İşletme ekranlarından birini seçin.";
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
        btnParking.Text = "Otopark yönetimi";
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
        btnWash.Text = "Yıkama yönetimi";
        btnWash.TabIndex = 4;
        btnWash.FlatStyle = FlatStyle.Flat;
        btnWash.FlatAppearance.BorderSize = 0;
        btnWash.BackColor = Theme.Button;
        btnWash.ForeColor = Theme.White;
        btnWash.UseVisualStyleBackColor = false;
        btnWash.Click += WashButtonClick;

        // btnRevenue
        btnRevenue.Location = new Point(608, 230);
        btnRevenue.Name = "btnRevenue";
        btnRevenue.Size = new Size(260, 48);
        btnRevenue.Text = "Günlük kazanç";
        btnRevenue.TabIndex = 5;
        btnRevenue.FlatStyle = FlatStyle.Flat;
        btnRevenue.FlatAppearance.BorderSize = 0;
        btnRevenue.BackColor = Theme.Button;
        btnRevenue.ForeColor = Theme.White;
        btnRevenue.UseVisualStyleBackColor = false;
        btnRevenue.Click += RevenueButtonClick;

        // btnLogout
        btnLogout.Location = new Point(48, 418);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(260, 48);
        btnLogout.Text = "Oturumu kapat";
        btnLogout.TabIndex = 6;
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
        Name = "EmployeeDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çalışan paneli | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblWelcome);
        Controls.Add(btnParking);
        Controls.Add(btnWash);
        Controls.Add(btnRevenue);
        Controls.Add(btnLogout);
        Load += DashboardLoad;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
