using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Accessories;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api.Mapping;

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
    public async Task<IReadOnlyList<GetMyAccessoriesResponse>> GetMyAccessories(CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyAccessoriesQuery(), cancellationToken)).Select(accessory => accessory.ToResponse()).ToList();

    [HttpPost]
    public async Task<AddItemResponse> AddAccessory(AddAccessoryRequest request, CancellationToken cancellationToken)
    {
        var reply = await _dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return new AddItemResponse { Key = reply.Key };
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateAccessory(Guid key, UpdateAccessoryRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteAccessory(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteAccessoryCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireAccessory(Guid key, AcquireItemRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToAcquireAccessoryCommand(key), cancellationToken);
        return NoContent();
    }
}
