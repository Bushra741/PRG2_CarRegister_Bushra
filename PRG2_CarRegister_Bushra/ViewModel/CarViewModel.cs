using PRG2_CarRegister_Bushra.Model;
using System.Collections.ObjectModel;
using System.Linq;

namespace PRG2_CarRegister_Bushra.ViewModel
{
    public class CarViewModel
    {
        public ObservableCollection<Car> Cars { get; set; }
            = new ObservableCollection<Car>();

        public CarViewModel(VehicleStore store){
            foreach (Car car in store.Vehicles.OfType<Car>())
            {
                Cars.Add(car);
            }

            store.Vehicles.CollectionChanged += (sender, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (Vehicle vehicle in e.NewItems)
                    {
                        if (vehicle is Car car)
                        {
                            Cars.Add(car);
                        }
                    }
                }
            };
        }
    }
}