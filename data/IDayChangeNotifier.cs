namespace HabitTracker.Data;

/// Ждёт наступления нового календарного дня и сообщает об этом ViewModel.
public interface IDayChangeNotifier : IDisposable
{
    /// Событие возникает после полуночи при смене системной даты.
    event Action? DayChanged;
}
