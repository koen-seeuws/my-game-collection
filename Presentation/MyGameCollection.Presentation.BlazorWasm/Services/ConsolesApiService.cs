using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Commands.AcquireConsole;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>ConsolesController</c> (<c>api/consoles</c>).</summary>
public sealed class ConsolesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<ConsoleDto>> GetMyConsolesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<ConsoleDto>>("api/consoles", cancellationToken);

    public Task AddConsoleAsync(AddConsoleCommand command, CancellationToken cancellationToken = default) =>
        PostAsync("api/consoles", command, cancellationToken);

    public Task UpdateConsoleAsync(UpdateConsoleCommand command, CancellationToken cancellationToken = default) =>
        PutAsync($"api/consoles/{command.Key}", command, cancellationToken);

    public Task DeleteConsoleAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/consoles/{key}", cancellationToken);

    public Task AcquireConsoleAsync(AcquireConsoleCommand command, CancellationToken cancellationToken = default) =>
        PostAsync($"api/consoles/{command.Key}/acquire", command, cancellationToken);

    /// <summary>The catalog console a game's barcode belongs to; <c>null</c> when the barcode is unknown.</summary>
    public Task<CatalogConsoleDto?> FindConsoleByBarcodeAsync(string barcode, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<CatalogConsoleDto>($"api/consoles/barcodes/{Escape(barcode)}", cancellationToken);
}
