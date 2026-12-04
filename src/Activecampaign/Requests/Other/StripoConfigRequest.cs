namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the StripoConfig operation.
/// </summary>
public sealed record StripoConfigRequest
{
    public int? CampaignId { get; init; }
}
