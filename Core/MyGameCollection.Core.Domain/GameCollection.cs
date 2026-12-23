using System.Collections.Immutable;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

/// <summary>
/// Whose collection it is, and who else may look at it or change it. The games, consoles and accessories in it are
/// aggregates of their own, which refer to it by its key (see <see cref="CollectionItem.CollectionKey"/>).
/// </summary>
public partial record GameCollection : IAggregate<string>
{
    /// <summary>The account id of its owner: everybody has one collection.</summary>
    public required string Key { get; init; }

    /// <summary>Who it is shared with, in the order they were added. The owner is not one of them.</summary>
    public ImmutableList<CollectionMember> Members { get; init; } = [];

    string IAggregate<string>.AggregateKey
    {
        get => Key;
        init => Key = value;
    }
}
