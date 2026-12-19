using System.Windows;
using HabitTracker.ViewModels;

namespace HabitTracker.View;

/// Главное окно: только визуальная инициализация и привязка DataContext.
public partial class MainWindow : Window
{
    /// Создаёт окно, привязывает ViewModel и запускает загрузку данных.
    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
        SourceInitialized += (_, _) => WindowChrome.ApplyDarkTitleBar(this);
        Loaded += async (_, _) => { await vm.InitializeAsync(); NameBox.Focus(); };
    }
}
