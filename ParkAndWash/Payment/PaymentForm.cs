using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Users;

namespace ParkAndWash.Payment;

public partial class PaymentForm : Form
{
    public PaymentForm()
    {
        InitializeComponent();
    }

    private void RefreshButtonClick(object? sender, EventArgs e)
    {
        Vehicle? vehicle = UserService.GetCurrentVehicle();
        if (vehicle == null)
        {
            btnPay.Enabled = false;
            lblStatus.Text = "Ödeme için müşteri aracı gerekir.";
            return;
        }

        Transaction quote = PaymentService.CalculateTotal(vehicle.Id, DateTime.Now);
        lblParkingFee.Text = $"Otopark ücreti: {quote.ParkingFee:N2} TL";
        lblWashFee.Text = $"Yıkama ücreti: {quote.WashFee:N2} TL";
        lblDiscount.Text = $"Kampanya indirimi: {quote.Discount:N2} TL";
        lblTotal.Text = $"Toplam ödenecek tutar: {quote.Total:N2} TL";
        btnPay.Enabled = PaymentService.CanCheckout(vehicle.Id, out string message);
        lblStatus.Text = btnPay.Enabled ? "Hesaplanan tutarı kontrol edin." : message;
    }

    private void PayButtonClick(object? sender, EventArgs e)
    {
        Vehicle? vehicle = UserService.GetCurrentVehicle();
        if (vehicle == null)
        {
            return;
        }

        // TODO: İbrahim gerçek simülasyon sonucuna göre ekranı ve butonu yenileyecek.
        PaymentService.CompletePayment(vehicle.Id, DateTime.Now, out string message);
        lblStatus.Text = message;
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
