namespace HabitTracker.Model;

/// Контракт хранилища привычек и отметок выполнения.
public interface IHabitRepository
{
    /// Возвращает все привычки вместе с их отметками.
    Task<IReadOnlyList<Habit>> GetHabitsAsync(CancellationToken ct = default);
    /// Добавляет новую привычку и возвращает сохранённую сущность.
    Task<Habit> AddHabitAsync(string name, string color, CancellationToken ct = default);
    /// Изменяет название и цвет привычки.
    Task UpdateHabitAsync(int id, string name, string color, CancellationToken ct = default);
    /// Удаляет привычку вместе с её отметками.
    Task DeleteHabitAsync(int id, CancellationToken ct = default);
    /// Ставит или снимает отметку выполнения привычки за день.
    Task SetEntryAsync(int id, DateOnly date, bool done, CancellationToken ct = default);
}
