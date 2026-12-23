using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB;

/// <summary>Turns IGDB's games into catalog games.</summary>
internal static class IgdbGames
{
    /// <summary>What the game search and lookup ask for of a game.</summary>
    public static readonly string Fields =
        $"name, first_release_date, {IgdbReleaseDates.Fields("release_dates")}, cover.image_id, platforms.name, platforms.abbreviation, genres.name, " +
        $"{IgdbPlayerModes.Fields}, {IgdbCompanies.Fields}, {IgdbGameDetails.Fields}";

    public static CatalogGameDto ToCatalogGame(IgdbGame game) => new CatalogGameDto
    {
        Id = game.Id,
        Name = game.Name!,
        ReleaseDate = IgdbReleaseDates.First(game),
        CoverUrl = IgdbClient.ImageUrl(game.Cover?.ImageId, "t_cover_small"),
        ThumbnailUrl = IgdbClient.ImageUrl(game.Cover?.ImageId, "t_cover_big"),
        Platforms = (game.Platforms ?? [])
            .Where(p => !string.IsNullOrWhiteSpace(p.Name))
            .Select(p =>
            {
                var players = IgdbPlayerModes.ForPlatform(game, p.Id);
                return new CatalogPlatformDto
                {
                    Id = p.Id,
                    Name = p.Name!,
                    Abbreviation = p.Abbreviation,
                    Players = players.Players,
                    PlayerCountsFromOtherPlatforms = players.CountsFromOtherPlatforms,
                    Releases = IgdbReleaseDates.OnPlatform(game, p.Id)
                };
            })
            .ToList(),
        Players = IgdbPlayerModes.ForGame(game),
        Genres = (game.Genres ?? [])
            .Select(g => g.Name?.Trim())
            .Where(name => !string.IsNullOrEmpty(name))
            .Select(name => name!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList(),
        Developers = IgdbCompanies.Developers(game),
        Publishers = IgdbCompanies.Publishers(game),
        Series = IgdbGameDetails.Series(game),
        Type = IgdbGameDetails.Type(game),
        AgeRatings = IgdbGameDetails.AgeRatings(game)
    };
}
