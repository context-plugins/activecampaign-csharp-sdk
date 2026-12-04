using Activecampaign.Models;

namespace Activecampaign.Requests.Segments;

/// <summary>
/// The inputs of the UpdateSegment operation.
/// </summary>
public sealed record UpdateSegmentRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// Segment Request Document Object
    /// </summary>
    public required RootSuccessDo Body { get; init; }
}
