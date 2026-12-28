using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Accessories;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Presentation.Contracts.Games;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Duplicating an item opens the form for a new one with everything about the original in it. What the form doesn't know
/// is lost, so these tests also fail when an item gets another detail that is left out of the form, or not filled in here.
/// </summary>
public class DuplicateItemTests
{
    private static readonly GetMyGamesResponse Game = new()
    {
        Key = Guid.NewGuid(),
        Title = "Hades",
        Platform = "PlayStation 5",
        Edition = "Limited Edition",
        Genres = ["Adventure", "Indie"],
        Developers = ["Supergiant Games"],
        Publishers = ["Private Division"],
        Series = "Greek myths",
        Type = GameType.Port,
        AgeRating = "PEGI 12",
        Players = new PlayerModesDto
        {
            SinglePlayer = true, Multiplayer = true, MaxLocalPlayers = 2, MaxOnlinePlayers = 4, CouchCoop = true, OnlineCoop = true, SplitScreen = true
        },
        Region = Region.NtscU,
        Condition = ItemCondition.NearMint,
        Completeness = Completeness.Boxed,
        ReleaseDate = new ReleaseDateDto(2021, 8, 13),
        PurchaseDate = new DateOnly(2024, 3, 9),
        PurchasePrice = 24.99m,
        PurchaseOrigin = PurchaseOrigin.Secondhand,
        PlayStatus = PlayStatus.Completed,
        CompletedOn = new DateOnly(2024, 4, 9),
        Notes = "A gift.",
        ThumbnailUrl = "https://images.igdb.com/hades.jpg",
        CatalogId = 113112
    };

    private static readonly GetMyConsolesResponse Console = new()
    {
        Key = Guid.NewGuid(),
        Name = "PlayStation 2",
        Manufacturer = "Sony",
        Model = "SCPH-77004",
        Colour = "Satin Silver",
        Region = Region.NtscJ,
        Condition = ItemCondition.VeryGood,
        Completeness = Completeness.Boxed,
        ReleaseDate = new ReleaseDateDto(2004, 10, 29),
        PurchaseDate = new DateOnly(2024, 3, 9),
        PurchasePrice = 79.5m,
        PurchaseOrigin = PurchaseOrigin.New,
        Notes = "The tray sticks.",
        ThumbnailUrl = "https://images.igdb.com/ps2.png",
        CatalogId = 8
    };

    private static readonly GetMyAccessoriesResponse Accessory = new()
    {
        Key = Guid.NewGuid(),
        Name = "Memory Card",
        Type = AccessoryType.Storage,
        Platform = "PlayStation 2",
        Manufacturer = "Mad Catz",
        Model = "SCPH-10020",
        Colour = "Ocean Blue",
        Quantity = 3,
        Region = Region.RegionFree,
        Condition = ItemCondition.Mint,
        Completeness = Completeness.Sealed,
        PurchaseDate = new DateOnly(2024, 3, 9),
        PurchasePrice = 19.75m,
        PurchaseOrigin = PurchaseOrigin.New,
        Notes = "One for each game.",
        ThumbnailUrl = "https://example.com/card.jpg"
    };

    [Fact]
    public void A_copy_of_a_game_has_every_detail_of_the_original() =>
        ExpectEveryDetail(Game, GameFormModel.From(Game).ToAddRequest(), new GameFormModel().ToAddRequest());

    [Fact]
    public void A_copy_of_a_console_has_every_detail_of_the_original() =>
        ExpectEveryDetail(Console, ConsoleFormModel.From(Console).ToAddRequest(), new ConsoleFormModel().ToAddRequest());

    [Fact]
    public void A_copy_of_an_accessory_has_every_detail_of_the_original() =>
        ExpectEveryDetail(Accessory, AccessoryFormModel.From(Accessory).ToAddRequest(), new AccessoryFormModel().ToAddRequest());

    [Fact]
    public void A_copy_has_the_status_and_format_of_the_original()
    {
        GameFormModel.From(Game with { Status = CollectionStatus.Wishlist, Format = GameFormat.Digital }).ToAddRequest()
            .Should().BeEquivalentTo(new { Status = CollectionStatus.Wishlist, Format = GameFormat.Digital });
        ConsoleFormModel.From(Console with { Status = CollectionStatus.Wishlist }).ToAddRequest().Status.Should().Be(CollectionStatus.Wishlist);
        AccessoryFormModel.From(Accessory with { Status = CollectionStatus.Wishlist }).ToAddRequest().Status.Should().Be(CollectionStatus.Wishlist);
    }

    /// <param name="copy">What the server is sent when the copy is saved.</param>
    /// <param name="empty">What it would be sent for a form nothing is filled in.</param>
    private static void ExpectEveryDetail<TItem, TRequest>(TItem original, TRequest copy, TRequest empty)
    {
        // Which picture is the thumbnail is not up to the form's fields.
        foreach (var detail in typeof(TRequest).GetProperties().Where(p => p.Name != nameof(AddGameRequest.ThumbnailPictureIndex)))
        {
            var value = detail.GetValue(copy);
            value.Should().BeEquivalentTo(typeof(TItem).GetProperty(detail.Name)!.GetValue(original), $"the {detail.Name} is copied");

            // An item that was bought is owned, and one that was bought secondhand is physical, like in an empty form.
            if (detail.Name is not (nameof(AddGameRequest.Status) or nameof(AddGameRequest.Format)))
                value.Should().NotBeEquivalentTo(detail.GetValue(empty), $"only then it shows that the {detail.Name} is copied");
        }
    }
}
