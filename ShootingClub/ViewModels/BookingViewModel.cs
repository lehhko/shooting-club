using System.Windows.Input;
using ShootingClub.Models;
using ShootingClub.Services;

namespace ShootingClub.ViewModels;

// Запись на услугу: инструктор, дата и время
[QueryProperty(nameof(ServiceId), "serviceId")]
public class BookingViewModel : BaseViewModel
{
    private readonly DatabaseService _database;
    private readonly BookingService _bookingService;
    private readonly Session _session;

    private int _serviceId;
    private ClubService _service;
    private List<Instructor> _instructors;
    private Instructor _selectedInstructor;
    private DateTime _selectedDate = DateTime.Today;
    private List<TimeSlot> _slots;
    private TimeSlot _selectedSlot;
    private bool _isSaving;

    public BookingViewModel(DatabaseService database, BookingService bookingService, Session session)
    {
        _database = database;
        _bookingService = bookingService;
        _session = session;

        // Кнопка доступна, только если время выбрано и запись не сохраняется прямо сейчас
        ConfirmCommand = new Command(
            async () => await ConfirmAsync(),
            () => SelectedSlot != null && !_isSaving);
    }

    public Command ConfirmCommand { get; }

    // Записаться можно на ближайшие 30 дней
    public DateTime MinDate => DateTime.Today;
    public DateTime MaxDate => DateTime.Today.AddDays(30);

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
    public List<Instructor> Instructors { get => _instructors; set => SetProperty(ref _instructors, value); }
    public List<TimeSlot> Slots { get => _slots; set => SetProperty(ref _slots, value); }

    public Instructor SelectedInstructor
    {
        get => _selectedInstructor;
        set
        {
            if (SetProperty(ref _selectedInstructor, value))
                _ = RefreshSlotsAsync();
        }
    }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (SetProperty(ref _selectedDate, value))
                _ = RefreshSlotsAsync();
        }
    }

    public TimeSlot SelectedSlot
    {
        get => _selectedSlot;
        set
        {
            if (SetProperty(ref _selectedSlot, value))
                ConfirmCommand.ChangeCanExecute();
        }
    }

    private async Task LoadAsync()
    {
        Service = await _database.GetServiceAsync(ServiceId);
        Instructors = await _database.GetInstructorsAsync();

        // Выбор инструктора запускает расчет свободного времени
        SelectedInstructor = Instructors.FirstOrDefault();
    }

    private async Task RefreshSlotsAsync()
    {
        SelectedSlot = null;

        if (Service == null || SelectedInstructor == null)
            return;

        Instructor instructor = SelectedInstructor;
        DateTime date = SelectedDate;

        List<TimeSlot> slots = await _bookingService.GetFreeSlotsAsync(
            _session.CurrentClient.Id, Service, instructor, date);

        // Пока шел расчет, клиент мог выбрать другой день: устаревший ответ не показываем
        if (instructor == SelectedInstructor && date == SelectedDate)
            Slots = slots;
    }

    private async Task ConfirmAsync()
    {
        TimeSlot slot = SelectedSlot;

        _isSaving = true;
        ConfirmCommand.ChangeCanExecute();

        try
        {
            bool isCreated = await _bookingService.CreateAsync(
                _session.CurrentClient.Id, Service, SelectedInstructor, slot.Start);

            if (isCreated)
            {
                await Shell.Current.DisplayAlertAsync("Готово",
                    $"Вы записаны: {Service.Name}, {slot.Start:dd.MM.yyyy} в {slot.Text}", "ОК");

                // Возвращаемся к каталогу, затем открываем вкладку с записями
                await Shell.Current.Navigation.PopToRootAsync(false);
                await Shell.Current.GoToAsync("//bookings");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Время занято", "Выберите, пожалуйста, другое время", "ОК");
                await RefreshSlotsAsync();
            }
        }
        finally
        {
            _isSaving = false;
            ConfirmCommand.ChangeCanExecute();
        }
    }
}
