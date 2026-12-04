using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateADealTaskType operation.
/// </summary>
public sealed record UpdateADealTaskTypeRequest
{
    /// <summary>
    /// Deal task type's id
    /// </summary>
    public required int Id { get; init; }

    public DealTasktypesRequestUpdateADealTaskType? Body { get; init; }
}
