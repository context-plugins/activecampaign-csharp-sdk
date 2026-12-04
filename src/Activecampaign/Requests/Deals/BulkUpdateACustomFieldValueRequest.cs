using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the BulkUpdateACustomFieldValue operation.
/// </summary>
public sealed record BulkUpdateACustomFieldValueRequest
{
    public DealCustomFieldDataBulkUpdateRequest? Body { get; init; }
}
