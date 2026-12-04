using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactAutomationsResponseListAllContactAutomations
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactAutomations")]
    public IReadOnlyList<ContactAutomationContactAutomationsResponseListAllContactAutomations>? ContactAutomations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public MetaContactAutomationsResponse? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactAutomationsResponseListAllContactAutomations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContactAutomations.ValueEquals(other.ContactAutomations)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContactAutomations);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
