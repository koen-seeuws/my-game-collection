using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddPicture;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AddPicture;

public class AddPictureCommandHandler : ICommandHandler<AddPictureCommand, AddPictureCommandReply>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;

    public AddPictureCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
    }

    public async Task<AddPictureCommandReply> HandleAsync(AddPictureCommand command, CancellationToken cancellationToken)
    {
        var contentType = PictureFormat.ContentTypeOf(command.Content)
            ?? throw new ArgumentException("The file is not a picture that can be added.");

        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        var key = collection.AddPicture(command.ItemType, command.ItemKey, contentType);
        var location = new PictureLocation(collection.AggregateKey, command.ItemType, command.ItemKey, key);

        // The image goes first: a picture in the collection always has an image.
        using (var content = new MemoryStream(command.Content, writable: false))
            await _pictureStorage.UploadAsync(location, content, contentType, cancellationToken);

        try
        {
            await _repository.SaveAsync(collection, cancellationToken);
        }
        catch
        {
            await TryDeleteAsync(location);
            throw;
        }

        return new AddPictureCommandReply { Key = key };
    }

    /// <summary>Cleans up an image nothing refers to. Best effort: what went wrong before matters more.</summary>
    private async Task TryDeleteAsync(PictureLocation location)
    {
        try
        {
            await _pictureStorage.DeleteAsync(location, CancellationToken.None);
        }
        catch (PictureStorageUnavailableException)
        {
        }
    }
}
