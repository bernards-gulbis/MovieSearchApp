using System.Text.Json.Serialization;

namespace MovieSearchApp.Infrastructure.Api.Dtos;

internal sealed record OmdbDetailsResponse(
    [property: JsonPropertyName("Title")] string? Title,
    [property: JsonPropertyName("Year")] string? Year,
    [property: JsonPropertyName("Plot")] string? Plot,
    [property: JsonPropertyName("imdbRating")] string? ImdbRating,
    [property: JsonPropertyName("imdbID")] string? ImdbId,
    [property: JsonPropertyName("Poster")] string? Poster,
    [property: JsonPropertyName("Runtime")] string? Runtime,
    [property: JsonPropertyName("Genre")] string? Genre,
    [property: JsonPropertyName("Director")] string? Director,
    [property: JsonPropertyName("Response")] string Response,
    [property: JsonPropertyName("Error")] string? Error);
