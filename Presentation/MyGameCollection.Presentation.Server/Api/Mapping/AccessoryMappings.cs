using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Commands.UpdateAccessory;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Accessories;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns accessory requests into commands, and accessory DTOs into responses.</summary>
internal static class AccessoryMappings
{
    public static AddAccessoryCommand ToCommand(this AddAccessoryRequest request, string? collectionKey, IReadOnlyList<byte[]> pictures) => new()
    {
        CollectionKey = collectionKey,
        Name = request.Name,
        Type = request.Type.Map<Domain.AccessoryType>(),
        Platform = request.Platform,
        Manufacturer = request.Manufacturer,
        Model = request.Model,
        Colour = request.Colour,
        Quantity = request.Quantity,
        Region = request.Region.Map<Domain.Region>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        Pictures = pictures,
        ThumbnailPictureIndex = request.ThumbnailPictureIndex
    };

    public static UpdateAccessoryCommand ToCommand(this UpdateAccessoryRequest request, Guid key, IReadOnlyList<byte[]> addedPictures) => new()
    {
        Key = key,
        Version = request.Version,
        Name = request.Name,
        Type = request.Type.Map<Domain.AccessoryType>(),
        Platform = request.Platform,
        Manufacturer = request.Manufacturer,
        Model = request.Model,
        Colour = request.Colour,
        Quantity = request.Quantity,
        Region = request.Region.Map<Domain.Region>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        Pictures = request.Pictures.ToPictureChanges(addedPictures)
    };

    public static AcquireAccessoryCommand ToAcquireAccessoryCommand(this AcquireItemRequest request, Guid key) => new()
    {
        Key = key,
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>()
    };

    public static GetMyAccessoriesResponse ToResponse(this GetMyAccessoriesQueryReply accessory) => new()
    {
        Key = accessory.Key,
        Version = accessory.Version,
        Name = accessory.Name,
        Type = accessory.Type.Map<AccessoryType>(),
        Platform = accessory.Platform,
        Manufacturer = accessory.Manufacturer,
        Model = accessory.Model,
        Colour = accessory.Colour,
        Quantity = accessory.Quantity,
        Region = accessory.Region.Map<Region>(),
        Condition = accessory.Condition.Map<ItemCondition>(),
        Completeness = accessory.Completeness.Map<Completeness>(),
        Status = accessory.Status.Map<CollectionStatus>(),
        PurchaseDate = accessory.PurchaseDate,
        PurchasePrice = accessory.PurchasePrice,
        PurchaseOrigin = accessory.PurchaseOrigin?.Map<PurchaseOrigin>(),
        Notes = accessory.Notes,
        ThumbnailUrl = accessory.ThumbnailUrl,
        PictureKeys = accessory.PictureKeys,
        ThumbnailPictureKey = accessory.ThumbnailPictureKey
    };
}
