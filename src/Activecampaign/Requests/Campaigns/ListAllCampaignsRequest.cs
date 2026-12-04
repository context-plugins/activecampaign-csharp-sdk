namespace Activecampaign.Requests.Campaigns;

/// <summary>
/// The inputs of the ListAllCampaigns operation.
/// </summary>
public sealed record ListAllCampaignsRequest
{
    /// <summary>
    /// Order campaigns by send date
    /// </summary>
    public string OrdersSdate { get; init; } = "ASC";

    /// <summary>
    /// Order campaigns by last send date
    /// </summary>
    public string? OrdersLdate { get; init; }

    /// <summary>
    /// Filter to return the campaigns from the targeted automationId/seriesIds
    /// </summary>
    public int? FiltersSeriesid { get; init; }
}
