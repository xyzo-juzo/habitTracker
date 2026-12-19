namespace HabitTracker.ViewModels;

/// Контракт диалогов, отделяющий ViewModel от WPF-окон.
public interface IDialogService
{
    /// Показывает запрос подтверждения и возвращает true при согласии.
    bool Confirm(string title, string message);
    /// Показывает пользователю сообщение об ошибке.
    void ShowError(string title, string message);
}
