using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Commands.AcquireConsole;
using MyGameCollection.Application.Abstractions.Commands.AcquireGame;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Commands.UpdateAccessory;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.Migrations;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Changing the items of a collection, through the dispatcher, on a migrated SQLite database. Items are found by their key
/// alone, so every command has to check whose they are.
/// </summary>
public sealed class ItemUseCaseTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 23);

    private readonly string _folder = Directory.CreateTempSubdirectory("mgc-item-use-cases-").FullName;
    private readonly FakeUserContext _user = new();
    private readonly FakeTime _time = new(new DateTimeOffset(2026, 12, 23, 22, 30, 0, TimeSpan.Zero));
    private readonly ServiceProvider _services;

    public ItemUseCaseTests()
    {
        var connectionString = $"Data Source={Path.Combine(_folder, "games.db")}";
        DatabaseMigrator.MigrateUp(connectionString, DatabaseProvider.Sqlite);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IUserContext>(_user);
        services.AddSingleton<TimeProvider>(_time);
        services.AddSingleton<IPictureStorageService, NoPictureStorage>();
        services.AddGameCollectionApplicationServices();
        services.AddSqlLitePersistenceServices(new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>("ConnectionStrings:Database", connectionString)])
            .Build());
        _services = services.BuildServiceProvider();
    }

    private IUseCaseDispatcher Dispatcher => _services.GetRequiredService<IUseCaseDispatcher>();

    public void Dispose()
    {
        _services.Dispose();
        SqliteConnection.ClearAllPools();
        Directory.Delete(_folder, recursive: true);
    }

    /// <summary>Every command that changes something that is already in a collection.</summary>
    public static TheoryData<string> Changes => new(Commands(new Items()).Keys);

    private static Dictionary<string, ICommand> Commands(Items items) => new ICommand[]
    {
        new UpdateGameCommand { Key = items.Game, Title = "Changed", Platform = "Changed" },
        new AcquireGameCommand { Key = items.Game, PurchaseDate = Today },
        new DeleteGameCommand { Key = items.Game },
        new AddAddOnCommand { GameKey = items.Game, Title = "Added" },
        new UpdateAddOnCommand { GameKey = items.Game, Key = items.AddOn, Title = "Changed" },
        new AcquireAddOnCommand { GameKey = items.Game, Key = items.AddOn, PurchaseDate = Today },
        new DeleteAddOnCommand { GameKey = items.Game, Key = items.AddOn },
        new UpdateConsoleCommand { Key = items.Console, Name = "Changed", Manufacturer = "Changed" },
        new AcquireConsoleCommand { Key = items.Console, PurchaseDate = Today },
        new DeleteConsoleCommand { Key = items.Console },
        new UpdateAccessoryCommand { Key = items.Accessory, Name = "Changed" },
        new AcquireAccessoryCommand { Key = items.Accessory, PurchaseDate = Today },
        new DeleteAccessoryCommand { Key = items.Accessory }
    }.ToDictionary(command => command.GetType().Name);

    [Fact]
    public void Every_command_that_changes_an_item_is_tested()
    {
        var all = typeof(UpdateGameCommand).Assembly.GetTypes()
            .Where(t => typeof(ICommand).IsAssignableFrom(t) && (t.GetProperty("Key") ?? t.GetProperty("GameKey"))?.PropertyType == typeof(Guid));

        Commands(new Items()).Keys.Should().BeEquivalentTo(all.Select(t => t.Name));
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task The_owner_can_change_an_item(string change)
    {
        var items = await AddItemsAsync();
        var before = await CollectionAsync();

        await Dispatcher.SendAnyAsync(Commands(items)[change]);

        (await CollectionAsync()).Should().NotBeEquivalentTo(before);
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task Somebody_else_cannot_change_an_item(string change)
    {
        var owner = _user.UserId;
        var items = await AddItemsAsync();
        var before = await CollectionAsync();

        _user.UserId = Guid.NewGuid().ToString();
        // They have a collection of their own.
        await AddItemsAsync();
        await this.Awaiting(t => t.Dispatcher.SendAnyAsync(Commands(items)[change])).Should().ThrowAsync<KeyNotFoundException>();

        _user.UserId = owner;
        (await CollectionAsync()).Should().BeEquivalentTo(before);
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task An_item_that_does_not_exist_cannot_be_changed(string change)
    {
        await AddItemsAsync();
        var before = await CollectionAsync();

        await this.Awaiting(t => t.Dispatcher.SendAnyAsync(Commands(new Items())[change])).Should().ThrowAsync<KeyNotFoundException>();

        (await CollectionAsync()).Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task Changing_an_item_leaves_the_others_alone()
    {
        await Dispatcher.SendAsync(new AddAccessoryCommand { Name = "Zapper" });
        await Dispatcher.SendAsync(new AddAccessoryCommand { Name = "Multitap" });
        await Dispatcher.SendAsync(new AddAccessoryCommand { Name = "Link cable" });
        var accessories = await Dispatcher.QueryAsync(new GetMyAccessoriesQuery());
        accessories.Select(a => a.Name).Should().Equal("Zapper", "Multitap", "Link cable");

        await Dispatcher.SendAsync(new UpdateAccessoryCommand { Key = accessories[0].Key, Name = "Super Scope" });
        await Dispatcher.SendAsync(new DeleteAccessoryCommand { Key = accessories[1].Key });
        await Dispatcher.SendAsync(new AddAccessoryCommand { Name = "Rumble Pak" });

        (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Select(a => a.Name)
            .Should().Equal(["Super Scope", "Link cable", "Rumble Pak"], "they stay in the order they were added");
    }

    [Fact]
    public async Task Games_and_consoles_are_in_the_order_they_were_added()
    {
        await Dispatcher.SendAsync(new AddGameCommand { Title = "Tetris", Platform = "Game Boy" });
        await Dispatcher.SendAsync(new AddGameCommand { Title = "Pikmin", Platform = "GameCube" });
        await Dispatcher.SendAsync(new AddGameCommand { Title = "Celeste", Platform = "Game Boy" });
        await Dispatcher.SendAsync(new AddConsoleCommand { Name = "PlayStation", Manufacturer = "Sony" });
        await Dispatcher.SendAsync(new AddConsoleCommand { Name = "Wii", Manufacturer = "Nintendo" });
        await Dispatcher.SendAsync(new AddConsoleCommand { Name = "GameCube", Manufacturer = "Nintendo" });

        (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Select(g => g.Title).Should().Equal("Tetris", "Pikmin", "Celeste");
        (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Select(c => c.Name).Should().Equal("PlayStation", "Wii", "GameCube");
    }

    [Fact]
    public async Task When_an_item_was_added_never_changes()
    {
        var added = _time.GetUtcNow().UtcDateTime;
        var items = await AddItemsAsync();
        (await AddedAtAsync()).Should().Equal(added, added, added);

        var commands = Commands(items);
        foreach (var change in new[] { "AcquireGame", "UpdateGame", "AcquireConsole", "UpdateConsole", "AcquireAccessory", "UpdateAccessory" })
        {
            _time.Advance(TimeSpan.FromDays(1));
            await Dispatcher.SendAsync(commands[$"{change}Command"]);
        }

        (await AddedAtAsync()).Should().Equal(added, added, added);
        (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().AddedAt!.Value.Kind.Should().Be(DateTimeKind.Utc);
    }

    /// <summary>When the current user's game, console and accessory were added.</summary>
    private async Task<IReadOnlyList<DateTime?>> AddedAtAsync() =>
    [
        (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().AddedAt,
        (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Single().AddedAt,
        (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Single().AddedAt
    ];

    /// <summary>The keys of a user's items; ones that don't exist until they are added.</summary>
    private sealed record Items
    {
        public Guid Game { get; init; } = Guid.NewGuid();
        public Guid AddOn { get; init; } = Guid.NewGuid();
        public Guid Console { get; init; } = Guid.NewGuid();
        public Guid Accessory { get; init; } = Guid.NewGuid();
    }

    /// <summary>Adds one of everything to the current user's wishlist.</summary>
    private async Task<Items> AddItemsAsync()
    {
        const CollectionStatus wishlist = CollectionStatus.Wishlist;
        await Dispatcher.SendAsync(new AddGameCommand { Title = "Tetris", Platform = "Game Boy", Status = wishlist });
        var game = (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().Key;
        await Dispatcher.SendAsync(new AddAddOnCommand { GameKey = game, Title = "Tetris DX", Status = wishlist });
        await Dispatcher.SendAsync(new AddConsoleCommand { Name = "Game Boy", Manufacturer = "Nintendo", Status = wishlist });
        await Dispatcher.SendAsync(new AddAccessoryCommand { Name = "Link cable", Status = wishlist });

        return new Items
        {
            Game = game,
            AddOn = (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().AddOns.Single().Key,
            Console = (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Single().Key,
            Accessory = (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Single().Key
        };
    }

    /// <summary>Everything in the current user's collection.</summary>
    private async Task<object> CollectionAsync() => new
    {
        Games = await Dispatcher.QueryAsync(new GetMyGamesQuery()),
        Consoles = await Dispatcher.QueryAsync(new GetMyConsolesQuery()),
        Accessories = await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())
    };

    private sealed class FakeUserContext : IUserContext
    {
        public string UserId { get; set; } = Guid.NewGuid().ToString();
        public bool IsAdmin => false;
    }

    private sealed class NoPictureStorage : IPictureStorageService
    {
        public Task UploadAsync(PictureLocation location, Stream content, string contentType, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<Stream?> DownloadAsync(PictureLocation location, CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);

        public Task DeleteAsync(PictureLocation location, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task DeleteFolderAsync(PictureFolder folder, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
