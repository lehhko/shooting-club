using System.Windows.Input;
using ShootingClub.Models;
using ShootingClub.Services;

namespace ShootingClub.ViewModels;

// Список записей клиента
public class MyBookingsViewModel : BaseViewModel
{
    private readonly BookingService _bookingService;
    private readonly Session _session;

    private List<BookingInfo> _bookings;

    public MyBookingsViewModel(BookingService bookingService, Session session)
    {
        _bookingService = bookingService;
        _session = session;
        CancelCommand = new Command<BookingInfo>(async info => await CancelAsync(info));
    }

    public ICommand CancelCommand { get; }

    public List<BookingInfo> Bookings { get => _bookings; set => SetProperty(ref _bookings, value); }

    public async Task LoadAsync()
    {
        if (_session.CurrentClient == null)
            return;

        Bookings = await _bookingService.GetClientBookingsAsync(_session.CurrentClient.Id);
    }

    private async Task CancelAsync(BookingInfo info)
    {
        bool isConfirmed = await Shell.Current.DisplayAlertAsync("Отмена записи",
            $"Отменить запись «{info.ServiceName}» {info.DateText}?", "Да", "Нет");

        if (!isConfirmed)
            return;

        await _bookingService.CancelAsync(info.Booking);
        await LoadAsync();
    }
}
