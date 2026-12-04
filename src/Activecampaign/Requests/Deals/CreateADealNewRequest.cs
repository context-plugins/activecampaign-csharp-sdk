using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateADealNew operation.
/// </summary>
public sealed record CreateADealNewRequest
{
    public DealsRequest? Body { get; init; }
}
