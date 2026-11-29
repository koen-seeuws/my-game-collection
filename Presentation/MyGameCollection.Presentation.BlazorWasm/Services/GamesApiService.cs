using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Commands.AcquireGame;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Commands.SubmitGameBarcode;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>GamesController</c> (<c>api/games</c>).</summary>
public sealed class GamesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<GameDto>> GetMyGamesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GameDto>>("api/games", cancellationToken);

    public Task AddGameAsync(AddGameCommand command, CancellationToken cancellationToken = default) =>
        PostAsync("api/games", command, cancellationToken);

    public Task UpdateGameAsync(UpdateGameCommand command, CancellationToken cancellationToken = default) =>
        PutAsync($"api/games/{command.Key}", command, cancellationToken);

    public Task DeleteGameAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/games/{key}", cancellationToken);

    public Task AcquireGameAsync(AcquireGameCommand command, CancellationToken cancellationToken = default) =>
        PostAsync($"api/games/{command.Key}/acquire", command, cancellationToken);

    /// <summary>The catalog game printed on the box with this barcode; <c>null</c> when the barcode is unknown.</summary>
    public Task<BarcodeGameDto?> FindGameByBarcodeAsync(string barcode, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<BarcodeGameDto>($"api/games/barcodes/{Escape(barcode)}", cancellationToken);

    public Task SubmitGameBarcodeAsync(SubmitGameBarcodeCommand command, CancellationToken cancellationToken = default) =>
        PostAsync("api/games/barcodes", command, cancellationToken);
}
