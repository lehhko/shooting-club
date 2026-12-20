using ShootingClub.Models;
using SQLite;

namespace ShootingClub.Services;

// Вся работа с локальной базой данных SQLite
public class DatabaseService
{
    private readonly string _path;
    private SQLiteAsyncConnection _db;

    // Защита от одновременного создания базы из двух мест
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public DatabaseService(string path)
    {
        _path = path;
    }

    // Создает таблицы при первом обращении к базе
    private async Task InitAsync()
    {
        if (_db != null)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_db != null)
                return;

            var db = new SQLiteAsyncConnection(_path);
            await db.CreateTableAsync<Client>();
            await db.CreateTableAsync<ClubService>();
            await db.CreateTableAsync<Instructor>();
            await db.CreateTableAsync<Booking>();

            if (await db.Table<ClubService>().CountAsync() == 0)
                await SeedAsync(db);

            _db = db;
        }
        finally
        {
            _initLock.Release();
        }
    }

    // Начальные данные: клиент для показа, услуги и инструкторы
    private static async Task SeedAsync(SQLiteAsyncConnection db)
    {
        // Учебный аккаунт для показа: телефон 89000000000, пароль demo123
        string salt = PasswordHasher.CreateSalt();
        await db.InsertAsync(new Client
        {
            FullName = "Демо Клиент",
            Phone = "89000000000",
            PasswordSalt = salt,
            PasswordHash = PasswordHasher.Hash("demo123", salt)
        });

        await db.InsertAllAsync(new List<Instructor>
        {
            new() { FullName = "Орлов Сергей" },
            new() { FullName = "Климова Анна" },
            new() { FullName = "Беляев Игорь" }
        });

        await db.InsertAllAsync(new List<ClubService>
        {
            new() { Name = "Вводное занятие", DurationMinutes = 60, Price = 3500,
                    Description = "Инструктаж по технике безопасности и первые упражнения под контролем инструктора. Подходит тем, кто пришел в клуб впервые." },
            new() { Name = "Индивидуальная тренировка", DurationMinutes = 90, Price = 5500,
                    Description = "Занятие один на один с инструктором. Программа зависит от уровня подготовки клиента." },
            new() { Name = "Пневматический тир", DurationMinutes = 60, Price = 1800,
                    Description = "Стрельба по мишеням из пневматики на дистанции 10 метров в сопровождении инструктора." },
            new() { Name = "Подготовка к соревнованиям", DurationMinutes = 120, Price = 7000,
                    Description = "Отработка упражнений, разбор ошибок и работа на время для клиентов с опытом." },
            new() { Name = "Интерактивный тир", DurationMinutes = 60, Price = 1500,
                    Description = "Тренировка на лазерном оборудовании с экраном. Результат виден сразу после упражнения." }
        });
    }

    // ---------- Клиенты ----------

    public async Task<Client> FindClientAsync(string phone)
    {
        await InitAsync();
        return await _db.Table<Client>().Where(c => c.Phone == phone).FirstOrDefaultAsync();
    }

    public async Task AddClientAsync(Client client)
    {
        await InitAsync();
        await _db.InsertAsync(client);
    }

    // ---------- Справочники ----------

    public async Task<List<ClubService>> GetServicesAsync()
    {
        await InitAsync();
        return await _db.Table<ClubService>().ToListAsync();
    }

    public async Task<ClubService> GetServiceAsync(int id)
    {
        await InitAsync();
        return await _db.Table<ClubService>().Where(s => s.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<Instructor>> GetInstructorsAsync()
    {
        await InitAsync();
        return await _db.Table<Instructor>().ToListAsync();
    }

    // ---------- Записи ----------

    // Активные записи клиента или инструктора, которые пересекаются с промежутком [from; to)
    public async Task<List<Booking>> GetBusyAsync(int clientId, int instructorId, DateTime from, DateTime to)
    {
        await InitAsync();
        return await _db.Table<Booking>()
            .Where(b => b.Status == BookingStatus.Active
                        && (b.InstructorId == instructorId || b.ClientId == clientId)
                        && b.StartTime < to && b.EndTime > from)
            .ToListAsync();
    }

    public async Task AddBookingAsync(Booking booking)
    {
        await InitAsync();
        await _db.InsertAsync(booking);
    }

    public async Task UpdateBookingAsync(Booking booking)
    {
        await InitAsync();
        await _db.UpdateAsync(booking);
    }

    public async Task<List<Booking>> GetClientBookingsAsync(int clientId)
    {
        await InitAsync();
        return await _db.Table<Booking>()
            .Where(b => b.ClientId == clientId)
            .OrderByDescending(b => b.StartTime)
            .ToListAsync();
    }
}
