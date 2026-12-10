using ParkAndWash.CarWash;
using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.Parking;

namespace ParkAndWash.Payment;

public static class PaymentService
{
    public static bool CanCheckout(int vehicleId, out string message)
    {
        if (WashService.HasPendingWash(vehicleId))
        {
            message = "Yıkama tamamlanmadan çıkış yapılamaz.";
            return false;
        }

        if (ParkingService.GetVehicleParkingSpot(vehicleId) == null
            && WashService.GetVehicleWashOrder(vehicleId) == null)
        {
            message = "Bu araca ait aktif hizmet bulunamadı.";
            return false;
        }

        message = "";
        return true;
    }

    public static Transaction CalculateTotal(int vehicleId, DateTime now)
    {
        // TODO: İbrahim ödeme önizlemesini ve kampanya sınırlarını kendi testleriyle doğrulayacak.
        decimal parkingFee = ParkingService.CalculateParkingFee(vehicleId, now);
        decimal washFee = WashService.GetWashFee(vehicleId);
        decimal discount = washFee > 0m ? parkingFee * Constants.CombinedParkingDiscountRate : 0m;
        int userId = 0;
        foreach (Vehicle vehicle in AppData.Vehicles)
        {
            if (vehicle.Id == vehicleId)
            {
                userId = vehicle.UserId;
                break;
            }
        }

        return new Transaction
        {
            VehicleId = vehicleId, UserId = userId, Date = now, ParkingFee = parkingFee,
            WashFee = washFee, Discount = discount, Total = parkingFee + washFee - discount
        };
    }

    public static bool CompletePayment(int vehicleId, DateTime now, out string message)
    {
        // TODO: İbrahim tekrar çağrılmaya dayanıklı ödeme, geçmiş ve aktif kayıt temizliğini birlikte uygulayacak.
        if (!CanCheckout(vehicleId, out message))
        {
            return false;
        }

        message = "Ödeme ve araç çıkışı geliştirme aşamasında.";
        return false;
    }

    public static List<Transaction> GetCustomerHistory(int userId)
    {
        var history = new List<Transaction>();
        foreach (Transaction transaction in AppData.Transactions)
        {
            if (transaction.UserId == userId)
            {
                history.Add(transaction);
            }
        }

        return history;
    }

    public static (decimal ParkingRevenue, decimal WashRevenue, decimal TotalRevenue, int VehicleCount)
        GetDailyRevenue(DateTime day)
    {
        // TODO: İbrahim sonuçları gelir formuna bağlayıp farklı günleri ve tekrarlanan plakaları test edecek.
        decimal parkingRevenue = 0m;
        decimal washRevenue = 0m;
        decimal totalRevenue = 0m;
        var vehicleIds = new List<int>();

        foreach (Transaction transaction in AppData.Transactions)
        {
            if (transaction.Date.Date != day.Date)
            {
                continue;
            }

            parkingRevenue += transaction.ParkingFee - transaction.Discount;
            washRevenue += transaction.WashFee;
            totalRevenue += transaction.Total;
            if (!vehicleIds.Contains(transaction.VehicleId))
            {
                vehicleIds.Add(transaction.VehicleId);
            }
        }

        return (parkingRevenue, washRevenue, totalRevenue, vehicleIds.Count);
    }
}
