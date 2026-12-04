using Activecampaign.Models;

namespace Activecampaign.Requests.Ai;

/// <summary>
/// The inputs of the UpdateAiBroadcast operation.
/// </summary>
public sealed record UpdateAiBroadcastRequest
{
    public required AiBroadcastUpdateRequest Body { get; init; }
}
