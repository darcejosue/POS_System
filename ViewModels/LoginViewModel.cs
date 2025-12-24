using POSSystem.Helpers;
using POSSystem.Services;
using POSSystem.Services.Interfaces;
using System.Windows.Input;

namespace POSSystem.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authService;
    private string _username = string.Empty;
    private string _password = string.Empty;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public ICommand LoginCommand { get; }

    public LoginViewModel(IAuthenticationService authService)
    {
        _authService = authService;
        Title = "Iniciar Sesión";
        LoginCommand = new RelayCommand(async () => await LoginAsync(), () => !IsBusy);
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Por favor ingrese usuario y contraseña";
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            var user = await _authService.LoginAsync(Username, Password);

            if (user == null)
            {
                ErrorMessage = "Usuario o contraseña incorrectos";
                return;
            }

            // Set session
            SessionManager.CurrentUser = user;
            SessionManager.CurrentRole = user.Role;

            // Navigate to main page
            await Shell.Current.GoToAsync("///MainPage");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al iniciar sesión: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
