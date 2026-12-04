using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the MoveDealsToAnotherDealStage operation.
/// </summary>
public sealed record MoveDealsToAnotherDealStageRequest
{
    /// <summary>
    /// Deal stage's id whose deals are to be moved to another deal stage
    /// </summary>
    public required int Id { get; init; }

    public DealStagesDealsRequest? Body { get; init; }
}
