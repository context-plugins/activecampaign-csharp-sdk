namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactDeals operation.
/// </summary>
public sealed record RetrieveContactDealsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
