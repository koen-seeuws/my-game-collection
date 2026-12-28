namespace MyGameCollection.Tests.Playwright.Fakes;

/// <summary>
/// The games and consoles <see cref="FakeCatalogServer"/> knows, as IGDB and ScanDex describe them. They look like the
/// real ones, but only have what the tests need.
/// </summary>
public static class FakeCatalog
{
    public const long SuperMarioOdyssey = 1;
    public const long GoatSimulator3 = 2;
    public const long Witcher3 = 3;
    public const long ResidentEvil4 = 4;
    public const long GhostOfTsushima = 5;

    /// <summary>No game or console has this id (any more).</summary>
    public const long UnknownId = 999;

    public const long NintendoSwitch = 130;
    public const long GameCube = 21;

    /// <summary>Super Mario Odyssey on the Nintendo Switch.</summary>
    public const string SuperMarioOdysseyBarcode = "0045496420871";

    /// <summary>Resident Evil 4 on the GameCube.</summary>
    public const string ResidentEvil4Barcode = "5055060922507";

    /// <summary>ScanDex doesn't know this one, and doesn't let it be added either.</summary>
    public const string RefusedBarcode = "4000000000006";

    // IGDB's ids of what a game or release is.
    private const int MainGame = 0, Dlc = 1, Expansion = 2;
    private const int SinglePlayer = 1, Multiplayer = 2, Cooperative = 3;
    private const int ExactDate = 0;

    private static readonly object Switch = new { id = NintendoSwitch, name = "Nintendo Switch", abbreviation = "Switch" };
    private static readonly object NintendoGameCube = new { id = GameCube, name = "Nintendo GameCube", abbreviation = "NGC" };
    private static readonly object PlayStation2 = new { id = 8, name = "PlayStation 2", abbreviation = "PS2" };
    private static readonly object PlayStation4 = new { id = 48, name = "PlayStation 4", abbreviation = "PS4" };
    private static readonly object PlayStation5 = new { id = 167, name = "PlayStation 5", abbreviation = "PS5" };
    private static readonly object XboxSeries = new { id = 169, name = "Xbox Series X|S", abbreviation = "Series X|S" };

    public static IReadOnlyList<FakeGame> Games { get; } =
    [
        // On a single platform, with everything IGDB can know about a game.
        new(SuperMarioOdyssey, "Super Mario Odyssey", new
        {
            id = SuperMarioOdyssey,
            name = "Super Mario Odyssey",
            game_type = MainGame,
            cover = Image("odyssey"),
            platforms = new[] { Switch },
            genres = Named("Platform", "Adventure"),
            collections = Named("Super Mario"),
            involved_companies = new[] { Company("Nintendo EPD", developer: true), Company("Nintendo", publisher: true) },
            age_ratings = new[] { AgeRating("PEGI", "7"), AgeRating("ESRB", "E10+") },
            release_dates = new[] { Release(new(2017, 10, 27), NintendoSwitch, "worldwide") },
            game_modes = new[] { SinglePlayer, Cooperative },
            multiplayer_modes = new[] { new { platform = NintendoSwitch, offlinemax = 2, offlinecoop = true } },
            summary = "Mario and Cappy travel the world to stop a royal wedding.",
            total_rating = 91.4,
            total_rating_count = 2102,
            screenshots = new[] { Image("odyssey-1"), Image("odyssey-2") },
            url = "https://www.igdb.com/games/super-mario-odyssey"
        }, TimeToBeat: new { hastily = 10 * 3600, normally = 13 * 3600, completely = 60 * 3600, count = 100 }),

        // With editions, on several platforms.
        new(GoatSimulator3, "Goat Simulator 3", new
        {
            id = GoatSimulator3,
            name = "Goat Simulator 3",
            game_type = MainGame,
            cover = Image("goat"),
            platforms = new[] { PlayStation5, XboxSeries },
            genres = Named("Simulator"),
            involved_companies = new[] { Company("Coffee Stain North", developer: true), Company("Coffee Stain Publishing", publisher: true) },
            age_ratings = new[] { AgeRating("PEGI", "12") },
            release_dates = new[] { Release(new(2022, 11, 17), 167, "worldwide"), Release(new(2022, 11, 17), 169, "worldwide") },
            game_modes = new[] { SinglePlayer, Multiplayer }
        }),

        // With add-ons.
        new(Witcher3, "The Witcher 3: Wild Hunt", new
        {
            id = Witcher3,
            name = "The Witcher 3: Wild Hunt",
            game_type = MainGame,
            cover = Image("witcher"),
            platforms = new[] { PlayStation4, Switch },
            genres = Named("Role-playing (RPG)"),
            collections = Named("The Witcher"),
            release_dates = new[] { Release(new(2015, 5, 19), 48, "worldwide"), Release(new(2019, 10, 15), NintendoSwitch, "worldwide") },
            game_modes = new[] { SinglePlayer }
        }),

        // Released at another time, and with another age rating, in every region.
        new(ResidentEvil4, "Resident Evil 4", new
        {
            id = ResidentEvil4,
            name = "Resident Evil 4",
            game_type = MainGame,
            cover = Image("resident-evil"),
            platforms = new[] { NintendoGameCube, PlayStation2 },
            genres = Named("Shooter"),
            collections = Named("Resident Evil"),
            age_ratings = new[] { AgeRating("PEGI", "18"), AgeRating("ESRB", "M"), AgeRating("CERO", "Z") },
            release_dates = new[]
            {
                Release(new(2005, 1, 11), GameCube, "north_america"),
                Release(new(2005, 1, 27), GameCube, "japan"),
                Release(new(2005, 3, 18), GameCube, "europe"),
                Release(new(2005, 11, 4), 8, "europe")
            },
            game_modes = new[] { SinglePlayer }
        }),

        // With a word without a capital letter in its name.
        new(GhostOfTsushima, "Ghost of Tsushima", new
        {
            id = GhostOfTsushima, name = "Ghost of Tsushima", game_type = MainGame, platforms = new[] { PlayStation4 }
        })
    ];

