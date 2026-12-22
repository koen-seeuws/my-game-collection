using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Commands.SelectThumbnail;

/// <summary>Chooses which picture represents an item: one of the owner's own, or the one from IGDB.</summary>
public record SelectThumbnailCommand : ICommand
{
    public required CollectionItemType ItemType { get; init; }
    public required Guid ItemKey { get; init; }

    /// <summary>One of the item's own pictures. Empty to go back to its thumbnail URL, e.g. IGDB's cover.</summary>
    public Guid? PictureKey { get; init; }
}
