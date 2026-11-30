using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.SearchCatalogConsoles;

public sealed class SearchCatalogConsolesQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<SearchCatalogConsolesQuery, IReadOnlyList<SearchCatalogConsolesQueryReply>>
{
    public async Task<IReadOnlyList<SearchCatalogConsolesQueryReply>> HandleAsync(SearchCatalogConsolesQuery query,
        CancellationToken cancellationToken) =>
        (await catalog.SearchConsolesAsync(query.Search, cancellationToken)).Select(ToReply).ToList();

    private static SearchCatalogConsolesQueryReply ToReply(CatalogConsoleDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Abbreviation = source.Abbreviation,
        AlternativeName = source.AlternativeName,
        Manufacturer = source.Manufacturer,
        ReleaseDate = source.ReleaseDate,
        LogoUrl = source.LogoUrl,
        ThumbnailUrl = source.ThumbnailUrl,
        Versions = source.Versions.Select(ToVersionReply).ToList()
    };

    private static SearchCatalogConsolesQueryReply.VersionReply ToVersionReply(CatalogConsoleVersionDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        ReleaseDate = source.ReleaseDate,
        LogoUrl = source.LogoUrl,
        ThumbnailUrl = source.ThumbnailUrl
    };
}
