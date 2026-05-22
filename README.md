# MovieSearchApp

A small Blazor Web App (.NET 10, Interactive Server) that searches movies via the [OMDb API](https://www.omdbapi.com/), shows movie details on click, and persists the **last 5 unique queries** in a local SQLite database.

## Stack

- **.NET 10** with the Blazor Web App template, **Interactive Server** render mode (no separate REST API, no WebAssembly).
- **EF Core 10 + Sqlite** for search-history persistence (`movies.db` next to the binary).
- **OMDb** via typed `HttpClient` + `IHttpClientFactory`.
- **xUnit + Moq** for unit tests.

## Solution layout

```
MovieSearchApp.sln
├── src/
│   ├── MovieSearchApp.Domain/          interfaces, entities, models
│   ├── MovieSearchApp.Infrastructure/  EF Core context, OMDb client
│   └── MovieSearchApp.Web/             Blazor Web App (UI)
└── tests/
    └── MovieSearchApp.Tests/           xUnit unit tests
```

Project references: `Web → Domain, Infrastructure`; `Infrastructure → Domain`; `Tests → all three`.

## Prerequisites

- .NET 10 SDK (verify with `dotnet --version` — expect `10.0.300` or newer).

## Getting an OMDb API key

1. Visit https://www.omdbapi.com/apikey.aspx.
2. Choose the **FREE** tier (1,000 requests/day) and submit your email.
3. Click the activation link OMDb sends you. The key is an 8-character hex string.

## Configure the key locally

The app reads `Omdb:ApiKey` from configuration. **Do not commit your key to source.** Use [user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets):

```powershell
cd src\MovieSearchApp.Web
dotnet user-secrets init
dotnet user-secrets set "Omdb:ApiKey" "<your-key-here>"
```

Alternatives:
- `src\MovieSearchApp.Web\appsettings.Development.json` (which is gitignored by the standard .NET gitignore).
- Environment variable `Omdb__ApiKey=<your-key>` (note the **double underscore**).

If the key is left as the placeholder `YOUR_OMDB_KEY_HERE`, the app fails at startup with a clear error rather than silently 401-ing on every request.

## Run

From the repo root:

```powershell
dotnet restore
dotnet run --project src\MovieSearchApp.Web
```

The console prints a `https://localhost:PORT` URL. The SQLite database file (`movies.db`) is created on first run.

## Test

```powershell
dotnet test
```

10 tests cover:
- `SearchHistoryService`: new query, trim + case-insensitive dedup, move-to-top, 5-entry cap, whitespace-only input.
- `OmdbApiService`: valid response parsing, `Response: "False"` empty list, full details mapping, non-2xx throws, placeholder-key constructor guard.

## Technical notes

**Why Interactive Server?** Single-process simplicity, no separate REST API, real-time updates via SignalR, and DI flows directly into Razor components — the smallest reasonable surface area for an app of this scope.

**"Last 5 unique queries" implementation.** Each `SearchHistoryItem` stores both the trimmed `Query` (display casing preserved) and a `QueryNormalized` (`.ToLowerInvariant()`) used for indexed dedup lookups. On every search: delete any existing row with the same normalized query, insert a fresh row with `UtcNow`, then trim the table down to the 5 newest entries. Delete-then-insert (rather than mutating `SearchDate` in place) makes the move-to-top semantic explicit.

**No repository wrapper.** EF Core's `DbContext` is already a repository + unit of work. `SearchHistoryService` consumes `MovieDbContext` directly behind `ISearchHistoryService` (declared in Domain, implemented in Infrastructure). Adding an `IRepository<T>` over the context would be YAGNI for a single tiny table.

**`EnsureCreated()` instead of migrations.** A single 3-property table with no schema-versioning need. Migrations would be the right call once the schema starts to evolve.
