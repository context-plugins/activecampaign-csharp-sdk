using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record SegmentCountHistoryDataDo
{
    /// <summary>
    /// Object that summarises the results of a segment's evaluation request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public SegmentCountHistoryAttributeDo? Attributes { get; init; }

    /// <summary>
    /// Epoch timestamp the count was recorded at
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
