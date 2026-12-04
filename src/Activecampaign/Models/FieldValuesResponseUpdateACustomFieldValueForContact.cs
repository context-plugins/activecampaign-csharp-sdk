using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FieldValuesResponseUpdateACustomFieldValueForContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<ContactFieldValuesResponse>? Contacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValue")]
    public FieldValueWithCdate? FieldValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldValuesResponseUpdateACustomFieldValueForContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contacts.ValueEquals(other.Contacts)
            && FieldValue.ValueEquals(other.FieldValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contacts);
        hash.AddValue(FieldValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
