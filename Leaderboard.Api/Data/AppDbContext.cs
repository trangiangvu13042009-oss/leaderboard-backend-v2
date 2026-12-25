using Leaderboard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Leaderboard.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<LeaderboardEntry> Leaderboards => Set<LeaderboardEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entry = modelBuilder.Entity<LeaderboardEntry>();

        entry.ToTable("Leaderboards");
        entry.HasKey(x => x.Id);

        entry.Property(x => x.PlayerName)
            .HasMaxLength(80)
            .IsRequired();

        entry.Property(x => x.Mode)
            .HasMaxLength(64)
            .IsRequired();

        entry.Property(x => x.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        entry.HasIndex(x => new
        {
            x.Mode,
            x.IsGodMode,
            x.Score,
            x.TimeInSeconds
        });
    }
}
