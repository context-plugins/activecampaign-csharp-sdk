using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record NoteActiveCampaignApiV3DealsApi
{
    /// <summary>
    /// The Deal note's content
    /// </summary>
    [JsonPropertyName("note")]
    public required string Note
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
