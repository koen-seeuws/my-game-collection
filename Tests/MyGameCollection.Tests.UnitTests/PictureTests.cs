using System.Text;
using FluentValidation.Results;
using MyGameCollection.Application.Abstractions.Commands;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Validation.Validators.AddAccessory;
using MyGameCollection.Application.Validation.Validators.AddConsole;
using MyGameCollection.Application.Validation.Validators.AddGame;
using MyGameCollection.Application.Validation.Validators.UpdateConsole;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Presentation.BlazorWasm.Models;
using MyGameCollection.Presentation.Contracts.Games;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>The owner's own pictures of an item: the rules, where they are stored and which one is shown.</summary>
public class PictureTests
{
    private const string IgdbCover = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1234.jpg";

    [Fact]
    public void Pictures_are_kept_in_the_order_they_were_added()
    {
        var console = SomeConsole().AddPicture("image/jpeg").AddPicture("image/png");

        console.Pictures.All.Select(p => p.ContentType).Should().Equal("image/jpeg", "image/png");
        console.Pictures.All.Select(p => p.Key).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Choosing_an_own_picture_keeps_the_IGDB_thumbnail_to_go_back_to()
    {
        var game = (SomeGame() with { ThumbnailUrl = IgdbCover }).AddPicture("image/jpeg");
        var picture = game.Pictures.All[0].Key;
        game.Pictures.ThumbnailKey.Should().BeNull("adding a picture doesn't choose it");

        game = game.SelectThumbnail(picture);

        game.Pictures.ThumbnailKey.Should().Be(picture);
        game.ThumbnailUrl.Should().Be(IgdbCover);

        game = game.SelectThumbnail(null);

        game.Pictures.ThumbnailKey.Should().BeNull();
        game.Pictures.All.Should().ContainSingle();
        game.ThumbnailUrl.Should().Be(IgdbCover);
    }

    [Fact]
    public void Deleting_the_thumbnail_goes_back_to_the_IGDB_one()
    {
        var game = (SomeGame() with { ThumbnailUrl = IgdbCover }).AddPicture("image/jpeg").AddPicture("image/jpeg");
        var (kept, deleted) = (game.Pictures.All[0].Key, game.Pictures.All[1].Key);

        game = game.SelectThumbnail(deleted).DeletePictures([deleted]);

        game.Pictures.All.Should().ContainSingle().Which.Key.Should().Be(kept);
        game.Pictures.ThumbnailKey.Should().BeNull();
        game.ThumbnailUrl.Should().Be(IgdbCover);
    }

    [Fact]
    public void Deleting_another_picture_keeps_the_thumbnail()
    {
        var accessory = SomeAccessory().AddPicture("image/jpeg").AddPicture("image/jpeg");
        var (thumbnail, other) = (accessory.Pictures.All[0].Key, accessory.Pictures.All[1].Key);

        accessory = accessory.SelectThumbnail(thumbnail).DeletePictures([other]);

        accessory.Pictures.ThumbnailKey.Should().Be(thumbnail);
    }

    [Fact]
    public void A_picture_of_another_item_cannot_be_chosen_or_deleted()
    {
        var other = SomeGame("F-Zero").AddPicture("image/jpeg").Pictures.All[0].Key;
        var mine = SomeGame().AddPicture("image/jpeg");

        mine.Invoking(g => g.SelectThumbnail(other)).Should().Throw<InvalidOperationException>();
        mine.DeletePictures([other]).Pictures.All.Should().Equal(mine.Pictures.All);
        mine.Pictures.Contains(other).Should().BeFalse();
    }

    [Fact]
    public void An_item_has_a_limited_number_of_pictures()
    {
        var game = Enumerable.Range(0, CollectionItemLimits.MaxPictures).Aggregate(SomeGame(), (g, _) => g.AddPicture("image/jpeg"));

        game.Invoking(g => g.AddPicture("image/jpeg")).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Editing_an_item_keeps_its_pictures()
    {
        var game = SomeGame().AddPicture("image/jpeg");
        var picture = game.Pictures.All[0].Key;

        game = game.SelectThumbnail(picture).Update("Super Mario World 2", game.Platform);

        game.Title.Should().Be("Super Mario World 2");
        game.Pictures.ThumbnailKey.Should().Be(picture);
    }

    [Theory]
    [InlineData(CollectionItemType.Game, "games")]
    [InlineData(CollectionItemType.Console, "consoles")]
    [InlineData(CollectionItemType.Accessory, "accessories")]
    public void Pictures_are_stored_per_collection_kind_and_item(CollectionItemType itemType, string folder)
    {
        var item = Guid.Parse("11111111-aaaa-4111-8111-111111111111");
        var picture = Guid.Parse("22222222-bbbb-4222-8222-222222222222");

        new PictureLocation("3F2504E0-4F89-41D3-9A0C-0305E82C3301", itemType, item, picture).Path.Should().Be(
            $"3f2504e0-4f89-41d3-9a0c-0305e82c3301/{folder}/11111111-aaaa-4111-8111-111111111111/22222222-bbbb-4222-8222-222222222222");
        new PictureFolder("3F2504E0-4F89-41D3-9A0C-0305E82C3301", itemType, item).Path.Should().Be(
            $"3f2504e0-4f89-41d3-9a0c-0305e82c3301/{folder}/11111111-aaaa-4111-8111-111111111111");
    }

    [Theory]
    [InlineData("..")]
    [InlineData("../someone-else")]
    [InlineData(@"..\someone-else")]
    [InlineData("/etc")]
    public void A_collection_id_cannot_point_outside_its_own_folder(string collectionId)
    {
        var folder = new PictureLocation(collectionId, CollectionItemType.Game, Guid.NewGuid(), Guid.NewGuid()).Path.Split('/');

        folder.Should().HaveCount(4);
        folder[0].Should().NotContainAny(".", @"\").And.NotBeEmpty();
    }

    [Fact]
    public void Pictures_are_recognised_by_their_content()
    {
        PictureFormat.ContentTypeOf(PictureSamples.Jpeg).Should().Be("image/jpeg");
        PictureFormat.ContentTypeOf(PictureSamples.Png).Should().Be("image/png");
        PictureFormat.ContentTypeOf("RIFF\u0001\u0002\u0003\u0004WEBPVP8 "u8).Should().Be("image/webp");

        PictureFormat.ContentTypeOf([]).Should().BeNull();
        PictureFormat.ContentTypeOf("RIFF\u0001\u0002\u0003\u0004WAVE"u8).Should().BeNull();
        PictureFormat.ContentTypeOf("GIF89a"u8).Should().BeNull();
        PictureFormat.ContentTypeOf("<svg xmlns=\"http://www.w3.org/2000/svg\"/>"u8).Should().BeNull();
        PictureFormat.ContentTypeOf("<!DOCTYPE html>"u8).Should().BeNull();
    }

    [Fact]
    public void Only_a_picture_of_a_reasonable_size_can_be_added()
    {
        ErrorsOf(PictureSamples.Jpeg).Should().BeEmpty();
        ErrorsOf([]).Should().Equal("Choose a picture.");
        ErrorsOf(Encoding.UTF8.GetBytes("<html>")).Should().ContainSingle().Which.Should().Contain("JPEG, PNG or WebP");

        var tooLarge = new byte[CollectionItemLimits.MaxPictureBytes + 1];
        PictureSamples.Jpeg.CopyTo(tooLarge, 0);
        ErrorsOf(tooLarge).Should().Equal("A picture cannot be larger than 10 MB.");

        static IEnumerable<string> ErrorsOf(byte[] content) =>
            Validate(new PictureChanges { Added = [PictureSamples.Jpeg, content] }).Select(e => e.ErrorMessage);
    }

    [Fact]
    public void A_new_picture_chosen_as_thumbnail_has_to_be_there()
    {
        ErrorsWith(new ThumbnailChoice { AddedIndex = 0 }).Should().BeEmpty();
        ErrorsWith(new ThumbnailChoice { PictureKey = Guid.NewGuid() }).Should().BeEmpty();
        ErrorsWith(new ThumbnailChoice()).Should().BeEmpty();

        ErrorsWith(new ThumbnailChoice { AddedIndex = 1 }).Should().ContainSingle();
        ErrorsWith(new ThumbnailChoice { AddedIndex = -1 }).Should().ContainSingle();
        ErrorsWith(new ThumbnailChoice { AddedIndex = 0, PictureKey = Guid.NewGuid() }).Should().ContainSingle();

        static IEnumerable<ValidationFailure> ErrorsWith(ThumbnailChoice thumbnail) =>
            Validate(new PictureChanges { Added = [PictureSamples.Jpeg], Thumbnail = thumbnail });
    }

    [Fact]
    public void A_new_item_follows_the_same_rules_for_its_pictures()
    {
        ErrorsOf([PictureSamples.Jpeg, PictureSamples.Png], thumbnail: 1).Should().BeEmpty();
        ErrorsOf([], thumbnail: null).Should().BeEmpty();

        ErrorsOf([PictureSamples.Jpeg, "<html>"u8.ToArray()], thumbnail: null).Should().Equal("Pictures[1]", "Pictures[1]", "Pictures[1]");
        ErrorsOf([PictureSamples.Jpeg], thumbnail: 1).Should().Equal(Enumerable.Repeat("ThumbnailPictureIndex", 3));
        ErrorsOf([.. Enumerable.Repeat(PictureSamples.Jpeg, CollectionItemLimits.MaxPictures + 1)], thumbnail: null)
            .Should().Equal("Pictures", "Pictures", "Pictures");

        // The properties with an error, of a new game, console and accessory.
        static IEnumerable<string> ErrorsOf(byte[][] pictures, int? thumbnail) => new[]
        {
            new AddGameCommandInputValidator().Validate(new AddGameCommand
            {
                Title = "Tetris", Platform = "Game Boy", Pictures = pictures, ThumbnailPictureIndex = thumbnail
            }),
            new AddConsoleCommandInputValidator().Validate(new AddConsoleCommand
            {
                Name = "Game Boy", Manufacturer = "Nintendo", Pictures = pictures, ThumbnailPictureIndex = thumbnail
            }),
            new AddAccessoryCommandInputValidator().Validate(new AddAccessoryCommand
            {
                Name = "Link cable", Pictures = pictures, ThumbnailPictureIndex = thumbnail
            })
        }.SelectMany(result => result.Errors.Select(e => e.PropertyName));
    }

    private static List<ValidationFailure> Validate(PictureChanges pictures) => new UpdateConsoleCommandInputValidator()
        .Validate(new UpdateConsoleCommand { Key = Guid.NewGuid(), Version = 0, Name = "Game Boy", Manufacturer = "Nintendo", Pictures = pictures })
        .Errors;

    [Fact]
    public void The_chosen_picture_is_shown_and_otherwise_the_IGDB_one()
    {
        var picture = Guid.NewGuid();

        var igdb = Pictures(IgdbCover, [picture], chosen: null);
        igdb.ThumbnailUrl.Should().Be(IgdbCover);
        igdb.ShownKey.Should().BeNull();
        igdb.WebSource.Should().Be("IGDB");

        var own = Pictures(IgdbCover, [Guid.NewGuid(), picture], chosen: picture);
        own.ThumbnailUrl.Should().Be($"api/pictures/Game/{Item}/{picture}");
        own.ShownKey.Should().Be(picture);
    }

    [Fact]
    public void Without_a_thumbnail_url_the_first_own_picture_is_shown()
    {
        var first = Guid.NewGuid();

        Pictures(null, [first, Guid.NewGuid()], chosen: null).ShownKey.Should().Be(first);
        Pictures(null, [], chosen: null).ThumbnailUrl.Should().BeNull();
        Pictures("https://example.com/notigdb.com.png", [], chosen: null).WebSource.Should().Be("Web");
    }

    [Fact]
    public void The_web_picture_comes_before_the_own_ones()
    {
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();

        var pictures = Pictures("https://images.igdb.com/cover.png", [first, second], chosen: second);

        pictures.All.Select(p => (p.Key, p.Url, p.Source, p.Name)).Should().Equal(
            (null, "https://images.igdb.com/cover.png", "IGDB", "the IGDB picture"),
            (first, pictures.UrlOf(first), "Own", "own picture 1"),
            (second, pictures.UrlOf(second), "Own", "own picture 2"));
    }

    [Fact]
    public void Without_a_thumbnail_url_there_are_only_own_pictures()
    {
        var key = Guid.NewGuid();

        Pictures(null, [key], chosen: null).All.Select(p => p.Key).Should().Equal(key);
        Pictures(" ", [], chosen: null).All.Should().BeEmpty();
    }

    private static readonly Guid Item = Guid.NewGuid();

    private static ItemPicturesModel Pictures(string? url, IReadOnlyList<Guid> keys, Guid? chosen) =>
        ItemPicturesModel.From(new GetMyGamesResponse
        {
            Key = Item,
            Title = "Super Mario World",
            Platform = "Super Nintendo",
            ThumbnailUrl = url,
            PictureKeys = keys,
            ThumbnailPictureKey = chosen
        });
}

/// <summary>The smallest content that is recognised as a picture.</summary>
internal static class PictureSamples
{
    public static byte[] Jpeg => [0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4];
    public static byte[] Png => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 5, 6, 7, 8];
}
