using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Parking;

public partial class ParkingManagementForm : Form
{
    public ParkingManagementForm()
    {
        InitializeComponent();
    }

    private void RefreshButtonClick(object? sender, EventArgs e)
    {
        int freeSpots = ParkingService.GetAvailableSpotCount();
        lblOccupancy.Text = $"Dolu: {Constants.ParkingCapacity - freeSpots} / {Constants.ParkingCapacity}";

        // TODO: Emre plakayı, park yerini ve giriş saatini dgvParking üzerinde gösterecek.
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
