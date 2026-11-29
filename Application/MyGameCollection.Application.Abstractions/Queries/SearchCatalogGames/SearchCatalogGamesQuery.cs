using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;

/// <summary>Games in the catalog (IGDB) whose title matches <see cref="Search"/>, to prefill the game form; add-ons are left out.</summary>
/// <exception cref="Services.CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
public record SearchCatalogGamesQuery : IQuery<IReadOnlyList<CatalogGameDto>>
{
    /// <summary>The (part of the) title to search for.</summary>
    public required string Search { get; init; }
}
