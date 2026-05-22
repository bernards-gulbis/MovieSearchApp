namespace MovieSearchApp.Infrastructure.Api;

public sealed class OmdbOptions
{
    public const string PlaceholderKey = "YOUR_OMDB_KEY_HERE";

    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://www.omdbapi.com/";
}
