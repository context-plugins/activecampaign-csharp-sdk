namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the GetCustomFieldToFieldGroup operation.
/// </summary>
public sealed record GetCustomFieldToFieldGroupRequest
{
    /// <summary>
    /// Group ID
    /// </summary>
    public required string GroupId { get; init; }
}
