namespace Activecampaign.Requests.Segments;

/// <summary>
/// The inputs of the DeleteSegment operation.
/// </summary>
public sealed record DeleteSegmentRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }
}
