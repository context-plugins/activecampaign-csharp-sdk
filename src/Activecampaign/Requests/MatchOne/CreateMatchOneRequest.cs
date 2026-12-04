namespace Activecampaign.Requests.MatchOne;

/// <summary>
/// The inputs of the CreateMatchOneRequest operation.
/// </summary>
public sealed record CreateMatchOneRequest
{
    /// <summary>
    /// SegmentId
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// ContactId
    /// </summary>
    public required string ContactId { get; init; }
}
