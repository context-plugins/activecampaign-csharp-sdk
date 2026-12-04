using Activecampaign.Models;

namespace Activecampaign.Requests.Campaigns;

/// <summary>
/// The inputs of the CreateCampaign operation.
/// </summary>
public sealed record CreateCampaignRequest
{
    public CampaignRequest? Body { get; init; }
}
