using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>AddOnsController</c> (<c>api/add-ons</c>).</summary>
public sealed class AddOnsApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task AddAddOnAsync(AddAddOnRequest request, CancellationToken cancellationToken = default) =>
        PostAsync("api/add-ons", request, cancellationToken);

    public Task UpdateAddOnAsync(Guid key, UpdateAddOnRequest request, CancellationToken cancellationToken = default) =>
        PutAsync($"api/add-ons/{key}", request, cancellationToken);

    public Task DeleteAddOnAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/add-ons/{key}", cancellationToken);

    public Task AcquireAddOnAsync(Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/add-ons/{key}/acquire", request, cancellationToken);
}
