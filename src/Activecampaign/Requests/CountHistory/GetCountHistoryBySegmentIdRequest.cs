namespace Activecampaign.Requests.CountHistory;

/// <summary>
/// The inputs of the GetCountHistoryBySegmentId operation.
/// </summary>
public sealed record GetCountHistoryBySegmentIdRequest
{
    /// <summary>
    /// A segment id
    /// </summary>
    public required string SegmentId { get; init; }
}
