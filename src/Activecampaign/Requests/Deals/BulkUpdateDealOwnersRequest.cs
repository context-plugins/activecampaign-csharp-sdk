using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the BulkUpdateDealOwners operation.
/// </summary>
public sealed record BulkUpdateDealOwnersRequest
{
    public DealsBulkUpdateRequest? Body { get; init; }
}
