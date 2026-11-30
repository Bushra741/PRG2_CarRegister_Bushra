
using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class AddVehiclePage : ContentPage
{
    public AddVehiclePage(AddVehicleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
