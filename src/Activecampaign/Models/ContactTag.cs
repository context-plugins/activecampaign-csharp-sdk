using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactTag
{
    /// <summary>
    /// The id of the Contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public int? Contact { get; init; } = 1;

    /// <summary>
    /// The id of the tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tag")]
    public int? Tag { get; init; } = 20;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
