using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.MatchAll;

/// <summary>
/// The inputs of the CreateMatchAllRequestWithSegmentId operation.
/// </summary>
public sealed record CreateMatchAllRequestWithSegmentIdRequest
{
    /// <summary>
    /// A segment id
    /// </summary>
    public required string SegmentId { get; init; }

    /// <summary>
    /// Comma delimited list of fields for which to sort the results. Optionally prepended with a dash sign to indicate descending order. Allowed fields: id, email, phone, first_name, last_name, full_name, cdate, udate, account_name, score, score&lt;score-id&gt;. The score&lt;score-id&gt; option will sort off of the value of a particular score.
    /// <para>
    /// Examples: "email", "-phone", "score2", "last_name,-first_name"
    /// </para>
    /// </summary>
    public Sort Sort { get; init; } = Sort.Id;

    /// <summary>
    /// Page Number
    /// </summary>
    public int Page { get; init; } = 1;

    /// <summary>
    /// Page Size. Maximum: 10,000
    /// </summary>
    [Maximum(10000)]
    public int PageSize { get; init; } = 20;

    /// <summary>
    /// If present, API will return instantly with a runId without waiting for up to 4 seconds for the results to be ready. Useful if you want to kick off a match-all request but don't need the results immediately
    /// </summary>
    public Instant Instant { get; init; } = Instant.Member;
}
