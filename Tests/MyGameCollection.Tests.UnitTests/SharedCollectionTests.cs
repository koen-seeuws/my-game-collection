using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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
using MyGameCollection.Application.Abstractions.Commands.ChangeMemberRole;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Commands.LeaveCollection;
using MyGameCollection.Application.Abstractions.Commands.ShareCollection;
using MyGameCollection.Application.Abstractions.Commands.StopSharingCollection;
using MyGameCollection.Application.Abstractions.Commands.UpdateAccessory;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Queries.GetCollectionMembers;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Application.Abstractions.Queries.GetMyCollections;
using MyGameCollection.Application.Abstractions.Queries.GetMyCollectionSummary;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Application.Abstractions.Queries.GetMyPicture;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.Identity;
using MyGameCollection.Infrastructure.Migrations;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Alice shares her collection with a viewer and an editor, but not with a stranger. Through the dispatcher, on a
/// migrated SQLite database with accounts.
/// </summary>
public sealed class SharedCollectionTests : IAsyncLifetime
{
    private static readonly DateOnly Today = new(2026, 12, 23);

    private readonly string _folder = Directory.CreateTempSubdirectory("mgc-shared-collection-").FullName;
    private readonly FakeUserContext _user = new();
    private readonly ServiceProvider _services;

    private string _alice = default!;
    private string _viewer = default!;
    private string _editor = default!;
    private string _stranger = default!;

    /// <summary>What is in Alice's collection.</summary>
    private Items _items = default!;