    public static IReadOnlyList<FakeGameExtra> Editions { get; } =
    [
        new(GoatSimulator3, "Pre-Udder Edition", new
        {
            id = 21, name = "Goat Simulator 3: Pre-Udder Edition", version_title = "Pre-Udder Edition", cover = Image("goat-udder"),
            release_dates = new[] { Release(new(2022, 11, 17), 167, "worldwide") }
        }),
        new(GoatSimulator3, "Goat in a Box Edition", new
        {
            id = 22, name = "Goat Simulator 3: Goat in a Box Edition", version_title = "Goat in a Box Edition"
        })
    ];

    public static IReadOnlyList<FakeGameExtra> AddOns { get; } =
    [
        new(Witcher3, "The Witcher 3: Wild Hunt - Hearts of Stone", new
        {
            id = 31, name = "The Witcher 3: Wild Hunt - Hearts of Stone", game_type = Expansion, cover = Image("hearts"),
            parent_game = new { name = "The Witcher 3: Wild Hunt" }, release_dates = new[] { Release(new(2015, 10, 13), 48, "worldwide") }
        }),
        new(Witcher3, "The Witcher 3: Wild Hunt - Blood and Wine", new
        {
            id = 32, name = "The Witcher 3: Wild Hunt - Blood and Wine", game_type = Expansion, cover = Image("blood"),
            parent_game = new { name = "The Witcher 3: Wild Hunt" }, release_dates = new[] { Release(new(2016, 5, 31), 48, "worldwide") }
        }),
        new(Witcher3, "The Witcher 3: Wild Hunt - New Finisher Animations", new
        {
            id = 33, name = "The Witcher 3: Wild Hunt - New Finisher Animations", game_type = Dlc,
            parent_game = new { name = "The Witcher 3: Wild Hunt" }
        })
    ];

    public static IReadOnlyList<FakeConsole> Consoles { get; } =
    [
        // Several models. Like on the real IGDB, one of them is made by a "company" that is only a number.
        new(NintendoSwitch, "Nintendo Switch", new
        {
            id = NintendoSwitch,
            name = "Nintendo Switch",
            abbreviation = "Switch",
            alternative_name = "NX",
            platform_logo = Image("switch"),
            versions = new object[]
            {
                new
                {
                    id = 1301, name = "Initial version", platform_logo = Image("switch-initial"),
                    companies = new[] { new { manufacturer = true, company = new { name = "70" } } },
                    platform_version_release_dates = new[] { Release(new(2017, 3, 3)) }
                },
                new
                {
                    id = 1302, name = "Nintendo Switch Lite", platform_logo = Image("switch-lite"),
                    platform_version_release_dates = new[] { Release(new(2019, 9, 20)) }
                },
                new
                {
                    id = 1303, name = "Nintendo Switch OLED Model",
                    platform_version_release_dates = new[] { Release(new(2021, 10, 8)) }
                }
            }
        }),
        new(GameCube, "Nintendo GameCube", new
        {
            id = GameCube,
            name = "Nintendo GameCube",
            abbreviation = "NGC",
            platform_logo = Image("gamecube"),
            versions = new[]
            {
                new
                {
                    id = 2101, name = "Initial version",
                    platform_version_release_dates = new[] { Release(new(2001, 9, 14)) }
                }
            }
        })
    ];

    public static IReadOnlyList<FakeCompany> Companies { get; } = [new(70, new { id = 70, name = "Nintendo" })];

    /// <summary>What ScanDex replies for each barcode it knows.</summary>
    public static IReadOnlyDictionary<string, object> Barcodes { get; } = new Dictionary<string, object>
    {
        [SuperMarioOdysseyBarcode] = Barcode(SuperMarioOdyssey, "Super Mario Odyssey", NintendoSwitch, "Nintendo Switch"),
        [ResidentEvil4Barcode] = Barcode(ResidentEvil4, "Resident Evil 4", GameCube, "Nintendo GameCube")
    };

    private static object Image(string id) => new { image_id = id };

    private static object[] Named(params string[] names) => names.Select(name => (object)new { name }).ToArray();

    private static object Company(string name, bool developer = false, bool publisher = false) =>
        new { company = new { name }, developer, publisher };

    private static object AgeRating(string organization, string rating) =>
        new { organization = new { name = organization }, rating_category = new { rating } };

    private static object Release(DateOnly date, long? platform = null, string? region = null) => new
    {
        date = new DateTimeOffset(date, TimeOnly.MinValue, TimeSpan.Zero).ToUnixTimeSeconds(),
        date_format = ExactDate,
        y = date.Year,
        m = date.Month,
        platform,
        release_region = region is null ? null : new { region }
    };

    private static object Barcode(long gameId, string gameName, long platformId, string platformName) =>
        new { id = gameId, status = "verified", igdb_metadata = new { id = gameId, name = gameName, platform = new { id = platformId, name = platformName } } };
}

/// <param name="Reply">The game as IGDB describes it, with its live details (rating, summary...).</param>
public sealed record FakeGame(long Id, string Name, object Reply, object? TimeToBeat = null);

/// <summary>An edition or add-on of a game.</summary>
public sealed record FakeGameExtra(long GameId, string Name, object Reply);

public sealed record FakeConsole(long Id, string Name, object Reply);

public sealed record FakeCompany(long Id, object Reply);
