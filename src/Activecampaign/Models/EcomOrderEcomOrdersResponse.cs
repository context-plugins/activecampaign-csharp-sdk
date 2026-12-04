using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record EcomOrderEcomOrdersResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalid")]
    public string? Externalid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionid")]
    public string? Connectionid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerid")]
    public string? Customerid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderUrl")]
    public string? OrderUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingMethod")]
    public string? ShippingMethod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalPrice")]
    public int? TotalPrice { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingAmount")]
    public int? ShippingAmount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxAmount")]
    public int? TaxAmount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discountAmount")]
    public int? DiscountAmount { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalCreatedDate")]
    public string? ExternalCreatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalProducts")]
    public int? TotalProducts { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public string? CreatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedDate")]
    public string? UpdatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public int? State { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connection")]
    public string? Connection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderProducts")]
    public IReadOnlyList<string>? OrderProducts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderDiscounts")]
    public IReadOnlyList<string>? OrderDiscounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer")]
    public string? Customer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderDate")]
    public string? OrderDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tstamp")]
    public string? Tstamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksEcomOrder? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcomOrderEcomOrdersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Externalid.ValueEquals(other.Externalid)
            && Source.ValueEquals(other.Source)
            && Email.ValueEquals(other.Email)
            && Currency.ValueEquals(other.Currency)
            && Connectionid.ValueEquals(other.Connectionid)
            && Customerid.ValueEquals(other.Customerid)
            && OrderUrl.ValueEquals(other.OrderUrl)
            && ShippingMethod.ValueEquals(other.ShippingMethod)
            && TotalPrice.ValueEquals(other.TotalPrice)
            && ShippingAmount.ValueEquals(other.ShippingAmount)
            && TaxAmount.ValueEquals(other.TaxAmount)
            && DiscountAmount.ValueEquals(other.DiscountAmount)
            && ExternalCreatedDate.ValueEquals(other.ExternalCreatedDate)
            && TotalProducts.ValueEquals(other.TotalProducts)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && UpdatedDate.ValueEquals(other.UpdatedDate)
            && State.ValueEquals(other.State)
            && Connection.ValueEquals(other.Connection)
            && OrderProducts.ValueEquals(other.OrderProducts)
            && OrderDiscounts.ValueEquals(other.OrderDiscounts)
            && Customer.ValueEquals(other.Customer)
            && OrderDate.ValueEquals(other.OrderDate)
            && Tstamp.ValueEquals(other.Tstamp)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Externalid);
        hash.AddValue(Source);
        hash.AddValue(Email);
        hash.AddValue(Currency);
        hash.AddValue(Connectionid);
        hash.AddValue(Customerid);
        hash.AddValue(OrderUrl);
        hash.AddValue(ShippingMethod);
        hash.AddValue(TotalPrice);
        hash.AddValue(ShippingAmount);
        hash.AddValue(TaxAmount);
        hash.AddValue(DiscountAmount);
        hash.AddValue(ExternalCreatedDate);
        hash.AddValue(TotalProducts);
        hash.AddValue(CreatedDate);
        hash.AddValue(UpdatedDate);
        hash.AddValue(State);
        hash.AddValue(Connection);
        hash.AddValue(OrderProducts);
        hash.AddValue(OrderDiscounts);
        hash.AddValue(Customer);
        hash.AddValue(OrderDate);
        hash.AddValue(Tstamp);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
