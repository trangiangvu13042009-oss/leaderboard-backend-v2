namespace Leaderboard.Api.Models;

public sealed class LeaderboardEntry
{
    public int Id { get; set; }

    public string PlayerName { get; set; } = "Vô danh";

    public int Score { get; set; }

    public int TimeInSeconds { get; set; }

    public string Mode { get; set; } = string.Empty;

    public bool IsGodMode { get; set; }

    // Stored as UTC in PostgreSQL (timestamp with time zone).
    public DateTime CreatedAt { get; set; }
}
