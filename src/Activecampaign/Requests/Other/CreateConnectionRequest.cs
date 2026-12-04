using Activecampaign.Models;

namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the CreateConnection operation.
/// </summary>
public sealed record CreateConnectionRequest
{
    public ConnectionsRequest? Body { get; init; }
}
