
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PRG2_CarRegister_Bushra.Services;
using PRG2_CarRegister_Bushra.View;
using PRG2_CarRegister_Bushra.ViewModel;

namespace PRG2_CarRegister_Bushra
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<VehicleStore>();
            builder.Services.AddSingleton<IVehicleService, VehicleService>();

            builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();


            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<CarViewModel>();
            builder.Services.AddTransient<McViewModel>();
            builder.Services.AddTransient<TruckViewModel>();


            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<CarPage>();
            builder.Services.AddTransient<McPage>();
            builder.Services.AddTransient<TruckPage>();


            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();

            builder.Services.AddTransient<AddVehicleViewModel>();
            builder.Services.AddTransient<AddVehiclePage>();




#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
