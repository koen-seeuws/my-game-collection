using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Commands.UpdateAccessory;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>AccessoriesController</c> (<c>api/accessories</c>).</summary>
public sealed class AccessoriesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<AccessoryDto>> GetMyAccessoriesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<AccessoryDto>>("api/accessories", cancellationToken);

    public Task AddAccessoryAsync(AddAccessoryCommand command, CancellationToken cancellationToken = default) =>
        PostAsync("api/accessories", command, cancellationToken);

    public Task UpdateAccessoryAsync(UpdateAccessoryCommand command, CancellationToken cancellationToken = default) =>
        PutAsync($"api/accessories/{command.Key}", command, cancellationToken);

    public Task DeleteAccessoryAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/accessories/{key}", cancellationToken);

    public Task AcquireAccessoryAsync(AcquireAccessoryCommand command, CancellationToken cancellationToken = default) =>
        PostAsync($"api/accessories/{command.Key}/acquire", command, cancellationToken);
}
