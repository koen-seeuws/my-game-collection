using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>ConsolesController</c> (<c>api/consoles</c>).</summary>
public sealed class ConsolesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<GetMyConsolesResponse>> GetMyConsolesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetMyConsolesResponse>>("api/consoles", cancellationToken);

    /// <returns>The new console's key.</returns>
    public async Task<Guid> AddConsoleAsync(AddConsoleRequest request, CancellationToken cancellationToken = default) =>
        (await PostAsync<AddConsoleRequest, AddItemResponse>("api/consoles", request, cancellationToken)).Key;

    public Task UpdateConsoleAsync(Guid key, UpdateConsoleRequest request, CancellationToken cancellationToken = default) =>
        PutAsync($"api/consoles/{key}", request, cancellationToken);

    public Task DeleteConsoleAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/consoles/{key}", cancellationToken);

    public Task AcquireConsoleAsync(Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/consoles/{key}/acquire", request, cancellationToken);

    /// <summary>The catalog console a game's barcode belongs to; <c>null</c> when the barcode is unknown.</summary>
    public Task<FindConsoleByBarcodeResponse?> FindConsoleByBarcodeAsync(string barcode, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<FindConsoleByBarcodeResponse>($"api/consoles/barcodes/{Escape(barcode)}", cancellationToken);
}
