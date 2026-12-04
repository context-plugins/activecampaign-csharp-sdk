namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteADealTaskType operation.
/// </summary>
public sealed record DeleteADealTaskTypeRequest
{
    /// <summary>
    /// Deal task type's id
    /// </summary>
    public required int Id { get; init; }
}
