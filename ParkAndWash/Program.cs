using ParkAndWash.Common;
using ParkAndWash.Users;
#if DEBUG
using ParkAndWash.Development;
#endif

namespace ParkAndWash;

internal static class Program
{
    [STAThread]
    private static void Main(string[] secenekler)
    {
        ApplicationConfiguration.Initialize();

#if DEBUG
        foreach (string secenek in secenekler)
        {
            if (secenek == "--dev")
            {
                using (DenemeMenusu menu = new DenemeMenusu())
                {
                    menu.ShowDialog();
                    if (!menu.NormalUygulamayiAc)
                    {
                        return;
                    }
                }

                break;
            }
        }
#endif

        OrtakVeriler.BaslangicVerileriniHazirla();
        Application.Run(new GirisFormu());
    }
}
