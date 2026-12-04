using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ConditionDo
{
    /// <summary>
    /// (Optional) AggregateDO allows for requiring a count of discrete matches against the simple (non-aggregate part of a) condition before the entire condition is considered satisfied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field_aggregate")]
    public AggregateDo? FieldAggregate { get; init; }

    /// <summary>
    /// Defines the fields, values, types, and their operators. These act as search criteria for the Segment's condition.
    /// </summary>
    [JsonPropertyName("fields")]
    public required IReadOnlyList<FieldDo> Fields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sha1 Hash of the Condition's simple logic and its aggregation logic
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    /// <summary>
    /// Sha1 Hash of the Condition's simple logic
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash_simple")]
    public string? HashSimple { get; init; }

    /// <summary>
    /// Numeric unique identifier for the Condition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Name of the Object being evaluated
    /// </summary>
    [JsonPropertyName("object_type")]
    public string ObjectType { get; } = "tag";

    /// <summary>
    /// Namespace of Object being evaluated
    /// </summary>
    [JsonPropertyName("source_system")]
    public string SourceSystem { get; } = "activecampaign";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionDo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldAggregate.ValueEquals(other.FieldAggregate)
            && Fields.ValueEquals(other.Fields)
            && Hash.ValueEquals(other.Hash)
            && HashSimple.ValueEquals(other.HashSimple)
            && Id.ValueEquals(other.Id)
            && ObjectType.ValueEquals(other.ObjectType)
            && SourceSystem.ValueEquals(other.SourceSystem)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldAggregate);
        hash.AddValue(Fields);
        hash.AddValue(Hash);
        hash.AddValue(HashSimple);
        hash.AddValue(Id);
        hash.AddValue(ObjectType);
        hash.AddValue(SourceSystem);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
