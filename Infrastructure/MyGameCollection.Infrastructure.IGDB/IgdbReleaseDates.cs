using MyGameCollection.Application.Abstractions.Services.GameCatalog;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Infrastructure.IGDB;

/// <summary>When games and platform versions came out, from IGDB's release dates.</summary>
internal static class IgdbReleaseDates
{
    /// <summary>The release date fields to ask for of <paramref name="path"/> (e.g. "release_dates").</summary>
    public static string Fields(string path) =>
        string.Join(", ", new[] { "date", "date_format", "category", "y", "m" }.Select(field => $"{path}.{field}"));

    /// <summary>
    /// When the game first came out (in any region or on any platform), as precisely as IGDB knows it.
    /// Falls back to the year of first_release_date, which has no precision of its own.
    /// </summary>
    public static ReleaseDate? First(IgdbGame game) =>
        First(game.ReleaseDates)
        ?? (game.FirstReleaseDate is { } seconds ? new ReleaseDate(DateTimeOffset.FromUnixTimeSeconds(seconds).Year) : null);

    /// <summary>When the game came out on the platform <paramref name="platformId"/>, per region, as precisely as known.</summary>
    public static IReadOnlyList<CatalogReleaseDto> OnPlatform(IgdbGame game, long platformId) =>
        (game.ReleaseDates ?? [])
            .Where(release => release.Platform == platformId)
            .Select(release => (region: IgdbGameDetails.Region(release.ReleaseRegion), date: ToReleaseDate(release)))
            .Where(release => release.date is { Problem: null })
            .Select(release => new CatalogReleaseDto { Region = release.region, ReleaseDate = release.date!.Value })
            .ToList();

    /// <summary>When a platform version first came out in any region (regions often differ).</summary>
    public static ReleaseDate? First(IgdbPlatformVersion version) => First(version.ReleaseDates);

    private static ReleaseDate? First(IReadOnlyList<IgdbReleaseDate>? releases) =>
        (releases ?? [])
            .Select(ToReleaseDate)
            .Where(date => date?.Problem is null)
            .Min();

    /// <summary>
    /// A release as precisely as IGDB knows it. Its format (the older category field uses the same values):
    /// 0 = year, month and day; 1 = year and month; 2 = year; 3-6 = a quarter of the year; 7 = to be decided.
    /// </summary>
    private static ReleaseDate? ToReleaseDate(IgdbReleaseDate release)
    {
        if (release.Date is not { } seconds)
            return null;

        var date = DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;
        var year = release.Year ?? date.Year;

        return (release.DateFormat ?? release.Category) switch
        {
            0 => new ReleaseDate(date.Year, date.Month, date.Day),
            1 => new ReleaseDate(year, release.Month ?? date.Month),
            >= 2 and <= 6 => new ReleaseDate(year),
            7 => null,
            // Unknown precision: only trust the year.
            _ => new ReleaseDate(year)
        };
    }
}
