using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record EcomOrdersOrderProductsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecomOrderProducts")]
    public IReadOnlyList<EcomOrderProductWithOrderid>? EcomOrderProducts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcomOrdersOrderProductsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EcomOrderProducts.ValueEquals(other.EcomOrderProducts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EcomOrderProducts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
