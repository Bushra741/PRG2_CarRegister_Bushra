using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class CarPage : ContentPage
{
    public CarPage(CarViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}   