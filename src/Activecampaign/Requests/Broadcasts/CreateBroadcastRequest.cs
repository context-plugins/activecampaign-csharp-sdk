using Activecampaign.Models;

namespace Activecampaign.Requests.Broadcasts;

/// <summary>
/// The inputs of the CreateBroadcast operation.
/// </summary>
public sealed record CreateBroadcastRequest
{
    public required BroadcastCreateRequest Body { get; init; }
}
