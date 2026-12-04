namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveADealTaskType operation.
/// </summary>
public sealed record RetrieveADealTaskTypeRequest
{
    /// <summary>
    /// Deal task type's id
    /// </summary>
    public required int Id { get; init; }
}
