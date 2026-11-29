namespace MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;

public record GetMyConsolesQuery : IQuery<IReadOnlyList<GetMyConsolesQueryReply>>
{
}
