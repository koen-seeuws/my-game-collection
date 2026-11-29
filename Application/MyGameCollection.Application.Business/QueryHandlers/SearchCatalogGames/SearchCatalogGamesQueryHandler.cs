using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.SearchCatalogGames;

public sealed class SearchCatalogGamesQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<SearchCatalogGamesQuery, IReadOnlyList<CatalogGameDto>>
{
    public Task<IReadOnlyList<CatalogGameDto>> HandleAsync(SearchCatalogGamesQuery query, CancellationToken cancellationToken) =>
        catalog.SearchGamesAsync(query.Search, cancellationToken);
}
