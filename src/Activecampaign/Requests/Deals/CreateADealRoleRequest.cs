using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateADealRole operation.
/// </summary>
public sealed record CreateADealRoleRequest
{
    public DealRolesRequest? Body { get; init; }
}
