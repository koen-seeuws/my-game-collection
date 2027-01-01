using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Security;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Pages;

public partial class Accessories : IDisposable
{
    [Inject] private ConsolesApiService ConsolesApi { get; set; } = default!;
    [Inject] private AccessoriesApiService AccessoriesApi { get; set; } = default!;
    [Inject] private CurrentUser CurrentUser { get; set; } = default!;
    [Inject] private OpenCollection Collection { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Accessories> Logger { get; set; } = default!;

    /// <summary>In the order they were added.</summary>
    private IReadOnlyList<GetMyAccessoriesResponse> _accessories = [];

    /// <summary>The user's consoles, whose names are suggested first as the system an accessory works with.</summary>
    private IReadOnlyList<GetMyConsolesResponse> _consoles = [];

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
            _accessories = [];
            _consoles = [];
            return;
        }

        _loading = true;
        try
        {
            _accessories = (await AccessoriesApi.GetMyAccessoriesAsync()).ToList();
            _consoles = (await ConsolesApi.GetMyConsolesAsync()).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the accessories.");
            Snackbar.Add($"Could not load the accessories: {ex.Message}", Severity.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    /// <summary>The systems the accessories are for, alphabetically, for the filter.</summary>
    private IEnumerable<string> Platforms =>
        _accessories.Select(a => a.Platform)
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase);

    /// <summary>Platform names already in use, suggested first when entering an accessory.</summary>
    private List<string> PlatformsInUse() =>
        _consoles.OrderBy(c => c.Manufacturer).ThenBy(c => c.Name).Select(c => c.Name)
            .Concat(Platforms)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private Task AddAccessoryAsync() => ShowAccessoryDialogAsync("Add accessory", new AccessoryFormModel { Status = CollectionStatus.Owned },
        ItemPicturesModel.ForNew(CollectionItemType.Accessory));

    private Task OpenAccessoryAsync(GetMyAccessoriesResponse accessory) => ShowAccessoryDialogAsync(accessory.Name, AccessoryFormModel.From(accessory),
        ItemPicturesModel.From(accessory), () => DeleteAccessoryAsync(accessory));

    private Task<bool> DeleteAccessoryAsync(GetMyAccessoriesResponse accessory) =>
        ExecuteAsync(() => AccessoriesApi.DeleteAccessoryAsync(accessory.Key), $"'{accessory.Name}' deleted.");

    private async Task AcquireAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        var parameters = new DialogParameters<AcquireDialog> { { d => d.ItemName, accessory.Name } };
        var dialog = await DialogService.ShowAsync<AcquireDialog>("Got it!", parameters,
            new DialogOptions { MaxWidth = MaxWidth.ExtraSmall, FullWidth = true });

        if (await dialog.Result is not { Canceled: false, Data: AcquireFormModel model })
            return;

        await ExecuteAsync(() => AccessoriesApi.AcquireAccessoryAsync(accessory.Key, new AcquireItemRequest
        {
            PurchaseDate = DateOnly.FromDateTime(model.PurchaseDate ?? DateTime.Today),
            PurchasePrice = model.PurchasePrice,
            PurchaseOrigin = model.PurchaseOrigin
        }), $"'{accessory.Name}' is now part of the collection!");
        await LoadAsync();
    }

    /// <summary>Shows the accessory form; an existing accessory opens read-only, with its pictures.</summary>
    private Task ShowAccessoryDialogAsync(string title, AccessoryFormModel model, ItemPicturesModel pictures,
        Func<Task<bool>>? onDelete = null)
    {
        var parameters = new DialogParameters<AccessoryDialog>
        {
            { d => d.Model, model },
            { d => d.OnDuplicate, EventCallback.Factory.Create<ItemPicturesModel>(this, copies =>
                ShowAccessoryDialogAsync("Duplicate accessory", model, copies)) },
            { d => d.ReadOnly, !pictures.IsNew },
            { d => d.OnDelete, onDelete },
            { d => d.Pictures, pictures },
            { d => d.OnSaved, EventCallback.Factory.Create(this, () => ReloadAfterSavingAsync(pictures.ItemKey)) },
            { d => d.Platforms, PlatformsInUse() },
            { d => d.Manufacturers, _accessories.Select(a => a.Manufacturer).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList() }
        };
        return DialogService.ShowAsync<AccessoryDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });
    }

    /// <returns>Whether it worked, or the accessory no longer exists. Otherwise it can be tried again.</returns>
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
            Snackbar.Add("That accessory no longer exists.", Severity.Warning);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            Snackbar.Add(ex.Message, Severity.Warning);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not change an accessory.");
            Snackbar.Add($"Something went wrong: {ex.Message}", Severity.Error);
        }

        return false;
    }

    // ---- Filtering and sorting ----

    private enum AccessorySort { Platform, Type, Name, RecentlyBought, RecentlyAdded }

    /// <summary>The platform filter value for accessories that work with any system.</summary>
    private const string AnySystem = "\0any";

    private string? _search;
    private CollectionStatus? _statusFilter;
    private AccessoryType? _typeFilter;
    private string? _platformFilter;
    private AccessorySort _sort = AccessorySort.Platform;

    private void ClearFilters()
    {
        _search = null;
        _statusFilter = null;
        _typeFilter = null;
        _platformFilter = null;
    }

    private IEnumerable<GetMyAccessoriesResponse> VisibleAccessories
    {
        get
        {
            var accessories = _accessories.Where(MatchesSearch);
            if (_statusFilter is { } status)
                accessories = accessories.Where(a => a.Status == status);
            if (_typeFilter is { } type)
                accessories = accessories.Where(a => a.Type == type);
            if (_platformFilter is { } platform)
                accessories = accessories.Where(a => platform == AnySystem
                    ? a.Platform is null
                    : string.Equals(a.Platform, platform, StringComparison.OrdinalIgnoreCase));

            return _sort switch
            {
                AccessorySort.Type => accessories.OrderBy(a => a.Type).ThenBy(a => a.Platform is null).ThenBy(a => a.Platform).ThenBy(a => a.Name),
                AccessorySort.Name => accessories.OrderBy(a => a.Name),
                AccessorySort.RecentlyBought => accessories.OrderBy(a => a.PurchaseDate is null).ThenByDescending(a => a.PurchaseDate).ThenBy(a => a.Name),
                // The ones without a date come last; the list tells in which order those were added.
                AccessorySort.RecentlyAdded => accessories.Reverse().OrderByDescending(a => a.AddedAt),
                _ => accessories.OrderBy(a => a.Platform is null).ThenBy(a => a.Platform).ThenBy(a => a.Type).ThenBy(a => a.Name)
            };
        }
    }

    private static string Subtitle(GetMyAccessoriesResponse accessory) =>
        string.Join(" · ", new[] { accessory.Platform ?? "Any system", accessory.Manufacturer }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>What is chosen in each of the filters, or null in those that are off.</summary>
    private object?[] FilterValues => [_typeFilter, _platformFilter];

    private bool MatchesSearch(GetMyAccessoriesResponse accessory) =>
        string.IsNullOrWhiteSpace(_search)
        || new[] { accessory.Name, accessory.Platform, accessory.Manufacturer, accessory.Model, accessory.Colour, accessory.Notes }
            .Any(text => text?.Contains(_search, StringComparison.OrdinalIgnoreCase) ?? false);

    private void OnUserChanged() => InvokeAsync(async () =>
    {
        await LoadAsync();
        StateHasChanged();
    });

    public void Dispose() => CurrentUser.Changed -= OnUserChanged;
}
