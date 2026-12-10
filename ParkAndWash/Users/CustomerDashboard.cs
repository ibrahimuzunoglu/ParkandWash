using ParkAndWash.Common;
using ParkAndWash.CarWash;
using ParkAndWash.Parking;
using ParkAndWash.Payment;

namespace ParkAndWash.Users;

public partial class CustomerDashboard : Form
{
    public CustomerDashboard()
    {
        InitializeComponent();
    }

    private void ParkingButtonClick(object? sender, EventArgs e)
    {
        using var form = new ParkingForm();
        form.ShowDialog(this);
    }

    private void WashButtonClick(object? sender, EventArgs e)
    {
        using var form = new WashForm();
        form.ShowDialog(this);
    }

    private void PaymentButtonClick(object? sender, EventArgs e)
    {
        using var form = new PaymentForm();
        form.ShowDialog(this);
    }

    private void HistoryButtonClick(object? sender, EventArgs e)
    {
        using var form = new HistoryForm();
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
