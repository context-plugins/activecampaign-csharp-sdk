using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record PipelineSummary
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("deals_open")]
    public required int DealsOpen { get; init; }

    [JsonPropertyName("deals_won")]
    public required int DealsWon { get; init; }

    [JsonPropertyName("deals_lost")]
    public required int DealsLost { get; init; }

    [JsonPropertyName("conversion_rate_percent")]
    public required double ConversionRatePercent { get; init; }

    [JsonPropertyName("total_revenue_cents")]
    public required int TotalRevenueCents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_account")]
    public TopAccount? TopAccount { get; init; }
}
