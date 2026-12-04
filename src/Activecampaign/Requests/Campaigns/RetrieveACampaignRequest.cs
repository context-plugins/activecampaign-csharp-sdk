namespace Activecampaign.Requests.Campaigns;

/// <summary>
/// The inputs of the RetrieveACampaign operation.
/// </summary>
public sealed record RetrieveACampaignRequest
{
    /// <summary>
    /// ID of campaign to retrieve
    /// </summary>
    public required int Id { get; init; }
}
