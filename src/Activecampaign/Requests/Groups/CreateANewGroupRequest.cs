using Activecampaign.Models;

namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the CreateANewGroup operation.
/// </summary>
public sealed record CreateANewGroupRequest
{
    public GroupsRequest? Body { get; init; }
}
