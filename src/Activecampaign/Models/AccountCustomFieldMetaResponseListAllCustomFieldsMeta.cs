using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldMetaResponseListAllCustomFieldsMeta
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountCustomFieldMeta")]
    public IReadOnlyList<AccountCustomFieldMetumAccountCustomFieldMetaResponseListAllCustomFieldsMeta>? AccountCustomFieldMeta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccountCustomFieldMetaResponseListAllCustomFieldsMeta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountCustomFieldMeta.ValueEquals(other.AccountCustomFieldMeta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountCustomFieldMeta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
