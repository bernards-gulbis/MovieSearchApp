using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MovieSearchApp.Domain.Abstractions;
using MovieSearchApp.Infrastructure.Api;
using MovieSearchApp.Infrastructure.Persistence;

namespace MovieSearchApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OmdbOptions>(configuration.GetSection("Omdb"));

        services.AddDbContext<MovieDbContext>(o =>
            o.UseSqlite(configuration.GetConnectionString("Default")));

        services.AddScoped<ISearchHistoryService, SearchHistoryService>();

        services.AddHttpClient<IMovieApiService, OmdbApiService>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<OmdbOptions>>().Value;
            client.BaseAddress = new Uri(opts.BaseUrl);
        });

        return services;
    }
}
