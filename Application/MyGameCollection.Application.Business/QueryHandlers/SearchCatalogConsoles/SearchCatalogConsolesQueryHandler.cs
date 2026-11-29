using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.SearchCatalogConsoles;

public sealed class SearchCatalogConsolesQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<SearchCatalogConsolesQuery, IReadOnlyList<CatalogConsoleDto>>
{
    public Task<IReadOnlyList<CatalogConsoleDto>> HandleAsync(SearchCatalogConsolesQuery query, CancellationToken cancellationToken) =>
        catalog.SearchConsolesAsync(query.Search, cancellationToken);
}
