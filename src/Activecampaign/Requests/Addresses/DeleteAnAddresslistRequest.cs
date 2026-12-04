namespace Activecampaign.Requests.Addresses;

/// <summary>
/// The inputs of the DeleteAnAddresslist operation.
/// </summary>
public sealed record DeleteAnAddresslistRequest
{
    /// <summary>
    /// ID of the AddressList to delete
    /// </summary>
    public required int Id { get; init; }
}
