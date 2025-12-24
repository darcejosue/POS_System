using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using POSSystem.Data;
using POSSystem.Services;
using POSSystem.Services.Interfaces;
using POSSystem.ViewModels;
using POSSystem.Views;

namespace POSSystem;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Database configuration
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "possystem.db");
        builder.Services.AddDbContext<POSDbContext>(options =>
            options.UseSqlServer($"Server=(localdb)\\mssqllocaldb;Database=POSSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true"));

        // Register services
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
        builder.Services.AddSingleton<InventoryService>();
        builder.Services.AddSingleton<SalesService>();
        builder.Services.AddSingleton<PrintService>();
        builder.Services.AddSingleton<ReportService>();

        // Register ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<POSViewModel>();
        builder.Services.AddTransient<InventoryViewModel>();

        // Register Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<POSPage>();
        builder.Services.AddTransient<InventoryPage>();

        return builder.Build();
    }
}
