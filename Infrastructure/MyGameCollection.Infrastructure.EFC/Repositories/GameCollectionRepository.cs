using System.Collections.Immutable;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Infrastructure.EFC.DataModel;
using Domain = MyGameCollection.Core.Domain;

namespace MyGameCollection.Infrastructure.EFC.Repositories;

/// <summary>Stores account ids in upper case, as they are the same in upper and lower case.</summary>
public class GameCollectionRepository : BaseRepository<Domain.GameCollection, string, GameCollection>
{
    public GameCollectionRepository(GameCollectionDbContext dbContext) : base(dbContext)
    {
    }

    protected override IQueryable<GameCollection> Query() => DbSet.Include(row => row.Members);

    protected override Expression<Func<GameCollection, bool>> HasKey(string key) => row => row.Owner.ToUpper() == key.ToUpper();

    protected override Task<GameCollection> CreateEntityAsync(Domain.GameCollection collection, CancellationToken ct) =>
        Task.FromResult(new GameCollection { Owner = collection.Key.ToUpper() });

    protected override Domain.GameCollection ToAggregate(GameCollection row) => new()
    {
        Key = row.Owner,
        Members = row.Members
            .OrderBy(m => m.Id)
            .Select(m => new Domain.CollectionMember { UserId = m.UserId, Role = m.Role })
            .ToImmutableList()
    };

    protected override void ApplyToEntity(Domain.GameCollection collection, GameCollection row)
    {
        row.Members.RemoveAll(stored => !collection.Members.Exists(m => IsRowOf(stored, m)));

        foreach (var member in collection.Members)
        {
            var stored = row.Members.Find(m => IsRowOf(m, member));
            if (stored is null)
                row.Members.Add(stored = new CollectionMember { UserId = member.UserId.ToUpper() });
            stored.Role = member.Role;
        }
    }

    private static bool IsRowOf(CollectionMember row, Domain.CollectionMember member) =>
        string.Equals(row.UserId, member.UserId, StringComparison.OrdinalIgnoreCase);
}
