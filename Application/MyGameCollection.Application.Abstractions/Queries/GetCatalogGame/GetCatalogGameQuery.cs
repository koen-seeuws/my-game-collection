using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Abstractions.Queries.GetCatalogGame;

/// <summary>The catalog (IGDB) game <see cref="CatalogId"/>, to refresh a game picked from the catalog before; empty when it no longer exists.</summary>
/// <exception cref="Services.CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
public record GetCatalogGameQuery : IQuery<CatalogGameDto?>
{
    /// <summary>The catalog (IGDB) id of the game.</summary>
    public required long CatalogId { get; init; }
}
