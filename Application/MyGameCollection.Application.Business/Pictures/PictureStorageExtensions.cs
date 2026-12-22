using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.Pictures;

internal static class PictureStorageExtensions
{
    /// <summary>Deletes the images of (all) an item's own pictures, e.g. because the item itself is deleted.</summary>
    /// <remarks>Images that are already gone are skipped, so a delete that failed halfway can simply be tried again.</remarks>
    public static async Task DeleteAllAsync(this IPictureStorageService storage, string collectionId,
        CollectionItemType itemType, Guid itemKey, ItemPictures pictures, CancellationToken cancellationToken)
    {
        foreach (var picture in pictures.All)
            await storage.DeleteAsync(new PictureLocation(collectionId, itemType, itemKey, picture.Key), cancellationToken);
    }
}
