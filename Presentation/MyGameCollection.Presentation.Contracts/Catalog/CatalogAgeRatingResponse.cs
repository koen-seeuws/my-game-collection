namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>An age rating of a catalog game, e.g. PEGI 7.</summary>
public record CatalogAgeRatingResponse
{
    public required string Organization { get; init; }
    public required string Rating { get; init; }

    public override string ToString() => $"{Organization} {Rating}";
}
