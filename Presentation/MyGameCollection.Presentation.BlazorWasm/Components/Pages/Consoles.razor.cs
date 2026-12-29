using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Pages;

public partial class Consoles : IDisposable
{
    [Inject] private GamesApiService GamesApi { get; set; } = default!;
    [Inject] private ConsolesApiService ConsolesApi { get; set; } = default!;
    [Inject] private CurrentUser CurrentUser { get; set; } = default!;
    [Inject] private OpenCollection Collection { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Consoles> Logger { get; set; } = default!;

    /// <summary>In the order they were added.</summary>
    private IReadOnlyList<GetMyConsolesResponse> _consoles = [];

    /// <summary>The user's games, needed to count the owned games per console.</summary>
    private IReadOnlyList<GetMyGamesResponse> _games = [];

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
            _consoles = [];
            _games = [];
            return;
        }

        _loading = true;
        try
        {
            _consoles = (await ConsolesApi.GetMyConsolesAsync()).ToList();
            _games = (await GamesApi.GetMyGamesAsync()).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the consoles.");
            Snackbar.Add($"Could not load the consoles: {ex.Message}", Severity.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    /// <summary>Platform names already in use, suggested first when entering a console.</summary>
    private List<string> PlatformsInUse() =>
        _consoles.OrderBy(c => c.Manufacturer).ThenBy(c => c.Name).Select(c => c.Name)
            .Concat(_games.Select(g => g.Platform).Order())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private Task AddConsoleAsync() => ShowConsoleDialogAsync("Add console", new ConsoleFormModel { Status = CollectionStatus.Owned },
        ItemPicturesModel.ForNew(CollectionItemType.Console));

    private Task OpenConsoleAsync(GetMyConsolesResponse console) => ShowConsoleDialogAsync(console.Name, ConsoleFormModel.From(console),
        ItemPicturesModel.From(console), () => DeleteConsoleAsync(console));

    private Task<bool> DeleteConsoleAsync(GetMyConsolesResponse console) =>
        ExecuteAsync(() => ConsolesApi.DeleteConsoleAsync(console.Key), $"'{console.Name}' deleted.");

    private async Task AcquireConsoleAsync(GetMyConsolesResponse console)
    {
        var parameters = new DialogParameters<AcquireDialog> { { d => d.ItemName, console.Name } };
        var dialog = await DialogService.ShowAsync<AcquireDialog>("Got it!", parameters,
            new DialogOptions { MaxWidth = MaxWidth.ExtraSmall, FullWidth = true });

        if (await dialog.Result is not { Canceled: false, Data: AcquireFormModel model })
            return;

        await ExecuteAsync(() => ConsolesApi.AcquireConsoleAsync(console.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{console.Name}' is now part of the collection!");
        await LoadAsync();
    }

    /// <summary>Shows the console form; an existing console opens read-only, with its pictures.</summary>
    private Task ShowConsoleDialogAsync(string title, ConsoleFormModel model, ItemPicturesModel pictures,
        Func<Task<bool>>? onDelete = null)
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "OnDuplicate", EventCallback.Factory.Create<ItemPicturesModel>(this, copies => ShowConsoleDialogAsync("Duplicate console", model, copies)) },
            { "ReadOnly", !pictures.IsNew },
            { "OnDelete", onDelete },
            { "Pictures", pictures },
            { "OnSaved", EventCallback.Factory.Create(this, () => ReloadAfterSavingAsync(pictures.ItemKey)) },
            { "Platforms", PlatformsInUse() }
        };
        return DialogService.ShowAsync<ConsoleDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });
    }

    /// <returns>Whether it worked, or the console no longer exists. Otherwise it can be tried again.</returns>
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
            Snackbar.Add("That console no longer exists.", Severity.Warning);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not change a console.");
            Snackbar.Add($"Something went wrong: {ex.Message}", Severity.Error);
        }

        return false;
    }

    // ---- Filtering and sorting ----

    private enum ConsoleSort { Manufacturer, Name, ReleaseDate, GameCount, RecentlyAdded }

    private string? _search;
    private CollectionStatus? _statusFilter;
    private ConsoleSort _sort = ConsoleSort.Manufacturer;

    private IEnumerable<GetMyConsolesResponse> VisibleConsoles
    {
        get
        {
            var consoles = _consoles.Where(MatchesSearch);
            if (_statusFilter is { } status)
                consoles = consoles.Where(c => c.Status == status);

            return _sort switch
            {
                ConsoleSort.Name => consoles.OrderBy(c => c.Name).ThenBy(c => c.Manufacturer),
                ConsoleSort.ReleaseDate => consoles.OrderBy(c => c.ReleaseDate is null).ThenBy(c => c.ReleaseDate).ThenBy(c => c.Name).ThenBy(c => c.Manufacturer),
                ConsoleSort.GameCount => consoles.OrderByDescending(GameCount).ThenBy(c => c.Name).ThenBy(c => c.Manufacturer),
                // The ones without a date come last; the list tells in which order those were added.
                ConsoleSort.RecentlyAdded => consoles.Reverse().OrderByDescending(c => c.AddedAt),
                _ => consoles.OrderBy(c => c.Manufacturer).ThenBy(c => c.ReleaseDate is null).ThenBy(c => c.ReleaseDate).ThenBy(c => c.Name)
            };
        }
    }

    private static string Subtitle(GetMyConsolesResponse console) =>
        string.Join(" · ", new[] { console.Manufacturer, console.Model }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>The number of owned games for this system (matched on platform name).</summary>
    private int GameCount(GetMyConsolesResponse console) =>
        _games.Count(g => g.Status == CollectionStatus.Owned
                         && string.Equals(g.Platform, console.Name, StringComparison.OrdinalIgnoreCase));

    /// <summary>What is chosen in each of the filters, or null in those that are off.</summary>
    private object?[] FilterValues => [_statusFilter];

    private bool MatchesSearch(GetMyConsolesResponse console) =>
        string.IsNullOrWhiteSpace(_search)
        || console.Name.Contains(_search, StringComparison.OrdinalIgnoreCase)
        || console.Manufacturer.Contains(_search, StringComparison.OrdinalIgnoreCase)
        || (console.Model?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false)
        || (console.Colour?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false)
        || (console.Notes?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false);

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
