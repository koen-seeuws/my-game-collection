using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.Pictures;

internal static class PictureStorageExtensions
{
    /// <summary>Deletes the images of several of an item's own pictures.</summary>
    /// <remarks>Images that are already gone are skipped, so a delete that failed halfway can simply be tried again.</remarks>
    public static async Task DeleteAllAsync(this IPictureStorageService storage, string collectionId,
        CollectionItemType itemType, Guid itemKey, IEnumerable<Guid> pictureKeys, CancellationToken cancellationToken)
    {
        foreach (var key in pictureKeys)
            await storage.DeleteAsync(new PictureLocation(collectionId, itemType, itemKey, key), cancellationToken);
    }

    /// <summary>
    /// Cleans up the images of pictures that could not be saved. Best effort: what went wrong before matters more, so this
    /// doesn't fail when the storage is unavailable.
    /// </summary>
    public static async Task TryDeleteAllAsync(this IPictureStorageService storage, string collectionId,
        CollectionItemType itemType, Guid itemKey, IEnumerable<Guid> pictureKeys)
    {
        try
        {
            await storage.DeleteAllAsync(collectionId, itemType, itemKey, pictureKeys, CancellationToken.None);
        }
        catch (PictureStorageUnavailableException)
        {
        }
    }
}
