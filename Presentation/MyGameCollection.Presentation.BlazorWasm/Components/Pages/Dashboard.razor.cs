using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Pages;

public partial class Dashboard : IDisposable
{
    [Inject] private GamesApiService GamesApi { get; set; } = default!;
    [Inject] private ConsolesApiService ConsolesApi { get; set; } = default!;
    [Inject] private CollectionApiService CollectionApi { get; set; } = default!;
    [Inject] private CurrentUser CurrentUser { get; set; } = default!;
    [Inject] private PictureChangesService PictureChanges { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    // The chart shows the biggest platforms; the rest are added up as "Other".
    private const int MaxChartSlices = 7;

    private GetMyCollectionSummaryResponse? _summary;
    private string[] _chartLabels = [];
    private double[] _chartValues = [];
    private List<ChartSeries<double>> _chartSeries = [];

    // Neon slices that match the app's sci-fi theme (8 = MaxChartSlices + "Other").
    private readonly DonutChartOptions _chartOptions = new()
    {
        ChartPalette = ["#22D3EE", "#F472D0", "#A78BFA", "#2EF2A2", "#FFC94D", "#38BDF8", "#FF7A59", "#5B6B8C"]
    };

    private bool IsEmpty => _summary is
    {
        OwnedGames: 0, WishlistGames: 0, OwnedConsoles: 0, WishlistConsoles: 0, OwnedAccessories: 0, WishlistAccessories: 0
    };

    /// <summary>"on 3 platforms · 4 add-ons".</summary>
    private string GamesDetail =>
        $"on {_summary!.Platforms.Count(p => p.OwnedGames > 0)} platforms"
        + (_summary.OwnedAddOns > 0 ? $" · {DisplayNames.AddOns(_summary.OwnedAddOns)}" : "");

    /// <summary>"+ 7 accessories", when there are any.</summary>
    private string? ConsolesDetail =>
        _summary!.OwnedAccessories > 0 ? $"+ {DisplayNames.Accessories(_summary.OwnedAccessories)}" : null;

    /// <summary>"2 games, 1 console" plus the add-ons and accessories, when there are any.</summary>
    private string WishlistDetail =>
        $"{_summary!.WishlistGames} games, {_summary.WishlistConsoles} consoles"
        + (_summary.WishlistAddOns > 0 ? $", {DisplayNames.AddOns(_summary.WishlistAddOns)}" : "")
        + (_summary.WishlistAccessories > 0 ? $", {DisplayNames.Accessories(_summary.WishlistAccessories)}" : "");

    /// <summary>The owned games that have a play status; the others are not tracked.</summary>
    private int TrackedGames => _summary!.OwnedGamesByPlayStatus.Values.Sum();

    /// <summary>"12 of 40 owned games finished · 5 not tracked".</summary>
    private string PlayProgressDetail
    {
        get
        {
            var finished = _summary!.OwnedGamesByPlayStatus.GetValueOrDefault(PlayStatus.Completed)
                           + _summary.OwnedGamesByPlayStatus.GetValueOrDefault(PlayStatus.HundredPercent);
            var untracked = _summary.OwnedGames - TrackedGames;
            return $"{finished} of {TrackedGames} tracked games finished"
                   + (untracked > 0 ? $" · {untracked} not tracked" : "");
        }
    }

    protected override async Task OnInitializedAsync()
    {
        CurrentUser.Changed += OnUserChanged;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (!CurrentUser.IsSignedIn)
        {
            _summary = null;
            return;
        }

        try
        {
            await LoadSummaryAsync();
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Could not load your collection: {ex.Message}", Severity.Error);
        }
    }

    private async Task LoadSummaryAsync()
    {
        _summary = await CollectionApi.GetMyCollectionSummaryAsync();

        var withGames = _summary.Platforms.Where(p => p.OwnedGames > 0).ToList();
        var slices = withGames.Take(MaxChartSlices).Select(p => (p.Platform, Count: p.OwnedGames)).ToList();
        var other = withGames.Skip(MaxChartSlices).Sum(p => p.OwnedGames);
        if (other > 0)
            slices.Add(("Other", other));

        _chartLabels = slices.Select(s => s.Platform).ToArray();
        _chartValues = slices.Select(s => (double)s.Count).ToArray();
        _chartSeries = _chartValues.AsChartDataSet();
    }

    private async Task AddGameAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        if (await ShowFormDialogAsync<GameDialog, GameFormModel>("Add game",
                new GameFormModel { Status = CollectionStatus.Owned }, pictures) is not { } model)
            return;

        await ExecuteAsync(async () => await PictureChanges.SaveAsync(pictures, await GamesApi.AddGameAsync(model.ToAddRequest()), model.Title),
            $"'{model.Title}' added.");
    }

    private async Task AddConsoleAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Console);
        if (await ShowFormDialogAsync<ConsoleDialog, ConsoleFormModel>("Add console",
                new ConsoleFormModel { Status = CollectionStatus.Owned }, pictures) is not { } model)
            return;

        await ExecuteAsync(async () => await PictureChanges.SaveAsync(pictures, await ConsolesApi.AddConsoleAsync(model.ToAddRequest()), model.Name),
            $"'{model.Name}' added.");
    }

    private async Task<TModel?> ShowFormDialogAsync<TDialog, TModel>(string title, TModel model, ItemPicturesModel pictures)
        where TDialog : ComponentBase where TModel : class
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "Pictures", pictures },
            // Platform names already in use, suggested first when entering a game or console.
            { "Platforms", _summary?.Platforms.Select(p => p.Platform).ToList() ?? [] }
        };
        var dialog = await DialogService.ShowAsync<TDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });

        return await dialog.Result is { Canceled: false, Data: TModel result } ? result : null;
    }

    private async Task ExecuteAsync(Func<Task> call, string successMessage)
    {
        try
        {
            await call();
            Snackbar.Add(successMessage, Severity.Success);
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

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
