using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Commands.AcquireConsole;
using MyGameCollection.Application.Abstractions.Commands.AcquireGame;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Core.Domain.Abstractions;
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
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private IReadOnlyList<GameDto> _games = [];
    private IReadOnlyList<ConsoleDto> _consoles = [];
    private IReadOnlyList<AccessoryDto> _accessories = [];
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
        var model = await ShowFormDialogAsync<GameDialog, GameFormModel>("Add game to wishlist",
            new GameFormModel { Status = CollectionStatus.Wishlist });
        if (model is null)
            return;

        await ExecuteAsync(() => GamesApi.AddGameAsync(model.ToAddCommand()), $"'{model.Title}' added.");
    }

    private async Task OpenGameAsync(GameDto game)
    {
        if (await ShowFormDialogAsync<GameDialog, GameFormModel>(game.Title, GameFormModel.From(game), readOnly: true, game) is not { } model)
            return;

        await ExecuteAsync(() => GamesApi.UpdateGameAsync(model.ToUpdateCommand(game.Key)), $"'{model.Title}' updated.");
    }

    private async Task DeleteGameAsync(GameDto game)
    {
        if (await ConfirmDeleteAsync(game.Title))
            await ExecuteAsync(() => GamesApi.DeleteGameAsync(game.Key), $"'{game.Title}' deleted.");
    }

    private async Task AcquireGameAsync(GameDto game)
    {
        if (await ShowAcquireDialogAsync(game.Title, askOrigin: game.Format == GameFormat.Physical) is not { } model)
            return;

        await ExecuteAsync(() => GamesApi.AcquireGameAsync(new AcquireGameCommand
        {
            Key = game.Key,
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{game.Title}' is now part of your collection!");
    }

    // ---- Add-ons ----

    private async Task OpenAddOnAsync(GameDto game, AddOnDto addOn)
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
            await ExecuteAsync(() => AddOnsApi.UpdateAddOnAsync(model.ToUpdateCommand(addOn.Key)), $"'{model.Title}' updated.");
    }

    private async Task DeleteAddOnAsync(AddOnDto addOn)
    {
        if (await ConfirmDeleteAsync(addOn.Title))
            await ExecuteAsync(() => AddOnsApi.DeleteAddOnAsync(addOn.Key), $"'{addOn.Title}' deleted.");
    }

    private async Task AcquireAddOnAsync(AddOnDto addOn)
    {
        if (await ShowAcquireDialogAsync(addOn.Title, askOrigin: addOn.Format == GameFormat.Physical) is not { } model)
            return;

        await ExecuteAsync(() => AddOnsApi.AcquireAddOnAsync(new AcquireAddOnCommand
        {
            Key = addOn.Key,
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{addOn.Title}' is now part of your collection!");
    }

    // ---- Consoles ----

    private async Task WishForConsoleAsync()
    {
        var model = await ShowFormDialogAsync<ConsoleDialog, ConsoleFormModel>("Add console to wishlist",
            new ConsoleFormModel { Status = CollectionStatus.Wishlist });
        if (model is null)
            return;

        await ExecuteAsync(() => ConsolesApi.AddConsoleAsync(model.ToAddCommand()), $"'{model.Name}' added.");
    }

    private async Task OpenConsoleAsync(ConsoleDto console)
    {
        if (await ShowFormDialogAsync<ConsoleDialog, ConsoleFormModel>(console.Name, ConsoleFormModel.From(console), readOnly: true) is not { } model)
            return;

        await ExecuteAsync(() => ConsolesApi.UpdateConsoleAsync(model.ToUpdateCommand(console.Key)), $"'{model.Name}' updated.");
    }

    private async Task DeleteConsoleAsync(ConsoleDto console)
    {
        if (await ConfirmDeleteAsync(console.Name))
            await ExecuteAsync(() => ConsolesApi.DeleteConsoleAsync(console.Key), $"'{console.Name}' deleted.");
    }

    private async Task AcquireConsoleAsync(ConsoleDto console)
    {
        if (await ShowAcquireDialogAsync(console.Name) is not { } model)
            return;

        await ExecuteAsync(() => ConsolesApi.AcquireConsoleAsync(new AcquireConsoleCommand
        {
            Key = console.Key,
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{console.Name}' is now part of your collection!");
    }

    // ---- Accessories ----

    private async Task WishForAccessoryAsync()
    {
        var model = await ShowFormDialogAsync<AccessoryDialog, AccessoryFormModel>("Add accessory to wishlist",
            new AccessoryFormModel { Status = CollectionStatus.Wishlist });
        if (model is null)
            return;

        await ExecuteAsync(() => AccessoriesApi.AddAccessoryAsync(model.ToAddCommand()), $"'{model.Name}' added.");
    }

    private async Task OpenAccessoryAsync(AccessoryDto accessory)
    {
        if (await ShowFormDialogAsync<AccessoryDialog, AccessoryFormModel>(accessory.Name, AccessoryFormModel.From(accessory),
                readOnly: true) is not { } model)
            return;

        await ExecuteAsync(() => AccessoriesApi.UpdateAccessoryAsync(model.ToUpdateCommand(accessory.Key)), $"'{model.Name}' updated.");
    }

    private async Task DeleteAccessoryAsync(AccessoryDto accessory)
    {
        if (await ConfirmDeleteAsync(accessory.Name))
            await ExecuteAsync(() => AccessoriesApi.DeleteAccessoryAsync(accessory.Key), $"'{accessory.Name}' deleted.");
    }

    private async Task AcquireAccessoryAsync(AccessoryDto accessory)
    {
        if (await ShowAcquireDialogAsync(accessory.Name) is not { } model)
            return;

        await ExecuteAsync(() => AccessoriesApi.AcquireAccessoryAsync(new AcquireAccessoryCommand
        {
            Key = accessory.Key,
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{accessory.Name}' is now part of your collection!");
    }

    // ---- Helpers ----

    private async Task<TModel?> ShowFormDialogAsync<TDialog, TModel>(string title, TModel model, bool readOnly = false,
        GameDto? game = null)
        where TDialog : ComponentBase where TModel : class
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "ReadOnly", readOnly },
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

    /// <summary>Reloads the wishlist behind an open dialog, e.g. after an add-on of a game changed.</summary>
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

    private IEnumerable<GameDto> WishedGames =>
        _games.Where(g => g.Status == CollectionStatus.Wishlist).OrderBy(g => g.Title);

    /// <summary>The wished-for add-ons, with the game each one is for (whether that game is owned or wished for too).</summary>
    private IEnumerable<(GameDto Game, AddOnDto AddOn)> WishedAddOns =>
        _games.SelectMany(g => g.AddOns.Where(a => a.Status == CollectionStatus.Wishlist).Select(a => (g, a)))
            .OrderBy(x => x.g.Title).ThenBy(x => x.a.Title);

    private IEnumerable<ConsoleDto> WishedConsoles =>
        _consoles.Where(c => c.Status == CollectionStatus.Wishlist).OrderBy(c => c.Name);

    private IEnumerable<AccessoryDto> WishedAccessories =>
        _accessories.Where(a => a.Status == CollectionStatus.Wishlist)
            .OrderBy(a => a.Platform is null).ThenBy(a => a.Platform).ThenBy(a => a.Name);

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
