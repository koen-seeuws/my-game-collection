namespace MyGameCollection.Presentation.BlazorWasm.Models.Catalog;

/// <summary>
/// Turns what each catalog endpoint replies into the model the forms work with: every endpoint has its own response
/// type, while a form treats a game found by searching, by its id or by a barcode the same.
/// </summary>
public static class CatalogMappings
{
    public static CatalogGame ToModel(this SearchCatalogGamesResponse game) => new()
    {
        Id = game.Id,
        Name = game.Name,
        ReleaseDate = game.ReleaseDate,
        CoverUrl = game.CoverUrl,
        ThumbnailUrl = game.ThumbnailUrl,
        Platforms = game.Platforms.Select(ToModel).ToList(),
        Genres = game.Genres,
        Developers = game.Developers,
        Publishers = game.Publishers,
        Series = game.Series,
        Type = game.Type,
        AgeRatings = game.AgeRatings.Select(rating => new CatalogAgeRating(rating.Organization, rating.Rating)).ToList(),
        Players = game.Players
    };

    private static CatalogPlatform ToModel(SearchCatalogGamesResponse.PlatformResponse platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players,
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(release => new CatalogRelease(release.Region, release.ReleaseDate)).ToList()
    };

    public static CatalogGame ToModel(this GetCatalogGameResponse game) => new()
    {
        Id = game.Id,
        Name = game.Name,
        ReleaseDate = game.ReleaseDate,
        CoverUrl = game.CoverUrl,
        ThumbnailUrl = game.ThumbnailUrl,
        Platforms = game.Platforms.Select(ToModel).ToList(),
        Genres = game.Genres,
        Developers = game.Developers,
        Publishers = game.Publishers,
        Series = game.Series,
        Type = game.Type,
        AgeRatings = game.AgeRatings.Select(rating => new CatalogAgeRating(rating.Organization, rating.Rating)).ToList(),
        Players = game.Players
    };

    private static CatalogPlatform ToModel(GetCatalogGameResponse.PlatformResponse platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players,
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(release => new CatalogRelease(release.Region, release.ReleaseDate)).ToList()
    };

    public static CatalogGame ToModel(this FindGameByBarcodeResponse.GameResponse game) => new()
    {
        Id = game.Id,
        Name = game.Name,
        ReleaseDate = game.ReleaseDate,
        CoverUrl = game.CoverUrl,
        ThumbnailUrl = game.ThumbnailUrl,
        Platforms = game.Platforms.Select(ToModel).ToList(),
        Genres = game.Genres,
        Developers = game.Developers,
        Publishers = game.Publishers,
        Series = game.Series,
        Type = game.Type,
        AgeRatings = game.AgeRatings.Select(rating => new CatalogAgeRating(rating.Organization, rating.Rating)).ToList(),
        Players = game.Players
    };

    private static CatalogPlatform ToModel(FindGameByBarcodeResponse.PlatformResponse platform) => new()
    {
        Id = platform.Id,
        Name = platform.Name,
        Abbreviation = platform.Abbreviation,
        Players = platform.Players,
        PlayerCountsFromOtherPlatforms = platform.PlayerCountsFromOtherPlatforms,
        Releases = platform.Releases.Select(release => new CatalogRelease(release.Region, release.ReleaseDate)).ToList()
    };

    public static CatalogConsole ToModel(this SearchCatalogConsolesResponse console) => new()
    {
        Id = console.Id,
        Name = console.Name,
        Abbreviation = console.Abbreviation,
        AlternativeName = console.AlternativeName,
        Manufacturer = console.Manufacturer,
        ReleaseDate = console.ReleaseDate,
        LogoUrl = console.LogoUrl,
        ThumbnailUrl = console.ThumbnailUrl,
        Versions = console.Versions.Select(version => new CatalogConsoleVersion
        {
            Id = version.Id,
            Name = version.Name,
            ReleaseDate = version.ReleaseDate,
            LogoUrl = version.LogoUrl,
            ThumbnailUrl = version.ThumbnailUrl
        }).ToList()
    };

    public static CatalogConsole ToModel(this GetCatalogConsoleResponse console) => new()
    {
        Id = console.Id,
        Name = console.Name,
        Abbreviation = console.Abbreviation,
        AlternativeName = console.AlternativeName,
        Manufacturer = console.Manufacturer,
        ReleaseDate = console.ReleaseDate,
        LogoUrl = console.LogoUrl,
        ThumbnailUrl = console.ThumbnailUrl,
        Versions = console.Versions.Select(version => new CatalogConsoleVersion
        {
            Id = version.Id,
            Name = version.Name,
            ReleaseDate = version.ReleaseDate,
            LogoUrl = version.LogoUrl,
            ThumbnailUrl = version.ThumbnailUrl
        }).ToList()
    };

    public static CatalogConsole ToModel(this FindConsoleByBarcodeResponse console) => new()
    {
        Id = console.Id,
        Name = console.Name,
        Abbreviation = console.Abbreviation,
        AlternativeName = console.AlternativeName,
        Manufacturer = console.Manufacturer,
        ReleaseDate = console.ReleaseDate,
        LogoUrl = console.LogoUrl,
        ThumbnailUrl = console.ThumbnailUrl,
        Versions = console.Versions.Select(version => new CatalogConsoleVersion
        {
            Id = version.Id,
            Name = version.Name,
            ReleaseDate = version.ReleaseDate,
            LogoUrl = version.LogoUrl,
            ThumbnailUrl = version.ThumbnailUrl
        }).ToList()
    };

    public static CatalogAddOn ToModel(this SearchCatalogAddOnsResponse addOn) => new()
    {
        Id = addOn.Id,
        Name = addOn.Name,
        Type = addOn.Type,
        GameName = addOn.GameName,
        ReleaseDate = addOn.ReleaseDate,
        CoverUrl = addOn.CoverUrl,
        ThumbnailUrl = addOn.ThumbnailUrl
    };

    public static CatalogAddOn ToModel(this GetCatalogGameAddOnsResponse addOn) => new()
    {
        Id = addOn.Id,
        Name = addOn.Name,
        Type = addOn.Type,
        GameName = addOn.GameName,
        ReleaseDate = addOn.ReleaseDate,
        CoverUrl = addOn.CoverUrl,
        ThumbnailUrl = addOn.ThumbnailUrl
    };
}
