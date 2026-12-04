using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateADealStage operation.
/// </summary>
public sealed record UpdateADealStageRequest
{
    /// <summary>
    /// Deal stage's id
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Whether to reorder stages within the pipeline after creating a new deal stage. Can be one of <c>0</c> and <c>1</c>. If set to <c>1</c>, new order values will be assigned to all stages within the same pipeline. If deal stages with the same order exists, the stage with the highest <c>id</c> will be assigned with the lowest <c>order</c>
    /// </summary>
    public int? Reorder { get; init; }

    public DealStagesRequestUpdateADealStage? Body { get; init; }
}
