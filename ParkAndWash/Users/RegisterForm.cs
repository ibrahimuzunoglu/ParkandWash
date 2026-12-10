namespace ParkAndWash.Users;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
    }

    private void RegisterButtonClick(object? sender, EventArgs e)
    {
        // TODO: Ömer başarılı kayıttan sonra girişe dönecek ve doğrulama mesajlarını test edecek.
        UserService.Register(txtFirstName.Text, txtLastName.Text, txtUsername.Text,
            txtPassword.Text, txtPlate.Text, txtBrand.Text, txtModel.Text, out string message);
        lblStatus.Text = message;
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
