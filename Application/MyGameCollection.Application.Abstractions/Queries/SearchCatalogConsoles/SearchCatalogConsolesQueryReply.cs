using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;

/// <summary>A console (platform) in the catalog (IGDB) whose name matches the search.</summary>
public record SearchCatalogConsolesQueryReply
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public string? Abbreviation { get; init; }
    public string? AlternativeName { get; init; }
    public string? Manufacturer { get; init; }
    public ReleaseDate? ReleaseDate { get; init; }
    public string? LogoUrl { get; init; }
    public string? ThumbnailUrl { get; init; }

    /// <summary>The models and revisions of the console.</summary>
    public IReadOnlyList<VersionReply> Versions { get; init; } = [];


    /// <summary>A model or revision of the console.</summary>
    public record VersionReply
    {
        public required long Id { get; init; }
        public required string Name { get; init; }
        public ReleaseDate? ReleaseDate { get; init; }
        public string? LogoUrl { get; init; }
        public string? ThumbnailUrl { get; init; }
    }
}
