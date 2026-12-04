using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ArrayAccountCustomFieldDataBulkUpdateRequest
{
    /// <summary>
    /// ID of the dealCustomFieldData to update
    /// </summary>
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    /// <summary>
    /// Values for the field. (For currency field only, this needs to be in cents: eg, 10050 = 100.5)
    /// </summary>
    [JsonPropertyName("fieldValue")]
    public required string FieldValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Currency code for the money value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldCurrency")]
    public string? FieldCurrency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
