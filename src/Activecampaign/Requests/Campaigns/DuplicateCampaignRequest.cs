namespace Activecampaign.Requests.Campaigns;

/// <summary>
/// The inputs of the DuplicateCampaign operation.
/// </summary>
public sealed record DuplicateCampaignRequest
{
    /// <summary>
    /// id of the source campaign
    /// </summary>
    public required int Id { get; init; }
}
