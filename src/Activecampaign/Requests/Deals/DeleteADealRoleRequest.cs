namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteADealRole operation.
/// </summary>
public sealed record DeleteADealRoleRequest
{
    /// <summary>
    /// Deal role's id
    /// </summary>
    public required string Id { get; init; }
}
