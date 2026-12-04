namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the RetrieveAGroup operation.
/// </summary>
public sealed record RetrieveAGroupRequest
{
    /// <summary>
    /// ID of the group to retrieve
    /// </summary>
    public required string Id { get; init; }
}
