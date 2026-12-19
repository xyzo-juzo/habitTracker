using System.Globalization;
using HabitTracker.MVVM;

namespace HabitTracker.ViewModels;

/// ViewModel одного дня недельной полоски привычки.
public sealed class HabitDayViewModel : ObservableObject
{
    private static readonly string[] Weekdays = { "пн", "вт", "ср", "чт", "пт", "сб", "вс" };
    private bool _done;
    /// Создаёт день с датой, отметкой и командой переключения.
    public HabitDayViewModel(DateOnly date, bool done, Func<HabitDayViewModel, Task> toggle)
    {
        Date = date; _done = done;
        ToggleCommand = new(_ => toggle(this), _ => CanToggle);
    }
    /// Дата, которую представляет плитка.
    public DateOnly Date { get; }
    /// Короткое название дня недели (пн–вс).
    public string WeekdayLabel => Weekdays[((int)Date.DayOfWeek + 6) % 7];
    /// Число месяца для отображения в плитке.
    public string DayNumber => Date.Day.ToString(CultureInfo.InvariantCulture);
    /// Совпадает ли дата с системной датой компьютера.
    public bool IsToday => Date == DateOnly.FromDateTime(DateTime.Today);
    /// Разрешено ли менять отметку (только для сегодняшнего дня).
    public bool CanToggle => IsToday;
    /// Подсказка при наведении на плитку дня.
    public string ToggleHint => IsToday ? "Отметить выполнение за сегодня" : "Прошедший день изменить нельзя";
    /// Отмечен ли день как выполненный.
    public bool IsDone { get => _done; set => SetProperty(ref _done, value); }
    /// Команда переключения отметки дня.
    public AsyncRelayCommand ToggleCommand { get; }
}
