using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.AddOns;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns add-on requests into commands.</summary>
internal static class AddOnMappings
{
    public static AddAddOnCommand ToCommand(this AddAddOnRequest request, Guid gameKey) => new()
    {
        GameKey = gameKey,
        Title = request.Title,
        Type = request.Type.Map<Domain.AddOnType>(),
        Format = request.Format.Map<Domain.GameFormat>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        ReleaseDate = request.ReleaseDate?.ToDomain(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        CatalogId = request.CatalogId
    };

    public static UpdateAddOnCommand ToCommand(this UpdateAddOnRequest request, Guid gameKey, Guid key) => new()
    {
        GameKey = gameKey,
        Key = key,
        Version = request.Version,
        Title = request.Title,
        Type = request.Type.Map<Domain.AddOnType>(),
        Format = request.Format.Map<Domain.GameFormat>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        ReleaseDate = request.ReleaseDate?.ToDomain(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        CatalogId = request.CatalogId
    };

    public static AcquireAddOnCommand ToAcquireAddOnCommand(this AcquireItemRequest request, Guid gameKey, Guid key) => new()
    {
        GameKey = gameKey,
        Key = key,
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>()
    };
}
