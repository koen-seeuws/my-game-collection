using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AddAddOn;

public class AddAddOnCommandHandler : ICommandHandler<AddAddOnCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IUserContext _userContext;
    private readonly ILogger<AddAddOnCommandHandler> _logger;

    public AddAddOnCommandHandler(IRepository<GameCollection, string> repository, IUserContext userContext,
        ILogger<AddAddOnCommandHandler> logger)
    {
        _repository = repository;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(AddAddOnCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        var key = collection.AddAddOn(
            command.GameKey,
            title: command.Title,
            type: command.Type,
            format: command.Format,
            condition: command.Condition,
            completeness: command.Completeness,
            status: command.Status,
            releaseDate: command.ReleaseDate,
            purchaseDate: command.PurchaseDate,
            purchasePrice: command.PurchasePrice,
            purchaseOrigin: command.PurchaseOrigin,
            notes: command.Notes,
            thumbnailUrl: command.ThumbnailUrl,
            catalogId: command.CatalogId);

        await _repository.SaveAsync(collection, cancellationToken);

        _logger.LogInformation("Added add-on {AddOnKey} to game {GameKey} in the collection of {Owner}.",
            key, command.GameKey, owner);
    }
}
