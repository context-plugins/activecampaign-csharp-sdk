using Activecampaign.Models;

namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the CreateAListGroupPermission operation.
/// </summary>
public sealed record CreateAListGroupPermissionRequest
{
    public ListGroupsRequest? Body { get; init; }
}
