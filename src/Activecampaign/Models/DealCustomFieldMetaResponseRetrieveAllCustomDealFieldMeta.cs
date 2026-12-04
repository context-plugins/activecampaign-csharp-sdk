using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealCustomFieldMeta")]
    public IReadOnlyList<DealCustomFieldMetumDealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta>? DealCustomFieldMeta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DealCustomFieldMeta.ValueEquals(other.DealCustomFieldMeta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DealCustomFieldMeta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
