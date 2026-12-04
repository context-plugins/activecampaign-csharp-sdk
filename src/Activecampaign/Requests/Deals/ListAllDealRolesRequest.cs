namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllDealRoles operation.
/// </summary>
public sealed record ListAllDealRolesRequest
{
    /// <summary>
    /// (optional string used to search for matching titles)
    /// </summary>
    public string? Search { get; init; }
}
