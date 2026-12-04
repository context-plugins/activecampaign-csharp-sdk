using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateAnAssociation1 operation.
/// </summary>
public sealed record UpdateAnAssociation1Request
{
    /// <summary>
    /// Association's ID
    /// </summary>
    public required int Id { get; init; }

    public AccountContactsRequest? Body { get; init; }
}
