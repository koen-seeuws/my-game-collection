using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Infrastructure.IGDB;

/// <summary>Turns IGDB's platforms into catalog consoles.</summary>
internal static class IgdbConsoles
{
    /// <summary>What the console search and lookup ask for of a platform.</summary>
    public static readonly string Fields =
        "name, abbreviation, alternative_name, platform_logo.image_id, " +
        "versions.name, versions.platform_logo.image_id, " +
        "versions.companies.manufacturer, versions.companies.company.name, " +
        IgdbReleaseDates.Fields("versions.platform_version_release_dates");

    public static CatalogConsoleDto ToCatalogConsole(IgdbPlatform platform)
    {
        var versions = platform.Versions ?? [];
        return new CatalogConsoleDto
        {
            Id = platform.Id,
            Name = platform.Name!,
            Abbreviation = platform.Abbreviation,
            AlternativeName = platform.AlternativeName,
            Manufacturer = versions
                .SelectMany(v => v.Companies ?? [])
                .Where(c => c.Manufacturer && !string.IsNullOrWhiteSpace(c.Company?.Name))
                .Select(c => c.Company!.Name)
                .FirstOrDefault(),
            // The earliest release of any of the platform's versions (models / revisions).
            ReleaseDate = versions.Select(IgdbReleaseDates.First).Min(),
            LogoUrl = IgdbClient.ImageUrl(platform.PlatformLogo?.ImageId, "t_thumb"),
            ThumbnailUrl = IgdbClient.ImageUrl(platform.PlatformLogo?.ImageId, "t_logo_med"),
            Versions = versions
                .Where(v => !string.IsNullOrWhiteSpace(v.Name))
                .Select(v => new CatalogConsoleVersionDto
                {
                    Id = v.Id,
                    Name = v.Name!,
                    ReleaseDate = IgdbReleaseDates.First(v),
                    // Not t_thumb: that square crop cuts off wide pictures and logos.
                    LogoUrl = IgdbClient.ImageUrl(v.PlatformLogo?.ImageId, "t_logo_med"),
                    ThumbnailUrl = IgdbClient.ImageUrl(v.PlatformLogo?.ImageId, "t_logo_med")
                })
                // Oldest first; versions without a known release date go last.
                .OrderBy(v => v.ReleaseDate is null)
                .ThenBy(v => v.ReleaseDate)
                .ThenBy(v => v.Name, StringComparer.OrdinalIgnoreCase)
                .ToList()
        };
    }
}
