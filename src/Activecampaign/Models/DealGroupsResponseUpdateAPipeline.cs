using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealGroupsResponseUpdateAPipeline
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealGroup")]
    public DealGroupDealGroupsResponseUpdateAPipeline? DealGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealGroupGroups")]
    public IReadOnlyList<JsonElement>? DealGroupGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealGroupUsers")]
    public IReadOnlyList<DealGroupUser>? DealGroupUsers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealGroupsResponseUpdateAPipeline? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DealGroup.ValueEquals(other.DealGroup)
            && DealGroupGroups.ValueEquals(other.DealGroupGroups)
            && DealGroupUsers.ValueEquals(other.DealGroupUsers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DealGroup);
        hash.AddValue(DealGroupGroups);
        hash.AddValue(DealGroupUsers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
