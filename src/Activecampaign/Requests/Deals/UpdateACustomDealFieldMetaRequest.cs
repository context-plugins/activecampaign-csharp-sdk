using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateACustomDealFieldMeta operation.
/// </summary>
public sealed record UpdateACustomDealFieldMetaRequest
{
    /// <summary>
    /// ID of the custom field to update
    /// </summary>
    public required int Id { get; init; }

    public DealCustomFieldMetaRequestUpdateACustomDealFieldMeta? Body { get; init; }
}
