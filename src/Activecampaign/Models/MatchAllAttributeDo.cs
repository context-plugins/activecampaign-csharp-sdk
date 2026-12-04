using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

/// <summary>
/// Object representing the status and result of the match all request. Note that page number and total count information refer to the results in the "matches" attribute.
/// </summary>
public record MatchAllAttributeDo
{
    /// <summary>
    /// The runId of the match-all request. Use this value to poll for results or lookup results at a later point in time. RunId results can be viewed for 90 days
    /// </summary>
    [JsonPropertyName("run_id")]
    public required string RunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 8601 datetime representing when the match-all request was made
    /// </summary>
    [JsonPropertyName("run_id_start")]
    public required DateTimeOffset RunIdStart { get; init; }

    /// <summary>
    /// ISO 8601 datetime representing when the match-all result-set was ready. If this date-time is present and <c>is_ready</c> is <c>false</c>, then the match-all request has ran into an error and will not finish; please try making a new match-all request or contacting support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("run_id_end")]
    public DateTimeOffset? RunIdEnd { get; init; }

    /// <summary>
    /// True if the result-set is ready. False otherwise
    /// </summary>
    [JsonPropertyName("is_ready")]
    public required bool IsReady { get; init; }

    /// <summary>
    /// One page of the result-set of Contact Id's
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matches")]
    [MaxLength(10000)]
    public IReadOnlyList<int>? Matches { get; init; }

    [JsonPropertyName("segment_id")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 8601 datetime representing when segment was last created or modified. This timestamp can be used to look up the definition of the Segment at the time of the match-all request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segment_timestamp")]
    public DateTimeOffset? SegmentTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public PageDo? Page { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchAllAttributeDo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RunId.ValueEquals(other.RunId)
            && RunIdStart.ValueEquals(other.RunIdStart)
            && RunIdEnd.ValueEquals(other.RunIdEnd)
            && IsReady.ValueEquals(other.IsReady)
            && Matches.ValueEquals(other.Matches)
            && SegmentId.ValueEquals(other.SegmentId)
            && SegmentTimestamp.ValueEquals(other.SegmentTimestamp)
            && Page.ValueEquals(other.Page)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RunId);
        hash.AddValue(RunIdStart);
        hash.AddValue(RunIdEnd);
        hash.AddValue(IsReady);
        hash.AddValue(Matches);
        hash.AddValue(SegmentId);
        hash.AddValue(SegmentTimestamp);
        hash.AddValue(Page);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
