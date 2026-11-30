
using PRG2_CarRegister_Bushra.View;

namespace PRG2_CarRegister_Bushra
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();


            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(CarPage), typeof(CarPage));
            Routing.RegisterRoute(nameof(McPage), typeof(McPage));
            Routing.RegisterRoute(nameof(TruckPage), typeof(TruckPage));
        }
    }
}
