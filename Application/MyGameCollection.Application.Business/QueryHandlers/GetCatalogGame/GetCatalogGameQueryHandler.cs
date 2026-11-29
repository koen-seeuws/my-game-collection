using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGame;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.GetCatalogGame;

public sealed class GetCatalogGameQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogGameQuery, CatalogGameDto?>
{
    public Task<CatalogGameDto?> HandleAsync(GetCatalogGameQuery query, CancellationToken cancellationToken) =>
        catalog.GetGameAsync(query.CatalogId, cancellationToken);
}
