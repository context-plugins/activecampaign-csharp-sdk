namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveACustomDealFieldMeta operation.
/// </summary>
public sealed record RetrieveACustomDealFieldMetaRequest
{
    /// <summary>
    /// ID of the field to retrieve
    /// </summary>
    public required int Id { get; init; }
}
