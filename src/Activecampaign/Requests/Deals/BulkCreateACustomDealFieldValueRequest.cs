using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the BulkCreateACustomDealFieldValue operation.
/// </summary>
public sealed record BulkCreateACustomDealFieldValueRequest
{
    public DealCustomFieldDataBulkCreateRequest? Body { get; init; }
}
