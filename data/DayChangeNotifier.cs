using System.Windows.Threading;

namespace HabitTracker.Data;

/// Отслеживает смену системной даты с помощью DispatcherTimer.
public sealed class DayChangeNotifier : IDayChangeNotifier
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(30) };
    private DateTime _day = DateTime.Today;
    /// Создаёт таймер и начинает отслеживание даты.
    public DayChangeNotifier() { _timer.Tick += OnTick; _timer.Start(); }
    /// Событие возникает после полуночи при смене системной даты.
    public event Action? DayChanged;
    /// Останавливает таймер и освобождает его ресурсы.
    public void Dispose() { _timer.Stop(); _timer.Tick -= OnTick; }
    private void OnTick(object? sender, EventArgs e)
    {
        if (DateTime.Today == _day) return;
        _day = DateTime.Today;
        DayChanged?.Invoke();
    }
}
