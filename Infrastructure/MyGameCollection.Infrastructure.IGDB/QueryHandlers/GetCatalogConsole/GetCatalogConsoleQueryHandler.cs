using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.GetCatalogConsole;

internal sealed class GetCatalogConsoleQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogConsoleQuery, GetCatalogConsoleQueryReply?>
{
    public async Task<GetCatalogConsoleQueryReply?> HandleAsync(GetCatalogConsoleQuery query, CancellationToken cancellationToken) =>
        await catalog.GetConsoleAsync(query.CatalogId, cancellationToken) is { } console ? ToReply(console) : null;

    private static GetCatalogConsoleQueryReply ToReply(CatalogConsoleDto source) => new()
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

    private static GetCatalogConsoleQueryReply.VersionReply ToVersionReply(CatalogConsoleVersionDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        ReleaseDate = source.ReleaseDate,
        LogoUrl = source.LogoUrl,
        ThumbnailUrl = source.ThumbnailUrl
    };
}
