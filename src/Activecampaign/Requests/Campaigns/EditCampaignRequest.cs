using Activecampaign.Models;

namespace Activecampaign.Requests.Campaigns;

/// <summary>
/// The inputs of the EditCampaign operation.
/// </summary>
public sealed record EditCampaignRequest
{
    public required int Id { get; init; }

    public CampaignsEditRequest? Body { get; init; }
}
