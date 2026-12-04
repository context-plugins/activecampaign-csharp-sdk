using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateACustomDealFieldValue operation.
/// </summary>
public sealed record UpdateACustomDealFieldValueRequest
{
    /// <summary>
    /// ID of the custom fields value to update
    /// </summary>
    public required int Id { get; init; }

    public DealCustomFieldDataRequestUpdateACustomDealFieldValue? Body { get; init; }
}
