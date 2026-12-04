using Activecampaign.Models;

namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the CreateNewList operation.
/// </summary>
public sealed record CreateNewListRequest
{
    public ListsRequest? Body { get; init; }
}
