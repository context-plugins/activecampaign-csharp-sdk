using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the MoveDealTasksToAnotherDealTaskType operation.
/// </summary>
public sealed record MoveDealTasksToAnotherDealTaskTypeRequest
{
    /// <summary>
    /// Deal task type's id
    /// </summary>
    public required int Id { get; init; }

    public DealTasktypesDealTasksRequest? Body { get; init; }
}
