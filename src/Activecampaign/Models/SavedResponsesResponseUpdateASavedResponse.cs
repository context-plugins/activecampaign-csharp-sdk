using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record SavedResponsesResponseUpdateASavedResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savedResponse")]
    public SavedResponseSavedResponsesResponseUpdateASavedResponse? SavedResponse { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
