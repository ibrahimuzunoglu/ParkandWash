using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Users;

namespace ParkAndWash.CarWash;

public partial class WashForm : Form
{
    public WashForm()
    {
        InitializeComponent();
    }

    private void WashFormLoad(object? sender, EventArgs e)
    {
        cmbPackage.SelectedIndex = 0;
        RefreshButtonClick(sender, e);
    }

    private void SelectionChanged(object? sender, EventArgs e)
    {
        if (cmbPackage.SelectedIndex < 0)
        {
            return;
        }

        var package = (WashPackage)cmbPackage.SelectedIndex;
        decimal price = WashService.CalculateWashPrice(package, chkPolish.Checked, chkRimCleaning.Checked);
        lblPrice.Text = $"Toplam ücret: {price:N2} TL";
    }

    private void RefreshButtonClick(object? sender, EventArgs e)
    {
        lblWaitingCount.Text = $"Bekleyen araç: {WashService.GetWaitingCount()}";

        // TODO: Devrim iki alanın müsaitliğini ve aracın Türkçe yıkama durumunu gösterecek.
    }

    private void CreateOrderButtonClick(object? sender, EventArgs e)
    {
        Vehicle? vehicle = UserService.GetCurrentVehicle();
        if (vehicle == null || cmbPackage.SelectedIndex < 0)
        {
            lblStatus.Text = "Bir araç ve yıkama paketi gerekir.";
            return;
        }

        WashService.CreateWashOrder(vehicle.Id, (WashPackage)cmbPackage.SelectedIndex,
            chkPolish.Checked, chkRimCleaning.Checked, DateTime.Now, out string message);
        lblStatus.Text = message;
        RefreshButtonClick(sender, e);
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
