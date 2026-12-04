using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record UpdateStateInsightCardRequest
{
    [JsonPropertyName("insight")]
    public required string Insight
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("metadata")]
    public required UpdateStateMetadataInsightCardRequest Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
