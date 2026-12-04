namespace Activecampaign.Requests.Campaigns;

/// <summary>
/// The inputs of the RetrieveLinksAssociatedCampaign operation.
/// </summary>
public sealed record RetrieveLinksAssociatedCampaignRequest
{
    /// <summary>
    /// ID of campaign to retrieve Links for
    /// </summary>
    public required int Id { get; init; }
}
