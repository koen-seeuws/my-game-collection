using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Commands.DeletePicture;

/// <summary>Deletes one of an item's own pictures. When it was the thumbnail, the item goes back to its thumbnail URL.</summary>
public record DeletePictureCommand : ICommand
{
    public required CollectionItemType ItemType { get; init; }
    public required Guid ItemKey { get; init; }
    public required Guid PictureKey { get; init; }
}
