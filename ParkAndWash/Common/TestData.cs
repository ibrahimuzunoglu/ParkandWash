using ParkAndWash.Common.Models;

namespace ParkAndWash.Common;

internal enum TestScenario { Payment, Parking, Wash, Users }

internal static class TestData
{
    internal static DateTime ReferenceTime { get; private set; }

    internal static void Load(TestScenario scenario)
    {
        AppData.Reset();
        AppData.AddEmployee();
        ReferenceTime = DateTime.Now;

        switch (scenario)
        {
            case TestScenario.Payment:
                LoadPayment();
                break;
            case TestScenario.Parking:
                LoadParking();
                break;
            case TestScenario.Wash:
                LoadWash();
                break;
            case TestScenario.Users:
                AddCustomer(2, "musteri1");
                AddCustomer(3, "musteri2");
                AddCustomer(4, "musteri3");
                break;
        }
    }

    private static void LoadPayment()
    {
        AddCustomer(2, "sadecepark");
        AddCustomer(3, "sadeceyikama");
        AddCustomer(4, "birlesik");
        AddCustomer(5, "yikamabekliyor");
        AddCustomer(6, "gecmis");
        AddCustomer(7, "yikaniyor");
        PutInSpot(1, 2, 175);
        PutInSpot(2, 4, 175);
        PutInSpot(3, 5, 80);
        AddOrder(3, WashStatus.Completed);
        AddOrder(4, WashStatus.Completed);
        AddOrder(5, WashStatus.Waiting);
        AddOrder(7, WashStatus.InProgress, 1);
        AppData.Transactions.Add(new Transaction
        {
            Id = 1, UserId = 6, VehicleId = 6, ParkingFee = 100m,
            WashFee = 350m, Discount = 20m, Total = 430m, Date = ReferenceTime.Date
        });
        AppData.Transactions.Add(new Transaction
        {
            Id = 2, UserId = 6, VehicleId = 6, ParkingFee = 50m,
            Total = 50m, Date = ReferenceTime.Date.AddDays(-1)
        });
    }

    private static void LoadParking()
    {
        AddCustomer(2, "parketmemis");
        for (int id = 3; id <= 6; id++)
        {
            AddCustomer(id, id == 3 ? "parketmis" : "park" + id);
            PutInSpot(id - 2, id, 80);
        }

        for (int id = 7; id <= 14; id++)
        {
            AddCustomer(id, "park" + id);
        }
    }

    private static void LoadWash()
    {
        AddCustomer(2, "yikamayaaday");
        for (int id = 3; id <= 7; id++)
        {
            AddCustomer(id, "yikama" + id);
            if (id <= 5)
            {
                AddOrder(id, WashStatus.Waiting);
            }
            else if (id == 6)
            {
                AddOrder(id, WashStatus.InProgress, 1);
            }
            else
            {
                AddOrder(id, WashStatus.Completed);
            }
        }
    }

    private static void AddCustomer(int id, string username)
    {
        AppData.Users.Add(new User
        {
            Id = id, FirstName = "Örnek", LastName = "Müşteri " + id,
            Username = username, Password = "Demo123!", Role = UserRole.Customer
        });
        AppData.Vehicles.Add(new Vehicle
        {
            Id = id, UserId = id, Plate = "34 PW " + (100 + id),
            Brand = "Fiat", Model = "Egea"
        });
    }

    private static void PutInSpot(int spotNumber, int vehicleId, int minutes)
    {
        ParkingSpot spot = AppData.ParkingSpots[spotNumber - 1];
        spot.IsOccupied = true;
        spot.VehicleId = vehicleId;
        spot.EntryTime = ReferenceTime.AddMinutes(-minutes);
    }

    private static void AddOrder(int vehicleId, WashStatus status, int? bay = null)
    {
        AppData.WashOrders.Add(new WashOrder
        {
            Id = AppData.WashOrders.Count + 1,
            VehicleId = vehicleId, Package = WashPackage.InteriorExterior,
            Price = Constants.InteriorExteriorWashPrice, Status = status,
            BayNumber = bay, CreatedAt = ReferenceTime.AddMinutes(-60 + vehicleId)
        });
    }
}
