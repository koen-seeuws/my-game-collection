using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;

/// <summary>Consoles (platforms) in the catalog (IGDB) whose name matches <see cref="Search"/>, to prefill the console form.</summary>
/// <exception cref="Services.CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
public record SearchCatalogConsolesQuery : IQuery<IReadOnlyList<CatalogConsoleDto>>
{
    /// <summary>The (part of the) name to search for.</summary>
    public required string Search { get; init; }
}
