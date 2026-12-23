using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions.Services.Pictures;

namespace MyGameCollection.Infrastructure.AzureBlobStorage;

/// <summary>Keeps each picture as a blob, named by its <see cref="PictureLocation.Path"/>, in one private container.</summary>
internal sealed class AzureBlobPictureStorageService : IPictureStorageService
{
    private readonly BlobContainerClient _container;
    private readonly ILogger<AzureBlobPictureStorageService> _logger;

    public AzureBlobPictureStorageService(BlobContainerClient container, ILogger<AzureBlobPictureStorageService> logger)
    {
        _container = container;
        _logger = logger;
    }

    public async Task UploadAsync(PictureLocation location, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        var blob = _container.GetBlobClient(location.Path);
        var options = new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } };
        var start = content.Position;

        try
        {
            try
            {
                await blob.UploadAsync(content, options, cancellationToken);
            }
            catch (RequestFailedException exception) when (exception.ErrorCode == BlobErrorCode.ContainerNotFound)
            {
                // The very first picture.
                await _container.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken);
                _logger.LogInformation("Created the container {Container} for pictures.", _container.Name);
                content.Position = start;
                await blob.UploadAsync(content, options, cancellationToken);
            }
        }
        catch (Exception exception) when (IsStorageProblem(exception, cancellationToken))
        {
            throw Unavailable(exception, location, "The picture could not be saved. Try again later.");
        }
    }

    public async Task<Stream?> DownloadAsync(PictureLocation location, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _container.GetBlobClient(location.Path).DownloadStreamingAsync(cancellationToken: cancellationToken);
            return response.Value.Content;
        }
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            return null;
        }
        catch (Exception exception) when (IsStorageProblem(exception, cancellationToken))
        {
            throw Unavailable(exception, location, "The picture could not be loaded. Try again later.");
        }
    }

    public async Task DeleteAsync(PictureLocation location, CancellationToken cancellationToken = default)
    {
        try
        {
            // Also fine when the container does not exist: that is a 404 as well.
            await _container.GetBlobClient(location.Path)
                .DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: cancellationToken);
        }
        catch (Exception exception) when (IsStorageProblem(exception, cancellationToken))
        {
            throw Unavailable(exception, location, "The picture could not be deleted. Try again later.");
        }
    }

    /// <summary>
    /// Refused, unreachable (after retries, an <see cref="AggregateException"/>) or timed out, as opposed to cancelled
    /// by the caller.
    /// </summary>
    private static bool IsStorageProblem(Exception exception, CancellationToken cancellationToken) =>
        exception is RequestFailedException or AggregateException
        || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    private PictureStorageUnavailableException Unavailable(Exception exception, PictureLocation location, string message)
    {
        _logger.LogError(exception, "Azure Blob Storage failed for {Container}/{Path}.", _container.Name, location.Path);
        return new PictureStorageUnavailableException(message, exception);
    }
}
