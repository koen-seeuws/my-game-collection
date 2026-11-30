using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.SearchCatalogAddOns;

public sealed class SearchCatalogAddOnsQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<SearchCatalogAddOnsQuery, IReadOnlyList<SearchCatalogAddOnsQueryReply>>
{
    public async Task<IReadOnlyList<SearchCatalogAddOnsQueryReply>> HandleAsync(SearchCatalogAddOnsQuery query, CancellationToken cancellationToken) =>
        (await catalog.SearchAddOnsAsync(query.Search, cancellationToken)).Select(ToReply).ToList();

    private static SearchCatalogAddOnsQueryReply ToReply(CatalogAddOnDto source) => new()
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
