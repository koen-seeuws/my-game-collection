using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.EFC.Repositories;
using MyGameCollection.Infrastructure.Migrations;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>Storing games, consoles and accessories one by one, on a migrated SQLite database.</summary>
public sealed class ItemRepositoryTests : IDisposable
{
    private static readonly DateTime AddedAt = new(2026, 12, 23, 22, 30, 15, DateTimeKind.Utc);

    private readonly string _folder = Directory.CreateTempSubdirectory("mgc-item-repositories-").FullName;
    private readonly DbContextOptions<GameCollectionDbContext> _options;

    public ItemRepositoryTests()
    {
        var connectionString = $"Data Source={Path.Combine(_folder, "games.db")}";
        DatabaseMigrator.MigrateUp(connectionString, DatabaseProvider.Sqlite);
        _options = new DbContextOptionsBuilder<GameCollectionDbContext>().UseSqlite(connectionString).Options;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task Everything_about_a_game_is_stored()
    {
        var game = Game.Create(Owner, "Super Mario Odyssey", "Nintendo Switch", edition: "Starter Pack", genres: ["Platform", "Adventure"],
                developers: ["Nintendo EPD"], publishers: ["Nintendo"], series: "Super Mario", type: GameType.MainGame, ageRating: "PEGI 7",
                format: GameFormat.Physical, players: new PlayerModes { SinglePlayer = true, MaxLocalPlayers = 2, CouchCoop = true, Multiplayer = true },
                region: Region.NtscJ, condition: ItemCondition.Mint, completeness: Completeness.CompleteInBox, status: CollectionStatus.Owned,
                releaseDate: new ReleaseDate(2017, 10, 27), purchaseDate: new DateOnly(2018, 1, 2), purchasePrice: 49.99m,
                purchaseOrigin: PurchaseOrigin.Secondhand, playStatus: PlayStatus.Completed, completedOn: new DateOnly(2018, 3, 4),
                notes: "Traded.", thumbnailUrl: "https://images.igdb.com/cover.jpg", catalogId: 26758, addedAt: AddedAt)
            .AddPicture("image/jpeg").AddPicture("image/png")
            .AddAddOn("Balloon World", AddOnType.Expansion, GameFormat.Digital, ItemCondition.Mint, Completeness.Sealed, CollectionStatus.Wishlist,
                new ReleaseDate(2018, 2), new DateOnly(2018, 5, 6), 1.5m, notes: "Free.", thumbnailUrl: "https://images.igdb.com/dlc.jpg", catalogId: 7)
            .AddAddOn("Amiibo", format: GameFormat.Physical, purchaseOrigin: PurchaseOrigin.New);

        await StoresAsync(c => new GameRepository(c), game.SelectThumbnail(game.Pictures.All[1].Key));
    }

    [Fact]
    public async Task Everything_about_a_console_is_stored()
    {
        var console = GameConsole.Create(Owner, "PlayStation", "Sony", model: "SCPH-5502", colour: "Grey", region: Region.NtscJ,
                condition: ItemCondition.Mint, completeness: Completeness.CompleteInBox, status: CollectionStatus.Owned,
                releaseDate: new ReleaseDate(1995), purchaseDate: new DateOnly(2018, 1, 2), purchasePrice: 80m,
                purchaseOrigin: PurchaseOrigin.Secondhand, notes: "Modded.", thumbnailUrl: "https://images.igdb.com/ps.jpg", catalogId: 7,
                addedAt: AddedAt)
            .AddPicture("image/jpeg").AddPicture("image/png");

        await StoresAsync(c => new GameConsoleRepository(c), console.SelectThumbnail(console.Pictures.All[0].Key));
    }

    [Fact]
    public async Task Everything_about_an_accessory_is_stored()
    {
        var accessory = Accessory.Create(Owner, "DualShock 2", AccessoryType.Storage, platform: "PlayStation 2", manufacturer: "Sony",
                model: "SCPH-10010", colour: "Ocean Blue", quantity: 3, region: Region.NtscJ, condition: ItemCondition.Mint,
                completeness: Completeness.CompleteInBox, status: CollectionStatus.Owned, purchaseDate: new DateOnly(2018, 1, 2),
                purchasePrice: 25m, purchaseOrigin: PurchaseOrigin.New, notes: "One drifts.", thumbnailUrl: "https://example.com/ds2.jpg",
                addedAt: AddedAt)
            .AddPicture("image/jpeg").AddPicture("image/png");

        await StoresAsync(c => new AccessoryRepository(c), accessory.SelectThumbnail(accessory.Pictures.All[1].Key));
    }

    [Fact]
    public async Task When_an_item_was_added_stays_the_same_when_it_is_saved_again()
    {
        var known = SomeGame("Known") with { AddedAt = AddedAt };
        var unknown = SomeGame("Unknown");
        foreach (var game in new[] { known, unknown })
        {
            await SaveAsync(c => new GameRepository(c), game);
            await SaveAsync(c => new GameRepository(c), game with { Title = "Changed", AddedAt = AddedAt.AddDays(1) });
        }

        var stored = (await LoadAsync(c => new GameRepository(c), known.Key))!;
        stored.Title.Should().Be("Changed");
        stored.AddedAt.Should().Be(AddedAt).And.BeIn(DateTimeKind.Utc);
        (await LoadAsync(c => new GameRepository(c), unknown.Key))!.AddedAt.Should().BeNull();
    }

    [Fact]
    public async Task Items_of_one_owner_go_in_one_collection_however_their_account_id_is_written()
    {
        await SaveAsync(c => new GameRepository(c), SomeGame() with { CollectionKey = Owner.ToLowerInvariant() });
        await SaveAsync(c => new GameConsoleRepository(c), SomeConsole() with { CollectionKey = Owner.ToUpperInvariant() });
        await SaveAsync(c => new AccessoryRepository(c), SomeAccessory() with { CollectionKey = "somebody.else@example.com" });

        await using var dbContext = new GameCollectionDbContext(_options);
        (await dbContext.GameCollections.Select(c => c.Owner).ToListAsync())
            .Should().BeEquivalentTo(Owner.ToUpperInvariant(), "SOMEBODY.ELSE@EXAMPLE.COM");
    }

    [Fact]
    public async Task Deleting_a_game_takes_its_add_ons_and_pictures_along_but_nothing_else()
    {
        var kept = SomeGame("Kept").AddAddOn("Kept").AddPicture("image/jpeg");
        var deleted = SomeGame("Deleted").AddAddOn("Deleted").AddPicture("image/jpeg");
        await SaveAsync(c => new GameRepository(c), kept);
        await SaveAsync(c => new GameRepository(c), deleted);

        await using (var dbContext = new GameCollectionDbContext(_options))
        {
            await new GameRepository(dbContext).DeleteAsync(deleted);
            // It is already gone.
            await new GameRepository(dbContext).DeleteAsync(deleted);
        }

        (await LoadAsync(c => new GameRepository(c), deleted.Key)).Should().BeNull();
        (await LoadAsync(c => new GameRepository(c), kept.Key))!.AddOns.Should().ContainSingle();
        await using var stored = new GameCollectionDbContext(_options);
        (await stored.AddOns.Select(a => a.Title).ToListAsync()).Should().Equal("Kept");
        (await stored.GamePictures.CountAsync()).Should().Be(1);
        (await stored.GameCollections.CountAsync()).Should().Be(1);
    }

    /// <summary>Saves an item, then a changed version of it without its lists, and loads it again both times.</summary>
    private async Task StoresAsync<TItem>(Func<GameCollectionDbContext, IRepository<TItem, Guid>> repository, TItem item)
        where TItem : CollectionItem
    {
        await SaveAsync(repository, item);

        // The owner's account id is stored in upper case.
        var expected = item with { CollectionKey = Owner.ToUpperInvariant() };
        (await LoadAsync(repository, item.Key)).Should().BeEquivalentTo(expected, options => options.ComparingRecordsByMembers().WithStrictOrdering());

        var withoutPictures = item.DeletePictures(item.Pictures.All.Select(p => p.Key).ToList());
        await SaveAsync(repository, withoutPictures);

        (await LoadAsync(repository, item.Key))!.Pictures.All.Should().BeEmpty();
    }

    private async Task SaveAsync<TItem>(Func<GameCollectionDbContext, IRepository<TItem, Guid>> repository, TItem item) where TItem : CollectionItem
    {
        await using var dbContext = new GameCollectionDbContext(_options);
        await repository(dbContext).SaveAsync(item);
    }

    private async Task<TItem?> LoadAsync<TItem>(Func<GameCollectionDbContext, IRepository<TItem, Guid>> repository, Guid key) where TItem : CollectionItem
    {
        await using var dbContext = new GameCollectionDbContext(_options);
        return await repository(dbContext).GetAsync(key);
    }
}
