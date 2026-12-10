using ParkAndWash.Common;
using ParkAndWash.CarWash;
using ParkAndWash.Parking;
using ParkAndWash.Payment;

namespace ParkAndWash.Users;

public partial class EmployeeDashboard : Form
{
    public EmployeeDashboard()
    {
        InitializeComponent();
    }

    private void ParkingButtonClick(object? sender, EventArgs e)
    {
        using var form = new ParkingManagementForm();
        form.ShowDialog(this);
    }

    private void WashButtonClick(object? sender, EventArgs e)
    {
        using var form = new WashManagementForm();
        form.ShowDialog(this);
    }

    private void RevenueButtonClick(object? sender, EventArgs e)
    {
        using var form = new RevenueForm();
        form.ShowDialog(this);
    }

    private void DashboardLoad(object? sender, EventArgs e)
    {
        lblWelcome.Text = $"Hoş geldiniz, {AppData.CurrentUser?.FirstName}";

        // TODO: Ömer panelde rol ve araç bilgilerini gösterip tüm ekran dönüşlerini test edecek.
    }

    private void LogoutButtonClick(object? sender, EventArgs e)
    {
        UserService.Logout();
        Close();
    }
}
