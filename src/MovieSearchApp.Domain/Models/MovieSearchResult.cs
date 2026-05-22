namespace MovieSearchApp.Domain.Models;

public sealed record MovieSearchResult(
    string Title,
    string Year,
    string ImdbId,
    string PosterUrl);
