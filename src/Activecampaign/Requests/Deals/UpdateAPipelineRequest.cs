using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateAPipeline operation.
/// </summary>
public sealed record UpdateAPipelineRequest
{
    /// <summary>
    /// Pipeline's id
    /// </summary>
    public required int Id { get; init; }

    public DealGroupsRequestUpdateAPipeline? Body { get; init; }
}
