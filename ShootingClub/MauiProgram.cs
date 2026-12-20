using ShootingClub.Services;
using ShootingClub.ViewModels;
using ShootingClub.Views;

namespace ShootingClub;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Сервисы: один экземпляр на все приложение
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "shootingclub.db3");
        builder.Services.AddSingleton(new DatabaseService(dbPath));
        builder.Services.AddSingleton<BookingService>();
        builder.Services.AddSingleton<Session>();

        // Страницы и модели представления: новый экземпляр при каждом открытии
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<ServicesPage>();
        builder.Services.AddTransient<ServicesViewModel>();
        builder.Services.AddTransient<ServiceDetailsPage>();
        builder.Services.AddTransient<ServiceDetailsViewModel>();
        builder.Services.AddTransient<BookingPage>();
        builder.Services.AddTransient<BookingViewModel>();
        builder.Services.AddTransient<MyBookingsPage>();
        builder.Services.AddTransient<MyBookingsViewModel>();

        return builder.Build();
    }
}
