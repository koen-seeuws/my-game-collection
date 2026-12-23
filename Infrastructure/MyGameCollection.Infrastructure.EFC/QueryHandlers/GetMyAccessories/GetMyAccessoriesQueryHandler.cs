using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC.Access;

namespace MyGameCollection.Infrastructure.EFC.QueryHandlers.GetMyAccessories;

public record GetMyAccessoriesQueryHandler : IQueryHandler<GetMyAccessoriesQuery, IReadOnlyList<GetMyAccessoriesQueryReply>>
{
    private readonly GameCollectionDbContext _dbContext;
    private readonly ReadableCollections _readableCollections;

    public GetMyAccessoriesQueryHandler(GameCollectionDbContext dbContext, ReadableCollections readableCollections)
    {
        _dbContext = dbContext;
        _readableCollections = readableCollections;
    }

    public async Task<IReadOnlyList<GetMyAccessoriesQueryReply>> HandleAsync(GetMyAccessoriesQuery query, CancellationToken ct = default)
    {
        var (owner, role) = await _readableCollections.GetAsync(query.CollectionKey, ct);
        var seesPricesAndNotes = role.SeesPricesAndNotes();

        return await _dbContext.Accessories
            .Where(accessory => accessory.GameCollection.Owner.ToUpper() == owner.ToUpper())
            // In the order they were added.
            .OrderBy(accessory => accessory.Id)
            .Select(accessory => new GetMyAccessoriesQueryReply
            {
                Key = accessory.Key,
                Version = accessory.Version,
                Name = accessory.Name,
                Type = accessory.Type,
                Platform = accessory.Platform,
                Manufacturer = accessory.Manufacturer,
                Model = accessory.Model,
                Colour = accessory.Colour,
                Quantity = accessory.Quantity,
                Region = accessory.Region,
                Condition = accessory.Condition,
                Completeness = accessory.Completeness,
                Status = accessory.Status,
                PurchaseDate = accessory.PurchaseDate,
                PurchasePrice = seesPricesAndNotes ? accessory.PurchasePrice : null,
                PurchaseOrigin = accessory.PurchaseOrigin,
                Notes = seesPricesAndNotes ? accessory.Notes : null,
                ThumbnailUrl = accessory.ThumbnailUrl,
                PictureKeys = accessory.Pictures.OrderBy(picture => picture.Position).Select(picture => picture.Key).ToList(),
                ThumbnailPictureKey = accessory.Pictures
                    .Where(picture => picture.IsThumbnail)
                    .Select(picture => (Guid?)picture.Key)
                    .FirstOrDefault()
            })
            .ToListAsync(ct);
    }
}
