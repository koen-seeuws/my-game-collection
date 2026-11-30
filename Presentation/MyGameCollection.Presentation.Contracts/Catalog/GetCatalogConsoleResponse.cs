namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>A console (platform) in the catalog (IGDB).</summary>
public record GetCatalogConsoleResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Abbreviation { get; init; }
    public string? AlternativeName { get; init; }
    public string? Manufacturer { get; init; }
    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
    public IReadOnlyList<VersionResponse> Versions { get; init; } = [];

    /// <summary>A model or revision of the console.</summary>
    public record VersionResponse
    {
        public required long Id { get; init; }
        public required string Name { get; init; }
        public ReleaseDateDto? ReleaseDate { get; init; }
        public string? LogoUrl { get; init; }
        public string? ThumbnailUrl { get; init; }
    }
}
