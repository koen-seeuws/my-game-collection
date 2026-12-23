using MyGameCollection.Application.Abstractions.Commands;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.Pictures;

/// <summary>
/// Saves a new or changed item together with what changes about its pictures, for every command that saves an item.
/// Either all of it is saved, or nothing is.
/// </summary>
public sealed class ItemSavingService
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;

    public ItemSavingService(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
    }

    /// <param name="collection">The collection, in which the item itself is already added or changed.</param>
    public async Task SaveAsync(GameCollection collection, CollectionItemType itemType, Guid itemKey, PictureChanges changes,
        CancellationToken cancellationToken)
    {
        // Deleted first: that makes room when the item has the most pictures it can have.
        var deleted = Delete(collection, itemType, itemKey, changes.Deleted);
        var added = Add(collection, itemType, itemKey, changes.Added);
        if (changes.Thumbnail is { } thumbnail)
            SelectThumbnail(collection, itemType, itemKey, thumbnail.AddedIndex is { } index ? added[index].Location.PictureKey : thumbnail.PictureKey);

        try
        {
            // The images go first: a picture in the collection always has an image.
            foreach (var picture in added)
                await UploadAsync(picture, cancellationToken);

            await _repository.SaveAsync(collection, cancellationToken);

            // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
            // transaction is rolled back and saving can be tried again: images that are already gone are skipped then.
            foreach (var location in deleted)
                await _pictureStorage.DeleteAsync(location, CancellationToken.None);
        }
        catch
        {
            await TryDeleteAsync(added.Select(picture => picture.Location));
            throw;
        }
    }

    private static List<PictureLocation> Delete(GameCollection collection, CollectionItemType itemType, Guid itemKey,
        IReadOnlyList<Guid> pictureKeys)
    {
        // Pictures can be gone already, e.g. deleted in another tab.
        var deleted = collection.PicturesOf(itemType, itemKey).All.Select(p => p.Key).Intersect(pictureKeys).ToList();
        foreach (var key in deleted)
            collection.DeletePicture(itemType, itemKey, key);

        return deleted.ConvertAll(key => new PictureLocation(collection.AggregateKey, itemType, itemKey, key));
    }

    private static List<AddedPicture> Add(GameCollection collection, CollectionItemType itemType, Guid itemKey,
        IReadOnlyList<byte[]> pictures)
    {
        List<AddedPicture> added = [];
        foreach (var content in pictures)
        {
            var contentType = PictureFormat.ContentTypeOf(content)
                ?? throw new ArgumentException("The file is not a picture that can be added.");
            var key = collection.AddPicture(itemType, itemKey, contentType);
            added.Add(new AddedPicture(new PictureLocation(collection.AggregateKey, itemType, itemKey, key), content, contentType));
        }

        return added;
    }

    private static void SelectThumbnail(GameCollection collection, CollectionItemType itemType, Guid itemKey, Guid? pictureKey)
    {
        // Not a KeyNotFoundException: the item is still there, and another picture can be chosen.
        if (pictureKey is { } key && collection.PicturesOf(itemType, itemKey).All.All(p => p.Key != key))
            throw new InvalidOperationException("The picture chosen as thumbnail was deleted in the meantime. Choose another one.");

        collection.SelectThumbnail(itemType, itemKey, pictureKey);
    }

    private async Task UploadAsync(AddedPicture picture, CancellationToken cancellationToken)
    {
        using var content = new MemoryStream(picture.Content, writable: false);
        await _pictureStorage.UploadAsync(picture.Location, content, picture.ContentType, cancellationToken);
    }

    /// <summary>Cleans up images nothing refers to. Best effort: what went wrong before matters more.</summary>
    private async Task TryDeleteAsync(IEnumerable<PictureLocation> locations)
    {
        try
        {
            foreach (var location in locations)
                await _pictureStorage.DeleteAsync(location, CancellationToken.None);
        }
        catch (PictureStorageUnavailableException)
        {
        }
    }

    private sealed record AddedPicture(PictureLocation Location, byte[] Content, string ContentType);
}
