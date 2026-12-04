using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record RangeInfo
{
    [JsonPropertyName("start_date")]
    public required DateTimeOffset StartDate { get; init; }

    [JsonPropertyName("end_date")]
    public required DateTimeOffset EndDate { get; init; }

    [JsonPropertyName("timezone")]
    public required string Timezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
