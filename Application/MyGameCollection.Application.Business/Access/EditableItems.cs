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
    private readonly EditableCollections _collections;
    private readonly IUserContext _userContext;

    public EditableItems(IRepository<TItem, Guid> repository, EditableCollections collections, IUserContext userContext)
    {
        _repository = repository;
        _collections = collections;
        _userContext = userContext;
    }

    /// <exception cref="KeyNotFoundException">There is no such item, or it is in a collection that is not shared with the user.</exception>
    /// <exception cref="UnauthorizedAccessException">It is in a collection that the user may only look at.</exception>
    public async Task<TItem> GetAsync(Guid key, CancellationToken cancellationToken)
    {
        var item = await _repository.GetAsync(key, cancellationToken);

        // The same answer either way, so nobody can find out which keys exist.
        return item is not null && await _collections.CanEditAsync(item.CollectionKey, cancellationToken)
            ? item
            : throw new KeyNotFoundException($"{typeof(TItem).Name} '{key}' not found in the collections of '{_userContext.UserId}'.");
    }
}
