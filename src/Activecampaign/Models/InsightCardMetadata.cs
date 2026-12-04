using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record InsightCardMetadata
{
    [JsonPropertyName("prompt")]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("summary")]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("used")]
    public DateTimeOffset? Used { get; init; }

    [JsonPropertyName("insight_card_type")]
    public required string InsightCardType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("insight_card_label")]
    public required string InsightCardLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
