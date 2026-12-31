using Microsoft.AspNetCore.Components;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>GamesController</c> (<c>api/games</c>).</summary>
public sealed class GamesApiService(HttpClient http, NavigationManager navigation, OpenCollection collection)
    : ApiServiceBase(http, navigation)
{
    /// <summary>The games in the open collection.</summary>
    public Task<IReadOnlyList<GetMyGamesResponse>> GetMyGamesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetMyGamesResponse>>(collection.Link("api/games"), cancellationToken);

    /// <summary>Adds it to the open collection.</summary>
    public Task<AddItemResponse> AddGameAsync(AddGameRequest request, IReadOnlyList<NewPicture> pictures, CancellationToken cancellationToken = default) =>
        PostWithPicturesAsync<AddGameRequest, AddItemResponse>(collection.Link("api/games"), request, pictures, cancellationToken);

    public Task UpdateGameAsync(Guid key, UpdateGameRequest request, IReadOnlyList<NewPicture> pictures,
        CancellationToken cancellationToken = default) =>
        PutWithPicturesAsync($"api/games/{key}", request, pictures, cancellationToken);

    public Task DeleteGameAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/games/{key}", cancellationToken);

    public Task AcquireGameAsync(Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/games/{key}/acquire", request, cancellationToken);

    /// <summary>The catalog game printed on the box with this barcode; <c>null</c> when the barcode is unknown.</summary>
    public Task<FindGameByBarcodeResponse?> FindGameByBarcodeAsync(string barcode, CancellationToken cancellationToken = default) =>
        GetOrDefaultAsync<FindGameByBarcodeResponse>($"api/games/barcodes/{Escape(barcode)}", cancellationToken);

    public Task SubmitGameBarcodeAsync(SubmitGameBarcodeRequest request, CancellationToken cancellationToken = default) =>
        PostAsync("api/games/barcodes", request, cancellationToken);
}
