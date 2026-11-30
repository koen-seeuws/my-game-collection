using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.GetCatalogGameEditions;

public sealed class GetCatalogGameEditionsQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogGameEditionsQuery, IReadOnlyList<GetCatalogGameEditionsQueryReply>>
{
    public async Task<IReadOnlyList<GetCatalogGameEditionsQueryReply>> HandleAsync(GetCatalogGameEditionsQuery query, CancellationToken cancellationToken) =>
        (await catalog.GetGameEditionsAsync(query.CatalogId, cancellationToken)).Select(ToReply).ToList();

    private static GetCatalogGameEditionsQueryReply ToReply(CatalogGameEditionDto source) => new()
    {
        Id = source.Id,
        Edition = source.Edition,
        ReleaseDate = source.ReleaseDate,
        CoverUrl = source.CoverUrl,
        ThumbnailUrl = source.ThumbnailUrl
    };
}
