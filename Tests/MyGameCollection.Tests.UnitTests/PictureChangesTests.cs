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

/// <summary>What is changed about an item's pictures in its form: kept there until the item is saved.</summary>
public sealed class PictureChangesTests : IDisposable
{
    private static readonly Guid Item = Guid.NewGuid();

    private readonly FakeServer _server = new();
    private readonly ServiceProvider _services;

    public PictureChangesTests()
    {
        _services = new ServiceCollection()
            .AddSingleton(new HttpClient(_server) { BaseAddress = new Uri("http://localhost/") })
            .AddSingleton<NavigationManager, FakeNavigationManager>()
            .AddMudBlazorSnackbar()
            .AddApiServices()
            .BuildServiceProvider();
    }

    private IEnumerable<string?> Messages => _services.GetRequiredService<ISnackbar>().ShownSnackbars.Select(s => s.Message);

    [Fact]
    public void Until_the_item_is_saved_its_pictures_are_shown_from_the_form()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);

        Choose(pictures, "front");
        var back = Choose(pictures, "back");
        pictures.ThumbnailKey = back;

        pictures.IsNew.Should().BeTrue();
        pictures.All.Select(p => p.Url).Should().Equal("blob:front", "blob:back");
        pictures.ThumbnailUrl.Should().Be("blob:back");
    }

    [Fact]
    public async Task Once_the_item_is_saved_its_pictures_are_added_in_order_and_the_chosen_one_is_its_thumbnail()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Console);
        Choose(pictures, "front");
        pictures.ThumbnailKey = Choose(pictures, "back");
        Choose(pictures, "side");

        await SaveAsync(pictures);

        _server.Pictures.Select(p => p.Name).Should().Equal("front", "back", "side");
        _server.Requests.Should().AllSatisfy(request => request.Should().Contain($" /api/pictures/Console/{Item}"));
        _server.Thumbnail.Should().Be(_server.Pictures[1].Key);
        Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task Without_a_choice_the_thumbnail_is_left_alone()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");

        await SaveAsync(pictures);

        _server.Requests.Should().Equal($"POST /api/pictures/Game/{Item}");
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

    [Fact]
    public async Task A_picture_that_is_refused_does_not_keep_the_others_from_being_added()
    {
        _server.Refuse("front", HttpStatusCode.BadRequest);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        Choose(pictures, "back");

        await SaveAsync(pictures);

        _server.Pictures.Select(p => p.Name).Should().Equal("back");
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is saved, but not everything about its pictures:");
    }

    [Fact]
    public async Task When_pictures_cannot_be_stored_right_now_the_others_are_not_tried()
    {
        _server.Refuse("front", HttpStatusCode.ServiceUnavailable);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        Choose(pictures, "back");

        await SaveAsync(pictures);

        _server.Requests.Should().HaveCount(1);
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is saved, but not everything about its pictures:");
    }

    [Fact]
    public async Task Changing_nothing_about_a_saved_items_pictures_calls_nothing()
    {
        var key = Guid.NewGuid();

        await SaveAsync(Saved([key], thumbnail: key));

        _server.Requests.Should().BeEmpty();
        Messages.Should().BeEmpty();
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
        _server.Requests.Should().Equal(
            $"DELETE /api/pictures/Game/{Item}/{front}", $"POST /api/pictures/Game/{Item}", $"PUT /api/pictures/Game/{Item}/thumbnail");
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

        pictures.ThumbnailKey = null;
        await SaveAsync(pictures);
        _server.Thumbnail.Should().BeNull();
        _server.Requests.Should().HaveCount(2).And.AllBe($"PUT /api/pictures/Game/{Item}/thumbnail");
    }

    [Fact]
    public async Task A_thumbnail_chosen_and_changed_back_is_no_change()
    {
        Guid front = Guid.NewGuid(), back = Guid.NewGuid();
        var pictures = Saved([front, back], thumbnail: front);

        pictures.ThumbnailKey = back;
        pictures.ThumbnailKey = front;
        await SaveAsync(pictures);

        _server.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_the_thumbnail_needs_no_other_choice()
    {
        var front = Guid.NewGuid();
        var pictures = Saved([front], thumbnail: front);

        pictures.Delete(front);
        await SaveAsync(pictures);

        pictures.ThumbnailUrl.Should().Be("https://images.igdb.com/cover.png");
        _server.Requests.Should().Equal($"DELETE /api/pictures/Game/{Item}/{front}");
    }

    [Fact]
    public async Task A_new_picture_that_was_deleted_again_is_not_added()
    {
        var pictures = Saved([]);

        pictures.ThumbnailKey = Choose(pictures, "front");
        pictures.Delete(pictures.ThumbnailKey.Value);
        await SaveAsync(pictures);

        _server.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task A_picture_that_was_already_deleted_elsewhere_is_no_problem()
    {
        var gone = Guid.NewGuid();
        _server.Refuse(gone.ToString(), HttpStatusCode.NotFound);
        var pictures = Saved([gone]);

        pictures.Delete(gone);
        Choose(pictures, "front");
        await SaveAsync(pictures);

        _server.Pictures.Select(p => p.Name).Should().Equal("front");
        Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task When_the_new_thumbnail_is_refused_the_old_one_stays()
    {
        _server.Refuse("side", HttpStatusCode.BadRequest);
        var front = Guid.NewGuid();
        var pictures = Saved([front], thumbnail: front);

        pictures.ThumbnailKey = Choose(pictures, "side");
        await SaveAsync(pictures);

        _server.Requests.Should().Equal($"POST /api/pictures/Game/{Item}");
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is saved, but not everything about its pictures:");
    }

    private static Guid Choose(ItemPicturesModel pictures, string name) =>
        pictures.Add(new NewPicture(name, PictureSamples.Jpeg, $"blob:{name}"));

    /// <summary>The pictures of a saved item with a thumbnail from IGDB.</summary>
    private static ItemPicturesModel Saved(IReadOnlyList<Guid> keys, Guid? thumbnail = null) => ItemPicturesModel.From(new GetMyGamesResponse
    {
        Key = Item,
        Title = "Tetris",
        Platform = "Game Boy",
        ThumbnailUrl = "https://images.igdb.com/cover.png",
        PictureKeys = keys,
        ThumbnailPictureKey = thumbnail
    });

    private Task SaveAsync(ItemPicturesModel pictures) =>
        _services.GetRequiredService<PictureChangesService>().SaveAsync(pictures, Item, "Tetris");

    public void Dispose() => _services.Dispose();

    private sealed class FakeServer : HttpMessageHandler
    {
        private readonly Dictionary<string, HttpStatusCode> _refused = [];

        public List<(string Name, Guid Key)> Pictures { get; } = [];
        public List<string> Requests { get; } = [];
        public Guid? Thumbnail { get; private set; }

        public void Refuse(string picture, HttpStatusCode status) => _refused[picture] = status;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add($"{request.Method} {request.RequestUri!.AbsolutePath}");
            if (request.Method == HttpMethod.Delete)
                return new HttpResponseMessage(_refused.GetValueOrDefault(request.RequestUri.Segments[^1], HttpStatusCode.NoContent));

            if (request.Method == HttpMethod.Put)
            {
                Thumbnail = (await request.Content!.ReadFromJsonAsync<SelectThumbnailRequest>(cancellationToken))!.PictureKey;
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }

            var name = ((MultipartFormDataContent)request.Content!).Single().Headers.ContentDisposition!.FileName!.Trim('"');
            if (_refused.TryGetValue(name, out var status))
                return new HttpResponseMessage(status);

            Pictures.Add((name, Guid.NewGuid()));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new AddPictureResponse { Key = Pictures[^1].Key }) };
        }
    }

    private sealed class FakeNavigationManager : NavigationManager
    {
        public FakeNavigationManager() => Initialize("http://localhost/", "http://localhost/");
    }
}
