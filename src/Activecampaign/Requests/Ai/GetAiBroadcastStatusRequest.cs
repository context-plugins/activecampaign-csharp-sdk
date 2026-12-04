namespace Activecampaign.Requests.Ai;

/// <summary>
/// The inputs of the GetAiBroadcastStatus operation.
/// </summary>
public sealed record GetAiBroadcastStatusRequest
{
    /// <summary>
    /// Request ID from AI broadcast creation
    /// </summary>
    public required string Id { get; init; }
}
