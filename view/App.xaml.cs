using System.Windows;
using HabitTracker.ViewModels;

namespace HabitTracker.View;

/// Точка входа приложения: собирает зависимости и показывает главное окно.
public partial class App : Application
{
    private MainViewModel? _vm;
    /// Создаёт ViewModel через корень композиции и показывает главное окно.
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            _vm = CompositionRoot.CreateMainViewModel();
            MainWindow = new MainWindow(_vm); MainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось запустить приложение:\n{ex.Message}", "Трекер привычек", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
    /// Освобождает ресурсы ViewModel при выходе из приложения.
    protected override void OnExit(ExitEventArgs e) { _vm?.Dispose(); base.OnExit(e); }
}
