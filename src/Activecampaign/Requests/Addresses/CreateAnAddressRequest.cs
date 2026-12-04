using Activecampaign.Models;

namespace Activecampaign.Requests.Addresses;

/// <summary>
/// The inputs of the CreateAnAddress operation.
/// </summary>
public sealed record CreateAnAddressRequest
{
    public AddressesRequest? Body { get; init; }
}
