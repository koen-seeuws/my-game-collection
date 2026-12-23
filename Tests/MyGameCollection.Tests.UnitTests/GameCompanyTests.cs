using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Validation.Validators.AddGame;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.IGDB;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class GameCompanyTests
{
    [Fact]
    public void AddGame_WithoutCompanies_HasNone()
    {
        var game = Game.Create(Owner, "Super Mario World", "Super Nintendo");

        game.Developers.Should().BeEmpty();
        game.Publishers.Should().BeEmpty();
    }

    [Fact]
    public void AddGame_KeepsCompaniesTrimmedInOrder_WithoutBlanksOrDuplicates()
    {
        var game = Game.Create(Owner, "Minecraft", "PC",
            developers: [" Mojang Studios ", "", "4J Studios", "mojang studios"],
            publishers: ["Microsoft", "  "]);

        game.Developers.Should().Equal("Mojang Studios", "4J Studios");
        game.Publishers.Should().Equal("Microsoft");
    }

    [Fact]
    public void UpdateGame_ReplacesAndClearsTheCompanies()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", developers: ["Coffee Stain North"]);

        game = game.Update("Goat Simulator 3", "PlayStation 5",
            developers: ["Coffee Stain North"], publishers: ["Coffee Stain Publishing"]);
        game.Publishers.Should().Equal("Coffee Stain Publishing");

        game = game.Update("Goat Simulator 3", "PlayStation 5");
        game.Developers.Should().BeEmpty();
        game.Publishers.Should().BeEmpty();
    }

    [Fact]
    public void AddGame_WithTooManyPublishers_Throws()
    {
        var publishers = Enumerable.Range(1, CollectionItemLimits.MaxCompanies + 1).Select(i => $"Publisher {i}");

        FluentActions.Invoking(() => Game.Create(Owner, "Everywhere", "PC", publishers: publishers)).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddGameCommand_WithTooManyOrTooLongCompanies_IsInvalid()
    {
        var validator = new AddGameCommandInputValidator();

        validator.Validate(new AddGameCommand { Title = "Zelda", Platform = "NES", Developers = ["Nintendo R&D4"], Publishers = ["Nintendo"] })
            .IsValid.Should().BeTrue();
        validator.Validate(new AddGameCommand
            {
                Title = "Zelda", Platform = "NES",
                Developers = Enumerable.Range(1, CollectionItemLimits.MaxCompanies + 1).Select(i => $"Studio {i}").ToList()
            })
            .Errors.Should().ContainSingle(e => e.PropertyName == "Developers");
        validator.Validate(new AddGameCommand
            {
                Title = "Zelda", Platform = "NES",
                Publishers = [new string('x', CollectionItemLimits.MaxShortTextLength + 1)]
            })
            .Errors.Should().ContainSingle(e => e.PropertyName == "Publishers");
    }

    [Fact]
    public void Igdb_SplitsInvolvedCompaniesIntoDevelopersAndPublishers()
    {
        var game = IgdbGame(
            new IgdbInvolvedCompany(new IgdbCompany("Nintendo EPD"), Developer: true),
            new IgdbInvolvedCompany(new IgdbCompany(" Nintendo "), Publisher: true),
            new IgdbInvolvedCompany(new IgdbCompany("Monolith Soft"), Developer: true),
            new IgdbInvolvedCompany(new IgdbCompany("Panic Button")), // only ported it
            new IgdbInvolvedCompany(new IgdbCompany("nintendo"), Publisher: true),
            new IgdbInvolvedCompany(null, Developer: true));

        IgdbCompanies.Developers(game).Should().Equal("Nintendo EPD", "Monolith Soft");
        IgdbCompanies.Publishers(game).Should().Equal("Nintendo");
    }

    [Fact]
    public void Igdb_KeepsNoMoreCompaniesThanAGameCanHold()
    {
        var game = IgdbGame(Enumerable.Range(1, CollectionItemLimits.MaxCompanies + 5)
            .Select(i => new IgdbInvolvedCompany(new IgdbCompany($"Regional publisher {i}"), Publisher: true))
            .ToArray());

        IgdbCompanies.Publishers(game).Should().HaveCount(CollectionItemLimits.MaxCompanies);
    }

    private static IgdbGame IgdbGame(params IgdbInvolvedCompany[] companies) =>
        new(Id: 1, Name: "Xenoblade Chronicles", VersionTitle: null, FirstReleaseDate: null, ReleaseDates: null, Cover: null,
            Platforms: null, Genres: null, InvolvedCompanies: companies);
}
