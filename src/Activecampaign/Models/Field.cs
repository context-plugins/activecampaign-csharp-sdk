using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Field
{
    /// <summary>
    /// Field ID, ID of the Custom Field Meta Data
    /// </summary>
    [JsonPropertyName("customFieldId")]
    public required int CustomFieldId { get; init; }

    /// <summary>
    /// Updated field value. For <c>currency</c> field, this needs to be in cents not dollars (or 100 x Base Unit).
    /// </summary>
    [JsonPropertyName("fieldValue")]
    public required string FieldValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required only for the <c>currency</c> field type. The three letter currency code for the currency value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldCurrency")]
    public string? FieldCurrency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
