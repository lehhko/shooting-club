using ShootingClub.Models;

namespace ShootingClub.Services;

// Хранит клиента, который сейчас вошел в приложение
public class Session
{
    public Client CurrentClient { get; set; }
}
