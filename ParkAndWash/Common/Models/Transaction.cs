namespace ParkAndWash.Common.Models;

public class Transaction
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int UserId { get; set; }
    public decimal ParkingFee { get; set; }
    public decimal WashFee { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public DateTime Date { get; set; }
}
