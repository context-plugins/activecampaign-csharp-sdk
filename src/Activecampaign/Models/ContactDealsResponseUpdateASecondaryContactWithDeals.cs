using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactDealsResponseUpdateASecondaryContactWithDeals
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deals")]
    public IReadOnlyList<DealContactDealsResponse>? Deals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactDeal")]
    public ContactDealContactDealsResponseUpdateASecondaryContactWithDeals? ContactDeal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactDealsResponseUpdateASecondaryContactWithDeals? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Deals.ValueEquals(other.Deals)
            && ContactDeal.ValueEquals(other.ContactDeal)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Deals);
        hash.AddValue(ContactDeal);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
