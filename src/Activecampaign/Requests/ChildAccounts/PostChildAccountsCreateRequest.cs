using Activecampaign.Models;

namespace Activecampaign.Requests.ChildAccounts;

/// <summary>
/// The inputs of the PostChildAccountsCreate operation.
/// </summary>
public sealed record PostChildAccountsCreateRequest
{
    public required CreateAccountRequest Body { get; init; }
}
