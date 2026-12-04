using Activecampaign.Models;

namespace Activecampaign.Requests.Ai;

/// <summary>
/// The inputs of the CreateAiBroadcast operation.
/// </summary>
public sealed record CreateAiBroadcastRequest
{
    public required AiBroadcastRequest Body { get; init; }
}
