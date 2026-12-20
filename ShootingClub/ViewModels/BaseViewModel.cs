using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShootingClub.ViewModels;

// Общая часть всех моделей представления: уведомление экрана об изменении свойств
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // Записывает новое значение и сообщает об этом экрану
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(name);
        return true;
    }
}
