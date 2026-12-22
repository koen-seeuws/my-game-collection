using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeletePicture;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.DeletePicture;

public class DeletePictureCommandHandler : ICommandHandler<DeletePictureCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;

    public DeletePictureCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
    }

    public async Task HandleAsync(DeletePictureCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.DeletePicture(command.ItemType, command.ItemKey, command.PictureKey);

        await _repository.SaveAsync(collection, cancellationToken);

        // Last: when this fails, the transaction is rolled back and the picture is still there to delete again.
        await _pictureStorage.DeleteAsync(
            new PictureLocation(collection.AggregateKey, command.ItemType, command.ItemKey, command.PictureKey), cancellationToken);
    }
}
