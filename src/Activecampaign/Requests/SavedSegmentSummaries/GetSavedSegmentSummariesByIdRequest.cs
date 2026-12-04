namespace Activecampaign.Requests.SavedSegmentSummaries;

/// <summary>
/// The inputs of the GetSavedSegmentSummariesById operation.
/// </summary>
public sealed record GetSavedSegmentSummariesByIdRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }
}
