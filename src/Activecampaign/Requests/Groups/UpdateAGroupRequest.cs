using Activecampaign.Models;

namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the UpdateAGroup operation.
/// </summary>
public sealed record UpdateAGroupRequest
{
    /// <summary>
    /// ID of the group to update
    /// </summary>
    public required int Id { get; init; }

    public GroupsRequestUpdateAGroup? Body { get; init; }
}
