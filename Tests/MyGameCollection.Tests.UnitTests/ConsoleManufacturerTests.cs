using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCatalogConsole;
using MyGameCollection.Application.Abstractions.Queries.SearchCatalogConsoles;
using MyGameCollection.Application.Business;
using MyGameCollection.Infrastructure.IGDB;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Who made a console, when IGDB links it to a junk company that is named after the id of the company that was meant.
/// </summary>
public class ConsoleManufacturerTests
{
    private const string Companies = """
        [
          { "id": 70, "name": "Nintendo" },
          { "id": 128, "name": "Microsoft" },
          { "id": 12385, "name": "128" },
          { "id": 801, "name": "802" },
          { "id": 802, "name": "801" }
        ]
        """;

    [Fact]
    public async Task A_name_is_used_as_it_is()
    {
        var igdb = new IgdbStub(Platforms(Platform(7, Made("Sony"))), Companies);

        (await ManufacturerAsync(igdb, 7)).Should().Be("Sony");
        igdb.CompanyQueries.Should().BeEmpty("there is nothing left to look up");
    }

    [Theory]
    [InlineData("70", "Nintendo")]
    [InlineData("12385", "Microsoft")] // By way of company 12385, which is called "128".
    public async Task A_number_becomes_the_name_of_the_company_with_that_id(string number, string expected)
    {
        var igdb = new IgdbStub(Platforms(Platform(130, Made(number))), Companies);

        (await ManufacturerAsync(igdb, 130)).Should().Be(expected);
    }

    [Theory]
    [InlineData("45")] // No longer on IGDB.
    [InlineData("801")] // Goes round in circles.
    public async Task A_number_that_leads_nowhere_is_left_out(string number)
    {
        var igdb = new IgdbStub(Platforms(Platform(8, Made(number))), Companies);

        (await ManufacturerAsync(igdb, 8)).Should().BeNull();
    }

    [Fact]
    public async Task The_maker_of_another_version_does_not_stand_in_for_an_unknown_one()
    {
        var igdb = new IgdbStub(Platforms(Platform(18, Made("12004"), Made("Sharp"))), Companies);

        (await ManufacturerAsync(igdb, 18)).Should().BeNull("Sharp only made a television with a NES in it");
    }

    [Fact]
    public async Task A_company_that_only_developed_the_console_is_not_its_manufacturer()
    {
        var igdb = new IgdbStub(Platforms(Platform(4, """{ "manufacturer": false, "company": { "id": 1, "name": "70" } }""")), Companies);

        (await ManufacturerAsync(igdb, 4)).Should().BeNull();
        igdb.CompanyQueries.Should().BeEmpty();
    }

    [Fact]
    public async Task A_console_is_still_found_when_its_manufacturer_cannot_be_looked_up()
    {
        var igdb = new IgdbStub(Platforms(Platform(130, Made("70"))), companies: null);

        var console = await GetAsync(igdb, 130);

        console!.Id.Should().Be(130);
        console.Manufacturer.Should().BeNull();
    }

    [Fact]
    public async Task A_search_looks_up_all_numbers_at_once()
    {
        var igdb = new IgdbStub(
            Platforms(Platform(130, Made("70")), Platform(33, Made("70")), Platform(7, Made("Sony")), Platform(8, Made("45")), Platform(6, Made("128"))),
            Companies);

        var consoles = await QueryAsync<SearchCatalogConsolesQuery, IReadOnlyList<SearchCatalogConsolesQueryReply>>(igdb, new() { Search = "console" });

        consoles.Select(c => c.Manufacturer).Should().Equal("Nintendo", "Nintendo", "Sony", null, "Microsoft");
        igdb.CompanyQueries.Should().Equal("fields name; where id = (70,45,128); limit 3;");
    }

    private static string Platforms(params string[] platforms) => $"[{string.Join(",", platforms)}]";

    /// <summary>A platform with a version for each of the companies.</summary>
    private static string Platform(long id, params string[] companies) =>
        $$"""{ "id": {{id}}, "name": "Console {{id}}", "versions": [{{string.Join(",", companies.Select((c, i) => $$"""{ "id": {{i}}, "companies": [{{c}}] }"""))}}] }""";

    private static string Made(string name) => $$"""{ "manufacturer": true, "company": { "id": 1, "name": "{{name}}" } }""";

    private static async Task<string?> ManufacturerAsync(IgdbStub igdb, long id) => (await GetAsync(igdb, id))!.Manufacturer;

    private static Task<GetCatalogConsoleQueryReply?> GetAsync(IgdbStub igdb, long id) =>
        QueryAsync<GetCatalogConsoleQuery, GetCatalogConsoleQueryReply?>(igdb, new() { CatalogId = id });

    private static async Task<TReply> QueryAsync<TQuery, TReply>(IgdbStub igdb, TQuery query) where TQuery : IQuery<TReply>
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Igdb:ClientId"] = "test", ["Igdb:ClientSecret"] = "test" })
            .Build();
        await using var services = new ServiceCollection()
            .AddGameCollectionApplicationServices()
            .AddIgdbServices(configuration)
            .ConfigureHttpClientDefaults(client => client.ConfigurePrimaryHttpMessageHandler(() => igdb))
            .BuildServiceProvider();
        await using var scope = services.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<IQueryHandler<TQuery, TReply>>().HandleAsync(query, CancellationToken.None);
    }

    /// <summary>
    /// Hands out a token, and answers with the platforms or, like IGDB, only the companies that are asked for.
    /// Without companies, asking for them gets "too many requests".
    /// </summary>
    private sealed class IgdbStub(string platforms, string? companies) : HttpMessageHandler
    {
        public List<string> CompanyQueries { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.EndsWith("/token"))
                return Reply("""{ "access_token": "test", "expires_in": 3600 }""");
            if (path.EndsWith("/platforms"))
                return Reply(platforms);

            path.Should().EndWith("/companies");
            var query = await request.Content!.ReadAsStringAsync(cancellationToken);
            CompanyQueries.Add(query);
            if (companies is null)
                return new HttpResponseMessage(HttpStatusCode.TooManyRequests);

            var ids = query.Split('(', ')')[1].Split(',').Select(long.Parse).ToList();
            return Reply(JsonSerializer.Serialize(
                JsonDocument.Parse(companies).RootElement.EnumerateArray().Where(c => ids.Contains(c.GetProperty("id").GetInt64()))));
        }

        private static HttpResponseMessage Reply(string json) =>
            new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }
}
