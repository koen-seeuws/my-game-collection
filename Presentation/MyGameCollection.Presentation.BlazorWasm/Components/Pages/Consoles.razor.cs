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
    [Inject] private NewPicturesService NewPictures { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private IReadOnlyList<GetMyConsolesResponse> _consoles = [];

    /// <summary>The user's games, needed to count the owned games per console.</summary>
    private IReadOnlyList<GetMyGamesResponse> _games = [];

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
            Snackbar.Add($"Could not load your consoles: {ex.Message}", Severity.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    /// <summary>Platform names already in use, suggested first when entering a console.</summary>
    private List<string> PlatformsInUse() =>
        _consoles.Select(c => c.Name)
            .Concat(_games.Select(g => g.Platform))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private async Task AddConsoleAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Console);
        if (await ShowConsoleDialogAsync("Add console", new ConsoleFormModel { Status = CollectionStatus.Owned }, pictures) is not { } model)
            return;

        await ExecuteAsync(async () => await NewPictures.AddAsync(pictures, await ConsolesApi.AddConsoleAsync(model.ToAddRequest()), model.Name),
            $"'{model.Name}' added.");
    }

    private async Task OpenConsoleAsync(GetMyConsolesResponse console)
    {
        if (await ShowConsoleDialogAsync(console.Name, ConsoleFormModel.From(console), ItemPicturesModel.From(console)) is not { } model)
            return;

        await ExecuteAsync(() => ConsolesApi.UpdateConsoleAsync(console.Key, model.ToUpdateRequest()), $"'{model.Name}' updated.");
    }

    private async Task DeleteConsoleAsync(GetMyConsolesResponse console)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync("Delete",
            $"Are you sure you want to delete '{console.Name}'?", yesText: "Delete", cancelText: "Cancel") == true;

        if (confirmed)
            await ExecuteAsync(() => ConsolesApi.DeleteConsoleAsync(console.Key), $"'{console.Name}' deleted.");
    }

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
        }), $"'{console.Name}' is now part of your collection!");
    }

    /// <summary>Shows the console form; an <paramref name="existing"/> console opens read-only, with its pictures.</summary>
    private async Task<ConsoleFormModel?> ShowConsoleDialogAsync(string title, ConsoleFormModel model, ItemPicturesModel pictures)
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "ReadOnly", !pictures.IsNew },
            { "Pictures", pictures },
            { "OnPicturesChanged", EventCallback.Factory.Create(this, ReloadAsync) },
            { "Platforms", PlatformsInUse() }
        };
        var dialog = await DialogService.ShowAsync<ConsoleDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });

        return await dialog.Result is { Canceled: false, Data: ConsoleFormModel result } ? result : null;
    }

    /// <summary>Reloads the consoles behind an open dialog, e.g. after one of their pictures changed.</summary>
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
            Snackbar.Add("That console no longer exists.", Severity.Warning);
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

    // ---- Filtering and sorting ----

    private enum ConsoleSort { Manufacturer, Name, ReleaseDate, GameCount }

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
                ConsoleSort.Name => consoles.OrderBy(c => c.Name),
                ConsoleSort.ReleaseDate => consoles.OrderBy(c => c.ReleaseDate is null).ThenBy(c => c.ReleaseDate).ThenBy(c => c.Name),
                ConsoleSort.GameCount => consoles.OrderByDescending(GameCount).ThenBy(c => c.Name),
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
