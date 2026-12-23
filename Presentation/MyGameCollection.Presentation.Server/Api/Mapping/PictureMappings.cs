using MyGameCollection.Application.Abstractions.Commands;
using MyGameCollection.Presentation.Contracts.Pictures;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns what a request changes about an item's pictures into what its command changes.</summary>
internal static class PictureMappings
{
    /// <summary>What to change about the pictures: what the request asks for, and the new ones sent along as files.</summary>
    public static async Task<PictureChanges> ToPictureChangesAsync(this PictureChangesRequest? changes, IReadOnlyList<IFormFile>? added,
        CancellationToken cancellationToken)
    {
        List<byte[]> pictures = [];
        foreach (var file in added ?? [])
            pictures.Add(await ReadAsync(file, cancellationToken));

        return new PictureChanges
        {
            Added = pictures,
            Deleted = changes?.Deleted ?? [],
            Thumbnail = changes?.Thumbnail is { } thumbnail
                ? new ThumbnailChoice { PictureKey = thumbnail.PictureKey, AddedIndex = thumbnail.AddedIndex }
                : null
        };
    }

    private static async Task<byte[]> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var content = new byte[file.Length];
        await using var stream = file.OpenReadStream();
        await stream.ReadExactlyAsync(content, cancellationToken);
        return content;
    }
}
