namespace MyGameCollection.Presentation.BlazorWasm.Models.Catalog;

/// <summary>A console (platform) in the catalog (IGDB), as the console form uses it, found by searching, by its id or by a barcode.</summary>
public sealed record CatalogConsole
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Abbreviation { get; init; }
    public string? AlternativeName { get; init; }
    public string? Manufacturer { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
    public IReadOnlyList<CatalogConsoleVersion> Versions { get; init; } = [];

    /// <summary>
    /// The model / revision text for one of the versions of this console, which the collection calls
    /// <paramref name="consoleName"/>: "PlayStation 5 Pro" becomes "Pro". Empty for IGDB's generic "Initial version".
    /// </summary>
    public string? ModelNameOf(CatalogConsoleVersion version, string? consoleName)
    {
        if (version.IsInitial)
            return null;

        foreach (var prefix in new[] { consoleName, Name })
        {
            if (!string.IsNullOrWhiteSpace(prefix)
                && version.Name.Length > prefix.Length
                && version.Name.StartsWith(prefix + " ", StringComparison.OrdinalIgnoreCase))
            {
                // "Super Nintendo (original European version)" becomes "original European version".
                var rest = version.Name[(prefix.Length + 1)..].Trim();
                return rest is ['(', .., ')'] ? rest[1..^1].Trim() : rest;
            }
        }

        return version.Name;
    }

    /// <summary>
    /// The version a console in the collection is, going by its model / revision text: the only version there is,
    /// the one with that text, or the initial version when there is no text. Empty when it can't be told.
    /// </summary>
    public CatalogConsoleVersion? FindVersion(string? model, string? consoleName) =>
        Versions is [var only] ? only
        : string.IsNullOrWhiteSpace(model) ? Versions.FirstOrDefault(version => version.IsInitial)
        : Versions.FirstOrDefault(version =>
            string.Equals(ModelNameOf(version, consoleName), model.Trim(), StringComparison.OrdinalIgnoreCase));
}

/// <summary>A model or revision of a catalog console.</summary>
public sealed record CatalogConsoleVersion
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }

    /// <summary>IGDB's generic "Initial version", which says nothing about the model.</summary>
    public bool IsInitial => Name.Equals("Initial version", StringComparison.OrdinalIgnoreCase);
}
