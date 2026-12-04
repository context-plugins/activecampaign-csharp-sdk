using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.MatchAll;

/// <summary>
/// The inputs of the FindContactIdByAcPlayload operation.
/// </summary>
public sealed record FindContactIdByAcPlayloadRequest
{
    /// <summary>
    /// segmentId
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
    /// If present, response will return instantly without waiting for the results to be ready
    /// </summary>
    public Instant Instant { get; init; } = Instant.Member;

    public required AdditionalCriteriaRootDo Body { get; init; }
}
