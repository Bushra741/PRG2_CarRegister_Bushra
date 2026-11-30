using System.Collections.ObjectModel;
using PRG2_CarRegister_Bushra.Model;

namespace PRG2_CarRegister_Bushra.Services
{
    public class VehicleStore
    {
        public ObservableCollection<Vehicle> Vehicles { get; }
            = new ObservableCollection<Vehicle>();
    }
}
