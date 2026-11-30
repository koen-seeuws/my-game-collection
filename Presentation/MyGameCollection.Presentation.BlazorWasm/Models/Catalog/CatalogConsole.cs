namespace MyGameCollection.Presentation.BlazorWasm.Models.Catalog;

/// <summary>A console (platform) in the catalog (IGDB), as the console form uses it, found by searching or by a barcode.</summary>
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
}

/// <summary>A model or revision of a catalog console.</summary>
public sealed record CatalogConsoleVersion
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
