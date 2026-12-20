namespace ShootingClub;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        var window = new Window(new AppShell()) { Title = "Стрелковый клуб «Рубеж»" };

#if WINDOWS
        // На компьютере открываем окно размером с экран телефона
        window.Width = 420;
        window.Height = 860;
#endif

        return window;
    }
}
