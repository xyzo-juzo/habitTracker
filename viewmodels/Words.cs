namespace HabitTracker.ViewModels;

internal static class Words
{
    /// Подбирает правильную форму слова по числу.
    public static string Plural(int n, string one, string few, string many) =>
        n % 100 is >= 11 and <= 14 ? many : (n % 10) switch { 1 => one, 2 or 3 or 4 => few, _ => many };
}
