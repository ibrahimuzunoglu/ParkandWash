namespace ParkAndWash.Common.Models;

public class Vehicle
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Plate { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
}
