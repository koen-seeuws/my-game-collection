using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public static partial class GameCollectionOperations
{
    /// <summary>Deletes one of an item's own pictures; when it was the thumbnail, the thumbnail URL is used again.</summary>
    public static void DeletePicture(this GameCollection collection, CollectionItemType itemType, Guid itemKey, Guid pictureKey) =>
        collection.SetPictures(itemType, itemKey, collection.PicturesOf(itemType, itemKey).Remove(pictureKey));
}
