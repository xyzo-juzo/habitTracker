using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace HabitTracker.Model;

/// Фабрика короткоживущих контекстов EF Core.
public sealed class AppDbContextFactory(string databasePath) : IDbContextFactory<AppDbContext>
{
    private readonly DbContextOptions<AppDbContext> _options = Build(databasePath);
    /// Создаёт новый контекст БД с настроенным подключением SQLite.
    public AppDbContext CreateDbContext() => new(_options);
    private static DbContextOptions<AppDbContext> Build(string path)
    {
        var full = Path.GetFullPath(path);
        var dir = Path.GetDirectoryName(full);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        var connection = new SqliteConnectionStringBuilder { DataSource = full }.ToString();
        return new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
    }
}
