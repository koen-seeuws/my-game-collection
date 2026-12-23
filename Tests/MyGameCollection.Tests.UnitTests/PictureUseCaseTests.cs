using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Commands.AddPicture;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Commands.ClearThumbnailUrl;
using MyGameCollection.Application.Abstractions.Commands.DeletePicture;
using MyGameCollection.Application.Abstractions.Commands.SelectThumbnail;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Application.Abstractions.Queries.GetMyPicture;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.Migrations;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>Adding, showing, choosing and deleting pictures through the dispatcher, on a migrated SQLite database.</summary>
public sealed class PictureUseCaseTests : IDisposable
{
    private const string IgdbCover = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1234.jpg";

    private readonly string _folder = Directory.CreateTempSubdirectory("mgc-picture-use-cases-").FullName;
    private readonly FakeUserContext _user = new() { UserId = Guid.NewGuid().ToString().ToUpperInvariant() };
    private readonly MemoryPictureStorage _storage = new();
    private readonly ServiceProvider _services;

    public PictureUseCaseTests()
    {
        var connectionString = $"Data Source={Path.Combine(_folder, "games.db")}";
        DatabaseMigrator.MigrateUp(connectionString, DatabaseProvider.Sqlite);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IUserContext>(_user);
        services.AddSingleton<IPictureStorageService>(_storage);
        services.AddGameCollectionApplicationServices();
        services.AddSqlLitePersistenceServices(new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>("ConnectionStrings:Database", connectionString)])
            .Build());
        _services = services.BuildServiceProvider();
    }

    private IUseCaseDispatcher Dispatcher => _services.GetRequiredService<IUseCaseDispatcher>();

    public static TheoryData<CollectionItemType> ItemTypes => new(Enum.GetValues<CollectionItemType>());

    public void Dispose()
    {
        _services.Dispose();
        SqliteConnection.ClearAllPools();
        Directory.Delete(_folder, recursive: true);
    }

    [Theory]
    [MemberData(nameof(ItemTypes))]
    public async Task A_picture_can_be_added_shown_chosen_and_deleted(CollectionItemType itemType)
    {
        var item = await AddItemAsync(itemType);

        var first = await AddPictureAsync(itemType, item, PictureSamples.Jpeg);
        var second = await AddPictureAsync(itemType, item, PictureSamples.Png);

        (await PicturesAsync(itemType)).Should().BeEquivalentTo(new Pictures(IgdbCover, [first, second], null),
            options => options.WithStrictOrdering());
        (await ShowAsync(itemType, item, second)).Should().BeEquivalentTo(("image/png", PictureSamples.Png));
        _storage.Pictures.Keys.Should().BeEquivalentTo(
        [
            new PictureLocation(_user.UserId, itemType, item, first),
            new PictureLocation(_user.UserId, itemType, item, second)
        ]);

        await SelectAsync(itemType, item, second);
        (await PicturesAsync(itemType)).Should().BeEquivalentTo(new Pictures(IgdbCover, [first, second], second));

        await SelectAsync(itemType, item, null);
        (await PicturesAsync(itemType)).Should().BeEquivalentTo(new Pictures(IgdbCover, [first, second], null));

        await SelectAsync(itemType, item, first);
        await Dispatcher.SendAsync(new DeletePictureCommand { ItemType = itemType, ItemKey = item, PictureKey = first });
        (await PicturesAsync(itemType)).Should().BeEquivalentTo(new Pictures(IgdbCover, [second], null));
        (await ShowAsync(itemType, item, first)).Should().BeNull();
        _storage.Pictures.Keys.Should().ContainSingle().Which.PictureKey.Should().Be(second);
    }

    [Theory]
    [MemberData(nameof(ItemTypes))]
    public async Task Deleting_an_item_deletes_its_pictures(CollectionItemType itemType)
    {
        var item = await AddItemAsync(itemType);
        await AddPictureAsync(itemType, item, PictureSamples.Jpeg);
        await AddPictureAsync(itemType, item, PictureSamples.Png);

        await DeleteItemAsync(itemType, item);

        _storage.Pictures.Should().BeEmpty();
        (await PicturesAsync(itemType)).Should().BeNull();
    }

    [Fact]
    public async Task Somebody_else_cannot_see_or_change_a_picture()
    {
        var game = await AddItemAsync(CollectionItemType.Game);
        var picture = await AddPictureAsync(CollectionItemType.Game, game, PictureSamples.Jpeg);

        _user.UserId = Guid.NewGuid().ToString().ToUpperInvariant();
        await AddItemAsync(CollectionItemType.Game);

        (await ShowAsync(CollectionItemType.Game, game, picture)).Should().BeNull();
        await this.Awaiting(t => t.SelectAsync(CollectionItemType.Game, game, picture)).Should().ThrowAsync<KeyNotFoundException>();
        await this.Awaiting(t => t.AddPictureAsync(CollectionItemType.Game, game, PictureSamples.Jpeg)).Should().ThrowAsync<KeyNotFoundException>();
        await Dispatcher.Awaiting(d => d.SendAsync(new DeletePictureCommand
        {
            ItemType = CollectionItemType.Game, ItemKey = game, PictureKey = picture
        })).Should().ThrowAsync<KeyNotFoundException>();
        _storage.Pictures.Should().ContainSingle();
    }

    [Fact]
    public async Task A_picture_is_only_found_with_its_own_item()
    {
        var game = await AddItemAsync(CollectionItemType.Game);
        var console = await AddItemAsync(CollectionItemType.Console);
        var picture = await AddPictureAsync(CollectionItemType.Game, game, PictureSamples.Jpeg);

        (await ShowAsync(CollectionItemType.Console, console, picture)).Should().BeNull();
        (await ShowAsync(CollectionItemType.Game, Guid.NewGuid(), picture)).Should().BeNull();
    }

    [Fact]
    public async Task Nothing_changes_when_the_storage_is_unavailable()
    {
        var game = await AddItemAsync(CollectionItemType.Game);
        var picture = await AddPictureAsync(CollectionItemType.Game, game, PictureSamples.Jpeg);
        await SelectAsync(CollectionItemType.Game, game, picture);
        _storage.Unavailable = true;

        await this.Awaiting(t => t.AddPictureAsync(CollectionItemType.Game, game, PictureSamples.Png))
            .Should().ThrowAsync<PictureStorageUnavailableException>();
        await Dispatcher.Awaiting(d => d.SendAsync(new DeletePictureCommand
        {
            ItemType = CollectionItemType.Game, ItemKey = game, PictureKey = picture
        })).Should().ThrowAsync<PictureStorageUnavailableException>();
        await this.Awaiting(t => t.DeleteItemAsync(CollectionItemType.Game, game)).Should().ThrowAsync<PictureStorageUnavailableException>();

        (await PicturesAsync(CollectionItemType.Game)).Should().BeEquivalentTo(new Pictures(IgdbCover, [picture], picture));
    }

    [Theory]
    [InlineData(CollectionItemType.Game)]
    [InlineData(CollectionItemType.Console)]
    [InlineData(CollectionItemType.Accessory)]
    public async Task Clearing_the_thumbnail_url_keeps_the_own_pictures(CollectionItemType itemType)
    {
        var item = await AddItemAsync(itemType);
        var picture = await AddPictureAsync(itemType, item, PictureSamples.Jpeg);
        await SelectAsync(itemType, item, picture);

        await Dispatcher.SendAsync(new ClearThumbnailUrlCommand { ItemType = itemType, ItemKey = item });

        (await PicturesAsync(itemType)).Should().BeEquivalentTo(new Pictures(null, [picture], picture));
        (await ShowAsync(itemType, item, picture)).Should().NotBeNull();
    }

    [Fact]
    public async Task Clearing_the_thumbnail_url_of_an_unknown_item_fails()
    {
        await AddItemAsync(CollectionItemType.Game);

        await Dispatcher.Awaiting(d => d.SendAsync(new ClearThumbnailUrlCommand { ItemType = CollectionItemType.Game, ItemKey = Guid.NewGuid() }))
            .Should().ThrowAsync<KeyNotFoundException>();

        (await PicturesAsync(CollectionItemType.Game))!.ThumbnailUrl.Should().Be(IgdbCover);
    }

    // ---- Every kind of item, seen the same way ----

    private sealed record Pictures(string? ThumbnailUrl, IReadOnlyList<Guid> Keys, Guid? ThumbnailKey);

    /// <summary>Adds the only item of its kind, with a thumbnail from IGDB.</summary>
    private async Task<Guid> AddItemAsync(CollectionItemType itemType)
    {
        switch (itemType)
        {
            case CollectionItemType.Game:
                await Dispatcher.SendAsync(new AddGameCommand { Title = "Super Mario World", Platform = "Super Nintendo", ThumbnailUrl = IgdbCover });
                return (await Dispatcher.QueryAsync(new GetMyGamesQuery())).Single().Key;
            case CollectionItemType.Console:
                await Dispatcher.SendAsync(new AddConsoleCommand { Name = "Super Nintendo", Manufacturer = "Nintendo", ThumbnailUrl = IgdbCover });
                return (await Dispatcher.QueryAsync(new GetMyConsolesQuery())).Single().Key;
            default:
                await Dispatcher.SendAsync(new AddAccessoryCommand { Name = "Super Scope", ThumbnailUrl = IgdbCover });
                return (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery())).Single().Key;
        }
    }

    private Task DeleteItemAsync(CollectionItemType itemType, Guid key) => Dispatcher.SendAsync(itemType switch
    {
        CollectionItemType.Game => new DeleteGameCommand { Key = key },
        CollectionItemType.Console => new DeleteConsoleCommand { Key = key },
        _ => (ICommand)new DeleteAccessoryCommand { Key = key }
    });

    private async Task<Pictures?> PicturesAsync(CollectionItemType itemType) => itemType switch
    {
        CollectionItemType.Game => (await Dispatcher.QueryAsync(new GetMyGamesQuery()))
            .Select(g => new Pictures(g.ThumbnailUrl, g.PictureKeys, g.ThumbnailPictureKey)).SingleOrDefault(),
        CollectionItemType.Console => (await Dispatcher.QueryAsync(new GetMyConsolesQuery()))
            .Select(c => new Pictures(c.ThumbnailUrl, c.PictureKeys, c.ThumbnailPictureKey)).SingleOrDefault(),
        _ => (await Dispatcher.QueryAsync(new GetMyAccessoriesQuery()))
            .Select(a => new Pictures(a.ThumbnailUrl, a.PictureKeys, a.ThumbnailPictureKey)).SingleOrDefault()
    };

    private async Task<Guid> AddPictureAsync(CollectionItemType itemType, Guid item, byte[] content) =>
        (await Dispatcher.SendAsync(new AddPictureCommand { ItemType = itemType, ItemKey = item, Content = content })).Key;

    private Task SelectAsync(CollectionItemType itemType, Guid item, Guid? picture) =>
        Dispatcher.SendAsync(new SelectThumbnailCommand { ItemType = itemType, ItemKey = item, PictureKey = picture });

    private async Task<(string ContentType, byte[] Content)?> ShowAsync(CollectionItemType itemType, Guid item, Guid picture)
    {
        var reply = await Dispatcher.QueryAsync(new GetMyPictureQuery { ItemType = itemType, ItemKey = item, PictureKey = picture });
        if (reply is null)
            return null;

        using var content = new MemoryStream();
        await using (reply.Content)
            await reply.Content.CopyToAsync(content);
        return (reply.ContentType, content.ToArray());
    }

    private sealed class FakeUserContext : IUserContext
    {
        public required string UserId { get; set; }
        public bool IsAdmin => false;
    }

    private sealed class MemoryPictureStorage : IPictureStorageService
    {
        public Dictionary<PictureLocation, byte[]> Pictures { get; } = [];
        public bool Unavailable { get; set; }

        public async Task UploadAsync(PictureLocation location, Stream content, string contentType, CancellationToken cancellationToken = default)
        {
            EnsureAvailable();
            using var copy = new MemoryStream();
            await content.CopyToAsync(copy, cancellationToken);
            Pictures[location] = copy.ToArray();
        }

        public Task<Stream?> DownloadAsync(PictureLocation location, CancellationToken cancellationToken = default)
        {
            EnsureAvailable();
            return Task.FromResult<Stream?>(Pictures.TryGetValue(location, out var content) ? new MemoryStream(content) : null);
        }

        public Task DeleteAsync(PictureLocation location, CancellationToken cancellationToken = default)
        {
            EnsureAvailable();
            Pictures.Remove(location);
            return Task.CompletedTask;
        }

        private void EnsureAvailable()
        {
            if (Unavailable)
                throw new PictureStorageUnavailableException("The storage is unavailable.");
        }
    }
}
