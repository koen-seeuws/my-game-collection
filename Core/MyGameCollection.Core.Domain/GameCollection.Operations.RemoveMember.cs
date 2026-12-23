namespace MyGameCollection.Core.Domain;

public partial record GameCollection
{
    /// <summary>Stops sharing the collection with somebody.</summary>
    public GameCollection RemoveMember(string userId) => this with { Members = Members.RemoveAt(IndexOfMember(userId)) };
}
