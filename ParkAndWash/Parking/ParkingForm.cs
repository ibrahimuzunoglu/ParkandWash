using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Users;

namespace ParkAndWash.Parking;

public partial class ParkingForm : Form
{
    public ParkingForm()
    {
        InitializeComponent();
    }

    private void ParkingFormLoad(object? sender, EventArgs e)
    {
        RefreshParking();
    }

    private void RefreshParking()
    {
        Button[] buttons =
        {
            btnPark01, btnPark02, btnPark03, btnPark04, btnPark05, btnPark06,
            btnPark07, btnPark08, btnPark09, btnPark10, btnPark11, btnPark12
        };

        for (int index = 0; index < buttons.Length; index++)
        {
            ParkingSpot spot = AppData.ParkingSpots[index];
            buttons[index].BackColor = spot.IsOccupied ? Theme.Occupied : Theme.Available;
            buttons[index].Text = $"Park {spot.Id:00} · {(spot.IsOccupied ? "Dolu" : "Boş")}";
            buttons[index].Enabled = !spot.IsOccupied;
        }

        int freeSpots = ParkingService.GetAvailableSpotCount();
        lblAvailableCount.Text = $"Boş park yeri: {freeSpots}";
        lblOccupiedCount.Text = $"Dolu park yeri: {Constants.ParkingCapacity - freeSpots}";
        lblHourlyRate.Text = $"Başlayan saat: {Constants.ParkingHourlyRate:N2} TL";

        // TODO: Emre park numarası, giriş saati, geçen süre ve güncel ücreti gösterecek.
    }

    private void ParkButtonClick(object? sender, EventArgs e)
    {
        Vehicle? vehicle = UserService.GetCurrentVehicle();
        if (vehicle == null || sender is not Button button || !int.TryParse(button.Tag?.ToString(), out int spotId))
        {
            lblStatus.Text = "Park etmek için bir müşteri aracı gerekir.";
            return;
        }

        ParkingService.ParkVehicle(vehicle.Id, spotId, DateTime.Now, out string message);
        lblStatus.Text = message;
        RefreshParking();
    }

    private void CloseButtonClick(object? sender, EventArgs e)
    {
        Close();
    }
}
