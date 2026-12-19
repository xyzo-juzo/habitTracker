using System.IO;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Model;

/// Инициализация базы данных приложения.
public static class DatabaseInitializer
{
    /// Путь к файлу базы данных в профиле пользователя.
    public static string DefaultDatabasePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "HabitTracker", "habits.db");

    /// Создаёт базу данных и схему таблиц, если они ещё не существуют.
    public static void EnsureCreated(AppDbContextFactory factory)
    {
        using var db = factory.CreateDbContext();
        db.Database.EnsureCreated();
    }
}
