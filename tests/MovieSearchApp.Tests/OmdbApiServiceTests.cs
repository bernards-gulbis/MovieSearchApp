using System.Net;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using MovieSearchApp.Infrastructure.Api;
using Xunit;

namespace MovieSearchApp.Tests;

public sealed class OmdbApiServiceTests
{
    private static OmdbApiService CreateService(HttpResponseMessage response)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://www.omdbapi.com/") };
        var options = Options.Create(new OmdbOptions { ApiKey = "test-key", BaseUrl = "https://www.omdbapi.com/" });
        return new OmdbApiService(client, options);
    }

    [Fact]
    public async Task SearchMoviesAsync_ParsesValidResponse()
    {
        const string json = """
            {
              "Search": [
                { "Title": "Batman Begins", "Year": "2005", "imdbID": "tt0372784", "Poster": "https://example.com/p1.jpg" },
                { "Title": "The Dark Knight", "Year": "2008", "imdbID": "tt0468569", "Poster": "https://example.com/p2.jpg" }
              ],
              "totalResults": "2",
              "Response": "True"
            }
            """;
        var service = CreateService(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json),
        });

        var result = await service.SearchMoviesAsync("batman");

        Assert.Equal(2, result.Count);
        Assert.Equal("Batman Begins", result[0].Title);
        Assert.Equal("tt0372784", result[0].ImdbId);
        Assert.Equal("2005", result[0].Year);
        Assert.Equal("https://example.com/p1.jpg", result[0].PosterUrl);
    }

    [Fact]
    public async Task SearchMoviesAsync_ReturnsEmptyOnResponseFalse()
    {
        const string json = """{ "Response": "False", "Error": "Movie not found!" }""";
        var service = CreateService(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json),
        });

        var result = await service.SearchMoviesAsync("zzzzzzz_no_match");

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetMovieDetailsAsync_MapsAllFields()
    {
        const string json = """
            {
              "Title": "Inception",
              "Year": "2010",
              "Runtime": "148 min",
              "Genre": "Action, Adventure, Sci-Fi",
              "Director": "Christopher Nolan",
              "Plot": "A thief who steals corporate secrets...",
              "Poster": "https://example.com/inception.jpg",
              "imdbRating": "8.8",
              "imdbID": "tt1375666",
              "Response": "True"
            }
            """;
        var service = CreateService(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json),
        });

        var details = await service.GetMovieDetailsAsync("tt1375666");

        Assert.NotNull(details);
        Assert.Equal("Inception", details!.Title);
        Assert.Equal("2010", details.Year);
        Assert.Equal("148 min", details.Runtime);
        Assert.Equal("Action, Adventure, Sci-Fi", details.Genre);
        Assert.Equal("Christopher Nolan", details.Director);
        Assert.Equal("8.8", details.ImdbRating);
        Assert.Equal("tt1375666", details.ImdbId);
        Assert.Equal("https://example.com/inception.jpg", details.PosterUrl);
        Assert.Contains("thief", details.Plot);
    }

    [Fact]
    public async Task SearchMoviesAsync_ThrowsOnNon2xx()
    {
        var service = CreateService(new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("server error"),
        });

        await Assert.ThrowsAsync<HttpRequestException>(() => service.SearchMoviesAsync("anything"));
    }

    [Fact]
    public void Constructor_ThrowsWhenApiKeyIsPlaceholder()
    {
        var handler = new Mock<HttpMessageHandler>().Object;
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://www.omdbapi.com/") };
        var options = Options.Create(new OmdbOptions { ApiKey = OmdbOptions.PlaceholderKey });

        Assert.Throws<InvalidOperationException>(() => new OmdbApiService(client, options));
    }
}
