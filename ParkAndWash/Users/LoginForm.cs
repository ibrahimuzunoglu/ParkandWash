using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Users;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private void LoginButtonClick(object? sender, EventArgs e)
    {
        if (!UserService.Login(txtUsername.Text, txtPassword.Text, out string message))
        {
            lblStatus.Text = message;
            return;
        }

        txtPassword.Clear();
        lblStatus.Text = "";
        using Form dashboard = AppData.CurrentUser?.Role == UserRole.Employee
            ? new EmployeeDashboard()
            : new CustomerDashboard();

        // TODO: Ömer rol geçişlerini, hata mesajlarını ve oturum dönüşünü test edecek.
        Hide();
        try
        {
            dashboard.ShowDialog();
        }
        finally
        {
            UserService.Logout();
            Show();
        }
    }

    private void RegisterButtonClick(object? sender, EventArgs e)
    {
        using var form = new RegisterForm();
        form.ShowDialog(this);
    }
}
