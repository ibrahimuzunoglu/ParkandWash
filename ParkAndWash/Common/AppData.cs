using ParkAndWash.Common.Models;

namespace ParkAndWash.Common;

public static class AppData
{
    public static List<User> Users { get; } = new();
    public static List<Vehicle> Vehicles { get; } = new();
    public static ParkingSpot[] ParkingSpots { get; } = new ParkingSpot[Constants.ParkingCapacity];
    public static List<WashOrder> WashOrders { get; } = new();
    public static List<Transaction> Transactions { get; } = new();
    public static User? CurrentUser { get; set; }

    static AppData()
    {
        InitializeNormal();
    }

    internal static void InitializeNormal()
    {
        Reset();
        AddEmployee();
    }

    internal static void Reset()
    {
        CurrentUser = null;
        Users.Clear();
        Vehicles.Clear();
        WashOrders.Clear();
        Transactions.Clear();

        for (int index = 0; index < ParkingSpots.Length; index++)
        {
            ParkingSpots[index] = new ParkingSpot { Id = index + 1 };
        }
    }

    internal static void AddEmployee()
    {
        // Yerel ders uygulaması için ön tanımlı örnek hesap.
        Users.Add(new User
        {
            Id = 1, FirstName = "İşletme", LastName = "Çalışanı",
            Username = "calisan", Password = "ParkDemo8!", Role = UserRole.Employee
        });
    }
}
