
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using PRG2_CarRegister_Bushra.Model;
using PRG2_CarRegister_Bushra.Services;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class TruckViewModel
    {
        private readonly IVehicleService _vehicleService;

        public ObservableCollection<Truck> Trucks { get; } = new();

        public TruckViewModel(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;

            UpdateTrucks();

            _vehicleService.Vehicles.CollectionChanged +=
                OnVehiclesChanged;
        }

        private void OnVehiclesChanged(
            object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            UpdateTrucks();
        }

        private void UpdateTrucks()
        {
            Trucks.Clear();

            foreach (var truck in _vehicleService.Vehicles.OfType<Truck>())
            {
                Trucks.Add(truck);
            }
        }
    }
}
