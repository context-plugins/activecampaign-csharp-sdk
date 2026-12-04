using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FieldValuesRequestUpdateACustomFieldValueForContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValue")]
    public FieldValueFieldValuesRequest? FieldValue { get; init; }

    /// <summary>
    /// If true, this will populate the missing required fields for this contact with default values
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDefaults")]
    public bool? UseDefaults { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
