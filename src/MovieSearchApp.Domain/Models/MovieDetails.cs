namespace MovieSearchApp.Domain.Models;

public sealed record MovieDetails(
    string ImdbId,
    string Title,
    string Year,
    string Plot,
    string ImdbRating,
    string PosterUrl,
    string Runtime,
    string Genre,
    string Director);
