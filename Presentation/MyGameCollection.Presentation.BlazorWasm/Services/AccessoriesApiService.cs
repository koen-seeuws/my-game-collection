using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>AccessoriesController</c> (<c>api/accessories</c>).</summary>
public sealed class AccessoriesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<GetMyAccessoriesResponse>> GetMyAccessoriesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<GetMyAccessoriesResponse>>("api/accessories", cancellationToken);

    /// <returns>The new accessory's key.</returns>
    public async Task<Guid> AddAccessoryAsync(AddAccessoryRequest request, CancellationToken cancellationToken = default) =>
        (await PostAsync<AddAccessoryRequest, AddItemResponse>("api/accessories", request, cancellationToken)).Key;

    public Task UpdateAccessoryAsync(Guid key, UpdateAccessoryRequest request, CancellationToken cancellationToken = default) =>
        PutAsync($"api/accessories/{key}", request, cancellationToken);

    public Task DeleteAccessoryAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/accessories/{key}", cancellationToken);

    public Task AcquireAccessoryAsync(Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/accessories/{key}/acquire", request, cancellationToken);
}
