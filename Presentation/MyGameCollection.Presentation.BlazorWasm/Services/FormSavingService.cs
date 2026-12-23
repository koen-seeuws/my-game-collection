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
    private readonly ISnackbar _snackbar;
    private readonly ILogger<FormSavingService> _logger;

    /// <summary>What went wrong the last time, as long as it is shown.</summary>
    private Snackbar? _problem;

    public FormSavingService(GamesApiService gamesApi, ConsolesApiService consolesApi, AccessoriesApiService accessoriesApi,
        AddOnsApiService addOnsApi, ISnackbar snackbar, ILogger<FormSavingService> logger)
    {
        _gamesApi = gamesApi;
        _consolesApi = consolesApi;
        _accessoriesApi = accessoriesApi;
        _addOnsApi = addOnsApi;
        _snackbar = snackbar;
        _logger = logger;
    }

    public Task<SaveResult> SaveAsync(GameFormModel game, ItemPicturesModel pictures) => SaveAsync(game.Title, pictures,
        () => _gamesApi.AddGameAsync(game.ToAddRequest() with { ThumbnailPictureIndex = pictures.AddedThumbnailIndex }, pictures.Added),
        key => _gamesApi.UpdateGameAsync(key, game.ToUpdateRequest() with { Pictures = pictures.ToRequest() }, pictures.Added));

    public Task<SaveResult> SaveAsync(ConsoleFormModel console, ItemPicturesModel pictures) => SaveAsync(console.Name, pictures,
        () => _consolesApi.AddConsoleAsync(console.ToAddRequest() with { ThumbnailPictureIndex = pictures.AddedThumbnailIndex }, pictures.Added),
        key => _consolesApi.UpdateConsoleAsync(key, console.ToUpdateRequest() with { Pictures = pictures.ToRequest() }, pictures.Added));

    public Task<SaveResult> SaveAsync(AccessoryFormModel accessory, ItemPicturesModel pictures) => SaveAsync(accessory.Name, pictures,
        () => _accessoriesApi.AddAccessoryAsync(accessory.ToAddRequest() with { ThumbnailPictureIndex = pictures.AddedThumbnailIndex }, pictures.Added),
        key => _accessoriesApi.UpdateAccessoryAsync(key, accessory.ToUpdateRequest() with { Pictures = pictures.ToRequest() }, pictures.Added));

    /// <param name="addOnKey">Empty for a new add-on.</param>
    public Task<SaveResult> SaveAsync(AddOnFormModel addOn, Guid gameKey, Guid? addOnKey) => addOnKey is { } key
        ? SaveAsync(addOn.Title, "updated", () => _addOnsApi.UpdateAddOnAsync(gameKey, key, addOn.ToUpdateRequest()))
        : SaveAsync(addOn.Title, "added", () => _addOnsApi.AddAddOnAsync(gameKey, addOn.ToAddRequest()), gone: "its game");

    /// <summary>Saves an item together with its new pictures and what was changed about the others: all of it, or nothing.</summary>
    private async Task<SaveResult> SaveAsync(string name, ItemPicturesModel pictures, Func<Task> add, Func<Guid, Task> update)
    {
        // Pictures chosen right before pressing Save.
        await pictures.Adding;

        return await SaveAsync(name, pictures.IsNew ? "added" : "updated", () =>
        {
            if (pictures.Added.Sum(p => (long)p.Content.Length) > ItemUpload.MaxPicturesBytes)
                throw new ArgumentException("The new pictures are too large together. Delete some of them, and add those after saving.");

            return pictures.ItemKey is { } key ? update(key) : add();
        });
    }

    /// <param name="done">What happened to it once it is saved.</param>
    /// <param name="gone">What was deleted in the meantime when the server can't find it.</param>
    private async Task<SaveResult> SaveAsync(string name, string done, Func<Task> save, string gone = "it")
    {
        if (_problem is not null)
            _snackbar.Remove(_problem);
        _problem = null;

        try
        {
            await save();
        }
        catch (KeyNotFoundException)
        {
            Report($"'{name}' can't be saved: {gone} no longer exists.");
            return SaveResult.Gone;
        }
        catch (InvalidOperationException ex)
        {
            Report($"'{name}' is not saved: {ex.Message}");
            return SaveResult.Outdated;
        }
        catch (Exception ex)
        {
            // Not for invalid input, which is up to the user.
            if (ex is not ArgumentException)
                _logger.LogError(ex, "A form could not be saved.");

            Report($"'{name}' is not saved: {ex.Message}");
            return SaveResult.Failed;
        }

        _snackbar.Add($"'{name}' {done}.", Severity.Success);
        return SaveResult.Saved;
    }

    private void Report(string problem) => _problem = _snackbar.Add(problem, Severity.Warning);
}
