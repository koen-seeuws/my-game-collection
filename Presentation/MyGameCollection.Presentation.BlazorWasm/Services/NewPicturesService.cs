using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Adds the pictures chosen in the form of a new item, once that item is saved.</summary>
public sealed class NewPicturesService
{
    private readonly PicturesApiService _picturesApi;
    private readonly ISnackbar _snackbar;

    public NewPicturesService(PicturesApiService picturesApi, ISnackbar snackbar)
    {
        _picturesApi = picturesApi;
        _snackbar = snackbar;
    }

    /// <summary>
    /// Adds the pictures to the item that was just saved, and makes the chosen one its thumbnail. Doesn't fail when they
    /// can't be added, as the item itself is saved by then: the user is told instead.
    /// </summary>
    public async Task AddAsync(ItemPicturesModel pictures, Guid itemKey, string itemName)
    {
        // Pictures chosen right before pressing Save.
        await pictures.Adding;
        if (pictures.Keys.Count == 0)
            return;

        var progress = _snackbar.Add($"Adding the pictures of '{itemName}'...", Severity.Info, options => options.RequireInteraction = true);
        string? problem = null;
        foreach (var key in pictures.Keys)
        {
            try
            {
                var picture = pictures.NewPictureOf(key);
                using var content = new MemoryStream(picture.Content, writable: false);
                var addedKey = await _picturesApi.AddPictureAsync(pictures.ItemType, itemKey, content, picture.Name);
                if (key == pictures.ThumbnailKey)
                    await _picturesApi.SelectThumbnailAsync(pictures.ItemType, itemKey, addedKey);
            }
            catch (ArgumentException ex)
            {
                // Something about this picture: the others can still be fine.
                problem = ex.Message;
            }
            catch (Exception ex)
            {
                problem = ex.Message;
                break;
            }
        }

        if (progress is not null)
            _snackbar.Remove(progress);
        if (problem is not null)
            _snackbar.Add($"'{itemName}' is saved, but not all of its pictures: {problem} Open it and press Edit to add them again.", Severity.Warning);
    }
}
