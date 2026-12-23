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
    [Inject] private NewPicturesService NewPictures { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private IReadOnlyList<GetMyAccessoriesResponse> _accessories = [];

    /// <summary>The user's consoles, whose names are suggested first as the system an accessory works with.</summary>
    private IReadOnlyList<GetMyConsolesResponse> _consoles = [];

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
            Snackbar.Add($"Could not load your accessories: {ex.Message}", Severity.Error);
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
        _consoles.Select(c => c.Name)
            .Concat(Platforms)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private async Task AddAccessoryAsync()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Accessory);
        if (await ShowAccessoryDialogAsync("Add accessory", new AccessoryFormModel { Status = CollectionStatus.Owned }, pictures) is not { } model)
            return;

        await ExecuteAsync(async () => await NewPictures.AddAsync(pictures, await AccessoriesApi.AddAccessoryAsync(model.ToAddRequest()), model.Name),
            $"'{model.Name}' added.");
    }

    private async Task OpenAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        if (await ShowAccessoryDialogAsync(accessory.Name, AccessoryFormModel.From(accessory), ItemPicturesModel.From(accessory)) is not { } model)
            return;

        await ExecuteAsync(() => AccessoriesApi.UpdateAccessoryAsync(accessory.Key, model.ToUpdateRequest()), $"'{model.Name}' updated.");
    }

    private async Task DeleteAccessoryAsync(GetMyAccessoriesResponse accessory)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync("Delete",
            $"Are you sure you want to delete '{accessory.Name}'?", yesText: "Delete", cancelText: "Cancel") == true;

        if (confirmed)
            await ExecuteAsync(() => AccessoriesApi.DeleteAccessoryAsync(accessory.Key), $"'{accessory.Name}' deleted.");
    }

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
        }), $"'{accessory.Name}' is now part of your collection!");
    }

    /// <summary>Shows the accessory form; an <paramref name="existing"/> accessory opens read-only, with its pictures.</summary>
    private async Task<AccessoryFormModel?> ShowAccessoryDialogAsync(string title, AccessoryFormModel model, ItemPicturesModel pictures)
    {
        var parameters = new DialogParameters<AccessoryDialog>
        {
            { d => d.Model, model },
            { d => d.ReadOnly, !pictures.IsNew },
            { d => d.Pictures, pictures },
            { d => d.OnPicturesChanged, EventCallback.Factory.Create(this, ReloadAsync) },
            { d => d.Platforms, PlatformsInUse() },
            { d => d.Manufacturers, _accessories.Select(a => a.Manufacturer).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList() }
        };
        var dialog = await DialogService.ShowAsync<AccessoryDialog>(title, parameters,
            new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true });

        return await dialog.Result is { Canceled: false, Data: AccessoryFormModel result } ? result : null;
    }

    /// <summary>Reloads the accessories behind an open dialog, e.g. after one of their pictures changed.</summary>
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
            Snackbar.Add("That accessory no longer exists.", Severity.Warning);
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

    private enum AccessorySort { Platform, Type, Name, RecentlyBought }

    /// <summary>The platform filter value for accessories that work with any system.</summary>
    private const string AnySystem = "\0any";

    private string? _search;
    private CollectionStatus? _statusFilter;
    private AccessoryType? _typeFilter;
    private string? _platformFilter;
    private AccessorySort _sort = AccessorySort.Platform;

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
                _ => accessories.OrderBy(a => a.Platform is null).ThenBy(a => a.Platform).ThenBy(a => a.Type).ThenBy(a => a.Name)
            };
        }
    }

    private static string Subtitle(GetMyAccessoriesResponse accessory) =>
        string.Join(" · ", new[] { accessory.Platform ?? "Any system", accessory.Manufacturer }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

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
