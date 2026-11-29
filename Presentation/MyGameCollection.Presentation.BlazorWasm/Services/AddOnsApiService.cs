using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>AddOnsController</c> (<c>api/add-ons</c>).</summary>
public sealed class AddOnsApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task AddAddOnAsync(AddAddOnCommand command, CancellationToken cancellationToken = default) =>
        PostAsync("api/add-ons", command, cancellationToken);

    public Task UpdateAddOnAsync(UpdateAddOnCommand command, CancellationToken cancellationToken = default) =>
        PutAsync($"api/add-ons/{command.Key}", command, cancellationToken);

    public Task DeleteAddOnAsync(Guid key, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/add-ons/{key}", cancellationToken);

    public Task AcquireAddOnAsync(AcquireAddOnCommand command, CancellationToken cancellationToken = default) =>
        PostAsync($"api/add-ons/{command.Key}/acquire", command, cancellationToken);
}
