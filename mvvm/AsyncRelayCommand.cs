using System.Windows.Input;

namespace HabitTracker.MVVM;

/// Асинхронная команда ICommand с защитой от повторного запуска.
public sealed class AsyncRelayCommand(Func<object?, Task> run, Func<object?, bool>? canRun = null, Action<Exception>? onError = null) : ICommand
{
    private bool _running;
    /// Событие изменения доступности команды.
    public event EventHandler? CanExecuteChanged;
    /// Проверяет, можно ли выполнить команду прямо сейчас.
    public bool CanExecute(object? p) => !_running && (canRun?.Invoke(p) ?? true);
    /// Выполняет команду, блокируя повторный запуск и передавая ошибки обработчику.
    public async void Execute(object? p)
    {
        if (!CanExecute(p)) return;
        _running = true; RaiseCanExecuteChanged();
        try { await run(p); } catch (Exception ex) { onError?.Invoke(ex); }
        finally { _running = false; RaiseCanExecuteChanged(); }
    }
    /// Уведомляет WPF о необходимости перепроверить CanExecute.
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
