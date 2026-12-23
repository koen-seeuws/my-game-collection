using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Saves what was changed about an item's pictures in its form, once the item itself is saved.</summary>
public sealed class PictureChangesService
{
    private readonly PicturesApiService _picturesApi;
    private readonly ISnackbar _snackbar;

    public PictureChangesService(PicturesApiService picturesApi, ISnackbar snackbar)
    {
        _picturesApi = picturesApi;
        _snackbar = snackbar;
    }

    /// <summary>
    /// Deletes and adds the item's pictures and chooses its thumbnail, as in its form. Doesn't fail when that is not
    /// possible, as the item itself is saved by then: the user is told instead.
    /// </summary>
    public async Task SaveAsync(ItemPicturesModel pictures, Guid itemKey, string itemName)
    {
        // Pictures chosen right before pressing Save.
        await pictures.Adding;

        var progress = pictures.Added.Count > 0
            ? _snackbar.Add($"Adding the pictures of '{itemName}'...", Severity.Info, options => options.RequireInteraction = true)
            : null;
        string? problem = null;
        try
        {
            // First, as it makes room for the new ones.
            foreach (var key in pictures.Deleted)
                await DeleteAsync(pictures.ItemType, itemKey, key);

            var thumbnailKey = pictures.ThumbnailKey;
            var isThumbnailChanged = pictures.IsThumbnailChanged;
            foreach (var key in pictures.Keys.Where(pictures.Added.ContainsKey))
            {
                try
                {
                    var addedKey = await AddAsync(pictures.ItemType, itemKey, pictures.Added[key]);
                    if (key == pictures.ThumbnailKey)
                        thumbnailKey = addedKey;
                }
                catch (ArgumentException ex)
                {
                    // Something about this picture: the others can still be fine.
                    problem = ex.Message;
                    if (key == pictures.ThumbnailKey)
                        isThumbnailChanged = false;
                }
            }

            if (isThumbnailChanged)
                await _picturesApi.SelectThumbnailAsync(pictures.ItemType, itemKey, thumbnailKey);
        }
        catch (Exception ex)
        {
            problem = ex.Message;
        }

        if (progress is not null)
            _snackbar.Remove(progress);
        if (problem is not null)
            _snackbar.Add($"'{itemName}' is saved, but not everything about its pictures: {problem} Open it and press Edit to try again.", Severity.Warning);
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
