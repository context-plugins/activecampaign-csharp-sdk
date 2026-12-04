using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tasktypeOutcomeRels")]
    public IReadOnlyList<TasktypeOutcomeRel>? TasktypeOutcomeRels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public MetaActiveCampaignApiV3AddressesApi? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TasktypeOutcomeRels.ValueEquals(other.TasktypeOutcomeRels)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TasktypeOutcomeRels);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
