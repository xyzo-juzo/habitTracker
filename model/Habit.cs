namespace HabitTracker.Model;

/// Сущность привычки, хранимая в таблице Habits.
public sealed class Habit
{
    /// Максимальная длина названия привычки.
    public const int NameMaxLength = 60;
    /// Первичный ключ привычки.
    public int Id { get; set; }
    /// Название привычки.
    public string Name { get; set; } = string.Empty;
    /// Цвет привычки в формате #RRGGBB.
    public string ColorHex { get; set; } = "#7C5CFF";
    /// Дата и время создания привычки (UTC).
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// Отметки выполнения привычки по дням.
    public List<HabitEntry> Entries { get; set; } = new();
    /// Проверяет, что название не пустое и не превышает допустимую длину.
    public static bool IsValidName(string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        return trimmed.Length is > 0 and <= NameMaxLength;
    }
}
