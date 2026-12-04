using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record QuotaStatusResponse
{
    [JsonPropertyName("quota_limit_bytes")]
    public required long QuotaLimitBytes { get; init; }

    [JsonPropertyName("current_usage_bytes")]
    public required int CurrentUsageBytes { get; init; }

    [JsonPropertyName("available_bytes")]
    public required long AvailableBytes { get; init; }
}
