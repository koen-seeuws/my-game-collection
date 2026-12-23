namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>What the games, consoles and accessories of one owner belong to. They are not loaded with it.</summary>
public class GameCollection
{
    public int Id { get; set; }

    /// <summary>The account id of whom it belongs to (unique), which is the collection's key in the domain.</summary>
    public required string Owner { get; set; }

    /// <summary>Who it is shared with.</summary>
    public List<CollectionMember> Members { get; set; } = [];
}
