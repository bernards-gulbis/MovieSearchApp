using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MovieSearchApp.Domain.Abstractions;
using MovieSearchApp.Domain.Models;
using MovieSearchApp.Infrastructure.Api.Dtos;

namespace MovieSearchApp.Infrastructure.Api;

public sealed class OmdbApiService : IMovieApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _http;
    private readonly string _apiKey;

    public OmdbApiService(HttpClient http, IOptions<OmdbOptions> options)
    {
        _http = http;
        var key = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(key) || key == OmdbOptions.PlaceholderKey)
            throw new InvalidOperationException(
                "OMDb API key is not configured. Set 'Omdb:ApiKey' via user-secrets or appsettings.Development.json. " +
                "Get a free key at https://www.omdbapi.com/apikey.aspx");
        _apiKey = key;
    }

    public async Task<IReadOnlyList<MovieSearchResult>> SearchMoviesAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Array.Empty<MovieSearchResult>();

        var url = $"?apikey={_apiKey}&s={Uri.EscapeDataString(query.Trim())}&type=movie";
        var response = await _http.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OmdbSearchResponse>(JsonOptions, ct);
        if (payload is null || !string.Equals(payload.Response, "True", StringComparison.OrdinalIgnoreCase) || payload.Search is null)
            return Array.Empty<MovieSearchResult>();

        return payload.Search
            .Select(s => new MovieSearchResult(s.Title, s.Year, s.ImdbId, s.Poster))
            .ToList();
    }

    public async Task<MovieDetails?> GetMovieDetailsAsync(string imdbId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(imdbId))
            return null;

        var url = $"?apikey={_apiKey}&i={Uri.EscapeDataString(imdbId)}&plot=short";
        var response = await _http.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<OmdbDetailsResponse>(JsonOptions, ct);
        if (payload is null || !string.Equals(payload.Response, "True", StringComparison.OrdinalIgnoreCase))
            return null;

        return new MovieDetails(
            ImdbId: payload.ImdbId ?? imdbId,
            Title: payload.Title ?? string.Empty,
            Year: payload.Year ?? string.Empty,
            Plot: payload.Plot ?? string.Empty,
            ImdbRating: payload.ImdbRating ?? "N/A",
            PosterUrl: payload.Poster ?? "N/A",
            Runtime: payload.Runtime ?? string.Empty,
            Genre: payload.Genre ?? string.Empty,
            Director: payload.Director ?? string.Empty);
    }
}
