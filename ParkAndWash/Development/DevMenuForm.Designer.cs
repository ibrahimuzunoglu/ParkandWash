#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Development;

partial class DevMenuForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblScenario = null!;
    private ComboBox cmbScenario = null!;
    private Label lblCustomer = null!;
    private ComboBox cmbCustomer = null!;
    private Label lblFixtureStatus = null!;
    private Button btnPayment = null!;
    private Button btnParking = null!;
    private Button btnWash = null!;
    private Button btnUsers = null!;
    private Label lblScreen = null!;
    private ComboBox cmbScreen = null!;
    private Button btnOpenScreen = null!;
    private Button btnReset = null!;
    private Button btnNormal = null!;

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
        lblScenario = new Label();
        cmbScenario = new ComboBox();
        lblCustomer = new Label();
        cmbCustomer = new ComboBox();
        lblFixtureStatus = new Label();
        btnPayment = new Button();
        btnParking = new Button();
        btnWash = new Button();
        btnUsers = new Button();
        lblScreen = new Label();
        cmbScreen = new ComboBox();
        btnOpenScreen = new Button();
        btnReset = new Button();
        btnNormal = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1104, 50);
        lblTitle.Text = "Geliştirici test menüsü";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(1104, 50);
        lblSubtitle.Text = "Bir senaryo seçin. Alt ekranları açmadan önce müşteri hesabını seçebilirsiniz.";
        lblSubtitle.TabIndex = 1;

        // lblScenario
        lblScenario.Location = new Point(48, 152);
        lblScenario.Name = "lblScenario";
        lblScenario.Size = new Size(480, 32);
        lblScenario.Text = "Test senaryosu";
        lblScenario.TabIndex = 2;

        // cmbScenario
        cmbScenario.Location = new Point(48, 191);
        cmbScenario.Name = "cmbScenario";
        cmbScenario.Size = new Size(330, 38);
        cmbScenario.TabIndex = 3;
        cmbScenario.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScenario.Items.AddRange(new object[] { "İbrahim · Ödeme", "Emre · Otopark", "Devrim · Oto yıkama", "Ömer · Kullanıcılar" });
        cmbScenario.SelectedIndexChanged += ScenarioChanged;

        // lblCustomer
        lblCustomer.Location = new Point(407, 152);
        lblCustomer.Name = "lblCustomer";
        lblCustomer.Size = new Size(480, 32);
        lblCustomer.Text = "Örnek müşteri";
        lblCustomer.TabIndex = 4;

        // cmbCustomer
        cmbCustomer.Location = new Point(407, 191);
        cmbCustomer.Name = "cmbCustomer";
        cmbCustomer.Size = new Size(310, 38);
        cmbCustomer.TabIndex = 5;
        cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

        // lblFixtureStatus
        lblFixtureStatus.Location = new Point(48, 241);
        lblFixtureStatus.Name = "lblFixtureStatus";
        lblFixtureStatus.Size = new Size(1060, 32);
        lblFixtureStatus.TabIndex = 6;

        // btnPayment
        btnPayment.Location = new Point(48, 306);
        btnPayment.Name = "btnPayment";
        btnPayment.Size = new Size(350, 48);
        btnPayment.Text = "İbrahim · Ödeme modülünü aç";
        btnPayment.TabIndex = 7;
        btnPayment.FlatStyle = FlatStyle.Flat;
        btnPayment.FlatAppearance.BorderSize = 0;
        btnPayment.BackColor = Theme.Button;
        btnPayment.ForeColor = Theme.White;
        btnPayment.UseVisualStyleBackColor = false;
        btnPayment.Click += PaymentButtonClick;

        // btnParking
        btnParking.Location = new Point(418, 306);
        btnParking.Name = "btnParking";
        btnParking.Size = new Size(350, 48);
        btnParking.Text = "Emre · Otopark modülünü aç";
        btnParking.TabIndex = 8;
        btnParking.FlatStyle = FlatStyle.Flat;
        btnParking.FlatAppearance.BorderSize = 0;
        btnParking.BackColor = Theme.Button;
        btnParking.ForeColor = Theme.White;
        btnParking.UseVisualStyleBackColor = false;
        btnParking.Click += ParkingButtonClick;

        // btnWash
        btnWash.Location = new Point(48, 368);
        btnWash.Name = "btnWash";
        btnWash.Size = new Size(350, 48);
        btnWash.Text = "Devrim · Yıkama modülünü aç";
        btnWash.TabIndex = 9;
        btnWash.FlatStyle = FlatStyle.Flat;
        btnWash.FlatAppearance.BorderSize = 0;
        btnWash.BackColor = Theme.Button;
        btnWash.ForeColor = Theme.White;
        btnWash.UseVisualStyleBackColor = false;
        btnWash.Click += WashButtonClick;

        // btnUsers
        btnUsers.Location = new Point(418, 368);
        btnUsers.Name = "btnUsers";
        btnUsers.Size = new Size(350, 48);
        btnUsers.Text = "Ömer · Kullanıcı modülünü aç";
        btnUsers.TabIndex = 10;
        btnUsers.FlatStyle = FlatStyle.Flat;
        btnUsers.FlatAppearance.BorderSize = 0;
        btnUsers.BackColor = Theme.Button;
        btnUsers.ForeColor = Theme.White;
        btnUsers.UseVisualStyleBackColor = false;
        btnUsers.Click += UsersButtonClick;

        // lblScreen
        lblScreen.Location = new Point(48, 450);
        lblScreen.Name = "lblScreen";
        lblScreen.Size = new Size(700, 32);
        lblScreen.Text = "Seçili modülde doğrudan ekran aç";
        lblScreen.TabIndex = 11;

        // cmbScreen
        cmbScreen.Location = new Point(48, 491);
        cmbScreen.Name = "cmbScreen";
        cmbScreen.Size = new Size(330, 38);
        cmbScreen.TabIndex = 12;
        cmbScreen.DropDownStyle = ComboBoxStyle.DropDownList;

        // btnOpenScreen
        btnOpenScreen.Location = new Point(397, 484);
        btnOpenScreen.Name = "btnOpenScreen";
        btnOpenScreen.Size = new Size(245, 48);
        btnOpenScreen.Text = "Seçili ekranı aç";
        btnOpenScreen.TabIndex = 13;
        btnOpenScreen.FlatStyle = FlatStyle.Flat;
        btnOpenScreen.FlatAppearance.BorderSize = 0;
        btnOpenScreen.BackColor = Theme.Button;
        btnOpenScreen.ForeColor = Theme.White;
        btnOpenScreen.UseVisualStyleBackColor = false;
        btnOpenScreen.Click += OpenScreenButtonClick;

        // btnReset
        btnReset.Location = new Point(48, 579);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(275, 48);
        btnReset.Text = "Test verilerini sıfırla";
        btnReset.TabIndex = 14;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.BackColor = Theme.Button;
        btnReset.ForeColor = Theme.White;
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += ResetButtonClick;

        // btnNormal
        btnNormal.Location = new Point(343, 579);
        btnNormal.Name = "btnNormal";
        btnNormal.Size = new Size(278, 48);
        btnNormal.Text = "Normal uygulamayı aç";
        btnNormal.TabIndex = 15;
        btnNormal.FlatStyle = FlatStyle.Flat;
        btnNormal.FlatAppearance.BorderSize = 0;
        btnNormal.BackColor = Theme.Button;
        btnNormal.ForeColor = Theme.White;
        btnNormal.UseVisualStyleBackColor = false;
        btnNormal.Click += NormalButtonClick;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Theme.Background;
        ClientSize = new Size(Theme.MainWidth, Theme.MainHeight);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "DevMenuForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Geliştirici test menüsü | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblScenario);
        Controls.Add(cmbScenario);
        Controls.Add(lblCustomer);
        Controls.Add(cmbCustomer);
        Controls.Add(lblFixtureStatus);
        Controls.Add(btnPayment);
        Controls.Add(btnParking);
        Controls.Add(btnWash);
        Controls.Add(btnUsers);
        Controls.Add(lblScreen);
        Controls.Add(cmbScreen);
        Controls.Add(btnOpenScreen);
        Controls.Add(btnReset);
        Controls.Add(btnNormal);
        Load += DevMenuLoad;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
