namespace Activecampaign.Requests.Broadcasts;

/// <summary>
/// The inputs of the DeleteBroadcast operation.
/// </summary>
public sealed record DeleteBroadcastRequest
{
    /// <summary>
    /// Broadcast ID
    /// </summary>
    public required int Id { get; init; }
}
