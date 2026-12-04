namespace Activecampaign.Requests.Addresses;

/// <summary>
/// The inputs of the DeleteAnAddressgroup operation.
/// </summary>
public sealed record DeleteAnAddressgroupRequest
{
    /// <summary>
    /// ID of the AddressGroup to delete
    /// </summary>
    public required int Id { get; init; }
}
