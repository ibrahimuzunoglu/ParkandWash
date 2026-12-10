#nullable enable

using System.ComponentModel;
using System.Drawing;
using ParkAndWash.Common;

namespace ParkAndWash.Users;

partial class LoginForm
{
    private IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblStatus = null!;
    private Button btnLogin = null!;
    private Button btnRegister = null!;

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
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblStatus = new Label();
        btnLogin = new Button();
        btnRegister = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.Location = new Point(48, 33);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(624, 50);
        lblTitle.Text = "Park & Wash";
        lblTitle.TabIndex = 0;
        lblTitle.Font = new Font(Theme.FontName, Theme.TitleFontSize, FontStyle.Bold);

        // lblSubtitle
        lblSubtitle.Location = new Point(48, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(624, 50);
        lblSubtitle.Text = "Otopark ve oto yıkama yönetim sistemi";
        lblSubtitle.TabIndex = 1;

        // lblUsername
        lblUsername.Location = new Point(48, 150);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(480, 32);
        lblUsername.Text = "Kullanıcı adı";
        lblUsername.TabIndex = 2;

        // txtUsername
        txtUsername.Location = new Point(48, 186);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(320, 34);
        txtUsername.TabIndex = 3;

        // lblPassword
        lblPassword.Location = new Point(48, 235);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(480, 32);
        lblPassword.Text = "Şifre";
        lblPassword.TabIndex = 4;

        // txtPassword
        txtPassword.Location = new Point(48, 270);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(320, 34);
        txtPassword.TabIndex = 5;
        txtPassword.UseSystemPasswordChar = true;

        // lblStatus
        lblStatus.Location = new Point(48, 328);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(620, 43);
        lblStatus.TabIndex = 6;

        // btnLogin
        btnLogin.Location = new Point(48, 393);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(228, 48);
        btnLogin.Text = "Giriş yap";
        btnLogin.TabIndex = 7;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.BackColor = Theme.Button;
        btnLogin.ForeColor = Theme.White;
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += LoginButtonClick;

        // btnRegister
        btnRegister.Location = new Point(292, 393);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(228, 48);
        btnRegister.Text = "Müşteri kaydı";
        btnRegister.TabIndex = 8;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.BackColor = Theme.Button;
        btnRegister.ForeColor = Theme.White;
        btnRegister.UseVisualStyleBackColor = false;
        btnRegister.Click += RegisterButtonClick;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Theme.Background;
        ClientSize = new Size(720, 510);
        Font = new Font(Theme.FontName, Theme.NormalFontSize);
        ForeColor = Theme.Primary;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Park & Wash | Park & Wash";
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblStatus);
        Controls.Add(btnLogin);
        Controls.Add(btnRegister);
        AcceptButton = btnLogin;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
