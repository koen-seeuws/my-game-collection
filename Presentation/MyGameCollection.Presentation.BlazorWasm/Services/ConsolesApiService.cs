using Microsoft.AspNetCore.Components;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>ConsolesController</c> (<c>api/consoles</c>).</summary>
public sealed class ConsolesApiService(HttpClient http, NavigationManager navigation, OpenCollection collection)
    : ApiServiceBase(http, navigation)
{
    /// <summary>The consoles in the open collection.</summary>
    public Task<IReadOnlyList<GetMyConsolesResponse>> GetMyConsolesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetMyConsolesResponse>>(collection.Link("api/consoles"), cancellationToken);

    /// <summary>Adds it to the open collection.</summary>
    public Task<AddItemResponse> AddConsoleAsync(AddConsoleRequest request, IReadOnlyList<NewPicture> pictures, CancellationToken cancellationToken = default) =>
        PostWithPicturesAsync<AddConsoleRequest, AddItemResponse>(collection.Link("api/consoles"), request, pictures, cancellationToken);

    public Task UpdateConsoleAsync(Guid key, UpdateConsoleRequest request, IReadOnlyList<NewPicture> pictures,
        CancellationToken cancellationToken = default) =>
        PutWithPicturesAsync($"api/consoles/{key}", request, pictures, cancellationToken);

    public Task DeleteConsoleAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/consoles/{key}", cancellationToken);

    public Task AcquireConsoleAsync(Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/consoles/{key}/acquire", request, cancellationToken);

    /// <summary>The catalog console a game's barcode belongs to; <c>null</c> when the barcode is unknown.</summary>
    public Task<FindConsoleByBarcodeResponse?> FindConsoleByBarcodeAsync(string barcode, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<FindConsoleByBarcodeResponse>($"api/consoles/barcodes/{Escape(barcode)}", cancellationToken);
}
