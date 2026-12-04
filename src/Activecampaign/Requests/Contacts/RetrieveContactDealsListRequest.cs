namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactDealsList operation.
/// </summary>
public sealed record RetrieveContactDealsListRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
