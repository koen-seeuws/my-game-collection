using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Saves what was changed about an item's pictures in its form, once the item itself is saved.</summary>
public sealed class PictureChangesService
{
    private readonly PicturesApiService _picturesApi;

    public PictureChangesService(PicturesApiService picturesApi)
    {
        _picturesApi = picturesApi;
    }

    /// <summary>
    /// Deletes and adds the item's pictures and chooses its thumbnail. What succeeds is remembered in
    /// <paramref name="pictures"/>, so calling this again only does what is left.
    /// </summary>
    /// <returns>What went wrong, for the user. Empty when everything is saved.</returns>
    public async Task<string?> SaveAsync(ItemPicturesModel pictures)
    {
        var itemKey = pictures.ItemKey ?? throw new InvalidOperationException("The item itself has to be saved first.");
        string? problem = null;
        try
        {
            // First, as it makes room for the new ones.
            foreach (var key in pictures.Deleted)
            {
                await DeleteAsync(pictures.ItemType, itemKey, key);
                pictures.MarkDeleted(key);
            }

            foreach (var key in pictures.Keys.Where(pictures.Added.ContainsKey).ToList())
            {
                try
                {
                    pictures.MarkAdded(key, await AddAsync(pictures.ItemType, itemKey, pictures.Added[key]));
                }
                catch (ArgumentException ex)
                {
                    // Something about this picture: the others can still be fine.
                    problem = ex.Message;
                }
            }

            if (pictures.IsThumbnailChanged)
            {
                await _picturesApi.SelectThumbnailAsync(pictures.ItemType, itemKey, pictures.ThumbnailKey);
                pictures.MarkThumbnailChosen();
            }
        }
        catch (Exception ex)
        {
            problem = ex.Message;
        }

        return problem;
    }

    private async Task DeleteAsync(CollectionItemType itemType, Guid itemKey, Guid key)
    {
        try
        {
            await _picturesApi.DeletePictureAsync(itemType, itemKey, key);
        }
        catch (KeyNotFoundException)
        {
            // Already deleted, e.g. in another tab.
        }
    }

    private async Task<Guid> AddAsync(CollectionItemType itemType, Guid itemKey, NewPicture picture)
    {
        using var content = new MemoryStream(picture.Content, writable: false);
        return await _picturesApi.AddPictureAsync(itemType, itemKey, content, picture.Name);
    }
}
