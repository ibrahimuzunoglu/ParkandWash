namespace ParkAndWash.Payment;

public partial class RevenueForm : Form
{
    public RevenueForm()
    {
        InitializeComponent();
    }

    private void RefreshButtonClick(object? sender, EventArgs e)
    {
        var revenue = PaymentService.GetDailyRevenue(dtpDay.Value);
        lblTotalRevenue.Text = $"Toplam kazanç: {revenue.TotalRevenue:N2} TL";

        // TODO: İbrahim kalan özetleri, doluluğu ve seçilen günün işlemlerini gösterecek.
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
