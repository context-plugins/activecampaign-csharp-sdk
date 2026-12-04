using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldDatum
{
    /// <summary>
    /// The ID of the account this field value relates to
    /// </summary>
    [JsonPropertyName("customerAccountId")]
    public required int CustomerAccountId { get; init; }

    /// <summary>
    /// The ID of the custom field metum this field value relates to
    /// </summary>
    [JsonPropertyName("customFieldId")]
    public required int CustomFieldId { get; init; }

    /// <summary>
    /// Values for the field. (For <c>currency</c> field only, this needs to be in cents: eg, 10050 = 100.5)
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
    public string? FieldCurrency { get; init; } = "Default Currency for Field";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
