using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.AddOns;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api.Mapping;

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
    public async Task<IActionResult> AddAddOn(AddAddOnRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return NoContent();
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateAddOn(Guid key, UpdateAddOnRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteAddOn(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteAddOnCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireAddOn(Guid key, AcquireItemRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToAcquireAddOnCommand(key), cancellationToken);
        return NoContent();
    }
}
