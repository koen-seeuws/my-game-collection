using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Application.Business.QueryHandlers.SearchCatalogGames;

public sealed class SearchCatalogGamesQueryHandler(IGameCatalogService catalog)
    : IQueryHandler<SearchCatalogGamesQuery, IReadOnlyList<SearchCatalogGamesQueryReply>>
{
    public async Task<IReadOnlyList<SearchCatalogGamesQueryReply>> HandleAsync(SearchCatalogGamesQuery query,
        CancellationToken cancellationToken) =>
        (await catalog.SearchGamesAsync(query.Search, cancellationToken)).Select(ToReply).ToList();

    private static SearchCatalogGamesQueryReply ToReply(CatalogGameDto source) => new()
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

    private static SearchCatalogGamesQueryReply.PlatformReply ToPlatformReply(CatalogPlatformDto source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Abbreviation = source.Abbreviation,
        Players = source.Players,
        PlayerCountsFromOtherPlatforms = source.PlayerCountsFromOtherPlatforms,
        Releases = source.Releases.Select(ToReleaseReply).ToList()
    };

    private static SearchCatalogGamesQueryReply.ReleaseReply ToReleaseReply(CatalogReleaseDto source) => new()
    {
        Region = source.Region,
        ReleaseDate = source.ReleaseDate
    };

    private static SearchCatalogGamesQueryReply.AgeRatingReply ToAgeRatingReply(CatalogAgeRatingDto source) => new()
    {
        Organization = source.Organization,
        Rating = source.Rating
    };
}
