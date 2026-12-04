using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record SegmentDoSegmentsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_date")]
    public DateTimeOffset? CreatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public IReadOnlyDictionary<string, string>? Meta
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The operator that combines the condition groups
    /// </summary>
    [JsonPropertyName("segment_condition_group_operator")]
    public required SegmentConditionGroupOperator SegmentConditionGroupOperator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("segment_condition_groups")]
    public required IReadOnlyList<ConditionGroupDoSegmentsApi> SegmentConditionGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("segment_conditions")]
    public required IReadOnlyList<ConditionDo> SegmentConditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segment_hash")]
    public string? SegmentHash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segment_id")]
    public string? SegmentId { get; init; }

    /// <summary>
    /// The user that created this version of the segment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user_id")]
    public string? UserId { get; init; }

    /// <summary>
    /// Optional. Segments with this attribute are Saved Segments and will show up on the /app/audiences page. Value must be unique. Can be defined at creation time, but cannot be added to a Segment during an update operation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Optional for Saved Segments
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(1000)]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public Category? Category { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SegmentDoSegmentsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedDate.ValueEquals(other.CreatedDate)
            && Meta.ValueEquals(other.Meta)
            && SegmentConditionGroupOperator.ValueEquals(other.SegmentConditionGroupOperator)
            && SegmentConditionGroups.ValueEquals(other.SegmentConditionGroups)
            && SegmentConditions.ValueEquals(other.SegmentConditions)
            && SegmentHash.ValueEquals(other.SegmentHash)
            && SegmentId.ValueEquals(other.SegmentId)
            && UserId.ValueEquals(other.UserId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Category.ValueEquals(other.Category)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedDate);
        hash.AddValue(Meta);
        hash.AddValue(SegmentConditionGroupOperator);
        hash.AddValue(SegmentConditionGroups);
        hash.AddValue(SegmentConditions);
        hash.AddValue(SegmentHash);
        hash.AddValue(SegmentId);
        hash.AddValue(UserId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Category);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
