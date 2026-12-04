using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record PipelinesSummaryResponse
{
    [JsonPropertyName("range")]
    public required RangeInfo Range
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("summary")]
    public required PipelinesSummary Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
