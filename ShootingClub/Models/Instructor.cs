using SQLite;

namespace ShootingClub.Models;

// Инструктор клуба
public class Instructor
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string FullName { get; set; }
}
