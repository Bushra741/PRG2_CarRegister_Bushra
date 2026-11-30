
using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
