using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ScoresResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public Score? Score { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
