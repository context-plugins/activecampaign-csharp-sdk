namespace Activecampaign.Requests.MostRecentCountHistory;

/// <summary>
/// The inputs of the GetRecentCountHistory operation.
/// </summary>
public sealed record GetRecentCountHistoryRequest
{
    /// <summary>
    /// A comma separated list of segmentId's. Example: id1,id2,id24,uuid-string,id5454
    /// </summary>
    public required string SegmentIds { get; init; }
}
