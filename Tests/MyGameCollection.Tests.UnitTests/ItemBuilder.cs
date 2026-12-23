using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>Games, consoles and accessories that are already in <see cref="Owner"/>'s collection.</summary>
internal static class ItemBuilder
{
    public const string Owner = "collector@example.com";

    public static Game SomeGame(string title = "Super Mario World", CollectionStatus status = CollectionStatus.Owned) => new()
    {
        Key = Guid.NewGuid(),
        CollectionKey = Owner,
        Title = title,
        Platform = "Super Nintendo",
        Status = status
    };

    public static GameConsole SomeConsole(string name = "Super Nintendo", CollectionStatus status = CollectionStatus.Owned) => new()
    {
        Key = Guid.NewGuid(),
        CollectionKey = Owner,
        Name = name,
        Manufacturer = "Nintendo",
        Status = status
    };

    public static Accessory SomeAccessory(string name = "DualShock 2", CollectionStatus status = CollectionStatus.Owned) => new()
    {
        Key = Guid.NewGuid(),
        CollectionKey = Owner,
        Name = name,
        Platform = "PlayStation 2",
        Status = status
    };
}
