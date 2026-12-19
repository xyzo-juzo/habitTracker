namespace HabitTracker.Model;

/// Сущность отметки выполнения привычки за конкретный день.
public sealed class HabitEntry
{
    /// Первичный ключ отметки.
    public int Id { get; set; }
    /// Внешний ключ на привычку.
    public int HabitId { get; set; }
    /// Навигационное свойство привычки.
    public Habit? Habit { get; set; }
    /// Дата, за которую поставлена отметка.
    public DateOnly Date { get; set; }
}
