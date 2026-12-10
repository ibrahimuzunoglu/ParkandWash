using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Payment;

public partial class HistoryForm : Form
{
    public HistoryForm()
    {
        InitializeComponent();
    }

    private void RefreshButtonClick(object? sender, EventArgs e)
    {
        User? user = AppData.CurrentUser;
        if (user?.Role != UserRole.Customer)
        {
            lblStatus.Text = "Geçmiş ekranı için müşteri oturumu gerekir.";
            return;
        }

        lblStatus.Text = $"İşlem sayısı: {PaymentService.GetCustomerHistory(user.Id).Count}";
        // TODO: İbrahim dgvHistory üzerinde Türkçe sütunlar ile işlem ayrıntılarını gösterecek.
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
