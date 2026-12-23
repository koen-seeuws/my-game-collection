using Microsoft.EntityFrameworkCore;
using MyGameCollection.Infrastructure.EFC.DataModel;
using static MyGameCollection.Infrastructure.EFC.Repositories.ItemRowMapping;
using Domain = MyGameCollection.Core.Domain;

namespace MyGameCollection.Infrastructure.EFC.Repositories;

public class GameConsoleRepository : CollectionItemRepository<Domain.GameConsole, GameConsole>
{
    public GameConsoleRepository(GameCollectionDbContext dbContext) : base(dbContext)
    {
    }

    protected override IQueryable<GameConsole> Query() => base.Query().Include(row => row.Pictures);

    protected override GameConsole CreateRow(Domain.GameConsole console) => new()
    {
        Key = console.Key, Name = console.Name, Manufacturer = console.Manufacturer
    };

    protected override Domain.GameConsole ToAggregate(GameConsole row) => new()
    {
        Key = row.Key,
        CollectionKey = row.GameCollection.Owner,
        Version = row.Version,
        Name = row.Name,
        Manufacturer = row.Manufacturer,
        Model = row.Model,
        Colour = row.Colour,
        Region = row.Region,
        Condition = row.Condition,
        Completeness = row.Completeness,
        Status = row.Status,
        ReleaseDate = ToReleaseDate(row),
        PurchaseDate = row.PurchaseDate,
        PurchasePrice = row.PurchasePrice,
        PurchaseOrigin = row.PurchaseOrigin,
        Notes = row.Notes,
        ThumbnailUrl = row.ThumbnailUrl,
        CatalogId = row.CatalogId,
        Pictures = ToItemPictures(row.Pictures)
    };

    protected override void ApplyToEntity(Domain.GameConsole console, GameConsole row)
    {
        row.Name = console.Name;
        row.Manufacturer = console.Manufacturer;
        row.Model = console.Model;
        row.Colour = console.Colour;
        row.CatalogId = console.CatalogId;
        row.Region = console.Region;
        ApplyCommon(row, console.Condition, console.Completeness, console.Status, console.ReleaseDate, console.PurchaseDate,
            console.PurchasePrice, console.PurchaseOrigin, console.Notes, console.ThumbnailUrl);
        SynchronisePictures(row.Pictures, console.Pictures,
            create: p => new ConsolePicture { Key = p.Key, ContentType = p.ContentType });
    }
}
