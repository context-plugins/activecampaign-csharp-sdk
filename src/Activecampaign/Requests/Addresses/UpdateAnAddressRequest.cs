using Activecampaign.Models;

namespace Activecampaign.Requests.Addresses;

/// <summary>
/// The inputs of the UpdateAnAddress operation.
/// </summary>
public sealed record UpdateAnAddressRequest
{
    /// <summary>
    /// ID of the Address being changed
    /// </summary>
    public required int Id { get; init; }

    public AddressesRequest? Body { get; init; }
}
