using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public static partial class GameCollectionOperations
{
    /// <summary>
    /// Deletes some of an item's own pictures; when the thumbnail is one of them, the thumbnail URL is used again. Ones
    /// the item doesn't have (any more) are skipped, e.g. because they were deleted in another tab.
    /// </summary>
    /// <returns>The keys of the pictures that were deleted, so of the images that can go too.</returns>
    public static IReadOnlyList<Guid> DeletePictures(this GameCollection collection, CollectionItemType itemType, Guid itemKey,
        IReadOnlyCollection<Guid> pictureKeys)
    {
        var pictures = collection.PicturesOf(itemType, itemKey);
        var deleted = pictures.All.Select(p => p.Key).Where(pictureKeys.Contains).ToList();

        collection.SetPictures(itemType, itemKey, pictures.Remove(deleted));

        return deleted;
    }
}
