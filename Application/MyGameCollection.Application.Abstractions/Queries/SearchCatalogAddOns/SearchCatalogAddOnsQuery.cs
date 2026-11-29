using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;

/// <summary>Add-ons (DLC, expansions, packs) in the catalog (IGDB) of any game whose title matches <see cref="Search"/>.</summary>
/// <exception cref="Services.CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
public record SearchCatalogAddOnsQuery : IQuery<IReadOnlyList<CatalogAddOnDto>>
{
    /// <summary>The (part of the) title to search for.</summary>
    public required string Search { get; init; }
}
