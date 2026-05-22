using MovieSearchApp.Domain.Entities;

namespace MovieSearchApp.Domain.Abstractions;

public interface ISearchHistoryService
{
    Task RecordSearchAsync(string query, CancellationToken ct = default);
    Task<IReadOnlyList<SearchHistoryItem>> GetRecentAsync(CancellationToken ct = default);
}
