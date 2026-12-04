using Activecampaign.Models;

namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the AddCustomFieldToFieldGroup operation.
/// </summary>
public sealed record AddCustomFieldToFieldGroupRequest
{
    public GroupMembersRequest? Body { get; init; }
}
