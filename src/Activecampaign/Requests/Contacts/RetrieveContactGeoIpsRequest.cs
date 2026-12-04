namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactGeoIps operation.
/// </summary>
public sealed record RetrieveContactGeoIpsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
