using ShootingClub.Models;

namespace ShootingClub.Services;

// Правила записи на услуги: свободное время, создание и отмена
public class BookingService
{
    // Часы работы клуба
    public const int OpenHour = 10;
    public const int CloseHour = 22;

    private readonly DatabaseService _database;

    public BookingService(DatabaseService database)
    {
        _database = database;
    }

    // Возвращает время начала, доступное для записи в выбранный день
    public async Task<List<TimeSlot>> GetFreeSlotsAsync(
        int clientId, ClubService service, Instructor instructor, DateTime date)
    {
        DateTime open = date.Date.AddHours(OpenHour);
        DateTime close = date.Date.AddHours(CloseHour);

        // Одним запросом получаем все записи за день, чтобы не обращаться к базе для каждого часа
        List<Booking> busy = await _database.GetBusyAsync(clientId, instructor.Id, open, close);

        var slots = new List<TimeSlot>();
        for (DateTime start = open; start.AddMinutes(service.DurationMinutes) <= close; start = start.AddHours(1))
        {
            DateTime end = start.AddMinutes(service.DurationMinutes);

            bool isFuture = start > DateTime.Now;
            bool isFree = !busy.Any(b => IsOverlap(start, end, b.StartTime, b.EndTime));

            if (isFuture && isFree)
                slots.Add(new TimeSlot { Start = start });
        }

        return slots;
    }

    // Создает запись. Возвращает false, если время уже занято или прошло
    public async Task<bool> CreateAsync(int clientId, ClubService service, Instructor instructor, DateTime start)
    {
        DateTime end = start.AddMinutes(service.DurationMinutes);

        // Повторная проверка: пока клиент думал, время могли занять
        List<Booking> busy = await _database.GetBusyAsync(clientId, instructor.Id, start, end);
        if (busy.Count > 0 || start <= DateTime.Now)
            return false;

        await _database.AddBookingAsync(new Booking
        {
            ClientId = clientId,
            ServiceId = service.Id,
            InstructorId = instructor.Id,
            StartTime = start,
            EndTime = end,
            Status = BookingStatus.Active
        });

        return true;
    }

    // Отмена не удаляет строку, а меняет статус: история записей сохраняется
    public async Task CancelAsync(Booking booking)
    {
        booking.Status = BookingStatus.Cancelled;
        await _database.UpdateBookingAsync(booking);
    }

    // Список записей клиента с названиями услуг и именами инструкторов
    public async Task<List<BookingInfo>> GetClientBookingsAsync(int clientId)
    {
        List<Booking> bookings = await _database.GetClientBookingsAsync(clientId);
        List<ClubService> services = await _database.GetServicesAsync();
        List<Instructor> instructors = await _database.GetInstructorsAsync();

        return bookings.Select(b => new BookingInfo
        {
            Booking = b,
            ServiceName = services.First(s => s.Id == b.ServiceId).Name,
            InstructorName = instructors.First(i => i.Id == b.InstructorId).FullName
        }).ToList();
    }

    // Два промежутка пересекаются, если каждый начинается раньше, чем заканчивается другой
    public static bool IsOverlap(DateTime start1, DateTime end1, DateTime start2, DateTime end2) =>
        start1 < end2 && start2 < end1;
}
