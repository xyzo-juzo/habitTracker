using System.Windows;
using HabitTracker.ViewModels;

namespace HabitTracker.View;

/// Реализация диалогов на стандартных MessageBox.
public sealed class DialogService : IDialogService
{
    /// Показывает запрос подтверждения и возвращает true при согласии.
    public bool Confirm(string title, string message)
    {
        var w = Owner();
        var r = w is null ? MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No)
            : MessageBox.Show(w, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        return r == MessageBoxResult.Yes;
    }
    /// Показывает пользователю сообщение об ошибке.
    public void ShowError(string title, string message)
    {
        var w = Owner();
        if (w is null) MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        else MessageBox.Show(w, message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }
    private static Window? Owner() => Application.Current?.MainWindow is { IsLoaded: true } w ? w : null;
}
