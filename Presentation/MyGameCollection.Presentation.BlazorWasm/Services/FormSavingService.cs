using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>
/// Saves the form of a game, console, accessory or add-on, and tells the user how that went. It never throws, so the
/// form can stay open for another try.
/// </summary>
public sealed class FormSavingService
{
    private readonly GamesApiService _gamesApi;
    private readonly ConsolesApiService _consolesApi;
    private readonly AccessoriesApiService _accessoriesApi;
    private readonly AddOnsApiService _addOnsApi;
    private readonly PictureChangesService _pictureChanges;
    private readonly ISnackbar _snackbar;

    /// <summary>What went wrong the last time, as long as it is shown.</summary>
    private Snackbar? _problem;

    public FormSavingService(GamesApiService gamesApi, ConsolesApiService consolesApi, AccessoriesApiService accessoriesApi,
        AddOnsApiService addOnsApi, PictureChangesService pictureChanges, ISnackbar snackbar)
    {
        _gamesApi = gamesApi;
        _consolesApi = consolesApi;
        _accessoriesApi = accessoriesApi;
        _addOnsApi = addOnsApi;
        _pictureChanges = pictureChanges;
        _snackbar = snackbar;
    }

    public Task<SaveResult> SaveAsync(GameFormModel game, ItemPicturesModel pictures) => SaveAsync(game.Title, pictures,
        () => _gamesApi.AddGameAsync(game.ToAddRequest()),
        key => _gamesApi.UpdateGameAsync(key, game.ToUpdateRequest()));

    public Task<SaveResult> SaveAsync(ConsoleFormModel console, ItemPicturesModel pictures) => SaveAsync(console.Name, pictures,
        () => _consolesApi.AddConsoleAsync(console.ToAddRequest()),
        key => _consolesApi.UpdateConsoleAsync(key, console.ToUpdateRequest()));

    public Task<SaveResult> SaveAsync(AccessoryFormModel accessory, ItemPicturesModel pictures) => SaveAsync(accessory.Name, pictures,
        () => _accessoriesApi.AddAccessoryAsync(accessory.ToAddRequest()),
        key => _accessoriesApi.UpdateAccessoryAsync(key, accessory.ToUpdateRequest()));

    /// <param name="addOnKey">Empty for a new add-on.</param>
    public async Task<SaveResult> SaveAsync(AddOnFormModel addOn, Guid gameKey, Guid? addOnKey)
    {
        var result = await TryAsync(addOn.Title, () => addOnKey is { } key
            ? _addOnsApi.UpdateAddOnAsync(key, addOn.ToUpdateRequest())
            : _addOnsApi.AddAddOnAsync(addOn.ToAddRequest(gameKey)), gone: addOnKey is null ? "its game" : "it");
        if (result == SaveResult.Saved)
            _snackbar.Add($"'{addOn.Title}' {(addOnKey is null ? "added" : "updated")}.", Severity.Success);
        return result;
    }

    private async Task<SaveResult> SaveAsync(string name, ItemPicturesModel pictures, Func<Task<Guid>> add, Func<Guid, Task> update)
    {
        // Pictures chosen right before pressing Save.
        await pictures.Adding;

        var isNew = pictures.IsNew;
        var result = await TryAsync(name, async () =>
        {
            // After a try that only saved the item, it isn't new any more.
            if (pictures.ItemKey is { } key)
                await update(key);
            else
                pictures.ItemKey = await add();
        });
        if (result != SaveResult.Saved)
            return result;

        if (await _pictureChanges.SaveAsync(pictures) is { } problem)
        {
            Report($"'{name}' is saved, but not everything about its pictures: {problem}");
            return SaveResult.PicturesLeft;
        }

        _snackbar.Add($"'{name}' {(isNew ? "added" : "updated")}.", Severity.Success);
        return SaveResult.Saved;
    }

    private async Task<SaveResult> TryAsync(string name, Func<Task> save, string gone = "it")
    {
        if (_problem is not null)
            _snackbar.Remove(_problem);
        _problem = null;

        try
        {
            await save();
            return SaveResult.Saved;
        }
        catch (KeyNotFoundException)
        {
            Report($"'{name}' can't be saved: {gone} no longer exists.");
            return SaveResult.Gone;
        }
        catch (Exception ex)
        {
            Report($"'{name}' is not saved: {ex.Message}");
            return SaveResult.Failed;
        }
    }

    private void Report(string problem) => _problem = _snackbar.Add(problem, Severity.Warning);
}
