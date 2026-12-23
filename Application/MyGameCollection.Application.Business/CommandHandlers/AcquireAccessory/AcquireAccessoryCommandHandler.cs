using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AcquireAccessory;

public class AcquireAccessoryCommandHandler : ICommandHandler<AcquireAccessoryCommand>
{
    private readonly EditableItems<Accessory> _editableAccessories;
    private readonly IRepository<Accessory, Guid> _repository;
    private readonly ILogger<AcquireAccessoryCommandHandler> _logger;

    public AcquireAccessoryCommandHandler(EditableItems<Accessory> editableAccessories, IRepository<Accessory, Guid> repository,
        ILogger<AcquireAccessoryCommandHandler> logger)
    {
        _editableAccessories = editableAccessories;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(AcquireAccessoryCommand command, CancellationToken cancellationToken)
    {
        var accessory = await _editableAccessories.GetAsync(command.Key, cancellationToken);

        accessory = accessory.Acquire(command.PurchaseDate, command.PurchasePrice, command.PurchaseOrigin);

        await _repository.SaveAsync(accessory, cancellationToken);

        _logger.LogInformation("Moved accessory {AccessoryKey} from the wishlist to the collection of {Owner}.", accessory.Key, accessory.CollectionKey);
    }
}
