
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using PRG2_CarRegister_Bushra.Model;
using PRG2_CarRegister_Bushra.Services;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class McViewModel
    {
        private readonly IVehicleService _vehicleService;

        public ObservableCollection<MC> Mcs { get; } = new();

        public McViewModel(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;

            UpdateMc();

            _vehicleService.Vehicles.CollectionChanged +=
                OnVehiclesChanged;
        }

        private void OnVehiclesChanged(
            object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            UpdateMc();
        }

        private void UpdateMc()
        {
            Mcs.Clear();

            foreach (var mc in _vehicleService.Vehicles.OfType<MC>())
            {
                Mcs.Add(mc);
            }
        }
    }
}
