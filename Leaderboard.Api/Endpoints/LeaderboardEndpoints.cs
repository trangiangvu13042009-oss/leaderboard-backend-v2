using Leaderboard.Api.Contracts;
using Leaderboard.Api.Data;
using Leaderboard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Leaderboard.Api.Endpoints;

public static class LeaderboardEndpoints
{
    public static IEndpointRouteBuilder MapLeaderboardEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/leaderboard");

        // POST /api/leaderboard
        // Response shape is kept compatible with the previous backend:
        // { message, data: { id, playerName, score, ... } }
        group.MapPost("", async (
            LeaderboardSubmission submission,
            AppDbContext db,
            CancellationToken cancellationToken) =>
        {
            var errors = new Dictionary<string, string[]>();

            if (submission.Score < 0)
            {
                errors[nameof(submission.Score)] = ["Score must be zero or greater."];
            }

            if (submission.TimeInSeconds < 0)
            {
                errors[nameof(submission.TimeInSeconds)] = ["TimeInSeconds must be zero or greater."];
            }

            if (submission.PlayerName?.Length > 80)
            {
                errors[nameof(submission.PlayerName)] = ["PlayerName cannot exceed 80 characters."];
            }

            if (submission.Mode?.Length > 64)
            {
                errors[nameof(submission.Mode)] = ["Mode cannot exceed 64 characters."];
            }

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var entry = new LeaderboardEntry
            {
                PlayerName = string.IsNullOrWhiteSpace(submission.PlayerName)
                    ? "Vô danh"
                    : submission.PlayerName.Trim(),
                Score = submission.Score,
                TimeInSeconds = submission.TimeInSeconds,
                Mode = submission.Mode?.Trim() ?? string.Empty,
                IsGodMode = submission.IsGodMode,
                CreatedAt = DateTime.UtcNow
            };

            db.Leaderboards.Add(entry);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(new
            {
                message = "Lưu kỷ lục thành công!",
                data = entry
            });
        });

        // GET /api/leaderboard?mode=...
        // Preserves the old behavior: hide GodMode entries and return Top 10,
        // ordered by score descending and then completion time ascending.
        group.MapGet("", async (
            string? mode,
            AppDbContext db,
            CancellationToken cancellationToken) =>
        {
            var query = db.Leaderboards
                .AsNoTracking()
                .Where(x => !x.IsGodMode);

            if (!string.IsNullOrWhiteSpace(mode))
            {
                var normalizedMode = mode.Trim().ToLowerInvariant();
                query = query.Where(x => x.Mode.ToLower() == normalizedMode);
            }

            var topScores = await query
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.TimeInSeconds)
                .Take(10)
                .ToListAsync(cancellationToken);

            return Results.Ok(topScores);
        });

        return endpoints;
    }
}
