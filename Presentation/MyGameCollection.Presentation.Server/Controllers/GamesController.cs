using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Games;
using MyGameCollection.Presentation.Contracts.Pictures;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Server.Api;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The games in the signed-in user's collection and wishlist, or in one that is shared with them (<c>?collection=</c>), and finding games by their barcode.</summary>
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
    public async Task<IReadOnlyList<GetMyGamesResponse>> GetMyGames([FromQuery(Name = "collection")] string? collectionKey,
        CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyGamesQuery { CollectionKey = collectionKey }, cancellationToken)).Select(game => game.ToResponse()).ToList();

    /// <summary>Adds a game, with its pictures.</summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ItemUpload.MaxRequestBytes)]
    public async Task<AddItemResponse> AddGame([FromJsonPart(ItemUpload.ItemPart)] AddGameRequest request,
        [FromForm(Name = ItemUpload.PicturesPart)] List<IFormFile>? pictures, [FromQuery(Name = "collection")] string? collectionKey,
        CancellationToken cancellationToken)
    {
        var added = await _dispatcher.SendAsync(request.ToCommand(collectionKey, await pictures.ReadAllAsync(cancellationToken)), cancellationToken);
        return new AddItemResponse { Key = added.Key };
    }

    /// <summary>Changes a game and its pictures.</summary>
    [HttpPut("{key:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ItemUpload.MaxRequestBytes)]
    public async Task<IActionResult> UpdateGame(Guid key, [FromJsonPart(ItemUpload.ItemPart)] UpdateGameRequest request,
        [FromForm(Name = ItemUpload.PicturesPart)] List<IFormFile>? pictures, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(request.ToCommand(key, await pictures.ReadAllAsync(cancellationToken)), cancellationToken);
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
