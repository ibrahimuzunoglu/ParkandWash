using ParkAndWash.Common;
using ParkAndWash.Common.Models;

namespace ParkAndWash.Users;

public static class UserService
{
    public static bool Register(string firstName, string lastName, string username,
        string password, string plate, string brand, string model, out string message)
    {
        // TODO: Ömer boşluk ve tekrar kontrollerinden sonra müşteri ile aracını birlikte ekleyecek.
        message = "Müşteri kaydı geliştirme aşamasında.";
        return false;
    }

    public static bool Login(string username, string password, out string message)
    {
        // TODO: Ömer giriş doğrulamasını ve rol yönlendirmesini kendi senaryosunda test edecek.
        AppData.CurrentUser = null;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            message = "Kullanıcı adı ve şifre girin.";
            return false;
        }

        foreach (User user in AppData.Users)
        {
            if (string.Equals(user.Username, username.Trim(), StringComparison.OrdinalIgnoreCase)
                && user.Password == password)
            {
                AppData.CurrentUser = user;
                message = "";
                return true;
            }
        }

        message = "Kullanıcı adı veya şifre hatalı.";
        return false;
    }

    public static void Logout()
    {
        AppData.CurrentUser = null;
    }

    public static Vehicle? GetCurrentVehicle()
    {
        User? user = AppData.CurrentUser;
        if (user?.Role != UserRole.Customer)
        {
            return null;
        }

        foreach (Vehicle vehicle in AppData.Vehicles)
        {
            if (vehicle.UserId == user.Id)
            {
                return vehicle;
            }
        }

        return null;
    }
}
