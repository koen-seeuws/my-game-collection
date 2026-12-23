using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.AddConsole;

public class AddConsoleCommandHandler : ICommandHandler<AddConsoleCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly ItemSavingService _items;
    private readonly IUserContext _userContext;

    public AddConsoleCommandHandler(IRepository<GameCollection, string> repository, ItemSavingService items, IUserContext userContext)
    {
        _repository = repository;
        _items = items;
        _userContext = userContext;
    }

    public async Task HandleAsync(AddConsoleCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        var key = collection.AddConsole(
            name: command.Name,
            manufacturer: command.Manufacturer,
            model: command.Model,
            colour: command.Colour,
            region: command.Region,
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

        await _items.SaveAsync(collection, CollectionItemType.Console, key, command.Pictures, cancellationToken);
    }
}
