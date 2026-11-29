namespace MyGameCollection.Presentation.BlazorWasm.Models.Catalog;

/// <summary>An add-on (DLC, expansion, pack) in the catalog (IGDB), as the add-on form uses it.</summary>
public sealed record CatalogAddOn
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required AddOnType Type { get; init; }

    /// <summary>The game the add-on is for.</summary>
    public string? GameName { get; init; }

    public ReleaseDateDto? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
