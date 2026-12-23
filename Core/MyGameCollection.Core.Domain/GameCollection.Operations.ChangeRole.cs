using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record GameCollection
{
    public GameCollection ChangeRole(string userId, CollectionRole role)
    {
        EnsureCanBeGiven(role);
        var index = IndexOfMember(userId);

        return this with { Members = Members.SetItem(index, Members[index] with { Role = role }) };
    }

    private int IndexOfMember(string userId)
    {
        var index = Members.FindIndex(m => IsSameUser(m.UserId, userId));

        if (index < 0)
            throw new KeyNotFoundException($"The collection of '{Key}' is not shared with '{userId}'.");

        return index;
    }
}
