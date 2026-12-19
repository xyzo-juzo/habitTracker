using System.Collections.ObjectModel;
using HabitTracker.Model;
using HabitTracker.MVVM;

namespace HabitTracker.ViewModels;

/// ViewModel одной привычки: серия, дни и редактирование.
public sealed class HabitViewModel : ObservableObject
{
    private readonly Habit _habit;
    private readonly Func<int, DateOnly, bool, Task> _setEntry;
    private readonly Func<int, string, string, Task> _updateHabit;
    private readonly Action _onChanged;
    private readonly Action<Exception> _onError;
    private readonly HashSet<DateOnly> _completedDates;
    private bool _isEditing;
    private string _editName = "";
    private string _editColor = "";
    /// Создаёт ViewModel привычки и подписывает её на сохранение изменений.
    public HabitViewModel(Habit habit, Func<int, DateOnly, bool, Task> setEntry, Func<int, string, string, Task> updateHabit, Action changed, Action<Exception> error)
    {
        _habit = habit; _setEntry = setEntry; _updateHabit = updateHabit; _onChanged = changed; _onError = error;
        _completedDates = habit.Entries.Select(e => e.Date).ToHashSet();
        EditCommand = new(_ => { StartEdit(); return Task.CompletedTask; });
        SaveEditCommand = new(_ => SaveEditAsync(), _ => Habit.IsValidName(EditName), _onError);
        CancelEditCommand = new(_ => { CancelEdit(); return Task.CompletedTask; });
        RefreshDays();
    }
    /// Идентификатор привычки в базе данных.
    public int Id => _habit.Id;
    /// Отображаемое название привычки.
    public string Name => _habit.Name;
    /// Цвет привычки в формате #RRGGBB.
    public string ColorHex => _habit.ColorHex;
    /// Коллекция семи дней недельной полоски.
    public ObservableCollection<HabitDayViewModel> Days { get; } = new();
    /// Отмечена ли привычка за сегодняшний день.
    public bool IsCompletedToday => _completedDates.Contains(Today);
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
    /// Текущая серия дней подряд по правилу BR1.
    public int Streak
    {
        get
        {
            var d = Today; if (!_completedDates.Contains(d)) d = d.AddDays(-1);
            var n = 0; while (_completedDates.Contains(d)) { n++; d = d.AddDays(-1); }
            return n;
        }
    }
    /// Текст серии для интерфейса.
    public string StreakText => Streak == 0
        ? "Серия ещё не начата"
        : $"🔥 {Streak} {Words.Plural(Streak, "день", "дня", "дней")} подряд";
    /// Открыт ли режим редактирования названия и цвета.
    public bool IsEditing => _isEditing;
    /// Показывать ли обычный вид карточки (не редактирование).
    public bool IsNotEditing => !_isEditing;
    /// Название привычки, редактируемое в карточке.
    public string EditName { get => _editName; set { if (SetProperty(ref _editName, value)) { OnPropertyChanged(nameof(IsEditNameTooLong)); SaveEditCommand.RaiseCanExecuteChanged(); } } }
    /// Признак того, что редактируемое название превышает допустимую длину.
    public bool IsEditNameTooLong => EditName.Trim().Length > Habit.NameMaxLength;
    /// Цвет привычки, выбираемый при редактировании.
    public string EditColor { get => _editColor; set => SetProperty(ref _editColor, value); }
    /// Команда перехода в режим редактирования.
    public AsyncRelayCommand EditCommand { get; }
    /// Команда сохранения изменённых названия и цвета.
    public AsyncRelayCommand SaveEditCommand { get; }
    /// Команда отмены редактирования.
    public AsyncRelayCommand CancelEditCommand { get; }
    /// Перестраивает полоску из семи дней, заканчивая сегодняшним.
    public void RefreshDays()
    {
        Days.Clear();
        for (var i = 6; i >= 0; i--) { var d = Today.AddDays(-i); Days.Add(new(d, _completedDates.Contains(d), ToggleDayAsync)); }
        Notify();
    }
    private void StartEdit()
    {
        EditName = _habit.Name; EditColor = _habit.ColorHex; SetEditing(true);
    }
    private void CancelEdit() => SetEditing(false);
    private void SetEditing(bool value)
    {
        _isEditing = value; OnPropertyChanged(nameof(IsEditing)); OnPropertyChanged(nameof(IsNotEditing));
    }
    private async Task SaveEditAsync()
    {
        var name = EditName.Trim(); if (!Habit.IsValidName(name)) return;
        try { await _updateHabit(_habit.Id, name, EditColor); }
        catch (Exception ex) { _onError(ex); return; }
        _habit.Name = name; _habit.ColorHex = EditColor;
        OnPropertyChanged(nameof(Name)); OnPropertyChanged(nameof(ColorHex));
        SetEditing(false);
    }
    private async Task ToggleDayAsync(HabitDayViewModel day)
    {
        if (day.Date != Today) return;
        var done = !day.IsDone; Apply(day, done);
        try { await _setEntry(_habit.Id, day.Date, done); }
        catch (Exception ex) { Apply(day, !done); _onError(ex); return; }
        _onChanged();
    }
    private void Apply(HabitDayViewModel day, bool done)
    {
        day.IsDone = done;
        if (done) _completedDates.Add(day.Date); else _completedDates.Remove(day.Date);
        Notify();
    }
    private void Notify()
    {
        OnPropertyChanged(nameof(Streak)); OnPropertyChanged(nameof(StreakText)); OnPropertyChanged(nameof(IsCompletedToday));
    }
}
