using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Model;

/// Реализация хранилища на EF Core и SQLite.
public sealed class HabitRepository(IDbContextFactory<AppDbContext> factory) : IHabitRepository
{
    /// Возвращает все привычки вместе с их отметками.
    public async Task<IReadOnlyList<Habit>> GetHabitsAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Habits.AsNoTracking().Include(h => h.Entries).OrderByDescending(h => h.CreatedAt).ToListAsync(ct);
    }
    /// Добавляет новую привычку и возвращает сохранённую сущность.
    public async Task<Habit> AddHabitAsync(string name, string color, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var habit = new Habit { Name = name.Trim(), ColorHex = color, CreatedAt = DateTime.UtcNow };
        db.Habits.Add(habit); await db.SaveChangesAsync(ct); return habit;
    }
    /// Изменяет название и цвет привычки.
    public async Task UpdateHabitAsync(int id, string name, string color, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        await db.Habits.Where(h => h.Id == id).ExecuteUpdateAsync(s => s.SetProperty(h => h.Name, name.Trim()).SetProperty(h => h.ColorHex, color), ct);
    }
    /// Удаляет привычку вместе с её отметками.
    public async Task DeleteHabitAsync(int id, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        await db.Habits.Where(h => h.Id == id).ExecuteDeleteAsync(ct);
    }
    /// Ставит или снимает отметку выполнения привычки за день.
    public async Task SetEntryAsync(int id, DateOnly date, bool done, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var entry = await db.Entries.FirstOrDefaultAsync(e => e.HabitId == id && e.Date == date, ct);
        if (done == (entry is not null)) return;
        if (done) db.Entries.Add(new HabitEntry { HabitId = id, Date = date }); else db.Entries.Remove(entry!);
        await db.SaveChangesAsync(ct);
    }
}
