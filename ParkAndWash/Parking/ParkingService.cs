using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Parking;

public static class ParkingService
{
    public static bool ParkVehicle(int vehicleId, int spotId, DateTime entryTime, out string message)
    {
        // TODO: Emre araç ve park yerini doğrulayıp üç park alanını birlikte güncelleyecek.
        message = "Park etme işlemi geliştirme aşamasında.";
        return false;
    }

    public static decimal CalculateParkingFee(int vehicleId, DateTime now)
    {
        // TODO: Emre bu örnek hesabı saat sınırı ve geçersiz zaman testleriyle doğrulayacak.
        DateTime? entryTime = GetVehicleParkingSpot(vehicleId)?.EntryTime;
        if (entryTime == null || now < entryTime.Value)
        {
            return 0m;
        }

        long ticks = (now - entryTime.Value).Ticks;
        decimal hours = Math.Max(1m, Math.Ceiling((decimal)ticks / TimeSpan.TicksPerHour));
        return hours * Constants.ParkingHourlyRate;
    }

    public static bool ReleaseParkingSpot(int vehicleId)
    {
        // TODO: Emre bu ortak temizleme adımını kendi park etme koduyla birlikte test edecek.
        ParkingSpot? spot = GetVehicleParkingSpot(vehicleId);
        if (spot == null)
        {
            return false;
        }

        spot.IsOccupied = false;
        spot.VehicleId = null;
        spot.EntryTime = null;
        return true;
    }

    public static ParkingSpot? GetVehicleParkingSpot(int vehicleId)
    {
        foreach (ParkingSpot spot in AppData.ParkingSpots)
        {
            if (spot.IsOccupied && spot.VehicleId == vehicleId)
            {
                return spot;
            }
        }

        return null;
    }

    public static int GetAvailableSpotCount()
    {
        int count = 0;
        foreach (ParkingSpot spot in AppData.ParkingSpots)
        {
            if (!spot.IsOccupied)
            {
                count++;
            }
        }

        return count;
    }
}
