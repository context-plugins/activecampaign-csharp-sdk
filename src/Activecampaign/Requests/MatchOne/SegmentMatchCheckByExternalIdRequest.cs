namespace Activecampaign.Requests.MatchOne;

/// <summary>
/// The inputs of the SegmentMatchCheckByExternalId operation.
/// </summary>
public sealed record SegmentMatchCheckByExternalIdRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// ContactId
    /// </summary>
    public required double ContactId { get; init; }

    /// <summary>
    /// externalId
    /// </summary>
    public required string ExternalId { get; init; }
}
