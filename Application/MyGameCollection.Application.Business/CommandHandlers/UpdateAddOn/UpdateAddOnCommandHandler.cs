using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.UpdateAddOn;

public class UpdateAddOnCommandHandler : ICommandHandler<UpdateAddOnCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly ILogger<UpdateAddOnCommandHandler> _logger;

    public UpdateAddOnCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        ILogger<UpdateAddOnCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(UpdateAddOnCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.GameKey, cancellationToken);
        game.EnsureAddOnUnchangedSince(command.Key, command.Version);

        game = game.UpdateAddOn(
            command.Key,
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

        _logger.LogInformation("Updated add-on {AddOnKey} of game {GameKey} in the collection of {Owner}.",
            command.Key, game.Key, game.CollectionKey);
    }
}
