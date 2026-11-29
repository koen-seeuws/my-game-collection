using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Commands.UpdateAccessory;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The accessories (controllers, memory cards, figures...) in the signed-in user's collection and wishlist.</summary>
[ApiController]
[Authorize]
[Route("api/accessories")]
public sealed class AccessoriesController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public AccessoriesController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public Task<IEnumerable<AccessoryDto>> GetMyAccessories(CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetMyAccessoriesQuery(), cancellationToken);

    [HttpPost]
    public async Task<IActionResult> AddAccessory(AddAccessoryCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command, cancellationToken);
        return NoContent();
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateAccessory(Guid key, UpdateAccessoryCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteAccessory(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteAccessoryCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireAccessory(Guid key, AcquireAccessoryCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }
}
