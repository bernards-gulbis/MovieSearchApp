using Microsoft.EntityFrameworkCore;
using MovieSearchApp.Domain.Abstractions;
using MovieSearchApp.Domain.Entities;

namespace MovieSearchApp.Infrastructure.Persistence;

public sealed class SearchHistoryService(MovieDbContext db) : ISearchHistoryService
{
    private const int MaxItems = 5;

    public async Task RecordSearchAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return;

        var trimmed = query.Trim();
        var normalized = trimmed.ToLowerInvariant();

        await db.History
            .Where(h => h.QueryNormalized == normalized)
            .ExecuteDeleteAsync(ct);

        db.History.Add(new SearchHistoryItem
        {
            Query = trimmed,
            QueryNormalized = normalized,
            SearchDate = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(ct);

        var excess = await db.History
            .OrderByDescending(h => h.SearchDate)
            .Skip(MaxItems)
            .ToListAsync(ct);

        if (excess.Count > 0)
        {
            db.History.RemoveRange(excess);
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<SearchHistoryItem>> GetRecentAsync(CancellationToken ct = default)
    {
        return await db.History
            .OrderByDescending(h => h.SearchDate)
            .Take(MaxItems)
            .AsNoTracking()
            .ToListAsync(ct);
    }
}
