using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HabitTracker.MVVM;

/// Базовый класс ViewModel с уведомлением об изменении свойств.
public abstract class ObservableObject : INotifyPropertyChanged
{
    /// Событие изменения свойства для обновления привязок WPF.
    public event PropertyChangedEventHandler? PropertyChanged;
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value; OnPropertyChanged(name); return true;
    }
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new(name));
}
