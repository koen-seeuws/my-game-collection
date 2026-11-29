using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.CreateInvite;
using MyGameCollection.Application.Abstractions.Commands.RevokeInvite;
using MyGameCollection.Application.Abstractions.Queries.GetInvites;
using MyGameCollection.Infrastructure.Identity;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>Invite links to create an account; administrators only.</summary>
[ApiController]
[Authorize(Roles = AccountRoles.Admin)]
[Route("api/invites")]
public sealed class InvitesController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public InvitesController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public Task<IReadOnlyList<InviteDto>> GetInvites(CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetInvitesQuery(), cancellationToken);

    [HttpPost]
    public Task<CreatedInviteDto> CreateInvite(CreateInviteCommand command, CancellationToken cancellationToken) =>
        _dispatcher.SendAsync(command, cancellationToken);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RevokeInvite(int id, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new RevokeInviteCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
