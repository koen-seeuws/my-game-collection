using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Queries.FindConsoleByBarcode;

/// <summary>The catalog (IGDB) console a game's barcode belongs to.</summary>
public record FindConsoleByBarcodeQueryReply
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
