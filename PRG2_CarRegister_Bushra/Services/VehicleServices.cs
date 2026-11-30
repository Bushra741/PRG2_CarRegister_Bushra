using PRG2_CarRegister_Bushra.Model;
using PRG2_CarRegister_Bushra.Services;
using System.Collections.ObjectModel;

public class VehicleService : IVehicleService
{
    private readonly VehicleStore _vehicleStore;

    public ObservableCollection<Vehicle> Vehicles =>
        _vehicleStore.Vehicles;

    public VehicleService(VehicleStore vehicleStore)
    {
        _vehicleStore = vehicleStore;
    }

    public void AddVehicle(Vehicle vehicle)
    {
        _vehicleStore.Vehicles.Add(vehicle);
    }
}