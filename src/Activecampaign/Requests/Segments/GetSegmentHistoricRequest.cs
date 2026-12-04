namespace Activecampaign.Requests.Segments;

/// <summary>
/// The inputs of the GetSegmentHistoric operation.
/// </summary>
public sealed record GetSegmentHistoricRequest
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
