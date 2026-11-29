using MyGameCollection.Application.Abstractions.Queries.FindConsoleByBarcode;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGame;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;
using MyGameCollection.Application.Abstractions.Queries.GetGameCatalogDetails;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Catalog;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Presentation.Contracts.Games;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns what the catalog (IGDB) queries reply into responses; each query has its own reply types.</summary>
internal static class CatalogMappings
{
    public static SearchCatalogGamesResponse ToResponse(this SearchCatalogGamesQueryReply game) => new()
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

    public static SearchCatalogGamesResponse.PlatformResponse ToResponse(this SearchCatalogGamesQueryReply.PlatformReply platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players?.ToDto(),
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(x => x.ToResponse()).ToList()
    };

    public static SearchCatalogGamesResponse.ReleaseResponse ToResponse(this SearchCatalogGamesQueryReply.ReleaseReply release) => new()
    {
        Region = release.Region?.Map<Region>(),
        ReleaseDate = release.ReleaseDate.ToDto()
    };

    public static SearchCatalogGamesResponse.AgeRatingResponse ToResponse(this SearchCatalogGamesQueryReply.AgeRatingReply rating) => new()
    {
        Organization = rating.Organization,
        Rating = rating.Rating
    };

    public static GetCatalogGameResponse ToResponse(this GetCatalogGameQueryReply game) => new()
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

    public static GetCatalogGameResponse.PlatformResponse ToResponse(this GetCatalogGameQueryReply.PlatformReply platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players?.ToDto(),
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(x => x.ToResponse()).ToList()
    };

    public static GetCatalogGameResponse.ReleaseResponse ToResponse(this GetCatalogGameQueryReply.ReleaseReply release) => new()
    {
        Region = release.Region?.Map<Region>(),
        ReleaseDate = release.ReleaseDate.ToDto()
    };

    public static GetCatalogGameResponse.AgeRatingResponse ToResponse(this GetCatalogGameQueryReply.AgeRatingReply rating) => new()
    {
        Organization = rating.Organization,
        Rating = rating.Rating
    };

    public static FindGameByBarcodeResponse.GameResponse ToResponse(this FindGameByBarcodeQueryReply.GameReply game) => new()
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

    public static FindGameByBarcodeResponse.PlatformResponse ToResponse(this FindGameByBarcodeQueryReply.PlatformReply platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players?.ToDto(),
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(x => x.ToResponse()).ToList()
    };

    public static FindGameByBarcodeResponse.ReleaseResponse ToResponse(this FindGameByBarcodeQueryReply.ReleaseReply release) => new()
    {
        Region = release.Region?.Map<Region>(),
        ReleaseDate = release.ReleaseDate.ToDto()
    };

    public static FindGameByBarcodeResponse.AgeRatingResponse ToResponse(this FindGameByBarcodeQueryReply.AgeRatingReply rating) => new()
    {
        Organization = rating.Organization,
        Rating = rating.Rating
    };

    public static SearchCatalogConsolesResponse ToResponse(this SearchCatalogConsolesQueryReply console) => new()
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

    public static SearchCatalogConsolesResponse.VersionResponse ToResponse(this SearchCatalogConsolesQueryReply.VersionReply version) => new()
    {
        Id = version.Id,
        Name = version.Name,
        ReleaseDate = version.ReleaseDate?.ToDto(),
        LogoUrl = version.LogoUrl,
        ThumbnailUrl = version.ThumbnailUrl
    };

    public static GetCatalogConsoleResponse ToResponse(this GetCatalogConsoleQueryReply console) => new()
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

    public static GetCatalogConsoleResponse.VersionResponse ToResponse(this GetCatalogConsoleQueryReply.VersionReply version) => new()
    {
        Id = version.Id,
        Name = version.Name,
        ReleaseDate = version.ReleaseDate?.ToDto(),
        LogoUrl = version.LogoUrl,
        ThumbnailUrl = version.ThumbnailUrl
    };

    public static FindConsoleByBarcodeResponse ToResponse(this FindConsoleByBarcodeQueryReply console) => new()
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

    public static FindConsoleByBarcodeResponse.VersionResponse ToResponse(this FindConsoleByBarcodeQueryReply.VersionReply version) => new()
    {
        Id = version.Id,
        Name = version.Name,
        ReleaseDate = version.ReleaseDate?.ToDto(),
        LogoUrl = version.LogoUrl,
        ThumbnailUrl = version.ThumbnailUrl
    };

    public static GetCatalogGameAddOnsResponse ToResponse(this GetCatalogGameAddOnsQueryReply addOn) => new()
    {
        Id = addOn.Id,
        Name = addOn.Name,
        Type = addOn.Type.Map<AddOnType>(),
        GameName = addOn.GameName,
        ReleaseDate = addOn.ReleaseDate?.ToDto(),
        CoverUrl = addOn.CoverUrl,
        ThumbnailUrl = addOn.ThumbnailUrl
    };

    public static SearchCatalogAddOnsResponse ToResponse(this SearchCatalogAddOnsQueryReply addOn) => new()
    {
        Id = addOn.Id,
        Name = addOn.Name,
        Type = addOn.Type.Map<AddOnType>(),
        GameName = addOn.GameName,
        ReleaseDate = addOn.ReleaseDate?.ToDto(),
        CoverUrl = addOn.CoverUrl,
        ThumbnailUrl = addOn.ThumbnailUrl
    };

    public static GetCatalogGameEditionsResponse ToResponse(this GetCatalogGameEditionsQueryReply edition) => new()
    {
        Id = edition.Id,
        Edition = edition.Edition,
        ReleaseDate = edition.ReleaseDate?.ToDto(),
        CoverUrl = edition.CoverUrl,
        ThumbnailUrl = edition.ThumbnailUrl
    };

    public static GetGameCatalogDetailsResponse ToResponse(this GetGameCatalogDetailsQueryReply details) => new()
    {
        Summary = details.Summary,
        Rating = details.Rating,
        RatingCount = details.RatingCount,
        TimeToBeat = details.TimeToBeat?.ToResponse(),
        Screenshots = details.Screenshots.Select(x => x.ToResponse()).ToList(),
        CatalogUrl = details.CatalogUrl
    };

    public static GetGameCatalogDetailsResponse.TimeToBeatResponse ToResponse(this GetGameCatalogDetailsQueryReply.TimeToBeatReply timeToBeat) => new()
    {
        Rushed = timeToBeat.Rushed,
        Normal = timeToBeat.Normal,
        Completionist = timeToBeat.Completionist,
        Count = timeToBeat.Count
    };

    public static GetGameCatalogDetailsResponse.ScreenshotResponse ToResponse(this GetGameCatalogDetailsQueryReply.ScreenshotReply screenshot) => new()
    {
        ThumbnailUrl = screenshot.ThumbnailUrl,
        Url = screenshot.Url
    };
}
