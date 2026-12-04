namespace Activecampaign.Requests.Broadcasts;

/// <summary>
/// The inputs of the GetBroadcast operation.
/// </summary>
public sealed record GetBroadcastRequest
{
    /// <summary>
    /// Broadcast ID
    /// </summary>
    public required int Id { get; init; }
}
