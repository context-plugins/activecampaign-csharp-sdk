using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record EcomOrderEcomOrdersResponseGetOrder
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerid")]
    public string? Customerid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionid")]
    public string? Connectionid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalid")]
    public string? Externalid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalcheckoutid")]
    public JsonElement? Externalcheckoutid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderNumber")]
    public string? OrderNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalPrice")]
    public string? TotalPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discountAmount")]
    public string? DiscountAmount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingAmount")]
    public string? ShippingAmount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxAmount")]
    public string? TaxAmount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalProducts")]
    public string? TotalProducts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingMethod")]
    public string? ShippingMethod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderUrl")]
    public string? OrderUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalCreatedDate")]
    public string? ExternalCreatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalUpdatedDate")]
    public string? ExternalUpdatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("abandonedDate")]
    public JsonElement? AbandonedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public string? CreatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedDate")]
    public string? UpdatedDate { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connection")]
    public string? Connection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer")]
    public string? Customer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcomOrderEcomOrdersResponseGetOrder? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Customerid.ValueEquals(other.Customerid)
            && Connectionid.ValueEquals(other.Connectionid)
            && State.ValueEquals(other.State)
            && Source.ValueEquals(other.Source)
            && Externalid.ValueEquals(other.Externalid)
            && Externalcheckoutid.ValueEquals(other.Externalcheckoutid)
            && OrderNumber.ValueEquals(other.OrderNumber)
            && Email.ValueEquals(other.Email)
            && TotalPrice.ValueEquals(other.TotalPrice)
            && DiscountAmount.ValueEquals(other.DiscountAmount)
            && ShippingAmount.ValueEquals(other.ShippingAmount)
            && TaxAmount.ValueEquals(other.TaxAmount)
            && TotalProducts.ValueEquals(other.TotalProducts)
            && Currency.ValueEquals(other.Currency)
            && ShippingMethod.ValueEquals(other.ShippingMethod)
            && OrderUrl.ValueEquals(other.OrderUrl)
            && ExternalCreatedDate.ValueEquals(other.ExternalCreatedDate)
            && ExternalUpdatedDate.ValueEquals(other.ExternalUpdatedDate)
            && AbandonedDate.ValueEquals(other.AbandonedDate)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && UpdatedDate.ValueEquals(other.UpdatedDate)
            && OrderDate.ValueEquals(other.OrderDate)
            && Tstamp.ValueEquals(other.Tstamp)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && Connection.ValueEquals(other.Connection)
            && Customer.ValueEquals(other.Customer)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Customerid);
        hash.AddValue(Connectionid);
        hash.AddValue(State);
        hash.AddValue(Source);
        hash.AddValue(Externalid);
        hash.AddValue(Externalcheckoutid);
        hash.AddValue(OrderNumber);
        hash.AddValue(Email);
        hash.AddValue(TotalPrice);
        hash.AddValue(DiscountAmount);
        hash.AddValue(ShippingAmount);
        hash.AddValue(TaxAmount);
        hash.AddValue(TotalProducts);
        hash.AddValue(Currency);
        hash.AddValue(ShippingMethod);
        hash.AddValue(OrderUrl);
        hash.AddValue(ExternalCreatedDate);
        hash.AddValue(ExternalUpdatedDate);
        hash.AddValue(AbandonedDate);
        hash.AddValue(CreatedDate);
        hash.AddValue(UpdatedDate);
        hash.AddValue(OrderDate);
        hash.AddValue(Tstamp);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(Connection);
        hash.AddValue(Customer);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
