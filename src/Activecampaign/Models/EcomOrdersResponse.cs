using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record EcomOrdersResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connections")]
    public IReadOnlyList<Connection>? Connections { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecomOrderProducts")]
    public IReadOnlyList<EcomOrderProduct>? EcomOrderProducts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecomOrderDiscounts")]
    public IReadOnlyList<EcomOrderDiscount>? EcomOrderDiscounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecomOrder")]
    public EcomOrderEcomOrdersResponse? EcomOrder { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcomOrdersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Connections.ValueEquals(other.Connections)
            && EcomOrderProducts.ValueEquals(other.EcomOrderProducts)
            && EcomOrderDiscounts.ValueEquals(other.EcomOrderDiscounts)
            && EcomOrder.ValueEquals(other.EcomOrder)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Connections);
        hash.AddValue(EcomOrderProducts);
        hash.AddValue(EcomOrderDiscounts);
        hash.AddValue(EcomOrder);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
