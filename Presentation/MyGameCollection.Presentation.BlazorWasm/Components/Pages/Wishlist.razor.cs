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
    [Inject] private PictureChangesService PictureChanges { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private IReadOnlyList<GetMyGamesResponse> _games = [];
    private IReadOnlyList<GetMyConsolesResponse> _consoles = [];
    private IReadOnlyList<GetMyAccessoriesResponse> _accessories = [];
    private bool _loading;

    protected override async Task OnInitializedAsync()
    {
        CurrentUser.Changed += OnUserChanged;
        await LoadAsync();
    }

    private async Task LoadAsync()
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
            _games = (await GamesApi.GetMyGamesAsync()).ToList();
            _consoles = (await ConsolesApi.GetMyConsolesAsync()).ToList();
            _accessories = (await AccessoriesApi.GetMyAccessoriesAsync()).ToList();
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Could not load your wishlist: {ex.Message}", Severity.Error);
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

    private async Task WishForGameAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        var model = await ShowFormDialogAsync<GameDialog, GameFormModel>("Add game to wishlist",
            new GameFormModel { Status = CollectionStatus.Wishlist }, pictures);
        if (model is null)
            return;

        await ExecuteAsync(async () => await PictureChanges.SaveAsync(pictures, await GamesApi.AddGameAsync(model.ToAddRequest()), model.Title),
            $"'{model.Title}' added.");
    }

    private async Task OpenGameAsync(GetMyGamesResponse game)
    {
        var pictures = ItemPicturesModel.From(game);
        if (await ShowFormDialogAsync<GameDialog, GameFormModel>(game.Title, GameFormModel.From(game), pictures, game) is not { } model)
            return;

        await ExecuteAsync(async () =>
        {
            await GamesApi.UpdateGameAsync(game.Key, model.ToUpdateRequest());
            await PictureChanges.SaveAsync(pictures, game.Key, model.Title);
        }, $"'{model.Title}' updated.");
    }

    private async Task DeleteGameAsync(GetMyGamesResponse game)
    {
        if (await ConfirmDeleteAsync(game.Title))
            await ExecuteAsync(() => GamesApi.DeleteGameAsync(game.Key), $"'{game.Title}' deleted.");
    }

    private async Task AcquireGameAsync(GetMyGamesResponse game)
    {
        if (await ShowAcquireDialogAsync(game.Title, askOrigin: game.Format == GameFormat.Physical) is not { } model)
            return;

        await ExecuteAsync(() => GamesApi.AcquireGameAsync(game.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{game.Title}' is now part of your collection!");
    }

    // ---- Add-ons ----

    private async Task OpenAddOnAsync(GetMyGamesResponse game, GetMyGamesResponse.AddOnResponse addOn)
    {
        var parameters = new DialogParameters<AddOnDialog>
        {
            { d => d.Model, AddOnFormModel.From(addOn) },
            { d => d.GameTitle, game.Title },
            { d => d.GameCatalogId, game.CatalogId }
        };
        var dialog = await DialogService.ShowAsync<AddOnDialog>(addOn.Title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true });

        if (await dialog.Result is { Canceled: false, Data: AddOnFormModel model })
            await ExecuteAsync(() => AddOnsApi.UpdateAddOnAsync(addOn.Key, model.ToUpdateRequest()), $"'{model.Title}' updated.");
    }

    private async Task DeleteAddOnAsync(GetMyGamesResponse.AddOnResponse addOn)
    {
        if (await ConfirmDeleteAsync(addOn.Title))
            await ExecuteAsync(() => AddOnsApi.DeleteAddOnAsync(addOn.Key), $"'{addOn.Title}' deleted.");
    }

    private async Task AcquireAddOnAsync(GetMyGamesResponse.AddOnResponse addOn)
    {
        if (await ShowAcquireDialogAsync(addOn.Title, askOrigin: addOn.Format == GameFormat.Physical) is not { } model)
            return;

        await ExecuteAsync(() => AddOnsApi.AcquireAddOnAsync(addOn.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{addOn.Title}' is now part of your collection!");
    }

    // ---- Consoles ----

    private async Task WishForConsoleAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Console);
        var model = await ShowFormDialogAsync<ConsoleDialog, ConsoleFormModel>("Add console to wishlist",
            new ConsoleFormModel { Status = CollectionStatus.Wishlist }, pictures);
        if (model is null)
            return;

        await ExecuteAsync(async () => await PictureChanges.SaveAsync(pictures, await ConsolesApi.AddConsoleAsync(model.ToAddRequest()), model.Name),
            $"'{model.Name}' added.");
    }

    private async Task OpenConsoleAsync(GetMyConsolesResponse console)
    {
        var pictures = ItemPicturesModel.From(console);
        if (await ShowFormDialogAsync<ConsoleDialog, ConsoleFormModel>(console.Name, ConsoleFormModel.From(console), pictures) is not { } model)
            return;

        await ExecuteAsync(async () =>
        {
            await ConsolesApi.UpdateConsoleAsync(console.Key, model.ToUpdateRequest());
            await PictureChanges.SaveAsync(pictures, console.Key, model.Name);
        }, $"'{model.Name}' updated.");
    }

    private async Task DeleteConsoleAsync(GetMyConsolesResponse console)
    {
        if (await ConfirmDeleteAsync(console.Name))
            await ExecuteAsync(() => ConsolesApi.DeleteConsoleAsync(console.Key), $"'{console.Name}' deleted.");
    }

    private async Task AcquireConsoleAsync(GetMyConsolesResponse console)
    {
        if (await ShowAcquireDialogAsync(console.Name) is not { } model)
            return;

        await ExecuteAsync(() => ConsolesApi.AcquireConsoleAsync(console.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{console.Name}' is now part of your collection!");
    }

    // ---- Accessories ----

    private async Task WishForAccessoryAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Accessory);
        var model = await ShowFormDialogAsync<AccessoryDialog, AccessoryFormModel>("Add accessory to wishlist",
            new AccessoryFormModel { Status = CollectionStatus.Wishlist }, pictures);
        if (model is null)
            return;

        await ExecuteAsync(async () => await PictureChanges.SaveAsync(pictures, await AccessoriesApi.AddAccessoryAsync(model.ToAddRequest()), model.Name),
            $"'{model.Name}' added.");
    }

    private async Task OpenAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        var pictures = ItemPicturesModel.From(accessory);
        if (await ShowFormDialogAsync<AccessoryDialog, AccessoryFormModel>(accessory.Name, AccessoryFormModel.From(accessory), pictures) is not { } model)
            return;

        await ExecuteAsync(async () =>
        {
            await AccessoriesApi.UpdateAccessoryAsync(accessory.Key, model.ToUpdateRequest());
            await PictureChanges.SaveAsync(pictures, accessory.Key, model.Name);
        }, $"'{model.Name}' updated.");
    }

    private async Task DeleteAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        if (await ConfirmDeleteAsync(accessory.Name))
            await ExecuteAsync(() => AccessoriesApi.DeleteAccessoryAsync(accessory.Key), $"'{accessory.Name}' deleted.");
    }

    private async Task AcquireAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        if (await ShowAcquireDialogAsync(accessory.Name) is not { } model)
            return;

        await ExecuteAsync(() => AccessoriesApi.AcquireAccessoryAsync(accessory.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{accessory.Name}' is now part of your collection!");
    }

    // ---- Helpers ----

    /// <summary>Shows a form; an existing item opens read-only.</summary>
    private async Task<TModel?> ShowFormDialogAsync<TDialog, TModel>(string title, TModel model, ItemPicturesModel pictures,
        GetMyGamesResponse? game = null)
        where TDialog : ComponentBase where TModel : class
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "ReadOnly", !pictures.IsNew },
            { "Pictures", pictures },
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
        var dialog = await DialogService.ShowAsync<TDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });

        return await dialog.Result is { Canceled: false, Data: TModel result } ? result : null;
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

    private async Task<bool> ConfirmDeleteAsync(string name) =>
        await DialogService.ShowMessageBoxAsync("Delete", $"Are you sure you want to delete '{name}'?",
            yesText: "Delete", cancelText: "Cancel") == true;

    /// <summary>Reloads the wishlist behind an open dialog, e.g. after an add-on changed.</summary>
    private async Task ReloadAsync()
    {
        await LoadAsync();
        StateHasChanged();
    }

    private async Task ExecuteAsync(Func<Task> call, string successMessage)
    {
        try
        {
            await call();
            Snackbar.Add(successMessage, Severity.Success);
        }
        catch (KeyNotFoundException)
        {
            Snackbar.Add("That item no longer exists.", Severity.Warning);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Something went wrong: {ex.Message}", Severity.Error);
        }

        await LoadAsync();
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
