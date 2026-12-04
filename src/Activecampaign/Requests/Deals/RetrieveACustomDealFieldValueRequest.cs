namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveACustomDealFieldValue operation.
/// </summary>
public sealed record RetrieveACustomDealFieldValueRequest
{
    /// <summary>
    /// ID of the dealCustomFieldData to retrieve
    /// </summary>
    public required int Id { get; init; }
}
