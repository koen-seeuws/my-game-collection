using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Pages;

public partial class Games : IDisposable
{
    [Inject] private GamesApiService GamesApi { get; set; } = default!;
    [Inject] private ConsolesApiService ConsolesApi { get; set; } = default!;
    [Inject] private CurrentUser CurrentUser { get; set; } = default!;
    [Inject] private OpenCollection Collection { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Games> Logger { get; set; } = default!;

    /// <summary>In the order they were added.</summary>
    private IReadOnlyList<GetMyGamesResponse> _games = [];

    private IReadOnlyList<string> _platformsInUse = [];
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
            _platformsInUse = [];
            return;
        }

        _loading = true;
        try
        {
            _games = (await GamesApi.GetMyGamesAsync()).ToList();
            var consoles = await ConsolesApi.GetMyConsolesAsync();

            // Platform names already in use, suggested first when entering a game.
            _platformsInUse = consoles.OrderBy(c => c.Manufacturer).ThenBy(c => c.Name).Select(c => c.Name)
                .Concat(_games.Select(g => g.Platform).Order())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the games.");
            Snackbar.Add($"Could not load the games: {ex.Message}", Severity.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    private Task AddGameAsync() => ShowGameDialogAsync("Add game", new GameFormModel { Status = CollectionStatus.Owned },
        ItemPicturesModel.ForNew(CollectionItemType.Game));

    private Task OpenGameAsync(GetMyGamesResponse game) => ShowGameDialogAsync(game.Title, GameFormModel.From(game),
        ItemPicturesModel.From(game), game);

    private Task<bool> DeleteGameAsync(GetMyGamesResponse game) =>
        ExecuteAsync(() => GamesApi.DeleteGameAsync(game.Key), $"'{game.Title}' deleted.");

    private async Task AcquireGameAsync(GetMyGamesResponse game)
    {
        var parameters = new DialogParameters<AcquireDialog> 
        {
            { d => d.ItemName, game.Title },
            { d => d.AskOrigin, game.Format == GameFormat.Physical }
        };
        var dialog = await DialogService.ShowAsync<AcquireDialog>("Got it!", parameters,
            new DialogOptions { MaxWidth = MaxWidth.ExtraSmall, FullWidth = true });

        if (await dialog.Result is not { Canceled: false, Data: AcquireFormModel model })
            return;

        await ExecuteAsync(() => GamesApi.AcquireGameAsync(game.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{game.Title}' is now part of the collection!");
        await LoadAsync();
    }

    /// <summary>Shows the game form; an <paramref name="existing"/> game opens read-only, with its add-ons and pictures.</summary>
    private Task ShowGameDialogAsync(string title, GameFormModel model, ItemPicturesModel pictures,
        GetMyGamesResponse? existing = null)
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "OnDuplicate", EventCallback.Factory.Create<ItemPicturesModel>(this, copies => ShowGameDialogAsync("Duplicate game", model, copies)) },
            { "ReadOnly", existing is not null },
            { "OnDelete", existing is null ? null : () => DeleteGameAsync(existing) },
            { "GameKey", existing?.Key },
            { "AddOns", existing?.AddOns ?? [] },
            { "OnAddOnsChanged", EventCallback.Factory.Create(this, ReloadAsync) },
            { "Pictures", pictures },
            { "OnSaved", EventCallback.Factory.Create(this, () => ReloadAfterSavingAsync(pictures.ItemKey)) },
            { "Platforms", _platformsInUse },
            { "Companies", _games.SelectMany(g => g.Developers.Concat(g.Publishers)).ToList() }
        };
        return DialogService.ShowAsync<GameDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });
    }

    /// <summary>Reloads the games behind an open dialog, e.g. after one of their add-ons changed.</summary>
    private async Task ReloadAsync()
    {
        await LoadAsync();
        StateHasChanged();
    }

    /// <returns>Whether it worked, or the game no longer exists. Otherwise it can be tried again.</returns>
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
            Snackbar.Add("That game no longer exists.", Severity.Warning);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not change a game.");
            Snackbar.Add($"Something went wrong: {ex.Message}", Severity.Error);
        }

        return false;
    }

    // ---- Filtering and sorting ----

    private enum GameSort { Title, ReleaseDate, RecentlyPurchased, RecentlyAdded, Price, RecentlyCompleted }

    private string? _search;
    private CollectionStatus? _statusFilter;
    private GameFormat? _formatFilter;
    private string? _genreFilter;

    private static string GenreLabel(string? genre) => genre ?? "All genres";

    /// <summary>The genres of the games in the collection, to filter on.</summary>
    private IReadOnlyList<string> GenresInUse =>
        _games.SelectMany(g => g.Genres)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    private static string FormatLabel(GameFormat? format) => format?.ToDisplayName() ?? "All formats";

    /// <summary>Ways to narrow the games down to how many can play, e.g. for a night on the couch.</summary>
    private enum PlayerFilter { Couch, CouchCoop, Online, OnlineCoop, SinglePlayer }

    private PlayerFilter? _playerFilter;

    private static string PlayerFilterLabel(PlayerFilter? filter) => filter switch
    {
        PlayerFilter.Couch => "Couch multiplayer",
        PlayerFilter.CouchCoop => "Couch co-op",
        PlayerFilter.Online => "Online multiplayer",
        PlayerFilter.OnlineCoop => "Online co-op",
        PlayerFilter.SinglePlayer => "Single-player",
        _ => "Any players"
    };

    private static bool MatchesPlayers(GetMyGamesResponse game, PlayerFilter filter) => game.Players is { } players && filter switch
    {
        PlayerFilter.Couch => players.HasLocalMultiplayer,
        PlayerFilter.CouchCoop => players.CouchCoop,
        PlayerFilter.Online => players.HasOnlineMultiplayer,
        PlayerFilter.OnlineCoop => players.OnlineCoop,
        _ => players.SinglePlayer
    };

    /// <summary>Ways to narrow the games down to how far they were played, e.g. the backlog of unplayed games.</summary>
    private enum PlayFilter { Backlog, Playing, OnHold, Dropped, Finished, HundredPercent, NotTracked }

    private PlayFilter? _playFilter;

    private static string PlayFilterLabel(PlayFilter? filter) => filter switch
    {
        PlayFilter.Backlog => "Backlog (not started)",
        PlayFilter.Playing => PlayStatus.Playing.ToDisplayName(),
        PlayFilter.OnHold => PlayStatus.OnHold.ToDisplayName(),
        PlayFilter.Dropped => PlayStatus.Dropped.ToDisplayName(),
        PlayFilter.Finished => "Completed or 100%",
        PlayFilter.HundredPercent => PlayStatus.HundredPercent.ToDisplayName(),
        PlayFilter.NotTracked => "Not tracked",
        _ => "Any play status"
    };

    private static bool MatchesPlay(GetMyGamesResponse game, PlayFilter filter) => filter switch
    {
        PlayFilter.Backlog => game.PlayStatus == PlayStatus.NotStarted,
        PlayFilter.Playing => game.PlayStatus == PlayStatus.Playing,
        PlayFilter.OnHold => game.PlayStatus == PlayStatus.OnHold,
        PlayFilter.Dropped => game.PlayStatus == PlayStatus.Dropped,
        PlayFilter.Finished => game.PlayStatus.IsFinished(),
        PlayFilter.HundredPercent => game.PlayStatus == PlayStatus.HundredPercent,
        _ => game.PlayStatus is null
    };

    private GameSort _sort = GameSort.Title;
    private bool _groupByPlatform;

    private void ClearFilters()
    {
        _search = null;
        _statusFilter = null;
        _formatFilter = null;
        _genreFilter = null;
        _playerFilter = null;
        _playFilter = null;
    }

    private IEnumerable<GetMyGamesResponse> VisibleGames
    {
        get
        {
            var games = _games.Where(MatchesSearch);
            if (_statusFilter is { } status)
                games = games.Where(g => g.Status == status);
            if (_formatFilter is { } format)
                games = games.Where(g => g.Format == format);
            if (_genreFilter is { } genre)
                games = games.Where(g => g.Genres.Contains(genre, StringComparer.OrdinalIgnoreCase));
            if (_playerFilter is { } playerFilter)
                games = games.Where(g => MatchesPlayers(g, playerFilter));
            if (_playFilter is { } playFilter)
                games = games.Where(g => MatchesPlay(g, playFilter));

            return _sort switch
            {
                GameSort.ReleaseDate => games.OrderBy(g => g.ReleaseDate is null).ThenBy(g => g.ReleaseDate).ThenBy(g => g.Title).ThenBy(g => g.Platform),
                GameSort.RecentlyPurchased => games.OrderByDescending(g => g.PurchaseDate ?? DateOnly.MinValue).ThenBy(g => g.Title).ThenBy(g => g.Platform),
                // The ones without a date come last; the list tells in which order those were added.
                GameSort.RecentlyAdded => games.Reverse().OrderByDescending(g => g.AddedAt),
                GameSort.Price => games.OrderByDescending(g => g.PurchasePrice ?? -1).ThenBy(g => g.Title).ThenBy(g => g.Platform),
                // Finished games first, the most recent completion first; finished games without a date after those.
                GameSort.RecentlyCompleted => games.OrderByDescending(g => g.PlayStatus.IsFinished())
                    .ThenByDescending(g => g.CompletedOn ?? DateOnly.MinValue).ThenBy(g => g.Title).ThenBy(g => g.Platform),
                _ => games.OrderBy(g => g.Title, StringComparer.CurrentCultureIgnoreCase).ThenBy(g => g.Platform)
            };
        }
    }

    /// <summary>What is chosen in each of the filters, or null in those that are off.</summary>
    private object?[] FilterValues => [_formatFilter, _genreFilter, _playerFilter, _playFilter];

    private bool MatchesSearch(GetMyGamesResponse game) =>
        string.IsNullOrWhiteSpace(_search)
        || game.Title.Contains(_search, StringComparison.OrdinalIgnoreCase)
        || game.Platform.Contains(_search, StringComparison.OrdinalIgnoreCase)
        || (game.Edition?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false)
        || (game.Series?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false)
        || game.Genres.Any(genre => genre.Contains(_search, StringComparison.OrdinalIgnoreCase))
        || game.Developers.Concat(game.Publishers).Any(company => company.Contains(_search, StringComparison.OrdinalIgnoreCase))
        || game.AddOns.Any(addOn => addOn.Title.Contains(_search, StringComparison.OrdinalIgnoreCase))
        || (game.Notes?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false);

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
