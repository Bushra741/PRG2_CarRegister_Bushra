using PRG2_CarRegister_Bushra.Model;
using PRG2_CarRegister_Bushra.Services;
using Microsoft.Maui.Controls;
using System.Windows.Input;

namespace PRG2_CarRegister_Bushra.ViewModel;

public class LoginViewModel : BindableObject
{
    private readonly IAuthenticationService authenticationService;

    private string username = string.Empty;
    private string password = string.Empty;
    private string message = string.Empty;

    public string Username
    {
        get => username;
        set
        {
            username = value;
            OnPropertyChanged();
        }
    }

    public string Password
    {
        get => password;
        set
        {
            password = value;
            OnPropertyChanged();
        }
    }

    public string Message
    {
        get => message;
        set
        {
            message = value;
            OnPropertyChanged();
        }
    }

    public ICommand LoginCommand { get; }

    public LoginViewModel(IAuthenticationService authenticationService)
    {
        this.authenticationService = authenticationService;
        LoginCommand = new Command(async () => await Login());
    }

    private async Task Login()
    {
        User? user = authenticationService.Login(Username, Password);

        if (user != null)
        {
            Message = "Login successful!";
            await Shell.Current.GoToAsync("//MainPage");
        }
        else
        {
            Message = "Invalid username or password. Please try again.";
        }
    }
}