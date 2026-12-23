using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AddAddOn;

public class AddAddOnCommandHandler : ICommandHandler<AddAddOnCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly ILogger<AddAddOnCommandHandler> _logger;

    public AddAddOnCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        ILogger<AddAddOnCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(AddAddOnCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.GameKey, cancellationToken);

        game = game.AddAddOn(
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

        await _repository.SaveAsync(game, cancellationToken);

        _logger.LogInformation("Added add-on {AddOnKey} to game {GameKey} in the collection of {Owner}.",
            game.AddOns[^1].Key, game.Key, game.CollectionKey);
    }
}
