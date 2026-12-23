namespace MyGameCollection.Core.Domain;

public partial record Game
{
    private int IndexOfAddOn(Guid addOnKey)
    {
        var index = AddOns.FindIndex(a => a.Key == addOnKey);

        if (index < 0)
            throw new KeyNotFoundException($"Add-on '{addOnKey}' not found in game '{Key}'.");

        return index;
    }
}