    public SharedCollectionTests()
    {
        var connectionString = $"Data Source={Path.Combine(_folder, "games.db")}";
        DatabaseMigrator.MigrateUp(connectionString, DatabaseProvider.Sqlite);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IUserContext>(_user);
        services.AddSingleton<IPictureStorageService, OnePictureStorage>();
        services.AddGameCollectionApplicationServices();
        services.AddSqlLitePersistenceServices(new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>("ConnectionStrings:Database", connectionString)])
            .Build());
        services.AddAccountServices(options => options.UseSqlite(connectionString));
        _services = services.BuildServiceProvider();
    }

    private IUseCaseDispatcher Dispatcher => _services.GetRequiredService<IUseCaseDispatcher>();

    public async Task InitializeAsync()
    {
        _alice = await CreateAccountAsync("Alice", "Archer");
        _viewer = await CreateAccountAsync("Victor", "Viewer");
        _editor = await CreateAccountAsync("Edith", "Editor");
        _stranger = await CreateAccountAsync("Sam", "Stranger");

        _user.UserId = _alice;
        _items = await AddItemsAsync();
        await ShareAsync("victor@example.com", CollectionRole.Viewer);
        await ShareAsync("edith@example.com", CollectionRole.Editor);
    }

    public async Task DisposeAsync()
    {
        await _services.DisposeAsync();
        SqliteConnection.ClearAllPools();
        Directory.Delete(_folder, recursive: true);
    }

    // ---- Changing items ----

    /// <summary>Every command that changes something in a collection, also one that adds to it.</summary>
    public static TheoryData<string> Changes => new(Commands(new Items(), "").Keys);

    private static Dictionary<string, ICommand> Commands(Items items, string collectionKey) => new ICommand[]
    {
        new AddGameCommand { CollectionKey = collectionKey, Title = "Added", Platform = "Added" },
        new UpdateGameCommand { Key = items.Game, Version = 0, Title = "Changed", Platform = "Changed" },
        new AcquireGameCommand { Key = items.Game, PurchaseDate = Today },
        new DeleteGameCommand { Key = items.Game },
        new AddAddOnCommand { GameKey = items.Game, Title = "Added" },
        new UpdateAddOnCommand { GameKey = items.Game, Key = items.AddOn, Version = 0, Title = "Changed" },
        new AcquireAddOnCommand { GameKey = items.Game, Key = items.AddOn, PurchaseDate = Today },
        new DeleteAddOnCommand { GameKey = items.Game, Key = items.AddOn },
        new AddConsoleCommand { CollectionKey = collectionKey, Name = "Added", Manufacturer = "Added" },
        new UpdateConsoleCommand { Key = items.Console, Version = 0, Name = "Changed", Manufacturer = "Changed" },
        new AcquireConsoleCommand { Key = items.Console, PurchaseDate = Today },
        new DeleteConsoleCommand { Key = items.Console },
        new AddAccessoryCommand { CollectionKey = collectionKey, Name = "Added" },
        new UpdateAccessoryCommand { Key = items.Accessory, Version = 0, Name = "Changed" },
        new AcquireAccessoryCommand { Key = items.Accessory, PurchaseDate = Today },
        new DeleteAccessoryCommand { Key = items.Accessory }
    }.ToDictionary(command => command.GetType().Name);

    [Fact]
    public void Every_command_that_changes_items_is_tested()
    {
        var all = typeof(UpdateGameCommand).Assembly.GetTypes()
            .Where(t => typeof(ICommand).IsAssignableFrom(t)
                        && new[] { "Key", "GameKey", "CollectionKey" }.Any(name => t.GetProperty(name) is not null))
            .Except([typeof(LeaveCollectionCommand)]);

        Commands(new Items(), "").Keys.Should().BeEquivalentTo(all.Select(t => t.Name));
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task An_editor_can_change_the_collection(string change)
    {
        var before = await CollectionAsync();

        _user.UserId = _editor;
        await Dispatcher.SendAsync(Commands(_items, _alice)[change]);

        (await CollectionAsync()).Should().NotBeEquivalentTo(before);
        (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Should().BeEmpty("nothing ends up in the editor's own collection");
        (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Should().BeEmpty();
        (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task A_viewer_cannot_change_the_collection(string change)
    {
        var before = await CollectionAsync();

        _user.UserId = _viewer;
        await this.Awaiting(t => t.Dispatcher.SendAsync(Commands(_items, _alice)[change])).Should()
            .ThrowAsync<UnauthorizedAccessException>().WithMessage("You can look at this collection, but not change it.");

        (await CollectionAsync()).Should().BeEquivalentTo(before);
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public async Task A_stranger_cannot_change_the_collection(string change)
    {
        var before = await CollectionAsync();

        _user.UserId = _stranger;
        await this.Awaiting(t => t.Dispatcher.SendAsync(Commands(_items, _alice)[change])).Should().ThrowAsync<KeyNotFoundException>();

        (await CollectionAsync()).Should().BeEquivalentTo(before);
    }

    // ---- Looking at items ----

    [Fact]
    public void Every_query_about_a_collection_is_tested()
    {
        typeof(GetMyGamesQuery).Assembly.GetTypes().Where(t => t.GetProperty("CollectionKey") is not null && t.Name.EndsWith("Query"))
            .Should().BeEquivalentTo([typeof(GetMyGamesQuery), typeof(GetMyConsolesQuery), typeof(GetMyAccessoriesQuery), typeof(GetMyCollectionSummaryQuery)]);
    }

    [Fact]
    public async Task The_owner_sees_prices_and_notes_and_so_does_an_editor()
    {
        await BuyEverythingAsync();
        var owner = await SeenByAsync(_alice);
        var editor = await SeenByAsync(_editor);

        owner.Prices.Should().Equal(10m, 20m, 30m, 40m);
        owner.Notes.Should().Equal("Game note", "Add-on note", "Console note", "Accessory note");
        owner.TotalSpent.Should().Be(100m);
        editor.Should().BeEquivalentTo(owner);
    }

    [Fact]
    public async Task A_viewer_sees_the_items_without_prices_and_notes()
    {
        await BuyEverythingAsync();
        var owner = await SeenByAsync(_alice);
        var viewer = await SeenByAsync(_viewer);

        viewer.Names.Should().Equal("Tetris", "Tetris DX", "Game Boy", "Link cable");
        viewer.Prices.Should().Equal(null, null, null, null);
        viewer.Notes.Should().Equal(null, null, null, null);
        viewer.TotalSpent.Should().BeNull();
        viewer.OwnedGames.Should().Be(owner.OwnedGames).And.Be(1);
    }

    [Fact]
    public async Task A_stranger_sees_nothing_and_cannot_tell_whether_there_is_a_collection()
    {
        _user.UserId = _stranger;

        foreach (var key in new[] { _alice, Guid.NewGuid().ToString() })
        {
            var refusals = new List<string>();
            foreach (var query in new Func<Task>[]
                     {
                         () => Dispatcher.QueryAsync(new GetMyGamesQuery { CollectionKey = key }),
                         () => Dispatcher.QueryAsync(new GetMyConsolesQuery { CollectionKey = key }),
                         () => Dispatcher.QueryAsync(new GetMyAccessoriesQuery { CollectionKey = key }),
                         () => Dispatcher.QueryAsync(new GetMyCollectionSummaryQuery { CollectionKey = key }),
                         () => Dispatcher.SendAsync(new AddGameCommand { CollectionKey = key, Title = "Added", Platform = "Added" })
                     })
                refusals.Add((await query.Should().ThrowAsync<KeyNotFoundException>()).Which.Message);

            refusals.Should().AllBe("This collection is not shared with you (any more).");
        }

        (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Should().BeEmpty();
    }

    [Theory]
    [InlineData(CollectionItemType.Game)]
    [InlineData(CollectionItemType.Console)]
    [InlineData(CollectionItemType.Accessory)]
    public async Task Pictures_are_only_shown_to_who_the_collection_is_shared_with(CollectionItemType itemType)
    {
        var (item, picture) = itemType switch
        {
            CollectionItemType.Game => (_items.Game, (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().PictureKeys.Single()),
            CollectionItemType.Console => (_items.Console, (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Single().PictureKeys.Single()),
            _ => (_items.Accessory, (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Single().PictureKeys.Single())
        };

        async Task<bool> IsShownToAsync(string userId)
        {
            _user.UserId = userId;
            return await Dispatcher.QueryAsync(new GetMyPictureQuery { ItemType = itemType, ItemKey = item, PictureKey = picture }) is not null;
        }

        (await IsShownToAsync(_alice)).Should().BeTrue();
        (await IsShownToAsync(_viewer)).Should().BeTrue();
        (await IsShownToAsync(_editor)).Should().BeTrue();
        (await IsShownToAsync(_stranger)).Should().BeFalse();
    }

    // ---- Sharing ----

    [Fact]
    public async Task The_owner_sees_who_it_is_shared_with()
    {
        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Select(m => (m.UserId.ToLowerInvariant(), m.Name, m.Email, m.Role)).Should().Equal(
            (_viewer, "Victor Viewer", "victor@example.com", CollectionRole.Viewer),
            (_editor, "Edith Editor", "edith@example.com", CollectionRole.Editor));

        // Members don't see each other: this is about their own collection.
        _user.UserId = _editor;
        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Should().BeEmpty();
    }

    [Fact]
    public async Task Everybody_sees_the_collections_they_can_open()
    {
        _user.UserId = _editor;
        await ShareAsync("victor@example.com", CollectionRole.Editor);

        (await CollectionsOfAsync(_viewer)).Should().Equal(
            (_viewer, "Victor Viewer", CollectionRole.Owner),
            (_alice, "Alice Archer", CollectionRole.Viewer),
            (_editor, "Edith Editor", CollectionRole.Editor));
        (await CollectionsOfAsync(_stranger)).Should().Equal((_stranger, "Sam Stranger", CollectionRole.Owner));
    }

    [Theory]
    [InlineData("nobody@example.com", "Nobody has an account with this email address. An administrator can invite them first.")]
    [InlineData("VICTOR@example.com", "The collection is already shared with them.")]
    [InlineData("alice@example.com", "This is your own collection.")]
    public async Task Sharing_is_refused_with_a_reason(string email, string reason)
    {
        await this.Awaiting(t => t.ShareAsync(email, CollectionRole.Editor)).Should()
            .ThrowAsync<InvalidOperationException>().WithMessage(reason);

        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Select(m => m.Role)
            .Should().Equal(CollectionRole.Viewer, CollectionRole.Editor);
    }

    [Theory]
    [InlineData("sam@example.com", CollectionRole.Owner)]
    [InlineData("sam", CollectionRole.Viewer)]
    [InlineData("", CollectionRole.Viewer)]
    public async Task Invalid_sharing_is_refused(string email, CollectionRole role)
    {
        await this.Awaiting(t => t.ShareAsync(email, role)).Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task A_viewer_can_become_an_editor_and_the_other_way_around()
    {
        await Dispatcher.SendAsync(new ChangeMemberRoleCommand { UserId = _viewer, Role = CollectionRole.Editor });
        await Dispatcher.SendAsync(new ChangeMemberRoleCommand { UserId = _editor, Role = CollectionRole.Viewer });

        _user.UserId = _viewer;
        await Dispatcher.SendAsync(new DeleteGameCommand { Key = _items.Game });
        _user.UserId = _editor;
        await this.Awaiting(t => t.Dispatcher.SendAsync(new DeleteConsoleCommand { Key = _items.Console }))
            .Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task It_can_be_shared_no_longer()
    {
        await Dispatcher.SendAsync(new StopSharingCollectionCommand { UserId = _editor });

        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Should().ContainSingle(m => m.Name == "Victor Viewer");
        await AssertHasNoAccessAsync(_editor);
    }

    [Fact]
    public async Task Somebody_can_leave_a_collection()
    {
        _user.UserId = _viewer;
        await Dispatcher.SendAsync(new LeaveCollectionCommand { CollectionKey = _alice });

        await AssertHasNoAccessAsync(_viewer);
        _user.UserId = _alice;
        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Should().ContainSingle(m => m.Name == "Edith Editor");
    }

    [Fact]
    public async Task Nobody_can_change_who_somebody_elses_collection_is_shared_with()
    {
        // These are always about their own collection, which isn't shared.
        _user.UserId = _editor;
        await this.Awaiting(t => t.Dispatcher.SendAsync(new ChangeMemberRoleCommand { UserId = _viewer, Role = CollectionRole.Editor }))
            .Should().ThrowAsync<KeyNotFoundException>();
        await this.Awaiting(t => t.Dispatcher.SendAsync(new StopSharingCollectionCommand { UserId = _viewer })).Should().ThrowAsync<KeyNotFoundException>();

        _user.UserId = _stranger;
        await this.Awaiting(t => t.Dispatcher.SendAsync(new LeaveCollectionCommand { CollectionKey = _alice })).Should().ThrowAsync<KeyNotFoundException>();

        _user.UserId = _alice;
        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Select(m => m.Role).Should().Equal(CollectionRole.Viewer, CollectionRole.Editor);
    }

    [Fact]
    public async Task An_empty_collection_can_be_shared()
    {
        _user.UserId = _stranger;
        await ShareAsync("victor@example.com", CollectionRole.Viewer);

        _user.UserId = _viewer;
        (await Dispatcher.QueryAsync(new GetMyGamesQuery { CollectionKey = _stranger })).Should().BeEmpty();
    }

    [Fact]
    public async Task Somebody_whose_account_is_gone_can_still_be_removed()
    {
        await using (var scope = _services.CreateAsyncScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            (await users.DeleteAsync((await users.FindByIdAsync(_viewer))!)).Succeeded.Should().BeTrue();
        }

        var member = (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).First();
        member.Name.Should().BeNull();
        member.Email.Should().BeNull();
        await Dispatcher.SendAsync(new StopSharingCollectionCommand { UserId = member.UserId });

        (await Dispatcher.QueryAsync(new GetCollectionMembersQuery())).Should().ContainSingle(m => m.Name == "Edith Editor");
    }

    // ---- Changing the same thing ----

    [Theory]
    [InlineData(nameof(UpdateGameCommand))]
    [InlineData(nameof(UpdateAddOnCommand))]
    [InlineData(nameof(UpdateConsoleCommand))]
    [InlineData(nameof(UpdateAccessoryCommand))]
    public async Task A_change_that_is_based_on_an_older_version_is_refused(string change)
    {
        // Both opened the form before either of them saved it.
        var command = Commands(_items, _alice)[change];
        _user.UserId = _editor;
        await Dispatcher.SendAsync(command);
        var changed = await CollectionAsync();

        _user.UserId = _alice;
        await this.Awaiting(t => t.Dispatcher.SendAsync(command)).Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("It was changed in the meantime.*");

        (await CollectionAsync()).Should().BeEquivalentTo(changed);
    }

    [Fact]
    public async Task Changing_an_add_on_does_not_get_in_the_way_of_changing_its_game()
    {
        _user.UserId = _editor;
        await Dispatcher.SendAsync(new AddAddOnCommand { GameKey = _items.Game, Title = "Added" });
        await Dispatcher.SendAsync(new UpdateAddOnCommand { GameKey = _items.Game, Key = _items.AddOn, Version = 0, Title = "Changed" });

        _user.UserId = _alice;
        await Dispatcher.SendAsync(new UpdateGameCommand { Key = _items.Game, Version = 0, Title = "Changed too", Platform = "Game Boy" });

        var game = (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single();
        game.Title.Should().Be("Changed too");
        game.AddOns.Select(a => a.Title).Should().BeEquivalentTo("Changed", "Added");
    }

    // ---- Helpers ----

    /// <summary>The keys of a user's items; ones that don't exist until they are added.</summary>
    private sealed record Items
    {
        public Guid Game { get; init; } = Guid.NewGuid();
        public Guid AddOn { get; init; } = Guid.NewGuid();
        public Guid Console { get; init; } = Guid.NewGuid();
        public Guid Accessory { get; init; } = Guid.NewGuid();
    }

    /// <summary>What somebody sees of Alice's collection; prices and notes in the order of the names.</summary>
    private sealed record Seen(IReadOnlyList<string> Names, IReadOnlyList<decimal?> Prices, IReadOnlyList<string?> Notes, decimal? TotalSpent, int OwnedGames);

    /// <summary>Gives everything in Alice's collection a price: what is only wished for has none.</summary>
    private async Task BuyEverythingAsync()
    {
        await Dispatcher.SendAsync(new AcquireGameCommand { Key = _items.Game, PurchaseDate = Today, PurchasePrice = 10 });
        await Dispatcher.SendAsync(new AcquireAddOnCommand { GameKey = _items.Game, Key = _items.AddOn, PurchaseDate = Today, PurchasePrice = 20 });
        await Dispatcher.SendAsync(new AcquireConsoleCommand { Key = _items.Console, PurchaseDate = Today, PurchasePrice = 30 });
        await Dispatcher.SendAsync(new AcquireAccessoryCommand { Key = _items.Accessory, PurchaseDate = Today, PurchasePrice = 40 });
    }

    private async Task<Seen> SeenByAsync(string userId)
    {
        _user.UserId = userId;
        var game = (await Dispatcher.QueryAsync(new GetMyGamesQuery { CollectionKey = _alice })).Single();
        var addOn = game.AddOns.Single();
        var console = (await Dispatcher.QueryAsync(new GetMyConsolesQuery { CollectionKey = _alice })).Single();
        var accessory = (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery { CollectionKey = _alice.ToUpperInvariant() })).Single();
        var summary = await Dispatcher.QueryAsync(new GetMyCollectionSummaryQuery { CollectionKey = _alice });

        return new Seen(
            [game.Title, addOn.Title, console.Name, accessory.Name],
            [game.PurchasePrice, addOn.PurchasePrice, console.PurchasePrice, accessory.PurchasePrice],
            [game.Notes, addOn.Notes, console.Notes, accessory.Notes],
            summary.TotalSpent,
            summary.OwnedGames);
    }

    private async Task AssertHasNoAccessAsync(string userId)
    {
        _user.UserId = userId;
        (await Dispatcher.QueryAsync(new GetMyCollectionsQuery())).Should().ContainSingle(c => c.Role == CollectionRole.Owner);
        await this.Awaiting(t => t.Dispatcher.QueryAsync(new GetMyGamesQuery { CollectionKey = _alice })).Should().ThrowAsync<KeyNotFoundException>();
        await this.Awaiting(t => t.Dispatcher.SendAsync(new DeleteGameCommand { Key = _items.Game })).Should().ThrowAsync<KeyNotFoundException>();
    }

    private async Task<IEnumerable<(string, string, CollectionRole)>> CollectionsOfAsync(string userId)
    {
        _user.UserId = userId;
        return (await Dispatcher.QueryAsync(new GetMyCollectionsQuery())).Select(c => (c.Key, c.OwnerName, c.Role));
    }

    private Task ShareAsync(string email, CollectionRole role) =>
        Dispatcher.SendAsync(new ShareCollectionCommand { Email = email, Role = role });

    private async Task<string> CreateAccountAsync(string firstName, string lastName)
    {
        await using var scope = _services.CreateAsyncScope();
        var email = $"{firstName.ToLowerInvariant()}@example.com";
        var user = new AppUser { UserName = email, Email = email, FirstName = firstName, LastName = lastName };
        (await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().CreateAsync(user)).Succeeded.Should().BeTrue();
        return user.Id;
    }

    /// <summary>Adds one of everything to the current user's wishlist, with a picture and a note.</summary>
    private async Task<Items> AddItemsAsync()
    {
        const CollectionStatus wishlist = CollectionStatus.Wishlist;
        await Dispatcher.SendAsync(new AddGameCommand
        {
            Title = "Tetris", Platform = "Game Boy", Status = wishlist, Notes = "Game note", Pictures = [PictureSamples.Jpeg]
        });
        var game = (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().Key;
        await Dispatcher.SendAsync(new AddAddOnCommand { GameKey = game, Title = "Tetris DX", Status = wishlist, Notes = "Add-on note" });
        await Dispatcher.SendAsync(new AddConsoleCommand
        {
            Name = "Game Boy", Manufacturer = "Nintendo", Status = wishlist, Notes = "Console note", Pictures = [PictureSamples.Jpeg]
        });
        await Dispatcher.SendAsync(new AddAccessoryCommand
        {
            Name = "Link cable", Status = wishlist, Notes = "Accessory note", Pictures = [PictureSamples.Jpeg]
        });

        return new Items
        {
            Game = game,
            AddOn = (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().AddOns.Single().Key,
            Console = (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Single().Key,
            Accessory = (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Single().Key
        };
    }

    /// <summary>Everything in Alice's collection, as she sees it.</summary>
    private async Task<object> CollectionAsync()
    {
        var user = _user.UserId;
        _user.UserId = _alice;
        try
        {
            return new
            {
                Games = await Dispatcher.QueryAsync(new GetMyGamesQuery()),
                Consoles = await Dispatcher.QueryAsync(new GetMyConsolesQuery()),
                Accessories = await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())
            };
        }
        finally
        {
            _user.UserId = user;
        }
    }

    private sealed class FakeUserContext : IUserContext
    {
        public string UserId { get; set; } = string.Empty;
        public bool IsAdmin => false;
    }

    /// <summary>Has the same picture everywhere.</summary>
    private sealed class OnePictureStorage : IPictureStorageService
    {
        public Task UploadAsync(PictureLocation location, Stream content, string contentType, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<Stream?> DownloadAsync(PictureLocation location, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(new MemoryStream(PictureSamples.Jpeg));

        public Task DeleteAsync(PictureLocation location, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task DeleteFolderAsync(PictureFolder folder, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
