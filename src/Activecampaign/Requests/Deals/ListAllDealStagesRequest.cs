namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllDealStages operation.
/// </summary>
public sealed record ListAllDealStagesRequest
{
    /// <summary>
    /// Filter by deal stages' titles. Any stages whose titles partial-match the filter value are returned
    /// </summary>
    public string? FiltersTitle { get; init; }

    /// <summary>
    /// Filter by pipeline's id
    /// </summary>
    public string? FiltersDGroupid { get; init; }

    /// <summary>
    /// Order by deal stage's title
    /// </summary>
    public string? OrdersTitle { get; init; }
}
