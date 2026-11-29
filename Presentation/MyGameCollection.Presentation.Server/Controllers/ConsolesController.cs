using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Queries.FindConsoleByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Catalog;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The consoles in the signed-in user's collection and wishlist, and finding consoles by a barcode.</summary>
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
    public async Task<IReadOnlyList<ConsoleResponse>> GetMyConsoles(CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyConsolesQuery(), cancellationToken)).Select(console => console.ToResponse()).ToList();

    [HttpPost]
    public async Task<IActionResult> AddConsole(AddConsoleRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return NoContent();
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateConsole(Guid key, UpdateConsoleRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key), cancellationToken);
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
    public async Task<CatalogConsoleResponse?> FindConsoleByBarcode(string barcode, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new FindConsoleByBarcodeQuery { Barcode = barcode }, cancellationToken))?.ToResponse();
}
