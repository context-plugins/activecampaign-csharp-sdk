using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ProductEntitlementPricingDto
{
    [JsonPropertyName("recurring")]
    public required bool Recurring { get; init; }

    [JsonPropertyName("subtotal")]
    public required int Subtotal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
