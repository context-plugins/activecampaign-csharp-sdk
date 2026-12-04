using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateADealTaskType operation.
/// </summary>
public sealed record CreateADealTaskTypeRequest
{
    public DealTasktypesRequest? Body { get; init; }
}
