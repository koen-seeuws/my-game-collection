using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddPicture;
using MyGameCollection.Application.Abstractions.Commands.ClearThumbnailUrl;
using MyGameCollection.Application.Abstractions.Commands.DeletePicture;
using MyGameCollection.Application.Abstractions.Commands.SelectThumbnail;
using MyGameCollection.Application.Abstractions.Queries.DownloadPicture;
using MyGameCollection.Application.Abstractions.Queries.GetMyPicture;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Pictures;
using MyGameCollection.Presentation.Server.Api.Mapping;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The signed-in user's own pictures of a game, console or accessory, and which one is its thumbnail.</summary>
[ApiController]
[Authorize]
[Route("api/pictures/{itemType}/{itemKey:guid}")]
public sealed class PicturesController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public PicturesController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    /// <summary>Adds a JPEG, PNG or WebP picture to an item.</summary>
    [HttpPost]
    public async Task<AddPictureResponse> AddPicture(CollectionItemType itemType, Guid itemKey, IFormFile? picture,
        CancellationToken cancellationToken)
    {
        var reply = await _dispatcher.SendAsync(new AddPictureCommand
        {
            ItemType = itemType.Map<Domain.CollectionItemType>(),
            ItemKey = itemKey,
            Content = await ReadAsync(picture, cancellationToken)
        }, cancellationToken);

        return new AddPictureResponse { Key = reply.Key };
    }

    /// <summary>The image itself; 404 Not Found when the user has no such picture.</summary>
    [HttpGet("{pictureKey:guid}")]
    [Produces("image/jpeg", "image/png", "image/webp")]
    public async Task<IActionResult> GetMyPicture(CollectionItemType itemType, Guid itemKey, Guid pictureKey,
        CancellationToken cancellationToken)
    {
        var picture = await _dispatcher.QueryAsync(new GetMyPictureQuery
        {
            ItemType = itemType.Map<Domain.CollectionItemType>(),
            ItemKey = itemKey,
            PictureKey = pictureKey
        }, cancellationToken);
        if (picture is null)
            return NotFound();

        // A picture never changes: another one gets another key. Only the owner's own browser may keep it.
        Response.Headers[HeaderNames.CacheControl] = "private, max-age=31536000, immutable";
        Response.Headers[HeaderNames.XContentTypeOptions] = "nosniff";
        return File(picture.Content, picture.ContentType);
    }

    /// <summary>
    /// The picture at a public URL, for the browser to add like one from the user's device: other websites rarely let the
    /// browser read their pictures itself.
    /// </summary>
    /// <remarks>A POST, so URLs (which can hold secrets) stay out of logs and other websites can't have it called.</remarks>
    [HttpPost("/api/pictures/download")]
    [Produces("image/jpeg", "image/png", "image/webp")]
    public async Task<IActionResult> DownloadPicture(DownloadPictureRequest request, CancellationToken cancellationToken)
    {
        var picture = await _dispatcher.QueryAsync(new DownloadPictureQuery { Url = request.Url }, cancellationToken);

        Response.Headers[HeaderNames.XContentTypeOptions] = "nosniff";
        return File(picture.Content, picture.ContentType);
    }

    [HttpDelete("{pictureKey:guid}")]
    public async Task<IActionResult> DeletePicture(CollectionItemType itemType, Guid itemKey, Guid pictureKey,
        CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new DeletePictureCommand
        {
            ItemType = itemType.Map<Domain.CollectionItemType>(),
            ItemKey = itemKey,
            PictureKey = pictureKey
        }, cancellationToken);
        return NoContent();
    }

    /// <summary>Makes one of the item's own pictures its thumbnail, or goes back to its thumbnail URL.</summary>
    [HttpPut("thumbnail")]
    public async Task<IActionResult> SelectThumbnail(CollectionItemType itemType, Guid itemKey, SelectThumbnailRequest request,
        CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new SelectThumbnailCommand
        {
            ItemType = itemType.Map<Domain.CollectionItemType>(),
            ItemKey = itemKey,
            PictureKey = request.PictureKey
        }, cancellationToken);
        return NoContent();
    }

    /// <summary>Removes the picture at the item's thumbnail URL, by removing that URL.</summary>
    [HttpDelete("thumbnail-url")]
    public async Task<IActionResult> ClearThumbnailUrl(CollectionItemType itemType, Guid itemKey, CancellationToken cancellationToken)
    {
        await _dispatcher.SendAsync(new ClearThumbnailUrlCommand
        {
            ItemType = itemType.Map<Domain.CollectionItemType>(),
            ItemKey = itemKey
        }, cancellationToken);
        return NoContent();
    }

    /// <summary>The uploaded file; nothing when there is none, which the command's validator has a message for.</summary>
    private static async Task<byte[]> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
            return [];

        var content = new byte[file.Length];
        await using var stream = file.OpenReadStream();
        await stream.ReadExactlyAsync(content, cancellationToken);
        return content;
    }
}
