using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class TruckPage : ContentPage
{
    public TruckPage(TruckViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}