using Microsoft.EntityFrameworkCore;
using MyGameCollection.Infrastructure.EFC.DataModel;
using static MyGameCollection.Infrastructure.EFC.Repositories.ItemRowMapping;
using Domain = MyGameCollection.Core.Domain;

namespace MyGameCollection.Infrastructure.EFC.Repositories;

public class AccessoryRepository : CollectionItemRepository<Domain.Accessory, Accessory>
{
    public AccessoryRepository(GameCollectionDbContext dbContext) : base(dbContext)
    {
    }

    protected override IQueryable<Accessory> Query() => base.Query().Include(row => row.Pictures);

    protected override Accessory CreateRow(Domain.Accessory accessory) => new() { Key = accessory.Key, Name = accessory.Name };

    protected override Domain.Accessory ToAggregate(Accessory row) => new()
    {
        Key = row.Key,
        CollectionKey = row.GameCollection.Owner,
        Version = row.Version,
        Name = row.Name,
        Type = row.Type,
        Platform = row.Platform,
        Manufacturer = row.Manufacturer,
        Model = row.Model,
        Colour = row.Colour,
        Quantity = row.Quantity,
        Region = row.Region,
        Condition = row.Condition,
        Completeness = row.Completeness,
        Status = row.Status,
        PurchaseDate = row.PurchaseDate,
        PurchasePrice = row.PurchasePrice,
        PurchaseOrigin = row.PurchaseOrigin,
        Notes = row.Notes,
        ThumbnailUrl = row.ThumbnailUrl,
        Pictures = ToItemPictures(row.Pictures)
    };

    protected override void ApplyToEntity(Domain.Accessory accessory, Accessory row)
    {
        row.Name = accessory.Name;
        row.Type = accessory.Type;
        row.Platform = accessory.Platform;
        row.Manufacturer = accessory.Manufacturer;
        row.Model = accessory.Model;
        row.Colour = accessory.Colour;
        row.Quantity = accessory.Quantity;
        row.Region = accessory.Region;
        // Accessories have no release date or catalog id: the catalog does not know them.
        ApplyCommon(row, accessory.Condition, accessory.Completeness, accessory.Status, releaseDate: null, accessory.PurchaseDate,
            accessory.PurchasePrice, accessory.PurchaseOrigin, accessory.Notes, accessory.ThumbnailUrl);
        SynchronisePictures(row.Pictures, accessory.Pictures,
            create: p => new AccessoryPicture { Key = p.Key, ContentType = p.ContentType });
    }
}
