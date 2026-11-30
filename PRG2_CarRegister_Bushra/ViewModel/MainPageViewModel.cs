using Microsoft.Maui.Controls;
using PRG2_CarRegister_Bushra.Model;
using PRG2_CarRegister_Bushra.Services;
using PRG2_CarRegister_Bushra.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PRG2_CarRegister_Bushra.ViewModel
{public class MainPageViewModel : INotifyPropertyChanged
    {
        private readonly IVehicleService vehicleService;
        private readonly IAuthenticationService authenticationService;

        public ObservableCollection<Vehicle> VehicleList
            => vehicleService.Vehicles;

        public ObservableCollection<Vehicle> Display { get; set; }
            = new ObservableCollection<Vehicle>();

        public ObservableCollection<string> VehicleTypes { get; set; }
            = new ObservableCollection<string>
            {
                "Bil",
                "MC",
                "Lastbil"
            };

        public ObservableCollection<int> Years { get; set; }
            = new ObservableCollection<int>(
                Enumerable.Range(1895, DateTime.Today.Year - 1895 + 1));

        private string registrationNumber = "";

        public string RegistrationNumber
        {
            get => registrationNumber;
            set
            {
                if (registrationNumber != value)
                {
                    registrationNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        private string manufacturer = "";

        public string Manufacturer
        {
            get => manufacturer;
            set
            {
                if (manufacturer != value)
                {
                    manufacturer = value;
                    OnPropertyChanged();
                }
            }
        }

        private string vehicleModel = "";

        public string VehicleModel
        {
            get => vehicleModel;
            set
            {
                if (vehicleModel != value)
                {
                    vehicleModel = value;
                    OnPropertyChanged();
                }
            }
        }

        private string doors = "";

        public string Doors
        {
            get => doors;
            set
            {
                if (doors != value)
                {
                    doors = value;
                    OnPropertyChanged();
                }
            }
        }

        private int selectedYear = DateTime.Today.Year;

        public int SelectedYear
        {
            get => selectedYear;
            set
            {
                if (selectedYear != value)
                {
                    selectedYear = value;
                    OnPropertyChanged();
                }
            }
        }

        private string selectedVehicleType = "Bil";

        public string SelectedVehicleType
        {
            get => selectedVehicleType;
            set
            {
                if (selectedVehicleType != value)
                {
                    selectedVehicleType = value;
                    OnPropertyChanged();
                }
            }
        }

        private string selectedCategory = "Alla";

        public string SelectedCategory
        {
            get => selectedCategory;
            set
            {
                if (selectedCategory != value)
                {
                    selectedCategory = value;
                    OnPropertyChanged();
                    FilterVehicles();
                }
            }
        }

        private string search = "";

        public string Search
        {
            get => search;
            set
            {
                if (search != value)
                {
                    search = value;
                    OnPropertyChanged();
                }
            }
        }

        private string searchResults = "Sökresultat.";

        public string SearchResults
        {
            get => searchResults;
            set
            {
                if (searchResults != value)
                {
                    searchResults = value;
                    OnPropertyChanged();
                }
            }
        }

        private string error = "";

        public string Error
        {
            get => error;
            set
            {
                if (error != value)
                {
                    error = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool load;

        public bool Load
        {
            get => load;
            set
            {
                if (load != value)
                {
                    load = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool errorAgain;

        public bool ErrorAgain
        {
            get => errorAgain;
            set
            {
                if (errorAgain != value)
                {
                    errorAgain = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand RegisterCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand GoToCarsCommand { get; }
        public ICommand GoToMcCommand { get; }
        public ICommand GoToTruckCommand { get; }

        public MainPageViewModel(
            IVehicleService service,
            IAuthenticationService authenticationService)
        {
            vehicleService = service;
            this.authenticationService = authenticationService;

            vehicleService.Vehicles.CollectionChanged += OnVehiclesChanged;

            FilterVehicles();

            RegisterCommand = new Command(RegisterVehicle);
            SearchCommand = new Command(SearchVehicle);

            GoToCarsCommand = new Command(async () =>
            {
                await NavigateToCategory(nameof(CarPage));
            });

            GoToMcCommand = new Command(async () =>
            {
                await NavigateToCategory(nameof(McPage));
            });

            GoToTruckCommand = new Command(async () =>
            {
                await NavigateToCategory(nameof(TruckPage));
            });
        }

        private void FilterVehicles()
        {
            Display.Clear();

            IEnumerable<Vehicle> filteredList = VehicleList;

            switch (SelectedCategory)
            {
                case "Bil":
                    filteredList = VehicleList.OfType<Car>();
                    break;

                case "MC":
                    filteredList = VehicleList.OfType<MC>();
                    break;

                case "Lastbil":
                    filteredList = VehicleList.OfType<Truck>();
                    break;
            }

            foreach (Vehicle vehicle in filteredList)
            {
                Display.Add(vehicle);
            }
        }

        private void SearchVehicle()
        {
            string search = Search.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(search))
            {
                SearchResults =
                    "Ange ett giltigt registreringsnummer för att söka.";

                return;
            }

            Vehicle? foundVehicle = VehicleList.FirstOrDefault(
                v => v.RegistrationNumber == search);

            if (foundVehicle != null)
            {
                SearchResults =
                    $"Fordon hittat:\n" +
                    $"Registreringsnummer: {foundVehicle.RegistrationNumber}\n" +
                    $"Tillverkare: {foundVehicle.Manufacturer}\n" +
                    $"Modell: {foundVehicle.Model}\n";
            }
            else
            {
                SearchResults =
                    "Inget fordon hittades med det registreringsnumret.";
            }
        }

        private void ClearFields()
        {
            RegistrationNumber = "";
            Manufacturer = "";
            VehicleModel = "";
            Doors = "";
            SelectedYear = DateTime.Today.Year;
        }

        private void OnVehiclesChanged(
            object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            FilterVehicles();
        }

        private void RegisterVehicle()
        {
            Load = true;
            Error = "";
            ErrorAgain = false;

            try
            {
                Vehicle vehicle;

                switch (SelectedVehicleType)
                {
                    case "Bil":

                        if (!int.TryParse(Doors, out int doorsNumber))
                        {
                            throw new ArgumentException(
                                "Ange ett giltigt antal dörrar.");
                        }

                        vehicle = new Car(
                            RegistrationNumber,
                            Manufacturer,
                            VehicleModel,
                            SelectedYear,
                            doorsNumber);

                        break;

                    case "MC":

                        vehicle = new MC(
                            RegistrationNumber,
                            Manufacturer,
                            VehicleModel,
                            SelectedYear,
                            "standard");

                        break;

                    case "Lastbil":

                        vehicle = new Truck(
                            RegistrationNumber,
                            Manufacturer,
                            VehicleModel,
                            SelectedYear,
                            10000);

                        break;

                    default:

                        throw new ArgumentException(
                            "Välj en fordonstyp.");
                }

                vehicleService.AddVehicle(vehicle);

                FilterVehicles();

                Error = "Fordonet har registrerats!";

                ClearFields();
            }
            catch (ArgumentException ex)
            {
                Error = ex.Message;
                ErrorAgain = true;
            }
            finally
            {
                Load = false;
            }
        }

        private async Task NavigateToCategory(string route)
        {
            var user = authenticationService.GetCurrentUser();

            if (user == null)
            {
                bool login = await Shell.Current.DisplayAlertAsync(
      "Inloggning krävs",
      "Du måste logga in för att se denna kategori.",
      "Logga in",
      "Avbryt");

                if (login)
                {
                    await Shell.Current.GoToAsync(
                        $"{nameof(LoginPage)}?returnRoute={route}");
                }

                return;
            }

            await Shell.Current.GoToAsync(route);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
