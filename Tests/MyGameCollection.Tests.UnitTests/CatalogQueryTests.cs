using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGame;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;
using MyGameCollection.Application.Abstractions.Queries.GetGameCatalogDetails;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogAddOns;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogGames;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.IGDB;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>The catalog queries, answered from what IGDB replies.</summary>
public class CatalogQueryTests
{
    [Theory]
    [InlineData(typeof(SearchCatalogGamesQuery))]
    [InlineData(typeof(SearchCatalogConsolesQuery))]
    [InlineData(typeof(SearchCatalogAddOnsQuery))]
    [InlineData(typeof(GetCatalogGameQuery))]
    [InlineData(typeof(GetCatalogConsoleQuery))]
    [InlineData(typeof(GetCatalogGameEditionsQuery))]
    [InlineData(typeof(GetCatalogGameAddOnsQuery))]
    [InlineData(typeof(GetGameCatalogDetailsQuery))]
    public void Every_catalog_query_has_one_handler(Type query)
    {
        var reply = query.GetInterfaces()
            .Single(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuery<>))
            .GetGenericArguments()[0];
        using var services = Services(new IgdbStub("[]"));

        services.GetServices(typeof(IQueryHandler<,>).MakeGenericType(query, reply)).Should().ContainSingle();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task A_blank_search_finds_nothing_without_asking_igdb(string search)
    {
        var igdb = new IgdbStub("""[{ "id": 1, "name": "Anything" }]""");

        (await QueryAsync<SearchCatalogGamesQuery, IReadOnlyList<SearchCatalogGamesQueryReply>>(igdb, new() { Search = search })).Should().BeEmpty();
        (await QueryAsync<SearchCatalogConsolesQuery, IReadOnlyList<SearchCatalogConsolesQueryReply>>(igdb, new() { Search = search })).Should().BeEmpty();
        (await QueryAsync<SearchCatalogAddOnsQuery, IReadOnlyList<SearchCatalogAddOnsQueryReply>>(igdb, new() { Search = search })).Should().BeEmpty();

        igdb.Queries.Should().BeEmpty();
    }

    [Fact]
    public async Task Searching_games_leaves_out_editions_and_add_ons()
    {
        var igdb = new IgdbStub("""[{ "id": 7346, "name": "Breath of the Wild" }, { "id": 2 }]""");

        var games = await QueryAsync<SearchCatalogGamesQuery, IReadOnlyList<SearchCatalogGamesQueryReply>>(igdb, new() { Search = " zelda " });

        games.Should().ContainSingle("a game without a name is of no use").Which.Id.Should().Be(7346);
        igdb.Queries.Should().ContainSingle().Which.Should()
            .StartWith("search \"zelda\";").And.Contain("where version_parent = null & game_type != (1,2,13);");
    }

    [Fact]
    public async Task Editions_go_by_their_own_name()
    {
        var igdb = new IgdbStub("""
            [
              { "id": 1, "name": "Goat Simulator 3: Goat In A Box Edition", "version_title": " Goat In A Box Edition ", "first_release_date": 1668643200, "cover": { "image_id": "co1" } },
              { "id": 2, "name": "Goat Simulator 3: Pre-Udder Edition" },
              { "id": 3 }
            ]
            """);

        var editions = await QueryAsync<GetCatalogGameEditionsQuery, IReadOnlyList<GetCatalogGameEditionsQueryReply>>(igdb, new() { CatalogId = 42 });

        editions.Select(e => e.Edition).Should().Equal("Goat In A Box Edition", "Pre-Udder Edition");
        editions[0].ReleaseDate.Should().Be(new ReleaseDate(2022));
        editions[0].CoverUrl.Should().EndWith("/t_cover_small/co1.png");
        editions[0].ThumbnailUrl.Should().EndWith("/t_cover_big/co1.png");
        igdb.Queries.Should().ContainSingle().Which.Should().Contain("where version_parent = 42;");
    }

    [Fact]
    public async Task Add_ons_are_found_by_game_and_by_name()
    {
        var igdb = new IgdbStub("""
            [
              { "id": 1, "name": "Black Flag: Kraken Ship Pack", "game_type": 13, "parent_game": { "id": 9, "name": "Black Flag" }, "cover": { "image_id": "co1" } },
              { "id": 2, "game_type": 1 }
            ]
            """);

        var ofGame = await QueryAsync<GetCatalogGameAddOnsQuery, IReadOnlyList<GetCatalogGameAddOnsQueryReply>>(igdb, new() { CatalogId = 9 });
        var byName = await QueryAsync<SearchCatalogAddOnsQuery, IReadOnlyList<SearchCatalogAddOnsQueryReply>>(igdb, new() { Search = "kraken" });

        var addOn = ofGame.Should().ContainSingle().Subject;
        addOn.Name.Should().Be("Kraken Ship Pack");
        addOn.Type.Should().Be(AddOnType.Pack);
        addOn.GameName.Should().Be("Black Flag");
        addOn.ThumbnailUrl.Should().EndWith("/t_cover_big/co1.png");
        byName.Should().ContainSingle().Which.Should().BeEquivalentTo(addOn);

        igdb.Queries.Should().HaveCount(2);
        igdb.Queries[0].Should().Contain("where parent_game = 9 & game_type = (1,2,13);");
        igdb.Queries[1].Should().StartWith("search \"kraken\";").And.Contain("where game_type = (1,2,13);");
    }

    private static async Task<TReply> QueryAsync<TQuery, TReply>(IgdbStub igdb, TQuery query) where TQuery : IQuery<TReply>
    {
        await using var services = Services(igdb);
        await using var scope = services.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<IQueryHandler<TQuery, TReply>>().HandleAsync(query, CancellationToken.None);
    }

    private static ServiceProvider Services(IgdbStub igdb)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Igdb:ClientId"] = "test", ["Igdb:ClientSecret"] = "test" })
            .Build();

        return new ServiceCollection()
            .AddIgdbServices(configuration)
            .ConfigureHttpClientDefaults(client => client.ConfigurePrimaryHttpMessageHandler(() => igdb))
            .BuildServiceProvider();
    }

    /// <summary>Hands out a token, and gives every query the same reply.</summary>
    private sealed class IgdbStub(string reply) : HttpMessageHandler
    {
        public List<string> Queries { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var isToken = request.RequestUri!.AbsolutePath.EndsWith("/token");
            if (!isToken)
                Queries.Add(await request.Content!.ReadAsStringAsync(cancellationToken));

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(isToken ? """{ "access_token": "test", "expires_in": 3600 }""" : reply, Encoding.UTF8, "application/json")
            };
        }
    }
}
