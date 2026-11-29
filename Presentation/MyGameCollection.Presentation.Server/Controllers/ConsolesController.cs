using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireConsole;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Queries.FindConsoleByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions.Services.GameCatalog;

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
    public Task<IEnumerable<ConsoleDto>> GetMyConsoles(CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetMyConsolesQuery(), cancellationToken);

    [HttpPost]
    public async Task<IActionResult> AddConsole(AddConsoleCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command, cancellationToken);
        return NoContent();
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateConsole(Guid key, UpdateConsoleCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteConsole(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteConsoleCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireConsole(Guid key, AcquireConsoleCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }

    /// <summary>The catalog console a game's barcode belongs to; 204 No Content when the barcode is unknown.</summary>
    [HttpGet("barcodes/{barcode}")]
    public Task<CatalogConsoleDto?> FindConsoleByBarcode(string barcode, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new FindConsoleByBarcodeQuery { Barcode = barcode }, cancellationToken);
}
