using Activecampaign.Models;

namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the UpdateConnection operation.
/// </summary>
public sealed record UpdateConnectionRequest
{
    /// <summary>
    /// The id of the connection to update
    /// </summary>
    public required string Id { get; init; }

    public ConnectionsRequestUpdateConnection? Body { get; init; }
}
