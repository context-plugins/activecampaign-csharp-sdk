using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record PipelinesSummary
{
    [JsonPropertyName("average_deal_revenue_cents")]
    public required int AverageDealRevenueCents { get; init; }

    [JsonPropertyName("deals_open")]
    public required DealsBucket DealsOpen
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("deals_won")]
    public required DealsBucket DealsWon
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("deals_lost")]
    public required DealsBucket DealsLost
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("conversion_rate_percent")]
    public required double ConversionRatePercent { get; init; }
}
