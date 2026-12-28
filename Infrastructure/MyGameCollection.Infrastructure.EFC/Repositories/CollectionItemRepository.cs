using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Infrastructure.EFC.DataModel;
using Domain = MyGameCollection.Core.Domain;

namespace MyGameCollection.Infrastructure.EFC.Repositories;

/// <summary>What storing a game, console and accessory have in common: each is a row of its own in a collection.</summary>
public abstract class CollectionItemRepository<TItem, TRow> : BaseRepository<TItem, Guid, TRow>
    where TItem : Domain.CollectionItem
    where TRow : CollectionItem
{
    protected CollectionItemRepository(GameCollectionDbContext dbContext) : base(dbContext)
    {
    }

    protected override IQueryable<TRow> Query() => DbSet.Include(row => row.GameCollection);

    protected override Expression<Func<TRow, bool>> HasKey(Guid key) => row => row.Key == key;

    /// <summary>Creates a row for a new item, without its collection.</summary>
    protected abstract TRow CreateRow(TItem item);

    protected override async Task<TRow> CreateEntityAsync(TItem item, CancellationToken ct)
    {
        var row = CreateRow(item);
        // Only here: saving it again never changes when it was added.
        row.AddedAt = item.AddedAt;
        // Somebody's first item also creates their collection.
        row.GameCollection = await Context.GameCollections
                .SingleOrDefaultAsync(c => c.Owner.ToUpper() == item.CollectionKey.ToUpper(), ct)
            ?? new GameCollection { Owner = item.CollectionKey.ToUpper() };
        return row;
    }
}
