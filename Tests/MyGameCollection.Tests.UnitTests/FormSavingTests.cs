using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Services;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Accessories;
using MyGameCollection.Presentation.Contracts.Consoles;
using MyGameCollection.Presentation.Contracts.Games;
using MyGameCollection.Presentation.Contracts.Pictures;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Saving an item's form: its fields and what was changed about its pictures go to the server in one request. When that
/// fails it can be tried again, as the form stays open.
/// </summary>
public sealed class FormSavingTests : IDisposable
{
    private static readonly Guid Item = Guid.NewGuid();

    private readonly FakeServer _server = new();
    private readonly ServiceProvider _services;

    public FormSavingTests()
    {
        _services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(new HttpClient(_server) { BaseAddress = new Uri("http://localhost/") })
            .AddSingleton<NavigationManager, FakeNavigationManager>()
            .AddMudBlazorSnackbar()
            .AddApiServices()
            .BuildServiceProvider();
    }

    private IEnumerable<string?> Messages => _services.GetRequiredService<ISnackbar>().ShownSnackbars.Select(s => s.Message);

    // ---- A new item ----

    [Fact]
    public void Until_the_item_is_saved_its_pictures_are_shown_from_the_form()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);

        Choose(pictures, "front");
        pictures.ThumbnailKey = Choose(pictures, "back");

        pictures.IsNew.Should().BeTrue();
        pictures.All.Select(p => p.Url).Should().Equal("blob:front", "blob:back");
        pictures.ThumbnailUrl.Should().Be("blob:back");
    }

    [Fact]
    public async Task A_new_item_is_sent_with_its_pictures_in_order_and_the_chosen_thumbnail()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        pictures.ThumbnailKey = Choose(pictures, "back");
        Choose(pictures, "side");

        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal("POST /api/games");
        _server.Title.Should().Be("Tetris");
        _server.Added.Should().Equal("front", "back", "side");
        _server.ThumbnailPictureIndex.Should().Be(1);
        Messages.Should().Equal("'Tetris' added.");
    }

    /// <summary>The page shows the item by its key.</summary>
    [Fact]
    public async Task A_new_item_gets_its_key_once_it_is_saved()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);

        await SaveAsync(pictures);

        pictures.ItemKey.Should().Be(_server.NewKey);
    }

    [Fact]
    public async Task Without_a_choice_the_thumbnail_is_left_alone()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");

        await SaveAsync(pictures);

        _server.Added.Should().Equal("front");
        _server.ThumbnailPictureIndex.Should().BeNull();
    }

    [Fact]
    public async Task Pictures_that_are_still_being_made_smaller_are_waited_for()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        var shrinking = new TaskCompletionSource();
        pictures.Adding = shrinking.Task;

        var saving = SaveAsync(pictures);
        Choose(pictures, "front");
        shrinking.SetResult();
        await saving;

        _server.Added.Should().Equal("front");
    }

    [Theory]
    [InlineData(CollectionItemType.Console, "consoles", true)]
    [InlineData(CollectionItemType.Console, "consoles", false)]
    [InlineData(CollectionItemType.Accessory, "accessories", true)]
    [InlineData(CollectionItemType.Accessory, "accessories", false)]
    public async Task Consoles_and_accessories_are_saved_the_same_way(CollectionItemType itemType, string path, bool isNew)
    {
        var pictures = isNew ? ItemPicturesModel.ForNew(itemType)
            : itemType == CollectionItemType.Console
                ? ItemPicturesModel.From(new GetMyConsolesResponse { Key = Item, Name = "Game Boy", Manufacturer = "Nintendo" })
                : ItemPicturesModel.From(new GetMyAccessoriesResponse { Key = Item, Name = "Link cable" });
        pictures.ThumbnailKey = Choose(pictures, "front");
        var forms = _services.GetRequiredService<FormSavingService>();

        var result = await (itemType == CollectionItemType.Console
            ? forms.SaveAsync(new ConsoleFormModel { Name = "Game Boy", Manufacturer = "Nintendo" }, pictures)
            : forms.SaveAsync(new AccessoryFormModel { Name = "Link cable" }, pictures));

        result.Should().Be(SaveResult.Saved);
        _server.Requests.Should().Equal(isNew ? $"POST /api/{path}" : $"PUT /api/{path}/{Item}");
        pictures.ItemKey.Should().Be(isNew ? _server.NewKey : Item);
        _server.Added.Should().Equal("front");
        (isNew ? _server.ThumbnailPictureIndex : _server.Changes!.Thumbnail!.AddedIndex).Should().Be(0);
    }

    // ---- A saved item ----

    [Fact]
    public async Task Changing_nothing_about_a_saved_items_pictures_changes_nothing()
    {
        var key = Guid.NewGuid();

        (await SaveAsync(Saved([key], thumbnail: key))).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal(UpdateItem);
        _server.Added.Should().BeEmpty();
        _server.Changes.Should().BeEquivalentTo(new PictureChangesRequest());
        Messages.Should().Equal("'Tetris' updated.");
    }

    [Fact]
    public async Task Changes_to_a_saved_items_pictures_are_shown_in_the_form_and_only_sent_when_it_is_saved()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();
        var pictures = Saved([front, back], thumbnail: front);

        pictures.Delete(front);
        pictures.ThumbnailKey = Choose(pictures, "side");

        pictures.All.Select(p => p.Url).Should().Equal("https://images.igdb.com/cover.png", $"api/pictures/Game/{Item}/{back}", "blob:side");
        pictures.ThumbnailUrl.Should().Be("blob:side");
        _server.Requests.Should().BeEmpty();

        await SaveAsync(pictures);

        _server.Requests.Should().Equal(UpdateItem);
        _server.Added.Should().Equal("side");
        _server.Changes.Should().BeEquivalentTo(new PictureChangesRequest { Deleted = [front], Thumbnail = new() { AddedIndex = 0 } });
    }

    [Fact]
    public async Task Another_saved_picture_or_the_igdb_one_can_be_chosen_as_thumbnail()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();

        var pictures = Saved([front, back], thumbnail: front);
        pictures.ThumbnailKey = back;
        await SaveAsync(pictures);
        _server.Changes!.Thumbnail.Should().Be(new PictureChangesRequest.ThumbnailRequest { PictureKey = back });

        pictures = Saved([front, back], thumbnail: back);
        pictures.ThumbnailKey = null;
        await SaveAsync(pictures);
        _server.Changes!.Thumbnail.Should().Be(new PictureChangesRequest.ThumbnailRequest());
    }

    [Fact]
    public async Task A_thumbnail_chosen_and_changed_back_is_no_change()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();
        var pictures = Saved([front, back], thumbnail: front);

        pictures.ThumbnailKey = back;
        pictures.ThumbnailKey = front;
        await SaveAsync(pictures);

        _server.Changes!.Thumbnail.Should().BeNull();
    }

    [Fact]
    public async Task A_new_picture_that_was_deleted_again_is_not_sent()
    {
        var pictures = Saved([]);

        Choose(pictures, "front");
        pictures.ThumbnailKey = Choose(pictures, "back");
        pictures.Delete(pictures.ThumbnailKey.Value);
        pictures.ThumbnailUrl.Should().Be("https://images.igdb.com/cover.png");
        await SaveAsync(pictures);

        _server.Added.Should().Equal("front");
        _server.Changes.Should().BeEquivalentTo(new PictureChangesRequest());
    }

    // ---- When it fails ----

    [Fact]
    public async Task Without_a_connection_nothing_is_saved_and_everything_can_be_tried_again()
    {
        _server.IsReachable = false;
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        pictures.ThumbnailKey = Choose(pictures, "front");

        (await SaveAsync(pictures)).Should().Be(SaveResult.Failed);

        Messages.Should().Equal("'Tetris' is not saved: The server can't be reached. Check your connection and try again.");
        pictures.ThumbnailUrl.Should().Be("blob:front");

        _server.IsReachable = true;
        _server.Requests.Clear();
        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal("POST /api/games");
        _server.Added.Should().Equal("front");
        // The message about the first try is gone.
        Messages.Should().Equal("'Tetris' added.");
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task What_the_server_refuses_can_be_tried_again(HttpStatusCode status)
    {
        _server.Refuse("games", status);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");

        (await SaveAsync(pictures)).Should().Be(SaveResult.Failed);

        pictures.IsNew.Should().BeTrue();
        pictures.All.Select(p => p.Url).Should().Equal("blob:front");
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is not saved:");
    }

    [Fact]
    public async Task Pictures_that_are_too_large_together_are_not_sent()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        for (var i = 0; i < 9; i++)
            pictures.Add(new NewPicture($"{i}", new byte[10 * 1024 * 1024], $"blob:{i}"));

        (await SaveAsync(pictures)).Should().Be(SaveResult.Failed);

        _server.Requests.Should().BeEmpty();
        Messages.Should().ContainSingle().Which.Should().Contain("too large together");
    }

    [Fact]
    public async Task An_item_that_was_deleted_meanwhile_cannot_be_saved()
    {
        _server.Refuse(Item.ToString(), HttpStatusCode.NotFound);
        var pictures = Saved([]);
        Choose(pictures, "front");

        (await SaveAsync(pictures)).Should().Be(SaveResult.Gone);

        _server.Requests.Should().Equal(UpdateItem);
        Messages.Should().Equal("'Tetris' can't be saved: it no longer exists.");
    }

    [Theory]
    [InlineData(false, HttpStatusCode.NotFound, SaveResult.Gone, "'Tetris DX' can't be saved: its game no longer exists.")]
    [InlineData(true, HttpStatusCode.NotFound, SaveResult.Gone, "'Tetris DX' can't be saved: it no longer exists.")]
    [InlineData(false, HttpStatusCode.NoContent, SaveResult.Saved, "'Tetris DX' added.")]
    [InlineData(true, HttpStatusCode.NoContent, SaveResult.Saved, "'Tetris DX' updated.")]
    public async Task An_add_on_tells_how_saving_it_went(bool exists, HttpStatusCode reply, SaveResult expected, string message)
    {
        var addOn = Guid.NewGuid();
        _server.Refuse(exists ? addOn.ToString() : "add-ons", reply);

        var result = await _services.GetRequiredService<FormSavingService>()
            .SaveAsync(new AddOnFormModel { Title = "Tetris DX" }, Item, exists ? addOn : null);

        result.Should().Be(expected);
        _server.Requests.Should().Equal(exists ? $"PUT /api/games/{Item}/add-ons/{addOn}" : $"POST /api/games/{Item}/add-ons");
        Messages.Should().Equal(message);
    }

    // ---- Helpers ----

    private static readonly string UpdateItem = $"PUT /api/games/{Item}";

    private static Guid Choose(ItemPicturesModel pictures, string name) =>
        pictures.Add(new NewPicture(name, PictureSamples.Jpeg, $"blob:{name}"));

    /// <summary>The pictures of a saved game with a thumbnail from IGDB.</summary>
    private static ItemPicturesModel Saved(IReadOnlyList<Guid> keys, Guid? thumbnail = null) => ItemPicturesModel.From(new GetMyGamesResponse
    {
        Key = Item,
        Title = "Tetris",
        Platform = "Game Boy",
        ThumbnailUrl = "https://images.igdb.com/cover.png",
        PictureKeys = keys,
        ThumbnailPictureKey = thumbnail
    });

    private Task<SaveResult> SaveAsync(ItemPicturesModel pictures) => _services.GetRequiredService<FormSavingService>()
        .SaveAsync(new GameFormModel { Title = "Tetris", Platform = "Game Boy" }, pictures);

    public void Dispose() => _services.Dispose();

    private sealed class FakeServer : HttpMessageHandler
    {
        private readonly Dictionary<string, HttpStatusCode> _replies = [];

        public List<string> Requests { get; } = [];
        public bool IsReachable { get; set; } = true;

        /// <summary>What the last item was sent with: its title, the names of its new pictures, and what else is about its pictures.</summary>
        public string? Title { get; private set; }
        public IReadOnlyList<string> Added { get; private set; } = [];
        public int? ThumbnailPictureIndex { get; private set; }
        public PictureChangesRequest? Changes { get; private set; }

        /// <summary>The key that new items get.</summary>
        public Guid NewKey { get; } = Guid.NewGuid();

        /// <summary>Sets the reply for a URL, by its last part.</summary>
        public void Refuse(string what, HttpStatusCode status) => _replies[what] = status;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add($"{request.Method} {request.RequestUri!.AbsolutePath}");
            if (!IsReachable)
                throw new HttpRequestException("Failed to fetch");

            if (request.Content is MultipartFormDataContent form)
            {
                var item = await form.Single(part => NameOf(part) == ItemUpload.ItemPart).ReadFromJsonAsync<JsonElement>(cancellationToken);
                Title = item.TryGetProperty("title", out var title) ? title.GetString() : null;
                ThumbnailPictureIndex = item.TryGetProperty("thumbnailPictureIndex", out var index) ? index.Deserialize<int?>() : null;
                Changes = item.TryGetProperty("pictures", out var changes) ? changes.Deserialize<PictureChangesRequest>(JsonSerializerOptions.Web) : null;
                Added = form.Where(part => NameOf(part) == ItemUpload.PicturesPart)
                    .Select(part => part.Headers.ContentDisposition!.FileName!.Trim('"')).ToList();
            }

            if (_replies.TryGetValue(request.RequestUri.Segments[^1], out var refused))
                return new HttpResponseMessage(refused);

            return request.Method == HttpMethod.Post
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new AddItemResponse { Key = NewKey }) }
                : new HttpResponseMessage(HttpStatusCode.NoContent);
        }

        private static string NameOf(HttpContent part) => part.Headers.ContentDisposition!.Name!.Trim('"');
    }

    private sealed class FakeNavigationManager : NavigationManager
    {
        public FakeNavigationManager() => Initialize("http://localhost/", "http://localhost/");
    }
}
