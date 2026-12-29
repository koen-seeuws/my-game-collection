using MyGameCollection.Core.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Infrastructure.EFC.Access;

namespace MyGameCollection.Infrastructure.EFC.QueryHandlers.GetMyConsoles;

public record GetMyConsolesQueryHandler : IQueryHandler<GetMyConsolesQuery, IReadOnlyList<GetMyConsolesQueryReply>>
{
    private readonly GameCollectionDbContext _dbContext;
    private readonly ReadableCollections _readableCollections;

    public GetMyConsolesQueryHandler(GameCollectionDbContext dbContext, ReadableCollections readableCollections)
    {
        _dbContext = dbContext;
        _readableCollections = readableCollections;
    }

    public async Task<IReadOnlyList<GetMyConsolesQueryReply>> HandleAsync(GetMyConsolesQuery query, CancellationToken ct = default)
    {
        var (owner, role) = await _readableCollections.GetAsync(query.CollectionKey, ct);
        var seesPricesAndNotes = role.SeesPricesAndNotes();

        return await _dbContext.Consoles
            .Where(console => console.GameCollection.Owner.ToUpper() == owner.ToUpper())
            // In the order they were added.
            .OrderBy(console => console.Id)
            .Select(console => new GetMyConsolesQueryReply
            {
                Key = console.Key,
                Name = console.Name,
                Manufacturer = console.Manufacturer,
                Model = console.Model,
                Colour = console.Colour,
                Region = console.Region,
                Condition = console.Condition,
                Completeness = console.Completeness,
                Status = console.Status,
                ReleaseDate = console.ReleaseYear == null ? null : new ReleaseDate(console.ReleaseYear.Value, console.ReleaseMonth, console.ReleaseDay),
                PurchaseDate = console.PurchaseDate,
                PurchasePrice = seesPricesAndNotes ? console.PurchasePrice : null,
                PurchaseOrigin = console.PurchaseOrigin,
                AddedAt = console.AddedAt,
                Notes = seesPricesAndNotes ? console.Notes : null,
                ThumbnailUrl = console.ThumbnailUrl,
                PictureKeys = console.Pictures.OrderBy(picture => picture.Position).Select(picture => picture.Key).ToList(),
                ThumbnailPictureKey = console.Pictures
                    .Where(picture => picture.IsThumbnail)
                    .Select(picture => (Guid?)picture.Key)
                    .FirstOrDefault(),
                CatalogId = console.CatalogId
            })
            .ToListAsync(ct);
    }
}
