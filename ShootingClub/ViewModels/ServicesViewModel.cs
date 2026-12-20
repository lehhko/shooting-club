using System.Windows.Input;
using ShootingClub.Models;
using ShootingClub.Services;

namespace ShootingClub.ViewModels;

// Каталог услуг
public class ServicesViewModel : BaseViewModel
{
    private readonly DatabaseService _database;
    private readonly Session _session;

    private List<ClubService> _services;
    private string _greeting;

    public ServicesViewModel(DatabaseService database, Session session)
    {
        _database = database;
        _session = session;

        OpenCommand = new Command<ClubService>(async service =>
            await Shell.Current.GoToAsync($"details?serviceId={service.Id}"));

        LogoutCommand = new Command(async () =>
        {
            _session.CurrentClient = null;
            await Shell.Current.GoToAsync("//login");
        });
    }

    public ICommand OpenCommand { get; }
    public ICommand LogoutCommand { get; }

    public List<ClubService> Services { get => _services; set => SetProperty(ref _services, value); }
    public string Greeting { get => _greeting; set => SetProperty(ref _greeting, value); }

    // Вызывается при каждом появлении страницы
    public async Task LoadAsync()
    {
        Greeting = $"Здравствуйте, {_session.CurrentClient?.FullName}!";
        Services = await _database.GetServicesAsync();
    }
}
