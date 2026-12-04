namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteACustomDealFieldMeta operation.
/// </summary>
public sealed record DeleteACustomDealFieldMetaRequest
{
    /// <summary>
    /// ID of the field to delete
    /// </summary>
    public required int Id { get; init; }
}
