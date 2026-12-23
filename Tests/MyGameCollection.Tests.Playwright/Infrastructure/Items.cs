using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Accessories;
using MyGameCollection.Presentation.Contracts.AddOns;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Presentation.Contracts.Games;

namespace MyGameCollection.Tests.Playwright.Infrastructure;

/// <summary>
/// Items to start a test with. A test only names what it is about, e.g.
/// <c>Items.Game("Celeste") with { Format = GameFormat.Digital }</c>.
/// </summary>
public static class Items
{
    public static AddGameRequest Game(string title, string platform = "Nintendo Switch") => new()
    {
        Title = title,
        Platform = platform,
        Completeness = Completeness.CompleteInBox,
        Condition = ItemCondition.Good
    };

    public static AddConsoleRequest Console(string name, string manufacturer = "Nintendo") => new()
    {
        Name = name,
        Manufacturer = manufacturer,
        Completeness = Completeness.CompleteInBox,
        Condition = ItemCondition.Good
    };

    public static AddAccessoryRequest Accessory(string name, AccessoryType type = AccessoryType.Controller) => new()
    {
        Name = name,
        Type = type,
        Completeness = Completeness.CompleteInBox,
        Condition = ItemCondition.Good
    };

    public static AddAddOnRequest AddOn(string title, AddOnType type = AddOnType.Dlc) => new()
    {
        Title = title,
        Type = type,
        Format = GameFormat.Digital
    };
}
