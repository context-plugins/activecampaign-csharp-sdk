using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.MatchAll;

/// <summary>
/// The inputs of the GetResultSetByRunId operation.
/// </summary>
public sealed record GetResultSetByRunIdRequest
{
    /// <summary>
    /// segmentId
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// A run id
    /// </summary>
    public required string RunId { get; init; }

    /// <summary>
    /// Page Number
    /// </summary>
    public int Page { get; init; } = 1;

    /// <summary>
    /// Page Size. Maximum: 10,000
    /// </summary>
    [Maximum(10000)]
    public int PageSize { get; init; } = 20;
}
