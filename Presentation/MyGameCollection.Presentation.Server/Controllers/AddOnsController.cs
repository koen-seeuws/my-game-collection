using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The add-ons (DLC, expansions, packs) of the games in the signed-in user's collection.</summary>
/// <remarks>Add-ons are read with their game, through <see cref="GamesController.GetMyGames"/>.</remarks>
[ApiController]
[Authorize]
[Route("api/add-ons")]
public sealed class AddOnsController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public AddOnsController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpPost]
    public async Task<IActionResult> AddAddOn(AddAddOnCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command, cancellationToken);
        return NoContent();
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateAddOn(Guid key, UpdateAddOnCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteAddOn(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteAddOnCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireAddOn(Guid key, AcquireAddOnCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }
}
