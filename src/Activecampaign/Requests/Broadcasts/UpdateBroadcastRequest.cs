using Activecampaign.Models;

namespace Activecampaign.Requests.Broadcasts;

/// <summary>
/// The inputs of the UpdateBroadcast operation.
/// </summary>
public sealed record UpdateBroadcastRequest
{
    /// <summary>
    /// Broadcast ID
    /// </summary>
    public required int Id { get; init; }

    public required BroadcastUpdateRequest Body { get; init; }
}
