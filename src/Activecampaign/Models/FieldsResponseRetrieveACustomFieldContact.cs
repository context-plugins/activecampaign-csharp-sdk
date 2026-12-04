using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FieldsResponseRetrieveACustomFieldContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldOptions")]
    public IReadOnlyList<JsonElement>? FieldOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldRels")]
    public IReadOnlyList<FieldRel>? FieldRels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field")]
    public FieldFieldsResponseRetrieveACustomFieldContact? Field { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldsResponseRetrieveACustomFieldContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldOptions.ValueEquals(other.FieldOptions)
            && FieldRels.ValueEquals(other.FieldRels)
            && Field.ValueEquals(other.Field)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldOptions);
        hash.AddValue(FieldRels);
        hash.AddValue(Field);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
