using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record InsightCardResponse
{
    [JsonPropertyName("reseller_id")]
    public required int ResellerId { get; init; }

    [JsonPropertyName("resource_id")]
    public required Guid ResourceId { get; init; }

    [JsonPropertyName("insight")]
    public required string Insight
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("run_timestamp")]
    public required DateTimeOffset RunTimestamp { get; init; }

    [JsonPropertyName("metadata")]
    public required InsightCardMetadata Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
