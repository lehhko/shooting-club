using SQLite;

namespace ShootingClub.Models;

// Клиент клуба (зарегистрированный пользователь)
public class Client
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string FullName { get; set; }

    // Телефон используется как логин, поэтому он уникален
    [Unique]
    public string Phone { get; set; }

    // Пароль в открытом виде не хранится: только хеш и соль
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
}
