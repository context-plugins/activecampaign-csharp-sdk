namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteADealStage operation.
/// </summary>
public sealed record DeleteADealStageRequest
{
    /// <summary>
    /// Deal stage's id
    /// </summary>
    public required int Id { get; init; }
}
