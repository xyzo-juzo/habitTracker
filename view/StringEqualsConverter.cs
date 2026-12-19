using System.Globalization;
using System.Windows.Data;

namespace HabitTracker.View;

/// Конвертер сравнения строк для привязки выбора цвета.
public sealed class StringEqualsConverter : IValueConverter
{
    /// Возвращает true, если значение совпадает с параметром.
    public object Convert(object? v, Type t, object? p, CultureInfo c) => string.Equals(v as string, p as string, StringComparison.OrdinalIgnoreCase);
    /// Возвращает цвет параметра при выборе радиокнопки.
    public object ConvertBack(object? v, Type t, object? p, CultureInfo c) => v is true && p is string s ? s : Binding.DoNothing;
}
