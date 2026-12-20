using ShootingClub.Views;

namespace ShootingClub;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Страницы, которые открываются поверх вкладок
        Routing.RegisterRoute("details", typeof(ServiceDetailsPage));
        Routing.RegisterRoute("booking", typeof(BookingPage));
    }
}
