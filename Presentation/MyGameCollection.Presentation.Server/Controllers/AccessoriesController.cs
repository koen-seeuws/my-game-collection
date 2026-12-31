using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Accessories;
using MyGameCollection.Presentation.Contracts.Pictures;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The accessories (controllers, memory cards, figures...) in the signed-in user's collection and wishlist, or in one that is shared with them (<c>?collection=</c>).</summary>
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
    public async Task<IReadOnlyList<GetMyAccessoriesResponse>> GetMyAccessories([FromQuery(Name = "collection")] string? collectionKey,
        CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyAccessoriesQuery { CollectionKey = collectionKey }, cancellationToken)).Select(accessory => accessory.ToResponse()).ToList();

    /// <summary>Adds an accessory, with its pictures.</summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ItemUpload.MaxRequestBytes)]
    public async Task<AddItemResponse> AddAccessory([FromJsonPart(ItemUpload.ItemPart)] AddAccessoryRequest request,
        [FromForm(Name = ItemUpload.PicturesPart)] List<IFormFile>? pictures, [FromQuery(Name = "collection")] string? collectionKey,
        CancellationToken cancellationToken)
    {
        var added = await _dispatcher.SendAsync(request.ToCommand(collectionKey, await pictures.ReadAllAsync(cancellationToken)), cancellationToken);
        return new AddItemResponse { Key = added.Key };
    }

    /// <summary>Changes an accessory and its pictures.</summary>
    [HttpPut("{key:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ItemUpload.MaxRequestBytes)]
    public async Task<IActionResult> UpdateAccessory(Guid key, [FromJsonPart(ItemUpload.ItemPart)] UpdateAccessoryRequest request,
        [FromForm(Name = ItemUpload.PicturesPart)] List<IFormFile>? pictures, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key, await pictures.ReadAllAsync(cancellationToken)), cancellationToken);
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
