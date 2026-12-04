using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

/// <summary>
/// Object that summarises the results of a segment's evaluation request
/// </summary>
public record SegmentCountHistoryAttributeDo
{
    /// <summary>
    /// ISO 8601 datetime representing when the when the result count wos recorded
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    [JsonPropertyName("segment_id")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A hash of the segment's logic. A changes in the hash over time indicate when the segment was modified
    /// </summary>
    [JsonPropertyName("segment_hash")]
    public required string SegmentHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique value that identifies a segment's evaluation request
    /// </summary>
    [JsonPropertyName("run_id")]
    public required string RunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of matches found for this segment's evaluation request
    /// </summary>
    [JsonPropertyName("result_count")]
    public required double ResultCount { get; init; }

    /// <summary>
    /// The number of matches found for this segment's evaluation request AND are subscribed to at least one list
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active_result_count")]
    public double? ActiveResultCount { get; init; }

    /// <summary>
    /// if the current count is being updated, this is the runid that update is waiting on
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count_updating_with_runid")]
    public string? CountUpdatingWithRunid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
