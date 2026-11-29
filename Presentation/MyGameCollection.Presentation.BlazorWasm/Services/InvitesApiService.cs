using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>InvitesController</c> (<c>api/invites</c>); administrators only.</summary>
public sealed class InvitesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<IReadOnlyList<InviteResponse>> GetInvitesAsync(CancellationToken cancellationToken = default) =>
        GetAsync<IReadOnlyList<InviteResponse>>("api/invites", cancellationToken);

    public Task<CreatedInviteResponse> CreateInviteAsync(CreateInviteRequest request, CancellationToken cancellationToken = default) =>
        PostAsync<CreateInviteRequest, CreatedInviteResponse>("api/invites", request, cancellationToken);

    public Task RevokeInviteAsync(int id, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/invites/{id}", cancellationToken);
}
