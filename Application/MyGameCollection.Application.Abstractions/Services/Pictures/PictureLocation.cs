using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Services.Pictures;

/// <summary>Which picture of which item in which collection, and so where it is stored.</summary>
/// <param name="CollectionId">The collection's key: its owner's account id.</param>
public sealed record PictureLocation(string CollectionId, CollectionItemType ItemType, Guid ItemKey, Guid PictureKey)
{
    /// <summary>
    /// The path in the storage, with forward slashes: {collection id}/{games|consoles|accessories}/{item key}/{picture key}.
    /// </summary>
    public string Path => $"{CollectionFolder}/{ItemTypeFolder}/{ItemKey:D}/{PictureKey:D}";

    /// <summary>
    /// Lowercase, because collection ids are matched ignoring case, and escaped (dots too), so an id can never point
    /// outside its own folder.
    /// </summary>
    private string CollectionFolder => string.IsNullOrWhiteSpace(CollectionId)
        ? throw new InvalidOperationException("A picture needs a collection to be stored in.")
        : Uri.EscapeDataString(CollectionId.ToLowerInvariant()).Replace(".", "%2E");

    private string ItemTypeFolder => ItemType switch
    {
        CollectionItemType.Game => "games",
        CollectionItemType.Console => "consoles",
        CollectionItemType.Accessory => "accessories",
        _ => throw new InvalidOperationException($"Pictures of a '{ItemType}' have no folder.")
    };
}
