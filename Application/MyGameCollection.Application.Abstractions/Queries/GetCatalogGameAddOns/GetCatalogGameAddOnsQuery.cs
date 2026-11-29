using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;

/// <summary>The add-ons (DLC, expansions, packs) of the catalog (IGDB) game <see cref="CatalogId"/>, oldest first.</summary>
/// <exception cref="Services.CatalogUnavailableException">The catalog is not configured or could not be reached.</exception>
public record GetCatalogGameAddOnsQuery : IQuery<IReadOnlyList<CatalogAddOnDto>>
{
    /// <summary>The catalog (IGDB) id of the game.</summary>
    public required long CatalogId { get; init; }
}
