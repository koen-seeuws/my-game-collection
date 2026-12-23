using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Validation.Validators.AddGame;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class GameGenreTests
{
    [Fact]
    public void AddGame_WithoutGenres_HasNone()
    {
        var game = Game.Create(Owner, "Super Mario World", "Super Nintendo");

        game.Genres.Should().BeEmpty();
    }

    [Fact]
    public void AddGame_KeepsGenresTrimmedInOrder_WithoutBlanksOrDuplicates()
    {
        var game = Game.Create(Owner, "Chrono Trigger", "Super Nintendo",
            genres: [" Role-playing (RPG) ", "Adventure", "", "  ", "role-playing (rpg)"]);

        game.Genres.Should().Equal("Role-playing (RPG)", "Adventure");
    }

    [Fact]
    public void UpdateGame_ReplacesAndClearsTheGenres()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", genres: ["Simulator"]);

        game = game.Update("Goat Simulator 3", "PlayStation 5", genres: ["Simulator", "Adventure"]);
        game.Genres.Should().Equal("Simulator", "Adventure");

        game = game.Update("Goat Simulator 3", "PlayStation 5");
        game.Genres.Should().BeEmpty();
    }

    [Fact]
    public void AddGame_WithTooManyGenres_Throws()
    {
        var genres = Enumerable.Range(1, CollectionItemLimits.MaxGenres + 1).Select(i => $"Genre {i}");

        FluentActions.Invoking(() => Game.Create(Owner, "Everything", "PC", genres: genres)).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddGame_WithTooLongGenre_Throws()
    {
        FluentActions.Invoking(() => Game.Create(Owner, "Zelda", "NES", genres: [new string('x', CollectionItemLimits.MaxShortTextLength + 1)]))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddGameCommand_WithTooManyOrTooLongGenres_IsInvalid()
    {
        var validator = new AddGameCommandInputValidator();

        validator.Validate(new AddGameCommand { Title = "Zelda", Platform = "NES", Genres = ["Adventure", "Role-playing (RPG)"] })
            .IsValid.Should().BeTrue();
        validator.Validate(new AddGameCommand
            {
                Title = "Zelda", Platform = "NES",
                Genres = Enumerable.Range(1, CollectionItemLimits.MaxGenres + 1).Select(i => $"Genre {i}").ToList()
            })
            .Errors.Should().ContainSingle(e => e.PropertyName == "Genres");
        validator.Validate(new AddGameCommand
            {
                Title = "Zelda", Platform = "NES",
                Genres = [new string('x', CollectionItemLimits.MaxShortTextLength + 1)]
            })
            .Errors.Should().ContainSingle(e => e.PropertyName == "Genres");
    }
}
