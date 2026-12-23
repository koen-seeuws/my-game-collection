using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Games;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api.Mapping;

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
    public async Task<IReadOnlyList<GetMyGamesResponse>> GetMyGames(CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyGamesQuery(), cancellationToken)).Select(game => game.ToResponse()).ToList();

    [HttpPost]
    public async Task<AddItemResponse> AddGame(AddGameRequest request, CancellationToken cancellationToken)
    {
        var reply = await _dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return new AddItemResponse { Key = reply.Key };
    }

    [HttpPut("{key:guid}")]
    public async Task<IActionResult> UpdateGame(Guid key, UpdateGameRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{key:guid}")]
    public async Task<IActionResult> DeleteGame(Guid key, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeleteGameCommand { Key = key }, cancellationToken);
        return NoContent();
    }

    [HttpPost("{key:guid}/acquire")]
    public async Task<IActionResult> AcquireGame(Guid key, AcquireItemRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToAcquireGameCommand(key), cancellationToken);
        return NoContent();
    }

    /// <summary>The catalog game printed on the box with this barcode; 204 No Content when the barcode is unknown.</summary>
    [HttpGet("barcodes/{barcode}")]
    public async Task<FindGameByBarcodeResponse?> FindGameByBarcode(string barcode, CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new FindGameByBarcodeQuery { Barcode = barcode }, cancellationToken))?.ToResponse();

    /// <summary>Tells the barcode database which game and platform a barcode it does not know yet belongs to.</summary>
    [HttpPost("barcodes")]
    public async Task<IActionResult> SubmitGameBarcode(SubmitGameBarcodeRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return NoContent();
    }
}
