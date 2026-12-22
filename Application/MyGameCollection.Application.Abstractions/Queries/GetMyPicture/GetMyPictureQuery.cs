using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Queries.GetMyPicture;

/// <summary>One of the signed-in user's own pictures. Empty when they have no such picture.</summary>
public record GetMyPictureQuery : IQuery<GetMyPictureQueryReply?>
{
    public required CollectionItemType ItemType { get; init; }
    public required Guid ItemKey { get; init; }
    public required Guid PictureKey { get; init; }
}
