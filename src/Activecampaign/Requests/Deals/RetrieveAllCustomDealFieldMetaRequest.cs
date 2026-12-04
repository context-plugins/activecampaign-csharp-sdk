namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveAllCustomDealFieldMeta operation.
/// </summary>
public sealed record RetrieveAllCustomDealFieldMetaRequest
{
    /// <summary>
    /// The number of fields returned per request.
    /// </summary>
    public int Limit { get; init; } = 100;
}
