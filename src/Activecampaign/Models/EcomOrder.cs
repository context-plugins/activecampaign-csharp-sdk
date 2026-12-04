using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record EcomOrder
{
    /// <summary>
    /// The id of the order in the external service. ONLY REQUIRED IF EXTERNALCHECKOUTID NOT INCLUDED.
    /// </summary>
    [JsonPropertyName("externalid")]
    public required string Externalid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The id of the cart in the external service. ONLY REQUIRED IF EXTERNALID IS NOT INCLUDED.
    /// </summary>
    [JsonPropertyName("externalcheckoutid")]
    public required string Externalcheckoutid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The order source code. 0 - historical, 1 - real-time. Only real-time orders (source = 1) will show up on your Ecommerce Dashboard and trigger the “Makes a purchase” automation start, abandoned cart actions, customer conversions, or revenue attributions.
    /// </summary>
    [JsonPropertyName("source")]
    public required int Source { get; init; }

    /// <summary>
    /// The email address of the customer who placed the order.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderProducts")]
    public OrderProducts? OrderProducts { get; init; }

    /// <summary>
    /// The total price of the order in cents, including tax and shipping charges. (i.e. $456.78 =&gt; 45678). Must be greater than or equal to zero.
    /// </summary>
    [JsonPropertyName("totalPrice")]
    public required int TotalPrice { get; init; }

    /// <summary>
    /// The total shipping amount in cents for the order
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingAmount")]
    public int? ShippingAmount { get; init; }

    /// <summary>
    /// The total tax amount for the order in cents
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxAmount")]
    public int? TaxAmount { get; init; }

    /// <summary>
    /// The total discount amount for the order in cents
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discountAmount")]
    public int? DiscountAmount { get; init; }

    /// <summary>
    /// The currency of the order (3-digit ISO code, e.g., 'USD').
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The id of the connection from which this order originated.
    /// </summary>
    [JsonPropertyName("connectionid")]
    public required int Connectionid { get; init; }

    /// <summary>
    /// The id of the customer associated with this order.
    /// </summary>
    [JsonPropertyName("customerid")]
    public required int Customerid { get; init; }

    /// <summary>
    /// The URL for the order in the external service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderUrl")]
    public string? OrderUrl { get; init; }

    /// <summary>
    /// The date the order was placed.
    /// </summary>
    [JsonPropertyName("externalCreatedDate")]
    public required DateTimeOffset ExternalCreatedDate { get; init; }

    /// <summary>
    /// The date the order was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalUpdatedDate")]
    public string? ExternalUpdatedDate { get; init; }

    /// <summary>
    /// The date the cart was abandoned. REQUIRED ONLY IF INCLUDING EXTERNALCHECKOUTID.
    /// </summary>
    [JsonPropertyName("abandonedDate")]
    public required string AbandonedDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The shipping method of the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingMethod")]
    public string? ShippingMethod { get; init; }

    /// <summary>
    /// The order number. This can be different than the externalid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderNumber")]
    public string? OrderNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderDiscounts")]
    public OrderDiscounts? OrderDiscounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
