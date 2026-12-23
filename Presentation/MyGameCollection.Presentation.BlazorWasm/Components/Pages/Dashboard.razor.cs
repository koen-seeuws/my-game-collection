using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Pages;

public partial class Dashboard : IDisposable
{
    [Inject] private CollectionApiService CollectionApi { get; set; } = default!;
    [Inject] private CurrentUser CurrentUser { get; set; } = default!;
    [Inject] private OpenCollection Collection { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Dashboard> Logger { get; set; } = default!;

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

    /// <summary>Not for somebody who may not see prices.</summary>
    private bool ShowsTotal => _summary!.TotalSpent is not null;

    /// <summary>On a wide screen the figures fill one row, with or without the total.</summary>
    private int StatWidth => ShowsTotal ? 3 : 4;

    /// <summary>"on 3 platforms · 4 add-ons".</summary>
    private string GamesDetail =>
        $"on {DisplayNames.Count(_summary!.Platforms.Count(p => p.OwnedGames > 0), "platform")}"
        + (_summary.OwnedAddOns > 0 ? $" · {DisplayNames.AddOns(_summary.OwnedAddOns)}" : "");

    /// <summary>"+ 7 accessories", when there are any.</summary>
    private string? ConsolesDetail =>
        _summary!.OwnedAccessories > 0 ? $"+ {DisplayNames.Accessories(_summary.OwnedAccessories)}" : null;

    /// <summary>"2 games, 1 console" plus the add-ons and accessories, when there are any.</summary>
    private string WishlistDetail =>
        $"{DisplayNames.Count(_summary!.WishlistGames, "game")}, {DisplayNames.Count(_summary.WishlistConsoles, "console")}"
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
            Logger.LogError(ex, "Could not load the collection.");
            Snackbar.Add($"Could not load the collection: {ex.Message}", Severity.Error);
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

    private Task AddGameAsync() => ShowFormDialogAsync<GameDialog>("Add game",
        new GameFormModel { Status = CollectionStatus.Owned }, ItemPicturesModel.ForNew(CollectionItemType.Game));

    private Task AddConsoleAsync() => ShowFormDialogAsync<ConsoleDialog>("Add console",
        new ConsoleFormModel { Status = CollectionStatus.Owned }, ItemPicturesModel.ForNew(CollectionItemType.Console));

    private Task ShowFormDialogAsync<TDialog>(string title, object model, ItemPicturesModel pictures) where TDialog : FormDialogBase
    {
        var parameters = new DialogParameters
        {
            { "Model", model },
            { "Pictures", pictures },
            { "OnSaved", EventCallback.Factory.Create(this, LoadAsync) },
            // Platform names already in use, suggested first when entering a game or console.
            { "Platforms", _summary?.Platforms.Select(p => p.Platform).ToList() ?? [] }
        };
        return DialogService.ShowAsync<TDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });
    }

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
