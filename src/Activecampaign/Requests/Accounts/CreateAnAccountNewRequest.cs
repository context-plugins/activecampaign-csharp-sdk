using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the CreateAnAccountNew operation.
/// </summary>
public sealed record CreateAnAccountNewRequest
{
    public AccountsRequest? Body { get; init; }
}
