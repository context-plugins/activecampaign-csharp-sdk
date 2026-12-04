using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateCustomDealFieldMeta operation.
/// </summary>
public sealed record CreateCustomDealFieldMetaRequest
{
    public DealCustomFieldMetaRequest? Body { get; init; }
}
