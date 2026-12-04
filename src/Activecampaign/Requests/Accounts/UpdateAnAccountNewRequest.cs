using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateAnAccountNew operation.
/// </summary>
public sealed record UpdateAnAccountNewRequest
{
    /// <summary>
    /// Account's id
    /// </summary>
    public required int Id { get; init; }

    public AccountsRequestUpdateAnAccountNew? Body { get; init; }
}
