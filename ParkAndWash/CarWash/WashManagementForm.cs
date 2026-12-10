namespace ParkAndWash.CarWash;

public partial class WashManagementForm : Form
{
    public WashManagementForm()
    {
        InitializeComponent();
    }

    private void WashManagementFormLoad(object? sender, EventArgs e)
    {
        cmbBay.SelectedIndex = 0;
        RefreshButtonClick(sender, e);
    }

    private void StartButtonClick(object? sender, EventArgs e)
    {
        WashService.StartWash(cmbBay.SelectedIndex + 1, out string message);
        lblStatus.Text = message;
        RefreshButtonClick(sender, e);
    }

    private void CompleteButtonClick(object? sender, EventArgs e)
    {
        WashService.CompleteWash(cmbBay.SelectedIndex + 1, out string message);
        lblStatus.Text = message;
        RefreshButtonClick(sender, e);
    }

    private void RefreshButtonClick(object? sender, EventArgs e)
    {
        lblQueue.Text = $"Bekleyen araçlar ({WashService.GetWaitingCount()})";

        // TODO: Devrim sıradaki plakaları listeleyecek ve iki alanın durumunu yenileyecek.
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
