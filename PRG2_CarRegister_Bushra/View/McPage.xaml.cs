using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra.View;

public partial class McPage : ContentPage
{
 
        public McPage(McViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    
    
}