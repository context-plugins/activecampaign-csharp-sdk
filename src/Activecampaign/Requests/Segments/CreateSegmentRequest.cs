using Activecampaign.Models;

namespace Activecampaign.Requests.Segments;

/// <summary>
/// The inputs of the CreateSegment operation.
/// </summary>
public sealed record CreateSegmentRequest
{
    /// <summary>
    /// Segment Request Document Object
    /// </summary>
    public required RootSuccessDo Body { get; init; }
}
