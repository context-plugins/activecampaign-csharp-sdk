using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record ConditionGroupDoSegmentsApi
{
    /// <summary>
    /// id's should be numeric strings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The operator that applies to the conditions in this group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operator")]
    public Operator? Operator { get; init; }

    /// <summary>
    /// A list of conditions in the group. All items in the "values" array must have the same "type"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("values")]
    public IReadOnlyList<ConditionGroupFieldDo>? Values { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionGroupDoSegmentsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Operator.ValueEquals(other.Operator)
            && Values.ValueEquals(other.Values)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Operator);
        hash.AddValue(Values);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
