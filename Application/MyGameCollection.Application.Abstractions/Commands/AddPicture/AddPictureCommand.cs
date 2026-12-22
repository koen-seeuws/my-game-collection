using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Commands.AddPicture;

/// <summary>Adds a picture the owner took or uploaded to an item in their collection or wishlist.</summary>
public record AddPictureCommand : ICommandInterfaces<AddPictureCommandReply>
{
    public required CollectionItemType ItemType { get; init; }
    public required Guid ItemKey { get; init; }

    /// <summary>The image itself: a JPEG, PNG or WebP of at most <see cref="CollectionItemLimits.MaxPictureBytes"/>.</summary>
    public required byte[] Content { get; init; }
}

/// <summary>The new picture.</summary>
public record AddPictureCommandReply
{
    public required Guid Key { get; init; }
}
