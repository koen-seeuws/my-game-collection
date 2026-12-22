namespace MyGameCollection.Presentation.Contracts.Pictures;

/// <summary>Chooses which picture represents an item.</summary>
public record SelectThumbnailRequest
{
    /// <summary>One of the item's own pictures. Empty to go back to its thumbnail URL, e.g. IGDB's cover.</summary>
    public Guid? PictureKey { get; init; }
}
