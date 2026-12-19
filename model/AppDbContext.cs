using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Model;

/// Контекст EF Core для базы данных
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// Таблица привычек.
    public DbSet<Habit> Habits => Set<Habit>();
    /// Таблица отметок выполнения.
    public DbSet<HabitEntry> Entries => Set<HabitEntry>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        var h = b.Entity<Habit>();
        h.ToTable("Habits"); h.HasKey(x => x.Id);
        h.Property(x => x.Name).HasMaxLength(Habit.NameMaxLength).IsRequired();
        h.Property(x => x.ColorHex).HasMaxLength(9).IsRequired();
        h.HasMany(x => x.Entries).WithOne(x => x.Habit).HasForeignKey(x => x.HabitId).OnDelete(DeleteBehavior.Cascade);
        var e = b.Entity<HabitEntry>();
        e.ToTable("HabitEntries"); e.HasKey(x => x.Id);
        e.HasIndex(x => new { x.HabitId, x.Date }).IsUnique();
        e.Property(x => x.Date).IsRequired();
    }
}
