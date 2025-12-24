using POSSystem.Helpers;
using System.Windows.Input;

namespace POSSystem.ViewModels;

public class MainViewModel : BaseViewModel
{
    private string _welcomeMessage = string.Empty;

    public string WelcomeMessage
    {
        get => _welcomeMessage;
        set => SetProperty(ref _welcomeMessage, value);
    }

    public ICommand NavigateToPOSCommand { get; }
    public ICommand NavigateToInventoryCommand { get; }
    public ICommand NavigateToCustomersCommand { get; }
    public ICommand NavigateToSuppliersCommand { get; }
    public ICommand NavigateToOrdersCommand { get; }
    public ICommand NavigateToCreditsCommand { get; }
    public ICommand NavigateToPayrollCommand { get; }
    public ICommand NavigateToReportsCommand { get; }
    public ICommand NavigateToSettingsCommand { get; }
    public ICommand LogoutCommand { get; }

    public bool CanSell => SessionManager.HasPermission("CanSell");
    public bool CanManageInventory => SessionManager.HasPermission("CanManageInventory");
    public bool CanManageCustomers => SessionManager.HasPermission("CanManageCustomers");
    public bool CanManageSuppliers => SessionManager.HasPermission("CanManageSuppliers");
    public bool CanManageOrders => SessionManager.HasPermission("CanManageOrders");
    public bool CanManageCredits => SessionManager.HasPermission("CanManageCredits");
    public bool CanManagePayroll => SessionManager.HasPermission("CanManagePayroll");
    public bool CanViewReports => SessionManager.HasPermission("CanViewReports");
    public bool CanManageSettings => SessionManager.HasPermission("CanManageSettings");

    public MainViewModel()
    {
        Title = "Sistema POS";
        
        if (SessionManager.CurrentUser != null)
        {
            WelcomeMessage = $"Bienvenido, {SessionManager.CurrentUser.FullName}";
        }

        NavigateToPOSCommand = new RelayCommand(async () => await NavigateToAsync("POSPage"), () => CanSell);
        NavigateToInventoryCommand = new RelayCommand(async () => await NavigateToAsync("InventoryPage"), () => CanManageInventory);
        NavigateToCustomersCommand = new RelayCommand(async () => await NavigateToAsync("CustomersPage"), () => CanManageCustomers);
        NavigateToSuppliersCommand = new RelayCommand(async () => await NavigateToAsync("SuppliersPage"), () => CanManageSuppliers);
        NavigateToOrdersCommand = new RelayCommand(async () => await NavigateToAsync("OrdersPage"), () => CanManageOrders);
        NavigateToCreditsCommand = new RelayCommand(async () => await NavigateToAsync("CreditsPage"), () => CanManageCredits);
        NavigateToPayrollCommand = new RelayCommand(async () => await NavigateToAsync("PayrollPage"), () => CanManagePayroll);
        NavigateToReportsCommand = new RelayCommand(async () => await NavigateToAsync("ReportsPage"), () => CanViewReports);
        NavigateToSettingsCommand = new RelayCommand(async () => await NavigateToAsync("SettingsPage"), () => CanManageSettings);
        LogoutCommand = new RelayCommand(Logout);
    }

    private async Task NavigateToAsync(string page)
    {
        await Shell.Current.GoToAsync($"///{page}");
    }

    private async void Logout(object? parameter = null)
    {
        var confirm = await Shell.Current.DisplayAlertAsync(
            "Cerrar Sesión",
            "¿Está seguro de cerrar sesión?",
            "Sí",
            "No"
        );

        if (confirm)
        {
            SessionManager.Logout();
            await Shell.Current.GoToAsync("///LoginPage");
        }
    }
}
