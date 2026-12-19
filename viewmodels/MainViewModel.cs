using System.Collections.ObjectModel;
using System.Globalization;
using HabitTracker.Data;
using HabitTracker.Model;
using HabitTracker.MVVM;

namespace HabitTracker.ViewModels;

/// Главная ViewModel: список привычек, добавление, редактирование, удаление и сводка.
public sealed class MainViewModel : ObservableObject, IDisposable
{
    /// Цвет привычки по умолчанию.
    public const string DefaultColor = "#7C5CFF";
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private readonly IHabitRepository _repository;
    private readonly IDialogService _dialogs;
    private readonly IDayChangeNotifier _dayNotifier;
    private bool _ready;
    private string _name = "", _color = DefaultColor, _date = "", _best = "—", _progress = "Нет привычек", _count = "0 привычек";
    private double _today;
    /// Создаёт главную ViewModel и инициализирует команды.
    public MainViewModel(IHabitRepository repo, IDialogService dialogs, IDayChangeNotifier dayNotifier)
    {
        _repository = repo; _dialogs = dialogs; _dayNotifier = dayNotifier;
        AddHabitCommand = new(_ => AddHabitAsync(), _ => _ready && Habit.IsValidName(NewHabitName), ShowError);
        DeleteHabitCommand = new(p => DeleteHabitAsync((HabitViewModel)p!), p => p is HabitViewModel, ShowError);
        _dayNotifier.DayChanged += OnDayChanged;
        UpdateDateText(); RefreshSummary();
    }
    /// Коллекция привычек для отображения в списке.
    public ObservableCollection<HabitViewModel> Habits { get; } = new();
    /// Команда добавления новой привычки.
    public AsyncRelayCommand AddHabitCommand { get; }
    /// Команда удаления привычки.
    public AsyncRelayCommand DeleteHabitCommand { get; }
    /// Текст поля ввода новой привычки.
    public string NewHabitName { get => _name; set { if (SetProperty(ref _name, value)) { OnPropertyChanged(nameof(IsNewHabitNameTooLong)); AddHabitCommand.RaiseCanExecuteChanged(); } } }
    /// Признак того, что название новой привычки превышает допустимую длину.
    public bool IsNewHabitNameTooLong => NewHabitName.Trim().Length > Habit.NameMaxLength;
    /// Выбранный цвет новой привычки.
    public string SelectedColor { get => _color; set => SetProperty(ref _color, value); }
    /// Отформатированная текущая дата для заголовка окна.
    public string DateText { get => _date; private set => SetProperty(ref _date, value); }
    /// Текст лучшей серии среди привычек.
    public string BestStreakText { get => _best; private set => SetProperty(ref _best, value); }
    /// Текст прогресса выполнения привычек за сегодня.
    public string ProgressText { get => _progress; private set => SetProperty(ref _progress, value); }
    /// Текст количества привычек.
    public string CountText { get => _count; private set => SetProperty(ref _count, value); }
    /// Процент выполненных привычек за сегодня.
    public double TodayProgress { get => _today; private set => SetProperty(ref _today, value); }
    /// Признак того, что список привычек пуст.
    public bool IsEmpty => Habits.Count == 0;
    /// Загружает привычки из базы данных при старте приложения.
    public async Task InitializeAsync()
    {
        if (_ready) return;
        try
        {
            Habits.Clear();
            foreach (var h in await _repository.GetHabitsAsync()) Habits.Add(CreateHabitViewModel(h));
            RefreshSummary();
        }
        catch (Exception ex) { _dialogs.ShowError("Не удалось загрузить данные", ex.Message); }
        finally { _ready = true; AddHabitCommand.RaiseCanExecuteChanged(); }
    }
    /// Отписывается от источника смены даты и освобождает его ресурсы.
    public void Dispose()
    {
        _dayNotifier.DayChanged -= OnDayChanged;
        _dayNotifier.Dispose();
    }
    private void OnDayChanged()
    {
        foreach (var h in Habits) h.RefreshDays();
        UpdateDateText(); RefreshSummary();
    }
    private HabitViewModel CreateHabitViewModel(Habit h) => new(h, (id, date, done) => _repository.SetEntryAsync(id, date, done), (id, name, color) => _repository.UpdateHabitAsync(id, name, color), RefreshSummary, ShowError);
    private async Task AddHabitAsync()
    {
        var name = NewHabitName.Trim(); if (!Habit.IsValidName(name)) return;
        Habits.Insert(0, CreateHabitViewModel(await _repository.AddHabitAsync(name, SelectedColor)));
        NewHabitName = ""; RefreshSummary();
    }
    private async Task DeleteHabitAsync(HabitViewModel h)
    {
        if (!_dialogs.Confirm("Удаление привычки", $"Удалить привычку «{h.Name}»? Вся история отметок будет потеряна.")) return;
        await _repository.DeleteHabitAsync(h.Id); Habits.Remove(h); RefreshSummary();
    }
    private void RefreshSummary()
    {
        var total = Habits.Count; var done = Habits.Count(h => h.IsCompletedToday);
        TodayProgress = total == 0 ? 0 : done * 100.0 / total;
        ProgressText = total == 0 ? "Нет привычек" : $"{done} из {total} · {(int)Math.Round(done * 100.0 / total)}%";
        CountText = $"{total} {Words.Plural(total, "привычка", "привычки", "привычек")}";
        var best = total == 0 ? 0 : Habits.Max(h => h.Streak);
        BestStreakText = best == 0 ? "—" : $"{best} {Words.Plural(best, "день", "дня", "дней")}";
        OnPropertyChanged(nameof(IsEmpty));
    }
    private void UpdateDateText() => DateText = $"Сегодня · {DateTime.Now.ToString("dddd, d MMMM", Russian)}";
    private void ShowError(Exception ex) => _dialogs.ShowError("Ошибка базы данных", ex.Message);
}
