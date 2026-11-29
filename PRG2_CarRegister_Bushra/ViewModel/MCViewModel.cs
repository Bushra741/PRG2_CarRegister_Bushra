using PRG2_CarRegister_Bushra.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class McViewModel
    {
        public ObservableCollection<MC> Motorcycles { get; set; }
            = new ObservableCollection<MC>();

        public McViewModel(VehicleStore store)
        {
            foreach (MC mc in store.Vehicles.OfType<MC>())
            {
                Motorcycles.Add(mc);
            }

            store.Vehicles.CollectionChanged += (sender, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (Vehicle vehicle in e.NewItems)
                    {
                        if (vehicle is MC mc)
                        {
                            Motorcycles.Add(mc);
                        }
                    }
                }
            };
        }
    }
}