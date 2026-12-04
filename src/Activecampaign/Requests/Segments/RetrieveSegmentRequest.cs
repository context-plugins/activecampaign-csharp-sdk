namespace Activecampaign.Requests.Segments;

/// <summary>
/// The inputs of the RetrieveSegment operation.
/// </summary>
public sealed record RetrieveSegmentRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }
}
