using System.Globalization;
using MyGameCollection.Application.Abstractions.Services;

namespace MyGameCollection.Infrastructure.IGDB;

/// <summary>Who made a console, from the companies of IGDB's platform versions.</summary>
/// <remarks>
/// Many platform versions are linked to a junk company, named after the id of the company that was meant: IGDB says the
/// Switch Lite is made by "70", and company 70 is Nintendo. That company can be a junk one too ("12385" is "128", which
/// is Microsoft), or no longer exist.
/// </remarks>
internal static class IgdbManufacturers
{
    /// <summary>The fields to ask for on the platforms endpoint.</summary>
    public const string Fields = "versions.companies.manufacturer, versions.companies.company.name";

    /// <summary>How many times to look up the company behind a number. IGDB's consoles need two at most.</summary>
    private const int MaxLookups = 3;

    /// <summary>
    /// The manufacturer's name by platform id. Platforms are left out when IGDB does not say who made them, or only
    /// gives a number that leads nowhere. Asks IGDB for more only when there is a number to look up.
    /// </summary>
    public static async Task<IReadOnlyDictionary<long, string>> FindAsync(IgdbClient igdb, IEnumerable<IgdbPlatform> platforms,
        CancellationToken ct)
    {
        var manufacturers = new Dictionary<long, string>();
        foreach (var platform in platforms)
            if (FirstManufacturer(platform) is { } name)
                manufacturers[platform.Id] = name;

        try
        {
            for (var lookup = 0; lookup < MaxLookups && manufacturers.Values.Any(IsCompanyId); lookup++)
                await ReplaceIdsAsync(igdb, manufacturers, ct);
        }
        catch (CatalogUnavailableException)
        {
            // The consoles themselves were found: better to show them without a manufacturer than not at all.
        }

        return manufacturers.Where(m => !IsCompanyId(m.Value)).ToDictionary();
    }

    /// <summary>
    /// Only the first: when it leads nowhere, the next one can be a company that made a single odd version, like Sharp's
    /// television with a built-in NES.
    /// </summary>
    private static string? FirstManufacturer(IgdbPlatform platform) =>
        (platform.Versions ?? [])
            .SelectMany(v => v.Companies ?? [])
            .Where(c => c.Manufacturer)
            .Select(c => c.Company?.Name?.Trim())
            .FirstOrDefault(name => !string.IsNullOrEmpty(name));

    private static bool IsCompanyId(string name) => name.All(char.IsAsciiDigit);

    /// <summary>Replaces every number by the name of the company with that id, or drops it when there is none.</summary>
    private static async Task ReplaceIdsAsync(IgdbClient igdb, Dictionary<long, string> manufacturers, CancellationToken ct)
    {
        var ids = manufacturers.Values.Where(IsCompanyId).Distinct().ToList();
        var companies = await igdb.QueryAsync<IgdbCompany>("companies",
            $"fields name; where id = ({string.Join(",", ids)}); limit {ids.Count};", ct);
        var names = companies.ToDictionary(c => c.Id.ToString(CultureInfo.InvariantCulture), c => c.Name?.Trim());

        foreach (var (platformId, id) in manufacturers.Where(m => IsCompanyId(m.Value)).ToList())
        {
            if (names.GetValueOrDefault(id) is { Length: > 0 } name)
                manufacturers[platformId] = name;
            else
                manufacturers.Remove(platformId);
        }
    }
}
