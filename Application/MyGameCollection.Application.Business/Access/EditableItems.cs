using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.Access;

/// <summary>
/// Loads the game, console or accessory a command changes. A repository finds any item by its key, also somebody else's,
/// so command handlers load items through here: it only gives the ones the user may change.
/// </summary>
public sealed class EditableItems<TItem> where TItem : CollectionItem
{
    private readonly IRepository<TItem, Guid> _repository;
    private readonly IUserContext _userContext;

    public EditableItems(IRepository<TItem, Guid> repository, IUserContext userContext)
    {
        _repository = repository;
        _userContext = userContext;
    }

    /// <exception cref="KeyNotFoundException">There is no such item, or it is not in the user's collection.</exception>
    public async Task<TItem> GetAsync(Guid key, CancellationToken cancellationToken)
    {
        var item = await _repository.GetAsync(key, cancellationToken);

        // The same answer either way, so nobody can find out which keys exist.
        return item is not null && item.IsIn(_userContext.UserId)
            ? item
            : throw new KeyNotFoundException($"{typeof(TItem).Name} '{key}' not found in the collection of '{_userContext.UserId}'.");
    }
}
