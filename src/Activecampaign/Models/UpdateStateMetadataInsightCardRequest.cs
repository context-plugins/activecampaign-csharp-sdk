using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record UpdateStateMetadataInsightCardRequest
{
    [JsonPropertyName("conversation_id")]
    public required Guid ConversationId { get; init; }
}
