using Microsoft.Extensions.Options;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.SearchCatalogConsoles;

internal sealed class SearchCatalogConsolesQueryHandler(IgdbClient igdb, IOptions<IgdbOptions> options)
    : IQueryHandler<SearchCatalogConsolesQuery, IReadOnlyList<SearchCatalogConsolesQueryReply>>
{
    public async Task<IReadOnlyList<SearchCatalogConsolesQueryReply>> HandleAsync(SearchCatalogConsolesQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Search))
            return [];

        var platforms = await igdb.QueryAsync<IgdbPlatform>("platforms",
            $"search {IgdbClient.Quote(query.Search.Trim())}; fields {IgdbConsoles.Fields}; limit {options.Value.SearchLimit};",
            cancellationToken);
        var manufacturers = await IgdbManufacturers.FindAsync(igdb, platforms, cancellationToken);

        return platforms
            .Where(platform => !string.IsNullOrWhiteSpace(platform.Name))
            .Select(platform => IgdbConsoles.ToCatalogConsole(platform, manufacturers.GetValueOrDefault(platform.Id)))
            .Select(ToReply)
            .ToList();
    }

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
