using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;

/// <summary>The catalog (IGDB) console (platform) <see cref="CatalogId"/>; empty when it does not exist.</summary>
/// <exception cref="Services.CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
public record GetCatalogConsoleQuery : IQuery<CatalogConsoleDto?>
{
    /// <summary>The catalog (IGDB) id of the console (platform).</summary>
    public required long CatalogId { get; init; }
}
