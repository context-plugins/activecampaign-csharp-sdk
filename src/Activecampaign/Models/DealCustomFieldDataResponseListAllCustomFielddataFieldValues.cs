using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealCustomFieldDataResponseListAllCustomFielddataFieldValues
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealCustomFieldData")]
    public IReadOnlyList<DealCustomFieldDatumDealCustomFieldDataResponse>? DealCustomFieldData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealCustomFieldDataResponseListAllCustomFielddataFieldValues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DealCustomFieldData.ValueEquals(other.DealCustomFieldData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DealCustomFieldData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
