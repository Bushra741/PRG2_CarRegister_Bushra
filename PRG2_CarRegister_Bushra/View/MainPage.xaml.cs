using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}