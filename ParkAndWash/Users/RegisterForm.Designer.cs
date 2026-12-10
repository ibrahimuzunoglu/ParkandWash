#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class RegisterForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblFirstName = null!;
    private TextBox txtFirstName = null!;
    private Label lblLastName = null!;
    private TextBox txtLastName = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblPlate = null!;
    private TextBox txtPlate = null!;
    private Label lblBrand = null!;
    private TextBox txtBrand = null!;
    private Label lblModel = null!;
    private TextBox txtModel = null!;
    private Label lblStatus = null!;
    private Button btnRegister = null!;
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
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblPlate = new Label();
        txtPlate = new TextBox();
        lblBrand = new Label();
        txtBrand = new TextBox();
        lblModel = new Label();
        txtModel = new TextBox();
        lblStatus = new Label();
        btnRegister = new Button();
        btnClose = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(714, 50);
        lblTitle.Text = "Müşteri kaydı";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(714, 50);
        lblSubtitle.Text = "Hesap ve araç bilgilerinizi girin.";
        lblSubtitle.TabIndex = 1;

        // lblFirstName
        lblFirstName.Location = new Point(48, 148);
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Size = new Size(320, 32);
        lblFirstName.Text = "Ad";
        lblFirstName.TabIndex = 2;

        // txtFirstName
        txtFirstName.Location = new Point(48, 181);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new Size(320, 34);
        txtFirstName.TabIndex = 3;

        // lblLastName
        lblLastName.Location = new Point(48, 227);
        lblLastName.Name = "lblLastName";
        lblLastName.Size = new Size(320, 32);
        lblLastName.Text = "Soyad";
        lblLastName.TabIndex = 4;

        // txtLastName
        txtLastName.Location = new Point(48, 260);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new Size(320, 34);
        txtLastName.TabIndex = 5;

        // lblUsername
        lblUsername.Location = new Point(48, 306);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(320, 32);
        lblUsername.Text = "Kullanıcı adı";
        lblUsername.TabIndex = 6;

        // txtUsername
        txtUsername.Location = new Point(48, 339);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(320, 34);
        txtUsername.TabIndex = 7;

        // lblPassword
        lblPassword.Location = new Point(48, 385);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(320, 32);
        lblPassword.Text = "Şifre";
        lblPassword.TabIndex = 8;

        // txtPassword
        txtPassword.Location = new Point(48, 418);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(320, 34);
        txtPassword.TabIndex = 9;
        txtPassword.UseSystemPasswordChar = true;

        // lblPlate
        lblPlate.Location = new Point(430, 148);
        lblPlate.Name = "lblPlate";
        lblPlate.Size = new Size(320, 32);
        lblPlate.Text = "Araç plakası";
        lblPlate.TabIndex = 10;

        // txtPlate
        txtPlate.Location = new Point(430, 181);
        txtPlate.Name = "txtPlate";
        txtPlate.Size = new Size(320, 34);
        txtPlate.TabIndex = 11;

        // lblBrand
        lblBrand.Location = new Point(430, 227);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(320, 32);
        lblBrand.Text = "Araç markası";
        lblBrand.TabIndex = 12;

        // txtBrand
        txtBrand.Location = new Point(430, 260);
        txtBrand.Name = "txtBrand";
        txtBrand.Size = new Size(320, 34);
        txtBrand.TabIndex = 13;

        // lblModel
        lblModel.Location = new Point(430, 306);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(320, 32);
        lblModel.Text = "Araç modeli";
        lblModel.TabIndex = 14;

        // txtModel
        txtModel.Location = new Point(430, 339);
        txtModel.Name = "txtModel";
        txtModel.Size = new Size(320, 34);
        txtModel.TabIndex = 15;

        // lblStatus
        lblStatus.Location = new Point(48, 487);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(700, 43);
        lblStatus.TabIndex = 16;

        // btnRegister
        btnRegister.Location = new Point(48, 553);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(245, 48);
        btnRegister.Text = "Kayıt ol";
        btnRegister.TabIndex = 17;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.BackColor = Theme.Button;
        btnRegister.ForeColor = Theme.White;
        btnRegister.UseVisualStyleBackColor = false;
        btnRegister.Click += RegisterButtonClick;

        // btnClose
        btnClose.Location = new Point(309, 553);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(245, 48);
        btnClose.Text = "Kapat";
        btnClose.TabIndex = 18;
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
        ClientSize = new Size(810, 650);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Müşteri kaydı | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblFirstName);
        Controls.Add(txtFirstName);
        Controls.Add(lblLastName);
        Controls.Add(txtLastName);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPlate);
        Controls.Add(txtPlate);
        Controls.Add(lblBrand);
        Controls.Add(txtBrand);
        Controls.Add(lblModel);
        Controls.Add(txtModel);
        Controls.Add(lblStatus);
        Controls.Add(btnRegister);
        Controls.Add(btnClose);
        AcceptButton = btnRegister;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
