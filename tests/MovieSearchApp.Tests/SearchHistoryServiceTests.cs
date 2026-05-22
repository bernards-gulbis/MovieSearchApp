using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieSearchApp.Infrastructure.Persistence;
using Xunit;

namespace MovieSearchApp.Tests;

public sealed class SearchHistoryServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly MovieDbContext _db;
    private readonly SearchHistoryService _service;

    public SearchHistoryServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<MovieDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new MovieDbContext(options);
        _db.Database.EnsureCreated();
        _service = new SearchHistoryService(_db);
    }

    [Fact]
    public async Task RecordSearchAsync_SavesNewUniqueQuery()
    {
        await _service.RecordSearchAsync("Batman");

        var recent = await _service.GetRecentAsync();
        Assert.Single(recent);
        Assert.Equal("Batman", recent[0].Query);
    }

    [Fact]
    public async Task RecordSearchAsync_TrimsAndDedupsCaseInsensitively()
    {
        await _service.RecordSearchAsync("batman");
        await _service.RecordSearchAsync("  Batman  ");

        var recent = await _service.GetRecentAsync();
        Assert.Single(recent);
        Assert.Equal("Batman", recent[0].Query);
    }

    [Fact]
    public async Task RecordSearchAsync_DuplicateMovesToTop()
    {
        await _service.RecordSearchAsync("A");
        await Task.Delay(10);
        await _service.RecordSearchAsync("B");
        await Task.Delay(10);
        await _service.RecordSearchAsync("A");

        var recent = await _service.GetRecentAsync();
        Assert.Equal(2, recent.Count);
        Assert.Equal("A", recent[0].Query);
        Assert.Equal("B", recent[1].Query);
    }

    [Fact]
    public async Task RecordSearchAsync_CapsAtFiveEntries()
    {
        var queries = new[] { "one", "two", "three", "four", "five", "six" };
        foreach (var q in queries)
        {
            await _service.RecordSearchAsync(q);
            await Task.Delay(5);
        }

        var recent = await _service.GetRecentAsync();
        Assert.Equal(5, recent.Count);
        Assert.DoesNotContain(recent, h => h.Query == "one");
        Assert.Equal("six", recent[0].Query);
    }

    [Fact]
    public async Task RecordSearchAsync_IgnoresWhitespaceInput()
    {
        await _service.RecordSearchAsync("   ");
        await _service.RecordSearchAsync(string.Empty);

        var recent = await _service.GetRecentAsync();
        Assert.Empty(recent);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
