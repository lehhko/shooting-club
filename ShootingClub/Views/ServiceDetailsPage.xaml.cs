using ShootingClub.ViewModels;

namespace ShootingClub.Views;

public partial class ServiceDetailsPage : ContentPage
{
    public ServiceDetailsPage(ServiceDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
