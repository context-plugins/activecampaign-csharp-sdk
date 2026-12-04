using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record AiBroadcastRequest
{
    [JsonPropertyName("source")]
    public required SourceActiveCampaignSmsBroadcastAiApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// User prompt for AI generation
    /// </summary>
    [JsonPropertyName("prompt")]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Desired tone for the message
    /// </summary>
    [JsonPropertyName("tone")]
    public required string Tone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
