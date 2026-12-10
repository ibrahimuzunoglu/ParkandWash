namespace ParkAndWash.Common.Models;

public class ParkingSpot
{
    public int Id { get; set; }
    public bool IsOccupied { get; set; }
    public int? VehicleId { get; set; }
    public DateTime? EntryTime { get; set; }
}
