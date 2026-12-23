using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Services;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Games;
using MyGameCollection.Presentation.Contracts.Pictures;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Saving an item's form: its fields first, then what was changed about its pictures. What fails can be tried again, as
/// the form stays open.
/// </summary>
public sealed class FormSavingTests : IDisposable
{
    private static readonly Guid Item = Guid.NewGuid();

    private readonly FakeServer _server = new();
    private readonly ServiceProvider _services;

    public FormSavingTests()
    {
        _services = new ServiceCollection()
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
    public async Task A_new_items_pictures_are_added_in_order_and_the_chosen_one_is_its_thumbnail()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        pictures.ThumbnailKey = Choose(pictures, "back");
        Choose(pictures, "side");

        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal("POST /api/games", AddPicture, AddPicture, AddPicture, ChooseThumbnail);
        _server.Pictures.Select(p => p.Name).Should().Equal("front", "back", "side");
        _server.Thumbnail.Should().Be(_server.Pictures[1].Key);
        Messages.Should().Equal("'Tetris' added.");
    }

    [Fact]
    public async Task Without_a_choice_the_thumbnail_is_left_alone()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");

        await SaveAsync(pictures);

        _server.Requests.Should().Equal("POST /api/games", AddPicture);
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

        _server.Pictures.Select(p => p.Name).Should().Equal("front");
    }

    [Theory]
    [InlineData(CollectionItemType.Console, "consoles")]
    [InlineData(CollectionItemType.Accessory, "accessories")]
    public async Task Consoles_and_accessories_are_saved_the_same_way(CollectionItemType itemType, string path)
    {
        var pictures = ItemPicturesModel.ForNew(itemType);
        Choose(pictures, "front");
        _server.Refuse("front", HttpStatusCode.ServiceUnavailable);
        var forms = _services.GetRequiredService<FormSavingService>();
        Task<SaveResult> SaveAsync() => itemType == CollectionItemType.Console
            ? forms.SaveAsync(new ConsoleFormModel { Name = "Game Boy", Manufacturer = "Nintendo" }, pictures)
            : forms.SaveAsync(new AccessoryFormModel { Name = "Link cable" }, pictures);

        (await SaveAsync()).Should().Be(SaveResult.PicturesLeft);
        _server.Accept("front");
        (await SaveAsync()).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal($"POST /api/{path}", $"POST /api/pictures/{itemType}/{Item}",
            $"PUT /api/{path}/{Item}", $"POST /api/pictures/{itemType}/{Item}");
    }

    // ---- A saved item ----

    [Fact]
    public async Task Changing_nothing_about_a_saved_items_pictures_only_saves_the_item()
    {
        var key = Guid.NewGuid();

        (await SaveAsync(Saved([key], thumbnail: key))).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal(UpdateItem);
        Messages.Should().Equal("'Tetris' updated.");
    }

    [Fact]
    public async Task Changes_to_a_saved_items_pictures_are_shown_in_the_form_and_only_made_once_it_is_saved()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();
        var pictures = Saved([front, back], thumbnail: front);

        pictures.Delete(front);
        pictures.ThumbnailKey = Choose(pictures, "side");

        pictures.All.Select(p => p.Url).Should().Equal("https://images.igdb.com/cover.png", $"api/pictures/Game/{Item}/{back}", "blob:side");
        pictures.ThumbnailUrl.Should().Be("blob:side");
        _server.Requests.Should().BeEmpty();

        await SaveAsync(pictures);

        // Deleted first: that makes room when the item has the most pictures it can have.
        _server.Requests.Should().Equal(UpdateItem, DeletePicture(front), AddPicture, ChooseThumbnail);
        _server.Thumbnail.Should().Be(_server.Pictures.Single().Key);
    }

    [Fact]
    public async Task Another_saved_picture_or_the_igdb_one_can_be_chosen_as_thumbnail()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();

        var pictures = Saved([front, back], thumbnail: front);
        pictures.ThumbnailKey = back;
        await SaveAsync(pictures);
        _server.Thumbnail.Should().Be(back);

        pictures = Saved([front, back], thumbnail: back);
        pictures.ThumbnailKey = null;
        await SaveAsync(pictures);
        _server.Thumbnail.Should().BeNull();
        _server.Requests.Should().Equal(UpdateItem, ChooseThumbnail, UpdateItem, ChooseThumbnail);
    }

    [Fact]
    public async Task A_thumbnail_chosen_and_changed_back_is_no_change()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();
        var pictures = Saved([front, back], thumbnail: front);

        pictures.ThumbnailKey = back;
        pictures.ThumbnailKey = front;
        await SaveAsync(pictures);

        _server.Requests.Should().Equal(UpdateItem);
    }

    [Fact]
    public async Task Deleting_the_thumbnail_needs_no_other_choice()
    {
        var front = Guid.NewGuid();
        var pictures = Saved([front], thumbnail: front);

        pictures.Delete(front);
        await SaveAsync(pictures);

        pictures.ThumbnailUrl.Should().Be("https://images.igdb.com/cover.png");
        _server.Requests.Should().Equal(UpdateItem, DeletePicture(front));
    }

    [Fact]
    public async Task A_new_picture_that_was_deleted_again_is_not_added()
    {
        var pictures = Saved([]);

        pictures.ThumbnailKey = Choose(pictures, "front");
        pictures.Delete(pictures.ThumbnailKey.Value);
        await SaveAsync(pictures);

        _server.Requests.Should().Equal(UpdateItem);
    }

    [Fact]
    public async Task A_picture_that_was_already_deleted_elsewhere_is_no_problem()
    {
        var gone = Guid.NewGuid();
        _server.Refuse(gone.ToString(), HttpStatusCode.NotFound);
        var pictures = Saved([gone]);

        pictures.Delete(gone);
        Choose(pictures, "front");
        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        _server.Pictures.Select(p => p.Name).Should().Equal("front");
    }

    // ---- When it fails ----

    [Fact]
    public async Task Without_a_connection_nothing_is_saved_and_everything_can_be_tried_again()
    {
        _server.IsReachable = false;
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");

        (await SaveAsync(pictures)).Should().Be(SaveResult.Failed);

        Messages.Should().Equal("'Tetris' is not saved: The server can't be reached. Check your connection and try again.");
        pictures.IsNew.Should().BeTrue();
        pictures.All.Select(p => p.Url).Should().Equal("blob:front");

        _server.IsReachable = true;
        _server.Requests.Clear();
        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal("POST /api/games", AddPicture);
        // The message about the first try is gone.
        Messages.Should().Equal("'Tetris' added.");
    }

    [Fact]
    public async Task When_only_the_pictures_fail_trying_again_does_not_add_the_item_twice_and_only_does_what_is_left()
    {
        _server.Refuse("back", HttpStatusCode.ServiceUnavailable);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        pictures.ThumbnailKey = Choose(pictures, "back");
        Choose(pictures, "side");

        (await SaveAsync(pictures)).Should().Be(SaveResult.PicturesLeft);

        _server.Requests.Should().Equal("POST /api/games", AddPicture, AddPicture);
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is saved, but not everything about its pictures:");
        // Still shown from the form, also the one that is saved by now.
        pictures.All.Select(p => p.Url).Should().Equal("blob:front", "blob:back", "blob:side");
        pictures.ThumbnailUrl.Should().Be("blob:back");

        _server.Accept("back");
        _server.Requests.Clear();
        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        _server.Requests.Should().Equal(UpdateItem, AddPicture, AddPicture, ChooseThumbnail);
        _server.Pictures.Select(p => p.Name).Should().Equal("front", "back", "side");
        _server.Thumbnail.Should().Be(_server.Pictures[1].Key);
    }

    [Fact]
    public async Task A_picture_that_was_added_before_the_rest_failed_can_still_be_deleted()
    {
        _server.Refuse("back", HttpStatusCode.ServiceUnavailable);
        var front = Guid.NewGuid();
        var pictures = Saved([front], thumbnail: front);
        pictures.Delete(front);
        Choose(pictures, "side");
        var back = Choose(pictures, "back");
        await SaveAsync(pictures);

        var side = pictures.Keys[0];
        side.Should().Be(_server.Pictures.Single().Key);
        pictures.Delete(side);
        pictures.Delete(back);
        _server.Requests.Clear();
        (await SaveAsync(pictures)).Should().Be(SaveResult.Saved);

        // Not the first one again: that is gone already.
        _server.Requests.Should().Equal(UpdateItem, DeletePicture(side));
    }

    [Fact]
    public async Task A_picture_that_is_refused_does_not_keep_the_others_from_being_added()
    {
        _server.Refuse("front", HttpStatusCode.BadRequest);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        Choose(pictures, "back");

        (await SaveAsync(pictures)).Should().Be(SaveResult.PicturesLeft);

        _server.Pictures.Select(p => p.Name).Should().Equal("back");
        pictures.Added.Values.Select(p => p.Name).Should().Equal("front");
    }

    [Fact]
    public async Task When_the_new_thumbnail_is_refused_the_old_one_stays()
    {
        _server.Refuse("side", HttpStatusCode.BadRequest);
        var front = Guid.NewGuid();
        var pictures = Saved([front], thumbnail: front);

        pictures.ThumbnailKey = Choose(pictures, "side");
        (await SaveAsync(pictures)).Should().Be(SaveResult.PicturesLeft);

        _server.Requests.Should().Equal(UpdateItem, AddPicture);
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
        _server.Requests.Should().Equal(exists ? $"PUT /api/add-ons/{addOn}" : "POST /api/add-ons");
        Messages.Should().Equal(message);
    }

    // ---- Helpers ----

    private static readonly string UpdateItem = $"PUT /api/games/{Item}";
    private static readonly string AddPicture = $"POST /api/pictures/Game/{Item}";
    private static readonly string ChooseThumbnail = $"PUT /api/pictures/Game/{Item}/thumbnail";

    private static string DeletePicture(Guid key) => $"DELETE /api/pictures/Game/{Item}/{key}";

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

        public List<(string Name, Guid Key)> Pictures { get; } = [];
        public List<string> Requests { get; } = [];
        public Guid? Thumbnail { get; private set; }
        public bool IsReachable { get; set; } = true;

        /// <summary>Sets the reply for a new picture, by its name, or for a URL, by its last part.</summary>
        public void Refuse(string what, HttpStatusCode status) => _replies[what] = status;

        public void Accept(string what) => _replies.Remove(what);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add($"{request.Method} {request.RequestUri!.AbsolutePath}");
            if (!IsReachable)
                throw new HttpRequestException("Failed to fetch");

            if (request.Content is MultipartFormDataContent form)
            {
                var name = form.Single().Headers.ContentDisposition!.FileName!.Trim('"');
                if (_replies.TryGetValue(name, out var refused))
                    return new HttpResponseMessage(refused);

                Pictures.Add((name, Guid.NewGuid()));
                return Json(new AddPictureResponse { Key = Pictures[^1].Key });
            }

            if (_replies.TryGetValue(request.RequestUri.Segments[^1], out var status))
                return new HttpResponseMessage(status);
            if (request.Method == HttpMethod.Post)
                return Json(new AddItemResponse { Key = Item });
            if (request.RequestUri.Segments[^1] == "thumbnail")
                Thumbnail = (await request.Content!.ReadFromJsonAsync<SelectThumbnailRequest>(cancellationToken))!.PictureKey;
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }

        private static HttpResponseMessage Json<T>(T reply) => new(HttpStatusCode.OK) { Content = JsonContent.Create(reply) };
    }

    private sealed class FakeNavigationManager : NavigationManager
    {
        public FakeNavigationManager() => Initialize("http://localhost/", "http://localhost/");
    }
}
