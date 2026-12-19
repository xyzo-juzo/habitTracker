using HabitTracker.Data;
using HabitTracker.Model;
using HabitTracker.View;
using HabitTracker.ViewModels;

namespace HabitTracker;

/// Корень композиции: создаёт базу данных, сервисы и главную ViewModel.
public static class CompositionRoot
{
    /// Инициализирует БД и собирает зависимости главной ViewModel.
    public static MainViewModel CreateMainViewModel()
    {
        var factory = new AppDbContextFactory(DatabaseInitializer.DefaultDatabasePath);
        DatabaseInitializer.EnsureCreated(factory);
        return new MainViewModel(new HabitRepository(factory), new DialogService(), new DayChangeNotifier());
    }
}
