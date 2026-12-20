using SQLite;

namespace ShootingClub.Models;

public enum BookingStatus
{
    Active = 0,
    Cancelled = 1
}

// Запись клиента на услугу
public class Booking
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ClientId { get; set; }

    public int ServiceId { get; set; }

    [Indexed]
    public int InstructorId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; }
}
