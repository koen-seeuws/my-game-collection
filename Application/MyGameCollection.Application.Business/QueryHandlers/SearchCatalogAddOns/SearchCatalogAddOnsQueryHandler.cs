using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.SearchCatalogAddOns;

public sealed class SearchCatalogAddOnsQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<SearchCatalogAddOnsQuery, IReadOnlyList<CatalogAddOnDto>>
{
    public Task<IReadOnlyList<CatalogAddOnDto>> HandleAsync(SearchCatalogAddOnsQuery query, CancellationToken cancellationToken) =>
        catalog.SearchAddOnsAsync(query.Search, cancellationToken);
}
