using MyGameCollection.Application.Abstractions.Commands.AcquireConsole;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Consoles;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns console requests into commands, and console DTOs into responses.</summary>
internal static class ConsoleMappings
{
    public static AddConsoleCommand ToCommand(this AddConsoleRequest request, string? collectionKey, IReadOnlyList<byte[]> pictures) => new()
    {
        CollectionKey = collectionKey,
        Name = request.Name,
        Manufacturer = request.Manufacturer,
        Model = request.Model,
        Colour = request.Colour,
        Region = request.Region.Map<Domain.Region>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        ReleaseDate = request.ReleaseDate?.ToDomain(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        CatalogId = request.CatalogId,
        Pictures = pictures,
        ThumbnailPictureIndex = request.ThumbnailPictureIndex
    };

    public static UpdateConsoleCommand ToCommand(this UpdateConsoleRequest request, Guid key, IReadOnlyList<byte[]> addedPictures) => new()
    {
        Key = key,
        Version = request.Version,
        Name = request.Name,
        Manufacturer = request.Manufacturer,
        Model = request.Model,
        Colour = request.Colour,
        Region = request.Region.Map<Domain.Region>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        ReleaseDate = request.ReleaseDate?.ToDomain(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        CatalogId = request.CatalogId,
        Pictures = request.Pictures.ToPictureChanges(addedPictures)
    };

    public static AcquireConsoleCommand ToAcquireConsoleCommand(this AcquireItemRequest request, Guid key) => new()
    {
        Key = key,
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>()
    };

    public static GetMyConsolesResponse ToResponse(this GetMyConsolesQueryReply console) => new()
    {
        Key = console.Key,
        Version = console.Version,
        Name = console.Name,
        Manufacturer = console.Manufacturer,
        Model = console.Model,
        Colour = console.Colour,
        Region = console.Region.Map<Region>(),
        Condition = console.Condition.Map<ItemCondition>(),
        Completeness = console.Completeness.Map<Completeness>(),
        Status = console.Status.Map<CollectionStatus>(),
        ReleaseDate = console.ReleaseDate?.ToDto(),
        PurchaseDate = console.PurchaseDate,
        PurchasePrice = console.PurchasePrice,
        PurchaseOrigin = console.PurchaseOrigin?.Map<PurchaseOrigin>(),
        Notes = console.Notes,
        ThumbnailUrl = console.ThumbnailUrl,
        PictureKeys = console.PictureKeys,
        ThumbnailPictureKey = console.ThumbnailPictureKey,
        CatalogId = console.CatalogId
    };
}
