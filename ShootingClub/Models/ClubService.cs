using SQLite;

namespace ShootingClub.Models;

// Услуга стрелкового клуба
public class ClubService
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public int DurationMinutes { get; set; }
    public int Price { get; set; }

    // Строка для карточки услуги. В таблицу базы данных не записывается
    [Ignore]
    public string Summary => $"{DurationMinutes} мин · {Price} ₽";
}
