using ParkAndWash.Common;
using ParkAndWash.Common.Models;
using ParkAndWash.CarWash;
using ParkAndWash.Parking;
using ParkAndWash.Payment;
using ParkAndWash.Users;

namespace ParkAndWash.Development;

public partial class DevMenuForm : Form
{
    public DevMenuForm()
    {
        InitializeComponent();
    }

    public bool OpenNormalApplication { get; private set; }

    private void DevMenuLoad(object? sender, EventArgs e)
    {
        cmbScenario.SelectedIndex = 0;
    }

    private void ScenarioChanged(object? sender, EventArgs e)
    {
        LoadScenario();
    }

    private void LoadScenario()
    {
        if (cmbScenario.SelectedIndex < 0)
        {
            return;
        }

        var scenario = (TestScenario)cmbScenario.SelectedIndex;
        TestData.Load(scenario);
        cmbCustomer.Items.Clear();
        foreach (User user in AppData.Users)
        {
            if (user.Role == UserRole.Customer)
            {
                cmbCustomer.Items.Add(user.Username);
            }
        }

        if (cmbCustomer.Items.Count > 0)
        {
            cmbCustomer.SelectedIndex = scenario == TestScenario.Payment ? 2 : 0;
        }

        cmbScreen.Items.Clear();
        switch (scenario)
        {
            case TestScenario.Payment:
                cmbScreen.Items.AddRange(new object[] { "Ödeme", "Müşteri işlem geçmişi", "Çalışan günlük kazanç" });
                break;
            case TestScenario.Parking:
                cmbScreen.Items.AddRange(new object[] { "Müşteri otoparkı", "Çalışan otopark yönetimi" });
                break;
            case TestScenario.Wash:
                cmbScreen.Items.AddRange(new object[] { "Müşteri yıkama", "Çalışan yıkama yönetimi" });
                break;
            case TestScenario.Users:
                cmbScreen.Items.AddRange(new object[] { "Giriş", "Müşteri kaydı", "Müşteri paneli", "Çalışan paneli" });
                break;
        }

        cmbScreen.SelectedIndex = 0;
        lblFixtureStatus.Text = "Senaryo örnekleri yüklendi. Seçili senaryoda ekran değiştirirken veriler korunur.";
    }

    private void PaymentButtonClick(object? sender, EventArgs e)
    {
        OpenDefault(TestScenario.Payment);
    }

    private void ParkingButtonClick(object? sender, EventArgs e)
    {
        OpenDefault(TestScenario.Parking);
    }

    private void WashButtonClick(object? sender, EventArgs e)
    {
        OpenDefault(TestScenario.Wash);
    }

    private void UsersButtonClick(object? sender, EventArgs e)
    {
        OpenDefault(TestScenario.Users);
    }

    private void OpenDefault(TestScenario scenario)
    {
        cmbScenario.SelectedIndex = (int)scenario;
        cmbScreen.SelectedIndex = 0;
        OpenSelectedScreen();
    }

    private void OpenScreenButtonClick(object? sender, EventArgs e)
    {
        OpenSelectedScreen();
    }

    private void OpenSelectedScreen()
    {
        var scenario = (TestScenario)cmbScenario.SelectedIndex;
        int screen = cmbScreen.SelectedIndex;
        bool employee = (scenario == TestScenario.Payment && screen == 2)
            || ((scenario == TestScenario.Parking || scenario == TestScenario.Wash) && screen == 1)
            || (scenario == TestScenario.Users && screen == 3);
        bool loginOrRegister = scenario == TestScenario.Users && screen < 2;

        if (!loginOrRegister)
        {
            string username = employee ? "calisan" : cmbCustomer.Text;
            foreach (User user in AppData.Users)
            {
                if (user.Username == username)
                {
                    AppData.CurrentUser = user;
                    break;
                }
            }

            if (AppData.CurrentUser == null)
            {
                lblFixtureStatus.Text = "Önce bir örnek hesap seçin.";
                return;
            }
        }

        try
        {
            using Form form = (scenario, screen) switch
            {
                (TestScenario.Payment, 0) => new PaymentForm(),
                (TestScenario.Payment, 1) => new HistoryForm(),
                (TestScenario.Payment, 2) => new RevenueForm(),
                (TestScenario.Parking, 0) => new ParkingForm(),
                (TestScenario.Parking, 1) => new ParkingManagementForm(),
                (TestScenario.Wash, 0) => new WashForm(),
                (TestScenario.Wash, 1) => new WashManagementForm(),
                (TestScenario.Users, 0) => new LoginForm(),
                (TestScenario.Users, 1) => new RegisterForm(),
                (TestScenario.Users, 2) => new CustomerDashboard(),
                (TestScenario.Users, 3) => new EmployeeDashboard(),
                _ => throw new InvalidOperationException("Geçerli bir test ekranı seçin.")
            };
            form.ShowDialog(this);
        }
        finally
        {
            AppData.CurrentUser = null;
        }
    }

    private void ResetButtonClick(object? sender, EventArgs e)
    {
        LoadScenario();
    }

    private void NormalButtonClick(object? sender, EventArgs e)
    {
        OpenNormalApplication = true;
        Close();
    }
}
