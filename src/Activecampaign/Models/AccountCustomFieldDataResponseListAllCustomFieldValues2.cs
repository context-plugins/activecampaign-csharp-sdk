using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldDataResponseListAllCustomFieldValues2
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountCustomFieldData")]
    public IReadOnlyList<AccountCustomFieldDatumAccountCustomFieldDataResponse>? AccountCustomFieldData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccountCustomFieldDataResponseListAllCustomFieldValues2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountCustomFieldData.ValueEquals(other.AccountCustomFieldData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountCustomFieldData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
