namespace MovieSearchApp.Domain.Entities;

public sealed class SearchHistoryItem
{
    public int Id { get; set; }
    public string Query { get; set; } = string.Empty;
    public string QueryNormalized { get; set; } = string.Empty;
    public DateTime SearchDate { get; set; }
}
