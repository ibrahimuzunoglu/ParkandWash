using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.CarWash;

public static class WashService
{
    public static decimal CalculateWashPrice(WashPackage package, bool hasPolish, bool hasRimCleaning)
    {
        decimal price;
        switch (package)
        {
            case WashPackage.Exterior:
                price = Constants.ExteriorWashPrice;
                break;
            case WashPackage.InteriorExterior:
                price = Constants.InteriorExteriorWashPrice;
                break;
            case WashPackage.Detail:
                price = Constants.DetailWashPrice;
                break;
            default:
                return 0m;
        }

        if (hasPolish)
        {
            price += Constants.PolishPrice;
        }

        if (hasRimCleaning)
        {
            price += Constants.RimCleaningPrice;
        }

        return price;
    }

    public static bool CreateWashOrder(int vehicleId, WashPackage package, bool hasPolish,
        bool hasRimCleaning, DateTime createdAt, out string message)
    {
        // TODO: Devrim doğrulanan talebi bekleyenler sırasına ekleyecek.
        message = "Yıkama talebi geliştirme aşamasında.";
        return false;
    }

    public static bool StartWash(int bayNumber, out string message)
    {
        // TODO: Devrim boş alanda en eski bekleyen talebi başlatacak.
        message = "Yıkama başlatma geliştirme aşamasında.";
        return false;
    }

    public static bool CompleteWash(int bayNumber, out string message)
    {
        // TODO: Devrim bu alandaki aktif işi tamamlayıp alanı serbest bırakacak.
        message = "Yıkama tamamlama geliştirme aşamasında.";
        return false;
    }

    public static decimal GetWashFee(int vehicleId)
    {
        WashOrder? order = GetVehicleWashOrder(vehicleId);
        return order != null && order.Status == WashStatus.Completed ? order.Price : 0m;
    }

    public static bool HasPendingWash(int vehicleId)
    {
        WashOrder? order = GetVehicleWashOrder(vehicleId);
        return order != null && order.Status != WashStatus.Completed;
    }

    public static WashOrder? GetVehicleWashOrder(int vehicleId)
    {
        foreach (WashOrder order in AppData.WashOrders)
        {
            if (order.VehicleId == vehicleId)
            {
                return order;
            }
        }

        return null;
    }

    public static int GetWaitingCount()
    {
        int count = 0;
        foreach (WashOrder order in AppData.WashOrders)
        {
            if (order.Status == WashStatus.Waiting)
            {
                count++;
            }
        }

        return count;
    }

    public static bool IsBayAvailable(int bayNumber)
    {
        if (bayNumber < 1 || bayNumber > Constants.WashBayCapacity)
        {
            return false;
        }

        foreach (WashOrder order in AppData.WashOrders)
        {
            if (order.Status == WashStatus.InProgress && order.BayNumber == bayNumber)
            {
                return false;
            }
        }

        return true;
    }
}
