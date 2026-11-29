using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Queries.GetUsers;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>UsersController</c> (<c>api/users</c>); administrators only.</summary>
public sealed class UsersApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<UserDto>>("api/users", cancellationToken);
}
