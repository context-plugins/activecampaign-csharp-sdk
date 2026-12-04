using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the CreateAnAccount1 operation.
/// </summary>
public sealed record CreateAnAccount1Request
{
    public AccountContactsRequest? Body { get; init; }
}
