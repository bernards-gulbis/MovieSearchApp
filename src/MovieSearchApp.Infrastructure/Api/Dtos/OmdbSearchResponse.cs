using System.Text.Json.Serialization;

namespace MovieSearchApp.Infrastructure.Api.Dtos;

internal sealed record OmdbSearchResponse(
    [property: JsonPropertyName("Search")] List<OmdbSearchItem>? Search,
    [property: JsonPropertyName("Response")] string Response,
    [property: JsonPropertyName("Error")] string? Error);

internal sealed record OmdbSearchItem(
    [property: JsonPropertyName("Title")] string Title,
    [property: JsonPropertyName("Year")] string Year,
    [property: JsonPropertyName("imdbID")] string ImdbId,
    [property: JsonPropertyName("Poster")] string Poster);
