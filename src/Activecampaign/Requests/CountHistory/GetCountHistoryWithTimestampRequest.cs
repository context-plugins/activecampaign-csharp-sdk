namespace Activecampaign.Requests.CountHistory;

/// <summary>
/// The inputs of the GetCountHistoryWithTimestamp operation.
/// </summary>
public sealed record GetCountHistoryWithTimestampRequest
{
    /// <summary>
    /// A segment id
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// Epoch seconds. Exclusive. Retrieves up to 50 segment count history records that occurred before this point in time
    /// </summary>
    public required double Timestamp { get; init; }
}
