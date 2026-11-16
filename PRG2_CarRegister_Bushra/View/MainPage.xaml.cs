
using PRG2_CarRegister_Bushra.Model;
using System.Collections.ObjectModel;
using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<Vehicle> vehicleList = new ObservableCollection<Vehicle>();

    public MainPage()
    {
        InitializeComponent();

        BindingContext = new MainPageViewModel();
    }
}