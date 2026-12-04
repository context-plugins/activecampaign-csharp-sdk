using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FieldRelFieldRelsRequest
{
    /// <summary>
    /// ID of the field to create the relationship
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field")]
    public int? Field { get; init; } = 8;

    /// <summary>
    /// ID of the list to create the relationship (0 makes the field available on all lists)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relid")]
    public int? Relid { get; init; } = 2;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
