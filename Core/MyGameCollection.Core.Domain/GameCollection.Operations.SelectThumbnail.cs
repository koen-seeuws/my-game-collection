using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public static partial class GameCollectionOperations
{
    /// <summary>
    /// Makes one of an item's own pictures its thumbnail, or goes back to its thumbnail URL (e.g. IGDB's cover) when
    /// <paramref name="pictureKey"/> is empty. The URL itself is kept either way.
    /// </summary>
    public static void SelectThumbnail(this GameCollection collection, CollectionItemType itemType, Guid itemKey, Guid? pictureKey) =>
        collection.SetPictures(itemType, itemKey, collection.PicturesOf(itemType, itemKey).SelectThumbnail(pictureKey));
}
