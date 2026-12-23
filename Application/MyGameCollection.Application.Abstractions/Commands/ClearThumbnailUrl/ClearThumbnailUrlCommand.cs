using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Commands.ClearThumbnailUrl;

/// <summary>Removes the picture at an item's thumbnail URL from the item, by removing that URL.</summary>
public sealed record ClearThumbnailUrlCommand : ICommand
{
    public required CollectionItemType ItemType { get; init; }
    public required Guid ItemKey { get; init; }
}
