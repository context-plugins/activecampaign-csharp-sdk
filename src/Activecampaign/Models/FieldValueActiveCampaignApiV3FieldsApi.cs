using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FieldValueActiveCampaignApiV3FieldsApi
{
    /// <summary>
    /// ID of the contact whose field value you're updating
    /// </summary>
    [JsonPropertyName("contact")]
    public required string Contact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the custom field whose value you're updating for the contact
    /// </summary>
    [JsonPropertyName("field")]
    public required string Field
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Value for the field that you're updating. For multi-select options this needs to be in the format of ||option1||option2||
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
