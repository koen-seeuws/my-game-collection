using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireGame;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Commands.SubmitGameBarcode;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The games in the signed-in user's collection and wishlist, and finding games by their barcode.</summary>
[ApiController]
[Authorize]
[Route("api/games")]
public sealed class GamesController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public GamesController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public Task<IEnumerable<GameDto>> GetMyGames(CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetMyGamesQuery(), cancellationToken);

    [HttpPost]
    public async Task<IActionResult> AddGame(AddGameCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command, cancellationToken);
        return NoContent();
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateGame(Guid key, UpdateGameCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteGame(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteGameCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireGame(Guid key, AcquireGameCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command with { Key = key }, cancellationToken);
        return NoContent();
    }

    /// <summary>The catalog game printed on the box with this barcode; 204 No Content when the barcode is unknown.</summary>
    [HttpGet("barcodes/{barcode}")]
    public Task<BarcodeGameDto?> FindGameByBarcode(string barcode, CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new FindGameByBarcodeQuery { Barcode = barcode }, cancellationToken);

    /// <summary>Tells the barcode database which game and platform a barcode it does not know yet belongs to.</summary>
    [HttpPost("barcodes")]
    public async Task<IActionResult> SubmitGameBarcode(SubmitGameBarcodeCommand command, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(command, cancellationToken);
        return NoContent();
    }
}
