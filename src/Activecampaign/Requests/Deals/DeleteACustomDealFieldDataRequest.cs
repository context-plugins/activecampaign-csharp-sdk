namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteACustomDealFieldData operation.
/// </summary>
public sealed record DeleteACustomDealFieldDataRequest
{
    /// <summary>
    /// ID of the dealCustomFieldData to retrieve
    /// </summary>
    public required int Id { get; init; }
}
