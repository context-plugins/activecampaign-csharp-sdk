using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateCustomDealFieldValue operation.
/// </summary>
public sealed record CreateCustomDealFieldValueRequest
{
    public DealCustomFieldDataRequest? Body { get; init; }
}
