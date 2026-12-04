namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveADealStage operation.
/// </summary>
public sealed record RetrieveADealStageRequest
{
    /// <summary>
    /// Deal stage's id
    /// </summary>
    public required int Id { get; init; }
}
