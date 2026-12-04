using Activecampaign.Models;

namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the UpdateCustomFieldFieldGroup operation.
/// </summary>
public sealed record UpdateCustomFieldFieldGroupRequest
{
    /// <summary>
    /// Field group ID (see notes)
    /// </summary>
    public required string GroupId { get; init; }

    public GroupMembersRequestUpdateCustomFieldFieldGroup? Body { get; init; }
}
