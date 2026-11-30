using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.GetCatalogGameAddOns;

public sealed class GetCatalogGameAddOnsQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogGameAddOnsQuery, IReadOnlyList<GetCatalogGameAddOnsQueryReply>>
{
    public async Task<IReadOnlyList<GetCatalogGameAddOnsQueryReply>> HandleAsync(GetCatalogGameAddOnsQuery query, CancellationToken cancellationToken) =>
        (await catalog.GetGameAddOnsAsync(query.CatalogId, cancellationToken)).Select(ToReply).ToList();

    private static GetCatalogGameAddOnsQueryReply ToReply(CatalogAddOnDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Type = source.Type,
        GameName = source.GameName,
        ReleaseDate = source.ReleaseDate,
        CoverUrl = source.CoverUrl,
        ThumbnailUrl = source.ThumbnailUrl
    };
}
