namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the RetrieveAContactsGeoIpAddress operation.
/// </summary>
public sealed record RetrieveAContactsGeoIpAddressRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int GeoAddressId { get; init; }
}
