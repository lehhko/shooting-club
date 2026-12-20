namespace ShootingClub.Models;

// Запись в виде, удобном для вывода на экран "Мои записи"
public class BookingInfo
{
    public Booking Booking { get; set; }
    public string ServiceName { get; set; }
    public string InstructorName { get; set; }

    public string DateText => $"{Booking.StartTime:dd.MM.yyyy}, {Booking.StartTime:HH:mm}–{Booking.EndTime:HH:mm}";

    public string StatusText
    {
        get
        {
            if (Booking.Status == BookingStatus.Cancelled)
                return "Отменена";

            return Booking.EndTime < DateTime.Now ? "Завершена" : "Активна";
        }
    }

    // Отменить можно только активную запись, которая еще не началась
    public bool CanCancel => Booking.Status == BookingStatus.Active && Booking.StartTime > DateTime.Now;
}
