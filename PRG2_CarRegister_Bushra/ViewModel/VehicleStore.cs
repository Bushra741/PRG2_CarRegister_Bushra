using PRG2_CarRegister_Bushra.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class VehicleStore
    {  
        public ObservableCollection<Vehicle> Vehicles { get; set; }
        = new ObservableCollection<Vehicle>();
    }

}
