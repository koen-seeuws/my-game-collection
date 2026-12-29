using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Pages;

public partial class Wishlist : IDisposable
{
    [Inject] private GamesApiService GamesApi { get; set; } = default!;
    [Inject] private AddOnsApiService AddOnsApi { get; set; } = default!;
    [Inject] private ConsolesApiService ConsolesApi { get; set; } = default!;
    [Inject] private AccessoriesApiService AccessoriesApi { get; set; } = default!;
    [Inject] private CurrentUser CurrentUser { get; set; } = default!;
    [Inject] private OpenCollection Collection { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Wishlist> Logger { get; set; } = default!;

    private IReadOnlyList<GetMyGamesResponse> _games = [];
    private IReadOnlyList<GetMyConsolesResponse> _consoles = [];
    private IReadOnlyList<GetMyAccessoriesResponse> _accessories = [];
    private bool _loading;

    protected override async Task OnInitializedAsync()
    {
        CurrentUser.Changed += OnUserChanged;
        await LoadAsync();
    }

    protected override async Task LoadAsync()
    {
        if (!CurrentUser.IsSignedIn)
        {
            _games = [];
            _consoles = [];
            _accessories = [];
            return;
        }

        _loading = true;
        try
        {
            // Not in the order they were added, which is how they come: this decides between two with the same name, and
            // in which order the platforms are suggested.
            _games = (await GamesApi.GetMyGamesAsync()).OrderBy(g => g.Platform).ThenBy(g => g.Title).ToList();
            _consoles = (await ConsolesApi.GetMyConsolesAsync()).OrderBy(c => c.Manufacturer).ThenBy(c => c.Name).ToList();
            _accessories = (await AccessoriesApi.GetMyAccessoriesAsync()).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the wishlist.");
            Snackbar.Add($"Could not load the wishlist: {ex.Message}", Severity.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    /// <summary>Platform names already in use, suggested first when entering a game, console or accessory.</summary>
    private List<string> PlatformsInUse() =>
        _consoles.Select(c => c.Name)
            .Concat(_games.Select(g => g.Platform))
            .Concat(_accessories.Select(a => a.Platform).OfType<string>())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    // ---- Games ----

    private Task WishForGameAsync() => ShowFormDialogAsync<GameDialog>("Add game to wishlist",
        new GameFormModel { Status = CollectionStatus.Wishlist }, ItemPicturesModel.ForNew(CollectionItemType.Game));

    private Task OpenGameAsync(GetMyGamesResponse game) => ShowFormDialogAsync<GameDialog>(game.Title, GameFormModel.From(game),
        ItemPicturesModel.From(game), game, () => DeleteGameAsync(game));

    private Task<bool> DeleteGameAsync(GetMyGamesResponse game) =>
        ExecuteAsync(() => GamesApi.DeleteGameAsync(game.Key), $"'{game.Title}' deleted.");

    private async Task AcquireGameAsync(GetMyGamesResponse game)
    {
        if (await ShowAcquireDialogAsync(game.Title, askOrigin: game.Format == GameFormat.Physical) is not { } model)
            return;

        await ExecuteAsync(() => GamesApi.AcquireGameAsync(game.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{game.Title}' is now part of the collection!");
        await LoadAsync();
    }

    // ---- Add-ons ----

    private Task OpenAddOnAsync(GetMyGamesResponse game, GetMyGamesResponse.AddOnResponse addOn)
    {
        // An add-on only has a form; its game shows it to somebody who may only look.
        if (!Collection.CanEdit)
            return OpenGameAsync(game);

        var parameters = new DialogParameters<AddOnDialog>
        {
            { d => d.Model, AddOnFormModel.From(addOn) },
            { d => d.AddOnKey, addOn.Key },
            { d => d.OnDelete, () => DeleteAddOnAsync(game, addOn) },
            { d => d.GameKey, game.Key },
            { d => d.GameTitle, game.Title },
            { d => d.GameCatalogId, game.CatalogId },
            { d => d.OnSaved, EventCallback.Factory.Create(this, () => ReloadAfterSavingAsync(addOn.Key)) }
        };
        return DialogService.ShowAsync<AddOnDialog>(addOn.Title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true });
    }

    private Task<bool> DeleteAddOnAsync(GetMyGamesResponse game, GetMyGamesResponse.AddOnResponse addOn) =>
        ExecuteAsync(() => AddOnsApi.DeleteAddOnAsync(game.Key, addOn.Key), $"'{addOn.Title}' deleted.");

    private async Task AcquireAddOnAsync(GetMyGamesResponse game, GetMyGamesResponse.AddOnResponse addOn)
    {
        if (await ShowAcquireDialogAsync(addOn.Title, askOrigin: addOn.Format == GameFormat.Physical) is not { } model)
            return;

        await ExecuteAsync(() => AddOnsApi.AcquireAddOnAsync(game.Key, addOn.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{addOn.Title}' is now part of the collection!");
        await LoadAsync();
    }

    // ---- Consoles ----

    private Task WishForConsoleAsync() => ShowFormDialogAsync<ConsoleDialog>("Add console to wishlist",
        new ConsoleFormModel { Status = CollectionStatus.Wishlist }, ItemPicturesModel.ForNew(CollectionItemType.Console));

    private Task OpenConsoleAsync(GetMyConsolesResponse console) => ShowFormDialogAsync<ConsoleDialog>(console.Name, ConsoleFormModel.From(console),
        ItemPicturesModel.From(console), onDelete: () => DeleteConsoleAsync(console));

    private Task<bool> DeleteConsoleAsync(GetMyConsolesResponse console) =>
        ExecuteAsync(() => ConsolesApi.DeleteConsoleAsync(console.Key), $"'{console.Name}' deleted.");

    private async Task AcquireConsoleAsync(GetMyConsolesResponse console)
    {
        if (await ShowAcquireDialogAsync(console.Name) is not { } model)
            return;

        await ExecuteAsync(() => ConsolesApi.AcquireConsoleAsync(console.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{console.Name}' is now part of the collection!");
        await LoadAsync();
    }

    // ---- Accessories ----

    private Task WishForAccessoryAsync() => ShowFormDialogAsync<AccessoryDialog>("Add accessory to wishlist",
        new AccessoryFormModel { Status = CollectionStatus.Wishlist }, ItemPicturesModel.ForNew(CollectionItemType.Accessory));

    private Task OpenAccessoryAsync(GetMyAccessoriesResponse accessory) => ShowFormDialogAsync<AccessoryDialog>(accessory.Name, AccessoryFormModel.From(accessory),
        ItemPicturesModel.From(accessory), onDelete: () => DeleteAccessoryAsync(accessory));

    private Task<bool> DeleteAccessoryAsync(GetMyAccessoriesResponse accessory) =>
        ExecuteAsync(() => AccessoriesApi.DeleteAccessoryAsync(accessory.Key), $"'{accessory.Name}' deleted.");

    private async Task AcquireAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        if (await ShowAcquireDialogAsync(accessory.Name) is not { } model)
            return;

        await ExecuteAsync(() => AccessoriesApi.AcquireAccessoryAsync(accessory.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{accessory.Name}' is now part of the collection!");
        await LoadAsync();
    }

    // ---- Helpers ----

    /// <summary>Shows a form; an existing item opens read-only.</summary>
    private Task ShowFormDialogAsync<TDialog>(string title, object model, ItemPicturesModel pictures, GetMyGamesResponse? game = null,
        Func<Task<bool>>? onDelete = null)
        where TDialog : FormDialogBase
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "OnDuplicate", EventCallback.Factory.Create<ItemPicturesModel>(this, copies =>
                ShowFormDialogAsync<TDialog>($"Duplicate {pictures.ItemType.ToString().ToLowerInvariant()}", model, copies)) },
            { "ReadOnly", !pictures.IsNew },
            { "OnDelete", onDelete },
            { "Pictures", pictures },
            { "OnSaved", EventCallback.Factory.Create(this, () => ReloadAfterSavingAsync(pictures.ItemKey)) },
            { "Platforms", PlatformsInUse() }
        };
        if (typeof(TDialog) == typeof(GameDialog))
            parameters.Add("Companies", _games.SelectMany(g => g.Developers.Concat(g.Publishers)).ToList());
        if (game is not null)
        {
            parameters.Add("GameKey", game.Key);
            parameters.Add("AddOns", game.AddOns);
            parameters.Add("OnAddOnsChanged", EventCallback.Factory.Create(this, ReloadAsync));
        }
        return DialogService.ShowAsync<TDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });
    }

    private async Task<AcquireFormModel?> ShowAcquireDialogAsync(string itemName, bool askOrigin = true)
    {
        var parameters = new DialogParameters<AcquireDialog>
        {
            { d => d.ItemName, itemName },
            { d => d.AskOrigin, askOrigin }
        };
        var dialog = await DialogService.ShowAsync<AcquireDialog>("Got it!", parameters,
            new DialogOptions { MaxWidth = MaxWidth.ExtraSmall, FullWidth = true });

        return await dialog.Result is { Canceled: false, Data: AcquireFormModel result } ? result : null;
    }

    /// <summary>Reloads the wishlist behind an open dialog, e.g. after an add-on changed.</summary>
    private async Task ReloadAsync()
    {
        await LoadAsync();
        StateHasChanged();
    }

    /// <returns>Whether it worked, or the item no longer exists. Otherwise it can be tried again.</returns>
    private async Task<bool> ExecuteAsync(Func<Task> call, string successMessage)
    {
        try
        {
            await call();
            Snackbar.Add(successMessage, Severity.Success);
            return true;
        }
        catch (KeyNotFoundException)
        {
            Snackbar.Add("That item no longer exists.", Severity.Warning);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not change a wishlist item.");
            Snackbar.Add($"Something went wrong: {ex.Message}", Severity.Error);
        }

        return false;
    }

    private IEnumerable<GetMyGamesResponse> WishedGames =>
        _games.Where(g => g.Status == CollectionStatus.Wishlist).OrderBy(g => g.Title);

    /// <summary>The wished-for add-ons, with the game each one is for (whether that game is owned or wished for too).</summary>
    private IEnumerable<(GetMyGamesResponse Game, GetMyGamesResponse.AddOnResponse AddOn)> WishedAddOns =>
        _games.SelectMany(g => g.AddOns.Where(a => a.Status == CollectionStatus.Wishlist).Select(a => (g, a)))
            .OrderBy(x => x.g.Title).ThenBy(x => x.a.Title);

    private IEnumerable<GetMyConsolesResponse> WishedConsoles =>
        _consoles.Where(c => c.Status == CollectionStatus.Wishlist).OrderBy(c => c.Name);

    private IEnumerable<GetMyAccessoriesResponse> WishedAccessories =>
        _accessories.Where(a => a.Status == CollectionStatus.Wishlist)
            .OrderBy(a => a.Platform is null).ThenBy(a => a.Platform).ThenBy(a => a.Name);

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
