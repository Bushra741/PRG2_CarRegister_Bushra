using System;
using System.Collections.Generic;
using System.Text;
using PRG2_CarRegister_Bushra.Model;
using System.Collections.ObjectModel;

namespace PRG2_CarRegister_Bushra.Services
{
    public interface IVehicleService
    {
        ObservableCollection<Vehicle> Vehicles { get; }

        void AddVehicle(Vehicle vehicle);
    }
}


