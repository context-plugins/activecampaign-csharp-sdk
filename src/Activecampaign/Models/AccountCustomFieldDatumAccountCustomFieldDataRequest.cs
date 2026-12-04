using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldDatumAccountCustomFieldDataRequest
{
    /// <summary>
    /// Values for text
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValue")]
    public string? FieldValue { get; init; }

    /// <summary>
    /// Currency code for the <c>currency</c> value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldCurrency")]
    public string? FieldCurrency { get; init; } = "Default Currency for Field";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
