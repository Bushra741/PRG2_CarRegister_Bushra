
using System.Windows.Input;
using PRG2_CarRegister_Bushra.Services;

namespace PRG2_CarRegister_Bushra.ViewModel;

public class AddVehicleViewModel : BindableObject
{
    private readonly IAuthenticationService authenticationService;

    private string message = string.Empty;

    public string Message
    {
        get => message;
        set
        {
            message = value;
            OnPropertyChanged();
        }
    }

    public ICommand AddVehicleCommand { get; }

    public AddVehicleViewModel(
        IAuthenticationService authenticationService)
    {
        this.authenticationService = authenticationService;

        AddVehicleCommand = new Command(AddVehicle);
    }

    private void AddVehicle()
    {
        var user = authenticationService.GetCurrentUser();

        if (user == null || !user.IsAdmin)
        {
            Message = "Du har inte behörighet att lägga till fordon.";
            return;
        }

        Message = "Behörighet godkänd. Här kopplar vi in att lägga till fordon.";
    }
}
