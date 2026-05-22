using Microsoft.EntityFrameworkCore;
using MovieSearchApp.Domain.Entities;

namespace MovieSearchApp.Infrastructure.Persistence;

public sealed class MovieDbContext(DbContextOptions<MovieDbContext> options) : DbContext(options)
{
    public DbSet<SearchHistoryItem> History => Set<SearchHistoryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<SearchHistoryItem>();
        entity.Property(h => h.Query).IsRequired().HasMaxLength(256);
        entity.Property(h => h.QueryNormalized).IsRequired().HasMaxLength(256);
        entity.HasIndex(h => h.QueryNormalized);
        entity.HasIndex(h => h.SearchDate).IsDescending();
    }
}
