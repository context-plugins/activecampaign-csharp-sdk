using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record WhatsAppTemplateSendPublicResponse
{
    /// <summary>
    /// Message Id
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Message Conversation Id
    /// </summary>
    [JsonPropertyName("conversation")]
    public required Guid Conversation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
