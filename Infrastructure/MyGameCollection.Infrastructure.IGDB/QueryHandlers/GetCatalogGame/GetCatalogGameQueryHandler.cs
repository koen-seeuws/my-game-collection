using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGame;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.GetCatalogGame;

internal sealed class GetCatalogGameQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<GetCatalogGameQuery, GetCatalogGameQueryReply?>
{
    public async Task<GetCatalogGameQueryReply?> HandleAsync(GetCatalogGameQuery query, CancellationToken cancellationToken) =>
        await catalog.GetGameAsync(query.CatalogId, cancellationToken) is { } game ? ToReply(game) : null;

    private static GetCatalogGameQueryReply ToReply(CatalogGameDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        ReleaseDate = source.ReleaseDate,
        CoverUrl = source.CoverUrl,
        ThumbnailUrl = source.ThumbnailUrl,
        Platforms = source.Platforms.Select(ToPlatformReply).ToList(),
        Genres = source.Genres,
        Developers = source.Developers,
        Publishers = source.Publishers,
        Series = source.Series,
        Type = source.Type,
        AgeRatings = source.AgeRatings.Select(ToAgeRatingReply).ToList(),
        Players = source.Players
    };

    private static GetCatalogGameQueryReply.PlatformReply ToPlatformReply(CatalogPlatformDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Abbreviation = source.Abbreviation,
        Players = source.Players,
        PlayerCountsFromOtherPlatforms = source.PlayerCountsFromOtherPlatforms,
        Releases = source.Releases.Select(ToReleaseReply).ToList()
    };

    private static GetCatalogGameQueryReply.ReleaseReply ToReleaseReply(CatalogReleaseDto source) => new()
    {
        Region = source.Region,
        ReleaseDate = source.ReleaseDate
    };

    private static GetCatalogGameQueryReply.AgeRatingReply ToAgeRatingReply(CatalogAgeRatingDto source) => new()
    {
        Organization = source.Organization,
        Rating = source.Rating
    };
}
