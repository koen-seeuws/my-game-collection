using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Queries.FindConsoleByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Presentation.Contracts.Pictures;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The consoles in the signed-in user's collection and wishlist, or in one that is shared with them (<c>?collection=</c>), and finding consoles by a barcode.</summary>
[ApiController]
[Authorize]
[Route("api/consoles")]
public sealed class ConsolesController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public ConsolesController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public async Task<IReadOnlyList<GetMyConsolesResponse>> GetMyConsoles([FromQuery(Name = "collection")] string? collectionKey,
        CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyConsolesQuery { CollectionKey = collectionKey }, cancellationToken)).Select(console => console.ToResponse()).ToList();

    /// <summary>Adds a console, with its pictures.</summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ItemUpload.MaxRequestBytes)]
    public async Task<AddItemResponse> AddConsole([FromJsonPart(ItemUpload.ItemPart)] AddConsoleRequest request,
        [FromForm(Name = ItemUpload.PicturesPart)] List<IFormFile>? pictures, [FromQuery(Name = "collection")] string? collectionKey,
        CancellationToken cancellationToken)
    {
        var added = await _dispatcher.SendAsync(request.ToCommand(collectionKey, await pictures.ReadAllAsync(cancellationToken)), cancellationToken);
        return new AddItemResponse { Key = added.Key };
    }

    /// <summary>Changes a console and its pictures.</summary>
    [HttpPut("{key:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ItemUpload.MaxRequestBytes)]
    public async Task<IActionResult> UpdateConsole(Guid key, [FromJsonPart(ItemUpload.ItemPart)] UpdateConsoleRequest request,
        [FromForm(Name = ItemUpload.PicturesPart)] List<IFormFile>? pictures, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key, await pictures.ReadAllAsync(cancellationToken)), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteConsole(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteConsoleCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireConsole(Guid key, AcquireItemRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToAcquireConsoleCommand(key), cancellationToken);
        return NoContent();
    }

    /// <summary>The catalog console a game's barcode belongs to; 204 No Content when the barcode is unknown.</summary>
    [HttpGet("barcodes/{barcode}")]
    public async Task<FindConsoleByBarcodeResponse?> FindConsoleByBarcode(string barcode, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new FindConsoleByBarcodeQuery { Barcode = barcode }, cancellationToken))?.ToResponse();
}
