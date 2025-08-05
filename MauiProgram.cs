using Microsoft.Extensions.Logging;
using projectfinal.ViewModels;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using projectfinal.Views;
using projectfinal.Services;
using Microsoft.Extensions.DependencyInjection;
using System.IO;






namespace projectfinal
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

            // Registrar el servicio de SQLite como Singleton. Se construye pasando la ruta de la base de datos.
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "users.db3");
            builder.Services.AddSingleton<DatabaseService>(sp => new DatabaseService(dbPath));

            // Registrar ViewModels para inyección
            builder.Services.AddTransient<IntroViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<UserListViewModel>();
            builder.Services.AddTransient<RegistrationViewModel>();
            builder.Services.AddTransient<ProfileReviewViewModel>();

            // Registrar las páginas de la aplicación
            builder.Services.AddTransient<IntroPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<UserListPage>();
            builder.Services.AddTransient<RegistrationPage>();
            builder.Services.AddTransient<ProfileReviewPage>();



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
