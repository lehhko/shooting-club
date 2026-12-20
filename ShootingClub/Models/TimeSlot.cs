namespace ShootingClub.Models;

// Свободное время, которое можно выбрать при записи
public class TimeSlot
{
    public DateTime Start { get; set; }
    public string Text => Start.ToString("HH:mm");
}
