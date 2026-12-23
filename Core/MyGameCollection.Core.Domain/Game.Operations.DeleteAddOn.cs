namespace MyGameCollection.Core.Domain;

public partial record Game
{
    public Game DeleteAddOn(Guid addOnKey) => this with { AddOns = AddOns.RemoveAt(IndexOfAddOn(addOnKey)) };
}
