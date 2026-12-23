using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.BlazorWasm.Services;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Pictures;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>The pictures chosen in the form of a new item: kept there until it is saved, and then added to it.</summary>
public sealed class NewPicturesTests : IDisposable
{
    private static readonly Guid Item = Guid.NewGuid();

    private readonly FakeServer _server = new();
    private readonly ServiceProvider _services;

    public NewPicturesTests()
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

        await AddAsync(pictures);

        _server.Pictures.Select(p => p.Name).Should().Equal("front", "back", "side");
        _server.Paths.Should().AllSatisfy(path => path.Should().StartWith($"/api/pictures/Console/{Item}"));
        _server.Thumbnail.Should().Be(_server.Pictures[1].Key);
        Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task Without_a_choice_the_thumbnail_is_left_alone()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");

        await AddAsync(pictures);

        _server.Paths.Should().ContainSingle().Which.Should().Be($"/api/pictures/Game/{Item}");
    }

    [Fact]
    public async Task Pictures_that_are_still_being_made_smaller_are_waited_for()
    {
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        var shrinking = new TaskCompletionSource();
        pictures.Adding = shrinking.Task;

        var adding = AddAsync(pictures);
        Choose(pictures, "front");
        shrinking.SetResult();
        await adding;

        _server.Pictures.Select(p => p.Name).Should().Equal("front");
    }

    [Fact]
    public async Task A_picture_that_is_refused_does_not_keep_the_others_from_being_added()
    {
        _server.Refuse("front", HttpStatusCode.BadRequest);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        Choose(pictures, "back");

        await AddAsync(pictures);

        _server.Pictures.Select(p => p.Name).Should().Equal("back");
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is saved, but not all of its pictures:");
    }

    [Fact]
    public async Task When_pictures_cannot_be_stored_right_now_the_others_are_not_tried()
    {
        _server.Refuse("front", HttpStatusCode.ServiceUnavailable);
        var pictures = ItemPicturesModel.ForNew(CollectionItemType.Game);
        Choose(pictures, "front");
        Choose(pictures, "back");

        await AddAsync(pictures);

        _server.Paths.Should().HaveCount(1);
        Messages.Should().ContainSingle().Which.Should().StartWith("'Tetris' is saved, but not all of its pictures:");
    }

    private static Guid Choose(ItemPicturesModel pictures, string name)
    {
        var key = pictures.Keep(new NewPicture(name, PictureSamples.Jpeg, $"blob:{name}"));
        pictures.Keys = [.. pictures.Keys, key];
        return key;
    }

    private Task AddAsync(ItemPicturesModel pictures) =>
        _services.GetRequiredService<NewPicturesService>().AddAsync(pictures, Item, "Tetris");

    public void Dispose() => _services.Dispose();

    private sealed class FakeServer : HttpMessageHandler
    {
        private readonly Dictionary<string, HttpStatusCode> _refused = [];

        public List<(string Name, Guid Key)> Pictures { get; } = [];
        public List<string> Paths { get; } = [];
        public Guid? Thumbnail { get; private set; }

        public void Refuse(string picture, HttpStatusCode status) => _refused[picture] = status;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Paths.Add(request.RequestUri!.AbsolutePath);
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
