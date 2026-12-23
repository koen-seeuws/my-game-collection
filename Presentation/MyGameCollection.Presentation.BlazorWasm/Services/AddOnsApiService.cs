using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>AddOnsController</c> (<c>api/games/{game}/add-ons</c>).</summary>
public sealed class AddOnsApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task AddAddOnAsync(Guid gameKey, AddAddOnRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/games/{gameKey}/add-ons", request, cancellationToken);

    public Task UpdateAddOnAsync(Guid gameKey, Guid key, UpdateAddOnRequest request, CancellationToken cancellationToken = default) =>
        PutAsync($"api/games/{gameKey}/add-ons/{key}", request, cancellationToken);

    public Task DeleteAddOnAsync(Guid gameKey, Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/games/{gameKey}/add-ons/{key}", cancellationToken);

    public Task AcquireAddOnAsync(Guid gameKey, Guid key, AcquireItemRequest request, CancellationToken cancellationToken = default) =>
        PostAsync($"api/games/{gameKey}/add-ons/{key}/acquire", request, cancellationToken);
}
