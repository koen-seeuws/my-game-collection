using MyGameCollection.Application.Abstractions.Queries.GetGameCatalogDetails;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Catalog;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns what the catalog (IGDB) knows into responses.</summary>
internal static class CatalogMappings
{
    public static CatalogGameResponse ToResponse(this CatalogGameDto game) => new()
    {
        Id = game.Id,
        Name = game.Name,
        ReleaseDate = game.ReleaseDate?.ToDto(),
        CoverUrl = game.CoverUrl,
        ThumbnailUrl = game.ThumbnailUrl,
        Platforms = game.Platforms.Select(x => x.ToResponse()).ToList(),
        Genres = game.Genres,
        Developers = game.Developers,
        Publishers = game.Publishers,
        Series = game.Series,
        Type = game.Type?.Map<GameType>(),
        AgeRatings = game.AgeRatings.Select(x => x.ToResponse()).ToList(),
        Players = game.Players?.ToDto()
    };

    public static CatalogPlatformResponse ToResponse(this CatalogPlatformDto platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players?.ToDto(),
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(x => x.ToResponse()).ToList()
    };

    public static CatalogReleaseResponse ToResponse(this CatalogReleaseDto release) => new()
    {
        Region = release.Region?.Map<Region>(),
        ReleaseDate = release.ReleaseDate.ToDto()
    };

    public static CatalogAgeRatingResponse ToResponse(this CatalogAgeRatingDto rating) => new()
    {
        Organization = rating.Organization,
        Rating = rating.Rating
    };

    public static CatalogGameEditionResponse ToResponse(this CatalogGameEditionDto edition) => new()
    {
        Id = edition.Id,
        Edition = edition.Edition,
        ReleaseDate = edition.ReleaseDate?.ToDto(),
        CoverUrl = edition.CoverUrl,
        ThumbnailUrl = edition.ThumbnailUrl
    };

    public static CatalogAddOnResponse ToResponse(this CatalogAddOnDto addOn) => new()
    {
        Id = addOn.Id,
        Name = addOn.Name,
        Type = addOn.Type.Map<AddOnType>(),
        GameName = addOn.GameName,
        ReleaseDate = addOn.ReleaseDate?.ToDto(),
        CoverUrl = addOn.CoverUrl,
        ThumbnailUrl = addOn.ThumbnailUrl
    };

    public static CatalogConsoleResponse ToResponse(this CatalogConsoleDto console) => new()
    {
        Id = console.Id,
        Name = console.Name,
        Abbreviation = console.Abbreviation,
        AlternativeName = console.AlternativeName,
        Manufacturer = console.Manufacturer,
        ReleaseDate = console.ReleaseDate?.ToDto(),
        LogoUrl = console.LogoUrl,
        ThumbnailUrl = console.ThumbnailUrl,
        Versions = console.Versions.Select(x => x.ToResponse()).ToList()
    };

    public static CatalogConsoleVersionResponse ToResponse(this CatalogConsoleVersionDto version) => new()
    {
        Id = version.Id,
        Name = version.Name,
        ReleaseDate = version.ReleaseDate?.ToDto(),
        LogoUrl = version.LogoUrl,
        ThumbnailUrl = version.ThumbnailUrl
    };

    public static CatalogGameDetailsResponse ToResponse(this GameCatalogDetailsDto details) => new()
    {
        Summary = details.Summary,
        Rating = details.Rating,
        RatingCount = details.RatingCount,
        TimeToBeat = details.TimeToBeat?.ToResponse(),
        Screenshots = details.Screenshots.Select(x => x.ToResponse()).ToList(),
        CatalogUrl = details.CatalogUrl
    };

    public static TimeToBeatResponse ToResponse(this TimeToBeatDto timeToBeat) => new()
    {
        Rushed = timeToBeat.Rushed,
        Normal = timeToBeat.Normal,
        Completionist = timeToBeat.Completionist,
        Count = timeToBeat.Count
    };

    public static ScreenshotResponse ToResponse(this ScreenshotDto screenshot) => new()
    {
        ThumbnailUrl = screenshot.ThumbnailUrl,
        Url = screenshot.Url
    };
}
