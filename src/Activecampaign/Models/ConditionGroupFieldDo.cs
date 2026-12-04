using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ConditionGroupFieldDo
{
    /// <summary>
    /// Id of the Condition that belongs to this Condition Group. Conditions must not be in more than one group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Required. Type of "condition" indicates that the "id" attribute is a condition id.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "condition";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
