using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Commands.CreateInvite;
using MyGameCollection.Application.Abstractions.Queries.GetInvites;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>InvitesController</c> (<c>api/invites</c>); administrators only.</summary>
public sealed class InvitesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<InviteDto>> GetInvitesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<InviteDto>>("api/invites", cancellationToken);

    public Task<CreatedInviteDto> CreateInviteAsync(CreateInviteCommand command, CancellationToken cancellationToken = default) =>
        PostAsync<CreateInviteCommand, CreatedInviteDto>("api/invites", command, cancellationToken);

    public Task RevokeInviteAsync(int id, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/invites/{id}", cancellationToken);
}
