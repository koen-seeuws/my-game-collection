using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;
using MyGameCollection.Presentation.BlazorWasm.Models;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>PicturesController</c> (<c>api/pictures</c>): the owner's own pictures of an item.</summary>
public sealed class PicturesApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    /// <summary>Where the browser finds a picture, for an <c>img</c> element.</summary>
    public static string UrlOf(CollectionItemType itemType, Guid itemKey, Guid pictureKey) =>
        $"{UrlOf(itemType, itemKey)}/{pictureKey}";

    /// <summary>Adds a JPEG, PNG or WebP picture to an item.</summary>
    /// <returns>The new picture's key.</returns>
    public async Task<Guid> AddPictureAsync(CollectionItemType itemType, Guid itemKey, Stream picture, string fileName,
        CancellationToken cancellationToken = default)
    {
        using var file = new StreamContent(picture);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        using var form = new MultipartFormDataContent();
        form.Add(file, "picture", fileName);

        return (await PostContentAsync<AddPictureResponse>(UrlOf(itemType, itemKey), form, cancellationToken)).Key;
    }

    /// <summary>
    /// Downloads the JPEG, PNG or WebP picture at a public URL through the server, as other websites rarely let the
    /// browser read their pictures. It is not added to an item yet.
    /// </summary>
    /// <exception cref="ArgumentException">There is no picture that can be added at the URL.</exception>
    public async Task<DownloadedPicture> DownloadPictureAsync(string url, CancellationToken cancellationToken = default)
    {
        var (content, contentType) = await PostForFileAsync("api/pictures/download", new DownloadPictureRequest { Url = url }, cancellationToken);
        var name = Uri.TryCreate(url, UriKind.Absolute, out var uri) ? Path.GetFileName(uri.LocalPath) : null;
        return new DownloadedPicture(string.IsNullOrEmpty(name) ? url : name, content, contentType);
    }

    public Task DeletePictureAsync(CollectionItemType itemType, Guid itemKey, Guid pictureKey, CancellationToken cancellationToken = default) =>
        DeleteAsync(UrlOf(itemType, itemKey, pictureKey), cancellationToken);

    /// <summary>Makes a picture the item's thumbnail; <c>null</c> goes back to its thumbnail URL, e.g. IGDB's cover.</summary>
    public Task SelectThumbnailAsync(CollectionItemType itemType, Guid itemKey, Guid? pictureKey, CancellationToken cancellationToken = default) =>
        PutAsync($"{UrlOf(itemType, itemKey)}/thumbnail", new SelectThumbnailRequest { PictureKey = pictureKey }, cancellationToken);

    /// <summary>Removes the picture at the item's thumbnail URL, by removing that URL.</summary>
    public Task ClearThumbnailUrlAsync(CollectionItemType itemType, Guid itemKey, CancellationToken cancellationToken = default) =>
        DeleteAsync($"{UrlOf(itemType, itemKey)}/thumbnail-url", cancellationToken);

    private static string UrlOf(CollectionItemType itemType, Guid itemKey) => $"api/pictures/{itemType}/{itemKey}";
}
