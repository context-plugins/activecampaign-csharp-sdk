using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record DealsBucket
{
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonPropertyName("revenue_cents")]
    public required int RevenueCents { get; init; }
}
