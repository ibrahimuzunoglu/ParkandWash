namespace ParkAndWash.Common.Models;

public enum WashPackage { Exterior, InteriorExterior, Detail }
public enum WashStatus { Waiting, InProgress, Completed }

public class WashOrder
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public WashPackage Package { get; set; }
    public bool HasPolish { get; set; }
    public bool HasRimCleaning { get; set; }
    public decimal Price { get; set; }
    public WashStatus Status { get; set; }
    public int? BayNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}
