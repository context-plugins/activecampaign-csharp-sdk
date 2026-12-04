using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateAPipeline operation.
/// </summary>
public sealed record CreateAPipelineRequest
{
    public DealGroupsRequest? Body { get; init; }
}
