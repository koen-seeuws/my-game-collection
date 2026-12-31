using Microsoft.AspNetCore.Components;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>AccessoriesController</c> (<c>api/accessories</c>).</summary>
public sealed class AccessoriesApiService(HttpClient http, NavigationManager navigation, OpenCollection collection)
    : ApiServiceBase(http, navigation)
{
    /// <summary>The accessories in the open collection.</summary>
    public Task<IReadOnlyList<GetMyAccessoriesResponse>> GetMyAccessoriesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetMyAccessoriesResponse>>(collection.Link("api/accessories"), cancellationToken);

    /// <summary>Adds it to the open collection.</summary>
    public Task<AddItemResponse> AddAccessoryAsync(AddAccessoryRequest request, IReadOnlyList<NewPicture> pictures, CancellationToken cancellationToken = default) =>
        PostWithPicturesAsync<AddAccessoryRequest, AddItemResponse>(collection.Link("api/accessories"), request, pictures, cancellationToken);

    public Task UpdateAccessoryAsync(Guid key, UpdateAccessoryRequest request, IReadOnlyList<NewPicture> pictures,
        CancellationToken cancellationToken = default) =>
        PutWithPicturesAsync($"api/accessories/{key}", request, pictures, cancellationToken);

    public Task DeleteAccessoryAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/accessories/{key}", cancellationToken);

    public Task AcquireAccessoryAsync(Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/accessories/{key}/acquire", request, cancellationToken);
}
