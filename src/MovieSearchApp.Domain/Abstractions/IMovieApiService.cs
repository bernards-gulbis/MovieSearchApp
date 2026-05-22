using MovieSearchApp.Domain.Models;

namespace MovieSearchApp.Domain.Abstractions;

public interface IMovieApiService
{
    Task<IReadOnlyList<MovieSearchResult>> SearchMoviesAsync(string query, CancellationToken ct = default);
    Task<MovieDetails?> GetMovieDetailsAsync(string imdbId, CancellationToken ct = default);
}
