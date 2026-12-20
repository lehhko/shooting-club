using System.Windows.Input;
using ShootingClub.Models;
using ShootingClub.Services;

namespace ShootingClub.ViewModels;

// Карточка услуги. Номер услуги приходит из адреса перехода: details?serviceId=1
[QueryProperty(nameof(ServiceId), "serviceId")]
public class ServiceDetailsViewModel : BaseViewModel
{
    private readonly DatabaseService _database;

    private int _serviceId;
    private ClubService _service;

    public ServiceDetailsViewModel(DatabaseService database)
    {
        _database = database;
        BookCommand = new Command(async () =>
            await Shell.Current.GoToAsync($"booking?serviceId={ServiceId}"));
    }

    public ICommand BookCommand { get; }

    public int ServiceId
    {
        get => _serviceId;
        set
        {
            _serviceId = value;
            _ = LoadAsync();
        }
    }

    public ClubService Service { get => _service; set => SetProperty(ref _service, value); }

    private async Task LoadAsync()
    {
        Service = await _database.GetServiceAsync(ServiceId);
    }
}
