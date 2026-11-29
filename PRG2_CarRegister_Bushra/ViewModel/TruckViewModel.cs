using PRG2_CarRegister_Bushra.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class TruckViewModel
    {
        public ObservableCollection<Truck> Trucks { get; set; }
            = new ObservableCollection<Truck>();

        public TruckViewModel(VehicleStore store)
        {
            foreach (Truck truck in store.Vehicles.OfType<Truck>())
            {
                Trucks.Add(truck);
            }

            store.Vehicles.CollectionChanged += (sender, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (Vehicle vehicle in e.NewItems)
                    {
                        if (vehicle is Truck truck)
                        {
                            Trucks.Add(truck);
                        }
                    }
                }
            };
        }
    }
}
