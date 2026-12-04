namespace Activecampaign.Requests.Segments;

/// <summary>
/// The inputs of the SegmentRevertToHistory operation.
/// </summary>
public sealed record SegmentRevertToHistoryRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// UTC milliseconds from the epoch
    /// </summary>
    public required long Timestamp { get; init; }
}
