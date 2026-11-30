
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using PRG2_CarRegister_Bushra.Model;
using PRG2_CarRegister_Bushra.Services;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class CarViewModel
    {
        private readonly IVehicleService _vehicleService;

        public ObservableCollection<Car> Cars { get; } = new();

        public CarViewModel(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;

            UpdateCars();

            _vehicleService.Vehicles.CollectionChanged +=
                OnVehiclesChanged;
        }

        private void OnVehiclesChanged(
            object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            UpdateCars();
        }

        private void UpdateCars()
        {
            Cars.Clear();

            foreach (var car in _vehicleService.Vehicles.OfType<Car>())
            {
                Cars.Add(car);
            }
        }
    }
}
