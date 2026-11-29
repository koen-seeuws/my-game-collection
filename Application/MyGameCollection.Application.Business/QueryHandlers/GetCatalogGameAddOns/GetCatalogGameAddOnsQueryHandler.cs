using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.GetCatalogGameAddOns;

public sealed class GetCatalogGameAddOnsQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogGameAddOnsQuery, IReadOnlyList<CatalogAddOnDto>>
{
    public Task<IReadOnlyList<CatalogAddOnDto>> HandleAsync(GetCatalogGameAddOnsQuery query, CancellationToken cancellationToken) =>
        catalog.GetGameAddOnsAsync(query.CatalogId, cancellationToken);
}
