using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.GetCatalogGameEditions;

public sealed class GetCatalogGameEditionsQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogGameEditionsQuery, IReadOnlyList<CatalogGameEditionDto>>
{
    public Task<IReadOnlyList<CatalogGameEditionDto>> HandleAsync(GetCatalogGameEditionsQuery query, CancellationToken cancellationToken) =>
        catalog.GetGameEditionsAsync(query.CatalogId, cancellationToken);
}
