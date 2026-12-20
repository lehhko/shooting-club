using System.Windows.Input;
using ShootingClub.Models;
using ShootingClub.Services;

namespace ShootingClub.ViewModels;

// Вход и регистрация
public class LoginViewModel : BaseViewModel
{
    private readonly DatabaseService _database;
    private readonly Session _session;

    private bool _isRegistration;
    private string _fullName = "";
    private string _phone = "";
    private string _password = "";
    private bool _isAdult;
    private string _errorText = "";

    public LoginViewModel(DatabaseService database, Session session)
    {
        _database = database;
        _session = session;

        SubmitCommand = new Command(async () => await SubmitAsync());
        SwitchModeCommand = new Command(() => IsRegistration = !IsRegistration);
    }

    public ICommand SubmitCommand { get; }
    public ICommand SwitchModeCommand { get; }

    // true - показываем регистрацию, false - вход
    public bool IsRegistration
    {
        get => _isRegistration;
        set
        {
            if (SetProperty(ref _isRegistration, value))
            {
                ErrorText = "";
                OnPropertyChanged(nameof(SubmitText));
                OnPropertyChanged(nameof(SwitchText));
            }
        }
    }

    public string SubmitText => IsRegistration ? "Зарегистрироваться" : "Войти";
    public string SwitchText => IsRegistration ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Регистрация";

    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public bool IsAdult { get => _isAdult; set => SetProperty(ref _isAdult, value); }
    public string ErrorText { get => _errorText; set => SetProperty(ref _errorText, value); }

    private async Task SubmitAsync()
    {
        ErrorText = "";
        string phone = NormalizePhone(Phone);

        if (phone.Length != 11)
        {
            ErrorText = "Введите телефон: 11 цифр, например 89161234567";
            return;
        }

        Client client = IsRegistration
            ? await RegisterAsync(phone)
            : await LoginAsync(phone);

        // При ошибке методы возвращают null и заполняют ErrorText
        if (client == null)
            return;

        _session.CurrentClient = client;
        Password = "";
        await Shell.Current.GoToAsync("//services");
    }

    private async Task<Client> LoginAsync(string phone)
    {
        Client client = await _database.FindClientAsync(phone);

        if (client == null || !PasswordHasher.Verify(Password ?? "", client.PasswordSalt, client.PasswordHash))
        {
            ErrorText = "Неверный телефон или пароль";
            return null;
        }

        return client;
    }

    private async Task<Client> RegisterAsync(string phone)
    {
        if (string.IsNullOrWhiteSpace(FullName))
            ErrorText = "Введите имя и фамилию";
        else if ((Password ?? "").Length < 6)
            ErrorText = "Пароль должен быть не короче 6 символов";
        else if (!IsAdult)
            ErrorText = "Запись через приложение доступна с 18 лет";
        else if (await _database.FindClientAsync(phone) != null)
            ErrorText = "Клиент с таким телефоном уже зарегистрирован";

        if (ErrorText != "")
            return null;

        string salt = PasswordHasher.CreateSalt();
        var client = new Client
        {
            FullName = FullName.Trim(),
            Phone = phone,
            PasswordSalt = salt,
            PasswordHash = PasswordHasher.Hash(Password, salt)
        };

        await _database.AddClientAsync(client);
        return client;
    }

    // Оставляет только цифры и приводит +7 к 8, чтобы один номер не записался дважды
    public static string NormalizePhone(string phone)
    {
        string digits = new string((phone ?? "").Where(char.IsDigit).ToArray());
        return digits.Length == 11 && digits[0] == '7' ? "8" + digits.Substring(1) : digits;
    }
}
