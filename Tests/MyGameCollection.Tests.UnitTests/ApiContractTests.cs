using System.Reflection;
using Contracts = MyGameCollection.Presentation.Contracts;
using Domain = MyGameCollection.Core.Domain.Abstractions;
using Invites = MyGameCollection.Application.Abstractions.Queries.GetInvites;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// The API contracts copy the domain's enums and limits, so the browser app does not depend on the domain. The server
/// maps enums by name, so the copies must keep the same names.
/// </summary>
public class ApiContractTests
{
    public static TheoryData<Type, Type> EnumPairs => new()
    {
        { typeof(Domain.AccessoryType), typeof(Contracts.AccessoryType) },
        { typeof(Domain.AddOnType), typeof(Contracts.AddOnType) },
        { typeof(Domain.CollectionItemType), typeof(Contracts.CollectionItemType) },
        { typeof(Domain.CollectionRole), typeof(Contracts.CollectionRole) },
        { typeof(Domain.CollectionStatus), typeof(Contracts.CollectionStatus) },
        { typeof(Domain.Completeness), typeof(Contracts.Completeness) },
        { typeof(Domain.GameFormat), typeof(Contracts.GameFormat) },
        { typeof(Domain.GameType), typeof(Contracts.GameType) },
        { typeof(Domain.ItemCondition), typeof(Contracts.ItemCondition) },
        { typeof(Domain.PlayStatus), typeof(Contracts.PlayStatus) },
        { typeof(Domain.PurchaseOrigin), typeof(Contracts.PurchaseOrigin) },
        { typeof(Domain.Region), typeof(Contracts.Region) },
        { typeof(Invites.InviteStatus), typeof(Contracts.Invites.InviteStatus) }
    };

    [Theory]
    [MemberData(nameof(EnumPairs))]
    public void ContractEnum_HasTheSameValuesAsTheDomain(Type domain, Type contract)
    {
        Enum.GetNames(contract).Should().Equal(Enum.GetNames(domain));
    }

    [Fact]
    public void ContractLimits_AreTheSameAsTheDomain()
    {
        static Dictionary<string, object?> Constants(Type type) => type
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .ToDictionary(field => field.Name, field => field.GetRawConstantValue());

        Constants(typeof(Contracts.CollectionItemLimits)).Should().Equal(Constants(typeof(Domain.CollectionItemLimits)));
    }

    [Fact]
    public void ContractInviteLimits_AreTheSameAsTheCommand()
    {
        Contracts.Invites.CreateInviteRequest.MaxNoteLength.Should()
            .Be(Application.Abstractions.Commands.CreateInvite.CreateInviteCommand.MaxNoteLength);
        Contracts.Invites.CreateInviteRequest.MaxEmailLength.Should()
            .Be(Application.Abstractions.Commands.CreateInvite.CreateInviteCommand.MaxEmailLength);
        Contracts.Invites.CreateInviteRequest.MaxValidity.Should()
            .Be(Application.Abstractions.Commands.CreateInvite.CreateInviteCommand.MaxValidity);
    }

    [Fact]
    public void ContractAccountLimits_AreTheSameAsTheCommands()
    {
        Contracts.Account.ChangeNameRequest.MaxNameLength.Should()
            .Be(Application.Abstractions.Commands.ChangeName.ChangeNameCommand.MaxNameLength);
        Contracts.Account.ChangeEmailRequest.MaxEmailLength.Should()
            .Be(Application.Abstractions.Commands.ChangeEmail.ChangeEmailCommand.MaxEmailLength);
        Contracts.Account.ChangeEmailRequest.ConfirmWithin.Should()
            .Be(Application.Abstractions.Commands.ChangeEmail.ChangeEmailCommand.ConfirmWithin);
    }
}
