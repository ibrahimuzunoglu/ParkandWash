using ParkAndWash.Common;
using ParkAndWash.Users;
#if DEBUG
using ParkAndWash.Development;
#endif

namespace ParkAndWash;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

#if DEBUG
        if (Array.Exists(args, argument => argument == "--dev"))
        {
            using var menu = new DevMenuForm();
            Application.Run(menu);
            if (!menu.OpenNormalApplication)
            {
                return;
            }
        }
#endif

        AppData.InitializeNormal();
        Application.Run(new LoginForm());
    }
}
