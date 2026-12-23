using Microsoft.Extensions.Options;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB.QueryHandlers.SearchCatalogGames;

internal sealed class SearchCatalogGamesQueryHandler(IgdbClient igdb, IOptions<IgdbOptions> options)
    : IQueryHandler<SearchCatalogGamesQuery, IReadOnlyList<SearchCatalogGamesQueryReply>>
{
    public async Task<IReadOnlyList<SearchCatalogGamesQueryReply>> HandleAsync(SearchCatalogGamesQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Search))
            return [];

        // version_parent = null leaves out editions (GOTY, Deluxe...) that would otherwise crowd the results, and
        // add-ons are added to their game instead.
        var games = await igdb.QueryAsync<IgdbGame>("games",
            $"search {IgdbClient.Quote(query.Search.Trim())}; fields {IgdbGames.Fields}; " +
            $"where version_parent = null & game_type != {IgdbGameDetails.AddOnTypeIds}; " +
            $"limit {options.Value.SearchLimit};", cancellationToken);

        return games
            .Where(game => !string.IsNullOrWhiteSpace(game.Name))
            .Select(IgdbGames.ToCatalogGame)
            .Select(ToReply)
            .ToList();
    }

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
