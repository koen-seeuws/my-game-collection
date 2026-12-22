using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.SelectThumbnail;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.SelectThumbnail;

public class SelectThumbnailCommandHandler : ICommandHandler<SelectThumbnailCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IUserContext _userContext;

    public SelectThumbnailCommandHandler(IRepository<GameCollection, string> repository, IUserContext userContext)
    {
        _repository = repository;
        _userContext = userContext;
    }

    public async Task HandleAsync(SelectThumbnailCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.SelectThumbnail(command.ItemType, command.ItemKey, command.PictureKey);

        await _repository.SaveAsync(collection, cancellationToken);
    }
}
